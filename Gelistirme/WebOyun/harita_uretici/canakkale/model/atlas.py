# Kit atlasları: kit_d/n (2048, u boyunca sarmalı ahşap/pas şeritleri + çuval), toprak_d/n (1024, döşenir), kesme_d (1024 RGBA)
from kit import *
from scipy.ndimage import gaussian_filter as gf, gaussian_filter1d as gf1, distance_transform_edt as edt
AR = KOK + '/ara/'; N_ = 2048; rng = np.random.RandomState(12)
# ad: (y0, y1) piksel; hepsi u boyunca döner
SER = {}; _y = 0
for ad, h in [('t0', 152), ('t1', 152), ('t2', 152), ('t3', 152), ('t4', 152), ('k0', 184), ('k1', 184), ('log', 208), ('pas', 136), ('cuval', 384), ('hucre', 112), ('dal', 40), ('demir', 40)]: SER[ad] = (_y, _y + h); _y += h
HUC = dict(uc0=(2, 110), uc1=(114, 222), sac=(226, 334), pirinc=(338, 446), kara=(452, 462), bez=(480, 1080), ip=(1090, 1300), tas=(1310, 2040))  # hücre satırında x aralığı
def vb(ad, a, b): y0, y1 = SER[ad]; return ((y0 + 3) + (y1 - y0 - 6) * a) / N_, ((y0 + 3) + (y1 - y0 - 6) * b) / N_
def cizgi_g(h, w, bu, bv, t, okt=4, p=True):  # u boyunca sarmalı gürültü (bu: u ölçüsü, bv: v ölçüsü; piksel)
    y, x = np.mgrid[0:h, 0:w]; a = x / w * 2 * np.pi; r = w / bu / (2 * np.pi); q = np.stack([np.cos(a) * r, np.sin(a) * r, y / bv], -1).reshape(-1, 3); return gurultu(q, 1., t, okt).reshape(h, w)
if __name__ == '__main__':
    D = np.zeros((N_, N_, 3), 'f4'); NM = np.zeros((N_, N_, 3), 'f4'); NM[..., 2] = 1; Y = lambda ad: slice(*SER[ad])
    ac = lambda f: np.asarray(Image.open(KOK + '/indir/' + f).convert('RGB'), 'f4') / 255
    b9, b9n, wb, wbn = ac('brown_planks_09_d2.jpg'), ac('brown_planks_09_n2.jpg') * 2 - 1, ac('weathered_brown_planks_d2.jpg'), ac('weathered_brown_planks_n2.jpg') * 2 - 1
    def sev(c, hedef, k=1., doy=.75):  # ortalamayı hedefe taşı, kontrastı k ile çarp, doygunluğu kıs
        m = c.reshape(-1, 3).mean(0); g = gri(c)[..., None]; c = g + (c - g) * doy; m = c.reshape(-1, 3).mean(0); return np.clip((c / m - 1) * k + 1, .12, 2.2) * renk(hedef)
    def catlak(h, w, t, n, guc=1.):  # boyuna çatlaklar: koyu ince çizgi + yükseklik
        H = np.zeros((h, w), 'f4'); r = np.random.RandomState(t)
        for _ in range(n):
            y = r.uniform(.12, .88) * h; x0 = r.randint(w); L = int(r.uniform(.12, .5) * w); kal = r.uniform(.8, 2.6); yol = y + np.cumsum(gf1(r.randn(L), 25)) * .9 + np.linspace(0, r.uniform(-6, 6), L)
            for i in range(L):
                e = kal * np.sin(np.pi * i / L) ** .5; a, b = int(yol[i] - e), int(yol[i] + e) + 1
                if a > 1 and b < h - 1: H[a:b, (x0 + i) % w] = np.maximum(H[a:b, (x0 + i) % w], min(1, .45 + e / 3))
        return gf(H, (.6, 1.2), mode=('nearest', 'wrap')) * guc
    def serit(ad, c, n, hed, k=1.15, cat=5, t=1, kenar=10, nm=1.):
        y0, y1 = SER[ad]; h = y1 - y0; c, n = c[:h], n[:h]; c = sev(c, hed, k); g = cizgi_g(h, N_, 260, 60, t); g2 = cizgi_g(h, N_, 40, 7, t + 1); c = c * (.80 + .40 * g)[..., None] * (.93 + .14 * g2)[..., None]; ag = puruz(.42, .72, cizgi_g(h, N_, 420, 90, t + 5) * .7 + cizgi_g(h, N_, 70, 3, t + 6) * .3); c = karis(c, (gri(c) * 1.38)[..., None] * A([1.02, .985, .93]), ag * .62)  # güneşten ağarma
        H = catlak(h, N_, t, cat); c = c * (1 - .78 * H)[..., None]; L_ = gri(c); md = ('nearest', 'wrap'); bant = (gf(L_, (1.6, 14), mode=md) - gf(L_, (11, 70), mode=md)) / np.maximum(gf(L_, 20, mode=md), .05); c = c * (1 + np.clip(bant * .8, -.30, .20))[..., None]; cz = cizgi_g(h, N_, 240, 5.5, t + 9, 3); c = c * (.90 + .20 * puruz(.30, .70, cz))[..., None]  # uzaktan da seçilen boyuna damar
        y = np.minimum(np.arange(h), h - 1 - np.arange(h)); ke = np.clip(1 - y / kenar, 0, 1)[:, None] * (.6 + .8 * cizgi_g(h, N_, 60, 30, t + 2)); c = c * (1 - .45 * ke)[..., None]  # kenar kiri
        yk = -H * 5; gx = np.gradient(yk, axis=1); gy = np.gradient(yk, axis=0); m = n.copy(); m[..., :2] *= nm; m[..., 0] -= gx * .6; m[..., 1] += gy * .6; m[..., 1] += np.where(np.arange(h) < h / 2, 1, -1)[:, None] * np.clip(1 - y / 7, 0, 1)[:, None] * .55; D[Y(ad)] = c; NM[Y(ad)] = birim(m)
    kes = lambda I, a, h: np.concatenate([I, I])[a:a + h]
    serit('t0', kes(wb, 240, 152), kes(wbn, 240, 152), '6f5a45', 1.25, 3, 1); serit('t1', kes(wb, 555, 152), kes(wbn, 555, 152), '77604a', 1.25, 3, 2); serit('t2', kes(b9, 1690, 152), kes(b9n, 1690, 152), '655240', 1.5, 4, 3)
    serit('t3', kes(b9, 200, 152), kes(b9n, 200, 152), '7a6750', 1.45, 5, 4); serit('t4', kes(b9, 770, 152), kes(b9n, 770, 152), '6b5742', 1.5, 5, 5)
    serit('k0', kes(b9, 250, 184), kes(b9n, 250, 184), '66523e', 1.7, 11, 6, 14, 1.2); serit('k1', kes(b9, 1000, 184), kes(b9n, 1000, 184), '5d4b3a', 1.7, 13, 7, 14, 1.2)
    serit('log', kes(b9, 1420, 208), kes(b9n, 1420, 208), '6a5641', 1.7, 16, 8, 1, 1.25)
    for ad, s0 in (('t0', 5), ('t1', 6), ('t2', 7), ('t3', 8), ('t4', 9)):  # çiviler: pas lekeli
        y0, y1 = SER[ad]; r = np.random.RandomState(s0)
        for _ in range(3):
            x = r.randint(60, 1980); y = y0 + (y1 - y0) * r.choice([.26, .74]); yy, xx = np.mgrid[int(y) - 26:int(y) + 40, x - 14:x + 15]; q = np.hypot(yy - y, xx - x); ak = np.exp(-((xx - x) / 4.) ** 2) * np.exp(-np.maximum(yy - y, 0) / 16) * (yy > y); m = (yy > y0 + 4) & (yy < y1 - 4); P_ = D[yy, xx]; P_ = karis(P_, renk('3a2618'), np.clip(ak * .5 + np.exp(-(q / 7) ** 2) * .45, 0, 1) * m); P_ = karis(P_, renk('4a4440'), (q < 3.6) * 1. * m); D[yy, xx] = P_
    # pas: X engel ve demir parçalar
    y0, y1 = SER['pas']; h = y1 - y0; rc, r4, r4n = ac('rust_coarse_01_d.jpg'), ac('rusty_metal_04_d.jpg'), ac('rusty_metal_04_n.jpg') * 2 - 1; a = np.concatenate([rc, rc], 1); g = cizgi_g(h, N_, 90, 40, 21); g2 = cizgi_g(h, N_, 14, 12, 22); g3 = cizgi_g(h, N_, 300, 120, 23)
    c = sev(a[300:300 + h], '72503f', 1.3, .8) * (.75 + .5 * g)[..., None]; c = karis(c, renk('965c3c') * (.8 + .4 * g2)[..., None], puruz(.60, .78, g * .5 + g2 * .5) * .55); c = karis(c, renk('553c30') * (.8 + .4 * g2)[..., None], puruz(.52, .7, g3) * .65); cu = puruz(.66, .74, g2) ; c *= (1 - .35 * cu)[..., None]; y = np.minimum(np.arange(h), h - 1 - np.arange(h)); ke = np.clip(1 - y / 9, 0, 1)[:, None] * g; c = karis(c, renk('ab7a54'), ke * .5); D[Y('pas')] = c
    yk = (g2 * 1.6 + g * 3 - cu * 1.2 + puruz(.5, .56, g3) * 1.2); NM[Y('pas')] = birim(np.stack([-np.gradient(yk, axis=1) * .8, np.gradient(yk, axis=0) * .8, np.ones_like(yk)], -1))
    # çuval: 4 ayrı torba, 512 x 384; s boyu, t enine yay (alt kenar -> üst -> alt kenar)
    hs = ac('hessian_230_d.jpg'); y0, y1 = SER['cuval']; h = y1 - y0
    for k in range(4):
        yy, xx = np.mgrid[0:h, 0:512]; s = (xx + .5) / 512; t = (yy + .5) / h; x = (s - .5) * .62; b = (t - .5) * .60; uc = np.minimum(s, 1 - s); rk = 50 + k * 10; q = lambda *w: np.stack([np.broadcast_to(v, x.shape) for v in w], -1).reshape(-1, 3); gx = lambda b0, *w: gurultu(q(*w), b0, rk + int(b0 * 1000) % 7, 3).reshape(x.shape)
        lek = gx(.16, x, b, 0); kat_u = 1 - np.abs(2 * gx(.045, x * .22 + b * .1, b * 1.0, .3) - 1); kat_o = 1 - np.abs(2 * gx(.07, x * 1.0, b * .35, .7) - 1); ew = np.exp(-uc / .11); H = .010 * gx(.13, x, b, .5) + .013 * ew * kat_u ** 2 * puruz(.0, .05, uc) + .006 * (1 - ew) * kat_o ** 3 + .003 * gx(.03, x, b * .6, 1.2)
        dik = np.exp(-((uc - .045) / .010) ** 2); H += dik * .006 * (.7 + .3 * np.sign(np.sin(b * 260))); H -= np.exp(-((uc - .062) / .007) ** 2) * .004  # uç dikişi
        dok = ornek(hs, x / .40 + k * .3 + H * 2, b / .40 + k * .21 + H * 2); dg = gri(dok); dg /= dg.mean(); H += (dg - 1) * .0006; por = H - gf(H, 9); por2 = H - gf(H, 3)
        c = karis(renk('a78f6c'), renk('bea47f'), lek) * (dg ** 1.15)[..., None]; c = karis(c, renk('9a8567'), puruz(.5, .75, gx(.10, x, b, 2.2)) * .5); c = karis(c, renk('80684d'), puruz(.55, .8, gx(.05, x, b, 3.1)) * .28); c *= (1 + np.clip(por * 70, -.42, .16) + np.clip(por2 * 60, -.2, .1))[..., None]; alt = np.minimum(t, 1 - t); c *= (.68 + .32 * puruz(.0, .22, alt))[..., None]; c = karis(c, renk('8a7050'), puruz(.20, .0, alt) * .5); c *= (1 - .35 * dik * (np.sin(b * 260) > .2))[..., None] * (1 - .28 * puruz(.07, .0, uc))[..., None]
        gxh = np.gradient(gf(H, .8), axis=1) * 512 / .62; gyh = np.gradient(gf(H, .8), axis=0) * h / .60; D[y0:y1, k * 512:k * 512 + 512] = c; NM[y0:y1, k * 512:k * 512 + 512] = birim(np.stack([-gxh, gyh, np.ones_like(gxh)], -1))
    # hücreler
    y0, y1 = SER['hucre']; h = y1 - y0; yy, xx = np.mgrid[0:h, 0:h]; X = (xx - h / 2 + .5) / (h / 2); Yy = (yy - h / 2 + .5) / (h / 2)
    def hucre(ad, c, yk=None):
        a, b = HUC[ad]; w = min(c.shape[1], b - a + 4); D[y0:y1, a - 2:a - 2 + w] = c[:, :w]
        if yk is not None: NM[y0:y1, a - 2:a - 2 + w] = birim(np.stack([-np.gradient(yk, axis=1), np.gradient(yk, axis=0), np.ones_like(yk)], -1))[:, :w]
    for ad, (ox, oy), t in (('uc0', (.35, .5), 40), ('uc1', (.05, -.08), 41)):  # kesik uç: halkalar, ışınsal çatlak
        r = np.hypot(X - ox, Yy - oy); th = np.arctan2(Yy - oy, X - ox); n = cizgi_g(h, h, 20, 20, t); n2 = cizgi_g(h, h, 5, 5, t + 1); hal = .5 + .5 * np.sin((r + n * .12) * 46); ck = sum(np.exp(-((np.angle(np.exp(1j * (th - a0 - .15 * np.sin(r * 5)))) * r) / .018) ** 2) * (r > .08) * (r < L) for a0, L in ((.4, .9), (2.1, .7), (-1.9, 1.0), (3.6, .5))); c = karis(renk('6b543c'), renk('8a6f50'), hal * .7) * (.7 + .5 * n + .2 * n2)[..., None]; c *= (1 - .75 * np.clip(ck, 0, 1))[..., None] * (1 - .35 * puruz(.7, 1.05, np.maximum(np.abs(X), np.abs(Yy)) if ad == 'uc0' else np.hypot(X, Yy)))[..., None]; hucre(ad, c, hal * .5 - ck * 2 + n2)
    n = cizgi_g(h, h, 26, 26, 44); n2 = cizgi_g(h, h, 6, 6, 45); hucre('sac', renk('4a3a30') * (.6 + .7 * n)[..., None] + (renk('70462c') * .5) * puruz(.5, .7, n2)[..., None] * .5, n2 * 1.5); hucre('pirinc', karis(renk('5a4a34'), renk('7d6238'), n) * (.7 + .5 * n2)[..., None], n2 * .6); D[y0:y1, 448:470] = renk('080706')
    w = 604; g = np.stack([cizgi_g(h, 1024, b, b2, t)[:, :w] for b, b2, t in ((140, 30, 61), (26, 14, 62), (300, 60, 63))]); ince = np.tile(gri(hs[200:200 + h, :302]), (1, 2)); ince /= ince.mean(); c = karis(renk('8d7c5e'), renk('6f5f47'), g[0]) * (.80 + .36 * g[2])[..., None] * (ince ** .10)[..., None]; c = karis(c, renk('574633'), puruz(.55, .75, g[1] * .4 + g[0] * .6) * .45); ky = np.minimum(np.arange(h), h - 1 - np.arange(h)); c *= (1 - .35 * np.exp(-((ky - 5) / 2.) ** 2))[:, None, None]; hucre('bez', c, g[0] * 5 + g[1] * 1.2 + np.exp(-((ky - 7) / 3.) ** 2)[:, None] * 1.5)
    yy, xx = np.mgrid[0:h, 0:214]; bur = np.sin((xx * .35 + yy * .7)); hucre('ip', karis(renk('6d5638'), renk('9b8058'), .5 + .5 * bur) * (.8 + .4 * cizgi_g(h, 1024, 12, 6, 66)[:, :214])[..., None], bur * 1.2)
    # taş hücresi (kule kaidesi taşı, küçük kayalar)
    tx = ac('rock_boulder_dry_d.jpg')[300:300 + h, :734]; tn = ac('rock_boulder_dry_n.jpg')[300:300 + h, :734] * 2 - 1; a, b = HUC['tas']; D[y0:y1, a - 2:a + 732] = sev(tx, '9a876c', 1.2, 1.1); NM[y0:y1, a - 2:a + 732] = birim(tn * A([1.3, 1.3, 1]))
    y0, y1 = SER['dal']; h = 40; g = cizgi_g(h, N_, 60, 7, 71); g2 = cizgi_g(h, N_, 9, 5, 72); ag_ = np.sin(np.linspace(0, np.pi, h))[:, None]; D[Y('dal')] = karis(renk('57432f'), renk('8d7253'), g) * (.75 + .5 * g2)[..., None] * (.55 + .55 * ag_)[..., None]; yk = g * 4 + g2; NM[Y('dal')] = birim(np.stack([-np.gradient(yk, axis=1), np.gradient(yk, axis=0), np.ones_like(yk)], -1))
    g = cizgi_g(h, N_, 50, 20, 73); g2 = cizgi_g(h, N_, 8, 8, 74); D[Y('demir')] = karis(renk('38322d'), renk('5b4636'), puruz(.4, .7, g)) * (.75 + .5 * g2)[..., None]; NM[Y('demir')] = birim(np.stack([-np.gradient(g2, axis=1) * 1.5, np.gradient(g2, axis=0) * 1.5, np.ones_like(g2)], -1))
    Image.fromarray((np.clip(D, 0, 1) * 255 + .5).astype('u1')).save(AR + 'kit_d.png'); n = Image.fromarray(((birim(NM) * .5 + .5) * 255 + .5).astype('u1')); n.save(AR + 'kit_n.png'); print('kit atlası')
    # ---------------------------------------------------------------- toprak (döşenir, 2 m): kızıl kahve toprak + krem kireçtaşı katmanı
    n = 1024; rm, rmn, mc, mcn, es = ac('red_mud_stones_d.jpg'), ac('red_mud_stones_n.jpg') * 2 - 1, ac('rock_boulder_dry_d.jpg'), ac('rock_boulder_dry_n.jpg') * 2 - 1, ac('brown_mud_dry_d.jpg'); esn = ac('brown_mud_dry_n.jpg') * 2 - 1
    yy, xx = np.mgrid[0:n, 0:n] / n; hal = lambda bx, by, t, o=4: gurultu(np.stack([np.cos(xx * 2 * np.pi) / bx, np.sin(xx * 2 * np.pi) / bx, np.cos(yy * 2 * np.pi) / by], -1).reshape(-1, 3) + np.c_[np.zeros(n * n), np.zeros(n * n), (np.sin(yy * 2 * np.pi) * 5).ravel() * 1.7] * 0 + (np.sin(yy * 2 * np.pi) / by).ravel()[:, None] * A([.31, .47, .0]), 1., t, o).reshape(n, n)
    a1, a2, a3 = hal(.9, .5, 81), hal(.25, .20, 82), hal(.06, .06, 83); z5 = lambda f: np.asarray(Image.open(KOK + '/../zemin/cikti/z52_' + f + '.webp').convert('RGB').resize((n, n), Image.LANCZOS), 'f4') / 255; zt, zo, zk = z5('toprak'), z5('okra'), z5('kirec'); top = karis(karis(zt, zo, puruz(.40, .62, a2 * .5 + a1 * .5)), sev(rm, '75503a', 1.1, .7), puruz(.60, .74, a2 * .55 + a1 * .45) * .75) * (.78 + .44 * a1)[..., None] * (.88 + .24 * a3)[..., None]
    kat = lambda m, w: puruz(w, w * .35, np.abs((yy - m - (a1 - .5) * .16 + .5) % 1 - .5) + (a2 - .5) * .10 + (a3 - .5) * .05); K1 = kat(.27, .085); ky = karis(zk, sev(mc, 'a99a84', 1.25, .5), .5) * (.80 + .35 * a3)[..., None]; c = karis(top, ky, K1); kn = K1 * 6 + a3 * 2.4 + a2 * 7 + a1 * 6; ed = np.abs(np.gradient(gf(K1, 1.5, mode='wrap'), axis=0)); c *= (1 - np.clip(ed * 7, 0, .45))[..., None]; k2 = kn - gf(kn, 14, mode='wrap'); c *= (1 + np.clip(k2 * .12, -.35, .18))[..., None]
    g = lambda z: (np.roll(z, -1, 1) - np.roll(z, 1, 1)) / 2; g_ = lambda z: (np.roll(z, -1, 0) - np.roll(z, 1, 0)) / 2; kn = gf(kn, .8, mode='wrap'); nn = karis(karis(rmn, esn, puruz(.35, .65, a2)), mcn * A([1.3, 1.3, 1]), K1); nn = birim(np.stack([nn[..., 0] - g(kn) * .75, nn[..., 1] + g_(kn) * .75, nn[..., 2]], -1))
    Image.fromarray((np.clip(c, 0, 1) * 255).astype('u1')).save(AR + 'toprak_d.png'); Image.fromarray(((nn * .5 + .5) * 255).astype('u1')).save(AR + 'toprak_n.png'); print('toprak')
