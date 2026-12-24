# hızlı ön izleme: Embree ile ışın izleyen küçük çizici (doku, güneş gölgesi, gök ışığı)
from kit import *
def ciz(L, kam, hedef, W=960, H=600, fov=38, gunes=(.55, .62, .56), gr=(1.0, .86, .68), gok=(.50, .56, .66), zemin=0., zr=(.52, .40, .28), ss=1.5, ao_n=8, pus=0., ust=(0, 1, 0), poz=1.0, gokr=((.42, .55, .75), (.86, .80, .72))):
    """L: [(P köşe-köşe (3m,3), N, U, C|None, doku dict(renk=HxWx3 0..1 sRGB, normal=…|None, alfa=…|None) ya da düz renk)]"""
    w, h = int(W * ss), int(H * ss); kam = A(kam, F8); R = eksen(A(hedef, F8) - kam, ust); t = np.tan(np.radians(fov) / 2); y, x = np.mgrid[0:h, 0:w]; D = birim(R @ np.stack([-(x.ravel() + .5 - w / 2) / (h / 2) * t, -(y.ravel() + .5 - h / 2) / (h / 2) * t, np.ones(w * h)])  .T if False else (np.stack([-(x.ravel() + .5 - w / 2) / (h / 2) * t, -(y.ravel() + .5 - h / 2) / (h / 2) * t, np.ones(w * h)], 1) @ R.T))
    P = np.concatenate([q[0] for q in L]); N = np.concatenate([q[1] for q in L]); U = np.concatenate([q[2] for q in L]); C = np.concatenate([q[3] if q[3] is not None else np.ones((len(q[0]), 3)) for q in L]); sah = np.concatenate([np.full(len(q[0]) // 3, i) for i, q in enumerate(L)]); F = np.arange(len(P)).reshape(-1, 3); isin = Isin(P, F)
    o = np.broadcast_to(kam, D.shape).copy(); lin = np.zeros((w * h, 3)); kalan = np.ones(w * h, bool); G = birim(gunes); top = np.zeros(w * h); tz_top = np.full(w * h, 1e9)
    aktif = np.arange(w * h); O = o.copy(); mes = np.zeros(w * h); renkl = np.zeros((w * h, 3)); nl = np.zeros((w * h, 3)); pos = np.zeros((w * h, 3)); vur = np.zeros(w * h, bool)
    for tur in range(6):  # alfa delikleri
        pid, tf, bu, bv = isin.vur(O[aktif], D[aktif]); m = pid >= 0; ia = aktif[m]; pid, bu, bv, tf = pid[m], bu[m], bv[m], tf[m]
        if len(ia) == 0: break
        b0 = 1 - bu - bv; k = F[pid]; ip = lambda X: X[k[:, 0]] * b0[:, None] + X[k[:, 1]] * bu[:, None] + X[k[:, 2]] * bv[:, None]; uv = ip(U); n = birim(ip(N)); c = ip(C); p = O[ia] + D[ia] * tf[:, None]; gecir = np.ones(len(ia), bool); r = np.zeros((len(ia), 3)); gn = np.cross(P[k[:, 1]] - P[k[:, 0]], P[k[:, 2]] - P[k[:, 0]]); arka = np.einsum('ij,ij->i', gn, D[ia]) > 0
        for i, q in enumerate(L):
            s = sah[pid] == i
            if not s.any(): continue
            d = q[4]
            if not isinstance(d, dict): r[s] = A(d); continue
            r[s] = ornek(d['renk'], uv[s, 0], uv[s, 1])
            if d.get('alfa') is not None: gecir[s] = ornek(d['alfa'][..., None], uv[s, 0], uv[s, 1])[:, 0] > .5
            if d.get('normal') is not None:
                kk = k[s]; e1, e2 = P[kk[:, 1]] - P[kk[:, 0]], P[kk[:, 2]] - P[kk[:, 0]]; d1, d2 = U[kk[:, 1]] - U[kk[:, 0]], U[kk[:, 2]] - U[kk[:, 0]]; T = birim(e1 * d2[:, 1:] - e2 * d1[:, 1:]) * np.sign(d1[:, :1] * d2[:, 1:] - d2[:, :1] * d1[:, 1:]); B = birim(e2 * d1[:, :1] - e1 * d2[:, :1]) * np.sign(d1[:, :1] * d2[:, 1:] - d2[:, :1] * d1[:, 1:]); ns = n[s]; T = birim(T - ns * np.einsum('ij,ij->i', T, ns)[:, None]); B = birim(B - ns * np.einsum('ij,ij->i', B, ns)[:, None]); nt = ornek(d['normal'], uv[s, 0], uv[s, 1]) * 2 - 1; n[s] = birim(T * nt[:, :1] - B * nt[:, 1:2] + ns * nt[:, 2:3])
        n = np.where(arka[:, None], -n, n); g = ia[gecir]; vur[g] = True; pos[g] = p[gecir]; nl[g] = n[gecir]; renkl[g] = np.clip(r[gecir], 0, 1) ** 2.2 * c[gecir]
        if os.environ.get('TERS'): kes_ = A([isinstance(q[4], dict) and q[4].get('alfa') is not None for q in L])[sah[pid[gecir]]]; renkl[g] = np.where((arka[gecir] & ~kes_)[:, None], (1., 0., .6), renkl[g])
        tz_top[g] = np.linalg.norm(p[gecir] - kam, axis=1); aktif = ia[~gecir]; O[aktif] = p[~gecir] + D[aktif] * 1e-4
        if len(aktif) == 0: break
    if zemin is not None:
        tz = np.where(D[:, 1] < -1e-5, (zemin - kam[1]) / np.minimum(D[:, 1], -1e-5), 1e9); m = (tz > 0) & (tz < np.where(vur, tz_top, 1e9)) & (tz < 400); pos[m] = kam + D[m] * tz[m, None]; nl[m] = (0, 1, 0); ng = gurultu(pos[m], .5, 3, 4)[:, None] * .5 + .75; renkl[m] = A(zr) ** 2.2 * ng; vur |= m; tz_top[m] = tz[m]
    v = np.flatnonzero(vur); p, n = pos[v], nl[v]; nd = np.maximum(0, n @ G); gol = A(isin.uzak(p + n * .003, np.broadcast_to(G, p.shape).copy())); gol = (gol > 1e6) | (gol <= 0); a = ao(isin, p + n * .002, n, ao_n, 1.5, zemin=None) if ao_n else 1.
    isik = (nd * gol)[:, None] * A(gr) * 2.6 + (a * (.55 + .45 * n[:, 1]))[:, None] * A(gok) * 1.0 + (a * np.maximum(0, .35 - .45 * n[:, 1]))[:, None] * A(zr) ** 2.2 * 1.6
    im = np.zeros((w * h, 3)); gy = puruz(-.05, .5, D[:, 1])[:, None]; ho = A(gokr[1]) ** 2.2 * (1 - gy) + A(gokr[0]) ** 2.2 * gy; im[:] = ho; hv = -D[v]; hh = birim(hv + G); sp = np.maximum(0, np.einsum('ij,ij->i', n, hh)) ** 22 * .10 * nd * gol; c = renkl[v] * isik + sp[:, None] * A(gr)
    if pus: f = 1 - np.exp(-tz_top[v] * pus); c = c * (1 - f[:, None]) + ho[v] * f[:, None]
    im[v] = c; im *= poz; im = im * (2.51 * im + .03) / (im * (2.43 * im + .59) + .14); im = np.clip(im, 0, 1) ** (1 / 2.2); return Image.fromarray((im.reshape(h, w, 3) * 255).astype('u1')).resize((W, H), Image.LANCZOS)
def hazir(g, doku=(.45, .45, .40), T=None, ayna=False, perc=True):  # Ag -> çizim girdisi
    P, F, U, M, R, K = g.dizi(); L = []
    if ayna: P = P * A([-1, 1, 1]); F = F[:, ::-1]; U = U[:, ::-1]
    N = normaller(P, F, K); C = np.repeat(R, 3, 0); X = [(P[F].reshape(-1, 3), N.reshape(-1, 3), U.reshape(-1, 2), C)]
    if perc and g.per:
        a, b, c, _ = percinle(g)
        if ayna: a = a * A([-1, 1, 1]); c = (c * A([-1, 1, 1]))[:, ::-1]; b = b[:, ::-1]
        X.append((a[b].reshape(-1, 3), c.reshape(-1, 3), np.zeros((len(b) * 3, 2)), np.ones((len(b) * 3, 3))))
    for p, n, u, c in X:
        if T is not None: p = p @ T[0].T + T[1]; n = n @ T[0].T
        L.append((p, n, u, c, doku))
    return L
