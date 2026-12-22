// SON CEPHE – girilebilir, savaştan hasar görmüş binalar (prosedürel).
// Her bina: dış ve iç duvarlar (kapı/pencere boşluklu), kat döşemeleri, merdivenler, çatı, eşyalar.
// Oyuna çarpışma kutuları {x0,x1,z0,z1,y0?,h,mat}, yürünebilir döşemeler {x0,x1,z0,z1,y} ve rampalar {x0,x1,z0,z1,axis,y0,y1} döner.
import * as THREE from './lib/three.module.js';
import { mergeGeometries } from './lib/x/utils/BufferGeometryUtils.js';
import { IMG } from './doku.js';

const FH = 3.0, T = 0.25, TI = 0.14, SW = 1.3, NS = 15;

function rng(seed) { let a = (seed * 2654435761) >>> 0 || 1; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }

// ------------------------------------------------------------------ dokular (bir kez üretilir)
function tex(n, draw) { const c = document.createElement('canvas'); c.width = c.height = n; const g = c.getContext('2d'); draw(g, n); const t = new THREE.CanvasTexture(c); t.wrapS = t.wrapT = THREE.RepeatWrapping; t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4; return t; }
function grain(g, n, base, amp, count) { g.fillStyle = base; g.fillRect(0, 0, n, n); for (let i = 0; i < count; i++) { const v = (Math.random() - 0.5) * amp; g.fillStyle = v > 0 ? `rgba(255,255,255,${v / 255})` : `rgba(0,0,0,${-v / 255})`; const s = 1 + Math.random() * 3; g.fillRect(Math.random() * n, Math.random() * n, s, s); } }
// fotoğraf dokusu (varsa) renkle çarpılarak çizilir; yoksa eski prosedürel doku
function foto(g, n, ad, renk, guc = 1) { const im = IMG[ad]; if (!im) return false; g.drawImage(im, 0, 0, n, n); if (renk) { g.globalCompositeOperation = 'multiply'; g.globalAlpha = guc; g.fillStyle = renk; g.fillRect(0, 0, n, n); g.globalAlpha = 1; g.globalCompositeOperation = 'source-over'; } return true; }
// kenarı yumuşak leke (elips); doku kenarında kesilmesin diye sarılarak çizilir
function leke(g, n, x, y, rx, ry, renk, a) { for (const ox of [-n, 0, n]) for (const oy of [-n, 0, n]) { const X = x + ox, Y = y + oy; if (X + rx < 0 || X - rx > n || Y + ry < 0 || Y - ry > n) continue; g.save(); g.translate(X, Y); g.scale(1, ry / rx); const gr = g.createRadialGradient(0, 0, 0, 0, 0, rx); gr.addColorStop(0, `rgba(${renk},${a})`); gr.addColorStop(0.55, `rgba(${renk},${a * 0.45})`); gr.addColorStop(1, `rgba(${renk},0)`); g.fillStyle = gr; g.fillRect(-rx, -rx, rx * 2, rx * 2); g.restore(); } }
// dökülmüş sıva: düzensiz kırık kenar, altından tuğla, kenarda gölge
function dokuk(g, n, x, y, w, h) { const N = 22, pts = []; let r = 0.8; for (let i = 0; i < N; i++) { r = Math.max(0.5, Math.min(1.1, r + (Math.random() - 0.5) * 0.42)); const a = i / N * 6.2832; pts.push([x + Math.cos(a) * w / 2 * r, y + Math.sin(a) * h / 2 * r]); } const yol = () => { g.beginPath(); pts.forEach((q, i) => g[i ? 'lineTo' : 'moveTo'](q[0], q[1])); g.closePath(); };
  yol(); g.strokeStyle = 'rgba(232,224,208,.5)'; g.lineWidth = 3.2; g.lineJoin = 'round'; g.stroke(); g.save(); yol(); g.clip(); g.drawImage(IMG.tugla, 0, 0, n, n); g.fillStyle = 'rgba(40,30,24,.22)'; g.fillRect(x - w, y - h, w * 2, h * 2); yol(); g.strokeStyle = 'rgba(18,13,10,.6)'; g.lineWidth = 2.6; g.stroke(); g.restore(); }
function plaster(base, holes, worn) {
  return tex(IMG.siva ? 512 : 256, (g, n) => { const k = n / 256;
    if (foto(g, n, 'siva', base, 0.92)) { g.save(); g.scale(k, k); n = 256; // hasar çizimleri 256'lık ölçekte
      for (let i = 0; i < 9; i++) leke(g, n, Math.random() * n, Math.random() * n, 4 + Math.random() * 9, 45 + Math.random() * 70, '44,37,28', 0.1 + Math.random() * 0.1); }
    else grain(g, n, base, 46, 5200);
    for (let i = 0; i < 12; i++) { const x = Math.random() * n, y = Math.random() * n, r = 12 + Math.random() * 44, gr = g.createRadialGradient(x, y, 0, x, y, r); gr.addColorStop(0, 'rgba(55,45,35,.2)'); gr.addColorStop(1, 'rgba(55,45,35,0)'); g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2); }
    for (let i = 0; i < worn; i++) { // dökülmüş sıva, altından tuğla
      const x = Math.random() * n, y = Math.random() * n, w = 18 + Math.random() * 40, h = 10 + Math.random() * 26;
      if (IMG.tugla) { dokuk(g, n, 34 + Math.random() * (n - 68), 26 + Math.random() * (n - 52), w, h * 1.15); continue; }
      g.fillStyle = '#8b5a43'; g.beginPath(); g.ellipse(x, y, w / 2, h / 2, Math.random(), 0, 7); g.fill();
      g.strokeStyle = 'rgba(215,195,170,.55)'; g.lineWidth = 1; for (let yy = y - h / 2; yy < y + h / 2; yy += 5) { g.beginPath(); g.moveTo(x - w / 2.4, yy); g.lineTo(x + w / 2.4, yy); g.stroke(); } }
    g.strokeStyle = IMG.siva ? 'rgba(28,22,18,.3)' : 'rgba(28,22,18,.55)'; g.lineWidth = IMG.siva ? 0.6 : 1; for (let i = 0; i < (IMG.siva ? 3 : 6); i++) { let x = Math.random() * n, y = Math.random() * n; g.beginPath(); g.moveTo(x, y); for (let k = 0; k < 8; k++) { x += (Math.random() - 0.5) * 22; y += Math.random() * 16; g.lineTo(x, y); } g.stroke(); }
    for (let i = 0; i < holes; i++) { const x = Math.random() * n, y = Math.random() * n, r = 1.4 + Math.random() * 2.4; g.fillStyle = 'rgba(38,32,26,.9)'; g.beginPath(); g.arc(x, y, r, 0, 7); g.fill(); g.strokeStyle = 'rgba(255,250,240,.28)'; g.beginPath(); g.arc(x, y, r + 1.6, 0, 7); g.stroke(); }
    if (k !== 1) g.restore();
  });
}
// sağlam evler için temiz sıva (hasar, kurşun izi, dökük yok)
function temizSiva(renk) { return tex(256, (g, n) => { grain(g, n, renk, 16, 5200); for (let i = 0; i < 7; i++) leke(g, n, Math.random() * n, Math.random() * n, 20 + Math.random() * 50, 30 + Math.random() * 60, '120,104,80', 0.05); for (let i = 0; i < 5; i++) leke(g, n, Math.random() * n, Math.random() * n, 30 + Math.random() * 50, 20 + Math.random() * 40, '255,255,250', 0.1); }); }
export function temizMalzeme() { const E = makeMaterials(), M = (map, o = {}) => new THREE.MeshStandardMaterial({ map, roughness: 0.93, metalness: 0, ...o }), eski = [E.ext, E.ic, E.ceil, E.frame, E.wood, E.conc]; for (const m of eski) { m.map.dispose(); m.dispose(); }
  const cati = tex(IMG.cati ? 512 : 128, (g, n) => { if (!foto(g, n, 'cati', '#e8c4b0', 0.55)) { grain(g, n, '#9a4a34', 40, 1600); g.fillStyle = 'rgba(40,12,6,.5)'; for (let y = 0; y < n; y += 16) g.fillRect(0, y, n, 2); } });
  const tahta = tex(IMG.ahsap_zemin ? 256 : 128, (g, n) => { if (!foto(g, n, 'ahsap_zemin', '#efe2d0', 0.6)) { grain(g, n, '#9a7248', 30, 1400); g.fillStyle = 'rgba(40,24,10,.4)'; for (let y = 0; y < n; y += 16) g.fillRect(0, y, n, 1.2); } });
  return { ...E, ext: M(temizSiva('#f7f3ea'), { vertexColors: true }), tints: ['#f3ead2', '#dfe8d4', '#f0d4bc', '#f4f1ea', '#f1e2b8', '#d5e0e8', '#ecccc0', '#e6d8bc'].map(c => new THREE.Color(c)), ic: M(temizSiva('#ece5d6'), { emissive: new THREE.Color('#3a342b'), emissiveIntensity: 0.55 }), ceil: M(temizSiva('#f1ede2'), { emissive: new THREE.Color('#a89f8e'), emissiveIntensity: 0.75 }),
    wood: M(tahta, { roughness: 0.75 }), frame: M(tex(64, (g, n) => grain(g, n, '#f0ece2', 18, 300)), { roughness: 0.7 }), conc: M(temizSiva('#b9b4a8')), cati: M(cati, { roughness: 0.88, side: THREE.DoubleSide }) }; }
export function makeMaterials() {
  const M = (map, o = {}) => new THREE.MeshStandardMaterial({ map, roughness: 0.93, metalness: 0, ...o });
  const planks = tex(IMG.ahsap_zemin ? 256 : 128, (g, n) => { if (foto(g, n, 'ahsap_zemin', '#a59a8e', 0.9)) { g.fillStyle = 'rgba(104,94,82,.38)'; g.fillRect(0, 0, n, n); for (let i = 0; i < 7; i++) leke(g, n, Math.random() * n, Math.random() * n, 14 + Math.random() * 40, 10 + Math.random() * 30, '34,28,22', 0.3); return; } grain(g, n, '#6a4a31', 40, 1600); g.fillStyle = 'rgba(20,12,6,.55)'; for (let y = 0; y < n; y += 16) g.fillRect(0, y, n, 1.5); for (let y = 0; y < n; y += 16) { const x = Math.random() * n; g.fillRect(x, y, 1.5, 16); } });
  const tiles = tex(IMG.fayans ? 256 : 128, (g, n) => { if (foto(g, n, 'fayans', '#e0d8cc', 0.5)) { for (let i = 0; i < 10; i++) leke(g, n, Math.random() * n, Math.random() * n, 14 + Math.random() * 44, 12 + Math.random() * 36, '58,48,38', 0.34); return; } grain(g, n, '#b9b0a2', 30, 1400); g.fillStyle = 'rgba(60,55,50,.6)'; for (let i = 0; i <= n; i += 32) { g.fillRect(i, 0, 2, n); g.fillRect(0, i, n, 2); } for (let i = 0; i < 6; i++) { g.fillStyle = 'rgba(70,60,50,.25)'; g.fillRect((Math.random() * 4 | 0) * 32, (Math.random() * 4 | 0) * 32, 32, 32); } });
  const conc = tex(256, (g, n) => { if (!foto(g, n, 'beton')) grain(g, n, '#8d8a84', 44, 6000); g.strokeStyle = 'rgba(30,30,30,.4)'; for (let i = 0; i < 5; i++) { let x = Math.random() * n, y = Math.random() * n; g.beginPath(); g.moveTo(x, y); for (let k = 0; k < 6; k++) { x += (Math.random() - 0.5) * 30; y += (Math.random() - 0.5) * 30; g.lineTo(x, y); } g.stroke(); } for (let i = 0; i < 10; i++) leke(g, n, Math.random() * n, Math.random() * n, 10 + Math.random() * 34, 10 + Math.random() * 30, '40,36,32', 0.3); });
  const crate = tex(64, (g, n) => { grain(g, n, '#7b5a35', 40, 400); g.strokeStyle = '#3d2a16'; g.lineWidth = 3; g.strokeRect(2, 2, n - 4, n - 4); g.beginPath(); g.moveTo(2, 2); g.lineTo(n - 2, n - 2); g.stroke(); });
  return {
    ext: M(plaster(IMG.siva ? '#f6f2ea' : '#e6e0d4', 26, 3), { vertexColors: true }), // tek malzeme; ev rengi köşe renginden gelir (parça başına tek çizim)
    tints: ['#e4d6b4', '#c3cfb4', '#dab395', '#cdc8bd', '#ece2c8', '#b9c6cf', '#d8bfb2', '#d9c9a0'].map(c => new THREE.Color(c)),
    ic: M(plaster('#d9d1c0', 6, 1), { emissive: new THREE.Color('#3a342b'), emissiveIntensity: 0.55 }), ceil: M(plaster('#e2dccf', 0, 0), { emissive: new THREE.Color('#5a5246'), emissiveIntensity: 0.6 }), wood: M(planks, { roughness: 0.8 }), tile: M(tiles, { roughness: 0.6 }), conc: M(conc),
    frame: M(tex(64, (g, n) => grain(g, n, '#3c3026', 40, 300)), { roughness: 0.75 }), crate: M(crate),
    fab: M(tex(64, (g, n) => grain(g, n, '#58606e', 30, 500)), { roughness: 1 }), red: M(tex(64, (g, n) => grain(g, n, '#7a3a32', 30, 500)), { roughness: 1 }),
    metal: M(tex(64, (g, n) => grain(g, n, '#8c9196', 40, 300)), { roughness: 0.55, metalness: 0.25 }),
  };
}

// kutu geometrisi; dokular metre cinsinden (her yüz düzlemsel izdüşüm)
function boxG(x0, x1, y0, y1, z0, z1, tile) {
  const g = new THREE.BoxGeometry(x1 - x0, y1 - y0, z1 - z0); g.translate((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2);
  const P = g.attributes.position, N = g.attributes.normal, U = g.attributes.uv;
  for (let i = 0; i < P.count; i++) { const nx = Math.abs(N.getX(i)), ny = Math.abs(N.getY(i)); let u, v; if (nx > 0.5) { u = P.getZ(i); v = P.getY(i); } else if (ny > 0.5) { u = P.getX(i); v = P.getZ(i); } else { u = P.getX(i); v = P.getY(i); } U.setXY(i, u / tile, v / tile); }
  return g;
}

// ------------------------------------------------------------------ bina
export function buildHouse(o) {
  const R = rng(o.seed || 1), rr = (a, b) => a + R() * (b - a), M = o.mats || makeMaterials();
  const w = Math.max(8, o.w || 10), d = Math.max(8.6, o.d || 10), n = Math.max(1, Math.min(3, o.floors | 0 || 1)), style = o.style || 'ev', dmg = o.damage ?? 0.4, yaw = o.yaw || 0;
  const KOR = style === 'hastane' || style === 'okul', ext = M.ext, tint0 = M.tints[Math.floor(R() * M.tints.length)], tint = style === 'hastane' ? new THREE.Color(1, 1, 0.98) : tint0, flr = style === 'ev' ? M.wood : M.tile;
  const UZ = { p: [], n: [], u: [], c: [] }, KOYU = { r: 0.06, g: 0.06, b: 0.07 }, CATI = { r: 0.5, g: 0.49, b: 0.47 };
  const geo = new Map(), boxes = [], floors = [], ramps = [], spawn = [], doors = [], mob = o.mobilya || null;
  const c = Math.round(Math.cos(yaw)), s = Math.round(Math.sin(yaw));
  const W = (lx, lz) => [o.x + lx * c + lz * s, o.z - lx * s + lz * c];
  const wrect = (x0, x1, z0, z1) => { const a = W(x0, z0), b = W(x1, z1); return [Math.min(a[0], b[0]), Math.max(a[0], b[0]), Math.min(a[1], b[1]), Math.max(a[1], b[1])]; };
  const vis = (m, x0, x1, y0, y1, z0, z1, tile = 2.4) => { if (o.kabuk) return; if (m === ext) tile = 5.2; if (x1 - x0 < 0.01 || y1 - y0 < 0.01 || z1 - z0 < 0.01) return; let a = geo.get(m); if (!a) geo.set(m, a = []); const g = boxG(x0, x1, y0, y1, z0, z1, tile);
    if (m === ext) { const n = g.attributes.position.count, ca = new Float32Array(n * 3); for (let i = 0; i < n; i++) { ca[i * 3] = tint.r; ca[i * 3 + 1] = tint.g; ca[i * 3 + 2] = tint.b; } g.setAttribute('color', new THREE.BufferAttribute(ca, 3)); } a.push(g); };
  // uzak görünüm: dört duvar + çatı + koyu pencere dörtgenleri (ev başına ~40 üçgen)
  const uzQ = (A, B, C, Dd, nx, ny, nz, col) => { for (const v of [A, B, C, A, C, Dd]) { UZ.p.push(v[0], v[1], v[2]); UZ.n.push(nx, ny, nz); UZ.u.push((Math.abs(nx) > 0.5 ? v[2] : v[0]) / 5.2, (Math.abs(ny) > 0.5 ? v[2] : v[1]) / 5.2); UZ.c.push(col.r, col.g, col.b); } };
  const uzD = (ax, sb, u0, u1, v0, v1, sg, col) => { if (ax === 'x') { const q = [[u0, v0, sb], [u0, v1, sb], [u1, v1, sb], [u1, v0, sb]]; if (sg > 0) q.reverse(); uzQ(q[0], q[1], q[2], q[3], 0, 0, sg, col); } else { const q = [[sb, v0, u0], [sb, v1, u0], [sb, v1, u1], [sb, v0, u1]]; if (sg < 0) q.reverse(); uzQ(q[0], q[1], q[2], q[3], sg, 0, 0, col); } };
  const col = (x0, x1, y0, y1, z0, z1, mat = 'beton') => { if (x1 - x0 < 0.01 || z1 - z0 < 0.01) return; const [a, b, e, f] = wrect(x0, x1, z0, z1); const bx = { x0: a, x1: b, z0: e, z1: f, h: y1, mat }; if (y0 > 0.05) bx.y0 = y0; boxes.push(bx); };
  const solid = (m, x0, x1, y0, y1, z0, z1, mat, tile) => { vis(m, x0, x1, y0, y1, z0, z1, tile); col(x0, x1, y0, y1, z0, z1, mat); };
  const floorAt = (x0, x1, z0, z1, y) => { const [a, b, e, f] = wrect(x0, x1, z0, z1); floors.push({ x0: a, x1: b, z0: e, z1: f, y }); };
  const rampAt = (x0, x1, z0, z1, ya, yb) => { // yerel +z boyunca yükselir
    const [a, b, e, f] = wrect(x0, x1, z0, z1); let axis, y0 = ya, y1 = yb;
    if (s !== 0) { axis = 'x'; if (s < 0) { y0 = yb; y1 = ya; } } else { axis = 'z'; if (c < 0) { y0 = yb; y1 = ya; } }
    ramps.push({ x0: a, x1: b, z0: e, z1: f, axis, y0, y1 }); };
  const pt = (lx, y, lz) => { const [x, z] = W(lx, lz); return [x, y, z]; };

  // düzen (yerel): ön yüz -z, merdiven sağ arka köşede, +z yönünde çıkar
  const ix0 = -w / 2 + T, ix1 = w / 2 - T, iz0 = -d / 2 + T, iz1 = d / 2 - T;
  const sx1 = ix1, sx0 = ix1 - SW, zs1 = iz1 - 1.25, L = Math.min(4.6, zs1 - iz0 - 1.5), zs0 = zs1 - L;
  const xm = KOR ? sx0 - 4.4 : Math.max(ix0 + 2.6, Math.min(sx0 - 1.3, ix0 + (sx0 - ix0) * rr(0.42, 0.58)));
  const KH = 1.25, KN = KOR ? Math.max(2, Math.round((xm - ix0) / 5.6)) : 0, KW = KOR ? (xm - TI / 2 - ix0) / KN : 0, kap = i => ix0 + KW * (i + 0.5); // koridor yarı genişliği, oda sayısı
  const zm = (iz0 + iz1) / 2 + rr(-0.8, 0.8), xd = Math.max(xm + 1.0, Math.min(sx1 - 0.9, (xm + sx1) / 2));
  const Y = k => k === 0 ? 0.12 : k * FH, roof = n * FH, kiremit = !!(o.cati && M.cati), CR = 2.1 + Math.min(w, d) * 0.06; // kiremitli evde çatıya merdiven çıkmaz

  // duvar: ax='x' → z=cc boyunca x∈[a,b]; ax='z' → x=cc boyunca z∈[a,b]. Boşluk: {c, w, b(alt), t(üst), f(çerçeve)}
  const wall = (m, ax, cc, a, b, y0, y1, ops, th, mat) => {
    ops = ops.filter(p => p.c - p.w / 2 > a + 0.15 && p.c + p.w / 2 < b - 0.15).sort((p, q) => p.c - q.c); let cur = a;
    const seg = (u0, u1, v0, v1, mm = m, t = th) => { if (u1 - u0 < 0.02 || v1 - v0 < 0.02) return; if (ax === 'x') solid(mm, u0, u1, v0, v1, cc - t / 2, cc + t / 2, mat); else solid(mm, cc - t / 2, cc + t / 2, v0, v1, u0, u1, mat); };
    const fr = (u0, u1, v0, v1) => { const t = th + 0.08; if (ax === 'x') vis(M.frame, u0, u1, v0, v1, cc - t / 2, cc + t / 2, 1); else vis(M.frame, cc - t / 2, cc + t / 2, v0, v1, u0, u1, 1); };
    for (const p of ops) { const u0 = Math.max(cur, p.c - p.w / 2), u1 = p.c + p.w / 2; if (u1 <= u0) continue; seg(cur, u0, y0, y1); if (m === ext) { const sg = cc < 0 ? -1 : 1; uzD(ax, cc + sg * (th / 2 + 0.04), u0, u1, y0 + p.b, y0 + p.t, sg, KOYU); } if (p.b > 0) seg(u0, u1, y0, y0 + p.b); seg(u0, u1, y0 + p.t, y1);
      if (p.f) { fr(u0 - 0.06, u1 + 0.06, y0 + p.t, y0 + p.t + 0.09); if (p.b > 0) fr(u0 - 0.1, u1 + 0.1, y0 + p.b - 0.06, y0 + p.b + 0.03); fr(u0, u0 + 0.06, y0 + p.b, y0 + p.t); fr(u1 - 0.06, u1, y0 + p.b, y0 + p.t); }
      cur = u1; }
    seg(cur, b, y0, y1); };
  const wins = (a, b, excl) => { const out = [], cnt = Math.max(0, Math.floor((b - a - 0.6) / 2.7)); for (let i = 0; i < cnt; i++) { const cx = a + (b - a) * (i + 0.5) / cnt; if (!excl.some(([e0, e1]) => cx + 0.8 > e0 && cx - 0.8 < e1)) out.push({ c: cx, w: 1.15, b: 0.95, t: 2.1, f: 1 }); } return out; };

  const balc = style === 'apartman' ? (ix0 + xm) / 2 : null;
  for (let k = 0; k < n; k++) {
    const y0 = k * FH, y1 = (k + 1) * FH, ground = k === 0;
    // ön duvar
    let front = [];
    if (ground) { front.push(style === 'dukkan' ? { c: xd, w: Math.min(3.4, sx1 - xm - 0.5), b: 0, t: 2.8, f: 1 } : { c: xd, w: 1.35, b: 0, t: 2.25, f: 1 }); front.push(...wins(-w / 2, xm, [])); doors.push({ x: W(xd, -d / 2)[0], z: W(xd, -d / 2)[1], y: 0, yaw }); }
    else { if (balc != null) front.push({ c: balc, w: 1.15, b: 0, t: 2.25, f: 1 }); front.push(...wins(-w / 2, w / 2, balc != null ? [[balc - 0.6, balc + 0.6]] : [])); }
    wall(ext, 'x', -d / 2 + T / 2, -w / 2, w / 2, y0, y1, front, T);
    wall(ext, 'x', d / 2 - T / 2, -w / 2, w / 2, y0, y1, wins(-w / 2, w / 2, []), T);
    const left = wins(iz0, iz1, []); if (ground && dmg > 0.55) left.push({ c: rr(iz0 + 1.5, iz1 - 1.5), w: 1.6, b: 0.25, t: 2.0, f: 0 }); // patlamayla açılmış delik
    wall(ext, 'z', -w / 2 + T / 2, iz0, iz1, y0, y1, ground && dmg > 0.55 ? left.filter((p, i, A) => p.f === 0 || !A.some(q => q.f === 0 && Math.abs(q.c - p.c) < 1.6)) : left, T);
    wall(ext, 'z', w / 2 - T / 2, iz0, iz1, y0, y1, wins(iz0, iz1, [[zs0 - 0.3, iz1]]), T);
    // iç duvarlar: x=xm (ön tarafta kapı), sol yarıda z=zm (ortada kapı)
    const fy0 = Y(k);
    if (KOR) { const ust = y1 - 0.2, kt = 2.2 - (fy0 - y0), kp = Array.from({ length: KN }, (_, i) => ({ c: kap(i), w: 1.15, b: 0, t: kt })); // orta koridor, iki yanda odalar
      wall(M.ic, 'z', xm, iz0, iz1, fy0, ust, [{ c: 0, w: 1.9, b: 0, t: 2.4 - (fy0 - y0) }], TI); for (const q of [-1, 1]) { wall(M.ic, 'x', q * KH, ix0, xm - TI / 2, fy0, ust, kp, TI); for (let i = 1; i < KN; i++) { const x = ix0 + KW * i; if (R() < dmg * 0.25) continue; if (q < 0) wall(M.ic, 'z', x, iz0, -KH - TI / 2, fy0, ust, [], TI); else wall(M.ic, 'z', x, KH + TI / 2, iz1, fy0, ust, [], TI); } } }
    else {
    wall(M.ic, 'z', xm, iz0, iz1, fy0, y1 - (k === n - 1 ? 0 : 0.2), [{ c: iz0 + 1.45, w: 1.15, b: 0, t: 2.2 - (fy0 - y0) }], TI);
    wall(M.ic, 'x', zm, ix0, xm - TI / 2, fy0, y1 - 0.2, [{ c: (ix0 + xm) / 2, w: 1.1, b: 0, t: 2.2 - (fy0 - y0) }], TI); }
    // döşeme (merdiven boşluğu hariç)
    const fin = (x0, x1, z0, z1, y) => { vis(M.ceil, x0, x1, y - 0.22, y - 0.03, z0, z1, 3); vis(flr, x0, x1, y - 0.03, y, z0, z1, style === 'ev' ? 2 : 1.6); floorAt(x0, x1, z0, z1, y); };
    if (ground) { vis(flr, ix0, ix1, 0, 0.12, iz0, iz1, style === 'ev' ? 2 : 1.6); floorAt(ix0, ix1, iz0, iz1, 0.12); }
    else { fin(ix0, sx0, iz0, iz1, y0); fin(sx0, ix1, iz0, zs0, y0); fin(sx0, ix1, zs1, iz1, y0); }
    // kat çizgisi (dışta beton bant)
    if (!ground) { vis(M.conc, -w / 2 - 0.05, w / 2 + 0.05, y0 - 0.22, y0 + 0.04, -d / 2 - 0.05, -d / 2 + 0.02, 3); vis(M.conc, -w / 2 - 0.05, w / 2 + 0.05, y0 - 0.22, y0 + 0.04, d / 2 - 0.02, d / 2 + 0.05, 3); vis(M.conc, -w / 2 - 0.05, -w / 2 + 0.02, y0 - 0.22, y0 + 0.04, -d / 2, d / 2, 3); vis(M.conc, w / 2 - 0.02, w / 2 + 0.05, y0 - 0.22, y0 + 0.04, -d / 2, d / 2, 3); }
    // merdiven: rampa (fizik) + basamaklar (görüntü) + korkuluk duvarı
    if (!(kiremit && k === n - 1)) {
    const ya = Y(k), yb = (k + 1) * FH, surf = z => ya + (yb - ya) * Math.max(0, Math.min(1, (z - zs0) / L));
    rampAt(sx0, sx1, zs0, zs1, ya, yb);
    for (let i = 0; i < NS; i++) { const za = zs0 + L * i / NS, zb = zs0 + L * (i + 1) / NS, top = ya + (yb - ya) * (i + 0.5) / NS; vis(M.conc, sx0, sx1, Math.max(ya - 0.05, top - 0.34), top, za, zb, 1.2); }
    for (let z = zs0 + 0.6; z < zs1 - 0.01; z += 1.0) { const zb = Math.min(zs1, z + 1.0); solid(M.ic, sx0 - 0.12, sx0, ya, surf(zb) + 1.0, z, zb); } } // merdiven yan duvarı (altına girilmez, üst katta boşluk korkuluğu)
    // balkon
    if (balc != null && !ground) { const bz0 = -d / 2 - 1.3, bx0 = balc - 1.4, bx1 = balc + 1.4; vis(M.conc, bx0, bx1, y0 - 0.22, y0, bz0, -d / 2, 3); floorAt(bx0, bx1, bz0, -d / 2, y0);
      solid(M.conc, bx0, bx1, y0 - 0.22, y0 + 1.0, bz0, bz0 + 0.12); solid(M.conc, bx0, bx0 + 0.12, y0 - 0.22, y0 + 1.0, bz0, -d / 2); solid(M.conc, bx1 - 0.12, bx1, y0 - 0.22, y0 + 1.0, bz0, -d / 2); }
    // eşyalar ve ganimet noktaları
    furnish(k, fy0, y1);
  }
  // çatı: döşeme, korkuluk (hasarlı yerlerde eksik), merdiven boşluğu çevresi
  if (kiremit) { // beşik çatı: iki eğimli yüzey (üstüne inilebilir), kalkan duvarları, saçak
    const X = w >= d, a = (X ? w : d) / 2, b = (X ? d : w) / 2, sc = 0.5, eg = CR / b, dusuk = roof - sc * eg, P = (u, y, v) => X ? [u, y, v] : [v, y, u];
    vis(M.ceil, -w / 2 + 0.02, w / 2 - 0.02, roof - 0.2, roof - 0.02, -d / 2 + 0.02, d / 2 - 0.02, 3);
    const yuz = (m, dizi, uvO, renk) => { if (o.kabuk) return; const g = new THREE.BufferGeometry(), p = [], u = [], idx = []; for (const q of dizi) { const i0 = p.length / 3; q.forEach(v => { p.push(...v[0]); u.push(...v[1].map(t => t / uvO)); }); for (let i = 2; i < q.length; i++) idx.push(i0, i0 + i - 1, i0 + i); } g.setAttribute('position', new THREE.Float32BufferAttribute(p, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(p.length, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(u, 2)); g.setIndex(idx); g.computeVertexNormals(); if (renk) { const n2 = p.length / 3, ca = new Float32Array(n2 * 3); for (let i = 0; i < n2; i++) ca.set([renk.r, renk.g, renk.b], i * 3); g.setAttribute('color', new THREE.BufferAttribute(ca, 3)); } let L = geo.get(m); if (!L) geo.set(m, L = []); L.push(g); };
    const ek = b + sc, LS = Math.hypot(ek, CR + sc * eg), U = a + sc, dis = [], ic2 = [], kal = [];
    for (const s2 of [-1, 1]) { const q = [[P(-U, dusuk, s2 * ek), [0, 0]], [P(U, dusuk, s2 * ek), [2 * U, 0]], [P(U, roof + CR, 0), [2 * U, LS]], [P(-U, roof + CR, 0), [0, LS]]]; if ((s2 > 0) !== X) q.reverse(); dis.push(q);
      const k2 = [[P(s2 * (a - 0.02), roof - 0.05, -b), [-b, 0]], [P(s2 * (a - 0.02), roof - 0.05, b), [b, 0]], [P(s2 * (a - 0.02), roof + CR - 0.02, 0), [0, CR]]]; if ((s2 > 0) === X) k2.reverse(); kal.push(k2); }
    yuz(M.cati, dis, 2.6); yuz(ext, kal, 5.2, tint);
    for (const s2 of [-1, 1]) { if (X) { vis(M.frame, -U, U, dusuk - 0.14, dusuk + 0.03, s2 * ek - 0.05, s2 * ek + 0.05, 1); } else vis(M.frame, s2 * ek - 0.05, s2 * ek + 0.05, dusuk - 0.14, dusuk + 0.03, -U, U, 1); }
    if (R() < 0.6) { const u = a * 0.5, v = b * 0.45, [cx, , cz2] = P(u, 0, v); vis(M.conc, cx - 0.35, cx + 0.35, roof + 0.4, roof + CR + 0.7, cz2 - 0.35, cz2 + 0.35, 2); } // baca
    const ramp2 = (x0, x1, z0, z1, eksen, ya, yb) => { const [A, B, E, F2] = wrect(x0, x1, z0, z1), p0 = W(eksen === 'x' ? x0 : (x0 + x1) / 2, eksen === 'x' ? (z0 + z1) / 2 : z0), p1 = W(eksen === 'x' ? x1 : (x0 + x1) / 2, eksen === 'x' ? (z0 + z1) / 2 : z1), dx = Math.abs(p1[0] - p0[0]) > Math.abs(p1[1] - p0[1]), ters = dx ? p1[0] < p0[0] : p1[1] < p0[1]; ramps.push({ x0: A, x1: B, z0: E, z1: F2, axis: dx ? 'x' : 'z', y0: ters ? yb : ya, y1: ters ? ya : yb }); };
    if (X) { ramp2(-w / 2, w / 2, -d / 2, 0, 'z', roof, roof + CR); ramp2(-w / 2, w / 2, 0, d / 2, 'z', roof + CR, roof); } else { ramp2(-w / 2, 0, -d / 2, d / 2, 'x', roof, roof + CR); ramp2(0, w / 2, -d / 2, d / 2, 'x', roof + CR, roof); }
    const [A, B, E, F2] = wrect(-w / 2, w / 2, -d / 2, d / 2); boxes.push({ x0: A, x1: B, z0: E, z1: F2, y0: roof - 0.2, h: roof - 0.01, mat: 'beton', ray: 1 }); for (const t of [0.25, 0.5, 0.75]) { const v = b * (1 - t), [q0, q1, q2, q3] = X ? wrect(-w / 2, w / 2, -v, v) : wrect(-v, v, -d / 2, d / 2); boxes.push({ x0: q0, x1: q1, z0: q2, z1: q3, y0: roof, h: roof + CR * t - 0.05, mat: 'beton', ray: 1 }); }
    const KR = { r: 0.47, g: 0.115, b: 0.045 }, ny = 0.86, nh = 0.5; for (const s2 of [-1, 1]) { const q = [P(-U, dusuk, s2 * ek), P(U, dusuk, s2 * ek), P(U, roof + CR, 0), P(-U, roof + CR, 0)]; if ((s2 > 0) !== X) q.reverse(); uzQ(q[0], q[1], q[2], q[3], X ? 0 : s2 * nh, ny, X ? s2 * nh : 0, KR); const k2 = [P(s2 * a, roof, -b), P(s2 * a, roof, b), P(s2 * a, roof + CR, 0)]; if ((s2 > 0) === X) k2.reverse(); uzQ(k2[0], k2[1], k2[2], k2[2], X ? s2 : 0, 0, X ? 0 : s2, tint); }
  } else {
  for (const [a, b, e, f] of [[-w / 2, sx0, -d / 2, d / 2], [sx0, w / 2, -d / 2, zs0], [sx0, w / 2, zs1, d / 2]]) { vis(M.ceil, a, b, roof - 0.22, roof - 0.03, e, f, 3); vis(M.conc, a, b, roof - 0.03, roof, e, f, 3); }
  floorAt(-w / 2, sx0, -d / 2, d / 2, roof); floorAt(sx0, w / 2, -d / 2, zs0, roof); floorAt(sx0, w / 2, zs1, d / 2, roof);
  const par = (x0, x1, z0, z1) => { if (R() < dmg * 0.45) return; solid(M.conc, x0, x1, roof - 0.05, roof + 0.95, z0, z1); };
  for (let x = -w / 2; x < w / 2 - 0.01; x += 2) { const xb = Math.min(w / 2, x + 2); par(x, xb, -d / 2, -d / 2 + 0.2); par(x, xb, d / 2 - 0.2, d / 2); }
  for (let z = -d / 2 + 0.2; z < d / 2 - 0.21; z += 2) { const zb = Math.min(d / 2 - 0.2, z + 2); par(-w / 2, -w / 2 + 0.2, z, zb); par(w / 2 - 0.2, w / 2, z, zb); }
  solid(M.metal, sx0 - 0.08, sx0, roof - 0.05, roof + 1.0, zs0, zs1); solid(M.metal, sx0, sx1, roof - 0.05, roof + 1.0, zs0 - 0.08, zs0);
  if (R() < 0.5) solid(M.metal, -w / 2 + 1, -w / 2 + 2.2, roof, roof + 1.2, -d / 2 + 1, -d / 2 + 2.4); } // su deposu
  // dışarıda moloz
  for (let i = 0, cnt = Math.round(dmg * 6); i < cnt; i++) { const sd = R() < 0.5 ? -1 : 1, along = R() < 0.5, sz = rr(0.35, 0.8), p = rr(-0.4, 0.4); const lx = along ? p * w : sd * (w / 2 + sz + 0.03), lz = along ? sd * (d / 2 + sz * 0.8 + 0.03) : p * d; /* yalnız sokak cephesi: yan ve arkada komşu ev var */ if (along && sd < 0 && Math.abs(lx - xd) > 1.6 + sz) solid(M.conc, lx - sz, lx + sz, 0, sz * 0.7, lz - sz * 0.8, lz + sz * 0.8); }

  function furnish(k, fy, ceil) {
    const rooms = KOR ? Array.from({ length: KN * 2 }, (_, i) => { const a = ix0 + KW * (i >> 1) + TI, b = a + KW - TI * 2; return i & 1 ? [a, b, KH + TI, iz1] : [a, b, iz0, -KH - TI]; }) : [[ix0, xm - TI / 2, iz0, zm - TI / 2], [ix0, xm - TI / 2, zm + TI / 2, iz1], [xm + TI / 2, sx0 - 0.15, iz0, iz1]];
    const keep = [[xd - 0.8, ix1, iz0, iz0 + 1.7], [sx0 - 1.0, ix1, iz0, iz1], [xm - 1.1, xm + 1.1, iz0, iz0 + 2.6], [(ix0 + xm) / 2 - 1, (ix0 + xm) / 2 + 1, zm - 1.1, zm + 1.1], [sx0 - 1.2, ix1, zs0 - 1.8, iz1]];
    if (k === 0) keep.push([xd - 1.3, xd + 1.3, iz0, iz0 + 2.2]); if (balc != null && k > 0) keep.push([balc - 1, balc + 1, iz0, iz0 + 1.6]);
    if (KOR) for (let i = 0; i < KN; i++) keep.push([kap(i) - 0.8, kap(i) + 0.8, -KH - 1.3, KH + 1.3]);
    const placed = [], over = (a, b, m = 0) => a[0] < b[1] + m && a[1] > b[0] - m && a[2] < b[3] + m && a[3] > b[2] - m;
    const kinds = style === 'hastane' ? ['yatak', 'yatak', 'dolap', 'yatak', 'raf', 'sandik'] : style === 'okul' ? ['masa', 'masa', 'tezgah', 'dolap', 'raf'] : style === 'dukkan' && k === 0 ? ['raf', 'raf', 'tezgah', 'sandik', 'sandik'] : (mob ? ['masa', 'yatak', 'kanepe', 'dolap', 'sandik', 'kanepe', 'sandik', 'dolap'] : ['masa', 'yatak', 'kanepe', 'dolap', 'sandik', 'masa', 'sandik']);
    for (const rm of rooms) { if (rm[1] - rm[0] < 1.4 || rm[3] - rm[2] < 1.4) continue;
      let got = 0; for (let t = 0; t < 14 && got < (KOR ? 3 : mob ? 2 : 3); t++) { const kind = kinds[Math.floor(R() * kinds.length)];
        const [fw, fd] = (mob ? { masa: [1.7, 1.05], yatak: [2.0, 0.95], kanepe: [1.85, 0.85], dolap: [1.3, 0.62], sandik: [0.8, 0.8], raf: [1.0, 0.5], tezgah: [1.9, 0.9] } : { masa: [1.2, 0.8], yatak: [2.0, 1.4], kanepe: [2.0, 0.9], dolap: [1.0, 0.5], sandik: [0.8, 0.8], raf: [1.8, 0.5], tezgah: [2.0, 0.7] })[kind];
        const side = Math.floor(R() * 4), alongX = side < 2; const lw = alongX ? fw : fd, ld = alongX ? fd : fw;
        let x0, z0; if (alongX) { x0 = rr(rm[0] + 0.05, rm[1] - lw - 0.05); z0 = side === 0 ? rm[2] + 0.05 : rm[3] - ld - 0.05; } else { z0 = rr(rm[2] + 0.05, rm[3] - ld - 0.05); x0 = side === 2 ? rm[0] + 0.05 : rm[1] - lw - 0.05; }
        const bx = [x0, x0 + lw, z0, z0 + ld]; if (bx[0] < rm[0] || bx[1] > rm[1] || bx[2] < rm[2] || bx[3] > rm[3]) continue; if (keep.some(q => over(bx, q)) || placed.some(q => over(bx, q, 0.5))) continue;
        placed.push(bx); got++; piece(kind, bx, fy, alongX, side); }
      const cx = (rm[0] + rm[1]) / 2, cz = (rm[2] + rm[3]) / 2; if (!placed.some(q => over([cx - 0.4, cx + 0.4, cz - 0.4, cz + 0.4], q))) spawn.push(pt(cx, fy, cz)); }
  }
  function piece(kind, [x0, x1, z0, z1], y, alongX, side) {
    const H = { masa: 0.76, yatak: 0.55, kanepe: 0.85, dolap: mob ? 1.25 : 1.9, sandik: 0.8, raf: 1.9, tezgah: mob ? 0.78 : 1.0 }[kind];
    col(x0, x1, y, y + H, z0, z1, kind === 'raf' ? 'metal' : 'tahta');
    if (mob && kind !== 'sandik') { const [wx, wz] = W((x0 + x1) / 2, (z0 + z1) / 2); mob.push({ kind, x: wx, z: wz, y, uzun: Math.max(x1 - x0, z1 - z0), kisa: Math.min(x1 - x0, z1 - z0), arka: yaw + [0, Math.PI, Math.PI / 2, -Math.PI / 2][side], n: Math.floor(R() * 97) }); return; }
    if (kind === 'masa') { vis(M.wood, x0, x1, y + 0.7, y + 0.76, z0, z1, 1); for (const [a, b] of [[x0, z0], [x1 - 0.06, z0], [x0, z1 - 0.06], [x1 - 0.06, z1 - 0.06]]) vis(M.frame, a, a + 0.06, y, y + 0.7, b, b + 0.06, 1); }
    else if (kind === 'yatak') { vis(M.frame, x0, x1, y, y + 0.32, z0, z1, 1); vis(M.fab, x0 + 0.04, x1 - 0.04, y + 0.32, y + 0.55, z0 + 0.04, z1 - 0.04, 1); }
    else if (kind === 'kanepe') { const m = R() < 0.5 ? M.fab : M.red; vis(m, x0, x1, y, y + 0.45, z0, z1, 1); if (alongX) vis(m, x0, x1, y + 0.45, y + 0.85, z0, z0 + 0.22, 1); else vis(m, x0, x0 + 0.22, y + 0.45, y + 0.85, z0, z1, 1); }
    else if (kind === 'sandik') vis(M.crate, x0, x1, y, y + H, z0, z1, 0.8);
    else if (kind === 'raf') { for (let i = 0; i < 4; i++) vis(M.metal, x0, x1, y + 0.1 + i * 0.58, y + 0.14 + i * 0.58, z0, z1, 1); vis(M.metal, x0, x0 + 0.05, y, y + H, z0, z1, 1); vis(M.metal, x1 - 0.05, x1, y, y + H, z0, z1, 1); }
    else vis(M.wood, x0, x1, y, y + H, z0, z1, 1.2);
  }

  { const hh = kiremit ? roof : roof + 0.9; uzD('x', -d / 2, -w / 2, w / 2, 0, hh, -1, tint); uzD('x', d / 2, -w / 2, w / 2, 0, hh, 1, tint); uzD('z', -w / 2, -d / 2, d / 2, 0, hh, -1, tint); uzD('z', w / 2, -d / 2, d / 2, 0, hh, 1, tint);
    if (!kiremit) uzQ([-w / 2, hh, -d / 2], [-w / 2, hh, d / 2], [w / 2, hh, d / 2], [w / 2, hh, -d / 2], 0, 1, 0, CATI); }
  const uzak = new THREE.BufferGeometry(); uzak.setAttribute('position', new THREE.Float32BufferAttribute(UZ.p, 3)); uzak.setAttribute('normal', new THREE.Float32BufferAttribute(UZ.n, 3)); uzak.setAttribute('uv', new THREE.Float32BufferAttribute(UZ.u, 2)); uzak.setAttribute('color', new THREE.Float32BufferAttribute(UZ.c, 3));
  // malzeme başına tek parça
  const group = new THREE.Group(); group.position.set(o.x, 0, o.z); group.rotation.y = yaw;
  for (const [m, list] of geo) { const g = mergeGeometries(list, false); for (const x of list) x.dispose(); const me = new THREE.Mesh(g, m); me.castShadow = true; me.receiveShadow = true; group.add(me); }
  const sxc = (sx0 + sx1) / 2, nav = { out: W(xd, -d / 2 - 1.3), inn: W(xd, iz0 + 0.9), cor: W(sxc, iz0 + 0.9), bot: W(sxc, zs0 - 0.7), top: W(sxc, zs1 + 0.6), sideTop: W(sx0 - 0.7, zs1 + 0.6), sideBot: W(sx0 - 0.7, zs0 - 0.7), wallIn: W(xd + 1.6, iz0 + 0.6), wallOut: W(xd + 1.6, -d / 2 - 2.5) };
  return { group, uzak, boxes, floors, ramps, doors, spawn, nav, footprint: wrect(-w / 2, w / 2, -d / 2, d / 2), height: roof };
}
