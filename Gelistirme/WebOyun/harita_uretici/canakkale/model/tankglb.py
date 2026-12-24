# SiperTanki: pişmiş uv + dokulardan düğümleri kurar, glb yazar, ön izleme çizer
import pickle
from tankag import *; from ciz import *
AR = KOK + '/ara/'; I3 = np.eye(3); Z = pickle.load(open(AR + 'tank_uv.pkl', 'rb'))['PAR']; MOD0 = tank(0); G2 = {(q['d'], q['ad']): q for q in Z}
def don3(q, perc): # parça -> köşe-köşe
    P, F, N, U, M = q['P'], q['F'], q['N'], q['U'], q['M']; X = [P[F].reshape(-1, 3), N.reshape(-1, 3), U.reshape(-1, 2), np.repeat(q['yamami'], 3)]
    g = MOD0[q['ad']]
    if perc and g.per:
        a, b, c, sah = percinle(g); Ci = A([w['c'] for w in g.per]); Ni = A([w['n'] for w in g.per]); isn = Isin(P, F); pr, tf, _, _ = isn.vur(Ci + Ni * .015, -Ni); pr = np.where(pr < 0, 0, pr); T = P[F[pr]]; UU = U[pr]; e1, e2 = T[:, 1] - T[:, 0], T[:, 2] - T[:, 0]; d11 = (e1 * e1).sum(1); d12 = (e1 * e2).sum(1); d22 = (e2 * e2).sum(1); De = d11 * d22 - d12 ** 2; V = a[b].reshape(-1, 3); s = np.repeat(sah, 3); w = V - T[s, 0]; a1 = (w * e1[s]).sum(1); a2 = (w * e2[s]).sum(1); u = (a1 * d22[s] - a2 * d12[s]) / De[s]; v = (a2 * d11[s] - a1 * d12[s]) / De[s]; uv = UU[s, 0] + (UU[s, 1] - UU[s, 0]) * u[:, None] + (UU[s, 2] - UU[s, 0]) * v[:, None]; ym = q['yamami'][pr][s]; uv = np.where(ym[:, None], UU[s, 0], uv)
        X = [np.concatenate(p) for p in zip(X, [V, c.reshape(-1, 3), uv, ym])]
    return X
def yer(X, t, ayna=False):
    P, N, U, y = X; P = P + t
    if ayna: r = lambda a: a.reshape(-1, 3, a.shape[-1])[:, ::-1].reshape(-1, a.shape[-1]); P = r(P * A([-1, 1, 1])); N = r(N * A([-1, 1, 1])); U = r(U); y = y.reshape(-1, 3)[:, ::-1].ravel()
    return [P, N, U, y]
for q in Z: q['yamami'] = np.isin(q['M'], (CELIK, KARA)) & (q['ad'] != 'yolteker')
def kur(d):
    p0 = d == 0; Q = {ad: don3(G2[d, ad], p0) for (dd, ad) in G2 if dd == d}; D = {}; bir = lambda *L: [np.concatenate(p) for p in zip(*L)]; o = np.zeros(3); TE = lambda s, c: A([s * PX, c[1], c[0]])
    yt = [yer(Q['yolteker'], TE(1 if s else 1, (z, .245)), s) for z in YOLTEKER for s in (False, True)] if d < 2 else []
    onn = [yer(Q['on'], A([PX, 0, 0]), s) for s in (False, True)]; ark = [yer(Q['arka'], A([PX, 0, 0]), s) for s in (False, True)]; go = [Q['govde'], Q['yan'], yer(Q['yan'], o, True)] + yt
    if p0: D['teker_on'] = bir(*onn); D['teker_arka'] = bir(*ark)
    else: go += [yer(x, A([0, CEMBER[0][1], CEMBER[0][0]])) for x in onn] + [yer(x, A([0, CEMBER[3][1], CEMBER[3][0]])) for x in ark]
    D['govde'] = bir(*go); D['kule'] = Q['kule'] if d < 2 else bir(Q['kule'], yer(Q['namlu'], PN))
    if d < 2: D['namlu'] = Q['namlu']
    PAL = {}
    for ad, s in (('palet_sol', 1), ('palet_sag', -1)):
        if d == 0:
            g = bakla(); P, F, _, _, _, K = g.dizi(); N = normaller(P, F, K); fn = birim(np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]])); X = P[F]; u, v = bakla_uv(X, fn)
            L = [[], [], [], []]
            for i in range(BAKLA): R, t = palet_yer(i, s); R2, t2 = palet_yer(i, s, -1.); L[0].append(X.reshape(-1, 3) @ R.T + t); L[1].append(N.reshape(-1, 3) @ R.T); L[2].append(np.stack([u, v + ((i % 2) + .5) / 2], 2).reshape(-1, 2)); L[3].append(X.reshape(-1, 3) @ R2.T + t2)
            L = [np.concatenate(x) for x in L]; PAL[ad] = [L[0], L[1], L[2], L[3] - L[0]]
        else: P, F, U, _, _, K = kemer(s, 34 if d == 1 else 14).dizi(); PAL[ad] = [P[F].reshape(-1, 3), normaller(P, F, K).reshape(-1, 3), U.reshape(-1, 2), None]
    return D, PAL
YP = dict(govde=np.zeros(3), kule=A([0, YT, ZT]), namlu=A([0, YT, ZT]) + PN, teker_on=A([0, CEMBER[0][1], CEMBER[0][0]]), teker_arka=A([0, CEMBER[3][1], CEMBER[3][0]]))
SON = []
for d in range(3):
    D, PAL = kur(d); X = np.concatenate([D[k][0] + YP[k] for k in D] + [PAL[k][0] for k in PAL]); isn = Isin(X, np.arange(len(X)).reshape(-1, 3)); R = {}
    for k, q in D.items():
        C = np.ones((len(q[0]), 3)); y = q[3].astype(bool)
        if y.any(): a = ao(isn, q[0][y] + YP[k], q[1][y], 24, .7, kay=.006, zemin=0.); C[y] = (.30 + .70 * a)[:, None]
        R[k] = [q[0], q[1], kis(q[0], q[2], (2048, 2048)), C]
    for k, q in PAL.items(): il, te = kaynat(q[0], q[1], q[2]); a = ao(isn, q[0][il], q[1][il], 32, .8, kay=.008, zemin=0.)[te]; R[k] = [q[0], q[1], q[2], np.repeat((.28 + .72 * np.clip(a * 1.1, 0, 1))[:, None], 3, 1), q[3]]
    if d == 2:  # tek çizim: palet ana atlasın çelik yamasına
        ct = Z[0]['U'][Z[0]['yamami']].reshape(-1, 2).mean(0)
        for k in ('palet_sol', 'palet_sag'): q = R.pop(k); R['govde'] = [np.concatenate(p) for p in zip(R['govde'], [q[0], q[1], np.repeat(ct[None], len(q[0]), 0), q[3] * A([1.05, 1.0, .95])])]
    SON.append(R)
if __name__ == '__main__':
    g = Glb(); td, tn, to = (g.doku(AR + f'tank_{k}.jpg') for k in 'dno'); pd, pn = (g.doku(AR + f'palet_{k}.jpg') for k in 'dn') ; m0 = g.malzeme('SiperTanki_M', td, tn, to, 1., 1.); m1 = g.malzeme('SiperTanki_Palet', pd, pn, None, .78, 0.); kok = g.dugum('SiperTanki'); DG = {}
    for k in ('govde', 'kule', 'namlu', 'palet_sol', 'palet_sag', 'teker_on', 'teker_arka'): DG[k] = g.dugum(k, t=PN if k == 'namlu' else YP.get(k) if k in YP and k != 'govde' else None, ata=DG['kule'] if k == 'namlu' else kok)
    say = {}
    for d, R in enumerate(SON):
        for k, q in R.items(): m, u = g.ag(f'{k}_LOD{d}', [(q[0], q[1], q[2], q[3], m1 if k.startswith('palet') else m0, [q[4]] if len(q) > 4 and q[4] is not None else None)]); g.dugum(f'{k}_LOD{d}', m, ata=DG[k]); say[k, d] = u
    print(say, [sum(v for (k, d), v in say.items() if d == i) for i in range(3)]); print(g.yaz(KOK + '/ham/SiperTanki.glb'))
