// Maç girişi: bekleme alanı (40 sn, Çanakkale'de 30) → nakliye uçağı haritayı baştan sona geçer → istediğin yerde atla. Süreler gerçek saate bağlıdır, takımda aynı anda ilerler.
import * as THREE from 'three';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';
import { IMG } from './doku.js';
import { ASKERI, desenNo, desenYukle, desenUygula, desenBirak } from './ucakui.js';
export const BEKLE = 40, ALAN = { x: 0, z: 6000, r: 44 };
const ATLA = 6, HIZ = 58, IRTIFA = 1500; // sunucudaki mac.js ile aynı sayılar
// (158) orta bölgeden geçen ve iki ucu karada olan yol (Çanakkale, sunucusuz deneme; çevrim içinde aynı hesabı sunucu yapar: sunucu/buyukharita.js karaRota)
export function karaRota(X, Z, su, [ox, oz]) { let en = null, ep = -1; for (let i = 0; i < 40; i++) { const r = 420 * Math.sqrt(Math.random()), b = Math.random() * 6.283, a = Math.random() * 6.283, px = ox + Math.cos(b) * r, pz = oz + Math.sin(b) * r, sx = Math.sin(a), sz = Math.cos(a), uz = (p, q, E) => Math.abs(q) < 1e-6 ? 1e9 : (E - Math.sign(q) * p) / Math.abs(q), g = Math.min(uz(px, -sx, X - 30), uz(pz, -sz, Z - 30)), L = g + Math.min(uz(px, sx, X - 30), uz(pz, sz, Z - 30)), x0 = px - sx * g, z0 = pz - sz * g; let ilk = -1, son = 0, n = 0; for (let k = 0; k <= L; k += 50) if (!su(x0 + sx * k, z0 + sz * k)) { if (ilk < 0) ilk = k; son = k; n++; } if (ilk < 0) continue; const k0 = Math.max(0, ilk - 100), k1 = Math.min(L, son + 100), u = k1 - k0, p = Math.min(1, n * 50 / u / .8) + Math.min(1, u / 2600); if (p > ep) { ep = p; en = [x0 + sx * k0, z0 + sz * k0, a, u]; } if (p >= 2) break; } return en || rota(X, Z); }
// uçuş çizgisi [giriş x, giriş z, yön, uzunluk] (çevrim içinde sunucu yollar)
export function rota(X, Z, R = Math.random) { const rn = (a, b) => a + R() * (b - a); let en = null; const enaz = Math.hypot(X, Z); for (let i = 0; i < 40; i++) { const px = rn(-.45, .45) * X, pz = rn(-.35, .35) * Z, a = rn(0, 6.283), sx = Math.sin(a), sz = Math.cos(a), k = (s, p, E) => Math.abs(s) < 1e-6 ? 1e9 : (E - Math.sign(s) * p) / Math.abs(s), ileri = Math.min(k(sx, px, X), k(sz, pz, Z)), geri = Math.min(k(-sx, px, X), k(-sz, pz, Z)), L = ileri + geri; if (!en || L > en[3]) en = [px - sx * geri, pz - sz * geri, a, L]; if (en[3] >= enaz) break; } return en; }
const V = THREE.Vector3, v = (x, y, z) => new V(x, y, z), kar = (a, b, t) => { t = Math.min(1, Math.max(0, (t - a) / (b - a))); return t * t * (3 - 2 * t); };
export class Giris {
  // C: rota(), ses(), scene, camera, normalized, ASSETS, pushBox, spawnLoot, loot, lootSil, play, loop, msg, feed, el(id), player(), worldGroup, units, rand, birak(), atla(), dokunmatik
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
    const u = koy('NakliyeUcagi', 0, 150, Math.PI, 0); if (u) u.position.y = 0; koy('ZirhliArac', -33, -20, 0); koy('ZirhliArac', -33, -8, 0); koy('ZirhliArac', -33, 4, 0); koy('Helikopter', 28, 26, 2.4); for (const [x, z, r] of [[8, -22, 0], [-8, -22, 0], [34, 6, Math.PI / 2]]) koy('Kum_Torbasi_Siper_1', x, z, r);
    // silah masaları
    this.masa = []; const ma = []; ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'Uzi', 'UMP', 'R870', 'Kar98', 'M24'].forEach((s, i) => { const x = -13 + i * 2.6, z = -8, q = new THREE.BoxGeometry(2.2, .06, .8); q.translate(X + x, .82, Z + z); ma.push(q); for (const a of [-1, 1]) { const b = new THREE.BoxGeometry(.06, .8, .7); b.translate(X + x + a * 1, .4, Z + z); ma.push(b); } C.pushBox({ x0: X + x - 1.1, x1: X + x + 1.1, z0: Z + z - .4, z1: Z + z + .4, h: .85, mat: 'ahsap' }); this.masa.push([s, X + x, Z + z]); });
    const mM = new THREE.Mesh(mergeGeometries(ma), new THREE.MeshStandardMaterial({ map: doku('ahsap_zemin', 1, 1), color: 0x8d7a5c, roughness: .85 })); mM.castShadow = mM.receiveShadow = true; G.add(mM); C.scene.add(G); }
  desen(go) { return this.C.askeri?.() ? ASKERI : desenNo(go); }
  basla(hedef, si) { // hedef {x,z,y}: iniş noktası ve uçuş yönü (herkeste aynı)
    this.irt = 0; /* kişisel uçakta (can55.js) daha alçak */ this.kur(); const C = this.C, p = C.player(); this.hedef = hedef; this.ds = this.desen(hedef); this.uk = hedef.uk || null; desenYukle(this.ds); this.r = hedef.r || C.rota(); this.hiz = C.hiz?.() || HIZ; this.oto = ATLA + this.r[3] / this.hiz; this.g.visible = true; C.worldGroup.visible = false; for (const u of C.units.bots) u.rig.root.visible = false;
    this.faz = 'bekle'; this.t0 = performance.now(); this.sn = -1; p.state = 'ground'; p.pos.set(ALAN.x - 4.5 + si * 3, 0, ALAN.z + 6); p.yaw = 0; p.pitch = -0.04;
    this.deneme = []; const n0 = C.loot.length; for (const [s, x, z] of this.masa) if (C.ASSETS[s]) C.spawnLoot('w_' + s, x, z, .82); for (const l of C.loot.slice(n0)) { l.deneme = 1; l.m.userData.halka && (l.m.userData.halka.visible = false); } }
  // süren maça dönüş: uçak bölümü bittiyse doğrudan şehre
  atlaGec() { this.bitirBekle(); this.C.el('geri').classList.remove('on'); this.C.el('karart').style.opacity = 0; this.faz = 'savas'; }
  // (145) süren maça yerden katılma (Çanakkale): bekleme alanı ve uçak kurulmaz, oyuncu doğrudan haritadaki yerindedir
  yerde() { const C = this.C; this.r = null; this.uk = null; this.hedef = null; this.iste = false; this.tut = false; this.faz = 'savas'; this.t0 = performance.now(); if (this.g) this.g.visible = false; C.worldGroup.visible = true; C.el('geri').classList.remove('on', 'uc'); C.el('karart').style.opacity = 0; C.birak(); }
  // maça ait eşyalar beklerken görünmez/alınmaz: updateLoot yalnız deneme eşyalarına bakar
  bitirBekle() { const C = this.C; for (let i = C.loot.length - 1; i >= 0; i--) if (C.loot[i].deneme) { C.lootSil(C.loot[i]); C.loot.splice(i, 1); } this.g.visible = false; C.worldGroup.visible = true; for (const u of C.units.bots) u.rig.root.visible = true; C.birak(); }
  ucakKur() { const C = this.C, [x, z, y] = this.r, d = this.yon = v(Math.sin(y), 0, Math.cos(y)); this.J = v(x, this.irt || IRTIFA, z); this.uc = C.normalized('NakliyeUcagi'); this.uc.rotation.order = 'YXZ'; desenUygula(this.uc, this.ds); C.havadan?.(); this.kamHazir = false; C.scene.add(this.uc); this.sesU = C.loop('ucak_motor', 1);
    this.atildi = false; this.dugme = false; this.uS = -1; const p = C.player(); p.yaw = this.yaw0 = Math.atan2(-d.x, -d.z) - 2.05; p.pitch = this.pit0 = -.04; } // ilk bakış uçağın yanından: burun solda, kuyruk ve kart sağda
  konum(t, o = new V()) { return o.copy(this.J).addScaledVector(this.yon, (t - ATLA) * this.hiz); }
  guncelle(dt) { const C = this.C, p = C.player(); if (this.faz === 'savas') return; const t = this.sure;
    if (this.faz === 'bekle') { const k = Math.max(0, this.bekle - t), sn = Math.ceil(k), e = C.el('geri'); if (sn !== this.sn) { this.sn = sn; e.innerHTML = `<b>${sn}</b><span>saniye sonra uçağa bineceksiniz</span><small>Silahları dene · atışlar can ve istatistiklere sayılmaz${this.ek ? '<br>' + this.ek : ''}</small>`; e.classList.add('on'); if (sn <= 5 && sn > 0) C.play('bos_tetik', null, .7, 1.6); } C.el('karart').style.opacity = kar(this.bekle - .7, this.bekle, t);
      p.hp = 100; const a = p.ammo[p.gun]; if (a && a[1] < 200) a[1] = 200; if (t >= this.bekle) { e.classList.remove('on'); this.bitirBekle(); this.ucakKur(); p.state = 'ucak'; p.vel.set(0, 0, 0); this.faz = 'ucak'; this.t0 += this.bekle * 1000; } return; }
    // ---- uçak: haritanın bir ucundan öbürüne düz uçar; herkes aynı uçakta, isteyen istediği yerde atlar
    const u = this.uc; if (!u) return; const P = this.konum(t, u.position); u.rotation.set(Math.sin(t * .7) * .008, this.r[2], Math.sin(t * .5) * .018); u.updateMatrixWorld(true); this.sesU?.set(P, p.state === 'ucak' ? .75 : 1, 1); C.el('karart').style.opacity = 1 - kar(.55, 1.45, t) /* ilk kareler (harita dokusu, uçak) karanlıkta hazırlanır */;
    if (p.state === 'ucak') { p.pos.copy(P).y -= 3; p.rig.root.visible = false; // sayaç, ATLA butonu ve kart: ucakui.js
      if (t >= this.oto || (t > ATLA && this.iste)) this.atla(); }
    else if (t > this.oto + 14) this.bitir(); }
  atla() { if (this.atildi) return; if (this.sure < ATLA) return; this.atildi = true; this.iste = false; const C = this.C, p = C.player(); if (Math.abs(p.yaw - this.yaw0) < .12) p.yaw = Math.atan2(-this.yon.x, -this.yon.z); /* bakışı hiç çevirmediyse uçuş yönüne bakarak atlar */ if (this.sure > this.oto) p.pos.copy(this.konum(this.oto)).y -= 3; C.el('geri').classList.remove('on', 'uc'); C.atla(this.yon.clone().multiplyScalar(HIZ * .35)); }
  // sahne kamerası; false dönerse oyuncu kamerası çalışır
  kamera(cam) { const p = this.C.player(); if (this.faz !== 'ucak' || p?.state !== 'ucak' || !this.uc) return false; const t = this.sure, P = this.uc.position, y = this.yon, L = this.uc.userData.size.z, s = v(y.z, 0, -y.x), k = kar(2.6, 4.4, t); this.kamHazir = k > .97;
    // açılış: önden geçiş; sonra uçağın çevresinde parmakla çevrilen serbest bakış
    const e = Math.max(-1.15, Math.min(.35, p.pitch)), o1 = P.clone().addScaledVector(y, L * (1.1 - t * .12)).addScaledVector(s, L * (.6 + t * .05)).add(v(0, L * .16, 0)), b = v(-Math.sin(p.yaw) * Math.cos(e), Math.sin(e), -Math.cos(p.yaw) * Math.cos(e)), o2 = P.clone().addScaledVector(b, -L * 1.08).add(v(0, L * .05, 0));
    cam.position.copy(o1).lerp(o2, k); cam.up.set(0, 1, 0); cam.lookAt(P.clone().addScaledVector(b, L * 1.2 * k)); if (cam.fov !== 62) { cam.fov = 62; cam.updateProjectionMatrix(); } return true; }
  // lobiden izleyen: arkadaşı henüz atlamadıysa uçağı çevreden görür; atlayınca oyuncu kamerasına geçilir
  seyirUcak(cam, B, t0, u, kok) { const t = (performance.now() - t0) / 1000 - B.bek; if (!B.go?.r || u?.durum !== 1 || t < 0) { if (this.uc && this.faz === 'savas') this.bitir(); return false; }
    if (!this.uc) { this.r = B.go.r; this.ds = this.desen(B.go); this.uk = B.go.uk || null; this.hiz = this.C.hiz?.() || HIZ; this.oto = ATLA + this.r[3] / this.hiz; this.ucakKur(); }
    const P = this.konum(Math.min(t, this.oto), this.uc.position), y = this.yon, L = this.uc.userData.size.z; this.uc.rotation.set(0, this.r[2], Math.sin(t * .5) * .018); this.sesU?.set(P, .75, 1); if (kok) kok.visible = false;
    cam.position.copy(P).addScaledVector(y, -L * 1.4); cam.position.y += L * .5; cam.up.set(0, 1, 0); cam.lookAt(P.clone().addScaledVector(y, L * 1.2)); if (cam.fov !== 62) { cam.fov = 62; cam.updateProjectionMatrix(); } return true; }
  bitir() { const C = this.C; this.kamHazir = false; if (this.uc) { C.scene.remove(this.uc); if (this.uc.userData.desen != null) this.uc.traverse(o => o.isMesh && o.material.dispose()); desenBirak(); } this.uc = null; this.sesU?.stop(); this.sesU = null; this.faz = 'savas'; }
  // maç bitti: bekleme alanı bellekten çıkar (sonraki maçta yeniden kurulur). Çarpışma kutularını oyun siler.
  sil(koru) { if (!this.g) return; this.g.removeFromParent(); this.g.traverse(o => { if (!o.isMesh) return; o.geometry.dispose(); for (const m of [].concat(o.material)) { for (const k of ['map', 'normalMap']) if (!koru?.has(m[k])) m[k]?.dispose(); m.dispose(); } }); this.g = null; }
  kapat() { if (this.g) this.g.visible = false; this.C.worldGroup.visible = true; this.C.el('geri').classList.remove('on', 'uc'); this.C.el('karart').style.opacity = 0; this.bitir(); }
}
