"""7 Hava Meydanı: branda hangar, çift kanatlı uçak, enkazlar, gözetleme kulesi, çadır."""
from yapi_lib import *; from m_ortak import M, sandik, bayrak, direk, fener, teker, masa
TEN = (1.35, 1.24, 1.0)
def hangar(k, W=17, D=17, H=7.6):
    """tahta kaburgalı branda hangar; ağzı +z. içine girilir"""
    n = 24 if k.d == 0 else 12 if k.d == 1 else 8; R = lambda a: V(-cos(a) * W / 2, H * sin(a) ** .82 if sin(a) > 0 else 0, 0); A = np.linspace(0, pi, n + 1); kb = 6 if k.d == 0 else 4 if k.d == 1 else 2; m = kb * (3 if k.d == 0 else 1)
    G = []
    for j in range(m + 1):
        t = j / m; z = -D / 2 + D * t; s = .14 * abs(sin(pi * t * kb)) if k.d == 0 else .04; h = []
        for a in A: p = R(a); q = birim(p * V(1, 1.2, 0) + V(0, .01, 0)); w = (gur3(np.array([[a * 3.1, z * .7, 1.5]]))[0] * .16 if k.d == 0 else 0); h.append(p - q * (s - w) * (1 if sin(a) > .06 else 0) + V(0, 0, z))
        G.append(h)
    b = len(k.P); loft(k, G, 'branda', (.98, .9, .74), True, False, False)
    for i in range(b, len(k.P)): k.ham(k.P[i] - k.N[i] * .05, -k.N[i], k.U[i], (k.I[i] - k.I[i].min())[:, ::-1], 'branda', (.62, .56, .46)) if i == b else None
    C = (.72, .62, .52)
    for j in range(kb + 1):
        z = -D / 2 + D * j / kb; P = [R(a) * .985 + V(0, 0, z) for a in np.linspace(0, pi, 13 if k.d == 0 else 7)]; [k.kalas(p, q, .16, .12, renk=C) for p, q in zip(P[:-1], P[1:])]
        if k.d < 2: P2 = [R(a) * .9 + V(0, 0, z) for a in np.linspace(.1, pi - .1, 13 if k.d == 0 else 7)]; [k.kalas(p, q, .1, .08, renk=C) for p, q in zip(P2[:-1], P2[1:])]; [k.kalas(P[i], P2[min(i + (i % 2), len(P2) - 1)], .07, renk=C) for i in range(1, len(P) - 1)]
    for a in np.linspace(.15, pi - .15, 9 if k.d == 0 else 5): p = R(a) * .96; k.kalas(p + V(0, 0, -D / 2), p + V(0, 0, D / 2), .1, renk=C)
    k.kalas((-W * .36, H * .62, D / 2), (W * .36, H * .62, D / 2), .14, .18, renk=C)
    # arka branda (kapı aralıklı) ve ön perde
    Y = Polygon([tuple(R(a)[:2]) for a in np.linspace(0, pi, 22)]); k.levha(Y.difference(box(-1.1, -1, 1.1, 2.4)), (0, 0, -D / 2 + .05), (1, 0, 0), (0, 1, 0), .05, 'branda', 'branda', None, (.8, .73, .6))
    for s in (-1, 1): # toplanmış perdeler
        nn = 9 if k.d == 0 else 5; hh = 9 if k.d == 0 else 5; Q = []
        for i in range(nn):
            u = i / (nn - 1); a0 = (.5 - .5 * u) * pi * .92 + .1; top = R(a0 if s < 0 else pi - a0) + V(0, 0, D / 2 + .05); alt = V(s * (W / 2 - .25 - u * 1.0), 0.02, D / 2 + .1); st = []
            for j in range(hh): t = j / (hh - 1); e = t ** .62; p = top * (1 - e) + alt * e; p = V(p[0] + s * .0, top[1] * (1 - t), p[2] + .16 * sin(u * 22) * (.3 + t)); st.append(p)
            Q.append(st)
        b = len(k.P); loft(k, Q, 'branda', (1.02, .94, .78), True, False, False); k.ham(k.P[b] - k.N[b] * .03, -k.N[b], k.U[b], (k.I[b] - k.I[b].min())[:, ::-1], 'branda', (.8, .72, .6))
    sk = lambda x0, x1, y0, y1: kutuB(k, x0, x1, y0, y1, -D / 2, D / 2, 'cadir')
    for s in (-1, 1): [sk(*sorted((s * a, s * b)), c, d) for a, b, c, d in ((W / 2 - .25, W / 2 + .1, 0, 2.4), (W / 2 - 1.0, W / 2 - .2, 2.2, 4.4), (W / 2 - 2.8, W / 2 - .9, 4.2, 5.9), (W / 2 - 5.6, W / 2 - 2.6, 5.9, 7.2))]
    sk(-2.9, 2.9, 7.1, 7.6); [kutuB(k, a, b, 0, 5, -D / 2 - .05, -D / 2 + .15, 'cadir') for a, b in ((-7.6, -1.1), (1.1, 7.6))]; kutuB(k, -1.1, 1.1, 2.4, 6.5, -D / 2 - .05, -D / 2 + .15, 'cadir')
    for x, z, w in ((-6.4, -6, .1), (-5.3, -6.3, -.1), (-6.2, -4.9, .3), (6.3, -6.2, 0), (6.4, -4.8, .2)): sandik(k, 1, .55, .7, (x, 0, z), w)
    sandik(k, .9, .5, .6, (-5.9, .57, -6.1), .2); kutuB(k, -7, -4.7, 0, 1, -6.7, -4.5, 'tahta'); kutuB(k, 5.7, 7, 0, .6, -6.7, -4.3, 'tahta')
    with k.it(5.2, 0, 1.5, pi / 2): masa(k)
    kutuB(k, 4.7, 5.7, 0, .82, .45, 2.55, 'tahta'); k.boru([(0, H - .5, -1), (0, H - 1.6, -1)], .008, 'demir', .6, 4); fener(k, (0, H - 2.1, -1), 1.5, 0, True, 8); k.G += [[-3, 0, -5], [3.5, 0, -6], [-5, 0, 2], [5, 0, 4], [0, 0, 0]]
def ucak(k, kirik=0):
    """1915 çift kanatlı keşif uçağı: 7,6 m boy, 11 m açıklık; burun +z. kirik 1: gövde+tek kanat, kuyruk yukarıda"""
    T = TEN; A = (1.0, .48, .3); d = k.d; kz = lambda x0, x1, y, z, w, ters=1, dh=.03, uc=True: None
    def kanat(x0, x1, y, z, c, dy=.0, yirt=0):
        n = 9 if d == 0 else 5 if d == 1 else 3; G = []; prf = [(0, .0), (.04, .055), (.2, .085), (.5, .07), (1, .0), (.5, .012), (.2, .0)] if d < 2 else [(0, 0), (.25, .08), (1, 0), (.3, .0)]
        for i in range(n): t = i / (n - 1); x = x0 + (x1 - x0) * t; e = abs(t) if x1 * 1 > x0 else 0; g = c * (1 if t < .9 else sqrt(max(.06, 1 - ((t - .9) / .1) ** 2 * .75))); G.append([(x, y + dy * t + h * (g / c) * c * .62, z + c / 2 - (c - g) * .35 - u * g) for u, h in prf])
        loft(k, G, 'branda', T, True, True, True)
        if d == 0: [k.boru([(x0 + (x1 - x0) * t, y + dy * t + c * .62 * h + .004, z + c / 2 - u * c) for u, h in ((.03, .05), (.2, .088), (.5, .073), (.97, .005))], .006, 'branda', .8, 3, False) for t in np.linspace(.06, .9, 11)]
    def govdeB():
        S = [(1.62, .40, .56, .98), (1.0, .43, .48, 1.16), (.2, .44, .46, 1.2), (-.8, .42, .46, 1.18), (-1.9, .33, .52, 1.06), (-3.4, .2, .66, .98), (-5.0, .05, .82, .96)]; S = S if d < 2 else S[::2]; loft(k, [[(-w, a, z), (w, a, z), (w, b - .12, z), (w * .72, b, z), (-w * .72, b, z), (-w, b - .12, z)] for z, w, a, b in S], 'branda', T, False)
        loft(k, [[(x * w, a + (b - a) * y, z) for x, y in ((-1, .1), (-.85, 0), (.85, 0), (1, .1), (1, .8), (.7, 1), (-.7, 1), (-1, .8))] for z, w, a, b in ((1.55, .43, .5, 1.13), (2.3, .42, .52, 1.08), (2.55, .34, .58, .98))], 'demir', (1.35, 1.35, 1.38), False, olc=5)
        for z, r in ((.35, .3), (-.75, .3)): # kokpitler
            k.torna([(r * .8, 0), (r, .05), (r * 1.02, .1), (r * .9, .1), (r * .8, -.02), (0, -.03)], 'kabuk', (.5, .32, .24), 14, (0, 1.12, z)); (k.kutu((0, 1.33, z + .34), (.42, .2, .02), 'demir', (1.5, 1.6, 1.7), rot(0, -.5)) if d < 2 else None)
        for s in (-1, 1): k.resim('isaret', V(s * .385, .56, -1.75 + s * .27), V(0, 0, -s), V(-s * .0, 1, 0), .54, .44, 1, 1, None, False) if 0 else k.resim('isaret', V(s * .44, .58, -1.05 + s * .25), V(0, 0, -s), V(0, 1, 0), .5, .46, 1, 1, lambda x, y, s=s: (-s * .07 * (x if s > 0 else 1 - x), 0, 0), False)
        if d == 0: [k.boru([(x, .98, 1.62 + i * .17), (x, 1.24, 1.62 + i * .17)], .055, 'demir', (.5, .5, .5), 7) for i in range(4) for x in (-.1, .1)]; [k.boru([(s * .15, 1.15, 1.65), (s * .24, 1.2, 1.6), (s * .5, .85, 1.3), (s * .52, .8, .5)], .03, 'pas', .8, 6) for s in (-1, 1)]
    def pervane(a): 
        with k.it(0, .84, 2.72, 0, 0, a):
            for s in (1, -1): loft(k, [[(s * x, w * q + o * .0, z * .5 + q * t * w) for q, z in ((-1, -.02), (0, .03), (1, .02), (0, -.03))] for x, w, t, o in ((.05, .06, 0, 0), (.3, .07, .5, 0), (.75, .115, .32, 0), (1.15, .1, .2, 0), (1.32, .03, .1, 0))], 'kalas', A, True)
            k.torna([(0, -.09), (.12, -.08), (.12, .06), (.06, .1), (0, .12)], 'demir', .8, 12, (0, 0, 0), rot(0, pi / 2)); 
    YU, YA = 2.18, .5; Zu, Za = .75, .45
    sol = (-1, 1) if not kirik else (1,) if kirik == 1 else (-1,)
    with k.it(0, .72, 0, 0, 0 if kirik else -.1 * 0):
        govdeB()
        for s in sol: kanat(s * .05, s * 5.5, YU, Zu, 1.45, .12); kanat(s * .38, s * 4.9, YA, Za, 1.35, .16)
        if not kirik or 1:
            for s in sol:
                for x in (1.9, 4.1):
                    for z in (.5, -.45): k.kalas((s * x, YA + .05 + .03 * x, Za + z), (s * x, YU + .03 + .02 * x, Zu + z), .05, .1, 'kalas', A)
                    if d < 2: k.boru([(s * x, YA + .1, Za + .4), (s * (x - 2 if x < 3 else 1.9), YU, Zu + .4)], .007, 'demir', .5, 3, False); k.boru([(s * x, YU, Zu + .4), (s * (x - 1.5 if x < 3 else 1.9), YA + .1, Za + .4)], .007, 'demir', .5, 3, False); k.boru([(s * x, YA + .1, Za - .4), (s * x, YU, Zu + .4)], .006, 'demir', .5, 3, False)
            for s in (-1, 1): [k.kalas((s * .36, 1.1, z), (s * .6, YU + .02, z + .1), .045, .08, 'kalas', A) for z in (1.0, .1)]
        # kuyruk
        P = Polygon([(-1.5, -4.35), (-1.3, -5.25), (-.4, -5.5), (.4, -5.5), (1.3, -5.25), (1.5, -4.35), (.9, -3.95), (-.9, -3.95)]); k.levha(P, (0, .95, 0), (1, 0, 0), (0, 0, 1), .045, 'branda', 'branda', 'branda', T, n_ters=True)
        F = Polygon([(-4.5, .95), (-4.75, 1.7), (-5.2, 1.92), (-5.65, 1.7), (-5.75, 1.1), (-5.5, .7), (-5.0, .8)]); k.levha(F, (0, 0, 0), (0, 0, 1), (0, 1, 0), .045, 'branda', 'branda', 'branda', T)
        for s in (-1, 1): k.resim('isaret', V(s * .03, 1.0, -5.1 + s * .24), V(0, 0, -s), V(0, 1, 0), .48, .48, 1, 1, None, False)
        k.kalas((0, .82, -4.7), (0, .35, -5.1), .05, .06, 'kalas', A)
        pervane(.95 if not kirik else 2.2)
    # iniş takımı
    if kirik != 1:
        for s in (-1, 1): [k.kalas((s * .36, 1.28, z), (s * .72, .42, .95), .05, .07, 'kalas', A) for z in (1.35, .45)]; k.kalas((s * .36, 1.28, .5), (-s * .0, .42, .95), .02) if d < 2 else None
        k.boru([(-.98, .36, .95), (.98, .36, .95)], .03, 'demir', .8, 6)
        for s in (-1, 1):
            with k.it(s * .88, .36, .95): k.boru([(0, sin(a) * .315, cos(a) * .315) for a in np.linspace(0, 2 * pi, 19 if d == 0 else 11)[:-1]], .05, 'demir', (.34, .32, .32), 7, kapali=True); [k.boru([(0, 0, 0), (0, sin(a) * .29, cos(a) * .29)], .007, 'demir', .9, 3, False) for a in np.linspace(0, 2 * pi, 15)[:-1]] if d == 0 else k.torna([(0, 0), (.29, .0)], 'demir', .5, 8, (0, 0, 0), rot(0, 0, pi / 2)); k.torna([(0, -.07), (.05, -.07), (.05, .07), (0, .07)], 'demir', .8, 8, (0, 0, 0), rot(0, 0, pi / 2))
def enkaz1(k):
    """burnu toprağa gömülü uçak"""
    with k.it(0, 1.0, 0, .1, .62, .12): ucak(k, 2)
    with k.it(3.0, .12, 1.4, .9, .0, .08): loft(k, [[(x, y, z) for z, y in ((.7, 0), (.3, .1), (-.7, .0), (.2, -.02))] for x in (-2.2, 0, 2.3)], 'branda', (.9, .8, .66))
    for i in range(10 if k.d == 0 else 4): a = k.r.random() * 6.3; x, z = k.j(3.4), k.j(2.8); k.kalas((x, .06, z), (x + cos(a) * 1.1, .1 + k.r.random() * .4, z + sin(a) * 1.1), .05, .09, 'kalas', (1, .5, .32))
    teker(k, (-2.2, .1, 1.6), .36, 0, 10, 0, 1.4)
def enkaz2(k):
    """ağaçların arasına düşmüş gövde: sırtüstü, kanadı kopuk, yanmış"""
    k.ton = (.52, .47, .43)
    with k.it(0, 1.5, 0, 0, -.1, pi - .25): ucak(k, 1)
    with k.it(-3.2, .2, -1.5, -.7, 0, .1): loft(k, [[(x, y, z) for z, y in ((.7, 0), (.3, .1), (-.7, .0), (.2, -.02))] for x in (-2.4, 0, 2.5)], 'branda', .8); k.boru([(-2.4, .05, .3), (2.5, .05, .3)], .035, 'kalas', .6, 5)
    k.ton = (1, 1, 1); [k.kalas((x, .05, z), (x + a, .3, z + b), .05, .09, 'kalas', .4) for x, z, a, b in ((2, 1, .9, .5), (-1.5, 2.2, 1, -.4), (1.2, -2.6, -.9, .3), (2.6, -1, .4, 1.1))]
def kule(k):
    """9,5 m ahşap gözetleme kulesi: iki kollu kullanılır merdiven, saz çatı, bayrak"""
    H = 6.5; R = (.84, .74, .62); Pk = [(s, t) for s in (-1, 1) for t in (-1, 1)]; e = lambda y: 2.75 - .12 * y / H
    for s, t in Pk: k.kalas((s * e(0), -.5, t * e(0)), (s * 2.55, H + 2.4, t * 2.55), .26, .26, renk=R); kutuB(k, s * 2.65 - .15, s * 2.65 + .15, 0, H + 2.3, t * 2.65 - .15, t * 2.65 + .15, 'tahta')
    for y in (.5, 3.25, H - .2):
        for s in (-1, 1): k.kalas((-e(y) - .2, y, s * e(y)), (e(y) + .2, y, s * e(y)), .16, .2, renk=R) if not (y < 3 and s > 0) else None; k.kalas((s * e(y), y, -e(y) - .2), (s * e(y), y, e(y) + .2), .16, .2, renk=R)
    if k.d < 2:
        for y0, y1 in ((.6, 3.15), (3.35, H - .3)):
            for s in (-1, 1):
                if not (s > 0 and y0 < 1): k.kalas((-2.6, y0, s * 2.7), (2.6, y1, s * 2.65), .11, .14, renk=R); k.kalas((2.6, y0, s * 2.74), (-2.6, y1, s * 2.69), .11, .14, renk=R)
                k.kalas((s * 2.7, y0, -2.6), (s * 2.65, y1, 2.6), .11, .14, renk=R); k.kalas((s * 2.74, y0, 2.6), (s * 2.69, y1, -2.6), .11, .14, renk=R)
    merdivenIc(k, -2.35, -1.25, 2.5, -1.7, 0, 3.25); merdivenIc(k, 1.25, 2.35, -1.7, 2.3, 3.25, H); k.levha(box(-2.5, -2.75, 2.5, -1.7), (0, 3.22, 0), (1, 0, 0), (0, 0, 1), .07, 'tahta', 'tahta', 'kalas', .9, n_ters=True); kat(k, -2.5, 2.5, -2.75, -1.68, 3.25)
    D = box(-3, -3, 3, 3).difference(box(1.15, -1.1, 2.45, 2.3)); k.levha(D, (0, H - .035, 0), (1, 0, 0), (0, 0, 1), .07, 'tahta', 'tahta', 'kalas', .9, 1.5, n_ters=True); [kat(k, a, b, c, d, H) for a, b, c, d in izgaraB(D, .25)]; [kutuB(k, a, b, H - .25, H - .07, c, d, 'tahta') for a, b, c, d in izgaraB(D, .25)]
    for s in (-1, 1):
        for a, b in (((-2.95, s * 2.95), (2.95, s * 2.95)), ((s * 2.95, -2.95), (s * 2.95, 2.95))): 
            for y in (.5, 1.0): k.kalas((a[0], H + y, a[1]), (b[0], H + y, b[1]), .09, .07, renk=R)
            if k.d == 0: [k.kutu(((a[0] + (b[0] - a[0]) * i / 9 + (.33 if b[0] != a[0] else 0)), H + .42, (a[1] + (b[1] - a[1]) * i / 9 + (.33 if b[1] != a[1] else 0))), (.6 if b[0] != a[0] else .03, .78, .6 if b[1] != a[1] else .03), 'tahta', k.tonla(.12)) for i in range(9)]
            else: k.kutu(((a[0] + b[0]) / 2, H + .42, (a[1] + b[1]) / 2), (abs(b[0] - a[0]) + .04, .8, abs(b[1] - a[1]) + .04), 'tahta')
        kutuB(k, -3, 3, H, H + 1.05, s * 2.95 - .07, s * 2.95 + .07, 'tahta'); kutuB(k, s * 2.95 - .07, s * 2.95 + .07, H, H + 1.05, -3, 3, 'tahta')
    for s in (-1, 1): k.kalas((-3.1, H + 2.35, s * 2.55), (3.1, H + 2.35, s * 2.55), .15, renk=R); k.kalas((s * 2.55, H + 2.35, -3.1), (s * 2.55, H + 2.35, 3.1), .15, renk=R)
    # saz çatı: kat kat
    for i in range(4 if k.d == 0 else 1): a, b = 3.75 - i * .95 if k.d == 0 else 3.75, (2.55 - i * .95 if i < 3 else .05) if k.d == 0 else .05; y = H + 2.2 + i * .42; y1 = y + .62 if k.d == 0 else H + 4.1; r_ = [(-1, -1), (0, -1.02), (1, -1), (1.02, 0), (1, 1), (0, 1.02), (-1, 1), (-1.02, 0)]; loft(k, [[(x * a, y - .12, z * a) for x, z in r_], [(x * a, y + .06, z * a) for x, z in r_], [(x * b, y1, z * b) for x, z in r_]], 'saz', k.tonla(.08), False)
    k.boru([(-3.25, 0, 3.25), (-3.2, H + 5.2, 3.2)], [.08, .05], 'kalas', .9, 7); bayrak(k, (-3.2, H + 5.1, 3.2), 2.6); fener(k, (-2.2, H + 1.5, -2.2), 1, 0, True, 5); k.kalas((-2.5, H + 2.05, -2.2), (-2.1, H + 2.05, -2.2), .05); sandik(k, .8, .4, .5, (-2, H, 1.6), .1); k.G += [[-1, H + .02, 1], [0, H + .02, -1.6], [-1.6, H + .02, 2.2], [1, .05, 1]]
def cadir(k, W=5.2, D=6.4, H=2.9):
    """tünel çadır: önü açık, içine girilir; ağız +z"""
    n = 12 if k.d == 0 else 6; A = np.linspace(0, pi, n + 1); m = 9 if k.d == 0 else 3; f = lambda a, z: V(-cos(a) * W / 2, H * max(0, sin(a)) ** .8 - (.07 * abs(sin(z * 2.9)) if k.d == 0 and sin(a) > .1 else 0), z); G = [[f(a, -D / 2 + D * j / m) for a in A] for j in range(m + 1)]; b = len(k.P); loft(k, G, 'branda', (.9, .84, .68), True, False, False); k.ham(k.P[b] - k.N[b] * .03, -k.N[b], k.U[b], (k.I[b] - k.I[b].min())[:, ::-1], 'branda', (.6, .55, .45))
    Y = Polygon([tuple(f(a, 0)[:2]) for a in A]); k.levha(Y, (0, 0, -D / 2 + .03), (1, 0, 0), (0, 1, 0), .04, 'branda', 'branda', None, (.8, .74, .6)); k.levha(Y.difference(Polygon([(-1.1, -1), (-.9, 1.9), (0, 2.5), (.9, 1.9), (1.1, -1)])), (0, 0, D / 2 - .03), (1, 0, 0), (0, 1, 0), .04, 'branda', 'branda', 'branda', (.95, .88, .72))
    for z in (-D / 2 + .1, 0, D / 2 - .1): P = [f(a, z) * .97 + V(0, 0, z * .03) for a in A]; k.boru(P, .035, 'kalas', .9, 5)
    for s in (-1, 1): [k.halat([(s * W * .46, 1.3, z), (s * (W / 2 + 1.1), .05, z + .1)], .012) for z in (-2, 0, 2)] if k.d == 0 else None; kutuB(k, *sorted((s * (W / 2 - .15), s * (W / 2 + .05))), 0, 1.5, -D / 2, D / 2, 'cadir'); kutuB(k, *sorted((s * 1.1, s * W / 2)), 0, 1.9, D / 2 - .08, D / 2, 'cadir'); kutuB(k, *sorted((s * 1.5, s * (W / 2 - .1))), 1.5, 2.5, -D / 2, D / 2, 'cadir')
    kutuB(k, -1.6, 1.6, 2.6, 2.95, -D / 2, D / 2, 'cadir'); kutuB(k, -W / 2, W / 2, 0, 2.4, -D / 2, -D / 2 + .08, 'cadir')
    for s in (-1, 1): z = -1; [k.kalas((s * 1.7 + x, 0, z + t), (s * 1.7 + x, .42, z + t), .06) for x in (-.35, .35) for t in (-.9, .9)]; k.kutu((s * 1.7, .42, z), (.8, .05, 1.95), 'cuval', .9); k.torba((s * 1.7, .44, z - .75), pi / 2, .5, .3, .12); kutuB(k, s * 1.7 - .4, s * 1.7 + .4, 0, .46, z - 1, z + 1, 'tahta')
    sandik(k, .8, .45, .5, (0, 0, -2.6), .05); fener(k, (0, .47, -2.6), 1, 0, False, 5); k.G += [[0, 0, -1.4], [1.2, 0, 1.6], [-1.2, 0, 1.4]]
MODEL = {'Hangar': dict(f=hangar, uz=760), 'Ucak': M(ucak, [(-.45, .45, .5, 1.95, -3.6, 2.6, 'metal'), (-.9, .9, 0, 1.2, .5, 1.4, 'metal'), (-4.9, 4.9, 1.2, 1.35, -.2, 1.1, 'cadir'), (-5.5, 5.5, 2.88, 3.05, 0, 1.5, 'cadir')], [(2, 0, 3)], uz=420), 'UcakEnkaz': M(enkaz1, [(-.75, 1.05, 0, 2.2, .25, 2.5, 'metal'), (-.75, .55, 0, 1.9, 2.5, 3.9, 'metal'), (-5.2, -.75, .9, 1.6, .4, 2.1, 'cadir'), (2.3, 3.9, 0, .6, -.6, .9, 'cadir')], [(1.6, 0, -1)], uz=420), 'UcakEnkaz2': M(enkaz2, [(-1.15, .2, 0, 1.1, .8, 3.2, 'metal'), (-3.4, -1, 0, .9, -1.5, 1.2, 'metal'), (-5.1, -3.4, .7, 1.7, -.1, 1.2, 'cadir')], [(2, 0, 0)], uz=420), 'Kule': dict(f=kule, uz=760), 'Cadir': dict(f=cadir, uz=360)}
