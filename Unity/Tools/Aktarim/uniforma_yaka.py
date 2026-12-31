"""SON CEPHE – Ali'nin Çanakkale üniformasında yaka çeneye batıyordu (web'de de öyle): boyun Can'ınkinden 8 cm kısa, yaka ise aynı boydaydı.
Yaka ve kayışların boyundaki bölümü, yüzün kaydığı kadar yukarıda kalacak biçimde kısaltılır. Can'ın dosyası ölçüdür; yinelenince bir şey değişmez. is_karakter.mjs'den sonra yeniden koşulur."""
import json, os, struct
import numpy as np
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/SonCephe/Art/Web/Kostum/asker55_')
def ac(k):
    b = bytearray(open(D + k + '.glb', 'rb').read()); n = struct.unpack('<I', b[12:16])[0]; return b, json.loads(b[20:20 + n]), 28 + n
def dizi(b, J, o, i):
    a = J['accessors'][i]; v = J['bufferViews'][a['bufferView']]; t = {5126: '<f4', 5123: '<u2'}[a['componentType']]; c = {'VEC2': 2, 'VEC3': 3}[a['type']]; s = np.dtype(t).itemsize
    return np.ndarray((a['count'], c), t, b, o + v.get('byteOffset', 0) + a.get('byteOffset', 0), (v.get('byteStride') or s * c, s))
def parca(X): return {m['name']: m['primitives'][0]['attributes'] for m in X[1]['meshes']}
C, A = ac('Can'), ac('Ali'); pc, pa = parca(C), parca(A)
for ad in ('Uni_Baz', 'Uni_Techizat', 'Uni_Canta'):
    c = dizi(*C, pc[ad]['POSITION']).astype(float); a = dizi(*A, pa[ad]['POSITION']); u = dizi(*A, pa[ad]['TEXCOORD_0']); u = u / 65535. if u.dtype == np.uint16 else u
    t = np.clip((c[:, 1] - 1.415) / (1.555 - 1.415), 0, 1); en = 1 - np.clip((np.abs(c[:, 0]) - .10) / .06, 0, 1); ust = .134 - .078 * t; dy = a[:, 1] - c[:, 1]
    q = (u[:, 1] < .68) & (t > 0) & (en > 0); y = np.where(q, a[:, 1] - np.maximum(0, dy - ust) * en, a[:, 1]); print(ad, 'taşınan köşe', int((np.abs(y - a[:, 1]) > 1e-4).sum()), 'en çok', round(float((a[:, 1] - y).max()), 3), 'm'); a[:, 1] = y
open(D + 'Ali.glb', 'wb').write(A[0])
