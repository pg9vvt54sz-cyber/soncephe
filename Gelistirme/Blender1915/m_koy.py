"""1 Harabe Köy: balkonlu ev, sağlam ev, yarı yıkık ev, harabe, çeşme, kuru taş duvar."""
from yapi_lib import *; from m_ortak import M, fici, kup, bayrak, sandik, fener
SV = (1, .985, .95)
def evGovde(k, w, d, h1, h2, kapilar, pencereler, kir, th, dok=.35):
    """dört duvar × iki kat. kapilar/pencereler: {yüz: [(x0,x1,y0,y1[,'k'])…]} yüz: o on(+z) a arka s sag(+x) l sol"""
    x, z = w / 2 - .22, d / 2 - .22; H = h1 + h2; Y = {'o': ((-x - .22, z), (x + .22, z)), 's': ((x, z - .22), (x, -z + .22)), 'a': ((x + .22, -z), (-x - .22, -z)), 'l': ((-x, -z + .22), (-x, z - .22))}; r = {}
    for y, (a, b) in Y.items():
        K = kapilar.get(y, []); P_ = pencereler.get(y, []); o, u, W = duvar(k, a, b, 0, H, K + P_, kir.get(y), .44, tohum=th + ord(y), dok=dok, renk=SV); r[y] = (o, u)
        for q in P_:
            if W.buffer(.1).contains(box(q[0], q[2], q[1], q[3]).exterior): pencere(k, o, u, q, kepenk=.5 if q[2] > h1 else None)
        for q in K: sove(k, o, u, q); kapi(k, o, u, q, 1.9 if len(q) > 4 else 1.5)
    return r
def doseme(k, w, d, y, acik=None, kir=None, kalas=True):
    P = box(-w / 2 + .4, -d / 2 + .4, w / 2 - .4, d / 2 - .4); P = P.difference(box(*acik)) if acik else P; P = P.difference(kir) if kir is not None else P; k.levha(P, (0, y - .03, 0), (1, 0, 0), (0, 0, 1), .06, 'tahta', 'tahta', 'kalas', (.9, .84, .76), 1.5, n_ters=True)
    for a, b, c, e in izgaraB(P): kat(k, a, b, c, e, y); kutuB(k, a, b, y - .22, y - .05, c, e, 'tahta')
    if kalas and k.d < 2:
        n = int((w - 1) / .7)
        for i in range(n + 1):
            x = -w / 2 + .5 + (w - 1) * i / n; L = P.intersection(LineString([(x, -d / 2), (x, d / 2)]))
            for g in (L.geoms if hasattr(L, 'geoms') else [L]):
                if g.length > .4: c = list(g.coords); k.kalas((x, y - .14, c[0][1]), (x, y - .14, c[-1][1]), .1, .16)
def zeminKat(k, w, d): k.levha(box(-w / 2 - .06, -d / 2 - .06, w / 2 + .06, d / 2 + .06), (0, -.15, 0), (1, 0, 0), (0, 0, 1), .5, 'doseme', None, 'moloz', .9, 1.5, n_ters=True); kat(k, -w / 2, w / 2, -d / 2, d / 2, .1)
def balkonluEv(k):
    w, d, h1, h2 = 9, 7.6, 3.05, 2.85; zeminKat(k, w, d); kir = {'o': [[(-.2, 5.9), (-.3, 4.9), (.5, 4.6), (.9, 5.9)]], 's': [[(5.6, 5.9), (5.8, 4.4), (7.5, 4.0), (7.5, 5.9)]]}
    evGovde(k, w, d, h1, h2, {'o': [(6.0, 7.5, .1, 2.65, 'k'), (5.1, 6.1, h1 + .05, h1 + 2.15)], 'a': [(1.2, 2.3, .1, 2.3)]}, {'o': [(1.0, 2.1, h1 + .75, h1 + 2.3), (7.3, 8.2, h1 + .7, h1 + 2.2), (2.4, 3.3, 1.0, 2.2)], 's': [(1.2, 2.2, 1.0, 2.3), (1.1, 2.1, h1 + .75, h1 + 2.2), (4, 5, h1 + .75, h1 + 2.2)], 'l': [(1.4, 2.4, h1 + .75, h1 + 2.2), (4.6, 5.6, h1 + .75, h1 + 2.2)], 'a': [(5.5, 6.5, h1 + .75, h1 + 2.2)]}, kir, 11)
    for x, z in ((-w / 2, d / 2), (w / 2, d / 2), (w / 2, -d / 2), (-w / 2, -d / 2)): kose(k, x - np.sign(x) * .22, z - np.sign(z) * .22, .1, h1 + h2 - (1.6 if x > 0 and z < 0 else .1))
    doseme(k, w, d, h1, (-4.05, -3.3, -2.9, 1.15)); merdivenIc(k, -4.02, -2.92, 1.1, -3.2, .1, h1)
    catiKirma(k, -w / 2, w / 2, -d / 2, d / 2, h1 + h2, .5, [(1.2, 1.2, 1.7, 1.2, 3), (-1.6, -2, 1.1, .9, 5), (4.4, 3.2, 1.2, 1, 6)], tohum=3)
    for z in (-1.2, 1.4): k.kalas((-w / 2 + .3, h1 + h2 - .1, z), (w / 2 - .3, h1 + h2 - .1, z), .17, .2)
    # cumba/balkon: öne 1,5 m
    b0, b1, z0, z1, y = -.3, 4.3, d / 2, d / 2 + 1.5, h1 + .02; k.levha(box(b0, z0, b1, z1), (0, y - .03, 0), (1, 0, 0), (0, 0, 1), .06, 'tahta', 'tahta', 'kalas', .9, n_ters=True); kat(k, b0, b1, z0 - .5, z1, y); kutuB(k, b0, b1, y - .2, y - .06, z0, z1, 'tahta'); R = (.66, .56, .46)
    for x in (b0 + .08, (b0 + b1) / 2, b1 - .08): k.kalas((x, y - .1, z0 - .2), (x, y - .1, z1), .13, .15, renk=R); k.kalas((x, y - 1.15, z0 + .05), (x, y - .16, z1 - .25), .12, .12, renk=R); k.kalas((x, y, z1 - .08), (x, h1 + h2 - .3, z1 - .08), .13, .13, renk=R); k.kutu((x, h1 + h2 - .42, z1 - .08), (.5, .12, .16), 'kalas', R)
    k.kalas((b0, y - .1, z1 - .03), (b1, y - .1, z1 - .03), .1, .2, renk=R); k.kalas((b0 - .2, h1 + h2 - .3, z1 - .08), (b1 + .2, h1 + h2 - .3, z1 - .08), .14, .16, renk=R)
    for a, b in (((b0, z1 - .08), (b1, z1 - .08)), ((b0 + .08, z0), (b0 + .08, z1)), ((b1 - .08, z0), (b1 - .08, z1))):
        for yy in (.12, .95): k.kalas((a[0], y + yy, a[1]), (b[0], y + yy, b[1]), .07, .07, renk=R)
        L = hypot(b[0] - a[0], b[1] - a[1]); n = int(L / (.17 if k.d == 0 else .4))
        if k.d < 2: [k.kalas((a[0] + (b[0] - a[0]) * i / n, y + .12, a[1] + (b[1] - a[1]) * i / n), (a[0] + (b[0] - a[0]) * i / n, y + .95, a[1] + (b[1] - a[1]) * i / n), .05, .03, renk=R, pah=0) for i in range(1, n)]
        else: k.levha(box(0, 0, L, .8), (a[0], y + .12, a[1]), ((b[0] - a[0]) / L, 0, (b[1] - a[1]) / L), (0, 1, 0), .03, 'kalas', 'kalas', renk=.6)
    kutuB(k, b0, b1, y, y + .98, z1 - .14, z1 - .02, 'tahta'); kutuB(k, b0 + .02, b0 + .14, y, y + .98, z0, z1, 'tahta'); kutuB(k, b1 - .14, b1 - .02, y, y + .98, z0, z1, 'tahta')
    o = V(b0 - .35, h1 + h2 - .02, z1 + .35); e = birim(V(0, .5, -1)); D = unary_union([leke(1, .5, .5, .35, 9), leke(4.2, 1.2, .8, .5, 8)]); k.kiremit(o, (1, 0, 0), e, b1 - b0 + .7, 2.1, lambda x, y: D.contains(Point(x, y))) # balkon saçağı
    p = V(1.75, y + .98, z1 + .03); k.resim('bayrak', p - V(0, 1.25, 0), (1, 0, 0), (0, 1, 0), 1.9, 1.27, 10, 7, lambda x, q: (0, 0, .05 * sin(x * 11 + q * 3) * (1 - q * .7) + .03)) # korkuluğa asılı
    fici(k, .27, .74, (.2, .1, d / 2 + .5)); kup(k, (4.05, .1, d / 2 + .45)); k.moloz((-3.6, 0, d / 2 + .9), 1.5, 34, yuk=.5); k.G += [[-2, .12, 1], [2, .12, -1.5], [3, h1, 1.5], [-.5, h1, -2], [2.2, h1, 4.4], [1, .12, 2]]
def saglamEv(k, th=21, kirik=False):
    w, d, h1, h2 = 8.4, 7.2, 2.95, 2.75; zeminKat(k, w, d); kir = {} if not kirik else {'s': [[(2.3, 2.6), (2.2, 5.8), (7.2, 5.8), (7.2, 3.2), (5.2, 2.5), (4.4, 1.3), (3.2, 1.6)]], 'a': [[(-.3, 2.7), (-.3, 5.8), (3.2, 5.8), (2.6, 4.6), (1.4, 3.7)]]}
    evGovde(k, w, d, h1, h2, {'o': [(3.5, 4.8, .1, 2.5, 'k')], 'a': [(5.6, 6.7, .1, 2.25)]}, {'o': [(1.0, 2.0, .95, 2.25), (6.3, 7.3, .95, 2.25), (1.0, 2.0, h1 + .7, h1 + 2.1), (3.65, 4.65, h1 + .7, h1 + 2.1), (6.3, 7.3, h1 + .7, h1 + 2.1)], 's': [(1.0, 1.9, h1 + .7, h1 + 2.1)] + ([] if kirik else [(4.6, 5.5, h1 + .7, h1 + 2.1), (4.4, 5.3, .95, 2.2)]), 'l': [(1.2, 2.1, h1 + .7, h1 + 2.1), (4.6, 5.5, h1 + .7, h1 + 2.1)], 'a': [(5.7, 6.6, h1 + .7, h1 + 2.1)]}, kir, th, .3 if not kirik else .5)
    for x, z in ((-w / 2, d / 2), (w / 2, d / 2), (w / 2, -d / 2), (-w / 2, -d / 2)): kose(k, x - np.sign(x) * .22, z - np.sign(z) * .22, .1, h1 + h2 - .1 if not (kirik and x > 0 and z < 0) else 2.2)
    K = Polygon(puruzlu([(1.6, -3.6), (1.2, -1.2), (2.6, .4), (4.2, .8), (4.2, -3.6), (1.6, -3.6)], .2, .4, th)).buffer(0) if kirik else None; doseme(k, w, d, h1, (-3.75, -3.1, -2.65, 1.0), K); merdivenIc(k, -3.72, -2.67, .95, -3.05, .1, h1)
    catiKirma(k, -w / 2, w / 2, -d / 2, d / 2, h1 + h2, .5, [(3, -2, 2.6, 2.6, th), (-1, 2, .8, .6, th + 1)] if kirik else [(1.5, 1.8, 1, .7, th), (-2, -2, .6, .5, th + 2)], tohum=th)
    k.kutu((-2.4, h1 + h2 + 1.1, -.6), (.6, 2.2, .6), 'moloz'); k.kutu((-2.4, h1 + h2 + 2.25, -.6), (.74, .12, .74), 'blok')
    if kirik: k.moloz((w / 2 + .5, 0, -1.6), 2.6, 80, yuk=1.0); k.moloz((2.6, .1, -1.8), 1.7, 30, yuk=.5); [k.kalas(a, b, .15, .17) for a, b in (((3.9, .2, -3), (1.0, 3.0, -2.2)), ((4.6, .1, .6), (2.8, 2.9, -.4)), ((5.2, .1, -2.9), (3.4, 3.6, -1.4)))]; kutuB(k, w / 2 - .4, w / 2 + 1.6, 0, .7, -3, -.2); kirikTorba(k)
    k.G += [[-1, .12, 1.4], [2.2, .12, 2], [1, .12, -2], [-1, h1, 2], [1.5, h1, 2.2], [-.8, h1, -2]]
def kirikTorba(k): k.torbaSira((w0, .1, 4.5) if 0 else (-3.6, 0, 4.6), (-.9, 0, 4.6), 5); kutuB(k, -3.7, -.8, 0, .8, 4.4, 4.8, 'toprak')
def harabe(k):
    """çatısı gitmiş tek katlı taş ev; avludan kapısız girilir"""
    w, d, h = 8, 6.4, 3.3; zeminKat(k, w, d); evGovde(k, w, d, 2.9, .9, {'o': [(1.0, 2.3, .1, 2.4, 'k')], 's': [(2.2, 3.3, .1, 2.2)]}, {'o': [(4.6, 5.6, 1, 2.2)], 'l': [(2.6, 3.6, 1, 2.2)], 'a': [(4.6, 5.6, 1, 2.2)]}, {'o': [[(3, 3.9), (3.2, 3.1), (4.4, 2.7), (5.8, 3.2), (6.6, 1.5), (8.2, .8), (8.2, 3.9)]], 's': [[(-.2, .7), (.6, 1.3), (1.9, 2.6), (3.8, 3.0), (3.8, 3.9), (-.2, 3.9)]], 'a': [[(2.6, 3.9), (3.2, 2.9), (4.4, 2.6), (5.2, 3.9)]], 'l': [[(0, 3.9), (.4, 3.3), (3.4, 3.1), (5, 3.9)]]}, 41, .6)
    for a, b in (((-3.4, 3.2, -2.6), (-1.2, .15, 1.6)), ((-.6, 3.1, -2.8), (.4, .1, 1.2)), ((2, .2, -2), (3.4, 2.6, -2.8))): k.kalas(a, b, .16, .18)
    for i in range(3): k.kalas((-3.6, 3.15, -2.2 + i * 1.5), (1.8 - i, 3.1, -2.2 + i * 1.5), .15, .17)
    k.moloz((3.2, 0, 2.6), 2.3, 70, yuk=.9); k.moloz((-1, .1, -1.4), 1.6, 26, yuk=.3)
    for i in range(26 if k.d == 0 else 8 if k.d == 1 else 0): a = k.r.random() * 6.3; q = k.r.random() * 1.9; x, z = 1.6 + cos(a) * q, .6 + sin(a) * q; w_ = k.r.random() * 6.3; k.boru([(x, .16 + k.r.random() * .12, z), (x + cos(w_) * .4, .17 + k.r.random() * .14, z + sin(w_) * .4)], .1, 'kiremit', k.tonla(.2), 6, False)
    kutuB(k, 2.4, 4.4, 0, .7, 1.8, 3.6); k.G += [[-2, .12, 1], [1, .12, -2], [0, .12, 2]]
def cesme(k):
    """sekizgen havuzlu taş çeşme"""
    R8 = [pi / 8 + i * pi / 4 for i in range(8)]
    k.torna([(0, 0), (2.35, 0), (2.35, .14), (2.1, .14)], 'doseme', .95, 24)
    for i in range(8):
        a, b = R8[i], R8[(i + 1) % 8]; p, q = V(cos(a), 0, sin(a)), V(cos(b), 0, sin(b)); m = birim(p + q); Rm = np.column_stack([birim(q - p), V(0, 1, 0), np.cross(birim(q - p), V(0, 1, 0))]); g = np.linalg.norm(q - p)
        for t in (range(2) if k.d == 0 else [0]): n = 2 if k.d == 0 else 1; c = (p + (q - p) * (t + .5) / n) * 1.72; k.kutu(c + V(0, .41, 0), (g * 1.72 / n - .008, .68, .24), 'blok', k.tonla(.08), Rm, .02, 0)
        k.kutu((p + q) / 2 * 1.72 + V(0, .8, 0), (g * 1.8, .13, .4), 'blok', k.tonla(.06), Rm, .03, 0)
    k.torna([(0, .32), (1.55, .32)], 'doseme', .6, 16)
    b = len(k.P); k.torna([(0, .66), (1.62, .66)], 'atlas', (.42, .62, .6), 16); a = ATL['duz']; k.U[b] = k.U[b] % 1 * .2 + (a[0] + .01, a[1] + .01) # su yüzü
    k.kutu((0, .55, 0), (.98, .9, .98), 'blok', .98, None, .03, 1); k.kutu((0, 1.05, 0), (1.12, .12, 1.12), 'blok', 1.02, None, .04, 0); k.torna([(.46, 1.1), (.45, 2.3), (.5, 2.36), (.64, 2.42), (.66, 2.54), (.6, 2.6), (.5, 2.62), (.46, 2.78), (.3, 2.98), (.1, 3.08), (.1, 3.16), (.15, 3.22), (.12, 3.32), (0, 3.38)], 'blok', 1, 8 if k.d else 24)
    for i in range(4):
        d = i * pi / 2; c, s_ = cos(d), sin(d); k.boru([(c * .44, 1.5, s_ * .44), (c * .66, 1.5, s_ * .66), (c * .72, 1.44, s_ * .72)], .035, 'pas', .8, 8)
        if k.d < 2: b = len(k.P); k.boru([(c * q, y, s_ * q) for q, y in ((.72, 1.43), (.8, 1.34), (.88, 1.12), (.92, .66))], [.02, .018, .02, .03], 'atlas', (1.1, 1.3, 1.35), 5, False); k.U[b] = k.U[b] % 1 * .2 + (a[0] + .01, a[1] + .01)
    for a_ in R8: kutuB(k, cos(a_ + pi / 8) * 1.62 - .5, cos(a_ + pi / 8) * 1.62 + .5, 0, .86, sin(a_ + pi / 8) * 1.62 - .5, sin(a_ + pi / 8) * 1.62 + .5)
    kutuB(k, -.55, .55, 0, 3.1, -.55, .55); [k.tas((cos(a) * 2.2, .2, sin(a) * 2.2), (.5, .35, .4), 'blok') for a in (.7, 1.1)]
def kuruDuvar(k, L=6, h=1.05, kir=False):
    n = int(L / .42); 
    for r_ in range(5 if k.d == 0 else 3 if k.d == 1 else 1):
        H = h / (5 if k.d == 0 else 3 if k.d == 1 else 1); m = n if k.d == 0 else n // 2 if k.d == 1 else 4
        for i in range(m):
            x = -L / 2 + (i + .5 + (r_ % 2) * .4) * L / m
            if kir and r_ * H > h * (.25 + .75 * abs(x / L * 2)): continue
            k.tas((x, r_ * H + H * .45, k.j(.05)), (L / m * 1.22, H * 1.35, .5 - r_ * .03), 'kaya' if k.r.random() < .6 else 'blok', don=False)
    kutuB(k, -L / 2, L / 2, 0, h * (.9 if not kir else .5), -.27, .27)
def kiremitMoloz(k, R=2.1):
    """çöken çatıdan dökülen yığın: kırık alaturka kiremitler, moloz ve üstüne devrilmiş kirişler"""
    k.moloz((0, 0, 0), R, 34, yuk=.75); n = (74, 34, 12)[k.d]; m = (6, 4, 3)[k.d]
    for i in range(n):
        a = k.r.random() * 6.283; q = k.r.random() ** .62 * R * 1.15; s = (1, 1.2, 1.7)[k.d]; r0, L = .105 * s, k.r.uniform(.2, .44) * s; y = .78 * max(0, 1 - q / (R * 1.2)) ** 1.2 + .07
        M_ = rot(k.r.random() * 6.3, k.j(.5), k.j(.6) + (pi if k.r.random() < .3 else 0)); c = V(cos(a) * q, y, sin(a) * q); P, N, U, I = [], [], [], []
        for t, rr in ((-1, r0), (1, r0 * .8)):
            for yz in (1, 0):
                for j in range(m + 1): f = pi * j / m; d = V(cos(f), sin(f), 0); P.append(c + M_ @ (d * (rr - (0 if yz else .016)) + V(0, 0, t * L / 2))); N.append(M_ @ (d if yz else -d)); U.append((j / m * .14 + i * .037, t * L * .22 + i * .11))
        g = m + 1
        for j in range(m):
            for o, ters in ((0, 0), (g, 1)): x = [o + j, o + j + 1, o + j + 1 + 2 * g, o + j + 2 * g]; x = x[::-1] if ters else x; I += [x[0], x[1], x[2], x[0], x[2], x[3]]
        for o in (0, 2 * g): # kırık ağız kalınlığı
            for j in range(m): x = [o + j, o + j + 1, o + g + j + 1, o + g + j]; I += [x[0], x[1], x[2], x[0], x[2], x[3], x[0], x[2], x[1], x[0], x[3], x[2]] if k.d < 2 else []
        t = k.r.uniform(.82, 1.16); k.ham(np.array(P), np.array(N), U, I, 'kiremit', (t * 1.05, t, t * .96))
    for i in range(7 if k.d < 2 else 4): a = -.5 + i * .33 + k.j(.2); L = k.r.uniform(2.0, 3.4); p = V(cos(a) * .3 + k.j(.5), .25 + .07 * i, sin(a) * .5 + k.j(.5)); d = birim(V(cos(a), .32 + k.j(.24), sin(a))); k.kalas(p - d * L * .42, p + d * L * .58, k.r.uniform(.12, .19), k.r.uniform(.1, .15), 'kalas', (.78, .7, .62))
MODEL = {'KiremitMoloz': M(kiremitMoloz, [(-1.2, 1.2, 0, .6, -1.2, 1.2, 'tahta')], uz=240, tohum=7), 'BalkonluEv': dict(f=balkonluEv, uz=620), 'SaglamEv': dict(f=saglamEv, uz=620), 'YikikEv': dict(f=lambda k: saglamEv(k, 33, True), uz=620), 'HarabeEv': dict(f=harabe, uz=560), 'Cesme': dict(f=cesme, uz=300), 'KuruDuvar': dict(f=kuruDuvar, uz=260), 'KuruDuvarYikik': dict(f=lambda k: kuruDuvar(k, 6, 1.05, True), uz=260)}
