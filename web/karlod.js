// SON CEPHE – karakter ayrıntı düzeyi (LOD) ve uzak animasyon hızı. Ölçüt uzaklık değil, karakterin EKRANDAKİ PİKSEL BOYU:
// dürbünle bakınca boy büyür, tam ayrıntılı model ve akıcı animasyon kendiliğinden gelir. Düzeyler aynı köşeleri ve dokuları kullanır; yalnız üçgen dizini (lod.bin) değişir.
import * as THREE from './lib/three.module.js';
const ESIK = [170, 70, 22], PAY = 1.14; // piksel: 0 tam · 1 ~6.500 üçgen · 2 ~2.200 · 3 ~700. PAY: sınırda gidip gelme (titreme) olmaz
const HAR = new Map(), TUREV = new WeakMap(); let hazir = false, sayac = 0;
export async function lodYukle(url = 'lod.bin') { try { const r = await fetch(url); if (!r.ok) return false; const b = await r.arrayBuffer(), n = new DataView(b).getUint32(0, true), L = JSON.parse(new TextDecoder().decode(new Uint8Array(b, 4, n))), bas = 4 + n;
    for (const q of L) { const T = q.k < 65536 ? Uint16Array : Uint32Array; HAR.set(q.k + ':' + q.u, q.L.map(([u, o]) => new THREE.BufferAttribute(new T(b, bas + o, u), 1))); } hazir = true; return true; } catch { return false; } }
// aynı köşe tamponlarını paylaşan, dizini farklı geometri: ekran kartında köşe ve doku kopyası oluşmaz
// kask ve üstündeki gece görüş gözlüğü tek modelden ayrılır (gece.js): düzeylerin üçgenleri de aynı kuralla ikiye bölünür
function bolunmus(g) { const b = g.userData?.lodBol, L = b && HAR.get(b.ad); if (!L) return null; const S = L.map(ix => { const o = []; for (let i = 0; i < ix.count; i += 3) if (b.al(ix, i)) o.push(ix.getX(i), ix.getX(i + 1), ix.getX(i + 2)); return new THREE.BufferAttribute(new Uint16Array(o), 1); }); return S.every(q => q.count >= 30) ? S : null; }
function turev(g, s) { let t = TUREV.get(g); if (!t) { const D = HAR.get((g.attributes.position?.count || 0) + ':' + (g.index?.count || 0)) || bolunmus(g); TUREV.set(g, t = D ? [g, ...D.map(ix => { const y = new THREE.BufferGeometry(); y.setIndex(ix); y.userData = g.userData; return y; })] : [g]); if (D) g.addEventListener('dispose', () => { const q = TUREV.get(g); TUREV.delete(g); q?.slice(1).forEach(y => y.dispose()); }); }
  if (t.length === 1) return g; const y = t[s]; if (s) { for (const k in g.attributes) if (y.attributes[k] !== g.attributes[k]) y.attributes[k] = g.attributes[k]; if (!y.boundingSphere) { if (!g.boundingSphere) g.computeBoundingSphere(); y.boundingSphere = g.boundingSphere; } y.boundingBox ||= g.boundingBox; } return y; }
function topla(rig) { const L = []; rig.root.traverse(o => { if (!o.isMesh || !o.geometry?.attributes?.position) return; const g = o.userData.lg0 && turev(o.userData.lg0, rig.lodS || 0) === o.geometry ? o.userData.lg0 : o.geometry; o.userData.lg0 = g; L.push(o);
    if (o.isSkinnedMesh && !o.frustumCulled) { if (!g.boundingSphere) g.computeBoundingSphere(); const s = g.boundingSphere; o.boundingSphere = new THREE.Sphere(s.center.clone(), s.radius * 1.9); o.frustumCulled = true; } }); return L; } // ekran dışındaki kişi çizilmez (küre bütün duruşları içine alacak kadar geniş)
const uygula = (rig, s) => { for (const o of rig.lodL) { const g = turev(o.userData.lg0, s); if (o.geometry !== g) o.geometry = g; } rig.lodS = s; };
// boy: ekrandaki piksel boyu
export function lodSec(rig, boy, simdi) { if (!hazir) return; let s = rig.lodS || 0; while (s < 3 && boy < ESIK[s]) s++; while (s > 0 && boy > ESIK[s - 1] * PAY) s--; const imza = rig.curSil + '|' + (rig.weaponModel?.uuid || '') + '|' + (rig.helmetMesh?.uuid || '');
  if (!rig.lodL || rig.lodI !== imza || simdi > rig.lodT) { rig.lodT = simdi + 2500 + (sayac++ % 40) * 40; rig.lodI = imza; rig.lodL = topla(rig); uygula(rig, s); } else if (s !== rig.lodS) uygula(rig, s); }
// yarı saydam/ölü/lobi gibi özel durumlar için tam ayrıntıya dönüş
export function lodTam(rig) { if (rig.lodL && rig.lodS) uygula(rig, 0); }
const FR = new THREE.Frustum(), PM = new THREE.Matrix4(), KU = new THREE.Sphere(new THREE.Vector3(), 1.7); let P = 1, C = new THREE.Vector3();
export function kareBasi(camera, yukseklik) { camera.updateMatrixWorld(); PM.multiplyMatrices(camera.projectionMatrix, camera.matrixWorldInverse); FR.setFromProjectionMatrix(PM); P = yukseklik / (2 * Math.tan(camera.fov * Math.PI / 360)); C.copy(camera.position); }
export const pikselBoy = (pos, boy = 1.8) => boy * P / Math.max(.5, C.distanceTo(pos));
export function ekranda(pos) { KU.center.set(pos.x, pos.y + 1, pos.z); return FR.intersectsSphere(KU); }
// animasyonun yenilenme aralığı (sn): 45 pikselden büyük görünen herkes her karede
export const animAra = (boy, gorunur, d) => gorunur ? boy > 45 ? 0 : boy > 24 ? 1 / 32 : boy > 12 ? 1 / 22 : boy > 6 ? 1 / 14 : 1 / 9 : d < 60 ? 1 / 20 : .3;
export const lodDurum = () => ({ hazir, tur: HAR.size });
