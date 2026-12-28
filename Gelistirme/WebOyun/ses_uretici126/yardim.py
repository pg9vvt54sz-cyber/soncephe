# Yaralı asker sesleri (126): gerçek kayıtlardan; yapay ses YOK. python3 -I yardim.py INLEME.mp3 YARDIM_KLASORU CIKTI
# İnleme: freesound 567989 "WoundedMaleShort" (AncientWarrior, CC0). "Yardım" sözü: Mozilla Common Voice / MSWC Türkçe (CC BY 4.0), gerçek konuşmacılar.
import sys, glob, subprocess, numpy as np
from scipy.signal import butter, sosfilt, fftconvolve
SR = 32000; R = np.random.default_rng(57); I, Y, C = sys.argv[1:4]
oku = lambda f: np.frombuffer(subprocess.run(['ffmpeg', '-v', 'quiet', '-i', f, '-ac', '1', '-ar', str(SR), '-f', 'f32le', '-'], capture_output=True).stdout, np.float32).copy()
def f0(s):
    n = int(.05 * SR); o = []
    for i in range(0, len(s) - n, n // 2):
        q = s[i:i + n]; q = q - q.mean(); r = np.correlate(q, q, 'full')[n - 1:]; r = r / (r[0] + 1e-9); a, b = SR // 330, SR // 80; k = a + int(r[a:b].argmax())
        if r[k] > .55: o.append(SR / k)
    return np.median(o) if len(o) > 3 else 0
L = []
for f in sorted(glob.glob(Y + '/*')):
    a = oku(f); h = 640; e = np.array([np.sqrt((a[i:i + h] ** 2).mean()) for i in range(0, len(a) - h, h)]); w = np.where(e > e.max() * .10)[0]; taban = np.sort(e)[:max(2, len(e) // 6)].mean(); s = a[max(0, w[0] * h - 600):(w[-1] + 2) * h]; p = f0(s); sn = e.max() / (taban + 1e-5)
    if 85 < p < 215 and .3 < len(s) / SR < .95 and e.max() > .05: L.append((sn * min(1, len(s) / SR / .55), p, s))
L.sort(key=lambda q: -q[0]); print('uygun erkek sesi', len(L), [(round(q[1]), round(len(q[2]) / SR, 2), round(q[0])) for q in L[:6]])
def bagir(s, uz): # sözü uzat (tiz artmadan, örtüşen pencerelerle) ve bağırır gibi sıkıştır
    w = int(.045 * SR); hs = w // 3; ha = hs / uz; g = np.hanning(w); n = int((len(s) - w - 400) / ha); o = np.zeros(n * hs + w + 10); k = np.zeros_like(o); on = None
    for i in range(n):
        p = int(i * ha); 
        if on is not None: # önceki pencerenin devamına en çok benzeyen yeri bul
            a = max(0, p - 300); q = s[a:p + 300 + w]; hedef = s[on + hs:on + hs + w]; 
            if len(hedef) == w and len(q) > w: c = fftconvolve(q, hedef[::-1], 'valid'); p = a + int(c.argmax())
        if p + w > len(s): break
        o[i * hs:i * hs + w] += s[p:p + w] * g; k[i * hs:i * hs + w] += g; on = p
    y = o / np.maximum(k, .2); y = sosfilt(butter(2, [170, 7500], 'bandpass', fs=SR, output='sos'), y); y = np.tanh(y / np.sqrt((y ** 2).mean()) * .55); z = int(.02 * SR); y[:z] *= np.linspace(0, 1, z); y[-3 * z:] *= np.linspace(1, 0, 3 * z); return y
inl = oku(I); ac = [(.85, .5), (4.85, .8), (8.15, .5), (15.65, .75), (20.9, .6), (23.2, .6)]
t = np.arange(int(.7 * SR)) / SR; YAN = R.normal(0, 1, len(t)) * np.exp(-t * 8) * .05; YAN[0] = 1; YAN[int(.09 * SR)] += .18
for i in range(4):
    a, b = ac[i]; v = inl[int(a * SR):int((a + b) * SR)]; v = v / np.abs(v).max(); v[-1600:] *= np.linspace(1, 0, 1600); s = L[i % len(L)][2]; y1, y2 = bagir(s, 1.35), bagir(s, 1.7); x = np.r_[v * .9, np.zeros(int(.10 * SR)), y1 * .95, np.zeros(int(.22 * SR)), y2, np.zeros(int(.3 * SR))]; x = fftconvolve(x, YAN); x = x / np.abs(x).max() * .9
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', '1', '-i', '-', '-b:a', '56k', f'{C}/hk_yarali_{i + 1}.mp3'], input=x.astype(np.float32).tobytes(), check=True); print(i + 1, round(len(x) / SR, 2))
