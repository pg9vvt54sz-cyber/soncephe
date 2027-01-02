// SON CEPHE – bir kerelik eşya sıfırlama (kullanıcının isteği, 2.1.2027): korunan hesaplar dışında herkesin desen, kıyafet, araç, bıçak, eldiven, sandık ve RP eşyaları silinir.
// İsteği yalnız sunucu sahibi yazar (node yetki.js esyasifirla <ad…>, geri almak: node yetki.js esyageri); yetki.json › esyaSifir = { t, kal: [gid…] }. Sunucu onu bir sonraki AÇILIŞTA bir kez uygular.
// Önce her hesabın eşya alanları veri/esya_yedek_<t>.json dosyasına yazılır; bu dosya varsa o istek yapılmış sayılır. UC, seviye, rütbe, rütbe çerçeveleri, istatistik, arkadaş ve klan değişmez.
// Korunanlar eşyalarını korur; eskiden herkese açık olduğu için hesapta yazmayan eşyalar (kademe.js › ACIKTI) da onlara yazılır.
'use strict';
const fs = require('fs'), path = require('path'), KDM = require('./kademe.js');
const ALAN = ['hk', 'sd', 'sk', 'bm', 'ed', 'eq', 'foto', 'pa', 'un', 'cr'], ARSINIF = ['arac', 'sedan', 'jip', 'taksi', 'motor', 'zirh', 'spor'], kop = v => v === undefined ? undefined : JSON.parse(JSON.stringify(v));
const dosya = (veri, t) => path.join(veri, `esya_yedek_${t}.json`), oku = f => { try { return JSON.parse(fs.readFileSync(f, 'utf8')); } catch (e) { if (e.code === 'ENOENT') return null; throw e; } };
function yazTam(f, s) { const g = f + '.tmp', h = fs.openSync(g, 'w', 0o600); try { fs.writeFileSync(h, s); fs.fsyncSync(h); } finally { fs.closeSync(h); } fs.renameSync(g, f); }
// y: yetki.json içeriği, H: hesaplar. Dönüş: yapılan işin kısa özeti (yoksa '')
function uygula(veri, y, H, ozelMi = () => false) {
  const L = [...H.gid.values()], S = y?.esyaSifir, G = y?.esyaGeri, ok = t => Number.isSafeInteger(t) && t > 0, C = [];
  if (S && ok(S.t) && Array.isArray(S.kal) && S.kal.length && !fs.existsSync(dosya(veri, S.t))) { const kal = new Set(S.kal), Y = {};
    for (const a of L) { const p = a.prof || {}; Y[a.gid] = { p: Object.fromEntries(ALAN.filter(k => p[k] !== undefined).map(k => [k, kop(p[k])])), vit: kop(a.sl?.vit), sfRp: a.sfRp }; }
    yazTam(dosya(veri, S.t), JSON.stringify({ t: S.t, kal: S.kal, Y })); let n = 0, k = 0, e = 0;
    for (const a of L) { if (kal.has(a.gid)) { KDM.hakEkle(a.prof ||= {}, KDM.ACIKTI); k++; } else { const p = a.prof; if (p && typeof p === 'object') { e += Array.isArray(p.hk) ? p.hk.length : 0; p.hk = []; if (p.eq && typeof p.eq === 'object') for (const s of ARSINIF) if (p.eq[s] && Object.hasOwn(KDM.ARAC, p.eq[s])) p.eq[s] = ''; KDM.temizle(p, ozelMi(a.gid)); } if (a.sl?.vit) a.sl.vit = null; if (a.rp?.no) a.sfRp = a.rp.no; n++; } H.kirli.add(a); }
    H.yaz(true); C.push(`eşya sıfırlama: ${n} hesap sıfırlandı (${e} eşya), ${k} hesap korundu`); }
  // geri alma: yedekteki seçimler ve eşyalar geri yazılır, sonradan kazanılanlar kalır
  if (G && ok(G.t) && !fs.existsSync(dosya(veri, G.t) + '.geri')) { const D = oku(dosya(veri, G.t)); if (D) { let n = 0; for (const [g, o] of Object.entries(D.Y)) { const a = H.gid.get(g); if (!a || D.kal.includes(g)) continue; const p = a.prof ||= {}, hk = Array.isArray(p.hk) ? p.hk : []; for (const k of ALAN) if (k !== 'hk' && o.p[k] !== undefined) p[k] = o.p[k]; p.hk = []; KDM.hakEkle(p, [...new Set([...(o.p.hk || []), ...hk])]); KDM.temizle(p, ozelMi(g)); if (o.vit) (a.sl ||= {}).vit = o.vit; if (o.sfRp === undefined) delete a.sfRp; else a.sfRp = o.sfRp; H.kirli.add(a); n++; } H.yaz(true); yazTam(dosya(veri, G.t) + '.geri', '1'); C.push(`eşya sıfırlama geri alındı: ${n} hesap`); } }
  return C.join(' · ');
}
// ---- komut satırı (yetki.js): adları hesaplara çevirir. Önce kişisel karakterin sahibi ve kullanıcı adı, ikisi de yoksa oyundaki görünen ad
const duz = s => String(s ?? '').toLocaleLowerCase('tr').replace(/[ıiîâşğüöç]/g, c => ({ ı: 'i', î: 'i', â: 'a', ş: 's', ğ: 'g', ü: 'u', ö: 'o', ç: 'c' })[c] || c).replace(/[^a-z0-9]/g, ''), yz = a => `${a.ad}${a.prof?.name && a.prof.name !== a.ad ? ` (oyunda ${a.prof.name})` : ''} · ID ${a.gid}`;
function bul(veri, adlar) {
  const d = path.join(veri, 'hesap'), A = (fs.existsSync(d) ? fs.readdirSync(d) : []).filter(f => /^\d{9}\.json$/.test(f)).map(f => { try { return JSON.parse(fs.readFileSync(path.join(d, f), 'utf8')); } catch { return null; } }).filter(a => a?.gid), kar = oku(path.join(veri, 'karakter-sahipleri.json')) || {}, KAL = new Map(), hata = [], not = [];
  for (const ad of adlar) { const n = duz(ad), sahip = Object.entries(kar).find(([k]) => duz(k) === (n === 'esma' ? 'askim' : n))?.[1]; let L = A.filter(a => a.gid === ad || a.gid === sahip || duz(a.ad) === n); const gor = A.filter(a => duz(a.prof?.name) === n && !L.includes(a)); if (!L.length && gor.length === 1) L = gor; else if (!L.length && gor.length > 1) { hata.push(`"${ad}" adını taşıyan ${gor.length} hesap var, hangisi olduğu belli değil:\n` + gor.slice(0, 15).map(a => '    ' + yz(a)).join('\n')); continue; } else if (gor.length) not.push(...gor.slice(0, 10).map(a => `  Oyunda "${ad}" görünen başka bir hesap da var, o SIFIRLANACAK: ${yz(a)}`));
    if (!L.length) { const b = A.filter(a => [a.ad, a.prof?.name].some(x => duz(x).includes(n.slice(0, 4)))).slice(0, 15); hata.push(`"${ad}" adlı hesap bulunamadı.` + (b.length ? ' Benzer adlar:\n' + b.map(a => '    ' + yz(a)).join('\n') : '')); continue; } for (const a of L) KAL.set(a.gid, a); }
  return { KAL: [...KAL.values()], hata, not, n: A.length, yz };
}
module.exports = { uygula, bul, duz };
