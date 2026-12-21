const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); const logs = []; p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on') && window.__scL, null, { timeout: 180000 });
  logs.push(await p.evaluate(() => { const { NET, FR, slotsUi } = __scL; FR.list['111222333'] = { n: 'Mehmet' }; FR.list['444555666'] = { n: 'Zeynep' };
    NET.pres.set('111222333', { gid: '111222333', n: 'Mehmet', lv: 4, fr: [], online: true }); slotsUi(); return [...document.querySelectorAll('.fslot')].map(e => (e.classList.contains('onf') ? 'ÇEVRİMİÇİ:' : '') + e.textContent.replace(/\s+/g, ' ').trim()).join(' | '); }));
  await p.screenshot({ path: 'v25_kareler.png', clip: { x: 0, y: 240, width: 420, height: 150 } });
  console.log(logs.join('\n')); await b.close();
})();
