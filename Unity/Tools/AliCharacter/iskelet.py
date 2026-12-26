# Ali iskeletinde klip aritmetiği: FK, iki kemikli IK, yansıtma/karıştırma, bacak yönü çevirme. Uzay: Y yukarı, yüz +Z, Ali'nin solu +X, birim = model birimi (OLC ile metre).
import json, struct, numpy as np
from scipy.spatial.transform import Rotation as Ro, Slerp
OLC, FPS = 1.8387, 30
def Eul(ek, a, degrees=True): a = np.asarray(a, float); return Ro.from_euler(ek, a.reshape(-1, 1) if len(ek) == 1 and a.ndim else a, degrees=degrees)
class Iskelet:
    def __init__(s, glb):
        b = open(glb, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; s.J = J = json.loads(b[20:20+n]); s.BIN = bytearray(b[28+n:]); N = J['nodes']; s.no = {}
        ust = {c: i for i, x in enumerate(N) for c in x.get('children', [])}; jo = J['skins'][0]['joints']; s.kem = []; s.ust = {}
        def gez(i, u):
            ad = N[i]['name']
            if i in jo: s.kem.append(ad); s.ust[ad] = u; s.no[ad] = i; u = ad
            for c in N[i].get('children', []): gez(c, u)
        kok = [i for i in range(len(N)) if i not in ust]; [gez(i, None) for i in kok]
        s.dq = {k: Ro.from_quat(N[s.no[k]].get('rotation', [0,0,0,1])) for k in s.kem}; s.dp = {k: np.array(N[s.no[k]].get('translation', [0,0,0.])) for k in s.kem}
        M = np.eye(4); i = ust.get(s.no['Hips']); zin = []
        while i is not None: zin.append(i); i = ust.get(i)
        for i in reversed(zin):
            L = np.eye(4); L[:3,:3] = Ro.from_quat(N[i].get('rotation', [0,0,0,1])).as_matrix() @ np.diag(N[i].get('scale', [1,1,1.])); L[:3,3] = N[i].get('translation', [0,0,0.]); M = M @ L
        s.A = M; s.Aq = Ro.from_matrix(M[:3,:3] / np.linalg.norm(M[:3,:3], axis=0)); s.As = np.linalg.norm(M[:3,0])
class Klip:
    """Q: kemik → Rotation (K kare, YEREL), h: Hips yerel konumu (K,3)"""
    def __init__(s, I, Q, h, dongu, v=0.): s.I, s.Q, s.h, s.dongu, s.v = I, Q, np.array(h, float), dongu, v
    @property
    def K(s): return len(s.h)
    @property
    def sure(s): return (s.K if s.dongu else s.K - 1) / FPS
    def kopya(s): return Klip(s.I, dict(s.Q), s.h.copy(), s.dongu, s.v)
    def fk(s):
        I = s.I; W, P = {}, {}
        for k in I.kem:
            u = I.ust[k]; q = s.Q[k]
            if u is None: W[k] = I.Aq * q; P[k] = s.h @ I.A[:3,:3].T + I.A[:3,3]
            else: W[k] = W[u] * q; P[k] = P[u] + W[u].apply(np.tile(I.dp[k], (s.K, 1))) * I.As
        return W, P
    def dunya_koy(s, k, W, w): # k kemiğinin dünya dönüşü w olur (W: güncel dünya dönüşleri)
        u = s.I.ust[k]; s.Q[k] = (W[u].inv() if u else s.I.Aq.inv()) * w; W[k] = w
    def kalca_koy(s, p): s.h = (p - s.I.A[:3,3]) @ np.linalg.inv(s.I.A[:3,:3]).T
def oku(I, veri, ad, dongu, sure=None):
    c = veri[ad]; S = c['s']; K = max(2, round((sure or S) * FPS)) + (0 if dongu else 1); t = np.arange(K) / (K if dongu else K - 1) * S; Q = {}
    for k in I.kem:
        z = c['t'].get(k + '.quaternion')
        if not z: Q[k] = Ro.from_quat(np.tile(I.dq[k].as_quat(), (K, 1))); continue
        T, V = np.array(z[0]), np.array(z[1]).reshape(-1, 4); T, i = np.unique(T, return_index=True); V = V[i]; Q[k] = Slerp(T, Ro.from_quat(V))(np.clip(t, T[0], T[-1])) if len(T) > 1 else Ro.from_quat(np.tile(V[0], (K, 1)))
    z = c['t'].get('Hips.position')
    if z: T, V = np.array(z[0]), np.array(z[1]).reshape(-1, 3); h = np.stack([np.interp(t, T, V[:, e]) for e in range(3)], 1)
    else: h = np.tile(I.dp['Hips'], (K, 1))
    return Klip(I, Q, h, dongu, abs(c['v']) * OLC * S / (K / FPS) if dongu else 0.)
def ara(a, b, w): # iki dönüş dizisi arası, w (K,) 0..1
    d = (a.inv() * b).as_rotvec(); return a * Ro.from_rotvec(d * np.asarray(w)[:, None])
def yum(x): x = np.clip(x, 0, 1); return x * x * (3 - 2 * x)
def evre(kl, t): # döngülü/döngüsüz klibi kare zamanlarında (kesirli) örnekle
    t = np.asarray(t, float); K = kl.K; t = np.mod(t, K) if kl.dongu else np.clip(t, 0, K - 1); i = np.floor(t).astype(int); j = (i + 1) % K if kl.dongu else np.minimum(i + 1, K - 1); f = t - i
    return Klip(kl.I, {k: ara(q[i], q[j], f) for k, q in kl.Q.items()}, kl.h[i] * (1 - f)[:, None] + kl.h[j] * f[:, None], False)
def karis(a, b, w, kem=None): o = a.kopya(); o.Q.update({k: ara(a.Q[k], b.Q[k], w) for k in (kem or a.Q)}); o.h = a.h * (1 - np.asarray(w))[:, None] + b.h * np.asarray(w)[:, None] if kem is None or 'Hips' in kem else a.h; return o
def tekrar(kl, i, K): return evre(kl, np.full(K, float(i)))
def ters(kl): o = kl.kopya(); o.Q = {k: q[::-1] for k, q in kl.Q.items()}; o.h = kl.h[::-1].copy(); return o
GOVDE = ('Spine', 'Chest', 'UpperChest'); UST = lambda I: [k for k in I.kem if k.startswith(('Spine', 'Chest', 'UpperChest', 'Neck', 'Head')) or any(x in k for x in ('Shoulder', 'Arm', 'Hand', 'Index', 'Middle', 'Ring', 'Pinky', 'Thumb', 'Eye'))]
def don(kl, der, eksen='y', geri=1., merkez=None): # kalça ve bacaklar döner, gövde 'geri' oranında yerinde kalır
    o = kl.kopya(); W, P = kl.fk(); r = Eul(eksen, der, degrees=True); W2 = dict(W); hp = P['Hips']; m = hp * [1, 0, 1] if merkez is None else merkez; m = m.mean(0) if merkez is None else m
    o.dunya_koy('Hips', W2, r * W['Hips']); o.kalca_koy(r.apply(hp - m) + m)
    for i, k in enumerate(GOVDE): kal = 1 - geri * (i + 1) / 3; o.dunya_koy(k, W2, Eul(eksen, np.asarray(der) * kal, degrees=True) * W[k])
    return o
def uzuv(kl, y, hedef, uc=None, bacak=True, ip=None): # iki kemikli IK: hedef (K,3) bilek yeri, uc: bilek dünya dönüşü, ip: diz/dirsek yönü (K,3)
    a, b, c = [f'{y}_{x}' for x in (('UpperLeg', 'LowerLeg', 'Foot') if bacak else ('UpperArm', 'LowerArm', 'Hand'))]; W, P = kl.fk(); A, B, C = P[a], P[b], P[c]; wc = W[c] if uc is None else uc
    l1, l2 = np.linalg.norm(B - A, axis=1), np.linalg.norm(C - B, axis=1); d = hedef - A; D = np.linalg.norm(d, axis=1); D2 = np.clip(D, abs(l1 - l2) + 1e-4, (l1 + l2) * .999); n = d / np.maximum(D, 1e-6)[:, None]
    p = (B - A) if ip is None else np.broadcast_to(np.asarray(ip, float), d.shape); p = p - (p * n).sum(1)[:, None] * n; p /= np.maximum(np.linalg.norm(p, axis=1), 1e-6)[:, None]
    ca = np.clip((l1**2 + D2**2 - l2**2) / (2 * l1 * D2), -1, 1); B2 = A + n * (l1 * ca)[:, None] + p * (l1 * np.sqrt(1 - ca**2))[:, None]; C2 = A + n * D2[:, None]; o = kl.kopya(); W2 = dict(W)
    def cevir(u, v): u = u / np.linalg.norm(u, axis=1)[:, None]; v = v / np.linalg.norm(v, axis=1)[:, None]; x = np.cross(u, v); s = np.linalg.norm(x, axis=1); return Ro.from_rotvec(x / np.maximum(s, 1e-9)[:, None] * np.arctan2(s, (u * v).sum(1))[:, None])
    r = cevir(B - A, B2 - A); o.dunya_koy(a, W2, r * W[a]); W2[b] = W2[a] * o.Q[b]; cy = B2 + W2[b].apply(W[b].inv().apply(C - B)); r = cevir(cy - B2, C2 - B2); o.dunya_koy(b, W2, r * W2[b]); o.dunya_koy(c, W2, wc); return o
