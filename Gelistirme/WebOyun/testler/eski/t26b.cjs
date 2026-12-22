const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error' || m.type() === 'warning') logs.push('CON ' + m.text().slice(0, 200)); });
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  const t0 = Date.now(); await p.evaluate(() => document.getElementById("startBtn").click());
  await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 180000 });
  logs.push('maç açılış ' + (Date.now() - t0) + ' ms');
  await p.waitForTimeout(1000);
  logs.push(await p.evaluate(() => { const H = __sc.houseObjs; const st = {}; for (const h of H) st[h.style + h.floors] = (st[h.style + h.floors] || 0) + 1; let tri = 0, calls = 0; return `ev=${H.length} ${JSON.stringify(st)} birleşik çizim=${window.__evCagri} kutu=${__sc.boxes.length}`; }));
  logs.push(await p.evaluate(() => { const r = window.__scR = []; const info = renderer => 0; return 'ok'; }));
  // fizik kopyası ile yürüyüş: kapı → merdiven → her kat → çatı
  const res = await p.evaluate(() => {
    const out = []; let worst = null;
    const cands = __sc.houseObjs.filter(h => h.floors >= 2).sort((a, b) => b.floors - a.floors).slice(0, 6);
    for (const h of cands) {
      const P = { x: h.nav.out[0], y: 0, z: h.nav.out[1] }; let falls = 0, stuck = null;
      const go = (t, name) => { for (let i = 0; i < 900; i++) { const dx = t[0] - P.x, dz = t[1] - P.z, L = Math.hypot(dx, dz); if (L < 0.12) return true; const sp = Math.min(0.06, L); P.x += dx / L * sp; P.z += dz / L * sp; __sc.collide(P, 0.38, P.y); const gh = __sc.groundAt(P.x, P.z, P.y); if (P.y - gh > 0.45) falls++; P.y = gh; } stuck = stuck || name + ` @(${P.x.toFixed(1)},${P.y.toFixed(2)},${P.z.toFixed(1)})`; return false; };
      const n = h.nav; let ok = go(n.inn, 'kapı') && go(n.cor, 'koridor') && go(n.bot, 'merdiven altı');
      const ys = [P.y];
      for (let k = 0; ok && k < h.floors; k++) { ok = go(n.top, 'kat' + (k + 1)); ys.push(+P.y.toFixed(2)); if (ok && k < h.floors - 1) ok = go(n.sideTop, 'sahanlık') && go(n.sideBot, 'yan') && go(n.bot, 'sonraki merdiven'); }
      // duvar testi
      const Q = { x: n.wallIn[0], y: 0.12, z: n.wallIn[1] }; for (let i = 0; i < 200; i++) { const dx = n.wallOut[0] - Q.x, dz = n.wallOut[1] - Q.z, L = Math.hypot(dx, dz); Q.x += dx / L * 0.06; Q.z += dz / L * 0.06; __sc.collide(Q, 0.38, Q.y); }
      const blocked = Math.hypot(Q.x - n.wallOut[0], Q.z - n.wallOut[1]) > 2.0;
      out.push(`${h.style}${h.floors} çatı=${h.height} vardı=${ok} y=${ys.join('→')} düşme=${falls} duvar engelledi=${blocked}${stuck ? ' TAKILDI ' + stuck : ''}`);
    }
    return out.join('\n');
  });
  logs.push(res);
  // görüntüler: kapının önü, içeride, çatıda
  const h = await p.evaluate(() => { const h = __sc.houseObjs.find(h => h.floors === 3) || __sc.houseObjs[0]; for (const b of __sc.bots) { b.alive = false; b.rig.root.visible = false; } return h; });
  const shot = async (name, x, y, z, yawTo) => { await p.evaluate(([x, y, z, t]) => { const P = __sc.player; P.state = 'ground'; P.fpp = true; P.pos.set(x, y, z); P.vel.y = 0; P.yaw = Math.atan2(-(t[0] - x), -(t[1] - z)); P.pitch = -0.05; }, [x, y, z, yawTo]); await p.waitForTimeout(1500); await p.screenshot({ path: 'v26_' + name + '.png' }); };
  const n = h.nav, far = [n.out[0] + (n.out[0] - n.inn[0]) * 4, n.out[1] + (n.out[1] - n.inn[1]) * 4];
  await shot('dis', far[0], 0, far[1], n.inn);
  await shot('ic', n.inn[0], 0.12, n.inn[1], n.bot);
  await shot('merdiven', n.bot[0], 0.12, n.bot[1], n.top);
  await shot('cati', n.top[0], h.height, n.top[1], n.out);
  logs.push(await p.evaluate(() => 'oyuncu y=' + __sc.player.pos.y.toFixed(2)));
  console.log(logs.join('\n')); await b.close();
})();
