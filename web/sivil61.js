// SON CEPHE sürüm 61 – sivil giysiler (tişört, uzun kollu, şort, pantolon, etek, spor ayakkabı) bütün karakterlerde.
// Asker modellerinin gövdesi üniformalıdır; sivil parça seçilince üniformanın yerine o karakterin iskeletine oturtulmuş sivil gövde çizilir, karakterin kendi başı kalır.
// Dosyalar: img/kostum/sivil_k|e.bin (kadın | erkek gövde: uv, ağırlık, 4 ayrıntı düzeyi, etek) · sivil_<Karakter>.bin (o karaktere oturtulmuş köşeler) · sivil_k|e_r.webp (renk) · _m.webp (bölge maskesi). Üretim: v61/G/oturt119.py
import * as THREE from './lib/three.module.js';
import { resimAc, kopyaBirak } from './bellek.js';
import { lodVer, RIMZ } from './karlod.js';
import { kostumAgi } from './kostum50.js';
import { bolgeKur } from './kiyafet.js';
import { eldivenSar } from './eldiven.js';
// bölge ölçüleri kaynak gövdede, boy = 1: kısa paça ucu, çorap altı, kol ucu; ort: bölgelerin ortanca parlaklığı (sRGB); ten: kaynağın doğrusal ten rengi
export const SOLCU = { e: { o: [0.310, 0.066, 0.162], kol: 0.355, ort: [0.682, 0.175, 0.76] }, k: { o: [0.398, 0.062, 0.135], kol: 0.345, ort: [0.666, 0.149, 0.693] } };
// tur: gövde kalıbı · ten: karakterin yüzüne uyan çarpan
export const SKAR = {
  Can: { tur: 'e', ten: [.86, .72, .62] },
  Ali: { tur: 'e', ten: [.72, .85, .95] },
  Askim: { tur: 'k', ten: [.85, 1.12, 1.24] },
  Ahu: { tur: 'k', ten: [.95, 1.03, 1.08] },
  Aysun: { tur: 'k', ten: [1.04, 1.28, 1.44] },
  Kumru: { tur: 'k', ten: [.72, .92, 1.2] } };
let RIMK = { value: 0 }, kucuk = () => false; export function sivilKur(C) { RIMK = C.rimk || RIMK; kucuk = C.kucuk || kucuk; }
export const VS_BAS = 'varying vec3 vSp; attribute vec4 _pan; attribute vec4 _pann; uniform vec3 sUz;\n';
// kamuflaj (Mağaza): her bölgenin iki ek rengi; leke yeri gövdenin dinlenme pozundan (boy = 1) gelir. Unity: SC_KarakterOrtak.hlsl › SCKamuflaj
export const FS_KAM = `uniform vec3 sKam[4]; uniform vec2 sKa;
float kN(vec3 x) { vec3 i = floor(x), f = fract(x); f = f * f * (3.0 - 2.0 * f); vec4 a = fract(vec4(i.x, i.x + 1.0, i.y, i.y + 1.0) * 0.3183099 + 0.1) * 17.0; vec2 z = fract(vec2(i.z, i.z + 1.0) * 0.3183099 + 0.1) * 17.0;
  #define kH(X, Y, Z) fract((X) * (Y) * (Z) * ((X) + (Y) + (Z)))
  return mix(mix(mix(kH(a.x, a.z, z.x), kH(a.y, a.z, z.x), f.x), mix(kH(a.x, a.w, z.x), kH(a.y, a.w, z.x), f.x), f.y), mix(mix(kH(a.x, a.z, z.y), kH(a.y, a.z, z.y), f.x), mix(kH(a.x, a.w, z.y), kH(a.y, a.w, z.y), f.x), f.y), f.z); }
vec3 kamo(vec3 t, vec3 b, vec3 c, vec3 p) { float n = kN(p * vec3(30.0, 40.0, 30.0) + 11.0) * 0.68 + kN(p * vec3(75.0, 95.0, 75.0) + 5.0) * 0.32, m = kN(p * vec3(36.0, 50.0, 36.0) + 37.0) * 0.66 + kN(p * vec3(90.0, 110.0, 90.0) + 19.0) * 0.34;
  t = mix(t, b, smoothstep(0.50, 0.53, n)); return mix(t, c, smoothstep(0.585, 0.61, m)); }
`;
export const FS_BAS = FS_KAM + 'varying vec3 vSp; uniform sampler2D sMaske; uniform vec3 sRenk[3]; uniform vec3 sAc; uniform vec3 sOrt; uniform vec3 sOl; uniform vec3 sUz; uniform float sKo;\n';
export const FS_RENK = `{ vec3 mk = smoothstep(0.3, 0.7, texture2D(sMaske, vMapUv).rgb), k0 = diffuseColor.rgb; float lm = dot(k0, vec3(0.2126, 0.7152, 0.0722)), ax = abs(vSp.x), y = vSp.y;
        vec3 g = clamp(pow(vec3(lm) / sOrt, vec3(0.62)), 0.42, 1.55); mk.x *= step(0.46, y) * step(ax, sOl.z + 0.035) * step(y, 0.88); mk.y *= step(sOl.x - 0.03, y) * step(y, 0.60) * step(ax, 0.2); if (y > sOl.y + 0.012) mk.z = 0.0; // çorap kendi renginde kalır
        vec3 ust = sRenk[0]; if (sUz.z > 0.5 && fract((ax > 0.098 ? ax : y) * 34.0) < 0.36) ust = vec3(0.80, 0.79, 0.76); vec3 alt = sRenk[1]; if (sKa.x > 0.5) ust = kamo(ust, sKam[0], sKam[1], vSp); if (sKa.y > 0.5) alt = kamo(alt, sKam[2], sKam[3], vSp);
        diffuseColor.rgb = mix(diffuseColor.rgb, ust * g.x, mk.x * sAc.x); diffuseColor.rgb = mix(diffuseColor.rgb, alt * g.y, mk.y * sAc.y); diffuseColor.rgb = mix(diffuseColor.rgb, sRenk[2] * g.z, mk.z * sAc.z);
        float kat = 0.93 + 0.07 * sin(y * 150.0 + sin(vSp.x * 70.0 + y * 40.0) * 1.7) * sin(vSp.z * 60.0 + y * 25.0);
        float pa = sUz.x * step(ax, 0.2) * step(sOl.y, y) * (1.0 - smoothstep(sOl.x + 0.02, sOl.x + 0.05, y)); diffuseColor.rgb = mix(diffuseColor.rgb, sRenk[1] * kat * (y < sOl.y + 0.007 ? 0.7 : 1.0), pa);
        float ko = sUz.y * step(0.6, y) * smoothstep(sOl.z - 0.022, sOl.z - 0.008, ax) * step(ax, sKo); diffuseColor.rgb = mix(diffuseColor.rgb, sRenk[0] * kat * (ax > sKo - 0.008 ? 0.72 : 1.0), ko); }`;
export const FS_NOR = THREE.ShaderChunk.normal_fragment_begin.replace('gl_FrontFacing ? 1.0 : - 1.0', '(gl_FrontFacing || (vSp.y > 0.6 ? sUz.y : sUz.x) > 0.5) ? 1.0 : - 1.0');
export const birim = S => ({ sRenk: { value: [0, 1, 2].map(() => new THREE.Color()) }, sAc: { value: new THREE.Vector3() }, sOrt: { value: new THREE.Vector3(...S.ort.map(v => v ** 2.2)) }, sOl: { value: new THREE.Vector3(...S.o) }, sUz: { value: new THREE.Vector3() }, sKam: { value: [0, 1, 2, 3].map(() => new THREE.Color()) }, sKa: { value: new THREE.Vector2() }, sKo: { value: S.kol } }); // sUz: uzun paça, uzun kol, çizgi
// ---- dosyalar
const ORT = new Map(), KAR = new Map();
async function bin(yol) { const r = await fetch('img/kostum/' + yol + '.bin'); if (!r.ok) throw Error('giysi ' + yol); const b = await r.arrayBuffer(), n = new DataView(b).getUint32(0, true), h = JSON.parse(new TextDecoder().decode(new Uint8Array(b, 4, n))), T = { f4: Float32Array, u2: Uint16Array, u1: Uint8Array, i1: Int8Array, i2: Int16Array };
  for (const [k, t, w, o, m] of h.p) h['d_' + k] = new T[t](b.slice(4 + n + o, 4 + n + o + m * w * T[t].BYTES_PER_ELEMENT)); return h; }
async function doku(yol, renk) { const r = await fetch('img/kostum/' + yol + '.webp'); if (!r.ok) throw Error('giysi dokusu ' + yol); const im = await resimAc(await r.blob(), renk && kucuk());
  const t = new THREE.Texture(im); t.flipY = false; if (renk) t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4; t.needsUpdate = true; t.addEventListener('dispose', () => im.close?.()); return kopyaBirak(t); }
const bir = (M, k, f) => { let e = M.get(k); if (!e) { e = { v: null }; M.set(k, e); e.p = f().then(v => { if (M.get(k) !== e) { v.birak?.(); throw Error('bırakıldı'); } return e.v = v; }, x => { if (M.get(k) === e) M.delete(k); throw x; }); } return e.p; };
const ortak = t => bir(ORT, t, () => Promise.all([bin('sivil_' + t), doku(`sivil_${t}_r`, true), doku(`sivil_${t}_m`)]).then(([h, r, m]) => ({ h, r, m, birak() { r.dispose(); m.dispose(); } })));
const coz = (q, lo, en) => { const n = q.length / 3, P = new Float32Array(n * 3); for (let i = 0; i < n; i++) for (let c = 0; c < 3; c++) P[i * 3 + c] = lo[c] + q[i * 3 + c] / 65535 * en[c]; return P; }, At = (a, w, n = false) => new THREE.BufferAttribute(a, w, n);
const govde = kar => bir(KAR, kar, () => Promise.all([ortak(SKAR[kar].tur), bin('sivil_' + kar)]).then(([O, q]) => { const h = O.h, g = new THREE.BufferGeometry(), pm = q.pm, pa = new Float32Array(h.n * 4); for (let i = 0; i < h.n * 4; i++) pa[i] = q.d_pa[i] / 127 * pm;
  g.setAttribute('position', At(coz(q.d_p, q.lo, q.en), 3)); g.setAttribute('normal', At(q.d_n, 4, true)); g.setAttribute('uv', At(h.d_uv, 2, true)); g.setAttribute('skinWeight', At(h.d_ka, 4, true)); g.setAttribute('_pan', At(pa, 4)); g.setAttribute('_pann', At(q.d_pn, 4, true)); g.setAttribute('kp', At(h.d_kp, 4, true)); g.setIndex(At(h.d_i0, 1)); g.computeBoundingSphere(); g.computeBoundingBox(); lodVer(g, [1, 2, 3].map(i => At(h['d_i' + i], 1)));
  let e = null; if (h.en) { e = new THREE.BufferGeometry(); e.setAttribute('position', At(coz(q.d_ep, q.elo, q.een), 3)); e.setAttribute('normal', At(q.d_enr, 4, true)); e.setAttribute('skinWeight', At(h.d_eka, 4, true)); e.setIndex(At(h.d_ei, 1)); e.computeBoundingSphere(); }
  // karakterin kendi başı (saçı, örtüsü): kendi modelinden düz çizgiyle kesilmiş ayrı ağ, kendi dokusuyla
  const b = new THREE.BufferGeometry(); b.setAttribute('position', At(coz(q.d_bp, q.blo, q.ben), 3)); b.setAttribute('normal', At(q.d_bn, 4, true)); b.setAttribute('uv', At(q.d_buv, 2, true)); b.setAttribute('skinWeight', At(q.d_bka, 4, true)); b.setIndex(At(q.d_b0, 1)); b.computeBoundingSphere(); lodVer(b, [1, 2, 3].map(i => At(q['d_b' + i], 1)));
  return { g, e, b, O, bki: q.d_bki, bk: q.bk, birak() { g.dispose(); e?.dispose(); b.dispose(); } }; }));
const kemik = (g, ki, k, is) => { if (g.attributes.skinIndex) return; const B = new Map(is.bones.map((b, i) => [b.name, i])), Y = k.map(n => B.get(n) ?? B.get(n.replace(/End$/, '')) ?? 0); g.setAttribute('skinIndex', At(Uint8Array.from(ki, i => Y[i]), 4)); };
function malzeme(kar, O) { const K = SKAR[kar], S = SOLCU[K.tur], U = { ...birim(S), sEl: { value: new THREE.Vector4() }, sMaske: { value: O.m }, sTen: { value: new THREE.Vector3(...K.ten) } }, m = new THREE.MeshStandardMaterial({ map: O.r, roughness: .78, metalness: 0, side: THREE.DoubleSide }); m.name = 'Sivil61'; m._rim = 1; m.userData.U = U;
  m.onBeforeCompile = s => { Object.assign(s.uniforms, U, { rimK: RIMK, rimZ: RIMZ });
    s.vertexShader = VS_BAS + 'attribute vec4 kp;\n' + s.vertexShader.replace('#include <beginnormal_vertex>', 'float sK = kp.y * 1.1 > 0.6 ? sUz.y : sUz.x; vec3 objectNormal = mix(normal, _pann.xyz, sK);').replace('#include <begin_vertex>', 'vec3 transformed = position + _pan.xyz * sK; vSp = kp.xyz * 1.1;');
    s.fragmentShader = 'uniform float rimK, rimZ; uniform vec3 sTen; uniform vec4 sEl;\n' + FS_BAS + s.fragmentShader.replace('#include <map_fragment>', `#include <map_fragment>\n { vec3 t0 = diffuseColor.rgb; float de = smoothstep(1.7, 2.5, t0.r / max(t0.b, 0.004)) * (1.0 - smoothstep(0.25, 0.6, max(max(texture2D(sMaske, vMapUv).r, texture2D(sMaske, vMapUv).g), texture2D(sMaske, vMapUv).b))); diffuseColor.rgb = mix(t0, t0 * sTen, de); float el = sEl.w * smoothstep(0.372, 0.378, abs(vSp.x)); /* kumaş eldiven */ diffuseColor.rgb = mix(diffuseColor.rgb, sEl.rgb * (0.55 + 0.9 * clamp(dot(t0, vec3(0.3, 0.59, 0.11)) * 2.2, 0.0, 1.0)), el); }\n ${FS_RENK}`).replace('#include <normal_fragment_begin>', FS_NOR)
      .replace('#include <emissivemap_fragment>', `#include <emissivemap_fragment>
      { normal = normalize(mix(normal, normalize(vNormal) * faceDirection, smoothstep(10.0, 32.0, vViewPosition.z * rimZ))); float rr = 1.0 - clamp(abs(dot(normal, normalize(vViewPosition))), 0.0, 1.0), uz = smoothstep(6.0, 55.0, vViewPosition.z * rimZ); // öteki karakterlerle aynı taban ve kenar ışığı
        totalEmissiveRadiance += rimK * (max(mix(vec3(dot(diffuseColor.rgb, vec3(0.3, 0.59, 0.11))), diffuseColor.rgb, 1.45), 0.0) * (0.30 + 0.38 * uz) + vec3(0.012 + 0.018 * uz)) + vec3(1.0, 0.89, 0.73) * (rimK * 0.14 * (1.0 + 2.2 * uz)) * pow(rr, 3.0 - 0.9 * uz); }`); };
  m.customProgramCacheKey = () => 'sivil61'; return m; }
// L: [üst, alt] parça; kam: [ikinci, üçüncü renk]
export function kamKur(U, L) { L.forEach((e, i) => { const k = e?.kam; U.sKa.value.setComponent(i, k ? 1 : 0); if (k) for (let j = 0; j < 2; j++) U.sKam.value[i * 2 + j].set(k[j]); }); }
const ETM = new THREE.MeshStandardMaterial({ roughness: .86, side: THREE.DoubleSide });
export function etekMalz(m0) { const m = m0.clone(), U = m.userData.U = { sKam: { value: [0, 1, 2, 3].map(() => new THREE.Color()) }, sKa: { value: new THREE.Vector2() } }, once = m0.onBeforeCompile, k = m0.customProgramCacheKey?.call(m0) || '';
  m.onBeforeCompile = (s, r) => { once?.call(m0, s, r); Object.assign(s.uniforms, U); s.vertexShader = 'varying vec3 vEp;\n' + s.vertexShader.replace('#include <begin_vertex>', '#include <begin_vertex>\nvEp = position;'); s.fragmentShader = 'varying vec3 vEp;\n' + FS_KAM + s.fragmentShader.replace('#include <map_fragment>', '#include <map_fragment>\n if (sKa.y > 0.5) diffuseColor.rgb = kamo(diffuseColor.rgb, sKam[2], sKam[3], vEp);'); };
  m.customProgramCacheKey = () => k + 'etekK'; return m; }
function boya(rig, R) { const U = rig.kosM?.material.userData.U; if (!U) return; R.renk.forEach((c, i) => { U.sAc.value.setComponent(i, c == null ? 0 : 1); if (c != null) U.sRenk.value[i].set(c); }); if (R.eldiven != null) { const c = new THREE.Color(R.eldiven); U.sEl.value.set(c.r, c.g, c.b, 1); } else U.sEl.value.w = 0; U.sUz.value.set(R.paca ? 1 : 0, R.kol ? 1 : 0, R.cizgi ? 1 : 0); kamKur(U, R.parca || []); const E = rig.sivE; if (E) { E.visible = !!R.etek; if (R.etek) { E.material.color.set(R.renk[1]); kamKur(E.material.userData.U, R.parca || []); } } }
// R: { renk: [üst, alt, ayakkabı], paca, kol, cizgi, etek }. Dosya inene kadar karakter önceki kıyafetiyle görünür.
export function sivilTak(rig, R, kol = false) { const id = 'sivil|' + rig.kar; rig.sivR = R; if (rig.kosId === id && rig.kosM) return boya(rig, R); if (rig.sivB) return; rig.sivB = 1;
  govde(rig.kar).then(V => { rig.sivB = 0; if (!rig.sivR) return; const h = V.O.h, o = kostumAgi(rig, id, is => { kemik(V.g, h.d_ki, h.k, is); kemik(V.b, V.bki, V.bk, is); if (V.e) kemik(V.e, h.d_eki, h.k, is); return V.g; }, malzeme(rig.kar, V.O), kol, kol ? null : q => { if (/^Migfer/.test(q.name)) return true; bolgeKur({ geometry: V.b, skeleton: q.skeleton }); return V.b; }); if (!o) return; o.userData.oz = 1;
    if (V.e && !kol) { const e = rig.sivE = new THREE.SkinnedMesh(V.e, etekMalz(ETM)); e.name = 'Etek_Sivil'; e.userData.kostum = id; e.castShadow = o.castShadow; e.receiveShadow = true; e.frustumCulled = false; o.parent.add(e); e.position.copy(o.position); e.quaternion.copy(o.quaternion); e.scale.copy(o.scale); e.bind(o.skeleton, o.bindMatrix); e.updateMatrixWorld(true); }
    eldivenSar(rig); boya(rig, rig.sivR); rig.lodT = 0; }).catch(e => { rig.sivB = 0; if (!/bırakıldı/.test(e?.message)) console.warn('sivil giysi açılamadı', e?.message); }); }
export function sivilTemizle(can) { for (const [k, e] of [...KAR]) if (!can.has('sivil|' + k)) { KAR.delete(k); e.v?.birak(); } for (const [t, e] of [...ORT]) if (![...KAR.keys()].some(k => SKAR[k].tur === t)) { ORT.delete(t); e.v?.birak(); } }
export const sivilDurum = () => ({ ort: [...ORT.keys()], kar: [...KAR.keys()] });
