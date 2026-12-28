# Hücum sesleri (126): gerçek insan kayıtlarından; yapay ses YOK. python3 -I hucum.py KAYNAK CIKTI
# Kaynak: freesound 763823 (ShaneVincent, CC0), 563011 (florianreichelt, CC0), 621374 (WelvynZPorterSamples, CC0); "İleri", "asker", "hazır" sözleri: Mozilla Common Voice / MSWC Türkçe (CC BY 4.0), gerçek konuşmacılar.
import sys, glob, subprocess, numpy as np
from scipy.signal import butter, sosfilt, fftconvolve, resample
S, C = sys.argv[1], sys.argv[2]; SR = 32000; R = np.random.default_rng(1915)
def oku(f): return np.frombuffer(subprocess.run(['ffmpeg', '-v', 'quiet', '-i', f, '-ac', '1', '-ar', str(SR), '-f', 'f32le', '-'], capture_output=True).stdout, np.float32).copy()
def bant(x, a, b): return sosfilt(butter(2, [a, b], 'bandpass', fs=SR, output='sos'), x)
def yaz(x, ad, q='56k'): x = x / np.abs(x).max() * .89; subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', '1', '-i', '-', '-b:a', q, f'{C}/{ad}.mp3'], input=x.astype(np.float32).tobytes(), check=True); print(ad, round(len(x) / SR, 2), 'sn')
def soz(k, en=.13):
    L = []
    for f in sorted(glob.glob(f'{S}/mswc/k/**/clips/{k}/*', recursive=True)):
        a = oku(f); n = 800; e = np.array([np.sqrt((a[i:i + n] ** 2).mean()) for i in range(0, len(a) - n, n)]);
        if e.max() < en: continue
        w = np.where(e > e.max() * .09)[0]; a = a[max(0, w[0] * n - 900):(w[-1] + 2) * n]; g = min(900, len(a) // 4); a[:g] *= np.linspace(0, 1, g); a[-g:] *= np.linspace(1, 0, g)
        a = np.tanh(bant(a, 180, 7000) / np.abs(a).max() * 3.2); L.append(a / np.sqrt((a ** 2).mean())) # bağırışa yakın: sıkıştırılmış, orta tizi öne çıkmış
    return L
t = np.arange(int(.9 * SR)) / SR; YAN = R.normal(0, 1, len(t)) * np.exp(-t * 6.5) * .10; YAN[0] = 1; YAN[int(.11 * SR)] += .25; YAN[int(.19 * SR)] += .16
acik = lambda x: fftconvolve(x, YAN)
kal = [oku(f'{S}/ses_{n}.mp3') for n in ('763823', '563011', '621374')]; kal = [k / np.sqrt((k[SR:] ** 2).mean()) for k in kal]
def zarf(x, g, c): n1, n2 = int(g * SR), int(c * SR); x = x.copy(); x[:n1] *= np.linspace(0, 1, n1) ** 1.5; x[-n2:] *= np.linspace(1, 0, n2) ** 1.4; return x
def koro(L, n, sure, bas, dag, kaz): # aynı anda bağıran grup: her kişi biraz erken/geç, farklı uzaklıkta
    o = np.zeros(int(sure * SR))
    for i in range(n): a = L[i % len(L)]; a = resample(a, int(len(a) * R.uniform(.96, 1.2))); p = int((bas + abs(R.normal(0, dag))) * SR); a = a[:max(0, len(o) - p)]; o[p:p + len(a)] += a * R.uniform(.35, 1) * kaz
    return o
il = soz('ileri'); hz = soz('hazır'); print('ileri', len(il), 'hazır', len(hz))
for i, (k, b, s) in enumerate([(0, .55, 5.6), (1, 11.2, 6.2), (0, 4.6, 5.4)]):
    a = kal[k][int(b * SR):int((b + s) * SR)]; x = zarf(a, .25, 1.6) * .8 + koro(il, 15, len(a) / SR, .25, .10, .42) + koro(il[::-1], 14, len(a) / SR, 1.75, .13, .34); x[:len(il[i])] += il[(i * 5 + 2) % len(il)][:len(il[i])][:len(x)] * 0 if False else 0; yaz(zarf(acik(x), .01, .9), f'hk_hucum_{i + 1}')
for i, b in enumerate((2.3, 3.6)):
    a = kal[2][int(b * SR):int((b + 3.2) * SR)]; x = zarf(a, .1, 1.2) * .9 + koro(hz, 9, len(a) / SR, .1, .07, .4); yaz(zarf(acik(x), .01, .6), f'hk_dayan_{i + 1}')
