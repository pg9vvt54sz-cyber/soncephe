# yanık tank atlası (1024²): SiperTanki atlasının aynı uv'si; pas + is + kül + kalan boya
import pickle
from kit import *
AR = KOK + '/ara/'; BOYA, CELIK, LASTIK, AHSAP, CAM, PAS, BRANDA, KARA = range(8)
if __name__ == '__main__':
    n = 1024; Z = pickle.load(open(AR + 'tank_uv.pkl', 'rb'))['PAR']; td = np.asarray(Image.open(AR + 'tank_d.png').convert('RGB').resize((n, n), Image.LANCZOS), 'f4') / 255
    PP = np.zeros((n, n, 3)); NN = np.zeros((n, n, 3)); dolu = np.zeros((n, n), bool); MM = np.zeros((n, n), int); off = dict(govde=(0, 0, 0), yan=(0, 0, 0), kule=(0, 1.42, .12), namlu=(0, 1.765, .92), on=(1.015, .60, 1.98), arka=(1.015, .56, -2.), yolteker=(1.015, .245, 0))
    for q in Z:
        t, b = tara(q['U'], n, n); m = t >= 0; k = q['F'][t[m]]; w = b[m][:, :, None]; PP[m] = (q['P'][k] * w).sum(1) + A(off[q['ad']]); NN[m] = birim((q['N'][t[m]] * w).sum(1)); MM[m] = q['M'][t[m]]; dolu |= m
    p, nn = PP[dolu], NN[dolu]; G = lambda b, t, o=4: gurultu(p, b, t, o); d0 = td[dolu]; l = gri(d0); l = l / np.median(l)
    from scipy.ndimage import gaussian_filter as gf
    lg = gri(td); ay = (lg / np.maximum(gf(lg, 6), .03))[dolu]; ay = np.clip(ay, .55, 1.6)  # perçin/dikiş ayrıntısı
    r1 = uclu(foto('rust_coarse_01_d.jpg'), p, nn, .9); r2 = uclu(foto('rusty_metal_02_d.jpg'), p, nn, 1.1); r1 = r1 / r1.mean(0); r2 = r2 / r2.mean(0); r1 = karis(r1, gri(r1)[:, None] * np.ones(3), .45); r2 = karis(r2, gri(r2)[:, None] * np.ones(3), .45)
    a, b_, c, e = G(1.1, 51), G(.32, 52), G(.09, 53), G(.028, 54); yuk = p[:, 1]
    pas = karis(r1 * renk('6a4834'), r2 * renk('4c362a'), puruz(.35, .65, b_)); pas = karis(pas, r1 * renk('80593f'), puruz(.55, .75, c * .6 + a * .4) * .7)
    is_ = karis(renk('1d1a18')[None], renk('2e2824')[None], e) * (.75 + .5 * c)[:, None]; kul = renk('8d857b')[None] * (.75 + .5 * e)[:, None]
    d = pas; sis = puruz(.40, .60, a * .55 + b_ * .35 + c * .10 + .10 * (yuk - 1.)); d = karis(d, is_, sis * .88)
    kl = puruz(.60, .72, G(.5, 55) * .6 + c * .4) * np.clip(.35 + nn[:, 1], 0, 1); d = karis(d, kul, kl * .55)
    boya = d0 * .62 + .03; bm = puruz(.60, .70, G(.7, 56) * .7 + c * .3) * puruz(1.25, .55, yuk); d = karis(d, boya, bm * .75)
    ak = np.clip(1 - np.abs(nn[:, 1]), 0, 1); u = np.where(np.abs(nn[:, 0]) > .6, p[:, 2], p[:, 0]); cz = gurultu(np.c_[u, yuk * .08, u * 0], .045, 57, 3); d = d * (1 - .38 * puruz(.55, .75, cz) * ak)[:, None]  # aşağı akan is
    d = d * (ay ** 1.1)[:, None]; kr = uclu(foto('brown_mud_dry_d.jpg'), p, nn, 1.2); kr = kr / kr.mean(0) * renk('7d6547'); d = karis(d, kr, puruz(.62, .12, yuk + .3 * (b_ - .5)) * .62)
    M = MM[dolu]; d[M == KARA] = d[M == KARA] * .25; d[M == CAM] *= .5
    T = np.zeros((n, n, 3)); T[dolu] = np.clip(d * 1.28, .02, 1); T = genislet(T, dolu); Image.fromarray((np.clip(T, 0, 1) * 255).astype('u1')).save(AR + 'enkaz_d.png')
    no = np.asarray(Image.open(AR + 'tank_n.png').convert('RGB').resize((n, n), Image.LANCZOS), 'f4') / 255 * 2 - 1; h = np.zeros((n, n)); h[dolu] = c * .6 + e * .9; h = genislet(h[..., None], dolu)[..., 0]; h = gf(h, .6); no[..., 0] -= (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * 1.1; no[..., 1] += (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * 1.1; no = birim(no); Image.fromarray(((no * .5 + .5) * 255).astype('u1')).save(AR + 'enkaz_n.png'); print('enkaz dokusu', dolu.mean())
