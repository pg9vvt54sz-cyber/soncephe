// SON CEPHE – el, ayak, baş ve namlu duvarın öbür yüzünden görünmez.
// Çizimden hemen önce duvara yakın karakterlerin kemiklerine bakılır; gövdenin durduğu yüzden öbür yüze geçen varsa karakterin
// görüntüsü duvardan o kadar uzağa kaydırılır, çizimden sonra yerine konur. Oyun içi konum, kamera ve sunucuya giden konum değişmez.
import * as THREE from './lib/three.module.js';
const V = new THREE.Vector3();
// [kemik, pay (m)]
const UC = [['Head', .13], ['Left_Hand', .09], ['Right_Hand', .09], ['Left_LowerArm', .06], ['Right_LowerArm', .06], ['Left_Foot', .09], ['Right_Foot', .09], ['Left_Toes', .06], ['Right_Toes', .06], ['Left_LowerLeg', .07], ['Right_LowerLeg', .07], ['Chest', .16]];
export function uzuvKur(C) { // boxesNear, camera, liste() → [{ rig, pos, yaw, yatik, namlu }]
  const kay = [];
  // gövde ortasından (cx, cz) uca giden çizgi kutuya hangi yüzden girer: itilecek eksen ve miktar
  function gecis(b, cx, cz, x, z, pay, o) {
    const x0 = b.x0 - pay, x1 = b.x1 + pay, z0 = b.z0 - pay, z1 = b.z1 + pay; if (cx > x0 && cx < x1 && cz > z0 && cz < z1) return;
    const dx = x - cx, dz = z - cz; let t0 = 0, t1 = 1, ek = 0;
    if (Math.abs(dx) < 1e-6) { if (cx <= x0 || cx >= x1) return; } else { const a = ((dx > 0 ? x0 : x1) - cx) / dx, c = ((dx > 0 ? x1 : x0) - cx) / dx; if (a > t0) { t0 = a; ek = 1; } if (c < t1) t1 = c; }
    if (Math.abs(dz) < 1e-6) { if (cz <= z0 || cz >= z1) return; } else { const a = ((dz > 0 ? z0 : z1) - cz) / dz, c = ((dz > 0 ? z1 : z0) - cz) / dz; if (a > t0) { t0 = a; ek = 2; } if (c < t1) t1 = c; }
    if (t0 > t1 || !ek) return;
    if (ek === 1) { const n = (dx > 0 ? x0 : x1) - x; if (n > o.xa) o.xa = n; if (n < o.xb) o.xb = n; } else { const n = (dz > 0 ? z0 : z1) - z; if (n > o.za) o.za = n; if (n < o.zb) o.zb = n; } }
  const O = { xa: 0, xb: 0, za: 0, zb: 0 }, U = { say: 0 };
  U.uygula = dt => { U.say = 0; const c = C.camera.position; for (const u of C.liste()) { const r = u.rig, B = r?.bones, k = r && (r.uzK ||= { x: 0, z: 0, L: [], t: 0 }); if (!B?.Hips || !r.root.visible) continue; const p = r.root.position, d2 = (p.x - c.x) ** 2 + (p.z - c.z) ** 2; if (d2 > 45 * 45) { k.x = k.z = 0; continue; }
    // yakındaki kutular saniyede birkaç kez aranır
    if ((k.t -= dt) <= 0 || Math.hypot(p.x - k.px, p.z - k.pz) > .3) { k.t = .25; k.px = p.x; k.pz = p.z; k.L.length = 0; const q = 1.75, y = p.y; for (const b of C.boxesNear(p.x, p.z, q)) if (!b.ray && b.x0 < p.x + q && b.x1 > p.x - q && b.z0 < p.z + q && b.z1 > p.z - q && b.h > y + .1 && !(b.y0 > y + 2)) k.L.push(b); }
    let tx = 0, tz = 0; if (k.L.length && !u.kapali) { U.say++; r.root.updateMatrixWorld(true); O.xa = O.xb = O.za = O.zb = 0; const cx = p.x, cz = p.z;
      for (let i = 0; i <= UC.length; i++) { let pay; if (i < UC.length) { const b = B[UC[i][0]]; if (!b) continue; pay = UC[i][1]; V.setFromMatrixPosition(b.matrixWorld); } else { if (!u.namlu || !B.Right_Hand) continue; pay = .02; V.setFromMatrixPosition(B.Right_Hand.matrixWorld); V.x += Math.sin(u.yaw) * u.namlu; V.z += Math.cos(u.yaw) * u.namlu; }
        for (const b of k.L) if (V.y > (b.y0 ?? -1e9) - .03 && V.y < b.h + .02 && (cx > V.x ? cx : V.x) >= b.x0 - pay && (cx < V.x ? cx : V.x) <= b.x1 + pay && (cz > V.z ? cz : V.z) >= b.z0 - pay && (cz < V.z ? cz : V.z) <= b.z1 + pay) /* (151) çizginin kapladığı alan kutuya değmiyorsa hesaba girmez: sonuç aynıdır */ gecis(b, cx, cz, V.x, V.z, pay, O); }
      const M = u.yatik ? .95 : .55; tx = Math.max(-M, Math.min(M, O.xa + O.xb)); tz = Math.max(-M, Math.min(M, O.za + O.zb)); }
    const e = 1 - Math.exp(-dt * (Math.abs(tx) + Math.abs(tz) > Math.abs(k.x) + Math.abs(k.z) ? 26 : 9)); k.x += (tx - k.x) * e; k.z += (tz - k.z) * e; if (Math.abs(k.x) + Math.abs(k.z) < .004) continue;
    p.x += k.x; p.z += k.z; kay.push(p, k.x, k.z); } };
  U.geri = () => { for (let i = 0; i < kay.length; i += 3) { kay[i].x -= kay[i + 1]; kay[i].z -= kay[i + 2]; } kay.length = 0; };
  return U; }
