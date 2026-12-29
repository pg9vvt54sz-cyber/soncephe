// SON CEPHE – aktarım: yerdeki eşyalar (game.js lootModel), sırt çantaları, boş kovanlar, kutular, yardım sandığı, uçan füze, el dürbünü. Hepsi metre; köken eşyanın tabanı, +Y yukarı.
import { duzle, isle, yolla } from './silah.js';
const T = __scL.THREE;
let sy = 0; const adla = o => (/^[A-Za-z][A-Za-z0-9_]*$/.test(o.name || '') ? o.name + '_' : 'Parca') + sy++;
const koy = async (yol, kok, D, sc) => { sy = 0; const G = duzle(kok, adla); G.name = yol.split('/').pop(); for (const o of G.children) o.castShadow = !o.material.transparent; return yolla(yol, G, D, { ad: G.name, sc }); };
export const yerde = async (tur, dosya, D) => koy('Esya/' + dosya, __scL.lootModel(tur), D, { yerde: 1 });
// Silah klasöründe modeli olan eşya (dürbün, eklenti, bomba): yalnız ölçek ve kayma yazılır
export function olcek(tur) { const g = __scL.lootModel(tur).children[0], o = g.children[0], s = g.scale.x, q = v => +v.toFixed(5); return { olcek: q(s), kay: [q(o.position.x * s), q(o.position.y * s + g.position.y), q(o.position.z * s)] }; }
export async function canta(id, kar, D) { const E = await import('/esya3d.js'); return koy(`Esya/Canta_${id}_${kar}`, E.sirtCantasi(id, kar), D, { sirt: 1 }); }
export async function kovan(cap, ad, D) { const E = await import('/esya3d.js'); return koy('Esya/Kovan_' + ad, new T.Mesh(E.kovanGeo(cap), E.fisekMat()), D); }
export async function kutu(cap, ad, D) { const E = await import('/esya3d.js'); return koy('Esya/MermiKutusu_' + ad, E.mermiKutusu(cap), D); }
export async function sandik(D) { return koy('Esya/Ganimet_Sandigi', __scL.normalized('Ganimet_Sandigi'), D); }
// hava yardımı: sandık, kubbe ve ipler (drop.js); duman gölgelendiriciyle çizilir, burada yoktur
export async function yardim(D) { const { dropKur } = await import('/drop.js'), G = new T.Group(), Z = dropKur({ ASSETS: {}, bulut: () => null, scene: G }); let g = null; Z.isindir(x => { g = x; }); const L = g.children, R = new T.Group(); R.name = 'Yardim_Sandigi'; const k = isle(L[0], new T.Matrix4(), 'Sandik'); k.castShadow = true; R.add(k); const m = L[1].material.clone(); m.onBeforeCompile = T.Material.prototype.onBeforeCompile; R.add(isle(L[1], new T.Matrix4(), 'Kubbe', m));
  const P = L[2].geometry.attributes.position, V = [], c = L[2].material.color; for (let i = 0; i < P.count; i += 2) { const a = new T.Vector3().fromBufferAttribute(P, i), b = new T.Vector3().fromBufferAttribute(P, i + 1), h = new T.CylinderGeometry(.008, .008, a.distanceTo(b), 4, 1, true); h.applyQuaternion(new T.Quaternion().setFromUnitVectors(new T.Vector3(0, 1, 0), b.clone().sub(a).normalize())).translate(...a.lerp(b, .5)); V.push(h); } const { mergeGeometries } = await import('/lib/x/utils/BufferGeometryUtils.js'); const ip = new T.Mesh(mergeGeometries(V), new T.MeshStandardMaterial({ color: c, roughness: .9 })); R.add(isle(ip, new T.Matrix4(), 'Ipler')); return yolla('Esya/Yardim_Sandigi', R, D, { ad: 'Yardim_Sandigi' }); }
export async function fuze(D) { const F = __scL.FUZE; F.hazirla?.(); const m = F.fuzeM; if (!m) throw Error('füze modeli'); return koy('Silah/Fuze_Ucan', m, D); }
