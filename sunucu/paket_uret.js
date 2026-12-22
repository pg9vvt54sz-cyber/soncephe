// SON CEPHE – kaynak listesi (paket.json) üretici.
// Uygulamalar (Windows, Android, iPhone) açılışta bu listeye bakar ve yalnız özeti değişen dosyaları indirir.
// Kullanım: node paket_uret.js <web klasörü> [sürüm adı]      (kurulum.sh ve uygulama/hazirla.sh kendisi çalıştırır)
// Liste geçici dosyaya yazılıp tek adımda yerine konur: hiçbir an yarım liste yayınlanmaz.
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
// Kabuk sürümü: bu kaynakların çalışması için gereken EN DÜŞÜK uygulama kabuğu (uygulama/ortak/guncelle.js içindeki KABUK).
// Yalnız eski APK / IPA / EXE yeni kaynaklarla çalışamayacaksa artırılır; o zaman eski uygulamalar "yeni uygulamayı kur" der.
const KABUK = 1;
const DISLA = new Set(['paket.json', 'config.js', 'sw.js']); // liste kendisi; uygulamanın kendi sunucu adresi; yalnız tarayıcı için
const UZANTI = /\.(js|mjs|json|html|css|png|jpe?g|webp|svg|ico|mp3|ogg|opus|m4a|wav|woff2?|wasm|ktx2|glb|bin|md|txt)$/i; // uygulamanın kabul ettiği türler (guncelle.js ile aynı)
const YOL = /^[A-Za-z0-9_][A-Za-z0-9_.-]*(\/[A-Za-z0-9_][A-Za-z0-9_.-]*)*$/, sha = b => crypto.createHash('sha256').update(b).digest('hex');
const kimlik = d => sha(Buffer.from(Object.keys(d).sort().map(k => `${k} ${d[k][0]} ${d[k][1]}\n`).join(''))).slice(0, 16);

function uret(kok, ad = '') {
  kok = path.resolve(kok); let eski = {}; try { eski = JSON.parse(fs.readFileSync(path.join(kok, 'paket.json'), 'utf8')); } catch {}
  const L = []; (function gez(d, on) { for (const e of fs.readdirSync(d, { withFileTypes: true })) { if (e.name.startsWith('.') || (!on && e.name === 'indir')) continue; // indir/: sunucuda derlenen APK
    const y = on + e.name, t = path.join(d, e.name), st = fs.statSync(t); if (st.isDirectory()) gez(t, y + '/'); else if (st.isFile() && !DISLA.has(y)) L.push([y, t]); } })(kok, '');
  const d = {}; let toplam = 0; ad = ad || new Date().toISOString().slice(0, 16);
  for (const [y, t] of L.sort((a, b) => a[0] < b[0] ? -1 : 1)) { if (!UZANTI.test(y)) { if (!/LICENSE$|\.(gz|br)$/.test(y)) console.error('Listeye alınmadı (bilinmeyen tür): ' + y); continue; } if (!YOL.test(y)) throw new Error('Dosya adı uygun değil (harf, rakam, _ . - olmalı): ' + y); const b = fs.readFileSync(t), h = sha(b), e = eski.dosyalar?.[y]; toplam += b.length; d[y] = [b.length, h, e && e[1] === h && e[2] ? e[2] : ad]; }
  if (!d['index.html'] || !d['game.js']) throw new Error('Oyun dosyaları bulunamadı: ' + kok);
  const o = { bicim: 1, surum: kimlik(d), ad, kabuk: KABUK, toplam, dosyalar: d }; // dosya: [boyut, SHA-256, içeriğinin değiştiği sürüm]
  const g = path.join(kok, '.paket.' + process.pid), f = fs.openSync(g, 'w', 0o644); fs.writeFileSync(f, JSON.stringify(o)); fs.fsyncSync(f); fs.closeSync(f); fs.renameSync(g, path.join(kok, 'paket.json')); return o;
}
module.exports = { uret, kimlik, KABUK };
if (require.main === module) { const [, , k, ad] = process.argv; if (!k) { console.error('Kullanım: node paket_uret.js <web klasörü> [sürüm adı]'); process.exit(1); } try { const o = uret(k, ad); console.log(`Kaynak listesi hazır: sürüm ${o.surum}, ${Object.keys(o.dosyalar).length} dosya, ${(o.toplam / 1e6).toFixed(1)} MB`); } catch (e) { console.error('Kaynak listesi üretilemedi:', e.message); process.exit(1); } }
