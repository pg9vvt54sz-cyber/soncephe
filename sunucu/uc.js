// SON CEPHE – UC paketleri: oyuncu paketi seçer, talep yöneticiye düşer, yönetici onaylayınca UC hesaba yüklenir.
// Oyun ödeme almaz, kart bilgisi istemez ve saklamaz. Bakiye tek yerde durur: sans.js (a.sans.uc). Telefondan gelen fiyat ya da miktar okunmaz; yalnız paketin sırası gelir.
// Hesap kaydı: a.uct = [{ no, p: paket sırası, t, d: 0 bekliyor · 1 onaylandı · 2 reddedildi · 3 oyuncu vazgeçti, dt }], a.uca = onaylanan paketlerin UC toplamı (hediye UC sayılmaz), a.ucb = alınan bonuslar.
'use strict';
const crypto = require('crypto'), KDM = require('./kademe.js');
// [UC, hediye UC, fiyat (kuruş)]
const PAKET = [[60, 0, 2699], [300, 25, 13499], [600, 60, 26999], [1500, 300, 67499], [3000, 850, 134999], [6000, 2100, 269999]];
// satın alma bonusu: [toplam alınan UC, eşya]. (159) Bonus eşyaları oyundan kalktığı için liste boştur; boşken bölüm telefonda da görünmez
const BONUS = [];
const EN_BEKLEYEN = 3, SAKLA = 30, HARF = 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789', tam = v => Number.isSafeInteger(v) && v > 0 ? v : 0;
{ const K = require('./kademe.js'), T = { y: K.GIYSI }; for (const [, k] of BONUS) if (!Object.hasOwn(T[k[0]] || {}, k.slice(2)) || T[k[0]][k.slice(2)].yok) throw new Error('UC bonus eşyası yok: ' + k); }

class Uc {
  // C: H, SANS, SOS, acik (gid → bağlantı), send, kaydet(c, a, is, ek), arkadaslar(gid)
  constructor(C) { this.C = C; this.bek = new Map(); for (const a of C.H.gid.values()) for (const x of this.liste(a)) if (x.d === 0) this.bek.set(x.no, a.gid); }
  liste(a) { return Array.isArray(a.uct) ? a.uct : []; }
  no() { for (;;) { const s = Array.from({ length: 6 }, () => HARF[crypto.randomInt(HARF.length)]).join(''); if (!this.bek.has(s)) return s; } }
  yaz(a) { this.C.H.kirli.add(a); this.C.H.yazSimdi(a); } // UC kaydı bekletilmeden diske yazılır
  // arkadaşların en çok aldığı paket (yoksa −1): etiket gerçek kayıttan gelir
  favori(g) { const s = PAKET.map(() => 0); for (const k of this.C.arkadaslar(g)) { const a = this.C.H.gid.get(k); if (a) for (const x of this.liste(a)) if (x.d === 1 && s[x.p] !== undefined) s[x.p]++; } const e = Math.max(...s); return e ? s.indexOf(e) : -1; }
  ozet(a) { const S = this.C.SANS.al(a); return { uc: S.uc, uca: tam(a.uca), ucb: Array.isArray(a.ucb) ? a.ucb : [], paket: PAKET, bonus: BONUS, fav: this.favori(a.gid), L: this.liste(a).slice(-8).reverse(), hk: a.prof?.hk || [] }; }
  iste(a, p) { if (!Number.isInteger(p) || !PAKET[p]) return { hata: ['paket', 'Paket bulunamadı'] }; const L = this.liste(a), b = L.filter(x => x.d === 0); if (b.some(x => x.p === p)) return { ayni: 1 }; if (b.length >= EN_BEKLEYEN) return { hata: ['cok', `En çok ${EN_BEKLEYEN} talebin bekleyebilir. Önce birinin sonucunu bekle ya da vazgeç.`] };
    const x = { no: this.no(), p, t: Date.now(), d: 0 }; a.uct = [...L, x]; while (a.uct.length > SAKLA) { const i = a.uct.findIndex(y => y.d !== 0); a.uct.splice(i, 1); } this.bek.set(x.no, a.gid); this.yaz(a); return { x }; }
  // d: 1 onay, 2 ret, 3 vazgeçme. Aynı talep ikinci kez işlenmez
  bitir(no, d) { const g = this.bek.get(no), a = g && this.C.H.gid.get(g), x = a && this.liste(a).find(y => y.no === no); if (!x || x.d !== 0) { this.bek.delete(no); return null; } this.bek.delete(no); x.d = d; x.dt = Date.now(); if (d === 1) { const [u, h] = PAKET[x.p]; a.uca = tam(a.uca) + u; this.C.SANS.ekle(a, u + h); } this.yaz(a); return { a, x }; }
  bonus(a, i) { const B = BONUS[i]; if (!Number.isInteger(i) || !B) return ['bonus', 'Bonus bulunamadı']; const L = a.ucb = Array.isArray(a.ucb) ? a.ucb : []; if (L.includes(i)) return ['alindi', 'Bu bonusu zaten aldın']; if (tam(a.uca) < B[0]) return ['az', `Bu bonus toplam ${B[0]} UC alınca açılır`]; L.push(i); KDM.hakEkle(a.prof ||= {}, [B[1]]); this.yaz(a); return null; }
  bekleyen() { const { H, acik } = this.C, L = []; for (const [no, g] of this.bek) { const a = H.gid.get(g), x = a && this.liste(a).find(y => y.no === no); if (!x) { this.bek.delete(no); continue; } L.push({ no, gid: g, ad: a.ad, n: a.prof?.name || a.ad, on: acik.has(g) ? 1 : 0, p: x.p, t: x.t }); } return L.sort((a, b) => a.t - b.t).slice(0, 100); }
  mesaj(c, m, ack) { const { H, SOS, acik, send, kaydet } = this.C, a = c.hesap, hata = L => ack(false, ...L), son = ek => ack(true, null, null, { ...this.ozet(a), ...ek }); if (H.dolu('uc' + c.gid, 40, 20000)) return hata(['hiz', 'Çok hızlı, biraz bekle']); H.art('uc' + c.gid, 20000);
    switch (m.is) {
      case 'al': return son();
      case 'iste': { if (H.dolu('ucT' + c.gid, 12, 3600000)) return hata(['hiz', 'Çok fazla talep gönderdin, daha sonra dene']); const r = this.iste(a, m.p); if (r.hata) return hata(r.hata); if (r.x) { H.art('ucT' + c.gid, 3600000); for (const [g, o] of acik) if (g !== a.gid && SOS.yonetici(g)) send(o, { t: 'uc', k: 'yeni', n: a.prof?.name || a.ad, p: m.p, s: this.bek.size }); } return son(); }
      case 'vaz': { const L = this.liste(a); if (!L.some(x => x.no === m.no && x.d === 0)) return hata(['yok', 'Bekleyen talep bulunamadı']); this.bitir(m.no, 3); return son(); }
      case 'bonus': { const h = this.bonus(a, m.i); return h ? hata(h) : son({ yeni: BONUS[m.i][1] }); }
      case 'liste': case 'onay': case 'ret': { if (!SOS.yonetici(c.gid)) return hata(['yetki', 'Bu işlem için yetkin yok']); if (m.is !== 'liste') { const r = typeof m.no === 'string' && this.bitir(m.no, m.is === 'onay' ? 1 : 2); if (!r) return hata(['yok', 'Bu talep artık beklemiyor']); const [u, h] = PAKET[r.x.p]; kaydet(c, r.a, m.is === 'onay' ? 'UC onayı' : 'UC reddi', { no: r.x.no, uc: u, hediye: h, kurus: PAKET[r.x.p][2] }); const o = acik.get(r.a.gid); if (o) send(o, { t: 'uc', k: m.is, p: r.x.p, no: r.x.no, uc: this.C.SANS.al(r.a).uc }); } return ack(true, null, null, { L: this.bekleyen(), paket: PAKET }); }
    } return hata(['is', 'Bilinmeyen istek']); }
}
module.exports = { Uc, PAKET, BONUS };
