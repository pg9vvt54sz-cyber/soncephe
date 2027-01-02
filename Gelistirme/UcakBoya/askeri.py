"""Askerî nakliye uçağının boyası (158, Çanakkale): web/img/ucak/askeri.webp
Modelin her dokusal noktasının gövdedeki yeri bulunur, kamuflaj ve kokartlar 3B yere göre sürülür (dikiş yerlerinde kaymaz). Gölge ve sac ayrıntısı modelin kendi dokusundan gelir.
  python3 Gelistirme/UcakBoya/askeri.py [onizleme.png]"""
import io, json, struct, sys, os
import numpy as np
from PIL import Image, ImageFilter
KOK = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
b = open(os.path.join(KOK, 'Gelistirme/WebOyun/m/NakliyeUcagi.glb'), 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; j = json.loads(b[20:20 + n]); bn = b[28 + n:]
def al(i, t, k):
    a = j['accessors'][i]; v = j['bufferViews'][a['bufferView']]; o = v.get('byteOffset', 0) + a.get('byteOffset', 0); return np.frombuffer(bn, t, a['count'] * k, o).reshape(-1, k) if k > 1 else np.frombuffer(bn, t, a['count'], o)
p = j['meshes'][0]['primitives'][0]; P = al(p['attributes']['POSITION'], '<f4', 3) / 100; N = al(p['attributes']['NORMAL'], '<f4', 3); T = al(p['attributes']['TEXCOORD_0'], '<f4', 2); I = al(p['indices'], '<u2', 1).reshape(-1, 3).astype(int)
P = np.stack([P[:, 0], -P[:, 2], P[:, 1]], 1); N = np.stack([N[:, 0], -N[:, 2], N[:, 1]], 1)  # x kanat, y yukarı, z boy
v = j['bufferViews'][j['images'][0]['bufferView']]; o = v.get('byteOffset', 0); L = [Image.open(io.BytesIO(bn[j['bufferViews'][i['bufferView']].get('byteOffset', 0):][:j['bufferViews'][i['bufferView']]['byteLength']])).convert('RGB') for i in j['images']]
BT = j['textures'][j['materials'][0]['pbrMetallicRoughness']['baseColorTexture']['index']]['source']; W = 1024; taban = np.asarray(L[BT].resize((W, W), Image.LANCZOS), float) / 255
def ser(XY, D, E, W, H, pay=0.0, z=None):
    """üçgenleri (XY: köşe başına 2B yer) tarar; D: köşe verisi"""
    c = np.zeros((H, W, D.shape[1])); dolu = np.zeros((H, W), bool); Z = np.full((H, W), -1e9)
    for t in E:
        a, b_, d = XY[t]; x0, y0 = np.floor(np.minimum(np.minimum(a, b_), d) - 1).astype(int); x1, y1 = np.ceil(np.maximum(np.maximum(a, b_), d) + 1).astype(int); x0 = max(x0, 0); y0 = max(y0, 0); x1 = min(x1, W - 1); y1 = min(y1, H - 1)
        if x1 < x0 or y1 < y0: continue
        k = (b_[0] - a[0]) * (d[1] - a[1]) - (d[0] - a[0]) * (b_[1] - a[1])
        if abs(k) < 1e-9: continue
        X, Y = np.meshgrid(np.arange(x0, x1 + 1) + .5, np.arange(y0, y1 + 1) + .5); u = ((X - a[0]) * (d[1] - a[1]) - (d[0] - a[0]) * (Y - a[1])) / k; w = ((b_[0] - a[0]) * (Y - a[1]) - (X - a[0]) * (b_[1] - a[1])) / k; m = (u >= -pay) & (w >= -pay) & (u + w <= 1 + pay)
        if not m.any(): continue
        q = D[t[0]] * (1 - u - w)[..., None] + D[t[1]] * u[..., None] + D[t[2]] * w[..., None]; s = (slice(y0, y1 + 1), slice(x0, x1 + 1))
        if z is not None: zz = z[t[0]] * (1 - u - w) + z[t[1]] * u + z[t[2]] * w; m &= zz > Z[s]; Z[s] = np.where(m, zz, Z[s])
        c[s] = np.where(m[..., None], q, c[s]); dolu[s] |= m
    return c, dolu
c, dolu = ser(T * W, np.hstack([P, N]), I, W, W, .06); Y = c[..., :3]; M = c[..., 3:]; M /= np.maximum(1e-6, np.linalg.norm(M, axis=2, keepdims=True))
# ---- 3B gürültü (üç eksende dalga toplamı: dikişsiz)
R = np.random.RandomState(1915)
def gur(Y, f, n=14):
    s = 0
    for _ in range(n): d = R.normal(size=3); d /= np.linalg.norm(d); s = s + np.sin((Y @ d) * f * R.uniform(.6, 1.5) + R.uniform(0, 6.283))
    return s / np.sqrt(n / 2)
r = lambda h: (np.array([h >> 16, h >> 8 & 255, h & 255]) / 255)
kar = lambda a, b_, t: np.clip((t - a) / (b_ - a), 0, 1)[..., None]
x, y, z = Y[..., 0], Y[..., 1], Y[..., 2]; renk = np.broadcast_to(r(0x5c6140), Y.shape).copy()
g1 = gur(Y, .95); g2 = gur(Y, .8); renk = renk * (1 - kar(.35, .45, g1)) + r(0x3c4630) * kar(.35, .45, g1); k2 = kar(.75, .85, g2); renk = renk * (1 - k2) + r(0x5d4c35) * k2
alt = kar(-.25, -.5, M[..., 1]); renk = renk * (1 - alt) + r(0x8a9494) * alt  # alt yüz: açık gri
def kokart(a, b_, R0, m):  # Türk Hava Kuvvetleri kokardı: kırmızı, beyaz, kırmızı
    global renk; d = np.hypot(a, b_)
    for q, h in ((1, 0xb3202a), (.68, 0xe8e6df), (.36, 0xb3202a)): k = ((d < R0 * q) & m)[..., None]; renk = np.where(k, r(h), renk)
UST, SOL = M[..., 1] > .45, np.abs(M[..., 0]) > .5
AYAR = json.loads(os.environ.get('AYAR', 'null')) or {'kz': 1.65, 'kx': 12.0, 'kr': 1.3}
for s in (-1, 1): kokart(x - s * AYAR['kx'], z - AYAR['kz'], AYAR['kr'], np.abs(M[..., 1]) > .45)
kokart(z + 6.4, y - 5.75, .9, SOL & (np.abs(x) < 3))  # gövdenin arkası, iki yan
# kuyrukta Türk bayrağı (iki yanda da ay direk tarafında, yani öne dönük)
fz, fy = z + 12.35, y - 10.3; m = SOL & (np.abs(x) < 1.2) & (np.abs(fz) < .95) & (np.abs(fy) < .63); renk = np.where(m[..., None], r(0xc4202b), renk)
u_ = -fz + 0; ay_ = (np.hypot(u_ + .32, fy) < .33) & (np.hypot(u_ + .235, fy) > .265); an = np.arctan2(fy, u_ - .16); ry = np.hypot(u_ - .16, fy); yil = ry < .17 * np.cos(np.pi / 5 * 1.0) * .62 / np.maximum(.3, np.cos(((an + np.pi) % (2 * np.pi / 5)) - np.pi / 5)) ** 2.4; renk = np.where((m & (ay_ | yil))[..., None], r(0xf2f0ea), renk)
# ---- ışık ve sac ayrıntısı
isik = taban @ np.array([.3, .59, .11]); im = Image.fromarray((isik * 255).astype('uint8')); yum = np.asarray(im.filter(ImageFilter.GaussianBlur(24)), float) / 255; ay = np.clip(isik / np.maximum(yum, .08), .55, 1.5); gen = np.clip(.62 + .55 * yum / max(.05, np.median(yum[dolu])), .6, 1.25)
son = np.clip(renk * (ay ** .9 * np.minimum(gen, 1.12) * (1 + .05 * gur(Y, 5)))[..., None], 0, 1); son = np.where(dolu[..., None], son, r(0x55593c))
# ayrı parçaların kenarına renk taşır (uzaktan dikiş görünmesin)
G = Image.fromarray((son * 255).astype('uint8')); D = Image.fromarray((dolu * 255).astype('uint8'))
for _ in range(6): G2 = G.filter(ImageFilter.BoxBlur(1)); G = Image.composite(G, G2, D)
G.save(os.path.join(KOK, 'web/img/ucak/askeri.webp'), quality=86, method=6); print('boy', os.path.getsize(os.path.join(KOK, 'web/img/ucak/askeri.webp')), 'yer', P.min(0), P.max(0))
if len(sys.argv) > 1:
    A = np.asarray(G, float) / 255; ts = np.clip((T * W).astype(int), 0, W - 1); R_ = Image.new('RGB', (1500, 1500))
    for k, (ex, ey, ez, sz) in enumerate([((1, 0, 0), (0, 0, -1), (0, 1, 0), 1), ((1, 0, 0), (0, 0, 1), (0, -1, 0), 1), ((0, 0, 1), (0, 1, 0), (-1, 0, 0), 1), ((1, 0, 0), (0, 1, 0), (0, 0, 1), 1)]):
        e = np.array([ex, ey, ez], float); q = P @ e.T; XY = np.stack([375 + q[:, 0] * 19, 375 - (q[:, 1] - (6.5 if k > 1 else 0)) * 19], 1); u, d = ser(XY, np.hstack([T, N @ e.T]), I, 750, 750, 0, q[:, 2]); t = np.clip((u[..., :2] * W).astype(int), 0, W - 1); cc = A[t[..., 1], t[..., 0]] * (.45 + .6 * np.clip(u[..., 4:5] * .7 + u[..., 3:4] * .5, 0, 1)); cc[~d] = .55; R_.paste(Image.fromarray((np.clip(cc, 0, 1) * 255).astype('uint8')), (k % 2 * 750, k // 2 * 750))
    R_.save(sys.argv[1])
