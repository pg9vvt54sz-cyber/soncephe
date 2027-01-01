#!/usr/bin/env python3
"""Dürbünlerin nişan çizgileri ve cam katmanı: özgün çizim, hazır resim kullanılmaz. Birim: cam yarıçapı = 1, y yukarı.
durbun_cizgi.py <çıktı klasörü>   → cizgi_x3/x4/x6/x8.png (1024²), keskin_cam.png (512²), nisan_kirmizi/ucgen/beyaz/siyah.png (256²; ekranda boyu yüksekliğin 0,22'si)
Mermi düşmediği için çizgilerde uzaklık sayısı yoktur."""
import sys, numpy as np; from PIL import Image
C = sys.argv[1]; N = 1024; g = (np.arange(N) + .5) / N * 2 - 1; X, Y = np.meshgrid(g, -g); P = N / 2; R = np.hypot(X, Y)
class Cizgi:
    def __init__(s): s.siyah = np.zeros((N, N)); s.kizil = np.zeros((N, N)); s.hale = np.zeros((N, N))
    def koy(s, d, k):   # d: şeklin dışına uzaklık (nokta)
        a = np.clip(.5 - d, 0, 1); h = np.clip(1 - np.maximum(d, 0) / 2.2, 0, 1)
        if k: s.kizil = np.maximum(s.kizil, a)
        else: s.siyah = np.maximum(s.siyah, a); s.hale = np.maximum(s.hale, h)
    def kutu(s, x, y, w, h, k=0): s.koy(np.maximum(np.abs(X - x) * P - w * P / 2, np.abs(Y - y) * P - h * P / 2), k)
    def yat(s, x0, x1, y, kal, k=0): s.kutu((x0 + x1) / 2, y, abs(x1 - x0), kal, k)
    def dik(s, y0, y1, x, kal, k=0): s.kutu(x, (y0 + y1) / 2, kal, abs(y1 - y0), k)
    def nokta(s, x, y, r, k=0): s.koy((np.hypot(X - x, Y - y) - r) * P, k)
    def yay(s, r, kal, a0, a1, k=0):   # derece, saat yönünün tersine
        a = (np.degrees(np.arctan2(Y, X)) - a0) % 360; d = np.abs(R - r) * P - kal * P / 2; s.koy(np.where(a <= a1 - a0, d, 99), k)
    def direk(s, yon, r0, r1, kal):    # uçta sivrilen kalın direk
        u, v = (X * yon[0] + Y * yon[1]), np.abs(X * yon[1] - Y * yon[0]); w = np.clip((u - r0) / .035, 0, 1) * kal / 2; s.koy(np.maximum(np.maximum(r0 - u, u - r1) * P, (v - w) * P), 0)
    def yaz(s, ad):
        kes = np.clip((.955 - R) / .035, 0, 1); k = s.kizil; b = s.siyah * (1 - k); h = s.hale * .16 * (1 - b) * (1 - k); al = (k + b * .94 + h) * kes; o = np.maximum(al, 1e-5)
        r = [(k * c[0] + b * .94 * c[1] + h * 1.0) * kes / o for c in ((1.0, .015), (.13, .015), (.08, .018))]; Image.fromarray((np.clip(np.dstack(r + [al]), 0, 1) * 255 + .5).astype('u1'), 'RGBA').save(f'{C}/{ad}.png', optimize=True)
ince, orta = 2.2 / P, 3.4 / P; D = ((1, 0), (-1, 0), (0, 1), (0, -1))
# 3x: ışıklı nokta ve at nalı, yanlarda direk, altta kısalan basamaklar
c = Cizgi(); c.nokta(0, 0, .0105, 1); c.yay(.105, 4.4 / P, -38, 218, 1); [c.yat(s * .15, s * .99, 0, orta) for s in (1, -1)]; [c.direk(d, .52, .99, .030) for d in D[:2]]; c.dik(-.15, -.99, 0, orta); c.direk(D[3], .66, .99, .030)
for i, y in enumerate((.22, .30, .39, .49)): c.yat(-.062 + i * .011, .062 - i * .011, -y, orta)
c.yaz('cizgi_x3')
# 4x: ışıklı artı, dört direk, altta ve yanlarda çentik
c = Cizgi(); [c.kutu(d[0] * .052, d[1] * .052, .074 if d[0] else 4.2 / P, .074 if d[1] else 4.2 / P, 1) for d in D]; c.nokta(0, 0, 3.0 / P, 1)
[c.yat(s * .10, s * .99, 0, ince) for s in (1, -1)]; [c.dik(s * .10, s * .99, 0, ince) for s in (1, -1)]; [c.direk(d, .56, .99, .038) for d in D]
for i in range(1, 5):
    for s in (1, -1): c.dik(-.022, .022, s * (.10 + i * .09), ince)
    c.yat(-.050 + i * .006, .050 - i * .006, -(.10 + i * .09), ince)
c.yaz('cizgi_x4')
# 6x: ince ölçekli artı, ortası açık ışıklı işaret
c = Cizgi(); [c.kutu(d[0] * .030, d[1] * .030, .036 if d[0] else 3.2 / P, .036 if d[1] else 3.2 / P, 1) for d in D]
for d in D:
    u = .68 if d[1] <= 0 else .58
    if d[0]: c.yat(d[0] * .065, d[0] * .99, 0, ince)
    else: c.dik(d[1] * .065, d[1] * .99, 0, ince)
    c.direk(d, u, .99, .024)
    for i in range(1, 12):
        r = .05 * i + .05
        if r > u - .03: break
        b = .030 if i % 2 == 0 else .016
        if d[0]: c.dik(-b, b, d[0] * r, ince)
        else: c.yat(-b, b, d[1] * r, ince)
c.yaz('cizgi_x6')
# 8x: noktalı artı, kalın dış direkler, küçük ışıklı nokta
c = Cizgi(); c.nokta(0, 0, .0085, 1); k8 = 1.9 / P; [c.yat(s * .026, s * .99, 0, k8) for s in (1, -1)]; [c.dik(s * .026, s * .99, 0, k8) for s in (1, -1)]; [c.direk(d, .60, .99, .046) for d in D]
for d in D:
    for i in range(1, 6): c.nokta(d[0] * i * .10, d[1] * i * .10, .0080 if i % 2 else .0105)
    for i in range(0, 5): (c.dik(-.010, .010, d[0] * (.05 + i * .10), k8) if d[0] else c.yat(-.010, .010, d[1] * (.05 + i * .10), k8))
c.yaz('cizgi_x8')
# cam: ortası tertemiz, kenarda ince karartı ve kaplama rengi, üstte belli belirsiz yansıma
n = 512; q = (np.arange(n) + .5) / n * 2 - 1; x, y = np.meshgrid(q, -q); r = np.hypot(x, y); t = np.clip((r - .80) / .20, 0, 1); kar = (t * t * (3 - 2 * t)) ** 1.5 * .88
kap = np.clip((r - .35) / .6, 0, 1) ** 2 * .055; ya = np.exp(-((np.hypot(x + .10, y + .34) - 1.12) / .030) ** 2) * np.clip((y - .25) / .5, 0, 1) * np.clip((.93 - r) / .1, 0, 1) * .10
al = 1 - (1 - kar) * (1 - kap) * (1 - ya); o = np.maximum(al, 1e-5); R3 = [((ya * a) + (1 - ya) * (kap * b * (1 - kar))) / o for a, b in ((.80, .10), (.88, .34), (1.0, .42))]
Image.fromarray((np.clip(np.dstack(R3 + [al * np.clip((1.0 - r) * n / 4, 0, 1)]), 0, 1) * 255 + .5).astype('u1'), 'RGBA').save(f'{C}/keskin_cam.png', optimize=True)
# silahta dürbün yokken görünen nişan işaretleri (Ayarlar > Genel > Nişan İşareti). Birim: ekran yüksekliği. Küçük ve temizdir, hedefi örtmez; kenar çizgisi her zeminde seçtirir.
n = 256; q = (np.arange(n) + .5) / n * .22 - .11; x, y = np.meshgrid(q, -q); b = .22 / n
def isaret(ad, d, renk, kenar, kk, isik):   # d: şeklin dışına uzaklık; kk: kenar kalınlığı; isik: ışıma (boy, güç)
    ic = np.clip(.5 - d / b, 0, 1); k = np.clip(.5 - (d - kk) / b, 0, 1) * (1 - ic) * kenar[3]; g = np.exp(-(np.maximum(d, 0) / isik[0]) ** 2) * isik[1] * (1 - ic) * (1 - k) if isik[1] else 0 * ic
    al = ic + k + g; o = np.maximum(al, 1e-5); ak = np.clip(-d / .004, 0, 1) * renk[3]; r = [((ic * (c + (1 - c) * ak) + g * c) + k * kc) / o for c, kc in zip(renk[:3], kenar[:3])]
    Image.fromarray((np.clip(np.dstack(r + [al]), 0, 1) * 255 + .5).astype('u1'), 'RGBA').save(f'{C}/{ad}.png', optimize=True)
nk = np.hypot(x, y) - .0044; isaret('nisan_kirmizi', nk, (1, .07, .05, .55), (0, 0, 0, .0), 0, (.0042, .40)); isaret('nisan_beyaz', nk, (1, 1, 1, 0), (.02, .02, .03, .85), .0016, (1, 0))
def dogru(x0, y0, x1, y1): u, v = x1 - x0, y1 - y0; w = np.clip(((x - x0) * u + (y - y0) * v) / (u * u + v * v), 0, 1); return np.hypot(x - x0 - w * u, y - y0 - w * v)
# yeşil üçgen: içi boş, altı açık iki çizgi; tepesi tam nişan noktasındadır, hedef altında görünür
kal = .0016; isaret('nisan_ucgen', np.minimum(dogru(0, -kal * 1.25, -.0115, -.0185), dogru(0, -kal * 1.25, .0115, -.0185)) - kal, (.10, 1, .28, .25), (0, .12, .02, .75), .0011, (.0035, .28))
# siyah kare: kesik çizgili çerçeve, ortası boş; nişan noktası karenin ortasıdır
h, bo, kal = .0145, .0030, .00125; kare = np.full_like(x, 9.)
for s_ in (1, -1):
    for a0, a1 in ((-h, -bo), (bo, h)):
        for d_ in ((np.maximum(np.maximum(a0 - kal * (a0 == -h) - x, x - a1 - kal * (a1 == h)), np.abs(y - s_ * h) - kal)), (np.maximum(np.maximum(a0 - kal * (a0 == -h) - y, y - a1 - kal * (a1 == h)), np.abs(x - s_ * h) - kal))): kare = np.minimum(kare, d_)
isaret('nisan_siyah', kare, (.02, .02, .03, 0), (1, 1, 1, .70), .0009, (1, 0))
