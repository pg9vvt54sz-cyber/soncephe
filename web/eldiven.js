// SON CEPHE – eldivenler: karakterin kendi eline desenli deri eldiven giydirilir (yeni model ve çizim çağrısı yok).
// El bölgesi kemik ağırlığından bulunur; elin üstü desenli, avuç içi koyu deri, bilekte dikişli manşet. Birinci şahıs kollarında da aynısı çalışır.
import * as THREE from './lib/three.module.js';
import { bolgeKur, kiyKur } from './kiyafet.js';
import * as DS from './desen.js';
const BOS = new THREE.DataTexture(new Uint8Array([90, 90, 90, 0]), 1, 1); BOS.needsUpdate = true;
const KUTU = new WeakMap(); // elin bağlama pozundaki kutusu: konum dizisi başına bir kez
function kutu(g) { const p = g.attributes.position; let k = KUTU.get(p); if (k) return k; const b = g.attributes.bolge, B = new THREE.Box3(), v = new THREE.Vector3(); for (let i = 0; i < p.count; i++) if (b.getW(i) > .55 && p.getX(i) > 0) B.expandByPoint(v.fromBufferAttribute(p, i)); if (B.isEmpty()) return null; k = new THREE.Vector4(B.min.x, 1 / Math.max(1e-4, B.max.x - B.min.x), (B.min.z + B.max.z) / 2, (B.min.y + B.max.y) / 2); KUTU.set(p, k); return k; }
function kur(rig) { if (rig.eldU) return rig.eldU; kiyKur(rig); const U = rig.eldU = { uEt: { value: BOS }, uEa: { value: 0 }, uEm: { value: new THREE.Vector4() }, uEz: DS.ZAMAN };
  rig.model.traverse(o => { if (!o.isSkinnedMesh || o.userData.kostum || (!o.visible && !o.userData.kosGiz) || /^Etek/.test(o.name)) return; sar(o, U); });
  return U; }
// bir ağın malzemesine eldiven katmanı ekler; sivil gövde (sivil61.js) giyildikçe yeniden çağrılır
function sar(o, U) { bolgeKur(o); const K = kutu(o.geometry); if (!K) return; const m0 = o.material, m = m0.clone(), once = m0.onBeforeCompile, anahtar = m0.customProgramCacheKey?.call(m0) || ''; m._rim = m0._rim; if (m0.userData) m.userData = m0.userData;
    m.onBeforeCompile = (sh, r) => { once?.call(m0, sh, r); Object.assign(sh.uniforms, U, { uEk: { value: K } }); if (!/attribute vec4 bolge/.test(sh.vertexShader)) sh.vertexShader = 'attribute vec4 bolge;\n' + sh.vertexShader;
      sh.vertexShader = 'varying vec3 vEp; varying vec2 vEn; uniform float uEa; uniform vec4 uEk;\n' + sh.vertexShader.replace('#include <skinning_vertex>', 'vEp = vec3((abs(position.x) - uEk.x) * uEk.y, (position.z - uEk.z) * uEk.y, (position.y - uEk.w) * uEk.y); vEn = vec2(bolge.w, normal.y); transformed += normalize(normal) * (.014 / uEk.y) * uEa * smoothstep(.45, .75, bolge.w);\n#include <skinning_vertex>');
      sh.fragmentShader = 'varying vec3 vEp; varying vec2 vEn; uniform sampler2D uEt; uniform float uEa; uniform vec4 uEm; uniform float uEz; float eW; float eD; vec4 eC;\n' + sh.fragmentShader.replace('#include <alphamap_fragment>', `eW = uEa * smoothstep(.42, .56, vEn.x); eD = 0.; eC = vec4(0.);
  if (eW > .001) { eC = texture2D(uEt, vec2(vEp.x * .62 + .08, (vEp.y + vEp.z * .5) * 1.15 + .5)); float ust = smoothstep(-.25, .30, vEn.y), man = 1. - smoothstep(.10, .125, vEp.x), dik = smoothstep(.012, .004, abs(vEp.x - .125)) * step(.35, fract(vEp.y * 26.)), par = smoothstep(.016, .004, abs(vEp.x - .60)) + smoothstep(.013, .003, abs(vEp.x - .80));
    float kt = dot(diffuseColor.rgb, vec3(.3, .59, .11)), kr = .82 + .36 * clamp(kt * 2.2, 0., 1.); vec3 deri = vec3(.030, .031, .034) * (1. + .5 * sin(vEp.x * 210.) * sin(vEp.y * 210.)); eD = ust * (1. - man) * (1. - .75 * min(1., par));
    vec3 k = mix(deri, eC.rgb * kr, eD); k = mix(k, eC.rgb * .55, man * .35); k = mix(k, vec3(.72, .68, .58), dik * .8); diffuseColor.rgb = mix(diffuseColor.rgb, k, eW); }
#include <alphamap_fragment>`).replace('#include <roughnessmap_fragment>', '#include <roughnessmap_fragment>\nroughnessFactor = mix(roughnessFactor, mix(.62, max(.26, uEm.y), eD), eW);').replace('#include <metalnessmap_fragment>', '#include <metalnessmap_fragment>\nmetalnessFactor = mix(metalnessFactor, uEm.x * .6 * eD, eW);')
        .replace('#include <emissivemap_fragment>', '#include <emissivemap_fragment>\ntotalEmissiveRadiance = mix(totalEmissiveRadiance, eC.rgb * eC.a * uEm.z * eD * (.75 + .25 * sin(uEz * 2.4 + vEp.x * 9.)), eW);'); };
    m.customProgramCacheKey = () => anahtar + 'eld'; o.material = m; }
export function eldivenSar(rig) { const o = rig.kosM; if (!rig.eldU || !o || !/^sivil/.test(o.userData.kostum) || o.userData.eld) return; o.userData.eld = 1; const m = o.material; sar(o, rig.eldU); if (o.material !== m) m.dispose(); }
export function eldivenGiy(rig, id = '') { if (!rig?.model || (!id && !rig.eldU) || rig.eldId === id) return; const E = DS.ELDIVEN[id]; if (id && !E) return; const U = kur(rig); eldivenSar(rig); rig.eldId = id; U.uEa.value = E ? 1 : 0; if (E) { const b = DS.DESEN[E.d]; U.uEt.value = DS.doku(E.d); U.uEm.value.set(b.m, b.r, b.e * .8, 0); } }
