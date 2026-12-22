// v18 şehir: açılış, sayılar, hatalar ve bölge görüntüleri
const { chromium } = require('playwright');
const SADECE = process.argv[2] ? process.argv[2].split(',') : null;
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message + ' ' + (e.stack || '').split('\n').slice(1, 3).join(' | '))); p.on('console', m => { if (m.type() === 'error' || m.type() === 'warning') logs.push('CON ' + m.text().slice(0, 300)); });
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  const t0 = Date.now(); await p.evaluate(() => document.getElementById('startBtn').click());
  try { await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 240000 }); } catch (e) { console.log(logs.join('\n')); console.log('MAÇ AÇILMADI'); await p.screenshot({ path: 'v30_hata.png' }); await b.close(); return; }
  logs.push('maç açılış ' + (Date.now() - t0) + ' ms');
  await p.waitForTimeout(800);
  logs.push('özet ' + JSON.stringify(await p.evaluate(() => window.__sehir)));
  logs.push(await p.evaluate(() => { const st = __sc.stat(); const S = __sc.SEHIR.SAYIM; const top = Object.entries(S).sort((a, b) => b[1] - a[1]); return 'ev=' + __sc.houseObjs.length + ' kutu=' + __sc.boxes.length + ' çizim(ev)=' + window.__evCagri + '\nörnekler: ' + top.map(([k, v]) => k.replace('PH_', '') + '×' + v).join(' ') + '\nüçgen: ' + JSON.stringify(st); }));
  await p.evaluate(() => { for (const b of __sc.bots) { b.alive = false; b.rig.root.visible = false; } });
  const shot = async (name, x, y, z, hx, hz, pitch = -0.06, hava = false) => { if (SADECE && !SADECE.some(q => name.startsWith(q))) return;
    await p.evaluate(([x, y, z, hx, hz, pitch, hava]) => { const P = __sc.player; P.state = hava ? 'air' : 'ground'; P.chute = hava; P.fpp = true; P.pos.set(x, y, z); P.vel.set(0, 0, 0); P.yaw = Math.atan2(-(hx - x), -(hz - z)); P.pitch = pitch; }, [x, y, z, hx, hz, pitch, hava]);
    await p.waitForTimeout(hava ? 500 : 1300); if (hava) await p.evaluate(([x, y, z]) => { __sc.player.pos.set(x, y, z); __sc.player.vel.set(0, 0, 0); }, [x, y, z]); await p.waitForTimeout(hava ? 350 : 0);
    const r = await p.evaluate(() => __sc.rinfo); const r0 = await p.evaluate(() => { __sc.wg.visible = false; const q = __sc.rinfo; __sc.wg.visible = true; return q; }); await p.screenshot({ path: 'v30_' + name + '.png' }); const dk = await p.evaluate(() => __sc.SEHIR.olc(__sc.cam)); logs.push('   ' + Object.entries(dk).map(([k, v]) => k + ':' + v[0] + '/' + Math.round(v[1] / 1000) + 'k' + (v[2] ? '/g' + v[2] : '')).join('  ')); logs.push(name + ' çizim=' + r.calls + ' üçgen=' + r.tri + ' (şehirsiz ' + r0.calls + '/' + r0.tri + ')' + ' bölge=' + await p.evaluate(() => __sc.SEHIR.bolgeAdi(__sc.player.pos.x, __sc.player.pos.z))); };
  await shot('hava_merkez', -60, 150, 60, -60, -60, -0.9, true);
  await shot('hava_ucak', 300, 120, 200, 300, 320, -0.8, true);
  await shot('hava_us', -300, 130, -200, -300, -320, -0.85, true);
  await shot('meydan', 20, 0, 30, 60, 30);
  await shot('bulvar', 20, 0, -200, 20, 0);
  await shot('merkez_sokak', -90, 0, -122, -40, -122);
  await shot('apartman', 22, 0, -225, -40, -300);
  await shot('mahalle', -265, 0, -30, -330, -80);
  await shot('mahalle2', -300, 0, 30, -300, 120);
  await shot('sanayi', 300, 0, -220, 340, -300);
  await shot('park', -300, 0, 215, -300, 300);
  await shot('heli', -318, 0, 300, -335, 322);
  await shot('ucak', 310, 0, 280, 296, 322);
  await shot('ucak2', 280, 0, 330, 300, 320);
  await shot('yanik', 130, 0, -30, 300, -30);
  await shot('yanik2', 120, 0, 60, 160, 100);
  await shot('us', -205, 0, -310, -300, -310);
  await shot('us_ic', -260, 0, -300, -340, -340);
  // tam harita
  if (!SADECE || SADECE.includes('harita')) { await p.keyboard.press('m'); await p.waitForTimeout(600); await p.screenshot({ path: 'v30_harita.png' }); await p.keyboard.press('m'); }
  console.log(logs.join('\n')); await b.close();
})();
