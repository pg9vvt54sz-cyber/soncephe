"""Binilen zırhlı ganbot (1915), döner kuleler, toplar; tünel ağzındaki roketatar, bomba sandığı, elle doldurulan siper havanı.
Gemi çizim ekseni: pruva +x, sancak +z; `gemiye` sarmalayıcısı oyunun yönüne çevirir (pruva +z). Su hattı y = 0. Ölçüler Gelistirme/WebOyun/gemiolcu15.js ile aynıdır."""
from m_ortak import *
from m_iskele import sandal
GRI = (1.0, 1.04, 1.07); KGRI = (.66, .69, .73); AGRI = (1.08, 1.12, 1.14); KIR = (.46, .21, .17); SIY = (.13, .13, .14); UST = (1.18, 1.14, 1.06); BEZ = (1.06, 1.02, .92); PRC = (1.25, .98, .52)
L, B, SU = 66., 6.2, 2.7 # boy, yarım genişlik, çektiği su
def gemiye(f):
    def g(k):
        with k.it(0, 0, 0, -pi / 2): f(k)
    return g
carp = lambda c, t: tuple(np.array(c) * t)
yum = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(min(1, max(0, (x - a) / (b - a))))
def guv(t): return 3.2 + 1.55 * max(0, (t - .55) / .45) ** 1.7 + .35 * max(0, (.2 - t) / .2) ** 1.5 # güverte yüksekliği
def gx(x): return guv((x + L / 2) / L)
def teknep(t, y):
    """tekne yüzeyi: (x, yarım genişlik)"""
    a = max(0, (t - .64) / .36); k = max(0, (.24 - t) / .24); al = max(0, (.3 - y) / 3.0)
    p = max(0, cos(min(1, a) * pi / 2)) ** (.66 + .42 * min(1, al)) * max(0, 1 - k ** (2.7 - 1.5 * min(1, al))) ** .55; u = sqrt(max(0, 1 - min(1, al) ** 2.5)) * .93 + .07 if y < .3 else 1 - .013 * max(0, y - 1.2)
    if a > .5: u += .05 * max(0, y - 2) * (a - .5) * 2 # baş kaşı
    x = -L / 2 + L * t; s = yum(.84, 1, t); x += s * (1.25 * math.exp(-((y + 1.0) / 1.0) ** 2) - .16 * max(0, y)); s = max(0, (.17 - t) / .17) ** 1.4; x += s * max(0, 2.1 - y) * 1.35; return x, max(.035, B * p * u)
def levhaSira(k, n, Y0, Y1, kay, renk, kat_='demir', s=1, t0=0., t1=1., yuk=None):
    """teknenin bir levha sırası (iki kenarı t'ye göre yükselir)"""
    P = []; U = []; C = []; T = []; du = (Y1(.5) * 3.7 + s * 1.9) % 1; dv = (Y1(.5) * 1.3) % 1 # sıralar aynı hizada yinelenmesin
    for i in range(n + 1):
        t = t0 + (t1 - t0) * i / n
        for j, yy in enumerate((Y0(t), Y1(t))): x, b = teknep(t, yy); P.append((x, yy, s * (b + kay))); U.append((x / 5.2 + du, yy / 5.2 + dv)); C.append(renk(x, yy, j) if callable(renk) else renk)
    P = np.array(P)
    for i in range(n): a = i * 2; T += [(a, a + 1, a + 3), (a, a + 3, a + 2)]
    T = np.array(T); nn = np.cross(P[T[:, 1]] - P[T[:, 0]], P[T[:, 2]] - P[T[:, 0]]); N = np.zeros_like(P); [np.add.at(N, T[:, c], nn) for c in range(3)]
    if (N[:, 2] * s).sum() < 0: N = -N; T = T[:, ::-1]
    b = len(k.C); k.ham(P, N, U, T, kat_, 1); k.C[b] = np.array(C, float)
def tekne(k):
    n = (44, 20, 11)[k.d]; kn = (.96, 0)
    YS = [-2.7, -2.35, -1.7, -.9, 0., .32, .62] if k.d == 0 else [-2.7, -1.7, 0., .32, .62] if k.d == 1 else [-1.2, .0, .5]; UY = (.27, .56, .80, 1.) if k.d == 0 else (.5, 1.) if k.d == 1 else (1.,); r = k.r
    lk = [(r.uniform(-30, 31), r.uniform(.3, 1.1), r.uniform(.25, 1)) for _ in range(34)]
    def boya(x, y, j): # akıntı pası ve tuz izi
        v = np.array(GRI, float); q = sum(g * max(0, 1 - abs(x - a) / w) * (.25 + .75 * max(0, 1 - y / 3.6)) for a, w, g in lk); q = min(.62, q * .5); return v * (1 - q) + np.array((.50, .33, .22)) * q
    for s in (-1, 1):
        for i in range(len(YS) - 1): a, b = YS[i], YS[i + 1]; levhaSira(k, n, lambda t, a=a: a, lambda t, b=b: b, 0, KIR if b < .4 else SIY, 'demir', s)
        alt = lambda t: YS[-1]
        for i, u in enumerate(UY):
            ust = lambda t, u=u: YS[-1] + (guv(t) - YS[-1]) * u; kay = (.012 if i % 2 == 0 else .007) if k.d == 0 else 0; levhaSira(k, n, alt, ust, kay, boya, 'demir', s)
            if k.d == 0: levhaSira(k, n, lambda t, f=alt: f(t) - .012, lambda t, f=alt: f(t) + .012, .017, carp(GRI, .62), 'demir', s) # bindirme çizgisi
            alt = ust
        if k.d == 0:
            # düşey ek yerleri ve perçinler
            for i in range(1, 22):
                t = i / 22.; X = lambda y, dx=0, q=.022: (lambda a: (a[0] + dx, y, s * (a[1] + q)))(teknep(t, y)); yt = guv(t); P = []; Ys = [.66 + (yt - .7) * j / 4 for j in range(5)]
                for dx in (-.1, .1): P += [X(y, dx) for y in Ys]
                P = np.array(P); T = []
                for j in range(4): T += [(j, j + 1, j + 6), (j, j + 6, j + 5)]
                T = np.array(T); nz = np.tile(V(0, 0, s), (10, 1)); T = T if np.cross(P[T[0, 1]] - P[T[0, 0]], P[T[0, 2]] - P[T[0, 0]])[2] * s > 0 else T[:, ::-1]; k.ham(P, nz, P[:, :2] / 2.4, T, 'demir', carp(GRI, 1.08))
                for dx in (-.06, .06):
                    for j in range(7): percin(k, X(.78 + (yt - .95) * j / 6, dx, .022), V(0, 0, s))
            for i in range(4, 80): t = i / 84.; x, b = teknep(t, guv(t) - .2); percin(k, (x, guv(t) - .2, s * (b + .03)), V(0, 0, s))
        # lombozlar
        if k.d < 2:
            for x in (-27.5, -24.5, -12, -9, -6, -3, 0, 3, 6, 9, 12, 21, 24): t = (x + L / 2) / L; y = 1.95; _, b = teknep(t, y); lomboz(k, (x, y, s * (b + .02)), V(0, 0, s), .19)
        # kuşak zırhı
        levhaSira(k, max(4, n // 2), lambda t: .34, lambda t: 1.28, .10, carp(GRI, .93), 'demir', s, .16, .84)
        if k.d < 2: levhaSira(k, n // 2, lambda t: 1.28, lambda t: 1.30, .05, carp(GRI, 1.15), 'demir', s, .16, .84)
        # küpeşte
        R = [(lambda a: (a[0], guv(t), s * a[1]))(teknep(t, guv(t))) for t in [i / n for i in range(n + 1)]]; k.boru(R, .09, 'demir', carp(GRI, .85), 5)
        # yalpa omurgası, çapa, zincir loçası
        if k.d < 2:
            t = .90; x, b = teknep(t, 3.1); d = V(.35, .1, s); d = birim(d); k.torna([(.34, 0), (.42, .05), (.34, .12), (.2, .06), (.18, -.2)], 'demir', KGRI, 14, (x, 3.1, s * (b + .0)), taban(d)); capa(k, (x + .12, 2.75, s * (b + .17)), s)
            k.kalas((-10, -2.0, s * 5.0), (12, -2.0, s * 5.0), .5, .06, 'demir', KIR, 0) if k.d == 0 else None
    # dümen ve pervaneler
    if k.d < 2:
        k.kutu((-27.6, -1.5, 0), (2.2, 2.1, .16), 'demir', KIR, None, .05)
        for s in (-1, 1): k.boru([(-20, -1.4, s * 2.0), (-26.4, -1.5, s * 1.9)], .14, 'demir', KIR, 6); [k.kutu((-26.3, -1.5 + cos(a) * .55, s * 1.9 + sin(a) * .55), (.1, .75, .36), 'pas', PRC, rot(0, 0, 0) @ np.array([[1, 0, 0], [0, cos(a), -sin(a)], [0, sin(a), cos(a)]]) @ rot(.6), .02) for a in (0, 2.09, 4.19)]
    # güverte: boyuna tahta, kenarda sac oluk
    T = [i / n for i in range(n + 1)]; yan = (-1, -.5, 0, .5, 1) if k.d < 2 else (-1, 0, 1)
    for ic, kat_, c in ((1, 'demir', carp(KGRI, .8)), (.94, 'tahta', UST)) if k.d < 2 else ((1, 'tahta', UST),):
        P = []; U = []; I = []
        for t in T:
            x, b = teknep(t, guv(t))
            for q in yan: z = q * max(.0, b - (0 if ic == 1 else .32)); P.append((x, guv(t) - .05 + (1 - q * q) * .07 + (0 if ic == 1 else .012), z)); U.append((z / 1.5, x / 1.5) if kat_ == 'tahta' else (x / 2.4, z / 2.4))
        m = len(yan)
        for i in range(n):
            for j in range(m - 1): a = i * m + j; I += [(a, a + 1, a + m + 1), (a, a + m + 1, a + m)]
        k.ham(P, np.tile(V(0, 1, 0), (len(P), 1)), U, I, kat_, c)
        A = np.array(I); Pn = np.array(P); q = np.cross(Pn[A[:, 1]] - Pn[A[:, 0]], Pn[A[:, 2]] - Pn[A[:, 0]])[:, 1].sum()
        if q < 0: k.I[-1] = k.I[-1][:, ::-1]
def percin(k, p, n, r=.032):
    if k.d: return
    R = taban(n); p = V(*p); Q = [p + R[:, 0] * cos(a) * r + R[:, 2] * sin(a) * r for a in (0, pi / 2, pi, 3 * pi / 2)] + [p + n * r * .8]; T = np.array([(0, 1, 4), (1, 2, 4), (2, 3, 4), (3, 0, 4)]); Q = np.array(Q); nn = np.cross(Q[1] - Q[0], Q[4] - Q[0]); T = T if nn @ (Q[0] - p + n * .01) > 0 else T[:, ::-1]; N = np.array([birim(q - p + n * .02) for q in Q[:4]] + [n]); k.ham(Q, N, np.zeros((5, 2)) + .3, T, 'demir', carp(GRI, 1.06))
def lomboz(k, c, n, r=.2, renk=None):
    R = taban(V(*n)); k.torna([(r, 0), (r * 1.35, .0), (r * 1.35, .05), (r, .05)] if k.d == 0 else [(r * 1.35, .03), (r, .03)], 'demir', renk or carp(GRI, .72), 10, c, R)
    b = len(k.P); k.torna([(r * 1.02, .02), (0, .02)], 'atlas', (.5, .6, .66), 10, c, R); a = ATL['cam']; k.U[b][:] = (a[0] + .03, a[1] + .05)
def capa(k, c, s):
    with k.it(*c): R = .07; k.boru([(0, .35, 0), (0, -.75, .0)], R, 'demir', SIY, 6); k.boru([(-.5, -.35, s * .05), (-.32, -.72, s * .05), (0, -.82, s * .05), (.32, -.72, s * .05), (.5, -.35, s * .05)], [.03, .09, .11, .09, .03], 'demir', SIY, 6); [k.kutu((q * .42, -.48, s * .06), (.2, .3, .1), 'demir', SIY, rot(0, 0, q * .5), .03) for q in (-1, 1)]
def korkuluk(k, Y, h=1.0, tel=3, bosluk=(), bez=False, adim=1.7, renk=None):
    """Y: taban çizgisi; dikmeler ve gergi telleri. bosluk: çizgi boyunca (s0, s1) açıklıklar"""
    Y = [V(*p) for p in Y]; S = [0]; [S.append(S[-1] + np.linalg.norm(b - a)) for a, b in zip(Y[:-1], Y[1:])]; T = S[-1]; c = renk or AGRI
    def at(s):
        i = max(0, min(len(S) - 2, int(np.searchsorted(S, s, 'right')) - 1)); u = (s - S[i]) / max(1e-6, S[i + 1] - S[i]); return Y[i] + (Y[i + 1] - Y[i]) * u
    n = max(1, round(T / (adim if k.d == 0 else adim * 2.2 if k.d == 1 else adim * 5))); Q = [T * i / n for i in range(n + 1)]; kes = lambda a, b: any(a < q[1] and b > q[0] for q in bosluk)
    for s in Q:
        if kes(s - .01, s + .01): continue
        p = at(s); k.boru([p, p + V(0, h, 0)], .024 if k.d == 0 else .04, 'demir', c, 4, False)
    for a, b in zip(Q[:-1], Q[1:]):
        if kes(a, b): continue
        p, q = at(a), at(b)
        for j in range(tel if k.d == 0 else 1 if k.d == 2 else 2): y = h * (j + 1) / (tel if k.d == 0 else 1 if k.d == 2 else 2); k.boru([p + V(0, y, 0), q + V(0, y, 0)], (.02 if j == tel - 1 else .011) * (1, 1.6, 2.4)[k.d], 'demir', c, 3, False)
        if bez: u = q - p; l = np.linalg.norm(u); u = u / l; k.levha(box(0, .06, l, h - .03), p, u, V(0, 1, 0), .02, 'branda', 'branda', None, BEZ)
def govdeK(k, pol, y0, y1, renk, dam=None, kat_dam='demir', dik=True, ust=1.0, cev=1.5):
    """çokgen planlı sac yapı: duvar levhaları, ek yeri çıtaları, perçin"""
    C = list(pol.exterior.coords)[:-1]; C = C if Polygon(C).exterior.is_ccw else C[::-1]; cx, cz = pol.centroid.x, pol.centroid.y; m = len(C)
    for i in range(m):
        a, b = V(C[i][0], y0, C[i][1]), V(C[(i + 1) % m][0], y0, C[(i + 1) % m][1]); l = np.linalg.norm(b - a); n = birim(V((b - a)[2], 0, -(b - a)[0])); n = n if n @ (a - V(cx, y0, cz)) > 0 else -n; a2, b2 = [V(cx + (p[0] - cx) * ust, y1, cz + (p[2] - cz) * ust) for p in (a, b)]; P = np.array([a, b, b2, a2]); T = np.array([(0, 1, 2), (0, 2, 3)]); T = T if np.cross(P[1] - P[0], P[2] - P[0]) @ n > 0 else T[:, ::-1]; nn = birim(np.cross(P[T[0, 1]] - P[T[0, 0]], P[T[0, 2]] - P[T[0, 0]])); o = k.r.random(); k.ham(P, np.tile(nn, (4, 1)), [(o, y0 / 2.4), (o + l / 2.4, y0 / 2.4), (o + l / 2.4, y1 / 2.4), (o, y1 / 2.4)], T, 'demir', carp(renk, 1 + k.j(.03)))
        if k.d == 0 and dik:
            q = max(1, round(l / cev))
            for j in range(q):
                s = (j + .5) / q; p = a + (b - a) * s; r = a2 + (b2 - a2) * s; k.kalas(p + nn * .008, r + nn * .008, .11, .02, 'demir', carp(renk, .92), 0, atan2(0, 1)) if 0 else None; R = np.column_stack([birim(b - a), birim(r - p), nn]); k.kutu((p + r) / 2 + nn * .008, (.12, np.linalg.norm(r - p), .016), 'demir', carp(renk, .93), R, 0)
                for h in np.linspace(.12, .9, 6): percin(k, p + (r - p) * h + nn * .016, nn, .024)
    if dam is not None: k.levha(pol if ust == 1 else Polygon([(cx + (x - cx) * ust, cz + (z - cz) * ust) for x, z in C]), (0, y1, 0), (1, 0, 0) if kat_dam != 'tahta' else (1, 0, 0), (0, 0, 1), .05, kat_dam, None, 'demir' if k.d < 2 else None, dam, None, n_ters=True)
def tahtaDam(k, pol, y, kalin=.1, renk=UST):
    """boyuna tahta kaplı platform (alt yüzü sac)"""
    P2 = Polygon([(z, x) for x, z in pol.exterior.coords]).buffer(0); k.levha(P2, (0, y, 0), (0, 0, 1), (1, 0, 0), kalin, 'tahta', 'demir', 'demir', renk, None, ren2=KGRI)
sekizgen = lambda x0, x1, w, p=.8: Polygon([(x0 + p, -w), (x1 - p, -w), (x1, -w + p), (x1, w - p), (x1 - p, w), (x0 + p, w), (x0, w - p), (x0, -w + p)])
def kapi(k, c, n, h=1.75, w=.72):
    """su geçirmez sac kapı"""
    if k.d == 2: return
    n = V(*n); u = np.cross(V(0, 1, 0), n); R = np.column_stack([u, V(0, 1, 0), n]); c = V(*c); k.kutu(c + V(0, h / 2, 0) + n * .03, (w, h, .05), 'demir', carp(KGRI, .9), R, .02)
    if k.d == 0: [k.kutu(c + V(0, h * y, 0) + u * s * (w / 2 - .02) + n * .065, (.16, .05, .03), 'demir', KGRI, R, 0) for y in (.15, .5, .85) for s in (-1, 1)]; k.boru([c + V(0, h * .5 + .12 * sin(a), 0) + u * .12 * cos(a) + n * .09 for a in [i * pi / 4 for i in range(8)]], .012, 'demir', AGRI, 4, kapali=True)
def merdivenD(k, a, b, w=.5, renk=None):
    """dik gemi merdiveni"""
    if k.d == 2: return
    a, b = V(*a), V(*b); L_ = np.linalg.norm(b - a); d = birim(b - a); u = birim(np.cross(d, V(0, 1, 0) if abs(d[1]) < .9 else V(0, 0, 1))) * w / 2; c = renk or KGRI; [k.boru([a + s * u, b + s * u], .025, 'demir', c, 4, False) for s in (-1, 1)]; n = int(L_ / (.3 if k.d == 0 else .6)); [k.boru([a + d * L_ * (i + .5) / n - u, a + d * L_ * (i + .5) / n + u], .016, 'demir', c, 4, False) for i in range(n)]
def manika(k, x, y, z, h=1.5, r=.26, yon=0):
    """hava manikası"""
    with k.it(x, y, z, yon): k.boru([(0, 0, 0), (0, h * .72, 0), (.04, h * .9, 0), (.2, h * 1.05, 0), (.42, h * 1.08, 0)], [r, r, r * 1.08, r * 1.45, r * 1.75], 'demir', AGRI, 10, False); k.torna([(r * 1.72, 0), (r * 1.1, -.12), (0, -.2)], 'demir', (.42, .16, .12), 10, (.42, h * 1.08, 0), taban(V(1, 0, 0))); k.torna([(r * 1.25, 0), (r * 1.25, .1), (r, .12)], 'demir', KGRI, 10)
def baca(k, x, y0, y1, r=1.18):
    k.torna([(r * 1.34, 0), (r * 1.34, 1.1), (r * 1.12, 1.6)], 'demir', GRI, 18, (x, y0, 0)); h = y1 - y0; k.torna([(r, 0), (r, h * .35), (r * .985, h - .5), (r * 1.09, h - .42), (r * 1.09, h - .1), (r * 1.0, h), (r * .84, h), (r * .82, h - 1.6)], 'demir', AGRI, 20, (x, y0, 0)); k.torna([(r * 1.012, h * .84), (r * 1.008, h - .5)], 'demir', SIY, 20, (x, y0, 0)); k.torna([(r * .83, h - 1.4), (0, h - 1.4)], 'demir', (.03, .03, .03), 14, (x, y0, 0))
    if k.d < 2:
        for q in (.3, .47, .64): k.torna([(r * .99, h * q - .05), (r * 1.03, h * q - .04), (r * 1.03, h * q + .04), (r * .99, h * q + .05)], 'demir', carp(AGRI, .8), 20, (x, y0, 0))
        k.boru([(x + r + .16, y0, .25), (x + r + .16, y1 - .2, .25), (x + r + .1, y1 + .35, .25)], .09, 'demir', KGRI, 6); k.boru([(x + r + .14, y0, -.15), (x + r + .14, y1 - .6, -.15)], .06, 'demir', KGRI, 6); merdivenD(k, (x - r - .1, y0 + 1.2, 0), (x - r - .1, y1 - .5, 0), .4)
        for a in (.8, 2.3, 3.95, 5.5): k.boru([(x + cos(a) * r, y0 + h * .72, sin(a) * r), (x + cos(a) * 3.2, y0 + .05, sin(a) * 3.6)], .013 if k.d == 0 else .025, 'demir', .45, 3, False)
    if k.d == 0: # ızgara
        for a in range(4): q = a * pi / 4; k.boru([(x + cos(q) * r * .86, y1, sin(q) * r * .86), (x, y1 + .32, 0), (x - cos(q) * r * .86, y1, -sin(q) * r * .86)], .022, 'demir', SIY, 4, False)
def projektor(k, c, yaw=0, s=1):
    if k.d == 2: return k.kutu((c[0], c[1] + 1, c[2]), (.8, .9, .8), 'demir', KGRI, None, 0)
    with k.it(c[0], c[1], c[2], yaw, olc=s): k.torna([(.22, 0), (.2, .1), (.1, .16), (.09, .55)], 'demir', KGRI, 10); [k.boru([(0, .55, 0), (0, .72, z * .42), (0, 1.02, z * .44)], .035, 'demir', KGRI, 5) for z in (-1, 1)]; R = rot(0, 0, .12) @ taban(V(1, 0, 0)); k.torna([(0, -.34), (.2, -.33), (.34, -.2), (.37, .0), (.37, .24), (.33, .24)], 'demir', AGRI, 14, (0, 1.05, 0), R); b = len(k.P); k.torna([(.34, .2), (.18, .235), (0, .24)], 'atlas', (1.0, 1.05, 1.1), 14, (0, 1.05, 0), R); a = ATL['cam']; k.U[b][:] = (a[0] + .03, a[1] + .05)
def hafifTop(k, c, yaw=0):
    """47 mm'lik seri ateşli top"""
    if k.d == 2: return
    with k.it(c[0], c[1], c[2], yaw):
        k.torna([(.34, 0), (.34, .05), (.16, .12), (.11, .6), (.14, .85), (.14, .95)], 'demir', KGRI, 10); k.boru([(-.75, 1.08, 0), (-.7, 1.08, 0), (-.1, 1.1, 0), (-.08, 1.1, 0), (.6, 1.13, 0), (1.75, 1.18, 0), (1.78, 1.18, 0), (1.9, 1.185, 0)], [.06, .09, .1, .075, .06, .042, .056, .056], 'demir', KGRI, 8); k.boru([(-.6, 1.0, .1), (-.95, .9, .2)], .025, 'demir', PRC, 5)
        if k.d < 2: k.levha(Polygon([(-.55, .62), (.55, .62), (.48, 1.55), (-.48, 1.55)]), (.12, 0, 0), (0, 0, 1), (-.08, 1, 0), .02, 'demir', 'demir', None, GRI)
def filika(k, c, s):
    """matafora üstünde, brandalı filika"""
    with k.it(c[0], c[1], c[2]):
        if k.d < 2: e = k.d; k.d = 1 if e == 0 else 2; sandal(k, 5.4, .84, .62); k.d = e # branda örttüğü için bir kademe sade
        else: k.kutu((0, .25, 0), (5, .8, 1.5), 'tahta', (1.1, 1.08, 1), None, 0)
    if k.d == 2: return
    Q = []; n = 9 if k.d == 0 else 5; P = []; U = []; I = []
    for i in range(n + 1): # branda
        x = -2.35 + 4.5 * i / n; w = .80 * max(.12, sin(pi * (i + .6) / (n + 1.2))) ** .5
        for j in range(5): q = -1 + j / 2; P.append((c[0] + x, c[1] + .68 + .3 * (1 - abs(q) ** 1.5) - (.13 if abs(q) == 1 else 0) + (.02 if i % 2 else 0), c[2] + q * w * 1.05)); U.append((x / 1.4, q * .7))
    for i in range(n):
        for j in range(4): a = i * 5 + j; I += [(a, a + 1, a + 6), (a, a + 6, a + 5)]
    k.agac(P, U, I, 'branda', BEZ, V(c[0], c[1], c[2]))
    for x in (-2.0, 2.0): k.boru([(c[0] + x, c[1] - 1.0, c[2] - s * 1.0), (c[0] + x, c[1] + 1.4, c[2] - s * 1.05), (c[0] + x, c[1] + 2.0, c[2] - s * .7), (c[0] + x, c[1] + 2.2, c[2] + s * .0)], [.08, .075, .06, .05], 'demir', KGRI, 6); k.halat([(c[0] + x, c[1] + 2.18, c[2]), (c[0] + x, c[1] + .9, c[2])], .03); [k.kutu((c[0] + x, c[1] + y, c[2]), (.1, .2, .13), 'kalas', (.9, .8, .6), None, .02) for y in (1.9, 1.05)] if k.d == 0 else None
    for x in (-1.3, 1.3): k.kutu((c[0] + x, c[1] - .55, c[2]), (.16, .75, 1.2), 'kalas', .85, None, .01)
def kazemat(k, x, s, aci=0):
    """yan kazamat: yarım yuvarlak çıkma, mazgal ve top"""
    y0, z0 = 3.2, 4.05; n = (12, 7, 4)[k.d]; r = 1.35; P = Polygon([(x + cos(i / n * pi) * r, s * (z0 + sin(i / n * pi) * r)) for i in range(n + 1)]); govdeK(k, P if P.exterior.is_ccw else Polygon(list(P.exterior.coords)[::-1]), y0 - .05, 5.5, carp(GRI, 1.03), None, dik=False); d = V(sin(aci), .0, s * cos(aci)); c = V(x, 4.55, s * (z0 + .35))
    k.kutu(c + d * .99, (.95, .72, .1), 'demir', (.1, .1, .11), np.column_stack([np.cross(V(0, 1, 0), d), V(0, 1, 0), d]), 0)
    if k.d == 0: [k.kutu(c + d * 1.0 + V(0, q * .42, 0), (1.2, .1, .16), 'demir', GRI, np.column_stack([np.cross(V(0, 1, 0), d), V(0, 1, 0), d]), .02) for q in (-1, 1)]; [percin(k, (x + cos(i / n * pi) * (r + .005), y, s * (z0 + sin(i / n * pi) * (r + .005))), birim(V(cos(i / n * pi), 0, s * sin(i / n * pi))), .03) for i in range(1, n) for y in (3.4, 5.3)]
    d2 = birim(d + V(0, .05, 0)); k.boru([c + d2 * q for q in (.2, .95, 1.0, 2.0, 2.05, 3.55, 3.57, 3.85)], [.3, .26, .17, .15, .125, .09, .12, .12], 'demir', KGRI, 10); k.torna([(.34, 0), (.3, .12), (0, .14)], 'demir', KGRI, 10, c + d * .98, taban(d))
def ustYapi(k):
    g = GRI; ev = sekizgen(-13, 10.5, 4.05, 1.3); govdeK(k, ev, 3.0, 5.6, g); gd = sekizgen(-14.2, 11.6, 4.75, 1.6); tahtaDam(k, gd, 5.66); C = list(gd.exterior.coords)[:-1]
    for s in (-1, 1):
        for x, a in ((-9.2, -.35), (-1.2, 0), (6.8, .35)): kazemat(k, x, s, a)
        for x in (-11.9, -6.4, -4.1, 1.7, 3.9): lomboz(k, (x, 4.5, s * 4.06), V(0, 0, s), .18) if k.d < 2 else None
        kapi(k, (-5.2, 3.22, s * 4.05), (0, 0, s)); kapi(k, (9.45 - .55, 3.22, s * 4.05), (0, 0, s)) if 0 else None
        if k.d == 0: [k.boru([(x, 3.2, s * 4.62), (x, 5.62, s * 4.62)], .045, 'demir', AGRI, 5, False) for x in (-12, -6.6, -4, 1.5, 4.2, 9)]
        hafifTop(k, (-12.4, 5.72, s * 3.4), s * -2.6 + (0 if s > 0 else 0)); filika(k, (-7.1, 6.75, s * 4.15), s); filika(k, (.2, 6.75, s * 4.15), s)
        merdivenEg(k, (-13.9, 5.66, s * 2.3), (-15.5, 3.3, s * 2.3))
    kapi(k, (-13.0, 3.22, 0), (-1, 0, 0)); kapi(k, (10.5, 3.25, -1.2), (1, 0, 0))
    bos = [(0, .01)]; E = [(x, 5.71, z * .985) for x, z in C + [C[0]]]; korkuluk(k, E, 1.0, 3)
    # baca kaportası, manikalar
    kp = sekizgen(-8.9, 1.5, 1.75, .5); govdeK(k, kp, 5.66, 7.0, carp(g, 1.02), carp(KGRI, 1)); baca(k, -1.3, 7.0, 16.2); baca(k, -6.6, 7.0, 16.2)
    for x, z, h in ((1.9, 2.3, 1.9), (-3.9, 2.4, 2.0), (-9.6, 2.1, 1.8)): [manika(k, x, 5.7, s * z, h, .24, k.r.choice((0, .4, -.5)) * s) for s in (-1, 1)] if k.d < 2 or x == -3.9 else None
    if k.d == 0: [k.kutu((x, 7.05, z), (1.1, .12, .7), 'demir', KGRI, None, .03) for x, z in ((-3.95, -.9), (-3.95, .9))]; [sadeS(k, .9, .45, .5, (x, 5.71, z), y) for x, z, y in ((2.5, -1.2, 0), (-10.9, 1.1, 1.57))]; halatKangal(k, (-10.9, 5.72, -1.3), .34, 2)
    # kumanda kulesi
    k.torna([(1.75, 0), (1.72, 1.45), (1.66, 1.46), (1.66, 1.72), (1.72, 1.73), (1.72, 2.1), (1.5, 2.3), (0, 2.42)], 'demir', carp(g, 1.06), 20, (8.9, 5.66, 0)); k.torna([(1.675, 1.47), (1.675, 1.71)], 'demir', (.03, .03, .03), 20, (8.9, 5.66, 0))
    if k.d == 0: [percin(k, (8.9 + cos(a) * 1.745, 5.66 + y, sin(a) * 1.745), V(cos(a), 0, sin(a)), .035) for a in [i * pi / 12 for i in range(24)] for y in (.2, 1.25)]
    # harita kamarası ve köprü
    hk = sekizgen(3.3, 7.3, 2.0, .45); govdeK(k, hk, 5.66, 8.15, carp(AGRI, .98), None)
    for s in (-1, 1):
        for x in (4.3, 5.35, 6.4): k.resim('cam', (x - .36, 6.95, s * 2.03), (1, 0, 0), (0, 1, 0), .72, .72, 1, 1); k.kutu((x, 6.9, s * 2.03), (.86, .06, .07), 'demir', KGRI, None, 0) if k.d == 0 else None
    for z in (-.95, 0, .95): k.resim('cam', (7.33, 6.95, z - .33), (0, 0, 1), (0, 1, 0), .66, .72)
    kd = Polygon([(2.6, -2.4), (6.2, -2.6), (6.2, -5.3), (8.2, -5.3), (9.6, -3.6), (10.9, -1.4), (10.9, 1.4), (9.6, 3.6), (8.2, 5.3), (6.2, 5.3), (6.2, 2.6), (2.6, 2.4)]); tahtaDam(k, kd, 8.24); K = list(kd.exterior.coords); E = [(x * .992 + .04, 8.29, z * .985) for x, z in K]; korkuluk(k, E[3:9], 1.05, 3, bez=True, adim=1.2); korkuluk(k, [E[9], E[10], E[11], E[0], E[1], E[2], E[3]], 1.05, 3)
    for s in (-1, 1): projektor(k, (7.2, 8.29, s * 4.65), -s * .9, .95); k.boru([(7.6, 5.7, s * 4.5), (7.6, 8.2, s * 4.9)], .07, 'demir', AGRI, 6); k.boru([(6.5, 5.7, s * 4.5), (6.5, 8.2, s * 4.9)], .07, 'demir', AGRI, 6); merdivenEg(k, (3.2, 8.24, s * 1.9), (1.7, 5.7, s * 1.9)) if s < 0 else None
    # dümen dolabı, pusula, makine telgrafı
    if k.d < 2:
        dumen(k, (8.75, 8.29, 0)); k.torna([(.24, 0), (.2, .08), (.13, .2), (.12, .85), (.2, .92), (.21, 1.05), (.15, 1.2), (0, 1.27)], 'kalas', (.95, .7, .45), 12, (9.75, 8.29, 0)); k.torna([(.215, 1.0), (.16, 1.2), (.04, 1.3), (0, 1.31)], 'pas', PRC, 12, (9.75, 8.29, 0))
        for s in (-1, 1): k.torna([(.18, 0), (.15, .06), (.07, .1), (.065, .9)], 'pas', PRC, 10, (9.1, 8.29, s * 1.25)); k.torna([(0, -.1), (.2, -.1), (.22, 0), (.2, .1), (0, .1)], 'pas', PRC, 12, (9.1, 9.28, s * 1.25), taban(V(0, 0, 1))); k.boru([(9.1, 9.28, s * 1.25 + .0), (9.25, 9.62, s * 1.25)], .02, 'pas', PRC, 5); k.boru([(9.9, 8.3, s * .6), (9.9, 9.1, s * .6), (9.75, 9.35, s * .6)], [.04, .04, .09], 'pas', PRC, 7, False)
    # pruva direği: üç ayak, çanaklık, seren
    k.boru([(4.6, 8.2, 0), (4.5, 17, 0), (4.4, 26.5, 0)], [.27, .2, .09], 'demir', AGRI, 9); [k.boru([(1.9, 5.7, s * 1.95), (4.3, 16.6, s * .25)], [.17, .13], 'demir', AGRI, 7) for s in (-1, 1)]; k.torna([(.4, 0), (1.15, .35), (1.25, .4), (1.25, 1.45), (1.18, 1.45), (1.18, .45), (0, .45)], 'demir', g, 14, (4.45, 16.6, 0)); k.torna([(1.35, 2.5), (1.3, 2.55), (.2, 2.85)], 'branda', BEZ, 12, (4.45, 16.6, 0)) if k.d < 2 else None
    seren(k, 4.45, 22.2, 3.8); seren(k, 4.42, 24.6, 2.3) if k.d < 2 else None
    # grandi direği, bumba, sancak gönderi
    k.boru([(-10.6, 5.66, 0), (-10.7, 14, 0), (-10.9, 23.2, 0)], [.24, .17, .08], 'demir', AGRI, 8); k.torna([(.3, 0), (.95, .25), (.95, 1.0), (.9, 1.0), (.9, .3), (0, .3)], 'demir', g, 12, (-10.72, 13.4, 0)); projektor(k, (-10.3, 13.72, 0), pi, .9) if k.d < 2 else None; k.boru([(-10.6, 7.4, 0), (-4.4, 11.6, 0)], [.12, .07], 'demir', AGRI, 6); seren(k, -10.8, 19.4, 2.7); k.boru([(-10.8, 16.4, 0), (-14.4, 19.4, 0)], [.08, .05], 'demir', AGRI, 5)
    if k.d < 2:
        t = .013 if k.d == 0 else .028; G = [((4.4, 26.2, 0), (-10.9, 23.0, 0)), ((4.4, 26, 0), (31.5, 5.2, 0)), ((-10.9, 22.9, 0), (-31.5, 4, 0))] + [q for s in (-1, 1) for q in (((4.45, 21.8, 0), (2, 5.7, s * 4.5)), ((4.45, 21.8, 0), (5.5, 5.7, s * 4.5)), ((4.45, 16.4, 0), (3.2, 5.7, s * 4.6)), ((-10.8, 19, 0), (-12.6, 5.7, s * 4.1)), ((-10.8, 19, 0), (-9.0, 5.7, s * 4.5)))]; [k.boru([a, V(*a) * .5 + V(*b) * .5 - V(0, .25, 0), b], t, 'demir', .38, 3, False) for a, b in G]
def seren(k, x, y, w): k.boru([(x, y, -w), (x, y, 0), (x, y, w)], [.05, .09, .05], 'kalas', (.95, .86, .7), 6); [k.boru([(x, y + .0, s * w * .92), (x - .02, y + 1.3, 0)], .012, 'demir', .4, 3, False) for s in (-1, 1)] if k.d < 2 else None
def merdivenEg(k, a, b, w=.7):
    """eğimli borda merdiveni: a üst, b alt"""
    if k.d == 2: return
    a, b = V(*a), V(*b); u = V(0, 0, w / 2); [k.kalas(a + s * u, b + s * u, .05, .16, 'demir', KGRI, 0) for s in (-1, 1)]; n = 8 if k.d == 0 else 4; [k.kutu(a + (b - a) * (i + .5) / n, (.24, .035, w), 'kalas', .95, None, 0, 2) for i in range(n)]; [k.boru([a + s * u + V(0, .9, 0), b + s * u + V(0, .95, 0), b + s * u], .02, 'demir', AGRI, 4, False) for s in (-1, 1)]
def dumen(k, c):
    with k.it(*c):
        k.kutu((.25, .5, 0), (.3, 1.0, .34), 'kalas', (.95, .7, .45), None, .03, 1); k.boru([(.2, .95, 0), (-.14, .95, 0)], .045, 'pas', PRC, 8); m = 16
        for r, e in ((.44, .028), (.3, .014)): k.boru([(-.08, .95 + sin(i / m * 2 * pi) * r, cos(i / m * 2 * pi) * r) for i in range(m)], e, 'kalas' if r > .4 else 'pas', (1, .72, .45) if r > .4 else PRC, 6, kapali=True)
        [k.boru([(-.08, .95, 0), (-.08, .95 + sin(a) * .44, cos(a) * .44), (-.08, .95 + sin(a) * .6, cos(a) * .6)], [.02, .018, .022], 'kalas', (1, .72, .45), 5) for a in [i * pi / 4 for i in range(8)]]
def guverte(k):
    # kule barbetleri
    for x, y1 in ((18.5, 4.55), (-21, 4.05)): k.torna([(2.55, 0), (2.55, y1 - gx(x) + .25), (2.45, y1 - gx(x) + .3), (0, y1 - gx(x) + .3)], 'demir', carp(GRI, .96), 24, (x, gx(x) - .3, 0)); [percin(k, (x + cos(a) * 2.56, y1 - .22, sin(a) * 2.56), V(cos(a), 0, sin(a)), .035) for a in [i * pi / 20 for i in range(40)]] if k.d == 0 else None
    # dalga kıran, ırgat, zincirler
    for s in (-1, 1): k.levha(Polygon([(0, 0), (3.5, 0), (3.5, .45), (0, .85)]), (25.2, gx(24.5), 0), birim(V(-.42, 0, s)), V(0, 1, 0), .05, 'demir', 'demir', 'demir', GRI) if k.d < 2 else None
    if k.d < 2:
        k.torna([(.55, 0), (.55, .12), (.32, .2), (.3, .55), (.46, .72), (.44, .85), (0, .9)], 'demir', KGRI, 14, (27, gx(27), 0))
        for s in (-1, 1):
            a, b = V(27.2, gx(27.2) + .2, s * .4), V(29.7, gx(29.7) + .1, s * 1.05); zincir(k, a, b); k.torna([(.16, 0), (.26, .02), (.24, .1), (.14, .12)], 'demir', KGRI, 10, (29.8, gx(29.8), s * 1.1))
            for x in (30.2, 22.6, -16.7, -26.6): baba2(k, x, s * (teknep((x + L / 2) / L, gx(x))[1] - .62))
            k.boru([(-29 + 0, gx(-29), s * 2.2), (-29, gx(-29) + .9, s * 2.2)], .05, 'demir', KGRI, 6)
        for x, w in ((14.2, 1.1), (-16.2, 1.3), (-26.0, 1.2)): kaporta(k, x, w)
        manika(k, 23.6, gx(23.6), 1.9, 1.3, .2, 0); manika(k, 23.6, gx(23.6), -1.9, 1.3, .2, 0); manika(k, -25, gx(-25), 2.3, 1.2, .2, pi); manika(k, -25, gx(-25), -2.3, 1.2, .2, pi); [k.torna([(.1, 0), (.1, .4), (.22, .46), (.18, .56), (0, .6)], 'demir', AGRI, 8, (x, gx(x), z)) for x, z in ((15.2, 4.2), (15.2, -4.2), (12.6, 4.6), (12.6, -4.6), (-17.2, 3.9), (-17.2, -3.9))]
    if k.d == 0: halatKangal(k, (-28.2, gx(-28), 1), .42, 2); halatKangal(k, (24.3, gx(24.3), 2.9), .38, 2); [fici(k, .28, .8, (-15.4, 3.26, z), renk=(.8, .85, .8)) for z in (4.1, 4.75)]; sadeS(k, 1.3, .6, .6, (-16.0, 3.26, -4.3), 0); sadeS(k, 1.1, .5, .5, (13.0, gx(13), 2.9), .1); [k.kutu((x, gx(x) + .28, z), (.14, .5, .14), 'demir', KGRI, None, .02) for x, z in ((-27.4, 3.1), (-27.4, -3.1))]
    # küpeşte korkulukları: borda iskelesi açıklığı x −18,2 … −16,6
    n = 40 if k.d == 0 else 20
    for s in (-1, 1):
        Y = [(lambda a, t: (a[0], guv(t), s * max(0, a[1] - .12)))(teknep(t, guv(t)), t) for t in [.012 + .976 * i / n for i in range(n + 1)]]; S = 0; bs = []
        for a, b in zip(Y[:-1], Y[1:]):
            l = hypot(b[0] - a[0], b[2] - a[2])
            if b[0] > -18.4 and a[0] < -16.4: bs.append((S, S + l))
            S += l
        korkuluk(k, Y, .98, 3, bs, adim=1.75); bordaIskele(k, s)
    k.boru([(32.2, gx(32), 0), (32.6, gx(32) + 3.2, 0)], [.06, .03], 'kalas', (.95, .86, .7), 6); k.boru([(-32.2, gx(-32), 0), (-33.1, gx(-32) + 4.6, 0)], [.07, .035], 'kalas', (.95, .86, .7), 6); bayrak(k, (-33.05, gx(-32) + 4.5, 0), 2.7, V(-1, 0, 0), nu=(14 if k.d == 0 else 6), nv=(7 if k.d == 0 else 3))
def zincir(k, a, b):
    L_ = np.linalg.norm(b - a); d = (b - a) / L_; n = int(L_ / .17) if k.d == 0 else 0
    if not n: k.boru([a, b], .05, 'demir', SIY, 4); return
    for i in range(n): R = taban(d) @ rot(pi / 2 * (i % 2)); p = a + d * (i + .5) * L_ / n; k.boru([p + R @ V(cos(q) * .055, sin(q) * .11, 0) for q in [j * pi / 3 for j in range(6)]], .018, 'demir', (.2, .17, .15), 3, kapali=True)
def baba2(k, x, z):
    for q in (-.3, .3): k.torna([(.17, 0), (.15, .05), (.13, .42), (.19, .48), (.19, .54), (0, .57)], 'demir', KGRI, 10, (x + q, gx(x), z))
    k.kutu((x, gx(x) + .03, z), (1.1, .07, .42), 'demir', KGRI, None, .02)
def kaporta(k, x, w):
    y = gx(x); k.kutu((x, y + .28, 0), (w, .56, w * 1.15), 'demir', GRI, None, .04); k.kutu((x, y + .6, 0), (w + .12, .07, w * 1.15 + .12), 'kalas', (1, .82, .6), None, .02); [k.boru([(x + s * w * .2, y + .64, -w * .3), (x + s * w * .2, y + .7, 0), (x + s * w * .2, y + .64, w * .3)], .015, 'pas', PRC, 4) for s in (-1, 1)] if k.d == 0 else None
def bordaIskele(k, s):
    """borda iskelesi: güverteden suya inen tahta basamaklı merdiven ve alt sahanlık; yanında can halatı"""
    if k.d == 2: return
    z = s * (B + .12); k.kutu((-17.4, 3.16, s * (B + .28)), (1.6, .07, .95), 'kalas', 1, None, .01, 2); a, b = V(-16.7, 3.1, s * (B + .52)), V(-11.4, .55, s * (B + .52)); w = V(0, 0, .36)
    for q in (-1, 1): k.kalas(a + w * q, b + w * q, .05, .2, 'demir', AGRI, 0); k.boru([a + w * q + V(0, .95, 0), b + w * q + V(0, .95, 0)], .018, 'demir', AGRI, 4, False); [k.boru([a + (b - a) * u + w * q, a + (b - a) * u + w * q + V(0, .95, 0)], .016, 'demir', AGRI, 4, False) for u in (0, .33, .66, 1)]
    n = 12 if k.d == 0 else 6; [k.kutu(a + (b - a) * (i + .5) / n + V(0, .05, 0), (.3, .035, .68), 'kalas', 1, None, 0, 2) for i in range(n)]; k.kutu((-10.9, .5, s * (B + .55)), (1.3, .08, 1.0), 'kalas', .9, None, .01, 0); k.boru([(-11.4, 3.3, s * (B - .1)), (-11.4, 3.6, s * (B + .6)), (-11.2, .6, s * (B + .7))], .02, 'demir', .5, 4, False); merdivenD(k, (-19.3, -.9, s * (teknep((-19.3 + L / 2) / L, 1)[1] + .14)), (-19.3, 3.2, s * (teknep((-19.3 + L / 2) / L, 3)[1] + .12)), .5)
def sadeS(k, w, h, d, c, yaw): e = k.d; k.d = 1; sandik(k, w, h, d, c, yaw, renk=(.95, .98, .96)); k.d = e
def ganbot(k): tekne(k); ustYapi(k); guverte(k)
def nalP(r=2.75, on=2.5, n=12):
    """kule planı: önü kesik, arkası yuvarlak"""
    return [(on, -1.55), (on, 1.55), (1.2, 2.35)] + [(cos(a) * r * 1.0 - .25, sin(a) * r * .9) for a in [pi * .5 + pi * i / n for i in range(n + 1)]] + [(1.2, -2.35)]
def kule(k):
    """ikiz top kulesi: gövde; y = 0 barbetin üstü; dönme ekseni 0, yönü +x"""
    n = (14, 8, 5)[k.d]; A = nalP(n=n); m = len(A); H = [(0, 1.0, 0), (.16, 1.03, 0), (1.55, .97, 0), (1.95, .80, -.12), (2.02, .74, -.14)]; c = carp(GRI, 1.05); R = [[V(x * f + o, y, z * f) for x, z in A] for y, f, o in H]
    for a, b, t in zip(R[:-1], R[1:], (.82, 1, 1.06, 1.08)):
        for i in range(m):
            P = np.array([a[i], a[(i + 1) % m], b[(i + 1) % m], b[i]]); nn = np.cross(P[1] - P[0], P[2] - P[0]); nn = birim(nn); T = np.array([(0, 1, 2), (0, 2, 3)]); o = P.mean(0); ters = nn @ V(o[0], .01 if t < 1.05 else .6, o[2]) < 0; nn = -nn if ters else nn; T = T[:, ::-1] if ters else T; yv = lambda p: birim(nn + 0 * p); l = np.linalg.norm(P[1] - P[0]); k.ham(P, np.tile(nn, (4, 1)), [(i * .4, P[0][1] / 2.4), (i * .4 + l / 2.4, P[0][1] / 2.4), (i * .4 + l / 2.4, P[2][1] / 2.4), (i * .4, P[2][1] / 2.4)], T, 'demir', carp(c, t))
    k.levha(Polygon([(p[0], p[2]) for p in R[-1]]).buffer(0), (0, 2.0, 0), (1, 0, 0), (0, 0, 1), .04, 'demir', None, None, carp(c, 1.06), None, n_ters=True); k.levha(Polygon([(p[0], p[2]) for p in R[0]]).buffer(0), (0, .0, 0), (1, 0, 0), (0, 0, 1), .02, 'demir', 'demir', None, KGRI, None, n_ters=True)
    for z in (-.85, .85): k.kutu((2.42, 1.15, z), (.24, 1.15, .78), 'demir', (.05, .05, .055), None, 0) # mazgal
    if k.d < 2:
        for x, z in ((.9, 1.15), (.9, -1.15), (-1.1, 0)): k.torna([(.42, 0), (.42, .24), (.3, .38), (0, .42)], 'demir', carp(c, .97), 12, (x, 2.0, z)); k.kutu((x + .38, 2.17, z), (.12, .09, .42), 'demir', (.03, .03, .03), None, 0)
        kapi(k, (-2.62 - .28, .15, 0), (-1, 0, 0), 1.25, .8); [k.boru([(-1.6, 2.02, z), (-1.6, 2.32, z), (.2, 2.34, z), (.2, 2.02, z)], .02, 'demir', AGRI, 4, False) for z in (-1.75, 1.75)]
        k.boru([(-1.9, 2.02, .9), (-1.9, 2.32, .9), (-1.9, 2.32, -.9), (-1.9, 2.02, -.9)], .02, 'demir', AGRI, 4, False); merdivenD(k, (-1.0, .1, 2.62), (-1.0, 2.0, 2.24), .4)
    if k.d == 0:
        for i in range(m):
            a, b = R[1][i], R[1][(i + 1) % m]; l = np.linalg.norm(b - a); q = max(1, round(l / .36))
            for j in range(q):
                for u, y in ((.08, 0), (.93, 1)): p = a + (b - a) * (j + .5) / q; r = R[2][i] + (R[2][(i + 1) % m] - R[2][i]) * (j + .5) / q; w = p + (r - p) * u; nn = birim(np.cross(b - a, R[2][i] - a)); nn = nn if nn @ V(w[0], 0, w[2]) > 0 else -nn; percin(k, w, nn, .034)
        for z in (-.85, .85): [k.kutu((2.56, 1.15 + y, z), (.14, .1, .98), 'demir', GRI, None, .02) for y in (-.62, .62)]; [k.kutu((2.56, 1.15, z + s * .44), (.14, 1.2, .1), 'demir', GRI, None, .02) for s in (-1, 1)]
def namlu(k, z0=(-.85, .85), n=18):
    """ikiz namlu: 0 = muylu (yükseliş ekseni), yönü +x; ağız x = 7,6"""
    for z in z0:
        n_ = n; R = taban(V(1, 0, 0)); k.torna([(.0, -.6), (.36, -.6), (.37, .1), (.33, .9), (.33, 1.5), (.285, 1.55), (.27, 3.1), (.235, 3.14), (.165, 6.9), (.175, 6.98), (.215, 7.3), (.22, 7.52), (.2, 7.6), (.118, 7.6), (.11, 7.2), (0, 7.0)], 'demir', carp(KGRI, 1.02), n_, (0, 0, z), R); b = len(k.P); k.torna([(.112, 7.45), (.10, 6.9), (0, 6.9)], 'demir', (.02, .02, .02), 10, (0, 0, z), R) if k.d < 2 else None
        # körük
        k.torna([(.5, .55), (.53, .68), (.46, .76), (.5, .86), (.42, .95), (.45, 1.05), (.34, 1.14)], 'branda', carp(BEZ, .82), 14, (0, 0, z), R) if k.d < 2 else None
# ---- tünel ağzı roketatarı (1916 işi çubuklu roket)
def roketAyak(k):
    """üç ayaklı sehpa; döner başlık y = 1,12"""
    for a in (.0, 2.09, 4.19): d = V(sin(a), 0, -cos(a)) if 0 else V(sin(a + pi), 0, cos(a + pi)); k.kalas(d * .09 + V(0, 1.0, 0), d * .62 + V(0, .03, 0), .075, .055, 'kalas', (.95, .8, .62), .01); k.torna([(0, 0), (.075, .0), (.07, .03), (.03, .06)], 'demir', KGRI, 8, d * .63); k.boru([d * .2 + V(0, .78, 0), d * .215 + V(0, .74, 0)], .055, 'pas', .8, 8) if k.d == 0 else None; k.boru([V(0, .42, 0), d * .40 + V(0, .42, 0)], .014, 'pas', .8, 5) if k.d < 2 else None
    k.torna([(0, .36), (.04, .37), (.045, .45), (0, .46)], 'pas', .8, 8); k.torna([(.06, .9), (.13, .93), (.14, 1.02), (.1, 1.05), (.065, 1.06), (.065, 1.12), (0, 1.12)], 'demir', KGRI, 14)
    if k.d == 0: [torbaK(k, a) for a in (1.05, 3.14, 5.24)]
def torbaK(k, a): k.torba((sin(a) * .5, 0, cos(a) * .5), a, .5, .27, .14)
def roketRay(k):
    """yön ve yükselişle dönen kızak: 0 = başlık mili, yönü +z"""
    c = (.62, .66, .6); k.torna([(.1, -.02), (.1, .05), (.07, .07)], 'demir', c, 12); [k.kutu((s * .1, .1, 0), (.03, .22, .16), 'demir', c, None, .01) for s in (-1, 1)]; k.boru([(-.14, .15, 0), (.14, .15, 0)], .025, 'pas', .9, 8)
    for s in (-1, 1): k.kutu((s * .075, .235, .1), (.03, .08, 1.9), 'kalas', (.95, .8, .62), None, .006, 2); k.kutu((s * .055, .282, .1), (.018, .016, 1.9), 'pas', .8, None, 0, 2)
    for z in (-.8, -.35, .1, .55, 1.0): k.kutu((0, .2, z), (.2, .03, .07), 'demir', c, None, .006)
    k.kutu((0, .235, -.86), (.2, .12, .03), 'demir', c, None, .006)
    for z in (.2, .85): [k.boru([(s * .06, .28, z), (s * .11, .36, z), (s * .09, .44, z)], .01, 'pas', .8, 5) for s in (-1, 1)] if k.d < 2 else None
    if k.d < 2:
        # nişan dürbünü, yükseliş yayı, tetik halatı
        k.boru([(-.17, .36, -.34), (-.17, .36, -.3), (-.17, .36, -.05), (-.17, .36, .0), (-.17, .36, .1)], [.03, .024, .024, .034, .034], 'pas', PRC, 10); k.kutu((-.15, .3, -.12), (.05, .1, .05), 'demir', c, None, .006); k.boru([(.13, .05 - .0, -.3), (.13, .0, -.2), (.13, -.0, .0), (.13, .03, .18), (.13, .12, .3)], .012, 'pas', PRC, 5); k.boru([(.13, .02, -.02), (.24, .02, -.04)], .012, 'demir', c, 5); k.torna([(0, 0), (.035, .01), (.035, .04), (0, .05)], 'kalas', .9, 8, (.24, .02, -.04), taban(V(1, 0, 0))); k.halat([(.06, .24, -.86), (.1, .05, -.98), (.14, -.3, -1.0), (.1, -.55, -.98)], .008)
        k.levha(Polygon([(-.34, 0), (.34, 0), (.34, .42), (.2, .58), (-.2, .58), (-.34, .42)]).difference(box(-.1, .06, .1, .32)).difference(box(-.215, .13, -.125, .24)), (0, .15, .42), (1, 0, 0), birim(V(0, 1, -.22)), .012, 'demir', 'demir', 'demir', carp(GRI, .8)) # küçük kalkan
def roket(k):
    """çubuklu roket: ağırlık ortası 0, burnu +z; gövde 62 cm, çubuk 1,7 m"""
    R = taban(V(0, 0, 1)); k.torna([(0, -.28), (.04, -.28), (.055, -.26), (.055, .2), (.06, .2), (.06, .26), (.05, .32), (.03, .41), (.01, .46), (0, .47)], 'demir', (.5, .17, .13), 14, (0, 0, 0), R); k.torna([(.0575, -.2), (.0575, -.14)], 'pas', PRC, 14, (0, 0, 0), R); k.torna([(.057, .08), (.057, .14)], 'demir', AGRI, 14, (0, 0, 0), R); k.torna([(.035, -.285), (0, -.2)], 'demir', (.04, .03, .03), 10, (0, 0, 0), R) if k.d < 2 else None
    k.kalas((.07, 0, .12), (.07, 0, -1.6), .024, .024, 'kalas', (1.15, .95, .7), 0); [k.torna([(.063, z - .012), (.066, z), (.063, z + .012)], 'pas', .8, 12, (0, 0, 0), R) for z in (-.22, .05)] if k.d == 0 else None
def roketSandik(k):
    """yarı açık roket sandığı: içinde üç roket"""
    with k.it(): sandik(k, 2.25, .38, .55, acik=True, renk=(.72, .74, .6))
    for i, z in enumerate((-.14, .02, .17)):
        with k.it(-.05 - .03 * i, .37 + (i == 1) * .02, z, pi / 2): roket(k)
    k.kutu((0, .24, -.47), (2.25, .03, .5), 'kalas', (.72, .74, .6), rot(0, 1.15), .006, 0)
def bombaSandik(k):
    """siper bombası sandığı: demir döküm yuvarlak bombalar, fitilleri üstte"""
    sandik(k, .82, .36, .56, acik=True, renk=(.78, .7, .5)); k.kutu((0, .25, -.45), (.84, .025, .52), 'kalas', (.78, .7, .5), rot(0, 1.2), .006, 0)
    for i in range(5):
        for j in range(3):
            if (i, j) == (3, 2): continue
            x, z = -.3 + i * .15 + k.j(.01), -.16 + j * .16 + k.j(.01); el(k, (x, .345 + k.j(.01), z))
    if k.d < 2: el(k, (.58, .062, .2)); el(k, (.66, .062, .05)); el(k, (.6, .062, -.15))
def el(k, c):
    s = .062; k.torna([(sin(a) * s, -cos(a) * s) for a in [pi * i / 6 for i in range(7)]], 'demir', (.27, .26, .25), 10, c); k.torna([(.016, .055), (.016, .085), (0, .088)], 'pas', PRC, 7, c)
    if k.d == 0: k.torna([(s * 1.03, -.006), (s * 1.03, .006)], 'demir', (.2, .19, .19), 10, c); k.halat([V(*c) + V(0, .08, 0), V(*c) + V(.01, .115, .012), V(*c) + V(.03, .13, .03)], .006)
def bombaEl(k): el(k, (0, 0, 0))
# ---- siper havanı (elle doldurulur): dört parça; ölçüler havanmodel56.js'deki MD ile aynı
def havanTaban(k):
    """taban: ahşap kızak, çelik plaka, yuva; 0 = plaka ortası (namlu dibi y = .115)"""
    for i in range(4): k.kutu((-.201 + i * .134, .03, 0), (.126, .06, .58), 'kalas', k.tonla(.1), None, .01, 2)
    for z in (-.21, .21): k.kutu((0, .075, z), (.58, .035, .075), 'kalas', .8, None, .008, 0); [k.torna([(.016, 0), (.016, .012), (0, .016)], 'pas', .8, 6, (x, .092, z)) for x in (-.24, -.08, .08, .24)] if k.d == 0 else None
    k.kutu((0, .075, 0), (.34, .03, .30), 'demir', carp(GRI, .8), None, .008); [k.kutu((0, .1, 0), (.34, .035, .016), 'demir', GRI, rot(a), 0) for a in (pi / 4, -pi / 4)] if k.d < 2 else None; k.torna([(.075, .09), (.075, .12), (.05, .13), (.035, .112)], 'demir', KGRI, 14)
def havanNamlu(k):
    """namlu: dibi 0, yönü +y, boyu 1 m; çap 8 cm"""
    k.torna([(0, -.035), (.026, -.028), (.036, 0), (.028, .03), (.05, .038), (.074, .05), (.076, .13), (.066, .145), (.0625, .3), (.0625, .34), (.072, .35), (.072, .39), (.0605, .4), (.0575, .9), (.071, .915), (.074, .985), (.069, 1.0), (.047, 1.0), (.045, .8), (0, .78)], 'demir', (.58, .62, .5), 20); k.torna([(.0462, .99), (.044, .75), (0, .75)], 'demir', (.03, .03, .03), 12) if k.d < 2 else None
    if k.d < 2: k.kutu((-.09, .66, .0), (.05, .07, .05), 'demir', KGRI, None, .006); k.boru([(-.12, .62, .0), (-.12, .75, .0)], .016, 'pas', PRC, 8); k.boru([(-.12, .69, -.03), (-.12, .69, .05)], .012, 'pas', PRC, 7); k.boru([(.07, .1, 0), (.13, .085, .02)], .008, 'pas', .8, 5); k.halat([(.13, .085, .02), (.2, .02, .1), (.24, -.06, .2)], .005)
    if k.d == 0: [k.torna([(.0615, y - .006), (.064, y), (.0615, y + .006)], 'demir', KGRI, 18) for y in (.5, .58)]
def havanAyak(k):
    """iki ayak: kelepçe 0'da, ayaklar −y yönünde .80 iner"""
    ay, ax = .80, .27; c = (.58, .62, .5); k.torna([(.066, -.028), (.082, -.028), (.084, 0), (.082, .028), (.066, .028)], 'demir', KGRI, 18, (0, 0, 0), rot(0, .3))
    for x in (-1, 1): k.kutu((x * .085, 0, .012), (.034, .052, .03), 'demir', KGRI, None, .005); k.boru([(x * .034, -.075, .082), (x * ax, -ay + .03, 0)], [.018, .015], 'demir', c, 9); k.torna([(0, 0), (.036, .002), (.036, .014), (.015, .032), (.014, .05)], 'demir', KGRI, 10, (x * ax, -ay, 0)); k.boru([(x * .15, -.44, .048), (x * .162, -.475, .044)], .021, 'pas', PRC, 9) if k.d < 2 else None
    k.boru([(0, -.3, .085), (0, -.01, .085)], .014, 'pas', .9, 9); k.boru([(0, -.18, .085), (0, -.055, .085)], .027, 'demir', KGRI, 12); k.boru([(-.155, -.45, .046), (.155, -.45, .046)], .011, 'demir', c, 7)
    if k.d < 2: k.boru([(.02, -.115, .085), (.085, -.115, .085)], .007, 'pas', .9, 6); k.boru([V(.085, -.115 + cos(a) * .045, .085 + sin(a) * .045) for a in [i * pi / 5 for i in range(10)]], .007, 'pas', PRC, 5, kapali=True); k.boru([(.088, -.075, .085), (.125, -.075, .085)], .011, 'kalas', .9, 7)
def havanMermi(k):
    """8 cm havan mermisi: burnu +y, ortası 0, 34 cm"""
    k.torna([(0, -.105), (.022, -.1), (.040, -.06), (.0455, -.01), (.0455, .035), (.036, .085), (.0175, .122)], 'demir', (.44, .47, .33), 14); k.torna([(.0178, .12), (.0178, .138), (.011, .16), (0, .166)], 'pas', PRC, 10); k.torna([(.046, .004), (.046, .016)], 'demir', (.75, .2, .14), 14) if k.d < 2 else None; k.torna([(.012, -.17), (.0135, -.098)], 'demir', KGRI, 8); [k.kutu((cos(a) * .027, -.145, sin(a) * .027), (.032, .055, .003), 'demir', KGRI, rot(-a), 0) for a in (.4, .4 + pi / 2, .4 + pi, .4 + 3 * pi / 2)] if k.d < 2 else None
def havanSandik(k):
    """açık mermi sandığı ve yanına dizili mermiler"""
    sandik(k, .56, .24, .40, acik=True, renk=(.72, .74, .58)); k.kutu((0, .17, .33), (.58, .02, .38), 'kalas', (.72, .74, .58), rot(0, -1.15), .005, 0)
    for i in range(4):
        for j in range(2):
            if (i, j) == (3, 1): continue
            with k.it(-.18 + i * .12, .24, -.09 + j * .15, i + j, k.j(.06), k.j(.06)): havanMermi(k)
    for i in range(3):
        with k.it(.42 + i * .115, .047, -.05 + .03 * i, k.j(.1), pi / 2): havanMermi(k)
MODEL = {
 'Ganbot': M(gemiye(ganbot), uz=3000, zemin=None), 'GanbotKule': M(gemiye(kule), uz=3000, zemin=None), 'GanbotNamlu': M(gemiye(namlu), uz=3000, zemin=None),
 'RoketAyak': M(roketAyak, uz=160), 'RoketRay': M(roketRay, uz=160, zemin=None), 'CubukRoket': M(roket, uz=160, zemin=None), 'RoketSandik': M(roketSandik, uz=110), 'BombaSandik': M(bombaSandik, uz=110), 'BombaTop': M(bombaEl, uz=60, zemin=None),
 'HavanTaban': M(havanTaban, uz=140), 'HavanNamlu': M(havanNamlu, uz=140, zemin=None), 'HavanAyak': M(havanAyak, uz=140, zemin=None), 'HavanMermi': M(havanMermi, uz=90, zemin=None), 'HavanSandik': M(havanSandik, uz=110),
}
