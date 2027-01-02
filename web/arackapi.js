// Araçların açılan kapıları. Gövdeler tek parça ağdır: kapı, kapı çizgisi boyunca gövdeden kesilip ayrılır; kesilen yerden çizgi dışında hiçbir şey değişmez.
// Aynı kesim Unity'de de kullanılır (Unity/Tools/Aktarim/is_arac_kapi.mjs). Ölçüler kasanın kendi uzayındadır (x sola, y yukarı, z öne; metre).
// Her kapı: dış çizgisi [z, y] (dışbükey, öndeki kenar menteşe). İlki ön, ikincisi arka kapı; iki yanda aynıdır.
export const KAPI = {
  Toros: [[[.66, .95], [.80, .72], [.80, .43], [-.16, .43], [-.16, 1.325], [.38, 1.325]], [[-.16, 1.325], [-.16, .43], [-.62, .43], [-.90, .72], [-.97, .98], [-.80, 1.325]]],
  Hatchback: [[[.70, 1.02], [.76, .70], [.72, .37], [-.41, .37], [-.41, 1.425], [.08, 1.425]], [[-.41, 1.425], [-.41, .37], [-.90, .37], [-1.02, .75], [-1.045, 1.0], [-1.045, 1.395]]],
  TaksiKlasik: [[[.80, 1.08], [.84, .75], [.82, .43], [-.09, .43], [-.09, 1.60], [.50, 1.60]], [[-.09, 1.60], [-.09, .43], [-.62, .43], [-.80, .75], [-.95, 1.08], [-.92, 1.35], [-.60, 1.60]]],
  TaksiLuks: [[[1.18, .96], [1.26, .70], [1.22, .38], [.33, .38], [.33, 1.34], [.66, 1.34], [.95, 1.16]], [[.33, 1.34], [.33, .38], [-.88, .38], [-1.02, .72], [-1.10, 1.0], [-1.10, 1.28]]],
  SporAraba: [[[.66, .88], [.80, .62], [.66, .40], [-.34, .40], [-.52, .66], [-.60, .98], [-.56, 1.15], [.22, 1.15]]],
  UstuAcikBuz: [[[.90, 1.03], [.98, .70], [.92, .38], [-.55, .38], [-.72, .70], [-.72, 1.06]]],
  UstuAcikGun: [[[.72, .92], [.80, .62], [.72, .36], [-.36, .36], [-.50, .62], [-.48, 1.02]]],
  PembeCabrio: [[[.70, .93], [.70, .60], [.62, .40], [.45, .303], [-.78, .353], [-.88, .42], [-.91, .56], [-.87, .70], [-.73, .95]]],
  Uaz: [[[.66, 1.40], [.66, .60], [-.26, .60], [-.26, 1.935], [.42, 1.935]], [[-.26, 1.935], [-.26, .60], [-.72, .60], [-1.0, .95], [-1.0, 1.55], [-.79, 1.935]]],
  AskeriKamyon: [[[1.765, 1.0], [.795, 1.0], [.795, 2.62], [1.62, 2.62], [1.765, 2.1]]],
};
KAPI.Taksi = KAPI.Toros;
export const KAPI_AC = 1.15; // tam açık kapının açısı (radyan)

const H = .025, KALIN = .10, IC_KALIN = .19, DUVAR = .25, TASMA = .035; // tarama adımı; kapıya katılan iç döşemenin derinliği; aynanın ve kolun taşması
// çizginin iç yüz düzlemleri: (z − a)·n ≤ 0 içeride
function duzlem(P) { let A = 0; for (let i = 0; i < P.length; i++) { const a = P[i], b = P[(i + 1) % P.length]; A += a[0] * b[1] - b[0] * a[1]; } const t = A > 0 ? 1 : -1; return P.map((a, i) => { const b = P[(i + 1) % P.length], dz = b[0] - a[0], dy = b[1] - a[1], L = Math.hypot(dz, dy); return [dy / L * t, -dz / L * t, (a[0] * dy - a[1] * dz) / L * t]; }); }
/** Yanın (s: 1 sol, −1 sağ) dış yüzeyi: her noktada en dıştaki x ve satırın olağan değeri. */
function dis(G, s, z0, z1, y0, y1) {
  const W = Math.ceil((z1 - z0) / H) + 1, Y = Math.ceil((y1 - y0) / H) + 1, D = new Float32Array(W * Y).fill(-9);
  for (const g of G) { if (g.ic) continue; const p = g.p, ix = g.ix; for (let k = 0; k < ix.length; k += 3) { const a = ix[k] * 3, b = ix[k + 1] * 3, c = ix[k + 2] * 3; if (Math.max(p[a] * s, p[b] * s, p[c] * s) < .2) continue;
    const za = (p[a + 2] - z0) / H, zb = (p[b + 2] - z0) / H, zc = (p[c + 2] - z0) / H, ya = (p[a + 1] - y0) / H, yb = (p[b + 1] - y0) / H, yc = (p[c + 1] - y0) / H, d = (zb - za) * (yc - ya) - (zc - za) * (yb - ya); if (Math.abs(d) < 1e-9) continue;
    const i0 = Math.max(0, Math.ceil(Math.min(za, zb, zc))), i1 = Math.min(W - 1, Math.floor(Math.max(za, zb, zc))), j0 = Math.max(0, Math.ceil(Math.min(ya, yb, yc))), j1 = Math.min(Y - 1, Math.floor(Math.max(ya, yb, yc)));
    for (let j = j0; j <= j1; j++) for (let i = i0; i <= i1; i++) { const u = ((i - za) * (yc - ya) - (zc - za) * (j - ya)) / d, v = ((zb - za) * (j - ya) - (i - za) * (yb - ya)) / d; if (u < -1e-4 || v < -1e-4 || u + v > 1.0001) continue; const x = s * (p[a] + u * (p[b] - p[a]) + v * (p[c] - p[a])), q = j * W + i; if (x > D[q]) D[q] = x; } } }
  const S = []; for (let j = 0; j < Y; j++) { const r = [...D.subarray(j * W, j * W + W)].filter(x => x > 0).sort((a, b) => a - b); S.push(r.length ? r[r.length * .55 | 0] : 0); } for (let j = 1; j < Y; j++) S[j] ||= S[j - 1]; for (let j = Y - 2; j >= 0; j--) S[j] ||= S[j + 1];
  const al = (z, y) => { const i = Math.max(0, Math.min(W - 1, Math.round((z - z0) / H))), j = Math.max(0, Math.min(Y - 1, Math.round((y - y0) / H))), d = D[j * W + i], o = S[j]; return d < o - .14 ? o : Math.min(d, o + .05); };
  // kolonun üstteki açık kenarı (üstü açık araçta kapının bittiği yer) ve camın başladığı yükseklik
  al.ust = z => { const i = Math.max(0, Math.min(W - 1, Math.round((z - z0) / H))); for (let j = Y - 1; j >= 0; j--) { const d = D[j * W + i]; if (d > S[j] - .07 && d < S[j] + .05) return y0 + j * H; } return y1; };
  al.cam = 9; for (const g of G) if (g.cam && !g.ic) for (let k = 0; k < g.p.length; k += 3) { const z = g.p[k + 2]; if (g.p[k] * s > .3 && z > z0 + .25 && z < z1 - .25) al.cam = Math.min(al.cam, g.p[k + 1]); }
  return al;
}
/**
 * G: [{ p: konumlar (kasa uzayında), n: normaller (kasa uzayında), ek: [[dizi, boy]…], ix, ic: iç mekân mı }]. Dönen: { ana: [{yeni, ix}…], kapi: [{ s, sira, mz, mx, par: [{yeni…}|null…], kol }] }
 * Her parçada "yeni" eklenen köşelerdir (kesim çizgisi üstündekiler): { p, n, ek } ; ix eskilerle birlikte sıralıdır (eski köşe sayısı + k).
 */
export function kapiAyir(G, ad) {
  const C = KAPI[ad]; if (!C) return null; const K = [];
  for (const s of [1, -1]) { const zs = C.flat().map(q => q[0]), ys = C.flat().map(q => q[1]), al = dis(G, s, Math.min(...zs), Math.max(...zs), Math.min(...ys), Math.max(...ys)); C.forEach((P, sira) => { const mz = Math.max(...P.map(q => q[0])); K.push({ s, sira, P, D: duzlem(P), al, kz: [Math.min(...P.map(q => q[0])), mz], ky: [Math.min(...P.map(q => q[1])), Math.max(...P.map(q => q[1]))], mz: mz - .01, der: ad === 'PembeCabrio' ? .27 : .17, ix: G.map(() => []) }); }); }
  const ana = G.map(() => []), Y = G.map(g => ({ p: [], n: [], ek: g.ek.map(() => []), say: g.p.length / 3 }));
  G.forEach((g, gi) => { const { p, ix } = g, y = Y[gi], A = ana[gi], kos = [0, 0, 0];
    const X = i => i < g.p.length / 3 ? p[i * 3] : y.p[(i - g.p.length / 3) * 3], YY = i => i < g.p.length / 3 ? p[i * 3 + 1] : y.p[(i - g.p.length / 3) * 3 + 1], Z = i => i < g.p.length / 3 ? p[i * 3 + 2] : y.p[(i - g.p.length / 3) * 3 + 2];
    const es = new Map(), eski = g.p.length / 3; // aynı kenarın kesim noktası bir kez üretilir
    const ara = (a, b, t, kn) => { if (a > b) { const q = a; a = b; b = q; t = 1 - t; } const an = a + '_' + b + '_' + kn; let r = es.get(an); if (r !== undefined) return r; const al = (d, yd, n, i, k) => i < eski ? d[i * n + k] : yd[(i - eski) * n + k]; for (let k = 0; k < 3; k++) { const v = al(p, y.p, 3, a, k), w = al(p, y.p, 3, b, k); kos[k] = v + (w - v) * t; } let nx = [0, 0, 0]; for (let k = 0; k < 3; k++) { const v = al(g.n, y.n, 3, a, k), w = al(g.n, y.n, 3, b, k); nx[k] = v + (w - v) * t; } const L = Math.hypot(...nx) || 1; const E = g.ek.map(([d, n], q) => { const o = []; for (let k = 0; k < n; k++) { const v = al(d, y.ek[q], n, a, k), w = al(d, y.ek[q], n, b, k); o.push(v + (w - v) * t); } return o; }); y.p.push(...kos); y.n.push(nx[0] / L, nx[1] / L, nx[2] / L); E.forEach((o, q) => y.ek[q].push(...o)); r = eski + y.p.length / 3 - 1; es.set(an, r); return r; };
    for (let k = 0; k < ix.length; k += 3) { const T = [ix[k], ix[k + 1], ix[k + 2]], xs = T.map(i => p[i * 3]), zs = T.map(i => p[i * 3 + 2]), ys = T.map(i => p[i * 3 + 1]), mx = (xs[0] + xs[1] + xs[2]) / 3; let L = [T];
      for (let q = 0; q < K.length && L.length; q++) { const c = K[q]; if (mx * c.s < .2 || Math.max(...zs) <= c.kz[0] - .13 || Math.min(...zs) >= c.kz[1] + .13 || Math.max(...ys) <= c.ky[0] || Math.min(...ys) >= c.ky[1] + .13) continue;
        const mz = (zs[0] + zs[1] + zs[2]) / 3, my = (ys[0] + ys[1] + ys[2]) / 3, yz = c.al(mz, my), cik = Math.min(xs[0] * c.s, xs[1] * c.s, xs[2] * c.s) > yz + TASMA;
        if (cik && c.al.cam > 8 && mz > c.P[0][0] - .5) continue; /* üstü açıkta ayna ön cam direğindedir */ if (cik) { let d = -9; for (const [a, b, e] of c.D) d = Math.max(d, mz * a + my * b - e); if (d < (g.ic ? 0 : .09) && (c.sira === 0 || d < .02)) { c.ix[gi].push(...L[0]); L = []; } continue; } // ayna ve kol: bütün olarak kapıyla gider
        const disarida = []; for (const U of L) { let ic = U, yok = false; for (let j = 0; j < c.D.length && ic; j++) { const [a, b, e] = c.D[j], m = ic.map(i => Z(i) * a + YY(i) * b - e).map(v => Math.abs(v) < 1e-5 ? 0 : v); if (m.every(v => v <= 0)) continue; if (m.every(v => v >= 0)) { disarida.push(ic); ic = null; break; } const I = [], O = []; ic.forEach((i, u) => { const v = (u + 1) % ic.length, b2 = ic[v]; if (m[u] <= 0) I.push(i); if (m[u] >= 0) O.push(i); if (m[u] * m[v] < 0) { const r = ara(i, b2, m[u] / (m[u] - m[v]), q + '.' + j); I.push(r); O.push(r); } }); if (O.length > 2) disarida.push(O); ic = I.length > 2 ? I : null; }
          if (ic) { let cx = 0, cz = 0, cy = 0; for (const i of ic) { cx += X(i); cz += Z(i); cy += YY(i); } cx /= ic.length; cz /= ic.length; cy /= ic.length; const A3 = ic[0], B3 = ic[1], C3 = ic[2], u1 = YY(B3) - YY(A3), u2 = Z(B3) - Z(A3), u0 = X(B3) - X(A3), w1 = YY(C3) - YY(A3), w2 = Z(C3) - Z(A3), w0 = X(C3) - X(A3), nx = Math.abs(u1 * w2 - u2 * w1), A2 = Math.hypot(nx, u2 * w0 - u0 * w2, u0 * w1 - u1 * w0), ince = A2 < .02 * Math.max(Math.hypot(u0, u1, u2), Math.hypot(w0, w1, w2)), yanal = nx > .8 * A2 || ince; // gövdenin iç yan duvarı da kapınındır: açılınca içerisi görünür
            if (cx * c.s > c.al(cz, cy) - (yanal && !g.cam && cz < c.mz - .12 ? DUVAR + (ince ? .12 : ad === 'UstuAcikGun' ? .04 : 0) : g.ic ? cz > c.mz - .17 && !g.cam ? .05 : IC_KALIN : KALIN)) { for (let u = 1; u < ic.length - 1; u++) c.ix[gi].push(ic[0], ic[u], ic[u + 1]); } else disarida.push(ic); } }
        L = disarida; if (L.length === 1 && L[0].length === 3 && L[0] !== T && L[0].every((v, u) => v === T[u])) L = [T]; }
      for (const U of L) for (let u = 1; u < U.length - 1; u++) A.push(U[0], U[u], U[u + 1]); } });
  for (const c of K) { c.mx = (c.al(c.mz - .03, c.ky[0] + (c.ky[1] - c.ky[0]) * .4) - .03) * c.s; boya(c, kalinlik(c)); }
  return { ana, yeni: Y, kapi: K };
  // kenar ve söve, kapının en çok yer tutan boyalı parçasının malzemesini ve kesim çizgisindeki en yakın köşenin dokusunu alır
  function boya(c, k) { let gi = -1, en = 0; G.forEach((g, i) => { if (!g.ic && !g.cam && c.ix[i].length > en && Y[i].p.length) { en = c.ix[i].length; gi = i; } }); if (gi < 0) return; c.g = gi; const y = Y[gi], V = []; for (let i = 0; i < y.p.length; i += 3) if (y.p[i] * c.s > c.al(y.p[i + 2], y.p[i + 1]) - .03) V.push(i); if (!V.length) return; let kos = V[0], kd = 1e9; for (const i of V) { const a = (y.p[i + 1] - c.P[0][1] + .03) ** 2 + (y.p[i + 2] - c.P[0][0]) ** 2; if (a < kd) { kd = a; kos = i; } } const tek = ad === 'PembeCabrio'; // süslü gövdede kenar düz boya rengidir (ön üst köşe)
    // açık kapıda dış sacın gerisindeki eski kırıntılar çizilmez: yerlerinde iç kaplama vardır
    c.acik = c.ix.map((L, i) => { const g = G[i], pay = g.ic ? .11 : .04; if (g.cam) return L; const e = g.p.length / 3, yy = Y[i], X = (v, t) => v < e ? g.p[v * 3 + t] : yy.p[(v - e) * 3 + t], o = []; for (let j = 0; j < L.length; j += 3) { const [x, yk, z] = [0, 1, 2].map(t => (X(L[j], t) + X(L[j + 1], t) + X(L[j + 2], t)) / 3); if (x * c.s > c.al(z, yk) - pay) o.push(L[j], L[j + 1], L[j + 2]); } return o; });
    c.bel = k.bel; c.ic = k.ic;
    { const g = G[gi], esk = g.p.length / 3, P = (i, e) => i < esk ? g.p[i * 3 + e] : y.p[(i - esk) * 3 + e], f = k.ic; for (let j = 0; j < c.ix[gi].length; j += 3) { const T = [c.ix[gi][j], c.ix[gi][j + 1], c.ix[gi][j + 2]]; if (Math.min(P(T[0], 1), P(T[1], 1), P(T[2], 1)) < k.bel - .02) continue; const A = T.map(i => [P(i, 0) * c.s, P(i, 1), P(i, 2)]), u = [1, 2].map(q => [0, 1, 2].map(e => A[q][e] - A[0][e])), nx = (u[0][1] * u[1][2] - u[0][2] * u[1][1]) * c.s; if (nx < 0 || A.some(v => v[0] < c.al(v[2], v[1]) - .03 || v[0] > c.al(v[2], v[1]) + .03)) continue; const o = f.p.length / 3; for (const v of A) { f.p.push((v[0] - .05) * c.s, v[1], v[2]); f.n.push(-c.s, 0, 0); } f.i.push(o, o + 2, o + 1); } }
    for (const bl of ['kenar', 'sove']) { const q = k[bl]; q.ek = G[gi].ek.map(() => []); for (let j = 0; j < q.p.length; j += 12) { let d = 1e9, m = kos; if (!tek) for (const i of V) { const a = (y.p[i + 1] - q.p[j + 1]) ** 2 + (y.p[i + 2] - q.p[j + 2]) ** 2; if (a < d) { d = a; m = i; } } m /= 3; G[gi].ek.forEach(([, n], e) => { for (let t = 0; t < 4; t++) for (let u = 0; u < n; u++) q.ek[e].push(y.ek[e][m * n + u]); }); } c[bl] = q; } }
}
// kapının iç yüzü ve kenar kalınlığı ile gövdedeki kapı boşluğunun söveleri
function kalinlik(c) {
  const { P, s, al } = c, N = [], k = { p: [], n: [], i: [] }, g = { p: [], n: [], i: [] };
  for (let i = 0; i < P.length; i++) { const a = P[i], b = P[(i + 1) % P.length], n = Math.max(1, Math.round(Math.hypot(b[0] - a[0], b[1] - a[1]) / .06)); for (let j = 0; j < n; j++) N.push([a[0] + (b[0] - a[0]) * j / n, a[1] + (b[1] - a[1]) * j / n, i]); }
  for (const q of N) { const u = al.ust(q[0]); if (al.cam > 8 && q[1] > u) q[1] = u; }
  const M = N.length, orta = [P.reduce((t, q) => t + q[0], 0) / P.length, P.reduce((t, q) => t + q[1], 0) / P.length], ic = (q, o) => { const z = orta[0] - q[0], y = orta[1] - q[1], L = Math.hypot(z, y); return [q[0] + z / L * o, q[1] + y / L * o]; };
  const dort = (h, A, B, C, D, n) => { const o = h.p.length / 3; for (const v of [A, B, C, D]) { h.p.push(...v); h.n.push(...n); } const u = [B[0] - A[0], B[1] - A[1], B[2] - A[2]], w = [C[0] - A[0], C[1] - A[1], C[2] - A[2]], x = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]]; if (x[0] * n[0] + x[1] * n[1] + x[2] * n[2] > 0) h.i.push(o, o + 1, o + 2, o, o + 2, o + 3); else h.i.push(o, o + 2, o + 1, o, o + 3, o + 2); };
  const x = q => al(...ic(q, .03)) ; for (let i = 0; i < M; i++) { const a = N[i], b = N[(i + 1) % M], d = c.D[a[2]], a2 = ic(a, .004), b2 = ic(b, .004), xa = x(a), xb = x(b), V = (q, e) => [s * e, q[1], q[0]];
    dort(k, V(a2, xa - .012), V(b2, xb - .012), V(b2, xb - .055), V(a2, xa - .055), [0, d[1], d[0]]); // kapının kenarı
    dort(g, V(a, xa - .006), V(b, xb - .006), V(b, xb - c.der), V(a, xa - c.der), [0, -d[1], -d[0]]); } // söve: boşluğun içine bakar
  // iç kaplama: camın altında düz döşeme ve kolçak; camın çevresini dış sacın içe kaydırılmış eşi kapatır (kapiAyir)
  const f = { p: [], n: [], i: [] }, y0 = Math.min(...P.map(q => q[1])) + .012, bel = Math.min(al.cam - .012, Math.max(...N.map(q => q[1])) - .012), R = 9, KO = 12, ar = y => { let a = -9, b = 9; for (const [dz, dy, e] of c.D) { const v = e - dy * y; if (dz > 1e-4) b = Math.min(b, v / dz); else if (dz < -1e-4) a = Math.max(a, v / dz); } return [a + .012, b - .012]; };
  for (let j = 0; j <= R; j++) for (let i = 0; i <= KO; i++) { let y = y0 + (bel - y0) * j / R; const [a, b] = ar(y), z = a + (b - a) * i / KO; if (al.cam > 8) y = Math.min(y, al.ust(z) - .012); f.p.push(s * (al(Math.max(a + .03, Math.min(b - .03, z)), Math.max(y0 + .03, Math.min(bel - .03, y))) - .052), y, z); f.n.push(-s, 0, 0); if (i < KO && j < R) { const o = j * (KO + 1) + i, u = o + KO + 1; s > 0 ? f.i.push(o, o + 1, u, o + 1, u + 1, u) : f.i.push(o, u, o + 1, o + 1, u, u + 1); } }
  { const y = y0 + (bel - y0) * .62, [a, b] = ar(y), z1 = a + (b - a) * .18, z2 = a + (b - a) * .68, x1 = al((z1 + z2) / 2, y) - .05, x0 = x1 - .065, V = (x, y, z) => [s * x, y, z], t = .03; dort(f, V(x1, y, z1), V(x1, y, z2), V(x0, y, z2), V(x0, y, z1), [0, 1, 0]); dort(f, V(x1, y - t, z1), V(x1, y - t, z2), V(x0, y - t, z2), V(x0, y - t, z1), [0, -1, 0]); dort(f, V(x0, y, z1), V(x0, y, z2), V(x0, y - t, z2), V(x0, y - t, z1), [-s, 0, 0]); dort(f, V(x1, y, z1), V(x0, y, z1), V(x0, y - t, z1), V(x1, y - t, z1), [0, 0, -1]); dort(f, V(x1, y, z2), V(x0, y, z2), V(x0, y - t, z2), V(x1, y - t, z2), [0, 0, 1]); }
  return { kenar: k, sove: g, ic: f, bel };
}
