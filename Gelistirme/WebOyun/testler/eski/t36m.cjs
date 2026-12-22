const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--enable-precise-memory-info'] });
  const p = await (await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 })).newPage();
  await p.goto('http://localhost:8765/test.html#test'); await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  const lobi = await p.evaluate(() => performance.memory.usedJSHeapSize);
  await p.evaluate(() => document.getElementById('startBtn').click()); await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 240000 }); await p.waitForTimeout(3000);
  console.log(await p.evaluate((lobi) => { const s = __sc.stat ? __sc.stat() : null; return JSON.stringify({ lobiMB: Math.round(lobi / 1e6), macMB: Math.round(performance.memory.usedJSHeapSize / 1e6), stat: s, anahtarlar: Object.keys(__sc).join(',') }); }, lobi));
  await b.close();
})();
