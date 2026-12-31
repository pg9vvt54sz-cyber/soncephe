#!/usr/bin/env python3
"""Kullanıcının seri atış kayıtlarından tek atışlık silah sesleri keser (oyun her mermide tek ses çalar).
  python3 silah_sesi.py <kayıt klasörü> <çıktı>     (ffmpeg ve numpy ister)
Atış başından sonraki atışa kadar olan parça aynen alınır. Seri kayıtta sonraki atış araya girdiği için kuyruğun devamı,
kaydın kendi tınısından sönen gürültüyle tamamlanır. Düzey: seri silahlar oyundaki atış hızında aynı gürlüğe (LUFS), sürgülüler ilk 300 ms'nin etkin değerine getirilir.
"""
import glob, os, re, subprocess, sys
import numpy as np
SR = 44100
# ses: (kayıt adı, oyundaki atış aralığı sn, düzey (0'dan küçük; sürgülüde etkin dB), toplam süre sn, [(atış başı ms, sonraki atış ms, hız)])
T = {
 'm416': ('M416', .15, -23.5, .62, [(2717, 2823, 1), (598, 702, 1), (2823, 2927, 1)]),
 'akm': ('Ak_47', .175, -23.5, .66, [(2063, 2163, 1), (1763, 1863, 1), (464, 564, 1)]),
 'm16': ('M16A', .16, -23.5, .66, [(1636, 1773, 1), (2274, 2414, 1), (1913, 2031, 1)]),
 'aug': ('Aug', .148, -23.5, .70, [(2404, 2687, 1), (419, 580, 1), (2101, 2404, 1)]),
 'groza': ('Groza', .14, -23.5, .66, [(1149, 1266, 1), (1269, 1386, 1), (1829, 1946, 1)]),
 'm249': ('M249', .132, -22.5, .95, [(2129, 3385, 1), (1710, 2129, 1), (189, 690, 1)]),
 'ump': ('Ump', .16, -23.5, .50, [(1328, 1446, 1), (1688, 1807, 1), (2047, 2167, 1)]),
 'uzi': ('Uzi', .105, -23, .45, [(1077, 1183, 1), (478, 586, 1), (1374, 1482, 1)]),
 'm24': ('M24', 1.05, -19.5, 1.15, [(1123, 2060, 1), (1123, 2060, 1.025)]),
 'kar98': ('Kar98', 1.25, -19.5, 1.15, [(502, 1385, 1), (502, 1385, 1.025)]),
 'awm': ('AWM', 1.4, -18.5, 1.45, [(2643, 3385, 1), (7111, 7775, 1)]),
}
def oku(f): return np.frombuffer(subprocess.run(['ffmpeg', '-v', 'error', '-i', f, '-f', 'f32le', '-ac', '1', '-ar', str(SR), '-'], capture_output=True, check=True).stdout, np.float32).astype(float)
def tiz(a): return np.diff(np.diff(a, prepend=a[:1]), prepend=0)
def bas(a, ms):
    """Atışın gerçek başı: verilen yerin ±12 ms çevresinde tizin en sert yükseldiği an, 2 ms öncesinden."""
    i0 = int((ms - 12) * SR / 1000); n = 44; e = tiz(a[i0:i0 + int(.030 * SR)])
    e = 10 * np.log10(np.add.reduceat(e ** 2, np.arange(0, len(e) - n, n)) + 1e-9); r = [e[i:i + 3].mean() - e[max(0, i - 4):i].mean() for i in range(4, len(e) - 3)]
    return i0 + (int(np.argmax(r)) + 4) * n - 88
def kuyruk(p, n, rng):
    """p'nin tınısında, zamanla tizi önce sönen n örneklik gürültü."""
    N = 1024; H = N // 4; w = np.hanning(N); q = np.pad(p, (max(0, N - len(p)), 0)); X = np.mean([np.abs(np.fft.rfft(q[i:i + N] * w)) for i in range(0, len(q) - N + 1, 128)], 0)
    o = np.zeros(n + 2 * N); f = np.fft.rfftfreq(N, 1 / SR)
    for i in range(0, n + N, H): o[i:i + N] += np.fft.irfft(X * np.exp(-(i / SR) * f / 1600) * np.exp(2j * np.pi * rng.random(len(X)))) * w
    o = o[N // 2:N // 2 + n]; return o * np.sqrt((p ** 2).mean() / ((o[:N] ** 2).mean() + 1e-12))
def kes(a, t0, t1, hiz, sure, rng):
    b = bas(a, t0); s = min(len(a), bas(a, t1) if t1 * SR / 1000 < len(a) - 1500 else int(t1 * SR / 1000)) - 88; p = a[b:s].copy()
    if hiz != 1: p = np.interp(np.arange(0, len(p) - 1, hiz), np.arange(len(p)), p)
    n = int(sure * SR); c = int(.012 * SR); z = np.arange(n) / SR
    if len(p) < n:
        k = kuyruk(p[-int(min(.05 * SR, len(p) * .4)):], n - len(p) + c, rng); k *= np.exp(-np.arange(len(k)) / SR / .16); g = np.linspace(0, 1, c)
        p[-c:] = p[-c:] * np.sqrt(1 - g) + k[:c] * np.sqrt(g); p = np.concatenate([p, k[c:]])
    p = p[:n]; m = int(.35 * n); p[-m:] *= np.cos(np.linspace(0, np.pi / 2, m)) ** 2; i = 66; p[:i] *= np.linspace(0, 1, i); return p - 0
def sinirla(x, tepe=.89):
    """Tepe sınırlayıcı: 1,5 ms önden bakar, 40 ms'de bırakır."""
    ih = np.maximum(1, np.abs(x) / tepe); L = 66; ih = np.array([ih[max(0, i - 2):i + L].max() for i in range(len(ih))]); o = ih.copy(); r = np.exp(-1 / (.04 * SR))
    for i in range(1, len(o)): o[i] = max(ih[i], 1 + (o[i - 1] - 1) * r)
    return x / o
def gurluk(L, ara):
    """Oyundaki atış hızında 3 sn ateş edilince duyulan gürlük (LUFS)."""
    y = np.zeros(int(4 * SR)); i = 0
    for t in np.arange(0, 3, ara): x = L[i % len(L)]; i += 1; q = int(t * SR); y[q:q + len(x)] += x[:len(y) - q]
    r = subprocess.run(['ffmpeg', '-hide_banner', '-f', 'f32le', '-ar', str(SR), '-ac', '1', '-i', '-', '-af', 'ebur128', '-f', 'null', '-'], input=(y * .4).astype(np.float32).tobytes(), capture_output=True).stderr.decode()
    return float(re.findall(r'I:\s+(-?[\d.]+) LUFS', r)[-1])
if __name__ == '__main__':
    K, C = sys.argv[1:3]; F = {re.sub(r'^[0-9a-f]{8}-|\.mp3$', '', os.path.basename(f)): f for f in glob.glob(K + '/*.mp3')}; os.makedirs(C, exist_ok=True)
    for ad, (kay, ara, hedef, sure, A) in T.items():
        rng = np.random.default_rng(7); a = oku(F[kay]); yol = [f'ates_{ad}' + (f'_{i + 1}' if i else '') + '.mp3' for i in range(len(A))]; olc = (lambda L: gurluk(L, ara)) if ara < .5 else lambda L: 10 * np.log10(np.mean([(x[:13230] ** 2).mean() for x in L]))
        L = [kes(a, *x, sure, rng) for x in A]; L = [x * .2 / np.sqrt((x[:int(.1 * SR)] ** 2).mean()) for x in L]; g = 1.
        for _ in range(5): Y = [sinirla(x * g) for x in L]; g *= 10 ** ((hedef - olc(Y)) / 20)
        for y, x in zip(yol, Y): subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', '1', '-i', '-', '-c:a', 'libmp3lame', '-b:a', '128k', '-map_metadata', '-1', f'{C}/{y}'], input=x.astype(np.float32).tobytes(), check=True)
        print(ad, 'hedef %.1f, dosyada %.1f' % (hedef, olc([oku(f'{C}/{y}') for y in yol])), 'tepe %.2f' % max(abs(x).max() for x in Y), flush=True)
