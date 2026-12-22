// v26-E: kare harita, eşya listesi, ses seçimi, ayak izi, görme, taşınabilir butonlar (çevrimdışı)
const { chromium } = require('playwright');
const G = '/tmp/claude-0/s/063057783081/scratchpad/v26/g/';
const W = ms => new Promise(r => setTimeout(r, ms));
let ok = 0, kt = 0;
const K = (a, v, e = '') => { v ? ok++ : kt++; console.log(v ? 'GEÇTİ' : '**KALDI', a, e); };
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const c = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true, isMobile: true });
  const p = await c.newPage(); const H = [];
  p.on('pageerror', e => H.push(e.message));
  p.on('console', m => m.type() === 'error' && !/ERR_|favicon|404/.test(m.text()) && H.push(m.text()));
  await p.addInitScript(() => { Element.prototype.requestFullscreen = undefined; });
  await p.route('**/game.js*', async r => { const y = await r.fetch(), t = await y.text(); const ek = ['SporAraba', 'Hatchback', 'Toros', 'Motosiklet'].filter(n => !t.slice(t.indexOf('const GAME_SET'), t.indexOf('const GAME_SET') + 1500).includes("'" + n + "'")); await r.fulfill({ response: y, body: t.replace('const GAME_SET = [', 'const GAME_SET = [' + ek.map(n => `'${n}', `).join('')) }); }); // araç ajanı henüz bağlamadıysa
  await p.goto('http://localhost:8766/d_hud/test.html?telefon&silahli#test', { waitUntil: 'load' });
  await p.waitForFunction(() => window.__scL?.lobby?.rig, null, { timeout: 60000 });
  await p.evaluate(() => { document.getElementById('startBtn').click(); });
  await p.waitForFunction(() => document.getElementById('load').classList.contains('hata') || __scL.state === 'game' && __scL.player?.alive && document.getElementById('bMic').offsetWidth > 0, null, { timeout: 150000, polling: 500 }).catch(e => console.log('bekleme', e.message));
  if (await p.evaluate(() => document.getElementById('load').classList.contains('hata'))) { console.log('AÇILMADI', H.slice(0, 3)); process.exit(1); }
  await W(2000);
  await p.evaluate(() => { const R = __scL.renderer, r = R.render; let ac = 0; R.render = function () { if (ac) { ac--; return r.apply(this, arguments); } }; window.__ciz = n => { ac = n; }; });
  const cek = async f => { await p.evaluate(() => __ciz(20)); await W(1500); await p.screenshot({ path: G + f + '.png' }); };
  console.log('nesneler', await p.evaluate(() => Object.keys(__scL).join(' ')));
  // eşya listesi
  await p.evaluate(() => { const L = __scL, q = L.player.pos; L.settings.autoPick = false; for (const [k, dx, dz, n] of [['w_AKM', .8, .4], ['m_M416', -.6, .5, 30], ['helmet3', .2, -.9], ['armor', -.4, -.7], ['med', 1, -.3]]) L.spawnLoot(k, q.x + dx, q.z + dz, q.y, n || 1); });
  await W(900);
  const L1 = await p.evaluate(() => [...document.querySelectorAll('#pick .yrS')].map(e => e.innerText.replace(/\n/g, ' ') + '|' + (e.querySelector('img')?.naturalWidth || 0)));
  K('eşya listesi ad + görsel', L1.length === 5 && L1.every(x => +x.split('|')[1] > 0), L1.join('  '));
  await cek('hud_esya');
  const once = await p.evaluate(() => __scL.player.armor);
  const by = await p.$$eval('#pick .yrS', L => L.findIndex(e => /Zırh/.test(e.innerText)));
  if (by >= 0) { const kb = await (await p.$$('#pick .yrS'))[by].boundingBox(); await p.touchscreen.tap(kb.x + 60, kb.y + 15); await W(500); }
  K('dokununca alındı', await p.evaluate(o => __scL.player.armor > o || !!document.querySelector('.yrS.al'), once), await p.evaluate(() => __scL.player.armor + ' / satır ' + document.querySelectorAll('.yrS').length));
  // ses seçimi
  for (const id of ['bMic', 'bSpk']) {
    const r = await p.evaluate(i => { const q = document.getElementById(i).getBoundingClientRect(); return { x: q.x + q.width / 2, y: q.y + q.height / 2 }; }, id);
    await p.touchscreen.tap(r.x, r.y); await W(400);
    const s = await p.evaluate(() => { const e = document.getElementById('sesSec'), q = e.getBoundingClientRect(); return [e.classList.contains('on'), [...e.querySelectorAll('button')].map(b => b.innerText.trim() + (b.className ? '*' : '')).join(), Math.round(q.right), Math.round(q.top)]; });
    K(id + ' seçimi', s[0] && /^Tümü\*?,Takım\*?$/.test(s[1]) && s[2] <= r.x - 14, JSON.stringify([s, r])); await cek('hud_' + id);
    await p.touchscreen.tap(420, 200); await W(300);
    K(id + ' dışarı dokununca kapandı', await p.evaluate(() => !document.getElementById('sesSec').classList.contains('on')));
  }
  // ayak izi
  await p.evaluate(() => { const L = __scL, q = L.player.pos, V = q.clone(); V.x += 4; L.GOS.iz('adim', V, { pos: V }); const U = q.clone(); U.z += 14; L.GOS.iz('adim', U, { pos: U }); L.GOS.iz('adim', q.clone(), L.player); });
  await W(120);
  const iz = await p.evaluate(() => [...document.querySelectorAll('#adimH i')].filter(e => +e.style.opacity > .05).length);
  K('ayak izi: yalnız yakındaki başkası', iz === 1, iz); await cek('hud_iz');
  // harita
  await p.evaluate(() => { __scL.HARITA.ac(true); const q = __scL.player.pos.clone(); q.x += 6; __scL.GOS.iz('adim', q, { pos: q }); });
  await W(500);
  const h = await p.evaluate(() => { const q = document.getElementById('fm').getBoundingClientRect(), k = document.getElementById('fmKapat').getBoundingClientRect(); return [q.width, q.height, q.x, q.y, k.x, k.y]; });
  K('harita kare ve ortada', Math.abs(h[0] - h[1]) < 1 && Math.abs(h[2] + h[0] / 2 - 422) < 2 && h[1] < 390 && h[4] > h[2] + h[0], h.map(Math.round).join());
  await cek('hud_harita');
  await p.touchscreen.tap(h[2] + h[0] * .4, h[3] + h[1] * .5); await W(300);
  K('işaret kondu', await p.evaluate(() => !!__scL.NET.mk)); await cek('hud_harita2');
  await p.touchscreen.tap(h[4] + 20, h[5] + 20); await W(300);
  K('harita kapandı', await p.evaluate(() => !document.getElementById('fullmap').classList.contains('on')));
  // düzenleyici
  await p.evaluate(() => __scL.openEditor()); await W(400);
  const D = await p.evaluate(() => { const o = [...document.querySelectorAll('#hud button')].filter(b => !b.closest('#sesSec,#sesMenu,[data-ed]') && b.offsetWidth).map(b => b.id || b.className); return [document.body.classList.contains('editing'), o]; });
  K('taşınamayan görünür buton yok', D[0] && !D[1].length, JSON.stringify(D));
  const orta = () => p.evaluate(() => { const q = document.getElementById('pauseBtn').getBoundingClientRect(); return [q.x + q.width / 2, q.y + q.height / 2]; });
  const pr = await orta(); await p.mouse.move(pr[0], pr[1]); await p.mouse.down(); await p.mouse.move(500, 200, { steps: 6 }); await p.mouse.up(); await W(200);
  const p2 = await orta(); K('ayarlar butonu taşındı', Math.hypot(p2[0] - 500, p2[1] - 200) < 6, p2.map(Math.round).join()); await cek('hud_duzen');
  await p.evaluate(() => document.getElementById('edSave').click()); await W(300);
  // görme (Ali)
  await p.evaluate(() => { const L = __scL, q = L.player.pos; L.prof.name = 'Ali'; const f = [Math.sin(L.player.yaw), Math.cos(L.player.yaw)]; let n = 0; for (const u of L.units.bots) { if (n > 2) break; const d = [12, 35, 80][n]; u.pos.set(q.x - f[0] * d + n * 3, q.y, q.z - f[1] * d); u.hp = [90, 40, 80][n]; u.dur = 1; n++; } });
  console.log('görme', await p.evaluate(() => JSON.stringify(__scL.GORME && Object.keys(__scL.GORME))));
  await p.evaluate(() => { const g = __scL.GORME; (g.degis || g.ac)?.call(g, true); }); await W(1200); await cek('hud_gorme');
  console.log('SONUÇ', ok, kt, 'hata', H.slice(0, 6)); await b.close(); process.exit();
})();
