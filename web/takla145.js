// SON CEPHE – araç gövdesi ve yer (sürüm 145, 147): dört teker ayrı yere basar, gövdenin altı toprağa ve küçük taşa değmez;
// tepeden uçan araç düz durarak düşer, hiçbir durumda takla atmaz.
import * as THREE from './lib/three.module.js';
const clamp = (v, a, b) => v < a ? a : v > b ? b : v;
export const AYAR = { G: 12, tirman: .35 /* bu yükseklik + .3 m'ye kadar olan engelin üstünden geçilir */, egX: .42, egZ: .30, hiz: 1.4 /* en çok eğim (radyan) ve eğilme hızı */ };
export function taklaKur(A, C) {
  const K = { AYAR }, TAS = [], TX = Math.tan(AYAR.egX), TZ = Math.tan(AYAR.egZ);
  const kutu = (x, z, y) => C.boxTop?.(x, z, y + .2) ?? -99;
  const govde = v => v.T && !v.T.hava && !v.T.siper && v.T.tip !== 'motor';
  K.govde = govde;
  // gövdenin en alt noktası (yerden yüksekliği): modelin kendisinden bir kez ölçülür
  const alt = v => { if (v.altG === v.gor) return v.altY; const b = new THREE.Box3(), t = new THREE.Box3(), k = v.root.scale.y || 1; let y = 9; v.kasa.updateMatrix(); v.kasa.traverse(o => { if (!o.isMesh || !v.gm?.includes(o)) return; o.geometry.boundingBox || o.geometry.computeBoundingBox(); let m = new THREE.Matrix4(); for (let q = o; q && q !== v.yat; q = q.parent) { q.updateMatrix(); if (q !== v.kasa) m.premultiply(q.matrix); } t.copy(o.geometry.boundingBox).applyMatrix4(m); b.union(t); y = Math.min(y, t.min.y); }); v.altG = v.gor; return v.altY = clamp((y > 8 ? .2 : y + (v.adaOto ? .085 : 0)) * k, .10, .9); };
  K.alt = alt;
  // tekerin bastığı yer: toprak, alçak kutu ya da küçük taşın üstü
  const tasY = (L, x, z) => { let g = -99; for (const t of L) { const d = Math.hypot(x - t[0], z - t[1]), r = t[2]; if (d > r + .55) continue; const k = clamp((r + .55 - d) / (r * .45 + .55), 0, 1), h = t[4] + (t[3] - t[4]) * k * k * (3 - 2 * k); if (h > g) g = h; } return g; };
  // v'nin x, z'deki yeri: { hy: gövde yüksekliği, on, ark, sol, sag, w: teker yükseklikleri }
  const Z = { hy: 0, eg: 0, yan: 0, w: [0, 0, 0, 0], ac: 0 };
  K.zemin = (v, x, z, y) => { const s = Math.sin(v.yaw), c = Math.cos(v.yaw), b = v.taban / 2, e = v.wid * .42, L = TAS; L.length = 0; C.taslar?.(x, z, v.len / 2 + 1.6, L); for (let i = L.length - 1; i >= 0; i--) if (L[i][3] > y + AYAR.tirman + .5) L.splice(i, 1);
    const yer = (lx, lz) => { const X = x + s * lz + c * lx, U = z + c * lz - s * lx; return Math.max(C.groundAt(X, U, y), kutu(X, U, y), L.length ? tasY(L, X, U) : -99); };
    const w = Z.w; w[0] = yer(e, b); w[1] = yer(-e, b); w[2] = yer(e, -b); w[3] = yer(-e, -b); const on = (w[0] + w[1]) / 2, ark = (w[2] + w[3]) / 2, sol = (w[0] + w[2]) / 2, sag = (w[1] + w[3]) / 2, ex = clamp((on - ark) / v.taban, -TX, TX), ez = clamp((sol - sag) / (2 * e), -TZ, TZ), /* eğim sınırdayken yüksekteki teker gömülmez */ m = (on + ark) / 2 + Math.max(0, Math.abs(on - ark) / 2 - TX * b, Math.abs(sol - sag) / 2 - TZ * e), ac = Math.max(.06, alt(v) - .03); let k = 0;
    // gövdenin altı: orta hat, tamponlar ve yanlar; altta kalan taş
    for (const [lx, lz] of [[0, 0], [0, v.len * .46], [0, -v.len * .46], [0, b * .5], [0, -b * .5], [v.hx * .9, 0], [-v.hx * .9, 0]]) { const X = x + s * lz + c * lx, U = z + c * lz - s * lx, g = Math.max(C.groundAt(X, U, y), kutu(X, U, y)); k = Math.max(k, g - (m + lz * ex + lx * ez) - ac); }
    for (const t of L) { const dx = t[0] - x, dz = t[1] - z, lz = dx * s + dz * c, lx = dx * c - dz * s, uz = Math.max(0, Math.abs(lz) - v.len / 2), ux = Math.max(0, Math.abs(lx) - v.hx), d = Math.hypot(ux, uz); if (d > t[2] + .3) continue; const q = clamp((t[2] + .3 - d) / (t[2] * .5 + .3), 0, 1); k = Math.max(k, (t[3] - (m + clamp(lz, -v.len / 2, v.len / 2) * ex + clamp(lx, -v.hx, v.hx) * ez) - ac) * q * q * (3 - 2 * q)); }
    Z.hy = m + Math.min(.6, Math.max(0, k)); Z.eg = -Math.atan(ex); Z.yan = Math.atan(ez); Z.m = m; Z.ex = ex; Z.ez = ez; Z.ac = k; return Z; };
  // asılı tekerler: her biri kendi yerine iner ya da kalkar
  K.teker = (v, dt, z) => { if (v.tek.length !== 4) return; const k = v.root.scale.y || 1; for (const w of v.tek) { const X = w.x * k, U = w.z * k, i = (U > 0 ? 0 : 2) + (X > 0 ? 0 : 1), h = z ? clamp((z.w[i] - (v.pos.y + U * z.ex + X * z.ez)) / k, -.13, .10) : -.11; w.sus = (w.sus || 0) + (h - (w.sus || 0)) * Math.min(1, dt * 18); w.P.position.y = (w.Pl ??= w.P.position.y) + w.sus; } };

  // (147) araç devrilmez: gövde öne/arkaya en çok 24°, yana en çok 17° yatar ve saniyede en çok 80° döner; çarpma ve patlama da devirmez
  const don = (e, h, k, m) => { const f = clamp((h - e) * k, -m, m); return e + f; };
  K.egil = (v, dt, x, z, kx) => { const m = AYAR.hiz * dt, k = Math.min(1, dt * kx), e = v.eg; e.zx = don(clamp(e.zx, -AYAR.egX, AYAR.egX), clamp(x, -AYAR.egX, AYAR.egX), k, m); e.zz = don(clamp(e.zz, -AYAR.egZ, AYAR.egZ), clamp(z, -AYAR.egZ, AYAR.egZ), k, m); };
  K.sifir = v => { v.havaT = v.yH = 0; v.vites = 0; v.devir = 0; v.yat?.position.set(0, 0, 0); };
  return K; }
