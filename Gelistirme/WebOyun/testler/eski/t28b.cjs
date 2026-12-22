const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = []; p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error') logs.push('CONSOLE ' + m.text()); });
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 240000 });
  await p.waitForTimeout(1500); await p.screenshot({ path: 'shots28/lobi.png' });
  await p.evaluate(() => document.getElementById("startBtn").click()); await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 240000 });
  await p.waitForTimeout(800);
  const has = await p.evaluate(() => ['Walk_B', 'Walk_L', 'Walk_R', 'Sprint_F', 'Climb_1m', 'Crouch_Walk_F', 'Roll', 'Death_Back', 'Heal_Use'].filter(n => !__sc.player.rig.clips[n]));
  logs.push('eksik klip: ' + JSON.stringify(has));
  // açık alan bul
  const spot = await p.evaluate(() => { for (let i = 0; i < 400; i++) { const x = (Math.random() - 0.5) * 700, z = (Math.random() - 0.5) * 700; if (!__sc.boxes.some(b => x > b.x0 - 6 && x < b.x1 + 6 && z > b.z0 - 6 && z < b.z1 + 6)) return [x, z]; } return [0, 0]; });
  await p.evaluate(([x, z]) => { const P = __sc.player; P.state = 'ground'; P.pos.set(x, 0, z); P.yaw = 0; P.pitch = 0; P.fpp = false; P.vel.set(0, 0, 0); for (const b of __sc.bots) b.pos.set(9999, 0, 9999); }, spot);
  await p.waitForTimeout(600);
  const seq = [['KeyW', 'Run_F'], ['KeyS', 'Walk_B'], ['KeyA', 'Run_F'], ['KeyD', 'Run_F'], ['AltLeft+KeyA', 'Walk_L'], ['AltLeft+KeyD', 'Walk_R']];
  for (const [k0, want] of seq) { const ks = k0.split('+'), k = ks[ks.length - 1]; for (const x of ks) await p.keyboard.down(x); await p.waitForTimeout(700); const r = await p.evaluate(() => [__sc.player.rig.curName, +__sc.player.rig.cur.timeScale.toFixed(2), +__sc.player.rig.legYaw.toFixed(2)]); await p.screenshot({ path: `shots28/${k0}_${want}.png` }); for (const x of ks) await p.keyboard.up(x); logs.push(`${k}: ${JSON.stringify(r)} beklenen ${want} ${r[0] === want ? 'TAMAM' : 'HATA'}`); await p.waitForTimeout(300); }
  // depar
  await p.keyboard.down('KeyW'); await p.keyboard.down('ShiftLeft'); await p.waitForTimeout(700); logs.push('depar: ' + await p.evaluate(() => __sc.player.rig.curName)); await p.screenshot({ path: 'shots28/depar.png' }); await p.keyboard.up('ShiftLeft'); await p.keyboard.up('KeyW');
  // çömelme yönleri
  await p.evaluate(() => { __sc.player.stance = 1; }); await p.waitForTimeout(300);
  for (const [k, want] of [['KeyA', 'Crouch_Walk_F'], ['KeyS', 'Crouch_Walk_F']]) { await p.keyboard.down(k); await p.waitForTimeout(600); const n = await p.evaluate(() => __sc.player.rig.curName); await p.screenshot({ path: `shots28/${want}.png` }); await p.keyboard.up(k); logs.push(`çömelme ${k}: ${n} ${n === want ? 'TAMAM' : 'HATA'}`); }
  await p.evaluate(() => { __sc.player.stance = 0; });
  // tırmanma: 0.8–2.2 m engel bul
  const cl = await p.evaluate(() => { const ok = __sc.boxes.filter(b => !b.ray && b.y0 == null && b.h > 0.8 && b.h < 2.2 && b.x1 - b.x0 > 1.2 && b.z1 - b.z0 > 1.2);
    for (const b of ok) { const z = (b.z0 + b.z1) / 2, x = b.x0 - 0.8; if (__sc.boxes.some(o => o !== b && x > o.x0 - 0.5 && x < o.x1 + 0.5 && z > o.z0 - 0.5 && z < o.z1 + 0.5)) continue; return { x, z, h: b.h, n: ok.length }; } return null; });
  logs.push('tırmanma adayı: ' + JSON.stringify(cl));
  if (cl) { await p.evaluate(c => { const P = __sc.player; P.pos.set(c.x, 0, c.z); P.yaw = -Math.PI / 2; P.vel.set(0, 0, 0); P.onGround = true; }, cl); // -x yönüne bakış: fwd=(-sin,-cos) → +x
    await p.waitForTimeout(400); await p.keyboard.press('Space'); await p.waitForTimeout(250); const mid = await p.evaluate(() => [__sc.player.rig.curName, !!__sc.player.climb, +__sc.player.pos.y.toFixed(2)]); await p.screenshot({ path: 'shots28/tirmanma.png' });
    await p.waitForTimeout(3000); const end = await p.evaluate(() => [__sc.player.rig.curName, !!__sc.player.climb, +__sc.player.pos.y.toFixed(2), __sc.player.onGround]); await p.screenshot({ path: 'shots28/tirmanma_son.png' });
    logs.push(`tırmanma orta ${JSON.stringify(mid)} son ${JSON.stringify(end)} hedef y ${cl.h.toFixed(2)} ${Math.abs(end[2] - cl.h) < 0.1 ? 'TAMAM' : 'HATA'}`); }
  // sert iniş → yuvarlanma
  await p.evaluate(([x, z]) => { const P = __sc.player; P.climb = null; P.hp = 100; P.animLock = 0; window.__seen = []; const iv = setInterval(() => { const n = P.rig.curName; if (__seen[__seen.length-1] !== n) __seen.push(n); }, 15); setTimeout(() => clearInterval(iv), 9000); P.pos.set(x, 6, z); P.vel.set(0, -10, 0); P.onGround = false; }, spot); await p.waitForTimeout(5000); logs.push('düşüş sonrası: ' + await p.evaluate(() => __seen.join(' > ') + ' hp ' + Math.round(__sc.player.hp)));
  // bot ölüm çeşidi
  const bd = await p.evaluate(() => { const b = __sc.bots.find(b => b.alive); b.damage(999, __sc.player, null, 'patlama'); return b.rig.curName; }); logs.push('patlamada bot: ' + bd + (bd === 'Hit_Knockback' ? ' TAMAM' : ' HATA'));
  console.log(logs.join('\n')); await b.close();
})();
