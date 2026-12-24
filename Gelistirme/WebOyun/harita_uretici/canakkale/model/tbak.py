import sys
from tankag import *; from ciz import *
def sahne(d, boya=(.42,.41,.30)):
    T = tank(d); L = []; I = np.eye(3); L += hazir(T['govde'], boya); L += hazir(T['yan'], boya) + hazir(T['yan'], boya, ayna=True); L += hazir(T['kule'], boya, (I, A([0, YT, ZT]))); L += hazir(T['namlu'], boya, (I, A([0, YT, ZT]) + PN))
    for ay in (0, 1):
        s = -1 if ay else 1
        for k, c in (('on', CEMBER[0]), ('arka', CEMBER[3])): L += hazir(T[k], boya, (I, A([s * PX, c[1], c[0]])), ay)
        if d < 2:
            for z in YOLTEKER: L += hazir(T['yolteker'], (.3, .28, .25), (I, A([s * PX, .245, z])), ay)
        if d == 0:
            b = bakla()
            for i in range(BAKLA):
                q = (i + .5) / BAKLA * len(YOL); p = YOL[int(q) % len(YOL)]; p2 = YOL[int(q + 12) % len(YOL)]; t = birim(p2 - p); f = A([0, t[1], t[0]]); u = A([0, -t[0], t[1]]) * 1.; u = A([0, -f[2], f[1]]); u = -u if (u @ A([0, p[1] - .58, p[0]])) < 0 else u; L += hazir(b, (.36, .30, .25), (np.stack([np.cross(u, f), u, f], 1), A([s * PX, p[1], p[0]])))
    return L
if __name__ == '__main__':
    d = int(sys.argv[1]); L = sahne(d); print('üçgen', sum(len(q[0]) // 3 for q in L)); a = ciz(L, (3.0, 1.75, 6.2), (0, 1.0, .1), 960, 620, 34, gunes=(-.5, .6, .62)); b = ciz(L, (6.5, 2.0, 1.2), (0, 1.0, -.1), 960, 620, 34, gunes=(.55, .6, .5)); c = ciz(L, (-3.6, 3.6, -5.6), (0, 1.0, -.2), 960, 620, 34, gunes=(-.55, .6, -.5)); e = ciz(L, (0, 1.4, 7.6), (0, 1.1, 0), 960, 620, 26, gunes=(-.5, .6, .62)); im = Image.new('RGB', (1920, 1240)); [im.paste(q, (i % 2 * 960, i // 2 * 620)) for i, q in enumerate((a, b, c, e))]; im.save(f'{KOK}/../g/O_tank_ham{d}.jpg', quality=88)
