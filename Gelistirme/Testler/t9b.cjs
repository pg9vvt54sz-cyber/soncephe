const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 120000 });
  await p.click('#startBtn');
  await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 120000 });
  await p.waitForTimeout(1500);
  // 1) çatışmadaki bot: mesafe ve verdiği hasar (12 sn)
  await p.evaluate(() => { const P = __sc.player; P.hp = 100; P.armor = 0; P.helmet.dur = 0; window.__orig = P.pos.clone();
    const bs = __sc.bots.slice().sort((a, c) => a.pos.distanceTo(P.pos) - c.pos.distanceTo(P.pos)); for (const o of bs.slice(1)) { o.speedMul = 0; o.state = 'devriye'; o.target = null; o.cool = 1e9; }
    const bot = bs[0]; window.__bot = bot; bot.pos.set(P.pos.x, 0, P.pos.z - 40); bot.state = 'catisma'; bot.target = P; bot.react = 0.9; bot.engT = 0; window.__minD = 1e9; window.__samples = [];
    window.__iv = setInterval(() => { const d = bot.pos.distanceTo(P.pos); window.__minD = Math.min(window.__minD, d); window.__samples.push(d.toFixed(0)); P.pos.copy(window.__orig); P.hp = Math.max(P.hp, 1); }, 250); });
  await p.waitForTimeout(25000); logs.push("fps~" + await p.evaluate(() => { return new Promise(r => { let n = 0; const t0 = performance.now(); const f = () => { n++; if (performance.now() - t0 < 1000) requestAnimationFrame(f); else r(n); }; requestAnimationFrame(f); }); }));
  logs.push('combat: minDist=' + (await p.evaluate(() => __minD)).toFixed(1) + ' samples=' + await p.evaluate(() => __samples.filter((_, i) => i % 4 === 0).join(',')) + ' playerHP=' + (await p.evaluate(() => __sc.player.hp)).toFixed(0) + ' diff=' + await p.evaluate(() => JSON.parse(localStorage.getItem('sc_ayarlar') || '{}').diff ?? 1));
  logs.push('bot=' + await p.evaluate(() => { const b = __bot; return JSON.stringify({ st: b.state, react: b.react, cool: b.cool, ammo: b.ammo, engT: b.engT, pref: b.pref, alive: b.alive, sm: b.speedMul, tgt: b.target === __sc.player, stag: b.stagger, think: b.think, clip: b.rig.curName }); }));
  await p.evaluate(() => clearInterval(__iv));
  // 2) koşan bot: yana doğru koşarken nişan alıp ateş
  await p.evaluate(() => { const P = __sc.player, bot = __bot; bot.hp = 100; bot.state = 'arama'; bot.target = null; bot.cool = 1e9; bot.speedMul = 1.1; bot.pos.set(P.pos.x - 12, 0, P.pos.z - 22); bot.goal = P.pos.clone().set(P.pos.x + 40, 0, P.pos.z - 22); });
  logs.push('hp0=' + await p.evaluate(() => __bot.hp));
  await p.evaluate(() => { window.__aimIv = setInterval(() => { const P = __sc.player, c = __sc.cam.position, bot = __bot; bot.state = 'arama'; bot.react = 9; const dx = bot.pos.x - c.x, dz = bot.pos.z - c.z, dy = bot.pos.y + 1.2 - c.y; P.yaw = Math.atan2(dx, dz) + Math.PI; P.pitch = Math.atan2(dy, Math.hypot(dx, dz)); }, 30); });
  const el = await p.evaluate(() => { const r = document.getElementById('bFire').getBoundingClientRect(); return [r.x + r.width / 2, r.y + r.height / 2]; });
  await p.evaluate(([x, y]) => { const el = document.getElementById('bFire'); const t = new Touch({ identifier: 77, target: el, clientX: x, clientY: y }); window.__t = t; el.dispatchEvent(new TouchEvent('touchstart', { touches: [t], targetTouches: [t], changedTouches: [t], bubbles: true, cancelable: true })); }, el);
  await p.waitForTimeout(1600);
  await p.screenshot({ path: 'v9_run.png' });
  await p.evaluate(() => { const el = document.getElementById('bFire'); el.dispatchEvent(new TouchEvent('touchend', { touches: [], changedTouches: [window.__t], bubbles: true, cancelable: true })); clearInterval(__aimIv); });
  logs.push('running bot hp after 1.6s fire=' + (await p.evaluate(() => __bot.hp)).toFixed(0) + ' moved=' + await p.evaluate(() => __bot.pos.distanceTo(__sc.player.pos).toFixed(1)) + ' ammo=' + await p.evaluate(() => JSON.stringify(__sc.player.ammo.M416)));
  console.log(logs.join('\n')); await b.close();
})();
