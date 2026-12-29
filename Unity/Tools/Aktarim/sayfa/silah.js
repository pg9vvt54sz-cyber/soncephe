// SON CEPHE – aktarım: silah, bıçak, bomba, eklenti ve dürbün modelleri. Oyunun kendi kurucularından (normalized, kavrama.js parcala, durbun.js, bicak.js, canta.js) alınır.
// Silah uzayı: metre, +Z namlu, +Y yukarı, +X karakterin solu; köken web'deki silah kökenidir (kabza noktası SILAH[].kabza). Köşeler bu uzaya işlenir, her parçanın düğümü kökendedir:
// böylece desen gölgelendiricisi nesne konumunu doğrudan desen koordinatı olarak kullanır ve şarjör/sürgü yalnız Transform ile oynatılır.
import { glb, gonder } from './dok.js';
const T = __scL.THREE;
// bir ağı M ile çevirir, yalnız kullanılan köşeleri bırakır
export function isle(o, M, ad, mal = o.material, ekOz = []) { const g = o.geometry, ix = g.index, d = g.drawRange, n0 = ix ? ix.count : g.attributes.position.count, b = d.start, son = Math.min(n0, b + d.count), harita = new Map(), I = []; const ters = M.determinant() < 0;
  for (let i = b; i < son; i++) { const v = ix ? ix.getX(i) : i; if (!harita.has(v)) harita.set(v, harita.size); I.push(harita.get(v)); } if (ters) for (let i = 0; i < I.length; i += 3) { const t = I[i + 1]; I[i + 1] = I[i + 2]; I[i + 2] = t; }
  const h = new T.BufferGeometry(), v = new T.Vector3(), nm = new T.Matrix3().getNormalMatrix(M); for (const k of ['position', 'normal', 'uv', 'uv1', 'color', ...ekOz]) { const a = g.attributes[k]; if (!a) continue; const s = a.itemSize, F = new Float32Array(harita.size * s), al = ['getX', 'getY', 'getZ', 'getW']; for (const [e, y] of harita) { for (let c = 0; c < s; c++) F[y * s + c] = a[al[c]](e); if (k === 'position') v.fromArray(F, y * s).applyMatrix4(M).toArray(F, y * s); if (k === 'normal') v.fromArray(F, y * s).applyMatrix3(nm).normalize().toArray(F, y * s); } h.setAttribute(k, new T.BufferAttribute(F, s)); }
  h.setIndex(I); if (!h.attributes.normal) h.computeVertexNormals(); const m = new T.Mesh(h, mal); m.name = ad; m.castShadow = o.castShadow; return m; }
// kök altındaki bütün ağları kökün uzayına işler. adla(o, sıra) → düğüm adı ya da null (atla)
export function duzle(kok, adla, { gizliler = true, ekOz = [] } = {}) { kok.updateMatrixWorld(true); const ters = kok.matrixWorld.clone().invert(), G = new T.Group(), L = []; let i = 0; kok.traverse(o => { if (o.isMesh && (gizliler || o.visible)) L.push(o); }); for (const o of L) { const ad = adla ? adla(o, i++) : o.name || 'parca' + i++; if (!ad) continue; G.add(isle(o, ters.clone().multiply(o.matrixWorld), ad, o.material, ekOz)); } return G; }
const kutu = k => { const b = new T.Box3().setFromObject(k); return [b.min.toArray(), b.max.toArray()].map(v => v.map(x => +x.toFixed(4))); };
const yolla = async (yol, G, D, S = {}) => { const u = await glb(G, D, { gizliler: 1, ...S, sc: { kutu: kutu(G), ...S.sc } }); await gonder(yol + '.glb', u); let n = 0; G.traverse(o => { if (o.isMesh) n += o.geometry.index ? o.geometry.index.count / 3 : o.geometry.attributes.position.count / 3; }); return `${yol} ${n | 0} üçgen ${u.length >> 10}K`; };
export { yolla, kutu };

export async function silah(ad, D) { const KV = await import('/kavrama.js'), DR = await import('/durbun.js'), w = __scL.normalized(ad); KV.parcala(w, ad); const R = DR.RAY[ad], U = w.userData, S = KV.SILAH[ad], fis = U.fisek; if (fis) w.remove(fis);
  let g = 0; const G = duzle(w, o => /_Sarjor|Pistol_Magazine/.test(o.name) ? 'Sarjor' : /_Pompa/.test(o.name) ? 'Pompa' : o.name === 'Pistol_Slide' ? 'Surgu' : o.name === 'Pistol_Slide4' ? 'Surgu_2' : /^Drb_/.test(o.name) ? o.name : 'Govde' + (g++ || ''));
  for (const o of G.children) o.castShadow = /^Govde/.test(o.name);
  if (fis) { fis.visible = true; fis.matrixAutoUpdate = true; const F = duzle(fis, (o, i) => 'Fisek_' + i); F.name = 'Fisek'; F.position.set(...S.kovan); G.add(F); } // üstten doldurulan fişek: yükleme ağzında durur
  if (R && !R.sabit) { const r = isle(DR.rayAgi(ad), new T.Matrix4(), 'Drb_RayTak'); G.add(r); } if (R?.yanR) G.add(isle(DR.rayAgi(ad, true), new T.Matrix4(), 'Drb_RayYan')); // yalnız dürbün takılınca görünür
  G.name = ad; return yolla('Silah/' + ad, G, D, { ad }); }

export async function durbun(t, D) { const DR = await import('/durbun.js'), m = DR.model(t); const L = m.children[0], G = new T.Group(); G.name = 'Durbun_' + t; L.levels.forEach((v, i) => { const o = v.object; if (!o.isMesh) return; const c = o.children.slice(); c.forEach(x => o.remove(x)); G.add(isle(o, new T.Matrix4(), i ? 'Uzak' : 'Yakin')); c.forEach((x, j) => { x.updateMatrix(); G.add(isle(x, x.matrix, 'Cam' + j)); }); }); return yolla('Silah/Durbun_' + t, G, D, { ad: t, sc: { uzaklik: L.levels.map(v => v.distance) } }); }

export async function bicak(tur, D) { const { bicakModel } = await import('/bicak.js'), w = bicakModel(tur, __scL.normalized); w.updateMatrixWorld(true); const kol = w.userData.kol || [], ters = w.matrixWorld.clone().invert(), G = new T.Group(), KG = new Map(); G.name = 'Bicak_' + tur; let i = 0;
  // kelebek bıçağın iki kolu menteşeden döner: düğümün konumu menteşedir, köşeler ona göre yazılır
  w.traverse(o => { if (!o.isMesh) return; const k = kol.find(q => { let x = o; while (x) { if (x === q) return true; x = x.parent; } return false; }); const M = ters.clone().multiply(o.matrixWorld), ad = o.name || 'Metal' + (i++ || ''); if (!k) { G.add(isle(o, M, ad)); return; } let H = KG.get(k); if (!H) { H = new T.Group(); H.name = k.name; H.position.setFromMatrixPosition(ters.clone().multiply(k.matrixWorld)); KG.set(k, H); G.add(H); } H.add(isle(o, new T.Matrix4().makeTranslation(...H.position.clone().negate()).multiply(M), k.name + '_' + ad)); });
  return yolla('Silah/Bicak_' + tur, G, D, { ad: 'Bicak_' + tur }); }

export async function esya(ad, kok, D, sc) { let i = 0; const G = duzle(kok, o => (o.name && !/^(Mesh|)$/.test(o.name) ? o.name : 'Parca') + (i++ || '')); G.name = ad; return yolla(ad, G, D, { ad: ad.split('/').pop(), sc }); }

// göz merceği katmanları: optik.js ve keskin81.js çizimleri, 1080 satırlık ekran için
export async function optik() { const O = await import('/optik.js'), K = await import('/keskin81.js'), H = 1080, S = []; const tv = (w, f) => { const c = document.createElement('canvas'); c.width = c.height = w; f(c, c.getContext('2d')); return c; };
  const yaz = async (ad, c) => { const x = c.getContext('2d'), d = x.getImageData(0, 0, c.width, c.height); let s = ''; const u = d.data; for (let i = 0; i < u.length; i += 32768) s += String.fromCharCode.apply(null, u.subarray(i, i + 32768)); await scPng('Silah/Optik/' + ad + '.png', c.width, c.height, btoa(s)); S.push(ad + ' ' + c.width); };
  for (const k of ['kirmizi', 'yan']) await yaz('nisan_' + k, tv(Math.round(H * .22 / 2) * 2, (c, g) => { g.translate(c.width / 2, c.width / 2); O.CIZGI[k](g, H, c.width / 2); }));
  const D = Math.round(K.R81 * 2 * H); await yaz('keskin_govde', tv(8, c => K.govde81(c, H, 1))); await yaz('keskin_cam', tv(8, c => K.cam81(c, D))); await yaz('keskin_catlak', tv(8, c => K.catlak81(c, D)));
  await yaz('keskin_cizgi', tv(D, (c, g) => { g.beginPath(); g.arc(D / 2, D / 2, D / 2 * .97, 0, 7); g.clip(); g.translate(D / 2, D / 2); K.lazer81(g, D / 2); K.cizgi81(g, D / 2); }));
  return { S, veri: { ekranSatiri: H, R: K.R81, EN: K.EN81, boyut: { x3: .80, x4: .86, x6: 1, x8: 1 }, degisken: O.DEGISKEN } }; }
