// Savaş efektlerinin dokusu → Art/Web/Efekt. Sis yumağının dokusu sis.js bulut() ile çizilir (tohumlu; hep aynı resim). Ölüm sandığı ışığının renkleri ve türü (desen.js renkler, efTur) → Veri/sandik_isik.json.
import { createRequire } from 'node:module'; import { sunucuAc } from './tarayici.mjs'; import { yaz, png, kaynakOzet, guncelMi, isBitti, sayac } from './yaz.mjs';
const oz = kaynakOzet(['sis.js'], []);
if (!guncelMi('efekt/sis', oz)) {
  const { chromium } = createRequire(import.meta.url)('playwright'), s = await sunucuAc(), b = await chromium.launch(), p = await b.newPage(), kok = `http://127.0.0.1:${s.address().port}`;
  await p.route('**/bos.html', r => r.fulfill({ contentType: 'text/html', body: '<body></body>' })); await p.goto(kok + '/bos.html');
  const d = await p.evaluate(async () => { const c = (await import('/sis.js')).bulut().image; return [...c.getContext('2d').getImageData(0, 0, c.width, c.height).data]; });
  yaz('Efekt/Sis_Bulut.png', png(256, 256, Buffer.from(d))); isBitti('efekt/sis', oz, ['Efekt/Sis_Bulut.png']); await b.close(); s.close();
}
const oz2 = kaynakOzet(['desen.js', 'desen2.js', 'desen50.js', 'efekt50veri.js', 'kutu50.js'], []);
if (!guncelMi('efekt/isik', oz2)) {
  const { chromium } = createRequire(import.meta.url)('playwright'), s = await sunucuAc(), b = await chromium.launch(), p = await b.newPage(), kok = `http://127.0.0.1:${s.address().port}`;
  await p.route('**/bos.html', r => r.fulfill({ contentType: 'text/html', body: '<body></body>' })); await p.goto(kok + '/bos.html');
  const d = await p.evaluate(async () => { const D = await import('/desen.js'), { EFEKT } = await import('/efekt50veri.js'), o = {}; for (const id of new Set([...Object.getOwnPropertyNames(D.DESEN), ...Object.keys(EFEKT), 'altin'])) o[id] = [D.efTur(id), ...D.renkler(id).slice(0, 2)]; return o; });
  yaz('Veri/sandik_isik.json', JSON.stringify({ isik: d })); isBitti('efekt/isik', oz2, ['Veri/sandik_isik.json']); await b.close(); s.close();
}
console.log(JSON.stringify({ yeni: sayac.yeni, degisen: sayac.degisen, ayni: sayac.ayni }));
