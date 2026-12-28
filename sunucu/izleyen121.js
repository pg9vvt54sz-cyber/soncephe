// SON CEPHE – sürüm 121: oyuncuya onu o an kimlerin izlediği bildirilir ({k:'bkn', L:[hesap no…]}); yalnız liste değişince gider.
// İzleyen: lobiden bakan arkadaşı (seyir) ya da elenip onu izleyen oyuncu. İstemci yalnız arkadaş listesindekileri gösterir.
// Arkadaşı olmayan yönetici ya da yetkilinin izlemesi (bildirim denetimi) hiçbir zaman bildirilmez: conn.gz
'use strict';
function adim(M) { const H = new Map(), ekle = (h, g) => { if (h && h.al && !h.bot && g !== h.gid) (H.get(h) || H.set(h, []).get(h)).push(g); };
  for (const v of M.seyir) if (v.conn && !v.conn.gz) { const o = M.goz(v); ekle(o === v ? v.hed : o, v.gid); }
  for (const q of M.gercek) if (q.conn && !q.al && q.izle != null) { const o = M.goz(q); if (o !== q) ekle(o, q.gid); }
  for (const u of M.gercek) { if (!u.conn) continue; const L = H.get(u) || [], s = L.join(); if (u.bknC === u.conn ? u.bknS === s : !s) { u.bknC = u.conn; u.bknS = s; continue; } u.bknC = u.conn; u.bknS = s; M.yolla(u, { k: 'bkn', L }); } }
module.exports = { adim };
