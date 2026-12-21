const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, deviceScaleFactor: 3 });
  const p = await ctx.newPage();
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 120000 });
  await p.waitForTimeout(2500);
  await p.screenshot({ path: 'v10_holdA.png', clip: { x: 300, y: 110, width: 220, height: 140 } });
  // yan görünüm
  await p.mouse.move(420, 200); await p.mouse.down(); await p.mouse.move(540, 200, { steps: 5 }); await p.mouse.up(); await p.waitForTimeout(400);
  await p.screenshot({ path: 'v10_holdB.png', clip: { x: 300, y: 90, width: 240, height: 170 } });
  await b.close();
})();
