// SON CEPHE – çok oyunculu oyun sunucusu
// - Oyunun web dosyalarını sunar (../web)
// - /api/*: hesap (kayıt, giriş, oturum yenileme, çıkış, şifre, kurtarma) → hesap.js
// - /ws: WebSocket. Yalnız giriş yapmış oyuncular: arkadaşlar, takım odaları, eşleştirme ve maç → mac.js
// - Sesli konuşma LiveKit ile kendi sunucunda (sesoda.js); LiveKit yoksa takım sesi bu sunucudan aktarılır.
'use strict';
const http = require('http'), fs = require('fs'), path = require('path'), crypto = require('crypto'), zlib = require('zlib');
const { WebSocketServer } = require('ws');
const { Hesaplar } = require('./hesap.js'), { Yonetici } = require('./yonetici.js'), { Sosyal } = require('./sosyal.js'), KDM = require('./kademe.js'), KAR55 = require('./kar55.js'), { Rank, modKn, enIyi } = require('./rank.js'), { Yonetim } = require('./yonet.js'), { Ajans } = require('./ajans.js'), { Sans } = require('./sans.js'), { Uc } = require('./uc.js');
let LK = null; try { LK = require('./sesoda.js').kur(); } catch {}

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
  if (u.includes('\0')) { res.writeHead(400); return res.end(); } // fs.stat böyle yolda hata fırlatır, istek yanıtsız asılı kalırdı
  if (u === '/') u = '/index.html';
  // tarayıcı kapalıysa oyunun hiçbir dosyası uygulama dışına verilmez: sayfa isteyen bilgi sayfasını görür. Açık kalan: indirme sayfası (/indir) ve bilgi sayfasının kendisi. Caddy'de aynı kural: kurulum.sh
  if (KNT.kapali && !TEL.has(req.headers.origin) && !/^\/(indir\/|kapali\.html$|img\/amblem\.png$)/.test(u)) { if (/\.html$/.test(u)) u = '/kapali.html'; else { res.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8' }); return res.end('Bulunamadı'); } }
  const kok = req.headers.origin, uyg = UYG.has(kok) ? { 'Access-Control-Allow-Origin': kok, 'Access-Control-Expose-Headers': 'Content-Range, Content-Length, ETag', Vary: 'Origin, Accept-Encoding' } : null; // uygulamalar yalnız değişen dosyaları buradan indirir
  if (req.method === 'OPTIONS') { res.writeHead(uyg ? 204 : 405, uyg ? { ...uyg, 'Access-Control-Allow-Methods': 'GET, HEAD, OPTIONS', 'Access-Control-Allow-Headers': 'Range', 'Access-Control-Max-Age': '86400' } : {}); return res.end(); }
  const f = path.join(WEB, path.normalize(u));
  if (!f.startsWith(WEB + path.sep)) { res.writeHead(403); return res.end(); }
  fs.stat(f, (err, st) => {
    if (err || !st.isFile()) { res.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8' }); return res.end('Bulunamadı'); }
    const ext = path.extname(f).toLowerCase(), type = MIME[ext] || 'application/octet-stream';
    const agir = /^\/(mj|m|s|img|harita)\//.test(u), onbellek = agir ? (/[?&]v=/.test(req.url) ? 'public, max-age=604800' : 'public, no-cache') : /\.html$/.test(u) ? 'no-cache, no-transform' : 'private, no-cache'; // kod 'private': aradaki CDN saklamasın, süresini değiştirmesin
    const headers = { 'Content-Type': type, 'Cache-Control': onbellek, 'X-Content-Type-Options': 'nosniff', 'Referrer-Policy': 'strict-origin-when-cross-origin', 'Accept-Ranges': 'bytes', ...(ext === '.html' ? { 'X-Frame-Options': 'SAMEORIGIN', 'Content-Security-Policy': "frame-ancestors 'self'; object-src 'none'; base-uri 'self'" } : {}), ...uyg };
    if (u === '/sw.js') headers['Service-Worker-Allowed'] = '/';
    const etag = `"${st.size.toString(16)}-${Math.floor(st.mtimeMs).toString(16)}"`; headers.ETag = etag;
    if (req.headers['if-none-match'] === etag) { res.writeHead(304, headers); return res.end(); }
    // yarım kalan indirme kaldığı yerden sürer: tek aralık desteklenir ve sıkıştırılmadan gönderilir
    const ar = /^bytes=(\d*)-(\d*)$/.exec(req.headers.range || ''), ek = req.headers['if-range'];
    if (ar && (ar[1] || ar[2]) && (!ek || ek === etag)) {
      let a = ar[1] ? +ar[1] : Math.max(0, st.size - +ar[2]), b = ar[1] && ar[2] ? Math.min(+ar[2], st.size - 1) : st.size - 1;
      if (!(a <= b) || a >= st.size) { res.writeHead(416, { ...headers, 'Content-Range': `bytes */${st.size}` }); return res.end(); }
      res.writeHead(206, { ...headers, 'Cache-Control': 'no-cache, no-transform', 'Content-Range': `bytes ${a}-${b}/${st.size}`, 'Content-Length': b - a + 1 }); if (req.method === 'HEAD') return res.end();
      return akit(fs.createReadStream(f, { start: a, end: b }), res);
    }
    if (ZIP.has(ext) && /\bgzip\b/.test(req.headers['accept-encoding'] || '')) {
      const c = gzCache.get(f);
      const send = buf => { res.writeHead(200, { ...headers, 'Content-Encoding': 'gzip', 'Content-Length': buf.length, Vary: headers.Vary || 'Accept-Encoding' }); res.end(req.method === 'HEAD' ? undefined : buf); };
      if (c && c.mtime === st.mtimeMs) return send(c.buf);
      return fs.readFile(f, (e, raw) => { if (e) { res.writeHead(500); return res.end(); } zlib.gzip(raw, { level: 6 }, (e2, buf) => { if (e2) { res.writeHead(500); return res.end(); } gzCache.set(f, { mtime: st.mtimeMs, buf }); send(buf); }); });
    }
    res.writeHead(200, { ...headers, 'Content-Length': st.size });
    if (req.method === 'HEAD') return res.end();
    akit(fs.createReadStream(f), res);
  });
}
// dosya okunurken silinir/değişirse yalnız o yanıt kesilir; bağlantı koparsa açık dosya bırakılmaz
function akit(s, res) { s.on('error', () => res.destroy()); res.on('close', () => s.destroy()); s.pipe(res); }

// ---------------------------------------------------------------- hesaplar ve herkese açık oyuncu kartları (arkadaşlık)
const H = new Hesaplar(DATA, { erisimSn: +process.env.ERISIM_SN || 0, kayitSaat: +process.env.KAYIT_SAAT || 8 });
const PLAYERS_FILE = path.join(DATA, 'oyuncular.json');
let players = {}; try { players = JSON.parse(fs.readFileSync(PLAYERS_FILE, 'utf8')) || {}; } catch (e) { if (e.code !== 'ENOENT') { console.error('oyuncular.json okunamadı, kopyası saklandı', e.message); try { fs.copyFileSync(PLAYERS_FILE, PLAYERS_FILE + '.bozuk-' + Date.now()); } catch {} } }
let saveT = null; function savePlayers() { if (saveT) return; saveT = setTimeout(() => { saveT = null; const tmp = PLAYERS_FILE + '.tmp'; fs.writeFile(tmp, JSON.stringify(players), { mode: 0o600 }, e => { if (!e) fs.rename(tmp, PLAYERS_FILE, () => {}); }); }, 3000); }
const GID = /^\d{9}$/, gidler = (a, n) => Array.isArray(a) ? a.filter(g => typeof g === 'string' && GID.test(g)).slice(0, n) : [];
const kart = new Map(), anan = new Map(), acik = new Map(); // gid→uid, gid→onu listesine yazanlar, gid→canlı bağlantı
function anma(uid, ekle) { const p = players[uid]; if (!p) return; for (const g of gidler(p.fr, 60)) { let s = anan.get(g); if (ekle) { if (!s) anan.set(g, s = new Set()); s.add(p.gid); } else if (s) { s.delete(p.gid); if (!s.size) anan.delete(g); } } }
for (const u in players) if (GID.test(players[u]?.gid || '')) { kart.set(players[u].gid, u); anma(u, true); }
H.ozelMi = g => SOS.ozelMi(g); const kadCer = g => { const p = H.gid.get(g)?.prof; return { kd: KDM.rutbe(p), cr: KDM.cerGor(p), ul: H.gid.get(g)?.ulke || '' }; }; // arkadaş kartlarındaki küçük rozet ve çerçeve
H.eskiVar = u => Object.hasOwn(players, u);
const ADT = /[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2066-\u2069]/g, adTemiz = v => String(v ?? '').replace(ADT, '').trim().slice(0, 16) || 'Oyuncu';
function kartYaz(c, d) { const e = c.id, q = { gid: c.gid, n: adTemiz(d.n), lv: Math.max(1, H.gid.get(c.gid)?.prof?.level | 0), ...kadCer(c.gid), pc: d.pc ? 1 : 0, fr: gidler(d.fr, 60), rd: gidler(d.rd, 60), inv: gidler(d.inv, 8), sq: /^[a-z0-9]{8}$/.test(d.sq || '') ? d.sq : null, nt: +d.nt || 0, t: Date.now() }; const once = ilgililer(c); anma(e, false); players[e] = q; kart.set(c.gid, e); anma(e, true); savePlayers(); for (const g of new Set([...once, ...ilgililer(c)])) tazele(acik.get(g)); tazele(c); }
// Bir oyuncu yalnız kendisiyle ilgili kişileri görür: listesindekiler, ona istek gönderenler, takımındakiler ve aradıkları.
function ilgililer(c) { const s = new Set(gidler(players[c.id]?.fr, 60)); for (const g of anan.get(c.gid) || []) { if (s.size >= 200) break; s.add(g); } for (const g of c.aranan) s.add(g); for (const n of c.rooms) if (n) for (const o of rooms.get(n) || []) s.add(o.gid); s.delete(c.gid); for (const g of s) if (SOS.engelli(c.gid, g)) s.delete(g); return s; }
// arkadaş kartındaki canlı durum: süren maç [tür, harita, başlangıç], takımdaki kişi sayısı, maç arıyor mu
const durumu = o => { const s = M.bul(o.gid), P = parti(o); return { mc: s && s.faz !== 'bekle' ? [s.mod, s.hr, s.t || 0] : null, od: P ? P.size : 1, es: o.giris || s?.faz === 'bekle' ? 1 : 0, iz: o.sey ? 1 : 0 }; };
const haberVer = c => { if (c?.gid) for (const g of ilgililer(c)) tazele(acik.get(g)); };
function tazele(c) { if (!c || c.tzT) return; c.tzT = setTimeout(() => { c.tzT = null; if (c.ws.readyState !== 1) return; const P = [], D = []; for (const g of ilgililer(c)) { const o = acik.get(g), u = kart.get(g); if (u) D.push({ id: u, data: Object.assign(players[u], kadCer(g)) }); if (o) { const pr = o.pres.get('') || {}; P.push({ peer: o.peer, by: o.id, presence: pr.sc ? { sc: { ...pr.sc, ...durumu(o) } } : pr }); } } P.push({ peer: c.peer, by: c.id, presence: c.pres.get('') || {} }); if (players[c.id]) D.push({ id: c.id, data: players[c.id] }); send(c, { t: 'peers', room: '', peers: P, say: acik.size }); for (const id of c.subs) send(c, { t: 'snap', id, docs: D }); }, 200); }

// ---------------------------------------------------------------- takım odaları (takim-<kod>)
const SISKIN = 4 << 20; // gönderilenleri okumayan bağlantı: 4 MB birikince kesilir (yoksa sunucu belleği sınırsız büyürdü)
const rooms = new Map(), bcT = new Map(), ROOM_RE = /^takim-[a-z0-9]{8}$/;
function roomJoin(c, name) { let r = rooms.get(name); if (!r) { rooms.set(name, r = new Set()); r.lider = c.gid; } if (!r.has(c) && r.size >= 4) return false; r.add(c); c.rooms.add(name); for (const o of r) haberVer(o); r.kopuk?.delete(c.gid); if (r.donus?.g === c.gid) { if (Date.now() - r.donus.t < 60000) { r.lider = c.gid; for (const q of r) if (q !== c) send(q, { t: 'yz', k: 'lider', g: c.gid }); } r.donus = null; } /* bağlantısı bir an kopan sahip, 1 dk içinde dönerse sahipliğini geri alır */ scheduleBroadcast(name); for (const o of r) tazele(o); return true; }
// bağlantısı kopan üye öteki üyelerde "Çevrim dışı" görünür: dönerse, başka yerden odasız bağlanırsa ya da 3 dk geçerse biter
const kopSil = (r, g, o) => { if (!o || r.kopuk?.get(g) !== o) return; r.kopuk.delete(g); for (const q of r) send(q, { t: 'yz', k: 'kopbit', g }); };
function kopYaz(r, c) { const g = c.gid, o = {}; (r.kopuk ||= new Map()).set(g, o); for (const q of r) send(q, { t: 'yz', k: 'kop', g }); setTimeout(() => kopSil(r, g, o), 180000).unref(); }
const kopDon = g => { for (const r of rooms.values()) { const o = r.kopuk?.get(g); if (o) setTimeout(() => kopSil(r, g, o), 5000).unref(); } };
function roomLeave(c, name, koptu) { const r = rooms.get(name); c.rooms.delete(name); c.pres.delete(name); c.taban.delete(name); if (!r) return; r.delete(c); if (koptu && r.size) kopYaz(r, c); if (!r.size) { rooms.delete(name); sonYayin.delete(name); return; } if (r.lider === c.gid) { r.lider = [...r][0].gid; r.donus = koptu ? { g: c.gid, t: Date.now() } : null; for (const q of r) send(q, { t: 'yz', k: 'lider', g: r.lider }); } scheduleBroadcast(name); for (const o of r) { tazele(o); haberVer(o); } haberVer(c); }
// odadan atma (sosyal.js › at): ses odasındaki jetonu da geçersiz olur; eski istemciler boş liste alınca tek kalır
function odadanAt(o, r) { for (const n of [...o.rooms]) if (rooms.get(n) === r) { (r.atilan ||= new Set()).add(o.gid); roomLeave(o, n); send(o, { t: 'peers', room: n, peers: [] }); if (LK?.acik) LK.cikar('p-' + n.slice(6), o.gid); } }
const SOS = new Sosyal(DATA, { H, acik, send, odadanAt, oda: c => parti(c), arkadas: (a, b) => gidler(players[kart.get(a)]?.fr, 60).includes(b) && gidler(players[kart.get(b)]?.fr, 60).includes(a), yeniden: g => { const c = acik.get(g); if (c) tazele(c); } });
const OLC = new (require('./olcum.js').Olcum)(DATA); // telefonlardan akıcılık ölçümü
const SLN = new (require('./salon.js').Salon)({ H, acik, send, engelli: (a, b) => SOS.engelli(a, b), arkadas: (a, b) => SOS.C.arkadas(a, b), ozelMi: g => SOS.ozelMi(g), ekip: g => SOS.yonetici(g) || SOS.yetkili(g) }); // profil salonu → salon.js
const RK = H.rk = new Rank(DATA, { H, acik, gorur: (o, a, k) => SLN.gorur(o, a, k), gunluk: t => console.log(new Date().toISOString().slice(0, 19), t), engelli: (a, b) => SOS.engelli(a, b), bildir: (g, m) => { const c = acik.get(g); if (!c) return; if (c.kisi) c.kisi.kd = m.kn1; send(c, m); tazele(c); }, sezonBitti: () => { for (const c of acik.values()) send(c, { t: 'rk', k: 'sezon', no: RK.s.no }); }, // rütbe, sezon, sıralama, çerçeve
  cerDegisti: c => { if (c.kisi) c.kisi.ds = KDM.kodTemiz(c.kisi.ds, c.hesap.prof, SOS.ozelMi(c.gid)); for (const g of ilgililer(c)) tazele(acik.get(g)); tazele(c); } });
let ytM = -1; const fatihBak = () => { try { const f = path.join(DATA, 'yetki.json'), m = fs.statSync(f).mtimeMs; if (m === ytM) return; ytM = m; const y = JSON.parse(fs.readFileSync(f, 'utf8')); RK.seviyeVer(y.seviye); RK.fatihVer(y.fatih); } catch (e) { if (e.code !== 'ENOENT') console.error('fatih', e.message); } }; fatihBak(); setInterval(fatihBak, 5000).unref(); // sunucu sahibinin verdiği Fatih ve seviye (node yetki.js fatih <ad> ikili · seviye <ad> 50)
const SANS = new Sans({ H, ozelMi: g => SOS.ozelMi(g), gunluk: t => console.log(new Date().toISOString().slice(0, 19), t) }); // şans sandığı, UC → sans.js
const parti = c => { for (const n of c.rooms) return rooms.get(n); return null; };
const klanYaz = g => { const c = acik.get(g); if (!c?.kisi) return; const k = AJ.kart(g); if (JSON.stringify(k) === JSON.stringify(c.kisi.kl)) return; c.kisi.kl = k; for (const n of c.rooms) { const d = c.pres.get(n); if (d?.u) { d.u.kl = k; scheduleBroadcast(n); } } }; // takım odasındakiler klan satırını hemen görür
const AJ = new Ajans(DATA, { H, acik, send, kartDegis: g => klanYaz(g), engelli: (a, b) => SOS.engelli(a, b), takimOda: c => [...c.rooms][0]?.slice(6), davetli: (c, g) => { const r = parti(c); if (r?.lider === c.gid) r.atilan?.delete(g); }, gunluk: t => gunluk(t) }); // ajanslar → ajans.js
function scheduleBroadcast(name) { if (bcT.has(name)) return; bcT.set(name, setTimeout(() => { bcT.delete(name); broadcast(name); }, 40)); }
// Fark yayını: yeni istemcilere yalnız değişen alanlar gider ({t:'pd'}). İlk mesaj, eski istemciler ve geride kalanlar tam liste ({t:'peers'}) alır.
const sonYayin = new Map(); // oda -> { u: Map(peer -> Map(alan -> json)), no }
const duz = p => { const m = new Map(); for (const k in p) { const v = p[k]; if (v && typeof v === 'object' && !Array.isArray(v) && k !== 'u') { m.set(k, '{}'); for (const a in v) m.set(k + '.' + a, JSON.stringify(v[a])); } else m.set(k, JSON.stringify(v)); } return m; };
function broadcast(name) { const r = rooms.get(name); if (!r) return; const L = []; for (const c of r) { if (L.length >= 256) break; L.push(c); }
  const e = sonYayin.get(name) || { u: new Map(), no: 0 }, y = { u: new Map(), no: e.no + 1 }, d = [];
  for (const c of L) { const a = duz(c.pres.get(name) || {}), b = e.u.get(c.peer); y.u.set(c.peer, a); let g = '', x = []; for (const [k, v] of a) if (!b || b.get(k) !== v) g += (g ? ',' : '') + JSON.stringify(k) + ':' + v; if (b) for (const k of b.keys()) if (!a.has(k)) x.push(k);
    if (!b || g || x.length) d.push(`{"p":"${c.peer}"${b ? '' : `,"by":${JSON.stringify(c.id)}`},"d":{${g}}${x.length ? ',"x":' + JSON.stringify(x) : ''}}`); }
  const git = [...e.u.keys()].filter(k => !y.u.has(k)); sonYayin.set(name, y);
  const fark = `{"t":"pd","room":${JSON.stringify(name)},"d":[${d}]${git.length ? ',"git":' + JSON.stringify(git) : ''}}`, bos = !d.length && !git.length; let tam = null;
  for (const c of r) { if (c.ws.readyState !== 1) continue; if (c.ws.bufferedAmount > 131072) { c.taban.delete(name); continue; } // yavaş bağlantı: birikme yerine sonraki turda tam liste
    if (c.taban.get(name) === e.no) { if (!bos) c.ws.send(fark); } else c.ws.send(tam ??= JSON.stringify({ t: 'peers', room: name, peers: L.map(q => ({ peer: q.peer, by: q.id, presence: q.pres.get(name) || {} })) })); c.taban.set(name, y.no); } }
function send(c, o) { if (c.ws.readyState !== 1) return; if (c.ws.bufferedAmount > SISKIN) return c.ws.terminate(); c.ws.send(JSON.stringify(o)); }

// ---------------------------------------------------------------- maçlar ve ses odaları
const gunluk = t => console.log(new Date().toISOString().slice(0, 19), t);
const M = new Yonetici({ veri: DATA, gunluk, rutbeNo: (g, m) => { const a = H.gid.get(g); if (!a) return; const R = RK.al(a); return m && R.m[m] ? modKn(R.m[m]) : enIyi(R)[1]; }, ozelYetki: g => SOS.ozelMi(g) ? 1 : (L => L.length ? L : 0)((H.gid.get(g)?.prof?.hk || []).filter(k => k.startsWith('a.')).map(k => k.slice(2))), basladi: (L, mod) => SOS.oynadi(L, mod), durumDegisti: g => { haberVer(acik.get(g)); BLD.gorundu(g); }, sonucYaz: (g, s) => { const a = H.gid.get(g); if (!a) return null; const p = H.macYaz(a, s); if (s.oda) return p; try { SANS.mac(a, s); } catch (e) { console.error('sans', e); } try { AJ.mac(g, s); } catch (e) { console.error('ajans', e); } return p; }, macBitti: (id, T) => { ODA.macBitti(id); if (!LK?.acik) return; LK.odaSil('m' + id); for (const t of T) LK.odaSil(`m${id}-t${t}`); } });
const ODA = new (require('./oda.js').Odalar)({ H, acik, send, M, engelli: (a, b) => SOS.engelli(a, b) || SOS.engelli(b, a), kart: g => kadCer(g), gunluk }); // özel odalar → oda.js
// yönetim: ban verilince oyuncu maçtan ayrılmış sayılır ve bağlantısı kapanır; yeniden bağlanamaz (hesap.js › bak, yenile)
const UCP = new Uc({ H, SANS, SOS, acik, send, kaydet: (c, a, is, ek) => YON.kaydet(c, a, is, ek), arkadaslar: g => gidler(players[kart.get(g)]?.fr, 60).filter(b => SOS.C.arkadas(g, b)) }); // UC paketleri ve talepler → uc.js
const BLD = new (require('./bildir.js').Bildir)(DATA, { H, SOS, acik, send, gunluk, kaydet: (c, a, is, ek) => YON.kaydet(c, a, is, ek), mac: g => M.bul(g), uyeler: () => [...M.uye] }); // oyuncu bildirme ve yetkili (yalnız bakan) rolü → bildir.js
const YON = new Yonetim(DATA, { H, SOS, acik, send, gunluk, onay: (a, t) => SLN.onay(a, BLD.L.filter(x => x.kime === a.gid && !x.d), t), onayGeri: (a, t) => SLN.onayGeri(a, t), macta: g => !!(acik.get(g)?.mac || M.bul(g)), at: g => { const c = acik.get(g); if (c) M.cik(c); M.terk(g); setTimeout(() => { if (H.banBak(H.gid.get(g))) M.terk(g); }, 2500).unref(); if (c) { c.cikti = true; send(c, { t: 'oturum_yok' }); c.ws.close(4003); } } });
require('./izle.js').basla(DATA, () => { const o = M.ozet(); return { cevrimici: acik.size, oyuncu: o.oyuncu, mac: o.mac, sirada: o.sirada, cpu: o.cpu, bellek: Math.round(process.memoryUsage().rss / 1e6), gecikme: Math.round(GEC.max / 1e6), asiri: o.asiri ? 1 : 0 }; }).unref();
// Ana işlem bekçisi (bekci.js): nabız durursa takılan iş kaydedilip kesilir. Olay döngüsü gecikmesi /saglik yanıtında görünür.
const NBZ = new SharedArrayBuffer(4), nbz = new Int32Array(NBZ), GEC = require('perf_hooks').monitorEventLoopDelay({ resolution: 20 }); GEC.enable(); setInterval(() => Atomics.add(nbz, 0, 1), 500); setInterval(() => GEC.reset(), 60000).unref();
{ const { Worker } = require('worker_threads'), b = new Worker(path.join(__dirname, 'bekci.js'), { workerData: { nabiz: NBZ, veri: DATA, sinir: +process.env.ANA_TAKIL_MS || 0 } }); b.on('error', e => console.error('bekçi durdu', e)); b.unref(); }
if (process.env.DONMA_DENEME === '1') { process.on('SIGUSR2', () => { const t = Date.now(); while (Date.now() - t < 60000); }); global.__takil = ms => M.W[0].at('takil', ms); process.on('SIGWINCH', () => global.__takil(60000)); }
// Ses odasını sunucu seçer: istemci oda adı veremez, bu yüzden başka takımın kanalına girilemez.
function sesOdalari(c) { if (!LK?.acik) return { tur: 'aktarma' }; const u = c.birim, m = c.mac, ad = c.kisi.n, o = { tur: 'livekit', url: LK.url || null, takim: null, mac: null }; let t = null; if (u && m) { t = `m${m.id}-t${u.tk}`; o.mac = { oda: 'm' + m.id, jeton: LK.token(c.gid, ad, 'm' + m.id) }; } else for (const n of c.rooms) t = 'p-' + n.slice(6); if (t) o.takim = { oda: t, jeton: LK.token(c.gid, ad, t) }; return o; }

// ---------------------------------------------------------------- HTTP
const UYG = new Set(['soncephe://oyun', 'capacitor://localhost', 'https://localhost', 'http://localhost', 'ionic://localhost']);
// uygulama oturumu denetimi ve tarayıcıyı kapatma → uygkanit.js (varsayılan: tarayıcı açık)
const KNT = new (require('./uygkanit.js').Kanit)({ gizli: H.anahtar, web: WEB, imzalar: (process.env.UYG_IMZA || '').split(/[\s,]+/).filter(x => /^[0-9a-f]{64}$/.test(x)), sec: process.env.KANIT_DENEME === '1' ? { kokler: { has: () => true }, duzey: 0 } : {} });
const TEL = new Set([...UYG].filter(x => x !== 'soncephe://oyun')), KAPALI_MSJ = 'SON CEPHE artık yalnız uygulamada oynanıyor. Hesabın ve ilerlemen duruyor; uygulamada aynı kullanıcı adı ve şifrenle gir.';
const { ulke, bayrakMi } = require('./ulke.js');
const gercekIp = req => { const ra = String(req.socket.remoteAddress || ''), yerel = /^(::ffff:)?127\.0\.0\.1$|^::1$/.test(ra); return yerel && req.headers['x-forwarded-for'] ? String(req.headers['x-forwarded-for']).split(',').pop().trim() : ra; }, /* IPv6'da bir ev milyarlarca adres kullanabilir: deneme sınırları /64 ağa göre sayılır */ ag64 = ip => { if (!ip.includes(':') || /^::ffff:\d+\./i.test(ip)) return ip; const [a, b] = ip.split('::'), s = a ? a.split(':') : [], e = b ? b.split(':') : []; return (b === undefined ? s : [...s, ...Array(Math.max(0, 8 - s.length - e.length)).fill('0'), ...e]).slice(0, 4).map(x => x.replace(/^0+(?=.)/, '').toLowerCase()).join(':') + '::/64'; }; // yalnız yerel ters vekil (Caddy/nginx) X-Forwarded-For gönderebilir
const cerez = req => { const m = /(?:^|;\s*)sc_yt=([^;]+)/.exec(req.headers.cookie || ''); return m ? m[1] : null; };
const govdeOku = req => new Promise((res, rej) => { let n = 0; const p = []; req.on('data', d => { n += d.length; if (n > 65536) { rej(413); req.destroy(); } else p.push(d); }); req.on('end', () => { try { const j = JSON.parse(Buffer.concat(p).toString() || '{}'); j && typeof j === 'object' && !Array.isArray(j) ? res(j) : rej(400); } catch { rej(400); } }); req.on('error', () => rej(400)); });
// yayındaki oyun sürümü: açık kalan oyun lobideyken buradan öğrenir (liste kurulum sürerken yoktur, o sırada yeni sürüm duyurulmaz)
const paketBilgi = (() => { let mt = 0, b = null; return () => { try { const f = path.join(WEB, 'paket.json'), m = fs.statSync(f).mtimeMs; if (m !== mt) { const o = JSON.parse(fs.readFileSync(f, 'utf8')); b = { id: String(o.surum), ad: String(o.ad || '').slice(0, 24) }; mt = m; } return b; } catch { return null; } }; })();
async function api(req, res, ad) { const o = req.headers.origin, B = { 'Content-Type': 'application/json; charset=utf-8', 'Cache-Control': 'no-store', 'X-Content-Type-Options': 'nosniff', Vary: 'Origin' }; if (UYG.has(o)) { B['Access-Control-Allow-Origin'] = o; B['Access-Control-Allow-Headers'] = 'Content-Type'; B['Access-Control-Allow-Methods'] = 'POST, GET, OPTIONS'; B['Access-Control-Max-Age'] = '86400'; }
  const son = (k, g) => { res.writeHead(k, B); res.end(g === undefined ? undefined : JSON.stringify(g)); }; if (req.method === 'OPTIONS') return son(204);
  if (ad === 'durum' && req.method === 'GET') return son(200, { ok: true, surum: 23, saat: Date.now(), cevrimici: acik.size, ses: LK?.acik ? 'livekit' : 'aktarma', pk: paketBilgi() });
  if (ad === 'meydan' && req.method === 'GET') return son(200, { n: KNT.soru() });
  if (req.method !== 'POST' || !/^application\/json/.test(req.headers['content-type'] || '')) return son(405, { hata: 'yontem' });
  if (o && !UYG.has(o)) { let h = ''; try { h = new URL(o).host; } catch {} if (h !== req.headers.host) return son(403, { hata: 'kaynak' }); } // başka siteler hesap uçlarını çağıramaz
  const kapali = KNT.kapali; if (kapali && !TEL.has(o) && ad !== 'cikis') return son(403, { hata: 'tarayici', msj: KAPALI_MSJ });
  let b; try { b = await govdeOku(req); } catch (k) { return son(k === 413 ? 413 : 400, { hata: 'istek', msj: 'Geçersiz istek' }); } for (const k in b) if (k !== 'prof' && k !== 'kn' && b[k] && typeof b[k] === 'object') delete b[k]; /* ad, şifre, kod… düz değerdir: iç içe dizi/nesne metne çevrilirken hata verip günlüğü şişirmesin */ const ip = ag64(gercekIp(req)), uyg = UYG.has(o) || b.uyg === 1, yt = uyg ? b.yt : cerez(req); let r;
  // cihaz kanıtı: bağlı oturum başka cihazdan açılamaz. Kanıt hiç gelmediyse (telefonun anahtar deposu o an meşgul) oturum SİLİNMEZ, uygulama yeniden dener
  const kn = uyg ? KNT.denetle(ad, b.kn) : null, eo = ad === 'yenile' && yt ? H.oturumBul(yt)?.o : null; delete b.kn; if (kn?.hata) return son(403, { hata: 'kanit', msj: 'Uygulama doğrulanamadı. Tekrar dene.' }); if (eo?.ck && kn && eo.ck !== kn.ck) return son(401, { hata: 'oturum', msj: 'Bu oturum başka bir cihaza ait. Yeniden giriş yap.' });
  if (kapali && !kn && ['kayit', 'giris', 'yenile', 'gecis', 'kurtar'].includes(ad)) return son(403, { hata: 'kanit', msj: 'Uygulamanın yeni sürümünü kurman gerekiyor. Hesabın aynen durur.' });
  try { switch (ad) { case 'kayit': r = await H.kayit(b, ip); break; case 'giris': r = await H.giris(b, ip); break; case 'yenile': r = yt ? H.yenile(yt) : [401, { hata: 'oturum', msj: '' }]; break; case 'cikis': r = H.cikis(b, yt); break; case 'gecis': r = H.gecis(b); break; case 'sifre': r = await H.sifre(b, ip); break; case 'kod': r = await H.kod(b); break; case 'kurtar': r = await H.kurtar(b, ip); break; default: return son(404, { hata: 'yok' }); } } catch (e) { hataYaz('api ' + ad, e); return son(500, { hata: 'sunucu', msj: 'Sunucuda bir hata oldu. Tekrar dene.' }); }
  const [k, g] = r; if (k === 200 && g.yt) { const q = H.oturumBul(g.yt), y = q && { u: uyg ? 1 : 0, ...(kn ? { ck: kn.ck, dn: Math.max(kn.dn, q.o.ck === kn.ck && q.o.dn || 0) } : {}) }; if (y && Object.keys(y).some(x => q.o[x] !== y[x])) { Object.assign(q.o, y); H.kirli.add(q.a); } if (kn?.neden) gunluk('cihaz belgesi: ' + kn.neden); }
  if (!uyg) { const guv = req.headers['x-forwarded-proto'] === 'https' ? '; Secure' : ''; if (g.yt) { B['Set-Cookie'] = `sc_yt=${g.yt}; Path=/api; HttpOnly; SameSite=Strict; Max-Age=15552000${guv}`; delete g.yt; } else if (ad === 'cikis' || (ad === 'yenile' && k === 401 && g.hata !== 'ban')) B['Set-Cookie'] = `sc_yt=; Path=/api; HttpOnly; SameSite=Strict; Max-Age=0${guv}`; } return son(k, g); }
const DV = new (require('./devir.js').Devir)({ veri: DATA, port: PORT, host: HOST, get server() { return server; }, get wss() { return wss; }, M, gunluk, durum: devirDurum, bosalt: devirBosalt, geriAl: devirGeri, baglantilar: () => [...acik.values()], mesajAl: (...a) => mesajAl(...a), birak: c => birak(c), istek: (...a) => istek(...a) }); // kesintisiz güncelleme → devir.js
const server = http.createServer((req, res) => istek(req, res));
// son 7 günde kullanılan oturumlar: { uygulama, kanitli, donanim, tarayici } → mobil.sh, tarayıcıyı kapatmadan önce buna bakar
function oturumSay() { const s = { uygulama: 0, kanitli: 0, donanim: 0, tarayici: 0 }, n = Date.now(); for (const a of H.gid.values()) { let u = 0, k = 0, d = 0, t = 0; for (const o of a.oturum) if (n - o.t < 6048e5) { if (o.u) { u = 1; if (o.ck) k = 1; if (o.dn === 2) d = 1; } else t = 1; } s.uygulama += u; s.kanitli += k; s.donanim += d; if (t && !u) s.tarayici++; } return s; }
function istek(req, res) { if (DV.http(req, res)) return;
  const u = String(req.url).split('?')[0]; if (u.startsWith('/api/')) { DV.api++; return void api(req, res, u.slice(5)).finally(() => DV.api--); }
  if (u === '/saglik') { res.writeHead(200, { 'Content-Type': 'application/json', 'Cache-Control': 'no-store' }); const ic = /^(::ffff:)?127\.0\.0\.1$|^::1$/.test(gercekIp(req)), { isci, ...mc } = M.ozet(); /* süreç no, bellek ve iş parçacıkları yalnız sunucunun kendisine */ return res.end(JSON.stringify({ ok: true, ...(ic ? { pid: process.pid, hesap: H.gid.size, tarayici: KNT.kapali ? 'kapali' : 'acik', oturum: oturumSay(), bellekMB: Math.round(process.memoryUsage().rss / 1e6) } : {}), cevrimici: acik.size, ses: !!LK?.acik, gecikmeMs: { orta: Math.round(GEC.mean / 1e6), enCok: Math.round(GEC.max / 1e6) }, mac: ic ? { ...mc, isci } : mc, telefon: OLC.ozet(), deney: OLC.deneyler() })); }
  if (req.method !== 'GET' && req.method !== 'HEAD' && req.method !== 'OPTIONS') { res.writeHead(405); return res.end(); }
  serveStatic(req, res);
}

// ---------------------------------------------------------------- WebSocket
const wss = new WebSocketServer({ server, path: '/ws', maxPayload: 256 * 1024, perMessageDeflate: false });
H.kapandi = sid => { for (const c of acik.values()) if (c.sid === sid) { c.cikti = true; send(c, { t: 'oturum_yok' }); c.ws.close(4003); } };
const ESKI_SILAH = { KSR29: 'M24', M60: 'M249', VZ61: 'Uzi' }, silahTemiz = w => { w = ESKI_SILAH[w] || w; return ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'Uzi', 'UMP', 'Kar98', 'M24', 'AWM', 'R870'].includes(w) ? w : 'M416'; }; // kalkan silahı seçmiş eski uygulama karşılığını alır
const kisiTemiz = (m, c) => { c.kisi = { n: adTemiz(m.n), ch: KAR55.karTemiz(m.ch, c.gid), eq: typeof m.eq === 'string' && /^[\w:;,.|=#-]{0,200}$/.test(m.eq) ? KDM.eqTemiz(m.eq, c.hesap?.prof, SOS.ozelMi(c.gid) || KAR55.kisisel(m.ch, c.gid)) : '', w: silahTemiz(m.w), lv: c.hesap?.prof?.level || 1, ds: KDM.kodTemiz(m.ds, c.hesap?.prof, SOS.ozelMi(c.gid)), kd: KDM.rutbe(c.hesap?.prof), kl: AJ.kart(c.gid), pc: m.pc ? 1 : 0, ul: c.hesap?.ulke || '' }; };
// Tek bir bozuk paket ya da beklenmeyen hata bütün maçları düşürmesin: yalnız o bağlantı etkilenir, hata kayda geçer.
const hataYaz = (() => { let n = 0, t = 0; return (ad, e) => { const s = Date.now(); if (s - t > 60000) { t = s; n = 0; } if (++n <= 10) console.error(new Date().toISOString(), ad, e?.stack || e); }; })();
process.on('uncaughtException', e => { if (e?.code === 'EADDRINUSE' || e?.code === 'EACCES') { console.error(e.code); process.exit(98); } hataYaz('yakalanmamış hata', e); });
process.on('unhandledRejection', e => hataYaz('yakalanmamış söz', e));
wss.on('error', e => { if (e?.code === 'EADDRINUSE' && globalThis.__devir) return; if (e?.code === 'EADDRINUSE' || e?.code === 'EACCES') { console.error(e.code); process.exit(98); } hataYaz('ws sunucusu', e); });
const giriss = new Map(), GIRIS_EN = +process.env.GIRIS_EN || 100; // adres başına kimliğini henüz bildirmemiş bağlantı sayısı
function sikayetDon() { const f = path.join(DATA, 'sikayet.jsonl'); try { if (fs.statSync(f).size > 5e6) fs.renameSync(f, f + '.1'); } catch {} } // şikâyet kaydı en çok 2 × 5 MB
wss.on('connection', (ws, req) => {
  ws.on('error', e => hataYaz('bağlantı', e?.code || e?.message)); // dinleyicisi olmayan 'error' olayı süreci kapatıyordu
  const c = { ws, ip: gercekIp(req), ag: ag64(gercekIp(req)), id: null, gid: null, sid: null, hesap: null, kisi: null, mac: null, birim: null, peer: crypto.randomBytes(8).toString('hex'), rooms: new Set(), pres: new Map(), taban: new Map(), subs: new Set(), aranan: new Set(), tokens: 120, last: Date.now(), kHak: 60, kT: Date.now() };
  let bekler = true; const gn = (giriss.get(c.ag) || 0) + 1; giriss.set(c.ag, gn); const birakt = () => { if (!bekler) return; bekler = false; const n = giriss.get(c.ag) - 1; if (n > 0) giriss.set(c.ag, n); else giriss.delete(c.ag); }; ws.on('close', birakt); if (gn > GIRIS_EN) return ws.terminate(); c.kk = req.headers.origin; if (KNT.kapali && !TEL.has(c.kk)) { send(c, { t: 'oturum_yok' }); return ws.close(4005); }
  const gec = setTimeout(() => { if (!c.gid) ws.close(4000); }, 10000); // kimliğini bildirmeyen bağlantı kapatılır
  ws.on('message', (raw, ikili) => { ws._sus = 0; if (DV.hal && c.gid) DV.al(c, raw, ikili); else if (DV.hal) ws.close(1012); else mesajAl(c, raw, ikili); });
  c.tamam = () => { clearTimeout(gec); birakt(); };
  ws.on('close', () => { clearTimeout(gec); if (!c.gid) return; if (DV.hal) DV.kapandi(c); else birak(c); });
});
// çok derin iç içe JSON maç iş parçacığına aktarılırken yığını taşırır, aynı anda gelen başka oyuncuların iletileri de kaybolurdu
function derinMi(b) { let d = 0, y = false; for (let i = 0; i < b.length; i++) { const k = b[i]; if (y) { if (k === 92) i++; else if (k === 34) y = false; } else if (k === 34) y = true; else if (k === 91 || k === 123) { if (++d > 40) return true; } else if (k === 93 || k === 125) d--; } return false; }
function mesajAl(c, raw, ikili) { try { const now = Date.now();
    if (ikili) { if (!c.gid || raw.length < 2) return;
      if (raw[0] === 2) { c.kHak = Math.min(60, c.kHak + (now - c.kT) * .045); c.kT = now; if (c.kHak < 1 || !c.birim) return; c.kHak--; return M.konum(c, raw, now); }
      if (raw[0] !== 1) return; c.sesHak = Math.min(60, (c.sesHak ?? 60) + (now - (c.sesT || now)) * .032); c.sesT = now; if (c.sesHak < 1 || raw.length < 20 || raw.length > 600) return; c.sesHak--; // LiveKit kurulu değilse takım sesi: yalnız aynı takıma aktarılır, kaydedilmez
      const pk = Buffer.concat([Buffer.from([1]), Buffer.from(c.gid), raw.subarray(1)]), A = c.birim ? M.takimi(c) : [...(parti(c) || [])]; for (const o of A) if (o && o !== c && o.ws.readyState === 1 && o.ws.bufferedAmount < 65536) o.ws.send(pk, { binary: true }); return; }
    c.tokens = Math.min(120, c.tokens + (now - c.last) * .06); c.last = now; if (c.tokens < 1) return; c.tokens -= 1 + (raw.length >> 13); // büyük paket hız hakkından büyüklüğü kadar yer
    if (raw.length > 2000 && derinMi(raw)) return; let m; try { m = JSON.parse(raw); } catch { return; } if (!m || typeof m !== 'object') return;
    if (m.t === 'hello') { if (c.gid) return; if (!(m.v >= 8)) { /* 8: deniz yok, harita sınırı (64); 7: karargâh ve yeni arazi, havan/obüs/gemi iletileri, yeni atış hızları, silahsız atlayış (55) */ send(c, { t: 'eski_surum' }); return c.ws.close(4004); } const q = H.bak(m.et); if (!q) { send(c, { t: 'oturum_yok' }); return c.ws.close(4003); } if (KNT.kapali && !q.a.oturum.find(o => o.s === q.sid)?.ck) { send(c, { t: 'eski_surum' }); return c.ws.close(4004); }
      c.tamam?.(); const e = acik.get(q.a.gid); if (e) { send(e, { t: 'baska' }); birak(e, true); e.ws.close(4001); } c.gid = q.a.gid; c.id = q.a.uid; c.hesap = q.a; c.sid = q.sid; { const u = ulke(c.ip); if (u && !q.a.ulke) { q.a.ulke = u; H.kirli.add(q.a); } } /* ilk bayrak: hesabın ilk bağlandığı ülke (ulke.js); sonra yalnız oyuncu değiştirir ('bayrak') */ kisiTemiz({ n: q.a.prof?.name || q.a.ad, ...m.kisi }, c); acik.set(c.gid, c); const s = M.bul(c.gid);
      send(c, { t: 'welcome', id: c.id, gid: c.gid, peer: c.peer, acct: { ...H.ozet(q.a), ...(SOS.ozelMi(q.a.gid) ? { ozel: 1 } : {}), ...(SOS.yonetici(q.a.gid) ? { yon: 1 } : SOS.yetkili(q.a.gid) ? { yet: 1 } : {}), sans: SANS.girdi(q.a), sz: RK.s.no, ul: q.a.ulke || '' }, s: now, mac: s ? { mi: s.id, mod: s.mod, hr: s.hr, faz: s.faz } : null }); for (const g of ilgililer(c)) tazele(acik.get(g)); tazele(c); AJ.gorundu(c.gid); kopDon(c.gid); ODA.baglandi(c); return; }
    if (!c.gid) return; const ack = (ok, code, msg, data) => (typeof m.id === 'number' || typeof m.id === 'string' && m.id.length < 65) && m.id && send(c, { t: 'ack', id: m.id, ok, code, msg, data });
    switch (m.t) {
      case 'm': { if ((c.birim || c.sey) && typeof m.k === 'string' && raw.length < 16384) M.mesaj(c, m, now); return; }
      case 'ping': { if (Number.isFinite(m.c)) send(c, { t: 'pong', c: m.c, s: now }); return; } // MS göstergesi
      case 'mac': { if (m.is === 'iptal') { const p = parti(c); for (const o of p && p.lider === c.gid ? p : [c]) if (!o.mac) M.cik(o); return ack(true); } if (m.is === 'bagla') { return void M.bagla(c).then(ok => ok ? ack(true) : ack(false, 'yok', 'Maç sona ermiş')); } if (m.is === 'birak') { return void M.bagla(c, 1).then(() => ack(true)); }
        // arkadaşının süren maçını izleme: iki taraf da birbirini eklemiş olmalı
        if (m.is === 'seyret') { const g = String(m.g || ''); if (!GID.test(g) || c.mac) return ack(false, 'macta', 'Zaten maçtasın'); const yk = BLD.bakar(c.gid); /* yönetici ve yetkili arkadaşlık aranmadan izler */ if (!yk && !SOS.C.arkadas(c.gid, g)) return ack(false, 'arkadas', 'Yalnız arkadaşlarının maçını izleyebilirsin'); if (ODA.oda(c.gid)) return ack(false, 'oda', 'Önce odadan ayrıl'); return void M.seyret(c, g).then(r => r === 1 ? ack(true) : ack(false, 'yok', r === 2 ? 'Maçı henüz başlamadı, birazdan yeniden dene' : yk ? 'Oyuncu şu an maçta değil' : 'Arkadaşın şu an maçta değil')); }
        if (m.is !== 'ara') return; if (typeof m.mod !== 'string') return ack(false, 'mod', 'Geçersiz maç türü'); if (ODA.oda(c.gid)) return ack(false, 'oda', 'Bir odadasın. Eşleştirme için önce odadan ayrıl'); if (c.mac) return ack(false, 'macta', 'Zaten maçtasın'); const P = parti(c), L = P ? [...P] : [c], boy = m.hr === 'arena' || m.hr === 'ambar' ? 4 : { tekli: 1, ikili: 2, manga: 4, tekli1: 1, ikili1: 2, manga1: 4 }[m.mod]; if (!boy) return ack(false, 'mod', 'Geçersiz maç türü'); if (P && P.lider !== c.gid) return ack(false, 'lider', 'Maçı takım lideri başlatır'); if (L.length > boy) return ack(false, 'boy', `Takımın ${L.length} kişi: bu maç türü en çok ${boy} kişilik`); { const o = L.find(o => o !== c && o.sey); if (o) return ack(false, 'izliyor', `${o.kisi.n} şu an bir maç izliyor`); } if (L.some(o => o.mac)) return ack(false, 'macta', 'Takım arkadaşın hâlâ maçta'); { const o = L.find(o => ODA.oda(o.gid)); if (o) return ack(false, 'oda', `${o.kisi.n} şu an bir odada`); } const h = L.find(o => o !== c && !o.pres.get([...c.rooms][0])?.hz); if (h && !m.zorla) return ack(false, 'hazir', `${h.kisi.n} hazır değil`);
        return void Promise.all(L.map(o => M.terk(o.gid))).then(() => ack(M.gir(L, m.mod, !!m.doldur, m.hr === 'arena' || m.hr === 'ambar' || m.hr === 'ada' ? m.hr : 'canakkale'))); }
      case 'olc': { const h = c.ws._hat; m.hat = h?.length ? Math.min(...h) : undefined; m.hatO = h?.length ? [...h].sort((a, b) => a - b)[h.length >> 1] : undefined; OLC.al(c.gid, m); return; } // telefondan akıcılık ölçümü → olcum.js
      case 'oda': return ODA.mesaj(c, m, ack); // özel odalar → oda.js
      case 'yz': return SOS.mesaj(c, m, ack); // yazışma, engelleme, son oynananlar, liderlik devri → sosyal.js
      case 'rk': return RK.mesaj(c, m, ack); // rütbe, sezon, sıralama, çerçeve seçimi → rank.js
      case 'sl': return SLN.mesaj(c, m, ack); // profil salonu: beğeni, hediye, görünürlük, vitrin → salon.js
      case 'sa': return SANS.mesaj(c, m, ack); // şans sandığı → sans.js (bakiye ve çekiliş yalnız orada)
      case 'aj': return AJ.mesaj(c, m, ack); // ajanslar → ajans.js (yetki orada denetlenir)
      case 'uc': return UCP.mesaj(c, m, ack); // UC paketleri: talep, yönetici onayı, satın alma bonusu → uc.js
      case 'bil': return BLD.mesaj(c, m, ack); // oyuncu bildirme, bildirim ve ban listesi → bildir.js (yetki orada denetlenir)
      case 'yon': return YON.mesaj(c, m, ack); // ban ve eşya gönderme → yonet.js (yetki orada denetlenir)
      case 'kisi': { kisiTemiz(m, c); ODA.degisti(c.gid); return; }
      case 'bayrak': { if (!bayrakMi(m.k)) return ack(false, 'gecersiz', 'Bu bayrak seçilemez'); if (H.dolu('by' + c.gid, 20, 60000)) return ack(false, 'hiz', 'Çok hızlı değiştirdin, biraz bekle'); H.art('by' + c.gid, 60000); const a = c.hesap; if (a.ulke !== m.k) { a.ulke = m.k; a.t = now; H.kirli.add(a); if (c.kisi) c.kisi.ul = m.k; ODA.degisti(c.gid); for (const g of ilgililer(c)) tazele(acik.get(g)); tazele(c); } return ack(true, null, null, { ul: m.k }); }
      case 'ses': return ack(true, null, null, sesOdalari(c));
      case 'sikayet': { if (typeof m.gid !== 'string' || !GID.test(m.gid) || !H.gid.has(m.gid) || H.dolu('sk' + c.gid, 10, 3600000)) return ack(false, 'sinir', 'Şikâyet gönderilemedi'); H.art('sk' + c.gid, 3600000); sikayetDon(); fs.appendFile(path.join(DATA, 'sikayet.jsonl'), JSON.stringify({ t: now, kim: c.gid, gid: m.gid, neden: String(m.neden || '').replace(ADT, '').slice(0, 120), mac: c.mac?.id || null }) + '\n', () => {}); return ack(true); }
      case 'ara': { const r = H.ara(m.q); if (!r || r.gid === c.gid || SOS.engelli(r.gid, c.gid)) return ack(false, 'yok', r?.gid === c.gid ? 'Bu senin ID\'n' : 'Oyuncu bulunamadı'); c.aranan.add(r.gid); if (c.aranan.size > 12) c.aranan.delete([...c.aranan][0]); if (!kart.has(r.gid)) { const a = H.gid.get(r.gid); players[a.uid] = { gid: r.gid, n: adTemiz(r.n), lv: r.lv, kd: r.kd, cr: r.cr, fr: [], rd: [], inv: [], sq: null, nt: 0, t: now }; kart.set(r.gid, a.uid); savePlayers(); } tazele(c); return ack(true, null, null, { ...r, on: acik.has(r.gid) }); }
      case 'pres': { const name = typeof m.room === 'string' ? m.room : '', d = m.data; if (!d || typeof d !== 'object' || (name && !c.rooms.has(name)) || JSON.stringify(d).length > 4096) return; if (name) { if (d.u && typeof d.u === 'object') { d.u.ds = c.kisi.ds; d.u.kd = c.kisi.kd; d.u.kl = c.kisi.kl; d.u.ul = c.kisi.ul; d.u.gid = c.gid; d.u.n = adTemiz(d.u.n); d.u.lv = c.hesap.prof?.level || 1; for (const k of ['ch', 'w', 'hr', 'md']) if (k in d.u && (typeof d.u[k] !== 'string' || !/^\w{0,20}$/.test(d.u[k]) || d.u[k] in Object.prototype)) delete d.u[k]; if ('ch' in d.u) d.u.ch = KAR55.karTemiz(d.u.ch, c.gid); /* 'constructor' gibi adlar arkadaşın telefonunda listelerde bulunup hata verdirmesin */ if ('eq' in d.u) d.u.eq = typeof d.u.eq === 'string' && /^[\w:;,.|=#-]{0,200}$/.test(d.u.eq) ? KDM.eqTemiz(d.u.eq, c.hesap.prof, SOS.ozelMi(c.gid) || KAR55.kisisel(d.u.ch, c.gid)) : ''; } c.pres.set(name, d); return scheduleBroadcast(name); } if (!d.sc || typeof d.sc !== 'object') return; { const P = parti(c); if (P?.atilan?.size && P.lider === c.gid) { const e = c.pres.get('')?.sc.inv || []; for (const g of gidler(d.sc.inv, 8)) if (!e.includes(g)) P.atilan.delete(g); } } c.pres.set('', { sc: { gid: c.gid, n: adTemiz(d.sc.n), lv: c.hesap.prof?.level || 1, ...kadCer(c.gid), pc: d.sc.pc ? 1 : 0, fr: gidler(d.sc.fr, 60), rd: gidler(d.sc.rd, 60), inv: gidler(d.sc.inv, 8), sq: /^[a-z0-9]{8}$/.test(d.sc.sq || '') ? d.sc.sq : null, st: d.sc.st === 'mac' ? 'mac' : 'lobi' } }); for (const g of ilgililer(c)) tazele(acik.get(g)); return; }
      case 'join': { if (typeof m.room !== 'string' || !ROOM_RE.test(m.room)) return; for (const n of [...c.rooms]) if (n !== m.room) roomLeave(c, n); { const at = !!rooms.get(m.room)?.atilan?.has(c.gid); if (at || !roomJoin(c, m.room)) { send(c, { t: 'yz', k: 'girilmedi', oda: m.room.slice(6), neden: at ? 'atildi' : 'dolu' }); send(c, { t: 'peers', room: m.room, peers: [], dolu: 1 }); } else { const r = parti(c); if (r?.lider) send(c, { t: 'yz', k: 'lider', g: r.lider, sus: 1 }); } } return; }
      case 'leave': { if (typeof m.room === 'string' && m.room) roomLeave(c, m.room); return; }
      case 'set': { if (m.path !== 'oyuncular/' + c.id || !m.data || typeof m.data !== 'object') return ack(false, 'invalid_argument', 'yalnızca kendi kaydın'); kartYaz(c, m.data); return ack(true); }
      case 'sub': { if (m.coll !== 'oyuncular' || !Number.isFinite(m.id) || c.subs.size >= 4) return; c.subs.add(m.id); return tazele(c); }
      case 'unsub': { c.subs.delete(m.id); return; }
      case 'psave': return H.profYaz(c.hesap, m.prof) ? ack(true) : ack(false, 'invalid_argument', 'Kayıt çok büyük');
    }
  } catch (e) { hataYaz('mesaj', e); } }
function birak(c, yerine) { if (c.gitti) return; c.gitti = true; const L = ilgililer(c); M.kopan(c); c.mac = c.birim = null; for (const n of [...c.rooms]) roomLeave(c, n, true); if (acik.get(c.gid) === c) acik.delete(c.gid); clearTimeout(c.tzT); if (!yerine) { ODA.koptu(c.gid); for (const g of L) tazele(acik.get(g)); AJ.gorundu(c.gid); } }
const hb = setInterval(() => { if (KNT.kapali) for (const c of acik.values()) if (!c.mac && !c.sey && !TEL.has(c.kk)) { send(c, { t: 'oturum_yok' }); c.ws.close(4005); } /* tarayıcı kapatıldı: süren maç bitince o bağlantı da kapanır */ wss.clients.forEach(ws => { if ((ws._sus = (ws._sus || 0) + 1) > 3 || ws.bufferedAmount > SISKIN) return ws.terminate(); if (ws.readyState === 1) ws.ping(String(Date.now())); }); }, 15000); // 45 sn hiç ses gelmezse ölü sayılır
wss.on('connection', ws => ws.on('pong', d => { ws._sus = 0; const s = Date.now() - +String(d); if (s >= 0 && s < 20000) { (ws._hat ||= []).push(s); if (ws._hat.length > 6) ws._hat.shift(); } })); // ağ katmanının yanıtı: oyunun kendi işi karışmadan hattın gerçek gidiş-dönüş süresi
const acildi = () => { gunluk(`SON CEPHE sunucusu: http://${HOST}:${PORT}  (web: ${WEB}, ses: ${LK?.acik ? 'LiveKit' : 'aktarma'})`); if (process.env.KOK === '1') { DV.dinle(); process.send?.('acildi'); } };
if (globalThis.__devir) devral(globalThis.__devir); else M.W[0].hazir.then(() => server.listen(PORT, HOST, acildi));

// ---------------------------------------------------------------- kesintisiz güncelleme (devir.js): eski süreç durumunu yazar ve verir, yenisi alır
function hepsiniYaz() { clearTimeout(saveT); saveT = null; H.yaz(true); SOS.yaz(true); AJ.yaz(true); const t = PLAYERS_FILE + '.simdi'; fs.writeFileSync(t, JSON.stringify(players), { mode: 0o600 }); fs.renameSync(t, PLAYERS_FILE); }
let kilitAc = null;
async function devirDurum() { clearInterval(H.zar); for (let i = 0; i < 100 && H.yolda.size; i++) await new Promise(r => setTimeout(r, 20)); hepsiniYaz(); await new Promise(r => setTimeout(r, 30)); hepsiniYaz(); kilitAc = require('./devir.js').yazmaKilidi(DATA);
  return { C: [...acik.values()].filter(c => c.ws.readyState === 1).map(c => ({ ip: c.ip, gid: c.gid, sid: c.sid, kk: c.kk, kisi: c.kisi, peer: c.peer, rooms: [...c.rooms], pres: [...c.pres], subs: [...c.subs], aranan: [...c.aranan], cid: c.cid, mac: c.mac ? { ...c.mac } : null, tk: c.birim?.tk, no: (c.isci || c.sey)?.no, sey: c.sey ? c.sNo : undefined, ajV: c.ajV, hat: c.ws._hat })),
    R: [...rooms].map(([n, r]) => ({ n, lider: r.lider, atilan: [...r.atilan || []], donus: r.donus || null, kopuk: [...r.kopuk?.keys() || []] })), O: [...ODA.L.values()].map(r => ({ ...r, z: null, u: [...r.u].map(([g, u]) => [g, { ...u, kopT: null }]) })), M: M.devirDurum() }; }
function devirBosalt() { for (const c of acik.values()) clearTimeout(c.tzT); acik.clear(); rooms.clear(); ODA.L.clear(); ODA.uye.clear(); RK.kapat(); M.sira = []; }
function devirGeri() { kilitAc?.(); kilitAc = null; for (const a of H.gid.values()) H.kirli.add(a); H.zar = setInterval(() => H.yaz(), 1000); H.zar.unref(); hepsiniYaz(); }
function devral({ durum: D, K }) { const { SanalWs, KopruIsci } = require('./devir.js'), P = new Map(), now = Date.now();
  for (const q of D.C) { const ws = new SanalWs(K, q.peer, q.hat), a = H.gid.get(q.gid); if (!a) { ws.close(4003); continue; } const c = { ws, ip: q.ip, id: a.uid, gid: q.gid, sid: q.sid, kk: q.kk, hesap: a, kisi: q.kisi, mac: null, birim: null, peer: q.peer, rooms: new Set(q.rooms), pres: new Map(q.pres), taban: new Map(), subs: new Set(q.subs), aranan: new Set(q.aranan), tokens: 120, last: now, kHak: 60, kT: now, cid: q.cid, ajV: q.ajV }; P.set(q.peer, c); acik.set(c.gid, c); }
  for (const q of D.R) { const r = new Set([...P.values()].filter(c => c.rooms.has(q.n))); if (!r.size) continue; r.lider = q.lider; if (q.atilan.length) r.atilan = new Set(q.atilan); r.donus = q.donus; for (const g of q.kopuk) { const o = {}; (r.kopuk ||= new Map()).set(g, o); setTimeout(() => kopSil(r, g, o), 180000).unref(); } rooms.set(q.n, r); }
  for (const c of P.values()) for (const n of [...c.rooms]) if (!rooms.has(n)) c.rooms.delete(n);
  const N = M.devral(D.M, K, KopruIsci, p => P.get(p)); for (const q of D.C) { const c = P.get(q.peer); if (c) klanYaz(c.gid); const w = (q.mac || q.sey) && N.get(q.no); if (!c || !w) continue; if (q.sey) { c.sey = w; c.sNo = q.sey; M.bag.set(c.cid, c); continue; } c.mac = q.mac; c.birim = { tk: q.tk }; c.isci = w; M.bag.set(c.cid, c); }
  for (const q of D.O) { const r = { ...q, z: null, bas: 0, u: new Map(q.u) }; ODA.L.set(r.no, r); for (const g of r.u.keys()) ODA.uye.set(g, r.no); } for (const g of ODA.uye.keys()) if (!acik.has(g)) ODA.koptu(g);
  const gitti = c => { c.ws.readyState = 3; P.delete(c.peer); birak(c); }; K.bitti = () => { for (const c of [...P.values()]) gitti(c); };
  K.baslat(m => { const c = m.p && P.get(m.p); switch (m.k) { case 'c': if (!c) return; if (m.h) c.ws._hat = m.h; { const b = Buffer.from(m.v.buffer, m.v.byteOffset, m.v.byteLength); if (DV.hal) DV.al(c, b, !!m.i); else mesajAl(c, b, !!m.i); } return; case 'kapandi': if (!c) return; if (DV.hal) { c.ws.readyState = 3; P.delete(c.peer); DV.kapandi(c); } else gitti(c); return; case 'tb': if (c) c.ws.bufferedAmount = m.n; return; case 'w': K.isci.get(m.no)?.emit('message', m.L); return; case 'ex': K.isci.get(m.no)?.emit('exit', 1); return; } });
  const dinle = n => { server.once('error', e => { if (e.code === 'EADDRINUSE' && n < 100) setTimeout(() => dinle(n + 1), 50); else { console.error(e); process.exit(8); } }); server.listen(PORT, HOST, () => { server.removeAllListeners('error'); server.on('error', e => hataYaz('sunucu', e)); K.yaz({ k: 'acildi' }); for (const n of rooms.keys()) scheduleBroadcast(n); for (const c of P.values()) tazele(c); gunluk(`güncelleme: ${P.size} bağlantı ve ${M.mac.size} maç devralındı`); acildi(); }); }; dinle(0); }

if (process.env.YEDEK_DIR) require('./yedek.js').zamanla(path.resolve(process.env.YEDEK_DIR), DATA); // systemd olmayan kurulum: günlük yedek (systemd'de soncephe-yedek.timer)
// gece 00.00 (Türkiye): son oynananlar ve ajans sohbetleri sıfırlanır
(function gece() { const n = Date.now(), k = 86400000 - (n + 10800000) % 86400000 + 500; setTimeout(() => { try { SOS.gunSil(); AJ.gece(); } catch (e) { console.error('gece sıfırlama', e.message); } gece(); }, k).unref(); })();
process.on('SIGTERM', () => { clearInterval(hb); if (DV.hal !== 2) try { hepsiniYaz(); } catch (e) { console.error(e); } if (DV.yol) try { fs.unlinkSync(DV.yol); } catch {} process.exit(0); });
process.on('SIGINT', () => process.emit('SIGTERM'));
