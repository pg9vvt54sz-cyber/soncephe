"""Ağaçlar ve otlar: fıstık çamı, zeytin, servi, bahar dalı, çalı, ot, gelincik, sarı çiçek, saz, kaya."""
from yapi_lib import *; from m_ortak import M, kayaGrup
def govde(k, yol, r, c=(1, 1, 1), n=10): k.boru(yol, r, 'kabuk', c, n)
def fistikCami(k, h=10, R=4.6, egri=.9):
    c = (1.0, .86, .76); n = 8 if k.d == 0 else 4; a0 = k.r.random() * 6.3; G = [V(0, -.4, 0)] + [V(cos(a0) * egri * sin(t * 2.2) + k.j(.1), h * .74 * t, sin(a0) * egri * sin(t * 2.2) + k.j(.1)) for t in np.linspace(.08, 1, n)]; govde(k, G, [.42, .34] + list(np.linspace(.3, .17, n - 1)), c, 12)
    if k.d == 0: [k.boru([(0, .3, 0), (cos(a) * .5, .05, sin(a) * .5), (cos(a) * 1.0, -.2, sin(a) * 1.0)], [.2, .11, .03], 'kabuk', c, 6) for a in (.4, 1.7, 2.8, 4.1, 5.3)]
    T = G[-1]; mer = T + V(0, -h * .12, 0); U = []
    for i in range(9 if k.d == 0 else 6 if k.d == 1 else 0):
        a = i * 2.4 + k.j(.3); q = R * k.r.uniform(.45, .82); b = G[-1 - (i % 3 if k.d < 2 else 0)]; e = T + V(cos(a) * q, h * k.r.uniform(.07, .17), sin(a) * q); m = (b + e) / 2 + V(0, k.r.uniform(-.1, .35), 0); govde(k, [b, m, e], [.13, .08, .03], c, 6); U.append(e); U.append(m * .4 + e * .6 + V(0, .3, 0))
    N = (78, 34, 13)[k.d]; B_ = (2.3, 3.2, 4.7)[k.d]
    for i in range(N):
        q = R * .9 * sqrt((i + .5) / N); a = i * 2.39996 + k.j(.25); f = q / R; y = h * .2 * sqrt(max(0, 1 - f * f)) + k.j(h * .028) + (-.25 if i % 4 == 0 else .1); p = T + V(cos(a) * q, y + h * .02, sin(a) * q); o = V(cos(a), 0, sin(a)); w = k.r.random() * 6.3; u = V(cos(w), k.j(.3), sin(w)); d = birim(V(0, 1, 0) * k.r.uniform(.25, .9) + o * k.r.uniform(.3, 1.2) * f + V(k.j(.6), 0, k.j(.6))); v = np.cross(d, u); t = .62 + .5 * (y / (h * .2)) * .8 + k.j(.1); k.yaprak('cam', p, u, v, B_ * k.r.uniform(.8, 1.15), B_ * k.r.uniform(.8, 1.1), (t, t * 1.0, t * .92), mer)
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
MODEL = {'Cam1': M(fistikCami, ag(.3, 7), uz=520, agac=1), 'Cam2': M(lambda k: fistikCami(k, 11.5, 5.4, 1.4), ag(.32, 8), uz=520, tohum=9, agac=1), 'Cam3': M(lambda k: fistikCami(k, 8, 3.7, .6), ag(.28, 5.5), uz=480, tohum=5, agac=1),
 'Zeytin1': M(zeytin, ag(.3, 2), uz=360, agac=1), 'Zeytin2': M(lambda k: zeytin(k, 3.9, 2.0), ag(.28, 1.8), uz=340, tohum=12, agac=1), 'Servi1': M(servi, ag(.2, 6), uz=480, agac=1), 'Servi2': M(lambda k: servi(k, 11, .95), ag(.22, 7), uz=520, tohum=4, agac=1), 'Bahar': M(lambda k: zeytin(k, 4.4, 2.2, 'bahar', (.6, .5, .48), 1.15), ag(.26, 2), uz=360, agac=1),
 'Cali1': M(lambda k: obek(k, 'cali', 9, .55, 1.15, 1.2), uz=150, agac=1), 'Cali2': M(lambda k: obek(k, 'ot2', 7, .4, 1.3, 1.05, 1.1), uz=130, agac=1), 'Maki': M(lambda k: obek(k, 'zeytin', 11, .9, 1.7, 1.7, .85), uz=200, agac=1),
 'Ot': M(lambda k: obek(k, 'ot', 6, .55, .85, .62, 1.05), lod=2, uz=62, agac=1), 'Gelincik': M(lambda k: (obek(k, 'gelincik', 5, .6, .62, .6), obek(k, 'ot', 2, .5, .8, .5)), lod=2, uz=85, agac=1), 'SariCicek': M(lambda k: (obek(k, 'sari', 5, .6, .8, .38), obek(k, 'ot', 2, .5, .7, .45)), lod=2, uz=70, agac=1), 'Sarmasik': M(lambda k: [k.yaprak('sarmasik', (x, y, .06), (1, 0, 0), (0, 1, 0), 1.5, 1.6, .9) for x, y in ((0, 0), (.5, -.9), (-.4, -1.0), (.1, -1.9))], uz=140, agac=1, lod=2)}
