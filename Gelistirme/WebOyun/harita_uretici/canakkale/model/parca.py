# kit parçaları için ahşap, tomruk, kum torbası… kurucuları (uv'ler kit atlasındaki şeritlere)
from kit import *; from atlas import SER, HUC, N_, vb
KIT, TOPRAK, KESME, ISIK, METAL, OT, TELU = range(7); PXM = 1024.; BOYU = {k: (b - a - 6) / PXM for k, (a, b) in SER.items()}
KW, KH = 1024, 1024  # kesme atlası: tel 2 m, sarmal 4 m (7 halka) u boyunca döner
KES = dict(tel=(0, 2, 1024, 46), sarmal=(0, 50, 1024, 334), orgu=(0, 338, 1024, 608), kok0=(2, 612, 288, 828), kok1=(292, 612, 578, 828), bayrak=(582, 612, 906, 828), duz=(914, 616, 1018, 690), cali0=(2, 832, 190, 1020), cali1=(194, 832, 382, 1020), dal0=(386, 832, 574, 1020), ot0=(578, 832, 766, 1020), ot1=(770, 832, 958, 1020))
KCZ = dict(orgu=(1024, 380), kok0=(504, 380), kok1=(504, 380), bayrak=(444, 296), duz=(50, 270), cali0=(296, 296), cali1=(296, 296), dal0=(296, 296), ot0=(296, 296), ot1=(296, 296))  # çizim boyu (sonra KES boyuna küçülür)
def kuv(ad, a, b): x0, y0, x1, y1 = KES[ad]; return np.stack(np.broadcast_arrays((x0 + (x1 - x0) * np.asarray(a, F8)) / KW, (y0 + (y1 - y0) * np.asarray(b, F8)) / KH), -1)
def huv(ad, a, b): x0, x1 = HUC[ad]; y0, y1 = SER['hucre']; return np.stack(np.broadcast_arrays((x0 + (x1 - x0) * np.asarray(a, F8)) / N_, ((y0 + 3) + (y1 - y0 - 6) * np.asarray(b, F8)) / N_), -1)
class Yap(Ag):
    """zar: rasgelelik kaynağı"""
    def __init__(s, t=0): super().__init__(); s.z = np.random.RandomState(t)
    def ton(s, a=.86, b=1.10): t = s.z.uniform(a, b); return A([t * s.z.uniform(.985, 1.015), t, t * s.z.uniform(.96, 1.02)])
    def kiris(s, p0, p1, w, h, ser='k0', ust=(0, 1, 0), pah=.012, bol=1, egri=0., uc=(1, 1), at='', ton=None, r=0., bur=0., k=55, daral=1., uc_hucre='uc0', m=KIT):
        """dikdörtgen kesitli kiriş/tahta: w yan en, h üst yönünde kalınlık. at: atılacak yüzler 'u' üst 'a' alt 's' sol(-) 'd' sağ(+)"""
        p0, p1 = A(p0, F8), A(p1, F8); L = np.linalg.norm(p1 - p0); R = eksen(p1 - p0, ust); 
        if r: R = R @ donZ(r)
        ton = s.ton() if ton is None else A(ton) * np.ones(3); a, b = w / 2, h / 2; q = min(pah, a * .6, b * .6)
        C = [(a, -b + q), (a, b - q), (a - q, b), (-a + q, b), (-a, b - q), (-a, -b + q), (-a + q, -b), (a - q, -b)] if q > 0 else [(a, -b), (a, b), (-a, b), (-a, -b)]; C = A(C); n = len(C); yz = ['d', 'u', 's', 'a']; u0 = s.z.rand(); ey = s.z.randn(2) * egri; P = []; tt = np.linspace(0, 1, bol + 1)
        for t in tt: o = np.sin(t * np.pi) * ey; c = C * (1 + (daral - 1) * t) @ A([[np.cos(bur * t), np.sin(bur * t)], [-np.sin(bur * t), np.cos(bur * t)]]) + o; P.append(p0 + (p1 - p0) * t + c[:, :1] * R[:, 0] + c[:, 1:] * R[:, 1])
        P = A(P); va = {}; 
        for i, g_ in enumerate((h, w, h, w)): kap = min(1., g_ / BOYU[ser]) if g_ < .6 * BOYU[ser] else 1.; v0 = s.z.uniform(0, 1 - kap); va[i] = (v0, v0 + kap)
        F, U = [], []
        for i in range(n):
            j = (i + 1) % n; yuz = i // 2 if q > 0 else i; kenar = q > 0 and i % 2 == 1
            if yz[yuz] in at and not kenar: continue
            if kenar and (yz[yuz] in at and yz[(yuz + 1) % 4] in at): continue
            if q > 0: e = (h, w, h, w)[yuz]; f = q / e; v0, v1 = va[yuz]; a_, b_ = (v0 + (v1 - v0) * f, v1 - (v1 - v0) * f) if not kenar else (v1 - (v1 - v0) * f, v1)
            else: a_, b_ = va[yuz]
            a_, b_ = vb(ser, a_, b_)
            for t in range(bol):
                x0, x1 = u0 + tt[t] * L / 2, u0 + tt[t + 1] * L / 2; A0, A1, B0, B1 = t * n + i, t * n + j, (t + 1) * n + i, (t + 1) * n + j; F += [[A0, A1, B1], [A0, B1, B0]]; U += [[(x0, a_), (x0, b_), (x1, b_)], [(x0, a_), (x1, b_), (x1, a_)]]
        for e, o in ((0, 0), (1, bol * n)):
            if not uc[e]: continue
            cu = huv(uc_hucre, C[:, 0] / w + .5, C[:, 1] / h + .5)
            for i in range(1, n - 1): f = [0, i, i + 1]; f = f[::-1] if e == 0 else f; F.append([o + x for x in f]); U.append([cu[x] for x in f])
        P = P.reshape(-1, 3); F = A(F); fn = np.cross(P[F[0, 1]] - P[F[0, 0]], P[F[0, 2]] - P[F[0, 0]]); 
        return s.ek(P, F, A(U), m=m, r=ton, k=k, kay=False)
    def tomruk(s, p0, p1, r0, r1=None, n=8, ser='log', bol=1, egri=0., uc=(0, 1), ac=None, ton=None, puruz_=.06, k=60, pah=0., uc_hucre='uc1'):
        """yuvarlak direk. ac=(bas, son) derece: yalnız görünen yüzler; 0 = ust yönü"""
        p0, p1 = A(p0, F8), A(p1, F8); r1 = r0 if r1 is None else r1; L = np.linalg.norm(p1 - p0); R = eksen(p1 - p0, (0, 0, 1)); ton = s.ton() if ton is None else A(ton) * np.ones(3); kap = ac is None; an = np.arange(n + 1) * 2 * np.pi / n if kap else np.radians(np.linspace(*ac, n + 1)); bk = 1 + s.z.uniform(-puruz_, puruz_, n + 1); bk[-1] = bk[0] if kap else bk[-1]; ey = s.z.randn(2) * egri; u0, v0 = s.z.rand(2); tt = np.linspace(0, 1, bol + 1); P, F, U = [], [], []; gen = min(1., np.linalg.norm([np.sin(an[1]) - np.sin(an[0]), np.cos(an[1]) - np.cos(an[0])]) * r0 / BOYU[ser]); v = [v0]; yo = 1
        va, uo, uk = [], [], u0; w = v0 * max(0, 1 - gen)  # yüz başına v aralığı: şerit bitince rasgele yerden (yeni u kayması) başlar; aynalama bandı olmaz
        for j in range(n):
            if j and w + gen > 1.0001: w = s.z.rand() * max(0, min(.35, 1 - gen)); uk = s.z.rand() * 2
            va.append(w); uo.append(uk); w += gen
        vt = lambda q: vb(ser, 0, 1)[0] + (vb(ser, 0, 1)[1] - vb(ser, 0, 1)[0]) * min(1, max(0, q)); va, vs = [vt(q) for q in va], [vt(q + gen) for q in va]
        hal = [(t, 1.) for t in tt]
        if pah: hal = hal[:-1] + [(1 - pah / L, 1.), (1., 1 - pah / r1 * .8)]
        for t, c in hal: r = (r0 + (r1 - r0) * t) * c * bk; o = np.sin(t * np.pi) * ey; P.append(p0 + (p1 - p0) * t + (np.sin(an) * r + o[0])[:, None] * R[:, 0] + (np.cos(an) * r + o[1])[:, None] * R[:, 1])
        m = n + 1
        for i in range(len(hal) - 1):
            x0, x1 = hal[i][0] * L / 2, hal[i + 1][0] * L / 2
            for j in range(n): a, b, c, d = i * m + j, i * m + j + 1, (i + 1) * m + j + 1, (i + 1) * m + j; F += [[a, c, b], [a, d, c]]; g0, g1, q0, q1 = x0 + uo[j], x1 + uo[j], va[j], vs[j]; U += [[(g0, q0), (g1, q1), (g0, q1)], [(g0, q0), (g1, q0), (g1, q1)]]
        P = A(P); cu = huv(uc_hucre, .5 + .48 * np.sin(an), .5 + .48 * np.cos(an))
        for e in (0, 1):
            if uc[e]:
                o = 0 if e == 0 else (len(hal) - 1) * m
                for j in range(1, n - (1 if kap else 0)): f = [0, j + 1, j] if e else [0, j, j + 1]; F.append([o + x for x in f]); U.append([cu[x] for x in f])
        return s.ek(P.reshape(-1, 3), F, A(U), r=ton, k=k, kay=kap and False)
    # torba biçimleri: halka x, yükseklik, en, ezilme (üst yastıklanma) – 5 biçim: dolgun, sarkık, bir ucu kalın, kısa tombul, yorgun
    BICIM = [([-.36, .02, .36], [.94, 1.05, .93], [.97, 1.0, .97]), ([-.35, -.03, .37], [.98, .86, .92], [1.0, .97, .95]), ([-.37, .06, .35], [.80, 1.0, 1.10], [.90, .98, 1.06]), ([-.34, .0, .34], [1.06, 1.14, 1.04], [1.05, 1.06, 1.04]), ([-.37, .10, .36], [.86, .90, .78], [1.04, 1.07, .98])]
    def torba(s, c, yon, boy=.60, en=.37, yuk=.17, d=0, tip=None, sark=0., ton=None, egim=0., yat=0., kapali=False, bic=None, orta=None):
        """kum torbası: c alt-orta, yon (radyan) uzun eksen açısı (0 = +x). Uçlar yassı dikişli kulakta kapanır; kapali: altı da kapalı"""
        z = s.z; tip = z.randint(4) if tip is None else tip; bic = z.randint(5) if bic is None else bic; ton = s.ton(.86, 1.10) if ton is None else ton; ters = z.rand() < .5
        if d >= 1:
            xs, hs, ws = [([-.5, 0, .5], [.62, 1, .62], [.86, 1, .86]), ([-.5, .5], [.8, .8], [1, 1])][min(d, 2) - 1]; kes = [(-.5, .15), (0, 1.02), (.5, .15)]; kv = [0, .5, 1]
        else:
            xi, hi, wi = s.BICIM[bic]; orta = kapali if orta is None else orta
            if orta: xs = [-.5, -.42, -.19, .19, .42, .5]; ph = A([hi[0] * .84, (hi[0] + hi[1]) / 2 + .05, (hi[1] + hi[2]) / 2 + .05, hi[2] * .84]) * z.uniform(.95, 1.05, 4); hs = [0, *ph, 0]; ws = [.62, wi[0] * .90, wi[1], wi[1], wi[2] * .90, .62]
            else: xs = [-.5, xi[0], xi[2], .5]; hs = [0, hi[0] * z.uniform(.95, 1.05), hi[2] * z.uniform(.95, 1.05), 0]; ws = [.64, wi[0], wi[2], .64]
            kes = [(.26, .0), (-.27, .0), (-.5, .44), (-.29, .90), (.25, .97), (.5, .46), (.26, .0)] if kapali else [(-.45, .0), (-.5, .45), (-.28, .91), (.26, .97), (.5, .42), (.45, 0)]; kv = np.r_[0, np.cumsum([np.hypot((b[0] - a[0]) * en, (b[1] - a[1]) * yuk) for a, b in zip(kes, kes[1:])])]; kv /= kv[-1]
        vy = vb('cuval', 0, 1); P, U = [], []; ly = .30 + z.uniform(-.08, .08); m = len(kes)
        for i, (x, h, w) in enumerate(zip(xs, hs, ws)):
            uc = d == 0 and abs(x) > .45; dx, dz = (z.uniform(-.02, .02), z.uniform(-.05, .05)) if d == 0 and not uc else (0, z.uniform(-.05, .05) if d == 0 else 0)
            for q, (a, b) in enumerate(kes):
                if uc: yy = ly * yuk + .012 * np.sin(a * 9 + i); X_ = x * (1 + .07 * (abs(a) * 2) ** 2)
                else: yy = b * yuk * h; X_ = x + dx + (.02 * np.sign(x) * (b - .5) if d == 0 else 0)
                P.append((X_ * boy, yy - sark * (abs(x) * 2) ** 2.2, (a * w + dz) * en)); t = 1 - (x + .5) if ters else x + .5; U.append(((tip * 512 + 2 + t * 508) / N_, vy[0] + (vy[1] - vy[0]) * kv[q]))
        F = []
        for i in range(len(xs) - 1):
            for q in range(m - 1):
                a, b, c_, e = i * m + q, i * m + q + 1, (i + 1) * m + q + 1, (i + 1) * m + q; F += [[a, e, c_], [a, c_, b]] if (i * 2 < len(xs) - 1) else [[a, e, b], [e, c_, b]]
        if d == 1:
            for o, t in ((0, 0), ((len(xs) - 1) * m, 1)): F += [[o, o + 1, o + 2] if t == 0 else [o, o + 2, o + 1]]
        F = [f[::-1] for f in F]; R = donY(yon) @ donZ(egim) @ donX(yat); return s.ek(P, F, A(U), r=ton, T=(R, A(c, F8)), k=178 if d == 0 else 80)
    def cark(s, prof, n, hucre='pirinc', T=None, ton=1., m=KIT, k=50, uv=None, ac=(0, 360)):  # çevirme: prof [(y, r)…] alttan üste; uv hücreye
        an = np.radians(np.linspace(*ac, n + 1)); q = A(prof, F8); L = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; L /= max(L[-1], 1e-9); P, U, F = [], [], []
        for (y, r), l in zip(q, L): P += [(np.sin(a) * r, y, np.cos(a) * r) for a in an]; U += [((i / n) * .96 + .02, .04 + .92 * (1 - l)) for i in range(n + 1)]
        w = n + 1
        for i in range(len(q) - 1):
            for j in range(n): a, b, c, d = i * w + j, i * w + j + 1, (i + 1) * w + j + 1, (i + 1) * w + j; F += [[a, b, c], [a, c, d]]
        U = A(U); U = huv(hucre, U[:, 0], U[:, 1]) if uv is None else uv(U); return s.ek(P, F, U, m=m, r=ton * np.ones(3), T=None if T is None else (T[0], A(T[1], F8)), k=k)
    def putrel(s, p0, p1, w=.24, h=.24, et=.028, d=0, ust=(0, 0, 1), ton=1.):  # I profil: başlıklar üst/alt, gövde ortada; pas şeridi
        p0, p1 = A(p0, F8), A(p1, F8); L = np.linalg.norm(p1 - p0); R = eksen(p1 - p0, ust); a, b, e = w / 2, h / 2, et; g = .011
        C = [(-a, -b), (a, -b), (a, -b + e), (g, -b + e * 1.5), (g, b - e * 1.5), (a, b - e), (a, b), (-a, b), (-a, b - e), (-g, b - e * 1.5), (-g, -b + e * 1.5), (-a, -b + e)] if d == 0 else [(-a, -b), (a, -b), (g, 0), (a, b), (-a, b), (-g, 0)]; C = A(C); n = len(C); u0 = s.z.rand(); P = np.concatenate([p + C[:, :1] * R[:, 0] + C[:, 1:] * R[:, 1] for p in (p0, p1)]); F, U, T = [], [], []; y0, y1 = vb('pas', .02, .98)
        for i in range(n):
            j = (i + 1) % n; g_ = np.linalg.norm(C[j] - C[i]); o = s.z.uniform(0, max(0, 1 - g_ / BOYU['pas'])); va = y0 + (y1 - y0) * o; vb_ = va + (y1 - y0) * min(1, g_ / BOYU['pas']); F += [[i, j, j + n], [i, j + n, i + n]]; x0, x1 = u0, u0 + L / 2; U += [[(x0, va), (x0, vb_), (x1, vb_)], [(x0, va), (x1, vb_), (x1, va)]]; T += [1.18 if g_ < e * 1.2 else 1.] * 2
        if d == 0:
            for o, t in ((0, 0), (n, 1)):
                for f in ([0, 1, 2], [0, 2, 11], [11, 2, 3], [11, 3, 10], [10, 3, 4], [10, 4, 9], [9, 4, 5], [9, 5, 8], [8, 5, 6], [8, 6, 7]): f = f if t else f[::-1]; F.append([o + x for x in f]); U.append([huv('sac', .5 + C[x][0] * 2, .5 + C[x][1] * 2) for x in f]); T.append(1.5)
        return s.ek(P, F, A(U), r=(A(T) * ton)[:, None] * np.ones(3), k=30, kay=False)
    def civata(s, c, n, r=.022, h=.014, k=6, ser='pas', ton=.8):  # altıgen/yuvarlak cıvata başı
        R = eksen(n); an = np.arange(k) * 2 * np.pi / k; T = np.c_[np.cos(an) * r, np.sin(an) * r, np.zeros(k)]; U_ = T * A([.8, .8, 1]) + (0, 0, h); P = np.concatenate([T, U_]); F = [[i, (i + 1) % k, (i + 1) % k + k] for i in range(k)] + [[i, (i + 1) % k + k, i + k] for i in range(k)] + [[k, k + i, k + i + 1] for i in range(1, k - 1)]; F = A(F); uv = huv('sac', P[:, 0] / r * .3 + .5, P[:, 1] / r * .3 + .5)
        return s.ek(P, F, uv, r=ton * np.ones(3), T=(R, A(c, F8)), k=50)
    def sac(s, c, b, R=None, pah=.004, ser='pas', at='', ton=1., k=40, rasgele=True):  # sac/levha kutusu; uv düz izdüşüm
        g = Ag(); g.kutu((0, 0, 0), b, pah=pah, at=at, k=k); P, F, _, _, _, _ = g.dizi(); fn = np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]]); a = np.abs(birim(fn)).argmax(1); X = P[F]; uv = np.where((a == 0)[:, None, None], X[:, :, [2, 1]], np.where((a == 1)[:, None, None], X[:, :, [0, 2]], X[:, :, [0, 1]])); 
        if b[1] > max(b[0], b[2]) * 1.01: uv = uv[..., ::-1]
        y0, y1 = vb(ser, 0, 1); by = BOYU[ser]; v = uv[..., 1] / max(by, np.abs(uv[..., 1]).max() * 2) + .5; o = s.z.rand() if rasgele else 0; return s.ek(P, F, np.stack([uv[..., 0] / 2 + o, y0 + (y1 - y0) * v], -1), r=ton * np.ones(3), T=(np.eye(3) if R is None else R, A(c, F8)), k=k)
    def tup(s, yol, r, n=5, ser='demir', kapak=(0, 0), ton=1., k=70, m=KIT, tek=.5):  # boru/dal/halat; uv boyunca
        g = Ag(); g.boru(yol, r, n, kapak=(0, 0), k=k); P, F, _, _, _, _ = g.dizi(); Y = A(yol, F8); L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(Y, axis=0), axis=1))]; q = A(Ag().boru(yol, r, n, kapak=(0, 0)).p[0]) if 0 else None; H = []; u = A([0, 1., 0]); t = birim(np.gradient(Y, axis=0)); rr = np.broadcast_to(r, (len(Y),))
        if np.linalg.norm(Y[0] - Y[-1]) < 1e-6: t[0] = t[-1] = birim(Y[1] - Y[-2])
        if abs(t[0] @ u) > .95: u = A([1., 0, 0])
        for i in range(len(Y)): a = birim(np.cross(u, t[i])); b = np.cross(t[i], a); u = b; an = np.arange(n + 1) * 2 * np.pi / n; H.append(Y[i] + rr[i] * (np.cos(an)[:, None] * a + np.sin(an)[:, None] * b))
        y0, y1 = vb(ser, .05, .95); o = s.z.rand(); P = A(H).reshape(-1, 3); mm = n + 1; F, U = [], []
        for i in range(len(Y) - 1):
            for j in range(n): a, b, c, d = i * mm + j, i * mm + j + 1, (i + 1) * mm + j + 1, (i + 1) * mm + j; x0, x1 = o + L[i] / 2, o + L[i + 1] / 2; w = lambda z: y0 + (y1 - y0) * (1 - abs(2 * z / n - 1)); F += [[a, b, c], [a, c, d]]; U += [[(x0, w(j)), (x0, w(j + 1)), (x1, w(j + 1))], [(x0, w(j)), (x1, w(j + 1)), (x1, w(j))]]
        if kapak[1]: o_ = (len(Y) - 1) * mm; F += [[o_, o_ + j, o_ + j + 1] for j in range(1, n - 1)]; U += [[(0, y0)] * 3] * (n - 2)
        return s.ek(P, F, A(U), r=ton * np.ones(3), k=k, m=m, kay=False)
    def yuzey(s, X, Y, Z, u, v, m=TOPRAK, ton=1., k=80, ters=False):  # ızgara yüzey (nx,ny)
        a, b = X.shape; P = np.stack([X, Y, Z], -1).reshape(-1, 3); UV = np.stack([u, v], -1).reshape(-1, 2); F = []
        for i in range(a - 1):
            for j in range(b - 1): p, q, r, t = i * b + j, (i + 1) * b + j, (i + 1) * b + j + 1, i * b + j + 1; F += [[p, q, r], [p, r, t]] if (i + j) % 2 else [[p, q, t], [q, r, t]]
        F = A(F); F = F[:, ::-1] if ters else F; T = np.ones((len(F), 3)) * ton if np.size(ton) < 4 else np.asarray(ton).reshape(-1, 3)[F].mean(1); return s.ek(P, F, UV, m=m, r=T, k=k, kay=False)
    def dortgen(s, P, U, m=KESME, ton=1., k=1, cift=False): P = A(P, F8); s.ek(P, [[0, 1, 2], [0, 2, 3]], A(U)[A([[0, 1, 2], [0, 2, 3]])], m=m, r=ton * np.ones(3), k=k, kay=False); return s
    def kaya(s, c, r, t=0, d=0, ton=None):  # küçük taş: bozulmuş ikosahedron, taş hücresi dokusu
        f = (1 + 5 ** .5) / 2; V = birim(A([(-1, f, 0), (1, f, 0), (-1, -f, 0), (1, -f, 0), (0, -1, f), (0, 1, f), (0, -1, -f), (0, 1, -f), (f, 0, -1), (f, 0, 1), (-f, 0, -1), (-f, 0, 1)])); F = A([[0, 11, 5], [0, 5, 1], [0, 1, 7], [0, 7, 10], [0, 10, 11], [1, 5, 9], [5, 11, 4], [11, 10, 2], [10, 7, 6], [7, 1, 8], [3, 9, 4], [3, 4, 2], [3, 2, 6], [3, 6, 8], [3, 8, 9], [4, 9, 5], [2, 4, 11], [6, 2, 10], [8, 6, 7], [9, 8, 1]]); z = np.random.RandomState(t); R = donY(z.rand() * 6) @ donX(z.rand() * 6); P = V @ R.T; P = np.sign(P) * np.abs(P) ** .8; P = P * (1 + z.uniform(-.16, .16, 12))[:, None] * A(r); fn = birim(np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]])); a = np.abs(fn).argmax(1); X = P[F]; uv = np.where((a == 0)[:, None, None], X[:, :, [2, 1]], np.where((a == 1)[:, None, None], X[:, :, [0, 2]], X[:, :, [0, 1]])); o = z.uniform(.12, .88); by = max(r) * 2.2; by = max(by, .16); UV = huv('tas', np.clip(o + uv[..., 0] / by * .14, 0, 1), np.clip(.5 + uv[..., 1] / by * .95, 0, 1)); s.ek(P, F, UV, r=s.ton(.85, 1.12) if ton is None else ton, T=(np.eye(3), A(c, F8)), k=48); return s
def metalle(g, ton=1.):  # pas/demir/sac yüzleri döşenir çelik dokusuna kutu izdüşümüyle taşır
    lo, hi = SER['pas'][0] / N_, SER['pas'][1] / N_; dl, dh = SER['demir'][0] / N_, SER['demir'][1] / N_; hy = SER['hucre'][0] / N_, SER['hucre'][1] / N_; sx = HUC['sac'][0] / N_, HUC['sac'][1] / N_; P = np.concatenate(g.p)
    for i in range(len(g.f)):
        U, F = g.u[i], g.f[i]; o = U.mean(1); m = (g.m[i] == KIT) & (((o[:, 1] > lo) & (o[:, 1] < hi)) | ((o[:, 1] > dl) & (o[:, 1] < dh)) | ((o[:, 1] > hy[0]) & (o[:, 1] < hy[1]) & (o[:, 0] > sx[0]) & (o[:, 0] < sx[1])))
        if not m.any(): continue
        X = P[F[m]]; fn = np.abs(np.cross(X[:, 1] - X[:, 0], X[:, 2] - X[:, 0])).argmax(1)[:, None, None]; g.u[i] = U.copy(); g.u[i][m] = np.where(fn == 0, X[..., [2, 1]], np.where(fn == 1, X[..., [0, 2]], X[..., [0, 1]])) + (.37 * i) % 1; g.m[i] = np.where(m, METAL, g.m[i]); g.r[i] = np.where(m[:, None], np.minimum(g.r[i] * ton, .9), g.r[i])
    return g
def yonet(g, say=None):  # ters dönmüş kapalı kabukları (torba, kiriş, direk…) dışa çevirir; düz yüzeylere dokunmaz
    P0 = np.concatenate(g.p); from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components as bb; top = 0
    for i in range(len(g.f)):
        F = g.f[i]; m = g.m[i]
        if np.isin(np.asarray(m), (KESME, TOPRAK)).all() or len(F) < 6: continue
        kul, te = np.unique(np.round(P0[F].reshape(-1, 3) * 2e4).astype(np.int64), axis=0, return_inverse=True); T = te.ravel().reshape(-1, 3); n = len(kul); e = np.concatenate([T[:, [0, 1]], T[:, [1, 2]]]); _, lab = bb(coo_matrix((np.ones(len(e)), (e[:, 0], e[:, 1])), (n, n)), directed=False); lf = lab[T[:, 0]]; X = P0[F]; fn = np.cross(X[:, 1] - X[:, 0], X[:, 2] - X[:, 0]) / 2; ar = np.linalg.norm(fn, axis=1); me = X.mean(1); ters = np.zeros(len(F), bool)
        for q in np.unique(lf):
            s = lf == q
            if s.sum() < 6: continue
            c = (me[s] * ar[s, None]).sum(0) / max(ar[s].sum(), 1e-12); boy = np.ptp(X[s].reshape(-1, 3), axis=0); hac = np.einsum('ij,ij->', me[s] - c, fn[s]) / 3; ol = ar[s].sum() * np.sort(boy)[0] / 6 + 1e-12
            es = np.sort(np.concatenate([T[s][:, [0, 1]], T[s][:, [1, 2]], T[s][:, [2, 0]]]), 1); _, sy = np.unique(es[:, 0] * n + es[:, 1], return_counts=True)
            if ((sy == 2).all() and hac < -1e-9) or (np.sort(boy)[0] > .008 and hac / ol < -.25): ters |= s
        if ters.any(): F = F.copy(); F[ters] = F[ters][:, ::-1]; g.f[i] = F; U = g.u[i].copy(); U[ters] = U[ters][:, ::-1]; g.u[i] = U; top += int(ters.sum()); say is not None and say.append((i, int(ters.sum()), len(F), np.round(P0[g.f[i][ters]].reshape(-1, 3).mean(0), 2).tolist()))
    return g
def grup(n, a, b):  # birleşik bileşen etiketi
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components as bb; return bb(coo_matrix((np.ones(len(a)), (a, b)), (n, n)), directed=False)[1]
def yogun(P3, U3):  # üçgen başına: alan, (s1, s2) texel/m, du, dv yoğunluğu, 3B u yönü
    e1, e2 = P3[:, 1] - P3[:, 0], P3[:, 2] - P3[:, 0]; L = np.maximum(np.linalg.norm(e1, axis=1), 1e-12); x = e1 / L[:, None]; n = np.cross(e1, e2); al = np.linalg.norm(n, axis=1) / 2; n = n / np.maximum(2 * al, 1e-14)[:, None]; y = np.cross(n, x); a = (e2 * x).sum(1); h = np.maximum((e2 * y).sum(1), 1e-9); u1, u2 = U3[:, 1] - U3[:, 0], U3[:, 2] - U3[:, 0]; c0 = u1 / L[:, None]; c1 = (u2 - c0 * a[:, None]) / h[:, None]
    A_, D_, B_ = (c0 ** 2).sum(1), (c1 ** 2).sum(1), (c0 * c1).sum(1); s = np.sqrt((A_ - D_) ** 2 + 4 * B_ ** 2); s1 = np.sqrt((A_ + D_ + s) / 2); s2 = np.sqrt(np.maximum((A_ + D_ - s) / 2, 0)); gu = c0[:, :1] * x + c1[:, :1] * y; gv = c0[:, 1:] * x + c1[:, 1:] * y; return al, s1, s2, gu, gv, n
def kirecsiz(T, ek, B=(.13, .41)):  # yeniden izdüşürülen toprakta kireçtaşı katmanı (v .15-.39) çapraz çizgi olmasın: üçgenin v'sini katmanın dışına kaydır
    T = T.copy(); a, b = T[..., 1].min(1), T[..., 1].max(1); en = np.full(len(T), np.nan)
    for sh in sorted(np.arange(-10, 11) / 20, key=abs):
        x = np.floor(a + sh - B[1]); iyi = np.isnan(en) & (a + sh - x >= B[1]) & (b + sh - x <= 1 + B[0]); en[iyi] = sh
    T[..., 1] += np.where(np.isnan(en), .5 - ((a + b) / 2 - .27) % 1 + 0, en)[:, None]; return T
def esnet(P, F, U, M, ES=2., HD=1.75, say=None):  # doku esnemesi: bir eksen ötekinin 2 katından yoğunsa uv'yi düzelt (biçim ve doku satırı aynı kalır)
    U = U.copy(); X = P[F]; m = M == TOPRAK
    if m.any():  # toprak: %4'ten çok aşıyorsa üç düzlemden izdüşüm (2 m = 1 birim)
        al, s1, s2, _, _, n = yogun(X[m], U[m] * 1024); kt = s1 > ES * np.maximum(s2, 1e-9)
        if (al * kt).sum() > .001 * al.sum():
            hep = (al * kt).sum() > .04 * al.sum(); fn = np.abs(n).argmax(1)[:, None, None]; Y = X[m]; T = np.where(fn == 0, Y[..., [2, 1]], np.where(fn == 1, Y[..., [0, 2]], Y[..., [0, 1]])) / 2 * A([1, -1]); Um = U[m]; k = np.ones(len(Um), bool) if hep else kt; T = kirecsiz(T, fn[:, 0, 0]); Um[k] = T[k]; print('    toprak izdüşüm', say, hep, int(k.sum()), len(k)); U[m] = Um
    m = M == KIT
    if not m.any(): return U
    ix = np.flatnonzero(m); X = X[m]; W_ = U[m] * N_; ys = A([SER[k] for k in SER], F8); sir = np.clip(np.searchsorted(ys[:, 1], W_[..., 1].mean(1) + 1e-6), 0, len(ys) - 1); y0, y1 = ys[sir, 0] + 3, ys[sir, 1] - 3; hu = sir == list(SER).index('hucre'); hx = A(sorted(HUC.values()), F8); hi = np.clip(np.searchsorted(hx[:, 1], W_[..., 0].mean(1)), 0, len(hx) - 1); nt = len(X)
    kul, te = np.unique(np.round(X.reshape(-1, 3) * 2e4).astype(np.int64), axis=0, return_inverse=True); T = te.ravel().reshape(-1, 3)
    kc, ku = np.unique(np.c_[np.round(X.reshape(-1, 3) * 2e4), np.round(W_.reshape(-1, 2) * 8)].astype(np.int64), axis=0, return_inverse=True); ku = ku.ravel(); lab = grup(len(kc) + nt, np.repeat(np.arange(nt), 3) + len(kc), ku)[len(kc):]  # uv adası (köşe+uv ortak)
    al, s1, s2, gu, gv, n = yogun(X, W_); du, dv = np.linalg.norm(gu, axis=1), np.linalg.norm(gv, axis=1); kt = s1 > ES * np.maximum(s2, 1e-9); nl = lab.max() + 1; ta, tk = np.bincount(lab, al, nl), np.bincount(lab, al * kt, nl)
    for q in np.flatnonzero(tk > .05 * np.maximum(ta, 1e-12)):  # 1. adım: ada bütün olarak, yoğun ekseni kıs
        s = np.flatnonzero(lab == q); md = lambda v: (lambda o: v[s][o][np.searchsorted(np.cumsum(al[s][o]), al[s].sum() / 2).clip(0, len(s) - 1)])(np.argsort(v[s])); a, b = md(du), md(dv); w = W_[s]; c = (w.reshape(-1, 2).min(0) + w.reshape(-1, 2).max(0)) / 2
        if min(a, b) < 170: continue
        w = c + (w - c) * (A([min(1, HD * b / a), 1]) if a > b else A([1, min(1, HD * a / b)])); W_[s] = w
    al, s1, s2, gu, gv, n = yogun(X, W_); kt = (s1 > ES * np.maximum(s2, 1e-9)) & (al > 1e-9); j = np.flatnonzero(kt)
    if len(j):  # 2. adım: kalanlar düz gruplar hâlinde yeniden izdüşürülür (damar yönü korunur)
        ke = np.sort(np.concatenate([T[j][:, [0, 1]], T[j][:, [1, 2]], T[j][:, [2, 0]]]), 1); kk = np.concatenate([np.c_[ke, np.tile(np.round(n[j] * 7), (3, 1)), np.tile(sir[j] * 100 + hi[j] * hu[j], 3)[:, None]], ], 1).astype(np.int64); _, e = np.unique(kk, axis=0, return_inverse=True); e = e.ravel(); lb = grup(e.max() + 1 + len(j), np.tile(np.arange(len(j)), 3) + e.max() + 1, e)[e.max() + 1:]
        for q in np.unique(lb):
            s = j[lb == q]; nn = birim((n[s] * al[s, None]).sum(0)); x = X[s].reshape(-1, 3); g = (gu[s] / np.maximum(np.linalg.norm(gu[s], axis=1), 1e-9)[:, None] * al[s, None]).sum(0); g = g - nn * (g @ nn)
            if np.linalg.norm(g) < .3 * al[s].sum(): c = x - x.mean(0); g = np.linalg.svd(c - np.outer(c @ nn, nn), full_matrices=False)[2][0]
            t1 = birim(g); t2 = np.cross(nn, t1); t2 = t2 if (gv[s] @ t2 * al[s]).sum() >= 0 else -t2; a, b = x @ t1, x @ t2; i = s[0]; yb = y1[i] - y0[i] - 2; dv_ = min(1024., yb / max(np.ptp(b), 1e-6)); du_ = min(1024., 1.8 * dv_)
            if hu[i]: xb = hx[hi[i], 1] - hx[hi[i], 0] - 6; du_ = min(du_, xb / max(np.ptp(a), 1e-6)); dv_ = min(dv_, 1.8 * du_); ua = hx[hi[i], 0] + 3 + (a - a.min()) * du_ + (xb - np.ptp(a) * du_) * .5
            else: ua = a * du_ + (W_[i, 0, 0] - a[0] * du_) % N_
            bos = yb - np.ptp(b) * dv_; va = y0[i] + 1 + (b - b.min()) * dv_ + bos * ((abs(np.sin(i * 12.9898)) * 43758.5) % 1); W_[s] = np.stack([ua, va], -1).reshape(-1, 3, 2)
        if say is not None: say.append(len(j))
    U[ix] = W_ / N_; return U
def pisir(g, zemin=0., n=32, menzil=.8, taban=.30, ek=None, derin=None):  # köşe ışık kapanması -> (P,N,U,C,M) köşe-köşe
    yonet(g); P, F, U, M, R, K = g.dizi(); U = esnet(P, F, U, M); N = normaller(P, F, K); X = P[F].reshape(-1, 3); Nn = N.reshape(-1, 3); uz = A(X); o = [uz]; 
    if KESME in M or TELU in M:  # ot/çalı kartları: normal yukarı baksın (zeminle aynı ışık)
        o_ = U.mean(1); ot_ = np.zeros(len(M), bool)
        for ad in ('ot0', 'ot1', 'cali0', 'cali1', 'dal0'): x0, y0, x1, y1 = KES[ad]; ot_ |= (o_[:, 0] * KW > x0) & (o_[:, 0] * KW < x1) & (o_[:, 1] * KH > y0) & (o_[:, 1] * KH < y1)
        ot_ &= M == KESME; tu_ = M == TELU; yeni = np.where(tu_, TELU, OT); ot_ |= tu_
        if ot_.any():  # ayrı tek yüzlü malzeme: iki sarımda çift kopya, ikisinin de normali yukarı (three arka yüzde normali çeviriyor)
            r_ = np.repeat(ot_, 3); Nn[r_] = birim(Nn[r_] * .25 + A([0, 1., 0])); M = np.where(ot_, yeni, M); te_ = lambda a: a[r_].reshape(-1, 3, a.shape[-1])[:, ::-1].reshape(-1, a.shape[-1])
            X, Nn = np.concatenate([X, te_(X)]), np.concatenate([Nn, te_(Nn)]); U = np.concatenate([U, U[ot_][:, ::-1]]); R = np.concatenate([R, R[ot_]]); M = np.concatenate([M, M[ot_]]); uz = A(X)
    kat = np.repeat((M != KESME) & (M != OT) & (M != TELU), 3); T = uz[kat]; T = np.concatenate([T] + ([ek] if ek is not None else [])); isn = Isin(T, np.arange(len(T)).reshape(-1, 3)); me = np.repeat(X.reshape(-1, 3, 3).mean(1), 3, 0); q = X * .94 + me * .06; key = np.round(np.concatenate([q * 500, Nn * 20], 1)).astype(int); _, il, te = np.unique(key, axis=0, return_index=True, return_inverse=True); a = ao(isn, q[il], Nn[il], n, menzil, kay=.006, zemin=zemin)[te.ravel()]
    ks = np.repeat((M == KESME) | (M == OT) | (M == TELU), 3); a = np.where(ks, np.maximum(a, .75), a); c = (taban + (1 - taban) * np.clip(a * 1.08, 0, 1))[:, None] * np.repeat(R, 3, 0)
    if derin is not None: c = c * derin(X)[:, None]
    return X, Nn, U.reshape(-1, 2), np.clip(c, 0, 1), M
def bol(B):  # malzemeye göre ayır: [(P,N,U,C,m)]
    X, N, U, C, M = B; r = []
    for m in np.unique(M): k = np.repeat(M == m, 3); r.append((X[k], N[k], U[k], C[k], int(m)))
    return r
_T = {}
def dokular():
    if not _T:
        ac = lambda f: np.asarray(Image.open(KOK + '/ara/' + f).convert('RGB'), 'f4') / 255
        _T[KIT] = dict(renk=ac('kit_d.png'), normal=ac('kit_n.png')); _T[TOPRAK] = dict(renk=ac('toprak_d.png'), normal=ac('toprak_n.png')); f = KOK + '/ara/kesme_d.png'
        if os.path.exists(f): im = np.asarray(Image.open(f).convert('RGBA'), 'f4') / 255; _T[KESME] = dict(renk=im[..., :3], alfa=im[..., 3], normal=ac('kesme_n.png')); _T[OT] = _T[TELU] = _T[KESME]
        _T[ISIK] = dict(renk=_T[KESME]['renk']) if KESME in _T else (1.0, .75, .35)
        if os.path.exists(KOK + '/ara/metal_d.png'): _T[METAL] = dict(renk=ac('metal_d.png'), normal=ac('metal_n.png'))
    return _T
def yerles(B, t=(0, 0, 0), yaw=0., R=None): R = donY(yaw) if R is None else R; return [(p @ R.T + A(t), n @ R.T, u, c, dokular()[m]) for p, n, u, c, m in bol(B)]
