// SON CEPHE – gölge geçişi. Şehrin gölgesi kalite basamağına göre birkaç karede bir çizilip saklanır; karakter ve araçların gölgesi HER KARE yeniden çizilir.
// (Eskiden bütün gölge haritası 2–3 karede bir yenilenirdi: koşan karakterin üstüne kendi eski yerinin gölgesi düşer, içinden ikinci bir karakter çıkıyormuş gibi titrerdi.)
import * as THREE from './lib/three.module.js';
// three.js bütün gölgeleri tek derinlik malzemesiyle çizer; iskeletli, çoğaltılmış ve düz parçalar ardı ardına geldikçe malzemenin programını her seferinde yeniden arar (şehirde karede ~30 kez).
// Her tür parça kendi derinlik malzemesini kullanır. Saydamlık kesimli (yaprak, tel) malzemeler eskisi gibi three.js'in kendi kopyasını alır.
const DM = [0, 1, 2].map(() => new THREE.MeshDepthMaterial({ depthPacking: THREE.RGBADepthPacking })), kesik = m => m.alphaTest > 0 || m.displacementMap;
const derin = (S, sec) => Object.defineProperty(S.prototype, 'customDepthMaterial', { configurable: true, get() { const m = this.material; if (Array.isArray(m) ? m.some(kesik) : kesik(m)) return undefined; return sec(this); }, set(v) { Object.defineProperty(this, 'customDepthMaterial', { value: v, writable: true, configurable: true }); } });
derin(THREE.SkinnedMesh, () => DM[0]); derin(THREE.InstancedMesh, o => o.instanceColor ? DM[2] : DM[1]);
// İskelet verisi (kemik dokusu) çizim başlamadan topluca gönderilir. three.js bunu karakter çizilirken, geçişin ortasında yapar; iPhone gibi karoyla çizen ekran kartlarında
// geçiş her karakterde bölünür, bütün ekran belleğe yazılıp geri okunur. (Telefon ölçümü: 1 kişide kare başına 9 ms, 8–12 kişide 15–16 ms ek süre.)
const BEK = new Set(), SONRA = new Set(); let IR = null, icerde = false;
function iskIzle(asil) { return function () { if (IR) { if (this._yk === IR.info.render.frame) return; if (this._atla) { this._atla = false; return; } if (icerde) SONRA.add(this); else BEK.add(this); } asil.call(this); }; }
THREE.Skeleton.prototype.update = iskIzle(THREE.Skeleton.prototype.update);
export const iskeletSar = f => iskIzle(f);
function iskYukle(R) { const k = R.info.render.frame; for (const s of SONRA) if (!BEK.has(s) && s.boneTexture) { s.update(); BEK.add(s); } SONRA.clear(); for (const s of BEK) if (s.boneTexture) { R.initTexture(s.boneTexture); s._yk = k; } BEK.clear(); } // SONRA: geçen karede yalnız gölgesi çizilen (ekran dışındaki) karakterler
export function golgeKur(C) { // C: renderer, gunes(): yönlü ışık, savasta(): bool, liste(out): hareketli kökler, merkez(): gölge alanının ortası
  const R = C.renderer, SM = R.shadowMap, asil = SM.render, D = [], gizli = [], A = new THREE.Matrix4(), B = new THREE.Matrix4(), a0 = new THREE.Matrix4(), b0 = new THREE.Matrix4(), kok = { visible: true, layers: new THREE.Layers(), children: [] }; let sakli = null, bozuk = false;
  const G = { tam: true, her: 1, UZAK: 56, sayac: { tam: 0, ara: 0 } };
  const cagir = (L, s, k) => { SM.needsUpdate = true; asil.call(SM, L, s, k); };
  function kopya(kay, hed, w, h) { const gl = R.getContext(), P = R.properties, a = P.get(kay).__webglFramebuffer, b = P.get(hed).__webglFramebuffer; if (!a || !b) throw new Error('çerçeve yok'); R.state.bindFramebuffer(gl.READ_FRAMEBUFFER, a); R.state.bindFramebuffer(gl.DRAW_FRAMEBUFFER, b); R.state.setScissorTest(false); gl.blitFramebuffer(0, 0, w, h, 0, 0, w, h, gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT, gl.NEAREST); R.state.bindFramebuffer(gl.READ_FRAMEBUFFER, null); R.state.bindFramebuffer(gl.DRAW_FRAMEBUFFER, null); }
  // three.js iskeleti "kare numarası" ile bir kez günceller; gölge geçişi numarayı bir ileri yazdığından, gölgenin çizilmediği sonraki karede gövde bir önceki karenin yerinde kalıyor,
  // kask/çanta/silah ise yeni yerde çiziliyordu (koşarken iç içe iki karakter). Her çizimden önce numara ilerletilir: gövde ve teçhizat hep aynı karededir.
  IR = R; const cz = R.render; R.render = function (s, k) { R.info.render.frame++; return cz.call(R, s, k); };
  SM.render = function (L, s, k) { iskYukle(R); icerde = true; try { return golgeCiz(L, s, k); } finally { icerde = false; } };
  function golgeCiz(L, s, k) { if (!SM.enabled || !SM.needsUpdate || !L.length || !C.savasta()) return asil.call(SM, L, s, k); const g = C.gunes(), sh = g.shadow, m = C.merkez(); D.length = gizli.length = 0; C.liste(D);
    for (const o of D) if (o.visible && Math.hypot(o.position.x - m.x, o.position.z - m.z) > G.UZAK) { gizli.push(o); o.visible = false; } // gölge alanının dışındaki karakter gölge haritasına boşuna çizilmez
    try { if (G.her <= 1 || bozuk || L.length !== 1 || L[0] !== g || !R.capabilities.isWebGL2) { cagir(L, s, k); G.sayac.tam++; return; }
      kok.children.length = 0; for (const o of D) if (o.visible) kok.children.push(o); const w = sh.mapSize.x, h = sh.mapSize.y;
      if (G.tam || !sakli || !sh.map || sakli.width !== w || sakli.height !== h) { // şehir: saklanan haritaya, hareketliler gizliyken
        if (sakli && (sakli.width !== w || sakli.height !== h)) { sakli.dispose(); sakli = null; } if (!sh.map) { cagir(L, s, k); } sakli ||= new THREE.WebGLRenderTarget(w, h, { minFilter: THREE.NearestFilter, magFilter: THREE.NearestFilter }); const n = kok.children.length; for (let i = 0; i < n; i++) kok.children[i].visible = false;
        const asilHarita = sh.map; sh.map = sakli; try { cagir(L, s, k); } finally { sh.map = asilHarita; for (let i = 0; i < n; i++) kok.children[i].visible = true; } A.copy(g.matrixWorld); B.copy(g.target.matrixWorld); }
      // hareketliler: aynı ışık çerçevesiyle, saklanan şehrin üstüne
      const hd = R.getRenderTarget(), kup = R.getActiveCubeFace(), mip = R.getActiveMipmapLevel(); kopya(sakli, sh.map, w, h); R.setRenderTarget(hd, kup, mip); a0.copy(g.matrixWorld); b0.copy(g.target.matrixWorld); g.matrixWorld.copy(A); g.target.matrixWorld.copy(B); const sil = R.clear; R.clear = () => {}; try { cagir(L, kok, k); } finally { R.clear = sil; g.matrixWorld.copy(a0); g.target.matrixWorld.copy(b0); } G.sayac.ara++;
    } catch (e) { if (!bozuk) console.warn('gölge saklama kapatıldı', e.message); bozuk = true; cagir(L, s, k); } finally { for (const o of gizli) o.visible = true; } };
  G.onden = S => { for (const s of S) { if (!s.boneTexture) continue; s._atla = false; s._yk = -1; s.update(); BEK.delete(s); R.initTexture(s.boneTexture); s._atla = true; } }; // birinci şahıs kolları: ana sahneden ÖNCE gönderilir
  G.birak = () => { sakli?.dispose(); sakli = null; const g = C.gunes(); g?.shadow.map?.dispose(); if (g) g.shadow.map = null; }; // lobide ve arka planda gölge yüzeyleri (2048² = 67 MB) ekran kartında tutulmaz
  return G; }
