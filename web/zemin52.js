// SON CEPHE – Çanakkale zemini ve denizi (sürüm 52). Üç gerçek toprak fotoğrafı (kahverengi taşlı toprak, okra toprak, seyrek otlu kaya) yükseklikleriyle karışır; dik yüzler katmanlı kireçtaşı olur.
// Deniz 500 metre çizim sınırına takılmaz: haritanın kaba arazisi ve denizi kendi derinlik aralığında önce çizilir, sonra derinlik silinip yakın dünya üstüne gelir (3 çizim çağrısı).
import * as THREE from './lib/three.module.js';
const AD = { top: 'z52_toprak.webp', okr: 'z52_okra.webp', kay: 'z52_kaya.webp', kir: 'z52_kirec.webp', dal: 'z52_dalga.webp' }, YN = 60, UZ = 42000; // uzak katmanın kendi yakın/uzak sınırı (m)
export async function zeminYukle(yol = 'img/zemin/') { const y = new THREE.TextureLoader(), T = {}; await Promise.all(Object.entries(AD).map(async ([k, f]) => { const t = await y.loadAsync(yol + f); t.colorSpace = k === 'dal' ? THREE.NoColorSpace : THREE.SRGBColorSpace; t.wrapS = t.wrapT = THREE.RepeatWrapping; t.anisotropy = 4; T[k] = t; })); return T; }
// uzak katmana girecek her malzeme: aynı görüntü, ayrı derinlik aralığı; yakın dünyanın çizdiği yerde kendini siler
const uzakV = `gl_Position.z = gl_Position.w * ${((UZ + YN) / (UZ - YN)).toFixed(7)} - ${(2 * UZ * YN / (UZ - YN)).toFixed(4)};`;
export function uzakYap(m, uKes) { const e = m.onBeforeCompile, k = m.customProgramCacheKey?.bind(m); m.onBeforeCompile = (s, r) => { e?.call(m, s, r); s.uniforms.uKes = uKes; s.vertexShader = s.vertexShader.replace('#include <fog_vertex>', '#include <fog_vertex>\n' + uzakV); s.fragmentShader = s.fragmentShader.replace('void main() {', 'uniform float uKes;\nvoid main() {\nif(vFogDepth<uKes) discard;'); }; m.customProgramCacheKey = () => 'uzak' + (k ? k() : ''); return m; }

export function zeminKur({ A, T, hafif = 0, hav = { doku: { value: null }, k: { value: 0 } } }) {
  const W = A.W, uKes = { value: 460 }, bos = new THREE.DataTexture(new Uint8Array([120, 96, 66, 255]), 1, 1); bos.needsUpdate = true;
  const mac = new THREE.DataTexture(A.mac, A.MN, A.MN); mac.magFilter = THREE.LinearFilter; mac.minFilter = THREE.LinearMipmapLinearFilter; mac.generateMipmaps = true; mac.needsUpdate = true;
  // su derinliği: 8 m'lik ızgaradan, 0..24 m → 0..255 (kıyı 0'da); kara tarafı da eğimli yazılır ki kıyı çizgisi yumuşak kalsın
  const N = A.N, dv = new Uint8Array(N * N); for (let i = 0; i < N * N; i++) { const d = -A.H[i]; dv[i] = Math.max(0, Math.min(255, d < 0 ? 40 + d * 10 : 40 + Math.min(215, d * 9))); } const der = new THREE.DataTexture(dv, N, N, THREE.RedFormat); der.magFilter = der.minFilter = THREE.LinearFilter; der.unpackAlignment = 1; der.needsUpdate = true;
  const U = { uMac: { value: mac }, uTop: { value: T.top }, uOkr: { value: T.okr }, uKay: { value: T.kay }, uKir: { value: T.kir }, uHav: { get value() { return hav.doku.value || bos; } }, uHv: hav.k };
  function araziMat(uzak) { const m = new THREE.MeshLambertMaterial(); m.onBeforeCompile = s => { Object.assign(s.uniforms, U); s.vertexShader = s.vertexShader.replace('#include <common>', '#include <common>\nvarying vec3 vW; varying vec3 vN2;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvW=(modelMatrix*vec4(position,1.)).xyz; vN2=normal;');
    s.fragmentShader = s.fragmentShader.replace('#include <common>', `#include <common>
varying vec3 vW; varying vec3 vN2; uniform sampler2D uMac,uTop,uOkr,uKay,uKir,uHav; uniform float uHv; float zH=0., zK=0.;
vec4 tksz(sampler2D t, vec2 u, float k){ vec2 dx=dFdx(u), dy=dFdy(u); float l=k*9., f=fract(l), i=floor(l); vec2 a=sin(vec2(3.1,7.3)*i)*.5, b=sin(vec2(3.1,7.3)*(i+1.))*.5; vec4 p=textureGrad(t,u+a,dx,dy), q=textureGrad(t,u+b,dx,dy); return mix(p,q,smoothstep(.2,.8,f-.12*(p.a-q.a))); }
const mat2 D1=mat2(.829,.559,-.559,.829), D2=mat2(.454,-.891,.891,.454);`)
      .replace('#include <map_fragment>', `vec2 g=vW.xz, mu=g/${W.toFixed(1)}+.5; vec4 M=texture2D(uMac,mu); vec3 vn=normalize(vN2); float eg=1.-vn.y, ds=length(cameraPosition-vW);
float n1=texture2D(uTop,D1*g*.0061).a, n2=texture2D(uOkr,D2*g*.0231+.31).a, n3=texture2D(uKir,g*.0017+.7).a; float ton=n1*.5+n2*.3+n3*.45+(M.b-.5)*.9; // büyük lekeler: 40–600 m
vec2 ut=D1*g, uo=D2*g; ${uzak ? 'float yk=0.; float kn=texture2D(uKir,D2*g*.0043+.19).a, km=texture2D(uKir,D1*g*.0037+.57).a; vec4 a=tksz(uTop,ut*.052,kn), b=tksz(uOkr,uo*.047,km); a.rgb=mix(vec3(.162,.099,.047),a.rgb,.62); b.rgb=mix(vec3(.271,.160,.073),b.rgb,.62);' : `float yk=1.-smoothstep(22.,84.,ds); float kn=texture2D(uKir,D2*g*.0043+.19).a, km=texture2D(uKir,D1*g*.0037+.57).a; vec4 a=tksz(uTop,ut*.052,kn), b=tksz(uOkr,uo*.047,km); a.rgb=mix(vec3(.162,.099,.047),a.rgb,.62); b.rgb=mix(vec3(.271,.160,.073),b.rgb,.62); if(yk>.003){ vec4 a2=tksz(uTop,ut*.36,texture2D(uKir,D2*g*.021+.41).a), b2=tksz(uOkr,uo*.31,texture2D(uKir,D1*g*.019+.83).a); float ye2=smoothstep(14.,62.,ds); a2.rgb=mix(a2.rgb,vec3(.162,.099,.047),ye2*.72); b2.rgb=mix(b2.rgb,vec3(.271,.160,.073),ye2*.72); a2.a=mix(a2.a,.5,ye2*.7); b2.a=mix(b2.a,.5,ye2*.7); float la=dot(a.rgb,vec3(.333)), lb=dot(b.rgb,vec3(.333)); a=mix(a,vec4(a2.rgb*(.62+la*3.4),a2.a),yk); b=mix(b,vec4(b2.rgb*(.62+lb*2.3),b2.a),yk); }`}
float ok=smoothstep(.40,.66,ton+(b.a-a.a)*.24); vec3 c=mix(a.rgb*vec3(1.30,1.24,1.18),b.rgb*vec3(1.08,1.05,1.02),ok); zH=mix(a.a,b.a*.8,ok);
c=mix(c,c*vec3(1.12,.89,.76),smoothstep(.50,.82,n3+n2*.24-.10)*.5); // kızıl killi lekeler
float kz=M.r*(.7+.6*n2); if(kz>.02){ c=mix(c,a.rgb*vec3(1.0,.90,.80)*(.78+.5*a.a),clamp(kz,0.,1.)*.85); } // kazılmış, karıştırılmış toprak
{ float ky=smoothstep(.62,.73,n1*.56+n3*.30+eg*1.1+(a.a-.5)*.10)*(1.-M.r); if(ky>.01){ vec4 k=${uzak ? 'texture2D(uKay,uo*.021)' : 'mix(texture2D(uKay,uo*.021),texture2D(uKay,uo*.105),yk)'}; float ye=max(0.,k.g-max(k.r,k.b)); k.rgb=vec3(k.r+ye*.42,k.g-ye*.34,k.b+ye*.10)*vec3(1.42,1.30,1.22); ky=smoothstep(.2,.8,ky+(k.a-.5)*.7); c=mix(c,k.rgb,ky*.92); zH=mix(zH,k.a*1.6,ky); } } // seyrek otlu kayalık yamalar (yeşili zeytin/sarıya çekilmiş)
float kr=smoothstep(.16,.34,eg+M.a*.16+(a.a-.5)*.10+(n2-.5)*.06); if(kr>.004){ vec2 aw=pow(abs(vn.xz)+.001,vec2(4.)); aw/=aw.x+aw.y; ${uzak ? 'vec4 q=texture2D(uKir,vW.zy*.031)*aw.x+texture2D(uKir,vW.xy*.031)*aw.y;' : 'float kf=mix(.031,.12,step(.5,yk)); vec4 q=texture2D(uKir,vW.zy*.031)*aw.x+texture2D(uKir,vW.xy*.031)*aw.y; if(yk>.003) q=mix(q,texture2D(uKir,vW.zy*.14)*aw.x+texture2D(uKir,vW.xy*.14)*aw.y,yk*.75);'}
 float kt=vW.y*.62+n2*2.6+n1*2.; float bn=.5+.5*sin(kt)*sin(kt*.37+1.7); vec3 kc=mix(q.rgb*vec3(1.42,1.33,1.18),b.rgb*vec3(1.22,.98,.76),smoothstep(.56,.78,bn)*.72); kc*=.80+.34*smoothstep(.0,.25,abs(fract(kt*.5)-.5)); c=mix(c,kc,kr); zH=mix(zH,q.a*2.4,kr); zK=kr; }
if(vW.y<3.4){ float ku=smoothstep(3.4,1.5,vW.y+n2*1.1); vec3 kc=b.rgb*vec3(1.42,1.36,1.24); c=mix(c,kc,ku*(1.-kr*.8)); c*=1.-.46*smoothstep(1.15,.30,vW.y+(n2-.5)*.5); } // kumsal ve ıslak kum
c*=.78+.50*smoothstep(.15,.85,n1*.62+n2*.10+n3*.43); c=mix(vec3(dot(c,vec3(.3,.5,.2))),c,.86);
if(uHv>.004){ vec3 h=texture2D(uHav,mu).rgb; h*=.70+n1*.35+n2*.25; c=mix(c,h,uHv*(1.-kr*.7)); }
c=mix(vec3(dot(c,vec3(.3,.5,.2))),c,.68)*.97; // görsellerdeki toprak: turuncu değil, kahverengi (varsayılan 'renkli' tarz doygunluğu artırıyor)
diffuseColor.rgb*=c;`);
    if (!uzak && !hafif) s.fragmentShader = s.fragmentShader.replace('#include <normal_fragment_maps>', `#include <normal_fragment_maps>
{ float f=(1.-smoothstep(8.,46.,ds))*.055; if(f>.0005){ vec3 sx=dFdx(-vViewPosition), sy=dFdy(-vViewPosition), r1=cross(sy,normal), r2=cross(normal,sx); float dt=dot(sx,r1); vec3 gr=sign(dt)*(dFdx(zH)*r1+dFdy(zH)*r2)*f; gr*=min(1.,.75*abs(dt)/max(length(gr),1e-9)); /* eğim sınırı: yakın zeminde kara nokta olmasın */ normal=normalize(abs(dt)*normal-gr); } }`);
  }; m.customProgramCacheKey = () => 'zemin52' + (uzak ? 'u' : hafif ? 'h' : ''); return m; }

  // ------------------------------------------------------------ deniz: derinliğe göre renk, iki kayan dalga dokusu, gökyüzü yansıması, güneş yolu, kıyı köpüğü
  const SU = { uDal: { value: T.dal }, uDer: { value: der }, uTs: { value: 0 }, uGy: { value: new THREE.Vector3(0, 1, 0) }, uGr: { value: new THREE.Color('#ffe2b4') }, uUst: { value: new THREE.Color('#8fb2d6') }, uUf: { value: new THREE.Color('#cdc6b6') } };
  function suMat(uzak) { return new THREE.ShaderMaterial({ fog: true, transparent: !uzak, depthWrite: true, uniforms: { ...THREE.UniformsUtils.clone(THREE.UniformsLib.fog), ...SU, uKes }, vertexShader: `varying vec3 vW;
#include <fog_pars_vertex>
void main(){ vec4 w=modelMatrix*vec4(position,1.); vW=w.xyz; vec4 mvPosition=viewMatrix*w; gl_Position=projectionMatrix*mvPosition;
#include <fog_vertex>
${uzak ? uzakV : ''} }`, fragmentShader: `varying vec3 vW; uniform sampler2D uDal,uDer; uniform float uTs,uKes; uniform vec3 uGy,uGr,uUst,uUf;
#include <common>
#include <fog_pars_fragment>
void main(){ ${uzak ? 'if(vFogDepth<uKes) discard;' : ''} vec3 e=cameraPosition-vW; float ds=length(e); e/=ds; vec2 g=vW.xz; vec2 dm=g/${(A.B * N).toFixed(1)}+${(((N - 1) / 2 + .5) / N).toFixed(6)};
 float ic=step(0.,dm.x)*step(dm.x,1.)*step(0.,dm.y)*step(dm.y,1.); float dr=ic>.5?(texture2D(uDer,dm).r*255.-40.)/9.:24.; dr=mix(24.,dr,ic); if(dr<-2.4) discard; // su derinliği (m); kara üstünde su çizilmez (uçaktan uzak kara köpük beyazı görünmesin)
 float t=uTs; vec3 w1=texture2D(uDal,g*.0143+vec2(t*.0060,t*.0035)).rgb-.5, w2=texture2D(uDal,g.yx*.067+vec2(-t*.013,t*.015)).rgb-.5, w3=texture2D(uDal,g*.31+vec2(t*.043,-t*.031)).rgb-.5; float y1=exp(-ds*.0011), y2=exp(-ds*.006), y3=exp(-ds*.03);
 vec2 eg=w1.xy*.24*y1+w2.xy*.34*y2+w3.xy*.42*y3; eg*=mix(.35,1.,smoothstep(0.,4.,dr)); vec3 n=normalize(vec3(-eg.x,1.,-eg.y)); float yk=w1.z+w2.z*.5;
 vec3 c=mix(vec3(.120,.225,.205),vec3(.026,.088,.122),smoothstep(.4,5.,dr)); c=mix(c,vec3(.010,.042,.080),smoothstep(4.,17.,dr+yk*3.)); c*=1.+yk*.55; // kıyı camgöbeği → açık lacivert
 float uz=1.-exp(-ds*.0045); vec3 ny=normalize(vec3(n.x*mix(.55,.25,uz),1.,n.z*mix(.55,.25,uz))); float nv=max(dot(ny,e),.0), fr=.02+.98*pow(1.-nv,5.); fr=fr/(1.+fr*1.9); vec3 r=reflect(-e,n); vec3 gk=mix(uUf*.86,uUst,smoothstep(-.10,.30,r.y+uz*.26)); c=mix(c,gk,fr);
 vec3 h=normalize(e+uGy); float gp=mix(260.,46.,clamp(ds/900.,0.,1.)); float pr=pow(max(dot(n,h),0.),gp)*(gp+8.)*.018; float kv=.35+1.3*smoothstep(-.08,.30,w2.z*y2+w3.z*y3+w1.z*.6); c+=uGr*min(pr*kv,3.2)*.55; // güneş yolu
 float kp=texture2D(uDal,g*.071+t*.006).b, kq=texture2D(uDal,g*.23-t*.012).b, vr=.5+.5*sin(dr*3.6+t*.75+kp*5.); float ko=smoothstep(1.35,.05,dr+(kp-.5)*1.1)*(.35+.65*vr); ko=max(ko,smoothstep(.62,.95,vr)*smoothstep(3.2,.6,dr)*.55); ko*=smoothstep(.30,.62,kq*.6+kp*.5+ko*.18); ko=max(ko,smoothstep(.24,.40,w2.z*.8+w1.z*.35+w3.z*.25)*smoothstep(.46,.66,kq+w3.z*.5)*.42*y1*smoothstep(3.,9.,dr)); c=mix(c,vec3(.80,.80,.76),clamp(ko,0.,.92)); // köpük
 gl_FragColor=vec4(c,${uzak ? '1.' : 'mix(.42,1.,max(smoothstep(-.1,1.9,dr),ko))'});
#include <tonemapping_fragment>
#include <colorspace_fragment>
#ifdef USE_FOG
 { float fg=smoothstep(fogNear,fogFar,vFogDepth); gl_FragColor.rgb=mix(gl_FragColor.rgb,fogColor,fg*.58); }
#endif
 gl_FragColor.rgb=stilEk(gl_FragColor.rgb);
}` }); }
  const deniz = new THREE.Mesh(new THREE.PlaneGeometry(36000, 36000).rotateX(-Math.PI / 2), suMat(false)); deniz.renderOrder = 2; deniz.frustumCulled = false;

  // ------------------------------------------------------------ uzak katman
  const uzak = new THREE.Group(); { const ad = Math.max(A.B, W / 100), yr = ad / 2, n = Math.round(W / ad) + 1, P = new Float32Array(n * n * 3), Q = new Float32Array(n * n * 3), I = new Uint32Array((n - 1) * (n - 1) * 6); let q = 0; for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) { const x = -W / 2 + i * ad, z = -W / 2 + j * ad, h = A.al(x, z), a = A.al(x - yr, z) - A.al(x + yr, z), b = A.al(x, z - yr) - A.al(x, z + yr), l = Math.hypot(a, ad, b); P[q] = x; P[q + 1] = h; P[q + 2] = z; Q[q] = a / l; Q[q + 1] = ad / l; Q[q + 2] = b / l; q += 3; }
    q = 0; for (let j = 0; j < n - 1; j++) for (let i = 0; i < n - 1; i++) { const a = j * n + i; if (Math.max(P[a * 3 + 1], P[a * 3 + 4], P[(a + n) * 3 + 1], P[(a + n) * 3 + 4]) < -1.5) continue; I[q++] = a; I[q++] = a + n; I[q++] = a + 1; I[q++] = a + 1; I[q++] = a + n; I[q++] = a + n + 1; }
    const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.BufferAttribute(P, 3)); g.setAttribute('normal', new THREE.BufferAttribute(Q, 3)); g.setIndex(new THREE.BufferAttribute(I.slice(0, q), 1));
    const ar = new THREE.Mesh(g, uzakYap(araziMat(true), uKes)), su = new THREE.Mesh(new THREE.PlaneGeometry(UZ * 1.9, UZ * 1.9, 8, 8).rotateX(-Math.PI / 2), suMat(true)), sil = new THREE.Mesh(new THREE.BufferGeometry().setAttribute('position', new THREE.Float32BufferAttribute([0, 0, 0, 0, 0, 0, 0, 0, 0], 3)), new THREE.MeshBasicMaterial({ colorWrite: false, depthWrite: false, depthTest: false, fog: false }));
    ar.onBeforeRender = (r, s, cam) => { const p = cam.position, k = Math.hypot(1, Math.tan((cam.fov || 60) * Math.PI / 360) * (cam.aspect || 2)); /* yakın parçalar çevreye far + 60 m yarıçapla kurulur; ekranın kenarında aynı derinlik k kat uzaktır, oradaki boşluğu uzak katman doldurur (kuşbakışındaki beyaz üçgenler) */ uKes.value = cam.far > 520 || p.y > A.al(p.x, p.z) + 40 ? 70 : Math.max(70, Math.min(cam.far - 24, (cam.far + 60) / k)); }; /* havada yakın parçalar henüz yüklenmemişse boşluk kalmasın: uzak arazi ayağın altına kadar çizilir, yakın dünya üstünü kapatır */ sil.onBeforeRender = r => r.clearDepth(); // yakın dünya her zaman uzağın üstüne çizilir
    ar.renderOrder = -9; su.renderOrder = -8; sil.renderOrder = -7; for (const o of [ar, su, sil]) { o.frustumCulled = false; o.castShadow = o.receiveShadow = false; uzak.add(o); } }
  return { U, uKes, mac, der, araziMat: () => araziMat(false), deniz, uzak,
    guncelle(dt, isik) { SU.uTs.value = (SU.uTs.value + dt) % 4000; SU.uGy.value.copy(isik.yon); SU.uGr.value.copy(isik.gun); SU.uUf.value.copy(isik.pus); SU.uUst.value.copy(isik.ust).multiply(uk); },
    sil() { for (const o of [deniz, ...uzak.children]) { o.removeFromParent(); o.geometry.dispose(); o.material.dispose(); } mac.dispose(); der.dispose(); bos.dispose(); for (const k in T) T[k].dispose(); } }; }
const uk = new THREE.Color(.42, .56, .80);
