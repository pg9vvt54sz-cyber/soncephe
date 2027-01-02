// SON CEPHE – hareketli Blender parçaları (Çanakkale 1915): gemi, kule, namlu, roketatar, havan. Aynı parçanın aynı ayrıntı düzeyi tek örnekli çizimdir; her karede yeniden dizilir.
// Parçalar yapı takımındadır (harita/c1915/kit.bin, cnk1915.js); malzeme de takımınkidir. Uzak katmanda (sis sınırının ötesi) kes/uzak malzemeleri kullanılır.
import * as THREE from './lib/three.module.js';
const M4 = THREE.Matrix4, _m = new M4(), _s = new M4();
export function parcaKur(C15, sahne, golge = false) { const P = new Map(), G = new THREE.Group(); G.name = 'parca15'; G.matrixAutoUpdate = false; sahne.add(G); const X = { G, cagri: 0, ucgen: 0 };
  X.var = ad => !!C15.kit.K[ad]; X.sayi = (ad, d) => (C15.kit.K[ad]?.L[d]?.kati?.index.count || 0) / 3;
  const al = (ad, d, mt, n) => { const k = ad + '|' + d + '|' + mt; let q = P.get(k); if (q && q.kap >= n) return q; const l = C15.kit.K[ad].L[d], kap = Math.max(4, n * 2), g = new THREE.BufferGeometry(); for (const a in l.kati.attributes) g.setAttribute(a, l.kati.attributes[a]); g.setIndex(l.kati.index); g.boundingSphere = l.kati.boundingSphere; const su = new Float32Array(kap * 2); for (let i = 0; i < kap; i++) { su[i * 2] = l.su; su[i * 2 + 1] = .011; } g.setAttribute('iSu', new THREE.InstancedBufferAttribute(su, 2)); const im = new THREE.InstancedMesh(g, C15.mal[mt], kap); im.instanceMatrix.setUsage(THREE.DynamicDrawUsage); im.frustumCulled = false; im.matrixAutoUpdate = false; im.receiveShadow = mt === 'yakin' || mt === 'orta'; im.castShadow = golge && mt === 'yakin' && d < 2; im.renderOrder = mt === 'uzak' ? -7.6 : 0; im.count = 0; G.add(im); im.updateMatrixWorld(true); if (q) { im.instanceMatrix.array.set(q.im.instanceMatrix.array); q.im.removeFromParent(); q.im.geometry.dispose(); q.im.dispose(); q.im = im; q.kap = kap; } else P.set(k, q = { im, kap, n: 0, s: l.s, u: l.kati.index.count / 3 }); return q; };
  X.basla = () => { for (const q of P.values()) q.n = 0; };
  // d: ayrıntı düzeyi (0 en iyi), mt: yakin | orta (düz ışık) | kes (sis sınırında kesilir) | uzak
  X.koy = (ad, d, m, mt = 'yakin') => { const M = C15.kit.K[ad]; if (!M) return; if (d >= M.L.length) d = M.L.length - 1; if (!M.L[d].kati) return; const q0 = P.get(ad + '|' + d + '|' + mt), q = al(ad, d, mt, (q0?.n || 0) + 1); q.im.setMatrixAt(q.n++, _m.multiplyMatrices(m, _s.makeScale(q.s, q.s, q.s))); };
  X.bitir = () => { X.cagri = X.ucgen = 0; for (const q of P.values()) { q.im.count = q.n; q.im.visible = q.n > 0; if (q.n) { X.cagri++; X.ucgen += q.n * q.u; q.im.instanceMatrix.needsUpdate = true; } } };
  X.sil = () => { G.removeFromParent(); for (const q of P.values()) { q.im.geometry.dispose(); q.im.dispose(); } P.clear(); };
  return X; }
// uzaklığa göre katman: yakın katmanda mı, sınırda mı, yalnız uzakta mı. r: parçanın yarıçapı
export const katman = (u, r, kes) => u - r > kes ? 2 : u + r > kes ? 1 : 0;
