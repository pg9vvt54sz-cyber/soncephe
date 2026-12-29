// aktarılan GLB'lerin görüntüsü: node goster.mjs cikti.png "A.glb,B.glb" ["klip=Ad&t=.4&aci=.6"]
import { createRequire } from 'node:module';
import { sunucuAc } from './tarayici.mjs';
const { chromium } = createRequire(import.meta.url)('playwright'), [, , c, a, ek = ''] = process.argv, s = await sunucuAc(), b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), p = await b.newPage({ viewport: { width: 1500, height: 900 } });
p.on('pageerror', e => console.log('HATA', e.message)); await p.goto(`http://127.0.0.1:${s.address().port}/__aktar/gor.html?a=${encodeURIComponent(a)}&${ek}`); await p.waitForFunction(() => window.bitti, null, { timeout: 55000 }); const h = await p.evaluate(() => hatalar); if (h.length) console.log(h.join('\n')); await p.screenshot({ path: c }); await b.close(); s.close();
