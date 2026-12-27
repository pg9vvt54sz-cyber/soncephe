// SON CEPHE – (112) Ali'nin silahlı hareketleri: üst gövde katmanı.
// Alt gövde katmanı (bacak, kalça, adım, zıplama, çömelme, sürünme) aliAnim.js, aliZip.js ve aliYat.js'te olduğu gibi çalışır; bu dosya onların kurduğu iskeletin yalnız belden yukarısına dokunur.
// Sıra: gövde sabitlenir → silahın yeri duruşa göre seçilir (silah profili) → eller silahın kendi kabza ve kundak noktasına iki kemikli IK ile oturur → parmaklar o silahın tutuşunu alır.
// Silah gövdeye, eller silaha bağlıdır: silah elden ayrılmaz, kolun sallanması silahı titretmez. Duruşların açıları gerçek silahlı kayıttan ölçüldü (EMM weapon.bvh; testler/v106/kaynak/OKU.md).
// r.anim.S: { w: kolların payı, nis: omuza kaldırma, sag/sol: el payları, egim: namlunun yukarı açısı (rad) } dışarıdan okunur; egim dışarıdan da verilebilir.
import * as THREE from './lib/three.module.js';
import { KEMIK, SABIT, PARMAK } from './aliKlip.js';
import { SILAH, EL } from './tutus.js';
import { PROFIL, sarjorEgri, dolum, cekme, surgu, pompa, oteles, kurmaKolu } from './kavrama.js';
import { ustDurum, ustKur } from './aliUst.js'; // (115) nişan eğimi, eğilme, geri tepme, vurulma, şarjör evresi
const PI = Math.PI, NK = KEMIK.length, I = Object.fromEntries(KEMIK.map((k, i) => [k, i])), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
const v3 = (x = 0, y = 0, z = 0) => new THREE.Vector3(x, y, z), q4 = (a) => a ? new THREE.Quaternion(...a) : new THREE.Quaternion(), BIR = v3(1, 1, 1), X = v3(1, 0, 0), Y = v3(0, 1, 0), Z = v3(0, 0, 1);

// ---- tutuş profilleri. Duruş: [x sol, y yukarı, z ileri (m), namlu aşağı, sola, sola yatış (rad), sol elin payı, göğsün sağa dönüşü (rad)]
// Dipçikli silahta yer, dipçiğin omuz çukuruna göre yeridir; dipçiksizde (tabanca, kısa hafif makineli) kabzanın göğse göre yeridir.
const D = (x, y, z, a, s, r = 0, sol = 1, don = .2) => [x, y, z, a, s, r, sol, don];
const TUFEK = { bekle: D(.0, -.035, .045, .72, .62, -.12, 1, .30), yuru: D(.0, -.03, .045, .62, .62, -.12, 1, .28), kos: D(-.005, -.045, .045, .40, .80, -.16, 1, .26), depar: D(-.01, -.075, .045, .12, 1.02, -.22, 1, .16), comel: D(.0, -.03, .04, .34, .50, -.08, 1, .30), hava: D(.0, -.03, .045, .22, .72, -.14, 1, .22), nisan: D(.0, .01, .02, 0, 0, 0, 1, .46), yat: D(.0, .01, .05, 0, 0, 0, 1, 0), surun: D(.0, .02, .02, -.20, .34, -.55, 0, 0) };
const ek = (T, o) => { const r = {}; for (const k in T) r[k] = T[k].map((v, i) => v + (o[k]?.[i] ?? o.hep?.[i] ?? 0)); return r; };
export const TUTUS = {
  taarruz: TUFEK,
  keskin: ek(TUFEK, { hep: [0, -.01, .005, -.10, .02, -.02], nisan: [0, .01, 0, 0, 0, 0], yat: [0, 0, 0, 0, 0, 0], surun: [0, 0, 0, 0, 0, 0], depar: [0, 0, 0, -.04, .05, -.02] }), // uzun namlu: biraz daha çapraz
  smg: ek(TUFEK, { hep: [.0, -.01, .02, .0, -.06, 0], yat: [0, 0, 0, 0, 0, 0], surun: [0, 0, 0, 0, 0, 0], kos: [0, -.01, .02, .0, -.1, 0], nisan: [0, 0, .02, 0, 0, 0] }),
  pompali: ek(TUFEK, { hep: [0, -.015, .005, -.08, .02, -.02], nisan: [0, 0, 0, 0, 0, 0], yat: [0, 0, 0, 0, 0, 0], surun: [0, 0, 0, 0, 0, 0] }),
  agir: ek(TUFEK, { hep: [-.03, -.075, .05, -.26, .04, -.02], nisan: [0, -.03, .02, 0, 0, 0], yat: [0, 0, 0, 0, 0, 0], surun: [0, 0, 0, 0, 0, 0] }), // ağır: koltuk altında, namlu daha yatay
  fuze: { bekle: D(-.05, .07, .02, -.12, .14, 0, 1, .16), yuru: D(-.05, .07, .02, -.12, .14, 0, 1, .16), kos: D(-.05, .06, .02, -.2, .2, 0, 1, .14), depar: D(-.05, .05, .02, -.26, .24, 0, 1, .12), comel: D(-.05, .07, .02, -.1, .12, 0, 1, .16), hava: D(-.05, .07, .02, -.2, .16, 0, 1, .14), nisan: D(-.05, .07, .02, 0, 0, 0, 1, .2), yat: D(-.05, .06, .06, 0, 0, 0, 1, 0), surun: D(0, .02, .02, -.08, .1, -.3, 0, 0) }, // omuzda taşınır
  hafif: { bekle: D(.02, -.17, .30, .62, .34, -.06, 1, .12), yuru: D(.02, -.16, .30, .56, .34, -.06, 1, .12), kos: D(.015, -.13, .28, .36, .55, -.1, 1, .14), depar: D(.0, -.14, .26, .10, .80, -.16, 1, .12), comel: D(.02, -.10, .33, .36, .26, -.04, 1, .12), hava: D(.02, -.1, .28, .2, .5, -.1, 1, .12), nisan: D(-.02, .07, .42, 0, 0, 0, 1, .22), yat: D(-.09, .02, .40, 0, 0, 0, 1, 0), surun: D(0, .02, .02, -.05, .1, -.4, 0, 0) },
  tabanca: { bekle: D(.03, -.23, .30, .85, .18, 0, 1, .06), yuru: D(.03, -.21, .30, .78, .18, 0, 1, .06), kos: D(.02, -.12, .27, .42, .36, -.08, 1, .08), depar: D(0, 0, 0, .62, .05, 0, 0, .05), comel: D(.02, -.12, .34, .50, .14, 0, 1, .06), hava: D(.02, -.12, .28, .3, .3, 0, 1, .06), nisan: D(.0, .10, .46, 0, 0, 0, 1, .06), yat: D(-.06, .04, .42, 0, 0, 0, 1, 0), surun: D(0, .02, .02, -.16, .34, -.35, 0, 0) } }; // deparda tek el: sol kol serbest sallanır
// şarjör değiştirirken silahın duruşu: göğüste, namlu biraz yukarı, sola yatık (115)
const DOLDUR = { hep: D(.0, -.045, .04, -.24, .30, -.30, 1, .22), pompali: D(.0, -.06, .06, -.04, .34, .34, 1, .22), keskin: D(.0, -.06, .05, .02, .30, -.20, 1, .22), agir: D(-.02, -.09, .06, -.02, .26, -.16, 1, .20), hafif: D(.02, -.02, .34, -.16, .22, -.26, 1, .12), tabanca: D(.02, .0, .34, -.22, .14, -.22, 1, .08), fuze: D(-.05, .04, .03, .02, .16, 0, 1, .16) };
const KOLDA = { tabanca: 'depar' }; // bu duruşta silah koşan sağ kolu izler
const SAG = .42, SUR = { cek: .30, koy: .30, degKoy: .17, degCek: .20 }; // elden sırta, sırttan ele geçiş süresi (sn)

// ---- iskelet
const UST = KEMIK.map(k => SABIT.ust[k] ? I[SABIT.ust[k]] : -1), OF = KEMIK.map(k => v3(...(SABIT.ofs[k] || [0, 0, 0]))), PAR = q4(SABIT.par), L = KEMIK.map(() => q4()), G = KEMIK.map(() => q4()), P = KEMIK.map(() => v3());
const EKS = [[0, 1, 0], [0, 1, 0]]; // elin parmaklara doğru yönü (el kemiği uzayı)
const GV = [I.Spine, I.Chest, I.UpperChest], UC = I.UpperChest, BO = I.Neck, BA = I.Head, KOLLAR = ['Left_', 'Right_'].map((a, i) => ({ i, a, sg: i ? -1 : 1, KS: I[a + 'Shoulder'], K: I[a + 'UpperArm'], O: I[a + 'LowerArm'], E: I[a + 'Hand'], k1: OF[I[a + 'LowerArm']].length(), k2: OF[I[a + 'Hand']].length(), ek: OF[I[a + 'Hand']].clone().normalize(), eksen: v3(...EKS[i]).normalize() }));
const UST_GOVDE = [...GV, BO, BA, ...KOLLAR.flatMap(k => [k.KS, k.K, k.O, k.E])], fk = i => { const u = UST[i]; if (u < 0) { G[i].copy(PAR).multiply(L[i]); return; } G[i].copy(G[u]).multiply(L[i]); P[i].copy(OF[i]).applyQuaternion(G[u]).add(P[u]); }, zincir = i => { for (const b of UST_GOVDE) if (b >= i) fk(b); };
const QC = q4([-.00931, -.69779, .00907, .71618]).invert(), QB = SABIT.kafa ? q4(SABIT.kafa) : null; // göğüs: kemik → dik duran gövde çerçevesi
// köprücüklerin silahlı duruşu (gerçek kayıttan): namlu aşağıda ve omuzda
const KOP = [[q4([.8008, -.1329, -.1112, -.5733]).normalize(), q4([.7425, -.1574, -.1131, -.6412]).normalize()], [q4([.4595, -.621, -.6257, .1089]).normalize(), q4([.4739, -.6245, -.6032, .147]).normalize()]];
const _q = q4(), _r = q4(), _f = q4(), _g = q4(), _a = v3(), _b = v3(), _c = v3(), _d = v3(), _t = v3(), _n = v3(), _h = v3(), _e = new THREE.Euler(), _m = new THREE.Matrix4(), _m2 = new THREE.Matrix4(), _s = v3(), _mi = new THREE.Matrix4(), hq = [q4(), q4()], hp = [v3(), v3()], W = { p: v3(), q: q4() }, W2 = { p: v3(), q: q4() };
const cevir = (g, of, x, y, z) => { _a.copy(of).normalize().applyQuaternion(g); g.premultiply(_r.setFromUnitVectors(_a, _b.set(x, y, z).normalize())); };
// iki kemik: el hedefe, dirsek h yönüne. Dönen: yetişmeyen uzaklık
function iki(y, t, h) { const K = P[y.K]; let vx = t.x - K.x, vy = t.y - K.y, vz = t.z - K.z; const dd = Math.hypot(vx, vy, vz) || 1, d = kis(dd, Math.abs(y.k1 - y.k2) + .03, (y.k1 + y.k2) * .998); vx /= dd; vy /= dd; vz /= dd; _h.copy(h); const g = _h.x * vx + _h.y * vy + _h.z * vz; _h.x -= g * vx; _h.y -= g * vy; _h.z -= g * vz; _h.normalize(); const ca = kis((y.k1 * y.k1 + d * d - y.k2 * y.k2) / (2 * y.k1 * d), -1, 1), sa = Math.sqrt(1 - ca * ca) * y.k1, r = y.k1 * ca, ax = vx * r + _h.x * sa, ay = vy * r + _h.y * sa, az = vz * r + _h.z * sa;
  cevir(G[y.K], OF[y.O], ax, ay, az); G[y.O].copy(G[y.K]).multiply(L[y.O]); cevir(G[y.O], OF[y.E], vx * d - ax, vy * d - ay, vz * d - az); L[y.K].copy(G[y.KS]).invert().multiply(G[y.K]); L[y.O].copy(G[y.K]).invert().multiply(G[y.O]); return Math.max(0, dd - d); }

// geçişte eklem bir karede dönmez: hız sınırı (sabit tutuşta devreye girmez). Dönen: hedefe varıldı
function sinirla(S, y, dt, enc) { const z = [y.K, y.O, y.E], n = S.son[y.i]; let v = true; if (n) z.forEach((b, i) => { const d = 2 * Math.acos(Math.min(1, Math.abs(n[i].dot(L[b])))), en = (enc || (S.tirman ? 34 : S.ws > .3 ? 25 : S.hizli ? 30 : 21)) * dt; if (d > en) { v = false; _q.copy(L[b]); if (_q.dot(n[i]) < 0) _q.set(-_q.x, -_q.y, -_q.z, -_q.w); L[b].copy(n[i]).slerp(_q, en / d); } }); const k = S.son[y.i] ||= z.map(() => q4()); z.forEach((b, i) => k[i].copy(L[b])); return v; }

// ---- (115) ortak iskelet işleri: aliEl.js de bunları kullanır
const oku = A => { for (let i = 0; i < NK; i++) L[i].copy(A.kemik[i].quaternion); P[0].copy(A.kemik[0].position).applyQuaternion(PAR); fk(0); zincir(1); }, yaz = A => { for (const b of UST_GOVDE) A.kemik[b].quaternion.copy(L[b]); };
export const ISK = { L, G, P, UST, KOLLAR, GV, BO, BA, UC, QC, fk, zincir, oku, yaz, iki, sinirla };
// nişan eğimi, eğilme, vurulma ve tepme: fark üç omura eşit dağılır (bel kırılmaz), baş kalanı tamamlar. Gövdeye uygulanan dönüş EKQ'da kalır
const EKQ = q4(), _u = q4(), _w = q4();
export function ustEk(A, X) { EKQ.setFromEuler(_e.set(-X.gov + X.oneri, X.donus, X.yan, 'ZYX')); _u.identity().slerp(EKQ, 1 / 3); const b0 = L[BA].clone(), n0 = L[BO].clone(); for (const b of GV) { G[b].copy(G[UST[b]]).multiply(L[b]).premultiply(_u); L[b].copy(_w.copy(G[UST[b]]).invert().multiply(G[b])); fk(b); }
  _w.setFromEuler(_e.set(-(X.bas - X.gov) - X.oneri * .5 + .10 * X.ads, -X.donus * .7, -X.yan * .45 + .13 * X.ads, 'ZYX')); _u.identity().slerp(_w, .5); L[BO].copy(n0); fk(BO); G[BO].premultiply(_u); L[BO].copy(_w.copy(G[UC]).invert().multiply(G[BO])); fk(BO); L[BA].copy(b0); fk(BA); G[BA].premultiply(_u); L[BA].copy(_w.copy(G[BO]).invert().multiply(G[BA])); zincir(KOLLAR[0].KS); }
// eğilirken kalça yana kayar ve yatar; ayaklar yerinde kalır (iki kemikli bacak IK)
const BACAK = ['Left_', 'Right_'].map(a => ({ KS: 0, K: I[a + 'UpperLeg'], O: I[a + 'LowerLeg'], E: I[a + 'Foot'], k1: OF[I[a + 'LowerLeg']].length(), k2: OF[I[a + 'Foot']].length() })), BC = BACAK.map(() => ({ p: v3(), q: q4(), d: v3() }));
export function kalcaEg(A, e) { if (Math.abs(e) < .003) return; for (let i = 0; i < NK; i++) L[i].copy(A.kemik[i].quaternion); P[0].copy(A.kemik[0].position).applyQuaternion(PAR); fk(0); BACAK.forEach((y, i) => { fk(y.K); fk(y.O); fk(y.E); const c = BC[i]; c.p.copy(P[y.E]); c.q.copy(G[y.E]); const x = _c.copy(P[y.E]).sub(P[y.K]), l = x.length(); x.divideScalar(l || 1); c.d.copy(P[y.O]).sub(P[y.K]); c.d.addScaledVector(x, -c.d.dot(x)); if (c.d.lengthSq() < 1e-6) c.d.set(0, 0, 1); c.d.normalize(); });
  P[0].x -= .075 * e / A.U; P[0].y -= .018 * Math.abs(e) / A.U; G[0].premultiply(_u.setFromAxisAngle(Z, .10 * e)); L[0].copy(_w.copy(PAR).invert().multiply(G[0])); BACAK.forEach((y, i) => { const c = BC[i]; fk(y.K); fk(y.O); iki(y, c.p, c.d); G[y.E].copy(c.q); L[y.E].copy(_w.copy(G[y.O]).invert().multiply(c.q)); for (const b of [y.K, y.O, y.E]) A.kemik[b].quaternion.copy(L[b]); }); A.kemik[0].quaternion.copy(L[0]); A.kemik[0].position.copy(P[0]).applyQuaternion(_w.copy(PAR).invert()); }
// hangi silah eldedir: değiştirirken önce eskisi sırta gider, sonra yenisi gelir (ikisi aynı anda elde olmaz)
export function silAktif(rig, sabit) { const T = rig.T, S = rig.anim?.S; if (!T) return null; if (sabit || !S || !S.ad || S.ad === T.ad || !T.sil[S.ad] || S.w <= 0 || S.tr >= 1) return T.ad; return S.ad; }

// ---- silahın el verisi: her silahın kendi yüzeyinden ölçülmüş el yeri, dönüşü ve parmakları
const ELV = {}; export function elVeri(ad) { if (ad in ELV) return ELV[ad]; const e = EL['Erkek|' + ad]; if (!e?.R) return ELV[ad] = null; const o = ELV[ad] = {}; for (const s of ['R', 'L', 'M']) if (e[s]) o[s] = { p: v3(...e[s].p), q: q4(e[s].q).normalize(), f: e[s].f.map(a => q4(a).normalize()), d: e[s].d?.map(a => q4(a).normalize()) };
  // düz kundaklı silahta (keskin nişancı, pompalı) el aşağı bakar ve dirseği omza kaldırır: el avuç içi yerinde kalarak kabzanın etrafında yukarı döner
  const R = o.R, y = v3(0, 1, 0).applyQuaternion(R.q), a = Math.asin(kis(-y.y, -1, 1)); if (a > .3) { const m = R.p.clone().addScaledVector(y, .085), k = q4().setFromAxisAngle(X, -(a - .12) * .8); R.p.sub(m).applyQuaternion(k).add(m); R.q.premultiply(k); } return o; }
// yere girebilecek uç noktalar (silah uzayı): namlu, kundak altı, şarjör, kabza, dipçik
const uclar = S => S.uc112 ||= (() => { const [a, b] = S.kutu, L = [[0, S.muz[1] - .03, b[2]], [0, a[1] * .35 + S.muz[1] * .65 - .05, b[2] * .5], [0, S.kabza[1] - .075, S.kabza[2] - .02]]; if (S.sar) for (const z of [S.sar[0][2], S.sar[1][2]]) L.push([S.sar[0][0], S.sar[0][1], z], [S.sar[1][0], S.sar[0][1], z]); if (S.dip) L.push([0, S.tur === 'pompali' || S.tur === 'keskin' ? Math.min(a[1], S.dip[1] - .07) : S.dip[1] - .07, S.dip[2]]); return L.map(p => v3(...p)); })();

export const silBirak = rig => { const S = rig.anim?.S; if (S) { S.w = 0; S.p = null; S.tr = 1; S.ad = null; } };
export const silahYeri = rig => rig.anim?.S?.v ? rig.anim.S.M : null; // eldeki (ya da sırta giden) silahın kök uzayındaki yeri

// Alt gövde ve gövde katmanlarından sonra çağrılır. o: { el: silah elde olmalı, sabit, tirman: tırmanıyor, sirt: sırttaki yeri (Matrix4) }
export function silKare(rig, dt, o) {
  const A = rig.anim, T = rig.T; if (!A) return false; const S = A.S ||= { w: 0, nis: 0, sag: 0, sol: 0, egim: 0, p: null, tr: 1, ad: null, v: false, M: new THREE.Matrix4(), ates: 0, pf: -1, pad: '', pw: [-1, -1], ez: 0, tw: [0, 0], pay: [0, 0], son: KOLLAR.map(() => null) }; dt = kis(dt || 0, 0, .1);
  const AD = silAktif(rig, o.sabit), degis = !!T && AD !== T.ad; if (degis) o.el = false;
  const n = T?.sil[AD], ev = n && elVeri(AD), SW = n?.S; S.v = false; if (!n || !ev || !SW) { if (S.w > 0) parmaklar(rig, S, null, 0, 0); S.w = 0; S.tr = 1; S.ad = null; S.p = null; return false; }
  // sırttan ele, elden sırta. Silah değişince eskisi sırta gider, yenisi sırttan gelir (115)
  if (S.ad !== AD) { S.hizli = !!S.gor && !o.sabit; S.tr = o.el && o.sabit || o.el && !S.gor ? 0 : 1; S.ad = AD; S.p = null; } if (degis) S.hizli = true; S.gor = true; const el = !!o.el; if (o.sabit) S.tr = el ? 0 : 1; else S.tr = kis(S.tr + (el ? -dt / (S.hizli ? SUR.degCek : SUR.cek) : dt / (S.hizli ? SUR.degKoy : SUR.koy)), 0, 1); if (S.tr <= 0) S.hizli = false; const tr = S.tr; if (tr >= 1) { if (S.w > 0) parmaklar(rig, S, null, 0, 0); S.w = 0; S.sag = S.sol = 0; S.p = null; S.nis = 0; S.tirman = !!o.tirman; for (const y of KOLLAR) if (S.son[y.i]) { for (const b of [y.K, y.O, y.E]) L[b].copy(A.kemik[b].quaternion); if (sinirla(S, y, dt) || o.sabit) S.son[y.i] = null; else for (const b of [y.K, y.O, y.E]) A.kemik[b].quaternion.copy(L[b]); } return false; }
  S.tirman = !!o.tirman; const wh = 1 - yum(.42, .95, tr); S.w = o.tirman ? Math.max(0, Math.min(S.w, wh) - (S.w > 0 ? dt / .055 : 0)) : o.sabit ? wh : Math.min(wh, S.w + dt / .16); const w = S.w * S.w * (3 - 2 * S.w);
  const Pf = TUTUS[SW.tur] || TUFEK, Yt = A.Y?.hal ? A.Y : null, ym = Yt ? Yt.m : 0, s = A.s, c = kis(A.com || 0, 0, 1) * (1 - ym), hava = A.Z?.hal === 2 || A.Z?.hal === 1;

  // omuza kaldırma: ateşte ve nişanda (nişan ve ateş hareketleri sonraki aşamalardadır; silah yalnız öne doğrulur)
  const atis = T.tep > 0; if (atis) { S.ates = 1.1; T.tep = 0; } else S.ates = Math.max(0, S.ates - dt); if (atis && (SW.tur === 'pompali' || SW.surgu)) S.surT = 0; S.surT = (S.surT ?? 9) + dt; const nh = (rig.nisanda || S.ates > 0) && !o.sabit ? 1 : 0; S.nis += (nh - S.nis) * (1 - Math.exp(-dt / (nh ? .045 : .13)));
  const X_ = ustDurum(rig, dt, o.g || {}, { nis: S.nis, el: w, atis }), E = S.E ||= {}, KP = PROFIL[SW.tur], rl = tr === 0 && ev.M && KP?.sarjor && !o.sabit ? X_.rl : -1; if (rl >= 0) sarjorEgri(dolum(SW, KP), rl, E); else { E.a = E.d = E.k = E.egim = 0; E.gor = E.tak = true; E.fis = false; } S.dol = rl >= 0 ? E.egim : Math.max(0, (S.dol || 0) - dt / .12); const wr = S.dol, son = Math.max(wr, rl >= 0 ? .001 : 0);
  const e = 1 - Math.exp(-dt / .09), et = (k, h, t) => { S[k] = (S[k] ?? h) + (h - (S[k] ?? h)) * (S.p ? 1 - Math.exp(-dt / t) : 1); return S[k]; };
  const wy = et('wy', yum(.15, .8, s) * (o.sabit ? 0 : 1), .09), wk = et('wk', yum(2.2, 3.3, s) * (o.sabit ? 0 : 1), .1), wd = et('wd', o.sabit ? 0 : A.dep || 0, .1), wh2 = et('wh', hava ? 1 : 0, .07), sur = et('ws', Yt ? Math.max(Yt.git, Yt.don) * yum(.6, .95, ym) : 0, .1), wn = S.nis * (1 - sur);
  const H = S.H ||= new Float64Array(8); for (let i = 0; i < 8; i++) { let v = Pf.bekle[i]; const kar = (D, a) => { v += (D[i] - v) * a; }; kar(Pf.yuru, wy); kar(Pf.kos, wk); kar(Pf.depar, wd); kar(Pf.comel, c); kar(Pf.hava, wh2 * .8); kar(Pf.nisan, wn); kar(Pf.yat, ym); kar(Pf.surun, sur * ym * (1 - wr)); kar(DOLDUR[SW.ust ? 'keskin' : SW.tur] || DOLDUR.hep, wr * (1 - ym) * .9); H[i] = v; } H[0] += .012 * X_.ads * (1 - ym); H[1] += (SW.dip ? .028 : .045) * X_.ads * (1 - ym) * (1 - wr); if (ym > 0) H[5] -= .22 * wr * ym;
  S.yeni = !S.p; if (!S.p) S.p = Float64Array.from(H); else for (let i = 0; i < 8; i++) S.p[i] += (H[i] - S.p[i]) * (1 - Math.exp(-dt / (nh ? .03 : .05))); const p = S.p;
  const kolda = KOLDA[SW.tur] ? wd * (1 - wn) * (1 - ym) * (1 - wh2) : 0, serbest = Math.max(kolda, sur * ym) * (1 - wr);

  // iskeleti oku
  oku(A); const U = A.U, el0 = KOLLAR.map(y => ({ p: P[y.E].clone(), q: G[y.E].clone(), o: P[y.O].clone() }));

  // ---- 1) gövde: yana sallanma ve burulma kısılır, öne eğim ve nefes kalır; göğüs silahın duruşuna döner. Kalça ve bacaklara dokunulmaz
  const gw = w * (1 - ym); if (gw > .001) { _f.copy(G[UC]).multiply(QC); _e.setFromQuaternion(_f, 'YZX'); const kd = .34 + .1 * wd, yaw0 = _e.y, pit = _e.x, rol = _e.z, ta = -p[7] * (1 - .35 * Math.abs(Math.sin(A.yon || 0)) * wk), hed = _g.setFromEuler(_e.set(pit * .82 + .03 + .05 * wk - .06 * wn, ta + yaw0 * kd, rol * .3, 'YZX')).multiply(_q.copy(QC).invert());
    // fark üç omura eşit paylaştırılır
    _q.copy(hed).multiply(_r.copy(G[UC]).invert()); if (_q.w < 0) _q.set(-_q.x, -_q.y, -_q.z, -_q.w); _q.slerp(_r.identity(), 1 - gw); _f.identity().slerp(_q, 1 / 3); const fr = _f.clone(); GV.forEach((b, n) => { G[b].copy(G[UST[b]]).multiply(L[b]); G[b].premultiply(fr); L[b].copy(_r.copy(G[UST[b]]).invert().multiply(G[b])); fk(b); });
    // baş gidilen değil bakılan yöne bakar
    const bas0 = L[BA].clone(), hb = G[BA].clone(); fk(BO); fk(BA); _q.copy(hb).multiply(_r.copy(G[BA]).invert()); if (_q.w < 0) _q.set(-_q.x, -_q.y, -_q.z, -_q.w); const yar = _f.identity().slerp(_q, .5 * gw).clone(); G[BO].premultiply(yar); L[BO].copy(_r.copy(G[UC]).invert().multiply(G[BO])); fk(BO); G[BA].copy(G[BO]).multiply(bas0); _q.copy(hb).multiply(_r.copy(G[BA]).invert()).slerp(_f.identity(), 1 - gw); G[BA].premultiply(_q); L[BA].copy(_r.copy(G[BO]).invert().multiply(G[BA])); }
  if (X_.var || X_.ads > .001) ustEk(A, X_); else EKQ.identity();
  for (const y of KOLLAR) { const u = _q.copy(KOP[y.i][0]).slerp(KOP[y.i][1], Math.max(wn, ym * .5, c * .4)); if (u.dot(L[y.KS]) < 0) u.set(-u.x, -u.y, -u.z, -u.w); L[y.KS].slerp(u, w * (1 - (y.i ? serbest : Math.max(serbest, 1 - p[6]))) * (1 - ym * .7)); } zincir(GV[0]);

  // ---- 2) silahın yeri (kök uzayı, metre): dipçik omuz çukurunda. Adımla ve nefesle belli belirsiz oynar
  _mi.copy(A.M).invert(); const mt = i => P[i].clone().applyMatrix4(A.M), dik = 1 - ym, faz = (A.faz || 0) * 2 * PI, ad = (wy * .35 + wk * .5 + wd * .55) * dik * (1 - wn * .6) * (1 - wh2), nef = Math.sin((A.t || 0) * 2 * PI / 3.7) * (1 - wk) * (1 - wn * .6), ag = SW.tur === 'agir' ? .7 : SW.tur === 'tabanca' ? 1.2 : 1;
  const uc = mt(UC); { const u = S.uc ||= v3(); if (S.yeni || o.sabit) u.copy(uc); else { const h = 1 - Math.exp(-dt / (.012 + .05 * dik * Math.max(wy, wk))); u.x += (uc.x - u.x) * h; u.y += (uc.y - u.y) * h; u.z += (uc.z - u.z) * h; } uc.copy(u); } /* adımın sarsıntısını kollar karşılar: silah gövdeyi yumuşak izler */ _g.copy(G[UC]).multiply(QC).premultiply(_q.copy(EKQ).invert()); _e.setFromQuaternion(_g, 'YZX'); const gy = _e.y; _g.setFromEuler(_e.set(_e.x * .55, _e.y, _e.z * .5, 'YZX')).premultiply(EKQ);
  const eg = X_.sil * (1 - .65 * wr) + X_.kalk; S.egim = X_.sil; W.q.setFromEuler(_e.set(p[3] - eg + (.03 * Math.cos(2 * faz) * ad + .010 * nef) * ag, p[4] + .06 * Math.sin(faz) * ad * ag + X_.yana + X_.vy[0] * .5, p[5] + .035 * Math.sin(faz + .5) * ad + X_.egri, 'YXZ')); if (X_.vr[0] || X_.vp[0]) W.q.premultiply(_q.setFromEuler(_e.set(X_.vp[0] * .6, 0, X_.vr[0] * .6, 'YXZ')));
  const K = T.K, dip = SW.dip; /* kabzası dipçiğine yakın silah biraz önde tutulur: kol sıkışmaz, bilek düz kalır */ const kisa = dip ? Math.max(0, .32 - (ev.R.p.z - dip[2])) : 0; if (dip) _t.set(K.cep[0] + p[0], K.cep[1] + p[1], K.cep[2] + p[2] + kisa * .4); else _t.set(p[0], p[1] + .02, p[2] + .10); _t.applyQuaternion(_g).add(uc);
  if (ym > .001) { const om = mt(KOLLAR[1].K); _c.set(om.x + .015 + p[0], om.y + p[1], om.z + p[2] + (dip ? .02 + Math.max(0, .30 - (ev.R.p.z - dip[2] + .07)) : -.02)); if (dip) _c.y -= kis(ev.R.p.y + .01, 0, .08); _t.lerp(_c, ym); if (Yt.hal !== 2) { const g = Math.min(1, 2.2 * Math.sin(PI * kis(ym, 0, 1))); _t.z += .07 * g; _t.y -= .12 * g; _t.x -= .09 * g; } } _t.y += (-.008 * Math.cos(2 * faz) * ad + .003 * nef); _d.set(...(dip || SW.kabza)).applyQuaternion(W.q); W.p.copy(_t).sub(_d); if (X_.geri > 1e-4) W.p.addScaledVector(_d.set(0, 0, -1).applyQuaternion(W.q), X_.geri); /* geri tepme: silah omza doğru gider, eller onunla */
  // tek elle taşıma: silah hareket eden sağ eli izler (tabancayla depar, sürünme)
  if (serbest > .001) { const h = el0[1].p.clone().applyMatrix4(A.M); if (kolda) { _c.set(-.13, -.22, .24).applyQuaternion(_g).add(uc); h.y += .06 * kolda; h.lerp(_c, .4 * kolda); } if (sur * ym > .01) { const a = sur * ym; const bs = mt(BA); h.x += (Math.min(h.x, Math.min(uc.x, bs.x) - (dip ? .20 : .14)) - h.x) * a; h.z += (Math.max(h.z, uc.z + (dip ? .30 : .22)) - h.z) * a; } { const n = S.ho; if (n && !o.sabit) h.lerpVectors(n, h, 1 - Math.exp(-dt / (kolda ? .022 : .06))); (S.ho ||= v3()).copy(h); } _d.set(...SW.kabza).applyQuaternion(W.q); W.p.lerp(h.sub(_d), serbest); } else S.ho = null;
  // yatıp kalkarken ve sürünürken baş dipçiğe girmez: silah sağa ve aşağı kaçar
  if (ym > .001) { const g = Math.max(sur * ym, Yt.hal === 2 ? 0 : Yt.hal === 3 ? 1 : Math.min(1, 3 * Math.sin(PI * kis(ym, 0, 1)))), z0 = (dip ? dip[2] : SW.kabza[2] - .1), y0 = dip ? dip[1] : SW.muz[1]; _a.set(-.015, .05, .019).applyQuaternion(G[BA]).multiplyScalar(U).add(mt(BA)); _b.copy(_a).sub(W.p).applyQuaternion(_q.copy(W.q).invert()); _c.set(0, y0, kis(_b.z, z0, SW.kabza[2] + .25)).applyQuaternion(W.q).add(W.p); _c.sub(_a); const d = _c.length(), it = Math.max(0, .19 - d) * g; S.kac = (S.kac || 0) + (it - (S.kac || 0)) * (1 - Math.exp(-dt / .045)); if (S.kac > .0005) { _c.x -= .10; _c.y -= .03; _c.normalize(); W.p.addScaledVector(_c, S.kac); } } else S.kac = 0;
  // silah yere girmez
  { const y0 = Yt ? Yt.h0 * ym : 0, eF = Yt ? Yt.hF / .52 * ym : 0; let g = 0; for (const u of uclar(SW)) { _a.copy(u).applyQuaternion(W.q).add(W.p); g = Math.max(g, y0 + eF * Math.max(0, _a.z - .1) + .028 - _a.y); } if (S.yk === undefined || o.sabit) S.yk = 0; S.yk += (g - S.yk) * (g > S.yk ? 1 - Math.exp(-dt / (S.yeni ? 1e-4 : .02)) : 1 - Math.exp(-dt / .08)); W.p.y += S.yk; }

  // ---- 3) iki el birden yetişsin: silah gerekirse omuzlara yaklaşır
  const pd = SW.tur === 'pompali' && n.w.userData.pompa && S.surT < .6 ? pompa(n, S.surT) : 0, sr = surgu(SW, rl < 0 ? S.surT : 9, _sr); if (SW.tur === 'pompali' && n.w.userData.pompa && !pd && S.surT < 1) pompa(n, 9);
  const ew = [Math.max(wr, p[6]) * (1 - serbest) * (Yt && Yt.hal !== 2 ? 1 - Math.sin(PI * kis(ym, 0, 1)) : 1) * (ev.L ? 1 : 0) * (1 - yum(.0, .35, tr)), 1]; { const h = S.solW = (S.solW ?? ew[0]) + (ew[0] - (S.solW ?? ew[0])) * (o.sabit ? 1 : 1 - Math.exp(-dt / .06)); ew[0] = h; }
  const hedef = (y, W) => { const e = y.i ? ev.R : ev.L; hq[y.i].copy(W.q).multiply(e.q); hp[y.i].copy(e.p); if (!y.i) hp[0].z += pd - S.solK; else if (sr) hp[1].add(sr); return hp[y.i].applyQuaternion(W.q).add(W.p); };
  // şarjör değişirken sol el: kundak → şarjör → kemer → şarjör yuvası → (boşsa) kurma kolu → kundak
  const solHedef = () => { hedef(KOLLAR[0], W); if (rl < 0) return; const M = ev.M; if (E.a > 0) { cekme(n, E.d, _c); _c.add(M.p).applyQuaternion(W.q).add(W.p); hp[0].lerp(_c, E.a); hq[0].slerp(_q.copy(W.q).multiply(M.q), E.a); } if (rl >= .74 && rig.bosS) { _m2.compose(hp[0], hq[0], BIR); kurmaKolu(rig, SW, KP, M, rl, S.M, _m2); _m2.decompose(hp[0], hq[0], _s); }
    if (E.k > 0) { if (ym > .3) _c.set(.20, .02, .10).applyQuaternion(_g).add(mt(UC)).setY(Math.max(.10, mt(UC).y - .04)); else _c.set(.17, .02, .17).applyQuaternion(_q.setFromAxisAngle(Y, gy * .5)).add(mt(0)); const yk = E.k * (1 - E.k) * .10; hp[0].lerp(_c, E.k); hp[0].z += yk; hq[0].slerp(_q.setFromEuler(_e.set(.7, gy - .4, .2, 'YXZ')).multiply(M.q), E.k * .5); } };
  S.solK = ev.L && dip ? kis(ev.L.p.z - ev.R.p.z - .21, 0, .17) * ym : 0; // yatarken sol el kundakta biraz geriden tutar: dirsekler yere rahat basar
 
  for (let n = 0, m = A.KT?.det === 0 ? 1 : 3; n < m; n++) { _n.set(0, 0, 0); let k = 0; for (const y of KOLLAR) { if (ew[y.i] < .02) continue; const h = hedef(y, W), om = _a.copy(P[y.K]).applyMatrix4(A.M), en = (y.k1 + y.k2) * U * .965, d = h.distanceTo(om), x = (d - en) / .025; if (x > -4) { _n.addScaledVector(om.sub(h).normalize(), .025 * Math.log(1 + Math.exp(Math.min(x, 40))) * yum(0, .9, ew[y.i]) * (y.i ? 1 : 1 - wr) * (n ? .5 : 1)); k++; } } if (!k) break; W.p.add(_n); }

  // ---- 4) sırta giden / sırttan gelen yol: sağ omzun üstünden yay çizer
  if (tr > 0 && o.sirt) { const k = yum(0, 1, tr); o.sirt.decompose(W2.p, W2.q, _s); const om = mt(KOLLAR[1].K), tab = SW.tur === 'tabanca'; _c.set(om.x - .12, om.y + (tab ? -.3 : .1), om.z + (tab ? .02 : .04)); _d.set(...SW.kabza); const g0 = _a.copy(_d).applyQuaternion(W.q).add(W.p).clone(), g1 = _b.copy(_d).applyQuaternion(W2.q).add(W2.p).clone(); if (tab) W.q.slerp(W2.q, k); else { _q.setFromAxisAngle(X, -1.4); if (_q.dot(W.q) < 0) _q.set(-_q.x, -_q.y, -_q.z, -_q.w); W.q.slerp(_q, k); if (W2.q.dot(_q) < 0) W2.q.set(-W2.q.x, -W2.q.y, -W2.q.z, -W2.q.w); _q.slerp(W2.q, k); W.q.slerp(_q, k); }
    g0.multiplyScalar((1 - k) * (1 - k)).addScaledVector(_c, 2 * k * (1 - k)).addScaledVector(g1, k * k); W.p.copy(g0).sub(_d.applyQuaternion(W.q)); }
  S.M.compose(W.p, W.q, BIR); S.v = true; S.gy = gy;

  // ---- 5) kollar: el silahtaki yerine oturur, dirsek kayıttaki yöne bakar, bilek burulmasını ön kol paylaşır
  S.hata = [0, 0]; for (const y of [KOLLAR[1], KOLLAR[0]]) { const a = (y.i ? w : w * ew[0]); if (y.i) S.sag = a; else S.sol = a; if (a < .002) { S.pay[y.i] = 0; if (S.son[y.i] && sinirla(S, y, dt)) S.son[y.i] = null; continue; } const e = y.i ? ev.R : ev.L; if (!e) continue; if (y.i) hedef(y, W); else solHedef(); const t = _t.copy(hp[y.i]).applyMatrix4(_mi); if (a < 1) t.lerp(el0[y.i].p, 1 - a); const tk = t.clone();
    // uzakta kalırsa omuz öne uzanır
    { const uz = _c.copy(tk).sub(P[y.K]).length() - (y.k1 + y.k2) * .93; if (uz > 0) { _d.copy(P[y.K]).sub(P[y.KS]).normalize(); const he = P[y.K].clone().addScaledVector(_c.normalize(), Math.min(uz * 1.2, .05) * a).sub(P[y.KS]).normalize(); G[y.KS].premultiply(_r.setFromUnitVectors(_d, he)); L[y.KS].copy(_q.copy(G[UST[y.KS]]).invert().multiply(G[y.KS])); fk(y.K); } }
    const nw = Math.max(wn, c * .5), h = y.i ? _n.set(-.80, -.58, -.22 + .3 * nw) : _n.set(.62 - .1 * nw, -.45 - .4 * nw, -.62 + .5 * nw); if (ym > 0) h.lerp(y.i ? _c.set(-.26, -.85, -.5) : _c.set(.85, -.52, -.1), ym); h.normalize(); const es = _c.copy(el0[y.i].o).sub(el0[y.i].p).add(_d.copy(el0[y.i].o).sub(P[y.K])).normalize(); const se = y.i ? serbest : 0; if (se > 0) h.lerp(_c.set(-.62, -.30, -.62), se * ym).normalize(); h.lerp(es, Math.max(1 - a, se * (ym > .5 ? .25 : .8))).normalize();
    { let kw = ym * .65 + dik * .25; _d.copy(y.eksen).applyQuaternion(hq[y.i]).multiplyScalar(-y.k2).add(tk).sub(P[y.K]).normalize(); kw *= 1 - .8 * yum(-.35, .15, _d.y); _d.y = Math.min(_d.y, -.35); h.lerp(_d.normalize(), kw * a).normalize(); } /* dirsek bileği düz tutan yöne açılır */
    fk(y.K); fk(y.O); S.hata[y.i] = iki(y, tk, h.clone()) * U; G[y.E].copy(hq[y.i]); if (a < 1) { _q.copy(el0[y.i].q); if (_q.dot(G[y.E]) < 0) _q.set(-_q.x, -_q.y, -_q.z, -_q.w); G[y.E].slerp(_q, 1 - a); } L[y.E].copy(_q.copy(G[y.O]).invert().multiply(G[y.E]));
    const h0 = T.el[y.i ? 'Right' : 'Left'].h0; _q.copy(L[y.E]).multiply(_r.copy(h0).invert()); if (_q.w < 0) _q.set(-_q.x, -_q.y, -_q.z, -_q.w); let tw = 2 * Math.atan2(_q.x * y.ek.x + _q.y * y.ek.y + _q.z * y.ek.z, _q.w); if (tw - S.tw[y.i] > PI) tw -= 2 * PI; else if (tw - S.tw[y.i] < -PI) tw += 2 * PI; if (Math.abs(tw) > 4.4) tw -= Math.sign(tw) * 2 * PI; S.tw[y.i] = tw; const ph = kis(tw * .62, -1.5, 1.5) * a, pay = S.pay[y.i] += o.sabit ? ph - S.pay[y.i] : kis(ph - S.pay[y.i], -9 * dt, 9 * dt); _q.setFromAxisAngle(y.ek, pay); L[y.O].multiply(_q); L[y.E].premultiply(_q.invert()); fk(y.O); fk(y.E);
    // geçişte eklem bir karede dönmez: hız sınırı (sabit tutuşta devreye girmez)
    if (S.yeni || o.sabit) S.son[y.i] = null; sinirla(S, y, dt); fk(y.K); fk(y.O); fk(y.E);
    // sağ el bir an geride kalırsa silah onunla kalır: elden ayrılmaz
    if (y.i && a > .98 && tr === 0) { _c.copy(P[y.E]).applyMatrix4(A.M).sub(hedef(y, W)); if (_c.lengthSq() > 1e-7) { W.p.add(_c); S.M.setPosition(W.p); } } }

  sarjorYaz(n, ev, S, A, E, rl);
  parmaklar(rig, S, ev, S.sag, S.sol, rl < 0 && (rig.nisanda || S.ates > 0) ? 1 : 0, rl >= 0 && E.a > .5);
  for (const b of UST_GOVDE) A.kemik[b].quaternion.copy(L[b]);
  const B = A.silB; B.el.copy(P[KOLLAR[1].E]).applyMatrix4(A.M); B.gog.compose(P[UC], G[UC], BIR).premultiply(A.M); return true; }

// şarjör modeli: ya silahtaki yuvasında ya sol elin tuttuğu yerde ya da (kemere giderken) görünmez; hiçbir an havada kalmaz, iki tane olmaz (115)
const _sr = v3(), _mh = new THREE.Matrix4(), _mM = new THREE.Matrix4();
function sarjorYaz(n, ev, S, A, E, rl) { const V = n.w.userData; if (!V.sar) return; if (rl < 0) { if (V.fisek) V.fisek.visible = false; if (V.ayr) { V.ayr = false; for (const m of V.sar) { m.visible = true; oteles(m, null); } } return; } const y = KOLLAR[0]; const elde = V.fisek ? E.fis : !E.tak;
  if (elde) { _a.copy(P[y.E]).applyMatrix4(A.M); _mh.compose(_a, G[y.E], BIR); _mM.compose(ev.M.p, ev.M.q, BIR).invert(); _mh.multiply(_mM).premultiply(_m.copy(S.M).invert()); } if (V.fisek) { V.fisek.visible = elde; if (elde) { V.fisek.matrix.copy(_mh).multiply(V.fisek0); V.fisek.matrixWorldNeedsUpdate = true; } return; } V.ayr = true; for (const m of V.sar) { m.visible = E.gor; oteles(m, elde ? _mh : null); } }
export const parmakYaz = (rig, ev, w) => { const S = rig.anim.S ||= { pad: '', pw: [-1, -1] }; const a = S.ad; S.ad = 'bomba'; parmaklar(rig, S, ev && { R: ev.R }, w, 0, 0); S.ad = a; };

// parmaklar: silahın kendi tutuşu; silah yokken gevşek el. Yalnız değişince yazılır
function parmaklar(rig, S, ev, sag, sol, tetik = 0, sarj = false) { const T = rig.T; if (!T?.el) return; const im = (ev ? S.ad : '') + tetik + (sarj ? 'M' : ''); if (S.pad === im && Math.abs(S.pw[1] - sag) < .004 && Math.abs(S.pw[0] - sol) < .004 && (ev || S.pw[0] === 0 && S.pw[1] === 0)) return; S.pad = im; S.pw[0] = sol; S.pw[1] = sag;
  for (const y of KOLLAR) { const g = T.el[y.i ? 'Right' : 'Left'].g, a = y.i ? sag : sol, e = ev && (y.i ? ev.R : sarj && ev.M ? ev.M : ev.L); for (let i = 0; i < 15; i++) { const b = g[i]; if (!b) continue; const r = PARMAK[b.name]; if (!r) continue; b.quaternion.fromArray(r, 0); if (e && a > .001) { _q.copy(!tetik && e.d && i > 2 && i < 6 ? e.d[i - 3] : e.f[i]); if (a > .999) b.quaternion.copy(_q); else b.quaternion.slerp(_q, a); } } } rig.anim.el = 0; }
