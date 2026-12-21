const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  const logs = []; p.on('console', m => { if (m.type() !== 'log' && m.type()!=='debug') logs.push(m.type() + ': ' + m.text()); }); p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.goto('http://localhost:8765/test.html');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on') || /hata/i.test(document.getElementById('loadTxt').textContent), null, { timeout: 120000 }).catch(e => logs.push('timeout lobby'));
  await p.waitForTimeout(5000);
  await p.screenshot({ path: 'v8_lobi.png' });
  const mode = process.argv[2] || '';
  if (mode.includes('set')) {
    await p.click('#gearBtn'); await p.waitForTimeout(500); await p.screenshot({ path: 'v8_set_sens.png' });
    await p.click('[data-tab="grafik"]'); await p.waitForTimeout(500); await p.screenshot({ path: 'v8_set_gfx.png' });
    await p.evaluate(() => document.getElementById('pbox').scrollTop = 400); await p.waitForTimeout(300); await p.screenshot({ path: 'v8_set_gfx2.png' });
    await p.click('[data-tab="jiroskop"]'); await p.waitForTimeout(300); await p.screenshot({ path: 'v8_set_gyro.png' });
    await p.click('[data-tab="app"]'); await p.waitForTimeout(300); await p.screenshot({ path: 'v8_set_app.png' });
    await p.click('[data-tab="kontrol"]'); await p.waitForTimeout(300); await p.click('#openEd'); await p.waitForTimeout(600); await p.screenshot({ path: 'v8_ed.png' });
    // sürükle: ateş butonu
    const r = await p.evaluate(() => { const r = document.getElementById('bFire').getBoundingClientRect(); return [r.x + r.width/2, r.y + r.height/2]; });
    await p.mouse.move(r[0], r[1]); await p.mouse.down(); await p.mouse.move(r[0]-200, r[1]-60, { steps: 6 }); await p.mouse.up();
    await p.waitForTimeout(300); await p.screenshot({ path: 'v8_ed2.png' });
    await p.click('#edSave'); await p.click('#edExit'); await p.waitForTimeout(300);
    logs.push('hud saved: ' + await p.evaluate(() => JSON.stringify(JSON.parse(localStorage.getItem('sc_ayarlar')).hud.L[0]?.bFire)));
  }
  console.log(logs.slice(0, 40).join('\n'));
  await b.close();
})();
