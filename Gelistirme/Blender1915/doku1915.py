"""Çanakkale 1915 doku katmanları. Kaynak: Poly Haven (CC0) + kodla çizilen ayrıntı atlası.
Çıktı: dXX.jpg (renk), nXX.jpg (normal xy + b: pürüz). Kullanım: python doku1915.py <ph/h klasörü> <çıktı>"""
import sys, math, numpy as np
from PIL import Image, ImageDraw, ImageFilter
SRC, OUT = sys.argv[1], sys.argv[2]; N = 1024
KAT = ['blok', 'moloz', 'siva', 'kiremit', 'tahta', 'kalas', 'parke', 'doseme', 'pas', 'demir', 'cuval', 'branda', 'kaya', 'saz', 'kabuk', 'atlas']
# katman: (kaynak, hedef ortalama renk sRGB, doygunluk, karşıtlık)
A = {'blok': ('yellow_stone_wall', (186, 164, 126), .8, 1.25), 'moloz': ('medieval_blocks_05', (160, 138, 108), .7, 1.1), 'siva': ('rough_plaster_broken', (200, 189, 166), .35, 1.0), 'kiremit': ('rust_coarse_01', (172, 92, 60), .55, .9),
     'tahta': ('old_planks_02', (126, 104, 82), .8, 1.35), 'kalas': ('rough_wood', (120, 99, 78), 1.2, 1.15), 'parke': ('cobblestone_floor_08', (158, 146, 124), .5, 1.1), 'doseme': ('seaworn_stone_tiles', (150, 138, 116), .9, 1.2),
     'pas': ('rust_coarse_01', (96, 66, 50), .7, 1.0), 'demir': ('green_metal_rust', (104, 106, 106), .12, 1.2), 'cuval': ('hessian_230', (172, 146, 104), .9, 1.0), 'branda': ('hessian_380', (186, 172, 140), .6, .9), 'kaya': ('rock_boulder_dry', (168, 160, 146), .55, 1.2), 'saz': ('thatch_roof_angled', (150, 128, 90), .8, 1.3), 'kabuk': ('pine_bark', (112, 86, 68), .8, 1.1)}
def ac(f): return np.asarray(Image.open(f).convert('RGB').resize((N, N), Image.LANCZOS), np.float32)
def isle(k):
    s, hed, doy, kar = A[k]; d = ac(f'{SRC}/{s}_diff.jpg'); m = d.mean((0, 1)); y = d @ np.array([.3, .55, .15], np.float32); my = y.mean()
    hed = np.array(hed, np.float32); g = (y[..., None] - my) * kar; c = (d - y[..., None] - (m - my)) * doy; return np.clip(hed * (1 + g / my) + c, 0, 255)
def kumas(x, y, s): return np.sin(x * s) * np.sin(y * s)
for i, k in enumerate(KAT[:-1]):
    c = isle(k); nr = ac(f'{SRC}/{A[k][0]}_nor_gl.jpg'); r = ac(f'{SRC}/{A[k][0]}_rough.jpg')[..., 0]
    if k in ('tahta',): pass
    nr[..., 2] = r; Image.fromarray(c.astype(np.uint8)).save(f'{OUT}/d{i:02d}.jpg', quality=88); Image.fromarray(nr.astype(np.uint8)).save(f'{OUT}/n{i:02d}.jpg', quality=90)
# ---- ayrıntı atlası (katman 15). Kutular ATL ile aynıdır (kit_lib.py)
rng = np.random.default_rng(5); K = 4; im = Image.new('RGB', (N * K, N * K), (150, 150, 150)); g = ImageDraw.Draw(im); R = lambda x, y, w, h: (x * K, y * K, (x + w) * K - 1, (y + h) * K - 1)
g.rectangle(R(0, 0, 672, 448), fill=(178, 20, 28)); G = 448 * K
def dai(cx, cy, d, f): g.ellipse(((cx - d / 2) * G, (cy - d / 2) * G, (cx + d / 2) * G, (cy + d / 2) * G), fill=f)
dai(.5, .5, .5, (238, 234, 226)); dai(.5625, .5, .4, (178, 20, 28)); yx = .8208; p = []
for q in range(10): a = math.pi + q * math.pi / 5; r = .125 if q % 2 == 0 else .125 * .381966; p.append(((yx + r * math.cos(a)) * G, (.5 + r * math.sin(a)) * G))
g.polygon(p, fill=(238, 234, 226))
g.rectangle(R(704, 0, 192, 192), fill=(232, 226, 210)); g.rectangle(R(732, 28, 136, 136), fill=(22, 21, 22)) # uçak işareti
g.rectangle(R(704, 224, 300, 224), fill=(206, 188, 148)) # harita
for q in range(14): y0 = 230 + q * 16; g.line([((704 + t) * K, (y0 + 8 * math.sin(t / 26 + q) + 5 * math.sin(t / 11 + q * 2)) * K) for t in range(4, 297, 4)], fill=(150, 122, 84), width=K)
g.polygon([((880 + 18 * math.sin(t / 20)) * K, (224 + t) * K) for t in range(0, 224, 6)] + [(1003 * K, 447 * K), (1003 * K, 225 * K)], fill=(132, 158, 160))
for q, (x, y) in enumerate([(760, 300), (800, 380), (850, 290), (840, 420)]): g.line([(x * K, y * K), ((x + 26) * K, (y - 20) * K)], fill=(160, 30, 24), width=3 * K); g.ellipse(((x - 4) * K, (y - 4) * K, (x + 4) * K, (y + 4) * K), fill=(160, 30, 24))
g.rectangle(R(0, 480, 256, 256), fill=(30, 36, 40)) # cam: dört göz, kırık
for x in (4, 132):
    for y in (484, 612): g.rectangle(R(x, y, 120, 120), fill=(58, 70, 76)); g.polygon([((x + a) * K, (y + b) * K) for a, b in ((0, 60), (40, 0), (80, 0), (10, 120), (0, 120))], fill=(84, 98, 104))
g.polygon([(150 * K, 500 * K), (210 * K, 520 * K), (236 * K, 560 * K), (190 * K, 590 * K), (160 * K, 560 * K)], fill=(14, 14, 15))
g.rectangle(R(288, 480, 128, 128), fill=(255, 196, 96)) # ışık (renk > eşik: kendinden parlak)
g.rectangle(R(448, 480, 256, 256), fill=(200, 200, 200)) # düz boya
g.rectangle(R(736, 480, 256, 256), fill=(120, 80, 48)) # at kılı
im = im.resize((N, N), Image.LANCZOS); a = np.asarray(im, np.float32).copy()
kaba = np.asarray(Image.fromarray((rng.random((64, 64)) * 255).astype(np.uint8)).resize((N, N), Image.BICUBIC), np.float32) / 255 - .5; ince = rng.random((N, N)).astype(np.float32) - .5; yy, xx = np.mgrid[0:N, 0:N]
kir = 1 + kaba * .34 + ince * .10; a[:470] *= kir[:470, :, None]; a[480:736, 448:704] *= (1 + kaba * .3 + ince * .08)[480:736, 448:704, None]
kil = np.asarray(Image.fromarray((rng.random((256, 1024)) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(.6)).resize((256, 256)), np.float32) / 255 - .5; a[480:736, 736:992] *= (1 + kil * .9)[..., None]
dok = (np.sin(xx * 1.57) * .05 + np.sin(yy * 1.57) * .05); a[:470] *= (1 + dok[:470, :, None])
u = (xx[880:] / 1024 * 16 + (yy[880:] - 880) / 144 * 1.4) % 1; ip = .55 + .45 * np.sin(u * np.pi) ** .6; ip *= 1 + .18 * np.sin((u * 7) * 2 * np.pi); a[880:] = np.array([164, 134, 92], np.float32) * (ip * (1 + ince[880:] * .3))[..., None] # halat: u boyunca döşenir
Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(f'{OUT}/d15.jpg', quality=90); nr = np.zeros((N, N, 3), np.float32); nr[..., :2] = 128; nr[..., 2] = 205
nr[:470, :, 0] += np.cos(xx[:470] * 1.57) * 26; nr[:470, :, 1] += np.cos(yy[:470] * 1.57) * 26; nr[480:736, :256, 2] = 60; nr[880:, :, 0] += np.cos(u * np.pi) * 90; Image.fromarray(np.clip(nr, 0, 255).astype(np.uint8)).save(f'{OUT}/n15.jpg', quality=90)
S = Image.new('RGB', (4 * 320, 4 * 320))
for i in range(16): S.paste(Image.open(f'{OUT}/d{i:02d}.jpg').resize((320, 320)), (i % 4 * 320, i // 4 * 320))
S.save(sys.argv[3] if len(sys.argv) > 3 else f'{OUT}/../dokular.jpg', quality=85)
