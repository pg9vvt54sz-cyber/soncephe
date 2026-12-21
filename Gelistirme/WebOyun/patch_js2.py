p='game.js'; s=open(p,encoding='utf-8').read()
def rep(a,b,cnt=1):
    global s
    n=s.count(a); assert n==cnt,(n,a[:90]); s=s.replace(a,b)
# klavye: dürbün (B), atış modu (X)
rep("if (e.code === 'KeyM') toggleMap(); if (e.code === 'Escape') openPause(); });",
    "if (e.code === 'KeyM') toggleMap(); if (e.code === 'KeyB') cycleScope(); if (e.code === 'KeyX') toggleFireMode(); if (e.code === 'Escape') openPause(); });")
rep("addEventListener('keydown', e => { keys[e.code] = true; if (state !== 'game') return;","addEventListener('keydown', e => { keys[e.code] = true; if (state !== 'game' || editing) return;")
# bakış hassasiyeti: tasarımdaki yüzdeler
a=s.index('function look(dx, dy, k) {'); b=s.index('\n',a)+1
s=s[:a]+'''function adsOn() { return !!(player && aimHeld && player.alive && player.state === 'ground' && !player.vehicle); }
function sensNow() { const sx = settings.sx, fp = player.fpp, firing = mouseDown || btnHeld.fire;
  if (adsOn()) { const v = sx[player.scope] || sx.kirmizi; return (firing ? v[1] : v[0]) / 100 * (camera.fov / settings.fov); }
  return (firing ? (fp ? sx.fppOmuz : sx.tppOmuz) : (fp ? sx.fpp : sx.tpp)) / 100; }
function look(dx, dy, k) { if (!player || editing) return; const s = sensNow() * k; player.yaw -= dx * s; player.pitch = clamp(player.pitch - dy * s * settings.vertMul * (settings.invert ? -1 : 1), -1.2, 1.0); }
'''+s[b:]
rep("tap('bAuto', () => { joy.auto = !joy.auto; $('bAuto').classList.toggle('on', joy.auto); });",
    "tap('bAuto', () => { joy.auto = !joy.auto; $('bAuto').classList.toggle('on', joy.auto); }); tap('bScope', cycleScope); tap('bMode', toggleFireMode);")
rep("function camDir() {","""function cycleScope() { if (!player) return; const i = player.scopes.indexOf(player.scope); player.scope = player.scopes[(i + 1) % player.scopes.length]; msg(SCOPES[player.scope][0], 1); scopeBtn(); }
function scopeBtn() { if (player) $('bScope').innerHTML = 'DÜRBÜN<br>' + SCOPES[player.scope][2]; }
function toggleFireMode() { if (!player) return; player.auto = !player.auto; $('bMode').textContent = player.auto ? 'OTO' : 'TEK'; msg(player.auto ? 'Atış modu: otomatik' : 'Atış modu: tek atış', 1); }
function camDir() {""")
# oyuncu: dürbün, atış modu, geri tepme
rep("this.vehicle = null; this.recoil = 0; this.helmet = { lvl: 1, dur: 100 }; rig.attachHelmet();",
    "this.vehicle = null; this.recoil = 0; this.helmet = { lvl: 1, dur: 100 }; rig.attachHelmet();\n    this.scopes = ['demir', 'kirmizi']; this.scope = 'kirmizi'; this.auto = true; this.kick = 0; this.trigPrev = false;")
# isabet: ortak silindir testi
rep("""  for (const u of allUnits()) { if (u === shooter || !u.alive || (shooter.team === u.team && u.team !== 'zombi')) continue; // takım içi hasar yok
    const top = u.stance === 2 ? 0.5 : u.stance === 1 ? 1.2 : 1.75;
    const c = u.pos, oc = _t.subVectors(origin, c); // dikey silindir kesişimi (XZ)
    const a = dir.x * dir.x + dir.z * dir.z, b = 2 * (oc.x * dir.x + oc.z * dir.z), cc = oc.x * oc.x + oc.z * oc.z - 0.16; const disc = b * b - 4 * a * cc; if (disc < 0) continue;
    const t = (-b - Math.sqrt(disc)) / (2 * a); if (t < 0 || t > best) continue; const y = origin.y + dir.y * t - c.y; if (y < 0 || y > top) continue;
    best = t; hitU = u; head = y > top - 0.28; }""",
"""  for (const u of allUnits()) { if (u === shooter || !u.alive || (shooter.team === u.team && u.team !== 'zombi')) continue; // takım içi hasar yok
    const h = rayUnit(u, origin, dir, best); if (h) { best = h.t; hitU = u; head = h.head; } }""")
rep("function shoot(shooter, origin, dir, gun, spreadMul = 1) {","""function rayUnit(u, origin, dir, best) { // dikey silindir kesişimi
  const top = u.stance === 2 ? 0.5 : u.stance === 1 ? 1.2 : 1.75, oc = _t.subVectors(origin, u.pos);
  const a = dir.x * dir.x + dir.z * dir.z; if (a < 1e-8) return null; const b = 2 * (oc.x * dir.x + oc.z * dir.z), cc = oc.x * oc.x + oc.z * oc.z - 0.16, disc = b * b - 4 * a * cc; if (disc < 0) return null;
  const t = (-b - Math.sqrt(disc)) / (2 * a); if (t < 0 || t > best) return null; const y = origin.y + dir.y * t - u.pos.y; if (y < 0 || y > top) return null; return { t, head: y > top - 0.28 }; }
// nişangâhın gösterdiği nokta (kamera ışını; duvarlar ve karakterler)
function crossPoint(maxT = 250) { const o = camera.position, d = camDir(), minT = o.distanceTo(player.pos) * 0.9; let best = rayBoxes(o, d, maxT).t;
  for (const u of allUnits()) { if (u === player || !u.alive) continue; const h = rayUnit(u, o, d, best); if (h && h.t > minT) best = h.t; }
  return o.clone().addScaledVector(d, Math.min(best, maxT)); }
function spreadMul(p, moving) { const z = SCOPES[p.scope][1]; return (adsOn() ? (z >= 2 ? 0.14 : 0.3) : p.fpp ? 0.85 : 1) * (moving ? 1.6 : 1) * (p.stance ? 0.7 : 1) * (p.onGround ? 1 : 2.5) * (1 + p.recoil); }
function shoot(shooter, origin, dir, gun, spreadMul = 1, tracerFrom = null) {""")
rep("if (shooter === player || origin.distanceTo(camera.position) < 90) tracer(origin, end);","if (shooter === player || origin.distanceTo(camera.position) < 90) tracer(tracerFrom || origin, end);")
# oyuncu ateşi: kameradan / nişangâh noktasına
a=s.index("  const firing = (mouseDown || btnHeld.fire) && p.reload <= 0;"); b=s.index("  // animasyon",a)
s=s[:a]+'''  const trig = mouseDown || btnHeld.fire, firing = trig && p.reload <= 0, fireNow = firing && (p.auto || !p.trigPrev); p.trigPrev = trig;
  if (!trig && p.kick > 0) { const rr = Math.min(p.kick, dt * 0.3); p.pitch -= rr; p.kick -= rr; } // geri tepme toparlanır
  const sm = spreadMul(p, L > 0.2); xhGap(GUNS[p.gun].spread * sm);
  if (fireNow && p.cool <= 0) { const a = p.ammo[p.gun]; if (a[0] <= 0) { play('bos_tetik', p.pos, 0.5); p.cool = 0.3; reloadGun(); }
    else { a[0]--; p.cool = GUNS[p.gun].rate; const mz = r.muzzleWorld(new V3()); muzzle(mz); const cd = camDir();
      let origin, dir; if (adsOn() || p.fpp) { origin = camera.position.clone(); dir = cd; } // nişan/FPP: tam ekran ortasına
      else { const tgt = crossPoint(); origin = p.pos.clone().add(new V3(0, p.stance === 2 ? 0.35 : p.stance === 1 ? 1.05 : 1.45, 0)); dir = tgt.sub(origin).normalize(); }
      shoot(p, origin, dir, p.gun, sm, mz);
      const kick = 0.011 * (adsOn() ? 0.55 : 1) * (p.gun === 'AKM' ? 1.35 : 1) * (p.stance ? 0.7 : 1);
      play(GUNS[p.gun].snd, null, 0.75, rand(0.95, 1.05)); p.pitch = Math.min(1, p.pitch + kick); p.kick += kick; p.yaw += rand(-0.004, 0.004) * (adsOn() ? 0.5 : 1); p.recoil = Math.min(1.5, p.recoil + 0.15); updateHud(true); } }
'''+s[b:]
# kamera: dürbün yakınlaştırması, 2x ve üstünde göz hizası
rep("const fovW = aimHeld && target === player ? settings.fov * 0.62 : settings.fov; camera.fov += (fovW - camera.fov) * (1 - Math.exp(-dt * 12)); camera.updateProjectionMatrix();",
    "const ads = adsOn() && target === player, zoom = ads ? SCOPES[player.scope][1] : 1; const fovW = settings.fov / zoom; camera.fov += (fovW - camera.fov) * (1 - Math.exp(-dt * 14)); camera.updateProjectionMatrix();")
rep("if (player.fpp && target === player && player.state === 'ground') {","if ((player.fpp || zoom >= 2) && target === player && player.state === 'ground') {")
rep("const dist = player.state === 'air' && target === player ? 7 : aimHeld ? 1.6 : 3.1;","const dist = player.state === 'air' && target === player ? 7 : ads ? 1.6 : 3.1;")
rep("camOff.set(aimHeld ? 0.55 : 0.6, 0.25, dist).applyQuaternion(q);","camOff.set(ads ? 0.55 : 0.6, 0.25, dist).applyQuaternion(q);")
# HUD: nişangâh/dürbün katmanı
rep("  $('xh').style.display = p.vehicle || p.state === 'air' ? 'none' : 'block';","  scopeUi();")
rep("$('bUse').style.opacity = near || p.vehicle ? 1 : 0.45;","$('bUse').classList.toggle('dim', !(near || p.vehicle));")
rep("function drawMap(cv, range, rotate) {","""let lastScope = '', lastGap = -1;
function scopeUi() { const p = player, ads = adsOn(), k = ads ? (SCOPES[p.scope][1] >= 2 ? 'mag' : p.scope) : '';
  $('xh').style.display = !p || !p.alive || p.vehicle || p.state === 'air' || ads ? 'none' : 'block';
  if (k !== lastScope) { lastScope = k; $('scope').className = k ? 'on s-' + k : ''; $('scopeLbl').textContent = ads ? SCOPES[p.scope][0] : ''; } }
function xhGap(sp) { const g = Math.round(clamp(sp * (innerHeight / 2) / Math.tan(camera.fov * Math.PI / 360), 3, 60)); if (g !== lastGap) { lastGap = g; $('xh').style.setProperty('--g', g + 'px'); } scopeUi(); }
function drawMap(cv, range, rotate) {""")
# yağma: dürbünler
rep("helmet2: ['Kask Sv.2', 0x6b6f45], helmet3: ['Kask Sv.3', 0x2f3a2a] };","helmet2: ['Kask Sv.2', 0x6b6f45], helmet3: ['Kask Sv.3', 0x2f3a2a], x2: ['2x dürbün', 0x1e2a33], x3: ['3x dürbün', 0x1e2a33], x4: ['4x dürbün', 0x1e2a33], x6: ['6x dürbün', 0x1e2a33], x8: ['8x dürbün', 0x1e2a33] };")
rep("spawnLoot(['med', 'ammo', 'ammo', 'nade', 'armor', 'helmet2', 'helmet3', 'med'][Math.random() * 8 | 0], x, z); }",
    "spawnLoot(['med', 'ammo', 'ammo', 'nade', 'armor', 'helmet2', 'helmet3', 'med', 'x2', 'x3', 'x4', 'x6', 'x8', 'x2', 'x4'][Math.random() * 15 | 0], x, z); }")
rep("  scene.remove(l.m); loot.splice(loot.indexOf(l), 1); play('esya_al', null, 0.6); updateHud(true); }",
    "  if (l.kind[0] === 'x') { if (p.scopes.includes(l.kind)) { if (!keys.KeyF) return; } else { p.scopes.push(l.kind); p.scope = l.kind; scopeBtn(); msg(SCOPES[l.kind][0] + ' takıldı · DÜRBÜN ile değiştir', 2); } }\n  scene.remove(l.m); loot.splice(loot.indexOf(l), 1); play('esya_al', null, 0.6); updateHud(true); }")
rep("state = 'game'; showScr('hud'); updateHud(true);","state = 'game'; showScr('hud'); scopeBtn(); $('bMode').textContent = 'OTO'; updateHud(true);")
# kare hızı ve akıllı ayar
rep("  if (settings.fps < displayHz - 5 && now - lastFrame < 1000 / settings.fps - 2) return; lastFrame = now;",
    "  const cap = gfxCtx === 'lobi' ? settings.fpsL : settings.fpsS; if (cap < displayHz - 5 && now - lastFrame < 1000 / cap - 2) return; lastFrame = now;")
a=s.index("  if (settings.autoGfx && state === 'game')"); b=s.index('\n',a)+1
s=s[:a]+"  if (settings.fpsMode === 'akilli' && state === 'game' && !editing) { perfAcc += dt; perfN++; if (perfN >= 180) { const fps = perfN / perfAcc; if (fps < Math.min(cap, displayHz) * 0.7 && settings.gfxS > 0) { settings.gfxS--; settings.gpref = 'ozel'; saveSet(); applyQuality(); } perfAcc = 0; perfN = 0; } }\n"+s[b:]
rep("  else if (state === 'game' || state === 'spec' || state === 'end') updateGame(dt);","  else if ((state === 'game' || state === 'spec' || state === 'end') && !editing) updateGame(dt);")
# jiroskop: dürbüne göre yüzde
rep("  const k = (aimHeld ? settings.gyroAimSens : settings.gyroSens) * Math.PI / 180 * Math.min(dt, 0.05);",
    "  const k = (settings.gx[adsOn() ? player.scope : player.fpp ? 'fpp' : 'tpp'] || 100) / 100 * Math.PI / 180 * Math.min(dt, 0.05);")
rep("if (!rr || state !== 'game' || !player || player.vehicle) return;","if (!rr || state !== 'game' || !player || player.vehicle || editing) return;")
open(p,'w',encoding='utf-8').write(s); print('ok2')
