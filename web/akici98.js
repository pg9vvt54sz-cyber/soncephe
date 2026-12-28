// SON CEPHE – (98) akıcılık: kalabalıkta kare süresini ve anlık donmaları azaltan iki iş. Görüntü değişmez.
import * as THREE from './lib/three.module.js';
const { SkinnedMesh, Sphere } = THREE;

// 1) Görünürlük küresi: three.js, yeni görünen her iskeletli parçanın (asker, kostüm) bütün köşelerini tek tek kemiklerle hesaplıyordu: bilgisayarda parça başına 1–4 ms, telefonda kat kat fazlası; her yeni düşman ekrana girişte takılma.
// Karakterlerde zaten kullanılan geniş küre yeter (karlod.js ile aynı ölçü): geometri başına bir kez hesaplanır.
SkinnedMesh.prototype.computeBoundingSphere = function () { const g = this.geometry; if (!g.boundingSphere) g.computeBoundingSphere(); (this.boundingSphere ||= new Sphere()).copy(g.boundingSphere).radius *= 1.9; };

// 2) Ön hazırlık: yakındaki ama henüz ekrana girmemiş nesnelerin dokusu ve gölgelendiricisi, işi hafif olan karelerde birer birer hazırlanır. Köşeyi dönünce hepsi aynı karede yüklenip oyunu dondurmaz.
export function onHazir98(C) { // C: renderer, scene, camera
  const R = C.renderer, gor = new WeakSet(), sira = [], P = new THREE.Vector3(), Q = new THREE.Vector3(), A = { doku: 0, prog: 0, en: 0 }; let yigin = [], bek = 0, sonB = 0;
  const uygun = t => t?.isTexture && !t.isRenderTargetTexture && !t.isVideoTexture && t.version > 0 && t.image && t.image.complete !== false && !(t.isCompressedTexture && !t.mipmaps?.length) /* (121) verisi bırakılmış doku yeniden yüklenemez */ && !(R.properties.get(t).__webglTexture);
  A.kare = (is, butce, sakin) => { // sakin: oyuncu duruyor ya da havada; o zaman her karede, koşarken saniyede en çok üç büyük doku yüklenir (hepsi aynı kareye yığılmaz)
    if (is > butce * .6) return; const t0 = performance.now(); // is: önceki karenin işi (ms)
    if (!yigin.length && !sira.length) { if (++bek < 20) return; bek = 0; yigin.push(C.scene); }
    for (let n = 0; n < 160 && yigin.length; n++) { const o = yigin.pop(), giz = !o.visible || o._giz98; /* gizli duran yakın nesne (yerdeki eşya, ev içi) az sonra görünür: o da hazırlanır */ const m = o.material; if (m && !Array.isArray(m) && !gor.has(m) && (o.isMesh || o.isInstancedMesh)) { P.setFromMatrixPosition(o.matrixWorld); if (o.isInstancedMesh && !giz || P.distanceToSquared(Q.setFromMatrixPosition(C.camera.matrixWorld)) < (giz ? 45 * 45 : 90 * 90)) { gor.add(m); sira.push(o); } } for (const c of o.children) { c._giz98 = giz; yigin.push(c); } }
    const o = sira[0]; if (!o) return; const m = o.material; for (const k in m) if (m[k] && uygun(m[k])) { if (!sakin && (m[k].image.width || 0) > 256 && t0 - sonB < 300) { if (sira.length > 1) sira.push(sira.shift()); return; } sonB = t0; R.initTexture(m[k]); A.doku++; A.en = Math.max(A.en, performance.now() - t0); return; } // karede tek doku
    sira.shift(); if (!o.parent || R.properties.get(m).currentProgram) return; try { R.compile(o, C.camera, C.scene); A.prog++; } catch {} A.en = Math.max(A.en, performance.now() - t0); };
  A.sifirla = () => { yigin = []; sira.length = 0; bek = 0; }; return A; }
