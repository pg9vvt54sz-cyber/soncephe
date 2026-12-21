const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  await p.click('#startBtn');
  await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 180000 });
  await p.waitForTimeout(1200);
  await p.evaluate(() => { const P = __sc.player; P.state = 'ground'; P.pos.y = 0; for (const b of __sc.bots) { b.alive = false; b.rig.root.visible = false; } });
  // jiroskop
  const y0 = await p.evaluate(() => { const s = JSON.parse(localStorage.getItem('sc_ayar') || '{}'); return __sc.player.yaw; });
  await p.evaluate(async () => { __sc.settings.gyroMode = 'her'; await __sc.enableGyro(); });
  const gy = await p.evaluate(async () => { const st = window.settings || null; const ev = (b, g) => { const e = new Event('devicemotion'); e.rotationRate = { alpha: 0, beta: b, gamma: g }; e.interval = 16; window.dispatchEvent(e); };
    const before = [__sc.player.yaw, __sc.player.pitch]; for (let i = 0; i < 30; i++) { ev(20, 40); await new Promise(r => setTimeout(r, 20)); } return [...before, __sc.player.yaw, __sc.player.pitch, screen.orientation?.angle ?? -1]; });
  logs.push('jiroskop yaw/pitch önce ' + gy.slice(0,2).map(v => v.toFixed(3)) + ' sonra ' + gy.slice(2,4).map(v => v.toFixed(3)) + ' ekran açısı ' + gy[4]);
  // çoklu dokunuş: joystick + bakış + ateş aynı anda
  const cdp = await ctx.newCDPSession(p);
  const rect = async id => p.evaluate(i => { const r = document.getElementById(i).getBoundingClientRect(); return [r.x + r.width / 2, r.y + r.height / 2]; }, id);
  const J = await rect('joy'), F = await rect('bFire'); const L = [520, 200];
  const tp = (type, pts) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: pts.map(([x, y, id]) => ({ x, y, id })) });
  const a0 = await p.evaluate(() => [__sc.player.yaw, __sc.player.pos.x, __sc.player.pos.z, __sc.player.ammo ? 0 : 0]);
  const am0 = await p.evaluate(() => document.querySelector('#s1 .wp')?.textContent || '');
  await tp('touchStart', [[J[0], J[1], 1]]);
  await tp('touchMove', [[J[0], J[1] - 60, 1]]);
  await tp('touchStart', [[J[0], J[1] - 60, 1], [L[0], L[1], 2]]);
  await tp('touchStart', [[J[0], J[1] - 60, 1], [L[0], L[1], 2], [F[0], F[1], 3]]);
  for (let i = 1; i <= 8; i++) { await tp('touchMove', [[J[0], J[1] - 60, 1], [L[0] + i * 12, L[1], 2], [F[0], F[1], 3]]); await p.waitForTimeout(250); }
  const mid = await p.evaluate(() => ({ joy: Math.hypot(window.__joy?.x || 0, window.__joy?.y || 0) }));
  await tp('touchEnd', []);
  await p.waitForTimeout(300);
  const a1 = await p.evaluate(() => [__sc.player.yaw, __sc.player.pos.x, __sc.player.pos.z]);
  const am1 = await p.evaluate(() => document.querySelector('#s1 .wp')?.textContent || '');
  logs.push(`çoklu dokunuş: yaw ${a0[0].toFixed(3)}→${a1[0].toFixed(3)}, yer değişimi ${Math.hypot(a1[1] - a0[1], a1[2] - a0[2]).toFixed(2)} m, mermi '${am0.trim()}' → '${am1.trim()}'`);
  console.log(logs.join('\n')); await b.close();
})();
