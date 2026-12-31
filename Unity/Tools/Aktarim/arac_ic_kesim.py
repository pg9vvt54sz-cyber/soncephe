#!/usr/bin/env python3
"""Araç modellerine 1. şahıs gövdesini ekler: Kasa/Govde_Ic. Web gövdeyi içeriden bakarken ön ve arka cam arasında çizmez (arac.js uIcS: discard);
Unity'de aynı bölge ağdan kesilir, böylece ek gölgelendirici türevi ve piksel atma maliyeti olmaz. Yeniden çalıştırılabilir (eski Govde_Ic silinip yeniden kurulur).
  python3 arac_ic_kesim.py [araç…]    (numpy gerekir)"""
import json, os, struct, sys, numpy as np
KOK = os.path.abspath(os.path.join(os.path.dirname(__file__), '../../Assets/SonCephe/Art/Web')); AD = 'Govde_Ic'
DISI = {'Onarkacam', 'Kokpit', 'Direksiyon', 'Kabin', 'Gosterge', 'Kule', 'Kule_Taban', 'Oturak', AD}
TIP = {5126: '<f4', 5121: 'u1', 5123: '<u2', 5125: '<u4', 5122: '<i2', 5120: 'i1'}; BOY = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4}

def oku(yol):
    b = open(yol, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; return json.loads(b[20:20 + n]), bytearray(b[28 + n:])
def yaz(yol, J, B):
    while len(B) % 4: B.append(0)
    J['buffers'][0]['byteLength'] = len(B); j = json.dumps(J, ensure_ascii=False, separators=(',', ':')).encode(); j += b' ' * (-len(j) % 4)
    open(yol, 'wb').write(struct.pack('<4sII', b'glTF', 2, 28 + len(j) + len(B)) + struct.pack('<I4s', len(j), b'JSON') + j + struct.pack('<I4s', len(B), b'BIN\0') + bytes(B))
def dizi(J, B, i):
    a = J['accessors'][i]; v = J['bufferViews'][a['bufferView']]; o = v.get('byteOffset', 0) + a.get('byteOffset', 0); t = TIP[a['componentType']]; c = BOY[a['type']]; s = v.get('byteStride') or np.dtype(t).itemsize * c
    r = np.ndarray((a['count'], c), np.dtype(t), bytes(B[o:o + s * (a['count'] - 1) + np.dtype(t).itemsize * c]), 0, (s, np.dtype(t).itemsize)).astype(np.float64)
    if a.get('normalized'): r /= {'u1': 255, '<u2': 65535, '<i2': 32767, 'i1': 127}[t]
    return r
def matris(N):
    if 'matrix' in N: return np.array(N['matrix'], float).reshape(4, 4).T
    x, y, z, w = N.get('rotation', [0, 0, 0, 1]); M = np.eye(4); M[:3, :3] = np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]]) * np.array(N.get('scale', [1, 1, 1])); M[:3, 3] = N.get('translation', [0, 0, 0]); return M
def kirp(P, isaret, sinir):
    """P: (n,3,k) üçgenler, 2. sütun z. isaret*(z - sinir) >= 0 kalır; sınırdaki üçgen bölünür."""
    d = isaret * (P[:, :, 2] - sinir); ic = d >= 0; s = ic.sum(1); C = [P[s == 3]]
    for q in np.nonzero((s == 1) | (s == 2))[0]:
        L = []
        for i in range(3):
            a, b = P[q, i], P[q, (i + 1) % 3]; da, db = d[q, i], d[q, (i + 1) % 3]
            if da >= 0: L.append(a)
            if (da >= 0) != (db >= 0): L.append(a + (b - a) * (da / (da - db)))
        for i in range(1, len(L) - 1): C.append(np.stack([L[0], L[i], L[i + 1]])[None])
    return np.concatenate(C)

SINIR = {'ZirhliArac': (None, 1.45), 'AskeriKamyon': (1.985, 2.09)}   # sıfırdan kurulan araçlar: ön kesim z, en yüksek y (ön levha içeriden bakılınca ardını gösterir)
def isle(yol, ic, kapali):
    J, B = oku(yol); N = J['nodes']; ka = next(i for i, n in enumerate(N) if n['name'] == 'Kasa')
    if any(n['name'] == AD for n in N):   # eskisi: her zaman sona eklenir
        i = next(i for i, n in enumerate(N) if n['name'] == AD); N[ka]['children'].remove(i); assert i == len(N) - 1 and N[i]['mesh'] == len(J['meshes']) - 1; m = J['meshes'].pop(); N.pop(); ilk = m['extras']['ilk']; B = B[:ilk[2]]; J['accessors'] = J['accessors'][:ilk[0]]; J['bufferViews'] = J['bufferViews'][:ilk[1]]
    K = {}
    def gez(i, M):
        n = N[i]; M = M @ matris(n)
        if 'mesh' in n:
            for p in J['meshes'][n['mesh']]['primitives']:
                mt = J['materials'][p['material']]
                if mt['name'].startswith('boya') or mt.get('alphaMode') == 'BLEND': continue
                A = p['attributes']; ad = [k for k in ('POSITION', 'NORMAL', 'TEXCOORD_0', 'COLOR_0') if k in A]; ix = dizi(J, B, p['indices'])[:, 0].astype(int); S = [dizi(J, B, A[k]) for k in ad]
                S[0] = S[0] @ M[:3, :3].T + M[:3, 3]; q = S[1] @ np.linalg.inv(M[:3, :3]); S[1] = q / np.maximum(np.linalg.norm(q, axis=1, keepdims=True), 1e-9); V = np.concatenate(S, 1)[ix].reshape(-1, 3, sum(s.shape[1] for s in S))
                if np.linalg.det(M[:3, :3]) < 0: V = V[:, ::-1]
                K.setdefault((p['material'], tuple((k, s.shape[1]) for k, s in zip(ad, S))), []).append(V)
        for c in n.get('children', []): gez(c, M)
    for c in N[ka]['children']:
        if N[c]['name'] not in DISI: gez(c, np.eye(4))
    if not K: return None
    while len(B) % 4: B.append(0)
    ilk = [len(J['accessors']), len(J['bufferViews']), len(B)]; PR = []; once = son = 0
    def ekle(a, tip, ct, hedef, **k):
        b = a.tobytes(); J['bufferViews'].append({'buffer': 0, 'byteOffset': len(B), 'byteLength': len(b), 'target': hedef}); B.extend(b)
        while len(B) % 4: B.append(0)
        J['accessors'].append({'bufferView': len(J['bufferViews']) - 1, 'componentType': ct, 'count': len(a) if tip != 'SCALAR' else a.size, 'type': tip, **k}); return len(J['accessors']) - 1
    on, arka = ic['z0'] + (.19 if kapali else .13), ic['za'] - .05
    z1, y1 = SINIR.get(os.path.basename(yol)[:-4], (None, None)); on = z1 or on
    for (mt, ad), L in K.items():
        V = np.concatenate(L); once += len(V); V = V if y1 is None else V[V[:, :, 1].max(1) < y1]; P = kirp(V, 1, on)
        if not kapali: P = np.concatenate([P, kirp(V, -1, arka)])
        al = np.linalg.norm(np.cross(P[:, 1, :3] - P[:, 0, :3], P[:, 2, :3] - P[:, 0, :3]), axis=1) > 1e-9; P = P[al]; son += len(P)
        if not len(P): continue
        T, ix = np.unique(np.round(P.reshape(-1, P.shape[2]), 5).astype('<f4'), axis=0, return_inverse=True); A = {}; o = 0
        for k, g in ad:
            s = T[:, o:o + g]; o += g; A[k] = ekle(s.copy(), {2: 'VEC2', 3: 'VEC3', 4: 'VEC4'}[g], 5126, 34962, **({'min': s.min(0).tolist(), 'max': s.max(0).tolist()} if k == 'POSITION' else {}))
        ix = ix.reshape(-1); kisa = len(T) < 65535; PR.append({'attributes': A, 'indices': ekle(ix.astype('<u2' if kisa else '<u4'), 'SCALAR', 5123 if kisa else 5125, 34963), 'material': mt})
    J['meshes'].append({'name': AD, 'primitives': PR, 'extras': {'ilk': ilk}}); N.append({'name': AD, 'mesh': len(J['meshes']) - 1}); N[ka]['children'].append(len(N) - 1); yaz(yol, J, B); return once, son

def main():
    D = json.load(open(KOK + '/Veri/araclar.json')); L = D['araclar']; L = list(L.values()) if isinstance(L, dict) else L; bit = set()
    for a in L:
        if not a.get('ic') or a.get('rp') or a.get('hava') or a.get('siper') or a['model'] in bit: continue
        if sys.argv[1:] and os.path.basename(a['model']) not in sys.argv[1:]: continue
        bit.add(a['model']); y = f"{KOK}/{a['model']}.glb"; r = isle(y, a['ic'], a['kapali']); print(f"{a['model']:22} z0 {a['ic']['z0']:.2f} za {a['ic'].get('za', 0):.2f} {'kapalı' if a['kapali'] else ''}", 'gövde yok' if r is None else f'{r[0]} → {r[1]} üçgen')
if __name__ == '__main__': main()
