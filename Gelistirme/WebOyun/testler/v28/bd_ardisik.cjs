// art arda maç: node bd_ardisik.cjs <adres> <adet> <harita|donusumlu> [ek sorgu]
const O = require('./bd_ortak.cjs'); (async () => { const [yol, n, hr, ek = ''] = process.argv.slice(2); const p = await O.ac(yol + '?telefon&silahli' + ek + '#test'); console.log(yol, ek, 'lobi ms', p.lobiMs); await O.olc(p, 'lobi 0');
  for (let i = 1; i <= +n; i++) { const h = hr === 'donusumlu' ? (i % 2 ? 'sehir' : 'vadi') : hr; await p.evaluate(h => { __scL.settings.harita = h; __scL.saveSet(); }, h); await O.basla(p, 150000); await O.W(800);
    for (const [x, z] of [[0, 0], [250, 250], [-250, -250]]) { await O.git(p, x, z, 700); await p.evaluate(() => __c(1)); await O.W(400); }
    if (i === 1 || i % 5 === 0 || process.env.HER) await p.evaluate(() => { const c = __sc.cam.position.clone(), d = new __scL.THREE.Vector3(0, 0, -1); for (let k = 0; k < 5; k++) __scL.shoot(__scL.player, c, d, 'M416', 1, c); });
    await O.olc(p, `maç ${i} ${h} (${p.macMs} ms)`); await p.evaluate(() => __scL.toLobby()); await O.W(1500); await O.olc(p, `lobi ${i}`); }
  console.log('hata sayısı', p.hata.length); await p.b.close(); })().catch(e => { console.log('HATA', e.message.slice(0, 500)); process.exit(1); });
