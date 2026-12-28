// ortak: tarayıcıyı açar, karakteri seçer, verilen haritaya girer, yere iner. kur({port,kar,harita,en,boy}) → {b,p,cdp,hata()}
const { chromium } = require('playwright');
exports.kur = async ({ port, kar = 'Ali', harita = 'egitim', en = 480, boy = 240, once, ek = "" }) => { kar = process.env.KAR132 || kar; /* (132) aynı test başka karakterle */
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  const p = await (await b.newContext({ viewport: { width: en, height: boy }, hasTouch: true, serviceWorkers: 'block' })).newPage(); let h = 0;
  p.on('pageerror', e => h++ < 6 && console.log('HATA', e.stack.slice(0, 500)));
  await p.addInitScript(k => { globalThis.SC_ACCT = { id: '1', ozelKar: k }; }, kar);
  if (once) await p.addInitScript(once);
  await p.goto(`http://127.0.0.1:${port}/site/test.html?telefon&silahli${ek}#test`);
  await p.waitForFunction(() => window.__scL?.state === 'lobby' && __scL.lobby?.rig, null, { timeout: 90000 });
  await p.evaluate(async ([k, m]) => { const L = __scL; L.prof.char = k; L.setLobbyChar(); for (let i = 0; i < 400 && L.lobby.rig.kar !== k; i++) await new Promise(q => setTimeout(q, 50)); document.getElementById('mapCard').click(); const sec = () => document.querySelector(`#hrS [data-hr="${m}"]`); if (!sec()) for (const t of [...document.querySelectorAll('#hrS [data-tb]')].map(x => x.dataset.tb)) { document.querySelector(`#hrS [data-tb="${t}"]`).click(); if (sec()) break; } if (!sec()) throw new Error('harita yok ' + m); sec().click(); document.querySelector('#hrS footer [data-is="geri"]').click(); document.getElementById('startBtn').click(); }, [kar, harita]);
  await p.waitForFunction(() => __scL.state === 'game' && __scL.player?.rig, null, { timeout: 120000 }); await p.waitForFunction(() => !document.getElementById('load').classList.contains('on'), null, { timeout: 30000 }); /* (121) yükleme perdesi kalkmadan düğmeye basılamaz */ await p.waitForTimeout(800);
  const ad = await p.evaluate(async () => { const { HARITALAR, SEHIR } = await import('./haritalar.js'); return __scL.HARITA?.sec || SEHIR.ad || Object.keys(HARITALAR).find(k => HARITALAR[k].WORLD === SEHIR.WORLD); }); console.log('harita', harita, ad);
  return { b, p, cdp: await p.context().newCDPSession(p), hata: () => h };
};
