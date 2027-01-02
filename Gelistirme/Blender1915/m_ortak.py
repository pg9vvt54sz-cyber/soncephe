"""Ortak eşya: sandık, fıçı, fener, çuval, halat, teker, at arabası, top, küp, bayrak direği, moloz."""
from yapi_lib import *
def sandik(k, w=.9, h=.5, d=.55, c=(0, 0, 0), yaw=0, kulp=True, acik=False, renk=(.86, .8, .7)):
    with k.it(c[0], c[1], c[2], yaw):
        n = 3 if k.d == 0 else 1
        for z in (-1, 1):
            for i in range(n): k.kutu((0, h * (i + .5) / n, z * (d / 2 - .012)), (w, h / n - .008, .025), 'kalas', k.tonla(.1) * np.array(renk) if 0 else tuple(np.array(k.tonla(.1)) * renk), None, .005, 0)
        for x in (-1, 1):
            for i in range(n): k.kutu((x * (w / 2 - .012), h * (i + .5) / n, 0), (.025, h / n - .008, d - .05), 'kalas', tuple(np.array(k.tonla(.1)) * renk), None, .005, 2)
        if not acik:
            m = 3 if k.d == 0 else 1
            for i in range(m): k.kutu((0, h + .012, d * ((i + .5) / m - .5)), (w + .03, .028, d / m - .006 + .02 / m), 'kalas', tuple(np.array(k.tonla(.1)) * renk), None, .006, 0)
        else: k.kutu((0, h * .4, 0), (w - .06, h * .5, d - .06), 'cuval', .6)
        if k.d < 2:
            for x in (-1, 1):
                for z in (-1, 1): k.kutu((x * (w / 2 - .03), h / 2, z * (d / 2 + .006)), (.07, h, .03), 'kalas', tuple(np.array(renk) * .8), None, .005, 1)
        if k.d == 0:
            for x in (-.26, .26): k.kutu((x * w, h / 2, d / 2 + .014), (.045, h + .03, .012), 'pas', .8, None, .003, 1); k.kutu((x * w, h + .032, 0), (.045, .01, d + .05), 'pas', .8, None, .003, 2)
            k.kutu((0, h * .82, d / 2 + .02), (.09, .11, .03), 'pas', .7, None, .006, 1)
            if kulp:
                for s in (-1, 1): k.halat([(s * (w / 2 + .01), h * .62, -.1), (s * (w / 2 + .05), h * .5, -.05), (s * (w / 2 + .05), h * .5, .05), (s * (w / 2 + .01), h * .62, .1)], .012)
def fici(k, r=.32, h=.92, c=(0, 0, 0), yatik=None, renk=(1, .86, .7)):
    R = np.eye(3) if yatik is None else rot(yatik) @ rot(0, 0, pi / 2); m = 7 if k.d == 0 else 3; pr = [(r * (.82 + .18 * sin(pi * i / (m - 1))), h * i / (m - 1)) for i in range(m)]; o = V(*c) + (V(0, r, 0) - R @ V(0, h / 2, 0) if yatik is not None else V(0, 0, 0)); k.torna([(0, .03), (r * .78, .03)], 'tahta', .8, 16, o, R); k.torna(pr, 'tahta', renk, 18, o, R); k.torna([(r * .82, h), (r * .78, h - .03), (0, h - .03)], 'tahta', .9, 16, o, R)
    if k.d < 2:
        for t in (.07, .27, .73, .93): a = r * (.82 + .18 * sin(pi * t)) + .007; k.torna([(a * .985, h * t - .025), (a, h * t - .024), (a, h * t + .024), (a * .985, h * t + .025)], 'pas', .75, 18, o, R)
def fener(k, c=(0, 0, 0), s=1, yaw=0, asili=False, guc=4.5):
    """gaz lambası: 34 cm"""
    with k.it(c[0], c[1], c[2], yaw, olc=s):
        D = (.72, .7, .66); k.torna([(0, 0), (.085, 0), (.088, .012), (.088, .05), (.075, .065), (.045, .075), (.04, .095), (.052, .1), (.052, .115), (0, .118)], 'demir', D, 14); k.torna([(.05, .25), (.056, .255), (.05, .28), (.03, .3), (.03, .318), (.045, .322), (.02, .345), (0, .345)], 'demir', D, 12)
        b = len(k.P); k.torna([(.038, .118), (.058, .15), (.063, .185), (.052, .225), (.038, .252)], 'atlas', (1.5, 1.35, 1.1), 12); a = ATL['isik']; k.U[b][:] = ((a[0] + a[2]) / 2, (a[1] + a[3]) / 2); k.C[b][:] = 1.55
        if k.d == 0:
            for q in (-1, 1): k.boru([(q * .05, .08, 0), (q * .09, .1, 0), (q * .094, .2, 0), (q * .07, .285, 0), (q * .04, .3, 0)], .007, 'demir', D, 5)
            k.boru([(-.088, .2, 0), (-.1, .3, .0), (-.05, .42, 0), (0, .45, 0), (.05, .42, 0), (.1, .3, 0), (.088, .2, 0)], .0035, 'demir', D, 4)
            for q in range(4): a_ = q * pi / 2; k.boru([(cos(a_) * .066, .12, sin(a_) * .066), (cos(a_) * .072, .185, sin(a_) * .072), (cos(a_) * .05, .252, sin(a_) * .05)], .0028, 'demir', D, 4)
    m = k.M[-1]; p = m[:3, :3] @ V(c[0], c[1] + .18 * s, c[2]) + m[:3, 3]; k.fener.append((*p, guc))
def teker(k, c=(0, 0, 0), r=.62, yaw=0, n=12, pitch=0, roll=0, kirik=0, renk=(.85, .75, .62), en=.07):
    """ahşap araba tekeri: ekseni x"""
    with k.it(c[0], c[1], c[2], yaw, pitch, roll):
        m = 24 if k.d == 0 else 14 if k.d == 1 else 8; Y = lambda q, a: (0, sin(a) * q, cos(a) * q)
        yay = [i / m * 2 * pi for i in range(m + 1)]; yay = [a for a in yay if a <= 2 * pi * (1 - kirik) + 1e-6]
        for a, b in zip(yay[:-1], yay[1:]): p, q = V(*Y(r - .045, a)), V(*Y(r - .045, b)); k.kalas(p - (q - p) * .03, q + (q - p) * .03, .08, en, 'kalas', renk, .008) if k.d < 2 else k.kalas(p, q, .1, en, 'kalas', renk, 0); k.kalas(V(*Y(r, a)) - (q - p) * .03, V(*Y(r, b)) + (q - p) * .03, .014, en + .012, 'pas', .8, 0) if k.d < 2 else None
        for i in range(n if k.d < 2 else 6):
            a = (i + .5) / (n if k.d < 2 else 6) * 2 * pi
            if a > 2 * pi * (1 - kirik * 1.2): continue
            k.kalas(Y(.07, a), Y(r - .07, a), .05, .034, 'kalas', renk, .008)
        R = rot(0, 0, -pi / 2); k.torna([(0, -.13), (.05, -.13), (.06, -.1), (.085, -.06), (.095, 0), (.085, .06), (.06, .1), (.05, .13), (0, .13)], 'kalas', renk, 12, (0, 0, 0), R)
        if k.d == 0: [k.torna([(.1, t - .012), (.1, t + .012)], 'pas', .8, 12, (0, 0, 0), R) for t in (-.06, .06)]
def araba(k, yuk=True, saglam=True):
    """iki tekerli köy arabası; oklar +z'ye uzanır"""
    R = (.9, .82, .7)
    for x in (-.5, .5): k.kalas((x, .68, -1.25), (x, .68, 1.2), .1, .12, renk=R); k.kalas((x, .67, 1.1), (x * .8, .62 if saglam else .1, 3.1), .085, .085, renk=R)
    for i in range(9): k.kutu((0, .76, -1.2 + i * .29), (1.24, .035, .27), 'kalas', k.tonla(.14), None, .006, 0)
    for x in (-1, 1):
        for i in range(3): k.kutu((x * .61, .9 + i * .165, 0), (.03, .15, 2.5), 'kalas', k.tonla(.14), rot(0, 0, -x * .08), .006, 2)
        for z in (-1.15, -.4, .4, 1.15): k.kalas((x * .6, .72, z), (x * .69, 1.35, z), .06, .05, renk=R)
    for i in range(3): k.kutu((0, .9 + i * .165, -1.24), (1.26, .15, .03), 'kalas', k.tonla(.14), None, .006, 0)
    k.kalas((-.86, .62, -.05), (.86, .62, -.05), .09, .1, renk=R)
    for x in (-.8, .8): teker(k, (x, .62, -.05), .62)
    if yuk: sandik(k, .8, .42, .5, (-.15, .78, -.85), .05); sandik(k, .7, .36, .5, (.1, .78, -.25), -.06); sandik(k, .62, .32, .45, (-.1, 1.21, -.82), .2); [k.torba((x, y, z), w, .78, .46, .24) for x, y, z, w in ((-.22, .78, .5, .1), (.3, .78, .55, -.15), (0, .98, .52, .5), (.05, .78, .95, 1.5))]
def sahraTopu(k, pasli=True, nam=2.1):
    """tekerlekli sahra topu: namlu +z; 1,15 m eksen"""
    K = 'pas' if pasli else 'demir'; c = (1, .9, .82) if pasli else (.62, .66, .6)
    for x in (-.82, .82): teker(k, (x, .66, 0), .66, 0, 12, renk=(.72, .62, .52) if pasli else (.62, .6, .5))
    k.boru([(-.86, .66, 0), (.86, .66, 0)], .055, K, c, 8)
    for x in (-.3, .3): k.kalas((x, .74, .25), (x * .45, .16, -2.35), .09, .2, K, c)
    k.kutu((0, .13, -2.4), (.5, .26, .09), K, c, rot(0, .3)); k.kutu((0, .45, -1.25), (.34, .05, .5), K, c); R = rot(0, -.16)
    with k.it(0, 1.04, .1, 0, -.16):
        k.boru([(0, 0, -.75), (0, 0, -.7), (0, 0, -.2), (0, 0, .25), (0, 0, .27), (0, 0, nam), (0, 0, nam + .01), (0, 0, nam + .12)], [.12, .135, .13, .115, .09, .065, .085, .085], K, c, 14); k.boru([(0, -.14, -.35), (0, -.14, 1.05)], .06, K, c, 8); k.kutu((0, .02, -.68), (.26, .3, .22), K, c); k.boru([(.13, .05, -.7), (.24, .1, -.72)], .018, K, c, 6)
    for x in (-.17, .17): k.kutu((x, .86, .08), (.045, .44, .36), K, c)
    if k.d < 2: k.boru([(-.24, .86, -.2), (-.34, .86, -.2)], .02, K, c, 6); k.boru([(-.34 + cos(a) * 0, .86 + sin(a) * .13, -.2 + cos(a) * .13) for a in [i * pi / 6 for i in range(12)]], .012, K, c, 5, kapali=True)
def bakirTop(k):
    """kale topu: ahşap kundaklı tunç/demir ağızdan dolma; namlu +z"""
    c = (.56, .5, .44)
    for x in (-.78, .78): teker(k, (x, .78, .1), .78, 0, 12, renk=(.7, .58, .46), en=.09)
    k.boru([(-.84, .78, .1), (.84, .78, .1)], .06, 'pas', .8, 8)
    for x in (-.27, .27): k.kalas((x, .95, .55), (x * .9, .78, -.5), .12, .34, renk=(.8, .68, .55)); k.kalas((x * .9, .82, -.35), (x * .55, .2, -2.3), .12, .24, renk=(.8, .68, .55))
    for z, y, w in ((-.6, .68, .5), (-1.2, .5, .44), (-1.9, .3, .34)): k.kalas((-w / 2, y, z), (w / 2, y, z), .1, .1)
    with k.it(0, 1.18, .25, 0, -.06): k.torna([(0, -1.24), (.05, -1.23), (.07, -1.17), (.045, -1.1), (.12, -1.06), (.235, -1.0), (.245, -.95), (.235, -.9), (.225, -.3), (.24, -.27), (.24, -.2), (.21, -.18), (.195, .35), (.21, .37), (.21, .43), (.185, .45), (.155, 1.3), (.19, 1.38), (.195, 1.45), (.16, 1.5), (.085, 1.5), (.08, 1.2), (0, 1.2)], 'demir', c, 20, (0, 0, 0), rot(0, pi / 2)); k.boru([(-.42, 0, -.05), (.42, 0, -.05)], .07, 'demir', c, 10)
    if k.d < 2: [k.boru([(x, .6 + sin(a) * .09, -1.5 + cos(a) * .09) for a in [i * pi / 5 for i in range(10)]], .014, 'pas', .8, 5, kapali=True) for x in (-.32, .32)]
def halatKangal(k, c=(0, 0, 0), r=.34, n=3):
    if k.d == 2: k.torna([(r * .6, 0), (r, .0), (r, .1), (r * .6, .1)], 'cuval', .9, 10, c); return
    Y = []
    for i in range(n * 16): a = i / 16 * 2 * pi; q = r * (1 - .1 * (i // 16)) + k.j(.015); Y.append((c[0] + cos(a) * q, c[1] + .035 + .055 * (i // 16) + k.j(.008), c[2] + sin(a) * q))
    Y.append((c[0] + r * 1.7, c[1] + .03, c[2] + .2)); k.halat(Y, .032)
def kup(k, c=(0, 0, 0), h=.8, renk=(.95, .8, .68)): k.torna([(0, 0), (.13, 0), (.17, .05), (.28, .28), (.31, .46), (.26, .62), (.15, .72), (.14, .76), (.18, .8), (.15, .8), (.11, .74), (0, .6)], 'kiremit', renk, 16, c); [k.boru([(c[0] + s * .15, c[1] + .74, c[2]), (c[0] + s * .27, c[1] + .74, c[2]), (c[0] + s * .29, c[1] + .58, c[2])], .018, 'kiremit', renk, 6) for s in (-1, 1)] if k.d < 2 else None
def bayrak(k, c, w=2.1, yon=V(1, 0, 0), yirtik=False, nu=14, nv=7):
    """dalgalanan bayrak: c gönderin üst noktası. Oyunda gölgelendirici dalgalandırır (atlas bayrak bölgesi)"""
    h = w / 1.5; n = np.cross(yon, V(0, 1, 0)); k.resim('bayrak', V(*c) - V(0, h, 0) + yon * .05, yon, V(0, 1, 0), w, h, nu, nv, lambda x, y: n * (sin(x * 7 + y * 1.2) * .13 * x ** .7 * w / 2) - V(0, 1, 0) * (x * x * .09 * w))
def direk(k, c=(0, 0, 0), h=6, r=.055): k.boru([(c[0], c[1] - .4, c[2]), (c[0], c[1] + h * .5, c[2]), (c[0], c[1] + h, c[2])], [r * 1.25, r, r * .75], 'kalas', (.95, .88, .78), 8); k.torna([(0, 0), (.07, .02), (.08, .07), (.05, .13), (0, .15)], 'pas', .9, 8, (c[0], c[1] + h, c[2]))
# ---- tek başına modeller
def M(f, B=(), G=(), **q):
    def g(k): f(k); [kutuB(k, *b) for b in B]; k.G += [list(v) for v in G]
    return dict(f=g, **q)
def sandikYigin(k): sandik(k, 1, .5, .6, (-.3, 0, 0), .08); sandik(k, .9, .46, .55, (.72, 0, .12), -.14); sandik(k, .95, .48, .58, (.1, .53, .02), .2); sandik(k, .5, .3, .4, (-.35, .53, .05), -.3)
def torbaDuvar(k): k.torbaSira((-1.5, 0, 0), (1.5, 0, 0), 6); k.torbaSira((-1.5, 0, .3), (1.5, 0, .3), 3)
def torbaKose(k): k.torbaSira((-1.6, 0, 0), (1.6, 0, 0), 6); k.torbaSira((1.55, 0, .25), (1.55, 0, 2.2), 6); k.torbaSira((-1.6, 0, .3), (1.3, 0, .3), 3)
def masa(k):
    for i in range(6): k.kutu((0, .78, -.42 + i * .168), (2.1, .05, .16), 'kalas', k.tonla(.1), None, .006, 0)
    for x in (-.85, .85): [k.kalas((x, 0, z * .5), (x, .76, -z * .28), .09) for z in (-1, 1)]; k.kalas((x, .7, -.45), (x, .7, .45), .09)
    k.kalas((-.85, .36, 0), (.85, .36, 0), .08); k.resim('harita', (-.62, .812, .36), (1, 0, 0), (0, 0, -1), 1.1, .78, 3, 2, lambda x, y: (0, .012 * sin(x * 9) + .03 * max(0, x - .85) * 4, 0)); fener(k, (.72, .805, -.12)); k.torna([(0, 0), (.05, 0), (.045, .1), (.04, .1), (.035, .02), (0, .02)], 'pas', .9, 10, (-.75, .805, -.2))
def bank(k): [k.kutu((0, .45, z), (1.9, .05, .17), 'kalas', k.tonla(.1), None, .006, 0) for z in (-.09, .09)]; [k.kalas((x, 0, s * .17), (x, .43, s * .05), .07) for x in (-.75, .75) for s in (-1, 1)]; k.kalas((-.75, .22, 0), (.75, .22, 0), .05)
def sehpaFener(k): sandik(k, .7, .48, .5); fener(k, (.05, .51, .02))
def askiFener(k): k.kalas((0, -.4, 0), (0, 2.5, 0), .11); k.kalas((0, 2.35, 0), (.62, 2.35, 0), .08); k.kalas((0, 1.9, 0), (.42, 2.33, 0), .06); k.boru([(.55, 2.32, 0), (.55, 2.17, 0)], .006, 'demir', .8, 4); fener(k, (.55, 1.72, 0), 1, 0, True, 5.5)
def yanikAgac(k, h=5.5, t=0):
    c = (.34, .31, .3) if t == 0 else (.56, .51, .47)
    def dal(p, d, L, r, s):
        q = [p]; rr = [r]; x = p; v = d
        for i in range(4 if k.d == 0 else 2): v = birim(v + V(k.j(.3), k.j(.16) + .05, k.j(.3))); x = x + v * L / (4 if k.d == 0 else 2); q.append(x); rr.append(r * (1 - .72 * (i + 1) / (4 if k.d == 0 else 2)))
        k.boru(q, rr, 'kabuk', c, 9 if s == 0 else 5)
        if s < (2 if k.d == 0 else 1):
            for i in range(5 - s): a = k.r.random() * 6.28; e = k.r.uniform(.35, .95); j = min(len(q) - 2, int(e * (len(q) - 1))); dal(q[j] + (q[j + 1] - q[j]) * .5, birim(V(cos(a), k.r.uniform(.2, .9), sin(a))), L * k.r.uniform(.3, .5), rr[j] * .55, s + 1)
    dal(V(0, -.3, 0), V(.05, 1, 0), h, .27, 0)
    if k.d < 2: [k.boru([(0, .25, 0), (cos(a) * .45, .06, sin(a) * .45), (cos(a) * .9, -.15, sin(a) * .9)], [.16, .09, .03], 'kabuk', c, 5) for a in (0.3, 1.6, 2.9, 4.2, 5.4)]
def yanikKutuk(k): k.boru([(0, -.3, 0), (.02, .8, 0), (.05, 1.7, .03)], [.34, .27, .24], 'kabuk', (.2, .19, .19), 9); [k.boru([(cos(a) * .15, 1.6, sin(a) * .15), (cos(a) * .19 + .05, 1.9 + k.r.random() * .7, sin(a) * .19)], [.1, .012], 'kabuk', (.18, .17, .17), 5) for a in (.2, 1.5, 2.7, 4, 5.2)]; [k.boru([(0, .2, 0), (cos(a) * .5, .05, sin(a) * .5), (cos(a) * 1.1, -.15, sin(a) * 1.1)], [.16, .1, .03], 'kabuk', (.24, .22, .22), 5) for a in (.5, 1.9, 3.1, 4.6)] if k.d < 2 else None
def tahtaDokuntu(k):
    for _ in range(9 if k.d == 0 else 4): a = k.r.random() * 6.3; L = k.r.uniform(.8, 2.2); x, z = k.j(.9), k.j(.9); k.kalas((x - cos(a) * L / 2, .05 + k.r.random() * .1, z - sin(a) * L / 2), (x + cos(a) * L / 2, .06 + k.r.random() * .4, z + sin(a) * L / 2), .16, .04)
def kayaGrup(k, n=4, b=1.5):
    R = lambda: (lambda t: (1.02 * t, .91 * t, .76 * t))(k.r.uniform(.84, 1.12)); k.tas((0, b * .28, 0), (b * 1.5, b * 1.05, b * 1.2), 'kaya', R()); [k.tas((cos(a) * b * .85, q * .25, sin(a) * b * .85), (q * 1.3, q * .9, q), 'kaya', R()) for a, q in [(k.r.random() * 6.3, k.r.uniform(.35, .8) * b) for _ in range(n)]]
    if k.d < 2: [k.tas((cos(a) * b * q, .04, sin(a) * b * q), (g * 1.3, g * .8, g), 'kaya', R()) for a, q, g in [(k.r.random() * 6.3, k.r.uniform(.9, 1.5), k.r.uniform(.12, .32)) for _ in range(7)]]
T, H, Bt = 'tahta', 'metal', 'beton'
MODEL = {
 'Sandik': M(lambda k: sandik(k), [(-.45, .45, 0, .53, -.28, .28, T)], [(0, 0, .8)], uz=90), 'SandikYigin': M(sandikYigin, [(-.85, 1.2, 0, .54, -.35, .42, T), (-.6, .6, .5, 1.05, -.32, .34, T)], [(.2, 0, .9), (-.5, 0, -.9)], uz=130),
 'Fici': M(lambda k: fici(k), [(-.3, .3, 0, .92, -.3, .3, T)], uz=90), 'FiciYigin': M(lambda k: (fici(k, c=(-.36, 0, 0)), fici(k, c=(.36, 0, .05)), fici(k, .3, .86, (0, 0, -.62)), fici(k, .3, .86, (.9, 0, .6), .4)), [(-.68, .68, 0, .92, -.9, .36, T), (.45, 1.35, 0, .6, .25, .95, T)], [(0, 0, 1)], uz=130),
 'FenerSandik': M(sehpaFener, [(-.35, .35, 0, .5, -.25, .25, T)], uz=130), 'FenerDirek': M(askiFener, [(-.08, .08, 0, 2.5, -.08, .08, T)], uz=150), 'TorbaDuvar': M(torbaDuvar, [(-1.55, 1.55, 0, .95, -.2, .5, 'toprak')], uz=170), 'TorbaKose': M(torbaKose, [(-1.65, 1.75, 0, .95, -.2, .45, 'toprak'), (1.35, 1.75, 0, .95, .3, 2.3, 'toprak')], uz=170),
 'AtArabasi': M(lambda k: araba(k), [(-.95, .95, 0, 1.45, -1.3, 1.25, T)], [(1.5, 0, 0)], uz=170), 'KirikAraba': M(lambda k: kirikAraba(k), [(-.95, .95, 0, 1.0, -1.3, 1.4, T)], [(1.5, 0, .3)], uz=170), 'Teker': M(lambda k: (teker(k, (0, .2, 0), .6, .3, 12, 0, 1.25, .2), teker(k, (.9, .5, .5), .6, .9, 12, 0, .35, 0)), [(.5, 1.3, 0, .9, .1, .9, T)], uz=90),
 'SahraTopu': M(lambda k: sahraTopu(k), [(-.9, .9, 0, 1.25, -.55, .6, H), (-.2, .2, 0, .5, -2.4, -.5, H)], uz=200), 'KaleTopu': M(lambda k: bakirTop(k), [(-.88, .88, 0, 1.45, -.7, .9, H), (-.25, .25, 0, .7, -2.3, -.6, H)], uz=200), 'Halat': M(lambda k: halatKangal(k), uz=60), 'Kup': M(lambda k: kup(k), [(-.28, .28, 0, .8, -.28, .28, Bt)], uz=70),
 'Bayrak': M(lambda k: (direk(k, (0, 0, 0), 6.4), bayrak(k, (0, 6.3, 0), 2.4)), [(-.07, .07, 0, 6.4, -.07, .07, T)], uz=420), 'Masa': M(masa, [(-1.05, 1.05, 0, .82, -.5, .5, T)], [(0, 0, 1.1)], uz=80), 'Bank': M(bank, [(-.95, .95, 0, .48, -.18, .18, T)], uz=70),
 'YanikAgac': M(lambda k: yanikAgac(k), [(-.24, .24, 0, 4, -.24, .24, 'agac')], uz=320), 'YanikAgac2': M(lambda k: yanikAgac(k, 4, 1), [(-.22, .22, 0, 3, -.22, .22, 'agac')], uz=320, tohum=77), 'YanikKutuk': M(yanikKutuk, [(-.3, .3, 0, 1.9, -.3, .3, 'agac')], uz=200), 'TahtaDokuntu': M(tahtaDokuntu, uz=80),
 'Moloz': M(lambda k: k.moloz((0, 0, 0), 1.7, 46, yuk=.7), [(-.9, .9, 0, .55, -.9, .9, Bt)], uz=150), 'KayaGrup': M(lambda k: kayaGrup(k), [(-1, 1, 0, 1, -.85, .85, Bt)], uz=200), 'KayaBuyuk': M(lambda k: kayaGrup(k, 6, 2.6), [(-1.8, 1.8, 0, 1.9, -1.5, 1.5, Bt)], uz=320, tohum=8),
}
def kirikAraba(k):
    """köy meydanındaki kırık araba: bir yanı çökük"""
    with k.it(0, .05, 0, 0, .16, .07): araba(k, False, False)
    k.kalas((.3, .1, -1.7), (1.3, .14, -2.1), .12, .05); k.kalas((-.9, .05, 1.8), (-.2, .3, 1.2), .12, .05)
