// SON CEPHE – profil salonu: camlı araba galerisi (3B). Lobinin sahnesine eklenir, sayfa kapanınca bütün geometri ve dokusuyla kaldırılır.
// Ölçüler kullanıcının görselinden: 739x415'lik karedeki noktalar kamera ışınıyla dünyaya çevrilir (yer). Kamera sabittir; ekran oranı değişince yalnız görüş genişler.
import * as THREE from './lib/three.module.js';
import { ARACLAR, ARAC_YUK } from './arac.js';
const V3 = THREE.Vector3, F = 415 / (2 * Math.tan(Math.PI / 12)), GOZ = .99, DK = 5.07, CX = 358, CY = 188, HS = 4.62; // odak (piksel), göz yüksekliği, karakterin uzaklığı, ufkun görseldeki yeri, camın üst kenarı
const YUK = .2; // platformun yüksekliği
// görseldeki (x, y) noktasının h yüksekliğindeki düzlemde dünyadaki yeri
const yer = (x, y, h = 0) => { const D = (GOZ - h) * F / (y - CY); return new V3((x - CX) / F * D, h, DK - D); };
// cam duvarın yerden görünüşü: [x, kameraya uzaklık]
const DUVAR = [[-7.6, 5], [-7.3, 12], [-7.05, 18], [-6.87, 24.4], [-5.2, 27.7], [-3.2, 30], [-.8, 31.4], [1.7, 31.7], [3.6, 30.6], [5.1, 28.4]], SAG = [[5.1, 28.4], [5.25, 22], [5.45, 15], [5.7, 5]];
// araç yerleri: [x, z, yön, hedef boy, levha: x, y, z, en, boy, dönüş]. 0: solda önde, 1: ortada solda, 2: sağda
const PARK = [[-3.62, -4.85, .80, 3.42, -1.49, .435, -1.95, 1.16, .195, .95], [-2.05, -10.95, .98, 3.0, -1.016, .469, -4.53, .886, .175, 0], [1.72, -9.55, -.50, 2.62, 1.546, .384, -5.43, 1.064, .21, 0]];

// köşe renkli yüzey toplayıcı: bütün yapı tek geometride durur
class Topla { constructor() { this.p = []; this.c = []; this.u = []; this.k = []; this.i = []; }
  nok(v, r, u = 0, w = 0, k = 0) { this.p.push(v.x, v.y, v.z); this.c.push(r.r, r.g, r.b); this.u.push(u, w); this.k.push(k); return this.p.length / 3 - 1; }
  dort(a, b, c, d, ra, rb = ra, rc = rb, rd = ra, k = 0) { const n = [this.nok(a, ra, 0, 0, k), this.nok(b, rb, 1, 0, k), this.nok(c, rc, 1, 1, k), this.nok(d, rd, 0, 1, k)]; this.i.push(n[0], n[1], n[2], n[0], n[2], n[3]); return this; }
  kutu(x0, x1, y0, y1, z0, z1, on, yan = on, alt = on) { const p = (x, y, z) => new V3(x, y, z); this.dort(p(x0, y0, z1), p(x1, y0, z1), p(x1, y1, z1), p(x0, y1, z1), alt, alt, on, on); this.dort(p(x1, y0, z1), p(x1, y0, z0), p(x1, y1, z0), p(x1, y1, z1), yan); this.dort(p(x0, y0, z0), p(x0, y0, z1), p(x0, y1, z1), p(x0, y1, z0), yan); this.dort(p(x0, y1, z1), p(x1, y1, z1), p(x1, y1, z0), p(x0, y1, z0), on); return this; }
  // yol boyunca kesit: P [{ x, z, nx, nz }], K [[içe kayma, y, renk]]
  boyunca(P, K) { for (let i = 0; i < P.length - 1; i++) for (let j = 0; j < K.length - 1; j++) { const n = (q, k) => new V3(q.x + q.nx * k[0], k[1], q.z + q.nz * k[0]); this.dort(n(P[i], K[j]), n(P[i + 1], K[j]), n(P[i + 1], K[j + 1]), n(P[i], K[j + 1]), K[j][2], K[j][2], K[j + 1][2], K[j + 1][2]); } return this; }
  geo(ek) { const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(this.p, 3)); g.setAttribute('color', new THREE.Float32BufferAttribute(this.c, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(this.u, 2)); if (ek) g.setAttribute('tur', new THREE.Float32BufferAttribute(this.k, 1)); g.setIndex(this.i); return g; } }
const R = s => new THREE.Color(s);
const yol = (L, n) => { const c = new THREE.CatmullRomCurve3(L.map(([x, D]) => new V3(x, 0, DK - D)), false, 'centripetal'), P = c.getPoints(n); return P.map((p, i) => { const a = P[Math.max(0, i - 1)], b = P[Math.min(P.length - 1, i + 1)], tx = b.x - a.x, tz = b.z - a.z, l = Math.hypot(tx, tz) || 1; return { x: p.x, z: p.z, nx: -tz / l, nz: tx / l }; }); };

function dis(man, zaman) { return new THREE.ShaderMaterial({ uniforms: { uM: { value: man }, uT: zaman }, toneMapped: false, side: 2, vertexShader: 'varying vec3 vP; void main(){ vec4 w=modelMatrix*vec4(position,1.); vP=w.xyz; gl_Position=projectionMatrix*viewMatrix*w; }',
  fragmentShader: `uniform sampler2D uM; uniform float uT; varying vec3 vP;
void main(){ vec3 d=vP-cameraPosition; float z=max(.5,-d.z), u=d.x/z, v=d.y/z; if(v<0.) u+=sin(uT*1.1+v*1400.)*.0016+sin(uT*.7-v*620.)*.001; vec3 c=texture2D(uM,vec2(u/2.3+.5,(v+.10)/.56)).rgb;
 float s=vP.x*.42+vP.y*.55, k=smoothstep(.0,.10,fract(s))*smoothstep(.42,.32,fract(s)); c=mix(c,vec3(1.),k*.045); // camdaki çapraz ışık
 c=mix(c,vec3(1.),exp(-(${HS.toFixed(2)}-vP.y)*3.4)*.30); c=pow(c,vec3(1.16)); c*=mix(.72,.97,smoothstep(.0,1.1,vP.y)); gl_FragColor=vec4(c,1.);
#include <colorspace_fragment>
  gl_FragColor.rgb = stilRenk(gl_FragColor.rgb);
}` }); }
// zemin: koyu taş; camın, dikmelerin ve üst ışığın yansıması gölgelendiricide hesaplanır (sahne ikinci kez çizilmez). tur 0: taş, 1: platform
function zeminM(man, tas) { return new THREE.ShaderMaterial({ uniforms: { uM: { value: man }, uS: { value: tas } }, toneMapped: false, vertexShader: 'attribute float tur; varying vec3 vP; varying float vK; void main(){ vec4 w=modelMatrix*vec4(position,1.); vP=w.xyz; vK=tur; gl_Position=projectionMatrix*viewMatrix*w; }',
  fragmentShader: `uniform sampler2D uM, uS; varying vec3 vP; varying float vK;
float cz(float x,float a,float g){ float d=(x-a)/g; return exp(-d*d); }
void main(){ vec3 d=vP-cameraPosition; float D=-d.z; vec3 V=normalize(d); vec3 t=texture2D(uS,vP.xz*(vK>.5?.62:.17)).rgb, t2=texture2D(uS,vP.xz*.043+.31).rgb;
 vec3 N=normalize(vec3((t.b-.5)*.034+(t.g-.5)*.022,1.,(t.g-.5)*.030)), Y=reflect(V,N);
 float s=(vP.z+26.)/max(.02,-Y.z), qx=vP.x+Y.x*s, qy=vP.y+Y.y*s, u=Y.x/max(.02,-Y.z), v=Y.y/max(.02,-Y.z);
 vec3 y=texture2D(uM,vec2(u/2.3+.5,(v+.10)/.56),3.5).rgb; float dk=cz(qx,-6.9,.42)+cz(qx,-3.95,.24)+cz(qx,-1.45,.24)+cz(qx,1.1,.24)+cz(qx,3.8,.24)+cz(qx,5.2,.42); y=mix(y,vec3(1.),min(1.,dk)*.55);
 float ust=smoothstep(${HS.toFixed(2)}-.3,${HS.toFixed(2)}+.5,qy); y=mix(y,vec3(.035,.05,.085),ust); y+=vec3(1.)*cz(qy,${HS.toFixed(2)}+.1,.55)*.55;
 float f=mix(.02,.30,pow(1.-clamp(-dot(V,N),0.,1.),4.6))*mix(.6,1.,t.r)*mix(.8,1.1,t.b); y*=vec3(.80,.86,1.12);
 vec3 b=mix(vec3(.0035,.0035,.0055),vec3(.013,.014,.024),smoothstep(3.5,4.6,D)); b=mix(b,vec3(.044,.052,.104),smoothstep(4.5,6.6,D)); b=mix(b,vec3(.060,.064,.105),smoothstep(7.,12.,D));
 b*=mix(.62,1.30,t.g)*mix(.75,1.2,t2.g)*mix(.42,1.,t.r); if(vK>.5){ b*=.62; f*=.62; vec2 g=abs(fract(vP.xz*2.6)-.5); b*=mix(.55,1.,smoothstep(.5,.455,max(g.x,g.y))); }
 f*=smoothstep(3.1,5.6,D); gl_FragColor=vec4(b+y*f,1.);
#include <colorspace_fragment>
  gl_FragColor.rgb = stilRenk(gl_FragColor.rgb);
}` }); }

// levha: mavi çift çerçeve, yarı saydam zemin, dar beyaz yazı
function levhaDoku(ad, not) { const c = document.createElement('canvas'); c.width = 512; c.height = 96; const x = c.getContext('2d'); x.fillStyle = 'rgba(84,96,156,.62)'; x.fillRect(3, 3, 506, 90); const g = x.createLinearGradient(0, 0, 0, 96); g.addColorStop(0, 'rgba(255,255,255,.16)'); g.addColorStop(1, 'rgba(30,36,84,.22)'); x.fillStyle = g; x.fillRect(3, 3, 506, 90);
  x.strokeStyle = 'rgba(190,204,255,.95)'; x.lineWidth = 4; x.strokeRect(3, 3, 506, 90); x.strokeStyle = 'rgba(226,233,255,.9)'; x.lineWidth = 2.5; x.strokeRect(15, 14, 482, 68); x.fillStyle = '#fff'; x.textAlign = 'center'; x.textBaseline = 'middle'; let b = 46; const t = not ? `${ad} · ${not}` : ad; do x.font = `600 ${b--}px "Barlow Condensed",Oswald,Arial,sans-serif`; while (x.measureText(t).width > 452 && b > 18); x.shadowColor = 'rgba(10,16,60,.7)'; x.shadowBlur = 5; x.fillText(t, 256, 50); const d = new THREE.CanvasTexture(c); d.colorSpace = THREE.SRGBColorSpace; d.anisotropy = 4; return d; }
const isikDoku = () => { const c = document.createElement('canvas'); c.width = 4; c.height = 64; const x = c.getContext('2d'), g = x.createLinearGradient(0, 0, 0, 64); for (let i = 0; i <= 8; i++) { const t = i / 8, a = Math.exp(-(((t - .5) * 5.2) ** 2)); g.addColorStop(t, `rgb(${[255, 255, 255].map(v => Math.round(v * a)).join()})`); } x.fillStyle = g; x.fillRect(0, 0, 4, 64); return new THREE.CanvasTexture(c); };
const golgeDoku = () => { const c = document.createElement('canvas'); c.width = c.height = 64; const x = c.getContext('2d'), m = x.createImageData(64, 64); for (let i = 0; i < 4096; i++) { const a = Math.abs((i % 64 - 31.5) / 32), b = Math.abs(((i >> 6) - 31.5) / 32), k = v => 1 - Math.min(1, Math.max(0, (v - .52) / .46)) ** 1.4; m.data[i * 4 + 3] = 235 * Math.max(0, k(a)) * Math.max(0, k(b)); } x.putImageData(m, 0, 0); return new THREE.CanvasTexture(c); };

// C: scene, camera, renderer, EK, canvas, ARAC, ASSETS, loadSet, oneAl, lobby(), lobbyCam(), yok(model): pakette yok, birak(modeller), az(): düşük grafik
export function salonKur(C) {
  const { scene, camera, renderer, EK } = C, zaman = { value: 0 }; let A = null, no = 0, olcek = 1; // A: açık salon
  const doku = (url, srgb) => new Promise(r => new THREE.ImageLoader().load(url, im => { const t = new THREE.Texture(im); if (srgb) t.colorSpace = THREE.SRGBColorSpace; else t.wrapS = t.wrapT = THREE.RepeatWrapping; t.anisotropy = C.az() ? 2 : 8; t.needsUpdate = true; r(t); }, undefined, () => r(new THREE.Texture())));
  function yapi() { const Y = new Topla(), sol = yol(DUVAR, 40), sag = yol(SAG, 8), hepsi = [...sol, ...sag.slice(1)], ISIK = R('#ffffff'), GRI = R('#8d98b0'), KOYU = R('#4c586d');
    // üst kuşak: cam üstü kalın ışık, gri bant, ince ikinci ışık, tavana dönüş
    Y.boyunca(sol, [[.02, HS - .05, R('#c3cbe0')], [.10, HS - .04, R('#eef2fb')], [.12, HS + .02, ISIK], [.13, HS + .17, ISIK], [.16, HS + .20, R('#aeb8cc')], [.34, HS + .38, GRI], [.36, HS + .40, R('#dfe6f2')], [.38, HS + .47, R('#e9eef8')], [.42, HS + .49, R('#7a869c')], [1.3, HS + .70, KOYU]]);
    Y.boyunca(sag, [[.02, HS - .05, R('#c3cbe0')], [.10, HS - .04, R('#eef2fb')], [.12, HS + .02, ISIK], [.13, HS + .17, ISIK], [.16, HS + .20, R('#aeb8cc')], [.34, HS + .38, GRI], [.42, HS + .49, R('#6b7484')], [1.3, HS + .70, R('#454d5a')]]);
    // tavan: kuşağın içinden izleyiciye doğru koyulaşan düzlem
    { const T = HS + .70, on = DK - 9; for (let i = 0; i < hepsi.length - 1; i++) { const a = hepsi[i], b = hepsi[i + 1], r = p => { const D = DK - p.z, k = Math.min(1, Math.max(0, (D - 14) / 14)), s = Math.min(1, Math.max(0, (p.x + 1) / 5)); return R('#1b2338').lerp(R('#212226'), s).lerp(R('#3d4a62').lerp(R('#343c49'), s), k); }, p = q => new V3(q.x + q.nx * 1.3, T, q.z + q.nz * 1.3), pa = p(a), pb = p(b); for (let j = 0; j < 4; j++) { const e = (v, t) => new V3(v.x, T, Math.max(v.z, v.z + (on - v.z) * t)), t0 = j / 4, t1 = (j + 1) / 4, q = [e(pa, t0), e(pb, t0), e(pb, t1), e(pa, t1)]; Y.dort(q[0], q[1], q[2], q[3], r(q[0]), r(q[1]), r(q[2]), r(q[3])); } } }
    // alt bant ve dikmeler
    Y.boyunca(sol, [[.10, -.02, R('#4b5170')], [.10, .16, R('#6a7294')], [.04, .20, R('#aeb6d2')], [.02, .22, R('#8f98bb')]]);
    const dik = (x, z, w, d, r1 = '#eef3ff', r2 = '#a9b4d2') => Y.kutu(x - w / 2, x + w / 2, 0, HS, z - d, z, R(r1), R(r2), R('#99a3c4'));
    const bul = xr => { const t = (xr - CX) / F; let e = null, f = 9; for (const p of sol) { const g = Math.abs(p.x / (DK - p.z) - t); if (g < f) { f = g; e = p; } } return e; };
    for (const xr of [230, 312, 389, 462]) { const p = bul(xr); dik(p.x + p.nx * .06, p.z + p.nz * .06, .085, .1); }
    dik(-6.78, DK - 24.3, .26, .3, '#dfe6f6', '#8d99bb'); for (const D of [19.4, 15.2, 11.6]) { const x = -6.9 - (24.4 - D) * .038; Y.kutu(x, x + .05, 0, HS, DK - D - .09, DK - D + .09, R('#e6ecfb'), R('#d5def2'), R('#99a3c4')); }
    // sağ duvar: üstten aydınlanan açık gri paneller
    { const L = [[0, '#59607f'], [.9, '#6e7596'], [2.0, '#a2a5b4'], [3.3, '#e4e5ea'], [HS, '#fbfbfc']], n = 8, s = [], P0 = SAG[0], P1 = SAG[SAG.length - 1]; for (let i = 0; i <= n; i++) { const t = i / n; s.push([P0[0] + (P1[0] - P0[0]) * t, P0[1] + (P1[1] - P0[1]) * t]); } for (let i = 0; i < n; i++) for (let j = 0; j < L.length - 1; j++) { const p = (q, y) => new V3(q[0], y, DK - q[1]), a = s[i], b = s[i + 1], g = i % 2 ? .93 : 1, r = c => R(c).multiplyScalar(g * (1 - i * .045)); Y.dort(p(a, L[j][0]), p(b, L[j][0]), p(b, L[j + 1][0]), p(a, L[j + 1][0]), r(L[j][1]), r(L[j][1]), r(L[j + 1][1]), r(L[j + 1][1])); }
      for (let i = 1; i < n; i++) { const a = s[i]; Y.kutu(a[0] - .03, a[0] - .005, 0, HS, DK - a[1] - .035, DK - a[1] + .035, R('#7d849c'), R('#8f96ac'), R('#5a617c')); } dik(5.02, DK - 28.2, .24, .3, '#f4f6fb', '#b4bccf'); }
    return Y; }
  function kur(man, tas) { const g = new THREE.Group(); g.name = 'salon'; const at = [], ek = (geo, m, r = 0) => { const o = new THREE.Mesh(geo, m); o.renderOrder = r; o.frustumCulled = false; at.push(geo, m); g.add(o); return o; };
    // cam ve dışarısı
    { const Y = new Topla(), s = yol(DUVAR, 40), w = R('#ffffff'); Y.boyunca(s, [[0, 0, w], [0, HS / 2, w], [0, HS + .1, w]]); ek(Y.geo(), dis(man, zaman)); }
    const Y = yapi(), Z = new Topla(), P = new Topla(), w = R('#ffffff'), v = (x, y, z) => new V3(x, y, z);
    Z.dort(v(-16, -.012, DK - 1), v(16, -.012, DK - 1), v(16, -.012, DK - 33), v(-16, -.012, DK - 33), w);
    // platformlar (üst yüz köşeleri görseldeki kenar çizgilerinden)
    const cokgen = (L, h) => { const s = THREE.ShapeUtils.triangulateShape(L.map(p => new THREE.Vector2(p.x, -p.z)), []), b = L.map(p => Z.nok(v(p.x, h, p.z), w, 0, 0, 1)); for (const [a, c, d] of s) Z.i.push(b[a], b[c], b[d]); };
    const yan = (a, b, y0, y1, r0, r1 = r0) => Y.dort(v(a.x, y0, a.z), v(b.x, y0, b.z), v(b.x, y1, b.z), v(a.x, y1, a.z), R(r0), R(r0), R(r1), R(r1));
    const A0 = yer(-330, 272, YUK), A1 = yer(105, 271, YUK), A2 = yer(253, 252.5, YUK), A3 = yer(268, 247.6, YUK), B1 = yer(409, 240.8, YUK), B2 = v(5.6, YUK, DK - 12.4); cokgen([A0, A1, A2, v(-1.05, YUK, DK - 11.4), B1, B2, v(5.4, YUK, DK - 20), v(-7.2, YUK, DK - 20)], YUK);
    const S0 = yer(228, 277, .07), S1 = yer(480, 261, .07), S2 = v(5.65, .07, DK - 10.9); cokgen([S0, S1, S2, B2, B1, A3, A2, yer(205, 262, .07)], .07);
    // ışık şeridi: üstte parlak tüp, altında koyu gölgelik
    const tup = (a, b, k = 1) => { const h = YUK, o = .03; const p = (q, y, d) => v(q.x, y, q.z + d); const K = [[h + .012, 0, '#cdb596'], [h - .008, o, '#f6e7cd'], [h - .045, o + .012, '#fffaf0'], [h - .085, o, '#f3dfc0'], [h - .115, 0, '#b8946c']]; for (let i = 0; i < K.length - 1; i++) Y.dort(p(a, K[i + 1][0], K[i + 1][1]), p(b, K[i + 1][0], K[i + 1][1]), p(b, K[i][0], K[i][1]), p(a, K[i][0], K[i][1]), R(K[i + 1][2]).multiplyScalar(k), undefined, R(K[i][2]).multiplyScalar(k)); yan(a, b, 0, h - .11, '#0d0e16', '#2a2320'); };
    tup(A0, A1); tup(A1, A2); tup(yer(267, 248, YUK), B1); yan(A2, v(-1.05, YUK, DK - 11.4), 0, YUK, '#12141e', '#23283a'); yan(B1, B2, .06, YUK, '#1d202c', '#4a4f62'); yan(S0, S1, 0, .045, '#0c0d14', '#171822'); yan(S1, S2, 0, .07, '#0c0d14', '#6d5d58'); Y.dort(v(S0.x, .045, S0.z + .01), v(S1.x, .045, S1.z + .01), v(S1.x, .072, S1.z), v(S0.x, .072, S0.z), R('#7c665c'), R('#8d7468'));
    // parıltılar: ışıkların çevresine toplamalı katman; üst kuşak, şeritler, yere dökülen sıcak ışık
    const par = (a, b, h, r) => P.dort(v(a.x, a.y - h, a.z), v(b.x, b.y - h, b.z), v(b.x, b.y + h, b.z), v(a.x, a.y + h, a.z), R(r)); const ust = yol([...DUVAR.slice(2), ...SAG.slice(1, 3)], 26).map(p => v(p.x + p.nx * .2, HS + .1, p.z + p.nz * .2)); for (let i = 0; i < ust.length - 1; i++) par(ust[i], ust[i + 1], .72, '#2a303c');
    const sr = (a, b, h, r) => par(v(a.x, YUK - .05, a.z + .06), v(b.x, YUK - .05, b.z + .06), h, r); sr(A0, A1, .24, '#6b5638'); sr(A1, A2, .24, '#6b5638'); sr(yer(267, 248, YUK), B1, .26, '#4a3d2b');
    const dok = (a, b, d, r) => P.dort(v(a.x, .004, a.z - d * .3), v(b.x, .004, b.z - d * .3), v(b.x, .004, b.z + d), v(a.x, .004, a.z + d), R(r)); dok(A0, A1, 1.1, '#3a2f22'); dok(A1, A2, 1.1, '#3a2f22');
    { const i = Z.i, p = Z.p; for (let k = 0; k < i.length; k += 3) { const [a, b, c] = [i[k] * 3, i[k + 1] * 3, i[k + 2] * 3], y = (p[b + 2] - p[a + 2]) * (p[c] - p[a]) - (p[b] - p[a]) * (p[c + 2] - p[a + 2]); if (y < 0) [i[k + 1], i[k + 2]] = [i[k + 2], i[k + 1]]; } } // hepsi yukarı bakar
    ek(Z.geo(true), zeminM(man, tas)); ek(Y.geo(), new THREE.MeshBasicMaterial({ vertexColors: true, toneMapped: false, fog: false, side: 2 }));
    const it = isikDoku(), gt = golgeDoku(); at.push(it, gt); ek(P.geo(), new THREE.MeshBasicMaterial({ map: it, vertexColors: true, toneMapped: false, fog: false, side: 2, transparent: true, depthWrite: false, blending: THREE.AdditiveBlending }), 3);
    const gm = new THREE.MeshBasicMaterial({ map: gt, color: 0, toneMapped: false, fog: false, transparent: true, depthWrite: false, opacity: .92 }); at.push(gm); at.push(man, tas); return { g, at, gm }; }

  // ---- araçlar
  const bos = a => { a.v?.sil(); a.gol?.removeFromParent(); a.gol?.geometry.dispose(); a.lev?.removeFromParent(); if (a.lev) { a.lev.geometry.dispose(); a.lev.material.map.dispose(); a.lev.material.dispose(); } a.v = a.gol = a.lev = null; a.ad = ''; };
  function levha(i, a, not) { const [, , , , x, y, z, w, h, d] = PARK[i], m = new THREE.Mesh(new THREE.PlaneGeometry(w, h), new THREE.MeshBasicMaterial({ map: levhaDoku(ARACLAR[a.ad].ad, not), transparent: true, depthWrite: false, toneMapped: false, fog: false })); m.position.set(x, y, z); m.rotation.y = d; m.renderOrder = 5; m.userData.y = y; A.g.add(m); a.lev = m; }
  async function arac(i, ad) { const a = A.L[i], b = A; if (a.ad === ad) return; bos(a); if (!ad || !ARACLAR[ad]) return; a.ad = ad; const ek = ARAC_YUK(ad), yok = ek.some(k => C.yok(k)); levha(i, a, yok ? 'paketi indir' : ''); a.yok = yok; if (yok) return;
    for (const k of ek) if (!C.ASSETS[k]) A.yeni.add(k); try { await C.loadSet(ek, '', () => {}); } catch { return; } if (A !== b || a.ad !== ad) return;
    const [x, z, d, boy] = PARK[i], v = a.v = new C.ARAC.Vehicle(ad, 0, 0, 0), agir = v.T.tip === 'agir', motor = v.T.tip === 'motor', s = Math.min(motor ? 1 : 9, boy * (agir ? .92 : 1) / v.len); v.root.removeFromParent(); v.root.scale.setScalar(s); v.root.position.set(x, YUK, z); v.root.rotation.set(0, d, 0); v.root.traverse(o => { if (o.isMesh) { o.castShadow = o.receiveShadow = false; } }); A.g.add(v.root);
    const w = v.wid * s * 1.5, l = v.len * s * 1.24, q = a.gol = new THREE.Mesh(new THREE.PlaneGeometry(w, l), A.gm); q.rotation.set(-Math.PI / 2, d, 0, 'YXZ'); q.position.set(x, YUK + .006, z); q.renderOrder = 1; A.g.add(q); }

  // ---- kamera: karakter ve ufuk görseldeki yerinde; z yakınlaştırma (parmakla), yakınken üst gövde ortalanır
  const orta = (a, b, t) => a + (b - a) * Math.min(1, Math.max(0, t));
  function kam() { if (!A) return false; const W = EK.W, H = EK.H, u = olcek, z = Math.min(3.6, Math.max(.8, C.lobby()?.v.z || 1)); camera.fov = 2 * Math.atan(H / (2 * F * u * z)) * 180 / Math.PI; camera.aspect = W / H; const hy = orta(202, 128, (z - 1.2) / 1.6), px = -11.5 * u * (1 - Math.min(1, Math.max(0, z - 1))), py = orta(hy - 207.5, 0, (z - 1) / .7) * u - (hy - CY) * u * z; camera.setViewOffset(W, H, -px, -py, W, H); camera.position.set(0, GOZ, DK); camera.rotation.set(0, 0, 0); camera.updateProjectionMatrix(); camera.updateMatrixWorld(); return true; }
  // ekran dikdörtgeni (dokunma ve deneme): i. aracın gövdesi + levhası
  const _k = new THREE.Box3(), _v = new V3(); function dikd(i) { const a = A?.L[i]; if (!a?.lev) return null; let x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9; const ek = o => { _k.setFromObject(o); for (let n = 0; n < 8; n++) { _v.set(n & 1 ? _k.max.x : _k.min.x, n & 2 ? _k.max.y : _k.min.y, n & 4 ? _k.max.z : _k.min.z).project(camera); const x = (_v.x + 1) / 2 * EK.W, y = (1 - _v.y) / 2 * EK.H; x0 = Math.min(x0, x); x1 = Math.max(x1, x); y0 = Math.min(y0, y); y1 = Math.max(y1, y); } }; ek(a.lev); const l = { x: x0, y: y0, w: x1 - x0, h: y1 - y0 }; if (a.v) ek(a.v.kasa || a.v.root); return { ad: a.ad, yok: !!a.yok, x: x0, y: y0, w: x1 - x0, h: y1 - y0, lev: l }; }

  const S = { get acik() { return !!A; }, get hazir() { return !!A?.g.visible; }, kam, dikd,
    // araçlar: en çok üç ad. u: arayüz ölçeği (görseldeki 1 pikselin ekrandaki karşılığı)
    async ac(L, u) { olcek = u || olcek; if (A) { kam(); return S.araclar(L); } if (!C.lobby()) return; const n = ++no; document.body.classList.add('sfSalon'); const [man, tas] = await Promise.all([doku('img/salon/salon_manzara.webp', true), doku('img/salon/salon_tas.webp')]); if (n !== no || !C.lobby()) { man.dispose(); tas.dispose(); return; }
      const k = kur(man, tas); A = { ...k, L: [{}, {}, {}], yeni: new Set(), gol: C.lobby().group.children[0]?.material }; if (A.gol) { A.golO = A.gol.opacity; A.gol.opacity = .26; } scene.add(k.g); kam(); document.body.classList.add('salonHazir'); return S.araclar(L); },
    araclar(L) { if (A) return Promise.all([0, 1, 2].map(i => arac(i, L[i] || ''))); },
    olcekle(u) { if (u > 0 && u !== olcek) { olcek = u; if (A) kam(); } },
    modeller: () => A ? A.L.flatMap(a => a.ad ? ARAC_YUK(a.ad) : []) : [],
    kare(dt) { if (!A) return; zaman.value += dt; for (let i = 0; i < 3; i++) { const l = A.L[i].lev; if (l) l.position.y = l.userData.y + Math.sin(zaman.value * 1.1 + i * 2) * .008; } },
    dokun(x, y) { let e = null, f = 1e9; for (let i = 0; i < 3; i++) { const d = dikd(i); if (!d) continue; const ic = q => x >= q.x - 6 && x <= q.x + q.w + 6 && y >= q.y - 6 && y <= q.y + q.h + 6; if (!ic(d)) continue; const m = ic(d.lev) ? -1 : Math.hypot(x - d.x - d.w / 2, y - d.y - d.h / 2); if (m < f) { f = m; e = i; } } return e; },
    // sahnenin fotoğrafı: yaz(ctx, en, boy) üstüne adı yazar
    foto(yaz) { renderer.shadowMap.needsUpdate = true; renderer.render(scene, camera); const k = C.canvas, c = document.createElement('canvas'); c.width = k.width; c.height = k.height; const x = c.getContext('2d'); x.drawImage(k, 0, 0); yaz?.(x, c.width, c.height); return new Promise(r => c.toBlob(b => { c.width = 0; r(b); }, 'image/jpeg', .92)); },
    // kapanış: sahne, dokular ve yalnız burada açılmış araç modelleri bırakılır; kamera lobinin kendi hesabına döner
    kapat() { no++; document.body.classList.remove('sfSalon', 'salonHazir'); if (!A) return; const a = A; A = null; for (const b of a.L) bos(b); if (a.gol) a.gol.opacity = a.golO; a.g.removeFromParent(); for (const q of a.at) q.dispose(); camera.clearViewOffset(); if (C.lobby()) C.lobbyCam(); C.birak([...a.yeni]); renderer.renderLists.dispose(); } };
  return S;
}
