import { J, al, ac } from './yuk.mjs';
import { O52 } from '../P/siper52.js';
let t0 = performance.now(); const A = ac(); console.log('acilis ms', (performance.now() - t0).toFixed(0), 'S', A.S.length, 'T', A.T.length, 'O', A.O.length, 'K', A.K.length, 'KOP', A.KOP.length, 'E', A.E.length);
let sd = 7; const r = () => (sd = (sd * 48271) % 2147483647) / 2147483647, ri = (a, b) => a + (b - a) * r();
// 1) siper ortasında derinlik ve geçiş süreklilik: hat boyunca 0,25 m adımla yürü, yer farkı
let enB = 0, yer = null, n = 0, kot = [];
for (const h of A.HAT) { let yo = null; for (const s of h.P) for (let t = 0; t <= s.L; t += .25) { const x = s.ax + s.ux * t, z = s.az + s.uz * t, y = yo == null ? A.yuz(x, z) : A.yerY(x, z, yo); if (yo != null) { const f = Math.abs(y - yo); n++; if (f > enB) { enB = f; yer = [h.n, h.tip, x, z, y, yo]; } if (f > .5) kot.push([h.n, h.tip, +x.toFixed(1), +z.toFixed(1), +f.toFixed(2)]); } yo = y; } }
console.log('hat boyu adim', n, 'en buyuk basamak', enB.toFixed(2), yer, '>0.5:', kot.length, JSON.stringify(kot.slice(0, 12)));
// 2) tüneller: iki yönden yürü; ayak hep tünel tabanında mı, tavan altında mı
let bozuk = []; for (const T of A.TUN) for (const yon of [0, 1]) { const N = []; for (const s of T.P) for (let t = 0; t <= s.L; t += .25) N.push([s.ax + s.ux * t, s.az + s.uz * t, s.da + (s.db - s.da) * t / s.L]); if (yon) N.reverse(); let y = N[0][2]; for (const [x, z, f] of N) { const g = A.yerY(x, z, y); if (Math.abs(g - f) > .6 && Math.abs(g - y) > .5) { bozuk.push([T.n, T.ad, T.uc, yon, x | 0, z | 0, +g.toFixed(2), +f.toFixed(2), +al(x, z).toFixed(2)]); break; } y = g; } }
console.log('tunel', A.TUN.length * 2, 'bozuk', bozuk.length, JSON.stringify(bozuk.slice(0, 10)));
// 3) it: rasgele siper noktasına yanlış konum ver, içeride kalıyor mu
let dis = 0, m = 0; for (let k = 0; k < 40000; k++) { const s = A.S[r() * A.S.length | 0]; if (s.tip === 2) continue; const t = ri(.5, s.L - .5), v = ri(-s.w + .36, s.w - .36), x = s.ax + s.ux * t - s.uz * v, z = s.az + s.uz * t + s.ux * v, y = A.yuz(x, z); if (A.R.h - y < 1.2) continue; const a = r() * 6.283, p = { x: x + Math.cos(a) * .3, z: z + Math.sin(a) * .3 }; A.it(p, .36, y); A.yuz(p.x, p.z); m++; if (A.R.tip !== 1 || A.R.dis > -.2) dis++; } console.log('it denemesi', m, 'disari kacan', dis);
// 4) hız
t0 = performance.now(); let c = 0; for (let k = 0; k < 1e6; k++) c += A.yerY(ri(-3900, 3900), ri(-3900, 3900), 50); console.log('yerY 1M rasgele ms', (performance.now() - t0).toFixed(0));
t0 = performance.now(); for (let k = 0; k < 3e5; k++) { const s = A.S[r() * A.S.length | 0]; c += A.yerY(s.ax + ri(-3, 3), s.az + ri(-3, 3), 50); } console.log('yerY 300k siper cevresi ms', (performance.now() - t0).toFixed(0));
t0 = performance.now(); let vur = 0; for (let k = 0; k < 20000; k++) { const x = ri(-3000, 3000), z = ri(-3000, 3000), y = A.yer(x, z) + 1.5, a = r() * 6.283, e = ri(-.05, .1), en = 300, t = A.isin(x, y, z, Math.cos(a), e, Math.sin(a), en); if (t < en) vur++; } console.log('isin 20k (300 m) ms', (performance.now() - t0).toFixed(0), 'vuran', vur);
