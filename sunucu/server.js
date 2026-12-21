// SON CEPHE – çok oyunculu oyun sunucusu
// - Oyunun web dosyalarını sunar (../web)
// - /ws: WebSocket. Arkadaş listesi, oyuncu kayıtları, takım odaları ve maç içi konum paylaşımı.
// Oyundaki ağ kodu Claude artifact API'sine (claude.use) göre yazıldı; web/net-vps.js aynı arayüzü bu sunucuya bağlar.
'use strict';
const http = require('http'), fs = require('fs'), path = require('path'), crypto = require('crypto'), zlib = require('zlib');
const { WebSocketServer } = require('ws');

const PORT = +process.env.PORT || 8080;
const HOST = process.env.HOST || '0.0.0.0';
const WEB = path.resolve(process.env.WEB_DIR || path.join(__dirname, '..', 'web'));
const DATA = path.resolve(process.env.DATA_DIR || path.join(__dirname, 'veri'));
fs.mkdirSync(DATA, { recursive: true });

// ---------------------------------------------------------------- statik dosyalar
const MIME = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript; charset=utf-8', '.mjs': 'text/javascript; charset=utf-8', '.json': 'application/json', '.css': 'text/css',
  '.png': 'image/png', '.jpg': 'image/jpeg', '.jpeg': 'image/jpeg', '.svg': 'image/svg+xml', '.mp3': 'audio/mpeg', '.glb': 'model/gltf-binary', '.webmanifest': 'application/manifest+json', '.ico': 'image/x-icon' };
const ZIP = new Set(['.html', '.js', '.mjs', '.json', '.css', '.svg']);
const gzCache = new Map(); // dosya -> { mtime, buf }
function serveStatic(req, res) {
  let u; try { u = decodeURIComponent(new URL(req.url, 'http://x').pathname); } catch { res.writeHead(400); return res.end(); }
  if (u === '/') u = '/index.html';
  const f = path.join(WEB, path.normalize(u));
  if (!f.startsWith(WEB + path.sep)) { res.writeHead(403); return res.end(); }
  fs.stat(f, (err, st) => {
    if (err || !st.isFile()) { res.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8' }); return res.end('Bulunamadı'); }
    const ext = path.extname(f).toLowerCase(), type = MIME[ext] || 'application/octet-stream';
    const longCache = /^\/(mj|m|s|img|lib)\//.test(u);
    const headers = { 'Content-Type': type, 'Cache-Control': longCache ? 'public, max-age=604800' : 'no-cache', 'X-Content-Type-Options': 'nosniff' };
    if (u === '/sw.js') headers['Service-Worker-Allowed'] = '/';
    const etag = `"${st.size.toString(16)}-${Math.floor(st.mtimeMs).toString(16)}"`; headers.ETag = etag;
    if (req.headers['if-none-match'] === etag) { res.writeHead(304, headers); return res.end(); }
    if (ZIP.has(ext) && /\bgzip\b/.test(req.headers['accept-encoding'] || '')) {
      const c = gzCache.get(f);
      const send = buf => { res.writeHead(200, { ...headers, 'Content-Encoding': 'gzip', 'Content-Length': buf.length, Vary: 'Accept-Encoding' }); res.end(req.method === 'HEAD' ? undefined : buf); };
      if (c && c.mtime === st.mtimeMs) return send(c.buf);
      return fs.readFile(f, (e, raw) => { if (e) { res.writeHead(500); return res.end(); } zlib.gzip(raw, { level: 6 }, (e2, buf) => { if (e2) { res.writeHead(500); return res.end(); } gzCache.set(f, { mtime: st.mtimeMs, buf }); send(buf); }); });
    }
    res.writeHead(200, { ...headers, 'Content-Length': st.size });
    if (req.method === 'HEAD') return res.end();
    fs.createReadStream(f).pipe(res);
  });
}

// ---------------------------------------------------------------- kalıcı oyuncu kayıtları (oyuncular/<id>)
const PLAYERS_FILE = path.join(DATA, 'oyuncular.json');
let players = {};
try { players = JSON.parse(fs.readFileSync(PLAYERS_FILE, 'utf8')) || {}; } catch { players = {}; }
let saveT = null;
function savePlayers() { clearTimeout(saveT); saveT = setTimeout(() => { const tmp = PLAYERS_FILE + '.tmp'; fs.writeFile(tmp, JSON.stringify(players), e => { if (!e) fs.rename(tmp, PLAYERS_FILE, () => {}); }); }, 1500); }
const subs = new Set(); // { conn, id }
let snapT = null;
function snapshotDocs() { return Object.entries(players).slice(-500).map(([id, data]) => ({ id, data })); }
function notifySubs() { clearTimeout(snapT); snapT = setTimeout(() => { const docs = snapshotDocs(); for (const s of subs) send(s.conn, { t: 'snap', id: s.id, docs }); }, 250); }

// ---------------------------------------------------------------- odalar ('' = lobi, diğerleri takım odaları)
const rooms = new Map(); // ad -> Set(conn)
const bcT = new Map();
const ROOM_RE = /^[a-z0-9][a-z0-9_.-]{0,47}$/;
function roomJoin(c, name) { let r = rooms.get(name); if (!r) rooms.set(name, r = new Set()); r.add(c); c.rooms.add(name); scheduleBroadcast(name); }
function roomLeave(c, name) { const r = rooms.get(name); c.rooms.delete(name); c.pres.delete(name); if (!r) return; r.delete(c); if (!r.size) { rooms.delete(name); return; } scheduleBroadcast(name); }
function scheduleBroadcast(name) { if (bcT.has(name)) return; bcT.set(name, setTimeout(() => { bcT.delete(name); broadcast(name); }, 40)); }
function broadcast(name) { const r = rooms.get(name); if (!r) return; const peers = []; for (const c of r) { if (peers.length >= 256) break; peers.push({ peer: c.peer, by: c.id, presence: c.pres.get(name) || {} }); }
  const msg = JSON.stringify({ t: 'peers', room: name, peers }); for (const c of r) if (c.ws.readyState === 1) c.ws.send(msg); }
function send(c, o) { if (c.ws.readyState === 1) c.ws.send(JSON.stringify(o)); }

// ---------------------------------------------------------------- HTTP + WebSocket
const server = http.createServer((req, res) => {
  if (req.url === '/saglik') { res.writeHead(200, { 'Content-Type': 'application/json' }); return res.end(JSON.stringify({ ok: true, cevrimici: rooms.get('')?.size || 0, oyuncu_kaydi: Object.keys(players).length })); }
  if (req.method !== 'GET' && req.method !== 'HEAD') { res.writeHead(405); return res.end(); }
  serveStatic(req, res);
});
const wss = new WebSocketServer({ server, path: '/ws', maxPayload: 32 * 1024 });
wss.on('connection', ws => {
  const c = { ws, id: null, peer: crypto.randomBytes(8).toString('hex'), rooms: new Set(), pres: new Map(), alive: true, tokens: 80, last: Date.now() };
  ws.on('pong', () => { c.alive = true; });
  ws.on('message', raw => {
    // basit hız sınırı: saniyede ~40 mesaj, 80'lik patlama
    const now = Date.now(); c.tokens = Math.min(80, c.tokens + (now - c.last) * 0.04); c.last = now; if (c.tokens < 1) return; c.tokens--;
    let m; try { m = JSON.parse(raw); } catch { return; } if (!m || typeof m !== 'object') return;
    if (m.t === 'hello') { if (c.id || typeof m.tok !== 'string' || !/^[0-9a-f]{32,128}$/.test(m.tok)) return; c.id = crypto.createHash('sha256').update('soncephe:' + m.tok).digest('hex').slice(0, 24); send(c, { t: 'welcome', id: c.id, peer: c.peer }); roomJoin(c, ''); return; }
    if (!c.id) return;
    const ack = (ok, code, msg) => m.id && send(c, { t: 'ack', id: m.id, ok, code, msg });
    switch (m.t) {
      case 'pres': { const name = typeof m.room === 'string' ? m.room : ''; if (!c.rooms.has(name) || !m.data || typeof m.data !== 'object') return; if (JSON.stringify(m.data).length > 4096) return; c.pres.set(name, m.data); scheduleBroadcast(name); return; }
      case 'join': { if (typeof m.room !== 'string' || !ROOM_RE.test(m.room) || c.rooms.size >= 17) return; roomJoin(c, m.room); return; }
      case 'leave': { if (typeof m.room === 'string' && m.room) roomLeave(c, m.room); return; }
      case 'set': { const want = 'oyuncular/' + c.id; if (m.path !== want || !m.data || typeof m.data !== 'object' || Array.isArray(m.data)) return ack(false, 'invalid_argument', 'yalnızca kendi kaydın'); const txt = JSON.stringify(m.data); if (txt.length > 16384) return ack(false, 'invalid_argument', 'çok büyük');
        if (!players[c.id] && Object.keys(players).length >= 20000) return ack(false, 'quota_exceeded', 'kayıt sınırı'); players[c.id] = m.merge ? { ...(players[c.id] || {}), ...m.data } : m.data; savePlayers(); notifySubs(); return ack(true); }
      case 'del': { if (m.path !== 'oyuncular/' + c.id) return ack(false, 'invalid_argument'); delete players[c.id]; savePlayers(); notifySubs(); return ack(true); }
      case 'sub': { if (m.coll !== 'oyuncular' || !Number.isFinite(m.id)) return; if ([...subs].filter(s => s.conn === c).length >= 8) return; subs.add({ conn: c, id: m.id }); send(c, { t: 'snap', id: m.id, docs: snapshotDocs() }); return; }
      case 'unsub': { for (const s of subs) if (s.conn === c && s.id === m.id) subs.delete(s); return; }
    }
  });
  ws.on('close', () => { for (const name of [...c.rooms]) roomLeave(c, name); for (const s of subs) if (s.conn === c) subs.delete(s); });
});
const hb = setInterval(() => { wss.clients.forEach(ws => { if (ws._dead) return ws.terminate(); ws._dead = true; ws.ping(); }); }, 30000);
wss.on('connection', ws => ws.on('pong', () => { ws._dead = false; }));
server.listen(PORT, HOST, () => console.log(`SON CEPHE sunucusu: http://${HOST}:${PORT}  (web: ${WEB})`));
process.on('SIGTERM', () => { clearInterval(hb); clearTimeout(saveT); try { fs.writeFileSync(PLAYERS_FILE, JSON.stringify(players)); } catch {} process.exit(0); });
