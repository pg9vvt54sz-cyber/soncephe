p='site/game.js'; s=open(p).read()
def R(a,b,n=1):
    global s
    c=s.count(a); assert c==n,(c,a[:90]); s=s.replace(a,b)
# --- hasar
R("[0.22, 0.3, 0.42][settings.diff]","[0.15, 0.21, 0.3][settings.diff]")
R("z.atk = 1.2; t.damage(z.type === 'guclu' ? 30 : 14, z, z.pos, 'zombi');","z.atk = 1.6; t.damage((z.type === 'guclu' ? 16 : 7) * (t === player ? 1 : 1.6), z, z.pos, 'zombi');")
# --- silah tutuşu: el kundağı noktası
R("    const w = normalized(wName, {}); this.root.updateMatrixWorld(true);",
  "    const w = normalized(wName, {}); this.root.updateMatrixWorld(true);\n    w.updateMatrixWorld(true); { const bb = new THREE.Box3().setFromObject(w).applyMatrix4(w.matrixWorld.clone().invert()); this.grip = new V3((bb.min.x + bb.max.x) / 2, bb.min.y + (bb.max.y - bb.min.y) * 0.3 - 0.035, bb.min.z + (bb.max.z - bb.min.z) * IK_GRIP); }")
ik = """
// ------------------------------------------------------------------ gerçekçi silah tutuşu: sol el silahın el kundağında (iki kemikli IK)
var IK_GRIP = 0.68;
const IK_CLIPS = new Set(['Rifle_Hold', 'Fire_Rifle', 'Walk_F', 'Run_F', 'Crouch_Idle', 'Crouch_Walk_F', 'Prone_Idle', 'Prone_Crawl_F', 'Idle', 'Jump_Air', 'Rifle_Sprint']);
const _ka = new V3(), _kb = new V3(), _kc = new V3(), _kt = new V3(), _k1 = new V3(), _k2 = new V3(), _kx = new V3(), _kq = new THREE.Quaternion(), _kq2 = new THREE.Quaternion();
function boneRotWorld(bone, axisW, ang) { if (!(Math.abs(ang) > 1e-5)) return; bone.parent.getWorldQuaternion(_kq).invert(); _kx.copy(axisW).applyQuaternion(_kq).normalize(); bone.quaternion.premultiply(_kq2.setFromAxisAngle(_kx, ang)); bone.updateMatrixWorld(true); }
function leftHandIK(rig) {
  const U = rig.bones.Left_UpperArm, F = rig.bones.Left_LowerArm, H = rig.bones.Left_Hand, w = rig.weaponModel;
  if (!U || !F || !H || !w || !rig.grip || !IK_CLIPS.has(rig.curName) || rig.weapon?.visible === false) return;
  rig.root.updateMatrixWorld(true); U.getWorldPosition(_ka); F.getWorldPosition(_kb); H.getWorldPosition(_kc); w.localToWorld(_kt.copy(rig.grip));
  const lab = _ka.distanceTo(_kb), lcb = _kb.distanceTo(_kc), dat = _ka.distanceTo(_kt); if (dat > (lab + lcb) * 1.4 || lab < 1e-4 || lcb < 1e-4) return; // ulaşamıyorsa animasyonu bozma
  const lat = clamp(dat, Math.abs(lab - lcb) + 1e-3, (lab + lcb) * 0.999);
  // 1) dirsek açısı: omuz-el mesafesi hedefe eşit olsun
  const ba = _k1.subVectors(_ka, _kb).normalize(), bc = _k2.subVectors(_kc, _kb).normalize(); const babc0 = Math.acos(clamp(ba.dot(bc), -1, 1));
  const babc1 = Math.acos(clamp((lat * lat - lab * lab - lcb * lcb) / (-2 * lab * lcb), -1, 1));
  const axis0 = new V3().crossVectors(_kc.clone().sub(_ka), _kb.clone().sub(_ka)); if (axis0.lengthSq() < 1e-10) axis0.set(1, 0, 0);
  boneRotWorld(F, axis0.normalize(), babc1 - babc0);
  // 2) omuz: eli hedefe çevir
  H.getWorldPosition(_kc); const ac = _k1.subVectors(_kc, _ka).normalize(), at = _k2.subVectors(_kt, _ka).normalize(); const ang = Math.acos(clamp(ac.dot(at), -1, 1)); const axis1 = new V3().crossVectors(ac, at);
  if (axis1.lengthSq() > 1e-12) boneRotWorld(U, axis1.normalize(), ang);
}
"""
R("\n// ------------------------------------------------------------------ dünya\n", ik + "\n// ------------------------------------------------------------------ dünya\n")
R("if (d < 180 && u._mt >= step) { u.rig.mixer.update(u._mt); u._mt = 0; }","if (d < 180 && u._mt >= step) { u.rig.mixer.update(u._mt); u._mt = 0; if (d < 45 && u.alive) leftHandIK(u.rig); }")
R("    o.rig.mixer.update(dt); }\n  for (const [k, o] of NET.mates)","    o.rig.mixer.update(dt); if (!o.dead) leftHandIK(o.rig); }\n  for (const [k, o] of NET.mates)")
R("l.stage.rotation.y = l.rot; l.rig.mixer.update(dt); l.dog.mixer.update(dt); if (l.mates) for (const o of l.mates.values()) o.rig.mixer.update(dt);",
  "l.stage.rotation.y = l.rot; l.rig.mixer.update(dt); leftHandIK(l.rig); l.dog.mixer.update(dt); if (l.mates) for (const o of l.mates.values()) { o.rig.mixer.update(dt); leftHandIK(o.rig); }")
# --- duruş: yumuşak kamera yüksekliği ve ses
R("  const eyeH = target.stance === 2 ? 0.55 : target.stance === 1 ? 1.25 : 1.6;",
  "  const eyeW = target.stance === 2 ? 0.55 : target.stance === 1 ? 1.25 : 1.6; target.eyeS = target.eyeS == null ? eyeW : target.eyeS + (eyeW - target.eyeS) * (1 - Math.exp(-dt * 9)); const eyeH = target.eyeS;")
R("function setStance(s) { if (!player.alive || player.vehicle || player.state !== 'ground') return; player.stance = s;",
  "function setStance(s) { if (!player.alive || player.vehicle || player.state !== 'ground') return; if (player.stance !== s) play(s === 2 ? 'adim_3' : 'adim_2', player.pos, 0.45, s === 2 ? 0.8 : 1); player.stance = s;")
# --- gece görüşü
R("let flashlight = null, lightOn = false;",
  """let flashlight = null, lightOn = false, nvgOn = false; const nvgLight = new THREE.HemisphereLight(0xd8ffd8, 0x203020, 0); scene.add(nvgLight);
function toggleNvg(force) { const on = force === undefined ? !nvgOn : force; if (on && state !== 'game') return; nvgOn = on; $('nvg').classList.toggle('on', on); $('bNvg').classList.toggle('on', on); applyQuality(); if (force === undefined) { play('esya_al', null, 0.5, 1.6); msg(on ? 'Gece görüşü açık (N)' : 'Gece görüşü kapalı', 1); } }""")
R("  const f = STIL[settings.stil]?.[1] || 'none'; canvas.style.filter = f === 'none' ? '' : f;",
  "  const f = typeof nvgOn !== 'undefined' && nvgOn ? 'grayscale(1) sepia(1) hue-rotate(62deg) saturate(4.2) brightness(1.12) contrast(1.28)' : STIL[settings.stil]?.[1] || 'none'; canvas.style.filter = f === 'none' ? '' : f;")
R("if (e.code === 'KeyL') toggleLight();","if (e.code === 'KeyL') toggleLight(); if (e.code === 'KeyN') toggleNvg();")
R("tap('bLight', toggleLight);","tap('bLight', toggleLight); tap('bNvg', () => toggleNvg());")
R("  updateHud(false);\n  if (state === 'game' && keys.Escape) {}","  nvgLight.intensity = nvgOn ? 0.5 + 3.4 * darkness() : 0;\n  updateHud(false);\n  if (state === 'game' && keys.Escape) {}")
R("lightOn = false; units.bots = []; units.zombies = []; player = null; dog = null;","lightOn = false; toggleNvg(false); units.bots = []; units.zombies = []; player = null; dog = null;")
# --- gerçek oyuncular katılınca bot sayısı azalır
R("  const nBots = TOUCH ? 16 : 24;","  const realN = NET.sq ? sqMembers().length : 1, nBots = Math.max(8, (TOUCH ? 16 : 24) - (realN - 1) * 4); if (realN > 1) feed(`Takımda ${realN} gerçek oyuncu · düşman sayısı ${nBots}`);")
# --- HUD düzenleyici: takım paneli, mini harita, gece görüşü
R("'bScope', 'bBag'];","'bScope', 'bBag', 'bNvg', 'teamBox', 'mm'];")
R("bKnife: 'Bıçak', bBag: 'Çanta' };","bKnife: 'Bıçak', bBag: 'Çanta', bNvg: 'Gece görüşü', teamBox: 'Takım paneli', mm: 'Mini harita' };")
open(p,'w').write(s); print('js ok')

p='site/index.html'; s=open(p).read()
R('<div class="team">','<div class="team" id="teamBox">')
R('<canvas class="mm p" id="mm"','<div id="nvg"><b>GECE GÖRÜŞÜ</b></div>\n  <canvas class="mm p" id="mm"')
i=s.index('<button class="tb tc p " id="bLight"'); j=s.index('</button>', i)+9
s=s[:j]+'\n  <button class="tb tc p " id="bNvg" aria-label="Gece görüşü" style="--sz:42px;right:calc(318px + env(safe-area-inset-right));bottom:calc(199px + env(safe-area-inset-bottom))"><svg class="ic" viewBox="0 0 48 48" aria-hidden="true"><path d="M6 20c0-3 2-5 5-5h26c3 0 5 2 5 5v9c0 2-2 4-4 4h-7l-3-4h-8l-3 4h-7c-2 0-4-2-4-4z" fill="#fff"/><circle cx="16" cy="24" r="4.5" fill="#3be06a"/><circle cx="32" cy="24" r="4.5" fill="#3be06a"/><path d="M14 15l3-6h14l3 6" fill="none" stroke="#fff" stroke-width="3"/></svg></button>'+s[j:]
css = """
/* v10: gece görüşü, düzenlenebilir takım paneli */
#nvg{position:absolute;inset:0;pointer-events:none;display:none;background:radial-gradient(ellipse 62% 74% at 50% 50%,transparent 58%,rgba(0,18,4,.92) 100%),repeating-linear-gradient(0deg,rgba(0,0,0,.16) 0 1px,transparent 1px 3px);animation:nvgn .12s steps(2) infinite}
#nvg.on{display:block}
#nvg b{position:absolute;left:50%;top:calc(46px + env(safe-area-inset-top));transform:translateX(-50%);font:700 11px Oswald;letter-spacing:.3em;color:#7dff9a;opacity:.8;text-shadow:0 0 6px #3be06a}
@keyframes nvgn{0%{background-position:0 0,0 0}100%{background-position:0 0,0 1px}}
#bNvg.on{box-shadow:0 0 0 3px #3be06a,0 0 14px #3be06a}
body.editing #teamBox{pointer-events:auto;background:rgba(0,0,0,.25)}
"""
R("</style>", css+"</style>")
open(p,'w').write(s); print('html ok')
