// SON CEPHE – hesap yetkileri. Yalnız sunucunun sahibi, sunucuda çalıştırır:
//   node yetki.js ver Ali          görme yetkisi verir (kullanıcı adı ya da 9 haneli oyuncu ID)
//   node yetki.js al Ali           görme yetkisini geri alır
//   node yetki.js ozel ver Esma    özel hesap yapar: özel araçlar, silah ve sandık desenleri açılır
//   node yetki.js ozel al Esma     özel hesaptan çıkarır
//   node yetki.js liste            bütün listeleri gösterir
//   node yetki.js yonetici ver Ali   oyun içinden ban ve eşya gönderme yetkisi (geri: yonetici al Ali)
// Kurulum betiği için (her kurulumda çalışabilir, bir kez etki eder; hesap yoksa sessizce geçer):
//   node yetki.js ilk Ali          görme yetkisi hiç yazılmadıysa verir
//   node yetki.js yoneticiilk Ali  yönetici yetkisi hiç yazılmadıysa verir
//   node yetki.js ozelilk Ali Esma her ad için bir kez: hesap varsa özel listeye ekler, sonradan "ozel al" ile çıkarılanı geri eklemez
'use strict';
const fs = require('fs'), path = require('path');
const VERI = process.env.DATA_DIR || path.join(__dirname, 'veri'), F = path.join(VERI, 'yetki.json'); let [is, kim, ...ek] = process.argv.slice(2);
const oku = () => { try { return JSON.parse(fs.readFileSync(F, 'utf8')); } catch (e) { if (e.code === 'ENOENT') return null; throw e; } };
const yaz = v => { let s = null; try { s = fs.statSync(VERI); } catch {} fs.writeFileSync(F, JSON.stringify(v), { mode: 0o640 }); if (s && process.getuid?.() === 0) fs.chownSync(F, s.uid, s.gid); };
const bul = k => { const d = path.join(VERI, 'hesap'); if (!fs.existsSync(d)) return null; for (const f of fs.readdirSync(d)) if (/^\d{9}\.json$/.test(f)) { try { const a = JSON.parse(fs.readFileSync(path.join(d, f), 'utf8')); if (a.gid === k || String(a.ad).toLowerCase() === String(k).toLowerCase()) return a; } catch {} } return null; };
const v = oku() || {}, hata = 'Kullanım: node yetki.js ver|al|liste <ad ya da ID>  ·  node yetki.js ozel|yonetici ver|al <ad ya da ID>';
const yok = k => `"${k}" adlı hesap bulunamadı. Önce oyunda bu adla kayıt ol, sonra tekrar çalıştır.`, listele = (b, L) => console.log(b + (L?.length ? '\n' + L.map(g => `  ${bul(g)?.ad || '?'} (${g})`).join('\n') : ' yok'));
if (is === 'liste') { listele('Görme yetkisi:', v.gor); listele('Özel hesaplar:', v.ozel); listele('Yöneticiler:', v.yonetici); process.exit(0); }
if (is === 'yoneticiilk') { const a = !Array.isArray(v.yonetici) && kim && bul(kim); if (a) { v.yonetici = [a.gid]; yaz(v); console.log(`${a.ad} (${a.gid}) yönetici yapıldı`); } process.exit(0); }
if (is === 'yonetici') { const [ne, k] = [kim, ek[0]]; if (!['ver', 'al'].includes(ne) || !k) { console.log(hata); process.exit(1); } const a = bul(k); if (!a) { console.log(yok(k)); process.exit(1); }
  v.yonetici = (v.yonetici || []).filter(g => g !== a.gid); if (ne === 'ver') v.yonetici.push(a.gid); yaz(v); console.log(ne === 'al' ? `${a.ad} artık yönetici değil` : `${a.ad} (${a.gid}) yönetici yapıldı`); process.exit(0); }
if (is === 'ozelilk') { // ozelIlk: otomatik eklemesi yapılmış adlar. Liste elle yönetiliyorsa dokunulmaz
  if (Array.isArray(v.ozel) && !Array.isArray(v.ozelIlk)) process.exit(0); const bitti = new Set(v.ozelIlk || []); let n = 0;
  for (const k of [kim, ...ek].filter(Boolean)) { const a = !bitti.has(k.toLowerCase()) && bul(k); if (!a) continue; bitti.add(k.toLowerCase()); (v.ozel ||= []).includes(a.gid) || v.ozel.push(a.gid); n++; console.log(`${a.ad} (${a.gid}) özel hesap yapıldı`); }
  if (n) { v.ozelIlk = [...bitti]; yaz(v); } process.exit(0); }
if (is === 'ozel') { const [ne, k] = [kim, ek[0]]; if (!['ver', 'al'].includes(ne) || !k) { console.log(hata); process.exit(1); } const a = bul(k); if (!a) { console.log(yok(k)); process.exit(1); }
  v.ozel = (v.ozel || []).filter(g => g !== a.gid); if (ne === 'ver') v.ozel.push(a.gid); yaz(v); console.log(ne === 'al' ? `${a.ad} özel hesap olmaktan çıkarıldı` : `${a.ad} (${a.gid}) özel hesap yapıldı`); process.exit(0); }
if (!['ver', 'al', 'ilk'].includes(is) || !kim) { console.log(hata); process.exit(1); }
if (is === 'ilk' && Array.isArray(v.gor)) process.exit(0); v.gor ||= [];
const a = bul(kim); if (!a) { console.log(yok(kim)); process.exit(is === 'ilk' ? 0 : 1); }
v.gor = v.gor.filter(g => g !== a.gid); if (is !== 'al') v.gor.push(a.gid); yaz(v); console.log(is === 'al' ? `${a.ad} hesabının görme yetkisi kaldırıldı` : `${a.ad} (${a.gid}) hesabına görme yetkisi verildi`);
