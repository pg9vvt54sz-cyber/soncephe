const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error') logs.push('CON ' + m.text().slice(0, 200)); });
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 180000 });
  await p.waitForTimeout(1500);
  // ayarlar: hesap sekmesi
  await p.click('#gearBtn').catch(() => logs.push('setBtn yok'));
  await p.waitForTimeout(500);
  await p.click('[data-tab="hesap"]').catch(() => logs.push('hesap sekmesi yok')); await p.waitForTimeout(400);
  logs.push('hesap: ' + (await p.evaluate(() => document.querySelector('.setbody')?.innerText || '')).slice(0, 160).replace(/\n/g, ' | '));
  logs.push('sekmeler: ' + await p.evaluate(() => [...document.querySelectorAll('[data-tab]')].map(t => t.textContent).join(',')));
  await p.screenshot({ path: 'v15_hesap.png' });
  await p.keyboard.press('Escape'); await p.evaluate(() => document.querySelector('#pbox .x')?.click());
  await p.waitForTimeout(500);
  const t0 = Date.now(); await p.evaluate(() => document.getElementById("startBtn").click());
  await p.waitForFunction(() => window.__sc && document.getElementById('hud').classList.contains('on'), null, { timeout: 180000 });
  logs.push('maç yükleme sn: ' + ((Date.now() - t0) / 1000).toFixed(1));
  await p.waitForTimeout(1500);
  logs.push(await p.evaluate(() => `kutu=${__sc.boxes.length} bot=${__sc.bots.length} rehine=${__sc.hostages.length} saat=${__sc.clock.toFixed(2)} yagmur=${__sc.match.rain} rainT=${__sc.match.rainT}`));
  // rehineye git ve kurtar
  const r = await p.evaluate(() => { const h = __sc.hostages[0]; if (!h) return 'rehine yok'; const P = __sc.player; P.pos.set(h.pos.x + 1.2, 0, h.pos.z); P.state = 'ground'; for (const b of __sc.bots) if (b.guard) { b.alive = false; b.rig.root.visible = false; } return 'ok'; });
  logs.push('rehine: ' + r); await p.waitForTimeout(600);
  logs.push('buton: ' + await p.evaluate(() => { const e = document.getElementById('bAct'); return e.style.display + ' ' + e.textContent; }));
  await p.evaluate(() => { __sc.player.fpp = false; });
  await p.screenshot({ path: 'v15_rehine.png' });
  await p.tap('#bAct'); await p.waitForTimeout(800); logs.push('eylem: ' + await p.evaluate(() => JSON.stringify(__sc.act ? { k: __sc.act.kind, t: __sc.act.t } : null))); await p.waitForFunction(() => __sc.hostages[0].state !== 'tutsak' || !__sc.act, null, { timeout: 60000 }).catch(() => logs.push('bekleme zaman aşımı'));
  logs.push('sonra: ' + await p.evaluate(() => __sc.hostages[0].state + ' kurtarilan=' + (__sc.player.rescued || 0) + ' kills=' + document.getElementById('kills').textContent));
  // uçak
  await p.evaluate(() => { __sc.spawnFlyer(); __sc.flyers.forEach(f => f.m.position.addScaledVector(f.d, 700)); __sc.player.pitch = 0.6; });
  await p.waitForTimeout(800); await p.screenshot({ path: 'v15_ucak.png' });
  logs.push('ucak=' + await p.evaluate(() => __sc.flyers.length));
  // gece süresi: saat 18.5'tan 6'ya
  logs.push('gece hızı (sa/sn)=' + (11.5 / 420).toFixed(4) + ' gündüz=' + (12.5 / 780).toFixed(4));
  // hareket ve çarpışma: haritanın uzak köşesi
  await p.evaluate(() => { __sc.player.pos.set(400, 0, 400); __sc.player.pitch = -0.05; });
  await p.waitForTimeout(1200); await p.screenshot({ path: 'v15_kose.png' });
  logs.push('fps örnek: ' + await p.evaluate(() => new Promise(res => { let n = 0; const t = performance.now(); const f = () => { n++; if (performance.now() - t < 2000) requestAnimationFrame(f); else res((n / 2).toFixed(1)); }; requestAnimationFrame(f); })));
  console.log(logs.join('\n')); await b.close();
})();
