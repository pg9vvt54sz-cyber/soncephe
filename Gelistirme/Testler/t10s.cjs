const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, deviceScaleFactor: 3 });
  const p = await ctx.newPage(); p.on('console', m => { if (/silah|Error/.test(m.text())) console.log(m.type(), m.text()); }); p.on('pageerror', e => console.log('ERR', e.message));
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 120000 });
  await p.waitForTimeout(2500);
  await p.screenshot({ path: 'v10_holdA.png', clip: { x: 300, y: 110, width: 220, height: 140 } }); await p.evaluate(() => { window.__hideW = true; }); await p.waitForTimeout(300);
  await b.close();
})();
