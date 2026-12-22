// VPS derlemesi duman testi: yerel three.js + net-vps.js ile sayfa açılıyor, maç başlıyor mu
const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await (await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 })).newPage(); const logs = [];
  p.on('pageerror', e => logs.push('ERR ' + e.message)); p.on('console', m => { if (m.type() === 'error' && !/GPU stall|UNSAFE_PORT|WebSocket|ERR_CONNECTION|Failed to load resource/.test(m.text())) logs.push('CON ' + m.text().slice(0, 200)); });
  p.on('requestfailed', r => { if (!/\/ws|favicon/.test(r.url())) logs.push('İSTEK ' + r.url().slice(-60)); });
  await p.goto('http://localhost:8766/index.html'); await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 240000 });
  const t0 = Date.now(); await p.evaluate(() => document.getElementById('startBtn').click()); await p.waitForFunction(() => document.getElementById('hud').classList.contains('on'), null, { timeout: 300000 });
  console.log('maç açıldı', Date.now() - t0, 'ms'); await p.waitForTimeout(6000); await p.screenshot({ path: 'vps_v18.png' });
  console.log(logs.join('\n') || 'hata yok'); await b.close();
})();
