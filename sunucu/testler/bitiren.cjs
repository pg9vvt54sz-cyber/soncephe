// Yerdekini kim bitirirse öldürme onundur (yalnız bayıltan başka takımdansa). Çalıştır: node sunucu/testler/bitiren.cjs
'use strict'; const kaynak = require('fs').readFileSync(require('path').join(__dirname, '../mac.js'), 'utf8'); let hata = 0;
const { Mac } = (() => { const m = require('../mac.js'); return { Mac: m.Mac || Object.values(m).find(v => typeof v === 'function' && v.prototype?.ele) }; })();
if (!Mac) { console.log('Mac sınıfı dışarı verilmiyor:', Object.keys(require('../mac.js')).join(' ')); process.exit(2); }
const kur = () => { const L = [], m = Object.create(Mac.prototype); Object.assign(m, { faz: 'savas', t: 100, yerde: 0, arac: [], sandiklar: [], ganimet: new Map(), id: 1, hr: 'ada', takim: [], birim: [], herkes: o => L.push(o), yolla() {}, can() {}, takimBilgi() {}, sayim() {}, klip() {}, aracIn() {}, takimSon() {}, sonuc() {} });
  for (let i = 0; i < 6; i++) { const u = { i, tk: i >> 1, bot: false, gid: 'g' + i, al: 1, hp: 100, zirh: 0, kask: { dur: 0, lvl: 0 }, vh: -1, durum: 2, kills: 0, dmg: 0, silah: 'M416', x: 0, y: 0, z: 0, ds: '', kal: 0, dn: 0, durus: 0 }; m.birim.push(u); (m.takim[u.tk] ||= { id: u.tk, uye: [] }).uye.push(u); } return { m, L, u: m.birim }; };
const bak = (ad, is, bek) => { const k = kur(); is(k); const o = k.L.find(q => q.k === 'olum'), s = `kim ${o?.kim} tur ${o?.tur} kills ${k.u.map(q => q.kills).join('')}`; const ok = s === bek; if (!ok) hata++; console.log(ok ? 'GEÇTİ' : 'KALDI', ad, s, ok ? '' : '≠ ' + bek); };
const oldur = (k, h) => { if (h.dn && h.kan <= 0) k.m.ele(h, h.bayiltan || h.sonV, h.sonTur || 'mermi'); };
bak('bayıltan bitirir', k => { const [a, , h] = k.u; k.m.hasar(h, 200, a, 'mermi'); k.m.hasar(h, 200, a, 'mermi'); oldur(k, h); }, 'kim 0 tur mermi kills 100000');
bak('başka takımın bayılttığını ben bitiririm', k => { const [a, , h, , b] = k.u; k.m.hasar(h, 200, a, 'mermi'); k.m.hasar(h, 200, b, 'mermi'); oldur(k, h); }, 'kim 4 tur mermi kills 000010');
bak('takım arkadaşımın bayılttığını bitiririm', k => { const [a, a2, h] = k.u; k.m.hasar(h, 200, a, 'mermi'); k.m.hasar(h, 200, a2, 'mermi'); oldur(k, h); }, 'kim 0 tur mermi kills 100000');
bak('kan kaybından ölür', k => { const [a, , h] = k.u; k.m.hasar(h, 200, a, 'mermi'); h.kan = -1; oldur(k, h); }, 'kim 0 tur mermi kills 100000');
bak('kaldırılıp yeniden vurulur', k => { const [a, , h, h2, b] = k.u; k.m.hasar(h, 200, a, 'mermi'); k.m.kaldir(h, h2); k.m.hasar(h, 200, b, 'mermi'); }, 'kim 4 tur mermi kills 000010');
console.log(hata ? 'SONUÇ: ' + hata + ' hata' : 'SONUÇ: sorun yok'); process.exit(hata ? 1 : 0);
