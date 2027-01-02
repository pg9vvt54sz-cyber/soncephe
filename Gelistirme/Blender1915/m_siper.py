"""3 Çamlık Siperleri ve 2 Krater Sırtı: sığınak ağzı, karargâh tentesi, geniş merdiven, cephanelik, kazıklı çit, yel değirmeni, su dolu siperin köprüsü."""
from yapi_lib import *; from m_ortak import M, sandik, fener, teker
R0 = (.78, .68, .56)
def siginakAgzi(k):
    """siper duvarındaki kütük çerçeveli kapı: açıklık +z, y = 0 siper tabanı; 2,6 m açıklık, 2,1–3,2 m yükseklik"""
    for s in (-1, 1): k.boru([(s * 1.62, -.3, .1), (s * 1.5, 2.55, .1)], .15, 'kabuk', (.8, .68, .56), 9); k.boru([(s * 1.95, -.3, .25), (s * 1.55, 2.5, .2)], .11, 'kabuk', (.8, .68, .56), 8)
    for i, y in enumerate((2.66, 2.92)): k.boru([(-2.5 + .2 * i, y, .12 + .1 * i), (2.5 - .2 * i, y, .12 + .1 * i)], .15, 'kabuk', (.86, .72, .6), 9)
    for i in range(7 if k.d == 0 else 3): k.boru([(-1.9 + i * 3.8 / (6 if k.d == 0 else 2), 3.1, -1.1), (-1.9 + i * 3.8 / (6 if k.d == 0 else 2), 3.06, .75)], .1, 'kabuk', .8, 7)
    k.torbaSira((-2.5, 3.16, .2), (2.5, 3.16, .2), 2); k.torbaSira((-2.4, 3.16, -.15), (2.4, 3.16, -.15), 3)
    for s in (-1, 1): k.kutu((s * 2.2, 1.3, -.05), (1.2, 2.7, .1), 'tahta', (.8, .7, .6), None, .01, 0)
    k.kalas((1.0, 2.52, .1), (1.0, 2.52, .55), .06); fener(k, (1.0, 2.0, .5), 1, 0, True, 6)
def tente(k):
    """dört direkli branda gölgelik 4,4 × 3,2"""
    P = lambda x, y: V((x - .5) * 4.6, 2.62 - .5 * y + .28 * (abs(x - .5) * 2) ** 2 * (1 if y < .99 else 1) - .18 * sin(pi * x) * sin(pi * y) * 1.4, (y - .5) * 3.4); n, m = (12, 8) if k.d == 0 else (4, 3); G = [[P(i / n, j / m) for i in range(n + 1)] for j in range(m + 1)]; b = len(k.P); loft(k, G, 'branda', (1.18, 1.08, .9), True, False, False); I = k.I[b]; nn = k.N[b]; s = 1 if nn[:, 1].mean() > 0 else -1; k.ham(k.P[b] - V(0, .015 * s, 0), -nn, k.U[b], (I - I.min())[:, ::-1], 'branda', (.92, .84, .7))
    for x in (0, 1):
        for y in (0, 1): p = P(x, y); k.boru([(p[0], -.2, p[2]), (p[0], p[1] + .12, p[2])], .045, 'kalas', (1, .9, .75), 7); k.halat([(p[0], p[1], p[2]), (p[0] + (x - .5) * 1.6, .9 if y == 0 else .05, p[2] + (y - .5) * 1.4)], .012) if k.d == 0 else None
def merdivenSiper(k):
    """karargâhtan çıkan geniş tahta merdiven: 2,8 m en, 2,1 m yükseliş, 4,2 m koşu; +z'ye çıkar, korkuluk kütüğü"""
    n = 11 if k.d == 0 else 5
    for i in range(n): t = (i + .5) / n; y = 2.1 * (i + 1) / n; k.kutu((0, y - .03, 4.2 * t), (2.7, .07, 4.2 / n + .03), 'kalas', k.tonla(.14), None, .01, 0); k.kutu((0, y - .12, 4.2 * i / n + .02), (2.7, .2, .04), 'kalas', .7, None, .005, 0)
    for s in (-1, 1): k.boru([(s * 1.45, .55, -.1), (s * 1.45, 2.75, 4.3)], .09, 'kabuk', (.9, .76, .62), 8); [k.boru([(s * 1.45, 2.1 * t - .6, 4.2 * t), (s * 1.45, 2.1 * t + .72, 4.2 * t)], .075, 'kabuk', .8, 7) for t in (.02, .5, .97)]
    kat(k, -1.4, 1.4, 0, 4.2, 'z', 0, 2.1)
def cephanelik(k):
    """kütük örtülü yarı gömme cephanelik: 6 × 4,4 m, ağız +z"""
    w, d, h = 6, 4.4, 2.3; k.levha(box(-w / 2, -d / 2, w / 2, d / 2), (0, 0, 0), (1, 0, 0), (0, 0, 1), .08, 'tahta', None, 'kalas', .8, n_ters=True); kat(k, -w / 2, w / 2, -d / 2, d / 2, .04)
    for z, ac in ((-d / 2, 0), (d / 2, 1)):
        for a, b in (((-w / 2, -.9), (.9, w / 2)) if ac else ((-w / 2, w / 2),)): k.kutu(((a + b) / 2, h / 2, z), (b - a, h, .1), 'tahta', (.85, .76, .65), None, .01, 0); kutuB(k, a, b, 0, h, z - .3 if z < 0 else z - .06, z + .06 if z < 0 else z + .5, 'toprak'); k.torbaSira((a + .1, 0, z + (.32 if ac else -.3)), (b - .1, 0, z + (.32 if ac else -.3)), 7 if k.d < 2 else 2) if ac or k.d == 0 and 0 else None
    for s in (-1, 1): k.kutu((s * w / 2, h / 2, 0), (.1, h, d), 'tahta', (.85, .76, .65), None, .01, 2); k.torbaSira((s * (w / 2 + .3), 0, -d / 2), (s * (w / 2 + .3), 0, d / 2 + .3), 6 if k.d < 2 else 2); kutuB(k, s * w / 2 - .06 - (.45 if s < 0 else 0), s * w / 2 + .06 + (.45 if s > 0 else 0), 0, h, -d / 2, d / 2, 'toprak')
    n = 20 if k.d == 0 else 9 if k.d == 1 else 4
    for i in range(n): x = -w / 2 - .4 + (w + .8) * (i + .5) / n; k.boru([(x, h + .14, -d / 2 - .6), (x, h + .14, d / 2 + .75)], (w + .8) / n / 2, 'kabuk', k.tonla(.12), 7)
    for z in (-1.4, 0, 1.4): k.torbaSira((-w / 2, h + .28, z), (w / 2, h + .28, z), 2)
    kutuB(k, -w / 2 - .4, w / 2 + .4, h, h + .55, -d / 2 - .6, d / 2 + .75, 'tahta'); kat(k, -w / 2, w / 2, -d / 2, d / 2, h + .55)
    for i, (x, z) in enumerate(((-2.4, -1.5), (-1.4, -1.6), (-2.4, -.6), (2.3, -1.5), (2.4, -.5), (1.3, -1.6))): sandik(k, .9, .5, .6, (x, .05, z), k.j(.1), renk=(.72, .78, .62)); sandik(k, .9, .5, .6, (x, .57, z), k.j(.15), renk=(.72, .78, .62)) if i % 2 == 0 else None
    kutuB(k, -2.9, -.9, 0, .9, -2, -.3, 'tahta'); kutuB(k, .8, 2.9, 0, .9, -2, -.2, 'tahta'); k.kalas((.5, h, -.4), (.5, h - .3, -.4), .05); fener(k, (.5, h - .8, -.4), 1, 0, True, 6)
    for i in range(6 if k.d == 0 else 2): k.boru([(2.5 - i * .22, .05, 1.5), (2.5 - i * .22, .62, 1.5), (2.5 - i * .22, .78, 1.5)], [.085, .085, .02], 'pas', (1.2, 1, .6), 9)
    k.G += [[0, .06, .6], [-.3, .06, -1.2], [1.6, .06, .9], [-1.8, .06, 1]]
def kazikCit(k, L=6):
    n = 20 if k.d == 0 else 9
    for i in range(n): x = -L / 2 + L * (i + .5) / n; hh = 1.25 + k.j(.2); q = k.j(.07); k.boru([(x, -.4, k.j(.03)), (x + q, hh - .16, k.j(.05)), (x + q * 1.1, hh, 0)], [.065, .06, .008], 'kabuk', k.tonla(.2), 6, False) if k.r.random() < .92 else None
    for y in (.35, .9): k.boru([(-L / 2, y + k.j(.05), .06), (0, y + k.j(.05), .07), (L / 2, y + k.j(.05), .06)], .035, 'kabuk', .8, 5)
    kutuB(k, -L / 2, L / 2, 0, 1.0, -.1, .1, 'tahta')
def degirmen(k):
    """taş yel değirmeni: 8,4 m gövde, alt kat odası, iç merdivenle üst kat; kırık kanatlar +z"""
    n = 28; ri = lambda y: 3.05 - y * .07; G = lambda y: 3.55 - y * .1
    # dış kabuk: kapı ve pencereler açık → dilimli sıra
    N = 28 if k.d == 0 else 20 if k.d == 1 else 12; Y = [0, 2.3, 3.0, 4.6, 5.4, 7.6, 8.4] if k.d < 2 else [0, 2.3, 4.6, 8.4]; ac = lambda i, y0, y1: (y1 <= 2.31 and i in ((N // 4 - 1, N // 4) if k.d < 2 else (N // 4,))) or (k.d < 2 and abs(y0 - 4.6) < .01 and i in (N // 4, 0, N // 2))
    for a in range(len(Y) - 1):
        for i in range(N):
            if ac(i, Y[a], Y[a + 1]): continue
            A = [2 * pi * (i + q) / N for q in (0, 1)]
            for s, r_, kt in ((1, G, 'moloz'), (-1, ri, 'siva')):
                P = np.array([(cos(t) * r_(y), y, sin(t) * r_(y)) for t, y in ((A[0], Y[a]), (A[1], Y[a]), (A[1], Y[a + 1]), (A[0], Y[a + 1]))]); nn = np.array([(cos(t) * s, .08 * s, sin(t) * s) for t in (A[0], A[1], A[1], A[0])]); T = np.array([[0, 1, 2], [0, 2, 3]]); T = T[:, ::-1] if np.cross(P[1] - P[0], P[2] - P[0]) @ nn[0] < 0 else T; o = OLC[kt]; U = [(t * 3.3 / o, y / o) for t, y in ((A[0], Y[a]), (A[1], Y[a]), (A[1], Y[a + 1]), (A[0], Y[a + 1]))]; k.ham(P, nn, U, T, kt, (1.05, 1.02, .98) if s > 0 else .8)
            if Y[a] < 8.4: t0, t1 = A; x = [cos(t) * q for t in A for q in (ri(Y[a]), G(Y[a]))]; z = [sin(t) * q for t in A for q in (ri(Y[a]), G(Y[a]))]; kutuB(k, min(x) + .05, max(x) - .05, Y[a], Y[a + 1], min(z) + .05, max(z) - .05)
    if k.d < 2:
        for i, y0, y1 in ((N // 4 - 1, 0, 2.3), (N // 4, 4.6, 5.4), (0, 4.6, 5.4), (N // 2, 4.6, 5.4)):
            m = 2 if y0 == 0 else 1
            for q, s in ((i, 1), (i + m, -1)): t = 2 * pi * q / N; d_ = V(cos(t), 0, sin(t)); e = V(-sin(t), 0, cos(t)) * s; k.kutu(d_ * ((ri(y0) + G(y0)) / 2 + .03) + V(0, (y0 + y1) / 2, 0), (.62, y1 - y0, .22), 'blok', 1, np.column_stack([d_, V(0, 1, 0), np.cross(d_, V(0, 1, 0))]), .02, 1)
            t = 2 * pi * (i + m / 2) / N; d_ = V(cos(t), 0, sin(t)); R = np.column_stack([np.cross(V(0, 1, 0), d_), V(0, 1, 0), d_]); k.kutu(d_ * ((ri(y1) + G(y1)) / 2 + .04) + V(0, y1 + .1, 0), (.95 * m + .5, .3, .66), 'blok', 1, R, .03, 0)
    k.torna([(0, .05), (3.1, .05)], 'doseme', .9, 24); kat(k, -3, 3, -3, 3, .05); F = Point(0, 0).buffer(2.95, 10).difference(box(-1.95, -1.77, -.85, 1.5)); k.levha(F, (0, 3.6, 0), (1, 0, 0), (0, 0, 1), .08, 'tahta', 'tahta', 'kalas', .9, n_ters=True)
    for a, b, c, d in izgaraB(F, .4): kat(k, a, b, c, d, 3.64); kutuB(k, a, b, 3.4, 3.58, c, d, 'tahta')
    merdivenIc(k, -1.9, -.9, 2.0, -1.77, .05, 3.64)
    # çatı: kırık koni, açıkta mertekler
    M_ = 16 if k.d == 0 else 9
    for i in range(M_): a = i / M_ * 2 * pi; k.kalas((cos(a) * 3.0, 8.3, sin(a) * 3.0), (cos(a) * .15, 11.0, sin(a) * .15), .11, .13)
    for j in range(7 if k.d == 0 else 3):
        m = 7 if k.d == 0 else 3; t0, t1 = j / m, (j + 1.15) / m; r0, r1 = 3.35 * (1 - t0), max(.05, 3.35 * (1 - t1)); q = 30 if k.d == 0 else 14
        for i in range(q):
            a = (i + .5 * (j % 2)) / q * 2 * pi
            if fbm3(np.array([[a * 1.1, t0 * 2.2, 4.4]]), 2)[0] > .12 or k.r.random() < .06: continue
            k.kalas((cos(a) * r0, 8.35 + 2.7 * t0, sin(a) * r0), (cos(a) * r1, 8.35 + 2.7 * t1, sin(a) * r1), 2 * pi * max(r0, .3) / q * .96, .035, 'tahta', k.tonla(.2), 0, atan2(0, 1))
    # kanatlar
    with k.it(0, 7.55, 3.4, 0, .1):
        Rz = rot(0, pi / 2); k.boru([(0, 0, -3.4), (0, 0, 1.0)], .2, 'kalas', (.7, .6, .5), 10); k.torna([(0, -.25), (.36, -.25), (.36, .25), (0, .25)], 'pas', .8, 12, (0, 0, .85), Rz)
        for i, (L, dol) in enumerate(((6.1, .7), (5.9, .35), (3.3, .2), (6.0, .55))):
            a = .42 + i * pi / 2
            with k.it(0, 0, .85, 0, 0, a):
                k.kalas((0, 0, 0), (0, L, 0), .17, .13, renk=(.72, .63, .54)); n = int((L - .9) / .42)
                for j in range(n):
                    y = .95 + j * .42
                    if k.r.random() < .12: continue
                    k.kalas((-.12, y, .03), (1.15, y, .12), .045, .03, renk=(.8, .7, .6)) if k.d < 2 else None
                for x in (.42, .8, 1.15): (k.kalas((x, .9, .03 + .08 * x), (x, L - (.3 if i != 2 else .9 - x * .4), .03 + .08 * x), .045, .03, renk=(.8, .7, .6)) if k.d < 2 else None)
                e = dol * L; P = Polygon(puruzlu([(.02, 1), (1.12, 1), (1.1, e * .7 + .6), (.75, e + .5), (.4, e + .1), (.02, e + .7), (.02, 1)], .14, .3, 7 + i)).buffer(0); k.levha(P, (0, 0, .13), (1, 0, .07), (0, 1, 0), .012, 'branda', 'branda', None, (1.0, .93, .8))
    sandik(k, .8, .45, .5, (1.3, .05, -1.6), .3); k.G += [[1, .07, 1], [.5, .07, -1.5], [1, 3.66, 1], [.6, 3.66, -1.4]]; [k.torba((1.6, .05 + .2 * i, .4), .2 * i, .7, .42, .22) for i in range(3)]
def duzKopru(k, L=5.2):
    n = 13 if k.d == 0 else 5
    for i in range(n): (k.kutu((-L / 2 + L * (i + .5) / n, .06, k.j(.04)), (L / n - .02, .06, 1.6), 'kalas', k.tonla(.16), rot(k.j(.02)), .01, 2) if k.r.random() < .95 else None)
    for s in (-1, 1): k.boru([(-L / 2, -.06, s * .6), (L / 2, -.06, s * .6)], .1, 'kabuk', .8, 7); k.boru([(-L / 2 + .3, .95, s * .85), (L / 2 - .3, .9, s * .85)], .04, 'kabuk', .9, 6); [k.boru([(x, -.3, s * .85), (x, 1.02, s * .85)], .05, 'kabuk', .9, 6) for x in (-L / 2 + .35, 0, L / 2 - .35)]
    kat(k, -L / 2, L / 2, -.8, .8, .09)
MODEL = {'SiginakAgzi': M(siginakAgzi, uz=330, zemin=None), 'Tente': M(tente, uz=200), 'MerdivenSiper': dict(f=merdivenSiper, uz=230, zemin=None), 'Cephanelik': dict(f=cephanelik, uz=360), 'KazikCit': M(kazikCit, uz=200), 'Degirmen': dict(f=degirmen, uz=900), 'AhsapKopru': dict(f=duzKopru, uz=230)}
