// SON CEPHE – destansı kıyafetler (firavun, üç mumya, kapüşonlu takım). Karakterin kendi iskeletine takılan ayrı bir giysi ağıdır:
// giyilince eski kıyafetin ağı çizilmez, bütün hareketler (silah tutuşu, çömelme, sürünme, araç, paraşüt) aynı kemiklerden gelir.
// Dosyalar: img/kostum/<ad>.bin (uv, ağırlık, 4 ayrıntı düzeyi) · <ad>_<Karakter>.bin (o karaktere oturtulmuş köşeler) · <ad>_r.webp (renk; alfa = parıltı) · <ad>_n.webp (kabartma; mavi = metal).
// Üretim: v51/kostum/*.py (temel gövde MakeHuman, CC0; desenler ve parçalar kendi yapımımız) · Firavun: v51/firavun/*.py (bu oyun için üretilen model, oyun iskeletine oturtulur).
import * as THREE from './lib/three.module.js';
import { ZAMAN } from './desen.js';
import { lodVer, RIMZ } from './karlod.js';
// kask: 1 = kask görünür (sargının üstüne oturur), 0 = başlık/kapüşon kaskın yerini alır. İsabet ve koruma kuralı değişmez, yalnız görünüştür.
// ruf pürüz · met metal gücü (dokunun mavi kanalıyla çarpılır) · isi parıltı gücü · nab parıltının nefes alması
export const KOSTUM = {
  firavun: { ad: 'Firavun Zırhı', dosya: 'firavun', kask: 0, ruf: .58, met: .40, isi: 1.5, nab: .25, sal: 1 },
  mumya_mavi: { ad: 'Mavi Mumya', dosya: 'mumya_mavi', kask: 1, ruf: .66, met: 0, isi: .95, nab: .35 },
  mumya_sari: { ad: 'Sarı Mumya', dosya: 'mumya_sari', kask: 1, ruf: .74, met: 0, isi: 0, nab: 0 },
  mumya_beyaz: { ad: 'Beyaz Mumya', dosya: 'mumya_beyaz', kask: 1, ruf: .9, met: 0, isi: 0, nab: 0 },
  kopekbaligi: { ad: 'Köpekbalığı Takımı', dosya: 'kopekbaligi', kask: 0, ruf: .86, met: .55, isi: 0, nab: 0 },
};
export const kostumMu = id => typeof id === 'string' && Object.hasOwn(KOSTUM, id);
const ORT = new Map(), KAR = new Map(), BAGLI = new Set(); // ortak veri · karakter ağı · şu an takılı ağlar
let RIMK = { value: 0 }, kucuk = () => false;
export function kostumKur(C) { RIMK = C.rimk || RIMK; kucuk = C.kucuk || kucuk; }

async function bin(yol) { const r = await fetch('img/kostum/' + yol + '.bin'); if (!r.ok) throw Error('kıyafet ' + yol); const b = await r.arrayBuffer(), n = new DataView(b).getUint32(0, true), h = JSON.parse(new TextDecoder().decode(new Uint8Array(b, 4, n))), T = { f4: Float32Array, u2: Uint16Array, u1: Uint8Array, i1: Int8Array }, o0 = 4 + n;
  for (const [k, t, w, o, m] of h.p) h[k] = new T[t](b.slice(o0 + o, o0 + o + m * w * T[t].BYTES_PER_ELEMENT)); return h; }
// düşük grafikte doku yarıya iner (bellek dörtte bir)
async function doku(yol, renk) { const r = await fetch('img/kostum/' + yol + '.webp'); if (!r.ok) throw Error('kıyafet dokusu ' + yol); const b = await r.blob(), o = { premultiplyAlpha: 'none', colorSpaceConversion: 'none' }; let im = await createImageBitmap(b, o);
  if (kucuk()) { const k = await createImageBitmap(b, { ...o, resizeWidth: im.width >> 1, resizeHeight: im.height >> 1, resizeQuality: 'high' }); im.close(); im = k; }
  const t = new THREE.Texture(im); t.flipY = false; if (renk) t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4; t.generateMipmaps = true; t.minFilter = THREE.LinearMipmapLinearFilter; t.needsUpdate = true; t.addEventListener('dispose', () => im.close?.()); return t; }
// Kumaş (etek, ön panel, kuyruklar, baş sarkıtları): kemiklerle taşındıktan sonra yerçekimi, hareketin rüzgârı ve bacak/zemin teması burada eklenir.
// sal: x esneklik · y askıya uzaklık (0..0.8 boy) · z bacak teması · w araçta toplanma. uBac: iki bacağın kalça-diz-bilek yerleri (w: kalınlık).
const KVS = `
attribute vec4 sal; uniform float uKz; uniform vec4 uBac[6]; uniform vec3 uAsa; uniform vec3 uRz; uniform vec4 uKu; // uKu: x araçta toplama · y zemin · z çırpınma · w kumaş açık
vec3 bacakUstu(vec3 p, vec3 o, vec4 A, vec4 B) { vec3 ab = B.xyz - A.xyz; float L = max(dot(ab, ab), 1e-6), t = clamp(dot(p - A.xyz, ab) / L, 0.0, 1.0), r = mix(A.w, B.w, t); vec3 a = ab / sqrt(L), q = p - A.xyz - ab * t, ob = o - a * dot(o, a); float n = length(ob); if (n < 0.2) return p; ob /= n;
  float h = dot(q, ob), lat = sqrt(max(dot(q, q) - h * h, 0.0)), nd = sqrt(max(r * r - lat * lat, 0.0)); if (h >= nd) return p; return p + ob * (nd - h) * (1.0 - smoothstep(r * 0.85, r * 1.9, lat)) * smoothstep(0.2, 0.45, n); }
`, VS = `
  if (sal.x > 0.004 && uKu.w > 0.5) { mat3 sm = mat3(skinMatrix); float kl = sal.y * 0.8, es = sal.x; vec3 a0 = normalize(sm * vec3(0.0, -1.0, 0.0)), o = normalize(sm * vec3(position.x, 0.0, position.z - 0.012));
    vec3 yn = normalize(a0 * (1.0 - es * 0.8) + (uAsa + uRz) * es * 0.8 + a0 * 0.02); transformed += (yn - a0) * kl; transformed -= yn * kl * sal.w * uKu.x;
    float f = uKz * 2.1 + position.y * 11.0 + sign(position.x) * 0.7; transformed += (o * sin(f) + normalize(sm * vec3(1.0, 0.0, 0.0)) * sin(f * 0.77 + 1.3) * 0.7) * es * kl * uKu.z;
    if (sal.z > 0.02 && position.z > 0.03) { vec3 X = normalize(sm * vec3(1.0, 0.0, 0.0)), F = normalize(sm * vec3(0.0, 0.0, 1.0)), pc = transformed - X * position.x; float it = 0.0; // ön panel: satır bütün olarak öne itilir (yüzey yırtılıp uzamaz)
      for (int k = 0; k < 3; k++) { vec3 q0 = pc + X * (float(k) - 1.0) * 0.040, q = q0; for (int i = 0; i < 6; i += 3) { q = bacakUstu(q, F, uBac[i], uBac[i + 1]); q = bacakUstu(q, F, uBac[i + 1], uBac[i + 2]); } it = max(it, dot(q - q0, F)); } transformed += F * it * sal.z; }
    else if (sal.z > 0.02) { vec3 p0 = transformed; for (int i = 0; i < 6; i += 3) { transformed = bacakUstu(transformed, o, uBac[i], uBac[i + 1]); transformed = bacakUstu(transformed, o, uBac[i + 1], uBac[i + 2]); } transformed = mix(p0, transformed, sal.z); }
    float yk = -dot(transformed, uAsa) - uKu.y; if (yk < 0.0) transformed += uAsa * yk; }
`;
const BOSV = () => Array.from({ length: 6 }, () => new THREE.Vector4(0, -9, 0, .01));
function malzeme(K, r, n) { const m = new THREE.MeshStandardMaterial({ map: r, normalMap: n, roughness: K.ruf, metalness: 1, envMapIntensity: K.met ? 1.15 : .6 }); m.name = 'Kostum_' + K.dosya; m._rim = 1; const U = m.userData.U = { uIs: { value: new THREE.Vector4() } }; if (K.sal) Object.assign(U, { uBac: { value: BOSV() }, uAsa: { value: new THREE.Vector3(0, -1, 0) }, uRz: { value: new THREE.Vector3() }, uKu: { value: new THREE.Vector4(0, -9, .02, 0) } }); if (K.sal) m.defines = { ...m.defines, KSAL: '' };
  m.onBeforeCompile = s => { Object.assign(s.uniforms, U, { uKz: ZAMAN, rimK: RIMK, rimZ: RIMZ, uKi: { value: new THREE.Vector3(K.isi, K.nab, K.met) } });
    s.vertexShader = 'varying float vKy;\n' + (K.sal ? KVS : '') + s.vertexShader.replace('#include <skinning_vertex>', '#include <skinning_vertex>\nvKy = position.y;\n' + (K.sal ? VS : ''));
    s.fragmentShader = 'varying float vKy; uniform vec4 uIs; uniform float uKz; uniform float rimK, rimZ; uniform vec3 uKi; float kPar; float kMet;\n' + s.fragmentShader.replace('#include <map_fragment>', `#include <map_fragment>
      kPar = clamp((1.0 - sampledDiffuseColor.a) / 0.7, 0.0, 1.0); diffuseColor.a = opacity; kMet = texture2D(normalMap, vNormalMapUv).b;`)
      .replace('#include <roughnessmap_fragment>', 'float roughnessFactor = mix(roughness, 0.27, kMet);').replace('#include <metalnessmap_fragment>', 'float metalnessFactor = uKi.z * kMet;')
      .replace('#include <normal_fragment_maps>', 'vec3 mapN = vec3(texture2D(normalMap, vNormalMapUv).xy * 2.0 - 1.0, 0.0); mapN.z = sqrt(max(0.06, 1.0 - dot(mapN.xy, mapN.xy))); normal = normalize(tbn * mapN);')
      .replace('#include <emissivemap_fragment>', `{ normal = normalize(mix(normal, normalize(vNormal) * faceDirection, smoothstep(10.0, 32.0, vViewPosition.z * rimZ))); float rr = 1.0 - clamp(abs(dot(normal, normalize(vViewPosition))), 0.0, 1.0), uz = smoothstep(6.0, 55.0, vViewPosition.z * rimZ); // oyundaki öteki karakterlerle aynı taban ve kenar ışığı
        totalEmissiveRadiance += rimK * (diffuseColor.rgb * (0.26 + 0.34 * uz) + vec3(0.010 + 0.016 * uz)) + vec3(1.0, 0.89, 0.73) * (rimK * 0.12 * (1.0 + 2.2 * uz)) * pow(rr, 3.0 - 0.9 * uz);
        totalEmissiveRadiance += diffuseColor.rgb * kPar * uKi.x * (1.0 + uKi.y * sin(uKz * 1.9 + vNormalMapUv.y * 14.0));
        if (uIs.y > 0.001) { float al = kMet * smoothstep(0.06, 0.26, diffuseColor.r - diffuseColor.b), d = (vKy - uIs.x) / 0.075; // gösteri: altın çizgiler aşağıdan yukarı parlar
          totalEmissiveRadiance += uIs.y * (vec3(1.0, 0.58, 0.13) * al * 1.7 * exp(-d * d) + diffuseColor.rgb * vec3(1.0, 0.72, 0.28) * al * 0.55 * smoothstep(0.4, -1.2, d) + vec3(1.0, 0.60, 0.16) * 0.06 * exp(-d * d)); } }`); };
  if (K.sal) { const on = m.onBeforeCompile; m.onBeforeCompile = s => { on(s); // güçlü ışıkta altın, mavi ve siyah beyaza yanmasın: beyaz parıltı kısılır, parlaklık renk tonu korunarak sınırlanır; maçta yakında karşıtlık artar (uzakta değil: orada seçilmesi önemli)
    s.fragmentShader = s.fragmentShader.replace('#include <lights_fragment_end>', '#include <lights_fragment_end>\n reflectedLight.directSpecular *= mix(vec3(0.22), clamp(diffuseColor.rgb * 1.5, 0.0, 1.0), 0.75 * kMet + 0.15);')
      .replace('#include <opaque_fragment>', '{ float ep = max(outgoingLight.r, max(outgoingLight.g, outgoingLight.b)); if (ep > 0.42) outgoingLight *= (0.42 + (ep - 0.42) / (1.0 + (ep - 0.42) * 1.35)) / ep; float yk = rimK * (1.0 - smoothstep(9.0, 45.0, vViewPosition.z)); outgoingLight = mix(outgoingLight, pow(max(outgoingLight, vec3(0.0)), vec3(1.55)) * 0.92, yk); }\n#include <opaque_fragment>'); }; }
  m.customProgramCacheKey = () => 'kos50' + (K.sal ? 's' : ''); return m; }

function ortak(id) { let e = ORT.get(id); if (e) return e.p; const K = KOSTUM[id]; e = { d: null, p: null }; ORT.set(id, e);
  e.p = Promise.all([bin(K.dosya), doku(K.dosya + '_r', true), doku(K.dosya + '_n', false)]).then(([h, r, n]) => { if (ORT.get(id) !== e) { r.dispose(); n.dispose(); throw Error('bırakıldı'); } h.m = malzeme(K, r, n); h.r = r; h.nm = n; e.d = h; return h; }, x => { if (ORT.get(id) === e) ORT.delete(id); throw x; }); return e.p; }
function kemikDizini(h, iskelet) { const B = new Map(iskelet.bones.map((b, i) => [b.name, i])), Y = h.k.map(n => B.get(n) ?? 0), a = new Uint8Array(h.ki.length); for (let i = 0; i < a.length; i++) a[i] = Y[h.ki[i]]; return a; }
async function ag(id, kar, iskelet) { const k = id + '|' + kar; let e = KAR.get(k); if (e) return e.p; e = { g: null, p: null }; KAR.set(k, e);
  e.p = Promise.all([ortak(id), bin(KOSTUM[id].dosya + '_' + kar)]).then(([h, q]) => { if (KAR.get(k) !== e) throw Error('bırakıldı'); const n = h.n, P = new Float32Array(n * 3), g = new THREE.BufferGeometry(); for (let i = 0; i < n; i++) for (let c = 0; c < 3; c++) P[i * 3 + c] = q.lo[c] + q.p[i * 3 + c] / 65535 * q.en[c];
    g.setAttribute('position', new THREE.BufferAttribute(P, 3)); g.setAttribute('normal', new THREE.BufferAttribute(q.n, 4, true)); g.setAttribute('uv', new THREE.BufferAttribute(h.uv, 2, true)); g.setAttribute('skinIndex', new THREE.BufferAttribute(kemikDizini(h, iskelet), 4)); g.setAttribute('skinWeight', new THREE.BufferAttribute(h.ka, 4, true)); if (h.sal) g.setAttribute('sal', new THREE.BufferAttribute(h.sal, h.sal.length / n, true));
    g.setIndex(new THREE.BufferAttribute(h.i0, 1)); g.computeBoundingSphere(); g.computeBoundingBox(); lodVer(g, [1, 2, 3].map(i => new THREE.BufferAttribute(h['i' + i], 1))); g.userData.kostum = id; return e.g = g; }).catch(x => { if (KAR.get(k) === e) KAR.delete(k); throw x; }); return e.p; }
// birinci şahıs: yalnız ön kol ve el üçgenleri (buildArms ile aynı kural)
const KOL = /^(Left|Right)_(LowerArm|Hand|Thumb|Index|Middle|Ring|Pinky)/;
function kolAyir(g, B) { const si = g.attributes.skinIndex, sw = g.attributes.skinWeight, ok = B.map(b => KOL.test(b.name)), n = si.count, v = new Uint8Array(n), ix = g.index, out = []; for (let i = 0; i < n; i++) { let t = 0; for (let k = 0; k < 4; k++) if (ok[si.getComponent(i, k)]) t += sw.getComponent(i, k); v[i] = t > .5 ? 1 : 0; }
  for (let i = 0; i < ix.count; i += 3) { const a = ix.getX(i), b = ix.getX(i + 1), c = ix.getX(i + 2); if (v[a] && v[b] && v[c]) out.push(a, b, c); } const y = new THREE.BufferGeometry(); for (const k in g.attributes) y.setAttribute(k, g.attributes[k]); y.setIndex(out); y.userData.kol = 1; return y; }

// ---- kumaş: her karede bacak yerleri, yerçekimi yönü ve hareketin rüzgârı (yaylı gecikme) malzemeye yazılır. Çizilmeyen karakter hesap yapmaz.
const _v = new THREE.Vector3(), _w = new THREE.Vector3(), _iM = new THREE.Matrix4(), _n3 = new THREE.Matrix3();
function kumasKur(rig, o, bac = [.082, .066, .050]) { const B = rig.bones || Object.fromEntries(o.skeleton?.bones.map(b => [b.name, b]) || []), U = o.material.userData.U, UC = ['Left_UpperLeg', 'Left_LowerLeg', 'Left_Foot', 'Right_UpperLeg', 'Right_LowerLeg', 'Right_Foot'], son = new THREE.Vector3(), hiz = new THREE.Vector3(), ruz = new THREE.Vector3(), rv = new THREE.Vector3(); let t0 = 0, ilk = true;
  o.onBeforeRender = () => { const t = performance.now(); if (t - t0 < 3 || !B.Hips) return; const dt = Math.min(.05, (t - t0) / 1000); t0 = t; _iM.copy(o.matrixWorld).invert(); const arac = /^(Vehicle|Seat_)/.test(rig.curName || ''), yuz = /^Swim/.test(rig.curName || '');
    for (let i = 0; i < 6; i++) { const b = B[UC[i]]; if (!b) continue; _v.setFromMatrixPosition(b.matrixWorld).applyMatrix4(_iM); U.uBac.value[i].set(_v.x, _v.y, _v.z, bac[i % 3]); }
    _v.setFromMatrixPosition(B.Hips.matrixWorld); if (ilk || _v.distanceToSquared(son) > 9) { son.copy(_v); hiz.set(0, 0, 0); ruz.set(0, 0, 0); rv.set(0, 0, 0); ilk = false; } _w.copy(_v).sub(son).divideScalar(dt); son.copy(_v); hiz.lerp(_w, 1 - Math.exp(-dt * 14));
    // hedef: hava direnci (hızla artar, doyar); yay-sönüm salınımı verir
    const h = hiz.length(), k = arac ? 0 : -(yuz ? .55 : .17) / (1 + h * .10); _w.copy(hiz).multiplyScalar(k); for (let i = 0; i < 2; i++) { rv.addScaledVector(_v.copy(_w).sub(ruz), 90 * dt / 2).multiplyScalar(Math.exp(-dt * 4)); ruz.addScaledVector(rv, dt / 2); } ruz.clampLength(0, 1.9);
    _n3.setFromMatrix4(_iM); U.uAsa.value.set(0, -1, 0).applyMatrix3(_n3).normalize(); const m = U.uAsa.value, bo = _v.copy(ruz).length(); U.uRz.value.copy(ruz).applyMatrix3(_n3).setLength(bo || 1e-6); if (yuz) U.uRz.value.addScaledVector(m, -.7); // suda kumaş batmaz
    _v.setFromMatrixPosition(rig.root.matrixWorld).applyMatrix4(_iM); U.uKu.value.set(arac ? 1 : 0, arac ? -9 : -_v.dot(m) + .006, .02 + Math.min(.07, h * .009), 1); }; }
// ---- Firavun Selamı: altın ışık zırhta aşağıdan yukarı çıkar, ayak altında güneş halkası döner, kum taneleri yükselir (klip zamanından okunur; ağda ek veri yok)
export const SELAM_K = 'Firavun_Selami'; let GUN = null;
function gunKur() { if (GUN) return GUN; const c = document.createElement('canvas'); c.width = c.height = 512; const x = c.getContext('2d'); x.translate(256, 256); const g = x.createRadialGradient(0, 0, 20, 0, 0, 250); g.addColorStop(0, 'rgba(255,214,120,.55)'); g.addColorStop(.45, 'rgba(255,170,50,.16)'); g.addColorStop(1, 'rgba(255,150,30,0)'); x.fillStyle = g; x.fillRect(-256, -256, 512, 512); x.strokeStyle = x.fillStyle = 'rgba(255,205,105,.95)'; x.lineWidth = 7; for (const r of [84, 150, 216]) { x.lineWidth = r === 150 ? 9 : 4; x.beginPath(); x.arc(0, 0, r, 0, 7); x.stroke(); }
  for (let i = 0; i < 24; i++) { x.save(); x.rotate(i * Math.PI / 12); x.beginPath(); if (i % 2) { x.moveTo(-5, 160); x.lineTo(5, 160); x.lineTo(0, 208); } else { x.moveTo(-11, 92); x.lineTo(11, 92); x.lineTo(0, 143); } x.closePath(); x.fill(); x.restore(); } for (let i = 0; i < 36; i++) { x.save(); x.rotate(i * Math.PI / 18 + .05); x.fillRect(-2, 222, 4, i % 3 ? 9 : 18); x.restore(); }
  const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; const n = 90, P = new Float32Array(n * 3), S = new Float32Array(n * 3); for (let i = 0; i < n; i++) { S[i * 3] = Math.random() * 6.283; S[i * 3 + 1] = Math.random(); S[i * 3 + 2] = Math.random(); } const pg = new THREE.BufferGeometry(); pg.setAttribute('position', new THREE.BufferAttribute(P, 3)); pg.setAttribute('s', new THREE.BufferAttribute(S, 3)); pg.boundingSphere = new THREE.Sphere(new THREE.Vector3(0, 1, 0), 2);
  return GUN = { t, pg, hg: new THREE.PlaneGeometry(1.9, 1.9).rotateX(-Math.PI / 2) }; }
function gunesKaldir(rig) { const g = rig.gunes; if (!g) return; g.parent?.remove(g); for (const c of g.children) c.material.dispose(); rig.gunes = null; }
export function kostumKare(rig) { const o = rig.kosM; if (!o) return; const U = o.material.userData.U?.uIs?.value, ac = rig.curName === SELAM_K && o.userData.kostum === 'firavun' && rig.cur?.isRunning?.() !== undefined && rig.cur.time < rig.clips[SELAM_K].duration - .02; if (!ac) { if (U && U.y) U.y = 0; if (rig.gunes) gunesKaldir(rig); return; } if (!U || !o.userData.oz) return;
  const t = rig.cur.time, T = rig.clips[SELAM_K].duration, s = (a, b, x) => { x = Math.min(1, Math.max(0, (x - a) / (b - a))); return x * x * (3 - 2 * x); }, g = s(.15, .5, t) * (1 - s(T - .55, T - .05, t)); U.set(-.08 + 1.35 * s(.25, 1.75, t), g, t, 0);
  let k = rig.gunes; if (!k) { const G = gunKur(); k = rig.gunes = new THREE.Group(); const a = new THREE.Mesh(G.hg, new THREE.MeshBasicMaterial({ map: G.t, transparent: true, depthWrite: false, blending: THREE.AdditiveBlending, toneMapped: false, side: THREE.DoubleSide, polygonOffset: true, polygonOffsetFactor: -2 })); a.position.y = .035; a.renderOrder = 3;
    const p = new THREE.Points(G.pg, new THREE.ShaderMaterial({ transparent: true, depthWrite: false, blending: THREE.AdditiveBlending, uniforms: { uT: { value: 0 }, uA: { value: 0 }, uP: { value: innerHeight * Math.min(2, devicePixelRatio || 1) } }, vertexShader: 'attribute vec3 s; uniform float uT; uniform float uP; varying float vA; void main() { float o = fract(s.y + uT * (0.28 + 0.22 * s.z)), r = 0.46 + 0.30 * s.z - 0.12 * o, a = s.x + uT * (1.5 + s.z) + o * 2.4; vec4 m = modelViewMatrix * vec4(cos(a) * r, 0.04 + o * o * 2.0, sin(a) * r, 1.0); vA = sin(o * 3.14159); gl_Position = projectionMatrix * m; gl_PointSize = clamp(uP * (0.008 + 0.012 * s.y) / -m.z, 1.0, 22.0); }', fragmentShader: 'uniform float uA; varying float vA; void main() { float d = length(gl_PointCoord - 0.5); gl_FragColor = vec4(vec3(1.0, 0.76, 0.32) * smoothstep(0.5, 0.05, d) * vA * uA, 1.0); gl_FragColor.rgb = stilEk(gl_FragColor.rgb); }' })); p.renderOrder = 4; k.add(a, p); rig.root.add(k); }
  k.children[0].rotation.y = t * 1.15; k.children[0].scale.setScalar(.35 + .65 * s(.1, .7, t)); k.children[0].material.opacity = g * .9; k.children[1].material.uniforms.uT.value = t; k.children[1].material.uniforms.uA.value = g; }
const govdeler = rig => { if (rig.kosG) return rig.kosG; const L = []; rig.model.traverse(o => { if (o.isSkinnedMesh && !o.userData.kostum) L.push(o); }); return rig.kosG = L; };
const etekMi = q => /^Etek/.test(q.name);
function cikar(rig) { const o = rig.kosM; if (!o) return; o.parent?.remove(o); BAGLI.delete(o); if (o.userData.oz) o.material.dispose(); gunesKaldir(rig); if (o.geometry.userData.kol) { for (const k of Object.keys(o.geometry.attributes)) o.geometry.deleteAttribute(k); o.geometry.dispose(); } rig.kosM = null; for (const q of govdeler(rig)) if (q.userData.kosGiz) { q.userData.kosGiz = 0; q.visible = etekMi(q) ? !!rig.etekAcik : true; } rig.lodT = 0; }
// eski kıyafetin ağları gizlenir; eteğin istenen durumu saklanır, kıyafet çıkınca geri gelir
function gizle(rig) { for (const q of govdeler(rig)) { if (etekMi(q) && (q.visible || !q.userData.kosGiz)) rig.etekAcik = q.visible; q.userData.kosGiz = 1; q.visible = false; } }
// rig'e kıyafeti giydirir; id boşsa eski kıyafete döner. Dosya inene kadar karakter eski kıyafetiyle görünür.
export function kostumGiy(rig, id = '', kol = false) { if (!rig?.model) return; id = kostumMu(id) ? id : ''; if ((rig.kosId || '') === id) { if (rig.kosM) gizle(rig); return; } rig.kosId = id; if (!id) return cikar(rig);
  const A = govdeler(rig)[0]; if (!A) return; ag(id, rig.kar, A.skeleton).then(g => { if (rig.kosId !== id) return; cikar(rig); const o = new THREE.SkinnedMesh(kol ? kolAyir(g, A.skeleton.bones) : g, ORT.get(id).d.m); o.name = 'Kostum'; o.userData.kostum = id; o.castShadow = !kol && A.castShadow; o.receiveShadow = !kol; o.frustumCulled = false; o.position.copy(A.position); o.quaternion.copy(A.quaternion); o.scale.copy(A.scale);
    if (KOSTUM[id].sal && !kol) { const d = ORT.get(id).d; o.material = malzeme(KOSTUM[id], d.r, d.nm); o.userData.oz = 1; kumasKur(rig, o, d.bac); }
    A.parent.add(o); o.bind(A.skeleton, A.bindMatrix); o.updateMatrixWorld(true); rig.kosM = o; BAGLI.add(o); gizle(rig); rig.lodT = 0; }).catch(e => { if (rig.kosId === id) rig.kosId = undefined; /* sonraki giydirmede yeniden denenir */ if (!/bırakıldı/.test(e?.message)) console.warn('kıyafet açılamadı', e?.message); }); }
// hazır ağ takar (uniforma55.js): geo(iskelet) → geometri; malzeme paylaşılır
export function kostumAgi(rig, id, geo, mat, kol = false) { const A = rig?.model && govdeler(rig)[0]; if (!A) return null; const g = geo(A.skeleton); cikar(rig); rig.kosId = id; const o = new THREE.SkinnedMesh(kol ? kolAyir(g, A.skeleton.bones) : g, mat); o.name = 'Kostum'; o.userData.kostum = id; o.castShadow = !kol; o.receiveShadow = !kol; o.frustumCulled = false; o.position.copy(A.position); o.quaternion.copy(A.quaternion); o.scale.copy(A.scale); A.parent.add(o); o.bind(A.skeleton, A.bindMatrix); o.updateMatrixWorld(true); rig.kosM = o; BAGLI.add(o); gizle(rig); rig.lodT = 0; return o; }
// sahnede kullanılmayan kıyafetin ağı ve dokusu bellekten silinir (maç/lobi geçişinde çağrılır)
export function kostumTemizle(koru = []) { const can = new Set(koru.filter(kostumMu)); for (const o of [...BAGLI]) { let k = o; while (k.parent) k = k.parent; if (k.isScene) can.add(o.userData.kostum); else BAGLI.delete(o); }
  for (const [k, e] of [...KAR]) if (!can.has(k.split('|')[0])) { KAR.delete(k); e.g?.dispose(); } for (const [id, e] of [...ORT]) if (!can.has(id)) { ORT.delete(id); if (e.d) { e.d.r.dispose(); e.d.nm.dispose(); e.d.m.dispose(); } } }
export const kostumDurum = () => ({ ort: [...ORT.keys()], kar: [...KAR.keys()], bagli: BAGLI.size });
