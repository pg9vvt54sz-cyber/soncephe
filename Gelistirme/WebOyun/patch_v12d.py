p='site/game.js'; s=open(p).read()
def R(old,new,c=1):
    global s
    n=s.count(old); assert n==c, (n, old[:100]); s=s.replace(old,new)
R("import { RoomEnvironment } from 'three/addons/environments/RoomEnvironment.js';",
  "import { RoomEnvironment } from 'three/addons/environments/RoomEnvironment.js';\nimport { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';\nimport { buildHouse, makeMaterials } from './evler.js';")
# girilebilir evler: yuvaların çoğu, aynı bölgedekiler malzemeye göre birleştirilir (az çizim çağrısı)
R("function instanced(name, list) {","""const HOUSES = [], HLOOT = []; let HMAT = null, hSeed = 1; const hParts = new Map();
function addHouse(x, z) {
  HMAT ??= makeMaterials(); const r = Math.random(), style = r < 0.5 ? 'ev' : r < 0.8 ? 'apartman' : 'dukkan';
  const floors = style === 'apartman' ? 2 + (Math.random() < 0.5 ? 1 : 0) : style === 'ev' ? 1 + (Math.random() < 0.55 ? 1 : 0) : 1;
  const w = Math.round(rand(9, 15)), d = Math.round(rand(9, 13)), yaw = (Math.random() * 4 | 0) * Math.PI / 2;
  let H; try { H = buildHouse({ x, z, yaw, w, d, floors, style, seed: hSeed++, damage: rand(0.15, 0.75), mats: HMAT }); } catch (e) { console.warn('ev', e); return false; }
  for (const b of H.boxes) pushBox(b);
  for (const f of H.floors) { pushFloor(f); if (f.y > 0.3) pushBox({ x0: f.x0, x1: f.x1, z0: f.z0, z1: f.z1, y0: f.y - 0.22, h: f.y, mat: 'beton', ray: 1 }); }
  for (const rp of H.ramps) pushFloor(rp);
  const half = yaw % Math.PI ? [d / 2, w / 2] : [w / 2, d / 2]; HOUSES.push([x - half[0], z - half[1], x + half[0], z + half[1], floors]);
  for (const sp of H.spawn || []) HLOOT.push(sp);
  const key = Math.floor((x + HALF) / 230) * 100 + Math.floor((z + HALF) / 230); let ch = hParts.get(key); if (!ch) hParts.set(key, ch = new Map());
  H.group.updateMatrixWorld(true); H.group.traverse(o => { if (!o.isMesh) return; if (Array.isArray(o.material)) { const c = o.clone(); c.matrixAutoUpdate = false; c.matrix.copy(o.matrixWorld); worldGroup.add(c); return; }
    const g = o.geometry.clone().applyMatrix4(o.matrixWorld); let a = ch.get(o.material); if (!a) ch.set(o.material, a = []); a.push(g); });
  return true; }
function flushHouses() { let calls = 0;
  for (const ch of hParts.values()) for (const [m, list] of ch) { let geo = null; try { geo = list.length > 1 ? mergeGeometries(list, false) : list[0]; } catch {}
    const add = g => { const me = new THREE.Mesh(g, m); me.castShadow = !m.transparent; me.receiveShadow = true; me.matrixAutoUpdate = false; worldGroup.add(me); calls++; };
    if (geo) { add(geo); if (list.length > 1) for (const g of list) g.dispose(); } else for (const g of list) add(g); }
  hParts.clear(); return calls; }
function instanced(name, list) {""")
R("    for (const [ox, oz] of slots) { if (Math.random() < 0.12) { rubble(cx + ox, cz + oz); continue; } const n = bTypes[Math.random() * bTypes.length | 0];",
  "    for (const [ox, oz] of slots) { if (Math.random() < 0.1) { rubble(cx + ox, cz + oz); continue; } if (Math.random() < 0.62 && addHouse(cx + ox + rand(-3, 3), cz + oz + rand(-3, 3))) continue; const n = bTypes[Math.random() * bTypes.length | 0];")
R("  for (const n in place) instanced(n, place[n]);","  for (const n in place) instanced(n, place[n]);\n  window.__evCagri = flushHouses();")
# harita: evler turuncu taban
R("  const big = boxes.filter(b => b.h > 3 && b.mat !== 'metal'),","  g.fillStyle = '#5a2a12'; for (const [a, b, c, d] of HOUSES) g.fillRect(X(a) - 1.5, X(b) - 1.5, (c - a) * k + 3, (d - b) * k + 3); g.fillStyle = '#f0a05a'; for (const [a, b, c, d] of HOUSES) g.fillRect(X(a), X(b), (c - a) * k, (d - b) * k);\n  const big = boxes.filter(b => b.h > 3 && b.mat !== 'metal' && !b.ray && !b.hz),")
# evlerin içine ganimet
R("  for (let i = 0; i < 210; i++) {","  for (const sp of HLOOT) if (Math.random() < 0.55) spawnLoot(['med', 'ammo', 'ammo', 'nade', 'armor', 'helmet2', 'helmet3', 'x2', 'x4', 'x6'][Math.random() * 10 | 0], sp[0], sp[2], sp[1]);\n  for (let i = 0; i < 210; i++) {")
open(p,'w').write(s); print('ok')
