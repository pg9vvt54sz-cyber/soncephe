const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await (await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 2 })).newPage(); const logs = []; p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error' && !/Failed to load/.test(m.text())) logs.push(m.text().slice(0, 200)); });
  await p.goto('http://localhost:8765/test.html#test'); await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  console.log('lobi tuval', await p.evaluate(() => document.getElementById('c').width));
  await p.evaluate(() => document.getElementById('startBtn').click()); await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 240000 });
  await p.evaluate(() => { const P = __sc.player; P.state = 'ground'; P.fpp = true; P.pos.set(20, 0, 60); P.vel.set(0, 0, 0); });
  for (let i = 0; i < 14; i++) { await p.waitForTimeout(4000); console.log(i, JSON.stringify(await p.evaluate(() => ({ i: __sc.kalite.i, fps: +__sc.kalite.fps.toFixed(1), kilit: Math.round(__sc.kalite.kilit), w: document.getElementById('c').width, h: document.getElementById('c').height, css: document.getElementById('c').clientWidth })))); if (i === 0 || i === 13) await p.screenshot({ path: `v39_${i}.png` }); }
  console.log(logs.join('\n') || 'hata yok'); await b.close();
})();
