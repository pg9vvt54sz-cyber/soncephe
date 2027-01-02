"""Çanakkale şehri (1915): Saat Kulesi, Aynalı Çarşı, cami, cumbalı Osmanlı evleri, taş konak, dükkân sırası, yıkık kale kulesi, mezar taşları."""
from yapi_lib import *; from m_ortak import M, fici, kup, bayrak, direk, sandik, fener, masa; from m_kale import kemerTas, dendan
from m_koy import doseme, zeminKat
YK = V(0, 1, 0)
def govde(k, w, d, H, kapilar, pencereler, kir, th, dok=.3, renk=(1, 1, 1), cek='moloz', siva='siva', y0=0, kalin=.44, h1=3, kepenk=.55, sv=True):
    x, z = w / 2 - kalin / 2, d / 2 - kalin / 2; e = kalin / 2; Y = {'o': ((-x - e, z), (x + e, z)), 's': ((x, z - e), (x, -z + e)), 'a': ((x + e, -z), (-x - e, -z)), 'l': ((-x, -z + e), (-x, z - e))}; r = {}
    for y, (a, b) in Y.items():
        K = kapilar.get(y, []); P_ = pencereler.get(y, []); o, u, W = duvar(k, a, b, y0, H, K + P_, kir.get(y), kalin, cek, siva, dok, tohum=th + ord(y), renk=renk); r[y] = (o, u, W)
        for q in P_:
            if W.buffer(.1).contains(box(q[0], q[2], q[1], q[3]).exterior): pencere(k, o, u, q, kalin, kepenk=kepenk if q[2] > h1 else None); sv and sove(k, o, u, q, kalin)
        for q in K: sove(k, o, u, q, kalin); kapi(k, o, u, q, 1.9 if len(q) > 4 else 1.5, kanat=2 if q[1] - q[0] > 1.6 else 1, dis=-1 if y == 'l' else 1) # yan kapı dışa açılır: içeride merdiven var
    return r
def silme(k, w, d, y, t=.18, h=.22, kat_='blok', renk=1.02):
    """yapıyı çepeçevre dolanan profilli silme"""
    for dy, tt, hh in ((0, t, h * .5), (h * .5, t * .55, h * .5)) if k.d < 2 else ((0, t, h),):
        for z in (-1, 1): k.kutu((0, y + dy + hh / 2, z * (d / 2 + tt / 2 - .02)), (w + tt * 2, hh, tt + .04), kat_, renk, None, .02, 0)
        for x in (-1, 1): k.kutu((x * (w / 2 + tt / 2 - .02), y + dy + hh / 2, 0), (tt + .04, hh, d), kat_, renk, None, .02, 2)
# ------------------------------------------------------------------ cumbalı ev
def cumbaliEv(k, th=61, renk=(1.02, .84, .58), kirik=False, w=9.2):
    """taş zemin kat, sıvalı üst kat; öne çıkan ahşap cumba, geniş saçak"""
    d, h1, h2 = 8, 3.1, 2.9; zeminKat(k, w, d); c0, c1 = w / 2 - 1.9, w / 2 + 1.9; kir = {} if not kirik else {'l': [[(4.2, 6.2), (4.0, 3.4), (5.4, 2.4), (6.9, 1.9), (8.2, 1.2), (8.2, 6.2)]], 'a': [[(w - 3.2, 6.2), (w - 2.8, 4.1), (w + .1, 3.2), (w + .1, 6.2)]]}
    uP = lambda a: (a, a + .95, h1 + .75, h1 + 2.35); R = (.60, .46, .36)
    govde(k, w, d, h1 + h2, {'o': [(w / 2 - .7, w / 2 + .7, .1, 2.55, 'k'), (c0 + .1, c1 - .1, h1 + .02, h1 + 2.55)], 'a': [(1.3, 2.4, .1, 2.25)]}, {'o': [(1.1, 2.1, .95, 2.3), (w - 2.1, w - 1.1, .95, 2.3), uP(.9), uP(w - 1.85)], 's': [uP(1.2), uP(3.5), uP(5.6), (2.2, 3.1, .95, 2.2)], 'l': [uP(1.2), uP(3.3), uP(5.6)], 'a': [uP(1.2), uP(3.8), uP(6.2)]}, kir, th, .22 if not kirik else .5, renk)
    for x, z in ((-w / 2, d / 2), (w / 2, d / 2), (w / 2, -d / 2), (-w / 2, -d / 2)): kose(k, x - np.sign(x) * .22, z - np.sign(z) * .22, .1, h1 - .1 if kirik and x < 0 and z < 0 else h1)
    for z in (-1, 1): k.kalas((-w / 2 - .05, h1, z * (d / 2 + .03)), (w / 2 + .05, h1, z * (d / 2 + .03)), .1, .2, renk=R)
    K = Polygon(puruzlu([(-4.4, -3.8), (-4.4, .6), (-3.0, -.2), (-1.6, -2.0), (-1.2, -3.8), (-4.4, -3.8)], .2, .4, th)).buffer(0) if kirik else None
    doseme(k, w, d, h1, (w / 2 - 1.75, -3.5, w / 2 - .65, 1.0), K); merdivenIc(k, w / 2 - 1.72, w / 2 - .68, .95, -3.45, .1, h1)
    # cumba: 1 m çıkma, üç yüzü pencere, altında eğri payandalar
    x0, x1, z0, z1 = -1.9, 1.9, d / 2 - .2, d / 2 + 1.0; k.levha(box(x0, z0 - .25, x1, z1), (0, h1 - .03, 0), (1, 0, 0), (0, 0, 1), .08, 'tahta', 'tahta', 'kalas', R, n_ters=True); kat(k, x0, x1, z0 - .3, z1, h1); kutuB(k, x0, x1, h1 - .22, h1 - .05, z0, z1, 'tahta')
    def yuz(a, b, P_): # ahşap kaplama + pencere
        o, u, W = duvar(k, a, b, h1, h2 - .15, P_, None, .12, 'tahta', None, 0, 'tahta', th, (renk[0] * .92, renk[1] * .96, renk[2] * 1.02), 'tahta', iz=1.3); [pencere(k, o, u, q, .12, .9, .5) for q in P_]
    yuz((x0, z1 - .06), (x1, z1 - .06), [(.35, 1.2, .8, 2.3), (1.48, 2.32, .8, 2.3), (2.6, 3.45, .8, 2.3)]); yuz((x1 - .06, z1 - .1), (x1 - .06, z0 + .2), [(.15, .72, .8, 2.3)]); yuz((x0 + .06, z0 + .2), (x0 + .06, z1 - .1), [(.15, .72, .8, 2.3)])
    for x in (x0 + .1, -.62, .62, x1 - .1):
        if k.d < 2: k.boru([(x, h1 - .95, d / 2 + .02), (x, h1 - .62, d / 2 + .22), (x, h1 - .34, d / 2 + .55), (x, h1 - .12, z1 - .1)], .075, 'kalas', R, 6)
        k.kalas((x, h1 - .1, d / 2 - .1), (x, h1 - .1, z1 + .04), .11, .14, renk=R)
    for x in (x0, x1): k.kalas((x, h1 - .05, z1), (x, h1 + h2 - .15, z1), .13, .13, renk=R)
    catiKirma(k, -w / 2, w / 2, -d / 2, d / 2 + 1.0, h1 + h2, .42, [(-2.9, -2.2, 2.4, 2.2, th)] if kirik else [(2.1, -1.6, .8, .6, th)], tohum=th, sacak=.85)
    if k.d < 2: [k.kalas((x, h1 + h2 - .38, -d / 2 - .8), (x, h1 + h2 - .1, -d / 2 + .1), .07, .09, renk=R) for x in np.linspace(-w / 2, w / 2, 9)]
    k.kutu((1.8, h1 + h2 + 1.5, -1.2), (.55, 2.4, .55), 'moloz'); k.kutu((1.8, h1 + h2 + 2.75, -1.2), (.72, .14, .72), 'blok')
    k.G += [[-2, .12, 1], [1.5, .12, 2.2], [0, .12, -2], [0, h1, 1.5], [0, h1, 4.3], [-1, h1 if not kirik else .12, -1.5]]
    if kirik: k.moloz((-w / 2 - .4, 0, 1.8), 2.4, 80, yuk=1.0); k.moloz((-2.9, .1, -2), 1.8, 34, yuk=.5); [k.kalas(a, b, .15, .17) for a, b in (((-4.2, .2, -1.0), (-1.4, 3.0, -2.4)), ((-5.2, .1, .8), (-2.6, 3.4, -.6)))]; kutuB(k, -w / 2 - 1.5, -w / 2 + .4, 0, .7, .6, 3.0)
    else: masa_(k, -2.6, -2.2)
def masa_(k, x, z):
    with k.it(x, .1, z, .3): masa(k)
    kutuB(k, x - 1.0, x + 1.0, .1, .9, z - .6, z + .6, 'tahta')
def boslukKor(k, x0, x1, z1, y, yan, z0=-3.3):
    """merdiven boşluğunun tahta korkuluğu: önü (z1) kapalı, yan: 0 sol, 1 sağ; merdiven başı (−z) açık kalır"""
    R = (.62, .54, .46)
    for a, b in [((x0, z1), (x1, z1))] + [((x, z0), (x, z1)) for x in [(x0, x1)[i] for i in yan]]:
        for h in (.48, .9): k.kalas((a[0], y + h, a[1]), (b[0], y + h, b[1]), .06, .09, renk=R)
        n = max(1, round(np.hypot(b[0] - a[0], b[1] - a[1]) / 1.2))
        for i in range(n + 1): u = i / n; k.kalas((a[0] + (b[0] - a[0]) * u, y, a[1] + (b[1] - a[1]) * u), (a[0] + (b[0] - a[0]) * u, y + .95, a[1] + (b[1] - a[1]) * u), .08, .08, renk=R)
        kutuB(k, min(a[0], b[0]) - .05, max(a[0], b[0]) + .05, y, y + .95, min(a[1], b[1]) - .05, max(a[1], b[1]) + .05, 'tahta')
# ------------------------------------------------------------------ taş konak: iki yüksek kat + yürünen teras
def konak(k, kirik=False, th=71):
    w, d, h1, h2 = 13, 10, 3.9, 3.7; H = h1 + h2; zeminKat(k, w, d); R = (1.05, 1.0, .92); P1 = lambda a: (a, a + 1.05, 1.0, 3.0, 'k'); P2 = lambda a: (a, a + 1.05, h1 + .8, h1 + 2.8)
    kir = {} if not kirik else {'s': [[(3.4, H + .1), (3.0, 5.6), (4.4, 3.6), (6.2, 2.6), (8.0, 3.4), (10.1, 1.6), (10.1, H + .1)]], 'a': [[(-.1, H + .1), (-.1, 2.4), (2.0, 3.8), (3.4, 5.8), (4.4, H + .1)]]}
    govde(k, w, d, H, {'o': [(w / 2 - 1.0, w / 2 + 1.0, .1, 3.1, 'k'), (w / 2 - .65, w / 2 + .65, h1 + .02, h1 + 2.8)], 'l': [(4.2, 5.5, .1, 2.5)]}, {'o': [P1(1.0), P1(3.2), P1(w - 4.25), P1(w - 2.05), P2(1.0), P2(3.2), P2(w - 4.25), P2(w - 2.05)], 's': [P1(1.3), P1(7.4), P2(1.3), P2(4.4), P2(7.4)], 'l': [P1(1.3), P1(7.4), P2(1.3), P2(4.4), P2(7.4)], 'a': [P2(1.2), P2(4.2), P2(7.6), P2(10.6), P1(4.2), P1(7.6)]}, kir, th, .12 if not kirik else .4, R, 'blok', 'siva', kalin=.55, h1=h1, kepenk=.7)
    for x, z in ((-w / 2, d / 2), (w / 2, d / 2), (w / 2, -d / 2), (-w / 2, -d / 2)): kose(k, x - np.sign(x) * .22, z - np.sign(z) * .22, .1, (H - .2) if not (kirik and x > 0 and z < 0) else 2.0, .5)
    if not kirik: silme(k, w, d, h1 - .1); silme(k, w, d, H - .1, .32, .36)
    else: [k.kutu((x, y, d / 2 + .1), (L, .22, .22), 'blok', 1, None, .02, 0) for x, y, L in ((0, h1, w), (-.5, H, w - 1))]
    K = Polygon(puruzlu([(6.3, -4.8), (6.3, 1.6), (4.6, .8), (3.0, -1.4), (1.9, -4.8), (6.3, -4.8)], .25, .5, th)).buffer(0) if kirik else None
    doseme(k, w, d, h1, (-w / 2 + .6, -4.2, -w / 2 + 1.9, 1.6), K); merdivenIc(k, -w / 2 + .62, -w / 2 + 1.88, 1.55, -4.15, .1, h1); boslukKor(k, -w / 2 + .6, -w / 2 + 1.95, 1.65, h1, [1])
    doseme(k, w, d, H, (-w / 2 + 2.1, -4.2, -w / 2 + 3.4, 1.6), K); merdivenIc(k, -w / 2 + 2.12, -w / 2 + 3.38, 1.55, -4.15, h1, H); boslukKor(k, -w / 2 + 2.05, -w / 2 + 3.45, 1.65, H, [0, 1])
    k.levha(box(-w / 2 + .2, -d / 2 + .2, w / 2 - .2, d / 2 - .2).difference(box(-w / 2 + 2.1, -4.2, -w / 2 + 3.4, 1.6)).difference(K if K is not None else Polygon()), (0, H + .01, 0), (1, 0, 0), (0, 0, 1), .05, 'doseme', None, 'doseme', .9, 1.5, n_ters=True)
    for a, b, yon in ((-w / 2, w / 2, 'o'), (-w / 2, w / 2, 'a'), (-d / 2, d / 2, 's'), (-d / 2, d / 2, 'l')): # teras korkuluğu
        if kirik and yon in 'as': continue
        L = b - a; z = (d / 2 - .2) if yon == 'o' else -(d / 2 - .2); x = (w / 2 - .2) if yon == 's' else -(w / 2 - .2); c = (0, H + .5, z) if yon in 'oa' else (x, H + .5, 0); k.kutu(c, (L, .9, .34) if yon in 'oa' else (.34, .9, L - .6), 'siva', R, None, .02, 0); k.kutu((c[0], H + 1.0, c[2]), (L + .1, .12, .46) if yon in 'oa' else (.46, .12, L), 'blok', 1.02, None, .03, 0 if yon in 'oa' else 2); kutuB(k, *((a, b, H, H + 1.05, z - .2, z + .2) if yon in 'oa' else (x - .2, x + .2, H, H + 1.05, a, b)))
    # balkon, sütunlu giriş, üçgen alınlık
    z0, z1 = d / 2, d / 2 + 1.5; k.kutu((0, h1 - .1, (z0 + z1) / 2), (4.2, .22, 1.5), 'blok', 1, None, .03, 0); kat(k, -2.1, 2.1, z0 - .6, z1, h1 + .02); kutuB(k, -2.1, 2.1, h1 - .2, h1, z0, z1)
    for x in (-1.85, 1.85): k.torna([(.26, 0), (.26, .2), (.2, .28), (.19, 1.8), (.165, 3.2), (.22, 3.3), (.27, 3.42), (.27, h1 - .2)], 'blok', 1.02, 14, (x, .1, z1 - .25)); kutuB(k, x - .2, x + .2, 0, h1 - .2, z1 - .45, z1 - .05)
    for yy in (h1 + .12, h1 + 1.0): k.boru([(-2.05, yy, z0), (-2.05, yy, z1 - .06), (2.05, yy, z1 - .06), (2.05, yy, z0)], .025, 'demir', .5, 5)
    if k.d < 2: [k.boru([(x, h1, z1 - .06), (x + .04, h1 + .5, z1 - .02), (x, h1 + 1.0, z1 - .06)], .012, 'demir', .5, 4) for x in np.linspace(-1.95, 1.95, 22 if k.d == 0 else 9)]
    kutuB(k, -2.1, 2.1, h1, h1 + 1.0, z1 - .1, z1, 'metal'); k.levha(Polygon([(-2.4, 0), (2.4, 0), (0, 1.15)]), (0, H + 1.05, d / 2 - .2), (1, 0, 0), (0, 1, 0), .4, 'blok', 'blok', 'blok', 1.02) if not kirik else None
    k.kutu((0, .05, z1 + .25), (4.6, .2, .7), 'blok', .95, None, .03, 0); k.G += [[-3, .12, 2], [3, .12, 2], [2, .12, -2 if not kirik else 2.8], [-3, h1, 3], [2, h1, 3], [-1, H, 2], [0, h1, z0 + .7]]
    if kirik: k.moloz((w / 2 - .5, 0, -3), 3.4, 130, yuk=1.5, bo=(.2, .7)); [k.kalas(a, b, .17, .2) for a, b in (((6, .2, -2), (1.9, 3.7, -3)), ((5.2, .2, -4), (2.6, 4.6, -1.6)), ((7.4, .1, -.6), (3.6, 3.9, .2)))]; kutuB(k, w / 2 - 1.6, w / 2 + 1.5, 0, .9, -4.6, -1.4)
# ------------------------------------------------------------------ Saat Kulesi (1897): kesme taş, yukarı doğru daralan beş bölüm
def saatKulesi(k):
    K = [(5.2, 0, 5.6), (4.5, 5.6, 4.6), (4.0, 10.2, 4.2), (3.5, 14.4, 3.4)]; k.kutu((0, .2, 0), (6.6, .5, 6.6), 'doseme', .95, None, .06, 0); k.kutu((0, .55, 0), (5.9, .4, 5.9), 'blok', .98, None, .05, 0); kutuB(k, -3.3, 3.3, -.3, .2, -3.3, 3.3); kat(k, -3.3, 3.3, -3.3, 3.3, .45)
    for i, (w, y, h) in enumerate(K):
        for a in range(4):
            c, s = [(0, 1), (1, 0), (0, -1), (-1, 0)][a]; n = V(c, 0, s); u = np.cross(YK, n); W = box(-w / 2, 0, w / 2, h); q = kemerP(-.95, .95, .9, 2.7, 12 if k.d == 0 else 6) if i == 0 else kemerP(-.55, .55, 1.0, 2.5, 10 if k.d == 0 else 5) if i < 3 else None
            if q is not None: W = W.difference(q)
            o = n * (w / 2 - .25) + YK * (y + .5 * (i == 0)); k.levha(W, o, u, YK, .5, 'blok', None, 'blok', (1.04, 1, .93), 1.4)
            if i == 0: k.kutu(o - n * .2 + YK * 2.1, (2.2, 3.4, .12), 'blok', .62, np.column_stack([u, YK, n]), 0, 0); k.torna([(0, 0), (.3, .05), (.5, .3), (.55, .34), (.5, .36), (0, .3)], 'blok', 1, 12, tuple(o + n * .25 + YK * 1.0)); k.boru([o + n * .0 + YK * 1.9, o + n * .3 + YK * 1.85, o + n * .34 + YK * 1.78], .03, 'pas', .9, 6); kemerTas(k, o + YK * 2.7, u, .95, .28, .6, 'blok', 13, ters=n)
            elif i < 3: k.kutu(o - n * .2 + YK * 1.9, (1.3, 2.3, .1), 'tahta', (.45, .36, .3), np.column_stack([u, YK, n]), 0, 1); kemerTas(k, o + YK * 2.5, u, .55, .2, .58, 'blok', 9, ters=n)
            else: # saat kadranı
                e = o + n * .28 + YK * 1.75; Rm = np.column_stack([u, n, np.cross(u, n)]); k.torna([(1.05, 0), (1.05, .04), (0, .04)], 'atlas', (1.5, 1.45, 1.3), 28, tuple(e), Rm); k.torna([(1.02, -.05), (1.02, .09), (1.22, .09), (1.25, -.05)], 'blok', 1.05, 28, tuple(e), Rm)
                b = ATL['duz']; A_ = k.U[-2]; A_[:] = A_ % 1 * .18 + (b[0] + .01, b[1] + .01)
                if k.d < 2: [k.kutu(e + n * .055 + (u * sin(q_) + YK * cos(q_)) * .86, (.05, .17, .02), 'demir', .15, np.column_stack([u * cos(q_) - YK * sin(q_), u * sin(q_) + YK * cos(q_), n]), 0, 1) for q_ in [j * pi / 6 for j in range(12)]]
                for q_, L in ((-.9, .5), (1.9, .78)): v = u * sin(q_) + YK * cos(q_); k.kutu(e + n * .07 + v * L / 2, (.06, L, .02), 'demir', .12, np.column_stack([np.cross(v, n), v, n]), 0, 1)
        silme(k, w, w, y + h + (.35 if i == 0 else 0) - .15, .26, .36); k.kutu((0, y + h + .1 + .3 * (i == 0), 0), (w + .1, .25, w + .1), 'blok', .95, None, .03, 0)
        if k.d < 2: [k.kutu((a * (w / 2 - .16), y + h / 2 + .2, b * (w / 2 - .16)), (.44, h - .3, .44), 'blok', 1.05, None, .03, 1) for a in (-1, 1) for b in (-1, 1)]
    y = 17.9; w = 3.1
    for a in (-1, 1):
        for b in (-1, 1): k.kutu((a * 1.3, y + 1.15, b * 1.3), (.5, 2.3, .5), 'blok', 1, None, .04, 1)
    for a in range(4): c, s = [(0, 1), (1, 0), (0, -1), (-1, 0)][a]; n = V(c, 0, s); u = np.cross(YK, n); k.levha(box(-1.55, 1.3, 1.55, 2.9).difference(kemerP(-1.05, 1.05, 0, 1.35, 10)), n * 1.3 + YK * y, u, YK, .46, 'blok', 'blok', 'blok', 1, 1.4)
    silme(k, 3.1, 3.1, y + 2.75, .25, .3); k.torna([(1.75, y + 3.05), (1.62, y + 3.3), (1.35, y + 3.9), (.9, y + 4.4), (.4, y + 4.7), (.12, y + 4.85), (.1, y + 5.3), (.18, y + 5.4), (.04, y + 5.6), (0, y + 6.2)], 'demir', (.8, .95, .95), 20); k.torna([(.12, 1.9), (.34, 1.85), (.42, 1.5), (.58, 1.15), (.62, 1.1), (0, 1.1)], 'pas', (1.1, .9, .6), 12, (0, y, 0)); kutuB(k, -2.6, 2.6, 0, 6, -2.6, 2.6); kutuB(k, -2.2, 2.2, 6, 14.5, -2.2, 2.2); kutuB(k, -1.7, 1.7, 14.5, 21, -1.7, 1.7)
# ------------------------------------------------------------------ Aynalı Çarşı: boydan boya geçilen kapalı çarşı, iki yanı kemerli dükkânlar
def aynaliCarsi(k):
    L, w, g, H = 31.0, 12.0, 2.6, 5.4; zeminKat(k, w, L); n = 7; ad = (L - 1) / n; R = (1.08, .94, .74)
    for s in (-1, 1): # dış duvar
        a, b = ((s * (w / 2 - .22), s * (L / 2)), (s * (w / 2 - .22), -s * L / 2)); P_ = [(.5 + (i + .5) * ad - .5, .5 + (i + .5) * ad + .5, 1.9, 3.3) for i in range(n)]; o, u, W = duvar(k, a, b, 0, 4.2, P_, [[(7.2, 4.3), (7.6, 2.4), (9.4, 1.5), (11.4, 2.8), (11.8, 4.3)]] if s > 0 else None, .44, tohum=81 + s, dok=.35, renk=R); [pencere(k, o, u, q, .44, .4) for q in P_ if W.buffer(.1).contains(box(q[0], q[2], q[1], q[3]).exterior)]
        a, b = ((s * g, -s * (L / 2 - .5)), (s * g, s * (L / 2 - .5))); K = [((i + .5) * ad - 1.35, (i + .5) * ad + 1.35, .1, 3.35, 'k') for i in range(n)]; o, u, W = duvar(k, a, b, 0, H, K, None, .42, 'blok', 'siva', .22, tohum=83 + s, renk=R)
        for i, q in enumerate(K): kemerTas(k, o + u * (q[0] + 1.35) + YK * (3.35 - 1.35), u, 1.35, .24, .5, 'blok', 13, ters=np.cross(u, YK)); k.kutu((s * (w / 2 - 1.0), 1.0, (-L / 2 + .5 + (i + .5) * ad)), (.5, .06, ad - .8), 'tahta', None, None, .01, 2) if k.d < 2 else None
        for i in range(n + 1): z = -L / 2 + .5 + i * ad; W = box(0, 0, w / 2 - g - .4, 4.0); k.levha(W, (s * (g + .2), 0, z), (s, 0, 0), (0, 1, 0), .24, 'siva', 'siva', 'moloz', (.9, .86, .78), 2); kutuB(k, s * (g + .2), s * (w / 2 - .2), 0, 4.0, z - .12, z + .12)
        for i in range(n): # tezgâh ve mal
            z = -L / 2 + .5 + (i + .5) * ad
            if i % 3 == 0: k.kutu((s * (g + .9), .55, z + .2), (.7, .9, 1.7), 'kalas', k.tonla(.1), None, .02, 2); kutuB(k, s * (g + .55), s * (g + 1.25), .1, 1.0, z - .65, z + 1.05, 'tahta')
            elif i % 3 == 1: fici(k, .28, .8, (s * (g + 2.4), .1, z + 1)); kup(k, (s * (g + 2.5), .1, z - 1), .7); sandik(k, .9, .5, .6, (s * (g + 1.9), .1, z - .1), .4)
            k.G += [[s * (g + 1.6), .12, z]]
    for s in (-1, 1): # ön yüz: büyük taş kemer, üçgen alınlık, yuvarlak pencere, kitabe
        o, u, W = duvar(k, (-s * w / 2, s * (L / 2 - .25)), (s * w / 2, s * (L / 2 - .25)), 0, 4.2, [(w / 2 - 2.1, w / 2 + 2.1, .1, 4.15, 'k')], None, .5, 'blok', None, tohum=90 + s, renk=(1.06, 1, .92)); z = s * (L / 2 - .25); n_ = V(0, 0, s)
        AL = Polygon([(0, 4.2), (w, 4.2), (w, 4.9), (w / 2 + 3.2, 5.6), (w / 2, 8.2), (w / 2 - 3.2, 5.6), (0, 4.9)]).difference(Point(w / 2, 6.3).buffer(.62)); k.levha(AL, o, u, YK, .5, 'blok', 'moloz', 'blok', (1.06, 1, .92), 1.4); kemerTas(k, o + u * w / 2 + YK * 2.05, u, 2.1, .5, .66, 'blok', 17, ters=n_); kemerTas(k, o + u * w / 2 + YK * 6.3, u, .62, .2, .6, 'blok', 14, 0, 2 * pi, ters=n_)
        k.kutu((0, 5.05, z + s * .27), (2.9, .55, .1), 'atlas', (1.15, 1.12, 1.05), None, .02, 0); k.U[-1][:] = k.U[-1] % 1 * .18 + (ATL['duz'][0] + .01, ATL['duz'][1] + .01)
        for x in (-w / 2 + .35, -2.85, 2.85, w / 2 - .35): k.kutu((x, 2.2, z + s * .3), (.55, 4.3, .2), 'blok', 1.06, None, .03, 1); k.kutu((x, 4.4, z + s * .32), (.75, .22, .3), 'blok', 1.08, None, .03, 0)
    # çatı: sıra sıra ahşap makas, yer yer çökmüş kiremit
    eg = .55; c = 1 / sqrt(1 + eg * eg); Lc = (g + .5) / c; U = unary_union([leke(.3, 5.5, 1.9, 1.7, 5), leke(-1.2, -3, 1.3, 1.9, 8), leke(1.5, -10, 1.4, 1.2, 11)])
    for s in (-1, 1): o = V(s * (g + .5), H - .1, s * L / 2 - s * .2); u = V(0, 0, -s); v = birim(V(-s, eg, 0)); k.kiremit(o, u, v, L - .4, Lc, lambda x, y, o=o, u=u, v=v: U.contains(Point(*(o + u * x + v * y)[[0, 2]])))
    for i in range(n * 2 + 1): z = -L / 2 + .6 + i * (L - 1.2) / (n * 2); k.kalas((-g - .2, H - .05, z), (g + .2, H - .05, z), .15, .18, renk=(.7, .6, .5)); k.kalas((0, H, z), (0, H + g * eg, z), .12, .12, renk=(.7, .6, .5)) if k.d < 2 else None
    for s in (-1, 1): o = V(s * (w / 2 + .35), 4.0, s * L / 2 - s * .1); u = V(0, 0, -s); v = birim(V(-s, .32, 0)); U2 = leke(s * 4.6, -s * 5.5, 1.8, 2.6, 15 + s); k.kiremit(o, u, v, L - .2, (w / 2 + .35 - g - .1) / birim(V(1, .32, 0))[0], lambda x, y, o=o, u=u, v=v, U2=U2: U2.contains(Point(*(o + u * x + v * y)[[0, 2]])))
    for i in range(4): z = -L / 2 + 4.5 + i * 7.4; fener(k, (0, 3.5, z), 1.1, 0, True, 6); k.boru([(0, 4.1, z), (0, H, z)], .008, 'demir', .5, 4)
    k.moloz((-.8, .1, -3), 1.2, 30, yuk=.35); k.moloz((1, .1, 5.6), 1.3, 30, yuk=.4); k.moloz((w / 2 + .6, 0, L / 2 - 9.5), 2.2, 60, yuk=.9)
# ------------------------------------------------------------------ cami: tek kubbe, üç gözlü son cemaat yeri, şerefeli minare
def cami(k, kirik=True):
    w, H = 11.5, 6.2; zeminKat(k, w, w); Rk = (1.04, 1, .93); P = lambda a: (a, a + 1.1, 1.0, 2.9); Q = lambda a: (a, a + 1.0, 3.9, 5.3, 'k'); yn = [P(2.2), P(w - 3.3), Q(2.25), Q(w / 2 - .5), Q(w - 3.25)]
    govde(k, w, w, H, {'o': [(w / 2 - .9, w / 2 + .9, .1, 3.1, 'k')]}, {'o': [P(1.7), P(w - 2.8)], 's': yn, 'l': yn, 'a': yn}, {'s': [[(7.6, H + .1), (7.9, 4.2), (9.2, 3.1), (11.6, 2.5), (11.6, H + .1)]]} if kirik else {}, 101, .06, Rk, 'blok', None, kalin=.8, h1=9); silme(k, w, w, H - .15, .3, .4)
    k.torna([(5.35, H + .1), (5.35, H + 1.3), (5.55, H + 1.35), (5.55, H + 1.6), (5.3, H + 1.65)], 'blok', 1, 16); dome = [(5.3 * cos(t), H + 1.6 + 4.1 * sin(t)) for t in np.linspace(0, pi / 2, 10 if k.d == 0 else 6)]; k.torna(dome, 'demir', (.72, .80, .84), 32); k.torna([(r * .965, y - .12) for r, y in dome][::-1], 'siva', 1.05, 24); k.torna([(0, 0), (.16, .05), (.2, .25), (.1, .45), (.14, .6), (.03, .8), (.03, 1.2), (0, 1.3)], 'pas', (1.4, 1.1, .6), 10, (0, H + 5.65, 0))
    k.levha(box(-w / 2 + .1, -w / 2 + .1, w / 2 - .1, w / 2 - .1).difference(Point(0, 0).buffer(5.15)), (0, H, 0), (1, 0, 0), (0, 0, 1), .25, 'doseme', 'siva', 'blok', .95, 2, n_ters=True); kutuB(k, -5.4, 5.4, H, H + 3.2, -5.4, 5.4); kutuB(k, -3.6, 3.6, H + 3.2, H + 5.4, -3.6, 3.6)
    z = w / 2 + 3.4 # son cemaat yeri
    k.kutu((0, .0, w / 2 + 1.9), (w, .3, 3.9), 'doseme', .95, None, .03, 0); kat(k, -w / 2, w / 2, w / 2, w / 2 + 3.85, .15); W = box(-w / 2, 3.0, w / 2, 4.9); g = (w - .5) / 3
    for i in range(3): W = W.difference(kemerP(-w / 2 + .25 + i * g + .25, -w / 2 + .25 + (i + 1) * g - .25, 2, 3.0 + .0 * i, 12).buffer(0)) if i >= 0 else W
    k.levha(W, (0, 0, z), (1, 0, 0), (0, 1, 0), .5, 'blok', 'blok', 'blok', Rk, 1.4); kutuB(k, -w / 2, w / 2, 4.5, 4.9, z - .25, z + .25)
    for i in range(4): x = -w / 2 + .25 + i * g; x = min(max(x, -w / 2 + .3), w / 2 - .3); k.torna([(.34, 0), (.34, .22), (.25, .32), (.23, 1.6), (.21, 2.6), (.3, 2.75), (.4, 2.9), (.4, 3.1)], 'blok', 1.05, 14, (x, .15, z)); kutuB(k, x - .25, x + .25, 0, 3.1, z - .25, z + .25)
    for i in range(3): x = -w / 2 + .25 + (i + .5) * g; k.torna([(1.85 * cos(t), 4.95 + 1.25 * sin(t)) for t in np.linspace(0, pi / 2, 6)], 'demir', (.72, .80, .84), 16, (x, 0, w / 2 + 1.75))
    k.levha(box(-w / 2, w / 2, w / 2, z + .25), (0, 4.88, 0), (1, 0, 0), (0, 0, 1), .16, 'doseme', 'siva', 'blok', .95, 2, n_ters=True)
    x, zz = w / 2 + 1.1, w / 2 - 1.2 # minare
    k.kutu((x, 2.6, zz), (2.3, 5.4, 2.3), 'blok', 1, None, .05, 1); m = 12; k.torna([(1.15, 5.3), (.92, 6.6), (.9, 15.2), (1.0, 15.3), (1.1, 15.7), (1.35, 16.0), (1.45, 16.25)], 'blok', 1.02, m, (x, 0, zz)); k.torna([(1.45, 16.25), (0, 16.25)], 'doseme', 1, m, (x, 0, zz)); k.torna([(1.42, 16.25), (1.42, 17.15), (1.32, 17.15), (1.32, 16.25)], 'blok', 1.05, m, (x, 0, zz)); k.torna([(.74, 16.25), (.72, 19.4), (.95, 19.5), (.95, 19.62), (.55, 21.4), (.0, 24.4)], 'blok', 1.02, m, (x, 0, zz)); k.torna([(.98, 19.6), (.57, 21.4), (0, 24.6)], 'demir', (.7, .78, .82), m, (x, 0, zz)); k.torna([(0, 0), (.1, .05), (.05, .3), (.1, .5), (0, .9)], 'pas', (1.4, 1.1, .6), 8, (x, 24.5, zz)); kutuB(k, x - 1.15, x + 1.15, 0, 5.3, zz - 1.15, zz + 1.15); kutuB(k, x - .8, x + .8, 5.3, 24, zz - .8, zz + .8)
    k.levha(box(-1.6, .1, 1.6, 4.0).difference(kemerP(-.8, .8, .1, 2.2, 10)), (0, 0, -w / 2 + .95), (1, 0, 0), (0, 1, 0), .3, 'siva', None, 'blok', (1.1, 1.06, .98)); k.levha(box(-w / 2 + .9, -w / 2 + .9, w / 2 - .9, w / 2 - .9), (0, .115, 0), (1, 0, 0), (0, 0, 1), .03, 'branda', None, 'branda', (1.1, .42, .34), 2, n_ters=True)
    k.G += [[-3, .14, 2], [3, .14, -2], [0, .14, 0], [-3, .2, w / 2 + 2], [3, .2, w / 2 + 2]]
    if kirik: k.moloz((w / 2 + .2, 0, -4.2), 2.6, 90, yuk=1.2, bo=(.2, .7)); kutuB(k, w / 2 - 1, w / 2 + 1.6, 0, .8, -5.5, -3)
# ------------------------------------------------------------------ dükkân sırası: üç göz, kepenk, çizgili tente
def dukkan(k):
    w, d, H = 13.2, 6.2, 3.5; zeminKat(k, w, d); K = [(i * 4.4 + .7, i * 4.4 + 3.7, .1, 2.7) for i in range(3)]; o, u, W = duvar(k, (-w / 2, d / 2 - .22), (w / 2, d / 2 - .22), 0, H, K, None, .44, tohum=111, dok=.3, renk=(1.02, .92, .78)); [sove(k, o, u, q) for q in K]
    for a, b, P_ in (((w / 2 - .22, d / 2 - .44), (w / 2 - .22, -d / 2 + .44), []), ((w / 2, -d / 2 + .22), (-w / 2, -d / 2 + .22), [(1.6, 2.6, .1, 2.2), (6, 7, 1.2, 2.3), (10.4, 11.4, 1.2, 2.3)]), ((-w / 2 + .22, -d / 2 + .44), (-w / 2 + .22, d / 2 - .44), [])): duvar(k, a, b, 0, H, P_, None, .44, tohum=113, dok=.4, renk=(1.0, .9, .78))
    for x in (-2.2, 2.2): k.levha(box(0, 0, d - .8, H - .2).difference(box(3.6, .1, 4.8, 2.3)), (x, 0, d / 2 - .4), (0, 0, -1), (0, 1, 0), .2, 'siva', 'siva', 'moloz', .92, 2); kutuB(k, x - .1, x + .1, 0, H - .2, d / 2 - 4.0, d / 2 - .4); kutuB(k, x - .1, x + .1, 0, H - .2, -d / 2 + .4, d / 2 - 5.2); kutuB(k, x - .1, x + .1, 2.3, H - .2, d / 2 - 5.2, d / 2 - 4.0)
    U = leke(3.4, -.6, 1.6, 1.2, 7); ob = V(-w / 2 - .4, H + .1, d / 2 + .5); v = birim(V(0, .34, -1)); k.kiremit(ob, (1, 0, 0), v, w + .8, (d + 1.0) / abs(v[2]), lambda x, y: U.contains(Point(*(ob + V(1, 0, 0) * x + v * y)[[0, 2]])))
    for i in range(3):
        x = -4.4 + i * 4.4; c = [(1.15, .5, .42), (.5, .66, .9), (1.1, 1.0, .82)][i]
        if i < 2 or k.d == 2: k.resim('duz', (x - 1.7, 2.35, d / 2 + 1.7), (1, 0, 0), birim(V(0, .55, -1.6)), 3.4, 1.72, 8, 3, lambda a, b: (0, -.10 * sin(a * pi) * (1 - b) - .02 * sin(a * 25), 0), True, c)
        for s in (-1.6, 1.6): k.kalas((x + s, 0, d / 2 + 1.65), (x + s, 2.35, d / 2 + 1.65), .07, .07)
        k.kutu((x - .2, .5, d / 2 + .6), (2.0, .8, .8), 'kalas', k.tonla(.12), None, .02, 0); kutuB(k, x - 1.2, x + .8, 0, .9, d / 2 + .2, d / 2 + 1.0, 'tahta')
        for q in range(5 if k.d == 0 else 2): k.torna([(0, 0), (.15, 0), (.19, .1), (.16, .2), (0, .22)], 'cuval', k.tonla(.2), 8, (x - .9 + q * .36, .9, d / 2 + .55 + k.j(.15)))
        for t in (.0, 1): k.kutu((x - 1.5 + 3.0 * t + (.7 if t else -.7) * .55, 1.45, d / 2 + .05), (.75, 2.5, .05), 'tahta', (.58, .66, .6), None, .01, 1)
        k.G += [[x, .12, 0]]
# ------------------------------------------------------------------ yıkık kale kulesi: 13 m çaplı, bir yanı çökmüş; içine girilir, yarım kattan mazgala çıkılır
def kaleKule(k, R=6.4, th=121, H=12.5, cok=2.2):
    n = 18; kl = 1.5; y1 = 4.6; r = random.Random(th); Y = []
    for i in range(n): a = (i + .5) / n * 2 * pi; da = abs((a - cok + pi) % (2 * pi) - pi); Y.append(H * (.16 + .84 * np.clip((da - .35) / 1.15, 0, 1) ** .7) + r.uniform(-.5, .4))
    kp = int(((pi * 1.5 - .0) % (2 * pi)) / (2 * pi) * n) % n; Rm_ = R + .05
    for i in range(n):
        a0, a1 = i / n * 2 * pi, (i + 1) / n * 2 * pi; p, q = V(cos(a0) * R, 0, sin(a0) * R), V(cos(a1) * R, 0, sin(a1) * R); L = np.linalg.norm(q - p); u = (q - p) / L; ya, yb = (Y[i] + Y[i - 1]) / 2, (Y[i] + Y[(i + 1) % n]) / 2; dis = birim((p + q) / 2); iy = lambda P_, s=1: P_
        W = Polygon([(0, -1.2), (L, -1.2), (L, yb)] + [(L * (1 - t), ya + (yb - ya) * (1 - t) + r.uniform(-.35, .35)) for t in (.25, .5, .75)] + [(0, ya)]).buffer(0); kapi_ = i == kp
        if kapi_: W = W.difference(kemerP(L / 2 - .85, L / 2 + .85, 0, 1.8, 10))
        elif i % 3 == 1 and Y[i] > 7: W = W.difference(box(L / 2 - .18, y1 + 1.0, L / 2 + .18, y1 + 2.4)).difference(box(L / 2 - .18, 1.4, L / 2 + .18, 2.7))
        sg = np.sign(np.cross(u, YK) @ dis); o = p - dis * kl / 2; k.levha(W, o, u, YK, kl, 'blok' if sg > 0 else 'moloz', 'moloz' if sg > 0 else 'blok', 'moloz', (1.02, 1, .95), 1.5)
        m = (p + q) / 2 - dis * kl / 2; h = min(ya, yb); e = .95
        if kapi_: kutuB(k, m[0] - e, m[0] + e, 2.6, h, m[2] - kl / 2, m[2] + kl / 2); continue
        for t in (.25, .75): c = p + (q - p) * t - dis * kl / 2; kutuB(k, c[0] - .72, c[0] + .72, 0, max(.6, h), c[2] - .72, c[2] + .72)
        if Y[i] > H * .9: k.kutu(p + (q - p) * .5 - dis * .35 + YK * (h + .5), (L * .55, 1.0, .7), 'blok', k.tonla(.1), np.column_stack([u, YK, np.cross(u, YK)]), .03, 0)
    k.torna([(R + .5, -1.2), (R + .2, 1.0), (R + .02, 1.2)], 'blok', .98, 36); k.levha(Point(0, 0).buffer(R - kl + .1), (0, .06, 0), (1, 0, 0), (0, 0, 1), .1, 'doseme', None, 'doseme', .85, 2, n_ters=True); kat(k, -3.4, 3.4, -3.4, 3.4, .1); kat(k, -1, 1, -R - .4, -3.3, .1)
    ri = R - kl; D = Point(0, 0).buffer(ri + .15).intersection(box(-9, -9, 9, 9)).difference(Polygon(puruzlu([(0, 0), (cos(cok - 1.25) * 9, sin(cok - 1.25) * 9), (cos(cok) * 14, sin(cok) * 14), (cos(cok + 1.25) * 9, sin(cok + 1.25) * 9), (0, 0)], .3, .5, th)).buffer(0)) # yarım ahşap kat
    sol = sin(cok) < 0 # çökük yan −z'deyse merdiven öbür duvarın dibinden çıkar
    mx0, mx1, mz0, mz1 = (-3.1, -1.9, 1.9, -2.5) if sol else (1.9, 3.1, 1.9, -2.5); D = D.difference(box(mx0 - .05, mz1, mx1 + .05, mz0)); k.levha(D, (0, y1 - .04, 0), (1, 0, 0), (0, 0, 1), .08, 'tahta', 'tahta', 'kalas', (.85, .78, .7), 2, n_ters=True)
    for a, b, c, e in izgaraB(D, .5): kat(k, a, b, c, e, y1)
    for a, b, c, e in izgaraB(D.difference(box(mx0 - .35, mz1 - .1, mx1 + .35, mz0 + .1)), .5): kutuB(k, a, b, y1 - .22, y1 - .05, c, e, 'tahta') # merdiven boşluğunda baş çarpmasın
    kat(k, mx0 - .05, mx1 + .05, mz1 - .6, mz1 + .02, y1)
    merdivenIc(k, mx0, mx1, mz0, mz1, .1, y1); [k.kalas((mx1 + .1 if sol and z > -3 else -ri, y1 - .16, z), (ri if z < -3 else 1.0 if sol else mx0 - .1, y1 - .16, z), .2, .22) for z in (-3.6, -2.2, -.8)]
    c = V(cos(cok), 0, sin(cok)); k.moloz(tuple(c * (R + 1.2)), 4.2, 170, bo=(.25, .95), yuk=1.9); k.moloz(tuple(c * (R - 2.6)), 2.0, 40, bo=(.2, .6), yuk=.7); [k.tas(tuple(c * q + V(k.j(1.8), .4, k.j(1.8))), (1.3, .9, 1.0), 'blok') for q in (R + .5, R + 2, R + 3.4)]; kutuB(k, c[0] * (R + .6) - 1.8, c[0] * (R + .6) + 1.8, 0, 1.0, c[2] * (R + .6) - 1.8, c[2] * (R + .6) + 1.8)
    for i in range(5 if k.d < 2 else 2): a = cok + pi + k.j(1.3); k.yaprak('sarmasik', V(cos(a) * (R + .06), k.r.uniform(3, 8), sin(a) * (R + .06)), V(-sin(a), 0, cos(a)), YK, 2.0, 2.2, .9)
    k.G += [[0, .12, 0], [-1.5, .12, -1.5], *([[.2, y1, 2.5], [-.9, y1, 3]] if sol else [[-2, y1, -2], [0, y1, -3]])]
# ------------------------------------------------------------------ küçükler
def mezar(k): # 1915 şehitliği: sade mezar taşları
    for i in range(6):
        x, z = (i % 3 - 1) * 1.7, (i // 3) * 2.6 - 1.3
        with k.it(x, 0, z, k.j(.08), k.j(.09), k.j(.06)): k.levha(Polygon([(-.24, -.2), (.24, -.2), (.26, .85), (.14, 1.02), (0, 1.12), (-.14, 1.02), (-.26, .85)]), (0, 0, 0), (1, 0, 0), (0, 1, 0), .11, 'blok', 'blok', 'blok', (1.12, 1.1, 1.04))
        [k.tas((x + s * .42, .08, z + .3 + t * .42), (.34, .22, .36), 'kaya', (1.2, 1.1, .95)) for s in (-1, 1) for t in range(4 if k.d == 0 else 2)]; kutuB(k, x - .28, x + .28, 0, 1.0, z - .1, z + .1)
def seyrek(f, q=1.4):
    """şehirde yüz kadar yapı yan yana durur: kiremit biraz iri, üçgen sayısı yarıya yakın"""
    def g(k): k.kirOl = q; f(k)
    return g
U = 640
MODEL = {'SaatKulesi': dict(f=saatKulesi, uz=1100), 'AynaliCarsi': dict(f=aynaliCarsi, uz=760), 'Cami': dict(f=cami, uz=1100), 'CumbaliEv1': dict(f=cumbaliEv, uz=U), 'CumbaliEv2': dict(f=lambda k: cumbaliEv(k, 64, (.98, .70, .58)), uz=U), 'CumbaliEv3': dict(f=lambda k: cumbaliEv(k, 67, (.74, .86, .94), False, 10.4), uz=U), 'CumbaliEvYikik': dict(f=lambda k: cumbaliEv(k, 69, (1.0, .93, .80), True), uz=U),
 'Konak': dict(f=konak, uz=760), 'KonakYikik': dict(f=lambda k: konak(k, True, 76), uz=760), 'Dukkan': dict(f=dukkan, uz=520), 'KaleKule': dict(f=kaleKule, uz=900), 'KaleKule2': dict(f=lambda k: kaleKule(k, 6.0, 131, 8.5, 5.4), uz=800), 'Mezar': dict(f=mezar, uz=160)}

for a_ in MODEL: MODEL[a_]['f'] = seyrek(MODEL[a_]['f'])
