// SON CEPHE – (129) Ali yerden alırken: durarak ya da yavaş yürürken dizlerini kırıp eğilir, koşarken gövdesini indirir; boştaki eli eşyaya uzanır ve geri gelir.
// Kayıt yoktur; o anki iskeletin üstüne eklenir. Ateş ya da nişan başlarsa hareket yumuşakça bırakılır. rig.al98 = { t, x, y, z, sure } (eksik98.js al98): kendi oyuncumuz da öteki oyuncular da aynı yoldan gelir.
import * as THREE from './lib/three.module.js';
import { ISK, egilIn } from './aliSilah.js';
const v3 = () => new THREE.Vector3(), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
export const AL = Object.freeze({ sure: 1, silah: 1.2, an: .5, ind: .5, kal: .58, bel: .9 }); // sn; an: eşyanın ele geldiği an (sürenin oranı); m, rad
const _t = v3(), _h = v3(), _e = v3(), _s = v3(), _mi = new THREE.Matrix4(), _q = new THREE.Quaternion(), _g0 = new THREE.Quaternion();
// gövde: silahlı katmandan önce. engel: tırmanma, araç, paraşüt… · yerde: ayak yerde
export function alGovde(rig, dt, engel, yerde) { const A = rig.anim, D = rig.al98, S = A.al ||= { w: 0, x: 0, y: 0, z: 0 }; let h = 0; if (D) { D.t += dt; const u = D.t / (D.sure || AL.sure); if (u >= 1 || engel) rig.al98 = null; else { S.x = D.x; S.y = D.y; S.z = D.z; if (!rig.nisanda && !(A.X?.rl >= 0)) h = yum(.02, AL.an - .04, u) * (1 - yum(AL.an + .06, 1, u)); } }
  S.w += kis(h - S.w, -dt / .16, dt / .12); if (engel) S.w = 0; if (S.w < .004) { S.w = 0; return; } if (A.Y?.hal || !yerde) return; const hz = 1 - .7 * yum(1, 4, A.s || 0), com = 1 - .6 * (A.com || 0); egilIn(A, AL.ind * S.w * hz * com, AL.kal * S.w * hz, AL.bel * S.w * (.75 + .25 * hz)); }
// el: silahlı katmandan sonra. Silah eldeyken sol, değilken sağ el
export function alEl(rig, silahli) { const A = rig.anim, S = A.al; if (!S?.w) return; const { L, G, P, KOLLAR, UST, fk, oku, yaz, iki } = ISK; oku(A); const y = KOLLAR[silahli ? 0 : 1], sg = silahli ? 1 : -1, w = yum(0, .8, S.w);
  _t.set(S.x, S.y, S.z); rig.root.worldToLocal(_t); _t.x = kis(_t.x, -.3, .3) * .7 + sg * .1; _t.z = kis(_t.z, .22, .55); _t.y = kis(_t.y + .03, 0, .9); _mi.copy(A.M).invert(); _t.applyMatrix4(_mi); // eşya geride kaldıysa el öne, yere uzanır
  _e.copy(P[y.E]); _g0.copy(G[y.E]); _s.copy(_t).sub(P[y.K]); const en = (y.k1 + y.k2) * .985, l = _s.length(); if (l > en) _t.copy(P[y.K]).addScaledVector(_s, en / l); _t.lerp(_e, 1 - w);
  _h.set(sg * .75, .05, -.5); if (w < 1) _h.lerp(_s.copy(P[y.O]).multiplyScalar(2).sub(_e).sub(P[y.K]).normalize(), 1 - w); iki(y, _t, _h.normalize()); G[y.E].copy(G[y.O]).multiply(L[y.E]); _q.copy(_g0).slerp(G[y.E], w); G[y.E].copy(_q); L[y.E].copy(_q.copy(G[y.O]).invert().multiply(G[y.E])); fk(y.E); yaz(A); }
