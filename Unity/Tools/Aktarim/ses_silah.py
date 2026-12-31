#!/usr/bin/env python3
"""Silah seslerini gerçek kayıtlardan (CC0, SES_LISANS.md) yeniden kurar: sert patlama, dolgun göğüs, kısa gövde, açık havada yankı. Kaynak: TEMEL kaydındaki mp3'ler. ffmpeg ister.
Seri atışta (saniyede 7-20 mermi) sesler birbirine karışmasın diye gövde çabuk söner, yankı ayrı ve alçaktır."""
import json, os, subprocess, sys, numpy as np
from concurrent.futures import ThreadPoolExecutor
from scipy import signal as S
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); import ses_olc
SR = 44100; TEMEL = 'd4f82aa'; D = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'SonCephe', 'Art', 'Web', 'Ses')); KOK = os.path.normpath(os.path.join(D, *['..'] * 6)); _k = {}
def oku(ad):
    if ad not in _k:
        h = subprocess.run(['git', '-C', KOK, 'show', f'{TEMEL}:Unity/Assets/SonCephe/Art/Web/Ses/{ad}.mp3'], capture_output=True, check=True).stdout; p = subprocess.run(['ffmpeg', '-v', 'error', '-i', 'pipe:0', '-ac', '1', '-ar', str(SR), '-f', 'f32le', 'pipe:1'], input=h, capture_output=True, check=True).stdout; x = np.frombuffer(p, 'f4').astype(float); e = np.abs(x); i = int(np.argmax(e > e.max() * .25)); _k[ad] = x[max(0, i - 40):]
    return _k[ad]
def hiz(x, h): n = int(len(x) / h); return np.interp(np.arange(n) * h, np.arange(len(x)), x)
def sz(x, tip, f, q=2): return S.sosfilt(S.butter(q, np.array(f) / (SR / 2), tip, output='sos'), x)
def tepe(x, f, db, q=1.):   # çan süzgeci
    A = 10 ** (db / 40); w = 2 * np.pi * f / SR; a = np.sin(w) / 2 / q; b = np.array([1 + a * A, -2 * np.cos(w), 1 - a * A]); c = np.array([1 + a / A, -2 * np.cos(w), 1 - a / A]); return S.lfilter(b / c[0], c / c[0], x)
# id: katmanlar (kayıt, hız, pay), gogus (Hz başı, Hz sonu, sn, pay), catlak payı, govde sönümü sn, yankı payı, süre sn, süzgeç Hz, çan ayarları, çeşit sayısı, dolgunluk
T = {
 'ates_m416': dict(k=[('ates_m416', 1.0, 1), ('ates_makineli', 1.12, .30)], g=(150, 62, .075, .55), c=.42, s=.070, y=.11, t=.95, lp=13500, e=[(190, 3.5), (420, -3), (2600, 3), (5200, 3)], n=3, d=2.2),
 'ates_akm': dict(k=[('ates_akm', .94, 1), ('ates_makineli', .92, .55)], g=(160, 70, .075, .62), c=.38, s=.105, y=.15, t=1.05, lp=11500, e=[(130, 4), (480, -2), (1700, 3), (4200, 2)], n=3, d=2.6),
 'ates_m16': dict(k=[('ates_m416', 1.09, 1), ('ates_m16', 1.05, .35)], g=(165, 72, .062, .42), c=.55, s=.072, y=.14, t=.95, lp=15000, e=[(210, 2.5), (500, -3), (3200, 4), (6500, 3)], n=3, d=2.1),
 'ates_aug': dict(k=[('ates_aug', .97, 1), ('ates_ump', 1.15, .25)], g=(145, 60, .070, .50), c=.34, s=.080, y=.12, t=.9, lp=11500, e=[(230, 3), (600, 1.5), (2200, 2), (4800, 2)], n=3, d=2.1),
 'ates_groza': dict(k=[('ates_akm', .84, 1), ('ates_groza', 1.0, .55)], g=(150, 66, .080, .65), c=.36, s=.100, y=.12, t=1.0, lp=10000, e=[(120, 3), (420, -2), (1500, 3), (3600, 3)], n=3, d=2.8),
 'ates_m249': dict(k=[('ates_m249', .92, 1), ('ates_makineli', 1.0, .7)], g=(138, 52, .070, .75), c=.44, s=.068, y=.13, t=.95, lp=12500, e=[(150, 4), (650, -3), (2400, 3), (5000, 2)], n=3, d=2.6),
 'ates_uzi': dict(k=[('ates_tabanca', 1.13, 1), ('ates_uzi', .92, .45)], g=(190, 88, .045, .42), c=.40, s=.048, y=.09, t=.6, lp=12500, e=[(260, 3), (900, 1), (3400, 2)], n=3, d=2.0),
 'ates_ump': dict(k=[('ates_ump', .95, 1), ('ates_tabanca', .82, .55)], g=(135, 58, .075, .65), c=.30, s=.080, y=.11, t=.9, lp=9800, e=[(170, 3), (700, 1), (2300, 3), (4200, 2)], n=3, d=2.2),
 'ates_tabanca': dict(k=[('ates_tabanca', .90, 1)], g=(155, 64, .070, .60), c=.42, s=.085, y=.13, t=.95, lp=12500, e=[(180, 3), (2600, 2), (5000, 2)], n=3, d=2.2),
 'ates_pompali': dict(k=[('ates_pompali', .92, 1), ('ates_awm', 1.1, .35)], g=(190, 78, .080, .55), c=.40, s=.15, y=.22, t=1.4, lp=11000, e=[(75, -4), (260, 4), (1500, 4), (4000, 5)], n=2, d=2.8),
 'ates_kar98': dict(k=[('ates_keskin', 1.02, 1), ('ates_kar98', 1.0, .5)], g=(200, 85, .070, .42), c=.62, s=.13, y=.34, t=1.9, lp=13500, e=[(75, -4), (280, 3), (2400, 5), (5600, 5)], n=2, d=2.6),
 'ates_m24': dict(k=[('ates_keskin', .90, 1), ('ates_m24', 1.0, .6)], g=(185, 76, .080, .50), c=.52, s=.15, y=.36, t=2.2, lp=11500, e=[(75, -5), (260, 3), (1600, 5), (4600, 6)], n=2, d=2.7),
 'ates_awm': dict(k=[('ates_awm', .92, 1), ('ates_keskin', .80, .7), ('ates_pompali', .85, .4)], g=(165, 62, .110, .62), c=.60, s=.18, y=.42, t=2.4, lp=12000, e=[(70, -6), (260, 4), (1300, 5), (4200, 6)], n=2, d=3.0)}
# sürgü ve mekanizma: atıştan hemen sonra duyulan kısa metal vuruşu (gecikme sn, pay, çınlama Hz'leri, sönüm sn). Otomatik tüfeği tabancadan, AK'yi M4'ten ayıran sestir; kurmalı tüfeklerde yoktur
MK = {'ates_m416': (.034, .20, (2350, 3650, 5900), .011), 'ates_m16': (.031, .20, (2700, 4200, 6600), .010), 'ates_akm': (.042, .30, (1450, 2500, 4300), .016), 'ates_groza': (.038, .24, (1300, 2300, 3900), .014), 'ates_aug': (.036, .17, (1900, 3200, 5200), .010), 'ates_m249': (.040, .28, (1250, 2150, 3700), .017), 'ates_uzi': (.026, .26, (2100, 3500, 5600), .010), 'ates_ump': (.036, .24, (1500, 2700, 4400), .013), 'ates_tabanca': (.030, .20, (2600, 4100, 6300), .010)}
def mekanizma(ad, n, r):
    if ad not in MK: return np.zeros(n)
    g, pay, F, s = MK[ad]; y = np.zeros(n); t = np.arange(int(.09 * SR)) / SR
    for dt, k in ((g, 1.), (g + .021, .55)):   # geri çarpma, sonra yerine oturma
        q = sum(np.sin(2 * np.pi * f * (1 + r.uniform(-.02, .02)) * t + r.uniform(0, 6)) * np.exp(-t / (s / (1 + .35 * j))) / (1 + j * .5) for j, f in enumerate(F)) + sz(r.normal(size=len(t)), 'bandpass', (1100, 7500), 1) * np.exp(-t / .0045) * .9
        i = int(dt * SR * (1 + r.uniform(-.05, .05))); y[i:i + len(q)] += q * k * np.clip(t / .0006, 0, 1)
    return y * pay
# uzaktan duyulan atış: çatırtı ve göğüs gelir, tiz havada söner, yankı uzundur
U = {'uzak_m416': ('ates_m416', 2600, .55, 1.5), 'uzak_akm': ('ates_akm', 2100, .65, 1.8)}
def yanki(x, n, r, pay, sure):
    """Açık arazi: iki kısa duvar yankısı ve dağılan gürültülü kuyruk."""
    m = int(sure * SR); t = np.arange(m) / SR; h = r.normal(size=m) * np.exp(-t / (sure * .22)) * np.clip(t / .035, 0, 1); h = sz(h, 'lowpass', 2600, 2); h = sz(h, 'highpass', 110, 1); h /= np.sqrt((h ** 2).sum()); k = S.fftconvolve(x[:int(.16 * SR)], h)[:n]; k = np.pad(k, (0, n - len(k)))
    for g, a in ((.087, .5), (.151, .33)): i = int(g * SR * (1 + r.uniform(-.06, .06))); q = sz(x[:int(.12 * SR)], 'lowpass', 1900, 2)[:max(0, n - i)]; k[i:i + len(q)] += q * a * .8
    return k * pay
# ses_hedef.json (ses_olc.py): kullanıcının verdiği örnek kayıtların ölçüleri. Ses kendi kaydımızdır; yalnız bantların gücü ve sönüşü örneğe oturtulur
HD = json.load(open(ses_olc.YER)) if os.path.exists(ses_olc.YER) else {}
def seri(x, ara, kac=7):
    """Seri atış: ses oyunda üst üste biner, ölçü de öyle alınır. Dönen: son atışın başından sonrası."""
    if ara <= 0: return x
    k = int(ara * SR); y = np.zeros(k * kac + len(x)); [y.__iadd__(np.pad(x, (i * k, len(y) - i * k - len(x)))) for i in range(kac)]; return y[(kac - 1) * k:]
def fark(x, h):
    T_ = np.array(h['dB']); m = T_.shape[1]; son = ses_olc.ZAMAN[m - 1]; b = int(np.argmax(np.abs(x) > np.abs(x).max() * .3)); G, _ = ses_olc.izgara(ses_olc.guc(seri(x, h['ara']), b, int((son + .02) * SR / ses_olc.HOP) + 2), son); f = T_ - G; w = np.clip((T_ + 60) / 50, .05, 1); return f - (f * w).sum() / w.sum(), w
def suz(x, K):
    """K (bant, zaman) dB kazancı kısa süreli tayfa uygulanır; ölçülen süreden sonrası son kazancı taşır."""
    W, H = 512, 128; n = len(x); p = np.pad(x, (W, W * 2)); w = np.sqrt(np.hanning(W + 1)[:-1]); b = int(np.argmax(np.abs(x) > np.abs(x).max() * .3)); f = np.log(np.maximum(np.fft.rfftfreq(W, 1 / SR), 30)); lo = np.log(ses_olc.ORTA); y = np.zeros(len(p)); z = ses_olc.ZAMAN[:K.shape[1]]; Kf = np.stack([np.interp(f, lo, K[:, i]) for i in range(K.shape[1])])
    for i in range(0, len(p) - W, H):
        t = np.clip((i + W / 2 - W - b) / SR, 0, z[-1]); q = np.clip(np.searchsorted(z, t) - 1, 0, len(z) - 2) if len(z) > 1 else 0; o = (t - z[q]) / (z[q + 1] - z[q]); g = 10 ** ((Kf[q] * (1 - o) + Kf[q + 1] * o) / 20); y[i:i + W] += np.fft.irfft(np.fft.rfft(p[i:i + W] * w) * g, W) * w
    return y[W:W + n] / 2
def dolgun(y, d):
    y = y / np.abs(y).max(); kz = d
    for _ in range(12):
        q = np.tanh(y * kz); kz *= (.52 / np.sqrt(np.convolve(q ** 2, np.ones(441) / 441, 'same').max())) ** .8; kz = min(max(kz, 1), 9)
    return np.tanh(y * kz)
def uydur(x, h, a):
    K = np.zeros_like(np.array(h['dB'])); y = x
    for i in range(9): f, w = fark(y, h); K = np.clip(K + f * w * .75, -40, 26); K -= max(0, np.median(K)); y = dolgun(suz(x, K), a['d'])
    n = len(y); t = np.arange(n) / SR; return y * np.clip((a['t'] - t) / (a['t'] * .25), 0, 1)
def olcu(x, h): f, w = fark(x, h); return float(np.sqrt((f ** 2 * w).sum() / w.sum()))
def kur(ad, a, j):
    r = np.random.default_rng(abs(hash(ad)) % 1 + sum(map(ord, ad)) * 7 + j); n = int(a['t'] * SR); x = np.zeros(n)
    for kay, h, p in a['k']:
        cs = [kay, *[f'{kay}_{q}' for q in (2, 3) if os.path.exists(f'{D}/{kay}_{q}.mp3')]]; y = hiz(oku(cs[j % len(cs)]), h * (1 + r.uniform(-.012, .012))); y = y / np.sqrt((y[:int(.08 * SR)] ** 2).mean()) * p; m = min(n, len(y)); x[:m] += y[:m]
    for f, db in a['e']: x = tepe(x, f, db)
    x = sz(x, 'highpass', 95, 2);   # telefon hoparlörü 150 Hz altını veremez: oradaki güç, duyulan sesi kısar
    x /= np.sqrt((x[:int(.08 * SR)] ** 2).mean()); t = np.arange(n) / SR
    zarf = np.where(t < .022, 1, np.exp(-(t - .022) / a['s'])) + .035 * np.exp(-t / .30); kuru = x * zarf; f0, f1, gs, gp = a['g']; f0 *= 1.45; f1 *= 1.75; fr = f1 + (f0 - f1) * np.exp(-t / (gs * .55)); gogus = np.sin(2 * np.pi * np.cumsum(fr) / SR) * np.exp(-t / gs) * np.clip(t / .0025, 0, 1) * gp * 1.75
    cat = sz(r.normal(size=n), 'highpass', 2600, 2) * np.exp(-t / .0032) * a['c'] * 3.4; y = kuru + gogus + cat; y /= np.abs(y).max(); kz = a['d']
    for _ in range(12):   # bütün silahlar aynı dolgunlukta duyulur
        q = np.tanh(y * kz); kz *= (.52 / np.sqrt(np.convolve(q ** 2, np.ones(441) / 441, 'same').max())) ** .8; kz = min(max(kz, 1), 9)
    y = np.tanh(y * kz); y = sz(y, 'lowpass', a['lp'], 2) + mekanizma(ad, n, r); y += yanki(y, n, r, a['y'], min(a['t'], 1.6)); y *= np.clip((a['t'] - t) / (a['t'] * .25), 0, 1); return uydur(y, HD[ad], a) if ad in HD else y
def yaz(ad, x, tp=.97):
    x = x / np.abs(x).max() * tp; subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', '1', '-i', 'pipe:0', '-c:a', 'libmp3lame', '-b:a', '128k', f'{D}/{ad}.mp3'], input=x.astype('f4').tobytes(), check=True)
def main():
    for a in T.values():
        for k, _, _ in a['k']:
            for q in ('', '_2', '_3'):
                if os.path.exists(f'{D}/{k}{q}.mp3'): oku(k + q)
    def is_(q): ad, a, j = q; x = kur(ad, a, j); yaz(ad + ('' if j == 0 else f'_{j + 1}'), x); return ad, j, x
    with ThreadPoolExecutor(6) as p: L = list(p.map(is_, [(ad, a, j) for ad, a in T.items() for j in range(a['n'])]))
    for ad, (k, f, py, t) in U.items():
        x = next(x for a, j, x in L if a == k and j == 0); n = int(t * SR); y = np.zeros(n); m = min(n, len(x)); y[:m] = x[:m]; y = sz(y, 'lowpass', f, 2); y += yanki(y / np.abs(y).max(), n, np.random.default_rng(5), py, t); yaz(ad, y * np.clip((t - np.arange(n) / SR) / (t * .3), 0, 1), .92)
    for ad in HD: print(ad, 'örneğe uzaklık %.1f dB' % olcu(next(x for b, j, x in L if b == ad and j == 0), HD[ad]))
if __name__ == '__main__': main()
