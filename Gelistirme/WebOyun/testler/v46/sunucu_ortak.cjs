// SON CEPHE sunucu denemeleri – ortak yardımcılar. Sunucuyu geçici veri klasörüyle, yalnız 127.0.0.1'de açar.
// K = denenecek sunucu klasörü (varsayılan: V/sunucu; S/v34/sunucu_once = değişiklikten önceki hâl)
'use strict';
const { spawn } = require('child_process'), fs = require('fs'), path = require('path'), http = require('http');
const S = '/tmp/claude-0/s/063057783081/scratchpad/v34', K = path.resolve(process.env.K || '/tmp/claude-0/s/063057783081/scratchpad/v46/sunucu'), WebSocket = require('/tmp/claude-0/s/063057783081/scratchpad/v46/sunucu/node_modules/ws');
const W = ms => new Promise(r => setTimeout(r, ms));
let gec = 0, kal = 0; const bak = (ad, ok, ek = '') => { ok ? gec++ : kal++; console.log(ok ? 'GEÇTİ' : 'KALDI', ad, ek); return ok; };
const web = () => { const d = S + '/web_kucuk'; fs.mkdirSync(d, { recursive: true }); if (!fs.existsSync(d + '/index.html')) fs.writeFileSync(d + '/index.html', '<!doctype html><title>x</title>'); return d; };
async function sunucu(port, env = {}, sec = {}) { const veri = sec.veri || fs.mkdtempSync(S + '/log/veri_'), gun = []; let P;
  const ac = async () => { P = spawn(process.execPath, [...(sec.node || []), K + '/' + (sec.giris || 'server.js')], { env: { PATH: process.env.PATH, PORT: port, HOST: '127.0.0.1', DATA_DIR: veri, WEB_DIR: web(), KAYIT_SAAT: '1000000', ERISIM_SN: '36000', ...env }, stdio: ['ignore', 'pipe', 'pipe'] }); P.stdout.on('data', d => gun.push(String(d))); P.stderr.on('data', d => gun.push(String(d))); o.P = P; o.pid = P.pid; P.on('exit', (k, s) => { o.cikti = k ?? s; }); for (let i = 0; i < 150; i++) { await W(100); if (o.cikti != null) break; if (await o.saglik().catch(() => null)) return; } throw new Error('sunucu açılmadı: ' + gun.join('').slice(-1500)); };
  const o = { port, veri, gun, u: `http://127.0.0.1:${port}`, saglik: () => fetch(`http://127.0.0.1:${port}/saglik`, { signal: AbortSignal.timeout(4000) }).then(r => r.json()),
    kapat: async (temizle = true) => { if (o.cikti == null) { P.kill('SIGTERM'); for (let i = 0; i < 50 && o.cikti == null; i++) await W(100); if (o.cikti == null) P.kill('SIGKILL'); } if (temizle && !sec.veri) fs.rmSync(veri, { recursive: true, force: true }); }, ac: async () => { o.cikti = null; await ac(); },
    api: (ad, b, h = {}) => fetch(`http://127.0.0.1:${port}/api/${ad}`, { method: 'POST', headers: { 'Content-Type': 'application/json', ...h }, body: JSON.stringify({ uyg: 1, ...b }) }).then(async r => ({ kod: r.status, ...(await r.json().catch(() => ({}))) })) };
  await ac(); return o; }
let hn = 0; async function hesap(s, ad) { ad ||= 'T' + (++hn).toString(36) + '_' + Math.random().toString(36).slice(2, 7); const r = await s.api('kayit', { ad, sifre: 'sifre123', kosul: 1 }); if (r.kod !== 200) throw new Error('kayıt ' + JSON.stringify(r)); return { ad, gid: r.hesap.id, et: r.et, yt: r.yt }; }
// bağlı oyuncu: gelen iletiler o.L'de; bek(f): koşula uyan ilk ileti
function baglan(s, h, kisi = {}) { return new Promise((res, rej) => { const w = new WebSocket(`ws://127.0.0.1:${s.port}/ws`, { perMessageDeflate: false }), o = { w, h, L: [], n: 0, b: 0, tut: 400, m: v => w.readyState === 1 && w.send(typeof v === 'string' ? v : JSON.stringify(v)), rid: 0, dinle: new Set(),
    bek: (f, ms = 8000) => new Promise(r => { const e = o.L.find(f); if (e) return r(e); const z = setTimeout(() => { o.dinle.delete(q); r(null); }, ms), q = m => { if (f(m)) { clearTimeout(z); o.dinle.delete(q); r(m); } }; o.dinle.add(q); }), sor: (m, ms) => { const id = ++o.rid; o.m({ ...m, id }); return o.bek(q => q.t === 'ack' && q.id === id, ms); } };
    w.on('error', () => {}); w.on('open', () => o.m({ t: 'hello', v: 6, et: h.et, kisi: { n: h.ad, ch: 'Erkek', w: 'M416', ...kisi } })); w.on('close', k => { o.kapandi = k; rej(new Error('kapandı ' + k)); });
    w.on('message', (d, ikili) => { o.b += d.length; o.n++; if (ikili) { o.ikili?.(d); return; } let m; try { m = JSON.parse(d); } catch { return; } o.L.push(m); if (o.L.length > o.tut) o.L.shift(); for (const q of [...o.dinle]) q(m); o.al?.(m); if (m.t === 'welcome') res(o); }); }); }
const son = () => { console.log(`SONUÇ ${gec} geçti, ${kal} kaldı`); return kal ? 1 : 0; };
module.exports = { S, K, W, bak, son, sunucu, hesap, baglan, WebSocket, fs, path, http };
