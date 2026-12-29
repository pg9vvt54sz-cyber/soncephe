// SON CEPHE – silaha takılan dürbünler: ortak model paketi (mj/Durbunler), ray parçası, takma/çıkarma, nişan hattı. Çizgi ve optik görüntü optik.js'te.
import * as THREE from './lib/three.module.js';
import { RAY, DURBUN } from './durbunray.js';
export { RAY, DURBUN };
// ağdaki sıra numarası bozulmasın diye kalkan holo ve x2'nin yeri durur
export const ANA = ['kirmizi', 'holo', 'x2', 'x3', 'x4', 'x6', 'x8'], TUR = [...ANA, 'yan'], durbunMu = k => k in DURBUN;
const V3 = THREE.Vector3, _v = new V3(), GOM = .0003; // dürbün raya 0,3 mm gömülür (yüzeyler birbirine karışıp titremesin)
let PK = null, RM = null; const RG = {}, CG = {}; // paket: { tür: [yakın, uzak] geometri }, ray ve cam geometrileri
const camM = () => CG.m ||= new THREE.MeshStandardMaterial({ color: 0x9fc6e8, metalness: 0, roughness: .06, transparent: true, opacity: .13, depthWrite: false, side: THREE.DoubleSide, forceSinglePass: true /* iki geçiş her karede gölgelendiriciyi yeniden seçtiriyordu */, envMapIntensity: 1.6 });
const camK = () => CG.k ||= new THREE.MeshStandardMaterial({ color: 0xe08a70, metalness: .2, roughness: .05, transparent: true, opacity: .16, depthWrite: false, side: THREE.DoubleSide, forceSinglePass: true, envMapIntensity: 1.8 });

const camO = () => CG.o ||= new THREE.MeshStandardMaterial({ color: 0xe8642a, metalness: .35, roughness: .08, transparent: true, opacity: .62, depthWrite: false, side: THREE.FrontSide, envMapIntensity: 1.8, emissive: 0x5a1c04, emissiveIntensity: .5 });

// ---- paket: yalnız dürbün gerekince yüklenir; geometri ve malzeme bütün silahlarda ortaktır
export function paketKur(g) { if (PK || !g?.scene) return; const P = {}; let mat = null; g.scene.updateMatrixWorld(true); g.scene.traverse(o => { if (!o.isMesh) return; const m = /^d_(\w+?)(_u)?$/.exec(o.name); if (!m || !DURBUN[m[1]]) return; mat = o.material; for (const k of ['position', 'normal']) { const a = o.geometry.attributes[k]; if (a && !(a.array instanceof Float32Array)) { const f = new Float32Array(a.count * 3); for (let i = 0; i < a.count; i++) { f[i * 3] = a.getX(i); f[i * 3 + 1] = a.getY(i); f[i * 3 + 2] = a.getZ(i); } o.geometry.setAttribute(k, new THREE.BufferAttribute(f, 3)); } } /* sıkıştırılmış pakette köşeler tam sayıdır */ if (!o.matrixWorld.equals(_bir)) o.geometry.applyMatrix4(o.matrixWorld); o.geometry.computeBoundingSphere(); (P[m[1]] ||= [])[m[2] ? 1 : 0] = o.geometry; }); if (!mat) return; mat.envMapIntensity = 1; mat.color.setScalar(.5); /* koyu eloksal */ PK = { P, mat }; surum++; }
const _bir = new THREE.Matrix4(); let surum = 0;
export const hazir = () => !!PK, surumNo = () => PK ? surum : 0;
// ilk nişanda takılma olmasın: maç açılırken bir kez derlenir
export function isinma() { const g = new THREE.Group(); if (PK) for (const m of [PK.mat, rayM(), camM(), camK(), camO()]) g.add(new THREE.Mesh(PK.P.kirmizi[1], m)); return g; }
export function birak() { if (!PK) return; const M = PK.mat; for (const L of Object.values(PK.P)) for (const g of L) g.dispose(); for (const k of ['map', 'normalMap', 'roughnessMap', 'metalnessMap', 'aoMap']) M[k]?.dispose(); M.dispose(); PK = null; surum++; }

// ---- ray parçası (Picatinny): dişli, silah yüzeyine gömülür
function rayGeo(ad, yan) { const k = ad + (yan ? '+' : ''); if (RG[k]) return RG[k]; const R = yan ? RAY[ad].yanR : RAY[ad], gb = R.gb || .0078, L = [], N = []; const yuz = (...p) => { const a = new V3(...p[0]), n = new V3(...p[1]).sub(a).cross(_v.set(...p[2]).sub(a)).normalize(); for (let i = 1; i < p.length - 1; i++) for (const q of [p[0], p[i], p[i + 1]]) { L.push(...q); N.push(n.x, n.y, n.z); } };
  const cek = (P, a, b) => { const n = P.length; for (let i = 0; i < n; i++) { const [x, y] = P[i], [u, v] = P[(i + 1) % n]; yuz([x, y, a], [u, v, a], [u, v, b], [x, y, b]); } yuz(...P.map(([x, y]) => [x, y, b])); yuz(...P.map(([x, y]) => [x, y, a]).reverse()); }; // P saat yönünün tersine
  const y = R.y, en = .0106, t = y - .0030, al = y - .0062; cek([[-gb, R.yb], [gb, R.yb], [gb, al], [.0078, al + .0002], [en, t - .0004], [en, t], [-en, t], [-en, t - .0004], [-.0078, al + .0002], [-gb, al]], R.z0, R.z1);
  const n = Math.round((R.z1 - R.z0 + .0047) / .01), ad0 = (R.z1 - R.z0 + .0047) / n; for (let i = 0; i < n; i++) { const a = R.z0 + i * ad0, b = a + ad0 - .0047; cek([[-en, t - .0002], [en, t - .0002], [en, y - .0012], [en - .0014, y], [-en + .0014, y], [-en, y - .0012]], a, b); }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(L, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(N, 3)); g.computeBoundingSphere(); return RG[k] = g; }
const rayM = () => RM ||= new THREE.MeshStandardMaterial({ color: 0x232427, metalness: .7, roughness: .5 });
const kapakGeo = ad => RG['k' + ad] ||= (() => { const L = [], N = []; for (const [z0, z1, y0, y1, e] of RAY[ad].kapak) { const g = new THREE.BoxGeometry(e * 2, y1 - y0, z1 - z0).toNonIndexed(); g.translate(0, (y0 + y1) / 2, (z0 + z1) / 2); const h = new THREE.BoxGeometry(e * 1.1, .0022, (z1 - z0) * .62).toNonIndexed(); h.translate(0, y1 + .001, (z0 + z1) / 2 + (z1 - z0) * .1); for (const q of [g, h]) { L.push(...q.attributes.position.array); N.push(...q.attributes.normal.array); } } const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(L, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(N, 3)); return g; })();
export const rayAgi = (ad, yan) => new THREE.Mesh(rayGeo(ad, yan), rayM());

// ---- silah modeli yüklenince bir kez: gömülü dürbünün üçgenleri çıkar, yerine ray gelir; katlanan nişangâh ayrı parça olur. Dosya ve köşeler değişmez, yalnız üçgen sırası bölünür.
const icinde = (pg, x, y) => { let r = false; for (let i = 0, j = pg.length - 1; i < pg.length; j = i++) { const [a, b] = pg[i], [c, d] = pg[j]; if ((b > y) !== (d > y) && x < (c - a) * (y - b) / (d - b) + a) r = !r; } return r; };
export function modelKur(ad, sahne, normalized) { const R = RAY[ad]; if (!R || sahne.userData.drb) return; sahne.userData.drb = 1; if (!R.sil && !R.kat) return; const H = normalized(ad), kok = H.children[0]; H.updateMatrixWorld(true); const as = [], kl = []; sahne.traverse(o => { if (o.isMesh) as.push(o); }); kok.traverse(o => { if (o.isMesh) kl.push(o); });
  as.forEach((o, i) => { const g = o.geometry, p = g.attributes.position, ix = g.index, n = ix ? ix.count : p.count, M = kl[i].matrixWorld, A = [], K = []; let bol = 0;
    for (let t = 0; t < n; t += 3) { let y = 0, z = 0, uy = -9; const T = [0, 1, 2].map(k => ix ? ix.getX(t + k) : t + k); for (const v of T) { _v.fromBufferAttribute(p, v).applyMatrix4(M); y += _v.y / 3; z += _v.z / 3; uy = Math.max(uy, _v.y); } if (R.sil && (icinde(R.sil, z, y) || (uy > R.sil[0][1] + .0016 && icinde(R.sil, z, uy)))) { bol = 1; continue; } if (R.kat?.some(q => icinde(q, z, y))) { bol = 1; K.push(...T); } else A.push(...T); }
    if (!bol) return; const mk = L => { const h = new THREE.BufferGeometry(); for (const k in g.attributes) h.setAttribute(k, g.attributes[k]); h.setIndex(L); h.boundingBox = g.boundingBox?.clone() || null; h.boundingSphere = g.boundingSphere?.clone() || null; return h; };
    o.geometry = mk(A); if (K.length) { const m = new THREE.Mesh(mk(K), o.material); m.name = 'Drb_Kat'; m.position.copy(o.position); m.quaternion.copy(o.quaternion); m.scale.copy(o.scale); o.parent.add(m); } });
  const T = new THREE.Matrix4().copy(kok.matrixWorld).invert(), koy = (m, ad2, v) => { m.name = ad2; m.visible = v; m.applyMatrix4(T); (sahne).add(m); }; // silah uzayındaki parçayı model köküne çevir
  if (R.sabit && !R.mray) koy(rayAgi(ad), 'Drb_Ray', true); if (R.kapak) koy(new THREE.Mesh(kapakGeo(ad), rayM()), 'Drb_Kapak', false); }

// ---- takma. w: silah tutucusu (silah uzayı). ana: dürbün türü ya da null, yan: yan nişangâh var mı
function durbunAgi(t, golge) { const L = new THREE.LOD(), P = PK.P[t]; L.name = 'drb_' + t; const y = new THREE.Mesh(P[0], PK.mat); /* gölge düşürmez: silahın kendi gölgesi yeter, her kişide bir çizim çağrısı az */ L.addLevel(y, 0); if (P[1]) L.addLevel(new THREE.Mesh(P[1], PK.mat), 7); L.addLevel(new THREE.Object3D(), 160); const c = camAgi(t); if (c) y.add(...c); return L; }
function camAgi(t) { const D = DURBUN[t];
  if (t === 'kirmizi') { const g = CG.kir ||= (() => { const P = [[.12, .35], [.165, .40], [.195, .46], [.200, .50], [.195, .56], [.172, .62], [.155, .65]], L = [...P, ...P.map(([x, y]) => [-x, y]).reverse()], s = new THREE.Shape(); L.forEach(([x, y], i) => s[i ? 'lineTo' : 'moveTo'](x * .086, (y - .502) * .086)); return new THREE.ShapeGeometry(s); })(), a = new THREE.Mesh(g, camO()), b = new THREE.Mesh(g, camM()); a.position.set(0, D.h, .0331); b.position.set(0, D.h, .0328); return [a, b]; } // önden turuncu kaplama, nişancıya açık cam
  if (t === 'yan') { const g = CG.yan ||= new THREE.CircleGeometry(.0118, 24), a = new THREE.Mesh(g, camK()), k = Math.SQRT1_2 * D.h; a.position.set(-k, k, .018); return [a]; } return null; }
const kisa = (ad, ana) => !ana && RAY[ad].yanR; // silahın kendi dürbünü dururken yan nişangâh önündeki kısa raya oturur
export const yanYer = (ad, ana) => { const R = kisa(ad, ana) || RAY[ad]; return [R.y - GOM, ana ? R.zc + DURBUN[ana].yz : R.zc]; };
// birinci şahıs silahı ayrı sahnede, ayrı ışıkla çizilir: malzeme ortak kalırsa üç.js her karede iki kez yeniden seçer (sahne değiştikçe). Bu silahın dürbün parçaları kendi kopyasını kullanır.
const BSM = new WeakMap(), bsMalz = m => { let k = BSM.get(m); if (!k) { k = m.clone(); k.onBeforeCompile = m.onBeforeCompile; k.customProgramCacheKey = m.customProgramCacheKey; BSM.set(m, k); m.addEventListener('dispose', () => { BSM.delete(m); k.dispose(); }); } return k; };
export function bsAyir(w) { const U = w.userData; if (U.bsK === U.drbK) return; U.bsK = U.drbK; const O = [PK?.mat, RM, CG.m, CG.k, CG.o].filter(Boolean); w.traverse(o => { if (o.isMesh && O.includes(o.material)) o.material = bsMalz(o.material); }); }
export function tak(w, ad, ana, yan, golge, yer) { const R = RAY[ad]; if (!R || !w) return; const U = w.userData, k = (ana || '') + (yan ? '+y' : '') + '|' + (PK ? surum : 0); if (U.drbK === k) return; U.drbK = k; if (U.drb) { w.remove(U.drb); U.drb = null; } const var_ = !!PK && !!(ana || yan);
  w.traverse(o => { if (o.name === 'Drb_Kat') o.visible = !var_ && !U.rpNis; else if (o.name === 'Drb_Kapak') o.visible = var_; else if (R.oz && o.isMesh && R.oz.test(o.name)) o.visible = !(var_ && ana); });
  if (!var_) return; const G = U.drb = new THREE.Group(); G.name = 'Drb'; if (yer) { const L = new THREE.LOD(), q = new THREE.Group(); if (!R.sabit) q.add(rayAgi(ad)); const d = new THREE.Mesh(PK.P[ana][1] || PK.P[ana][0], PK.mat); d.position.set(0, R.y - GOM, R.zc); q.add(d); L.addLevel(q, 0); L.addLevel(new THREE.Object3D(), 14); G.add(L); w.add(G); G.updateMatrixWorld(true); return; } // yerdeki silah: tek parça, uzaktan çizilmez
  if (!R.sabit) { const L = new THREE.LOD(); L.addLevel(rayAgi(ad, !!kisa(ad, ana)), 0); L.addLevel(new THREE.Object3D(), 40); G.add(L); }
  if (ana) { const d = durbunAgi(ana, golge); d.position.set(0, R.y - GOM, R.zc); G.add(d); } if (yan) { const d = durbunAgi('yan', golge); d.position.set(0, ...yanYer(ad, ana)); G.add(d); } w.add(G); G.updateMatrixWorld(true); }
// yerdeki eşya ve simgeler için tek başına dürbün
export function model(t, uzak) { const g = new THREE.Group(); if (PK) g.add(uzak ? new THREE.Mesh(PK.P[t][1] || PK.P[t][0], PK.mat) : durbunAgi(t)); return g; }

// ---- nişan hattı: { p: gözün baktığı arka nokta (silah uzayı), rx: hat eğimi, rz: silahın yatışı, d: gözden uzaklık }
export function hat(ad, ana, yan) { const R = RAY[ad]; if (!R) return null; if (PK && yan) { const D = DURBUN.yan, k = Math.SQRT1_2 * D.h, [y, z] = yanYer(ad, ana); return { p: [-k, y + k, z + D.a], rx: 0, rz: D.egik, d: D.d }; } if (PK && ana) { const D = DURBUN[ana]; return { p: [0, R.y - GOM + D.h, R.zc + D.a], rx: 0, rz: 0, d: D.d }; } const [y, z, y2, z2, d] = R.goz; return { p: [0, y, z], rx: Math.atan2(y2 - y, z2 - z), rz: 0, d }; }
