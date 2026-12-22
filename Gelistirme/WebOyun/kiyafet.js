// SON CEPHE – kıyafet ve teçhizat: katalog + karaktere giydirme.
// Orijinal karakter modelleri değişmez: renkler, kemik ağırlığından bulunan bölgelere (üst, pantolon, bot, eldiven) gölgelendiricide uygulanır.
import * as THREE from 'three';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion;
export const RENK = { std: ['Standart', null, null, 1], orman: ['Orman', 0x26331a, 0x6d7a45, 1], col: ['Çöl', 0x8c6a40, 0xdcc08c, 1], gece: ['Gece', 0x0b0c0e, 0x33363b, 2], sehir: ['Şehir', 0x33373d, 0x9aa1a8, 3], kar: ['Kar', 0x8f9aa2, 0xf4f7f9, 4], deniz: ['Lacivert', 0x0e182b, 0x425c84, 6], bordo: ['Bordo', 0x360a10, 0x8e2b35, 8] };
export const BOLGE = ['ust', 'pantolon', 'ayakkabi', 'eldiven'];
export const PRENK = { haki: ['Haki', 0x5d6740, 0x3c4429, 1], siyah: ['Siyah', 0x24272b, 0x121417, 1], kum: ['Kum', 0xc2a572, 0x8d7444, 2], lacivert: ['Lacivert', 0x2b4272, 0x17233f, 3], bayrak: ['Kırmızı beyaz', 0xc8202c, 0xe9e9ea, 5], turuncu: ['Turuncu', 0xe07a1c, 0x2c2e33, 7] };
export const KATEGORI = [ // [anahtar, ad, sekme]
  ['set', 'Kıyafet setleri', 'giysi'], ['ust', 'Üst kıyafetler', 'giysi'], ['pantolon', 'Pantolonlar', 'giysi'], ['ayakkabi', 'Ayakkabılar', 'giysi'], ['eldiven', 'Eldivenler', 'giysi'], ['kask', 'Kasklar', 'giysi'], ['maske', 'Maskeler', 'giysi'], ['gozluk', 'Gözlükler', 'giysi'], ['canta', 'Çantalar', 'giysi'], ['parasut', 'Paraşütler', 'giysi'], ['aksesuar', 'Aksesuarlar', 'giysi'],
  ['tufek', 'Tüfekler', 'muhimmat'], ['keskin', 'Keskin nişancı tüfekleri', 'muhimmat'], ['diger', 'Diğer silahlar', 'muhimmat'], ['tabanca', 'Tabancalar', 'muhimmat'], ['bicak', 'Bıçaklar', 'muhimmat'], ['bomba', 'Bombalar', 'muhimmat']];
export const KATALOG = []; const ekle = (kat, id, ad, sv = 1, o = {}) => KATALOG.push({ kat, id, ad, sv, img: `img/esya/${kat}_${id}.webp`, ...o });
for (const [k, [ad, , , sv]] of Object.entries(RENK)) { ekle('set', k, ad + ' takım', sv); ekle('ust', k, ad + ' üst', sv); ekle('pantolon', k, ad + ' pantolon', sv); ekle('ayakkabi', k, ad + ' bot', sv); ekle('eldiven', k, ad + ' eldiven', sv); }
for (const k of ['std', 'orman', 'col', 'gece', 'kar']) ekle('kask', k, k === 'std' ? 'Taktik kask' : RENK[k][0] + ' kask', RENK[k][3]);
ekle('maske', 'gaz', 'Gaz maskesi', 2); ekle('gozluk', 'siyah', 'Güneş gözlüğü', 1); ekle('gozluk', 'altin', 'Altın çerçeve gözlük', 5);
ekle('canta', 'kucuk_col', 'Taktik çanta · çöl', 1); ekle('canta', 'kucuk_siyah', 'Taktik çanta · siyah', 2); ekle('canta', 'buyuk_col', 'Büyük sırt çantası · çöl', 3); ekle('canta', 'buyuk_siyah', 'Büyük sırt çantası · siyah', 4);
for (const [k, [ad, , , sv]] of Object.entries(PRENK)) ekle('parasut', k, ad + ' paraşüt', sv);
ekle('aksesuar', 'ilkyardim', 'Kemer ilk yardım çantası', 1); ekle('aksesuar', 'mermi', 'Kemer mermi kutusu', 3); ekle('aksesuar', 'kopek', 'Savaş köpeği', 1, { ayri: 1 });
export function silahKatalogu(SILAH) { const K = { taarruz: 'tufek', keskin: 'keskin', tabanca: 'tabanca', bicak: 'bicak', bomba: 'bomba' };
  for (const [id, S] of Object.entries(SILAH)) if (!KATALOG.some(e => e.silah === id)) ekle(K[S.tur] || 'diger', id, S.ad, 1, { silah: id }); }
export const EQ0 = { ust: 'std', pantolon: 'std', ayakkabi: 'std', eldiven: 'std', kask: 'std', maske: '', gozluk: '', canta: 'kucuk_col', parasut: 'haki', aksesuar: 'ilkyardim', kopek: 1 };
export const sahipMi = (e, sv) => sv >= e.sv;
// ağ üzerinden kısa gösterim ("std,std,…") ve geri çözme (bilinmeyen değer standart sayılır)
const SIRA = ['ust', 'pantolon', 'ayakkabi', 'eldiven', 'kask', 'maske', 'gozluk', 'canta', 'parasut', 'aksesuar'];
export const kodla = eq => SIRA.map(k => eq?.[k] || '').join(',');
export function coz(s) { const p = String(s || '').split(','), o = { ...EQ0 }; SIRA.forEach((k, i) => { const v = p[i]; if (v === undefined) return; if (v === '' ? ['kask', 'maske', 'gozluk', 'canta', 'aksesuar'].includes(k) : KATALOG.some(e => e.kat === k && e.id === v)) o[k] = v; }); return o; }

// ---- bölge maskesi: köşe başına (üst, pantolon, bot, eldiven) ağırlığı
function bolgeKur(mesh) { const g = mesh.geometry; if (g.attributes.bolge) return; const si = g.attributes.skinIndex, sw = g.attributes.skinWeight, n = si.count, a = new Uint8Array(n * 4);
  const kb = mesh.skeleton.bones.map(b => /Head|Neck|Eye|neutral/.test(b.name) ? -1 : /Foot|Toes/.test(b.name) ? 2 : /UpperLeg|LowerLeg|Hips/.test(b.name) ? 1 : /Hand|Thumb|Index|Middle|Ring|Pinky/.test(b.name) ? 3 : 0);
  for (let i = 0; i < n; i++) { const w = [0, 0, 0, 0]; for (let j = 0; j < 4; j++) { const k = kb[si.getComponent(i, j)]; if (k >= 0) w[k] += sw.getComponent(i, j); } for (let j = 0; j < 4; j++) a[i * 4 + j] = Math.round(Math.min(1, w[j]) * 255); }
  // bot konçları alt bacağın en altındadır: bağlama pozunda ayak bileğinin üstündeki 16 cm bot sayılır
  const p = g.attributes.position, box = new THREE.Box3().setFromBufferAttribute(p), h = box.max.y - box.min.y; for (let i = 0; i < n; i++) if (a[i * 4 + 1] > 128) { const y = (p.getY(i) - box.min.y) / h; if (y < 0.135) { a[i * 4 + 2] = 255; a[i * 4 + 1] = 0; } }
  g.setAttribute('bolge', new THREE.BufferAttribute(a, 4, true)); }
function malzeme(rig) { if (rig.kiy) return rig.kiy; const U = { kC1: { value: BOLGE.map(() => new THREE.Color()) }, kC2: { value: BOLGE.map(() => new THREE.Color()) }, kK: { value: new THREE.Vector4() } };
  rig.model.traverse(o => { if (!o.isSkinnedMesh || o.userData.kiy) return; bolgeKur(o); const m0 = o.material, m = m0.clone(), once = m0.onBeforeCompile, anahtar = m0.customProgramCacheKey?.call(m0) || ''; o.userData.kiy = 1; m._rim = 1;
    m.onBeforeCompile = (sh, r) => { once?.call(m0, sh, r); Object.assign(sh.uniforms, U);
      sh.vertexShader = 'attribute vec4 bolge; varying vec4 vBolge;\n' + sh.vertexShader.replace('#include <begin_vertex>', '#include <begin_vertex>\nvBolge = bolge;');
      sh.fragmentShader = 'varying vec4 vBolge; uniform vec3 kC1[4]; uniform vec3 kC2[4]; uniform vec4 kK;\n' + sh.fragmentShader.replace('#include <map_fragment>', `#include <map_fragment>
      { vec3 k0 = diffuseColor.rgb; float lm = dot(k0, vec3(0.3, 0.59, 0.11)); vec4 bk = clamp(vBolge, 0.0, 1.0) * kK;
        float arma = max(smoothstep(1.9, 2.6, k0.r / max(k0.g, 0.012)) * step(0.05, k0.r), smoothstep(0.48, 0.62, lm)); // bayrak ve armalar korunur
        float deri = smoothstep(2.1, 2.9, k0.r / max(k0.b, 0.012)) * step(0.16, k0.r); bk.w *= 1.0 - deri; bk.x *= 1.0 - deri * step(0.3, vBolge.w);
        float t = smoothstep(0.02, 0.2, lm), g = clamp(0.42 + lm * 3.6, 0.35, 1.5);
        for (int i = 0; i < 4; i++) { float a = (i == 0 ? bk.x : i == 1 ? bk.y : i == 2 ? bk.z : bk.w) * (1.0 - arma); diffuseColor.rgb = mix(diffuseColor.rgb, mix(kC1[i], kC2[i], t) * g, a); } }`); };
    m.customProgramCacheKey = () => anahtar + 'kiy'; o.material = m; });
  return rig.kiy = U; }
// ---- kemiğe takılan eşyalar. Yer ve dönüş kök uzayında (metre) verilir; bağlama pozundaki kemik yönü Rig kurulurken saklanır.
const BAG = { bas: 'Head', sirt: 'UpperChest', kalca: 'Hips' };
export function kemikSakla(rig) { rig.root.updateMatrixWorld(true); const rq = rig.root.getWorldQuaternion(new Q4()); rig.kbag = {}; for (const [k, n] of Object.entries(BAG)) { const b = rig.bones[n]; if (b) rig.kbag[k] = { b, q: b.getWorldQuaternion(new Q4()).invert().multiply(rq), s: b.getWorldScale(new V3()).x || 1, p: rig.root.worldToLocal(b.getWorldPosition(new V3())) }; } }
function tak(rig, yuva, yer, model, off, rot = [0, 0, 0], olcek = 1) { rig.takili ||= {}; const e = rig.takili[yuva]; if (e) { e.parent?.remove(e); delete rig.takili[yuva]; } const B = rig.kbag?.[yer]; if (!model || !B) return;
  const p = new THREE.Group(); p.quaternion.copy(B.q); p.scale.setScalar(1 / B.s); p.position.set(...off).applyQuaternion(p.quaternion).divideScalar(B.s); model.rotation.set(...rot); model.scale.setScalar(olcek); model.position.set(0, 0, 0); p.add(model); model.traverse(o => { if (o.isMesh) { o.castShadow = true; o.frustumCulled = false; } }); B.b.add(p); rig.takili[yuva] = p; }
// karaktere göre takma yerleri (kök uzayı, metre; ekran görüntüsüyle ayarlandı)
export const YER = { Erkek: { maske: [0, 0.03, 0.058], gozluk: [0, 0.034, 0.05], canta: [0, 0.0, -0.185], cantaB: [0, -0.05, -0.195], kemer: [0.19, 0.03, -0.03], mO: 1.02, gO: 1.05, gR: [0, 1.5708, 0] }, Askim: { maske: [0, 0.025, 0.055], gozluk: [0, 0.036, 0.046], canta: [0, -0.02, -0.155], cantaB: [0, -0.07, -0.165], kemer: [0.17, 0.02, -0.03], mO: 0.95, gO: 0.98, gR: [0, 1.5708, 0] } };
function parca(kit, ad) { const n = kit?.scene.getObjectByName(ad); if (!n) return null; const c = n.clone(); const g = new THREE.Group(); g.add(c); c.position.set(0, 0, 0); return g; }
const boya = (g, renk, metal, ruf) => { g.traverse(o => { if (o.isMesh) { o.material = o.material.clone(); if (renk != null) o.material.color.set(renk); if (metal != null) o.material.metalness = metal; if (ruf != null) o.material.roughness = ruf; } }); return g; };
const EGIM = -0.13; // çanta sırta yaslanır
const MODEL = { kucuk_col: 'Canta_Kucuk_Col', kucuk_siyah: 'Canta_Kucuk_Siyah', buyuk_col: 'Canta_Buyuk_Col', buyuk_siyah: 'Canta_Buyuk_Siyah' };
export function giydir(rig, eq, kit, ops = {}) { if (!rig?.T || !rig.kbag) return; eq = { ...EQ0, ...eq }; const U = malzeme(rig);
  BOLGE.forEach((b, i) => { const r = RENK[eq[b]] || RENK.std; U.kK.value.setComponent(i, r[1] == null ? 0 : 0.94); if (r[1] != null) { U.kC1.value[i].set(r[1]); U.kC2.value[i].set(r[2]); } });
  if (rig.helmetMesh) { rig.kaskVar = !!eq.kask && !ops.kaskYok; rig.helmetMesh.visible = rig.kaskVar && !ops.kaskGizli; if (rig.kaskRenk !== eq.kask) { rig.kaskRenk = eq.kask; const r = RENK[eq.kask]; rig.helmetMesh.traverse(o => { if (!o.isMesh || o.userData.nvg) return; o.userData.m0 ||= o.material; o.material = !r || r[1] == null ? o.userData.m0 : o.userData.m0.clone(); if (r && r[1] != null) o.material.color.set(r[2]).multiplyScalar(eq.kask === 'gece' ? 1.4 : 1.9); }); } }
  if (!kit) return; const Y = YER[rig.kar] || YER.Erkek;
  const bir = (yuva, v, f) => { const a = v || ''; if (rig['_k' + yuva] === a) return; rig['_k' + yuva] = a; f(v); };
  bir('maske', eq.maske, v => tak(rig, 'maske', 'bas', v && parca(kit, 'Gaz_Maskesi'), Y.maske, [0, 0, 0], Y.mO));
  bir('gozluk', eq.maske ? '' : eq.gozluk, v => tak(rig, 'gozluk', 'bas', v && (v === 'altin' ? boya(parca(kit, 'Gozluk'), 0xd9a53a, 0.85, 0.3) : parca(kit, 'Gozluk')), Y.gozluk, Y.gR || [0, 0, 0], Y.gO));
  bir('canta', eq.canta, v => { const b = /^buyuk/.test(v || ''); tak(rig, 'canta', 'sirt', v && parca(kit, MODEL[v]), b ? Y.cantaB : Y.canta, [EGIM, 0, 0], b ? 0.92 : 0.95); if (rig.T) rig.T.sirtEk = v ? (b ? 0.125 : 0.07) : 0; });
  bir('aksesuar', eq.aksesuar, v => tak(rig, 'aksesuar', 'kalca', v === 'ilkyardim' ? parca(kit, 'Ilkyardim_Kucuk') : v === 'mermi' ? parca(kit, 'Mermi_Kutusu') : null, Y.kemer, [0, Math.PI / 2, 0], v === 'mermi' ? 0.72 : 0.66)); }
