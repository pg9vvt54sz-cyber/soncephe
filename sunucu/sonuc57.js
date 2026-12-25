// SON CEPHE – maç sonu sayfası için takımın gerçek sayıları (sürüm 57). İleti: {t:'m', k:'sonT', L:[{i, gid, no, n, kills, dmg, olum, surv, al, terk, kn}]}.
// Sayılar maç işçisinden, rütbe (kn) ana işlemdeki hesaptan gelir. Eski uygulama bu iletiyi tanımaz ve yok sayar.
'use strict';
const satir = (m, u) => ({ i: u.i, gid: u.gid, no: u.no, n: u.ad, kills: u.kills | 0, dmg: Math.round(u.dmg || 0), olum: u.olum || undefined, surv: u.sonuc ? u.sonuc.surv : undefined, al: u.al || u.rv55 ? 1 : 0, terk: u.terk ? 1 : undefined });
// hangi puan türü: battle royale'de o modun rütbesi, arenada (puansız) oyuncunun en iyi rütbesi
const tur = m => m.AY ? '' : ({ 1: 'tekli', 2: 'ikili', 4: 'manga' }[m.boy] || 'manga') + (m.fp ? '1' : '');
// bir oyuncunun sonucu yazılınca çağrılır: takımda herkesin sonucu hazırsa bütün takıma, değilse yalnız ona gider
function takim(m, u) { const T = m.takim[u.tk]; if (!T) return; const G = T.uye.filter(q => !q.bot); if (!G.includes(u)) G.push(u); const A = (G.every(q => q.sonuc) ? G : [u]).filter(q => q.conn); if (A.length) m.S.takimYolla?.(A.map(q => q.conn), G.map(q => satir(m, q)), tur(m)); }
const ileti = (L, kn) => JSON.stringify({ t: 'm', k: 'sonT', L: L.map(q => ({ ...q, kn: kn(q.gid) ?? undefined })) });
module.exports = { takim, ileti };
