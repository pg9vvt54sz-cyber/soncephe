// SON CEPHE – kesintisiz güncelleme: yeni sürüm açılırken oyuncuların bağlantısı kopmaz, süren maçlar eski süreçte biter.
//   kok.js (hizmetin ana işlemi) SIGHUP alınca yeni server.js'i açar → yeni süreç eskisinden durumu ister (bu dosya) → eski süreç kapıyı bırakır ve
//   elindeki bağlantıları yenisine aktarır (röle). Maç trafiği eski süreçte kalır, lobi/hesap/sohbet iletileri yeni sürece gider. Eski süreç boşalınca kapanır.
// Yerel soket yalnız oyunun kendi kullanıcısının okuyabildiği veri klasöründedir.
'use strict';
const net = require('net'), fs = require('fs'), path = require('path'), http = require('http'), { EventEmitter } = require('events'), { kanal } = require('./uzak.js');
const BEKLE = 15000;

// ---------------------------------------------------------------- yeni süreç
class SanalWs { constructor(K, p, hat) { this.K = K; this.p = p; this.readyState = 1; this.bufferedAmount = 0; this._hat = hat; }
  send(v) { if (this.readyState === 1) this.K.yaz({ k: 'g', p: this.p, v: typeof v === 'string' ? v : new Uint8Array(v) }); }
  close(kod) { if (this.readyState === 1) { this.readyState = 2; this.K.yaz({ k: 'kp', p: this.p, kod: kod || 1000 }); } }
  terminate() { this.close(0); } ping() {} on() {} }
class KopruIsci extends EventEmitter { constructor(K, no) { super(); this.K = K; this.no = no; this.threadId = 0; K.isci.set(no, this); } postMessage(L) { this.K.yaz({ k: 'iw', no: this.no, L }); } terminate() {} }
// eski sürece bağlanır, durumunu alır. Dönen: { durum, K }
function iste(yol) { return new Promise((ok, hata) => { const s = net.connect(yol), z = setTimeout(() => { s.destroy(); hata(new Error('eski süreç yanıt vermedi')); }, BEKLE); const K = { isci: new Map(), al: null, bitti: null, bek: [], yaz: null }; K.yaz = kanal(s, m => { if (m.k === 'durum') { clearTimeout(z); ok({ durum: m.d, K }); } else if (K.al) K.al(m); else K.bek.push(m); });
  K.baslat = al => { K.al = al; for (const m of K.bek.splice(0)) al(m); }; s.on('error', e => { clearTimeout(z); hata(e); }); s.on('close', () => { clearTimeout(z); hata(new Error('eski süreç kapandı')); for (const w of K.isci.values()) w.emit('exit', 0); K.kapali = true; K.bitti?.(); }); K.yaz({ k: 'devral' }); }); }

// ---------------------------------------------------------------- eski süreç
// C: veri, port, server, wss, M, durum() → her şeyi diske yazıp aktarılacak durumu verir, bosalt() → yerel listeleri boşaltır, geriAl() → devir olmadı, baglantilar() → [c], mesajAl(c, raw, ikili), birak(c), gunluk
class Devir {
  constructor(C) { this.C = C; this.hal = 0; this.sira = []; this.byP = new Map(); this.sayac = 0; this.api = 0; this.http0 = []; } // hal: 0 normal, 1 donduruldu, 2 röle
  dinle() { const f = this.yol = path.join(this.C.veri, `devir-${process.pid}.sock`); try { for (const q of fs.readdirSync(this.C.veri)) { const m = /^devir-(\d+)\.sock$/.exec(q); if (m) try { process.kill(+m[1], 0); if (+m[1] === process.pid) throw 0; } catch { fs.unlinkSync(path.join(this.C.veri, q)); } } } catch {}
    this.sv = net.createServer(s => { s.on('error', () => {}); let yaz = null; yaz = kanal(s, m => { if (m.k === 'devral' && !this.hal) return void this.devret(s, yaz).catch(e => { console.error('devir', e); this.vazgec(s); }); if (this.s === s) this.gelen(m); }); s.on('close', () => { if (this.s === s) this.koptu(); }); }); this.sv.on('error', e => console.error('devir soketi', e.message)); this.sv.listen(f, () => { try { fs.chmodSync(f, 0o600); } catch {} }); this.sv.unref(); }
  async devret(s, yaz) { const { C } = this, T0 = Date.now(); this.hal = 1; this.s = s; this.yaz = yaz; C.server.close(); C.server.closeIdleConnections?.();
    await Promise.race([C.M.zincir, new Promise(r => setTimeout(r, 5000))]); for (let i = 0; i < 60 && this.api > 0; i++) await new Promise(r => setTimeout(r, 50)); await new Promise(r => setImmediate(() => setImmediate(r)));
    C.M.devir = { bek: [] }; const d = await C.durum(); if (this.s !== s) return; this.z = setTimeout(() => this.vazgec(s), BEKLE); this.T0 = T0; yaz({ k: 'durum', d }); }
  vazgec(s) { if (this.hal !== 1) return; clearTimeout(this.z); this.s = null; s?.destroy(); const { C } = this, L = this.sira.splice(0), B = C.M.devir?.bek || []; C.M.devir = null; this.hal = 0; C.geriAl(); for (const [w, q] of B) C.M.al(w, q); const dinle = n => { C.server.once('error', e => { if (e.code === 'EADDRINUSE' && n < 100) setTimeout(() => dinle(n + 1), 100); }); C.server.listen(C.port, C.host); }; dinle(0); for (const q of L) if (q[1] === null) C.birak(q[0]); else C.mesajAl(...q); for (const f of this.http0.splice(0)) f(); C.gunluk('güncelleme devri olmadı: bu sürüm çalışmayı sürdürüyor'); }
  koptu() { if (this.hal === 1) return this.vazgec(this.s); this.C.gunluk('yeni süreç kapandı: röle bitiyor'); for (const ws of this.C.wss.clients) ws.close(1012); setTimeout(() => process.exit(0), 500); }
  gelen(m) { const c = m.p && this.byP.get(m.p); switch (m.k) {
    case 'acildi': return this.roleyeGec();
    case 'g': if (c?.ws.readyState === 1) { if (c.ws.bufferedAmount > 4 << 20) c.ws.terminate(); else if (typeof m.v === 'string') c.ws.send(m.v); else c.ws.send(m.v, { binary: true, compress: false }); const b = c.ws.bufferedAmount; if (b > 32768 || c._tb) { c._tb = b > 32768; this.yaz({ k: 'tb', p: m.p, n: b }); } } return;
    case 'kp': if (c) m.kod ? c.ws.close(m.kod) : c.ws.terminate(); return;
    case 'iw': { const w = this.C.M.W.find(w => w.no === m.no); if (w && !w.bozuk) for (const q of m.L) w.at(...q); return; } } }
  roleyeGec() { if (this.hal !== 1) return; clearTimeout(this.z); this.hal = 2; const { C } = this; for (const c of C.baglantilar()) this.byP.set(c.peer, c); C.bosalt(); const B = C.M.devir.bek; C.M.devir = this; for (const [w, q] of B) C.M.al(w, q); for (const q of this.sira.splice(0)) if (q[1] === null) this.kapandi(q[0]); else this.al(...q); for (const f of this.http0.splice(0)) f(); this.sv.close(); try { fs.unlinkSync(this.yol); } catch {}
    C.gunluk(`güncelleme: yeni süreç devraldı (${Date.now() - this.T0} ms); burada ${this.byP.size} bağlantı ve ${C.M.mac.size} maç sürüyor`); setInterval(() => { if (!this.byP.size && !C.M.W.some(w => w.mac.size)) { C.gunluk('eski süreç boşaldı, kapanıyor'); process.exit(0); } }, 2000); }
  // oyuncudan gelen: maç iletileri burada kalan işçiye, ötekiler yeni sürece
  al(c, raw, ikili) { if (this.hal === 1) { if (c.isci && ikili && raw[0] === 2) return this.C.mesajAl(c, raw, ikili); if (this.sira.length < 20000) this.sira.push([c, raw, ikili]); return; }
    if (c.isci) { if (ikili ? raw[0] === 2 : /^\{"t":"(m|ping)"/.test(raw.subarray(0, 12).toString('latin1'))) return this.C.mesajAl(c, raw, ikili); }
    this.yaz({ k: 'c', p: c.peer, i: ikili ? 1 : 0, v: new Uint8Array(raw), h: c.ws._hat }); }
  kapandi(c) { if (this.hal === 1) return this.sira.push([c, null]); this.byP.delete(c.peer); this.yaz({ k: 'kapandi', p: c.peer }); }
  // işçiden gelen: burada bağlı oyuncunun maç paketi doğrudan gider, gerisi yeni sürece
  isciden(w, L) { const B = this.C.M.bag, G = []; for (const q of L) switch (q[0]) {
    case 0: { const D = []; for (const id of q[1]) { const c = B.get(id); if (!c) D.push(id); else if (c.ws.readyState === 1) { if (c.ws.bufferedAmount > 4 << 20) c.ws.terminate(); else c.ws.send(q[2]); } } if (D.length) G.push([0, D, q[2]]); break; }
    case 1: { const c = B.get(q[1]); if (!c) { G.push(q); break; } if (c.ws.readyState !== 1) break; c.ws.send(q[2], { binary: true, compress: false }); const b = c.ws.bufferedAmount; if (b > 40000 || w.kisma.has(q[1])) { w.at('tampon', q[1], b); if (b > 40000) w.kisma.add(q[1]); else w.kisma.delete(q[1]); } break; }
    case 3: { const c = B.get(q[1]); if (c && !q[2]) { c.mac = c.birim = c.isci = null; B.delete(q[1]); } G.push(q); break; }
    case 5: w.mac.delete(q[1]); this.C.M.mac.delete(q[1]); if (!w.mac.size) w.bosT = Date.now(); G.push(q); break;
    case 7: w.o = q[1]; G.push(q); break;
    default: G.push(q); } if (G.length) this.yaz({ k: 'w', no: w.no, L: G }); }
  isciBitti(w) { for (const [id, c] of this.C.M.bag) if (c.isci === w) { this.C.M.bag.delete(id); c.mac = c.birim = c.isci = null; } this.yaz({ k: 'ex', no: w.no }); }
  // Caddy'nin açık tuttuğu eski HTTP bağlantısından gelen istek yeni sürece aktarılır. true: burada halledildi
  http(req, res) { if (!this.hal) return false; const git = () => { if (!this.hal) return this.C.istek(req, res); const h = { ...req.headers, connection: 'close' }; if (!h['x-forwarded-for']) h['x-forwarded-for'] = String(req.socket.remoteAddress || ''); const q = http.request({ host: '127.0.0.1', port: this.C.port, method: req.method, path: req.url, headers: h }, r => { res.writeHead(r.statusCode, { ...r.headers, connection: 'close' }); r.pipe(res); }); q.on('error', () => { if (!res.headersSent) res.writeHead(503); res.end(); }); req.pipe(q); }; if (this.hal === 1) this.http0.push(git); else git(); return true; }
}
// devirden sonra eski süreç oyuncu verisine hiçbir şey yazmaz (veri artık yeni sürecindir)
function yazmaKilidi(veri) { const kok = path.resolve(veri) + path.sep, A = {}, bu = p => path.resolve(String(p)).startsWith(kok); for (const k of ['writeFile', 'rename', 'appendFile']) { A[k] = fs[k]; fs[k] = (p, ...a) => bu(p) ? void process.nextTick(a.at(-1), null) : A[k](p, ...a); A[k + 'Sync'] = fs[k + 'Sync']; fs[k + 'Sync'] = (p, ...a) => bu(p) ? undefined : A[k + 'Sync'](p, ...a); const e = fs.promises[k]; A['p' + k] = e; fs.promises[k] = async (p, ...a) => bu(p) ? undefined : e.call(fs.promises, p, ...a); }
  return () => { for (const k of ['writeFile', 'rename', 'appendFile']) { fs[k] = A[k]; fs[k + 'Sync'] = A[k + 'Sync']; fs.promises[k] = A['p' + k]; } }; }
module.exports = { iste, Devir, SanalWs, KopruIsci, yazmaKilidi };
