# Kısık fon: "Çanakkale İçinde" (anonim halk türküsü) sazlı düzenleme, 144 sn dikişsiz döngü. python3 -I turku.py BAGLAMA.mp3 CIKTI.mp3
# Bağlama tınısı GERÇEK kayıttan alınan tezene vuruşlarıdır: freesound 115227 "turkish-baglama" (xserra, CC BY 4.0). Ney ve bendir kodla üretilir. Söz yok.
import sys, subprocess, numpy as np
from scipy.signal import butter, sosfilt, fftconvolve
from numpy.fft import rfft, irfft
SR = 32000; R = np.random.default_rng(18); K, C = sys.argv[1:3]
x = np.frombuffer(subprocess.run(['ffmpeg', '-v', 'quiet', '-i', K, '-ac', '1', '-ar', str(SR), '-f', 'f32le', '-'], capture_output=True).stdout, np.float32).copy()
def per(s, a=130, b=420):
    s = s - s.mean(); n = len(s); f = rfft(s * np.hanning(n), 2 * n); r = irfft(f * np.conj(f))[:n]; r = r / (r[0] + 1e-9) / (1 - np.arange(n) / n + 1e-3); i, j = int(SR / b), int(SR / a); q = r[i:j]; m = q.max(); L = [k for k in range(1, len(q) - 1) if q[k] > .92 * m and q[k] >= q[k - 1] and q[k] >= q[k + 1]]; k = L[0] if L else int(q.argmax()); d = 0
    if 0 < k < len(q) - 1: y0, y1, y2 = q[k - 1:k + 2]; d = .5 * (y0 - y2) / (y0 - 2 * y1 + y2 + 1e-12)
    return SR / (i + k + d), m
h = 320; e = np.array([np.sqrt((x[i:i + h] ** 2).mean()) for i in range(0, len(x) - h, h)]); on = [i for i in range(4, len(e) - 90) if e[i] > .028 and e[i] > 2. * e[max(0, i - 4):i - 1].mean() and e[i] >= e[i - 1] and e[i:i + 2].max() == e[i - 3:i + 4].max()]
ad = []
for a, b in zip(on, on[1:] + [len(e)]):
    if b - a < 42: continue
    s = x[(a - 1) * h:min(b - 2, a + 150) * h]; f, m = per(s[2400:2400 + 4800]); f2, m2 = per(s[6000:6000 + 4800]) if len(s) > 11000 else (f, 0); 
    if m > .8 and abs(np.log2(f / f2)) < .02: ad.append((m + m2 + min(1.2, len(s) / SR) * .5, f, s, a * h / SR))
ad.sort(key=lambda q: -q[0]); ad = ad[:7]; print('vuruş', [(round(q[3], 2), round(q[1], 1), round(len(q[2]) / SR, 2), round(q[0], 2)) for q in ad])
FR = {'A': 220., 'B': 246.94 * 2 ** (-35 / 1200), 'C': 261.63, 'D': 293.66, 'E': 329.63, 'F': 349.23, 'G': 196., 'A5': 440., 'e': 164.81, 'a': 110.}
def tel(f, sure, g=1.):
    L = sorted(ad, key=lambda q: abs(np.log2(f / q[1])) + R.uniform(0, .10))[0]; _, f0, s, _ = L; k = f / f0
    # vuruş kısaysa kuyruğu kendi son dalgalarından sönerek uzatılır
    P = int(round(SR / f0 * 6)); u = s[-P - 900:-900]; ek = int(1.6 * SR / P) + 1; kr = np.linspace(0, 1, 300); par = s[:-900].copy()
    for i in range(ek):
        w = u * .90 ** (i + 1); w0 = s[-P - 1200:-P - 900] * .90 ** (i + 1); par[-300:] = par[-300:] * (1 - kr) + w0 * kr; par = np.r_[par, w]
    s = par * np.exp(-np.arange(len(par)) / SR * .9); n = int(min(len(s) - 2, sure * SR * k) / k); y = np.interp(np.arange(n) * k, np.arange(len(s)), s); y = y / np.abs(y).max(); y[:40] *= np.linspace(0, 1, 40); z = min(n // 2, int(.12 * SR)); y[-z:] *= np.linspace(1, 0, z) ** 1.5; return y * g
def ney(f, sure, g=1.): # nefesli: üst sesleri az, hava sesi, sonradan gelen titreme
    n = int((sure + .12) * SR); t = np.arange(n) / SR; vib = .0055 * np.clip((t - .28) / .5, 0, 1) * np.sin(6.28 * 4.9 * t); glis = -.035 * np.exp(-t * 16); ph = 2 * np.pi * np.cumsum(f * (1 + vib + glis)) / SR; y = np.sin(ph) + .42 * np.sin(2 * ph + .4) + .20 * np.sin(3 * ph) + .06 * np.sin(4 * ph); hava = sosfilt(butter(2, [f * .9, f * 3.4], 'bandpass', fs=SR, output='sos'), R.normal(0, 1, n)) * .22; z = np.clip(t / .09, 0, 1) ** 1.3 * np.clip((sure + .12 - t) / .16, 0, 1); return (y + hava) * z * (1 + .10 * np.sin(6.28 * 4.9 * t)) * g * .30
def bendir(g=1., tiz=0): n = int(.7 * SR); t = np.arange(n) / SR; return (np.sin(6.28 * (74 + 34 * tiz + 26 * np.exp(-t * 38)) * t) * np.exp(-t * (6 + 12 * tiz)) + sosfilt(butter(2, [300, 2600], 'bandpass', fs=SR, output='sos'), R.normal(0, 1, n)) * np.exp(-t * 60) * .3) * g
V = .375; BAR = 8 * V; N = 144 * SR; saz, nf, dv = np.zeros(N + 8 * SR), np.zeros(N + 8 * SR), np.zeros(N + 8 * SR)
def koy(d, t, y): p = max(0, int(t * SR)); y = y[:len(d) - p]; d[p:p + len(y)] += y
# Çanakkale içinde | aynalı çarşı | ana ben gidiyom | of gençliğim eyvah (iki kez)
EZ = [[('E', 1)] * 5 + [('E', 1), ('D', 2)], [('D', 1), ('E', 1), ('F', .5), ('E', .5), ('D', .5), ('C', .5), ('D', 4)], [('D', 1)] * 4 + [('E', 1), ('D', 1), ('C', 2)], [('D', 1), ('C', 1), ('B', 2), ('A', 4)], [('D', 1), ('C', .5), ('D', .5), ('C', .5), ('B', 1.5), ('A', 4)]]
ARA = [[('A', 1), ('C', .5), ('D', .5), ('E', 1), ('D', .5), ('C', .5), ('B', 1), ('A', 3)], [('E', 1), ('D', .5), ('C', .5), ('D', 1), ('C', .5), ('B', .5), ('A', 4)]]
for kt in range(8):
    b0 = kt * 6 * BAR; mod = kt % 4 # 0 saz, 1 saz + ney, 2 ney önde, 3 saz + bendir + ney
    for bi, L in enumerate(EZ + [ARA[kt % 2]]):
        t = b0 + bi * BAR; ara = bi == 5
        if mod in (1, 3) or kt > 3:
            for v, g, z in ((0, .85, 0), (3, .35, 1), (4, .55, 0), (6, .4, 1), (7, .22, 1)): koy(dv, t + v * V + R.uniform(-.006, .006), bendir(g, z))
        koy(saz, t, tel(FR['a'] * 2, 2.4, .30)); koy(saz, t + 4 * V, tel(FR['e'], 1.6, .22))
        for ni, (n, d) in enumerate(L):
            s = d * V; f = FR[n]; tt = t + R.uniform(-.008, .008); g = (.95 if ni == 0 else .8) * R.uniform(.9, 1.05)
            if mod != 2 or ara:
                koy(saz, tt, tel(f, max(s * 1.35, .5), g))
                if d >= 2: # uzun seste tezene: yumuşak tekrar vuruşlar
                    for q in np.arange(1, d, 1 if d <= 2 else .5): koy(saz, tt + q * V + R.uniform(-.006, .006), tel(f if q % 1 == 0 else FR['A'], .6, g * (.42 if q % 1 == 0 else .2) * (1 - .1 * q)))
            if mod == 2 and not ara or mod in (1, 3) and bi in (1, 3, 4): koy(nf, tt, ney(f * 2 if mod == 2 else f * 2, s, .8 if mod == 2 else .42))
            t += s
def sar(d): d[:len(d) - N] += d[N:]; return d[:N] # döngü: sondaki çınlama başa eklenir
t = np.arange(int(1.6 * SR)) / SR; YAN = R.normal(0, 1, len(t)) * np.exp(-t * 3.6) * .012; YAN[0] = 1
def oda(d, k): y = irfft(rfft(d, N) * rfft(YAN * np.r_[1, np.full(len(t) - 1, k)], N), N); return y
mx = oda(sar(saz), 1.) / 1. * .8 + oda(sar(nf), 2.6) * .9 + oda(sar(dv), .8) * .33; mx = sosfilt(butter(2, 70, 'highpass', fs=SR, output='sos'), np.r_[mx[-SR:], mx])[SR:]; mx = np.tanh(mx / np.sqrt((mx ** 2).mean()) * .15) ; mx = mx / np.abs(mx).max() * .9
B = SR // 4; o = np.r_[mx[-B:], mx, mx[:B]]; subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', '1', '-i', '-', '-b:a', '48k', C], input=o.astype(np.float32).tobytes(), check=True); print('sn', len(o) / SR)
