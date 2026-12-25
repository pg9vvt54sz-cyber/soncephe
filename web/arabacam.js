// SON CEPHE – arabaların ön ve arka camı (yan cam yok). Ölçüler ARACLAR[ad].ic'ten gelir; iki cam tek ağ, tek çizim.
// Cam: içeriden neredeyse saydam; çevresinde noktalı siyah emaye, üstte ince güneş bandı, yatık bakışta gökyüzü yansıması, arka camda soluk ısıtıcı telleri. Dışarıdan aracın kendi camı çizilir (arac.js CAM_YANSIMA).
import * as THREE from './lib/three.module.js';
const lerp = (a, b, t) => a + (b - a) * t, G = {}; let M = null;
function malzeme() { return M ||= new THREE.ShaderMaterial({ transparent: true, depthWrite: false, side: THREE.DoubleSide, uniforms: { uDis: { value: 0 } },
  vertexShader: `attribute float tur; varying vec2 vU; varying float vT; varying vec3 vN; varying vec3 vB; void main() { vU = uv; vT = tur; vec4 w = modelMatrix * vec4(position, 1.); vN = mat3(modelMatrix) * normal; vB = w.xyz - cameraPosition; gl_Position = projectionMatrix * viewMatrix * w; }`,
  fragmentShader: `uniform float uDis; varying vec2 vU; varying float vT; varying vec3 vN; varying vec3 vB;
void main() { vec3 b = normalize(vB), n = normalize(vN); float k = abs(dot(b, n)); if (dot(b, n) > 0.) n = -n; vec3 r = reflect(b, n); float fr = .04 + .96 * pow(1. - k, 4.);
  vec2 e = min(vU, 1. - vU); float dx = max(fwidth(vU.x), .0006), dy = max(fwidth(vU.y), .0006); vec3 c = vec3(.05, .075, .08); float a = mix(.05, .20, uDis);
  if (vT < .5) { float u = smoothstep(.86, 1., vU.y); c = mix(c, vec3(.03, .10, .14), u); a = mix(a, max(a, .42), u); } // üstte ince güneş bandı
  vec3 g = r.y > 0. ? mix(vec3(.86, .92, .96), vec3(.20, .38, .60), pow(r.y, .55)) : mix(vec3(.80, .84, .86), vec3(.16, .13, .10), smoothstep(0., -.10, r.y)); // dışarıda gökyüzü yansır, içeride çok hafif
  float y = clamp((fr + .09 * uDis) * mix(.16, 1., uDis), 0., .85), A = a + y * (1. - a); c = (c * a + g * y) / max(A, .02); a = A;
  if (vT > .5 && vT < 1.5) { float t = vU.y * 13., h = 1. - smoothstep(.4, 1.3, abs(fract(t) - .5) / max(fwidth(t), .012)); h *= smoothstep(.05, .06, e.x) * step(.10, vU.y) * step(vU.y, .90); a = mix(a, max(a, .42), h * mix(.55, .25, uDis)); c = mix(c, vec3(.10, .06, .04), h * .6); } // ısıtıcı telleri: ince, soluk
  if (vT < 1.5) { // camın çevresindeki siyah emaye: düz şerit, sonra küçülen noktalar
    float w = min(e.x * 1.9, e.y), s = 1. - smoothstep(.026 - dy, .026 + dy, w); vec2 q = vec2(vU.x * 190., vU.y * 74.); float m = (w - .026) / .040, nk = m > 0. && m < 1. ? 1. - smoothstep(.0, .22, length(fract(q) - .5) - .46 * (1. - m)) : 0.; nk *= 1. - smoothstep(.25, .6, max(fwidth(q.x), fwidth(q.y))); s = max(s, nk); c = mix(c, vec3(.010), s); a = mix(a, .97, s); }
  gl_FragColor = vec4(c, a);
  #include <tonemapping_fragment>
  #include <colorspace_fragment>
  gl_FragColor.rgb = stilRenk(gl_FragColor.rgb);
}` }); }
function geo(ad, T) { if (G[ad]) return G[ad]; const I = T.ic, ag = !!I.agir, rx = I.hw - (ag ? .03 : .115), P = [], U = [], R = [], X = [];
  const yuz = (f, tur, nu, nv) => { const b = P.length / 3; for (let j = 0; j <= nv; j++) for (let i = 0; i <= nu; i++) { P.push(...f(i / nu, j / nv)); U.push(i / nu, j / nv); R.push(tur); } for (let j = 0; j < nv; j++) for (let i = 0; i < nu; i++) { const a = b + j * (nu + 1) + i; X.push(a, a + 1, a + nu + 1, a + 1, a + nu + 2, a + nu + 1); } };
  const kav = u => 1 - (2 * u - 1) ** 2, yan = v => v < .58 ? lerp(I.hw + .036, lerp(I.hw + .030, rx, .55), v / .58) : lerp(lerp(I.hw + .030, rx, .55), rx, (v - .58) / .42), one = v => v < .58 ? lerp(I.z0 + .02, lerp(I.z0, I.zt, .52), v / .58) : lerp(lerp(I.z0, I.zt, .52), I.zt, (v - .58) / .42);
  yuz((u, v) => [lerp(-1, 1, u) * yan(v), lerp(I.yb - .015, I.yt + .004 + .016 * kav(u), v), one(v) + kav(u) * lerp(ag ? .02 : .085, .014, v)], 0, 12, 6);
  if (T.acik) yuz((u, v) => [lerp(-1, 1, u) * (I.hw - .108), I.yb + .014 + v * .186, I.za + .148 - v * .033], 2, 2, 2); // rüzgârlık
  else if (!T.kapali) yuz((u, v) => [lerp(-1, 1, u) * lerp(I.hw + .01, rx, v), lerp(I.yb - .010, I.yt + .002 + .016 * kav(u), v), lerp(I.za - .02, I.za + .235, v) - kav(u) * lerp(.045, .014, v)], 1, 12, 6);
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(P, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(U, 2)); g.setAttribute('tur', new THREE.Float32BufferAttribute(R, 1)); g.setIndex(X); g.computeVertexNormals(); return G[ad] = g; }
export function camYap(ad, T) { if (!T.ic) return null; const m = new THREE.Mesh(geo(ad, T), malzeme()); m.name = 'onarkacam'; m.renderOrder = 6; m.onBeforeRender = () => { M.uniforms.uDis.value = m.userData.ic ? 0 : 1; M.uniformsNeedUpdate = true; }; m.castShadow = m.receiveShadow = false; return m; }
