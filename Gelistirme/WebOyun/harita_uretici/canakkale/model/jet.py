# SavasJeti: çift motorlu, çift dikey kuyruklu özgün savaş jeti (işaretsiz gri kamuflaj) + Bomba + Fuze. Kök ağırlık merkezinde, burun +z, sol kanat +x
from ortak58 import *
kur(dict(govde=(8, 8, 2040, 480), kanal=(8, 496, 1400, 900), yatay=(1416, 496, 1736, 900), dikey=(1752, 496, 2040, 900), ust=(8, 916, 760, 1560), alt=(776, 916, 1528, 1560), kabin=(1544, 916, 2040, 1240), nozul=(1544, 1256, 2040, 1560), bomba=(8, 1576, 840, 1860), fuze=(856, 1576, 1480, 1736), kanatcik=(1496, 1576, 1640, 1720), kara=(1656, 1576, 1812, 1732), boya=(1828, 1576, 2040, 1788), acik=(856, 1752, 1012, 1908), egz=(1028, 1752, 1316, 2040), gri=(1332, 1752, 1812, 2040), alev=(8, 1876, 160, 2028)))
from scipy.interpolate import PchipInterpolator as PI
GK = A([(7.35, .02, -.08, -.13, 2, 2), (7.0, .13, .03, -.24, 2, 2), (6.4, .27, .16, -.40, 2, 2), (5.6, .41, .31, -.54, 2, 2), (4.6, .53, .47, -.64, 2.1, 2.1), (3.4, .62, .62, -.70, 2.1, 2.3), (2.0, .72, .70, -.74, 2.2, 2.8), (.6, .84, .74, -.74, 2.4, 3.2), (-1., .92, .72, -.72, 2.5, 3.4), (-3., .88, .60, -.64, 2.4, 3.2), (-4.8, .70, .44, -.46, 2.3, 3.), (-6., .46, .28, -.24, 2.2, 2.6), (-6.7, .24, .15, -.05, 2, 2)])[::-1]
ks = lambda z: PI(GK[:, 0], GK[:, 1:])(z); Z0, Z1 = 7.35, -6.7
def dilim(q, z, na): en, us, al, e1, e2 = q; t = np.linspace(0, np.pi, na); o = (us + al) / 2; c, s = np.cos(t), np.sin(t); e = np.where(c >= 0, e1, e2); return np.c_[en * np.abs(s) ** (2 / e), np.where(c >= 0, o + (us - o) * np.abs(c) ** (2 / e), o + (al - o) * np.abs(c) ** (2 / e)), np.full(na, z)]
KN = [(2.75, .40, .50, 5), (2.0, .43, .52, 4.5), (.4, .49, .53, 3.6), (-1.6, .53, .52, 2.9), (-3.8, .53, .51, 2.3), (-5.6, .50, .50, 2.), (-6.3, .475, .475, 2.)]; NX, NY = .98, -.10
def halka(z, a, b, e, n, egik=0.): t = np.linspace(0, 2 * np.pi, n + 1); s, c = np.sin(t), np.cos(t); x, y = a * np.sign(s) * np.abs(s) ** (2 / e), b * np.sign(c) * np.abs(c) ** (2 / e); return np.c_[NX + x, NY + y, z + egik * y]
def yuzey(g, d, kok, yon, nor, z0, c0, z1, c1, L, kal, ads, nx, nc):  # iki yüzlü uçlu kanat: açıklık yon, kalınlık nor
    s = np.r_[np.linspace(0, .985, nx - 1), 1.]; c = (1 - np.cos(np.linspace(0, np.pi, nc))) / 2; zt = max(z0, z1); zb = min(z0 - c0, z1 - c1)
    for k, ad in ((1, ads[0]), (-1, ads[1])):
        P = np.zeros((nx, nc, 3)); V = np.zeros((nx, nc, 2))
        for i, q in enumerate(s): zo, ve = z0 + (z1 - z0) * q, c0 + (c1 - c0) * q; y, _ = profil(c, kal * (1 if i < nx - 1 else .0), 0); y = np.where(c > .999, 0, y); zz = zo - ve * c; P[i] = A(kok) + A(yon) * q * L + A(nor) * (k * ve * y)[:, None] + A([0, 0, 1.]) * zz[:, None]; V[i] = uv(ad, q, (zt - zz) / (zt - zb))
        n, m = nx, nc; ii, j = np.meshgrid(np.arange(n - 1), np.arange(m - 1), indexing='ij'); v = (ii * m + j).ravel(); F = np.concatenate([np.c_[v, v + m, v + m + 1], np.c_[v, v + m + 1, v + 1]]); p = P.reshape(-1, 3); nn = np.cross(p[F[:, 1]] - p[F[:, 0]], p[F[:, 2]] - p[F[:, 0]]); ar = np.linalg.norm(nn, axis=1) > 1e-7; F, nn = F[ar], nn[ar]; F = F if (nn @ A(nor)).sum() * k > 0 else F[:, ::-1]; g.ek(p, F, V.reshape(-1, 2)[F], k=50)
CA = np.radians(19); DY, DN = A([np.sin(CA), np.cos(CA), 0]), A([np.cos(CA), -np.sin(CA), 0]); AH = np.radians(-2.5)
def yari(g, d):
    nz, na = ((26, 13), (11, 6), (6, 4))[d]; zz = Z0 + (Z1 - Z0) * np.linspace(0, 1, nz) ** 1.12; q = ks(zz); t = np.linspace(0, np.pi, na); P = np.stack([dilim(q[i], zz[i], na) for i in range(nz)]); izgara(g, P, lambda a, b: uv('govde', a, b), (Z0 - zz) / (Z0 - Z1), t / np.pi)
    n = (18, 9, 5)[d]; K = KN if d == 0 else [KN[i] for i in ((0, 2, 4, 6) if d == 1 else (0, 6))]; P = np.stack([halka(*k, n, .32 if i == 0 else 0) for i, k in enumerate(K)]); izgara(g, P, lambda a, b: uv('kanal', a, b), A([(2.75 - k[0]) / 9.05 for k in K]), np.linspace(0, 1, n + 1), k=45)
    ic = [halka(1.9, .02, .02, 2, n), halka(1.9, .35, .44, 5, n), halka(2.68, .365, .465, 5, n, .32), halka(2.75, .40, .50, 5, n, .32)] if d < 2 else [halka(2.6, .02, .02, 2, n, .32), halka(2.75, .40, .50, 5, n, .32)]
    for i in range(len(ic) - 1): izgara(g, np.stack(ic[i:i + 2]), lambda a, b: uv('kara', a, b), A([0, 1]), np.linspace(0, 1, n + 1), k=30); kapla(g, 'gri' if i == len(ic) - 2 and d < 2 else 'kara', 160)
    N = [(-6.3, .475), (-6.36, .455), (-6.62, .43), (-6.95, .365), (-6.955, .34)] if d == 0 else [(-6.3, .475), (-6.95, .35)]; n2 = (20, 9, 5)[d]; T = (np.eye(3), (NX, NY, 0)); cevir(g, N, n2, 'nozul', T, k=30)
    I_ = [(-6.955, .34), (-6.55, .37), (-6.20, .33)] if d == 0 else [(-6.95, .35), (-6.3, .33)]; cevir(g, I_, n2, 'kara', T); kapla(g, 'kara', 160); cevir(g, [(I_[-1][0], I_[-1][1]), (I_[-1][0] + .001, .0001)], n2, 'egz', T); Q = np.concatenate(g.p)[g.f[-1]]; g.u[-1] = uv('egz', .5 + (Q[..., 0] - NX) / .72, .5 - (Q[..., 1] - NY) / .72)
    nk = ((9, 9), (4, 5), (3, 3))[d]; yuzey(g, d, (1.25, .02, 0), (np.cos(AH), np.sin(AH), 0), (-np.sin(AH), np.cos(AH), 0), 1.25, 4.55, -1.70, 1.20, 3.62, .048, ('ust', 'alt'), *nk)
    nk = ((6, 7), (3, 4), (3, 3))[d]; yuzey(g, d, (1.30, -.12, 0), (np.cos(.05), -np.sin(.05), 0), (np.sin(.05), np.cos(.05), 0), -4.05, 2.35, -5.95, .95, 2.05, .045, ('yatay', 'yatay'), *nk); yuzey(g, d, (1.02, .30, 0), DY, DN, -2.75, 2.75, -5.05, 1.05, 2.75, .050, ('dikey', 'dikey'), *nk)
    # kök uzantısı (LERX)
    C = A([(.50, 4.75), (.80, 4.05), (1.02, 3.1), (1.22, 1.9), (1.62, .98), (1.62, .3), (.55, .3)]) if d < 2 else A([(.50, 4.75), (1.02, 3.1), (1.62, .98), (.55, .3)])
    for yo in (1, -1):
        P = np.c_[C[:, 0], .085 + yo * .035 * np.r_[.1, np.full(len(C) - 1, 1.)] * (C[:, 0] < 1.0) + yo * .012, C[:, 1]]; F = A([[0, i, i + 1] for i in range(1, len(C) - 1)]); nn = np.cross(P[F[0, 1]] - P[F[0, 0]], P[F[0, 2]] - P[F[0, 0]]); g.ek(P, F if nn[1] * yo > 0 else F[:, ::-1], k=30); kapla(g, 'gri', 150)
        if yo > 0: UP = P
        elif d < 2:
            for i in range(4): q = A([UP[i], UP[i + 1], P[i + 1], P[i]]); F = A([[0, 1, 2], [0, 2, 3]]); nn = np.cross(q[1] - q[0], q[2] - q[0]); g.ek(q, F if nn[0] > 0 else F[:, ::-1], k=30); kapla(g, 'gri', 150)
    # kabin camı
    zc = A([5.35, 5.0, 4.5, 3.85, 3.1, 2.4, 1.6]) if d == 0 else A([5.35, 4.7, 3.6, 1.6]) if d == 1 else A([5.35, 3.9, 1.6]); h = np.interp(zc, [1.6, 2.4, 3.1, 3.85, 4.5, 5.0, 5.35], [.03, .24, .40, .47, .40, .22, .0]); w = np.interp(zc, [1.6, 2.4, 3.1, 3.85, 4.5, 5.0, 5.35], [.10, .25, .34, .37, .35, .29, .20]); na = (8, 4, 3)[d]; t = np.linspace(0, np.pi / 2, na); us = ks(zc)[:, 1]; P = np.stack([w[:, None] * np.sin(t) ** .85, us[:, None] - .14 + (h[:, None] + .14) * np.cos(t) ** .8, np.repeat(zc[:, None], na, 1)], -1); izgara(g, P, lambda a, b: uv('kabin', a, b), (5.35 - zc) / 3.75, t / t[-1], k=40)
    # askılar, kanat ucu rayı, karın yüzgeci, kapak kabartıları
    for x, z in BYER: y = .02 + np.tan(AH) * (x - 1.25); g.kutu((x, y - .15, z), (.06, .24, 1.30), None, .012 if d == 0 else 0, at='' if d == 0 else '+y'); kapla(g, 'gri', 150)
    g.kutu((4.90, UY + .0, -2.05), (.07, .085, 1.9), None, .015 if d == 0 else 0); kapla(g, 'gri', 150)
    if d == 0:
        g.boru([(.20, -.22, 6.30), (.33, -.27, 6.40), (.34, -.27, 6.70)], .012, 5); kapla(g, 'acik', 150)
        yuzey(g, d, (1.22, -.52, 0), (.42, -.907, 0), (.907, .42, 0), -4.3, 1.1, -4.75, .55, .42, .05, ('yatay', 'yatay'), 3, 4)
        for z in (-2.9, -1.1, .6): g.kutu((1.40 + (.6 - z) * 0, -.14, z - 1.2), (.09, .10, .62), None, .025); kapla(g, 'gri', 150)
UY = .02 + np.tan(AH) * 3.65; BYER = [(2.25, -.95), (3.35, -1.35)]
def orta(g, d):
    g.boru([(0, -.105, 7.30), (0, -.105, 7.62), (0, -.105, 8.05)] if d < 2 else [(0, -.105, 7.3), (0, -.105, 8.05)], [.022, .015, .006] if d < 2 else [.02, .005], (7, 4, 3)[d]); kapla(g, 'acik', 150)
    if d == 0: g.kutu((0, .76, .9), (.03, .14, .26), None, .01); kapla(g, 'gri', 150); g.kutu((0, -.78, 3.0), (.03, .16, .24), None, .01); kapla(g, 'gri', 150); g.kutu((0, float(ks(5.62)[1]) + .012, 5.62), (.10, .04, .06), None, .004); kapla(g, 'kara', 150)
def bomba(d):  # 2,2 m, +z burun, kök ortada
    g = Ag(); n = (16, 7)[d]; pr = [(1.10, .0001), (1.085, .022), (1.02, .040), (.98, .062), (.82, .112), (.58, .152), (.28, .171), (-.20, .170), (-.55, .140), (-.85, .098), (-1.02, .078), (-1.10, .076), (-1.10, .055)] if d == 0 else [(1.10, .0001), (.98, .07), (.45, .17), (-.25, .17), (-1.10, .076)]
    p = A(pr); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(p, axis=0), axis=1))]; cevir(g, pr, n, 'bomba', None, vb=L / L[-1], k=40); cevir(g, [(-1.10, .076 if d else .055), (-1.09 if d == 0 else -1.1, .0001)], n, 'kara'); kapla(g, 'kara', 400)
    for k in range(4):
        R = donZ(k * np.pi / 2 + np.pi / 4); V = A([(.10, 0, -.58), (.235, 0, -.80), (.235, 0, -1.12), (.07, 0, -1.12)], F8); h = .006 if d == 0 else .0015
        for yo in (1, -1): F = A([[0, 1, 2], [0, 2, 3]]); g.ek((V + A([0, h * yo, 0])) @ R.T, F if yo < 0 else F[:, ::-1], k=1, kay=False); kapla(g, 'boya', 420)
        if d == 0:
            for i in range(3): q = A([V[i] + (0, h, 0), V[i + 1] + (0, h, 0), V[i + 1] - (0, h, 0), V[i] - (0, h, 0)]); g.ek(q @ R.T, A([[0, 1, 2], [0, 2, 3]]), k=1, kay=False); kapla(g, 'boya', 420)
            R2 = donZ(k * np.pi / 2); g.kutu(R2 @ A([.158, 0, -.98]), (.012, .29, .20), R2, 0); kapla(g, 'boya', 420)
    if d == 0:
        for z in (.19, -.19): t = np.linspace(0, np.pi, 6); g.boru(np.c_[0 * t, .165 + .045 * np.sin(t), z + .032 * np.cos(t)], .009, 5); kapla(g, 'acik', 400)
    return g
BOMBAY = [(s * x, round(float(.02 + np.tan(AH) * (x - 1.25) - .27 - .20), 3), z) for x, z in BYER for s in (1, -1)]; FUZEY_ = [(s * 5.015, round(float(UY), 3), -1.95) for s in (1, -1)]
def fz(d): q = par(U.fuze(d)); return q
def parca(d, ad):
    if ad == 'govde': a = cift(yari, d); g = Ag(); orta(g, d); Q = g.dizi(); q = kaynak(np.concatenate([a[0], Q[0]]), np.concatenate([a[1], Q[1] + len(a[0])]), np.concatenate([a[2], Q[2]]), np.concatenate([a[3], Q[5]])); return [q[0], q[1], kis(q[0], q[2], (U.W, U.W))]
    if ad == 'Fuze': return fz(d)
    if ad == 'Bomba': return par(bomba(d))
    b, f = par(bomba(1)), fz(min(2, d + 1)); L = [(b, t) for t in (BOMBAY if d < 2 else BOMBAY[:0])] + [(f, t) for t in FUZEY_]
    if d == 2: k = Ag(); [(cevir(k, [(1.1, .0001), (.4, .17), (-1.1, .08)], 3, 'bomba', (np.eye(3), t))) for t in BOMBAY]; L = [(par(k), (0, 0, 0))]
    return [np.concatenate([q[0] + A(t, F8) for q, t in L]), np.concatenate([q[1] for q, t in L]), np.concatenate([q[2] for q, t in L])]
def boya():
    B = Boya(); G0 = parca(0, 'govde'); A1, A2, A3 = renk('788087'), renk('575f66'), renk('a6acaf'); e2 = lambda v, w: np.exp(-(v / w) ** 2)
    def temel(p, ck, per, alt=0., kir=0.):
        s = p.shape[:2]; q = p.reshape(-1, 3); g1, g2, g3 = (gurultu(q * A([1, .6, .55]) if b > 1 else q, b, t, 4).reshape(s) for b, t in ((2.4, 111), (.5, 112), (.10, 113))); ak = gurultu(q * A([1, 1, .10]), .14, 114, 3).reshape(s)
        c = karis(A1 * np.ones((*s, 3)), A2, puruz(.46, .50, g1)); c = karis(c, A3, alt); c = c * (.90 + .13 * g2 + .07 * g3)[..., None]; c = c * (1 - .16 * puruz(.5, .75, ak) - .10 * puruz(.55, .8, g2))[..., None]; kk = gf(np.clip(ck, 0, 1), 2.5); c = c * (1 - .30 * np.clip(ck, 0, 1) - .09 * np.clip(per, 0, 1) - .08 * np.clip(kk * 2, 0, 1))[..., None]; c = karis(c, renk('2a2724'), np.clip(kir, 0, .85)); sy = puruz(.72, .78, g3 * .6 + g2 * .4); c = karis(c, renk('b5b6b4'), sy * .4); return c, -ck + per * .4, np.clip(.50 + .16 * (g2 - .5) + .2 * kir, .2, 1), np.full(s, .12)
    def harita(ad): p, n = ada(G0, ad); x, y, z = np.moveaxis(p, -1, 0); return p, x, y, z, np.zeros(x.shape), np.zeros(x.shape)
    ct = lambda m: np.abs(gf(m * 1., .7) - gf(m * 1., 1.8)) * 3.2; nok = lambda z: e2(((z * 68) % 5) - 2.5, 1.1)
    p, x, y, z, ck, per = harita('govde'); v = (np.mgrid[0:x.shape[0], 0:1][0] + .5) / x.shape[0]
    for q in (5.75, 5.0, 4.2, 3.3, 2.5, 1.7, .8, -.2, -1.2, -2.3, -3.4, -4.5, -5.4): ck += e2(z - q, .013) * .9; per += e2(np.abs(z - q) - .045, .010) * e2((v * x.shape[0]) % 5 - 2.5, 1.1)
    for q in (.30, .52, .74): ck += e2((v - q) * 2.4, .012) * (z < 5.7) * .8; per += e2((v - q - .02) * 2.4, .010) * nok(z)
    ck += ct((np.abs(z - 4.6) < .22) & (np.abs(v - .60) < .07)) + ct((np.abs(z - 2.9) < .35) & (np.abs(v - .88) < .09)) + ct((np.abs(z + .8) < .5) & (np.abs(v - .16) < .05)); c, h, ro, me = temel(p, ck, per, puruz(-.25, -.45, y) * .8, puruz(-4.8, -6.6, z) * .35); c = karis(c, renk('3f444a') * (.9 + .15 * gurultu(p.reshape(-1, 3), .3, 9, 3).reshape(x.shape))[..., None], puruz(6.02, 6.05, z)); c = karis(c, renk('33373a'), (y > .28) * (np.abs(z - 5.55) < .32) * (x < .24) * 1.); B.koy('govde', c, h, ro, me)
    p, x, y, z, ck, per = harita('kanal'); an = np.arctan2(x - NX, y - NY)
    for q in (2.35, 1.4, .3, -.8, -2., -3.1, -4.2, -5.1, -5.9): ck += e2(z - q, .013) * .9; per += e2(np.abs(z - q) - .045, .010) * e2((an * 30) % 5 - 2.5, 1.1)
    for q in (-2.35, -.78, .78, 2.35): ck += e2((an - q) * .5, .012) * .8
    ck += ct((np.abs(z + 1.5) < .45) & (np.abs(an - 1.5) < .5)) + ct((np.abs(z + 3.6) < .6) & (np.abs(np.abs(an) - 2.9) < .35)); c, h, ro, me = temel(p, ck, per, puruz(-.3, -.5, y) * .8, puruz(-4.4, -6.2, z) * .75 * (.6 + .6 * gurultu(p.reshape(-1, 3) * A([1, 1, .1]), .12, 8, 3).reshape(x.shape))); B.koy('kanal', c, h, ro, me)
    for ad, al in (('ust', 0.), ('alt', .8)):
        p, x, y, z, ck, per = harita(ad); s = np.clip((x - 1.25) / 3.62, 0, 1); zo, ve = 1.25 - 2.95 * s, 4.55 - 3.35 * s; o = (zo - z) / ve
        for q in (.10, .28, .50, .74): ck += e2((o - q) * ve, .012) * .8; per += e2((o - q - .012) * ve, .010) * e2((x * 99) % 5 - 2.5, 1.1) * (o < .74)
        for q in (1.7, 2.25, 2.9, 3.35, 4.0, 4.5): ck += e2(x - q, .010) * (o < .74) * .8; per += e2(np.abs(x - q) - .035, .008) * nok(z) * (o < .74)
        for m in ((o > .76) & (x > 1.5) & (x < 3.0), (o > .76) & (x > 3.06) & (x < 4.6), (o < .085) & (x > 1.6) & (x < 4.7)): ck += ct(m) * 1.1
        c, h, ro, me = temel(p, ck, per, al, 0 * x + .22 * puruz(.7, 1., o)); B.koy(ad, c, h, ro, me)
    for ad in ('yatay', 'dikey'):
        p, x, y, z, ck, per = harita(ad); s = (x - 1.3) / 2.05 if ad == 'yatay' else (y - .30) / (2.75 * np.cos(CA)); zo, ve = (-4.05 - 1.9 * s, 2.35 - 1.4 * s) if ad == 'yatay' else (-2.75 - 2.3 * s, 2.75 - 1.7 * s); o = (zo - z) / ve
        for q in (.12, .62 if ad == 'dikey' else .45): ck += e2((o - q) * ve, .013) * 1.
        for q in (.25, .55, .85): ck += e2((s - q) * 2.2, .012) * (o < .62) * .8; per += e2((s - q - .015) * 2.2, .010) * nok(z) * (o < .62)
        c, h, ro, me = temel(p, ck, per, 0., .25 * puruz(.75, 1., o)); c = karis(c, renk('4b5055'), (s > .93) * 1. * (ad == 'dikey')); B.koy(ad, c, h, ro, me)
    ag = lambda ad: (lambda hh, ww: (hh, ww, *((np.mgrid[0:hh, 0:ww] + .5) / hh)))(*B.yer(ad)[2:]); rg = lambda b, a, t, bo=.2: gurultu(np.c_[a.ravel(), b.ravel(), b.ravel() * 0], bo, t, 4).reshape(a.shape)
    hh, ww, b, a = ag('kabin'); f = a * hh / ww; zc = 5.35 - f * 3.75; cr = np.maximum.reduce([np.abs(zc - 4.62) < .035, np.abs(zc - 2.55) < .03, b > .90, zc < 1.95, zc > 5.25]) * 1.; cr = gf(cr, .6); cam = karis(renk('20262b') * np.ones((hh, ww, 3)), renk('8a7a52'), np.clip((1 - b) * .55 + (rg(b, a, 3) - .5) * .4, 0, .6)); B.koy('kabin', karis(cam, A2 * .85, cr), cr * .8, .08 + .45 * cr, .35 * (1 - cr))
    hh, ww, b, a = ag('nozul'); f = a * hh / ww; pt = e2((b * 20) % 1 - .5, .07); B.koy('nozul', karis(renk('4c4740') * (.65 + .6 * rg(b, a, 4))[..., None], renk('3b4552'), puruz(.45, .8, rg(b, a, 5, .4)) * .5) * (1 - .55 * pt - .35 * e2(f - .22, .02))[..., None], -pt * 1.5, .42 + 0 * a, .75 + 0 * a)
    hh, ww, b, a = ag('egz'); r = np.hypot(a - .5, b - .5) * 2; th = np.arctan2(a - .5, b - .5); B.koy('egz', karis(renk('1a1512') * np.ones((hh, ww, 3)), renk('b0581f'), np.clip(e2(r - .62, .10) * .6 + e2(r - .30, .06) * .4, 0, 1) * (.55 + .45 * np.cos(th * 16))), r * 0, r * 0 + .8, r * 0)
    hh, ww, b, a = ag('bomba'); f = a * hh / ww; g1, g2 = rg(b, a, 6), rg(b, a, 7, .05); c = renk('4d5138') * (.75 + .35 * g1 + .2 * g2)[..., None]; c = karis(c, renk('9a8432') * (.85 + .2 * g2)[..., None], (np.abs(f - .19) < .012) + (np.abs(f - .225) < .006) * 1.); c = karis(c, renk('77766d'), (f < .055) * 1.); ck = e2(f - .055, .004) + e2(f - .5, .003) + e2(f - .72, .004); sy = puruz(.68, .74, g2 * .6 + g1 * .4); c = karis(c * (1 - .5 * ck)[..., None], renk('8b8a85'), sy * .6); B.koy('bomba', c, -ck, .6 - .2 * sy, .5 * sy)
    hh, ww, b, a = ag('fuze'); f = a * hh / ww; g1 = rg(b, a, 61, .16); c = renk('b4b6b2') * np.ones((hh, ww, 3)); c = karis(c, renk('3a4046'), (f < .07) * 1.); c = karis(c, renk('8f7a34'), (np.abs(f - .30) < .014) * 1.); c = karis(c, renk('7d3b2a'), (np.abs(f - .58) < .012) * 1.); ck = e2(f - .07, .005) + e2(f - .44, .004) + e2(f - .75, .004); c = c * (.80 + .3 * g1)[..., None] * (1 - .5 * np.clip(ck, 0, 1))[..., None]; c = karis(c, renk('1f1b18'), puruz(.90, 1., f) * .8); B.koy('fuze', c, -ck, .5 + 0 * f, .1 + 0 * f)
    for ad, rn, ro, me in (('kara', '141414', .85, 0.), ('acik', '8d8f8e', .4, .7), ('kanatcik', '8f918d', .5, .2), ('boya', '4a4d38', .6, .1), ('gri', '5d646a', .5, .12), ('alev', 'd07a30', .9, 0.)): hh, ww, b, a = ag(ad); g1, g2 = rg(b, a, len(ad) * 7), rg(b, a, 70 + len(ad), .05); B.koy(ad, renk(rn) * (.78 + .30 * g1 + .14 * g2)[..., None], g2 * .3, np.clip(ro + .15 * (g1 - .5), .1, 1), 0 * a + me)
    B.yaz('jet', 1.2)
if __name__ == '__main__':
    if '-g' not in sys.argv: boya()
    g = Glb(); m0 = g.malzeme('jet', *(g.doku(AR + f'jet_{k}.jpg') for k in 'dno'), 1., 1.); kok = g.dugum('SavasJeti'); DG = {ad: g.dugum(ad, ata=kok) for ad in ('govde', 'fuzeler')}; g.dugum('pervane', ata=kok); ayr = {ad: g.dugum(ad) for ad in ('Bomba', 'Fuze')}; say = {}; SN = {}; o = np.zeros(3)
    for d in range(3):
        R = isikla({ad: (parca(d, ad), o) for ad in DG})
        for ad in ayr:
            if d < (2 if ad == 'Bomba' else 3): R[ad] = isikla({ad: (parca(d, ad), o)})[ad]
        SN[d] = R
        for ad, q in R.items(): me, u = g.ag(f'{ad}_LOD{d}', [(*q, m0)]); g.dugum(f'{ad}_LOD{d}', me, ata=DG.get(ad, ayr.get(ad))); say.setdefault(ad, []).append(u)
    BOS = dict(EgzozSol=[NX, NY, -6.95], EgzozSag=[-NX, NY, -6.95], **{f'BombaYeri_{i + 1}': list(map(float, t)) for i, t in enumerate(BOMBAY)}, **{f'FuzeYeri_{i + 1}': list(map(float, t)) for i, t in enumerate(FUZEY_)}); [g.dugum(k, t=v, ata=kok) for k, v in BOS.items()]
    X = np.concatenate([SN[0][k][0] for k in DG]); json.dump(dict(ucgen=say, kutu=kt(X), bkutu=kt(SN[0]['Bomba'][0]), bos=BOS), open(AR + 'jet_olcu.json', 'w')); print(say, kt(X), g.yaz(KOK + '/ham/SavasJeti.glb') // 1024, 'KB', flush=True)
    J = lambda d, t=(0, 0, 0): [(SN[d][k], A(t, F8)) for k in DG]; resim('j', [(J(0), (11, 5, 14), (0, 0, .3), 44, None), (J(0), (-9, -7, 11), (0, 0, .3), 44, None), (J(0), (10, 6, -14), (0, .3, -.5), 44, None), (J(0), (4.5, 2.2, 10.5), (.3, .1, 3.5), 44, None), ([(SN[0]['Bomba'], o), (SN[0]['Fuze'], A([.9, 0, 0]))], (1.9, 1.0, 2.3), (.35, 0, 0), 42, None), (J(1, (-6, 0, 0)) + J(2, (6, 0, 0)), (6, 8, 24), (0, 0, 0), 46, None)], 'jet', KOK + '/../g/O_jet.jpg')
