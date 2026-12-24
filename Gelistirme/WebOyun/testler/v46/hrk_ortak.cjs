// HAREKET v31 denemeleri için ortak
const O = require('/tmp/claude-0/s/063057783081/scratchpad/v26/t/arac_ortak.cjs'), fs = require('fs'); process.env.HP ||= 8765; Object.assign(exports, O); const S = O.S; exports.G = S + 'v31/g/';
exports.mac = async (harita = 'sehir', o = {}) => { const p = await O.ac(o.yol || 'test.html?telefon&silahli#test', o.c || {}); await p.evaluate(h => { const s = JSON.parse(localStorage.getItem('sc_ayarlar') || '{}'); }, harita).catch(() => {}); return p; };
exports.bosalt = p => p.evaluate(() => { const S = __scL; for (const b of S.units.bots) { b.alive = false; b.rig.root.visible = false; } S.units.bots.length = 0; S.player.state = 'ground'; });
exports.haritaya = (p, h) => p.evaluate(async h => { const S = __scL; if (h !== 'sehir' || window.__hr) { window.__hr = 1; if (h === 'vadi') await S.loadSet(['Traktor'], 'oyun', () => {}); __dok.haritaSec(h); __dok.dunyaKur(); } return [S.boxes.length, __dok.X, __dok.Z]; }, h);
exports.resim = async (p, f, ms = 900) => { await p.evaluate(() => __c(1e9)); await O.W(ms); await p.screenshot({ path: exports.G + f, type: 'jpeg', quality: 85 }); await p.evaluate(() => __c(0)); };

// ESKI=1: sürüm öncesi arac.js ile açar (yedekten)
exports.eskiAc = async (...a) => { if (!process.env.ESKI) return O.ac(...a); const C0 = require('playwright').chromium, l = C0.launch.bind(C0); C0.launch = async o => { const b = await l(o), nc = b.newContext.bind(b); b.newContext = async a => { const c = await nc(a); await c.route('**/arac.js*', r => r.fulfill({ contentType: 'text/javascript', body: fs.readFileSync(S + 'v31/yedek_HAREKET/arac.js', 'utf8') })); return c; }; return b; }; return O.ac(...a); };
