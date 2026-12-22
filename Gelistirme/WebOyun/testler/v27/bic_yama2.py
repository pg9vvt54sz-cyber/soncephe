import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v26'); from yama import *
with F(W+'game.js') as g:
    g.r("import * as DS from './desen.js';","import * as DS from './desen.js';\nimport * as BV from './bicakvur.js';")
    # 3. şahıs: bıçak modeli kişinin seçimine göre
    g.r("const e = KV.EL_ISI[rig.curName]; if (e && !rig.T.esya[e] && ASSETS[e]) KV.esyaTak(rig, e, normalized);","const e = KV.EL_ISI[rig.curName] || (rig.bicakT > 0 ? 'Bicak' : null); if (e && !rig.T.esya[e] && ASSETS[e]) KV.esyaTak(rig, e, e === 'Bicak' ? () => DS.bicakKur(rig.ds) : normalized);")
    # vuruş
    g.x("function knife() { const p = player;","function ekDegisti(","""// bıçak: hafif vuruş sırayla sağdan/soldan, ağır vuruş saplama. Vuruş anı hareketin içindedir; hasar ve menzili çevrim içinde sunucu denetler.
const bTur = p => DS.bicakTur(p.rig.ds?.[10]), bSure = (p, k) => BV.VURUS[k].T * (DS.BICAK[bTur(p)].agir || 1);
function knife(agir = false) { const p = player; if (!p || !p.alive || p.downed || p.vehicle || p.state !== 'ground' || p.knifeT > 0 || p.nadeAn > 0) return; const k = agir === true ? 'agir' : (p.bcY = !p.bcY) ? 'sag' : 'sol', T = bSure(p, k); p.bc = { k, t: 0, T }; p.knifeT = T; p.reload = 0; p.rig.esyaGitti = false; p.rig.play(BV.KLIP[k], 0.06, 0.5 / T * 1.4, true); p.animLock = T * 0.8; play('bicak', p.pos, k === 'agir' ? 0.75 : 0.6, k === 'agir' ? 0.78 : k === 'sag' ? 1.12 : 1.0); }
function bicakAl(on) { const p = player; if (!p || !p.alive || p.vehicle || p.downed || p.state !== 'ground' || !!p.bicakta === on) return; if (!on) { if (p.gun !== 'YOK') holster(false); return; } p.bicakta = true; if (!p.holstered && p.gun !== 'YOK') holster(true); p.bicakta = true; aimHeld = false; $('bAim').classList.remove('on'); if (!(p.knifeT > 0)) { p.bc = { k: 'cek', t: 0, T: BV.VURUS.cek.T }; play('silah_cek', null, 0.35, 1.5); } $('bKnife').classList.add('on'); msg('Bıçak elde · ateş: savur · nişan: sapla · şarjör: incele', 2.2); }
function bicakBak() { const p = player; if (!p?.bicakta || p.knifeT > 0 || p.bc?.k === 'bak') return; p.bc = { k: 'bak', t: 0, T: BV.VURUS.bak.T }; play('silah_cek', null, 0.2, 1.8); }
function bicakAdim(dt) { const p = player; if (p.bicakta && !p.holstered) { p.bicakta = false; $('bKnife').classList.remove('on'); } if (p.gun === 'YOK' && p.state === 'ground' && !p.vehicle && !p.bicakta) p.bicakta = true; if (p.bicakta && p.state === 'ground' && !p.vehicle && !p.downed) p.rig.bicakT = 1; p.bcIs = Math.max(0, (p.bcIs || 0) - dt * 3.2);
  const b = p.bc; if (!b) return; b.t += dt / b.T; const V = BV.VURUS[b.k]; if (V.an && !b.vurdu && b.t >= V.an) { b.vurdu = 1; bicakIsabet(V); } if (b.t >= 1) p.bc = null; }
function bicakIsabet(V) { const p = player; if (!p.alive) return; const f = new V3(-Math.sin(p.yaw), 0, -Math.cos(p.yaw)); let hit = null, bd = V.erim;
  for (const u of allUnits()) { if (u === p || !u.alive) continue; const d = new V3().subVectors(u.pos, p.pos); if (Math.abs(d.y) > 1.9) continue; d.y = 0; const L = d.length(); if (L < bd && (L < 0.5 || d.normalize().dot(f) > (V.ag ? 0.7 : 0.45))) { bd = L; hit = u; } }
  if (hit) { const done = hit.damage(V.ag ? 105 : 60, p, p.pos, V.ag ? 'bicakA' : 'bicak'); p.dmgDone += done; p.bcIs = 1; impact(hit.pos.clone().add(new V3(0, 1.2, 0)), 'et'); play('carpma_et', null, V.ag ? 1 : 0.85, V.ag ? 0.8 : 1.15); hitMarker(!hit.alive); return; }
  const o = p.pos.clone().add(new V3(0, p.stance === 2 ? 0.4 : p.stance === 1 ? 1 : 1.45, 0)), d = f.clone(); d.y = Math.tan(clamp(p.pitch, -1.1, 0.9)); d.normalize(); const w = rayBoxes(o, d, 1.5); if (w.t < 1.45) { p.bcIs = 0.7; impact(o.addScaledVector(d, w.t - 0.02), w.b?.mat || 'beton'); play('carpma_metal', null, 0.5, 1.35); } }
""")
    # tuşlar ve düğmeler
    g.r("if (c === 'KeyR') reloadGun();","if (c === 'KeyR') { if (player.bicakta) bicakBak(); else reloadGun(); }")
    g.r("if (c === 'KeyK') knife();","if (c === 'KeyK' && !r) { if (player.gun === 'YOK') knife(); else bicakAl(!player.bicakta); }")
    g.r("tap('bReload', reloadGun);","tap('bReload', () => { if (player?.bicakta) bicakBak(); else reloadGun(); });")
    g.r("tap('bKnife', knife);","{ let z = 0; const b = $('bKnife'); tap('bKnife', () => { clearTimeout(z); if (player?.bicakta && player.gun !== 'YOK') return bicakAl(false); knife(); z = setTimeout(() => bicakAl(true), 330); /* basılı tutunca bıçak elde kalır */ }); for (const e of ['touchend', 'touchcancel']) b.addEventListener(e, () => clearTimeout(z)); }")
    g.r("  if ((mouseDown || btnHeld.fire) && p.gun === 'YOK') { if (!(p.knifeT > 0)) knife(); } else if","  bicakAdim(dt); if (p.bicakta && aimHeld && !(p.knifeT > 0)) { knife(true); if (settings.aimMode !== 'tut' && TOUCH) { aimHeld = false; $('bAim').classList.remove('on'); } }\n  if ((mouseDown || btnHeld.fire) && (p.gun === 'YOK' || p.bicakta)) { if (!(p.knifeT > 0)) knife(); } else if")
    g.r("function adsOn() { return !!(player && aimHeld && ","function adsOn() { return !!(player && aimHeld && !player.bicakta && ")
    # birinci şahıs
    g.r("player.alive && !player.holstered && ((ads && zoom < 2) || (player.fpp && !ads));","player.alive && (!player.holstered || (player.bicakta && player.fpp)) && ((ads && zoom < 2) || (player.fpp && !ads));")
    g.r("function vmUpdate(dt) { const p = player, h = vmGun(p.gun); DS.uygula(h.userData.o.w, p.gun, DS.silahDesen(p.rig.ds, p.gun));","function vmUpdate(dt) { const p = player, gad = p.gun === 'YOK' ? 'M416' : p.gun, h = vmGun(gad); DS.uygula(h.userData.o.w, gad, DS.silahDesen(p.rig.ds, gad)); VM.bcK = (VM.bcK || 0) + ((p.bicakta ? 1 : 0) - (VM.bcK || 0)) * (1 - Math.exp(-dt * 16)); h.visible = VM.bcK < 0.85 && p.gun !== 'YOK';")
    g.r("const lock = p.ammo[p.gun][0] <= 0","const lock = (p.ammo[p.gun]?.[0] ?? 1) <= 0")
    g.r("VM.root.position.y -= c * 0.34 + VM.alc * 0.13;","VM.root.position.y -= c * 0.34 + VM.alc * 0.13 + VM.bcK * 0.4;")
    g.r("KV.fppEller(r, p.gun, w.matrixWorld,","KV.fppEller(r, p.gun === 'YOK' ? 'M416' : p.gun, w.matrixWorld,")
    g.r("sag: oz, sagAd: z?.ad }); }","sag: oz, sagAd: z?.ad, ac: z?.ac || 0, solIn: VM.bcK }); }")
    g.r("function vmOzel(dt) { const p = player, ad = p.knifeT > 0 ? 'Bicak'","function vmOzel(dt) { const p = player, ad = p.knifeT > 0 || p.bicakta || p.bc ? 'Bicak'")
    g.r("  Z.ad = ad; Z.w = 1; const u = clamp(ad === 'Bicak' ? 1 - p.knifeT / 0.8 : 1 - p.nadeAn / 0.85, 0, 1)","  Z.ad = ad; Z.w = 1; if (ad === 'Bicak') return vmBicak(dt, Z); Z.ac = 0; const u = clamp(1 - p.nadeAn / 0.85, 0, 1)")
    g.x("const VM_YOL = { Bicak:","  ElBombasi: [[0","const VM_YOL = {\n")
    g.r("function vmOzel(dt)","""function vmBicak(dt, Z) { const p = player, tur = bTur(p); let w = Z.e.Bicak; if (!w || w.userData.tur !== tur) { if (w) vmScene.remove(w); w = Z.e.Bicak = DS.bicakKur(p.rig.ds); w.traverse(o => { if (o.isMesh) o.castShadow = o.receiveShadow = false; }); w.matrixAutoUpdate = false; vmScene.add(w); } DS.bicakUygula(w, tur, DS.bicakDesen(p.rig.ds)); const s = VM.bst ||= { sn: 0, yur: 0, kos: 0, faz: 0 }; s.sn += dt; s.k = p.bc?.k || null; s.t = p.bc?.t || 0; s.tur = tur; s.ters = !!DS.BICAK[tur].ters; const v = p.onGround ? p.curSpeed || 0 : 0, e = 1 - Math.exp(-dt * 8); s.yur += ((v > 0.3 ? 1 : 0) - s.yur) * e; s.kos += ((v > 5.2 ? 1 : 0) - s.kos) * e; s.faz += dt * (5 + v * 1.1);
  BV.fppPoz(s, Z.m); Z.ac = BV.incele(s, w, Z.m, w.matrix); w.matrixWorldNeedsUpdate = true; w.visible = true; return true; }
function vmOzel(dt)""")
    g.r("camera.quaternion.copy(q); applyLean(q); player.rig.root.visible = false; return; }","if (player.bc || player.bcIs > 0) { BV.kameraTep(player.bc || BOSVUR, player.bcIs || 0, KAMD.e); q.multiply(KAMD.q.setFromEuler(KAMD.e)); } camera.quaternion.copy(q); applyLean(q); player.rig.root.visible = false; return; }")
    g.r("const _ku = new THREE.Quaternion();","const _ku = new THREE.Quaternion(), BOSVUR = { k: null, t: 0 };")
    # lobi önizleme
    g.r("const i = DS.SIRA.indexOf(ad); if (id !== undefined && i >= 0) d[i] = DS.DESEN[id]?.k || '-'; r.ds = d.join('');","const i = ad === 'Bicak' ? 11 : ad === 'eldiven' ? 12 : DS.SIRA.indexOf(ad); if (lobby.bTur) d[10] = DS.BICAK[lobby.bTur].k; if (id !== undefined && i >= 0) d[i] = (i === 12 ? DS.ELDIVEN : DS.DESEN)[id]?.k || '-'; r.ds = d.join('');")
    g.r("  aracGoster(ad) { ARAC.vitrin(lobby, ad); },","""  bicakGoster(t) { const r = lobby?.rig; if (!r) return; const on = t !== null; lobby.bTur = t || null; if (!on && !r.bicakLobi) return; r.bicakLobi = on; r.holstered = on; r.bicakT = on ? 1e9 : 0; if (on && !ASSETS.Bicak) loadSet(['Bicak'], 'oyun', () => {}).catch(() => {}); this.desenGoster(); },\n  aracGoster(ad) { ARAC.vitrin(lobby, ad); },""")
with F(W+'kavrama.js') as g:
    g.r("export const EL_ISI = { Knife_Attack: 'Bicak',","export const EL_ISI = { Knife_Attack: 'Bicak', Knife_Slash_L: 'Bicak', Knife_Stab: 'Bicak',")
    g.r("import { SILAH, KAR, EL } from './tutus.js';","import { SILAH, KAR, EL } from './tutus.js';\nimport { KLIPTEN, tppPoz } from './bicakvur.js';")
    g.r("if (klip === 'Knife_Attack') rig.bicakT = 8;","if (KLIPTEN[klip]) rig.bicakT = Math.max(rig.bicakT || 0, 8);")
    g.r("h0: B[y + '_Hand'].quaternion.clone() }; }","h0: B[y + '_Hand'].quaternion.clone(), g0: g.map(b => b?.quaternion.clone()) }; }")
    g.r("  // 5) sağ eldeki eşya (bıçak, bomba) ve parmakları","  if (isi === 'Bicak' && KLIPTEN[klip] && lod < 2) bicakSavur(rig, T, KLIPTEN[klip], mod, lod); else T.bk = null;\n  // 5) sağ eldeki eşya (bıçak, bomba) ve parmakları")
    g.r("function govde(rig, T, S, Pf, pt, pitch, lod, prone)","""// bıçak vuruşu: gövde klibin üstüne döner, sağ kol vuruş yolunu izler (bicakvur.js). Oyuncuda ve ağdaki kişilerde aynı: ilerleme klibin zamanından okunur
const _bs = new V3(), _bq = new Q4(), _bm = new M4(), _bn = new M4();
function bicakSavur(rig, T, k, mod, lod) { const a = rig.cur, e = elVeri(rig.kar, 'Bicak'); if (!a || !e) return; const t = clamp(a.time / (a.getClip().duration * .96), 0, 1), R = tppPoz(k, t, T.esya.Bicak?.userData.tur === 'karambit', T.kolB), B = rig.bones, A = T.el.Right; if (R.w < .004) return;
  for (const n of ['Spine', 'Chest', 'UpperChest']) dondur(B[n], Y, R.g / 3 * R.w); kokNokta(rig, A.U, _bs); _bq.setFromAxisAngle(Y, T.S.y); _bs.add(_a.copy(R.p).applyQuaternion(_bq)); _bm.compose(_bs, _bq.multiply(R.q), _one).premultiply(rig.root.matrixWorld); el(rig, T, 'Right', _bn.multiplyMatrices(_bm, e.R.m), e.R, null, 0, R.w, mod, lod, 0); }

function govde(rig, T, S, Pf, pt, pitch, lod, prone)""")
    g.r("e.R, null, 0, 1, 'nisan', 0, 0); } else T.hataR","e.R, null, 0, 1, 'nisan', 0, 0); if (ops.ac > .01) { const A = T.el.Right; for (let i = 0; i < 15; i++) if (A.g[i] && A.g0[i] && !(i > 2 && i < 6)) A.g[i].quaternion.slerp(A.g0[i], ops.ac * .8); A.H.updateMatrixWorld(true); } } else T.hataR")
    g.r("  T.hataL = el(rig, T, 'Left', _m3, ev.L, M, a, 1, 'nisan', 0, 0);","  if (ops.solIn > .01) { _m3.decompose(_a, _q1, _s); _a.lerp(_b.set(-.20, -.62, -.16), ss(0, 1, ops.solIn)); _m3.compose(_a, _q1, _one); }\n  T.hataL = el(rig, T, 'Left', _m3, ev.L, M, a, 1, 'nisan', 0, 0);")
with F(W+'mac.js') as g:
    g.r("if (by === p() && (kind === 'bicak' || kind === 'arac')) M.m({ k: 'vur', i: this.i, tur: kind });","if (by === p() && (kind === 'bicak' || kind === 'bicakA' || kind === 'arac')) M.m({ k: 'vur', i: this.i, tur: kind === 'bicakA' ? 'bicak' : kind, ag: kind === 'bicakA' ? 1 : undefined });")
with F(V+'mac.js') as g:
    g.r("if (m.tur === 'bicak') { if (u.vh >= 0 || Math.hypot(h.x - u.x, h.z - u.z) > 3.6 || now - (u.bcT || 0) < 450) return; u.bcT = now; this.isabet(u, h, this.hasar(h, 70, u, 'bicak')); return; }",
        "if (m.tur === 'bicak') { /* hafif: 70 hasar, 450 ms ara; ağır (saplama): 105 hasar, öncesi ve sonrası 850 ms ara, menzil daha kısa */ const ag = !!m.ag; if (u.vh >= 0 || Math.hypot(h.x - u.x, h.z - u.z) > (ag ? 3.2 : 3.6) || now - (u.bcT || 0) < (ag || u.bcA ? 850 : 450)) return; u.bcT = now; u.bcA = ag; this.isabet(u, h, this.hasar(h, ag ? 105 : 70, u, 'bicak')); return; }")
