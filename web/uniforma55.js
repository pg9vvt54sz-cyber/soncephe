// SON CEPHE – sürüm 55, yalnız Çanakkale maçı: herkes (oyuncular, takım, botlar) 1915 Osmanlı piyadesi üniforması giyer.
// Gövde + kıyafet + baş tek ağ, tek malzeme, tek 1024 doku; karakterin kendi iskeletine takılır (eski gövde çizilmez), bütün klipler ve tutuşlar aynı kemiklerden gelir.
// Dosyalar: img/kostum/asker55_<Karakter>.bin (köşe + 4 ayrıntı düzeyi, parçalara ayrılmış dizinler) · asker55.webp. Üretim: v55/K/asker.py (gövde kalıbı MakeHuman CC0, başlar oyunun kendi karakterleri).
import * as THREE from './lib/three.module.js';
import { lodVer, RIMZ } from './karlod.js';
import { kostumAgi } from './kostum50.js';
const KARS = ['Can', 'Elif'], BAZ = 0, KABALAK = 1, TECHIZAT = 2, CANTA = 3, CAVUS = 4, KOMUTAN = 5; // dizin parçaları
const VERI = new Map(), GEO = new Map(); let doku = null, MAT = [], RIMK = { value: 0 }, kucuk = () => false, sz = null, izle = null, no = 0;
export const uni55 = { acik: false };
export function uniKur(C) { RIMK = C.rimk; kucuk = C.kucuk; }
const TON = [0xffffff, 0xf1e9d6, 0xe3e6d4, 0xf4dfc6, 0xb4ab98 /* birinci şahıs kolu: yakın ışık daha güçlü */], TN = 4; // yıkanmış, solmuş, yeşile ve kahveye çalan yün: aynı doku, hafif renk farkı
async function bin(kar) { const r = await fetch(`img/kostum/asker55_${kar}.bin`); if (!r.ok) throw Error('üniforma ' + kar); const b = await r.arrayBuffer(), n = new DataView(b).getUint32(0, true), h = JSON.parse(new TextDecoder().decode(new Uint8Array(b, 4, n))), T = { f4: Float32Array, u2: Uint16Array, u1: Uint8Array, i1: Int8Array };
  for (const [k, t, w, o, m] of h.p) h['d_' + k] = new T[t](b.slice(4 + n + o, 4 + n + o + m * w * T[t].BYTES_PER_ELEMENT)); const P = new Float32Array(h.n * 3); for (let i = 0; i < h.n; i++) for (let c = 0; c < 3; c++) P[i * 3 + c] = h.lo[c] + h.d_p[i * 3 + c] / 65535 * h.en[c];
  const c = new Float32Array(h.n * 3); for (let i = 0; i < h.n; i++) for (let k = 0; k < 3; k++) c[i * 3 + k] = h.d_c[i * 4 + k] / 160; // 1 = dokunun kendi rengi; ellerde o kişinin ten farkı
  h.at = { position: new THREE.BufferAttribute(P, 3), normal: new THREE.BufferAttribute(h.d_n, 4, true), uv: new THREE.BufferAttribute(h.d_uv, 2, true), skinWeight: new THREE.BufferAttribute(h.d_ka, 4, true), color: new THREE.BufferAttribute(c, 3) }; return h; }
async function dokuAl() { const r = await fetch('img/kostum/asker55.webp'); if (!r.ok) throw Error('üniforma dokusu'); const im = await createImageBitmap(await r.blob(), kucuk() ? { colorSpaceConversion: 'none', resizeWidth: 512, resizeHeight: 512, resizeQuality: 'high' } : { colorSpaceConversion: 'none' }), t = new THREE.Texture(im); t.flipY = false; t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4; t.needsUpdate = true; return t; }
function malzeme(i) { if (MAT[i]) return MAT[i]; const m = new THREE.MeshStandardMaterial({ map: doku, color: TON[i], vertexColors: true, roughness: .94, metalness: 0, side: THREE.DoubleSide }); m.name = 'Uniforma55'; m._rim = 1;
  m.onBeforeCompile = s => { s.uniforms.rimK = RIMK; s.uniforms.rimZ = RIMZ; s.fragmentShader = 'uniform float rimK, rimZ;\n' + s.fragmentShader.replace('#include <emissivemap_fragment>', `#include <emissivemap_fragment>
    { normal = normalize(mix(normal, normalize(vNormal) * faceDirection, smoothstep(10.0, 32.0, vViewPosition.z * rimZ))); float rr = 1.0 - clamp(abs(dot(normal, normalize(vViewPosition))), 0.0, 1.0), uz = smoothstep(6.0, 55.0, vViewPosition.z * rimZ); // öteki karakterlerle aynı taban ve ince kenar ışığı
      totalEmissiveRadiance += rimK * (diffuseColor.rgb * (0.24 + 0.34 * uz) + vec3(0.008 + 0.016 * uz)) + vec3(1.0, 0.92, 0.80) * (rimK * 0.08 * (1.0 + 2.6 * uz)) * pow(rr, 3.0 - 0.9 * uz); }`); };
  m.customProgramCacheKey = () => 'uni55'; return MAT[i] = m; }
// maça girerken (yükleme ekranında) bir kez: 3 küçük dosya + 1 doku
let sozu = null; export function uniYukle() { return sozu ||= Promise.all([...KARS.map(k => bin(k).then(h => VERI.set(k, h))), dokuAl().then(t => { doku = t; })]).then(() => true, e => { sozu = null; console.warn('üniforma açılamadı', e.message); return false; }); }
function birlestir(h, l, bit) { const L = []; for (let p = 0; p < 6; p++) if (bit >> p & 1) L.push(h[`d_i${l}_${p}`]); const o = new Uint16Array(L.reduce((t, a) => t + a.length, 0)); let i = 0; for (const a of L) { o.set(a, i); i += a.length; } return new THREE.BufferAttribute(o, 1); }
function geo(kar, bit, iskelet, hv) { const k = kar + '|' + bit; let g = hv ? null : GEO.get(k); if (g) return g; const h = hv || VERI.get(kar); if (!hv && !h.at.skinIndex) { const B = new Map(iskelet.bones.map((b, i) => [b.name, i])), Y = h.k.map(n => B.get(n) ?? 0); h.at.skinIndex = new THREE.BufferAttribute(Uint8Array.from(h.d_ki, q => Y[q]), 4); }
  g = new THREE.BufferGeometry(); for (const a in h.at) g.setAttribute(a, h.at[a]); g.setIndex(birlestir(h, 0, bit)); g.computeBoundingSphere(); g.computeBoundingBox(); lodVer(g, [1, 2, 3].map(l => birlestir(h, l, bit))); g.userData.kostum = 'asker55'; if (!hv) GEO.set(k, g); return g; }
// ölüm sandığının üstündeki asker heykeli bütün haritalarda bu üniformayla pişirilir (yalnız biçim, dokusuz)
let HV = null; export function heykelHazirla() { return bin('Can').then(h => { HV = h; }, () => {}); }
export function heykelGiy(rig) { if (!HV) return false; rig.sivil55 = 1; const g = geo('Can', 15, null, HV); return !!kostumAgi(rig, 'asker55h', i => { const B = new Map(i.bones.map((b, k) => [b.name, k])), Y = HV.k.map(n => B.get(n) ?? 0); g.setAttribute('skinIndex', new THREE.BufferAttribute(Uint8Array.from(HV.d_ki, q => Y[q]), 4)); return g; }, new THREE.MeshBasicMaterial()); }
export const uniMi = rig => uni55.acik && !rig.sivil55 && VERI.has(rig.kar) && !!doku;
// hangi parçalar görünür: kamuflaj her şeyi örter; kask kabalağın, bulunan çanta sırt çantasının yerini alır
const bitler = rig => rig.kamo ? 1 : 1 << BAZ | 1 << TECHIZAT | (rig.kask55 > 0 ? 0 : 1 << KABALAK) | (rig.canta55 ? 0 : 1 << CANTA) | (rig.rol55 === 'cavus' ? 1 << CAVUS : 0) | (rig.rol55 === 'komutan' ? 1 << KOMUTAN : 0);
export function uniYenile(rig) { if (!uniMi(rig)) return false; const kol = !!rig.kolRig, bit = kol ? 1 : bitler(rig), id = 'asker55|' + bit; if (rig.kosId === id && rig.kosM) return true; rig.ton55 ??= no++ % TN; const o = kostumAgi(rig, id, i => geo(rig.kar, bit, i), malzeme(kol ? TN : rig.ton55), kol); if (o) o.userData.uni55 = 1; return !!o; }
// kiyafet.js giydir(): oyuncunun lobi kıyafeti ve süsleri bu maçta görünmez
export function uniEq(rig, eq, ops) { if (!uniMi(rig)) return ops; eq.kostum = eq.maske = eq.gozluk = eq.aksesuar = ''; if (!rig.canta55) eq.canta = ''; if (eq.kask && !(rig.kask55 > 0)) ops = { ...ops, kaskYok: true }; return ops; }
export function uniSon(rig) { if (uniMi(rig) && rig.T && !rig.canta55) rig.T.sirtEk = rig.kamo ? .02 : .13; } // sırttaki silah çantanın arkasına oturur
export function kask55(rig, sv) { if (!rig || (rig.kask55 | 0) === sv) return; rig.kask55 = sv; if (!uniMi(rig)) return; if (sv > 0 && !rig.helmetMesh) rig.attachHelmet?.(); if (rig.helmetMesh) { rig.kaskVar = sv > 0; rig.helmetMesh.visible = sv > 0 && !rig.fpGiz; } uniYenile(rig); rig.lodT = 0; }
// botlar: kendi gövdeleri yerine aynı üniforma (3 baş, 4 ton)
export function uniBot(Rig, klip) { const r = new Rig(KARS[(no * 7 + 1) % 5 % 2], klip); r.uniB = 1; r.giy({}); return r; }
// rol işaretleri ve sonradan takılan kasklar: saniyede bir yoklanır (kare başına iş yok). f(): [[rig, birim no], …]
export function uniBasla(C) { clearInterval(sz); izle = C; if (!uni55.acik) return; sz = setInterval(() => { try { const R = izle.rol(), Q = izle.kask(); for (const [rig, i] of izle.kisiler()) { if (!rig || !uniMi(rig)) continue; const r = R.get(i) || ''; if ((rig.rol55 || '') !== r) { rig.rol55 = r; uniYenile(rig); } kask55(rig, Q[i] | 0); } } catch { /* maç kapanıyor */ } }, 1100); }
export function uniBitir() { clearInterval(sz); sz = null; if (!uni55.acik) return; uni55.acik = false; no = 0; for (const g of GEO.values()) g.dispose(); GEO.clear(); VERI.clear(); for (const m of MAT) m?.dispose(); MAT = []; doku?.dispose(); doku?.source?.data?.close?.(); doku = null; sozu = null; }
export const uniDurum = () => ({ acik: uni55.acik, kar: [...VERI.keys()], geo: [...GEO.keys()] });
