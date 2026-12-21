import re
p='site/game.js'; s=open(p).read()
def R(a,b,n=1):
    global s
    c=s.count(a)
    assert c==n, (c,a[:80])
    s=s.replace(a,b)
# 1) hasar ve isabet
R("[0.45, 0.6, 0.8][settings.diff]","[0.22, 0.3, 0.42][settings.diff]")
R("cc = oc.x * oc.x + oc.z * oc.z - 0.16,","cc = oc.x * oc.x + oc.z * oc.z - (u.team === 'oyuncu' ? 0.16 : 0.27),")
# 2) bot: tepki süresi, mesafe koruma
R("this.seenT = 0; this.reloadT = 0; this.speedMul = rand(0.9, 1.1);",
  "this.seenT = 0; this.reloadT = 0; this.speedMul = rand(0.9, 1.1); this.react = 0; this.engT = 0; this.pref = rand(18, 34);")
R("onHit(n, by) { if (by && by.alive) { this.target = by; this.state = 'catisma'; this.seenT = 6; } }",
  "onHit(n, by) { if (by && by.alive) { if (this.state !== 'catisma') { this.react = rand(0.45, 0.9); this.engT = 0; } this.target = by; this.state = 'catisma'; this.seenT = 6; this.strafe = 0; } this.rig.play('Hit_React', 0.08, 1.4, true); this.stagger = 0.35; }")
R("if (best) { b.target = best; b.state = 'catisma'; b.seenT = 5; }",
  "if (best) { if (b.state !== 'catisma') { b.react = rand(0.7, 1.3) / [0.8, 1, 1.25][b.diff]; b.engT = 0; } b.target = best; b.state = 'catisma'; b.seenT = 5; }")
old_combat = s[s.index("  let moving = 0, clip = 'Rifle_Hold';\n  if (b.state === 'catisma' && b.target?.alive) {"):s.index("  } else if (b.goal) { moveBot(b, b.goal, b.state === 'arama' ? 3.8 : 1.4, dt);")]
new_combat = """  let moving = 0, clip = 'Rifle_Hold';
  if (b.stagger > 0) { b.stagger -= dt; r.root.rotation.y = b.yaw; return; } // vurulunca kısa sendeleme
  if (b.state === 'catisma' && b.target?.alive) {
    const t = b.target, d = t.pos.distanceTo(b.pos); b.yaw = Math.atan2(t.pos.x - b.pos.x, t.pos.z - b.pos.z); b.engT += dt; b.react -= dt;
    const sk = [0.6, 1, 1.4][b.diff], fwd = new V3(Math.sin(b.yaw), 0, Math.cos(b.yaw));
    if (b.reloadT > 0) { b.reloadT -= dt; clip = 'Reload_Rifle'; if (b.reloadT <= 0) b.ammo = 30;
      if (d < 25) { b.pos.addScaledVector(fwd, -1.2 * dt); collide(b.pos, b.radius); } } // şarjör değiştirirken geri çekil
    else if (d > 70 && t.team !== 'zombi') { moveBot(b, t.pos, 3.4, dt); moving = 2; } // uzaktaysa yaklaş (koşarak ateş etmez)
    else if (d > b.pref + 10 && t.team !== 'zombi') { moveBot(b, t.pos, 1.5, dt); moving = 1; } // yürüyerek yaklaş
    else { // tercih ettiği mesafede durur, yana adım atar; çok yakınsa geri çekilir (oyuncunun üstüne koşmaz)
      if (d < 9) { b.pos.addScaledVector(fwd, -1.6 * dt); collide(b.pos, b.radius); moving = 1; }
      b.strafe -= dt; if (b.strafe < -1.6) b.strafe = rand(0.5, 1.1) * (Math.random() < 0.5 ? 1 : -1) + 2;
      if (b.strafe > 0 && !moving) { const side = new V3(Math.cos(b.yaw), 0, -Math.sin(b.yaw)).multiplyScalar(Math.sign(b.strafe - 1) * 1.1 * dt); b.pos.add(side); collide(b.pos, b.radius); moving = 1; }
      if (b.react <= 0 && b.cool <= 0 && b.ammo > 0) { if (b.burst <= 0) b.burst = 2 + (Math.random() * 3 | 0);
        b.burst--; b.ammo--; b.lastShot = performance.now(); b.cool = b.burst > 0 ? 0.13 : rand(0.9, 1.8) / sk; const o = b.pos.clone().add(new V3(0, 1.45, 0)); const aimP = t.pos.clone().add(new V3(0, t.stance === 2 ? 0.3 : t.stance === 1 ? 0.9 : 1.25, 0));
        const warm = b.engT < 2 ? 1.8 : 1, mv = t === player && player.vel && Math.hypot(joy.x, joy.y) > 0.3 ? 1.35 : 1; // ilk saniyeler ve hareketli hedef daha zor
        const dir = aimP.sub(o).normalize(); shoot(b, o, dir, 'AKM', (3.4 + d / 20) / sk * warm * mv * (darkness() > 0.6 ? 1.5 : 1)); muzzle(r.muzzleWorld(new V3())); play('ates_akm', o, 0.9, rand(0.92, 1.05), 260); clip = 'Fire_Rifle'; }
      else if (b.ammo <= 0) { b.reloadT = 2.4; play('sarjor_degistir', b.pos, 0.6); }
      if (!moving && clip === 'Rifle_Hold') clip = b.react > 0 ? 'Rifle_Hold' : 'Fire_Rifle'; }
"""
s=s.replace(old_combat,new_combat)
R("  } else if (b.goal) { moveBot(b, b.goal, b.state === 'arama' ? 3.8 : 1.4, dt); moving = b.state === 'arama' ? 2 : 1; }",
  "  } else if (b.goal) { moveBot(b, b.goal, b.state === 'arama' ? 2.8 : 1.4, dt); moving = b.state === 'arama' ? 2 : 1; }")
R("  r.play(clip, 0.25, b.speedMul); r.root.rotation.y = b.yaw;\n}\nfunction moveBot",
  "  r.play(clip, 0.25, moving === 2 ? b.speedMul * 0.85 : b.speedMul); r.root.rotation.y = b.yaw;\n}\nfunction moveBot")
# 3) nişan yardımı (dokunmatikte daha güçlü): nişangâha yakın düşmana mermiyi hafifçe yönlendir
R("      shoot(p, origin, dir, p.gun, sm, mz);",
  "      dir = aimAssist(origin, dir); shoot(p, origin, dir, p.gun, sm, mz);")
R("function spreadMul(p, moving) {",
"""function aimAssist(origin, dir) { if (settings.aimAssist === false) return dir; const lim = (TOUCH ? 0.045 : 0.025) * (adsOn() ? 0.6 : 1); let best = null, ba = lim;
  for (const u of allUnits()) { if (u === player || !u.alive || u.team === 'oyuncu') continue; const c = u.pos.clone().add(new V3(0, u.stance === 2 ? 0.3 : 1.15, 0)); const to = c.sub(origin); const L = to.length(); if (L > 160 || L < 1) continue; to.divideScalar(L);
    const a = Math.acos(clamp(to.dot(dir), -1, 1)); if (a < ba && los(origin, origin.clone().addScaledVector(to, L - 0.6))) { ba = a; best = to; } }
  return best ? dir.clone().lerp(best, 0.75).normalize() : dir; }
function spreadMul(p, moving) {""")
open(p,'w').write(s); print('ok')
