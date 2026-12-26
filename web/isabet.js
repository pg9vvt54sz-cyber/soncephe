// SON CEPHE – merminin gerçek gövdeye isabeti. Ölçüt karakterin o anki iskeletidir: ayakta, çömelik, koşarken, yatarken ya da yaralı
// yerdeyken ışın baş, gövde, kol ya da bacağın kendisinden geçmiyorsa vurmaz; yanından geçen mermi boşa gider.
import { KESKIN } from './silahlar.js';
import * as THREE from './lib/three.module.js';
const V = () => new THREE.Vector3(), _a = V(), _b = V(), _c = V(), _t = V();
// [kemik, kemik, yarıçap (m), baş mı, b ucunu uzat (m)]
const PARCA = [['Head', 'Head', .113, 1, 0], ['Neck', 'Chest', .139, 0, 0], ['UpperChest', 'Hips', .175, 0, 0], ['Chest', 'Hips', .17, 0, 0], ['Spine', 'Hips', .16, 0, 0],
  ...['Left', 'Right'].flatMap(s => [[s + '_Shoulder', s + '_UpperArm', .098, 0, 0], [s + '_UpperArm', s + '_UpperLeg', .087, 0, 0], [s + '_UpperArm', s + '_LowerArm', .061, 0, 0], [s + '_LowerArm', s + '_Hand', .049, 0, .11], [s + '_UpperLeg', s + '_LowerLeg', .092, 0, 0], [s + '_LowerLeg', s + '_Foot', .069, 0, 0], [s + '_Foot', s + '_Toes', .055, 0, .07]])];
const yer = (b, v) => v.setFromMatrixPosition(b.matrixWorld);
// ışın–kapsül: girişteki uzaklık ya da -1. Başlangıç içerideyse 0
export function kapsul(o, d, a, b, r) {
  const bx = b.x - a.x, by = b.y - a.y, bz = b.z - a.z, ox = o.x - a.x, oy = o.y - a.y, oz = o.z - a.z, bb = bx * bx + by * by + bz * bz, bd = bx * d.x + by * d.y + bz * d.z, bo = bx * ox + by * oy + bz * oz, od = d.x * ox + d.y * oy + d.z * oz, oo = ox * ox + oy * oy + oz * oz;
  const s = bb > 1e-9 ? Math.max(0, Math.min(1, bo / bb)) : 0; if ((ox - bx * s) ** 2 + (oy - by * s) ** 2 + (oz - bz * s) ** 2 <= r * r) return 0;
  const A = bb - bd * bd; if (bb > 1e-9 && A > 1e-9) { const B = bb * od - bo * bd, C = bb * oo - bo * bo - r * r * bb, h = B * B - A * C; if (h >= 0) { const t = (-B - Math.sqrt(h)) / A, y = bo + t * bd; if (y > 0 && y < bb) return t >= 0 ? t : -1; } }
  let en = -1; for (const u of [0, 1]) { const px = ox - bx * u, py = oy - by * u, pz = oz - bz * u, q = px * d.x + py * d.y + pz * d.z, h = q * q - (px * px + py * py + pz * pz - r * r); if (h >= 0) { const t = -q - Math.sqrt(h); if (t >= 0 && (en < 0 || t < en)) en = t; } } return en; }
// u: birim, o: başlangıç, d: birim yön. Dönen { t, head } ya da null
export function govdeIsin(u, o, d, best) {
  const p = u.pos; _t.set(p.x - o.x, p.y + .85 - o.y, p.z - o.z); const tt = _t.dot(d); if (tt < -1.6 || tt > best + 1.6) return null; if (_t.lengthSq() - tt * tt > 2.6) return null; // kaba eleme: 1,6 m'den uzak geçen
  const B = u.rig?.bones, bk = u.rig?.root.scale.x || 1, pay = Math.min(.04, Math.max(0, tt) * .0005); let en = null;
  const H = B?.Hips && yer(B.Hips, _a); if (H && (B.Chest || B.UpperChest || B.Spine) && Math.hypot(H.x - p.x, H.z - p.z) < 1.5 && Math.abs(H.y - p.y) < 2) {
    for (const [k1, k2, r, bas, uz] of PARCA) { const b1 = B[k1], b2 = B[k2]; if (!b1 || !b2) continue; yer(b1, _a); if (bas) { // baş küresi: kafa kemiğinin (boyun üstü) ilerisinde
          if (B.Neck) { yer(B.Neck, _c); _b.subVectors(_a, _c).normalize(); _a.addScaledVector(_b, .055 * bk); } _b.copy(_a); _b.y += 1e-6; } else { yer(b2, _b); if (uz) { _c.subVectors(_b, _a).normalize(); _b.addScaledVector(_c, uz); } }
      const t = kapsul(o, d, _a, _b, r * bk + pay); if (t >= 0 && t <= best && (!en || t < en.t)) en = { t, head: !!bas }; } return en; }
  // iskeleti hesaplanmayan (çok uzak) birim: duruşa göre dar kapsül
  const yat = u.stance === 2, top = (yat ? .3 : u.stance === 1 ? 1.15 : 1.68) * bk, r = .23 * bk + pay; _a.set(p.x, p.y + (yat ? .22 : .25), p.z); if (yat) { const y = u.yaw || 0; _b.set(p.x + Math.sin(y) * .75, p.y + .22, p.z + Math.cos(y) * .75); _a.x -= Math.sin(y) * .75; _a.z -= Math.cos(y) * .75; } else _b.set(p.x, p.y + top - r, p.z);
  const t = kapsul(o, d, _a, _b, r); return t >= 0 && t <= best ? { t, head: !yat && o.y + d.y * t - p.y > top - .28 } : null; }
// keskin nişancı kuralı (sunucudaki hasar() ile aynı): AWM tek mermi; Kar98 ve M24 can doluyken asla tek değil, kafadan da gövdeden de iki mermi
export const keskinHasar = (g, n, hp) => g === 'AWM' ? Math.max(n, hp) : KESKIN.includes(g) ? Math.max(50, Math.min(99, n)) : n;
// yaralı (yerdeki) düşmanı bitirme: kalan süreden düşülen
export const yaraliHasar = (g, n) => g === 'AWM' || KESKIN.includes(g) ? 999 : n * .6;
// nişan yardımı: mermiyi yönlendirmez; nişangâh görünen bir düşmanın üstündeyken bakışı yavaşlatır
export function yavaslat(birimler, o, d, gorur) { let en = null, ed = 130; for (const u of birimler) { const p = u.pos, x = p.x - o.x, y = p.y + (u.stance === 2 ? .3 : 1) - o.y, z = p.z - o.z, t = x * d.x + y * d.y + z * d.z; if (t < 2 || t > ed) continue; const s = Math.hypot(x - d.x * t, (y - d.y * t) * .5, z - d.z * t); if (s < .38 + t * .004) { en = u; ed = t; } } return !!en && gorur(en); }
