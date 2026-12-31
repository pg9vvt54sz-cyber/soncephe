#!/usr/bin/env python3
"""Sarı taksinin boyası araç yüzeyine göre yeniden çizilir (lekesiz sarı, düzgün damalı şerit); alevli Toros'un arka direğindeki yanlış renk silinir. arac_parlat.py Toros/Taksi'den sonra çalışır."""
import sys, numpy as np
from PIL import Image
from scipy import ndimage as nd
import arac_ic_kesim as K, arac_parlat as AP
def yuzler(ad):
    J, B = AP.glb(open(AP.A + ad + '.glb', 'rb').read()); N = J['nodes']; L = []
    def gez(i, M):
        n = N[i]; M = M @ K.matris(n)
        if 'mesh' in n and n['name'] != 'Govde_Ic' and '_LOD1' not in n['name']:
            for p in J['meshes'][n['mesh']]['primitives']:
                if J['materials'][p['material']]['name'] != 'govde_parlak': continue
                i3 = K.dizi(J, B, p['indices'])[:, 0].astype(int); a = p['attributes']; v = K.dizi(J, B, a['POSITION']) @ M[:3, :3].T + M[:3, 3]; h = K.dizi(J, B, a['NORMAL']) @ M[:3, :3].T; L.append(np.concatenate([v, h, K.dizi(J, B, a['TEXCOORD_0'])], 1)[i3].reshape(-1, 3, 8))
        for c in n.get('children', []): gez(c, M)
    gez(J['scenes'][0]['nodes'][0], np.eye(4)); return np.concatenate(L)
def doku_yeri(F, n):
    """Her doku noktasının araç üstündeki yeri ve yönü."""
    P = np.full((n, n, 6), np.nan)
    for f in F:
        uv = f[:, 6:8] * n; a, b = np.floor(uv.min(0)).astype(int), np.ceil(uv.max(0)).astype(int) + 1; a, b = np.maximum(a, 0), np.minimum(b, n)
        if (b <= a).any(): continue
        X, Y = np.meshgrid(np.arange(a[0], b[0]) + .5, np.arange(a[1], b[1]) + .5); (x0, y0), (x1, y1), (x2, y2) = uv; d = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2)
        if abs(d) < 1e-9: continue
        u = ((y1 - y2) * (X - x2) + (x2 - x1) * (Y - y2)) / d; v = ((y2 - y0) * (X - x2) + (x0 - x2) * (Y - y2)) / d; w = 1 - u - v; t = np.minimum(np.minimum(u, v), w) > -.08
        if t.any(): P[a[1]:b[1], a[0]:b[0]][t] = (u[..., None] * f[0, :6] + v[..., None] * f[1, :6] + w[..., None] * f[2, :6])[t]
    return P
def main():
    n = 2048; y = AP.A + 'Boya_Taksi.jpg'; q = Image.open(y).convert('RGB').resize((n, n), 3); q = np.array(q); F = yuzler('Taksi'); P = doku_yeri(F, n); D = ~np.isnan(P[..., 0]); print('taksi yüz', len(F), 'dolu %.3f' % D.mean(), 'alan', np.nanmin(P[..., :3], (0, 1)).round(2), np.nanmax(P[..., :3], (0, 1)).round(2))
    R = np.zeros((n, n, 3)); R[:] = (255, 190, 0); Y, Z = P[..., 1], P[..., 2]; k = .062; y0 = .735
    with np.errstate(invalid='ignore'): s = (Y > y0) & (Y < y0 + 2 * k) & (np.abs(P[..., 3]) > .55); c = (np.floor(Z / k) + np.floor((Y - y0) / k)) % 2 == 0; b = (np.abs(P[..., 3]) > .55) & ((np.abs(Y - y0 + .007) < .007) | (np.abs(Y - y0 - 2 * k - .007) < .007))
    R[s & c] = (14, 14, 15); R[s & ~c] = (240, 240, 236); R[b] = (14, 14, 15); ix = nd.distance_transform_edt(~D, return_distances=False, return_indices=True); uz = nd.distance_transform_edt(~D) < 8; Image.fromarray(np.where(uz[..., None], R[ix[0], ix[1]], q).astype('u1')).save(y, quality=93, subsampling=0)
    y = AP.A + 'Boya_TorosAlev.jpg'; q = np.array(Image.open(y).convert('RGB')); n = q.shape[0]; P = doku_yeri(yuzler('Toros'), n)
    with np.errstate(invalid='ignore'): t = (P[..., 2] < -.45) & (P[..., 1] > 1.10) & (np.abs(P[..., 0]) > .45)
    t = nd.binary_dilation(t, iterations=3) & ~(~nd.binary_dilation(t, iterations=0) & ~np.isnan(P[..., 0])); q[t] = (12, 12, 14); Image.fromarray(q).save(y, quality=94, subsampling=0)
if __name__ == '__main__': main()
