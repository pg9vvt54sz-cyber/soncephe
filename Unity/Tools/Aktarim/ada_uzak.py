#!/usr/bin/env python3
"""Karayel Adası'nın evleri uzaktan ve uçaktan da görünsün: ev hücrelerindeki kabuklar (k0, k1…) tek pakette toplanır → Art/Web/Veri/harita_ada_uzak.bytes
Kabuk başına bir grup (hücresi açık değilken ve 520 m'den sonra) ve malzeme × çeyrek başına birleşik ağ (yüksekten). Hücre paketleri değişince (is_ada.mjs) yeniden koşulur."""
import collections, glob, gzip, json, math, os, re, struct
import numpy as np
V = os.path.abspath(os.path.dirname(__file__) + '/../../Assets/SonCephe/Art/Web/Veri') + '/'
T = {'f4': '<f4', 'u1': 'u1', 'u2': '<u2', 'u4': '<u4', 'i4': '<i4', 'i2': '<i2'}
P, B, U, IX, AG, GR, ML, YER, H = [], [], [], [], [], [], [], [], []; nv = ni = 0; bir = collections.defaultdict(list)
def ag(ad, p, b, u, i):
    global nv, ni
    assert len(p) < 65536; e, m = p.min(0), p.max(0); AG.append([ad, nv, len(p), ni, len(i), -1, [0, len(i)], [*((e + m) / 2).round(4).tolist(), *(m - e).round(4).tolist()], []]); P.append(p); B.append(b); U.append(u); IX.append(i.astype('u2')); nv += len(p); ni += len(i); return len(AG) - 1
def grup(ad, a, mal, yer, r, **k):
    if mal not in ML: ML.append(mal)
    n = len(YER); YER.append(yer); H.extend((n, 1)); GR.append(dict(ad=ad, n0=n, n=1, h0=n, hn=1, r=r, enuz=20000, hp=25, K=[[k.pop('d0'), 1e6, 0, [[a, ML.index(mal)]]]], **k))
for f in sorted(glob.glob(V + 'harita_ada_e*_*.bytes')):
    ci, cj = (int(x) - 16 for x in re.search(r'_e(\d+)_(\d+)\.', f).groups()); d = gzip.decompress(open(f, 'rb').read()); n = struct.unpack_from('<i', d, 4)[0]; j = json.loads(d[8:8 + n])
    D = lambda ad: np.frombuffer(d, T[j['dizi'][ad][0]], j['dizi'][ad][2], 8 + n + j['dizi'][ad][1]); ay, ab, au, ai, no, nq, nr = D('ay').reshape(-1, 3), D('ab').reshape(-1, 8), D('au').reshape(-1, 2), D('ai'), D('no').reshape(-1, 3), D('nq').reshape(-1, 4), D('nr').reshape(-1, 4)
    ny = np.cumsum(D('ny').reshape(3, -1), 1).T # SiperPaketi.Sutun: sütun sütun, artışlı
    for g in j['grup']:
        if not re.fullmatch(r'k\d+', g['ad']): continue
        (a, m), = g['K'][0][3]; x = j['ag'][a]; o = g['n0']; assert g['n'] == 1 and (no[o] == 1).all() and (nr[o] == 1).all() and nq[o][3] == 32767 and x[2] < 65536 and x[4] == x[6][1]
        p, b, u, i = ay[x[1]:x[1] + x[2]], ab[x[1]:x[1] + x[2]], au[x[1]:x[1] + x[2]], ai[x[3]:x[3] + x[4]]; mal = j['mal'][m]; yer = ny[o]
        grup(f"u{ci}_{cj}_{g['ad'][1:]}", ag(f"u{len(AG)}", p, b, u, i), mal, yer, g['r'], hx=g['hx'], hz=g['hz'], hava=260, d0=g['K'][0][1], hucre=[ci, cj])
        w = yer * .001; w = np.array([-w[0], w[1], w[2]]); assert abs(yer[0] * .001 - (ci + .5) * 128) < 130 and abs(yer[2] * .001 - (cj + .5) * 128) < 130; bir[mal, int(w[0] > 0), int(w[2] > 0)].append((p + w, b, u, i)) # ağın x'i Unity eksenindedir
tek = len(GR)
for (mal, a, c), L in sorted(bir.items()):
    k = np.cumsum([0] + [len(l[0]) for l in L]); p = np.concatenate([l[0] for l in L]); o = (p.min(0) + p.max(0)) / 2; q = np.round(np.array([-o[0], o[1], o[2]]) * 1000).astype('i4'); o = np.array([-q[0], q[1], q[2]]) * .001; p = (p - o).astype('f4'); r = float(np.linalg.norm(p, axis=1).max()); y = np.abs(p).max(0)
    grup(f'b_{mal}_{a}{c}', ag(f'b{len(AG)}', p, np.concatenate([l[1] for l in L]), np.concatenate([l[2] for l in L]), np.concatenate([l[3].astype('i8') + s for l, s in zip(L, k)])), mal, q, round(r, 3), hx=round(float(y[0]), 2), hz=round(float(y[2]), 2), d0=0, havaAlt=260)
Y = np.array(YER, 'i4'); Y = np.concatenate([Y[:1], np.diff(Y, axis=0)]).T; n = len(YER); ar = dict(ay=np.concatenate(P).astype('<f4'), ab=np.concatenate(B), au=np.concatenate(U).astype('<f4'), au1=np.zeros(0, '<f4'), ai=np.concatenate(IX), ai4=np.zeros(0, '<u4'), ny=Y.astype('<i4'), nq=np.tile(np.array([0, 0, 0, 32767], '<i2'), n), no=np.ones(n * 3, '<f4'), nr=np.ones(n * 4, '<f4'), nh=np.array(H, '<i4'))
govde, dizi = b'', {}
for k, v in ar.items(): b = np.ascontiguousarray(v).tobytes(); dizi[k] = [{'f': 'f', 'u': 'u', 'i': 'i'}[v.dtype.kind] + str(v.dtype.itemsize), len(govde), int(v.size)]; govde += b + bytes(-len(b) % 4)
s = json.dumps(dict(ag=AG, grup=GR, mal=ML, dizi=dizi), separators=(',', ':')).encode(); s += b' ' * (-len(s) % 4); z = gzip.compress(b'SCH1' + struct.pack('<i', len(s)) + s + govde, 9, mtime=0); open(V + 'harita_ada_uzak.bytes', 'wb').write(z)
print(f'{tek} ev kabuğu, {len(GR) - tek} birleşik ağ, {nv} köşe, {ni // 3} üçgen, {len(z) / 1e3:.0f} KB')
