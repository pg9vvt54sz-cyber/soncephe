# 3. grup GozetlemeKulesi + Bayrak, 4. grup DemirEngel + TelCit
from parca import *
KITLER = {}
def kit(ad, **b): KITLER[ad] = dict(lod=[], bilgi=b, ao=b.pop('ao', {})); return KITLER[ad]['lod']
YP, PL, SX, SG, SZ = 5.2, 1.8, -.72, 1.10, 5.0   # platform üstü, yarı en, merdiven ekseni x, eni, uzunluğu (z)
SAC, MAH = 7.42, 8.62  # saçak kirişi, mahya
AY = lambda t: 1.72 + (1.42 - 1.72) * t  # ayak ekseni (0 yer, 1 platform altı)
def yigma(g, c, r, h, d, t):  # taş kaide: çekirdek + tek tek taşlar
    n = (9, 6, 4)[d]; g.cark([(0, r * 1.12), (h * .55, r * 1.0), (h, r * .74), (h + .01, 0)], n, 'tas', T=(donY(t), c), ton=.45 if d == 0 else .72, k=30, uv=lambda U: huv('tas', (U[:, 0] * 2.4) % 1 * .9 + .05, U[:, 1]))
    if d == 0:
        z = np.random.RandomState(t)
        for kt, (y, m, rr) in enumerate(((h * .16, 10, 1.10), (h * .52, 9, 1.0), (h * .88, 8, .84))):
            for i in range(m): a = (i + .5 * kt + z.uniform(-.15, .15)) * 2 * np.pi / m; q = z.uniform(.85, 1.15); g.kaya((c[0] + np.sin(a) * r * rr * .90, y + z.uniform(-.03, .03), c[2] + np.cos(a) * r * rr * .90), (.205 * q, .135 * q, .18 * q), t=t * 50 + kt * 12 + i, ton=g.ton(.62, .84) * A([1.04, .97, .88]))
def kule(d):
    g = Yap(17); z = g.z; ek = d == 0; T = lambda a=.86, b=1.12: g.ton(a, b); p = .014 if ek else 0
    for i, (sx, sz) in enumerate(((1, 1), (-1, 1), (-1, -1), (1, -1))):
        yigma(g, (sx * 1.72, 0, sz * 1.72), .50, .50, d, i + 3); a, b = AY(0), AY(1); g.tomruk((sx * a, .30, sz * a), (sx * b, YP - .28, sz * b), .245, .205, (14, 5, 3)[d], bol=5 if ek else 1, egri=.035 if ek else 0, uc=(0, 0), ton=T(.95, 1.12))
    # çaprazlar (4 yüz) + cıvatalar
    for i in range(4):
        R = donY(i * np.pi / 2); yk = lambda x, y, o: R @ A([x, y, AY((y - .3) / 4.6) + o])
        for s in (1, -1):
            o = .20 + (.045 if s > 0 else -.02); y0, y1 = 1.0, 4.45; 
            if d == 2:
                if i % 2 == (0 if s > 0 else 1) or True: q0, q1 = yk(s * AY(.15), y0, o), yk(-s * AY(.9), y1, o); w = A([0, .09, 0]); y_ = vb('t3', 0, 1); f = [[0, 1, 2], [0, 2, 3]]; g.ek([q0 - w, q1 - w, q1 + w, q0 + w], f if (R.T @ (q1 - q0))[0] > 0 else A(f)[:, ::-1], A([(0, y_[1]), (2, y_[1]), (2, y_[0]), (0, y_[0])])[A(f if (R.T @ (q1 - q0))[0] > 0 else A(f)[:, ::-1])], k=1)
                continue
            p0, p1 = yk(s * (AY(.15) + .16), y0, o), yk(-s * (AY(.9) + .16), y1, o); g.kiris(p0, p1, .07, .20, ('t3', 't4')[i % 2], ust=(0, 1, 0), pah=p, uc=(ek, ek), ton=T())
            if ek:
                for q in (p0 + (p1 - p0) * .045, p0 + (p1 - p0) * .955): g.civata(q + R[:, 2] * .036, R[:, 2], .032, .018, 6)
        if ek:
            g.civata(yk(0, (1.0 + 4.45) / 2, .285), R[:, 2], .036, .02, 6)
            for s in (1, -1):  # ayak başı demir kuşak levhası
                c = yk(s * (AY(.97) + .0), 4.72, .235); g.sac(c, (.30, .15, .012), R, pah=.003, ton=.85); [g.civata(c + R @ A([x, 0, .006]), R[:, 2], .022, .014, 6) for x in (-.10, .10)]
            for s in (1, -1): g.kaya(R @ A([s * 1.35, .04, 1.95]) + A([z.uniform(-.2, .2), 0, z.uniform(-.2, .2)]), (.11, .07, .09), t=1500 + i * 3 + (s > 0), ton=g.ton(.62, .84))
    # döşeme çerçevesi
    e = PL + .06
    for i in range(4):
        R = donY(i * np.pi / 2); u = .22 if i % 2 == 0 else 0
        if d == 2: continue
        g.kiris(R @ A([-e - u, YP - .16, e]), R @ A([e + u, YP - .16, e]), .14, .30, ('k0', 'k1')[i % 2], pah=p * 1.3, bol=2 if ek else 1, egri=.006 if ek else 0, uc=(ek, ek), ton=T())
        if ek:
            for x in (-1.45, -.5, .5, 1.45): g.civata(R @ A([x, YP - .16, e + .07]), R[:, 2], .034, .018, 6)
    if d == 2:
        y0, y1 = vb('k0', 0, 1)
        for i in range(4): R = donY(i * np.pi / 2); P = A([(-e, YP - .3, e), (e, YP - .3, e), (e, YP, e), (-e, YP, e)]) @ R.T; g.ek(P, [[0, 1, 2], [0, 2, 3]], A([(0, y1), (1.9, y1), (1.9, y0), (0, y0)]), k=1)
    if ek:
        for x in (-1.1, -.37, .37, 1.1): g.kiris((x, YP - .16, -PL), (x, YP - .16, PL), .10, .20, 'k1', pah=0, uc=(0, 0), at='u', ton=T(.7, .85))
        n = 17; q = 2 * PL / n
        for i in range(n): zz = -PL + (i + .5) * q; g.kiris((-PL, YP - .022 + z.uniform(-.004, .004), zz), (PL, YP - .022 + z.uniform(-.004, .004), zz), q - .010, .044, 't' + str(z.randint(5)), pah=0, uc=(0, 0), ton=T(.85, 1.12))
    else:
        a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]
        for y, f in ((YP, [[0, 2, 1], [0, 3, 2]]), (YP - .2, [[0, 1, 2], [0, 2, 3]])):
            m = 4 if d == 1 else 1
            for i in range(m): z0, z1 = -PL + 2 * PL * i / m, -PL + 2 * PL * (i + 1) / m; g.ek([(-PL, y, z0), (PL, y, z0), (PL, y, z1), (-PL, y, z1)], f, A([(i * .3, a), (i * .3 + 1.8, a), (i * .3 + 1.8, b), (i * .3, b)]), r=.9 if y == YP else .5, k=1)
    # korkuluk: yatay tahtalar + dış lata + küpeşte
    KY = 1.06
    def panel(R, x0, x1):
        L = x1 - x0
        if d:
            a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; P = A([(x0, YP, PL + .02), (x1, YP, PL + .02), (x1, YP + KY, PL + .02), (x0, YP + KY, PL + .02)]) @ R.T; U = A([(0, b), (L / 2, b), (L / 2, a), (0, a)]); g.ek(P, [[0, 1, 2], [0, 2, 3]], U, k=1); g.ek(P, [[0, 2, 1], [0, 3, 2]], U, k=1, r=.7)
            if d == 2: return
        if ek:
            y = YP + .02
            for x_ in (x0 + .05, x1 - .05): [g.civata(R @ A([x_, YP + .1 + .2 * i_, PL + .062]), R[:, 2], .009, .006, 4) for i_ in range(5)]
            for h in (.20, .195, .20, .19, .19): g.kiris(R @ A([x0, y + h / 2, PL + z.uniform(-.006, .006)]), R @ A([x1, y + h / 2, PL + z.uniform(-.006, .006)]), .034, h - .008, 't' + str(z.randint(5)), pah=0, uc=(0, 0), ton=T(.82, 1.12)); y += h
            n = max(2, round(L / .62) + 1)
            for i in range(n): x = x0 + .05 + (L - .10) * i / (n - 1); g.kiris(R @ A([x, YP - .02, PL + .040]), R @ A([x + z.uniform(-.01, .01), YP + KY - .04, PL + .040]), .085, .042, 't3', ust=R[:, 2], pah=0, uc=(0, 0), at='a', ton=T())
        g.kiris(R @ A([x0 - .06, YP + KY - .02, PL + .015]), R @ A([x1 + .06, YP + KY - .02, PL + .015]), .15, .055, 'k0', pah=p * .7, uc=(ek, ek), ton=T(.95, 1.15))
    k0, k1 = SX - SG / 2 - .03, SX + SG / 2 + .03; panel(np.eye(3), k1, PL); panel(np.eye(3), -PL, k0)
    for i in (1, 2, 3): panel(donY(i * np.pi / 2), -PL, PL)
    # dikmeler, saçak kirişleri, makas, merteks
    dik = [(sx * (PL - .07), sz * (PL - .07)) for sx in (1, -1) for sz in (1, -1)] + ([(PL - .07, 0), (-PL + .07, 0), (.12, -PL + .07)] if d < 2 else [])
    for i, (x, zz) in enumerate(dik): r = .095 if i < 4 else .072; g.tomruk((x, YP - .1, zz), (x, SAC, zz), r, r * .92, (8, 4, 3)[d], uc=(0, 0), bol=2 if ek else 1, egri=.008 if ek else 0, ton=T(.92, 1.1))
    if d < 2:
        for s in (1, -1): g.kiris((s * (PL - .07), SAC + .06, -PL - .38), (s * (PL - .07), SAC + .06, PL + .38), .13, .15, 'k0', pah=p, uc=(ek, ek), ton=T(.85, 1.)); g.kiris((-PL - .22, SAC - .04, s * (PL - .07)), (PL + .22, SAC - .04, s * (PL - .07)), .12, .15, 'k1', pah=p, uc=(ek, ek), ton=T(.85, 1.))
        g.kiris((0, MAH - .10, -PL - .40), (0, MAH - .10, PL + .40), .11, .16, 'k0', pah=0, uc=(ek, ek), ton=T(.8, .95)); W = 2.42; yy = lambda x: MAH - (MAH - SAC - .10) * abs(x) / (PL - .07)
        for zz in ([-PL - .30, -PL + .07, -.62, .62, PL - .07, PL + .30] if ek else [-PL + .07, PL - .07]):
            for s in (1, -1): g.kiris((0, yy(0) - .06, zz), (s * W, yy(W) - .06, zz), .075, .12, 't4', pah=0, uc=(0, ek), at='', ton=T(.75, .95))
        if ek:
            for zz in (PL - .07, -PL + .07): g.kiris((0, SAC + .03, zz), (0, MAH - .15, zz), .11, .11, 'k1', ust=(0, 0, 1), pah=0, uc=(0, 0)); [g.kiris((s * .06, SAC + .12, zz), (s * .86, yy(.86) - .14, zz), .07, .10, 't3', pah=0, uc=(0, 0)) for s in (1, -1)]
            for i, (x, zz) in enumerate(dik[:4]):  # köşe payandaları
                g.kiris((x, SAC - .52, zz), (x - np.sign(x) * .46, SAC - .08, zz), .06, .09, 't4', pah=0, uc=(0, 0)); g.kiris((x, SAC - .52, zz), (x, SAC + .01, zz - np.sign(zz) * .46), .06, .09, 't4', pah=0, uc=(0, 0))
    # çatı: padavra
    W, Z0 = 2.46, PL + .52; eg = np.hypot(W, (MAH - SAC - .10) * W / (PL - .07)); yy = lambda x: MAH + .015 - (MAH - SAC - .10) * abs(x) / (PL - .07)
    for s in (1, -1):
        if ek:
            sr = 7; nn = 17; q = 2 * Z0 / nn; al = np.arctan2(yy(0) - yy(W), W); nv = A([s * np.sin(al), np.cos(al), 0]); bo = A([s * np.cos(al), -np.sin(al), 0]); P, F, U, R_ = [], [], [], []
            for i in range(sr):
                for j in range(nn):
                    t0 = eg * i / sr - .09; t1 = eg * (i + 1) / sr + z.uniform(-.03, .05) + .02; zz0, zz1 = -Z0 + j * q + .006, -Z0 + (j + 1) * q - .006; ya = z.uniform(-.02, .02); k_ = .040 + z.uniform(0, .022); a0 = bo * max(t0, 0) + nv * .010; a1 = bo * t1 + nv * k_; o = A([0, yy(0), 0]); zv = A([0, 0, 1.]); ro = 't' + str(z.randint(5)); y0, y1 = vb(ro, .02, .98); u = z.rand(); L = (t1 - t0) / 2; n0 = len(P); al_ = a1 - nv * .026
                    P += [o + a0 + zv * zz0, o + a0 + zv * zz1, o + a1 + zv * (zz1 + ya), o + a1 + zv * (zz0 + ya), o + al_ + zv * (zz1 + ya), o + al_ + zv * (zz0 + ya)]; f = [[0, 1, 2], [0, 2, 3], [3, 2, 4], [3, 4, 5], [6, 3, 5], [2, 7, 4]]; P += [o + a0 + zv * (zz0 + ya * 0) - nv * .012, o + a0 + zv * zz1 - nv * .012]; uv = A([(u, y0), (u, y1), (u + L, y1), (u + L, y0), (u + L + .012, y1), (u + L + .012, y0), (u, y0 + .004), (u, y1 - .004)]); f = A(f) if s > 0 else A(f)[:, ::-1]; F += list(f + n0); U += list(uv[f]); R_ += [T(.74, 1.12) * .98] * 2 + [A([.75, .75, .75])] * 4
            g.ek(P, F, A(U), r=A(R_), k=1, kay=False)
        a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; m = 1 if d == 2 else 3
        for alt in (0, 1):
            if alt == 0 and ek: continue
            for i in range(m):
                z0, z1 = -Z0 + 2 * Z0 * i / m, -Z0 + 2 * Z0 * (i + 1) / m; dy = -.03 if alt else (.02 if d else 0); P = [(0, yy(0) + dy, z0), (s * W, yy(W) + dy, z0), (s * W, yy(W) + dy, z1), (0, yy(0) + dy, z1)]; f = [[0, 2, 1], [0, 3, 2]]; f = A(f) if (s > 0) != bool(alt) else A(f)[:, ::-1]; u = A([(i * .4, a), (i * .4 + eg / 2, a), (i * .4 + eg / 2, b), (i * .4, b)]); g.ek(P, f, u, r=.88 if alt else .92, k=1)
        if ek:
            for xx in (.55, 1.10, 1.65, 2.18): g.kiris((s * xx, yy(xx) - .055, -Z0 + .04), (s * xx, yy(xx) - .055, Z0 - .04), .10, .045, 't' + str(z.randint(5)), ust=(s * .5, 1, 0), pah=0, uc=(1, 1), at='u', ton=T(.8, 1.05))
    if d < 2: g.kiris((0, MAH + .035, -Z0 - .02), (0, MAH + .035, Z0 + .02), .20, .05, 't2', pah=0, uc=(ek, ek), at='a', ton=T(.8, 1.))
    # merdiven
    n = 20; yb, zb = YP / n, SZ / n; z1 = PL + .06; ss = lambda s: SX + s * (SG / 2 + .02)
    for s in (1, -1):
        yon = birim(A([0, YP, -SZ])); p0 = A([ss(s), 0, z1 + SZ + .05]); p1 = A([ss(s), YP - .02, z1 + .05])
        if d < 2: g.kiris(p0 + yon * .08, p1, .065, .27, 'k0', pah=p, bol=2 if ek else 1, egri=.006 if ek else 0, uc=(ek, 0), ton=T(.95, 1.12))
        else: y0, y1 = vb('k0', 0, 1); w = A([0, .15, 0]); P = [p0 - w * .2, p1 - w, p1 + w, p0 + w]; f = A([[0, 1, 2], [0, 2, 3]]); u = A([(0, y1), (3.6, y1), (3.6, y0), (0, y0)]); g.ek(P, f, u, k=1); g.ek(P, f[:, ::-1], u, k=1)
        # tırabzan
        r0, r1 = p0 + A([s * .03, 1.0, .02]), p1 + A([s * .03, 1.0, -.0])
        if d < 2:
            g.kiris(r0 - yon * .12, r1 + yon * .05, .06, .085, 'k1', pah=p * .7, uc=(ek, ek), ton=T(.95, 1.15))
            for i in range(6 if ek else 4): t = (i + .15) / (5.3 if ek else 3.3); q = p0 + (p1 - p0) * t; q = q + A([s * .055, 0, 0]); g.kiris(q - A([0, .16 if i else q[1], 0]), q + A([0, .98, 0]), .06, .075, 't4', ust=(0, 0, 1), pah=0, uc=(0, 0), ton=T())
        else: y0, y1 = vb('t4', 0, 1); w = A([0, .05, 0]); P = [r0 - w, r1 - w, r1 + w, r0 + w]; f = A([[0, 1, 2], [0, 2, 3]]); u = A([(0, y1), (3.6, y1), (3.6, y0), (0, y0)]); g.ek(P, np.r_[f, f[:, ::-1]], u, k=1)
    if d == 2: a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; P = [(ss(-1), 0, z1 + SZ), (ss(1), 0, z1 + SZ), (ss(1), YP, z1), (ss(-1), YP, z1)]; u = A([(0, 3 * b - 2 * a), (.55, 3 * b - 2 * a), (.55, a), (0, a)]); u[:, 1] = A([b, b, a, a]); g.ek(P, [[0, 1, 2], [0, 2, 3]], u, k=1); g.ek(P, [[0, 2, 1], [0, 3, 2]], u, k=1, r=.6)
    else:
        for i in range(1, n): y = i * yb; zz = z1 + SZ - i * zb + .10; g.kiris((ss(-1), y - .022 + z.uniform(-.006, .006), zz + z.uniform(-.008, .008)), (ss(1), y - .022 + z.uniform(-.006, .006), zz + z.uniform(-.008, .008)), .27, .044, 't' + str(z.randint(5)), pah=0, uc=(0, 0), at='' if ek else 'as', ton=T(.88, 1.15))
    # bayrak direği, fener kolu
    g.tomruk((PL + .02, 7.55, .35), (PL + .02, 10.55, .35), .036, .026, (6, 3, 3)[d], uc=(0, 0), ton=T(.9, 1.)); 
    if ek: g.cark([(0, 0), (.02, .045), (.055, .05), (.09, .03), (.10, 0)], 7, 'pirinc', T=(np.eye(3), (PL + .02, 10.55, .35)))
    if ek: g.kiris((1.62, 4.62, 1.62), (2.42, 4.68, 1.62), .06, .07, 't4', pah=0, uc=(1, 1)); g.kiris((1.72, 4.20, 1.62), (2.12, 4.62, 1.62), .045, .055, 't4', pah=0, uc=(0, 0))
    return g
FENER = (2.36, 4.64, 1.62); BAYRAK = (PL + .02 + .03, 10.42, .35)
def bayrak(d):  # köken: direğe bağlı üst köşe; +x yönünde 1,50 x 1,00; dalga gövdeye işlenmiş
    g = Yap(1); nx, ny = ((13, 6), (5, 3), (2, 2))[d]; X, V = np.meshgrid(np.linspace(0, 1, nx), np.linspace(0, 1, ny), indexing='ij'); Z = (.13 * np.sin(X * 7.2 - V * .9) + .05 * np.sin(X * 14 + V * 2.2)) * X ** .8 if d < 2 else X * 0; Y = -V * 1.0 - X ** 1.4 * .20 + .03 * np.sin(X * 8); uv = kuv('bayrak', X, V); g.yuzey(X * 1.42, Y, Z, uv[..., 0], uv[..., 1], m=KESME, k=89, ters=True); return g
def engel(d):  # X demir engel: çapraz iki I putrel + arkaya yaslanan üçüncü; orta plaka cıvatalı
    g = Yap(5); y = .92; b = .24
    L = [((-1.05, .02, .115), (1.02, 1.86, .115), (0, 1, 0)), ((1.08, .0, -.115), (-1.0, 1.84, -.115), (0, 1, 0)), ((.03, 1.22, -.16), (-.05, .02, -1.18), (1, 0, 0))]
    for i, (a, c, u) in enumerate(L):
        if d == 2: a, c = A(a), A(c); R = eksen(c - a, u); y0, y1 = vb('pas', 0, 1); k = .11; [g.ek([a - q * k, c - q * k, c + q * k, a + q * k], [[0, 1, 2], [0, 2, 3], [0, 2, 1], [0, 3, 2]], A([(0, y1), (1.4, y1), (1.4, y0), (0, y0)]), k=1, r=.8) for q in (R[:, 0], R[:, 1])]; continue
        g.putrel(a, c, .22, .235, d=d, ust=u, ton=g.z.uniform(.88, 1.05))
    if d < 2:
        for s in (1, -1):
            R = donZ(.785 - .03) if s > 0 else donY(np.pi) @ donZ(.785); c = A([-.01, .945, s * .240]); g.sac(c, (.43, .43, .024), R, pah=.004 if d == 0 else 0, at='', ton=1.0)
            if d == 0: [g.civata(c + R @ A([x, y_, .012]), R[:, 2], .034, .022, 6, ton=1.15) for x in (-.125, .125) for y_ in (-.125, .125)]
    return g
def tel(yol, g, h=.085, ton=1., nz=(0, 0, 1)):  # tek dikenli tel şeridi
    Y = A(yol, F8); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(Y, axis=0), axis=1))]; o = g.z.rand(); tg = birim(np.gradient(Y, axis=0)); up = A([0, 1., 0]) - tg * tg[:, 1:2]; zy = np.linalg.norm(up, axis=1) < .35; up[zy] = (A([1., 0, 0]) - tg * tg[:, :1])[zy]; up = birim(up) * h / 2; P = np.concatenate([Y - up, Y + up]); n = len(Y); uv = np.concatenate([np.c_[o + L / 2, np.full(n, 46 / KH)], np.c_[o + L / 2, np.full(n, 2 / KH)]]); F = []
    for i in range(n - 1): F += [[i, i + 1, i + 1 + n], [i, i + 1 + n, i + n]]
    g.ek(P, F, uv, m=g.telm, r=ton, k=1, kay=False)
def cit(d, tur):
    g = Yap(3 if tur == 'A' else 9); z = g.z; g.telm = TELU; n = (6, 4, 3)[d]; bn = (5, 3, 2)[d]; h0 = 1.42 if tur == 'A' else 1.30; D = {-2.: (0., 0.), 0.: (.05, -.08) if tur == 'A' else (-.22, .20), 2.: (0., 0.)}
    uc = {}
    for x, (ex, ez) in D.items():
        uc[x] = (A([x, -.25, 0]), A([x + ex, h0 + (0 if abs(x) == 2 else (.06 if tur == 'A' else -.10)), ez]))
        if x == 2: continue  # sonraki parçanın direği
        a, b = uc[x]
        if d == 2: q = vb('log', 0, 1); P = [a + A([-.055, 0, 0]), a + A([.055, 0, 0]), b + A([.055, 0, 0]), b + A([-.055, 0, 0])]; g.ek(P, [[0, 1, 2], [0, 2, 3], [0, 2, 1], [0, 3, 2]], A([(0, q[0]), (0, q[1]), (.8, q[1]), (.8, q[0])]), k=1); continue
        g.tomruk(a, b, .068, .056, n, bol=2 if d == 0 else 1, egri=.012 if d == 0 else 0, uc=(0, 1), pah=.012 if d == 0 else 0, ton=g.ton(.92, 1.15))
        if d == 0 and x == (-2. if tur == 'A' else 0.): g.tomruk((x + .62, -.1, .05), (x + .03, .98, .02), .045, .04, 5, uc=(0, 1), ton=g.ton(.85, 1.05))
    yuk = (.30, .72, 1.12, 1.34) if tur == 'A' else (.36, .86, 1.16)
    for i, y in enumerate(yuk):
        if d == 2 and i in (0, 3): continue
        for x0 in (-2., 0.):
            if tur == 'B' and i == 1 and x0 == 0.:  # kopmuş tel: sarkıp yere iner
                a, b = uc[0.]; q = a + (b - a) * ((y + .25) / (b[1] + .25)); t = np.linspace(0, 1, bn); tel(np.stack([q[0] + t * 1.15, q[1] * (1 - t) ** 2.0 + .03, q[2] + .05 + t * .22], 1), g); continue
            u0, u1 = uc[x0], uc[x0 + 2]; k = lambda q: q[0] + (q[1] - q[0]) * ((y + .25) / (q[1][1] + .25)); a, b = k(u0), k(u1); t = np.linspace(0, 1, bn); s = z.uniform(.05, .13); Y = a + (b - a) * t[:, None]; Y[:, 1] -= s * 4 * t * (1 - t); Y[:, 2] += .066 * (1 if i % 2 else -1) + z.uniform(-.02, .02) * 4 * t * (1 - t); tel(Y, g, .085 if d < 2 else .10)
    # sarmal tel: iki kavisli düzlem (ön/arka)
    y0, y1 = 50 / KH, 334 / KH; hh = .92 if tur == 'A' else 1.02; oz = -.34 if tur == 'A' else .30; nx = (5, 3, 2)[d]
    for s, u0 in (((1, 0.), (-1, .5)) if d < 2 else ((1, 0.),)):
        xs = np.linspace(-2, 2, nx); vs = [0, .5, 1] if d == 0 else [0, 1]; X, V = np.meshgrid(xs, vs, indexing='ij'); Yv = -.04 + hh * (1 - V) * (1 + .05 * np.cos(X * np.pi / 2)); Z = oz + s * (.10 + .20 * np.sin(V * np.pi)) + .06 * np.cos(X * np.pi / 2 + .4) * (d == 0); g.yuzey(X, Yv, Z, u0 + (X + 2) / 4, y0 + (y1 - y0) * V, m=g.telm, k=89, ton=1. if s > 0 else .85, ters=True)
    return g
kit('GozetlemeKulesi', tur='kule', ao=dict(menzil=1.0, taban=.40))[:] = [kule(d) for d in range(3)]
kit('Bayrak', tur='bayrak', ao=dict(zemin=None), zeminsiz=1)[:] = [bayrak(d) for d in range(3)]
kit('DemirEngel', tur='engel')[:] = [engel(d) for d in range(3)]
kit('TelCit_A', tur='cit')[:] = [cit(d, 'A') for d in range(3)]
kit('TelCit_B', tur='cit')[:] = [cit(d, 'B') for d in range(3)]
PIS = {}
def pis(ad, d=0):
    if (ad, d) not in PIS: k = KITLER[ad]; PIS[ad, d] = pisir(k['lod'][d], **{**dict(zemin=0.), **k['ao']})
    return PIS[ad, d]
if __name__ == '__main__':
    for ad, k in KITLER.items(): print(ad, [g.ucgen for g in k['lod']])
