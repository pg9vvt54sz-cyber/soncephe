#!/usr/bin/env python3
"""Ganimet sandığını açılır yapar: kapağı gövdeden ayırır (düğüm "Kapak", menteşesi arkada), içine boşluk ve üç eşya koyar. Web ve Unity dosyaları aynı geometriyi alır, kendi dokuları olduğu gibi kalır.
python3 Tools/Aktarim/sandik_kapak.py   (Unity/ içinden; kaynak git'teki ASIL hâldir, ikinci kez çalıştırmak bozmaz)"""
import json, os, struct, subprocess
import numpy as np
UN = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + '/../..'); ASIL = '0c411fea'; DIK = .288; MIL = -.300 # dikiş yüksekliği, menteşenin x'i (kilitler +x yanında)
def git(y): return subprocess.run(['git', '-C', UN, 'show', f'{ASIL}:{y}'], capture_output=True, check=True).stdout
def coz(b): n = struct.unpack('<I', b[12:16])[0]; return json.loads(b[20:20 + n]), b[28 + n:]
UY, WY = 'Assets/SonCephe/Art/Web/Esya/Ganimet_Sandigi.glb', '../web/mj/Ganimet_Sandigi.glb'
j, B = coz(git('./' + UY))
def al(i): a = j['accessors'][i]; v = j['bufferViews'][a['bufferView']]; k = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3}[a['type']]; return np.frombuffer(B, {5126: '<f4', 5123: '<u2', 5125: '<u4'}[a['componentType']], a['count'] * k, v.get('byteOffset', 0) + a.get('byteOffset', 0)).reshape(-1, k)
p = j['meshes'][0]['primitives'][0]; A = np.concatenate([al(p['attributes'][x]) for x in ('POSITION', 'NORMAL', 'TEXCOORD_0')], 1).astype('f8'); I = al(p['indices'])[:, 0].reshape(-1, 3)
def kes(ust):
    """dikişin üstü ya da altı; kesilen üçgenler düzgün kırpılır"""
    V, T, es = [], [], {}
    def ekle(r):
        k = tuple(np.round(r, 5)); 
        if k not in es: es[k] = len(V); V.append(r)
        return es[k]
    for t in I:
        q = A[t]; d = (q[:, 1] - DIK) * (1 if ust else -1)
        if (d >= 0).all(): c = list(q)
        elif (d < 0).all(): continue
        else:
            c = []
            for i in range(3):
                a, b, x, y = q[i], q[(i + 1) % 3], d[i], d[(i + 1) % 3]
                if x >= 0: c.append(a)
                if (x >= 0) != (y >= 0): c.append(a + (b - a) * (x / (x - y)))
        n = [ekle(r) for r in c]
        for i in range(1, len(n) - 1):
            if len({n[0], n[i], n[i + 1]}) == 3: T.append([n[0], n[i], n[i + 1]])
    return np.array(V), np.array(T)
class Kutu:
    """düz renkli parçalar: konum, normal, köşe rengi"""
    def __init__(s): s.v, s.t = [], []
    def dort(s, p4, n, renk): o = len(s.v); s.v += [[*p, *n, *renk] for p in p4]; s.t += [[o, o + 1, o + 2], [o, o + 2, o + 3]]
    def yuz(s, a, b, c, d, renk): n = np.cross(np.subtract(b, a), np.subtract(d, a)); s.dort([a, b, c, d], n / np.linalg.norm(n), renk)
    def boru(s, m, e, r, L, renk, k=14, uc=None): # m: orta, e: eksen
        e = np.array(e, float); u = np.cross(e, [0, 0, 1] if abs(e[2]) < .9 else [1, 0, 0]); u /= np.linalg.norm(u); w = np.cross(e, u); m = np.array(m, float)
        for i in range(k):
            a, b = [2 * np.pi * x / k for x in (i, i + 1)]; A_, B_ = [u * np.cos(x) + w * np.sin(x) for x in (a, b)]; o = len(s.v)
            s.v += [[*(m + e * y * L / 2 + N * r), *N, *renk] for N, y in ((A_, -1), (B_, -1), (B_, 1), (A_, 1))]; s.t += [[o, o + 1, o + 2], [o, o + 2, o + 3]]
            for y in (-1, 1): o = len(s.v); s.v += [[*(m + e * y * L / 2 + N), *(e * y), *(uc or renk)] for N in (np.zeros(3), A_ * r, B_ * r)]; s.t += [[o, o + 1, o + 2] if y > 0 else [o, o + 2, o + 1]]
lin = lambda h: [(c / 255) ** 2.2 for c in bytes.fromhex(h)]
ust, ut = kes(True); alt, at = kes(False); X, Z = .290, .447 # iç kenar: dikişteki köşe demirlerinin içinde kalır
def leğen(k, y, yd, x0, x1, z, d, renk, koyu, yon): # dikiş düzleminde kenar, içeri çukur
    a = [[x0, y, -z], [x1, y, -z], [x1, y, z], [x0, y, z]]; b = [[x0 + d, y, -z + d], [x1 - d, y, -z + d], [x1 - d, y, z - d], [x0 + d, y, z - d]]; c = [[q[0], yd, q[2]] for q in b]
    for i in range(4):
        m = (i + 1) % 4; f = (lambda *q: k.yuz(*q)) if yon > 0 else (lambda a_, b_, c_, d_, r: k.yuz(a_, d_, c_, b_, r)); f(a[i], b[i], b[m], a[m], renk); f(b[i], c[i], c[m], b[m], koyu)
    (k.yuz(c[0], c[3], c[2], c[1], koyu) if yon > 0 else k.yuz(c[0], c[1], c[2], c[3], koyu))
ic = Kutu(); leğen(ic, DIK, .045, -X, X, Z, .030, lin('3c4145'), lin('1d2124'), 1)
# su şişesi, sargı bezi, ilk yardım çantası (sayfa 18)
ic.boru([.10, .155, -.28], [0, 1, 0], .040, .20, lin('7fb7dc')); ic.boru([.10, .275, -.28], [0, 1, 0], .018, .035, lin('2f6fb0')); ic.boru([.10, .170, -.28], [0, 1, 0], .0408, .06, lin('e9f1f6'))
ic.boru([.06, .205, -.06], [0, 1, 0], .068, .10, lin('e6ddcd'), 18, lin('cbbfab')); ic.boru([.06, .258, -.06], [0, 1, 0], .026, .008, lin('a8977c'))
def sandik(k, m, b, r):
    m, b = np.array(m), np.array(b) / 2
    for e in range(3):
        for s_ in (-1, 1): n = np.zeros(3); n[e] = s_; u = np.zeros(3); u[(e + 1) % 3] = b[(e + 1) % 3]; w = np.zeros(3); w[(e + 2) % 3] = b[(e + 2) % 3] * s_; o = m + n * b; k.dort([o - u - w, o + u - w, o + u + w, o - u + w], n, r)
sandik(ic, [.05, .185, .22], [.20, .15, .30], lin('1f7f86')); sandik(ic, [.05, .190, .22], [.204, .030, .304], lin('eef2f2')); sandik(ic, [-.17, .12, -.02], [.14, .12, .60], lin('4d5237'))
ki = Kutu(); leğen(ki, DIK, .405, -X, X, Z, .030, lin('3c4145'), lin('24282b'), -1)
mil = np.array([MIL, DIK, 0]); ust[:, :3] -= mil; KV = np.array(ki.v); KV[:, :3] -= mil; ICV = np.array(ic.v)
PAR = [('Govde', 0, alt, at, False), ('Ic', 0, ICV, np.array(ic.t), True), ('Kapak', 1, ust, ut, False), ('Kapak_Ic', 1, KV, np.array(ki.t), True)]
def yaz(yol, J, blok):
    """blok: kalan (doku) parçaları; geometri yeniden yazılır"""
    b = bytearray(); J['bufferViews'] = []; J['accessors'] = []
    def koy(x, hedef=None):
        while len(b) % 4: b.append(0)
        J['bufferViews'].append({'buffer': 0, 'byteOffset': len(b), 'byteLength': len(x), **({'target': hedef} if hedef else {})}); b.extend(x); return len(J['bufferViews']) - 1
    def eri(v, tip, sinir=False):
        h = 34963 if tip == 'SCALAR' else 34962; v = np.asarray(v, '<u2' if tip == 'SCALAR' else '<f4'); J['accessors'].append({'bufferView': koy(v.tobytes(), h), 'componentType': 5123 if tip == 'SCALAR' else 5126, 'count': len(v), 'type': tip, **({'min': [float(q) for q in v.min(0)], 'max': [float(q) for q in v.max(0)]} if sinir else {})}); return len(J['accessors']) - 1
    for im, d in zip(J['images'], blok):
        if d is not None: im['bufferView'] = koy(d)
    J['meshes'] = []; unity = blok[0] is None; J['materials'] = J['materials'][:1] + [{'name': 'Sandik_Ic', 'pbrMetallicRoughness': {'baseColorFactor': [1, 1, 1, 1], 'metallicFactor': 0, 'roughnessFactor': .85}, **({'extras': {'sc': {'noktaRenk': 1}}} if unity else {})}]
    for ad, _, v, t, renk in PAR: J['meshes'].append({'name': ad, 'primitives': [{'attributes': {'POSITION': eri(v[:, :3], 'VEC3', True), 'NORMAL': eri(v[:, 3:6] / np.maximum(np.linalg.norm(v[:, 3:6], axis=1, keepdims=True), 1e-9), 'VEC3'), **({'COLOR_0': eri(np.concatenate([v[:, 6:9], np.ones((len(v), 1))], 1), 'VEC4')} if renk else {'TEXCOORD_0': eri(v[:, 6:8], 'VEC2')})}, 'indices': eri(t.reshape(-1), 'SCALAR'), 'material': 1 if renk else 0}]})
    g = {'extras': {'sc': {'golge': 1}}} if unity else {}; J['nodes'] = [{'name': 'Ganimet_Sandigi', 'children': [1, 2, 3]}, {'name': 'Govde', 'mesh': 0, **g}, {'name': 'Ic', 'mesh': 1, **g}, {'name': 'Kapak', 'mesh': 2, 'translation': [MIL, DIK, 0], 'children': [4], **g}, {'name': 'Kapak_Ic', 'mesh': 3, **g}]; J['scenes'] = [{'nodes': [0]}]
    while len(b) % 4: b.append(0)
    J['buffers'] = [{'byteLength': len(b)}]; js = json.dumps(J, separators=(',', ':'), ensure_ascii=False).encode(); js += b' ' * (-len(js) % 4); open(os.path.join(UN, yol), 'wb').write(struct.pack('<4sII', b'glTF', 2, 28 + len(js) + len(b)) + struct.pack('<I4s', len(js), b'JSON') + js + struct.pack('<I4s', len(b), b'BIN\0') + bytes(b)); print(yol, 28 + len(js) + len(b))
yaz(UY, j, [None] * 3)
w, WB = coz(subprocess.run(['git', '-C', UN, 'show', f'{ASIL}:web/mj/Ganimet_Sandigi.glb'], capture_output=True, check=True).stdout)
blok = [WB[(v := w['bufferViews'][im['bufferView']]).get('byteOffset', 0):v.get('byteOffset', 0) + v['byteLength']] for im in w['images']]; assert all(w['bufferViews'][im['bufferView']]['buffer'] == 0 for im in w['images'])
for k in ('extensionsUsed', 'extensionsRequired'): w[k] = [x for x in w.get(k, []) if x not in ('EXT_meshopt_compression', 'KHR_mesh_quantization')]
yaz(WY, w, blok); print('dikiş', DIK, 'kenar', round(X, 3), round(Z, 3), 'üçgen', [len(x[3]) for x in PAR])
