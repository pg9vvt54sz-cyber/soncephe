# SiperTanki geometrisi: tank(d) -> parçalar (tekil ağlar) + yerleşim. d: 0 yakın, 1 orta, 2 uzak. Ön +z, sol +x, kök yerde ortada.
from kit import *
BOYA, CELIK, LASTIK, AHSAP, CAM, PAS, BRANDA, KARA = range(8)
ZT, YT = .12, 1.42            # kule merkezi
PN = A([0, .345, .80])         # namlu ekseni (kule uzayı)
CEMBER = [(1.98, .60, .50), (1.45, .245, .20), (-1.50, .245, .20), (-2.0, .56, .42)]  # palet orta çizgisinin sardığı çemberler (z, y, R)
PX, PW = 1.015, .40           # palet ekseni ve eni
def palet_yol(n=4000):  # palet orta çizgisi: çemberlerin dışbükey zarfı, eşit adım; ön üstten başlar, tekerlek ileri dönerken gidiş yönü
    from scipy.spatial import ConvexHull
    q = np.concatenate([np.c_[z + r * np.cos(t), y + r * np.sin(t)] for z, y, r in CEMBER for t in [np.linspace(0, 2 * np.pi, 720, endpoint=False)]]); h = q[ConvexHull(q).vertices]; h = np.r_[h, h[:1]]; s = np.r_[0, np.cumsum(np.linalg.norm(np.diff(h, axis=0), axis=1))]; t = np.linspace(0, s[-1], n, endpoint=False); Y = np.c_[np.interp(t, s, h[:, 0]), np.interp(t, s, h[:, 1])]
    ust = (Y[:, 1] > .80) & (Y[:, 0] < 1.9) & (Y[:, 0] > -1.95); x = np.clip((Y[:, 0] + 1.95) / 3.85, 0, 1); Y[:, 1] -= ust * .022 * np.abs(np.sin(x * np.pi * 3)); i = np.argmax(Y[:, 0]); Y = np.roll(Y, -i, 0); return Y, s[-1]  # saat yönü tersi (z sağa, y yukarı): önden üste, arkaya, alttan öne

def tank(d):
    g = Ag(); y = Ag(); k = Ag(); nm = Ag(); on = Ag(); ar = Ag(); yt = Ag(); D0 = d == 0; per = lambda a=.095, i=.040, r=.0148: (a, i, r) if D0 else None; pc = .006 if D0 else 0; PL = dict(c=pc, d=0 if D0 else 1)
    # ------------------------------------------------ gövde teknesi
    hx = .79; a, b, c, dd, e, f = (.44, 2.06), (.98, 2.28), (1.42, 1.10), (1.36, -2.22), (.92, -2.42), (.44, -2.12); pt = lambda x, q: (x, q[0], q[1])
    pr = [a, b, (1.42, 1.10), (1.42, -.92), (1.36, -.98), dd, e, f]
    alt = [[pt(hx, f), pt(-hx, f), pt(-hx, a), pt(hx, a)]]
    for q in alt: g.cokgen(q, [[0, 2, 1], [0, 3, 2]] if np.cross(A(q[1]) - q[0], A(q[2]) - q[0])[1] > 0 else [[0, 1, 2], [0, 2, 3]], m=BOYA)
    for s in (1, -1):  # palet arası yan duvar
        q = [pt(s * hx, w) for w in (a, (1.0, 2.27), (1.16, 1.75), (1.16, -2.24), e, f)]; g.cokgen(q, [[0, i, i + 1] if s > 0 else [0, i + 1, i] for i in range(1, 5)], m=BOYA)
    if d < 2:
        g.plaka([(-hx, .44, 2.06), (hx, .44, 2.06), (hx, .72, 2.174), (-hx, .72, 2.174)], .020, percin=per(.10), m=BOYA, **PL)
        g.plaka([(-hx, .72, 2.174), (hx, .72, 2.174), (hx, .98, 2.28), (-hx, .98, 2.28)], .024, percin=per(.100), m=BOYA, **PL)
        gx = .66; A1, A2, B1, B2 = (-hx, .98, 2.28), (hx, .98, 2.28), (gx, 1.42, 1.10), (-gx, 1.42, 1.10); L = lambda p, q, t: tuple(A(p) * (1 - t) + A(q) * t)
        g.plaka([A1, A2, L(A2, B1, .42), L(A1, B2, .42)], .022, percin=per(.100), m=BOYA, **PL); g.plaka([L(A1, B2, .42), L(A2, B1, .42), B1, B2], .020, percin=per(.100), m=BOYA, **PL)
        for s in (1, -1):  # yanak
            q = [(s * hx, .98, 2.28), (s * 1.0, 1.165, 1.52), (s * 1.0, 1.42, 1.10), (s * gx, 1.42, 1.10)]; q0 = [(s * hx, .98, 2.28), (s * hx, 1.165, 1.52), (s * 1.0, 1.165, 1.52)]
            g.plaka(q if s > 0 else q[::-1], .020, percin=per(.100), m=BOYA, **PL); g.cokgen(q0, [[0, 1, 2]] if s < 0 else [[0, 2, 1]], m=BOYA)
    else:
        g.cokgen([(-hx, .44, 2.06), (hx, .44, 2.06), (hx, .98, 2.30), (-hx, .98, 2.30), (.66, 1.44, 1.10), (-.66, 1.44, 1.10), (1.0, 1.165, 1.52), (-1.0, 1.165, 1.52), (1.0, 1.42, 1.10), (-1.0, 1.42, 1.10)], [[0, 1, 2], [0, 2, 3], [3, 2, 4], [3, 4, 5], [2, 6, 8], [2, 8, 4], [3, 5, 9], [3, 9, 7]], m=BOYA, k=20)
    # güverte
    dk = [(-1.19, 1.42, -.95), (-1.19, 1.42, 1.02), (-1.0, 1.42, 1.10), (1.0, 1.42, 1.10), (1.19, 1.42, 1.02), (1.19, 1.42, -.95)]
    if d < 2: g.plaka([(-1.19, 1.42, 1.0), (-.98, 1.42, 1.10), (.98, 1.42, 1.10), (1.19, 1.42, 1.0), (1.19, 1.42, -.95), (-1.19, 1.42, -.95)][::1], .020, percin=per(.125), m=BOYA, **PL)
    else: g.cokgen([(-1.19, 1.44, 1.05), (1.19, 1.44, 1.05), (1.19, 1.44, -.95), (-1.19, 1.44, -.95)], [[0, 1, 2], [0, 2, 3]], m=BOYA)
    g.cokgen([(-1.17, 1.36, -.95), (1.17, 1.36, -.95), (1.17, 1.33, -2.22), (-1.17, 1.33, -2.22), (-1.17, 1.43, -.95), (1.17, 1.43, -.95)], [[0, 1, 2], [0, 2, 3], [4, 5, 1], [4, 1, 0]], m=BOYA, k=20)
    # arka plakalar
    if d < 2:
        g.plaka([(hx, 1.34, -2.22), (hx, .92, -2.42), (-hx, .92, -2.42), (-hx, 1.34, -2.22)][::-1], .020, percin=per(.10), m=BOYA, **PL); g.plaka([(hx, .92, -2.42), (hx, .44, -2.12), (-hx, .44, -2.12), (-hx, .92, -2.42)][::-1], .020, percin=per(.12), m=BOYA, **PL)
    else: g.cokgen([(hx, 1.34, -2.22), (-hx, 1.34, -2.22), (hx, .92, -2.42), (-hx, .92, -2.42), (hx, .44, -2.12), (-hx, .44, -2.12)], [[0, 2, 1], [1, 2, 3], [2, 4, 3], [3, 4, 5]], m=BOYA, k=20)
    # ------------------------------------------------ yan (sol; sağa aynalanır)
    if d < 2:
        y.plaka([(1.19, 1.165, 1.02), (1.19, 1.165, -.95), (1.19, 1.42, -.95), (1.19, 1.42, 1.02)], .018, percin=per(.10, .034), m=BOYA, **PL)
        y.plaka([(1.0, 1.165, 1.52), (1.19, 1.165, 1.02), (1.19, 1.42, 1.02), (1.0, 1.42, 1.10)], .018, percin=per(.10, .034), m=BOYA, **PL)
        y.plaka([(1.17, 1.165, -.97), (1.17, 1.165, -2.22), (1.17, 1.33, -2.22), (1.17, 1.36, -.97)], .016, percin=per(.11, .030), m=BOYA, **PL)
        y.plaka([(1.17, 1.165, -2.22), (.79, 1.165, -2.22), (.79, 1.33, -2.22), (1.17, 1.33, -2.22)], .016, percin=per(.12, .030), m=BOYA, **PL)
    else: y.cokgen([(1.20, 1.165, 1.02), (1.20, 1.165, -2.22), (1.20, 1.33, -2.22), (1.20, 1.43, -.95), (1.20, 1.43, 1.02), (1.0, 1.165, 1.52), (1.0, 1.42, 1.10), (.79, 1.165, -2.22), (.79, 1.33, -2.22)], [[0, 1, 2], [0, 2, 3], [0, 3, 4], [5, 0, 4], [5, 4, 6], [1, 7, 8], [1, 8, 2]], m=BOYA, k=20)
    y.kutu((1.015, 1.150, -.42), (.45, .022, 3.86), pah=pc, m=BOYA)  # çamurluk
    if d < 2:
        y.kutu((1.015, 1.125, 1.60), (.45, .020, .22), R=donX(.32), pah=pc, m=BOYA); y.kutu((1.015, 1.118, -2.43), (.45, .020, .19), R=donX(-.38), pah=pc, m=BOYA)
    # yan panel (etek)
    X = 1.228; ZL = [1.40, .82, .18, -.46, -1.04, -1.52]
    if d < 2:
        for i in range(5):
            z1, z0 = ZL[i], ZL[i + 1]; yb0 = .47 if i == 4 else .30; yb1 = .47 if i == 0 else .30; q = [(X, yb1, z1 - .004), (X, yb0, z0 + .004), (X, .985, z0 + .004), (X, .985, z1 - .004)]; y.plaka(q, .014, percin=per(.104, .032, .0135), m=BOYA, **PL)
            y.cokgen([A(w) - (.004, 0, 0) for w in q], [[0, 2, 1], [0, 3, 2]], m=KARA)
        if D0: y.kutu((X + .020, .66, -.06), (.012, .060, 2.86), pah=.004, m=BOYA); [y.percin((X + .026, .66, z), (1, 0, 0), .013) for z in np.arange(-1.42, 1.34, .16)]
        for z in (1.28, .50, -.14, -.75, -1.42): y.kutu((X - .012, 1.06, z), (.022, .19, .05), m=BOYA)
    else: y.cokgen([(X, .47, 1.40), (X, .30, .9), (X, .30, -1.0), (X, .47, -1.52), (X, .985, -1.52), (X, .985, 1.40)], [[0, 1, 2], [0, 2, 3], [0, 3, 4], [0, 4, 5]], m=BOYA)
    # ------------------------------------------------ donanım
    if d < 2:
        n = 14 if D0 else 9
        # sürücü kapağı ve gözetleme yarığı (eğik ön zırhta)
        gn = birim(np.cross(A(A2) - A1, A(B2) - A1)); R = eksen(gn, (0, 1, 0)); gm = lambda x, t: A([x, .98 + .44 * t, 2.28 - 1.18 * t]) + gn * .022
        g.kutu(gm(-.20, .70) + gn * .014, (.46, .36, .030), R=R, pah=.008 if D0 else 0, m=BOYA)
        if D0:
            g.kutu(gm(-.20, .78) + gn * .040, (.30, .075, .030), R=R, pah=.006, m=BOYA); g.kutu(gm(-.20, .78) + gn * .056, (.20, .014, .004), R=R, m=KARA)
            for x in (-.36, -.04): g.kutu(gm(x, .565) + gn * .024, (.07, .05, .036), R=R, pah=.006, m=BOYA)
            for x in np.arange(-.38, .0, .09): g.percin(gm(x, .86) + gn * .029, gn, .010); g.percin(gm(x, .60) + gn * .029, gn, .010)
            g.boru([gm(-.20 + w, .665) + gn * h for w, h in ((-.07, .028), (-.07, .060), (.07, .060), (.07, .028))], .008, 5, m=CELIK)
        # far
        lp = gm(.40, .50) + A([0, .10, .03]); g.boru([gm(.40, .47), gm(.40, .50) + A([0, .05, .0])], .020, 6, m=BOYA)
        g.donel([(.0, -.075), (.045, -.070), (.076, -.035), (.088, .020), (.092, .046), (.080, .048)], n, T=(eksen((0, .02, 1)) @ donX(np.pi / 2), lp), m=BOYA)
        g.donel([(.080, .046), (.060, .058), (.0, .064)], n, T=(eksen((0, .02, 1)) @ donX(np.pi / 2), lp), m=CAM)
        # makineli tüfek yuvası (ön güverte)
        mp = A([-.62, 1.50, .86]); g.donel([(.105, -.09), (.100, .0), (.070, .055), (.030, .08), (0, .085)], n, T=(np.eye(3), mp), m=BOYA) if D0 else None
        if D0: g.boru([mp + (0, 0, .05), mp + (0, .012, .34)], .017, 8, m=CELIK); g.boru([mp + (0, .0, .07), mp + (0, .008, .20)], .030, 8, m=CELIK)
        # çeki kancası + zincir baklası (kilit)
        for s in (1, -1):
            g.kutu((s * .60, .90, 2.285), (.13, .17, .05), R=donX(-.38), pah=pc, m=BOYA)
            if D0:
                for w in (-.035, .035): g.kutu((s * .60 + w, .885, 2.335), (.020, .085, .080), R=donX(-.38), pah=.004, m=CELIK)
                g.boru([(s * .60 - .058, .895, 2.352), (s * .60 + .058, .895, 2.352)], .014, 6, m=CELIK)
                th = np.linspace(-.25, np.pi + .25, 9); g.boru([(s * .60 + .047 * np.cos(t), .85 - .072 * np.sin(t), 2.362 + .006 * np.sin(t)) for t in th], .0135, 6, m=CELIK)
                th = np.linspace(0, 2 * np.pi, 11); g.boru([(s * .60 + .010 * np.cos(t), .742 - .050 * np.sin(t), 2.368 + .034 * np.cos(t)) for t in th], .012, 5, m=CELIK)
            # kaldırma halkaları
            if D0: th = np.linspace(-.3, np.pi + .3, 8); g.boru([(s * .90 + .052 * np.cos(t), 1.462 + .058 * np.sin(t), 1.015) for t in th], .0125, 6, m=CELIK); g.kutu((s * .90, 1.447, 1.015), (.15, .016, .07), pah=.004, m=BOYA)
        # motor kapakları, havalandırma panjuru
        if D0:
            for s in (1, -1):
                g.plaka([(s * .40 - .36, 1.357, -1.03), (s * .40 + .36, 1.357, -1.03), (s * .40 + .36, 1.347, -1.46), (s * .40 - .36, 1.347, -1.46)], .016, percin=per(.10, .026, .010), m=BOYA, **PL)
                for x in (-.24, .24): g.kutu((s * .40 + x, 1.378, -1.02), (.07, .026, .06), pah=.006, m=BOYA)
                g.boru([(s * .40 - .06, 1.37, -1.38), (s * .40 - .06, 1.402, -1.38), (s * .40 + .06, 1.402, -1.38), (s * .40 + .06, 1.37, -1.38)], .0085, 5, m=CELIK)
            g.kutu((0, 1.352, -1.84), (1.02, .030, .62), pah=.006, m=BOYA); g.kutu((0, 1.372, -1.84), (.94, .014, .54), at='-y', m=KARA)
            for i in range(8): g.kutu((0, 1.385, -1.60 - i * .068), (.94, .010, .070), R=donX(.62), m=BOYA, at='-y')
            for x in (-.49, 0, .49): g.kutu((x, 1.386, -1.84), (.030, .040, .58), pah=.005, m=BOYA)
        else: g.kutu((0, 1.36, -1.84), (1.02, .05, .62), at='-y', m=BOYA)
        # sağ arka güvertede branda rulosu, solda yatay yakıt varili
        q = 12 if D0 else 7
        g.donel([(0, -.52), (.105, -.52), (.128, -.49), (.122, -.30), (.133, -.10), (.124, .12), (.134, .30), (.126, .49), (.10, .52), (0, .52)] if D0 else [(0, -.52), (.128, -.50), (.128, .50), (0, .52)], q, T=(donX(np.pi / 2), A([-.93, 1.485, -1.56])), m=BRANDA)
        g.donel([(0, -.46), (.12, -.46), (.150, -.435), (.156, -.43), (.150, -.42), (.150, -.15), (.157, -.145), (.150, -.13), (.150, .13), (.157, .145), (.150, .15), (.150, .42), (.156, .43), (.150, .435), (.12, .46), (0, .46)] if D0 else [(0, -.46), (.150, -.44), (.150, .44), (0, .46)], 16 if D0 else 8, T=(donX(np.pi / 2), A([.93, 1.515, -1.52])), m=BOYA)
        if D0:
            for z in (-1.80, -1.32): g.boru([(-.93 + .140 * np.cos(t), 1.485 + .140 * np.sin(t), z) for t in np.linspace(-.6, np.pi + .6, 11)], .010, 4, m=CELIK)
            for z in (-1.78, -1.26): g.boru([(.93 + .162 * np.cos(t), 1.515 + .162 * np.sin(t), z) for t in np.linspace(-.6, np.pi + .6, 11)], .011, 4, m=CELIK); g.kutu((.93, 1.37, z), (.30, .05, .05), m=BOYA)
            g.donel([(.030, 0), (.034, .02), (.034, .035), (0, .040)], 8, T=(np.eye(3), A([.93, 1.655, -1.52])), m=CELIK)
            # kürek ve halat (sol yan), takım sandığı (sağ yan)
            y.kutu((1.225, 1.30, -.12), (.030, .030, .86), pah=.007, m=AHSAP); y.kutu((1.226, 1.30, .40), (.016, .165, .24), pah=.012, m=CELIK); [y.kutu((1.226, 1.30, z), (.040, .055, .030), pah=.004, m=CELIK) for z in (-.40, .12)]
            g.boru([(.55 + .10 * np.sin(t * 2.1), 1.448 + .004, .95 - .0 * t - .55 * t) if 0 else (x, 1.452, z) for t, x, z in [(0, 1.05, .92), (0, 1.09, .55), (0, 1.10, .1), (0, 1.09, -.35), (0, 1.04, -.72), (0, .93, -.86), (0, .80, -.82)]], .016, 6, m=CELIK, ust=(0, 1, 0))
            g.kutu((-1.03, 1.505, -.62), (.24, .13, .46), pah=.008, m=BOYA); g.kutu((-1.03, 1.575, -.62), (.26, .018, .48), pah=.005, m=BOYA); [g.kutu((-1.165, 1.545, z), (.014, .07, .03), pah=.003, m=CELIK) for z in (-.76, -.48)]
            # tutamaklar
            for x, z in ((.62, .98), (-.30, .98)): g.boru([(x - .08, 1.44, z), (x - .08, 1.485, z), (x + .08, 1.485, z), (x + .08, 1.44, z)], .008, 5, m=CELIK)
        # egzoz (sol arka) ve arka çeki
        g.boru([(.52, 1.22, -2.30), (.52, 1.24, -2.46), (.44, 1.24, -2.53)] if D0 else [(.52, 1.22, -2.30), (.52, 1.24, -2.46)], .045, n, kapak=(0, 0), m=PAS)
        g.donel([(0, -.36), (.075, -.35), (.088, -.33), (.088, .33), (.075, .35), (0, .36)], n, T=(donZ(np.pi / 2), A([.10, 1.20, -2.45])), m=PAS)
        if D0:
            for x in (-.12, .32): g.boru([(x, 1.20 + .096 * np.cos(t), -2.45 + .096 * np.sin(t)) for t in np.linspace(0, 2 * np.pi, 13)], .010, 4, m=CELIK)
            g.boru([(-.26, 1.20, -2.45), (-.42, 1.20, -2.47), (-.50, 1.17, -2.56)], .034, 8, kapak=(0, 0), m=PAS)
            g.kutu((0, .74, -2.36), (.22, .16, .06), R=donX(.55), pah=.006, m=BOYA); th = np.linspace(0, 2 * np.pi, 13); g.boru([(.055 * np.cos(t), .70 - .055 * np.sin(t) * .6, -2.43 - .02 * np.sin(t)) for t in th], .016, 6, m=CELIK)
            g.donel([(0, -.03), (.045, -.03), (.050, .02), (.042, .03), (0, .035)], 10, T=(donX(-np.pi / 2), A([-.62, 1.16, -2.36])), m=PAS)
    # ------------------------------------------------ tekerlekler
    n = (18, 16, 9)[d]; z, yy, R = CEMBER[0]; r = R - .035; w = .15
    def teker(G, r, n, w, dis, kol, delik):  # yüzü +x (dış)
        T = (donZ(-np.pi / 2), np.zeros(3)); m = BOYA
        if d == 0: pr = [(r * .80, -w), (r, -w), (r, -w + .035), (r * .90, -w + .05), (r * .90, w - .05), (r, w - .035), (r, w), (r * .84, w), (r * .80, w - .03), (r * .72, w - .075), (r * .36, w - .045), (r * .30, w - .005), (r * .22, w + .012), (r * .20, w + .030), (0, w + .034)]
        elif d == 1: pr = [(r, -w), (r, w), (r * .80, w), (r * .72, w - .07), (r * .30, w - .02), (r * .2, w + .03), (0, w + .03)]
        else: pr = [(r, w), (0, w + .02)]; G.donel([(0, -w), (r, -w)], n, T=T, m=m)
        if d == 1: G.donel([(0, -w + .01), (r, -w + .01)], n, T=T, m=m)
        G.donel(pr, n, T=T, m=m)
        if d == 0:
            G.donel([(0, -w), (r * .80, -w)], n, T=T, m=BOYA)
            for i in range(kol):
                t = i * 2 * np.pi / kol; Q = donX(t); G.kutu(Q @ A([w - .050, r * .56, 0]), (.030, r * .50, .055), R=Q, at='-x', m=BOYA)
                t2 = t + np.pi / kol; G.donel([(0, 0), (r * .085, 0)], 8, T=(donZ(-np.pi / 2), donX(t2) @ A([w - .058, r * .55, 0]) + (.0065, 0, 0)), m=KARA)
            for i in range(8): t = i * np.pi / 4 + .2; G.percin(donX(t) @ A([w + .004, r * .262, 0]), (1, 0, 0), .017)
            for i in range(kol * 2): t = i * np.pi / kol; G.percin(donX(t) @ A([w, r * .92, 0]), (1, 0, 0), .013)
        if dis and d == 0:
            for i in range(dis): t = i * 2 * np.pi / dis; Q = donX(t); G.kutu(Q @ A([0, r + .008, 0]), (.070, .036, .050), R=Q, at='-y', m=CELIK)
    if d < 2: teker(on, r, n, w, 18, 8, 1); teker(ar, CEMBER[3][2] - .035, (16, 14, 0)[d], w, 0, 6, 1)
    else: teker(on, r, 9, w, 0, 0, 0); teker(ar, CEMBER[3][2] - .035, 7, w, 0, 0, 0)
    if d < 2: yt.donel([(.185, -.12), (.185, .12), (.160, .12), (.145, .085), (.055, .10), (0, .125)] if D0 else [(.185, -.12), (.185, .12), (0, .10)], 11 if D0 else 8, T=(donZ(-np.pi / 2), np.zeros(3)), m=CELIK)
    # ------------------------------------------------ kule (kendi uzayı: taban y=0, eksen ortada)
    n = (32, 24, 12)[d]; r0, r1, h = .92, .765, .67; k.donel([(.96, -.004), (.96, .030), (.935, .036), (r0, .036), (r1 + .004, h - .010), (r1 - .010, h), (.42, h + .030), (0, h + .034)] if d < 2 else [(.93, 0), (r1, h), (0, h + .03)], n, m=BOYA, k=38)
    if D0:
        eg = np.arctan2(r0 - r1, h - .036); 
        for yy, q in ((.085, 48), (h - .055, 40), (.315, 0)):
            rr = r0 + (r1 - r0) * (yy - .036) / (h - .046)
            for i in range(q):
                t = (i + .5) * 2 * np.pi / q
                if abs((t + np.pi) % (2 * np.pi) - np.pi) < .38 and yy < .62: continue
                N = A([np.sin(t) * np.cos(eg), np.sin(eg), np.cos(t) * np.cos(eg)]); k.percin((rr * np.sin(t), yy, rr * np.cos(t)), N, .0160)
        for t in (.95, 2.2, 3.35, 4.45, 5.45):  # dikey ek plakası
            for j in (0, 1): pass
            N = lambda q: A([np.sin(q) * np.cos(eg), np.sin(eg), np.cos(q) * np.cos(eg)]); rr = lambda yv: r0 + (r1 - r0) * (yv - .036) / (h - .046); P4 = [A([rr(yv) * np.sin(q), yv, rr(yv) * np.cos(q)]) + N(q) * .002 for q, yv in ((t - .062, .125), (t + .062, .125), (t + .074, .565), (t - .074, .565))]; k.plaka(P4, .012, percin=(.085, .022, .0115), m=BOYA, c=.004)
        for i in range(20): t = i * 2 * np.pi / 20; k.percin((.705 * np.sin(t), h + .0085, .705 * np.cos(t)), (0, 1, 0), .012)
        # görüş yarıkları
        for t in (1.55, 2.75, 4.0, 4.95): N = A([np.sin(t) * np.cos(eg), np.sin(eg), np.cos(t) * np.cos(eg)]); c0 = A([rr(.45) * np.sin(t), .45, rr(.45) * np.cos(t)]); R = eksen(N); k.kutu(c0 + N * .012, (.17, .085, .036), R=R, pah=.007, m=BOYA); k.kutu(c0 + N * .0315, (.105, .012, .003), R=R, m=KARA)
    # komutan kubbesi
    cz = -.10; q = (24, 16, 9)[d]; CT = (np.eye(3), A([.0, h + .02, cz]))
    k.donel([(.47, 0), (.47, .020), (.430, .026), (.425, .118), (.465, .122), (.468, .146), (.427, .152), (.405, .185), (.34, .234), (.24, .272), (.11, .293), (0, .298)] if D0 else [(.43, 0), (.43, .12), (.46, .13), (.41, .18), (.24, .270), (0, .298)] if d == 1 else [(.44, 0), (.44, .15), (.24, .27), (0, .298)], q, T=CT, m=BOYA, k=45)
    if D0:
        for i in range(16): t = i * 2 * np.pi / 16; k.percin((.450 * np.sin(t), h + .040, cz + .450 * np.cos(t)), (0, 1, 0), .0095)
        for i in range(6): t = i * np.pi / 3 + .3; R = donY(t); k.kutu(R @ A([0, 0, .427]) + (0, h + .092, cz), (.13, .036, .022), R=R, pah=.004, m=BOYA); k.kutu(R @ A([0, 0, .439]) + (0, h + .092, cz), (.095, .010, .002), R=R, m=KARA)
        for i in range(18): t = i * 2 * np.pi / 18; k.percin((.388 * np.sin(t), h + .02 + .201, cz + .388 * np.cos(t)), birim((np.sin(t), .9, np.cos(t))), .009)
        k.donel([(.055, 0), (.055, .035), (.040, .045), (0, .048)], 10, T=(np.eye(3), A([0, h + .310, cz])), m=BOYA); k.boru([(-.13, h + .285, cz - .02), (-.13, h + .325, cz - .02), (-.13, h + .325, cz + .12), (-.13, h + .278, cz + .12)], .009, 5, m=CELIK)
    if d < 2: k.boru([(-.50, h + .01, -.38), (-.50, h + .20, -.38)], .030, 8 if D0 else 5, m=BOYA); k.kutu((-.50, h + .235, -.38), (.085, .08, .085), pah=pc, m=BOYA)  # periskop
    if D0: k.kutu((-.50, h + .240, -.3365), (.055, .035, .004), m=CAM); k.donel([(.10, 0), (.10, .018), (.078, .030), (.078, .055), (.05, .066), (0, .068)], 12, T=(np.eye(3), A([.55, h + .012, -.20])), m=BOYA); k.donel([(.085, 0), (.080, .02), (0, .024)], 10, T=(np.eye(3), A([.42, h + .010, .42])), m=BOYA)
    # namlu yuvası (kulede)
    if d < 2:
        q = [(-.345, .095, .885), (.345, .095, .885), (.345, .600, .835), (-.345, .600, .835)]; k.plaka(q, .030, percin=per(.082, .032, .0135), m=BOYA, **PL); a0 = [(-.345, .095, .45), (.345, .095, .45), (.345, .600, .45), (-.345, .600, .45)]; P = A(q + a0); k.cokgen(P, [[0, 5, 1], [0, 4, 5], [1, 6, 2], [1, 5, 6], [2, 7, 3], [2, 6, 7], [3, 4, 0], [3, 7, 4]], m=BOYA, k=20)
        if D0: k.kutu((0, .345, .894), (.37, .31, .012), pah=.004, m=KARA)
        if D0: k.boru([(.60, .34, .58), (.69, .345, .84)], .018, 8, m=CELIK); k.donel([(.095, -.02), (.09, .03), (.06, .062), (.02, .075), (0, .076)], 12, T=(eksen((.30, .0, .95)) @ donX(np.pi / 2), A([.585, .34, .565])), m=BOYA)
    else: k.kutu((0, .345, .72), (.66, .48, .32), at='-z', m=BOYA)
    # ------------------------------------------------ namlu (ekseni köken, ileri +z)
    n = (16, 11, 6)[d]; T = (donX(np.pi / 2), np.zeros(3))
    if d < 2:
        nm.donel([(0, -.21), (.135, -.21), (.135, .21), (0, .21)], n, T=(donZ(np.pi / 2), A([0, 0, .045])), m=BOYA)
        if D0: nm.kutu((0, 0, .165), (.25, .24, .09), pah=.014, m=BOYA); [nm.percin((sx * .098, sy * .094, .210), (0, 0, 1), .013) for sx in (1, -1) for sy in (1, -1)]
        nm.donel([(.105, .17), (.105, .30), (.098, .315), (.080, .325), (.078, .40), (.066, .41), (.060, .95), (.056, 1.16), (.072, 1.175), (.074, 1.30), (.066, 1.315), (.036, 1.315), (.036, 1.18), (0, 1.18)] if D0 else [(.10, .17), (.10, .32), (.066, .40), (.057, 1.16), (.073, 1.18), (.073, 1.31), (.036, 1.312), (0, 1.25)], n, T=T, m=[BOYA])
    else: nm.donel([(.08, .0), (.062, 1.31), (0, 1.31)], n, T=T, m=BOYA)
    if D0: nm.boru([(-.095, .075, .20), (-.095, .075, .44)], .016, 6, m=CELIK)
    return dict(govde=g, yan=y, kule=k, namlu=nm, on=on, arka=ar, yolteker=yt)
YOLTEKER = [1.42, .93, .44, -.05, -.54, -1.03, -1.48]
def palet_yer(i, s, faz=0.):  # i. baklanın yeri: (R, t); s=+1 sol
    q = ((i + .5 + faz) / BAKLA % 1) * len(YOL); f = lambda w: (YOL[int(w) % len(YOL)] * (1 - w % 1) + YOL[(int(w) + 1) % len(YOL)] * (w % 1)); a, b = f(q - len(YOL) / BAKLA * .47), f(q + len(YOL) / BAKLA * .47); p = f(q) * .34 + (a + b) * .33; t = birim(b - a); u = A([0, -t[0], t[1]]) * -1.; u = A([0, t[0] * -1, t[1]]); u = A([0, -t[0], t[1]]) if 0 else birim(A([0, -t[0], t[1]])); f3 = A([0, t[1], t[0]])
    if u @ A([0, p[1] - .58, p[0]]) < 0: u = -u
    return np.stack([birim(np.cross(u, f3)), u, f3], 1), A([s * PX, p[1], p[0]])
def kemer(s, n=30):  # uzak düzeyler için palet kuşağı: dış yüz, iç yüz, yanlar. uv: u eni, v gidiş (1 = 2 bakla)
    g = Ag(); i = np.linspace(0, 1, n * 4 + 1)[:-1]; Y = YOL[(i * len(YOL)).astype(int)]; t = birim(np.roll(Y, -1, 0) - np.roll(Y, 1, 0)); a = np.unwrap(np.arctan2(t[:, 1], t[:, 0])); L = [0]  # kıvrım yoğun yerde sık, düz yerde seyrek
    for j in range(1, len(Y)):
        if abs(a[j] - a[L[-1]]) > np.radians(360 / n) or i[j] - i[L[-1]] > .16: L.append(j)
    Y = Y[L]; v = i[L]; t = t[L]; nn = np.c_[t[:, 1], -t[:, 0]]; nn *= np.sign(np.einsum('ij,ij->i', nn, Y - A([0, .58])))[:, None]; w = PW / 2; H = []; m = len(Y); P = []; F = []; U = []
    dis, ic = Y + nn * .030, Y - nn * .014; kose = [(-w, dis, .01), (w, dis, .49), (w, ic, .49), (-w, ic, .01)]
    for j in range(m):
        q = (j + 1) % m; v0, v1 = v[j] * BAKLA / 2, (v[q] if q else 1.) * BAKLA / 2
        for k in range(4):
            x0, Q0, u0 = kose[k]; x1, Q1, u1 = kose[(k + 1) % 4]; b = len(P); P += [(s * PX + x0, Q0[j, 1], Q0[j, 0]), (s * PX + x1, Q1[j, 1], Q1[j, 0]), (s * PX + x1, Q1[q, 1], Q1[q, 0]), (s * PX + x0, Q0[q, 1], Q0[q, 0])]
            if k % 2: u0, u1 = (.446, .499) if k == 1 else (.001, .054)
            F += [[b, b + 1, b + 2], [b, b + 2, b + 3]]; U += [[(u0, v0), (u1, v0), (u1, v1)], [(u0, v0), (u1, v1), (u0, v1)]]
    P, F, U = A(P), A(F), A(U); m = P[F].mean(1); fn = np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]]); 
    if (fn[0] @ (m[0] - A([s * PX, .58, 0]))) < 0: F = F[:, ::-1]; U = U[:, ::-1]
    return g.ek(P, F, U, k=50)
def bakla_uv(X, fn):  # bakla yerel üçgenleri -> (u, v): dış/iç yüz enine, yan yüzler yüksekliğe göre; her yönde ~700 px/m
    nx, nz = (np.abs(fn[:, 0]) > .8)[:, None], ((np.abs(fn[:, 2]) > .72) & (np.abs(fn[:, 0]) <= .8))[:, None]; o = X[:, :, :].copy(); u = np.where(nx, np.where(X[..., 0] > 0, .93, .57) + X[..., 1] / PW * .5, .5 + (X[..., 0] / PW + .5) * .5); return u, (X[..., 2] + np.where(nz, X[..., 1] * 1.1, 0)) / HAT / 2
def bakla():  # tek palet baklası: x eni, z gidiş yönü, y dışa. adım HAT
    g = Ag(); p = HAT; w = PW / 2; g.yol2b([(-p * .47, -.012), (-p * .47, .010), (-p * .20, .014), (-p * .13, .040), (p * .10, .040), (p * .17, .014), (p * .47, .010), (p * .47, -.012)][::-1], PW, T=(donY(np.pi / 2), np.zeros(3)), k=40, m=0)
    g.tomar([[(-.020, -.012, -.030), (.020, -.012, -.030), (.020, -.012, .030), (-.020, -.012, .030)], [(-.009, -.078, -.010), (.009, -.078, -.010), (.009, -.078, .010), (-.009, -.078, .010)]], (0, 1), m=0)
    return g
YOL, CEVRE = palet_yol(); BAKLA = 64; HAT = CEVRE / BAKLA
