// Aynı mesajın iki kez gitmemesi: node sunucu/testler/mesaj.cjs. Canlı sunucuya bağlanmaz, geçici klasörde çalışır.
const path = require('path'), fs = require('fs'), os = require('os'), { Sosyal } = require(path.join(__dirname, '../sosyal.js')); let ok = 0, kal = 0; const D = (ad, v, ek) => { if (v) ok++; else { kal++; console.log('KALDI', ad, JSON.stringify(ek) ?? ''); } };
const veri = fs.mkdtempSync(path.join(os.tmpdir(), 'mesaj-')), A = '100000001', B = '100000002', acik = new Map(), gel = { [A]: [], [B]: [] }; for (const g of [A, B]) acik.set(g, { gid: g, kisi: { n: 'Oyuncu' + g.slice(-1) }, rooms: new Set() });
const say = new Map(), H = { gid: new Map([[A, {}], [B, {}]]), dolu: (k, n) => (say.get(k) || 0) >= n, art: k => say.set(k, (say.get(k) || 0) + 1) };
const S = new Sosyal(veri, { H, acik, send: (c, m) => gel[c.gid].push(m), arkadas: () => true }), T0 = Date.now; let kay = 0; Date.now = () => T0() + kay;
const yolla = (g, kime, m) => { let r; S.mesaj(acik.get(g), { is: 'gonder', kime, m }, (o, kod) => r = o ? 'ok' : kod); return r; }, n = (g, m) => gel[g].filter(q => q.k === 'msg' && q.q.m === m).length;
for (const [ad, kime] of [['global', 'global'], ['özel', B]]) { const m = ad + ' selam';
  D(ad + ' ilk', yolla(A, kime, m) === 'ok'); D(ad + ' ikinci hata vermez', yolla(A, kime, ' ' + m + ' ') === 'ok'); D(ad + ' iki tarafta bir kez', n(A, m) === 1 && n(B, m) === 1, [n(A, m), n(B, m)]);
  D(ad + ' başka yazı hemen gider', yolla(A, kime, m + '2') === 'ok' && n(B, m + '2') === 1); }
D('karşı taraf aynı yazıyı yazabilir', yolla(B, A, 'özel selam') === 'ok' && n(A, 'özel selam') === 2); D('aynı yazı başka kanala gider', yolla(A, B, 'tek') === 'ok' && yolla(A, 'global', 'tek') === 'ok' && n(B, 'tek') === 2);
yolla(A, B, 'tamam'); kay = 2500; D('2 saniyeden sonra aynı yazı yeniden gider', yolla(A, B, 'tamam') === 'ok' && n(B, 'tamam') === 2); D('kayıtta da bir kez', S.gm.filter(q => q.m === 'global selam').length === 1);
console.log(`${ok} geçti, ${kal} kaldı`); setTimeout(() => { fs.rmSync(veri, { recursive: true, force: true }); process.exit(kal ? 1 : 0); }, 300);
