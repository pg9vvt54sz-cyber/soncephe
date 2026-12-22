// v18: bütün evlerde kapı → içeri → koridor → (çok katlıysa) her kat → çatı yürüyüşü (fizik kopyasıyla)
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await (await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 })).newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.goto('http://localhost:8765/test.html#test'); await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  await p.evaluate(() => document.getElementById('startBtn').click()); await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 240000 }); await p.waitForTimeout(500);
  console.log(await p.evaluate(() => { const say = {}, kotu = [];
    for (const h of __sc.houseObjs) { const P = { x: h.nav.out[0], y: 0, z: h.nav.out[1] }; let takildi = null;
      const go = (t, name) => { for (let i = 0; i < 900; i++) { const dx = t[0] - P.x, dz = t[1] - P.z, L = Math.hypot(dx, dz); if (L < 0.14) return true; const sp = Math.min(0.06, L); P.x += dx / L * sp; P.z += dz / L * sp; __sc.collide(P, 0.38, P.y); P.y = __sc.groundAt(P.x, P.z, P.y); } takildi = name + `@(${P.x.toFixed(1)},${P.y.toFixed(1)},${P.z.toFixed(1)})`; return false; };
      const n = h.nav; let ok = go(n.inn, 'kapı') && go(n.cor, 'koridor');
      if (ok && h.floors >= 1 && n.bot) { ok = go(n.bot, 'merdiven altı'); for (let k = 0; ok && k < h.floors; k++) { ok = go(n.top, 'kat' + (k + 1)); if (ok && k < h.floors - 1) ok = go(n.sideTop, 'sahanlık') && go(n.sideBot, 'yan') && go(n.bot, 'sonraki merdiven'); } if (ok && Math.abs(P.y - h.height) > 0.5) { ok = false; takildi = 'çatı y=' + P.y.toFixed(2) + '≠' + h.height; } }
      const k = h.style + h.floors; say[k] ??= [0, 0]; say[k][0]++; if (ok) say[k][1]++; else if (kotu.length < 14) kotu.push(k + '@' + h.x.toFixed(0) + ',' + h.z.toFixed(0) + ' ' + takildi); }
    return Object.entries(say).map(([k, v]) => k + ': ' + v[1] + '/' + v[0]).join(' · ') + '\n' + kotu.join('\n'); }));
  console.log(logs.join('\n') || 'hata yok'); await b.close();
})();
