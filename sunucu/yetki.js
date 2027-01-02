// SON CEPHE – hesap yetkileri. Yalnız sunucunun sahibi, sunucuda çalıştırır:
//   node yetki.js ozel ver Esma    özel hesap yapar: özel araçlar, silah ve sandık desenleri açılır
//   node yetki.js ozel al Esma     özel hesaptan çıkarır
//   node yetki.js liste            bütün listeleri gösterir
//   node yetki.js fatih Ali ikili    bu sezon için Fatih yapar (tekli, ikili ya da manga); puan düşerse ya da sezon biterse herkes gibi kaybeder
//   node yetki.js rp baslat         Royale Pass sezonunu başlatır: gece 03.00'te (hemen başlasın: rp baslat hemen). Süren sezonun üstüne yazmaz
//   node yetki.js rp durum          sezonun başlangıç ve bitiş zamanını gösterir
//   node yetki.js seviye Ali 50      seviyeyi 50 yapar (1-100; seviyesi zaten yüksekse dokunmaz)
//   Ad ya da ID yerine kar:Kumru yazılırsa o kişisel karakterin sahibi olan hesap bulunur (karakter-sahipleri.json)
//   node yetki.js yonetici ver Ali   oyun içinden ban ve eşya gönderme yetkisi (geri: yonetici al Ali)
//   node yetki.js yetkili ver Esma   yalnız bakabilir: bildirimleri ve ban listesini görür, maç izler; ban atamaz (geri: yetkili al Esma)
//   node yetki.js esyasifirla Aysun Ahu Ertuğrul Esma Ali   bu hesaplar dışında HERKESİN eşyasını siler (sunucu yeniden başlayınca, bir kez). Biri bulunamazsa hiçbir şey yapmaz
//   node yetki.js esyageri         son sıfırlamayı geri alır (sunucu yeniden başlayınca)
// Kurulum betiği için (her kurulumda çalışabilir, bir kez etki eder; hesap yoksa sessizce geçer):
//   node yetki.js gorsil           sürüm 55'te oyundan kalkan görme özelliğinin eski izin kaydını siler
//   node yetki.js yoneticiilk Ali  yönetici yetkisi hiç yazılmadıysa verir
//   node yetki.js ozelilk Ali Esma her ad için bir kez: hesap varsa özel listeye ekler, sonradan "ozel al" ile çıkarılanı geri eklemez
//   node yetki.js fatihilk Ali Esma  her ad için bir kez: hesap varsa ikilide Fatih yapar
'use strict';
const fs = require('fs'), path = require('path');
const VERI = process.env.DATA_DIR || path.join(__dirname, 'veri'), F = path.join(VERI, 'yetki.json'); let [is, kim, ...ek] = process.argv.slice(2);
const oku = () => { try { return JSON.parse(fs.readFileSync(F, 'utf8')); } catch (e) { if (e.code === 'ENOENT') return null; throw e; } };
const yaz = v => { let s = null; try { s = fs.statSync(VERI); } catch {} fs.writeFileSync(F, JSON.stringify(v), { mode: 0o640 }); if (s && process.getuid?.() === 0) fs.chownSync(F, s.uid, s.gid); };
const bul = k => { if (/^kar:/i.test(k || '')) { const ad = k.slice(4).toLowerCase(); let o = {}; try { o = JSON.parse(fs.readFileSync(path.join(VERI, 'karakter-sahipleri.json'), 'utf8')); } catch {} k = Object.entries(o).find(([n]) => n.toLowerCase() === (ad === 'esma' ? 'askim' : ad))?.[1]; if (!k) return null; } const d = path.join(VERI, 'hesap'); if (!fs.existsSync(d)) return null; for (const f of fs.readdirSync(d)) if (/^\d{9}\.json$/.test(f)) { try { const a = JSON.parse(fs.readFileSync(path.join(d, f), 'utf8')); if (a.gid === k || String(a.ad).toLowerCase() === String(k).toLowerCase()) return a; } catch {} } return null; };
const v = oku() || {}, hata = 'Kullanım: node yetki.js liste  ·  node yetki.js fatih <ad ya da ID> tekli|ikili|manga  ·  node yetki.js seviye <ad ya da ID> 50  ·  node yetki.js ozel|yonetici|yetkili ver|al <ad ya da ID>';
const yok = k => `"${k}" adlı hesap bulunamadı. Önce oyunda bu adla kayıt ol, sonra tekrar çalıştır.`, listele = (b, L) => console.log(b + (L?.length ? '\n' + L.map(g => `  ${bul(g)?.ad || '?'} (${g})`).join('\n') : ' yok'));
if (is === 'liste') { listele('Özel hesaplar:', v.ozel); listele('Yöneticiler:', v.yonetici); listele('Yetkililer (yalnız bakar):', v.yetkili); process.exit(0); }
if (is === 'yoneticiilk') { const a = !Array.isArray(v.yonetici) && kim && bul(kim); if (a) { v.yonetici = [a.gid]; yaz(v); console.log(`${a.ad} (${a.gid}) yönetici yapıldı`); } process.exit(0); }
if (is === 'yonetici') { const [ne, k] = [kim, ek[0]]; if (!['ver', 'al'].includes(ne) || !k) { console.log(hata); process.exit(1); } const a = bul(k); if (!a) { console.log(yok(k)); process.exit(1); }
  v.yonetici = (v.yonetici || []).filter(g => g !== a.gid); if (ne === 'ver') v.yonetici.push(a.gid); yaz(v); console.log(ne === 'al' ? `${a.ad} artık yönetici değil` : `${a.ad} (${a.gid}) yönetici yapıldı`); process.exit(0); }
if (is === 'yetkili') { const [ne, k] = [kim, ek[0]]; if (!['ver', 'al'].includes(ne) || !k) { console.log(hata); process.exit(1); } const a = bul(k); if (!a) { console.log(yok(k)); process.exit(1); }
  v.yetkili = (v.yetkili || []).filter(g => g !== a.gid); if (ne === 'ver') v.yetkili.push(a.gid); yaz(v); console.log(ne === 'al' ? `${a.ad} artık yetkili değil` : `${a.ad} (${a.gid}) yetkili yapıldı: yalnız bakabilir`); process.exit(0); }
if (is === 'fatih') { const a = kim && bul(kim), m = ek[0] || 'ikili'; if (!kim || !['tekli', 'ikili', 'manga', 'tekli1', 'ikili1', 'manga1'].includes(m)) { console.log('Kullanım: node yetki.js fatih <ad ya da ID> tekli|ikili|manga  (1. şahıs için: tekli1|ikili1|manga1)'); process.exit(1); } if (!a) { console.log(yok(kim)); process.exit(1); } (v.fatih ||= {})[a.gid] = [Date.now(), m]; yaz(v); console.log(`${a.ad} (${a.gid}) Fatih yapıldı: ${m}`); process.exit(0); }
if (is === 'seviye') { const n = +ek[0]; if (!kim || !Number.isInteger(n) || n < 1 || n > 100) { console.log('Kullanım: node yetki.js seviye <ad ya da ID> <1-100>'); process.exit(1); } const a = bul(kim); if (!a) { console.log(yok(kim)); process.exit(1); } (v.seviye ||= {})[a.gid] = [Date.now(), n]; yaz(v); console.log(`${a.ad} (${a.gid}) seviye ${n}`); process.exit(0); }
if (is === 'fatihilk') { const bitti = new Set(v.fatihIlk || []); let n = 0; for (const k of [kim, ...ek].filter(Boolean)) { const a = !bitti.has(k.toLowerCase()) && bul(k); if (!a) continue; bitti.add(k.toLowerCase()); (v.fatih ||= {})[a.gid] ||= [Date.now(), 'ikili']; n++; console.log(`${a.ad} (${a.gid}) ikilide Fatih yapıldı`); } if (n) { v.fatihIlk = [...bitti]; yaz(v); } process.exit(0); }
if (is === 'ozelilk') { // ozelIlk: otomatik eklemesi yapılmış adlar. Liste elle yönetiliyorsa dokunulmaz
  if (Array.isArray(v.ozel) && !Array.isArray(v.ozelIlk)) process.exit(0); const bitti = new Set(v.ozelIlk || []); let n = 0;
  for (const k of [kim, ...ek].filter(Boolean)) { const a = !bitti.has(k.toLowerCase()) && bul(k); if (!a) continue; bitti.add(k.toLowerCase()); (v.ozel ||= []).includes(a.gid) || v.ozel.push(a.gid); n++; console.log(`${a.ad} (${a.gid}) özel hesap yapıldı`); }
  if (n) { v.ozelIlk = [...bitti]; yaz(v); } process.exit(0); }
if (is === 'ozel') { const [ne, k] = [kim, ek[0]]; if (!['ver', 'al'].includes(ne) || !k) { console.log(hata); process.exit(1); } const a = bul(k); if (!a) { console.log(yok(k)); process.exit(1); }
  v.ozel = (v.ozel || []).filter(g => g !== a.gid); if (ne === 'ver') v.ozel.push(a.gid); yaz(v); console.log(ne === 'al' ? `${a.ad} özel hesap olmaktan çıkarıldı` : `${a.ad} (${a.gid}) özel hesap yapıldı`); process.exit(0); }
if (is === 'rp') { const R = require('./rp.js'), yazT = t => new Date(t).toLocaleString('tr-TR', { timeZone: 'Europe/Istanbul' }); let st = null; try { st = fs.statSync(VERI); } catch {}
  if (kim === 'baslat') { const r = R.baslat(VERI, { hemen: ek[0] === 'hemen' }); if (r.hata) { console.log(r.hata); process.exit(1); } if (st && process.getuid?.() === 0) fs.chownSync(path.join(VERI, 'rp_sezon.json'), st.uid, st.gid); console.log(`RP ${r.s.no}. sezon: ${yazT(r.s.bas)} – ${yazT(r.s.bit)}. Sunucu 5 saniye içinde görür`); process.exit(0); }
  if (kim === 'durum') { const s = R.oku(VERI); console.log(s ? `RP ${s.no}. sezon: ${yazT(s.bas)} – ${yazT(s.bit)} (${Date.now() < s.bas ? 'bekliyor' : Date.now() < s.bit ? 'açık' : 'bitti'})` : 'RP sezonu başlatılmadı'); process.exit(0); } console.log('Kullanım: node yetki.js rp baslat [hemen]  ·  node yetki.js rp durum'); process.exit(1); }
if (is === 'esyasifirla') { const E = require('./esyasifir.js'), adlar = [kim, ...ek].filter(Boolean); if (!adlar.length) { console.log('Kullanım: node yetki.js esyasifirla <eşyası korunacak ad ya da ID…>'); process.exit(1); } const R = E.bul(VERI, adlar); if (R.hata.length) { console.log(R.hata.join('\n') + '\nHİÇBİR ŞEY DEĞİŞMEDİ. Doğru adı ya da ID numarasını yazıp yeniden çalıştır.'); process.exit(1); }
  if (v.esyaSifir?.t && !fs.existsSync(path.join(VERI, `esya_yedek_${v.esyaSifir.t}.json`))) console.log('Bekleyen eski istek yenisiyle değiştirildi'); const kal = R.KAL.map(a => a.gid), cik = (v.ozel || []).filter(g => !kal.includes(g)); v.esyaSifir = { t: Date.now(), kal }; if (Array.isArray(v.ozel)) v.ozel = v.ozel.filter(g => kal.includes(g)); yaz(v);
  console.log(`Eşyası KORUNACAK ${kal.length} hesap:\n` + R.KAL.map(a => '  ' + R.yz(a)).join('\n') + (R.not.length ? '\n' + R.not.join('\n') : '') + (cik.length ? `\nÖzel hesap listesinden çıkarılan: ${cik.join(', ')}` : '') + `\nÖteki ${R.n - kal.length} hesabın eşyaları, sunucu yeniden başlayınca sıfırlanacak`); process.exit(0); }
if (is === 'esyageri') { const t = v.esyaSifir?.t; if (!t || !fs.existsSync(path.join(VERI, `esya_yedek_${t}.json`))) { console.log('Geri alınacak sıfırlama yok'); process.exit(1); } v.esyaGeri = { t }; yaz(v); console.log('Eşyalar sunucu yeniden başlayınca geri gelecek'); process.exit(0); }
if (is === 'gorsil') { if ('gor' in v) { delete v.gor; yaz(v); console.log('Eski görme izinleri silindi'); } process.exit(0); }
console.log(hata); process.exit(1);
