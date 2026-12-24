// SON CEPHE – sunucudaki büyük haritalar (8×8 km Yıkık Şehir, 2×2 km Yeşil Vadi).
// harita.js ile aynı işlevleri verir; yer yüksekliği, su, ağaç, kaya, enkaz ve köprü tarayıcıyla AYNI dosyadan gelir (buyuk/arazi.mjs).
// Yol ızgarası bütün harita için hazır tutulmaz: 64 metrelik kareler gerektikçe kurulur, uzun süre kullanılmayan atılır.
'use strict';
const fs = require('fs'), path = require('path'), zlib = require('zlib');
const YER = path.join(__dirname, 'buyuk'), oku = a => fs.readFileSync(path.join(YER, a)), ac = a => JSON.parse(zlib.gunzipSync(oku(a)));
const sin = (v, a, b) => v < a ? a : v > b ? b : v, SN = Number.isFinite, UP = 12;
const AYAR = {
  sehir: { cek: 1, hiz: 110, dropSon: 1560, inis: [[0,-30,0],[-200,180,1.6],[220,-400,3.1],[20,660,0],[-2350,-2350,0.79],[-420,3180,3.01],[2480,-2720,-0.74],[780,-2380,-0.32],[2450,2250,-2.31],[-2620,300,1.68],[1480,-760,-1.1],[-1500,1500,2.36],[2820,-520,-1.39],[-900,-2820,0.31],[1330,1250,-2.33],[-2900,-950,1.25],[-2350,2420,2.37],[1180,2780,-2.74],[-1330,-1230,0.82]] },
  vadi: { hiz: 58, inis: [[60,60,-2.36],[-120,-520,0.23],[-560,120,1.78],[-640,720,2.41],[330,690,-2.7],[470,-590,-0.67],[-640,-480,0.93],[690,80,-1.69],[-200,440,2.71],[700,520,-2.21]] } }; // oyundaki haritalar.js ile aynı sayılar
let bzT = 0, bzN = 0; function bozuk(yer) { const s = Date.now(); if (s - bzT > 3600000) { bzT = s; bzN = 0; } if (++bzN <= 5) console.error('geçersiz koordinat', yer, new Error().stack.split('\n').slice(3, 7).join(' <')); }

function kurBuyuk(ad, M) { // M: arazi.mjs (yüklenmiş)
const AY = AYAR[ad], J = JSON.parse(oku(ad + '.json')), A = M.araziAc(J, oku(ad + '.bin')), X = J.W / 2, Z = X, EV = ac(ad + '_ev.json.gz'), C = AY.cek ? ac('sehir_cek.json.gz') : null;
const mat = [...(C ? C.mat : []), 'beton', 'tahta', 'metal', 'toprak', 'agac'].filter((m, i, L) => L.indexOf(m) === i), mNo = Object.fromEntries(mat.map((m, i) => [m, i]));
// ---- kutular. TUR: 0 her şeyi durdurur · 1 yalnız mermiyi (cam, ince parça) · 2 yalnız yürüyeni (çit: aralarından mermi geçer)
let N = 0, B = new Float32Array(6 * 200000), MAT = new Uint8Array(200000), RAY = new Uint8Array(200000);
const koy = (x0, x1, z0, z1, y0, h, m, r) => { if (N === MAT.length) { const b = new Float32Array(B.length * 2), k = new Uint8Array(MAT.length * 2), q = new Uint8Array(MAT.length * 2); b.set(B); k.set(MAT); q.set(RAY); B = b; MAT = k; RAY = q; } const j = N * 6; B[j] = x0; B[j + 1] = x1; B[j + 2] = z0; B[j + 3] = z1; B[j + 4] = y0; B[j + 5] = h; MAT[N] = m; RAY[N++] = r; };
if (C) for (const k of C.kutu) { if (k[5] > 6 && (k[0] < -409 && k[1] < -408 || k[0] > 408 && k[1] > 409 || k[2] < -899 && k[3] < -898 || k[2] > 898 && k[3] > 899) && Math.max(k[1] - k[0], k[3] - k[2]) > 200) continue; /* eski şehrin sınır duvarı: yeni haritada yok */ koy(k[0], k[1], k[2], k[3], k[4] == null ? UP - 2 : k[4] + UP, k[5] + UP, mNo[C.mat[k[6]]], k[7] ? 1 : 0); }
{ const m = EV.mat.map(q => mNo[q]); for (const k of EV.kutu) koy(k[0], k[1], k[2], k[3], k[4], k[5], m[k[6]], k[7] ? 1 : 0); }
{ const it = b => koy(b.x0, b.x1, b.z0, b.z1, b.y0, b.h, mNo[b.mat] ?? 0, b.cit ? 2 : b.gec ? 1 : 0); for (let j = 0; j < A.DN; j++) for (let i = 0; i < A.DN; i++) A.dogaKutu(i, j, it); for (const e of J.ENKAZ) A.enkazKutu(e, it); for (const o of J.OZEL) A.ozelKutu(o, it); for (const c of J.CIT) A.citKutu(c, it); for (const k of A.KOP) A.kopruKutu(k, it); for (const t of A.TUN) A.tunelKutu(t, it, 1); }
B = B.slice(0, N * 6); MAT = MAT.slice(0, N); RAY = RAY.slice(0, N);
// ---- ızgara (8 m hücre), sıkıştırılmış satır düzeni
const H = 8, GW = Math.ceil((2 * X + 80) / H), GH = GW, OX = X + 40, OZ = OX;
const hx = x => sin(Math.floor((x + OX) / H), -2, GW + 1), hz = z => sin(Math.floor((z + OZ) / H), -2, GH + 1);
function izgara(n, kut) { const say = new Uint32Array(GW * GH + 1); const gez = f => { for (let i = 0; i < n; i++) { const q = kut(i); for (let z = sin(hz(q[2]), 0, GH - 1); z <= sin(hz(q[3]), 0, GH - 1); z++) for (let x = sin(hx(q[0]), 0, GW - 1); x <= sin(hx(q[1]), 0, GW - 1); x++) f(z * GW + x, i); } };
  gez(h => say[h + 1]++); for (let i = 1; i < say.length; i++) say[i] += say[i - 1]; const yer = say.slice(), L = new Uint32Array(say[say.length - 1]); gez((h, i) => { L[yer[h]++] = i; }); return { say, L }; }
const kb = [0, 0, 0, 0], G = izgara(N, i => { const j = i * 6; kb[0] = B[j]; kb[1] = B[j + 1]; kb[2] = B[j + 2]; kb[3] = B[j + 3]; return kb; });
const KAT = []; if (C) for (const k of C.kat) KAT.push(k.length === 5 ? { x0: k[0], x1: k[1], z0: k[2], z1: k[3], y: k[4] + UP } : { x0: k[0], x1: k[1], z0: k[2], z1: k[3], axis: k[4], y0: k[5] + UP, y1: k[6] + UP }); for (const k of EV.kat) KAT.push(k.length === 5 ? { x0: k[0], x1: k[1], z0: k[2], z1: k[3], y: k[4] } : { x0: k[0], x1: k[1], z0: k[2], z1: k[3], axis: k[4], y0: k[5], y1: k[6] }); for (const o of J.OZEL) if (o.t !== 'kale') KAT.push({ x0: o.x - o.w / 2, x1: o.x + o.w / 2, z0: o.z - o.d / 2, z1: o.z + o.d / 2, y: o.y + .1 });
const F = izgara(KAT.length, i => { const k = KAT[i]; kb[0] = k.x0; kb[1] = k.x1; kb[2] = k.z0; kb[3] = k.z1; return kb; });
const taban = (x, z) => A.yer(x, z), tabanY = (x, z, y) => A.yerY(x, z, y), suda = (x, z) => A.suda(x, z) && A.kopruY(x, z) < -90;
function zemin(x, z, y) { if (!SN(x) || !SN(z)) return 0; let g = A.yerY(x, z, y); const a = hx(x), b = hz(z); if (a < 0 || b < 0 || a >= GW || b >= GH) return g; const h = b * GW + a;
  for (let q = F.say[h]; q < F.say[h + 1]; q++) { const f = KAT[F.L[q]]; if (x < f.x0 || x > f.x1 || z < f.z0 || z > f.z1) continue; const t = f.axis ? f.y0 + (f.y1 - f.y0) * sin(f.axis === 'x' ? (x - f.x0) / (f.x1 - f.x0) : (z - f.z0) / (f.z1 - f.z0), 0, 1) : f.y; if (t <= y + 0.45 && t > g) g = t; } return g; }
const yer = (x, z) => zemin(x, z, taban(x, z));
// f(i, j): hücredeki kutular; true dönerse durur
function yakinda(x, z, r, f) { for (let b = hz(z - r); b <= hz(z + r); b++) for (let a = hx(x - r); a <= hx(x + r); a++) { if (a < 0 || b < 0 || a >= GW || b >= GH) continue; const h = b * GW + a; for (let q = G.say[h]; q < G.say[h + 1]; q++) if (f(G.L[q], G.L[q] * 6)) return true; } return false; }
const icte = (j, x, z, r) => x > B[j] - r && x < B[j + 1] + r && z > B[j + 2] - r && z < B[j + 3] + r;
const dolu = (x, z, r = .4) => yakinda(x, z, r, (i, j) => icte(j, x, z, r));
const engel = (x, z, r = .4, y = 0) => yakinda(x, z, r, (i, j) => RAY[i] !== 1 && B[j + 5] > y + .12 && B[j + 4] <= y + .7 && icte(j, x, z, r));
const citte = (x, z, y) => yakinda(x, z, .3, (i, j) => RAY[i] === 2 && Math.abs(B[j + 4] - y) < 1.2 && icte(j, x, z, .28));
function yuksekSay(x, z, r) { const S = new Set(), g = taban(x, z); yakinda(x, z, r, (i, j) => { if (B[j + 5] > g + 1.2 && icte(j, x, z, r)) S.add(i); }); return S; }
// dairesel itme (istemcideki collide ile aynı); botlar çitin üstünden atlar (bot.js), bu yüzden çit itmez
function it(p, r, y = 0) { if (!SN(p.x) || !SN(p.z)) { p.x = SN(p.ix) ? p.ix : 0; p.z = SN(p.iz) ? p.iz : 0; bozuk('it'); }
  yakinda(p.x, p.z, r, (i, j) => { if (RAY[i] || y > B[j + 5] - .3 || y + 1.6 < B[j + 4]) return; const cx = sin(p.x, B[j], B[j + 1]), cz = sin(p.z, B[j + 2], B[j + 3]), dx = p.x - cx, dz = p.z - cz, d2 = dx * dx + dz * dz;
    if (d2 < r * r) { if (d2 > 1e-6) { const d = Math.sqrt(d2); p.x = cx + dx / d * r; p.z = cz + dz / d * r; } else { const l = p.x - B[j], o = B[j + 1] - p.x, t = p.z - B[j + 2], u = B[j + 3] - p.z, m = Math.min(l, o, t, u); if (m === l) p.x = B[j] - r; else if (m === o) p.x = B[j + 1] + r; else if (m === t) p.z = B[j + 2] - r; else p.z = B[j + 3] + r; } } });
  p.x = sin(p.x, -X + 1, X - 1); p.z = sin(p.z, -Z + 1, Z - 1); return p; }
const damga = new Uint32Array(N); let dn = 0; const sonIsin = { t: 0, i: -1 };
function isin(ox, oy, oz, dx, dy, dz, enCok) { // ilk engelin uzaklığı: önce kutular, sonra arazi
  let en = enCok, kim = -1; if (dn >= 4294967295) { damga.fill(0); dn = 0; } const st = ++dn; let gx = hx(ox), gz = hz(oz); const sx = dx > 0 ? 1 : -1, sz = dz > 0 ? 1 : -1, ax = Math.abs(dx), az = Math.abs(dz), tdx = ax > 1e-9 ? H / ax : Infinity, tdz = az > 1e-9 ? H / az : Infinity;
  let tmx = ax > 1e-9 ? (sx > 0 ? (gx + 1) * H - (ox + OX) : ox + OX - gx * H) / ax : Infinity, tmz = az > 1e-9 ? (sz > 0 ? (gz + 1) * H - (oz + OZ) : oz + OZ - gz * H) / az : Infinity, tc = 0;
  while (tc <= en) { if (gx < 0 || gz < 0 || gx >= GW || gz >= GH) break; const h = gz * GW + gx;
    for (let q = G.say[h]; q < G.say[h + 1]; q++) { const i = G.L[q]; if (damga[i] === st) continue; damga[i] = st; if (RAY[i] === 2) continue; const j = i * 6; let t0 = 0, t1 = en;
      if (ax < 1e-8) { if (ox < B[j] || ox > B[j + 1]) continue; } else { let a = (B[j] - ox) / dx, c = (B[j + 1] - ox) / dx; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
      if (az < 1e-8) { if (oz < B[j + 2] || oz > B[j + 3]) continue; } else { let a = (B[j + 2] - oz) / dz, c = (B[j + 3] - oz) / dz; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
      if (Math.abs(dy) < 1e-8) { if (oy < B[j + 4] || oy > B[j + 5]) continue; } else { let a = (B[j + 4] - oy) / dy, c = (B[j + 5] - oy) / dy; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
      if (t0 < en) { en = t0; kim = i; } }
    if (tmx < tmz) { tc = tmx; tmx += tdx; gx += sx; } else { tc = tmz; tmz += tdz; gz += sz; } }
  if (Math.abs(ox) < X && Math.abs(oz) < Z) { const t = A.isin(ox, oy, oz, dx, dy, dz, en); if (t < en) { en = t; kim = -2; } } sonIsin.t = en; sonIsin.i = kim; return en; }
function gorur(ax, ay, az, bx, by, bz, pay = .3) { const dx = bx - ax, dy = by - ay, dz = bz - az, L = Math.hypot(dx, dy, dz); if (L < .01) return true; return isin(ax, ay, az, dx / L, dy / L, dz / L, L) >= L - pay; }

// ---------------------------------------------------------------- yol bulma
// Kaba ızgara (4 m) bütün harita için bir kez kurulur: 1 = kutu var, 2 = su ya da çok dik yer. İnce ızgara (0,5 m) 64 metrelik karelerde, gerektikçe.
const S = .5, KS = 4, KW = 2 * X / KS, kaba = new Uint8Array(KW * KW), R = .34;
// Tünelde yol ızgarası tepenin üstünü değil tünelin içini gösterir: duvarlar engeldir, botlar tepeye çıkmadan içinden geçer.
const engelMi = i => { const j = i * 6; if (RAY[i]) return false; const mx = (B[j] + B[j + 1]) / 2, mz = (B[j + 2] + B[j + 3]) / 2, tn = A.tunBul(mx, mz), t = tn && B[j + 4] < tn.m ? tn.y : taban(mx, mz); return B[j + 5] >= t + .42 && B[j + 4] <= t + 1.65; };
const ENG = new Uint8Array(N), KENG = new Uint8Array(KAT.length); { for (let i = 0; i < N; i++) { if (!engelMi(i)) continue; const j = i * 6, mx = (B[j] + B[j + 1]) / 2, mz = (B[j + 2] + B[j + 3]) / 2; ENG[i] = 1; if (A.kopruY(mx, mz) > -90) continue; { const t = A.tunBul(mx, mz); if (t && A.tunYan(t, mx, mz) < t.g) continue; } /* tünel siperlerinin yanından geçilir: 4 metrelik kaba ızgarayı kapatmaz */ const a = sin(Math.floor((B[j] - R + X) / KS), 0, KW - 1), b = sin(Math.floor((B[j + 1] + R + X) / KS), 0, KW - 1), c = sin(Math.floor((B[j + 2] - R + Z) / KS), 0, KW - 1), d = sin(Math.floor((B[j + 3] + R + Z) / KS), 0, KW - 1); for (let z = c; z <= d; z++) for (let x = a; x <= b; x++) kaba[z * KW + x] |= 1; }
  KAT.forEach((f, i) => { if (!f.axis || Math.abs(f.y1 - f.y0) <= .5) return; const t = taban((f.x0 + f.x1) / 2, (f.z0 + f.z1) / 2); if (Math.min(f.y0, f.y1) < t + 1.65) KENG[i] = 1; });
  for (let z = 0, k = 0; z < KW; z++) for (let x = 0; x < KW; x++, k++) { const wx = (x + .5) * KS - X, wz = (z + .5) * KS - Z, h = A.al(wx, wz); if (h < A_SU || (h > 3 && A.egim(wx, wz) > 1.05 && !A.tunBul(wx, wz))) { const y = A.kopruY(wx, wz); if (y < -90 || !kopruOrta(wx, wz)) kaba[k] |= 2; } } }
function kopruOrta(x, z) { for (const k of A.KOP) { const t = (x - k.ax) * k.ux + (z - k.az) * k.uz, s = (x - k.ax) * -k.uz + (z - k.az) * k.ux; if (t >= 0 && t <= k.L && Math.abs(s) < 3.4) return true; } return false; }
const KN = 128, KW6 = 2 * X / 64 | 0, KW7 = Math.ceil(2 * X / 64), kare = new Map(), KARE_COK = 900; // bir kare 16 KB: en çok ~15 MB
function kareAl(a, b) { const no = b * KW7 + a; let k = kare.get(no); if (k) { kare.delete(no); kare.set(no, k); return k; } k = new Uint8Array(KN * KN); const x0 = a * 64 - X, z0 = b * 64 - Z, boya = (p, q, r, s) => { const u = Math.max(0, Math.ceil((p - x0) / S - .5)), v = Math.min(KN - 1, Math.floor((q - x0) / S - .5)), w = Math.max(0, Math.ceil((r - z0) / S - .5)), y = Math.min(KN - 1, Math.floor((s - z0) / S - .5)); if (u > v) return; for (let z = w; z <= y; z++) k.fill(1, z * KN + u, z * KN + v + 1); };
  for (let z = hz(z0 - 1); z <= hz(z0 + 65); z++) for (let x = hx(x0 - 1); x <= hx(x0 + 65); x++) { if (x < 0 || z < 0 || x >= GW || z >= GH) continue; const h = z * GW + x; for (let q = G.say[h]; q < G.say[h + 1]; q++) { const i = G.L[q], j = i * 6; if (ENG[i]) boya(B[j] - R, B[j + 1] + R, B[j + 2] - R, B[j + 3] + R); } for (let q = F.say[h]; q < F.say[h + 1]; q++) if (KENG[F.L[q]]) { const f = KAT[F.L[q]]; boya(f.x0, f.x1, f.z0, f.z1); } }
  for (let j = 0; j < 16; j++) for (let i = 0; i < 16; i++) { const wx = x0 + i * 4, wz = z0 + j * 4; let su = 0; for (let v = -4; v <= 8 && !su; v += 4) for (let u = -4; u <= 8 && !su; u += 4) if (A.al(wx + u, wz + v) < A_SU + .3) su = 1; const dik = kaba[sin((wz + 2 + Z) / KS | 0, 0, KW - 1) * KW + sin((wx + 2 + X) / KS | 0, 0, KW - 1)] & 2; if (!su && !dik) continue; for (let v = 0; v < 8; v++) for (let u = 0; u < 8; u++) { const px = wx + (u + .5) * S, pz = wz + (v + .5) * S, h = A.al(px, pz); if ((h < A_SU || (h > 3 && dik)) && A.kopruY(px, pz) < -90) k[(j * 8 + v) * KN + i * 8 + u] = 1; } }
  kare.set(no, k); if (kare.size > KARE_COK) kare.delete(kare.keys().next().value); return k; }
const FW = 2 * X / S; // ince hücre sayısı (bir eksende)
const kapali = (a, b) => a < 0 || b < 0 || a >= FW || b >= FW ? 1 : kareAl(a >> 7, b >> 7)[(b & 127) * KN + (a & 127)];
const yurunur = (x, z) => SN(x) && SN(z) && !kapali(Math.floor((x + X) / S), Math.floor((z + Z) / S));
// A*: ikili yığın; damgalı diziler her aramada sıfırlanmaz (harita.js ile aynı, pencere köşesi dışarıdan gelir)
function kurucu(W) { const n = W * W, g = new Float32Array(n), gel = new Int32Array(n), dm = new Uint32Array(n), kap = new Uint32Array(n), yerP = new Uint8Array(n); let st = 0; const yg = [], yf = [];
  const it2 = (v, f) => { let i = yg.length; yg.push(v); yf.push(f); while (i > 0) { const u = (i - 1) >> 1; if (yf[u] <= f) break; yg[i] = yg[u]; yf[i] = yf[u]; i = u; } yg[i] = v; yf[i] = f; };
  const cek = () => { const v = yg[0], s = yg.pop(), sf = yf.pop(), m = yg.length; if (m) { let i = 0; for (;;) { let c = 2 * i + 1; if (c >= m) break; if (c + 1 < m && yf[c + 1] < yf[c]) c++; if (yf[c] >= sf) break; yg[i] = yg[c]; yf[i] = yf[c]; i = c; } yg[i] = s; yf[i] = sf; } return v; };
  const DX = [1, -1, 0, 0, 1, 1, -1, -1], DZ = [0, 0, 1, -1, 1, -1, 1, -1];
  return { W, yer: yerP, ara: (a, b, sinir) => { const yer = yerP; st++; yg.length = yf.length = 0; const bx = b % W, bz = (b / W) | 0, hh = v => { const dx = Math.abs(v % W - bx), dz = Math.abs(((v / W) | 0) - bz); return (dx + dz - .586 * Math.min(dx, dz)) * 1.02; }; g[a] = 0; gel[a] = -1; dm[a] = st; it2(a, hh(a)); let say = 0, enY = a, enH = hh(a);
    while (yg.length && say++ < sinir) { const v = cek(); if (kap[v] === st) continue; kap[v] = st; if (v === b) { enY = b; break; } const h0 = hh(v); if (h0 < enH) { enH = h0; enY = v; } const vx = v % W, vz = (v / W) | 0;
      for (let k = 0; k < 8; k++) { const x = vx + DX[k], z = vz + DZ[k]; if (x < 0 || z < 0 || x >= W || z >= W) continue; const w = z * W + x; if (yer[w] || kap[w] === st) continue; if (k > 3 && (yer[vz * W + x] || yer[z * W + vx])) continue; const c = g[v] + (k > 3 ? 1.414 : 1); if (dm[w] !== st || c < g[w]) { g[w] = c; gel[w] = v; dm[w] = st; it2(w, c + hh(w)); } } }
    const Y = []; for (let v = enY, m = 0; v >= 0 && m < sinir + 2; v = gel[v], m++) Y.push([v % W, (v / W) | 0]); return { yol: Y.reverse(), tam: enY === b }; } }; }
const IP = kurucu(176), KP = kurucu(512); // pencereler: ince 88 m, kaba 2.048 m
// (x, z) hücresine en yakın açık hücre
function enYakin(kapaliMi, x, z, r) { if (!kapaliMi(x, z)) return [x, z]; for (let k = 1; k <= r; k++) for (let i = -k; i <= k; i++) { if (!kapaliMi(x + i, z - k)) return [x + i, z - k]; if (!kapaliMi(x + i, z + k)) return [x + i, z + k]; if (!kapaliMi(x - k, z + i)) return [x - k, z + i]; if (!kapaliMi(x + k, z + i)) return [x + k, z + i]; } return null; }
const kKapali = (a, b) => a < 0 || b < 0 || a >= KW || b >= KW || !!kaba[b * KW + a];
const acikMi = (x0, z0, x1, z1) => { const L = Math.hypot(x1 - x0, z1 - z0), n = Math.ceil(L / .35); for (let i = 1; i <= n; i++) if (!yurunur(x0 + (x1 - x0) * i / n, z0 + (z1 - z0) * i / n)) return false; return true; };
function duzelt(Y, en) { if (Y.length < 3) return Y; const o = [Y[0]]; let i = 0; while (i < Y.length - 1) { let j = Math.min(Y.length - 1, i + en); while (j > i + 1 && !acikMi(Y[i][0], Y[i][1], Y[j][0], Y[j][1])) j = i + Math.max(1, (j - i) >> 1); o.push(Y[j]); i = j; } return o; }
const tunOrta = (x, z) => { const t = A.tunBul(x, z); return t ? t.yx ? [x, t.c] : [t.c, z] : [x, z]; }; // tünelde kaba yol orta çizgiden gider (siperler kenardadır)
// Kısa mesafe: ince pencere. Uzun mesafe: sokak ve arazi üzerinden kaba yol; yalnız ilk ~250 metresi verilir, bot oraya varınca yenisini ister.
function yol(x0, z0, x1, z1) { if (!SN(x0) || !SN(z0) || !SN(x1) || !SN(z1)) { bozuk('yol'); return null; } const L = Math.hypot(x1 - x0, z1 - z0);
  if (L < 45) { const a = enYakin(kapali, Math.floor((x0 + X) / S), Math.floor((z0 + Z) / S), 4), b = enYakin(kapali, Math.floor((x1 + X) / S), Math.floor((z1 + Z) / S), 6); if (!a || !b) return null; const W = IP.W, ox = ((a[0] + b[0]) >> 1) - W / 2, oz = ((a[1] + b[1]) >> 1) - W / 2; for (let z = 0, k = 0; z < W; z++) for (let x = 0; x < W;) { const px = ox + x, pz = oz + z, n = Math.min(W - x, 128 - (px & 127)); if (px < 0 || pz < 0 || px >= FW || pz >= FW) IP.yer.fill(1, k, k + n); else { const q = kareAl(px >> 7, pz >> 7), s = (pz & 127) * KN + (px & 127); IP.yer.set(q.subarray(s, s + n), k); } x += n; k += n; }
    const q = IP.ara((a[1] - oz) * W + a[0] - ox, (b[1] - oz) * W + b[0] - ox, 9000); return q.yol.length > 1 ? { yol: duzelt(q.yol.map(([i, j]) => [(ox + i + .5) * S - X, (oz + j + .5) * S - Z]), 24), tam: q.tam } : null; }
  const a = enYakin(kKapali, Math.floor((x0 + X) / KS), Math.floor((z0 + Z) / KS), 6); if (!a) return null; const W = KP.W, k = Math.min(1, 900 / L), b = enYakin(kKapali, Math.floor((x0 + (x1 - x0) * k + X) / KS), Math.floor((z0 + (z1 - z0) * k + Z) / KS), 12); if (!b) return null; const ox = ((a[0] + b[0]) >> 1) - W / 2, oz = ((a[1] + b[1]) >> 1) - W / 2;
  for (let z = 0; z < W; z++) { const pz = oz + z, s = z * W; if (pz < 0 || pz >= KW) { KP.yer.fill(1, s, s + W); continue; } const u = Math.max(0, -ox), v = Math.min(W, KW - ox); if (u) KP.yer.fill(1, s, s + u); if (v < W) KP.yer.fill(1, s + v, s + W); KP.yer.set(kaba.subarray(pz * KW + ox + u, pz * KW + ox + v), s + u); }
  const q = KP.ara((a[1] - oz) * W + a[0] - ox, (b[1] - oz) * W + b[0] - ox, 14000); if (q.yol.length < 2) return null; const kes = q.yol.length > 64, Y = q.yol.slice(0, 64).map(([i, j]) => tunOrta((ox + i + .5) * KS - X, (oz + j + .5) * KS - Z)); return { yol: duzelt(Y, 16), tam: q.tam && k === 1 && !kes, kaba: true }; }
const yakinBos = (x, z, r = 12) => { if (!SN(x) || !SN(z)) { bozuk('yakinBos'); return null; } const v = enYakin(kapali, Math.floor((x + X) / S), Math.floor((z + Z) / S), r); return v && { x: (v[0] + .5) * S - X, z: (v[1] + .5) * S - Z }; };
// ---- ganimet noktaları: tarayıcıdaki sırayla aynı (önce eski şehir, sonra yeni evler)
const ganimet = [...(C ? C.ganimet.map(p => [p[0], p[1] + UP, p[2]]) : []), ...J.GAN], evNokta = ganimet.filter(g => Math.abs(g[1] - yer(g[0], g[2])) < .6 && !engel(g[0], g[2], .3, g[1]));
const EH = 64, evIz = new Map(); for (const g of evNokta) { const k = Math.floor((g[0] + X) / EH) * 1000 + Math.floor((g[2] + Z) / EH); let L = evIz.get(k); if (!L) evIz.set(k, L = []); L.push(g); }
// r metre içindeki evlerden rastgele biri (en yakınlardan)
function evYakin(x, z, r = 160) { const a = Math.floor((x + X) / EH), b = Math.floor((z + Z) / EH), n = Math.ceil(r / EH); let en = null, d = r; for (let i = -n; i <= n; i++) for (let j = -n; j <= n; j++) { const L = evIz.get((a + i) * 1000 + b + j); if (!L) continue; for (let k = 0; k < 2; k++) { const g = L[Math.random() * L.length | 0], q = Math.hypot(g[0] - x, g[2] - z) * (.6 + Math.random() * .8); if (q > 5 && q < d) { d = q; en = g; } } } return en; }
const arac = [...(C ? C.arac : []), ...J.ARAC];
return { ad, buyuk: true, evTarif: () => J.EV.map(M.evTarif), X, Z, kisi: J.KISI, hiz: AY.hiz, dropSon: AY.dropSon, dogus: null, inis: AY.inis, dis: 0, gunduz: true, bolge: true, kara: (x, z) => A.al(x, z) > .5, engel, suda, yer, taban, tabanY, mat, MAT, ganimet, evNokta, evYakin, citte, yolX: [], yolZ: [], arac, zemin, dolu, it, isin, sonIsin, gorur, yol, yurunur, yakinBos, yuksekSay, B, N, yakinda, RAY, kareSay: () => kare.size }; }
const A_SU = -.45; // botlar bundan derin suya girmez
module.exports = { kurBuyuk, AYAR };
