// SON CEPHE – RP Sezon 01 (Pembe Kraliçe) modelleri: ortak dosya okuyucu ve tek malzeme. Üretim: Unity/Tools/RP1/*.py (kendi modellerimiz, referans görsellere göre elde kuruldu).
// img/rp/<ad>.bin: köşe (konum, normal, renk + desen türü, metal/pürüz/ışıma/kristal, salınım, uv) + 4 ayrıntı düzeyi. Doku resmi yoktur: saç teli, peluş, kumaş ve tüy deseni gölgelendiricide uv'den çizilir.
import * as THREE from './lib/three.module.js';
import { ZAMAN } from './desen.js';
import { lodVer, RIMZ } from './karlod.js';
let RIMK = { value: 0 }, dusuk = () => false; const VERI = new Map(), MAL = new Map();
export function rpModelKur(C) { RIMK = C.rimk || RIMK; dusuk = C.dusuk || dusuk; }
const T = { u1: Uint8Array, i1: Int8Array, u2: Uint16Array, u4: Uint32Array };
export function coz(b) { const n = new DataView(b).getUint32(0, true), h = JSON.parse(new TextDecoder().decode(new Uint8Array(b, 4, n))), D = {}; for (const [k, t, o, m] of h.d) D[k] = new T[t](b.slice(4 + n + o, 4 + n + o + m * T[t].BYTES_PER_ELEMENT)); h.D = D; return h; }
export function geoKur(h, m = null) { const D = h.D, g = new THREE.BufferGeometry(), P = new Float32Array(h.n * 3), B = (a, w, q = true) => new THREE.BufferAttribute(a, w, q); for (let i = 0; i < P.length; i++) P[i] = h.lo[i % 3] + D.p[i] / 65535 * h.en[i % 3];
  g.setAttribute('position', B(P, 3, false)); g.setAttribute('normal', B(D.n, 4)); g.setAttribute('rk', B(D.c, 4)); g.setAttribute('mal', B(D.m, 4)); g.setAttribute('sal', D.s ? B(D.s, 4) : B(new Uint8Array(h.n * 4), 4)); g.setAttribute('uv', D.u ? B(D.u, 2) : B(new Uint8Array(h.n * 2), 2)); if (m) g.applyMatrix4(m);
  g.setIndex(B(D.i0, 1, false)); g.computeBoundingSphere(); g.computeBoundingBox(); const L = []; for (let i = 1; D['i' + i]; i++) L.push(B(D['i' + i], 1, false)); if (L.length) { while (L.length < 3) L.push(L.at(-1)); lodVer(g, L); } return g; }
// dosya bir kez okunur; geometri bütün kişilerde ortaktır
export function rpModel(ad) { let e = VERI.get(ad); if (!e) { e = fetch('img/rp/' + ad + '.bin').then(r => { if (!r.ok) throw Error('model ' + ad); return r.arrayBuffer(); }).then(b => { const h = coz(b), g = geoKur(h); g.userData.rp = ad; h.D = null; return { g, h }; }); e.catch(() => VERI.delete(ad)); VERI.set(ad, e); } return e; }
export function rpBirak(ad) { const e = VERI.get(ad); if (e) { VERI.delete(ad); e.then(q => q.g.dispose(), () => {}); } }
// taze: ortak listeye girmeyen, sahibi bırakınca silinen malzeme (RP kıyafeti)
// tür: '' takı · 'sac' (salınan saç) · 'kanat' (açılıp kapanan) · iki: arka yüz de çizilir
// renk dokusu: kullanıcının tasarım görselinden alınır (Unity/Tools/RP1, doku()); dosyada doku:1 yazan modeller kullanır
const BOS = new THREE.DataTexture(new Uint8Array([255, 255, 255, 255]), 1, 1); BOS.needsUpdate = true; const DOK = new Map();
export function rpDoku(ad) { let t = DOK.get(ad); if (!t) { t = new THREE.TextureLoader().load('img/rp/' + ad + '.webp'); t.colorSpace = THREE.SRGBColorSpace; t.flipY = false; t.anisotropy = 4; DOK.set(ad, t); } return t; }
// Renk kilidi: tasarım görselindeki renk ekranda aynen çıksın diye ışık yalnız koyuluğu belirler, sonra oyunun ton eşlemesinin tersi uygulanır (parlak lobi ışığı pembeyi beyaza kaçırmaz)
const TERS = `vec3 rTers(vec3 c) { float m = max(c.r, max(c.g, c.b)); if (m > 0.8) c *= (0.8 + 0.18 * (1.0 - exp((0.8 - m) / 0.18))) / m;
#ifdef TONE_MAPPING
  c = clamp(mat3(0.643038, 0.059269, 0.005962, 0.311187, 0.931436, 0.063929, 0.045775, 0.009295, 0.930118) * c, 0.0, 0.99); vec3 a = 0.0245786 - 0.4329510 * c, k = 1.0 - 0.983729 * c; c = (sqrt(a * a + 4.0 * k * (0.000090537 + 0.238081 * c)) - a) / (2.0 * k); c = max(mat3(1.764741, -0.147028, -0.036337, -0.675778, 1.160252, -0.162436, -0.088963, -0.013224, 1.198773) * c, 0.0) * 0.6 / 1.24;
#endif
  return c; }\n`;
export function rpMalzeme(tur = '', o = {}) { const k = tur + '|' + (o.doku || '') + '|' + (o.no || 0); if (!o.taze && MAL.has(k)) return MAL.get(k); const iki = tur === 'sac' || tur === 'kanat' || o.iki, m = new THREE.MeshStandardMaterial({ roughness: .5, metalness: 1, envMapIntensity: 1.2, side: iki ? THREE.DoubleSide : THREE.FrontSide }); m.name = 'RP_' + (tur || 'taki'); m._rim = 1;
  const U = m.userData.U = { uSl: { value: new THREE.Vector4(0, 0, 0, .004) }, uKa: { value: new THREE.Vector4(.35, .25, 0, 0) }, uDo: { value: o.dokuT || (o.doku ? rpDoku(o.doku) : BOS) } }; if (tur === 'arac') U.uLa = { value: new THREE.Vector2() }; // uLa: far, fren lambası // uSl: salınım vektörü (yerel, m) + titreşim · uKa: kanat açısı, uç açısı
  m.onBeforeCompile = s => { Object.assign(s.uniforms, U, { uKz: ZAMAN, rimK: RIMK, rimZ: RIMZ });
    const V = 'varying vec4 vRk; varying vec4 vMal; varying vec2 vRu; varying vec4 vRp; varying float vDo; varying float vSi;\n';
    s.vertexShader = 'attribute vec4 rk; attribute vec4 mal; attribute vec4 sal; uniform vec4 uSl; uniform vec4 uKa; uniform float uKz;\n' + V + s.vertexShader.replace('#include <beginnormal_vertex>', `vec3 objectNormal = normal.xyz;
#ifdef RP_KANAT
  float kYn = position.x < 0.0 ? -1.0 : 1.0, kA = uKa.x * sal.x * 1.5708, kC = cos(kA), kS = sin(kA) * kYn; objectNormal = vec3(objectNormal.x * kC + objectNormal.z * kS, objectNormal.y, -objectNormal.x * kS + objectNormal.z * kC);
#endif`).replace('#include <begin_vertex>', `vec3 transformed = position; vRk = vec4(rk.rgb * rk.rgb * (rk.rgb * 0.305306 + 0.682171) + rk.rgb * 0.012523, floor(rk.a * 255.0 + 0.5)); vMal = mal; vRu = uv; vRp = vec4(position, normal.z); vDo = sal.w; vSi = sal.x;
#ifdef RP_KANAT
  { vec3 q = position - vec3(kYn * uKa.z, 0.0, uKa.w); q = vec3(q.x * kC + q.z * kS, q.y, -q.x * kS + q.z * kC); float ku = uKa.y * sal.y; q.y -= ku * abs(q.x) * 0.55; q.x *= 1.0 - ku * 0.42; transformed = q + vec3(kYn * uKa.z, 0.0, uKa.w); transformed.z += sin(uKz * 1.3 + position.y * 3.0) * 0.006 * sal.y; }
#else
  if (sal.x > 0.002) { transformed += uSl.xyz * sal.x + vec3(sin(uKz * 1.7 + sal.y * 6.2832), 0.0, cos(uKz * 1.31 + sal.y * 9.0)) * uSl.w * sal.x; transformed.y += dot(uSl.xz, uSl.xz) * sal.x * 0.8; }
#endif`);
    s.fragmentShader = (tur === 'arac' ? 'uniform vec2 uLa;\n' : '') + 'uniform sampler2D uDo; vec3 rDo; uniform float uKz; uniform float rimK, rimZ; float rTel;\n' + V + TERS + `float rMe; float rH(vec2 p) { return fract(sin(dot(p, vec2(41.3, 289.1))) * 43758.5453); } float rN(vec2 p) { vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f); return mix(mix(rH(i), rH(i + vec2(1, 0)), f.x), mix(rH(i + vec2(0, 1)), rH(i + vec2(1, 1)), f.x), f.y); }\n` + s.fragmentShader
      .replace('#include <map_fragment>', `
#ifdef RP_SILAH
  if (vSi > 0.06 && vViewPosition.z < 0.36) discard; // 1. şahısta dipçikteki kelebek kanadı görüşü kapatmaz
#endif
  rDo = mix(vRk.rgb, texture2D(uDo, vRu).rgb, vDo); rTel = 0.0; float rYa = 1.0 - smoothstep(3.0, 14.0, vViewPosition.z * rimZ); // desen yalnız yakında
  if (vDo > 0.5 && vRk.a > 0.5 && vRk.a < 1.5) { float ar = smoothstep(0.35, 0.8, abs(vRp.w)) * rYa, t = rN(vec2(vRp.x * 620.0, vRp.y * 9.0)) * 0.6 + rN(vec2(vRp.x * 1500.0, vRp.y * 14.0)) * 0.4; rTel = (t - 0.5) * ar; rDo *= 1.0 + rTel * 0.8; } // arkadan bakınca saç telleri
  if (vRk.a > 7.5 && vMal.x < 0.6) { vec3 q = floor(vRp.xyz * 260.0); float t = rH(q.xy + q.z * 7.3), n = rN(vRp.xz * 90.0 + vRp.y * 70.0); rDo *= 1.0 + ((n - 0.5) * 0.10 + step(0.978, t) * 0.60) * rYa; } // cilalı araba boyası: sedef taneleri
  if (vRk.a > 0.5 && rYa > 0.01 && vDo < 0.5) { if (vRk.a < 1.5) { float t = rN(vec2(vRu.x * 90.0, vRu.y * 3.0)) * 0.6 + rN(vec2(vRu.x * 260.0, vRu.y * 5.0)) * 0.4; rTel = t - 0.5; rDo *= 1.0 + rTel * 0.95 * rYa; }
    else if (vRk.a < 2.5) { vec2 q = vRu * vec2(150.0, 95.0); float t = rN(q + rN(q * 0.21) * 5.0) * 0.55 + rN(vRu * vec2(340.0, 180.0)) * 0.45; rTel = t - 0.5; rDo *= 1.0 + rTel * 0.55 * rYa; }
    else if (vRk.a < 3.5) { vec2 q = vRu * 420.0; float t = sin(q.x) * sin(q.y); rDo *= 1.0 + t * 0.07 * rYa; rTel = t * 0.12; }
    else if (vRk.a < 4.5) { float d = abs(vRu.x - 0.5) * 2.0, t = sin((vRu.y * 70.0 + d * 26.0)) * 0.5 + rN(vec2(vRu.y * 60.0 + d * 22.0, d * 3.0)) - 0.5; rDo *= 1.0 + t * 0.13 * rYa * smoothstep(0.03, 0.12, d) - 0.18 * (1.0 - smoothstep(0.03, 0.09, d)) * rYa; rTel = t * 0.3; }
    else if (vRk.a > 5.5 && vRk.a < 6.5) { vec3 q = floor(vRp.xyz * 1400.0); float t = rH(q.xy + q.z * 7.3), n = rN(vRp.xy * 260.0 + vRp.z * 190.0); rDo *= 1.0 + ((t - 0.5) * 0.13 + (n - 0.5) * 0.10) * rYa; rTel = (n - 0.5) * 0.3; }
    else if (vRk.a > 7.5) {} // sedefli metalik boya
    else { float t = rN(vRu * 210.0); rDo *= 1.0 + (t - 0.5) * 0.16 * rYa; rTel = (t - 0.5) * 0.3; } } diffuseColor.rgb = rDo;`)
      .replace('#include <roughnessmap_fragment>', 'float roughnessFactor = clamp(vMal.y + rTel * 0.25, 0.05, 1.0);').replace('#include <metalnessmap_fragment>', 'float metalnessFactor = vMal.x * mix(0.92, 0.30, vDo); // dokuda parıltı zaten boyalı')
      .replace('#include <normal_fragment_maps>', 'if (vRk.a > 0.5 && vRk.a < 1.5) normal = normalize(normal + vec3(rTel * 0.55 * rYa, 0.0, 0.0));')
      .replace('#include <emissivemap_fragment>', `{ vec3 rv = normalize(vViewPosition); float nv = clamp(abs(dot(normal, rv)), 0.0, 1.0), fr = pow(1.0 - nv, 3.0), uz = smoothstep(6.0, 55.0, vViewPosition.z * rimZ);
    { vec3 rr = reflect(-rv, normal); float sk = smoothstep(-0.25, 0.95, rr.y), se = smoothstep(0.55, 0.95, rr.y) * smoothstep(1.0, 0.6, abs(rr.x)); rMe = 0.40 + 0.50 * sk + 1.05 * se + 0.45 * smoothstep(0.35, 0.0, abs(rr.y + 0.12)) * step(rr.y, 0.23); } // metal: stüdyo yansıması
    if (vMal.w > 0.1) { vec3 q = normalize(normal * 1.35 + rv.zxy * 0.9 + rv * 0.25); float a = abs(dot(q, vec3(0.53, 0.62, 0.58))), b = abs(dot(q, vec3(-0.71, 0.35, 0.61))), c = pow(abs(sin(a * 9.0 + b * 5.0)), 3.0); vec3 k = rDo; // taşın içinde kırılan ışık: bakış açısıyla yüzden yüze değişir
      totalEmissiveRadiance += vMal.w * mix(1.0, 0.42, vDo) * (k * (0.10 + 0.75 * a * a + 0.55 * c) + mix(k, vec3(1.0, 0.86, 0.97), 0.55) * (pow(b, 14.0) * 0.9 + fr * 0.55)); diffuseColor.rgb *= 1.0 - 0.45 * vMal.w * (1.0 - vDo); }
#ifdef RP_ARAC
    if (vMal.z > 0.2 && vMal.z < 0.4) totalEmissiveRadiance += vRp.z > 0.95 ? rDo * uLa.x * 0.9 : vRp.z < -1.2 ? vec3(1.0, 0.05, 0.07) * (0.10 * uLa.x + 1.5 * uLa.y) : vec3(0.0);
#endif
    totalEmissiveRadiance += rDo * vMal.z * (1.0 + 0.25 * sin(uKz * 1.6 + vRp.y * 20.0));
    if (vRk.a > 1.5 && vRk.a < 2.5) totalEmissiveRadiance += rDo * fr * 0.55; // peluş kenarı
    totalEmissiveRadiance += 0.5 * rimK * (rDo * (0.26 + 0.34 * uz) + vec3(0.010 + 0.016 * uz)) * (1.0 - 0.55 * vMal.x) + vec3(1.0, 0.89, 0.93) * (rimK * 0.12 * (1.0 + 2.2 * uz)) * fr; }`)
      .replace('#include <opaque_fragment>', `{ const vec3 Y = vec3(0.2126, 0.7152, 0.0722); float E = dot(totalDiffuse, Y) / max(dot(material.diffuseColor, Y), 0.002), g = 1.95 * E / (E + 1.25), sp = min(dot(totalSpecular, Y), 4.0); const vec3 St = vec3(-0.30, 0.78, 0.55); float sd = dot(normal, St), st = 0.70 + 0.42 * smoothstep(-0.7, 1.0, sd), sh = pow(clamp(dot(normal, normalize(St + vec3(0.0, 0.0, 1.0))), 0.0, 1.0), 14.0) * (1.0 - vMal.y); // tasarım görsellerindeki stüdyo ışığı: üst yüz açık, yanlar koyu
    vec3 ma = rDo * g * st + mix(rDo, vec3(1.0), 0.40) * sh * 0.42 * min(g, 1.0) + mix(rDo, vec3(1.0), 0.35) * sp * 0.05, me = rDo * rMe * st * (0.42 + 0.60 * g) + mix(rDo, vec3(1.0), 0.45) * sp * 0.05, re = rDo * (0.30 + 0.70 * smoothstep(0.05, 0.95, E)) * (0.88 + 0.08 * g) * mix(1.0, vRk.a > 6.5 ? 0.42 + 0.74 * rMe : 0.81 + 0.25 * rMe, vMal.x) + (vRk.a > 6.5 ? mix(rDo, vec3(1.0), 0.4) * (sh * 0.04 + sp * 0.010) : vec3(0.0)); // düz renk · metal · görselden gelen doku (gölgesi içinde boyalı)
    float ci = step(7.5, vRk.a), cm = step(0.6, vMal.x), ny = normal.y; float kl = 0.62 + 0.38 * g * st, yu = smoothstep(-0.55, 0.95, ny); vec3 vv = normalize(vViewPosition), r2 = reflect(-vv, normal); float kz = 1.0 - abs(dot(normal, vv)), b1 = smoothstep(0.58, 0.70, r2.y) * smoothstep(0.92, 0.80, r2.y), b2 = smoothstep(0.06, 0.16, r2.y) * smoothstep(0.36, 0.22, r2.y);
    vec3 bo = rDo * vec3(0.94, 0.94, 0.98) * kl * (0.43 + 0.37 * yu * yu + 0.10 * yu) + mix(rDo, vec3(1.0), 0.40) * (0.19 * b1 + 0.13 * b2 + 0.12 * kz * kz * yu + sh * 0.10 + min(sp, 2.0) * 0.04), mt = rDo * kl * (0.24 + 0.95 * smoothstep(0.42, 1.55, rMe) * smoothstep(-0.9, 0.4, ny) + 0.40 * b2) + mix(rDo, vec3(1.0, 0.92, 0.88), 0.62) * (0.75 * b1 + 0.30 * b2 + min(sp, 2.0) * 0.08); bo = mix(bo, mt, cm); // cila: gökyüzü ve ufuk çizgisi yansır; metal parça canlı yansır
    outgoingLight = rTers(mix(mix(mix(ma, me, vMal.x), re, vDo), bo, ci) * (1.0 + rTel * 0.0) + totalEmissiveRadiance); }
#include <opaque_fragment>`); };
  if (tur === 'kanat') m.defines = { ...m.defines, RP_KANAT: '' }; if (tur === 'silah') m.defines = { ...m.defines, RP_SILAH: '' }; if (tur === 'arac') m.defines = { ...m.defines, RP_ARAC: '' }; m.customProgramCacheKey = () => 'rp9' + (tur === 'kanat' ? 'k' : tur === 'silah' ? 's' : tur === 'arac' ? 'a' : ''); if (!o.taze) MAL.set(k, m); return m; }
