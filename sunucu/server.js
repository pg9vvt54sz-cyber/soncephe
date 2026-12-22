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
  '.png': 'image/png', '.jpg': 'image/jpeg', '.jpeg': 'image/jpeg', '.svg': 'image/svg+xml', '.webp': 'image/webp', '.mp3': 'audio/mpeg', '.glb': 'model/gltf-binary', '.webmanifest': 'application/manifest+json', '.ico': 'image/x-icon' };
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
// ---------------------------------------------------------------- hesaplar (kullanıcı adı + şifre). Uygulama silinse de ilerleme sunucuda kalır.
const ACC_FILE = path.join(DATA, 'hesaplar.json');
let accounts = {}; // ad(küçük harf) -> { ad, salt, hash, tok, prof, t }
try { accounts = JSON.parse(fs.readFileSync(ACC_FILE, 'utf8')) || {}; } catch { accounts = {}; }
const tokIdx = new Map(), gidIdx = new Map(); // oyuncu ID'si (istemcideki hesapla aynı) -> hesap: ID ile de giriş yapılabilir
function gidOf(tok) { const uid = crypto.createHash('sha256').update('soncephe:' + tok).digest('hex').slice(0, 24); let h = 2166136261 >>> 0; for (let i = 0; i < uid.length; i++) { h ^= uid.charCodeAt(i); h = Math.imul(h, 16777619) >>> 0; } return String(100000000 + h % 900000000); }
function hesapIdx(tok, k) { tokIdx.set(tok, k); const g = gidOf(tok); if (!gidIdx.has(g)) gidIdx.set(g, k); }
for (const k in accounts) hesapIdx(accounts[k].tok, k);
let accT = null;
function saveAccounts() { clearTimeout(accT); accT = setTimeout(() => { const tmp = ACC_FILE + '.tmp'; fs.writeFile(tmp, JSON.stringify(accounts), { mode: 0o600 }, e => { if (!e) fs.rename(tmp, ACC_FILE, () => {}); }); }, 800); }
// İstatistik denetimi: telefon ne gönderirse göndersin sayaçlar yalnız oynanabilecek kadar artar, hiç azalmaz.
// Sınırlar: maç başına en az 20 sn, 60 leş, 20.000 hasar, 8.000 XP. Şüpheli değer sınıra çekilir, kayıt reddedilmez.
const SAYAC = ['matches', 'wins', 'kills', 'deaths', 'dmg', 'time', 'best'];
const sayi = v => Number.isFinite(v) && v > 0 ? v : 0, topXp = p => { const l = Math.min(100, Math.max(1, Math.floor(sayi(p.level)) || 1)); return 400 * (l - 1) + 75 * (l - 1) * (l - 2) + sayi(p.xp); };
function xpYaz(p, t) { let l = 1; while (l < 100 && t >= 400 + (l - 1) * 150) { t -= 400 + (l - 1) * 150; l++; } p.level = l; p.xp = Math.round(t); }
function profDenetle(eski, yeni, gecenMs) { const e = eski || {}, y = { ...yeni }; for (const k of SAYAC) y[k] = Math.max(sayi(y[k]), sayi(e[k]));
  const dm = Math.min(Math.floor(y.matches - sayi(e.matches)), Math.floor(gecenMs / 20000) + 1), art = (k, sinir) => { y[k] = Math.min(y[k], sayi(e[k]) + sinir); };
  y.matches = sayi(e.matches) + dm; art('wins', dm); art('deaths', dm); art('kills', dm * 60); art('dmg', dm * 20000); art('time', gecenMs / 1000 + 60); y.best = Math.min(y.best, Math.max(sayi(e.best), dm > 0 ? 60 : 0), y.kills);
  const t0 = topXp(e), t = Math.min(topXp(y), t0 + dm * 8000); xpYaz(y, Math.max(t, t0)); if (Array.isArray(y.history)) y.history = y.history.slice(0, 20); return y; }
const AD_RE = /^[A-Za-z0-9_]{3,20}$/;
const failIp = new Map(); // ip -> { n, t }  (10 dakikada 10 hatalı giriş)
function ipBlocked(ip) { const f = failIp.get(ip); if (!f) return false; if (Date.now() - f.t > 600000) { failIp.delete(ip); return false; } return f.n >= 10; }
function ipFail(ip) { const f = failIp.get(ip); if (!f || Date.now() - f.t > 600000) failIp.set(ip, { n: 1, t: Date.now() }); else f.n++; }
function scryptP(pw, salt) { return new Promise((res, rej) => crypto.scrypt(pw, salt, 32, { N: 16384, r: 8, p: 1 }, (e, k) => e ? rej(e) : res(k.toString('hex')))); }
const subs = new Set(); // { conn, id }
let snapT = null;
function snapshotDocs() { return Object.entries(players).slice(-500).map(([id, data]) => ({ id, data })); }
function notifySubs() { clearTimeout(snapT); snapT = setTimeout(() => { const docs = snapshotDocs(); for (const s of subs) send(s.conn, { t: 'snap', id: s.id, docs }); }, 250); }

// ---------------------------------------------------------------- odalar ('' = lobi, diğerleri takım odaları)
const rooms = new Map(); // ad -> Set(conn)
const bcT = new Map();
const ROOM_RE = /^[a-z0-9][a-z0-9_.-]{0,47}$/;
function roomJoin(c, name) { let r = rooms.get(name); if (!r) rooms.set(name, r = new Set()); r.add(c); c.rooms.add(name); scheduleBroadcast(name); }
function roomLeave(c, name) { const r = rooms.get(name); c.rooms.delete(name); c.pres.delete(name); c.taban.delete(name); if (!r) return; r.delete(c); if (!r.size) { rooms.delete(name); hakemler.delete(name); sonYayin.delete(name); return; } scheduleBroadcast(name); }
// Lobi kalabalıklaştıkça daha seyrek yayılır (herkese herkesin bilgisi gider); takım odaları 40 ms'de bir.
function scheduleBroadcast(name) { if (bcT.has(name)) return; bcT.set(name, setTimeout(() => { bcT.delete(name); broadcast(name); }, name ? 40 : Math.min(1500, 60 + (rooms.get('')?.size || 0) * 10))); }
// Fark yayını: yeni istemcilere yalnız değişen alanlar gider ({t:'pd'}). İlk mesaj, eski istemciler ve geride kalanlar tam liste ({t:'peers'}) alır.
const sonYayin = new Map(); // oda -> { u: Map(peer -> Map(alan -> json)), hk, no }
const duz = p => { const m = new Map(); for (const k in p) { const v = p[k]; if (v && typeof v === 'object' && !Array.isArray(v) && k !== 'u') { m.set(k, '{}'); for (const a in v) m.set(k + '.' + a, JSON.stringify(v[a])); } else m.set(k, JSON.stringify(v)); } return m; };
function broadcast(name) { const r = rooms.get(name); if (!r) return; const L = []; for (const c of r) { if (L.length >= 256) break; L.push(c); }
  const e = sonYayin.get(name) || { u: new Map(), hk: '', no: 0 }, y = { u: new Map(), hk: JSON.stringify(hakemler.get(name)?.yayin) || '', no: e.no + 1 }, d = [];
  for (const c of L) { const a = duz(c.pres.get(name) || {}), b = e.u.get(c.peer); y.u.set(c.peer, a); let g = '', x = []; for (const [k, v] of a) if (!b || b.get(k) !== v) g += (g ? ',' : '') + JSON.stringify(k) + ':' + v; if (b) for (const k of b.keys()) if (!a.has(k)) x.push(k);
    if (!b || g || x.length) d.push(`{"p":"${c.peer}"${b ? '' : `,"by":${JSON.stringify(c.id)}`},"d":{${g}}${x.length ? ',"x":' + JSON.stringify(x) : ''}}`); }
  const git = [...e.u.keys()].filter(k => !y.u.has(k)); sonYayin.set(name, y);
  const fark = `{"t":"pd","room":${JSON.stringify(name)},"d":[${d}]${git.length ? ',"git":' + JSON.stringify(git) : ''}${y.hk !== e.hk ? ',"hk":' + (y.hk || 'null') : ''}}`, bos = !d.length && !git.length && y.hk === e.hk; let tam = null;
  for (const c of r) { if (c.ws.readyState !== 1) continue; if (c.ws.bufferedAmount > 131072) { c.taban.delete(name); continue; } // yavaş bağlantı: birikme yerine sonraki turda tam liste
    if (c.fark && c.taban.get(name) === e.no) { if (!bos) c.ws.send(fark); } else c.ws.send(tam ??= JSON.stringify({ t: 'peers', room: name, peers: L.map(q => ({ peer: q.peer, by: q.id, presence: q.pres.get(name) || {} })), hk: hakemler.get(name)?.yayin })); c.taban.set(name, y.no); } }
// Hakem: yaralı arkadaşı kaldırmayı sunucu doğrular. Kurallar: ikisi de aynı maçta ve hayatta, hedef gerçekten yaralı,
// aradaki mesafe < 4,5 m, en az 3,5 sn kesintisiz, her oyuncu maçta yalnız bir kez kaldırılabilir.
const hakemler = new Map(); // oda -> { mi, bas: Map(kurtaran>hedef -> ms), yayin: { mi, kal: { gid: { k: kurtaran, t } } } }
function hakem(c, name) { if (!name) return; const p = c.pres.get(name), g = p.g, ben = p.u?.gid, mi = p.mi; if (!g || typeof ben !== 'string' || !Number.isFinite(mi) || mi <= 0) return;
  let R = hakemler.get(name); if (!R || (R.mi < mi)) hakemler.set(name, R = { mi, bas: new Map(), yayin: { mi, kal: {} } }); if (R.mi !== mi) return;
  const now = Date.now(), k = R.yayin.kal; if (g.dn && k[ben] && now - k[ben].t > 4000) { g.dn = 0; g.al = 0; } // ikinci kez yaralanılamaz: doğrudan ölüm
  let anahtar = null; if (typeof g.rv === 'string' && g.rv !== ben && g.al && !g.dn && !k[g.rv]) for (const o of rooms.get(name) || []) { const q = o.pres.get(name), h = q?.g; if (o === c || q?.u?.gid !== g.rv || q.mi !== mi || !h || !h.dn || !h.al) continue; if (Math.hypot(h.x - g.x, h.z - g.z) < 4.5 && Math.abs(h.y - g.y) < 3) anahtar = ben + '>' + g.rv; }
  for (const a of R.bas.keys()) if (a.startsWith(ben + '>') && a !== anahtar) R.bas.delete(a);
  if (!anahtar) return; if (!R.bas.has(anahtar)) R.bas.set(anahtar, now); else if (now - R.bas.get(anahtar) >= 3500) { k[g.rv] = { k: ben, t: now }; R.bas.delete(anahtar); } }
function send(c, o) { if (c.ws.readyState === 1) c.ws.send(JSON.stringify(o)); }

// ---------------------------------------------------------------- HTTP + WebSocket
const server = http.createServer((req, res) => {
  if (req.url === '/saglik') { res.writeHead(200, { 'Content-Type': 'application/json' }); return res.end(JSON.stringify({ ok: true, cevrimici: rooms.get('')?.size || 0, oyuncu_kaydi: Object.keys(players).length, hesap: Object.keys(accounts).length })); }
  if (req.method !== 'GET' && req.method !== 'HEAD') { res.writeHead(405); return res.end(); }
  serveStatic(req, res);
});
const wss = new WebSocketServer({ server, path: '/ws', maxPayload: 32 * 1024 });
wss.on('connection', (ws, req) => {
  const ra = String(req.socket.remoteAddress || ''), local = /^(::ffff:)?127\.0\.0\.1$|^::1$/.test(ra); // yalnız yerel ters vekil (Caddy/nginx) X-Forwarded-For gönderebilir
  const ip = local && req.headers['x-forwarded-for'] ? String(req.headers['x-forwarded-for']).split(',').pop().trim() : ra;
  const c = { ws, ip, tok: null, id: null, peer: crypto.randomBytes(8).toString('hex'), rooms: new Set(), pres: new Map(), taban: new Map(), fark: false, alive: true, tokens: 80, last: Date.now() };
  ws.on('pong', () => { c.alive = true; });
  ws.on('message', (raw, ikili) => {
    if (ikili) { // takım sesi: aynı takım odasındakilere aktarılır, kaydedilmez. [8 bayt gönderen][paket]
      const t = Date.now(); c.sesHak = Math.min(60, (c.sesHak ?? 60) + (t - (c.sesT || t)) * 0.032); c.sesT = t; if (!c.id || c.sesHak < 1 || raw.length < 20 || raw.length > 600) return; c.sesHak--;
      const kendi = Buffer.from(c.peer, 'hex'), pk = Buffer.concat([kendi, raw]); for (const name of c.rooms) if (name.startsWith('takim-')) for (const o of rooms.get(name) || []) if (o !== c && o.ws.readyState === 1 && o.ws.bufferedAmount < 65536) o.ws.send(pk, { binary: true }); return; }
    // basit hız sınırı: saniyede ~40 mesaj, 80'lik patlama
    const now = Date.now(); c.tokens = Math.min(80, c.tokens + (now - c.last) * 0.04); c.last = now; if (c.tokens < 1) return; c.tokens--;
    let m; try { m = JSON.parse(raw); } catch { return; } if (!m || typeof m !== 'object') return;
    if (m.t === 'hello') { if (c.id || typeof m.tok !== 'string' || !/^[0-9a-f]{32,128}$/.test(m.tok)) return; c.fark = m.v >= 2; c.tok = m.tok; c.id = crypto.createHash('sha256').update('soncephe:' + m.tok).digest('hex').slice(0, 24); const ak = tokIdx.get(m.tok), a = ak && accounts[ak]; send(c, { t: 'welcome', id: c.id, peer: c.peer, acct: a ? { ad: a.ad, prof: a.prof || null } : null }); roomJoin(c, ''); return; }
    if (!c.id) return;
    const ack = (ok, code, msg, data) => m.id && send(c, { t: 'ack', id: m.id, ok, code, msg, data });
    switch (m.t) {
      case 'ping': { if (Number.isFinite(m.c)) send(c, { t: 'pong', c: m.c, s: Date.now() }); return; } // MS göstergesi
      case 'pres': { const name = typeof m.room === 'string' ? m.room : ''; if (!c.rooms.has(name) || !m.data || typeof m.data !== 'object') return; if (JSON.stringify(m.data).length > 4096) return; c.pres.set(name, m.data); hakem(c, name); scheduleBroadcast(name); return; }
      case 'join': { if (typeof m.room !== 'string' || !ROOM_RE.test(m.room) || c.rooms.size >= 17) return; roomJoin(c, m.room); return; }
      case 'leave': { if (typeof m.room === 'string' && m.room) roomLeave(c, m.room); return; }
      case 'set': { const want = 'oyuncular/' + c.id; if (m.path !== want || !m.data || typeof m.data !== 'object' || Array.isArray(m.data)) return ack(false, 'invalid_argument', 'yalnızca kendi kaydın'); const txt = JSON.stringify(m.data); if (txt.length > 16384) return ack(false, 'invalid_argument', 'çok büyük');
        if (!players[c.id] && Object.keys(players).length >= 20000) return ack(false, 'quota_exceeded', 'kayıt sınırı'); players[c.id] = m.merge ? { ...(players[c.id] || {}), ...m.data } : m.data; savePlayers(); notifySubs(); return ack(true); }
      case 'del': { if (m.path !== 'oyuncular/' + c.id) return ack(false, 'invalid_argument'); delete players[c.id]; savePlayers(); notifySubs(); return ack(true); }
      case 'sub': { if (m.coll !== 'oyuncular' || !Number.isFinite(m.id)) return; if ([...subs].filter(s => s.conn === c).length >= 8) return; subs.add({ conn: c, id: m.id }); send(c, { t: 'snap', id: m.id, docs: snapshotDocs() }); return; }
      case 'kayit': { const ad = String(m.ad || ''), pw = String(m.sifre || ''); if (!AD_RE.test(ad)) return ack(false, 'invalid_argument', 'Kullanıcı adı 3-20 harf/rakam/_ olmalı'); if (/^\d{9}$/.test(ad)) return ack(false, 'invalid_argument', 'Kullanıcı adında en az bir harf olmalı'); if (pw.length < 6 || pw.length > 72) return ack(false, 'invalid_argument', 'Şifre en az 6 karakter olmalı');
        const k = ad.toLowerCase(); if (accounts[k]) return ack(false, 'already_exists', 'Bu kullanıcı adı alınmış'); if (tokIdx.has(c.tok)) return ack(false, 'already_exists', 'Bu cihaz zaten bir hesaba bağlı'); if (Object.keys(accounts).length >= 50000) return ack(false, 'quota_exceeded', 'kayıt sınırı');
        const salt = crypto.randomBytes(16).toString('hex'); accounts[k] = { ad, salt, hash: '', tok: c.tok, prof: m.prof && typeof m.prof === 'object' && JSON.stringify(m.prof).length <= 32768 ? profDenetle(null, m.prof, 86400000 * 30) : null, t: Date.now() }; hesapIdx(c.tok, k);
        scryptP(pw, salt).then(h => { accounts[k].hash = h; saveAccounts(); ack(true, null, null, { ad }); }).catch(() => { delete accounts[k]; tokIdx.delete(c.tok); gidIdx.delete(gidOf(c.tok)); ack(false, 'internal', 'hata') }); return; }
      case 'giris': { if (ipBlocked(c.ip)) return ack(false, 'resource_exhausted', 'Çok fazla hatalı deneme. 10 dakika sonra tekrar dene.'); let k = String(m.ad || '').trim().toLowerCase(); if (!accounts[k] && /^\d{9}$/.test(k)) k = gidIdx.get(k) || k; const a = Object.hasOwn(accounts, k) ? accounts[k] : null, pw = String(m.sifre || '');
        if (!a || !a.hash) { ipFail(c.ip); return ack(false, 'not_found', 'Kullanıcı adı veya şifre hatalı'); }
        scryptP(pw, a.salt).then(h => { if (!crypto.timingSafeEqual(Buffer.from(h, 'hex'), Buffer.from(a.hash, 'hex'))) { ipFail(c.ip); return ack(false, 'not_found', 'Kullanıcı adı veya şifre hatalı'); } ack(true, null, null, { ad: a.ad, tok: a.tok, prof: a.prof || null }); }).catch(() => ack(false, 'internal', 'hata')); return; }
      case 'psave': { const k = tokIdx.get(c.tok); if (!k) return ack(false, 'not_permitted', 'hesap yok'); if (!m.prof || typeof m.prof !== 'object' || Array.isArray(m.prof) || JSON.stringify(m.prof).length > 32768) return ack(false, 'invalid_argument', 'çok büyük'); accounts[k].prof = profDenetle(accounts[k].prof, m.prof, Math.max(0, Date.now() - (accounts[k].t || 0))); accounts[k].t = Date.now(); saveAccounts(); return ack(true); }
      case 'sifre': { const k = tokIdx.get(c.tok), a = k && accounts[k]; if (!a) return ack(false, 'not_permitted', 'hesap yok'); const pw = String(m.sifre || ''); if (pw.length < 6 || pw.length > 72) return ack(false, 'invalid_argument', 'Şifre en az 6 karakter olmalı');
        const salt = crypto.randomBytes(16).toString('hex'); scryptP(pw, salt).then(h => { a.salt = salt; a.hash = h; saveAccounts(); ack(true); }).catch(() => ack(false, 'internal', 'hata')); return; }
      case 'unsub': { for (const s of subs) if (s.conn === c && s.id === m.id) subs.delete(s); return; }
    }
  });
  ws.on('close', () => { for (const name of [...c.rooms]) roomLeave(c, name); for (const s of subs) if (s.conn === c) subs.delete(s); });
});
const hb = setInterval(() => { wss.clients.forEach(ws => { if (ws._dead) return ws.terminate(); ws._dead = true; ws.ping(); }); }, 30000);
wss.on('connection', ws => ws.on('pong', () => { ws._dead = false; }));
server.listen(PORT, HOST, () => console.log(`SON CEPHE sunucusu: http://${HOST}:${PORT}  (web: ${WEB})`));
process.on('SIGTERM', () => { clearInterval(hb); clearTimeout(saveT); try { fs.writeFileSync(PLAYERS_FILE, JSON.stringify(players)); fs.writeFileSync(ACC_FILE, JSON.stringify(accounts), { mode: 0o600 }); } catch {} process.exit(0); });
