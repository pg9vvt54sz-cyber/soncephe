p='site/game.js'; s=open(p).read()
def R(old,new,c=1):
    global s
    n=s.count(old); assert n==c, (n, old[:100]); s=s.replace(old,new)

# ---------- karakterler belirgin: kenar ışığı (düşman kırmızımsı, asker açık), lobide kapalı
R("class Rig {\n  constructor(name, clipSet) {\n    this.root = normalized(name);",
"""const RIMK = { value: 0 };
function rimify(name) { const A = ASSETS[name]; if (!A || A._rim) return; A._rim = true; const col = name === 'Tererist' ? 0xff5a36 : name === 'Zombi' ? 0x9cff6a : 0xfff1dc, st = name === 'Tererist' ? 0.7 : name === 'Zombi' ? 0.45 : 0.32;
  A.scene.traverse(o => { if (!o.isMesh) return; for (const m of Array.isArray(o.material) ? o.material : [o.material]) { if (!m || m._rim) continue; m._rim = 1;
    m.onBeforeCompile = sh => { sh.uniforms.rimC = { value: new THREE.Color(col) }; sh.uniforms.rimK = RIMK; sh.fragmentShader = 'uniform vec3 rimC; uniform float rimK;\\n' + sh.fragmentShader.replace('#include <emissivemap_fragment>', `#include <emissivemap_fragment>
      { float rr = 1.0 - clamp(dot(normal, normalize(vViewPosition)), 0.0, 1.0); totalEmissiveRadiance += rimC * (rimK * ${st.toFixed(2)}) * pow(rr, 2.2); }`); };
    m.customProgramCacheKey = () => 'rim' + name; m.needsUpdate = true; } }); }
class Rig {
  constructor(name, clipSet) {
    rimify(name); this.root = normalized(name);""")
R("function showScr(id) { for (const s of ['load', 'lobby', 'hud']) $(s).classList.toggle('on', s === id);",
  "function showScr(id) { RIMK.value = id === 'hud' ? 1 : 0; for (const s of ['load', 'lobby', 'hud']) $(s).classList.toggle('on', s === id);")

# ---------- gün ışığı: kahverengi sis yerine açık mavi pus, zemin daha yeşil (binalar öne çıkar)
R("skyU.bot.value.copy(C(0x0d0f14)).lerp(C(0x7a705f), day);","skyU.bot.value.copy(C(0x0d0f14)).lerp(C(0xa9b9c6), day);")
R("const fogC = C(0x0c0f16).lerp(C(0xa49076), day).lerp(C(0xc07a48), dusk * 0.6);","const fogC = C(0x0c0f16).lerp(C(0xb4c2cc), day).lerp(C(0xc98a5a), dusk * 0.5);")
R("noiseFill(g, w, h, '#5b5446', 60, 9000); for (let i = 0; i < 40; i++) { g.fillStyle = `rgba(${40 + Math.random() * 30},${45 + Math.random() * 25},30,0.35)`;",
  "noiseFill(g, w, h, '#58663f', 60, 9000); for (let i = 0; i < 40; i++) { g.fillStyle = `rgba(${45 + Math.random() * 30},${70 + Math.random() * 35},35,0.4)`;")

# ---------- ateş yönü göstergesi (nişangâh çevresinde) + bot mermi izi daha uzaktan görünür
R("if (shooter === player || origin.distanceTo(camera.position) < 90) tracer(tracerFrom || origin, end);","if (shooter === player || origin.distanceTo(camera.position) < 170) tracer(tracerFrom || origin, end);")
R("  updateCamera(dt); updateListener(); updateRain(dt);","  updateCamera(dt); updateListener(); updateRain(dt); updateShotRing();")
R("function toggleMap() {","""const SHOTR = []; function updateShotRing() { const el = $('shotRing'); if (!el || !player) return; if (!SHOTR.length) for (let i = 0; i < 6; i++) { const e = document.createElement('i'); el.append(e); SHOTR.push(e); }
  const now = performance.now(), p = player.pos, fx = -Math.sin(player.yaw), fz = -Math.cos(player.yaw), rx = Math.cos(player.yaw), rz = -Math.sin(player.yaw); let k = 0;
  if (state === 'game' && player.alive) for (const b of units.bots) { if (k >= 6) break; const age = now - (b.lastShot || -1e9); if (!b.alive || age > 1600) continue; const dx = b.pos.x - p.x, dz = b.pos.z - p.z, d = Math.hypot(dx, dz); if (d > 190 || d < 2) continue;
    const a = Math.atan2(dx * rx + dz * rz, dx * fx + dz * fz), e = SHOTR[k++]; e.style.transform = `rotate(${a}rad) translateY(-${d < 40 ? 92 : 110}px)`; e.style.opacity = (1 - age / 1600) * (d < 60 ? 1 : 0.75); e.className = d < 60 ? 'near' : ''; }
  for (; k < SHOTR.length; k++) SHOTR[k].style.opacity = 0; }
function toggleMap() {""")

# ---------- harita: renkli, önceden çizilmiş katman
R("function park(x, z) {","const PARKS = []; let mapCv = null;\nfunction park(x, z) { PARKS.push([x, z]);")
R("""  g.save(); g.fillStyle = '#4a4538'; g.fillRect(0, 0, W, W); g.translate(W / 2, W / 2); if (rotate) g.rotate(player.yaw);
  const tx = x => (x - (rotate ? p.x : 0)) * s, tz = z => (z - (rotate ? p.z : 0)) * s;""",
"""  if (!mapCv) buildMapCanvas();
  g.save(); g.fillStyle = '#58744a'; g.fillRect(0, 0, W, W); g.translate(W / 2, W / 2); if (rotate) g.rotate(player.yaw);
  const tx = x => (x - (rotate ? p.x : 0)) * s, tz = z => (z - (rotate ? p.z : 0)) * s;
  g.imageSmoothingEnabled = true; g.drawImage(mapCv, tx(-HALF), tz(-HALF), WORLD * s, WORLD * s);
  if (false) {""")
R("""  g.fillStyle = '#3d7f3d'; for (const v of vehicles) g.fillRect(tx(v.pos.x) - 3, tz(v.pos.z) - 3, 6, 6);""",
  """  }
  g.fillStyle = '#2f8bff'; g.strokeStyle = '#fff'; g.lineWidth = 1; for (const v of vehicles) { g.fillRect(tx(v.pos.x) - 3.5, tz(v.pos.z) - 3.5, 7, 7); g.strokeRect(tx(v.pos.x) - 3.5, tz(v.pos.z) - 3.5, 7, 7); }""")
R("  const now = performance.now(); g.fillStyle = '#ff4a3a'; for (const b of units.bots) if (b.alive && (now - (b.lastShot || 0) < 1500 || !rotate && false)) g.fillRect(tx(b.pos.x) - 3, tz(b.pos.z) - 3, 6, 6);",
  "  const now = performance.now(); for (const b of units.bots) { const age = now - (b.lastShot || -1e9); if (!b.alive || age > 2200) continue; const X = tx(b.pos.x), Z = tz(b.pos.z); g.fillStyle = '#ff2a1a'; g.strokeStyle = 'rgba(255,60,40,' + (1 - age / 2200) + ')'; g.lineWidth = 2; g.beginPath(); g.arc(X, Z, 4, 0, 7); g.fill(); g.beginPath(); g.arc(X, Z, 6 + age / 160, 0, 7); g.stroke(); }")
R("function toggleMap() {","""function buildMapCanvas() { // statik harita katmanı: bir kez çizilir
  const N = 1536, k = N / WORLD, c = document.createElement('canvas'); c.width = c.height = N; const g = c.getContext('2d'); const X = x => (x + HALF) * k;
  g.fillStyle = '#6b9350'; g.fillRect(0, 0, N, N); for (let i = 0; i < 2600; i++) { g.fillStyle = Math.random() < 0.5 ? 'rgba(40,80,30,.18)' : 'rgba(160,190,110,.14)'; const r = 2 + Math.random() * 9; g.beginPath(); g.arc(Math.random() * N, Math.random() * N, r, 0, 7); g.fill(); }
  g.fillStyle = '#3f8a3c'; for (const [x, z] of PARKS) { g.beginPath(); g.ellipse(X(x), X(z), 44 * k, 44 * k, 0, 0, 7); g.fill(); g.fillStyle = '#2f7230'; for (let i = 0; i < 26; i++) { g.beginPath(); g.arc(X(x + rand(-38, 38)), X(z + rand(-38, 38)), 2.6 * k, 0, 7); g.fill(); } g.fillStyle = '#3f8a3c'; }
  g.fillStyle = '#a7a59c'; for (const x of roadsX) g.fillRect(X(x - 10), 0, 20 * k, N); for (const z of roadsZ) g.fillRect(0, X(z - 10), N, 20 * k);
  g.fillStyle = '#34373c'; for (const x of roadsX) g.fillRect(X(x - 7), 0, 14 * k, N); for (const z of roadsZ) g.fillRect(0, X(z - 7), N, 14 * k);
  g.strokeStyle = '#f2c94c'; g.lineWidth = Math.max(1, 0.35 * k * 2); g.setLineDash([5 * k, 5 * k]); for (const x of roadsX) { g.beginPath(); g.moveTo(X(x), 0); g.lineTo(X(x), N); g.stroke(); } for (const z of roadsZ) { g.beginPath(); g.moveTo(0, X(z)); g.lineTo(N, X(z)); g.stroke(); } g.setLineDash([]);
  const big = boxes.filter(b => b.h > 3 && b.mat !== 'metal'), met = boxes.filter(b => b.mat === 'metal'), low = boxes.filter(b => b.h <= 3 && b.mat !== 'metal');
  g.fillStyle = '#5a2a12'; for (const b of big) g.fillRect(X(b.x0) - 1.5, X(b.z0) - 1.5, (b.x1 - b.x0) * k + 3, (b.z1 - b.z0) * k + 3);
  g.fillStyle = '#e0874a'; for (const b of big) g.fillRect(X(b.x0), X(b.z0), (b.x1 - b.x0) * k, (b.z1 - b.z0) * k);
  g.fillStyle = 'rgba(255,220,170,.35)'; for (const b of big) g.fillRect(X(b.x0), X(b.z0), (b.x1 - b.x0) * k, Math.min(2, (b.z1 - b.z0) * k));
  g.fillStyle = '#2b3036'; for (const b of met) g.fillRect(X(b.x0) - 1, X(b.z0) - 1, (b.x1 - b.x0) * k + 2, (b.z1 - b.z0) * k + 2); g.fillStyle = '#9fb0bf'; for (const b of met) g.fillRect(X(b.x0), X(b.z0), (b.x1 - b.x0) * k, (b.z1 - b.z0) * k);
  g.fillStyle = '#cfc8b6'; for (const b of low) g.fillRect(X(b.x0), X(b.z0), Math.max(1, (b.x1 - b.x0) * k), Math.max(1, (b.z1 - b.z0) * k));
  mapCv = c; }
function toggleMap() {""")
R("function buildWorld() {","function buildWorld() { mapCv = null;") if "function buildWorld() {" in s else None

# ---------- çarpışma: model tabanından gerçek taban alanı, döndürülmüş modeller parça parça
R("""  list.forEach(([x, z, yaw], i) => {
    const c = Math.abs(Math.cos(yaw)), s = Math.abs(Math.sin(yaw)), hx = (sz.x * c + sz.z * s) / 2 * 0.82, hz = (sz.x * s + sz.z * c) / 2 * 0.82;
    pushBox({ x0: x - hx, x1: x + hx, z0: z - hz, z1: z + hz, h: sz.y, mat: name.includes('Enkaz') || name.includes('Araba') || name.includes('Helikopter') ? 'metal' : 'beton' });
  });""",
"""  const mat = /Enkaz|Araba|Helikopter|Ucak|Kamyon|Tank/.test(name) ? 'metal' : 'beton', rects = footprint(name, mesh, local);
  for (const [x, z, yaw] of list) placeRects(rects, x, z, yaw, sz.y, mat);""")
R("function instanced(name, list) {","""const FP = {};
function footprint(name, mesh, M) { // modelin 0,25–2 m yükseklikteki gerçek taban alanı → dikdörtgenler (0,5 m ızgara)
  if (FP[name]) return FP[name]; const C = 0.5, P = mesh.geometry.attributes.position, I = mesh.geometry.index, n = I ? I.count : P.count, a = new V3(), b = new V3(), c = new V3(), q = new V3();
  mesh.geometry.computeBoundingBox(); const bb = mesh.geometry.boundingBox.clone().applyMatrix4(M); const x0 = bb.min.x - C, z0 = bb.min.z - C, W = Math.ceil((bb.max.x - x0) / C) + 2, H = Math.ceil((bb.max.z - z0) / C) + 2;
  if (W * H > 400000) return FP[name] = [[(bb.min.x + bb.max.x) / 2, (bb.min.z + bb.max.z) / 2, (bb.max.x - bb.min.x) / 2 * 0.85, (bb.max.z - bb.min.z) / 2 * 0.85]];
  const occ = new Uint8Array(W * H); const mark = v => { if (v.y < 0.25 || v.y > 2.0) return; const i = Math.floor((v.x - x0) / C), j = Math.floor((v.z - z0) / C); if (i >= 0 && j >= 0 && i < W && j < H) occ[j * W + i] = 1; };
  for (let t = 0; t + 2 < n; t += 3) { a.fromBufferAttribute(P, I ? I.getX(t) : t).applyMatrix4(M); b.fromBufferAttribute(P, I ? I.getX(t + 1) : t + 1).applyMatrix4(M); c.fromBufferAttribute(P, I ? I.getX(t + 2) : t + 2).applyMatrix4(M);
    if (Math.max(a.y, b.y, c.y) < 0.25 || Math.min(a.y, b.y, c.y) > 2.0) continue; const m = Math.min(24, Math.ceil(Math.max(a.distanceTo(b), b.distanceTo(c), c.distanceTo(a)) / 0.35));
    for (let u = 0; u <= m; u++) for (let v = 0; u + v <= m; v++) { q.copy(a).multiplyScalar(1 - (u + v) / m).addScaledVector(b, u / m).addScaledVector(c, v / m); mark(q); } }
  const ext = new Uint8Array(W * H), st = []; for (let i = 0; i < W; i++) { st.push(i, (H - 1) * W + i); } for (let j = 0; j < H; j++) st.push(j * W, j * W + W - 1);
  while (st.length) { const k = st.pop(); if (ext[k] || occ[k]) continue; ext[k] = 1; const i = k % W, j = (k / W) | 0; if (i > 0) st.push(k - 1); if (i < W - 1) st.push(k + 1); if (j > 0) st.push(k - W); if (j < H - 1) st.push(k + W); }
  const used = new Uint8Array(W * H), out = []; const solid = k => !ext[k] && !used[k];
  for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { if (!solid(j * W + i)) continue; let w = 1; while (i + w < W && solid(j * W + i + w)) w++; let h = 1; for (;;) { if (j + h >= H) break; let ok = true; for (let t = 0; t < w; t++) if (!solid((j + h) * W + i + t)) { ok = false; break; } if (!ok) break; h++; }
    for (let jj = 0; jj < h; jj++) for (let t = 0; t < w; t++) used[(j + jj) * W + i + t] = 1; out.push([x0 + (i + w / 2) * C, z0 + (j + h / 2) * C, w * C / 2, h * C / 2]); }
  return FP[name] = out.length ? out : [[(bb.min.x + bb.max.x) / 2, (bb.min.z + bb.max.z) / 2, (bb.max.x - bb.min.x) / 2 * 0.85, (bb.max.z - bb.min.z) / 2 * 0.85]]; }
function placeRects(rects, x, z, yaw, h, mat) { const c = Math.cos(yaw), s = Math.sin(yaw), q90 = Math.abs(Math.sin(2 * yaw)) < 0.04;
  for (const [lx, lz, hx, hz] of rects) { // nesne yerelinden dünyaya: (x,z) + R(yaw)·(lx,lz)
    const nx = q90 ? 1 : Math.max(1, Math.ceil(hx * 2 / 1.0)), nz = q90 ? 1 : Math.max(1, Math.ceil(hz * 2 / 1.0)), px = hx / nx, pz = hz / nz;
    for (let i = 0; i < nx; i++) for (let j = 0; j < nz; j++) { const ux = lx - hx + px * (2 * i + 1), uz = lz - hz + pz * (2 * j + 1); const wx = x + ux * c + uz * s, wz = z - ux * s + uz * c;
      const ex = px * Math.abs(c) + pz * Math.abs(s), ez = px * Math.abs(s) + pz * Math.abs(c), sh = q90 ? 1 : 0.86; pushBox({ x0: wx - ex * sh, x1: wx + ex * sh, z0: wz - ez * sh, z1: wz + ez * sh, h, mat }); } } }
function instanced(name, list) {""")
# taşlar: 0,85 m üstü taşlar katı
R("if (s > 1.6) pushBox({ x0: r.position.x - s * 0.7, x1: r.position.x + s * 0.7, z0: r.position.z - s * 0.7, z1: r.position.z + s * 0.7, h: s, mat: 'beton' });",
  "if (s > 0.85) pushBox({ x0: r.position.x - s * 0.66, x1: r.position.x + s * 0.66, z0: r.position.z - s * 0.66, z1: r.position.z + s * 0.66, h: s * 0.9, mat: 'beton' });")
# araçlar katı (döndürülmüş kutu)
R("function collide(p, r, yMin = 0) { // dairesel itme\n  for (const b of boxesNear(p.x, p.z, r)) { if (yMin > b.h - 0.3) continue;",
"""function collide(p, r, yMin = 0, skip = null) { // dairesel itme
  for (const v of vehicles) { if (v === skip || !v.root.parent || !v.hx) continue; const dx = p.x - v.pos.x, dz = p.z - v.pos.z; if (dx * dx + dz * dz > (v.len * 0.6 + r + 1) ** 2 || yMin > v.hgt - 0.3) continue;
    const co = Math.cos(v.yaw), si = Math.sin(v.yaw); let lx = dx * co - dz * si, lz = dx * si + dz * co; const cx = clamp(lx, -v.hx, v.hx), cz = clamp(lz, -v.hz, v.hz), ex = lx - cx, ez = lz - cz, d2 = ex * ex + ez * ez; if (d2 >= r * r) continue;
    if (d2 > 1e-6) { const d = Math.sqrt(d2); lx = cx + ex / d * r; lz = cz + ez / d * r; } else { const pxx = v.hx - Math.abs(lx), pzz = v.hz - Math.abs(lz); if (pxx < pzz) lx = Math.sign(lx || 1) * (v.hx + r); else lz = Math.sign(lz || 1) * (v.hz + r); }
    p.x = v.pos.x + lx * co + lz * si; p.z = v.pos.z - lx * si + lz * co; }
  for (const b of boxesNear(p.x, p.z, r)) { if (yMin > b.h - 0.3 || (b.y0 != null && yMin + 1.6 < b.y0)) continue;""")
R("    this.lengthAxisZ = s.z >= s.x; }","    this.lengthAxisZ = s.z >= s.x; this.hx = s.x / 2 * 0.92; this.hz = s.z / 2 * 0.92; this.hgt = s.y; }")
R("const test = np.clone(); collide(test, v.wid * 0.55);","const test = np.clone(); collide(test, v.wid * 0.55, 0, v);")

# ---------- ışın testi: tüm kutular yerine ızgarada yürür (hızlı, binlerce kutu)
R("""function rayBoxes(o, d, maxT) { // ilk engel mesafesi
  let best = maxT, hitB = null;
  for (const b of boxes) { let t0 = 0, t1 = best;
    for (const [oo, dd, lo, hi] of [[o.x, d.x, b.x0, b.x1], [o.z, d.z, b.z0, b.z1], [o.y, d.y, -1, b.h]]) {""",
"""let _rs = 0;
function rayBoxes(o, d, maxT) { // ilk engel mesafesi (ızgara hücreleri boyunca)
  let best = maxT, hitB = null; const st = ++_rs;
  let gx = Math.floor(o.x / BG), gz = Math.floor(o.z / BG); const sx = d.x > 0 ? 1 : -1, sz = d.z > 0 ? 1 : -1, adx = Math.abs(d.x), adz = Math.abs(d.z);
  const tdx = adx > 1e-9 ? BG / adx : Infinity, tdz = adz > 1e-9 ? BG / adz : Infinity; let tmx = adx > 1e-9 ? (sx > 0 ? (gx + 1) * BG - o.x : o.x - gx * BG) / adx : Infinity, tmz = adz > 1e-9 ? (sz > 0 ? (gz + 1) * BG - o.z : o.z - gz * BG) / adz : Infinity, tc = 0;
  for (let it = 0; it < 64 && tc <= best; it++) { const cell = bgrid.get(gx * 1000 + gz);
  if (cell) for (const b of cell) { if (b._rs === st) continue; b._rs = st; let t0 = 0, t1 = best;
    for (const [oo, dd, lo, hi] of [[o.x, d.x, b.x0, b.x1], [o.z, d.z, b.z0, b.z1], [o.y, d.y, b.y0 ?? -1, b.h]]) {""")
R("""    if (t0 <= t1 && t0 < best) { best = t0; hitB = b; } }
  if (d.y < 0) {""","""    if (t0 <= t1 && t0 < best) { best = t0; hitB = b; } }
  if (tmx < tmz) { tc = tmx; tmx += tdx; gx += sx; } else { tc = tmz; tmz += tdz; gz += sz; } }
  if (d.y < 0) {""")

# ---------- birinci şahıs: kamera duvara girmez, eğilirken duvar arkası görünmez
R("if ((player.fpp || ads) && target === player && player.state === 'ground') { camera.position.copy(p).add(new V3(0, eyeH + 0.05, 0)).add(new V3(0, 0, -0.32).applyQuaternion(q));",
  "if ((player.fpp || ads) && target === player && player.state === 'ground') { camera.position.copy(p).add(new V3(0, eyeH + 0.05, 0)); { const fw = new V3(0, 0, -1).applyQuaternion(q); const hz = fw.clone().setY(0); const room = hz.lengthSq() > 1e-4 ? rayBoxes(camera.position, hz.normalize(), 0.9).t : 0.9; camera.position.addScaledVector(fw, Math.max(0, Math.min(0.32, room - 0.2))); }")
R("function applyLean(q) { const l = player?.leanS || 0; if (Math.abs(l) < 0.01) return; camera.position.addScaledVector(new V3(1, 0, 0).applyQuaternion(q), l * 0.42);",
  "function applyLean(q) { const l = player?.leanS || 0; if (Math.abs(l) < 0.01) return; const sd = new V3(Math.sign(l), 0, 0).applyQuaternion(q).setY(0).normalize(); camera.position.addScaledVector(sd, Math.max(0, Math.min(Math.abs(l) * 0.42, rayBoxes(camera.position, sd, 0.8).t - 0.2)));")
open(p,'w').write(s); print('ok')
