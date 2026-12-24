# 8. grup: sığınak eşyası, sahra topu, kıyı topu, çadır, sandık, fıçı, telgraf direği, iskele, tekne, taş duvar
from parca import *
KITLER = {}
def kit(ad, **b): KITLER[ad] = dict(lod=[], bilgi=b, ao=b.pop('ao', {})); return KITLER[ad]['lod']
HAKI = A([.98, .86, .68])
def ekle(g, h, R=None, t=(0, 0, 0)):  # başka Yap'ı döndürüp ekle
    P, F, U, M, r, K = h.dizi(); g.ek(P, F, U, m=M, r=r, k=60, T=(np.eye(3) if R is None else R, A(t, F8)), kay=False); g.k[-1] = K; return g
def duzlem(g, P, u=None, r=.9, ser=('t0', 't4'), m=KIT):  # dörtgen: tahta sıraları (u: genişlik m)
    P = A(P, F8); a, b = vb(ser[0], 0, 1)[0], vb(ser[1], 0, 1)[1]; w = np.linalg.norm(P[1] - P[0]) / 2; h = np.linalg.norm(P[3] - P[0]); v = min(1., h / ((b - a) * N_ / PXM)); g.ek(P, [[0, 1, 2], [0, 2, 3]], A([(0, a + (b - a) * v), (w, a + (b - a) * v), (w, a), (0, a)]), r=r, k=1)
def kutu6(g, c, b, R, ser='t1', d=1, r=1., at=''):  # basit tahta kutu
    g.kiris(A(c) - R[:, 0] * b[0] / 2, A(c) + R[:, 0] * b[0] / 2, b[2], b[1], ser, ust=R[:, 1], pah=0, uc=(1, 1), uc_hucre='uc0', at=at, ton=r)
def sandik(g, c, b, yaw, d, kulp=True):  # c: alt orta
    R = donY(yaw); z = g.z; c = A(c, F8); w, h, e = b
    if d == 2: kutu6(g, c + (0, h / 2, 0), b, R, 't1', at='a'); return
    n = max(2, round(h / .17)); k = .022
    if d == 1: kutu6(g, c + (0, h / 2, 0), b, R, 't' + str(z.randint(5)), at='a'); return
    for q, (L, D) in enumerate(((w, e), (e, w), (w, e), (e, w))):  # yan yüzler
        Rq = R @ donY(q * np.pi / 2)
        for i in range(n): y = (i + .5) * h / n; g.kiris(c + Rq @ A([-L / 2, y, D / 2 - k / 2 + z.uniform(-.002, .003)]), c + Rq @ A([L / 2, y, D / 2 - k / 2]), k, h / n - .005, 't' + str(z.randint(5)), pah=0, uc=(0, 0), at='uad' if i < n - 1 else 'ad', ton=g.ton(.82, 1.1))
        for s in (1, -1): g.kiris(c + Rq @ A([s * (L / 2 - .04), 0.004, D / 2 + .011]), c + Rq @ A([s * (L / 2 - .04), h, D / 2 + .011]), .075, .022, 't3', ust=Rq[:, 2], pah=0, uc=(0, 0), at='a', ton=g.ton(.9, 1.15))
        if q % 2 and kulp: g.tup([c + Rq @ A([x, h * .62 - y, D / 2 + .045]) for x, y in ((-.13, 0), (-.08, .05), (.08, .05), (.13, 0))], .012, 4, 'dal', ton=1.2)
    m = max(2, round(e / .17))
    for i in range(m): zz = -e / 2 + (i + .5) * e / m; g.kiris(c + R @ A([-w / 2 - .01, h + .011, zz]), c + R @ A([w / 2 + .01, h + .011, zz]), e / m - .005, .022, 't' + str(z.randint(5)), pah=0, uc=(1, 1), at='a', ton=g.ton(.88, 1.15))
    for x in (-w * .32, w * .32): g.kiris(c + R @ A([x, h + .032, -e / 2 + .01]), c + R @ A([x, h + .032, e / 2 - .01]), .07, .02, 't4', pah=0, uc=(1, 1), at='a')
def fici(g, c, R, r, h, d, yas=0):  # ahşap fıçı (tahtaları ayrı şerit) + demir çemberler; c: alt orta
    z = g.z; n = (12, 7, 5)[d]; ys = A([(0, .86), (.18, .955), (.5, 1.0), (.82, .955), (1, .86)] if d == 0 else [(0, .88), (.5, 1), (1, .88)] if d == 1 else [(0, .95), (1, .95)]); an = np.arange(n + 1) * 2 * np.pi / n; P, F, U, T = [], [], [], []
    for j in range(n):
        ro = 't' + str(z.randint(5)); y0, y1 = vb(ro, .05, .95); u0 = z.rand(); o = len(P); t = g.ton(.72, 1.02)
        for y, q in ys: P += [(np.sin(an[j]) * q * r, y * h, np.cos(an[j]) * q * r), (np.sin(an[j + 1]) * q * r, y * h, np.cos(an[j + 1]) * q * r)]
        for i in range(len(ys) - 1): a, b, c_, e = o + 2 * i, o + 2 * i + 1, o + 2 * i + 3, o + 2 * i + 2; ua, ub = u0 + ys[i, 0] * h / 2, u0 + ys[i + 1, 0] * h / 2; F += [[a, b, c_], [a, c_, e]]; U += [[(ua, y0), (ua, y1), (ub, y1)], [(ua, y0), (ub, y1), (ub, y0)]]; T += [t, t]
    g.ek(P, F, A(U), r=A(T), k=60, T=(R, A(c, F8)))
    for ust in (1, 0):  # kapaklar (kenardan .03 içeride)
        yy = h - .03 if ust else .03; q = ys[0, 1] * r * .98; P = [(np.sin(a) * q, yy, np.cos(a) * q) for a in an[:-1]]; F = [[0, i, i + 1] if ust else [0, i + 1, i] for i in range(1, n - 1)]; a0, b0 = vb('t1', 0, 1)[0], vb('t2', 0, 1)[1]; g.ek(P, F, A([(.2 + p[0] / 2, a0 + (b0 - a0) * (p[2] / q * .5 + .5)) for p in P]), r=.8, k=1, T=(R, A(c, F8)))
        if d == 0: g.cark([(yy, q), (h if ust else 0, q)] if ust else [(0, q), (yy, q)], n, 'uc0', T=(R @ (np.eye(3)), c), ton=.5, uv=lambda U_: huv('uc0', U_[:, 0], U_[:, 1] * .1)) if 0 else None
    if d < 2:
        for y, q in (((.07, .905), (.27, .985), (.73, .985), (.93, .905)) if d == 0 else ((.25, .98), (.75, .98))): g.cark([(y * h - .02, r * q + .004), (y * h + .02, r * q + .004)], n, 'sac', T=(R, c), ton=.9, k=80, uv=lambda U_: np.stack([U_[:, 0] * 1.1, vb('pas', .2, .2)[0] + U_[:, 1] * .02], 1))
def teker(g, c, r, d, eks=1, w=.075, isp=12):  # ahşap ispitli top tekerleği; ekseni x
    R = donZ(-np.pi / 2) if 1 else 0; n = (20, 10, 6)[d]; c = A(c, F8); z = g.z
    if d == 2: g.cark([(-w / 2, r), (w / 2, r)], n, T=(R, c), uv=lambda U: np.stack([U[:, 0] * 2, vb('pas', .3, .3)[0] + 0 * U[:, 1]], 1), ton=.7); 
    else: g.cark([(-w / 2, r - .085), (-w / 2, r - .008), (-w / 2 + .004, r), (w / 2 - .004, r), (w / 2, r - .008), (w / 2, r - .085), (-w / 2, r - .085)] if d == 0 else [(-w / 2, r - .085), (-w / 2, r), (w / 2, r), (w / 2, r - .085), (-w / 2, r - .085)], n, T=(R, c), k=40, uv=lambda U: np.stack([U[:, 0] * r * 3.1, vb('k0', .1, .1)[0] + (vb('k0', 0, 1)[1] - vb('k0', 0, 1)[0]) * .8 * U[:, 1]], 1), ton=.85)
    m = isp if d == 0 else 6 if d == 1 else 3
    for i in range(m):
        a = i * 2 * np.pi / m + .1; y = A([0, np.cos(a), np.sin(a)])
        if d == 2: a = i * np.pi / m; y = A([0, np.cos(a), np.sin(a)]); s = A([0, -np.sin(a), np.cos(a)]); q0, q1 = vb('t3', 0, .4); g.ek([c - y * r - s * .03, c + y * r - s * .03, c + y * r + s * .03, c - y * r + s * .03], [[0, 1, 2], [0, 2, 3], [0, 2, 1], [0, 3, 2]], A([(0, q0), (.5, q0), (.5, q1), (0, q1)]), k=1); continue
        g.kiris(c + y * .07, c + y * (r - .07), .036, .05, 't' + str(z.randint(5)), ust=(1, 0, 0), pah=0, uc=(0, 0), ton=g.ton(.8, 1.))
    g.cark([(-.13, 0), (-.13, .05), (-.05, .085), (.05, .085), (.13, .05), (.13, 0)] if d == 0 else [(-.1, 0), (-.1, .07), (.1, .07), (.1, 0)], (10, 6, 3)[d], 'sac', T=(R, c), ton=1.5)
def namlu(g, prof, c, n, ton, egim=0.):  # çevrilmiş namlu; prof [(z, r)], ekseni +z
    q = A(prof); L = q[-1, 0] - q[0, 0]; R = donX(-egim) @ donX(np.pi / 2); y0, y1 = vb('demir', .1, .9); g.cark(prof, n, T=(R, c), ton=ton, k=35, uv=lambda U: np.stack([.96 - U[:, 1] * L / 2, y0 + (y1 - y0) * np.abs((U[:, 0] * 4) % 2 - 1)], 1))
def sahra(d):  # tekerlekli sahra topu (kendi tasarım; 7,5 cm sınıfı): namlu +z, kalkan, çatal kuyruk
    g = Yap(201); z = g.z; ek = d == 0; H = HAKI; yk = 1.08; n = (12, 7, 4)[d]
    for s in (1, -1): teker(g, (s * .78, .66, .0), .66, d)
    if d < 2: g.tomruk((-.78, .66, 0), (.78, .66, 0), .045, .045, 6, 'demir', uc=(0, 0), ton=.9)
    namlu(g, [(-.75, 0), (-.75, .115), (-.45, .118), (-.42, .098), (.2, .090), (.24, .078), (1.65, .056), (1.68, .072), (1.80, .070), (1.80, .040), (1.45, .034)] if ek else [(-.75, 0), (-.75, .115), (.2, .09), (1.8, .06), (1.8, 0)], (0, yk, 0), n, A([.62, .66, .55]), .05)
    if d < 2:  # beşik + geri tepme silindiri
        namlu(g, [(-.35, 0), (-.35, .07), (.85, .066), (.86, 0)], (0, yk - .155, 0), (8, 5)[d], H * .8, .05); g.sac((0, yk - .06, .1), (.16, .10, .95), donX(-.05), pah=.006 if ek else 0, ton=H * .9)
        g.kiris((0, .66, -.02), (0, yk - .12, .0), .28, .26, 'demir', ust=(0, 0, 1), pah=.01 if ek else 0, uc=(0, 0), ton=H)
    # kalkan: eğimli iki parça sac, perçinli; ortada yarık
    kal = .012
    for s in (1, -1):
        X0, X1 = .13, .74; P = A([(s * X0, .62, .30), (s * X1, .62, .24), (s * X1, 1.42, .16), (s * (X1 - .10), 1.62, .10), (s * X0, 1.62, .13)]); f = A([[0, 1, 2], [0, 2, 3], [0, 3, 4]]); f = f if s > 0 else f[:, ::-1]; y0, y1 = vb('pas', 0, 1); uv = lambda P: np.stack([P[:, 0] * .5 + .3 * s, y0 + (y1 - y0) * np.abs(((P[:, 1] / .27) % 2) - 1)], 1); Q = A([(x * (X0 + .61 * i / 1), y, 0) for i, x, y in ((0, s, 0),)]); 
        for t, ff in ((0, f), (-kal, f[:, ::-1])): PP = P + (0, 0, t); g.ek(PP, ff, uv(PP), r=H * (1. if t == 0 else .8), k=1)
        if ek: [g.civata(P[a] * (1 - t) + P[b] * t + A([-s * .035 if a == 1 else 0, .03 if a == 0 else 0, .003]), (0, .1, 1), .014, .008, 5, ton=.75) for a, b in ((0, 1), (1, 2)) for t in (.12, .37, .62, .88)]
    if d < 2: g.sac((0, .92, .235), (.27, .36, .012), donX(-.10), ton=H * .92); g.sac((0, 1.50, .125), (.27, .22, .012), donX(-.05), ton=H * .92)
    # kuyruk (tek kutu kiriş) + mahmuz + koltuklar
    g.kiris((0, .70, -.02), (0, .16, -2.35), .22 if d else .20, .17, 'pas', pah=.012 if ek else 0, uc=(0, 1), ton=H, daral=.72)
    if d < 2: g.sac((0, .06, -2.42), (.34, .26, .03), donX(.5), ton=.8); g.tup([(-.14, .27, -2.2), (0, .33, -2.36), (.14, .27, -2.2)], .014, 4, 'demir')
    if ek:
        for s in (1, -1): g.tup([(s * .10, .62, -.45), (s * .34, .60, -.55), (s * .34, .72, -.58)], .014, 4, 'demir'); g.sac((s * .34, .74, -.58), (.22, .03, .20), pah=.006, ton=H); g.cark([(-.012, .11), (.012, .11), (.012, .095), (-.012, .095), (-.012, .11)], 10, 'sac', T=(donZ(-np.pi / 2), (s * .20, .93, -.10)), ton=1.4) if s > 0 else None
        g.sac((0, yk + .02, -.80), (.20, .22, .13), donX(-.05), pah=.012, ton=.8); g.tup([(.10, yk, -.82), (.21, yk + .05, -.84)], .014, 5, 'demir')
    return metalle(g, .9)
def kiyi(d):  # ağır kıyı topu: çember takviyeli uzun namlu, dökme kızak, dönen taban; namlu +z
    g = Yap(205); z = g.z; ek = d == 0; n = (18, 9, 5)[d]; yk = 1.72; C = A([.70, .69, .68])
    namlu(g, [(-1.75, 0), (-1.75, .20), (-1.62, .36), (-1.2, .40), (-.55, .40), (-.53, .37), (.05, .37), (.07, .33), (.75, .32), (.77, .275), (1.9, .245), (1.92, .22), (3.55, .165), (3.70, .20), (3.82, .20), (3.84, .115), (3.3, .10)] if ek else [(-1.75, 0), (-1.7, .34), (-.5, .40), (.7, .32), (2.0, .23), (3.84, .18), (3.84, 0)] if d == 1 else [(-1.75, 0), (-1.6, .38), (3.84, .17)], (0, yk, 0), n, C * .85, .07)
    for s in (1, -1):  # yan çerçeve levhaları
        P = A([(0, .42, -1.55), (0, .42, 1.25), (0, .95, 1.15), (0, 1.72, .32), (0, 1.80, -.22), (0, 1.30, -.95), (0, .85, -1.55)]) + A([s * .47, 0, 0]); f = [[0, i, i + 1] for i in range(1, 6)]; y0, y1 = vb('pas', 0, 1); uv = np.stack([P[:, 2] / 2, y0 + (y1 - y0) * np.abs((P[:, 1] / .28) % 2 - 1)], 1)
        for t, q in ((.045, 1), (-.045, -1)): ff = A(f)[:, ::-1] if q * s * (1 if 1 else 1) < 0 else A(f); ff = A(f)[:, ::-1] if (s * q) > 0 else A(f); g.ek(P + A([s * t, 0, 0]), ff, uv, r=C * .95, k=1)
        if d < 2:
            for i in range(7): a, b = P[i], P[(i + 1) % 7]; g.kiris(a, b, .13, .05, 'pas', ust=birim(np.cross(b - a, (1, 0, 0))), pah=0, uc=(0, 0), ton=C)
        if d < 2: g.cark([(-.10, 0), (-.10, .16), (.10, .16), (.12, .10), (.12, 0)], (12, 6)[d], 'sac', T=(donZ(-s * np.pi / 2), (s * .52, yk, 0)), ton=1.5)
        if ek:
            for i in range(9): q = P[i % 7] * .62 + P[(i + 1) % 7] * .28 + A([s * .47, 1.02, -.2]) * .10; g.civata(q + A([s * .047, 0, 0]), (s, 0, 0), .028, .018, 6)
    g.sac((0, .36, -.1), (1.35, .16, 3.0), pah=.02 if ek else 0, ton=C * .9)
    g.cark([(0, 1.62), (.12, 1.62), (.16, 1.55), (.20, 1.50), (.22, 0)] if ek else [(0, 1.62), (.2, 1.5), (.21, 0)], (26, 12, 7)[d], T=(np.eye(3), (0, .06, 0)), k=30, ton=C * .8, uv=lambda U: np.stack([U[:, 0] * 4, vb('pas', .05, .05)[0] + .055 * U[:, 1]], 1))
    if ek:
        for i in range(16): a = i * np.pi / 8; g.civata((np.sin(a) * 1.57, .205, np.cos(a) * 1.57), (0, 1, 0), .035, .03, 6)
        R = donZ(-np.pi / 2)
        for y, zz, rr in ((1.0, -.95, .34), (.86, .55, .26)):  # el çarkları
            c = A([.70, y, zz]); g.tup([c + A([0, np.cos(t) * rr, np.sin(t) * rr]) for t in np.linspace(0, 2 * np.pi, 17)], .018, 5, 'demir', ton=1.3); [g.tup([c, c + A([0, np.cos(t) * rr, np.sin(t) * rr])], .012, 4, 'demir') for t in np.arange(5) * 1.2566]; g.tup([c - A([.2, 0, 0]), c + A([.02, 0, 0])], .03, 6, 'demir')
        for i in range(3): g.sac((-.78, .55 + i * .27, -.95 + i * .32), (.42, .03, .26), pah=.004, ton=C)
        for zz in (-1.2, -.3): g.tup([(-.96, .4, zz), (-.96, 1.35, zz)], .018, 5, 'demir')
        g.tup([(-.96, 1.35, -1.2), (-.96, 1.35, -.3)], .018, 5, 'demir'); g.tomruk((-.4, 1.9, .35), (-.4, 1.62, 1.05), .07, .07, 8, 'demir', uc=(1, 1), ton=1.2); g.tup([(0, yk + .42, -.9), (0, yk + .56, -.9), (0, yk + .56, -.6), (0, yk + .41, -.6)], .02, 5, 'demir')
    if d < 2: g.sac((0, yk - .12, -1.9), (.30, .30, .22), pah=.03 if ek else 0, ton=C)
    return metalle(g, .78)
def cadir(d):  # sahra çadırı: 4,0 (z) x 3,0 x 2,15; önü +z açık; bez enleri dikişli
    g = Yap(210); z = g.z; ek = d == 0; L, W, Hc, hk = 4.0, 1.5, 2.15, .42; sr = 5 if ek else (3 if d == 1 else 1); nx = (5, 3, 2)[d]
    def bez(P00, P10, P11, P01, n, m, sark=0., nrm=(0, 1, 0), r=1.):  # P00->P10 boy (u), P00->P01 en (v) – en yönünde n dikişli şerit
        P00, P10, P11, P01 = [A(q, F8) for q in (P00, P10, P11, P01)]
        for i in range(n):
            t = z.uniform(.90, 1.04); u0 = z.uniform(0, .3)
            u = np.linspace(0, 1, m); v = A([i / n, (i + 1) / n]) if not ek else np.linspace(i / n, (i + 1) / n, 3); Uu, Vv = np.meshgrid(u, v, indexing='ij'); P = (P00 * (1 - Uu)[..., None] + P10 * Uu[..., None]) * (1 - Vv)[..., None] + (P01 * (1 - Uu)[..., None] + P11 * Uu[..., None]) * Vv[..., None]; s_ = -sark * np.sin(Uu * np.pi) * (.6 + .4 * np.sin(Vv * np.pi)) - (.018 * np.sin((Vv * n % 1) * np.pi) * np.sin(Uu * np.pi) if ek else 0); P = P + s_[..., None] * birim(A(nrm)); q = huv('bez', u0 + Uu * .7, (Vv * n - i)); 
            for ters in (False, True): g.yuzey(P[..., 0], P[..., 1], P[..., 2], q[..., 0], q[..., 1], m=KIT, ton=r * t * (.68 if ters else 1.), ters=ters, k=60)
    for s in (1, -1):
        nr = birim(A([s * (Hc - hk), W, 0])); a = [(0, Hc, L / 2 * s), (s * W, hk, L / 2 * s), (s * W, hk, -L / 2 * s), (0, Hc, -L / 2 * s)]; bez(*a, sr, nx, .07 if d < 2 else 0, nr); a = [(s * W, hk, L / 2 * s), (s * (W + .03), 0, L / 2 * s), (s * (W + .03), 0, -L / 2 * s), (s * W, hk, -L / 2 * s)]; bez(*a, max(1, sr - 1), 2, 0, (s, 0, 0), .92)
    bez((0, Hc, -L / 2), (-W * .5, 0, -L / 2 - .02), (W * .5, 0, -L / 2 - .02), (0, Hc, -L / 2), 1, 2, 0, (0, 0, -1), .9)
    for s in (1, -1):  # arka ve ön yanlar + açılmış kapı kanadı
        for zz, q, ka in ((-L / 2, -1, 0), (L / 2, 1, 1)):
            P = [(s * (W * .5 if not ka else W * .55), 0, zz), (s * (0 if not ka else .14), Hc - (.0 if not ka else .2), zz), (s * W, hk, zz), (s * W, 0, zz)]; P = A(P); y0 = huv('bez', .1 + (P[:, 0] + W) / (2 * W) * .5, 1 - P[:, 1] / Hc); f = A([[0, 3, 2], [0, 2, 1]]) if s * q > 0 else A([[0, 2, 3], [0, 1, 2]]); g.ek(P, f, y0, r=.95, k=1); g.ek(P, f[:, ::-1], y0, r=.62, k=1)
        if d < 2: g.tup([(s * .62, .9, L / 2 + .03), (s * .72, 1.25, L / 2 + .10), (s * .50, 1.35, L / 2 + .10)] if 0 else [(s * .80, .02, L / 2 + .04), (s * .72, .6, L / 2 + .09), (s * .30, 1.62, L / 2 + .05)], A([.10, .085, .05]) * 1.0, (6, 4)[d], 'cuval', ton=.72); g.u[-1] = g.u[-1] * A([.2 / 1., 1]) + A([.27, 0]) - A([np.floor(g.u[-1][..., 0].min()) * .2, 0])
    if d < 2:
        for zz in (-L / 2 + .02, L / 2 - .02): g.tomruk((0, 0, zz), (0, Hc + .16, zz), .035, .03, (6, 4)[d], uc=(0, 1))
        if ek: g.tomruk((0, Hc - .03, -L / 2), (0, Hc - .03, L / 2), .03, .03, 5, uc=(0, 0))
        y0, y1 = vb('hucre', .2, .8); ip = lambda a, b: g.tup([a, (A(a) + A(b)) / 2 - A([0, .05, 0]), b] if ek else [a, b], .009, 3, 'dal', ton=1.35)
        for s in (1, -1):
            for zz in ((-1.9, -.65, .65, 1.9) if ek else (-1.9, 1.9)): ip((s * W, hk, zz), (s * (W + .85), .04, zz * 1.05)); g.tomruk((s * (W + .82), -.1, zz * 1.05), (s * (W + .92), .14, zz * 1.05), .022, .018, 4, uc=(0, 1))
        for q in (1, -1): ip((0, Hc + .10, q * L / 2), (0, .04, q * (L / 2 + 1.3))); g.tomruk((0, -.1, q * (L / 2 + 1.27)), (0, .15, q * (L / 2 + 1.36)), .022, .018, 4, uc=(0, 1))
    return g
def sandikA(d):
    g = Yap(220); sandik(g, (-.38, 0, 0), (.95, .52, .60), .08, d); sandik(g, (.62, 0, .06), (.80, .46, .55), -.22, d); sandik(g, (-.18, .56, -.02), (.80, .42, .52), .32, d)
    if d < 2: sandik(g, (.55, .50, .02), (.46, .26, .30), .6, d, False)
    return g
def sandikB(d):
    g = Yap(222); sandik(g, (0, 0, 0), (1.10, .60, .70), -.05, d); sandik(g, (.15, .645, .02), (.95, .48, .58), .15, d); sandik(g, (-.98, 0, .12), (.70, .44, .50), .45, d); 
    if d < 2: sandik(g, (.02, 1.17, .0), (.55, .28, .34), -.4, d, False)
    if d == 0:  # dayalı kürek + halat kangalı
        g.tomruk((.78, 0, .52), (.52, 1.30, .36), .018, .016, 5, 'dal', uc=(0, 1), ton=1.3); g.sac((.795, .12, .535), (.20, .26, .008), donZ(.2) @ donX(-.12), ton=.7)
        for k in range(3): g.tup([(-.95 + np.cos(t) * .15, .50 + k * .028, .12 + np.sin(t) * .13) for t in np.linspace(0, 2 * np.pi, 10)], .015, 4, 'dal', ton=1.4)
    return g
def ficilar(d):
    g = Yap(230); fici(g, (0, 0, 0), donY(.3), .30, .88, d); fici(g, (.66, 0, .12), donY(1.3), .30, .88, d); fici(g, (.30, 0, -.58), donY(2.), .30, .88, d); fici(g, (-.72, .30, .10), donY(.35) @ donX(np.pi / 2), .30, .88, d); return g
def telgraf(d):  # 7,6 m direk, iki travers, porselen fincanlar; teller ayrı çizilir (kit.json -> tel)
    g = Yap(240); ek = d == 0; n = (9, 5, 3)[d]; g.tomruk((0, -.4, 0), (.05, 7.6, .02), .155, .095, n, bol=4 if ek else 1, egri=.03 if ek else 0, uc=(0, 1), pah=.02 if ek else 0)
    for y, w in ((7.15, 1.0), (6.55, 1.0)):
        g.kiris((-w, y, .13), (w, y, .13), .09, .11, 'k0', pah=.010 if ek else 0, uc=(1, 1))
        if d < 2: [g.kiris((s * .62, y - .04, .17), (s * .04, y - .50, .11), .02, .045, 'pas', pah=0, uc=(0, 0)) for s in (1, -1)]
        for x in (-.88, -.40, .40, .88):
            if d < 2: g.cark([(0, .012), (.05, .012), (.05, .038), (.075, .042), (.10, .030), (.115, .034), (.135, .024), (.142, 0)] if ek else [(0, .02), (.05, .04), (.14, .02), (.142, 0)], (7, 4)[d], 'tas', T=(np.eye(3), (x, y + .055, .13)), ton=1., uv=lambda U: huv('tas', .42 + U[:, 0] * .03, .5 + U[:, 1] * .1))
    if ek:
        for y in np.arange(2.4, 6.2, .42): s = 1 if int(y / .42) % 2 else -1; g.tup([(s * .10, y, 0), (s * .24, y + .005, 0), (s * .25, y + .03, 0)], .011, 4, 'demir', ton=1.2)
    return g
def iskele(d):  # 6 m'lik iskele parçası (z), 2,4 m en; döşeme üstü y=.95, kök deniz yüzünde (y=0); kazıklar -4,2'ye
    g = Yap(250); z = g.z; ek = d == 0; W, L, yt = 1.2, 6.0, .95; n = (8, 5, 3)[d]
    for zz in (-2.4, 0., 2.4):
        for s in (1, -1): ust = yt + (.55 + z.uniform(-.1, .15) if zz else -.05); g.tomruk((s * (W + .02), -4.2, zz), (s * (W - .04), ust, zz + z.uniform(-.03, .03)), .125, .105, n, bol=2 if ek else 1, egri=.02 if ek else 0, uc=(0, 1), pah=.015 if ek else 0, ton=g.ton(.75, 1.))
        if d < 2: g.kiris((-W - .22, yt - .28, zz + .12), (W + .22, yt - .28, zz + .12), .12, .18, 'k0', pah=.012 if ek else 0, uc=(1, 1)); g.kiris((-W, -.9, zz - .10), (W, yt - .35, zz - .10), .05, .14, 't3', pah=0, uc=(1, 1))
    if d < 2:
        for x in (-.85, 0, .85): g.kiris((x, yt - .13, -L / 2), (x, yt - .13, L / 2), .11, .15, 'k1', pah=0, uc=(1, 1), at='u', ton=g.ton(.75, .95))
    if ek:
        m = 26; q = L / m
        for i in range(m):
            if i == 17: continue
            e = W + z.uniform(-.02, .10); g.kiris((-e, yt - .025 + z.uniform(-.006, .006), -L / 2 + (i + .5) * q), (e, yt - .025 + z.uniform(-.006, .006), -L / 2 + (i + .5) * q + z.uniform(-.012, .012)), q - .016, .05, 't' + str(z.randint(5)), pah=0, uc=(1, 1), ton=g.ton(.85, 1.18), r=z.uniform(-.015, .015))
        g.tup([(W + .02 + np.cos(t) * .16, yt + .30 + t * .006, 2.4 + np.sin(t) * .16) for t in np.linspace(0, 12, 22)], .02, 4, 'dal', ton=1.4)
    else:
        for i in range(4 if d == 1 else 1): k = 4 if d == 1 else 1; z0, z1 = -L / 2 + L * i / k, -L / 2 + L * (i + 1) / k; a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; [g.ek([(-W, yt - e, z0), (W, yt - e, z0), (W, yt - e, z1), (-W, yt - e, z1)], [[0, 2, 1], [0, 3, 2]] if e == 0 else [[0, 1, 2], [0, 2, 3]], A([(.3 * i, a), (.3 * i + 1.2, b), (.3 * i + 1.2, a), (.3 * i, b)])[[0, 1, 1, 0]] * 0 + A([(.3 * i, a), (.3 * i + 1.2, a), (.3 * i + 1.2, b), (.3 * i, b)]), k=1, r=1 if e == 0 else .5) for e in (0, .06)]
        for s in (1, -1): y0, y1 = vb('k0', 0, 1); P = [(s * W, yt - .2, -L / 2), (s * W, yt - .2, L / 2), (s * W, yt, L / 2), (s * W, yt, -L / 2)]; f = A([[0, 1, 2], [0, 2, 3]]); g.ek(P, f if s < 0 else f[:, ::-1], A([(0, y1), (3, y1), (3, y0), (0, y0)]), k=1)
    return g
def tekne(d):  # ahşap sandal 5,0 x 1,55; kök su çizgisi ortası; baş +z
    g = Yap(260); z = g.z; ek = d == 0; ns, nk = ((13, 6), (7, 4), (4, 3))[d]; L = 5.0; t = np.linspace(0, 1, ns); Zs = -L / 2 + t * L + .02
    en = lambda q: .78 * np.clip(1 - np.abs((q - .44) / .58) ** 2.6, .02, 1) ** .62 * np.where(q < .44, .72 + .28 * np.minimum(1, q / .30) ** .7, 1); ust = lambda q: .42 + .36 * np.clip((q - .45) / .55, 0, 1) ** 2.0 + .10 * np.clip((.35 - q) / .35, 0, 1) ** 2; alt = lambda q: -.22 + .30 * np.clip((q - .72) / .28, 0, 1) ** 2.2 + .05 * np.clip((.15 - q) / .15, 0, 1)
    k = np.linspace(0, 1, nk); kes = lambda q, w=0: np.stack([(en(q)[:, None] - w) * np.sin(k * np.pi / 2)[None] ** .72, alt(q)[:, None] + w + (ust(q) - alt(q) - w)[:, None] * (k ** 1.7)[None], np.repeat((-L / 2 + q * L + .02)[:, None], nk, 1) * (1 + .02 * k[None] * (q[:, None] > .9))], -1)
    for s in (1, -1):
        for w, ters in ((0., s < 0), (.035, s > 0)):
            P = kes(t, w) * A([s, 1, 1]); u = np.repeat((t * L / 2)[:, None], nk, 1)
            for j in range(nk - 1):  # her kaplama tahtası ayrı şerit
                y0, y1 = vb('t' + str((j + (w > 0)) % 5), .03, .97); v = np.tile(A([y1, y0]), (ns, 1)); Q = P[:, j:j + 2].copy(); Q[:, 0, 0] += s * (.012 if ek and w == 0 and j else 0); g.yuzey(Q[..., 0], Q[..., 1], Q[..., 2], u[:, :2] + j * .23, v, m=KIT, ton=(g.z.uniform(.72, .95) if w == 0 else g.z.uniform(.55, .7)), ters=not ters, k=35)
        if d < 2: P = kes(t, .01)[:, -1] * A([s, 1, 1]) + (0, .012, 0); g.tup(P, .032, 4, 'log', ton=1.1)
    P = kes(A([0.]), 0)[0]; xs = np.r_[-P[::-1, 0], P[1:, 0]]; ys = np.r_[P[::-1, 1], P[1:, 1]]; Q = np.c_[xs, ys, np.full(len(xs), Zs[0])]; m = len(Q); a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; uv = np.c_[Q[:, 0] / 2 + .5, a + (b - a) * (Q[:, 1].max() - Q[:, 1]) / 1.0]; F = [[i, i + 1, m - 1 - i] for i in range((m - 1) // 2)] + [[i + 1, m - 2 - i, m - 1 - i] for i in range((m - 1) // 2 - 1)]; F = A(F); g.ek(Q, F, uv, r=.75, k=1); g.ek(Q + (0, 0, .03), F[:, ::-1], uv, r=.6, k=1)
    if d < 2:
        for q, y in ((.20, .27), (.45, .25), (.70, .28)): w = float(en(A([q]))[0]) * .92; zz = -L / 2 + q * L; g.kiris((-w, y, zz), (w, y, zz), .26, .035, 't' + str(z.randint(5)), pah=0, uc=(0, 0), ton=g.ton(.85, 1.1))
        g.kiris((0, alt(A([.05]))[0] - .03, -L / 2 + .1), (0, alt(A([.70]))[0] - .03, -L / 2 + .70 * L), .06, .09, 'k0', pah=0, uc=(1, 1)); g.kiris((0, alt(A([.985]))[0] - .02, L / 2 - .10), (0, ust(A([1.]))[0] + .06, L / 2 + .07), .055, .09, 'k0', ust=(0, 0, 1), pah=0, uc=(1, 1))
        if ek:
            for s in (1, -1): g.tomruk((s * .36, .33, -1.75), (s * .22, .37, 1.35), .022, .022, 5, 'dal', uc=(1, 1), ton=1.4); g.sac((s * .205, .372, 1.62), (.14, .02, .62), donY(-.045 * s), ton=1.) if 0 else g.kiris((s * .22, .37, 1.30), (s * .19, .378, 1.95), .13, .018, 't3', pah=0, uc=(1, 1))
            for q in (.10, .30, .45, .60, .78): P = kes(A([q]), .034)[0]; [g.tup([p * A([s, 1, 1]) for p in P], .018, 3, 'dal', ton=.9) for s in (1, -1)]
    return g
def tasduvar(d):  # alçak kuru taş duvar: 3,0 (x) x 1,1 (y) x ,8 (z)
    g = Yap(270); z = g.z; T = g.ton; tn = lambda: T(.50, .74) * A([1.04, .97, .88])
    if d:
        nx = (7, 3)[d - 1]; pr = A([(-.05, .40), (.5, .37), (1.0, .30), (1.08, 0), (1.0, -.30), (.5, -.37), (-.05, -.40)] if d == 1 else [(-.05, .40), (1.05, .28), (1.05, -.28), (-.05, -.40)]); xs = np.linspace(-1.5, 1.5, nx); X, J = np.meshgrid(xs, np.arange(len(pr)), indexing='ij'); q = z.uniform(-.05, .05, X.shape) * (d == 1); u = huv('tas', np.abs((X * .45 + 5) % 2 - 1), (J * .5 + .02) % 1.0 * .96 + .02); g.yuzey(X, pr[J, 0] + q, pr[J, 1] + q * .5, u[..., 0], u[..., 1], m=KIT, ton=.68, ters=False, k=40)
        for s in (1, -1): P = [(s * 1.5, *p) for p in pr]; f = [[0, i, i + 1] for i in range(1, len(pr) - 1)]; g.ek(P, f if s < 0 else A(f)[:, ::-1], A([huv('tas', .5 + p[1] * .3, .5 - p[0] * .4) for p in pr]), r=.62, k=1)
        return g
    g.sac((0, .48, 0), (2.8, 1.0, .5), ton=.12)
    for kt in range(3):
        for s in (1, -1):
            n = 6; o = .5 * (kt % 2)
            for i in range(n): x = -1.5 + (i + .5 + o * (.6 if i < n - 1 else 0)) * 3. / n + z.uniform(-.03, .03); g.kaya((np.clip(x, -1.27, 1.27), .15 + kt * .32 + z.uniform(-.02, .02), s * (.23 - kt * .025)), (.30 * z.uniform(.88, 1.12), .20 * z.uniform(.9, 1.1), .21), t=3000 + kt * 50 + i + (s > 0) * 25, ton=tn())
    for i in range(6): g.kaya((-1.25 + i * .5 + z.uniform(-.05, .05), 1.0 + z.uniform(-.03, .03), z.uniform(-.06, .06)), (.30 * z.uniform(.85, 1.1), .13, .28), t=3200 + i, ton=tn())
    return g
# --- sığınak eşyası
def masa(d):
    g = Yap(280); z = g.z; p = .006 if d == 0 else 0
    if d == 0:
        for i in range(5): g.kiris((-.78, .745, -.30 + i * .15), (.78, .745, -.30 + i * .15), .144, .034, 't' + str(z.randint(5)), pah=0, uc=(1, 1), ton=g.ton(.8, 1.05))
    else: g.kiris((-.78, .745, 0), (.78, .745, 0), .75, .034, 't1', pah=0, uc=(1, 1))
    for s in (1, -1):
        for q in (1, -1): g.kiris((s * .66, 0, q * .28), (s * .66, .73, q * .28), .07, .07, 'k1', ust=(0, 0, 1), pah=0, uc=(0, 0))
        if d < 2: g.kiris((s * .66, .20, -.28), (s * .66, .20, .28), .035, .07, 't3', pah=0, uc=(0, 0)); g.kiris((-.66, .67, s * .28), (.66, .67, s * .28), .03, .09, 't4', pah=0, uc=(0, 0))
    if d == 0:  # harita kâğıdı, matara, mum/kupa, küçük kutu
        P = A([(-.42, .764, .22), (.24, .764, .26), (.27, .764, -.22), (-.40, .764, -.24)]); g.ek(P, [[0, 1, 2], [0, 2, 3]], huv('bez', A([.1, .4, .4, .1]), A([.7, .7, .3, .3])), r=1., k=1); g.cark([(0, .035), (.085, .035), (.085, .03), (.02, .028)], 8, 'sac', T=(np.eye(3), (.45, .762, .15)), ton=1.6); g.cark([(0, .02), (.01, .055), (.05, .06), (.13, .055), (.15, .02), (.18, .018), (.18, 0)], 8, 'pirinc', T=(donY(1), (.58, .762, -.12))); sandik(g, (-.62, .762, -.12), (.24, .13, .17), .3, 1)
    return g
def ranza(d):  # iki katlı: 2,0 (x) x ,85 (z) x 1,72
    g = Yap(281); z = g.z
    for x in (-.98, .98):
        for q in (.39, -.39): g.kiris((x, 0, q), (x, 1.72, q), .08, .08, 'k0', ust=(0, 0, 1), pah=.008 if d == 0 else 0, uc=(0, 1))
        if d < 2: g.kiris((x, 1.62, -.39), (x, 1.62, .39), .04, .10, 't3', pah=0, uc=(0, 0))
    for y in (.38, 1.18):
        for q in (.40, -.40): g.kiris((-.98, y, q), (.98, y, q), .04, .13, 't' + str(z.randint(5)), pah=0, uc=(0, 0))
        g.kiris((-.95, y + .035, 0), (.95, y + .035, 0), .76, .03, 't2', pah=0, uc=(0, 0), ton=.7)
        if d < 2:  # döşek + yastık + battaniye
            nx = (9, 4)[d]; X, V = np.meshgrid(np.linspace(-.93, .93, nx), A([-.39, -.33, 0, .33, .39]) if d == 0 else A([-.39, 0, .39]), indexing='ij'); Y = y + .05 + .11 * (1 - (np.abs(V) / .39) ** 6) + (z.uniform(-.012, .012, X.shape) if d == 0 else 0); q = huv('bez', .1 + (X + 1) * .4, .5 + V * 1.2); g.yuzey(X, Y, V, q[..., 0], q[..., 1], m=KIT, ton=.95, ters=True, k=70); g.torba((-.68, y + .14, 0), np.pi / 2 + .06, .60, .36, .12, d=d, tip=1)
            if d == 0: g.tup([(.62, y + .22, -.36), (.62, y + .225, 0), (.62, y + .22, .36)], .09, 8, 'cuval', ton=A([.62, .60, .55])); [g.cark([(0, .088), (.001, 0)], 8, 'bez', T=(donX(s * np.pi / 2), (.62, y + .22, s * .36)), ton=.6) for s in (1, -1)]
    if d == 0:  # merdiven
        for y in (.65, .92, 1.45): g.tomruk((.60, y, .43), (.96, y, .43), .018, .018, 5, 'dal', uc=(0, 0), ton=1.3)
        g.tomruk((.60, .1, .43), (.60, 1.6, .43), .022, .02, 5, 'dal', uc=(0, 1), ton=1.3)
    return g
def raf(d):  # 1,2 x ,34 x 1,75 raf; teneke, kutu, şişe
    g = Yap(282); z = g.z
    for x in (-.60, .60): [g.kiris((x, 0, q), (x, 1.75, q), .05, .05, 't3', ust=(0, 0, 1), pah=0, uc=(0, 1)) for q in ((.14, -.14) if d < 2 else (0,))]
    for i, y in enumerate((.30, .75, 1.20, 1.62)):
        g.kiris((-.62, y, 0), (.62, y, 0), .34, .028, 't' + str(z.randint(5)), pah=0, uc=(1, 1), ton=g.ton(.8, 1.))
        if d == 2 or i == 3: continue
        x = -.52
        while x < .50:
            k = z.randint(4); zz = z.uniform(-.05, .05)
            if k == 0: sandik(g, (x + .10, y + .014, zz), (.22, .16, .18), z.uniform(-.2, .2), 1); x += .27
            elif k == 1: r = .05; g.cark([(0, r), (.13, r), (.13, 0)], (8, 5)[d], 'sac', T=(donY(z.rand() * 6), (x + .06, y + .014, zz)), ton=A([1.6, 1.5, 1.4]) * z.uniform(.6, 1.1)); x += .125
            elif k == 2: g.cark([(0, .036), (.14, .036), (.18, .014), (.24, .013), (.24, 0)], (8, 5)[d], 'pirinc', T=(np.eye(3), (x + .05, y + .014, zz)), ton=A([.55, .62, .45]) * z.uniform(.7, 1.2)); x += .10
            else: x += .09
    return g
def esya(d):  # üçü bir arada: arka duvar boyunca (oda ≥4 x 2,6 m); kök: duvar dibi ortası, önü +z
    g = Yap(1); ekle(g, ranza(d), None, (-1.15, 0, .45)); ekle(g, raf(d), None, (.55, 0, .20)); ekle(g, masa(d), donY(np.pi / 2), (1.75, 0, .95)); return g
for ad, f, tur, ao_ in (('Siginak_Masa', masa, 'esya', {}), ('Siginak_Ranza', ranza, 'esya', {}), ('Siginak_Raf', raf, 'esya', {}), ('Siginak_Esya', esya, 'esya', {}), ('SahraTopu', sahra, 'top', {}), ('KiyiTopu', kiyi, 'top', dict(menzil=1.2)), ('Cadir', cadir, 'cadir', dict(menzil=1.2)), ('SandikYigin_A', sandikA, 'yigin', {}), ('SandikYigin_B', sandikB, 'yigin', {}), ('FiciYigin', ficilar, 'yigin', {}), ('TelgrafDirek', telgraf, 'direk', {}), ('Iskele', iskele, 'iskele', dict(zemin=None)), ('Tekne', tekne, 'tekne', dict(zemin=None)), ('TasDuvar', tasduvar, 'duvar', {})): kit(ad, tur=tur, ao=ao_)[:] = [f(d) for d in range(3)]
PIS = {}
def pis(ad, d=0):
    if (ad, d) not in PIS: k = KITLER[ad]; PIS[ad, d] = pisir(k['lod'][d], **{**dict(zemin=0.), **k['ao']})
    return PIS[ad, d]
if __name__ == '__main__':
    for ad, k in KITLER.items(): print(ad, [g.ucgen for g in k['lod']])
