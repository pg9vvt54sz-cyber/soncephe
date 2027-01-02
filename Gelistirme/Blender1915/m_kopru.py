"""5 Taş Köprü: üç kemerli köprü (58 m), karakol, koşumlu yük arabası, yol korkuluğu."""
from yapi_lib import *; from m_ortak import M, sandik, teker, bayrak, direk, araba; from m_kale import tonoz, kemerTas
import os
def kopru(k, L=58, W=6.4):
    """döşeme y = 0; x boyunca; +z yüzünde korkuluğun bir bölümü çökük"""
    r = 7.5; yk = -9.2; X = [-18.4, 0, 18.4]; d = 24 if k.d == 0 else 12 if k.d == 1 else 8; G = box(-L / 2, -16.5, L / 2, -.12).difference(unary_union([kemerP(c - r, c + r, -17, yk, d) for c in X]))
    G = G.intersection(Polygon([(-L / 2 - 1, 1), (L / 2 + 1, 1), (L / 2 + 1, -5), (26, -9), (25, -17), (-25, -17), (-26, -9), (-L / 2 - 1, -5)])); kr = Polygon(puruzlu([(5.9, 1), (6.5, -.9), (7.6, -2.0), (9.4, -2.5), (10.8, -1.6), (11.9, 1), (5.9, 1)], .15, .35, 5)).buffer(0)
    for z, s in ((W / 2 - .3, 1), (-W / 2 + .3, -1)): k.levha(G.difference(kr) if s > 0 else G, (0, 0, z), (s, 0, 0), (0, 1, 0), .6, 'blok', None, 'moloz', 1, 1.5) if s > 0 else k.levha(Polygon([(-x, y) for x, y in G.exterior.coords]), (0, 0, z), (-1, 0, 0), (0, 1, 0), .6, 'blok', None, 'moloz', 1, 1.5)
    for c in X: tonoz(k, V(c, yk, -W / 2 + .02), V(1, 0, 0), V(0, 0, 1), r, .5, W - .04, n=18, sirt=False); [kemerTas(k, V(c, yk, s * (W / 2 - .18)), V(1, 0, 0), r - .03, .62, .5, n=25) for s in (1, -1)]
    for c in (-9.2, 9.2): # ayakların yan yüzleri + sel yaran
        for s in (-1, 1): k.levha(box(-W / 2, -16.5, W / 2, yk), (c + s * 1.7, 0, 0), (0, 0, -s), (0, 1, 0), .1, 'blok', None, None, .96, 1.5)
        for s in (-1, 1): P = lambda y, e: [(c - 1.75 * e, y, s * W / 2), (c, y, s * (W / 2 + 2.3 * e)), (c + 1.75 * e, y, s * W / 2)]; loft(k, [P(-16.5, 1.06), P(-6.6, 1), P(-5.2, .12)], 'blok', .98, False, False, False)
    for s in (-1, 1): k.levha(box(-W / 2, -16.5, W / 2, yk), (s * 25.9, 0, 0), (0, 0, s), (0, 1, 0), .1, 'blok', None, None, .96, 1.5)
    Y = box(-L / 2, -W / 2 + .5, L / 2, W / 2 - .5).difference(Polygon(puruzlu([(6.9, 3.4), (7.4, 2.1), (9.2, 1.5), (10.7, 2.2), (11.1, 3.4), (6.9, 3.4)], .15, .3, 6)).buffer(0)); k.levha(Y, (0, -.12, 0), (1, 0, 0), (0, 0, 1), .24, 'parke', None, 'moloz', (.98, .9, .78), 1.5, n_ters=True)
    for s in (-1, 1):
        n = 46 if k.d == 0 else 20 if k.d == 1 else 6
        for i in range(n):
            g = L / n; x = -L / 2 + g * (i + .5)
            if s > 0 and 5.6 < x < 12.2: continue
            k.kutu((x, .32 + k.j(.015), s * (W / 2 - .2)), (g - .015, .9, .42), 'blok', k.tonla(.1), None, .04, 0, .012); 
        if k.d < 2: k.kutu((0, -.2, s * (W / 2 + .03)), (L if s < 0 else 0, .22, .3), 'blok', .96, None, .03, 0) if s < 0 else [k.kutu(((a + b) / 2, -.2, W / 2 + .03), (b - a, .22, .3), 'blok', .96, None, .03, 0) for a, b in ((-L / 2, 5.6), (12.2, L / 2))]
    for x in (-L / 2 + .3, L / 2 - .3): [k.kutu((x, .45, s * (W / 2 - .2)), (.7, 1.25, .62), 'blok', 1, None, .06, 0) for s in (-1, 1)]
    k.moloz((8.9, -15.0, W / 2 + 2.6), 3.2, 46, bo=(.3, 1.05), yuk=1.6); [k.tas((x, .12, z), (.7, .45, .5), 'blok') for x, z in ((6.3, 2.3), (11.6, 2.35), (12.1, 1.9))]; [k.tas((x, -14.2, z), (1.7, 1.2, 1.3), 'blok') for x, z in ((6.5, 4.6), (10.8, 5), (8.2, 7))]
    kat(k, -L / 2, L / 2, -W / 2 + .4, 1.4, 0); kat(k, -L / 2, 6.9, 1.4, W / 2 - .4, 0); kat(k, 11.1, L / 2, 1.4, W / 2 - .4, 0)
    for a, b, c, d_ in izgaraB(G, 1.0 if 0 else .8): kutuB(k, a, b, c, min(d_, -.1), -W / 2, W / 2)
    for s in (-1, 1): kutuB(k, s * 20.1, s * 21, -7, -1.7, -W / 2, W / 2) # kemerle yamacın arasındaki kama: içine girip sıkışılmasın
    for s in (-1, 1): [kutuB(k, a, b, -.2, .78, s * (W / 2 - .2) - .22, s * (W / 2 - .2) + .22) for a, b in (((-L / 2, L / 2),) if s < 0 else ((-L / 2, 5.6), (12.2, L / 2)))]
def karakol(k):
    """köprü başı karakolu: 4,6 m kare, kırma kiremit çatı, üstünde bayrak"""
    w = 4.8; h = 3.1; x = w / 2 - .22; k.levha(box(-w / 2, -w / 2, w / 2, w / 2), (0, -.1, 0), (1, 0, 0), (0, 0, 1), .4, 'doseme', None, 'moloz', .9, 1.5, n_ters=True); kat(k, -w / 2, w / 2, -w / 2, w / 2, .1)
    for i, (a, b, ac) in enumerate((((-x - .22, x), (x + .22, x), [(1.7, 3.1, .1, 2.5, 'k')]), ((x, x + .22), (x, -x - .22), [(1.8, 2.8, 1.2, 2.2)]), ((x + .22, -x), (-x - .22, -x), [(1.9, 2.9, 1.2, 2.2)]), ((-x, -x - .22), (-x, x + .22), [(1.8, 2.8, 1.2, 2.2)]))): o, u, W = duvar(k, a, b, 0, h, ac, None, .44, 'moloz', None, ic='moloz', tohum=60 + i, renk=(1.02, .98, .92)); sove(k, o, u, ac[0]) if i == 0 else pencere(k, o, u, ac[0], cam=.2)
    [kose(k, a * x, b * x, .05, h - .05) for a in (-1, 1) for b in (-1, 1)]; hy = catiKirma(k, -w / 2, w / 2, -w / 2, w / 2, h, .55, [(1.2, -1.3, .5, .4, 3)], tohum=5); k.boru([(0, h + hy - .5, 0), (0, h + hy + 3.4, 0)], [.06, .035], 'kalas', .9, 7); bayrak(k, (0, h + hy + 3.3, 0), 2.2, V(1, 0, 0)); sandik(k, .8, .45, .5, (-1.4, .1, -1.4), .2); fener(k, (-1.4, .57, -1.4), 1, 0, False, 5); k.G += [[1, .12, -1], [-.6, .12, .6]]
from m_ortak import fener
_at = np.load(os.path.dirname(os.path.abspath(__file__)) + '/at.npz')
def at(k):
    P, N, T, K = (_at[f'{q}{k.d}'] for q in 'PNTK'); a = ATL['at']; t = lambda v: np.abs(((v * .9) % 2) - 1) * .96 + .02; U = np.column_stack([a[0] + (a[2] - a[0]) * t(P[:, 2]), a[1] + (a[3] - a[1]) * t(P[:, 1])]); c = np.ones((len(P), 3)) * (1.0, .9, .82); c[P[:, 1] < .42] *= .42; c[K] = .16; c[(P[:, 2] > 1.12)] *= .55; b = len(k.C); k.ham(P, N, U, T, 'atlas', 1); k.C[b] = c
    if k.d == 2: return
    D = (.34, .24, .18); hm = [(cos(t_) * .25, 1.16 + sin(t_) * .36, .56 - sin(t_) * .1) for t_ in np.linspace(0, 2 * pi, 13)[:-1]]; k.boru(hm, .05, 'kabuk', D, 6, kapali=True)
    for z, y0, r in ((.02, 1.1, .325), (-.5, 1.12, .33)): k.boru([(cos(t_) * r * .96, y0 + sin(t_) * r * 1.03, z) for t_ in np.linspace(0, 2 * pi, 15)[:-1]], .017, 'kabuk', D, 4, kapali=True)
    for s in (-1, 1): k.boru([(s * .27, 1.12, .5), (s * .36, 1.0, -.4), (s * .46, .8, -1.5), (s * .5, .76, -2.5)], .018, 'kabuk', D, 4); k.boru([(s * .05, 1.42, 1.17), (s * .2, 1.5, .75), (s * .3, 1.35, 0), (s * .25, 1.35, -1.6)], .009, 'kabuk', D, 4); k.boru([(s * .07, 1.42, 1.14), (s * .1, 1.72, .9)], .012, 'kabuk', D, 4)
    k.boru([(cos(t_) * .085, 1.47 + sin(t_) * .08, 1.1 + sin(t_) * .05) for t_ in np.linspace(0, 2 * pi, 11)[:-1]], .011, 'kabuk', D, 4, kapali=True); k.boru([(cos(t_) * .115, 1.66 + sin(t_) * .07, .95 - sin(t_) * .1) for t_ in np.linspace(0, 2 * pi, 11)[:-1]], .011, 'kabuk', D, 4, kapali=True)
def atliAraba(k):
    """dört tekerli yük arabası ve koşum atı; at +z'de"""
    R = (.9, .82, .7)
    with k.it(0, 0, 2.5): at(k)
    for s in (-1, 1): k.kalas((s * .5, .85, .1), (s * .42, .95, 2.95), .07, .08, renk=R); k.kalas((s * .5, .78, -3.3), (s * .5, .78, .2), .1, .13, renk=R)
    for z, r in ((-.25, .5), (-2.45, .66)): k.kalas((-.9, r, z), (.9, r, z), .09, .11, renk=R); [teker(k, (s * .88, r, z), r) for s in (-1, 1)]; k.kutu((0, (r + .78) / 2, z), (.9, .78 - r + .1, .16), 'kalas', R)
    for i in range(12): k.kutu((0, .87, -3.25 + i * .31), (1.5, .04, .29), 'kalas', k.tonla(.14), None, .006, 0)
    for s in (-1, 1):
        for i in range(3): k.kutu((s * .76, .98 + i * .19, -1.55), (.035, .175, 3.6), 'kalas', k.tonla(.14), None, .006, 2)
        for z in (-3.2, -2.1, -.9, .1): k.kalas((s * .8, .8, z), (s * .8, 1.52, z), .07, .06, renk=R)
    for z in (-3.33, .23): [k.kutu((0, .98 + i * .19, z), (1.5, .175, .035), 'kalas', k.tonla(.14), None, .006, 0) for i in range(3)]
    for x, y, z, w in ((-.3, .9, -.35, .05), (.32, .9, -.3, -.08), (0, 1.36, -.3, .1)): sandik(k, .62, .44, .6, (x, y, z), w, renk=(.7, .76, .62))
    for x, y, z, w in ((-.35, .9, -1.2, .1), (.35, .9, -1.25, -.1), (-.3, .9, -1.9, .2), (.35, .9, -2.0, 0), (0, 1.12, -1.3, 1.4), (-.1, 1.13, -1.95, .3), (.3, .9, -2.7, .4), (-.3, .9, -2.75, -.2), (0, 1.12, -2.6, 1.3)): k.torba((x, y, z), w, .86, .52, .3)
    k.halat([(-.78, 1.5, -2.9), (-.2, 1.5, -2.4), (.3, 1.48, -1.6), (.78, 1.5, -1.1)], .018)
def yolKorkuluk(k, L=6):
    n = 7 if k.d == 0 else 3
    for i in range(n): g = L / n; (k.kutu((-L / 2 + g * (i + .5), .2 + k.j(.03), k.j(.03)), (g - .03, .62, .42), 'blok', k.tonla(.12), rot(k.j(.03)), .06, 0, .02) if k.r.random() < .9 else None)
    kutuB(k, -L / 2, L / 2, -.3, .5, -.22, .22)
MODEL = {'TasKopru': dict(f=kopru, uz=1100, zemin=None), 'Karakol': dict(f=karakol, uz=620), 'AtliAraba': M(atliAraba, [(-.95, .95, 0, 1.6, -3.4, .3, 'tahta'), (-.35, .35, 0, 1.6, 1.4, 3.7, 'et')], [(1.5, 0, -1)], uz=300), 'YolKorkuluk': M(yolKorkuluk, uz=260)}
