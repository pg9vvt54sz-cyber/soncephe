# 5. grup tünel + fener + kök, bitkiler (kuru), KomutaSiginak, TopTabya
from parca import *
KITLER = {}
def kit(ad, **b): KITLER[ad] = dict(lod=[], bilgi=b, ao=b.pop('ao', {})); return KITLER[ad]['lod']
TUV = lambda s_, y: (s_ / 2, .27 + (1.15 - y) / 2)  # kireçtaşı bandı y=1,15 ve 3,15
def toprak_yuz(g, X, Y, Z, us, d, siddet=.16, t=5, ton=1., ters=False, kn=None):
    if d == 0: q = np.stack([X, Y, Z], -1).reshape(-1, 3); n = gurultu(q, .75, 300 + t, 3).reshape(X.shape) - .5; n2 = gurultu(q, .22, 310 + t, 2).reshape(X.shape) - .5; k = 1. if kn is None else kn; Z = Z + (n * siddet * 2 + n2 * siddet * .7) * k; Y = Y + n2 * siddet * .5 * k
    u, v = TUV(X, Y); v = v - np.maximum(0, -Z - .1) * .42; g.yuzey(X, Y, Z, u, v, ton=ton, ters=ters, k=75)
def agiz(d):  # tünel ağzı: kalın kiriş çerçeve + toprak yaka + sarkan kökler; tünel -z yönünde gider
    g = Yap(41); z = g.z; ek = d == 0; p = .022 if ek else 0; T = lambda a=.9, b=1.12: g.ton(a, b)
    for s in (1, -1):
        g.kiris((s * 1.44, -.12, .02), (s * 1.40, 2.36, .0), .40, .36, 'k1' if s > 0 else 'k0', ust=(0, 0, 1), pah=p, bol=5 if ek else 1, egri=.03 if ek else 0, uc=(0, 0), ton=T(), at='' if d < 2 else 'a')
        if d < 2: g.kiris((s * 1.15, -.1, -.26), (s * 1.13, 2.32, -.26), .19, .20, 'k1', ust=(0, 0, 1), pah=p * .6, uc=(0, 0), ton=T(.8, .95)); g.kiris((s * 1.26, 1.62, .03), (s * .62, 2.36, .03), .17, .17, 'k0', pah=p * .6, uc=(0, 0), ton=T())
    g.kiris((-1.98, 2.55, .02), (1.96, 2.60, .02), .40, .40, 'k0', pah=p * 1.2, bol=6 if ek else 1, egri=.03 if ek else 0, uc=(1, 1), ton=T(1., 1.12))
    if d < 2: g.kiris((-1.5, 2.46, -.30), (1.5, 2.46, -.30), .22, .24, 'k1', pah=0, uc=(0, 0), ton=T(.7, .85))
    if ek:
        for s in (1, -1):  # demir köşebentler
            g.sac((s * 1.62, 2.57, .230), (.40, .38, .016), donZ(s * .02), pah=.004, ton=.72); g.sac((s * 1.43, 2.24, .200), (.20, .32, .014), None, pah=.004, ton=.72)
            for x, y_ in ((1.49, 2.67), (1.75, 2.66), (1.49, 2.46), (1.75, 2.47), (1.43, 2.30), (1.43, 2.16)): g.civata((s * x, y_, .238 if y_ > 2.4 else .207), (0, 0, 1), .026, .016, 6, ton=.95)
            g.civata((s * .94, 2.0, .115), (0, 0, 1), .024, .016, 6)
        for i, x in enumerate((-.35, .5)): g.kaya((x, 2.86, .06), (.16, .09, .13), t=700 + i, ton=T(.95, 1.1))
    a = [(-1.36, -.15), (-1.36, .75), (-1.36, 1.6), (-1.36, 2.55), (-1.0, 2.66), (-.35, 2.68), (.35, 2.70), (1.0, 2.68), (1.36, 2.57), (1.36, 1.6), (1.36, .75), (1.36, -.15)]; o = [(-3.5, -.35), (-3.5, .8), (-3.4, 1.95), (-2.9, 3.25), (-1.7, 3.95), (-.55, 4.2), (.6, 4.25), (1.75, 3.95), (2.95, 3.2), (3.4, 1.9), (3.5, .8), (3.5, -.35)]
    a, o = A(a), A(o); m = len(a); f = lambda Y, k: np.stack([np.interp(np.linspace(0, m - 1, k), np.arange(m), Y[:, i]) for i in (0, 1)], 1)
    k, nr = ((45, 15), (12, 3), (6, 2))[d]; a, o = f(a, k), f(o, k); r = np.linspace(0, 1, nr); X = a[:, None, 0] * (1 - r) + o[:, None, 0] * r; Y = a[:, None, 1] * (1 - r) + o[:, None, 1] * r; ust = puruz(1.6, 3.4, o[:, 1])[:, None]; Z = -.10 + (.40 * np.sin(np.minimum(r * 2.2, 1.9)) * (.35 + .65 * ust)) - (2.3 * ust + .55 * (1 - ust)) * r ** 1.9; s_ = np.r_[0, np.cumsum(np.linalg.norm(np.diff((a + o) / 2, axis=0), axis=1))][:, None] + X * 0; kn = np.sin(np.clip(r * 1.6, 0, 1) * np.pi / 2) ** .5; toprak_yuz(g, X, Y, Z, s_ * .85, d, .17, 5, ton=1., ters=False, kn=kn[None]); Yz = g.p[-1].reshape(k, nr, 3); yb = lambda x, r_: (lambda i: Yz[i, int(np.clip(round(r_ * (nr - 1)), 0, nr - 1))])(int(np.argmin(np.abs(Yz[:, int(round(r_ * (nr - 1))), 0] - x) + 9 * (Yz[:, int(round(r_ * (nr - 1))), 1] < 2.6))))
    if d < 2:
        for x, y_, w, k_, zz in ((-1.35, 3.32, 1.35, 'kok0', .36), (.55, 3.42, 1.25, 'kok1', .34), (1.72, 3.18, 1.2, 'kok0', .30), (-2.35, 2.75, 1.1, 'kok1', .33), (-.35, 3.38, .9, 'kok0', .40))[:5 if ek else 3]: h = w * .76; g.dortgen([(x - w / 2, y_ - h, zz + .06), (x + w / 2, y_ - h, zz + .06), (x + w / 2, y_, zz - .22), (x - w / 2, y_, zz - .22)], kuv(k_, A([0, 1, 1, 0]), A([1, 1, 0, 0])), ton=.95)
    if ek:
        for i in range(26): s = 1 if i % 2 else -1; g.kaya((s * z.uniform(1.75, 3.2), z.uniform(-.02, .10), z.uniform(.0, .60)), (z.uniform(.07, .17), z.uniform(.05, .11), z.uniform(.07, .14)), t=720 + i, ton=T(.7, 1.))
        for i in range(30):  # kireçtaşı tabakasından çıkan blok sırası
            s = 1 if i % 2 else -1; x = 1.72 + (i // 2) * .105 + z.uniform(-.04, .04); kt = i % 3; g.kaya((s * x, 1.10 + (kt - 1) * .15 + .07 * np.sin(x * 4 + s), .04 - .22 * max(0, x - 2.5)), (z.uniform(.11, .24), z.uniform(.05, .10), z.uniform(.10, .16)), t=740 + i, ton=T(.72, .98) * A([1.03, .98, .9]))
        for i in range(22): x = -1.75 + i * .165 + z.uniform(-.06, .06); c = yb(x, .20 + .07 * (i % 2)); q = z.uniform(.8, 1.35); g.kaya(c + A([0, z.uniform(-.03, .03), -.05]), (.17 * q, .075 * q, .15), t=780 + i, ton=T(.66, .92) * A([1.03, .98, .9]))
        def kokdal(b, L, r, yon, der):  # dallanan 3B kök
            n = 7; q = np.linspace(0, 1, n); Y = b + np.c_[np.cumsum(z.normal(yon * L / n, .035, n)), -q * L, .05 + .10 * np.sin(q * 2.6) + np.cumsum(z.normal(0, .012, n))] - A([0, 0, .05]); Y[0] = b; g.tup(Y, np.linspace(r, r * .22, n), 4 if der == 0 else 3, 'dal', ton=z.uniform(.85, 1.2))
            if der < 2:
                for j in (2, 3, 4)[der:]: kokdal(Y[j], L * z.uniform(.35, .6), r * .5, z.choice([-1, 1]) * z.uniform(.25, .6), der + 1)
        for x, r_, L, r in ((-2.35, .45, 1.35, .030), (-1.75, .40, .95, .024), (-1.05, .30, .75, .022), (-.3, .28, .55, .016), (.45, .30, .75, .020), (1.25, .32, .9, .026), (1.95, .42, 1.25, .030), (2.5, .5, 1.0, .022)): kokdal(yb(x, r_) + A([0, .02, .03]), L, r, z.uniform(-.25, .25), 0)
        for i in range(11): c = yb(-2.6 + i * .52 + z.uniform(-.15, .15), z.uniform(.50, .85)); w = z.uniform(.60, .92); [g.dortgen([c + A([-np.cos(a) * w / 2, -.07, -np.sin(a) * w / 2]), c + A([np.cos(a) * w / 2, -.07, np.sin(a) * w / 2]), c + A([np.cos(a) * w / 2 + .03, w * .62, np.sin(a) * w / 2 + .08]), c + A([-np.cos(a) * w / 2 + .03, w * .62, -np.sin(a) * w / 2 + .08])], kuv(('ot0', 'ot1')[(i + j) % 2], A([0, 1, 1, 0]), A([1, 1, 0, 0])), ton=.95) for j, a in enumerate((.2, 1.25, 2.3))]
    g.p = [q + A([0, 0, -.20]) for q in g.p]; return g  # ağız düzlemi z=0: çerçeve içeri (-z) girer
def cerceve(d):  # tünel içi çerçeve: iç en 2,3 yükseklik 2,3; kalınlık z ±,1
    g = Yap(43); ek = d == 0; p = .014 if ek else 0; T = g.ton
    for s in (1, -1):
        g.kiris((s * 1.06, -.06, 0), (s * 1.00, 2.10, .0), .17, .19, 'k1' if s > 0 else 'k0', ust=(0, 0, 1), pah=p, bol=4 if ek else 1, egri=.022 if ek else 0, uc=(0, 0), ton=T(.88, 1.1))
        if d < 2: g.kiris((s * .99, 1.70, 0), (s * .62, 2.12, 0), .10, .12, 't3', pah=0, uc=(0, 0), ton=T(.85, 1.05))
    g.kiris((-1.18, 2.19, 0), (1.18, 2.20, .01), .20, .19, 'k0', pah=p, bol=4 if ek else 1, egri=.02 if ek else 0, uc=(0, 0), ton=T(.9, 1.1), at='' if d < 2 else 'u')
    if ek: [g.civata((s * 1.02, 2.03, .10), (0, 0, 1), .02, .013, 5) for s in (1, -1)]
    return g
def fener(d):  # gemici feneri; köken asma halkası (üst), -y yönünde sarkar; boy .44
    g = Yap(1); ISU = lambda U: kuv('duz', .05 + .9 * np.abs((U[:, 0] * 2) % 2 - 1), .08 + .86 * U[:, 1])
    if d == 2: g.cark([(-.42, .075), (-.34, .07), (-.33, .05)], 4, 'pirinc'); g.cark([(-.33, .05), (-.19, .045)], 4, m=ISIK, uv=ISU); g.cark([(-.19, .06), (-.12, .02), (-.11, 0)], 4, 'pirinc'); return g
    n = (10, 6)[d]
    g.cark([(-.440, 0), (-.440, .078), (-.428, .086), (-.375, .084), (-.362, .060), (-.345, .040), (-.335, .046), (-.332, 0)] if d == 0 else [(-.44, .08), (-.37, .084), (-.335, .045), (-.332, 0)], n, 'pirinc', k=40); g.cark([(-.335, .040), (-.300, .058), (-.255, .060), (-.205, .044), (-.188, .040)] if d == 0 else [(-.335, .042), (-.27, .060), (-.188, .04)], n, m=ISIK, uv=ISU, k=80); g.cark([(-.192, .054), (-.180, .056), (-.160, .042), (-.130, .040), (-.118, .052), (-.110, .034), (-.100, 0)] if d == 0 else [(-.192, .054), (-.13, .042), (-.10, 0)], n, 'pirinc', k=40)
    for s in (1, -1): g.tup([(s * .070, -.375, 0), (s * .098, -.345, 0), (s * .100, -.20, 0), (s * .080, -.14, 0), (s * .035, -.125, 0)] if d == 0 else [(s * .08, -.37, 0), (s * .1, -.2, 0), (s * .035, -.125, 0)], .0085, 4 if d == 0 else 3, 'pas', ton=1.25)
    if d == 0:
        for y in (-.300, -.235): g.tup([(np.sin(t) * .066, y, np.cos(t) * .066) for t in np.linspace(0, 2 * np.pi, 9)], .003, 3, 'demir')
        for i in range(4): a = i * np.pi / 2 + .785; g.tup([(np.sin(a) * .05, -.335, np.cos(a) * .05), (np.sin(a) * .067, -.268, np.cos(a) * .067), (np.sin(a) * .05, -.19, np.cos(a) * .05)], .003, 3, 'demir')
        g.tup([(np.sin(t) * .088, -.125 + (np.cos(t) + .9) * .062, 0) for t in np.linspace(-2.3, 2.3, 10)], .0035, 3, 'demir', ton=1.3); g.tup([(0, -.012 + np.sin(t) * .014, np.cos(t) * .014) for t in np.linspace(0, 2 * np.pi, 7)], .003, 3, 'demir')
    return g
def kok(d, t):  # sarkan kökler: 3B kalın dallar + saydam ince kökler; köken üst orta, -y sarkar, önü +z
    g = Yap(50 + t); z = g.z; ad = ('kok0', 'kok1')[t]; w, h = ((1.5, 1.14), (1.2, .92))[t]
    for i, (dx, dz, r) in enumerate(((0, .06, 0), (.12, .16, .35), (-.15, .12, -.4))[:(3, 2, 1)[d]]): c, s = np.cos(r) * w / 2, np.sin(r) * w / 2; g.dortgen([(dx - c, -h, dz + .1 + s), (dx + c, -h, dz + .1 - s), (dx + c, .02, dz - .1 - s), (dx - c, .02, dz - .1 + s)], kuv(ad if i != 1 else ('kok1', 'kok0')[t], A([0, 1, 1, 0]) if i % 2 == 0 else A([1, 0, 0, 1]), A([1, 1, 0, 0])), ton=1. - i * .08)
    if d == 0:
        for i in range(6): x = z.uniform(-.42, .42) * w; L = h * z.uniform(.45, .8); q = np.linspace(0, 1, 6); Y = np.c_[x + np.cumsum(z.normal(0, .045, 6)) + q * z.uniform(-.12, .12), .03 - q * L, .02 + .12 * np.sin(q * 2.4) + z.uniform(0, .06)]; g.tup(Y, np.linspace(z.uniform(.016, .028), .004, 6), 4, 'dal', ton=z.uniform(.95, 1.25))
    return g
def ot(d, t):  # kuru ot tutamı (B: aralarında birkaç zeytin yeşili sap)
    g = Yap(60 + t); w, h = ((.62, .44), (.50, .34))[t]; n = (5, 3, 2)[d]; ad = ('ot0', 'ot1')[t]
    for i in range(n):
        a = i * np.pi / n + .2; c, s = np.cos(a) * w / 2, np.sin(a) * w / 2; q = g.z.uniform(.85, 1.1); o = g.z.uniform(-.05, .05, 2) if d == 0 else (0, 0); eg = g.z.uniform(-.06, .06, 2); P = [(o[0] - c, -.02, o[1] - s), (o[0] + c, -.02, o[1] + s), (o[0] + c + eg[0], h * q, o[1] + s + eg[1]), (o[0] - c + eg[0], h * q, o[1] - s + eg[1])]; g.dortgen(P, kuv(ad if i % 2 == 0 or d else ('ot1', 'ot0')[t], A([0, 1, 1, 0]), A([1, 1, 0, 0])), ton=g.z.uniform(.88, 1.))
    return g
def cali(d, t):  # ölü çalı
    g = Yap(70 + t); z = g.z; w, h = ((1.25, .95), (.95, .72))[t]; n = (8, 4, 2)[d]
    for i in range(n): a = i * np.pi / n + .15; q = z.uniform(.8, 1.1) if d == 0 else 1.; c, s = np.cos(a) * w / 2 * q, np.sin(a) * w / 2 * q; o = z.uniform(-.10, .10, 2) if d == 0 else (0, 0); eg = z.uniform(-.12, .12, 2); g.dortgen([(o[0] - c, -.03, o[1] - s), (o[0] + c, -.03, o[1] + s), (o[0] + c + eg[0], h * q, o[1] + s + eg[1]), (o[0] - c + eg[0], h * q, o[1] - s + eg[1])], kuv(('cali0', 'cali1')[(i + t) % 2], A([0, 1, 1, 0]), A([1, 1, 0, 0])), ton=z.uniform(.85, 1.))
    if d < 2:
        for i in range(9 if d == 0 else 3): a = z.uniform(0, 6.28); L = h * z.uniform(.5, .85); q = np.linspace(0, 1, 4 if d == 0 else 2); e = z.uniform(.25, .55); g.tup(np.c_[np.sin(a) * e * q ** 1.2 * L + z.normal(0, .012, len(q)), -.03 + q * L, np.cos(a) * e * q ** 1.2 * L + z.normal(0, .012, len(q))], np.linspace(.020, .006, len(q)), 3, 'dal', ton=z.uniform(.95, 1.25))
    return g
def agac(d, t):  # yapraksız, kırık/yanmış gövde
    g = Yap(80 + t); z = g.z; H_ = (4.6, 3.1)[t]; kara = A([.62, .56, .52]) if t else A([.92, .88, .84]); n = (8, 5, 3)[d]; q = np.linspace(0, 1, (7, 4, 2)[d]); z0 = np.random.RandomState(80 + t); sal = np.cumsum(z0.normal(0, .10, 7)); sal2 = np.cumsum(z0.normal(0, .10, 7)); i7 = np.linspace(0, 1, 7); G = np.c_[np.interp(q, i7, sal), -.1 + q * H_, np.interp(q, i7, sal2)]; r = (.21, .24)[t] * (1 - q * .62); r[0] *= 1.35; g.tup(G, r, n, 'log', kapak=(0, 1), ton=kara)
    yer = lambda s: A([np.interp(s, q, G[:, i]) for i in range(3)]); m = ((9, 6, 4), (5, 4, 2))[t][d]; zz = np.random.RandomState(90 + t)
    if d == 0:  # kırık uç: sivri kıymıklar
        for i in range(5): a = i * 1.26; b = yer(1.) + A([np.sin(a) * .05, -.05, np.cos(a) * .05]); g.tup([b, b + A([np.sin(a) * .03, zz.uniform(.18, .42), np.cos(a) * .03])], (.035, .004), 3, 'dal', ton=kara * 1.3)
    zz = np.random.RandomState(91 + t)
    for i in range(((9, 5))[t]):
        s = .38 + .58 * i / 8; a = i * 2.4 + zz.uniform(-.4, .4); L = (1.75 - s * .9) * zz.uniform(.7, 1.15) * (1, .7)[t]; k = zz.uniform(.35, .75); e = zz.normal(0, .07, (5, 3))
        if i >= m: continue
        w = np.linspace(0, 1, (5, 3, 2)[d]); b = yer(s); y = A([np.sin(a), 0, np.cos(a)]); Y = b + y * (w * L)[:, None] + A([0, 1, 0]) * (w ** 1.3 * L * k)[:, None] + (e[:len(w)] * (w > 0)[:, None] if d == 0 else 0); g.tup(Y, np.linspace(.062 * (1.25 - s * .6), .014, len(w)), (5, 4, 3)[d], 'log' if d < 2 else 'dal', ton=kara)
        if t == 0 or i % 2 == 0:
            for j in range((2, 1, 1)[d]): W = L * .62; c = Y[-1] - (Y[-1] - Y[0]) * .30; yy = birim(Y[-1] - Y[0]); yan = birim(np.cross(yy, (0, 1, 0) if j == 0 else y)); g.dortgen([c - yan * W / 2, c + yan * W / 2, c + yan * W / 2 + yy * W, c - yan * W / 2 + yy * W], kuv('dal0', A([0, 1, 1, 0]), A([1, 1, 0, 0])), ton=kara)
    if d < 2:
        for i in range(4): a = i * 1.57 + .4; g.tup([(np.sin(a) * .12, .22, np.cos(a) * .12), (np.sin(a) * .38, .04, np.cos(a) * .38), (np.sin(a) * .62, -.10, np.cos(a) * .62)], (.10, .07, .03), 4 if d == 0 else 3, 'log', ton=kara)
    return g
# ---------------------------------------------------------------- KomutaSiginak: iç 4,4 x 3,4 x 2,1; zemin y=0; önü +z; kapı +x yanında, mazgal -x yanında
SGX, SGZ, SGH = 2.2, 1.7, 2.12; KX0, KX1, KYk = .85, 1.85, 1.90; MX0, MX1, MY0, MY1 = -1.75, .25, 1.18, 1.56
def siginak(d):
    g = Yap(101); z = g.z; ek = d == 0; T = g.ton; p = .014 if ek else 0; tk = .24; a0, b0 = vb('t0', 0, 1)[0], vb('t4', 0, 1)[1]
    def ic(R, x0, x1, y0, y1, zz, r=.8):  # iç kaplama tahtası (yüzü R·+z)
        ys = np.linspace(y0, y1, max(1, round((y1 - y0) / .8)) + 1) if d < 2 else A([y0, y1])
        for i, (q0, q1) in enumerate(zip(ys, ys[1:])): P = A([(x0, q0, zz), (x1, q0, zz), (x1, q1, zz), (x0, q1, zz)]) @ R.T; o = i * .41; g.ek(P, [[0, 1, 2], [0, 2, 3]], A([(o, b0), (o + (x1 - x0) / 2, b0), (o + (x1 - x0) / 2, a0), (o, a0)]), r=r, k=1)
    ic(np.eye(3), -SGX, SGX, 0, SGH, -SGZ); ic(donY(np.pi / 2), -SGZ, SGZ, 0, SGH, -SGX); ic(donY(-np.pi / 2), -SGZ, SGZ, 0, SGH, -SGX); Ri = donY(np.pi)
    for x0, x1, y0, y1 in ((-SGX, -KX1, 0, SGH), (-KX1, -KX0, KYk, SGH), (-KX0, SGX, 0, MY0), (-KX0, SGX, MY1, SGH), (-KX0, -MX1, MY0, MY1), (-MX0, SGX, MY0, MY1)): ic(Ri, x0, x1, y0, y1, -SGZ, .75)
    P = [(-SGX, 0, -SGZ), (SGX, 0, -SGZ), (SGX, 0, SGZ + tk), (-SGX, 0, SGZ + tk)]
    if ek:
        for i in range(12): q = 2 * SGX / 12; x = -SGX + (i + .5) * q; g.kiris((x, .012, -SGZ), (x, .012, SGZ + tk), q - .012, .03, 't' + str(z.randint(5)), pah=0, uc=(0, 1), at='a', ton=T(.62, .85))
    else: g.ek(P, [[0, 2, 1], [0, 3, 2]], A([(0, a0), (1.1, a0), (1.1, b0), (0, b0)]), r=.7, k=1)
    def on(x0, x1, y0, y1):  # ön duvar dışı: üst üste kalın kirişler
        if d == 2: return g.ek([(x0, y0, SGZ + tk), (x1, y0, SGZ + tk), (x1, y1, SGZ + tk), (x0, y1, SGZ + tk)], [[0, 1, 2], [0, 2, 3]], A([(0, b0), ((x1 - x0) / 2, b0), ((x1 - x0) / 2, a0), (0, a0)]), k=1)
        n = max(1, round((y1 - y0) / (.26 if ek else .5))); h = (y1 - y0) / n
        for i in range(n): g.kiris((x0, y0 + (i + .5) * h, SGZ + tk / 2), (x1, y0 + (i + .5) * h, SGZ + tk / 2 + (z.uniform(-.012, .012) if ek else 0)), tk, h - .006, ('k0', 'k1')[(i + int(x0 * 3)) % 2], pah=p * 1.4, uc=(1, 1), at='d' if x1 - x0 > .3 and i not in (0, n - 1) else '', ton=T(.85, 1.1))
    on(-SGX - .45, KX0 - .02, 0, MY0); on(-SGX - .45, MX0, MY0, MY1); on(MX1, KX0 - .02, MY0, MY1); on(-SGX - .45, KX0 - .02, MY1, SGH + .02); on(KX1 + .02, SGX + .45, 0, SGH + .02); on(KX0 - .02, KX1 + .02, KYk, SGH + .02)
    for x in (KX0 - .10, KX1 + .10): g.kiris((x, -.05, SGZ + tk + .06), (x, SGH + .04, SGZ + tk + .06), .20, .17, 'k1', ust=(0, 0, 1), pah=p, uc=(0, 0), ton=T(1., 1.15))
    if d < 2:
        g.kiris((KX0 - .28, KYk + .12, SGZ + tk + .07), (KX1 + .28, KYk + .12, SGZ + tk + .07), .20, .22, 'k0', pah=p, uc=(1, 1), ton=T(1., 1.15)); g.kiris((MX0 - .1, MY0 - .03, SGZ + .16), (MX1 + .1, MY0 - .03, SGZ + .16), .42, .07, 't3', pah=0, uc=(1, 1)); g.kiris((-SGX - .52, -.05, SGZ + tk + .05), (-SGX - .52, SGH, SGZ + tk + .05), .19, .17, 'k0', ust=(0, 0, 1), pah=p, uc=(0, 0))
        g.tomruk((-.75, 0, -.1), (-.75, SGH - .1, -.1), .085, .08, (8, 5)[d], uc=(0, 0), ton=T(.75, .9)); g.kiris((-SGX, SGH - .08, -.1), (SGX, SGH - .08, -.1), .17, .18, 'k0', pah=0, uc=(0, 0), at='u', ton=T(.62, .75))
    n = (17, 9, 1)[d]  # tavan tomrukları (uçları önde görünür)
    if d < 2:
        for i in range(n): x = -SGX - .36 + (2 * SGX + .72) * (i + .5) / n; r = .150 * z.uniform(.94, 1.04) if ek else (SGX + .36) / n * 1.02; g.tomruk((x, SGH + .14, -SGZ - .2), (x, SGH + .14 + (z.uniform(-.015, .015) if ek else 0), SGZ + tk + .30 + (z.uniform(-.06, .10) if ek else 0)), r, r, (8, 5)[d], uc=(0, 1), ton=T(.85, 1.1), pah=.012 if ek else 0)
    else: q = vb('log', 0, 1); P = A([(-SGX - .45, SGH, SGZ + .55), (SGX + .45, SGH, SGZ + .55), (SGX + .45, SGH + .3, SGZ + .55), (-SGX - .45, SGH + .3, SGZ + .55)]); g.ek(P, [[0, 1, 2], [0, 2, 3]], A([(0, q[1]), (2.5, q[1]), (2.5, q[0]), (0, q[0])]), k=1); P = A([(-SGX, SGH, -SGZ), (SGX, SGH, -SGZ), (SGX, SGH, SGZ + .55), (-SGX, SGH, SGZ + .55)]); g.ek(P, [[0, 1, 2], [0, 2, 3]], A([(0, a0), (2.2, a0), (2.2, b0), (0, b0)]), r=.5, k=1)
    # toprak örtü: çatı kubbesi + üç yan yamaç (önde açık)
    X0, Zb, Zf, Yt = SGX + .42, -SGZ - .25, SGZ + .42, SGH + .30; nx, nz = ((15, 9), (7, 4), (3, 3))[d]; X, Z = np.meshgrid(np.linspace(-X0, X0, nx), np.linspace(Zb, Zf, nz), indexing='ij'); Y = Yt + .34 * (1 - (X / X0) ** 2 * .75) * np.clip((Zf - Z) / 1.0 + .25, 0, 1)
    if ek: Y = Y + (gurultu(np.stack([X, X * 0, Z], -1).reshape(-1, 3), .8, 222, 3).reshape(X.shape) - .5) * .22
    g.yuzey(X, Y, Z, X / 2, .42 + (Z - Zb) / (Zf - Zb) * .8, ters=True)
    C = A([(-X0, zz) for zz in np.linspace(Zf, Zb, nz)] + [(x, Zb) for x in np.linspace(-X0, X0, nx)[1:]] + [(X0, zz) for zz in np.linspace(Zb, Zf, nz)[1:]]); ky = np.r_[Y[0, ::-1], Y[1:, 0], Y[-1, 1:]]; D_ = np.stack([np.where(np.abs(np.abs(C[:, 0]) - X0) < 1e-6, np.sign(C[:, 0]), 0), np.where(np.abs(C[:, 1] - Zb) < 1e-6, -1., 0)], 1).astype(F8); D_[C[:, 1] > Zf - 1e-6] += (0, .35); D_ = birim(D_); nr = (6, 3, 2)[d]; r = np.linspace(0, 1, nr); E = 2.05; Xe = C[:, None, 0] + D_[:, None, 0] * r * E; Ze = C[:, None, 1] + D_[:, None, 1] * r * E; Ye = (ky[:, None] + .30) * (1 - r) - .30 + .27 * np.sin(r * np.pi)
    if ek: n1 = gurultu(np.stack([Xe, Ye, Ze], -1).reshape(-1, 3), .8, 223, 3).reshape(Xe.shape) - .5; w = np.sin(np.clip(r * 1.4, 0, 1) * np.pi / 2)[None]; Ye = Ye + n1 * .38 * w; Xe = Xe + n1 * .15 * w * D_[:, None, 0]
    Ye[:, 0] = ky; arc = np.r_[0, np.cumsum(np.linalg.norm(np.diff(C + D_, axis=0), axis=1))][:, None]; g.yuzey(Xe, Ye, Ze, arc / 2 + 0 * Xe, .42 + r[None] * .8 + 0 * Xe, ters=False)
    for s, i_ in ((-1, 0), (1, -1)):  # ön uçta kesilmiş toprak yüzü (çuvalların arkası)
        xe, ye, ze = Xe[i_], Ye[i_], Ze[i_]; X2 = np.stack([xe, xe], 1); Y2 = np.stack([np.full(len(xe), -.35), ye], 1); Z2 = np.stack([ze + .02, ze], 1); g.yuzey(X2, Y2, Z2, X2 / 2, .5 - Y2 / 4 + .3, ton=.85, ters=s < 0)
    if d < 2:  # ön uçlarda toprağı tutan çuval yığınları + çatı önünde sıra
        for s in (1, -1):
            for i in range(7 if ek else 4): h = .20 if ek else .34; k = i / (7 if ek else 4); g.torba((s * (SGX + .92 - .10 * (i % 2) + (1 - k) * .28), i * h * .90 - .03, SGZ + .50 + (.10 if i % 2 else 0) * ek - k * .15), z.uniform(-.2, .2) + (1.4 if i % 3 == 2 and ek else 0), .72, .44, h * 1.08, d=d, egim=z.uniform(-.05, .05))
            if ek:
                for i in range(5): g.torba((s * (SGX + 1.52 + (i % 2) * .1), i * .175 - .03, SGZ + .55 - .1 * i), z.uniform(-.3, .3), .70, .42, .205, d=0, egim=z.uniform(-.06, .06))
        for kt in range(2):
            m = (8, 7)[kt] if ek else (5, 4)[kt]
            for i in range(m): g.torba((-X0 + 2 * X0 * (i + .5) / m + z.uniform(-.03, .03), Yt - .06 + kt * .165, SGZ + .32 - kt * .05), z.uniform(-.14, .14), .74 if ek else 1.15, .43, .20, d=d, egim=z.uniform(-.06, .06), sark=.02 * kt)
    return g
# ---------------------------------------------------------------- TopTabya: taş örgü yarım daire set (açık yanı -z); iç yarıçap 3,3; yükseklik 1,05
def tabya(d):
    g = Yap(111); z = g.z; ek = d == 0; a1 = 1.92; T = g.ton; prof = [(3.30, -.1), (3.38, .55), (3.48, 1.02), (3.95, 1.16), (4.45, 1.05), (5.2, .55), (6.1, .05), (6.5, -.2)]
    na = (27, 11, 6)[d]; an = np.linspace(-a1, a1, na); q = A(prof if d < 2 else [prof[0], prof[2], prof[4], prof[7]])
    if not ek:
        ic = q[:3] if d < 2 else q[:2]; P, F = [], []; m = len(ic)
        for i, a in enumerate(an): P += [(np.sin(a) * r, y, np.cos(a) * r) for r, y in ic]
        U = huv('tas', np.repeat(np.abs((np.arange(na) * .45) % 2 - 1), m), np.tile(1 - np.arange(m) / (m - 1), na))
        for i in range(na - 1):
            for j in range(m - 1): a_, b_, c_, e_ = i * m + j, (i + 1) * m + j, (i + 1) * m + j + 1, i * m + j + 1; F += [[a_, c_, b_], [a_, e_, c_]]
        g.ek(P, F, U, r=.62, k=60, kay=False)
    else:
        for kt in range(4):
            n = (17, 16, 17, 15)[kt]; h = .285
            for i in range(n): a = -a1 + 2 * a1 * (i + .5 + z.uniform(-.12, .12)) / n; q_ = z.uniform(.92, 1.14); rr = 3.47 + kt * .035 + z.uniform(-.03, .03); g.kaya((0, 0, 0), (.415 * q_, .165 * z.uniform(.92, 1.1), .21), t=2000 + kt * 40 + i, ton=T(.55, .80) * A([1.04, .97, .88])); g.p[-1] = g.p[-1] @ donY(a).T + A([np.sin(a) * rr, .10 + kt * h, np.cos(a) * rr])
    q = A([(3.42, -.1), (3.50, 1.06)] + prof[3:]) if ek else (q[2:] if d == 1 else q[1:]); Th, J = np.meshgrid(an, np.arange(len(q)), indexing='ij'); Rr = q[J, 0]; Yy = q[J, 1].copy(); e = np.clip((a1 - np.abs(an)) / .30, 0, 1)[:, None]; Yy = np.where(J > (1 if ek else 0), Yy * (.55 + .45 * e), Yy)
    if ek: n1 = gurultu(np.stack([np.sin(Th) * Rr, Yy, np.cos(Th) * Rr], -1).reshape(-1, 3), .8, 333, 3).reshape(Rr.shape) - .5; w = (J > 1) * 1.; Yy = Yy + n1 * .34 * w; Rr = Rr + n1 * .3 * w
    arc = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; g.yuzey(np.sin(Th) * Rr, Yy, np.cos(Th) * Rr, Th * 4.4 / 2, .42 + arc[J] / arc[-1] * .80, ters=True, ton=.95)
    if d < 2:  # uçlar: çuval öbekleri
        for s in (1, -1):
            c = A([np.sin(s * a1), np.cos(s * a1)])
            for kt in range(4 if ek else 2):
                for j in range((4 - (kt > 2)) if ek else 2): rr = 3.55 + j * (.60 if ek else 1.1) + kt * .06; hh = .205 if ek else .42; g.torba((c[0] * rr + s * .06 * kt * c[1], kt * hh * .88 - .03, c[1] * rr - abs(c[0]) * (.12 - .05 * kt)), s * a1 + np.pi / 2 + z.uniform(-.12, .12), .72 if ek else 1.25, .46, hh, d=d, egim=z.uniform(-.05, .05))
        m = 17 if ek else 9
        for i in range(m):  # set üstünde çuval sırası; önde (namlu) boşluk
            a = -a1 + 2 * a1 * (i + .5) / m
            if abs(a) > .22: g.torba((np.sin(a) * 3.72, 1.08, np.cos(a) * 3.72), a + z.uniform(-.1, .1), .76 if ek else 1.4, .44, .20, d=d, egim=z.uniform(-.06, .06), sark=.02)
        if ek:
            for i in range(9): zz = -1.6 + i * .40; w = np.sqrt(max(0, 1.95 ** 2 - (zz * .98) ** 2)); g.kiris((-w - z.uniform(0, .12), .03, zz), (w + z.uniform(0, .12), .03 + z.uniform(-.008, .008), zz), .385, .07, 't' + str(z.randint(5)), pah=0, uc=(1, 1), at='a', ton=T(.8, 1.05))
            for i in range(14): a = z.uniform(-a1, a1); r = z.uniform(4.6, 6.2); g.kaya((np.sin(a) * r, np.interp(r, A(prof)[:, 0], A(prof)[:, 1]) + .02, np.cos(a) * r), (z.uniform(.08, .2), z.uniform(.06, .12), z.uniform(.08, .17)), t=2400 + i, ton=T(.8, 1.1))
    return g
kit('TunelAgiz', tur='tunel')[:] = [agiz(d) for d in range(3)]
kit('TunelCerceve', tur='tunel')[:] = [cerceve(d) for d in range(3)]
kit('GazLambasi', tur='fener', ao=dict(zemin=None, menzil=.2), zeminsiz=1)[:] = [fener(d) for d in range(3)]
for t, h in enumerate('AB'): kit('Kok_' + h, tur='kok', ao=dict(zemin=None), zeminsiz=1)[:] = [kok(d, t) for d in range(3)]
for ad, f in (('KuruOt', ot), ('OluCali', cali), ('KuruAgac', agac)):
    for t, h in enumerate('AB'): kit(f'{ad}_{h}', tur='bitki')[:] = [f(d, t) for d in range(3)]
kit('KomutaSiginak', tur='yapi', ao=dict(menzil=1.5, taban=.16))[:] = [siginak(d) for d in range(3)]
kit('TopTabya', tur='yapi', ao=dict(menzil=1.))[:] = [tabya(d) for d in range(3)]
PIS = {}
def pis(ad, d=0):
    if (ad, d) not in PIS: k = KITLER[ad]; PIS[ad, d] = pisir(k['lod'][d], **{**dict(zemin=0.), **k['ao']})
    return PIS[ad, d]
if __name__ == '__main__':
    for ad, k in KITLER.items(): print(ad, [g.ucgen for g in k['lod']])
