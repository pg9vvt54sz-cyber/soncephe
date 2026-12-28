// SON CEPHE – (131) Ali'nin yüzmesi: su yüzünde kulaç (serbest), dururken su üstünde kalma, dalma, su altında kurbağalama; suya giriş ve sığda ayağa kalkış. Kayıt yoktur, pozlar kulaç evresinden hesaplanır.
// Hız karadaki koşuyla aynıdır (kullanıcı isteği: suya girince yavaşlama yok). Dikey hareket ve nefes dalis97.js'tedir; kendi oyuncumuz ve ağdaki oyuncular aynı gövde hesabından geçer.
import * as THREE from './lib/three.module.js';
import { ISK } from './aliSilah.js';
import { KEMIK } from './aliKlip.js';
const v3 = (...a) => new THREE.Vector3(...a), q4 = () => new THREE.Quaternion(), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }, sar = a => Math.atan2(Math.sin(a), Math.cos(a));
// kok: karakterin ayak noktası su yüzünden bu kadar aşağıdadır (derinliğe dalış eklenir) · gir/cik: yüzmenin başladığı ve ayağa kalkılan su derinliği (m)
export const YUZ = Object.freeze({ hiz: 24 / 3.6, hizli: 25.5 / 3.6, ivme: 15, fren: 9, don: 7, kok: 1.15, gir: 1.34, cik: 1.16 });
// ---- kulaç anahtarları: [evre, yön]. Baş +Z, sırt +Y, solu +X; sağ kol yarım devir geridedir
const A_ = (...L) => L.map(([t, x, y, z]) => [t, v3(x, y, z).normalize()]);
const KULAC = {
  UpperArm: A_([0, .16, .10, .98], [.14, .20, -.28, .94], [.30, .30, -.86, .40], [.46, .24, -.86, -.45], [.58, .28, -.28, -.92], [.70, .62, .34, -.70], [.82, .74, .58, .22], [.92, .42, .42, .80]),
  LowerArm: A_([0, .02, -.10, .99], [.14, .02, -.52, .85], [.30, -.30, -.94, .14], [.46, -.12, -.86, -.50], [.58, .10, -.30, -.95], [.70, .24, -.55, -.80], [.82, .10, -.62, .78], [.92, .0, -.30, .95]),
  Hand: A_([0, .0, -.18, .98], [.14, .0, -.80, .60], [.30, -.12, -.99, .0], [.46, .0, -.92, -.40], [.58, .06, -.45, -.89], [.70, .1, -.80, -.60], [.82, .04, -.75, .66], [.92, .0, -.42, .90]) };
// su altı: iki kol birlikte. 0 süzülüş, .30 açılış, .52 çekiş sonu, .72 öne uzanış
const KURBA = {
  UpperArm: A_([0, .14, .06, .99], [.18, .34, .0, .94], [.34, .86, -.18, .48], [.50, .66, -.62, -.42], [.62, .40, -.86, .20], [.78, .20, -.16, .97]),
  LowerArm: A_([0, -.05, .0, 1], [.18, .28, -.10, .95], [.34, .50, -.66, .56], [.50, -.62, -.55, .56], [.62, -.36, .16, .92], [.78, -.10, .04, .99]),
  Hand: A_([0, -.02, .0, 1], [.18, .22, -.30, .93], [.34, .20, -.86, .46], [.50, -.70, -.30, .65], [.62, -.20, .22, .95], [.78, -.04, .04, 1]),
  UpperLeg: A_([0, .06, -.02, -1], [.36, .08, -.04, -1], [.56, .52, -.52, -.68], [.68, .60, -.46, -.66], [.80, .44, -.12, -.89], [.90, .10, -.02, -.99]),
  LowerLeg: A_([0, .02, .05, -1], [.36, .03, .10, -.99], [.56, .10, .86, -.50], [.68, .46, .58, -.68], [.80, .52, .10, -.85], [.90, .06, .04, -1]),
  Foot: A_([0, .0, .16, -.99], [.36, .02, .2, -.98], [.56, .3, .93, .1], [.68, .84, .50, -.2], [.80, .50, .10, -.86], [.90, .06, .10, -.99]) };
const KOL = { UpperArm: 1, LowerArm: 1, Hand: 1 }, UZ = ['UpperArm', 'LowerArm', 'Hand', 'UpperLeg', 'LowerLeg', 'Foot'];
const oku = (T, f, c) => { f -= Math.floor(f); let i = T.length - 1; while (i > 0 && T[i][0] > f) i--; const a = T[i], b = T[(i + 1) % T.length], s = (b[0] - a[0] + 1) % 1 || 1, t = (f - a[0]) / s; return c.copy(a[1]).lerp(b[1], t * t * (3 - 2 * t) * .5 + t * .5).normalize(); };

// ---- gövde durumu. s: { hiz yatay hız, vy yukarı hız, dal su altı derinliği, yon kökün açısı }
export function yuzDurum(rig, s, dt) { const H = rig.yz && !rig.yz.bit ? rig.yz : rig.yz = { w: rig.yz?.w || 0, t: 0, f: .06, git: 0, dal: s.dal > .5 ? 1 : 0, eg: 0, ro: 0, yon: s.yon, hz: s.hiz, bit: false, gir: 1 }, k = r => 1 - Math.exp(-dt * r);
  H.t += dt; H.hz += (s.hiz - H.hz) * k(9); const v = Math.hypot(H.hz, s.vy); H.git += (yum(.35, 1.5, Math.max(H.hz, Math.abs(s.vy) * .8)) - H.git) * k(5); H.dal += (yum(.25, .75, s.dal) - H.dal) * k(5.5);
  H.f += dt * (H.dal > .5 ? .52 + .075 * v : .42 + .10 * v) * Math.max(.35, H.git); // kulaç sıklığı hızla artar
  const eg = kis(Math.atan2(s.vy, Math.max(H.hz, .9)), -1.25, 1.1) * Math.max(H.dal, s.vy < -.4 ? .8 : 0); H.eg += (eg - H.eg) * k(4.5); const dn = kis(sar(s.yon - H.yon) / Math.max(dt, .004), -5, 5); H.yon = s.yon; H.ro += (kis(-dn * .16, -.5, .5) * H.git - H.ro) * k(5); return H; }
export const yuzBitti = rig => { if (rig.yz) rig.yz.bit = true; };
// ağdaki oyuncu: hız konum farkından bulunur (ek bayt yok)
export function yuzUzak(rig, P, yon, dt) { let k = rig.yzK; if (!rig.yz || rig.yz.bit || !k) k = rig.yzK = { x: P.x, y: P.y, z: P.z, vx: 0, vy: 0, vz: 0 }; const d = Math.max(dt, .004), e = 1 - Math.exp(-dt * 8); if (Math.hypot(P.x - k.x, P.y - k.y, P.z - k.z) < 12) { k.vx += ((P.x - k.x) / d - k.vx) * e; k.vy += ((P.y - k.y) / d - k.vy) * e; k.vz += ((P.z - k.z) / d - k.vz) * e; } k.x = P.x; k.y = P.y; k.z = P.z; return yuzDurum(rig, { hiz: Math.hypot(k.vx, k.vz), vy: Math.abs(k.vy) < .25 ? 0 : k.vy, dal: Math.max(0, -P.y - YUZ.kok), yon }, dt); }

const I = Object.fromEntries(KEMIK.map((k, i) => [k, i])), NK = KEMIK.length, BIR = v3(1, 1, 1), X = v3(1, 0, 0), BIRQ = q4();
const _T = q4(), _q = q4(), _w = q4(), _r = q4(), _d = v3(), _e = v3(), _p = v3(), _a = v3(), _eu = new THREE.Euler(), T0 = Array.from({ length: NK }, q4), K0 = v3();
// su üstünde bekleme: kollar yanlarda suyu iter, bacaklar sırayla çevirir. y: 0 sol, 1 sağ
const dur = (u, t, y, o) => { const a = t * 2.5 + y * .5, b = t * 4.6 + y * Math.PI, s = Math.sin(a), c = Math.sin(b), d = Math.cos(b); return u === 'UpperArm' ? o.set(.80 + .06 * s, -.42, .46 + .16 * s) : u === 'LowerArm' ? o.set(.34 + .44 * s, .02 + .06 * Math.cos(a), .86) : u === 'Hand' ? o.set(.30 + .5 * s, -.12, .84) : u === 'UpperLeg' ? o.set(.30 + .06 * d, -.84, .36 + .24 * c) : u === 'LowerLeg' ? o.set(.08 + .26 * d, -.90, -.34 + .30 * d) : o.set(.18, -.66, .55 + .2 * c); };
// aliHava.js gibi: anim ve silah katmanından sonra gövdeyi bütünüyle yazar
export function alYuz(rig, dt) { const H = rig.yz, A = rig.anim; if (!H) return; const { L, G, P, UST, fk } = ISK; H.w = kis(H.w + (H.bit ? -dt / .3 : dt / .34), 0, 1); if (H.bit && H.w <= 0) { rig.yz = null; return; }
  const w = yum(0, 1, H.w), g = H.git, dl = H.dal, kemik = A.kemik, f = H.f, PAR = ISK.PAR || BIRQ; for (let i = 0; i < NK; i++) { L[i].copy(kemik[i].quaternion); T0[i].copy(L[i]); } P[0].copy(kemik[0].position).applyQuaternion(PAR); K0.copy(P[0]); fk(0);
  // gövde: beklerken dik (öne az eğik), yüzerken yatay. Kulaçta uzanan kola doğru yatar; su altında çekişle dalgalanır
  const ku = g * (1 - dl), kb = g * dl, dv = Math.sin(f * Math.PI * 2), yat = .20 * (1 - g) + g * (1.47 - .02 * dl), ro = ku * .42 * -Math.sin((f - .06) * Math.PI * 2) + H.ro, eg = -H.eg + kb * .10 * Math.sin((f - .1) * Math.PI * 2);
  _T.setFromEuler(_eu.set(eg, 0, ro, 'YXZ')); G[0].premultiply(_q.setFromAxisAngle(X, yat)).premultiply(_T); L[0].copy(_w.copy(PAR).invert()).multiply(G[0]);
  const bel = (.16 * ku + .10 * kb - .04 * (1 - g)) / 3, bas = (g * (.62 - .10 * dl) + (1 - g) * .02) / 2, basR = -ro * .8 / 2; _a.set(1, 0, 0).applyQuaternion(_T);
  for (let i = 1; i < NK; i++) { G[i].copy(G[UST[i]]).multiply(L[i]); if (i <= I.UpperChest) G[i].premultiply(_q.setFromAxisAngle(_a, -bel)); else if (i === I.Neck || i === I.Head) { G[i].premultiply(_q.setFromAxisAngle(_a, -bas)); G[i].premultiply(_q.setFromAxisAngle(_e.set(0, 0, 1), basR)); }
    const ad = KEMIK[i], y = ad[0] === 'L' ? 0 : 1, u = ad.slice(y ? 6 : 5); if (UZ.includes(u) && ad.startsWith(y ? 'Right_' : 'Left_')) {
      if (KOL[u]) { oku(KULAC[u], f + y * .5, _d); if (dl > .001) _d.lerp(oku(KURBA[u], f, _p), dl); }
      else { const c = Math.sin(f * Math.PI * 6 + y * Math.PI), e = Math.sin(f * Math.PI * 6 + y * Math.PI - .9); /* bir kulaçta üç ayak vuruşu */ if (u === 'UpperLeg') _d.set(.07, -.05 + .19 * c, -1); else if (u === 'LowerLeg') _d.set(.03, .12 + .27 * e, -1); else _d.set(.02, .26 + .24 * e, -.95); if (dl > .001) _d.normalize().lerp(oku(KURBA[u], f, _p), dl); }
      _d.normalize().applyQuaternion(_T); if (g < .999) { dur(u, H.t, y, _p).normalize(); _p.applyQuaternion(_T); _d.lerp(_p, 1 - g); } if (y) { /* sağ taraf: eğim ve yatışın dışındaki yön aynalanır */ _d.applyQuaternion(_w.copy(_T).invert()); _d.x = -_d.x; _d.applyQuaternion(_T); }
      _d.normalize(); _e.set(0, 1, 0).applyQuaternion(G[i]); G[i].premultiply(_r.setFromUnitVectors(_e, _d)); }
    L[i].copy(_w.copy(G[UST[i]]).invert()).multiply(G[i]); }
  // kalçanın yeri: beklerken omuzlar suyun hemen altında, yüzerken sırt yüzeyde
  const U = A.U, yk = YUZ.kok + (-.50 + .025 * Math.sin(H.t * 1.7)) * (1 - g) + g * (-.30 + .15 * dl + ku * .02 * Math.sin(f * Math.PI * 4)); _p.set(0, yk / U, 0); P[0].copy(K0).lerp(_p, w); if (w < 1) for (let i = 0; i < NK; i++) L[i].copy(_q.copy(T0[i]).slerp(L[i], w));
  for (let i = 0; i < NK; i++) kemik[i].quaternion.copy(L[i]); kemik[0].position.copy(P[0]).applyQuaternion(_w.copy(PAR).invert());
  P[0].copy(kemik[0].position).applyQuaternion(PAR); for (let i = 0; i < NK; i++) fk(i); const B = A.silB; B.el.copy(P[I.Right_Hand]).applyMatrix4(A.M); B.gog.compose(P[I.UpperChest], G[I.UpperChest], BIR).premultiply(A.M); B.but.compose(P[I.Right_UpperLeg], G[I.Right_UpperLeg], BIR).premultiply(A.M); }

// ---- oyuncunun yüzmesi. C: { derin(x, z), collide(p, r, y), kenar(p, önce, dt), dal: dalis97, gir(p), cik(p), kulac(p, sol, H), kopuk(p, H) }
export function yuzKur(C) { const Y = { on: false, vx: 0, vz: 0, yon: 0, hiz: 0 }, o = { x: 0, y: 0, z: 0 }; let kf = 0, kt = 0;
  Y.birak = p => { if (!Y.on) return; Y.on = false; p.su = false; yuzBitti(p.rig); };
  // true: bu karede oyuncu yüzüyor. S: hareket motoru (hız suya girişte ve çıkışta sürer)
  Y.kare = (p, dt, my, mx, S, { hizli = false, keys, uygun = true } = {}) => { const P = p.pos, d = C.derin(P.x, P.z); if (Y.on && (Y.p !== p || !p.su)) { Y.on = false; yuzBitti(p.rig); } Y.p = p; /* yeni can, araçtan iniş: baştan */
    if (!uygun || (Y.on ? d < YUZ.cik && !(p.dalD > .4) : d < YUZ.gir || P.y > -YUZ.kok + .55)) { if (Y.on) { Y.on = false; p.su = false; p.dalD = p.dalV = 0; yuzBitti(p.rig); S.devral(p, Y.vx, Y.vz, Y.yon); C.cik(p); } return false; }
    if (!Y.on) { Y.on = true; p.su = true; Y.vx = S.S.vx; Y.vz = S.S.vz; Y.yon = S.S.bak ?? p.yaw + Math.PI; p.suY = P.y; p.dalD = 0; const vy = Math.min(S.S.vy, -(S.S.inis || 0)); Y.bat = vy < -4 ? 2.6 : 0; p.dalV = vy < -4 ? Math.max(-9, vy * .75) : 0; /* yüksekten atlayan suya dalar */ kf = Math.floor((p.rig.yz?.f || 0) * 2); C.gir(p, vy); }
    const L = Math.min(1, Math.hypot(mx, my)), si = Math.sin(p.yaw), co = Math.cos(p.yaw), git = L > .05, h = git ? L * (hizli ? YUZ.hizli : YUZ.hiz) : 0, gx = git ? (-si * my + co * mx) / Math.hypot(mx, my) : 0, gz = git ? (-co * my - si * mx) / Math.hypot(mx, my) : 0;
    if (Y.bat > 0) { Y.bat -= dt; if (C.dal.in > 0 || p.dalD <= 0 && Y.bat < 1.8) Y.bat = 0; else if (Y.bat < 1.9) C.dal.cik = .2; } /* atlayınca kısa süre batar, kendiliğinden yüzeye çıkar */ const dalO = p.dalD || 0; C.dal.kare(p, dt, { keys, mv: git, my, hiz: h, derin: d }); const dv = Math.max(-9, Math.min(6, (dalO - p.dalD) / Math.max(dt, 1e-3))), yh = git ? Math.sqrt(Math.max(.12, 1 - Math.min(1, (dv / Math.max(h, .1)) ** 2))) : 1; // dalarken ve çıkarken toplam hız sabittir
    const tx = gx * h * yh, tz = gz * h * yh, ax = tx - Y.vx, az = tz - Y.vz, am = Math.hypot(ax, az), k = am > 0 ? Math.min(1, (git ? YUZ.ivme : YUZ.fren) * dt / am) : 0; Y.vx += ax * k; Y.vz += az * k;
    o.x = P.x; o.y = P.y; o.z = P.z; const n = Math.max(1, Math.ceil(Math.hypot(Y.vx, Y.vz) * dt / .2)); p.suY += (-YUZ.kok - p.suY) * (1 - Math.exp(-dt * 6)); P.y = p.suY - p.dalD; for (let i = 0; i < n; i++) { P.x += Y.vx * dt / n; P.z += Y.vz * dt / n; const x = P.x, z = P.z; C.collide(P, p.radius, Math.max(P.y, -YUZ.kok)); const ix = P.x - x, iz = P.z - z, il = Math.hypot(ix, iz); if (il > 1e-5) { const q = (Y.vx * ix + Y.vz * iz) / il; if (q < 0) { Y.vx -= q * ix / il; Y.vz -= q * iz / il; } } } C.kenar(P, o, dt);
    // su altındayken dip yükseliyorsa gövde dibin üstünde kalır
    const en = Math.max(0, C.derin(P.x, P.z) - .62); if (p.dalD > en) { p.dalD += Math.max(en - p.dalD, -dt * 7); P.y = p.suY - p.dalD; }
    Y.hiz = Math.hypot(Y.vx, Y.vz); if (git && Y.hiz > .3) { const f = sar(Math.atan2(gx, gz) - Y.yon); Y.yon = sar(Y.yon + Math.sign(f) * Math.min(Math.abs(f) * (1 - Math.exp(-dt * YUZ.don)), dt * 8)); }
    else if (!git && Y.hiz < .5) { const f = sar(p.yaw + Math.PI - Y.yon); if (Math.abs(f) > .9 || Y.don) { Y.don = Math.abs(f) > .05; Y.yon = sar(Y.yon + f * (1 - Math.exp(-dt * 3))); } } // dururken bakışa yavaşça döner
    p.hiz = p.curSpeed = Y.hiz; p.kosu = false; p.onGround = true; p.vel.set(0, 0, 0); p.animLock = 0; p.climb = p.atil = null; { const y = p.yon ||= { x: 0, y: 1 }; if (Y.hiz > .05) { y.y = (-Y.vx * si - Y.vz * co) / Y.hiz; y.x = (Y.vx * co - Y.vz * si) / Y.hiz; } }
    p.rig.legYaw = sar(p.yaw + Math.PI - Y.yon); p.rig.root.rotation.set(0, Y.yon, 0); S.yerlestir(p);
    const H = yuzDurum(p.rig, { hiz: Y.hiz, vy: Math.abs(dv) < .15 ? 0 : dv, dal: p.dalD, yon: Y.yon }, dt), q = Math.floor(H.f * 2); if (q !== kf) { kf = q; if (H.git > .5) C.kulac(p, q & 1, H); } if ((kt -= dt) <= 0) { kt = .11; if (H.dal < .3 && Y.hiz > 1.5) C.kopuk(p, H); } return true; };
  Y.durum = p => Y.hiz > .4 || Math.abs(p.dalV || 0) > .35 ? 'Swim_F' : 'Swim_Idle'; return Y; }
