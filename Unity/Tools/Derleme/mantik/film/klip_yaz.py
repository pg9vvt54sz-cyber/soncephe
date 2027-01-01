#!/usr/bin/env python3
"""Web kliplerini Ali iskeletinde kendi kare hızında örnekler (film.py çağırır). klip_yaz.py <çıktı klasörü>  → klip.json, klip.bin
Her dosyanın klibi kendi iskeletinin duruşundan dünya dönüşü farkıyla taşınır (Unity'nin insansı aktarımının yaklaşığı)."""
import json, os, struct, sys
import numpy as np
BU = os.path.dirname(os.path.abspath(__file__)); ART = os.path.abspath(BU + '/../../../../Assets/SonCephe/Art/Web')
T = {5120: 'i1', 5121: 'u1', 5122: 'i2', 5123: 'u2', 5125: 'u4', 5126: 'f4'}; N = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4, 'MAT4': 16}
class Glb:
    def __init__(s, f):
        b = open(f, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; s.j = json.loads(b[20:20 + n]); s.b = b[28 + n:]
    def al(s, i):
        a = s.j['accessors'][i]; v = s.j['bufferViews'][a['bufferView']]; t = np.dtype(T[a['componentType']]); k = N[a['type']]; o = v.get('byteOffset', 0) + a.get('byteOffset', 0); st = v.get('byteStride', 0)
        if st and st != t.itemsize * k: r = np.stack([np.frombuffer(s.b, t, k, o + st * q) for q in range(a['count'])])
        else: r = np.frombuffer(s.b, t, a['count'] * k, o).reshape(a['count'], k)
        r = r.astype('f8'); return r / {'i1': 127, 'u1': 255, 'i2': 32767, 'u2': 65535}.get(T[a['componentType']], 1) if a.get('normalized') else r
def qm(a, b):
    x, y, z, w = np.moveaxis(np.asarray(a), -1, 0); X, Y, Z, W = np.moveaxis(np.asarray(b), -1, 0); return np.stack([w*X+x*W+y*Z-z*Y, w*Y+y*W+z*X-x*Z, w*Z+z*W+x*Y-y*X, w*W-x*X-y*Y-z*Z], -1)
def qi(a): return np.asarray(a) * np.array([-1, -1, -1, 1])
def iskelet(g):
    J = g.j['nodes']; h = next(i for i, n in enumerate(J) if n.get('name') == 'Hips'); L = []
    def gez(i, u):
        n = J[i]; k = len(L); L.append(dict(ad=n.get('name', ''), ust=u, p=n.get('translation', [0, 0, 0]), q=n.get('rotation', [0, 0, 0, 1]), i=i))
        for c in n.get('children', []):
            if 'mesh' not in J[c]: gez(c, k)
    gez(h, -1); return L
def dunya(L, q):
    G = []
    for i, b in enumerate(L): G.append(np.asarray(q[i], float) if b['ust'] < 0 else qm(G[b['ust']], q[i]))
    return G
DOSYA = ['ali', 'comel', 'yat', 'zip', 'tir', 'yuz', 'hava', 'dans', 'olum', 'el', 'eski_temel', 'eski_sosyal', 'eski_anim51'] + ['silah_' + x for x in ('taarruz', 'keskin', 'smg', 'hafif', 'pompali', 'agir', 'fuze', 'tabanca')]
def ornek(t, v, x, don):
    j = np.clip(np.searchsorted(t, x, 'right') - 1, 0, len(t) - 1); k = np.minimum(j + 1, len(t) - 1); f = np.where(k > j, (x - t[j]) / np.maximum(t[k] - t[j], 1e-9), 0).clip(0, 1)[:, None]; a, b = v[j], v[k]
    if don: b = np.where((a * b).sum(1, keepdims=True) < 0, -b, b)
    r = a + (b - a) * f; return r / np.linalg.norm(r, axis=1, keepdims=True) if don else r
def yaz(cik):
    ALI = iskelet(Glb(f'{ART}/Karakter/Ali.glb')); AG = dunya(ALI, [b['q'] for b in ALI]); bas = []; blok = []; of = 0
    for d in DOSYA:
        g = Glb(f'{ART}/Klip/{d}.glb'); L = iskelet(g); L0 = {b['ad']: i for i, b in enumerate(L)}; G0 = dunya(L, [b['q'] for b in L]); ad = {b['i']: b['ad'] for b in L}; fark = max(float(np.degrees(2 * np.arccos(min(1, abs(float(np.dot(G0[L0[b['ad']]], AG[i]))))))) for i, b in enumerate(ALI) if b['ad'] in L0)
        ayni = not d.startswith('eski') # bu dosyalar Ali'nin kendi iskeletinde kayıtlı (duruşları ilk karedir)
        for a in g.j['animations']:
            S = a['samplers']; sure = max(float(g.al(s['input'])[-1, 0]) for s in S); sc = a.get('extras', {}).get('sc', {}); n = max(2, int(round(sure * max(30, sc.get('kare', 30)))) + 1); x = np.linspace(0, sure, n); loc = {}; hip = None
            for c in a['channels']:
                s = S[c['sampler']]; k = ad.get(c['target']['node']); p = c['target']['path']
                if k is None: continue
                if p == 'rotation': loc[k] = ornek(g.al(s['input'])[:, 0], g.al(s['output']), x, True)
                elif p == 'translation' and k == 'Hips': hip = ornek(g.al(s['input'])[:, 0], g.al(s['output']), x, False)
            q = [loc.get(b['ad'], np.tile(np.array(b['q'], float), (n, 1))) for b in L] if not ayni else None; r = np.zeros((n, len(ALI), 4)); var = []
            if ayni:
                for i, b in enumerate(ALI): var.append(b['ad'] in loc); r[:, i] = loc.get(b['ad'], np.tile(np.array(b['q'], float), (n, 1)))
            else:
                G = dunya(L, q); W = []
                for i, b in enumerate(ALI):
                    u = W[b['ust']] if b['ust'] >= 0 else np.tile([0, 0, 0, 1.], (n, 1)); k = L0.get(b['ad']); w = qm(u, np.array(b['q'], float)) if k is None else qm(qm(G[k], qi(G0[k])), AG[i]); w = w / np.linalg.norm(w, axis=1, keepdims=True); W.append(w); r[:, i] = qm(qi(u), w); var.append(b['ad'] in loc)
            H = np.array(ALI[0]['p'], float); h0 = np.array(L[0]['p'], float); h = np.tile(H, (n, 1)) if hip is None else H + (hip - h0) * (H[1] / h0[1]) if not ayni else hip
            veri = np.concatenate([h, r.reshape(n, -1)], 1).astype('<f4'); blok.append(veri.tobytes()); bas.append(dict(aile=d, ad=a['name'], sure=sure, dongu=int(bool(sc.get('dongu'))), n=n, of=of, var=[int(v) for v in var], hip=int(hip is not None))); of += veri.size
        print(f"{d}: {len(g.j['animations'])} klip, duruş farkı en çok {fark:.1f}°")
    json.dump(dict(kemik=[dict(ad=b['ad'], ust=b['ust'], p=b['p'], q=b['q']) for b in ALI], klip=bas), open(cik + '/klip.json', 'w')); open(cik + '/klip.bin', 'wb').write(b''.join(blok))
if __name__ == '__main__': os.makedirs(sys.argv[1], exist_ok=True); yaz(sys.argv[1])
