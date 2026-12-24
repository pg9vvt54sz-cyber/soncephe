// SON CEPHE – öldürme efekti: öldürenin silah desenine göre bedenin olduğu yerde 1,4 saniyelik gösteri (alev, buz kırılması, elektrik, altın tozu, yaprak, baloncuk, yıldız).
// Havuz: aynı anda en çok 4 efekt, tamamı TEK çizim çağrısı. Bütün hareket gölgelendiricide; işlemci yalnız efekt başlarken yazar, efekt yokken hiç çizilmez.
import * as THREE from './lib/three.module.js';
import { DESEN, efTur, renkler } from './desen.js';
const YUVA = 4, ADET = 46, SURE = 1.4, TOP = YUVA * ADET;
const VS = `attribute vec4 aO; attribute vec4 aS; attribute vec3 aA; attribute vec3 aB; attribute vec2 aP; uniform float uT; varying vec2 vU; varying vec3 vA; varying vec3 vB; varying vec4 vI; varying vec2 vF;
float cik(float x){ return 1. - (1. - x) * (1. - x) * (1. - x); }
void main(){ float t = (uT - aO.w) / ${SURE.toFixed(1)}, tur = aP.x, p = aP.y; vU = uv * 2. - 1.; vA = aA; vB = aB; vI = vec4(t, aS.w, tur, p); vF = vec2(0., aS.x);
  if (t < 0. || t >= 1.) { gl_Position = vec4(2., 2., 2., 1.); return; }
  vec3 k = aO.xyz; vec2 g = position.xy; float ac = aS.x * 6.2832, s = t * ${SURE.toFixed(1)};
  if (p > 1.5) { /* yer halkası */ float r = .35 + cik(t) * 1.75; k += vec3(g.x * 2. * r, .05, g.y * 2. * r); vF.x = r; gl_Position = projectionMatrix * viewMatrix * vec4(k, 1.); return; }
  vec2 b = vec2(.09); float don = 0.; vec3 d = vec3(cos(ac), 0., sin(ac));
  if (p > .5) { /* parlama ve ışık sütunu */ b = aS.y > .5 ? vec2(.55 * (1. - t * .6), 2.6 * cik(min(1., t * 2.))) : vec2(1.7 * cik(min(1., t * 4.)) + .3); k.y += aS.y > .5 ? b.y * .5 : .85; vF.x = aS.y; }
  else if (tur < .5) { float v = 1.4 + aS.y * 3.2; k += d * v * s * .8 * (1. - t * .35); k.y += .9 + (1.2 + aS.z * 3.4) * s - 4.9 * s * s; k.y = max(k.y, aO.y + .04); b = vec2(.035, .17 * (1. - t)); don = ac; }
  else if (tur < 1.5) { float g0 = fract(aS.y + t * .9); k += d * (.12 + .42 * aS.z) * (1. - g0 * .45); k.y += .1 + g0 * 1.9; k.x += sin(uT * 7. + ac) * .07 * g0; b = vec2(.40 * (1. - g0 * .72) * (.6 + aS.w * .7)) * vec2(.8, 1.25); vF.x = g0; }
  else if (tur < 2.5) { float a = smoothstep(0., .16, t), c = max(0., (t - .30) / .70), e = cik(c); k += d * (.16 + aS.z * .26 + e * (1. + aS.y * 1.5)); k.y += .12 + aS.w * 1.55 + e * .5 * aS.y - 2.6 * c * c; k.y = max(k.y, aO.y + .05); b = vec2(.10, .27) * (.55 + aS.y) * a; don = (aS.z - .5) * 1.7 + c * (aS.x - .5) * 14.; }
  else if (tur < 3.5) { float kr = floor(uT * 17. + aS.x * 9.), r = fract(sin(kr * 12.9 + aS.y * 78.2) * 43758.5); if (aS.w < .42) { k += vec3(cos(r * 6.28), 0., sin(r * 6.28)) * (.18 + .28 * aS.z); k.y += .95; b = vec2(.42, 1.8 + .5 * r); don = (r - .5) * .8; vF.x = 1. + r; } else { k += d * (.3 + 2.1 * cik(t) * aS.y); k.y += .3 + aS.z * 1.4 + .5 * sin(s * 5. + ac); b = vec2(.06 * (1. - t) + .02); } }
  else if (tur < 4.5) { float a2 = ac + s * (3.4 + aS.y * 2.), r = .22 + .55 * aS.z + .25 * t; k += vec3(cos(a2) * r, 0., sin(a2) * r); k.y += .05 + fract(aS.w + t * .95) * 2.1; b = vec2(.035 + .055 * aS.y); don = s * 3. + ac; }
  else if (tur < 5.5) { k += d * (.25 + cik(min(1., t * 1.6)) * (.5 + aS.y)); k.y += .9 + aS.z * 1.1 + 1.5 * s * (1. - t) - 1.0 * s * s; k.x += sin(s * 4. + ac) * .18; k.y = max(k.y, aO.y + .04); b = vec2(.10, .07 * (.35 + abs(sin(s * 6. + ac)))) * (.8 + aS.w * .6); don = ac + s * 3.5 * (aS.y - .5); }
  else if (tur < 6.5) { k += d * (.15 + aS.y * .5); k.x += sin(s * 3. + ac) * .10; k.y += .05 + (.5 + aS.z * 1.5) * s * 1.1; float y = step(t, .55 + aS.w * .42); b = vec2(.05 + .10 * aS.w) * min(1., t * 8.) * y; }
  else { float a3 = ac + s * 2.2, r = .3 + cik(t) * (.55 + aS.y * .9); k += vec3(cos(a3) * r, 0., sin(a3) * r); k.y += .3 + aS.z * 1.35 + t * .5; b = vec2((.07 + .11 * aS.w) * (.6 + .4 * sin(uT * 14. + ac * 3.))); don = ac + s * 1.5; }
  float c = cos(don), n = sin(don); g = mat2(c, n, -n, c) * (g * 2. * b); vec3 X = vec3(viewMatrix[0][0], viewMatrix[1][0], viewMatrix[2][0]), Y = p > .5 && aS.y > .5 || tur > 2.5 && tur < 3.5 && aS.w < .42 ? vec3(0., 1., 0.) : vec3(viewMatrix[0][1], viewMatrix[1][1], viewMatrix[2][1]);
  gl_Position = projectionMatrix * viewMatrix * vec4(k + X * g.x + Y * g.y, 1.); }`;
// önceden çarpılmış saydamlık: alfa 0'a yakınsa ışık gibi eklenir, 1'e yakınsa katı görünür
const FS = `precision highp float; uniform float uT; varying vec2 vU; varying vec3 vA; varying vec3 vB; varying vec4 vI; varying vec2 vF;
float gur(vec2 p){ return fract(sin(dot(floor(p), vec2(12.99, 78.23))) * 43758.5); } float yum(vec2 p){ vec2 f = fract(p); f = f * f * (3. - 2. * f); return mix(mix(gur(p), gur(p + vec2(1., 0.)), f.x), mix(gur(p + vec2(0., 1.)), gur(p + 1.), f.x), f.y); }
void main(){ float t = vI.x, tur = vI.z, p = vI.w, son = 1. - smoothstep(.62, 1., t), r = length(vU); vec3 c = vA; float a = 0., kat = 0.;
  if (p > 1.5) { float w = mix(.11, .035, t), h = smoothstep(w, 0., abs(r - .9)), aci = atan(vU.y, vU.x); if (tur > 1.5 && tur < 3.5) h *= .55 + .45 * step(.4, yum(vec2(aci * 5., uT * 3.))); a = h * .5 * (1. - t * .5) + smoothstep(1., .2, r) * .05 * (1. - t); c = mix(vA, vec3(1.), h * .12); }
  else if (p > .5) { if (vF.x > .5) { a = pow(1. - abs(vU.x), 2.5) * (1. - smoothstep(-.2, 1., vU.y)) * .22 * (1. - t); } else { a = pow(max(0., 1. - r), 2.) * (1. - smoothstep(0., .2, t)) * .34; c = mix(vA, vec3(1.), .25); } }
  else if (tur < .5) { a = (1. - abs(vU.x)) * (1. - abs(vU.y)) * 1.2; c = mix(vec3(1.), vA, .72 + t * .28); }
  else if (tur < 1.5) { float g = vF.x, n = yum(vU * 2.6 + vec2(vF.y * 40., -uT * 3.)); a = smoothstep(1., .15, r + (n - .5) * .75) * (1. - g * .7) * .34; c = mix(mix(vec3(1., .72, .28), vA, smoothstep(.0, .35, g)), vB * .8 + vA * .2, smoothstep(.45, 1., g)); kat = .75; }
  else if (tur < 2.5) { float e = abs(vU.x) * 1.6 + abs(vU.y); if (e > 1.) discard; float f = vU.x > vU.y * .22 ? .62 : 1.; c = mix(vA, vec3(1.), .06 + .6 * smoothstep(.74, 1., e)) * f * .8; a = .9; kat = .92; }
  else if (tur < 3.5) { if (vF.x > .5) { float y = vU.y * 4. + vF.x * 31., q = (yum(vec2(y, vF.x * 9.)) - .5) * 1.3 + (yum(vec2(y * 3., 7.)) - .5) * .45, h = abs(vU.x - q * (1. - abs(vU.y) * .5)); a = smoothstep(.10, .0, h) * .75 + smoothstep(.5, 0., h) * .10; a *= step(.55, fract(vF.x * 13.7)) * (1. - t * .7); c = mix(vA, vec3(1.), smoothstep(.06, 0., h) * .8); } else { a = pow(max(0., 1. - r), 1.4) * 1.2; c = mix(vA, vec3(1.), .25); } }
  else if (tur < 4.5) { float e = abs(vU.x) + abs(vU.y); a = smoothstep(1., .3, e); c = mix(vA, vec3(1., .97, .82), smoothstep(.6, 0., e) * (.4 + .4 * sin(uT * 18. + vF.y * 50.))); kat = .7; }
  else if (tur < 5.5) { vec2 q = vec2(vU.x, vU.y + .25 * vU.x * vU.x); float e = length(q * vec2(1., 1.25)) + max(0., -vU.x - .55); a = smoothstep(1., .85, e); c = mix(vA, vB, vF.y > .72 ? .7 : .12 * (vU.x + 1.)); kat = .85; }
  else if (tur < 6.5) { float k = smoothstep(1., .92, r) * smoothstep(.62, .95, r), y = smoothstep(.28, .0, length(vU - vec2(-.35, .38))); a = k * .75 + y + .14 * step(r, .95); c = mix(vA, vec3(1.), .05 + y * .9); kat = .45; }
  else { float q = atan(vU.y, vU.x);
    float y5 = r * (1. + .55 * cos(5. * q + 3.1416)); a = smoothstep(.62, .48, y5) * .85 + pow(max(0., 1. - r), 3.) * .3; c = mix(vA, vec3(1.), .12 + .5 * smoothstep(.35, 0., r)); kat = .75; }
  a *= son; if (a < .004) discard; gl_FragColor = vec4(c * a * (p < .5 && kat > .5 ? 1. : 1.25), a * kat); #include <colorspace_fragment>
  gl_FragColor.rgb = stilEk(gl_FragColor.rgb);
}`.replace('#include', '\n#include');
export function efektKur(scene) { const g = new THREE.InstancedBufferGeometry(), k = new THREE.PlaneGeometry(1, 1); g.index = k.index; g.attributes.position = k.attributes.position; g.attributes.uv = k.attributes.uv; const A = {}; for (const [ad, n] of [['aO', 4], ['aS', 4], ['aA', 3], ['aB', 3], ['aP', 2]]) { const a = A[ad] = new THREE.InstancedBufferAttribute(new Float32Array(TOP * n), n); a.setUsage(THREE.DynamicDrawUsage); g.setAttribute(ad, a); }
  for (let i = 0; i < TOP; i++) A.aO.array[i * 4 + 3] = -99; g.instanceCount = TOP; const uT = { value: 0 }, m = new THREE.ShaderMaterial({ uniforms: { uT }, vertexShader: VS, fragmentShader: FS, transparent: true, depthWrite: false, side: THREE.DoubleSide, blending: THREE.CustomBlending, blendSrc: THREE.OneFactor, blendDst: THREE.OneMinusSrcAlphaFactor, blendSrcAlpha: THREE.ZeroFactor, blendDstAlpha: THREE.OneFactor });
  const o = new THREE.Mesh(g, m); o.frustumCulled = false; o.visible = false; o.renderOrder = 7; o.name = 'OldurmeEfekti'; scene.add(o); let y = 0, bit = -1; const c = new THREE.Color();
  return { o, uT, get acik() { return o.visible; },
    // pos: ayak noktası; id: öldürenin silah deseni (yoksa efekt yok)
    at(pos, id) { if (!DESEN[id]) return false; const tur = efTur(id), r = renkler(id), s = y++ % YUVA, a = c.set(r[0]).toArray(), b = c.set(r[1]).toArray(); for (let i = 0; i < ADET; i++) { const n = s * ADET + i, p = i === 0 ? 2 : i < 3 ? 1 : 0; A.aO.array.set([pos.x, pos.y, pos.z, uT.value], n * 4); A.aS.array.set(p === 1 ? [0, i === 1 ? 0 : 1, 0, 0] : [Math.random(), Math.random(), Math.random(), Math.random()], n * 4); A.aA.array.set(a, n * 3); A.aB.array.set(b, n * 3); A.aP.array.set([tur, p], n * 2); }
      for (const k in A) { const z = A[k]; z.addUpdateRange?.(s * ADET * z.itemSize, ADET * z.itemSize); z.needsUpdate = true; } bit = uT.value + SURE; o.visible = true; return true; },
    guncelle(dt) { uT.value += dt; if (o.visible && uT.value > bit) o.visible = false; if (!o.visible && uT.value > 600) { uT.value = 0; A.aO.array.fill(-99); A.aO.needsUpdate = true; } },
    temizle() { o.visible = false; bit = -1; } }; }
