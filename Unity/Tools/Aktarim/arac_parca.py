"""arac_parlat.py'nin kurduğu parçalar: lastik ve jant, çamurluk içi, kapı/kaput aralığı, far, motor bölmesi. Dönen her ağ (n,3,8): konum, normal, uv."""
import numpy as np
from scipy import ndimage as nd

def yuz(T, N): return np.concatenate([np.asarray(T, float), np.asarray(N, float), np.zeros((len(T), 3, 2))], 2)
def yonelt(V):
    c = np.cross(V[:, 1, :3] - V[:, 0, :3], V[:, 2, :3] - V[:, 0, :3]); t = (c * V[:, :, 3:6].sum(1)).sum(1) < 0; V = V.copy(); V[t] = V[t][:, ::-1]; return V[np.linalg.norm(c, axis=1) > 1e-10]
def cevir(prof, n=40, a0=0., a1=2 * np.pi, ters=1, keskin=()):
    """x ekseni çevresinde döndürülmüş yüzey. prof: (x, yarıçap)."""
    p = np.array(prof, float); d = np.diff(p, axis=0); nr = np.stack([-d[:, 1], d[:, 0]], 1); nr /= np.linalg.norm(nr, axis=1, keepdims=True) + 1e-12; nr *= ters
    a = np.linspace(a0, a1, n + 1); L = []
    kos = np.zeros((len(d), 2, 2))
    for i in range(len(d)):
        kos[i, 0] = nr[i] if i == 0 or i in keskin else nr[i - 1] + nr[i]; kos[i, 1] = nr[i] if i == len(d) - 1 or i + 1 in keskin else nr[i] + nr[i + 1]
    kos /= np.linalg.norm(kos, axis=2, keepdims=True) + 1e-12; P = lambda q, t: np.stack([np.full_like(t, q[0]), q[1] * np.cos(t), q[1] * np.sin(t)], 1)
    for i in range(len(d)):
        A, B, C, D = P(p[i], a[:-1]), P(p[i + 1], a[:-1]), P(p[i + 1], a[1:]), P(p[i], a[1:]); a_, b_, c_, d_ = P(kos[i, 0], a[:-1]), P(kos[i, 1], a[:-1]), P(kos[i, 1], a[1:]), P(kos[i, 0], a[1:])
        L += [yuz(np.stack([A, B, C], 1), np.stack([a_, b_, c_], 1)), yuz(np.stack([A, C, D], 1), np.stack([a_, c_, d_], 1))]
    return yonelt(np.concatenate(L))
def kutu(m, e, R=np.eye(3), pah=.25):
    """Üst kenarı kırık kutu: m merkez, e yarı boylar, +x yüzü pahlı."""
    x, y, z = e; k = pah * min(y, z); A = np.array([[-x, -y, -z], [-x, y, -z], [-x, y, z], [-x, -y, z]]); B = np.array([[x - k, -y, -z], [x - k, y, -z], [x - k, y, z], [x - k, -y, z]]); C = np.array([[x, -y + k, -z + k], [x, y - k, -z + k], [x, y - k, z - k], [x, -y + k, z - k]]); T = []
    for a, b in ((A, B), (B, C)):
        for i in range(4): j = (i + 1) % 4; T += [[a[i], b[i], b[j]], [a[i], b[j], a[j]]]
    T += [[C[0], C[1], C[2]], [C[0], C[2], C[3]]]; T = np.array(T); n = np.cross(T[:, 1] - T[:, 0], T[:, 2] - T[:, 0]); n /= np.linalg.norm(n, axis=1, keepdims=True); t = (n * T.mean(1)).sum(1) < 0; T[t] = T[t][:, ::-1]; n[t] *= -1
    return yuz(T @ R.T + m, np.repeat((n @ R.T)[:, None], 3, 1))
def dondur(V, R): V = V.copy(); V[:, :, :3] = V[:, :, :3] @ R.T; V[:, :, 3:6] = V[:, :, 3:6] @ R.T; return V
def donx(a): c, s = np.cos(a), np.sin(a); return np.array([[1, 0, 0], [0, c, -s], [0, s, c]])

def teker(r, w, tur, kol, yon):
    """Dış yüzü +x olan teker; yon -1 ise aynalanır. Dönen: {'lastik', 'jant', 'beyaz'}."""
    h = w / 2; j = .70 if tur != 'klasik' else .66
    las = [cevir([(-.94 * h, j * r), (-h, .80 * r), (-h, .92 * r), (-.90 * h, .975 * r), (-.72 * h, r), (-.40 * h, r), (-.38 * h, .972 * r), (-.28 * h, .972 * r), (-.26 * h, r), (.26 * h, r), (.28 * h, .972 * r), (.38 * h, .972 * r), (.40 * h, r), (.72 * h, r), (.90 * h, .975 * r), (h, .92 * r), (h, .80 * r), (.94 * h, j * r)], 44, keskin=(5, 6, 7, 8, 9, 10, 11, 12)), cevir([(-.3 * h, .02 * r), (-.3 * h, j * r)], 28, ters=-1)]
    jan = [cevir([(.94 * h, j * r), (.98 * h, (j - .015) * r), (.90 * h, (j - .045) * r), (.60 * h, (j - .07) * r), (-.3 * h, (j - .09) * r)], 44, keskin=(2,))]; by = []
    if tur == 'klasik':
        by.append(cevir([(1.004 * h, .735 * r), (1.012 * h, .75 * r), (1.012 * h, .86 * r), (1.004 * h, .875 * r)], 44))
        jan += [cevir([(.70 * h, (j - .06) * r), (.62 * h, .54 * r), (.66 * h, .50 * r), (.90 * h, .44 * r), (1.02 * h, .30 * r), (1.08 * h, .12 * r), (1.09 * h, .001 * r)], 40)]
        for i in range(12): jan.append(dondur(kutu(np.array([.68 * h, .565 * r, 0]), (.05 * h, .035 * r, .030 * r)), donx(i * np.pi / 6)))
    elif tur == 'celik':
        jan += [cevir([(.62 * h, (j - .07) * r), (.50 * h, .55 * r), (.62 * h, .46 * r), (.66 * h, .30 * r), (.52 * h, .24 * r), (.55 * h, .17 * r), (.82 * h, .15 * r), (.88 * h, .10 * r), (.89 * h, .001 * r)], 40, keskin=(5, 6))]
        for i in range(10): las.append(dondur(kutu(np.array([.545 * h, .55 * r, 0]), (.06 * h, .034 * r, .055 * r), pah=.5), donx(i * np.pi / 5)))
    else:
        jan += [cevir([(-.12 * h, .06 * r), (-.12 * h, .44 * r), (-.20 * h, .44 * r)], 32, ters=-1, keskin=(1,)), cevir([(.52 * h, .17 * r), (.74 * h, .155 * r), (.80 * h, .11 * r), (.82 * h, .001 * r)], 24)]
        for i in range(kol):
            for a in ((0,) if tur == 'tek' else (-.115, .115)):   # ikili kol: göbekte birleşir, kasnakta açılır
                u0, u1 = np.array([.58 * h, .10 * r, 0]), np.array([.80 * h, (j - .035) * r * np.cos(a), (j - .035) * r * np.sin(a)]); d = u1 - u0; b = np.linalg.norm(d); d /= b; z = np.cross(np.array([1., 0, 0]), d); z /= np.linalg.norm(z); x = np.cross(d, z); g = (.050 if tur == 'tek' else .026) * r; jan.append(dondur(kutu((u0 + u1) / 2, (.11 * h, b / 2, g), np.stack([x, d, z], 1), .35), donx(2 * np.pi * i / kol)))
    o = {'lastik': np.concatenate(las), 'jant': np.concatenate(jan)}
    if by: o['beyaz'] = np.concatenate(by)
    if yon < 0:
        for k in o: v = o[k].copy(); v[:, :, 0] *= -1; v[:, :, 3] *= -1; o[k] = v[:, ::-1]
    return o

def camurluk(c, R, xi, xd, s):
    """Tekerin üstünü örten siyah davlumbaz: yarım boru ve iç duvar. c teker merkezi (y, z)."""
    a = np.linspace(-np.pi / 2 - .35, np.pi / 2 + .35, 2); V = cevir([(s * xi, .05), (s * xi, R), (s * xd, R)], 26, a[0], a[1], keskin=(1,)); V[:, :, 1] += c[0]; V[:, :, 2] += c[1]; return V

class Izgara:
    """Bir yönden bakınca en dıştaki sacın derinliği (1 cm ızgara)."""
    def __init__(s, P, sinir, h=.01):
        s.h, (s.x0, x1, s.y0, y1) = h, sinir; nx, ny = int((x1 - s.x0) / h), int((y1 - s.y0) / h); xs, ys = s.x0 + (np.arange(nx) + .5) * h, s.y0 + (np.arange(ny) + .5) * h; D = np.full((ny, nx), -9.); mn, mx = P.min(1), P.max(1)
        for q in np.nonzero((mx[:, 0] > s.x0) & (mn[:, 0] < x1) & (mx[:, 1] > s.y0) & (mn[:, 1] < y1))[0]:
            a, b, c = P[q]; i0, i1 = max(0, int((mn[q, 0] - s.x0) / h - .5)), min(nx - 1, int((mx[q, 0] - s.x0) / h + .5)); j0, j1 = max(0, int((mn[q, 1] - s.y0) / h - .5)), min(ny - 1, int((mx[q, 1] - s.y0) / h + .5)); d = (b[1] - c[1]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[1] - c[1])
            if abs(d) < 1e-9 or i1 < i0 or j1 < j0: continue
            X, Q = np.meshgrid(xs[i0:i1 + 1], ys[j0:j1 + 1]); u = ((b[1] - c[1]) * (X - c[0]) + (c[0] - b[0]) * (Q - c[1])) / d; w = ((c[1] - a[1]) * (X - c[0]) + (a[0] - c[0]) * (Q - c[1])) / d; k = 1 - u - w; z = u * a[2] + w * b[2] + k * c[2]; k = D[j0:j1 + 1, i0:i1 + 1]; m = (u >= -1e-6) & (w >= -1e-6) & (1 - u - w >= -1e-6) & (z > k); k[m] = z[m]
        s.dolu = D > -8; ix = nd.distance_transform_edt(~s.dolu, return_distances=False, return_indices=True); s.D = D[ix[0], ix[1]]; s.S = nd.gaussian_filter(s.D, 1.2)
    def al(s, x, y, S=None): return nd.map_coordinates(s.S if S is None else S, [(np.asarray(y) - s.y0) / s.h - .5, (np.asarray(x) - s.x0) / s.h - .5], order=1, mode='nearest')
    def normal(s, x, y): e = .015; n = np.stack([-(s.al(x + e, y) - s.al(x - e, y)) / (2 * e), -(s.al(x, y + e) - s.al(x, y - e)) / (2 * e), np.ones_like(x)], -1); return n / np.linalg.norm(n, axis=-1, keepdims=True)

def aralik(I, R, yol, en=.0032, kapali=False):
    """Kapı, kaput ve bagaj aralığı: sacın üstüne oturan ince koyu çizgi. yol: izdüşüm düzleminde köşeler (köşeler yuvarlanır)."""
    q = np.array(yol, float); q = np.concatenate([q, q[:1]]) if kapali else q; u = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]); n = max(3, int(u[-1] / .02)); t = np.linspace(0, u[-1], n); p = np.stack([np.interp(t, u, q[:, 0]), np.interp(t, u, q[:, 1])], 1); p = nd.gaussian_filter1d(p, 2.2, axis=0, mode='wrap' if kapali else 'nearest')
    z = I.al(p[:, 0], p[:, 1]); N = I.normal(p[:, 0], p[:, 1]); P = np.stack([p[:, 0], p[:, 1], z], 1) + N * .0022; tg = np.gradient(P, axis=0); tg /= np.linalg.norm(tg, axis=1, keepdims=True) + 1e-12; y = np.cross(N, tg); y /= np.linalg.norm(y, axis=1, keepdims=True) + 1e-12; A, B = P - y * en, P + y * en; ok = (np.abs(np.diff(z)) < .035) & (N[:-1, 2] > .25) & (N[1:, 2] > .25)
    T = np.concatenate([np.stack([A[:-1], B[:-1], B[1:]], 1)[ok], np.stack([A[:-1], B[1:], A[1:]], 1)[ok]]); M = np.concatenate([np.stack([N[:-1], N[:-1], N[1:]], 1)[ok], np.stack([N[:-1], N[1:], N[1:]], 1)[ok]]); return dondur(yonelt(yuz(T, M)), R.T)
def yama(I, R, cok, kalk=.004, ad=.012, yuv=2.2):
    """Çokgenin içini kaplayan, sacı izleyen parça (far, cam altı). Dönen: ağ ve kenar eğrisi için ızgara."""
    from scipy.spatial import Delaunay
    c = np.array(cok, float); xs = np.arange(c[:, 0].min() - .05, c[:, 0].max() + .05, .005); ys = np.arange(c[:, 1].min() - .05, c[:, 1].max() + .05, .005); X, Y = np.meshgrid(xs, ys); m = np.zeros(X.shape, bool); j = len(c) - 1; ic = np.zeros(X.shape, bool)
    for i in range(len(c)):
        k = ((c[i, 1] > Y) != (c[j, 1] > Y)) & (X < (c[j, 0] - c[i, 0]) * (Y - c[i, 1]) / (c[j, 1] - c[i, 1] + 1e-12) + c[i, 0]); ic ^= k; j = i
    g = nd.gaussian_filter(ic.astype(float), yuv) - .5; return dict(g=g, xs=xs, ys=ys, S=lambda x, y: I.al(x, y) + kalk)
