// SON CEPHE – etkinlik: Kızıl GT yarış yolu. Oyuncu UC ile atış yapar; mavi gelirse araba 1 adım, kırmızı gelirse 2 adım ilerler. Yolun sonundaki ödül: Kızıl GT (a.SporAraba).
// Tek doğru kaynak burasıdır: fiyat, çekiliş (crypto.randomInt), adım ve UC sunucuda belirlenir; telefondan yalnız "at" isteği ve istek numarası gelir. UC tek yerde durur (sans.js › a.sans.uc).
// Atış tek adımda (await'siz) biter: aynı anda gelen iki istek ayrı ayrı ödenir, aynı istek numarası ikinci kez gelirse (yanıt yolda kaybolmuştur) yeniden UC alınmaz, aynı sonuç döner.
// Hesap kaydı (a.etk): { p: adım (0…YOL), n: atış sayısı, uc: harcanan toplam, L: [atılan adımlar], son: [[istek numarası, adım, fiyat, eski yer, yeni yer], …], bt: bitiş zamanı }
'use strict';
const crypto = require('crypto'), KDM = require('./kademe.js');
const ODUL = 'a.SporAraba', YOL = 10, FIYAT = [500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 4500, 5000]; // n. atışın fiyatı. Her atış en az 1 adım olduğundan yol en çok YOL atışta biter
const KIRMIZI = 10; // yüzde: 2 adım gelme olasılığı (02.01.2027, kullanıcının isteği: zor çıksın; önceden 50); geri kalanı mavi, 1 adım. Telefona gider ve ekranda yazılır
if (FIYAT.length !== YOL || !KDM.ARAC[ODUL.slice(2)] || !(KIRMIZI > 0 && KIRMIZI < 100)) throw new Error('etkinlik tablosu hatalı');
const tam = (v, ust) => Number.isSafeInteger(v) && v > 0 ? Math.min(v, ust) : 0;

class Etkinlik {
  // C: H, SANS, gunluk(metin), rast(yalnız testte)
  constructor(C) { this.C = C; this.rast = C.rast || crypto.randomInt; }
  al(a) { const e = a.etk; if (!e || typeof e !== 'object' || Array.isArray(e)) return { p: 0, n: 0, uc: 0, L: [], son: [] }; e.p = tam(e.p, YOL); e.n = tam(e.n, YOL); e.uc = tam(e.uc, 9999999); if (!Array.isArray(e.L)) e.L = []; if (!Array.isArray(e.son)) e.son = []; return e; }
  var_(a) { return KDM.hak(a.prof, 'a', ODUL.slice(2)); }
  fiyat(e) { return e.p < YOL ? FIYAT[Math.min(e.n, YOL - 1)] : 0; }
  at(a, no, now = Date.now()) { if (typeof no !== 'string' || !/^[\w-]{8,40}$/.test(no)) return { hata: ['is', 'Geçersiz atış isteği'] }; const e = this.al(a), y = e.son.find(x => x[0] === no); if (y) return { ayni: 1, z: y[1], f: y[2], p0: y[3], p: y[4] };
    if (e.p >= YOL || this.var_(a)) return { hata: ['var', 'Kızıl GT zaten senin'] }; const S = this.C.SANS.al(a), f = this.fiyat(e); if (S.uc < f) return { hata: ['uc', `Yetersiz UC. Bu atış ${f} UC, bakiyen ${S.uc} UC.`] };
    const z = this.rast(100) < KIRMIZI ? 2 : 1, p0 = e.p; S.uc -= f; e.p = Math.min(YOL, p0 + z); e.n++; e.uc += f; e.L.push(z); e.son = [...e.son, [no, z, f, p0, e.p]].slice(-4); a.etk = e; const bitti = e.p >= YOL; if (bitti) { e.bt = now; KDM.hakEkle(a.prof ||= {}, [ODUL]); }
    a.t = now; this.C.H.kirli.add(a); this.C.H.yazSimdi(a); this.C.gunluk?.(`Etkinlik atışı: ${a.gid}, ${f} UC, +${z} adım, ${p0} → ${e.p}${bitti ? ', Kızıl GT verildi (' + e.n + ' atış, ' + e.uc + ' UC)' : ''}`); return { yeni: 1, z, f, p0, p: e.p, bitti: bitti ? 1 : undefined }; }
  ozet(a) { const e = this.al(a); return { uc: this.C.SANS.al(a).uc, hk: a.prof?.hk || [], odul: ODUL, yol: YOL, fiyat: FIYAT, kirmizi: KIRMIZI, p: e.p, n: e.n, har: e.uc, L: e.L, f: this.fiyat(e), var: this.var_(a) ? 1 : 0 }; }
  mesaj(c, m, ack) { const { H } = this.C, a = c.hesap; if (H.dolu('etk' + c.gid, 30, 10000)) return ack(false, 'hiz', 'Çok hızlı, biraz bekle'); H.art('etk' + c.gid, 10000);
    if (m.is === 'al') return ack(true, null, null, this.ozet(a));
    if (m.is === 'at') { const r = this.at(a, m.no); return r.hata ? ack(false, ...r.hata) : ack(true, null, null, { ...this.ozet(a), s: r }); }
    return ack(false, 'is', 'Bilinmeyen istek'); }
}
module.exports = { Etkinlik, ODUL, YOL, FIYAT, KIRMIZI };
