// SON CEPHE – sunucudaki haritalar: çarpışma, görüş hattı, zemin yüksekliği ve yol bulma.
// Veri (sehir.json.gz, vadi.json.gz) oyunun kendi haritasından dökülür; tarayıcıdaki kutularla birebir aynıdır. haritaAl('vadi') ilk istekte yükler, sonra hazır verir.
'use strict';
const fs = require('fs'), path = require('path'), zlib = require('zlib');
const HARITA = ['sehir', 'vadi', 'arena'], HAZIR = {};
function haritaAl(ad) { if (!HARITA.includes(ad)) ad = 'sehir'; return HAZIR[ad] ||= kur(ad); }
// geçersiz (NaN, sonsuz) koordinat gelirse hesap yapılmaz ve nereden geldiği kayda geçer (saatte en çok 5)
let bzT = 0, bzN = 0; function bozuk(yer) { const s = Date.now(); if (s - bzT > 3600000) { bzT = s; bzN = 0; } if (++bzN <= 5) console.error('geçersiz koordinat', yer, new Error().stack.split('\n').slice(3, 7).join(' <')); }
function kur(ad) {
const D = JSON.parse(zlib.gunzipSync(fs.readFileSync(path.join(__dirname, ad + '.json.gz'))));
const X = D.X, Z = D.Z, N = D.kutu.length, B = new Float32Array(N * 6), MAT = new Uint8Array(N), RAY = new Uint8Array(N);
for (let i = 0; i < N; i++) { const k = D.kutu[i], j = i * 6; B[j] = k[0]; B[j + 1] = k[1]; B[j + 2] = k[2]; B[j + 3] = k[3]; B[j + 4] = k[4] == null ? -1 : k[4]; B[j + 5] = k[5]; MAT[i] = k[6]; RAY[i] = k[7]; }
const YOK_Y0 = new Uint8Array(N); for (let i = 0; i < N; i++) YOK_Y0[i] = D.kutu[i][4] == null ? 1 : 0;
// ---- ızgara (8 m hücre), sıkıştırılmış satır düzeni
const H = 8, GW = Math.ceil((2 * X + 80) / H), GH = Math.ceil((2 * Z + 80) / H), OX = X + 40, OZ = Z + 40;
const sin = (v, a, b) => v < a ? a : v > b ? b : v, SN = Number.isFinite;
// hücre numarası ızgaranın en çok 2 hücre dışına taşar: 1e17 ya da Infinity gelirse "b++" büyümez, döngü hiç bitmezdi (sunucu donması)
const hx = x => sin(Math.floor((x + OX) / H), -2, GW + 1), hz = z => sin(Math.floor((z + OZ) / H), -2, GH + 1);
function izgara(n, kut) { const say = new Uint32Array(GW * GH + 1); const gez = f => { for (let i = 0; i < n; i++) { const [a, b, c, d] = kut(i); for (let z = sin(hz(c), 0, GH - 1); z <= sin(hz(d), 0, GH - 1); z++) for (let x = sin(hx(a), 0, GW - 1); x <= sin(hx(b), 0, GW - 1); x++) f(z * GW + x, i); } };
  gez(h => say[h + 1]++); for (let i = 1; i < say.length; i++) say[i] += say[i - 1]; const yer = say.slice(), L = new Uint32Array(say[say.length - 1]); gez((h, i) => { L[yer[h]++] = i; }); return { say, L }; }
const G = izgara(N, i => [B[i * 6], B[i * 6 + 1], B[i * 6 + 2], B[i * 6 + 3]]), KAT = D.kat.map(k => k[4] === 'h' ? { x0: k[0], x1: k[1], z0: k[2], z1: k[3], n: k[5], a: k[6], hf: Float32Array.from(k[7]) } : k.length === 5 ? { x0: k[0], x1: k[1], z0: k[2], z1: k[3], y: k[4] } : { x0: k[0], x1: k[1], z0: k[2], z1: k[3], axis: k[4], y0: k[5], y1: k[6] }), F = izgara(KAT.length, i => [KAT[i].x0, KAT[i].x1, KAT[i].z0, KAT[i].z1]);
const TEPE = KAT.filter(f => f.hf), yama = (f, x, z) => { const u = sin((x - f.x0) / f.a, 0, f.n - 1.001), v = sin((z - f.z0) / f.a, 0, f.n - 1.001), i = u | 0, j = v | 0, a = u - i, b = v - j, k = j * f.n + i, H = f.hf; return (H[k] * (1 - a) + H[k + 1] * a) * (1 - b) + (H[k + f.n] * (1 - a) + H[k + f.n + 1] * a) * b; }; // tepe: istemcideki yama() ile aynı hesap
const tepeY = (x, z) => { let g = 0; for (const f of TEPE) if (x >= f.x0 && x <= f.x1 && z >= f.z0 && z <= f.z1) g = Math.max(g, yama(f, x, z)); return g; };
const SU = D.su, suda = (x, z) => { if (!SU) return false; const [n, a, s] = SU, i = Math.floor((x + X) / a), j = Math.floor((z + Z) / a); return i < 0 || j < 0 || i >= n || j >= n || s[j * n + i] === '1'; };
function zemin(x, z, y) { let g = 0; const a = hx(x), b = hz(z); if (a < 0 || b < 0 || a >= GW || b >= GH) return 0; const h = b * GW + a;
  for (let q = F.say[h]; q < F.say[h + 1]; q++) { const f = KAT[F.L[q]]; if (x < f.x0 || x > f.x1 || z < f.z0 || z > f.z1) continue; const t = f.hf ? yama(f, x, z) : f.axis ? f.y0 + (f.y1 - f.y0) * sin(f.axis === 'x' ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0), 0, 1) : f.y; if (t <= y + 0.45 && t > g) g = t; } return g; }
function dolu(x, z, r = 0.4) { for (let b = hz(z - r); b <= hz(z + r); b++) for (let a = hx(x - r); a <= hx(x + r); a++) { if (a < 0 || b < 0 || a >= GW || b >= GH) continue; const h = b * GW + a; for (let q = G.say[h]; q < G.say[h + 1]; q++) { const j = G.L[q] * 6; if (x > B[j] - r && x < B[j + 1] + r && z > B[j + 2] - r && z < B[j + 3] + r) return true; } } return false; }
function engel(x, z, r = 0.4, y = 0) { for (let b = hz(z - r); b <= hz(z + r); b++) for (let a = hx(x - r); a <= hx(x + r); a++) { if (a < 0 || b < 0 || a >= GW || b >= GH) continue; const h = b * GW + a; for (let q = G.say[h]; q < G.say[h + 1]; q++) { const i = G.L[q], j = i * 6; if (!RAY[i] && B[j + 5] > y + 0.12 && !(!YOK_Y0[i] && B[j + 4] > y + 0.7) && x > B[j] - r && x < B[j + 1] + r && z > B[j + 2] - r && z < B[j + 3] + r) return true; } } return false; } // istemcideki engelY
function yuksekSay(x, z, r) { const S = new Set(); for (let b = hz(z - r); b <= hz(z + r); b++) for (let a = hx(x - r); a <= hx(x + r); a++) { if (a < 0 || b < 0 || a >= GW || b >= GH) continue; const h = b * GW + a; for (let q = G.say[h]; q < G.say[h + 1]; q++) { const i = G.L[q], j = i * 6; if (B[j + 5] > 1.2 && B[j + 1] > x - r && B[j] < x + r && B[j + 3] > z - r && B[j + 2] < z + r) S.add(i); } } return S; }
// dairesel itme (istemcideki collide ile aynı)
function it(p, r, y = 0) { if (!SN(p.x) || !SN(p.z)) { p.x = SN(p.ix) ? p.ix : 0; p.z = SN(p.iz) ? p.iz : 0; bozuk('it'); } for (let b = hz(p.z - r); b <= hz(p.z + r); b++) for (let a = hx(p.x - r); a <= hx(p.x + r); a++) { if (a < 0 || b < 0 || a >= GW || b >= GH) continue; const h = b * GW + a;
    for (let q = G.say[h]; q < G.say[h + 1]; q++) { const i = G.L[q], j = i * 6; if (RAY[i] || y > B[j + 5] - 0.3 || (!YOK_Y0[i] && y + 1.6 < B[j + 4])) continue; const cx = sin(p.x, B[j], B[j + 1]), cz = sin(p.z, B[j + 2], B[j + 3]), dx = p.x - cx, dz = p.z - cz, d2 = dx * dx + dz * dz;
      if (d2 < r * r) { if (d2 > 1e-6) { const d = Math.sqrt(d2); p.x = cx + dx / d * r; p.z = cz + dz / d * r; } else { const l = p.x - B[j], o = B[j + 1] - p.x, t = p.z - B[j + 2], u = B[j + 3] - p.z, m = Math.min(l, o, t, u); if (m === l) p.x = B[j] - r; else if (m === o) p.x = B[j + 1] + r; else if (m === t) p.z = B[j + 2] - r; else p.z = B[j + 3] + r; } } } }
  p.x = sin(p.x, -X + 1, X - 1); p.z = sin(p.z, -Z + 1, Z - 1); return p; }
const damga = new Uint32Array(N); let dn = 0; const sonIsin = { t: 0, i: -1 };
function isin(ox, oy, oz, dx, dy, dz, enCok) { // ilk engelin uzaklığı
  let en = enCok, kim = -1; if (dn >= 4294967295) { damga.fill(0); dn = 0; } const st = ++dn; let gx = hx(ox), gz = hz(oz); const sx = dx > 0 ? 1 : -1, sz = dz > 0 ? 1 : -1, ax = Math.abs(dx), az = Math.abs(dz), tdx = ax > 1e-9 ? H / ax : Infinity, tdz = az > 1e-9 ? H / az : Infinity;
  let tmx = ax > 1e-9 ? (sx > 0 ? (gx + 1) * H - (ox + OX) : ox + OX - gx * H) / ax : Infinity, tmz = az > 1e-9 ? (sz > 0 ? (gz + 1) * H - (oz + OZ) : oz + OZ - gz * H) / az : Infinity, tc = 0;
  while (tc <= en) { if (gx < 0 || gz < 0 || gx >= GW || gz >= GH) break; const h = gz * GW + gx;
    for (let q = G.say[h]; q < G.say[h + 1]; q++) { const i = G.L[q]; if (damga[i] === st) continue; damga[i] = st; const j = i * 6; let t0 = 0, t1 = en;
      if (ax < 1e-8) { if (ox < B[j] || ox > B[j + 1]) continue; } else { let a = (B[j] - ox) / dx, c = (B[j + 1] - ox) / dx; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
      if (az < 1e-8) { if (oz < B[j + 2] || oz > B[j + 3]) continue; } else { let a = (B[j + 2] - oz) / dz, c = (B[j + 3] - oz) / dz; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
      if (Math.abs(dy) < 1e-8) { if (oy < B[j + 4] || oy > B[j + 5]) continue; } else { let a = (B[j + 4] - oy) / dy, c = (B[j + 5] - oy) / dy; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
      if (t0 < en) { en = t0; kim = i; } }
    if (tmx < tmz) { tc = tmx; tmx += tdx; gx += sx; } else { tc = tmz; tmz += tdz; gz += sz; } }
  if (dy < 0) { const t = -oy / dy; if (t < en) { en = t; kim = -2; } } sonIsin.t = en; sonIsin.i = kim; return en; }
function gorur(ax, ay, az, bx, by, bz, pay = 0.3) { const dx = bx - ax, dy = by - ay, dz = bz - az, L = Math.hypot(dx, dy, dz); if (L < 0.01) return true; return isin(ax, ay, az, dx / L, dy / L, dz / L, L) >= L - pay; }

// ---------------------------------------------------------------- yol bulma
// İnce ızgara 0,5 m (kapılardan geçilir), kaba ızgara 4 m (sokaklar). Kısa merdivenler kapalı sayılır: botlar zemin katta gezer.
const S = 0.5, FW = Math.ceil(2 * X / S), FH = Math.ceil(2 * Z / S), ince = new Uint8Array(FW * FH), KS = 4, KW = Math.ceil(2 * X / KS), KH = Math.ceil(2 * Z / KS), kaba = new Uint8Array(KW * KH);
{ const boya = (x0, x1, z0, z1) => { const a = sin(Math.ceil((x0 + X) / S - 0.5), 0, FW), b = sin(Math.floor((x1 + X) / S - 0.5), -1, FW - 1), c = sin(Math.ceil((z0 + Z) / S - 0.5), 0, FH), d = sin(Math.floor((z1 + Z) / S - 0.5), -1, FH - 1); for (let z = c; z <= d; z++) ince.fill(1, z * FW + a, z * FW + b + 1); }, R = 0.34;
  for (let i = 0; i < N; i++) { const j = i * 6, ty = TEPE.length ? tepeY((B[j] + B[j + 1]) / 2, (B[j + 2] + B[j + 3]) / 2) : 0; if (RAY[i] || B[j + 5] < ty + 0.42 || B[j + 4] > ty + 1.65) continue; boya(B[j] - R, B[j + 1] + R, B[j + 2] - R, B[j + 3] + R); } for (const f of KAT) if (f.axis && Math.abs(f.y1 - f.y0) > 0.5 && Math.min(f.y0, f.y1) < 1.65) boya(f.x0, f.x1, f.z0, f.z1);
  if (SU) for (let z = 0; z < FH; z += 2) for (let x = 0; x < FW; x += 2) if (suda((x + 1) * S - X, (z + 1) * S - Z)) { ince.fill(1, z * FW + x, z * FW + x + 2); if (z + 1 < FH) ince.fill(1, (z + 1) * FW + x, (z + 1) * FW + x + 2); } // botlar denize girmez
  for (let z = 0; z < KH; z++) for (let x = 0; x < KW; x++) { let bos = 1; for (let k = 0; k < 8 && bos; k++) for (let m = 0; m < 8; m++) { const a = x * 8 + m, b = z * 8 + k; if (a >= FW || b >= FH || ince[b * FW + a]) { bos = 0; break; } } kaba[z * KW + x] = bos ? 0 : 1; } }
const yurunur = (x, z) => { const a = Math.floor((x + X) / S), b = Math.floor((z + Z) / S); return a >= 0 && b >= 0 && a < FW && b < FH && !ince[b * FW + a]; };
// A*: ikili yığın; damgalı diziler her aramada sıfırlanmaz
function kurucu(W, HH, yer, adim) { const n = W * HH, g = new Float32Array(n), gel = new Int32Array(n), dm = new Uint32Array(n), kap = new Uint32Array(n); let st = 0; const yg = [], yf = [];
  const it2 = (v, f) => { let i = yg.length; yg.push(v); yf.push(f); while (i > 0) { const u = (i - 1) >> 1; if (yf[u] <= f) break; yg[i] = yg[u]; yf[i] = yf[u]; i = u; } yg[i] = v; yf[i] = f; };
  const cek = () => { const v = yg[0], s = yg.pop(), sf = yf.pop(), m = yg.length; if (m) { let i = 0; for (;;) { let c = 2 * i + 1; if (c >= m) break; if (c + 1 < m && yf[c + 1] < yf[c]) c++; if (yf[c] >= sf) break; yg[i] = yg[c]; yf[i] = yf[c]; i = c; } yg[i] = s; yf[i] = sf; } return v; };
  return (a, b, sinir) => { st++; yg.length = yf.length = 0; const bx = b % W, bz = (b / W) | 0, hh = v => { const dx = Math.abs(v % W - bx), dz = Math.abs(((v / W) | 0) - bz); return (dx + dz - 0.586 * Math.min(dx, dz)) * 1.02; }; g[a] = 0; gel[a] = -1; dm[a] = st; it2(a, hh(a)); let say = 0, enY = a, enH = hh(a);
    while (yg.length && say++ < sinir) { const v = cek(); if (kap[v] === st) continue; kap[v] = st; if (v === b) { enY = b; enH = 0; break; } const h0 = hh(v); if (h0 < enH) { enH = h0; enY = v; } const vx = v % W, vz = (v / W) | 0;
      for (let k = 0; k < 8; k++) { const dx = [1, -1, 0, 0, 1, 1, -1, -1][k], dz = [0, 0, 1, -1, 1, -1, 1, -1][k], x = vx + dx, z = vz + dz; if (x < 0 || z < 0 || x >= W || z >= HH) continue; const w = z * W + x; if (yer[w] || kap[w] === st) continue; if (k > 3 && (yer[vz * W + x] || yer[z * W + vx])) continue; const c = g[v] + (k > 3 ? 1.414 : 1); if (dm[w] !== st || c < g[w]) { g[w] = c; gel[w] = v; dm[w] = st; it2(w, c + hh(w)); } } }
    const Y = []; for (let v = enY, n = 0; v >= 0 && n < sinir + 2; v = gel[v], n++) Y.push([(v % W + 0.5) * adim - X, (((v / W) | 0) + 0.5) * adim - Z]); return { yol: Y.reverse(), tam: enY === b }; }; }
const araInce = kurucu(FW, FH, ince, S), araKaba = kurucu(KW, KH, kaba, KS);
function enYakin(yer, W, HH, x, z, r) { x = sin(x, 0, W - 1); z = sin(z, 0, HH - 1); if (!yer[z * W + x]) return z * W + x; for (let k = 1; k <= r; k++) for (let i = -k; i <= k; i++) for (const [a, b] of [[x + i, z - k], [x + i, z + k], [x - k, z + i], [x + k, z + i]]) if (a >= 0 && b >= 0 && a < W && b < HH && !yer[b * W + a]) return b * W + a; return -1; }
const acikMi = (x0, z0, x1, z1) => { const L = Math.hypot(x1 - x0, z1 - z0), n = Math.ceil(L / 0.35); for (let i = 1; i <= n; i++) if (!yurunur(x0 + (x1 - x0) * i / n, z0 + (z1 - z0) * i / n)) return false; return true; };
function duzelt(Y) { if (Y.length < 3) return Y; const o = [Y[0]]; let i = 0; while (i < Y.length - 1) { let j = Math.min(Y.length - 1, i + 24); while (j > i + 1 && !acikMi(Y[i][0], Y[i][1], Y[j][0], Y[j][1])) j--; o.push(Y[j]); i = j; } return o; }
// kısa mesafe: ince ızgara; uzun mesafe: sokaklardan kaba yol
function yol(x0, z0, x1, z1) { if (!SN(x0) || !SN(z0) || !SN(x1) || !SN(z1)) { bozuk('yol'); return null; } const L = Math.hypot(x1 - x0, z1 - z0); if (L < 45 || D.ince) { const a = enYakin(ince, FW, FH, Math.floor((x0 + X) / S), Math.floor((z0 + Z) / S), 4), b = enYakin(ince, FW, FH, Math.floor((x1 + X) / S), Math.floor((z1 + Z) / S), 6); if (a < 0 || b < 0) return null; const q = araInce(a, b, D.ince ? 26000 : 9000); return q.yol.length > 1 ? { yol: duzelt(q.yol), tam: q.tam } : null; }
  const a = enYakin(kaba, KW, KH, Math.floor((x0 + X) / KS), Math.floor((z0 + Z) / KS), 5), b = enYakin(kaba, KW, KH, Math.floor((x1 + X) / KS), Math.floor((z1 + Z) / KS), 5); if (a < 0 || b < 0) return null; const q = araKaba(a, b, 14000); return q.yol.length > 1 ? { yol: duzelt(q.yol), tam: q.tam, kaba: true } : null; }
const yakinBos = (x, z, r = 12) => { if (!SN(x) || !SN(z)) { bozuk('yakinBos'); return null; } const v = enYakin(ince, FW, FH, Math.floor((x + X) / S), Math.floor((z + Z) / S), r); return v < 0 ? null : { x: (v % FW + 0.5) * S - X, z: (Math.floor(v / FW) + 0.5) * S - Z }; };
D.kutu = null; const ganimet = D.ganimet; return { ad, X, Z, dogus: D.dogus || null, inis: D.inis || null, dis: D.dis, gunduz: !!D.gunduz, bolge: !!D.bolge || ad === 'sehir', engel, suda, yer: (x, z) => zemin(x, z, tepeY(x, z)), mat: D.mat, MAT, ganimet, evNokta: ganimet.filter(g => g[1] < 0.6 && yurunur(g[0], g[2])), yolX: D.yolX, yolZ: D.yolZ, arac: D.arac, zemin, dolu, it, isin, sonIsin, gorur, yol, yurunur, yakinBos, yuksekSay, B }; }
module.exports = { ...haritaAl('sehir'), haritaAl, HARITA };
