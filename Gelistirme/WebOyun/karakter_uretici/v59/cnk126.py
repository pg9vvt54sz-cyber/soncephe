# Sürüm 126: yalnız Çanakkale maçında kullanılan ayrıntılı 1915 üniforması dokuları (65'te düzleştirilen dokuların aslından). python3 -I cnk126.py ESKI_KLASOR CIKTI
import sys, numpy as np
from PIL import Image, ImageFilter
E, C = sys.argv[1], sys.argv[2]; oku = lambda f, n: np.asarray(Image.open(f'{E}/{f}').convert('RGB').resize((n, n), Image.LANCZOS)).astype(np.float32) / 255
bul = lambda a, r: np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(r))).astype(np.float32) / 255
def kumas(a, ten, kon, ton, n): # kırışık ve dikiş karşıtlığı artar, yeşil haki kahveye çekilir, yün dokusu eklenir; yüz ve el aynen kalır
    b = bul(a, n / 90); r = np.random.default_rng(5).normal(0, 1, (n, n)).astype(np.float32); y = (np.roll(r, 1, 0) + r) * .5; x = (np.roll(r, 1, 1) + np.roll(r, 2, 1) + r) / 3; w = (y + x)[..., None] * .034
    k = np.clip((b + (a - b) * kon) * ton * (1 + w), 0, 1); g = (k * (.3, .55, .15)).sum(-1, keepdims=True); der = np.clip((k[..., :1] - k[..., 1:2]) * 9 - .9, 0, 1); k = g + (k - g) * (.62 + .2 * der); k = k * (.80 - .06 * der); # deri ve postal kendi kızıl kahvesinde kalır
    return a * ten + k * (1 - ten)
def kaydet(a, ad, q): Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).save(f'{C}/{ad}', quality=q, method=6)
# ortak doku (Ali, Kobra, Esma): 1024
N = 1024; a = oku('asker59.webp', N); t = np.zeros((N, N, 1), np.float32); t[int(.21 * N):int(.842 * N), int(.662 * N):] = 1; hh = a.max(-1) - a.min(-1); el = (np.arange(N)[:, None] > .70 * N) & (np.arange(N)[None] > .35 * N) & (np.arange(N)[None] < .70 * N) & (a[..., 2] > a[..., 1] * .84); t[..., 0] = np.maximum(t[..., 0], el)
kb = np.s_[0:int(.105 * N), int(.77 * N):]; a[kb] = bul(a, 14)[kb] * .55 + a[kb] * .45; # kabalağın sargısı
# asker gövdesi (Can): 2048; koldaki bayraklar kalkar (1915'te yoktu), kırışıklar kabartmadan gölgelenir
N = 2048; a = oku('can_1.png', N); nr = oku('can_0.png', N) * 2 - 1
for x0, x1 in ((.090, .152), (.534, .596)): # bayrağın yerine hemen altındaki kumaş
    y0, y1 = int(.338 * N), int(.392 * N); p, q = int(x0 * N), int(x1 * N); d = y1 - y0; al = a[y1 + 6:y1 + 6 + d, p:q].copy(); m = np.zeros((d, q - p), np.float32); m[6:-6, 6:-6] = 1; m = bul(m, 4)[..., None]; a[y0:y1, p:q] = a[y0:y1, p:q] * (1 - m) + al * m
    m2 = (a[..., 0] > a[..., 1] * 1.9) & (np.arange(N)[:, None] > .33 * N) & (np.arange(N)[:, None] < .40 * N) & (np.arange(N)[None] < .62 * N); a[m2] = al.mean((0, 1))
g = 1 + np.clip(nr[..., 1] * .42 + nr[..., 0] * .20, -.34, .3)[..., None]; Y, X = np.arange(N)[:, None] / N, np.arange(N)[None] / N; t = (((Y > .684) & (X < .632)) | ((Y > .575) & (Y < .684) & ((X < .162) | ((X > .525) & (X < .69))) & (a[..., 0] > a[..., 1] * 1.22)) | ((Y > .60) & (X > .60) & (X < .80))).astype(np.float32); t = bul(t, 2)[..., None]
k = kumas(a * g, 0 * t, 1.35, np.array([1.03, .95, .92], np.float32), N); kaydet(a * t + k * (1 - t), 'cnk126_b.webp', 84); kaydet((nr + 1) / 2 if False else oku('can_0.png', 1024), 'cnk126_n.webp', 88)
