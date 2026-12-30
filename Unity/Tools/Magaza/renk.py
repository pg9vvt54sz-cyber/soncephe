#!/usr/bin/env python3
"""Mağaza kıyafetlerinin renk dokuları. Oyunun kendi kıyafet dokularından (Firavun X, Kuzgun X, Pembe Kraliçe, Buz Perisi) yeni renk takımı üretir;
ağlar ortaktır (web/kostum50.js › doku). Kullanım: python3 renk.py <web klasörü>"""
import sys, os
import numpy as np
from PIL import Image
W = sys.argv[1]

def hsv(a):
    r, g, b = a[..., 0], a[..., 1], a[..., 2]; mx = a.max(-1); mn = a.min(-1); d = mx - mn; h = np.zeros_like(mx); m = d > 1e-6
    i = m & (mx == r); h[i] = ((g - b)[i] / d[i]) % 6; i = m & (mx == g) & (mx != r); h[i] = (b - r)[i] / d[i] + 2; i = m & (mx == b) & (mx != r) & (mx != g); h[i] = (r - g)[i] / d[i] + 4
    return h * 60, np.where(mx > 1e-6, d / np.maximum(mx, 1e-6), 0), mx
def rgb(h, s, v):
    h = (h % 360) / 60; i = np.floor(h).astype(int) % 6; f = h - np.floor(h); s = np.clip(s, 0, 1); v = np.clip(v, 0, 1); p = v * (1 - s); q = v * (1 - s * f); t = v * (1 - s * (1 - f))
    return np.stack([np.choose(i, [v, q, p, p, t, v]), np.choose(i, [t, v, v, q, p, p]), np.choose(i, [p, p, t, v, v, q])], -1)
def yum(x, a, b): x = np.clip((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x)
def bant(h, a, b, p=14):  # hue bandı, yumuşak kenar (derece)
    o = (a + b) / 2; y = (b - a) / 2; d = np.abs((h - o + 180) % 360 - 180); return 1 - yum(d, y, y + p)
def kat(c, y, m): return c * (1 - m[..., None]) + y * m[..., None]

def atesperisi(c):  # mavi → kor kırmızısından sarıya; ten ve ak kürk kalır
    h, s, v = hsv(c); m = bant(h, 170, 262) * yum(s, .05, .16); g = yum(v, .35, .98)
    y = rgb(-4 + 40 * g * (1 - s * .55), np.clip(s ** .55 * 1.12, 0, .96), v ** .82 * (.86 + .14 * g)); o = kat(c, y, m)
    ak = (1 - yum(s, .05, .16)) * yum(v, .35, .7); return kat(o, c * np.array([1, .95, .84]), ak)
def gecekralicesi(c):  # pembe ve lila → gece moru ile siyah saten; bakır → altın
    h, s, v = hsv(c); p = bant(h, 296, 352) * yum(s, .12, .3); l = bant(h, 236, 294) * yum(s, .04, .12); b = bant(h, 8, 46) * yum(s, .3, .5)
    o = kat(c, rgb(268 + 10 * v, .62 + .2 * (1 - v), v ** 1.35 * .55), p); o = kat(o, rgb(np.full_like(h, 262.), np.full_like(h, .34), v ** 1.3 * .36), l)
    return kat(o, rgb(np.full_like(h, 43.), np.clip(s * .95, .35, .8), v ** .7 * 1.05), b)
def zumrutfiravun(c):  # mor ve mavi → zümrüt; altın → platin
    h, s, v = hsv(c); m = bant(h, 196, 292) * yum(s, .2, .36); a = bant(h, 14, 58) * yum(s, .2, .36)
    o = kat(c, rgb(156 - 14 * v, np.clip(s * .98, .5, .95), v ** .62 * .95), m); return kat(o, rgb(np.full_like(h, 160.), np.full_like(h, .07), v ** .8 * 1.04), a)
def buzkuzgunu(c):  # kızıl → buz mavisi; kara tüyler lacivert
    h, s, v = hsv(c); m = bant(h, -24, 22) * yum(s, .28, .5); k = (1 - m) * (1 - yum(v, .22, .45)) * yum(v, .01, .05); a = bant(h, 22, 52) * yum(s, .3, .5) * (1 - m)
    o = kat(c, rgb(202 - 16 * v, np.clip(s * .92 - .28 * v, .25, .9), v ** .5 * 1.02), m); o = kat(o, rgb(np.full_like(h, 216.), np.full_like(h, .5), v ** .85 * 1.12), k); return kat(o, rgb(np.full_like(h, 200.), np.full_like(h, .16), v ** .75), a)

for kay, ad, f in [('rp/kiyafet_buzperisi', 'rp/kiyafet_atesperisi', atesperisi), ('rp/kiyafet_kralice', 'rp/kiyafet_gecekralicesi', gecekralicesi), ('kostum/firavunx_r', 'kostum/zumrutfiravun_r', zumrutfiravun), ('kostum/kuzgunx_r', 'kostum/buzkuzgunu_r', buzkuzgunu)]:
    im = Image.open(f'{W}/img/{kay}.webp'); a = np.asarray(im).astype(np.float32) / 255; o = np.clip(f(a[..., :3]), 0, 1)
    if a.shape[2] == 4: o = np.concatenate([o, a[..., 3:]], -1)  # alfa: parıltı (1 = yok)
    Image.fromarray((o * 255 + .5).astype(np.uint8), im.mode).save(f'{W}/img/{ad}.webp', quality=86, method=6, exact=True); print(ad, im.mode, os.path.getsize(f'{W}/img/{ad}.webp'))
