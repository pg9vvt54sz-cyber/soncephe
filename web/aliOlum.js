// SON CEPHE – (115) Ali'nin vurulup düşmesi. Kayıtlar projede zaten vardı (anim51klip.js: CMU Graphics Lab Motion Capture Database 90_16, 90_18, 140_03…, ticari kullanım serbest).
// Kurşunun geldiği yöne göre geri, öne, sağa ya da sola düşer; çömelikken kayıt alçaldığı yerden başlar, yerdeyken yığılır, havadayken önce yere iner. Son duruş zemine ve yamaca oturur, duvarın içinde kalmaz.
import * as THREE from './lib/three.module.js';
import { ISK } from './aliSilah.js';
import { KEMIK } from './aliKlip.js';
import { klip51Kur } from './anim51klip.js';
const v3 = (x = 0, y = 0, z = 0) => new THREE.Vector3(x, y, z), q4 = () => new THREE.Quaternion(), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
let KL = null; const klip = ad => { if (!KL) { KL = {}; const o = klip51Kur({}); for (const k in o) if (/^Olum_/.test(k)) { const t = Object.fromEntries(o[k].tracks.map(t => [t.name, t.values])), h = t['Hips.position']; KL[k] = { s: o[k].duration, n: h.length / 3, q: KEMIK.map(b => t[b + '.quaternion']), h }; } } return KL[ad]; };
const YONLU = { Hit_Front: 'Olum_Arka', Hit_Back: 'Olum_Diz', Hit_Left: 'Olum_Sag', Hit_Right: 'Olum_Sol' }, HIZ = 1.12, _q = q4(), _r = q4(), _e = new THREE.Euler(), _a = v3(), _b = v3(), _n = v3();
const UC = ['Head', 'UpperChest', 'Hips', 'Left_Hand', 'Right_Hand', 'Left_LowerArm', 'Right_LowerArm', 'Left_LowerLeg', 'Right_LowerLeg', 'Left_Foot', 'Right_Foot'].map(k => KEMIK.indexOf(k)), KAL = [.11, .12, .10, .035, .035, .045, .045, .06, .06, .055, .055], BAS = UC[0], AYAK = [UC[9], UC[10]];
// düşüşü seçer: { yon: 'Hit_*', tur, hiz }
export const olumSec = o => o?.tur === 'patlama' || o?.tur === 'bomba' ? 'Olum_Arka' : (o?.hiz || 0) > 3.6 && o?.yon !== 'Hit_Front' ? 'Olum_Diz' : YONLU[o?.yon] || 'Olum_Diz';
export const olumVar = rig => !!rig.anim?.O;
export function olumSil(rig) { if (rig.anim) rig.anim.O = null; rig.olY = null; }

// her kare; ilk çağrıda o anki duruş saklanır ve kayda karışır. o: { zemin, duvar(v, r, y), ani: ölü bulundu (sonradan görüldü) }
export function olumKare(rig, dt, o = {}) { const A = rig.anim, { L, G, P, fk, UST } = ISK, NK = KEMIK.length, kok = rig.root.position; dt = kis(dt, 1e-4, .1); let O = A.O;
  if (!O) { const y = rig.olY || {}, yat = !!y.yatik || A.EK?.yT > .8 || (A.Y?.hal ? A.Y.m > .6 : false), ad = yat ? 'yat' : olumSec(y); O = A.O = { ad, t: 0, u: 0, q0: A.kemik.map(b => b.quaternion.clone()), h0: A.kemik[0].position.clone(), dy: 0, dus: 0, v: 0, ex: 0, ez: 0, kx: 0, kz: 0, bit: false, yy: kok.y, kal: 0 };
    if (!yat) { const k = klip(ad); let i = 0; const h = O.h0.y; while (i < k.n * .55 && k.h[i * 3 + 1] > h + .015) i++; O.u = Math.max(i / (k.n - 1) * k.s, .04); O.hx = k.h[Math.floor(O.u / k.s * (k.n - 1)) * 3]; O.hz = k.h[Math.floor(O.u / k.s * (k.n - 1)) * 3 + 2]; const g = o.zemin?.(kok.x, kok.z, kok.y + .2); O.dus = Number.isFinite(g) && kok.y - g > .35 && kok.y - g < 200 ? kok.y - g : 0; } if (o.ani) O.t = O.u = 9; }
  if (O.bit) { if (O.kok && Math.hypot(kok.x - O.kok[0], kok.y - O.kok[1], kok.z - O.kok[2]) > .02) O.bit = false; else return O; }
  O.t += dt; const U = A.U * (rig.boyS || 1), w = O.ani ? 1 : yum(0, O.ad === 'yat' ? .45 : .22, O.t);
  if (O.ad === 'yat') { // yerdeyken: baş ve kollar bırakır, göğüs çöker
    for (let i = 0; i < NK; i++) L[i].copy(O.q0[i]); P[0].copy(O.h0); fk(0); for (let i = 1; i < NK; i++) fk(i); const don = (i, x, y, z) => { _r.setFromEuler(_e.set(x * w, y * w, z * w)); G[i].premultiply(_r); L[i].copy(_q.copy(G[UST[i]]).invert().multiply(G[i])); for (let j = i; j < NK; j++) fk(j); };
    don(1, .10, 0, .05); don(4, .45, .25, 0); don(5, .30, .45, .1); }
  else { const k = klip(O.ad); O.u = Math.min(k.s, O.u + dt * HIZ); const x = O.u / k.s * (k.n - 1), i = Math.min(k.n - 2, Math.floor(x)), f = x - i; for (let b = 0; b < NK; b++) { const q = k.q[b]; L[b].fromArray(q, i * 4).slerp(_q.fromArray(q, i * 4 + 4), f); if (w < 1) L[b].copy(_q.copy(O.q0[b]).slerp(L[b], w)); }
    const h = c => k.h[i * 3 + c] * (1 - f) + k.h[i * 3 + 3 + c] * f; P[0].set(h(0) - O.hx + O.h0.x, h(1), h(2) - O.hz + O.h0.z); if (w < 1) P[0].lerpVectors(O.h0, P[0], w); fk(0); for (let i = 1; i < NK; i++) fk(i); }
  const son = O.ad === 'yat' ? O.t > .8 : O.u >= klip(O.ad).s, si = Math.sin(rig.root.rotation.y), co = Math.cos(rig.root.rotation.y), dunya = (p, out) => { _n.copy(p).applyMatrix4(A.M).multiplyScalar(rig.boyS || 1); return out.set(kok.x + O.kx + _n.x * co + _n.z * si, kok.y - O.dy + _n.y, kok.z + O.kz - _n.x * si + _n.z * co); };
  // havada vurulan önce yere iner
  if (O.dus > 0) { O.v += 11 * dt; O.dy = Math.min(O.dus, O.dy + O.v * dt); }
  if (o.zemin) { const yer = (x, z, y) => { const h = o.zemin(x, z, y + .5); return Number.isFinite(h) && Math.abs(h - (kok.y - O.dy)) < 1.2 ? h : kok.y - O.dy; };
    // yamaç: baş–ayak doğrultusundaki ve ona dik eğim
    if (O.dy >= O.dus) { dunya(P[BAS], _a); dunya(P[AYAK[0]], _b).add(dunya(P[AYAK[1]], v3())).multiplyScalar(.5); const dx = _a.x - _b.x, dz = _a.z - _b.z, l = Math.hypot(dx, dz), ww = O.ad === 'yat' ? 0 : yum(.35, 1.1, l / U * .5) * w; let hx = 0, hz = 0; if (l > .45) { const nx = dx / l, nz = dz / l, m = kis((yer(_a.x, _a.z, _a.y) - yer(_b.x, _b.z, _b.y)) / l, -.7, .7), mx = (_a.x + _b.x) / 2, mz = (_a.z + _b.z) / 2, y = kok.y - O.dy, s = kis((yer(mx - nz * .22, mz + nx * .22, y) - yer(mx + nz * .22, mz - nx * .22, y)) / .44, -.6, .6); hx = (nx * m - nz * s) * ww; hz = (nz * m + nx * s) * ww; }
      const k = 1 - Math.exp(-dt / .07); O.ex += (hx - O.ex) * k; O.ez += (hz - O.ez) * k; const ex = O.ex * co - O.ez * si, ez = O.ex * si + O.ez * co, g = Math.hypot(ex, ez); if (g > .004) { _r.setFromAxisAngle(_a.set(ez / g, 0, -ex / g), -Math.atan(g)); _r.normalize(); G[0].premultiply(_r); L[0].copy(G[0]); fk(0); for (let i = 1; i < NK; i++) fk(i); } }
    // hiçbir uç yere girmez; gövde havada da kalmaz
    let kal = -9; for (let j = 0; j < UC.length; j++) { dunya(P[UC[j]], _a); kal = Math.max(kal, yer(_a.x, _a.z, _a.y) + KAL[j] - _a.y); } kal = kal > 0 ? kal : O.ad !== 'yat' ? kal * yum(.7, 1, O.u / klip(O.ad).s) : 0; O.kal += (kal - O.kal) * (kal > O.kal ? 1 - Math.exp(-dt / .02) : 1 - Math.exp(-dt / .08)); P[0].y += O.kal / U; }
  // duvar: baş, kalça ve ayak dışarı itilir
  if (o.duvar) { let ix = 0, iz = 0; for (const [b, r] of [[BAS, .16], [0, .2], [AYAK[0], .1]]) { dunya(P[b], _a); const x = _a.x, z = _a.z; o.duvar(_a, r, kok.y - O.dy); const dx = _a.x - x, dz = _a.z - z; if (dx * dx + dz * dz < .8) { ix += dx; iz += dz; } } const e = Math.min(1, dt * 12); O.kx = kis(O.kx + ix * e, -1.2, 1.2); O.kz = kis(O.kz + iz * e, -1.2, 1.2); O.it = Math.hypot(ix, iz); }
  for (let i = 0; i < NK; i++) A.kemik[i].quaternion.copy(L[i]); _a.set(O.kx * co - O.kz * si, -O.dy, O.kx * si + O.kz * co).divideScalar(U); A.kemik[0].position.copy(P[0]).add(_a); A.hareket = O.ad === 'yat' ? 'OlumYat' : O.ad; A.x = NaN;
  if (son && O.t > 1.2 && O.dy >= O.dus && !(O.it > .01) || O.t > 6) { O.bit = true; O.kok = [kok.x, kok.y, kok.z]; } return O; }
