const { chromium } = require('playwright');
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const p = await b.newPage({ viewport: { width: 700, height: 400 } });
  p.on('pageerror', e => console.log('ERR', e.message));
  await p.goto('http://localhost:8765/test.html#kask');
  await p.waitForFunction(() => window.__sc, null, { timeout: 120000 });
  const offs = JSON.parse(process.argv[2]);
  let i = 0;
  for (const o of offs) {
    await p.evaluate(o => { const s = window.__sc; s.HELMET_OFF.set(o[0], o[1], o[2]); s.HELMET.yaw = o[4]; s.HELMET.scale = o[5]; s.setLobbyChar(); s.camera.position.set(o[3] || 0.6, 1.75, 1.2); s.camera.lookAt(0, 1.72, 0); s.camera.fov = 30; s.camera.updateProjectionMatrix(); }, o);
    await p.waitForTimeout(1500); await p.screenshot({ path: `/tmp/claude-0/s/063057783081/scratchpad/web/k${i++}.png` });
  }
  await b.close();
})();
