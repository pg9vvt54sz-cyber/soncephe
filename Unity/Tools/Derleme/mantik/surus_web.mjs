// Sürüş karşılaştırmasının web tarafı: node surus_web.mjs çıktı.json [kare]. Ardından: python3 ../mantik_calistir.py SurusTesti.cs çıktı.json <Assets/SonCephe/Art/Web/Veri>
import fs from 'fs'; import path from 'path'; import { fileURLToPath } from 'url'; const BU = path.dirname(fileURLToPath(import.meta.url)), T = await import('../../Aktarim/tarayici.mjs');
const [cik, n = 900] = process.argv.slice(2); const eski = fs.readFileSync(T.WEB + '/game.js', 'utf8'), ARA = 'const ARAC = aracKur({'; if (!eski.includes(ARA)) throw Error('game.js değişmiş: ' + ARA);
// oyun açılmadan önce game.js'in araç bağlamı dışarı bırakılır; başka satır değişmez
const { chromium } = (await import('node:module')).createRequire(T.BU + '/x.js')('playwright'); const ac = chromium.launch.bind(chromium); chromium.launch = async o => { const b = await ac(o), y = b.newPage.bind(b); b.newPage = async q => { const p = await y(q), r = p.route.bind(p); p.route = async (u, f) => { await r(u, f); if (String(u).includes('kapi.js')) { await r('**/game.js', k => k.fulfill({ contentType: 'text/javascript', body: eski.replace(ARA, 'const ARAC = aracKur(window.__aracC = {') })); await r('**/__mantik/surus.js', k => k.fulfill({ contentType: 'text/javascript', body: fs.readFileSync(BU + '/surus_web.js', 'utf8') })); } }; return p; }; return b; };
const { p, kapat } = await T.oyunAc({}); await p.evaluate(async () => { window.SW = await import('/__mantik/surus.js'); });
const KARA = ['Toros', 'SporAraba', 'Uaz', 'TaksiLuks', 'Motosiklet', 'ZirhliArac', 'ZirhliArac>TankCol', 'Toros>SporAraba', 'Motosiklet>MotoKros', 'AskeriKamyon', 'SiperTanki', 'SiperTankiMG'], HAVA = ['Helikopter', 'KucukUcak', 'SavasUcagi']; await p.evaluate(L => SW.yukle(L), [...KARA.filter(a => !a.includes('>')), ...HAVA, 'PembeCabrio', 'TankCol', 'MotoKros']);
const O = { kos: [], uzak: [], nisan: [], koltuk: [] }, C = (f, ...a) => p.evaluate(([f, a]) => JSON.stringify(SW[f](...a)), [f, a]).then(JSON.parse); let t = 1;
for (const a of KARA) for (let i = 0; i < 3; i++) O.kos.push(await C('kos', a, t++, +n, {}));
O.kos.push(await C('kos', 'Toros', 90, +n, { las: [1] }), await C('kos', 'Uaz', 91, 400, { las: [0, 3] }), await C('kos', 'Motosiklet', 92, +n, { las: [0] }), await C('kos', 'Toros', 93, +n, { yakit: 1.5 }));
for (const a of HAVA) for (let i = 0; i < 4; i++) O.kos.push(await C('kos', a, t++, +n * 2, { havada: i > 1 }));
for (const a of ['Toros', 'Motosiklet', 'AskeriKamyon', 'SiperTanki']) O.uzak.push(await C('uzak', a, t++, 600));
for (const a of ['ZirhliArac', 'TankCol', 'SiperTanki', 'SiperTankiMG', 'Helikopter', 'KucukUcak', 'SavasUcagi']) O.nisan.push(await C('nisan', a, t++, 700));
for (const a of [...KARA.filter(a => !a.includes('>')), ...HAVA, 'PembeCabrio', 'TankCol']) O.koltuk.push(await C('koltuk', a, t++));
await kapat(); fs.writeFileSync(cik, JSON.stringify(O)); console.log(cik, (fs.statSync(cik).size / 1e6).toFixed(1) + ' MB', O.kos.map(k => k.ad + ':' + k.son).join(' '));
