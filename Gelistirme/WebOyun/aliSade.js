// SON CEPHE – (103, 106) Ali'nin gövdesi: model, iskelet, yüz ve kıyafet olduğu gibi çizilir. Eski klip, geçiş ve silah duruşu kodu çalışmaz; iskeleti yalnız aliAnim.js (normal
// hareketler) oynatır. Silahlı duruş bu aşamada yoktur: eldeki silah sağ eli izler, namlu gövdenin önüne bakar. Oyun durumunun adı (curName) ağ ve isabet bilgisi için tutulur.
import * as THREE from './lib/three.module.js';
import { yatanSilah } from './kavrama.js';
import { animKur, animKare } from './aliAnim.js';
import { yatKare, yatBirak, yatMi } from './aliYat.js'; // (109) yere yatma ve sürünme
import { zipKare, zipBirak } from './aliZip.js'; // (110) zıplama, düşme, iniş
import { tirKare, tirBirak, tirMi } from './aliTir.js'; // (111) engelden geçme ve tırmanma
const KLIPSIZ = Object.freeze({}), _m = new THREE.Matrix4(), _o = { yerde: true, hedef: undefined, sabit: false, el: false, comel: false, zemin: null, ince: true, yatik: false, bas: 0, vy: undefined, hazir: 0, tir: null };
const YAT = new THREE.Quaternion().setFromAxisAngle(new THREE.Vector3(1, 0, 0), -Math.PI / 2), _q = new THREE.Quaternion(), _e = new THREE.Euler();

export function sadeKur(rig) { rig.sade = true; rig.clips = KLIPSIZ; rig.sadeM = { y: rig.model.position.y, z: rig.model.position.z, q: rig.model.quaternion.clone(), iz: '', gor: 0, nm: 0 }; animKur(rig);
  // lobi, vitrin ve sahneler: oyun karesi sürmüyorsa bekleme hareketi oynar
  rig.mixer = Object.freeze({ update(dt) { if (performance.now() - (rig.anim.kare || -1e9) > 400) { _o.yerde = true; _o.hedef = 0; _o.sabit = true; _o.comel = false; _o.zemin = null; _o.ince = false; _o.el = elde(rig); _o.yatik = false; yatBirak(rig); zipBirak(rig); tirBirak(rig); animKare(rig, dt, _o); sadeSilah(rig); } }, stopAllAction() {} }); rig.mixer.update(.02); }
const elde = rig => !tirMi(rig) && !!(rig.T?.sil[rig.T.ad] && !rig.holstered && !rig.yok && !rig.silahGizli);

// yat: yaralı ya da ölü gövde yere uzanır (yalnız modelin kökü çevrilir) · arac: araçta oturuş hareketi olmadığı için gövde çizilmez · gor: basamakta görüntünün yumuşaması (m)
// dt, yerde, hedef, sabit, comel, zemin, ince: aliAnim.js · yatik, bas: aliYat.js · vy, hazir: aliZip.js · tir: aliTir.js (tırmanırken silah sırta gider, bitince ele döner)
export function sadePoz(rig, { yat = false, arac = false, gor = 0, dt = 0, yerde = true, hedef, sabit = false, comel = false, zemin = null, ince = true, yatik = false, bas = 0, vy, hazir = 0, tir = null } = {}) { const M = rig.sadeM, m = rig.model; m.visible = !arac; rig.sadeYat = yat || arac; M.gor = gor;
  if (dt > 0) { rig.anim.kare = performance.now(); _o.yerde = yerde; _o.hedef = hedef; _o.sabit = sabit || yat || arac; _o.comel = comel; _o.zemin = yat ? null : zemin; _o.ince = ince; _o.el = elde(rig) && !rig.sadeYat; _o.yatik = yatik; _o.bas = bas; _o.vy = vy; _o.hazir = hazir; _o.tir = tir; if (_o.sabit) { yatBirak(rig); zipBirak(rig); tirBirak(rig); } if (!_o.sabit && yatKare(rig, dt, _o)) zipBirak(rig); else { animKare(rig, dt, _o); if (!_o.sabit) { zipKare(rig, dt, _o); tirKare(rig, dt, tir); } } }
  if (yat) { m.quaternion.copy(YAT).multiply(M.q); m.position.y = .16; m.position.z = M.z + .9; } else { m.quaternion.copy(M.q); m.position.y = M.y + gor; m.position.z = M.z; } sadeSilah(rig, dt); }

// eldeki silah her karede sağ elde · sırttaki ve kılıftaki silah bir kez yerine takılır, sonra göğsü ve kalçayı izler
export function sadeSilah(rig, dt = 0) { const T = rig.T, M = rig.sadeM, B = rig.anim?.silB; if (!T || !B) return; for (const k in T.esya) T.esya[k].visible = false; const o = T.sil[T.ad], el = elde(rig) && !rig.sadeYat;
  let iz = `${T.ad}|${el ? 1 : 0}|${rig.yok || rig.silahGizli ? 1 : 0}|${rig.sadeYat ? 1 : 0}`; for (const k in T.sil) iz += '|' + k + (T.sil[k].w.id);
  if (iz !== M.iz) { M.iz = iz; const q = rig.model.quaternion, y = rig.model.position.y, z = rig.model.position.z; _q.copy(q); q.copy(M.q); rig.model.position.y = M.y; rig.model.position.z = M.z; yatanSilah(rig); q.copy(_q); rig.model.position.y = y; rig.model.position.z = z;
    for (const k in T.sil) { const s = T.sil[k]; s.baga = s.S.tur === 'tabanca' ? B.but : B.gog; (s.bag ||= new THREE.Matrix4()).copy(s.baga).invert().multiply(s.w.matrix); if (rig.sadeYat) s.w.visible = false; } if (el) o.ks = 0; }
  if (rig.sadeYat) return; for (const k in T.sil) { const s = T.sil[k]; if (!s.w.visible) continue;
    if (el && s === o) { const g = o.S.kabza; const yt = yatMi(rig) ? rig.anim.Y : null; s.w.matrix.makeRotationFromEuler(_e.set(-.06 - (yt ? yt.egim : 0), 0, 0)); _m.makeTranslation(-g[0], -g[1], -g[2]); s.w.matrix.multiply(_m); const e = s.w.matrix.elements; e[12] += B.el.x; e[13] += B.el.y - .06; e[14] += B.el.z + .03; if (yt && yt.m > .5) e[13] = Math.max(e[13], .11 + yt.hF + yt.h0); /* sürünürken silah yere değmez */ } else s.w.matrix.multiplyMatrices(s.baga, s.bag);
    s.w.matrix.elements[13] += M.gor; s.w.matrixWorldNeedsUpdate = true; } }
