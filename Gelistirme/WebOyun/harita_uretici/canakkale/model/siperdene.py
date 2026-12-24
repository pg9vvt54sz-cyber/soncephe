# 20 m zikzak siper örneği: parçaları birleştirme kuralları burada denenir (kit.json'daki kurallar bunun aynısı)
from kit1 import *; from ciz import *
YOLP = [(-11., 1.0), (-4.0, -1.6), (.5, 2.2), (6.5, -.6), (11.5, 1.8)]; IC = 1.5
def yan(Y, o):  # mitre'li paralel çizgi
    Y = A(Y, F8); d = birim(np.diff(Y, axis=0)); n = np.c_[-d[:, 1], d[:, 0]]; r = [Y[0] + n[0] * o]
    for i in range(1, len(Y) - 1): m = birim(n[i - 1] + n[i]); r.append(Y[i] + m * o / (m @ n[i]))
    return A(r + [Y[-1] + n[-1] * o])
def kur(tur, dg=lambda p: 0, h0=-H, ozel={}):
    L = []; z = np.random.RandomState(3); kes = []
    for s in (1, -1):
        W = yan(YOLP, s * IC / 2)
        for i in range(len(W) - 1):
            a, b = W[i], W[i + 1]; u = birim(b - a); nn = A([-u[1], u[0]]) * -s; Le = np.linalg.norm(b - a); n = max(1, round(Le / 2)); q = Le / n / 2; zz = A([nn[0], 0, nn[1]]); xx = np.cross((0, 1., 0), zz); R = np.stack([xx * q, A([0, 1., 0]), zz], 1)
            for k in range(n):
                c = a + (b - a) * (k + .5) / n; ad = tur[z.randint(len(tur))]; d = dg(c); ad = ozel.get((s, i, k), ad); L += yerles2(pis(ad, d), (c[0], h0, c[1]), R); L += yerles2(pis(('KumTorba_A', 'KumTorba_B', 'KumTorba_A', 'KumTorba_C')[z.randint(4)], d), (c[0], 0, c[1]), R) + yerles2(pis('Parapet', d), (c[0], 0, c[1]), R)
            if i:  # köşe
                p = W[i]; u0 = birim(W[i] - W[i - 1]); n0 = A([-u0[1], u0[0]]) * -s; m = birim(n0 + nn); zz = A([m[0], 0, m[1]]); R = np.stack([np.cross((0, 1., 0), zz), A([0, 1., 0]), zz], 1); L += yerles2(pis('SiperKose', dg(p)), (p[0], h0, p[1]), R); L += yerles2(pis('KumTorba_Kose', dg(p)), (p[0], 0, p[1]), R) + yerles2(pis('Parapet_Kose', dg(p)), (p[0], 0, p[1]), R)
        kes.append(W)
    # zemin
    g = Yap(1)
    for s, W in zip((1, -1), kes):
        O = yan(YOLP, s * (IC / 2 + 9))
        for i in range(len(W) - 1):
            P = [(W[i][0], 0, W[i][1]), (W[i + 1][0], 0, W[i + 1][1]), (O[i + 1][0], 0, O[i + 1][1]), (O[i][0], 0, O[i][1])]; f = [[0, 1, 2], [0, 2, 3]]; f = f if s < 0 else [[0, 2, 1], [0, 3, 2]]; g.ek(P, f, A([(p[0] / 2, p[2] / 2) for p in P])[A(f)], m=9, r=(1.0, 1.0, 1.), k=1)
    a, b = yan(YOLP, IC / 2 + .08), yan(YOLP, -IC / 2 - .08)
    for i in range(len(a) - 1): P = [(a[i][0], h0, a[i][1]), (a[i + 1][0], h0, a[i + 1][1]), (b[i + 1][0], h0, b[i + 1][1]), (b[i][0], h0, b[i][1])]; f = [[0, 1, 2], [0, 2, 3]]; g.ek(P, f, A([(p[0] / 2, p[2] / 2) for p in P])[A(f)], m=9, r=.8, k=1)
    L += yerles2(pisir(g, zemin=None, n=4), (0, 0, 0), np.eye(3)); return L
dokular()[9] = dict(renk=(lambda f: (f * .45 + gri(f)[..., None] * .55 * A([1.16, .97, .78])) * 1.12)(foto('brown_mud_dry_d.jpg')), normal=None)
def yerles2(B, t, R): Ri = np.linalg.inv(R).T; return [(p @ R.T + A(t), birim(n @ Ri.T), u, c, dokular()[m]) for p, n, u, c, m in bol(B)]
if __name__ == '__main__':
    import sys
    L = kur(['SiperDuvar_Tahta', 'SiperDuvar_Tahta2', 'SiperDuvar_Orgu', 'SiperDuvar_Tahta']); dd = birim(A(YOLP[3]) - YOLP[2]); L += yerles2(pis('SiperKopru'), (3.5, .14, .8), donY(np.arctan2(-dd[1], dd[0]))); dd = birim(A(YOLP[2]) - YOLP[1]); L += yerles2(pis('TahtaYol'), (-1.75, -1.7, .3), donY(np.arctan2(dd[0], dd[1]))) + yerles2(pis('TahtaYol'), (-1.75 + 2 * dd[0], -1.7, .3 + 2 * dd[1]), donY(np.arctan2(dd[0], dd[1]))); print(sum(len(q[0]) // 3 for q in L))
    G = (-.75, .42, .5); a = ciz(L, (-7.6, 1.9, 6.0), (1.0, -.4, .2), 1000, 600, 46, gunes=G, zemin=None); b = ciz(L, (-3.2, -.1, -1.0), (1.2, -.45, 2.6), 1000, 600, 62, gunes=G, zemin=None); c = ciz(L, (-2, 6.5, 9.5), (1, -.6, 0), 1000, 600, 50, gunes=G, zemin=None); e = ciz(L, (-1.2, .1, 1.6), (.2, -.5, -.6), 1000, 600, 60, gunes=(.3, .5, -.7), zemin=None); im = Image.new('RGB', (2000, 1200)); [im.paste(q, (i % 2 * 1000, i // 2 * 600)) for i, q in enumerate((a, b, c, e))]; im.save(f'{KOK}/../g/O_siper_ham.jpg', quality=88)
