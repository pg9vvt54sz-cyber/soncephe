const { chromium } = require('playwright');
function gidOf(uid) { let h = 2166136261 >>> 0; for (let i = 0; i < uid.length; i++) { h ^= uid.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } return String(100000000 + h % 900000000); }
const ME = 'u-me-123', ALI = 'u-ali-456', meG = gidOf(ME), aliG = gidOf(ALI);
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=angle','--use-angle=swiftshader','--enable-unsafe-swiftshader'] });
  const ctx = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true, deviceScaleFactor: 1 });
  const p = await ctx.newPage();
  const logs = []; p.on('console', m => { if (m.type() !== 'log' && m.type()!=='debug') logs.push(m.type() + ': ' + m.text()); }); p.on('pageerror', e => logs.push('ERR ' + e.message));
  await p.addInitScript(([ME, ALI, meG, aliG]) => {
    const mk = (uid, pres) => ({ peer: 'p_' + uid, by: uid, isMe: uid === ME, sameTab: uid === ME, kind: 'viewer', guest: false, presence: pres, updatedAt: Date.now() });
    window.__ali = { sc: { gid: aliG, n: 'Ali<b>x', lv: 7, fr: [meG], rd: [], inv: [], sq: null, st: 'lobi' } };
    window.__aliSq = { u: { gid: aliG, n: 'Ali<b>x', lv: 7, ch: 'Askim', w: 'AKM' } };
    window.__push = () => window.__onPeers && window.__onPeers({ peers: [mk(ME, window.__myPres || {}), mk(ALI, window.__ali)] });
    window.__pushSq = () => window.__sqOn && window.__sqOn({ peers: [mk(ME, window.__sqPres || {}), mk(ALI, window.__aliSq)] });
    const room = { presence: async (pt) => { window.__myPres = Object.assign({}, window.__myPres, pt); }, onPeers(fn) { window.__onPeers = fn; setTimeout(window.__push, 50); return () => {}; },
      onConnection(fn) { setTimeout(() => fn(true), 10); return () => {}; },
      join: async (name) => { window.__joined = name; return { name, presence: async (pt) => { window.__sqPres = Object.assign({}, window.__sqPres, pt); }, onPeers(fn) { window.__sqOn = fn; setTimeout(window.__pushSq, 50); return () => {}; }, leave: async () => {} }; } };
    window.claude = { use: async (n) => n === 'user' ? { id: async () => ME } : n === 'room' ? room : null };
  }, [ME, ALI, meG, aliG]);
  await p.goto('http://localhost:8765/test.html#test');
  await p.waitForFunction(() => document.getElementById('lobby').classList.contains('on'), null, { timeout: 120000 }).catch(e => logs.push('timeout lobby'));
  await p.waitForTimeout(4000);
  logs.push('pId=' + await p.textContent('#pId') + ' expected ' + meG + ' badge=' + await p.textContent('#frBadge') + ' onl=' + await p.textContent('#onl'));
  await p.screenshot({ path: 'v9_lobi.png' });
  await p.click('#addFr'); await p.waitForTimeout(400); await p.screenshot({ path: 'v9_fr1.png' });
  await p.fill('#frIn', aliG); await p.click('#frGo'); await p.waitForTimeout(300); await p.screenshot({ path: 'v9_fr2.png' });
  await p.click('[data-ac="' + aliG + '"]'); await p.waitForTimeout(300); await p.screenshot({ path: 'v9_fr3.png' });
  logs.push('myPres fr=' + await p.evaluate(() => JSON.stringify(window.__myPres.sc.fr)));
  await p.click('#pbox .x'); 
  await p.evaluate(([meG]) => { window.__ali.sc = Object.assign({}, window.__ali.sc, { inv: [meG], sq: 'abcd2345' }); window.__push(); }, [meG]); await p.waitForTimeout(400);
  await p.screenshot({ path: 'v9_inv.png' });
  await p.click('#invYes'); await p.waitForTimeout(3500); logs.push('joined=' + await p.evaluate(() => window.__joined));
  await p.screenshot({ path: 'v9_squad.png' });
  await p.click('#startBtn'); await p.waitForTimeout(300); logs.push('toast=' + await p.textContent('#toast'));
  await p.evaluate(() => { window.__aliSq = Object.assign({}, window.__aliSq, { go: { t: Date.now() + 5, x: 20, z: 30, y: 1.0 } }); window.__pushSq(); });
  await p.waitForFunction(() => document.getElementById('hud').classList.contains('on'), null, { timeout: 120000 }).catch(e => logs.push('timeout game'));
  await p.waitForTimeout(1500);
  const pl = await p.evaluate(() => { const P = window.__sc.player; return [P.pos.x, P.pos.z, P.yaw]; }); logs.push('spawn=' + pl.map(v => v.toFixed(1)).join(','));
  await p.evaluate(() => { const P = window.__sc.player; window.__aliSq = Object.assign({}, window.__aliSq, { g: { x: P.pos.x + 2, y: P.pos.y, z: P.pos.z + 3, r: P.yaw, p: 0, h: 64, s: 0, a: 0, k: 0, gn: 1, al: 1 } }); window.__pushSq(); });
  await p.waitForTimeout(1500);
  await p.evaluate(() => { window.__aliSq.g = Object.assign({}, window.__aliSq.g, { s: 3 }); window.__pushSq(); }); await p.waitForTimeout(200);
  await p.screenshot({ path: 'v9_game.png' });
  logs.push('sqPres g=' + await p.evaluate(() => !!(window.__sqPres && window.__sqPres.g)) + ' mates rows=' + await p.evaluate(() => document.getElementById('mates').children.length));
  console.log(logs.slice(0, 40).join('\n'));
  await b.close();
})();
