// SON CEPHE – (130) Ali'nin havadaki gövdesi: serbest düşüşte yüzüstü süzülme (kollar bacaklar açık), ileri süzülme (kollar ve bacaklar kapalı), başaşağı dalış, yana yatış, frenleme; paraşütte askıda oturuş, ip çekme, sarkaç salınımı; inişte dizlerin çökmesi.
// Kayıt yoktur: gövde ve uzuv yönleri hıza göre her karede harmanlanır. Hız durumu (rig.hv) hareket.js havaDurum / havaUzak'tan gelir; kendi oyuncumuz da öteki oyuncular da aynı hesaptan geçer.
import * as THREE from './lib/three.module.js';
import { ISK, egilIn } from './aliSilah.js';
import { KEMIK } from './aliKlip.js';
const v3 = (...a) => new THREE.Vector3(...a), q4 = () => new THREE.Quaternion(), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
const I = Object.fromEntries(KEMIK.map((k, i) => [k, i])), NK = KEMIK.length, BIR = v3(1, 1, 1), X = v3(1, 0, 0);
const UZ = ['UpperArm', 'LowerArm', 'Hand', 'UpperLeg', 'LowerLeg', 'Foot'], YN = ['Left_', 'Right_'];
// Yüzüstü pozlarda baş +Z, sırt +Y, solu +X. Askıda dik. g: gövdenin yatıklığı (rad, 0 dik), bel: belin geriye kavisi, bas: başın kalkıklığı. Sol taraf yazılı, sağ aynası.
const POZ = {
  yatik: { g: 1.50, bel: .30, bas: .62, UpperArm: [.90, .16, .40], LowerArm: [.34, .30, .89], Hand: [.18, .10, .98], UpperLeg: [.36, .02, -.93], LowerLeg: [.26, .60, -.76], Foot: [.12, .78, -.62] },
  ileri: { g: 1.50, bel: .16, bas: .56, UpperArm: [.33, .02, -.94], LowerArm: [.12, -.02, -.99], Hand: [.02, -.02, -1], UpperLeg: [.05, .02, -1], LowerLeg: [.03, .12, -.99], Foot: [.02, .30, -.95] }, // ileri süzülürken kollar gövdeye, bacaklar birbirine kapanır
  dalis: { g: 1.52, bel: .06, bas: .26, UpperArm: [.30, .10, -.95], LowerArm: [.10, .02, -.99], Hand: [.04, .0, -1], UpperLeg: [.07, .02, -1], LowerLeg: [.04, .10, -.99], Foot: [.02, .24, -.97] },
  fren: { g: 1.18, bel: .20, bas: .50, UpperArm: [.92, .10, .38], LowerArm: [.62, -.10, .78], Hand: [.46, -.10, .88], UpperLeg: [.44, -.40, -.80], LowerLeg: [.30, .10, -.95], Foot: [.16, .30, -.94] },
  asili: { g: -.04, bel: .0, bas: -.16, UpperArm: [.60, .74, .24], LowerArm: [-.26, .95, .14], Hand: [-.10, .98, .12], UpperLeg: [.13, -.84, .52], LowerLeg: [.05, -.98, -.18], Foot: [.12, -.60, .79] },
  cek: { g: -.02, bel: .0, bas: -.12, UpperArm: [.80, -.42, .42], LowerArm: [-.26, .86, .44], Hand: [-.10, .94, .32], UpperLeg: [.14, -.72, .68], LowerLeg: [.05, -.96, .26], Foot: [.10, -.40, .91] } };
for (const k in POZ) for (const u of UZ) POZ[k][u] = v3(...POZ[k][u]).normalize();
const _T = q4(), _q = q4(), _r = q4(), _w = q4(), _d = v3(), _e = v3(), _p = v3(), _eu = new THREE.Euler(), T0 = Array.from({ length: NK }, q4), KALCA = v3();
const kar = (H, ad, w, a) => { let v = POZ.yatik[ad]; v += (POZ.ileri[ad] - v) * H.il; v += (POZ.fren[ad] - v) * H.fr * w; v += (POZ.dalis[ad] - v) * H.dal; return v + (POZ.asili[ad] - v) * a; };
export const havaMi = rig => !!rig.hv;
// animKare ve silah katmanından sonra çalışır; gövde bütünüyle buradan yazılır. dt sn
export function alHava(rig, dt) { const H = rig.hv, A = rig.anim; if (!H) return; const { L, G, P, UST, fk, zincir } = ISK; H.w = kis((H.w ?? 0) + (H.bit ? -dt / .22 : dt / .28), 0, 1); if (H.bit) { H.in = (H.in || 0) + dt; const c = yum(0, .13, H.in) * (1 - yum(.2, .62, H.in)); if (c > .01) egilIn(A, .3 * c, .34 * c, .3 * c); if (H.w <= 0) { if (H.in > .64) rig.hv = null; else son(A); return; } }
  const w = yum(0, 1, H.w), a = H.par, s = 1 - a, kemik = A.kemik; for (let i = 0; i < NK; i++) { L[i].copy(kemik[i].quaternion); T0[i].copy(L[i]); } P[0].copy(kemik[0].position).applyQuaternion(ISK.PAR || BIRQ); KALCA.copy(P[0]); fk(0);
  // gövde: dik duran kalça, yatıklık kadar öne döner; hızın eğimi (dalışta baş aşağı, dönüşte içe yatış) üstüne biner
  _T.setFromEuler(_eu.set(H.x, 0, H.z, 'YXZ')); const g = kar(H, 'g', s, a), bel = kar(H, 'bel', s, a) / 3, bas = kar(H, 'bas', s, a) / 2; G[0].premultiply(_q.setFromAxisAngle(X, g)).premultiply(_T); L[0].copy(_w.copy(ISK.PAR || BIRQ).invert()).multiply(G[0]);
  for (let i = 1; i < NK; i++) { G[i].copy(G[UST[i]]).multiply(L[i]); if (i <= I.UpperChest || i === I.Neck || i === I.Head) { _e.set(1, 0, 0).applyQuaternion(_T); G[i].premultiply(_q.setFromAxisAngle(_e, i <= I.UpperChest ? -bel : -bas)); }
    const ad = KEMIK[i], y = ad[0] === 'L' ? 0 : 1, u = ad.slice(y ? 6 : 5); if (UZ.includes(u) && (ad.startsWith(YN[y]))) { const kol = u === 'UpperArm' || u === 'LowerArm' || u === 'Hand', c = kol ? (y ? H.cr : H.cl) : H.fr * .8;
      _d.copy(POZ.yatik[u]).lerp(POZ.ileri[u], H.il).lerp(POZ.fren[u], H.fr * s).lerp(POZ.dalis[u], H.dal).normalize(); if (a > .001) { _p.copy(POZ.asili[u]).lerp(POZ.cek[u], kis(c, 0, 1)); _d.lerp(_p, a); }
      if (H.dal < 1 && !kol && s > .01) _d.y += s * (1 - H.dal) * .05 * Math.sin(H.t * 2.1 + y * 2.4); if (kol && s > .01) _d.y += s * H.yan * (y ? -1 : 1) * (1 - H.dal) * -.28; /* yana süzülürken içteki kol iner */
      if (y) _d.x = -_d.x; const f = i * 1.9, tit = (.018 + .035 * H.dal + .02 * H.il) * s; if (u !== 'Hand' && u !== 'Foot') { _d.y += tit * (Math.sin(H.t * 13 + f) * .6 + Math.sin(H.t * 21.7 + f * 2.3) * .4); _d.x += tit * .6 * Math.sin(H.t * 17 + f); } if (a > .01 && !kol) _d.z += a * (H.salla * (u === 'UpperLeg' ? .5 : -.35) + Math.sin(H.t * 1.5 + f * .4) * .05);
      _d.normalize().applyQuaternion(_T); _e.set(0, 1, 0).applyQuaternion(G[i]); G[i].premultiply(_r.setFromUnitVectors(_e, _d)); }
    L[i].copy(_w.copy(G[UST[i]]).invert()).multiply(G[i]); }
  // dönme ekseni: düşerken kalça, paraşütte omuz üstündeki askı (gövde sarkaç gibi savrulur). U: birim ölçüsü
  const U = A.U; _p.set(0, 1.35 * a, 0).applyQuaternion(_T); _d.set(0, (1.02 + 1.35 * a) / U, 0).addScaledVector(_p, -1 / U); if (w < 1) { for (let i = 0; i < NK; i++) L[i].copy(_q.copy(T0[i]).slerp(L[i], w)); P[0].copy(KALCA).lerp(_d, w); } else P[0].copy(_d);
  for (let i = 0; i < NK; i++) kemik[i].quaternion.copy(L[i]); kemik[0].position.copy(P[0]).applyQuaternion(_w.copy(ISK.PAR || BIRQ).invert()); son(A); }
const BIRQ = q4();
// sırttaki silahlar gövdeyi izler
function son(A) { const { L, G, P, UST, fk } = ISK; for (let i = 0; i < NK; i++) L[i].copy(A.kemik[i].quaternion); P[0].copy(A.kemik[0].position).applyQuaternion(ISK.PAR || BIRQ); for (let i = 0; i < NK; i++) fk(i); const B = A.silB; B.el.copy(P[I.Right_Hand]).applyMatrix4(A.M); B.gog.compose(P[I.UpperChest], G[I.UpperChest], BIR).premultiply(A.M); B.but.compose(P[I.Right_UpperLeg], G[I.Right_UpperLeg], BIR).premultiply(A.M); }
