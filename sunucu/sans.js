// SON CEPHE – Mağaza sandığı (eski adı şans sandığı): UC bakiyesi, çekiliş ve UC kazanma yolları. UC ayrıca yönetici onayıyla paket olarak yüklenir (uc.js).
// Tek doğru kaynak burasıdır: bakiye ve çıkan eşya sunucuda belirlenir (crypto.randomInt), telefondan gelen hiçbir sayı okunmaz. Çekiliş tek adımda (await'siz) biter:
// aynı anda gelen iki istek birbirinin parasını harcayamaz; aynı istek numarası ikinci kez gelirse (yanıt yolda kaybolmuştur) yeniden ücret alınmaz, aynı sonuç döner.
// Hesap kaydı (a.sans): { uc, gun: son günlük hediyenin günü, mg/mk: 148 ve öncesinde maçlardan o gün kazanılan (artık kullanılmaz), n: toplam çevirme, son: { no, S, t } }. Çıkan eşya hesabın hk listesine yazılır (kademe.js › hakEkle).
'use strict';
const crypto = require('crypto'), KDM = require('./kademe.js');
// 1 ve 5 açılış; 10'lu yalnız önceki uygulama sürümleri içindir, yeni sürümlerde düğmesi yoktur
const FIYAT = { 1: 60, 5: 250, 10: 500 }, UST = 9999999, PAY = 100000;
// Olasılıklar (yüz binde). Her eşyanın kendi payı vardır (LISTE: [anahtar, nadirlik, pay]); geri kalanı teselli UC'dir. İADE: aynı eşya yeniden çıkınca geri verilen UC. Hepsi telefona gider ve sayfada yazılır.
// Kullanıcının isteği (30.12.2026): Buz Diyarı ve Maskara kırmızı ve çok az çıkar; dört kıyafet (iki kadın, iki erkek) biraz daha sık; asker tişörtü, şortu ve eteği sık. Sonradan Türk çantası (Ay Yıldız) eklendi.
// Silah olarak yalnız o ikisi vardır; öteki silah desenleri, bıçaklar, araç ve ganimet sandığı desenleri Mağaza'da çıkmaz (sahip olanda ve yöneticinin gönderdiğinde açık kalır). Telefondaki eşi: web/desen.js › magazada
const OZEL_PAY = { 'y.kostum.atesperisi': 500, 'y.kostum.gecekralicesi': 500, 'y.kostum.zumrutfiravun': 500, 'y.kostum.buzkuzgunu': 500, 'y.canta.turk': 1000 }, KAMU = /^y\.(ust\.k|pantolon\.[kg])_/, KAMU_PAY = { 1: 1250, 2: 750 };
const KALAN = { 4: 800, 3: 2000, 2: 7000, 1: 9000 }; // öteki eşyalar: nadirliğin toplam payı, aynı nadirliktekiler arasında eşit bölünür
const TESELLI_P = [[20, .06], [15, .14], [10, .30], [5, .50]], IADE = { 1: 10, 2: 20, 3: 40, 4: 150, 5: 500 };
const KAZANC = { ilk: 500, gun: 60 }; // maçlar UC vermez (149, kullanıcının isteği): UC yalnız ilk giriş, günlük giriş, RP ödülü, şans sandığı ve onaylanan paketten gelir
const tablo = (h, T, sart = x => x[1]) => Object.keys(T).filter(k => sart(T[k]).sn > 0 && !sart(T[k]).kl && !sart(T[k]).yok).map(k => [h + '.' + k, sart(T[k]).sn]);
const TUM = [...tablo('o', KDM.OZEL_SN, x => x), ...tablo('e', KDM.ELDIVEN), ...tablo('y', KDM.GIYSI, x => x)];
/* (159) eşyalar oyundan kalkınca sandık boş kalır: o zaman çevirme kapalıdır, UC harcanmaz (cevir) */ const BOS = !TUM.length, OZ = k => OZEL_PAY[k] || 0, OTE = { 1: [], 2: [], 3: [], 4: [], 5: [] }; for (const [k, sn] of TUM) if (!OZ(k) && !KAMU.test(k)) OTE[sn].push(k);
const LISTE = TUM.map(([k, sn]) => [k, sn, OZ(k) || (KAMU.test(k) ? KAMU_PAY[sn] : Math.floor(KALAN[sn] / OTE[sn].length))]); // artan pay teselliye kalır
const ORAN = { 5: 0, 4: 0, 3: 0, 2: 0, 1: 0 }; for (const [, sn, p] of LISTE) ORAN[sn] += p;
const TESELLI = (() => { const k = PAY - LISTE.reduce((a, x) => a + x[2], 0), L = TESELLI_P.map(([u, o]) => [u, Math.floor(k * o)]); L[3][1] += k - L.reduce((a, x) => a + x[1], 0); return L; })();
{ const t = [...LISTE.map(x => x[2]), ...TESELLI.map(x => x[1])]; if (t.reduce((a, b) => a + b, 0) !== PAY || t.some(p => !(Number.isInteger(p) && p > 0)) || OTE[5].length) throw new Error('Mağaza sandığı oranları hatalı'); }

// tek çekiliş: { k, sn } eşya ya da { uc } teselli
function cek(rast = crypto.randomInt) { let r = rast(PAY); for (const [k, sn, p] of LISTE) { if (r < p) return { k, sn }; r -= p; } for (const [uc, p] of TESELLI) { if (r < p) return { uc }; r -= p; } }

// ---- v37 ve öncesinin seviye/rütbe kilitleri (değişmez): oyuncu o gün açmış olduğu eşyayı kaybetmesin diye bir kez hesaba yazılır
const ESKI = { d: { bayrak: { sv: 3 }, col: { sv: 6 }, gece: { kd: 1 }, neon: { kd: 2 }, yildirim: { kd: 3 }, fatih: { kd: 5 }, safak: { sv: 5 }, kaplan: { sv: 8 }, gumus: { sv: 9 }, zumrut: { sv: 10 }, okyanus: { sv: 12 }, zehir: { sv: 15 }, cini: { kd: 1 }, kiraz: { kd: 1 }, yakut: { kd: 2 }, kuzey: { kd: 3 }, mermer: { kd: 3 }, galaksi: { kd: 4 }, lav: { kd: 4 } },
  b: { avci: { sv: 4 }, kelebek: { sv: 8 }, pala: { kd: 1 } }, e: { bayrak: { sv: 3 }, kaplan: { sv: 4 }, safak: { sv: 6 }, okyanus: { sv: 9 }, cini: { kd: 1 }, gece: { kd: 1 }, neon: { kd: 2 }, yakut: { kd: 2 }, kuzey: { kd: 3 }, fatih: { kd: 5 } },
  y: { ...Object.fromEntries(Object.entries({ gece: 2, sehir: 3, kar: 4, deniz: 6, bordo: 8 }).flatMap(([r, sv]) => ['set', 'ust', 'pantolon', 'ayakkabi', 'eldiven'].map(k => [k + '.' + r, { sv }]))), 'kask.gece': { sv: 2 }, 'kask.kar': { sv: 4 }, 'maske.gaz': { sv: 2 }, 'gozluk.altin': { sv: 5 }, 'canta.kucuk_siyah': { sv: 2 }, 'canta.buyuk_col': { sv: 3 }, 'canta.buyuk_siyah': { sv: 4 }, 'parasut.kum': { sv: 2 }, 'parasut.lacivert': { sv: 3 }, 'parasut.bayrak': { sv: 5 }, 'parasut.turuncu': { sv: 7 }, 'aksesuar.mermi': { sv: 3 } } };
ESKI.k = { ...ESKI.d, gece: { sv: 4 }, altin: { kd: 2 }, neon: { kd: 3 } }; // öteki sandıkların kuralı desenle aynıydı
const eskiHak = p => { const sv = Number.isFinite(p?.level) ? p.level : 1, kd = KDM.KILIT[KDM.enGrup(p)] ?? 0, L = []; for (const h in ESKI) for (const k in ESKI[h]) { const s = ESKI[h][k]; if (sv >= (s.sv || 0) && kd >= (s.kd || 0)) L.push(h + '.' + k); } return L; };

const gunNo = t => Math.floor((t + 3 * 3600000) / 86400000); // Türkiye günü
const tam = v => Number.isSafeInteger(v) && v > 0 ? Math.min(v, UST) : 0, sayi = v => Number.isFinite(v) && v > 0 ? v : 0;

class Sans {
  // C: H (hesaplar), ozelMi(gid), gunluk(metin)
  constructor(C) { this.C = C; let n = 0; let o = 0; for (const a of C.H.gid.values()) { if (this.goc(a)) n++; if (this.ozelGoc(a)) o++; } if (o) { C.H.yaz(true); C.gunluk?.(`${o} hesabın takılı Buz Diyarı / Maskara deseni hesabına yazıldı`); } if (n) { C.H.yaz(true); C.gunluk?.(`${n} hesabın seviye ve rütbeyle açılmış eşyaları kalıcı hale getirildi`); } }
  // hesap başına bir kez (a.hkg): o anki seviye/rütbe hakları hk'ya yazılır
  goc(a) { if (a.hkg) return false; if (a.prof && typeof a.prof === 'object') KDM.hakEkle(a.prof, eskiHak(a.prof)); a.hkg = 1; this.C.H.kirli.add(a); return true; }
  // hesap başına bir kez (a.hko): Buz Diyarı ve Maskara herkese açıkken silahına takan ya da vitrinine koyan oyuncu desenini kaybetmez. Sandıkla birlikte ilk açılışta çalışır; sonradan açılan hesapta hak doğmaz (telefondan gelen seçim hiç yazılmamıştır)
  ozelGoc(a) { if (a.hko) return false; a.hko = 1; this.C.H.kirli.add(a); const L = Object.keys(KDM.OZEL_SN).filter(id => { if (KDM.OZEL_SN[id].kl || KDM.OZEL_SN[id].yok) return false; const g = id.split('.')[0]; return a.prof?.sd?.[g] === id || Array.isArray(a.sl?.vit?.r) && a.sl.vit.r.includes(g + '|' + id); }); if (!L.length) return false; return KDM.hakEkle(a.prof ||= {}, L.map(id => 'o.' + id)).length > 0; }
  // cüzdan: bozuk alanlar sıfırlanır, hiçbir değer telefondan gelmez
  al(a) { this.goc(a); a.hko ||= 1; let S = a.sans; if (S && typeof S === 'object' && !Array.isArray(S)) { S.uc = tam(S.uc); S.gun = tam(S.gun); S.mg = tam(S.mg); S.mk = tam(S.mk); S.n = tam(S.n); return S; }
    const ilk = S === undefined; S = a.sans = { uc: 0, gun: 0, mg: 0, mk: 0, n: 0 }; if (ilk) S.ilk = 1; this.C.H.kirli.add(a); return S; }
  ekle(a, n) { const S = this.al(a); S.uc = Math.min(UST, S.uc + tam(n)); this.C.H.kirli.add(a); return S.uc; }
  // oyuna giriş: ilk giriş hediyesi (bir kez) ve günlük giriş (Türkiye gününe göre günde bir; saat geri alınırsa yeniden verilmez)
  girdi(a, now = Date.now()) { const S = this.al(a), K = [], g = gunNo(now); if (S.ilk) { delete S.ilk; this.ekle(a, KAZANC.ilk); K.push(['ilk', KAZANC.ilk]); } if (g > S.gun) { S.gun = g; this.ekle(a, KAZANC.gun); K.push(['gun', KAZANC.gun]); } return { uc: S.uc, K }; }
  // çevirme. no: isteğin telefonda üretilen numarası
  cevir(a, n, no) { const f = n === 1 || n === 5 || n === 10 ? FIYAT[n] : 0; if (!f || typeof no !== 'string' || !/^[\w-]{8,40}$/.test(no)) return { hata: ['is', 'Geçersiz çevirme isteği'] }; const S = this.al(a);
    if (S.son?.no === no) return { uc: S.uc, S: S.son.S, hk: a.prof?.hk || [] }; if (BOS) return { hata: ['bos', 'Mağazada şu an satılan eşya yok'] }; if (S.uc < f) return { hata: ['uc', `Yeterli UC yok (${S.uc}/${f})`] };
    S.uc -= f; const oz = this.C.ozelMi?.(a.gid), p = a.prof ||= {}, L = []; for (let i = 0; i < n; i++) { const r = cek(); if (r.k) { if (oz || p.hk?.includes?.(r.k)) r.iade = IADE[r.sn]; else KDM.hakEkle(p, [r.k]); } S.uc = Math.min(UST, S.uc + (r.uc || r.iade || 0)); L.push(r); }
    S.n += n; S.son = { no, S: L, t: Date.now() }; this.C.H.kirli.add(a); return { uc: S.uc, S: L, hk: p.hk || [] }; }
  ozet(a) { const S = this.al(a); return { uc: S.uc, fiyat: FIYAT, pay: PAY, oran: ORAN, teselli: TESELLI, iade: IADE, kazanc: KAZANC, L: LISTE, hk: a.prof?.hk || [] }; }
  mesaj(c, m, ack) { const { H } = this.C, a = c.hesap; if (H.dolu('sa' + c.gid, 30, 10000)) return ack(false, 'hiz', 'Çok hızlı, biraz bekle'); H.art('sa' + c.gid, 10000);
    if (m.is === 'al') { const { K } = this.girdi(a); return ack(true, null, null, { ...this.ozet(a), K }); }
    if (m.is === 'cevir') { const r = this.cevir(a, m.n, m.no); return r.hata ? ack(false, ...r.hata) : ack(true, null, null, r); }
    return ack(false, 'is', 'Bilinmeyen istek'); }
}
module.exports = { Sans, eskiHak, cek, LISTE, ORAN, TESELLI, IADE, FIYAT, KAZANC, PAY, gunNo };
