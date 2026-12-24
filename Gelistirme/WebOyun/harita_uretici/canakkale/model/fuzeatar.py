# Fuzeatar: omuzdan atılan güdümlü füze rampası (özgün tasarım, yazısız) + FuzeOmuz. Eksen M416 ile aynı: namlu +z, y yukarı, sol +x; sağ el kabzası (0,-.038,-.147)
from ortak58 import *
kur(dict(tup=(8, 8, 2040, 468), zeytin=(8, 484, 1000, 1092), koyu=(1016, 484, 1520, 988), kaucuk=(1536, 484, 2040, 988), kenar=(8, 1108, 1000, 1300), fuze=(8, 1316, 2040, 1560), kara=(1016, 1004, 1300, 1288), cam=(1316, 1004, 1560, 1248), kanatcik=(1576, 1004, 2040, 1300)))
CX, CY = .015, .112; T0 = (np.eye(3), (CX, CY, 0)); I = np.eye(3)
def loft(g, L, n, us=2.6):  # L: [(merkez, yarıx, yarız)] yukarıdan aşağı
    t = np.arange(n) * 2 * np.pi / n; c, s = np.cos(t), np.sin(t); H = [A(m, F8) + np.c_[a * np.sign(c) * np.abs(c) ** (2 / us), 0 * t, b * np.sign(s) * np.abs(s) ** (2 / us)] for m, a, b in L]; g.tomar(H, (1, 1))
def silz(g, x, y, z0, z1, r, n, ad, r1=None): g.boru([(x, y, z0), (x, y, z1)], [r, r1 or r], n, ust=(0, 1, 0)); kapla(g, ad)
def rampa(d):
    g = Ag(); n = (28, 12, 7)[d]; pah = .005 if d == 0 else 0
    dis = [(.652, .040), (.652, .054), (.646, .0585), (.604, .0585), (.598, .0535), (.566, .0525), (.560, .046), (-.690, .046), (-.705, .050), (-.735, .0585), (-.790, .0605), (-.798, .056), (-.798, .042)] if d == 0 else [(.652, .038), (.650, .0585), (.600, .0585), (.590, .046), (-.690, .046), (-.735, .0585), (-.798, .0585), (-.798, .042)] if d == 1 else [(.652, .038), (.65, .058), (.59, .046), (-.69, .046), (-.798, .058), (-.798, .04)]
    p = A(dis); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; cevir(g, dis, n, 'tup', T0, vb=L / L[-1], k=38)
    cevir(g, [(.560, .0001), (.560, .036), (.652, .040)] if d < 2 else [(.64, .0001), (.652, .038)], n, 'kara', T0); kapla(g, 'kara'); cevir(g, [(-.798, .042), (-.70, .030), (-.70, .0001)] if d < 2 else [(-.798, .04), (-.79, .0001)], n, 'kara', T0); kapla(g, 'kara')
    for z in ((.300, .285), (-.030, -.045), (-.245, -.260), (-.520, -.535)) if d < 2 else (): cevir(g, [(z[0], .046), (z[0] - .001, .0495), (z[1] + .001, .0495), (z[1], .046)], n, 'koyu', T0); kapla(g, 'koyu')
    if d == 0:  # kapak mandalları, kelepçe cıvataları, kayış halkaları, nişan demirleri
        for zc in (.625, -.762):
            for a in np.radians((40, 160, 280)): R = donZ(a); g.kutu(R @ A([0, .061, 0]) + A([CX, CY, zc]), (.022, .009, .034), R, .0022); kapla(g, 'koyu'); g.kutu(R @ A([0, .066, .006]) + A([CX, CY, zc]), (.010, .006, .014), R, .0015); kapla(g, 'koyu')
        for zc in (.2925, -.0375, -.2525, -.5275): R = donZ(np.radians(-78)); g.kutu(R @ A([0, .052, 0]) + A([CX, CY, zc]), (.016, .009, .015), R, .002); kapla(g, 'koyu'); q = R @ A([.009, .052, 0]) + A([CX, CY, zc]); g.boru([q, q + R @ A([.006, 0, 0])], .0042, 6); kapla(g, 'koyu')
        for zc in (.355, -.585):
            t = np.linspace(0, 2 * np.pi, 11); g.boru(np.c_[CX + .056 + .014 * np.cos(t), CY - .012 + 0 * t, zc + .020 * np.sin(t)], .0024, 5); kapla(g, 'koyu'); g.kutu((CX + .047, CY - .012, zc), (.010, .012, .016), None, .002); kapla(g, 'koyu')
        g.kutu((CX, CY + .052, .43), (.012, .014, .040), None, .002); kapla(g, 'koyu'); g.kutu((CX, CY + .072, .44), (.0030, .030, .007), None, 0); kapla(g, 'koyu')
        for s in (1, -1): g.kutu((CX + s * .010, CY + .068, .44), (.0028, .026, .012), donZ(-s * .12), 0); kapla(g, 'koyu')
        g.kutu((CX, CY + .051, .02), (.024, .012, .034), None, .002); kapla(g, 'koyu'); g.kutu((CX, CY + .068, .015), (.026, .026, .004), None, .0012); kapla(g, 'koyu')
    # tetik gövdesi + kabza + koruma
    g.kutu((.002, .052, -.095), (.036, .040, .190), None, pah); kapla(g, 'zeytin', kenar='kenar')
    if d < 2: g.kutu((.004, .068, -.095), (.028, .020, .215), None, pah * .6); kapla(g, 'koyu')
    e = A([0, -.94, -.34]); bas = A([0, .036, -.124]); L = [(0., .0155, .024), (.020, .0165, .0235), (.045, .0172, .0245), (.066, .0165, .0232), (.088, .0172, .0245), (.112, .0168, .0240), (.126, .0178, .0262), (.132, .0160, .0240)] if d == 0 else [(0., .016, .024), (.066, .0168, .024), (.132, .017, .025)] if d == 1 else [(0., .016, .024), (.132, .017, .025)]
    loft(g, [(bas + e * s, a, b) for s, a, b in L], (16, 8, 4)[d]); kapla(g, 'kaucuk')
    if d < 2:
        t = np.linspace(0, 1, (9, 5)[d]); K = A([(0, .033, -.030), (0, .004, -.028), (0, -.012, -.040), (0, -.016, -.070), (0, -.010, -.108)]); from scipy.interpolate import make_interp_spline as sp; Y = sp(np.linspace(0, 1, 5), K, k=2)(t); g.boru(Y, .0042, (6, 4)[d]); kapla(g, 'koyu')
        g.boru([(0, .034, -.082), (0, .016, -.078), (0, .000, -.083)] if d == 0 else [(0, .034, -.082), (0, .0, -.082)], [.0046, .0042, .0034] if d == 0 else .004, (6, 3)[d], ust=(1, 0, 0)); kapla(g, 'koyu')
    if d == 0:
        silx = lambda x0, x1, y, z, r, m, ad: (g.boru([(x0, y, z), (x1, y, z)], r, m, ust=(0, 1, 0)), kapla(g, ad)); silx(.019, .024, .054, -.135, .0075, 10, 'koyu'); g.kutu((.0255, .054, -.128), (.004, .006, .022), donX(.5), .001); kapla(g, 'koyu'); silx(-.0165, -.0215, .052, -.06, .005, 6, 'koyu'); silx(-.0165, -.0215, .052, -.16, .005, 6, 'koyu'); silx(.0195, .0225, .052, -.03, .005, 6, 'koyu')
    # soğutma tüpü (kabza önü) ve ön tutamak
    if d < 2: g.boru([(.002, .058, .012), (.002, .024, .018), (.002, .016, .019)] if d == 0 else [(.002, .058, .012), (.002, .016, .019)], [.018, .018, .013] if d == 0 else .018, (14, 7)[d], ust=(1, 0, 0)); kapla(g, 'koyu')
    g.kutu((.004, .060, .105), (.034, .022, .092), None, pah * .8); kapla(g, 'zeytin', kenar='kenar'); bas = A([.002, .050, .100]); e = A([0, -.985, .17]); L = [(0., .0165, .021), (.016, .0150, .0185), (.040, .0165, .0205), (.062, .0155, .0190), (.086, .0165, .0205), (.100, .0175, .0215), (.106, .0155, .0195)] if d == 0 else [(0., .016, .020), (.106, .0165, .0205)]; loft(g, [(bas + e * s, a, b) for s, a, b in L], (14, 7, 4)[d]); kapla(g, 'kaucuk')
    # omuz yastığı
    if d == 0:
        P = []; zz = np.linspace(-.455, -.285, 7); ww = np.linspace(-1, 1, 9)
        for yo in (0, 1): P.append(np.stack([np.stack([CX + ww * .040, .060 - .0 * ww + (-.026 + .010 * np.abs(ww) ** 2 - .006 * np.cos((z + .37) / .085 * np.pi / 2) if yo else 0 * ww) + (.018 * np.abs(ww) ** 2), np.full(9, z)], -1) for z in zz]))
        for yo in (0, 1): izgara(g, P[yo], lambda a, b: uv('kaucuk', a * .5, b * .3), np.linspace(0, 1, 7), np.linspace(0, 1, 9), ters=yo == 0, k=45); kapla(g, 'kaucuk')
        for i in (0, 6): izgara(g, np.stack([P[0][i], P[1][i]]), lambda a, b: uv('kaucuk', a * .1, b * .3), A([0, 1]), np.linspace(0, 1, 9), ters=i == 0); kapla(g, 'kaucuk')
        for j in (0, 8): izgara(g, np.stack([P[0][:, j], P[1][:, j]]), lambda a, b: uv('kaucuk', a * .1, b * .3), A([0, 1]), np.linspace(0, 1, 7), ters=j == 8); kapla(g, 'kaucuk')
        for s in (1, -1): g.kutu((CX + s * .036, .084, -.37), (.005, .030, .11), donZ(s * .35), .0015); kapla(g, 'koyu')
    else: g.kutu((CX, .053, -.37), (.076, .032, .170)); kapla(g, 'kaucuk')
    # nişan ünitesi (sol)
    X, Yy, Z = .112, .150, .050
    g.kutu((X, Yy, Z), (.076, .088, .140), None, .008 if d == 0 else 0); kapla(g, 'zeytin', kenar='kenar')
    if d < 2: g.kutu((.070, .118, Z), (.030, .024, .090), None, pah * .6); kapla(g, 'koyu')
    m = (20, 9, 5)[d]; o = (I, (X, Yy + .010, 0)); zf = Z + .070
    if d < 2:
        cevir(g, [(zf + .012, .021), (zf + .026, .023), (zf + .026, .0275), (zf + .020, .029), (zf, .029)] if d == 0 else [(zf + .012, .022), (zf + .026, .028), (zf, .029)], m, 'koyu', o); kapla(g, 'koyu'); cevir(g, [(zf + .015, .0001), (zf + .012, .0215)], m, 'cam', o); kapla(g, 'cam')
        zb = Z - .070; cevir(g, [(zb, .017), (zb - .018, .0175), (zb - .024, .021), (zb - .048, .0245), (zb - .049, .0215), (zb - .030, .016)] if d == 0 else [(zb, .018), (zb - .048, .0235), (zb - .035, .015)], m, 'kaucuk', o); kapla(g, 'kaucuk'); cevir(g, [(zb - .032, .0165), (zb - .031, .0001)], m, 'cam', o); kapla(g, 'cam')
    else: cevir(g, [(zf + .022, .0001), (zf + .02, .027), (zf, .029)], m, 'cam', o); kapla(g, 'cam')
    if d == 0:
        o2 = (I, (X + .020, Yy - .027, 0)); cevir(g, [(zf + .006, .008), (zf + .012, .0095), (zf + .010, .012), (zf, .012)], 12, 'koyu', o2); kapla(g, 'koyu'); cevir(g, [(zf + .007, .0001), (zf + .006, .0085)], 12, 'cam', o2); kapla(g, 'cam')
        o3 = (X - .018, Yy - .027); g.kutu((*o3, zf + .003), (.026, .018, .006), None, .0015); kapla(g, 'koyu')
        for i in range(6): g.kutu((X + .0405, Yy + .012, Z - .044 + i * .0125), (.007, .046, .0045), None, 0); kapla(g, 'koyu')
        g.kutu((X + .040, Yy + .004, Z + .044), (.006, .052, .030), None, .0015); kapla(g, 'zeytin', kenar='kenar')
        for sx in (1, -1):
            for sy in (1, -1): g.boru([(X + sx * .030, Yy + sy * .036, zf - .001), (X + sx * .030, Yy + sy * .036, zf + .003)], .0036, 6); kapla(g, 'koyu')
        g.donel([(.0001, .0135), (.011, .013), (.012, .010), (.012, 0)][::-1], 12, (I, (X - .014, Yy + .043, Z - .030))); kapla(g, 'koyu'); g.kutu((X + .012, Yy + .046, Z + .018), (.030, .007, .052), None, .0015); kapla(g, 'koyu')
        for zc in (.028, .048): g.kutu((X + .012, Yy + .051, Z + zc - .02), (.009, .004, .009), None, .001); kapla(g, 'kaucuk')
        g.boru([(X - .010, Yy - .043, Z - .040), (X - .014, Yy - .068, Z - .050), (.078, .066, Z - .085), (.045, .054, Z - .105), (.018, .052, Z - .110)], .0038, 6); kapla(g, 'kaucuk')
    return g
def omuzfuze(d):
    g = Ag(); n = (18, 7)[d]; pr = [(.600, .0001), (.597, .008), (.588, .015), (.570, .0215), (.540, .0275), (.500, .0315), (.450, .033), (.120, .033), (.118, .0338), (.100, .0338), (.098, .033), (-.560, .033), (-.575, .030), (-.600, .029), (-.600, .022)] if d == 0 else [(.600, .0001), (.555, .025), (.450, .033), (-.560, .033), (-.600, .029)]
    p = A(pr); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; cevir(g, pr, n, 'fuze', None, vb=L / L[-1], k=40); cevir(g, [(-.600, .029 if d else .022), (-.59 if d == 0 else -.6, .0001)], n, 'kara'); kapla(g, 'kara')
    for k in range(4):
        R = donZ(k * np.pi / 2 + np.pi / 4)
        for V in ([(.030, -.470), (.098, -.545), (.098, -.592), (.030, -.592)], [(.030, .400), (.064, .372), (.064, .350), (.030, .345)]):
            if d and V[0][1] > 0: continue
            V = A([(x, 0, z) for x, z in V], F8); h = .0016
            for yo in (1, -1): F = A([[0, 1, 2], [0, 2, 3]]); F = F if yo < 0 else F[:, ::-1]; g.ek((V + A([0, h * yo, 0])) @ R.T, F, k=1, kay=False); kapla(g, 'kanatcik')
            if d == 0:
                for i in range(3): q = A([V[i] + (0, h, 0), V[i + 1] + (0, h, 0), V[i + 1] - (0, h, 0), V[i] - (0, h, 0)]); g.ek(q @ R.T, A([[0, 1, 2], [0, 2, 3]]), k=1, kay=False); kapla(g, 'kanatcik')
    return g
def boya():
    B = Boya(); G0 = par(rampa(0)); ZE, ZA, KO, CE = renk('43442f'), renk('525340'), renk('26272a'), renk('8b8a85'); rg = lambda hh, ww, b, t, k=(1, 1): gurultu(np.c_[(np.mgrid[0:hh, 0:ww][1] * k[0]).ravel(), (np.mgrid[0:hh, 0:ww][0] * k[1]).ravel(), np.zeros(hh * ww)] * 1., b, t, 4).reshape(hh, ww)
    def zey(hh, ww, t, asin=0.):
        a, b, c, cz_ = rg(hh, ww, 90, t), rg(hh, ww, 22, t + 1), rg(hh, ww, 3.5, t + 2), rg(hh, ww, 5, t + 3, (.10, 1)); q = karis(ZE * np.ones((hh, ww, 3)), ZA, puruz(.40, .65, a) * .7) * (.86 + .20 * b + .10 * c)[..., None]; q = karis(q, renk('2f2c22'), puruz(.55, .85, b * .6 + cz_ * .4) * .35); sy = puruz(.70, .76, b * .35 + cz_ * .45 + c * .15 + asin); q = karis(q, CE * (.55 + .4 * c)[..., None], sy * .85); return q, c * .25 - sy * .5, np.clip(.62 + .14 * (b - .5) - sy * .25, .2, 1), sy * .85
    p, n = ada(G0, 'tup'); x, y, z = np.moveaxis(p, -1, 0); hh, ww = z.shape; r = np.hypot(x - CX, y - CY); an = np.arctan2(x - CX, y - CY); kn = np.exp(-((np.abs(z - .625) - .021) / .003) ** 2) + np.exp(-((np.abs(z + .762) - .03) / .003) ** 2); c, h, ro, me = zey(hh, ww, 5, 0.); a2 = puruz(.050, .057, r); cz2 = lambda v, w: np.exp(-(v / w) ** 2)
    ck = sum(cz2(z - q, .0016) for q in (.48, .18, -.12, -.40, -.62)) + cz2(((an + np.pi) / (2 * np.pi) * 1. % 1 - .5) * .29, .0014) * (np.abs(z) < .55); c *= (1 - .45 * np.clip(ck, 0, 1))[..., None]; h = h - ck; kk = KO * (.8 + .5 * rg(hh, ww, 6, 71))[..., None]; c = karis(c, kk, a2 * .92); ro = ro * (1 - a2) + .42 * a2; me = me * (1 - a2) + .75 * a2; c = karis(c, CE * .8, np.clip(kn, 0, 1) * a2 * puruz(.35, .6, rg(hh, ww, 9, 72)) * .8)
    for q in (.545, -.655): b_ = puruz(.014, .012, np.abs(z - q)) * (1 - a2); c = karis(c, renk('8f7a34') * (.8 + .3 * rg(hh, ww, 8, 73))[..., None], b_ * puruz(.30, .42, rg(hh, ww, 7, 74)) * .9)
    isl = puruz(-.60, -.80, z) * .75; c = karis(c, renk('191613'), isl * (.5 + .6 * rg(hh, ww, 25, 75))); pl = (np.abs(z + .30) < .030) & (np.abs(an - 1.2) < .22); c[pl] = renk('77766c') * .8; h = h - np.abs(gf(pl * 1., .8) - gf(pl * 1., 2)) * 2; B.koy('tup', c, h, ro, me)
    _, _, hh, ww = B.yer('zeytin'); B.koy('zeytin', *zey(hh, ww, 15)); _, _, hh, ww = B.yer('kenar'); B.koy('kenar', *zey(hh, ww, 25, .13))
    for ad, rn, ro, me, b in (('koyu', '2a2b2e', .42, .8, 0), ('kaucuk', '1b1b1a', .88, 0, 1), ('kara', '100f0e', .9, 0, 0), ('kanatcik', '5b5c54', .55, .4, 0)):
        _, _, hh, ww = B.yer(ad); a, b1, b2 = rg(hh, ww, 40, 31), rg(hh, ww, 9, 32), rg(hh, ww, 5, 33, (.12, 1)); yy, xx = np.mgrid[0:hh, 0:ww]; c = renk(rn) * (.70 + .35 * a + .30 * b1)[..., None]; h = b1 * .25; sy = puruz(.60, .74, b2 * .6 + b1 * .3 + .05) * (.5 if ad in ('koyu', 'kanatcik') else 0); c = karis(c, CE * .85, sy)
        if b: d_ = np.sin((xx + yy) * 1.05) * np.sin((xx - yy) * 1.05); h = d_ * .9; c = c * (1 + .28 * d_)[..., None]; c = karis(c, renk('4a4335'), puruz(.55, .8, a) * .22)
        B.koy(ad, c, h, np.clip(ro + .2 * (b1 - .5), .1, 1), np.full((hh, ww), me))
    _, _, hh, ww = B.yer('cam'); yy, xx = np.mgrid[0:hh, 0:ww] / hh; B.koy('cam', karis(renk('16202a') * np.ones((hh, ww, 3)), renk('54465e'), np.clip(1.1 - yy - xx * .4, 0, 1) * .8), yy * 0, yy * 0 + .08, yy * 0 + .1)
    _, _, hh, ww = B.yer('fuze'); a = (np.mgrid[0:hh, 0:ww][1] + .5) / ww * 1.235; g1, g2 = rg(hh, ww, 40, 41), rg(hh, ww, 6, 42); c = renk('6b6d5a') * np.ones((hh, ww, 3)); c = karis(c, renk('2a3138'), (a < .045) * 1.); c = karis(c, renk('8a8b82'), ((a > .045) & (a < .16)) * 1.); c = karis(c, renk('7d4a2a'), (np.abs(a - .30) < .014) * 1.); c = karis(c, renk('8f7a34'), (np.abs(a - .60) < .010) * 1.); ck = sum(np.exp(-((a - q) / .0025) ** 2) for q in (.045, .16, .50, .74, 1.02)); c = c * (.80 + .22 * g1 + .16 * g2)[..., None] * (1 - .5 * np.clip(ck, 0, 1))[..., None]; c = karis(c, renk('1b1815'), puruz(1.12, 1.24, a) * .85); B.koy('fuze', c, -ck, .5 + .15 * (g2 - .5) - .3 * (a < .045), .25 * (a > .045)); B.yaz('fuzeatar')
if __name__ == '__main__':
    if '-g' not in sys.argv: boya()
    g = Glb(); m0 = g.malzeme('fuzeatar', *(g.doku(AR + f'fuzeatar_{k}.jpg') for k in 'dno'), 1., 1.); a = g.dugum('Fuzeatar'); b = g.dugum('FuzeOmuz'); say = {}; SN = {}
    for ad, f, ata, m in (('Fuzeatar', rampa, a, 3), ('FuzeOmuz', omuzfuze, b, 2)):
        for d in range(m): q = isikla({ad: (par(f(d)), np.zeros(3))})[ad]; SN[ad, d] = q; me, u = g.ag(f'{ad}_LOD{d}', [(*q, m0)]); g.dugum(f'{ad}_LOD{d}', me, ata=ata); say.setdefault(ad, []).append(u)
    BOS = dict(NamluUcu=[CX, CY, .655], ArkaUc=[CX, CY, -.80], SagEl=[0, -.038, -.147], SolEl=[.002, .0, .108], Nisan=[.112, .160, -.075], Tetik=[0, .012, -.082], Omuz=[CX, .034, -.37]); [g.dugum(k, t=v, ata=a) for k, v in BOS.items()]
    json.dump(dict(ucgen=say, kutu=kt(SN['Fuzeatar', 0][0]), fkutu=kt(SN['FuzeOmuz', 0][0]), bos=BOS), open(AR + 'fuzeatar_olcu.json', 'w')); print(say, kt(SN['Fuzeatar', 0][0]), g.yaz(KOK + '/ham/Fuzeatar.glb') // 1024, 'KB')
    Q, R1, R2, F0 = SN['Fuzeatar', 0], SN['Fuzeatar', 1], SN['Fuzeatar', 2], SN['FuzeOmuz', 0]; o = np.zeros(3)
    resim('f', [([(Q, o)], (1.45, .45, .75), (.02, .08, -.07), 38, None), ([(Q, o)], (-1.3, .3, .9), (.02, .08, -.05), 38, None), ([(Q, o)], (.55, .30, -.42), (.05, .09, .0), 42, None), ([(Q, o)], (.50, .22, .62), (.05, .09, .06), 42, None), ([(F0, o)], (.75, .35, .75), (0, 0, 0), 48, None), ([(R1, (0, .15, 0)), (R2, (0, -.18, 0))], (1.6, .35, .6), (0, .08, 0), 40, None)], 'fuzeatar', KOK + '/../g/O_fuzeatar.jpg')
