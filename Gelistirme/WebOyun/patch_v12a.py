p='site/game.js'; s=open(p).read()
def R(old,new):
    global s
    n=s.count(old); assert n==1, (n, old[:100]); s=s.replace(old,new,1)

# ---------- klipler: kök hareketi (kalçanın ileri kayması) silinir, depar = bacaklar Run_F + üst gövde Rifle_Sprint
R("function clipsFrom(name) { const o = {};", """const LOCO = ['Run_F', 'Walk_F', 'Crouch_Walk_F', 'Prone_Crawl_F'], UPPER = /Spine|Chest|Neck|Head|Shoulder|Arm|Hand|Thumb|Index|Middle|Ring|Little|Pinky/;
function prepClips(name) { const A = ASSETS[name]; if (!A || A._prep) return; A._prep = true; const by = {}; for (const c of A.animations) by[c.name] = c;
  for (const n of LOCO) { const c = by[n]; const t = c?.tracks.find(t => t.name === 'Hips.position'); if (!t) continue; const v = t.values; c.userData = { natZ: Math.abs(v[v.length - 1] - v[2]) / c.duration }; for (let i = 0; i < v.length; i += 3) { v[i] = v[0]; v[i + 2] = v[2]; } }
  const run = by.Run_F, sp = by.Rifle_Sprint; if (run && sp) { const tr = run.tracks.filter(t => !UPPER.test(t.name)).map(t => t.clone()); for (const t of sp.tracks) if (UPPER.test(t.name)) tr.push(t.clone()); const nc = new THREE.AnimationClip('Rifle_Sprint', run.duration, tr); nc.userData = { natZ: run.userData?.natZ }; A.animations[A.animations.indexOf(sp)] = nc; } }
function clipsFrom(name) { prepClips(name); const o = {};""")
# Rig: dünya ölçeği (animasyon hızını gerçek hıza eşlemek için)
R("    this.bones = {}; this.model.traverse(o => { if (o.isBone) this.bones[o.name] = o; });\n  }",
  "    this.bones = {}; this.model.traverse(o => { if (o.isBone) this.bones[o.name] = o; });\n    this.legYaw = 0; this.carry = 'nisan'; this.holstered = false;\n  }\n  natSpeed(n) { const c = this.clips[n]; if (!c?.userData?.natZ) return 0; if (!this.hs) { this.root.updateMatrixWorld(true); this.hs = this.bones.Hips?.parent ? this.bones.Hips.parent.getWorldScale(new V3()).z : 1; } return c.userData.natZ * this.hs; }")

# ---------- silah tutuşu: taşıma modları (nişan / depar / lobi / sırtta), bacak yönü telafisi, dirsek yönü
R("""  const sprint = n === 'Rifle_Sprint' || n === 'Run_F', prone = n.startsWith('Prone'), crouch = n.startsWith('Crouch');
  rig.root.worldToLocal(C.getWorldPosition(_hp));
  _hp.x += rig.side * 0.14; _hp.y += prone ? 0.05 : crouch ? -0.12 : -0.15; _hp.z += prone ? 0.36 : 0.27;
  const pt = clamp(pitch, -0.9, 0.9);
  _he.set(sprint ? 0.62 : -pt, sprint ? -rig.side * 0.55 : 0, sprint ? -rig.side * 0.25 : 0, 'YXZ'); _hq.setFromEuler(_he);""",
"""  const prone = n.startsWith('Prone'), crouch = n.startsWith('Crouch'), ly = rig.legYaw || 0;
  // bacaklar hareket yönüne döndüyse üst gövde nişan yönüne geri döner
  if (Math.abs(ly) > 0.01) for (const bn of ['Spine', 'Chest', 'UpperChest']) if (rig.bones[bn]) boneRotWorld(rig.bones[bn], _yUp, ly / 3);
  const mode = rig.holstered ? 'sirt' : (rig.carry === 'lobi' ? 'lobi' : (n === 'Rifle_Sprint' || rig.carry === 'depar') && !prone ? 'depar' : 'nisan');
  rig.root.worldToLocal(C.getWorldPosition(_hp));
  if (mode === 'sirt') { // silah sırtta, çapraz
    _h1.set(0, -0.02, -0.17).applyAxisAngle(_yUp, ly); _hp.add(_h1);
    _hq.setFromEuler(_he.set(-1.05, ly + rig.side * 0.5, rig.side * 1.25, 'YXZ'));
    _hm.compose(_hp, _hq, _hs).multiply(_hm2.makeTranslation(-rig.gripR.x, -rig.gripR.y, -(rig.gripR.z + rig.wLen * 0.17))); w.matrix.copy(_hm); w.matrixWorldNeedsUpdate = true; w.updateMatrixWorld(true); rig.holdS = null; return; }
  const off = mode === 'lobi' ? _h1.set(rig.side * 0.13, -0.36, 0.2) : mode === 'depar' ? _h1.set(rig.side * 0.12, -0.2, 0.22) : _h1.set(rig.side * 0.14, prone ? 0.05 : crouch ? -0.12 : -0.15, prone ? 0.36 : 0.27);
  _hp.add(off.applyAxisAngle(_yUp, ly));
  const pt = clamp(pitch, -0.9, 0.9);
  if (mode === 'lobi') _he.set(0.42, -rig.side * 0.82, -rig.side * 0.38, 'YXZ'); else if (mode === 'depar') _he.set(0.62, ly - rig.side * 0.55, -rig.side * 0.25, 'YXZ'); else _he.set(-pt, ly, 0, 'YXZ');
  _hq.setFromEuler(_he);""")
R("  armIK(rig, 'Right', w.localToWorld(_h1.copy(rig.gripR))); armIK(rig, 'Left', w.localToWorld(_h1.copy(rig.grip)));\n}",
"""  armIK(rig, 'Right', w.localToWorld(_h1.copy(rig.gripR))); armIK(rig, 'Left', w.localToWorld(_h1.copy(rig.grip)));
  elbowPole(rig, 'Right'); elbowPole(rig, 'Left');
  // sağ el kabzayı kavrar: el yönü silahla aynı (eski el bağlantısının tersi)
  const H2 = rig.bones.Right_Hand; if (H2 && rig.handOffQ) { w.getWorldQuaternion(_hq); _hq.multiply(rig.handOffQ); H2.parent.getWorldQuaternion(_kq).invert(); H2.quaternion.copy(_kq.multiply(_hq)); H2.updateMatrixWorld(true); }
}
const _yUp = new V3(0, 1, 0), _pe = new V3(), _ps = new V3(), _ph = new V3(), _pa = new V3(), _pd = new V3(), _pw = new V3();
function elbowPole(rig, side) { // dirsek aşağı ve dışarı baksın
  const U = rig.bones[side + '_UpperArm'], F = rig.bones[side + '_LowerArm'], H = rig.bones[side + '_Hand']; if (!U || !F || !H) return;
  U.getWorldPosition(_ps); F.getWorldPosition(_pe); H.getWorldPosition(_ph); _pa.subVectors(_ph, _ps); const L = _pa.length(); if (L < 1e-4) return; _pa.divideScalar(L);
  const sgn = side === 'Right' ? rig.side : -rig.side; _pw.set(sgn * 0.55, -1, -0.15).applyQuaternion(rig.root.getWorldQuaternion(_kq)); // istenen dirsek yönü
  _pd.subVectors(_pe, _ps); _pd.addScaledVector(_pa, -_pd.dot(_pa)); _pw.addScaledVector(_pa, -_pw.dot(_pa)); if (_pd.lengthSq() < 1e-8 || _pw.lengthSq() < 1e-8) return; _pd.normalize(); _pw.normalize();
  let ang = Math.acos(clamp(_pd.dot(_pw), -1, 1)); if (_pd.clone().cross(_pw).dot(_pa) < 0) ang = -ang; boneRotWorld(U, _pa, ang); }""")
R("wl.rotation.set(0, -Math.PI / 2, 0); wl.position.set(0.18, -0.02, 0); wl.updateMatrix(); this.handOff = piv.matrix.clone().multiply(wl.matrix);",
  "wl.rotation.set(0, -Math.PI / 2, 0); wl.position.set(0.18, -0.02, 0); wl.updateMatrix(); this.handOff = piv.matrix.clone().multiply(wl.matrix); this.handOffQ = new THREE.Quaternion().setFromRotationMatrix(this.handOff).invert();")

# ---------- oyuncu hareketi (PUBG benzeri): yürü / koş / depar, animasyon hızı = gerçek hız, yana ve geri yürürken bacaklar harekete döner
R("  const sprint = (keys.ShiftLeft || joy.sprint || joy.auto) && my > 0.5 && !mouseDown && !btnHeld.fire && p.stance === 0 && !aimHeld;",
  "  const sprint = (keys.ShiftLeft || joy.sprint || joy.auto) && my > 0.5 && !mouseDown && !btnHeld.fire && p.stance === 0 && !aimHeld && !p.downed, walkT = !sprint && L > 0.05 && (L < 0.55 || keys.AltLeft || keys.ControlLeft);")
R("  const speed = sprint ? 7.2 : p.stance === 1 ? 2.2 : p.stance === 2 ? 1.0 : (aimHeld ? 2.6 : 4.6);\n  p.pos.addScaledVector(move, speed * dt);",
  "  const H = p.holstered, speed = p.stance === 2 ? 1.05 : p.stance === 1 ? (walkT ? 1.5 : 2.5) : sprint ? (H ? 7.0 : 6.3) : aimHeld ? 2.3 : walkT ? 1.9 : (H ? 5.2 : 4.7); p.curSpeed = L > 0.05 ? speed : 0;\n  if (L > 0.05) move.normalize(); p.pos.addScaledVector(move, L > 0.05 ? speed * dt : 0);")
R("  r.root.rotation.y = p.yaw + Math.PI; r.root.rotation.z = p.leanS * 0.28;",
"""  { // bacak yönü: hareket yönüne (en çok 80°), geri giderken animasyon tersine oynar
    let a = 0; p.moveBack = false; if (L > 0.08 && p.stance !== 2 && !sprint) { a = Math.atan2(mx, my); if (my < -0.15) { p.moveBack = true; a = Math.atan2(-mx, -my); } a = clamp(a, -1.4, 1.4); }
    r.legYaw += (a - r.legYaw) * Math.min(1, dt * 9); }
  r.root.rotation.y = p.yaw + Math.PI - r.legYaw; r.root.rotation.z = p.leanS * 0.28;""")
R("""  let clip = 'Rifle_Hold', sp = 1;
  if (!p.onGround) clip = 'Jump_Air';
  else if (p.stance === 2) clip = L > 0.1 ? 'Prone_Crawl_F' : 'Prone_Idle';
  else if (p.stance === 1) clip = L > 0.1 ? 'Crouch_Walk_F' : 'Crouch_Idle';
  else if (p.reload > 0 && L < 0.6) clip = 'Reload_Rifle';
  else if (L > 0.1) { clip = sprint ? 'Rifle_Sprint' : (firing || aimHeld) ? 'Walk_F' : 'Run_F'; sp = my < -0.3 ? -1 : 1; }
  else if (firing) clip = 'Fire_Rifle';
  r.play(clip, 0.18, sp);""",
"""  let clip = H ? 'Idle' : 'Rifle_Hold', sp = 1; const mv = L > 0.08;
  if (!p.onGround) clip = 'Jump_Air';
  else if (p.stance === 2) clip = mv ? 'Prone_Crawl_F' : 'Prone_Idle';
  else if (p.stance === 1) clip = mv ? 'Crouch_Walk_F' : 'Crouch_Idle';
  else if (p.reload > 0 && !mv) clip = 'Reload_Rifle';
  else if (mv) clip = sprint ? (H ? 'Run_F' : 'Rifle_Sprint') : (walkT || firing || aimHeld) ? 'Walk_F' : 'Run_F';
  else if (firing) clip = 'Fire_Rifle';
  if (mv && p.onGround) { const ns = r.natSpeed(clip); if (ns > 0) sp = clamp(p.curSpeed / ns, 0.55, 2.3); if (p.moveBack) sp = -sp; }
  r.carry = sprint ? 'depar' : 'nisan';
  r.play(clip, 0.18, sp);""")
# silahı indir / al
R("function switchGun(g) { if (g === player.gun || player.vehicle) return;",
"""function holster(on) { const p = player; if (!p || !p.alive || p.vehicle || p.state !== 'ground' || p.downed) return; on = on ?? !p.holstered; if (on === p.holstered) return; p.holstered = p.rig.holstered = on; p.reload = 0; if (!on) p.drawT = 0.35; play('esya_al', p.pos, 0.5, on ? 0.8 : 1.1); $('bHol')?.classList.toggle('on', on); msg(on ? 'Silah sırtta · daha hızlı koşarsın' : 'Silah elde', 1.2); updateHud(true); }
function switchGun(g) { if (player.holstered) { holster(false); if (g === player.gun) return; } if (g === player.gun || player.vehicle) return;""")
R("  const trig = (mouseDown || btnHeld.fire) && !p.downed, firing",
  "  if (p.drawT > 0) p.drawT -= dt;\n  if ((mouseDown || btnHeld.fire) && p.holstered) holster(false); // ateşe basınca silah ele alınır\n  const trig = (mouseDown || btnHeld.fire) && !p.downed && !p.holstered && !(p.drawT > 0), firing")
R("function reloadGun() { if (player.downed) return;","function reloadGun() { if (player.downed || player.holstered) return;")
R("VM.on = target === player && player.state === 'ground' && !player.vehicle && player.alive &&","VM.on = target === player && player.state === 'ground' && !player.vehicle && player.alive && !player.holstered &&")
R("if (e.code === 'KeyF') { if (!startAct()) useVehicle(); }","if (e.code === 'KeyF') { if (!startAct()) useVehicle(); } if (e.code === 'KeyX') holster();")
R("tap('bUse', useVehicle);","tap('bUse', useVehicle); tap('bHol', () => holster());")
R("const ED_IDS = ['joy',","const ED_IDS = ['bHol', 'joy',")
R("const ED_N = { joy: 'Joystick',","const ED_N = { bHol: 'Silahı indir', joy: 'Joystick',")
# silah yuvasına tekrar dokununca silahı indir (PUBG gibi)
R("const fn = e => { if (!player) return; if (e.target.closest('.fm') && player.gun === g) toggleFireMode(); else switchGun(g); };",
  "const fn = e => { if (!player) return; if (e.target.closest('.fm') && player.gun === g && !player.holstered) toggleFireMode(); else if (player.gun === g && !player.holstered) holster(true); else switchGun(g); };")
# ağ: sırtta silah bilgisi
R("dn: p.downed ? 1 : 0, rv: NET.rv || null,","dn: p.downed ? 1 : 0, u: p.holstered ? 1 : 0, rv: NET.rv || null,")
R("o.dnTag.visible = !!m.g.dn && !!m.g.al;","o.dnTag.visible = !!m.g.dn && !!m.g.al; o.rig.holstered = !!m.g.u;")
R("{ ...g, dn: g.dn ? 1 : 0,","{ ...g, dn: g.dn ? 1 : 0, u: g.u ? 1 : 0,")

# ---------- lobi: karakter sabit durur, silahı çapraz (hazır) tutar
R("""  l.stage.rotation.y = l.rot; l.rig.mixer.update(dt); leftHandIK(l.rig); l.dog.mixer.update(dt); if (l.mates) for (const o of l.mates.values()) { o.rig.mixer.update(dt); leftHandIK(o.rig); }""",
  """  l.stage.rotation.y = l.rot; const still = r => { r.carry = 'lobi'; if ((r._pt = (r._pt || 0) + dt) < 0.6 || r.curName !== 'Rifle_Hold') r.mixer.update(dt); leftHandIK(r); }; still(l.rig); l.dog.mixer.update(dt); if (l.mates) for (const o of l.mates.values()) still(o.rig);""")
R("""  if (l.emoteT > 0) {} else if (Math.floor(l.t) % 9 === 0 && l.rig.curName !== 'Idle') l.rig.play('Idle', 0.6); else if (Math.floor(l.t) % 9 === 5 && l.rig.curName !== 'Rifle_Hold') l.rig.play('Rifle_Hold', 0.6);""",
  "  if (!(l.emoteT > 0) && l.rig.curName !== 'Rifle_Hold') { l.rig.play('Rifle_Hold', 0.3); l.rig._pt = 0; }")
R("r.play(i % 2 ? 'Idle' : 'Rifle_Hold');","r.play('Rifle_Hold');")

# ---------- karakter adları ve profil
R("[['Erkek', 'Asker'], ['Askim', 'Aşkım']].map(([k, n]) => `<div class=\"tile ${prof.char === k ? 'sel' : ''}\" data-c=\"${k}\"><b>${n}</b>${k === 'Erkek' ? 'Ana karakter' : 'Kadın asker'}</div>`)",
  "[['Erkek', 'Ali'], ['Askim', 'Esma']].map(([k, n]) => `<div class=\"tile ${prof.char === k ? 'sel' : ''}\" data-c=\"${k}\"><b>${n}</b>${k === 'Erkek' ? 'Erkek asker' : 'Kadın asker'}</div>`)")
R("  stats: () => `<h2>İSTATİSTİKLER <button class=\"x\">KAPAT</button></h2>",
"""  prof: () => `<h2>PROFİL <button class="x">KAPAT</button></h2><div class="pfhead"><div class="av big">${esc(prof.name.slice(0, 1).toUpperCase())}</div><div style="flex:1"><label>Oyuncu adı</label><div class="srch"><input type="text" id="pfName" maxlength="16" value="${esc(prof.name)}" autocomplete="off"><button id="pfSave" class="gold">KAYDET</button></div>
    <small>ID ${esc(prof.id)} · Seviye ${prof.level} · ${prof.xp}/${xpFor(prof.level)} XP</small><div class="pb"><i style="width:${Math.min(100, prof.xp / xpFor(prof.level) * 100)}%"></i></div></div></div>
    <label>Karakter</label><div class="grid">${[['Erkek', 'Ali'], ['Askim', 'Esma']].map(([k, n]) => `<div class="tile ${prof.char === k ? 'sel' : ''}" data-c="${k}"><b>${n}</b>${k === 'Erkek' ? 'Erkek asker' : 'Kadın asker'}</div>`).join('')}</div>
    ${PANELS.stats().replace(/<h2>.*?<\\/h2>/, '<h3 style="margin:14px 0 6px">İSTATİSTİKLER</h3>')}`,
  stats: () => `<h2>İSTATİSTİKLER <button class="x">KAPAT</button></h2>""")
R("  for (const t of b.querySelectorAll('[data-c]')) t.onclick = () => { prof.char = t.dataset.c; saveProf(); setLobbyChar(); openPanel('char'); };",
  """  for (const t of b.querySelectorAll('[data-c]')) t.onclick = () => { prof.char = t.dataset.c; saveProf(); setLobbyChar(); openPanel(k); };
  if ($('pfSave')) { const sv = () => { const v = cleanName($('pfName').value); if (!v || v.length < 2) { toast('Ad en az 2 karakter olmalı'); return; } prof.name = v; saveProf(); refreshProfile(); try { pubNow(); } catch {} toast('Ad kaydedildi: ' + v); openPanel('prof'); }; $('pfSave').onclick = sv; $('pfName').addEventListener('keydown', e => { if (e.key === 'Enter') sv(); }); }""")
R("$('profBtn').onclick = () => openPanel('stats');","$('profBtn').onclick = () => openPanel('prof');")

# ---------- arkadaş kareleri: takım üyeleri, yoksa çevrim içi arkadaşlar (dokun = takıma davet)
R("""  s.forEach((b, i) => { const m = mem[i]; b.classList.toggle('full', !!m); b.querySelector('.fn')?.remove();
    if (m) { const d = document.createElement('div'); d.className = 'fn'; d.innerHTML = '<b></b><small></small>'; d.querySelector('b').textContent = m.n; d.querySelector('small').textContent = (m.gid === NET.sq?.leader ? '★ Lider · ' : '') + 'Sv.' + m.lv; b.append(d); } });""",
"""  const onl = Object.keys(FR.list).filter(g => NET.pres.has(g) && !mem.some(m => m.gid === g)).map(g => NET.pres.get(g)); let k = 0;
  s.forEach((b, i) => { const m = mem[i], f = m ? null : onl[k++]; b.classList.toggle('full', !!m); b.classList.toggle('onf', !!f); b.dataset.g = f ? f.gid : ''; b.querySelector('.fn')?.remove();
    if (m || f) { const d = document.createElement('div'); d.className = 'fn'; d.innerHTML = '<i></i><b></b><small></small>'; const v = m || f; d.querySelector('i').textContent = (v.n || '?').slice(0, 1).toUpperCase(); d.querySelector('b').textContent = v.n;
      d.querySelector('small').textContent = m ? (m.gid === NET.sq?.leader ? '★ Lider · ' : '') + 'Sv.' + m.lv : (NET.inv.has(f.gid) ? 'Davet edildi' : '● Çevrim içi · davet et'); b.append(d); } });""")
R("for (const b of document.querySelectorAll('.fslot')) b.onclick = openFriends;",
  "for (const b of document.querySelectorAll('.fslot')) b.onclick = () => { const g = b.dataset.g; if (g && NET.pres.has(g)) { inviteFr(g); setTimeout(slotsUi, 300); } else openFriends(); };")
R("  for (const p of peers) { if (p.kind !== 'viewer') continue; NET.online++;","  setTimeout(() => { try { slotsUi(); } catch {} }, 0);\n  for (const p of peers) { if (p.kind !== 'viewer') continue; NET.online++;")

# ---------- jiroskop: ilk dokunuşta izin, yumuşatma, ölü bölge, canlı durum
R("""  const ang = (screen.orientation && screen.orientation.angle) ?? (window.orientation || 0); const dt = (e.interval || 16) / 1000 * (e.interval > 1 ? 1 : 1000) / 1000 * 1000;
  let yawR, pitR; if (ang === 90) { yawR = rr.beta; pitR = -rr.gamma; } else if (ang === 270 || ang === -90) { yawR = -rr.beta; pitR = rr.gamma; } else { yawR = rr.gamma; pitR = rr.beta; }""",
"""  let ang = (screen.orientation && typeof screen.orientation.angle === 'number') ? screen.orientation.angle : (+window.orientation || 0); if (ang < 0) ang += 360;
  const iv = e.interval || 16, dt = iv > 1 ? iv / 1000 : iv; // Chrome ms, eski iOS saniye verir
  let yawR, pitR; if (ang === 90) { yawR = rr.beta; pitR = -rr.gamma; } else if (ang === 270) { yawR = -rr.beta; pitR = rr.gamma; } else { yawR = rr.gamma; pitR = rr.beta; }
  const dz = v => Math.abs(v || 0) < 0.9 ? 0 : v; gyroS.y = gyroS.y * 0.45 + dz(yawR) * 0.55; gyroS.p = gyroS.p * 0.45 + dz(pitR) * 0.55; yawR = gyroS.y; pitR = gyroS.p;""")
R("let gyroLast = 0;","let gyroLast = 0; const gyroS = { y: 0, p: 0 };\n// iOS izni yalnız bir dokunuşla verilir: jiroskop açıksa ilk dokunuşta iste\nfor (const ev of ['touchend', 'click']) addEventListener(ev, () => { if (settings.gyroMode !== 'kapali' && !gyroOk) enableGyro(); }, { passive: true });")
R("const on = settings.gyroMode === 'her' || (settings.gyroMode === 'nisan' && aimHeld); if (!on) return;","const on = settings.gyroMode === 'her' || (settings.gyroMode === 'nisan' && (aimHeld || adsOn())); if (!on) return;")
R("<p id=\"gyroInfo\" style=\"font-size:14px;opacity:.8\">${gyroInfo}</p>`,",
  "<p id=\"gyroInfo\" style=\"font-size:14px;opacity:.8\">${gyroInfo}</p><p style=\"font-size:14px\">${performance.now() - gyroLast < 1500 ? '<b style=\"color:#6fdc7a\">● Sensör çalışıyor</b>' : settings.gyroMode === 'kapali' ? '' : '<b style=\"color:#ffb347\">● Sensörden veri gelmiyor: maçta telefonu oynat; gelmezse Safari ayarlarında Hareket ve Yön erişimini aç.</b>'}</p>`,")

# ---------- çoklu dokunuş: her parmak ayrı izlenir; bir buton diğerlerini bozmaz
R("const lookT = { id: null, x: 0, y: 0 };","const lookT = { id: null, x: 0, y: 0 }, lookTs = new Map();")
R("  $('look').addEventListener('touchstart', e => { const t = e.changedTouches[0]; lookT.id = t.identifier; lookT.x = t.clientX; lookT.y = t.clientY; e.preventDefault(); }, { passive: false });",
  "  $('look').addEventListener('touchstart', e => { for (const t of e.changedTouches) lookTs.set(t.identifier, { x: t.clientX, y: t.clientY }); e.preventDefault(); }, { passive: false });")
R("    else if (t.identifier === lookT.id || btnHeld.lookId === t.identifier) { look(t.clientX - lookT.x, t.clientY - lookT.y, 0.0048); lookT.x = t.clientX; lookT.y = t.clientY; } } }, { passive: false });",
  "    else { const L = lookTs.get(t.identifier); if (L) { look(t.clientX - L.x, t.clientY - L.y, 0.0048); L.x = t.clientX; L.y = t.clientY; } } } if (!e.target.closest?.('#pbox, .box, input, textarea')) e.preventDefault(); }, { passive: false });")
R("if (t.identifier === lookT.id) lookT.id = null; } };","lookTs.delete(t.identifier); } };")
R("if (alsoLook) { const t = e.changedTouches[0]; lookT.id = t.identifier; lookT.x = t.clientX; lookT.y = t.clientY; }","if (alsoLook) for (const t of e.changedTouches) lookTs.set(t.identifier, { x: t.clientX, y: t.clientY });")
R("    b.addEventListener('touchend', e => { btnHeld[key] = false; b.classList.remove('on'); e.preventDefault(); }, { passive: false }); };",
  "    const up = e => { if (e.touches && [...e.touches].some(t => t.target === b || b.contains(t.target))) return; btnHeld[key] = false; b.classList.remove('on'); e.preventDefault(); }; b.addEventListener('touchend', up, { passive: false }); b.addEventListener('touchcancel', up, { passive: false }); };")
R("  J.addEventListener('touchstart', e => { const t = e.changedTouches[0]; joy.id = t.identifier;",
  "  for (const ev of ['gesturestart', 'gesturechange', 'gestureend']) document.addEventListener(ev, e => e.preventDefault(), { passive: false });\n  J.addEventListener('touchstart', e => { if (joy.id != null) return; const t = e.changedTouches[0]; joy.id = t.identifier;")
open(p,'w').write(s); print('ok')
