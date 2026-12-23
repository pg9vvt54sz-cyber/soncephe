// laboratuvar: donmuş kopyada (d_silah) lobi açılır; verilen betik kendi sahnesinde kişileri kurup tek tek resim çizer, levha olarak kaydedilir
// node lab.cjs <betik.js> <cikti.jpg> [json parametre]
const { chromium } = require('playwright'), fs = require('fs'); const S0 = '/tmp/claude-0/s/063057783081/scratchpad/', G = S0 + 'v31/g/';
(async () => { const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] }), c = await b.newContext({ viewport: { width: 844, height: 390 }, hasTouch: true }), p = await c.newPage(); let hata = 0;
 p.on('pageerror', e => { hata++; console.log('HATA', e.message, (e.stack || '').split('\n')[1]); }); p.on('console', m => { if (/THREE|shader|ERROR|LAB/i.test(m.text()) && !/ERR_CONN|GL Driver/.test(m.text())) console.log(m.text().slice(0, 1500)); });
 await p.addInitScript(() => { delete Element.prototype.requestFullscreen; }); await p.goto(`http://localhost:8766/${process.env.D || 'd_silah'}/test.html?telefon#test`); await p.waitForFunction(() => window.__scL?.lobby?.rig, null, { timeout: 60000 });
 await p.evaluate(() => { const R = __scL.renderer; window.__r0 = R.render; R.render = () => {}; });
 await p.addScriptTag({ content: fs.readFileSync(__dirname + '/labkur.js', 'utf8') });
 const r = await p.evaluate(async ([src, a]) => { const f = new Function('L', 'P', 'return (async () => {' + src + '})()'); return await f(await window.labKur(), a); }, [fs.readFileSync(process.argv[2], 'utf8'), JSON.parse(process.argv[4] || '{}')]);
 if (r?.img) fs.writeFileSync(G + process.argv[3], Buffer.from(r.img.split(',')[1], 'base64')); if (r?.log) console.log(typeof r.log === 'string' ? r.log : JSON.stringify(r.log)); await b.close(); process.exit(hata ? 1 : 0); })().catch(e => { console.log(e.stack.slice(0, 900)); process.exit(1); });
