// SON CEPHE – arabaların ön ve arka camı (yan cam yok). Ölçüler ARACLAR[ad].ic'ten gelir; iki cam tek ağ, tek çizim.
// Cam: hafif mavi-yeşil renk, kenarda siyah şerit, üstte güneş bandı, bakışa göre kayan gökyüzü yansıması ve parıltı; arka camda ısıtıcı telleri.
import * as THREE from './lib/three.module.js';
const lerp = (a, b, t) => a + (b - a) * t, G = {}; let M = null;
function malzeme() { return M ||= new THREE.ShaderMaterial({ transparent: true, depthWrite: false, side: THREE.DoubleSide, uniforms: { uDis: { value: 0 } },
  vertexShader: `attribute float tur; varying vec2 vU; varying float vT; varying vec3 vN; varying vec3 vB; void main() { vU = uv; vT = tur; vec4 w = modelMatrix * vec4(position, 1.); vN = mat3(modelMatrix) * normal; vB = w.xyz - cameraPosition; gl_Position = projectionMatrix * viewMatrix * w; }`,
  fragmentShader: `uniform float uDis; varying vec2 vU; varying float vT; varying vec3 vN; varying vec3 vB;
void main() { vec3 b = normalize(vB), n = normalize(vN); float k = abs(dot(b, n)); if (dot(b, n) > 0.) n = -n; vec3 r = reflect(b, n);
  float fr = pow(1. - k, 3.); vec2 e = min(vU, 1. - vU); float dx = fwidth(vU.x), dy = fwidth(vU.y);
  float kenar = 1. - smoothstep(.0, 1., min((e.x - .012) / max(dx * 1.5, .006), (e.y - .022) / max(dy * 1.5, .014)));
  vec3 c = vec3(.30, .52, .56); float a = mix(.13, .24, uDis);
  float ust = vT < .5 ? smoothstep(.80, .985, vU.y) : 0.; c = mix(c, vec3(.05, .16, .24), ust); a = mix(a, .46, ust);
  // gökyüzü yansıması + çapraz parıltı bantları: yansıma yönüyle kayar, araba dönünce cam üstünde gezer
  float g = smoothstep(-.1, .7, r.y) * (.10 + .75 * fr); float p = vU.x * 1.15 + vU.y * .62 + r.x * .55 + r.z * .35; float q = fract(p * .62);
  float s = smoothstep(.06, .12, q) * (1. - smoothstep(.24, .31, q)) + .65 * smoothstep(.355, .375, q) * (1. - smoothstep(.405, .425, q)); s *= .35 + .65 * vU.y;
  float y = clamp(g * mix(.55, 1., uDis) + s * mix(.30, .32, uDis), 0., .8); c = mix(c, vec3(.86, .94, 1.), y / max(y + a, .001)); a = a + y * (1. - a);
  if (vT > .5 && vT < 1.5) { float t = vU.y * 11.; float d = abs(fract(t) - .5) / max(fwidth(t), .02); float h = (1. - smoothstep(.55, 1.5, d)) * step(.09, vU.y) * step(vU.y, .91) * step(.05, e.x); h = max(h, step(.045, e.x) * step(e.x, .056) * step(.09, vU.y) * step(vU.y, .91)); c = mix(c, vec3(.34, .17, .07), h * .8); a = mix(a, .62, h * .75); }
  if (vT < 1.5) { float pah = smoothstep(.010, .016, min(e.x, e.y * .55) ) * (1. - smoothstep(.016, .030, min(e.x, e.y * .55))); c = mix(c, vec3(.80, .93, .97), pah * .55); a = mix(a, .55, pah * .6); } // camın pahlı kenarı ince parlar
  if (vT < 1.5) { c = mix(c, vec3(.012), kenar); a = mix(a, .94, kenar); }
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
