const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error') logs.push('CONSOLE ' + m.text().slice(0, 200)); });
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  const t0 = Date.now(); await p.evaluate(() => document.getElementById("startBtn").click());
  await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 180000 });
  logs.push('maç açılış ' + (Date.now() - t0) + ' ms');
  await p.waitForTimeout(1500);
  logs.push(await p.evaluate(() => { const B = __sc.boxes; return 'kutu=' + B.length + ' metal=' + B.filter(b => b.mat === 'metal').length; }));
  // ışın testi hızı
  logs.push(await p.evaluate(() => { const P = __sc.player; const t = performance.now(); let s = 0; for (let i = 0; i < 2000; i++) { const a = i * 0.0031; s += __sc.rayBoxes ? 0 : 0; } return 'ok'; }));
  // en yakın bina kutusuna doğru yürü ve FPP ekran görüntüsü
  const r = await p.evaluate(async () => { const P = __sc.player; P.state = 'ground'; P.pos.y = 0; for (const b of __sc.bots) { b.alive = false; b.rig.root.visible = false; }
    let best = null, bd = 1e9; for (const b of __sc.boxes) { if (b.h < 6 || b.mat === 'metal') continue; const cx = (b.x0 + b.x1) / 2, cz = (b.z0 + b.z1) / 2, d = Math.hypot(cx - P.pos.x, cz - P.pos.z); if (d < bd) { bd = d; best = b; } }
    const cz = (best.z0 + best.z1) / 2; P.pos.set(best.x0 - 3, 0, cz); P.yaw = Math.PI / 2 * 3 / 3 * 1; P.yaw = -Math.PI / 2; P.pitch = 0; P.fpp = true; return [best.x0, best.x1, best.z0, best.z1, best.h]; });
  logs.push('bina kutusu ' + r.map(v => v.toFixed(1)).join(','));
  await p.evaluate(() => window.dispatchEvent(new KeyboardEvent('keydown', { code: 'KeyW' }))); await p.waitForTimeout(3500); await p.evaluate(() => window.dispatchEvent(new KeyboardEvent('keyup', { code: 'KeyW' })));
  logs.push(await p.evaluate(b => 'duvara yürüdü x=' + __sc.player.pos.x.toFixed(2) + ' (duvar ' + b[0].toFixed(2) + ')', r));
  await p.screenshot({ path: 'v22_duvar_fpp.png' });
  // araç çarpışması: en yakın araca yürü
  logs.push(await p.evaluate(() => { const P = __sc.player, V = __sc.vehicles || []; return 'araç sayısı ' + V.length; }));
  // düşman görünürlüğü: bir botu 12 m önüne koy, ateş ettir
  await p.evaluate(() => { const P = __sc.player; P.pos.set(P.pos.x - 20, 0, P.pos.z); P.fpp = false; const b = __sc.bots[0]; b.alive = true; b.rig.root.visible = true; b.pos.set(P.pos.x - 14, 0, P.pos.z + 3); b.lastShot = performance.now(); P.yaw = Math.PI / 2; });
  await p.waitForTimeout(600); await p.screenshot({ path: 'v22_dusman.png' });
  await p.evaluate(() => { document.getElementById('fullmap').classList.add('on'); }); await p.waitForTimeout(800); await p.screenshot({ path: 'v22_harita.png' });
  console.log(logs.join('\n')); await b.close();
})();
