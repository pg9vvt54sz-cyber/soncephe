// SON CEPHE – kıyafet ve teçhizat: katalog + karaktere giydirme.
// Orijinal karakter modelleri değişmez: renkler, kemik ağırlığından bulunan bölgelere (üst, pantolon, bot, eldiven) gölgelendiricide uygulanır.
import { KAFA } from './ince.js';
import * as THREE from './lib/three.module.js';
import { sivilMi, yeniAsker } from './karakterler.js';
import { uniEq, uniYenile, uniSon } from './uniforma55.js';
import { sirtCantasi, CANTA_EN } from './esya3d.js';
import { KOSTUM, kostumMu, kostumGiy } from './kostum50.js';
import { FCANTA, fcantaMi, fcantaTak } from './firavuncanta.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion;
// sivil kıyafetler: kız karakteri (Kobra) giyer. [ad, renk]
const SR = { beyaz: ['Beyaz', 0xe8e6e0], siyah: ['Siyah', 0x24262b], gri: ['Gri', 0x8b8f94], kirmizi: ['Kırmızı', 0xb5262c], mavi: ['Mavi', 0x24508f], yesil: ['Yeşil', 0x33693d], sari: ['Sarı', 0xe5b52c], pembe: ['Pembe', 0xd98aa4], lacivert: ['Lacivert', 0x1c2b50], haki: ['Haki', 0x8f8159], kot: ['Kot', 0x2e4a70], kahve: ['Kahverengi', 0x6d4a31] };
// son sayı sn: 0 herkese açık, 1-4 yalnız şans sandığından çıkar (nadirlik; sunucu/kademe.js › GIYSI ile aynı)
export const RENK = { std: ['Standart', null, null, 0], orman: ['Orman', 0x26331a, 0x6d7a45, 0], col: ['Çöl', 0x8c6a40, 0xdcc08c, 0], gece: ['Gece', 0x0b0c0e, 0x33363b, 1], sehir: ['Şehir', 0x33373d, 0x9aa1a8, 1], kar: ['Kar', 0x8f9aa2, 0xf4f7f9, 2], deniz: ['Lacivert', 0x0e182b, 0x425c84, 2], bordo: ['Bordo', 0x360a10, 0x8e2b35, 2] };
export const BOLGE = ['ust', 'pantolon', 'ayakkabi', 'eldiven'];
export const PRENK = { haki: ['Haki', 0x5d6740, 0x3c4429, 0], siyah: ['Siyah', 0x24272b, 0x121417, 0], kum: ['Kum', 0xc2a572, 0x8d7444, 1], lacivert: ['Lacivert', 0x2b4272, 0x17233f, 1], bayrak: ['Kırmızı beyaz', 0xc8202c, 0xe9e9ea, 2], turuncu: ['Turuncu', 0xe07a1c, 0x2c2e33, 2] };
export const KATEGORI = [ // [anahtar, ad, sekme]
  ['kostum', 'Destansı kıyafetler', 'giysi'], ['set', 'Kıyafet setleri', 'giysi'], ['ust', 'Üst kıyafetler', 'giysi'], ['pantolon', 'Pantolonlar', 'giysi'], ['ayakkabi', 'Ayakkabılar', 'giysi'], ['eldiven', 'Eldivenler', 'giysi'], ['kask', 'Kasklar', 'giysi'], ['maske', 'Maskeler', 'giysi'], ['gozluk', 'Gözlükler', 'giysi'], ['canta', 'Çantalar', 'giysi'], ['parasut', 'Paraşütler', 'giysi'], ['aksesuar', 'Aksesuarlar', 'giysi'],
  ['tufek', 'Tüfekler', 'muhimmat'], ['keskin', 'Keskin nişancı tüfekleri', 'muhimmat'], ['diger', 'Diğer silahlar', 'muhimmat'], ['tabanca', 'Tabancalar', 'muhimmat'], ['bicak', 'Bıçaklar', 'muhimmat'], ['bomba', 'Bombalar', 'muhimmat']];
export const KATALOG = []; const ekle = (kat, id, ad, sn = 0, o = {}) => KATALOG.push({ kat, id, ad, sn, img: `img/esya/${kat}_${id}.webp`, ...o });
for (const [k, K] of Object.entries(KOSTUM)) ekle('kostum', k, K.ad, 0, { destan: 1 }); // destansı (kırmızı kart), herkese açık
for (const [k, [ad, , , sn]] of Object.entries(RENK)) { ekle('set', k, ad + ' takım', sn && 3); ekle('ust', k, ad + ' üst', sn); ekle('pantolon', k, ad + ' pantolon', sn); ekle('ayakkabi', k, ad + ' bot', sn); ekle('eldiven', k, ad + ' eldiven', sn); }
for (const k of ['std', 'orman', 'col', 'gece', 'kar']) ekle('kask', k, k === 'std' ? 'Taktik kask' : RENK[k][0] + ' kask', RENK[k][3]);
ekle('maske', 'gaz', 'Gaz maskesi', 1); ekle('gozluk', 'siyah', 'Güneş gözlüğü'); ekle('gozluk', 'altin', 'Altın çerçeve gözlük', 2);
ekle('canta', 'kucuk_col', 'Taktik çanta · çöl'); ekle('canta', 'kucuk_siyah', 'Taktik çanta · siyah', 1); ekle('canta', 'buyuk_col', 'Büyük sırt çantası · çöl', 1); ekle('canta', 'buyuk_siyah', 'Büyük sırt çantası · siyah', 2); for (const [k, K] of Object.entries(FCANTA)) ekle('canta', k, K.ad, 0, { destan: 1 }); // destansı Firavun çantaları (firavuncanta.js), herkese açık
for (const [k, [ad, , , sn]] of Object.entries(PRENK)) ekle('parasut', k, ad + ' paraşüt', sn);
ekle('aksesuar', 'ilkyardim', 'Kemer ilk yardım çantası'); ekle('aksesuar', 'mermi', 'Kemer mermi kutusu', 1); ekle('aksesuar', 'kopek', 'Savaş köpeği', 0, { ayri: 1 });
const siv = (kat, tur, L, ad, o) => { for (const r of L) ekle(kat, tur + '_' + r, SR[r][0] + ' ' + ad, 0, { sivil: 1, tur, renk: SR[r][1], ...o }); };
siv('ust', 't', ['beyaz', 'siyah', 'gri', 'kirmizi', 'mavi', 'yesil', 'sari', 'pembe'], 'tişört'); siv('ust', 'c', ['lacivert', 'kirmizi'], 'çizgili tişört', { cizgi: 1 }); siv('ust', 'u', ['gri', 'siyah', 'haki'], 'uzun kollu tişört', { uzun: 1 });
siv('pantolon', 's', ['siyah', 'haki', 'kot', 'gri', 'kirmizi'], 'şort'); siv('pantolon', 'p', ['kot', 'siyah', 'haki', 'gri', 'kahve'], 'pantolon', { uzun: 1 }); siv('pantolon', 'e', ['siyah', 'kot', 'kirmizi', 'pembe'], 'kısa etek', { etek: 1 });
siv('ayakkabi', 'a', ['beyaz', 'siyah', 'kirmizi', 'mavi'], 'spor ayakkabı');
export const giyerMi = (e, kar) => !(yeniAsker(kar) && e.kat === 'kostum') && (!e.sivil || sivilMi(kar)); // sivil giysiler yalnız kız karakterinde, kamuflaj takımları herkeste
export function silahKatalogu(SILAH) { const K = { taarruz: 'tufek', keskin: 'keskin', tabanca: 'tabanca', bicak: 'bicak', bomba: 'bomba' };
  for (const [id, S] of Object.entries(SILAH)) if (id !== 'Fuzeatar' /* yalnız yardım sandığından çıkar */ && !KATALOG.some(e => e.silah === id)) ekle(K[S.tur] || 'diger', id, S.ad, 0, { silah: id }); }
export const EQ0 = { ust: 'std', pantolon: 'std', ayakkabi: 'std', eldiven: 'std', kask: 'std', maske: '', gozluk: '', canta: 'kucuk_col', parasut: 'haki', aksesuar: 'ilkyardim', kopek: 1, kostum: '' };
let hakP = null, hakOz = () => false; export const hakKur = (p, ozel) => { hakP = p; hakOz = ozel; }; // p.hk: sandıktan çıkan ya da yöneticinin gönderdiği eşyalar (yonetim.js)
export const sahipMi = e => !e.sn || !!hakP?.hk?.includes(`y.${e.kat}.${e.id}`) || hakOz() || !window.SC_VPS;
// ağ üzerinden kısa gösterim ("std,std,…") ve geri çözme (bilinmeyen değer standart sayılır)
const SIRA = ['ust', 'pantolon', 'ayakkabi', 'eldiven', 'kask', 'maske', 'gozluk', 'canta', 'parasut', 'aksesuar', 'kostum']; // yeni alan hep sona: eski sürüm fazlasını okumaz
export const kodla = eq => SIRA.map(k => eq?.[k] || '').join(',');
export function coz(s) { const p = String(s || '').split(','), o = { ...EQ0 }; SIRA.forEach((k, i) => { const v = p[i]; if (v === undefined) return; if (v === '' ? ['kask', 'maske', 'gozluk', 'canta', 'aksesuar', 'kostum'].includes(k) : KATALOG.some(e => e.kat === k && e.id === v)) o[k] = v; }); return o; }

// ---- bölge maskesi: köşe başına (üst, pantolon, bot, eldiven) ağırlığı
export function bolgeKur(mesh) { const g = mesh.geometry; if (g.attributes.bolge) return; const si = g.attributes.skinIndex, sw = g.attributes.skinWeight, n = si.count, a = new Uint8Array(n * 4);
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
        ${rig.kar === 'Can' ? 'float t = smoothstep(0.10, 0.30, lm), g = clamp(0.30 + lm * 3.5, 0.35, 1.5);' : 'float t = smoothstep(0.02, 0.2, lm), g = clamp(0.42 + lm * 3.6, 0.35, 1.5);'}
        for (int i = 0; i < 4; i++) { float a = (i == 0 ? bk.x : i == 1 ? bk.y : i == 2 ? bk.z : bk.w) * (1.0 - arma); diffuseColor.rgb = mix(diffuseColor.rgb, mix(kC1[i], kC2[i], t) * g, a); } }`); };
    m.customProgramCacheKey = () => anahtar + 'kiy' + (rig.kar === 'Can' ? '' : '2'); o.material = m; });
  return rig.kiy = U; }
// ---- sivil karakterler: üst / alt / ayakkabı bölgesi modelin maske dokusunda, uzun paça ve kol bacak-kol derisi kumaşa boyanarak yapılır
// ölçüler boy = 1 iken dinlenme pozunda: kısa paça ucu, çorap altı (pantolon buraya iner), kol ucu; ort: bölgelerin ortanca parlaklığı (sRGB)
const SOLCU = { Can: { o: [0.310, 0.066, 0.162], kol: 0.355, ort: [0.682, 0.175, 0.76] }, Elif: { o: [0.398, 0.062, 0.135], kol: 0.345, ort: [0.666, 0.149, 0.693] } };
function sivilMalzeme(rig) { if (rig.siv) return rig.siv; const S = SOLCU[rig.kar], U = { sMaske: { value: null }, sRenk: { value: [0, 1, 2].map(() => new THREE.Color()) }, sAc: { value: new THREE.Vector3() }, sOrt: { value: new THREE.Vector3(...S.ort.map(v => v ** 2.2)) }, sOl: { value: new THREE.Vector3(...S.o) }, sUz: { value: new THREE.Vector3() }, sKo: { value: S.kol } }; // sUz: uzun paça, uzun kol, çizgi
  rig.model.traverse(o => { if (!o.isSkinnedMesh) return; if (/^Etek/.test(o.name)) { o.material = o.material.clone(); o.visible = false; rig.etek = o; return; }
    const m0 = o.material, m = m0.clone(), once = m0.onBeforeCompile, anahtar = m0.customProgramCacheKey?.call(m0) || ''; U.sMaske.value = m0.emissiveMap; m.emissiveMap = null; m._rim = 1;
    m.onBeforeCompile = (sh, r) => { once?.call(m0, sh, r); Object.assign(sh.uniforms, U);
      sh.vertexShader = 'varying vec3 vSp; attribute vec4 _pan; attribute vec4 _pann; uniform vec3 sUz;\n' + sh.vertexShader.replace('#include <beginnormal_vertex>', `float sK = position.y > 0.6 ? sUz.y : sUz.x; vec3 objectNormal = mix(normal, _pann.xyz, sK);`).replace('#include <begin_vertex>', `vec3 transformed = position + _pan.xyz * (0.1 * sK); vSp = position;`);
      sh.fragmentShader = 'varying vec3 vSp; uniform sampler2D sMaske; uniform vec3 sRenk[3]; uniform vec3 sAc; uniform vec3 sOrt; uniform vec3 sOl; uniform vec3 sUz; uniform float sKo;\n' + sh.fragmentShader.replace('#include <map_fragment>', `#include <map_fragment>
      { vec3 mk = smoothstep(0.3, 0.7, texture2D(sMaske, vMapUv).rgb), k0 = diffuseColor.rgb; float lm = dot(k0, vec3(0.2126, 0.7152, 0.0722)), ax = abs(vSp.x), y = vSp.y;
        vec3 g = clamp(pow(vec3(lm) / sOrt, vec3(0.62)), 0.42, 1.55); mk.x *= step(0.46, y) * step(ax, sOl.z + 0.035) * step(y, 0.88); mk.y *= step(sOl.x - 0.03, y) * step(y, 0.60) * step(ax, 0.2); if (y > sOl.y + 0.012) mk.z = 0.0; // çorap kendi renginde kalır
        vec3 ust = sRenk[0]; if (sUz.z > 0.5 && fract((ax > 0.098 ? ax : y) * 34.0) < 0.36) ust = vec3(0.80, 0.79, 0.76);
        diffuseColor.rgb = mix(diffuseColor.rgb, ust * g.x, mk.x * sAc.x); diffuseColor.rgb = mix(diffuseColor.rgb, sRenk[1] * g.y, mk.y * sAc.y); diffuseColor.rgb = mix(diffuseColor.rgb, sRenk[2] * g.z, mk.z * sAc.z);
        float kat = 0.93 + 0.07 * sin(y * 150.0 + sin(vSp.x * 70.0 + y * 40.0) * 1.7) * sin(vSp.z * 60.0 + y * 25.0);
        float pa = sUz.x * step(ax, 0.2) * step(sOl.y, y) * (1.0 - smoothstep(sOl.x + 0.02, sOl.x + 0.05, y)); diffuseColor.rgb = mix(diffuseColor.rgb, sRenk[1] * kat * (y < sOl.y + 0.007 ? 0.7 : 1.0), pa);
        float ko = sUz.y * step(0.6, y) * smoothstep(sOl.z - 0.022, sOl.z - 0.008, ax) * step(ax, sKo); diffuseColor.rgb = mix(diffuseColor.rgb, sRenk[0] * kat * (ax > sKo - 0.008 ? 0.72 : 1.0), ko); }`)
        .replace('#include <normal_fragment_begin>', THREE.ShaderChunk.normal_fragment_begin.replace('gl_FrontFacing ? 1.0 : - 1.0', '(gl_FrontFacing || (vSp.y > 0.6 ? sUz.y : sUz.x) > 0.5) ? 1.0 : - 1.0')); };
    m.customProgramCacheKey = () => anahtar + 'siv'; o.material = m; });
  return rig.siv = U; }
function sivilGiydir(rig, eq) { const U = sivilMalzeme(rig), bul = kat => { const e = KATALOG.find(e => e.kat === kat && e.id === eq[kat]); if (e?.sivil) return giyerMi(e, rig.kar) ? e : null; const r = RENK[eq[kat]]; return r && r[1] != null ? { renk: kat === 'pantolon' ? r[1] : r[2], uzun: kat === 'pantolon' } : null; };
  const L = [bul('ust'), bul('pantolon'), bul('ayakkabi')]; L.forEach((e, i) => { U.sAc.value.setComponent(i, e ? 1 : 0); if (e) U.sRenk.value[i].set(e.renk); }); U.sUz.value.set(L[1]?.uzun ? 1 : 0, L[0]?.uzun ? 1 : 0, L[0]?.cizgi ? 1 : 0);
  if (rig.etek) { rig.etek.visible = !!L[1]?.etek; if (L[1]?.etek) rig.etek.material.color.set(L[1].renk); } }
// ---- kemiğe takılan eşyalar. Yer ve dönüş kök uzayında (metre) verilir; bağlama pozundaki kemik yönü Rig kurulurken saklanır.
const BAG = { bas: 'Head', sirt: 'UpperChest', kalca: 'Hips' };
export function kemikSakla(rig) { rig.root.updateMatrixWorld(true); const rq = rig.root.getWorldQuaternion(new Q4()); rig.kbag = {}; for (const [k, n] of Object.entries(BAG)) { const b = rig.bones[n]; if (b) rig.kbag[k] = { b, q: b.getWorldQuaternion(new Q4()).invert().multiply(rq), s: b.getWorldScale(new V3()).x || 1, p: rig.root.worldToLocal(b.getWorldPosition(new V3())) }; } }
function tak(rig, yuva, yer, model, off, rot = [0, 0, 0], olcek = 1) { if (yer === 'bas') { olcek *= KAFA; off = off.map(x => x * KAFA); } /* ince kafa (ince.js) */ rig.takili ||= {}; const e = rig.takili[yuva]; if (e) { e.parent?.remove(e); delete rig.takili[yuva]; } const B = rig.kbag?.[yer]; if (!model || !B) return;
  const p = new THREE.Group(); p.quaternion.copy(B.q); p.scale.setScalar(1 / B.s); p.position.set(...off).applyQuaternion(p.quaternion).divideScalar(B.s); model.rotation.set(...rot); model.scale.setScalar(olcek); model.position.set(0, 0, 0); p.add(model); model.traverse(o => { if (o.isMesh) { o.castShadow = true; o.frustumCulled = false; } }); B.b.add(p); rig.takili[yuva] = p; }
// karaktere göre takma yerleri (kök uzayı, metre; ekran görüntüsüyle ayarlandı)
export const YER = { Can: { maske: [0, 0.052, 0.062], gozluk: [0, 0.092, 0.050], kemer: [0.19, 0.03, -0.03], mO: 1.02, gO: 1.05, gR: [0, 1.5708, 0] }, Erkek: { maske: [0, 0.03, 0.058], gozluk: [0, 0.034, 0.05], kemer: [0.19, 0.03, -0.03], mO: 1.02, gO: 1.05, gR: [0, 1.5708, 0] }, Askim: { maske: [0, 0.025, 0.055], gozluk: [0, 0.036, 0.046], kemer: [0.17, 0.02, -0.03], mO: 0.95, gO: 0.98, gR: [0, 1.5708, 0] } };
YER.Ali = YER.Erkek; YER.Elif = YER.Ahu = YER.Aysun = YER.Kumru = YER.Askim;
function parca(kit, ad) { const n = kit?.scene.getObjectByName(ad); if (!n) return null; const c = n.clone(); const g = new THREE.Group(); g.add(c); c.position.set(0, 0, 0); return g; }
const boya = (g, renk, metal, ruf) => { g.traverse(o => { if (o.isMesh) { o.material = o.material.clone(); if (renk != null) o.material.color.set(renk); if (metal != null) o.material.metalness = metal; if (ruf != null) o.material.roughness = ruf; } }); return g; };
const MODEL = { kucuk_col: 'Canta_Kucuk_Col', kucuk_siyah: 'Canta_Kucuk_Siyah', buyuk_col: 'Canta_Buyuk_Col', buyuk_siyah: 'Canta_Buyuk_Siyah' };
// kıyafet malzemesini (bir kez) kurar: eldiven.js kendi katmanını her zaman bunun üstüne koyar
export const kiyKur = rig => { if (rig?.T && rig.kbag) (sivilMi(rig.kar) ? sivilMalzeme : malzeme)(rig); };
export const migfer = rig => { if (rig.migM === undefined) { rig.migM = null; rig.model.traverse(o => { if (o.isSkinnedMesh && /^Migfer/.test(o.name)) rig.migM = o; }); } return rig.migM; };
export function giydir(rig, eq, kit, ops = {}) { if (!rig?.T || !rig.kbag) return; eq = { ...EQ0, ...eq }; ops = uniEq(rig, eq, ops); // Çanakkale: herkes asker üniformasıyla
  const kos = !yeniAsker(rig.kar) && kostumMu(eq.kostum) ? eq.kostum : ''; if (kos) { eq.maske = eq.gozluk = eq.aksesuar = ''; if (!KOSTUM[kos].kask || rig.carry === 'lobi') ops = { ...ops, kaskYok: true }; } // destansı kıyafet yüzü ve beli kaplar; lobide başlığı görünsün
  if (sivilMi(rig.kar)) sivilGiydir(rig, eq); else { const U = malzeme(rig);
  BOLGE.forEach((b, i) => { const r = RENK[eq[b]] || RENK.std; U.kK.value.setComponent(i, r[1] == null ? 0 : 0.94); if (r[1] != null) { U.kC1.value[i].set(r[1]); U.kC2.value[i].set(r[2]); } }); }
  if (!uniYenile(rig)) kostumGiy(rig, kos, !!rig.kolRig);
  { const M = migfer(rig), std = (eq.kask || 'std') === 'std' && !kos; if (std && M) ops = { ...ops, kaskYok: true }; if (M) { rig.migVar = std || ops.kaskYok; M.visible = !kos && !rig.kosM && rig.migVar && !ops.kaskGizli; } } // askerin kendi çelik miğferi; başka renk kask seçilince o takılır
  if (rig.helmetMesh) { rig.kaskVar = !!eq.kask && !ops.kaskYok; rig.helmetMesh.visible = rig.kaskVar && !ops.kaskGizli; if (rig.kaskRenk !== eq.kask) { rig.kaskRenk = eq.kask; const r = RENK[eq.kask]; rig.helmetMesh.traverse(o => { if (!o.isMesh || o.userData.nvg) return; o.userData.m0 ||= o.material; o.material = !r || r[1] == null ? o.userData.m0 : o.userData.m0.clone(); if (r && r[1] != null) o.material.color.set(r[2]).multiplyScalar(eq.kask === 'gece' ? 1.4 : 1.9); }); } }
  if (!kit) return; const Y = YER[rig.kar] || YER.Erkek;
  const bir = (yuva, v, f) => { const a = v || ''; if (rig['_k' + yuva] === a) return; rig['_k' + yuva] = a; f(v); };
  bir('maske', eq.maske, v => tak(rig, 'maske', 'bas', v && parca(kit, 'Gaz_Maskesi'), Y.maske, [0, 0, 0], Y.mO));
  bir('gozluk', eq.maske ? '' : eq.gozluk, v => tak(rig, 'gozluk', 'bas', v && (v === 'altin' ? boya(parca(kit, 'Gozluk'), 0xd9a53a, 0.85, 0.3) : parca(kit, 'Gozluk')), Y.gozluk, Y.gR || [0, 0, 0], Y.gO));
  bir('canta', fcantaMi(eq.canta) ? eq.canta + '|' + kos : eq.canta, v => { const f = String(v || '').split('|')[0]; rig._fcanta = null; if (fcantaMi(f)) { tak(rig, 'canta', 'sirt', fcantaTak(rig, f, kos, () => sirtCantasi('buyuk_siyah', rig.kar)), [0, 0, 0]); if (rig.T) rig.T.sirtEk = FCANTA[f].en; return; } const b = /^buyuk/.test(v || ''); tak(rig, 'canta', 'sirt', v && MODEL[v] && new THREE.Group().add(sirtCantasi(v, rig.kar)), [0, 0, 0]); if (rig.T) rig.T.sirtEk = v ? (b ? CANTA_EN.b : CANTA_EN.k) : 0; });
  bir('aksesuar', eq.aksesuar, v => tak(rig, 'aksesuar', 'kalca', v === 'ilkyardim' ? parca(kit, 'Ilkyardim_Kucuk') : v === 'mermi' ? parca(kit, 'Mermi_Kutusu') : null, Y.kemer, [0, Math.PI / 2, 0], v === 'mermi' ? 0.72 : 0.66)); uniSon(rig); }
