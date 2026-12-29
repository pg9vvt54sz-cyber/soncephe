// SON CEPHE – karakter ayrıntı düzeyi (LOD) ve uzak animasyon hızı. Ölçüt uzaklık değil, karakterin EKRANDAKİ PİKSEL BOYU:
// dürbünle bakınca boy büyür, tam ayrıntılı model ve akıcı animasyon kendiliğinden gelir. Düzeyler aynı köşeleri ve dokuları kullanır; yalnız üçgen dizini (lod.bin) değişir.
import * as THREE from './lib/three.module.js';
import { iskeletSar } from './golge.js';
const ESIK = [200, 84, 27], PAY = 1.14; // piksel: 0 tam · 1 ~6.500 üçgen · 2 ~2.200 · 3 ~700. PAY: sınırda gidip gelme (titreme) olmaz
const HAR = new Map(), TUREV = new WeakMap(); let hazir = false, sayac = 0;
export async function lodYukle(url = 'lod.bin') { try { const r = await fetch(url); if (!r.ok) return false; const b = await r.arrayBuffer(), n = new DataView(b).getUint32(0, true), L = JSON.parse(new TextDecoder().decode(new Uint8Array(b, 4, n))), bas = 4 + n;
    for (const q of L) { const T = q.k < 65536 ? Uint16Array : Uint32Array; HAR.set(q.k + ':' + q.u, q.L.map(([u, o]) => new THREE.BufferAttribute(new T(b, bas + o, u), 1))); } hazir = true; return true; } catch { return false; } }
// aynı köşe tamponlarını paylaşan, dizini farklı geometri: ekran kartında köşe ve doku kopyası oluşmaz
// kask ve üstündeki gece görüş gözlüğü tek modelden ayrılır (gece.js): düzeylerin üçgenleri de aynı kuralla ikiye bölünür
function bolunmus(g) { const b = g.userData?.lodBol, L = b && HAR.get(b.ad); if (!L) return null; const S = L.map(ix => { const o = []; for (let i = 0; i < ix.count; i += 3) if (b.al(ix, i)) o.push(ix.getX(i), ix.getX(i + 1), ix.getX(i + 2)); return new THREE.BufferAttribute(new Uint16Array(o), 1); }); return S.every(q => q.count >= 30) ? S : null; }
export const turevVar = g => (TUREV.get(g) || (turev(g, 0), TUREV.get(g))).length > 1, YEDEK = { f: null }, ASIL = new WeakMap(); // YEDEK (hafif50.js): hazır düzeyi olmayan parçanın hafif geometrisi
export function turev(g, s) { let t = TUREV.get(g); if (!t) { const D = HAR.get((g.attributes.position?.count || 0) + ':' + (g.index?.count || 0)) || bolunmus(g); TUREV.set(g, t = D ? [g, ...D.map(ix => { const y = new THREE.BufferGeometry(); y.setIndex(ix); y.userData = g.userData; return y; })] : [g]); if (D) g.addEventListener('dispose', () => { const q = TUREV.get(g); TUREV.delete(g); q?.slice(1).forEach(y => y.dispose()); }); }
  if (t.length === 1) return g; const y = t[s]; if (s) { if (!ASIL.has(y)) ASIL.set(y, g); for (const k in g.attributes) if (y.attributes[k] !== g.attributes[k]) y.attributes[k] = g.attributes[k]; if (!y.boundingSphere) { if (!g.boundingSphere) g.computeBoundingSphere(); y.boundingSphere = g.boundingSphere; } y.boundingBox ||= g.boundingBox; } return y; }
// sonradan takılan ağın (kostum50.js) düzeyleri: L = aynı köşeleri kullanan 3 üçgen dizini
export function lodVer(g, L) { const t = [g, ...L.map(ix => { const y = new THREE.BufferGeometry(); y.setIndex(ix); y.userData = g.userData; return y; })]; TUREV.set(g, t); g.addEventListener('dispose', () => { TUREV.delete(g); t.slice(1).forEach(y => y.dispose()); }); }
// (121) harita keskinleştirmesi kişilerin yüzüne ve kıyafetine uygulanmaz (gece.js). (151) ön hazırlık da aynı ayarla derler: sonradan konulunca bütün kişi malzemeleri maçın ortasında yeniden derleniyordu
export const kisiMalz = o => { for (const m of [].concat(o.material)) if (m && m.defines?.AZ_AYRINTI === undefined) { m.defines = { ...m.defines, AZ_AYRINTI: '' }; m.needsUpdate = true; } };
export const KISI = { mac: false }; // maçtayken kurulan gövde ve giydirilen kıyafet ayarını doğarken alır
export const kisiHazirla = kok => kok.traverse(o => { if (o.isSkinnedMesh) kisiMalz(o); });
function topla(rig) { const L = []; rig.root.traverse(o => { if (!o.isMesh || !o.geometry?.attributes?.position) return; const g = o.userData.lg0 && o.userData.lg1 === o.geometry ? o.userData.lg0 : o.geometry; o.userData.lg0 = g; if (!o.isSkinnedMesh && o.userData.lgR === undefined) { if (!g.boundingSphere) g.computeBoundingSphere(); o.userData.lgR = g.boundingSphere.radius * o.matrixWorld.getMaxScaleOnAxis(); o.userData.lgK = o.layers.mask; } L.push(o);
    if (o.isSkinnedMesh) kisiMalz(o);
    if (o.isSkinnedMesh && !o.frustumCulled) { if (!g.boundingSphere) g.computeBoundingSphere(); const s = g.boundingSphere; o.boundingSphere = new THREE.Sphere(s.center.clone(), s.radius * 1.9); o.frustumCulled = true; } }); return L; } // ekran dışındaki kişi çizilmez (küre bütün duruşları içine alacak kadar geniş)
// (115) uzakta 3-5 piksele inen küçük parça (ilk yardım çantası, nişangâh, şarjör) çizilmez. visible başka yerlerde de kullanıldığı için çizim katmanı kapatılır
const KUCUK = [0, 0, .055, .14];
const uygula = (rig, s) => { let bek = 0; for (const o of rig.lodL) { const kr = o.userData.lgR; if (kr !== undefined) { const m = kr < KUCUK[s] ? 0 : o.userData.lgK; if (o.layers.mask !== m) o.layers.mask = m; } if (o.userData.dsEk) o.visible = s < 2; /* silahın 3B desen parçası uzakta çizilmez */ const g0 = o.userData.lg0, k = /^Kask/.test(o.name) ? Math.min(3, s + 1) : s /* kask 30 cm'lik parça için 17.500 üçgen: bir düzey hafifi yeter */, g = (k && YEDEK.f && !turevVar(g0) ? YEDEK.f(g0, k, o) : turev(g0, k)) || (bek = 1, g0); o.userData.lg1 = g; if (o.geometry !== g) o.geometry = g; } rig.lodS = s; if (bek) rig.lodT = 0; /* hafif eşi henüz hesaplanmadı: sonraki karede yine denenir */ };
// boy: ekrandaki piksel boyu
export function lodSec(rig, boy, simdi) { elUzak(rig, boy < (rig.elK?.uzak ? 70 : 60)); if (!hazir) return; let s = rig.lodS || 0; while (s < 3 && boy < ESIK[s]) s++; while (s > 0 && boy > ESIK[s - 1] * PAY) s--; 
  if (!rig.lodL || rig.lodI !== rig.curSil || rig.lodI2 !== rig.weaponModel || rig.lodI3 !== rig.helmetMesh || simdi > rig.lodT) { rig.lodT = simdi + 2500 + (sayac++ % 40) * 40; rig.lodI = rig.curSil; rig.lodI2 = rig.weaponModel; rig.lodI3 = rig.helmetMesh; rig.lodL = topla(rig); uygula(rig, s); } else if (s !== rig.lodS) uygula(rig, s); }
// kemik yükü: parmak ve bacak kemiklerinde çizilecek parça yoktur, çizim listesi taramasında atlanır (iskelet yine tam hesaplanır).
// Karakter ekranda 60 pikselden küçükken parmaklar (30 kemik) ayrıca hesaplanmaz, avuçla birlikte taşınır: bağlama duruşunda parmağın matrisi avucunkiyle aynıdır.
const PARMAK = /Thumb|Index|Middle|Ring|Pinky/, BACAK = /UpperLeg|LowerLeg|Foot|Toes/, _sm = new THREE.Matrix4();
export function kemikKur(rig) { const el = []; let n = 0; for (const b of Object.values(rig.bones)) { if (PARMAK.test(b.name) && b.children.every(c => c.isBone)) { b.visible = false; n++; if (/_Hand$/.test(b.parent?.name || '')) { let q = el.find(e => e.el === b.parent); if (!q) el.push(q = { el: b.parent, p: [] }); q.p.push(b); } } else if (BACAK.test(b.name)) { let dolu = false; b.traverse(c => { if (!c.isBone) dolu = true; }); if (!dolu) b.visible = false; } }
  if (!n || !el.length) return; const S = []; rig.root.traverse(o => { if (o.isSkinnedMesh && !S.includes(o.skeleton)) S.push(o.skeleton); }); rig.elK = { el, S, uzak: false }; }
function uzakGuncelle() { const B = this.bones, I = this.boneInverses, M = this.boneMatrices, U = this.uzakE; for (let i = 0; i < B.length; i++) if (U[i] < 0) _sm.multiplyMatrices(B[i].matrixWorld, I[i]).toArray(M, i * 16); for (let i = 0; i < B.length; i++) if (U[i] >= 0) M.copyWithin(i * 16, U[i] * 16, U[i] * 16 + 16); if (this.boneTexture !== null) this.boneTexture.needsUpdate = true; }
const uzakSar = iskeletSar(uzakGuncelle);
const bosver = () => {};
export function elUzak(rig, uzak) { const K = rig.elK; if (!K || K.uzak === uzak) return; K.uzak = uzak; for (const { p } of K.el) for (const b of p) if (uzak) b.updateMatrixWorld = bosver; else { delete b.updateMatrixWorld; b.updateMatrixWorld(true); }
  for (const s of K.S) { if (!uzak) { delete s.update; continue; } if (!s.uzakE) s.uzakE = Int16Array.from(s.bones, b => { if (!PARMAK.test(b.name)) return -1; let e = b; while (e && !/_Hand$/.test(e.name)) e = e.parent; return e ? s.bones.indexOf(e) : -1; }); s.update = uzakSar; } }
// yarı saydam/ölü/lobi gibi özel durumlar için tam ayrıntıya dönüş
export function lodTam(rig) { elUzak(rig, false); if (rig.lodL && rig.lodS) uygula(rig, 0); }
const FR = new THREE.Frustum(), PM = new THREE.Matrix4(), KU = new THREE.Sphere(new THREE.Vector3(), 1.7); let P = 1, C = new THREE.Vector3();
// dürbünle bakarken: RIMZ kişinin aydınlığını görünen yakınlığa göre ayarlar (uzak parlaması yüzü silmez), DK ayrıntıyı yükseltir (görüşe giren kişi azdır)
export const RIMZ = { value: 1 }; let DK = 1;
export function durbunNet(buyut) { RIMZ.value = buyut > 1.6 ? Math.pow(buyut / 1.6, -1.45) : 1; DK = Math.min(3, Math.max(1, buyut * .75)); }
export function kareBasi(camera, yukseklik) { camera.updateMatrixWorld(); PM.multiplyMatrices(camera.projectionMatrix, camera.matrixWorldInverse); FR.setFromProjectionMatrix(PM); P = yukseklik / (2 * Math.tan(camera.fov * Math.PI / 360)) * DK; C.copy(camera.position); }
export const boyMesafe = (d, boy = 1.8) => boy * P / Math.max(.5, d);
export const pikselBoy = (pos, boy = 1.8) => boyMesafe(C.distanceTo(pos), boy);
// Dürbündeki veya yakındaki büyük hedefler tam ayrıntıda kalır.
export const lodBoy = (boy, yuk) => boy >= 120 || !yuk ? boy : boy * (yuk === 1 ? .88 : .74);
export function ekranda(pos) { KU.center.set(pos.x, pos.y + 1, pos.z); return FR.intersectsSphere(KU); }
// Ekran dışındaki ayakta duran kişi, çizim listesi hazırlanırken bütünüyle atlanır (60 parça ve kemik tek tek yoklanmaz). Gölge geçişinden hemen önce geri açılır (golge.js): arkandaki kişinin öne düşen gölgesi aynen çizilir.
const GZ = [], GK = new THREE.Sphere(new THREE.Vector3(), 2.6);
export function gorunmezAl(kisiler, camera, ben) { camera.updateMatrixWorld(); PM.multiplyMatrices(camera.projectionMatrix, camera.matrixWorldInverse); FR.setFromProjectionMatrix(PM); for (const u of kisiler) { const k = u.rig.root; if (u === ben || !k.visible || !u.alive || u.vehicle || u.chute || u.rig.ceset || u.rig.hv) continue; const p = k.position; GK.center.set(p.x, p.y + 1, p.z); if (!FR.intersectsSphere(GK)) { k.visible = false; GZ.push(k); } } }
export function gorunmezVer() { for (let i = 0; i < GZ.length; i++) GZ[i].visible = true; GZ.length = 0; }
// animasyonun yenilenme aralığı (sn): 45 pikselden büyük görünen herkes her karede
export function animAra(boy, gorunur, d, yuk = 0) {
  if (!gorunur) return d < 12 ? 1 / 20 : d < 60 ? (1 + yuk) / 20 : .3 + yuk * .1;
  if (boy > 45) return 0;
  const ara = boy > 24 ? 1 / 32 : boy > 12 ? 1 / 22 : boy > 6 ? 1 / 14 : 1 / 9;
  return d < 20 ? ara : ara * (1 + yuk * .2);
}
export const lodDurum = () => ({ hazir, tur: HAR.size });
