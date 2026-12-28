// SON CEPHE – maç içi RP sayaçları. Maç sunucusunun kendi gördüğü olayları sayar; telefondan gelen hiçbir sayı kullanılmaz.
// u.rp: { kf kafa, sl {silah: rakip}, ya yaya m, ko koşu m, ar araç m, es eşya, si silah, sa sağlık, in paraşüt inişi, bl [bölge adları] }. Maç sonunda sonuca eklenir (s.rp), ana işlemde rp.js › mac okur.
'use strict';
const KOSU = 4, BOLGE_MS = 1500; // m/sn: bunun üstü koşu sayılır
const al = u => u.rp ||= { kf: 0, sl: {}, ya: 0, ko: 0, ar: 0, es: 0, si: 0, sa: 0, in: 0, bl: [] }, gercek = u => u && !u.bot && u.hesap;
// kim: öldüren. Aletin adı ancak son vuruş ondan geldiyse bilinir (mac.js › efekti ile aynı kural)
function oldu(u, kim, kafa) { if (!gercek(kim)) return; const r = al(kim), v = [u.vr, u.bayVr].find(v => v && v[0] === kim.i); if (v && v[2] === 'mermi') { r.sl[v[1]] = (r.sl[v[1]] || 0) + 1; if (kafa) r.kf++; } }
function yol(M, u, d, sn, ar, now) { if (!(d > 0) || d > 60) return; if (ar) { for (const q of ar.kol) if (gercek(q)) al(q).ar += d; } else if (gercek(u) && u.durum === 3 && !u.dn) { const r = al(u); r.ya += d; if (sn > .01 && d / sn >= KOSU) r.ko += d; }
  if (gercek(u) && u.durum === 3 && now - (u.rpB || 0) > BOLGE_MS) { u.rpB = now; bolge(M, u); if (ar) for (const q of ar.kol) if (q !== u && gercek(q)) bolge(M, q); } }
function bolge(M, u) { const Y = M.H.yerler; if (!Y) return; for (const [ad, x, z, r] of Y) if (Math.hypot(u.x - x, u.z - z) <= r) { const L = al(u).bl; if (!L.includes(ad) && L.length < 40) L.push(ad); } }
const indi = u => { if (gercek(u)) al(u).in++; }, aldi = (u, tur) => { if (!gercek(u)) return; const r = al(u); r.es++; if (tur[0] === 'w') r.si++; }, saglik = u => { if (gercek(u)) al(u).sa++; };
const ver = u => { const r = u.rp; if (!r) return undefined; return { ...r, ya: Math.round(r.ya), ko: Math.round(r.ko), ar: Math.round(r.ar) }; };
module.exports = { oldu, yol, indi, aldi, saglik, ver };
