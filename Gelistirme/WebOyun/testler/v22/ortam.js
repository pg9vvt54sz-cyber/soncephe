// Test ortamı: livekit-server + küçük HTTP sunucusu (dosyalar + jeton). Anahtar her çalıştırmada rastgele.
'use strict';
const http = require('http'), fs = require('fs'), path = require('path'), crypto = require('crypto'), { spawn } = require('child_process');
const KOK = path.join(__dirname, '..'), IKILI = process.env.LIVEKIT_IKILI || path.join(KOK, '..', 'lk_is', 'srv', 'livekit-server');
const ANA = process.env.LK_ANA || '127.0.0.1', ONEK = (process.env.LK_ONEK || '').split(' ').filter(Boolean); // başka ağ ad alanında çalıştırmak için
const anahtar = 'test' + crypto.randomBytes(4).toString('hex'), gizli = crypto.randomBytes(24).toString('hex');
const so = require('../sesoda.js').kur({ anahtar, gizli, url: `ws://${ANA}:7880`, ic: `http://${ANA}:7880` });
let sunucu = null; const gunluk = path.join(process.env.GUNLUK || require('os').tmpdir(), 'livekit-test.log');
async function baslat(cfg = process.env.LK_YAML || path.join(__dirname, 'livekit-test.yaml')) { const f = fs.openSync(gunluk, 'a'); const k = [...ONEK, IKILI, '--config', cfg]; sunucu = spawn(k[0], k.slice(1), { env: { PATH: process.env.PATH, LIVEKIT_KEYS: `${anahtar}: ${gizli}` }, stdio: ['ignore', f, f] }); for (let i = 0; i < 60; i++) { if ((await so.saglik()).ok) return sunucu.pid; if (sunucu.exitCode !== null) break; await new Promise(r => setTimeout(r, 200)); } throw new Error('livekit başlamadı: ' + gunluk); }
const durdur = () => new Promise(r => { if (!sunucu || sunucu.exitCode !== null) return r(); sunucu.once('exit', r); sunucu.kill('SIGTERM'); setTimeout(() => sunucu.kill('SIGKILL'), 6000).unref(); });
const MIME = { '.js': 'text/javascript', '.mjs': 'text/javascript', '.html': 'text/html; charset=utf-8' };
const web = http.createServer((q, y) => { const u = new URL(q.url, 'http://x');
  if (u.pathname === '/jeton') { const t = so.token(u.searchParams.get('k'), 'Oyuncu', u.searchParams.get('o'), { saniye: +u.searchParams.get('s') || 600 }); y.setHeader('Content-Type', 'application/json'); return y.end(JSON.stringify(t ? { url: so.url, token: t, oda: u.searchParams.get('o') } : null)); }
  const f = path.join(KOK, path.normalize(u.pathname)); if (!f.startsWith(KOK + path.sep) || !fs.existsSync(f)) { y.writeHead(404); return y.end(); } y.setHeader('Content-Type', MIME[path.extname(f)] || 'application/octet-stream'); fs.createReadStream(f).pipe(y); });
module.exports = { so, baslat, durdur, web, gunluk, anahtar, gizli, pid: () => sunucu?.pid };
if (require.main === module) (async () => { console.log('pid', await baslat()); web.listen(7890, '127.0.0.1'); console.log('http://127.0.0.1:7890/test/sayfa.html', anahtar, gizli); })();
