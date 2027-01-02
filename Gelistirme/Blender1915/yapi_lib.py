"""Duvar, ev, çatı, merdiven: kit_lib üstüne. Çarpışma kutuları (k.B: x0,x1,y0,y1,z0,z1,malzeme) ve döşemeler (k.F) biçimle birlikte üretilir."""
from kit_lib import *
def baslat(k):
    for a in ('B', 'F', 'G'): setattr(k, a, [])
    return k
def kutuB(k, x0, x1, y0, y1, z0, z1, m='beton', tel=0):
    if k.d == 0: k.B.append([round(float(v), 3) for v in (min(x0, x1), max(x0, x1), min(y0, y1), max(y0, y1), min(z0, z1), max(z0, z1))] + [m] + ([tel] if tel else []))
def kat(k, x0, x1, z0, z1, *y):
    if k.d == 0: k.F.append([round(float(v), 3) if not isinstance(v, str) else v for v in (x0, x1, z0, z1, *y)])
def izgaraB(pol, hc=.25):
    """çokgeni dikdörtgenlere böler (hücre merkezi içindeyse dolu)"""
    from shapely import contains_xy
    x0, y0, x1, y1 = pol.bounds; nx, ny = max(1, round((x1 - x0) / hc)), max(1, round((y1 - y0) / hc)); cx, cy = (x1 - x0) / nx, (y1 - y0) / ny; X, Y = np.meshgrid(x0 + (np.arange(nx) + .5) * cx, y0 + (np.arange(ny) + .5) * cy); M = contains_xy(pol, X, Y); o = []
    for j in range(ny):
        for i in range(nx):
            if not M[j, i]: continue
            a = i
            while a + 1 < nx and M[j, a + 1]: a += 1
            b = j
            while b + 1 < ny and M[b + 1, i:a + 1].all(): b += 1
            M[j:b + 1, i:a + 1] = False; o.append((x0 + i * cx, x0 + (a + 1) * cx, y0 + j * cy, y0 + (b + 1) * cy))
    return o
def duvar(k, a, b, y0, h, acik=(), kir=None, kalin=.45, cek='moloz', siva='siva', dok=.35, ic='siva', tohum=1, renk=None, mal='beton', iz=1.3, carp=True, koseli=True):
    """a, b: (x, z) orta çizgi; dış yüz a→b'nin solu... n = u × yukarı. acik: (x0, x1, y0, y1[, 'k' kemer]); kir: kesilecek çokgenler"""
    a, b = V(a[0], 0, a[1]), V(b[0], 0, b[1]); L = np.linalg.norm(b - a); u = (b - a) / L; yuk = V(0, 1, 0); r = random.Random(tohum); renk = renk or (1, 1, 1); W = box(0, 0, L, h); AC = []
    for q in acik: AC.append(kemerP(q[0], q[1], q[2], q[3] - (q[1] - q[0]) / 2, 10 if k.d == 0 else 5) if len(q) > 4 else box(*[q[0], q[2], q[1], q[3]]))
    if kir: W = W.difference(unary_union([c if hasattr(c, 'area') else Polygon(puruzlu(c + [c[0]], .13 if k.d < 2 else 0, .3 if k.d == 0 else .6, tohum + i)).buffer(0) for i, c in enumerate(kir)]))
    W = W.difference(unary_union(AC)) if AC else W; o = a + yuk * y0; S = None
    if siva and k.d < 2:
        L_ = []; n = int(L * h * dok * .32)
        for i in range(n): x = r.uniform(0, L); y = h * r.random() ** 1.7; L_.append(leke(x, y, r.uniform(.35, 1.1), r.uniform(.25, .8), tohum * 31 + i, 20 if k.d == 0 else 9))
        for q in acik: # açıklık köşelerinde dökülme
            if r.random() < dok * 1.3: L_.append(leke(r.choice(q[:2]), r.choice(q[2:4]), .45, .4, tohum + int(q[0] * 9), 14 if k.d == 0 else 7))
        if kir: L_.append(unary_union([(c if hasattr(c, 'area') else Polygon(c)).buffer(.35) for c in kir]))
        S = W.difference(unary_union(L_)) if L_ else W; S = S.buffer(-.01)
    k.levha(W, o, u, yuk, kalin, cek if siva is None or k.d < 2 else 'siva', ic, cek, renk, iz)
    if S is not None and not S.is_empty: n = np.cross(u, yuk); k.levha(S, o + n * (kalin / 2 + .012), u, yuk, .024, siva, None, siva if k.d == 0 else None, renk, iz)
    if k.d == 0 and carp:
        for x0, x1, ya, yb in izgaraB(W):
            p, q = a + u * x0, a + u * x1; t = kalin / 2; kutuB(k, min(p[0], q[0]) - abs(u[2]) * t, max(p[0], q[0]) + abs(u[2]) * t, y0 + ya, y0 + yb, min(p[2], q[2]) - abs(u[0]) * t, max(p[2], q[2]) + abs(u[0]) * t, mal)
    return o, u, W
def kose(k, x, z, y0, h, gen=.42, renk=None, pay=.045):
    """köşe taşları: uzun-kısa kesme blok"""
    if k.d == 2: return
    y = y0; i = 0
    while y < y0 + h - .1: b = min(.30 + k.j(.05), y0 + h - y); a, c = (gen * 1.5, gen) if i % 2 else (gen, gen * 1.5); k.kutu((x, y + b / 2, z), (a + pay, b - .012, c + pay), 'blok', k.tonla(.09), None, .022, 0, .006); y += b; i += 1
def pencere(k, o, u, q, kalin=.45, cam=.6, kepenk=None, dis=1):
    """duvar çerçevesinde pencere doğraması: q = (x0, x1, y0, y1)"""
    if k.d == 2: return
    n = np.cross(u, V(0, 1, 0)) * dis; x0, x1, y0, y1 = q[:4]; yuk = V(0, 1, 0); c = lambda x, y, z=.1: o + u * x + yuk * y + n * z; e = .075; R = (.62, .5, .4)
    for a, b in ((c(x0, y0 + e / 2), c(x1, y0 + e / 2)), (c(x0, y1 - e / 2), c(x1, y1 - e / 2)), (c(x0 + e / 2, y0), c(x0 + e / 2, y1)), (c(x1 - e / 2, y0), c(x1 - e / 2, y1))): k.kalas(a, b, e, .1, 'kalas', R, .006)
    if k.d == 0: k.kalas(c((x0 + x1) / 2, y0), c((x0 + x1) / 2, y1), .05, .05, 'kalas', R, 0); [k.kalas(c(x0, y0 + (y1 - y0) * t), c(x1, y0 + (y1 - y0) * t), .035, .035, 'kalas', R, 0) for t in (.36, .7)]
    k.kutu(c((x0 + x1) / 2, y0 - .05, .2), (x1 - x0 + .28, .09, .34), 'blok', .96, np.column_stack([u, yuk, n]), .015, 0)
    if k.r.random() < cam: k.resim('cam', c(x0 + .05, y0 + .05, .1), u, yuk, x1 - x0 - .1, (y1 - y0 - .1) * (1 if k.r.random() < .5 else .5), 1, 1)
    if kepenk:
        for s_, x in ((-1, x0), (1, x1)):
            if k.r.random() > kepenk: continue
            a = k.r.uniform(.05, .5); d = u * s_ * cos(a) + n * sin(a); w = (x1 - x0) / 2; p = c(x, (y0 + y1) / 2, .24) + d * w / 2; k.kutu(p, (w, y1 - y0, .035), 'tahta', (.72, .74, .66), np.column_stack([d, yuk, np.cross(d, yuk)]), .006, 1)
def sove(k, o, u, q, kalin=.45, dis=1, tas='blok'):
    """kemerli/düz kapı taşı"""
    n = np.cross(u, V(0, 1, 0)) * dis; x0, x1, y0, y1 = q[:4]; yuk = V(0, 1, 0); R = np.column_stack([u, yuk, n]); z = kalin / 2 + .01; g = .26
    if k.d == 2: return
    if len(q) > 4:
        r = (x1 - x0) / 2; c = (x0 + x1) / 2; yk = y1 - r; m = 11 if k.d == 0 else 7
        for i in range(m): a = pi * (i + .5) / m; d = u * cos(a) + yuk * sin(a); k.kutu(o + u * c + yuk * yk + d * (r + g / 2) + n * z, ((r + g / 2) * pi / m - .012, g, .14), tas, k.tonla(.1), np.column_stack([np.cross(d, n), d, n]), .018, 0)
    else: yk = y1; k.kutu(o + u * (x0 + x1) / 2 + yuk * (y1 + .15) + n * z, (x1 - x0 + .6, .3, .14), tas, .98, R, .02, 0)
    for x in (x0 - g / 2, x1 + g / 2):
        y = y0
        while y < yk - .05: b = min(.34, yk - y); k.kutu(o + u * x + yuk * (y + b / 2) + n * z, (g + k.j(.03), b - .012, .14), tas, k.tonla(.1), R, .018, 0); y += b
def kapi(k, o, u, q, ac=1.2, dis=1, kanat=1):
    """tahta kapı kanadı (açık, çarpışmasız)"""
    if k.d == 2: return
    n = np.cross(u, V(0, 1, 0)) * dis; x0, x1, y0, y1 = q[:4]; yuk = V(0, 1, 0); w = (x1 - x0) / kanat - .04; h = y1 - y0 - .05 - ((x1 - x0) * .18 if len(q) > 4 else 0)
    for i in range(kanat):
        s_ = 1 if i == 0 else -1; x = x0 + .04 if i == 0 else x1 - .04; d = u * s_ * cos(ac) - n * sin(ac); p = o + u * x + yuk * (y0 + h / 2) + d * w / 2; R = np.column_stack([d, yuk, np.cross(d, yuk)]); k.kutu(p, (w, h, .05), 'tahta', (.62, .5, .4), R, .008, 1)
        for t in (.16, .5, .84): k.kutu(p + yuk * (t - .5) * h, (w * .94, .12, .09), 'kalas', (.55, .45, .36), R, .008, 0) if k.d == 0 else None
def ucgen(w, h): return lambda x: h
def catiKirma(k, x0, x1, z0, z1, y, egim=.48, delik=(), renk=(1, 1, 1), tohum=1, sacak=.5, mahya=True):
    """kırma çatı: saçak dikdörtgeni, y saçak kotu. delik: dünya xz'de çokgenler (çökük yerler)"""
    x0 -= sacak; x1 += sacak; z0 -= sacak; z1 += sacak; y -= sacak * egim; w, d = x1 - x0, z1 - z0; m = min(w, d) / 2; hy = m * egim; c = 1 / sqrt(1 + egim * egim); L = m / c; uzunX = w >= d; U = unary_union([leke(*q, 24) if not hasattr(q, 'area') else q for q in delik]) if delik else None
    yuz = [(V(x0, y, z1), V(1, 0, 0), V(0, egim, -1), w, d), (V(x1, y, z0), V(-1, 0, 0), V(0, egim, 1), w, d), (V(x1, y, z1), V(0, 0, -1), V(-1, egim, 0), d, w), (V(x0, y, z0), V(0, 0, 1), V(1, egim, 0), d, w)]
    for o, u, v, g, _ in yuz:
        v = birim(v); hx = lambda x, g=g: min(x, g - x, m) / c
        def D(x, yy, o=o, u=u, v=v, hx=hx):
            if yy > hx(x) + .1: return True
            if U is None: return False
            p = o + u * x + v * yy; return U.contains(Point(p[0], p[2]))
        k.kiremit(o, u, v, g, L, D, hx=hx, renk=renk)
    T = V((x0 + x1) / 2 - (w / 2 - m if uzunX else 0), y + hy, (z0 + z1) / 2 - (0 if uzunX else d / 2 - m)); T2 = V((x0 + x1) / 2 + (w / 2 - m if uzunX else 0), y + hy, (z0 + z1) / 2 + (0 if uzunX else d / 2 - m))
    if mahya and k.d < 2:
        for a, b in [(T, T2)] + [(V(X, y, Z), T if (X == x0 if uzunX else Z == z0) else T2) for X in (x0, x1) for Z in (z0, z1)]:
            l = np.linalg.norm(b - a); n = max(1, int(l / (.42 if k.d == 0 else .84)))
            k.kalas(a - V(0, .1, 0), b - V(0, .1, 0), .1, .14)
            for i in range(n):
                p, q = a + (b - a) * i / n, a + (b - a) * (i + 1.08) / n; e = (p + q) / 2
                if U is not None and U.contains(Point(e[0], e[2])): continue
                k.boru([p + V(0, .02, 0), q + V(0, .0, 0)], [.125, .11], 'kiremit', k.tonla(.14), 6, False)
    if k.d == 0: # çarpışma: basamaklı halkalar (kamera ve mermi çatıdan geçmez). Çökük yerler açık kalır
        a = 0
        while a < m - .05:
            g = min(1.0 if a > .1 else sacak + .35, m - a); ic = box(x0 + a, z0 + a, x1 - a, z1 - a); ya = y + a * egim; dis = [(x0 + a, x1 - a, z0 + a, z0 + a + g), (x0 + a, x1 - a, z1 - a - g, z1 - a), (x0 + a, x0 + a + g, z0 + a + g, z1 - a - g), (x1 - a - g, x1 - a, z0 + a + g, z1 - a - g)]
            for p, q, r_, t in dis:
                if q - p < .05 or t - r_ < .05: continue
                P = box(p, r_, q, t); P = P.difference(U) if U is not None else P
                for e in ([(p, q, r_, t)] if U is None or P.area > .995 * (q - p) * (t - r_) else izgaraB(P, .5) if not P.is_empty else []): kutuB(k, e[0], e[1], ya - .06, ya + g * egim + .04, e[2], e[3], 'kiremit')
            a += g
    return hy
def merdivenIc(k, x0, x1, z0, z1, y0, y1, yon='z', kat_='tahta', korkuluk=True, carp=True, mal='tahta'):
    """düz tahta merdiven; yon eksen boyunca y0 → y1"""
    n = max(3, round(abs(y1 - y0) / .21)); n = n if k.d == 0 else max(2, n // 2)
    for i in range(n):
        t = (i + .5) / n; y = y0 + (y1 - y0) * (i + 1) / n - .03
        if yon == 'z': k.kutu(((x0 + x1) / 2, y, z0 + (z1 - z0) * t), (x1 - x0, .05, abs(z1 - z0) / n + .04), kat_, None, None, .006, 0)
        else: k.kutu((x0 + (x1 - x0) * t, y, (z0 + z1) / 2), (abs(x1 - x0) / n + .04, .05, z1 - z0), kat_, None, None, .006, 2)
    for s_ in (0, 1):
        if yon == 'z': X = x0 + .03 if s_ == 0 else x1 - .03; k.kalas((X, y0 - .05, z0), (X, y1 - .12, z1), .06, .24)
        else: Z = z0 + .03 if s_ == 0 else z1 - .03; k.kalas((x0, y0 - .05, Z), (x1, y1 - .12, Z), .06, .24)
    if yon == 'z': a = z0 < z1; kat(k, x0, x1, min(z0, z1), max(z0, z1), 'z', y0 if a else y1, y1 if a else y0)
    else: a = x0 < x1; kat(k, min(x0, x1), max(x0, x1), z0, z1, 'x', y0 if a else y1, y1 if a else y0)
def loft(k, H, kat_, renk=1, yumusak=True, kapali=True, kapak=True, olc=None):
    """halkalar arası yüzey: H = [[nokta…]…] (eşit sayıda). yumusak False: düz yüzler"""
    H = np.array(H, float); m, n = H.shape[:2]; o = olc or OLC[kat_]; c0 = H.reshape(-1, 3).mean(0); q = n if kapali else n - 1; ic = H.mean(1)
    Q = []
    for i in range(m - 1):
        for j in range(q): Q.append((i, j, i, (j + 1) % n, i + 1, (j + 1) % n, i + 1, j))
    L = np.cumsum([0] + [np.linalg.norm(H[i + 1].mean(0) - H[i].mean(0)) + 1e-6 for i in range(m - 1)]); G = np.zeros((m, n + 1)); G[:, 1:] = np.cumsum([[np.linalg.norm(H[i, (j + 1) % n] - H[i, j]) for j in range(n)] for i in range(m)], 1)
    if yumusak:
        N = np.zeros_like(H)
        for i, j, a, b, c, d, e, f in Q:
            nn = np.cross(H[a, b] - H[i, j], H[e, f] - H[i, j]) + np.cross(H[c, d] - H[a, b], H[e, f] - H[a, b])
            for s, t in ((i, j), (a, b), (c, d), (e, f)): N[s, t] += nn
        P = []; NN = []; U = []; T = []
        for i in range(m):
            for j in range(n + (1 if kapali else 0)): P.append(H[i, j % n]); NN.append(N[i, j % n]); U.append((G[i, j] / o, L[i] / o))
        w = n + (1 if kapali else 0)
        for i in range(m - 1):
            for j in range(q): a = i * w + j; T += [(a, a + 1, a + w + 1), (a, a + w + 1, a + w)]
        P, NN, T = np.array(P), np.array(NN), np.array(T); dis = (NN * (P - np.repeat(ic, w, 0))).sum()
        if dis < 0: NN = -NN; T = T[:, ::-1]
        k.ham(P, NN, U, T, kat_, renk)
    else:
        for i, j, a, b, c, d, e, f in Q:
            P = np.array([H[i, j], H[a, b], H[c, d], H[e, f]]); nn = birim(np.cross(P[1] - P[0], P[2] - P[0]) + np.cross(P[2] - P[0], P[3] - P[0])); T = np.array([[0, 1, 2], [0, 2, 3]]); 
            if nn @ (P.mean(0) - (ic[i] + ic[c]) / 2) < 0: nn = -nn; T = T[:, ::-1]
            k.ham(P, np.tile(nn, (4, 1)), [(G[i, j] / o, L[i] / o), (G[i, j + 1] / o, L[i] / o), (G[c, j + 1] / o, L[c] / o), (G[c, j] / o, L[c] / o)], T, kat_, renk)
    if kapak and kapali:
        for i, s in ((0, -1), (m - 1, 1)):
            C = H[i].mean(0); d = birim(ic[min(i + 1, m - 1)] - ic[max(i - 1, 0)]) * s; P = np.vstack([H[i], C]); T = np.array([(j, (j + 1) % n, n) for j in range(n)]); nn = np.cross(P[T[:, 1]] - P[T[:, 0]], P[T[:, 2]] - P[T[:, 0]]).sum(0); T = T[:, ::-1] if nn @ d < 0 else T; R = taban(d); k.ham(P, np.tile(d, (n + 1, 1)), (P - C) @ R[:, [0, 2]] / o, T, kat_, renk)
