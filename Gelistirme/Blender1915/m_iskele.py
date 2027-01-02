"""4 Ateş İskelesi: rıhtım, taş ambar, vinç, baba, sandal, tahta iskele, deniz feneri, zırhlı, batık."""
from yapi_lib import *; from m_ortak import M, sandik, fici, fener, halatKangal, bayrak, direk
SV = (.84, .92, 1.0)
def rihtim(k, kenar=True):
    """12 × 11 m ıslak taş döşeme; kenar: +z yüzü denize"""
    k.levha(box(-6, -5.5, 6, 5.5), (0, -.02, 0), (1, 0, 0), (0, 0, 1), .08, 'doseme', None, None, (.42, .44, .50), 1.5, n_ters=True); k.U[-1] = k.U[-1] * .416 # iri kapak taşı: 1,25 × 0,62 m
    if not kenar: return
    for i in range(12 if k.d == 0 else 6 if k.d == 1 else 1): n = 12 if k.d == 0 else 6 if k.d == 1 else 1; g = 12 / n; k.kutu((-6 + g * (i + .5), -.06 + k.j(.012), 5.35), (g - .03, .32, 1.1), 'blok', tuple(np.array(k.tonla(.1)) * (.7, .71, .74)), None, .05, 0, .015)
    k.levha(box(-6, -4, 6, -.1), (0, 0, 5.6), (1, 0, 0), (0, 1, 0), .1, 'blok', None, None, (.62, .6, .56), 1.5)
def ambar(k, D=10.5, yuk=False):
    """kemerli taş ambar: 11 m cephe (+z), açık çatı delikleri, içi fenerli"""
    w = 11; h = 4.6 if not yuk else 7.4; k.levha(box(-w / 2, -D / 2, w / 2, D / 2), (0, -.13, 0), (1, 0, 0), (0, 0, 1), .5, 'doseme', None, None, .8, 1.5, n_ters=True); kat(k, -w / 2, w / 2, -D / 2, D / 2, .12); x, z = w / 2 - .25, D / 2 - .25
    KA = (2.9, 7.6, .12, 4.0, 'k') if not yuk else (3.6, 7.0, .12, 3.9, 'k'); g = lambda p: [[(a, b) for a, b in q] for q in p]
    ak = [KA] + ([(4.7, 5.8, 5.1, 6.6)] if yuk else []); o, u, W = duvar(k, (-x - .25, z), (x + .25, z), 0, h, ak, g([[(9.2, h + .1), (9.6, h - 1.0), (11.2, h - 1.5), (11.2, h + .1)]]) if not yuk else None, .5, 'blok', 'siva', dok=.42, ic='moloz', tohum=3, renk=SV); sove(k, o, u, KA, .5)
    o2, u2, _ = duvar(k, (x + .25, -z), (-x - .25, -z), 0, h, [(2, 3.2, .12, 2.3), (6.6, 7.7, 1.6, 2.9)], None, .5, 'moloz', None, ic='moloz', tohum=5, renk=SV); sove(k, o2, u2, (2, 3.2, .12, 2.3), .5)
    hc = 2.5; [kose(k, a * (w / 2 - .22), b * (D / 2 - .22), .05, h - .05, .5, None, .06) for a in (-1, 1) for b in (-1, 1)]
    for s in (-1, 1):
        a, b = ((x, z + .25), (x, -z - .25)) if s > 0 else ((-x, -z - .25), (-x, z + .25)); duvar(k, a, b, 0, h, [(D / 2 - 1.2, D / 2 + 1.2, .12, 3.1, 'k')], None, .5, 'blok', 'siva', dok=.5, ic='moloz', tohum=7 + s, renk=SV)
        P = Polygon([(-D / 2, h), (D / 2, h), (0, h + hc)]); P = P.difference(Polygon(puruzlu([(-.3, h + hc + 1), (.2, h + 1.2), (2.2, h + .5), (4, h + 3), (-.3, h + hc + 1)], .2, .4, 4)).buffer(0)) if (s > 0 and not yuk) else P; k.levha(P, (s * x, 0, 0), (0, 0, -s), (0, 1, 0), .5, 'blok', 'moloz', 'moloz', SV, 1.5)
    L = sqrt((D / 2 + .5) ** 2 + (hc * (D / 2 + .5) / (D / 2)) ** 2); e = hc / (D / 2); dl = unary_union([leke(3.0, 2.6, 1.7, 1.3, 3), leke(8.2, 3.6, 1.5, 1.2, 4), leke(6, .9, 1, .6, 5)]); dl2 = unary_union([leke(5, 2.4, 1.6, 1.4, 6), leke(9.6, 1.5, 1.2, 1, 7)])
    k.kiremit(V(-w / 2 - .25, h - .5 * e, D / 2 + .5), (1, 0, 0), birim(V(0, e, -1)), w + .5, L, lambda a, b: dl.contains(Point(a, b))); k.kiremit(V(w / 2 + .25, h - .5 * e, -D / 2 - .5), (-1, 0, 0), birim(V(0, e, 1)), w + .5, L, lambda a, b: dl2.contains(Point(a, b)))
    k.kalas((-w / 2, h + hc - .22, 0), (w / 2, h + hc - .22, 0), .2, .24)
    for X in (-3.6, 0, 3.6): k.kalas((X, h - .05, -D / 2 + .3), (X, h - .05, D / 2 - .3), .2, .24); k.kalas((X, h, 0), (X, h + hc - .3, 0), .16); [k.kalas((X, h, t * D * .27), (X, h + hc * .44, t * D * .25), .1) for t in (-1, 1)] if k.d < 2 else None; [k.kalas((X, 0.1, t), (X, h - .1, t), .22) for t in ((-.1,) if not yuk else (-.1,))]; kutuB(k, X - .12, X + .12, 0, h, -.22, .02, 'tahta')
    k.kalas((-1.9, 3.0, z + .2), (-1.9, 3.0, z - .9), .08) if not yuk else None
    fener(k, (-.9, 2.75, 1.6), 1.5, 0, True, 8); fener(k, (3.2, 2.6, -2.6), 1.4, 0, True, 7); k.boru([(-.9, 3.42, 1.6), (-.9, h, 1.6)], .008, 'demir', .6, 4); k.boru([(3.2, 3.2, -2.6), (3.2, h, -2.6)], .008, 'demir', .6, 4)
    for X, Y, Z, W_ in ((-4.2, .12, -3.4, 0), (-3.1, .12, -3.5, .1), (-3.7, .65, -3.4, -.1), (-4.3, .12, -2.3, .2), (3.9, .12, -4, 0), (4.2, .12, -3.1, .2), (4.0, .65, -3.6, .1)): sandik(k, 1, .52, .7, (X, Y, Z), W_)
    kutuB(k, -4.8, -2.6, 0, 1.15, -4, -1.9, 'tahta'); kutuB(k, 3.3, 4.8, 0, 1.15, -4.5, -2.6, 'tahta'); [fici(k, c=(X, .12, Z)) for X, Z in ((4.3, 3.4), (3.6, 3.9), (-4.4, 3.6))]; kutuB(k, 3.3, 4.65, 0, 1, 3.1, 4.2, 'tahta'); k.G += [[-2, .14, -2.6], [1.5, .14, -3.5], [2, .14, 2], [-3, .14, 2.6]]
def vinc(k):
    """tahta iskele vinci: taş kaide, makas ayaklar, 6 m kol; kol +x"""
    R = (.8, .72, .62)
    for a, c, y in ((3.3, 2.7, 0), (2.9, 2.3, .55)):
        for i in range(4 if k.d == 0 else 1): n = 4 if k.d == 0 else 1; g = a / n; k.kutu((-a / 2 + g * (i + .5), y + .275, 0), (g - .012, .54, c), 'blok', tuple(np.array(k.tonla(.1)) * .85), None, .04, 0, .01)
    for z in (-.72, .72): k.kalas((-1.05, 1.05, z), (.15, 7.0, z * .45), .3, .3, renk=R); k.kalas((1.1, 1.05, z), (.15, 6.2, z * .5), .26, .26, renk=R); k.kalas((-.72, 3.0, z * .86), (.9, 3.0, z * .84), .18, .2, renk=R)
    for y, q in ((2.2, .76), (4.4, .6), (6.3, .42)): k.kalas((-.75 + y * .14, y, -q - .15), (-.75 + y * .14, y, q + .15), .2, .22, renk=R)
    k.kalas((-.9, 6.95, 0), (6.6, 7.9, 0), .34, .36, renk=R); k.kalas((.3, 3.2, 0), (4.6, 7.55, 0), .24, .26, renk=R); k.kalas((.1, 1.1, 0), (.1, 7.0, 0), .34, .34, renk=R)
    for x, y in ((.1, 7.05), (4.5, 7.6), (6.3, 7.85)): k.kutu((x, y, 0), (.2, .48, .44), 'pas', .8, rot(0, 0, .12), .01)
    Rz = rot(0, pi / 2); k.torna([(0, -.05), (.2, -.05), (.17, 0), (.2, .05), (0, .05)], 'pas', .8, 16, (6.35, 7.45, 0), Rz); k.torna([(0, -.06), (.17, -.06), (.14, 0), (.17, .06), (0, .06)], 'pas', .8, 14, (6.35, 4.75, 0), Rz); k.kutu((6.35, 4.72, 0), (.16, .5, .18), 'kalas', R)
    for x in (-.14, 0, .14): k.halat([(6.35 + x, 7.45, 0), (6.35 + x * .8, 4.8, 0)], .022)
    k.halat([(6.35, 7.66, 0), (3, 7.5, .0), (.1, 7.3, .0), (-.9, 4, .12), (-.7, 1.7, .2)], .022); k.boru([(6.35, 4.5, 0), (6.35, 4.2, 0), (6.45, 4.02, 0), (6.4, 3.84, 0), (6.24, 3.84, 0), (6.18, 3.98, 0)], [.03, .035, .045, .045, .035, .012], 'pas', .7, 7)
    k.torna([(0, -.5), (.16, -.5), (.16, .5), (0, .5)], 'kalas', R, 12, (-.75, 1.7, 0), Rz); [k.torna([(0, t - .03), (.3, t - .03), (.3, t + .03), (0, t + .03)], 'pas', .8, 16, (-.75, 1.7, 0), Rz) for t in (-.5, .5)]; halatKangal(k, (1.8, 0, 1.9), .4)
def baba(k):
    """paslı demir baba, sarılı kalın halat (+z ucu sandala gider)"""
    k.torna([(0, 0), (.42, 0), (.42, .06), (.3, .09), (.25, .14), (.235, .52), (.27, .6), (.38, .66), (.41, .74), (.38, .82), (.2, .88), (0, .89)], 'pas', (1, .8, .7), 22); Y = [(cos(a) * (.285 + .0 * i), .2 + .018 * i * .55, sin(a) * .285) for i in range(40) for a in [i * pi / 7]]; k.halat(Y, .035); k.halat([(Y[-1][0], Y[-1][1], Y[-1][2]), (.3, .3, .55), (.55, .1, 1.1), (.9, -.5, 1.9), (1.3, -1.2, 2.7), (1.6, -1.55, 3.4)], .032); halatKangal(k, (-.75, 0, .1), .42)
def kabuk(k, sec, ic=True, kat_='tahta', renk=(1, 1, 1), kalin=.035, serit=None):
    """tekne gövdesi: sec = [(x, [(z, y)…])…] yarım kesitler; iki yana yansıtılır"""
    m = len(sec); q = len(sec[0][1])
    for s in (-1, 1):
        G = np.array([[(x, y, z * s) for z, y in p] for x, p in sec]); 
        for iz in ((0, 1) if ic else (0,)):
            P = G.copy(); P[..., 2] -= s * iz * kalin; T = []
            for i in range(m - 1):
                for j in range(q - 1): a = i * q + j; T += [(a, a + 1, a + q + 1), (a, a + q + 1, a + q)]
            T = np.array(T); X = P.reshape(-1, 3); n = np.cross(X[T[:, 1]] - X[T[:, 0]], X[T[:, 2]] - X[T[:, 0]]); N = np.zeros_like(X); [np.add.at(N, T[:, c], n) for c in range(3)]; yon = 1 if (N[:, 2] * s).sum() > 0 else -1; yon *= -1 if iz else 1; o = OLC[kat_]; U = np.column_stack([X[:, 1] * 1.3, X[:, 0]]) / o; C = np.tile(np.array(renk, float), (len(X), 1))
            if serit and not iz: C[np.tile(np.arange(q), m) == serit[0]] = serit[1]
            T = T if yon > 0 else T[:, ::-1]; b = len(k.C); k.ham(X, N * yon, U, T, kat_, 1); k.C[b] = C * (1 if not iz else .8)
def sandal(k, L=4.6, B=.8, h=.62):
    """kürekli ahşap sandal; baş −x; su hattı y = 0"""
    n = 13 if k.d == 0 else 7 if k.d == 1 else 5; sec = []
    for i in range(n): t = i / (n - 1); b = B * (sin(pi * min(1, t * .8 + .0)) ** .55 if t < .62 else cos((t - .62) * 1.35) ** .7 * .98); b = max(.02, b); y = h * (1 + .42 * (2 * t - 1) ** 2 * (1.3 if t < .5 else .55)); kd = -.28 + .45 * max(0, 1 - t * 5) ** 2; sec.append((-L / 2 + L * t, [(0.0, kd), (b * .5, kd + .05), (b * .84, kd + .25), (b * .95, y - .22), (b * .985, y - .12), (b, y)]))
    kabuk(k, sec, True, 'tahta', (1.25, 1.22, 1.15), serit=(4, (.9, .22, .16)))
    for s in (-1, 1): k.boru([(x, p[-1][1] + .01, p[-1][0] * s) for x, p in sec], .032, 'kalas', (.7, .58, .46), 6)
    k.kalas((-L / 2 - .02, -.1, 0), (-L / 2 - .06, h * 1.72, 0), .09, .1); k.kutu((L / 2 - .02, h * .5, 0), (.05, h * 1.2, sec[-1][1][-1][0] * 1.9), 'tahta', (1, .95, .88)); k.kalas((L / 2 + .03, -.1, 0), (L / 2 + .03, h * 1.45, 0), .09)
    for t in (.3, .56, .82): i = min(n - 1, int(t * (n - 1) + .5)); k.kutu((-L / 2 + L * t, .36, 0), (.24, .035, sec[i][1][-2][0] * 1.92), 'kalas', (.95, .85, .72))
    if k.d == 0:
        for x, p in sec[1:-1]: k.boru([(x, p[j][1] + .02, p[j][0] * s * .94) for s in (1,) for j in range(5, -1, -1)] + [(x, p[j][1] + .02, -p[j][0] * .94) for j in range(1, 6)], .018, 'kalas', .8, 4)
    k.levha(box(-L * .36, -.34, L * .4, .34), (0, -.12, 0), (1, 0, 0), (0, 0, 1), .03, 'tahta', None, None, .7, n_ters=True)
    for s in (-.12, .14): k.boru([(-1.0, .42, s), (1.15, .46, s * 1.3)], .026, 'kalas', (1.25, 1, .72), 6); k.kutu((1.4, .465, s * 1.36), (.6, .02, .13), 'kalas', (1.25, 1, .72))
def tahtaIskele(k, L=12, w=4):
    """kazıklı tahta iskele; döşeme y = 0, x boyunca"""
    n = int(L / .3) if k.d == 0 else int(L / .9) if k.d == 1 else 3
    for i in range(n):
        g = L / n
        if k.r.random() < .03 and k.d == 0: continue
        k.kutu((-L / 2 + g * (i + .5), -.04 + k.j(.008), k.j(.05)), (g - .018, .08, w), 'kalas', tuple(np.array(k.tonla(.16)) * (.72, .7, .7)), None, .01, 2)
    for z in (-w / 2 + .3, 0, w / 2 - .3): k.kalas((-L / 2, -.2, z), (L / 2, -.2, z), .2, .24, renk=(.6, .56, .54))
    for i in range(4):
        x = -L / 2 + L * (i + .5) / 4; k.kalas((x, -.42, -w / 2 - .1), (x, -.42, w / 2 + .1), .22, .24, renk=(.6, .56, .54))
        for s in (-1, 1): hh = .95 + k.j(.15); z = s * (w / 2 + .12); k.boru([(x + k.j(.05), -6.5, z + k.j(.1)), (x, -1, z), (x, hh, z)], [.17, .17, .15], 'kabuk', (.62, .56, .52), 9); k.torna([(.16, hh - .12), (.175, hh - .1), (.175, hh - .04), (.16, hh - .02)], 'pas', .8, 9, (x, 0, z)) if k.d == 0 else None; kutuB(k, x - .15, x + .15, -3, hh, z - .15, z + .15, 'tahta')
        if k.d < 2: k.kalas((x, -2.6, -w / 2), (x, -.5, w / 2), .1, .14, renk=.6)
    if k.d == 0: [k.halat([(-L / 2 + L * (i + .5) / 4, .72, s * (w / 2 + .12)), (-L / 2 + L * (i + 1) / 4, .42, s * (w / 2 + .12)), (-L / 2 + L * (i + 1.5) / 4, .72, s * (w / 2 + .12))], .025) for i in range(3) for s in (-1, 1) if k.r.random() < .6]
    kat(k, -L / 2, L / 2, -w / 2, w / 2, 0); kutuB(k, -L / 2, L / 2, -.3, -.04, -w / 2, w / 2, 'tahta')
def deniFener(k):
    """11 m taş deniz feneri; kapıdan girilir, dönen merdivenle balkona çıkılmaz (merdiven dışarıda)"""
    k.torna([(4.6, -2.5), (4.3, .0), (0, .05)], 'doseme', .85, 30); prof = [(2.3, 0), (2.3, .5), (2.1, .6), (1.72, 6.6), (1.95, 6.9), (2.35, 7.1), (2.35, 7.3), (0, 7.3)]; k.torna(prof, 'blok', (1.06, 1.03, .98), 30)
    for y in (2.6, 4.7): k.kutu((0, y, 2.0 - y * .055), (.5, .9, .24), 'demir', .15, None, .0, 1); k.kutu((0, y - .52, 2.06 - y * .055), (.8, .14, .3), 'blok', 1)
    k.kutu((0, 1.25, 2.14), (1.0, 2.1, .16), 'tahta', (.55, .42, .34), rot(0, -.06), .01, 1); k.torna([(1.06, 7.3), (1.1, 7.34), (1.1, 7.5), (1.0, 7.55)], 'demir', .7, 16)
    for i in range(16 if k.d == 0 else 8): a = i / (16 if k.d == 0 else 8) * 2 * pi; k.boru([(cos(a) * 2.2, 7.3, sin(a) * 2.2), (cos(a) * 2.2, 8.2, sin(a) * 2.2)], .022, 'demir', .8, 5)
    for y in (7.75, 8.2): k.boru([(cos(a) * 2.2, y, sin(a) * 2.2) for a in [i * pi / 10 for i in range(20)]], .025, 'demir', .8, 5, kapali=True)
    b = len(k.P); k.torna([(.55, 7.55), (.62, 7.8), (.62, 8.5), (.5, 8.75)], 'atlas', (1.5, 1.35, 1.05), 14); a = ATL['isik']; k.U[b][:] = ((a[0] + a[2]) / 2, (a[1] + a[3]) / 2); k.C[b][:] = 1.6
    for i in range(8): a = i * pi / 4 + .2; k.boru([(cos(a) * 1.02, 7.5, sin(a) * 1.02), (cos(a) * 1.02, 9.0, sin(a) * 1.02)], .035, 'demir', .7, 5)
    k.torna([(1.28, 8.96), (1.3, 9.04), (.9, 9.5), (.3, 9.85), (.16, 9.95), (.16, 10.1), (0, 10.15)], 'pas', (.9, .6, .5), 20); k.fener.append((0, 8.1, 0, 7)); k.boru([(0, 10.1, 0), (0, 12.6, 0)], .035, 'demir', .8, 6); bayrak(k, (0, 12.5, 0), 1.7)
    [kutuB(k, -q, q, -2, 7.3, -t, t) for q, t in ((2.15, .9), (1.55, 1.55), (.9, 2.15))]; [k.tas((cos(a) * 5, -.5, sin(a) * 5), (2, 1.5, 1.7)) for a in np.linspace(0, 6, 11)]
def zirhli(k, L=118, kule=True):
    """1915 zırhlısı: baş +x; su hattı y = 0"""
    c = (.52, .55, .6); B = 11.2; n = 25 if k.d == 0 else 13 if k.d == 1 else 9; sec = []
    for i in range(n): t = i / (n - 1); b = B * min(1, (sin(pi * min(.5, t * 1.5 + .06))) ** .6) * (1 if t < .62 else max(.012, cos((t - .62) / .38 * pi / 2) ** .62)); y = 6.2 + 2.6 * max(0, t - .6) ** 1.2 * 2 + .8 * max(0, .2 - t) * 3; x = -L / 2 + L * t; sec.append((x + (1.8 if t > .97 else 0) * 0, [(b * .9, -2.5), (b * .98, 0), (b, 2.2), (b * .985, 4.2), (b * .97, y)]))
    kabuk(k, sec, False, 'demir', c); Pp = Polygon([(x, p[-1][0]) for x, p in sec] + [(x, -p[-1][0]) for x, p in sec[::-1]]); k.levha(Pp.buffer(0), (0, 6.35, 0), (1, 0, 0), (0, 0, 1), .1, 'tahta', None, None, (.7, .66, .6), 6, n_ters=True)
    for s in (-1, 1): k.boru([(x, p[-1][1] + .0, p[-1][0] * s) for x, p in sec], .14, 'demir', c, 4); k.kalas((-L * .34, .6, s * B * 1.0), (L * .26, .6, s * B * 1.0), .7, 1.6, 'demir', (.4, .25, .22), 0)
    bl = lambda x0, x1, y0, y1, z, t=1: k.kutu(((x0 + x1) / 2, (y0 + y1) / 2, 0), (x1 - x0, y1 - y0, z * 2), 'demir', tuple(np.array(c) * t), None, .15)
    bl(-32, 30, 6.3, 9.2, 8.6, 1.05); bl(-24, 22, 9.2, 11.4, 6.4, .98); bl(20, 31, 9.2, 14, 4.6, 1.08); bl(22, 28, 14, 17, 3.2, 1); bl(21, 29.5, 16.8, 17.2, 5.6, .8); bl(-35, -28, 9.2, 13, 3.6, 1.05)
    for x in (-9, 5): k.torna([(2.9, 11), (2.7, 12), (2.55, 24), (2.8, 24.2), (2.8, 25), (2.3, 25), (2.2, 22)], 'demir', tuple(np.array(c) * (1.1, 1.06, .95)), 18, (x, 0, 0)); k.torna([(2.62, 21), (2.66, 21), (2.66, 23.4), (2.6, 23.4)], 'demir', (.2, .2, .22), 18, (x, 0, 0))
    def taret(x, y, yon, ac=.06):
        with k.it(x, y, 0, 0 if yon > 0 else pi):
            k.torna([(5.2, 0), (5.2, 2.2), (4.9, 2.4), (0, 2.4)], 'demir', c, 20); P = Polygon([(-5, -3.6), (-2, -4.6), (3.4, -4.1), (5, -2.6), (5, 2.6), (3.4, 4.1), (-2, 4.6), (-5, 3.6)]); k.levha(P, (0, 3.7, 0), (1, 0, 0), (0, 0, 1), 2.9, 'demir', None, 'demir', tuple(np.array(c) * 1.1), 6, n_ters=True)
            for z in (-1.5, 1.5): k.boru([(4.4, 3.8, z), (9, 3.8 + 4.6 * ac, z), (16.5, 3.8 + 12 * ac, z), (16.6, 3.8 + 12.1 * ac, z), (17.2, 3.8 + 12.7 * ac, z)], [.62, .5, .34, .42, .42], 'demir', tuple(np.array(c) * .9), 10)
    taret(40, 6.7, 1); taret(-44, 6.6, -1)
    for x in (-20, -10, 0, 10, 20):
        for s in (-1, 1):
            k.kutu((x, 7.6, s * 8.6), (3.4, 1.8, 1.4), 'demir', c, None, .2) if k.d < 2 else None; k.boru([(x, 7.7, s * 9), (x + 2, 7.9, s * 13.4)], [.24, .15], 'demir', tuple(np.array(c) * .8), 6)
    def dir_(x, h, kol):
        k.boru([(x, 10, 0), (x - .8, h, 0)], [.5, .2], 'demir', c, 8); [k.boru([(x - 3.6, 10, s * 2.4), (x - .6, h * .66, 0)], [.22, .16], 'demir', c, 6) for s in (-1, 1)]; k.torna([(1.1, 0), (1.6, .3), (1.6, 1.7), (0, 1.7)], 'demir', c, 12, (x - .5, h * .66, 0))
        for y, w in kol: k.boru([(x - .6, h * y, -w), (x - .6, h * y, w)], .1, 'demir', c, 5)
        if k.d < 2: [k.boru([(x - .7, h * .97, 0), (x + q, 11, s * 6)], .035, 'demir', .4, 3, False) for q in (-9, 7) for s in (-1, 1)]
    dir_(24, 37, ((.82, 5.5), (.93, 3))); dir_(-26, 33, ((.8, 5), (.93, 3))); k.boru([(23.2, 36.4, 0), (-26.8, 32.4, 0)], .04, 'demir', .4, 3, False)
    for x in (-17, 14):
        for s in (-1, 1): (k.kutu((x, 12, s * 7.4), (8, 1.3, 2), 'tahta', (.8, .78, .74), None, .4) if k.d < 2 else None)
def ruhsatliBatik(k):
    """kıyıda yarı batık, karaya çekilmiş kırık tekne"""
    with k.it(0, .2, 0, 0, .5, .05): sandal(k, 5.6, .95, .7)
def kirikKazik(k): [k.boru([(x, -3, z), (x + k.j(.2), h, z + k.j(.2))], [.18, .14], 'kabuk', (.6, .55, .52), 8) for x, z, h in ((-2, 0, 1.2), (-.4, 1.1, .5), (.9, -.3, 1.6), (2.1, .8, .3), (2.9, -.6, .9))]; k.kalas((-2, 1.0, 0), (.9, .6, -.3), .18, .14)
def sandalIp(k):
    """babadan sandalın burnuna sarkan halat (babanın yerine konur)"""
    n = (14, 8, 4)[k.d]; a, b = V(.1, .42, .1), V(1.9, -1.72, 4.75); k.halat([a + (b - a) * (i / n) - V(0, .62 * 4 * (i / n) * (1 - i / n), 0) for i in range(n + 1)], .028)
MODEL = {'SandalIp': M(sandalIp, uz=120), 'Rihtim': M(rihtim, uz=420), 'RihtimIc': M(lambda k: rihtim(k, False), uz=420), 'Ambar': dict(f=ambar, uz=620), 'AmbarYuksek': dict(f=lambda k: ambar(k, 10.5, True), uz=620, tohum=8), 'Vinc': M(vinc, [(-1.7, 1.7, 0, 1.1, -1.4, 1.4, 'beton'), (-1.2, 1.2, 1.1, 3, -.9, .9, 'tahta')], uz=520), 'Baba': M(baba, [(-.35, .35, 0, .88, -.35, .35, 'metal')], uz=130), 'Sandal': M(sandal, [(-2.2, 2.2, -.3, .55, -.72, .72, 'tahta')], uz=220), 'KiyiSandal': M(ruhsatliBatik, [(-2.6, 2.6, 0, .8, -.9, .9, 'tahta')], [(0, 0, 1.6)], uz=220), 'TahtaIskele': dict(f=tahtaIskele, uz=520), 'KirikKazik': M(kirikKazik, uz=220), 'DenizFeneri': dict(f=deniFener, uz=1400), 'Zirhli': M(zirhli, uz=3000, zemin=None)}
