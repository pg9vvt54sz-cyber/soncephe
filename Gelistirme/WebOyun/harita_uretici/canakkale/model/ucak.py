# SavasUcagi + Fuze: 1930–40'lar tarzı yıldız motorlu, alçak kanatlı tek kişilik uçak (kendi tasarım, işaretsiz nötr boya). Tek 2048² atlas, tek malzeme (renk+normal+orm)
import sys
from kit import *; from ciz import *
from scipy.ndimage import gaussian_filter as gf
AR = KOK + '/ara/'; W = 2048
# --- atlas adaları (piksel): gövde yarısı, kanat üst/alt, yatay kuyruk, dikey kuyruk, kaput, pervane, füze, kabin, küçük hücreler
AD = dict(govde=(8, 8, 2040, 520), ust=(8, 536, 1240, 1096), alt=(8, 1112, 1240, 1672), yatay=(1256, 536, 1720, 840), dikey=(1736, 536, 2040, 900), kaput=(1256, 916, 2040, 1236), pala=(1256, 1252, 1700, 1372), fuze=(1256, 1388, 1880, 1548), kabin=(8, 1688, 760, 2040), motor=(776, 1688, 1128, 2040), kara=(1144, 1688, 1300, 1844), pas=(1316, 1688, 1472, 1844), boya=(1488, 1688, 1644, 1844), acik=(1660, 1688, 1816, 1844), kanatcik=(1896, 1388, 2040, 1532), gobek=(1720, 1252, 1880, 1372), camk=(1832, 1688, 1988, 1844), carkk=(1144, 1860, 1320, 2036))
def uv(ad, a, b): x0, y0, x1, y1 = AD[ad]; return np.stack(np.broadcast_arrays((x0 + 2 + (x1 - x0 - 4) * np.clip(A(a, F8), 0, 1)) / W, (y0 + 2 + (y1 - y0 - 4) * np.clip(A(b, F8), 0, 1)) / W), -1)
ZB, ZS = 3.05, -4.75  # gövde önü (kaput arkası) … kuyruk ucu
# gövde kesitleri: z, yarı en, üst y, alt y, üst üs, alt üs
KES_ = A([(3.05, .60, .60, -.62, 2.0, 2.0), (2.5, .60, .62, -.66, 2.0, 2.05), (1.8, .57, .66, -.70, 2.0, 2.15), (.9, .52, .72, -.71, 2.1, 2.3), (0, .48, .74, -.68, 2.1, 2.3), (-.9, .43, .76, -.60, 1.95, 2.25), (-1.8, .35, .66, -.48, 1.95, 2.15), (-2.7, .26, .54, -.33, 2.0, 2.05), (-3.6, .17, .43, -.16, 2.0, 2.0), (-4.3, .09, .34, .02, 2.0, 2.0), (-4.75, .03, .26, .14, 2.0, 2.0)])
def kes(z):
    from scipy.interpolate import PchipInterpolator as PI; o = np.argsort(KES_[:, 0]); return PI(KES_[o, 0], KES_[o, 1:])(z)
def govde(g, d):
    nz, na = ((30, 13), (13, 7), (6, 4))[d]; zz = ZB + (ZS - ZB) * (np.linspace(0, 1, nz) ** .96); q = kes(zz); t = np.linspace(0, np.pi, na); P = np.zeros((nz, na, 3)); uvv = np.zeros((nz, na, 2))
    for i in range(nz):
        en, us, al, e1, e2 = q[i]; o = (us + al) / 2 + .02; c, s = np.cos(t), np.sin(t); e = np.where(c >= 0, e1, e2); x = en * np.abs(s) ** (2 / e); y = np.where(c >= 0, o + (us - o) * np.abs(c) ** (2 / e), o + (al - o) * np.abs(c) ** (2 / e)); P[i] = np.c_[x, y, np.full(na, zz[i])]
    izgara(g, P, lambda a, b: uv('govde', a, b), A((ZB - zz) / (ZB - ZS)), t / np.pi)
    # alt/üst eksen x=0 tam
def izgara(g, P, f, a, b, ters=False, k=50, kapat=False):
    n, m = P.shape[:2]; i, j = np.meshgrid(np.arange(n - 1), np.arange(m - 1), indexing='ij'); v = (i * m + j).ravel(); F = np.concatenate([np.c_[v, v + m, v + m + 1], np.c_[v, v + m + 1, v + 1]]); F = F if ters else F[:, ::-1]
    AA, BB = np.meshgrid(a, b, indexing='ij'); UV = f(AA, BB).reshape(-1, 2); p = P.reshape(-1, 3); ar = np.linalg.norm(np.cross(p[F[:, 1]] - p[F[:, 0]], p[F[:, 2]] - p[F[:, 0]]), axis=1) > 1e-9; F = F[ar]; g.ek(p, F, UV[F], k=k)
KX = 4.95; KY0, DIH = -.42, np.radians(5.2)
def profil(c, kal, kam=.02):  # c 0(ön)…1(arka) -> yarı kalınlık, kamber
    y = 5 * kal * (.2969 * np.sqrt(c) - .126 * c - .3516 * c ** 2 + .2843 * c ** 3 - .1036 * c ** 4); return y, kam * 4 * c * (1 - c)
def kanat_yer(x):  # x: 0 gövde içi … KX uç -> (ön z, veter)
    s = x / KX; v = 2.35 * (1 - .44 * s) * np.sqrt(np.clip(1 - np.clip((s - .80) / .2, 0, 1) ** 2 * .97, 0, 1)); return 1.42 - .62 * s ** 1.15 - (2.35 * (1 - .44 * s) - v) * .42, v
def kanat(g, d):
    nx, nc = ((15, 10), (7, 5), (4, 3))[d]; xs = np.r_[np.linspace(.30, .8 * KX, nx - (5, 2, 1)[d]), KX * (.8 + .2 * np.sin(np.linspace(0, np.pi / 2, (6, 3, 2)[d]))[1:])]; c = (1 - np.cos(np.linspace(0, np.pi, nc))) / 2
    for yon, ad in ((1, 'ust'), (-1, 'alt')):
        P = np.zeros((len(xs), nc, 3)); UU = np.zeros((len(xs), nc, 2))
        for i, x in enumerate(xs):
            zo, ve = kanat_yer(x); kal = .155 - .065 * x / KX; y, kb = profil(c, kal); P[i] = np.c_[np.full(nc, x), KY0 + np.tan(DIH) * max(0, x - .5) + ve * (kb + yon * y), zo - ve * c]; UU[i] = uv(ad, (x - .3) / (KX - .3), (1.45 - (zo - ve * c)) / 2.45)
        n, m = P.shape[:2]; ii, j = np.meshgrid(np.arange(n - 1), np.arange(m - 1), indexing='ij'); v = (ii * m + j).ravel(); F = np.concatenate([np.c_[v, v + m, v + m + 1], np.c_[v, v + m + 1, v + 1]]); p = P.reshape(-1, 3); ar = np.linalg.norm(np.cross(p[F[:, 1]] - p[F[:, 0]], p[F[:, 2]] - p[F[:, 0]]), axis=1) > 1e-9; F = F[ar]; F = F if yon > 0 else F[:, ::-1]; g.ek(p, F, UU.reshape(-1, 2)[F], k=50)
def yuzgec(g, d, tip):  # yatay (tip 0) ve dikey (tip 1) kuyruk
    nx, nc = ((8, 7), (4, 4), (3, 3))[d]; s = np.sin(np.linspace(0, np.pi / 2, nx)); c = (1 - np.cos(np.linspace(0, np.pi, nc))) / 2; L = (1.72, 1.42)[tip]; ad = ('yatay', 'dikey')[tip]
    for yon in (1, -1):
        if tip and yon < 0: continue
        P = np.zeros((nx, nc, 3)); UU = np.zeros((nx, nc, 2))
        for i, q in enumerate(s):
            ve = (1.18, 1.62)[tip] * (1 - (.38, .46)[tip] * q) * np.sqrt(max(1 - max((q - .72) / .28, 0) ** 2 * .965, 0)); zo = (-3.40, -3.12)[tip] - (.42, .74)[tip] * q - ((1.18, 1.62)[tip] * (1 - (.38, .46)[tip] * q) - ve) * .45; y, _ = profil(c, .10 - .03 * q, 0); zz = zo - ve * c
            if tip == 0: P[i] = np.c_[np.full(nc, .04 + q * L), .30 + yon * ve * y, zz]
            else: P[i] = np.c_[ve * y, np.full(nc, .22 + q * L), zz]
            UU[i] = uv(ad, q, ((-3.38 if tip == 0 else -3.10) - zz) / (1.34, 1.90)[tip])
        n, m = nx, nc; ii, j = np.meshgrid(np.arange(n - 1), np.arange(m - 1), indexing='ij'); v = (ii * m + j).ravel(); F = np.concatenate([np.c_[v, v + m, v + m + 1], np.c_[v, v + m + 1, v + 1]]); p = P.reshape(-1, 3); ar = np.linalg.norm(np.cross(p[F[:, 1]] - p[F[:, 0]], p[F[:, 2]] - p[F[:, 0]]), axis=1) > 1e-9; F = F[ar]; F = F[:, ::-1] if (yon < 0 if tip == 0 else True) else F; g.ek(p, F, UU.reshape(-1, 2)[F], k=50)
def cevir(g, prof, n, ad, T=None, a0=0., a1=2 * np.pi, k=45, vb=None, ub=(0, 1), kesit=None):  # z ekseninde çevirme: prof [(z, r)] arkadan öne DEĞİL, dıştan bakışla önden arkaya
    pr = A(prof, F8); t = np.linspace(a0, a1, n + 1); P = np.zeros((len(pr), n + 1, 3))
    for i, (z, r) in enumerate(pr): P[i] = np.c_[r * np.sin(t), r * np.cos(t), np.full(n + 1, z)]
    if T is not None: P = P @ A(T[0]).T + A(T[1], F8)
    L = np.r_[0, np.cumsum(np.linalg.norm(np.diff(pr, axis=0), axis=1))]; L = L / L[-1] if vb is None else A(vb); izgara(g, P, (lambda a, b: uv(ad, a, ub[0] + (ub[1] - ub[0]) * b)), L, np.linspace(0, 1, n + 1), k=k)
KAPUT = [(2.98, .665), (3.35, .70), (3.75, .695), (4.02, .66), (4.17, .60), (4.20, .55), (4.14, .515), (3.98, .50), (3.72, .50)]
def yari(g, d):  # sol yarı (x≥0): gövde, kanat, kuyruk, kabin, kaput
    govde(g, d); kanat(g, d); yuzgec(g, d, 0); yuzgec(g, d, 1)
    kp = KAPUT if d == 0 else [KAPUT[i] for i in ((0, 2, 4, 6, 8) if d == 1 else (0, 3, 6))]; cevir(g, kp[::-1], (14, 7, 4)[d], 'kaput', (np.eye(3), (0, -.02, 0)), 0, np.pi, vb=[1 - A([p[0] for p in KAPUT]).tolist().index(q[0]) / 8 for q in kp[::-1]])
    # kabin camı: üst kubbe (yarım), çerçeveler dokuda + ince çıta geometri
    zz = A([1.42, 1.08, .72, .30, -.12, -.62, -1.15, -1.62]) if d == 0 else A([1.42, .85, .2, -.7, -1.62]) if d == 1 else A([1.42, .7, -1.62]); hh = np.interp(zz, [-1.62, -1.15, -.62, -.12, .30, .72, 1.08, 1.42], [.02, .20, .34, .42, .44, .41, .24, .0]); ww = np.interp(zz, [-1.62, -1.15, -.3, .72, 1.42], [.10, .25, .33, .32, .26]); na = (7, 4, 3)[d]; t = np.linspace(0, np.pi / 2, na); ta = kes(zz)[:, 1]; P = np.stack([ww[:, None] * np.sin(t) ** .8, ta[:, None] - .10 + (hh[:, None] + .10) * np.cos(t) ** .75, np.repeat(zz[:, None], na, 1)], -1)
    izgara(g, P, lambda a, b: uv('kabin', a, b), (1.42 - zz) / 3.04, t / t[-1], k=40)
    if d == 0:
        for z_ in (.72, .30, -.12, -.62):  # çerçeve çıtaları
            i = int(np.argmin(np.abs(zz - z_))); g.boru(P[i] + A([0, .004, 0]), .013, 4, kapak=(0, 0)); boyat(g, 'boya')
        # kanat dibi dolgusu + iniş takımı kapakları, yağ soğutucu, silah namluları, egzoz, ayna, basamak
        for x_ in (1.55, 1.78): zo, ve = kanat_yer(x_); y_ = KY0 + np.tan(DIH) * (x_ - .5) + .01; g.boru([(x_, y_, zo - .12), (x_, y_, zo + .20)], .030, 7); boyat(g, 'boya'); g.boru([(x_, y_, zo + .1), (x_, y_, zo + .48)], .017, 6); boyat(g, 'kara')
        for i, a in enumerate(np.radians((62, 78, 94, 110, 126, 142))): p = A([.665 * np.sin(a), -.02 + .665 * np.cos(a), 3.02]); n = A([np.sin(a), np.cos(a), 0]); g.boru([p + (0, 0, .12), p + n * .035 + (0, 0, -.02), p + n * .055 + (0, 0, -.20)], .034, 6, kapak=(0, 0)); boyat(g, 'pas'); g.donel([(.0001, 0), (.031, .001)], 6, (eksen(A([0, 0, -1])) @ donX(np.pi / 2), p + n * .055 + A([0, 0, -.185]))); boyat(g, 'kara')
        g.kutu((.95, KY0 - .17, .05), (.34, .12, .62), donZ(.09), .03); boyat(g, 'boya'); g.kutu((.95, KY0 - .175, .365), (.29, .085, .012), donZ(.09), 0); boyat(g, 'kara')
        g.boru([(3.9, KY0 + .32, .80), (3.9, KY0 + .33, 1.55)], .012, 5); boyat(g, 'boya')  # pitot
    if d < 2:  # takım kapağı kabartısı + füze rayları
        for x_ in RAYX: zo, ve = kanat_yer(x_); g.kutu((x_, ray_y(x_) + .05, zo - .62), (.045, .13, .80), None, .008 if d == 0 else 0, at='' if d == 0 else '+y'); boyat(g, 'boya')
RAYX = (2.35, 2.80, 3.25, 3.70)
def ray_y(x): zo, ve = kanat_yer(x); y, kb = profil(A([.33]), .155 - .065 * x / KX); return KY0 + np.tan(DIH) * (x - .5) + ve * (kb[0] - y[0]) - .06
FUZEY = [(s * x, ray_y(x) - .075, kanat_yer(x)[0] - .45) for x in RAYX for s in (1, -1)]
def boyat(g, ad):  # son eklenen parçaya küçük hücre uv'si ver (kutu izdüşümü)
    F = g.f[-1]; P = np.concatenate(g.p)[F]; fn = np.abs(np.cross(P[:, 1] - P[:, 0], P[:, 2] - P[:, 0])).argmax(1)[:, None, None]; q = np.where(fn == 0, P[..., [2, 1]], np.where(fn == 1, P[..., [2, 0]], P[..., [0, 1]])); q = q - q.reshape(-1, 2).min(0); q = q / max(1.0, q.max()); g.u[-1] = uv(ad, q[..., 0], q[..., 1])
def orta(g, d):  # ayna olmayanlar: motor, telsiz direği, kuyruk tekeri
    zm, rm = (3.80, .505) if d < 2 else (4.135, .515); cevir(g, [(zm, .0001), (zm, rm)], (18, 9, 8)[d], 'motor', (np.eye(3), (0, -.02, 0))); U = g.u[-1]; P = np.concatenate(g.p)[g.f[-1]]; g.u[-1] = uv('motor', .5 + P[..., 0] / 1.02, .5 - (P[..., 1] + .02) / 1.02)
    if d == 0:
        for i in range(9):  # silindir başları
            a = i * 2 * np.pi / 9; n = A([np.sin(a), np.cos(a), 0]); c = A([0, -.02, 3.86]); g.boru([c + n * .16, c + n * .47], [.075, .085], 7, kapak=(0, 0), ust=(0, 0, 1)); boyat(g, 'carkk')
            g.boru([c + n * .17 + (0, 0, .10), c + n * .45 + (0, 0, .06)], .012, 4, kapak=(0, 0), ust=(0, 0, 1)); boyat(g, 'acik')
    if d < 2: cevir(g, [(4.20, .06), (4.16, .13), (4.0, .19), (3.82, .21)], (12, 7)[d], 'gobek', (np.eye(3), (0, -.02, 0)))
    if d < 2: g.boru([(0, .82, -1.75), (0, 1.32, -1.95)], [.022, .012], (5, 3)[d], ust=(0, 0, 1)); boyat(g, 'boya')
    if d == 0: g.boru([(0, 1.31, -1.95), (0, 1.60, -4.18)], .004, 3, kapak=(0, 0)); boyat(g, 'kara')
    if d < 2: g.boru([(0, .02, -4.05), (0, -.24, -4.22)], .022, (6, 3)[d], ust=(0, 0, 1)); boyat(g, 'acik'); g.donel([(.02, -.035), (.10, -.03), (.115, 0), (.10, .03), (.02, .035)], (10, 6)[d], (donZ(np.pi / 2), (0, -.26, -4.24))); boyat(g, 'kara')
def pervane(d):  # merkez kökte, z ekseninde döner
    g = Ag(); cevir(g, [(.40, .0001), (.385, .05), (.32, .11), (.20, .165), (.04, .195), (-.06, .20), (-.06, .06)] if d == 0 else [(.40, .0001), (.25, .145), (-.06, .20)], (14, 7, 4)[d], 'gobek', None); n = (9, 4, 2)[d]
    for k in range(3):
        R = donZ(k * 2 * np.pi / 3); r = np.linspace(.14, 1.58, n); ve = np.interp(r, [.14, .30, .75, 1.2, 1.5, 1.58], [.10, .13, .25, .22, .13, .03]); bu = np.interp(r, [.14, .5, 1.58], [1.05, .75, .30]); ka = np.interp(r, [.14, .35, 1.58], [.05, .026, .006])
        for yo in (1, -1):
            cs = A([-.5, -.22, .15, .5]) if d == 0 else A([-.5, 0, .5]) if d == 1 else A([-.5, .5]); y = np.interp(cs, [-.5, -.22, 0, .15, .5], [0, 1, 1, .8, 0]); P = np.zeros((n, len(cs), 3))
            for i in range(n): x = cs * ve[i]; z = yo * y * ka[i]; c, s = np.cos(bu[i]), np.sin(bu[i]); P[i] = np.c_[x * c - z * s, np.full(len(cs), r[i]), x * s + z * c + .06] @ R.T
            izgara(g, P, lambda a, b: uv('pala', a, b), (r - .14) / 1.44, cs + .5, ters=yo < 0, k=60); fj = g.f[-1]; o = len(np.concatenate(g.p)) - n * len(cs); ii = (fj - o) // len(cs) if fj.min() >= o else fj // len(cs); jj = (fj - o) % len(cs) if fj.min() >= o else fj % len(cs); g.u[-1] = uv('pala', (r[ii] - .14) / 1.44, .5 + cs[jj] * ve[ii] / .30)
    return g
def fuze(d, uc=0.):  # +z uçar, kök gövde ortası; boy 1,50 çap .13
    g = Ag(); n = (12, 6, 4)[d]; pr = [(.75, .0001), (.72, .022), (.62, .050), (.50, .072), (.36, .078), (.33, .064), (-.62, .064), (-.66, .055), (-.70, .058), (-.70, .040)] if d == 0 else [(.75, .0001), (.55, .068), (-.68, .062)] if d == 1 else [(.75, .0001), (.5, .07), (-.68, .062)]; cevir(g, pr, n, 'fuze', None, vb=[(.75 - z) / 1.45 for z, r in pr])
    if d == 0: cevir(g, [(-.66, .040), (-.66, .0001)], n, 'kara')
    for k in range(4 if d < 2 else 2):
        R = donZ(k * np.pi / 2 + np.pi / 4); 
        for yo in (1, -1): h = .004 * yo; V = A([(.055, h, -.36), (.20, h, -.52), (.20, h, -.69), (.055, h, -.67)]) @ R.T; F = A([[0, 1, 2], [0, 2, 3]]); g.ek(V, F if yo < 0 else F[:, ::-1], uv('kanatcik', A([.05, .45, .45, .05]), A([.05, .5, .95, .9]))[F if yo < 0 else F[:, ::-1]], k=1, kay=False)
    return g
def cift(f, d):  # yarı + ayna -> birleşik, dikişler kaynaklı
    g = Ag(); f(g, d); P, F, U, M, R, K = g.dizi(); P2 = P * A([-1, 1, 1]); PP = np.concatenate([P, P2]); FF = np.concatenate([F, F[:, ::-1] + len(P)]); UU = np.concatenate([U, U[:, ::-1]]); KK = np.concatenate([K, K]); return PP, FF, UU, KK
def kaynak(P, F, U, K):  # aynı yerdeki köşeleri birleştirip normal hesapla
    _, il, te = np.unique(np.round(P * 1e4).astype(np.int64), axis=0, return_index=True, return_inverse=True); te = te.ravel(); Q = P[il]; F = te[F]; ok = (F[:, 0] != F[:, 1]) & (F[:, 1] != F[:, 2]) & (F[:, 0] != F[:, 2]); F, U, K = F[ok], U[ok], K[ok]; N = normaller(Q, F, K); return [Q[F].reshape(-1, 3), N.reshape(-1, 3), U.reshape(-1, 2)]
def parca_(d, ad): q = parca0(d, ad); return [q[0], q[1], kis(q[0], q[2], (W, W))]
def parca0(d, ad):
    if ad == 'govde': a = cift(yari, d); g = Ag(); orta(g, d); Q = g.dizi(); return kaynak(np.concatenate([a[0], Q[0]]), np.concatenate([a[1], Q[1] + len(a[0])]), np.concatenate([a[2], Q[2]]), np.concatenate([a[3], Q[5]]))
    if ad == 'pervane': Q = pervane(d).dizi(); return kaynak(Q[0], Q[1], Q[2], Q[5])
    Q = fuze(d).dizi(); q = kaynak(Q[0], Q[1], Q[2], Q[5])
    if ad == 'Fuze': return q
    return [np.concatenate([q[0] + A(t) for t in FUZEY]), np.concatenate([q[1]] * 8), np.concatenate([q[2]] * 8)]
PERV = A([0, -.02, 4.20])
def ada(q, ad):  # adanın 3B konum/normal haritası (yarı çözünürlük)
    x0, y0, x1, y1 = AD[ad]; w, h = (x1 - x0) // 2, (y1 - y0) // 2; T = q[2].reshape(-1, 3, 2) * W; o = T.mean(1); s = (o[:, 0] > x0) & (o[:, 0] < x1) & (o[:, 1] > y0) & (o[:, 1] < y1) & (q[0].reshape(-1, 3, 3).mean(1)[:, 0] > -1e-4); T = (T[s] - A([x0, y0])) / A([x1 - x0, y1 - y0]); t, b = tara(T, w, h); m = t >= 0; P = q[0].reshape(-1, 3, 3)[s]; N = q[1].reshape(-1, 3, 3)[s]; p = np.zeros((h, w, 3)); n = np.zeros((h, w, 3)); p[m] = (P[t[m]] * b[m][:, :, None]).sum(1); n[m] = (N[t[m]] * b[m][:, :, None]).sum(1); return genislet(p, m), birim(genislet(n, m))
cz = lambda d, w=.005: np.exp(-(d / w) ** 2)
def boya_():
    C = np.full((1024, 1024, 3), .35); H = np.zeros((1024, 1024)); RO = np.full((1024, 1024), .62); ME = np.zeros((1024, 1024)); G0 = parca_(0, 'govde'); UST, ALT_, AL = renk('676249'), renk('a3a8a3'), renk('94928a')
    def koy(ad, c, h, ro, me): x0, y0, x1, y1 = [v // 2 for v in AD[ad]]; hh, ww = y1 - y0, x1 - x0; C[y0:y1, x0:x1] = c[:hh, :ww]; H[y0:y1, x0:x1] = h[:hh, :ww]; RO[y0:y1, x0:x1] = ro[:hh, :ww]; ME[y0:y1, x0:x1] = me[:hh, :ww]
    def temel(p, alt, ciz_, per, asin):  # ortak boya: solma, kir, sıyrık. alt: 0 üst boya 1 alt boya
        s = p.shape[:2]; q = p.reshape(-1, 3); g1, g2, g3 = (gurultu(q, b, t, 4).reshape(s) for b, t in ((1.3, 11), (.35, 12), (.06, 13))); ak = gurultu(q * A([1, 1, .12]), .09, 14, 3).reshape(s)
        c = karis(UST * (1 - 0) * np.ones((*s, 3)), renk('7d735a'), puruz(.46, .58, g1)); c = karis(c, ALT_, alt); c = c * (.86 + .20 * g2 + .10 * g3)[..., None]; c = karis(c, renk('8f8468'), puruz(.5, .8, g2) * .22); c = c * (1 - .20 * puruz(.52, .78, ak))[..., None]
        c = c * (1 - .44 * np.clip(ciz_, 0, 1) - .16 * np.clip(per, 0, 1))[..., None]; k = gf(ciz_, 3); c = c * (1 - .16 * np.clip(k * 2, 0, 1))[..., None]; sy = puruz(.64, .71, g3 * .5 + g2 * .3 + asin * .42); c = karis(c, AL * (.8 + .3 * g3)[..., None], sy * .9); return c, -ciz_ * 1.0 + per * .55 - sy * .12, np.clip(.60 + .18 * (g2 - .5) - sy * .20, .2, 1), sy * .85
    # gövde
    p, n = ada(G0, 'govde'); x, y, z = np.moveaxis(p, -1, 0); hh, ww = x.shape; v = (np.mgrid[0:hh, 0:ww][0] + .5) / hh; ck = np.zeros((hh, ww)); per = np.zeros((hh, ww))
    for z_ in (2.55, 1.75, 1.0, .25, -.55, -1.35, -2.1, -2.8, -3.45, -4.1): ck += cz(z - z_) * .9; per += sum(cz(z - z_ - o, .006) * cz(((v * hh) % 7) - 3.5, 1.4) for o in (-.022, .022))
    for v_ in (.20, .40, .585, .80): ck += cz((v - v_) * 1.9) * (z < 2.55) * .8; per += cz((v - v_ - .012) * 1.9, .005) * cz(((z * 262) % 8) - 4, 1.5)
    kapi = (np.abs(z - 1.98) < .16) & (np.abs(v - .30) < .055); ck += np.abs(gf(kapi * 1., .8) - gf(kapi * 1., 2.0)) * 2.5; kp2 = (np.abs(z + 1.75) < .22) & (np.abs(v - .48) < .09); ck += np.abs(gf(kp2 * 1., .8) - gf(kp2 * 1., 2.0)) * 2.5
    al = puruz(.02, .12, -.13 + .05 * z * (z < 0) * -1.6 - y + .05 * (gurultu(p.reshape(-1, 3), .5, 21, 3).reshape(hh, ww) - .5)); c, h, ro, me = temel(p, al, ck, per, puruz(2.4, 3.0, z) * .5 + cz(z - .3, .5) * cz(v - .30, .06) * .8)
    ac = np.arctan2(x, y + .02); eg = puruz(.95, 1.10, ac) * puruz(2.60, 2.44, ac) * puruz(3.0, 2.7, z) * np.exp(-np.clip(2.75 - z, 0, 9) / 1.25); c = karis(c, renk('1d1a17'), np.clip(eg * (.55 + .7 * gurultu(p.reshape(-1, 3) * A([1, 1, .1]), .10, 22, 3).reshape(hh, ww)), 0, .86)); yag = puruz(.80, .95, v) * np.exp(-np.clip(3 - z, 0, 9) / 1.6) * puruz(.42, .62, gurultu(p.reshape(-1, 3) * A([1, 1, .06]), .07, 23, 3).reshape(hh, ww)); c = karis(c, renk('2a2119'), yag * .75); koy('govde', c, h, np.clip(ro - yag * .25, .15, 1), me * (1 - eg))
    # kanat
    for ad, al in (('ust', 0.), ('alt', 1.)):
        p, n = ada(G0, ad); x, y, z = np.moveaxis(p, -1, 0); hh, ww = x.shape; zo, ve = kanat_yer(np.clip(x, 0, KX)); vt = np.maximum(ve, .2); o = (zo - z) / vt; ck = np.zeros((hh, ww)); per = ck.copy(); kt = ((x > 2.72) & (x < 4.55) & (o > .745)); fl = ((x > .62) & (x < 2.68) & (o > .775))
        for x_ in (.75, 1.3, 1.95, 2.7, 3.4, 4.05, 4.5): ck += cz(x - x_) * (o < .74) * .8; per += (cz(x - x_ - .022, .006) + cz(x - x_ + .022, .006)) * cz(((z * 262) % 8) - 4, 1.5) * (o < .74)
        for x_ in np.arange(.55, 4.7, .275): per += cz(x - x_, .005) * cz(((z * 262) % 10) - 5, 1.4) * (o < .72) * .6
        for o_ in (.12, .34, .62): ck += cz((o - o_) * vt) * .7; per += cz((o - o_ - .015) * vt, .006) * cz(((x * 262) % 8) - 4, 1.5)
        for m_ in (kt, fl): ck += np.abs(gf(m_ * 1., .8) - gf(m_ * 1., 2.2)) * 3
        kum = kt * cz(((x - 2.7) % .19) - .095, .012) * .5; c, h, ro, me = temel(p, al, ck, per, cz(o - .0, .035) * 1.0 + (cz(x - .75, .22) * puruz(.1, .2, o) * (o < .75) * .50 if al == 0 else 0))
        if al:  # takım yuvası, boş kovan yarıkları, füze isi
            yu = (np.hypot(x - .72, z - .55) < .40) | ((np.abs(z - .62) < .15) & (x > .72) & (x < 2.0)); k_ = np.abs(gf(yu * 1., .8) - gf(yu * 1., 2.4)) * 3.4; c = c * (1 - .6 * np.clip(k_, 0, 1))[..., None]; h = h - k_ - (np.hypot(x - .72, z - .55) < .33) * .4; c = karis(c, renk('23211e'), cz(np.hypot(x - .72, z - .55) - .27, .06) * .55); ko = (np.abs(np.abs(x - 1.665) - .115) < .02) & (np.abs(z - .55 - .2) < .09); c[ko] = .06
            for xr in RAYX: c = karis(c, renk('2b2723'), cz(x - xr, .075) * puruz(.55, .30, z - kanat_yer(xr)[0] + 1.0) * .0 + cz(x - xr, .06) * puruz(.42, .62, o) * .55)
        else:
            for xs in (1.55, 1.78): c = karis(c, renk('26231f'), cz(x - xs, .05) * np.exp(-np.clip(o, 0, 1) * 5) * .6)
        koy(ad, c, h + kum, ro, me)
    for ad in ('yatay', 'dikey'):
        p, n = ada(G0, ad); x, y, z = np.moveaxis(p, -1, 0); hh, ww = x.shape; s = np.abs(x) if ad == 'yatay' else y - .22; L = (1.72, 1.42)[ad == 'dikey']; dm = (-3.98 if ad == 'yatay' else -4.02) - (0 if ad == 'yatay' else .12 * s) - z; ku = dm > 0; ck = cz(dm, .008) * 1.3; per = np.zeros((hh, ww)); kum = ku * cz((s % .17) - .085, .012) * .6
        for k_ in (.25, .55, .85): ck += cz(s - k_ * L) * ~ku * .7; per += cz(s - k_ * L - .02, .006) * cz(((z * 262) % 8) - 4, 1.5) * ~ku
        c, h, ro, me = temel(p, 0. if ad == 'dikey' else .25, ck, per, cz(z + (3.40 if ad == 'yatay' else 3.12) + (.42 if ad == 'yatay' else .74) * s / L, .05) * .9); koy(ad, c, h + kum, ro, me)
    # kaput: yaka, panjur flapları, mandallar, yağ
    p, n = ada(G0, 'kaput'); x, y, z = np.moveaxis(p, -1, 0); hh, ww = x.shape; ac = np.arctan2(x, y + .02); r = np.hypot(x, y + .02); ic = (r < .53) & (z < 4.16) | (z < 3.0) & (r < .55); ck = cz(z - 3.86) + cz(z - 3.30) + (z < 3.30) * cz(((ac / np.pi * 12) % 1 - .5) * .17, .006) + cz(ac - np.pi * .5, .009) * (z > 3.3) + cz(ac - np.pi * .83, .009) * (z > 3.3); per = (cz(z - 3.83, .006) + cz(z - 3.33, .006)) * cz(((ac * 90) % 5) - 2.5, 1.2)
    al = puruz(.02, .12, -.10 - y); c, h, ro, me = temel(p, al, ck, per, cz(z - 4.17, .05) * .9 + cz(z - 3.3, .05) * .4); yg = puruz(.45, .65, gurultu(np.c_[ac.ravel(), z.ravel() * .15, z.ravel() * 0], .10, 31, 3).reshape(hh, ww)) * puruz(1.4, 2.6, ac) * .55; c = karis(c, renk('2a2119'), yg); c = karis(c, renk('4c4a40') * np.ones((hh, ww, 3)), puruz(3.90, 3.93, z) * .55); c[ic] = renk('34332c'); koy('kaput', c, h, np.clip(ro - yg * .2, .2, 1), me * ~ic)
    # kabin camı
    x0, y0, x1, y1 = [k // 2 for k in AD['kabin']]; hh, ww = y1 - y0, x1 - x0; b, a = (np.mgrid[0:hh, 0:ww] + .5) / A([hh, ww])[:, None, None]; zc = 1.42 - a * 3.04; cr = np.zeros((hh, ww))
    for z_ in (1.10, .72, .30, -.12, -.62, -1.12): cr = np.maximum(cr, np.abs(zc - z_) < .024)
    cr = np.maximum.reduce([cr, (b > .90) * 1., (np.abs(b - .47) < .022) * (zc < .74) * 1., (b < .035) * 1., (zc < -1.35) * 1., (zc > 1.36) * 1.]); g = gurultu(np.c_[a.ravel() * 3, b.ravel() * .5, a.ravel() * 0], .35, 41, 3).reshape(hh, ww); cam = karis(renk('1c2426') * np.ones((hh, ww, 3)), renk('5d6c70'), np.clip((1 - b) * .75 + (g - .5) * .5, 0, 1)); cam = karis(cam, renk('14120f'), puruz(.62, .85, b) * .75); kn = gf(cr, .7); cc = karis(cam, UST * .92 * (.85 + .3 * g)[..., None], kn); koy('kabin', cc, kn * .8, .10 + .5 * kn, kn * 0)
    # motor yüzü
    x0, y0, x1, y1 = [k // 2 for k in AD['motor']]; hh, ww = y1 - y0, x1 - x0; Y, X = (np.mgrid[0:hh, 0:ww] + .5) / hh * 2 - 1; r = np.hypot(X, Y); th = np.arctan2(X, -Y); sl = np.cos(th * 9); s_ = puruz(.1, .5, sl) * (r > .3) * (r < .95); yv = .5 + .5 * np.cos(r * 95); cc = karis(renk('16140f') * np.ones((hh, ww, 3)), renk('55504a') * (.45 + .55 * yv)[..., None], s_); cc = karis(cc, renk('6d6a60'), (r < .30) * (.7 + .3 * np.cos(th * 9))); koy('motor', cc, s_ * yv * .6, .55 + 0 * r, .3 * s_)
    # pala: koyu, uçta sarı bant, ön kenar aşınması; göbek
    x0, y0, x1, y1 = [k // 2 for k in AD['pala']]; hh, ww = y1 - y0, x1 - x0; b, a = (np.mgrid[0:hh, 0:ww] + .5) / A([hh, ww])[:, None, None]; g = gurultu(np.c_[a.ravel() * 4, b.ravel() * .5, b.ravel() * 0], .10, 51, 3).reshape(hh, ww); cc = np.ones((hh, ww, 3)) * renk('24231f') * (.8 + .4 * g)[..., None]; cc = karis(cc, renk('a9853a') * (.8 + .3 * g)[..., None], (a > .905) * 1.); sy = puruz(.55, .7, g * .6 + (np.abs(b - .5) * 2) ** 3 * .45 * (a > .3)); cc = karis(cc, AL, sy * .8); koy('pala', cc, -sy * .2, .45 - .1 * sy, sy * .8)
    x0, y0, x1, y1 = [k // 2 for k in AD['gobek']]; hh, ww = y1 - y0, x1 - x0; b, a = (np.mgrid[0:hh, 0:ww] + .5) / A([hh, ww])[:, None, None]; g = gurultu(np.c_[a.ravel(), b.ravel(), b.ravel() * 0], .2, 52, 4).reshape(hh, ww); koy('gobek', UST * .62 * (.75 + .5 * g)[..., None], -cz(a - .62, .02), .5 + 0 * g, puruz(.62, .7, g) * .7)
    # füze: çelik yeşil-gri gövde, koyu kırmızı-kahve burun halkası, is
    x0, y0, x1, y1 = [k // 2 for k in AD['fuze']]; hh, ww = y1 - y0, x1 - x0; b, a = (np.mgrid[0:hh, 0:ww] + .5) / A([hh, ww])[:, None, None]; g = gurultu(np.c_[a.ravel() * 3, b.ravel(), b.ravel() * 0], .16, 61, 4).reshape(hh, ww); cc = np.ones((hh, ww, 3)) * renk('5b5a4c'); cc = karis(cc, renk('77756a'), (a < .30) * 1.); cc = karis(cc, renk('7d3b2a'), (np.abs(a - .155) < .022) * 1.); cc = karis(cc, renk('8d8b80'), (a < .05) * 1.); ck = cz(a - .30, .006) + cz(a - .62, .004) + cz(a - .285, .004); cc = cc * (.78 + .44 * g - 0)[..., None] * (1 - .5 * np.clip(ck, 0, 1))[..., None]; cc = karis(cc, renk('1f1b18'), puruz(.86, 1., a) * .8); koy('fuze', cc, -ck, .55 + .2 * (g - .5), puruz(.6, .7, g) * .6)
    for ad, r_, ro, me in (('kara', '1b1a18', .75, 0.), ('pas', '5a3d2c', .8, .2), ('boya', '625d47', .6, 0.), ('acik', '7d7b74', .45, .7), ('kanatcik', '56554a', .6, .1), ('camk', '222a2c', .1, 0.), ('carkk', '4a463f', .6, .4)):
        x0, y0, x1, y1 = [k // 2 for k in AD[ad]]; hh, ww = y1 - y0, x1 - x0; b, a = (np.mgrid[0:hh, 0:ww] + .5) / hh; g = gurultu(np.c_[a.ravel(), b.ravel(), b.ravel() * 0], .22, len(ad) * 7, 4).reshape(hh, ww); h = .5 * np.cos(a * 95) if ad == 'carkk' else 0 * g; koy(ad, renk(r_) * (.7 + .6 * g + .25 * h)[..., None], h, ro + .2 * (g - .5), np.full((hh, ww), me))
    H = gf(H, .5); gy, gx = np.gradient(H); N = birim(np.stack([-gx * 1.5, gy * 1.5, np.ones_like(H)], -1)); u8 = lambda a: Image.fromarray((np.clip(a, 0, 1) * 255).astype('u1'))
    u8(C).save(AR + 'ucak_d.png'); u8(C).save(AR + 'ucak_d.jpg', quality=92); u8(N * .5 + .5).save(AR + 'ucak_n.png'); u8(N * .5 + .5).save(AR + 'ucak_n.jpg', quality=92); u8(np.stack([np.ones_like(RO), RO, ME], -1)).resize((512, 512), Image.LANCZOS).save(AR + 'ucak_o.jpg', quality=90)
def isikla(L):  # L: {ad:(q,t)} birlikte ışık kapanması
    X = np.concatenate([q[0] + A(t) for q, t in L.values()]); isn = Isin(X, np.arange(len(X)).reshape(-1, 3)); R = {}
    for ad, (q, t) in L.items(): il, te = kaynat(q[0], q[1], q[2]); a = ao(isn, q[0][il] + A(t), q[1][il], 40, .9, kay=.01)[te]; R[ad] = [*q, np.repeat((.42 + .58 * np.clip(a * 1.08, 0, 1))[:, None], 3, 1)]
    return R
if __name__ == '__main__':
    if '-g' not in sys.argv: boya_()
    g = Glb(); m0 = g.malzeme('ucak', *(g.doku(AR + f'ucak_{k}.jpg') for k in 'dno'), 1., 1.); kok = g.dugum('SavasUcagi'); DG = {ad: g.dugum(ad, t=t, ata=kok) for ad, t in (('govde', None), ('pervane', PERV), ('fuzeler', None))}; fk = g.dugum('Fuze'); say = {}; SN = {}
    for d in range(3):
        R = isikla({ad: (parca_(d, ad), PERV if ad == 'pervane' else np.zeros(3)) for ad in DG}); R['Fuze'] = isikla({'Fuze': (parca_(d, 'Fuze'), np.zeros(3))})['Fuze']; SN[d] = R
        for ad, q in R.items(): me, u = g.ag(f'{ad}_LOD{d}', [(*q, m0)]); g.dugum(f'{ad}_LOD{d}', me, ata=DG.get(ad, fk)); say.setdefault(ad, []).append(u)
    X = np.concatenate([SN[0][k][0] + (PERV if k == 'pervane' else 0) for k in DG]); F_ = SN[0]['Fuze'][0]; kt = lambda X: [[round(float(v), 3) for v in X.min(0)], [round(float(v), 3) for v in X.max(0)]]; json.dump(dict(ucgen=say, kutu=kt(X), fkutu=kt(F_), pervane=[float(v) for v in PERV], fuzeler=[[round(float(v), 3) for v in t] for t in FUZEY], namlu=[[s * x, round(float(KY0 + np.tan(DIH) * (x - .5) + .01), 3), round(float(kanat_yer(x)[0] + .48), 3)] for x in (1.55, 1.78) for s in (1, -1)]), open(AR + 'ucak_olcu.json', 'w')); print(say, kt(X), g.yaz(KOK + '/ham/SavasUcagi.glb') // 1024, 'KB')
    ac = lambda f: np.asarray(Image.open(AR + f).convert('RGB'), 'f4') / 255; DK = dict(renk=ac('ucak_d.png'), normal=ac('ucak_n.png')); Lx = [(SN[0][k][0] + (PERV if k == 'pervane' else 0), *SN[0][k][1:], DK) for k in DG]
    im = [ciz(Lx, k, h, 640, 480, f, zemin=-7., gunes=(.5, .7, .5)) for k, h, f in (((8, 4, 9), (0, 0, -.2), 42), ((-6, -4.5, 7), (0, 0, -.2), 42), ((9, 1, -5), (0, 0, -.2), 42), ((3, .8, 7.5), (0, 0, 2), 36), ((-2, 12, 2), (0, 0, -.2), 42), ((3, -2.2, 4.5), (1.8, -.2, .5), 42))]; s = Image.new('RGB', (1920, 960)); [s.paste(q, (i % 3 * 640, i // 3 * 480)) for i, q in enumerate(im)]; s.save(KOK + '/../g/O_ucak_ham.jpg', quality=88)
