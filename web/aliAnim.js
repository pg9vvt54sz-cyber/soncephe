// SON CEPHE – (106, 108) Ali'nin normal hareket animasyonları: bekleme, sekiz yönlü yürüme ve koşma, depar, yerinde dönüş, kalkış ve duruş.
// Hareket motoruna karışmaz: gövdenin yerini ve yönünü okur, iskeleti ona göre kurar. Bu yüzden hiçbir klip dönüşü ya da joystick'i bekletmez; aynı kod başka oyuncularda da çalışır.
// · Çevrimler ortak adım evresinde yürür; ağırlıklar gerçek gidiş yönünü tam verecek biçimde seçilir. Evre alınan yola bağlıdır: ayak hızı gövde hızına eşittir.
// · Kalkış ve duruş klipleri yola göre, yerinde dönüş klipleri dönülen açıya göre oynar. Son sözü iki kemikli bacak IK'si ve ayak kilidi söyler.
// · Çömelme (108): A.com 0 (ayakta) – 1 (çömelik). Çömelme ve kalkma kaydının kalça yolu bu miktarı sürer; ayaktaki ve çömelik katmanlar aynı adım evresinde bu orana göre karışır.
import * as THREE from './lib/three.module.js';
import { KEMIK, KLIP, SABIT, PARMAK, KANAL, OLCEK, VERI } from './aliKlip.js';
const NK = KEMIK.length, KN = {}, V = (() => { const s = atob(VERI), b = new Uint8Array(s.length); for (let i = 0; i < s.length; i++) b[i] = s.charCodeAt(i); return new Int16Array(b.buffer); })();
const KY = NK * 4, KP = 1 / (OLCEK * 2), KC = 1 / OLCEK, KX = 2 / OLCEK, PI = Math.PI, sar = a => Math.atan2(Math.sin(a), Math.cos(a)), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
KLIP.forEach(([ad, o, n, T, D, aci]) => { const k = KN[ad] = { ad, o, n, T, D, aci: aci * PI / 180, ex: -Math.sin(aci * PI / 180), ez: Math.cos(aci * PI / 180), m: [0, 0, 0, 0] }; for (let i = 0; i < n; i++) { const s = (o + i) * KANAL + KY + 3; k.m[0] += V[s] * KP / n; k.m[1] += V[s + 2] * KP / n; k.m[2] += V[s + 3] * KP / n; k.m[3] += V[s + 5] * KP / n; } });
// (112) kalça gövdeyi ileri geri savurmaz: bu üç kaydın kalça yolu ortalamasına yaklaştırılır [yan, dikey, ileri, alçaltma]. Ayak basışları aynı kalır, bacak yeniden çözülür
for (const [ad, ...o] of [['Kos_G', 1, 1, .5, .018], ['Kos_S', 1, 1, .6], ['Kos_L', 1, 1, .6]]) { const k = KN[ad]; for (let c = 0; c < 3; c++) { let m = 0; for (let i = 0; i < k.n; i++) m += V[(k.o + i) * KANAL + KY + c] / k.n; for (let i = 0; i < k.n; i++) { const s = (k.o + i) * KANAL + KY + c; V[s] = Math.round(m + (V[s] - m) * o[c] - (c === 1 ? (o[3] || 0) / KP : 0)); } } }
// yöne göre sıralı halkalar (rad, sağ +). Sekiz yönün hepsi gerçek kayıttır. Tempo: ağır koşu; düz ileride hız arttıkça Kos_I'ye karışır
const halka = a => a.map(n => KN[n]).sort((x, y) => x.aci - y.aci), YURU = halka(['Yuru_I', 'Yuru_G', 'Yuru_S', 'Yuru_L', 'Yuru_IS', 'Yuru_IL', 'Yuru_GS', 'Yuru_GL']), KOS = halka(['Kos_I', 'Kos_G', 'Kos_S', 'Kos_L', 'Kos_IS', 'Kos_IL', 'Kos_GS', 'Kos_GL']), COM = halka(['Com_I', 'Com_G', 'Com_S', 'Com_L', 'Com_IS', 'Com_IL', 'Com_GS', 'Com_GL']);
const kanal = (k, i, c) => V[(k.o + i) * KANAL + c], yolu = (k, i) => kanal(k, i, NK * 4 + 11) * KX, evresi = (k, u) => { const i = Math.min(k.n - 2, Math.floor(u)), f = u - i; return (kanal(k, i, KY + 12) * (1 - f) + kanal(k, i + 1, KY + 12) * f) * KX - 2; };
const bul = (k, y, art) => { let i = 0; while (i < k.n - 2 && (art ? yolu(k, i + 1) < y : yolu(k, i + 1) > y)) i++; const a = yolu(k, i), b = yolu(k, i + 1); return i + (Math.abs(b - a) > 1e-6 ? kis((y - a) / (b - a), 0, 1) : 1); };
const DON = [[45, .36], [90, .52], [135, .66], [180, .78]], COMSUR = { Comel: .36, Kalk: .4 }; // yerinde dönüş: açı ve oynatma süresi (sn)

// ---- örnek toplayıcı
const Q = new Float64Array(KY), H = new Float64Array(3), B = new Float64Array(6), C = new Float64Array(2); let wq = 0, wp = 0;
function bosalt() { Q.fill(0); H.fill(0); B.fill(0); C.fill(0); wq = wp = 0; }
// w: dönüş ağırlığı · p: yer (kalça, bilek) ağırlığı · k: adım boyu çarpanı
function kat(s, w, p, k, kl) {
  for (let b = 0; b < KY; b += 4) { const i = s + b, x = V[i], y = V[i + 1], z = V[i + 2], c = V[i + 3], g = Q[b] * x + Q[b + 1] * y + Q[b + 2] * z + Q[b + 3] * c < 0 ? -w : w; Q[b] += g * x; Q[b + 1] += g * y; Q[b + 2] += g * z; Q[b + 3] += g * c; } wq += w;
  if (!p) return; const i = s + KY; wp += p; H[0] += p * V[i] * KP; H[1] += p * V[i + 1] * KP; H[2] += p * V[i + 2] * KP; C[0] += p * V[i + 9] * KC; C[1] += p * V[i + 10] * KC;
  for (let a = 0; a < 2; a++) { const j = i + 3 + a * 3; let x = V[j] * KP, z = V[j + 2] * KP; if (k !== 1) { const e = ((x - kl.m[a * 2]) * kl.ex + (z - kl.m[a * 2 + 1]) * kl.ez) * (k - 1); x += e * kl.ex; z += e * kl.ez; } B[a * 3] += p * x; B[a * 3 + 1] += p * V[j + 1] * KP; B[a * 3 + 2] += p * z; } }
function ekle(kl, u, w, p = w, k = 1, dongu = true) { if (w < .002) return; let i = Math.floor(u), f = u - i, j; if (dongu) { i = ((i % kl.n) + kl.n) % kl.n; j = (i + 1) % kl.n; } else { i = kis(i, 0, kl.n - 1); j = Math.min(i + 1, kl.n - 1); } if (f < .999) kat((kl.o + i) * KANAL, w * (1 - f), p * (1 - f), k, kl); if (f > .001) kat((kl.o + j) * KANAL, w * f, p * f, k, kl); }

// iki komşu yön: ağırlıklar, toplam adım yönü gidiş yönüyle aynı olacak biçimde
const sec = { a: null, b: null, wa: 1, wb: 0 };
function yonSec(R, t) { const n = R.length; let i = 0; while (i < n && R[i].aci <= t) i++; const a = R[(i + n - 1) % n], b = R[i % n], da = Math.abs(sar(t - a.aci)), db = Math.abs(sar(b.aci - t)), x = Math.sin(db) / a.D, y = Math.sin(da) / b.D, s = x + y; sec.a = a; sec.b = b; sec.wa = s > 1e-9 ? x / s : 1; sec.wb = 1 - sec.wa; return sec; }

// ---- küçük dönüş yardımcıları (dizide x,y,z,w)
const G = Array.from({ length: NK }, () => new Float64Array(4)), Pz = Array.from({ length: NK }, () => new Float64Array(3)), I = Object.fromEntries(KEMIK.map((k, i) => [k, i])), UST = KEMIK.map(k => SABIT.ust[k] ? I[SABIT.ust[k]] : -1), OF = KEMIK.map(k => SABIT.ofs[k] || [0, 0, 0]), PAR = SABIT.par, L = Array.from({ length: NK }, () => new Float64Array(4));
const carp = (o, a, b) => { const ax = a[0], ay = a[1], az = a[2], aw = a[3], bx = b[0], by = b[1], bz = b[2], bw = b[3]; o[0] = aw * bx + ax * bw + ay * bz - az * by; o[1] = aw * by - ax * bz + ay * bw + az * bx; o[2] = aw * bz + ax * by - ay * bx + az * bw; o[3] = aw * bw - ax * bx - ay * by - az * bz; return o; };
const tcarp = (o, a, b) => { const ax = -a[0], ay = -a[1], az = -a[2], aw = a[3], bx = b[0], by = b[1], bz = b[2], bw = b[3]; o[0] = aw * bx + ax * bw + ay * bz - az * by; o[1] = aw * by - ax * bz + ay * bw + az * bx; o[2] = aw * bz + ax * by - ay * bx + az * bw; o[3] = aw * bw - ax * bx - ay * by - az * bz; return o; };
const don = (o, q, v) => { const x = q[0], y = q[1], z = q[2], w = q[3], a = v[0], b = v[1], c = v[2], tx = 2 * (y * c - z * b), ty = 2 * (z * a - x * c), tz = 2 * (x * b - y * a); o[0] = a + w * tx + y * tz - z * ty; o[1] = b + w * ty + z * tx - x * tz; o[2] = c + w * tz + x * ty - y * tx; return o; };
const _q = new Float64Array(4), _r = new Float64Array(4), _f = [new Float64Array(4), new Float64Array(4)], _v = new Float64Array(3), _n = new Float64Array(3), _e = new Float64Array(3), _h = new Float64Array(3), yq = (o, a) => { o[0] = o[2] = 0; o[1] = Math.sin(a / 2); o[3] = Math.cos(a / 2); return o; };
const yer = i => { const p = UST[i]; don(_v, G[p], OF[i]); Pz[i][0] = Pz[p][0] + _v[0]; Pz[i][1] = Pz[p][1] + _v[1]; Pz[i][2] = Pz[p][2] + _v[2]; };
// q (dünya) kemiğinin çocuğa bakan eksenini yön'e çevirir
function cevir(q, of, l, dx, dy, dz) { don(_v, q, of); const mx = _v[0] / l, my = _v[1] / l, mz = _v[2] / l; let cx = my * dz - mz * dy, cy = mz * dx - mx * dz, cz = mx * dy - my * dx, w = 1 + mx * dx + my * dy + mz * dz; if (w < 1e-6) return; const n = Math.hypot(cx, cy, cz, w); _q[0] = cx / n; _q[1] = cy / n; _q[2] = cz / n; _q[3] = w / n; carp(q, _q, q); }
const YAN = ['Left_', 'Right_'].map((a, i) => ({ i, U: I[a + 'UpperLeg'], D: I[a + 'LowerLeg'], F: I[a + 'Foot'], T: I[a + 'Toes'], l1: Math.hypot(...OF[I[a + 'LowerLeg']]), l2: Math.hypot(...OF[I[a + 'Foot']]), hu: SABIT.diz[a + 'UpperLeg'], hd: SABIT.diz[a + 'LowerLeg'], tb: SABIT.taban[a], bn: SABIT.burun[a] })), GOV = ['Spine', 'Chest', 'UpperChest'].map(k => I[k]), KOL = ['Neck', 'Head', 'Right_Shoulder', 'Right_UpperArm', 'Right_LowerArm', 'Right_Hand'].map(k => I[k]), RH = I.Right_Hand, UC = I.UpperChest;

export function animKur(rig) {
  const A = rig.anim = { t: 0, faz: 0, x: NaN, y: 0, z: 0, wx: 0, wz: 0, bak: 0, s: 0, yon: 0, yuru: 0, kos: 0, dep: 0, tepe: 0, dur: 9, gitti: 0, sure: 0, tek: null, tekW: 0, fy: null, bir: 0, sakin: 9, don: null, donW: 0, yat: 0, off: [[0, 0], [0, 0]], iz: [[0, 0, 0, 0, 0, 0, 0], [0, 0, 0, 0, 0, 0, 0]], yk: [0, 0], brk: [0, 0], kl: [0, 0], gec: 0, ad: [0, 0], ado: [[0, 0], [0, 0]], ind: 0, el: -1, bek: 0, hareket: 'Idle', w: {}, sil: null, son: 0, tj: 1, com: 0, comH: 0, comG: null, comW: 0 };
  A.kemik = KEMIK.map(k => rig.bones[k]); A.parmak = Object.keys(PARMAK).map(k => [rig.bones[k], PARMAK[k], k[0] === 'R']).filter(p => p[0]); parmak(A, 0); rig.root.updateMatrixWorld(true); const s = new THREE.Vector3(); rig.bones.Hips.parent.getWorldScale(s); A.U = s.x / rig.root.scale.x; A.M = new THREE.Matrix4().copy(rig.root.matrixWorld).invert().multiply(rig.bones.Hips.parent.matrixWorld); // iskelet → kök
  A.M.multiply(new THREE.Matrix4().makeRotationFromQuaternion(new THREE.Quaternion(...PAR)).invert()); return A; }
function parmak(A, el) { if (A.el === el) return; A.el = el; for (const [b, q, sag] of A.parmak) b.quaternion.fromArray(q, el && sag ? 4 : 0); }

// Kök yerinde ve yönündeyken çağrılır. o: { yerde, hedef?: istenen hız (m/sn; yalnız bilen verir), sabit: yalnız bekleme duruşu, el: silah elde, comel: çömelik mi, zemin?: (x, z, y) → yer, ince: ayak kilidi ve zemin uyumu }
export function animKare(rig, dt, o = {}) {
  const A = rig.anim || animKur(rig), R = rig.root, P = R.position, psi = R.rotation.y, U = A.U * (rig.boyS || 1), yerde = o.yerde !== false; dt = kis(dt, 1e-4, .25); A.t += dt; A.son = performance.now(); parmak(A, o.el ? 1 : 0);
  let dx = P.x - A.x, dz = P.z - A.z; const d0 = Math.hypot(dx, dz); if (!(d0 < Math.max(1.3, dt * 14)) || o.sabit) { dx = dz = 0; A.wx = A.wz = 0; A.tek = A.don = null; A.tekW = A.donW = 0; A.fy = psi; A.bak = psi; A.bir = 0; A.iz[0][6] = A.iz[1][6] = 0; A.dur = 9; A.yuru = A.kos = A.dep = 0; A.off[0].fill(0); A.off[1].fill(0); A.ad.fill(0); } A.x = P.x; A.y = P.y; A.z = P.z;
  const yol = Math.hypot(dx, dz), vh = yol / dt, kw = 1 - Math.exp(-dt / .045); A.wx += (dx / dt - A.wx) * kw; A.wz += (dz / dt - A.wz) * kw; const s = A.s = Math.hypot(A.wx, A.wz), si = Math.sin(psi), co = Math.cos(psi), ile = A.wx * si + A.wz * co, sol = A.wx * co - A.wz * si;
  A.donT = Math.abs(sar(psi - A.bak)) > dt * 5 && (s > .5 || o.hedef > .5 && A.yuru > .1) ? .1 : Math.max(0, (A.donT || 0) - dt); if (s > .08) { const y = Math.atan2(-sol, ile); if (A.donT > 0 && Math.abs(A.yon) < .6) A.yon *= Math.exp(-dt / .05); else A.yon = Math.abs(sar(y - A.yon)) > 1.2 && A.donT0 ? 0 : y; A.donT0 = A.donT > 0; } /* gövde gidiş yönüne hızla dönerken (serbest koşu) araya yan koşu girmez */ const th = A.yon, atla = Math.abs(sar(th - (A.yonO ?? th))) > .9 && A.yuru > .1; A.yonO = th; const ileri = Math.abs(th) < .8, dpsi = sar(psi - A.bak); A.bak = psi;
  // yürüyüş türü: hız belirler
  const kg = 1 - Math.exp(-dt / .06); A.yuru += ((o.hedef === 0 && vh < .4 ? 0 : yum(.1, .5, s)) - A.yuru) * Math.min(1, kg * 1.6); A.kos += (Math.max(yum(1.65, 2.15, s), o.hedef > 2.6 && A.kos > .3 ? .8 : 0) - A.kos) * kg; /* koşarken yön değişince araya yürüyüş duruşu girmez */ A.dep += ((ileri ? yum(5.68, 6, s) : 0) - A.dep) * kg; A.tepe = Math.max(s, A.tepe - dt * 14); const git = A.yuru, dur0 = A.dur;
  if (vh < .12 && s < .3) { A.dur += dt; } else { if (dur0 > .1 && vh > .2) { A.gitti = 0; A.sure = 0; A.bas = true; } A.dur = 0; } A.gitti += yol; A.sure += dt;

  // çömelme / kalkma: her an ve hareket ederken de başlar, yarıda geri dönebilir; geçiş kaldığı yerden öteki kayda atlar
  const cH = o.comel && !o.sabit ? 1 : 0; if (cH !== A.comH) { A.comH = cH; const k = KN[cH ? 'Comel' : 'Kalk']; A.comG = { k, u: A.com > .001 && A.com < .999 ? bul(k, A.com, !!cH) : 0 }; if (A.tek) A.tek = null, A.tekW = 0, A.gecB = true; A.bas = false; if (o.sabit) A.com = 0, A.comG = null; }
  if (A.comG) { const g = A.comG, k = g.k; g.u = Math.min(k.n - 1, g.u + dt * (k.n - 1) / COMSUR[k.ad]); const i = Math.min(k.n - 2, Math.floor(g.u)); A.com = yolu(k, i) + (yolu(k, i + 1) - yolu(k, i)) * (g.u - i); A.comK = k; A.comU = g.u; if (g.u >= k.n - 1) { A.com = cH; A.comG = null; } }
  A.comW += ((A.comG ? 1 : 0) - A.comW) * (1 - Math.exp(-dt / .035)); const c = kis(A.com, 0, 1);

  // kalkış: duruştan ileri giderken ilk adımlar (yola göre oynar)
  if (A.bas && (A.sure > .3 || A.gitti > .7)) A.bas = false; const hd = o.hedef;
  if (A.bas && yerde && Math.abs(th) < .4 && s > .25 && (hd > 0 || A.sure > .07)) { const h = hd > 0 ? hd : s * 1.25; A.bas = false; A.tek = { k: KN[cH ? 'ComBasla' : h > 5.68 ? 'DeparBasla' : h > 2.3 ? 'KosBasla' : 'YuruBasla'], kalk: true, u: 0, y0: A.gitti, bit: cH ? 1.5 : h > 2.3 ? 2.5 : 1.7 }; A.tekW = Math.min(A.tekW, .2); }
  // duruş: motor çok kısa yolda durur; klibin son adımı kalan yola göre başlar, sonra kendi süresinde yerleşir
  if ((!A.tek || A.tek.kalk) && yerde && !A.dur1 && A.tepe > .7 && ileri && (hd === 0 && vh < A.tepe * .9 || hd === undefined && vh < A.tepe * .3)) { const k = KN[cH ? 'ComDur' : A.tepe > 5.68 ? 'DeparDur' : A.tepe > 2.4 ? 'KosDur' : 'YuruDur']; A.tek = { k, kalk: false, u: bul(k, Math.max(.05, vh * vh / 84) / U, false), t: 0 }; A.tekW = Math.min(A.tekW, .25); A.dur1 = true; if (A.tepe > 2.4) A.durG = true; } if (A.dur1 && s > .6 && vh > A.tepe * .95) A.dur1 = false; if (A.dur > .3) A.dur1 = false;
  let tekH = 0; if (A.tek) { const T = A.tek, k = T.k; if (T.kalk) { T.u = Math.max(T.u, bul(k, .012 + A.gitti / U, true)); tekH = yerde && ileri && vh > A.tepe * .55 ? 1 - yum(T.bit * .62, T.bit, A.gitti) : 0; } else { T.t += dt; T.u = Math.max(bul(k, vh * vh / 84 / U, false), T.u + dt * k.n / k.T * 1.35); T.u = Math.min(T.u, k.n - 1); tekH = hd > 0 || vh > .5 && T.t > .2 ? 0 : 1 - yum(.72, 1, T.u / (k.n - 1)); }
    A.tekW += (tekH - A.tekW) * (1 - Math.exp(-dt / (T.kalk ? T.k.ad === 'DeparBasla' ? .075 : .045 : .055))); if (T.kalk) A.faz = evresi(k, T.u); if (tekH < .01 && A.tekW < .02) { A.tek = null; A.tekW = 0; } }

  // çevrim ağırlıkları ve adım: evre alınan yolla ilerler
  const n1 = yonSec(YURU, th), ya = n1.a, yb = n1.b, wya = n1.wa, wyb = n1.wb, n2 = yonSec(KOS, th), ka = n2.a, kb = n2.b, wka = n2.wa, wkb = n2.wb, K = A.kos * (1 - c), Y = 1 - c - K, E = A.dep * .7, dK = KN.Depar;
  // Tempo ↔ koşu: ağır koşuda kısa adımlı ayrı kayıt oynar, hızlı kayıt yavaşlatılmaz
  const tJ = A.tj += (1 - yum(2.7, 4.3, s) - A.tj) * (1 - Math.exp(-dt / .09)), kD = a => a === KN.Kos_I ? a.D + (KN.Tempo.D - a.D) * tJ : a.D, kT = a => a === KN.Kos_I ? a.T + (KN.Tempo.T - a.T) * tJ : a.T;
  const n3 = yonSec(COM, th), ca_ = n3.a, cb_ = n3.b, wca = n3.wa, wcb = n3.wb;
  const izd = (a, w, D) => w * D * Math.cos(sar(a.aci - th)), Ly = izd(ya, wya, ya.D) + izd(yb, wyb, yb.D), Lk = izd(ka, wka, kD(ka)) + izd(kb, wkb, kD(kb)), Lc = c ? c * (izd(ca_, wca, ca_.D) + izd(cb_, wcb, cb_.D)) : 0, Lm = Math.max(.12, Ly * Y + K * (Lk * (1 - E) + dK.D * E) + Lc), Tm = (wya * ya.T + wyb * yb.T) * Y + K * ((wka * kT(ka) + wkb * kT(kb)) * (1 - E) + dK.T * E) + c * (wca * ca_.T + wcb * cb_.T), oran = s * Tm / (Lm * U);
  // adım sıklığı (adım/dk) insandaki gibi hızla az artar; boy geri kalanını alır. Yan ve geri adım biraz daha sıktır
  const ath = Math.abs(th), yanP = 1 + .2 * Math.sin(Math.min(ath, 1.571)) - .05 * yum(1.8, 3.1, ath), sikY = 84 + 24 * s, sikK = 150 + 9 * (s - 2.4) + 45 * E, sikC = 108 + 18 * s, sik = (sikY * Y + sikK * K + sikC * c) * yanP, adim = kis(s * 120 / sik / (Lm * U), .5, 1.52 + .28 * c);
  if (yerde) A.faz += yol / (Lm * U * adim); else A.faz += yol / (Lm * U * adim) * .12; if (A.donT > 0) A.faz += Math.min(.05, Math.abs(dpsi) * .09); A.faz -= Math.floor(A.faz); const u = A.faz * 32;
  // koşarken dönüş: gövde içeri yatar
  const donHiz = kis(-dpsi / dt, -16, 16); A.yat += (donHiz - A.yat) * (1 - Math.exp(-dt / (Math.abs(donHiz) > Math.abs(A.yat) ? .06 : .2))); const yatW = kis(Math.abs(A.yat) / 5, 0, 1) * .3 * K * (ileri ? 1 : 0);

  // yerinde dönüş: üst gövde hemen döner, ayaklar adım atarak yetişir
  if (A.fy === null) A.fy = psi; if (git > .3 || !yerde) { A.don = null; A.bir *= Math.exp(-dt / .05); A.fy = psi - A.bir; } else {
    A.bir += dpsi; A.sakin = Math.abs(dpsi) / dt > .25 ? 0 : A.sakin + dt; const f = A.bir, m = Math.abs(f);
    const der = (m + Math.min(1.6, Math.abs(dpsi) / dt * .03)) * 57.3, sinif = a => a < 68 ? 0 : a < 113 ? 1 : a < 158 ? 2 : 3, kur = (i, u, p, yo) => ({ com: cH, k: KN[(cH ? 'ComDon' : 'Don') + (yo > 0 ? 'L' : 'S') + DON[cH ? Math.min(i, 2) : i][0]], i, ac: DON[i][0], T: DON[i][1] * (m < .4 ? .85 : 1), u, p, yo }); if (A.don && A.don.com !== cH) A.don = null;
    if (!A.don && (m > .55 || m > .1 && A.sakin > .22)) A.don = kur(sinif(der), 0, 0, Math.sign(f));
    if (A.don) { let D = A.don; const top = m * 57.3 + D.ac * D.p, y = f * D.yo > 0 ? sinif(top) : 0; // dönüş büyüdüyse aynı açıdan daha büyük klibe geçilir
      if (y > D.i) { const N = kur(y, 0, 0, D.yo); N.u = bul(N.k, D.ac * D.p / N.ac, true); N.p = D.ac * D.p / N.ac; A.eskiK = D.k; A.eskiU = D.u; A.eskiW = 1; D = A.don = N; }
      const k = D.k; D.u = Math.min(k.n - 1, D.u + dt * (k.n - 1) / D.T); const i = Math.min(k.n - 2, Math.floor(D.u)), p = kis(yolu(k, i) + (yolu(k, i + 1) - yolu(k, i)) * (D.u - i), 0, 1), pay = D.p < .999 ? (p - D.p) / (1 - D.p) : 1; D.p = Math.max(D.p, p); A.bir -= A.bir * kis(pay, 0, 1); if (D.u >= k.n - 1.01) A.don = null; }
    A.bir = kis(A.bir, -3.3, 3.3); A.fy = psi - A.bir; }
  A.donW += ((A.don ? 1 - yum(.8, 1, A.don.u / (A.don.k.n - 1)) : 0) - A.donW) * (1 - Math.exp(-dt / .04)); if (A.don) A.donK = A.don.k, A.donU = A.don.u; const del = -kis(A.bir, -1.35, 1.35);

  // topla
  bosalt(); const tw = A.tek ? A.tekW : 0, gt = A.tek?.kalk ? git * yum(.06, .26, A.sure) : git, cw = (1 - tw) * gt, bw = (1 - tw) * (1 - gt), gw = bw * A.comW, dw = A.donK ? (bw - gw) * A.donW : 0; A.bek = A.dur > 5 ? Math.min(1, A.bek + dt / 1.2) : Math.max(0, A.bek - dt / .35); // uzun beklemede derin nefes
  const dd_ = bw - gw - dw; if (dd_ > .002) { const nf = A.bek, a = dd_ * (1 - c), e = dd_ * c; ekle(KN.Bekle, A.t / KN.Bekle.T * KN.Bekle.n, a * (1 - nf)); ekle(KN.Nefes, A.t / KN.Nefes.T * KN.Nefes.n, a * nf); if (e) { ekle(KN.ComBekle, A.t / KN.ComBekle.T * KN.ComBekle.n, e * (1 - nf)); ekle(KN.ComNefes, A.t / KN.ComNefes.T * KN.ComNefes.n, e * nf); } }
  if (gw > .002 && A.comK) ekle(A.comK, A.comU, gw, gw, 1, false);
  if (dw > .002) { const e = A.eskiW = (A.eskiW || 0) * Math.exp(-dt / .045); if (e > .02) ekle(A.eskiK, A.eskiU, dw * e, dw * e, 1, false); ekle(A.donK, A.donU, dw * (1 - e), dw * (1 - e), 1, false); }
  if (cw > .002) { const y = cw * Y, k = cw * K * (1 - E), e = cw * K * E, g = 1 - yatW; ekle(ya, u, y * wya, y * wya, adim, true); ekle(yb, u, y * wyb, y * wyb, adim); for (const [a, w] of [[ka, wka], [kb, wkb]]) { const t = a === KN.Kos_I ? tJ : 0; ekle(a, u, k * w * g * (1 - t), k * w * (1 - t), adim); if (t) ekle(KN.Tempo, u, k * w * g * t, k * w * t, adim); } ekle(dK, u, e * g, e, adim); if (yatW > .01) ekle(KN[A.yat > 0 ? 'DeparDonS' : 'DeparDonL'], u, (k + e) * yatW, 0); if (c) { ekle(ca_, u, cw * c * wca, cw * c * wca, adim); ekle(cb_, u, cw * c * wcb, cw * c * wcb, adim); } }
  if (tw > .002) ekle(A.tek.k, A.tek.u, tw, tw, 1, false);
  for (let i = 0; i < 3; i++) H[i] /= wp; for (let i = 0; i < 6; i++) B[i] /= wp; C[0] /= wp; C[1] /= wp;
  const w = A.w; w.bekle = bw - dw - gw; w.don = dw; w.tek = tw; w.yuru = cw * Y; w.com = c; w.cgec = gw; w.ca = ca_.ad; w.cb = cb_.ad; w.cwa = wca; w.kos = cw * K * (1 - E); w.dep = cw * K * E / .7; w.sik = s * 120 / (Lm * U * adim); w.yat = yatW * cw; w.a = K > .5 ? ka.ad : ya.ad; w.b = K > .5 ? kb.ad : yb.ad; w.wa = K > .5 ? wka : wya; w.adim = adim; w.oran = oran; w.L = Lm * U * adim;
  A.hareket = gw > .3 ? A.comK.ad : c > .5 && tw <= .4 && dw <= .3 ? git < .5 ? A.bek > .5 ? 'ComNefes' : 'ComBekle' : wca > .5 ? ca_.ad : cb_.ad : tw > .4 ? A.tek.k.ad : dw > .3 ? A.donK.ad : git < .5 ? A.bek > .5 ? 'Nefes' : 'Bekle' : yatW > .15 && s > 3 ? A.yat > 0 ? 'DeparDonS' : 'DeparDonL' : E > .35 ? 'Depar' : w.wa > .5 ? w.a : w.b;

  // yerel dönüşler → dünya (iskelet uzayı); alt gövde gövdeden del kadar geride olabilir
  for (let i = 0; i < NK; i++) { const b = i * 4, n = Math.hypot(Q[b], Q[b + 1], Q[b + 2], Q[b + 3]) || 1, l = L[i]; l[0] = Q[b] / n; l[1] = Q[b + 1] / n; l[2] = Q[b + 2] / n; l[3] = Q[b + 3] / n; }
  // yön birden tersine dönünce (geri ↔ ileri) önceki duruştan kısa sürede geçilir
  if ((atla || A.durG || A.gecB) && A.on) { A.gecB = false; A.gec = A.gect = 1; A.gecP.set(A.on); A.durG = false; } const on = A.on ||= new Float64Array(KY + 9); A.gecP ||= new Float64Array(KY + 9); if (A.gec > .02) { A.gect = Math.max(0, A.gect - dt / .15); const g = A.gec = A.gect * A.gect * (3 - 2 * A.gect), p = A.gecP; for (let i = 0; i < NK; i++) { const l = L[i], b = i * 4, m = (l[0] * p[b] + l[1] * p[b + 1] + l[2] * p[b + 2] + l[3] * p[b + 3] < 0 ? -g : g); for (let c = 0; c < 4; c++) l[c] = l[c] * (1 - g) + p[b + c] * m; const n = Math.hypot(l[0], l[1], l[2], l[3]); for (let c = 0; c < 4; c++) l[c] /= n; } for (let i = 0; i < 3; i++) H[i] += (p[KY + i] - H[i]) * g; for (let i = 0; i < 6; i++) B[i] += (p[KY + 3 + i] - B[i]) * g; }
  for (let i = 0; i < NK; i++) on.set(L[i], i * 4); on.set(H, KY); on.set(B, KY + 3);
  const cd = Math.cos(del), sd = Math.sin(del), dy = (x, z) => { _e[0] = x * cd + z * sd; _e[2] = -x * sd + z * cd; }; carp(G[0], PAR, L[0]); if (del) { carp(G[0], yq(_q, del), G[0]); dy(H[0], H[2]); H[0] = _e[0]; H[2] = _e[2]; for (let a = 0; a < 6; a += 3) { dy(B[a], B[a + 2]); B[a] = _e[0]; B[a + 2] = _e[2]; } }
  for (const y of YAN) { carp(G[y.U], G[0], L[y.U]); carp(G[y.D], G[y.U], L[y.D]); carp(_f[y.i], G[y.D], L[y.F]); }

  A.sek = (A.sek || 0) + ((A.donT > 0 && vh > 1 || atla && K > .3 || A.gec > .15 || A.tek && A.tek.kalk && (A.tek.k === KN.DeparBasla || A.tek.k === KN.ComBasla) && A.gitti < .35 ? .014 : 0) - (A.sek || 0)) * (1 - Math.exp(-dt / .03)); // koşarken ani yön değişiminde ayak yere sürtmez
  // ayak kilidi: basan ayağın yere en yakın noktası dünyada kıpırdamaz (sapma of, metre) · zemin: ayak basamağa ve yamaca oturur
  const yatay = o.ince !== false && yerde; let enAlt = 0;
  for (const y of YAN) { const a = y.i, j = a * 3, of = A.off[a], iz = A.iz[a], fq = _f[a], yerd = C[a] > .5, basik = yatay && yerd && A.sek < .006 && !A.brk[a]; if (!yerd || git < .5) A.brk[a] = 0; if (yatW > .01) B[j] += Math.sign(A.yat) * yatW * .11;
    let alt = 9, tw_ = 0; carp(_r, fq, L[y.T]); for (let i = 0; i < 3; i++) { if (i < 2) don(_v, fq, y.tb[i]); else { don(_h, _r, y.bn); _v[0] += _h[0]; _v[1] += _h[1]; _v[2] += _h[2]; } const h = _v[1] + B[j + 1]; N3[i][0] = B[j] + _v[0]; N3[i][1] = B[j + 2] + _v[2]; N3[i][2] = h; if (h < alt) alt = h; }
    for (let i = 0; i < 3; i++) { const p = N3[i], X = P.x + (p[0] * co + p[1] * si) * U, Z = P.z + (-p[0] * si + p[1] * co) * U; p[0] = X; p[1] = Z; p[2] = Math.exp(-(p[2] - alt) / .0035); tw_ += p[2]; }
    // durunca kalan sapma küçük bir adımla kapanır: sürünmez
    if (!A.ad[a] && !A.ad[1 - a] && git < .5 && dw < .2 && (tw < .5 || !A.tek.kalk) && A.dur > .015 && Math.hypot(of[0], of[1]) > (tw > .3 ? .06 : .025)) { A.ad[a] = 1e-3; A.ado[a][0] = of[0]; A.ado[a][1] = of[1]; }
    let kal = 0; if (A.ad[a]) { const t = A.ad[a] = Math.min(1, A.ad[a] + dt / .22), q = 1 - t * t * (3 - 2 * t); of[0] = A.ado[a][0] * q; of[1] = A.ado[a][1] * q; kal = Math.sin(t * PI) * Math.min(.05, .012 + Math.hypot(A.ado[a][0], A.ado[a][1]) * .15); if (t >= 1 || git > .5 || !yatay) A.ad[a] = 0; }
    else if (basik && iz[6]) { let ex = 0, ez = 0; for (let i = 0; i < 3; i++) { ex += N3[i][2] * (iz[i * 2] - N3[i][0]); ez += N3[i][2] * (iz[i * 2 + 1] - N3[i][1]); } of[0] = ex / tw_; of[1] = ez / tw_; const m = Math.hypot(of[0], of[1]), en = tw > .1 || git < .5 ? .45 : .3; if (m > en) { if (git > .5) A.brk[a] = 1; /* gövde ayağı geride bıraktı: ayak sürünmez, kalkıp yetişir */ of[0] *= en / m; of[1] *= en / m; } }
    else { const q = Math.exp(-dt * 11); of[0] *= q; of[1] *= q; }
    for (let i = 0; i < 3; i++) { iz[i * 2] = N3[i][0] + of[0]; iz[i * 2 + 1] = N3[i][1] + of[1]; } iz[6] = basik && !A.ad[a] ? 1 : 0;
    B[j] += (of[0] * co - of[1] * si) / U; B[j + 2] += (of[0] * si + of[1] * co) / U; { const h = C[a] < .5 && git > .5 && (tw < .5 || c > .5) ? Math.max(0, .013 - alt) : A.brk[a] ? .016 : 0; A.kl[a] += (h - A.kl[a]) * (1 - Math.exp(-dt / .009)); kal += Math.max(A.sek, A.kl[a], A.sek > .006 ? .012 - alt : 0); } B[j + 1] += kal; if (alt + kal < 0) B[j + 1] -= alt + kal;
    let h = 0; if (o.zemin && yatay) { const g = o.zemin(P.x + (B[j] * co + B[j + 2] * si) * U, P.z + (-B[j] * si + B[j + 2] * co) * U, P.y) - P.y; h = Math.abs(g) < .5 ? g / U : 0; } A.yk[a] += (h - A.yk[a]) * (1 - Math.exp(-dt / .05)); B[j + 1] += A.yk[a]; enAlt = Math.min(enAlt, A.yk[a]); }

  // bacak: önce kalça iki ayağa da yetişecek kadar iner, sonra diz düzlemi korunarak iki kemik oturur
  let ind = -enAlt; for (const y of YAN) { const j = y.i * 3; don(_v, G[0], OF[y.U]); const vx = B[j] - H[0] - _v[0], vy = B[j + 1] - H[1] - _v[1], vz = B[j + 2] - H[2] - _v[2], en = (y.l1 + y.l2) * (.998 - .012 * K * cw), yy = vx * vx + vz * vz; if (yy + vy * vy > en * en) ind = Math.max(ind, Math.min(.12, -vy - Math.sqrt(Math.max(en * en - yy, .01)))); }
  A.ind += (ind - A.ind) * (1 - Math.exp(-dt / (ind > A.ind ? .03 : .09 + .25 * K * cw))); H[1] -= A.ind; Pz[0][0] = H[0]; Pz[0][1] = H[1]; Pz[0][2] = H[2];
  for (const y of YAN) { const j = y.i * 3, U_ = G[y.U], D = G[y.D]; yer(y.U); const kx = Pz[y.U][0], ky = Pz[y.U][1], kz = Pz[y.U][2]; let vx = B[j] - kx, vy = B[j + 1] - ky, vz = B[j + 2] - kz; const dd = Math.hypot(vx, vy, vz), d = kis(dd, .12, (y.l1 + y.l2) * .9992); vx /= dd; vy /= dd; vz /= dd;
    don(_n, U_, y.hu); don(_e, D, y.hd); let hx = _n[0] + _e[0] * .5, hy = _n[1] + _e[1] * .5, hz = _n[2] + _e[2] * .5; const g = hx * vx + hy * vy + hz * vz; hx -= g * vx; hy -= g * vy; hz -= g * vz; const hn = Math.hypot(hx, hy, hz) || 1, ca = kis((y.l1 * y.l1 + d * d - y.l2 * y.l2) / (2 * y.l1 * d), -1, 1), sa = Math.sqrt(1 - ca * ca), e = y.l1 * sa / hn, r = y.l1 * ca, ax = vx * r + hx * e, ay = vy * r + hy * e, az = vz * r + hz * e;
    cevir(U_, OF[y.D], y.l1, ax / y.l1, ay / y.l1, az / y.l1); cevir(D, OF[y.F], y.l2, (vx * d - ax) / y.l2, (vy * d - ay) / y.l2, (vz * d - az) / y.l2); tcarp(L[y.U], G[0], U_); tcarp(L[y.D], U_, D); tcarp(L[y.F], D, _f[y.i]); }

  // üst gövde: alt gövde geride kaldıysa bel, göğüs ve omuz eşit pay alarak bakılan yöne döner
  tcarp(L[0], PAR, G[0]); let us = G[0]; for (const i of GOV) { if (del) { don(_v, [-us[0], -us[1], -us[2], us[3]], [0, 1, 0]); const h = -del / 3 / 2, sn = Math.sin(h); _q[0] = _v[0] * sn; _q[1] = _v[1] * sn; _q[2] = _v[2] * sn; _q[3] = Math.cos(h); carp(L[i], _q, L[i]); } carp(G[i], us, L[i]); us = G[i]; yer(i); } for (const i of KOL) { carp(G[i], G[UST[i]], L[i]); yer(i); }
  for (let i = 0; i < NK; i++) { const b = A.kemik[i]; if (b) b.quaternion.set(L[i][0], L[i][1], L[i][2], L[i][3]); } { const p = _v; don(p, [-PAR[0], -PAR[1], -PAR[2], PAR[3]], H); A.kemik[0].position.set(p[0], p[1], p[2]); } // kalça yeri üst düğümün çerçevesindedir
  const bk = A.silB ||= { el: new THREE.Vector3(), gog: new THREE.Matrix4(), but: new THREE.Matrix4() }; bk.el.fromArray(Pz[RH]).applyMatrix4(A.M); bk.gog.compose(_t.fromArray(Pz[UC]), _k.fromArray(G[UC]), BIR).premultiply(A.M); bk.but.compose(_t.fromArray(Pz[YAN[1].U]), _k.fromArray(G[YAN[1].U]), BIR).premultiply(A.M);
  return A;
}
const N3 = [[0, 0, 0], [0, 0, 0], [0, 0, 0]], _t = new THREE.Vector3(), _k = new THREE.Quaternion(), BIR = new THREE.Vector3(1, 1, 1);
