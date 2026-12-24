# Sürüm 49 zemin dokuları (yol, çimen, toprak, kaldırım). Kaynak: Poly Haven CC0 (asphalt_06, asphalt_01, grass_ground, dirt_floor, dirt) + kendi çizimimiz.
# python -I zemin19.py <ham klasörü> <çıktı klasörü>
import sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
HAM, CIK = sys.argv[1], sys.argv[2]; N = 1024; R = np.random.default_rng(19)
oku = lambda a, n=N: np.asarray(Image.open(f'{HAM}/{a}.jpg').convert('RGB').resize((n, n), Image.LANCZOS), np.float32)
def gur(s, n=N):  # dikişsiz yumuşak gürültü, 0 ortalama 1 sapma
    f = np.fft.rfft2(R.standard_normal((n, n))); y = np.fft.fftfreq(n)[:, None]; x = np.fft.rfftfreq(n)[None]; f *= np.exp(-(x * x + y * y) * (s * math.pi) ** 2 * 2); g = np.fft.irfft2(f, (n, n)); return ((g - g.mean()) / g.std()).astype(np.float32)
def duz(a, s=60):  # büyük leke ve renk farkını çıkar: döşenince tekrar belli olmasın
    k = np.stack([np.fft.irfft2(np.fft.rfft2(a[..., i]) * np.exp(-(np.fft.fftfreq(N)[:, None] ** 2 + np.fft.rfftfreq(N)[None] ** 2) * (s * math.pi) ** 2 * 2), (N, N)) for i in range(3)], -1); return a - k
def bukle(ciz, n=N, ss=1):  # dikişsiz çizim: aynı şekil 9 kaydırmayla
    im = Image.new('L', (n * 3, n * 3), 0); ciz(ImageDraw.Draw(im)); a = np.asarray(im, np.float32); return np.max([a[j * n:(j + 1) * n, i * n:(i + 1) * n] for i in range(3) for j in range(3)], 0) / 255
def yaz(a, ad, n=N, q=88): Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).resize((n, n), Image.LANCZOS).save(f'{CIK}/{ad}.jpg', quality=q, optimize=True, progressive=True); print(ad, np.clip(a, 0, 255).mean((0, 1)).round())
# --- asfalt: açık gri, hafif mora çalan, düzgün; soluk yama, ince çatlak
d = duz(oku('asphalt_06')).mean(-1); d2 = duz(oku('asphalt_01')).mean(-1); T = 142 + d * 1.15 + d2 * .9 + R.normal(0, 3.2, (N, N)) + gur(70) * 5 + gur(22) * 3.2
def catlak(D):
    for _ in range(7):
        x, y = R.uniform(N, 2 * N, 2); a = R.uniform(0, 6.28)
        for _ in range(int(R.integers(18, 46))):
            a += R.normal(0, .5); u, v = x + math.cos(a) * 15, y + math.sin(a) * 15; D.line([x, y, u, v], fill=int(R.integers(90, 190)), width=int(R.integers(1, 3)))
            if R.random() < .12: b = a + R.choice([-1, 1]) * R.uniform(.6, 1.3); D.line([u, v, u + math.cos(b) * 34, v + math.sin(b) * 34], fill=110, width=1)
            x, y = u, v
c = np.asarray(Image.fromarray((bukle(catlak) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(.8)), np.float32) / 255; T -= c * 52
leke = np.clip(gur(26) - 1.1, 0, .9); T -= leke * 10
yaz(np.stack([T * 1.0, T * .985, T * 1.045], -1), 'asfalt_d', N, 84)
# --- çimen: kısa biçilmiş; soluk zeytin yeşili, kuru yer yer sarı
g = oku('grass_ground'); gd = duz(g, 90).mean(-1); al = np.array([96, 101, 58], np.float32); C = al + gd[..., None] * .9
ton = np.clip(gur(46) * .5 + gur(16) * .35, -1, 1)[..., None]; C = C + np.where(ton > 0, ton * np.array([15, 9, 7]), -ton * np.array([-9, 1, -5]))
S2 = 2; im = Image.fromarray(np.clip(np.tile(C, (3, 3, 1)), 0, 255).astype(np.uint8)).crop((N - 64, N - 64, 2 * N + 64, 2 * N + 64)).resize(((N + 128) * S2,) * 2); D = ImageDraw.Draw(im); TON = [(84, 104, 44), (104, 122, 54), (126, 138, 68), (146, 146, 84), (72, 90, 40), (166, 156, 104), (96, 116, 60)]; P = [.24, .25, .17, .1, .15, .04, .05]
tn = ton[..., 0]
for _ in range(46000):
    x, y = R.uniform(0, N, 2); L = R.uniform(7, 17); a = -math.pi / 2 + R.normal(0, .62); k = TON[R.choice(7, p=P)]; m = tn[int(y) % N, int(x) % N]; f = R.uniform(.82, 1.12); k = tuple(int(min(255, max(0, q * f + m * w))) for q, w in zip(k, (9, 5, 5)))
    ux, uy = math.cos(a) * L, math.sin(a) * L; bx = R.normal(0, 3)
    for ox in ((0, N, -N) if x < 90 or x > N - 90 else (0,)):
        for oy in ((0, N, -N) if y < 90 or y > N - 90 else (0,)):
            X, Y = (x + ox + 64) * S2, (y + oy + 64) * S2; D.line([X, Y, X + ux * S2 * .5 + bx, Y + uy * S2 * .5, X + ux * S2 + bx * 2.5, Y + uy * S2], fill=k, width=3 if R.random() < .6 else 2)
C = np.asarray(im.resize((N + 128, N + 128), Image.LANCZOS).crop((64, 64, 64 + N, 64 + N)), np.float32); yaz(C, 'cim_d', N, 82)
# --- toprak: yumuşak, bej kahverengi, az çakıl
t = duz(oku('dirt_floor'), 70); t2 = duz(oku('dirt'), 70); X = np.array([140, 119, 92], np.float32) + (t * .8 + t2 * .9) * np.array([1, .95, .85]) + (gur(50) * 6 + gur(14) * 3.5)[..., None] + R.normal(0, 2.5, (N, N, 1)); yaz(X, 'toprak_d', 512, 86)
# --- bordür + kaldırım: u 0-.18 bordür taşı, sonrası karo; v boyunca 2 m
K = 172 + gur(30) * 5 + gur(5) * 3 + R.normal(0, 3, (N, N)); K += d * .8; u = np.arange(N) / N; v = np.arange(N)[:, None] / N
def derz(m, g=.004): K[m] -= 46
K[:, u < .18] += 20; dz = lambda k: np.abs(((np.arange(N) / N * k) % 1) - .5) > .5 - .0045 * k
K[dz(2), :] -= 44; kar = np.abs(((u - .18) / .82 * 3) % 1 - .5) > .488; K[:, (u > .19) & kar] -= 38; K[dz(4)[:, None] & (u > .19)[None]] -= 26; K[:, (u > .172) & (u < .19)] -= 40; K -= np.clip(gur(26) - 1, 0, 1.5) * 16
yaz(np.stack([K * 1.0, K * .985, K * .955], -1), 'kenar_d', 512, 86)
