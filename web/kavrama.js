// SON CEPHE – silah tutuş sistemi (üçüncü şahıs + birinci şahıs elleri)
// Gövde hareketi gerçek animasyon kliplerinden gelir; bu modül silahı omza/ele/sırta yerleştirir ve iki eli
// silahın gerçek yüzeyinden hesaplanmış bağlantı noktalarına (tutus.js) iki kemikli IK ile oturtur.
// Uzaylar: kök = karakterin kökü (+Z ileri, +X sol). silah = +Z namlu, +Y yukarı, +X karakterin solu.
import { geri99, govde99, kalca99, kol99 } from './comel99.js';
import * as THREE from './lib/three.module.js';
import { itme } from './tepme56.js';
import { SILAH, KAR, EL } from './tutus.js';
import { TUT } from './bicaktut.js';
import { KLIPTEN, tppPoz } from './bicakvur.js';
import { uygula as yumrukUygula } from './yumruk.js'; import { uygula as bombaUygula } from './bombaat.js';
import { salinim, basCevir, dikGovde, egilGovde } from './salin.js'; import { durus62, yatik62, serbest62 } from './anim62.js'; import { once97, yon97, basSarjor97 } from './dalis97.js';
export { SILAH, KAR, EL };
KAR.Ali = KAR.Erkek; for (const T of [EL, TUT]) for (const k of Object.keys(T)) if (k.startsWith('Erkek|')) T['Ali' + k.slice(5)] = T[k]; // Ali'nin gövdesi, ölçülerin alındığı Erkek gövdesidir
// Aynı Tripo iskeleti ve aynı silahlar. Kol uzunluğunu kur() modelden ölçer.
for (const ad of ['Ahu', 'Aysun', 'Kumru']) {
  KAR[ad] = KAR.Askim;
  for (const tablo of [EL,TUT]) for (const anahtar of Object.keys(tablo))
    if (anahtar.startsWith('Askim|')) tablo[ad + anahtar.slice(5)] = tablo[anahtar];
}
export { dondur, kolIK, dirsek }; // araç oturma pozu (arac.js) aynı yardımcıları kullanır
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, M4 = THREE.Matrix4;
const clamp = (x, a, b) => x < a ? a : x > b ? b : x, lerp = (a, b, t) => a + (b - a) * t, ss = (a, b, x) => { x = clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }, ease = (dt, r) => 1 - Math.exp(-dt * r);
const Y = new V3(0, 1, 0), Z = new V3(0, 0, 1);

// ---- 8 tutuş profili. Poz: [x sol, y yukarı, z ileri] metre (omuz cebine göre) + [namlu aşağı, sola dönüş, sola yatış] radyan.
// omuz: tüfek duruşunda omuz hattının dönmesi, one: öne eğilme, sarjorSn: şarjör süresi (sn), tepme: geri tepme [m, rad]
const P = (x, y, z, a, b, c) => [x, y, z, a, b, c];
export const PROFIL = {
  taarruz: { capraz: 1, hazir: P(.01, -.055, .0, .20, .16, 0), nisan: P(.0, .035, 0, 0, 0, 0), kos: P(.0, -.06, -.03, 0.38, 0.68, -.12), depar: P(-.04, -.03, .03, .50, .80, -.10), yat: P(.0, .02, 0, 0, 0, 0), lobi: P(.045, -.13, .03, .42, .72, -.30), tekel: P(-.04, -.03, .03, .5, .8, -.2), omuz: .70, one: .16, sarjor: 'kutu', tepme: [.020, .030] },
  keskin: { capraz: 1.045, hazir: P(.01, -.06, .0, .20, .15, 0), nisan: P(.0, .03, 0, 0, 0, 0), kos: P(.0, -.065, -.03, 0.36, 0.70, -.12), depar: P(-.04, -.03, .03, .46, .80, -.10), yat: P(.0, .02, 0, 0, 0, 0), lobi: P(.045, -.13, .03, .40, .72, -.28), tekel: P(-.04, -.03, .03, .5, .8, -.2), omuz: .76, one: .13, sarjor: 'kutu', tepme: [.045, .070] },
  smg: { capraz: 1, hazir: P(.01, -.055, .01, .20, .16, 0), nisan: P(.0, .035, .02, 0, 0, 0), kos: P(.0, -.06, -.02, 0.40, 0.66, -.12), depar: P(-.02, -.05, .05, .34, .80, -.11), yat: P(.0, .02, .03, 0, 0, 0), lobi: P(.045, -.13, .03, .43, .68, -.28), tekel: P(-.04, -.03, .03, .5, .8, -.2), omuz: .64, one: .15, sarjor: 'kutu', tepme: [.013, .024] }, // dipçikli hafif makineli (UMP)
  hafif: { hazir: P(.02, -.06, .02, .22, .14, 0), nisan: P(.03, .05, .02, 0, 0, 0), kos: P(.01, -.07, -.01, 0.42, 0.62, -.12), depar: P(.0, -.07, .07, .20, .78, -.12), yat: P(.0, .04, .15, 0, 0, 0), lobi: P(.05, -.14, .04, .45, .62, -.25), tekel: P(-.04, -.03, .03, .5, .8, -.2), omuz: .52, one: .14, sarjor: 'kutu', tepme: [.012, .024] },
  pompali: { capraz: 1, hazir: P(.01, -.055, .0, .20, .17, 0), nisan: P(.0, .035, 0, 0, 0, 0), kos: P(.0, -.06, -.03, 0.38, 0.70, -.10), depar: P(-.04, -.03, .03, .48, .80, -.10), yat: P(.0, .02, 0, 0, 0, 0), lobi: P(.045, -.13, .03, .42, .74, -.24), tekel: P(-.04, -.03, .03, .5, .8, -.2), omuz: .74, one: .17, sarjor: 'fisek', tepme: [.050, .085] },
  agir: { capraz: 1, hazir: P(.01, -.10, .0, .16, .16, 0), nisan: P(.0, .01, 0, 0, 0, 0), kos: P(.0, -.105, -.02, 0.30, 0.68, -.09), depar: P(-.04, -.03, .03, .34, .80, -.10), yat: P(.0, .02, 0, 0, 0, 0), lobi: P(.045, -.16, .03, .30, .72, -.18), tekel: P(-.04, -.03, .03, .5, .8, -.2), omuz: .74, one: .20, sarjor: 'serit', tepme: [.024, .026] },
  tabanca: { hazir: P(.0, -.16, .80, .42, .03, 0), nisan: P(.0, .0, 1, 0, 0, 0), kos: P(.0, -.17, .66, .60, .10, 0), depar: P(.03, -.36, .50, .62, .30, 0), yat: P(.0, .0, 1, 0, 0, 0), lobi: P(.0, -.26, .60, .66, .12, 0), tekel: P(-.04, -.03, .03, .5, .8, -.2), omuz: .10, one: .10, sarjor: 'tabanca', tepme: [.018, .11] },
  bicak: { sarjor: null, tepme: [0, 0] }, bomba: { sarjor: null, tepme: [0, 0] }
};
export const turAd = { taarruz: 'Taarruz tüfeği', keskin: 'Keskin nişancı tüfeği', hafif: 'Hafif makineli', smg: 'Hafif makineli', pompali: 'Pompalı tüfek', agir: 'Ağır makineli', tabanca: 'Tabanca', bicak: 'Bıçak', bomba: 'El bombası' };
// Klip kuralları. sirt: iki el başka işte, silah sırta gider. sagel: silah sağ elde animasyonu izler. tekel: silah sol elde, sağ el bıçak/bomba kullanır
const SIRT = new Set(['Mumya_Selami', 'Merdiven_Tirman', 'Kenar_Cik', 'Kask_Tak', 'Kask_Cikar', 'Climb_1m', 'Pencere_Gec', 'Heal_Use', 'Revive_Kneel', 'Pickup', 'Loot_Open', 'Interact', 'Punch_Jab', 'Punch_Cross', 'Emote_Dance', 'Emote_Yes', 'Lobby_FoldArms', 'Swim_F', 'Swim_Idle', 'Freefall', 'Dive', 'Parachute', 'Vehicle_Driver', 'Vehicle_Passenger', 'Seat_Enter', 'Seat_Exit', 'Downed_Crawl', 'El_Salla', 'Asker_Selami', 'Zafer', 'Dans_Tavuk', 'Dans_Salsa', 'Perende', 'Icecek']);
const SAGEL = new Set(['Roll', 'Takla', 'Hit_Knockback', 'Death_Back', 'Death_Forward', 'Get_Up_Prone', 'Get_Up_Back', 'Olum_Arka', 'Olum_Sag', 'Olum_Sol', 'Olum_Diz', 'One_Atil', 'Silah_Incele']);
import { A as AY } from './ayar110.js'; import { aciVar, govdeAci, kolAci } from './aci110.js';
export const SAVAS = { kare: null, poz: null }; // Çanakkale savaş duruşu (savas55.js doldurur)
export const SON = [], EN98 = [] /* bütün eklerden sonra */, BOS98 = []; /* BOS98: elinde ve sırtında hiç silah yokken çalışan ekler */ // poz kaydedilmeden önce çalışan ekler (anim51.js)
const BICAKLI = /^(Idle|Walk_|Run_F|Sprint_F|Crouch_|Jump_)/;
export const EL_ISI = { Knife_Attack: 'Bicak', Knife_Slash_L: 'Bicak', Knife_Stab: 'Bicak', Grenade_Throw: 'ElBombasi' };
const PAR = ['Thumb', 'Index', 'Middle', 'Ring', 'Pinky'], BOG = ['Proximal', 'Intermediate', 'Distal'];
const GOVDE = ['Spine', 'Chest', 'UpperChest', 'Neck', 'Head'];

const _a = new V3(), _b = new V3(), _c = new V3(), _d = new V3(), _e = new V3(), _f = new V3(), _g = new V3(), _h = new V3(), _t = new V3(), _x = new V3();
const _q = new Q4(), _q1 = new Q4(), _q2 = new Q4(), _q3 = new Q4(), _qr = new Q4(), _qri = new Q4(), _eu = new THREE.Euler();
const _m = new M4(), _m2 = new M4(), _m3 = new M4(), _one = new V3(1, 1, 1), _s = new V3();

const mat = (o) => new M4().compose(new V3(...o.p), new Q4(...o.q), _one);
const ELK = {};
// bıçağın her türü için ayrı el tutuşu (bicaktut.js); yoksa eski ortak tutuş
const turu = rig => rig.T?.esya.Bicak?.userData.tur;
function elVeri(kar, sil, tur) { if (sil === 'Bicak' && tur && TUT['Erkek|' + tur]) sil = tur; const k = kar + '|' + sil; if (ELK[k]) return ELK[k]; const e = TUT[k] || EL[k] || TUT['Erkek|' + sil] || EL['Erkek|' + sil]; if (!e) return null; const o = ELK[k] = {};
  for (const s of ['R', 'L', 'M']) if (e[s]) { o[s] = { p: new V3(...e[s].p), q: new Q4(...e[s].q), f: e[s].f.map(a => new Q4(...a)), d: e[s].d?.map(a => new Q4(...a)) }; o[s].m = mat(e[s]); o[s].mi = o[s].m.clone().invert(); } return o; }

// ---- şarjör ayrımı: tek parça silahların şarjörü (yan görünüşteki çokgen) çalışma anında ayrı parçaya çevrilir; model dosyası değişmez
const BOLUK = new Map();
function icinde(pg, x, y) { let r = false; for (let i = 0, j = pg.length - 1; i < pg.length; j = i++) { const [xi, yi] = pg[i], [xj, yj] = pg[j]; if ((yi > y) !== (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) r = !r; } return r; }
export function parcala(w, ad) { // w: silah tutucusu (silah uzayı). userData.sar = şarjör düğümleri, userData.pompa
  const S = SILAH[ad], U = w.userData; if (!S || U.parca) return U; U.parca = true; U.sar = []; w.updateMatrixWorld(true); _m.copy(w.matrixWorld).invert();
  const ms = []; w.traverse(o => { if (o.isMesh) ms.push(o); });
  for (const o of ms) {
    if (/_Pompa/.test(o.name)) U.pompa = o;
    if (/_Sarjor|Pistol_Magazine/.test(o.name)) { U.sar.push(o); continue; }
    if (!S.sarP) continue;
    const key = o.geometry.uuid; let b = BOLUK.get(key);
    if (!b) { const g = o.geometry, p = g.attributes.position, ix = g.index, n = ix ? ix.count : p.count, A = [], B = []; _m2.multiplyMatrices(_m, o.matrixWorld);
      for (let i = 0; i < n; i += 3) { _a.set(0, 0, 0); const t = [0, 1, 2].map(k => ix ? ix.getX(i + k) : i + k); for (const v of t) _a.add(_b.fromBufferAttribute(p, v).applyMatrix4(_m2)); _a.multiplyScalar(1 / 3); (icinde(S.sarP, _a.z, _a.y) ? B : A).push(...t); }
      const mk = L => { const h = new THREE.BufferGeometry(); for (const k in g.attributes) h.setAttribute(k, g.attributes[k]); h.setIndex(L); h.boundingSphere = g.boundingSphere?.clone() || null; return h; };
      b = B.length ? { govde: mk(A), sar: mk(B) } : {}; BOLUK.set(key, b); }
    if (!b.sar) continue; o.geometry = b.govde; const m = new THREE.Mesh(b.sar, o.material); m.name = ad + '_Sarjor'; /* gölge düşürmez */ m.receiveShadow = o.receiveShadow; m.position.copy(o.position); m.quaternion.copy(o.quaternion); m.scale.copy(o.scale); o.parent.add(m); U.sar.push(m);
  }
  w.updateMatrixWorld(true); for (const o of [...U.sar, U.pompa].filter(Boolean)) { o.updateMatrix(); o.userData.m0 = o.matrix.clone(); o.userData.p2h = new M4().multiplyMatrices(_m, o.parent.matrixWorld); o.userData.h2p = o.userData.p2h.clone().invert(); o.matrixAutoUpdate = false; }
  if (S.kovan) { const f = new THREE.Group(), c = new THREE.Mesh(S.ust ? FISEK.g3 : FISEK.g, S.ust ? FISEK.m2 : FISEK.m), d = new THREE.Mesh(S.ust ? FISEK.g4 : FISEK.g2, S.ust ? FISEK.m3 : FISEK.m2); d.position.z = S.ust ? .034 : -.024; // ust: sürgülü tüfeğe üstten tek tek tüfek mermisi
    f.add(c, d); f.visible = false; f.matrixAutoUpdate = false; w.add(f); U.fisek = f; U.fisek0 = new M4().makeTranslation(...S.kovan); }
  return U; }
const FISEK = { g: new THREE.CylinderGeometry(.0098, .0098, .046, 12).rotateX(Math.PI / 2), g2: new THREE.CylinderGeometry(.0105, .0105, .012, 12).rotateX(Math.PI / 2), m: new THREE.MeshStandardMaterial({ color: 0xa8261c, roughness: .55 }), m2: new THREE.MeshStandardMaterial({ color: 0xc9a24a, metalness: .4, roughness: .35 }), g3: new THREE.CylinderGeometry(.0058, .006, .052, 12).rotateX(Math.PI / 2), g4: new THREE.CylinderGeometry(.0009, .0039, .027, 10).rotateX(Math.PI / 2), m3: new THREE.MeshStandardMaterial({ color: 0xb06a3c, metalness: .4, roughness: .35 }) };
function oteles(o, H) { if (!H) o.matrix.copy(o.userData.m0); else o.matrix.copy(o.userData.h2p).multiply(H).multiply(o.userData.p2h).multiply(o.userData.m0); o.matrixWorldNeedsUpdate = true; } // H: silah uzayında hareket

// ---- şarjör değiştirme eğrisi. t 0..1 → a: 0 kundak / 1 şarjör tutuşu, d: şarjörün çıkma payı, k: kemere gitme payı, gor: şarjör görünür, tak: şarjör silahta, egim: silahın yatması
const dolum = (S, Pf) => S?.ust ? 'mermi' : Pf.sarjor; // sürgülü tüfek (S.ust): üstten beş mermi
export function sarjorEgri(tip, t, o = {}) {
  o.a = 0; o.d = 0; o.k = 0; o.gor = true; o.tak = true; o.fis = false; o.egim = ss(0, .14, t) * (1 - ss(.86, 1, t));
  if (tip === 'fisek' || tip === 'mermi') { const N = tip === 'mermi' ? 5 : 4, a0 = .06, a1 = .92, u = clamp((t - a0) / (a1 - a0), 0, .9999) * N, s = u % 1; o.a = ss(0, a0 + .06, t) * (1 - ss(.92, 1, t)); // her fişek: kemer → yükleme ağzı → içeri
    const i = u | 0; o.k = (i === 0 ? ss(.0, .34, s) : 1 - 0) * (1 - ss(.42, .74, s)); if (i > 0 && s < .3) o.k = ss(0, .28, s); o.d = 1 - ss(.72, .92, s); o.fis = s > .36 && s < .93 && t > a0 && t < a1; o.tak = false; return o; }
  o.a = ss(.02, .15, t) * (1 - ss(.80, .93, t));
  o.d = ss(.18, .30, t) * (1 - ss(.64, .75, t)); o.k = ss(.26, .42, t) * (1 - ss(.50, .66, t)); o.tak = t < .18 || t > .75; o.gor = !(t > .39 && t < .53); return o; }

// ---- kemik yardımcıları
function dondur(b, eksenW, ang) { if (!(Math.abs(ang) > 1e-5)) return; b.parent.getWorldQuaternion(_q).invert(); _x.copy(eksenW).applyQuaternion(_q).normalize(); b.quaternion.premultiply(_q1.setFromAxisAngle(_x, ang)); b.updateMatrixWorld(true); }
function kolIK(U, F, H, hedef) { // iki kemikli IK
  U.getWorldPosition(_a); F.getWorldPosition(_b); H.getWorldPosition(_c); const ab = _a.distanceTo(_b), bc = _b.distanceTo(_c); if (ab < 1e-4 || bc < 1e-4) return 0; const d = _a.distanceTo(hedef), L = clamp(d, Math.abs(ab - bc) + 1e-3, (ab + bc) * .9995);
  const c0 = Math.acos(clamp(_d.subVectors(_a, _b).normalize().dot(_e.subVectors(_c, _b).normalize()), -1, 1)), c1 = Math.acos(clamp((ab * ab + bc * bc - L * L) / (2 * ab * bc), -1, 1));
  _f.crossVectors(_d.subVectors(_c, _a), _e.subVectors(_b, _a)); if (_f.lengthSq() < 1e-10) _f.set(1, 0, 0); dondur(F, _f.normalize(), c1 - c0);
  H.getWorldPosition(_c); _d.subVectors(_c, _a).normalize(); _e.subVectors(hedef, _a).normalize(); const an = Math.acos(clamp(_d.dot(_e), -1, 1)); _f.crossVectors(_d, _e); if (_f.lengthSq() > 1e-12) dondur(U, _f.normalize(), an);
  return Math.max(0, d - (ab + bc) * .9995); }
function dirsek(U, F, H, yon) { U.getWorldPosition(_a); F.getWorldPosition(_b); H.getWorldPosition(_c); _d.subVectors(_c, _a); const L = _d.length(); if (L < 1e-4) return; _d.divideScalar(L);
  _e.subVectors(_b, _a); _e.addScaledVector(_d, -_e.dot(_d)); _f.copy(yon).addScaledVector(_d, -yon.dot(_d)); if (_e.lengthSq() < 1e-7 || _f.lengthSq() < 1e-7) return; _e.normalize(); _f.normalize();
  let an = Math.acos(clamp(_e.dot(_f), -1, 1)); if (_g.crossVectors(_e, _f).dot(_d) < 0) an = -an; dondur(U, _d, an); }
function bukum(F, H, e) { const h0 = e.h0; // elin kendi ekseni etrafındaki dönüşünün yarısını ön kola dağıt (bilek burulup incelmez)
  _d.copy(H.position).normalize(); _q2.copy(H.quaternion).multiply(_q3.copy(h0).invert()); if (_q2.w < 0) _q2.set(-_q2.x, -_q2.y, -_q2.z, -_q2.w); let tw = 2 * Math.atan2(_q2.x * _d.x + _q2.y * _d.y + _q2.z * _d.z, _q2.w); if (e.tw !== undefined) { const n = Math.round((e.tw - tw) / (2 * Math.PI)) * 2 * Math.PI; if (Math.abs(tw + n) < 4.3) tw += n; } e.tw = tw; /* ±180° sınırında ön kol tek karede 103° dönmesin: dönüş önceki kareden sürdürülür */ const at = Math.abs(tw), k = at > Math.PI ? Math.sign(tw) * lerp(.9, -.9, (at - Math.PI) / (4.3 - Math.PI)) : clamp(tw * .5, -.9, .9); if (Math.abs(k) < 1e-3) return;
  _q2.setFromAxisAngle(_d, k); F.quaternion.multiply(_q2); H.quaternion.premultiply(_q2.invert()); F.updateMatrixWorld(true); }

// ---- karakter kurulumu: kemikler, bağlama pozu, karakter ölçüleri
export function kur(rig, kar) {
  const B = rig.bones, K = KAR[kar]; rig.kar = kar; if (!K || !B.UpperChest || !B.Right_Hand || !B.Left_Hand) { rig.tutar = false; return; } rig.tutar = true;
  const T = rig.T = { K, qC: new Q4(...K.qC).invert(), qH: new Q4(...K.qH), qB: new Q4(...K.qB).invert(), cep: new V3(...K.cep), goz: new V3(...K.goz), sirtZ: K.sirt[2], kalca: new V3(...K.kalca), kolB: K.kol[0] + K.kol[1],
    S: { o: new V3(), e: new V3(), y: 0, st: 0, wp: 0, pr: 0, eg: 0, tel: 0, sh: 0, bas: 0 }, wR: 0, wL: 0, sil: {}, tasi: [], esya: {}, tep: 0, pompaT: 9, rl: -1, ilk: true, el: {}, taban: 0, hataR: 0, hataL: 0 };
  for (const y of ['Right', 'Left']) { const g = []; PAR.forEach(f => BOG.forEach(s => g.push(B[`${y}_${f}${s}`] || null))); T.el[y] = { S: B[y + '_Shoulder'], U: B[y + '_UpperArm'], F: B[y + '_LowerArm'], H: B[y + '_Hand'], g, h0: B[y + '_Hand'].quaternion.clone(), g0: g.map(b => b?.quaternion.clone()) }; }
  T.liste = [B.Hips, ...GOVDE.map(n => B[n]), ...['Right', 'Left'].flatMap(y => { const e = T.el[y]; return [e.S, e.U, e.F, e.H, ...e.g]; })].filter(Boolean); T.anim = T.liste.map(b => b.quaternion.clone()); T.yaz = T.liste.map(b => b.quaternion.clone()); T.idx = new Map(T.liste.map((b, i) => [b, i])); }
// Karıştırıcı değişmeyen kemiği yeniden yazmaz: IK'nın yazdığı değer animasyon sanılmasın diye animasyon pozu ayrı saklanır
function animPozu(T) { const L = T.liste; for (let i = 0; i < L.length; i++) { const q = L[i].quaternion, y = T.yaz[i], a = T.anim[i]; if (q.x === y.x && q.y === y.y && q.z === y.z && q.w === y.w) q.copy(a); else a.copy(q); } }
function yazPozu(T) { const L = T.liste; for (let i = 0; i < L.length; i++) T.yaz[i].copy(L[i].quaternion); }

// ---- silah takma. normalized: oyunun model kopyalayıcısı. anim=true: eskisi sırta, yenisi sırttan ele (yumuşak)
export function silahTak(rig, ad, normalized, anim) { const T = rig.T; if (!T) return null; let o = T.sil[ad];
  if (!o) { const w = normalized(ad, {}); w.matrixAutoUpdate = false; rig.root.add(w); parcala(w, ad); o = T.sil[ad] = { ad, w, ks: 1, S: SILAH[ad], P: PROFIL[SILAH[ad].tur] }; }
  if (!anim) { for (const k in T.sil) if (k !== ad) T.sil[k].ks = 1; o.ks = rig.holstered ? 1 : 0; T.ilk = true; }
  T.ad = ad; T.tur = o.S.tur; if (!T.tasi.includes(ad)) T.tasi = [ad]; return o; }
export function tasinan(rig, adlar, normalized, yukluMu) { const T = rig.T; if (!T) return; T.tasi = adlar.slice(); for (const x of adlar) { const a = x.replace('~', ''); if (!T.sil[x] && yukluMu(a) && SILAH[a]) { const w = normalized(a, {}); w.matrixAutoUpdate = false; rig.root.add(w); parcala(w, a); T.sil[x] = { ad: a, w, ks: 1, S: SILAH[a], P: PROFIL[SILAH[a].tur] }; } }
  for (const a in T.sil) if (!adlar.includes(a) && a !== T.ad) { rig.root.remove(T.sil[a].w); delete T.sil[a]; } }
export function esyaTak(rig, ad, normalized) { const T = rig.T; if (!T || T.esya[ad]) return T?.esya[ad]; if (!elVeri(rig.kar, ad)) return null; const H = T.el.Right.H, w = normalized(ad, {}), e = elVeri(rig.kar, ad, w.userData.tur); H.getWorldScale(_s); // elin yerel uzayı ölçekli: metreye çevir
  w.matrixAutoUpdate = false; w.matrix.copy(e.R.mi); w.matrix.premultiply(_m.makeScale(1 / _s.x, 1 / _s.y, 1 / _s.z)); w.visible = false; H.add(w); return T.esya[ad] = w; }
export function atis(rig) { const T = rig.T; if (!T) return; T.tep = 1; T.tepT = 0; T.tepG = Math.min(2.2, itme(T.ad)); T.tepR = (Math.random() - .5) * 2; T.sek = Math.min(1, (T.sek || 0) + .30); /* seri ateşte namlu yukarıda kalır */ if (T.tur === 'pompali' || SILAH[T.ad]?.surgu) T.pompaT = 0; }

// elden sırta yol: sağ omzun üstünden yay; ara yön namlu yukarı (180°'lik ani dönüş olmaz)
function gecis(rig, T, o, ks, t, q) { const SW = o.S, tab = SW.tur === 'tabanca', k = ss(0, 1, ks); sirtPozu(rig, T, o, _m2); _m2.decompose(_c, _q1, _s); _q3.setFromAxisAngle(Y, T.S.y); _a.set(...SW.kabza).applyQuaternion(q).add(t); _b.set(...SW.kabza).applyQuaternion(_q1).add(_c); kokNokta(rig, T.el.Right.U, _d); _d.add(_e.set(-.13, tab ? -.18 : .16, tab ? .05 : -.02).applyQuaternion(_q3));
  if (tab) q.slerp(_q1, k); else { _qo.setFromAxisAngle(_e.set(1, 0, 0), -1.45).premultiply(_q3); if (_qo.dot(q) < 0) _qo.set(-_qo.x, -_qo.y, -_qo.z, -_qo.w); if (_q1.dot(_qo) < 0) _q1.set(-_q1.x, -_q1.y, -_q1.z, -_q1.w); q.slerp(_qo, k); _qo.slerp(_q1, k); q.slerp(_qo, k); }
  _e.copy(_a).multiplyScalar((1 - k) * (1 - k)).addScaledVector(_d, 2 * k * (1 - k)).addScaledVector(_b, k * k); t.copy(_e).sub(_a.set(...SW.kabza).applyQuaternion(q)); }
// kök uzayında kemik dönüş farkı (bağlama pozuna göre)
function fark(b, qBindInv, out) { b.getWorldQuaternion(out).premultiply(_qri).multiply(qBindInv); return out; }
function kokNokta(rig, b, out) { return rig.root.worldToLocal(b.getWorldPosition(out)); }

const _dl = new V3(), _tg = new V3(), _qg = new Q4(), _q2g = new Q4(), _hg = new V3(), _qo = new Q4();
function icNokta(S) { const L = []; if (S.dip) for (const [y, z] of [[.05, .012], [-.07, .012], [0, .1], [0, .2], [-.03, .3]]) for (const x of [-.018, .018]) { const v = new V3(x, S.dip[1] + y * (z < .05 ? 1 : .4), S.dip[2] + z); v.w = z < .05 ? 0 : .008; L.push(v); } else { const v = new V3(0, S.kabza[1] + .06, S.kutu[0][2]); v.w = .03; L.push(v); } return L; }
function onYuzey(Y, x, y) { const i = (x - Y.x0) / Y.a, j = (y - Y.y0) / Y.a; if (i < 0 || j < 0 || i >= Y.n - 1 || j >= Y.m - 1) return -9; const a = i | 0, b = j | 0, u = i - a, v = j - b, z = Y.z, k = b * Y.n + a, p = z[k], q = z[k + 1], r = z[k + Y.n], s = z[k + Y.n + 1]; if (p < -5 || q < -5 || r < -5 || s < -5) return -9; return (p * (1 - u) + q * u) * (1 - v) + (r * (1 - u) + s * u) * v; }
// Omuz ve iki el aynı tüfek hedefini izler. Adımın zamanını karakterin
// o an oynayan klibinden al, böylece düşük FPS'de de ayrı bir sayaç kaymaz.
const YURU_TUFEK = /^(Walk_[FBLR]|Crouch_Walk_[FBLR])$/;
const TUFEK_POZ = /^(Rifle_Hold|Crouch_Idle|Run_[FBLR]|Rifle_Sprint|Jump_Air|Jump_Land)$/;
function tufekHareket(rig, T, o, klip, mod, nis, kapali, dt, lod) {
  const S = T.S, a = rig.cur, sl = rig.sl;
  const yuru = YURU_TUFEK.test(klip);
  const etkin = a && !kapali && !rig.hv && !rig.svK &&
    mod !== 'lobi' && o.P.capraz && (yuru || TUFEK_POZ.test(klip));
  T.ciftTutus = !!etkin && T.rl < 0;
  if (!etkin) {
    if (S.tufek) S.tufek.y = S.tufek.z = S.tufek.eg = S.tufek.don = S.tufek.yat = 0;
    return;
  }
  const h = S.tufek ||= { y: 0, z: 0, eg: 0, don: 0, yat: 0 };
  let y = 0, z = 0, eg = 0, don = 0, yat = 0;
  if (!nis) {
    const cok = klip.startsWith('Crouch'), kos = klip.startsWith('Run_');
    const depar = mod === 'depar', hava = klip === 'Jump_Air';
    const inis = klip === 'Jump_Land' ? Math.sin(Math.PI * clamp(a.time / a.getClip().duration, 0, 1)) : (sl.ck || 0);
    // Göğse yakın taşıma. Çömelirken namluyu dizlerin üstünde tut.
    if (!depar) {
      y = cok ? -.018 : kos ? -.028 : -.044;
      z = cok ? .018 : .012;
      eg = cok ? -.045 : kos ? -.065 : .105;
      don = cok ? .12 : kos ? -.14 : .235;
      yat = cok ? -.04 : kos ? .045 : -.095;
    }
    if (hava) {
      const vy = clamp(sl.k ?? 0, -1, 1);
      y = .018 + .018 * vy; z = -.018;
      eg = -.14 + .075 * vy; don = -.09; yat = .04;
    } else if (lod === 0 && (yuru || kos || depar)) {
      const c = a.getClip(), u = (a.time / c.duration - (c.userData?.ev || 0)) * Math.PI * 2;
      const v = Math.sin(u), b = Math.cos(2 * u + .55);
      const k = cok ? .42 : yuru ? .62 : depar ? .53 : 1;
      y += .010 * b * k; z -= .007 * v * k;
      eg += .023 * b * k; don += .046 * v * k; yat += .034 * v * k;
    }
    y -= .03 * inis; eg += .095 * inis; z += .018 * inis;
  }
  // Nişanda ek hareketi hızla söndür. Atış ve şarjör kendi hedefini kullanır.
  const k = T.ilk || (nis && T.rl >= 0) ? 1 : ease(dt, nis ? 31 : 24);
  h.y += (y - h.y) * k; h.z += (z - h.z) * k;
  h.eg += (eg - h.eg) * k; h.don += (don - h.don) * k; h.yat += (yat - h.yat) * k;
  if (nis && Math.abs(h.don) + Math.abs(h.eg) + Math.abs(h.y) < .0001) return;
  _q.multiply(_q1.setFromEuler(_eu.set(h.eg, h.don, h.yat, 'YXZ')));
  _b.copy(Z).applyQuaternion(_q).multiplyScalar(h.z);
  _b.y += h.y;
  _t.add(_b);
  if (S.dep > .01) _dl.add(_b);
}

// ---- ana işlev: her karede karıştırıcıdan sonra. pitch: nişan yüksekliği (rad), dt: geçen süre, lod: 0 yakın, 1 uzak (parmak/omuz ayrıntısı yok)
export function tutus(rig, pitch = 0, dt = 1 / 60, lod = 0) {
  geri99(rig); const T = rig.T; if (!T || !T.ad) { if (T?.el?.Left) { kalca99(rig, T, dt, rig.curName || ''); govde99(rig, T, dt, lod, rig.curName || '', true); kol99(rig, T, dt, lod, rig.curName || '', true); } if (T && serbest62(rig)) for (const k in T.esya) T.esya[k].visible = false; if (T && aciVar(rig)) { animPozu(T); govdeAci(rig); kolAci(rig); yazPozu(T); } if (T && rig.al98) for (const f of BOS98) f(rig, T, dt, lod, rig.curName || ''); return; } const B = rig.bones, S = T.S, klip = durus62(rig, rig.curName || 'Rifle_Hold'); dt = clamp(dt, 1 / 240, .25); const hamDt = dt; if (T.ilk) dt = 9; T.dt = dt; T.no = (T.no || 0) + 1;
  once97(rig); animPozu(T); if (rig.yum) yumrukUygula(rig, klip, dt); if (rig.bmb) bombaUygula(rig, klip, dt); rig.root.updateMatrixWorld(true); const SL = salinim(rig, T, klip, dt, lod); kalca99(rig, T, hamDt, klip); yon97(rig, T, klip, dt); /* (97) yön, dalış ve yatarken şarjör */ rig.root.getWorldQuaternion(_qr); _qri.copy(_qr).invert();
  T.bkS = KLIPTEN[klip] ? 0 : (T.bkS ?? 1) + dt; const bkS = T.bkS > 0 && T.bkS < .17; /* bıçaktan silaha dönüş */ if (KLIPTEN[klip]) rig.bicakT = Math.max(rig.bicakT || 0, 8); else if (rig.bicakT > 0) rig.bicakT -= dt; // silahsızken bıçak vuruştan sonra bir süre elde kalır (bıçaklı depar)
  // hangi silah elde: önce eskisi sırta gider, sonra yenisi gelir
  const cur = T.sil[T.ad]; if (!cur) return; const sirtK = rig.holstered || SIRT.has(klip); let eski = null; for (const k in T.sil) if (k !== T.ad && T.sil[k].ks < .999) eski = T.sil[k];
  const hiz = dt / (rig.hizAl > 0 ? .11 : rig.kar === 'Ali' ? AY.silSn : .28); if (rig.hizAl > 0) rig.hizAl -= dt; for (const k in T.sil) { const o = T.sil[k]; if (o === cur && !sirtK) { if (!eski || eski.ks > .8 || T.ilk) o.ks = Math.max(0, o.ks - hiz); } else o.ks = Math.min(1, o.ks + hiz); }
  const o = eski && eski.ks < .8 ? eski : cur, Pf = o.P, tab = o.S.tur === 'tabanca', w = o.w, ks = o.ks, ali = serbest62(rig), isi = ali ? undefined : EL_ISI[klip] || (rig.bmb && sirtK ? 'ElBombasi' : rig.bicakT > 0 && sirtK && BICAKLI.test(klip) ? 'Bicak' : undefined), sagel = (ali || SAGEL.has(klip)) && !sirtK && !(klip === 'One_Atil' && rig.cur?.time > .46);
  const prone = klip.startsWith('Prone') || klip === 'One_Atil' && rig.cur?.time > .46 /* dalışta göğüs yere değince silah doğrulur */, crouch = klip.startsWith('Crouch'), ly = (rig.legYaw || 0) * (1 - SL.yon), rlA = rig.kar === 'Ali' ? T.rl * AY.sarK : T.rl, rl = T.rl >= 0 && T.rl < 1 && rlA < 1 && ks < .1 && !isi ? rlA : -1, nis = rig.nisanda || /^(Fire_Rifle|Pistol_Fire)$/.test(klip) || rl >= 0;
  const mod = rig.carry === 'lobi' && !isi ? 'lobi' : isi ? 'tekel' : prone ? 'yat' : klip === 'Rifle_Sprint' || (rig.carry === 'depar' && rl < 0) || (SAVAS.capraz && SAVAS.capraz(rig, klip, nis)) ? 'depar' : nis ? 'nisan' : klip === 'Run_F' || klip === 'Jump_Air' ? 'kos' : 'hazir';
  const p = SAVAS.poz ? SAVAS.poz(rig, mod, Pf, klip, o.S.tur) : Pf[mod], aliK = rig.kar === 'Ali' && mod !== 'lobi' && mod !== 'tekel', r = ease(dt, nis ? (aliK ? AY.nisGir : 14) : bkS ? 2.6 + 38 * T.bkS : aliK ? AY.nisCik : 9), gov = ks < .5 && !sagel && !prone && mod !== 'depar' && mod !== 'lobi' ? 1 : 0;
  { const n = mod === 'nisan' || mod === 'yat', d = Math.PI / 180; /* (110) Ali'nin silah tutuşu panelden ayarlanır */ _a.set(p[0], p[1], p[2]); if (aliK) _a.add(_b.set(-(n ? AY.niX : AY.siX), n ? AY.niY : AY.siY, Math.min(0, n ? AY.niZ : AY.siZ)).multiplyScalar(.01)); S.o.lerp(_a, r); S.iz = (S.iz || 0) + ((aliK ? Math.max(0, n ? AY.niZ : AY.siZ) * .01 : 0) - (S.iz || 0)) * r; /* ileri payı göğüs itmesinden sonra eklenir */ _a.set(p[3], p[4], p[5]); if (aliK) _a.add(n ? _b.set(0, 0, AY.niC * d) : _b.set(-AY.siA * d, -AY.siB * d, AY.siC * d)); S.e.lerp(_a, r); } const y62 = yatik62(rig), gz = y62 >= 0; S.st += ((gz && ks < .5 && !sagel && mod !== 'depar' && mod !== 'lobi' ? 1 - y62 : gov) - S.st) * ease(dt, gz ? 26 : 9); S.pr += ((gz ? y62 : prone ? 1 : 0) - S.pr) * ease(dt, gz ? 26 : 9); S.eg += ((crouch ? 1 : 0) - S.eg) * ease(dt, 9); S.nis = (S.nis || 0) + ((mod === 'nisan' || mod === 'yat' ? 1 : 0) - (S.nis || 0)) * r; S.sh += ((sagel ? 1 : 0) - S.sh) * ease(dt, 12); const inc = klip === 'Silah_Incele' && !sirtK; S.inc = (S.inc || 0) + ((inc ? 1 : 0) - (S.inc || 0)) * ease(dt, 9);
  S.wp += ((mod === 'nisan' || mod === 'yat' ? 1 : mod === 'hazir' ? .85 : mod === 'kos' ? .5 : 0) - S.wp) * ease(dt, 9); const pt = clamp(pitch, -.95, .95) * S.wp; S.y += (ly - S.y) * ease(dt, 20);
  if (T.tep) { const t = T.tepT = (T.tepT || 0) + dt; T.tep = t > .5 ? 0 : Math.exp(-11 * t) * Math.cos(11 * t); } if (T.sek) { T.sek *= Math.exp(-dt * 6); if (T.sek < .004) T.sek = 0; } // silah geri iter, namlu kalkar, sonra hafifçe aşağı geçip oturur
  T.pompaT += dt;
  // 1) gövde: omuz hattı nişana döner, öne eğim, nişan yüksekliği bele dağılır, baş nişana bakar
  rig.svK = SAVAS.kare ? SAVAS.kare(rig, klip, dt, nis) : null; govde(rig, T, S, Pf, pt + (T.tep && !prone ? T.tep * T.tepG * .040 : 0), pitch, lod, prone); if (lod < 2) basCevir(rig, rig.legYaw || 0); if (rig.carry !== 'lobi') { _c.set(0, 0, 1).applyQuaternion(_qr); dikGovde(rig, klip, Math.atan2(_c.x, _c.z) + (rig.legYaw || 0) * (rig.kar === 'Ali' ? 1 - SL.yon : 1), dt); } govde99(rig, T, hamDt, lod, klip); govdeAci(rig); const yan = lod < 2 ? egilGovde(rig) : 0;
  // 2) silahın eldeki yeri (kök uzayı)
  const ev = elVeri(rig.kar, o.ad); let depL = 0;
  const C = B.UpperChest; fark(C, T.qC, _q2); kokNokta(rig, C, _h); _q2g.copy(_q2); _hg.copy(_h); const A = T.el.Right, U = A.U; _q3.setFromAxisAngle(Y, S.y);
  // omuz cebi: ayakta göğse bağlı; yatarken omuz ekleminin önünde
  _t.copy(T.cep).applyQuaternion(_q2).add(_h); if (S.pr > .001) { kokNokta(rig, U, _a); _a.add(_b.set(.045, .05, .125).applyQuaternion(_q3)); _t.lerp(_a, S.pr); }
  S.dep = (S.dep || 0) + ((mod === 'depar' || mod === 'tekel' ? 1 : 0) - (S.dep || 0)) * r; let gy = 0; if (S.dep > .01) { _a.copy(Z).applyQuaternion(_q2); gy = Math.atan2(_a.x, _a.z) - S.y; gy = clamp(Math.atan2(Math.sin(gy), Math.cos(gy)), -.7, .7) * .8 * S.dep; } // deparda silah göğüsle birlikte salınır
  _q.setFromEuler(_eu.set(S.e.x - pt, S.e.y + S.y + gy, S.e.z + yan * .30, 'YXZ')); const SW = o.S; let dip = SW.dip;
  if (tab) { // tabanca: kollar uzanır; kabza göz hizasının altında, uzaklık karakterin kol boyuna göre
    kokNokta(rig, B.Head, _a); fark(B.Head, _q1.copy(T.qH).invert(), _q1); const gy = _a.y + T.goz.y * .9; kokNokta(rig, B.Neck, _b); _a.set(0, 0, T.kolB * .80 * S.o.z).applyEuler(_eu.set(-pt, 0, 0)); _t.set(_b.x, gy - (SW.gez - SW.kabza[1]), _b.z).add(_a.applyQuaternion(_q3)); _t.add(_a.set(S.o.x, S.o.y, 0).applyQuaternion(_q3)); _a.set(...SW.kabza); }
  else { if (!dip) dip = [0, SW.kabza[1] + .03, SW.kabza[2] - .17]; // dipçiksiz hafif makineli: omuzdan ayrık
    _a.set(S.o.x, S.o.y, S.o.z).applyQuaternion(_q3); _t.add(_a);
    if (S.nis > .01) { kokNokta(rig, B.Head, _a); fark(B.Head, _q1.copy(T.qH).invert(), _q1); _a.add(_b.copy(T.goz).applyQuaternion(_q1)); _t.y += clamp(_a.y - (_t.y + SW.gez - dip[1]), -.05, .05) * S.nis; } // nişangâh göz hizasına yaklaşır
    if (S.nis > .01) { kokNokta(rig, B.Head, _a); _b.set(1, 0, 0).applyQuaternion(_q3); const kay = _a.sub(_t).dot(_b) - lerp(.05, .075, S.pr); if (kay < 0) _t.addScaledVector(_b, Math.max(kay, -.09) * S.nis); } // yüz silahın içine girmez: silah yanağın sağında kalır
    S.tek = (S.tek || 0) + ((mod === 'tekel' ? 1 : 0) - (S.tek || 0)) * r;
    if (S.dep > .01 && ev.L && Pf.capraz) { // depar (v36): ateş tutuşundaki gibi göğsün önünde iki elle, namlu sola ve az aşağı; tek elle taşırken (bomba) sağ omzun önünde dik
      const sc = T.kolB / .54; kokNokta(rig, U, _dl); const tk = S.tek, cz = Pf.capraz - 1; /* v56: her haritada aynı duruş: namlu sola yan, hafif aşağı, silah biraz yatık */ _dl.add(_b.set(lerp(.325, .045, tk), lerp(-.225, -.075, tk), lerp(.285, .345, tk) + cz).multiplyScalar(sc).applyQuaternion(_q3)); kokNokta(rig, U, _c); _c.add(_b.set(lerp(.015, .045, tk), lerp(-.150, -.40, tk), lerp(.135, .10, tk) + cz).multiplyScalar(sc).applyQuaternion(_q3)); { const a = rig.cur, sv = a && /Sprint_F|Rifle_Sprint|^Run_/.test(klip) ? Math.min(1, Math.abs(a.timeScale)) : 0; S.sal = (S.sal || 0) + (sv - (S.sal || 0)) * r; if (S.sal > .01 && a) { const cl = a.getClip(), u = (a.time / cl.duration - (cl.userData?.ev || 0)) * 6.2832, s = Math.sin(u) * S.sal * sc, c = Math.cos(u * 2 + .7) * S.sal * sc; _dl.add(_b.set(s * .040, c * .016 + s * .030, s * .012).applyQuaternion(_q3)); _c.add(_b.set(s * .026, c * .020 - s * .022, -s * .020).applyQuaternion(_q3)); } } // koşu adımıyla silah iki elle birlikte sağa sola salınır
      _b.subVectors(_dl, _c).normalize();
      _q1.setFromEuler(_eu.set(Math.asin(clamp(-_b.y, -1, 1)), Math.atan2(_b.x, _b.z), S.e.z - .20 * (1 - S.tek), 'YXZ')); _q.slerp(_q1, S.dep); _dl.addScaledVector(_b, -.105); depL = (ev.L.p.z + SW.kabza[2]) / 2; }
    _a.set(...dip); }
  tufekHareket(rig, T, o, klip, mod, nis, sirtK || ks > 0 || isi || sagel || rig.yok || rig.silahGizli, dt, lod);
  if (T.tep || T.sek) { const g = T.tep * T.tepG, k = 1.7 * Math.min(1.45, T.tepG); /* (102) 3. şahısta da 1. şahıstaki kadar görünür: silah omza doğru en çok 8,5 cm geri gelir, namlu her atışta kalkıp yana seker, seride yukarıda kalır */ _t.add(_b.set(0, 0, -Math.min(.085, Pf.tepme[0] * k * 1.7) * T.tep).applyQuaternion(_q)); _q.multiply(_q1.setFromEuler(_eu.set(-Math.min(tab ? .30 : .22, Pf.tepme[1] * k * 2.1) * T.tep - (tab ? .03 : .055) * (T.sek || 0) * (1 - S.pr * .6), T.tepR * .028 * g, T.tepR * .060 * g, 'YXZ'))); }
  // şarjör: silah şarjör yuvası sol ele dönük yatar
  const E = T.E ||= {}; let eg = 0; const dl = dolum(o.S, Pf); if (rl >= 0) { sarjorEgri(dl, rl, E); eg = E.egim; } if (eg) { _q.multiply(_q1.setFromEuler(_eu.set(tab ? -.30 * eg : -.14 * eg, 0, (dl === 'mermi' ? .16 : dl === 'fisek' ? .5 : dl === 'serit' ? -.12 : -.32) * eg, 'YXZ'))); _t.y -= (tab ? .11 : .045) * eg; if (tab) _t.sub(_b.set(.02, 0, .10 * eg).applyQuaternion(_q3)); }
  _t.sub(_a.applyQuaternion(_q)); // silah kökü
  if (depL) { _dl.sub(_b.set(0, dip[1], depL).applyQuaternion(_q)); _t.lerp(_dl, S.dep); }
  if (S.pr > .5) { // yatarken silah zemine girmez
    let mn = 9; for (const i of [0, 1]) for (const j of [0, 1]) mn = Math.min(mn, _b.set(0, SW.kutu[0][1], SW.kutu[i][2] * (j ? .5 : 1)).applyQuaternion(_q).y); if (_t.y + mn < .012) _t.y = .012 - mn; }
  // dipçik/gövde göğse girmez: karakterin ölçülmüş ön yüzeyine göre öne itilir
  if (S.pr < .98 && !sagel) { let g = 0; _q3.copy(_q2g).invert(); for (const n of (SW.ic ||= icNokta(SW))) { _a.copy(n).applyQuaternion(_q).add(_t).sub(_hg).applyQuaternion(_q3); if (_a.z > -.12) g = Math.max(g, onYuzey(T.K.yuz, _a.x, _a.y) + n.w + .035 * S.dep - _a.z); } g = Math.min(g, .22) * (1 - S.pr); S.gi = S.gi === undefined || T.ilk || !(T.dt < 1) ? g : S.gi + clamp(g - S.gi, -T.dt * .7, T.dt * .9); /* itme tek karede açılıp kapanmaz: deparda silah 7 cm sıçrıyor, sol el yetişemiyordu */ if (S.gi > .0005) _t.add(_a.set(0, 0, S.gi).applyQuaternion(_q2g)); _q3.setFromAxisAngle(Y, S.y); } if (S.iz > .0005) _t.add(_a.set(0, 0, S.iz * (1 - S.sh)).applyQuaternion(_q3.setFromAxisAngle(Y, S.y)));
  if (S.inc > .004) inceEl(rig, T, S.inc);
  // sağ elde animasyonu izleme (yuvarlanma, ölüm)
  const elde51 = S.sh > .001 && !(ks > 0); if (S.sh > .001 && !elde51) { _m.copy(rig.root.matrixWorld).invert().multiply(A.H.matrixWorld); _m.decompose(_a, _q1, _s); _m.compose(_a, _q1, _one).multiply(ev.R.mi); _m.decompose(_a, _q1, _s); _t.lerp(_a, S.sh); _q.slerp(_q1, S.sh); }
  // 3) sırt ↔ el: sağ omzun üstünden yay çizer
  if (ks > 0) gecis(rig, T, o, ks, _t, _q);
  // 4) kollar
  const elde = 1 - ss(.35, .8, ks), solda = 1 - ss(.02, .4, ks), wr = sagel || isi ? 0 : elde, wl = inc ? 1 : sagel ? 0 : isi ? (sirtK ? 0 : 1) : solda; T.brk = wr < T.wR - .02 || wl < T.wL - .02; T.wR += (wr - T.wR) * ease(dt, 16); T.wL += (wl - T.wL) * ease(dt, 13); if (T.ilk) { T.wR = wr; T.wL = wl; }
  const pd = o.w.userData.pompa ? pompa(o, T.pompaT) : 0; const Lv = ev.L || ev.R;
  const solK = rl < 0 ? 1 : Math.max(1 - ss(0, .08, rl), ss(.84, .93, rl)); // şarjör değişirken sol el payı yumuşak kalkıp geri gelir: silah tek karede kaymaz
  for (let tur = 0; tur < 2; tur++) { // yetişmeyen el varsa silah o kadar geri çekilir: eller boşta kalmaz
    _m.compose(_t, _q, _one); _m2.multiplyMatrices(rig.root.matrixWorld, _m); // silah → dünya
    let ek = 0; if (T.wR > .5 && tur === 0) ek = 0;
    if (T.wL > .5 && solK > .01 && ev.L && S.inc < .02) { _a.copy(ev.L.p); _a.z += pd; _a.applyMatrix4(_m2); T.el.Left.U.getWorldPosition(_b); const d = _a.distanceTo(_b) - T.kolB * (lod ? .99 : 1.03 + .06 * S.pr); if (d > 0 && !tab) ek = d * solK; }
    if (!ek) break; _a.sub(_b).normalize().applyQuaternion(_qri); _t.addScaledVector(_a, -ek * T.wL); }
  if (lod < 2 && !sagel && S.inc < .02) { const kL = T.wL > .02 && ev.L ? T.wL * solK : 0, kR = T.wR > .02 ? T.wR : 0; // köprücük payıyla da yetişmeyen kol kalırsa silah o omza doğru birkaç mm–cm yaklaşır (kısa kollu karakter, deparda salınım)
    for (let i = 0; i < 4; i++) { _m.compose(_t, _q, _one); _m2.multiplyMatrices(rig.root.matrixWorld, _m); let e = 0; if (kL > .01) { _tp.copy(ev.L.p); _tp.z += pd; e = kisa(T, T.el.Left, _tp.applyMatrix4(_m2)); if (e > 0) _t.addScaledVector(_e.applyQuaternion(_qri), -e * kL); } if (kR && (!(e * kL > .0005) || i === 3)) { const f = kisa(T, A, _tp.copy(ev.R.p).applyMatrix4(_m2)); if (f > 0) { _t.addScaledVector(_e.applyQuaternion(_qri), -f * kR); e = Math.max(e, f); } } if (!(e > .0005)) break; } }
  _m.compose(_t, _q, _one); w.matrix.copy(_m); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true); w.visible = !(rig.silahGizli || rig.yok);
  _m2.copy(w.matrixWorld);
  T.bkE = T.bkS === 0 && (T.bkE || T.wR > .002); /* vuruş boyunca kol çözümü yarıda kesilmez: kesilince ön kol tek karede sıçrıyordu */ if (T.wR > .002 || T.bkE) { _m3.multiplyMatrices(_m2, ev.R.m); const sr = rl < 0 && lod < 2 && surguEl(o.S, T.pompaT, _m2, _m3); T.hataR = el(rig, T, 'Right', _m3, ev.R, null, 0, T.wR, mod, lod, nis && rl < 0 && !sr ? 0 : 1); }
  if (elde51 && ali && lod < 2) { // uzun namlu kol aşağıdayken yere değmesin: el yerinde kalır, bilek yalnız gerektiği kadar kalkar
    _m.copy(rig.root.matrixWorld).invert().multiply(A.H.matrixWorld); _m.decompose(_a, _q1, _s); _m.compose(_a, _q1, _one).multiply(ev.R.mi); _b.set(0, SW.kutu[0][1], Math.max(SW.kutu[0][2], SW.kutu[1][2])).applyMatrix4(_m); const l = _b.distanceTo(_a), h = (.10 - _b.y);
    if (h > 0 && l > .2) { const u = Math.asin(clamp((_b.y - _a.y) / l, -1, 1)), g = Math.asin(clamp((.10 - _a.y) / l, -1, 1)) - u; _b.sub(_a).applyQuaternion(_qr); _c.set(-_b.z, 0, _b.x); if (g > 0 && _c.lengthSq() > 1e-6) { dondur(A.H, _c.normalize(), Math.min(g, .5) * S.sh); A.H.updateMatrixWorld(true); } } }
  if (elde51) { _m.copy(rig.root.matrixWorld).invert().multiply(A.H.matrixWorld); _m.decompose(_a, _q1, _s); _m.compose(_a, _q1, _one).multiply(ev.R.mi); w.matrix.copy(_m); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true); _m2.copy(w.matrixWorld); } // geçiş boyunca silah kabzadan ayrılmaz: kol nereye giderse silah da oraya gider
  if (T.wL > .002 && ev.L) { const M = ev.M; let h = ev.L, a = 0; _a.copy(ev.L.p); _q1.copy(ev.L.q); _a.z += pd;
    if (rl >= 0 && M) { a = E.a; _b.copy(M.p); cekme(o, E.d, _c); _b.add(_c); _a.lerp(_b, a); _q1.slerp(M.q, a); }
    else if (S.inc > .004 && M) { a = S.inc; _a.lerp(M.p, a); _q1.slerp(M.q, a); } // incelerken sol el şarjörü kavrar
    _m3.compose(_a, _q1, _one); _m3.premultiply(_m2); if (rl >= .74) kurmaKolu(rig, o.S, Pf, M, rl, _m2, _m3);
    if (rl >= 0 && E.k > 0) { // kemer/şarjör çantası: sol kalça önü
      _m3.decompose(_a, _q1, _s); B.Hips.getWorldPosition(_b); _c.set(.19, .04, .17).applyQuaternion(_q3.setFromAxisAngle(Y, S.y)).applyQuaternion(_qr); _b.add(_c); _q2.setFromEuler(_eu.set(.9, S.y - .5, .2, 'YXZ')).multiply(M ? _q.copy(M.q) : _q.identity()); _q2.premultiply(_qr); _a.lerp(_b, E.k); _q1.slerp(_q2, E.k * .55); _m3.compose(_a, _q1, _one); }
    T.hataL = el(rig, T, 'Left', _m3, h, M, a, T.wL, mod, lod, 0); }
  sarjorParca(rig, T, o, ev, rl, E);
  if (isi === 'Bicak' && KLIPTEN[klip] && lod < 2) T.dt = 9, bicakSavur(rig, T, KLIPTEN[klip], mod, lod); else T.bk = null;
  // bıçak elde, kol aşağıdayken: namlu bacağa girmesin diye kol hafif açılır, bilek dışa döner
  if (isi === 'Bicak' && !KLIPTEN[klip] && lod < 2) { const r = /Idle|Walk/.test(klip) ? 1 : .6; dondur(rig.bones.Right_UpperArm, _bv.set(0, 0, 1).transformDirection(rig.root.matrixWorld), -.17 * r); dondur(rig.bones.Right_Hand, _bv.set(0, 1, 0).transformDirection(rig.root.matrixWorld), -.55 * r); }
  // 5) sağ eldeki eşya (bıçak, bomba) ve parmakları
  for (const k in T.esya) T.esya[k].visible = false;
  if (isi && T.esya[isi]) { T.esya[isi].visible = !rig.esyaGitti && !rig.silahGizli; const e = elVeri(rig.kar, isi, T.esya[isi].userData.tur); S.tel = Math.min(1, S.tel + dt * 9); parmak(T, T.el.Right, e.R, null, 0, S.tel, 0); } else S.tel = 0;
  // 6) sırttaki / kalçadaki diğer silahlar
  let sira = 0; for (const k of T.tasi) { const q = T.sil[k]; if (!q || q.S.tur === 'tabanca') continue; q.yan = sira++; let ust = 0; for (const j of T.tasi) { const z = T.sil[j]; if (j === k) break; if (z && z.S.tur !== 'tabanca' && z.ks > .5) ust = 1; } q.kl = T.ilk || q.kl === undefined ? ust : q.kl + (ust - q.kl) * ease(dt, 8); } // her silahın sırtta kendi yanı var
  for (const k in T.sil) { const q = T.sil[k]; if (q === o) continue; q.w.visible = !(rig.silahGizli || rig.yok); if (q.ks < 1) { w.matrix.decompose(_tg, _qg, _s); gecis(rig, T, q, q.ks, _tg, _qg); q.w.matrix.compose(_tg, _qg, _one); } else { sirtPozu(rig, T, q, _m2); q.w.matrix.copy(_m2); } q.w.matrixWorldNeedsUpdate = true; if (q.w.userData.sar) for (const m of q.w.userData.sar) { m.visible = true; oteles(m, null); } }
  if (sagel && lod < 2 && S.sh > .05) parmak(T, T.el.Right, ev.R, null, 0, S.sh, 0); // silah elden sarkarken parmaklar kabzayı bırakmaz
  if (klip === 'Merdiven_Tirman' && lod < 2) for (const y of ['Right', 'Left']) parmak(T, T.el[y], y === 'Left' && ev.L ? ev.L : ev.R, null, 0, 1, 0); // tırmanırken parmaklar basamağı kavrar
  basSarjor97(rig, T); for (const f of SON) f(rig, T, T.dt < 1 ? T.dt : dt, lod, klip); kol99(rig, T, hamDt, lod, klip); if (T.wR < .01 && T.wL < .01) kolAci(rig); if (rig.al98) for (const f of EN98) f(rig, T, hamDt, lod, klip);
  yazPozu(T); T.ilk = false; }

// bıçak vuruşu: gövde klibin üstüne döner, sağ kol vuruş yolunu izler (bicakvur.js). Oyuncuda ve ağdaki kişilerde aynı: ilerleme klibin zamanından okunur
const _bv = new V3(), _bs = new V3(), _bq = new Q4(), _bm = new M4(), _bn = new M4();
function bicakSavur(rig, T, k, mod, lod) { const a = rig.cur, e = elVeri(rig.kar, 'Bicak', turu(rig)); if (!a || !e) return; const t = clamp(a.time / (a.getClip().duration * .96), 0, 1), R = tppPoz(k, t, T.esya.Bicak?.userData.tur === 'karambit', T.kolB), B = rig.bones, A = T.el.Right; if (R.w < .004) return;
  for (const n of ['Spine', 'Chest', 'UpperChest']) dondur(B[n], Y, R.g / 3 * R.w); if (B.Head) dondur(B.Head, Y, -R.g * .8 * R.w); kokNokta(rig, A.U, _bs); _bq.setFromAxisAngle(Y, T.S.y); _bs.add(_a.copy(R.p).applyQuaternion(_bq)); _bm.compose(_bs, _bq.multiply(R.q), _one).premultiply(rig.root.matrixWorld); el(rig, T, 'Right', _bn.multiplyMatrices(_bm, e.R.m), e.R, null, 0, R.w, mod, lod, 0); }

function govde(rig, T, S, Pf, pt, pitch, lod, prone) { const B = rig.bones, sp = B.Spine, N = B.Neck, H = B.Head, L = T.el.Left.U, R = T.el.Right.U, ly = S.y; const f = _g.set(Math.sin(ly), 0, Math.cos(ly)).applyQuaternion(_qr); f.y = 0; f.normalize();
  // yatarken gövde nişan çizgisine göre hafif çapraz uzanır (sağ omuz geride, bacaklar solda), sürünürken düzelir
  { const h = prone ? (rig.curName === 'Prone_Idle' ? .10 : .04) : 0; S.cap = (S.cap || 0) + (h - (S.cap || 0)) * .12; if (S.cap > .01 && Pf.omuz > .3) dondur(B.Hips, Y, -S.cap); }
  // omuz hattı
  L.getWorldPosition(_a); R.getWorldPosition(_b); _b.sub(_a); _b.y = 0; const om = Pf.omuz ? (Pf.omuz + (Pf.omuz > .3 ? Math.max(0, .53 - T.kolB) * 2.4 : 0)) * (1 - .25 * S.eg) * (1 - .34 * S.pr) * lerp(lerp(.22, .72, S.nis || 0), 1, S.pr) : 0, TK = rig.sl?.tk || 0, sal = TK * (rig.sl?.s || 0) * .16, c = Math.cos(ly - om + sal), s = Math.sin(ly - om + sal); _c.set(-c, 0, s).applyQuaternion(_qr); // sağ omuz geride
  let a = Math.atan2(_c.x, _c.z) - Math.atan2(_b.x, _b.z); a = Math.atan2(Math.sin(a), Math.cos(a)); const don = lerp(ly * (1 - S.pr), a, Math.max(S.st, S.pr)); for (const n of ['Spine', 'Chest', 'UpperChest']) dondur(B[n], Y, don / 3);
  if (S.st > .02) { // öne eğim + nişan yüksekliği
    sp.getWorldPosition(_a); N.getWorldPosition(_b); _b.sub(_a).normalize(); const sv = rig.svK, l = lerp(Pf.one || .1, .40, S.eg) + (sv ? (sv.eg + sv.nefes) * (1 - S.eg) : 0) + TK * .08; _c.copy(Y).multiplyScalar(Math.cos(l)).addScaledVector(f, Math.sin(l)); const g = Math.acos(clamp(_b.dot(_c), -1, 1)); _b.cross(_c); if (_b.lengthSq() > 1e-8) dondur(sp, _b.normalize(), g * .8 * S.st); if (TK > .02) dondur(sp, f, (rig.sl.c || 0) * .055 * TK * S.st);
    if (Math.abs(pt) > .01) { _c.crossVectors(Y, f).normalize(); for (const n of ['Spine', 'Chest', 'UpperChest']) dondur(B[n], _c, -pt * .15 * S.st); } }
  // yatarken göğüs yere iner: omuzlar dirseklerin yere değeceği yüksekliğe gelir
  if (S.pr > .02) { L.getWorldPosition(_a); R.getWorldPosition(_b); _a.add(_b).multiplyScalar(.5); const y0 = rig.root.getWorldPosition(_b).y, fz = _a.y - y0 - (T.K.kol[0] + .075); if (fz > .005) { sp.getWorldPosition(_b); const kl = Math.hypot(_a.x - _b.x, _a.z - _b.z) || .4, an = Math.min(.75, Math.atan2(fz, kl)) * S.pr; _c.crossVectors(Y, f).normalize(); dondur(sp, _c, an * .55); dondur(B.Chest, _c, an * .45); } }
  // baş: nişan yönü; nişandayken dipçiğe yaslanır
  const bk = Math.max(S.st, S.pr * .9); if (bk > .02) { if (S.nis > .02 && Pf.omuz > .3) { _c.crossVectors(Y, f).normalize(); dondur(N, _c, .26 * S.nis); }
    _q2.setFromEuler(_eu.set(-clamp(pitch, -.7, .7) * .85 + .05 * S.nis + (rig.svK ? rig.svK.bas : 0), ly + (rig.svK ? rig.svK.don * (1 - S.nis) : 0), (Pf.omuz > .3 ? -.16 : 0) * S.nis, 'YXZ')).premultiply(_qr).multiply(T.qH); H.parent.getWorldQuaternion(_q3).invert(); H.quaternion.slerp(_q3.multiply(_q2), .88 * bk); H.updateMatrixWorld(true); } }

function sirtPozu(rig, T, o, out) { const B = rig.bones, S = o.S, kat = o.yan || 0;
  if (S.tur === 'tabanca') { // sağ kalçadaki kılıf: namlu aşağı
    const U = B.Right_UpperLeg; fark(U, T.qB, _q3); kokNokta(rig, U, _g); _g.add(_f.copy(T.kalca).add(_e.set(-.018, 0, .01)).applyQuaternion(_q3)); _q1.setFromEuler(_eu.set(Math.PI / 2 - .08, 0, 0, 'YXZ')).premultiply(_q3); _f.set(...S.kabza).applyQuaternion(_q1); out.compose(_g.sub(_f), _q1, _one); return out; }
  const C = B.UpperChest; fark(C, T.qC, _q3); kokNokta(rig, C, _g); const sag = kat % 2 ? 1 : -1, ck = T.sirtEk || 0, x0 = sag < 0 ? -S.kutu[0][0] : S.kutu[1][0]; // namlu aşağı. Çanta varsa her silah çantanın kendi yanında, yoksa sırtta çapraz; şarjör dışa bakar
  const SL = rig.sl, sw = SL ? Math.max(SL.w, SL.sw || 0) : 0; _f.set(sag * (ck ? .10 : -.42) + (SL ? SL.s * .075 * sw : 0), -.95, SL ? Math.abs(SL.c) * .05 * sw : 0).normalize(); /* koşarken silah askıda sallanır */ _e.set(0, 0, sag); _d.crossVectors(_f, _e).normalize(); _m3.makeBasis(_e, _d, _f); _q1.setFromRotationMatrix(_m3).premultiply(_q3); // X: arkaya, Z: namlu yukarı
  const mid = (S.kutu[0][2] + S.kutu[1][2]) / 2, L = S.kutu[1][2] - S.kutu[0][2]; _f.set(ck ? sag * (ck + .068) : 0, -.13 - (L > 1 ? .04 : 0), T.sirtZ - (ck ? .055 : 0) - x0 - .012 - (ck ? 0 : (o.kl || 0) * .055)).applyQuaternion(_q3).add(_g); _d.set(0, (S.dip?.[1] ?? S.kabza[1]) + .02, mid).applyQuaternion(_q1); out.compose(_f.sub(_d), _q1, _one); return out; }

function cekme(o, d, out) { // şarjörün çıkma yönü (silah uzayı)
  const S = o.S, t = S.tur; if (t === 'tabanca') return out.set(0, -.115 * d, -.041 * d); if (S.ust) return out.set(.012 * d, .055 * d, -.01 * d); if (t === 'pompali') return out.set(0, -.05 * d, .0); if (t === 'agir') return out.set(.05 * d, -.12 * d, 0); return out.set(0, -.15 * d, (S.sarP ? .035 : .0) * d); }
// sürgülü tüfek: atıştan sonra sağ el kabzadan sürgü topuzuna uzanır, kaldırıp geri çeker, iter ve kabzaya döner (silah uzayında öteleme)
function surgu(S, t, out) { if (!S.surgu || !(t < .98)) return null; const a = ss(.10, .30, t) * (1 - ss(.74, .96, t)), k = ss(.30, .37, t) * (1 - ss(.66, .73, t)), c = ss(.37, .50, t) * (1 - ss(.52, .65, t)); if (a < .002) return null;
  return out.set((S.surgu[0] - .028 - S.kabza[0]) * a, (S.surgu[1] - .012 - S.kabza[1]) * a + .028 * k, (S.surgu[2] - .012 - S.kabza[2]) * a - .075 * c); }
const _sr = new V3(), _mS = new M4();
function surguEl(S, t, wM, M) { const sr = surgu(S, t, _sr); if (sr) M.premultiply(_mS.makeTranslation(_a.copy(sr).transformDirection(wM).multiplyScalar(sr.length()))); return !!sr; } // el hedefini (dünya) sürgü yolunda kaydırır
function pompa(o, t) { const U = o.w.userData, a = t < .16 ? 0 : t < .30 ? ss(.16, .30, t) : 1 - ss(.32, .46, t), z = -.075 * a; if (U.pd !== z) { U.pd = z; oteles(U.pompa, z ? _m3.makeTranslation(0, 0, z) : null); } return z; }
function sarjorParca(rig, T, o, ev, rl, E) { const U = o.w.userData; if (!U.sar) return; if (U.fisek) { const g = rl >= 0 && E.fis; U.fisek.visible = g; if (g) { elUzayi(T, o, ev, _m3); U.fisek.matrix.copy(_m3).multiply(U.fisek0); U.fisek.matrixWorldNeedsUpdate = true; } return; }
  if (rl < 0) { if (U.ayr) { U.ayr = false; for (const m of U.sar) { m.visible = true; oteles(m, null); } } return; } U.ayr = true; let H = null; if (!E.tak) H = elUzayi(T, o, ev, _m3); for (const m of U.sar) { m.visible = E.gor; oteles(m, H); } }
function elUzayi(T, o, ev, out) { // sol elin şu anki yerine göre şarjörün silah uzayındaki hareketi: şarjör ele yapışık gider
  T.el.Left.H.updateMatrixWorld(true); _m.copy(o.w.matrixWorld).invert().multiply(T.el.Left.H.matrixWorld); _m.decompose(_a, _q1, _s); return out.compose(_a, _q1, _one).multiply(ev.M.mi); }

// bir eli dünya matrisi hedefine oturt; w: IK ağırlığı (0 animasyon – 1 bağlantı noktası)
const _tp = new V3(), _tq = new Q4(), _k = [new Q4(), new Q4(), new Q4(), new Q4()], _yon = new V3();
// iki poz arası geçiş: pozlar birbirine zıtken kısa yol kareden kareye yön değiştirir (kol tek karede 170° döner); önceki kareye yakın olan yol sürdürülür
const _k1 = new Q4(), _k2 = new Q4(); function yolda(a, b, w, s, o) { const c = clamp(a.dot(b) * s, -1, 1), t = Math.acos(c), n = Math.sin(t); if (n < 1e-3) return o.copy(w < .5 ? a : b); const x = Math.sin((1 - w) * t) / n, y = Math.sin(w * t) / n * s; return o.set(a.x * x + b.x * y, a.y * x + b.y * y, a.z * x + b.z * y, a.w * x + b.w * y).normalize(); }
function karis(a, b, w, onceki) { const d = a.dot(b); if (!onceki || Math.abs(d) > .35) return _k1.copy(a).slerp(b, w); const s = d < 0 ? -1 : 1; yolda(a, b, w, s, _k1); yolda(a, b, w, -s, _k2); return Math.abs(_k2.dot(onceki)) > Math.abs(_k1.dot(onceki)) + .02 ? _k2 : _k1; }
// el() ile aynı köprücük dönüşünden sonra kolun hedefe yetişmeyen kısmı (m); _e: omuzdan hedefe yön
function kisa(T, e, h) { e.U.getWorldPosition(_a); if (!e.uz) { e.F.getWorldPosition(_b); e.H.getWorldPosition(_c); e.uz = (_a.distanceTo(_b) + _b.distanceTo(_c)) * .9985; } const uz = _a.distanceTo(h) - T.kolB * .90; if (uz <= 0) return 0;
  if (e.S) { e.S.getWorldPosition(_b); _c.subVectors(_a, _b); const cl = _c.length(); _d.subVectors(h, _b); _e.crossVectors(_c, _d); if (cl > .02 && _e.lengthSq() > 1e-8) { const an = clamp(uz * 1.3 / cl, 0, .62); _a.copy(_c.applyAxisAngle(_e.normalize(), an)).add(_b); } } _e.subVectors(h, _a); const d = _e.length(); _e.divideScalar(d || 1); return d - e.uz; }
export function el(rig, T, yan, hedefM, poz, poz2, k2, w, mod, lod, duz) { const e = T.el[yan]; hedefM.decompose(_tp, _tq, _s); const sag = yan === 'Right';
  _k[0].copy(e.S.quaternion); _k[1].copy(e.U.quaternion); _k[2].copy(e.F.quaternion); _k[3].copy(e.H.quaternion);
  // köprücük: uzak hedefte omuz öne gelir
  e.U.getWorldPosition(_a); const uz = _a.distanceTo(_tp) - T.kolB * .90; if (uz > 0 && e.S) { e.S.getWorldPosition(_b); _c.subVectors(_a, _b); const cl = _c.length(); _d.subVectors(_tp, _b); _e.crossVectors(_c, _d); if (cl > .02 && _e.lengthSq() > 1e-8) dondur(e.S, _e.normalize(), clamp(uz * 1.3 / cl, 0, .62)); }
  kolIK(e.U, e.F, e.H, _tp); const S = T.S; // dirsek yönü: ayakta aşağı-dışa, yatarken yana
  _yon.set((sag ? -1 : 1) * lerp(sag ? .62 : .30, sag ? .75 : .45, S.pr), -1, lerp(-.18, 0, S.pr)).applyQuaternion(_q3.setFromAxisAngle(Y, S.y)).applyQuaternion(_qr); dirsek(e.U, e.F, e.H, _yon); kolIK(e.U, e.F, e.H, _tp);
  e.F.getWorldQuaternion(_q3).invert(); e.H.quaternion.copy(_q3.multiply(_tq)); if (!lod) bukum(e.F, e.H, e); e.H.updateMatrixWorld(true);
  if (w < .999) { for (const [b, i] of [[e.S, 0], [e.U, 1], [e.F, 2], [e.H, 3]]) if (b) b.quaternion.copy(karis(_k[i], b.quaternion, w, e.bl ? e.pr[i] : null)); (e.S || e.U).updateMatrixWorld(true); e.bl = w > .002; } else e.bl = false; { const r = e.pr ||= [0, 1, 2, 3].map(() => new Q4()); if (T.dt < 1) { const sr = e.no >= T.no - 1, en = T.dt * (T.brk ? 11 : sag && T.bkS > 0 && T.bkS < .17 ? 5 + 100 * T.bkS : 22); /* el silahı bırakırken kol yarı hızda döner; bıçaktan silaha dönerken yavaş başlar, hızlanır */ [e.S, e.U, e.F, e.H].forEach((b, i) => { if (b) b.quaternion.copy(_k1.copy(sr ? r[i] : _k[i]).rotateTowards(b.quaternion, en)); }); (e.S || e.U).updateMatrixWorld(true); } e.no = T.no; /* geçişte kol tek karede yer değiştirmez: önceki pozdan hedefe en çok 1260°/sn döner; duran tutuşta fark sıfırdır */ r[0].copy((e.S || e.U).quaternion); r[1].copy(e.U.quaternion); r[2].copy(e.F.quaternion); r[3].copy(e.H.quaternion); }
  // Hızlı geçişte açı sınırı dirseği yumuşatırken eli kabzadan ayırabilir.
  // Yalnız iki elle sabit tutuşta ve sapma varsa bileği hedefe geri getir.
  if (T.ciftTutus && w >= .999 && lod === 0 && !k2 && T.pompaT > .65 &&
      e.H.getWorldPosition(_a).distanceToSquared(_tp) > .000009) {
    kolIK(e.U, e.F, e.H, _tp);
    e.F.getWorldQuaternion(_q3).invert();
    e.H.quaternion.copy(_q3.multiply(_tq));
    e.pr[1].copy(e.U.quaternion);
    e.pr[2].copy(e.F.quaternion);
    e.pr[3].copy(e.H.quaternion);
  }
  if (lod < 2) parmak(T, e, poz, poz2, k2, w, duz);
  e.H.getWorldPosition(_a); return _a.distanceTo(_tp); }
function parmak(T, e, poz, poz2, k2, w, duz) { for (let i = 0; i < 15; i++) { const b = e.g[i]; if (!b) continue; let q = poz.f[i]; if (duz && poz.d && i > 2 && i < 6) q = poz.d[i - 3]; _q2.copy(q); if (poz2 && k2 > 0) _q2.slerp(poz2.f[i], k2); if (w < .999) b.quaternion.slerp(_q2, w); else b.quaternion.copy(_q2); } e.H.updateMatrixWorld(true); }

// boş şarjörde yenisi takılınca kurma kolu (tabancada sürgü) sol elle çekilip bırakılır; 1. ve 3. şahısta, rakipte ve takım arkadaşında aynı. h: sol elin dünya hedefi
const _kk = new V3(); function kurmaKolu(rig, S, Pf, M, rl, wM, h) { if (!rig.bosS || !M || S.kovan || Pf.sarjor === 'fisek') return; const tab = S.tur === 'tabanca', kw = ss(.76, .84, rl) * (1 - ss(.93, .995, rl)); if (!(kw > 0)) return; const ck = ss(.84, .885, rl) * (1 - ss(.895, .925, rl)); h.decompose(_a, _q1, _s); const T = rig.T, e = T?.el.Left, kz = S.kabza?.[2] ?? -.14; if (tab) _kk.set(.095, (S.kabza?.[1] ?? .06) + .095, kz + .015 - ck * .05); else _kk.set(.105, (S.kabza?.[1] ?? 0) + .085, kz + .075 - ck * .07); _a.lerp(_kk.applyMatrix4(wM), kw); // avuç aşağı, parmaklar sürgünün/kurma kolunun üstünden sağa uzanır
  if (e?.g[6] && e.g[3] && e.g[12]) { const Q = T.qKur ||= {}, a = tab ? 't' : 'u'; Q[a] ||= yonQ(tab ? [-.93, -.32, .18] : [-.93, -.12, .30], e.g[6].position.clone(), e.g[3].position.clone().sub(e.g[12].position)); wM.decompose(_kk, _q2, _s); _q1.slerp(_q2.multiply(Q[a]), kw); } h.compose(_a, _q1, _one); }
// eldeki (parmak yönü, serçeden işarete) çiftini silah uzayında istenen yöne götüren dönüş
const yonQ = (F, f, y) => { const taban = (f, y) => { f.normalize(); y.addScaledVector(f, -y.dot(f)).normalize(); return new Q4().setFromRotationMatrix(new M4().makeBasis(f, y, new V3().crossVectors(f, y))); }; return taban(new V3(...F), new V3(-.15, .05, -1)).multiply(taban(f, y).invert()); };

// silah inceleme: kayıttaki el hareketi yüzün hemen önündedir; silah yüze girmesin diye bilek öne-aşağı alınır, namlu öne ve sola yatırılır (kayıttaki dönüş aynen sürer)
const _iq = new Q4(), _ih = new Q4(), _ie = new THREE.Euler(); function inceEl(rig, T, w) { const e = T.el.Right; e.H.getWorldPosition(_a); e.H.getWorldQuaternion(_ih); _a.add(_b.set(-.01, -.17, .15).multiplyScalar(w * T.kolB / .54).applyQuaternion(_qr)); const h = _a.clone(); kolIK(e.U, e.F, e.H, h); _iq.setFromEuler(_ie.set(.62 * w, 0, -.38 * w, 'ZXY')); _iq.premultiply(_qr).multiply(_qri).multiply(_ih); e.F.getWorldQuaternion(_ih).invert(); e.H.quaternion.copy(_ih.multiply(_iq)); e.H.updateMatrixWorld(true); }

// ---- birinci şahıs: yalnız kol modeli. wM: silahın dünya matrisi
export function fppEller(rig, ad, wM, rl, dt, ops = {}) { const T = rig.T, ev = elVeri(rig.kar, ad), S = SILAH[ad], Pf = PROFIL[S.tur], o = ops.o; if (!T || !ev) return; rig.root.getWorldQuaternion(_qr); _qri.copy(_qr).invert(); T.S.y = 0; T.S.pr = 0; T.dt = 9; const E = T.E ||= {};
  const ozel = ops.sag; // sağ el başka işte (bıçak/bomba): hedef matrisi
  if (ozel) { const e = elVeri(rig.kar, ops.sagAd, ops.sagTur); T.hataR = el(rig, T, 'Right', _m3.multiplyMatrices(ozel, e.R.m), e.R, null, 0, 1, 'nisan', 0, 0); if (ops.ac > .01) { const A = T.el.Right; for (let i = 0; i < 15; i++) if (A.g[i] && A.g0[i] && !(i > 2 && i < 6)) A.g[i].quaternion.slerp(A.g0[i], ops.ac * .8); A.H.updateMatrixWorld(true); } } else { _m3.multiplyMatrices(wM, ev.R.m); const sr = rl < 0 && surguEl(S, ops.pompaT ?? 9, wM, _m3); T.hataR = el(rig, T, 'Right', _m3, ev.R, null, 0, 1, 'nisan', 0, ops.tetik && !sr ? 0 : 1); }
  if (!ev.L) return; const pd = o?.w.userData.pompa ? pompa(o, ops.pompaT ?? 9) : 0; _a.copy(ev.L.p); _a.z += pd; _q1.copy(ev.L.q); let a = 0; const M = ev.M; if (rl >= 0 && M) { sarjorEgri(dolum(S, Pf), rl, E); a = E.a; _b.copy(M.p).add(cekme(o, E.d, _c)); _a.lerp(_b, a); _q1.slerp(M.q, a); }
  _m3.compose(_a, _q1, _one).premultiply(wM); if (rl >= 0 && E.k > 0) { _m3.decompose(_a, _q1, _s); _a.lerp(_b.set(-.16, -.52, -.22), E.k); _m3.compose(_a, _q1, _one); }
  if (ops.solIn > .01) { _m3.decompose(_a, _q1, _s); _a.lerp(_b.set(-.20, -.62, -.16), ss(0, 1, ops.solIn)); _m3.compose(_a, _q1, _one); }
  if (rl >= .74) kurmaKolu(rig, S, Pf, M, rl, wM, _m3);
  T.hataL = el(rig, T, 'Left', _m3, ev.L, M, a, 1, 'nisan', 0, 0); if (o) sarjorParca(rig, T, o, ev, rl, E); }

// ---- ölünce silah elden düşer: sağ eldeki yerinden zemine iner
export function birak(rig, sahne, zemin) { const T = rig.T, o = T?.sil[T.ad]; if (!o || o.ks > .5) return null; const w = o.w; w.updateMatrixWorld(true); w.matrixWorld.decompose(_a, _q, _s); rig.root.remove(w); delete T.sil[T.ad]; T.ad = null; w.matrixAutoUpdate = true; w.position.copy(_a); w.quaternion.copy(_q); w.scale.set(1, 1, 1); sahne.add(w); _eu.setFromQuaternion(_q, 'YXZ');
  return { w, v: new V3(0, .6, 0), q1: new Q4().setFromEuler(new THREE.Euler(0, _eu.y, Math.PI / 2 * .97, 'YXZ')), y: zemin + .03 - o.S.kutu[0][0], t: 0, S: o.S }; }
// ölen kişinin sırtındaki ve kalçasındaki silahlar yatan gövdeyle birlikte gider (eldeki yere düşer: birak)
export function yatanSilah(rig) { const T = rig.T; if (!T) return; let v = false; for (const k in T.sil) { v = true; break; } if (!v) return; rig.root.updateMatrixWorld(true); rig.root.getWorldQuaternion(_qr); _qri.copy(_qr).invert(); rig.sl = null;
  for (const k in T.sil) { const q = T.sil[k]; q.ks = 1; q.w.visible = !(rig.silahGizli || rig.yok); sirtPozu(rig, T, q, _m2); q.w.matrix.copy(_m2); q.w.matrixWorldNeedsUpdate = true; } }
export function dusenGuncelle(d, dt) { d.t += dt; if (d.w.position.y > d.y) { d.v.y -= 9.8 * dt; d.w.position.y = Math.max(d.y, d.w.position.y + d.v.y * dt); d.w.quaternion.slerp(d.q1, ease(dt, 7)); } else d.w.quaternion.slerp(d.q1, ease(dt, 20)); }
// test: elin silaha göre hedeflenen yerden sapması (mm, derece)
export function olc(rig) { const T = rig.T, o = T?.sil[T.ad]; if (!o) return null; rig.root.updateMatrixWorld(true); const ev = elVeri(rig.kar, o.ad), r = { ks: o.ks, wR: T.wR, wL: T.wL }; for (const [y, k] of [['Right', 'R'], ['Left', 'L']]) { if (!ev[k]) continue; _m.copy(o.w.matrixWorld).invert().multiply(T.el[y].H.matrixWorld); _m.decompose(_a, _q, _s); r[k] = [_a.distanceTo(ev[k].p) * 1000, 2 * Math.acos(Math.min(1, Math.abs(_q.dot(ev[k].q)))) * 57.3]; } return r; }
