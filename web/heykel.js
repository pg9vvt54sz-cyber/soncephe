// SON CEPHE – ölüm sandığının üstündeki asker heykeli: oyunun kendi askerinden, elinde tüfekle, bir kez pişirilir (kemiksiz, hafif tek geometri).
// Bütün sandıklar aynı geometriyi paylaşır; rengi ve ışıltısı sandığın deseninden gelir. Yeni model dosyası yoktur.
import * as THREE from './lib/three.module.js';
import { mergeGeometries, mergeVertices } from './lib/x/utils/BufferGeometryUtils.js';
export const BOY = .74; // metre
// kok: pozu verilmiş karakter (kemik matrisleri güncel). Görünen ağlar dünya konumunda düz geometriye çevrilir.
export function heykelPisir(kok) {
  kok.updateMatrixWorld(true); const L = [], v = new THREE.Vector3(), gorunur = o => { for (let p = o; p; p = p.parent) { if (!p.visible) return false; if (p === kok) break; } return true; };
  kok.traverse(o => { if (!o.isMesh || !gorunur(o) || !o.geometry?.attributes?.position || o.material?.transparent && o.material.opacity < .5) return; const g = o.geometry, p = g.attributes.position, ix = g.index, n = ix ? ix.count : p.count, yer = new Map(), K = [], I = []; if (o.isSkinnedMesh) o.skeleton.update();
    for (let i = 0; i < n; i++) { const a = ix ? ix.getX(i) : i; let b = yer.get(a); if (b === undefined) { yer.set(a, b = K.length / 3); v.fromBufferAttribute(p, a); if (o.isSkinnedMesh) o.applyBoneTransform(a, v); v.applyMatrix4(o.matrixWorld); K.push(v.x, v.y, v.z); } I.push(b); }
    if (!I.length) return; const y = new THREE.BufferGeometry(); y.setAttribute('position', new THREE.Float32BufferAttribute(K, 3)); y.setIndex(I); L.push(y); });
  if (!L.length) return null; let g = mergeVertices(mergeGeometries(L), .004); g.computeBoundingBox(); const b = g.boundingBox, s = BOY / Math.max(.1, b.max.y - b.min.y); g.translate(-(b.min.x + b.max.x) / 2, -b.min.y, -(b.min.z + b.max.z) / 2); g.scale(s, s, s); g.computeVertexNormals();
  const p = g.attributes.position, d = new Float32Array(p.count * 3); for (let i = 0; i < p.count; i++) { d[i * 3] = p.getZ(i) * .5; d[i * 3 + 1] = p.getX(i) * .8; d[i * 3 + 2] = p.getY(i); } g.setAttribute('dsp', new THREE.BufferAttribute(d, 3)); g.computeBoundingSphere(); return g; }
// altlık: köşeli madalyon kaide (sandık kapağına oturur)
export function kaide() { const g = mergeGeometries([new THREE.CylinderGeometry(.2, .245, .05, 8), new THREE.CylinderGeometry(.165, .19, .035, 8).translate(0, .042, 0)]); g.deleteAttribute('uv'); const p = g.attributes.position, d = new Float32Array(p.count * 3); for (let i = 0; i < p.count; i++) { d[i * 3 + 1] = p.getY(i); d[i * 3 + 2] = p.getX(i) + p.getZ(i) * .5; } g.setAttribute('dsp', new THREE.BufferAttribute(d, 3)); return g; }
