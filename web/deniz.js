// SON CEPHE – (131) deniz ve göl yüzü: şeffaf su. Dip, haritanın kendi yüksekliğinden pişen derinlik dokusuyla bilinir: sığda dip görünür, derinleştikçe turkuazdan laciverte döner; kıyıda köpük, dipte ışık oynaması, yüzeyde dalga ve güneş parıltısı vardır.
// Ek çizim ve ikinci görüntü yoktur (tek yüzey, bir doku): telefonda eski su kadar hızlıdır.
import * as THREE from './lib/three.module.js';
const IZ = 14, EN = 14, N = 1024; // m: dokunun gösterdiği en büyük derinlik · piksel
export function suVeri() { const V = { doku: { value: null }, olc: { value: new THREE.Vector2(1, 0) }, alt: { value: 0 }, iz: { value: Array.from({ length: IZ }, () => new THREE.Vector4(0, 0, 9, 0)) }, izN: { value: 0 } }; let sira = 0;
  // suda hareket edenin bıraktığı halkalar: (x, z, yaş sn, güç). Yalnız canlı halka varken ve yakında hesaplanır
  V.birak = (x, z, guc = 1) => { V.iz.value[sira].set(x, z, 0, guc); sira = (sira + 1) % IZ; V.izN.value = 1; };
  V.kare = dt => { if (!V.izN.value) return; let n = 0; for (const q of V.iz.value) if (q.z < 3) { q.z += dt; n = 1; } V.izN.value = n; };
  // karekökle saklanır: sığ yerler ince, derin yerler kaba
  V.kur = A => { V.sil(); const v = new Uint8Array(N * N), a = A.W / N; for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) { const h = -A.al((i + .5) * a - A.Y, (j + .5) * a - A.Y); v[j * N + i] = h <= -1 ? 0 : Math.min(255, Math.round(Math.sqrt((h + 1) / (EN + 1)) * 255)); } /* 1 m karaya taşar: kıyı çizgisi yumuşak ve doğru yerde olur */ const t = V.doku.value = new THREE.DataTexture(v, N, N, THREE.RedFormat, THREE.UnsignedByteType); t.minFilter = t.magFilter = THREE.LinearFilter; t.wrapS = t.wrapT = THREE.ClampToEdgeWrapping; t.unpackAlignment = 1; t.needsUpdate = true; V.olc.value.set(1 / A.W, A.Y / A.W); };
  V.sil = () => { V.doku.value?.dispose(); V.doku.value = null; V.alt.value = 0; for (const q of V.iz.value) q.z = 9; V.izN.value = 0; }; return V; }
export function suMalzeme(RUZ, V, H = null, uzak = 0) { /* H: gökyüzü renkleri (Çanakkale 1915) · uzak: uzak katmanın saydamsız denizi */ const m = new THREE.MeshPhongMaterial({ color: '#ffffff', shininess: 140, specular: '#c8d6dc', transparent: true, opacity: 1 }); m.onBeforeCompile = s => { s.uniforms.uR = RUZ; s.uniforms.tDr = V.doku; s.uniforms.uOl = V.olc; s.uniforms.uAlt = V.alt; s.uniforms.uIz = V.iz; s.uniforms.uIn = V.izN; if (H) Object.assign(s.uniforms, H);
    s.vertexShader = s.vertexShader.replace('#include <common>', '#include <common>\nvarying vec3 vW;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvW=(modelMatrix*vec4(position,1.)).xyz;');
    s.fragmentShader = s.fragmentShader.replace('#include <common>', `#include <common>
varying vec3 vW; uniform float uR,uAlt,uIn; uniform vec4 uIz[${IZ}]; uniform sampler2D tDr; uniform vec2 uOl;
${H ? 'uniform vec3 uH1,uH2,uHg,uHy;' : ''}${H && !uzak ? 'uniform float uKes;' : ''}
float suD(vec2 p){ ${H ? 'vec2 e=abs(p*uOl.x+uOl.y-.5); if(max(e.x,e.y)>.499) return 14.;' : ''} float r=texture2D(tDr,p*uOl.x+uOl.y).r; return r*r*${(EN + 1).toFixed(1)}-1.; }
float suK(vec2 p,float t){ vec2 q=p; float c=0.; for(int i=0;i<3;i++){ q+=vec2(sin(q.y*1.7+t),cos(q.x*1.5-t*.8))*.55; c+=abs(sin(q.x*1.3+q.y*.7+t*.6)); q=q*1.35+3.1; } return pow(clamp(1.-c/2.4,0.,1.),3.); }`)
      .replace('#include <normal_fragment_maps>', `
${H && !uzak ? 'if(vFogDepth>uKes) discard;' : ''}
vec2 q=vW.xz; float mes=length(cameraPosition-vW), uzk=1./(1.+mes*.012);
vec2 dn=vec2(cos(q.x*.9+q.y*.35+uR*1.4)+.6*cos(q.x*2.3-q.y*1.7+uR*2.1)+.4*cos(q.y*5.1+q.x*3.3-uR*3.)+.25*cos(q.x*9.1+q.y*6.3+uR*4.1),cos(q.y*1.1-q.x*.4+uR*1.2)+.6*cos(q.y*2.6+q.x*1.3-uR*1.8)+.4*cos(q.x*4.7-q.y*2.9+uR*2.6)+.25*cos(q.y*8.3-q.x*7.1-uR*3.7))*.055*uzk;
float hal=0.; if(uIn>.5&&mes<45.){ for(int i=0;i<${IZ};i++){ vec4 z=uIz[i]; if(z.z<3.){ vec2 v=q-z.xy; float r=length(v), R=z.z*1.75, e=(r-R)*1.5, a=exp(-e*e)*z.w*smoothstep(3.,.4,z.z)*smoothstep(0.,.12,z.z); if(a>.01){ float w=(r-R)*7.5; dn+=v/max(r,.05)*sin(w)*a*.34; hal+=max(0.,cos(w))*a; } } } hal*=clamp(1.-mes/45.,0.,1.); }
normal=normalize((viewMatrix*vec4(normalize(vec3(dn.x,1.,dn.y)),0.)).xyz); float ud=suD(q), dr=max(0.,ud), bak=abs(dot(normalize(vViewPosition),normal));
if(uAlt>.5){ normal=-normal; float pn=smoothstep(.35,.8,bak); diffuseColor.rgb=vec3(0.); specularStrength=0.; totalEmissiveRadiance+=mix(vec3(.022,.21,.27),vec3(.42,.80,.86),pn)+vec3(.5,.8,.8)*.22*suK(q*1.1+dn*3.,uR*1.2); diffuseColor.a=mix(.95,.55,pn); }
else { float yol=dr*(1.+.9*(1.-bak)), sf=1.-exp(-yol*.105);
vec3 s0=mix(vec3(.10,.42,.40),vec3(.022,.20,.27),smoothstep(.3,3.5,dr)); s0=mix(s0,vec3(.008,.070,.135),smoothstep(3.,11.,dr));
float fr=.03+.97*pow(1.-max(0.,dot(normalize(vViewPosition),normal)),5.); ${H ? 'fr=min(fr,.9); vec3 Rw=reflect(normalize(vW-cameraPosition),normalize(vec3(dn.x*1.6,1.,dn.y*1.6))); float gya=max(0.,dot(normalize(Rw.xz),normalize(uHy.xz))), gyk=pow(gya,7.); vec3 gok=mix(uH2,mix(uH1,uHg,gyk),pow(1.-clamp(Rw.y,0.,1.),2.6)); s0*=dot(uH1+uH2,vec3(.42)); gok+=uHg*pow(max(0.,dot(normalize(Rw),uHy)),90.)*1.6;' : 'fr=min(fr,.72); vec3 gok=mix(vec3(.34,.49,.64),vec3(.15,.31,.50),clamp(bak*1.4,0.,1.));'}
float kos=suK((q-dn*dr*1.5)*.8,uR*1.1)*exp(-dr*.28)*(1.-sf)*smoothstep(.05,.4,dr)*clamp(1.-mes/70.,0.,1.)*smoothstep(.12,.5,bak);
float dl=sin(ud*7.-uR*1.5+sin(q.x*.35)*1.3+sin(q.y*.41)*1.1), gr=.5+.5*sin(q.x*3.1+sin(q.y*2.3+uR*.7)*1.6)*sin(q.y*2.7-uR*.5), kp=smoothstep(.55,.02,dr)*smoothstep(.05,.75,dl*.5+.35+gr*.45)*step(-.35,ud);
diffuseColor.rgb=mix(s0,gok,fr); diffuseColor.a=max(.07*smoothstep(-.12,.05,ud),sf); diffuseColor.a=mix(diffuseColor.a,1.,fr*.9);
${H ? 'float ko2=smoothstep(.62,.95,.5+.5*sin(q.x*.11+sin(q.y*.07+uR*.1)*2.3+uR*.35)*sin(q.y*.19-uR*.28+sin(q.x*.13)*1.7))*smoothstep(.55,.9,.5+.5*sin(q.x*1.9+sin(q.y*1.3+uR)*1.8)*sin(q.y*2.3+q.x*.7-uR*.9))*smoothstep(1.5,5.,dr)*clamp(1.-mes/420.,0.,1.); diffuseColor.rgb+=(uH1+uH2)*.42*ko2; kos*=dot(uH1,vec3(.5));' : ''}
diffuseColor.rgb+=vec3(.75,.95,.85)*kos*.7; diffuseColor.a=min(1.,diffuseColor.a+kos*.28);
diffuseColor.rgb=mix(diffuseColor.rgb,${H ? '(uH1+uH2)*.55+.12' : 'vec3(.93,.97,.97)'},kp*.85); hal=smoothstep(.35,1.5,hal)*.34; diffuseColor.rgb=mix(diffuseColor.rgb,vec3(.80,.93,.95),hal); diffuseColor.a=max(diffuseColor.a,hal); diffuseColor.a=max(diffuseColor.a,kp*.8*clamp(1.-mes/260.,0.,1.)); ${uzak ? 'diffuseColor.rgb=mix((uH1+uH2)*vec3(.30,.25,.17),diffuseColor.rgb,diffuseColor.a); diffuseColor.a=1.;' : ''} }`); if (H) s.fragmentShader = s.fragmentShader.replace('#include <opaque_fragment>', 'if(uAlt<.5) outgoingLight=mix(outgoingLight,diffuseColor.rgb,.82);\n#include <opaque_fragment>'); }; if (uzak) { m.transparent = false; } m.customProgramCacheKey = () => 'su131c' + (H ? 'h' : '') + uzak; return m; }
