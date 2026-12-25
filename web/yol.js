// SON CEPHE – yollar: açık gri asfalt, sarı kesik orta çizgi, beton bordür, kaldırım ve yaya geçidi (iki büyük harita ortak)
import * as THREE from './lib/three.module.js';
import { kopyaBirak } from './bellek.js';

// yol şeridi dokusu: u yolun eni, v boyu. tur 'ana' = sarı kesik çizgi, 'sok' = çizgisiz sokak
export function yolDokusu(img, tur, n = 1024) {
  const c = document.createElement('canvas'); c.width = c.height = n; const g = c.getContext('2d'), k = n / 1024; g.drawImage(img, 0, 0, n, n);
  // kenarlarda birikmiş toz: bordür dibinde hafif koyuluk
  for (const [a, b] of [[0, 90], [1024, 934]]) { const q = g.createLinearGradient(a * k, 0, b * k, 0); q.addColorStop(0, 'rgba(58,54,50,.34)'); q.addColorStop(1, 'rgba(58,54,50,0)'); g.fillStyle = q; g.fillRect(Math.min(a, b) * k, 0, 90 * k, n); }
  // tekerlek izleri
  for (const x of [250, 420, 604, 774]) { const q = g.createLinearGradient((x - 60) * k, 0, (x + 60) * k, 0); q.addColorStop(0, 'rgba(60,58,64,0)'); q.addColorStop(.5, 'rgba(60,58,64,.1)'); q.addColorStop(1, 'rgba(60,58,64,0)'); g.fillStyle = q; g.fillRect((x - 60) * k, 0, 120 * k, n); }
  if (tur === 'ana') { g.fillStyle = 'rgba(214,184,78,.9)'; g.fillRect(504 * k, 200 * k, 16 * k, 470 * k); asindir(g, img, 500 * k, 190 * k, 24 * k, 490 * k, .28); }
  return bitir(c);
}
function asindir(g, img, x, y, w, h, guc) { g.globalAlpha = guc; g.drawImage(img, x / g.canvas.width * img.width, y / g.canvas.height * img.height, w / g.canvas.width * img.width, h / g.canvas.height * img.height, x, y, w, h); g.globalAlpha = 1; }
function bitir(c) { const t = new THREE.CanvasTexture(c); t.wrapS = THREE.ClampToEdgeWrapping; t.wrapT = THREE.RepeatWrapping; t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 8; return kopyaBirak(t); }
// yaya geçidi: saydam zemin üstünde beyaz çubuklar
export function gecitDokusu() { const c = document.createElement('canvas'); c.width = 256; c.height = 64; const g = c.getContext('2d'); for (let i = 0; i < 7; i++) { g.fillStyle = `rgba(232,230,224,${.84 + (i % 3) * .04})`; g.fillRect(9 + i * 35, 2, 20, 60); } for (let i = 0; i < 260; i++) { g.clearRect((i * 97) % 256, (i * 53) % 64, 1 + i % 2, 1 + i % 3); } const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 8; return kopyaBirak(t); }

// bordür ve kaldırımlar. al(x, z) zemin yüksekliği, ekle(geometri, malzeme adı, x, z)
export function kenarKur({ YOL, SOKAK, al, ekle, atla }) {
  // bütün asfalt parçaları: başka bir yolun içine düşen bordür çizilmez (kavşaklar açık kalır)
  const P = [], GZ = 32, IZ = new Map(), koy = s => { const x0 = Math.min(s[0], s[2]) - 6, x1 = Math.max(s[0], s[2]) + 6, z0 = Math.min(s[1], s[3]) - 6, z1 = Math.max(s[1], s[3]) + 6; for (let i = Math.floor(x0 / GZ); i <= Math.floor(x1 / GZ); i++) for (let j = Math.floor(z0 / GZ); j <= Math.floor(z1 / GZ); j++) { const k = i * 65536 + j; let a = IZ.get(k); if (!a) IZ.set(k, a = []); a.push(s); } };
  YOL.forEach((y, n) => { for (let i = 0; i + 1 < y.L.length; i++) koy([y.L[i][0], y.L[i][1], y.L[i + 1][0], y.L[i + 1][1], y.g / 2, 'y' + n]); });
  SOKAK.forEach(([e, c, a, b, g], n) => koy(e === 'z' ? [c, a, c, b, g / 2, 's' + n] : [a, c, b, c, g / 2, 's' + n]));
  const baskaYol = (x, z, ben, pay) => { for (const s of IZ.get(Math.floor(x / GZ) * 65536 + Math.floor(z / GZ)) || []) { if (s[5] === ben) continue; const dx = s[2] - s[0], dz = s[3] - s[1], l = dx * dx + dz * dz || 1, t = Math.max(0, Math.min(1, ((x - s[0]) * dx + (z - s[1]) * dz) / l)); if (Math.hypot(x - s[0] - dx * t, z - s[1] - dz * t) < s[4] + pay) return true; } return false; };
  // kesit: [yolun kenarından dışa uzaklık, yükseklik, u, yukarı bakma]
  const BORDUR = [[-.02, .05, .02, 0], [0, .15, .06, .75], [.26, .15, .17, 1], [.32, -.05, .175, .2]], KALDIRIM = [[-.02, .05, .02, 0], [0, .15, .06, .75], [.26, .15, .175, 1], [1.62, .15, .985, 1], [1.68, -.12, .99, .2]];
  const serit = (L, yan, yari, K) => { const V = [], N = [], U = [], I = [], m = K.length; let s = 0; L.forEach(([x, z, nx, nz], i) => { if (i) s += Math.hypot(x - L[i - 1][0], z - L[i - 1][1]); for (const [d, h, u, up] of K) { const t = (yari + d) * yan, X = x + nx * t, Z = z + nz * t, w = Math.sqrt(1 - up * up) * (d < .1 ? -yan : yan); V.push(X, al(X, Z) + h, Z); N.push(nx * w, up, nz * w); U.push(u, s / 2); } });
    for (let i = 0; i + 1 < L.length; i++) for (let k = 0; k + 1 < m; k++) { const a = i * m + k, b = a + m; yan > 0 ? I.push(a, a + 1, b, a + 1, b + 1, b) : I.push(a, b, a + 1, a + 1, b, b + 1); }
    const g = new THREE.BufferGeometry(); g.setAttribute('position', new THREE.Float32BufferAttribute(V, 3)); g.setAttribute('normal', new THREE.Float32BufferAttribute(N, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(U, 2)); g.setIndex(I); return g; };
  let say = 0; const kos = (pts, ben, yari, K, atlaI) => { for (const yan of [-1, 1]) { let L = []; const bit = () => { if (L.length > 1) { ekle(serit(L, yan, yari, K), 'kenar', L[0][0], L[0][1]); say++; } L = []; };
    pts.forEach((p, i) => { const X = p[0] + p[2] * (yari + .15) * yan, Z = p[1] + p[3] * (yari + .15) * yan; if (atlaI?.(i) || atla?.(X, Z) || baskaYol(X, Z, ben, .1)) { bit(); return; } L.push(p); if (L.length > 44) { bit(); L.push(p); } }); bit(); } };
  // sık örnekleme yalnız başka yola yakınken; düz kır yolunda 8 m
  const nokta = (L, ben, yari) => { const S = [], kay = []; for (let i = 0; i < L.length; i++) { const a = L[Math.max(0, i - 1)], b = L[Math.min(L.length - 1, i + 1)], l = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1, nx = -(b[1] - a[1]) / l, nz = (b[0] - a[0]) / l; S.push([L[i][0], L[i][1], nx, nz]); kay.push(i); if (i + 1 < L.length) { const q = L[i + 1], d = Math.hypot(q[0] - L[i][0], q[1] - L[i][1]); if (d > 1.2 && (baskaYol(L[i][0], L[i][1], ben, yari + d + 1) || baskaYol(q[0], q[1], ben, yari + d + 1))) { const n = Math.ceil(d / .8); for (let k = 1; k < n; k++) { S.push([L[i][0] + (q[0] - L[i][0]) * k / n, L[i][1] + (q[1] - L[i][1]) * k / n, nx, nz]); kay.push(i); } } } } return [S, kay]; };
  YOL.forEach((y, n) => { const kp = (y.k || []).map(([a, b]) => [a, b]), [S, kay] = nokta(y.L, 'y' + n, y.g / 2); kos(S, 'y' + n, y.g / 2, BORDUR, i => y.ic[kay[i]] === '1' || kp.some(([a, b]) => kay[i] >= a - 1 && kay[i] <= b)); });
  const G = []; SOKAK.forEach(([e, c, a, b, g, t], n) => { if (t) return; const L = [], m = Math.ceil((b - a) / 8); for (let i = 0; i <= m; i++) { const q = a + (b - a) * i / m; L.push(e === 'z' ? [c, q] : [q, c]); } const [S] = nokta(L, 's' + n, g / 2); kos(S, 's' + n, g / 2, KALDIRIM);
    // yaya geçidi: kesişen asfalt sokakların ağzında (yolun ortasından g/2 + 2,2 m)
    for (const [E, C, A, B, H, T] of SOKAK) if (!T && E !== e && C > a + 6 && C < b - 6 && c >= A - 1 && c <= B + 1 && (Math.round(C + c) & 1)) for (const s of [-1, 1]) G.push([e, c, C + s * (H / 2 + 2.2), g]); });
  for (const [e, c, q, g] of G) { const V = [], U = [], N = [], w = g / 2 - .3, d = 1.25; for (let i = 0; i <= 4; i++) for (const s of [-1, 1]) { const yn = -w + 2 * w * i / 4, X = e === 'z' ? c + yn : q + s * d, Z = e === 'z' ? q + s * d : c + yn; V.push(X, al(X, Z) + .085, Z); N.push(0, 1, 0); U.push(i / 4, (s + 1) / 2); } const I = []; for (let i = 0; i < 4; i++) { const k = i * 2; e === 'z' ? I.push(k, k + 1, k + 2, k + 2, k + 1, k + 3) : I.push(k, k + 2, k + 1, k + 2, k + 3, k + 1); } if (atla?.(e === 'z' ? c : q, e === 'z' ? q : c)) continue; const o = new THREE.BufferGeometry(); o.setAttribute('position', new THREE.Float32BufferAttribute(V, 3)); o.setAttribute('normal', new THREE.Float32BufferAttribute(N, 3)); o.setAttribute('uv', new THREE.Float32BufferAttribute(U, 2)); o.setIndex(I); ekle(o, 'gecit', V[0], V[2]); }
  return { bordur: say, gecit: G.length };
}
