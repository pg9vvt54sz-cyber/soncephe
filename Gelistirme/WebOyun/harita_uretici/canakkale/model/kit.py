# SON CEPHE – Çanakkale kiti: ağ (mesh) kurma, ışık kapanması, doku pişirme ve glb yazma araçları (harf O)
import sys, os, json, struct, io
KOK = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..')); sys.path.insert(0, KOK + '/ara/pip')
import numpy as np
from PIL import Image
A = np.array; F8 = np.float64
def birim(v): v = np.asarray(v, F8); n = np.linalg.norm(v, axis=-1, keepdims=True); return v / np.where(n < 1e-12, 1, n)
def donX(a): c, s = np.cos(a), np.sin(a); return A([[1, 0, 0], [0, c, -s], [0, s, c]])
def donY(a): c, s = np.cos(a), np.sin(a); return A([[c, 0, s], [0, 1, 0], [-s, 0, c]])
def donZ(a): c, s = np.cos(a), np.sin(a); return A([[c, -s, 0], [s, c, 0], [0, 0, 1]])
def eksen(d, ust=(0, 1, 0)):  # d yönüne bakan taban: sütunlar (yan, üst, ileri)
    f = birim(d); u = np.asarray(ust, F8)
    if abs(f @ birim(u)) > .97: u = A([0, 0, 1.]) if abs(f[2]) < .9 else A([1., 0, 0])
    s = birim(np.cross(u, f)); return np.stack([s, np.cross(f, s), f], 1)

class Ag:
    """P köşe (n,3) · F üçgen (m,3) · U köşe başına uv (m,3,2) · M malzeme (m) · R renk çarpanı (m,3) (üçgen başına ton)"""
    def __init__(s): s.p, s.f, s.u, s.m, s.r, s.n, s.k = [], [], [], [], [], 0, []; s.per = []
    def ek(s, P, F, U=None, m=0, r=1., T=None, k=60, kay=True):  # T: 4x4 ya da (R, t)
        P = np.asarray(P, F8); F = np.asarray(F, int).reshape(-1, 3)
        if T is not None: P = P @ T[0].T + T[1]
        if len(F) == 0: return s
        q = np.linalg.norm(P[F[:, 0]] - P[F[:, 1]], axis=1); w = np.linalg.norm(P[F[:, 1]] - P[F[:, 2]], axis=1); e = np.linalg.norm(P[F[:, 2]] - P[F[:, 0]], axis=1); iyi = (q > 1e-7) & (w > 1e-7) & (e > 1e-7)
        U = np.zeros((len(F), 3, 2)) if U is None else np.asarray(U, F8)
        if U.ndim == 2: U = U[F]
        mm = np.full(len(F), m) if np.isscalar(m) or np.size(m) == 1 else np.asarray(m); r = np.asarray(r, F8); r = np.broadcast_to(r if r.ndim else np.full(3, r), (len(F), 3)).copy(); F, U, mm, r = F[iyi], U[iyi], mm[iyi].ravel(), r[iyi]
        if kay: _, il, te = np.unique(np.round(P * 1e6).astype(np.int64), axis=0, return_index=True, return_inverse=True); P = P[il]; F = te.ravel()[F]  # çakışan köşeler (kutup, dikiş) birleşir
        s.p.append(P); s.f.append(F + s.n); s.u.append(U); s.m.append(mm); s.r.append(r); s.k.append(np.full(len(F), k, F8)); s.n += len(P); return s
    def topla(s, o, T=None, ayna=False):  # başka ağı ekle
        P, F, U, M, R, K = o.dizi(); 
        if ayna: P = P * A([-1, 1, 1]); F = F[:, ::-1]; U = U[:, ::-1]
        if T is not None: P = P @ T[0].T + T[1]
        s.p.append(P); s.f.append(F + s.n); s.u.append(U); s.m.append(M); s.r.append(R); s.k.append(K); s.n += len(P)
        for q in o.per: s.per.append(dict(q, c=(q['c'] * (A([-1, 1, 1]) if ayna else 1)) @ (T[0].T if T else np.eye(3)) + (T[1] if T else 0), n=(q['n'] * (A([-1, 1, 1]) if ayna else 1)) @ (T[0].T if T else np.eye(3)), ayna=ayna ^ q.get('ayna', False)))
        return s
    def dizi(s):
        if not s.p: return np.zeros((0, 3)), np.zeros((0, 3), int), np.zeros((0, 3, 2)), np.zeros(0, int), np.zeros((0, 3)), np.zeros(0)
        r = (np.concatenate(s.p), np.concatenate(s.f), np.concatenate(s.u), np.concatenate(s.m), np.concatenate(s.r), np.concatenate(s.k)); s.p, s.f, s.u, s.m, s.r, s.k = [r[0]], [r[1]], [r[2]], [r[3]], [r[4]], [r[5]]; return r
    @property
    def ucgen(s): return sum(len(f) for f in s.f)
    def tasi(s, R=None, t=(0, 0, 0)): P = s.dizi()[0]; s.p = [(P if R is None else P @ R.T) + A(t, F8)]; return s
    # ---------------------------------------------------------------- temel parçalar
    def cokgen(s, P, F, **k): return s.ek(P, F, **k)
    def tomar(s, halkalar, kapak=(1, 1), kapali=True, U=None, **k):  # aynı sayıda noktalı halkalardan gövde
        H = np.asarray(halkalar, F8); a, b = H.shape[:2]; P = H.reshape(-1, 3); F = []
        for i in range(a - 1):
            for j in range(b if kapali else b - 1): q = (j + 1) % b; F += [[i * b + j, i * b + q, (i + 1) * b + q], [i * b + j, (i + 1) * b + q, (i + 1) * b + j]]
        n0 = len(F)
        if kapak[0]: F += [[0, j + 1, j] for j in range(1, b - 1)]
        if kapak[1]: o = (a - 1) * b; F += [[o, o + j, o + j + 1] for j in range(1, b - 1)]
        return s.ek(P, F, U, **k)
    def donel(s, prof, n=16, T=None, ac=None, kapak=(0, 0), bas=0., **k):  # prof: [(r, y)] alttan üste; y ekseni çevresinde
        an = bas + (np.arange(n) * 2 * np.pi / n if ac is None else np.linspace(ac[0], ac[1], n + 1)); H = [[(r * np.sin(a), y, r * np.cos(a)) for a in an] for r, y in prof]
        return s.tomar(H, kapak, ac is None, T=T, **k)
    def kutu(s, c, b, R=None, pah=.0, at='', **k):  # merkez, boy (x,y,z), pah: kenar kırma, at: atılacak yüzler "+x-y"
        h = A(b, F8) / 2; T = (np.eye(3) if R is None else R, A(c, F8)); yuz = {'+x': 0, '-x': 1, '+y': 2, '-y': 3, '+z': 4, '-z': 5}; atla = {yuz[at[i:i + 2]] for i in range(0, len(at), 2)}
        if pah <= 0:
            P = A([[x, y, z] for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]) * h; Q = [[4, 6, 7, 5], [0, 1, 3, 2], [2, 3, 7, 6], [0, 4, 5, 1], [1, 5, 7, 3], [0, 2, 6, 4]]; F = []
            for i, q in enumerate(Q):
                if i not in atla: F += [[q[0], q[1], q[2]], [q[0], q[2], q[3]]]
            return s.ek(P, F, T=T, **k)
        P, F, idx = [], [], {}
        for a in range(3):
            for sg in (-1, 1):
                for u in (-1, 1):
                    for v in (-1, 1): e = [0, 0, 0]; e[a] = sg * h[a]; b1, b2 = (a + 1) % 3, (a + 2) % 3; e[b1] = u * (h[b1] - pah); e[b2] = v * (h[b2] - pah); idx[a, sg, u, v] = len(P); P.append(e)
        def dort(q, n):
            p = A([P[i] for i in q]); 
            if np.cross(p[1] - p[0], p[2] - p[0]) @ n < 0: q = q[::-1]
            F.extend([[q[0], q[1], q[2]], [q[0], q[2], q[3]]])
        for a in range(3):
            for sg in (-1, 1):
                if a * 2 + (0 if sg > 0 else 1) in atla: continue
                n = np.zeros(3); n[a] = sg; dort([idx[a, sg, -1, -1], idx[a, sg, 1, -1], idx[a, sg, 1, 1], idx[a, sg, -1, 1]], n)
        for a in range(3):  # kenarlar: a ekseni boyunca
            b1, b2 = (a + 1) % 3, (a + 2) % 3
            for u in (-1, 1):
                for v in (-1, 1):
                    f1, f2 = b1 * 2 + (0 if u > 0 else 1), b2 * 2 + (0 if v > 0 else 1)
                    if f1 in atla or f2 in atla: continue
                    n = np.zeros(3); n[b1] = u; n[b2] = v  # b1 yüzü: anahtar (b1,u, b2 işareti v, a işareti) ; b2 yüzü: (b2,v, a işareti, b1 işareti u)
                    dort([idx[b1, u, v, -1], idx[b1, u, v, 1], idx[b2, v, 1, u], idx[b2, v, -1, u]], n)
        for x in (-1, 1):
            for y in (-1, 1):
                for z in (-1, 1):
                    if (0 if x > 0 else 1) in atla or 2 + (0 if y > 0 else 1) in atla or 4 + (0 if z > 0 else 1) in atla: continue
                    t = [idx[0, x, y, z], idx[1, y, z, x], idx[2, z, x, y]]; p = A([P[i] for i in t]); F.append(t if np.cross(p[1] - p[0], p[2] - p[0]) @ A([x, y, z]) > 0 else t[::-1])
        return s.ek(P, F, T=T, **k)
    def plaka(s, V, t=.018, c=.006, percin=None, taban=True, **k):  # dışbükey çokgen zırh plakası; V saat yönü tersine (dıştan). percin=(aralık, içeri, r)
        V = A(V, F8); n = birim(np.cross(V[1] - V[0], V[2] - V[0])); m = len(V); I = []
        for i in range(m):  # c kadar içeri kaydırılmış köşe
            a, b, d = V[i - 1], V[i], V[(i + 1) % m]; e1, e2 = birim(b - a), birim(d - b); m1, m2 = np.cross(n, e1), np.cross(n, e2); I.append((b, m1, m2))
        ic = lambda q: A([b + (m1 + m2) * q / max(.3, 1 + m1 @ m2) for b, m1, m2 in I])
        d = k.pop('d', 0)
        if d == 0 and c > 0: P = np.concatenate([ic(c) + n * t, V + n * (t - c), V - n * .002]); hal = 2
        else: P = np.concatenate([V + n * t, V - n * .002]); hal = 1
        F = [[0, i, i + 1] for i in range(1, m - 1)]
        for h in range(hal):
            for i in range(m): j = (i + 1) % m; a, b = h * m, (h + 1) * m; F += [[a + i, b + i, b + j], [a + i, b + j, a + j]]
        s.ek(P, F, **k)
        if percin:
            ar, ice, r = percin; Q = ic(ice) + n * t
            for i in range(m):
                a, b = Q[i], Q[(i + 1) % m]; L = np.linalg.norm(b - a); q = max(1, int(round(L / ar)))
                for j in range(q): s.percin(a + (b - a) * j / q, n, r)
        return s
    def percin(s, c, n, r=.012, h=None): s.per.append(dict(c=A(c, F8), n=birim(n), r=r, h=h or r * .62)); return s
    def boru(s, yol, r, n=8, kapak=(1, 1), ust=(0, 1, 0), **k):  # noktalar boyunca boru; r sayı ya da liste
        Y = A(yol, F8); m = len(Y); r = np.broadcast_to(r, (m,)); H = []; t = birim(np.gradient(Y, axis=0)); u = A(ust, F8); kapali = np.linalg.norm(Y[0] - Y[-1]) < 1e-6
        if kapali: t[0] = t[-1] = birim(Y[1] - Y[-2])
        if abs(t[0] @ birim(u)) > .95: u = A([1., 0, 0])
        for i in range(m):
            a = birim(np.cross(u, t[i])); b = np.cross(t[i], a); u = b; an = np.arange(n) * 2 * np.pi / n; H.append(Y[i] + r[i] * (np.cos(an)[:, None] * a + np.sin(an)[:, None] * b))
        return s.tomar(H, (0, 0) if kapali else kapak, **k)
    def yol2b(s, C, L, T=None, pah=0, **k):  # 2B çokgeni (x,y) L boyunca z'de çek
        C = A(C, F8); m = len(C); H = [np.c_[C, np.full(m, z)] for z in (-L / 2, L / 2)]; return s.tomar(H, (1, 1), T=T, **k)

def normaller(P, F, K):  # köşe-köşe (corner) normalleri: alan ağırlıklı, K derece eşikli
    a, b, c = P[F[:, 0]], P[F[:, 1]], P[F[:, 2]]; fn = np.cross(b - a, c - a); al = np.linalg.norm(fn, axis=1); bn = fn / np.maximum(al, 1e-14)[:, None]; N = np.repeat(bn[:, None], 3, 1)
    kv = F.ravel(); s = np.argsort(kv, kind='stable'); kv = kv[s]; sin = np.flatnonzero(np.r_[True, kv[1:] != kv[:-1], True]); fi = s // 3; ki = s % 3; ck = np.cos(np.radians(K))
    for i in range(len(sin) - 1):
        x = slice(sin[i], sin[i + 1]); f = fi[x]
        if len(f) < 2: continue
        n = bn[f]; W = (n @ n.T) >= ck[f][:, None] - 1e-6; o = W @ (n * al[f][:, None]); N[f, ki[x]] = birim(o)
    return N

def percinle(g, n=5):  # perçin listesini gerçek geometriye çevirir (n üçgen, kubbe normalli). Dönen: P,F,N, sahip
    L = g.per; 
    if not L: return np.zeros((0, 3)), np.zeros((0, 3), int), np.zeros((0, 3, 3)), []
    C = A([q['c'] for q in L]); N = A([q['n'] for q in L]); R = A([q['r'] for q in L]); H = A([q['h'] for q in L]); ref = np.where(np.abs(N[:, 1:2]) > .9, [[1., 0, 0]], [[0, 1., 0]]); X = birim(np.cross(ref, N)); Y = np.cross(N, X); an = np.arange(n) * 2 * np.pi / n + .3
    hal = X[:, None] * np.cos(an)[None, :, None] + Y[:, None] * np.sin(an)[None, :, None]; tb = C[:, None] + hal * R[:, None, None]; te = C + N * H[:, None]; P = np.concatenate([tb, te[:, None]], 1).reshape(-1, 3); m = n + 1; i = np.arange(n); F0 = np.c_[i, (i + 1) % n, np.full(n, n)]
    F = (F0[None] + np.arange(len(L))[:, None, None] * m).reshape(-1, 3); nk = birim(hal * .74 + N[:, None] * .62); NN = np.concatenate([nk, N[:, None]], 1).reshape(-1, 3); return P, F, NN[F], np.repeat(np.arange(len(L)), n)

class Isin:  # Embree ile ışın denetimi
    def __init__(s, P, F):
        from embreex import rtcore_scene as rs; from embreex.mesh_construction import TriangleMesh
        s.sc = rs.EmbreeScene(); s.T = np.asarray(P, 'f4')[F]; s.m = TriangleMesh(s.sc, s.T)
    def uzak(s, o, d): return s.sc.run(np.asarray(o, 'f4'), np.asarray(d, 'f4'), query='DISTANCE')
    def vur(s, o, d): r = s.sc.run(np.asarray(o, 'f4'), np.asarray(d, 'f4'), output=1); return r['primID'], r['tfar'], r['u'], r['v']
def kure(n, tohum=0):  # yarımküre (kosinüs ağırlıklı) örnek yönleri, z yukarı
    i = np.arange(n) + .5; r = np.sqrt(i / n); a = i * 2.399963 + tohum; return np.stack([r * np.cos(a), r * np.sin(a), np.sqrt(1 - r * r)], 1)
def ao(isin, P, N, n=32, menzil=1.0, kay=.004, zemin=None, guc=1.):  # 0 kapalı … 1 açık; uzak engel daha az karartır
    P = np.asarray(P, F8); N = birim(N); ref = np.where(np.abs(N[:, 2:3]) > .9, [[1., 0, 0]], [[0, 0, 1.]]); X = birim(np.cross(ref, N)); Y = np.cross(N, X); K = kure(n); top = np.zeros(len(P)); o = P + N * kay; rs = np.random.RandomState(1).rand(len(P)) * 6.283
    cx, sx = np.cos(rs), np.sin(rs)
    for k in K:
        kx, ky = k[0] * cx - k[1] * sx, k[0] * sx + k[1] * cx; d = X * kx[:, None] + Y * ky[:, None] + N * k[2]; t = np.asarray(isin.uzak(o, d), F8); t = np.where((t <= 0) | (t > 1e6), 1e9, t)
        if zemin is not None: tz = np.where(d[:, 1] < -1e-4, (zemin - o[:, 1]) / np.minimum(d[:, 1], -1e-4), 1e9); t = np.minimum(t, np.where(tz > 0, tz, 1e9))
        top += np.clip(t / menzil, 0, 1) ** .6
    return (top / n) ** guc

# -------------------------------------------------------------------- fotoğraf dokuları
_D = {}
def foto(ad, boy=None):  # sRGB 0..1
    k = (ad, boy)
    if k not in _D: im = Image.open(KOK + '/indir/' + ad).convert('RGB'); im = im.resize((boy, boy), Image.LANCZOS) if boy and im.size[0] != boy else im; _D[k] = np.asarray(im, 'f4') / 255
    return _D[k]
def ornek(T, u, v):  # sarmalı çift doğrusal örnek; u,v tekrar birimi
    h, w = T.shape[:2]; x = (np.asarray(u) % 1) * w - .5; y = (np.asarray(v) % 1) * h - .5; x0 = np.floor(x).astype(int); y0 = np.floor(y).astype(int); fx = (x - x0)[..., None]; fy = (y - y0)[..., None]; g = lambda a, b: T[b % h, a % w]
    return (g(x0, y0) * (1 - fx) + g(x0 + 1, y0) * fx) * (1 - fy) + (g(x0, y0 + 1) * (1 - fx) + g(x0 + 1, y0 + 1) * fx) * fy
def uclu(T, P, N, boy, kay=0., kes=4.):  # üç düzlemden izdüşüm (triplanar), boy: metre / tekrar
    w = np.abs(N) ** kes; w /= w.sum(1, keepdims=True); q = P / boy + kay; return ornek(T, q[:, 2], -q[:, 1]) * w[:, :1] + ornek(T, q[:, 0], q[:, 2]) * w[:, 1:2] + ornek(T, q[:, 0] + .37, -q[:, 1]) * w[:, 2:3]
_G = {}
def gurultu(P, boy, tohum=0, okt=3):  # 3B yumuşak gürültü 0..1
    top = 0; ag = 0; P = np.asarray(P, F8)
    for o in range(okt):
        if (tohum, o) not in _G: _G[tohum, o] = np.random.RandomState(tohum * 31 + o + 7).rand(32, 32, 32)
        G = _G[tohum, o]; q = P / boy * 2 ** o + 11.3 * (o + 1); i = np.floor(q).astype(int); f = q - i; f = f * f * (3 - 2 * f); r = 0
        for a in (0, 1):
            for b in (0, 1):
                for c in (0, 1): r = r + G[(i[:, 0] + a) % 32, (i[:, 1] + b) % 32, (i[:, 2] + c) % 32] * (f[:, 0] if a else 1 - f[:, 0]) * (f[:, 1] if b else 1 - f[:, 1]) * (f[:, 2] if c else 1 - f[:, 2])
        top = top + r * .5 ** o; ag += .5 ** o
    return top / ag
def puruz(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def renk(h): return A([int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)])
def karis(a, b, t): t = np.asarray(t)[..., None]; return a * (1 - t) + b * t
def gri(c): return c @ A([.3, .59, .11])

# -------------------------------------------------------------------- uv uzayında tarama
def tara(U, W, H):  # U (m,3,2) 0..1, v yukarı DEĞİL (gltf: v aşağı). Dönen: üçgen no (H,W), ağırlıklar (H,W,3)
    T = np.full((H, W), -1, int); B = np.zeros((H, W, 3), 'f4'); X = U * A([W, H]) - .5
    for i in range(len(U)):
        a, b, c = X[i]; x0, y0 = np.floor(X[i].min(0)).astype(int); x1, y1 = np.ceil(X[i].max(0)).astype(int); x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, W - 1), min(y1, H - 1); D = (b[0] - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (b[1] - a[1])
        if abs(D) < 1e-9 or x1 < x0 or y1 < y0: continue
        xs = np.arange(x0, x1 + 1)[None]; ys = np.arange(y0, y1 + 1)[:, None]; w1 = ((xs - a[0]) * (c[1] - a[1]) - (c[0] - a[0]) * (ys - a[1])) / D; w2 = ((b[0] - a[0]) * (ys - a[1]) - (xs - a[0]) * (b[1] - a[1])) / D; w0 = 1 - w1 - w2; e = -1e-4
        ic = (w0 >= e) & (w1 >= e) & (w2 >= e)
        if not ic.any(): continue
        t = T[y0:y1 + 1, x0:x1 + 1]; t[ic] = i; bb = B[y0:y1 + 1, x0:x1 + 1]; bb[ic] = np.stack(np.broadcast_arrays(w0, w1, w2), -1)[ic]
    return T, B
def genislet(D, dolu, n=12):  # ada kenarlarını dışa yayar (mip taşması olmasın); kalan boşluğa en yakın renk
    from scipy.ndimage import distance_transform_edt as edt; ix = edt(~dolu, return_distances=False, return_indices=True); return D[ix[0], ix[1]]

# -------------------------------------------------------------------- glb yazma
def kaynat(P, N, U, C=None, ek=None):  # köşe-köşe dizilerinden dizinli ağ
    n = len(P); K = [np.round(P * 2e4), np.round(N * 200), np.round(U * 16384)] + ([np.round(C * 255)] if C is not None else []) + ([np.round(e * 2e4) for e in ek] if ek else []); K = np.concatenate(K, 1).astype(np.int64); _, il, ters = np.unique(K, axis=0, return_index=True, return_inverse=True); return il, ters.ravel()
class Glb:
    def __init__(s): s.b = b''; s.j = dict(asset=dict(version='2.0', generator='SON CEPHE O kiti'), scene=0, scenes=[dict(nodes=[])], nodes=[], meshes=[], accessors=[], bufferViews=[], materials=[], textures=[], images=[], samplers=[dict(magFilter=9729, minFilter=9987, wrapS=10497, wrapT=10497)])
    def gorus(s, d, hedef=None):
        while len(s.b) % 4: s.b += b'\0'
        v = dict(buffer=0, byteOffset=len(s.b), byteLength=len(d)); 
        if hedef: v['target'] = hedef
        s.b += d; s.j['bufferViews'].append(v); return len(s.j['bufferViews']) - 1
    def er(s, a, tip, ct, hedef=None, norm=False, mm=False):
        e = dict(bufferView=s.gorus(a.tobytes(), hedef), componentType=ct, count=len(a), type=tip)
        if norm: e['normalized'] = True
        if mm: e['min'] = [float(x) for x in a.min(0)]; e['max'] = [float(x) for x in a.max(0)]
        s.j['accessors'].append(e); return len(s.j['accessors']) - 1
    def doku(s, dosya):
        d = open(dosya, 'rb').read(); s.j['images'].append(dict(bufferView=s.gorus(d), mimeType={'jpg': 'image/jpeg', 'png': 'image/png', 'webp': 'image/webp'}[dosya.split('.')[-1]], name=os.path.basename(dosya).split('.')[0])); s.j['textures'].append(dict(source=len(s.j['images']) - 1, sampler=0)); return len(s.j['textures']) - 1
    def malzeme(s, ad, renk=None, normal=None, orm=None, pur=.9, metal=0., kes=None, cift=False, isik=None, guc=1., taban=None, saydam=False):
        p = dict(roughnessFactor=pur, metallicFactor=metal)
        if renk is not None: p['baseColorTexture'] = dict(index=renk)
        if taban: p['baseColorFactor'] = taban
        if orm is not None: p['metallicRoughnessTexture'] = dict(index=orm)
        m = dict(name=ad, pbrMetallicRoughness=p)
        if normal is not None: m['normalTexture'] = dict(index=normal, scale=guc)
        if kes: m['alphaMode'] = 'MASK'; m['alphaCutoff'] = kes
        if cift: m['doubleSided'] = True
        if saydam: m['alphaMode'] = 'BLEND'
        if isik: m['emissiveFactor'] = isik[0]; 
        if isik and isik[1] is not None: m['emissiveTexture'] = dict(index=isik[1])
        s.j['materials'].append(m); return len(s.j['materials']) - 1
    def ag(s, ad, L, hedefler=None):  # L: [(P, N, U, C|None, malzeme no, [morph kayması])] köşe-köşe (3m,.)
        pr = []; top = 0
        for q in L:
            P, N, U, C, m = q[:5]; mor = q[5] if len(q) > 5 else None
            if len(P) == 0: continue
            if C is not None: _, ko = kaynat(P, N, U, None, mor); say = np.maximum(np.bincount(ko), 1); C = np.stack([np.bincount(ko, C[:, i]) / say for i in range(3)], -1)[ko]; C = np.round(C * 42.5) / 42.5  # aynı köşenin ışık kapanması ortak: az köşe
            il, ix = kaynat(P, N, U, C, mor); top += len(ix) // 3; at = dict(POSITION=s.er(P[il].astype('<f4'), 'VEC3', 5126, 34962, mm=True), NORMAL=s.er(birim(N[il]).astype('<f4'), 'VEC3', 5126, 34962), TEXCOORD_0=s.er(U[il].astype('<f4'), 'VEC2', 5126, 34962))
            if C is not None: c4 = np.c_[np.clip(C[il], 0, 1), np.ones(len(il))]; at['COLOR_0'] = s.er(np.round(c4 * 255).astype('u1'), 'VEC4', 5121, 34962, True)
            e = dict(attributes=at, indices=s.er(ix.astype('<u2' if len(il) < 65535 else '<u4'), 'SCALAR', 5123 if len(il) < 65535 else 5125, 34963), material=m)
            if mor: e['targets'] = [dict(POSITION=s.er(x[il].astype('<f4'), 'VEC3', 5126, 34962, mm=True)) for x in mor]
            pr.append(e)
        s.j['meshes'].append(dict(name=ad, primitives=pr)); return len(s.j['meshes']) - 1, top
    def dugum(s, ad, mesh=None, t=None, ata=None, ek=None, q=None):
        n = dict(name=ad)
        if mesh is not None: n['mesh'] = mesh
        if t is not None: n['translation'] = [float(x) for x in t]
        if q is not None: n['rotation'] = [float(x) for x in q]
        if ek: n['extras'] = ek
        s.j['nodes'].append(n); i = len(s.j['nodes']) - 1
        if ata is None: s.j['scenes'][0]['nodes'].append(i)
        else: s.j['nodes'][ata].setdefault('children', []).append(i)
        return i
    def yaz(s, yol):
        while len(s.b) % 4: s.b += b'\0'
        j = {k: v for k, v in s.j.items() if v != []}; j['buffers'] = [dict(byteLength=len(s.b))]; t = json.dumps(j, separators=(',', ':'), ensure_ascii=False).encode(); t += b' ' * (-len(t) % 4)
        open(yol, 'wb').write(struct.pack('<4sII', b'glTF', 2, 28 + len(t) + len(s.b)) + struct.pack('<I4s', len(t), b'JSON') + t + struct.pack('<I4s', len(s.b), b'BIN\0') + s.b); return os.path.getsize(yol)
def dongu(P, F, U): return P[F].reshape(-1, 3), U.reshape(-1, 2)

def kis(P, U, wh, ES=2., HD=1.9):  # pişmiş atlaslarda: 2 katı aşan üçgenin uv'sini kendi merkezi çevresinde yoğun eksende kısar; çökmüş olanı küçük izotrop yama yapar
    X, W = P.reshape(-1, 3, 3), U.reshape(-1, 3, 2) * A(wh, F8); e1, e2 = X[:, 1] - X[:, 0], X[:, 2] - X[:, 0]; L = np.maximum(np.linalg.norm(e1, axis=1), 1e-12); x = e1 / L[:, None]; n = np.cross(e1, e2); al = np.linalg.norm(n, axis=1) / 2; y = np.cross(n / np.maximum(2 * al, 1e-14)[:, None], x); a = (e2 * x).sum(1); h = np.maximum((e2 * y).sum(1), 1e-9); u1, u2 = W[:, 1] - W[:, 0], W[:, 2] - W[:, 0]; c0 = u1 / L[:, None]; J = np.stack([c0, (u2 - c0 * a[:, None]) / h[:, None]], 2); q, s, v = np.linalg.svd(J); med = np.median(s[:, 1][al > 0]); k = np.flatnonzero((s[:, 0] > ES * np.maximum(s[:, 1], 1e-9)) & (al > 1e-10) & (s[:, 0] > 1e-3))
    if len(k):
        s2 = np.maximum(s[k, 1], np.minimum(s[k, 0] / 3, med * .25)); y_ = np.stack([np.minimum(s[k, 0], HD * s2), s2], 1); J2 = (q[k] * y_[:, None, :]) @ v[k]; m = X[k].mean(1); d = X[k] - m[:, None]; lo = np.stack([np.einsum('ijk,ik->ij', d, x[k]), np.einsum('ijk,ik->ij', d, y[k])], 2); W = W.copy(); W[k] = W[k].mean(1)[:, None] + np.einsum('iab,ijb->ija', J2, lo)
    return (W / A(wh, F8)).reshape(-1, 2)
