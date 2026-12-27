// SON CEPHE – (103) Ali'nin sade gövdesi. Model, iskelet, yüz ve kıyafet olduğu gibi çizilir; hiçbir animasyon, geçiş, IK ya da kemik kodu çalışmaz: iskelet modelin kendi
// duruşunda kalır. Silah gövdeye sabit bağlanır. Oyun durumunun adı (curName) yalnız ağ ve isabet bilgisi için tutulur. Yeni hareketler ikinci aşamada eklenecek.
import * as THREE from './lib/three.module.js';
import { yatanSilah } from './kavrama.js';
const KLIPSIZ = Object.freeze({}), MIKSER = Object.freeze({ update() {}, stopAllAction() {} }), _m = new THREE.Matrix4(), _v = new THREE.Vector3();
const YAT = new THREE.Quaternion().setFromAxisAngle(new THREE.Vector3(1, 0, 0), -Math.PI / 2);

export function sadeKur(rig) { rig.sade = true; rig.clips = KLIPSIZ; rig.mixer = MIKSER; rig.sadeM = { y: rig.model.position.y, z: rig.model.position.z, q: rig.model.quaternion.clone(), iz: '', gor: 0 }; }

// yat: yaralı ya da ölü gövde yere uzanır (yalnız modelin kökü çevrilir) · arac: araçta oturuş hareketi olmadığı için gövde çizilmez · gor: basamakta görüntünün yumuşaması (m)
export function sadePoz(rig, { yat = false, arac = false, gor = 0 } = {}) { const M = rig.sadeM, m = rig.model; m.visible = !arac; rig.sadeYat = yat || arac;
  if (yat) { m.quaternion.copy(YAT).multiply(M.q); m.position.y = .16; m.position.z = M.z + .9; } else { m.quaternion.copy(M.q); m.position.y = M.y + gor; m.position.z = M.z; } if (M.gor !== gor) { M.gor = gor; M.iz = ''; } sadeSilah(rig); }

// eldeki silah: kabza sağ elde, namlu gövdenin önüne bakar. Ötekiler sırtta ve kılıfta durur. Gövde kıpırdamadığı için yalnız bir şey değişince hesaplanır
export function sadeSilah(rig) { const T = rig.T, M = rig.sadeM; if (!T) return; for (const k in T.esya) T.esya[k].visible = false;
  let iz = `${T.ad}|${rig.holstered ? 1 : 0}|${rig.yok || rig.silahGizli ? 1 : 0}|${rig.sadeYat ? 1 : 0}`; for (const k in T.sil) iz += '|' + k + (T.sil[k].w.id); if (iz === M.iz) return; M.iz = iz;
  yatanSilah(rig); const o = T.sil[T.ad], elde = o && !rig.holstered && !rig.yok && !rig.silahGizli;
  if (elde) { o.ks = 0; const el = rig.bones.Right_Hand; rig.root.updateMatrixWorld(true); el.getWorldPosition(_v); _v.applyMatrix4(_m.copy(rig.root.matrixWorld).invert()); const g = o.S.kabza; o.w.matrix.makeTranslation(_v.x - g[0], _v.y - g[1], _v.z - g[2]); o.w.matrixWorldNeedsUpdate = true; }
  for (const k in T.sil) if (rig.sadeYat) T.sil[k].w.visible = false; }
