// Maç başlamadan çıkana eksi puan yazılmaz; uçak kalkınca ya da sayım bitince çıkana yazılır. Çalıştır: node sunucu/testler/sayim_cikis.cjs
'use strict'; process.env.BEKLE_SN = '2'; process.env.ATES_SN = '3';
const { Maclar, hazir } = require('../mac.js'), { Rank } = require('../rank.js'), fs = require('fs'), os = require('os'), path = require('path'); let hata = 0; const uyu = ms => new Promise(r => setTimeout(r, ms));
const RK = new Rank(fs.mkdtempSync(path.join(os.tmpdir(), 'sayim-')), {}), A = new Map(), hesap = g => { let a = A.get(g); if (!a) { a = { gid: g, prof: {} }; RK.al(a).m.tekli.kp = 1500; A.set(g, a); } return a; };
const S = new Maclar({ gunluk() {}, sonucYaz: (a, s) => { a.sonuc = { ...s }; RK.mac(a, s); a.fark = s.kpd; return a.prof; } });
const baglan = g => { const L = []; return { gid: g, hesap: hesap(g), L, kisi: { n: g, ch: 'x', eq: {}, w: null, ds: '', kd: 0, lv: 1 }, ws: { readyState: 1, bufferedAmount: 0, send: v => { if (typeof v === 'string') L.push(JSON.parse(v)); } } }; };
const D = (ad, v, ek) => { if (!v) hata++; console.log(v ? 'GEÇTİ' : 'KALDI', ad, v ? '' : JSON.stringify(ek)); };
const gir = (g, hr) => { const c = baglan(g); if (!S.gir([c], 'tekli', false, hr)) throw Error('giremedi'); return c; }, yazildi = g => hesap(g).sonuc, son = c => c.L.some(m => m.k === 'son'), bekle = async (f, sn) => { for (let i = 0; i < sn * 20 && !f(); i++) await uyu(50); return f(); };
(async () => { await hazir;
  for (const hr of ['canakkale', 'ada']) { const n = k => hr + k, uzakta = hr === 'ada';
    const a = gir(n(1), hr), b = gir(n(2), hr), c = gir(n(3), hr), d = gir(n(4), hr), e = gir(n(5), hr), m = b.mac; D(hr + ': sayım ya da bekleme sürüyor', a.birim && m.sayimda(a.birim), m.faz);
    S.cik(a); D(hr + ': sayımda çıkana sonuç ve puan yazılmaz', !yazildi(n(1)) && !son(a) && !a.mac && hesap(n(1)).rank.m.tekli.kp === 1500, yazildi(n(1)));
    c.yumusak = d.yumusak = 1; const dm = d.birim; S.kopan(c); S.kopan(d); const cu = m.gercek.find(u => u.gid === n(3)); D(hr + ': kopan işaretlendi', cu.muaf === 1, cu.muaf); const d2 = baglan(n(4)); S.bagla(d2, { m, u: dm }); D(hr + ': dönen oyuncunun işareti kalkar', dm.muaf === 0);
    await bekle(() => m.faz === 'savas' && !m.sayimda(b.birim), uzakta ? 8 : 8); for (const u of m.gercek) u.kor = 0; D(hr + ': maç başladı', m.faz === 'savas' && !m.sayimda(b.birim), [m.faz, m.t]);
    S.cik(b); D(hr + ': maç başlayınca çıkan kaybeder', yazildi(n(2))?.terk && hesap(n(2)).fark < 0 && son(b), yazildi(n(2))); S.cik(d2); D(hr + ': kopup dönen, maçtan çıkarsa kaybeder', hesap(n(4)).fark < 0, yazildi(n(4)));
    m.ele(cu, null, 'terk'); m.sonuc(cu, 90, false); D(hr + ': sayımda kopup dönmeyen eksi almaz', yazildi(n(3))?.muaf && hesap(n(3)).fark === 0 && hesap(n(3)).rank.m.tekli.kp === 1500, [yazildi(n(3)), hesap(n(3)).fark]); m.kapat('deneme'); D(hr + ': maç kapanınca da sayımda çıkana yazılmaz', !yazildi(n(1))); }
  console.log(hata ? 'SONUÇ: ' + hata + ' hata' : 'SONUÇ: sorun yok'); process.exit(hata ? 1 : 0); })();
