// SON CEPHE – şehir planı ve dünya kurulumu.
// Sabit tohumlu tek şehir (herkes aynı haritayı görür): çevre yolu + bulvar + caddeler + ara sokaklar,
// sekiz bölge, gerçek modellerin (Tripo + ücretsiz CC0 kitler) dönüş/ölçek/renk çeşitlemesiyle tekrar kullanımı,
// 115 m'lik parçalara bölünmüş çizim (yakın / orta / uzak ayrıntı), kalıcı ateş ve duman.
import * as THREE from './lib/three.module.js';
import { tekListe } from './enkaz51.js'; import { turev, turevVar } from './karlod.js';
import { mergeGeometries } from './lib/x/utils/BufferGeometryUtils.js';
import { KITV } from './kitveri.js';
import { tuval, normalDoku, boya } from './doku.js';
import { bolgelerKur, RAY_Z } from './bolgeler.js';

export const TOHUM = 20261222;
export const ANA_X = [-400, -200, 20, 220, 400], ANA_Z = [-890, -640, -400, -220, -30, 180, 400, 660, 890], HALFZ = 902; // harita, evlerin bittiği çevre yolunda biter
const GEN_X = [14, 14, 22, 14, 14], GEN_Z = [14, 14, 14, 14, 18, 14, 14, 14, 14], NX = ANA_X.length, NZ = ANA_Z.length;
const PLAN = [ // satırlar kuzeyden güneye, sütunlar batıdan doğuya
  ['mahalle', 'okul', 'mahalle', 'sanayi'],
  ['mahalle', 'hastane', 'apartman', 'pazar'],
  ['us', 'apartman', 'apartman', 'sanayi'],
  ['mahalle', 'merkez', 'merkez', 'sanayi'],
  ['mahalle', 'merkez', 'yanik', 'ucak'],
  ['park', 'mahalle', 'mahalle', 'ucak'],
  ['mahalle', 'gar', 'merkez', 'apartman'],
  ['mahalle', 'stadyum', 'okul2', 'mahalle']];
const KARMA = { okul: ['okul', 'ev', 'benzin', 'ev'], hastane: ['ev', 'hastane', 'pazar', 'ev'], pazar: ['pazar', 'benzin', 'ev', 'okul'], okul2: ['ev', 'okul', 'pazar', 'benzin'] };
const ILK = 2; // ilk üretilen şehir satırları (eski çekirdek)
export const BOLGE = { us: ['ASKERÎ ÜS', '#8f8a62'], apartman: ['APARTMANLAR', '#9aa3ad'], sanayi: ['SANAYİ', '#8d8478'], mahalle: ['MAHALLE', '#93a676'], merkez: ['MERKEZ', '#b3a68e'], yanik: ['YANIK CADDE', '#7a6d66'], ucak: ['UÇAK ENKAZI', '#6f6558'], park: ['MİLLET PARKI', '#5f9a52'], orman: ['ORMAN', '#4c8444'], yanikorman: ['YANIK ORMAN', '#6b6a48'], okul: ['OKUL MAHALLESİ', '#a8a070'], okul2: ['OKUL MAHALLESİ', '#a8a070'], hastane: ['HASTANE', '#b8a8a4'], pazar: ['PAZAR YERİ', '#b89a6a'], gar: ['TREN GARI', '#8a8088'], stadyum: ['STADYUM', '#7f9a78'] };
export const ETIKET = [['ASKERÎ ÜS', -300, -310], ['APARTMANLAR', 10, -312], ['SANAYİ', 310, -215], ['MAHALLE', -300, -30], ['MERKEZ', -90, -125], ['YANIK CADDE', 122, 78], ['UÇAK ENKAZI', 310, 285], ['MİLLET PARKI', -300, 290], ['MAHALLE', 20, 292], ['MAHALLE', -300, -765], ['OKUL', -90, -765], ['MAHALLE', 120, -765], ['FABRİKALAR', 310, -765], ['MAHALLE', -300, -520], ['HASTANE', -90, -520], ['APARTMANLAR', 122, -520], ['PAZAR YERİ', 310, -520], ['MAHALLE', -300, 548], ['TREN GARI', -90, 548], ['ÇARŞI', 122, 548], ['APARTMANLAR', 310, 548], ['MAHALLE', -300, 775], ['STADYUM', -90, 775], ['OKUL', 122, 775], ['MAHALLE', 310, 775]];
export const ARAC_YER = []; // sürülebilir araç noktaları [ad, x, z, yaw]
export const SAYIM = {}; // rapor için: model başına örnek sayısı

const V3 = THREE.Vector3, PB = 115;
let D = null, R = Math.random;
// görünürlük mesafeleri (parça kenarına uzaklık, m): K küçük eşya/mobilya · Y büyük model yakın · O orta · A ağaç · E orta boy eşya · I ev içi · G gölge
const MES = { K: 32, Y: 42, O: 125, A: 95, E: 150, I: 45, G: 40, U: 105 };
let uzakK = 1; export const mesafe = k => { uzakK = k; }; // grafik düzeyi (duzey.js): sonraki harita kurulumunda geçerli
function mesKur() { Object.assign(MES, D.TOUCH ? { K: 22, Y: 26, O: 90, A: 65, E: 105, I: 30, G: 24, U: 75 } : { K: 32, Y: 42, O: 125, A: 95, E: 150, I: 45, G: 40, U: 105 }); if (uzakK !== 1) for (const k in MES) if (k !== 'G') MES[k] *= uzakK; }
const YOL = [], CIZGI = [], KALD = [], HUCRE = [], YER = new Map(), MODELLER = new Map(), KITM = {}, parcalar = new Map(), uyari = new Set();
const SONRA = [], ATES = [], DUMAN = [], YANIK = [], BOYA = [], YAPI = new Map(), DOLU = new Map(), PARKLAR = [], EVLER = [], DUVAR = [], OZEL = [];
const ruzgarU = { value: 0 }, efU = { uT: { value: 0 }, uIsik: { value: 1 } };
let lambaIM = null, lambaAcik = null, lodT = 0, TEK = []; // TEK: tek listede çizilen türler (enkaz51.js)

function tohumla(s) { let a = s >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
const ra = (a, b) => a + R() * (b - a), ri = n => Math.floor(R() * n), sec = a => a[ri(a.length)], olas = p => R() < p, clamp = (v, a, b) => Math.max(a, Math.min(b, v));

// ------------------------------------------------------------------ yer ayırma (üst üste binmeyi önler)
const DG = 40;
function gez(x0, x1, z0, z1, f) { for (let gx = Math.floor(x0 / DG); gx <= Math.floor(x1 / DG); gx++) for (let gz = Math.floor(z0 / DG); gz <= Math.floor(z1 / DG); gz++) if (f(gx * 1000 + gz)) return true; return false; }
function bosMu(x0, x1, z0, z1) { return !gez(x0, x1, z0, z1, k => { const a = DOLU.get(k); if (a) for (const r of a) if (x0 < r[1] && x1 > r[0] && z0 < r[3] && z1 > r[2]) return true; return false; }); }
function ayir(x0, x1, z0, z1) { const r = [x0, x1, z0, z1]; gez(x0, x1, z0, z1, k => { let a = DOLU.get(k); if (!a) DOLU.set(k, a = []); a.push(r); return false; }); }
function yolda(x, z, pay = 0) { if (D.yolda) return D.yolda(x, z, pay); for (const y of YOL) if (x > y.x0 - pay && x < y.x1 + pay && z > y.z0 - pay && z < y.z1 + pay) return true; return false; }

// ------------------------------------------------------------------ modeller
function sesMat(ad) { return /Araba|Enkaz|Helikopter|Ucak|Kamyon|Tank|Varil|Bidon|Lamba|Direk|Kutu|Jant|Konteyner|Jenerator|Kompresor|Metal|Kapi|Tel|Tup|Projektor/.test(ad) ? 'metal' : /Agac|Kutuk|Govde/.test(ad) ? 'agac' : /Sandik|Kasa|Bank|Masa|Dolap|Kitaplik|Yatak|Merdiven/.test(ad) ? 'tahta' : 'beton'; }
function aynala(geo, kendiM, hedefM) { const g = geo.clone(); g.applyMatrix4(new THREE.Matrix4().copy(hedefM).invert().multiply(kendiM)); return g; }
function kitleriTara() { for (const k in D.ASSETS) { if (!k.startsWith('Kit_') && k !== 'Uzak') continue; const sc = D.ASSETS[k].scene; sc.updateMatrixWorld(true); sc.traverse(o => { if (o.isMesh) KITM[o.name] = { kit: k === 'Uzak' ? 'Uzak' : k.slice(4), mesh: o }; }); } }
export function kitAdlari(kit, re) { const out = []; for (const ad in KITM) { const k = KITM[ad]; if (k.kit === kit && !ad.endsWith('_L') && (!re || re.test(ad))) out.push(ad); } return out.sort(); }
function model(ad) {
  let m = MODELLER.get(ad); if (m !== undefined) return m; m = null;
  const km = KITM[ad];
  if (km && km.kit !== 'Uzak') {
    const g = km.mesh.geometry; g.computeBoundingBox(); const M = km.mesh.matrixWorld.clone(), bb = g.boundingBox.clone().applyMatrix4(M), v = KITV[ad] || {}, boy = bb.getSize(new V3()), enb = Math.max(boy.x, boy.y, boy.z);
    m = { ad, kit: km.kit, sev: [{ geo: g, mat: km.mesh.material }], M, bb, boy, col: v.c || 'box', r: v.r || 0, isik: v.i || null, ses: sesMat(ad),
      gor: v.g ?? (km.kit === 'Mobilya' ? 0 : enb < 1.0 ? 0 : km.kit !== 'Sokak' && (enb >= 6 || (km.kit === 'Yikinti' && enb >= 3.2)) ? 2 : 1) };
    const uz = KITM[ad + '_L']; if (uz) m.uzak = { geo: aynala(uz.mesh.geometry, uz.mesh.matrixWorld, M), mat: uz.mesh.material };
    if (km.kit === 'Agac' || km.kit === 'Bitki') ruzgarla(km.mesh.material, km.kit === 'Agac' ? 0.007 : 0.05);
  } else if (D.ASSETS[ad] && !ad.startsWith('Kit_')) {
    const h = D.normalized(ad); h.updateMatrixWorld(true); let mesh = null; h.traverse(o => { if (o.isMesh && !mesh) mesh = o; });
    if (mesh) { const M = mesh.matrixWorld.clone(), kok = h.children[0].matrixWorld.clone(), yk = KITM[ad + '_Y'], sev = [{ geo: yk ? aynala(yk.mesh.geometry, new THREE.Matrix4().multiplyMatrices(kok, yk.mesh.matrixWorld), M) : mesh.geometry, mat: mesh.material }];
      for (const ek of ['_M', '_L']) { const u = KITM[ad + ek]; if (!u) { sev.push(sev[sev.length - 1]); continue; } sev.push({ geo: aynala(u.mesh.geometry, new THREE.Matrix4().multiplyMatrices(kok, u.mesh.matrixWorld), M), mat: mesh.material }); }
      mesh.geometry.computeBoundingBox(); const bb = mesh.geometry.boundingBox.clone().applyMatrix4(M);
      m = { ad, buyuk: true, sev, M, bb, boy: bb.getSize(new V3()), col: 'mesh', gor: 2, ses: sesMat(ad), mesh }; }
  }
  MODELLER.set(ad, m); if (!m && !uyari.has(ad)) { uyari.add(ad); console.warn('şehir: model yok:', ad); } return m;
}
function ruzgarla(mat, guc) { if (mat.userData.rz) return; mat.userData.rz = 1;
  mat.onBeforeCompile = sh => { sh.uniforms.uRz = ruzgarU; sh.vertexShader = 'uniform float uRz;\n' + sh.vertexShader.replace('#include <begin_vertex>', `#include <begin_vertex>
#ifdef USE_INSTANCING
  float rzF = uRz * 1.4 + instanceMatrix[3].x * 0.37 + instanceMatrix[3].z * 0.29, rzH = max(0., transformed.y);
  transformed.x += sin(rzF + transformed.y * 0.35) * ${guc.toFixed(4)} * rzH; transformed.z += cos(rzF * 0.8 + transformed.y * 0.2) * ${(guc * 0.6).toFixed(4)} * rzH;
#endif`);
    // yaprak kartının arka yüzü de ön yüz gibi aydınlanır: uzaktaki çalılarda siyah nokta ve karıncalanma olmaz
    sh.fragmentShader = sh.fragmentShader.replace('#include <normal_fragment_maps>', `#include <normal_fragment_maps>
  { vec3 yN = normalize(vNormal); float yD = dot(normal, yN); normal = yD < 0. ? normal - 2. * yD * yN : normal; if (!(dot(normal, normal) > .5)) normal = yN; }`); }; mat.needsUpdate = true; }

// ------------------------------------------------------------------ trafik levhaları (prosedürel: direk + levha, tek atlas)
const LEVHA = ['P_Levha_Dur', 'P_Levha_Hiz', 'P_Levha_Park', 'P_Levha_Yaya'];
function levhaKur() { const c = document.createElement('canvas'); c.width = 512; c.height = 256; const g = c.getContext('2d'), C = i => i * 128 + 64;
  const sekil = (i, y) => { g.beginPath(); if (i === 0) { for (let k = 0; k < 8; k++) { const a = Math.PI / 8 + k * Math.PI / 4; g[k ? 'lineTo' : 'moveTo'](C(0) + Math.cos(a) * 60, y + Math.sin(a) * 60); } g.closePath(); } else if (i === 3) g.rect(C(3) - 56, y - 56, 112, 112); else g.arc(C(i), y, 58, 0, 6.3); };
  for (let i = 0; i < 4; i++) { g.fillStyle = '#84878b'; sekil(i, 192); g.fill(); } // arka yüz: aynı biçim, gri
  g.textAlign = 'center'; g.textBaseline = 'middle';
  g.fillStyle = '#c3261c'; sekil(0, 64); g.fill(); g.strokeStyle = '#f4f4f0'; g.lineWidth = 5; g.stroke(); g.fillStyle = '#f4f4f0'; g.font = 'bold 44px Arial, sans-serif'; g.fillText('DUR', C(0), 67);
  g.fillStyle = '#f4f4f0'; sekil(1, 64); g.fill(); g.strokeStyle = '#c3261c'; g.lineWidth = 12; g.beginPath(); g.arc(C(1), 64, 50, 0, 6.3); g.stroke(); g.fillStyle = '#151515'; g.font = 'bold 54px Arial, sans-serif'; g.fillText('50', C(1), 68);
  g.fillStyle = '#1d4c9e'; sekil(2, 64); g.fill(); g.strokeStyle = '#c3261c'; g.lineWidth = 11; g.beginPath(); g.arc(C(2), 64, 51, 0, 6.3); g.stroke(); g.beginPath(); g.moveTo(C(2) - 36, 28); g.lineTo(C(2) + 36, 100); g.stroke();
  g.fillStyle = '#1d4c9e'; sekil(3, 64); g.fill(); g.fillStyle = '#f4f4f0'; g.beginPath(); g.moveTo(C(3), 18); g.lineTo(C(3) + 48, 106); g.lineTo(C(3) - 48, 106); g.closePath(); g.fill();
  g.fillStyle = '#151515'; g.beginPath(); g.arc(C(3), 50, 7, 0, 6.3); g.fill(); g.fillRect(C(3) - 4, 58, 8, 22); g.lineWidth = 5; g.strokeStyle = '#151515'; g.beginPath(); g.moveTo(C(3), 80); g.lineTo(C(3) - 12, 98); g.moveTo(C(3), 80); g.lineTo(C(3) + 12, 98); g.moveTo(C(3) - 14, 70); g.lineTo(C(3) + 14, 64); g.stroke();
  g.globalCompositeOperation = 'source-atop'; for (let i = 0; i < 700; i++) { g.fillStyle = `rgba(${70 + Math.random() * 60 | 0},${45 + Math.random() * 35 | 0},30,${Math.random() * 0.16})`; g.fillRect(Math.random() * 512, Math.random() * 256, 2 + Math.random() * 6, 2 + Math.random() * 12); } g.globalCompositeOperation = 'source-over';
  const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4; const mat = new THREE.MeshStandardMaterial({ map: t, alphaTest: 0.5, roughness: 0.6, metalness: 0.35 });
  LEVHA.forEach((ad, i) => { const direk = new THREE.BoxGeometry(0.06, 2.3, 0.06); direk.translate(0, 1.15, 0); const U = direk.attributes.uv; for (let k = 0; k < U.count; k++) U.setXY(k, (i + 0.5) / 4, 0.25);
    const on = new THREE.PlaneGeometry(0.62, 0.62); on.translate(0, 2.42, 0.036); const u1 = on.attributes.uv; for (let k = 0; k < u1.count; k++) u1.setXY(k, (i + u1.getX(k)) / 4, 0.5 + u1.getY(k) / 2);
    const ar = new THREE.PlaneGeometry(0.62, 0.62); ar.rotateY(Math.PI); ar.translate(0, 2.42, 0.03); const u2 = ar.attributes.uv; for (let k = 0; k < u2.count; k++) u2.setXY(k, (i + u2.getX(k)) / 4, u2.getY(k) / 2);
    const geo = mergeGeometries([direk, on, ar], false); geo.computeBoundingBox(); const bb = geo.boundingBox.clone();
    MODELLER.set(ad, { ad, kit: 'Levha', sev: [{ geo, mat }], M: new THREE.Matrix4(), bb, boy: bb.getSize(new V3()), col: 'capsule', r: 0.05, isik: null, ses: 'metal', gor: 1 }); }); }
// kendi tohumuyla en sonda yerleşir: şehrin geri kalanı değişmez
function levhalar() { const eski = R; R = tohumla(TOHUM + 7); const renk = () => sec([0xffffff, 0xe0dad2, 0xc4bcb2]), egim = () => ({ pay: 0.02, ez: olas(0.18) ? ra(-0.22, 0.22) : 0, ex: olas(0.05) ? 1.5 : 0, renk: renk() });
  for (let i = 0; i < NX; i++) for (let j = 0; j < NZ; j++) for (const sx of [-1, 1]) for (const sz of [-1, 1]) { if (!olas(0.42)) continue; const x = ANA_X[i] + sx * (GEN_X[i] / 2 + 1.3), z = ANA_Z[j] + sz * (GEN_Z[j] / 2 + 1.3); if (Math.abs(x) > D.HALF - 8 || Math.abs(z) > HALFZ - 8) continue; koyA(olas(0.5) ? LEVHA[0] : LEVHA[3], x, z, ri(4) * Math.PI / 2, egim()); }
  for (let i = 0; i < NX; i++) for (let j = 0; j < NZ - 1; j++) for (const f of [0.36, 0.66]) { if (olas(0.55)) { const yn = olas(0.5) ? 1 : -1; koyA(olas(0.6) ? LEVHA[1] : LEVHA[2], ANA_X[i] + yn * (GEN_X[i] / 2 + 1.2), ANA_Z[j] + (ANA_Z[j + 1] - ANA_Z[j]) * f + ra(-6, 6), yn > 0 ? 0 : Math.PI, egim()); }
    if (j < NX - 1 && olas(0.55)) { const yn = olas(0.5) ? 1 : -1; koyA(olas(0.6) ? LEVHA[1] : LEVHA[2], ANA_X[j] + (ANA_X[j + 1] - ANA_X[j]) * f + ra(-6, 6), ANA_Z[i] + yn * (GEN_Z[i] / 2 + 1.2), yn > 0 ? -Math.PI / 2 : Math.PI / 2, egim()); } }
  R = eski; }

// ------------------------------------------------------------------ çarpışma
function kutular(rects, x, z, yaw, s, h, mat, nm, y0) { const c = Math.cos(yaw), sn = Math.sin(yaw), q90 = Math.abs(Math.sin(2 * yaw)) < 0.04;
  for (const [lx0, lz0, hx0, hz0] of rects) { const lx = lx0 * s, lz = lz0 * s, hx = hx0 * s, hz = hz0 * s, nx = q90 ? 1 : Math.max(1, Math.ceil(hx * 2)), nz = q90 ? 1 : Math.max(1, Math.ceil(hz * 2)), px = hx / nx, pz = hz / nz;
    for (let i = 0; i < nx; i++) for (let j = 0; j < nz; j++) { const ux = lx - hx + px * (2 * i + 1), uz = lz - hz + pz * (2 * j + 1), wx = x + ux * c + uz * sn, wz = z - ux * sn + uz * c, ex = px * Math.abs(c) + pz * Math.abs(sn), ez = px * Math.abs(sn) + pz * Math.abs(c), sh = q90 ? 1 : 0.86;
      const b = { x0: wx - ex * sh, x1: wx + ex * sh, z0: wz - ez * sh, z1: wz + ez * sh, h, mat }; if (nm) b.nm = 1; if (y0 > 0.05) b.y0 = y0; D.pushBox(b); } } }
function carp(m, x, z, yaw, s, o) {
  if (o.col === false || m.col === 'none') return; const h = (o.y || 0) + m.boy.y * (o.sy || s);
  if (m.col === 'capsule') { const r = Math.max(/Agac/.test(m.ad) ? 0.34 : 0.18, (m.r || 0.25) * s); D.pushBox({ x0: x - r, x1: x + r, z0: z - r, z1: z + r, h, mat: m.ses, nm: 1 }); return; }
  let rects; if (m.col === 'mesh' && m.boy.y > 0.45) rects = (m.fp ??= D.footprint(m.ad, m.buyuk ? m.mesh : { geometry: m.sev[0].geo }, m.M));
  else rects = (m.kutu ??= [[(m.bb.min.x + m.bb.max.x) / 2, (m.bb.min.z + m.bb.max.z) / 2, m.boy.x / 2, m.boy.z / 2]]);
  kutular(rects, x, z, yaw, s, h, m.ses, !m.buyuk && m.boy.y * s < 3.2 ? 1 : 0, o.y); }

// ------------------------------------------------------------------ yerleştirme
function koy(ad, x, z, yaw = 0, o = {}) { const m = model(ad); if (!m) return null; const s = o.s || 1;
  let a = YER.get(ad); if (!a) YER.set(ad, a = []); a.push([x, o.y || 0, z, yaw, s, o.renk ?? 0xffffff, o.ex || 0, o.ez || 0, o.sy || s]);
  carp(m, x, z, yaw, s, o);
  if (m.isik && o.lamba !== false) { const c = Math.cos(yaw), sn = Math.sin(yaw), ix = -m.isik[0] * s, iz = m.isik[2] * s; D.lamps.push({ pos: new V3(x + ix * c + iz * sn, (o.y || 0) + m.isik[1] * s, z - ix * sn + iz * c), broken: olas(0.35), ph: R() * 10 }); }
  return m; }
function alan(m, x, z, yaw, s, pay) { const c = Math.abs(Math.cos(yaw)), sn = Math.abs(Math.sin(yaw)), hx = m.boy.x / 2 * s, hz = m.boy.z / 2 * s, ex = hx * c + hz * sn + pay, ez = hx * sn + hz * c + pay; return [x - ex, x + ex, z - ez, z + ez]; }
function koyA(ad, x, z, yaw = 0, o = {}) { const m = model(ad); if (!m) return null; const r = alan(m, x, z, yaw, o.s || 1, o.pay ?? 0.25); if (!bosMu(...r)) return null; if (o.yolYok && (yolda(x, z, 0.5))) return null; ayir(...r); return koy(ad, x, z, yaw, o); }
const K = (kit, re) => (K.c[kit + re] ??= kitAdlari(kit, re)); K.c = {};
const ates = (x, z, s = 1.6, y = 0) => ATES.push([x, y, z, s]), duman = (x, z, s = 3, h = 34, y = 1) => DUMAN.push([x, y, z, s, h]), yanik = (x, z, r = 12, a = 0.85) => YANIK.push([x, z, r, a]);
const boyaD = (k, x, z, r, g = 1) => BOYA.push([k, x, z, r, g]), boyaR = (k, x0, x1, z0, z1, g = 1) => BOYA.push([k, x0, x1, z0, z1, g, 1]);
const SOLUK = [0xffffff, 0xe9e2d6, 0xd2ccc2, 0xbdb7ae, 0xf2e6d2, 0xcfc4b4], ARABA_R = [0xffffff, 0x8a8078, 0xe8c8a8, 0xb9c0c8, 0x6a625c, 0xd8d0c0, 0xa89078], YESIL = [0xffffff, 0xe6f0d8, 0xd8e4c4, 0xf4f0d0, 0xc8d8b8];

// ------------------------------------------------------------------ prosedürel yapı parçaları (duvar, çadır, anıt…)
function yapiG(anahtar, g) { let a = YAPI.get(anahtar); if (!a) YAPI.set(anahtar, a = []); a.push(g); }
function kutuG(anahtar, x0, x1, y0, y1, z0, z1, kaplama = 2.5) { const g = new THREE.BoxGeometry(x1 - x0, y1 - y0, z1 - z0); g.translate((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2);
  const P = g.attributes.position, N = g.attributes.normal, U = g.attributes.uv; for (let i = 0; i < P.count; i++) { const nx = Math.abs(N.getX(i)), ny = Math.abs(N.getY(i)); U.setXY(i, (nx > 0.5 ? P.getZ(i) : P.getX(i)) / kaplama, (ny > 0.5 ? P.getZ(i) : P.getY(i)) / kaplama); } yapiG(anahtar, g); }
function duvar(x0, z0, x1, z1, h = 2.6, kal = 0.3, anahtar = 'beton') { const a = Math.min(x0, x1) - (z0 === z1 ? 0 : kal / 2), b = Math.max(x0, x1) + (z0 === z1 ? 0 : kal / 2), c = Math.min(z0, z1) - (z0 === z1 ? kal / 2 : 0), d = Math.max(z0, z1) + (z0 === z1 ? kal / 2 : 0);
  kutuG(anahtar, a, b, 0, h, c, d); kutuG(anahtar, a - 0.05, b + 0.05, h, h + 0.12, c - 0.05, d + 0.05); D.pushBox({ x0: a, x1: b, z0: c, z1: d, h: h + 0.12, mat: 'beton' }); DUVAR.push([+a.toFixed(2), +b.toFixed(2), +c.toFixed(2), +d.toFixed(2), h]); }
// kapı boşluklu çevre duvarı; kapilar: [{k:'N'|'S'|'W'|'E', t: 0..1, g: genişlik}]
function cevreDuvar(x0, x1, z0, z1, h, kapilar = [], anahtar = 'beton') { const kenar = (k, a0, a1, sabit) => { const ks = kapilar.filter(q => q.k === k).map(q => [a0 + (a1 - a0) * q.t - q.g / 2, a0 + (a1 - a0) * q.t + q.g / 2]).sort((p, q) => p[0] - q[0]); let p = a0;
    for (const [g0, g1] of [...ks, [a1, a1]]) { if (g0 - p > 0.5) { for (let s = p; s < g0 - 0.01; s += 20) { const e = Math.min(g0, s + 20); if (k === 'N' || k === 'S') duvar(s, sabit, e, sabit, h, 0.3, anahtar); else duvar(sabit, s, sabit, e, h, 0.3, anahtar); } } p = g1; } };
  kenar('N', x0, x1, z0); kenar('S', x0, x1, z1); kenar('W', z0, z1, x0); kenar('E', z0, z1, x1); }
function cadir(x, z, yaw) { OZEL.push(['cadir', x, z, yaw]); const w = 5.2, l = 7.5, h = 2.7, kh = 1.3, g = new THREE.BufferGeometry();
  const P = [[-w / 2, 0, -l / 2], [w / 2, 0, -l / 2], [w / 2, kh, -l / 2], [0, h, -l / 2], [-w / 2, kh, -l / 2], [-w / 2, 0, l / 2], [w / 2, 0, l / 2], [w / 2, kh, l / 2], [0, h, l / 2], [-w / 2, kh, l / 2]];
  const F = [[0, 1, 2], [0, 2, 4], [4, 2, 3], [6, 5, 9], [6, 9, 7], [7, 9, 8], [1, 6, 7], [1, 7, 2], [5, 0, 4], [5, 4, 9], [2, 7, 8], [2, 8, 3], [9, 4, 3], [9, 3, 8]], pos = [], uv = [];
  for (const f of F) for (const i of f) { const p = P[i]; pos.push(...p); uv.push((p[0] + p[2]) / 2.2, p[1] / 2.2); }
  g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(uv, 2)); g.computeVertexNormals(); g.rotateY(yaw); g.translate(x, 0, z); yapiG('cadir', g);
  const c = Math.abs(Math.cos(yaw)), s = Math.abs(Math.sin(yaw)), ex = w / 2 * c + l / 2 * s, ez = w / 2 * s + l / 2 * c; D.pushBox({ x0: x - ex, x1: x + ex, z0: z - ez, z1: z + ez, h: 2.2, mat: 'tahta' }); ayir(x - ex, x + ex, z - ez, z + ez); }

// ------------------------------------------------------------------ yollar, kaldırımlar, parseller
function cz(x0, x1, z0, z1, r = 0) { if (!olas(0.1)) CIZGI.push([x0, x1, z0, z1, r]); }
function anaYollar() {
  for (let i = 0; i < NX; i++) YOL.push({ x0: ANA_X[i] - GEN_X[i] / 2, x1: ANA_X[i] + GEN_X[i] / 2, z0: ANA_Z[0] - 7, z1: ANA_Z[NZ - 1] + 7, t: i === 2 ? 'bulvar' : 'cadde' });
  for (let j = 0; j < NZ; j++) YOL.push({ x0: -407, x1: 407, z0: ANA_Z[j] - GEN_Z[j] / 2, z1: ANA_Z[j] + GEN_Z[j] / 2, t: j === 4 ? 'bulvar' : 'cadde' });
  const cizgile = (dik, merkez, w, kesenler, kesGen) => { const kes = p => kesenler.some((a, k) => Math.abs(p - a) < kesGen[k] / 2 + 5), Q = (a, b, p0, p1, r) => dik ? cz(merkez + a, merkez + b, p0, p1, r) : cz(p0, p1, merkez + a, merkez + b, r);
    for (let p = kesenler[0] + 2, son = kesenler[kesenler.length - 1] - 2; p < son; p += 9) { if (kes(p) || kes(p + 8)) continue;
      if (w >= 18) { Q(-0.32, -0.18, p, p + 9, 1); Q(0.18, 0.32, p, p + 9, 1); Q(-w / 4 - 0.07, -w / 4 + 0.07, p, p + 4.5); Q(w / 4 - 0.07, w / 4 + 0.07, p, p + 4.5); } else Q(-0.08, 0.08, p, p + 4.5, 1);
      Q(-w / 2 + 0.5, -w / 2 + 0.64, p, p + 9); Q(w / 2 - 0.64, w / 2 - 0.5, p, p + 9); } };
  for (let i = 0; i < NX; i++) cizgile(true, ANA_X[i], GEN_X[i], ANA_Z, GEN_Z);
  for (let j = 0; j < NZ; j++) cizgile(false, ANA_Z[j], GEN_Z[j], ANA_X, GEN_X);
  for (let i = 1; i < NX - 1; i++) for (let j = 1; j < NZ - 1; j++) { const x = ANA_X[i], z = ANA_Z[j], wx = GEN_X[i], wz = GEN_Z[j]; // yaya geçitleri
    for (const yon of [-1, 1]) { const zc = z + yon * (wz / 2 + 2.6); for (let q = x - wx / 2 + 1; q < x + wx / 2 - 1; q += 1.1) cz(q, q + 0.55, zc - 1.5, zc + 1.5);
      const xc = x + yon * (wx / 2 + 2.6); for (let q = z - wz / 2 + 1; q < z + wz / 2 - 1; q += 1.1) cz(xc - 1.5, xc + 1.5, q, q + 0.55); } }
}
function altBol(B, nx, nz, gw, jit = 0.1) { const xs = [B.x0], zs = [B.z0], h = gw / 2, out = [];
  for (let k = 1; k < nx; k++) xs.push(B.x0 + (B.x1 - B.x0) * (k + ra(-jit, jit)) / nx); xs.push(B.x1);
  for (let k = 1; k < nz; k++) zs.push(B.z0 + (B.z1 - B.z0) * (k + ra(-jit, jit)) / nz); zs.push(B.z1);
  for (let k = 1; k < nx; k++) YOL.push({ x0: xs[k] - h, x1: xs[k] + h, z0: B.z0, z1: B.z1, t: 'ara' });
  for (let k = 1; k < nz; k++) YOL.push({ x0: B.x0, x1: B.x1, z0: zs[k] - h, z1: zs[k] + h, t: 'ara' });
  for (let a = 0; a < nx; a++) for (let b = 0; b < nz; b++) out.push({ x0: xs[a] + (a ? h : 0), x1: xs[a + 1] - (a < nx - 1 ? h : 0), z0: zs[b] + (b ? h : 0), z1: zs[b + 1] - (b < nz - 1 ? h : 0), dis: [b === 0, b === nz - 1, a === 0, a === nx - 1], a, b, tip: B.tip });
  return out; }
function halka(c, ana = 3, ara = 1.6) { const w = c.dis.map(d => d ? ana : ara); c.kw = w; // N,S,W,E
  KALD.push([c.x0, c.x1, c.z0, c.z0 + w[0]], [c.x0, c.x1, c.z1 - w[1], c.z1], [c.x0, c.x0 + w[2], c.z0 + w[0], c.z1 - w[1]], [c.x1 - w[3], c.x1, c.z0 + w[0], c.z1 - w[1]]);
  c.ic = { x0: c.x0 + w[2], x1: c.x1 - w[3], z0: c.z0 + w[0], z1: c.z1 - w[1] }; HUCRE.push(c); return c; }
const ICE = { N: [0, 1], S: [0, -1], W: [1, 0], E: [-1, 0] }, YAW = { N: 0, S: Math.PI, W: Math.PI / 2, E: -Math.PI / 2 }, ON = { N: Math.PI, S: 0, W: -Math.PI / 2, E: Math.PI / 2 };
function parseller(c, derin, gen) { const ic = c.ic, out = [], W = ic.x1 - ic.x0, Dp = ic.z1 - ic.z0;
  const sira = f => { const yat = f === 'N' || f === 'S', L = yat ? W : Dp - 2 * derin; if (L < gen * 0.8) return; const n = Math.max(1, Math.round(L / gen)), g = L / n;
    for (let i = 0; i < n; i++) { const t = (i + 0.5) * g; out.push(yat ? { f, w: g, d: derin, sx: ic.x0 + t, sz: f === 'N' ? ic.z0 : ic.z1, kose: i === 0 || i === n - 1 } : { f, w: g, d: Math.min(derin, W / 2 - 1), sx: f === 'W' ? ic.x0 : ic.x1, sz: ic.z0 + derin + t, kose: false }); } };
  sira('N'); sira('S'); if (Dp > 2 * derin + gen * 0.8) { sira('W'); sira('E'); } return out; }
function nokta(l, geri, yan = 0) { const [ix, iz] = ICE[l.f]; return [l.sx + ix * geri - iz * yan, l.sz + iz * geri + ix * yan]; }
function ev(l, o = {}) { const w = Math.round(clamp(l.w - (o.bosluk ?? 1.2), 9, o.wMax || 15)), d = Math.round(clamp(l.d - (o.geri || 0) - 1, 9, o.dMax || 12)), [x, z] = nokta(l, (o.geri || 0) + d / 2 + 0.3);
  const yat = l.f === 'N' || l.f === 'S', hx = (yat ? w : d) / 2, hz = (yat ? d : w) / 2; if (!bosMu(x - hx, x + hx, z - hz, z + hz)) return null;
  const ho = { style: o.style || 'ev', floors: o.kat || 1, w, d, yaw: YAW[l.f], damage: +(o.hasar ?? ra(0.2, 0.7)).toFixed(3) }, kp = D.addHouse(x, z, ho); if (!kp) return null; EVLER.push({ x: +x.toFixed(2), z: +z.toFixed(2), ...ho });
  if (kp.length) ayir(kp[0] - 1.3, kp[0] + 1.3, kp[1] - 1.3, kp[1] + 1.3); // kapı önü boş kalır
  ayir(x - hx - 0.5, x + hx + 0.5, z - hz - 0.5, z + hz + 0.5); return { x, z, w, d }; }
function bina(ad, x, z, uzunX, o = {}) { const m = model(ad); if (!m) return null; const yaw = ((m.boy.x >= m.boy.z) === uzunX ? 0 : Math.PI / 2) + (olas(0.5) ? Math.PI : 0); return koyA(ad, x, z, yaw, { pay: 1.2, s: ra(0.94, 1.08), renk: sec(SOLUK), ...o }); }
// bir noktanın çevresine küçük eşya serpiştirir
function serp(adlar, n, x, z, r, o = {}) { if (!adlar.length) return; for (let i = 0; i < n; i++) { const a = R() * 6.283, d = Math.sqrt(R()) * r, px = x + Math.cos(a) * d, pz = z + Math.sin(a) * d; if (o.yolYok !== false && yolda(px, pz, 0.4)) continue; koyA(sec(adlar), px, pz, R() * 6.283, { s: ra(o.s0 || 0.85, o.s1 || 1.2), renk: o.renkler ? sec(o.renkler) : 0xffffff, pay: o.pay ?? 0.1, ...o.ek }); } }
const MOLOZ = [];
function moloz(x, z, buyukluk = 1) { MOLOZ.push([x, z, 3.2 * buyukluk]); const y = K('Yikinti', /Moloz|Yigin/); if (y.length) { koyA(sec(y), x, z, R() * 6.283, { s: ra(0.8, 1.25) * buyukluk, renk: sec(SOLUK), pay: 0.1 }); serp(K('Yikinti', /Blok|Parca|Kolon|Kiris/), 2 + ri(3), x, z, 5 * buyukluk, { s0: 0.7, s1: 1.3 }); }
  else serp(K('Doga', /Kaya_(Blok|Yassi|Orta)|Tas/), 4 + ri(4), x, z, 4 * buyukluk, { s0: 0.6, s1: 1.3, renkler: [0xb8b2a8, 0x9c968c, 0xcfc8bc] });
  const yd = K('Yikinti', /Yikik_Duvar|Egik/); if (yd.length && olas(0.6)) koyA(sec(yd), x + ra(-4.5, 4.5) * buyukluk, z + ra(-4.5, 4.5) * buyukluk, ri(4) * Math.PI / 2 + ra(-0.2, 0.2), { renk: sec(SOLUK), s: ra(0.95, 1.2), pay: 0.1 });
  boyaD(2, x, z, 5 * buyukluk, 0.6); }
// yıkık bina kabuğu (parselde): çökmüş bir yapıdan kalan iki katlı duvarlar
function harabe(l) { const yb = K('Yikinti', /Yikik_Bina/); if (!yb.length) return false; const [x, z] = nokta(l, 5.5), ok = bina(sec(yb), x, z, l.f === 'N' || l.f === 'S', { s: ra(1.1, 1.35), pay: 0.4 }); if (ok) { moloz(...nokta(l, 5.5, ra(4, 6) * (olas(0.5) ? 1 : -1)), 0.8); boyaD(2, x, z, 8, 0.7); } return !!ok; }
// yol barikatı: ortada araç geçecek boşluk kalır
function barikat(x, z, yat, gen) { const t = [...K('Askeri', /Tetrapod|Beton_Kup/), 'PH_Beton_Bariyer_1']; for (let o = -gen / 2 + 1.2; o <= gen / 2 - 1.2; o += 1.75) { if (Math.abs(o) < 2.7) continue; koyA(sec(t), yat ? x + ra(-0.4, 0.4) : x + o, yat ? z + o : z + ra(-0.4, 0.4), R() * 6.283, { renk: sec(SOLUK), pay: 0 }); } serp(['PH_Eski_Lastik', ...K('Esya', /Varil/)], 3, x, z, gen / 2, { yolYok: false }); }
function agac(x, z, o = {}) { const t = o.kuru ? K('Agac', /Kuru|Yanik|Ciplak|Olu/) : K('Agac', /^(?!.*(Kuru|Yanik|Ciplak|Olu))/); if (!t.length) return null; const s = ra(o.s0 || 0.8, o.s1 || 1.25); return koyA(sec(t), x, z, R() * 6.283, { s, sy: s * ra(0.9, 1.15), renk: o.kuru ? sec([0xffffff, 0x9a9088, 0x6e665e]) : sec(YESIL), pay: -0.6 * s, yolYok: true }); }
function cim(x, z, n, r) { serp(K('Bitki', /Cim|Ot/), n, x, z, r, { s0: 0.8, s1: 1.5, renkler: YESIL, pay: -1 }); }
function cali(x, z, n, r) { serp(K('Bitki', /Cali|Funda|Egrelti|Isirgan|Sarmasik|Yaban/), n, x, z, r, { s0: 0.8, s1: 1.4, renkler: YESIL, pay: -0.3 }); }
function cit(x0, z0, x1, z1, eksik = 0.12, tur = 'PH_Tel_Cit_1') { const m = model(tur) || model(tur = 'PH_Tel_Cit_1'); if (!m) return; const yat = Math.abs(x1 - x0) >= Math.abs(z1 - z0), L = yat ? x1 - x0 : z1 - z0, ad = tur === 'PH_Tel_Cit_1' ? 2.914 : Math.max(m.boy.x, m.boy.z) - 0.04, n = Math.floor(Math.abs(L) / ad), sg = Math.sign(L) || 1;
  for (let i = 0; i < n; i++) { if (olas(eksik)) continue; const t = (i + 0.5) * ad * sg, x = yat ? x0 + t : x0, z = yat ? z0 : z0 + t; if (yolda(x, z, 0.3)) continue; koyA(tur, x, z, (yat === (m.boy.x >= m.boy.z) ? 0 : Math.PI / 2), { pay: -0.02, ex: olas(0.1) ? ra(-0.25, 0.25) : 0, renk: sec([0xffffff, 0xd8d0c0, 0xc0b8a8]) }); } }
function kaldirimEsya(c, tur) { // ana yola bakan kaldırımlarda lamba/direk ve ufak eşya
  const kenarlar = [['N', c.x0, c.x1, c.z0 + 0.9, true], ['S', c.x0, c.x1, c.z1 - 0.9, true], ['W', c.z0, c.z1, c.x0 + 0.9, false], ['E', c.z0, c.z1, c.x1 - 0.9, false]];
  kenarlar.forEach(([k, a0, a1, sabit, yat], i) => { if (!c.dis[i]) return; const P = (t, ic = 0) => yat ? [t, sabit + (k === 'N' ? ic : -ic)] : [sabit + (k === 'W' ? ic : -ic), t];
    for (let t = a0 + ra(8, 20); t < a1 - 8; t += ra(34, 42)) { const [x, z] = P(t); if (tur === 'lamba') koy('PH_Sokak_Lambasi_1', x, z, R() * 6.283, { ez: olas(0.25) ? ra(-0.12, 0.12) : 0, renk: sec([0xffffff, 0xc8c8c8]) }); else koy('PH_Elektrik_Diregi', x, z, yat ? 0 : Math.PI / 2, { ez: olas(0.3) ? ra(-0.1, 0.1) : 0, s: ra(0.95, 1.08) }); }
    SONRA.push(() => { for (let t = a0 + 5; t < a1 - 5; t += ra(9, 22)) { const [x, z] = P(t, ra(0.6, 1.4)), q = R();
      if (q < 0.16) koyA('PH_Cop_Bidonu', x, z, R() * 6.28, { ex: olas(0.3) ? 1.5 : 0, y: 0 }); else if (q < 0.26) koyA('PH_Sokak_Banki', x, z, ON[k] + Math.PI, {}); else if (q < 0.33) koyA('PH_Yangin_Muslugu', x, z, R() * 6.28, { renk: sec([0xffffff, 0xd8c8a0]) }); else if (q < 0.4) koyA(sec(['PH_Elektrik_Kutusu_1', 'PH_Elektrik_Kutusu_2']), x, z, ON[k] + Math.PI, {}); else if (q < 0.44) koyA('PH_Ankesorlu_Telefon', x, z, ON[k] + Math.PI, {}); else if (q < 0.56) koyA(sec(['PH_Eski_Lastik', 'PH_Pasli_Jant', 'PH_Rogar_Kapagi']), x, z, R() * 6.28, {}); else if (q < 0.66) serp(K('Esya', /Cop|Karton|Koli|Kasa/), 2, x, z, 1.5, { yolYok: false }); } }); }); }

// ------------------------------------------------------------------ bölgeler
function merkez(B, meydanVar) { const hs = altBol(B, 3, 3, 8);
  for (const c of hs) { halka(c); boyaR(1, c.x0, c.x1, c.z0, c.z1, 0.75);
    if (meydanVar && c.a === 2 && c.b === 0) { meydan(c); continue; }
    kaldirimEsya(c, 'lamba'); const ic = c.ic, W = ic.x1 - ic.x0, Dp = ic.z1 - ic.z0;
    if (olas(0.62)) { const ad = sec(['Harabe_Apt_3', 'Tugla_Bina_1', 'Harabe_Apt_2', 'Harabe_Apt_3']), m = model(ad); if (m) { const L = Math.max(m.boy.x, m.boy.z) / 2 + 1.5, Kk = Math.min(m.boy.x, m.boy.z) / 2 + 1.5, sol = olas(0.5), ust = olas(0.5); bina(ad, sol ? ic.x0 + L : ic.x1 - L, ust ? ic.z0 + Kk : ic.z1 - Kk, true); } }
    for (const l of parseller(c, 13, 15)) { if (olas(0.16)) { const [x, z] = nokta(l, 6); if (!(olas(0.55) && harabe(l))) moloz(x, z, 1.1); if (olas(0.3)) ates(x + ra(-2, 2), z + ra(-2, 2), 1.4); continue; }
      const dk = olas(0.45); ev(l, { style: dk ? 'dukkan' : 'apartman', kat: dk ? 1 : 2 + ri(2), hasar: ra(0.4, 0.88), bosluk: 0.6 }); }
    const cx = (ic.x0 + ic.x1) / 2, czz = (ic.z0 + ic.z1) / 2; moloz(cx + ra(-6, 6), czz + ra(-6, 6), 0.9); if (olas(0.5)) agac(cx + ra(-8, 8), czz + ra(-8, 8), { kuru: true });
    serp(['PH_Eski_Lastik', 'PH_Cop_Bidonu', ...K('Esya', /Varil|Sandik|Kasa/)], 5, cx, czz, Math.min(W, Dp) / 3);
    if (olas(0.35)) koyA(olas(0.5) ? 'PH_Ortulu_Araba' : 'PatlamisAraba', cx + ra(-5, 5), czz + ra(-5, 5), R() * 6.28, { renk: sec(ARABA_R), yolYok: true }); }
  // sokak barikatları
  for (const c of hs) if (olas(0.3)) { const x = c.x1 + 4, z = (c.z0 + c.z1) / 2 + ra(-10, 10); for (let k = -1; k <= 1; k++) koyA(sec(['PH_Beton_Bariyer_1', 'PH_Beton_Bariyer_2']), x + k * 1.9, z + ra(-0.3, 0.3), ra(-0.2, 0.2), {}); } }
function meydan(c) { const ic = c.ic, x = (ic.x0 + ic.x1) / 2, z = (ic.z0 + ic.z1) / 2; OZEL.push(['anit', x, z, 0]); boyaR(1, c.x0, c.x1, c.z0, c.z1, 1); PARKLAR.push([x, z, 0]);
  for (let k = 0; k < 3; k++) { const r = 5.5 - k * 1.5; kutuG('tas', x - r, x + r, k * 0.35, (k + 1) * 0.35, z - r, z + r); } D.pushBox({ x0: x - 5.5, x1: x + 5.5, z0: z - 5.5, z1: z + 5.5, h: 0.4, mat: 'beton' }); D.pushBox({ x0: x - 2.5, x1: x + 2.5, z0: z - 2.5, z1: z + 2.5, h: 1.05, mat: 'beton' });
  const dk = new THREE.CylinderGeometry(0.5, 1.15, 11, 4, 1); dk.rotateY(Math.PI / 4); dk.translate(x, 1.05 + 5.5, z); yapiG('tas', dk); D.pushBox({ x0: x - 0.9, x1: x + 0.9, z0: z - 0.9, z1: z + 0.9, h: 12, mat: 'beton' }); ayir(x - 6, x + 6, z - 6, z + 6);
  for (let k = 0; k < 8; k++) { const a = k / 8 * 6.283 + 0.39, r = 13; koyA('PH_Sokak_Banki', x + Math.cos(a) * r, z + Math.sin(a) * r, Math.atan2(-Math.cos(a), -Math.sin(a)), {}); }
  for (const [dx, dz] of [[-1, -1], [1, -1], [-1, 1], [1, 1]]) { koy('PH_Sokak_Lambasi_1', x + dx * 19, z + dz * 19, 0, {}); agac(x + dx * 23, z + dz * 12, {}); agac(x + dx * 12, z + dz * 23, { kuru: olas(0.5) }); cali(x + dx * 17, z + dz * 22, 3, 3); }
  moloz(x + 15, z - 6, 1); koyA('PatlamisAraba', x - 16, z + 5, 0.8, { renk: 0x8a8078 }); yanik(x - 16, z + 5, 9); ates(x - 16, z + 5, 1.5, 0.6); duman(x - 16, z + 5, 3, 30);
  const ks = 'Kum_Torbasi_Siper_1'; koyA(ks, x + 4, z + 20, 0.1, {}); koyA(ks, x - 6, z + 20.5, -0.15, {}); serp(K('Esya', /Sandik|Cephane|Varil/), 5, x, z + 23, 4);
  for (const l of parseller(c, 12, 15)) if (l.f === 'S' || l.f === 'W') ev(l, { style: 'dukkan', kat: 1, hasar: ra(0.5, 0.8), bosluk: 0.6 }); }
function apartman(B) { const hs = altBol(B, 2, 1, 10);
  for (const c of hs) { halka(c); kaldirimEsya(c, 'lamba'); const ic = c.ic, cx = (ic.x0 + ic.x1) / 2; boyaR(0, c.x0, c.x1, c.z0, c.z1, 0.35);
    let k = 0; for (let z = ic.z0 + 24; z < ic.z1 - 22; z += 47, k++) { const ad = ['Harabe_Apt_1', 'Harabe_Apt_2', 'Harabe_Apt_1'][k % 3]; bina(ad, cx + (k % 2 ? 9 : -9), z, true);
      if (z + 24 < ic.z1 - 20) { const pz = z + 23.5, px0 = cx - 26, px1 = cx + 26; YOL.push({ x0: px0, x1: px1, z0: pz - 6.5, z1: pz + 6.5, t: 'otopark' }); YOL.push({ x0: px1, x1: ic.x1 + 2, z0: pz - 3, z1: pz + 3, t: 'ara' });
        for (let x = px0 + 2; x < px1 - 1.5; x += 2.9) { if (olas(0.45)) continue; const ust = olas(0.5), yn = olas(0.7); koyA(yn ? 'PatlamisAraba' : 'PH_Ortulu_Araba', x, pz + (ust ? -3.4 : 3.4), (ust ? 0 : Math.PI) + ra(-0.08, 0.08), { renk: sec(ARABA_R), s: ra(0.96, 1.05) }); if (yn && olas(0.25)) yanik(x, pz + (ust ? -3.4 : 3.4), 7, 0.7); } } }
    for (const l of parseller(c, 14, 17)) { if (l.f !== 'N' && l.f !== 'S') continue; if (olas(0.5)) ev(l, { style: 'apartman', kat: 3, hasar: ra(0.3, 0.7) }); else if (olas(0.35)) bina('Harabe_Apt_3', ...nokta(l, 11), true); }
    for (let i = 0; i < 16; i++) { const x = ra(ic.x0 + 4, ic.x1 - 4), z = ra(ic.z0 + 4, ic.z1 - 4); if (agac(x, z, { kuru: olas(0.2) })) { cim(x, z, 5, 5); if (olas(0.5)) cali(x, z, 2, 4); } }
    for (let i = 0; i < 5; i++) { const x = ra(ic.x0 + 6, ic.x1 - 6), z = ra(ic.z0 + 6, ic.z1 - 6); koyA(sec(['PH_Sokak_Banki', 'PH_Piknik_Masasi', 'PH_Cop_Bidonu', 'PH_Elektrik_Kutusu_2']), x, z, ri(4) * Math.PI / 2, { yolYok: true }); }
    moloz(ra(ic.x0 + 10, ic.x1 - 10), ra(ic.z0 + 10, ic.z1 - 10), 1.2); moloz(ra(ic.x0 + 10, ic.x1 - 10), ra(ic.z0 + 10, ic.z1 - 10), 0.8); } }
function mahalleParsel(l, hasarli) { const [gx, gz] = nokta(l, 12);
  if (hasarli > 0.85 || olas(0.1)) { if (olas(0.3) && harabe(l)) { boyaD(0, gx, gz, 9, 0.5); return; } if (!bina('Harabe_Ev_1', ...nokta(l, 9), true, { s: ra(0.95, 1.1) })) moloz(gx, gz, 1); else { moloz(...nokta(l, 4, ra(-4, 4)), 0.7); if (hasarli > 0.85 && olas(0.5)) ates(...nokta(l, 9, 3), 1.3, 1.5); } boyaD(0, gx, gz, 9, 0.5); return; }
  if (olas(0.08)) { agac(gx, gz, {}); cim(gx, gz, 10, 8); cali(gx, gz, 4, 7); moloz(...nokta(l, 6, ra(-3, 3)), 0.6); return; }
  const geri = ra(3, 6), h = ev(l, { style: 'ev', kat: 1 + (olas(0.5) ? 1 : 0), geri, wMax: 13, dMax: 11, bosluk: 5.5, hasar: hasarli > 0 ? ra(0.6, 0.95) : ra(0.15, 0.6) }); if (!h) return;
  const arka = geri + h.d + 4; if (arka < l.d - 1) { agac(...nokta(l, ra(arka, l.d - 1.5), ra(-l.w / 3, l.w / 3)), { kuru: hasarli > 0 && olas(0.6) }); if (olas(0.5)) agac(...nokta(l, ra(arka, l.d - 1.5), ra(-l.w / 3, l.w / 3)), {}); }
  cali(...nokta(l, 1.6, ra(-l.w / 3, l.w / 3)), 2, 1.5); cim(...nokta(l, l.d * 0.75, 0), 7, l.w / 2.4); cim(...nokta(l, 2, 0), 4, l.w / 2.4);
  if (olas(0.4)) { const yn = olas(0.5) ? 1 : -1, [ax, az] = nokta(l, 2.5, yn * (l.w / 2 - 0.2)), [bx, bz] = nokta(l, Math.min(l.d - 0.5, 16), yn * (l.w / 2 - 0.2)); cit(ax, az, bx, bz, 0.2); }
  if (olas(0.22)) { const yat = l.f === 'N' || l.f === 'S'; koyA(olas(0.6) ? 'PH_Ortulu_Araba' : 'PatlamisAraba', ...nokta(l, 4.5, (h.w / 2 + 1.7) * (olas(0.5) ? 1 : -1)), (yat ? 0 : Math.PI / 2) + ra(-0.06, 0.06), { renk: sec(ARABA_R) }); }
  if (olas(0.3)) serp([...K('Esya', /Varil|Sandik|Kasa|Bidon|Cop/), 'PH_Eski_Lastik'], 2, ...nokta(l, geri + h.d + 2, 0), 3); }
function mahalle(B, hasarFn) { const hs = altBol(B, 3, 3, 7);
  for (const c of hs) { halka(c, 3, 1.4); kaldirimEsya(c, 'direk'); const ic = c.ic, cx = (ic.x0 + ic.x1) / 2, czz = (ic.z0 + ic.z1) / 2;
    if (c.a === 1 && c.b === 1 && !hasarFn) { PARKLAR.push([cx, czz, Math.min(ic.x1 - ic.x0, ic.z1 - ic.z0) / 2 - 2]); for (let i = 0; i < 14; i++) agac(ra(ic.x0 + 3, ic.x1 - 3), ra(ic.z0 + 3, ic.z1 - 3), { kuru: olas(0.15) }); cim(cx, czz, 40, 22); cali(cx, czz, 10, 20);
      for (let i = 0; i < 4; i++) koyA(sec(['PH_Sokak_Banki', 'PH_Piknik_Masasi']), cx + ra(-14, 14), czz + ra(-14, 14), ri(4) * Math.PI / 2, {}); serp(K('Doga', /Kaya|Kutuk/), 4, cx, czz, 18, { s0: 0.5, s1: 0.9 }); koy('PH_Sokak_Lambasi_1', cx, czz, 0, {}); continue; }
    // ara sokak boyunca direkler
    for (let x = c.x0 + ra(6, 20); x < c.x1 - 6; x += ra(38, 46)) if (!c.dis[0]) koy('PH_Elektrik_Diregi', x, c.z0 + 0.7, 0, { ez: olas(0.3) ? ra(-0.1, 0.1) : 0 });
    for (const l of parseller(c, Math.min(26, (ic.z1 - ic.z0) / 2 - 0.5), 19)) mahalleParsel(l, hasarFn ? hasarFn(...nokta(l, 10)) : 0); } }
function sanayi(B, satir) { const hs = altBol(B, 2, 2, 10, 0.05);
  hs.forEach((c, n) => { halka(c, 3, 1.2); kaldirimEsya(c, 'direk'); const x0 = c.ic.x0 + 3, x1 = c.ic.x1 - 3, z0 = c.ic.z0 + 3, z1 = c.ic.z1 - 3, cx = (x0 + x1) / 2, czz = (z0 + z1) / 2; boyaR(1, x0, x1, z0, z1, 0.95); boyaR(0, x0, x1, z0, z1, 0.25);
    cevreDuvar(x0, x1, z0, z1, 2.7, [{ k: c.a === 0 ? 'E' : 'W', t: 0.5, g: 10 }, { k: c.b === 0 ? 'S' : 'N', t: ra(0.3, 0.7), g: 9 }]);
    const tur = (n + satir * 2) % 4, I = (fx, fz) => [x0 + (x1 - x0) * fx, z0 + (z1 - z0) * fz];
    // idare binası: kapının karşısındaki duvarın ortasında, avluya bakar (girilebilir)
    ev(c.b === 0 ? { f: 'S', w: 14, d: 13, sx: cx, sz: z0 + 13.6 } : { f: 'N', w: 14, d: 13, sx: cx, sz: z1 - 13.6 }, { style: 'dukkan', kat: 1, hasar: ra(0.4, 0.7) });
    if (tur === 0) { bina('Depo_Tripo_1', ...I(0.36, 0.33), true); koyA('Su_Kulesi_1', ...I(0.8, 0.78), R() * 6.28, { pay: 1 }); }
    else if (tur === 1) { bina('Tugla_Bina_1', ...I(0.35, 0.36), true); const [bx, bz] = I(0.74, 0.3); OZEL.push(['baca', bx, bz, 0]); const g = new THREE.CylinderGeometry(1.25, 1.9, 32, 14, 1); g.translate(bx, 16, bz); const U = g.attributes.uv; for (let i = 0; i < U.count; i++) U.setXY(i, U.getX(i) * 5, U.getY(i) * 13); yapiG('tugla', g); D.pushBox({ x0: bx - 1.6, x1: bx + 1.6, z0: bz - 1.6, z1: bz + 1.6, h: 32, mat: 'beton' }); ayir(bx - 2, bx + 2, bz - 2, bz + 2); }
    else if (tur === 2) { bina('Depo_Tripo_1', ...I(0.3, 0.3), true, { renk: 0xd8d0c0 }); bina('Depo_Tripo_1', ...I(0.72, 0.68), false, { renk: 0xbdb7ae }); koyA('Kamyon_Enkaz_1', ...I(0.25, 0.75), R() * 6.28, { renk: sec(ARABA_R) }); }
    else { { const [a0, b0] = I(0.05, 0.52), [a1] = I(0.62, 0.52); cit(a0, b0, a1, b0, 0.18); }
      for (let i = 0; i < 12; i++) { const [px, pz] = I(0.12 + (i % 4) * 0.13, 0.15 + Math.floor(i / 4) * 0.12); if (olas(0.8)) koyA('PatlamisAraba', px, pz, ra(-0.2, 0.2) + (olas(0.3) ? 1.57 : 0), { renk: sec(ARABA_R), s: ra(0.95, 1.05) }); }
      for (let i = 0; i < 4; i++) serp(['PH_Eski_Lastik', 'PH_Pasli_Jant'], 9, ...I(ra(0.55, 0.9), ra(0.2, 0.8)), 2.2, { yolYok: false, pay: -0.2 }); koyA('Otobus_Enkaz_1', ...I(0.75, 0.25), 0.3, { renk: sec(ARABA_R) }); koyA('Tank_Enkaz_1', ...I(0.3, 0.78), 2.1, {}); }
    const kons = K('Askeri', /Konteyner/); for (let i = 0; i < 5 && kons.length; i++) { const [px, pz] = I(ra(0.1, 0.9), ra(0.1, 0.9)), yw = ri(2) * Math.PI / 2 + ra(-0.05, 0.05), ad = sec(kons), rk = sec([0xffffff, 0xc8a890, 0x98a8b8, 0xb8c0a0]); if (koyA(ad, px, pz, yw, { renk: rk, pay: 0.6 }) && olas(0.3)) koy(ad, px, pz, yw + ra(-0.1, 0.1), { y: model(ad).boy.y, renk: sec([0xffffff, 0xc8a890, 0x98a8b8]), col: false }); }
    for (let i = 0; i < 6; i++) { const [px, pz] = I(ra(0.08, 0.92), ra(0.08, 0.92)); serp(K('Esya', /Varil|Sandik|Kasa|Palet|Tup|Bidon|Cimento/), 3 + ri(4), px, pz, 2.4, { yolYok: false, renkler: [0xffffff, 0xd0c8b8, 0xb0a898] }); }
    for (const ad of K('Esya', /Jenerator|Kompresor|El_Arabasi|Alet/)) koyA(ad, ...I(ra(0.1, 0.9), ra(0.1, 0.9)), R() * 6.28, {});
    moloz(...I(ra(0.2, 0.8), ra(0.2, 0.8)), 1.1); for (let i = 0; i < 3; i++) agac(...I(ra(0.05, 0.95), ra(0.05, 0.95)), { kuru: true, s0: 0.6, s1: 0.9 });
  }); }
function park(B) { const c = halka({ ...B, dis: [true, true, true, true] }), ic = c.ic, cx = (ic.x0 + ic.x1) / 2, czz = (ic.z0 + ic.z1) / 2, W = ic.x1 - ic.x0, Dp = ic.z1 - ic.z0; kaldirimEsya(c, 'lamba'); PARKLAR.push([cx, czz, Math.min(W, Dp) / 2]);
  const yolUst = (x, z) => Math.abs(x - cx) < 3 || Math.abs(z - czz) < 3 || Math.abs(Math.hypot(x - cx, (z - czz) * W / Dp) - W * 0.33) < 2.6 || Math.hypot(x - cx, z - czz) < 11;
  for (let t = 0; t <= 1.001; t += 0.01) { boyaD(0, ic.x0 + W * t, czz, 3, 0.9); boyaD(0, cx, ic.z0 + Dp * t, 3, 0.9); const a = t * 6.283; boyaD(0, cx + Math.cos(a) * W * 0.33, czz + Math.sin(a) * Dp * 0.33, 2.8, 0.9); } boyaD(0, cx, czz, 12, 1);
  // kuru havuz
  OZEL.push(['havuz', cx, czz, 0]);
  const hv = new THREE.TorusGeometry(6, 0.45, 6, 22); hv.rotateX(Math.PI / 2); hv.translate(cx, 0.35, czz); yapiG('tas', hv); const hk = new THREE.CylinderGeometry(0.9, 1.2, 1.6, 10); hk.translate(cx, 0.8, czz); yapiG('tas', hk); D.pushBox({ x0: cx - 1.1, x1: cx + 1.1, z0: czz - 1.1, z1: czz + 1.1, h: 1.6, mat: 'beton' }); ayir(cx - 7, cx + 7, czz - 7, czz + 7);
  // düşen helikopter
  const hx = cx - W * 0.2, hz = czz + Dp * 0.22; ayir(hx - 3, hx + 3, hz - 3, hz + 3); koy('Helikopter_Enkaz_1', hx, hz, 0.7, { ez: 0.12 }); yanik(hx, hz, 17); boyaD(2, hx, hz, 16, 1); ates(hx + 2.5, hz - 1.5, 2, 0.8); ates(hx - 3, hz + 2, 1.3, 0.3); duman(hx, hz, 4, 42); moloz(hx + 9, hz + 6, 0.7);
  for (let i = 0; i < 5; i++) agac(hx + ra(-16, 16), hz + ra(-16, 16), { kuru: true });
  let n = 0; for (let i = 0; i < 400 && n < 92; i++) { const x = ra(ic.x0 + 3, ic.x1 - 3), z = ra(ic.z0 + 3, ic.z1 - 3); if (yolUst(x, z) || Math.hypot(x - hx, z - hz) < 13) continue; if (agac(x, z, { kuru: olas(0.1), s0: 0.85, s1: 1.4 })) { n++; if (olas(0.6)) cim(x, z, 3, 4); } }
  for (let i = 0; i < 46; i++) { const x = ra(ic.x0 + 3, ic.x1 - 3), z = ra(ic.z0 + 3, ic.z1 - 3); if (!yolUst(x, z)) { cali(x, z, 2, 2.5); cim(x, z, 6, 5); } }
  for (let i = 0; i < 36; i++) cim(ra(ic.x0 + 3, ic.x1 - 3), ra(ic.z0 + 3, ic.z1 - 3), 6, 6);
  for (let t = 0.06; t < 0.95; t += 0.11) { for (const sgn of [-1, 1]) { if (Math.abs(t - 0.5) < 0.1) continue; koyA(olas(0.75) ? 'PH_Sokak_Banki' : 'PH_Cop_Bidonu', ic.x0 + W * t, czz + sgn * 4.2, sgn > 0 ? Math.PI : 0, {}); koyA('PH_Sokak_Banki', cx + sgn * 4.2, ic.z0 + Dp * t, sgn > 0 ? -Math.PI / 2 : Math.PI / 2, {}); }
    if (Math.abs(t - 0.5) > 0.08) { koy('PH_Sokak_Lambasi_1', ic.x0 + W * t, czz - 3.8, 0, {}); koy('PH_Sokak_Lambasi_1', cx - 3.8, ic.z0 + Dp * t + 6, 0, {}); } }
  for (let i = 0; i < 5; i++) { const a = R() * 6.28, r = ra(20, W * 0.3); koyA('PH_Piknik_Masasi', cx + Math.cos(a) * r, czz + Math.sin(a) * r, R() * 6.28, { yolYok: true }); }
  serp(K('Doga', /Kaya/), 16, cx, czz, W * 0.45, { s0: 0.5, s1: 1.1 }); serp(K('Doga', /Kutuk|Govde/), 10, cx, czz, W * 0.45, {}); serp(K('Doga', /Tas/), 30, cx, czz, W * 0.45, { pay: -0.5 }); }
function ucakIzi() { return { x0: 386, z0: -12, x1: 296, z1: 330 }; }
function izUzak(x, z) { const L = ucakIzi(), dx = L.x1 - L.x0, dz = L.z1 - L.z0, t = clamp(((x - L.x0) * dx + (z - L.z0) * dz) / (dx * dx + dz * dz), 0, 1); return [Math.hypot(x - L.x0 - dx * t, z - L.z0 - dz * t), t]; }
function ucakAlani(B) { const c = halka({ ...B, dis: [true, true, true, true] }), ic = c.ic, L = ucakIzi(), dx = L.x1 - L.x0, dz = L.z1 - L.z0, yon = Math.atan2(dx, dz); boyaR(0, c.x0, c.x1, c.z0, c.z1, 0.6); kaldirimEsya(c, 'direk');
  for (let t = 0.3; t <= 1.0; t += 0.07) { const x = L.x0 + dx * t + ra(-4, 4), z = L.z0 + dz * t + ra(-4, 4); yanik(x, z, ra(12, 18), 0.9); boyaD(2, x, z, 20, 0.8); }
  const ux = L.x1, uz = L.z1 - 8; ayir(ux - 6, ux + 6, uz - 6, uz + 6); koy('Ucak_Enkaz_1', ux, uz, yon + Math.PI, { s: 1 }); ates(ux + 6, uz - 5, 2.4, 1.2); ates(ux - 7, uz + 4, 1.8, 0.8); ates(ux + 1, uz + 9, 1.5, 0.4); duman(ux, uz, 5, 55); duman(ux - 8, uz + 6, 3.5, 40);
  let n = 0; for (let i = 0; i < 60 && n < 6; i++) { const t = ra(0.52, 0.93), yan = ra(12, 38) * (olas(0.5) ? 1 : -1), x = L.x0 + dx * t + Math.cos(yon) * yan, z = L.z0 + dz * t - Math.sin(yon) * yan; if (x < ic.x0 + 8 || x > ic.x1 - 8 || z < ic.z0 + 8 || z > ic.z1 - 8) continue;
    if (koyA('Ucak_Parca_1', x, z, R() * 6.28, { s: ra(0.8, 1.2), renk: sec([0xffffff, 0xb0a8a0, 0x807870, 0xd8d0c8]), ez: ra(-0.15, 0.15), pay: 0.5 })) { n++; yanik(x, z, 10, 0.8); if (olas(0.5)) ates(x + ra(-2, 2), z + ra(-2, 2), 1.4, 0.4); if (olas(0.35)) duman(x, z, 3, 34); } }
  for (let i = 0; i < 16; i++) { const t = ra(0.5, 1), yan = ra(-34, 34), x = L.x0 + dx * t + Math.cos(yon) * yan, z = L.z0 + dz * t - Math.sin(yon) * yan; if (x < ic.x0 + 4 || x > ic.x1 - 4 || z > ic.z1 - 4) continue; if (olas(0.4)) moloz(x, z, ra(0.6, 1)); else serp(['PH_Pasli_Jant', 'PH_Eski_Lastik', ...K('Yikinti', /Parca|Blok/), ...K('Esya', /Varil/)], 4, x, z, 4, { renkler: [0x807870, 0xb0a8a0, 0xffffff] }); }
  for (let i = 0; i < 26; i++) { const x = ra(ic.x0 + 4, ic.x1 - 4), z = ra(ic.z0 + 4, ic.z1 - 4), [d] = izUzak(x, z); if (d < 12) continue; if (agac(x, z, { kuru: d < 45 || olas(0.3) })) cim(x, z, 4, 5); }
  serp(K('Doga', /Kaya/), 12, (ic.x0 + ic.x1) / 2, (ic.z0 + ic.z1) / 2, 80, { s0: 0.5, s1: 1.2 }); for (let i = 0; i < 30; i++) cim(ra(ic.x0 + 3, ic.x1 - 3), ra(ic.z0 + 3, ic.z1 - 3), 5, 6); }
function kuyruk(dikey, sabit, a0, a1, seritler, yog) { for (const sr of seritler) { let p = a0 + ra(0, 7);
    while (p < a1 - 6) { const q = R(), ad = q < 0.76 ? 'PatlamisAraba' : q < 0.84 ? 'PH_Ortulu_Araba' : q < 0.91 ? 'Otobus_Enkaz_1' : q < 0.975 ? 'Kamyon_Enkaz_1' : 'Tank_Enkaz_1', m = model(ad); if (!m) break; const s = ra(0.95, 1.06), L = Math.max(m.boy.x, m.boy.z) * s;
      const uzunZ = m.boy.z >= m.boy.x, yaw = (dikey === uzunZ ? 0 : Math.PI / 2) + (olas(0.5) ? Math.PI : 0) + (olas(0.12) ? ra(-0.7, 0.7) : ra(-0.1, 0.1)), yanal = sabit + sr + ra(-0.35, 0.35), x = dikey ? yanal : p + L / 2, z = dikey ? p + L / 2 : yanal;
      if (olas(yog) && koyA(ad, x, z, yaw, { s, renk: sec(ARABA_R), pay: 0.15 })) { if (olas(0.3)) yanik(x, z, ra(5, 9), 0.75); if (olas(0.07)) { ates(x, z, 1.5, 0.9); if (olas(0.7)) duman(x, z, 2.6, 30); } }
      p += L + ra(1.2, 5.5); } } }
function yanikCadde(B) { const hs = altBol(B, 2, 2, 9);
  for (const c of hs) { halka(c); boyaR(1, c.x0, c.x1, c.z0, c.z1, 0.8); kaldirimEsya(c, 'lamba'); const ic = c.ic, cx = (ic.x0 + ic.x1) / 2, czz = (ic.z0 + ic.z1) / 2;
    if (olas(0.75)) { const ad = sec(['Harabe_Apt_2', 'Tugla_Bina_1', 'Harabe_Apt_3']), m = model(ad); if (m) bina(ad, olas(0.5) ? ic.x0 + Math.max(m.boy.x, m.boy.z) / 2 + 1.5 : ic.x1 - Math.max(m.boy.x, m.boy.z) / 2 - 1.5, olas(0.5) ? ic.z0 + Math.min(m.boy.x, m.boy.z) / 2 + 1.5 : ic.z1 - Math.min(m.boy.x, m.boy.z) / 2 - 1.5, true, { renk: sec([0xbdb7ae, 0x9a9288, 0xd2ccc2]) }); }
    for (const l of parseller(c, 13, 15)) { if (olas(0.2)) { if (!(olas(0.6) && harabe(l))) moloz(...nokta(l, 6), 1.1); continue; } const dk = olas(0.6); ev(l, { style: dk ? 'dukkan' : 'apartman', kat: dk ? 1 : 2, hasar: ra(0.6, 0.92), bosluk: 0.6 }); }
    moloz(cx, czz, 1.2); serp(['PH_Eski_Lastik', 'PH_Pasli_Jant', ...K('Esya', /Varil/)], 8, cx, czz, 14); }
  const ax = (B.x0 + B.x1) / 2, az = (B.z0 + B.z1) / 2; for (const y of YOL) if (y.t === 'ara' && y.x0 >= B.x0 - 1 && y.x1 <= B.x1 + 1 && y.z0 >= B.z0 - 1 && y.z1 <= B.z1 + 1) { if (y.x1 - y.x0 < 12) kuyruk(true, (y.x0 + y.x1) / 2, y.z0 + 4, y.z1 - 4, [-2.1, 2.1], 0.7); else kuyruk(false, (y.z0 + y.z1) / 2, y.x0 + 4, y.x1 - 4, [-2.1, 2.1], 0.7); }
  kuyruk(false, ANA_Z[4], B.x0 - 6, 396, [-6.4, -2.4, 2.4, 6.4], 0.72); kuyruk(true, ANA_X[2], B.z0 - 4, B.z1 + 4, [-8.4, -3.6, 3.6, 8.4], 0.62); kuyruk(false, ANA_Z[5], B.x0, B.x1, [-3.4, 3.4], 0.5); kuyruk(true, ANA_X[3], B.z0, B.z1, [-3.4, 3.4], 0.5);
  for (let i = 0; i < 5; i++) { const x = ra(B.x0, 390), z = ANA_Z[4] + ra(-6, 6); ates(x, z, 1.7, 0.7); duman(x, z, 3.2, 38); } void ax; void az; }
function askeriUs(B) { const c = halka({ ...B, dis: [true, true, true, true] }), x0 = c.ic.x0 + 5, x1 = c.ic.x1 - 5, z0 = c.ic.z0 + 5, z1 = c.ic.z1 - 5, cx = (x0 + x1) / 2, czz = (z0 + z1) / 2, I = (fx, fz) => [x0 + (x1 - x0) * fx, z0 + (z1 - z0) * fz]; kaldirimEsya(c, 'direk'); boyaR(0, x0, x1, z0, z1, 0.85);
  cevreDuvar(x0, x1, z0, z1, 3, [{ k: 'E', t: 0.5, g: 9 }, { k: 'S', t: 0.5, g: 9 }]);
  const ks = 'Kum_Torbasi_Siper_1', hes = K('Askeri', /Hesco/);
  for (const [gx, gz, dik] of [[x1, czz, true], [cx, z1, false]]) { // kapılar: bariyer, kum torbası, nöbetçi kulübesi
    for (const k of [-1, 1]) { koyA(sec(['PH_Beton_Bariyer_1', 'PH_Beton_Bariyer_2']), dik ? gx + 4 + k * 0.5 : gx + k * 2.6, dik ? gz + k * 2.6 : gz + 4 + k * 0.5, dik ? Math.PI / 2 : 0, {}); koyA(ks, dik ? gx - 5 : gx + k * 8.5, dik ? gz + k * 8.5 : gz - 5, dik ? Math.PI / 2 : 0, {}); if (hes.length) koyA(sec(hes), dik ? gx - 2 : gx + k * 6.2, dik ? gz + k * 6.2 : gz - 2, 0, {}); }
    { const td = model('OGA_T_Duvar'); if (td) for (const k of [-1, 1]) for (let i = 0; i < 3; i++) koyA('OGA_T_Duvar', dik ? gx - 9 - (k > 0 ? 5 : 0) : gx + k * (2.2 + i * 1.42), dik ? gz + k * (2.2 + i * 1.42) : gz - 9 - (k > 0 ? 5 : 0), (dik === (td.boy.x >= td.boy.z) ? Math.PI / 2 : 0), { pay: -0.05 }); }
    const l = dik ? { f: 'W', w: 11, d: 11, sx: gx - 11.5, sz: gz - 16 } : { f: 'N', w: 11, d: 11, sx: gx + 16, sz: gz - 11.5 }; ev(l, { style: 'dukkan', kat: 1, hasar: 0.25, wMax: 9, dMax: 9 }); }
  bina('Depo_Tripo_1', ...I(0.2, 0.2), true, { renk: 0xb8b89a }); bina('Depo_Tripo_1', ...I(0.47, 0.2), true, { renk: 0xa8a888 }); koyA('Su_Kulesi_1', ...I(0.08, 0.86), 0.4, { pay: 1 });
  for (let i = 0; i < 8; i++) cadir(x0 + (x1 - x0) * (0.66 + (i % 4) * 0.085), z0 + (z1 - z0) * (0.12 + Math.floor(i / 4) * 0.13), 0);
  const [px, pz] = I(0.78, 0.7); YANIK.push([px, pz, 12, 1, 1]); ayir(px - 12, px + 12, pz - 12, pz + 12); koy('Helikopter', px, pz, 0.6, {});
  cit(px - 15, pz - 15, px + 15, pz - 15); cit(px - 15, pz + 15, px + 15, pz + 15); cit(px - 15, pz - 15, px - 15, pz - 3); cit(px - 15, pz + 3, px - 15, pz + 15); cit(px + 15, pz - 15, px + 15, pz + 15);
  { const [a0, b0] = I(0.04, 0.56), [a1] = I(0.44, 0.56); cit(a0, b0, a1, b0, 0.06, 'OGA_Beton_Cit_PO2'); }
  koyA('Tank_Enkaz_1', ...I(0.2, 0.62), 1.2, {}); koyA('Tank_Enkaz_1', ...I(0.33, 0.7), 2.6, { renk: 0x9a9080, s: 1.04 }); ARAC_YER.push(['ZirhliArac', ...I(0.2, 0.84), 0], ['Toros', ...I(0.33, 0.86), 0]);
  for (let i = 0; i < 9; i++) { const [sx, sz] = I(ra(0.08, 0.92), ra(0.36, 0.5)); serp(K('Esya', /Sandik|Cephane|Varil|Bidon|Kasa|Tup/), 4 + ri(4), sx, sz, 2.5, { yolYok: false }); }
  for (const ad of K('Esya', /Jenerator|Kompresor|Projektor|Isildak|Merdiven/)) { koyA(ad, ...I(ra(0.1, 0.9), ra(0.3, 0.9)), R() * 6.28, {}); if (/Projektor|Isildak/.test(ad)) for (const [fx, fz] of [[0.55, 0.55], [0.9, 0.9], [0.05, 0.4]]) koyA(ad, ...I(fx, fz), R() * 6.28, {}); }
  for (const [fx, fz] of [[0.04, 0.05], [0.96, 0.05], [0.96, 0.95], [0.5, 0.94]]) { const [sx, sz] = I(fx, fz); koyA(ks, sx, sz + (fz < 0.5 ? 3 : -3), 0, {}); koyA(ks, sx + (fx < 0.5 ? 3 : -3), sz, Math.PI / 2, {}); }
  for (let i = 0; i < hes.length * 4; i++) koyA(sec(hes), x0 + 3 + i * 1.5, z0 + (z1 - z0) * 0.56, 0, {});
  moloz(...I(0.6, 0.85), 0.8); for (let i = 0; i < 6; i++) agac(...I(ra(0.03, 0.97), ra(0.03, 0.97)), { kuru: olas(0.4), s0: 0.7, s1: 1 }); }
function sinirDuvari() { // haritanın sınırı: beton panel duvar (çevre yolunun hemen dışında), aralarda ayaklar
  const X = D.HALF - 0.4, Z = HALFZ - 0.4, P = 23, H = 4.4, tel = 0.7; const cek = (yat, s, L) => { for (let a = -L; a < L - 0.1; a += P) { const b = Math.min(L, a + P), k = (m, y0, y1, e) => yat ? kutuG(m, a, b, y0, y1, s - e, s + e) : kutuG(m, s - e, s + e, y0, y1, a, b); k('beton', 0, H, 0.2); k('acik', H, H + 0.22, 0.32); k('metal', H + tel, H + tel + 0.05, 0.03); if (yat) kutuG('acik', a - 0.4, a + 0.4, 0, H + 0.6, s - 0.45, s + 0.45); else kutuG('acik', s - 0.45, s + 0.45, 0, H + 0.6, a - 0.4, a + 0.4); } };
  cek(true, -Z, X); cek(true, Z, X); cek(false, -X, Z); cek(false, X, Z); }

// ------------------------------------------------------------------ kurulum
// yağmurdan kalma su birikintileri: parlak, koyu, kenarı düzensiz (tek çizim)
const SU = [];
function birikintiler() { const y = YOL.filter(q => q.t !== 'otopark'); for (let i = 0; i < 210; i++) { const q = sec(y), x = ra(q.x0 + 1, q.x1 - 1), z = ra(q.z0 + 1, q.z1 - 1); SU.push([x, z, ra(0.9, 3.2), R() * 6.28, ra(0.55, 1)]); } }
function suKur() { if (!SU.length) return; const dT = tuval('', 128, (g, n) => { g.clearRect(0, 0, n, n); for (let i = 0; i < 9; i++) { const a = i * 0.9, r = n * 0.17, x = n / 2 + Math.cos(a) * n * 0.17, y = n / 2 + Math.sin(a * 1.3) * n * 0.15, gr = g.createRadialGradient(x, y, r * 0.5, x, y, r * 1.35); gr.addColorStop(0, 'rgba(255,255,255,1)'); gr.addColorStop(1, 'rgba(255,255,255,0)'); g.fillStyle = gr; g.fillRect(0, 0, n, n); } });
  const pg = new THREE.PlaneGeometry(2, 2); pg.rotateX(-Math.PI / 2); const im = new THREE.InstancedMesh(pg, new THREE.MeshStandardMaterial({ map: dT, color: 0x39424a, roughness: 0.06, metalness: 0.55, transparent: true, opacity: 0.82, depthWrite: false, envMapIntensity: 1.6, polygonOffset: true, polygonOffsetFactor: -5, polygonOffsetUnits: -5 }), SU.length), m4 = new THREE.Matrix4(), q = new THREE.Quaternion(), yy = new V3(0, 1, 0);
  SU.forEach(([x, z, r, a, e], i) => im.setMatrixAt(i, m4.compose(new V3(x, 0.045, z), q.setFromAxisAngle(yy, a), new V3(r, 1, r * e)))); im.renderOrder = 3; im.frustumCulled = false; D.grup.add(im); }
export function kur(d) {
  D = d; R = tohumla(TOHUM); mesKur();
  kitleriTara(); levhaKur(); anaYollar();
  const BL = bolgelerKur({ ra, ri, sec, olas, K, koy, koyA, kutuG, yapiG, ayir, moloz, agac, cim, cali, serp, ates, duman, yanik, boyaR, boyaD, halka, altBol, kaldirimEsya, cevreDuvar, cadir, cit, parseller, ev, bina, mahalleParsel, nokta, model, SOLUK, ARABA_R, YOL, CIZGI, PARKLAR, OZEL, EVLER, ANA_X, ANA_Z, GEN_X, D: () => D });
  BL.demiryolu(); BL.viyaduk(); if (!D.duvarsiz) sinirDuvari();
  for (const j of [2, 3, 4, 5, 1, 0, 6, 7]) for (let i = 0; i < NX - 1; i++) { const B = { x0: ANA_X[i] + GEN_X[i] / 2, x1: ANA_X[i + 1] - GEN_X[i + 1] / 2, z0: j === 6 ? RAY_Z[1] + 2 : ANA_Z[j] + GEN_Z[j] / 2, z1: ANA_Z[j + 1] - GEN_Z[j + 1] / 2, tip: PLAN[j][i], i, j }, t = B.tip;
    if (KARMA[t]) BL.karma(B, KARMA[t]); else if (t === 'orman' || t === 'yanikorman') BL.orman(B, t === 'yanikorman'); else if (t === 'stadyum') BL.stadyum(B); else if (t === 'gar') BL.gar(B); else if (t === 'merkez') merkez(B, i === 1 && j === 4); else if (t === 'apartman') apartman(B); else if (t === 'mahalle') mahalle(B); else if (t === 'sanayi') sanayi(B, j); else if (t === 'park') park(B); else if (t === 'yanik') yanikCadde(B); else if (t === 'us') askeriUs(B);
    else if (j === 4) mahalle(B, (x, z) => { const [dd] = izUzak(x, z); return dd < 24 ? 1 : dd < 60 ? 0.5 : 0.2; }); else ucakAlani(B); }
  { const L = ucakIzi(), dx = L.x1 - L.x0, dz = L.z1 - L.z0; for (let t = 0.05; t < 0.5; t += 0.04) { const x = L.x0 + dx * t, z = L.z0 + dz * t; yanik(x + ra(-3, 3), z + ra(-3, 3), ra(10, 16), 0.8); boyaD(2, x, z, 14, 0.9); if (olas(0.3)) ates(x + ra(-8, 8), z + ra(-8, 8), 1.3, 0.3); } duman(L.x0 + dx * 0.2, L.z0 + dz * 0.2, 3.5, 40); duman(L.x0 + dx * 0.38, L.z0 + dz * 0.38, 3, 36); }
  for (const [bx, bz, yat, i] of [[ANA_X[2], -128, false, 2], [ANA_X[2], 95, false, 2], [ANA_X[1], -120, false, 1], [-95, ANA_Z[4], true, 4], [120, ANA_Z[4], true, 4], [ANA_X[3], 300, false, 3], [-300, ANA_Z[3], true, 3], [310, ANA_Z[5], true, 5], [ANA_X[1], -740, false, 1], [120, ANA_Z[1], true, 1], [ANA_X[3], 560, false, 3], [-90, ANA_Z[7], true, 7]]) barikat(bx, bz, yat, (yat ? GEN_Z : GEN_X)[i]);
  for (const f of SONRA) f(); SONRA.length = 0;
  levhalar(); birikintiler();
  // sürülebilir araç noktaları (yolların kenarı)
  ARAC_YER.push(['ZirhliArac', ANA_X[1] + 4, 60, 0], ['HiperAraba', ANA_X[3] - 4, -150, Math.PI], ['Motosiklet', -110, ANA_Z[3] + 4, Math.PI / 2], ['ZirhliArac', -100, ANA_Z[5] - 4, Math.PI / 2], ['ZirhliArac', 300, ANA_Z[3] + 4, Math.PI / 2], ['Toros', -300, ANA_Z[5] + 4, Math.PI / 2], ['ZirhliArac', -110, ANA_Z[1] + 4, Math.PI / 2], ['HiperAraba', ANA_X[1] + 4, -520, 0], ['ZirhliArac', ANA_X[3] - 4, -770, 0], ['ZirhliArac', ANA_X[1] - 4, 540, 0], ['Motosiklet', 120, ANA_Z[7] - 4, Math.PI / 2], ['ZirhliArac', ANA_X[3] + 4, 780, 0], ['ZirhliArac', ANA_X[4] - 4, 120, 0], ['ZirhliArac', ANA_X[0] + 4, 120, Math.PI],
    // sivil araçlar: yol kenarında, evlerin önünde (modeli yüklü değilse oyun atlar)
    ['Toros', ANA_X[1] + 5, -60, 0], ['Taksi', ANA_X[2] + 8.5, 130, Math.PI], ['Motosiklet', ANA_X[1] - 5, 250, 0], ['HiperAraba', -320, ANA_Z[5] + 5, Math.PI / 2], ['Taksi', 90, ANA_Z[4] + 7, Math.PI / 2], ['Motosiklet', 60, ANA_Z[3] - 5, Math.PI / 2], ['Toros', ANA_X[3] + 5, 480, Math.PI], ['Taksi', -60, ANA_Z[7] + 5, Math.PI / 2], ['Motosiklet', ANA_X[2] - 8.5, 760, 0], ['HiperAraba', -290, ANA_Z[1] - 5, Math.PI / 2], ['Taksi', ANA_X[1] + 5, -700, 0], ['Motosiklet', 300, ANA_Z[1] + 5, Math.PI / 2], ['Toros', ANA_X[2] - 8.5, -460, 0], ['Motosiklet', ANA_X[0] + 5, 600, 0], ['Taksi', ANA_X[3] - 5, -330, 0], ['Motosiklet', -90, ANA_Z[8] - 5, Math.PI / 2]);
  D.ekYer?.({ model, koy }); // büyük haritada şehrin çevresindeki enkaz ve yıkıntılar
  const evler = D.evleriBitir(); // birleştirilmiş ev ağları; mobilyalar D.mobilya listesinde
  mobilyaKoy(); zeminKur(); yolKur(); suKur(); yapiKur(); parcalariKur(evler); efektKur(); lambaKur();
  for (const [ad, a] of YER) SAYIM[ad] = a.length;
  let iz = 0; for (const [ad, a] of YER) for (const it of a) iz = (iz * 31 + Math.round(it[0] * 100) * 7 + Math.round(it[2] * 100) * 13 + Math.round(it[3] * 1000) + ad.length) | 0; for (const e of EVLER) iz = (iz * 31 + Math.round(e.x * 100) + Math.round(e.z * 100) * 3 + e.w * 5 + e.d * 7 + e.floors) | 0;
  guncelle(0, { position: new V3(0, 0, 0), far: 420 }, 0, 1);
  return { iz, ev: EVLER.length, parca: parcalar.size, ornek: [...YER.values()].reduce((s, a) => s + a.length, 0), model: YER.size, ates: ATES.length, duman: DUMAN.length, lamba: D.lamps.length };
}
const MOB = { masa: ['PH_Yemek_Masasi_1'], yatak: ['PH_Yatak_1', 'PH_Yatak_2'], kanepe: ['PH_Kanepe_1', 'PH_Kanepe_1', 'PH_Koltuk_1'], dolap: ['PH_Dolap_1', 'PH_Kitaplik_1', 'PH_Komodin_1'], raf: ['PH_Metal_Raf_1'], tezgah: ['PH_Ofis_Masasi_1'] };
function mobilyaKoy() { if (!D.mobilya) return; for (const f of D.mobilya) { const sn = MOB[f.kind]; if (!sn) continue; const ad = sn[f.n % sn.length], m = model(ad); if (!m) continue;
    const uzunX = m.boy.x >= m.boy.z, s = clamp(Math.min(1, f.uzun / Math.max(m.boy.x, m.boy.z), f.kisa / Math.min(m.boy.x, m.boy.z) * 1.06), 0.7, 1);
    koy(ad, f.x, f.z, f.arka + (uzunX ? 0 : Math.PI / 2), { y: f.y, s, col: false, renk: SOLUK[f.n % 3] });
    if (f.kind === 'masa' && f.n % 3) { const c = Math.cos(f.arka), sn2 = Math.sin(f.arka), sa = ['PH_Sandalye_1', 'PH_Sandalye_2'][f.n % 2]; koy(sa, f.x + sn2 * (f.kisa / 2 + 0.25), f.z + c * (f.kisa / 2 + 0.25), f.arka + Math.PI + (f.n % 5 - 2) * 0.15, { y: f.y, col: false, ex: f.n % 7 === 0 ? 1.45 : 0 }); } } }

// ------------------------------------------------------------------ zemin, yol, kaldırım, yapı ağları
function gurultu(g, n, taban, v, adet) { g.fillStyle = taban; g.fillRect(0, 0, n, n); for (let i = 0; i < adet; i++) { const c = Math.random() * v - v / 2, s = Math.random() * 3 + 1; g.fillStyle = `rgba(${c > 0 ? 255 : 0},${c > 0 ? 255 : 0},${c > 0 ? 255 : 0},${Math.abs(c) / 255})`; g.fillRect(Math.random() * n, Math.random() * n, s, s); } }
function zeminKur() { const G = D.duvarsiz ? 836 : D.WORLD + 400, GZ = D.duvarsiz ? 1812 : 2 * HALFZ + 400, N = 512, NY = Math.round(N * GZ / G), c = document.createElement('canvas'); c.width = N; c.height = NY; const g = c.getContext('2d'), kS = N / G, X = v => (v + G / 2) * kS, Z = v => (v + GZ / 2) * NY / GZ;
  g.fillStyle = '#000'; g.fillRect(0, 0, N, NY); g.globalCompositeOperation = 'lighter'; const RNK = ['255,0,0', '0,255,0', '0,0,255'];
  const rr = tohumla(77); for (let i = 0; i < 860; i++) { g.fillStyle = `rgba(255,0,0,${0.1 + rr() * 0.3})`; g.beginPath(); g.arc(rr() * N, rr() * NY, 2 + rr() * 9, 0, 7); g.fill(); }
  for (const b of BOYA) { if (b[6]) { g.fillStyle = `rgba(${RNK[b[0]]},${b[5]})`; g.fillRect(X(b[1]), Z(b[3]), (b[2] - b[1]) * kS, (b[4] - b[3]) * kS); } else { const x = X(b[1]), z = Z(b[2]), r = Math.max(1.2, b[3] * kS), gr = g.createRadialGradient(x, z, r * 0.35, x, z, r); gr.addColorStop(0, `rgba(${RNK[b[0]]},${b[4]})`); gr.addColorStop(1, `rgba(${RNK[b[0]]},0)`); g.fillStyle = gr; g.fillRect(x - r, z - r, r * 2, r * 2); } }
  const splat = new THREE.CanvasTexture(c); splat.colorSpace = THREE.NoColorSpace; splat.flipY = false; splat.minFilter = THREE.LinearFilter; splat.generateMipmaps = false;
  const rep = G / 6, repZ = GZ / 6, cimT = tuval('zemin_cim', 512, (g2, n, f) => { if (!f) { gurultu(g2, n, '#58663f', 60, 9000); } }, rep); cimT.repeat.set(rep, repZ);
  const T = (ad, renk) => tuval(ad, 512, (g2, n, f) => { if (!f) gurultu(g2, n, renk, 50, 8000); }); const t1 = T('zemin_toprak', '#7a6a52'), t2 = T('kaldirim', '#8a8780'), t3 = T('yanik', '#2a2622');
  const mat = new THREE.MeshStandardMaterial({ map: cimT, roughness: 0.96, metalness: 0 });
  mat.onBeforeCompile = sh => { Object.assign(sh.uniforms, { uSplat: { value: splat }, uT1: { value: t1 }, uT2: { value: t2 }, uT3: { value: t3 }, uRep: { value: new THREE.Vector2(rep, repZ) } });
    sh.fragmentShader = 'uniform sampler2D uSplat,uT1,uT2,uT3;uniform vec2 uRep;\n' + sh.fragmentShader.replace('#include <map_fragment>', `
  vec2 su = vMapUv / uRep; vec4 sp = texture2D(uSplat, vec2(su.x, 1. - su.y));
  vec3 zc = texture2D(map, vMapUv).rgb, z1 = texture2D(uT1, vMapUv * 0.83).rgb, z2 = texture2D(uT2, vMapUv * 4.0).rgb, z3 = texture2D(uT3, vMapUv * 0.71).rgb;
  float mk = texture2D(uT1, su * vec2(5.3, 11.)).g; zc = mix(zc, z1, clamp(sp.r * (0.7 + mk), 0., 1.)); zc = mix(zc, z2, sp.g); zc = mix(zc, z3 * 1.5, clamp(sp.b * (0.6 + mk * 0.5), 0., 0.82));
  zc *= 0.84 + 0.34 * mk; diffuseColor.rgb *= zc;`); };
  mat.userData.uni = { a: { value: splat }, b: { value: t1 }, c: { value: t2 }, d: { value: t3 } };
  const yer = new THREE.Mesh(new THREE.PlaneGeometry(G, GZ, 28, 48), mat); yer.rotation.x = -Math.PI / 2; yer.receiveShadow = true; D.grup.add(yer);
  // yanık / çukur izleri (tek doku, örneklenmiş)
  if (YANIK.length) { const dT = tuval('', 128, (g2, n) => { const gr = g2.createRadialGradient(n / 2, n / 2, n * 0.06, n / 2, n / 2, n / 2); gr.addColorStop(0, 'rgba(10,9,8,.78)'); gr.addColorStop(0.55, 'rgba(14,12,10,.42)'); gr.addColorStop(1, 'rgba(12,10,8,0)'); g2.fillStyle = gr; g2.fillRect(0, 0, n, n); });
    const pg = new THREE.PlaneGeometry(2, 2); pg.rotateX(-Math.PI / 2); const im = new THREE.InstancedMesh(pg, new THREE.MeshBasicMaterial({ map: dT, transparent: true, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -3, polygonOffsetUnits: -3 }), YANIK.length), m4 = new THREE.Matrix4(), q = new THREE.Quaternion(), yy = new V3(0, 1, 0), col = new THREE.Color();
    YANIK.forEach(([x, z, r, a, pist], i) => { m4.compose(new V3(x, 0.05 + (i % 7) * 0.002, z), q.setFromAxisAngle(yy, i * 1.7), new V3(r, 1, r)); im.setMatrixAt(i, m4); im.setColorAt(i, col.setScalar(pist ? 0.55 : 1)); }); im.renderOrder = 2; im.frustumCulled = false; D.grup.add(im); } }
function dortgenler(list, y, uvOlcek, renkli) { const pos = [], uv = [], idx = [], col = []; let n = 0;
  const bol = []; for (const r of list) { const nx = Math.max(1, Math.ceil((r[1] - r[0]) / 40)), nz = Math.max(1, Math.ceil((r[3] - r[2]) / 40)), a = (r[1] - r[0]) / nx, b = (r[3] - r[2]) / nz; for (let i = 0; i < nx; i++) for (let j = 0; j < nz; j++) bol.push([r[0] + a * i, r[0] + a * (i + 1), r[2] + b * j, r[2] + b * (j + 1), r[4]]); } // uzun dörtgenler derinlik hatası yapmasın diye bölünür
  for (const r of bol) { const [x0, x1, z0, z1] = r; pos.push(x0, y, z0, x1, y, z0, x1, y, z1, x0, y, z1); uv.push(x0 / uvOlcek, z0 / uvOlcek, x1 / uvOlcek, z0 / uvOlcek, x1 / uvOlcek, z1 / uvOlcek, x0 / uvOlcek, z1 / uvOlcek); idx.push(n, n + 2, n + 1, n, n + 3, n + 2); n += 4;
    if (renkli) { const c = r[4] ? [0.86, 0.7, 0.26] : [0.88, 0.86, 0.8]; for (let k = 0; k < 4; k++) col.push(...c); } }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(uv, 2)); if (renkli) g.setAttribute('color', new THREE.Float32BufferAttribute(col, 3)); g.setIndex(idx); g.computeVertexNormals(); return g; }
function yolKur() { const yolT = tuval('yol', 512, (g, n, f) => { if (!f) gurultu(g, n, '#8d8b94', 40, 7000); g.strokeStyle = 'rgba(48,46,52,.42)'; g.lineWidth = 1.1; for (let i = 0; i < 9; i++) { g.beginPath(); let x = Math.random() * n, y = Math.random() * n; g.moveTo(x, y); for (let k = 0; k < 7; k++) { x += (Math.random() - 0.5) * 60; y += (Math.random() - 0.5) * 60; g.lineTo(x, y); } g.stroke(); } for (let i = 0; i < 5; i++) { const x = Math.random() * n, y = Math.random() * n, r = 20 + Math.random() * 50, gr = g.createRadialGradient(x, y, 0, x, y, r); gr.addColorStop(0, 'rgba(58,56,62,.2)'); gr.addColorStop(1, 'rgba(58,56,62,0)'); g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2); } });
  const ofs = { polygonOffset: true, polygonOffsetFactor: -1, polygonOffsetUnits: -1 };
  const ana = YOL.filter(y => y.t !== 'ara' && y.t !== 'otopark').map(y => [y.x0, y.x1, y.z0, y.z1]), ara = YOL.filter(y => y.t === 'ara' || y.t === 'otopark').map(y => [y.x0, y.x1, y.z0, y.z1]);
  const ym = new THREE.MeshStandardMaterial({ map: yolT, normalMap: normalDoku('yol'), roughness: 0.82, metalness: 0.02, ...ofs }), yg = mergeGeometries([dortgenler(ara, 0.02, 9), dortgenler(ana, 0.026, 9)], false), ymesh = new THREE.Mesh(yg, ym); ymesh.receiveShadow = true; D.grup.add(ymesh);
  const cm = new THREE.MeshLambertMaterial({ vertexColors: true, transparent: true, opacity: 0.82, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -4, polygonOffsetUnits: -4 }), cmesh = new THREE.Mesh(dortgenler(CIZGI, 0.04, 1, true), cm); cmesh.renderOrder = 1; D.grup.add(cmesh);
  const kt = tuval('kaldirim', 256, (g, n, f) => { if (!f) { gurultu(g, n, '#a8a59f', 50, 2000); g.strokeStyle = 'rgba(40,40,40,.5)'; for (let i = 0; i <= n; i += 64) { g.strokeRect(i, 0, 0.5, n); g.strokeRect(0, i, n, 0.5); } } });
  const kg = []; for (const [x0, x1, z0, z1] of KALD) { if (x1 - x0 < 0.05 || z1 - z0 < 0.05) continue; D.pushFloor({ x0, x1, z0, z1, y: 0.09 }); const b = new THREE.BoxGeometry(x1 - x0, 0.09, z1 - z0); b.translate((x0 + x1) / 2, 0.045, (z0 + z1) / 2); const P = b.attributes.position, U = b.attributes.uv; for (let i = 0; i < P.count; i++) U.setXY(i, P.getX(i) / 2.4, P.getZ(i) / 2.4); kg.push(b); }
  if (kg.length) { const km = new THREE.Mesh(mergeGeometries(kg, false), new THREE.MeshStandardMaterial({ map: kt, roughness: 0.92, ...ofs })); km.receiveShadow = true; D.grup.add(km); for (const b of kg) b.dispose(); } }
function yapiKur(ekM) { const M = { ...ekM, beton: () => new THREE.MeshStandardMaterial({ map: tuval('beton', 256, (g, n, f) => { if (!f) gurultu(g, n, '#8d8a84', 44, 6000); g.fillStyle = 'rgba(30,26,22,.25)'; for (let i = 0; i < 10; i++) g.fillRect(Math.random() * n, 0, 2 + Math.random() * 6, n * Math.random()); }), normalMap: normalDoku('beton'), roughness: 0.93 }),
    tugla: () => new THREE.MeshStandardMaterial({ map: tuval('tugla', 256, (g, n, f) => { if (!f) { gurultu(g, n, '#8b5a43', 40, 3000); g.fillStyle = 'rgba(215,195,170,.5)'; for (let y = 0; y < n; y += 16) g.fillRect(0, y, n, 2); } }), normalMap: normalDoku('tugla'), roughness: 0.9 }),
    toprak: () => new THREE.MeshStandardMaterial({ map: tuval('zemin_toprak', 256, (g, n, f) => { if (!f) gurultu(g, n, '#7a6a52', 50, 6000); }), roughness: 1 }), cakil: () => new THREE.MeshStandardMaterial({ map: tuval('moloz', 256, (g, n, f) => { if (!f) gurultu(g, n, '#77726a', 70, 7000); }), roughness: 1 }), cim: () => new THREE.MeshStandardMaterial({ map: tuval('zemin_cim', 256, (g, n, f) => { if (!f) gurultu(g, n, '#58663f', 60, 6000); }), roughness: 1, color: 0xb8d8a0, polygonOffset: true, polygonOffsetFactor: -1, polygonOffsetUnits: -1 }),
    asfalt: () => new THREE.MeshStandardMaterial({ map: tuval('yol', 256, (g, n, f) => { if (!f) gurultu(g, n, '#8d8b94', 40, 6000); }), roughness: 0.85 }), metal: () => new THREE.MeshStandardMaterial({ map: tuval('metal_pas', 256, (g, n, f) => { if (!f) gurultu(g, n, '#6e6a64', 50, 5000); }), roughness: 0.6, metalness: 0.2, color: 0xffffff, emissive: 0x1a1612 }), ahsap: () => new THREE.MeshStandardMaterial({ map: tuval('ahsap_zemin', 256, (g, n, f) => { if (!f) gurultu(g, n, '#6d5638', 40, 4000); }), roughness: 0.85 }),
    acik: () => new THREE.MeshStandardMaterial({ map: tuval('beton', 256, (g, n, f) => { if (!f) gurultu(g, n, '#9a968e', 44, 6000); }), roughness: 0.93, emissive: 0x4a463e }),
    ...Object.fromEntries([['kirmizi', 0x9a4a3c], ['beyaz', 0xf0ece2], ['mavi', 0x56789a]].map(([k, r]) => [k, () => new THREE.MeshStandardMaterial({ map: tuval('', 128, (g, n) => { gurultu(g, n, '#d8d4cc', 34, 2600); for (let i = 0; i < 14; i++) { g.fillStyle = `rgba(70,50,34,${0.08 + Math.random() * 0.16})`; g.fillRect(Math.random() * n, Math.random() * n * 0.6, 1 + Math.random() * 5, n * 0.5 * Math.random()); } }), color: r, roughness: 0.75, emissive: new THREE.Color(r).multiplyScalar(0.14), side: THREE.DoubleSide })])),
    tas: () => new THREE.MeshStandardMaterial({ map: tuval('beton', 256, (g, n, f) => { if (!f) gurultu(g, n, '#a39d90', 40, 5000); boya(g, n, '#d8cdb8', 0.5); }), roughness: 0.85 }),
    cadir: () => new THREE.MeshStandardMaterial({ map: tuval('', 128, (g, n) => { gurultu(g, n, '#5d6245', 36, 2600); g.fillStyle = 'rgba(30,34,20,.25)'; for (let x = 0; x < n; x += 4) g.fillRect(x, 0, 1, n); for (let i = 0; i < 6; i++) { g.fillStyle = 'rgba(40,36,24,.18)'; g.beginPath(); g.ellipse(Math.random() * n, Math.random() * n, 26, 12, Math.random() * 3, 0, 7); g.fill(); } }), roughness: 1, side: THREE.DoubleSide }) };
  const DLM = 240, mat = {}; const dilim = new Map(); for (const [k, list] of YAPI) for (const g of list) { g.computeBoundingBox(); const a = k + '|' + Math.floor((g.boundingBox.min.z + g.boundingBox.max.z) / 2 / DLM) + '|' + (g.boundingBox.max.x - g.boundingBox.min.x > 250 ? 'u' : Math.floor((g.boundingBox.min.x + g.boundingBox.max.x) / 2 / DLM)); let q = dilim.get(a); if (!q) dilim.set(a, q = []); q.push(g); }
  for (const [ka, list] of dilim) { const k = ka.split('|')[0], hazir = list.map(g => { const q = g.index ? g.toNonIndexed() : g; for (const n of Object.keys(q.attributes)) if (!['position', 'normal', 'uv'].includes(n)) q.deleteAttribute(n); if (!q.attributes.normal) q.computeVertexNormals(); return q; });
    const me = new THREE.Mesh(mergeGeometries(hazir, false), mat[k] ??= (M[k] || M.beton)()); me.castShadow = me.receiveShadow = true; D.grup.add(me); } }

// ------------------------------------------------------------------ örneklenmiş çizim parçaları
// İki ızgara: iri (115 m) ve ince (57,5 m). Her parçada [nesne, en az, en çok, gölge] kayıtları; görünürlük parça uzaklığına göre.
const PF = 57.5;
function parcaAl(x, z, B) { const i = Math.floor((x + D.HALF) / B), j = Math.floor((z + D.HALF) / B), k = B + ':' + i + ':' + j; let p = parcalar.get(k); if (!p) parcalar.set(k, p = { x0: i * B - D.HALF, z0: j * B - D.HALF, B, L: [] }); return p; }
function ekle(p, o, a, b, golge) { o.visible = false; o.castShadow = false; D.grup.add(o); const k = { o, a, b, g: golge }; p.L.push(k); return k; }
// Yakın parçada her örnek kendi uzaklığına göre çizilir: parçanın bir ucundaki araç enkazı yakında diye öteki uçtaki on tanesi de tam ayrıntıyla çizilmez. Sınırlar parçalarla aynıdır (MES.Y, MES.O).
function bolukYap(m, O, a) { const r = Math.hypot(m.boy.x, m.boy.z) / 2; return { O, X: a.map(it => [it[0], it[2], r * Math.max(it[4], 1)]), T: m.sev.map(s => (s.geo.index ? s.geo.index.count : s.geo.attributes.position.count) / 3), s: new Uint8Array(a.length).fill(9), E: null }; }
function bolukSil(b) { if (!b.E) return; for (const e of b.E) if (e) { D.grup.remove(e); e.dispose(); } b.E = null; b.s.fill(9); }
const _b4 = new THREE.Matrix4(), _bc = new THREE.Color();
function boluk(p, b, cx, cz, cy, YAK, d) { const n = b.X.length, q = d / YAK >= MES.O ? 2 : d / YAK >= MES.Y ? 1 : 0; let fark = 0, kaz = 0; const S = b.y ||= new Uint8Array(n); for (let i = 0; i < n; i++) { const [x, z, r] = b.X[i], u = Math.max(0, Math.hypot(x - cx, z - cz, cy) - r - (b.s[i] === 9 ? 0 : 1.5)) / YAK, s = Math.max(q, u < MES.Y ? 0 : u < MES.O ? 1 : 2); S[i] = s; kaz += b.T[q] - b.T[s]; if (s !== b.s[i]) fark = 1; }
  if (q === 2 || kaz < 1200) { bolukSil(b); return; }
  if (fark || !b.E) { b.E ||= [null, null, null]; b.s.set(S); for (let s = 0; s < 3; s++) { let k = 0; for (let i = 0; i < n; i++) if (S[i] === s) k++; let e = b.E[s]; if (!k) { if (e) e.visible = false; if (e) e.count = 0; continue; } if (!e) { const o = b.O[s]; e = b.E[s] = new THREE.InstancedMesh(o.geometry, o.material, n); e.receiveShadow = o.receiveShadow; e.userData.ad = o.userData.ad; e.setColorAt(0, _bc.set(1, 1, 1)); D.grup.add(e); e.updateWorldMatrix(false, false); } k = 0; for (let i = 0; i < n; i++) if (S[i] === s) { b.O[0].getMatrixAt(i, _b4); e.setMatrixAt(k, _b4); b.O[0].getColorAt(i, _bc); e.setColorAt(k++, _bc); } e.count = k; e.instanceMatrix.needsUpdate = e.instanceColor.needsUpdate = true; e.computeBoundingSphere(); } }
  for (const o of b.O) o.visible = false; for (const e of b.E) if (e) { e.visible = e.count > 0; e.castShadow = q === 0 && d < MES.G; } }
// ev ağları akıştan gelir: yakındaki parçanın ayrıntılı evleri yüklenir, uzaklaşınca bellekten silinir
export const EV_MES = () => MES.U;
export function evParca(i, j) { return parcaAl(i * PB - D.HALF + 1, j * PB - D.HALF + 1, PB); }
export function evYukle(p, aglar, uzak) { const L = aglar.map(({ o, ic }) => ekle(p, o, 0, ic ? MES.I : MES.U, !ic)); if (uzak) uzak.a = MES.U; lodT = 0; return () => { for (const k of L) { p.L.splice(p.L.indexOf(k), 1); D.grup.remove(k.o); k.o.geometry.dispose(); } if (uzak) uzak.a = 0; lodT = 0; }; }
function parcalariKur(evler) { const m4 = new THREE.Matrix4(), q = new THREE.Quaternion(), e = new THREE.Euler(), p3 = new V3(), s3 = new V3(), col = new THREE.Color();
  for (const ev of evler || []) ev.kayit = ekle(ev.p = evParca(ev.i, ev.j), ev.o, 0, Infinity, false);
  const uzakAgac = new Map();
  // küçük ve çok tekrarlanan türler parça parça değil tek listede: büyük (3 düzeyli) enkazlar ve hazır düzeyi olan sokak lambası
  const tek = (ad, list, m) => { const kit = !m.buyuk && !m.uzak && m.kit !== 'Levha' && turevVar(m.sev[0].geo); if (!(kit ? list.length > 8 : m.buyuk && list.length > 5 && Math.max(m.boy.x, m.boy.y, m.boy.z) < 14)) return false; const n = list.length, M4 = new Float32Array(n * 16), RN = new Float32Array(n * 3), X = [], g0 = m.sev[0].geo, sev = kit ? [m.sev[0], ...(m.boy.y > 3 ? [1, 2] : [1, 3]).map(s => ({ geo: turev(g0, s), mat: m.sev[0].mat }))] : m.sev, r = Math.hypot(m.boy.x, m.boy.z) / 2;
    list.forEach((it, i) => { e.set(it[6], it[3], it[7], 'YXZ'); q.setFromEuler(e); m4.compose(p3.set(it[0], it[1], it[2]), q, s3.set(it[4], it[8], it[4])).multiply(m.M).toArray(M4, i * 16); col.set(it[5]).toArray(RN, i * 3); X.push([it[0], it[2], r * Math.max(it[4], 1), it[1] + m.boy.y / 2]); });
    const L = tekListe(sev, ad, M4, RN, X, kit ? { get Y() { return 20; }, O: 62, get son() { return m.gor === 0 ? MES.K : m.gor === 1 ? MES.E : 1e9; } } : { get Y() { return MES.Y; }, get O() { return MES.O; }, son: 1e9 }, MES.G, m.boy.y > .5 && m.kit !== 'Bitki' && m.kit !== 'Mobilya', m.buyuk ? m : null); for (const o of L.O) { D.grup.add(o); o.updateMatrixWorld(true); } TEK.push(L); return true; };
  for (const [ad, list] of YER) { const m = model(ad); if (tek(ad, list, m)) continue; const B = m.buyuk || m.gor === 0 ? PF : PB, gr = new Map(); for (const it of list) { const p = parcaAl(it[0], it[2], B); let a = gr.get(p); if (!a) gr.set(p, a = []); a.push(it); }
    for (const [p, a] of gr) { const yap = sv => { const im = new THREE.InstancedMesh(sv.geo, sv.mat, a.length); im.receiveShadow = m.kit !== 'Agac'; im.userData.ad = ad; return im; }, ilk = yap(m.sev[0]);
      a.forEach((it, i) => { e.set(it[6], it[3], it[7], 'YXZ'); q.setFromEuler(e); m4.compose(p3.set(it[0], it[1], it[2]), q, s3.set(it[4], it[8], it[4])).multiply(m.M); ilk.setMatrixAt(i, m4); ilk.setColorAt(i, col.set(it[5])); });
      ilk.instanceMatrix.needsUpdate = true; ilk.instanceColor.needsUpdate = true; ilk.computeBoundingSphere();
      const pay = sv => { const im = yap(sv); im.instanceMatrix = ilk.instanceMatrix; im.instanceColor = ilk.instanceColor; if (sv.geo === m.sev[0].geo) im.boundingSphere = ilk.boundingSphere; else im.computeBoundingSphere(); return im; };
      const golge = m.boy.y > 0.5 && m.kit !== 'Bitki' && m.kit !== 'Mobilya';
      if (m.buyuk) { const k = ekle(p, ilk, 0, MES.Y, true); k.m = m; const o1 = pay(m.sev[1]), o2 = pay(m.sev[2]); ekle(p, o1, MES.Y, MES.O, false); ekle(p, o2, MES.O, Infinity, false); if (a.length > 1) (p.BL ||= []).push(bolukYap(m, [ilk, o1, o2], a)); }
      else if (m.uzak) { ekle(p, ilk, 0, MES.A, true); let u = uzakAgac.get(p); if (!u) uzakAgac.set(p, u = { mat: m.uzak.mat, g: [] }); for (let i = 0; i < a.length; i++) { ilk.getMatrixAt(i, m4); const g = m.uzak.geo.clone().applyMatrix4(m4); for (const n of Object.keys(g.attributes)) if (!['position', 'normal', 'uv'].includes(n)) g.deleteAttribute(n); u.g.push(g); } }
      else ekle(p, ilk, 0, m.gor === 0 ? MES.K : m.gor === 1 ? MES.E : Infinity, golge); } }
  for (const [p, u] of uzakAgac) { const me = new THREE.Mesh(mergeGeometries(u.g, false), u.mat); for (const g of u.g) g.dispose(); me.userData.ad = 'uzak-agac'; ekle(p, me, MES.A, Infinity, false); } }
// büyük yapıların en yakın örneğine uzaklık (doku akışı, akis.js)
export function yakinlik() { const L = []; for (const [ad, m] of MODELLER) if (m?.buyuk && m.yd !== undefined) L.push([ad, m.yd]); return L; }
export const uzakSinir = () => MES.O;
export function guncelle(dt, cam, t, isik) { lodT -= dt;
  if (lodT <= 0) { lodT = 0.2; for (const m of MODELLER.values()) if (m?.buyuk) m.yd = Infinity; const cx = cam.position.x, cy = Math.max(0, cam.position.y - 25), czz = cam.position.z, uzakS = Math.min(500, cam.far + 20) /* 500 m'den uzaktaki ev ve eşya hiç çizilmez, yaklaşınca yüklenir */, YAK = Math.max(1, Math.min(2.2, cam.buyut || 1)); // YAK: dürbünle bakarken uzaktaki yapı yakındaki ayrıntısıyla çizilir (görüş dar olduğu için parça sayısı azdır)
    for (const p of parcalar.values()) { const dx = Math.max(p.x0 - cx, 0, cx - p.x0 - p.B), dz = Math.max(p.z0 - czz, 0, czz - p.z0 - p.B), d = Math.hypot(dx, dz, cy), gz = d < uzakS;
      if (d > uzakS + 80) { if (p.gpu && (p.uz = (p.uz || 0) + 1) > 30) { p.gpu = 0; for (const k of p.L) { if (k.o.isInstancedMesh) k.o.dispose(); else if (k.o.userData.ad === 'uzak-agac' || k.o.userData.ev) k.o.geometry.dispose(); } } } else { p.uz = 0; if (gz) p.gpu = 1; } // sisin ötesindeki bölgenin tamponları ekran kartından atılır; yaklaşınca kendiliğinden geri yüklenir
      for (const k of p.L) { k.o.visible = gz && d / YAK >= k.a && d / YAK < k.b; if (k.g) k.o.castShadow = d < MES.G; if (k.m && d < k.m.yd) k.m.yd = d; } if (p.BL) for (const b of p.BL) if (gz) boluk(p, b, cx, czz, cy, YAK, d); else bolukSil(b); } }
  { const K = cam.asil || cam, uz = Math.min(500, cam.far + 20); if (K.matrixWorld) K.updateMatrixWorld(); for (const L of K.matrixWorld ? TEK : []) { /* kuruluşta kamera yerine yalnız konum gelir: o zaman atlanır */ L.camY = cam.position.y; L.bak(K, cam.position.x, Math.max(0, cam.position.y - 25), cam.position.z, Math.max(1, Math.min(2.2, cam.buyut || 1)), uz, 1); } }
  efU.uT.value = t; efU.uIsik.value = isik; ruzgarU.value = t; }

// şehir dökümü (test/araç): Unity tarafı aynı şehri bu veriden kurar
export function dok() { const y = v => +v.toFixed(3), orn = {}; for (const [ad, a] of YER) { const m = model(ad); if (m.kit === 'Mobilya') continue; orn[ad] = a.map(it => [y(it[0]), y(it[1]), y(it[2]), y(it[3]), y(it[4]), it[5], y(it[6]), y(it[7]), y(it[8])]); }
  return { tohum: TOHUM, dunya: D.WORLD, anaX: ANA_X, anaZ: ANA_Z, genX: GEN_X, genZ: GEN_Z, plan: PLAN, bolge: BOLGE, etiket: ETIKET, yollar: YOL.map(q => [y(q.x0), y(q.x1), y(q.z0), y(q.z1), q.t]), cizgi: CIZGI.map(q => q.map(y)), kaldirim: KALD.map(q => q.map(y)),
    evler: EVLER, duvar: DUVAR, ozel: OZEL.map(q => [q[0], y(q[1]), y(q[2]), y(q[3])]), ornek: orn, ates: ATES.map(q => q.map(y)), duman: DUMAN.map(q => q.map(y)), yanik: YANIK.map(q => q.map(y)), boya: BOYA.map(q => q.map(v => typeof v === 'number' ? y(v) : v)), lamba: D.lamps.map(l => [y(l.pos.x), y(l.pos.y), y(l.pos.z), l.broken ? 1 : 0]), arac: ARAC_YER, park: PARKLAR.map(q => q.map(y)),
    model: Object.fromEntries([...MODELLER].filter(([, m]) => m).map(([ad, m]) => [ad, { kit: m.kit || 'tripo', boy: [y(m.boy.x), y(m.boy.y), y(m.boy.z)], col: m.col }])) }; }
// ölçüm (test): görüş alanındaki kayıtların türe göre çizim çağrısı ve üçgen dökümü
export function olc(cam) { const fr = new THREE.Frustum().setFromProjectionMatrix(new THREE.Matrix4().multiplyMatrices(cam.projectionMatrix, cam.matrixWorldInverse)), out = {}, sp = new THREE.Sphere();
  for (const p of parcalar.values()) for (const k of p.L) { const o = k.o; if (!o.visible) continue; if (o.isInstancedMesh) { if (!o.boundingSphere) o.computeBoundingSphere(); sp.copy(o.boundingSphere); } else { if (!o.geometry.boundingSphere) o.geometry.computeBoundingSphere(); sp.copy(o.geometry.boundingSphere); }
    if (!fr.intersectsSphere(sp)) continue; const m = o.userData.ad ? MODELLER.get(o.userData.ad) : null, tur = o.userData.ev ? (k.a > 0 ? 'ev-uzak' : k.b === MES.I ? 'ev-ic' : 'ev-dis') : o.userData.ad === 'uzak-agac' ? 'agac-uzak' : m?.buyuk ? 'buyuk-' + (k.a === 0 ? 'yakin' : k.b === Infinity ? 'uzak' : 'orta') : 'kit-' + (m?.kit || '?') + (k.a > 0 ? '-uzak' : '');
    const t = (o.geometry.index ? o.geometry.index.count : o.geometry.attributes.position.count) / 3 * (o.count || 1), e = out[tur] ??= [0, 0, 0]; e[0]++; e[1] += Math.round(t); if (o.castShadow) e[2]++; }
  return out; }

// ------------------------------------------------------------------ ateş ve duman (birer çizim çağrısı)
const GLG = `float h1(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5453);}float gn(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h1(i),h1(i+vec2(1,0)),f.x),mix(h1(i+vec2(0,1)),h1(i+vec2(1,1)),f.x),f.y);}float fb(vec2 p){return gn(p)*.55+gn(p*2.1)*.3+gn(p*4.3)*.15;}`;
function efektKur() { const kare = () => { const g = new THREE.InstancedBufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute([-0.5, 0, 0, 0.5, 0, 0, 0.5, 1, 0, -0.5, 1, 0], 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute([0, 0, 1, 0, 1, 1, 0, 1], 2)); g.setIndex([0, 1, 2, 0, 2, 3]); return g; };
  if (ATES.length) { const g = kare(), a = new Float32Array(ATES.length * 4), b = new Float32Array(ATES.length); ATES.forEach((f, i) => { a.set(f, i * 4); b[i] = (i * 2.399) % 6.283; }); g.setAttribute('iA', new THREE.InstancedBufferAttribute(a, 4)); g.setAttribute('iF', new THREE.InstancedBufferAttribute(b, 1)); g.instanceCount = ATES.length;
    const m = new THREE.ShaderMaterial({ uniforms: efU, transparent: true, depthWrite: false, blending: THREE.AdditiveBlending, side: THREE.DoubleSide,
      vertexShader: `attribute vec4 iA;attribute float iF;varying vec2 vU;varying float vF,vD;void main(){vU=uv;vF=iF;vec3 r=normalize(vec3(viewMatrix[0][0],0.,viewMatrix[2][0]));vec3 p=iA.xyz+r*(position.x*iA.w*1.25)+vec3(0.,position.y*iA.w*1.9,0.);vec4 mv=viewMatrix*vec4(p,1.);vD=-mv.z;gl_Position=projectionMatrix*mv;}`,
      fragmentShader: `uniform float uT;varying vec2 vU;varying float vF,vD;${GLG}void main(){float t=uT*1.9+vF;float n=fb(vec2(vU.x*3.2+vF,vU.y*2.4-t));float x=abs(vU.x-.5)*2.;float sekil=(1.-vU.y)*(1.-pow(x,1.5));float v=smoothstep(.22,.62,sekil*1.5+(n-.5)*(.5+vU.y));vec3 c=mix(vec3(1.,.22,.02),vec3(1.,.82,.34),smoothstep(.25,.95,v*sekil*2.4+n*.2));float uz=1.-smoothstep(170.,300.,vD);gl_FragColor=vec4(c*v*1.5*uz,1.); gl_FragColor.rgb = stilEk(gl_FragColor.rgb);}` });
    const me = new THREE.Mesh(g, m); me.frustumCulled = false; me.renderOrder = 6; D.grup.add(me); }
  if (DUMAN.length) { const PUF = 7, n = DUMAN.length * PUF, g = kare(), a = new Float32Array(n * 4), b = new Float32Array(n * 3); DUMAN.forEach((f, i) => { for (let k = 0; k < PUF; k++) { const o = i * PUF + k; a.set([f[0], f[1], f[2], f[3]], o * 4); b.set([f[4], k / PUF + (i * 0.37) % 1, (i * 12.9898 + k * 78.233) % 6.283], o * 3); } }); g.setAttribute('iA', new THREE.InstancedBufferAttribute(a, 4)); g.setAttribute('iB', new THREE.InstancedBufferAttribute(b, 3)); g.instanceCount = n;
    const m = new THREE.ShaderMaterial({ uniforms: efU, transparent: true, depthWrite: false,
      vertexShader: `uniform float uT;attribute vec4 iA;attribute vec3 iB;varying vec2 vU;varying float vL,vS,vD;void main(){vU=uv;float l=fract(uT*0.05+iB.y);vL=l;vS=iB.z;vec3 c=iA.xyz+vec3(l*l*iB.x*0.55+sin(iB.z*3.+l*4.)*1.5*l,l*iB.x,l*l*iB.x*0.2+cos(iB.z*5.+l*3.)*1.2*l);float sz=iA.w*(0.8+3.2*l);vec3 r=vec3(viewMatrix[0][0],viewMatrix[1][0],viewMatrix[2][0]),u=vec3(viewMatrix[0][1],viewMatrix[1][1],viewMatrix[2][1]);vec3 p=c+r*(position.x*sz)+u*((position.y-.5)*sz);vec4 mv=viewMatrix*vec4(p,1.);vD=-mv.z;gl_Position=projectionMatrix*mv;}`,
      fragmentShader: `uniform float uT,uIsik;varying vec2 vU;varying float vL,vS,vD;${GLG}void main(){float d=length(vU-.5)*2.;float n=fb(vU*3.+vec2(vS,vS*1.7-uT*.12));float a=smoothstep(1.,.25,d+(n-.5)*.7)*smoothstep(0.,.1,vL)*(1.-smoothstep(.5,1.,vL))*.62;vec3 c=mix(vec3(.05,.045,.04),vec3(.34,.33,.32),vL)*(.35+.65*uIsik)*(.8+.4*n);a*=1.-smoothstep(260.,420.,vD);gl_FragColor=vec4(c,a); gl_FragColor.rgb = stilEk(gl_FragColor.rgb);}` });
    const me = new THREE.Mesh(g, m); me.frustumCulled = false; me.renderOrder = 5; D.grup.add(me); } }
// lamba ampulleri: tek örneklenmiş ağ; açık/kapalı rengi yalnız durum değişince yazılır
function lambaKur() { const L = D.lamps; if (!L.length) return; lambaIM = new THREE.InstancedMesh(new THREE.SphereGeometry(0.16, 6, 4), new THREE.MeshBasicMaterial({ color: 0xffffff }), L.length); const m4 = new THREE.Matrix4(), c = new THREE.Color(0x222222);
  L.forEach((l, i) => { m4.makeTranslation(l.pos.x, l.pos.y, l.pos.z); lambaIM.setMatrixAt(i, m4); lambaIM.setColorAt(i, c); }); lambaIM.frustumCulled = false; D.grup.add(lambaIM); lambaAcik = null; }
export function lambaRenk(acik) { if (!lambaIM || acik === lambaAcik) return; lambaAcik = acik; const c = new THREE.Color(); D.lamps.forEach((l, i) => lambaIM.setColorAt(i, c.setHex(acik && !l.broken ? 0xffc27a : 0x222222))); lambaIM.instanceColor.needsUpdate = true; }

// ------------------------------------------------------------------ harita çizimi (oyundaki küçük ve büyük harita)
export function haritaCiz(g, X, k, N, Z, NY) {
  g.fillStyle = '#6b9350'; g.fillRect(0, 0, N, NY);
  for (let j = 0; j < NZ - 1; j++) for (let i = 0; i < NX - 1; i++) { g.fillStyle = BOLGE[PLAN[j][i]][1]; g.globalAlpha = 0.55; g.fillRect(X(ANA_X[i]), Z(ANA_Z[j]), (ANA_X[i + 1] - ANA_X[i]) * k, (ANA_Z[j + 1] - ANA_Z[j]) * k); } g.globalAlpha = 1;
  g.fillStyle = '#3f8a3c'; for (const [x, z, r] of PARKLAR) if (r) { g.beginPath(); g.ellipse(X(x), Z(z), r * k, r * k, 0, 0, 7); g.fill(); }
  g.fillStyle = 'rgba(20,16,12,.55)'; for (const [x, z, r] of YANIK) { g.beginPath(); g.arc(X(x), Z(z), r * k * 0.7, 0, 7); g.fill(); }
  g.fillStyle = '#a7a59c'; for (const y of YOL) if (y.t !== 'ara' && y.t !== 'otopark') g.fillRect(X(y.x0 - 3), Z(y.z0 - 3), (y.x1 - y.x0 + 6) * k, (y.z1 - y.z0 + 6) * k);
  for (const y of YOL) { g.fillStyle = y.t === 'ara' ? '#4a4d52' : '#34373c'; g.fillRect(X(y.x0), Z(y.z0), (y.x1 - y.x0) * k, (y.z1 - y.z0) * k); }
  g.strokeStyle = '#f2c94c'; g.lineWidth = Math.max(1, 0.7 * k); g.setLineDash([5 * k, 5 * k]); for (const x of ANA_X) { g.beginPath(); g.moveTo(X(x), Z(ANA_Z[0])); g.lineTo(X(x), Z(ANA_Z[NZ - 1])); g.stroke(); } for (const z of ANA_Z) { g.beginPath(); g.moveTo(X(-400), Z(z)); g.lineTo(X(400), Z(z)); g.stroke(); } g.setLineDash([]);
  g.fillStyle = '#6e5a40'; g.fillRect(X(-D.HALF), Z(RAY_Z[0]), D.WORLD * k, (RAY_Z[1] - RAY_Z[0]) * k); g.strokeStyle = '#1c1c1c'; g.lineWidth = 3 * k; g.setLineDash([2 * k, 2 * k]); g.beginPath(); g.moveTo(X(-D.HALF), Z(422)); g.lineTo(X(D.HALF), Z(422)); g.stroke(); g.setLineDash([]); g.fillStyle = '#9a9a98'; g.fillRect(X(16), Z(-850), 8 * k, 246 * k); g.fillRect(X(16), Z(-584), 8 * k, 154 * k);
  g.fillStyle = '#2f7230'; for (const [ad, a] of YER) if (KITM[ad]?.kit === 'Agac') for (const it of a) { g.beginPath(); g.arc(X(it[0]), Z(it[2]), 2.2 * k, 0, 7); g.fill(); }
}
export function bolgeAdi(x, z) { if (Math.abs(x) > 407 || Math.abs(z) > 897) return 'ŞEHİR DIŞI'; let i = 0, j = 0; while (i < NX - 2 && x > ANA_X[i + 1]) i++; while (j < NZ - 2 && z > ANA_Z[j + 1]) j++; return BOLGE[PLAN[j][i]][0]; }

// ayak sesi için zemin türü (yalnız yer seviyesi)
const icinde = (L, x, z) => { for (const q of L) if (x >= q.x0 && x <= q.x1 && z >= q.z0 && z <= q.z1) return q; return null; };
export function zeminTur(x, z) { for (const q of SU) if (Math.abs(x - q[0]) < q[2] && Math.abs(z - q[1]) < q[2] * q[4]) return 'su'; for (const q of MOLOZ) if (Math.hypot(x - q[0], z - q[1]) < q[2]) return 'moloz'; if (icinde(YOL, x, z)) return 'asfalt'; for (const [a, b, c, d] of KALD) if (x >= a && x <= b && z >= c && z <= d) return 'beton';
  if (Math.abs(x) > 407 || Math.abs(z) > 897) return 'cimen'; let i = 0, j = 0; while (i < NX - 2 && x > ANA_X[i + 1]) i++; while (j < NZ - 2 && z > ANA_Z[j + 1]) j++; const t = PLAN[j][i]; for (const [a, b, c] of PARKLAR) if (Math.hypot(x - a, z - b) < c) return 'cimen'; return t === 'park' || t === 'orman' ? 'cimen' : t === 'us' || t === 'sanayi' || t === 'fabrika' || t === 'gar' ? 'beton' : t === 'mahalle' || t === 'okul' ? 'cimen' : 'toprak'; }
export const atesler = () => ATES;

// ------------------------------------------------------------------ ikinci harita (vadi.js) aynı takımı kullanır
export const TAKIM = { ra, ri, sec, olas, clamp, tohumla, model, koy, koyA, ayir, bosMu, serp, K, agac, cali, cit, ruzgarU, YER, EVLER, SOLUK, YESIL, mobilyaKoy, parcalariKur, parcaAl, ekle, lambaKur, levhaKur, gurultu, MES, efU,
  basla(d, tohum) { D = d; R = tohumla(tohum); mesKur(); kitleriTara(); levhaKur(); },
  bitir() { for (const [ad, a] of YER) SAYIM[ad] = a.length; let iz = 0; for (const [ad, a] of YER) for (const it of a) iz = (iz * 31 + Math.round(it[0] * 100) * 7 + Math.round(it[2] * 100) * 13 + Math.round(it[3] * 1000) + ad.length) | 0; for (const e of EVLER) iz = (iz * 31 + Math.round(e.x * 100) + Math.round(e.z * 100) * 3 + e.w * 5 + e.d * 7 + e.floors) | 0; guncelle(0, { position: new V3(0, 0, 0), far: 420 }, 0, 1);
    return { iz, ev: EVLER.length, parca: parcalar.size, ornek: [...YER.values()].reduce((s, a) => s + a.length, 0), model: YER.size, ates: 0, duman: 0, lamba: D.lamps.length }; } };
// kullanılmayan büyük modeller (enkazlar vb.) bellekten çıkarken bu modüldeki kayıtları da silinir
export function birak(adlar) { for (const [ad, m] of MODELLER) if (!m || adlar.includes(ad) || adlar.includes('Kit_' + m.kit)) { if (m?.buyuk) for (const s of m.sev) s.geo.dispose(); if (m?.uzak) m.uzak.geo.dispose(); MODELLER.delete(ad); } for (const ad in KITM) if (adlar.includes('Kit_' + KITM[ad].kit)) delete KITM[ad]; uyari.clear(); }
// harita değişirken bütün ağlar ekran kartından silinir; modellerin ortak geometri ve malzemesi (ASSETS) korunur
export function sifirla(koru = new Set()) { if (!D) return; for (const m of MODELLER.values()) if (m && m.kit !== 'Levha') for (const s of [...m.sev, m.uzak]) if (s) { koru.add(s.geo); koru.add(s.mat); }
  const doku = new Set(), mat = new Set(), dokuT = t => { if (t?.isTexture) doku.add(t); };
  D.grup.traverse(o => { if (!o.isMesh) return; if (o.isInstancedMesh) o.dispose(); if (!koru.has(o.geometry)) o.geometry.dispose(); for (const m of [].concat(o.material)) if (!koru.has(m)) mat.add(m); });
  for (const m of mat) { for (const k in m) dokuT(m[k]); for (const u of Object.values(m.uniforms || m.userData.uni || {})) dokuT(u?.value); m.dispose(); } for (const t of doku) if (!koru.has(t)) t.dispose(); // modellerin kendi dokusu model bırakılırken silinir
  D.grup.clear(); for (const a of [YOL, CIZGI, KALD, HUCRE, SONRA, ATES, DUMAN, YANIK, BOYA, PARKLAR, EVLER, DUVAR, OZEL, MOLOZ, SU, ARAC_YER]) a.length = 0; for (const m of [YER, parcalar, YAPI, DOLU]) m.clear(); for (const k in SAYIM) delete SAYIM[k];
  for (const ad of LEVHA) MODELLER.delete(ad); lambaIM = null; lambaAcik = null; lodT = 0; TEK = []; D = null; }
