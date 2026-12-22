// SON CEPHE – donma tanısı: takılan iş parçacığını durdurur, nerede ve hangi değerlerle takıldığını yazar, yalnız takılan işi keser.
'use strict';
const inspector = require('inspector'), fs = require('fs'), path = require('path');

// gönder(yöntem, değişkenler) → sonuç ve olay dinleyicisi veren bir kanal üzerinden çalışır (işçi: NodeWorker köprüsü, ana işlem: connectToMainThread)
async function incele(K) {
  const R = { yigin: [], iz: null }, U = new Map(); K.olay('Debugger.scriptParsed', p => U.set(p.scriptId, p.url)); await K.yolla('Debugger.enable'); await K.yolla('Runtime.enable');
  const P = new Promise(r => { K.olay('Debugger.paused', r); setTimeout(() => r(null), 3000); }); K.yolla('Debugger.pause'); const d = await P;
  if (d) { const F = d.callFrames.slice(0, 14); for (const [i, f] of F.entries()) { const y = { f: f.functionName || '(adsız)', yer: path.basename(f.url || U.get(f.location.scriptId) || '') + ':' + (f.location.lineNumber + 1) + ':' + (f.location.columnNumber + 1) };
      if (i < 5) { const o = f.scopeChain?.find(s => s.type === 'local')?.object?.objectId, q = o && await K.yolla('Runtime.getProperties', { objectId: o, ownProperties: true }); if (q?.result) y.d = Object.fromEntries(q.result.filter(v => v.value && ['number', 'string', 'boolean', 'undefined'].includes(v.value.type)).slice(0, 24).map(v => [v.name, String(v.value.unserializableValue ?? v.value.value).slice(0, 60)])); } R.yigin.push(y); }
    const e = await K.yolla('Debugger.evaluateOnCallFrame', { callFrameId: F[0].callFrameId, expression: 'JSON.stringify(globalThis.__scIz||null)', returnByValue: true }); try { R.iz = JSON.parse(e.result.value); } catch {} }
  return R; }
async function kes(K) { K.yolla('Runtime.terminateExecution'); K.yolla('Debugger.resume'); await new Promise(r => setTimeout(r, 300)); await K.yolla('Debugger.disable'); await K.yolla('Runtime.disable'); }

const kanal = (s, gonder) => { let no = 0; const bek = new Map(), ol = new Map(); return { al(m) { if (m.id) { bek.get(m.id)?.(m.result); bek.delete(m.id); } else ol.get(m.method)?.(m.params); }, olay: (a, f) => ol.set(a, f), yolla: (method, params = {}) => new Promise(r => { const i = ++no, z = setTimeout(() => { bek.delete(i); r(null); }, 2500); bek.set(i, v => { clearTimeout(z); r(v); }); gonder(i, method, params); }) }; };
// ana işlemden bir işçiye
async function isciAc(threadId) { const s = new inspector.Session(); s.connect(); let sid = null, K = null; s.on('NodeWorker.attachedToWorker', ({ params: p }) => { if (+/worker (\d+)/i.exec(p.workerInfo.title)?.[1] === threadId) sid = p.sessionId; });
  s.on('NodeWorker.receivedMessageFromWorker', ({ params: p }) => { if (p.sessionId === sid) K.al(JSON.parse(p.message)); }); await new Promise((r, j) => s.post('NodeWorker.enable', { waitForDebuggerOnStart: false }, e => e ? j(e) : r())); await new Promise(r => setTimeout(r, 60));
  K = kanal(s, (id, method, params) => s.post('NodeWorker.sendMessageToWorker', { sessionId: sid, message: JSON.stringify({ id, method, params }) }, () => {})); K.var = () => !!sid; K.kapat = () => { try { s.disconnect(); } catch {} }; return K; }
// bekçi parçacığından ana işleme
function anaAc() { const s = new inspector.Session(); s.connectToMainThread(); const K = kanal(s, (id, method, params) => s.post(method, params, (e, r) => K.al({ id, result: r || null }))); for (const o of ['Debugger.paused', 'Debugger.scriptParsed']) s.on(o, m => K.al(m)); K.kapat = () => { try { s.disconnect(); } catch {} }; return K; }

function yaz(DATA, ad, v) { const d = path.join(DATA, 'tani'); try { fs.mkdirSync(d, { recursive: true, mode: 0o700 }); const L = fs.readdirSync(d).sort(); for (const f of L.slice(0, Math.max(0, L.length - 39))) fs.unlinkSync(path.join(d, f)); const f = path.join(d, new Date().toISOString().replace(/[:.]/g, '-') + '_' + ad + '.json'); fs.writeFileSync(f, JSON.stringify({ zaman: new Date().toISOString(), ...v }, null, 1), { mode: 0o600 }); return f; } catch (e) { console.error('tanı yazılamadı', e.message); return null; } }
const ozetle = R => R.yigin.length ? R.yigin.slice(0, 6).map(y => `${y.f}@${y.yer}`).join(' < ') : 'yığın alınamadı';
module.exports = { incele, kes, isciAc, anaAc, yaz, ozetle };
