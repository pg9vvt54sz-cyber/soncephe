"""6 Boğaz Kalesi: sur, yıkık sur, burç, kara kapısı, büyük tonoz, sur merdiveni, kemerli geçit, top yuvası. Modüler: sur parçaları 12 m."""
from yapi_lib import *; from m_ortak import M, sandik, halatKangal, bakirTop, fener, bayrak, direk
SH = 7.2 # sur yürüyüş yolu
def dendan(k, x0, x1, z, y, kalin=.7, kirik=0, yon='x'):
    """mazgal dişleri: 1,5 m diş, .8 m boşluk"""
    n = max(1, round((x1 - x0) / 2.3)); a = (x1 - x0) / n
    def b(u0, u1, ya, yb):
        if yon == 'x': kutuB(k, u0, u1, ya, yb, z - kalin / 2, z + kalin / 2)
        else: kutuB(k, z - kalin / 2, z + kalin / 2, ya, yb, u0, u1)
    def blk(u, yy, g, h): c = (u, yy + h / 2, z + k.j(.02)) if yon == 'x' else (z + k.j(.02), yy + h / 2, u); k.kutu(c, (g - .012, h - .012, kalin) if yon == 'x' else (kalin, h - .012, g - .012), 'blok', k.tonla(.1), None, .03, 0 if yon == 'x' else 2, .01)
    for i in range(n):
        u0 = x0 + i * a; kir = k.r.random() < kirik; h = .95 + (0 if kir else .95); m = 3 if k.d == 0 else 1
        for q in range(2 if k.d == 0 else 1): [blk(u0 + a * (j + .5) / 3, y + q * .47, a / 3, .47) for j in range(3)] if k.d == 0 else blk(u0 + a / 2, y, a, .95)
        b(u0, u0 + a, y, y + .95)
        if not kir:
            w = a * .64
            for q in range(2 if k.d == 0 else 1):
                hq = .475 if k.d == 0 else .95
                for j in range(2 if k.d == 0 else 1): g = w / (2 if k.d == 0 else 1); blk(u0 + a * .18 + g * (j + .5), y + .95 + q * hq, g, hq)
            blk(u0 + a / 2, y + 1.9, w + .12, .14); b(u0 + a * .18, u0 + a * .82, y + .95, y + 2)
def surDuvar(k, L=12, kir=None, ic=True, h=SH, kalin=2.6, kirik=.15):
    """dış yüz +z; yürüyüş yolu y = SH. x boyunca L"""
    W = box(-L / 2, -1.2, L / 2, h); W = W.difference(unary_union([Polygon(puruzlu(q + [q[0]], .22, .5, 5 + i)).buffer(0) for i, q in enumerate(kir)])) if kir else W
    zc = 0; k.levha(W, (0, 0, zc), (1, 0, 0), (0, 1, 0), kalin, 'blok', 'moloz', 'moloz', (1, 1, 1), 1.5)
    for a, b, c, d in izgaraB(W, .5): kutuB(k, a, b, c, d, -kalin / 2, kalin / 2); (kat(k, a - .25 * (a < .01 - L / 2), b + .25 * (b > L / 2 - .01), -kalin / 2, kalin / 2, d) if d > h - .01 else None)
    k.levha(box(-L / 2, -kalin / 2, L / 2, kalin / 2).difference(box(*[q for q in (min(p[0] for p in kir[0]), -9, max(p[0] for p in kir[0]), 9)]) if kir else Polygon()), (0, h + .0, 0), (1, 0, 0), (0, 0, 1), .05, 'doseme', None, 'doseme', .95, 1.5, n_ters=True)
    dendan(k, -L / 2, L / 2, kalin / 2 - .35, h, .7, kirik) if not kir else [dendan(k, a, b, kalin / 2 - .35, h, .7, .5) for a, b in ((-L / 2, min(p[0] for p in kir[0]) - .6), (max(p[0] for p in kir[0]) + .6, L / 2)) if b - a > 1]
    k.kutu((0, 1.1, kalin / 2 + .12), (L, .3, .3), 'blok', .95, None, .05, 0) if not kir else None
    if k.d == 0: # yüzeyden taşan/eksik taşlar
        for _ in range(26): x, y = k.j(L / 2 - .5), k.r.uniform(.4, h - .5); (k.kutu((x, y, kalin / 2 + .03), (k.r.uniform(.45, .9), k.r.uniform(.3, .42), .12), 'blok', k.tonla(.14), None, .035, 0, .015) if W.contains(box(x - .5, y - .3, x + .5, y + .3)) else None)
def surYikik(k): surDuvar(k, 12, [[(-2.6, SH + 1), (-2.2, 4.8), (-.8, 2.6), (1.4, 2.2), (2.9, 4.4), (3.4, SH + 1)]]); [k.kutu((.4 + k.j(.12), SH + .05 + k.j(.01), -.95 + i * .31), (7.4 + k.j(.3), .07, .28), 'tahta', k.tonla(.14), None, .012, 0) for i in range(4)]; [k.kutu((.4, SH - .07, z), (7, .16, .14), 'tahta', .7, None, .012, 0) for z in (-.85, -.1)]; kat(k, -3.3, 4.1, -1.15, .15, SH + .05); k.moloz((.3, 0, 2.4), 3.2, 60, bo=(.3, .9), yuk=1.4); k.moloz((.4, 0, -2.6), 2.8, 46, bo=(.3, .8), yuk=1.2); [k.tas((x, y, z), (1.1, .8, .9), 'blok') for x, y, z in ((-.4, .3, 3.2), (1.8, .3, 2.6), (.6, .4, -2.9))]; kutuB(k, -1.5, 2.3, 0, .8, 1.3, 3.2); kutuB(k, -1.4, 2.2, 0, .7, -3.4, -1.3)
def burc(k, R=5.2, h=9.4):
    """yuvarlak köşe burcu: içi dolu, üstü surdan çıkılan top yeri"""
    k.torna([(R + .55, -1.5), (R + .25, 1.4), (R, 1.6), (R, h - 1.2), (R + .28, h - .9), (R + .28, h)], 'blok', 1, 36); k.torna([(0, h), (R + .28, h)], 'doseme', .95, 36); n = 14
    for i in range(n):
        a = i / n * 2 * pi + .1; d = V(cos(a), 0, sin(a)); Rm = np.column_stack([np.cross(V(0, 1, 0), d), V(0, 1, 0), d]); g = 2 * pi * R / n
        if sin(a) < -.86 or cos(a) < -.86: continue # surdan giriş: iki sur kolu (−z ve −x)
        k.kutu(d * (R - .1) + V(0, h + .45, 0), (g + .02, .9, .7), 'blok', k.tonla(.08), Rm, .03, 0); k.kutu(d * (R - .1) + V(0, h + 1.35, 0), (g * .62, .9, .7), 'blok', k.tonla(.1), Rm, .03, 0) if k.r.random() < .8 else None
        x, z = d[0] * (R - .1), d[2] * (R - .1); kutuB(k, x - .55, x + .55, h, h + .95, z - .55, z + .55)
    for i in range(-5, 5): z0, z1 = i * 1.0, i * 1.0 + 1; zz = max(abs(z0), abs(z1)); w = sqrt(max(0, (R + .1) ** 2 - min(abs(z0), abs(z1)) ** 2)) * .97; kutuB(k, -w, w, 0, h, z0, z1); kat(k, -w, w, z0, z1, h)
    R2 = R + .02
    for i in range(3): a = pi / 2 + (i - 1) * .9; d = V(cos(a), 0, sin(a)); k.kutu(d * R2 + V(0, 4.2, 0), (.34, 1.1, .12), 'demir', .12, np.column_stack([np.cross(V(0, 1, 0), d), V(0, 1, 0), d]), 0, 1)
def kemerTas(k, c, u, r, g, dz, kat_='blok', n=17, a0=0, a1=pi, atla=(), ters=V(0, 0, 1)):
    """kemer taşları: merkez c, yatay u, derinlik ters yönünde dz"""
    n = n if k.d == 0 else max(5, n // 2) if k.d == 1 else 6
    for i in range(n):
        a = a0 + (a1 - a0) * (i + .5) / n
        if any(p < a < q for p, q in atla): continue
        d = u * cos(a) + V(0, 1, 0) * sin(a); t = np.cross(d, ters); k.kutu(c + d * (r + g / 2), ((r + g / 2) * (a1 - a0) / n - .012, g * (1 + k.j(.05)), dz), kat_, k.tonla(.1), np.column_stack([t, d, ters]), .03, 0)
def tonoz(k, c, u, w, r, g, D, a0=0, a1=pi, delik=None, n=20, kat_='moloz', ek=None, sirt=True):
    """beşik tonoz kabuğu: eksen w yönünde D uzunluğunda. delik(a 0..1, s 0..1) → açık"""
    n = n if k.d == 0 else 10 if k.d == 1 else 6; m = max(1, round(D / (.9 if k.d == 0 else 2.2))) if k.d < 2 else 2; yuk = V(0, 1, 0); o = OLC['blok']; A = lambda i: a0 + (a1 - a0) * i / n
    Dl = lambda i, j: 0 <= i < n and 0 <= j < m and delik is not None and delik((i + .5) / n, (j + .5) / m)
    for i in range(n):
        for j in range(m):
            if Dl(i, j): continue
            s0, s1 = D * j / m, D * (j + 1) / m; d0, d1 = u * cos(A(i)) + yuk * sin(A(i)), u * cos(A(i + 1)) + yuk * sin(A(i + 1)); q = k.tonla(.05) if k.d == 0 else (1, 1, 1)
            for R_, sg, kt in ((r, -1, 'blok'), (r + g, 1, kat_)) if sirt else ((r, -1, 'blok'),):
                P = np.array([c + d0 * R_ + w * s0, c + d1 * R_ + w * s0, c + d1 * R_ + w * s1, c + d0 * R_ + w * s1]); N = np.array([d0, d1, d1, d0]) * sg; U = [(s0 / o, A(i) * R_ / o), (s0 / o, A(i + 1) * R_ / o), (s1 / o, A(i + 1) * R_ / o), (s1 / o, A(i) * R_ / o)]; T = np.array([[0, 1, 2], [0, 2, 3]]); T = T[:, ::-1] if np.cross(P[1] - P[0], P[2] - P[0]) @ N[0] < 0 else T; k.ham(P, N, U, T, kt, q)
            for di, dj in ((-1, 0), (1, 0), (0, -1), (0, 1)): # kırık kenarların kalınlığı
                if not (Dl(i + di, j + dj) or dj and not 0 <= j + dj < m): continue
                if di: d, s = (d0 if di < 0 else d1), None; P = np.array([c + d * r + w * s0, c + d * r + w * s1, c + d * (r + g) + w * s1, c + d * (r + g) + w * s0]); nn = (np.cross(w, d) if di < 0 else -np.cross(w, d))
                else: s = s0 if dj < 0 else s1; P = np.array([c + d0 * r + w * s, c + d1 * r + w * s, c + d1 * (r + g) + w * s, c + d0 * (r + g) + w * s]); nn = w * dj
                T = np.array([[0, 1, 2], [0, 2, 3]]); T = T[:, ::-1] if np.cross(P[1] - P[0], P[2] - P[0]) @ nn < 0 else T; k.ham(P, np.tile(nn, (4, 1)), [(0, 0), (.35, 0), (.35, .3), (0, .3)], T, 'moloz', .9)
def buyukTonoz(k):
    """kemerli büyük top salonu: 20 × 17 m; ön (+z) dev kemerle Boğaz'a açılır; sağda avluya açık; tavanı yarı yıkık"""
    D = 15; R = 8.2; yk = 2.6; Z0 = -D / 2; k.levha(box(-10.4, -D / 2 - .4, 10.4, D / 2 + 2.2), (0, -.55, 0), (1, 0, 0), (0, 0, 1), 1.3, 'doseme', None, 'moloz', .92, 1.5, n_ters=True); kat(k, -10.4, 10.4, -D / 2 - .4, D / 2 + 2.2, .1)
    delik = lambda a, s: (abs(a - .68) < .07 + .035 * sin(s * 17) and .12 < s < .42) or (.02 < a < .46 + .05 * sin(s * 13) and .1 < s < .97) or (abs(a - .5) < .06 and .5 < s < .7)
    c = V(0, yk, Z0); tonoz(k, c, V(1, 0, 0), V(0, 0, 1), R, .8, D, delik=delik, n=26) # a = 0 sağ
    kemerTas(k, V(0, yk, D / 2 + .5), V(1, 0, 0), R - .06, 1.15, 1.1, n=31); kemerTas(k, V(0, yk, Z0 + .5), V(1, 0, 0), R - .06, 1.0, .9, n=27, atla=((.75, 1.1),)); kemerTas(k, V(0, yk, .3), V(1, 0, 0), R - .16, .5, .8, n=27, atla=((-.1, 1.5),))
    # ayaklar ve yan duvarlar
    for s in (-1, 1):
        for z in (Z0 + .5, .3, D / 2 + .5):
            if s > 0 and z == .3: continue # sağ orta ayak yıkık: avlu ve sur merdiveni görünür
            y = 0.1
            while y < yk: b = .42; k.kutu((s * (R + .35), y + b / 2, z), (1.3, b - .012, 1.3 if z > 1 else 1.1), 'blok', k.tonla(.08), None, .03, 0); y += b
            k.kutu((s * (R + .3), yk + .03, z), (1.5, .22, 1.5), 'blok', 1.03, None, .05, 0); kutuB(k, s * R - .3 * (s < 0) - (1 if s < 0 else .3), s * R + (1 if s > 0 else .3), 0, yk + 2.2, z - .65, z + .65)
    o, u, W = duvar(k, (-R - .5, D / 2), (-R - .5, -D / 2), 0, yk + 1.2, [(8.4, 11.6, .1, 3.3, 'k')], None, .9, 'blok', None, ic='blok', tohum=3); sove(k, o, u, (8.4, 11.6, .1, 3.3, 'k'), .9, -1)
    # arka duvar: kemerli kapı + yıkık üst
    AW = unary_union([box(-R - .9, 0, R + .9, yk), Point(0, yk).buffer(R + .7)]).intersection(box(-10, 0, 10, 20)); AW = AW.difference(Polygon(puruzlu([(1.5, 12), (1.9, 8.8), (3.4, 7), (5.4, 5.6), (8, 5.2), (10, 6), (10, 12), (1.5, 12)], .3, .5, 3)).buffer(0)).difference(unary_union([kemerP(-1.5, 1.5, .1, 2.6), kemerP(-6.3, -4.3, 1.4, 2.8), kemerP(4.3, 6.3, 1.4, 2.8)])); k.levha(AW, (0, 0, Z0 - .2), (1, 0, 0), (0, 1, 0), .8, 'blok', 'moloz', 'moloz', 1, 1.5); [kutuB(k, a, b, c_, d, Z0 - .6, Z0 + .2) for a, b, c_, d in izgaraB(AW, .5)]; sove(k, V(0, 0, Z0 - .2), V(1, 0, 0), (-1.5, 1.5, .1, 4.1, 'k'), .8, 1)
    k.blokMoloz((5.6, .1, -1.6), 2.7, 22, yuk=.9); [k.kirikTas((x, .3, z), (b * 1.3, b * .8, b), 'blok', (1.12, .99, .84)) for x, z, b in ((7, 2.4, 1.2), (5.8, 4.6, .8), (3.2, -3.6, .7), (6.6, -4.6, 1.3), (7.4, .2, 1))]; kutuB(k, 4.4, 7.8, 0, .8, -2.9, 2.9)
    k.torbaSira((-4.6, .1, D / 2 - .1), (4.4, .1, D / 2 - .1), 5); k.torbaSira((-4.6, .1, D / 2 - .45), (4.4, .1, D / 2 - .45), 3); kutuB(k, -4.7, 4.5, 0, .9, D / 2 - .7, D / 2 + .2)
    for x, y, z, w in ((-.4, .1, 6, .06), (.9, .1, 6.1, -.1), (3.3, .1, 6.1, .1), (-8, .1, 2.6, 1.5), (-7.9, .1, 3.9, 1.6), (-7.95, .62, 3.2, 1.5)): sandik(k, 1.05, .52, .6, (x, y, z), w)
    kutuB(k, -1, 3.9, 0, .65, 5.7, 6.5, 'tahta'); kutuB(k, -8.4, -7.5, 0, 1.1, 2, 4.5, 'tahta'); halatKangal(k, (2.4, .1, 5), .42); sandik(k, .9, .5, .6, (-6.6, .1, -4.4), .3); fener(k, (-6.6, .63, -4.4), 1.25, 0, False, 6); kutuB(k, -7.1, -6.1, 0, .6, -4.8, -4, 'tahta'); k.kalas((-7.3, 2.2, .3), (-6.6, 2.2, .3), .07); fener(k, (-6.65, 1.66, .3), 1, 0, True, 6); k.G += [[0, .12, 3], [-3, .12, -3], [2, .12, -5], [-6, .12, 5]]
def surMerdiven(k, L=10.8, w=2.6):
    """avludan sur yoluna taş merdiven: x− dan x+ ya çıkar; arkası dolu"""
    n = 30 if k.d == 0 else 12 if k.d == 1 else 6
    for i in range(n): x0 = -L / 2 + L * i / n; h = SH * (i + 1) / n; k.kutu((x0 + L / n / 2, h / 2 - .1, 0), (L / n + .005, h + .2, w - .5), 'blok', k.tonla(.07), None, .02, 2)
    P = Polygon([(-L / 2, -.5), (L / 2, -.5), (L / 2, SH - .1), (-L / 2, 0)]); PB = Polygon([(-L / 2, -.5), (L / 2, -.5)] + [q for i in range(n - 1, -1, -1) for q in ((-L / 2 + L * (i + 1) / n, SH * (i + 1) / n), (-L / 2 + L * i / n, SH * (i + 1) / n))]); [k.levha(PB, (0, 0, q), (1, 0, 0), (0, 1, 0), .3, 'blok', 'blok', 'blok', 1, 1.5) for q in (-w / 2 + .15, w / 2 - .15)]; kat(k, -L / 2, L / 2, -w / 2, w / 2, 'x', 0, SH)
    for i in range(12): a, b = -L / 2 + L * i / 12, -L / 2 + L * (i + 1) / 12; (kutuB(k, a, b, 0, SH * i / 12 - .35, -w / 2 + .1, w / 2 - .05) if i else None)
    kat(k, L / 2 - .01, L / 2 + 1.4, -w / 2, w / 2, SH); k.kutu((L / 2 + .7, SH / 2 - .1, 0), (1.4, SH + .2, w - .1), 'blok', 1, None, .03, 1); kutuB(k, L / 2, L / 2 + 1.4, 0, SH, -w / 2, w / 2)
def kemerliGecit(k, L=12):
    """avlu kenarında iç içe kemerli uzun geçit: x boyunca yürünür, 4,4 m geniş"""
    k.levha(box(-L / 2, -2.9, L / 2, 2.9), (0, -.4, 0), (1, 0, 0), (0, 0, 1), 1, 'doseme', None, 'moloz', .9, 1.5, n_ters=True); kat(k, -L / 2, L / 2, -2.9, 2.9, .1); tonoz(k, V(-L / 2, 2.1, 0), V(0, 0, 1), V(1, 0, 0), 2.2, .5, L, n=14)
    for s, AC in ((-1, []), (1, [(1.4, 4.2, .1, 2.9, 'k'), (7.8, 10.6, .1, 2.9, 'k')])): a, b = ((-L / 2, s * 2.5), (L / 2, s * 2.5)) if s > 0 else ((L / 2, s * 2.5), (-L / 2, s * 2.5)); o, u, W = duvar(k, a, b, 0, 5.1, AC, None, .6, 'blok', None, ic='blok', tohum=6 + s); [sove(k, o, u, q, .6) for q in AC]
    for x in np.linspace(-L / 2 + .3, L / 2 - .3, 4): kemerTas(k, V(x, 2.1, 0), V(0, 0, 1), 2.0, .34, .5, n=11, ters=V(1, 0, 0)); [k.kutu((x, 1.1, s * 2.15), (.5, 2, .34), 'blok', k.tonla(.06), None, .03, 1) for s in (-1, 1)]
    k.levha(box(-L / 2, -2.8, L / 2, 2.8), (0, 5.05, 0), (1, 0, 0), (0, 0, 1), .14, 'doseme', None, 'blok', .95, 1.5, n_ters=True); kutuB(k, -L / 2, L / 2, 4.3, 5.1, -2.8, 2.8); kat(k, -L / 2, L / 2, -2.8, 2.8, 5.12)
    for x in (-3.6, 2.4): k.kalas((x, 2.9, -2.2), (x, 2.9, -1.75), .06); fener(k, (x, 2.36, -1.8), 1, 0, True, 6)
    k.G += [[-4, .12, 0], [0, .12, .5], [4, .12, -.4]]
def karaKapi(k):
    """iki kuleli kale kapısı; geçit z boyunca 3,6 m"""
    for s in (-1, 1):
        k.kutu((s * 4.3, 4.2, 0), (4.6, 9.6, 5), 'blok', 1, None, .08, 0) if k.d == 2 else [k.levha(box(-2.3, -1, 2.3, 9), (s * 4.3, 0, z), (q, 0, 0), (0, 1, 0), .1, 'blok', None, None, 1, 1.5) for z, q in ((2.5, 1), (-2.5, -1))] + [k.levha(box(-2.5, -1, 2.5, 9), (s * 4.3 + t * 2.3, 0, 0), (0, 0, -t), (0, 1, 0), .1, 'blok', None, None, 1, 1.5) for t in (-1, 1)] + [k.levha(box(-2.3, -2.5, 2.3, 2.5), (s * 4.3, 9, 0), (1, 0, 0), (0, 0, 1), .1, 'doseme', None, None, 1, 1.5, n_ters=True)]
        kutuB(k, s * 4.3 - 2.3, s * 4.3 + 2.3, 0, 9, -2.5, 2.5); dendan(k, s * 4.3 - 2.3, s * 4.3 + 2.3, 2.15, 9, .6, .2); dendan(k, s * 4.3 - 2.3, s * 4.3 + 2.3, -2.15, 9, .6, .2)
        if k.d < 2: [kose(k, s * 4.3 + a * 2.2, b * 2.4, 0, 9, .5) for a in (-1, 1) for b in (-1, 1)]
        k.kutu((s * 4.3, 5.6, 2.56), (.3, 1.3, .1), 'demir', .1, None, 0, 1)
    W = box(-2, 0, 2, 7.2).difference(kemerP(-1.8, 1.8, 0, 2.6)); [k.levha(W, (0, 0, z), (q, 0, 0), (0, 1, 0), .9, 'blok', 'blok', 'blok', 1, 1.5) for z, q in ((2, 1), (-2, -1))]; tonoz(k, V(0, 2.6, -1.6), V(1, 0, 0), V(0, 0, 1), 1.8, .3, 3.2, n=12, sirt=False); [sove(k, V(0, 0, z), V(q, 0, 0), (-1.8, 1.8, 0, 4.4, 'k'), .9) for z, q in ((2, 1), (-2, -1))]
    for a, b, c, d in izgaraB(W, .4): kutuB(k, a, b, c, d, -2.45, 2.45)
    kat(k, -2, 2, -2.45, 2.45, 7.2); k.levha(box(-2, -2.45, 2, 2.45), (0, 7.15, 0), (1, 0, 0), (0, 0, 1), .1, 'doseme', None, None, 1, 1.5, n_ters=True); dendan(k, -2, 2, 2.1, 7.2, .6); R = (.6, .48, .38)
    for s in (-1, 1): k.kutu((s * 1.75, 1.9, -.4 - .85), (.12, 3.6, 1.7), 'tahta', R, None, .01, 1); [k.kutu((s * 1.68, y, -1.25), (.05, .12, 1.66), 'pas', .8, None, .004, 2) for y in (.5, 1.6, 2.7, 3.4)] if k.d < 2 else None
    k.kalas((1.3, 2.9, 2.5), (1.3, 2.9, 2.9), .06) ; fener(k, (1.3, 2.38, 2.85), 1, 0, True, 6); k.kalas((-1.3, 2.9, 2.5), (-1.3, 2.9, 2.9), .06); fener(k, (-1.3, 2.38, 2.85), 1, 0, True, 6)
def sahilTopu(k):
    """ağır kıyı topu: döner demir kundak, namlu +z"""
    c = (.66, .7, .66); k.torna([(0, 0), (2.1, 0), (2.1, .14), (1.9, .2), (0, .2)], 'doseme', .95, 24); k.torna([(1.0, .2), (1.0, .34), (.85, .4), (.85, .6), (0, .6)], 'demir', c, 20)
    for x in (-.52, .52): k.levha(Polygon([(-1.3, .5), (1.0, .5), (.55, 1.75), (.1, 1.95), (-.35, 1.75), (-1.3, .9)]), (x, 0, 0), (0, 0, 1), (0, 1, 0), .09, 'demir', 'demir', 'demir', c)
    k.kutu((0, .62, -.2), (1.1, .1, 2.2), 'demir', c)
    with k.it(0, 1.72, .1, 0, -.1): k.boru([(0, 0, -1.5), (0, 0, -1.46), (0, 0, -.9), (0, 0, .4), (0, 0, .42), (0, 0, 1.5), (0, 0, 1.52), (0, 0, 3.7), (0, 0, 3.72), (0, 0, 3.95)], [.2, .27, .29, .26, .22, .2, .165, .125, .145, .145], 'demir', c, 18); k.kutu((0, 0, -1.5), (.4, .42, .2), 'demir', c, None, .04); k.boru([(-.62, 0, 0), (.62, 0, 0)], .1, 'demir', c, 10)
    k.boru([(.62, 1.2, -.5), (.86, 1.2, -.5)], .025, 'demir', c, 6); k.boru([(.86, 1.2 + sin(a) * .28, -.5 + cos(a) * .28) for a in [i * pi / 8 for i in range(16)]], .02, 'pas', .9, 5, kapali=True) if k.d < 2 else None; [k.boru([(-1.3 + i * .22, .2, -1.7), (-1.3 + i * .22, .78, -1.7), (-1.3 + i * .22, .9, -1.7)], [.09, .09, .02], 'pas', .85, 10) for i in range(4)] if k.d < 2 else None
def topYuvasi(k): k.torna([(3.9, -.4), (3.7, .02), (0, .05)], 'doseme', .95, 28); sahilTopu(k); [k.torbaSira((cos(a) * 3.3, .05, sin(a) * 3.3), (cos(a + .44) * 3.3, .05, sin(a + .44) * 3.3), 5) for a in [pi * .06 + i * .44 for i in range(6) if i not in (2, 3)]]; [kutuB(k, cos(a + .22) * 3.3 - .7, cos(a + .22) * 3.3 + .7, 0, .85, sin(a + .22) * 3.3 - .4, sin(a + .22) * 3.3 + .4, 'toprak') for a in [pi * .06 + i * .44 for i in range(6) if i not in (2, 3)]]
E4 = 'beton'
MODEL = {'BlokMoloz': M(lambda k: k.blokMoloz((0, 0, 0), 1.35, 9, bo=(.35, .9), yuk=.45), [(-.8, .8, 0, .6, -.8, .8, 'beton')], uz=220, tohum=19), 'SurDuvar': dict(f=surDuvar, uz=700), 'SurKisa': dict(f=lambda k: surDuvar(k, 3.2), uz=700), 'SurYikik': dict(f=surYikik, uz=700), 'Burc': dict(f=burc, uz=800), 'BuyukTonoz': dict(f=buyukTonoz, uz=800, ayna=1), 'SurMerdiven': dict(f=surMerdiven, uz=420), 'KemerliGecit': dict(f=kemerliGecit, uz=480), 'KaraKapi': dict(f=karaKapi, uz=700), 'KiyiTopu': M(topYuvasi, [(-1, 1, 0, 1.9, -1.5, 1.4, 'metal'), (-.2, .2, 1.3, 2.1, 1.4, 4, 'metal')], uz=320, top=1)}
