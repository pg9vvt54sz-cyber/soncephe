const { chromium } = require('playwright');
(async () => { const b = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }); const c = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true }); const p = await c.newPage();
p.on('pageerror', e => console.log('HATA', (e.stack || e.message).slice(0, 400))); p.on('console', m => m.type() === 'error' && console.log('KONSOL', m.text().slice(0, 300)));
await p.addInitScript(() => { Element.prototype.requestFullscreen = undefined; });
await p.goto('http://localhost:8766/d_hud/test.html?telefon&silahli#test', { waitUntil: 'load' }); await p.waitForFunction(() => window.__scL?.lobby?.rig, null, { timeout: 60000 }); await p.evaluate(() => document.getElementById('startBtn').click());
for (let i = 0; i < 9; i++) { await new Promise(r => setTimeout(r, 3000)); console.log(i, await p.evaluate(() => JSON.stringify([__scL.state, __scL.player?.state, document.body.className, getComputedStyle(document.getElementById('hud')).display, document.getElementById('loadTxt').textContent.slice(0, 80)]))); }
await p.screenshot({ path: '/tmp/claude-0/s/063057783081/scratchpad/v26/g/bak.png' }); await b.close(); process.exit(); })();
