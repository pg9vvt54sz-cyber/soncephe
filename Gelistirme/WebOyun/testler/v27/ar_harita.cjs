// arena haritası: noktalar yürünür mü, bütün noktalar arası yol var mı, üsten üsse görüş var mı; ASCII döküm
const { haritaAl } = require((process.env.SUNUCU || '/home/user/SonCephe_VPS/sunucu') + '/harita.js'), H = haritaAl('arena'), N = H.ganimet.map(g => [g[0], g[2]]), D = H.dogus; let kotu = 0, n = 0, t0 = process.hrtime.bigint(), enU = 0;
for (const [x, z] of [...N, ...D[0], ...D[1]]) if (!H.yurunur(x, z) || H.engel(x, z, 0.35)) { console.log('DOLU NOKTA', x, z); kotu++; }
const T = [...N, ...D[0], ...D[1]]; for (const a of T) for (const b of T) { if (a === b) continue; const t = process.hrtime.bigint(), y = H.yol(a[0], a[1], b[0], b[1]); enU = Math.max(enU, Number(process.hrtime.bigint() - t) / 1e6); n++; if (!y || !y.tam) { kotu++; if (kotu < 12) console.log('YOL YOK', a, b); } }
let gor = 0; for (const a of D[0]) for (const b of D[1]) if (H.gorur(a[0], 1.6, a[1], b[0], 1.6, b[1])) gor++;
let us = 0; for (let z = -17; z <= 17; z += 0.5) for (let q = -17; q <= 17; q += 0.5) if (H.gorur(-43, 1.6, z, 43, 1.6, q)) us++;
console.log('yol', n, 'ortalama ms', (Number(process.hrtime.bigint() - t0) / 1e6 / n).toFixed(2), 'en uzun', enU.toFixed(1), 'kötü', kotu, '| doğuş-doğuş görüş', gor, '| üs-üs görüş', us, '| kutu', H.B.length / 6);
if (process.argv[2]) for (let z = -44; z < 44; z += 1) { let s = ''; for (let x = -56; x < 56; x += 0.75) { const p = N.some(q => Math.abs(q[0] - x) < 0.5 && Math.abs(q[1] - z) < 0.6); s += p ? 'o' : H.engel(x, z, 0.1, 0) ? '#' : H.isin(x, 0.5, z, 0, 1, 0, 9) < 9 ? '-' : ' '; } console.log(s); }
process.exit(kotu || gor ? 1 : 0);
