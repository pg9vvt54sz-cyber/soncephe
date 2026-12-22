const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await (await b.newContext({ viewport: { width: 1280, height: 640 }, deviceScaleFactor: 1 })).newPage(); const logs = []; p.on('pageerror', e => logs.push(e.message));
  await p.goto('http://localhost:8765/test.html#test'); await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  await p.evaluate(() => document.getElementById('startBtn').click()); await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 240000 });
  await p.addStyleTag({ content: '#hud{opacity:0!important}' });
  const n = await p.evaluate(() => { const H = __sc.houseObjs, sec = []; for (const st of ['ev1', 'ev2', 'apartman2', 'apartman3', 'dukkan1', 'ev1']) { const l = H.filter(h => h.style + h.floors === st); sec.push(l[Math.floor(l.length * (sec.length * 0.17 + 0.1))]); } window.__ev = sec; return sec.length; });
  for (let i = 0; i < n; i++) for (const k of [0, 1]) {
    await p.evaluate(([i, k]) => { const h = __ev[i], P = __sc.player; // evin içinde en açık iki bakış
      const dolu = (x, z, r) => { const q = { x, y: 0.13, z }; __sc.collide(q, r, 0.13); return Math.hypot(q.x - x, q.z - z) > 0.01; }; const c = Math.cos(h.yaw), s = Math.sin(h.yaw), ad = []; for (let u = -h.w / 2 + 1.2; u < h.w / 2 - 1; u += 1) for (let v = -h.d / 2 + 1.2; v < h.d / 2 - 1; v += 1) { const x = h.x + u * c + v * s, z = h.z - u * s + v * c; if (dolu(x, z, 0.35)) continue; for (let a = 0; a < 6.28; a += 0.52) { let L = 0; while (L < 7 && !dolu(x - Math.sin(a) * L, z - Math.cos(a) * L, 0.1)) L += 0.25; ad.push([L, x, z, a]); } }
      ad.sort((p, q) => q[0] - p[0]); const b0 = ad[0], q = k ? ad.find(t => Math.hypot(t[1] - b0[1], t[2] - b0[2]) > 3 && Math.abs(Math.cos(t[3] - b0[3])) < 0.8) || ad[5] : b0;
      P.state = 'ground'; P.fpp = true; P.pos.set(q[1], 0.13, q[2]); P.vel.set(0, 0, 0); P.yaw = q[3]; P.pitch = -0.2; }, [i, k]);
    await p.waitForTimeout(1500); await p.screenshot({ path: `v38_${i}_${k}.png` }); }
  console.log(logs.join('\n') || 'hata yok'); await b.close();
})();
