# doku esnemesi denetimi: her üçgende uv->3B dönüşümünün iki eksen yoğunluğu (texel/m) oranı. Aşan (>2) üçgenleri alan payıyla listeler
import sys, json, struct, io, numpy as np
from PIL import Image
S = '/tmp/claude-0/s/063057783081/scratchpad/v53/O/'
def oku(f):
    b = open(f, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; j = json.loads(b[20:20 + n]); B = b[28 + n:]; T = {5126: ('<f4', 4), 5123: ('<u2', 2), 5121: ('u1', 1), 5125: ('<u4', 4)}; SAY = dict(SCALAR=1, VEC2=2, VEC3=3, VEC4=4)
    def ac(i): a = j['accessors'][i]; v = j['bufferViews'][a['bufferView']]; c = SAY[a['type']]; return np.frombuffer(B, T[a['componentType']][0], a['count'] * c, v.get('byteOffset', 0) + a.get('byteOffset', 0)).reshape(-1, c)
    def boy(m):
        t = (m['pbrMetallicRoughness'].get('baseColorTexture') or m.get('emissiveTexture')) if m else None
        if t is None: return (1024, 1024)
        im = j['images'][j['textures'][t['index']]['source']]; v = j['bufferViews'][im['bufferView']]; return Image.open(io.BytesIO(B[v['byteOffset']:v['byteOffset'] + v['byteLength']])).size
    BO = [boy(m) for m in j['materials']]
    for m in j['meshes']:
        for p in m['primitives']: yield m['name'], j['materials'][p['material']]['name'], ac(p['attributes']['POSITION']).astype('f8'), ac(p['attributes']['TEXCOORD_0']).astype('f8'), ac(p['indices']).reshape(-1, 3).astype(int), BO[p['material']]
def oran(P, U, F, wh):
    e1, e2 = P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]]; al = np.linalg.norm(np.cross(e1, e2), axis=1) / 2; L = np.linalg.norm(e1, axis=1); x = e1 / np.maximum(L, 1e-12)[:, None]; a = (e2 * x).sum(1); h = np.sqrt(np.maximum((e2 * e2).sum(1) - a * a, 1e-18)); u1, u2 = (U[F[:, 1]] - U[F[:, 0]]) * wh, (U[F[:, 2]] - U[F[:, 0]]) * wh
    c0 = u1 / np.maximum(L, 1e-12)[:, None]; c1 = (u2 - c0 * a[:, None]) / h[:, None]; A_ = (c0 ** 2).sum(1); D_ = (c1 ** 2).sum(1); B_ = (c0 * c1).sum(1); s = np.sqrt((A_ - D_) ** 2 + 4 * B_ ** 2); s1 = np.sqrt((A_ + D_ + s) / 2); s2 = np.sqrt(np.maximum((A_ + D_ - s) / 2, 0)); return al, s1, s2
if __name__ == '__main__':
    es = float(sys.argv[2]) if len(sys.argv) > 2 else 2.
    for f in sys.argv[1].split(','):
        R = []; ta = tk = tn = tc = 0
        for ad, mal, P, U, F, wh in oku(f'{S}ham/{f}.glb'):
            al, s1, s2 = oran(P, U, F, np.array(wh, 'f8')); g = al > 1e-7; r = s1 / np.maximum(s2, 1e-9); k = g & (r > es * 1.02); ta += al[g].sum(); tk += al[k].sum(); tn += g.sum(); tc += k.sum()
            if k.any(): c = P[F[k]].mean(1); i = np.argmax(al[k] * np.minimum(r[k], 50)); R.append((al[k].sum() / al[g].sum(), ad, mal, int(k.sum()), int(g.sum()), round(float(np.median(r[k])), 1), np.round(c[i], 2).tolist(), round(float(r[k][i]), 1)))
        print(f'== {f}: aşan üçgen {tc}/{tn}, alan payı %{100 * tk / ta:.2f}')
        for q in sorted(R, reverse=True)[:int(sys.argv[3]) if len(sys.argv) > 3 else 200]: print(f'  %{100 * q[0]:5.1f} {q[1]} [{q[2]}] {q[3]}/{q[4]} orta {q[5]} en kötü {q[7]} @ {q[6]}')
