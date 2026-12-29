// Savaş efektlerinin dokusu → Art/Web/Efekt. Sis yumağının dokusu sis.js bulut() ile çizilir (tohumlu; hep aynı resim).
import { createRequire } from 'node:module'; import { sunucuAc } from './tarayici.mjs'; import { yaz, png, kaynakOzet, guncelMi, isBitti, sayac } from './yaz.mjs';
const oz = kaynakOzet(['sis.js'], []);
if (!guncelMi('efekt/sis', oz)) {
  const { chromium } = createRequire(import.meta.url)('playwright'), s = await sunucuAc(), b = await chromium.launch(), p = await b.newPage(), kok = `http://127.0.0.1:${s.address().port}`;
  await p.route('**/bos.html', r => r.fulfill({ contentType: 'text/html', body: '<body></body>' })); await p.goto(kok + '/bos.html');
  const d = await p.evaluate(async () => { const c = (await import('/sis.js')).bulut().image; return [...c.getContext('2d').getImageData(0, 0, c.width, c.height).data]; });
  yaz('Efekt/Sis_Bulut.png', png(256, 256, Buffer.from(d))); isBitti('efekt/sis', oz, ['Efekt/Sis_Bulut.png']); await b.close(); s.close();
}
console.log(JSON.stringify({ yeni: sayac.yeni, degisen: sayac.degisen, ayni: sayac.ayni }));
