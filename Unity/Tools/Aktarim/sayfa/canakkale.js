// SON CEPHE – aktarım, tarayıcı tarafı: Çanakkale (is_canakkale.mjs). Her iş bir ya da birkaç adımdır; adım bir paket yazar.
import * as H from './harita.js'; import * as SD from './siperdok.js'; import { paket } from './paket.mjs'; import { gz } from './ag.js';
const L = __scL, yaz = (ad, u) => window.__D.gonder(ad, u); let y = null;
export async function ac() { await H.ac('canakkale'); for (let i = 0; i < 200 && !window.__SCZ?.hazir; i++) await new Promise(r => setTimeout(r, 200)); y = SD.yazici(); return 'dünya kuruldu, siper kiti ' + !!window.__SCZ.hazir; }
// ---- siper bölgeleri: 64 bölge + uzak + parça listesi
export const siperSay = () => 66;
export async function siper(i) { if (i === 64) { const r = SD.uzak(y); await yaz('Veri/harita_canakkale_uzak.bytes', await gz(r.u)); return r.say; } if (i === 65) { const u = await gz(SD.parcalar()); await yaz('Veri/harita_canakkale_parca.bytes', u); return [SD.PL.length, u.length]; }
  const bi = i % 8, bj = i >> 3, OL = []; if (bi === 3 && bj === 4) y.olcum = (W, a, b, no) => { if (no % 97 || OL.length > 400) return; const P = [...W.P.slice(a * 3, b * 3)], N = [...W.N.slice(a * 4, b * 4)], U = [...W.U.slice(a * 2, b * 2)], C = [...W.C.slice(a * 4, b * 4)]; OL.push([no, P, N, U, C]); }; const r = SD.bolge(bi, bj, y, SD.kesikler(bi, bj)); y.olcum = null; const u = await gz(r.u); await yaz(`Veri/harita_canakkale_b${bi}${bj}.bytes`, u); return { boy: u.length, say: r.say, ...(OL.length ? { olcum: { bi, bj, OL } } : {}) }; }
// ---- yeraltı tünelleri
export const tunelSay = () => window.__SCZ.TNL.length;
export async function tunel(i) { const r = SD.tunel(window.__SCZ.TNL[i]), u = await gz(r.u); await yaz(`Veri/harita_canakkale_t${i}.bytes`, u); return [u.length, ...r.say]; }
