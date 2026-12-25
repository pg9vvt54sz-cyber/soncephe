// bugünkü kliplerin adları/süreleri: node klip_liste.cjs
const { chromium } = require('playwright'); setTimeout(() => process.exit(2), 85000);
(async () => { const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), p = await (await b.newContext({ viewport: { width: 320, height: 200 }, serviceWorkers: 'block' })).newPage(); p.on('pageerror', e => console.log('HATA', e.message.slice(0, 200)));
await p.goto('http://127.0.0.1:8790/site/test.html?silahli#test'); await p.waitForFunction(() => window.__scL?.ASSETS.AnimTabanca && __scL.lobby?.rig, null, { timeout: 60000 });
console.log(await p.evaluate(() => { const c = __scL.clipsFrom('Erkek'); return Object.keys(c).map(k => k + ':' + c[k].duration.toFixed(2) + (c[k].userData?.natZ ? '/' + (+c[k].userData.natZ).toFixed(2) : '')).join(' '); })); await b.close(); process.exit(0); })();
