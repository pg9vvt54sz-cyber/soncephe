p='site/game.js'; s=open(p).read()
def R(old,new,c=1):
    global s
    n=s.count(old); assert n==c, (n, old[:100]); s=s.replace(old,new)
# yürünebilir yüzeyler (kat döşemeleri, merdiven rampaları)
R("function pushBox(b) {","""const fgrid = new Map();
function pushFloor(f) { for (let gx = Math.floor(f.x0 / BG); gx <= Math.floor(f.x1 / BG); gx++) for (let gz = Math.floor(f.z0 / BG); gz <= Math.floor(f.z1 / BG); gz++) { const k = gx * 1000 + gz; let a = fgrid.get(k); if (!a) fgrid.set(k, a = []); a.push(f); } }
function groundAt(x, z, y) { // ayağın altındaki en yüksek yüzey (0,45 m basamak)
  let g = 0; const a = fgrid.get(Math.floor(x / BG) * 1000 + Math.floor(z / BG)); if (!a) return 0;
  for (const f of a) { if (x < f.x0 || x > f.x1 || z < f.z0 || z > f.z1) continue; const top = f.axis ? f.y0 + (f.y1 - f.y0) * clamp(f.axis === 'x' ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0), 0, 1) : f.y; if (top <= y + 0.45 && top > g) g = top; }
  return g; }
function pushBox(b) {""")
# çarpışma: yalnız ışın için olan kutular (döşemeler) itmez
R("  for (const b of boxesNear(p.x, p.z, r)) { if (yMin > b.h - 0.3 || (b.y0 != null && yMin + 1.6 < b.y0)) continue;",
  "  for (const b of boxesNear(p.x, p.z, r)) { if (b.ray || yMin > b.h - 0.3 || (b.y0 != null && yMin + 1.6 < b.y0)) continue;")
# oyuncu: zemin yüksekliği, merdiven çıkma, kenardan düşme
R("  p.vel.y -= 14 * dt; p.pos.y += p.vel.y * dt; if (p.pos.y <= 0) { p.pos.y = 0; p.vel.y = 0; p.onGround = true; }",
  "  { const gh = groundAt(p.pos.x, p.pos.z, p.pos.y); p.vel.y -= 14 * dt; p.pos.y += p.vel.y * dt; if (p.pos.y <= gh || (p.onGround && p.vel.y <= 0 && p.pos.y - gh < 0.45)) { if (p.vel.y < -11) p.hurt?.(Math.min(60, (-p.vel.y - 11) * 9)); p.pos.y = gh; p.vel.y = 0; p.onGround = true; } else p.onGround = false; }")
R("    if (p.pos.y <= 0) { p.pos.y = 0; p.state = 'ground'; p.chute = false; chuteMesh.visible = false; $('bChute').style.display = 'none'; collide(p.pos, 0.6);",
  "    const lg = groundAt(p.pos.x, p.pos.z, p.pos.y); if (p.pos.y <= lg) { p.pos.y = lg; p.state = 'ground'; p.chute = false; chuteMesh.visible = false; $('bChute').style.display = 'none'; collide(p.pos, 0.6, lg);")
# ganimet yükseklik alabilir
R("function spawnLoot(kind, x, z) {","function spawnLoot(kind, x, z, y = 0) {")
R("m.position.set(x, 0.2, z); m.castShadow = true; scene.add(m); loot.push({ m, kind }); }","m.position.set(x, y + 0.2, z); m.castShadow = true; scene.add(m); loot.push({ m, kind }); }")
R("function dropLoot(p) { if (Math.random() < 0.7) spawnLoot(Math.random() < 0.5 ? 'ammo' : 'med', p.x + rand(-0.6, 0.6), p.z + rand(-0.6, 0.6)); }",
  "function dropLoot(p) { if (Math.random() < 0.7) spawnLoot(Math.random() < 0.5 ? 'ammo' : 'med', p.x + rand(-0.6, 0.6), p.z + rand(-0.6, 0.6), p.y || 0); }")
open(p,'w').write(s); print('ok')
