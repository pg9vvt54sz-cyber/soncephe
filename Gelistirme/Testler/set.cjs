const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 960, height: 540 }, hasTouch: true, isMobile: true });
  p.on('pageerror', e => console.log('ERR', e.message));
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 120000 });
  await p.waitForTimeout(1500); await p.screenshot({ path: '/tmp/claude-0/s/063057783081/scratchpad/web/s_lobi.png' });
  await p.click('#gearBtn'); await p.waitForTimeout(500); await p.screenshot({ path: '/tmp/claude-0/s/063057783081/scratchpad/web/s_set1.png' });
  await p.click('[data-tab="jiroskop"]'); await p.click('[data-s="gyroMode"][data-v="her"]'); await p.waitForTimeout(400); await p.screenshot({ path: '/tmp/claude-0/s/063057783081/scratchpad/web/s_set2.png' });
  await p.click('[data-tab="grafik"]'); await p.waitForTimeout(300); await p.screenshot({ path: '/tmp/claude-0/s/063057783081/scratchpad/web/s_set3.png' });
  await p.click('[data-tab="oynanis"]'); await p.click('[data-b="hideHelmet"]'); await p.waitForTimeout(300); await p.screenshot({ path: '/tmp/claude-0/s/063057783081/scratchpad/web/s_set4.png' });
  await p.click('.x'); await p.click('#startBtn');
  await p.waitForFunction(() => document.getElementById('hud').classList.contains('on'), null, { timeout: 180000 });
  await p.waitForTimeout(4000); await p.screenshot({ path: '/tmp/claude-0/s/063057783081/scratchpad/web/s_game.png' });
  await b.close();
})();
