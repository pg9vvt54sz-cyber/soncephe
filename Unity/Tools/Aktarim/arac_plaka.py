#!/usr/bin/env python3
"""Gövdesi temiz olan araçlara (pembe üstü açık, siper tankı, makineli araç) ön ve arka plaka, eksik lambalar; pembe araçta sadeleştirme. Kaynak: TEMEL kaydı."""
import sys, numpy as np
import arac_ic_kesim as K, arac_parca as PR, arac_parlat as AP, arac_zirh as ZR
from arac_zirh import far, stop, lev
Y0 = {'PembeCabrio': (.60, .84), 'SiperTanki': (.80, .98), 'SiperTankiMG': (1.02, .95)}
def isle(ad):
    s = ZR.Kur(ad); J, B, N = s.J, s.B, s.N; T = []; OL = N[J['scenes'][0]['nodes'][0]].get('scale', [1])[0]
    def gez(i, M):
        n = N[i]; M = M @ K.matris(n)
        if any(q in n['name'] for q in ('_LOD1', '_LOD2', 'Teker', 'Kule', 'Namlu', 'palet', 'teker')): return
        if 'mesh' in n:
            for p in J['meshes'][n['mesh']]['primitives']: v = K.dizi(J, B, p['attributes']['POSITION']) @ M[:3, :3].T + M[:3, 3]; T.append(v[K.dizi(J, B, p['indices'])[:, 0].astype(int)].reshape(-1, 3, 3))
        for c in n.get('children', []): gez(c, M)
    gez(J['scenes'][0]['nodes'][0], np.eye(4)); P = np.concatenate(T); G = {}; ek = lambda *q: G.update(PR.kat(G, *q)); IO, IA = (PR.Izgara(P @ AP.DON[g].T, (-1.7, 1.7, .1, 2.4)) for g in ('on', 'arka')); zo = lambda x, y: float(IO.al(np.array([x]), np.array([y]))[0]); za = lambda x, y: -float(IA.al(np.array([-x]), np.array([y]))[0])
    print(ad, 'ölçek', OL, 'ön', [(round(y, 2), round(zo(0, y), 2)) for y in np.arange(.5, 1.5, .1)], 'arka', [(round(y, 2), round(za(0, y), 2)) for y in np.arange(.5, 1.6, .1)])
    for g, y in zip(('on', 'arka'), Y0[ad]): ek(PR.plaka(ad, *PR.plaka_yeri(P, g, 0, y)))
    if ad == 'SiperTanki':
        for i in (1, -1): x, y = i * .52, 1.12; ek(far((x, y, zo(x, y) + .05), (0, 0, 1), .085)); x, y = i * .62, 1.12; ek(stop((x, y, za(x, y) - .01), (0, 0, -1), .20, .08))
    if ad == 'SiperTankiMG':
        for i in (1, -1): x, y = i * 1.0, 1.12; ek(stop((x, y, za(x, y) - .01), (0, 0, -1), .24, .09))
    ka = s.ka; M = np.eye(4); M[:3, 3] = ka.get('translation', [0, 0, 0]); G = {k: ZR.ek(*v) if isinstance(v, list) else v for k, v in G.items()}; [v.__setitem__((slice(None), slice(None), slice(0, 3)), v[:, :, :3] / OL - M[:3, 3]) for v in G.values()]; s.ekle(ka, 'Ek_Plaka', G); s.yaz()
if __name__ == '__main__':
    sec = sys.argv[1:] or list(Y0)
    for a in sec: isle(a)
    if 'PembeCabrio' in sec: AP.sade(['PembeCabrio'])
