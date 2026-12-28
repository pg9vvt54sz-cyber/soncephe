// SON CEPHE – (98) yatarken ve yürürken yerden alma, alçak tavan altında kalkmama, ölünce kol-bacak-başın fizikle düşmesi.
// Oyuncu, takım arkadaşı ve rakipte aynı kod çalışır; ağa ek veri gitmez.
import * as THREE from './lib/three.module.js';
import { EN98, BOS98, kolIK, dirsek, dondur } from './kavrama.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, kis = (x, a, b) => x < a ? a : x > b ? b : x, ss = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
const _a = new V3(), _b = new V3(), _c = new V3(), _d = new V3(), _n = new V3(), _q = new Q4(), _qr = new Q4();

// ---- yerden alma: yatarken ya da yürürken durmadan, boş el eşyaya uzanıp geri gelir. Ayaktayken durup alma gerçek kayıtla oynar (Pickup)
const YERDEN = /^(Prone_|Walk_|Run_|Sprint_|Rifle_Sprint|Crouch_Walk)/;
export function al98(rig, x, y, z, sure) { if (!rig?.bones?.Left_Hand) return false; rig.al98 = { t: 0, x, y, z, sure }; return true; } // sure: (129) Ali'de hareketin süresi (aliAl.js)
const uzan = (rig, T, dt, lod, klip) => { const A = rig.al98; if (!A) return; klip = rig.curName || klip; /* yatmaya geçerken de sayılır */ const yat = klip.startsWith('Prone'), sure = yat ? .95 : .62; A.t += dt; const u = A.t / sure; if (u >= 1 || !YERDEN.test(klip) || rig.nisanda) { rig.al98 = null; return; } if (lod > 1) return;
  const w = ss(0, .38, u) * (1 - ss(.52, 1, u)), B = rig.bones, bos = rig.holstered || rig.yok, y = bos && !yat ? 'Right' : 'Left', sg = y === 'Left' ? 1 : -1, e = T.el[y]; if (!e?.U || w < .005) return;
  rig.root.updateMatrixWorld(true); rig.root.getWorldQuaternion(_qr);
  // baş ve (silah elde değilse) sırt eşyaya döner
  B.Head.getWorldPosition(_a); _b.set(A.x - _a.x, 0, A.z - _a.z).applyQuaternion(_q.copy(_qr).invert()); const yon = _b.lengthSq() > .01 ? kis(Math.atan2(_b.x, Math.max(_b.z, .15)), -.7, .7) : 0; dondur(B.Head, _n.set(0, 1, 0), yon * w * .7); dondur(B.Head, _n.set(1, 0, 0).applyQuaternion(_qr), (yat ? .22 : .42) * w);
  if (bos && !yat) dondur(B.Spine, _n.set(1, 0, 0).applyQuaternion(_qr), .38 * w);
  const Q = [e.S, e.U, e.F, e.H].map(b => b && b.quaternion.clone()); e.U.getWorldPosition(_a); _c.set(A.x, A.y + .07, A.z); _d.subVectors(_c, _a); const kol = T.kolB * .97, L = _d.length();
  if (yat) { _d.y = 0; const l = _d.length() || 1; _b.set(0, 0, 1).applyQuaternion(_qr); if (_d.dot(_b) / l < .25) _d.addScaledVector(_b, l); /* arkadaki eşyaya kol geriye bükülmez */ _d.normalize(); const h = _a.y - rig.root.position.y - .05; _d.multiplyScalar(Math.min(l, Math.sqrt(Math.max(.05, kol * kol - h * h)))); _c.copy(_a).add(_d); _c.y = rig.root.position.y + .05 + Math.sin(Math.min(1, u / .38) * Math.PI) * .09; /* el yerden hafif kalkarak gider */ }
  else { if (L > kol) _d.multiplyScalar(kol / L); _d.y = Math.min(_d.y, -kol * 1.15); _b.set(sg * .16, 0, .30).applyQuaternion(_qr); _d.x = _d.x * .5 + _b.x; _d.z = _d.z * .5 + _b.z; _d.normalize().multiplyScalar(kol); _c.copy(_a).add(_d); }
  const hd = _c.clone(); kolIK(e.U, e.F, e.H, hd); dirsek(e.U, e.F, e.H, _n.set(sg, yat ? .25 : -.1, -.35).applyQuaternion(_qr).clone()); kolIK(e.U, e.F, e.H, hd); [e.S, e.U, e.F, e.H].forEach((b, i) => { if (b) b.quaternion.copy(Q[i].slerp(b.quaternion, w)); }); (e.S || e.U).updateMatrixWorld(true); };
EN98.push(uzan); BOS98.push((rig, T, dt, lod, klip) => { geri98(rig); const A = rig.al98; if (!A) return; const L = A.k ||= [rig.bones.Head, rig.bones.Spine, ...['S', 'U', 'F', 'H'].flatMap(k => [T.el.Left[k], T.el.Right[k]])].filter(Boolean).map(b => ({ b, a: new Q4(), y: new Q4() })); for (const o of L) o.a.copy(o.b.quaternion); uzan(rig, T, dt, lod, klip); for (const o of L) o.y.copy(o.b.quaternion); rig.alG98 = L; });
// silahsız kişide uzanmanın yazdığı duruş sıradaki kareden önce geri alınır
function geri98(rig) { const L = rig.alG98; if (!L) return; rig.alG98 = null; for (const o of L) if (o.b.quaternion.equals(o.y)) o.b.quaternion.copy(o.a); }

// ---- başın üstünde yer var mı: duruş boyları (m) çömelme, yatma ve ayakta
export const BOY98 = [1.62, 1.25, .75];
export function yerVar98(kutular, tavan, p, r, s) { const u = p.y + BOY98[s]; for (const b of kutular) if (!b.ray && b.y0 != null && b.y0 > p.y + .3 && b.y0 < u && b.h > p.y + .4 && p.x > b.x0 - r && p.x < b.x1 + r && p.z > b.z0 - r && p.z < b.z1 + r) return false; return !(tavan != null && tavan < u); }

// ---- ölünce fizik: düşme klibi gövdeyi yere indirir; kollar, bacaklar ve baş gevşer, yerçekimiyle zemine, basamağa ya da duvara göre düşer ve orada kalır.
// Aynı anda en çok EN kişi hesaplanır; yerleşen bir daha hesaplanmaz, yalnız son duruşu yazılır.
const EN = 3, G = 9.8, UZUV = [['Left_UpperArm', 'Left_LowerArm', 'Left_Hand', .05, 0], ['Right_UpperArm', 'Right_LowerArm', 'Right_Hand', .05, 0], ['Left_UpperLeg', 'Left_LowerLeg', 'Left_Foot', .075, 1], ['Right_UpperLeg', 'Right_LowerLeg', 'Right_Foot', .075, 1]];
let hak = EN, calisan = 0; export const dusBasla98 = () => { hak = EN; calisan = 0; }, dusSay98 = () => calisan;
export function dusSil98(rig) { if (!rig.dus98) return; dusOnce98(rig); rig.dus98 = null; }
// karıştırıcıdan önce: fiziğin yazdığı duruş geri alınır (karıştırıcı değişmeyen kemiği yeniden yazmaz)
export function dusOnce98(rig) { geri98(rig); const D = rig.dus98; if (!D?.on) return; D.on = false; for (const o of D.K) if (o.b.quaternion.equals(o.y)) o.b.quaternion.copy(o.a); }
function cevir(b, c, hedef, w = 1) { b.getWorldPosition(_a); c.getWorldPosition(_b).sub(_a).normalize(); _c.subVectors(hedef, _a).normalize(); const a = Math.acos(kis(_b.dot(_c), -1, 1)); if (a < 1e-3) return; _n.crossVectors(_b, _c); if (_n.lengthSq() < 1e-10) return; dondur(b, _n.normalize().clone(), a * w); }
export function dusKare98(rig, dt, C) { // C: { zemin(x, z, y), collide(v, r, y) }
  const B = rig.bones, a = rig.cur; if (!B?.Head || !B.Left_Foot || !a) return; let D = rig.dus98; const sr = a.getClip().duration, u = rig.curName === 'Prone_Idle' ? sr : a.time; /* yaralıyken ölen zaten yerdedir */
  if (!D) { const K = [...UZUV.flatMap(q => [q[0], q[1]]), 'Neck'].map(n => B[n]).filter(Boolean).map(b => ({ b, a: new Q4(), y: new Q4() })); if (K.length < 9) return; D = rig.dus98 = { K, on: false, t: 0, s: null, bit: false, dur: 0 }; }
  for (const o of D.K) o.a.copy(o.b.quaternion);
  if (D.bit) { for (const o of D.K) { o.b.quaternion.copy(o.y); } D.on = true; rig.root.updateMatrixWorld(true); return; }
  if (u < sr * .38 && !D.s || hak <= 0 && !D.s) return; hak--; calisan++; dt = Math.min(dt, .05); D.t += dt; rig.root.updateMatrixWorld(true);
  const hd = UZUV.map(q => [0, 1, 2].map(i => B[q[i]].getWorldPosition(new V3()))), ust = Math.max(rig.root.position.y, B.Hips.getWorldPosition(_d).y - .2) + .25;
  if (!D.s) { D.s = UZUV.map((q, i) => ({ p: [hd[i][1].clone(), hd[i][2].clone()], o: null, L: [hd[i][0].distanceTo(hd[i][1]), hd[i][1].distanceTo(hd[i][2])] })); D.e = hd.map(h => h.map(v => v.clone())); }
  const cek = 26 * (1 - ss(.15, .8, D.t)) + (D.t < 1.2 ? 1.2 : .15); let hiz = 0; // kas gücü: önce klibi izler, sonra gevşer
  UZUV.forEach((q, i) => { const S = D.s[i], bc = q[4], r = q[3], ank = hd[i][0], ek = D.e[i]; S.v ||= [hd[i][1].clone().sub(ek[1]).divideScalar(dt).clampLength(0, 4), hd[i][2].clone().sub(ek[2]).divideScalar(dt).clampLength(0, 4)];
    const eski = [S.p[0].clone(), S.p[1].clone()]; S.p.forEach((p, k) => { S.v[k].y -= G * dt; S.v[k].multiplyScalar(Math.exp(-dt * 3.2)); p.addScaledVector(S.v[k], dt); p.lerp(hd[i][k + 1], 1 - Math.exp(-dt * cek)); });
    for (let n = 0; n < 4; n++) { const [e, h] = S.p; _d.subVectors(e, ank); if (_d.lengthSq() < 1e-8) _d.set(0, -1, 0); _a.subVectors(hd[i][1], ank).normalize(); _d.normalize(); const ac = _d.angleTo(_a), en = bc ? .55 : 1.05; /* eklem sınırı: klipteki yönden en çok bu kadar sapar */ if (ac > en) { _n.crossVectors(_a, _d).normalize(); _d.copy(_a).applyAxisAngle(_n, en); } e.copy(ank).addScaledVector(_d, S.L[0]);
      _b.subVectors(h, e); _a.subVectors(hd[i][2], hd[i][1]).normalize(); if (_b.lengthSq() < 1e-8) _b.copy(_a); _b.normalize(); const a2 = _b.angleTo(_a), e2 = bc ? .7 : 1.2; if (a2 > e2) { _n.crossVectors(_a, _b).normalize(); _b.copy(_a).applyAxisAngle(_n, e2); } h.copy(e).addScaledVector(_b, S.L[1]);
      for (const p of S.p) { const z = C.zemin(p.x, p.z, ust) + r; if (p.y < z) p.y = z; if (n === 3) { _c.copy(p); C.collide(_c, r, p.y); const dx = _c.x - p.x, dz = _c.z - p.z; if (dx * dx + dz * dz < .2) { p.x = _c.x; p.z = _c.z; } } } }
    S.p.forEach((p, k) => { S.v[k].subVectors(p, eski[k]).divideScalar(dt).clampLength(0, 6); if (p.y < C.zemin(p.x, p.z, ust) + r + .006) { S.v[k].x *= .55; S.v[k].z *= .55; } hiz = Math.max(hiz, S.v[k].length()); });
    D.e[i] = hd[i]; const U = B[q[0]], F = B[q[1]], H = B[q[2]]; cevir(U, F, S.p[0]); cevir(F, H, S.p[1]); });
  { const w = ss(.2, 1, D.t), H = B.Head.getWorldPosition(_d).clone(), z = C.zemin(H.x, H.z, ust) + .10, N = B.Neck.getWorldPosition(new V3()), L = H.distanceTo(N), dy = kis(z - H.y, -L * .55, L * .55); if (Math.abs(dy) > .004) { H.y += dy; cevir(B.Neck, B.Head, H, w); } } // baş yere değer, havada ya da gömülü kalmaz
  for (const o of D.K) o.y.copy(o.b.quaternion); D.on = true; D.dur = hiz < .12 ? D.dur + dt : 0; if (D.t > 1 && u >= sr - .02 && D.dur > .3 || D.t > 4) D.bit = true; }
