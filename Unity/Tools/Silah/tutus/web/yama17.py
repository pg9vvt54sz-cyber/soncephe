import re
s=open('game_v16.js').read()
def R(a,b,n=1):
    global s
    c=s.count(a); assert c==n, (c,a[:90]); s=s.replace(a,b)
R("import { buildHouse, makeMaterials } from './evler.js';","import { buildHouse, makeMaterials } from './evler.js';\nimport * as KV from './kavrama.js';\nconst SILAH = KV.SILAH, UZUN = ['M416', 'AKM', 'M16', 'VZ61', 'R870', 'M60', 'KSR29'];")
R("'Tererist', 'Zombi', 'AKM', 'M1911', 'Harabe_Apt_3'","'Tererist', 'Zombi', 'AKM', 'M1911', 'M16', 'VZ61', 'R870', 'M60', 'KSR29', 'Bicak', 'ElBombasi', 'Harabe_Apt_3'")
R("M416: ['m', 0.92], AKM","M416: ['m', 0.82], AKM")
R("'ates_m416', 'ates_akm', 'ates_tabanca', 'sarjor_degistir'","'ates_m416', 'ates_akm', 'ates_tabanca', 'ates_m16', 'ates_keskin', 'ates_pompali', 'ates_makineli', 'sarjor_degistir'")
R("  const [m, v] = SIZE[name] || ['m', 1];\n","  const ham = !SIZE[name] && SILAH[name]; // yeni silahlar gerçek ölçüde ve silah uzayında: ortalanmaz\n  const [m, v] = SIZE[name] || ['m', 1];\n")
R("  src.scale.multiplyScalar(s);\n","  if (!ham) src.scale.multiplyScalar(s);\n")
R("  src.position.x -= c.x; src.position.z -= c.z; src.position.y -= b2.min.y;\n","  if (!ham) { src.position.x -= c.x; src.position.z -= c.z; src.position.y -= b2.min.y; }\n")
R("this.legYaw = 0; this.carry = 'nisan'; this.holstered = false;","this.legYaw = 0; this.carry = 'nisan'; this.holstered = false; this.muz = new V3(); if (KV.KAR[name]) KV.kur(this, name);")
# silah takma
a=s.index("  attachWeapon(wName) {"); b=s.index("  attachHelmet() {")
s=s[:a]+"""  // anim: eski silah sırta gider, yenisi sırttan/kılıftan ele gelir. Tutuş profili ve el pozları silahla birlikte değişir (kavrama.js)
  attachWeapon(wName, anim = false) { if (!this.T || !ASSETS[wName]) return; const T = this.T; let l = anim ? [...T.tasi.filter(x => x !== wName).slice(-2), wName] : [wName]; if (this.yuvalar) l = this.yuvalar.filter(x => ASSETS[x]); if (!l.includes(wName)) l.push(wName);
    const o = KV.silahTak(this, wName, normalized, anim); KV.tasinan(this, l, normalized, x => !!ASSETS[x]); this.weapon = this.weaponModel = o.w; this.pistol = SILAH[wName].tur === 'tabanca'; this.muz.set(...SILAH[wName].muz); if (!anim) KV.tutus(this, 0, 0.016); }
"""+s[b:]
# eski tutuş kodunu çıkar
a=s.index("// ------------------------------------------------------------------ gerçekçi silah tutuşu: sol el silahın"); b=s.index("// ------------------------------------------------------------------ dünya\n")
s=s[:a]+"""// ------------------------------------------------------------------ silah tutuşu (ayrıntısı kavrama.js, el/parmak verisi tutus.js)
function holdWeapon(rig, pitch = 0, dt = 1 / 60, lod = 0) { if (!rig.T) return; const e = KV.EL_ISI[rig.curName]; if (e && !rig.T.esya[e] && ASSETS[e]) KV.esyaTak(rig, e, normalized); KV.tutus(rig, pitch, dt, lod); }
const silahAd = g => SILAH[g]?.ad || g;
// ölenin silahı yere düşer; bot silahları alınabilir
const dusen = [];
function silahDusur(u, alinir) { const ad = u.rig.T?.ad, d = ad && KV.birak(u.rig, scene, groundAt(u.pos.x, u.pos.z, u.pos.y + 0.3)); u.rig.weapon = u.rig.weaponModel = null; if (!d) return; d.w.traverse(o => { if (o.isMesh) o.frustumCulled = true; }); dusen.push(d); if (dusen.length > 24) dusen.shift(); if (alinir) { d.w.userData.yerde = 1; loot.push({ m: d.w, kind: 'w_' + ad }); } else setTimeout(() => scene.remove(d.w), 15000); }
function updateDusen(dt) { for (let i = dusen.length - 1; i >= 0; i--) { KV.dusenGuncelle(dusen[i], dt); if (dusen[i].t > 2) dusen.splice(i, 1); } }

"""+s[b:]
# silah tablosu
a=s.index("const GUNS = { M416"); b=s.index("const units = { bots: []")
s=s[:a]+"""// semi: tabanca (dürbün takılmaz), tek: her dokunuşta bir atış, durbun: silahın kendi dürbünü, sacma: saçma sayısı
const GUNS = { M416: { dmg: 24, rate: 0.085, mag: 30, yed: 150, spread: 0.012, snd: 'ates_m416', range: 220, reload: 2.3 }, AKM: { dmg: 31, rate: 0.1, mag: 30, yed: 90, spread: 0.018, snd: 'ates_akm', range: 200, kick: 1.35, reload: 2.4 },
  M1911: { dmg: 30, rate: 0.16, mag: 7, yed: 35, spread: 0.02, snd: 'ates_tabanca', range: 90, kick: 1.7, reload: 1.8, semi: true }, // yarı otomatik tabanca: her dokunuşta bir mermi
  M16: { dmg: 26, rate: 0.08, mag: 30, yed: 120, spread: 0.011, snd: 'ates_m16', range: 230, kick: 1.05, reload: 2.3 }, KSR29: { dmg: 88, rate: 0.95, mag: 5, yed: 25, spread: 0.0045, snd: 'ates_keskin', range: 420, kick: 3.4, reload: 3.0, tek: true, durbun: 'x6' },
  R870: { dmg: 13, rate: 0.85, mag: 5, yed: 25, spread: 0.055, snd: 'ates_pompali', range: 45, kick: 3.6, reload: 3.4, tek: true, sacma: 8 }, M60: { dmg: 29, rate: 0.105, mag: 100, yed: 100, spread: 0.02, snd: 'ates_makineli', range: 220, kick: 1.25, reload: 4.4 },
  VZ61: { dmg: 17, rate: 0.066, mag: 20, yed: 100, spread: 0.02, snd: 'ates_m16', range: 110, kick: 0.75, reload: 1.9, hiz: 1.25 } };
const GUN_ID = ['M416', 'AKM', 'M1911', 'M16', 'KSR29', 'R870', 'M60', 'VZ61']; // ağda silah numarası
"""+s[b:]
R("this.ammo = { M416: [30, 150], AKM: [30, 90], M1911: [7, 35] }; this.gun = 'M416';","this.ammo = {}; this.slots = [UZUN.includes(prof.weapon) ? prof.weapon : 'M416', prof.weapon === 'AKM' ? 'M416' : 'AKM', 'M1911']; for (const g of this.slots) this.ammo[g] = [GUNS[g].mag, GUNS[g].yed]; this.gun = this.slots[0]; rig.yuvalar = this.slots; rig.attachWeapon(this.gun);")
R("setTimeout(() => endMatch(false), 2200); feed('Etkisiz hale getirildin'); }","this.rig.root.visible = true; silahDusur(this, false); setTimeout(() => endMatch(false), 2200); feed('Etkisiz hale getirildin'); }")
R("    rig.attachWeapon('AKM');\n","    const r0 = Math.random(); this.gun = r0 < 0.5 ? 'AKM' : r0 < 0.68 ? 'VZ61' : r0 < 0.82 ? 'R870' : r0 < 0.93 ? 'M16' : 'M60'; if (!ASSETS[this.gun]) this.gun = 'AKM'; rig.attachWeapon(this.gun);\n")
R("this.rig.weapon && (this.rig.weapon.visible = false); if (by === player) { player.kills++; quest('kill', 1); feed(`${prof.name} → Terörist (${player.gun})`)","silahDusur(this, true); if (by === player) { player.kills++; quest('kill', 1); feed(`${prof.name} → Terörist (${kind === 'bicak' ? 'Bıçak' : kind === 'bomba' || kind === 'patlama' ? 'Bomba' : silahAd(player.gun)})`)")
# birinci şahıs silah
R("const b = new THREE.Box3().setFromObject(g); g.position.set(-(b.min.x + b.max.x) / 2, -0.04 - b.max.y * 0.92, -0.1 - b.max.z);","const b = new THREE.Box3().setFromObject(g), S = SILAH[name]; g.position.set(0, -0.04 - b.max.y * 0.92, -0.1 - b.max.z); if (!S.dip && S.tur !== 'tabanca') g.position.z = -0.37 + S.kabza[2]; KV.parcala(g, name); holder.userData.o = { ad: name, w: g, S };")
R("holder.userData.pis = { slide: [], mag: null };","holder.userData.pis = { slide: [] };")
R(" if (o.name.startsWith('Pistol_Magazine')) holder.userData.pis.mag = [o, o.position.clone()];","")
R("fl.position.set(0, -0.045, -0.12 - (b.max.z - b.min.z)); fl.scale.setScalar(0.16);","fl.position.set(0, g.position.y + S.muz[1], g.position.z - S.muz[2] - 0.03); fl.scale.setScalar(0.16);")
R("function vmShot() { VM.slide = 1; VM.kick = Math.min(VM.kick + 0.016 * (GUNS[player.gun].semi ? 1.6 : 1), 0.045);","function vmShot() { VM.slide = 1; VM.pompaT = 0; VM.kick = Math.min(VM.kick + 0.016 * clamp(GUNS[player.gun].kick || 1, 0.8, 2.2), 0.05);")
R("if (VM.gun !== h) { if (VM.gun) VM.root.remove(VM.gun); VM.root.add(h); VM.gun = h; }","VM.pompaT = (VM.pompaT ?? 9) + dt; if (VM.gun !== h) { if (VM.gun) VM.root.remove(VM.gun); VM.root.add(h); VM.gun = h; VM.cek = 1; } VM.cek = Math.max(0, (VM.cek || 0) - dt / 0.42);")
R("  VM.root.quaternion.copy(_vq); vmArms(h); }","  { const c = VM.cek * VM.cek * (3 - 2 * VM.cek), oz = vmOzel(dt); VM.alc = (VM.alc || 0) + ((oz ? 1 : 0) - (VM.alc || 0)) * (1 - Math.exp(-dt * 14)); VM.root.position.y -= c * 0.34 + VM.alc * 0.13; VM.root.position.x -= VM.alc * 0.05; _vq.multiply(_ku.setFromEuler(_ve.set(-c * 0.7 - VM.alc * 0.18, VM.alc * 0.25, 0, 'YXZ'))); }\n  VM.root.quaternion.copy(_vq); vmArms(h); }\nconst _ku = new THREE.Quaternion();")
R("const lock = p.ammo.M1911[0] <= 0","const lock = p.ammo[p.gun][0] <= 0")
R("  r.mag = new THREE.Mesh(new THREE.BoxGeometry(0.026, 0.15, 0.06), vmMat); r.mag.rotation.x = 0.15; r.mag.visible = false;\n","")
a=s.index("  const r = VM.arms, w = h.children[0], P = p.rig;"); b=s.index("// ------------------------------------------------------------------ silah\nconst _o")
s=s[:a]+"""  const r = VM.arms, w = h.children[0], tab = !!h.userData.pis; for (const [b, q] of r.pose0) b.quaternion.copy(q);
  VM.root.updateMatrixWorld(true); const C = r.bones.UpperChest || r.bones.Chest;
  // gövde silahla dönmez: göğüs kameranın altında durur, sol omuz önde; eller silahı izler
  _vt.set(hpArm() * 0.05 - 0.02, -0.43, 0.02 - hpArm() * 0.24); if (tab) _vt.set(hpArm() * 0.04, -0.5, -0.1 - hpArm() * 0.06);
  r.root.position.set(0, 0, 0); r.root.updateMatrixWorld(true); C.getWorldPosition(_vp); r.root.position.subVectors(_vt, _vp); r.root.updateMatrixWorld(true);
  const z = VM.ozel, oz = z && z.w > 0.02 ? z.m : null; KV.fppEller(r, p.gun, w.matrixWorld, p.reload > 0 ? VM.rl : -1, 0.016, { o: h.userData.o, tetik: p.shotT > 0 || adsOn(), pompaT: VM.pompaT, sag: oz, sagAd: z?.ad }); }
// birinci şahısta bıçak ve bomba: sağ el silahı bırakır, eşya elde hareket eder, sonra el silaha döner. [zaman, x, y, z, eğim, dönüş, yatış]
const VM_YOL = { Bicak: [[0, .16, -.30, -.30, .2, .3, 0], [.22, .26, -.06, -.36, .5, -.5, -.9], [.48, -.06, -.12, -.58, -.1, .9, -1.3], [.68, -.16, -.20, -.46, -.2, 1.2, -1.2], [1, .14, -.36, -.28, .2, .3, 0]],
  ElBombasi: [[0, .16, -.34, -.30, 0, 0, 0], [.30, .24, .02, -.20, .5, 0, 0], [.46, .12, .06, -.56, -.6, 0, 0], [.70, .02, -.22, -.56, -1.1, 0, 0], [1, .12, -.38, -.30, 0, 0, 0]] };
function vmOzel(dt) { const p = player, ad = p.knifeT > 0 ? 'Bicak' : p.nadeAn > 0 ? 'ElBombasi' : null, Z = VM.ozel ||= { m: new THREE.Matrix4(), w: 0, e: {} }; for (const k in Z.e) Z.e[k].visible = false; if (!ad || !ASSETS[ad]) { Z.w = 0; return false; }
  Z.ad = ad; Z.w = 1; const u = clamp(ad === 'Bicak' ? 1 - p.knifeT / 0.8 : 1 - p.nadeAn / 0.85, 0, 1), Y = VM_YOL[ad]; let i = 0; while (i < Y.length - 2 && u > Y[i + 1][0]) i++; const A = Y[i], B = Y[i + 1], k0 = clamp((u - A[0]) / (B[0] - A[0]), 0, 1), k = k0 * k0 * (3 - 2 * k0), L = j => A[j] + (B[j] - A[j]) * k;
  Z.m.compose(_vt.set(L(1), L(2), L(3)), _ku.setFromEuler(_ve.set(L(4), Math.PI + L(5), L(6), 'YXZ')), _vp.set(1, 1, 1)); let w = Z.e[ad]; if (!w) { w = Z.e[ad] = normalized(ad, { shadow: false }); w.matrixAutoUpdate = false; vmScene.add(w); } w.matrix.copy(Z.m); w.matrixWorldNeedsUpdate = true; w.visible = !(ad === 'ElBombasi' && p.nadeAt); return true; }

"""+s[b:]
# bomba modeli
R("const m = new THREE.Mesh(new THREE.SphereGeometry(0.09, 8, 6), nadeM); m.position.copy(from); m.castShadow = true; scene.add(m);","const m = ASSETS.ElBombasi ? normalized('ElBombasi') : new THREE.Mesh(new THREE.SphereGeometry(0.06, 8, 6), nadeM); m.position.copy(from); scene.add(m);")
R("const p = n.m.position, prev = p.clone(); p.addScaledVector(n.v, dt);","const p = n.m.position, prev = p.clone(); p.addScaledVector(n.v, dt); n.m.rotation.x += dt * n.v.length() * 0.9; n.m.rotation.z += dt * n.v.length() * 0.4;")
R("if (p.y < 0.09) { p.y = 0.09;","if (p.y < 0.05) { p.y = 0.05;")
# yağma: silahlar
R("function spawnLoot(kind, x, z, y = 0) { const m","const lootAd = k => k.startsWith('w_') ? SILAH[k.slice(2)].ad + ' · ' + KV.turAd[SILAH[k.slice(2)].tur] : LOOT_T[k][0];\nfunction spawnLoot(kind, x, z, y = 0) { if (kind.startsWith('w_')) { const ad = kind.slice(2); if (!ASSETS[ad]) return; const m = normalized(ad); m.rotation.set(0, rand(0, 6.28), Math.PI / 2, 'YXZ'); m.position.set(x, y + 0.1 - SILAH[ad].kutu[0][0], z); m.userData.yerde = 1; const h = new THREE.Mesh(LOOT_HALKA.g, LOOT_HALKA.m); h.position.set(x, y + 0.06, z); scene.add(h); m.userData.halka = h; scene.add(m); loot.push({ m, kind }); return; } const m")
R("function dropLoot(p)","const LOOT_HALKA = { g: new THREE.RingGeometry(0.42, 0.5, 24).rotateX(-Math.PI / 2), m: new THREE.MeshBasicMaterial({ color: 0xffc94d, transparent: true, opacity: 0.55, depthWrite: false }) };\nfunction lootSil(l) { if (l.m.userData.halka) scene.remove(l.m.userData.halka); scene.remove(l.m); }\nfunction dropLoot(p)")
a=s.index("  let near = null; for (const l of loot)"); b=s.index("function pickUp(l) { const p = player;")
s=s[:a]+"""  let near = null, ws = null; for (const l of loot) { const w = l.kind.startsWith('w_'); if (!w) l.m.rotation.y += dt; if (player.alive && l.m.position.distanceTo(player.pos) < 2.2) { if (w) ws = l; else near = l; } }
  yakinSilah = near ? null : ws; const n = near || ws, pk = $('pick'); if (n) { const oto = !!near && settings.autoPick && !(near.kind.startsWith('helmet') && !settings.autoHelmet); pk.style.display = 'block'; pk.textContent = (oto ? 'Alındı: ' : TOUCH ? 'AL: ' : 'AL (F): ') + lootAd(n.kind); if (oto || keys.KeyF) { keys.KeyF = keys.KeyF && !ws; pickUp(n); } } else pk.style.display = 'none';
}
let yakinSilah = null;
// yerdeki silah: eldeki uzun silahın yerine geçer, eski silah yere bırakılır
function silahAl(l) { const p = player, ad = l.kind.slice(2); if (!p.alive || p.downed || p.vehicle || p.state !== 'ground') return; const var_ = p.slots.indexOf(ad); lootSil(l); loot.splice(loot.indexOf(l), 1); play('esya_al', null, 0.7);
  if (var_ >= 0) { p.ammo[ad][1] += GUNS[ad].mag * 2; msg(SILAH[ad].ad + ' mermisi alındı', 1.4); updateHud(true); return; }
  const i = p.slots.indexOf(p.gun) < 2 ? p.slots.indexOf(p.gun) : 0, eski = p.slots[i], f = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)); p.slots[i] = ad; p.ammo[ad] ??= [GUNS[ad].mag, Math.round(GUNS[ad].yed * 0.6)]; spawnLoot('w_' + eski, p.pos.x + f.x * 0.8, p.pos.z + f.z * 0.8, p.pos.y); p.rig.yuvalar = p.slots; yuvaUi();
  if (p.gun === eski) { p.gun = eski; silahSec(ad); } else p.rig.attachWeapon(p.gun, true); msg(SILAH[ad].ad + ' alındı', 1.4); updateHud(true); }
"""+s[b:]
R("function pickUp(l) { const p = player; if (l.kind === 'med')","function pickUp(l) { const p = player; if (l.kind.startsWith('w_')) return silahAl(l); if (l.kind === 'med')")
R("if (l.kind === 'ammo') { p.ammo.M416[1] += 60; p.ammo.AKM[1] += 45; p.ammo.M1911[1] += 14; }","if (l.kind === 'ammo') for (const g of p.slots) p.ammo[g][1] += Math.ceil(GUNS[g].mag * (g === 'M60' ? 0.5 : 2));")
R("for (const l of loot) scene.remove(l.m); loot.length = 0;","for (const l of loot) lootSil(l); loot.length = 0; dusen.length = 0;",2)
R("  // nakliye uçağı geçişi\n","  for (let i = 0, n = 0; i < 400 && n < 46; i++) { const h = Math.random() < 0.45 && HLOOT.length ? HLOOT[Math.random() * HLOOT.length | 0] : null, x = h ? h[0] + rand(-0.6, 0.6) : rand(-HALF + 10, HALF - 10), z = h ? h[2] + rand(-0.6, 0.6) : rand(-HALF + 10, HALF - 10); if (!h && blocked(x, z, 0.8)) continue; n++; spawnLoot('w_' + ['M16', 'M16', 'VZ61', 'VZ61', 'R870', 'R870', 'M60', 'KSR29', 'KSR29', 'AKM', 'M416'][Math.random() * 11 | 0], x, z, h ? h[1] : 0); }\n  // nakliye uçağı geçişi\n")
# tuşlar / yuvalar
R("if (e.code === 'Digit1') switchGun('M416'); if (e.code === 'Digit2') switchGun('AKM'); if (e.code === 'Digit3') switchGun('M1911');","if (/^Digit[123]$/.test(e.code)) switchGun(player.slots[+e.code.slice(5) - 1]);")
R("for (const [id, g] of [['s1', 'M416'], ['s2', 'AKM'], ['s3', 'M1911']]) { const fn = e => { if (!player) return; if","for (const [id, si] of [['s1', 0], ['s2', 1], ['s3', 2]]) { const fn = e => { if (!player) return; const g = player.slots[si]; if")
R("for (const [id, fn] of [['sMed', () => useMed()]","for (const ev of ['click', 'touchstart']) $('pick').addEventListener(ev, e => { if (state === 'game' && yakinSilah) pickUp(yakinSilah); e.preventDefault(); }, { passive: false });\nfunction yuvaUi() { const p = player; if (!p) return; ['s1', 's2'].forEach((id, i) => { $(id).querySelector('.wp b').textContent = SILAH[p.slots[i]].ad; }); }\nfor (const [id, fn] of [['sMed', () => useMed()]")
# şarjör, silah değiştirme
R("player.reload = GUNS[player.gun].reload || 2.2; play('sarjor_degistir', player.pos, 0.8, 2.2 / player.reload); }","player.reload = player.reloadT = GUNS[player.gun].reload || 2.2; play('sarjor_degistir', player.pos, 0.8, 2.2 / player.reload); }")
R("p.reload = 0; if (!on) p.drawT = 0.35;","p.reload = 0; if (!on) p.drawT = 0.34;")
a=s.index("function switchGun(g) {"); b=s.index("function nade() {")
s=s[:a]+"""function switchGun(g) { if (!player || !g) return; if (player.holstered) { holster(false); if (g === player.gun) return; } if (g === player.gun || player.vehicle || player.downed) return; silahSec(g); }
function silahSec(g) { const p = player, sc = curScope(p); p.gun = g; p.reload = 0; p.shotT = 0; p.drawT = 0.56; p.rig.yuvalar = p.slots; p.rig.attachWeapon(g, true); setScope(sc); play('esya_al', p.pos, 0.5, 0.9); updateHud(true); }
// dürbünler tüfeğe takılır; tabancada kendi gez-arpacığı, keskin nişancıda kendi dürbünü kullanılır; diğerine dönünce seçili dürbün geri gelir
function curScope(p) { const g = GUNS[p.gun]; return g.semi || g.durbun ? p.rifleScope || 'kirmizi' : p.scope; }
function setScope(k) { const p = player, g = GUNS[p.gun]; p.rifleScope = k; p.scope = g.semi ? 'demir' : g.durbun || k; scopeBtn(); }
"""+s[b:]
a=s.index("function nade() {"); b=s.index("function useMed() {")
s=s[:a]+"""// bomba önce ele alınır, kol ileri giderken (atış anında) elden çıkar
function nade() { const p = player; if (p.downed || p.nades <= 0 || !p.alive || p.vehicle || p.state !== 'ground' || p.nadeAn > 0 || p.knifeT > 0) return; p.nades--; p.nadeAn = 0.85; p.nadeAt = false; p.reload = 0; p.rig.esyaGitti = false; p.rig.play('Grenade_Throw', 0.1, 1.3, true); p.animLock = 0.75; updateHud(true); }
function updateNadeHand(dt) { const p = player; if (!(p.nadeAn > 0)) return; p.nadeAn -= dt; if (!p.nadeAt && p.nadeAn < 0.85 - 0.40) { p.nadeAt = p.rig.esyaGitti = true; if (!p.alive) return; const d = camDir(); let o; const e = p.rig.T?.esya.ElBombasi; if (p.rig.root.visible && e) o = e.getWorldPosition(new V3()); else o = camera.position.clone().addScaledVector(d, 0.4); throwNade(o, d, p); } }
"""+s[b:]
R("if (GUNS[player.gun].semi) return msg('Tabancaya dürbün takılmaz', 1.2);","if (GUNS[player.gun].semi) return msg('Tabancaya dürbün takılmaz', 1.2); if (GUNS[player.gun].durbun) return msg('Bu silahın kendi 6x dürbünü var', 1.2);")
R("if (GUNS[player.gun].semi) return msg('Tabanca yalnız tek atış yapar', 1.2);","if (GUNS[player.gun].semi || GUNS[player.gun].tek) return msg('Bu silah yalnız tek atış yapar', 1.2);")
R("|| p.state !== 'ground' || p.knifeT > 0) return; p.knifeT = 0.8;","|| p.state !== 'ground' || p.knifeT > 0 || p.nadeAn > 0) return; p.knifeT = 0.8; p.reload = 0; p.rig.esyaGitti = false;")
a=s.index("""<div class="tile ${p.gun === 'M416' ? 'sel' : ''}"><b>M416</b>"""); b=s.index("""  <div class="tile"><b>İlk yardım × ${p.meds}</b>""")
s=s[:a]+"""${p.slots.map(g => `<div class="tile ${p.gun === g ? 'sel' : ''}"><b>${SILAH[g].ad}</b>${KV.turAd[SILAH[g].tur]}<br>${p.ammo[g][0]} / ${p.ammo[g][1]} mermi</div>`).join('')}
"""+s[b:]
R("scene.add(prig.root); prig.attachWeapon('M416');\n  player = new Player(prig);","scene.add(prig.root);\n  player = new Player(prig); yuvaUi();")
# güncelleme döngüsü
R("updateNades(dt); updateMissiles(dt);","updateNades(dt); updateNadeHand(dt); updateDusen(dt); updateMissiles(dt);")
R("if (d < 180 && u._mt >= step) { u.rig.mixer.update(u._mt); u._mt = 0; if (d < 60 && u.alive) leftHandIK(u.rig, u === player ? player.pitch : u.aimP || 0); }","if (d < 180 && u._mt >= step) { const mt = u._mt; u.rig.mixer.update(mt); u._mt = 0; if (u.rig.T?.ad && d < 90 && u.alive) { if (u === player) { u.rig.T.rl = u.reload > 0 ? 1 - u.reload / (u.reloadT || 2.2) : -1; u.rig.nisanda = adsOn() || u.nisT > 0; } holdWeapon(u.rig, u === player ? player.pitch : u.aimP || 0, mt, d < 22 ? 0 : d < 50 ? 1 : 2); } }")
R("  if (p.healT > 0) { p.healT -= dt;","  if (p.nisT > 0) p.nisT -= dt; if (p.healT > 0) { p.healT -= dt;")
R("fireNow = firing && ((p.auto && !semi) || !p.trigPrev);","tek = semi || GUNS[p.gun].tek, fireNow = firing && !(p.knifeT > 0) && !(p.nadeAn > 0) && ((p.auto && !tek) || !p.trigPrev); if (trig) p.nisT = 0.9;")
R("dir = aimAssist(origin, dir); shoot(p, origin, dir, p.gun, sm, mz); NET.shots++;","dir = aimAssist(origin, dir); for (let k = GUNS[p.gun].sacma || 1; k > 0; k--) shoot(p, origin, dir, p.gun, sm, mz); NET.shots++; KV.atis(r);")
R("if (VM.on) vmShot(); if (semi) { p.shotT = 0.45; if (r.curName === 'Pistol_Fire') r.cur.time = 0; }","if (VM.on) vmShot(); p.shotT = 0.45; if (semi && r.curName === 'Pistol_Fire') r.cur.time = 0;")
R("play(GUNS[p.gun].snd, null, 0.75, rand(0.95, 1.05));","play(GUNS[p.gun].snd, null, 0.75, rand(0.95, 1.05) * (GUNS[p.gun].hiz || 1)); if (p.gun === 'R870') setTimeout(() => play('sarjor_degistir', p.pos, 0.35, 2.6), 170);")
R("else if (semi ? p.shotT > 0 : firing) clip = 'Fire_Rifle';","else if (tek ? p.shotT > 0 : firing) clip = 'Fire_Rifle';")
# botlar
R("  let moving = 0, clip = 'Rifle_Hold';\n","  let moving = 0, clip = 'Rifle_Hold'; r.T && (r.T.rl = b.reloadT > 0 ? 1 - b.reloadT / 2.4 : -1); r.nisanda = b.state === 'catisma';\n")
R("shoot(b, o, dir, 'AKM', (3.4 + d / 20)","KV.atis(r); shoot(b, o, dir, 'AKM', (3.4 + d / 20)")
R("play('ates_akm', o, 0.9, rand(0.92, 1.05), 260);","play(GUNS[b.gun].snd, o, 0.9, rand(0.92, 1.05) * (GUNS[b.gun].hiz || 1), 260);")
# HUD
a=s.index("  $('a1').textContent = "); b=s.index("  const alive = units.bots.filter(b => b.alive).length + (p.alive ? 1 : 0);")
s=s[:a]+"""  p.slots.forEach((g, i) => { $('a' + (i + 1)).textContent = `${p.ammo[g][0]} / ${p.ammo[g][1]}`; $('s' + (i + 1)).classList.toggle('sel', p.gun === g); }); $('aMed').textContent = p.meds; $('aNade').textContent = p.nades;
"""+s[b:]
# lobi
R("""${['M416', 'AKM'].map(w => `<div class="tile ${prof.weapon === w ? 'sel' : ''}" data-w="${w}"><b>${w}</b>${w === 'M416' ? '5.56 mm · hızlı atış · az tepme' : '7.62 mm · yüksek hasar · sert tepme'}</div>`).join('')}""","""${UZUN.map(w => `<div class="tile ${prof.weapon === w ? 'sel' : ''}" data-w="${w}"><b>${SILAH[w].ad}</b>${KV.turAd[SILAH[w].tur]}<br><small>Hasar ${GUNS[w].dmg}${GUNS[w].sacma ? ' × ' + GUNS[w].sacma : ''} · Şarjör ${GUNS[w].mag}</small></div>`).join('')}""")
R("<p>Lobide elindeki silahı seç. Maçta iki silah, sağlık çantası ve el bombası taşırsın; yerdeki eşyalar otomatik toplanır.</p>","<p>Seçtiğin silahla maça başlarsın. Maçta iki uzun silah, bir tabanca, bıçak, sağlık çantası ve el bombası taşırsın; yerdeki silahları AL yazısına dokunarak alırsın.</p>")
R("prof.weapon = t.dataset.w; saveProf(); lobby?.rig.attachWeapon(prof.weapon); openPanel('inv'); };","prof.weapon = t.dataset.w; saveProf(); lobiSilah(lobby?.rig, prof.weapon, true); try { sqPres(); } catch {} openPanel('inv'); };")
R("function setLobbyChar() {","// lobideki silah: model henüz inmediyse önce M416 görünür, inince seçilen silah gelir\nfunction lobiSilah(r, ad, anim) { if (!r) return; if (ASSETS[ad]) { r.attachWeapon(ad, anim); return; } if (!r.T?.ad) r.attachWeapon('M416'); loadSet([ad], 'silah', () => {}).then(() => { if (r.root.parent) r.attachWeapon(ad, false); }).catch(() => {}); }\nfunction setLobbyChar() {")
R("r.attachWeapon(prof.weapon); r.attachHelmet();","lobiSilah(r, prof.weapon); r.attachHelmet();")
R("r.mixer.update(dt); leftHandIK(r); };","r.mixer.update(dt); holdWeapon(r, 0, dt); };")
R("w: prof.weapon === 'AKM' ? 'AKM' : 'M416' }, ...extra","w: UZUN.includes(prof.weapon) ? prof.weapon : 'M416' }, ...extra")
R("w: u.w === 'AKM' ? 'AKM' : 'M416',\n","w: UZUN.includes(u.w) ? u.w : 'M416',\n")
R("r.attachWeapon(m.w); r.attachHelmet();","lobiSilah(r, m.w); r.attachHelmet();")
# ağ
R("u: p.holstered ? 1 : 0, rv:","u: p.holstered ? 1 : 0, rl: p.reload > 0 ? r2(1 - p.reload / (p.reloadT || 2.2)) : -1, ni: adsOn() || p.nisT > 0 ? 1 : 0, rv:")
R("dn: g.dn ? 1 : 0, u: g.u ? 1 : 0,","dn: g.dn ? 1 : 0, u: g.u ? 1 : 0, rl: Number.isFinite(g.rl) ? clamp(g.rl, -1, 1) : -1, ni: g.ni ? 1 : 0,")
R("if (o.w !== w && ASSETS[w]) { o.w = w; o.rig.attachWeapon(w); }","if (o.w !== w && ASSETS[w]) { o.rig.attachWeapon(w, !!o.w); o.w = w; }")
R("play(GUNS[GUN_ID[m.g.gn | 0] || 'M416'].snd, mz, 0.8, rand(0.95, 1.05), 260); }","{ const G = GUNS[GUN_ID[m.g.gn | 0] || 'M416']; play(G.snd, mz, 0.8, rand(0.95, 1.05) * (G.hiz || 1), 260); } KV.atis(o.rig); }")
R("if (!m.g.al) { if (!o.dead) { o.dead = true;","if (!m.g.al) { if (!o.dead) { o.dead = true; silahDusur({ rig: o.rig, pos: o.rig.root.position }, false); o.w = null;")
R("o.rig.mixer.update(dt); if (!o.dead) leftHandIK(o.rig, m.g.p); }","o.rig.mixer.update(dt); if (!o.dead && o.rig.T) { const T = o.rig.T; o.rig.nisanda = !!m.g.ni; if (m.g.rl < 0) T.rl = -1; else T.rl = T.rl < 0 || Math.abs(T.rl - m.g.rl) > 0.25 ? m.g.rl : T.rl + dt / (GUNS[GUN_ID[m.g.gn | 0] || 'M416'].reload || 2.2); holdWeapon(o.rig, m.g.p, dt); } }")
R("window.__scL = { NET, FR, slotsUi };","window.__scL = { NET, FR, slotsUi, Rig, normalized, ASSETS, clipsFrom, KV, holdWeapon, loadSet, GAME_SET, LOBBY_SET, GUNS, THREE, scene, renderer, knife, setStance };")
R("VM.kick - hp * 0.2 - VM.spr * 0.02).add(_vp);","VM.kick - hp * 0.2 - VM.spr * 0.02).add(_vp);\n  if (h.userData.o.S.dip) { VM.root.position.x += hp * 0.01; VM.root.position.y -= hp * 0.02; VM.root.position.z += hp * 0.13; } // dipçik omuzda: ekranda arkası görünmez")
# lisans notu (CC-BY modeller için atıf zorunlu)
R("<p><small>Ayarlar bu cihazda saklanır.</small></p>`;","<p><small>Ayarlar bu cihazda saklanır.</small></p><details class=\"mut\" style=\"margin-top:8px\"><summary>Lisanslar ve emeği geçenler</summary><small>Silah modelleri (opengameart.org): M60: mightydinosaurcol, CC-BY 4.0 · Skorpion vz. 61: kutejnikov, CC-BY 4.0 · KSR-29: taradavies, CC0 · Remington 870: mikemoon, CC0 · M1911: loafbrr_1, CC0. Modeller oyuna uyarlanmıştır (boyut, doku, ayrı şarjör). Animasyonlar: Quaternius (CC0) ve CMU Mocap. Ayrıntı: LISANSLAR.md</small></details>`;")
open('site/game.js','w').write(s); print('tamam',len(s))
