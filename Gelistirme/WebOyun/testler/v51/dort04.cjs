// açılışta ve lobide bulunamayan (404) dosyalar
const { chromium } = require('playwright'); setTimeout(() => process.exit(2), 100000);
(async () => { const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), p = await (await b.newContext({ viewport: { width: 896, height: 414 }, hasTouch: true, serviceWorkers: 'block' })).newPage(); const y = new Set();
  p.on('response', r => { if (r.status() >= 400) y.add(r.status() + ' ' + r.url().replace(/^.*\/site\//, '')); }); p.on('pageerror', e => console.log('HATA', e.message));
  await p.goto(`http://127.0.0.1:${process.env.HP || 8793}/site/test.html?telefon#test1`); await p.waitForFunction(() => window.__scL?.state === 'lobby' && __scL.lobby?.rig, null, { timeout: 80000 }); await new Promise(r => setTimeout(r, 6000)); console.log([...y].join('\n') || '404 yok'); await b.close(); process.exit(0); })();
