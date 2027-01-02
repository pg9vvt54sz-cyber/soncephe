"""Koşum atı: yumuşak birleşimli kapsüllerden (SDF) yüzey; üç ayrıntı düzeyi bpy Decimate ile. Çıktı: at.npz"""
import sys, numpy as np, bpy
from skimage.measure import marching_cubes
h = .018; X = np.arange(-.42, .42, h); Y = np.arange(-.03, 1.95, h); Z = np.arange(-1.15, 1.35, h); G = np.stack(np.meshgrid(X, Y, Z, indexing='ij'), -1); ax = np.abs(G[..., 0])
def kap(a, b, ra, rb, olc=(1, 1, 1), ayna=True):
    p = G.copy(); p[..., 0] = ax if ayna else p[..., 0]; p = p / olc; a, b = np.array(a, float) / olc, np.array(b, float) / olc; d = b - a; t = np.clip(((p - a) @ d) / (d @ d + 1e-9), 0, 1); return (np.linalg.norm(p - a - t[..., None] * d, axis=-1) - (ra + (rb - ra) * t)) * min(olc)
def sm(a, b, k): h_ = np.clip(.5 + .5 * (b - a) / k, 0, 1); return b * (1 - h_) + a * h_ - k * h_ * (1 - h_)
# baş +z
D = kap((0, 1.13, -.52), (0, 1.10, .1), .30, .285, (.92, 1, 1)); D = sm(D, kap((0, 1.12, .1), (0, 1.14, .46), .285, .25, (.86, 1.08, 1)), .12); D = sm(D, kap((.10, 1.14, -.62), (.12, .98, -.66), .22, .17), .10) # gövde, göğüs, sağrı
D = sm(D, kap((0, 1.2, .5), (0, 1.62, .86), .2, .115, (.62, 1, 1)), .13); D = sm(D, kap((0, 1.68, .92), (0, 1.40, 1.16), .105, .062, (.78, 1, 1)), .05); D = sm(D, kap((0, 1.58, .93), (.0, 1.5, 1.0), .085, .07, (.62, 1, 1)), .05); D = sm(D, kap((0, 1.38, 1.17), (0, 1.35, 1.19), .062, .055, (.85, 1, 1)), .04); D = sm(D, kap((.05, 1.74, .87), (.066, 1.88, .87), .032, .008, (1, 1, .8)), .02)
L = [[(.15, 1.08, .42), (.14, .78, .44), .135, .075], [(.14, .78, .44), (.13, .5, .46), .07, .046], [(.13, .5, .46), (.13, .46, .465), .052, .05], [(.13, .46, .465), (.13, .16, .46), .036, .034], [(.13, .17, .46), (.13, .07, .5), .042, .04], [(.13, .06, .5), (.13, .0, .52), .05, .064],
 [(.14, 1.04, -.68), (.15, .78, -.62), .19, .11], [(.15, .78, -.62), (.14, .54, -.84), .095, .05], [(.14, .54, -.84), (.14, .5, -.85), .055, .05], [(.14, .5, -.85), (.14, .17, -.80), .04, .036], [(.14, .17, -.80), (.14, .07, -.76), .043, .042], [(.14, .06, -.76), (.14, .0, -.74), .05, .064]]
for a, b, ra, rb in L: D = sm(D, kap(a, b, ra, rb), .035)
kuyruk = sm(kap((0, 1.28, -.88), (0, 1.14, -1.0), .045, .06, ayna=False), kap((0, 1.14, -1.0), (0, .62, -1.03), .07, .03, ayna=False), .05); yele = kap((0, 1.44, .58), (.0, 1.78, .84), .07, .05, (.34, 1, 1.6)); yele = np.minimum(yele, kap((0, 1.80, .92), (0, 1.66, 1.03), .035, .02, (.9, 1, 1))); D = np.minimum(D, np.minimum(kuyruk, yele))
V, F, N, _ = marching_cubes(D, 0, spacing=(h,) * 3); V += (X[0], Y[0], Z[0]); O = {}
me = bpy.data.meshes.new('at'); me.from_pydata(V.tolist(), [], F.tolist()); ob = bpy.data.objects.new('at', me); bpy.context.scene.collection.objects.link(ob)
for d, n in enumerate((3600, 1100, 320)):
    m = ob.modifiers.new('d', 'DECIMATE'); m.ratio = n / len(F); e = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()).data; P = np.array([v.co[:] for v in e.vertices]); T = np.array([p.vertices[:] for p in e.polygons]); ob.modifiers.remove(m); fn = np.cross(P[T[:, 1]] - P[T[:, 0]], P[T[:, 2]] - P[T[:, 0]]); i = np.clip(((P + fn[0] * 0 - (X[0], Y[0], Z[0])) / h).round().astype(int), 1, np.array(D.shape) - 2); g = np.stack([D[i[:, 0] + 1, i[:, 1], i[:, 2]] - D[i[:, 0] - 1, i[:, 1], i[:, 2]], D[i[:, 0], i[:, 1] + 1, i[:, 2]] - D[i[:, 0], i[:, 1] - 1, i[:, 2]], D[i[:, 0], i[:, 1], i[:, 2] + 1] - D[i[:, 0], i[:, 1], i[:, 2] - 1]], -1); g /= np.linalg.norm(g, axis=1, keepdims=True) + 1e-9
    ters = np.einsum('ij,ij->i', fn, g[T].mean(1)) < 0; T[ters] = T[ters][:, ::-1]; kil = np.minimum(kuyruk, yele)[i[:, 0], i[:, 1], i[:, 2]] < h * .8; O[f'P{d}'], O[f'N{d}'], O[f'T{d}'], O[f'K{d}'] = P, g, T, kil; print(d, len(T))
np.savez_compressed(sys.argv[1], **O)
