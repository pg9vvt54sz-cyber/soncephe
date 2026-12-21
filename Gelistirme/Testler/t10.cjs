const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 2 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error' && !/ERR_UNSAFE_PORT|Failed to load resource/.test(m.text())) logs.push('console: ' + m.text()); });
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 120000 });
  await p.waitForTimeout(3000); await p.screenshot({ path: 'v10_lobi.png' });
  await p.click('#startBtn');
  await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 120000 });
  await p.waitForTimeout(2500);
  // yakın kamera: karakter önden
  await p.evaluate(() => { const P = __sc.player; P.yaw += Math.PI * 0.82; }); await p.waitForTimeout(1200); await p.screenshot({ path: 'v10_hold.png' });
  await p.evaluate(() => { __sc.player.yaw -= Math.PI * 0.82; });
  await p.tap('#bCrouch'); await p.waitForTimeout(1200); await p.screenshot({ path: 'v10_crouch.png' });
  await p.tap('#bProne'); await p.waitForTimeout(1500); await p.screenshot({ path: 'v10_prone.png' });
  await p.tap('#bProne'); await p.waitForTimeout(800);
  await p.tap('#bLeanL'); await p.waitForTimeout(800); await p.screenshot({ path: 'v10_lean.png' }); await p.tap('#bLeanL');
  await p.tap('#bNvg'); await p.waitForTimeout(800); await p.screenshot({ path: 'v10_nvg.png' }); logs.push('nvg filter=' + await p.evaluate(() => document.getElementById('c').style.filter.slice(0, 40)));
  await p.tap('#bNvg');
  // HUD düzenleyici: takım panelini sürükle
  await p.tap('#pauseBtn'); await p.waitForTimeout(400); await p.click('[data-tab="kontrol"]'); await p.waitForTimeout(300); await p.click('#openEd'); await p.waitForTimeout(500); await p.click('#edMove'); await p.waitForTimeout(200);
  const r = await p.evaluate(() => { const r = document.getElementById('teamBox').getBoundingClientRect(); return [r.x + 30, r.y + 10]; });
  await p.mouse.move(r[0], r[1]); await p.mouse.down(); await p.mouse.move(r[0] + 250, r[1] + 120, { steps: 6 }); await p.mouse.up(); await p.waitForTimeout(300);
  await p.screenshot({ path: 'v10_ed.png' }); await p.click('#edSave'); await p.click('#edExit'); await p.waitForTimeout(300);
  logs.push('team saved=' + await p.evaluate(() => JSON.stringify(JSON.parse(localStorage.getItem('sc_ayarlar')).hud.L[0]?.teamBox)));
  logs.push('IK hand dist=' + await p.evaluate(() => { const rig = __sc.player.rig, H = rig.bones.Left_Hand, t = rig.weaponModel.localToWorld(rig.grip.clone()); const h = H.getWorldPosition(t.clone().set(0,0,0)); return h.distanceTo(t).toFixed(3) + ' clip=' + rig.curName; }));
  console.log(logs.join('\n')); await b.close();
})();
