# Yürüyüş/koşu kliplerinin adım evresini FBX'ten ölçer (sol ayak ile sağ ayağın yükseklik farkının ana dalgası).
# Blend Tree bütün klipleri aynı normalize zamanda oynatır: evreler farklıysa çapraz karışımda bacaklar birbirine girer.
# Çıktıdaki kaydırma, SCAnimatorBuilder.StepOffset tablosuna (ChildMotion.cycleOffset) yazılır.
# kullanım: python3 evre.py <Kutuphane klasörü>      (numpy gerekir)
import sys, os; sys.dont_write_bytecode = True
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'ali71'))
from fbxoku import oku
import numpy as np
K = 46186158000
def R(e):
    x, y, z = np.radians(e); cx, sx, cy, sy, cz, sz = np.cos(x), np.sin(x), np.cos(y), np.sin(y), np.cos(z), np.sin(z)
    return np.array([[cz, -sz, 0], [sz, cz, 0], [0, 0, 1]]) @ np.array([[cy, 0, sy], [0, 1, 0], [-sy, 0, cy]]) @ np.array([[1, 0, 0], [0, cx, -sx], [0, sx, cx]])
def klipler(f):
    kok, _ = oku(f); b = {d[0]: d for d in kok}; ob = {}; mod = {}
    for d in b['Objects'][2]:
        i = int(d[1][0]); ad = d[1][1].split(b'\0')[0].decode() if len(d[1]) > 1 else ''; ob[i] = (d[0], ad, d)
        if d[0] == 'Model':
            p = {'Lcl Translation': np.zeros(3), 'Lcl Rotation': np.zeros(3), 'Lcl Scaling': np.ones(3), 'PreRotation': np.zeros(3)}
            for q in next(c for c in d[2] if c[0] == 'Properties70')[2]:
                n = q[1][0].decode()
                if n in p: p[n] = np.array([float(v) for v in q[1][4:7]])
            mod[i] = (ad, p)
    ust, bag = {}, {}
    for c in b['Connections'][2]:
        t, a, z = c[1][0], int(c[1][1]), int(c[1][2]); bag.setdefault(z, []).append((a, c[1][3].decode() if len(c[1]) > 3 else ''))
        if t == b'OO' and a in mod and z in mod: ust[a] = z
    cn = {}
    for z, L in bag.items():
        if z in mod:
            for a, pr in L:
                if a in ob and ob[a][0] == 'AnimationCurveNode': cn[a] = (z, pr)
    for i, (tip, ad, d) in ob.items():
        if tip != 'AnimationStack': continue
        egri = {}; tmax = 0; tmin = 1e30
        for lay, _ in bag.get(i, []):
            for n, _ in bag.get(lay, []):
                if n not in cn: continue
                for c, ek in bag.get(n, []):
                    e = {x[0]: x[1][0] for x in ob[c][2][2] if x[1]}; t = np.asarray(e['KeyTime'], float) / K; v = np.asarray(e['KeyValueFloat'], float)
                    egri[(cn[n][0], cn[n][1], 'XYZ'.index(ek[-1]))] = (t, v); tmax = max(tmax, t[-1]); tmin = min(tmin, t[0])
        yield ad.split('|')[-1], mod, ust, egri, tmin, tmax
def dunya(m, mod, ust, egri, t):
    M = np.eye(4)
    while m is not None:
        p = {k: v.copy() for k, v in mod[m][1].items()}
        for k in ('Lcl Translation', 'Lcl Rotation', 'Lcl Scaling'):
            for a in range(3):
                if (m, k, a) in egri: p[k][a] = np.interp(t, *egri[(m, k, a)])
        L = np.eye(4); L[:3, :3] = R(p['PreRotation']) @ R(p['Lcl Rotation']) @ np.diag(p['Lcl Scaling']); L[:3, 3] = p['Lcl Translation']; M = L @ M; m = ust.get(m)
    return M
if __name__ == '__main__':
    kl = sys.argv[1]; istenen = sys.argv[2:] or ['Walk_', 'Run_', 'Sprint_', 'Jog_', 'Crouch_Walk']
    for f in ('SC_AnimKutuphanesi.fbx', 'SC_AnimAli.fbx', 'SC_Ali69.fbx'):
        for ad, mod, ust, egri, a, b in klipler(os.path.join(kl, f)):
            if not any(s in ad for s in istenen): continue
            N = 48; kem = {n: i for i, (n, _) in mod.items()}; P = np.array([[dunya(kem[x], mod, ust, egri, a + (b - a) * j / N)[:3, 3] for x in ('Left_Foot', 'Right_Foot', 'Head', 'Hips', 'Left_UpperArm', 'Right_UpperArm')] for j in range(N)])
            u = int(np.argmax(np.abs((P[:, 2] - P[:, :2].mean(1)).mean(0)))); s = np.sign((P[:, 2] - P[:, :2].mean(1)).mean(0)[u]); bo = abs((P[:, 2] - P[:, :2].mean(1)).mean(0)[u])
            h = (P[:, 0, u] - P[:, 1, u]) * s; F = np.fft.fft(h) / N; faz = (-np.angle(F[1]) / (2 * np.pi)) % 1; yan = [q for q in range(3) if q != u]
            egim = (P[:, 2] - P[:, 3]); sag = P[:, 5] - P[:, 4]; sag[:, u] = 0; sag = sag.mean(0) / np.linalg.norm(sag.mean(0)); roll = np.degrees(np.arctan2(egim @ sag, egim[:, u] * s))
            print(f'{ad:20s} {b-a:5.2f} sn  evre {faz:.3f}  güç {2*abs(F[1])/bo:.3f}  gövde yana yatma ort {roll.mean():6.1f} salınım {np.ptp(roll):5.1f} derece')
