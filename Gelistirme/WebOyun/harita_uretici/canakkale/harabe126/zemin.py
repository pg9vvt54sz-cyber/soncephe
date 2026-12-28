# Çanakkale zemini (126): gerçek kum (aerial_sand) ve çakıl (rocks_ground_01), Poly Haven CC0. Renk + alfada yükseklik. python3 -I zemin.py HAM CIKTI
import sys, numpy as np
from PIL import Image, ImageFilter
H, C = sys.argv[1], sys.argv[2]; N = 1024
lin = lambda x: np.where(x < .04045, x / 12.92, ((x + .055) / 1.055) ** 2.4); srgb = lambda x: np.where(x < .0031308, x * 12.92, 1.055 * np.maximum(x, 1e-9) ** (1 / 2.4) - .055)
rd = lambda a, k, L=0: np.asarray(Image.open(f'{H}/t/{a}_{k}.jpg').convert('L' if L else 'RGB').resize((N, N), Image.LANCZOS)).astype(np.float32) / 255
def bul(a, r): # döşenen bulanıklık
    im = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)); t = Image.new(im.mode, (N * 3, N * 3)); [t.paste(im, (x * N, y * N)) for x in range(3) for y in range(3)]; return np.asarray(t.filter(ImageFilter.GaussianBlur(r)).crop((N, N, 2 * N, 2 * N))).astype(np.float32) / 255
def yap(ad, cik, ort, d, r, kon):
    c = rd(ad, 'd'); b = bul(c, r); c = np.clip(c * b.mean((0, 1)) / np.maximum(b, .05), 0, 1); h = rd(ad, 'h', 1); h = h - bul(h, r); p, q = np.percentile(h, 1.5), np.percentile(h, 98.5); h = np.clip((h - p) / (q - p), 0, 1)
    l = lin(c); g = (l * (.3, .5, .2)).sum(-1, keepdims=True); gm = g.mean(); l = (g + (l - g) * d); l = np.maximum(.012, gm + (l - gm) * kon) * (.74 + .5 * h[..., None]); m = l.mean((0, 1)); l = l * (np.array(ort) / m)
    Image.fromarray(np.dstack([np.clip(srgb(l), 0, 1) * 255, np.clip(h * 254 + 1, 1, 255)[..., None]]).astype(np.uint8), 'RGBA').save(C + f'/z52_{cik}.png'); print(cik, l.mean((0, 1)).round(3), h.mean().round(3), h.std().round(3))
yap('aerial_sand', 'okra', (.37, .252, .138), .55, 90, 1.25); yap('rocks_ground_01', 'kaya', (.27, .212, .145), .75, 120, 1.)
