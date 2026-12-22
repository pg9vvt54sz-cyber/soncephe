// SON CEPHE – bıçak hareketleri: çekiş, bekleme, iki farklı hafif savuruş, ağır saplama, inceleme. Özgün eğriler; klip dosyası yok.
// Birinci şahıs: kamera uzayında el yolu. Üçüncü şahıs: aynı vuruşun kök uzayındaki yolu sağ kola iki kemikli IK ile oturtulur (kavrama.js), gövde de döner.
import * as THREE from './lib/three.module.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, M4 = THREE.Matrix4, PI = Math.PI, clamp = (x, a, b) => x < a ? a : x > b ? b : x, ss = (a, b, x) => { x = clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
// süre (sn), vuruş anı (oran), hasar çarpanı sunucuda: mac.js vur() "bicak"
export const VURUS = { sag: { T: .50, an: .30, erim: 2.3 }, sol: { T: .50, an: .30, erim: 2.3 }, agir: { T: .98, an: .37, erim: 2.0, ag: 1 }, cek: { T: .62 }, bak: { T: 3.4 } };
export const KLIP = { sag: 'Knife_Attack', sol: 'Knife_Slash_L', agir: 'Knife_Stab' };
// anahtarlar: [t, x, y, z, eğim, dönüş, yatış] – ilk ve son satır bekleme pozudur
const D0 = [.165, -.165, -.40, -.42, .42, -.18], T0 = [.130, -.100, -.38, -.93, -2.16, 3.14];
const DUZ = {
  cek: [[0, .30, -.52, -.22, .9, -.5, .9], [.34, .20, -.24, -.36, -.1, -.1, .5], [.60, .145, -.130, -.42, -.62, .52, -.32], [1, ...D0]],
  // sağdan sola: önce omza doğru toplanır, sonra gövdenin önünü keser
  sag: [[0, ...D0], [.16, .250, -.075, -.37, -.55, -.35, .70], [.25, .190, -.080, -.43, -.40, .05, 1.05], [.33, .050, -.090, -.46, -.32, .50, 1.25], [.42, -.090, -.120, -.44, -.28, 1.00, 1.30], [.55, -.150, -.170, -.40, -.25, 1.30, 1.10], [.76, .050, -.200, -.38, -.32, .90, .30], [1, ...D0]],
  // soldan sağa ters savuruş: elin sırtı önde
  sol: [[0, ...D0], [.17, -.110, -.105, -.38, -.25, 1.45, -.80], [.25, -.080, -.100, -.43, -.30, 1.35, -1.00], [.33, .050, -.100, -.46, -.36, 1.05, -1.10], [.42, .170, -.115, -.44, -.42, .65, -1.10], [.55, .245, -.145, -.40, -.44, .38, -.90], [.78, .220, -.170, -.39, -.42, .36, -.40], [1, ...D0]],
  // ağır: geriye çekilir, kısa bekler, ileri saplar, titrer ve geri alınır
  agir: [[0, ...D0], [.17, .200, -.115, -.31, -.38, .30, -.10], [.28, .215, -.100, -.275, -.34, .28, -.05], [.36, .075, -.085, -.46, -.32, .42, .10], [.42, .045, -.085, -.510, -.28, .42, .15], [.55, .048, -.092, -.500, -.27, .44, .16], [.78, .150, -.150, -.40, -.36, .40, -.10], [1, ...D0]],
  bak: [[0, ...D0], [.12, .085, -.090, -.38, -.62, 1.10, -.25], [.36, .070, -.075, -.36, -.55, 1.25, .30], [.50, .075, -.080, -.36, -.85, .90, 1.30], [.70, .065, -.075, -.36, -.80, 1.00, 1.75], [.86, .110, -.115, -.38, -.60, .75, .60], [1, ...D0]]
};
// karambit (ters tutuş): halka sağda işaret parmağında, namlu serçe parmağın yanından sola ve öne kıvrılır
const TERS = {
  cek: [[0, .28, -.46, -.24, -.2, -2.9, 2.6], [.34, .18, -.18, -.35, -.6, -2.4, 2.9], [.60, .115, -.070, -.39, -.98, -2.08, 3.20], [1, ...T0]],
  sag: [[0, ...T0], [.16, .260, -.045, -.36, -.90, -2.60, 3.00], [.25, .180, -.055, -.42, -.80, -2.35, 3.10], [.33, .030, -.070, -.46, -.70, -2.10, 3.20], [.42, -.110, -.100, -.44, -.60, -1.80, 3.30], [.55, -.170, -.140, -.40, -.55, -1.60, 3.30], [.76, .030, -.140, -.38, -.80, -2.00, 3.20], [1, ...T0]],
  sol: [[0, ...T0], [.17, -.090, -.030, -.37, -1.15, -1.70, 3.00], [.25, -.060, -.040, -.43, -1.00, -1.90, 2.70], [.33, .060, -.070, -.46, -.60, -2.40, 2.30], [.42, .170, -.100, -.43, -.30, -2.80, 2.10], [.55, .230, -.135, -.39, -.35, -2.90, 2.20], [.78, .190, -.125, -.38, -.75, -2.40, 2.80], [1, ...T0]],
  // ters tutuşta ağır vuruş yukarıdan aşağı iner
  agir: [[0, ...T0], [.17, .150, .010, -.34, -.50, -2.50, 2.90], [.28, .155, .035, -.32, -.32, -2.60, 2.85], [.36, .060, -.040, -.48, -.95, -2.50, 2.90], [.42, .040, -.090, -.52, -1.15, -2.45, 2.95], [.55, .044, -.100, -.51, -1.16, -2.44, 2.95], [.78, .110, -.125, -.41, -.95, -2.25, 3.05], [1, ...T0]],
  bak: [[0, ...T0], [.10, .065, -.045, -.37, -.60, -1.80, 3.14], [.24, .060, -.035, -.36, -.45, -1.68, 3.14], [.62, .060, -.035, -.36, -.45, -1.68, 3.14], [.78, .045, -.045, -.35, -.75, -1.75, 2.70], [.88, .100, -.075, -.37, -.88, -2.00, 3.00], [1, ...T0]]
};
// Catmull-Rom (zamana göre teğet): duruşlarda yumuşak, vuruşta hızlı
function ornek(A, t, o) { let i = 0; const n = A.length; while (i < n - 2 && t > A[i + 1][0]) i++; const a = A[i], b = A[i + 1], h = b[0] - a[0], u = clamp((t - a[0]) / h, 0, 1), p = A[i - 1] || a, q = A[i + 2] || b, u2 = u * u, u3 = u2 * u; for (let j = 1; j < 7; j++) { const m0 = i ? (b[j] - p[j]) / (b[0] - p[0]) * h : 0, m1 = i < n - 2 ? (q[j] - a[j]) / (q[0] - a[0]) * h : 0; o[j - 1] = (2 * u3 - 3 * u2 + 1) * a[j] + (u3 - 2 * u2 + u) * m0 + (-2 * u3 + 3 * u2) * b[j] + (u3 - u2) * m1; } return o; }
const P = [0, 0, 0, 0, 0, 0], _e = new THREE.Euler(), _q = new Q4(), _v = new V3(), _1 = new V3(1, 1, 1), _m = new M4(), _n = new M4();
// st: { k, t (0-1), tur, ters, yur (yürüme payı), kos, faz, sn } → el: el/bıçak matrisi (kamera uzayı)
export function fppPoz(st, el) { const S = st.ters ? TERS : DUZ, B = st.ters ? T0 : D0; if (st.k && S[st.k]) ornek(S[st.k], st.t, P); else for (let j = 0; j < 6; j++) P[j] = B[j]; const s = st.sn, y = st.yur || 0, k = st.kos || 0, w = st.k && st.k !== 'bak' ? .25 : 1;
  P[0] += (Math.sin(s * 1.1) * .0016 + Math.sin(st.faz) * (.006 * y + .016 * k)) * w; P[1] += (Math.sin(s * 1.7) * .0022 - Math.abs(Math.cos(st.faz)) * (.007 * y + .018 * k) - .03 * k) * w; P[3] += (Math.sin(s * 1.3 + 1) * .010 + Math.sin(st.faz * 2) * .03 * k + .22 * k) * w; P[5] += Math.sin(st.faz) * .05 * (y + k) * w;
  return el.compose(_v.set(P[0], P[1], P[2]), _q.setFromEuler(_e.set(P[3], PI + P[4], P[5], 'YXZ')), _1); }
// incelemede bıçağın elin içindeki hareketi. Karambit: işaret parmağındaki halkada döner; kelebek: kollar açılır, namlu döner. Dönüş: parmakların açılması (0-1)
export function incele(st, w, el, out) { out.copy(el); let ac = 0; const t = st.k === 'bak' ? st.t : st.k === 'cek' ? .1 + st.t * .55 : -1, kol = w.userData.kol || [];
  if (st.tur === 'karambit') { const a = st.k === 'bak' ? PI * 2 * (3 * ss(.20, .60, t) + ss(.80, .93, t)) : st.k === 'cek' ? -PI * 2 * (1 - ss(.05, .62, st.t)) : 0, h = st.k === 'bak' ? ss(.15, .21, t) * (1 - ss(.60, .67, t)) + ss(.77, .81, t) * (1 - ss(.93, .97, t)) : st.k === 'cek' ? 1 - ss(.55, .72, st.t) : 0; ac = h; if (a) out.multiply(_m.makeTranslation(0, .018, .0705)).multiply(_n.makeRotationX(a)).multiply(_m.makeTranslation(0, -.018, -.0705)); }
  if (kol.length) { let a = 0, b = 0, r = 0; const f = st.k === 'bak' ? t : st.k === 'cek' ? st.t : -1; if (f >= 0) { const [x0, x1, x2, x3] = st.k === 'bak' ? [.16, .34, .42, .60] : [-.2, -.1, .10, .62]; a = PI * ss(x0, x1, f) * (1 - ss(x2, x3, f)); b = 0; r = st.k === 'bak' ? 1.5 * Math.sin(PI * ss(.18, .58, f)) + .5 * Math.sin(PI * ss(.30, .46, f)) : 0; ac = ss(x0, x0 + .05, f) * (1 - ss(x3 - .02, x3 + .06, f)) * .75; }
    kol[0].rotation.x = -a; kol[1].rotation.x = b; if (r) out.multiply(_m.makeTranslation(0, .0094, .02)).multiply(_n.makeRotationX(r)).multiply(_m.makeTranslation(0, -.0094, -.02)); }
  return ac; }
// kamera tepkisi (radyan): vuruş yönünde küçük savrulma, saplamada ileri itme
export function kameraTep(st, isabet, o) { o.x = o.y = o.z = 0; if (!st.k || st.k === 'bak' || st.k === 'cek') return o; const t = st.t, a = ss(.12, .26, t) * (1 - ss(.30, .46, t)), b = ss(.30, .42, t) * (1 - ss(.46, .85, t)); const y = st.k === 'sag' ? 1 : st.k === 'sol' ? -1 : 0; o.y = y * (-.006 * a + .014 * b); o.z = y * (.004 * a + .016 * b); o.x = st.k === 'agir' ? .012 * a - .024 * b : -.006 * b; if (isabet > 0) { o.x += Math.sin(isabet * 60) * .010 * isabet; } return o; }

// ---------------------------------------------------------------- üçüncü şahıs: sağ elin kök uzayındaki yolu (omza göre, metre; +Z ileri, +X sol) ve bıçağın yönü
// [t, x, y, z, eğim, dönüş, yatış, gövde dönüşü]
const U0 = [.02, -.30, .30, -.35, .35, 0, 0], UD = {
  sag: [[0, ...U0], [.17, -.26, .06, .02, -.7, -1.0, -.8, -.55], [.26, -.20, .05, .26, -.2, -.5, -1.2, -.30], [.34, .10, -.04, .50, 0, .5, -1.45, .22], [.44, .36, -.14, .34, .15, 1.4, -1.5, .55], [.60, .36, -.24, .22, .2, 1.6, -1.2, .50], [1, ...U0]],
  sol: [[0, ...U0], [.17, .34, .00, .22, -.3, 1.7, 1.1, .50], [.26, .28, .01, .36, -.2, 1.1, 1.4, .30], [.34, .02, -.03, .52, 0, .1, 1.5, -.15], [.44, -.24, -.10, .38, .1, -.9, 1.5, -.48], [.60, -.27, -.20, .24, .1, -1.0, 1.1, -.42], [1, ...U0]],
  agir: [[0, ...U0], [.18, -.16, -.10, -.08, -.2, 0, -.4, -.60], [.29, -.17, -.08, -.12, -.2, 0, -.5, -.68], [.37, .10, -.02, .54, 0, .05, -.2, .35], [.44, .12, -.03, .57, 0, .05, -.1, .42], [.58, .11, -.05, .52, 0, .1, -.1, .36], [1, ...U0]]
};
const R7 = [0, 0, 0, 0, 0, 0, 0];
function ornek7(A, t) { let i = 0; while (i < A.length - 2 && t > A[i + 1][0]) i++; const a = A[i], b = A[i + 1], p = A[i - 1] || a, q = A[i + 2] || b, h = b[0] - a[0], u = clamp((t - a[0]) / h, 0, 1), u2 = u * u, u3 = u2 * u; for (let j = 1; j < 8; j++) { const m0 = i ? (b[j] - p[j]) / (b[0] - p[0]) * h : 0, m1 = i < A.length - 2 ? (q[j] - a[j]) / (q[0] - a[0]) * h : 0; R7[j - 1] = (2 * u3 - 3 * u2 + 1) * a[j] + (u3 - 2 * u2 + u) * m0 + (-2 * u3 + 3 * u2) * b[j] + (u3 - u2) * m1; } return R7; }
export const KLIPTEN = { Knife_Attack: 'sag', Knife_Slash_L: 'sol', Knife_Stab: 'agir' };
// rig.bv: { k, t } vuruş sürerken; null iken bekleme. Döner: { g: gövde dönüşü, w: ağırlık, m: bıçak matrisi (omuz köküne göre) }
const SON = { g: 0, w: 0, p: new V3(), q: new Q4() };
export function tppPoz(k, t, ters, kol) { const r = ornek7(UD[k], t), s = kol / .54; SON.p.set(r[0] * s, r[1] * s, r[2] * s); SON.q.setFromEuler(_e.set(r[3] - (ters ? 1.35 : 0), r[4], r[5] * (ters ? .5 : 1), 'YXZ')); SON.g = r[6]; SON.w = ss(0, .10, t) * (1 - ss(.80, 1, t)); return SON; }
