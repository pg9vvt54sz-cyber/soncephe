# SON CEPHE - şehir v2 koordinat dönüşümü denetimi (Unity Editor olmadan, sayısal).
# Aynı örnek için iki bağımsız yol karşılaştırılır:
#   (A) tarayıcı: web GLB köşeleri -> three.js matrisi (T · Ry(yaw)·Rx(ex)·Rz(ez) · S) -> dünya; sonra Unity dünyasına Z aynası
#   (B) Unity:   Unity FBX köşeleri -> SehirDonusum (C# ile aynı formül: konum (x,y,-z), q = X-aynası(qY(pi+yaw)·qX(ex)·qZ(ez)), ölçek)
# ve dökümdeki `lamba` konumları (tarayıcının kendi hesabı) ile kit kaydındaki ışık noktasının (B) dönüşümü.
# kullanım: python -I sehir_donusum_denetle.py <bulutlar.npz> <_kitler.json> <sehir_duzeni.json>
import sys, json, math
import numpy as np
from scipy.spatial import cKDTree

Z = np.load(sys.argv[1]); K = json.load(open(sys.argv[2], encoding='utf-8'))['modeller']; D = json.load(open(sys.argv[3], encoding='utf-8'))

BOY = {'Helikopter_Enkaz_1': 17.0, 'Kum_Torbasi_Siper_1': 4.2, 'Ucak_Parca_1': 13.0}   # game.js SIZE ('m' = en uzun kenar, m)

def Rx(a): c, s = math.cos(a), math.sin(a); return np.array([[1, 0, 0], [0, c, -s], [0, s, c]])
def Ry(a): c, s = math.cos(a), math.sin(a); return np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]])
def Rz(a): c, s = math.cos(a), math.sin(a); return np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]])

def three_dunya(tl, o):          # tl: three.js yerel köşeler
    x, y, z, yaw, s, _, ex, ez, sy = o
    R = Ry(yaw) @ Rx(ex) @ Rz(ez)
    return (tl * np.array([s, sy, s])) @ R.T + np.array([x, y, z])

def q_eksen(ax, a): h = a / 2; return np.array([ax[0] * math.sin(h), ax[1] * math.sin(h), ax[2] * math.sin(h), math.cos(h)])
def q_carp(a, b):
    ax, ay, az, aw = a; bx, by, bz, bw = b
    return np.array([aw * bx + ax * bw + ay * bz - az * by, aw * by - ax * bz + ay * bw + az * bx, aw * bz + ax * by - ay * bx + az * bw, aw * bw - ax * bx - ay * by - az * bz])
def q_mat(q):
    x, y, z, w = q
    return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]])

def unity_dunya(ul, o, web_olcek=1.0):   # ul: Unity yerel köşeler; SehirDonusum.OrnekNokta ile aynı
    x, y, z, yaw, s, _, ex, ez, sy = o
    q = q_carp(q_carp(q_eksen((0, 1, 0), math.pi + yaw), q_eksen((1, 0, 0), ex)), q_eksen((0, 0, 1), ez))
    q = np.array([q[0], -q[1], -q[2], q[3]])
    return (ul * np.array([s, sy, s]) * web_olcek) @ q_mat(q).T + np.array([x, y, -z])

def cham(a, b): return 0.5 * (cKDTree(b).query(a)[0].mean() + cKDTree(a).query(b)[0].mean())

print('--- 1) köşe bulutu: tarayıcı (Z aynalı) ile Unity dönüşümü')
for ad in ['PH_Agac_Jakaranda', 'PH_Projektor_Ayakli', 'PH_Elektrik_Diregi', 'PH_Sokak_Banki', 'OGA_Yikik_Bina_1', 'Helikopter_Enkaz_1', 'Ucak_Parca_1', 'Kum_Torbasi_Siper_1']:
    bw, bu = Z[ad + '|w'], Z[ad + '|u']                      # Blender uzayı
    if K[ad]['tur'] != 'kit':                                # web: game.js normalized() = SIZE tablosuna ölçekle, tabana/ortaya oturt
        if ad in BOY: bw = bw * (BOY[ad] / (bw.max(0) - bw.min(0)).max())
        mn, mx = bw.min(0), bw.max(0); bw = bw - np.array([(mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2, mn[2]])
    tl = np.stack([bw[:, 0], bw[:, 2], -bw[:, 1]], 1)        # glTF/three.js yerel
    ul = np.stack([-bu[:, 0], bu[:, 2], -bu[:, 1]], 1)       # Unity FBX yerel
    orn = D['ornek'][ad]; egik = [o for o in orn if o[6] or o[7]]; sec = (egik[:1] or orn[:1]) + orn[-1:]
    for o in sec:
        A = three_dunya(tl, o) * np.array([1, 1, -1]); B = unity_dunya(ul, o, K[ad]['web_olcek'])
        # yanlış işaretli seçenekler (karşılaştırma için): yaw = -yaw (ayna yok), yaw = 180+yaw
        o2 = list(o); o2[3] = -o[3] + math.pi; C = unity_dunya(ul * np.array([-1, 1, 1]), o, K[ad]['web_olcek'])
        fark_k = max(np.abs(A.min(0) - B.min(0)).max(), np.abs(A.max(0) - B.max(0)).max())
        print(f"{ad:22s} yaw={o[3]:6.3f} eğim=({o[6]:.2f},{o[7]:.2f}) ölçek=({o[4]:.3f},{o[8]:.3f})  bulut sapması={cham(A, B):.4f} m  sınır kutusu farkı={fark_k:.4f} m  | X aynası unutulsaydı: {cham(A, C):.3f} m")

print('--- 2) ışık noktası: dökümdeki `lamba` (tarayıcının hesabı) ile kit kaydı + Unity dönüşümü')
L = np.array([[l[0], l[1], -l[2]] for l in D['lamba']])
for ad in ['PH_Projektor_Ayakli', 'PH_Sokak_Lambasi_1']:
    p = np.array([K[ad]['isik']['pos']]); e = []; ey = []
    for o in D['ornek'][ad]:
        if o[6] or o[7]: continue                            # tarayıcı lamba konumunda eğimi hesaba katmaz
        w = unity_dunya(p, o)[0]; e.append(np.abs(L - w).max(1).min())
        w2 = unity_dunya(p * np.array([-1, 1, 1]), o)[0]; ey.append(np.abs(L - w2).max(1).min())
    print(f"{ad:22s} yerel ışık {p[0].tolist()}  örnek={len(e)}  en büyük sapma={max(e):.4f} m  (X işareti ters olsaydı: {max(ey):.4f} m)")
