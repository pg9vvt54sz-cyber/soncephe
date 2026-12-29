// SON CEPHE – (103, 106) Ali'nin gövdesi: model, iskelet, yüz ve kıyafet olduğu gibi çizilir. Eski klip, geçiş ve silah duruşu kodu çalışmaz; iskeleti yalnız aliAnim.js (normal
// hareketler) oynatır. Silahlı duruş (112) aliSilah.js'tedir: bu iskeletin üstüne üst gövde katmanı olarak eklenir. Oyun durumunun adı (curName) ağ ve isabet bilgisi için tutulur.
import * as THREE from './lib/three.module.js';
import { katman } from './aliKatman.js'; // (113) alt ve üst gövde katmanlarının önceliği, el ve ayak IK ağırlığı
import { yatanSilah } from './kavrama.js';
import { animKur, animKare } from './aliAnim.js';
import { yatKare, yatBirak } from './aliYat.js'; // (109) yere yatma ve sürünme
import { zipKare, zipBirak } from './aliZip.js'; // (110) zıplama, düşme, iniş
import { tirKare, tirBirak, tirMi } from './aliTir.js'; // (111) engelden geçme ve tırmanma
import { silKare, silahYeri, silAktif, silBirak, kalcaEg } from './aliSilah.js'; // (112) silahlı üst gövde: tutuş, eller
import { ustDurum, ustKur, ustSifirla } from './aliUst.js'; // (115) nişan eğimi, eğilme, geri tepme, vurulma, şarjör
import { alYuz } from './aliYuz.js'; import { alHava } from './aliHava.js'; // (130) serbest düşüş ve paraşüt
import { alDans, dansta } from './aliDans.js'; // RP60 Kelebek Dansı
import { alGovde, alEl } from './aliAl.js'; // (129) yerden alma
import { bosKare } from './aliEl.js'; // (115) silahsız üst gövde: bomba, kaldırma
import { olumKare, olumSil } from './aliOlum.js'; // (115) düşme
import { iskSec, iskYaz, iskOku } from './aliIsk.js'; // (132) her karakterin kendi ölçüsü
const KLIPSIZ = Object.freeze({}), _m = new THREE.Matrix4(), _o = { yerde: true, hedef: undefined, sabit: false, el: false, comel: false, zemin: null, ince: true, yatik: false, bas: 0, vy: undefined, hazir: 0, tir: null };
const YAT = new THREE.Quaternion().setFromAxisAngle(new THREE.Vector3(1, 0, 0), -Math.PI / 2), _q = new THREE.Quaternion();

export function sadeKur(rig) { rig.sade = true; rig.clips = KLIPSIZ; rig.cur = null; rig.sadeM = { y: rig.model.position.y, z: rig.model.position.z, q: rig.model.quaternion.clone(), iz: '', gor: 0, nm: 0 }; animKur(rig);
  // lobi, vitrin ve sahneler: oyun karesi sürmüyorsa bekleme hareketi oynar
  rig.mixer = Object.freeze({ update(dt) { if (performance.now() - (rig.anim.kare || -1e9) > 400) { iskSec(rig); _o.yerde = true; _o.hedef = 0; _o.sabit = true; _o.comel = false; _o.zemin = null; _o.ince = false; _o.det = 0; _o.el = false; _o.yatik = false; katman(rig, dt, _o, null); yatBirak(rig); zipBirak(rig); tirBirak(rig); animKare(rig, dt, _o); silahli(rig, dt, true); alDans(rig, dt, true, null); iskYaz(rig); sadeSilah(rig); } }, stopAllAction() {} }); rig.mixer.update(.02); }
const BOS = Object.freeze({ kapali: true }), _so = { el: false, sabit: false, tirman: false, sirt: null, g: BOS }, _sb = { sabit: false, kapali: false, kurtar: false }, _sm = new THREE.Matrix4();
function silahli(rig, dt, sabit, g = BOS) { const T = rig.T, B = rig.anim.silB, s = T?.sil[silAktif(rig, sabit)]; _so.g = g; _so.el = elde(rig) && !rig.sadeYat; _so.sabit = sabit; _so.tirman = tirMi(rig); _so.sirt = null; if (s && (!s.bag || s.baga === undefined)) sirtaTak(rig, B); if (s?.bag) _so.sirt = _sm.multiplyMatrices(s.baga, s.bag); const v = silKare(rig, dt, _so); if (!v) { if (sabit) { if (rig.anim.X?.on) ustSifirla(rig); } else ustDurum(rig, dt, g, BOSEL); }
  if (!v || rig.anim.E?.w > 0) { _sb.sabit = sabit; _sb.kapali = !!g.kapali || tirMi(rig) || v; _sb.kurtar = !!g.kurtar; bosKare(rig, dt, _sb); } }
const BOSEL = Object.freeze({ nis: 0, el: 0, atis: false });
const elde = rig => !dansta(rig) && !(rig.hv && !rig.hv.bit) && !(rig.yz && !rig.yz.bit) && !tirMi(rig) && !rig.aracta && !!(rig.T?.sil[rig.T.ad] && !rig.holstered && !rig.yok && !rig.silahGizli && !rig.yaraliA);

// yat: yaralı ya da ölü gövde yere uzanır (yalnız modelin kökü çevrilir) · arac: { otur(rig), eller(u, dt, ayrinti), moto } araç koltuğu (arac.js › A.sadeOtur, A.eller) · gor: basamakta görüntünün yumuşaması (m)
// dt, yerde, hedef, sabit, comel, zemin, ince: aliAnim.js · yatik, bas: aliYat.js · vy, hazir: aliZip.js · tir: aliTir.js (tırmanırken silah sırta gider, bitince ele döner)
// olu: düşer ve yerde kalır (aliOlum.js) · yarali: sırtında silahla yerde sürünür · g: üst gövde girdileri (aliUst.js ustDurum) · duvar: ölü gövdeyi duvardan iten çarpışma
export function sadePoz(rig, { olu = false, yarali = false, g, duvar = null, yat = false, arac = false, gor = 0, dt = 0, yerde = true, hedef, sabit = false, comel = false, zemin = null, ince = true, det, yatik = false, bas = 0, vy, hazir = 0, tir = null } = {}) { const M = rig.sadeM, m = rig.model; const sark = arac && rig.otur?.sk > .35; m.visible = true; rig.aracta = !!arac && !sark; rig.sadeYat = yat || olu || rig.aracta && !arac.moto; /* kapalı araçta silahlar çizilmez, motosiklette sırtta durur, dışarı sarkan yolcunun elindedir */ rig.yaraliA = yarali; M.gor = gor; if (dt > 0) iskSec(rig);
  if (olu) { if (dt > 0) { rig.anim.kare = performance.now(); olumKare(rig, dt, { zemin, duvar, ani: rig.olAni }); iskYaz(rig); } m.quaternion.copy(M.q); m.position.y = M.y; m.position.z = M.z; rig.bmb = null; sadeSilah(rig); return; }
  if (rig.anim.O) { olumSil(rig); yatBirak(rig); zipBirak(rig); tirBirak(rig); silBirak(rig); ustSifirla(rig); const A = rig.anim; A.x = NaN; A.com = A.comH = 0; A.comG = null; } // yeniden doğdu: bütün hareketler baştan
  if (dt > 0) { rig.anim.kare = performance.now(); _o.yerde = yerde; _o.hedef = hedef; _o.sabit = sabit || yat || arac; _o.comel = comel; _o.zemin = yat ? null : zemin; _o.ince = ince; _o.el = false; _o.yatik = yatik; _o.bas = bas; _o.vy = vy; _o.hazir = hazir; _o.tir = tir; _o.det = det; _o.gorY = gor * rig.root.scale.y; katman(rig, dt, _o, tir || tirMi(rig)); if (_o.sabit) { yatBirak(rig); zipBirak(rig); tirBirak(rig); } if (!_o.sabit && yatKare(rig, dt, _o)) zipBirak(rig); else { animKare(rig, dt, _o); if (!_o.sabit) { zipKare(rig, dt, _o); tirKare(rig, dt, tir); } } if (arac) { rig.anim.el = -1; /* parmaklar her karede baştan */ iskYaz(rig); arac.otur(rig); iskOku(rig); if (sark) { g.kapali = false; g.pitch = rig.otur.ap; g.egil = 0; } } if (g && !_o.sabit && !_o.tir && !tirMi(rig) && rig.anim.X?.kalca) kalcaEg(rig.anim, rig.anim.X.kalca); if (rig.al98 || rig.anim.al?.w) alGovde(rig, dt, !!(_o.sabit || _o.tir || tirMi(rig) || yarali), yerde); silahli(rig, dt, _o.sabit && !sark, g); if (rig.anim.al?.w) alEl(rig, elde(rig)); if (rig.hv && !arac) alHava(rig, dt); if (rig.yz && !arac) alYuz(rig, dt); alDans(rig, dt, yerde && !_o.sabit && !_o.tir && !tirMi(rig) && !comel && !yatik && !yarali && !rig.hv && !rig.yz, zemin); iskYaz(rig); if (arac) arac.eller(rig.otur.u, dt, det !== 0); }
  if (yat) { m.quaternion.copy(YAT).multiply(M.q); m.position.y = .16; m.position.z = M.z + .9; } else { m.quaternion.copy(M.q); m.position.y = M.y + gor; m.position.z = M.z; } sadeSilah(rig, dt); }

// sırttaki ve kılıftaki yerler bir kez ölçülür (düz duran gövdede), sonra göğsü ve kalçayı izler
function sirtaTak(rig, B) { const T = rig.T, M = rig.sadeM, q = rig.model.quaternion, y = rig.model.position.y, z = rig.model.position.z; _q.copy(q); q.copy(M.q); rig.model.position.y = M.y; rig.model.position.z = M.z; iskYaz(rig); yatanSilah(rig); q.copy(_q); rig.model.position.y = y; rig.model.position.z = z;
  for (const k in T.sil) { const s = T.sil[k]; s.baga = s.S.tur === 'tabanca' ? B.but : B.gog; (s.bag ||= new THREE.Matrix4()).copy(s.baga).invert().multiply(s.w.matrix); if (rig.sadeYat) s.w.visible = false; } }
// eldeki silahın yerini aliSilah.js verir; ötekiler sırtta ve kılıftadır
export function sadeSilah(rig) { const T = rig.T, M = rig.sadeM, B = rig.anim?.silB; if (!T || !B) return; const bm = rig.bmb && !rig.esyaGitti && !rig.sadeYat; for (const k in T.esya) T.esya[k].visible = k === 'ElBombasi' && !!bm; const aS = rig.anim.S, eskiAd = aS?.v && aS.ad !== T.ad ? aS.ad : null, o = T.sil[eskiAd || T.ad], el = elde(rig) && !rig.sadeYat;
  let iz = `${T.ad}|${el ? 1 : 0}|${rig.yok || rig.silahGizli ? 1 : 0}|${rig.sadeYat ? 1 : 0}|${T.tasi}`; for (const k in T.sil) iz += '|' + k + (T.sil[k].w.id);
  if (iz !== M.iz) { M.iz = iz; sirtaTak(rig, B); if (el && T.sil[T.ad]) T.sil[T.ad].ks = 0; }
  if (rig.sadeYat) return; const Y = silahYeri(rig); for (const k in T.sil) { const s = T.sil[k]; if (!s.w.visible) continue;
    if (s === o && Y) s.w.matrix.copy(Y); else s.w.matrix.multiplyMatrices(s.baga, s.bag);
    s.w.matrix.elements[13] += M.gor; s.w.matrixWorldNeedsUpdate = true; } }
