// Birinci şahıs silahının eğrileri → Veri/goz_silahi.json: bıçak yolları (bicakvur.js DUZ, TERS), bomba yolu (game.js VM_YOL), yumruk kamerası (yumruk.js FP), silah inceleme kaydı (aliIncele.js inceEgri). Hepsi web eksenindedir.
import { createRequire } from 'node:module'; import { sunucuAc } from './tarayici.mjs'; import { yaz, kaynakOzet, guncelMi, isBitti, sayac } from './yaz.mjs'; import { sabit } from './kaynak.mjs';
const oz = kaynakOzet(['bicakvur.js', 'game.js', 'yumruk.js', 'aliIncele.js', 'anim51klip.js', 'aliKlip.js'], []);
if (!guncelMi('silah/goz', oz)) {
  const D0 = sabit('web/bicakvur.js', 'D0'), T0 = sabit('web/bicakvur.js', 'T0'), B1 = { duz: sabit('web/bicakvur.js', 'DUZ', { D0 }), ters: sabit('web/bicakvur.js', 'TERS', { T0 }), d0: D0, t0: T0 }, yol = sabit('web/game.js', 'VM_YOL');
  const { chromium } = createRequire(import.meta.url)('playwright'), s = await sunucuAc(), b = await chromium.launch(), p = await b.newPage(), kok = `http://127.0.0.1:${s.address().port}`;
  await p.route('**/bos.html', r => r.fulfill({ contentType: 'text/html', body: '<body></body>' })); await p.goto(kok + '/bos.html');
  const d = await p.evaluate(async () => { const e = (await import('/aliIncele.js')).inceEgri(), { FP } = await import('/yumruk.js'), y = v => +v.toFixed(5); return { ince: { n: e.N, sure: e.D, q: e.q.map(q => [q.x, q.y, q.z, q.w].map(y)), p: e.p.map(q => [q.x, q.y, q.z].map(y)) }, yumruk: FP }; });
  yaz('Veri/goz_silahi.json', JSON.stringify({ aciklama: 'Kaynak: bicakvur.js, game.js VM_YOL, yumruk.js FP, aliIncele.js inceEgri. Web ekseni; anahtar: [t, x, y, z, eğim, dönüş, yatış].', bicak: { duz: B1.duz, ters: B1.ters }, bekle: { duz: B1.d0, ters: B1.t0 }, bomba: yol.ElBombasi, ...d }));
  isBitti('silah/goz', oz, ['Veri/goz_silahi.json']); await b.close(); s.close();
}
console.log(JSON.stringify({ yeni: sayac.yeni, degisen: sayac.degisen, ayni: sayac.ayni }));
