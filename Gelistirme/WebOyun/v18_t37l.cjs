const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await (await b.newContext({ viewport: { width: 1280, height: 640 }, deviceScaleFactor: 1 })).newPage(); const logs = []; p.on('pageerror', e => logs.push(e.message));
  await p.goto('http://localhost:8765/test.html#test'); await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  await p.evaluate(() => document.getElementById('startBtn').click()); await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 240000 });
  const L = await p.evaluate(() => { const o = __sc.SEHIR.dok().ornek; const out = []; for (const ad of ['P_Levha_Dur', 'P_Levha_Hiz', 'P_Levha_Park', 'P_Levha_Yaya']) { const it = o[ad].find(q => Math.abs(q[6]) < 0.01 && Math.abs(q[7]) < 0.01 && [0,1,2,3].every(k => { const x = q[0] + Math.sin(q[3]) * k, z = q[2] + Math.cos(q[3]) * k; return k === 0 || !__sc.blocked(x, z, 0.4); })) || o[ad][0]; out.push([ad, ...it]); } return out; });
  for (const [ad, x, y, z, yaw] of L) { await p.evaluate(([x, z, yaw]) => { const P = __sc.player; P.state = 'ground'; P.fpp = true; const px = x + Math.sin(yaw) * 3 + Math.cos(yaw) * 0.5, pz = z + Math.cos(yaw) * 3 - Math.sin(yaw) * 0.5; P.pos.set(px, 0, pz); P.vel.set(0, 0, 0); P.yaw = Math.atan2(-(x - px), -(z - pz)); P.pitch = 0.1; }, [x, z, yaw]); await p.waitForTimeout(1500); await p.screenshot({ path: 'v37_' + ad + '.png' }); }
  console.log(logs.join('\n') || 'hata yok'); await b.close();
})();
