# Çanakkale harabeleri: doku dizisi. Poly Haven CC0 fotoğraflar → 512² katmanlar; solda renk, sağda yükseklik (webp). python3 -I doku.py HAM CIKTI
import sys, numpy as np
from PIL import Image, ImageFilter
H, C = sys.argv[1], sys.argv[2]; N = 512
K = [ # ad, ton (doğrusal çarpan), doygunluk
 ('rustic_stone_wall', (1.62, 1.42, 1.18), .62), ('old_stone_wall', (1.18, 1.08, .92), .8), ('rocks_ground_01', (1.05, .95, .78), .9), ('cobblestone_05', (1.55, 1.38, 1.12), .8),
 ('clay_roof_tiles_02', (.86, .84, .84), .78), ('brown_planks_03', (1., 1., 1.), .85), ('medieval_blocks_02', (.86, .84, .72), .72), ('hessian_230', (1., .95, .82), .9), ('rusty_metal_02', (.8, .8, .8), .8), ('rocky_trail', (1.06, 1., .86), 1.) ]
M = [('wine_barrel_01', 'm'), ('wooden_military_crate', 'm'), ('cannon_01', 'm'), ('dead_tree_trunk_02', 'm')]
lin = lambda x: np.where(x < .04045, x / 12.92, ((x + .055) / 1.055) ** 2.4); srgb = lambda x: np.where(x < .0031308, x * 12.92, 1.055 * np.maximum(x, 1e-9) ** (1 / 2.4) - .055)
def oku(p, L=False): return np.asarray(Image.open(p).convert('L' if L else 'RGB').resize((N, N), Image.LANCZOS)).astype(np.float32) / 255
# katman ortalamaları (doğrusal): taşlar gri-bej, çuval soluk keten, sandık yıpranmış tahta
OR = [(.30, .262, .212), (.315, .272, .215), (.31, .268, .21), (.30, .262, .208), (.25, .118, .075), (.20, .172, .138), (.33, .27, .195), (.36, .298, .208), (.17, .135, .105), (.33, .268, .195), (.15, .105, .068), (.19, .15, .098), (.10, .082, .064), (.21, .165, .115)]
def ortala(i, c, d): l = lin(c); g = (l * (.3, .5, .2)).sum(-1, keepdims=True); l = g + (l - g) * d; return srgb(l * (np.array(OR[i]) / l.mean((0, 1))))
W = Image.new('RGB', (N * 2, N * (len(K) + len(M))))
import glob, os
def yaz(i, c, h): W.paste(Image.fromarray((np.clip(c, 0, 1) * 255).astype(np.uint8)), (0, i * N)); W.paste(Image.fromarray((np.clip(h, 0, 1) * 255).astype(np.uint8)).convert('RGB'), (N, i * N))
for i, (a, t, d) in enumerate(K):
    c = lin(oku(f'{H}/t/{a}_d.jpg')); g = (c * (.3, .5, .2)).sum(-1, keepdims=True); c = (g + (c - g) * d) * np.array(t)
    h = oku(f'{H}/t/{a}_h.jpg', True); p, q = np.percentile(h, 2), np.percentile(h, 98); h = np.clip((h - p) / max(q - p, .02), 0, 1); yaz(i, ortala(i, srgb(c * (.72 + .4 * h[..., None])), .75), h); print(i, a, (srgb(c.mean((0, 1))) * 255).round())
for j, (a, _) in enumerate(M):
    f = [x for x in glob.glob(f'{H}/m/{a}/textures/*_diff*.jpg')][0]; c = oku(f); g = c.mean(-1); b = np.asarray(Image.fromarray((g * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(6))).astype(np.float32) / 255; yaz(len(K) + j, ortala(len(K) + j, c, .6), .5 + (g - b) * 2.2); print(len(K) + j, a)
W.save(C, quality=82, method=6); print(W.size, os.path.getsize(C))
