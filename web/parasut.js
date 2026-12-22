// SON CEPHE – paraşüt: hücreli kanat, ip takımı, açılma / süzülme / fren / kapanma. Model kodla üretilir (dış dosya ve kredi yok).
import * as THREE from './lib/three.module.js';
import { PRENK } from './kiyafet.js';
const HUC = 24, ALT = 3, ACI = 1.24, YAR = 5.6, KIRIS = 3.0, YUK = 7.4; // hücre, hücre başı bölme, yarım açı (rad), yay yarıçapı, kiriş, kanat yüksekliği (m)
const PROF = [[0, 0], [.02, .07], [.08, .135], [.2, .175], [.36, .17], [.55, .13], [.75, .075], [.92, .025], [1, 0], [.8, -.012], [.5, -.022], [.25, -.026], [.07, -.03]]; // kanat kesiti (hücum kenarından firar kenarına, üst sonra alt)
function kumas() { const c = document.createElement('canvas'); c.width = c.height = 128; const g = c.getContext('2d'); g.fillStyle = '#e9e9e9'; g.fillRect(0, 0, 128, 128); g.strokeStyle = 'rgba(0,0,0,.13)'; for (let i = 0; i <= 128; i += 16) { g.lineWidth = i % 64 ? 1 : 2; g.beginPath(); g.moveTo(i, 0); g.lineTo(i, 128); g.moveTo(0, i); g.lineTo(128, i); g.stroke(); }
  for (let i = 0; i < 500; i++) { g.fillStyle = `rgba(${Math.random() < .5 ? '0,0,0' : '255,255,255'},.05)`; g.fillRect(Math.random() * 128, Math.random() * 128, 6, 2); } const t = new THREE.CanvasTexture(c); t.wrapS = t.wrapT = THREE.RepeatWrapping; t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4; return t; }
let G = null, KT = null;
function nokta(a, u, h, out) { const inc = 1 - .28 * Math.abs(a / ACI) ** 2.2, r = YAR + h * KIRIS * inc; return out.set(Math.sin(a) * r, YUK - YAR + Math.cos(a) * r, (.32 - u) * KIRIS * inc); }
function geometri() { if (G) return G; const P = [], C = [], U = [], K = [], I = [], n = HUC * ALT, m = PROF.length, v = new THREE.Vector3();
  for (let i = 0; i <= n; i++) { const a = -ACI + 2 * ACI * i / n, f = (i % ALT) / ALT, sis = Math.sin(Math.PI * f) * .03, h = Math.floor(Math.min(i, n - 1) / ALT);
    for (let j = 0; j < m; j++) { const [u, y] = PROF[j]; nokta(a, u, y + (j < 8 && j > 0 ? sis : j > 8 ? -sis * .5 : 0), v); P.push(v.x, v.y, v.z); const agiz = j === 0 || j === m - 1; const dik = f === 0 ? .72 : 1, d = agiz ? .1 : dik; C.push(h % 6 === 0 || h % 6 === 5 ? 1 : 0, d, 0); U.push(i / ALT * .5, u * 3); K.push(1, u, a / ACI); } }
  for (let i = 0; i < n; i++) for (let j = 0; j < m; j++) { const a = i * m + j, b = i * m + (j + 1) % m, c = a + m, d = b + m; I.push(a, c, b, b, c, d); }
  const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(P, 3)); g.setAttribute('dk', new THREE.Float32BufferAttribute(C, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(U, 2)); g.setAttribute('kn', new THREE.Float32BufferAttribute(K, 3)); g.setIndex(I); g.computeVertexNormals();
  const LP = [], LK = [], om = [.23, 1.52, -.02]; const ip = (x0, y0, z0, x1, y1, z1, u, a) => { LP.push(x0, y0, z0, x1, y1, z1); LK.push(0, u, a, 1, u, a); };
  for (let h = 0; h <= HUC; h += 2) for (const u of [.08, .34, .62, .95]) { const a = -ACI + 2 * ACI * h / HUC; nokta(a, u, -.02, v); const s = a < 0 ? -1 : a > 0 ? 1 : (u < .5 ? 1 : -1); ip(s * om[0], om[1] + 1.05, om[2] + (.34 - u) * .22, v.x, v.y, v.z, u, a / ACI); }
  for (const s of [-1, 1]) for (const z of [-.05, .06]) ip(s * .16, 1.44, z - .02, s * om[0], om[1] + 1.05, om[2] + z, 0, 0); // kolonlar
  const l = new THREE.BufferGeometry(); l.setAttribute('position', new THREE.Float32BufferAttribute(LP, 3)); l.setAttribute('kn', new THREE.Float32BufferAttribute(LK, 3)); return G = { g, l }; }
// ortak biçim bozma: k = uçtaki pay (0 omuz, 1 kanat), u = kiriş oranı, a = açıklık (-1..1)
const BICIM = `uniform float pT, pAc, pSol, pSag, pKap; attribute vec3 kn;
vec3 bicim(vec3 p) { float k = kn.x, u = kn.y, a = kn.z; float e = smoothstep(0.0, 1.0, pAc), dar = mix(0.05, 1.0, e * e);
  p.y += k * (sin(pT * 3.1 + a * 5.0) * 0.045 + sin(pT * 7.3 + a * 13.0 + u * 4.0) * 0.022 * (1.0 + 5.0 * (1.0 - e)));
  float fr = a < 0.0 ? pSol : pSag; p.y -= k * fr * smoothstep(0.45, 1.0, u) * smoothstep(0.1, 0.8, abs(a)) * 0.85; p.z += k * fr * smoothstep(0.6, 1.0, u) * 0.25;
  p.x = mix(p.x, p.x * dar, k); p.z = mix(p.z, p.z * mix(0.12, 1.0, e), k); p.y = mix(p.y, mix(p.y * 0.62 + 2.0 + u * 1.6, p.y, e), k);
  if (pKap > 0.0) { float q = pKap * pKap; p.y = mix(p.y, 0.06 + 0.35 * abs(sin(a * 9.0 + u * 3.0)) * k, min(1.0, q * 1.15) * k); p.z -= k * q * (3.2 + u * 1.6); p.x *= 1.0 - 0.45 * q * k; }
  return p; }\n`;
export class Parasut {
  constructor(renk = 'haki') { const { g, l } = geometri(), R = PRENK[renk] || PRENK.haki; KT ||= kumas(); this.U = { pT: { value: 0 }, pAc: { value: 0 }, pSol: { value: 0 }, pSag: { value: 0 }, pKap: { value: 0 }, r1: { value: new THREE.Color(R[1]) }, r2: { value: new THREE.Color(R[2]) } };
    const M = new THREE.MeshStandardMaterial({ map: KT, side: THREE.DoubleSide, roughness: .82, metalness: 0, transparent: false }); M.onBeforeCompile = s => { Object.assign(s.uniforms, this.U); s.vertexShader = BICIM + 'attribute vec3 dk; varying vec3 vDk;\n' + s.vertexShader.replace('#include <begin_vertex>', 'vec3 transformed = bicim(position); vDk = dk;');
      s.fragmentShader = 'varying vec3 vDk; uniform vec3 r1, r2;\n' + s.fragmentShader.replace('#include <map_fragment>', '#include <map_fragment>\ndiffuseColor.rgb *= mix(r1, r2, step(0.5, vDk.x)) * vDk.y;').replace('#include <emissivemap_fragment>', '#include <emissivemap_fragment>\ntotalEmissiveRadiance += diffuseColor.rgb * 0.12;'); }; M.customProgramCacheKey = () => 'parasut';
    const L = new THREE.LineBasicMaterial({ color: 0x23262a, transparent: true, opacity: .8 }); L.onBeforeCompile = s => { Object.assign(s.uniforms, this.U); s.vertexShader = BICIM + s.vertexShader.replace('#include <begin_vertex>', 'vec3 transformed = bicim(position);'); }; L.customProgramCacheKey = () => 'parasutip';
    this.kok = new THREE.Group(); this.kanat = new THREE.Mesh(g, M); this.ip = new THREE.LineSegments(l, L); this.kanat.frustumCulled = this.ip.frustumCulled = false; this.kanat.castShadow = true; this.kok.add(this.kanat, this.ip); this.kok.visible = false; this.ac = 0; this.kap = 0; this.durum = 'kapali'; }
  acil() { this.durum = 'aciliyor'; this.ac = 0; this.kap = 0; this.kok.visible = true; }
  kapan() { if (this.durum !== 'kapali') { this.durum = 'kapaniyor'; this.kap = 0; } }
  // yon: -1 sol … 1 sağ, fren: 0…1
  guncelle(dt, yon = 0, fren = 0) { if (this.durum === 'kapali') return false; const u = this.U; u.pT.value += dt; if (this.durum === 'aciliyor') { this.ac = Math.min(1, this.ac + dt / 1.25); if (this.ac >= 1) this.durum = 'acik'; }
    if (this.durum === 'kapaniyor') { this.kap += dt / 1.5; if (this.kap >= 1.5) { this.durum = 'kapali'; this.kok.visible = false; } }
    const k = Math.min(1, dt * 5), h = (e, v) => e.value += (v - e.value) * k; u.pAc.value = this.ac; u.pKap.value = Math.min(1, this.kap); h(u.pSol, Math.max(0, -yon) + fren * .8); h(u.pSag, Math.max(0, yon) + fren * .8); this.ip.material.opacity = .8 * (1 - Math.min(1, this.kap)); return true; }
  sil() { this.kok.parent?.remove(this.kok); this.kanat.material.dispose(); this.ip.material.dispose(); }
}
// serbest düşüşte gövdenin öne eğimi: yavaş düşüşte yüzüstü süzülür, hızlandıkça başaşağı dalar (kendisi ve uzaktakiler için aynı hesap)
export function dususEgim(o, yatay, y, dt) { const vy = o.dusY == null ? 0 : (o.dusY - y) / Math.max(dt, .001); o.dusY = y; o.dusV = (o.dusV ?? 34) + (Math.min(80, Math.max(0, vy)) - (o.dusV ?? 34)) * Math.min(1, dt * 4); const d = Math.min(1, Math.max(0, (o.dusV - 31) / 28)), g = Math.min(1, yatay / 22) * (1 - d); const h = EGIM[0] + g * EGIM[1] + d * EGIM[2]; return o.egim = (o.egim ?? h) + (h - (o.egim ?? h)) * Math.min(1, dt * 4); }
export const EGIM = [0, .22, 1.05];
