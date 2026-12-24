# 2. grup: siper duvarları, köşe direği, kum torbaları, ateş basamağı, tahta yol, köprü, iniş
from parca import *
H = 1.70; KITLER = {}   # ad -> dict(lod=[Yap…], ao=dict(...), bilgi)
def kit(ad, **b): KITLER[ad] = dict(lod=[], bilgi=b, ao=b.pop('ao', {})); return KITLER[ad]['lod']
def duv(g, x0, x1, y0, y1, z, ser, ton, alt=0, bol=2, egri=.012, yat=0., uc=False):  # duvar tahtası: üst kenar + kırık kenarlar + ön yüz
    zr = g.z; xs = np.linspace(x0, x1, bol + 1); e = zr.randn(2) * egri; dy = zr.randn(2) * .006; p = .011; P, F, U = [], [], []; u0 = zr.rand(); a, b = vb(ser, 0, 1); v = [b, b - .04 * (b - a), b - .10 * (b - a), a + .10 * (b - a), a]; v = v if zr.rand() < .5 else [a + b - q for q in v]
    for i, x in enumerate(xs):
        t = i / bol; o = np.sin(t * np.pi) * e[0]; y_0, y_1 = y0 + dy[0] * (1 - t) + dy[1] * t * .5 + .004, y1 + dy[0] * (1 - t) * .5 + dy[1] * t - .004; zz = z + o + yat * (t - .5)
        for (zq, yq), vq in zip([(-.055, y_1), (zz - p, y_1), (zz, y_1 - p), (zz, y_0 + p), (zz - p, y_0)], v): P.append((x, yq, zq)); U.append((u0 + x / 2, vq))
    for i in range(bol):
        for j in range(4): q = i * 5 + j; F += [[q, q + 1, q + 6], [q, q + 6, q + 5]]
    if uc:  # açık uç yüzü
        q = bol * 5; F += [[q, q + 1, q + 2], [q, q + 2, q + 3], [q, q + 3, q + 4]]; F += [[0, 2, 1], [0, 3, 2], [0, 4, 3]]
    return g.ek(P, F, A(U)[A(F)], r=ton, k=55, kay=False)
def direk(g, x, z, y1, r=.058, d=0, y0=-.05, egim=None):  # duvarın önündeki yuvarlak kazık: yalnız öne bakan yüzler
    e = g.z.uniform(-.03, .03, 2) if egim is None else egim; yan = np.array([-125, 125]); g.tomruk((x, y0, z), (x + e[0], y1, z + e[1]), r * 1.05, r * .95, (8, 3, 2)[d], ac=yan, uc=(0, 1), bol=(3, 1, 1)[d], egri=.012 if d == 0 else 0, ton=g.ton(.92, 1.16), pah=.012 if d == 0 else 0)
def dip(g, tohum, z0=.0, der=.34, yuk=.15):  # duvar dibine dökülmüş toprak + taş kırıkları (uçları eş)
    xs = np.linspace(-1, 1, 11); zs = A([-.04, .07, .19, der]); hs = A([1., .62, .24, -.18]); X = np.repeat(xs[:, None], 4, 1); a = X * np.pi; q = np.stack([np.cos(a) * .35, np.sin(a) * .35, a * 0 + zs], -1).reshape(-1, 3); n = gurultu(q, .26, 400 + tohum, 3).reshape(X.shape) - .5; Y = hs[None] * yuk * (1 + n * 1.5) - .01; Z = z0 + zs[None] + n * .16 * (zs > 0); g.yuzey(X, Y, Z, (X + 1) / 2, .5 + Z * .5, ton=.92, ters=True)
    r = np.random.RandomState(tohum); [g.kaya((r.uniform(-.95, .95), r.uniform(.0, .03), z0 + r.uniform(.12, der + .08)), (r.uniform(.025, .06), r.uniform(.02, .035), r.uniform(.025, .05)), t=4000 + tohum * 10 + i, ton=g.ton(.62, .95)) for i in range(7)]
def civiler(g, tohum, xs, ys, z=.004):  # büyük dövme çivi başları
    r = np.random.RandomState(tohum); [g.civata((x + r.uniform(-.02, .02), y + r.uniform(-.02, .02), z), (0, 0, 1), .0085, .005, 4, ton=.75) for x in xs for y in ys]
def dolgu(g, x0, x1, y0, y1, z, ton=.35): g.ek([(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)], [[0, 1, 2], [0, 2, 3]], np.tile(huv('kara', .5, .5), (2, 3, 1)), r=1., k=1)
def tahta(tohum, d, H0=0., yuz=True, d_=None):
    g = Yap(tohum)
    if d == 0:
        y = H0; i = 0; dolgu(g, -1, 1, H0, H - .02, -.055); kirik = {11: (5,), 24: (3,)}.get(tohum, ()); egik = {11: {2: .020, 7: -.026}, 24: {5: .030, 1: -.018, 7: .02}}.get(tohum, {})
        while y < H - .03:
            h = g.z.uniform(.165, .215); h = min(h, H - y); h = H - y if H - y - h < .10 else h; ser = 't' + str(g.z.choice([0, 1, 2, 3, 4])); z = g.z.uniform(-.022, .010); ek = g.z.rand() < .34
            if ek and i not in (0,): xk = g.z.uniform(-.35, .5); duv(g, -1, xk - .006, y, y + h, z, ser, g.ton(.78, 1.12), bol=1); duv(g, xk + .006, 1, y, y + h, z + g.z.uniform(-.014, .014), 't' + str(g.z.randint(5)), g.ton(.78, 1.12), bol=1)
            elif i in kirik:  # çatlayıp ayrılmış tahta: iki parça eğilmiş, arası karanlık
                xk = g.z.uniform(-.25, .35); e = g.z.uniform(.018, .034); t = g.ton(.86, 1.14); P0 = len(g.p); duv(g, -1, xk + .05, y, y + h * .92, z + .004, ser, t, bol=1, yat=.045); g.p[-1] = g.p[-1] - np.c_[np.zeros(len(g.p[-1])), e * (g.p[-1][:, 0] + 1) / (xk + 1.05), np.zeros(len(g.p[-1]))]; duv(g, xk - .02, 1, y + h * .06, y + h, z - .010, ser, t, bol=1, yat=-.05); g.p[-1] = g.p[-1] + np.c_[np.zeros(len(g.p[-1])), e * .6 * (1 - g.p[-1][:, 0]) / (1 - xk), np.zeros(len(g.p[-1]))]
            else:
                duv(g, -1, 1, y, y + h, z, ser, g.ton(.78, 1.12), bol=2)
                if i in egik: g.p[-1] = g.p[-1] + np.c_[np.zeros(len(g.p[-1])), egik[i] * g.p[-1][:, 0], .010 * np.ones(len(g.p[-1]))]
            y += h; i += 1
    else:
        a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; n = (H - H0) / .74 if d == 1 else (H - H0) / 1.3; ys = np.linspace(H0, H, int(np.ceil(n)) + 1); 
        for i, (p, q) in enumerate(zip(ys, ys[1:])): u = i * .37; g.ek([(-1, p, 0), (1, p, 0), (1, q, 0), (-1, q, 0)], [[0, 1, 2], [0, 2, 3]], A([[(u, b), (u + 1, b), (u + 1, a)], [(u, b), (u + 1, a), (u, a)]]), r=.92, k=1)
        g.ek([(-1, H, 0), (1, H, 0), (1, H, -.055), (-1, H, -.055)], [[0, 1, 2], [0, 2, 3]], A([[(0, a), (1, a), (1, a + .01)], [(0, a), (1, a + .01), (0, a + .01)]]), r=.9, k=1)
    if d == 0:
        dip(g, tohum); civiler(g, tohum, (-.86, -.13, .10, .90), np.arange(.13, H - .05, .19))
        if tohum == 11: g.tup([(-.02 + .066 * np.cos(t), 1.18 + .010 * np.sin(t * 2), .052 + .066 * np.sin(t)) for t in np.linspace(-.5, np.pi + .5, 8)], .0045, 3, 'demir', ton=.8); g.kiris((.30, .02, .16), (.52, 1.30, .035), .13, .032, 't4', ust=(0, 0, 1), pah=0, uc=(1, 1), ton=g.ton(.9, 1.15))
        else: g.kiris((-.62, 1.02, .030), (.88, 1.10, .030), .036, .11, 't1', ust=(0, 1, 0), pah=0, uc=(1, 1), ton=g.ton(.95, 1.15)); [g.civata((x, y, .05), (0, 0, 1), .016, .010, 6) for x, y in ((-.52, 1.03), (.78, 1.09))]
    for x, t in ((-1., 0), (-.02, 1)): direk(g, x + (g.z.uniform(-.04, .04) if t else 0), .052, H + ((.20, -.12) if tohum == 11 else (.05, .30))[t], d=d, r=.066 if t == 0 else .056, egim=(.05, .015) if t and tohum == 24 else (0, .01) if t == 0 else (-.03, .02))
    return g
def orgu(tohum, d):
    g = Yap(tohum); yo = .78; yuk = H - yo
    if d == 0:
        dolgu(g, -1, 1, .0, yo, -.055); y = 0.
        for h in (.20, .185, .20, .19): duv(g, -1, 1, y, y + h, g.z.uniform(-.02, .008), 't' + str(g.z.randint(5)), g.ton(.78, 1.10), bol=2); y += h
        dip(g, tohum); civiler(g, tohum, (-.88, -.12, .12, .9), (.10, .30, .49, .68)); nx, ny = 25, 4; xs = np.linspace(-1, 1, nx); ys = np.linspace(0, 1, ny); X, Yy = np.meshgrid(xs, ys, indexing='ij'); Z = .018 + .020 * np.cos((xs + 1) * np.pi * 4)[:, None] + .020 * np.sin(Yy * 5 + 1) * np.cos(xs * np.pi)[:, None] * .6
        g.yuzey(X, yo + yuk * Yy, Z, *np.moveaxis(kuv('orgu', (X + 1) / 2, 1 - Yy), -1, 0), m=KESME, k=89, ters=False)
        g.yuzey(*np.meshgrid(A([-1., 1]), A([yo, H]), indexing='ij'), np.full((2, 2), -.05), *np.meshgrid(A([0., 1]), A([.9, .45]), indexing='ij'), m=TOPRAK, ton=.55)
    else:
        a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; g.ek([(-1, 0, 0), (1, 0, 0), (1, yo, 0), (-1, yo, 0)], [[0, 1, 2], [0, 2, 3]], A([[(0, b), (1, b), (1, a)], [(0, b), (1, a), (0, a)]]), r=.9, k=1); g.ek([(-1, yo, .01), (1, yo, .01), (1, H, .01), (-1, H, .01)], [[0, 1, 2], [0, 2, 3]], kuv('orgu', A([0, 1, 1, 0]), A([1, 1, 0, 0]))[A([[0, 1, 2], [0, 2, 3]])], m=KESME, k=1); g.ek([(-1, yo, -.05), (1, yo, -.05), (1, H, -.05), (-1, H, -.05)], [[0, 1, 2], [0, 2, 3]], np.tile(huv('kara', .5, .5), (2, 3, 1)), r=1., k=1)
    for x, t in ((-1., 0), (.0, 1)): direk(g, x, .070, H + g.z.uniform(-.02, .18), d=d, r=.064 if t == 0 else .056, egim=(0, g.z.uniform(-.02, .02)))
    if d == 0:
        for y in (1.38,): g.tup([(-.062 * np.cos(t) * 1.02 + 0, y + .008 * np.sin(t * 3), .070 + .062 * np.sin(t) * 1.03) for t in np.linspace(-.6, np.pi + .6, 7)], .0045, 3, 'demir', ton=.8)
    return g
def toprakd(tohum, d):
    g = Yap(tohum); nx, ny = ((14, 10), (5, 4), (2, 2))[d]; xs = np.linspace(-1, 1, nx + 1); ys = np.linspace(0, 1, ny + 1); X, Yy = np.meshgrid(xs, ys, indexing='ij'); a = X * np.pi; q = np.stack([np.cos(a) * .35, np.sin(a) * .35, Yy * 1.1], -1).reshape(-1, 3); n = (gurultu(q, .30, 60 + tohum, 3).reshape(X.shape) - .5) if d < 2 else X * 0; Z = n * .30 - .03 + (1 - Yy) ** 3 * .10 + puruz(.86, 1, Yy) * .05; Xx = X.copy(); ton = np.ones((*X.shape, 3)) * (.86 + .2 * n)[..., None]; g.yuzey(Xx, Yy * H, np.clip(Z, -.16, .16), (X + 1) / 2, 1 - Yy * H / 2 - .1, ton=ton)
    if d < 2:
        direk(g, -1., .06, H + g.z.uniform(-.1, .1), d=d, r=.062, egim=(0, .0)); direk(g, .12, .085, H - .25, d=d, r=.055)
        if d == 0:
            for y in (.0, .19): duv(g, -1, 1, y, y + .185, .045 + g.z.uniform(-.01, .01), 't' + str(g.z.randint(5)), g.ton(.75, 1.05), bol=2)
            dip(g, tohum, .03); [g.kaya((g.z.uniform(-.9, .9), 1.12 + g.z.uniform(-.12, .12) if i < 6 else g.z.uniform(.5, 1.55), .01), (g.z.uniform(.07, .15), g.z.uniform(.05, .08), .07), t=tohum * 10 + i, ton=g.ton(.72, 1.0)) for i in range(10)]
            for i in range(5): x = g.z.uniform(-.8, .8); q = np.linspace(0, 1, 6); Lk = g.z.uniform(.4, .9); g.tup(np.c_[x + np.cumsum(g.z.normal(0, .04, 6)), H - .02 - q * Lk, .10 + .06 * np.sin(q * 2.5) + g.z.uniform(0, .03)], np.linspace(g.z.uniform(.011, .020), .003, 6), 3, 'dal', ton=g.z.uniform(.95, 1.2))
            for x, k in ((-.45, 'kok0'), (.55, 'kok1')): g.dortgen([(x - .5, H - .72, .16), (x + .5, H - .72, .16), (x + .5, H + .02, .07), (x - .5, H + .02, .07)], kuv(k, A([0, 1, 1, 0]), A([1, 1, 0, 0])), ton=.9)
        else: a, b = vb('t1', 0, 1)[0], vb('t2', 0, 1)[1]; g.ek([(-1, 0, .05), (1, 0, .05), (1, .375, .05), (-1, .375, .05)], [[0, 1, 2], [0, 2, 3]], A([[(0, b), (1, b), (1, a)], [(0, b), (1, a), (0, a)]]), r=.85, k=1)
    return g
def torbalar(tohum, d, tur='A'):  # 2 m'lik sıra: siper kenarı z=0, torbalar z<0 yönünde (toprağın üstünde); y=0 zemin
    g = Yap(tohum); z = g.z
    if d == 2:
        y0, y1 = vb('cuval', 0, 1); u = z.randint(4) * .25; h = .33 if tur != 'C' else .24; Pp = [(-1, -.02, .03), (1, -.02, .03), (1, h, -.06), (-1, h, -.06), (1, h, -.30), (-1, h, -.30), (1, -.02, -.42), (-1, -.02, -.42)]; v = [y1, y0 * .55 + y1 * .45, y0 * .55 + y1 * .45, y0]; return g.ek(Pp, [[0, 1, 2], [0, 2, 3], [3, 2, 4], [3, 4, 5], [5, 4, 6], [5, 6, 7]], A([[(u + (Pp[i][0] + 1) / 2 * .75, v[i // 2]) for i in f] for f in ([0, 1, 2], [0, 2, 3], [3, 2, 4], [3, 4, 5], [5, 4, 6], [5, 6, 7])]), r=.95, k=80)
    zc = -.185; j = lambda a: z.uniform(-a, a); L = dict(d=d)
    for x in A([-.75, -.25, .25, .75]) + j(.03): g.torba((x + j(.03), -.035, zc + j(.025)), j(.12), .64, .42, .205 + j(.012), egim=j(.05), orta=False, **L)
    if tur == 'A':  # iki kat boyuna, şaşırtmalı; üstekiler alttakilerin arasına oturup sarkar
        for x in A([-1., -.5, .0, .5]) + .01: g.torba((x + j(.035), .128 + j(.012), zc + .015 + j(.035)), j(.20), .67, .42, .205 + j(.018), kapali=True, egim=.05 + j(.06), yat=j(.10), sark=.034, **L)
    elif tur == 'B':  # üst sıra karışık: ikisi enine (ucu sipere sarkar)
        for x, a, b in ((-.96, .1, .66), (-.50, 1.45, .60), (-.09, 1.72, .62), (.42, -.12, .68)): g.torba((x + j(.02), .130 + j(.010), zc + .015 + j(.03)), a + j(.14), b, .43, .205 + j(.015), kapali=True, egim=(-.10 if abs(a) > 1 else j(.07)), yat=j(.08), sark=.032, **L)
    else:  # C: mazgal aralıklı, sarkmış sıra
        for x, a in ((-.99, .1), (-.47, .16), (.56, -.2)): g.torba((x + j(.02), .13, zc + .01 + j(.02)), a, .67, .42, .205, kapali=True, sark=.045, egim=j(.09), **L)
    return g
def yigin(d):  # siper kenarına atılmış toprak (parapet): 2 m, uçları eş; torbaların arkasına yaslanır
    g = Yap(77); nx, zs, hs = ((9, [-.10, -.26, -.44, -.72, -1.08, -1.55, -2.05], [.02, .19, .27, .24, .13, .045, -.05]), (3, [-.10, -.42, -1.05, -2.05], [.05, .27, .12, -.05]), (2, [-.10, -.42, -2.05], [.05, .25, -.05]))[d]; xs = np.linspace(-1, 1, nx); X = np.repeat(xs[:, None], len(zs), 1); Z = np.repeat(A(zs)[None], nx, 0); Y = np.repeat(A(hs)[None], nx, 0); a = X * np.pi
    if d == 0: q = np.stack([np.cos(a) * .33, np.sin(a) * .33, Z * 1.0], -1).reshape(-1, 3); n = gurultu(q, .34, 91, 3).reshape(X.shape) - .5; n2 = gurultu(q, .12, 92, 2).reshape(X.shape) - .5; e = np.sin(np.linspace(0, 1, len(zs)) * np.pi); Y = Y * (1 + n * .9) + n2 * .10 * e; Z = Z + n * .22 * e
    g.yuzey(X, Y, Z, (X + 1) / 2, (.40 + np.r_[0, np.cumsum(np.hypot(np.diff(zs), np.diff(hs)))] * .36)[None] + 0 * X, ton=1.0, ters=False)
    if d == 0:
        for i in range(5): z_ = g.z.uniform(-1.7, -.6); g.kaya((g.z.uniform(-.9, .9), np.interp(-z_, -A(zs), hs) + .01, z_), (.075, .05, .06), t=900 + i, ton=g.ton(1., 1.2))
    return g
def yiginkose(d):  # köşe tepesi: yarım kubbe; dışa -z
    g = Yap(78); na, nr = ((11, 5), (6, 3), (4, 2))[d]; an = np.linspace(-1.0, 1.0, na); r = np.linspace(0, 1, nr); T, Rr = np.meshgrid(an, r, indexing='ij'); Rm = 1.75; X = np.sin(T) * Rr * Rm; Z = -.24 - np.cos(T) * Rr * Rm; Y = .29 * (1 - puruz(.0, 1., Rr)) - .05 * Rr
    if d == 0: n = gurultu(np.stack([X, Y * 0, Z], -1).reshape(-1, 3), .4, 95, 3).reshape(X.shape) - .5; Y = Y + n * .14 * (1 - Rr) * (Rr > 0)
    Z = np.minimum(Z, -.10); return g.yuzey(X, Y, Z, X / 2, .42 - Z * .36, ters=False) or g
def torbakose(tohum, d):  # köşe tepesi: orijin siper kenar çizgilerinin kesiştiği nokta; dışa -z
    g = Yap(tohum)
    if d == 2: P = [(-.40, 0, .03), (.40, 0, .03), (.40, 0, -.42), (-.40, 0, -.42), (0, .36, -.18)]; return g.ek(P, [[0, 1, 4], [1, 2, 4], [2, 3, 4], [3, 0, 4]], np.tile(A([(.02, vb('cuval', .9, 1)[0]), (.23, vb('cuval', .9, 1)[0]), (.12, vb('cuval', .45, 1)[0])]), (4, 1, 1)), r=.95, k=80)
    L = [((-.23, -.035, -.20), .5, .205), ((.25, -.035, -.22), -.55, .205), ((-.18, .125, -.21), .75, .205), ((.19, .13, -.19), -.35, .20)]
    for i, (c, a, y) in enumerate(L[:4 if d == 0 else 3]): g.torba(c, a + g.z.uniform(-.08, .08), .67, .42, y, d=d, sark=.03 if i > 1 else 0., kapali=i > 1, orta=i > 1)
    return g
def kosedirek(tohum, d):  # duvar köşesi: iki kalın kazık + kuşak teli
    g = Yap(tohum); n = (9, 5, 3)[d]; g.tomruk((0, -.08, .035), (.012, H + .17, .03), .088, .078, n, bol=2 if d == 0 else 1, egri=.01 if d == 0 else 0, uc=(0, 1), pah=.014 if d == 0 else 0)
    if d < 2: g.tomruk((.0, -.08, -.07), (-.02, H + .02, -.06), .075, .07, (6, 4)[d], uc=(0, 1))
    if d == 0:
        for y in (.48, 1.33): g.tup([(.092 * np.cos(t), y + .01 * np.sin(t * 2), .034 + .092 * np.sin(t)) for t in np.linspace(0, 2 * np.pi, 11)], .005, 3, 'demir', ton=.8)
    return g
def basamak(tohum, d):  # ateş basamağı: 2 m, y 0-.55, z 0-.75
    g = Yap(tohum); h, w = .55, .75
    if d == 0:
        dolgu(g, -1, 1, 0, h - .04, w - .06); y = 0
        for q in (.18, .175, .165): P0 = len(g.p); duv(g, -1, 1, y, y + q, 0, 't' + str(g.z.randint(5)), g.ton(.72, 1.0), bol=1); g.p[-1] = g.p[-1] + (0, 0, w - .02 + g.z.uniform(-.008, .008)); y += q
        z = .0
        for q in (.20, .185, .19, .185): x = g.z.uniform(-.0, .0); g.kiris((-1, h - .02 + g.z.uniform(-.006, .006), z + q / 2), (1, h - .02 + g.z.uniform(-.006, .006), z + q / 2), q - .010, .042, 't' + str(g.z.randint(5)), pah=.008, bol=2, egri=.004, uc=(0, 0), at='a', ton=g.ton(.88, 1.15)); z += q
        for x in (-1., 0.): g.tomruk((x, -.05, w + .035), (x, h - .035, w + .02), .048, .045, 5, ac=(-120, 120), uc=(0, 1))
    else:
        a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; m = (b - a) * .72; P = [(-1, 0, w), (1, 0, w), (1, h, w), (-1, h, w), (1, h, 0), (-1, h, 0)]; g.ek(P, [[0, 1, 2], [0, 2, 3], [3, 2, 4], [3, 4, 5]], A([[(0, a + m), (1, a + m), (1, a)], [(0, a + m), (1, a), (0, a)], [(0, b), (1, b), (1, a)], [(0, b), (1, a), (0, a)]]), r=.95, k=1)
        if d == 1: [g.tomruk((x, 0, w + .035), (x, h - .035, w + .02), .048, .045, 3, ac=(-120, 120), uc=(0, 0)) for x in (-1., 0.)]
    return g
def yol(tohum, d):  # tahta yürüme yolu: 2 m uzunluk (z), .80 en; üstü y=.085
    g = Yap(tohum); w = .80
    if d == 0:
        n = 13; q = 2 / n
        for i in range(n): z = -1 + (i + .5) * q; a = g.z.uniform(-.035, .035); dx = g.z.uniform(-.03, .03); L = w / 2 + g.z.uniform(-.03, .03); g.kiris((dx - L, .068 + g.z.uniform(-.006, .008), z - a * L), (dx + L, .068 + g.z.uniform(-.006, .008), z + a * L), q - g.z.uniform(.012, .030), .030, 't' + str(g.z.randint(5)), pah=0, uc=(1, 1), at='a', ton=g.ton(.78, 1.16), r=g.z.uniform(-.03, .03))
        for x in (-.27, .27): g.kiris((x, .028, -1), (x, .028, 1), .07, .05, 'k0', pah=0, uc=(0, 0), at='ua', ton=.7)
    else:  # tahtalar enine: atlas u ekseni x'e
        a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; m = 1; k = 2
        for i in range(k): z0, z1 = -1 + 2 * i / k, -1 + 2 * (i + 1) / k; g.ek([(-w / 2, .083, z0), (w / 2, .083, z0), (w / 2, .083, z1), (-w / 2, .083, z1)], [[0, 2, 1], [0, 3, 2]], A([[(.3 * i, a), (.3 * i + .4, b), (.3 * i + .4, a)], [(.3 * i, a), (.3 * i, b), (.3 * i + .4, b)]]), r=.95, k=1)
        if d == 1:
            for s in (1, -1): x = s * w / 2; f = [[0, 1, 2], [0, 2, 3]] if s < 0 else [[0, 2, 1], [0, 3, 2]]; y0, y1 = vb('t1', .3, .7); u = A([(0, y1), (1, y1), (1, y0), (0, y0)]); g.ek([(x, 0, -1), (x, 0, 1), (x, .083, 1), (x, .083, -1)], f, u[A(f)], r=.6, k=1)
    return g
def kopru(tohum, d):  # siper üstü yaya köprüsü: 3,2 m (z) x 1,6 m; döşeme üstü y=.14; ayaklar -1,70'e iner
    g = Yap(tohum); L, w = 3.2, 1.6; yt = .14
    if d == 0:
        n = 17; q = L / n
        for i in range(n): z = -L / 2 + (i + .5) * q; a = g.z.uniform(-.02, .02); e = w / 2 + g.z.uniform(-.05, .05); y = yt - .0225 + g.z.uniform(-.006, .006); g.kiris((-e, y, z - a), (e, y + g.z.uniform(-.006, .006), z + a), q - g.z.uniform(.008, .022), .045, 't' + str(g.z.randint(5)), pah=0, uc=(1, 1), at='', ton=g.ton(.85, 1.18), r=g.z.uniform(-.02, .02))
        for x in (-.60, .60): g.kiris((x, yt - .045 - .075, -L / 2 + .04), (x, yt - .045 - .075, L / 2 - .04), .11, .15, 'k0', pah=.012, uc=(1, 1), at='u')
        for s in (1, -1):
            for x in (-.60, .60): g.kiris((x, -1.75, s * .92), (x, yt - .19, s * .92), .13, .13, 'k1', ust=(0, 0, 1), pah=.014, uc=(0, 0)); g.kiris((x + .075 * np.sign(x), -.62, s * .90), (x + .075 * np.sign(x), -.10, s * .42), .05, .10, 't3', pah=0, uc=(1, 1))
            g.kiris((-.72, yt - .235, s * .92), (.72, yt - .235, s * .92), .14, .13, 'k0', pah=.012); g.kiris((-.60, -1.35, s * .985), (.60, -.28, s * .985), .035, .12, 't1', ust=(0, 1, 0), pah=0); 
    else:
        a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]
        for i in range(4 if d == 1 else 2): k = 4 if d == 1 else 2; z0, z1 = -L / 2 + L * i / k, -L / 2 + L * (i + 1) / k; g.ek([(-w / 2, yt, z0), (w / 2, yt, z0), (w / 2, yt, z1), (-w / 2, yt, z1)], [[0, 2, 1], [0, 3, 2]], A([[(.3 * i, a), (.3 * i + .8, b), (.3 * i + .8, a)], [(.3 * i, a), (.3 * i, b), (.3 * i + .8, b)]]), k=1)
        for x in (-.60, .60): g.kiris((x, yt - .09, -L / 2), (x, yt - .09, L / 2), .5 if d == 2 else .11, .17, 'k0', pah=0, uc=(1, 1), at='u')
        if d == 1:
            for s in (1, -1):
                for x in (-.6, .6): g.kiris((x, -1.75, s * .92), (x, yt - .19, s * .92), .13, .13, 'k1', ust=(0, 0, 1), pah=0, uc=(0, 0))
    return g
BN, BY, BZ = 7, H / 7, .335  # iniş: 7 basamak
def inis(tohum, d):  # alt ön kenar kökende; -z yönünde 1,70 çıkar; iç en 1,30
    g = Yap(tohum); w = .66
    for i in range(BN):
        y, z = i * BY, -i * BZ; yu = y + BY
        if d == 0:
            g.kiris((-w - .02, y + BY / 2 + .005, z - .06), (w + .02, y + BY / 2 - .005 + g.z.uniform(-.01, .01), z - .06 + g.z.uniform(-.015, .015)), .11, BY + .01, ('k0', 'k1')[i % 2], ust=(0, 1, 0), pah=.018, bol=2, egri=.006, uc=(0, 0), at='', ton=g.ton(.88, 1.12)); nx = 5; xs = np.linspace(-w, w, nx); zs = np.linspace(z - .11, z - BZ - .02, 3); X, Z = np.meshgrid(xs, zs, indexing='ij'); Y_ = yu - .012 + g.z.uniform(-.012, .012, X.shape); g.yuzey(X, Y_, Z, X / 2 + .5, Z / 2 + i * .13, ton=.95)
            for k in range(i % 2): g.kaya((g.z.uniform(-.55, .55), yu + .004, z - .16 - g.z.rand() * .12), (.045, .028, .038), t=tohum * 50 + i * 3 + k)
        elif d == 1: a, b = vb('k0', 0, 1); P = [(-w, y, z), (w, y, z), (w, yu, z), (-w, yu, z), (w, yu, z - BZ), (-w, yu, z - BZ)]; g.ek(P[:4], [[0, 1, 2], [0, 2, 3]], A([[(0, b), (.65, b), (.65, a)], [(0, b), (.65, a), (0, a)]]), k=1); g.ek(P[2:], [[1, 0, 2], [1, 2, 3]], A([[(0, 0), (.65, 0), (.65, .17)], [(0, 0), (.65, .17), (0, .17)]]), m=TOPRAK, k=1)
    if d == 2: P = [(-w, 0, 0), (w, 0, 0), (w, H, -BN * BZ), (-w, H, -BN * BZ)]; a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; g.ek(P, [[0, 1, 2], [0, 2, 3]], A([[(0, b), (.65, b), (.65, a)], [(0, b), (.65, a), (0, a)]]), k=1)
    zs = -BN * BZ
    for s in (1, -1):  # yan duvarlar: basamak altından zemine; kalaslar
        if d == 0:
            y = 0.; 
            while y < H - .02:
                h = min(g.z.uniform(.18, .22), H - y); h = H - y if H - y - h < .1 else h; z1 = -max(0, (y + h) / BY - .2) * BZ * 0 - max(0, y / BY - 1) * BZ + .02; q = Yap(tohum * 7 + int(y * 100) + (s > 0)); duv(q, -1, 1, 0, h, 0, 't' + str(g.z.randint(5)), g.ton(.78, 1.1), bol=1); P, F, U, M, R, K = q.dizi(); zL = z1 + (0 - z1) * 0; P = A(P); lz = (P[:, 0] + 1) / 2; ze = max(zs - .05, min(0, zs)); 
                bas_, son = .02, (-(y + h) / BY) * BZ - BZ * .9 if y + h < H - .05 else zs - .05; son = max(zs - .05, -((y + h) / BY + .6) * BZ); al = 0; X_ = np.where(True, s * (w + .015) - s * P[:, 2], 0); Z_ = (al + .02) + (son - al - .02) * lz if True else 0; g.ek(np.c_[X_, P[:, 1] + y, Z_], F if s < 0 else F[:, ::-1], U if s < 0 else U[:, ::-1], r=R, k=55, kay=False); y += h
        elif d == 1: a, b = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]; P = [(s * w, 0, .02), (s * w, 0, -BZ), (s * w, H, zs), (s * w, H, .02)]; F = [[0, 2, 1], [0, 3, 2]]; F = A(F) if s > 0 else A(F)[:, ::-1]; u = A([(0, b), (BZ / 2, b), (-zs / 2, 2 * a - b), (0, 2 * a - b)]); u[:, 1] = np.where(u[:, 1] < a, a, u[:, 1]); g.ek(P, F, u[F], k=1)
        if d < 2:
            for z in (.04, -.80, -1.62): 
                yb_ = max(0, (-z / BZ)) * BY - .05; 
                if H + .1 - yb_ > .3: g.tomruk((s * (w - .045), max(yb_, -.05), z), (s * (w - .03), H + g.z.uniform(.0, .16), z), .056, .052, (7, 4)[d], uc=(0, 1), pah=.012 if d == 0 else 0)
    return g
for ad, f, th in (('SiperDuvar_Tahta', tahta, 11), ('SiperDuvar_Tahta2', tahta, 24), ('SiperDuvar_Orgu', orgu, 31), ('SiperDuvar_Toprak', toprakd, 4)): kit(ad, tur='duvar', ao=dict(zemin=0., derin=lambda X: .66 + .34 * puruz(0, 1.5, X[:, 1])))[:] = [f(th, d) for d in range(3)]
kit('SiperKose', tur='kose')[:] = [kosedirek(5, d) for d in range(3)]
for ad, t, th in (('KumTorba_A', 'A', 3), ('KumTorba_B', 'B', 8), ('KumTorba_C', 'C', 14)): kit(ad, tur='torba', ao=dict(zemin=-.02))[:] = [torbalar(th, d, t) for d in range(3)]
kit('KumTorba_Kose', tur='torba', ao=dict(zemin=-.02))[:] = [torbakose(6, d) for d in range(3)]
kit('Parapet', tur='toprak', ao=dict(zemin=None))[:] = [yigin(d) for d in range(3)]
kit('Parapet_Kose', tur='toprak', ao=dict(zemin=None))[:] = [yiginkose(d) for d in range(3)]
kit('AtesBasamak', tur='basamak')[:] = [basamak(3, d) for d in range(3)]
kit('TahtaYol', tur='yol')[:] = [yol(2, d) for d in range(3)]
kit('SiperKopru', tur='kopru', ao=dict(zemin=-1.75))[:] = [kopru(9, d) for d in range(3)]
kit('SiperBasamak', tur='inis')[:] = [inis(7, d) for d in range(3)]
PIS = {}
def pis(ad, d=0):
    if (ad, d) not in PIS: k = KITLER[ad]; PIS[ad, d] = pisir(k['lod'][d], **{**dict(zemin=0.), **k['ao']})
    return PIS[ad, d]
if __name__ == '__main__':
    for ad, k in KITLER.items(): print(ad, [g.ucgen for g in k['lod']])
