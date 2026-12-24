# TankEnkaz_A/B/C: SiperTanki geometrisi kesilip bükülerek
import re
from tankag import *; import tankag
_k = open(KOK + '/kod/tankglb.py').read(); exec(_k[:_k.index('SON = []')])
ct = Z[0]['U'][Z[0]['yamami']].reshape(-1, 2).mean(0); TEKY = palet_yer
bir = lambda *L: [np.concatenate(p) for p in zip(*[q for q in L if len(q[0])])]
def hz(X, t=(0, 0, 0)): return [X[0] + A(t, F8), X[1].copy(), X[2].copy(), np.ones((len(X[0]), 3))]  # P N U C
def tas(X, R, t=(0, 0, 0)): return [X[0] @ R.T + A(t, F8), X[1] @ R.T, X[2], X[3]]
def don(R, c, t=(0, 0, 0)): c = A(c, F8); return lambda X: [(X[0] - c) @ R.T + c + A(t, F8), X[1] @ R.T, X[2], X[3]]
def yuzn(P): f = P.reshape(-1, 3, 3); return birim(np.cross(f[:, 1] - f[:, 0], f[:, 2] - f[:, 0]))
def oyna(X, fn):  # köşe oynat, normali yüz dönüşüyle düzelt
    a = np.repeat(yuzn(X[0]), 3, 0); P = fn(X[0]); b = np.repeat(yuzn(P), 3, 0); return [P, birim(X[1] + b - a), X[2], X[3]]
def ince(X, c, r, h, tur=6, n_=np.array([0., 1, 0]), dr=9.):  # c çevresinde r içinde kenarları h'ye böler (kenar ölçütü ortak: çatlak yok)
    P, N, U, C = [q.reshape(-1, 3, q.shape[-1]) for q in X]; c = A(c, F8)
    for _ in range(tur):
        E = [(0, 1), (1, 2), (2, 0)]; f = np.stack([(np.linalg.norm(P[:, a] - P[:, b], axis=1) > h) & (np.linalg.norm((P[:, a] + P[:, b]) / 2 - c, axis=1) < r + np.linalg.norm(P[:, a] - P[:, b], axis=1) * .5) & (np.abs(((P[:, a] + P[:, b]) / 2 - c) @ n_) < dr + np.abs((P[:, a] - P[:, b]) @ n_) * .5) for a, b in E], 1)
        if not f.any(): break
        out = [[], [], [], []]
        for k in range(8):
            s = np.flatnonzero(f @ A([1, 2, 4]) == k)
            if not len(s): continue
            b0, b1, b2 = k & 1, k >> 1 & 1, k >> 2 & 1; S_ = {0: [(0, 1, 2)], 1: [(0, 3, 2), (3, 1, 2)], 2: [(0, 1, 4), (0, 4, 2)], 4: [(0, 1, 5), (1, 2, 5)], 3: [(3, 1, 4), (0, 3, 2), (3, 4, 2)], 6: [(4, 2, 5), (0, 1, 4), (0, 4, 5)], 5: [(0, 3, 5), (3, 1, 2), (3, 2, 5)], 7: [(0, 3, 5), (3, 1, 4), (5, 4, 2), (3, 4, 5)]}[k]
            for i, Q in enumerate((P, N, U, C)): q = Q[s]; t = np.concatenate([q, (q[:, [0, 1, 2]] + q[:, [1, 2, 0]]) / 2], 1); out[i] += [t[:, list(w)] for w in S_]
        P, N, U, C = [np.concatenate(o) for o in out]
    return [q.reshape(-1, q.shape[-1]) for q in (P, birim(N), U, C)]
def delik(X, c, n, r, h=.07, tohum=0, disa=.16, derin=.5, kal=.014, dis=9, piy=1., kenar=True):  # n: dışarı yön. Düzensiz delik aç, kenarı yırt/bük, kalınlık ver
    c = A(c, F8); R = eksen(n, (0, 1, 0) if abs(n[1]) < .9 else (0, 0, 1)); X = ince(X, c, r * 1.45, h, n_=R[:, 2], dr=derin); rs = np.random.RandomState(tohum); fa = rs.rand(8) * 6.283
    def olc(P): q = (P - c) @ R; a = np.arctan2(q[:, 1], q[:, 0]); w = 1 + .16 * np.sin(2 * a + fa[0]) + .13 * np.sin(5 * a + fa[1]) + .10 * np.sin(dis * a + fa[2]) + .05 * np.sin(17 * a + fa[3]); return np.hypot(q[:, 0], q[:, 1]) / (r * w), q[:, 2], a
    me = X[0].reshape(-1, 3, 3).mean(1); f, z, _ = olc(me); at = (f < 1) & (np.abs(z) < derin); kl = ~at; T = X[0].reshape(-1, 3, 3)
    if kenar:  # delik kıyısındaki kenarlar
        key = np.round(T * 2e3).astype(np.int64); hh = key @ A([73856093, 19349663, 83492791], np.int64) if 0 else (key[..., 0] * 73856093 ^ key[..., 1] * 19349663 ^ key[..., 2] * 83492791); E = {}
        for i in np.flatnonzero(at): 
            for a, b in ((0, 1), (1, 2), (2, 0)): E[(hh[i, a], hh[i, b])] = 1
        yk = [(i, a, b) for i in np.flatnonzero(kl & (olc(me)[0] < 2.2)) for a, b in ((0, 1), (1, 2), (2, 0)) if (hh[i, b], hh[i, a]) in E]
    def buk(P): f, z, a = olc(P); w = np.clip((1.75 - f) / .75, 0, 1) ** 2 * (np.abs(z) < derin); g = .25 + .75 * np.sin(3 * a + fa[4]) * np.sin(dis * a * .5 + fa[5]); return P + (R[:, 2] * disa * piy)[None] * (w * g)[:, None] + (gurultu(P, .16, tohum + 5, 2)[:, None] - .5) * w[:, None] * .05
    Y = [q.reshape(-1, 3, q.shape[-1])[kl].reshape(-1, q.shape[-1]) for q in X]; is_ = puruz(1.0, 2.6, olc(Y[0])[0]); yakin = np.abs(olc(Y[0])[1]) < derin * 1.3; Y[3] = Y[3] * np.where(yakin, .34 + .66 * is_, 1.)[:, None]; Y = oyna(Y, buk)
    if kenar and yk:
        P, N, U, C = [], [], [], []
        for i, a, b in yk: p, q = buk(T[i, [a, b]]); m = yuzn(T[i])[0]; p2, q2 = p - m * kal, q - m * kal; P += [p, q2, q, p, p2, q2]; w = birim(np.cross(q - p, m)); w = w if w @ (c - p) > 0 else -w; N += [w] * 6; U += [ct] * 6; C += [A([1., .86, .74]) * .95] * 6
        P = A(P); f = yuzn(P); N = A(N); ters = (f * N[::3]).sum(1) < 0; P = P.reshape(-1, 3, 3); P[ters] = P[ters][:, ::-1]; Y = bir(Y, [P.reshape(-1, 3), N, A(U), A(C)])
        P2, N2, U2, C2 = [q.reshape(-1, 3, q.shape[-1]) for q in Y]  # kıvrılan sacın arka yüzü
        s = olc(P2.mean(1))[0] < 1.55; s &= np.abs(olc(P2.mean(1))[1]) < derin; Y = bir(Y, [(P2[s] - N2[s] * .012)[:, ::-1].reshape(-1, 3), -N2[s][:, ::-1].reshape(-1, 3), U2[s][:, ::-1].reshape(-1, 2), C2[s][:, ::-1].reshape(-1, 3) * .55])
    return Y
def sil(X, fn): m = fn(X[0].reshape(-1, 3, 3).mean(1)); return [q.reshape(-1, 3, q.shape[-1])[~m].reshape(-1, q.shape[-1]) for q in X]
def al(X, fn): return sil(X, lambda p: ~fn(p))
def ag2(P, F, ton=.12, k=20, uv=None): P, F = A(P, F8), A(F); T = P[F]; N = np.repeat(birim(np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0])), 3, 0); return [T.reshape(-1, 3), N, np.repeat(ct[None], len(N), 0) if uv is None else uv, np.ones((len(N), 3)) * A(ton)]
def icbos(d):  # gövde içi: içe bakan kararmış yüzler
    pr = [(.47, 1.95), (.95, 2.18), (1.385, 1.08), (1.33, -.95), (1.30, -2.16), (.92, -2.35), (.47, -2.05)]; P = [(x, y, z) for x in (.775, -.775) for y, z in pr]; m = len(pr); F = []
    for i in range(m): j = (i + 1) % m; F += [[i, j, j + m], [i, j + m, i + m]]
    F += [[0, i + 1, i] for i in range(1, m - 1)] + [[m, m + i, m + i + 1] for i in range(1, m - 1)]; L = [ag2(P, F, .42)]
    for s in (1, -1): x0, x1 = .775, 1.165; q = [(s * x0, 1.175, 1.35), (s * x1, 1.175, 1.0), (s * x1, 1.175, -2.18), (s * x0, 1.175, -2.18), (s * x0, 1.385, 1.05), (s * x1, 1.385, 1.0), (s * x1, 1.34, -2.18), (s * x0, 1.34, -2.18)]; f = [[0, 1, 2], [0, 2, 3], [1, 5, 6], [1, 6, 2], [4, 7, 6], [4, 6, 5], [0, 4, 5], [0, 5, 1], [3, 2, 6], [3, 6, 7]]; L.append(ag2(q, f if s < 0 else [w[::-1] for w in f], .42))
    X = bir(*L); T = X[0].reshape(-1, 3, 3); o = A([0, .9, -.1]); # hepsi içe baksın
    fn = yuzn(X[0]); ters = ((o * A([0, 1, 0]) + T.mean(1) * A([1, 0, 1]) * 0 + A([0, 0, 0]) - T.mean(1)) * fn).sum(1) < 0
    for i, q in enumerate(X): w = q.reshape(-1, 3, q.shape[-1]); w[ters] = w[ters][:, ::-1] * (-1 if i == 1 else 1); X[i] = w.reshape(-1, q.shape[-1])
    if d == 0:  # iç parçalar: motor bloğu, dişli kutusu, koltuk iskeleti, borular
        g = Ag(); g.kutu((0, .78, -1.45), (.62, .52, .95), pah=.02); g.kutu((.0, 1.08, -1.45), (.34, .14, .84), pah=.02); [g.kutu((.40, .95, -1.75 + i * .2), (.10, .10, .10), pah=.01) for i in range(4)]; g.kutu((-.1, .66, 1.25), (.7, .36, .5), pah=.02); g.boru([(.3, .55, 1.0), (.28, .85, .7), (.3, 1.15, .55)], .022, 6); g.boru([(-.55, .55, .9), (-.5, .7, .1), (-.62, .8, -.7), (-.5, 1.1, -1.)], .026, 6); g.kutu((-.38, .72, .30), (.40, .05, .40), R=donX(.2) @ donZ(.2), pah=.008); g.kutu((-.38, .95, .10), (.40, .42, .04), R=donX(-.3), pah=.008); g.kutu((.2, .56, .2), (.5, .16, .7), R=donY(.4), pah=.01)
        P, F, _, _, _, K = g.dizi(); N = normaller(P, F, K); X = bir(X, [P[F].reshape(-1, 3), N.reshape(-1, 3), np.repeat(ct[None], len(F) * 3, 0), np.ones((len(F) * 3, 3)) * A([.62, .50, .42])])
    return X
def kuleic(d):  # kule içi (kule uzayı): içe bakan koni + tavan
    n = 20 if d == 0 else 12; a = np.arange(n) * 2 * np.pi / n; P = [(.885 * np.sin(t), .0, .885 * np.cos(t)) for t in a] + [(.73 * np.sin(t), .63, .73 * np.cos(t)) for t in a] + [(0, .65, 0)]; F = []
    for i in range(n): j = (i + 1) % n; F += [[i, j + n, j], [i, i + n, j + n], [i + n, 2 * n, j + n]]
    X = ag2(P, F, .45); b = [(.96 * np.sin(t), -.004, .96 * np.cos(t)) for t in a] + [(.885 * np.sin(t), -.004, .885 * np.cos(t)) for t in a]; F = []
    for i in range(n): j = (i + 1) % n; F += [[i, j + n, j], [i, i + n, j + n]]
    X = bir(X, ag2(b, F, .8)); 
    if (yuzn(X[0])[-1][1]) > 0: X = [q.reshape(-1, 3, q.shape[-1])[:, ::-1].reshape(-1, q.shape[-1]) * (-1 if i == 1 else 1) for i, q in enumerate(X)]
    return X
def halkadelik(d):  # kule yuvası: güvertede temiz daire + bilye yatağı halkası
    n = 28 if d == 0 else 14; a = np.arange(n) * 2 * np.pi / n; r = lambda R, y: [(R * np.sin(t), y, ZT + R * np.cos(t)) for t in a]; P = r(1.02, 1.425) + r(1.0, 1.465) + r(.86, 1.465) + r(.86, 1.30); F = []
    for k in range(3):
        for i in range(n): j = (i + 1) % n; F += [[k * n + i, k * n + j, k * n + n + j], [k * n + i, k * n + n + j, k * n + n + i]]
    return ag2(P, F, .75)
def bukuk(X, z0, z1, ax, ay):  # namluyu z0..z1 arasında kademeli büker (ax aşağı, ay yana)
    def fn(P):
        Q = P.copy(); s = np.clip(P[:, 2] - z0, 0, None); L = z1 - z0; t = np.minimum(s / L, 1); a = t; ys = np.where(s < L, s * s / (2 * L), L / 2 + (s - L)); Q[:, 1] = P[:, 1] - ys * np.tan(ax) - 0; Q[:, 0] = P[:, 0] + ys * np.tan(ay); Q[:, 2] = P[:, 2] - ys * (np.tan(ax) ** 2 + np.tan(ay) ** 2) * .35; ez = np.exp(-((P[:, 2] - (z0 + z1) / 2) / .09) ** 2) * .30; Q[:, 1] -= 0; Q[:, 0] += P[:, 0] * ez * .5; return Q
    return oyna(X, fn)
def burus(X, gc, boy=.5, tohum=3, w=None): return oyna(X, lambda P: P + (np.stack([gurultu(P, boy, tohum + i, 2) for i in range(3)], 1) - .5) * 2 * gc * (1 if w is None else w(P)[:, None]))
def zincir(Y, n0, n1, d, yan=1, taban=None):  # Y: (x,y,z,ust) düzlemsel olmayan yol; bakla dizisi (n0..n1). ust: baklanın dış yönü
    Y = A(Y, F8); s = np.r_[0, np.cumsum(np.linalg.norm(np.diff(Y[:, :3], axis=0), axis=1))]; f = lambda q: A([np.interp(q, s, Y[:, i]) for i in range(6)]); out = []
    if d == 0: g = bakla(); P, F, _, _, _, K = g.dizi(); N = normaller(P, F, K); fn = birim(np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]])); X = P[F]; u, v = bakla_uv(X, fn)
    ad = 1 if d == 0 else (3 if d == 1 else 6)
    for i in range(n0, n1, ad):
        a, b = f((i + .03) * HAT), f((i + ad - .03) * HAT)
        if (i + ad) * HAT > s[-1]: break
        t = birim(b[:3] - a[:3]); c = (a[:3] + b[:3]) / 2; up = birim(a[3:] + b[3:]); up = birim(up - t * (up @ t)); R = np.stack([birim(np.cross(up, t)), up, t], 1)
        if d == 0: out.append([X.reshape(-1, 3) @ R.T + c, N.reshape(-1, 3) @ R.T, np.stack([u, v + ((i % 2) + .5) / 2], 2).reshape(-1, 2), np.ones((len(F) * 3, 3))])
        else:
            h, w = .034, PW / 2; L = np.linalg.norm(b[:3] - a[:3]) / 2 * 1.03; q = A([(-w, h, -L), (w, h, -L), (w, h, L), (-w, h, L), (-w, -.012, -L), (w, -.012, -L), (w, -.012, L), (-w, -.012, L)]); f6 = A([[0, 2, 1], [0, 3, 2], [4, 5, 6], [4, 6, 7], [0, 4, 7], [0, 7, 3], [1, 2, 6], [1, 6, 5]]); vv = ad / 2; UV = A([(.5, 0), (.99, 0), (.99, vv), (.5, vv), (.01, 0), (.49, 0), (.49, vv), (.01, vv)]); T = q[f6].reshape(-1, 3); fn = np.repeat(yuzn(T), 3, 0); uu = UV[f6].reshape(-1, 2).copy(); uu[12:, 0] = np.where(np.isin(f6[4:].ravel(), (0, 1, 2, 3)), .49, .435); out.append([T @ R.T + c, fn @ R.T, uu, np.ones((24, 3))])
    return bir(*out) if out else None
def serpis(d, yer, tohum):  # tek tük kopmuş baklalar + sac parçaları
    rs = np.random.RandomState(tohum); L = []
    for x, z in yer: a = rs.rand() * 6.28; e = rs.uniform(-.12, .12); L.append(zincir([(x, .07, z, e, -1, 0), (x + np.sin(a) * HAT * (3 if d else 1.0) * 1.01, .07, z + np.cos(a) * HAT * (3 if d else 1.) * 1.01, e, -1, 0)], 0, 1, d))
    return [q for q in L if q]
def sacpar(d, yer, tohum):  # yırtık, bükük zırh parçaları (yerde)
    rs = np.random.RandomState(tohum); L = []
    for x, z, b in yer:
        n = 7; a = np.sort(rs.rand(n)) * 6.283; rr = b * rs.uniform(.55, 1., n); P = np.c_[np.sin(a) * rr, rs.uniform(0, .10, n) * b, np.cos(a) * rr * .7]; P = np.r_[P, [[0, .10 * b, 0]]]; F = [[n, i, (i + 1) % n] for i in range(n)]; Q = P - (0, .018, 0); T = np.r_[P, Q]; F = F + [[w[0] + n + 1, w[2] + n + 1, w[1] + n + 1] for w in F] + [w for i in range(n) for w in ([i, i + n + 1, (i + 1) % n + n + 1], [i, (i + 1) % n + n + 1, (i + 1) % n])]; X = ag2(T, F, A([1, .9, .8]) * rs.uniform(.7, .95)); R = donY(rs.rand() * 6) @ donX(rs.uniform(-.25, .25)); L.append(tas(X, R, (x, .03 + .03 * b, z)))
    return L if d < 2 else []
def sis(X, L):  # is lekeleri: (merkez, yarıçap, güç)
    for c, r, g in L: w = np.linalg.norm(X[0] - A(c, F8), axis=1); X[3] = X[3] * (1 - g * puruz(r, r * .25, w))[:, None]
    return X
yk = lambda p, c, r: np.linalg.norm(p - A(c, F8), axis=1) < r
def par(d):
    D, PAL = kur(d); q = {k: hz(v) for k, v in D.items()}; p = {k: hz(v) for k, v in PAL.items()}
    if d == 0: g_ = q['govde']; tk = {}; [tk.update({(k, s): tas(al(q[k], lambda c, s=s: c[:, 0] * s > 0), np.eye(3), YP[k])}) for k in ('teker_on', 'teker_arka') for s in (1, -1)]
    else: tk = {}
    return q, p, tk
def zemine(X, y=.0): return oyna(X, lambda P: np.c_[P[:, 0], np.maximum(P[:, 1], y), P[:, 2]])
def kur_A(d):  # kule yana devrik, namlu bükük; kule yuvası açık, güverte kabarmış
    q, p, tk = par(d); g = q['govde']; h = (.125, .30, 1)[d]
    if d < 2:
        X = ince(g, (0, 1.42, ZT), 1.0, (.15, .34)[d]); m = X[0].reshape(-1, 3, 3).mean(1); kes = (np.hypot(m[:, 0], m[:, 2] - ZT) < .90) & (m[:, 1] > 1.34); X = [w.reshape(-1, 3, w.shape[-1])[~kes].reshape(-1, w.shape[-1]) for w in X]
        g = delik(X, (.62, 1.36, -1.55), (0, 1, 0), .34, h, 11, .22, .22); g = delik(g, (-1.22, .62, .1), (-1, 0, 0), .24, h, 12, -.12, .10); g = bir(g, icbos(d), halkadelik(d))
        g = burus(g, .020, .55, 5, lambda P: puruz(.9, 1.3, P[:, 1])); g = sis(g, [((0, 1.42, ZT), 1.45, .55), ((.62, 1.36, -1.55), .9, .5), ((-.2, 1.2, 1.7), .7, .35)])
    else: g = bir(g, ag2([(.86 * np.sin(t), 1.45, ZT + .86 * np.cos(t)) for t in np.arange(9) * 2 * np.pi / 9], [[0, i, i + 1] for i in range(1, 8)], .08))
    k = q['kule']; k = delik(k, (.80, .36, -.20), (.95, .25, -.2), .16, h * .7, 13, -.10, .30) if d < 2 else k
    if d < 2: k = bir(k, kuleic(d), tas(bukuk(q['namlu'], .40, .75, .42, .30), donX(.16), PN))
    k = sis(k, [((0, .7, -.1), .8, .4), ((.8, .36, -.2), .6, .4)]); pv = A([-.93, 0, 0]); R = donY(.42) @ donZ(.62) @ donX(-.06); k = tas([k[0] - pv, *k[1:]], R, (-1.16, 1.40, ZT + .10)); 
    G = [g, k] + list(tk.values()); pl = [burus(p['palet_sol'], .012, .7, 8), burus(p['palet_sag'], .012, .7, 9)] if d < 2 else list(p.values()); G += sacpar(d, [(1.9, .6, .28), (1.6, -1.5, .20), (-1.9, 1.6, .22), (.5, 3.0, .18)], 5); return bir(*G), bir(*pl)
def kur_B(d):  # sol palet kopup öne serilmiş, sol yan ve ön delik; kule yerinde ama kaymış
    q, p, tk = par(d); g = q['govde']; h = (.125, .30, 1)[d]
    if d < 2:
        g = delik(g, (1.20, 1.16, .42), (1, .30, 0), .46, h, 21, .20, .55); g = delik(g, (.30, .80, 2.22), (0, .1, 1), .16, h * .7, 22, -.10, .25); g = delik(g, (-.35, 1.36, -1.70), (0, 1, 0), .42, h, 23, .26, .22); g = bir(g, icbos(d))
        g = sil(g, lambda c: (c[:, 0] > 1.19) & (c[:, 1] < 1.14) & (c[:, 2] > -.06) & (c[:, 2] < .72)); w = lambda P: puruz(1.10, 1.2, P[:, 0]) * puruz(1.0, .4, P[:, 1]) * puruz(.7, 1.5, P[:, 2]); g = oyna(g, lambda P: P + A([.24, .05, 0]) * (w(P) * (.6 + .8 * gurultu(P, .4, 9, 2)))[:, None]); g = burus(g, .016, .5, 6, lambda P: puruz(.9, 1.2, P[:, 1])); g = sis(g, [((1.2, 1.15, .42), 1.3, .55), ((-.35, 1.4, -1.7), 1.0, .5), ((.3, .8, 2.2), .55, .5)])
    else: g = sis(g, [((1.2, 1.1, .42), 1.2, .8)])
    k = q['kule']; k = delik(k, (.55, .34, .62), (.7, .25, .7), .13, h * .6, 24, -.09, .25) if d < 2 else k; k = k if d == 2 else bir(k, tas(q['namlu'], donX(.24), PN)); k = sis(k, [((.55, .34, .62), .6, .5), ((0, .9, -.1), .55, .5)]); k = tas(k, donZ(-.075) @ donX(.05) @ donY(-.62), (.10, YT + .055, ZT - .04))
    arkadan = [(1.015, .56 + .455 * np.cos(t), -2.0 - .455 * np.sin(t), 0, np.cos(t), -np.sin(t)) for t in np.linspace(np.pi * .97, .12, 14)]; r = .15
    Y = [(2.02, .060, 4.15, 0, 1, 0), (1.80, .060, 4.32, 0, 1, 0), (1.52, .060, 4.18, 0, 1, 0), (1.38, .060, 3.85, 0, 1, 0), (1.30, .060, 3.3, 0, 1, 0), (1.22, .060, 2.6, 0, 1, 0), (1.10, .060, 1.9, 0, 1, 0), (1.02, .03, 1.3, 0, 1, 0), (1.015, .025, -.2, 0, 1, 0), (1.015, .03, -1.45, 0, 1, 0)]; Y = [(a, b + .02, c, e, -1 if i > 6 else -1, f) for i, (a, b, c, e, f0, f) in enumerate(Y)] + [(a, b, c, x, y, z) for a, b, c, x, y, z in arkadan] + [(1.015, 1.03, -1.6, 0, 1, 0), (1.015, 1.0, -1.1, 0, 1, 0), (1.02, .96, -.72, 0, 1, .2), (1.04, .80, -.52, 0, .5, 1), (1.05, .60, -.44, 0, .2, 1)]
    ps = zincir(Y, 0, 200, d); L = [ps] + serpis(d, [(1.9, -.4), (2.2, .8), (1.65, 1.5), (2.05, 2.1)][:4 if d < 2 else 0], 31); L.append(burus(p['palet_sag'], .010, .7, 9) if d < 2 else p['palet_sag'])
    if d == 0: tk[('teker_on', 1)] = don(donZ(.10) @ donY(-.12), (1.0, .60, 1.98), (.05, -.10, .02))(tk[('teker_on', 1)])
    G = [g, k] + list(tk.values()); 
    if d < 2: yt = hz(yer(Q0[d]['yolteker'], A([0, 0, 0]))); G += [tas(yt, donZ(np.pi / 2 - .12) , (2.35, .13, 1.35)), tas(yt, donY(.6) @ donZ(np.pi / 2 + .1), (1.75, .12, -1.35))]
    G += sacpar(d, [(1.95, .25, .30), (2.4, -.6, .18), (-.4, 3.0, .20), (-1.8, -1.9, .22)], 6); return bir(*G), bir(*L)
def kur_C(d):  # yarı gömülü, burnu aşağıda; kule yanında yerde (ters yatmış); motor bölmesi patlamış
    q, p, tk = par(d); g = q['govde']; h = (.125, .30, 1)[d]
    if d < 2:
        X = ince(g, (0, 1.42, ZT), 1.0, (.15, .34)[d]); m = X[0].reshape(-1, 3, 3).mean(1); kes = (np.hypot(m[:, 0], m[:, 2] - ZT) < .90) & (m[:, 1] > 1.34); X = [w.reshape(-1, 3, w.shape[-1])[~kes].reshape(-1, w.shape[-1]) for w in X]
        g = delik(X, (.05, 1.36, -1.60), (0, 1, 0), .56, h, 33, .34, .30); g = delik(g, (1.20, 1.28, -.55), (1, .1, 0), .26, h, 34, .16, .30); g = bir(g, icbos(d), halkadelik(d)); g = burus(g, .028, .55, 7, lambda P: puruz(.8, 1.3, P[:, 1])); g = sis(g, [((0, 1.42, ZT), 1.4, .6), ((.05, 1.36, -1.6), 1.2, .6)])
    else: g = bir(g, ag2([(.86 * np.sin(t), 1.45, ZT + .86 * np.cos(t)) for t in np.arange(9) * 2 * np.pi / 9], [[0, i, i + 1] for i in range(1, 8)], .08))
    G = [g] + list(tk.values()); pl = list(p.values()); pl = [burus(x, .014, .7, 8 + i) for i, x in enumerate(pl)] if d < 2 else pl
    yat = lambda X: tas(tas(X, np.eye(3), (0, -.75, .2)), donY(.10) @ donX(.20) @ donZ(-.15), (0, .22, -.2)); G = [yat(x) for x in G]; pl = [yat(x) for x in pl]
    k = q['kule']; k = delik(k, (-.80, .34, .05), (-.95, .25, 0), .17, h * .7, 35, -.10, .30) if d < 2 else k
    if d < 2: k = bir(k, kuleic(d), tas(bukuk(q['namlu'], .5, .85, .20, -.42), donX(-.10), PN))
    k = sis(k, [((0, .1, 0), 1.0, .5)]); k = tas(k, donY(1.05) @ donZ(1.92) @ donX(.10), (2.80, .60, .55)); G.append(k); G += sacpar(d, [(1.6, -1.6, .30), (-1.7, 1.3, .24), (.9, 2.6, .2), (-1.9, -.8, .18)], 7); G = bir(*G); pl = bir(*pl)
    kes = lambda X: sil(X, lambda c: c[:, 1] < -.30); return kes(G), kes(pl)
Q0 = {d: {ad: don3(G2[dd, ad], False) for (dd, ad) in G2 if dd == d} for d in (0, 1)}
def yigin(ad, d):  # C için gövdeye yığılmış toprak
    if ad != 'C': return None
    n, m = ((26, 5), (14, 3), (9, 2))[d]; P, U, C = [], [], []
    for j in range(m + 1):
        for i in range(n):
            a = i * 2 * np.pi / n; t = j / m; sx, sz = 1.18 + .06 * np.sin(3 * a), 2.42 + .12 * np.sin(2 * a + 1); e = 1 / max(abs(np.sin(a)) ** 6 + abs(np.cos(a)) ** 6, 1e-6) ** (1 / 6); x, z = np.sin(a) * e * sx, np.cos(a) * e * sz; r = 1 + t * (.62 + .16 * np.sin(5 * a + 2)); X = A([x * (1 + t * .85) + 0 * r, 0, z * (1 + t * .42)]); y = (.42 + .16 * np.sin(2 * a + .6) + .10 * np.sin(5 * a)) * (1 - t) ** 1.35 - .10 * t; w = gurultu(A([[X[0], 0, X[2]]]), .5, 77, 3)[0]; P.append(donY(.10) @ X + A([0, y + (w - .5) * .22 * (1 - t * .7), -.1])); 
    P = A(P); F = []
    for j in range(m):
        for i in range(n): k = (i + 1) % n; a, b, c, e = j * n + i, j * n + k, (j + 1) * n + k, (j + 1) * n + i; F += [[a, e, c], [a, c, b]]
    F = A(F); fn = np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]]); F[fn[:, 1] < 0] = F[fn[:, 1] < 0][:, ::-1]; N = normaller(P, F, np.full(len(F), 80.)); return [P[F].reshape(-1, 3), N.reshape(-1, 3), P[F].reshape(-1, 3)[:, [0, 2]] / 2, np.ones((len(F) * 3, 3)) * .92]
def hepsi(ad, d):
    G, L = dict(A=kur_A, B=kur_B, C=kur_C)[ad](d); Y = yigin(ad, d); G[2], L[2] = kis(G[0], G[2], (1024, 1024)), kis(L[0], L[2], (512, 256)); T = [G, L] + ([Y] if Y else []); X = np.concatenate([q[0] for q in T]); isn = Isin(X, np.arange(len(X)).reshape(-1, 3))
    for i, q in enumerate(T): il, te = kaynat(q[0], q[1], np.zeros((len(q[0]), 2))); a = ao(isn, q[0][il], q[1][il], (24, 20, 14)[d], .8, kay=.007, zemin=0. if ad != 'C' else None)[te]; q[3] = np.clip(q[3] * (.26 + .74 * np.clip(a * 1.08, 0, 1))[:, None] * (A([.62, .55, .50]) if i == 1 else 1.), 0, 1)
    return T
if __name__ == '__main__':
    import time; from ciz import *; t0 = time.time(); ac = lambda f: np.asarray(Image.open(AR + f).convert('RGB'), 'f4') / 255; zt = Image.open(KOK + '/../zemin/cikti/z52_toprak.webp').convert('RGB').resize((512, 512), Image.LANCZOS); zt.save(AR + 'yigin_d.png'); DK = [dict(renk=ac('enkaz_d.png'), normal=ac('enkaz_n.png')), dict(renk=ac('palet_d.png'), normal=ac('palet_n.png')), dict(renk=ac('yigin_d.png'))]; im = []; H = {}
    for ad in 'ABC':
        for d in range(3): H[ad, d] = hepsi(ad, d); X = np.concatenate([q[0] for q in H[ad, d]]); print(ad, d, [len(q[0]) // 3 for q in H[ad, d]], np.round(X.min(0), 2), np.round(X.max(0), 2), round(time.time() - t0, 1), flush=True)
    pickle.dump(H, open(AR + 'enkaz.pkl', 'wb'))
    g = Glb(); jp = lambda k, q: (Image.open(AR + k + '.png').convert('RGB').save(AR + k + '.jpg', quality=q), AR + k + '.jpg')[1]; M = [g.malzeme('enkaz', g.doku(jp('enkaz_d', 88)), g.doku(jp('enkaz_n', 88)), None, .92, .10), g.malzeme('enkaz_palet', g.doku(jp('palet_d', 88)), g.doku(jp('palet_n', 88)), None, .92, .0), g.malzeme('toprak', g.doku(jp('yigin_d', 86)), None, None, 1., 0.)]; OL = {}
    for ad in 'ABC':
        ko = g.dugum('TankEnkaz_' + ad); uc = []; X = np.concatenate([q[0] for q in H[ad, 0]])
        for d in range(3): m, u = g.ag(f'TankEnkaz_{ad}_LOD{d}', [(q[0], q[1], q[2], q[3], M[i]) for i, q in enumerate(H[ad, d])]); g.dugum(f'TankEnkaz_{ad}_LOD{d}', m, ata=ko); uc.append(u)
        OL['TankEnkaz_' + ad] = dict(tur='enkaz', dosya='TankEnkaz.glb', kutu=[[round(float(v), 3) for v in X.min(0)], [round(float(v), 3) for v in X.max(0)]], lod=[f'TankEnkaz_{ad}_LOD{d}' for d in range(3)], ucgen=uc, malzeme=['enkaz', 'enkaz_palet'] + (['toprak'] if ad == 'C' else []))
    import json; json.dump(OL, open(AR + 'enkaz_olcu.json', 'w')); print(g.yaz(KOK + '/ham/TankEnkaz.glb'))
    kam = dict(A=[(3.6, 2.7, 4.8), (-4.6, 2.2, 3.2)], B=[(4.6, 2.3, 4.2), (5.2, 2.6, -2.6)], C=[(4.8, 2.6, 4.2), (-3.6, 2.8, -4.4)])
    for i in (0, 1):
        for ad in 'ABC': im.append(ciz([(*q, DK[j]) for j, q in enumerate(H[ad, 0])], kam[ad][i], (.2, .75, .2), 640, 480, 44, gunes=(.45, .6, .7), zr=(.47, .37, .25)))
    im2 = Image.new('RGB', (1920, 960)); [im2.paste(q, (i % 3 * 640, i // 3 * 480)) for i, q in enumerate(im)]; im2.save(KOK + '/../g/O_enkaz_ham.jpg', quality=88); print(time.time() - t0)
