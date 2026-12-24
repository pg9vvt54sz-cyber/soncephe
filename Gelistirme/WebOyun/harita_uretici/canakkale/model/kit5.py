# istek 56: TelRulo, DemirHalka, TunelTorba, TunelTas
from parca import *
KITLER = {}
def kit(ad, **b): KITLER[ad] = dict(lod=[], bilgi=b, ao=b.pop('ao', {})); return KITLER[ad]['lod']
def rulo_yol(tur, n):  # sarmal: x -2..2, uçlarda evre eş (yan yana eklenir)
    m = 14; t = np.linspace(0, m, n * m + 1); a = t * 2 * np.pi; z = np.random.RandomState(7 if tur == 'A' else 8); g = np.interp(t, np.arange(m + 1), np.r_[0, z.uniform(-1, 1, m - 1), 0]); g2 = np.interp(t, np.arange(m + 1), np.r_[0, z.uniform(-1, 1, m - 1), 0]); R = .43 * (1 + .07 * g); ez = 1. if tur == 'A' else .84 + .10 * np.cos(t / m * 2 * np.pi)
    x = -2 + 4 * t / m + (.21 * np.sin(a + 1.2) * (1 if tur == 'A' else 1.25)) * np.where(np.floor(t) % 2 == 0, 1, .6) + .05 * g; y = .45 * ez + np.cos(a) * R * ez + .02 * g2; zz = np.sin(a) * R * (1.02 if tur == 'A' else 1.12) + .05 * g2; return np.c_[x, np.maximum(y, .008), zz]
def rulo(d, tur):
    g = Yap(301 if tur == 'A' else 302); z = g.z; pasr = A([.82, .78, .76])
    if d == 0:
        Y = rulo_yol(tur, 13); g.tup(Y, .0052, 3, 'pas', ton=pasr)  # tel
        s_ = np.r_[0, np.cumsum(np.linalg.norm(np.diff(Y, axis=0), axis=1))]; P, F, U = [], [], []; y0 = vb('pas', .45, .55)
        for q in np.arange(.12, s_[-1], .30):  # dikenler: ikişer sivri mil
            i = np.searchsorted(s_, q) - 1; t = birim(Y[i + 1] - Y[i]); c = Y[i] + t * (q - s_[i]); a = birim(np.cross(t, z.randn(3))); b = np.cross(t, a)
            for v in (birim(a + t * .25),):
                w = np.cross(v, t); o = len(P); P += [c - v * .034, c + v * .034] + [c + (w * np.cos(k) + t * np.sin(k)) * .0052 for k in (0, 2.09, 4.19)]; F += [[o, o + 3, o + 2], [o, o + 4, o + 3], [o, o + 2, o + 4], [o + 1, o + 2, o + 3], [o + 1, o + 3, o + 4], [o + 1, o + 4, o + 2]]; U += [[(q % 1, y0[0]), (q % 1 + .01, y0[1]), (q % 1, y0[1])]] * 6
        g.ek(P, F, A(U), r=1., k=30)
    elif d == 1:
        Y = rulo_yol(tur, 9); t = birim(np.gradient(Y, axis=0)); dis = birim(Y - np.c_[Y[:, 0], np.full(len(Y), .45), 0 * Y[:, 0]]); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(Y, axis=0), axis=1))]; w = .042; dis = birim(dis * .55 + A([.85, 0, 0]) * np.where(np.arange(len(Y)) // 1 % 1 == 0, 1, 1)[:, None]); dis = birim(dis - t * (dis * t).sum(1)[:, None]); P = np.concatenate([Y - dis * w, Y + dis * w]); n = len(Y); uv = np.concatenate([np.c_[L / 2, np.full(n, 46 / KH)], np.c_[L / 2, np.full(n, 2 / KH)]]); F = []
        for i in range(n - 1): F += [[i, i + 1, i + 1 + n], [i, i + 1 + n, i + n]]
        g.ek(P, F, uv, m=TELU, k=1, kay=False, r=.9)
    else:
        y0, y1 = 50 / KH, 334 / KH
        for (za, zb), u0 in (((-.30, .30), 0.), ((.30, -.30), .5)): P = [(-2, 0, za), (2, 0, za), (2, .92, zb), (-2, .92, zb)]; g.ek(P, [[0, 1, 2], [0, 2, 3]], A([(u0, y1), (u0 + 1, y1), (u0 + 1, y0), (u0, y0)]), m=TELU, k=1, r=.9)
    # kazıklar (x=-2 ve 0; x=2 sonraki parçanın)
    for x in (-2., 0.):
        if tur == 'A':  # demir burgulu kazık
            if d == 2: continue
            g.tup([(x, -.25, 0), (x + .01, 1.12, .015)], .014, 5 if d == 0 else 3, 'pas', kapak=(0, 1), ton=.9)
            if d == 0: [g.tup([(x + np.cos(t) * .034 + .034, y + t * .004, np.sin(t) * .034) for t in np.linspace(np.pi, 3 * np.pi, 8)], .008, 3, 'pas', ton=.9) for y in (.32, .72, 1.08)]
        else:  # çapraz ahşap ayak
            for s in (1, -1):
                if d == 2 and s < 0: continue
                g.tomruk((x + .03 * s, -.12, -.50 * s), (x - .03 * s, 1.05, .44 * s), .042, .036, (6, 4, 3)[d], uc=(0, 1), ton=g.ton(.9, 1.12), pah=.01 if d == 0 else 0)
            if d == 0: g.tup([(x + np.cos(t) * .065, .50 + np.sin(t) * .05, .0 + np.sin(t) * .06) for t in np.linspace(0, 2 * np.pi, 8)], .006, 3, 'pas')
    if d < 2:  # tutucu düz teller
        for y, zz in ((.90, .0), (.42, .42)) if tur == 'A' else ((.98, .0),):
            Y = A([(x, y - .035 * np.sin((x + 2) % 2 / 2 * np.pi), zz) for x in np.linspace(-2, 2, 9 if d == 0 else 5)]); L = Y[:, 0] / 2; n = len(Y); P = np.concatenate([Y - (0, .042, 0), Y + (0, .042, 0)]); uv = np.concatenate([np.c_[L, np.full(n, 46 / KH)], np.c_[L, np.full(n, 2 / KH)]]); F = []
            for i in range(n - 1): F += [[i, i + 1, i + 1 + n], [i, i + 1 + n, i + n]]
            g.ek(P, F, uv, m=TELU, k=1, kay=False)
    return g
def cember(g, c, R, r, d, w=.085, kal=.030, ac=(0, 360), ton=1.):  # yassı kalın demir çember (dikdörtgen kesit)
    n = (20, 12, 8)[d]; n = max(3, round(n * (ac[1] - ac[0]) / 360)); an = np.radians(np.linspace(*ac, n + 1)); z = g.z; e = 1 + .012 * np.sin(an * 3 + z.rand() * 6) + .008 * np.sin(an * 5 + z.rand() * 6); a, b = w / 2, kal; pr = A([(-a, 0), (a, 0), (a, b), (-a, b)]) if d == 2 else A([(-a, .004), (-a + .006, 0), (a - .006, 0), (a, .004), (a, b - .004), (a - .006, b), (-a + .006, b), (-a, b - .004)]) if d == 0 else A([(-a, 0), (a, 0), (a, b), (-a, b)]); m = len(pr); P = np.concatenate([np.c_[np.sin(t) * (r * q - b + pr[:, 1]), pr[:, 0], np.cos(t) * (r * q - b + pr[:, 1])] for t, q in zip(an, e)]); y0, y1 = vb('pas', .04, .96); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(pr, axis=0, append=pr[:1]), axis=1))]; L /= max(L[-1], .133); o = z.rand(); F, U = [], []
    for i in range(n):
        for j in range(m): k = (j + 1) % m; f = [i * m + j, i * m + k, (i + 1) * m + k, (i + 1) * m + j]; u0, u1 = o + an[i] * r / 2, o + an[i + 1] * r / 2; v0, v1 = y0 + (y1 - y0) * L[j], y0 + (y1 - y0) * L[j + 1]; F += [[f[0], f[2], f[1]], [f[0], f[3], f[2]]]; U += [[(u0, v0), (u1, v1), (u0, v1)], [(u0, v0), (u1, v0), (u1, v1)]]
    if ac[1] - ac[0] < 359:
        for i, t in ((0, 0), (n, 1)): F += [([i * m, i * m + j, i * m + j + 1] if t == 0 else [i * m, i * m + j + 1, i * m + j]) for j in range(1, m - 1)]; U += [[(o, y0), (o + .02, y0), (o + .02, y1)]] * (m - 2)
    V = P[A(F)]; fn = np.cross(V[:, 1] - V[:, 0], V[:, 2] - V[:, 0]); return g.ek(P, F, A(U), r=ton * np.ones(3), T=(R, A(c, F8)), k=35)
def halka(d, tur):
    g = Yap(311 if tur == 'A' else 312); z = g.z
    if tur == 'A':  # küre biçiminde iç içe dört çember
        c = A([0, .60, 0]); r = .65; T_ = donY(.35) @ donX(.18)
        for i, R in enumerate((donX(np.pi / 2), donX(np.pi / 2) @ donZ(np.pi / 2), np.eye(3), donX(np.pi / 4) @ donZ(np.pi / 4))[:4 if d < 2 else 3]): cember(g, c, T_ @ R, r - .004 * i, d, w=.085, kal=.032, ton=z.uniform(.88, 1.05))
        if d == 0:
            for v in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, 0, 1), (0, 0, -1)): n = T_ @ A(v, F8); g.sac(c + n * (r + .004), (.17, .17, .014), eksen(n), pah=.003, ton=.95); [g.civata(c + n * (r + .011) + eksen(n) @ A([a, b, 0]), n, .017, .013, 6, ton=1.1) for a in (-.05, .05) for b in (-.05, .05)]
            for i in range(7): a = i * .9 + .2; g.kaya((np.sin(a) * .34, .0, np.cos(a) * .34), (z.uniform(.06, .11), .05, z.uniform(.06, .1)), t=5000 + i, ton=g.ton(.6, .85))
    else:  # yarı gömülü ispitli demir teker + yaslanmış kırık çember
        R = donY(.30) @ donX(np.pi / 2 - .32); c = A([-.15, .30, 0]); r = .68; cember(g, c, R, r, d, w=.15, kal=.026)
        if d < 2:
            for i in range(8 if d == 0 else 4): a = i * 2 * np.pi / (8 if d == 0 else 4) + .2; y = R @ A([np.sin(a), 0, np.cos(a)]); g.kiris(c + y * .07, c + y * (r - .03), .05, .022, 'pas', ust=R[:, 1], pah=0, uc=(0, 0), ton=.95)
            g.cark([(-.10, 0), (-.10, .06), (-.05, .09), (.05, .09), (.10, .06), (.10, 0)] if d == 0 else [(-.1, 0), (-.1, .08), (.1, .08), (.1, 0)], (12, 6)[d], 'sac', T=(R, c), ton=1.5)
        cember(g, (.42, .16, .30), donY(-.45) @ donX(np.pi / 2 + .38), .50, d, w=.09, kal=.024, ac=(-120, 150), ton=.9)
        if d == 0: [g.kaya((np.sin(i * .8) * z.uniform(.15, .75), .0, np.cos(i * .8) * .26), (z.uniform(.06, .13), .055, z.uniform(.06, .12)), t=5020 + i, ton=g.ton(.6, .85)) for i in range(9)]
    return g
def ttorba(d, tur):  # tünel içi yarım siper: 1,1 (x) x 1,05 (y) x ,70 (z)
    g = Yap(321 if tur == 'A' else 322); z = g.z; j = lambda a: z.uniform(-a, a)
    if d == 2:
        for i, (h, w, e) in enumerate(((.0, 1.12, .68), (.35, 1.06, .60), (.70, .96, .50))): g.torba((0, h - .02, 0), 0, w, e, .38, d=1, tip=i, ton=g.ton(.85, 1.))
        return g
    kat = 6 if tur == 'A' else 5
    for k in range(kat):
        y = k * .172 - .02; e = 1 - .035 * k
        if (k + (tur == 'B')) % 2 == 0:
            for q in (-.17, .17):
                for x in (-.29, .29): g.torba((x * e + j(.02), y + j(.008), q * e + j(.02)), j(.12), .62, .38, .20 + j(.012), d=d, kapali=False, orta=k > kat - 3 and d == 0, egim=j(.05), sark=.015 if k else 0)
        else:
            for x in (-.38, .0, .38): g.torba((x * e + j(.02), y + j(.008), j(.02)), np.pi / 2 + j(.12), .72, .40, .20 + j(.012), d=d, orta=k > kat - 3 and d == 0, egim=j(.05), sark=.02 if k else 0)
    if tur == 'B' and d == 0:  # üstte tek eğri torba + dayalı kalas
        g.torba((-.22, 5 * .172 - .03, .02), .35, .62, .38, .19, d=0, orta=True, sark=.02, egim=.06); g.kiris((.50, -.02, .40), (.34, 1.02, .22), .17, .035, 't3', ust=(0, 0, 1), pah=0, uc=(1, 1))
    elif tur == 'B': g.torba((-.22, 5 * .172 - .03, .02), .35, .62, .38, .19, d=1)
    return g
def ttas(d, tur):  # tünel içi moloz/kaya yığını: 1,1 x 1,05 x ,70
    g = Yap(331 if tur == 'A' else 332); z = g.z; T = lambda: g.ton(.50, .78) * A([1.04, .97, .88])
    L = [(-.30, .20, .02, .30, .25, .32), (.27, .18, .04, .31, .23, .31), (-.02, .24, -.10, .28, .26, .24), (-.12, .50, .02, .29, .22, .28), (.22, .52, -.02, .25, .20, .25), (.02, .80, 0, .27, .20, .23), (-.40, .42, .02, .16, .14, .18), (.42, .40, .06, .14, .13, .17)] if tur == 'A' else [(-.24, .24, .0, .34, .30, .33), (.32, .22, -.02, .26, .26, .30), (.10, .56, .0, .32, .25, .27), (-.28, .60, .02, .22, .19, .22), (-.06, .88, -.02, .24, .15, .21), (.40, .52, .04, .14, .15, .18)]
    for i, (x, y, q, a, b, c) in enumerate(L if d == 0 else [(-.22, .24, 0, .34, .30, .32), (.27, .23, 0, .31, .28, .31), (.0, .64, 0, .36, .38, .28)] if d == 1 else [(0, .46, 0, .56, .58, .36)]): g.kaya((x, y, q), (a, b, c), t=5100 + i + (tur == 'B') * 40, ton=T())
    if d == 0:
        for i in range(11): a = i * .571; g.kaya((np.sin(a) * .47, z.uniform(.02, .07), np.cos(a) * .32), (z.uniform(.05, .12), z.uniform(.04, .08), z.uniform(.05, .10)), t=5200 + i + (tur == 'B') * 40, ton=T())
        if tur == 'B': g.kiris((-.52, .06, .36), (.36, .92, .18), .15, .13, 'k0', pah=.012, uc=(1, 1), ton=g.ton(.8, .95))
        else: g.kiris((.50, .02, .34), (-.10, .70, .30), .12, .035, 't4', pah=0, uc=(1, 1))
    return g
for t in 'AB': kit('TelRulo_' + t, tur='rulo')[:] = [rulo(d, t) for d in range(3)]
for t in 'AB': kit('DemirHalka_' + t, tur='engel')[:] = [halka(d, t) for d in range(3)]
for t in 'AB': kit('TunelTorba_' + t, tur='siper')[:] = [ttorba(d, t) for d in range(3)]
for t in 'AB': kit('TunelTas_' + t, tur='siper')[:] = [ttas(d, t) for d in range(3)]
PIS = {}
def pis(ad, d=0):
    if (ad, d) not in PIS: k = KITLER[ad]; PIS[ad, d] = pisir(k['lod'][d], **{**dict(zemin=0.), **k['ao']})
    return PIS[ad, d]
if __name__ == '__main__':
    for ad, k in KITLER.items(): print(ad, [g.ucgen for g in k['lod']])
