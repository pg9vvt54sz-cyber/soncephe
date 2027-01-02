// (158) çok etkisiz hale getirenin en az kazancı: rütbe rütbe puan
'use strict';
const { YALIN } = require('../rank.js'), KDM = require('../kademe.js'); let hata = 0; const K = (ad, v) => { if (!v) { hata++; console.log('HATA', ad); } };
const mac = (kp, o) => { const a = { gid: 'x', prof: { kp }, rank: null }; YALIN.al(a); a.rank.m.manga.kp = kp; const s = { boy: 4, takim: 25, place: 12, kills: 0, gk: 0, dmg: 0, surv: 900, g: 2, b: 98, dusman: 1, ...o }; YALIN.mac(a, s); return s.kpd; };
const orta = g => g === 8 ? KDM.ESIK[40] + 400 : (KDM.ESIK[g * 5] + KDM.ESIK[g * 5 + 2]) / 2 | 0, AD = ['Bronz', 'Gümüş', 'Altın', 'Platin', 'Elmas', 'Taç', 'As', 'As Ustası', 'As Hâkimi'], EN = [30, 30, 30, 28, 24, 20, 14, 10, 5];
console.log('rütbe'.padEnd(11), '0 kişi', '5 kişi', '10 kişi', '15 kişi', '10 kişi + birinci'); for (let g = 0; g < 9; g++) { const kp = orta(g), L = [0, 5, 10, 15].map(k => mac(kp, { kills: k, dmg: k * 100 })), w = mac(kp, { kills: 10, dmg: 1000, place: 1, won: 1, surv: 1700 }); console.log(AD[g].padEnd(11), ...L.map(v => String(v).padStart(6)), String(w).padStart(8)); K(AD[g] + ' 10 kişi', L[2] >= EN[g]); K(AD[g] + ' artan', L[1] <= L[2] && L[2] <= L[3]); K(AD[g] + ' birincilik düşürmez', w >= L[2]); }
const T = KDM.ESIK[40] + 400; K('1 dakikadan kısa maç puan vermez', mac(T, { kills: 12, surv: 40, place: 25 }) <= 0); K('arena puan vermez', mac(T, { kills: 20, arena: 1 }) === undefined); K('terk cezası sürer', mac(T, { kills: 12, terk: 1 }) < 0);
console.log(hata ? hata + ' hata' : 'killpuan: hepsi geçti'); process.exit(hata ? 1 : 0);
