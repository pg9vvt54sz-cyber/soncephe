// Ambar planı: doğuş ve gezinme noktaları boş mu, iki üs birbirini görüyor mu, her nokta yürünerek ulaşılır mı
const H = require('../sunucu/harita.js').haritaAl('ambar'); let k = 0; const K = (a, v, e = '') => { if (!v) k++; console.log(v ? 'GEÇTİ' : '**KALDI', a, v ? '' : JSON.stringify(e)); };
K('harita yüklendi', H.X === 30 && H.Z === 20, [H.ad, H.X, H.Z]); const D = H.dogus, N = H.ganimet;
K('doğuşlar boş', D.every(L => L.every(([x, z]) => !H.engel(x, z, .45, 0))), D.flat().filter(([x, z]) => H.engel(x, z, .45, 0)));
K('gezinme noktaları boş', N.every(q => !H.engel(q[0], q[2], .4, 0)), N.filter(q => H.engel(q[0], q[2], .4, 0)));
const g = []; for (const a of D[0]) for (const b of D[1]) if (H.gorur(a[0], 1.6, a[1], b[0], 1.6, b[1])) g.push([a, b]); K('üsten üsse görüş yok', !g.length, g);
const yok = N.filter(q => { const y = H.yol(D[0][0][0], D[0][0][1], q[0], q[2]); return !y?.tam; }); K('her noktaya yol var', !yok.length, yok); 
process.exit(k ? 1 : 0);
