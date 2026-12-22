// sokak ve surun gölgeli yüzü; argüman: çıktı öneki, "eski" -> önceki game.js
const { chromium } = require('playwright'), fs = require('fs'); const [, , on, eski] = process.argv;
(async () => { const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] }), c = await b.newContext({ viewport: { width: 896, height: 414 }, hasTouch: true, isMobile: true, serviceWorkers: 'block' }), p = await c.newPage(); p.on('pageerror', e => console.log('HATA', e.message));
  if (eski) await p.route('**/game.js*', r => r.fulfill({ contentType: 'text/javascript', body: fs.readFileSync('onceki.js', 'utf8') }));
  await p.goto('http://localhost:8765/test.html#test'); await p.waitForFunction(() => window.__scL?.lobby?.rig, null, { timeout: 60000 }); await p.evaluate(() => document.getElementById('startBtn').click()); await p.waitForFunction(() => __scL.state === 'game', null, { timeout: 60000 });
  await p.addStyleTag({ content: '#hud{display:none!important}' }); let i = 0;
  for (const [x, z, y] of [[4, 60, 0], [418, 530, .64], [120, 20, 1.6]]) { await p.evaluate(([x, z, y]) => { const P = __scL.player; P.pos.x = x; P.pos.z = z; P.yaw = y; P.hp = 100; P.pitch = 0.03; }, [x, z, y]); await p.waitForTimeout(3500); await p.screenshot({ path: `${on}${i++}.png` }); } await b.close(); })();
