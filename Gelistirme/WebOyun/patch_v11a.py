import re
p='/tmp/claude-0/s/063057783081/scratchpad/web/site/game.js'; s=open(p).read()
def rep(a,b,cnt=1):
    global s
    n=s.count(a); assert n==cnt, (n,a[:80]); s=s.replace(a,b)

# 1) ayar göçü + en yüksek grafik sabit
rep("for (const k of ['sens', 'aimSens', 'fireSens', 'scope2', 'scope4', 'gyroSens', 'gyroAimSens', 'quality', 'autoGfx', 'fps']) delete settings[k];",
"for (const k of ['sens', 'aimSens', 'fireSens', 'scope2', 'scope4', 'gyroSens', 'gyroAimSens', 'quality', 'autoGfx', 'fps']) delete settings[k];\n"
"if ((settings.v || 0) < 11) { settings.v = 11; settings.startCam = 'fpp'; }\n"
"// grafik ayarları kaldırıldı: her zaman en yüksek kalite (keskin çözünürlük, gölgeler, kenar yumuşatma)\n"
"Object.assign(settings, { gpref: 'ozel', gfxS: 5, gfxL: 5, shadows: true, aa: true, fpsS: 60, fpsL: 60, fpsMode: 'manuel', viewDist: 1.25, stil: 'klasik', bright: 1.15 });")

# 2) hassasiyet ve grafik sekmeleri kaldırıldı
rep("const TABS = [['hassasiyet', 'HASSASİYET'], ['jiroskop', 'JİROSKOP'], ['grafik', 'GRAFİK'], ['oynanis', 'OYNANIŞ'],",
    "const TABS = [['hesap', 'HESAP'], ['oynanis', 'OYNANIŞ'], ['jiroskop', 'JİROSKOP'],")
rep("let setTab = 'hassasiyet',", "let setTab = 'oynanis',")

# 3) silah: gövdeye bağlı tutuş + iki el IK
old_attach = s[s.index("  attachWeapon(wName) {"):s.index("  attachHelmet() {")]
new_attach = """  attachWeapon(wName) {
    if (this.weapon) this.weapon.parent?.remove(this.weapon);
    const hand = this.bones.Right_Hand; if (!hand) return;
    const w = normalized(wName, {}); this.root.updateMatrixWorld(true); w.updateMatrixWorld(true);
    { const bb = new THREE.Box3().setFromObject(w).applyMatrix4(w.matrixWorld.clone().invert()), L = bb.max.z - bb.min.z, H = bb.max.y - bb.min.y;
      this.grip = new V3((bb.min.x + bb.max.x) / 2, bb.min.y + H * 0.3 - 0.035, bb.min.z + L * IK_GRIP); // sol el: el kundağı
      this.gripR = new V3((bb.min.x + bb.max.x) / 2, bb.min.y + H * 0.28, bb.min.z + L * 0.33); this.wLen = L; } // sağ el: kabza
    // el modu (şarjör değiştirme, bomba vb.): eski el bağlantısı
    const ws = hand.getWorldScale(new V3()).x || 1, piv = new THREE.Object3D(), wl = new THREE.Object3D();
    piv.scale.setScalar(1 / ws); piv.rotation.set(-Math.PI / 2, 0, Math.PI / 2); piv.position.set(0, 0.06 / ws, 0.02 / ws); piv.updateMatrix();
    wl.rotation.set(0, -Math.PI / 2, 0); wl.position.set(0.18, -0.02, 0); wl.updateMatrix(); this.handOff = piv.matrix.clone().multiply(wl.matrix);
    w.matrixAutoUpdate = false; this.root.add(w); this.weapon = w; this.weaponModel = w; this.holdS = null;
    const R = this.bones.Right_Shoulder, Lf = this.bones.Left_Shoulder; if (R && Lf) { const a = this.root.worldToLocal(R.getWorldPosition(new V3())), b = this.root.worldToLocal(Lf.getWorldPosition(new V3())); this.side = Math.sign(a.x - b.x) || -1; } else this.side = -1;
    holdWeapon(this, 0);
  }
"""
s = s.replace(old_attach, new_attach)

old_ik = s[s.index("function leftHandIK(rig) {"):s.index("\n}\n", s.index("function leftHandIK(rig) {"))+3]
new_ik = """function armIK(rig, side, target) { // iki kemikli IK: omuz-dirsek-el, el hedefe
  const U = rig.bones[side + '_UpperArm'], F = rig.bones[side + '_LowerArm'], H = rig.bones[side + '_Hand']; if (!U || !F || !H) return;
  U.getWorldPosition(_ka); F.getWorldPosition(_kb); H.getWorldPosition(_kc); _kt.copy(target);
  const lab = _ka.distanceTo(_kb), lcb = _kb.distanceTo(_kc), dat = _ka.distanceTo(_kt); if (lab < 1e-4 || lcb < 1e-4 || dat > (lab + lcb) * 1.6) return;
  const lat = clamp(dat, Math.abs(lab - lcb) + 1e-3, (lab + lcb) * 0.999);
  const ba = _k1.subVectors(_ka, _kb).normalize(), bc = _k2.subVectors(_kc, _kb).normalize(); const babc0 = Math.acos(clamp(ba.dot(bc), -1, 1));
  const babc1 = Math.acos(clamp((lat * lat - lab * lab - lcb * lcb) / (-2 * lab * lcb), -1, 1));
  const axis0 = new V3().crossVectors(_kc.clone().sub(_ka), _kb.clone().sub(_ka)); if (axis0.lengthSq() < 1e-10) axis0.set(1, 0, 0);
  boneRotWorld(F, axis0.normalize(), babc1 - babc0);
  H.getWorldPosition(_kc); const ac = _k1.subVectors(_kc, _ka).normalize(), at = _k2.subVectors(_kt, _ka).normalize(); const ang = Math.acos(clamp(ac.dot(at), -1, 1)); const axis1 = new V3().crossVectors(ac, at);
  if (axis1.lengthSq() > 1e-12) boneRotWorld(U, axis1.normalize(), ang);
}
const HAND_CLIPS = new Set(['Reload_Rifle', 'Grenade_Throw', 'Knife_Attack', 'Death_Forward', 'Vehicle_Driver', 'Freefall', 'Parachute']);
const _hm = new THREE.Matrix4(), _hm2 = new THREE.Matrix4(), _hq = new THREE.Quaternion(), _he = new THREE.Euler(), _hp = new V3(), _h1 = new V3(), _hs = new V3(1, 1, 1);
// silah gövdeye (göğüs) bağlı durur, iki el silahı tutar; eğilme/yatma/koşuda silah elde kalır
function holdWeapon(rig, pitch = 0) {
  const w = rig.weaponModel, C = rig.bones.UpperChest || rig.bones.Chest, H = rig.bones.Right_Hand; if (!w || !C || !H) return;
  rig.root.updateMatrixWorld(true); const n = rig.curName || 'Rifle_Hold';
  if (HAND_CLIPS.has(n)) { w.matrix.copy(_hm.copy(rig.root.matrixWorld).invert().multiply(H.matrixWorld).multiply(rig.handOff)); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true); return; }
  const sprint = n === 'Rifle_Sprint' || n === 'Run_F', prone = n.startsWith('Prone'), crouch = n.startsWith('Crouch');
  rig.root.worldToLocal(C.getWorldPosition(_hp));
  _hp.x += rig.side * 0.14; _hp.y += prone ? 0.05 : crouch ? -0.12 : -0.15; _hp.z += prone ? 0.36 : 0.27;
  const pt = clamp(pitch, -0.9, 0.9);
  _he.set(sprint ? 0.62 : -pt, sprint ? -rig.side * 0.55 : 0, sprint ? -rig.side * 0.25 : 0, 'YXZ'); _hq.setFromEuler(_he);
  // yumuşak geçiş
  if (!rig.holdS) rig.holdS = { p: _hp.clone(), q: _hq.clone() }; else { rig.holdS.p.lerp(_hp, 0.35); rig.holdS.q.slerp(_hq, 0.3); }
  _hm.compose(rig.holdS.p, rig.holdS.q, _hs).multiply(_hm2.makeTranslation(-rig.gripR.x, -rig.gripR.y, -rig.gripR.z));
  w.matrix.copy(_hm); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true);
  if (w.visible === false) return;
  armIK(rig, 'Right', w.localToWorld(_h1.copy(rig.gripR))); armIK(rig, 'Left', w.localToWorld(_h1.copy(rig.grip)));
}
function leftHandIK(rig, pitch) { holdWeapon(rig, pitch || 0); }
"""
s = s.replace(old_ik, new_ik)
rep("if (d < 45 && u.alive) leftHandIK(u.rig); }", "if (d < 60 && u.alive) leftHandIK(u.rig, u === player ? player.pitch : u.aimP || 0); }")
rep("o.rig.mixer.update(dt); if (!o.dead) leftHandIK(o.rig); }", "o.rig.mixer.update(dt); if (!o.dead) leftHandIK(o.rig, m.g.p); }")

# 4) FPP: silah kalça hizasında görünür (viewmodel), nişanda ortalanır
rep("VM.on = ads && zoom < 2 && target === player;", "VM.on = target === player && player.state === 'ground' && !player.vehicle && player.alive && ((ads && zoom < 2) || (player.fpp && !ads));")
rep("  VM.root.position.set(Math.sin(VM.t * 7) * 0.0012 * mv, Math.abs(Math.cos(VM.t * 7)) * -0.0014 * mv - VM.kick * 0.25, VM.kick); VM.root.rotation.set(VM.kick * 1.1, 0, 0); }",
"""  const hipW = adsOn() ? 0 : 1, spr = !adsOn() && (p.rig.curName === 'Rifle_Sprint' || p.rig.curName === 'Run_F') ? 1 : 0; VM.hip = VM.hip == null ? hipW : VM.hip + (hipW - VM.hip) * (1 - Math.exp(-dt * 12)); VM.spr = (VM.spr || 0) + (spr - (VM.spr || 0)) * (1 - Math.exp(-dt * 8)); const hp = VM.hip, sw = (hp * 2.2 + 1) * mv;
  if (hp > 0.5) { h.userData.red.visible = false; h.userData.iron.visible = false; }
  VM.root.position.set(Math.sin(VM.t * 7) * 0.0012 * sw + hp * 0.105, Math.abs(Math.cos(VM.t * 7)) * -0.0014 * sw - VM.kick * 0.25 - hp * 0.085 - VM.spr * 0.05, VM.kick + hp * 0.05);
  VM.root.rotation.set(VM.kick * 1.1 - VM.spr * 0.5, hp * 0.04 + VM.spr * 0.6, VM.spr * 0.3); }""")

# 5) 3. şahıs kamera daha yakın
rep("const dist = player.state === 'air' && target === player ? 7 : ads ? 1.6 : 3.1;", "const dist = player.state === 'air' && target === player ? 7 : ads ? 1.4 : 2.2;")
rep("camOff.set(ads ? 0.55 : 0.6, 0.25, dist).applyQuaternion(q);", "camOff.set(ads ? 0.5 : 0.52, 0.18, dist).applyQuaternion(q);")

# 6) eğilirken ses yok
rep("if (player.stance !== s) play(s === 2 ? 'adim_3' : 'adim_2', player.pos, 0.45, s === 2 ? 0.8 : 1); player.stance = s;", "if (player.downed) return; player.stance = s;")

open(p,'w').write(s); print('ok a')
