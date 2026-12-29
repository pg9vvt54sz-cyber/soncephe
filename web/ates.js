// SON CEPHE – ateş görüntüsü: namludan çıkan yönlü alev ve uçan mermi izi. Yuvarlak ışık topu yoktur: alev namlu doğrultusunda uzar, mermi parlak çizgi olarak hedefe gider,
// arkasında kısa süre sönen ince iz bırakır. Sahne başına iki çizim çağrısı; ateş yokken hiç çizilmez, atışta yeni nesne oluşmaz.
import * as THREE from './lib/three.module.js';
const ALEV = 20, IZ = 40, SURE = .062, HIZ = 520, KUYRUK = .10;
const AV = `attribute float aK; attribute vec4 iP; attribute vec4 iD; attribute vec2 iS; uniform float uT; varying vec2 vU; varying float vK; varying float vY; varying float vS; varying float vG;
void main(){ vG = 1.; float t = (uT - iP.w) / ${SURE.toFixed(3)}; vK = aK; vS = iS.x; vY = t; vU = uv; if (t < 0. || t >= 1.) { gl_Position = vec4(2., 2., 2., 1.); return; }
  vec3 d = iD.xyz, y = abs(d.y) > .95 ? vec3(1., 0., 0.) : vec3(0., 1., 0.), a = normalize(cross(d, y)), b = cross(a, d); float r = iS.x * 6.2832, k = iD.w, ac = .72 + .5 * sqrt(t);
  if (aK < 1.5) { float q = r + aK * 1.5708; vec3 n = a * cos(q) + b * sin(q); vG = abs(dot(normalize(cross(d, n)), normalize(cameraPosition - iP.xyz))); vG = smoothstep(.12, .8, vG); vec3 p = iP.xyz + d * (uv.y * .52 * k * ac * iS.y - .015) + n * position.x * .20 * k; gl_Position = projectionMatrix * viewMatrix * vec4(p, 1.); return; }
  vec4 m = viewMatrix * vec4(iP.xyz + d * .05 * k, 1.); float c = cos(r), s = sin(r); m.xy += mat2(c, s, -s, c) * position.xy * .30 * k * ac; gl_Position = projectionMatrix * m; }`;
const AF = `precision highp float; varying vec2 vU; varying float vK; varying float vY; varying float vS; varying float vG;
float gur(vec2 p){ return fract(sin(dot(floor(p), vec2(12.99, 78.23))) * 43758.5); } float yum(vec2 p){ vec2 f = fract(p); f = f * f * (3. - 2. * f); return mix(mix(gur(p), gur(p + vec2(1., 0.)), f.x), mix(gur(p + vec2(0., 1.)), gur(p + 1.), f.x), f.y); }
void main(){ float a, isi; if (vK < 1.5) { float y = vU.y, x = abs(vU.x * 2. - 1.), n = yum(vec2(vU.x * 5. + vS * 40., y * 7. - vS * 23.)); float g = mix(.20, .62, smoothstep(0., .28, y)) * (1. - smoothstep(.30, 1., y)) + .03; float e = x / max(.02, g * (.62 + .75 * n)); a = smoothstep(1., .25, e) * smoothstep(1., .55, y + n * .22) * smoothstep(0., .04, y); isi = (1. - e * .7) * (1. - y * 1.05) + .08; }
  else { vec2 q = vU * 2. - 1.; float r = length(q), k = atan(q.y, q.x), n = yum(vec2(k * 2.6 + vS * 31., vS * 17.)); float u = .26 + .62 * pow(abs(cos(k * 2.5 + vS * 9.)), 7.) * (.45 + .8 * n); a = smoothstep(u, u * .25, r) * .9; isi = 1. - r * 1.5; }
  a *= (1. - vY * vY * .8) * vG; if (a < .01) discard; vec3 c = mix(vec3(.62, .10, .01), vec3(1., .36, .04), smoothstep(-.1, .4, isi)); c = mix(c, vec3(1., .68, .26), smoothstep(.35, .72, isi)); c = mix(c, vec3(1., .93, .72), smoothstep(.72, 1., isi)); if (vS > 1.5) { c = mix(vec3(.55, .05, .30), vec3(1., .20, .58), smoothstep(-.1, .4, isi)); c = mix(c, vec3(1., .52, .80), smoothstep(.35, .72, isi)); c = mix(c, vec3(1., .90, .97), smoothstep(.72, 1., isi)); } /* kelebekli silah: pembe alev */ gl_FragColor = vec4(c, a);
#include <colorspace_fragment>
  gl_FragColor.rgb = stilEk(gl_FragColor.rgb);
  gl_FragColor = vec4(gl_FragColor.rgb * a, a * .62);
}`;
const IV = `attribute vec4 iA; attribute vec4 iB; attribute vec3 iC; uniform float uT; varying float vX; varying float vM; varying float vL; varying float vT; varying vec3 vC;
void main(){ float t = uT - iA.w, L = iB.w; vT = t; vL = L; vC = iC; vX = position.x * 2.; if (t < 0. || t > L / ${HIZ.toFixed(1)} + ${KUYRUK.toFixed(2)}) { gl_Position = vec4(2., 2., 2., 1.); return; }
  vec3 p = mix(iA.xyz, iB.xyz, uv.y), d = normalize(iB.xyz - iA.xyz), g = p - cameraPosition; float u = length(g); vec3 s = cross(d, g); float sl = length(s); s = sl > 1e-4 ? s / sl : vec3(0.); vM = uv.y * L; p += s * position.x * 2. * clamp(u * .0021, .012, .16); gl_Position = projectionMatrix * viewMatrix * vec4(p, 1.); }`;
const IF = `precision highp float; varying float vX; varying float vM; varying float vL; varying float vT; varying vec3 vC;
void main(){ float h = vT * ${HIZ.toFixed(1)}, b = min(11., vL * .5), g = h - vM; if (g < 0.) discard; float k = 1. - abs(vX), o = h > vL ? max(0., 1. - (h - vL) / b) : 1.; float m = smoothstep(b, 0., g) * o; float iz = .34 * k * max(0., 1. - g / (${(HIZ * KUYRUK).toFixed(1)})) * smoothstep(0., 2., vM);
  float a = m * pow(k, .8) + iz; if (a < .008) discard; vec3 c = mix(vC, vec3(1., .97, .88), smoothstep(.45, 1., k) * m * .85); gl_FragColor = vec4(mix(vec3(.86, .84, .80), c, clamp(m * 1.6, 0., 1.)), min(1., a));
#include <colorspace_fragment>
  gl_FragColor.rgb = stilEk(gl_FragColor.rgb);
}`;
const kopya = (g, k, s) => { const a = new THREE.InstancedBufferAttribute(new Float32Array(k * s), s); a.setUsage(THREE.DynamicDrawUsage); return a; };
export function atesKur(scene, izli = true) {
  const uT = { value: 1 }; let bitA = 0, bitI = 0, ya = 0, yi = 0; const c = new THREE.Color();
  const P = [], U = [], K = [], X = []; for (let i = 0; i < 3; i++) { P.push(-.5, -.5, 0, .5, -.5, 0, .5, .5, 0, -.5, .5, 0); U.push(0, 0, 1, 0, 1, 1, 0, 1); K.push(i, i, i, i); X.push(i * 4, i * 4 + 1, i * 4 + 2, i * 4, i * 4 + 2, i * 4 + 3); }
  const kur = (n, vs, fs, A, add) => { const g = new THREE.InstancedBufferGeometry(); const q = add ? 3 : 1; g.setAttribute('position', new THREE.Float32BufferAttribute(P.slice(0, q * 12), 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(U.slice(0, q * 8), 2)); if (add) g.setAttribute('aK', new THREE.Float32BufferAttribute(K, 1)); g.setIndex(X.slice(0, q * 6)); for (const [ad, s] of A) g.setAttribute(ad, kopya(g, n, s)); g.instanceCount = n;
    const o = new THREE.Mesh(g, new THREE.ShaderMaterial({ uniforms: { uT }, vertexShader: vs, fragmentShader: fs, transparent: true, depthWrite: false, side: THREE.DoubleSide, ...(add ? { blending: THREE.CustomBlending, blendSrc: THREE.OneFactor, blendDst: THREE.OneMinusSrcAlphaFactor } : {}) })); o.frustumCulled = false; o.visible = false; o.renderOrder = 6; scene.add(o); return o; };
  const al = kur(ALEV, AV, AF, [['iP', 4], ['iD', 4], ['iS', 2]], true), iz = izli ? kur(IZ, IV, IF, [['iA', 4], ['iB', 4], ['iC', 3]], false) : null; al.name = 'NamluAlevi'; if (iz) iz.name = 'MermiIzi';
  const yaz = (o, ad, n, v) => { const a = o.geometry.attributes[ad]; a.array.set(v, n * a.itemSize); a.needsUpdate = true; };
  for (const o of [al, iz]) if (o) { const a = o.geometry.attributes[o === al ? 'iP' : 'iA'].array; for (let i = 3; i < a.length; i += 4) a[i] = -99; }
  return { al, iz, uT, get acik() { return al.visible || !!iz?.visible; },
    // p: namlu ucu, d: birim yön, k: büyüklük, boy: alevin uzunluk oranı
    alev(p, d, k = 1, boy = 1, pembe = 0) { const n = ya++ % ALEV; yaz(al, 'iP', n, [p.x, p.y, p.z, uT.value]); yaz(al, 'iD', n, [d.x, d.y, d.z, k]); yaz(al, 'iS', n, [Math.random() + (pembe ? 2 : 0), boy]); bitA = uT.value + SURE; al.visible = true; },
    mermi(a, b, renk) { if (!iz) return; const L = a.distanceTo(b); if (L < 1.2) return; const n = yi++ % IZ; c.set(renk); yaz(iz, 'iA', n, [a.x, a.y, a.z, uT.value]); yaz(iz, 'iB', n, [b.x, b.y, b.z, L]); yaz(iz, 'iC', n, [c.r, c.g, c.b]); bitI = Math.max(bitI, uT.value + L / HIZ + KUYRUK); iz.visible = true; },
    guncelle(dt) { if (al.visible || iz?.visible) uT.value += dt; if (uT.value > bitA) al.visible = false; if (iz && uT.value > bitI) iz.visible = false; if (!al.visible && !iz?.visible && uT.value > 900) { uT.value = 1; bitA = bitI = 0; for (const o of [al, iz]) if (o) { const t = o.geometry.attributes[o === al ? 'iP' : 'iA']; for (let i = 3; i < t.array.length; i += 4) t.array[i] = -99; t.needsUpdate = true; } } },
    isindir(on) { al.visible = !!on; if (iz) iz.visible = !!on; }, temizle() { al.visible = false; if (iz) iz.visible = false; bitA = bitI = 0; } }; }
