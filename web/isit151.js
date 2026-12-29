import * as THREE from './lib/three.module.js';
// SON CEPHE – (151) ön ısıtma: maçta ilk kez kullanılacak her şey yükleme perdesinin arkasında BİR KEZ gerçekten çizilir.
// Ekran kartı programı yalnız derlenince değil, ilk çizimde de iş çıkarır (bağlanması beklenir, değişken yerleri okunur, köşe düzeni kurulur). Eskiden ilk atış, ilk dürbün, ilk bıçak,
// ilk bomba ve ilk ölüm sandığı oyunun ortasında kareyi uzatıyordu. Görüntü, malzeme ve kural değişmez; örnekler perde açılırken sahneden çıkar.
// gölge geçişinin biçimleri (düz / çoğaltılmış / renkli çoğaltılmış × dokulu kesim / dolu): malzemeler bütün oturum yaşar, programları silinmez
let GM = null, GG = null; function golgeOrnek() { if (GG) return GG; { const t = new THREE.DataTexture(new Uint8Array([255, 255, 255, 255]), 1, 1); t.needsUpdate = true; GM = []; for (const d of [0, 1]) GM.push(new THREE.MeshLambertMaterial({ map: d ? t : null, alphaTest: d ? .4 : 0 })); }
  const g = new THREE.Group(), geo = new THREE.PlaneGeometry(1, 1), m4 = new THREE.Matrix4(); for (const m of GM) for (const b of [0, 1, 2]) { const o = b ? new THREE.InstancedMesh(geo, m, 1) : new THREE.Mesh(geo, m); if (b) o.setMatrixAt(0, m4); if (b === 2) o.setColorAt(0, new THREE.Color(1, 1, 1)); o.castShadow = o.receiveShadow = true; o.frustumCulled = false; g.add(o); } return GG = g; }
export function isitKur({ renderer, scene, vmScene, vmCam }) {
  const K = [], son = []; let G = null; const I = { ms: 0, kaldi: 0, get acik() { return !!G; } };
  // derlenen bütün programlar hazır olana kadar bekler; ana iş parçacığı durmaz (yükleme çubuğu akar). Hazır programı sormak bedavadır
  I.bekle = async ms => { const t0 = performance.now(), L = renderer.info.programs; for (;;) { let n = 0; for (const p of L) if (!p.isReady()) n++; I.kaldi = n; I.ms = Math.round(performance.now() - t0); if (!n || I.ms > ms) return !n; await new Promise(r => setTimeout(r, 24)); } };
  // g: örneklerin kökü. Görünür ve elenmez yapılır; perde açılana kadar gerçek karelerde (gölge geçişi dahil) çizilir
  I.sergile = g => { I.topla(); G = g; g.traverse(o => { K.push(o, o.visible, o.frustumCulled); o.visible = true; o.frustumCulled = false; }); scene.add(g); g.updateMatrixWorld(true); };
  I.sonra = f => { son.push(f); };
  // gölge örnekleri sahnede yalnız gölge geçişi sürerken durur: renkli geçişin 12 programı boşuna derlenmez
  I.golge = () => { if (!G || !renderer.shadowMap.enabled) return; const g = golgeOrnek(), S = renderer.shadowMap, r0 = S.render, K = G; K.add(g); g.updateMatrixWorld(true); K.remove(g); S.render = function () { K.add(g); try { return r0.apply(this, arguments); } finally { K.remove(g); } }; son.push(() => { S.render = r0; }); };
  // birinci şahıs sahnesi (kollar, silahlar, kovan, bıçak) perdenin arkasında bir kez çizilir
  I.goz = () => { const L = []; vmScene.traverse(o => { L.push(o, o.visible, o.frustumCulled); o.visible = true; o.frustumCulled = false; }); try { vmScene.updateMatrixWorld(true); renderer.render(vmScene, vmCam); } finally { for (let i = 0; i < L.length; i += 3) { L[i].visible = L[i + 1]; L[i].frustumCulled = L[i + 2]; } } };
  // fotoğraf gökyüzü: uçağa binince ilk kez görünür ve o karede küpe çevrilirdi (resim yüklenir, altı yüz çizilir). Küp üç.js'de saklanır; burada bir kez yapılır
  I.gok = t => { if (!t?.isTexture) return; const s = new THREE.Scene(); s.background = t; renderer.render(s, vmCam); };
  I.topla = () => { if (G) { const ic = o => { while (o && o !== G) o = o.parent; return !!o; }; for (let i = 0; i < K.length; i += 3) { K[i].frustumCulled = K[i + 2]; if (ic(K[i])) K[i].visible = K[i + 1]; /* perde kapalıyken oyunun kendisi aldıysa (havan, obüs) görünürlüğüne dokunulmaz */ } K.length = 0; G.removeFromParent(); G.clear(); /* örneklerden birini saklayan sistem ötekileri bellekte tutmasın */ G = null; } for (const f of son.splice(0)) try { f(); } catch (e) { console.warn('ön ısıtma', e.message); } };
  return I; }
