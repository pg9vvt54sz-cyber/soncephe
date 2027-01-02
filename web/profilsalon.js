// SON CEPHE – profil sahnesi (152): hazır çizilmiş hangar, boş silah dolabı ve kaide resimlerinin üstünde oyuncunun gerçek 3B silahları, aracı ve karakteri; başkasının profilinde arkada ikinci aracı da durur. Lobinin sahnesine eklenir, sayfa kapanınca geometri ve dokusuyla kaldırılır.
// Kamera "tasarım pikseli" ile kurulur (1844 × 853); ölçüler uygulamadaki GarajDuzen ile aynıdır. Dolap sola, kimlik kartı ve araç sağa dayanır.
import * as THREE from './lib/three.module.js';
import { ARACLAR, ARAC_YUK } from './arac.js';
import { SILAH } from './tutus.js';
import * as DS from './desen.js';
import { olcu } from './lobi152.js';
const V3 = THREE.Vector3, F = 2600, GOZ = .918, CX = 922, CY = 430, KH = .07; // odak (tasarım pikseli), göz yüksekliği, ufuk noktası, kaidenin üstü
const sinir = (v, a, b) => Math.min(b, Math.max(a, v));
// tasarım noktasının h yüksekliğindeki düzlemdeki yeri · bilinen uzaklıktaki yeri (kamera uzayı: x sağ, y yukarı, -z ileri)
const yer = (X, Y, h = 0) => { const D = F * (GOZ - h) / (Y - CY); return new V3((X - CX) / F * D, h, -D); }, nokta = (X, Y, D) => new V3((X - CX) / F * D, GOZ - (Y - CY) / F * D, -D);
// dolabın rafları (orta Y, en, boy, uzaklık) · araçların yeri, yönü, en çok en ve boyu, kaidesinin ortası ve ölçeği
const YER_S = [[262, 118], [413, 118], [562, 118], [701, 108]].map(([Y, B]) => ({ Y, B, W: 370, D: 7 })), BENIM = [{ X: 1482, Y: 697, d: -.72, W: 700, B: 232, m: .62, kx: 1463, ky: 702, kk: 1.114 }], BASKASI = [{ X: 1500, Y: 680, d: -.72, W: 660, B: 214, m: .6, kx: 1481, ky: 683, kk: 1 }, { X: 1118, Y: 578, d: -.72, W: 340, B: 142, m: .5, kx: 1107, ky: 582, kk: .44 }];
const KAYMA = { s2: 130, s3: 275, a0: 245, a1: 120 }; // seçim şeridi altta açılınca seçilen yer görünsün diye görüntü yukarı kayar

const isikD = () => { const c = document.createElement('canvas'); c.width = c.height = 64; const x = c.getContext('2d'), m = x.createImageData(64, 64); for (let i = 0; i < 4096; i++) { const a = Math.abs((i % 64 - 31.5) / 32), b = Math.abs(((i >> 6) - 31.5) / 32), k = v => 1 - Math.min(1, Math.max(0, (v - .42) / .56)) ** 1.3; m.data[i * 4 + 3] = 240 * Math.max(0, k(a)) * Math.max(0, k(b)); } x.putImageData(m, 0, 0); return new THREE.CanvasTexture(c); };
// silahın çevresindeki iz halkası: üç yay, ince ışık, kıvılcımlar. Dört silah aynı geometriyi paylaşır; tek çizim. tur: 0 yay, 1 kıvılcım
function haleGeo() { const N = 26;
  const P = [], Q = [], I = []; const yay = (a0, a1, r, kal, hiz) => { const b = P.length / 4; for (let i = 0; i <= N; i++) for (const s of [-1, 1]) { P.push(a0 + (a1 - a0) * i / N, s, i / N, 0); Q.push(r, kal, hiz, 0); } for (let i = 0; i < N; i++) { const k = b + i * 2; I.push(k, k + 1, k + 2, k + 2, k + 1, k + 3); } };
  yay(2.35, 3.95, 1.0, .85, .5); yay(4.95, 6.0, .98, .85, .62); yay(3.95, 4.75, .80, .5, .8); yay(.75, 1.35, .95, .4, .45);
  let t = 7; const rs = () => (t = (t * 16807) % 2147483647) / 2147483647; for (let i = 0; i < 16; i++) { const b = P.length / 4, ac = rs() * 6.283, r = .72 + rs() * .5, f = rs(), w = .5 + rs(); for (const [x, y] of [[-1, -1], [1, -1], [1, 1], [-1, 1]]) { P.push(ac, x, y, 1); Q.push(r, w, .15 + f * .3, f); } I.push(b, b + 1, b + 2, b, b + 2, b + 3); }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(new Float32Array(P.length / 4 * 3), 3)); g.setAttribute('p1', new THREE.Float32BufferAttribute(P, 4)); g.setAttribute('p2', new THREE.Float32BufferAttribute(Q, 4)); g.setIndex(I); return g; }
const haleM = zaman => new THREE.ShaderMaterial({ uniforms: { uT: zaman, uR: { value: new THREE.Color() }, uB: { value: new THREE.Vector4(1, .3, .1, 1) } }, transparent: true, depthWrite: false, blending: THREE.AdditiveBlending, side: 2, toneMapped: false,
  vertexShader: `attribute vec4 p1, p2; uniform float uT; uniform vec4 uB; varying vec4 vQ; void main(){ vec3 p; float s = uT * .16 * p2.z;
 if(p1.w < .5){ float a = p1.x + sin(uT * .55 * p2.z + p1.x * .3) * .16, k = sin(3.14159 * p1.z); p = vec3(cos(a) * uB.x * p2.x, sin(a) * uB.y * p2.x, sin(a) * uB.x * .30); p.xy += normalize(vec2(cos(a) / uB.x, sin(a) / uB.y)) * p1.y * uB.z * p2.y * (.25 + .75 * k); vQ = vec4(p1.y, k, 0., 1.); }
 else { float a = p1.x + s, h = fract(uT * .11 + p2.w); p = vec3(cos(a) * uB.x * p2.x, sin(a) * uB.y * p2.x * 1.15 + (h - .5) * uB.y * .35, sin(a) * uB.x * .30); p.xy += p1.yz * uB.z * .62 * p2.y; vQ = vec4(p1.yz, sin(3.14159 * h) * (.55 + .45 * sin(uT * 2.1 + p2.w * 40.)), 2.); }
 gl_Position = projectionMatrix * modelViewMatrix * vec4(p, 1.); }`,
  fragmentShader: `uniform vec3 uR; uniform vec4 uB; varying vec4 vQ; void main(){ float g, c; if(vQ.w < 1.5){ float q = abs(vQ.x), k = pow(vQ.y, 1.6); c = smoothstep(.22, .0, q) * k; g = exp(-q * q * 9.) * k * .62; } else { float r = length(vQ.xy); c = smoothstep(.32, .0, r) * vQ.z; g = max(0., 1. - r) * vQ.z * .5; g += smoothstep(.09, .0, min(abs(vQ.x), abs(vQ.y))) * max(0., 1. - r) * .35 * vQ.z; }
 gl_FragColor = vec4((uR * (g * 1.35 + c) + vec3(1.) * c * .72) * uB.w, 1.);
}` });
// desenin en canlı rengi; standart silahta sönük altın
function renk(id, out) { const h = {}; let e = -1; out.set('#e8c98a'); if (id) for (const c of DS.renkler(id)) { const k = new THREE.Color(c); k.getHSL(h); const v = h.s * (1 - Math.abs(h.l - .55)); if (v > e) { e = v; out.copy(k); } } out.getHSL(h); return out.setHSL(h.h, Math.min(1, h.s * 1.15), sinir(h.l, .5, .66)); }

// C: scene, camera, renderer, EK, canvas, ARAC, ASSETS, loadSet, normalized, lobby(), lobbyCam(), yok(model): pakette yok, birak(modeller), az(): düşük grafik
export function salonKur(C) {
  const { scene, camera, renderer, EK } = C, zaman = { value: 0 }; let A = null, no = 0, sonV = null; // A: açık garaj
  const doku = url => new Promise(r => new THREE.ImageLoader().load(url, im => { const t = new THREE.Texture(im); t.colorSpace = THREE.SRGBColorSpace; t.generateMipmaps = false; t.minFilter = THREE.LinearFilter; t.needsUpdate = true; r(t); }, undefined, () => r(new THREE.Texture())));
  const G = { x: 0, y: 0, w: 1844, h: 853, u: 1, kay: 0, ist: 0, sol: 0, sag: 0, kar: 700, karY: 755, A: BENIM };
  function gorus() { const o = olcu(), b = !!sonV?.baska, u = G.u = o.k; G.w = o.W / u; G.h = o.H / u; G.x = CX - G.w / 2; G.y = -(G.h - 853) / 2; G.sol = G.x + o.sol / u - 42; G.sag = G.x + G.w - Math.max(o.sag / u, 46) - 1776; G.karY = sonV?.unvan ? 700 : 755; const s = 544 + G.sol, k = 1240 + G.sag; G.kar = s + (k - s) * (b ? .37 : .42);
    G.A = (b ? BASKASI : BENIM).map((v, i) => { const q = i ? Math.max(G.sag, G.kar + 300 - v.X) : G.sag; return { ...v, X: v.X + q, kx: v.kx + q }; }); return G; }
  // ekrandaki pencere: x, y, en, boy (tasarım pikseli)
  const pencere = () => ({ x: G.x, y: G.y + G.kay, w: G.w, h: G.h });

  function kur([res, dol, kai]) { const g = new THREE.Group(), at = [res, dol, kai]; g.name = 'salon'; const ek = (geo, m, r = 0) => { const o = new THREE.Mesh(geo, m); o.renderOrder = r; o.frustumCulled = false; at.push(geo, m); g.add(o); return o; }, frag = (yer, a) => `uniform sampler2D uM; uniform vec4 uP; varying vec2 vU; void main(){ vec4 c = texture2D(uM, ${yer}); gl_FragColor = vec4(c.rgb, ${a});
#include <colorspace_fragment>
  gl_FragColor.rgb = stilRenk(gl_FragColor.rgb);
}`;
    const arka = ek(new THREE.PlaneGeometry(2, 2), new THREE.ShaderMaterial({ uniforms: { uM: { value: res }, uP: { value: new THREE.Vector4(0, 0, 1, 1) } }, depthTest: false, depthWrite: false, toneMapped: false, vertexShader: 'varying vec2 vU; void main(){ vU = uv; gl_Position = vec4(position.xy, 1., 1.); }', fragmentShader: frag('uP.xy + vU * uP.zw', '1.') }), -10);
    // dolap ve kaideler: arkada duran saydam resimler
    const kare1 = new THREE.PlaneGeometry(1, 1), resim = (t, r) => ek(kare1, new THREE.ShaderMaterial({ uniforms: { uM: { value: t }, uP: { value: new THREE.Vector4() } }, transparent: true, depthWrite: false, toneMapped: false, vertexShader: 'varying vec2 vU; void main(){ vU = uv; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.); }', fragmentShader: frag('vU', 'c.a') }), r), dolap = resim(dol, -7), kaide = [resim(kai, -5), resim(kai, -6)];
    const ta = (p, x0, x1, z0, z1, y) => { const b = p.length / 3; p.push(x0, y, z0, x1, y, z0, x1, y, z1, x0, y, z1); return [b, b + 1, b + 2, b, b + 2, b + 3]; }, geo = (p, i) => { const q = new THREE.BufferGeometry(); q.setAttribute('position', new THREE.Float32BufferAttribute(p, 3)); q.setIndex(i); q.computeVertexNormals(); return q; };
    { const p = [], i = ta(p, -9, 9, -3.5, -26, 0), m = ek(geo(p, i), new THREE.ShadowMaterial({ color: 0x05040a, opacity: .5, depthWrite: false }), 1); m.receiveShadow = true; }
    const A_ = { g, at, arka, dolap, kaide, gt: isikD(), hale: haleGeo() }; at.push(A_.gt, A_.hale); A_.gm = new THREE.MeshBasicMaterial({ map: A_.gt, color: 0, toneMapped: false, fog: false, transparent: true, depthWrite: false, opacity: .86 }); at.push(A_.gm);
    if (!C.az()) { const t = A_.yt = new THREE.FramebufferTexture(512, 164); t.minFilter = t.magFilter = THREE.LinearFilter; t.generateMipmaps = false; at.push(t); A_.yk = new THREE.Camera(); A_.yk.matrixAutoUpdate = false; const p = [], i = ta(p, -9, 9, -3.5, -26, .002);
      A_.yan = ek(geo(p, i), new THREE.ShaderMaterial({ uniforms: { uM: { value: t }, uP: { value: new THREE.Vector4() } }, transparent: true, depthWrite: false, toneMapped: false, premultipliedAlpha: true, vertexShader: 'varying vec3 vP; void main(){ vP = position; gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.); }', // parlak zemindeki yansıma: ekran kopyası dikey yayılarak okunur
        fragmentShader: `uniform sampler2D uM; uniform vec4 uP; varying vec3 vP; void main(){ float D = -vP.z; vec2 u = vec2((922. + 2600. * vP.x / D - uP.x) / uP.z, 2600. * .918 / D / uP.w); u.x += sin(vP.z * 61. + sin(vP.x * 9.) * 2.) * .0012; vec4 c = vec4(0.); float t = 0.; for(int i = -4; i <= 4; i++){ float f = float(i), w = exp(-f * f * .10); vec2 q = u + vec2(f * .0007, f * .017); c += texture2D(uM, clamp(q, vec2(.004), vec2(.996))) * w * step(0., q.y); t += w; } c /= t; float k = mix(.20, .46, smoothstep(5., 13., D)) * smoothstep(1., .9, u.y) * smoothstep(0., .01, u.x) * smoothstep(1., .99, u.x); gl_FragColor = vec4(c.rgb * k, c.a * k * .75); }` }), 2); }
    return A_; }

  // ---- ışık: önden gölgeli ana ışık, arkadan batan güneş, soldan ılık dolgu. Lobinin ışıkları yerlerinden alınır, kapanışta geri konur
  function isikKur(l) { const L = l.isik, sc = L.key.shadow.camera, K = [L.key, L.rim, L.fill].map(o => [o, o.position.clone(), o.target.position.clone(), o.color.getHex(), o.intensity]), sh = { left: sc.left, right: sc.right, top: sc.top, bottom: sc.bottom, near: sc.near, far: sc.far };
    return { kur() { const k = yer(G.kar, G.karY), h = new V3(0, .9, -7).sub(k), koy = (o, p, t, c, g) => { o.position.copy(p); o.target.position.copy(t); o.color.setHex(c); o.intensity = g; }; koy(L.key, h.clone().add(new V3(-3.2, 5.2, 6.4)), h, 0xfff0dd, 2.9); koy(L.rim, h.clone().add(new V3(4, 3, -7)), h, 0xffa060, 3.4); koy(L.fill, new V3(-5, 2.2, 4.5).sub(k), new V3(.8, .8, -6).sub(k), 0xffd9b0, .8); Object.assign(sc, { left: -5, right: 5, top: 4, bottom: -4, near: 1, far: 24 }); sc.updateProjectionMatrix(); },
      geri() { for (const [o, p, t, c, g] of K) { o.position.copy(p); o.target.position.copy(t); o.color.setHex(c); o.intensity = g; } Object.assign(sc, sh); sc.updateProjectionMatrix(); } }; }

  const kir = (n = 6) => { if (A) A.kirli = Math.max(A.kirli, n); };
  // ---- araçlar
  const bosA = a => { a.v?.sil(); a.gol?.removeFromParent(); a.gol?.geometry.dispose(); a.v = a.gol = null; a.ad = ''; };
  async function arac(i, ad) { const a = A.L[i], b = A; if (a.ad === ad) return; bosA(a); kir(); if (!ad || !ARACLAR[ad]) return; a.ad = ad; const ek = ARAC_YUK(ad), yok = a.yok = ek.some(k => C.yok(k)); if (yok) return;
    for (const k of ek) if (!C.ASSETS[k]) A.yeni.add(k); try { await C.loadSet(ek, '', () => {}); } catch { return; } if (A !== b || a.ad !== ad) return;
    const v = a.v = new C.ARAC.Vehicle(ad, 0, 0, 0); v.root.removeFromParent(); v.root.traverse(o => { if (o.isMesh) { o.castShadow = true; o.receiveShadow = false; } }); A.g.add(v.root);
    const q = a.gol = new THREE.Mesh(new THREE.PlaneGeometry(1, 1), A.gm); q.renderOrder = 1.5; A.g.add(q); aracYer(i); kir(14); }
  // araç kaidenin ortasında durur, boyu yerine sığacak kadardır
  function aracYer(i) { const a = A.L[i], Y = G.A[i], v = a.v; if (!v) return; v.root.visible = a.gol.visible = !!Y; if (!Y) return; const p = yer(Y.X, Y.Y, KH), D = -p.z, en = v.len * Math.abs(Math.sin(Y.d)) + v.wid * Math.abs(Math.cos(Y.d)), s = Math.min(Y.W * D / (F * en), Y.B * D / (F * v.hgt), v.T.tip === 'motor' ? Y.m : 9); v.root.scale.setScalar(s); v.root.position.copy(p); v.root.rotation.set(0, Y.d, 0); a.gol.rotation.set(-Math.PI / 2, Y.d, 0, 'YXZ'); a.gol.position.copy(p).setY(p.y + .006); a.gol.scale.set(v.wid * s * 1.42, v.len * s * 1.2, 1); }
  // ---- silahlar: r = '<silah>|<desen>'. Desen değişince model kalır, yalnız malzemesi değişir
  const bosS = a => { a.t?.removeFromParent(); a.hm?.dispose(); a.t = a.hm = a.w = null; a.r = a.ad = ''; };
  const model = (ad, bm) => ad === 'Bicak' ? DS.bicakKur('-'.repeat(10) + (DS.BICAK[bm]?.k || '-')) : C.normalized(ad);
  async function silah(i, r, bm) { const a = A.S[i], b = A, k = r ? r + '|' + (r.startsWith('Bicak') ? bm : '') : ''; if (a.r === k) return; const [ad, id = ''] = r ? r.split('|') : ['']; if (ad && a.t && a.ad === ad && ad !== 'Bicak') { a.r = k; DS.uygula(a.w, ad, id); renk(id, a.hm.uniforms.uR.value); return kir(); }
    if (!ad || !SILAH[ad]) { bosS(a); return kir(); } a.r = k; a.yok = C.yok(ad); if (a.yok) { bosS(a); a.r = k; a.yok = true; return kir(); } if (!C.ASSETS[ad]) A.yeni.add(ad); if (!C.ASSETS[ad]) try { await C.loadSet([ad], 'silah', () => {}); } catch { return; } if (A !== b || a.r !== k) return;
    bosS(a); a.r = k; a.ad = ad; const w = a.w = model(ad, bm); if (ad === 'Bicak') DS.bicakUygula(w, DS.bicakTur('-'.repeat(10) + (DS.BICAK[bm]?.k || '-')[0]), id); else DS.uygula(w, ad, id); w.traverse(o => { if (o.isMesh) o.castShadow = o.receiveShadow = false; });
    const Y = YER_S[i], K = SILAH[ad].kutu, L = K[1][2] - K[0][2], H = K[1][1] - K[0][1], en = Math.min(Y.W * sinir(L / .9, .84, 1.12) * 1.06, Y.W * L * 2.05), s = Math.min(en * Y.D / (F * L), Y.B * Y.D / (F * H)); a.t = new THREE.Group(); a.d = new THREE.Group(); a.d.rotation.set(0, Math.PI / 2 - .08, 0); a.d.scale.setScalar(s); w.position.set(-(K[0][0] + K[1][0]) / 2, -(K[0][1] + K[1][1]) / 2, -(K[0][2] + K[1][2]) / 2); a.d.add(w); a.t.add(a.d);
    a.hm = haleM(zaman); renk(id, a.hm.uniforms.uR.value); a.hm.uniforms.uB.value.set(L * s * .57, Math.max(H * s * .60, L * s * .16), .026, 0); const h = new THREE.Mesh(A.hale, a.hm); h.frustumCulled = false; h.renderOrder = 6; a.t.add(h); a.en = L * s * F / Y.D; a.boy = H * s * F / Y.D;
    A.g.add(a.t); yerles(i); kir(14); }
  function yerles(i) { const a = A.S[i], Y = YER_S[i]; if (!a.t) return; a.t.position.copy(nokta(302 + G.sol, Y.Y, Y.D)); a.y0 = a.t.position.y; }
  const resimKoy = (o, x, y, w, h) => { o.position.copy(nokta(x + w / 2, y + h / 2, 20)); o.scale.set(w / F * 20, h / F * 20, 1); };

  // ---- kamera: tasarımın kamerasıyla aynı; dünya merkezi karakterin ayaklarıdır
  function kam() { if (!A) return false; const W = EK.W, H = EK.H, k = yer(G.kar, G.karY), p = A.P = pencere(), u = H / p.h; A.g.position.set(-k.x, 0, -k.z); camera.fov = 2 * Math.atan(p.h / 2 / F) * 180 / Math.PI; camera.aspect = W / H; camera.setViewOffset(W, H, W / 2 - (CX - p.x) * u, H / 2 - (CY - p.y) * u, W, H); camera.position.set(-k.x, GOZ, -k.z); camera.rotation.set(0, 0, 0); camera.updateProjectionMatrix(); camera.updateMatrixWorld();
    { const e = p.w / p.h / (1844 / 853), kw = Math.min(1, e), kh = Math.min(1, 1 / e); A.arka.material.uniforms.uP.value.set((1 - kw) / 2, (1 - kh) / 2 - G.kay / p.h * kh, kw, kh); } kir(2); return true; }
  function olcul() { gorus(); if (A) { A.isik.kur(); for (let i = 0; i < 4; i++) yerles(i); resimKoy(A.dolap, 40 + G.sol, 104, 508, 690); for (let i = 0; i < 2; i++) { const a = G.A[i], o = A.kaide[i]; o.visible = !!a; if (a) resimKoy(o, a.kx - 361 * a.kk, a.ky - 47 * a.kk, 722 * a.kk, 116 * a.kk); } for (let i = 0; i < 3; i++) aracYer(i); kam(); kir(8); } return G.u; }

  // ---- yansıma: karakter, öndeki araç ve silahlar zeminin altından bakan kamerayla ekranın köşesine küçük çizilip kopyalanır (aynı gölgelendiriciler, ek çizim yüzeyi yok)
  const _o = new THREE.Vector2(), _vp = new THREE.Vector4();
  function yansit() { const P = A.P, t = A.yt, w = t.image.width, h = t.image.height, alt = P.y + P.h - CY; if (alt < 60 || renderer.domElement.width < w || renderer.domElement.height < h) { A.yan.visible = false; return; } A.yan.visible = true; const n = .1, k = A.yk, q = n / F; k.projectionMatrix.makePerspective((P.x - CX) * q, (P.x + P.w - CX) * q, alt * q, 0, n, 60); k.projectionMatrixInverse.copy(k.projectionMatrix).invert(); k.matrixWorld.makeTranslation(camera.position.x, -GOZ, camera.position.z); k.matrixWorldInverse.copy(k.matrixWorld).invert(); k.matrixWorldAutoUpdate = false;
    const giz = []; for (const o of A.g.children) if (o.visible) { o.visible = false; giz.push(o); } const pr = renderer.getPixelRatio(), ot = renderer.shadowMap.needsUpdate; renderer.shadowMap.needsUpdate = false; renderer.getViewport(_vp); renderer.setViewport(0, 0, w / pr, h / pr);
    try { renderer.render(scene, k); renderer.copyFramebufferToTexture(_o.set(0, 0), t); } finally { renderer.setViewport(_vp); renderer.shadowMap.needsUpdate = ot; for (const o of giz) o.visible = true; } A.yan.material.uniforms.uP.value.set(P.x, P.y, P.w, alt); }

  // ekran dikdörtgeni (dokunma ve deneme). t: 's' silah, 'a' araç
  const _k = new THREE.Box3(), _v = new V3(); function dikd(t, i) { if (!A) return null; const u = G.u; if (t === 's') { const a = A.S[i]; if (!a.r) return null; const w = 450 * u, h = 142 * u; return { ad: a.r, yok: !!a.yok, x: (302 + G.sol - A.P.x) * u - w / 2, y: (YER_S[i].Y - A.P.y) * u - h / 2, w, h }; }
    const a = A.L[i], Y = G.A[i]; if (!Y || !a.ad) return null; if (!a.v) return { ad: a.ad, yok: !!a.yok, x: (Y.X - Y.W / 2 - A.P.x) * u, y: (Y.Y - Y.B - A.P.y) * u, w: Y.W * u, h: Y.B * u }; let x0 = 1e9, y0 = 1e9, x1 = -1e9, y1 = -1e9; a.v.root.updateWorldMatrix(true, true); _k.setFromObject(a.v.kasa || a.v.root); for (let n = 0; n < 8; n++) { _v.set(n & 1 ? _k.max.x : _k.min.x, n & 2 ? _k.max.y : _k.min.y, n & 4 ? _k.max.z : _k.min.z).project(camera); const x = (_v.x + 1) / 2 * EK.W, y = (1 - _v.y) / 2 * EK.H; x0 = Math.min(x0, x); x1 = Math.max(x1, x); y0 = Math.min(y0, y); y1 = Math.max(y1, y); } const px = (x1 - x0) * .07, py = (y1 - y0) * .08; return { ad: a.ad, yok: false, x: x0 + px, y: y0 + py, w: x1 - x0 - 2 * px, h: y1 - y0 - 2 * py }; }

  // karakterin tepesinin ekrandaki yeri (kafanın üstündeki ünvan için)
  function kafa(h = (C.lobby()?.h || 1.8) + .10) { const D = F * GOZ / (G.karY - CY); return { x: (G.kar - G.x) * G.u, y: (CY - (h - GOZ) * F / D - G.y - G.kay) * G.u }; }
  const S = { kafa, get acik() { return !!A; }, get hazir() { return !!A?.g.visible; }, kam, dikd, olcul, G, get gorunen() { return A?.P; },
    // V: { r: dört raf, a: üç araç (ilki önde; ikincisi yalnız başkasının profilinde), bm: bıçak modeli, baska, unvan: başının üstünde kart var }
    async ac(V) { sonV = V; gorus(); if (A) { olcul(); return S.diz(V); } if (!C.lobby()) return; const n = ++no; document.body.classList.add('sfSalon'); const res = await Promise.all(['hangar', 'dolap', 'kaide'].map(k => doku(`img/y/profil_${k}.webp`))); if (n !== no || !C.lobby()) { for (const t of res) t.dispose(); return; }
      G.kay = G.ist = 0; const k = kur(res), y = C.lobby().group.children[0]; A = { ...k, L: [{ ad: '' }, { ad: '' }, { ad: '' }], S: [{ r: '' }, { r: '' }, { r: '' }, { r: '' }], yeni: new Set(), kirli: 20, yer: y, isik: isikKur(C.lobby()), rot: 9, son: 0 }; y.visible = false; scene.add(k.g); olcul(); document.body.classList.add('salonHazir'); return S.diz(sonV); }, // sayfa açılırken sunucudan gelen vitrin de buradan girer
    diz(V) { sonV = V; if (!A) return; olcul(); return Promise.all([...[0, 1, 2, 3].map(i => silah(i, V.r[i] || '', V.bm)), ...[0, 1].map(i => arac(i, i < G.A.length && V.a[i] || ''))]); },
    sec(t, i) { if (A) { A.sec = t ? t + i : ''; G.ist = KAYMA[t + i] || 0; } },
    modeller: () => A ? [...A.L.flatMap(a => a.ad ? ARAC_YUK(a.ad) : []), ...A.S.map(a => a.r.split('|')[0]).filter(Boolean)] : [],
    // sahne değişmedikçe gölge ve yansıma yeniden çizilmez
    kare(dt) { if (!A) return; zaman.value = (zaman.value + dt) % 3600; const l = C.lobby(), t = zaman.value; if (Math.abs(G.ist - G.kay) > .3) { G.kay += (G.ist - G.kay) * Math.min(1, dt * 9); kam(); }
      for (let i = 0; i < 4; i++) { const a = A.S[i]; if (!a.t) continue; const D = YER_S[i].D, sc = A.sec === 's' + i; a.t.position.y = a.y0 + Math.sin(t * .9 + i * 1.7) * .0011 * D; a.d.rotation.y = Math.PI / 2 - .08 + Math.sin(t * .5 + i * 2.1) * .05; const b = a.hm.uniforms.uB.value; b.w += ((sc ? 1.5 : 0) - b.w) * Math.min(1, dt * 6); }
      const r = l?.rig, han = !r || Math.abs(l.rot - A.rot) > 1e-3 || r.curName !== 'Idle' || !(r._pt > .75) || r !== A.rig; if (han) { A.rot = l?.rot; A.rig = r; kir(2); } if ((A.son += dt) > 2.5) { A.son = 0; kir(1); } const ciz = A.kirli > 0; renderer.shadowMap.needsUpdate = ciz; if (ciz && (--A.kirli === 0 || (A.n = (A.n | 0) + 1) & 1) && A.yt) yansit(); },
    get tamam() { return !!A && A.S.every(a => !a.r || a.t || a.yok) && A.L.every(a => !a.ad || a.v || a.yok); }, get duragan() { return !!A && !A.kirli; },
    dokun(x, y) { let e = null, f = 1e9; for (const [t, n] of [['s', 4], ['a', G.A.length]]) for (let i = 0; i < n; i++) { const d = dikd(t, i); if (!d || x < d.x - 6 || x > d.x + d.w + 6 || y < d.y - 6 || y > d.y + d.h + 6) continue; const m = Math.hypot((x - d.x - d.w / 2) / d.w, (y - d.y - d.h / 2) / d.h) + (t === 'a' ? .15 : 0); if (m < f) { f = m; e = { t, i, yok: d.yok }; } } return e; },
    // sahnenin fotoğrafı: yaz(ctx, en, boy) üstüne adı yazar
    foto(yaz) { renderer.shadowMap.needsUpdate = true; renderer.render(scene, camera); const k = C.canvas, c = document.createElement('canvas'); c.width = k.width; c.height = k.height; const x = c.getContext('2d'); x.drawImage(k, 0, 0); yaz?.(x, c.width, c.height); return new Promise(r => c.toBlob(b => { c.width = 0; r(b); }, 'image/jpeg', .92)); },
    // kapanış: sahne, dokular ve yalnız burada açılmış araç modelleri bırakılır; ışıklar ve kamera lobinin kendi hesabına döner
    kapat() { no++; document.body.classList.remove('sfSalon', 'salonHazir'); if (!A) return; const a = A; A = null; for (const b of a.L) bosA(b); for (const b of a.S) bosS(b); a.yer.visible = true; a.isik.geri(); a.g.removeFromParent(); for (const q of a.at) q.dispose(); camera.clearViewOffset(); if (C.lobby()) C.lobbyCam(); C.birak([...a.yeni]); renderer.renderLists.dispose(); } };
  return S;
}
