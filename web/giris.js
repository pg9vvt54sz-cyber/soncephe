// Maç girişi: 40 sn'lik bekleme alanı → nakliye uçağı → füze isabeti → atlayış. Süreler gerçek saate bağlıdır, takımda aynı anda ilerler.
import * as THREE from './lib/three.module.js';
import { mergeGeometries } from './lib/x/utils/BufferGeometryUtils.js';
import { IMG } from './doku.js';
export const BEKLE = 40, ALAN = { x: 0, z: 1600, r: 44 };
const FUZE = 6.4, ISABET = 9.2, ATLA = ISABET + .05, KONUM = 10.4, OTO = 17, HIZ = 58, IRTIFA = 340;
const V = THREE.Vector3, v = (x, y, z) => new V(x, y, z), kar = (a, b, t) => { t = Math.min(1, Math.max(0, (t - a) / (b - a))); return t * t * (3 - 2 * t); };
export class Giris {
  // C: scene, camera, normalized, ASSETS, pushBox, spawnLoot, loot, lootSil, play, loop, sprite, flashTex, smokeTex, explosion, shake, msg, feed, el(id), player(), worldGroup, units, rand, birak(), atla(), dokunmatik
  constructor(C) { this.C = C; this.g = null; this.faz = 'savas'; this.t0 = 0; this.izT = 0; this.bekle = BEKLE; this.ek = ''; }
  get sure() { return (performance.now() - this.t0) / 1000; }
  // ---- bekleme alanı (haritadan uzakta, ayrı bir askerî pist)
  kur() { if (this.g) return; const { C } = this, G = this.g = new THREE.Group(), R = ALAN.r, { x: X, z: Z } = ALAN; G.name = 'bekleme';
    const doku = (ad, tk, renk) => { const im = IMG[ad]; if (!im) return null; const t = new THREE.Texture(im); t.wrapS = t.wrapT = THREE.RepeatWrapping; t.repeat.set(tk, tk); if (renk) t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4; t.needsUpdate = true; return t; };
    const yer = new THREE.Mesh(new THREE.PlaneGeometry(560, 560).rotateX(-Math.PI / 2), new THREE.MeshStandardMaterial({ map: doku('zemin_toprak', 60, 1), color: 0xb7ab93, roughness: 1 })); yer.position.set(X, -0.03, Z); yer.receiveShadow = true;
    const pist = new THREE.Mesh(new THREE.PlaneGeometry(R * 2 + 4, R * 2 + 4).rotateX(-Math.PI / 2), new THREE.MeshStandardMaterial({ map: doku('beton', 14, 1), normalMap: doku('beton_n', 14), roughness: 0.92, color: 0xb9b8b2 })); pist.position.set(X, 0, Z); pist.receiveShadow = true;
    const cz = [], cizgi = (x, z, w, d, r = 0) => { const q = new THREE.PlaneGeometry(w, d).rotateX(-Math.PI / 2).rotateY(r); q.translate(X + x, 0.015, Z + z); cz.push(q); }; for (let i = -4; i <= 4; i++) cizgi(0, i * 9, 0.35, 5); for (const s of [-1, 1]) cizgi(s * 34, 0, 0.25, 76); for (let i = 0; i < 6; i++) cizgi(17 + i * 2.6, -26.5, 1.5, 0.12);
    const cizM = new THREE.Mesh(mergeGeometries(cz), new THREE.MeshStandardMaterial({ color: 0xe6d27a, roughness: 0.9 })); G.add(yer, pist, cizM);
    // çevre: beton duvar
    const dv = [], bet = (x, z, w, h, d, y = 0) => { const q = new THREE.BoxGeometry(w, h, d); const u = q.attributes.uv, p = q.attributes.position, n = q.attributes.normal; for (let i = 0; i < u.count; i++) u.setXY(i, (Math.abs(n.getX(i)) > .5 ? p.getZ(i) : p.getX(i)) / 3, (Math.abs(n.getY(i)) > .5 ? p.getZ(i) : p.getY(i)) / 3); q.translate(X + x, y + h / 2, Z + z); dv.push(q); C.pushBox({ x0: X + x - w / 2, x1: X + x + w / 2, z0: Z + z - d / 2, z1: Z + z + d / 2, y0: y, h: y + h, mat: 'beton' }); };
    for (let i = -7; i < 8; i++) { const o = i * 6; bet(o, -R, 5.7, 3.2, 0.35); bet(o, R, 5.7, 3.2, 0.35); bet(-R, o, 0.35, 3.2, 5.7); bet(R, o, 0.35, 3.2, 5.7); }
    // atış poligonu, tırmanma/zıplama engelleri
    bet(24, -38, 17, 4.2, 0.6); for (const [x, z, w, h, d] of [[-22, 14, 4, 0.55, 1], [-22, 18, 4, 1.05, 1], [-22, 22, 4, 1.6, 1.4], [-14, 24, 1.2, 1.1, 7], [-28, 25, 1.2, 1.1, 7], [16, -25, 18, 0.95, 0.35]]) bet(x, z, w, h, d);
    const dvM = new THREE.Mesh(mergeGeometries(dv), new THREE.MeshStandardMaterial({ map: doku('beton', 1, 1), color: 0xa9a79f, roughness: 0.95 })); dvM.castShadow = dvM.receiveShadow = true; G.add(dvM);
    // hedef siluetleri
    const sh = new THREE.Shape(); sh.moveTo(-.24, 0); sh.lineTo(-.24, 1.0); sh.quadraticCurveTo(-.25, 1.42, -.1, 1.45); sh.absarc(0, 1.62, .15, Math.PI * 1.25, -Math.PI * .25, true); sh.lineTo(.1, 1.45); sh.quadraticCurveTo(.25, 1.42, .24, 1.0); sh.lineTo(.24, 0); const hg = new THREE.ExtrudeGeometry(sh, { depth: .03, bevelEnabled: false });
    const hm = new THREE.MeshStandardMaterial({ color: 0xb5482e, roughness: .7, metalness: .2 }), hk = []; for (let i = 0; i < 6; i++) { const q = hg.clone(), x = 17.5 + i * 2.6, z = -32 - (i % 3) * 2; q.translate(X + x, 0, Z + z); hk.push(q); C.pushBox({ x0: X + x - .24, x1: X + x + .24, z0: Z + z - .04, z1: Z + z + .06, h: 1.75, mat: 'metal' }); } const hM = new THREE.Mesh(mergeGeometries(hk), hm); hM.castShadow = true; G.add(hM);
    // araçlar, uçak, kum torbaları
    const koy = (ad, x, z, r, kut = 1) => { if (!C.ASSETS[ad]) return null; const m = C.normalized(ad); m.position.set(X + x, 0, Z + z); m.rotation.y = r; G.add(m); m.updateMatrixWorld(true); if (kut) { const b = new THREE.Box3().setFromObject(m); C.pushBox({ x0: b.min.x + .1, x1: b.max.x - .1, z0: b.min.z + .1, z1: b.max.z - .1, h: b.max.y * .95, mat: 'metal' }); } return m; };
    const u = koy('NakliyeUcagi', 0, 150, Math.PI, 0); if (u) u.position.y = 0; koy('AskeriKamyon', -34, -20, 0); koy('AskeriKamyon', -34, -8, 0); koy('ZirhliArac', -33, 4, 0); koy('Helikopter', 28, 26, 2.4); for (const [x, z, r] of [[8, -22, 0], [-8, -22, 0], [34, 6, Math.PI / 2]]) koy('Kum_Torbasi_Siper_1', x, z, r);
    // silah masaları
    this.masa = []; const ma = []; ['M416', 'AKM', 'M16', 'KSR29', 'R870', 'M60', 'VZ61'].forEach((s, i) => { const x = -9 + i * 3, z = -8, q = new THREE.BoxGeometry(2.2, .06, .8); q.translate(X + x, .82, Z + z); ma.push(q); for (const a of [-1, 1]) { const b = new THREE.BoxGeometry(.06, .8, .7); b.translate(X + x + a * 1, .4, Z + z); ma.push(b); } C.pushBox({ x0: X + x - 1.1, x1: X + x + 1.1, z0: Z + z - .4, z1: Z + z + .4, h: .85, mat: 'ahsap' }); this.masa.push([s, X + x, Z + z]); });
    const mM = new THREE.Mesh(mergeGeometries(ma), new THREE.MeshStandardMaterial({ map: doku('ahsap_zemin', 1, 1), color: 0x8d7a5c, roughness: .85 })); mM.castShadow = mM.receiveShadow = true; G.add(mM); C.scene.add(G); }
  basla(hedef, si) { // hedef {x,z,y}: iniş noktası ve uçuş yönü (herkeste aynı)
    this.kur(); const C = this.C, p = C.player(); this.hedef = hedef; this.g.visible = true; C.worldGroup.visible = false; for (const u of C.units.bots) u.rig.root.visible = false;
    this.faz = 'bekle'; this.t0 = performance.now(); this.sn = -1; p.state = 'ground'; p.pos.set(ALAN.x - 4.5 + si * 3, 0, ALAN.z + 6); p.yaw = 0; p.pitch = -0.04;
    this.deneme = []; const n0 = C.loot.length; for (const [s, x, z] of this.masa) if (C.ASSETS[s]) C.spawnLoot('w_' + s, x, z, .82); for (const l of C.loot.slice(n0)) { l.deneme = 1; l.m.userData.halka && (l.m.userData.halka.visible = false); } }
  // süren maça dönüş: uçak bölümü bittiyse doğrudan şehre
  atlaGec() { this.bitirBekle(); this.C.el('geri').classList.remove('on'); this.C.el('karart').style.opacity = 0; this.faz = 'savas'; }
  // maça ait eşyalar beklerken görünmez/alınmaz: updateLoot yalnız deneme eşyalarına bakar
  bitirBekle() { const C = this.C; for (let i = C.loot.length - 1; i >= 0; i--) if (C.loot[i].deneme) { C.lootSil(C.loot[i]); C.loot.splice(i, 1); } this.g.visible = false; C.worldGroup.visible = true; for (const u of C.units.bots) u.rig.root.visible = true; C.birak(); }
  ucakKur() { const C = this.C, h = this.hedef, d = this.yon = v(Math.sin(h.y), 0, Math.cos(h.y)); this.J = v(h.x, IRTIFA, h.z).addScaledVector(d, -40); this.uc = C.normalized('NakliyeUcagi'); this.uc.rotation.order = 'YXZ'; const s = this.uc.userData.size; this.mot = v(s.x * .23, s.y * .58, s.z * .08); C.scene.add(this.uc); this.sesU = C.loop('ucak_motor', 1);
    const f = this.fz = new THREE.Group(), m = new THREE.MeshStandardMaterial({ color: 0xd8dad6, roughness: .5, metalness: .4 }), k = new THREE.MeshStandardMaterial({ color: 0x9a2d22, roughness: .6 }); const gv = new THREE.Mesh(new THREE.CylinderGeometry(.14, .14, 2.6, 16).rotateX(Math.PI / 2), m), uc = new THREE.Mesh(new THREE.ConeGeometry(.14, .55, 16).rotateX(Math.PI / 2), k); uc.position.z = 1.57; f.add(gv, uc);
    for (let i = 0; i < 4; i++) { const w = new THREE.Mesh(new THREE.BoxGeometry(.02, .42, .5), k); w.position.set(Math.sin(i * Math.PI / 2) * .25, Math.cos(i * Math.PI / 2) * .25, -1.0); w.rotation.z = -i * Math.PI / 2; f.add(w); } f.visible = false; f.scale.setScalar(1.7); C.scene.add(f);
    this.vur = false; this.fzSes = false; this.alarm = 0; this.atildi = false; this.dustu = false; this.dugme = false; }
  konum(t, o = new V()) { o.copy(this.J).addScaledVector(this.yon, (t - KONUM) * HIZ); const s = Math.max(0, t - ISABET); o.y -= s * 2.2 + s * s * .55; return o; }
  guncelle(dt) { const C = this.C, p = C.player(); if (this.faz === 'savas') return; const t = this.sure;
    if (this.faz === 'bekle') { const k = Math.max(0, this.bekle - t), sn = Math.ceil(k), e = C.el('geri'); if (sn !== this.sn) { this.sn = sn; e.innerHTML = `<b>${sn}</b><span>saniye sonra uçağa bineceksiniz</span><small>Silahları dene · atışlar can ve istatistiklere sayılmaz${this.ek ? '<br>' + this.ek : ''}</small>`; e.classList.add('on'); if (sn <= 5 && sn > 0) C.play('bos_tetik', null, .7, 1.6); } C.el('karart').style.opacity = kar(this.bekle - .7, this.bekle, t);
      p.hp = 100; const a = p.ammo[p.gun]; if (a && a[1] < 200) a[1] = 200; if (t >= this.bekle) { e.classList.remove('on'); this.bitirBekle(); this.ucakKur(); p.state = 'ucak'; p.vel.set(0, 0, 0); this.faz = 'ucak'; this.t0 += this.bekle * 1000; } return; }
    // ---- uçak
    const u = this.uc, P = this.konum(t, u.position), sr = Math.max(0, t - ISABET), h = this.hedef; u.rotation.set(kar(ISABET, OTO, t) * .16 + Math.sin(t * 1.3) * .012, h.y, Math.sin(t * .9) * .02 - kar(ISABET, ISABET + 3, t) * .2 + (sr > 0 ? Math.sin(t * 9) * .02 * Math.exp(-sr * .5) : 0)); u.updateMatrixWorld(true); this.sesU?.set(P, 1, sr > 0 ? .82 : 1);
    const M = u.localToWorld(this.mot.clone()); C.el('karart').style.opacity = 1 - kar(.1, 1.1, t);
    // füze
    if (t > FUZE && !this.vur) { const f = this.fz, k = (t - FUZE) / (ISABET - FUZE), M2 = this.konum(ISABET, v()).add(M.clone().sub(P)), S = M2.clone().addScaledVector(this.yon, 160).add(v(Math.cos(h.y) * 190, -M2.y + 2, -Math.sin(h.y) * 190)); const e = k * k * .55 + k * .45, q = S.clone().lerp(M2, e); q.y += Math.sin(k * Math.PI) * 26; const once = f.visible ? f.position.clone() : S; f.visible = true; f.position.copy(q); f.lookAt(q.clone().multiplyScalar(2).sub(once)); if (!this.fzSes) { this.fzSes = true; C.play('fuze_islik', null, .8, .8); C.msg('FÜZE GELİYOR!', 2.4); }
      C.sprite(C.flashTex, q.clone().sub(q.clone().sub(once).normalize().multiplyScalar(3)), 3, .08, { add: true }); if ((this.izT -= dt) <= 0) { this.izT = .035; C.sprite(C.smokeTex, once, 1.6, 2.4, { color: 0xd8d4cc, grow: .7, op: .8 }); }
      if (k >= 1) { this.vur = true; f.visible = false; C.play('patlama', null, 1.2, .9); C.sprite(C.flashTex, M, 26, .4, { add: true, grow: 5 }); for (let i = 0; i < 12; i++) C.sprite(C.smokeTex, M.clone().add(v(C.rand(-3, 3), C.rand(-2, 3), C.rand(-3, 3))), C.rand(4, 7), C.rand(1.2, 2.4), { color: 0x3a332d, grow: 1.6 }); C.shake.t = 1.1; C.shake.a = .9; C.msg('UÇAK VURULDU! HEMEN ATLA!', 3); C.feed('Nakliye uçağı füzeyle vuruldu'); } }
    if (this.vur && !this.dustu) { if ((this.izT -= dt) <= 0) { this.izT = .045; C.sprite(C.smokeTex, M.clone().add(v(C.rand(-.5, .5), C.rand(-.3, .5), C.rand(-.5, .5))), 3.2, 3.6, { color: 0x24211f, grow: .75, vy: .8, op: .9 }); C.sprite(C.flashTex, M.clone().addScaledVector(this.yon, -1.5), C.rand(3.5, 6), .14, { add: true }); }
      if (p.state === 'ucak') { if ((this.alarm -= dt) <= 0) { this.alarm = 1.5; C.play('uyari', null, .5); } C.shake.t = Math.max(C.shake.t, .3); C.shake.a = Math.max(C.shake.a, .3); C.el('alarm').classList.add('on'); }
      if (P.y < 4) { this.dustu = true; C.explosion(v(P.x, 0, P.z), 0.1, 0, null); u.visible = false; this.sesU?.stop(); this.sesU = null; } }
    if (p.state === 'ucak') { p.pos.copy(P).y -= 3; p.rig.root.visible = false; const b = C.el('bChute'); if (t > ATLA && !this.atildi && !this.dugme) { this.dugme = true; b.textContent = 'ATLA'; b.style.display = 'block'; } if (t >= OTO || (t > ATLA && this.iste)) this.atla(); }
    else if (this.dustu || t > 40) this.bitir(); }
  atla() { if (this.atildi) return; if (this.sure < ATLA) return; this.atildi = true; this.iste = false; const C = this.C, p = C.player(); if (this.sure > 24) p.pos.copy(this.konum(24)).y -= 3; C.el('alarm').classList.remove('on'); C.atla(this.yon.clone().multiplyScalar(HIZ * .35)); }
  // sahne kamerası; false dönerse oyuncu kamerası çalışır
  kamera(cam) { const p = this.C.player(); if (this.faz !== 'ucak' || p?.state !== 'ucak' || !this.uc) return false; const t = this.sure, P = this.uc.position, y = this.yon, s = v(Math.cos(this.hedef.y), 0, -Math.sin(this.hedef.y)), o = v(), L = this.uc.userData.size.z; let bak = P.clone();
    if (t < 4) o.copy(P).addScaledVector(y, L * (1.05 - t * .1)).addScaledVector(s, L * (.62 + t * .06)).add(v(0, L * .16, 0));
    else if (t < FUZE + .25) { o.copy(P).addScaledVector(y, -L * 1.25).addScaledVector(s, L * .3).add(v(0, L * .32, 0)); bak.addScaledVector(y, L * .9); }
    else if (!this.vur && t < ISABET - .75) { const f = this.fz.position, d = P.clone().sub(f).normalize(); o.copy(f).addScaledVector(d, -13).add(v(0, 2.2, 0)); bak.lerp(f, .35); }
    else if (t < ISABET + 1.6) { o.copy(P).addScaledVector(y, L * .55).addScaledVector(s, L * 1.05).add(v(0, L * .1, 0)); }
    else { o.copy(P).addScaledVector(y, -L * .95).addScaledVector(s, L * .75).add(v(0, L * .42, 0)); bak.addScaledVector(y, L * .2); }
    cam.position.copy(o); cam.up.set(0, 1, 0); cam.lookAt(bak); cam.fov = 58; cam.updateProjectionMatrix(); return true; }
  bitir() { const C = this.C; if (this.uc) C.scene.remove(this.uc); if (this.fz) C.scene.remove(this.fz); this.uc = this.fz = null; this.sesU?.stop(); this.sesU = null; this.faz = 'savas'; }
  kapat() { if (this.g) this.g.visible = false; this.C.worldGroup.visible = true; for (const id of ['geri', 'alarm']) this.C.el(id).classList.remove('on'); this.C.el('karart').style.opacity = 0; this.bitir(); }
}
