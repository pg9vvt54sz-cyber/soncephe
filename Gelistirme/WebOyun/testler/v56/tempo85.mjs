// Kalite + Tempo birlikte: ekran kartına bağlı telefon benzetimi (iPhone: 1,6 oranında 27 ms ölçüldü). Kare süresi 60 Hz ekran adımına yuvarlanır.
import { pathToFileURL } from 'url'; const S = process.argv[2] || '/tmp/claude-0/s/063057783081/scratchpad/web/site'; const { Kalite, Tempo, oranSiniri } = await import(pathToFileURL(S + '/kalite.js'));
let g = 0, n = 0; const T = (a, k, e = '') => { n++; if (k) g++; console.log(k ? 'GEÇTİ' : '**KALDI', a, e); };
function kos({ kart, is = 6, sn = 400, sabit = 2, isle }) { let b = { olcek: 1, golge: 1 }, det = 0; const K = new Kalite(x => { b = x; }, k => { det = k; }), Q = new Tempo(); K.sifirla(false); let t = 0, L = [], son = 0;
  const oran = () => Math.max(2 * b.olcek, oranSiniri(5, true, Q.hal === 2)); let i = 0;
  while (t < sn) { const o = oran(), kt = sabit + kart(t) * (o / 1.6) ** 2, isms = isle ? isle(t) : is, ham = Math.max(kt, isms) * (1 + .06 * Math.sin(i * 1.7)); let v = Math.max(1, Math.ceil(ham / 16.667 - .02)); v = Math.max(v, Q.b); const dt = v / 60; t += dt; i++; const h0 = Q.hal; Q.kare(dt, 60, isms, 0, K.sonda); if (Q.hal !== h0) K.yari(); if (Q.b === 1) K.kare(dt, 60, isms); if (t - son > 20) { L.push([Math.round(t), Math.round(1 / dt), +oran().toFixed(2), Q.b, det]); son = t; } }
  const sonra = L.filter(a => a[0] > 100); return { L, fps: sonra.reduce((a, b) => a + b[1], 0) / sonra.length, oran: sonra.at(-1)[2], b: Q.b, det }; }
let r = kos({ kart: () => 25 }); console.log(JSON.stringify(r.L)); T('eski yük (1,6da 27 ms) + katı ekran adımı: eşit 30, zıplama yok', r.fps >= 29, `ort ${r.fps.toFixed(0)} oran ${r.oran}`);
r = kos({ kart: () => 17 }); T('hafif zeminle 60 tutar', r.fps > 52, `ort ${r.fps.toFixed(0)} oran ${r.oran}`);
r = kos({ kart: () => 8 }); T('güçlü telefon tam çözünürlükte kalır', r.fps > 58 && r.oran === 2, `ort ${r.fps.toFixed(0)} oran ${r.oran}`);
r = kos({ kart: () => 28 }); T('yetişemeyen telefon eşit 30 ve keskin görüntü', Math.round(r.fps) === 30 && r.b === 2 && r.oran === 1.6 && r.det === 0, `ort ${r.fps.toFixed(0)} oran ${r.oran}`);
r = kos({ kart: () => 44 }); T('30a da yetişemeyende çözünürlük aşağıda kalır', r.fps > 27 && r.oran === 1.3, `ort ${r.fps.toFixed(0)} oran ${r.oran}`);
r = kos({ kart: () => 6, is: 24 }); console.log(JSON.stringify(r.L)); T('işlemci sınırında çözünürlük boşuna kısılmaz', r.oran >= 1.6, `ort ${r.fps.toFixed(0)} oran ${r.oran}`);
r = kos({ kart: t => t < 90 ? 60 : 12, sn: 1300 }); T('yük kalkınca 60a ve yüksek çözünürlüğe döner', r.L.at(-1)[1] >= 58 && r.oran >= 1.6, JSON.stringify(r.L.slice(-3)));
console.log(g + '/' + n);
