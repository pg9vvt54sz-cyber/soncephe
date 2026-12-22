const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = []; p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  await p.evaluate(() => document.getElementById("startBtn").click()); await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 180000 });
  await p.waitForTimeout(1000);
  for (const [x, z, yaw] of [[0, 0, 0], [-150, 120, 1.2], [210, -180, 2.5], [-300, -300, 0.7]]) {
    await p.evaluate(([x, z, yaw]) => { const P = __sc.player; P.state = 'ground'; P.pos.set(x, 0, z); P.yaw = yaw; P.pitch = 0; P.fpp = true; }, [x, z, yaw]); await p.waitForTimeout(1500);
    logs.push(`(${x},${z}) hepsi ` + JSON.stringify(await p.evaluate(() => __sc.rinfo)) + ' evsiz ' + JSON.stringify(await p.evaluate(() => { __sc.hide('ev', false); const r = __sc.rinfo; __sc.hide('ev', true); return r; })) + ' triposuz ' + JSON.stringify(await p.evaluate(() => { __sc.hide('tripo', false); const r = __sc.rinfo; __sc.hide('tripo', true); return r; })));
  }
  logs.push('toplam üçgen: ' + JSON.stringify(await p.evaluate(() => __sc.stat())));
  console.log(logs.join('\n')); await b.close();
})();
