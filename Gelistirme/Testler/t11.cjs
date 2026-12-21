const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const mk = async (tag) => { const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 }); await ctx.route(/fonts\.googleapis|fonts\.gstatic/, r => r.abort());
    const p = await ctx.newPage(); p.on('pageerror', e => logs.push(tag + ' ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error' && !/Failed to load resource|ERR_FAILED/.test(m.text())) logs.push(tag + ' console: ' + m.text()); }); return p; };
  const logs = []; const A = await mk('A'), B = await mk('B');
  for (const p of [A, B]) await p.goto('http://localhost:8099/index.html#test');
  for (const p of [A, B]) await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  await A.waitForFunction(() => /ÇEVRİM İÇİ/.test(document.getElementById('onl').textContent), null, { timeout: 20000 }).catch(() => logs.push('A not online'));
  await A.evaluate(() => { localStorage.setItem('x', 1); }); 
  const idA = (await A.textContent('#pId')).replace(/\D/g, ''), idB = (await B.textContent('#pId')).replace(/\D/g, '');
  logs.push(`A=${idA} B=${idB} onlA=${await A.textContent('#onl')}`);
  // B, A'yı arar ve istek gönderir
  await B.click('#addFr'); await B.fill('#frIn', idA); await B.click('#frGo'); await B.waitForTimeout(300);
  logs.push('B search: ' + (await B.textContent('#frRes')).slice(0, 80));
  await B.click(`[data-rq="${idA}"]`); await B.waitForTimeout(800);
  // A gelen isteği görür ve kabul eder
  logs.push('A badge=' + await A.textContent('#frBadge'));
  await A.click('#addFr'); await A.waitForTimeout(400); await A.screenshot({ path: 'v11_A_req.png' });
  await A.click(`[data-ac="${idB}"]`); await A.waitForTimeout(1000);
  logs.push('B lists: ' + (await B.textContent('#frLists')).slice(0, 120));
  // B, A'yı takıma davet eder
  await B.click(`[data-iv="${idA}"]`); await B.waitForTimeout(1500);
  await A.click('#pbox .x').catch(() => {}); await A.waitForTimeout(300);
  logs.push('A invite visible=' + await A.evaluate(() => document.getElementById('invToast').classList.contains('on')));
  await A.click('#invYes'); await A.waitForTimeout(3000);
  logs.push('A slots: ' + await A.evaluate(() => [...document.querySelectorAll('.fslot .fn')].map(e => e.textContent).join('|')) + ' mode=' + await A.textContent('#modeName'));
  await B.click('#pbox .x').catch(() => {}); await B.waitForTimeout(300);
  logs.push('B slots: ' + await B.evaluate(() => [...document.querySelectorAll('.fslot .fn')].map(e => e.textContent).join('|')));
  await A.screenshot({ path: 'v11_A_squad.png' });
  // lider B başlatır, A otomatik girer
  await B.click('#startBtn');
  for (const p of [A, B]) await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 90000 }).catch(() => logs.push('game timeout'));
  await A.waitForTimeout(4000);
  logs.push('states: A hud=' + await A.evaluate(() => document.getElementById('hud').classList.contains('on')) + ' B hud=' + await B.evaluate(() => document.getElementById('hud').classList.contains('on')) + ' Aload=' + await A.textContent('#loadTxt') + ' Bload=' + await B.textContent('#loadTxt'));
  try { logs.push('posA=' + await A.evaluate(() => [__sc.player.pos.x.toFixed(1), __sc.player.pos.z.toFixed(1), __sc.bots.length].join(',')) + ' posB=' + await B.evaluate(() => [__sc.player.pos.x.toFixed(1), __sc.player.pos.z.toFixed(1), __sc.bots.length].join(',')));
  logs.push('A mate rows=' + await A.evaluate(() => document.getElementById('mates').textContent) + ' | B mate rows=' + await B.evaluate(() => document.getElementById('mates').textContent));
  } catch (e) { logs.push('E ' + e.message.split('\n')[0]); }
  await A.screenshot({ path: 'v11_A_game.png' }); await B.screenshot({ path: 'v11_B_game.png' });
  console.log(logs.join('\n')); await b.close();
})();
