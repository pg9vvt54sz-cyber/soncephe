// SON CEPHE – ince karakter: kol, bacak, boyun ve kafa kendi kemik eksenine doğru daraltılır. Köşeler yüklenen modelde bir kez, bağlama duruşunda taşınır;
// iskelet, klipler, eller ve silah tutuşu değişmez. Uzak ayrıntı düzeyleri aynı köşeleri kullandığı için onlar da incelir. Asıl model dosyaları olduğu gibi durur.
import * as THREE from './lib/three.module.js';
const YAN = { Shoulder: .93, UpperArm: .82, LowerArm: .82, UpperLeg: .81, LowerLeg: .81, Foot: .92, Toes: .92, Neck: .87 }, GOVDE = { Hips: .88, Spine: .86, Chest: .89, UpperChest: .91 }; // eksene dik daralma
export const KAFA = .90; // kafa kendi köküne göre her yönde
const V = () => new THREE.Vector3(), tur = n => n.replace(/^(Left|Right)_/, '');
export function incelt(sahne) { const bit = new Set(); let n = 0; sahne.updateMatrixWorld(true);
  sahne.traverse(o => { if (!o.isSkinnedMesh || bit.has(o.geometry)) return; const g = o.geometry, P = g.attributes.position, SI = g.attributes.skinIndex, SW = g.attributes.skinWeight; if (!P || !SI || !SW) return; bit.add(g);
    // her kemik için bağlama duruşundaki kök, eksen ve daralma (ağın kendi uzayında)
    const B = o.skeleton.bones, ter = o.bindMatrix.clone().invert(), kok = B.map((b, i) => V().setFromMatrixPosition(o.skeleton.boneInverses[i].clone().invert()).applyMatrix4(ter));
    const K = B.map((b, i) => { const t = tur(b.name); if (t === 'Head') return { bas: 1, k: KAFA, a: kok[i] }; const k = YAN[t] ?? GOVDE[t]; if (!k) return null; const c = b.children.filter(q => q.isBone && B.includes(q)), h = c.find(q => /LowerArm|Hand|LowerLeg|Foot|Toes|Head|Neck|Chest|Spine|UpperArm/.test(q.name) && !/Shoulder/.test(q.name)) || c[0]; let e; if (h) e = kok[B.indexOf(h)].clone().sub(kok[i]); else { const p = B.indexOf(b.parent); if (p < 0) return null; e = kok[i].clone().sub(kok[p]); } if (e.lengthSq() < 1e-12) return null; return { k, a: kok[i], e: e.normalize() }; });
    if (!K.some(Boolean)) return; const p = V(), d = V(), top = V(), si = ['getX', 'getY', 'getZ', 'getW'];
    for (let v = 0; v < P.count; v++) { p.fromBufferAttribute(P, v); top.set(0, 0, 0); let ag = 0; for (const q of si) { const w = SW[q](v); if (w <= 0) continue; ag += w; const b = K[SI[q](v)]; if (!b) continue; d.subVectors(p, b.a); if (!b.bas) d.addScaledVector(b.e, -d.dot(b.e)); top.addScaledVector(d, (b.k - 1) * w); } if (ag > 0 && top.lengthSq() > 0) { p.addScaledVector(top, 1 / ag); P.setXYZ(v, p.x, p.y, p.z); n++; } }
    P.needsUpdate = true; if (P.data) P.data.needsUpdate = true; g.boundingBox = g.boundingSphere = null; }); return n; }
