// kamera yeri adayları
import fs from 'fs'; import { araziAc } from '../lab_R/site/arazi.js'; const h = '/tmp/claude-0/s/063057783081/scratchpad/v53/lab_R/site/harita/canakkale'; const J = JSON.parse(fs.readFileSync(h + '.json')), b = fs.readFileSync(h + '.bin'); const A = araziAc(J, b.buffer.slice(b.byteOffset, b.byteOffset + b.byteLength)), SP = A.SP;
console.log(Object.keys(J).map(k => k + ':' + (Array.isArray(J[k]) ? J[k].length : typeof J[k])).join(' ')); console.log(JSON.stringify(J.ESAD), J.TSAD, JSON.stringify((J.TSIP || []).slice(0, 3)));
console.log('S', SP.S.length, 'T', SP.T.length, 'tun boy', SP.TUN.map(t => Math.round(t.L) + (t.O.length ? 'o' : '')).join(' '));
const denizY = (x, z, y, n = 24) => { let k = 0, ac = 0, en = 0; for (let i = 0; i < n; i++) { const a = i / n * 2 * Math.PI; let u = 20, t = false; for (; u < 1400; u += 20) { const X = x + Math.sin(a) * u, Z = z - Math.cos(a) * u, h = A.al(X, Z); if (h > y) break; if (h < -.5) { t = true; break; } } if (t) k++; } return k; };
// kule: deniz görünen, yakınında siper + köprü olan
const D = SP.KULE.map(k => { const kp = SP.KOP.filter(q => Math.hypot(q.x - k[0], q.z - k[1]) < 45).length, tl = SP.engeller(k[0] - 30, k[1] - 30, k[0] + 30, k[1] + 30).length; return { k, kp, tl, d: denizY(k[0], k[1], k[3] + 2) }; }).filter(q => q.kp && q.tl > 3).sort((a, b) => b.d - a.d).slice(0, 5); console.log('kule', JSON.stringify(D));
for (const q of D.slice(0, 2)) console.log(' kopru', JSON.stringify(SP.KOP.filter(p => Math.hypot(p.x - q.k[0], p.z - q.k[1]) < 45).map(p => [p.x, p.z, p.ux, p.uz].map(v => +v.toFixed(1)))));
// tünel ağzı
SP.TUN.slice(0, 60).forEach((t, n) => { if (n % 6) return; const a = t.P[0], e = t.P[t.P.length - 1]; console.log('tun', n, t.uc, 'boy', t.L.toFixed(0), 'oda', t.O.length, 'a', a.ax.toFixed(1), a.az.toFixed(1), 'y', a.da.toFixed(1), 'yon', a.ux.toFixed(2), a.uz.toFixed(2), 'al', A.al(a.ax, a.az).toFixed(1), 'b', e.bx.toFixed(1), e.bz.toFixed(1)); });
