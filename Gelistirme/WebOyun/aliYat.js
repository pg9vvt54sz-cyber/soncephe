// SON CEPHE – (109) Ali'nin yere yatması ve sürünmesi. Ayaktaki ve çömelik motor (aliAnim.js) değişmeden durur; gövde yerdeyken iskeleti bu dosya kurar.
// · Yatma ve kalkma kaydı ayakta/çömelik duruştan başlar ve orada biter; yarıda geri dönebilir. Kalkmanın sonunda aliAnim.js devralır.
// · Sürünme evresi alınan yola, yerinde dönüş evresi dönülen açıya bağlıdır: basan dirsek ve diz yerde kaymaz. Gövde baktığı yönde kalır, klipler gidiş yönüne göre karışır.
// · Yamaç: gövde ve bacaklar göğsün, kalçanın ve ayakların altındaki yere göre ayrı ayrı eğilir.
import * as THREE from './lib/three.module.js';
import { KEMIK, SABIT, PARMAK } from './aliKlip.js'; import { olcuEkle } from './aliIsk.js';
import { YKLIP, YKANAL, YVERI } from './aliYatKlip.js';
import { animKare } from './aliAnim.js';
const NK = KEMIK.length, KY = NK * 4, PI = Math.PI, KN = {}, V = (() => { const s = atob(YVERI), b = new Uint8Array(s.length); for (let i = 0; i < s.length; i++) b[i] = s.charCodeAt(i); return new Int16Array(b.buffer); })();
YKLIP.forEach(([ad, o, n, T, D, aci]) => { KN[ad] = { ad, o, n, T, D, aci: aci * PI / 180 }; });
const sar = a => Math.atan2(Math.sin(a), Math.cos(a)), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
const halka = o => ['I', 'G', 'S', 'L', 'IS', 'IL', 'GS', 'GL'].map(y => KN[o + y]).sort((x, y) => x.aci - y.aci), SUR = halka('Sur_'), HIZ = halka('Hiz_');
// m/sn, gidiş yönüne göre (0, 45, 90, 135, 180°): normal ve hızlı sürünme
export const SURUNME = Object.freeze({ normal: [1, .86, .72, .7, .72], hizli: [1.55, 1.32, 1.06, 1, 1.1], donus: 2.3, sure: { YatCom: .75, YatDik: .92, KalkCom: .78, KalkDik: .95 } });
export const surunHizi = (yon, hizli) => { const t = hizli ? SURUNME.hizli : SURUNME.normal, a = Math.min(3.9999, Math.abs(sar(yon)) / PI * 4), i = Math.floor(a); return t[i] + (t[i + 1] - t[i]) * (a - i); };
const yuk = (k, i) => V[(k.o + i) * YKANAL + KY + 3] / 16384; // yükselme: 0 yerde, 1 kalkış duruşunda
const bul = (k, c) => { let i = 0; const in_ = yuk(k, 0) > yuk(k, k.n - 1); while (i < k.n - 2 && (in_ ? yuk(k, i + 1) > c : yuk(k, i + 1) < c)) i++; const a = yuk(k, i), b = yuk(k, i + 1); return i + (Math.abs(b - a) > 1e-5 ? kis((c - a) / (b - a), 0, 1) : 0); };

const Q = new Float64Array(KY), H = new Float64Array(3); let wT = 0;
function kat(s, w) { for (let b = 0; b < KY; b += 4) { const i = s + b, x = V[i], y = V[i + 1], z = V[i + 2], c = V[i + 3], g = Q[b] * x + Q[b + 1] * y + Q[b + 2] * z + Q[b + 3] * c < 0 ? -w : w; Q[b] += g * x; Q[b + 1] += g * y; Q[b + 2] += g * z; Q[b + 3] += g * c; } for (let i = 0; i < 3; i++) H[i] += w * V[s + KY + i] / 16384; wT += w; }
function ekle(k, u, w, dongu = true) { if (w < .002) return; let i = Math.floor(u), f = u - i, j; if (dongu) { i = ((i % k.n) + k.n) % k.n; j = (i + 1) % k.n; } else { i = kis(i, 0, k.n - 1); j = Math.min(i + 1, k.n - 1); } if (f < .999) kat((k.o + i) * YKANAL, w * (1 - f)); if (f > .001) kat((k.o + j) * YKANAL, w * f); }
// iki komşu yön: toplam yol gidiş yönüyle aynı doğrultuda kalır
function yonSec(R, t, s) { const n = R.length; let i = 0; while (i < n && R[i].aci <= t) i++; const a = R[(i + n - 1) % n], b = R[i % n], x = Math.sin(Math.abs(sar(b.aci - t))) / a.D, y = Math.sin(Math.abs(sar(t - a.aci))) / b.D, m = x + y; s.a = a; s.b = b; s.wa = m > 1e-9 ? x / m : 1; s.wb = 1 - s.wa; s.D = s.wa * a.D * Math.cos(sar(a.aci - t)) + s.wb * b.D * Math.cos(sar(b.aci - t)); return s; }
const s1 = {}, s2 = {};

const I = Object.fromEntries(KEMIK.map((k, i) => [k, i])), UST = KEMIK.map(k => SABIT.ust[k] ? I[SABIT.ust[k]] : -1), OF = KEMIK.map(k => new THREE.Vector3(...(SABIT.ofs[k] || [0, 0, 0]))), PAR = new THREE.Quaternion(...SABIT.par), PARt = PAR.clone().invert();
const L = KEMIK.map(() => new THREE.Quaternion()), G = KEMIK.map(() => new THREE.Quaternion()), Pz = KEMIK.map(() => new THREE.Vector3()), _q = new THREE.Quaternion(), _r = new THREE.Quaternion(), _e = new THREE.Euler(), _v = new THREE.Vector3(), BIR = new THREE.Vector3(1, 1, 1);
const dunyada = (i, r) => { _q.copy(G[UST[i]]); L[i].premultiply(_q).premultiply(r).premultiply(_q.invert()); }; // i kemiğini üstüne göre değil dünya ekseninde çevirir
const fk = (a, b) => { for (let i = a; i < b; i++) { G[i].copy(UST[i] < 0 ? PAR : G[UST[i]]).multiply(L[i]); if (UST[i] >= 0) Pz[i].copy(OF[i]).applyQuaternion(G[UST[i]]).add(Pz[UST[i]]); } };
const DIZ = ['Left_LowerLeg', 'Right_LowerLeg', 'Left_Foot', 'Right_Foot', 'Left_LowerArm', 'Right_LowerArm', 'Left_Hand', 'Right_Hand', 'Left_Toes', 'Right_Toes'].map(k => I[k]), KALIN = [.055, .055, .06, .06, .045, .045, .043, .043, .022, .022], GECIS = .2, BURUN = ['Left_', 'Right_'].map((a, n) => [I[a + 'Foot'], I[a + 'Toes'], new THREE.Vector3(...SABIT.burun[a]).multiplyScalar(1.15), n]); olcuEkle({ OF, BURUN });

export const yatMi = rig => (rig.anim?.Y?.hal || 0) > 0;
// yerdelik: 0 ayakta/çömelik – 1 tam yerde (kamera, çarpışma hacmi)
export const yerdelik = rig => rig.anim?.Y?.hal ? rig.anim.Y.m : 0;
export function yatBirak(rig) { const A = rig.anim, Y = A?.Y; if (Y?.hal) { Y.hal = 0; Y.m = 0; A.x = NaN; } }

// Yatma sürüyorsa iskeleti kurar ve true döner. o: animKare'nin girdileri + { yatik: yerde olmak istiyor, bas: bakışın gövdeye göre açısı (rad, sola +) }
export function yatKare(rig, dt, o) {
  const A = rig.anim, Y = A.Y ||= { hal: 0, k: null, u: 0, c: 1, m: 0, git: 0, hiz: 0, faz: 0, don: 0, dfaz: 0, dyon: 1, th: 0, bek: 0, wx: 0, wz: 0, x: 0, z: 0, psi: 0, gec: 0, sq: new Float64Array(KY), sh: new Float64Array(3), oq: new Float64Array(KY), oh: new Float64Array(3), hF: 0, h0: 0, hB: 0, hR: 0, kal: 0, bur: [0, 0], bas: 0, w: {}, hareket: '' };
  if (!Y.hal && !o.yatik) return false; dt = kis(dt, 1e-4, .25); const P = rig.root.position, psi = rig.root.rotation.y, U = A.U * (rig.boyS || 1), si = Math.sin(psi), co = Math.cos(psi);
  const gecis = ad => { if (ad) Y.k = KN[ad]; Y.gec = 1; Y.sq.set(Y.oq); Y.sh.set(Y.oh); }; // son görünen duruştan karışarak geçer
  if (!Y.hal) { // ayaktan ya da çömelikten: o anki duruş ilk karelerde yeni duruşa karışır
    for (let i = 0; i < NK; i++) A.kemik[i].quaternion.toArray(Y.oq, i * 4); _v.copy(A.kemik[0].position).applyQuaternion(PAR); Y.oh[0] = _v.x; Y.oh[1] = _v.y; Y.oh[2] = _v.z;
    Y.x = P.x; Y.z = P.z; Y.psi = psi; Y.wx = Y.wz = Y.git = Y.don = Y.hiz = Y.kal = Y.bas = Y.bek = 0; Y.ilk = true; Y.hal = 1; gecis(A.com > .5 ? 'YatCom' : 'YatDik'); Y.u = 0; Y.c = 1; }
  else if (Y.hal === 3 && o.yatik) { Y.hal = 1; gecis(o.comel || Y.k.ad === 'KalkCom' ? 'YatCom' : 'YatDik'); Y.u = bul(Y.k, Y.c); A.x = NaN; }
  else if (Y.hal < 3 && !o.yatik) { const c = Y.hal === 2 ? 0 : Y.c; Y.hal = 3; gecis(o.comel ? 'KalkCom' : 'KalkDik'); Y.u = c > .01 ? bul(Y.k, c) : 0; Y.devir = false; }

  // hız ve yön gövdenin gerçek hareketinden okunur (başka oyuncularda da aynı)
  let dx = P.x - Y.x, dz = P.z - Y.z, dp = sar(psi - Y.psi); if (Math.hypot(dx, dz) > Math.max(1.3, dt * 6)) dx = dz = dp = Y.wx = Y.wz = 0; Y.x = P.x; Y.z = P.z; Y.psi = psi; const yol = Math.hypot(dx, dz), kw = 1 - Math.exp(-dt / .05); Y.wx += (dx / dt - Y.wx) * kw; Y.wz += (dz / dt - Y.wz) * kw;
  const s = Math.hypot(Y.wx, Y.wz), dh = dp / dt; if (s > .06) { const t = Math.atan2(-(Y.wx * co - Y.wz * si), Y.wx * si + Y.wz * co), f = sar(t - Y.th); if (Y.git > .15 && Math.abs(f) > 1.9) { Y.th = t; gecis(); } /* ters yöne: ara yönlerden dolaşmaz */ else Y.th = sar(Y.th + f * (Y.git < .15 ? 1 : 1 - Math.exp(-dt / .07))); } // yön değişince kollar ve bacaklar ara yönlerden geçerek yeni yöne döner
  const v0 = surunHizi(Y.th, false), v1 = surunHizi(Y.th, true); Y.git += ((o.hedef === 0 && s < .5 ? 0 : yum(.06, .3, s)) - Y.git) * (1 - Math.exp(-dt / (s > .1 ? .09 : .1))); Y.hiz += (yum(.25, .8, (s - v0) / (v1 - v0)) - Y.hiz) * (1 - Math.exp(-dt / .1));
  Y.don += (yum(.12, .7, Math.abs(dh)) - Y.don) * (1 - Math.exp(-dt / (Math.abs(dh) > .2 ? .06 : .12))); if (Math.abs(dh) > .15) Y.dyon = Math.sign(dh);
  yonSec(SUR, Y.th, s1); yonSec(HIZ, Y.th, s2); const Lm = Math.max(.1, s1.D * (1 - Y.hiz) + s2.D * Y.hiz) * U; Y.faz += yol / Lm; Y.faz -= Math.floor(Y.faz); Y.dfaz += Math.abs(dp) / KN.YatDonL.D; Y.dfaz -= Math.floor(Y.dfaz);

  // yatma ve kalkma ilerler
  let tw = 0, dev = 0; if (Y.hal !== 2) { const k = Y.k; Y.u = Math.min(k.n - 1, Y.u + dt * (k.n - 1) / SURUNME.sure[k.ad]); const i = Math.min(k.n - 2, Math.floor(Y.u)), t = Y.u / (k.n - 1); Y.c = yuk(k, i) + (yuk(k, i + 1) - yuk(k, i)) * (Y.u - i);
    if (Y.hal === 1) { tw = 1 - yum(.78, 1, t); if (t >= 1) { Y.hal = 2; Y.c = 0; } } else { tw = 1; dev = yum(.7, 1, t); } }
  Y.m += (1 - Y.c - Y.m) * (Y.ilk ? 1 : 1 - Math.exp(-dt / .04)); Y.ilk = false; if (Y.hal === 2 && Y.git < .1 && Y.don < .1) Y.bek += dt; else Y.bek = 0; Y.nf = kis((Y.nf || 0) + (Y.bek > 4 ? dt / 1.2 : -dt / .4), 0, 1);

  // topla
  Q.fill(0); H.fill(0); wT = 0; const y = 1 - tw, g = y * Y.git, dn = y * (1 - Y.git) * Y.don, b = y - g - dn, u = Y.faz * 32;
  if (tw) ekle(Y.k, Y.u, tw, false); if (b > .002) { ekle(KN.YatBek, A.t / KN.YatBek.T * KN.YatBek.n, b * (1 - Y.nf)); ekle(KN.YatNef, A.t / KN.YatNef.T * KN.YatNef.n, b * Y.nf); } if (dn > .002) ekle(KN[Y.dyon > 0 ? 'YatDonL' : 'YatDonS'], Y.dfaz * 32, dn);
  if (g > .002) { const n = g * (1 - Y.hiz), h = g * Y.hiz; ekle(s1.a, u, n * s1.wa); ekle(s1.b, u, n * s1.wb); ekle(s2.a, u, h * s2.wa); ekle(s2.b, u, h * s2.wb); }
  for (let i = 0; i < 3; i++) H[i] /= wT; for (let i = 0; i < NK; i++) L[i].set(Q[i * 4], Q[i * 4 + 1], Q[i * 4 + 2], Q[i * 4 + 3]).normalize();
  if (Y.gec > 0) { Y.gec = Math.max(0, Y.gec - dt / GECIS); const w = Y.gec * Y.gec * (3 - 2 * Y.gec); for (let i = 0; i < NK; i++) L[i].slerp(_q.fromArray(Y.sq, i * 4), w); for (let i = 0; i < 3; i++) H[i] += (Y.sh[i] - H[i]) * w; }
  for (let i = 0; i < NK; i++) L[i].toArray(Y.oq, i * 4); Y.oh.set(H);
  A.t += dt; A.son = performance.now(); const W = Y.w; W.gec = tw; W.git = g; W.don = dn; W.bek = b; W.hiz = Y.hiz; W.a = s1.a.ad; W.b = s1.b.ad; W.wa = s1.wa; W.L = Lm; Y.s = s;
  Y.hareket = tw > .4 ? Y.k.ad : g > .4 ? (Y.hiz > .5 ? s2.wa > .5 ? s2.a : s2.b : s1.wa > .5 ? s1.a : s1.b).ad : dn > .3 ? Y.dyon > 0 ? 'YatDonL' : 'YatDonS' : Y.nf > .5 ? 'YatNef' : 'YatBek'; A.hareket = Y.hareket;

  // yer: göğüs, kalça, ayaklar ve iki yan (m, köke göre). Basamak kenarı 45 cm'den yüksekse sayılmaz
  const yk = 1 - Y.c, sm = 1 - Math.exp(-dt / .07); let eU = 0, eL = 0, eR = 0;
  if (o.zemin && yk > .01) { const z = (x, i) => { const h = o.zemin(P.x + x * co + i * si, P.z - x * si + i * co, P.y + .1) - P.y; return Math.abs(h) < .55 ? h : null; }, zF = z(0, .62), z0 = z(0, .1), zB = z(0, -.75), a = z(.3, .2), c = z(-.3, .2), h0 = z0 ?? 0;
    Y.h0 += (h0 - Y.h0) * sm; Y.hF += ((zF ?? h0) - h0 - Y.hF) * sm; Y.hB += (h0 - (zB ?? h0) - Y.hB) * sm; Y.hR += ((a !== null && c !== null ? a - c : 0) - Y.hR) * sm; eU = kis(Math.atan2(Y.hF, .52), -.75, .75) * yk; eL = kis(Math.atan2(Y.hB, .85), -.75, .75) * yk; eR = kis(Math.atan2(Y.hR, .6), -.7, .7) * yk; }
  else { Y.h0 *= 1 - sm; Y.hF *= 1 - sm; Y.hB *= 1 - sm; Y.hR *= 1 - sm; }
  const e0 = (eU + eL) / 2; _r.setFromEuler(_e.set(-e0, 0, eR, 'YXZ')); L[0].premultiply(PAR).premultiply(_r); _v.set(0, H[1], 0).applyQuaternion(_r); H[0] += _v.x * yk; H[1] += (_v.y - H[1]) * yk + Y.h0 * yk / U; H[2] += _v.z * yk; L[0].premultiply(PARt); Pz[0].set(H[0], H[1], H[2]); G[0].copy(PAR).multiply(L[0]);
  const eF = kis(eU - eL, -.7, .7) / 2; if (Math.abs(eF) > .002) { dunyada(I.Spine, _r.setFromEuler(_e.set(-eF, 0, 0))); dunyada(I.Left_UpperLeg, _r.setFromEuler(_e.set(eF, 0, 0))); dunyada(I.Right_UpperLeg, _r); }
  Y.bas += (kis(sar(o.bas || 0), -.95, .95) * yk - Y.bas) * (1 - Math.exp(-dt / .06)); fk(1, I.Neck); fk(I.Neck, I.Neck + 1); if (Math.abs(Y.bas) > .002) { dunyada(I.Neck, _r.setFromEuler(_e.set(0, Y.bas * .4, 0))); fk(I.Neck, I.Neck + 1); dunyada(I.Head, _r.setFromEuler(_e.set(0, Y.bas * .6, 0))); } fk(1, NK);
  // dirsek, el, diz ya da ayak yere girecekse (tümsek, iki duruş arasındaki geçiş) gövde o kadar yükselir
  let gir = -.018; const gz = o.zemin && o.ince !== false && yk > .5, gc = tw > 0 || Y.gec > 0; if (!gz && !gc) gir = 0; else for (let j = 0; j < 10; j++) { const p = Pz[DIZ[j]], h = gz ? o.zemin(P.x + (p.x * co + p.z * si) * U, P.z + (-p.x * si + p.z * co) * U, P.y + .1) - P.y : 0; if (Math.abs(h) < .55) gir = Math.max(gir, h + KALIN[j] - p.y * U); } Y.kal += (Math.min(gir, gc ? .4 : .14) - Y.kal) * (gir > Y.kal && gc ? 1 : 1 - Math.exp(-dt / (gir > Y.kal ? .04 : gc ? .03 : .09))); if (Math.abs(Y.kal) > 1e-4) for (const p of Pz) p.y += Y.kal / U;
  if (yk > .15) for (const [f, t, b, n] of BURUN) { const p = Pz[f]; _v.copy(b).applyQuaternion(G[t]).add(Pz[t]); const dz = _v.z - p.z, h = gz ? o.zemin(P.x + (_v.x * co + _v.z * si) * U, P.z + (-_v.x * si + _v.z * co) * U, P.y + .1) - P.y : 0, g = (Math.abs(h) < .55 ? h : 0) + .012 - _v.y * U; const ac = g > 0 && Math.abs(dz) > .02 ? kis(g / U / -dz, -.6, .6) * yum(.15, .6, yk) : 0; Y.bur[n] += (ac - Y.bur[n]) * (1 - Math.exp(-dt / (Math.abs(ac) > Math.abs(Y.bur[n]) ? .012 : .05))); if (Math.abs(Y.bur[n]) > .002) { dunyada(f, _r.setFromEuler(_e.set(Y.bur[n], 0, 0))); fk(f, t + 1); } } // bot burnu yere girmez: bilek kalkar

  // kalkmanın sonu: ayaktaki motor çalışmaya başlar ve pay pay devralır
  if (dev > 0) { const kal = 1 - dev; if (!Y.devir) { Y.devir = true; A.x = NaN; A.com = A.comH = o.comel ? 1 : 0; A.comG = null; A.comW = 0; A.gec = 0; }
    animKare(rig, dt, o); const p = A.kemik[0].position; _v.copy(Pz[0]).applyQuaternion(PARt); p.lerp(_v, kal); for (let i = 0; i < NK; i++) { A.kemik[i].quaternion.slerp(L[i], kal); L[i].copy(A.kemik[i].quaternion); } Pz[0].copy(p).applyQuaternion(PAR); fk(0, NK);
    let g = 0; for (let j = 0; j < 10; j++) { const i = DIZ[j], k = j === 2 || j === 3 ? .06 + .062 * dev : KALIN[j]; g = Math.max(g, k - Pz[i].y * U); } if (g > 0) { for (const q of Pz) q.y += g / U; p.copy(Pz[0]).applyQuaternion(PARt); } // karışırken ayak yere girmez
    if (Y.u >= Y.k.n - 1) { Y.hal = 0; Y.m = 0; } }
  else { for (let i = 0; i < NK; i++) A.kemik[i].quaternion.copy(L[i]); A.kemik[0].position.copy(Pz[0]).applyQuaternion(PARt); A.x = P.x; A.y = P.y; A.z = P.z; if (A.el !== (o.el ? 1 : 0)) { A.el = o.el ? 1 : 0; for (const [k, q, sag] of A.parmak) k.quaternion.fromArray(q, A.el && sag ? 4 : 0); } }
  const B = A.silB ||= { el: new THREE.Vector3(), gog: new THREE.Matrix4(), but: new THREE.Matrix4() }; B.el.copy(Pz[I.Right_Hand]).applyMatrix4(A.M); B.gog.compose(Pz[I.UpperChest], G[I.UpperChest], BIR).premultiply(A.M); B.but.compose(Pz[I.Right_UpperLeg], G[I.Right_UpperLeg], BIR).premultiply(A.M); Y.egim = eU * (1 - dev); return true;
}
