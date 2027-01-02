"""Islak çamur zemini (Çanakkale 1915): Poly Haven CC0 taramalarından (brown_mud_03 + red_mud_stones taşları) → camur_d.jpg (renk), camur_n.jpg (r,g normal; b yükseklik). python camur1915.py <tarama klasörü> <çıktı klasörü>"""
import sys, numpy as np
from PIL import Image, ImageFilter
PH, OUT = sys.argv[1:3]; N = 1024; ac = lambda f: np.asarray(Image.open(f'{PH}/{f}.jpg').convert('RGB').resize((N, N), Image.LANCZOS), np.float32) / 255
d, n, h, a, t = ac('m3_d'), ac('m3_n'), ac('m3_h')[..., 0], ac('m3_a')[..., 0], ac('red_mud_stones'); L = lambda c: c @ np.array([.3, .59, .11], np.float32)
def bul(m, r): k = np.pad(m, N // 8, mode='wrap'); k = np.asarray(Image.fromarray((np.clip(k, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(r)), np.float32) / 255; q = N // 8; return k[q:-q, q:-q]
h = (h - h.mean()) / h.std(); h = np.clip(.5 + h * .2, 0, 1); l = L(d); l = l / l.mean()
# taşlar: soluk kireç taşları çamura gömülü; iki kaydırılmış kopya
yum = lambda a, b, v: (lambda t: t * t * (3 - 2 * t))(np.clip((v - a) / (b - a), 0, 1)); M = np.zeros((N, N), np.float32); C = np.zeros((N, N, 3), np.float32)
for dx, dy, cev in ((0, 0, 0), (410, 270, 1), (180, 620, 0)): q = np.roll(t.transpose(1, 0, 2) if cev else t, (dy, dx), (0, 1)); m = yum(.30, .36, bul((q[..., 2] > .33).astype(np.float32), 2.2)); C = C * (1 - m[..., None]) + q * m[..., None]; M = np.maximum(M, m)
kub = bul(M, 5) * .65 + M * .2; h2 = np.clip(h + kub * .55, 0, 1); gx = (np.roll(kub, -2, 1) - np.roll(kub, 2, 1)) * 3.2; gy = (np.roll(kub, -2, 0) - np.roll(kub, 2, 0)) * 3.2
renk = np.array((.455, .318, .222), np.float32)[None, None] * (l ** 1.25 * (.45 + .55 * a))[..., None]; ton = bul(np.random.default_rng(4).random((N, N)).astype(np.float32), 60); ton = (ton - ton.mean()) / ton.std(); renk *= (1 + .07 * ton[..., None] * np.array((1, .6, .2)))
tas = np.clip(L(C)[..., None] * np.array((1.02, .93, .80)) * .95, 0, 1) * (.72 + .28 * l[..., None]); renk = renk * (1 - M[..., None] * .88) + tas * M[..., None] * .88; renk *= (1 - .45 * np.clip(bul(M, 7) - M, 0, 1) * 2)[..., None] # taş dibinde gölge
nn = np.stack([np.clip(n[..., 0] + (.5 - n[..., 0]) * M * .5 - gx * .5, 0, 1), np.clip(n[..., 1] + (.5 - n[..., 1]) * M * .5 + gy * .5, 0, 1), h2], -1)
kay = lambda m, f: Image.fromarray((np.clip(m, 0, 1) * 255).astype(np.uint8)).save(f'{OUT}/{f}', quality=90, subsampling=0); kay(renk, 'camur_d.jpg'); kay(nn, 'camur_n.jpg')
print('renk ort', renk.reshape(-1, 3).mean(0), 'yük yüzdelik', np.percentile(h2, [5, 15, 30, 50, 80]))
