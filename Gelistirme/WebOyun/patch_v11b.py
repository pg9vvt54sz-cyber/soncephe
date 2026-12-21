import re
p='site/game.js'; s=open(p).read()
def R(old,new,cnt=1):
    global s
    n=s.count(old)
    assert n>=1, ('YOK', old[:90])
    if cnt==1: assert n==1, ('COK', n, old[:90])
    s=s.replace(old,new) if cnt!=1 else s.replace(old,new,1)

# ---------- hesap: profil kaydı sunucuya da
R("const saveProf = () => store.set('profil', prof), saveSet = () => store.set('ayarlar', settings);",
"""let psT = null;
const saveProf = () => { prof.sv = Date.now(); store.set('profil', prof); if (window.SC_ACCT && window.SC_NET) { clearTimeout(psT); psT = setTimeout(() => window.SC_NET.psave(JSON.parse(JSON.stringify(prof))).catch(() => {}), 1500); } }, saveSet = () => store.set('ayarlar', settings);
// sunucudaki hesap profili daha yeniyse onu kullan (uygulama silinip yeniden kurulduğunda ilerleme geri gelir)
function onAcct(a) { if (!a) return; if (a.prof && typeof a.prof === 'object' && (a.prof.sv || 0) > (prof.sv || 0)) { Object.assign(prof, a.prof); store.set('profil', prof); try { refreshProfile(); } catch {} } else saveProf(); }
addEventListener('sc-acct', e => onAcct(e.detail)); if (window.SC_ACCT) setTimeout(() => onAcct(window.SC_ACCT), 0);""")

# ---------- harita büyüt
R("const WORLD = 520, HALF = WORLD / 2;","const WORLD = 920, HALF = WORLD / 2;")
R("const boxes = []; // çarpışma kutuları {x0,x1,z0,z1,h,mat}",
"""const boxes = []; // çarpışma kutuları {x0,x1,z0,z1,h,mat}
// hızlı çarpışma için ızgara (40 m hücre)
const BG = 40, bgrid = new Map(), NOBOX = [];
function pushBox(b) { boxes.push(b); for (let gx = Math.floor(b.x0 / BG); gx <= Math.floor(b.x1 / BG); gx++) for (let gz = Math.floor(b.z0 / BG); gz <= Math.floor(b.z1 / BG); gz++) { const k = gx * 1000 + gz; let a = bgrid.get(k); if (!a) bgrid.set(k, a = []); a.push(b); } }
function boxesNear(x, z, r) { const gx0 = Math.floor((x - r) / BG), gx1 = Math.floor((x + r) / BG), gz0 = Math.floor((z - r) / BG), gz1 = Math.floor((z + r) / BG); if (gx0 === gx1 && gz0 === gz1) return bgrid.get(gx0 * 1000 + gz0) || NOBOX; const out = []; for (let gx = gx0; gx <= gx1; gx++) for (let gz = gz0; gz <= gz1; gz++) { const a = bgrid.get(gx * 1000 + gz); if (a) for (const b of a) out.push(b); } return out; }""")
R("const roadsX = [-200, -100, 0, 100, 200], roadsZ = [-200, -100, 0, 100, 200];",
  "const roadsX = [-400, -300, -200, -100, 0, 100, 200, 300, 400], roadsZ = [-400, -300, -200, -100, 0, 100, 200, 300, 400], NR = roadsX.length;\nlet worldBuilt = false;")
R("function buildWorld() {\n  scene.add(worldGroup);","function buildWorld() {\n  scene.add(worldGroup); if (worldBuilt) return; worldBuilt = true;")
R("g.ellipse(Math.random() * w, Math.random() * h, rand(10, 60), rand(10, 50), 0, 0, 7); g.fill(); } }, 60);","g.ellipse(Math.random() * w, Math.random() * h, rand(10, 60), rand(10, 50), 0, 0, 7); g.fill(); } }, 86);")
R("""  const cells = []; for (let i = -2; i < 2; i++) for (let j = -2; j < 2; j++) cells.push([i * 100 + 50, j * 100 + 50]);
  for (let i = -3; i < 3; i++) { cells.push([i * 100 + 50 + (i < -2 ? 0 : 0), -250 + 25]); }
  for (const [cx, cz] of cells) {
    if (Math.abs(cx) > 250 || Math.abs(cz) > 250) continue;
    if (cx === 50 && cz === -50) { add('Ucak_Enkaz_1', cx, cz, 0.6); scorch(cx, cz); continue; } // düşmüş uçak meydanı
    if (cx === -50 && cz === 50) { park(cx, cz); continue; }""",
"""  const cells = []; for (let i = -4; i < 4; i++) for (let j = -4; j < 4; j++) cells.push([i * 100 + 50, j * 100 + 50]);
  for (const [cx, cz] of cells) {
    if (cx === 50 && cz === -50) { add('Ucak_Enkaz_1', cx, cz, 0.6); scorch(cx, cz); continue; } // düşmüş uçak meydanı
    if (cx === -250 && cz === -150) { add('Ucak_Enkaz_1', cx, cz, 2.3); scorch(cx, cz); continue; } // ikinci düşmüş uçak
    if (cx === 250 && cz === 250) { add('Helikopter', cx - 8, cz + 6, 0.9); scorch(cx, cz); rubble(cx + 18, cz - 16); continue; } // helikopter enkazı
    if ((cx === -50 && cz === 50) || (cx === 350 && cz === -350)) { park(cx, cz); continue; }""")
R("for (let i = 0; i < 34; i++) { const alongX = Math.random() < 0.5, r = (alongX ? roadsZ : roadsX)[Math.random() * 5 | 0]",
  "for (let i = 0; i < 90; i++) { const alongX = Math.random() < 0.5, r = (alongX ? roadsZ : roadsX)[Math.random() * NR | 0]")
R("  for (const n in place) instanced(n, place[n]);","  for (const n in place) instanced(n, place[n]);\n  flushRubble();")
R("for (let i = 0; i < 90; i++) { const x = rand(-HALF + 10, HALF - 10), z = rand(-HALF + 10, HALF - 10); if (blocked(x, z, 2)) continue; const rot = Math.random() < 0.5; addBlock(x, z, rot ? 0.7 : 3, rand(0.9, 1.3), rot ? 3 : 0.7, null, barM); }",
  "const barL = []; for (let i = 0; i < 260; i++) { const x = rand(-HALF + 10, HALF - 10), z = rand(-HALF + 10, HALF - 10); if (blocked(x, z, 2)) continue; const rot = Math.random() < 0.5, w = rot ? 0.7 : 3, h = rand(0.9, 1.3), d = rot ? 3 : 0.7; barL.push([x, z, w, h, d]); pushBox({ x0: x - w / 2, x1: x + w / 2, z0: z - d / 2, z1: z + d / 2, h, mat: 'beton' }); }\n  { const im = new THREE.InstancedMesh(new THREE.BoxGeometry(1, 1, 1), barM, barL.length), m4 = new THREE.Matrix4(); barL.forEach(([x, z, w, h, d], i) => im.setMatrixAt(i, m4.makeScale(w, h, d).setPosition(x, h / 2, z))); im.castShadow = im.receiveShadow = true; im.computeBoundingSphere(); worldGroup.add(im); }")
R("for (let i = 0; i < 40; i++) { const x = roadsX[i % 5] + 8.5, z = -HALF + 20 + (i / 5 | 0) * 62;",
  "for (let i = 0; i < 63; i++) { const x = roadsX[i % NR] + 8.5, z = -HALF + 30 + (i / NR | 0) * 128 + (i % 2) * 40;")
R("boxes.push({ x0: x - w / 2, x1: x + w / 2, z0: z - d / 2, z1: z + d / 2, h, mat: 'beton' }); }","pushBox({ x0: x - w / 2, x1: x + w / 2, z0: z - d / 2, z1: z + d / 2, h, mat: 'beton' }); }")
# moloz: tek InstancedMesh
R("function rubble(x, z) { const m = rubM(); for (let i = 0; i < 14; i++) { const s = rand(0.6, 2.6), r = new THREE.Mesh(new THREE.DodecahedronGeometry(s, 0), m); r.position.set(x + rand(-9, 9), s * 0.4, z + rand(-9, 9)); r.rotation.set(rand(0, 3), rand(0, 3), 0); r.scale.y = 0.6; r.castShadow = r.receiveShadow = true; worldGroup.add(r); if (s > 1.6) boxes.push({",
  "const rubL = [];\nfunction flushRubble() { if (!rubL.length) return; const im = new THREE.InstancedMesh(new THREE.DodecahedronGeometry(1, 0), rubM(), rubL.length); rubL.forEach((m, i) => im.setMatrixAt(i, m)); im.castShadow = im.receiveShadow = true; im.computeBoundingSphere(); worldGroup.add(im); rubL.length = 0; }\nfunction rubble(x, z) { for (let i = 0; i < 14; i++) { const s = rand(0.6, 2.6), r = new THREE.Object3D(); r.position.set(x + rand(-9, 9), s * 0.4, z + rand(-9, 9)); r.rotation.set(rand(0, 3), rand(0, 3), 0); r.scale.set(s, s * 0.6, s); r.updateMatrix(); rubL.push(r.matrix.clone()); if (s > 1.6) pushBox({")
R("trees.push(c); boxes.push(","trees.push(c); pushBox(")
# instanced: parçalara böl (görüş dışı parçalar çizilmez, gölge geçişi de küçük kalır)
R("""  const im = new THREE.InstancedMesh(mesh.geometry, mesh.material, list.length); im.castShadow = im.receiveShadow = true;
  const m = new THREE.Matrix4(), q = new THREE.Quaternion();
  list.forEach(([x, z, yaw], i) => {
    m.compose(new V3(x, 0, z), q.setFromAxisAngle(new V3(0, 1, 0), yaw), new V3(1, 1, 1)).multiply(local); im.setMatrixAt(i, m);""",
"""  const m = new THREE.Matrix4(), q = new THREE.Quaternion(), CH = 230, groups = new Map();
  for (const it of list) { const k = Math.floor((it[0] + HALF) / CH) * 100 + Math.floor((it[1] + HALF) / CH); let a = groups.get(k); if (!a) groups.set(k, a = []); a.push(it); }
  for (const part of groups.values()) { const im = new THREE.InstancedMesh(mesh.geometry, mesh.material, part.length); im.castShadow = im.receiveShadow = true;
  part.forEach(([x, z, yaw], i) => { m.compose(new V3(x, 0, z), q.setFromAxisAngle(new V3(0, 1, 0), yaw), new V3(1, 1, 1)).multiply(local); im.setMatrixAt(i, m); });
  im.computeBoundingSphere(); worldGroup.add(im); }
  list.forEach(([x, z, yaw], i) => {""")
R("""    boxes.push({ x0: x - hx, x1: x + hx, z0: z - hz, z1: z + hz, h: sz.y, mat: name.includes('Enkaz') || name.includes('Araba') || name.includes('Helikopter') ? 'metal' : 'beton' });
  });
  im.computeBoundingSphere(); worldGroup.add(im);""",
"""    pushBox({ x0: x - hx, x1: x + hx, z0: z - hz, z1: z + hz, h: sz.y, mat: name.includes('Enkaz') || name.includes('Araba') || name.includes('Helikopter') ? 'metal' : 'beton' });
  });""")
R("function blocked(x, z, r = 0.4) { for (const b of boxes)","function blocked(x, z, r = 0.4) { for (const b of boxesNear(x, z, r))")
R("  for (const b of boxes) { if (yMin > b.h - 0.3) continue;","  for (const b of boxesNear(p.x, p.z, r)) { if (yMin > b.h - 0.3) continue;")
R("if (b.state === 'devriye' && (!b.goal || b.goal.distanceTo(b.pos) < 2)) { const rx = roadsX[Math.random() * 5 | 0], rz = rand(-HALF + 20, HALF - 20); b.goal = Math.random() < 0.5 ? new V3(rx + rand(-4, 4), 0, rz) : new V3(rz, 0, roadsZ[Math.random() * 5 | 0] + rand(-4, 4)); }",
  "if (b.state === 'devriye' && (!b.goal || b.goal.distanceTo(b.pos) < 2)) { if (b.guard) b.goal = b.guard.clone().add(new V3(rand(-9, 9), 0, rand(-9, 9))); else { const rx = roadsX[Math.random() * NR | 0], rz = rand(-HALF + 20, HALF - 20); b.goal = Math.random() < 0.5 ? new V3(rx + rand(-4, 4), 0, rz) : new V3(rz, 0, roadsZ[Math.random() * NR | 0] + rand(-4, 4)); } }")
R("g.fillStyle = '#7d766a'; for (const b of boxes) if (b.h > 3) g.fillRect(","g.fillStyle = '#7d766a'; for (const b of boxes) if (b.h > 3 && (!rotate || (Math.abs(b.x0 - p.x) < range * 1.6 && Math.abs(b.z0 - p.z) < range * 1.6))) g.fillRect(")
R("if (!worldGroup.parent) { buildWorld();","if (!worldBuilt) { buildWorld();")
R("  clearLobby(); applyQuality(); sky.visible = true;","  clearLobby(); applyQuality(); sky.visible = true; if (worldBuilt) scene.add(worldGroup);")

# ---------- maç başlangıcı: doğuş, botlar, rehineler, araçlar, yağma, hava
R("rand(-150, 150), sz = sp ? sp.z + si * 2 : rand(-150, 150);","rand(-330, 330), sz = sp ? sp.z + si * 2 : rand(-330, 330);")
R("nBots = Math.max(8, (TOUCH ? 16 : 24) - (realN - 1) * 4);","nBots = Math.max(8, (TOUCH ? 18 : 26) - (realN - 1) * 4);")
R("""    const r = new Rig('Tererist', CLIPS); r.root.position.set(x, 0, z); scene.add(r.root); const b = new Bot(r, settings.diff); b.yaw = rand(0, 6.28); r.play('Rifle_Hold'); units.bots.push(b); }""",
"""    spawnBotAt(x, z); }
  spawnHostages(sx, sz);""")
R("['ZirhliArac', 0 + 4, 180, Math.PI]]) {","['ZirhliArac', 0 + 4, 180, Math.PI], ['ZirhliArac', 300 + 4, -260, 0], ['AskeriKamyon', -300 - 4, 280, Math.PI], ['ZirhliArac', 400 - 4, 120, 0], ['AskeriKamyon', -400 + 4, -330, 0], ['ZirhliArac', 200 + 4, 360, Math.PI]]) {")
R("for (let i = 0; i < 70; i++) { const x = rand(-HALF + 10, HALF - 10)","for (let i = 0; i < 210; i++) { const x = rand(-HALF + 10, HALF - 10)")
R("clockH = 16.4; match = { t: 0, rain: false, rainT: rand(60, 140) };","clockH = 9.0; match = { t: 0, rain: false, rainT: Infinity, flyT: rand(25, 45) }; clearFlyers();")
R("match.t += dt; clockH = (clockH + dt * 24 / dayLen) % 24; updateSky();",
  "match.t += dt; { const night = clockH >= 18.5 || clockH < 6; clockH = (clockH + dt * (night ? 11.5 / 420 : 12.5 / 780)) % 24; } updateSky(); // gündüz 13 dk, gece 7 dk")
R("  updateNades(dt); updateMissiles(dt); updateFx(dt); if (player.alive) updateLoot(dt);",
  "  updateNades(dt); updateMissiles(dt); updateFx(dt); if (player.alive) updateLoot(dt); updateFlyers(dt); updateHostages(dt); updateAct(dt);")
R("  if (dog) scene.remove(dog.rig.root); if (plane) scene.remove(plane); planeSnd?.stop();",
  "  if (dog) scene.remove(dog.rig.root); if (plane) scene.remove(plane); planeSnd?.stop(); clearFlyers(); for (const h of hostages) scene.remove(h.rig.root); hostages.length = 0; act = null;")
R("const xp = Math.round(60 + player.kills * 40","const xp = Math.round(60 + (player.rescued || 0) * 150 + (player.revives || 0) * 60 + player.kills * 40")
R("$('kills').textContent = `Etkisiz: ${p.kills} · Zombi: ${p.zkills}`;","$('kills').textContent = `Etkisiz: ${p.kills} · Zombi: ${p.zkills}` + (hostages.length ? ` · Rehine: ${p.rescued || 0}/${hostages.length}` : '');")

# ---------- yaralanma / kaldırma
R("  damage(n, by, from, kind) {\n    if (!this.alive) return 0;","  damage(n, by, from, kind) {\n    if (!this.alive) return 0;\n    if (this.downed) { this.bleed -= n * 0.25; this.lastAttacker = by; return n; }")
R("  die(by) { super.die(); setTimeout(() => endMatch(false), 2200); feed('Etkisiz hale getirildin'); }",
"""  die(by, kind) {
    // takımda ayakta bir arkadaş varsa önce yaralanır: 45 sn içinde kaldırılabilir
    if (!this.bledOut && NET.sq && [...NET.mates.values()].some(o => !o.dead && o.m?.g && !o.m.g.dn)) { this.alive = true; this.downed = true; this.hp = 0; this.bleed = 45; this.stance = 2; this.reload = 0; this.healT = 0; act = null; feed('Yaralandın! Takım arkadaşın seni kaldırabilir'); msg('YARALANDIN · arkadaşın seni kaldırsın', 3); updateHud(true); return; }
    this.downed = false; super.die(); setTimeout(() => endMatch(false), 2200); feed('Etkisiz hale getirildin'); }""")
R("  const trig = mouseDown || btnHeld.fire, firing","  if (p.downed) { p.stance = 2; p.bleed -= dt; msg(`YARALI · kaldırılmazsan ${Math.max(0, Math.ceil(p.bleed))} sn`, 0.4); if (p.bleed <= 0) { p.downed = false; p.bledOut = true; p.alive = false; p.die(p.lastAttacker); return; } }\n  const trig = (mouseDown || btnHeld.fire) && !p.downed, firing")
R("function useMed() { if (player.meds <= 0","function useMed() { if (player.downed || player.meds <= 0")
R("function nade() { if (player.nades <= 0","function nade() { if (player.downed || player.nades <= 0")
R("function knife() { const p = player; if (!p || !p.alive ||","function knife() { const p = player; if (!p || !p.alive || p.downed ||")
R("function reloadGun() { const a","function reloadGun() { if (player.downed) return; const a")
R("function useVehicle() {","function useVehicle() { if (player?.downed) return;")
R("for (const u of [player, ...units.zombies]) { if (!u || !u.alive ||","for (const u of [player, ...units.zombies]) { if (!u || !u.alive || u.downed ||")
R("if (e.code === 'KeyF') useVehicle();","if (e.code === 'KeyF') { if (!startAct()) useVehicle(); }")
R("tap('bUse', useVehicle);","tap('bUse', useVehicle); tap('bAct', startAct);")
# ağ: yaralı durumu ve kaldırma bilgisi
R("k: p.kills, gn: p.gun === 'AKM' ? 1 : 0, al: p.alive ? 1 : 0 } })","k: p.kills, gn: p.gun === 'AKM' ? 1 : 0, al: p.alive ? 1 : 0, dn: p.downed ? 1 : 0, rv: NET.rv || null, rd: NET.rd || null, rt: NET.rt || 0 } })")
R("      g: g && [g.x, g.y, g.z, g.r, g.p, g.h, g.s].every(Number.isFinite) ? g : null });",
  "      g: g && [g.x, g.y, g.z, g.r, g.p, g.h, g.s].every(Number.isFinite) ? { ...g, dn: g.dn ? 1 : 0, rv: GID_RE.test(g.rv || '') ? g.rv : null, rd: GID_RE.test(g.rd || '') ? g.rd : null, rt: Number.isFinite(g.rt) ? g.rt : 0 } : null });")
R("o = { rig, s: m.g.s, tag: nameTag(m.n), dead: false }; rig.root.add(o.tag); NET.mates.set(m.peer, o); }",
  "o = { rig, s: m.g.s, tag: nameTag(m.n), dnTag: nameTag('YARALI'), dead: false, rtSeen: m.g.rt }; o.dnTag.position.y = 1.1; o.dnTag.visible = false; rig.root.add(o.tag, o.dnTag); NET.mates.set(m.peer, o); }")
R("    else { o.dead = false; o.rig.play(an, 0.2); }",
"""    else if (m.g.dn) { o.dead = false; o.rig.play('Prone_Idle', 0.2); }
    else { o.dead = false; o.rig.play(an, 0.2); }
    o.dnTag.visible = !!m.g.dn && !!m.g.al;
    if (m.g.rd === NET.gid && m.g.rt && m.g.rt !== o.rtSeen) { o.rtSeen = m.g.rt; if (player.downed) revivePlayer(m.n); }
    if (m.g.rv === NET.gid && player.downed) msg(`${m.n} seni kaldırıyor…`, 0.6);""")

# ---------- yeni sistemler: kaldırma/kurtarma eylemi, rehineler, uçaklar
R("function checkWin() {",
r"""function spawnBotAt(x, z) { const r = new Rig('Tererist', CLIPS); r.root.position.set(x, 0, z); scene.add(r.root); const b = new Bot(r, settings.diff); b.yaw = rand(0, 6.28); r.play('Rifle_Hold'); units.bots.push(b); return b; }
// rehineler: binaların yanında tutulur, her birini 2 terörist bekler
const hostages = [];
function spawnHostages(sx, sz) {
  for (const h of hostages) scene.remove(h.rig.root); hostages.length = 0; let tries = 0;
  while (hostages.length < 4 && tries++ < 300) { const x = rand(-HALF + 40, HALF - 40), z = rand(-HALF + 40, HALF - 40); if (blocked(x, z, 1.5) || Math.hypot(x - sx, z - sz) < 90 || hostages.some(h => h.pos.distanceTo(new V3(x, 0, z)) < 150)) continue;
    if (!boxesNear(x, z, 14).some(b => b.h > 4)) continue; // bir binanın dibinde
    const r = new Rig('Erkek', CLIPS); r.root.position.set(x, 0, z); r.root.rotation.y = rand(0, 6.28); scene.add(r.root); r.play('Crouch_Idle'); const tg = nameTag('REHİNE'); tg.position.y = 1.6; r.root.add(tg);
    hostages.push({ rig: r, pos: r.root.position, state: 'tutsak', t: 0 });
    for (let k = 0; k < 2; k++) { let gx = x, gz = z, n = 0; do { gx = x + rand(-8, 8); gz = z + rand(-8, 8); } while (blocked(gx, gz, 1) && n++ < 20); const b = spawnBotAt(gx, gz); b.guard = new V3(x, 0, z); } }
}
function rescueHostage(h) { h.state = 'kurtuldu'; h.t = 0; h.dir = new V3(Math.sin(player.yaw), 0, Math.cos(player.yaw)); h.rig.play('Run_F', 0.2); player.rescued = (player.rescued || 0) + 1; feed('Rehine kurtarıldı (+150 XP)'); msg('Rehine kurtarıldı! Güvenli bölgeye kaçıyor', 2.5); play('iyiles', null, 0.5); }
function updateHostages(dt) {
  for (const h of hostages) { if (h.state === 'gitti') continue; const d = h.pos.distanceTo(camera.position);
    if (h.state === 'kurtuldu') { h.t += dt; h.pos.addScaledVector(h.dir, 4.6 * dt); const bx = h.pos.x, bz = h.pos.z; collide(h.pos, 0.35); if (Math.hypot(h.pos.x - bx, h.pos.z - bz) > 0.02) h.dir.applyAxisAngle(new V3(0, 1, 0), 0.9); h.rig.root.rotation.y = Math.atan2(h.dir.x, h.dir.z); if (h.t > 9) { scene.remove(h.rig.root); h.state = 'gitti'; } }
    if (d < 120) h.rig.mixer.update(dt); }
}
// takım arkadaşını kaldırma / rehine kurtarma (yakındayken KALDIR / KURTAR butonu)
let act = null, actCand = null;
function findAct() { const p = player; if (!p || !p.alive || p.downed || p.vehicle || p.state !== 'ground') return null;
  for (const o of NET.mates.values()) { const g = o.m?.g; if (g && g.dn && g.al && o.rig.root.position.distanceTo(p.pos) < 2.6) return { kind: 'rv', o, ad: 'KALDIR', dur: 4 }; }
  for (const h of hostages) if (h.state === 'tutsak' && h.pos.distanceTo(p.pos) < 2.4) return { kind: 'rh', h, ad: 'KURTAR', dur: 3 };
  return null; }
function startAct() { if (act || !actCand) return false; act = { ...actCand, t: 0, from: player.pos.clone() }; if (act.kind === 'rv') NET.rv = act.o.m.gid; if (player.stance === 0) setStance(1); return true; }
function updateAct(dt) {
  actCand = findAct(); const b = $('bAct');
  if (b) { const show = !!(actCand || act); b.style.display = show && !editing ? 'block' : 'none'; if (show) b.textContent = act ? `${act.ad} %${Math.min(100, Math.round(act.t / act.dur * 100))}` : actCand.ad + (TOUCH ? '' : ' (F)'); }
  if (!act) return; const p = player, tp = act.kind === 'rv' ? act.o.rig.root.position : act.h.pos;
  if (!p.alive || p.downed || p.pos.distanceTo(act.from) > 1.2 || tp.distanceTo(p.pos) > 3 || (act.kind === 'rv' && !act.o.m?.g?.dn) || (act.kind === 'rh' && act.h.state !== 'tutsak')) { act = null; NET.rv = null; msg('İptal edildi', 1.2); return; }
  act.t += dt; if (act.t < act.dur) return;
  if (act.kind === 'rv') { NET.rd = act.o.m.gid; NET.rt = Date.now(); NET.rv = null; setTimeout(() => { NET.rd = null; }, 3000); feed(`${act.o.m.n} kaldırıldı`); p.revives = (p.revives || 0) + 1; }
  else rescueHostage(act.h);
  act = null; }
function revivePlayer(by) { player.downed = false; player.hp = 30; feed(`${by} seni kaldırdı`); msg('Kaldırıldın! Ayağa kalk', 2); updateHud(true); }
// gökyüzünden geçen uçaklar
const flyers = [];
function spawnFlyer() { const n = Math.random() < 0.35 ? 2 : 1, a = rand(0, 6.28), d = new V3(Math.sin(a), 0, Math.cos(a)), side = new V3(d.z, 0, -d.x), off = rand(-220, 220), y = rand(125, 170);
  for (let i = 0; i < n; i++) { const m = normalized('NakliyeUcagi'); m.position.copy(player.pos).addScaledVector(d, -780 - i * 45).addScaledVector(side, off + i * 50); m.position.y = y + i * 8; m.rotation.y = a; scene.add(m); flyers.push({ m, d, life: 1560 / 82 + i, snd: i === 0 ? loop('ucak_motor', 0) : null }); } }
function updateFlyers(dt) { match.flyT -= dt; if (match.flyT <= 0 && player.state === 'ground') { match.flyT = rand(55, 110); spawnFlyer(); }
  for (let i = flyers.length - 1; i >= 0; i--) { const f = flyers[i]; f.m.position.addScaledVector(f.d, 82 * dt); f.life -= dt; f.snd?.set(f.m.position, 1.7, 1); if (f.life <= 0) { scene.remove(f.m); f.snd?.stop(); flyers.splice(i, 1); } } }
function clearFlyers() { for (const f of flyers) { scene.remove(f.m); f.snd?.stop(); } flyers.length = 0; }
function checkWin() {""")

# ---------- ayarlar: HESAP sekmesi
R("  const body = {\n","  const body = {\n    hesap: hesapHtml(),\n")
R("  for (const t of b.querySelectorAll('[data-tab]')) t.onclick = () => { setTab = t.dataset.tab; rerender(); };",
  "  for (const t of b.querySelectorAll('[data-tab]')) t.onclick = () => { setTab = t.dataset.tab; rerender(); };\n  if (setTab === 'hesap') bindHesap(rerender);")
R("function bindSettings(rerender) {",
r"""function hesapHtml() {
  if (!window.SC_VPS) return `<div class="shead">HESAP</div><p>${window.claude ? 'Claude hesabınla oynuyorsun: oyuncu ID\'n ve arkadaş listen Claude hesabına bağlı.' : 'Çevrimdışı mod.'}</p><p class="mut">Seviye, istatistik ve görev ilerlemen bu tarayıcıda saklanır. Kullanıcı adı ve şifreyle kayıt, oyun kendi sunucundan (uygulama veya site) açıldığında çalışır.</p>`;
  if (window.SC_ACCT) return `<div class="shead">HESAP</div><p>Giriş yapıldı: <b>${esc(window.SC_ACCT.ad)}</b></p><p class="mut">İlerlemen sunucuda saklanıyor. Uygulamayı silsen ya da güncellesen de aynı kullanıcı adı ve şifreyle giriş yapınca seviyen, istatistiklerin, ID'n ve arkadaşların geri gelir.</p>
    <div class="srch"><input id="hsSifre" type="password" placeholder="Yeni şifre (en az 6)" autocomplete="new-password" maxlength="72"><button id="hsSifreB">ŞİFREYİ DEĞİŞTİR</button></div><div class="row"><button id="hsCikis">ÇIKIŞ YAP</button></div><p id="hsMsg" class="mut"></p>`;
  return `<div class="shead">HESAP</div><p class="mut">Kayıt ol: seviyen, istatistiklerin, ID'n ve arkadaşların sunucuda saklanır. Uygulamayı silsen ya da güncellesen de giriş yapınca geri gelir.</p>
    <div class="srch"><input id="hsAd" placeholder="Kullanıcı adı" autocomplete="username" autocapitalize="off" spellcheck="false" maxlength="20"><input id="hsPw" type="password" placeholder="Şifre (en az 6)" autocomplete="current-password" maxlength="72"></div>
    <div class="row"><button id="hsKayit" class="gold">KAYIT OL</button><button id="hsGiris">GİRİŞ YAP</button></div><p id="hsMsg" class="mut">${NET.st !== 'bagli' ? 'Sunucuya bağlı değilsin; kayıt ve giriş için bağlantı gerekir.' : ''}</p>`;
}
function bindHesap(rerender) {
  const m = t => { const e = $('hsMsg'); if (e) e.textContent = t; }, er = e => m(e && e.message ? e.message : 'Bağlantı hatası'), N = window.SC_NET; if (!N) return;
  const ad = () => ($('hsAd')?.value || '').trim(), pw = () => $('hsPw')?.value || '';
  if ($('hsKayit')) $('hsKayit').onclick = () => { if (!/^[A-Za-z0-9_]{3,20}$/.test(ad())) return m('Kullanıcı adı 3-20 karakter olmalı: harf, rakam, _'); if (pw().length < 6) return m('Şifre en az 6 karakter olmalı'); m('Kaydediliyor…'); prof.sv = Date.now(); store.set('profil', prof); N.kayit(ad(), pw(), JSON.parse(JSON.stringify(prof))).then(() => { toast('Kayıt tamamlandı'); rerender(); }, er); };
  if ($('hsGiris')) $('hsGiris').onclick = () => { if (!ad() || !pw()) return m('Kullanıcı adı ve şifre gir'); m('Giriş yapılıyor…'); N.giris(ad(), pw()).then(() => { m('Giriş başarılı, yükleniyor…'); setTimeout(() => location.reload(), 300); }, er); };
  if ($('hsCikis')) $('hsCikis').onclick = () => { if (!confirm('Çıkış yapılsın mı? İlerlemen sunucuda kalır.')) return; N.psave(JSON.parse(JSON.stringify(prof))).catch(() => {}).then(() => { N.cikis(); location.reload(); }); };
  if ($('hsSifreB')) $('hsSifreB').onclick = () => { const v = $('hsSifre').value; if (v.length < 6) return m('Şifre en az 6 karakter olmalı'); N.sifre(v).then(() => { m('Şifre değiştirildi'); $('hsSifre').value = ''; }, er); };
}
function bindSettings(rerender) {""")
# kamera uzak düzlemi sise göre: uzaktaki parçalar çizilmez
R("camera.far = 420 * settings.viewDist + 200;","camera.far = scene.fog.far + 90; camera.updateProjectionMatrix();")
open(p,'w').write(s)
print('ok')
