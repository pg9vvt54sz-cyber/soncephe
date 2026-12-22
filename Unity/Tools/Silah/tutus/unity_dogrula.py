# Unity'ye aktarılan tutuş verisinin (X aynalı, kabza orijinli) doğrulaması.
# Aynı el/parmak eklemi konumları iki yoldan hesaplanır:
#   A) tarayıcı uzayında, ham veriyle (tarayıcıda ölçülüp ekran görüntüleriyle doğrulanan hâl)
#   B) Unity uzayında, aktarılan veriyle ve Unity betiklerindeki formüllerle
#        el:     konum = hedef.p,  dönüş = silahDönüşü × r × dinlenme            (WeaponHolder)
#        parmak: üst kemiğin farkı × x × dinlenme (kök = el × x0, orta = kök × x1 …) (HandGripPoser)
# B, A'nın tam aynası olmalı: eklem konumları (x işareti dışında) ve silah yüzeyine uzaklıklar aynı çıkmalı.
# kullanım: python unity_dogrula.py <Unity tutus_unity.json> <geo klasörü (tarayıcı silah uzayı)> <ham tutus_unity.json>
import json, sys, numpy as np
from scipy.spatial import cKDTree
U = json.load(open(sys.argv[1])); GEO = sys.argv[2]; HAM = json.load(open(sys.argv[3]))
def qmul(a, b):
    ax, ay, az, aw = a; bx, by, bz, bw = b
    return np.array([aw * bx + ax * bw + ay * bz - az * by, aw * by - ax * bz + ay * bw + az * bx, aw * bz + ax * by - ay * bx + az * bw, aw * bw - ax * bx - ay * by - az * bz])
def qrot(q, v):
    x, y, z, w = q; u = np.array([x, y, z]); return v + 2 * np.cross(u, np.cross(u, v) + w * v)
def eklemler(p, D, X, rest):
    J = [p]
    for f in range(5):                                       # baş, işaret, orta, yüzük, serçe × (kök, orta, uç)
        d1 = qmul(D, X[3 * f]); d2 = qmul(d1, X[3 * f + 1])
        j0 = p + qrot(D, rest[1 + 3 * f] - rest[0]); j1 = j0 + qrot(d1, rest[2 + 3 * f] - rest[1 + 3 * f]); j2 = j1 + qrot(d2, rest[3 + 3 * f] - rest[2 + 3 * f]); J += [j0, j1, j2]
    return np.array(J)
K = {k['ad']: k for k in U['karakterler']}; enFark = 0; enUz = 0; say = 0; ozet = {'R': [], 'L': [], 'M': []}
for e in U['eller']:
    ham = HAM['el'][e['karakter'] + '|' + e['silah']]; kb = np.array(HAM['silah'][e['silah']]['kabza'])
    G = np.array(json.load(open(f"{GEO}/{e['silah']}.json"))['P']).reshape(-1, 3); agacA = cKDTree(G); agacB = cKDTree((G - kb) * [-1, 1, 1])
    for yan, kay, tarayici in (('R', 'sagElKemik', 'Right'), ('L', 'solElKemik', 'Left'), ('M', 'solElKemik', 'Left')):
        h = e[yan]
        assert h['gecerli'] == (yan in ham), (e['karakter'], e['silah'], yan)
        if not h['gecerli']: continue
        restA = np.array([b['p'] for b in HAM['kar'][e['karakter']]['kemik'][tarayici].values()]); a = ham[yan]
        JA = eklemler(np.array(a['p']), np.array(a['r']), np.array(a['x']), restA)
        JB = eklemler(np.array(h['p']), np.array(h['r']), np.array(h['x']).reshape(15, 4), np.array(K[e['karakter']][kay]).reshape(16, 3))
        fark = np.abs((JA - kb) * [-1, 1, 1] - JB).max() * 1000; uA = agacA.query(JA)[0] * 1000; uB = agacB.query(JB)[0] * 1000
        enFark = max(enFark, fark); enUz = max(enUz, np.abs(uA - uB).max()); say += 1; ozet[yan].append(uB[1:].mean())
        if 'd' in a:                                          # işaret parmağı tetiğin dışında
            XA = np.array(a['x']); XA[3:6] = a['d']; XB = np.array(h['x']).reshape(15, 4); XB[3:6] = np.array(h['d']).reshape(3, 4)
            fa = eklemler(np.array(a['p']), np.array(a['r']), XA, restA); fb = eklemler(np.array(h['p']), np.array(h['r']), XB, np.array(K[e['karakter']][kay]).reshape(16, 3))
            enFark = max(enFark, np.abs((fa - kb) * [-1, 1, 1] - fb).max() * 1000)
print(f'{say} el tutuşu (sağ {len(ozet["R"])}, sol {len(ozet["L"])}, şarjör {len(ozet["M"])}) iki yoldan hesaplandı')
print(f'eklem konumu farkı (tarayıcı ↔ Unity aynası) en çok {enFark:.3f} mm; silah yüzeyine uzaklık farkı en çok {enUz:.3f} mm')
print('parmak eklemlerinin silah yüzeyine ortalama uzaklığı (eklem merkezi; parmak yarıçapı dahil değil): sağ %.1f mm, sol %.1f mm, şarjör %.1f mm' % tuple(np.mean(ozet[y]) for y in 'RLM'))
print('SONUÇ:', 'UYGUN' if enFark < 0.2 and enUz < 0.2 else 'UYUŞMUYOR'); sys.exit(0 if enFark < 0.2 and enUz < 0.2 else 1)
