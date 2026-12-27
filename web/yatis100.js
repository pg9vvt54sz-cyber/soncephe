// (100) Bayılan ve yatan kişi zemine uyar: gövde yokuşun eğimine yatar, hiçbir uzvu yerin altında kalmaz. Ölenlerde aynı işi cesetKur (anim51.js) yapar.
import { Quaternion, Vector3 } from './lib/three.module.js';
const kis = (v, a, b) => Math.max(a, Math.min(b, v)), Y = new Vector3(0, 1, 0), _h = new Vector3(), _k = new Vector3(), _f = new Vector3(), _n = new Vector3(), _q = new Quaternion(), _t = new Quaternion();
const UC = ['Head', 'UpperChest', 'Hips', 'Left_Hand', 'Right_Hand', 'Left_LowerArm', 'Right_LowerArm', 'Left_LowerLeg', 'Right_LowerLeg', 'Left_Foot', 'Right_Foot'];
export const yatar100 = r => /^(Prone_|Downed_)/.test(r.curName || '');
// root.position oyuncunun gerçek konumudur (pos): ona dokunulmaz, yükseklik farkı yalnız çizim matrisine eklenir.
function cizimFarki(rig) { const kok = rig.root; if (kok.yt100) return; kok.yt100 = true; const um = kok.updateMatrix; kok.updateMatrix = function () { um.call(this); if (rig.yt) this.matrix.elements[13] += rig.yt.dy; }; }
// zemin(x, z, y): o noktadaki en yüksek yüzey
export function yereYat(rig, yatik, dt, zemin) {
  let c = rig.yt; if (!c && !yatik) return; const B = rig.bones, kok = rig.root, p = kok.position; if (!B?.Hips || !B.Head || !B.Left_Foot || !B.Right_Foot) return;
  c ||= rig.yt = { rx: 0, rz: 0, dy: 0, duz0: 0, ek: 0, w: 0, f: 0, yaw: 0, by: p.y, sq: new Quaternion(9, 9, 9, 9), ilk: true }; dt = Math.min(dt, .1);
  if (!kok.quaternion.equals(c.sq)) c.yaw = kok.rotation.y; c.by = p.y; cizimFarki(rig);
  c.w += ((yatik ? 1 : 0) - c.w) * (1 - Math.exp(-dt * 9)); if (!yatik && c.w < .01) { kok.rotation.set(0, c.yaw, 0, 'YXZ'); rig.yt = null; return; }
  B.Hips.getWorldPosition(_h); B.Head.getWorldPosition(_k); B.Left_Foot.getWorldPosition(_f).add(B.Right_Foot.getWorldPosition(_n)).multiplyScalar(.5);
  if (Math.hypot(_h.x - p.x, _h.z - p.z) > 3) return; // matrisler henüz eski yerde (ışınlanma)
  const ust = c.by + .35, yB = zemin(p.x, p.z, ust), yer = (x, z) => { const y = zemin(x, z, ust); return Math.abs(y - yB) > 1.1 ? yB : y; } /* çatı kenarından sarkan ayak gövdeyi devirmez */;
  let ex = _k.x - _f.x, ez = _k.z - _f.z, gx = 0, gz = 0, yR = c.by; const L = Math.hypot(ex, ez);
  if (L > .5) { ex /= L; ez /= L; const yK = yer(_k.x, _k.z), yF = yer(_f.x, _f.z), yH = yer(_h.x, _h.z), px = -ez, pz = ex, sb = kis((yK - yF) / L, -.8, .8), sy = kis((yer(_h.x + px * .24, _h.z + pz * .24) - yer(_h.x - px * .24, _h.z - pz * .24)) / .48, -.6, .6); gx = ex * sb + px * sy; gz = ez * sb + pz * sy; yR = Math.max(yH, (yK + yF) / 2) + gx * (p.x - _h.x) + gz * (p.z - _h.z); }
  const g = Math.hypot(gx, gz), ac = Math.atan(g), k = c.ilk ? 1 : 1 - Math.exp(-dt * 10); c.rx += ((g ? -gz / g * ac : 0) * c.w - c.rx) * k; c.rz += ((g ? gx / g * ac : 0) * c.w - c.rz) * k;
  // yerin altında kalan uç varsa beden o kadar yükselir (yatışa geçerken bacaklar toprağa giriyordu)
  const PAY = rig.kar === 'Ali' ? .06 : .025; let bat = 0; for (const n of UC) if (B[n]) { B[n].getWorldPosition(_n); bat = Math.max(bat, yer(_n.x, _n.z) + PAY - _n.y); } const duz = kis(yR - c.by, -.6, .8) * c.w; { const ek = c.dy - c.duz0 + bat; c.ek = kis(bat > 0 ? Math.max(ek, 0) : (c.ek || 0) - dt * .5, 0, .6); } c.duz0 = duz;
  const hd = duz + (yatik ? c.ek : c.ek * c.w); c.dy += (hd - c.dy) * (1 - Math.exp(-dt * (hd > c.dy ? 70 : 12))); c.ilk = false;
  _q.setFromAxisAngle(Y, c.yaw); const a = Math.hypot(c.rx, c.rz); if (a > 1e-4) _q.premultiply(_t.setFromAxisAngle(_n.set(c.rx / a, 0, c.rz / a), a)); kok.quaternion.copy(_q); c.sq.copy(kok.quaternion);
  c.f = Math.asin(kis(_n.set(0, 0, 1).applyQuaternion(_q).y, -1, 1)); // gövdenin öne eğimi: tüfek nişan açısına iki kez eklenmesin (holdWeapon)
}
// ölünce ya da araca binince fark kalkar; ceset (anim51.js) aynı eğimden sürer
export function yatBirak(rig) { rig.yt = null; }
