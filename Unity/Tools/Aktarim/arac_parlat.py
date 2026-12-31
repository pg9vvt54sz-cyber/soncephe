#!/usr/bin/env python3
"""Araçların boyası, kaportası ve camı: lekeli doku yerine temiz parlak boya, yumrusu alınmış kaporta, gövdedeki pencereye oturan cam.
Kaynak her zaman TEMEL kaydındaki özgün dosyalardır (yeniden çalıştırılabilir, üst üste binmez). Sonunda arac_ic_kesim.py kendiliğinden çalışır.
  python3 arac_parlat.py [araç…]      (numpy, scipy, pillow gerekir)"""
import io, json, os, struct, subprocess, sys, colorsys, numpy as np
from PIL import Image
from scipy import ndimage as nd
from scipy.spatial import cKDTree
import arac_ic_kesim as K, arac_parca as PR
TEMEL = 'd4f82aacf236dfdeb81890bf5db6ec8de73bbc51'; KOK = K.KOK; A = KOK + '/Arac/'; DEPO = subprocess.check_output(['git', '-C', KOK, 'rev-parse', '--show-toplevel'], text=True).strip()
# ton: boyanın dokudaki renk tonu (derece, sapma), doy: en az doygunluk, par: en az-en çok parlaklık; renk: yeni boya (sRGB), met/puz: metalik ve parlaklık
AYAR = {
    'Toros':       dict(ton=(42, 30), doy=(0, .22), par=(.62, 1), renk=(222, 220, 212), met=.0, puz=.93),
    'SporAraba':   dict(ton=(0, 20), doy=(.34, 1), par=(.30, 1), renk=(196, 10, 18), met=.28, puz=.94),
    'Hatchback':   dict(ton=(229, 26), doy=(.24, 1), par=(.30, 1), renk=(12, 56, 205), met=.30, puz=.94),
    'UstuAcikBuz': dict(ton=(209, 16), doy=(.50, 1), par=(.42, 1), renk=(28, 138, 222), met=.28, puz=.94),
    'UstuAcikGun': dict(ton=(22, 14), doy=(.62, 1), par=(.45, 1), renk=(255, 98, 6), met=.22, puz=.94, jant=1),
    'TaksiKlasik': dict(ton=(48, 13), doy=(.60, 1), par=(.50, 1), renk=(255, 190, 0), met=.05, puz=.93),
    'TaksiLuks':   dict(ton=None, doy=(0, .22), par=(.24, .72), renk=(16, 19, 26), met=.35, puz=.95),
}
AYAR['Taksi'] = AYAR['Toros']
# eski dokuda kirli, ezik görünen ama düz boya olması gereken bölgeler: |x|, y, z aralığı
TEMIZ = {'SporAraba': [((.6, 2), (.42, .82), (-.2, .72)), ((0, .75), (.86, 2), (-2.05, -1.70)), ((0, .80), (.70, 2), (1.25, 1.95))], 'UstuAcikGun': [((0, .58), (.70, 2), (.98, 1.75)), ((.6, 2), (.45, .86), (-.5, .7))], 'Hatchback': [((.6, 2), (.35, 1.0), (-1.3, .75))], 'UstuAcikBuz': [((0, .75), (.70, 2), (1.15, 2.15))], 'TaksiLuks': [((.24, .9), (1.33, 2), (-1.6, .9)), ((0, .9), (1.33, 2), (-1.6, .15))], 'Toros': [((0, .72), (.72, 2), (1.25, 1.98)), ((0, .72), (.78, 2), (-2.05, -1.40)), ((.6, 2), (.36, .62), (1.32, 1.72))]}
TEMIZ['Taksi'] = TEMIZ['Toros']

def temel(yol):
    return subprocess.check_output(['git', '-C', DEPO, 'show', TEMEL + ':' + os.path.relpath(yol, DEPO)])
def glb(b):
    n = struct.unpack('<I', b[12:16])[0]; return json.loads(b[20:20 + n]), bytearray(b[28 + n:])
def maske(rgb, a):
    f = rgb.astype(float) / 255; mx, mn = f.max(2), f.min(2); d = mx - mn; s = np.where(mx > 0, d / np.maximum(mx, 1e-6), 0); r, g, b = f[..., 0], f[..., 1], f[..., 2]
    h = np.where(mx == r, (g - b) / np.maximum(d, 1e-6) % 6, np.where(mx == g, (b - r) / np.maximum(d, 1e-6) + 2, (r - g) / np.maximum(d, 1e-6) + 4)) * 60
    m = (s >= a['doy'][0]) & (s <= a['doy'][1]) & (mx >= a['par'][0]) & (mx <= a['par'][1])
    if a['ton']: q = np.abs((h - a['ton'][0] + 180) % 360 - 180) <= a['ton'][1]; m &= q | ((s < .05) if a['doy'][0] == 0 else False)
    m = nd.binary_opening(m, iterations=1); return kapat(m, 60)
def kapat(m, n):   # içinde kalan küçük lekeler boya sayılır
    e, k = nd.label(~m); s = nd.sum(~m, e, range(1, k + 1)); return m | np.isin(e, 1 + np.nonzero(s < n)[0])

def kaynak(P):   # konumu aynı köşeler tek düğüm
    q = np.round(P / 2e-4).astype(np.int64); _, i = np.unique(q, axis=0, return_inverse=True); return i.reshape(-1)
def birles(V, W, uz=.0035):
    E = np.sort(np.concatenate([W[:, [0, 1]], W[:, [1, 2]], W[:, [2, 0]]]), 1); u, c = np.unique(E[E[:, 0] != E[:, 1]], axis=0, return_counts=True); d = np.unique(u[c == 1]); X = np.zeros((W.max() + 1, 3)); X[W.reshape(-1)] = V[:, :, :3].reshape(-1, 3); t = cKDTree(X[d]); at = np.arange(len(X))
    def bul(i):
        while at[i] != i: i = at[i]
        return i
    bag = {tuple(x) for x in u}
    for a, b in sorted(t.query_pairs(uz), key=lambda q: np.linalg.norm(X[d[q[0]]] - X[d[q[1]]])):
        a, b = bul(d[a]), bul(d[b])
        if a != b and np.linalg.norm(X[a] - X[b]) < uz: at[b] = a
    k = np.array([bul(i) for i in range(len(X))]); _, z = np.unique(k, return_inverse=True); return z[W]
def duzelt(X, F, boya, tur=22, esik=.85):
    """İki aşamalı kaporta düzeltme: yüz normalleri kenarı koruyarak yumuşatılır, köşeler o normallere oturtulur. X düğümler, F yüzler, boya: düzeltilecek yüzler."""
    nf = len(F); c = np.cross(X[F[:, 1]] - X[F[:, 0]], X[F[:, 2]] - X[F[:, 0]]); al = np.linalg.norm(c, axis=1) + 1e-12; N = c / al[:, None]; N0 = N.copy()
    r = np.repeat(np.arange(nf), 3); v = F.reshape(-1); o = np.argsort(v); bas = np.searchsorted(v[o], np.arange(len(X) + 1)); L = []
    for i in range(len(X)):
        k = r[o[bas[i]:bas[i + 1]]]
        if 1 < len(k) < 24: a, b = np.meshgrid(k, k); L.append(np.stack([a.ravel(), b.ravel()], 1))
    E = np.unique(np.concatenate(L), axis=0); M = (X[F].mean(1)); u = np.linalg.norm(M[E[:, 0]] - M[E[:, 1]], axis=1); su = np.median(u[u > 0]) * 2.2; g = np.exp(-(u / su) ** 2) * al[E[:, 1]]
    for _ in range(tur):
        w = g * np.exp(-(np.linalg.norm(N[E[:, 0]] - N[E[:, 1]], axis=1) / esik) ** 2); S = np.stack([np.bincount(E[:, 0], w * N[E[:, 1], j], nf) for j in range(3)], 1); S /= np.linalg.norm(S, axis=1, keepdims=True) + 1e-12; N = np.where(boya[:, None], S, N)
    Y = X.copy(); by = np.zeros(len(X), bool); by[F[boya].reshape(-1)] = True; dis = np.zeros(len(X), bool); dis[F[~boya].reshape(-1)] = True
    for _ in range(12):
        M = Y[F].mean(1); t = np.zeros_like(Y); n = np.bincount(v, minlength=len(X))
        for j in range(3): d = N * ((M - Y[F[:, j]]) * N).sum(1)[:, None]; t += np.stack([np.bincount(F[:, j], d[:, q], len(X)) for q in range(3)], 1)
        Y += np.where(by[:, None], t / np.maximum(n, 1)[:, None], 0) * np.where(dis, .35, 1)[:, None]
        s = Y - X; b = np.linalg.norm(s, axis=1); Y = X + s * np.minimum(1, .018 / np.maximum(b, 1e-9))[:, None]   # en çok 1,8 cm
    c = np.cross(Y[F[:, 1]] - Y[F[:, 0]], Y[F[:, 2]] - Y[F[:, 0]]); al = np.linalg.norm(c, axis=1); N2 = c / np.maximum(al, 1e-12)[:, None]; ters = (N2 * N0).sum(1) < .2; N2[ters] = N0[ters]
    return Y, np.where((N * N2).sum(1)[:, None] > .5, N, N2), al
def kose_normal(F, N, al, aci=52):
    """Her yüz köşesi için yumuşak normal: aynı düğümdeki, açısı küçük yüzler."""
    nf = len(F); r = np.repeat(np.arange(nf), 3); v = F.reshape(-1); o = np.argsort(v, kind='stable'); bas = np.searchsorted(v[o], np.arange(v.max() + 2)); C = np.zeros((nf * 3, 3)); ck = np.cos(np.radians(aci))
    for i in range(v.max() + 1):
        k = o[bas[i]:bas[i + 1]]
        if len(k): f = r[k]; n = N[f]; w = (n @ n.T > ck) * al[f][None]; C[k] = w @ n
    return (C / (np.linalg.norm(C, axis=1, keepdims=True) + 1e-12)).reshape(nf, 3, 3)

def uv_oku(rgb, uv):   # en yakın teksel; glTF v aşağı
    h, w = rgb.shape[:2]; return rgb[(np.floor(uv[..., 1] * h).astype(int)) % h, (np.floor(uv[..., 0] * w).astype(int)) % w]
ORN = np.array([(a / 9, b / 9, 1 - a / 9 - b / 9) for a in range(1, 9) for b in range(1, 9 - a)])

class Yazici:
    def __init__(s, J, B): s.J, s.B = J, B
    def ekle(s, a, tip, ct, hedef, **k):
        while len(s.B) % 4: s.B.append(0)
        b = a.tobytes(); s.J['bufferViews'].append({'buffer': 0, 'byteOffset': len(s.B), 'byteLength': len(b), 'target': hedef}); s.B.extend(b); s.J['accessors'].append({'bufferView': len(s.J['bufferViews']) - 1, 'componentType': ct, 'count': a.size if tip == 'SCALAR' else len(a), 'type': tip, **k}); return len(s.J['accessors']) - 1
    def parca(s, V, mt, ek=()):
        T, ix = np.unique(np.round(V.reshape(-1, V.shape[-1]), 5).astype('<f4'), axis=0, return_inverse=True); ix = ix.reshape(-1); kisa = len(T) < 65535; p = T[:, :3].copy()
        D = {'POSITION': s.ekle(p, 'VEC3', 5126, 34962, min=p.min(0).tolist(), max=p.max(0).tolist()), 'NORMAL': s.ekle(T[:, 3:6].copy(), 'VEC3', 5126, 34962), 'TEXCOORD_0': s.ekle(T[:, 6:8].copy(), 'VEC2', 5126, 34962)}
        return {'attributes': D, 'indices': s.ekle(ix.astype('<u2' if kisa else '<u4'), 'SCALAR', 5123 if kisa else 5125, 34963), 'material': mt}
def topla(J, B):   # kullanılmayan dizileri atar
    kul = sorted({x for m in J['meshes'] for p in m['primitives'] for x in [p['indices'], *p['attributes'].values()] if x is not None}); N = bytearray(); ac, bv = [], []; es = {}
    for i in kul:
        a = dict(J['accessors'][i]); v = dict(J['bufferViews'][a['bufferView']]); o = v.get('byteOffset', 0)
        while len(N) % 4: N.append(0)
        b = a['bufferView']; key = ('v', b)
        if key not in es: es[key] = len(bv); v['byteOffset'] = len(N); N.extend(B[o:o + v['byteLength']]); bv.append(v)
        a['bufferView'] = es[key]; es[i] = len(ac); ac.append(a)
    for m in J['meshes']:
        for p in m['primitives']: p['indices'] = es[p['indices']]; p['attributes'] = {k: es[x] for k, x in p['attributes'].items()}
    J['accessors'], J['bufferViews'] = ac, bv; return N

DON = {'on': np.eye(3), 'arka': np.diag([-1., 1, -1]), 'sol': np.array([[0, 0, -1.], [0, 1, 0], [1, 0, 0]]), 'sag': np.array([[0, 0, 1.], [0, 1, 0], [-1, 0, 0]])}
YUZEY = lambda x, y: np.stack([np.ones_like(x), x, x * x, y, y * y, x * y, x * x * y, x ** 4], -1)
def zarf(m0, xs, ys, tek):   # her boşluğun düzgün dış hattı
    from scipy.spatial import ConvexHull, Delaunay
    m = np.zeros_like(m0); e, n = nd.label(m0); X, Q = np.meshgrid(xs, ys); L = [m0 == i for i in range(1, int(m0.max()) + 1)] if tek == 2 else [m0] if tek else [e == i + 1 for i in range(n)]
    for k in L:
        jj, ii = np.nonzero(k)
        if len(jj) < 40: continue
        p = np.stack([xs[ii], ys[jj]], 1); m |= Delaunay(p[ConvexHull(p).vertices]).find_simplex(np.stack([X, Q], -1)) >= 0
    if not tek:
        for _ in range(3): e, n = nd.label(nd.binary_dilation(m, iterations=2)); m = zarf(np.where(m, e, 0), xs, ys, 2) if n else m
    return m
def pencere(P, sinir, bek, ustY, tek, camlar=None, sac=False):
    """Boşluğu dışarıdan bakan ızgarada bulur. P (n,3,3) pencere düzleminde: x sağa, y yukarı, z dışarı. Dönen: düzgün kesim eğrisi g(x,y) > 0 içerisi, sacın yüzeyi."""
    h = .01; x0, x1, y0, y1 = sinir; nx, ny = int((x1 - x0) / h), int((y1 - y0) / h); xs, ys = x0 + (np.arange(nx) + .5) * h, y0 + (np.arange(ny) + .5) * h; D = np.full((ny, nx), -9e9); UST = np.zeros((ny, nx), bool)
    nn = np.cross(P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]); ust = nn[:, 1] > .55 * np.linalg.norm(nn, axis=1); mn, mx = P.min(1), P.max(1)
    for q in np.nonzero((mx[:, 0] > x0) & (mn[:, 0] < x1) & (mx[:, 1] > y0) & (mn[:, 1] < y1))[0]:
        a, b, c = P[q]; i0, i1 = max(0, int((mn[q, 0] - x0) / h - .5)), min(nx - 1, int((mx[q, 0] - x0) / h + .5)); j0, j1 = max(0, int((mn[q, 1] - y0) / h - .5)), min(ny - 1, int((mx[q, 1] - y0) / h + .5)); d = (b[1] - c[1]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[1] - c[1])
        if abs(d) < 1e-9 or i1 < i0 or j1 < j0: continue
        X, Q = np.meshgrid(xs[i0:i1 + 1], ys[j0:j1 + 1]); u = ((b[1] - c[1]) * (X - c[0]) + (c[0] - b[0]) * (Q - c[1])) / d; w = ((c[1] - a[1]) * (X - c[0]) + (a[0] - c[0]) * (Q - c[1])) / d; k = 1 - u - w; z = u * a[2] + w * b[2] + k * c[2]; s = D[j0:j1 + 1, i0:i1 + 1]; m = (u >= -1e-6) & (w >= -1e-6) & (k >= -1e-6) & (z > s); s[m] = z[m]; UST[j0:j1 + 1, i0:i1 + 1][m] = ust[q]
    B = bek(ys)[:, None]; bos = (D < B - .15) & ~(UST & (ys[:, None] > ustY) & (D > B - .55)); bos = nd.binary_opening(bos, iterations=2); e, n = nd.label(bos); kn = set(np.unique(np.concatenate([e[0], e[-1], e[:, 0], e[:, -1]]))); s = nd.sum(bos, e, range(1, n + 1)); ort = nd.center_of_mass(bos, e, range(1, n + 1)); sec = [i + 1 for i in range(n) if ustY > 90 and s[i] * h * h > .5 and abs(xs[int(ort[i][1])]) < .2 or ustY < 90 and s[i] * h * h > (.03 if tek else .02) and i + 1 not in kn and (not tek or abs(xs[int(ort[i][1])]) < .5)]
    m0 = np.isin(e, sec) if sec else np.zeros_like(bos); YP = None
    if camlar is not None and len(camlar):   # gövdenin eski camı pencerenin yerini ve kavisini verir
        i, j = ((camlar[:, 0] - x0) / h).astype(int), ((camlar[:, 1] - y0) / h).astype(int); k = (i >= 0) & (i < nx) & (j >= 0) & (j < ny); m0 = np.zeros_like(bos); m0[j[k], i[k]] = True; m0 = nd.binary_opening(nd.binary_closing(np.pad(m0, 6), iterations=4)[6:-6, 6:-6], iterations=3); e, n = nd.label(m0); m0 = e == 1 + np.argmax(nd.sum(m0, e, range(1, n + 1))) if n else m0; YP = camlar
    if not m0.any(): return None
    if tek: i = np.round((-xs - x0) / h - .5).astype(int).clip(0, nx - 1); m0 = m0 | m0[:, i]
    m = zarf(m0, xs, ys, tek)
    if tek and not sac:
        YZ = (D > B - .45) & (D < B + .30); eni = np.array([np.abs(xs[k]).max() if k.any() else 0 for k in YZ]); eni = nd.minimum_filter1d(nd.median_filter(eni, 5), 3) - .045; m &= np.abs(xs)[None] < eni[:, None]
    g = nd.gaussian_filter(m.astype(float), 3.2 if tek else 2.4) - .40; kenar = (g < -.05) & nd.binary_dilation(m, iterations=5) & (D > B - .15) & (D < B + .2); jj, ii = np.nonzero(kenar); X, Q, Z = xs[ii], ys[jj], D[jj, ii]
    if YP is not None and not sac: X, Q, Z = YP.T
    mrk = X.mean(); my = ys.mean(); T = lambda x, y: YUZEY(x - mrk, y - my); GX, GY = np.meshgrid(np.linspace(xs[0], xs[-1], 9), np.linspace(ys[0], ys[-1], 9)); X2, Q2 = np.concatenate([X, GX.ravel()]), np.concatenate([Q, GY.ravel()]); Z2 = np.concatenate([Z, bek(GY.ravel()) + np.median(Z - bek(Q))]); w0 = np.concatenate([np.ones(len(X)), np.full(81, .012 * np.sqrt(len(X) / 81))]); w = w0
    for tol in (.10, .06, .04, .03, .02, .015, .012, .012, .012, .012): kt = np.linalg.lstsq(T(X2, Q2) * w[:, None], Z2 * w, rcond=None)[0]; art = Z2 - T(X2, Q2) @ kt; w = w0 / (1 + (art / tol) ** 2); w[-81:] = w0[-81:]
    art = art[:-81]
    G = lambda x, y: nd.map_coordinates(g, [(np.asarray(y) - y0) / h - .5, (np.asarray(x) - x0) / h - .5], order=1, mode='constant', cval=-.36)
    uzk = nd.distance_transform_edt(~m) * h; return dict(g=g, xs=xs, ys=ys, G=G, U=lambda x, y: nd.map_coordinates(uzk, [(np.asarray(y) - y0) / h - .5, (np.asarray(x) - x0) / h - .5], order=1, mode='constant', cval=9.), S=lambda x, y: T(x, y) @ kt, alan=m.sum() * h * h, sap=np.median(np.abs(art)), n=len(sec))
def kes(V, R, W, ek):
    """Pencere eğrisinin içinde kalan sac kesilir (yalnız sac derinliğinde); kesim çizgisindeki üçgenler ince bölünür. ek: yüz başına ek bilgiler."""
    P = V[:, :, :3] @ R.T; g = W['G'](P[..., 0], P[..., 1]); d = P[..., 2] - W['S'](P[..., 0], P[..., 1]); yak = (np.abs(d) < .085).any(1) & (np.abs(d).min(1) < .06); lo, hi = P[..., :2].min(1), P[..., :2].max(1); b = np.stack([W['G'](lo[:, 0] + (hi[:, 0] - lo[:, 0]) * a, lo[:, 1] + (hi[:, 1] - lo[:, 1]) * c) for a in np.linspace(0, 1, 7) for c in np.linspace(0, 1, 7)], 1).max(1); is_ = yak & (np.maximum(b, g.max(1)) > 0); tut = ~is_; CIK, KIM = [], []
    def bol(t, k, der):
        p = t[:, :3] @ R.T; e = max(np.linalg.norm(p[i] - p[(i + 1) % 3]) for i in range(3))
        if e > .03 and der < 6:
            i = max(range(3), key=lambda i: np.linalg.norm(p[i] - p[(i + 1) % 3])); m = (t[i] + t[(i + 1) % 3]) / 2; bol(np.stack([t[i], m, t[(i + 2) % 3]]), k, der + 1); bol(np.stack([m, t[(i + 1) % 3], t[(i + 2) % 3]]), k, der + 1); return
        v = -W['G'](p[:, 0], p[:, 1]); L = []
        for i in range(3):
            j = (i + 1) % 3
            if v[i] >= 0: L.append(t[i])
            if (v[i] >= 0) != (v[j] >= 0): L.append(t[i] + (t[j] - t[i]) * (v[i] / (v[i] - v[j])))
        for i in range(1, len(L) - 1): CIK.append(np.stack([L[0], L[i], L[i + 1]])); KIM.append(k)
    for k in np.nonzero(is_)[0]: bol(V[k], k, 0)
    KIM = np.array(KIM, int); return np.concatenate([V[tut], np.array(CIK).reshape(-1, 3, V.shape[2])]), [np.concatenate([x[tut], x[KIM]]) for x in ek]
def sac(V, R, W, cok, cam_, kalk, ek=(), sok=False, uz=.07):
    """Çokgenin içine sacı izleyen düzgün levha kurar; cam_: oyulacak pencereler, sok: altındaki eski yüzler sökülür."""
    q = np.array(cok, float); h = .006; xs = np.arange(q[:, 0].min() - .05, q[:, 0].max() + .05, h); ys = np.arange(q[:, 1].min() - .05, q[:, 1].max() + .05, h); P = V[:, :, :3] @ R.T; I = PR.Izgara(P, (xs[0] - .2, xs[-1] + .2, ys[0] - .2, ys[-1] + .2), .01); gx, gy = np.meshgrid(I.x0 + (np.arange(I.D.shape[1]) + .5) * .01, I.y0 + (np.arange(I.D.shape[0]) + .5) * .01)
    WS = W['S'](gx, gy); D = I.D; ok = I.dolu & (np.abs(D - WS) < uz); ok = nd.binary_opening(ok, iterations=2); ix = nd.distance_transform_edt(~ok, return_distances=False, return_indices=True); f = np.where(ok, D - WS, 0); w = ok.astype(float) + .02; k = 5.; I.S = WS + nd.gaussian_filter(f, k) / nd.gaussian_filter(w, k)
    W2 = PR.yama(I, R, q, kalk, yuv=1.6); g = W2['g']; xs, ys = W2['xs'], W2['ys']; h = xs[1] - xs[0]
    if cam_ is not None: X, Y = np.meshgrid(xs, ys); g = np.minimum(g, -W['G'](X, Y))
    if sok:   # eski sac tam sınır çizgisinden kesilir; yeni levha sınırı birkaç mm örter
        gb = W2['g'].copy(); V, ek = kes(V, R, {'G': lambda x, y: nd.map_coordinates(gb, [(np.asarray(y) - ys[0]) / h, (np.asarray(x) - xs[0]) / h], order=1, mode='constant', cval=-.5) - .30, 'S': I.al}, ek)
    W2['g'] = g - .10; return V, ek, cam(W2, R, 2)
def fitil(W, R, en=.011):
    """Pencerenin çevresindeki siyah lastik: kesim eğrisi boyunca yassı şerit."""
    from contourpy import contour_generator
    L = []
    for c in contour_generator(W['xs'], W['ys'], W['g']).lines(0):
        if len(c) < 30: continue
        u = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(c, axis=0), axis=1))]); n = int(u[-1] / .022); t = np.linspace(0, u[-1], n, endpoint=False); q = np.stack([np.interp(t, u, c[:, 0]), np.interp(t, u, c[:, 1])], 1); q = nd.gaussian_filter1d(q, 1., axis=0, mode='wrap'); p = np.stack([q[:, 0], q[:, 1], W['S'](q[:, 0], q[:, 1])], 1); tg = np.roll(p, -1, 0) - np.roll(p, 1, 0); tg /= np.linalg.norm(tg, axis=1, keepdims=True); e = 1e-3
        n3 = np.stack([-(W['S'](q[:, 0] + e, q[:, 1]) - W['S'](q[:, 0] - e, q[:, 1])) / (2 * e), -(W['S'](q[:, 0], q[:, 1] + e) - W['S'](q[:, 0], q[:, 1] - e)) / (2 * e), np.ones(n)], 1); n3 /= np.linalg.norm(n3, axis=1, keepdims=True); yan = np.cross(n3, tg); yan /= np.linalg.norm(yan, axis=1, keepdims=True); K5 = [(-1.25, -.012), (-.95, .006), (0, .010), (.95, .006), (1.25, -.012)]; H = [p + yan * a * en + n3 * b for a, b in K5]; N5 = [yan * a + n3 * b for a, b in ((-.9, .4), (-.5, .85), (0, 1), (.5, .85), (.9, .4))]; nx = np.roll(np.arange(n), -1)
        for j in range(4):
            A0, A1, B0, B1 = H[j], H[j + 1], H[j][nx], H[j + 1][nx]; a0, a1, b0, b1 = N5[j], N5[j + 1], N5[j][nx], N5[j + 1][nx]
            for T, M in (((A0, A1, B1), (a0, a1, b1)), ((A0, B1, B0), (a0, b1, b0))): L.append(np.concatenate([np.stack(T, 1), np.stack(M, 1), np.zeros((n, 3, 2))], 2))
    if not L: return None
    V = np.concatenate(L); c = np.cross(V[:, 1, :3] - V[:, 0, :3], V[:, 2, :3] - V[:, 0, :3]); t = (c * V[:, 0, 3:6]).sum(1) < 0; V[t] = V[t][:, ::-1]; V[:, :, :3] = V[:, :, :3] @ R; V[:, :, 3:6] = V[:, :, 3:6] @ R; return V
def cam(W, R, ad=3):
    xs, ys, S = W['xs'], W['ys'], W['S']; g = W['g'] + .10; gj, gi = np.arange(0, len(ys), ad), np.arange(0, len(xs), ad); al = g[np.ix_(gj, gi)]; UC = []
    for a in range(len(gj) - 1):
        for b in range(len(gi) - 1):
            for u3 in (((a, b), (a, b + 1), (a + 1, b + 1)), ((a, b), (a + 1, b + 1), (a + 1, b))):
                q = []
                for k in range(3):
                    p, r = u3[k], u3[(k + 1) % 3]; vp, vr = al[p], al[r]
                    if vp >= 0: q.append((gj[p[0]], gi[p[1]]))
                    if (vp >= 0) != (vr >= 0): t = vp / (vp - vr); q.append((gj[p[0]] + (gj[r[0]] - gj[p[0]]) * t, gi[p[1]] + (gi[r[1]] - gi[p[1]]) * t))
                for k in range(1, len(q) - 1): UC.append([q[0], q[k], q[k + 1]])
    UC = np.array(UC, float); h = xs[1] - xs[0]; x, y = xs[0] + UC[..., 1] * h, ys[0] + UC[..., 0] * h; e = 1e-3; n = np.stack([-(S(x + e, y) - S(x - e, y)) / (2 * e), -(S(x, y + e) - S(x, y - e)) / (2 * e), np.ones_like(x)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); V = np.concatenate([np.stack([x, y, S(x, y) - .006], -1), n, np.stack([(x - xs[0]) / (xs[-1] - xs[0]), (y - ys[0]) / (ys[-1] - ys[0])], -1)], -1)
    c = np.cross(V[:, 1, :3] - V[:, 0, :3], V[:, 2, :3] - V[:, 0, :3]); t = (c * V[:, 0, 3:6]).sum(1) < 0; V[t] = V[t][:, ::-1]; V[:, :, :3] = V[:, :, :3] @ R; V[:, :, 3:6] = V[:, :, 3:6] @ R; return V

def yarik(V, W, saf, kim):
    """Ağdaki ince yarıklar: açık kenarlardan oluşan küçük halkalar kapatılır (kaputtaki siyah çizgiler)."""
    ke = {}
    for f, w in enumerate(W):
        for q in range(3): ke.setdefault((min(w[q], w[(q + 1) % 3]), max(w[q], w[(q + 1) % 3])), []).append((f, q))
    ile = {}
    for (a, b), l in ke.items():
        if len(l) == 1: f, q = l[0]; ile.setdefault(W[f, (q + 1) % 3], []).append((W[f, q], f, (q + 1) % 3))   # ters yön: halkayı dolduran yüz
    gor = set(); Y, KM, SF, WY = [], [], [], []
    for bas in list(ile):
        for ilk in ile[bas]:
            if (bas, ilk[0]) in gor: continue
            yol = [bas]; bil = [(ilk[1], ilk[2])]; a, son = ilk[0], bas; gor.add((bas, a)); ok = False; uz = 0
            while len(yol) < 40:
                if a == bas: ok = True; break
                if a in yol or a not in ile: break
                s = [t for t in ile[a] if (a, t[0]) not in gor]
                if not s: break
                yol.append(a); bil.append((s[0][1], s[0][2])); gor.add((a, s[0][0])); a = s[0][0]
            if not ok or len(yol) < 3: continue
            K3 = [V[f, q] for f, q in bil]; P = np.array([k[:3] for k in K3]); cev = np.linalg.norm(P - np.roll(P, 1, 0), axis=1).sum(); c = P.mean(0); al = np.linalg.norm(np.cross(P - c, np.roll(P, -1, 0) - c).sum(0)) / 2
            if cev > 1.2 or al > .0045 and al > .012 * cev: continue
            i = list(range(len(P))); s = np.mean([saf[f] for f, _ in bil]) >= .5; km = kim[bil[0][0]]; ns = [k for k, (f, _) in enumerate(bil) if saf[f] == s] or [0]; uv = K3[ns[0]][6:8]
            while len(i) > 2:
                A = [np.linalg.norm(np.cross(P[i[k - 1]] - P[i[k]], P[i[(k + 1) % len(i)]] - P[i[k]])) + 1e-4 * np.linalg.norm(P[i[k - 1]] - P[i[(k + 1) % len(i)]]) for k in range(len(i))]; k = int(np.argmin(A)); t = np.array([K3[i[k - 1]], K3[i[k]], K3[i[(k + 1) % len(i)]]]); t[:, 6:8] = uv; Y.append(t); KM.append(km); SF.append(s); WY.append([yol[i[k - 1]], yol[i[k]], yol[i[(k + 1) % len(i)]]]); i.pop(k)
    if not Y: return V, W, saf, kim, 0
    return np.concatenate([V, np.array(Y)]), np.concatenate([W, np.array(WY)]), np.concatenate([saf, np.array(SF, bool)]), np.concatenate([kim, np.array(KM, int)]), len(Y)

def V_lum(rgb, V, saf): return (uv_oku(rgb, np.einsum('sk,fkd->fsd', ORN, V[:, :, 6:8])).mean(1) @ [.3, .59, .11]) + saf * 255
DON['ust'] = np.array([[1., 0, 0], [0, 0, -1], [0, 1, 0]])
# kapı köşeleri (z, y), kaput ve bagaj (yarı en, z cama yakın, z uçta), jant türü
KAPI = {
    'Toros': [[(.66, .95), (.80, .72), (.80, .43), (-.16, .43), (-.16, .95)], [(-.16, .43), (-.62, .43), (-.90, .72), (-.95, .95)]], 'Hatchback': [[(.70, 1.02), (.76, .70), (.72, .37), (-.41, .37), (-.41, 1.04)], [(-.41, .37), (-.90, .37), (-1.02, .75), (-1.12, 1.05)]],
    'TaksiKlasik': [[(.80, 1.08), (.84, .75), (.82, .43), (-.09, .43), (-.09, 1.08)], [(-.09, .43), (-.62, .43), (-.80, .75), (-.95, 1.08)]], 'TaksiLuks': [[(1.18, .96), (1.26, .70), (1.22, .38), (.33, .38), (.33, .98)], [(.33, .38), (-.88, .38), (-1.02, .72), (-1.10, 1.0)]],
    'SporAraba': [[(.66, .88), (.80, .62), (.66, .40), (-.34, .40), (-.52, .66), (-.50, .92)]], 'UstuAcikBuz': [[(.90, 1.01), (.98, .70), (.92, .38), (-.55, .38), (-.72, .70), (-.72, 1.02)]], 'UstuAcikGun': [[(.72, .90), (.80, .62), (.72, .36), (-.36, .36), (-.50, .62), (-.48, .92)]]}
KAPAK = {'Toros': ((.60, 1.24, 2.10), (.58, -1.42, -2.06)), 'TaksiKlasik': ((.52, 1.16, 1.98), (.50, -1.52, -2.02)), 'Hatchback': ((.62, 1.30, 1.88), None), 'TaksiLuks': ((.68, 1.58, 2.42), (.62, -1.74, -2.42)), 'SporAraba': ((.66, 1.34, 1.86), None), 'UstuAcikBuz': ((.66, 1.18, 2.02), (.64, -1.42, -2.00)), 'UstuAcikGun': ((.60, 1.04, 1.72), None)}
JANT = {'Toros': ('celik', 0, (.62, .63, .65), .3), 'TaksiKlasik': ('klasik', 0, (.80, .81, .83), .12), 'Hatchback': ('cift', 5, (.60, .62, .65), .22), 'TaksiLuks': ('cift', 7, (.80, .52, .16), .2), 'SporAraba': ('cift', 5, (.035, .036, .04), .22), 'UstuAcikBuz': ('tek', 10, (.55, .57, .60), .2), 'UstuAcikGun': ('cift', 5, (.05, .05, .055), .2)}
for q in (KAPI, KAPAK, JANT): q['Taksi'] = q['Toros']
def delik(V, L, acik):
    """Ön ve arka camın çevresinde sacın yırtık yerleri (kaput, bagaj ve tavan ucu): üstten bakan yükseklik haritasındaki çukurlar boyalı sacla dolar."""
    h = .01; R = DON['ust']; CIK = []; I = PR.Izgara(V[:, :, :3] @ R.T, (-1.1, 1.1, -2.6, 2.6), h); D0 = np.where(I.dolu, I.D, -1.)
    for et, Rc, W in L:
        X, Y = np.meshgrid(np.arange(W['xs'][0], W['xs'][-1], h / 2), np.arange(W['ys'][0], W['ys'][-1], h / 2)); k = W['G'](X, Y) > -.02; p = np.stack([X[k], Y[k], W['S'](X[k], Y[k])], 1) @ Rc @ R.T; i, j = ((p[:, 0] - I.x0) / h).astype(int), ((p[:, 1] - I.y0) / h).astype(int); k = (i >= 0) & (i < D0.shape[1]) & (j >= 0) & (j < D0.shape[0]); i, j, y = i[k], j[k], p[k, 2]; D = D0.copy(); np.maximum.at(D, (j, i), y); cm = np.zeros(D.shape, bool); cm[j, i] = True; cm = nd.binary_closing(cm, iterations=2)
        bol = nd.binary_dilation(cm, iterations=24) & ~nd.binary_erosion(cm, iterations=1); gx = I.x0 + (np.arange(D.shape[1]) + .5) * h; gz = -(I.y0 + (np.arange(D.shape[0]) + .5) * h); bol &= np.abs(gx)[None] < np.abs(gx[cm.any(0)]).max() + .01
        if acik: bol &= gz[:, None] > gz[cm.any(1)].max() - .03
        cuk = bol & (nd.grey_closing(D, size=(27, 27)) - D > .03); cuk = nd.binary_opening(cuk, iterations=1)
        if cuk.sum() < 6: continue
        ge = nd.binary_dilation(cuk, iterations=3); say = nd.binary_dilation(cuk, iterations=2) | nd.binary_dilation(cuk, iterations=14) & (nd.grey_closing(D, size=(27, 27)) - D > .10); H = np.where(cuk, 0, D); ix = nd.distance_transform_edt(say, return_distances=False, return_indices=True); H = np.where(say, D[ix[0], ix[1]], D)
        for _ in range(260): Q = (np.roll(H, 1, 0) + np.roll(H, -1, 0) + np.roll(H, 1, 1) + np.roll(H, -1, 1)) / 4; H = np.where(say, Q, H)
        ge &= cuk | (np.abs(D - H) < .05); H = np.where(cuk, H - .004, np.minimum(H, D) - np.where(cm, .022, .006)); Hs = nd.gaussian_filter(np.where(ge, H, D), 1.5); a = ge[:-1, :-1] & ge[1:, :-1] & ge[:-1, 1:] & ge[1:, 1:]; b, c = np.nonzero(a); gy = -np.gradient(Hs, h)[0]; gx_ = np.gradient(Hs, h)[1]
        K_ = lambda b, c: np.concatenate([np.stack([gx[c], H[b, c], gz[b]], 1), (lambda n: n / np.linalg.norm(n, axis=1, keepdims=True))(np.stack([-gx_[b, c], np.ones(len(b)), -gy[b, c]], 1)), np.zeros((len(b), 2))], 1)
        A_, B_, C_, D_ = K_(b, c), K_(b + 1, c), K_(b + 1, c + 1), K_(b, c + 1); T = np.concatenate([np.stack([A_, B_, C_], 1), np.stack([A_, C_, D_], 1)]); n = np.cross(T[:, 1, :3] - T[:, 0, :3], T[:, 2, :3] - T[:, 0, :3]); t = n[:, 1] < 0; T[t] = T[t][:, ::-1]; CIK.append(T); print(f'     {et} cam çevresinde {cuk.sum()} cm2 yırtık kapandı')
    return CIK
def pencereler(ad, a, V, saf, kim, bilgi, lum, eski, ks, ol, pv):
    def tasi(m): m = m.copy(); m[:, :, :3] = m[:, :, :3] / ol - ks; return m
    ic = bilgi['ic']; hw, yb, yt, za, z0, zt = (ic[k] for k in ('hw', 'yb', 'yt', 'za', 'z0', 'zt')); C, F, EK, KN = [], [], {}, [*pv]; ara = lambda p, q: (lambda y: np.interp(y, [yb, yt], [p, q])); acik = bilgi.get('acik'); L = [('on', (-hw - .16, hw + .16, yb - .2, yt + .16), ara(z0, zt), 1), ('arka', (-hw - .16, hw + .16, yb - .25, yt + .16), ara(-za, -za - .235), 1)]
    if acik:   # üstü açık: tırtıklı ön cam çerçevesi sökülür, yerine düzgün çerçeve ve saydam cam gelir
        rx = hw - .115; my = V[:, :, :3].mean(1); S = lambda x, y: (lambda v, k: z0 + .02 + (zt - z0 - .02) * v + k * (.085 - .071 * v))(np.clip((np.asarray(y) - yb + .015) / (yt - yb + .019), 0, 1.1), 1 - np.clip(np.abs(x) / hw, 0, 1.2) ** 2)
        t = (np.abs(my[:, 2] - S(my[:, 0], my[:, 1])) < .16) & (my[:, 1] > yb + .035) & (np.abs(my[:, 0]) < hw + .07); t |= (lum < 95) & (np.abs(my[:, 2] - S(my[:, 0], my[:, 1])) < .10) & (my[:, 1] > yb - .02) & (np.abs(my[:, 0]) < hw - .02); t |= (my[:, 1] > yb + .05) & (np.abs(my[:, 0]) < hw + .05) & (my[:, 2] > zt - .35) & (my[:, 2] < z0 + .3); V, saf, kim, lum = V[~t], saf[~t], kim[~t], lum[~t]
        h = .01; xs, ys = np.arange(-hw - .16, hw + .16, h), np.arange(yb - .2, yt + .16, h); X, Q = np.meshgrid(xs, ys); v = (Q - yb + .015) / (yt - yb + .019); g = nd.gaussian_filter(((np.abs(X) < hw + .036 + (rx - hw - .036) * v) & (v > 0) & (Q < yt + .004 + .016 * (1 - (X / hw) ** 2))).astype(float), 2.6) - .5; W = dict(g=g, xs=xs, ys=ys, S=S, G=lambda x, y, g=g, xs=xs, ys=ys: nd.map_coordinates(g, [(np.asarray(y) - ys[0]) / .01, (np.asarray(x) - xs[0]) / .01], order=1, mode='constant', cval=-.36)); C.append((cam(W, DON['on']), W, DON['on'])); EK['parlak'] = fitil(W, DON['on'], .021); q = []
        for s in (1, -1):   # cam direğinin dibindeki üçgen sac: iç döşemenin göründüğü boşluğu kapatır
            f = lambda x, y, z: [s * x, y, z]; b0 = float(S(np.array([hw]), np.array([yb]))[0]); y2 = yb + .42 * (yt - yb); u = np.array([f(hw + .040, yb - .10, b0 + .20), f(hw + .046, yb - .08, b0 - .52), f(hw + .040, yb + .015, b0 - .50), f(hw + .012, y2, float(S(np.array([hw]), np.array([y2]))[0]) - .01)]); T = np.array([u[[0, 1, 2]], u[[0, 2, 3]]]); n = np.array([s, .12, 0]); n = n / np.linalg.norm(n)
            for w_ in (1, -1): q.append(PR.yonelt(PR.yuz(T, np.broadcast_to(n * w_, (2, 3, 3)))))
        EK['parlak'] = np.concatenate([EK['parlak'], *q])
        L = [('ust', (-hw - .16, hw + .16, -z0 - .30, -za + .45), lambda y: np.full(np.shape(y), yb - .02), 0)]
    else: L += [('sol', (-z0 - .1, -za + .25, yb - .25, yt + .16), ara(hw + .05, hw - .09), 0), ('sag', (za - .25, z0 + .1, yb - .25, yt + .16), ara(hw + .05, hw - .09), 0)]
    if ad == 'SporAraba': L.append(('motor', None, None, 1))
    BUL = []   # önce bütün pencereler bulunur, sonra kesilir (kesim komşu boşlukları birleştirmesin)
    for et, sn, bk, tek in L:
        if et == 'motor':
            R = DON['ust']; my = V[:, :, :3].mean(1); n = np.cross(V[:, 1, :3] - V[:, 0, :3], V[:, 2, :3] - V[:, 0, :3]); t = (lum < 110) & ~saf & (my[:, 2] < za + .18) & (my[:, 2] > -1.72) & (np.abs(my[:, 0]) < .60) & (my[:, 1] > .80) & (n[:, 1] > .3 * np.linalg.norm(n, axis=1)); og = np.einsum('sk,fkd->fsd', ORN, V[t][:, :, :3]).reshape(-1, 3) @ R.T; V, saf, kim, lum = V[~t], saf[~t], kim[~t], lum[~t]
            W = pencere(V[:, :, :3] @ R.T, (-.8, .8, .45, 1.95), lambda y: np.interp(y, [.65, 1.65], [1.16, .93]), 99, 1, og, True)
        else:
            R = DON[et]; cm = None
            if tek and eski is not None and len(eski):
                nz = np.cross(eski[:, 1, :3] - eski[:, 0, :3], eski[:, 2, :3] - eski[:, 0, :3]) @ R.T; e2 = eski[nz[:, 2] > .30 * np.linalg.norm(nz, axis=1)]; q = np.einsum('sk,fkd->fsd', ORN, e2[:, :, :3]) @ R.T; cm = q.reshape(-1, 3); cm = cm[(cm[:, 2] > 0) & (np.abs(cm[:, 0]) < hw + .1) & (cm[:, 1] > sn[2])] if et == 'arka' else cm; kf = cm[:, 2] - bk(cm[:, 1]); kf = kf - np.clip(np.median(kf), -.5, .5) if et == 'arka' and len(kf) else kf; cm = cm[(np.abs(kf) < .30) & (np.abs(cm[:, 0]) < hw + .1) & (cm[:, 1] > sn[2]) & (cm[:, 1] < sn[3])]; cm = cm if len(cm) > 400 else None
            W = pencere(V[:, :, :3] @ R.T, sn, bk, 99 if et == 'ust' else yb + .28, tek, cm)
        BUL.append((et, R, W, tek))
    for et, R, W, tek in BUL:
        if W is None: print('    ', et, 'pencere boşluğu yok'); continue
        if a and et != 'motor': o = V[:, :, :3].mean(1) @ R.T; saf = saf | (W['U'](o[:, 0], o[:, 1]) < (.03 if et == 'ust' else CEVRE.get(ad, .07))) & (np.abs(o[:, 2] - W['S'](o[:, 0], o[:, 1])) < .07) & (V[:, :, 1].mean(1) > yb - .06) & (V[:, :, 1].mean(1) < yt + .075)
        kn = 'arka' if et == 'arka' else 'yan'; cev = lambda yz: [((z / ol - ks[2]) * (-1 if et == 'sol' else 1), y / ol - ks[1]) for z, y in yz]
        if et in ('sol', 'sag', 'arka') and kn in SAC.get(ad, ()):
            yz = SAC[ad][kn]; V, (saf, kim, lum), KP = sac(V, R, W, [(x / ol, y / ol - ks[1]) for x, y in yz] if et == 'arka' else cev(yz), W['g'], .003, [saf, kim, lum if lum is not None else np.zeros(len(V))], True, .30 if et == 'arka' else .07); KN.append(KP)
        V, (saf, kim, lum) = kes(V, R, W, [saf, kim, lum if lum is not None else np.zeros(len(V))]); f = fitil(W, R, .016 if et == 'ust' else .0075)
        if f is not None: KN.append(f)
        if et != 'ust': C.append((cam(W, R), W, R))
        if et in ('sol', 'sag'):
            for tr, yz in KAPA.get(ad, ()): EK = PR.kat(EK, {'taban': sac(V, R, W, cev(yz), None, .012, uz=.30)[2]})
        if et == 'motor': EK = PR.kat(EK, motor(W))
        print(f"     {et} {W['n']} pencere {W['alan']:.2f} m2, sac sapması {W['sap'] * 1000:.0f} mm")
    if ad == 'UstuAcikGun': o = V[:, :, :3].mean(1); t = ~saf & (o[:, 2] < -1.55) & (o[:, 1] > .88); EK['taban'] = [V[t]]; V, saf, kim = V[~t], saf[~t], kim[~t]
    if ad in KAPI:
        P = V[:, :, :3]
        for et, yz in (('sol', -1), ('sag', 1)):
            R = DON[et]; I = PR.Izgara(P @ R.T, (-3.2, 3.2, .15, yt + .1)); F += [PR.aralik(I, R, [(z * yz, y) for z, y in k]) for k in KAPI[ad]]
        R = DON['ust']; I = PR.Izgara(P @ R.T, (-1.2, 1.2, -3.2, 3.2)); k, g = KAPAK[ad]; F.append(PR.aralik(I, R, [(-k[0], -k[1]), (-k[0] + .06, -k[2]), (k[0] - .06, -k[2]), (k[0], -k[1])]))
        if g: F.append(PR.aralik(I, R, [(-g[0], -g[1]), (-g[0], -g[2]), (g[0], -g[2]), (g[0], -g[1])]))
    if ad in PLK or ad in LAMBA:
        P = (V[:, :, :3] + ks) * ol; EK0, EK = EK, {}
        for x in LAMBA.get(ad, ()):
            if a: saf = saf | PR.lamba_cevresi(P, x, .12 if ad in ('Toros', 'Taksi') else .09 if ad == 'UstuAcikGun' else .05)
            if x[1] == 'yuvarlak': EK = PR.kat(EK, PR.yuvarlak(P, x[0], *x[2:]))
            else: e, f = PR.lamba(P, *x, cam, fitil); EK = PR.kat(EK, e); F += [tasi(q) for q in f]
        for gor, y in PLK.get(ad, ()): EK = PR.kat(EK, PR.plaka(ad, *PR.plaka_yeri(P, gor, 0, y)))
        EK = PR.kat(EK0, {k: [tasi(m) for m in v] for k, v in EK.items()})
    if ad == 'Hatchback':   # arka camın üstündeki rüzgârlık: yırtık tavan ucunu örter
        P = (V[:, :, :3] + ks) * ol; I = PR.Izgara(P @ DON['ust'].T, (-1., 1., .8, 2.4)); y = lambda x, z: float(I.al(np.array([x]), np.array([-z]))[0]); k = (np.abs(P[:, :, 0]).max(1) < .6) & (P[:, :, 1].min(1) > 1.74) & (P[:, :, 2].max(1) < -1.2); zu = np.percentile(P[k][:, :, 2], 2); q = []
        for x, dz, ek_y in ((0, 0, .004), (.36, .02, .003), (.60, .05, -.002)):
            for i in ((1, -1) if x else (1,)): yo, ya = y(i * x * .95, zu + .20 + dz), y(i * x * .95, zu + .08 + dz); q += [(i * x, yo + .002, zu + .20 + dz), (i * x, yo - .05, zu + .20 + dz), (i * x, ya + .006 + ek_y, zu + .06 + dz), (i * x, ya - .012 + ek_y, zu - .10 + dz), (i * x, ya - .035 + ek_y, zu - .095 + dz), (i * x, ya - .055, zu + .06 + dz)]
        import arac_zirh as ZR; KN.append(tasi(ZR.zirh(q, .008)))
    KN += delik(np.concatenate([V, *[k_ for k_ in KN if k_ is not None]]), [(e, R, W) for e, R, W, _ in BUL if W is not None and e in ('on', 'arka')] + ([('on', C[0][2], C[0][1])] if acik else []), acik)
    if KN:   # pervaz ve kapaklar en yakın boyalı sacın dokusunu alır (kaplamalı Toros'ta desen sürer)
        Q = np.concatenate(KN); adn = saf if saf.any() else np.ones(len(V), bool); o = V[adn][:, :, :3].mean(1); i = cKDTree(o).query(Q[:, :, :3].mean(1))[1]; Q[:, :, 6:8] = V[adn][i][:, :1, 6:8]; EK = PR.kat(EK, {'parlak' if a else 'kenar': Q})
    EK = {k: np.concatenate(v) if isinstance(v, list) else v for k, v in EK.items()}
    return V, saf, kim, C, np.concatenate(F) if F else None, EK
# yandan görünüşte (z, y) kapatılan delikler
CEVRE = {'Toros': .15, 'Taksi': .15, 'TaksiLuks': .13, 'TaksiKlasik': .10}   # pencere çevresinde düz boya olacak pay (m)
# yan ve arka cephenin baştan kurulan sacı (camlar oyulur): eski yırtık çerçeve sökülür
SAC = {
    'Toros': {'yan': [(0.792, 1.255), (0.681, 1.421), (0.418, 1.738), (-0.184, 1.752), (-0.911, 1.738), (-1.097, 1.677), (-1.679, 1.352), (-1.66, 1.30), (-1.42, 1.255)]},
    'Hatchback': {'yan': [(0.875, 1.331), (0.619, 1.643), (0.183, 1.843), (-0.336, 1.892), (-1.097, 1.857), (-1.703, 1.76), (-1.748, 1.649), (-1.582, 1.476), (-0.717, 1.373), (0.46, 1.317)]},
    'TaksiKlasik': {'yan': [(0.854, 1.421), (0.826, 1.515), (0.629, 1.836), (0.474, 1.912), (-0.184, 1.926), (-0.876, 1.885), (-1.187, 1.739), (-1.378, 1.566), (-1.402, 1.407)]},
    'TaksiLuks': {'yan': [(1.166, 1.241), (1.1, 1.463), (0.84, 1.629), (0.425, 1.705), (0.148, 1.726), (-0.751, 1.726), (-1.305, 1.649), (-1.66, 1.545), (-1.82, 1.275), (-1.80, 1.225)]},
    'SporAraba': {'yan': [(0.743, 1.165), (0.723, 1.234), (0.387, 1.428), (0.197, 1.542), (-0.184, 1.566), (-0.703, 1.497), (-1.014, 1.4), (-1.201, 1.276), (-1.187, 1.234), (-0.738, 1.172)]},
}
KAPA = {'SporAraba': [('siyah', [(-0.738, 1.442), (-1.014, 1.359), (-1.153, 1.283), (-1.014, 1.265), (-0.717, 1.234)])]}
SAC['Taksi'] = SAC['Toros']
# lambalar: görünüş, tür, dış hat, ışık şeritleri, mercekler (x dışa doğru, y yukarı, metre) ya da yuvarlak lamba (x, y, yarıçap)
LAMBA = {
    'SporAraba': [('on', 'far', [(.56, .83), (.72, .925), (1.0, .965), (1.01, .87), (.93, .795), (.75, .795)], [[(.60, .842), (.74, .905), (.985, .943)]], [(.74, .848, .024), (.83, .858, .024), (.92, .866, .022)]), ('arka', 'stop', [(.38, 1.02), (.40, 1.065), (.97, 1.11), (1.0, 1.04), (.7, 1.005)], [[(.42, 1.043), (.7, 1.06), (.96, 1.078)]], [])],
    'Hatchback': [('on', 'far', [(.53, 1.06), (.60, 1.115), (.98, 1.175), (.985, 1.07), (.93, 1.0), (.62, 1.0)], [[(.57, 1.083), (.97, 1.143)]], [(.68, 1.05, .026), (.78, 1.06, .026), (.88, 1.07, .026)]), ('arka', 'stop', [(.46, 1.36), (.98, 1.375), (1.04, 1.29), (.98, 1.17), (.66, 1.18)], [[(.53, 1.33), (.98, 1.335)], [(.70, 1.222), (.96, 1.222)]], [])],
    'Toros': [('on', 'yuvarlak', .733, .948, .135), ('arka', 'stop', [(.50, 1.085), (.865, 1.085), (.865, .985), (.50, .985)], [[(.54, 1.035), (.83, 1.035)]], []), ('on', 'sinyal', [(.66, .735), (.92, .735), (.92, .675), (.66, .675)], [], [])],
    'TaksiKlasik': [('on', 'yuvarlak', .84, 1.168, .158), ('arka', 'stop', [(.735, 1.30), (.785, 1.335), (.835, 1.30), (.84, 1.02), (.785, .975), (.73, 1.02)], [[(.785, 1.28), (.785, 1.04)]], [])],
    'UstuAcikBuz': [('on', 'far', [(.65, .985), (1.06, 1.03), (1.085, .995), (1.0, .935), (.80, .915), (.68, .935)], [[(.68, .975), (1.05, 1.012)]], [(.80, .945, .021), (.88, .950, .021), (.96, .957, .021)]), ('arka', 'stop', [(.40, 1.235), (.50, 1.275), (.97, 1.30), (1.0, 1.20), (.93, 1.10), (.66, 1.14)], [[(.47, 1.245), (.95, 1.262)], [(.70, 1.178), (.92, 1.145)]], [])],
    'UstuAcikGun': [('on', 'far', [(.55, .925), (.66, .985), (.90, 1.10), (.965, 1.10), (.97, 1.03), (.85, .915), (.68, .885)], [[(.66, .965), (.90, 1.07)]], [(.76, .965, .028), (.86, 1.005, .028)]), ('arka', 'stop', [(.38, 1.085), (.96, 1.095), (.985, 1.045), (.80, 1.0), (.40, 1.015)], [[(.42, 1.05), (.94, 1.06)]], [])],
    'TaksiLuks': [('on', 'far', [(.585, .92), (.61, 1.07), (.86, 1.095), (.995, 1.0), (.94, .895), (.64, .885)], [[(.64, 1.045), (.86, 1.065), (.96, 1.0)]], [(.71, .965, .034), (.83, .967, .034)]), ('arka', 'stop', [(.36, 1.02), (.62, 1.08), (.70, 1.155), (.97, 1.155), (1.01, 1.03), (.90, .935), (.68, .945), (.60, 1.0)], [[(.67, 1.10), (.95, 1.11)], [(.70, 1.0), (.92, 1.0)]], [])],
    'Uaz': [('on', 'yuvarlak', .637, 1.44, .135), ('arka', 'stop', [(.735, 1.325), (.85, 1.325), (.85, 1.165), (.735, 1.165)], [[(.76, 1.245), (.825, 1.245)]], []), ('arka', 'yuvarlak', .79, 1.06, .045, 'sinyal')],
}
PLK = {'SporAraba': [('on', .60), ('arka', .83)], 'Hatchback': [('on', .73), ('arka', 1.08)], 'Toros': [('on', .60), ('arka', .965)], 'TaksiKlasik': [('on', .585), ('arka', .83)], 'UstuAcikBuz': [('on', .755), ('arka', .80)], 'UstuAcikGun': [('on', .60), ('arka', .86)], 'TaksiLuks': [('on', .66), ('arka', .99)], 'Uaz': [('on', .92), ('arka', .885)]}
for q in (LAMBA, PLK): q['Taksi'] = q['Toros']

def motor(W):   # camın altındaki motor: kırmızı kapaklar, emme boruları, karbon taban
    S = W['S']; y = lambda x, z: float(S(np.array([x]), np.array([-z]))[0]); K3, G3, S3 = [], [], []; z0, z1 = -.86, -1.52; ta = min(y(0, z0), y(0, z1)) - .30
    q = lambda m, e, a=0.: PR.kutu(np.array(m, float), (e[1], e[0], e[2]), np.array([[-np.sin(a), np.cos(a), 0], [np.cos(a), np.sin(a), 0], [0, 0, -1.]]), .5)
    S3.append(q((0, ta, (z0 + z1) / 2), (.56, .02, .46)))
    for x in (-1, 1):
        S3 += [q((x * .55, ta + .10, (z0 + z1) / 2), (.02, .12, .46))]; yy = ta + .13; K3.append(q((x * .24, yy, -1.18), (.085, .045, .27), -x * .45)); S3.append(q((x * .24, yy + .043, -1.18), (.018, .012, .24), -x * .45))
        for i in range(4): t = PR.cevir([(-.10, .022), (.10, .022)], 12); t = PR.dondur(t, np.array([[1, 0, 0], [0, 1, 0], [0, 0, 1.]])); a = -x * .5; c, s = np.cos(a), np.sin(a); t = PR.dondur(t, np.array([[c, -s, 0], [s, c, 0], [0, 0, 1.]])); t[:, :, :3] += [x * .11, yy + .035, -1.0 - i * .12]; G3.append(t)
    b = PR.cevir([(-.30, .001), (-.29, .045), (-.26, .055), (.26, .055), (.29, .045), (.30, .001)], 20); b = PR.dondur(b, np.array([[0, 0, 1.], [0, 1, 0], [-1, 0, 0]])); b[:, :, :3] += [0, ta + .165, -1.18]; G3.append(b)
    ok = min(y(0, z) for z in np.linspace(z0, z1, 9)) - ta; print(f'     motor bölmesi derinliği {ok:.2f} m'); return {'kapak': np.concatenate(K3), 'gri': np.concatenate(G3), 'taban': np.concatenate(S3)}

def tekerler(ad, J, B, Y, V, kim):
    """Eski, çamurluktan taşan teker ağının yerine düzgün lastik ve jant; gövdede kalan lastik halkaları silinir, davlumbaz eklenir."""
    N = J['nodes']; ks = next(n for n in N if n['name'] == 'Kasa').get('translation', [0, 0, 0]); T = []; tur, kol, rk, pz = JANT[ad]; m0 = len(J['materials']); L = [('lastik', (.012, .012, .013), 0, .78), ('jant', rk, .92, pz)] + ([('beyaz', (.80, .79, .75), 0, .55)] if tur == 'klasik' else [])
    for n, c, me, pu in L: J['materials'].append({'name': n, 'pbrMetallicRoughness': {'baseColorFactor': [*c, 1], 'metallicFactor': me, 'roughnessFactor': pu}})
    for n in N:
        if not n['name'].startswith('Teker_'): continue
        d = N[n['children'][0]]; q = N[d['children'][0]] if 'mesh' not in d else d; p = J['meshes'][q['mesh']]['primitives'][0]; v = K.dizi(J, B, p['attributes']['POSITION']); u = np.hypot(v[:, 1], v[:, 2]); T.append([n, q, np.array(n['translation'], float), np.percentile(u, 97), np.percentile(v[:, 0], 1), np.percentile(v[:, 0], 99)])
    r = float(np.median([t[3] for t in T])); w = float(np.clip(np.median([t[5] - t[4] for t in T]) * .92, .17, .27)); sil = np.zeros(len(V), bool); CI, PV, yar = [], [], []
    for t in T:
        c = t[2] - ks; u = np.hypot(V[:, :, 1] - c[1], V[:, :, 2] - c[2]); x = V[:, :, 0] * np.sign(c[0]); xi = abs(c[0]) - w * .5 - .06; sil |= (u.max(1) < r * 1.075) & (x.min(1) > xi) | (u.min(1) > r * .80) & (u.max(1) < r * 1.12) & (x.min(1) > xi) & (V[:, :, 1].min(1) < c[1])
    V, kim = V[~sil], kim[~sil]; mesh = {}
    for on in (1, 0):   # sağ ve sol aynı uzaklıkta
        ck = [t for t in T if (t[2][2] > 0) == bool(on)]; cam_ = []
        for t in ck: c = t[2] - ks; P = V[:, :, :3].reshape(-1, 3); s = np.sign(c[0]); e = (np.abs(P[:, 2] - c[2]) < r * .4) & (P[:, 1] > c[1] + r * .75) & (P[:, 1] < c[1] + r * 1.6) & (P[:, 0] * s > .3); cam_.append((P[e, 0] * s).max())
        dis = min(min(cam_) - .022, np.mean([abs(t[2][0]) + (t[5] - t[4]) / 2 for t in ck])); zc = np.mean([t[2][2] for t in ck]); yc = r + (np.mean([t[2][1] for t in ck]) - np.mean([t[3] for t in ck]))
        for t in ck:
            n, q = t[0], t[1]; s = np.sign(t[2][0]); n['translation'] = [float(s * (dis - w / 2)), float(yc), float(zc)]; q.pop('translation', None)
            if s not in mesh: o = PR.teker(r, w, tur, kol, s); J['meshes'].append({'name': 'Teker_' + ('sol' if s > 0 else 'sag'), 'primitives': [Y.parca(o[k[0]], m0 + i) for i, k in enumerate(L)]}); mesh[s] = len(J['meshes']) - 1
            q['mesh'] = mesh[s]; c = np.array(n['translation']) - ks; P = V[:, :, :3].reshape(-1, 3); x = P[:, 0] * s; u = np.hypot(P[:, 1] - c[1], P[:, 2] - c[2]); e = (x > dis - .10) & (P[:, 1] > c[1] + r * .2) & (u > r * .9) & (u < r * 1.6); ust = P[(np.abs(P[:, 2] - c[2]) < .12) & (np.abs(x - dis + .15) < .15) & (P[:, 1] > c[1] + r), 1]; R = float(np.clip(np.percentile(u[e], 1.5) + .012, r + .012, r + .13)); R = min(R, (ust.max() - .02 - c[1]) if len(ust) else R); yar.append((s, c[1], c[2], R, dis - w - .09)); CI.append(PR.camurluk((c[1], c[2]), R, dis - w - .07, dis - .015, s)); PV += [PR.pervaz((c[1], c[2]), R, dis, s)] if ad in ('Toros', 'Taksi', 'TaksiKlasik') else []
        print(f"     {'ön' if on else 'arka'} teker r {r:.3f} en {w:.2f} dış {dis:.3f} çamurluk {min(cam_):.3f} davlumbaz {R:.3f}")
    def yuvada(P, ic_=False):   # teker yuvasına taşan parçalar
        t = np.zeros(len(P), bool)
        for s, y, z, R, xi in yar: u = np.hypot(P[:, :, 1] - y, P[:, :, 2] - z); t |= ((u.min(1) < R) & (P[:, :, 1].min(1) < y + R) if ic_ else (u.max(1) < R + .02) | (u.max(1) < R + .07) & ((P[:, :, 0] * s).max(1) < xi + w + .05) & (P[:, :, 1].min(1) > y)) & ((P[:, :, 0] * s).max(1) > xi)
        return t
    t = yuvada(V[:, :, :3]); V, kim = V[~t], kim[~t]; print(f'     yuvaya taşan {t.sum()} sac yüzü', end='')
    def gez(i, M):
        n = N[i]; M = M @ K.matris(n)
        if 'mesh' in n:
            for p in J['meshes'][n['mesh']]['primitives']:
                v = K.dizi(J, B, p['attributes']['POSITION']) @ M[:3, :3].T + M[:3, 3]; f = K.dizi(J, B, p['indices'])[:, 0].astype(int).reshape(-1, 3); q = yuvada(v[f], True); print(f', {q.sum()} döşeme yüzü', end='') if q.any() else None
                if q.any(): f = f[~q].reshape(-1); p['indices'] = Y.ekle(f.astype('<u2' if len(v) < 65535 else '<u4'), 'SCALAR', 5123 if len(v) < 65535 else 5125, 34963)
        for c in n.get('children', []): gez(c, M)
    for i, n in enumerate(N):
        if n['name'] == 'Kokpit_Uzak': gez(i, np.eye(4))
    print(); print(f'     gövdede kalan {sil.sum()} lastik yüzü silindi'); return V, kim, CI, PV

KEN = (.10, .13, .055)
def isle(ad, a, bilgi, DOKU):
    J, B = glb(temel(A + ad + '.glb')); N = J['nodes']; ka = next(n for n in N if n['name'] == 'Kasa')
    if N[-1]['name'] == K.AD: ka['children'].remove(len(N) - 1); N.pop(); J['meshes'].pop()
    KS = np.array(ka.get('translation', [0, 0, 0]), float); OL = N[J['scenes'][0]['nodes'][0]].get('scale', [1])[0]   # görünen boy = OL * (V + KS)
    Y = Yazici(J, B); uri = lambda i: J['images'][J['textures'][i]['source']]['uri']; G = []   # gövde parçaları (tekerler değil)
    def gez(i):
        if N[i]['name'].startswith('Teker'): return
        if 'mesh' in N[i]:
            for p in J['meshes'][N[i]['mesh']]['primitives']:
                if J['materials'][p['material']]['name'].startswith('govde') and N[i]['name'] != K.AD: G.append((N[i], p))
        for c in N[i].get('children', []): gez(c)
    gez(N.index(ka)); V = []; kim = []
    for k, (n, p) in enumerate(G):
        ix = K.dizi(J, B, p['indices'])[:, 0].astype(int); v = np.concatenate([K.dizi(J, B, p['attributes'][q]) for q in ('POSITION', 'NORMAL', 'TEXCOORD_0')], 1)[ix].reshape(-1, 3, 8); V.append(v); kim += [k] * len(v)
    V = np.concatenate(V); kim = np.array(kim); ESKI = [np.concatenate([K.dizi(J, B, p['attributes'][q]) for q in ('POSITION', 'NORMAL', 'TEXCOORD_0')], 1)[K.dizi(J, B, p['indices'])[:, 0].astype(int)].reshape(-1, 3, 8) for n in N if n['name'] == 'Cam' and 'mesh' in n for p in J['meshes'][n['mesh']]['primitives']]; ESKI = np.concatenate(ESKI) if ESKI else None
    CAM_IC, PV = [], []
    if ad in JANT: V, kim, CAM_IC, PV = tekerler(ad, J, B, Y, V, kim)
    if a:
        m0 = J['materials'][G[0][1]['material']]; ru = uri(m0['pbrMetallicRoughness']['baseColorTexture']['index']); nu = uri(m0['normalTexture']['index']); mus = {uri(m['extras']['sc']['mos']) for m in J['materials'] if m['name'].startswith('govde')}
        rgb = np.array(Image.open(io.BytesIO(temel(os.path.normpath(A + ru)))).convert('RGB')); M = maske(rgb, a); lum = rgb.astype(float) @ [.3, .59, .11]; top = nd.gaussian_filter(np.where(M, lum, 0), 9) / np.maximum(nd.gaussian_filter(M.astype(float), 9), 1e-3)
        uv = np.einsum('sk,fkd->fsd', ORN, V[:, :, 6:8]); pay = uv_oku(M, uv).mean(1); boya = pay > .5; W = birles(V, kaynak(V[:, :, :3].reshape(-1, 3)).reshape(-1, 3)); X = np.zeros((W.max() + 1, 3)); X = np.stack([np.bincount(W.reshape(-1), V[:, :, q].reshape(-1)) for q in range(3)], 1) / np.maximum(np.bincount(W.reshape(-1)), 1)[:, None]; iyi = (W[:, 0] != W[:, 1]) & (W[:, 1] != W[:, 2]) & (W[:, 0] != W[:, 2]); V, W, kim, boya, pay = V[iyi], W[iyi], kim[iyi], boya[iyi], pay[iyi]
        Yk, Nf, al = duzelt(X, W, boya); C = kose_normal(W, Nf, al); V[:, :, :3] = Yk[W]; V[:, :, 3:6] = np.where(boya[:, None, None], C, V[:, :, 3:6])
        # tam boyalı yüzler: dokusuz, tek renk parlak malzeme (komşu parçadan sızma ve kesik çizgi olmaz)
        ko = {}
        for f, w in enumerate(W):
            for q in range(3): ko.setdefault(tuple(sorted((w[q], w[(q + 1) % 3]))), []).append(f)
        vt = np.bincount(W.reshape(-1), np.repeat(pay, 3)) / np.maximum(np.bincount(W.reshape(-1)), 1); kom = vt[W].min(1); o = V[:, :, :3].mean(1); ek_ = np.zeros(len(V), bool)
        for (x0, x1), (y0, y1), (z0, z1) in TEMIZ.get(ad, ()): ek_ |= (o[:, 2] > z0) & (o[:, 2] < z1) & (o[:, 1] > y0) & (o[:, 1] < y1) & (np.abs(o[:, 0]) >= x0) & (np.abs(o[:, 0]) < x1)
        pay = np.where(ek_, 1., pay); boya |= ek_; saf = (pay > .86) | (pay > .45) & (kom > .74)
        for _ in range(3):
            s = np.zeros(len(W)); t = np.zeros(len(W))
            for fs in ko.values():
                if len(fs) == 2: s[fs[0]] += saf[fs[1]]; s[fs[1]] += saf[fs[0]]; t[fs[0]] += 1; t[fs[1]] += 1
            saf |= (s >= 2) & (pay > .55) | (s >= 3) & (pay > .2)
        V, W, saf, kim, yr = yarik(V, W, saf, kim); boya = np.concatenate([boya, saf[len(boya):]]); print(f'{ad:12} {yr} yüzle yarık kapandı')
        lin = [((c / 255 + .055) / 1.055) ** 2.4 if c / 255 > .04045 else c / 255 / 12.92 for c in a['renk']]; mt = len(J['materials']); J['materials'].append({'name': 'govde_parlak', 'pbrMetallicRoughness': {'baseColorFactor': [round(x, 5) for x in lin] + [1], 'metallicFactor': a['met'], 'roughnessFactor': round(1 - a['puz'], 3)}})
        V, saf, kim, CAMLAR, FIT, EK = pencereler(ad, a, V, saf, kim, bilgi, V_lum(rgb, V, saf), ESKI, KS, OL, PV); FIT = np.concatenate([FIT, *CAM_IC])
        for k, (n, p) in enumerate(G):
            me = J['meshes'][n['mesh']]; me['primitives'].remove(p); q = kim == k
            if (q & ~saf).any(): me['primitives'].append(Y.parca(V[q & ~saf], p['material']))
            if (q & saf).any(): me['primitives'].append(Y.parca(np.concatenate([V[q & saf], EK['parlak']]) if k == 0 and 'parlak' in EK else V[q & saf], mt))
        # doku: boya bölgesi düz renk; çizgi ve leke gider, kapı aralıkları ayrıca çizilir
        ciz = M & (lum < 0); e, n = nd.label(ciz, np.ones((3, 3))); kut = nd.find_objects(e); s = nd.sum(ciz, e, range(1, n + 1)); uzun = np.array([max(b[0].stop - b[0].start, b[1].stop - b[1].start) for b in kut]) if n else np.zeros(0); ciz = np.isin(e, 1 + np.nonzero((uzun > 26) & (s < uzun * 7))[0]); g = np.where(ciz, .45, 1.)
        Ms = nd.binary_dilation(M, iterations=1); yum = np.clip(nd.gaussian_filter(Ms.astype(float), .8) * 1.4 - .2, 0, 1)[..., None]; DOKU.setdefault(ru, ('renk', rgb * (1 - yum) + np.array(a['renk']) * nd.gaussian_filter(g, .5)[..., None] * yum))
        tk = np.zeros(M.shape, bool)   # teker parçalarının dokudaki yeri
        for n in N:
            if n['name'] == 'Tekerlek_ag':
                for p in J['meshes'][n['mesh']]['primitives']:
                    t = K.dizi(J, B, p['attributes']['TEXCOORD_0'])[K.dizi(J, B, p['indices'])[:, 0].astype(int)].reshape(-1, 3, 2); w = np.array([(i / 14, j / 14, 1 - i / 14 - j / 14) for i in range(15) for j in range(15 - i)]); q = np.einsum('sk,fkd->fsd', w, t) * [M.shape[1], M.shape[0]]; q = np.floor(q).astype(int) % M.shape[0]; tk[q[..., 1], q[..., 0]] = True
        if a.get('jant'): tk = nd.binary_dilation(tk, iterations=2); v = DOKU[ru][1]; g3 = (rgb @ [.3, .59, .11])[..., None] * np.array([.42, .43, .46]); lk = nd.binary_dilation(M, iterations=3) & tk; DOKU[ru] = ('renk', np.where(lk[..., None], g3, v)); yum = yum * ~lk[..., None]
        for mu in mus:
            q = np.array(Image.open(io.BytesIO(temel(os.path.normpath(A + mu)))).convert('RGBA')).astype(float); my = yum if q.shape[0] == yum.shape[0] else np.array(Image.fromarray((yum[..., 0] * 255).astype('u1')).resize(q.shape[1::-1]))[..., None] / 255.; h = q.copy(); h[..., 0] = a['met'] * 255; h[..., 3] = a['puz'] * 255; DOKU.setdefault(mu, ('mos', q * (1 - my) + h * my))
        nn = np.array(Image.open(io.BytesIO(temel(os.path.normpath(A + nu)))).convert('RGB')).astype(float); my = np.array(Image.fromarray((yum[..., 0] * 255).astype('u1')).resize(nn.shape[1::-1]))[..., None] / 255.; DOKU.setdefault(nu, ('normal', nn * (1 - my * .8) + np.array([128, 128, 255]) * my * .8))
        if ad == 'Toros': DOKU['_maske'] = M, nd.binary_dilation(tk, iterations=2)
        print(f'{ad:12} boya {boya.sum()} / {len(boya)} yüz, saf {saf.sum()}, kayma ort {np.linalg.norm(Yk - X, axis=1)[np.unique(W[boya])].mean() * 1000:.1f} mm')
    else:
        for k, (n, p) in enumerate(G): J['meshes'][n['mesh']]['primitives'].remove(p)
        V, saf, kim, CAMLAR, FIT, EK = pencereler(ad, None, V, np.zeros(len(V), bool), kim, bilgi, None, ESKI, KS, OL, PV)
        for k, (n, p) in enumerate(G): J['meshes'][n['mesh']]['primitives'].append(Y.parca(V[kim == k], p['material']))
    if 'plaka' in EK: J['images'].append({'uri': '../Dokular/plakalar.jpg', 'mimeType': 'image/jpeg'}); J['textures'].append({'source': len(J['images']) - 1}); J['materials'].append({'name': 'plaka', 'pbrMetallicRoughness': {'baseColorTexture': {'index': len(J['textures']) - 1}, 'metallicFactor': 0, 'roughnessFactor': .32}}); J['meshes'][G[0][0]['mesh']]['primitives'].append(Y.parca(EK['plaka'], len(J['materials']) - 1))
    for et, (rk, me_, pz, isi) in {'kenar': (KEN, 0, .5, None), 'farcam': ((.42, .46, .50), .55, .95, (.07, .075, .08)), 'sinyal': ((.75, .22, .01), .1, .92, (.16, .04, 0)), 'far': ((.80, .85, .90), .1, .96, (1.1, 1.2, 1.3)), 'stop': ((.34, .006, .010), .15, .95, (.05, .0, .0)), 'stopisik': ((.7, .02, .02), .1, .9, (1.2, .03, .03)), 'kapak': ((.42, .006, .010), .2, .85, None), 'gri': ((.55, .56, .58), .9, .72, None), 'taban': ((.012, .012, .014), .3, .6, None)}.items():
        if et in EK:
            J['materials'].append({'name': 'ek_' + et, 'pbrMetallicRoughness': {'baseColorFactor': [*rk, 1], 'metallicFactor': me_, 'roughnessFactor': round(1 - pz, 2)}, **({'emissiveFactor': list(isi)} if isi else {})}); J['meshes'][G[0][0]['mesh']]['primitives'].append(Y.parca(EK[et], len(J['materials']) - 1))
    if FIT is not None:
        J['materials'].append({'name': 'govde_fitil', 'pbrMetallicRoughness': {'baseColorFactor': [.006, .006, .007, 1], 'metallicFactor': 0, 'roughnessFactor': .42}, 'doubleSided': True}); J['meshes'][G[0][0]['mesh']]['primitives'].append(Y.parca(FIT, len(J['materials']) - 1))
    if CAMLAR:
        eski = [n for n in N if n['name'] == 'Cam' and 'mesh' in n]; cmat = None; cv = [x for x, _, _ in CAMLAR]
        for n in eski:   # gövdenin eski, tırtıklı camı: pencerelerin dışında kalan (ayna, far) parçası durur
            for p in J['meshes'][n['mesh']]['primitives']:
                v = np.concatenate([K.dizi(J, B, p['attributes'][q]) for q in ('POSITION', 'NORMAL', 'TEXCOORD_0')], 1)[K.dizi(J, B, p['indices'])[:, 0].astype(int)].reshape(-1, 3, 8); tut = np.ones(len(v), bool)
                for _, W2, R in CAMLAR: q = v[:, :, :3].mean(1) @ R.T; tut &= ~((nd.maximum_filter(W2['g'], 9)[np.clip(((q[:, 1] - W2['ys'][0]) / .01).round().astype(int), 0, len(W2['ys']) - 1), np.clip(((q[:, 0] - W2['xs'][0]) / .01).round().astype(int), 0, len(W2['xs']) - 1)] > -.2) & (np.abs(q[:, 2] - W2['S'](q[:, 0], q[:, 1])) < .14))
                cv.append(v[tut]); cmat = p['material']
        cv = np.concatenate([x for x in cv if x is not None and len(x)])
        if eski: J['meshes'][eski[0]['mesh']]['primitives'] = [Y.parca(cv, cmat)]
        else:
            J['materials'].append({'name': 'Cam', 'pbrMetallicRoughness': {'baseColorFactor': [.02, .03, .035, .40], 'metallicFactor': 0, 'roughnessFactor': .05}, 'alphaMode': 'BLEND', 'extras': {'sc': {'sh': 'SC_AracCam', 'sayi': {'_Duz': 1}}}})
            J['meshes'].append({'name': 'Cam', 'primitives': [Y.parca(cv, len(J['materials']) - 1)]}); N.append({'name': 'Cam', 'mesh': len(J['meshes']) - 1}); ka['children'].append(len(N) - 1)
    B2 = topla(J, B); K.yaz(A + ad + '.glb', J, B2)

def kaplama(M, SEC, tk):   # Toros kaplamaları: boya parçasının kenarında kalan krem şeritler desenle dolar, sarı taksi canlanır
    for f in ('Taksi', 'TorosAlev', 'TorosBuz', 'TorosAy', 'TorosGalaksi'):
        y = A + 'Boya_' + f + '.jpg'; q = np.array(Image.open(io.BytesIO(temel(y))).convert('RGB')); eski = np.array(Image.open(io.BytesIO(temel(os.path.normpath(A + SEC)))).convert('RGB')).astype(float); fark = np.abs(q.astype(float) - eski).sum(2); D = nd.binary_erosion(M & (fark > 60), iterations=2); G = nd.binary_dilation(M, iterations=2) & nd.binary_dilation(D, iterations=11) & ~tk
        if f == 'Taksi':
            z = q.astype(float); s = (z.max(2) - z.min(2)) / np.maximum(z.max(2), 1); t = G & (s > .45) & (z[..., 0] > 110); q = np.where((t & (s > .5))[..., None], np.array([255, 190, 0]), z).astype('u1'); D = nd.binary_erosion(M & ((fark > 60)), iterations=2)
        if f == 'TorosAy': z = q.astype(float); q = np.where((D & (z[..., 0] > z[..., 1] * 1.9))[..., None], np.array([206, 8, 18]), q).astype('u1')   # tek ve canlı kırmızı
        ix = nd.distance_transform_edt(~D, return_distances=False, return_indices=True); q = np.where((G & ~D)[..., None], q[ix[0], ix[1]], q); Image.fromarray(q).save(y, quality=94, subsampling=0)

def sade(sec):
    """Yüz sayısını düşürür ve uzak görünümü (_LOD1) ekler: arac_sade.mjs"""
    subprocess.check_call(['node', os.path.join(os.path.dirname(os.path.abspath(__file__)), 'arac_sade.mjs'), *[A + a + '.glb' for a in sec]])
def main():
    PR.plaka_dokusu(KOK + '/Dokular/plakalar.jpg')
    L = json.load(open(KOK + '/Veri/araclar.json'))['araclar']; bilgi = {os.path.basename(a['model']): a for a in L.values() if a.get('model')}; DOKU = {}; sec = sys.argv[1:] or [*AYAR, 'Uaz']
    for ad in sec: isle(ad, AYAR.get(ad), bilgi[ad], DOKU)
    M, TK = DOKU.pop('_maske', None) or (None, None)
    for u, (tur, v) in DOKU.items():
        y = os.path.normpath(A + u); g = Image.fromarray(v.clip(0, 255).round().astype('u1')); g.save(y, **({'quality': 94, 'subsampling': 0} if y.endswith('.jpg') else {'optimize': True}))
    if M is not None: kaplama(M, next(u for u, (t, _) in DOKU.items() if t == 'renk'), TK)
    sys.argv = [sys.argv[0], *sec]; K.main(); sade(sec)
if __name__ == '__main__': main()
