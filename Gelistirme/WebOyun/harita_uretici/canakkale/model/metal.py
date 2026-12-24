# döşenir boyalı/aşınmış çelik (512², 1 m): boya + çizik + pas + kir; renk köşe tonuyla verilir (nötr açık zeytin-gri taban)
from atlas import *
if __name__ == '__main__':
    n = 512; AR_ = KOK + '/ara/'; ac = lambda f: np.asarray(Image.open(KOK + '/indir/' + f).convert('RGB').resize((n, n), Image.LANCZOS), 'f4') / 255
    yy, xx = np.mgrid[0:n, 0:n] / n; hal = lambda b, t, o=4: gurultu(np.stack([np.cos(xx * 2 * np.pi), np.sin(xx * 2 * np.pi), np.cos(yy * 2 * np.pi), ], -1).reshape(-1, 3) / b + (np.sin(yy * 2 * np.pi) / b).ravel()[:, None] * A([.31, .47, .23]), 1., t, o).reshape(n, n)
    g, r = ac('green_metal_rust_d.jpg'), ac('rusty_metal_02_d.jpg'); gg = gri(g); a, b, c_ = hal(.8, 1), hal(.22, 2), hal(.06, 3); boya = renk('66624f') * (gg / gg.mean())[..., None] ** .5 * (.82 + .30 * a + .12 * b)[..., None]
    pas = r / r.reshape(-1, 3).mean(0) * renk('5f3e2c'); m = puruz(.56, .68, b * .6 + a * .25 + c_ * .15); d = karis(boya, renk('4a4238'), puruz(.5, .75, a * .5 + c_ * .5) * .35); d = karis(d, pas, m * .85); kn = np.abs(gf(m, 1, mode='wrap') - gf(m, 3, mode='wrap')); d = d * (1 - np.clip(kn * 1.2, 0, .35))[..., None]
    h = -m * 1.6 + c_ * 1.2 + (gg - .5) * 1.; h = gf(h, .7, mode='wrap'); nn = birim(np.stack([-(np.roll(h, -1, 1) - np.roll(h, 1, 1)) * .8, (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * .8, np.ones_like(h)], -1))
    Image.fromarray((np.clip(d, 0, 1) * 255).astype('u1')).save(AR_ + 'metal_d.png'); Image.fromarray(((nn * .5 + .5) * 255).astype('u1')).save(AR_ + 'metal_n.png'); print('metal')
