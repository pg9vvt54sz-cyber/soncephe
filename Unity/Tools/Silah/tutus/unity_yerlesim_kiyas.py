# Silahın gövdeye yerleşimi: tarayıcıdaki kavrama.js formülleri ile Unity'deki WeaponHolder.Grip.cs formüllerinin
# aynı sonucu verdiğinin sayısal denetimi (durağan durum: dinlenme pozundaki iskelet, yumuşatmalar hedefte).
#   A) tarayıcı uzayı (+X sol): kavrama.js'ten aktarılan formüller, PROFIL değerleri kavrama.js'ten okunur
#   B) Unity uzayı (+X sağ): WeaponHolder.Grip.cs'ten aktarılan formüller, poz değerleri WeaponGripProfile.cs'ten okunur,
#      silah/karakter verisi Unity'ye aktarılan tutus_unity.json'dan gelir
# B, A'nın aynası çıkmalı (konum (-x,y,z), dönüş M·R·M). C# burada çalıştırılamadığı için formüller elle aktarılmıştır;
# amaç işaret/ayna/sabit hatalarını yakalamaktır.
# kullanım: python unity_yerlesim_kiyas.py <kavrama.js> <WeaponGripProfile.cs> <ham tutus_unity.json> <Unity tutus_unity.json> <geo klasörü>
import json, re, sys, math, numpy as np
JS, CS, HAM, UNI, GEO = sys.argv[1:6]
HAM = json.load(open(HAM)); UNI = json.load(open(UNI))
def Rx(a): c, s = math.cos(a), math.sin(a); return np.array([[1, 0, 0], [0, c, -s], [0, s, c]])
def Ry(a): c, s = math.cos(a), math.sin(a); return np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]])
def Rz(a): c, s = math.cos(a), math.sin(a); return np.array([[c, -s, 0], [s, c, 0], [0, 0, 1]])
E = lambda x, y, z: Ry(y) @ Rx(x) @ Rz(z)              # three.js 'YXZ' = Unity Quaternion.Euler(x,y,z) (radyan)
D = math.radians
def slerp(A, B, t):
    from scipy.spatial.transform import Rotation as Ro, Slerp
    return Slerp([0, 1], Ro.from_matrix([A, B]))(t).as_matrix()
clamp = lambda x, a, b: max(a, min(b, x)); lerp = lambda a, b, t: a + (b - a) * t
nrm = lambda v: v / np.linalg.norm(v)

# ---- profil değerleri kaynak dosyalardan
js = open(JS).read(); PW = {}
for tur, govde in re.findall(r"^  (\w+): \{([^\n]*?)\},?$", js[js.index('export const PROFIL'):js.index('export const turAd')], re.M):
    p = {m: [float(x) for x in a.split(',')] for m, a in re.findall(r"(\w+): P\(([^)]*)\)", govde)}
    c = re.search(r"capraz: ([\d.]+)", govde); p['capraz'] = float(c.group(1)) if c else 0
    PW[tur] = p
cs = open(CS).read(); PU = {}
CASE = dict(AssaultRifle='taarruz', Sniper='keskin', SMG='hafif', Shotgun='pompali', LMG='agir', Pistol='tabanca')
for case, tur in CASE.items():
    blok = cs[cs.index('case GripType.' + case + ':'):]; blok = blok[:blok.index('break;')]
    pozlar = [[float(x.replace('f', '')) for x in a.split(',')] for a in re.findall(r"P\(([^)]*)\)", blok)]
    assert len(pozlar) == 6, (case, len(pozlar))
    U = lambda a: dict(off=np.array([-a[0], a[1], a[2]]), eul=np.array([math.degrees(a[3]), -math.degrees(a[4]), -math.degrees(a[5])]))   # WeaponGripProfile.P
    p = dict(zip(['ready', 'aim', 'run', 'sprint', 'prone', 'lobby'], map(U, pozlar)))
    p['portArms'] = 'portArms = false' not in blok; m = re.search(r"portArmsForward = ([\d.]+)f", blok); p['portF'] = float(m.group(1)) if m else 0.0
    PU[tur] = p
MOD = dict(hazir='ready', nisan='aim', kos='run', depar='sprint', yat='prone', lobi='lobby')
WP = dict(nisan=1, yat=1, hazir=.85, kos=.5, depar=0, lobi=0)

def iskelet(kar):
    r = json.load(open(f'{GEO}/{kar}.json')); W = {b['n']: np.array(b['w']).reshape(4, 4).T[:3, 3] for b in r['B']}
    return {k: W[k] for k in ('UpperChest', 'Head', 'Neck', 'Right_UpperArm', 'Left_UpperArm')}

def tarayici(kar, silah, mod, pitch, yaw):
    K = HAM['kar'][kar]; S = HAM['silah'][silah]; P = PW[S['tur']]; ev = HAM['el'][kar + '|' + silah]; B = iskelet(kar); tab = S['tur'] == 'tabanca'
    p = P[mod]; o, e = np.array(p[:3]), p[3:]; pr = 1.0 if mod == 'yat' else 0.0; nis = 1.0 if mod in ('nisan', 'yat') else 0.0; dep = 1.0 if mod == 'depar' else 0.0
    pt = clamp(pitch, -.95, .95) * WP[mod]; q3 = Ry(yaw); kolB = K['kol'][0] + K['kol'][1]; h = B['UpperChest']
    t = np.array(K['cep']) + h
    if pr > .001: t = lerp(t, B['Right_UpperArm'] + q3 @ np.array([.045, .05, .125]), pr)
    gy = 0.0
    if dep > .01: gy = 0 - yaw; gy = clamp(math.atan2(math.sin(gy), math.cos(gy)), -.7, .7) * .8 * dep
    q = E(e[0] - pt, e[1] + yaw + gy, e[2]); dip = S.get('dip'); depL = 0; kabza = np.array(S['kabza'])
    if tab:
        gyuk = B['Head'][1] + K['goz'][1] * .9; a = Rx(-pt) @ np.array([0, 0, kolB * .80 * o[2]])
        t = np.array([B['Neck'][0], gyuk - (S['gez'] - kabza[1]), B['Neck'][2]]) + q3 @ a + q3 @ np.array([o[0], o[1], 0]); a = kabza
    else:
        if not dip: dip = [0, kabza[1] + .03, kabza[2] - .17]
        t = t + q3 @ o
        if nis > .01:
            goz = B['Head'] + np.array(K['goz']); t[1] += clamp(goz[1] - (t[1] + S['gez'] - dip[1]), -.05, .05) * nis
            b = q3 @ np.array([1., 0, 0]); kay = (B['Head'] - t) @ b - lerp(.05, .075, pr)
            if kay < 0: t = t + b * max(kay, -.09) * nis
        if dep > .01 and 'L' in ev and P['capraz']:
            sc = kolB / .54; dl = B['Left_UpperArm'] + q3 @ (np.array([.03, -.21, .27 + (P['capraz'] - 1)]) * sc); c = B['Right_UpperArm'] + q3 @ (np.array([-.05, -.43, .17 + (P['capraz'] - 1)]) * sc); b = nrm(dl - c)
            q = slerp(q, E(math.asin(clamp(-b[1], -1, 1)), math.atan2(b[0], b[2]), e[2]), dep); dl = dl - b * .105; depL = (ev['L']['p'][2] + kabza[2]) / 2
        a = np.array(dip)
    t = t - q @ a
    if depL: t = lerp(t, dl - q @ np.array([0, dip[1], depL]), dep)
    if pr > .5:
        mn = min((q @ np.array([0, S['kutu'][0][1], S['kutu'][i][2] * (.5 if j else 1)]))[1] for i in (0, 1) for j in (0, 1))
        if t[1] + mn < .012: t[1] = .012 - mn
    if pr < .98:
        Y = K['yuz']; g = 0.0
        def on(x, y):
            i, j = (x - Y['x0']) / Y['a'], (y - Y['y0']) / Y['a']
            if i < 0 or j < 0 or i >= Y['n'] - 1 or j >= Y['m'] - 1: return -9
            a_, b_ = int(i), int(j); u, v = i - a_, j - b_; k = b_ * Y['n'] + a_; z = Y['z']; pp = [z[k], z[k + 1], z[k + Y['n']], z[k + Y['n'] + 1]]
            return -9 if min(pp) < -5 else (pp[0] * (1 - u) + pp[1] * u) * (1 - v) + (pp[2] * (1 - u) + pp[3] * u) * v
        ic = []
        if S.get('dip'):
            for y, z in ((.05, .012), (-.07, .012), (0, .1), (0, .2), (-.03, .3)):
                for x in (-.018, .018): ic.append((np.array([x, S['dip'][1] + y * (1 if z < .05 else .4), S['dip'][2] + z]), 0 if z < .05 else .008))
        else: ic.append((np.array([0, kabza[1] + .06, S['kutu'][0][2]]), .03))
        for n, w in ic:
            a_ = q @ n + t - h
            if a_[2] > -.12: g = max(g, on(a_[0], a_[1]) + w + .035 * dep - a_[2])
        if g > 0: t = t + np.array([0, 0, min(g, .22) * (1 - pr)])
    return t, q, kabza

def unity(kar, silah, mod, pitch, yaw):
    mt = next(k for k in UNI['karakterler'] if k['ad'] == kar); s = next(x for x in UNI['silahlar'] if x['ad'] == silah); ev = next(x for x in UNI['eller'] if x['karakter'] == kar and x['silah'] == silah)
    gp = PU[s['tur']]; pose = gp[MOD[mod]]; B = {k: v * [-1, 1, 1] for k, v in iskelet(kar).items()}; k = 1.0; pistol = s['tur'] == 'tabanca'
    proneW = 1.0 if mod == 'yat' else 0.0; nisW = 1.0 if mod in ('nisan', 'yat') else 0.0; depW = 1.0 if mod == 'depar' else 0.0; pitchW = WP[mod]
    armLen = mt['ustKol'] + mt['onKol']; chestL = B['UpperChest']; headL = B['Head']; shR = B['Right_UpperArm']; shL = B['Left_UpperArm']
    gripL = np.zeros(3); hasStock = s['dipcikVar']; stockL = np.array(s['dipcik']) if hasStock else np.array([0, gripL[1] + 0.03, gripL[2] - 0.17]); sightY = s['nisangahY']
    bmin, bmax = np.array(s['kutuMin']), np.array(s['kutuMax'])
    pocket = chestL + np.array(mt['cep']) * k
    pitchUp = clamp(math.degrees(pitch), -55, 55); yawS = -math.degrees(yaw)         # Unity'de sapma + = sağ
    pt = pitchUp * pitchW; yawQ = E(0, D(yawS), 0)
    if proneW > 0.001: pocket = lerp(pocket, shR + yawQ @ (np.array([-0.045, 0.05, 0.125]) * k), proneW)
    gy = 0.0
    if depW > 0.01: gy = clamp(((0 - yawS + 180) % 360) - 180, -40, 40) * 0.8 * depW
    eu = pose['eul']; off = pose['off']; rot = E(D(eu[0] - pt), D(eu[1] + yawS + gy), D(eu[2])); port = False
    if pistol:
        neck = B['Neck']; eyeY = headL[1] + mt['goz'][1] * k * 0.9; fwd = E(D(-pt), 0, 0) @ np.array([0, 0, armLen * 0.80 * off[2]])
        anchor = np.array([neck[0], eyeY - (sightY - gripL[1]) * k, neck[2]]) + yawQ @ fwd + yawQ @ np.array([off[0] * k, off[1] * k, 0]); anchorL = gripL
    else:
        anchor = pocket + yawQ @ (off * k)
        if nisW > 0.01:
            eye = headL + np.array(mt['goz']) * k; anchor[1] += clamp(eye[1] - (anchor[1] + (sightY - stockL[1]) * k), -0.05, 0.05) * nisW
            left = yawQ @ np.array([-1., 0, 0]); kay = (headL - anchor) @ left - lerp(0.05, 0.075, proneW)
            if kay < 0: anchor = anchor + left * (max(kay, -0.09) * nisW)
        if depW > 0.01 and gp['portArms'] and ev['L']['gecerli']:
            sc = armLen / 0.54; f = gp['portF']; lp = shL + yawQ @ (np.array([-0.03, -0.21, 0.27 + f]) * sc); bp = shR + yawQ @ (np.array([0.05, -0.43, 0.17 + f]) * sc); b = nrm(lp - bp)
            pr = E(math.asin(clamp(-b[1], -1, 1)), math.atan2(b[0], b[2]), D(eu[2])); rot = slerp(rot, pr, depW); portPoint = lp - b * (0.105 * k); portZ = (ev['L']['p'][2] + gripL[2]) * 0.5; port = True
        anchorL = stockL
    origin = anchor - rot @ (anchorL * k)
    if port: origin = lerp(origin, portPoint - rot @ (np.array([0, stockL[1], portZ]) * k), depW)
    if proneW > 0.5:
        mn = min((rot @ (np.array([0, bmin[1], (bmin[2] if i == 0 else bmax[2]) * (1 if j == 0 else 0.5)]) * k))[1] for i in (0, 1) for j in (0, 1))
        if origin[1] + mn < 0.012: origin[1] = 0.012 - mn
    if proneW < 0.98 and mt['on']:
        def front(x, y):
            i, j = (x - mt['onX0']) / mt['onHucre'], (y - mt['onY0']) / mt['onHucre']
            if i < 0 or j < 0 or i >= mt['onSutun'] - 1 or j >= mt['onSatir'] - 1: return -9
            a_, b_ = int(i), int(j); u, v = i - a_, j - b_; kk = b_ * mt['onSutun'] + a_; z = mt['on']; pp = [z[kk], z[kk + 1], z[kk + mt['onSutun']], z[kk + mt['onSutun'] + 1]]
            return -9 if min(pp) < -5 else (pp[0] * (1 - u) + pp[1] * u) * (1 - v) + (pp[2] * (1 - u) + pp[3] * u) * v
        inner = []
        if hasStock:
            for y, z in ((0.05, 0.012), (-0.07, 0.012), (0, 0.1), (0, 0.2), (-0.03, 0.3)):
                for j in (0, 1): inner.append((np.array([-0.018 if j == 0 else 0.018, stockL[1] + y * (1 if z < 0.05 else 0.4), stockL[2] + z]), 0 if z < 0.05 else 0.008))
        else: inner.append((np.array([0, gripL[1] + 0.06, bmin[2]]), 0.03))
        g = 0.0
        for n, w in inner:
            c = (origin + rot @ (n * k) - chestL) / k
            if c[2] <= -0.12: continue
            sf = front(c[0], c[1])
            if sf > -5: g = max(g, sf + w + 0.035 * depW - c[2])
        if g > 0: origin = origin + np.array([0, 0, min(g, 0.22) * k * (1 - proneW)])
    return origin, rot

M = np.diag([-1., 1, 1]); enK = 0; enA = 0; say = 0; kotu = []
for kar in ('Erkek', 'Askim', 'Tererist'):
    for silah, S in HAM['silah'].items():
        if S['tur'] in ('bicak', 'bomba'): continue
        for mod in MOD:
            for pitch, yaw in ((0, 0), (.3, 0), (-.35, .2), (.15, -.3)):
                t, q, kabza = tarayici(kar, silah, mod, pitch, yaw); o, r = unity(kar, silah, mod, pitch, yaw)
                # tarayıcıda silah kökü kutu ortasında, Unity'de kabzada: aynı nokta (kabza) karşılaştırılır
                pk = (t + q @ kabza) * [-1, 1, 1]; dk = np.linalg.norm(pk - o) * 1000; R = M @ q @ M; da = math.degrees(math.acos(clamp((np.trace(R.T @ r) - 1) / 2, -1, 1)))
                enK = max(enK, dk); enA = max(enA, da); say += 1
                if dk > 0.5 or da > 0.05: kotu.append((kar, silah, mod, pitch, yaw, round(dk, 2), round(da, 3)))
print(f'{say} durum (3 karakter × 8 silah × 6 duruş × 4 nişan yönü): kabza konumu farkı en çok {enK:.3f} mm, dönüş farkı en çok {enA:.4f}°')
for k in kotu[:12]: print('  FARK', k)
print('SONUÇ:', 'UYGUN' if not kotu else f'{len(kotu)} durumda fark var'); sys.exit(1 if kotu else 0)
