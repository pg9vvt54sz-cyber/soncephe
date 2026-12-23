// SON CEPHE – günlük veri yedeği (hesap, sosyal, oyuncular, rütbe/sezon, ajanslar, yetkiler). Ayrı süreçte ve en düşük öncelikte çalışır; oyun beklemez.
//   node yedek.js <hedef klasör> [veri klasörü]      günde bir arşiv: gunluk-YYYYAAGG.tar.gz, en yeni 7'si kalır. O günün yedeği varsa bir şey yapmaz (--zorla: yeniden alır)
// systemd varsa kurulum.sh'ın kurduğu soncephe-yedek.timer çalıştırır (hedef: /opt/soncephe_yedek, yalnız root). Yoksa sunucu YEDEK_DIR ayarıyla kendisi başlatır.
// Geri yükleme: oyunu durdur → tar -xzf <arşiv> -C <sunucu klasörü> → oyunu başlat (BENIOKU.md)
'use strict';
const fs = require('fs'), path = require('path'), { spawnSync, spawn } = require('child_process'), KAC = 7, AD = /^gunluk-\d{8}\.tar\.gz$/;
const bugun = () => { const d = new Date(), i = n => String(n).padStart(2, '0'); return `${d.getFullYear()}${i(d.getMonth() + 1)}${i(d.getDate())}`; };
function al(hedef, veri, zorla) {
  veri = path.resolve(veri); hedef = path.resolve(hedef); process.umask(0o077); try { require('os').setPriority(19); } catch {}
  if (!fs.existsSync(veri) || !fs.readdirSync(veri).length) return { ok: true, not: 'yedeklenecek veri yok' };
  fs.mkdirSync(hedef, { recursive: true, mode: 0o700 }); const f = path.join(hedef, `gunluk-${bugun()}.tar.gz`); if (fs.existsSync(f) && !zorla) return { ok: true, not: 'bugünün yedeği var', f };
  for (const e of fs.readdirSync(hedef)) if (/^\.gunluk-.*\.yarim$/.test(e)) fs.rmSync(path.join(hedef, e), { force: true }); // yarıda kesilmiş eski deneme
  const g = path.join(hedef, `.gunluk-${process.pid}.yarim`), b = path.basename(veri), hata = m => { fs.rmSync(g, { force: true }); return { ok: false, not: m }; };
  // her dosya sunucuda geçici ada yazılıp tek adımda yerine konur: kopyalanan her dosya tamdır. Yarım (.tmp) dosyalar ve tanı/günlük kayıtları alınmaz
  const t = spawnSync('tar', ['-C', path.dirname(veri), ...['tani', 'yedek', 'sunucu.log'].flatMap(x => ['--exclude', `${b}/${x}`]), '--exclude', '*.tmp', '--exclude', '*.simdi', '-czf', g, b], { encoding: 'utf8' });
  if (t.error) return hata(t.error.message); if (t.status > 1) return hata((t.stderr || '').trim().slice(-300) || 'tar ' + t.status); // 1: okunurken bir dosya değişti (sorun değil)
  const l = spawnSync('tar', ['-tzf', g], { encoding: 'utf8', maxBuffer: 1 << 28 }); if (l.status !== 0) return hata('arşiv okunamadı'); // yazılan arşiv baştan sona okunabiliyor mu
  const say = L => L.filter(x => /hesap\/\d{9}\.json$/.test(x)).length, n = say(l.stdout.split('\n')), h = path.join(veri, 'hesap'), v = fs.existsSync(h) ? say(fs.readdirSync(h).map(x => 'hesap/' + x)) : 0; if (n < v * .99 - 2) return hata(`arşivde ${n}, klasörde ${v} hesap var`);
  fs.chmodSync(g, 0o600); fs.renameSync(g, f); for (const e of fs.readdirSync(hedef).filter(e => AD.test(e)).sort().reverse().slice(KAC)) fs.rmSync(path.join(hedef, e), { force: true }); return { ok: true, not: `${n} hesap yedeklendi`, f }; }
// sunucu içinden (systemd yoksa): saatte bir bakar, o günün yedeği yoksa ayrı süreç başlatır
function zamanla(hedef, veri, ms = +process.env.YEDEK_BAK_MS || 3600000) { let s = null; const bak = () => { if (s || fs.existsSync(path.join(hedef, `gunluk-${bugun()}.tar.gz`))) return; s = spawn(process.execPath, [__filename, hedef, veri], { stdio: ['ignore', 'inherit', 'inherit'] }); const bit = () => { s = null; }; s.on('error', bit); s.on('exit', bit); }; setTimeout(bak, Math.min(ms, 60000)).unref(); setInterval(bak, ms).unref(); }
module.exports = { al, zamanla, KAC };
if (require.main === module) { const A = process.argv.slice(2), z = A.includes('--zorla'), [h, v] = A.filter(a => a !== '--zorla'); if (!h) { console.error('Kullanım: node yedek.js <hedef klasör> [veri klasörü] [--zorla]'); process.exit(1); } const r = al(h, v || process.env.DATA_DIR || path.join(__dirname, 'veri'), z); (r.ok ? console.log : console.error)(new Date().toISOString().slice(0, 19), r.ok ? 'yedek:' : 'YEDEK ALINAMADI:', r.not, r.f || ''); process.exit(r.ok ? 0 : 1); }
