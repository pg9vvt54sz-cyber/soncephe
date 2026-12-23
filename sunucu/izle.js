// SON CEPHE – yük izleme: dakikada bir satır (veri/izleme.jsonl, en çok 2 × 2 MB). Özet: node izle.js [veri klasörü] [saat]
'use strict';
const fs = require('fs'), path = require('path'), os = require('os');
// bütün makinenin işlemci kullanımı (0..1): iki ölçüm arasındaki fark
function islemci() { let e = null; return () => { let b = 0, t = 0; for (const c of os.cpus()) { const q = c.times; b += q.idle; t += q.idle + q.user + q.nice + q.sys + q.irq; } const r = e && t > e.t ? 1 - (b - e.b) / (t - e.t) : 0; e = { b, t }; return r; }; }
function basla(veri, oku) { const f = path.join(veri, 'izleme.jsonl'); let bos = 0; return setInterval(() => { const o = oku(); bos = o.cevrimici || o.mac ? 0 : bos + 1; if (bos > 1 && bos % 30) return; /* boşken yarım saatte bir */ try { if (fs.statSync(f).size > 2e6) fs.renameSync(f, f + '.1'); } catch {} fs.appendFile(f, JSON.stringify({ t: Date.now(), ...o }) + '\n', { mode: 0o600 }, () => {}); }, 60000); }
module.exports = { islemci, basla };
if (require.main === module) { const V = process.argv[2] || path.join(__dirname, 'veri'), sa = +process.argv[3] || 24, L = []; for (const f of ['izleme.jsonl.1', 'izleme.jsonl']) try { for (const s of fs.readFileSync(path.join(V, f), 'utf8').split('\n')) if (s) try { L.push(JSON.parse(s)); } catch {} } catch {}
  const S = L.filter(q => q.t > Date.now() - sa * 3600000), en = k => S.reduce((a, q) => (q[k] ?? 0) > (a?.[k] ?? -1) ? q : a, null); if (!S.length) { console.log(`Son ${sa} saatte kayıt yok.`); process.exit(); }
  console.log(`Son ${sa} saat · ${S.length} kayıt`); for (const [k, ad, b] of [['cevrimici', 'En çok çevrimiçi oyuncu', ''], ['mac', 'En çok maç', ''], ['cpu', 'En yüksek işlemci', ' %'], ['bellek', 'En yüksek bellek', ' MB'], ['gecikme', 'En uzun ana işlem gecikmesi', ' ms'], ['sirada', 'En uzun maç sırası', '']]) { const q = en(k); console.log(ad.padEnd(30), String(q[k] ?? 0) + b, '·', new Date(q.t).toLocaleString('tr-TR')); } }
