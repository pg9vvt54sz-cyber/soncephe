const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader','--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 960, height: 540 } });
  const logs = []; p.on('console', m => logs.push(m.type() + ': ' + m.text())); p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.goto('http://localhost:8765/test.html' + (process.argv[3]==='test'?'#test':''));
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on') || /hata/i.test(document.getElementById('loadTxt').textContent), null, { timeout: 120000 }).catch(e => logs.push('timeout lobby'));
  await p.waitForTimeout(4000);
  await p.screenshot({ path: process.argv[2] + '_lobi.png' });
  if (process.argv[3] !== 'lobby') {
    await p.click('#startBtn');
    await p.waitForFunction(() => document.getElementById('hud').classList.contains('on') || /hata/i.test(document.getElementById('loadTxt').textContent), null, { timeout: 180000 }).catch(e => logs.push('timeout game'));
    await p.waitForTimeout(3000); await p.screenshot({ path: process.argv[2] + '_hava.png' });
    await p.evaluate(() => { window.__skip = true; });
    await p.keyboard.down('Space'); await p.waitForTimeout(200); await p.keyboard.up('Space');
    await p.waitForTimeout(process.argv[3]==='test'?4000:16000); await p.screenshot({ path: process.argv[2] + '_yer.png' });
    await p.keyboard.down('KeyW'); await p.waitForTimeout(4000); await p.keyboard.up('KeyW'); await p.waitForTimeout(500); await p.screenshot({ path: process.argv[2] + '_yuru.png' });
  }
  console.log(logs.slice(0, 30).join('\n'));
  await b.close();
})();
