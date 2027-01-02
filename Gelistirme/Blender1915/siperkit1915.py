"""Siper takımı (SiperKit.glb) 1915: kalas duvar, köşe kazığı, kum torbası, tahta yol, dikenli tel çit ve kit atlası. Öteki parçalar eski dosyadan gelir, aynı atlası kullanır.
python siperkit1915.py <eski atlas klasörü: k.png n.png> <Poly Haven klasörü> <çıktı klasörü>  →  parca.json (ağlar), kit_d.png, kit_n.png (2048²). Sonra: node siperkit_yaz.mjs
Atlas şeritleri (siperciz52.js SER): t0..t4 kalas, k0 k1 kalın kalas, log kazık, pas, cuval; altındaki küçük kutular eskisiyle aynı yerdedir."""
import sys, json, math, random, numpy as np
from PIL import Image, ImageFilter
from math import pi, sin, cos
ESKI, PH, OUT = sys.argv[1:4]; N = 2048; SER = {}; y = 0
for a, h in [('t0', 152), ('t1', 152), ('t2', 152), ('t3', 152), ('t4', 152), ('k0', 184), ('k1', 184), ('log', 208), ('pas', 136), ('cuval', 384)]: SER[a] = (y, h); y += h
# ------------------------------------------------------------------ atlas
rng = np.random.default_rng(11); ac = lambda f, n=2048: np.asarray(Image.open(f'{PH}/{f}.jpg').convert('RGB').resize((n, n), Image.LANCZOS), np.float32)
D = np.asarray(Image.open(f'{ESKI}/k.png').convert('RGB').resize((N, N), Image.LANCZOS), np.float32).copy(); B = np.asarray(Image.open(f'{ESKI}/n.png').convert('RGB').resize((N, N), Image.LANCZOS), np.float32).copy()
ham = {k: (ac(k + '_diff'), ac(k + '_nor_gl')) for k in ('rough_wood', 'old_planks_02')}; cu = tuple(np.tile(ac(a, 400), (3, 3, 1)) for a in ('hessian_230_diff', 'hessian_230_nor_gl'))
def gurultu(h, w, c, t): r = np.random.default_rng(t); g = r.random((max(2, h // c + 2), w // c)).astype(np.float32); g = np.hstack([g, g[:, :1]]); return np.asarray(Image.fromarray((g * 255).astype(np.uint8)).resize((w + c, h + c), Image.BICUBIC), np.float32)[:h, :w] / 255
def dosen(a, p=160): b = a.copy(); t = np.linspace(0, 1, p)[None, :, None]; t = t * t * (3 - 2 * t); b[:, :p] = a[:, -p:] * (1 - t) + a[:, :p] * t; return b # soldan sağa ek yeri
# kalaslar: eski atlasın çatlak çizimi + gerçek ahşabın damarı; koyu gri-kahve, kenarı kirli, çivili
ton = {'t0': (112, 94, 74), 't1': (98, 80, 62), 't2': (120, 104, 84), 't3': (90, 76, 61), 't4': (106, 86, 64), 'k0': (98, 82, 64), 'k1': (86, 70, 54), 'log': (104, 88, 70)}
for q, (a, hed) in enumerate(ton.items()):
    y0, h = SER[a]; d, n = (np.transpose(m, (1, 0, 2)) for m in ham['rough_wood']); n = np.stack([n[..., 1], n[..., 0], n[..., 2]], -1); o = (q * 241) % (2048 - h * 2); yat = d.shape[0]
    kes = lambda m: dosen(np.asarray(Image.fromarray(m[o:o + int(h * 1.5), :].astype(np.uint8)).resize((N, h), Image.LANCZOS), np.float32))
    dm, nm = kes(d), kes(n); l = dm @ np.array([.3, .55, .15], np.float32); l = (l - l.mean()) / (l.std() + 1e-3); es = D[y0:y0 + h] @ np.array([.3, .55, .15], np.float32); es = es / max(1, np.median(es)); cat = np.clip(es, .18, 1.25) ** .8
    lek = gurultu(h, N, 90, q + 1) * .5 + gurultu(h, N, 260, q + 9) * .5; L = (1 + l * .19) * (.55 + .55 * cat) * (.74 + .52 * lek); v = np.arange(h) / (h - 1); ken = 1 - .5 * (np.exp(-v * 20) + np.exp(-(1 - v) * 16)); gri = gurultu(h, N, 180, q + 40)[..., None]
    c = np.array(hed, np.float32) * (1 - gri * .35) + np.array((118, 112, 102), np.float32) * gri * .35; img = c * (L * ken[:, None])[..., None]
    for cv in range(2, 2048, 512):
        for yy in (.28, .72): X, Y = np.meshgrid(np.arange(N), np.arange(h)); r = np.hypot((X - cv - 20 + 1024) % 2048 - 1024, Y - yy * h); img *= (1 - .78 * np.clip(5.5 - r, 0, 1))[..., None]; img = img * (1 - .25 * np.exp(-((X - cv - 20 + 1024) % 2048 - 1024) ** 2 / 90 - np.maximum(0, Y - yy * h) / 26) * (Y > yy * h))[..., None] # çivi ve pas akıntısı
    D[y0:y0 + h] = np.clip(img, 0, 255); b = nm.copy(); eg = np.zeros((h, N, 2), np.float32); gy, gx = np.gradient(cat * 26); eg[..., 0] = -gx * 5; eg[..., 1] = gy * 5; b[..., :2] = np.clip(128 + (nm[..., :2] - 128) * 1.1 + eg, 0, 255); ek = np.zeros(h, np.float32); ek[:7] = 60 * np.linspace(1, 0, 7); ek[-7:] = -60 * np.linspace(0, 1, 7); b[..., 1] = np.clip(b[..., 1] + ek[:, None], 0, 255); b[..., 2] = 235; B[y0:y0 + h] = b
# çuval: dört torba yüzü (512 px); dokuma, kırışık, iki uçta büzgü ve dikiş, altı ıslak ve çamurlu
y0, h = SER['cuval']
for q in range(4):
    w = 512; d = cu[0][q * 90:q * 90 + h, 40 * q:40 * q + w]; n = cu[1][q * 90:q * 90 + h, 40 * q:40 * q + w]; l = d @ np.array([.3, .55, .15], np.float32); l = (l - l.mean()) / (l.std() + 1e-3); X, Y = np.meshgrid((np.arange(w) + .5) / w, (np.arange(h) + .5) / h); uc = np.minimum(X, 1 - X)
    kir = gurultu(h, w, 64, 70 + q) * .55 + gurultu(h, w, 26, 80 + q) * .3 + gurultu(h, w, 12, 95 + q) * .15; buz = np.sin(Y * 2 * pi * 9 + 5 * gurultu(h, w, 128, 90 + q)) * np.exp(-uc * 15); kat = np.sin((X * 3.1 + Y * 1.7 + gurultu(h, w, 128, 60 + q) * 2.6) * 2 * pi) * .5 + .5; yuk = kir * 1.1 + buz * .32 + kat ** 3 * .30
    gol = np.clip(.88 + .42 * (yuk - .75), .62, 1.14); dik = np.exp(-((uc - .028) / .006) ** 2); leke = gurultu(h, w, 170, 50 + q); cam = np.clip(Y * 1.25 - .55 + (leke - .5) * .9, 0, 1) * .62
    c = np.array([(158, 138, 104), (146, 126, 94), (166, 148, 116), (140, 124, 98)][q], np.float32) * ((1 + l * .10) * gol * (1 - .55 * dik * (np.sin(Y * h / 3.1) > 0)) * (1 - .55 * np.exp(-uc * 60)))[..., None]; c = c * (1 - cam[..., None]) + np.array((84, 60, 42), np.float32) * (gol * (1 + l * .1))[..., None] * cam[..., None]
    D[y0:y0 + h, q * w:q * w + w] = np.clip(c, 0, 255); gy, gx = np.gradient(yuk * 30); b = np.zeros((h, w, 3), np.float32); b[..., 0] = np.clip(128 + (n[..., 0] - 128) * .7 - gx * 42, 0, 255); b[..., 1] = np.clip(128 + (n[..., 1] - 128) * .7 + gy * 42, 0, 255); b[..., 2] = 225; B[y0:y0 + h, q * w:q * w + w] = b
Image.fromarray(D.astype(np.uint8)).save(f'{OUT}/kit_d.png'); Image.fromarray(B.astype(np.uint8)).save(f'{OUT}/kit_n.png')
# ------------------------------------------------------------------ ağ yazıcı. Birim m, y yukarı; v görüntüde aşağı (glTF)
class Ag:
    def __init__(s, t): s.P, s.N, s.U, s.C, s.I = [], [], [], [], []; s.r = random.Random(t)
    def uc(s, P, N, U, C, I): b = len(s.P); s.P += [list(map(float, p)) for p in P]; s.N += [list(map(float, n)) for n in N]; s.U += [list(map(float, u)) for u in U]; s.C += [float(c) for c in C]; s.I += [b + i for i in I]
    def yuz(s, Q, n, U, C): s.uc(Q, [n] * 4, U, C if hasattr(C, '__len__') else [C] * 4, [0, 1, 2, 0, 2, 3])
def v01(ad, p=3): y0, h = SER[ad]; return (y0 + p) / N, (y0 + h - p) / N
def kutu(g, a, b, serit, u0, ton, yon='x', yuz='önüstaltuç', eg=(0, 0), pah=.0):
    """a..b kutusu; damar yon boyunca. eg: uçların y ve z kayması (eğri çakılmış tahta)"""
    (x0, y0, z0), (x1, y1, z1) = a, b; va, vb = v01(serit); K = .62
    def q(x, y_, z): t = ((x - x0) / (x1 - x0) if yon == 'x' else (z - z0) / (z1 - z0)) - .5; return (x, y_ + eg[0] * t, z + (eg[1] * t if yon == 'x' else 0))
    uz = (x1 - x0) if yon == 'x' else (z1 - z0); U = lambda t, v: (u0 + t * uz * K, va + (vb - va) * v); so = .42
    if yon == 'x':
        if 'ön' in yuz: g.yuz([q(x0, y0, z1), q(x1, y0, z1), q(x1, y1, z1), q(x0, y1, z1)], (0, 0, 1), [U(0, 1), U(1, 1), U(1, 0), U(0, 0)], [ton * .82, ton * .82, ton, ton])
        if 'üst' in yuz: g.yuz([q(x0, y1, z1), q(x1, y1, z1), q(x1, y1, z0), q(x0, y1, z0)], (0, 1, 0), [U(0, .25), U(1, .25), U(1, 0), U(0, 0)], ton * .95)
        if 'alt' in yuz: g.yuz([q(x0, y0, z0), q(x1, y0, z0), q(x1, y0, z1), q(x0, y0, z1)], (0, -1, 0), [U(0, .9), U(1, .9), U(1, 1), U(0, 1)], ton * so)
        if 'uç' in yuz:
            for x, n in ((x0, -1), (x1, 1)): L = [q(x, y0, z0), q(x, y0, z1), q(x, y1, z1), q(x, y1, z0)]; L = L if n < 0 else L[::-1]; uv = [(u0, vb), (u0 + .02, vb), (u0 + .02, va), (u0, va)]; g.yuz(L, (n, 0, 0), uv if n < 0 else uv[::-1], ton * .6)
    else:
        if 'üst' in yuz: g.yuz([q(x0, y1, z1), q(x1, y1, z1), q(x1, y1, z0), q(x0, y1, z0)], (0, 1, 0), [U(0, 0), U(0, 1), U(1, 1), U(1, 0)], ton)
        if 'yan' in yuz:
            for x, n in ((x0, -1), (x1, 1)): L = [q(x, y0, z0), q(x, y0, z1), q(x, y1, z1), q(x, y1, z0)]; uv = [U(0, .3), U(1, .3), U(1, 0), U(0, 0)]; g.yuz(L if n < 0 else L[::-1], (n, 0, 0), uv if n < 0 else uv[::-1], ton * .5)
def kazik(g, a, b, r, n, ton, sivri=0, u0=0, kabuk='log', tepe=True):
    """yontulmuş yuvarlak kazık a→b; tepesi kesik ve açık renkli odun"""
    a, b = np.array(a, float), np.array(b, float); d = b - a; L = np.linalg.norm(d); d /= L; x = np.cross(d, (0, 0, 1.)); x = x / np.linalg.norm(x) if np.linalg.norm(x) > .1 else np.array((1., 0, 0)); z = np.cross(x, d); va, vb = v01(kabuk); P, M, U, C, I = [], [], [], [], []; hal = (0, .45, 1) if n > 5 else (0, 1); fz = g.r.random() * 6
    for k, t in enumerate(hal):
        for i in range(n + 1): w = i / n * 2 * pi + fz; rr = r * (1 + .10 * sin(w * 2 + 1.3) + .06 * sin(w * 3 + t * 5)) * (1.06 - .14 * t); o = x * cos(w) + z * sin(w); P.append(a + d * L * t + o * rr); M.append(o); U.append((u0 + t * L * .62, va + (vb - va) * (i / n))); C.append(ton * (.5 + .5 * min(1, t * 2.2 + .15)))
    for k in range(len(hal) - 1):
        for i in range(n): q = k * (n + 1) + i; I += [q, q + n + 1, q + 1, q + 1, q + n + 1, q + n + 2]
    Q = np.array(P); i0, i1, i2 = I[:3]; I = I if np.dot(np.cross(Q[i1] - Q[i0], Q[i2] - Q[i0]), M[i0]) > 0 else [I[j + k] for j in range(0, len(I), 3) for k in (0, 2, 1)]; g.uc(P, M, U, C, I)
    if tepe: k = len(hal) - 1; h = P[k * (n + 1):k * (n + 1) + n]; c = sum(h) / n + d * r * .25; uv = lambda p: (.055 + np.dot(p - c, x) / r * .022, (1856 + 62 + np.dot(p - c, z) / r * 40) / N); J = [[0, i + 1, (i + 1) % n + 1] for i in range(n)]; T = [c] + h; s = np.dot(np.cross(T[1] - T[0], T[2] - T[0]), d); g.uc(T, [d] * len(T), [uv(p) for p in T], [ton * 1.1] * len(T), sum([j if s > 0 else j[::-1] for j in J], []))
def torba(g, c, L, gen, yuk, yaw, ton, nu, nv, no, bas=.0, patlak=0):
    """dolgun, ortası çökük, iki ucu büzgülü çuval; kapalı ağ (kenar köşeleri aynı yerde)"""
    t = g.r.random() * 40; P, U, I, C = [], [], [], []; y0, h = SER['cuval']; va, vb = (y0 + 4) / N, (y0 + h - 4) / N; u0 = no * .25 + .006; uw = .238; cs, sn = cos(yaw), sin(yaw)
    for i in range(nu + 1):
        a = -1 + 2 * i / nu; a = math.copysign(abs(a) ** .82, a); k = max(.10, (1 - abs(a) ** 3.6) ** .42) if abs(a) < 1 else .10; ek = 1 + .05 * sin(a * 4 + t)
        for j in range(nv + 1):
            w = j / nv * 2 * pi; cy, sz = cos(w), sin(w); yy = math.copysign(abs(cy) ** .72, cy); zz = math.copysign(abs(sz) ** .78, sz); buk = .05 * sin(a * 5 + w * 2 + t) * (1 - a * a); Y = yy * yuk / 2 * k * ek; Y = Y + yuk / 2 - bas * yuk * (1 - a * a) * (1 if yy > 0 else .0) * .5; Z = zz * gen / 2 * (.20 + .80 * k) * (1 + buk); X = a * L / 2 * (1 - .05 * abs(yy))
            if yy < -.2: Y = max(Y, .012 * yuk)
            f = (j % nv) / nv * 2; v = f if f <= 1 else 2 - f; P.append((c[0] + X * cs + Z * sn, c[1] + Y + .5 * yuk * .12 * sin(a * 3 + t) * (1 - a * a), c[2] - X * sn + Z * cs)); U.append((u0 + uw * i / nu, va + (vb - va) * v)); C.append(ton * (.46 + .54 * min(1, max(0, yy * .62 + .62))))
    for i in range(nu):
        for j in range(nv): q = i * (nv + 1) + j; I += [q, q + 1, q + nv + 2, q, q + nv + 2, q + nv + 1]
    for i, ters in ((0, 1), (nu, 0)): b = i * (nv + 1); J = [[b, b + j, b + j + 1] for j in range(1, nv - 1)]; I += sum([j[::-1] if ters else j for j in J], [])
    Q = np.array(P); T = np.array(I).reshape(-1, 3); n = np.cross(Q[T[:, 1]] - Q[T[:, 0]], Q[T[:, 2]] - Q[T[:, 0]]); m = Q.mean(0)
    if np.einsum('ij,ij->', n, Q[T].mean(1) - m) < 0: T = T[:, ::-1]; n = -n
    an = {}; kk = [tuple(np.round(p * 5000).astype(int)) for p in Q]; [an.setdefault(kk[T[q, e]], np.zeros(3)).__iadd__(n[q]) for q in range(len(T)) for e in range(3)]; M = [an[k] / (np.linalg.norm(an[k]) + 1e-12) if k in an else (0, 1, 0) for k in kk]; g.uc(Q, M, U, C, T.reshape(-1).tolist())
def tel(g, pts, ton=.9):
    """ince tel: uv.x = ±1 kenar, normal = doğrultu (gölgelendirici ekranda kalınlaştırır)"""
    P, M, U, C, I = [], [], [], [], []; L = [np.array(p, float) for p in pts]
    for i, p in enumerate(L):
        d = L[min(len(L) - 1, i + 1)] - L[max(0, i - 1)]; d /= np.linalg.norm(d) + 1e-9
        for e in (-1, 1): P.append(p); M.append(d); U.append((e, 0)); C.append(ton)
        if i: q = i * 2 - 2; I += [q, q + 1, q + 3, q, q + 3, q + 2, q, q + 3, q + 1, q, q + 2, q + 3]
    g.uc(P, M, U, C, I)
CIK = {}
def yaz(ad, d, tur, g): CIK[f'{ad}_LOD{d}|{tur}'] = dict(P=np.round(np.array(g.P), 4).reshape(-1).tolist(), N=np.round(np.array(g.N), 3).reshape(-1).tolist(), U=np.round(np.array(g.U), 5).reshape(-1).tolist(), C=np.round(np.array(g.C), 3).tolist(), I=g.I); return len(g.I) // 3
S5 = ['t0', 't1', 't2', 't3', 't4']
# ------------------------------------------------------------------ kalas duvar: 2 m (x −1..1), iç yüz +z; üstten .05 taşan 7–8 kalas, önde iki yuvarlak kazık, ardında koyu toprak
for ad, th in (('SiperDuvar_Tahta', 3), ('SiperDuvar_Tahta2', 8)):
    R = random.Random(th); ney = []; yk = -.05
    while yk < 1.68: h = R.uniform(.20, .27); ney.append([yk, min(yk + h, 1.72), R.choice(S5), R.random(), R.uniform(.80, 1.12), R.uniform(-.014, .014), R.uniform(0, .022), R.random() < .25, R.uniform(-.45, .45)]); yk += h + R.uniform(.006, .016)
    KZ = [(-.52 + R.uniform(-.06, .06), R.uniform(-.05, .05), R.uniform(.10, .22)), (.50 + R.uniform(-.06, .06), R.uniform(-.05, .05), R.uniform(.06, .26))]
    for d in range(3):
        g = Ag(th + d); g.r = random.Random(th * 10)
        g.yuz([(-1, -.05, -.075), (1, -.05, -.075), (1, 1.7, -.075), (-1, 1.7, -.075)], (0, 0, 1), [(0, v01('k1')[1]), (1, v01('k1')[1]), (1, v01('k1')[0]), (0, v01('k1')[0])], .10) # aralıkların ardı
        for a, b, s, u, t, e, z, ek, xe in ney:
            kw = dict(eg=(e, 0)); yz = ('önüst' if d == 2 else 'önüstalt' if d == 1 else 'önüstaltuç')
            if ek and d < 2: kutu(g, (-1.0, a, -.06), (xe - .006, b, .0 + z), s, u, t, yuz=yz, **kw); kutu(g, (xe + .006, a + .008, -.06), (1.0, b - .004, .006 + z * .4), S5[(S5.index(s) + 2) % 5], u + .4, t * .9, yuz=yz, **kw)
            else: kutu(g, (-1.0, a, -.06), (1.0, b, .0 + z), s, u, t, yuz=yz, **kw)
        for x, e, ty in KZ: kazik(g, (x, -.12, .105), (x + e, 1.70 + ty, .055), .062, (9, 6, 4)[d], .98, u0=x, tepe=d < 2)
        if d == 0: kutu(g, (-1, 1.40, .015), (1, 1.47, .035), 't3', .3, .7, yuz='önüstalt')
        print(ad, d, yaz(ad, d, 'kit', g))
# köşe kazığı
for d in range(3): g = Ag(5); kazik(g, (0, -.1, .02), (.02, 1.86, 0), .085, (10, 6, 4)[d], 1.0, tepe=d < 2); print('SiperKose', d, yaz('SiperKose', d, 'kit', g))
# ------------------------------------------------------------------ kum torbası sırası: 2 m; altta 3 + üstte 2–3 çuval; uçlardaki çuvallar komşu parçayla iç içe geçer
for ad, th in (('KumTorba_A', 2), ('KumTorba_B', 6), ('KumTorba_C', 13)):
    R = random.Random(th); alt = [(-1 + (i + .5) * 2 / 3 + R.uniform(-.03, .03), R.uniform(-.005, .01), -.17 + R.uniform(-.04, .04), .70 + R.uniform(-.03, .05), .42, .205, R.uniform(-.10, .10), R.uniform(.86, 1.12), R.randrange(4)) for i in range(3)]; ust = [(-1 + i * 2 / 3 + (0 if ad != 'KumTorba_B' else .33) + R.uniform(-.05, .05), .155 + R.uniform(-.008, .008), -.20 + R.uniform(-.05, .05), .66 + R.uniform(-.03, .05), .38, .19, R.uniform(-.18, .18), R.uniform(.94, 1.18), R.randrange(4)) for i in range(3 if ad != 'KumTorba_C' else 2)]
    for d in range(3):
        g = Ag(th); [torba(g, q[:3], q[3], q[4], q[5], q[6], q[7], *((9, 10), (6, 7), (3, 4))[d], q[8], bas=.16) for q in alt + ust]; print(ad, d, yaz(ad, d, 'kit', g))
# ------------------------------------------------------------------ tahta yol: z boyunca 2 m, enine çakılmış 9 kalas + iki kiriş
R = random.Random(21); YT = []; z = -1
while z < .97: w = R.uniform(.17, .235); YT.append((z, min(1, z + w), R.uniform(-.03, .035), R.uniform(-.035, .03), R.uniform(-.006, .008), R.choice(S5), R.random(), R.uniform(.8, 1.15), R.uniform(-.012, .012))); z += w + R.uniform(.010, .024)
for d in range(3):
    g = Ag(4)
    for x in (-.27, .27): kutu(g, (x - .05, 0, -1), (x + .05, .05, 1), 'k1', x, .55, yon='z', yuz='üst' if d else 'üstyan')
    for z0, z1, a, b, y_, s, u, t, e in YT: kutu(g, (-.42 + a, .048 + y_, z0), (.42 + b, .082 + y_, z1), s, u, t, yuz=('önüstaltuç', 'önüst', 'üst')[d], eg=(e, 0))
    print('TahtaYol', d, yaz('TahtaYol', d, 'kit', g))
# ------------------------------------------------------------------ dikenli tel çit: 4 m (x −2..2), iki kalın eğri kazık, 4 sıra sarkan tel + çapraz, dikenler
for ad, th, yuk in (('TelCit_A', 31, 1.34), ('TelCit_B', 47, 1.18)):
    R = random.Random(th); K = [(-2 + .02, R.uniform(-.10, .10), R.uniform(-.06, .06), yuk + R.uniform(-.04, .1), R.uniform(.055, .07)), (0 + R.uniform(-.12, .12), R.uniform(-.2, .2), R.uniform(-.14, .14), yuk + R.uniform(-.15, .12), R.uniform(.05, .068))]; E = [(k[0], k[1], k[2], k[3]) for k in K] + [(2.02, K[0][1], K[0][2], K[0][3])]; nok = lambda i, h: np.array((E[i][0] + E[i][1] * h / E[i][3], h, E[i][2] * h / E[i][3] + .05)); SR = [.28, .55, .84, 1.08]; sar = [[R.uniform(.02, .10) for _ in SR] for _ in range(2)]
    for d in range(3):
        g = Ag(th); [kazik(g, (x, -.25, 0), (x + e, h, z), r, (9, 6, 4)[d], .95, u0=x * .3, tepe=d < 2) for x, e, z, h, r in K]; t = yaz(ad, d, 'kit', g); g = Ag(th); n = (8, 5, 3)[d]
        for i in range(2):
            for q, h in enumerate(SR if d < 2 else SR[::2] + SR[-1:]):
                a, b = nok(i, h), nok(i + 1, h); f = lambda s, a=a, b=b, q=q, i=i: a + (b - a) * s - np.array((0, 4 * sar[i][q] * s * (1 - s), 0)); tel(g, [f(s / n) for s in range(n + 1)])
                if d == 0:
                    for s in np.arange(.06, .99, .115): c = f(s + R.uniform(-.02, .02)); w = R.random() * 6; [tel(g, [c + np.array((sin(w + o) * .012, cos(w + o) * .030, sin(w * 2 + o) * .030)) * m for m in (-1, 1)], .8) for o in (0, 1.5)]
            if d < 2: a, b = nok(i, SR[0]), nok(i + 1, SR[3]); c, e = nok(i, SR[3]), nok(i + 1, SR[0]); tel(g, [a + (b - a) * s / 3 - np.array((0, .05 * sin(pi * s / 3), 0)) for s in range(4)]); tel(g, [c + (e - c) * s / 3 - np.array((0, .05 * sin(pi * s / 3), 0)) for s in range(4)])
        print(ad, d, t, yaz(ad, d, 'teluzak', g))
json.dump(CIK, open(f'{OUT}/parca.json', 'w'))
