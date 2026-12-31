#!/usr/bin/env python3
# SON CEPHE: aktarılan haritalardaki görüntü/çarpışma uyuşmazlıklarını giderir (web'de de olan kusurlar). numpy gerekir.
#   1) python3 harita_onar.py yer        havada duran kıyı kayalarını yere indirir, uçak enkazını çarpışmasının üstüne oturtur (harita_<ad>_nesne.bytes)
#   2) mantik_calistir.py HaritaGorunTesti.cs <Veri> <ad> 6 <çıktı>.f4     görünen ama içinden geçilen kütlelerin kutularını çıkarır
#   3) python3 harita_onar.py kutu <ad> <çıktı>.f4     kutuları harita_<ad>.bytes içine 'ekKutu' olarak yazar (HaritaCarpisma okur)
# is_canakkale.mjs / is_ada.mjs / is_harita_veri.mjs dosyaları yeniden üretirse üç adım yinelenir; yinelemek zararsızdır.
import gzip, json, os, struct, sys
import numpy as np
V = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/SonCephe/Art/Web/Veri/')
TUR = {'f4': '<f4', 'f8': '<f8', 'i4': '<i4', 'u4': '<u4', 'i2': '<i2', 'u2': '<u2', 'u1': 'u1', 's1': 'i1'}; AD = {np.dtype(v).str: k for k, v in TUR.items()}
def ac(ad):
    b = open(V + ad + '.bytes', 'rb').read(); b = gzip.decompress(b) if b[:2] == b'\x1f\x8b' else b; assert b[:4] == b'SCH1'; n = struct.unpack('<i', b[4:8])[0]; j = json.loads(b[8:8 + n])
    return j, {k: np.frombuffer(b, TUR[t], n2, 8 + n + bas).copy() for k, (t, bas, n2) in j['dizi'].items()}
def yaz(ad, j, D):
    d, p, g = {}, 0, []
    for k, a in D.items(): u = a.tobytes(); d[k] = [AD[a.dtype.str], p, len(a)]; g.append(u + b'\0' * (-len(u) % 8)); p += len(g[-1])
    j['dizi'] = d; s = json.dumps(j, ensure_ascii=False, separators=(',', ':')).encode(); s += b' ' * (-len(s) % 8)
    u = b'SCH1' + struct.pack('<i', len(s)) + s + b''.join(g); y = V + ad + '.bytes'; sik = open(y, 'rb').read(2) == b'\x1f\x8b'; open(y, 'wb').write(gzip.compress(u, 9, mtime=0) if sik else u); print(ad, 'yazıldı')
def coz(a, k): n = len(a) // k; return np.stack([np.cumsum(a[c * n:(c + 1) * n].astype(np.int64)) for c in range(k)], 1)
def diz(a, t): return np.concatenate([np.diff(a[:, c], prepend=0) for c in range(a.shape[1])]).astype(t)
def don(q, p): t = 2 * np.cross(q[:3], p); return p + q[3] * t + np.cross(q[:3], t)
def koseler(j, D, g): # model köşeleri (web ekseni)
    ay = D['ay'].reshape(-1, 3); L = []
    for k in g['K']:
        if k[0] == 0 and k[2] != 2: L += [ay[j['ag'][p[0]][1]:j['ag'][p[0]][1] + j['ag'][p[0]][2]] for p in k[3]]
    return np.concatenate(L) * [-1, 1, 1]
def zemin(j, D): # iki yönlü ara değer; ızgara adımı W / (N − 1)
    N, W = j['N'], j['W']; H = D['yukseklik'].reshape(N, N) / 64.0
    def f(x, z): a, b = [np.clip((v + W / 2) * (N - 1) / W, 0, N - 1.001) for v in (x, z)]; i, k = a.astype(int), b.astype(int); u, v = a - i, b - k; return (H[k, i] * (1 - u) + H[k, i + 1] * u) * (1 - v) + (H[k + 1, i] * (1 - u) + H[k + 1, i + 1] * u) * v
    return f
def yer():
    for ad in ('canakkale', 'ada'):
        J, DD = ac('harita_' + ad); j, D = ac(f'harita_{ad}_nesne'); f = zemin(J, DD); Y = coz(D['ny'], 3); Q = D['nq'].reshape(-1, 4); S = D['no'].reshape(-1, 3); deg = 0
        for g in j['grup']:
            if ad == 'canakkale' and g['ad'].startswith('KiyiKaya'):   # alt ucu yere değmeyen kaya aşağı doğru uzatılır: tepesi ve çarpışması yerinde kalır
                M = koseler(j, D, g)
                for e in range(g['n0'], g['n0'] + g['n']):
                    q = Q[e] / np.linalg.norm(Q[e]); w = don(q, M * S[e]) + Y[e] / 1000; b = (w[:, 1] - f(w[:, 0], w[:, 2])).min()
                    if b < .1: continue
                    h0, h1 = w[:, 1].min(), w[:, 1].max(); k = (h1 - h0 + b + .25) / (h1 - h0); S[e, 1] *= k; w = don(q, M * S[e]) + Y[e] / 1000; Y[e, 1] += int(round((h1 - w[:, 1].max()) * 1000)); deg += 1
            if ad == 'ada' and g['ad'] == 'UcakEnkaz' and not g.get('onar'):   # modelin gövdesi x, çarpışmasınınki z boyunca: çeyrek tur + kanat hizası
                r = np.array([0, -.5 ** .5, 0, .5 ** .5])
                for e in range(g['n0'], g['n0'] + g['n']):
                    q = Q[e] / np.linalg.norm(Q[e]); Y[e] += np.round(don(q, np.array([[-1.1, 0, 2.0]]))[0] * 1000).astype(np.int64); Q[e] = np.round(32767 * np.concatenate([q[3] * r[:3] + r[3] * q[:3] + np.cross(q[:3], r[:3]), [q[3] * r[3] - q[:3] @ r[:3]]]))
                g['onar'] = 1; deg += 1
        print(ad, 'düzeltilen', deg)
        if deg: D['ny'] = diz(Y, '<i4'); D['no'] = S.reshape(-1).astype('<f4'); D['nq'] = Q.reshape(-1).astype('<i2'); yaz(f'harita_{ad}_nesne', j, D)
def kutu(ad, dosya):
    E = np.fromfile(dosya, '<f4').reshape(-1, 6); j, D = ac('harita_' + ad)
    for x, y, z in (g[:3] for g in j['ganimet']): E = E[~((E[:, 0] < x) & (E[:, 1] > x) & (E[:, 2] < z) & (E[:, 3] > z) & (E[:, 4] < y + 1) & (E[:, 5] > y + .35))]   # ganimet gömülmez
    D['ekKutu'] = E.reshape(-1).copy(); print(ad, 'ek kutu', len(E)); yaz('harita_' + ad, j, D)
if __name__ == '__main__': (yer if sys.argv[1] == 'yer' else lambda: kutu(sys.argv[2], sys.argv[3]))()
