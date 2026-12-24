// SON CEPHE – şans sandığı: UC bakiyesi, çekiliş ve UC kazanma yolları. UC ayrıca yönetici onayıyla paket olarak yüklenir (uc.js).
// Tek doğru kaynak burasıdır: bakiye ve çıkan eşya sunucuda belirlenir (crypto.randomInt), telefondan gelen hiçbir sayı okunmaz. Çekiliş tek adımda (await'siz) biter:
// aynı anda gelen iki istek birbirinin parasını harcayamaz; aynı istek numarası ikinci kez gelirse (yanıt yolda kaybolmuştur) yeniden ücret alınmaz, aynı sonuç döner.
// Hesap kaydı (a.sans): { uc, gun: son günlük hediyenin günü, mg/mk: maçlardan bugün kazanılan, n: toplam çevirme, son: { no, S, t } }. Çıkan eşya hesabın hk listesine yazılır (kademe.js › hakEkle).
'use strict';
const crypto = require('crypto'), KDM = require('./kademe.js');
const FIYAT = { 1: 60, 10: 500 }, UST = 9999999, PAY = 10000;
// Olasılıklar (on binde): eşya toplam %10, geri kalanı teselli UC. İADE: aynı eşya yeniden çıkınca geri verilen UC. Ödül listesiyle birlikte telefona gider ve sayfada yazılır.
const ORAN = { 4: 30, 3: 120, 2: 250, 1: 600 }, TESELLI = [[20, 500], [15, 1200], [10, 2800], [5, 4500]], IADE = { 1: 10, 2: 20, 3: 40, 4: 100 };
const KAZANC = { ilk: 500, gun: 60, macGun: 200, bitir: 5, oldurme: 3, bot: 1, oldurmeEn: 15, ilk10: 10, birinci: 25, kale: 3, kaleZafer: 5 };
const tablo = (h, T, sart = x => x[1]) => Object.keys(T).filter(k => sart(T[k]).sn > 0).map(k => [h + '.' + k, sart(T[k]).sn]);
const LISTE = [...tablo('d', KDM.DESEN), ...tablo('a', KDM.ARAC, x => x), ...tablo('k', KDM.KASA), ...tablo('b', KDM.BICAK), ...tablo('e', KDM.ELDIVEN), ...tablo('y', KDM.GIYSI, x => x)];
const HAVUZ = { 1: [], 2: [], 3: [], 4: [] }; for (const [k, sn] of LISTE) HAVUZ[sn].push(k);
{ const t = Object.values(ORAN).reduce((a, b) => a + b, 0) + TESELLI.reduce((a, x) => a + x[1], 0); if (t !== PAY || Object.values(HAVUZ).some(L => !L.length)) throw new Error('şans sandığı oranları hatalı: ' + t); }

// tek çekiliş: { k, sn } eşya ya da { uc } teselli
function cek(rast = crypto.randomInt) { let r = rast(PAY); for (const sn of [4, 3, 2, 1]) { if (r < ORAN[sn]) return { k: HAVUZ[sn][rast(HAVUZ[sn].length)], sn }; r -= ORAN[sn]; } for (const [uc, p] of TESELLI) { if (r < p) return { uc }; r -= p; } }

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
  constructor(C) { this.C = C; let n = 0; for (const a of C.H.gid.values()) if (this.goc(a)) n++; if (n) { C.H.yaz(true); C.gunluk?.(`${n} hesabın seviye ve rütbeyle açılmış eşyaları kalıcı hale getirildi`); } }
  // hesap başına bir kez (a.hkg): o anki seviye/rütbe hakları hk'ya yazılır
  goc(a) { if (a.hkg) return false; if (a.prof && typeof a.prof === 'object') KDM.hakEkle(a.prof, eskiHak(a.prof)); a.hkg = 1; this.C.H.kirli.add(a); return true; }
  // cüzdan: bozuk alanlar sıfırlanır, hiçbir değer telefondan gelmez
  al(a) { this.goc(a); let S = a.sans; if (S && typeof S === 'object' && !Array.isArray(S)) { S.uc = tam(S.uc); S.gun = tam(S.gun); S.mg = tam(S.mg); S.mk = tam(S.mk); S.n = tam(S.n); return S; }
    const ilk = S === undefined; S = a.sans = { uc: 0, gun: 0, mg: 0, mk: 0, n: 0 }; if (ilk) S.ilk = 1; this.C.H.kirli.add(a); return S; }
  ekle(a, n) { const S = this.al(a); S.uc = Math.min(UST, S.uc + tam(n)); this.C.H.kirli.add(a); return S.uc; }
  // oyuna giriş: ilk giriş hediyesi (bir kez) ve günlük giriş (Türkiye gününe göre günde bir; saat geri alınırsa yeniden verilmez)
  girdi(a, now = Date.now()) { const S = this.al(a), K = [], g = gunNo(now); if (S.ilk) { delete S.ilk; this.ekle(a, KAZANC.ilk); K.push(['ilk', KAZANC.ilk]); } if (g > S.gun) { S.gun = g; this.ekle(a, KAZANC.gun); K.push(['gun', KAZANC.gun]); } return { uc: S.uc, K }; }
  bugun(S, now) { const g = gunNo(now); if (g > S.mg) { S.mg = g; S.mk = 0; } return S.mk; }
  // maç sonucu: sayılar maç sunucusundan gelir. Erken ayrılana ve sunucu hatasıyla kapanan maça UC yok; günde en çok KAZANC.macGun
  mac(a, s, now = Date.now()) { const S = this.al(a), Z = KAZANC, once = this.bugun(S, now); let n = 0; if (!s.terk && !s.puansiz) { const gk = Math.min(sayi(s.kills), sayi(s.gk)), bk = sayi(s.kills) - gk, yeter = sayi(s.surv) >= 180;
      if (s.arena) n = (yeter ? Z.kale + (s.won ? Z.kaleZafer : 0) : 0) + Math.min(5, gk);
      else n = (yeter ? Z.bitir + (s.won ? Z.birinci : 0) + (s.place <= 10 && s.takim >= 20 ? Z.ilk10 : 0) : 0) + Math.min(Z.oldurmeEn, gk * Z.oldurme + bk * Z.bot); }
    n = Math.max(0, Math.min(Math.floor(n), Z.macGun - once)); S.mk += n; s.uc = n; s.ucB = this.ekle(a, n); if (S.mk >= Z.macGun) s.ucS = 1; const h = a.prof?.history?.[0]; if (h) h.uc = n; return n; } // maç geçmişinde de görünür
  // çevirme. no: isteğin telefonda üretilen numarası
  cevir(a, n, no) { const f = n === 1 || n === 10 ? FIYAT[n] : 0; if (!f || typeof no !== 'string' || !/^[\w-]{8,40}$/.test(no)) return { hata: ['is', 'Geçersiz çevirme isteği'] }; const S = this.al(a);
    if (S.son?.no === no) return { uc: S.uc, S: S.son.S, hk: a.prof?.hk || [] }; if (S.uc < f) return { hata: ['uc', `Yeterli UC yok (${S.uc}/${f})`] };
    S.uc -= f; const oz = this.C.ozelMi?.(a.gid), p = a.prof ||= {}, L = []; for (let i = 0; i < n; i++) { const r = cek(); if (r.k) { if (oz || p.hk?.includes?.(r.k)) r.iade = IADE[r.sn]; else KDM.hakEkle(p, [r.k]); } S.uc = Math.min(UST, S.uc + (r.uc || r.iade || 0)); L.push(r); }
    S.n += n; S.son = { no, S: L, t: Date.now() }; this.C.H.kirli.add(a); return { uc: S.uc, S: L, hk: p.hk || [] }; }
  ozet(a, now = Date.now()) { const S = this.al(a); return { uc: S.uc, mk: this.bugun(S, now), fiyat: FIYAT, oran: ORAN, teselli: TESELLI, iade: IADE, kazanc: KAZANC, L: LISTE, hk: a.prof?.hk || [] }; }
  mesaj(c, m, ack) { const { H } = this.C, a = c.hesap; if (H.dolu('sa' + c.gid, 30, 10000)) return ack(false, 'hiz', 'Çok hızlı, biraz bekle'); H.art('sa' + c.gid, 10000);
    if (m.is === 'al') { const { K } = this.girdi(a); return ack(true, null, null, { ...this.ozet(a), K }); }
    if (m.is === 'cevir') { const r = this.cevir(a, m.n, m.no); return r.hata ? ack(false, ...r.hata) : ack(true, null, null, r); }
    return ack(false, 'is', 'Bilinmeyen istek'); }
}
module.exports = { Sans, eskiHak, cek, LISTE, HAVUZ, ORAN, TESELLI, IADE, FIYAT, KAZANC, PAY, gunNo };
