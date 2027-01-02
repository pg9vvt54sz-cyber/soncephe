"""Anahtar duruşlardan klip üretir: kalça, göğüs, baş, el ve ayak yerleri anahtarlarda verilir; aradaki kareler taşmayan kübik eğriyle dolar, kol ve bacaklar iki kemikli çözülür.
Eksenler web'dekidir: x sola +, y yukarı, z ileri. Açılar derece: [öne eğilme +, sola dönme +, sağa yatma +]. Yerler anahtarın kendi uzayındadır (tırmanmada z = duvar yüzünden, y = kenardan)."""
import json, os, struct, sys
import numpy as np
BU = os.path.dirname(os.path.abspath(__file__)); UN = os.path.abspath(BU + '/../../..'); sys.path.insert(0, UN + '/Tools/Derleme/mantik/film')
import klip_yaz as K
ART = UN + '/Assets/SonCephe/Art/Web'
def qR(q): x, y, z, w = q; return np.array([[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w)], [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w)], [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y)]])
def Rq(m):
    t = np.trace(m)
    if t > 0: s = np.sqrt(t + 1) * 2; q = [(m[2, 1]-m[1, 2])/s, (m[0, 2]-m[2, 0])/s, (m[1, 0]-m[0, 1])/s, s/4]
    else:
        i = int(np.argmax(np.diag(m))); j, k = (i+1) % 3, (i+2) % 3; s = np.sqrt(max(1e-12, m[i, i]-m[j, j]-m[k, k]+1)) * 2; q = [0]*4; q[i] = s/4; q[j] = (m[j, i]+m[i, j])/s; q[k] = (m[k, i]+m[i, k])/s; q[3] = (m[k, j]-m[j, k])/s
    q = np.array(q); return q / np.linalg.norm(q)
def ek(v, a): # eksen çevresinde dönüş (rad)
    v = np.asarray(v, float); v = v / np.linalg.norm(v); return qR(np.r_[v * np.sin(a/2), np.cos(a/2)])
def eul(a): a = np.radians(a); return ek([0, 1, 0], a[1]) @ ek([1, 0, 0], a[0]) @ ek([0, 0, 1], a[2])
def kar(a, b, t): # iki dönüşün arası
    q = Rq(a.T @ b); q = q if q[3] >= 0 else -q; ac = 2 * np.arccos(min(1, q[3])); return a if ac < 1e-6 else a @ ek(q[:3], ac * t)
def bir(v): return v / max(1e-9, np.linalg.norm(v))
def cer(d, h): d = bir(np.asarray(d, float)); h = np.asarray(h, float); h = bir(h - d * (h @ d)); return np.c_[d, h, np.cross(d, h)]
def slerp(a, b, t):
    d = float(a @ b); b = -b if d < 0 else b; d = abs(d); t = float(t)
    if d > .9995: q = a + (b - a) * t
    else: o = np.arccos(d); q = (a * np.sin((1-t)*o) + b * np.sin(t*o)) / np.sin(o)
    return q / np.linalg.norm(q)
def yum(a, b, x): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)
def egri(T, V, t, e0=0, e1=0): # TirmanPlani.Egri
    n = len(T)
    if t <= T[0]: return V[0]
    if t >= T[-1]: return V[-1]
    i = int(np.searchsorted(T, t, 'right')) - 1; h = T[i+1] - T[i]; x = (t - T[i]) / h
    def m(k):
        if k == 0: return e0
        if k == n-1: return e1
        a, b, h0, h1 = (V[k]-V[k-1])/(T[k]-T[k-1]), (V[k+1]-V[k])/(T[k+1]-T[k]), T[k]-T[k-1], T[k+1]-T[k]
        if a * b <= 0: return 0
        w1, w2 = 2*h1+h0, h1+2*h0; return (w1+w2)/(w1/a+w2/b)
    return (2*x**3-3*x*x+1)*V[i] + (x**3-2*x*x+x)*h*m(i) + (3*x*x-2*x**3)*V[i+1] + (x**3-x*x)*h*m(i+1)

L = K.iskelet(K.Glb(ART + '/Karakter/Ali.glb')); AD = [b['ad'] for b in L]; NO = {a: i for i, a in enumerate(AD)}; UST = [b['ust'] for b in L]
G0 = [qR(q) for q in K.dunya(L, [np.array(b['q'], float) for b in L])]; P0 = []
for i, b in enumerate(L): P0.append(np.array(b['p'], float) if b['ust'] < 0 else P0[b['ust']] + G0[b['ust']] @ np.array(b['p'], float))
OF = [np.zeros(3) if u < 0 else P0[i] - P0[u] for i, u in enumerate(UST)]
PAR = [a for a in AD if any(x in a for x in ('Index', 'Middle', 'Ring', 'Little', 'Thumb'))]
# anahtar alanları: ad → (boyut, varsayılan)
ALAN = dict(kal=3, gov=3, gog=3, bas=3, elL=3, elR=3, dL=3, dR=3, aL=3, aR=3, wL=1, wR=1, pL=3, pR=3, kL=1, kR=1, ayL=3, ayR=3, fL=3, fR=3, tL=1, tR=1, zL=3, zR=3, kuL=2, kuR=2)
VAR = dict(gov=[0, 0, 0], gog=[0, 0, 0], bas=[0, 0, 0], dL=[0, 0, 1], dR=[0, 0, 1], aL=[0, -1, 0], aR=[0, -1, 0], wL=[0], wR=[0], pL=[.6, -.2, -1], pR=[-.6, -.2, -1], kL=[.35], kR=[.35], fL=[0, 0, 0], fR=[0, 0, 0], tL=[0], tR=[0], zL=[.15, 0, 1], zR=[-.15, 0, 1], kuL=[0, 0], kuR=[0, 0])
class Kacak: pass
def uzuv(S, W, a, b, pole):
    v = W - S; d = np.linalg.norm(v); en = (a + b) * .9985; kac = max(0, d - en); d = np.clip(d, abs(a - b) + .01, en); u = bir(v); p = np.asarray(pole, float); p = bir(p - u * (p @ u)); x = (a*a - b*b + d*d) / (2*d); y = np.sqrt(max(0, a*a - x*x)); E = S + u*x + p*y; return E, S + u*d, np.cross(p, u), kac
def coz(k, ek=None):
    """Bir karenin kemik dönüşleri (yerel), eklem yerleri ve uzanma açığı. k: alanlar (kalça dünyada)."""
    R = [None]*len(L); P = [None]*len(L); kac = {}
    Rh, Rc, Rb = eul(k['gov']), eul(k['gog']), eul(k['bas'])
    def koy(ad, r): i = NO[ad]; R[i] = r; P[i] = np.asarray(k['kal'], float) if UST[i] < 0 else P[UST[i]] + R[UST[i]] @ OF[i]
    koy('Hips', Rh); koy('Spine', kar(Rh, Rc, .34)); koy('Chest', kar(Rh, Rc, .67)); koy('UpperChest', Rc); koy('Neck', kar(Rc, Rb, .45)); koy('Head', Rb)
    for s, y in (('L', 1), ('R', -1)):
        n = 'Left_' if s == 'L' else 'Right_'; W = np.asarray(k['el'+s], float)
        S0 = P[NO['UpperChest']] + Rc @ OF[NO[n+'Shoulder']]; d = Rc.T @ bir(W - S0); yk, on = np.asarray(k['ku'+s]) + [34*max(0, d[1]-.05), 22*max(0, d[2]-.25)]
        koy(n+'Shoulder', Rc @ np.array(eul([0, -on*y, yk*y]))); U, F, H = NO[n+'UpperArm'], NO[n+'LowerArm'], NO[n+'Hand']; S = P[NO[n+'Shoulder']] + R[NO[n+'Shoulder']] @ OF[U]
        E, W2, h, kac['el'+s] = uzuv(S, W, np.linalg.norm(OF[F]), np.linalg.norm(OF[H]), k['p'+s]); h0 = np.array([0, -1., 0]) * y
        koy(n+'UpperArm', cer(E-S, h) @ cer(OF[F], h0).T); rf = cer(W2-E, h) @ cer(OF[H], h0).T; fd = bir(W2-E)
        g0 = bir(OF[NO[n+'MiddleProximal']]); a0 = np.array([0, -1., 0]); w = float(k['w'+s][0]); g = bir(rf @ g0 * (1-w) + bir(np.asarray(k['d'+s], float)) * w); a = bir(rf @ a0 * (1-w) + np.asarray(k['a'+s], float) * w)
        rh = cer(g, a) @ cer(g0, a0).T; q = Rq(rh @ rf.T); bur = 2*np.arctan2(q[:3] @ fd, q[3]); bur = (bur + np.pi) % (2*np.pi) - np.pi; koy(n+'LowerArm', ek_(fd, np.clip(bur*.5, -1.2, 1.2)) @ rf); koy(n+'Hand', rh)
        for a_ in PAR:
            if not a_.startswith(n): continue
            bas = 'Thumb' in a_; ax = np.cross(g0, a0) if not bas else np.array([0, 0, 1.]) * -y * 0 + bir(np.cross(g0, a0)) * .4 + np.array([0, -1., 0]) * .8 * y; der = (22 if bas else 52 if 'Proximal' in a_ else 62 if 'Intermediate' in a_ else 40) * float(k['k'+s][0]); koy(a_, R[UST[NO[a_]]] @ ek_(ax, np.radians(der)))
        A, B, C, T = NO[n+'UpperLeg'], NO[n+'LowerLeg'], NO[n+'Foot'], NO[n+'Toes']; S = P[0] + Rh @ OF[A]
        E, W2, h, kac['ay'+s] = uzuv(S, np.asarray(k['ay'+s], float), np.linalg.norm(OF[B]), np.linalg.norm(OF[C]), k['z'+s]); koy(n+'UpperLeg', cer(E-S, h) @ cer(OF[B], [1, 0, 0]).T); koy(n+'LowerLeg', cer(W2-E, h) @ cer(OF[C], [1, 0, 0]).T)
        rf = eul(k['f'+s]); koy(n+'Foot', rf); koy(n+'Toes', rf @ eul([-float(k['t'+s][0]), 0, 0]))
    for i, a in enumerate(AD):
        if R[i] is None: koy(a, R[UST[i]])
    Q = []
    for i in range(len(L)): w = R[i] @ G0[i]; Q.append(Rq(w) if UST[i] < 0 else Rq((R[UST[i]] @ G0[UST[i]]).T @ w))
    return np.array(Q), np.array(P), kac
ek_ = ek
def anahtar(KEY):
    """KEY: [(an, {alan: değer})…] verilmeyen alan bir öncekini sürdürür."""
    T = [t for t, _ in KEY]; son = {a: list(v) for a, v in VAR.items()}; sat = []
    for _, k in KEY: son = {**son, **{a: (v if isinstance(v, (list, tuple, np.ndarray)) else [v]) for a, v in k.items()}}; sat.append(son)
    return T, {a: np.array([s[a] for s in sat], float) for a in ALAN if a in sat[0]}
def klip(KEY, sure, n, kalca=None, kay=None, uc=None):
    """kalca(t): kalçanın dünyadaki yeri (tırmanma planı); verilirse anahtarlardaki 'kal' ona eklenir ve klibin kalçası kökün (kalça − 1 m) üstünde yazılır.
    Dönen: zamanlar, kalça, dönüşler, eklemler (anahtar uzayında), uzanma açıkları."""
    T, V = anahtar(KEY); x = np.linspace(0, sure, n); H, Q, E, KA = [], [], [], {}
    for t in x:
        k = {a: np.array([egri(T, v[:, j], t) for j in range(v.shape[1])]) for a, v in V.items()}; ko = np.zeros(3)
        if kalca is not None: y = kalca(t); ko = y - [0, 1, 0]; k['kal'] = k['kal'] + y
        q, p, kac = coz(k); Q.append(q); E.append(p); H.append(k['kal'] - ko)
        for a, v in kac.items():
            if v > KA.get(a, (0, 0))[0]: KA[a] = (round(float(v), 3), round(t / sure, 2))
    Q = np.array(Q)
    for i in range(1, n): Q[i] *= np.where((Q[i] * Q[i-1]).sum(1, keepdims=True) < 0, -1, 1)
    return x, np.array(H), Q, np.array(E), KA

# ---- klip dosyaları ----
def oku(dosya, yol=None):
    g = K.Glb(yol or f'{ART}/Klip/{dosya}.glb'); ad = {i: n.get('name') for i, n in enumerate(g.j['nodes'])}; C = {}
    for a in g.j['animations']:
        h, q, t = None, {}, None
        for c in a['channels']:
            s = a['samplers'][c['sampler']]; v = g.al(s['output'])
            if c['target']['path'] == 'translation': h = v; t = g.al(s['input'])[:, 0]
            else: q[ad[c['target']['node']]] = v; tq = g.al(s['input'])[:, 0]
        C[a['name']] = (t if t is not None else tq, h, np.stack([q.get(b, np.tile(np.array(L[i]['q'], float), (len(tq), 1))) for i, b in enumerate(AD)], 1))
    return C
def ornekle(k, x):
    t, h, q = k; return np.stack([np.interp(x, t, h[:, i]) for i in range(3)], 1), np.stack([K.ornek(t, q[:, i], x, True) for i in range(len(L))], 1)
def karistir(a, b, w): # a: (kalça, dönüş) → b, kare kare w
    h = a[0] + (b[0] - a[0]) * w[:, None]; q = np.stack([np.stack([slerp(a[1][i, j], b[1][i, j], w[i]) for j in range(len(L))]) for i in range(len(w))])
    for i in range(1, len(q)): q[i] *= np.where((q[i] * q[i-1]).sum(1, keepdims=True) < 0, -1, 1)
    return h, q
def yaz(dosya, yeni, dongu=()):
    """yeni: {klip adı: (zaman, kalça, dönüş)}; dosyadaki aynı adlı kliplerin verisi değişir, kalanı bayt bayt korunur."""
    f = f'{ART}/Klip/{dosya}.glb'; g = K.Glb(f); J = g.j; ad = {i: n.get('name') for i, n in enumerate(J['nodes'])}; B = bytearray(); acc, bv = [], []
    def ekle(v, tur, ek_=None): b = np.asarray(v, '<f4').tobytes() if not isinstance(v, bytes) else v; bv.append(dict(buffer=0, byteOffset=len(B), byteLength=len(b))); B.extend(b); acc.append(dict(bufferView=len(bv)-1, **tur)); return len(acc)-1
    def eski(i): a = J['accessors'][i]; v = J['bufferViews'][a['bufferView']]; o = v.get('byteOffset', 0); return ekle(g.b[o:o+v['byteLength']], {k: x for k, x in a.items() if k != 'bufferView'})
    for a in [x for x in yeni if x not in {b['name'] for b in J['animations']}]: b = json.loads(json.dumps(J['animations'][0])); b['name'] = a; b['extras'] = {'sc': {}}; J['animations'].append(b) # dosyada olmayan klip sona eklenir
    for a in J['animations']:
        y = yeni.get(a['name'])
        for c in a['channels']:
            s = a['samplers'][c['sampler']]
            if y is None: s['input'], s['output'] = eski(s['input']), eski(s['output']); continue
            t, h, q = y; n = len(t); don = c['target']['path'] == 'rotation'; s['input'] = ekle(t, dict(componentType=5126, count=n, type='SCALAR', min=[0], max=[float(np.float32(t[-1]))])); s['output'] = ekle(q[:, NO[ad[c['target']['node']]]] if don else h, dict(componentType=5126, count=n, type='VEC4' if don else 'VEC3'))
        if y is not None: sc = a.setdefault('extras', {}).setdefault('sc', {}); sc['sure'] = round(float(y[0][-1]), 4); sc['kare'] = round((len(y[0])-1) / float(y[0][-1]), 4); sc.pop('evre', None); sc['kaynak'] = 'ali_hareket'; sc.pop('dongu', None); sc.update({'dongu': True} if a['name'] in dongu or sc.get('hiz') else {}); ol = sc.get('olaylar'); sc.update({'olaylar': [o for o in ol if o[0] <= sc['sure']]} if ol else {})
    J['accessors'], J['bufferViews'], J['buffers'] = acc, bv, [dict(byteLength=len(B))]; j = json.dumps(J, separators=(',', ':'), ensure_ascii=False).encode(); j += b' ' * (-len(j) % 4); B.extend(b'\0' * (-len(B) % 4))
    open(f, 'wb').write(struct.pack('<III', 0x46546C67, 2, 28 + len(j) + len(B)) + struct.pack('<II', len(j), 0x4E4F534A) + j + struct.pack('<II', len(B), 0x004E4942) + bytes(B))
