// SON CEPHE – RP60 “Kelebek Dansı”: bütün gövdeyi yazan katman (klip: aliDansKlip.js, gerçek kayıt). Durum adı “Dans_Kelebek” olduğu sürece oynar: kendi oyuncunda çarktan, ötekilerde ağdan gelen addan.
// Hareket, ateş ya da hasar adı değiştirince gövde kısa sürede normal harekete geçer. Silah dans boyunca sırttadır.
import * as THREE from './lib/three.module.js';
import { ISK } from './aliSilah.js';
import { KEMIK } from './aliKlip.js';
import { DANS, DVERI } from './aliDansKlip.js';
export const DANS_AD = 'Dans_Kelebek', DANS_SURE = DANS.sure;
export const dansOlay = { kelebek: null }; // game.js: (rig, dünya yeri, 'kalp' | 'son') → pembe kelebekler
const v3 = (...a) => new THREE.Vector3(...a), q4 = () => new THREE.Quaternion(), kis = (v, a, b) => v < a ? a : v > b ? b : v, ORT = x => x * x * (3 - 2 * x), yum = (a, b, x) => ORT(kis((x - a) / (b - a), 0, 1));
const NK = KEMIK.length, I = Object.fromEntries(KEMIK.map((k, i) => [k, i])), KN = 91, BIR = v3(1, 1, 1), BIRQ = q4(), _a = q4(), _b = q4(), _w = q4(), _p = v3(), _t = v3(), _d = v3(), T0 = Array.from({ length: NK }, q4), KALCA = v3(), ayQ = q4();
let V = null; const veri = () => V ||= new Int16Array(Uint8Array.from(atob(DVERI), c => c.charCodeAt(0)).buffer);
// kalp: parmakların kapanma payı [kök, orta, uç]; başparmak aşağı uzanır
const PAY = { Index: [.30, .62, .55], Middle: [.36, .62, .55], Ring: [.42, .62, .55], Pinky: [.48, .62, .55], Thumb: [0, 0, 0] }, EKL = ['Proximal', 'Intermediate', 'Distal'];
const PF = {}; const pay = ad => PF[ad] ??= (() => { const m = /_(Index|Middle|Ring|Pinky|Thumb)(Proximal|Intermediate|Distal)$/.exec(ad); return m ? PAY[m[1]][EKL.indexOf(m[2])] : 0; })();
export const dansta = rig => !!(rig.dns && !rig.dns.bit && !rig.dns.son);
// animKare ve silah katmanından sonra. izin: ayakta, araçta değil, havada değil. zemin: (x, z, y) → yer
export function alDans(rig, dt, izin, zemin) { const ad = izin && rig.curName === DANS_AD, A = rig.anim; let D = rig.dns; if (ad && !D) D = rig.dns = { t: 0, w: 0, bit: false, son: false, k: 0, y: [0, 0] }; if (!D) return; if (!ad) D.bit = true;
  D.t += dt; if (D.t >= DANS.sure) D.son = true; D.w = kis(D.w + (D.bit || D.son ? -dt / .22 : dt / .2), 0, 1); if (D.w <= 0) { if (D.bit) rig.dns = null; return; }
  const { L, G, P, UST, fk, iki, BACAK } = ISK, B = veri(), w = ORT(D.w), x = kis(D.t / DANS.sure, 0, 1) * (DANS.n - 1), i0 = Math.min(DANS.n - 2, x | 0), f = x - i0, o = i0 * KN, o1 = o + KN, kemik = A.kemik;
  for (let i = 0; i < NK; i++) { const j = i * 4; _a.set(B[o + j], B[o + j + 1], B[o + j + 2], B[o + j + 3]).normalize(); _b.set(B[o1 + j], B[o1 + j + 1], B[o1 + j + 2], B[o1 + j + 3]).normalize(); T0[i].copy(kemik[i].quaternion); L[i].copy(_a.slerp(_b, f)); if (w < 1) L[i].copy(_b.copy(T0[i]).slerp(_a, w)); }
  _p.set(B[o + 88] + (B[o1 + 88] - B[o + 88]) * f, B[o + 89] + (B[o1 + 89] - B[o + 89]) * f, B[o + 90] + (B[o1 + 90] - B[o + 90]) * f).multiplyScalar(1 / 16384); KALCA.copy(kemik[0].position); if (w < 1) _p.lerpVectors(KALCA, _p, w); P[0].copy(_p).applyQuaternion(ISK.PAR || BIRQ); for (let i = 0; i < NK; i++) fk(i);
  // eğimli yer: her ayak kendi altındaki zemine iner ya da çıkar
  if (zemin && rig.root.parent) { const R = rig.root, r = R.rotation.y, co = Math.cos(r), si = Math.sin(r), U = A.U * (rig.boyS || 1); let en = 0; BACAK.forEach((y, a) => { const X = P[y.E].x * U, Z = P[y.E].z * U, h = zemin(R.position.x + X * co + Z * si, R.position.z - X * si + Z * co, R.position.y), e = Math.abs(h - R.position.y) < .5 ? (h - R.position.y) / U : 0; D.y[a] += (e - D.y[a]) * Math.min(1, dt * 14); en = Math.min(en, D.y[a]); });
    if (Math.abs(D.y[0]) + Math.abs(D.y[1]) > .004) { const T = BACAK.map((y, a) => ({ p: P[y.E].clone().add(_t.set(0, D.y[a] * w, 0)), q: G[y.E].clone(), h: P[y.O].clone().sub(P[y.K]).add(_t.set(0, 0, .02)) })); P[0].y += en * w * .8; for (let i = 0; i < NK; i++) fk(i); BACAK.forEach((y, a) => { iki(y, T[a].p, T[a].h); G[y.E].copy(T[a].q); L[y.E].copy(_w.copy(G[y.O]).invert()).multiply(G[y.E]); }); for (let i = 0; i < NK; i++) fk(i); } }
  for (let i = 0; i < NK; i++) kemik[i].quaternion.copy(L[i]); kemik[0].position.copy(P[0]).applyQuaternion(_w.copy(ISK.PAR || BIRQ).invert());
  { const S = A.silB; S.el.copy(P[I.Right_Hand]).applyMatrix4(A.M); S.gog.compose(P[I.UpperChest], G[I.UpperChest], BIR).premultiply(A.M); S.but.compose(P[I.Right_UpperLeg], G[I.Right_UpperLeg], BIR).premultiply(A.M); }
  const kp = yum(DANS.kalp - .45, DANS.kalp, D.t) * (1 - yum(DANS.birak, DANS.birak + .35, D.t)) * w; for (const [b, q] of A.parmak) { b.quaternion.fromArray(q, 0); const c = pay(b.name) * kp; if (c > .001) b.quaternion.slerp(_a.fromArray(q, 4), c); } A.el = -1; // sonraki kare parmaklar yeniden kurulur
  // kelebekler: kalp tamamlanınca iki elin arasından, bırakırken yukarıya
  if (dansOlay.kelebek && !D.bit) { const an = D.t >= DANS.birak ? 2 : D.t >= DANS.kalp ? 1 : 0; if (an > D.k) { D.k = an; _p.copy(P[I.Left_Hand]).add(P[I.Right_Hand]).multiplyScalar(.5).applyMatrix4(A.M); _p.y += .06; _p.z += .06; rig.root.updateMatrixWorld(true); dansOlay.kelebek(rig, _p.applyMatrix4(rig.root.matrixWorld), an === 1 ? 'kalp' : 'son'); } } }
