p='game.js'; s=open(p,encoding='utf-8').read()
def rep(a,b,cnt=1):
    global s
    n=s.count(a); assert n==cnt,(n,a[:90]); s=s.replace(a,b)
# tuşlar: Q/E eğilme, araç F
rep("if (e.code === 'KeyH') useMed(); if (e.code === 'KeyE') useVehicle();","if (e.code === 'KeyH') useMed(); if (e.code === 'KeyF') useVehicle(); if (e.code === 'KeyQ') leanTo(-1); if (e.code === 'KeyE') leanTo(1); if (e.code === 'KeyK') knife(); if (e.code === 'Tab') { e.preventDefault(); openBag(); }")
rep("Space zıpla/paraşüt · G bomba · H sağlık · E araca bin · V kamera","Space zıpla/paraşüt · Q/E sola/sağa eğil · K bıçak · Tab çanta · G bomba · H sağlık · F araca bin · V kamera")
rep("tap('bScope', cycleScope); tap('bMode', toggleFireMode);","tap('bScope', cycleScope); tap('bLeanL', () => leanTo(-1)); tap('bLeanR', () => leanTo(1)); tap('bKnife', knife); tap('bBag', openBag);")
# silah yuvaları: dokun = silah değiştir; seçili silahın üst sekmesi = atış modu
a=s.index("for (const [id, fn] of [['s1', () => switchGun('M416')]"); b=s.index('\n',a)+1
s=s[:a]+'''for (const [id, g] of [['s1', 'M416'], ['s2', 'AKM']]) { const fn = e => { if (!player) return; if (e.target.closest('.fm') && player.gun === g) toggleFireMode(); else switchGun(g); };
  $(id).addEventListener('click', fn); $(id).addEventListener('touchstart', e => { fn(e); e.preventDefault(); }, { passive: false }); }
for (const [id, fn] of [['sMed', () => useMed()], ['sNade', () => nade()], ['bSpk', () => { settings.muted = !settings.muted; saveSet(); applySettings(); }], ['bMic', () => msg('Sesli sohbet çevrim içi sunucu gerektirir; mikrofon açılmadı.', 2.5)]]) { $(id).addEventListener('click', fn); $(id).addEventListener('touchstart', e => { fn(); e.preventDefault(); }, { passive: false }); }
'''+s[b:]
rep("""function scopeBtn() { if (player) $('bScope').innerHTML = 'DÜRBÜN<br>' + SCOPES[player.scope][2]; }
function toggleFireMode() { if (!player) return; player.auto = !player.auto; $('bMode').textContent = player.auto ? 'OTO' : 'TEK'; msg(player.auto ? 'Atış modu: otomatik' : 'Atış modu: tek atış', 1); }""",
"""function scopeBtn() { if (player) $('bScopeT').textContent = SCOPES[player.scope][2]; }
function updateFm() { for (const f of document.querySelectorAll('.ws .fm')) f.innerHTML = (player?.auto === false ? 'Tek' : 'Oto') + ' <span>&#x21E2;</span>'; }
function toggleFireMode() { if (!player) return; player.auto = !player.auto; updateFm(); msg(player.auto ? 'Atış modu: otomatik' : 'Atış modu: tek atış', 1); }
function leanTo(d) { if (!player || player.vehicle || player.state !== 'ground' || !player.alive) return; player.lean = player.lean === d ? 0 : d; $('bLeanL').classList.toggle('on', player.lean === -1); $('bLeanR').classList.toggle('on', player.lean === 1); }
function knife() { const p = player; if (!p || !p.alive || p.vehicle || p.state !== 'ground' || p.knifeT > 0) return; p.knifeT = 0.8; p.rig.play('Knife_Attack', 0.08, 1.4, true); p.animLock = 0.6; play('bicak', p.pos, 0.8);
  const f = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)); let hit = null, bd = 2.3;
  for (const u of allUnits()) { if (u === p || !u.alive) continue; const d = new V3().subVectors(u.pos, p.pos); d.y = 0; const L = d.length(); if (L < bd && d.normalize().dot(f) > 0.45) { bd = L; hit = u; } }
  if (hit) { const done = hit.damage(60, p, p.pos, 'bicak'); p.dmgDone += done; impact(hit.pos.clone().add(new V3(0, 1.2, 0)), 'et'); hitMarker(!hit.alive); } }
function openBag() { const p = player; if (!p || state !== 'game') return; const r = () => { panel(`<h2>ÇANTA <button class="x">KAPAT</button></h2>
  <div class="grid"><div class="tile ${p.gun === 'M416' ? 'sel' : ''}"><b>M416</b>${p.ammo.M416[0]} / ${p.ammo.M416[1]} mermi</div><div class="tile ${p.gun === 'AKM' ? 'sel' : ''}"><b>AKM</b>${p.ammo.AKM[0]} / ${p.ammo.AKM[1]} mermi</div>
  <div class="tile"><b>İlk yardım × ${p.meds}</b><button data-bag="med" ${p.meds && p.hp < 100 ? '' : 'disabled'} style="margin-top:6px">KULLAN</button></div><div class="tile"><b>El bombası × ${p.nades}</b>Bomba butonuyla at</div>
  <div class="tile"><b>Kask Sv.${p.helmet.lvl}</b>Dayanıklılık ${Math.round(p.helmet.dur)}%${settings.hideHelmet ? ' · gizli' : ''}</div><div class="tile"><b>Zırh</b>${Math.round(p.armor * 2)}%</div></div>
  <h3 style="margin:14px 0 6px">Dürbünler</h3><div class="row">${p.scopes.map(k => `<button data-sc="${k}" class="${p.scope === k ? 'gold' : ''}">${SCOPES[k][0]}</button>`).join('')}</div><p><small>Çanta açıkken oyun devam eder.</small></p>`);
  for (const b of $('pbox').querySelectorAll('[data-sc]')) b.onclick = () => { p.scope = b.dataset.sc; scopeBtn(); r(); };
  $('pbox').querySelector('[data-bag]')?.addEventListener('click', () => { useMed(); r(); }); }; r(); }""")
rep("this.scopes = ['demir', 'kirmizi']; this.scope = 'kirmizi'; this.auto = true; this.kick = 0; this.trigPrev = false;",
    "this.scopes = ['demir', 'kirmizi']; this.scope = 'kirmizi'; this.auto = true; this.kick = 0; this.trigPrev = false; this.lean = 0; this.leanS = 0; this.knifeT = 0;")
rep("state = 'game'; showScr('hud'); scopeBtn(); $('bMode').textContent = 'OTO'; updateHud(true);","state = 'game'; showScr('hud'); scopeBtn(); updateFm(); $('bLeanL').classList.remove('on'); $('bLeanR').classList.remove('on'); updateHud(true);")
# araç butonu
rep("v.snd?.set(null, 0.15, 0.6); $('bUse').textContent = 'BİN'; return; }","v.snd?.set(null, 0.15, 0.6); $('bUseT').textContent = 'BİN'; return; }")
rep("player.vehicle = v; player.rig.root.visible = false; $('bUse').textContent = 'İN';","player.vehicle = v; player.lean = 0; player.rig.root.visible = false; $('bUseT').textContent = 'İN';")
rep("$('bUse').classList.toggle('dim', !(near || p.vehicle));","$('bUse').classList.toggle('ctxoff', !(near || p.vehicle)); if (!p.vehicle) $('bUseT').textContent = 'BİN';")
# eğilme: yumuşak geçiş + karakter eğimi
rep("  // karakter yönü: kamerayla aynı\n  r.root.rotation.y = p.yaw + Math.PI;",
    "  // karakter yönü: kamerayla aynı; eğilme (Q/E)\n  if (sprint && p.lean) leanTo(p.lean); p.knifeT -= dt; p.leanS += (p.lean - p.leanS) * Math.min(1, dt * 10);\n  r.root.rotation.y = p.yaw + Math.PI; r.root.rotation.z = p.leanS * 0.28;")
# kamera: nişan her zaman birinci şahıs + eğilme
rep("if ((player.fpp || zoom >= 2) && target === player && player.state === 'ground') {","VM.on = ads && zoom < 2 && target === player;\n  if ((player.fpp || ads) && target === player && player.state === 'ground') {")
rep("camera.quaternion.copy(q); player.rig.root.visible = false; return; }","camera.quaternion.copy(q); applyLean(q); player.rig.root.visible = false; return; }")
rep("  camera.position.copy(camTarget).addScaledVector(dir, d); camera.quaternion.copy(q);\n}","  camera.position.copy(camTarget).addScaledVector(dir, d); camera.quaternion.copy(q); applyLean(q);\n}\nfunction applyLean(q) { const l = player?.leanS || 0; if (Math.abs(l) < 0.01) return; camera.position.addScaledVector(new V3(1, 0, 0).applyQuaternion(q), l * 0.42); camera.quaternion.multiply(new THREE.Quaternion().setFromAxisAngle(new V3(0, 0, 1), -l * 0.13)); }")
rep("function updateCamera(dt) {\n  let target = player;","function updateCamera(dt) {\n  let target = player; VM.on = false;")
# geri tepme: silah modeli
rep("      play(GUNS[p.gun].snd, null, 0.75, rand(0.95, 1.05)); p.pitch = Math.min(1, p.pitch + kick);","      if (VM.on) vmShot();\n      play(GUNS[p.gun].snd, null, 0.75, rand(0.95, 1.05)); p.pitch = Math.min(1, p.pitch + kick);")
# çizim: silah görünümü ikinci geçişte
rep("  renderer.render(scene, camera);\n}","  renderer.render(scene, camera);\n  if (VM.on && state === 'game' && player?.alive) { vmUpdate(dt); renderer.autoClear = false; renderer.clearDepth(); renderer.render(vmScene, vmCam); renderer.autoClear = true; }\n}")
rep("function resize() { const w = innerWidth, h = innerHeight; renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix();",
    "function resize() { const w = innerWidth, h = innerHeight; renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix(); if (typeof vmCam !== 'undefined') { vmCam.aspect = w / h; vmCam.updateProjectionMatrix(); }")
# ses kapatma
rep("  if (master) master.gain.value = settings.vol;","  if (master) master.gain.value = settings.muted ? 0 : settings.vol; $('bSpk')?.classList.toggle('off', !!settings.muted);")
# düzenleyici listesi
rep("const ED_IDS = ['joy', 'bAuto', 'bFire2', 'bFire', 'bAim', 'bJump', 'bCrouch', 'bProne', 'bReload', 'bNade', 'bUse', 'bCam', 'bLight', 'bScope', 'bMode'];",
    "const ED_IDS = ['joy', 'bAuto', 'bFire2', 'bFire', 'bAim', 'bLeanL', 'bLeanR', 'bJump', 'bCrouch', 'bProne', 'bReload', 'bKnife', 'bNade', 'bUse', 'bCam', 'bLight', 'bScope', 'bBag'];")
rep("bLight: 'Fener', bScope: 'Dürbün', bMode: 'Atış modu' };","bLight: 'Fener', bScope: 'Dürbün', bLeanL: 'Sola eğil', bLeanR: 'Sağa eğil', bKnife: 'Bıçak', bBag: 'Çanta' };")
# ---- birinci şahıs silah görünümü (kırmızı nokta / demir nişangâh)
rep("// ------------------------------------------------------------------ silah\n","""// ------------------------------------------------------------------ birinci şahıs nişan görünümü (silah + nişangâh modeli)
const vmScene = new THREE.Scene(), vmCam = new THREE.PerspectiveCamera(50, innerWidth / innerHeight, 0.01, 10);
vmScene.add(new THREE.HemisphereLight(0xfff0e0, 0x3a3530, 1.5)); { const l = new THREE.DirectionalLight(0xffe4c8, 2.2); l.position.set(1.5, 2, 1); vmScene.add(l); }
const VM = { on: false, root: new THREE.Group(), guns: {}, kick: 0, t: 0, flashT: 0 }; vmScene.add(VM.root);
const vmMat = new THREE.MeshStandardMaterial({ color: 0x1a1b1d, roughness: 0.5, metalness: 0.55 });
function rrect(path, x, y, w, h, r) { path.moveTo(x + r, y); path.lineTo(x + w - r, y); path.quadraticCurveTo(x + w, y, x + w, y + r); path.lineTo(x + w, y + h - r); path.quadraticCurveTo(x + w, y + h, x + w - r, y + h); path.lineTo(x + r, y + h); path.quadraticCurveTo(x, y + h, x, y + h - r); path.lineTo(x, y + r); path.quadraticCurveTo(x, y, x + r, y); return path; }
function makeRedDot() { const g = new THREE.Group(), sh = rrect(new THREE.Shape(), -0.032, -0.028, 0.064, 0.056, 0.014); sh.holes.push(rrect(new THREE.Path(), -0.026, -0.021, 0.052, 0.043, 0.009));
  const fr = new THREE.Mesh(new THREE.ExtrudeGeometry(sh, { depth: 0.014, bevelEnabled: true, bevelSize: 0.0015, bevelThickness: 0.0015, bevelSegments: 2 }), vmMat); fr.position.z = -0.007; g.add(fr);
  const base = new THREE.Mesh(new THREE.BoxGeometry(0.05, 0.014, 0.07), vmMat); base.position.set(0, -0.034, -0.02); g.add(base);
  const lens = new THREE.Mesh(new THREE.PlaneGeometry(0.052, 0.043), new THREE.MeshBasicMaterial({ color: 0x8fc8ff, transparent: true, opacity: 0.12, depthWrite: false })); g.add(lens);
  g.position.set(0, 0, -0.3); return g; }
function makeIron() { const g = new THREE.Group(); const rear = new THREE.Mesh(new THREE.TorusGeometry(0.0065, 0.0028, 8, 24), vmMat); rear.position.set(0, 0, -0.17); g.add(rear);
  const rb = new THREE.Mesh(new THREE.BoxGeometry(0.02, 0.022, 0.012), vmMat); rb.position.set(0, -0.017, -0.17); g.add(rb);
  const post = new THREE.Mesh(new THREE.BoxGeometry(0.0028, 0.018, 0.004), vmMat); post.position.set(0, -0.009, -0.62); g.add(post);
  const hood = new THREE.Mesh(new THREE.TorusGeometry(0.014, 0.0022, 8, 24, Math.PI), vmMat); hood.position.set(0, -0.006, -0.62); g.add(hood);
  const fb = new THREE.Mesh(new THREE.BoxGeometry(0.012, 0.03, 0.01), vmMat); fb.position.set(0, -0.032, -0.62); g.add(fb); return g; }
function vmGun(name) { if (VM.guns[name]) return VM.guns[name]; const holder = new THREE.Group(), g = normalized(name, { shadow: false }); g.rotation.y = Math.PI; holder.add(g); g.updateMatrixWorld(true);
  const b = new THREE.Box3().setFromObject(g); g.position.set(-(b.min.x + b.max.x) / 2, -0.04 - b.max.y * 0.92, -0.1 - b.max.z);
  g.traverse(o => { if (o.isMesh) { o.castShadow = o.receiveShadow = false; } });
  const fl = new THREE.Sprite(new THREE.SpriteMaterial({ map: flashTex, transparent: true, blending: THREE.AdditiveBlending, depthWrite: false })); fl.position.set(0, -0.045, -0.12 - (b.max.z - b.min.z)); fl.scale.setScalar(0.16); fl.visible = false; holder.add(fl);
  holder.userData.flash = fl; holder.userData.red = makeRedDot(); holder.userData.iron = makeIron(); holder.add(holder.userData.red, holder.userData.iron); VM.guns[name] = holder; return holder; }
function vmShot() { VM.kick = Math.min(VM.kick + 0.016, 0.04); VM.flashT = 0.05; }
function vmUpdate(dt) { const p = player, h = vmGun(p.gun); if (VM.gun !== h) { if (VM.gun) VM.root.remove(VM.gun); VM.root.add(h); VM.gun = h; }
  h.userData.red.visible = p.scope === 'kirmizi'; h.userData.iron.visible = p.scope === 'demir';
  VM.t += dt; VM.kick *= Math.exp(-dt * 13); VM.flashT -= dt; h.userData.flash.visible = VM.flashT > 0; if (VM.flashT > 0) h.userData.flash.material.rotation = Math.random() * 6;
  const mv = Math.hypot(joy.x + ((keys.KeyD ? 1 : 0) - (keys.KeyA ? 1 : 0)), joy.y + ((keys.KeyW ? 1 : 0) - (keys.KeyS ? 1 : 0))) > 0.1 ? 1 : 0;
  VM.root.position.set(Math.sin(VM.t * 7) * 0.0012 * mv, Math.abs(Math.cos(VM.t * 7)) * -0.0014 * mv - VM.kick * 0.25, VM.kick); VM.root.rotation.set(VM.kick * 1.1, 0, 0); }

// ------------------------------------------------------------------ silah
""")
open(p,'w',encoding='utf-8').write(s); print('js ok')
