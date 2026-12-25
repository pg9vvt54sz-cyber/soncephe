// SON CEPHE – takımı biten oyuncu maçı izlemeyi sürdürür: önce takımını bitiren takım, onlar ölürse onları bitiren takım, o da yoksa en yakındaki takım.
// Yalnız uygulama isteyince ({k:'izt'}) ve yalnız takımında yaşayan kalmayınca başlar: canlı arkadaşı olan oyuncu düşmanı izleyemez.
// İleti: {k:'izt', tk, n, h, L:[[i, can, canlı, yaralı, leş, numara]…]} – n: 1 sizi öldüren takım, 2 onları öldüren takım, 3 başka takım; h izlenecek kişi. L yoksa izlenecek kimse kalmadı.
'use strict';
const canli = T => !!T && T.uye.some(q => q.al);
// takımın son üyelerini öldüren düşman takım saklanır (bölge ya da bomba bitirse bile son çarpıştığı takım bilinir)
function oldu(M, u, kim) { const T = M.takim[u.tk]; if (T && kim && kim.tk != null && kim.tk !== u.tk) { T.bitT = kim.tk; T.bitK = kim.i; } }
function sec(M, u) { const gor = new Set([u.tk]), ilk = u.izT == null; let T = M.takim[ilk ? u.tk : u.izT], n = ilk ? 1 : 2, kim = null; gor.add(T?.id);
  while (T) { const y = M.takim[T.bitT]; if (!y || gor.has(y.id)) break; gor.add(y.id); kim = T.bitK; if (canli(y)) return { T: y, n, kim }; n = 2; T = y; }
  const g = M.birim[u.izle] || u; let b = null, m = Infinity; for (const o of M.birim) { if (!o.al || o.tk === u.tk) continue; const d = Math.hypot(o.x - g.x, o.z - g.z); if (d < m) { m = d; b = o; } } return b && { T: M.takim[b.tk], n: 3, kim: b.i }; }
function yolla(M, u, T) { const L = T.uye.map(q => [q.i, Math.ceil(q.hp), q.al ? 1 : 0, q.dn ? 1 : 0, q.kills | 0, q.no]), k = JSON.stringify(L) + T.id; if (k === u.izS) return; u.izS = k; M.yolla(u, { k: 'izt', tk: T.id, n: u.izN, h: u.izle, L }); }
function gec(M, u) { const s = sec(M, u); if (!s) return false; const h = M.birim[s.kim]; u.izT = s.T.id; u.izN = s.n; u.izle = (h && h.al && h.tk === s.T.id ? h : s.T.uye.find(q => q.al)).i; u.bes.clear(); yolla(M, u, s.T); return true; }
function iste(M, u) { const T = M.takim[u.tk]; if (M.AY || M.faz !== 'savas' || u.al || !u.sonuc || !T?.bitti || canli(T) || u.izT != null) return; if (!gec(M, u)) M.yolla(u, { k: 'izt' }); }
function adim(M) { for (const u of M.gercek) { if (u.izT == null || !u.conn) continue; const T = M.takim[u.izT]; if (canli(T)) yolla(M, u, T); else gec(M, u); } }
module.exports = { oldu, iste, adim };
