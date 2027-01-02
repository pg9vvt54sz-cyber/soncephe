"""Boğaz Komuta Kalesi (haritanın ortası): iç kale, taşla örülü dış duvar, köşe kulesi, dış kapı. Kır: yıkık köprü, yanık evler, ev enkazı."""
from yapi_lib import *; import m_koy; from m_koy import evGovde, zeminKat, doseme; from m_kale import dendan, kemerTas, tonoz
from m_ortak import M, sandik, fener, bayrak, direk, fici, kup, halatKangal
KARA = (.17, .155, .145); ISLI = (.50, .455, .42) # yanmış ahşap, isli sıva
def icKale(k):
    """22 × 18 m, iki kat + çatı terası (9,4 m) + gözetleme kulesi. Üç kemerli kapı; kuzeydoğu köşesi top atışıyla yıkılmış"""
    w, d, t, H, h1, h2 = 22, 18, 1.2, 9.4, 4.8, 9.4; x, z = w / 2 - t / 2, d / 2 - t / 2
    k.levha(box(-w / 2 - .5, -d / 2 - .5, w / 2 + .5, d / 2 + .5), (0, -.55, 0), (1, 0, 0), (0, 0, 1), 1.3, 'doseme', None, 'blok', .92, 1.5, n_ters=True); kat(k, -w / 2 - .5, w / 2 + .5, -d / 2 - .5, d / 2 + .5, .1)
    ust = [(2.2, 3.5, 5.9, 7.9, 'k'), (5.9, 7.2, 5.9, 7.9, 'k'), (10.35, 11.65, 5.9, 7.9, 'k'), (14.8, 16.1, 5.9, 7.9, 'k'), (18.5, 19.8, 5.9, 7.9, 'k')]; yan = [(2.4, 3.6, 5.9, 7.9, 'k'), (7.2, 8.4, 5.9, 7.9, 'k'), (12, 13.2, 5.9, 7.9, 'k')]; alt = [(3.1, 3.9, 1.5, 3.2, 'k'), (6.4, 7.2, 1.5, 3.2, 'k'), (14.8, 15.6, 1.5, 3.2, 'k'), (18.1, 18.9, 1.5, 3.2, 'k')]
    Y = {'o': ((-x - t / 2, z), (x + t / 2, z), [(9.5, 12.5, .1, 4.0, 'k')] + alt + ust, None), 's': ((x, z - t / 2), (x, -z + t / 2), [(6.5, 9.1, .1, 3.8, 'k'), (2.4, 3.2, 1.5, 3.2, 'k')] + yan[:2], [[(10.2, H + .1), (10.9, 7.6), (12.2, 6.6), (13.3, 4.9), (14.5, 3.7), (15.7, 3.2), (15.7, H + .1)]]), 'a': ((x + t / 2, -z), (-x - t / 2, -z), [(9.5, 12.5, .1, 4.0, 'k')] + alt[1:] + ust[1:], [[(-.1, H + .1), (-.1, 3.2), (1.6, 3.6), (2.6, 5.2), (4.3, 6.3), (4.9, 8.2), (5.8, H + .1)]]), 'l': ((-x, -z + t / 2), (-x, z - t / 2), [(2.4, 3.2, 1.5, 3.2, 'k'), (12, 12.8, 1.5, 3.2, 'k')] + yan, None)}
    for y, (a, b, AC, kir) in Y.items():
        o, u, W = duvar(k, a, b, 0, H, AC, kir, t, 'blok', None, ic='blok', tohum=51 + ord(y), iz=1.5)
        for q in AC: (sove(k, o, u, q, t) if W.buffer(.1).contains(box(q[0], q[2], q[1], q[3]).exterior) else None)
    for a, b, yy in ((-1, 1, 9), (1, 1, 9), (-1, -1, 9), (1, -1, 3)): kose(k, a * x, b * z, .1, yy - .1, 1.25)
    # taşıyıcı payandalar ve silme
    for X in (-7.6, 7.6): [loft(k, [[(X - .6, y0, s * (d / 2 - .05)), (X + .6, y0, s * (d / 2 - .05)), (X + .6, y0, s * (d / 2 + e)), (X - .6, y0, s * (d / 2 + e))] for y0, e in ((-.3, 1.15), (3.4, .8), (5.1, .08))], 'blok', .97, False, False, False) or kutuB(k, X - .6, X + .6, 0, 4, min(s * d / 2, s * (d / 2 + .9)), max(s * d / 2, s * (d / 2 + .9))) for s in (1, -1) if not (X > 0 and s < 0)]
    k.kutu((0, 5.05, d / 2 + .06), (w + .2, .26, .24), 'blok', .96, None, .04, 0); k.kutu((-w / 2 - .06, 5.05, 0), (.24, .26, d), 'blok', .96, None, .04, 2); k.kutu((-3, 5.05, -d / 2 - .06), (w - 6, .26, .24), 'blok', .96, None, .04, 0)
    # katlar: ahşap ara kat (batı merdiveni), taş teras (doğu merdiveni); ortada taş ayaklar
    KR = Polygon(puruzlu([(6.4, -9), (5.6, -6.6), (7.2, -4.4), (9.2, -3.4), (11, -3.2), (11, -9), (6.4, -9)], .25, .5, 4)).buffer(0)
    P = box(-w / 2 + .9, -d / 2 + .9, w / 2 - .9, d / 2 - .9); K1 = P.difference(box(-9.85, -1.3, -8.0, 5.7)).difference(KR); K2 = P.difference(box(8.0, -1.3, 9.85, 5.7)).difference(KR.buffer(.5)); K1, K2 = (max(q.geoms, key=lambda g: g.area) if hasattr(q, 'geoms') else q for q in (K1, K2))
    k.levha(K1, (0, h1 - .05, 0), (1, 0, 0), (0, 0, 1), .1, 'tahta', 'tahta', 'kalas', (.86, .78, .7), 1.5, n_ters=True); k.levha(K2, (0, h2 - .17, 0), (1, 0, 0), (0, 0, 1), .34, 'doseme', 'kalas', 'moloz', .95, 1.5, n_ters=True)
    for a, b, c, e in izgaraB(K1, .5): kat(k, a, b, c, e, h1); kutuB(k, a, b, h1 - .2, h1 - .05, c, e, 'tahta')
    for a, b, c, e in izgaraB(K2, .5): kat(k, a, b, c, e, h2); kutuB(k, a, b, h2 - .34, h2 - .05, c, e)
    if k.d < 2:
        for y, e, PO in ((h1, .2, K1), (h2 - .3, .24, K2)):
            for i in range(15):
                X = -9.1 + i * 1.3; L = PO.intersection(LineString([(X, -9), (X, 9)]))
                for g in (L.geoms if hasattr(L, 'geoms') else [L]):
                    if g.length > .5: c = list(g.coords); k.kalas((X, y - .1 - e / 2, c[0][1]), (X, y - .1 - e / 2, c[-1][1]), .16, e)
            for Z in (-3.6, 3.6): k.kalas((-9.8, y - .5, Z), (4.6 if y > 5 and Z < 0 else 9.8, y - .5, Z), .34, .36, renk=(.8, .7, .6))
    for X in (-4.6, 4.6):
        for Z in (-3.6, 3.6):
            for y0, y1 in ((.1, h1 - .68), (h1, h2 - .98)):
                if y0 > 1 and X > 0 and Z < 0: continue
                k.kutu((X, y0 + .14, Z), (1.15, .28, 1.15), 'blok', 1, None, .05, 0); k.kutu((X, (y0 + y1) / 2, Z), (.82, y1 - y0, .82), 'blok', k.tonla(.05), None, .05, 1); k.kutu((X, y1 - .14, Z), (1.1, .28, 1.1), 'blok', 1, None, .05, 0); kutuB(k, X - .5, X + .5, y0, y1, Z - .5, Z + .5)
    merdivenIc(k, -9.75, -8.15, 5.6, -1.2, .1, h1); merdivenIc(k, 8.15, 9.75, 5.6, -1.2, h1, h2)
    for X, Y_ in ((-7.95, h1), (7.95, h2)): # merdiven boşluğunun korkuluğu
        for a, b in (((X, -.6), (X, 5.75)), ((X, 5.75), (X + (-1.9 if X < 0 else 1.9), 5.75))):
            [k.kalas((a[0], Y_ + yy, a[1]), (b[0], Y_ + yy, b[1]), .07, .07) for yy in (.5, .95)]; [k.kalas((a[0] + (b[0] - a[0]) * i / 4, Y_ - .1, a[1] + (b[1] - a[1]) * i / 4), (a[0] + (b[0] - a[0]) * i / 4, Y_ + .98, a[1] + (b[1] - a[1]) * i / 4), .08) for i in range(5)]
        kutuB(k, X - .06, X + .06, Y_, Y_ + .95, -.6, 5.75, 'tahta'); kutuB(k, min(X, X + (-1.9 if X < 0 else 1.9)), max(X, X + (-1.9 if X < 0 else 1.9)), Y_, Y_ + .95, 5.69, 5.81, 'tahta')
    # teras mazgalları: yıkık köşede yok
    dendan(k, -w / 2, w / 2, d / 2 - .35, h2, .7, .15); dendan(k, -w / 2 + .7, 4.6, -d / 2 + .35, h2, .7, .35); dendan(k, -d / 2 + .7, d / 2 - .7, -w / 2 + .35, h2, .7, .15, 'z'); dendan(k, -1.2, d / 2 - .7, w / 2 - .35, h2, .7, .3, 'z')
    # gözetleme kulesi (kuzeybatı köşe) ve bayrak
    a0, a1, b0, b1, yt = -11.25, -6.4, -9.25, -4.4, 15.2
    for a, b in (((a0, b1), (a1, b1)), ((a1, b1), (a1, b0)), ((a1, b0), (a0, b0)), ((a0, b0), (a0, b1))): o, u, W = duvar(k, a, b, h2 - .4, yt - h2 + .4, [(1.95, 2.9, 3.0, 4.9, 'k')], None, .7, 'blok', None, ic=None, tohum=7, carp=False); sove(k, o, u, (1.95, 2.9, 3.0, 4.9, 'k'), .7)
    for a in (a0, a1): [kose(k, a, b, h2, yt - h2, .8) for b in (b0, b1)]
    k.levha(box(a0 - .1, b0 - .1, a1 + .1, b1 + .1), (0, yt - .1, 0), (1, 0, 0), (0, 0, 1), .2, 'doseme', None, 'blok', .95, 1.5, n_ters=True); kutuB(k, a0 - .35, a1 + .35, h2, yt, b0 - .35, b1 + .35); kat(k, a0 - .3, a1 + .3, b0 - .3, b1 + .3, yt)
    dendan(k, a0 - .3, a1 + .3, b0, yt, .6, .1); dendan(k, a0 - .3, a1 + .3, b1, yt, .6, .2); dendan(k, b0 + .3, b1 - .3, a0, yt, .6, .1, 'z'); dendan(k, b0 + .3, b1 - .3, a1, yt, .6, .1, 'z')
    direk(k, (-8.8, yt, -6.8), 7.2, .09); bayrak(k, (-8.8, yt + 7.1, -6.8), 4.2); k.resim('bayrak', (-2.1, 4.95 - 2.4 + 5.6, d / 2 + .1), (1, 0, 0), (0, 1, 0), 0.01, 0.01, 1, 1) if 0 else None
    # yıkık köşe döküntüsü: içeride ve dışarıda
    k.blokMoloz((11.6, 0, -9.4), 4.0, 34, yuk=1.7); k.blokMoloz((8.2, .1, -6.4), 2.3, 18, yuk=.8); kutuB(k, 9.6, 13.6, 0, .85, -11.6, -7.6); kutuB(k, 11.2, 13, 0, 1.5, -10.6, -8.6); kutuB(k, 5.9, 9.5, .1, .6, -7.7, -5.6); kutuB(k, 7, 9.5, .1, .95, -7.9, -4.9)
    for a, b in (((6.2, h1 - .3, -3.4), (9.4, .5, -7.2)), ((4.8, h1 - .2, -5.6), (8, .3, -8)), ((5.2, h2 - .6, -4.2), (8.8, h1 + .1, -3.6))): k.kalas(a, b, .2, .24)
    # içerisi: karargâh eşyası
    k.torbaSira((-3.9, .1, 7.0), (-1.9, .1, 7.0), 5); k.torbaSira((1.9, .1, 7.0), (3.9, .1, 7.0), 5); kutuB(k, -4, -1.8, .1, .95, 6.8, 7.2, 'toprak'); kutuB(k, 1.8, 4, .1, .95, 6.8, 7.2, 'toprak'); k.torbaSira((-4.4, .1, -7.0), (-1.9, .1, -7.0), 5); kutuB(k, -4.5, -1.8, .1, .95, -7.2, -6.8, 'toprak')
    k.kutu((0, .86, 0), (3.4, .08, 1.5), 'kalas', (.8, .68, .55), None, .012, 0); [k.kutu((a * 1.5, .46, b * .6), (.12, .74, .12), 'kalas', None, None, .008, 1) for a in (-1, 1) for b in (-1, 1)]; kutuB(k, -1.7, 1.7, .1, .9, -.75, .75, 'tahta'); fener(k, (-1.2, .9, .3), 1.15, 0, False, 7); [k.kutu((0, .5, s * 1.25), (2.9, .06, .3), 'kalas', k.tonla(.1), None, .006, 0) or k.kutu((-1.1, .28, s * 1.25), (.08, .4, .26), 'kalas') or k.kutu((1.1, .28, s * 1.25), (.08, .4, .26), 'kalas') for s in (-1, 1)]
    for X, Y_, Z, yw in ((-6.4, .1, 7.2, .1), (-7.6, .1, 7.1, -.1), (-7, .62, 7.15, .2), (6.6, .1, 7.2, .05), (6.9, .1, 4.9, 1.4), (-2, h1, -6.9, .2), (-.8, h1, -7, 0), (3.2, h1, 7.1, .1), (-9.2, h1, -6.8, 1.5), (0, h2, 6.9, .1), (-3, h2, -6.8, .2)): sandik(k, 1.05, .52, .6, (X, Y_, Z), yw)
    kutuB(k, -8.2, -5.8, .1, .65, 6.8, 7.5, 'tahta'); kutuB(k, 6, 7.3, .1, .65, 4.4, 7.5, 'tahta'); [fici(k, .34, .9, c) for c in ((-9.2, .1, -6.9), (-8.5, .1, -7.2), (-9.1, .1, -6.1), (2.2, h1, -7))]; halatKangal(k, (6.5, .1, 2.6), .4); kup(k, (-5.6, .1, -7)); kutuB(k, -9.6, -8.1, .1, 1, -7.5, -5.7, 'tahta')
    k.torbaSira((-3.2, h2, 7.7), (-.6, h2, 7.7), 4); k.torbaSira((1.6, h2, 7.7), (4.2, h2, 7.7), 4)
    for X, Y_, Z in ((-4.6, 2.9, 3.0), (4.6, 2.9, 3.0), (-4.6, 2.9, -3.0), (-4.6, h1 + 2.6, 3.0), (4.6, h1 + 2.6, 3.0)): k.kalas((X, Y_ + .55, Z + .2 * (1 if Z > 0 else -1)), (X, Y_ + .55, Z - .25 * (1 if Z > 0 else -1)), .07); fener(k, (X, Y_, Z - .18 * (1 if Z > 0 else -1)), 1.15, 0, True, 7)
    for s in (-1, 1): k.kalas((s * 2.2, 3.1, d / 2), (s * 2.2, 3.1, d / 2 + .5), .07); fener(k, (s * 2.2, 2.55, d / 2 + .42), 1.15, 0, True, 7)
    k.G += [[-2.5, .12, 3.4], [2.6, .12, -2.2], [-6.5, .12, 0], [6.6, .12, 1], [-2.8, .12, -4.6], [0, .12, 5], [-4, h1 + .02, 6], [0, h1 + .02, 3], [3, h1 + .02, -3], [-6, h1 + .02, -5], [6.2, h1 + .02, 6], [-1, h1 + .02, -5], [-5, h2 + .02, 4], [0, h2 + .02, 0], [5, h2 + .02, 6], [-4, h2 + .02, -6], [2.6, .12, 2.6], [-3, .12, -1.6], [-6.6, .12, 4.4], [3.4, .12, -5.4], [-7, h1 + .02, 7], [-2.4, h1 + .02, .4], [3, h1 + .02, 3], [-6.6, h1 + .02, 2], [2.4, h1 + .02, -6], [6.4, h1 + .02, 1], [-2.6, h2 + .02, 3], [2.6, h2 + .02, -4], [-4, h2 + .02, -1.6], [6, h2 + .02, 1.6]]
def disDuvar(k, L=12, h=4.3, kalin=1.3, kir=None, tohum=1):
    """taşla örülü dış duvar: dış yüz +z. Tek tek taş sıraları, üstü kaba kapak taşı"""
    r = random.Random(tohum * 7); W = Polygon([(-L / 2, -.9), (L / 2, -.9)] + [(L / 2 - i * .75, h - .28 + (0 if i in (0, round(L / .75)) else r.uniform(-.12, .1))) for i in range(round(L / .75) + 1)]); K = Polygon(puruzlu(kir + [kir[0]], .22, .45, tohum + 2)).buffer(0) if kir else None; W = W.difference(K) if kir else W
    k.levha(W, (0, 0, 0), (1, 0, 0), (0, 1, 0), kalin, 'moloz', 'moloz', 'moloz', (1, .98, .95), 1.35)
    for s in (1, -1):
        if k.d == 2: break
        y = -.05; i = 0
        while y < h - .45:
            b = k.r.uniform(.3, .46); x = -L / 2 + (.05 if i % 2 else .3)
            while x < L / 2 - .25:
                g = min(k.r.uniform(.42, .95), L / 2 - x); c = (x + g / 2, y + b / 2)
                if (k.d == 0 or k.r.random() < .3) and (not kir or W.contains(box(c[0] - g / 2, c[1] - b / 2, c[0] + g / 2, c[1] + b / 2))): k.kutu((c[0], c[1], s * (kalin / 2 + .035 + k.j(.03))), (g - .035, b - .035, .2), 'blok', k.tonla(.2), None, .06, 0, .02)
                x += g
            y += b; i += 1
    x = -L / 2 # kapak taşları
    while x < L / 2 - .05 and k.d < 2:
        g = min(k.r.uniform(.55, 1.0) * (1 if k.d == 0 else 1.6), L / 2 - x)
        if not kir or W.contains(Point(x + g / 2, h - .55)): k.kutu((x + g / 2, h - .16 + k.j(.05), k.j(.03)), (g - .03, .36, kalin + .22), 'blok', k.tonla(.16), None, .07, 0, .03)
        x += g
    for a, b, c, d in izgaraB(W.intersection(box(-L, 0, L, 9)), .5): kutuB(k, a, b, c, d + (.2 if d > h - .7 else 0), -kalin / 2 - .08, kalin / 2 + .08)
def disYikik(k): disDuvar(k, kir=[(-3.0, 5), (-2.5, 2.6), (-1.7, .9), (-1.5, -.1), (1.6, -.1), (1.9, 1.2), (2.9, 2.2), (3.5, 5)], tohum=5); k.moloz((-2.6, 0, 1.6), 1.7, 46, bo=(.2, .6), yuk=.8); k.moloz((2.7, 0, -1.7), 1.9, 46, bo=(.2, .6), yuk=.8); k.moloz((0, 0, 0), 2.2, 26, bo=(.1, .26), yuk=.1); kutuB(k, -3.4, -2, 0, .6, .8, 2.3); kutuB(k, 2, 3.4, 0, .6, -2.4, -.9)
def disKapi(k):
    """dış duvarın araç geçidi: 6,4 m açıklık, iki ağır ayak, demirli ağaç kanatlar açık"""
    for s in (-1, 1):
        y = -.4; i = 0
        while y < 5.6: b = .48; g = 2.0 if i % 2 else 2.14; k.kutu((s * 4.3, y + b / 2, 0), (g, b - .02, g), 'blok', k.tonla(.1), None, .05, 0, .01); y += b; i += 1
        k.kutu((s * 4.3, 5.95, 0), (2.5, .3, 2.5), 'blok', 1.02, None, .06, 0); loft(k, [[(s * 4.3 + a * e, y0, b * e) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y0, e in ((6.1, 1.05), (6.9, .1))], 'moloz', .98, False, False, False); kutuB(k, s * 4.3 - 1.07, s * 4.3 + 1.07, 0, 6.9, -1.07, 1.07)
        k.levha(box(0, -.6, .75, 4.1), (s * 5.35 if s > 0 else -6.1, 0, 0), (1, 0, 0), (0, 1, 0), 1.3, 'moloz', 'moloz', 'moloz', 1, 1.35); kutuB(k, min(s * 5.3, s * 6), max(s * 5.3, s * 6), 0, 4.2, -.65, .65)
        R = (.58, .47, .38); k.kutu((s * 3.28, 2.1, -2.2), (.14, 3.9, 2.9), 'tahta', R, None, .01, 1); [k.kutu((s * 3.2, yy, -2.2), (.05, .14, 2.8), 'pas', .8, None, .004, 2) for yy in (.6, 2.1, 3.6)] if k.d < 2 else None; kutuB(k, min(s * 3.2, s * 3.38), max(s * 3.2, s * 3.38), 0, 4, -3.6, -.9, 'tahta')
        k.kalas((s * 3.2, 3.3, 1.0), (s * 3.2, 3.3, 1.55), .07); fener(k, (s * 3.2, 2.75, 1.46), 1.2, 0, True, 7)
def disKule(k, R=3.5, h=7.2):
    """dış duvar köşe kulesi: kaba taş, içi dolu, üstü mazgallı"""
    k.torna([(R + .45, -1.5), (R + .2, 1.2), (R, 1.5), (R - .1, h - .9), (R + .22, h - .6), (R + .22, h)], 'moloz', 1, 30); k.torna([(0, h), (R + .22, h)], 'doseme', .95, 30)
    for j in range(15 if k.d == 0 else 0):
        y = .1 + j * .44; n = 26
        for i in range(n): a = (i + .5 * (j % 2)) / n * 2 * pi; dd = V(cos(a), 0, sin(a)); q = R + (.28 - .2 * min(1, y / 1.4)) - .02 + k.j(.03); k.kutu(dd * q + V(0, y + .2, 0), (2 * pi * q / n - .04, .4, .2), 'blok', k.tonla(.2), np.column_stack([np.cross(V(0, 1, 0), dd), V(0, 1, 0), dd]), .06, 0, .02)
    for i in range(11): a = i / 11 * 2 * pi; dd = V(cos(a), 0, sin(a)); Rm = np.column_stack([np.cross(V(0, 1, 0), dd), V(0, 1, 0), dd]); k.kutu(dd * (R - .05) + V(0, h + .5, 0), (1.25, 1.0, .5), 'blok', k.tonla(.12), Rm, .05, 0) if k.r.random() < .82 else None
    for i in range(-4, 4): z0, z1 = i * .9, i * .9 + .9; w = sqrt(max(0, (R + .2) ** 2 - min(abs(z0), abs(z1)) ** 2)) * .96; kutuB(k, -w, w, 0, h, z0, z1)
    k.kutu((0, 4.6, R - .02), (.3, 1.3, .16), 'demir', .1, None, 0, 1)
def kopruYikik(k, L=40, W=5.2):
    """orta kemeri çökmüş taş köprü: döşeme y = 0, x boyunca. İki sağlam kol, 9 m boşluk, üstünden iki kalas uzatılmış; enkaz derede"""
    r = 4.2; yk = -5.4; X = (-10.2, 10.2); G = box(-L / 2, -11, L / 2, -.1).difference(unary_union([kemerP(c - r, c + r, -12, yk, 18 if k.d == 0 else 9) for c in X])); G = G.difference(Polygon(puruzlu([(-4.6, 2), (-4.2, -1.6), (-4.9, -3.4), (-3.9, -6.4), (-4.6, -8.8), (-4.6, -12), (4.4, -12), (4.1, -8.6), (4.9, -5.8), (4.0, -3), (4.7, -1.2), (4.4, 2), (-4.6, 2)], .2, .4, 8)).buffer(0)).intersection(Polygon([(-L / 2 - 1, 1), (L / 2 + 1, 1), (L / 2 + 1, -3.4), (17, -6.5), (16, -12), (-16, -12), (-17, -6.5), (-L / 2 - 1, -3.4)]))
    k.levha(G, (0, 0, 0), (1, 0, 0), (0, 1, 0), W, 'blok', 'blok', 'moloz', 1, 1.5); Y = box(-L / 2, -W / 2 + .4, L / 2, W / 2 - .4).difference(Polygon(puruzlu([(-4.7, -4), (-4.3, 0), (-5, 4), (4.9, 4), (4.3, .5), (4.6, -4), (-4.7, -4)], .2, .4, 9)).buffer(0)); k.levha(Y, (0, -.08, 0), (1, 0, 0), (0, 0, 1), .24, 'parke', None, 'moloz', (.98, .9, .78), 1.5, n_ters=True)
    for c in X: [kemerTas(k, V(c, yk, s * (W / 2 - .12)), V(1, 0, 0), r - .03, .55, .42, n=17) for s in (1, -1)]
    for s in (-1, 1):
        n = 34 if k.d == 0 else 14 if k.d == 1 else 6
        for i in range(n):
            g = L / n; x = -L / 2 + g * (i + .5)
            if abs(x) < 5.6 or (s > 0 and -9.4 < x < -6.6) or (s < 0 and 11 < x < 13.5): continue
            k.kutu((x, .4 + k.j(.02), s * (W / 2 - .2)), (g - .015, .9, .4), 'blok', k.tonla(.1), None, .04, 0, .012); kutuB(k, x - g / 2, x + g / 2, -.1, .85, s * (W / 2 - .2) - .2, s * (W / 2 - .2) + .2) if k.d == 0 else None
    for a, b in ((-L / 2, -4.7), (4.6, L / 2)): kat(k, a, b, -W / 2 + .4, W / 2 - .4, .04)
    for z, e in ((-.62, .0), (-.28, .02), (.06, -.01), (.4, .01)): k.kutu((.1 + e * 9, .14 + e, z), (11.2, .09, .32), 'kalas', k.tonla(.16), None, .012, 0)
    for z in (-.55, .32): k.kalas((-5.6, .0, z), (5.7, .0, z), .2, .2)
    kat(k, -5.5, 5.7, -.82, .6, .17); kutuB(k, -5.4, 5.6, -.02, .12, -.78, .56, 'tahta')
    for a, b, c, d in izgaraB(G, .8): kutuB(k, a, b, c, min(d, -.06), -W / 2, W / 2)
    for s in (-1, 1): kutuB(k, min(s * 12, s * 14.6), max(s * 12, s * 14.6), -12, -2.4, -W / 2, W / 2)  # kemerin yamaca değen dar dibi: giren başını kemere sıkıştırıp kalmasın
    for x in (-L / 2 + .35, L / 2 - .35): [k.kutu((x, .5, s * (W / 2 - .2)), (.7, 1.3, .62), 'blok', 1, None, .06, 0) for s in (-1, 1)]
    k.blokMoloz((-1.2, -8.6, .6), 3.4, 26, bo=(.5, 1.5), yuk=1.6); k.blokMoloz((2.4, -8.6, -1.8), 2.6, 16, bo=(.4, 1.2), yuk=1.0); [k.tas((x, -8.1, z), (1.9, 1.5, 1.6), 'blok') for x, z in ((.4, 3), (-3, -2.4), (3.4, 1.4))]
def yanikKalaslar(k, w, d, y, tohum, dus=3, sag=1.2):
    """kömürleşmiş çatı makasları: bir kısmı ayakta, bir kısmı içeri düşmüş"""
    r = random.Random(tohum); hy = d * .30; k.kalas((-w / 2 + .2, y + hy, 0), (w * r.uniform(-.05, .2), y + hy - .15, 0), .17, .2, renk=KARA)
    for i in range(7):
        x = -w / 2 + .3 + i * (w - .6) / 6
        if x > sag: continue
        for s in (-1, 1):
            b = r.choice([1, 1, 1, .5]) if s > 0 else r.choice([1, .6]); k.kalas((x, y - .05, s * (d / 2 - .1)), (x, y - .05 + hy * b, s * (d / 2 - .1) * (1 - b)), .12, .15, renk=KARA)
    for i in range(dus): x = r.uniform(-w * .3, w * .3); z = r.uniform(-1.6, 1.6); a = r.random() * 6.3; l = r.uniform(1.6, 2.6); k.kalas((x - cos(a) * l, .16, z - sin(a) * l), (x + cos(a) * l * .8, r.uniform(.8, 2.0), z + sin(a) * l * .8), .15, .18, renk=KARA)
def is_(k, w, d, L, t=0):
    """pencere ve kapı üstlerinde is lekeleri: [yüz, x, y, en, boy]"""
    if k.d == 2: return
    for i, (yz, x, y, e, b) in enumerate(L):
        P = leke(x, y, e, b, 90 + i + t, 22, .35).union(leke(x + .1, y + b * .8, e * .6, b * .7, 50 + i + t, 18, .35)); o, u = {'o': ((-w / 2, 0, d / 2 + .035), (1, 0, 0)), 's': ((w / 2 + .035, 0, d / 2), (0, 0, -1)), 'a': ((w / 2, 0, -d / 2 - .035), (-1, 0, 0)), 'l': ((-w / 2 - .035, 0, -d / 2), (0, 0, 1))}[yz]; k.levha(P, o, u, (0, 1, 0), .012, 'siva', None, 'siva', (.13, .12, .115), 1.3)
def isliEv(k, *a):
    e = m_koy.SV; m_koy.SV = ISLI
    try: evGovde(k, *a)
    finally: m_koy.SV = e
def yanikEv1(k):
    """iki katlı taş ev: içi yanmış, çatısı ve ara katı çökmüş"""
    w, d, h1, h2 = 8.4, 7.2, 2.95, 2.75; k.levha(box(-w / 2 - .06, -d / 2 - .06, w / 2 + .06, d / 2 + .06), (0, -.15, 0), (1, 0, 0), (0, 0, 1), .5, 'doseme', None, 'moloz', (.34, .31, .29), 1.5, n_ters=True); kat(k, -w / 2, w / 2, -d / 2, d / 2, .1)
    isliEv(k, w, d, h1, h2, {'o': [(3.5, 4.8, .1, 2.5, 'k')], 'a': [(5.6, 6.7, .1, 2.25)]}, {'o': [(1.0, 2.0, .95, 2.25), (6.3, 7.3, .95, 2.25), (1.0, 2.0, h1 + .7, h1 + 2.1), (3.65, 4.65, h1 + .7, h1 + 2.1)], 's': [(1.0, 1.9, h1 + .7, h1 + 2.1), (4.4, 5.3, .95, 2.2)], 'l': [(1.2, 2.1, h1 + .7, h1 + 2.1), (4.6, 5.5, h1 + .7, h1 + 2.1)]}, {'o': [[(5.6, 5.8), (6.1, 4.2), (7.2, 3.4), (8.5, 3.0), (8.5, 5.8)]], 's': [[(-.1, 2.9), (1.4, 3.6), (2.6, 2.5), (4.2, 3.2), (5.4, 4.6), (6.0, 5.8), (-.1, 5.8)]], 'a': [[(2.2, 5.8), (2.8, 4.4), (4.4, 3.9), (5.2, 5.8)]]}, 61, .75)
    for x, z, yy in ((-w / 2, d / 2, 5.5), (w / 2, d / 2, 2.8), (w / 2, -d / 2, 5.4), (-w / 2, -d / 2, 5.5)): kose(k, x - np.sign(x) * .22, z - np.sign(z) * .22, .1, yy, renk=None)
    is_(k, w, d, [('o', 1.5, 2.7, .7, .55), ('o', 1.5, 5.35, .6, .22), ('o', 4.15, 2.75, .8, .25), ('l', 1.7, 5.3, .6, .25), ('l', 5, 5.3, .6, .25), ('s', 4.85, 2.35, .5, .2), ('a', 6.1, 2.75, .8, .5)], 3); yanikKalaslar(k, w, d, h1 + h2, 3, 5, 0); [k.kalas((x, h1 - .1, -3.1), (x, h1 - .1 if x < -1 else h1 - 1.4, 3.1 if x < -1 else 0), .14, .18, renk=KARA) for x in (-3.4, -2.5, -1.6, .8, 2.4)]
    k.moloz((2.6, .1, 1.4), 2.0, 54, yuk=.8); k.moloz((w / 2 + .9, 0, 1.6), 1.9, 46, yuk=.8); k.moloz((-1.5, .1, -1.2), 1.6, 30, kat='kiremit', bo=(.1, .3), yuk=.3); kutuB(k, 2, 3.8, 0, .6, .8, 2.6); kutuB(k, 4.3, 6, 0, .45, .9, 2.4); k.G += [[-2, .12, 1], [-1, .12, -2], [1, .12, 0]]
def yanikEv2(k):
    """tek katlı ev: çatısı yanmış, makasları kömür"""
    w, d = 8, 6.4; k.levha(box(-w / 2 - .06, -d / 2 - .06, w / 2 + .06, d / 2 + .06), (0, -.15, 0), (1, 0, 0), (0, 0, 1), .5, 'doseme', None, 'moloz', (.34, .31, .29), 1.5, n_ters=True); kat(k, -w / 2, w / 2, -d / 2, d / 2, .1)
    isliEv(k, w, d, 2.2, 1.0, {'o': [(3.3, 4.6, .1, 2.45, 'k')], 's': [(2.4, 3.4, .1, 2.2)]}, {'o': [(1.0, 2.0, 1, 2.2), (5.9, 6.9, 1, 2.2)], 'l': [(2.6, 3.6, 1, 2.2)], 'a': [(1.6, 2.6, 1, 2.2), (5.2, 6.2, 1, 2.2)]}, {'a': [[(2.9, 3.3), (3.4, 2.0), (4.3, 1.5), (4.9, 3.3)]], 'l': [[(-.1, 3.3), (-.1, 2.3), (1.1, 2.6), (1.7, 3.3)]]}, 71, .6)
    is_(k, w, d, [('o', 1.5, 2.6, .75, .4), ('o', 6.4, 2.6, .75, .4), ('l', 3.1, 2.6, .8, .4), ('a', 2.1, 2.6, .7, .4), ('s', 2.9, 2.7, .8, .35)], 9); yanikKalaslar(k, w, d, 3.2, 8, 3, 1.5); k.moloz((1.2, .1, -.6), 1.8, 40, kat='kiremit', bo=(.1, .32), yuk=.35); k.moloz((-2, .1, 1.2), 1.4, 26, yuk=.35); k.boru([(2.6, .4, 1.6), (3.3, .4, 1.9)], .3, 'kalas', KARA, 9); k.G += [[-2, .12, 0], [1, .12, 2], [2, .12, -2]]
def evEnkaz(k, th=3):
    """tamamen çökmüş ev: köşe parçaları ayakta, ortada çatı ve duvar yığını"""
    for (a, b, W_, kr) in (((-4, 3.1), (-.6, 3.1), 2.6, [(1.0, 2.7), (1.6, 1.6), (2.4, .9), (3.5, .5), (3.5, 2.7)]), ((-4, -3.1), (-4, 3.3), 2.9, [(1.5, 3), (2.2, 1.9), (3.6, 1.4), (4.4, 2.2), (5, 3)]), ((4, 3.2), (4, -.4), 1.7, [(-.1, 1.8), (.9, .8), (2.4, 1.3), (3.7, .6), (3.7, 1.8)]), ((3.2, -3.1), (-.8, -3.1), 1.5, [(-.1, 1.6), (.8, .9), (2.2, 1.1), (4.1, .4), (4.1, 1.6)])): duvar(k, a, b, 0, W_, [], [kr], .46, tohum=th + int(W_ * 10), dok=.7, renk=(.8, .76, .7))
    k.blokMoloz((.8, 0, 0), 3.0, 22, bo=(.3, .8), yuk=1.3); k.moloz((.4, 0, .3), 3.6, 90, yuk=1.1); k.moloz((1.4, .2, -.4), 2.8, 60, kat='kiremit', bo=(.1, .34), yuk=1.0); kutuB(k, -.8, 2.6, 0, 1.1, -1.5, 1.5); kutuB(k, -1.8, 3.4, 0, .5, -2.2, 2.2)
    for a, b in (((-2.6, .2, 2.0), (1.6, 2.3, -.4)), ((3.6, .1, 2.2), (.2, 1.9, -.2)), ((-1.8, .3, -2.2), (1.8, 1.5, .8)), ((-3.6, 2.3, -1), (.6, .8, .6)), ((3.4, .1, -2.6), (.8, 1.7, .2))): k.kalas(a, b, .15, .18, renk=(.42, .36, .31))
    k.G += [[-2.8, .1, 1.6], [-2.8, .1, -1.6]]
MODEL = {'IcKale': dict(f=icKale, uz=1100), 'DisDuvar': dict(f=disDuvar, uz=620), 'DisDuvar2': dict(f=lambda k: disDuvar(k, tohum=3), uz=620), 'DisYikik': dict(f=disYikik, uz=620), 'DisKapi': dict(f=disKapi, uz=620), 'DisKule': dict(f=disKule, uz=700), 'KopruYikik': dict(f=kopruYikik, uz=800), 'YanikEv1': dict(f=yanikEv1, uz=560), 'YanikEv2': dict(f=yanikEv2, uz=520), 'EvEnkaz': dict(f=evEnkaz, uz=420)}
