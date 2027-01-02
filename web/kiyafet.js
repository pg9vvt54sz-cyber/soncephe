// SON CEPHE – kıyafet ve teçhizat: katalog + karaktere giydirme.
// Orijinal karakter modelleri değişmez: renkler, kemik ağırlığından bulunan bölgelere (üst, pantolon, bot, eldiven) gölgelendiricide uygulanır.
import { KAFA } from './ince.js';
import * as THREE from './lib/three.module.js';
import { sivilMi, KARLAR, secilebilir } from './karakterler.js';
import { sivilTak, kamKur, etekMalz, SKAR, SOLCU, birim, VS_BAS, FS_BAS, FS_RENK, FS_NOR } from './sivil61.js';
import { uniEq, uniYenile, uniSon, uniMi } from './uniforma55.js';
import { sirtCantasi, CANTA_EN } from './esya3d.js';
import { KOSTUM, kostumMu, kostumGiy } from './kostum50.js';
import { turkCanta, TURK_EN } from './turkcanta.js';
import { FCANTA, fcantaMi, fcantaTak } from './firavuncanta.js';
import { eldivenGiy } from './eldiven.js';
import { AYI, ayiMi, ayiTak, rpGiydir, rpSok, RP_GIYSI, RP_YER } from './rpesya.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion;
// sivil kıyafetler: bütün karakterler giyer (Kobra kendi gövdesiyle, ötekiler sivil61.js ile). [ad, renk]
const SR = { beyaz: ['Beyaz', 0xe8e6e0], siyah: ['Siyah', 0x24262b], gri: ['Gri', 0x8b8f94], kirmizi: ['Kırmızı', 0xb5262c], mavi: ['Mavi', 0x24508f], yesil: ['Yeşil', 0x33693d], sari: ['Sarı', 0xe5b52c], pembe: ['Pembe', 0xd98aa4], lacivert: ['Lacivert', 0x1c2b50], haki: ['Haki', 0x8f8159], kot: ['Kot', 0x2e4a70], kahve: ['Kahverengi', 0x6d4a31] };
// son sayı sn: 0 herkese açık, 1-4 yalnız Mağaza sandığından çıkar (nadirlik; sunucu/kademe.js › GIYSI ile aynı)
export const RENK = { std: ['Standart', null, null, 0], orman: ['Orman', 0x26331a, 0x6d7a45, 0], col: ['Çöl', 0x8c6a40, 0xdcc08c, 0], gece: ['Gece', 0x0b0c0e, 0x33363b, 1], sehir: ['Şehir', 0x33373d, 0x9aa1a8, 1], kar: ['Kar', 0x8f9aa2, 0xf4f7f9, 2], deniz: ['Lacivert', 0x0e182b, 0x425c84, 2], bordo: ['Bordo', 0x360a10, 0x8e2b35, 2], pembe: ['Pembe', 0xa84a76, 0xf4bcd2, 0, 82] }; // beşinci değer: RP eşyasının seviyesi (82. seviye ödülü)
export const BOLGE = ['ust', 'pantolon', 'ayakkabi', 'eldiven'];
export const PRENK = { haki: ['Haki', 0x5d6740, 0x3c4429, 0], siyah: ['Siyah', 0x24272b, 0x121417, 0], kum: ['Kum', 0xc2a572, 0x8d7444, 1], lacivert: ['Lacivert', 0x2b4272, 0x17233f, 1], bayrak: ['Kırmızı beyaz', 0xc8202c, 0xe9e9ea, 2], turuncu: ['Turuncu', 0xe07a1c, 0x2c2e33, 2], kelebek: ['Pembe Kelebek', 0xf6dfe9, 0xd06aa5, 0, 1] }; // son 1: RP eşyası
export const KATEGORI = [ // [anahtar, ad, sekme]
  ['kostum', 'Destansı kıyafetler', 'giysi'], ['set', 'Kıyafet setleri', 'giysi'], ['ust', 'Üst kıyafetler', 'giysi'], ['pantolon', 'Pantolonlar', 'giysi'], ['ayakkabi', 'Ayakkabılar', 'giysi'], ['eldiven', 'Eldivenler', 'giysi'], ['kask', 'Kasklar', 'giysi'], ['maske', 'Maskeler', 'giysi'], ['gozluk', 'Gözlükler', 'giysi'], ['canta', 'Çantalar', 'giysi'], ['tac', 'Taçlar', 'giysi'], ['kanat', 'Kanatlar', 'giysi'], ['parasut', 'Paraşütler', 'giysi'], ['aksesuar', 'Aksesuarlar', 'giysi'],
  ['tufek', 'Tüfekler', 'muhimmat'], ['keskin', 'Keskin nişancı tüfekleri', 'muhimmat'], ['diger', 'Diğer silahlar', 'muhimmat'], ['tabanca', 'Tabancalar', 'muhimmat'], ['bicak', 'Bıçaklar', 'muhimmat'], ['bomba', 'Bombalar', 'muhimmat']];
export const KATALOG = []; const ekle = (kat, id, ad, sn = 0, o = {}) => KATALOG.push({ kat, id, ad, sn, img: `img/esya/${kat}_${id}.webp`, ...o });
for (const [k, K] of Object.entries(KOSTUM)) ekle('kostum', k, K.ad, K.sn || 0, { destan: 1, ...(K.rp && !K.sn && { rp: 1 }) }); /* sn: Mağaza sandığından */ // destansı (kırmızı kart), herkese açık
for (const [k, [ad, , , sn, rp]] of Object.entries(RENK)) { const o = rp ? { rp } : {}; ekle('set', k, ad + ' takım', sn && 3, o); ekle('ust', k, ad + ' üst', sn, o); ekle('pantolon', k, ad + ' pantolon', sn, o); ekle('ayakkabi', k, ad + ' bot', sn, o); ekle('eldiven', k, ad + ' eldiven', sn, o); }
for (const k of ['std', 'orman', 'col', 'gece', 'kar']) ekle('kask', k, k === 'std' ? 'Taktik kask' : RENK[k][0] + ' kask', RENK[k][3]);
ekle('maske', 'gaz', 'Gaz maskesi', 1); ekle('gozluk', 'siyah', 'Güneş gözlüğü'); ekle('gozluk', 'altin', 'Altın çerçeve gözlük', 2);
ekle('canta', 'kucuk_col', 'Taktik çanta · çöl'); ekle('canta', 'kucuk_siyah', 'Taktik çanta · siyah', 1); ekle('canta', 'buyuk_col', 'Büyük sırt çantası · çöl', 1); ekle('canta', 'buyuk_siyah', 'Büyük sırt çantası · siyah', 2); ekle('canta', 'turk', 'Ay Yıldız Çantası', 4, { destan: 1 }); /* yalnız Mağaza'dan */ for (const [k, K] of Object.entries(FCANTA)) ekle('canta', k, K.ad, 0, { destan: 1 }); for (const [k, K] of Object.entries(AYI)) ekle('canta', k, K.ad, 0, { destan: 1, rp: 1 }); for (const [kat, k, ad] of RP_GIYSI) ekle(kat, k, ad, 0, { destan: 1, rp: 1 }); // destansı Firavun çantaları (firavuncanta.js), herkese açık
for (const [k, [ad, , , sn, rp]] of Object.entries(PRENK)) ekle('parasut', k, ad + ' paraşüt', sn, rp ? { destan: 1, rp: 1 } : {});
ekle('aksesuar', 'ilkyardim', 'Kemer ilk yardım çantası'); ekle('aksesuar', 'mermi', 'Kemer mermi kutusu', 1); ekle('aksesuar', 'kopek', 'Savaş köpeği', 0, { ayri: 1 });
const siv = (kat, tur, L, ad, o) => { for (const r of L) ekle(kat, tur + '_' + r, SR[r][0] + ' ' + ad, 0, { sivil: 1, tur, renk: SR[r][1], ...o }); };
siv('ust', 't', ['beyaz', 'siyah', 'gri', 'kirmizi', 'mavi', 'yesil', 'sari', 'pembe'], 'tişört'); siv('ust', 'c', ['lacivert', 'kirmizi'], 'çizgili tişört', { cizgi: 1 }); siv('ust', 'u', ['gri', 'siyah', 'haki'], 'uzun kollu tişört', { uzun: 1 });
siv('pantolon', 's', ['siyah', 'haki', 'kot', 'gri', 'kirmizi'], 'şort'); siv('pantolon', 'p', ['kot', 'siyah', 'haki', 'gri', 'kahve'], 'pantolon', { uzun: 1 }); siv('pantolon', 'e', ['siyah', 'kot', 'kirmizi', 'pembe'], 'kısa etek', { etek: 1 });
// kamuflajlı asker tişörtü, şortu ve eteği: yalnız Mağaza sandığından (sunucu/kademe.js › GIYSI). [ad, renk, [ikinci, üçüncü renk], sn]
export const KAMR = { orman: ['Orman', 0x565b3f, [0x2a2f20, 0x6f5d42], 1], col: ['Çöl', 0xc9ad7c, [0x94713f, 0xe6d6b0], 1], gece: ['Gece', 0x34383f, [0x14161a, 0x5a616b], 2], kar: ['Kar', 0xe6ebee, [0x98a5ae, 0x5f6b75], 2] };
for (const [kat, tur, ad, o] of [['ust', 'k', 'kamuflaj tişört'], ['pantolon', 'k', 'kamuflaj şort'], ['pantolon', 'g', 'kamuflaj etek', { etek: 1 }]]) for (const [r, [a, renk, kam, sn]] of Object.entries(KAMR)) ekle(kat, tur + '_' + r, a + ' ' + ad, sn, { sivil: 1, tur, renk, kam, ...o });
siv('ayakkabi', 'a', ['beyaz', 'siyah', 'kirmizi', 'mavi'], 'spor ayakkabı');
export const giyerMi = (e, kar) => !e.etek || SKAR[kar]?.tur !== 'e'; // bütün giysiler bütün karakterlerde (sürüm 61); kısa etek yalnız kadın karakterlerde
// (159, kullanıcının isteği) RP'den kazanılanlar dışındaki bütün kıyafetler, paraşütler ve köpek oyundan kalktı: listede yokturlar, herkes standart kıyafetle oynar (sunucu/kademe.js › yok)
const DUZ = new Set(['set.std', 'ust.std', 'pantolon.std', 'ayakkabi.std', 'eldiven.std', 'kask.std', 'canta.kucuk_col', 'parasut.haki', 'aksesuar.ilkyardim']);
for (let i = KATALOG.length - 1; i >= 0; i--) { const e = KATALOG[i]; if (!e.rp && !DUZ.has(e.kat + '.' + e.id)) KATALOG.splice(i, 1); }
export function silahKatalogu(SILAH) { const K = { taarruz: 'tufek', keskin: 'keskin', tabanca: 'tabanca', bicak: 'bicak', bomba: 'bomba' };
  for (const [id, S] of Object.entries(SILAH)) if (id !== 'Fuzeatar' /* yalnız yardım sandığından çıkar */ && !KATALOG.some(e => e.silah === id)) ekle(K[S.tur] || 'diger', id, S.ad, 0, { silah: id }); }
export const EQ0 = { ust: 'std', pantolon: 'std', ayakkabi: 'std', eldiven: 'std', kask: 'std', maske: '', gozluk: '', canta: 'kucuk_col', parasut: 'haki', aksesuar: 'ilkyardim', kopek: 0, kostum: '', tac: '', kanat: '' };
let hakP = null, hakOz = () => false; export const hakKur = (p, ozel) => { hakP = p; if (p?.eq) p.eq.kopek = 0; hakOz = ozel; }; // p.hk: sandıktan çıkan ya da yöneticinin gönderdiği eşyalar (yonetim.js)
export const sahipMi = e => e.rp ? !!hakP?.hk?.includes(`y.${e.kat}.${e.id}`) || !window.SC_VPS : !e.sn || !!hakP?.hk?.includes(`y.${e.kat}.${e.id}`) || hakOz() || kisiselMi() || !window.SC_VPS;
// kişisel karakter (Ali, Esma, Ahu, Aysun) seçiliyken bütün giysiler sahibine açıktır; sunucu da aynı kuralı uygular (kademe.js)
export const kisiselMi = () => !!hakP && hakP.char !== 'Kumru' && !!KARLAR[hakP.char]?.ozel && secilebilir(hakP.char);
// ortak karaktere geçilince sahip olunmayan parça standarda döner
export function eqDuzelt(eq) { for (const k of SIRA) { const e = KATALOG.find(x => x.kat === k && x.id === eq[k]); if (e && !sahipMi(e)) eq[k] = EQ0[k]; } return eq; }
// ağ üzerinden kısa gösterim ("std,std,…") ve geri çözme (bilinmeyen değer standart sayılır)
const SIRA = ['ust', 'pantolon', 'ayakkabi', 'eldiven', 'kask', 'maske', 'gozluk', 'canta', 'parasut', 'aksesuar', 'kostum', ...RP_YER]; // yeni alan hep sona: eski sürüm fazlasını okumaz
export const kodla = eq => SIRA.map(k => eq?.[k] || '').join(',');
export function coz(s) { const p = String(s || '').split(','), o = { ...EQ0 }; SIRA.forEach((k, i) => { const v = p[i]; if (v === undefined) return; if (v === '' ? ['kask', 'maske', 'gozluk', 'canta', 'aksesuar', 'kostum', ...RP_YER].includes(k) : KATALOG.some(e => e.kat === k && e.id === v)) o[k] = v; }); return o; }

// ---- bölge maskesi: köşe başına (üst, pantolon, bot, eldiven) ağırlığı
export function bolgeKur(mesh) { const g = mesh.geometry; if (g.attributes.bolge) return; const si = g.attributes.skinIndex, sw = g.attributes.skinWeight, n = si.count, a = new Uint8Array(n * 4);
  const kb = mesh.skeleton.bones.map(b => /Head|Neck|Eye|neutral/.test(b.name) ? -1 : /Foot|Toes/.test(b.name) ? 2 : /UpperLeg|LowerLeg|Hips/.test(b.name) ? 1 : /Hand|Thumb|Index|Middle|Ring|Pinky/.test(b.name) ? 3 : 0);
  for (let i = 0; i < n; i++) { const w = [0, 0, 0, 0]; for (let j = 0; j < 4; j++) { const k = kb[si.getComponent(i, j)]; if (k >= 0) w[k] += sw.getComponent(i, j); } for (let j = 0; j < 4; j++) a[i * 4 + j] = Math.round(Math.min(1, w[j]) * 255); }
  // bot konçları alt bacağın en altındadır: bağlama pozunda ayak bileğinin üstündeki 16 cm bot sayılır
  const p = g.attributes.position, box = new THREE.Box3().setFromBufferAttribute(p), h = box.max.y - box.min.y; for (let i = 0; i < n; i++) if (a[i * 4 + 1] > 128) { const y = (p.getY(i) - box.min.y) / h; if (y < 0.135) { a[i * 4 + 2] = 255; a[i * 4 + 1] = 0; } }
  g.setAttribute('bolge', new THREE.BufferAttribute(a, 4, true)); const t = mesh.userData?.sivAsil; if (t && t !== g && !t.attributes.bolge && t.attributes.position === p) t.setAttribute('bolge', g.attributes.bolge); }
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
function sivilMalzeme(rig) { if (rig.siv) return rig.siv; const U = { sMaske: { value: null }, ...birim(SOLCU.k) };
  rig.model.traverse(o => { if (!o.isSkinnedMesh) return; if (/^Etek/.test(o.name)) { o.material = etekMalz(o.material); o.visible = false; rig.etek = o; return; }
    const m0 = o.material, m = m0.clone(), once = m0.onBeforeCompile, anahtar = m0.customProgramCacheKey?.call(m0) || ''; U.sMaske.value = m0.emissiveMap; m.emissiveMap = null; m._rim = 1;
    m.onBeforeCompile = (sh, r) => { once?.call(m0, sh, r); Object.assign(sh.uniforms, U);
      sh.vertexShader = VS_BAS + sh.vertexShader.replace('#include <beginnormal_vertex>', `float sK = position.y > 0.6 ? sUz.y : sUz.x; vec3 objectNormal = mix(normal, _pann.xyz, sK);`).replace('#include <begin_vertex>', `vec3 transformed = position + _pan.xyz * (0.1 * sK); vSp = position;`);
      sh.fragmentShader = FS_BAS + sh.fragmentShader.replace('#include <map_fragment>', '#include <map_fragment>\n' + FS_RENK).replace('#include <normal_fragment_begin>', FS_NOR); };
    m.customProgramCacheKey = () => anahtar + 'siv'; o.material = m; });
  return rig.siv = U; }
function sivilGiydir(rig, eq) { const U = sivilMalzeme(rig), bul = kat => { const e = KATALOG.find(e => e.kat === kat && e.id === eq[kat]); if (e?.sivil) return giyerMi(e, rig.kar) ? e : null; const r = RENK[eq[kat]]; return r && r[1] != null ? { renk: kat === 'pantolon' ? r[1] : r[2], uzun: kat === 'pantolon' } : null; };
  const L = [bul('ust'), bul('pantolon'), bul('ayakkabi')]; L.forEach((e, i) => { U.sAc.value.setComponent(i, e ? 1 : 0); if (e) U.sRenk.value[i].set(e.renk); }); U.sUz.value.set(L[1]?.uzun ? 1 : 0, L[0]?.uzun ? 1 : 0, L[0]?.cizgi ? 1 : 0); kamKur(U, L.slice(0, 2));
  if (rig.etek) { rig.etek.visible = !!L[1]?.etek; if (L[1]?.etek) { rig.etek.material.color.set(L[1].renk); kamKur(rig.etek.material.userData.U, L.slice(0, 2)); } } }
// asker gövdeli karakterde sivil parça var mı? Varsa bütün gövde sivil çizilir: seçilmeyen üst, alt ve ayakkabı sade renkte kalır, kamuflaj seçiliyse onun rengini alır
export const sivilVar = (kar, eq) => !!SKAR[kar] && ['ust', 'pantolon', 'ayakkabi'].some(k => KATALOG.some(e => e.kat === k && e.id === eq[k] && e.sivil && giyerMi(e, kar)));
function sivilSec(rig, eq) { if (!sivilVar(rig.kar, eq)) return null; const bul = (kat, bos) => { const e = KATALOG.find(e => e.kat === kat && e.id === eq[kat]); if (e?.sivil && giyerMi(e, rig.kar)) return e; const r = RENK[eq[kat]]; return r && r[1] != null ? { renk: kat === 'pantolon' ? r[1] : r[2], uzun: 1 } : bos; };
  const u = bul('ust', { renk: 0x8f8159, uzun: 1 }), p = bul('pantolon', { renk: 0x6b6146, uzun: 1 }), a = bul('ayakkabi', { renk: 0x3a332a }); return { parca: [u, p], renk: [u.renk, p.renk, a.renk], kol: !!u.uzun, paca: !!p.uzun, cizgi: !!u.cizgi, etek: !!p.etek, eldiven: RENK[eq.eldiven]?.[2] ?? null }; }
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
  const kos = kostumMu(eq.kostum) ? eq.kostum : '', siv = !kos && !uniMi(rig) && !sivilMi(rig.kar) && sivilSec(rig, eq); rig.sivR = null; if (kos) { eq.maske = eq.gozluk = eq.aksesuar = ''; if (!KOSTUM[kos].kask || rig.carry === 'lobi') ops = { ...ops, kaskYok: true }; } // destansı kıyafet yüzü ve beli kaplar; lobide başlığı görünsün
  if (sivilMi(rig.kar)) sivilGiydir(rig, eq); else { const U = malzeme(rig);
  BOLGE.forEach((b, i) => { const r = RENK[eq[b]] || RENK.std; U.kK.value.setComponent(i, r[1] == null ? 0 : 0.94); if (r[1] != null) { U.kC1.value[i].set(r[1]); U.kC2.value[i].set(r[2]); } }); }
  if (!uniYenile(rig)) { if (siv) sivilTak(rig, siv, !!rig.kolRig); else kostumGiy(rig, kos, !!rig.kolRig); }
  eldivenGiy(rig);
  const tacli = !uniMi(rig) && (!kos || !!KOSTUM[kos].rp) && !!eq.tac; if (tacli) ops = { ...ops, kaskYok: true }; /* taç takılıysa kaskın görünüşü çizilmez, koruması aynı */
  { const M = migfer(rig), std = (eq.kask || 'std') === 'std' && !kos; if (std && M) ops = { ...ops, kaskYok: true }; if (M) { rig.migVar = !!(!tacli && (std || ops.kaskYok)); M.visible = !kos && (!rig.kosM || !!siv) && rig.migVar && !ops.kaskGizli; } } // askerin kendi çelik miğferi; başka renk kask seçilince o takılır
  if (rig.helmetMesh) { rig.kaskVar = !!eq.kask && !ops.kaskYok; rig.helmetMesh.visible = rig.kaskVar && !ops.kaskGizli; if (rig.kaskRenk !== eq.kask) { rig.kaskRenk = eq.kask; const r = RENK[eq.kask]; rig.helmetMesh.traverse(o => { if (!o.isMesh || o.userData.nvg) return; o.userData.m0 ||= o.material; o.material = !r || r[1] == null ? o.userData.m0 : o.userData.m0.clone(); if (r && r[1] != null) o.material.color.set(r[2]).multiplyScalar(eq.kask === 'gece' ? 1.4 : 1.9); }); } }
  if (!kit) return; const Y = YER[rig.kar] || YER.Erkek;
  const bir = (yuva, v, f) => { const a = v || ''; if (rig['_k' + yuva] === a) return; rig['_k' + yuva] = a; f(v); };
  bir('maske', eq.maske, v => tak(rig, 'maske', 'bas', v && parca(kit, 'Gaz_Maskesi'), Y.maske, [0, 0, 0], Y.mO));
  bir('gozluk', eq.maske ? '' : eq.gozluk, v => tak(rig, 'gozluk', 'bas', v && (v === 'altin' ? boya(parca(kit, 'Gozluk'), 0xd9a53a, 0.85, 0.3) : parca(kit, 'Gozluk')), Y.gozluk, Y.gR || [0, 0, 0], Y.gO));
  rpGiydir(rig, eq, kos, uniMi(rig), tak);
  bir('canta', rig._kkanat ? '' : fcantaMi(eq.canta) || ayiMi(eq.canta) ? eq.canta + '|' + kos : eq.canta /* kanat takılıyken sırtta çanta çizilmez, taşıma değişmez */, v => { rpSok(rig, 'canta'); const f = String(v || '').split('|')[0]; rig._fcanta = null; if (ayiMi(f)) { tak(rig, 'canta', 'sirt', ayiTak(rig, f, kos), [0, 0, 0]); if (rig.T) rig.T.sirtEk = AYI[f].en; return; } if (fcantaMi(f)) { tak(rig, 'canta', 'sirt', fcantaTak(rig, f, kos, () => sirtCantasi('buyuk_siyah', rig.kar)), [0, 0, 0]); if (rig.T) rig.T.sirtEk = FCANTA[f].en; return; } if (f === 'turk') { tak(rig, 'canta', 'sirt', new THREE.Group().add(turkCanta(rig.kar)), [0, 0, 0]); if (rig.T) rig.T.sirtEk = TURK_EN; return; } const b = /^buyuk/.test(v || ''); tak(rig, 'canta', 'sirt', v && MODEL[v] && new THREE.Group().add(sirtCantasi(v, rig.kar)), [0, 0, 0]); if (rig.T) rig.T.sirtEk = v ? (b ? CANTA_EN.b : CANTA_EN.k) : 0; });
  bir('aksesuar', eq.aksesuar, v => tak(rig, 'aksesuar', 'kalca', v === 'ilkyardim' ? parca(kit, 'Ilkyardim_Kucuk') : v === 'mermi' ? parca(kit, 'Mermi_Kutusu') : null, Y.kemer, [0, Math.PI / 2, 0], v === 'mermi' ? 0.72 : 0.66)); uniSon(rig); }
