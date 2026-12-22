// SON CEPHE – ana işlem bekçisi: ayrı parçacıkta çalışır. Ana işlem 8 sn yanıt vermezse yığını kaydeder, takılan işi keser; düzelmezse süreci kapatır (systemd yeniden açar).
'use strict';
const { workerData: D } = require('worker_threads'), T = require('./tani.js'), N = new Int32Array(D.nabiz), SINIR = D.sinir || 8000; let son = -1, sonT = Date.now(), bak = Date.now(), mesgul = false, sayi = 0, ilk = 0;
setInterval(async () => { const n = Date.now(); if (n - bak > 4000) { bak = n; sonT = n; return; } bak = n; // makine uyuduysa/askıya alındıysa donma sayılmaz
  const v = Atomics.load(N, 0); if (v !== son) { son = v; sonT = n; return; } if (mesgul || n - sonT < SINIR) return; mesgul = true; const sure = n - sonT; let K = null;
  try { K = T.anaAc(); const R = await T.incele(K); const f = T.yaz(D.veri, 'ana', { yer: 'ana işlem', takiliMs: sure, ...R }); console.error(new Date().toISOString(), 'ANA İŞLEM TAKILDI', sure, 'ms:', T.ozetle(R), '→', f); if (n - ilk > 600000) { ilk = n; sayi = 0; } if (++sayi <= 3) await T.kes(K); } catch (e) { console.error('bekçi', e.message); } try { K?.kapat(); } catch {}
  await new Promise(r => setTimeout(r, 2500)); if (Atomics.load(N, 0) === v) { console.error(new Date().toISOString(), 'ana işlem düzelmedi: süreç yeniden başlatılacak'); process.kill(process.pid, 'SIGKILL'); } sonT = Date.now(); mesgul = false; }, 1000);
