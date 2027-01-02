"""Ağaçlar ve otlar: fıstık çamı, zeytin, servi, bahar dalı, çalı, ot, gelincik, sarı çiçek, saz, kaya."""
from yapi_lib import *; from m_ortak import M, kayaGrup
def govde(k, yol, r, c=(1, 1, 1), n=10): k.boru(yol, r, 'kabuk', c, n)
def fistikCami(k, h=10, R=4.6, egri=.9):
    c = (1.0, .96, .92); n = 8 if k.d == 0 else 4; a0 = k.r.random() * 6.3; G = [V(0, -.4, 0)] + [V(cos(a0) * egri * sin(t * 2.2) + k.j(.1), h * .74 * t, sin(a0) * egri * sin(t * 2.2) + k.j(.1)) for t in np.linspace(.08, 1, n)]; govde(k, G, [.42, .34] + list(np.linspace(.3, .17, n - 1)), c, 12)
    if k.d == 0: [k.boru([(0, .3, 0), (cos(a) * .5, .05, sin(a) * .5), (cos(a) * 1.0, -.2, sin(a) * 1.0)], [.2, .11, .03], 'kabuk', c, 6) for a in (.4, 1.7, 2.8, 4.1, 5.3)]
    T = G[-1]; mer = T + V(0, -h * .12, 0); U = []
    for i in range(9 if k.d == 0 else 6 if k.d == 1 else 0):
        a = i * 2.4 + k.j(.3); q = R * k.r.uniform(.45, .82); b = G[-1 - (i % 3 if k.d < 2 else 0)]; e = T + V(cos(a) * q, h * k.r.uniform(.07, .17), sin(a) * q); m = (b + e) / 2 + V(0, k.r.uniform(-.1, .35), 0); govde(k, [b, m, e], [.13, .08, .03], c, 6); U.append(e); U.append(m * .4 + e * .6 + V(0, .3, 0))
    # tepe: üst üste binen yuvarlak yaprak kümeleri; kartlar kümenin dışına bakar, altı düz ve gölgeli (şemsiye biçimi)
    L = [(0, h * .115, 0, R * .50)] + [(cos(a) * R * .56, h * .045 + k.j(h * .02), sin(a) * R * .56, R * k.r.uniform(.40, .50)) for a in [i * 2 * pi / 6 + k.j(.3) for i in range(6)]] + ([(cos(a) * R * .30, h * .15 + k.j(.2), sin(a) * R * .30, R * .34) for a in (.5, 2.6, 4.7)] if k.d < 2 else [])
    n = (11, 5, 2)[k.d]; B_ = (1.02, 1.42, 2.15)[k.d]
    for x, y, z, q in L:
        C = T + V(x, y, z)
        for i in range(n):
            t = (i + .5) / n; yy = 1 - 1.12 * t; w = i * 2.39996 + k.j(.4) + x; rr = sqrt(max(0, 1 - yy * yy)); d = V(cos(w) * rr, yy, sin(w) * rr); p = C + d * V(q, q * .52, q) * k.r.uniform(.72, .98); g = birim(d * V(1, 1.5, 1) + V(k.j(.35), k.j(.25), k.j(.35))); u = birim(np.cross(g, V(k.j(1), k.j(1), k.j(1)) + V(.01, .3, .01))); v = np.cross(g, u); s_ = .50 + .52 * max(0, .5 + yy * .5) + .14 * (y / (h * .15)) + k.j(.07); k.yaprak('cam', p, u, v, q * B_ * k.r.uniform(.9, 1.2), q * B_ * k.r.uniform(.9, 1.2), (s_ * .98, s_, s_ * .86), C * .6 + mer * .4)
def kuru(k, h, r, c=(.21, .19, .18), ust=(.36, .33, .31), egri=.6, kol=7, yay=.9, kok=True, yap=0, bas=.42):
    """yanmış ağaç: kömürleşmiş gövde, kırık tepe, çıplak dallar; yap>0: birkaç kavruk yaprak kümesi"""
    U = []; a0 = k.r.random() * 6.3; G = [V(cos(a0) * egri * sin(t * 2.3) + k.j(.07), h * t - .35 * (t == 0), sin(a0) * egri * sin(t * 2.3) + k.j(.07)) for t in np.linspace(0, 1, 8 if k.d == 0 else 5)]; k.boru(G, [r * 1.25] + list(np.linspace(r, r * .28, len(G) - 1)), 'kabuk', c, 11)
    def dal(p, d, L, q, s):
        m = ((5, 3, 2), (3, 2, 2), (1, 1, 1))[min(s, 2)][k.d]; Y = [p]; Q = [q]; x = p; v = d
        for i in range(m): v = birim(v + V(k.j(.34), k.j(.2) + .09, k.j(.34))); x = x + v * L / m; Y.append(x); Q.append(max(.008, q * (1 - .88 * (i + 1) / m)))
        t = .25 + .5 * k.r.random(); k.boru(Y, Q, 'kabuk', tuple(np.array(c) * (1 - t) + np.array(ust) * t), 7 if s == 0 else 4 if s == 1 else 3); U.append(Y[-1])
        if s < (3 if k.d == 0 else 1 if k.d == 1 else 0):
            for i in range((4, 3, 2)[s]): e = k.r.uniform(.35, .95) * m; j = min(m - 1, int(e)); w = birim(np.cross(v, V(k.j(1), k.j(1), k.j(1)))); dal(Y[j] + (Y[j + 1] - Y[j]) * (e - j), birim(v * .7 + w * .85 + V(0, .2, 0)), L * k.r.uniform(.34, .55), Q[j] * .58, s + 1)
    for i in range(kol if k.d < 2 else kol // 2 + 1): t = bas + (1 - bas) * (i + .5) / kol; j = min(len(G) - 2, int(t * (len(G) - 1))); a = a0 + i * 2.4 + k.j(.5); dal(G[j] + (G[j + 1] - G[j]) * (t * (len(G) - 1) - j), birim(V(cos(a) * yay, k.r.uniform(.25, .9), sin(a) * yay)), h * .42 * (1.15 - t * .6) * k.r.uniform(.75, 1.15), r * (1.02 - t * .72) * .62, 0)
    if k.d < 2: [k.boru([G[-1] + V(cos(a) * r * .15, -.1, sin(a) * r * .15), G[-1] + V(cos(a) * r * .25, k.r.uniform(.2, .6), sin(a) * r * .25)], [r * .16, .008], 'kabuk', (.62, .47, .33) if i % 2 else c, 4) for i, a in enumerate((.3, 1.6, 2.9, 4.4))] # kırık tepe kıymıkları
    if kok and k.d < 2: [k.boru([(0, r * .9, 0), (cos(a) * r * 1.5, .07, sin(a) * r * 1.5), (cos(a) * r * 3.2, -.14, sin(a) * r * 3.2)], [r * .6, r * .34, .03], 'kabuk', c, 5) for a in (.4, 1.7, 2.9, 4.1, 5.4)]
    for i in range(min(yap, len(U))): e = U[(i * 5) % len(U)]; w = k.r.random() * 6.3; t = k.r.uniform(.5, .75); k.yaprak('cam', e, V(cos(w), k.j(.4), sin(w)), V(k.j(.4), .7, k.j(.5)), 1.5, 1.3, (t * .85, t * 1.0, t * .7), G[-1])
def tasSerp(k, n, a, b, r, topr=0):
    """çamura gömülü soluk taşlar"""
    for i in range((n, max(2, n * 2 // 3), max(2, n // 3))[k.d]): w = i * 2.4 + k.j(.5); q = r * sqrt((i + .4) / n); g = k.r.uniform(a, b) * (1.5 if i == 0 else 1); t = k.r.uniform(.86, 1.16); k.tas((cos(w) * q, g * .16, sin(w) * q), (g * 1.35, g * .8, g), 'kaya', (.92 * t, .78 * t, .62 * t))
def kraterKenar(k, tahta=0, torba_=0):
    """çukur ağzının 2,4 m'lik parçası (+z dışarı): kabaran kesekli toprak, gömülü taşlar; istenirse parçalanmış kalas ve patlamış torba"""
    T = (.31, .215, .15)
    for i in range((6, 4, 3)[k.d]): x = -1.15 + 2.3 * (i + .5) / (6, 4, 3)[k.d]; g = k.r.uniform(.5, .95) * (1, 1.2, 1.5)[k.d]; t = k.r.uniform(.8, 1.15); k.tas((x, k.j(.09), k.j(.3)), (g * 1.5, g * .84, g * 1.1), 'kaya', tuple(np.array(T) * t))
    for i in range((6, 4, 2)[k.d]): x, q = k.r.uniform(-1.2, 1.2), k.r.uniform(.35, 1.25); g = k.r.uniform(.4, .8) * (1, 1.15, 1.6)[k.d]; t = k.r.uniform(.7, 1.05); k.tas((x, .02 - q * .62, -q), (g * 1.4, g * .8, g), 'kaya', tuple(np.array(T) * t)) # iç yamaçtaki kopmuş kesekler
    for i in range((8, 5, 3)[k.d]): x, z = k.r.uniform(-1.25, 1.25), k.r.uniform(-1.0, .9); g = k.r.uniform(.18, .56) * (1, 1.15, 1.5)[k.d]; t = k.r.uniform(.85, 1.15); k.tas((x, (.24 if z > -.3 else .24 + (z + .3) * .62) + g * .1, z), (g * 1.45, g * .8, g), 'kaya', ((1.02 * t, .87 * t, .69 * t) if i % 3 == 0 else (.70 * t, .57 * t, .44 * t)))
    if k.d == 0: [k.tas((k.r.uniform(-1.3, 1.3), .10, k.r.uniform(.1, 1.1)), (g, g * .8, g), 'kaya', tuple(np.array(T) * 1.2)) for g in [k.r.uniform(.08, .2) for _ in range(9)]]
    for i in range(tahta): a = k.r.uniform(-1.2, 1.2) + (pi if i % 2 else 0); L = k.r.uniform(1.1, 2.1); p = V(k.r.uniform(-.8, .8), .06, k.r.uniform(-.4, .4)); d = birim(V(cos(a), k.r.uniform(.05, .45), sin(a))); k.kalas(p - d * L * .35, p + d * L * .65, .17, .045, 'tahta', (.72, .66, .6))
    if torba_: k.torba((-.35, .08, .1), .5, .8, .44, .24, None, (.92, .9, .86)); k.torba((.42, .06, .25), -.3, .78, .42, .22, None, (.8, .77, .72)); k.torba((.02, .27, .2), .1, .72, .4, .2, None, (1, .97, .92)); k.torna([(0, .14), (.10, .11), (.24, .04), (.40, 0)], 'cuval', (1.15, .96, .66), 10, (.95, .03, .12)); [k.kutu((.72 + k.j(.1), .12 + k.j(.03), .15 + k.j(.16)), (.2, .012, .13), 'cuval', .8, rot(k.r.random() * 6, k.j(.6), k.j(.6)), 0) for _ in range(4 if k.d < 2 else 1)]
def zeytin(k, h=4.6, R=2.3, yap='zeytin', c=(.92, .9, .86), yt=1.0):
    a0 = k.r.random() * 6.3; C = V(0, h * .62, 0); D = []
    govde(k, [(0, -.3, 0), (.05, .25, .03), (.16 * cos(a0), .8, .16 * sin(a0)), (.1, 1.25, .1)], [.42, .34, .27, .24], c, 11)
    if k.d < 2:
        for i in range(5 if k.d == 0 else 3): a = a0 + i * 2 * pi / (5 if k.d == 0 else 3) + k.j(.4); e = V(cos(a) * R * .62, h * k.r.uniform(.55, .78), sin(a) * R * .62); govde(k, [(.08, 1.0, .06), e * .5 + V(0, .55, 0), e], [.17, .1, .03], c, 6)
    N = (40, 19, 8)[k.d]; B_ = (1.7, 2.3, 3.3)[k.d]
    for i in range(N): t = (i + .5) / N; y = 1 - 1.55 * t; q = sqrt(max(0, 1 - y * y)); a = i * 2.39996; d = V(cos(a) * q, y, sin(a) * q); p = C + d * V(R, h * .36, R) * k.r.uniform(.5, .85); v = birim(d * .8 + V(k.j(.4), .75, k.j(.4))); u = np.cross(v, V(k.j(1), k.j(.3), k.j(1))); s = (.68 + .3 * (y + .55) / 1.55 + k.j(.08)) * yt; k.yaprak(yap, p, u, v, B_ * .86, B_, (s, s, s * .97), C)
def servi(k, h=9, R=.85):
    govde(k, [(0, -.3, 0), (0, 1.2, 0), (0, h * .7, 0)], [.2, .15, .04], (.8, .74, .7), 7); N = (64, 28, 9)[k.d]; B_ = (1.5, 2.1, 3.6)[k.d]
    for i in range(N): t = (i + .5) / N; y = .5 + (h - 1.2) * t; q = R * (sin(pi * min(1, t * .78 + .2)) ** .7) * .62; a = i * 2.39996; d = V(cos(a), 0, sin(a)); v = birim(V(0, 1, 0) + d * .16); u = np.cross(v, birim(d + V(k.j(.9), 0, k.j(.9)))); s = .72 + .4 * t + k.j(.08); k.yaprak('servi', V(0, y, 0) + d * q, u, v, B_ * .72, B_ * 1.15, (s, s, s * 1.02), (0, y - .2, 0), False)
def obek(k, ad, n, r, w, h, yt=1, dn=1):
    n = (n, max(2, n * 2 // 3), max(2, n // 2))[k.d] if dn else n
    for i in range(n): a = i * 2.39996 + k.j(.3); q = r * sqrt((i + .3) / n); x, z = cos(a) * q, sin(a) * q; w_ = k.r.random() * 3.15; s = (.85 + k.j(.15)) * yt; g = k.r.uniform(.8, 1.15) * (1 if k.d == 0 else 1.2); k.yaprak(ad, (x, -.04, z), (cos(w_), 0, sin(w_)), (k.j(.15), 1, k.j(.15)), w * g, h * g, (s, s, s), None, False)
A, K = 'agac', 'kaya'
ag = lambda r, h: [(-r, r, 0, h, -r, r, A)]
MODEL = {'CamYanik1': M(lambda k: kuru(k, 8.6, .36), ag(.3, 7), uz=520, tohum=3, agac=1), 'CamYanik2': M(lambda k: kuru(k, 6.4, .34, egri=1.0, kol=6, yay=1.15, yap=7), ag(.3, 6), uz=500, tohum=8, agac=1), 'CamYanik3': M(lambda k: kuru(k, 10.2, .38, egri=.8, kol=9, bas=.5), ag(.3, 7), uz=520, tohum=14, agac=1),
 'ZeytinYanik1': M(lambda k: kuru(k, 3.3, .34, egri=.35, kol=6, yay=1.2, bas=.38), ag(.3, 2), uz=340, tohum=21, agac=1), 'ZeytinYanik2': M(lambda k: kuru(k, 2.8, .3, egri=.4, kol=5, yay=1.3, bas=.45), ag(.28, 1.8), uz=320, tohum=25, agac=1), 'ServiYanik': M(lambda k: kuru(k, 7.8, .2, egri=.12, kol=14, yay=.45, bas=.22), ag(.2, 6), uz=440, tohum=31, agac=1),
 'Tas1': M(lambda k: tasSerp(k, 5, .10, .26, .5), lod=2, uz=60), 'Tas2': M(lambda k: tasSerp(k, 3, .22, .48, .5), lod=2, uz=80), 'Tas3': M(lambda k: tasSerp(k, 9, .06, .16, .7), lod=2, uz=45),
 'KraterKenar1': M(kraterKenar, uz=170, tohum=41), 'KraterKenar2': M(kraterKenar, uz=170, tohum=47), 'KraterKenar3': M(lambda k: kraterKenar(k, 3), uz=170, tohum=53), 'KraterKenar4': M(lambda k: kraterKenar(k, 1, 1), uz=170, tohum=59), 'Cam1': M(fistikCami, ag(.3, 7), uz=520, agac=1), 'Cam2': M(lambda k: fistikCami(k, 11.5, 5.4, 1.4), ag(.32, 8), uz=520, tohum=9, agac=1), 'Cam3': M(lambda k: fistikCami(k, 8, 3.7, .6), ag(.28, 5.5), uz=480, tohum=5, agac=1),
 'Zeytin1': M(zeytin, ag(.3, 2), uz=360, agac=1), 'Zeytin2': M(lambda k: zeytin(k, 3.9, 2.0), ag(.28, 1.8), uz=340, tohum=12, agac=1), 'Servi1': M(servi, ag(.2, 6), uz=480, agac=1), 'Servi2': M(lambda k: servi(k, 11, .95), ag(.22, 7), uz=520, tohum=4, agac=1), 'Bahar': M(lambda k: zeytin(k, 4.4, 2.2, 'bahar', (.6, .5, .48), 1.15), ag(.26, 2), uz=360, agac=1),
 'Cali1': M(lambda k: obek(k, 'cali', 9, .55, 1.15, 1.2), uz=150, agac=1), 'Cali2': M(lambda k: obek(k, 'ot2', 7, .4, 1.3, 1.05, 1.1), uz=130, agac=1), 'Maki': M(lambda k: obek(k, 'zeytin', 11, .9, 1.7, 1.7, .85), uz=200, agac=1),
 'Ot': M(lambda k: obek(k, 'ot', 6, .55, .85, .62, 1.05), lod=2, uz=62, agac=1), 'Gelincik': M(lambda k: (obek(k, 'gelincik', 5, .6, .62, .6), obek(k, 'ot', 2, .5, .8, .5)), lod=2, uz=85, agac=1), 'SariCicek': M(lambda k: (obek(k, 'sari', 5, .6, .8, .38), obek(k, 'ot', 2, .5, .7, .45)), lod=2, uz=70, agac=1), 'Sarmasik': M(lambda k: [k.yaprak('sarmasik', (x, y, .06), (1, 0, 0), (0, 1, 0), 1.5, 1.6, .9) for x, y in ((0, 0), (.5, -.9), (-.4, -1.0), (.1, -1.9))], uz=140, agac=1, lod=2)}
