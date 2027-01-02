// Siper, tünel ve tel çizgilerini siperler1915.json'a yazar: yerlesim1915.mjs boş araziyi doldururken bunlardan uzak durur. Siper çizgisi değişince: node siper_dok.mjs
import fs from 'fs'; import { planla } from './plan1915.mjs';
const P = planla(), y = v => Math.round(v), L = [...P.SIP.filter(h => !h.cukur).map(h => h.P.flat().map(y)), ...P.TUN.map(t => t.P.flat().map(y)), ...P.TEL.map(t => t.map(y))];
fs.writeFileSync(new URL('siperler1915.json', import.meta.url), JSON.stringify({ L, H: P.HAVAN.map(h => [y(h[0]), y(h[1])]) })); console.log(L.length);
