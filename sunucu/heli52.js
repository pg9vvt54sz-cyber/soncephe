// SON CEPHE – saldırı helikopteri (sürüm 52, Çanakkale). Kimse binemez: kendi kendine gelir, bir yerin çevresinde döner, yere rasgele ateş saçar ve gider.
// Yol ve bütün atışlar başta hesaplanır; telefon aynı yolu çizer (site/heli52.js). Yalnız omuz füzesiyle düşürülebilir (heliVur).
'use strict';
const rnd = (a, b) => a + Math.random() * (b - a), y1 = v => Math.round(v * 10) / 10, y2 = v => Math.round(v * 100) / 100;
// V hız, R dönüş yarıçapı, gir: geliş yolu, ust: yerden yükseklik. İlk dördü ve yol() istemcide de aynı
const HE = { V: 36, R: 70, gir: 850, ust: 30, can: 1000, adet: 8, sik: .085, ilk: [75, 105], ara: [112, 128] /* iki gelişin başı arası */, hasar: 0 /* yalnız gösteri: kimse vurulmaz */, genis: 2.6, dus: 3.6, R2: 9 };
// t saniyesindeki yer: düz geliş → merkez çevresinde yay → düz gidiş
function yol(h, t) { const { V, R, gir } = HE, dx = Math.sin(h.a), dz = Math.cos(h.a), rx = dz, rz = -dx, t1 = gir / V, t2 = t1 + h.fi * R / V; let f = 0, k = 0; if (t < t1) k = V * t - gir; else if (t < t2) f = (t - t1) * V / R; else { f = h.fi; k = V * (t - t2); }
  const c = Math.cos(f), s = Math.sin(f), vx = dx * c - rx * s, vz = dz * c - rz * s; return { x: h.x + (rx * c + dx * s) * R + vx * k, y: h.Y, z: h.z + (rz * c + dz * s) * R + vz * k, vx, vz, yaw: h.a - f, d: t >= t1 && t < t2 ? 1 : 0 }; }
const sure = h => (2 * HE.gir + h.fi * HE.R) / HE.V;
class Heli {
  constructor(M) { this.M = M; this.no = 0; this.h = null; this.sonra = +process.env.HELI_ILK || (M.OTO || 0) + rnd(...HE.ilk); }
  bilgi() { const h = this.h; return h ? { hl: h.m, hly: y1(this.M.t - h.t0) } : {}; }
  zemin(h, x, z) { const H = this.M.H; let Y = -1e9; for (let t = 0, T = sure(h); t < T; t += .8) { const p = yol(h, t); const pay = Math.hypot(p.x - x, p.z - z) < 480 ? 0 : 12 - HE.ust; Y = Math.max(Y, pay + H.yer(Math.max(-H.X, Math.min(H.X, p.x)), Math.max(-H.Z, Math.min(H.Z, p.z)))); } for (let q = 0; q < 17; q++) { const k = q ? q % 2 ? HE.R * .85 : HE.R * .45 : 0; Y = Math.max(Y, H.yer(x + Math.cos(q * .785) * k, z + Math.sin(q * .785) * k)); } return Y; } // yol boyunca en yüksek yer
  basla([x, z], a = this.M.hucum.yon([x, z], HE.ust, 420)[0]) { const M = this.M, H = M.H, h = { x, z, a, fi: 0, Y: 0, can: HE.can, t0: M.t }; let Y = 1e9, fi = 0; for (let k = 0; k < 8; k++) { h.fi = rnd(3.4, 6.6); const y = this.zemin(h, x, z); if (y < Y) { Y = y; fi = h.fi; } } h.fi = fi; h.Y = Math.max(0, Y) + HE.ust; // çıkış yönlerinden en alçaktan uçulabileni

    const t1 = HE.gir / HE.V, t2 = t1 + h.fi * HE.R / HE.V, A = []; for (let t = t1 - 7; t < t2 + 6; t += rnd(1.5, 2.7)) { const p = yol(h, t); let ax = p.x + p.vx * rnd(25, 60) + p.vz * rnd(-28, 28), az = p.z + p.vz * rnd(25, 60) - p.vx * rnd(-28, 28); const L = M.birim.filter(u => u.al && u.durum === 3 && Math.hypot(u.x - p.x, u.z - p.z) < 110); if (L.length && Math.random() < .5) { const u = L[Math.random() * L.length | 0]; ax = u.x + rnd(-11, 11); az = u.z + rnd(-11, 11); } // kimseye kilitlenmez: yakınına serper
      const b = rnd(0, 6.283); A.push([y2(t), y1(ax - Math.sin(b) * 5), y1(az - Math.cos(b) * 5), y1(ax + Math.sin(b) * 5), y1(az + Math.cos(b) * 5)]); }
    h.A = A; h.i = 0; h.bit = sure(h); h.m = [++this.no, y1(x), y1(z), y2(a), y1(h.Y), y2(h.fi), A]; [h.x, h.z, h.a, h.Y, h.fi] = [h.m[1], h.m[2], h.m[3], h.m[4], h.m[5]]; this.h = h; M.herkes({ k: 'hl', hl: h.m, hly: 0 }); M.S.gunluk?.(`maç ${M.id} helikopter ${this.no}: ${y1(x)}, ${y1(z)}`); return h; }
  // füzenin kilitleneceği hedef: havadayken yeri ve canı
  get hedef() { const h = this.h; if (!h || h.can <= 0) return null; const p = yol(h, this.M.t - h.t0); return { can: h.can, x: p.x, y: p.y, z: p.z, vx: p.vx * HE.V, vz: p.vz * HE.V }; }
  vur(hasar, by) { const h = this.h, M = this.M; if (!h || h.can <= 0) return false; h.can -= hasar; if (h.can > 0) return true; const t = M.t - h.t0, p = yol(h, t), x = p.x + p.vx * HE.V * .45 * HE.dus, z = p.z + p.vz * HE.V * .45 * HE.dus; h.dus = { t: M.t + HE.dus, x, z, y: Math.max(0, M.H.yer(Math.max(-M.H.X, Math.min(M.H.X, x)), Math.max(-M.H.Z, Math.min(M.H.Z, z)))) }; h.m[7] = [y2(t), y1(x), y1(h.dus.y), y1(z)]; M.herkes({ k: 'hld', n: h.m[0], d: h.m[7], i: by?.i }); return true; }
  ates(h, s) { const M = this.M, p = yol(h, s[0] + .35), dx = s[3] - s[1], dz = s[4] - s[2], L2 = dx * dx + dz * dz; for (const u of M.birim) { if (!u.al || u.durum < 3 || u.vh >= 0) continue; const k = Math.max(0, Math.min(1, ((u.x - s[1]) * dx + (u.z - s[2]) * dz) / L2)), d = Math.hypot(u.x - s[1] - dx * k, u.z - s[2] - dz * k); if (d > HE.genis || !M.H.gorur(p.x, p.y - 1, p.z, u.x, u.y + 1.1, u.z, 1)) continue; M.hasar(u, HE.hasar * (d < 1 ? 3 : 2), null, 'heli'); } }
  adim() { const M = this.M, h = this.h; if (h) { const t = M.t - h.t0; if (h.dus) { if (M.t >= h.dus.t) { M.patla(h.dus.x, h.dus.y + .5, h.dus.z, HE.R2, 60, null, 'heli'); this.h = null; this.sonra = Math.max(M.t + 20, h.t0 + rnd(...HE.ara)); } return; } if (HE.hasar) while (h.i < h.A.length && t >= h.A[h.i][0] + .35) this.ates(h, h.A[h.i++]); if (t > h.bit) { this.h = null; this.sonra = h.t0 + (+process.env.HELI_ARA || rnd(...HE.ara)); } return; }
    if (M.t < this.sonra) return; const p = M.hucum.alcak(HE.ust, HE.R); if (p) this.basla(p); else this.sonra = M.t + 10; }
}
module.exports = { Heli, HE, yol, sure };
