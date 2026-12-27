// SON CEPHE – (110) Ali'nin bel, göğüs, baş, omuz, kol ve el açıları yönetim panelinden. Değerler sıfırken hiçbir kemiğe dokunmaz.
// Gövde açısı el çözümünden (IK) önce verilir: silah eldeyken eller silahtan ayrılmaz. Kollar yalnız eller boşken değişir.
import { Quaternion, Vector3 } from './lib/three.module.js';
import { A } from './ayar110.js';
const R = Math.PI / 180, _q = new Quaternion(), _p = new Quaternion(), _k = new Quaternion(), _v = new Vector3(), X = new Vector3(1, 0, 0), Y = new Vector3(0, 1, 0), Z = new Vector3(0, 0, 1);
const don = (b, eks, a) => { if (!b || !a) return; _v.copy(eks).applyQuaternion(_k); b.parent.getWorldQuaternion(_p); _v.applyQuaternion(_q.copy(_p).invert()); b.quaternion.premultiply(_q.setFromAxisAngle(_v, a * R)); b.updateMatrixWorld(true); };
const uygun = r => r.kar === 'Ali' && !r.kolRig && !r.ceset && !r.hv;
export const aciVar = r => uygun(r) && !!(A.belX || A.belY || A.gogX || A.gogY || A.basX || A.basY || A.omuzZ || A.kolZ || A.kolX || A.dirX || A.elY);
export function govdeAci(r) { if (!uygun(r) || !(A.belX || A.belY || A.gogX || A.gogY || A.basX || A.basY || A.omuzZ)) return; const B = r.bones; r.root.getWorldQuaternion(_k);
  don(B.Spine, X, A.belX); don(B.Spine, Y, -A.belY); don(B.Chest, X, A.gogX); don(B.Chest, Y, -A.gogY); don(B.Head, X, -A.basX); don(B.Head, Y, -A.basY); don(B.Left_Shoulder, Z, A.omuzZ); don(B.Right_Shoulder, Z, -A.omuzZ); }
export function kolAci(r) { if (!uygun(r) || !(A.kolZ || A.kolX || A.dirX || A.elY)) return; const B = r.bones; r.root.getWorldQuaternion(_k);
  for (const [y, s] of [['Left', 1], ['Right', -1]]) { don(B[y + '_UpperArm'], Z, s * A.kolZ); don(B[y + '_UpperArm'], X, -A.kolX); don(B[y + '_LowerArm'], X, -A.dirX); don(B[y + '_Hand'], Y, s * A.elY); } }
