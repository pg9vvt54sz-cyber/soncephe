const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error' && !/Failed to load resource|ERR_TUNNEL|net::/.test(m.text())) logs.push('console: ' + m.text()); });
  await p.goto('http://localhost:8099/#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  await p.waitForTimeout(2500); await p.screenshot({ path: 'v12_lobi.png' });
  logs.push('online pill: ' + await p.evaluate(() => document.getElementById('onl')?.textContent));
  await p.click('#startBtn');
  await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 180000 });
  await p.waitForTimeout(2000);
  logs.push('bots=' + await p.evaluate(() => __sc.bots.length));
  const spots = [[0, 0], [-180, -160], [170, -150], [-160, 170], [150, 160], [60, -40], [-90, 30], [230, 0]];
  let i = 0;
  for (const [x, z] of spots) {
    await p.evaluate(([x, z]) => { const P = __sc.player; P.pos.set(x, 0.5, z); P.vel && P.vel.set(0, 0, 0); P.yaw = (x + z) * 0.01; }, [x, z]);
    // ileri yürü 2 sn
    await p.evaluate(() => window.dispatchEvent(new KeyboardEvent('keydown', { code: 'KeyW', key: 'w' })));
    await p.waitForTimeout(2200);
    await p.evaluate(() => window.dispatchEvent(new KeyboardEvent('keyup', { code: 'KeyW', key: 'w' })));
    await p.waitForTimeout(600);
    const r = await p.evaluate(() => { const P = __sc.player; return { x: +P.pos.x.toFixed(1), y: +P.pos.y.toFixed(2), z: +P.pos.z.toFixed(1), g: P.onGround, hp: Math.round(P.hp) }; });
    logs.push(`nokta ${i} (${x},${z}) -> ${JSON.stringify(r)}`);
    if (i % 2 === 0) await p.screenshot({ path: `v12_harita_${i}.png` });
    i++;
  }
  // tam harita
  await p.evaluate(() => document.getElementById('mm').click()); await p.waitForTimeout(800); await p.screenshot({ path: 'v12_fullmap.png' });
  logs.push('fullmap on=' + await p.evaluate(() => document.getElementById('fullmap').classList.contains('on')));
  const fps = await p.evaluate(() => new Promise(r => { let n = 0; const t0 = performance.now(); (function f() { n++; if (performance.now() - t0 < 3000) requestAnimationFrame(f); else r((n / 3).toFixed(1)); })(); }));
  logs.push('fps(swiftshader)=' + fps);
  console.log(logs.join('\n')); await b.close();
})();
