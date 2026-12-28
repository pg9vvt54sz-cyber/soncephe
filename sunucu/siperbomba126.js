// SON CEPHE – siperden sipere bomba (sürüm 126, Çanakkale): savaş sürerken siperlerden durmadan bomba atılır. Kimin yakınındaki siperden, nereye, ne kadar sürede: burada hesaplanır; telefon yalnız çizer.
// Bomba kimsenin üstüne atılmaz: atıldığı an bütün oyunculara en az AY.uzak m uzağa düşer. Düştüğü yerde patlar; siper, duvar ve kalkan korur (mac.js patla görüş denetimi). Alevler yalnız görüntüdür.
'use strict';
const rnd = (a, b) => a + Math.random() * (b - a), y1 = v => Math.round(v * 10) / 10, y2 = v => Math.round(v * 100) / 100;
const AY = { ara: [1.5, 3.4], uzak: 15, yakin: 85, menzil: [28, 95], R: 6, hasar: 60, G: 9.81, el: 1.7 };
class SiperBomba {
  constructor(M) { this.M = M; this.no = 0; this.uc = []; this.sonra = 0; this.N = []; for (const s of M.H.SP.S) if (s.tip === 0 && s.L > 3) { const x = s.ax + s.ux * s.L / 2, z = s.az + s.uz * s.L / 2; this.N.push([x, M.H.yer(x, z), z]); } }
  // bir gerçek oyuncunun çevresinden siper noktası ve hedef seçer
  sec() { const M = this.M, H = M.H, G = M.gercek.filter(u => u.al && u.durum === 3); if (!G.length || !this.N.length) return null; const u = G[Math.random() * G.length | 0];
    const Y = this.N.filter(n => { const d = Math.hypot(n[0] - u.x, n[2] - u.z); return d > 18 && d < 170; }); if (!Y.length) return null;
    for (let i = 0; i < 12; i++) { const n = Y[Math.random() * Y.length | 0], a = rnd(0, 6.283), k = rnd(AY.uzak + 1, AY.yakin), x = u.x + Math.sin(a) * k, z = u.z + Math.cos(a) * k, d = Math.hypot(x - n[0], z - n[2]); if (d < AY.menzil[0] || d > AY.menzil[1] || Math.abs(x) > H.X - 20 || Math.abs(z) > H.Z - 20 || G.some(q => Math.hypot(q.x - x, q.z - z) < AY.uzak || Math.hypot(q.x - n[0], q.z - n[2]) < 9)) continue; const y = H.yer(x, z); if (!Number.isFinite(y) || M.kale?.kapali?.(x, y + 1, z)) continue; return [n, x, y, z, d]; } return null; }
  at(q) { const M = this.M, H = M.H, [n, x, y, z, d] = q, x0 = n[0], y0 = n[1] + AY.el, z0 = n[2], T = 1.25 + d / 42, vx = (x - x0) / T, vz = (z - z0) / T, vy = (y - y0) / T + AY.G * T / 2; let t = T, a = [x0, y0, z0], v = [x, y, z];
    for (let i = 1; i <= 24; i++) { const s = T * i / 24, b = [x0 + vx * s, y0 + vy * s - AY.G * s * s / 2, z0 + vz * s], dx = b[0] - a[0], dy = b[1] - a[1], dz = b[2] - a[2], L = Math.hypot(dx, dy, dz) || 1, r = H.isin(a[0], a[1], a[2], dx / L, dy / L, dz / L, L); if (r < L - .02) { const k = Math.max(0, r - .15) / L; t = T * (i - 1 + k) / 24; v = [a[0] + dx * k, a[1] + dy * k, a[2] + dz * k]; break; } a = b; }
    if (Math.hypot(v[0] - x0, v[2] - z0) < 12 || M.gercek.some(u => u.al && Math.hypot(u.x - v[0], u.z - v[2]) < AY.uzak - 1)) return false; // siperin ağzında ya da duvara çarpıp oyuncunun dibinde patlayacaksa atılmaz
    this.uc.push({ t: M.t + t, v }); M.yayin3({ k: 'sb', n: ++this.no, a: [y1(x0), y2(y0), y1(z0)], h: [y2(vx), y2(vy), y2(vz)], s: y2(t), b: v.map(y2) }, v[0], v[2], 420); return true; }
  adim() { const M = this.M, t = M.t; for (let i = this.uc.length - 1; i >= 0; i--) if (t >= this.uc[i].t) { const [x, y, z] = this.uc.splice(i, 1)[0].v; M.patla(x, y + .25, z, AY.R, AY.hasar, null, 'patlama'); }
    if (M.faz !== 'savas' || M.bitti || t < this.sonra) return; this.sonra = t + (+process.env.SBOMBA_ARA || rnd(...AY.ara)); for (let i = 0; i < 3; i++) { const q = this.sec(); if (!q || this.at(q)) break; } }
}
const kur = M => { M.siperB = M.hr === 'canakkale' && !M.AY && M.H.SP?.S?.length && !process.env.SBOMBA_YOK ? new SiperBomba(M) : null; };
module.exports = { kur, AY, SiperBomba };
