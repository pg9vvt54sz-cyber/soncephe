const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  const logs = []; p.on('console', m => { if (m.type() === 'error' || m.type()==='warning' && !/GL Driver/.test(m.text())) logs.push(m.type() + ': ' + m.text()); }); p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 120000 });
  await p.waitForTimeout(1500); await p.screenshot({ path: 'v8g_lobi.png' });
  await p.tap('#startBtn');
  await p.waitForFunction(() => document.getElementById('hud').classList.contains('on') || /hata/i.test(document.getElementById('loadTxt').textContent), null, { timeout: 180000 });
  await p.waitForTimeout(4000);
  // en yakın bota dön
  await p.evaluate(() => { const P = __sc.player; let best = null, bd = 1e9; for (const b of __sc.bots) { const d = b.pos.distanceTo(P.pos); if (d < bd) { bd = d; best = b; } } best.pos.set(P.pos.x, 0, P.pos.z - 14); best.state = 'devriye'; best.diff = 0; P.yaw = 0; P.pitch = 0.02; window.__bot = best; });
  await p.waitForTimeout(600); await p.screenshot({ path: 'v8g_hip.png' });
  await p.tap('#bAim'); await p.waitForTimeout(800); await p.screenshot({ path: 'v8g_red.png' });
  const hp0 = await p.evaluate(() => __bot.hp);
  await p.evaluate(() => { __bot.pos.set(__sc.player.pos.x, 0, __sc.player.pos.z - 14); }); 
  // ateş: 6 atış (tek tek dokun)
  for (let i = 0; i < 4; i++) { await p.evaluate(() => { const P = __sc.player, c = __sc.cam.position, b = __bot; b.pos.set(P.pos.x, 0, P.pos.z - 14); b.goal = null; b.state = 'devriye'; b.speedMul = 0; b.think = 99;
    const dx = b.pos.x - c.x, dz = b.pos.z - c.z, dy = b.pos.y + 1.25 - c.y; P.yaw = Math.atan2(-dx, -dz); P.pitch = Math.atan2(dy, Math.hypot(dx, dz)); }); await p.waitForTimeout(400); }
  await p.screenshot({ path: 'v8g_aimed.png' });
  const hold = async (id, ms) => { await p.evaluate(id => { const el = document.getElementById(id), r = el.getBoundingClientRect(); const t = new Touch({ identifier: 77, target: el, clientX: r.x + r.width / 2, clientY: r.y + r.height / 2 }); el.dispatchEvent(new TouchEvent('touchstart', { touches: [t], changedTouches: [t], bubbles: true, cancelable: true })); window.__t = t; }, id);
    await p.waitForTimeout(ms); await p.evaluate(id => { const el = document.getElementById(id); el.dispatchEvent(new TouchEvent('touchend', { touches: [], changedTouches: [window.__t], bubbles: true, cancelable: true })); }, id); };
  await p.evaluate(() => { __sc.player.scope = 'kirmizi'; }); await p.waitForTimeout(300);
  for (let i = 0; i < 3; i++) { await p.evaluate(() => { const P = __sc.player, c = __sc.cam.position, b = __bot; const dx = b.pos.x - c.x, dz = b.pos.z - c.z, dy = b.pos.y + 1.25 - c.y; P.yaw = Math.atan2(-dx, -dz); P.pitch = Math.atan2(dy, Math.hypot(dx, dz)); }); await p.waitForTimeout(400); }
  await p.screenshot({ path: 'v8g_aim2.png' }); await hold('bFire', 1500); await p.screenshot({ path: 'v8g_fire.png' });
  logs.push('ammo ' + await p.evaluate(() => JSON.stringify(__sc.player.ammo.M416) + ' pitch ' + __sc.player.pitch.toFixed(3) + ' kick ' + __sc.player.kick.toFixed(3)));
  const hp1 = await p.evaluate(() => __bot.hp);
  logs.push('bot hp ' + hp0 + ' -> ' + hp1);
  await p.evaluate(() => { const P = __sc.player; P.scopes.push('x4'); P.scope = 'x4'; });
  await p.waitForTimeout(800); await p.screenshot({ path: 'v8g_x4.png' });
  await p.evaluate(() => { __sc.player.scope = 'demir'; }); await p.waitForTimeout(800); await p.screenshot({ path: 'v8g_iron.png' });
  await p.tap('#bAim'); await p.waitForTimeout(500); await p.tap('#bLeanR'); await p.waitForTimeout(800); await p.screenshot({ path: 'v8g_lean.png' });
  console.log(logs.slice(0, 40).join('\n'));
  await b.close();
})();
