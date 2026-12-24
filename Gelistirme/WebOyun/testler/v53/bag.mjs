// her siper parçasına ızgarada giriş var mı (köprüler sayılmadan), tüneller ve kuleler yolla geçilebilir mi
import { J, al } from './yuk.mjs'; import { siperAc } from '../P/siper52.js'; import { createRequire } from 'module'; const rq = createRequire(import.meta.url), { kur } = rq('../P/siperyol52.js');
const J2 = { ...J, SKOP: [] }, SP = siperAc(J2, al), X = 4000, S = .5, KN = 128, Y52 = kur({ A: { al }, SP, J: J2, X, S, KS: 4, KN, KW: 2000 });
const kare = new Map(), al2 = (a, b) => { const no = b * 125 + a; let k = kare.get(no); if (!k) { k = new Uint8Array(KN * KN); Y52.boya(k, a * 64 - X, b * 64 - X); kare.set(no, k); } return k; };
const gez = new Map(); // kare → 1 açık yüzey, 2 ulaşıldı
const hal = (i, j) => { if (i < 0 || j < 0 || i >= 16000 || j >= 16000) return 1; return al2(i >> 7, j >> 7)[(j & 127) * KN + (i & 127)]; };
const ul = new Set(), Q = []; const no = (i, j) => j * 16000 + i;
// kaynak: siper parçalarının 6 m çevresindeki açık yüzey hücreleri
const gor = new Set(); for (const s of SP.S) { const n = Math.ceil(s.L / 2); for (let t = 0; t <= n; t++) { const cx = s.ax + s.ux * s.L * t / n, cz = s.az + s.uz * s.L * t / n; const i0 = Math.floor((cx + X) / S), j0 = Math.floor((cz + X) / S); for (let b = -6; b <= 6; b += 1) for (let a = -6; a <= 6; a += 1) { const i = i0 + a, j = j0 + b, k = no(i, j); if (gor.has(k)) continue; gor.add(k); if (hal(i, j)) continue; SP.yuz((i + .5) * S - X, (j + .5) * S - X); if (SP.R.dis > .36) { ul.add(k); Q.push(k); } } } }
console.log('cevre hucresi', gor.size, 'kaynak', Q.length);
while (Q.length) { const k = Q.pop(), i = k % 16000, j = (k - i) / 16000; for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { const q = no(i + a, j + b); if (ul.has(q) || !gor.has(q) || hal(i + a, j + b)) continue; ul.add(q); Q.push(q); } }
let kapali = 0, km = 0, L = [], hatK = new Set(), dar = 0; for (const s of SP.S) { if (s.tip === 2) continue; let ok = false, acik = false; for (let t = .1; t < 1 && !ok; t += .1) for (let v = -.4; v <= .41 && !ok; v += .2) { const i = Math.floor((s.ax + s.ux * s.L * t - s.uz * v + X) / S), j = Math.floor((s.az + s.uz * s.L * t + s.ux * v + X) / S); if (!hal(i, j)) acik = true; if (ul.has(no(i, j))) ok = true; } if (!acik) dar++; if (!ok) { kapali++; km += s.L; hatK.add(s.hat); if (L.length < 12) L.push([s.i, s.hat, s.tip, s.ax | 0, s.az | 0, s.L.toFixed(1)]); } }
console.log('siper parcasi', SP.S.filter(s => s.tip !== 2).length, 'girissiz', kapali, 'hat', hatK.size, 'uzunluk', km | 0, 'm; hic acik hucresi yok', dar); console.log(JSON.stringify(L));
