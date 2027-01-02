"""Takımı üretir: kit1915.bin/json (web), kit1915.json (çarpışma; plan okur), .blend + .fbx (Unity). python uret.py <web kökü> <scratch> [model adı parçaları…]"""
import sys, os, json, time, pickle, importlib, numpy as np, multiprocessing as mp
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
KOK, CIK = sys.argv[1], sys.argv[2]; SEC = [a for a in sys.argv[3:] if not a.startswith('-')]; ONB = CIK + '/kit_onbellek'; os.makedirs(ONB, exist_ok=True)
import bpy; from kit_lib import *; import yapi_lib
MOD = ['m_ortak', 'm_koy', 'm_kale', 'm_iskele', 'm_kopru', 'm_meydan', 'm_siper', 'm_doga', 'm_sehir', 'm_gemi', 'm_merkez']
def topla():
    M = {}
    for m in MOD:
        if os.path.exists(os.path.dirname(os.path.abspath(__file__)) + f'/{m}.py'):
            for a, q in importlib.import_module(m).MODEL.items(): M[a] = (m, q)
    return M
def ao(A, fener, zemin, n=26):
    from mathutils.bvhtree import BVHTree; from mathutils import Vector
    P, N, I0 = A['P'], A['N'], A['I']; yp = A['K'] == 16; I = I0[~yp[I0[:, 0]]]; I = I if len(I) else I0; VL = P.tolist(); F = I.tolist()
    if zemin is not None: b = len(VL); g = 60; VL = VL + [(-g, zemin, -g), (g, zemin, -g), (g, zemin, g), (-g, zemin, g)]; F = F + [[b, b + 1, b + 2], [b, b + 2, b + 3]]
    T = BVHTree.FromPolygons(VL, F); K = np.round(np.hstack([P * 200, N * 20])).astype(np.int64); _, ilk, ters = np.unique(K, axis=0, return_index=True, return_inverse=True); ters = ters.reshape(-1); r = np.random.default_rng(3); D = r.normal(size=(n * 6, 3)); D /= np.linalg.norm(D, axis=1, keepdims=True); o = np.empty(len(ilk)); is_ = np.zeros(len(ilk)); rc = T.ray_cast
    for q, i in enumerate(ilk):
        if yp[i]: o[q] = 1; continue
        nn = N[i]; d = D[(q * 7) % 64:][:n] + nn * 1.02; d /= np.linalg.norm(d, axis=1, keepdims=True) + 1e-9; p = Vector(P[i] + nn * .012); t = 0
        for v in d.tolist():
            h = rc(p, v, 2.6)[3]
            if h is not None: t += 1 - (h / 2.6) ** .8
        o[q] = 1 - t / n
        for f in fener:
            l = np.array(f[:3]) - P[i]; u = np.linalg.norm(l); R = f[3] if len(f) > 3 else 4.5
            if u > R * 2.2: continue
            l /= u + 1e-9; c = max(0, (l @ nn) * .8 + .2)
            if c <= 0: continue
            if u > .5 and rc(Vector(P[i] + nn * .02), l.tolist(), u - .35)[3] is not None: c *= .12
            is_[q] += c * max(0, 1 - u / (R * 2.2)) ** 2 / (.25 + (u / R) ** 2) * .62
    return o[ters], np.minimum(1, is_)[ters]
HM = {}
def yap(ad):
    m, q = HM[ad]; t = time.time(); f = q['f']; L = []; meta = {}
    for d in range(q.get('lod', 3)):
        k = yapi_lib.baslat(Ag(d, q.get('tohum', sum(map(ord, ad))))); f(k); A = k.birlestir(); ay = q.get('ayna'); (A['P'].__setitem__((slice(None), 0), -A['P'][:, 0]), A['N'].__setitem__((slice(None), 0), -A['N'][:, 0]), A.__setitem__('I', A['I'][:, ::-1]), setattr(k, 'fener', [(-h[0], *h[1:]) for h in k.fener])) if ay else None; z = q.get('zemin', -.02)
        if d < 2 or k.fener: o, i = ao(A, k.fener, z, (26, 14, 8)[d])
        else: o, i = np.full(len(A['P']), .86), np.zeros(len(A['P']))
        A['C'] = A['C'] * (.34 + .66 * np.clip(o, 0, 1) ** 1.15)[:, None]; A['L'] = i; L.append(A)
        if ay and d == 0: k.B = [[-b[1], -b[0], *b[2:]] for b in k.B]; k.F = [[-b[1], -b[0], *b[2:]] if len(b) == 5 or b[4] == 'z' else [-b[1], -b[0], b[2], b[3], 'x', b[6], b[5]] for b in k.F]; k.G = [[-g[0], *g[1:]] for g in k.G]
        if d == 0: meta = dict(B=k.B, F=k.F, G=[[round(float(v), 2) for v in g] for g in k.G], L=[[round(float(v), 2) for v in h] for h in k.fener], **{u: w for u, w in q.items() if u not in ('f', 'lod', 'tohum', 'zemin', 'ayna')})
    pickle.dump((L, meta), open(f'{ONB}/{ad}.pkl', 'wb')); return ad, [len(A['I']) for A in L], len(meta['B']), round(time.time() - t, 1)
def yaz(M):
    bin_ = bytearray(); G = []; J = {}
    for ad in sorted(M):
        fn = f'{ONB}/{ad}.pkl'
        if not os.path.exists(fn): continue
        L, meta = pickle.load(open(fn, 'rb')); J[ad] = meta
        for d, A in enumerate(L):
            n = len(A['P']); s = float(np.abs(A['P']).max()) / 32767 + 1e-9; su = float(np.abs(A['U']).max()) / 32767 + 1e-9; v = np.zeros(n, dtype=[('p', '<i2', 3), ('k', 'u1'), ('b', 'u1'), ('n', 'i1', 4), ('u', '<i2', 2), ('c', 'u1', 4)])
            v['p'] = np.round(A['P'] / s); v['k'] = A['K']; v['n'][:, :3] = np.round(A['N'] * 127); v['u'] = np.round(A['U'] / su); v['c'][:, :3] = np.clip(A['C'] * 160, 0, 255); v['c'][:, 3] = np.clip(A['L'] * 255, 0, 255); i = A['I'].astype('<u2' if n < 65536 else '<u4').reshape(-1)
            while len(bin_) % 4: bin_.append(0)
            o = len(bin_); bin_ += v.tobytes() + i.tobytes(); G.append([ad, d, n, len(i), s, su, o])
    TK = KOK + '/Gelistirme/WebOyun/harita_uretici/canakkale1915/tas_kutu.json'  # taş ve molozların çarpışma kutuları: ağlarından ölçülür, mermi ve oyuncu içinden geçmez
    if os.path.exists(TK): [J[a].__setitem__('B', B) for a, B in json.load(open(TK)).items() if a in J]
    EK = os.path.dirname(TK) + '/kutu_ek.json'  # elle ölçülen ekler: çadırın kemer biçimi, kule ve dükkân çatısı (kamera ve mermi içinden geçmesin)
    if os.path.exists(EK): [J[a].__setitem__('B', v.get('yerine') or J[a]['B'] + v['ekle']) for a, v in json.load(open(EK)).items() if a in J]
    yol = KOK + '/web/harita/c1915/'; open(yol + 'kit.bin', 'wb').write(bin_); json.dump(dict(G=G, uz={a: m.get('uz', 240) for a, m in J.items()}, L={a: m['L'] for a, m in J.items() if m.get('L')}), open(yol + 'kit.json', 'w')); json.dump(J, open(KOK + '/Gelistirme/WebOyun/harita_uretici/canakkale1915/kit1915.json', 'w')); import gzip; print('kit', len(J), 'model', len(bin_) >> 10, 'KB, gz', len(gzip.compress(bytes(bin_), 6)) >> 10)
if __name__ == '__main__':
    M = topla(); HM.update(M); W = [a for a in M if not SEC or any(s in a for s in SEC)]
    with mp.get_context('fork').Pool(int(os.environ.get("SC_IS", 4))) as p:
        for r in p.imap_unordered(yap, W, 1): print(*r)
    yaz(M)
