#!/usr/bin/env python3
"""Örnek bir silah kaydının tınısını sayılara döker: her frekans bandının atış boyunca gücü (dB). Kaydın kendisi alınmaz ve depoya konmaz; ses_silah.py kendi CC0 kayıtlarımızı bu sayılara oturtur.
  python3 ses_olc.py ates_m416=kayit1.wav ates_akm=kayit2.wav …   →  ses_hedef.json (numpy, scipy)"""
import json, os, subprocess, sys, numpy as np
from scipy import signal as S
SR = 44100; HOP = 220; WIN = 512; YER = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'ses_hedef.json')
KEN = np.geomspace(70, 15500, 23); ORTA = np.sqrt(KEN[1:] * KEN[:-1]); ZAMAN = np.array([0, 10, 20, 35, 50, 70, 95, 130, 180, 250, 350, 500, 700, 950, 1300]) / 1000.
_F = np.fft.rfftfreq(2048, 1 / SR); _M = np.stack([np.clip(1 - np.abs(np.log(np.maximum(_F, 1) / o)) / np.log(KEN[1] / KEN[0]), 0, 1) for o in ORTA])
def guc(x, i, n):
    """i. örnekteki atıştan başlayarak n kare: (bant, kare) güç."""
    p = np.pad(x, (WIN, WIN + n * HOP)); w = np.hanning(WIN); k = np.stack([p[WIN + i + j * HOP - WIN // 4:][:WIN] * w for j in range(n)]); return _M @ (np.abs(np.fft.rfft(k, 2048)) ** 2).T
def izgara(G, son):
    """Karelerden seyrek zaman ızgarasına (dB). son: ölçülebilen süre (sn)."""
    t = np.arange(G.shape[1]) * HOP / SR; z = ZAMAN[ZAMAN <= son]; s = np.maximum(.0025, z * .12); a = np.exp(-.5 * ((t[None] - z[:, None]) / s[:, None]) ** 2); a /= a.sum(1, keepdims=True); return 10 * np.log10(G @ a.T + 1e-12), z
def atislar(x):
    h = S.sosfilt(S.butter(2, 1500, 'highpass', fs=SR, output='sos'), x); e = np.sqrt(np.convolve(h ** 2, np.ones(200) / 200, 'same'))[::HOP // 2]; le = np.log(e + .006); d = np.maximum(0, le[3:] - le[:-3]); p, _ = S.find_peaks(d, height=max(.28, d.max() * .3), distance=24); r = []
    for q in p:   # tepe, atışın ön kenarına çekilir
        a = max(0, (q - 4) * HOP // 2); b = a + 900; w = np.abs(h[a:b]); i = a + int(np.argmax(w > w.max() * .35)); r.append(i)
    return np.array(r)
def olc(x):
    x = x / np.abs(x).max(); P = atislar(x); g = np.array([np.sqrt((x[i:i + 1800] ** 2).mean()) for i in P]); L = S.sosfilt(S.butter(2, 350, 'lowpass', fs=SR, output='sos'), x); l = np.array([np.sqrt((L[i:i + 1800] ** 2).mean()) for i in P]); C = P[l <= l.max() * .3]; P = P[(g > np.median(g) * .72) & (l > l.max() * .3)]   # açılıştaki kısık bölüm ve sürgü tıkırtısı atış sayılmaz
    ar = np.diff(np.r_[P, len(x)]) / SR; tek = len(P) < 4 or np.sort(ar)[-1] > .6 and len(P) < 8; I = float(np.median(ar[:-1])) if len(P) > 3 else 0.; uz = ar >= .19; U = []
    if tek and len(P) < 4: U = []; I = 0.
    if not U and tek and len(P) < 4:
        for q in P: s = min([c for c in np.r_[P, C, len(x)] if c > q + .3 * SR]); U.append((q, min((s - q) / SR, .95)))
        U = [max(U, key=lambda u: u[1])]
    else: U = [(p, a) for p, a in zip(P, ar) if a > .055]
    G = np.full((len(U), len(ORTA), len(ZAMAN)), np.nan)
    for k, (p, a) in enumerate(U): z_, z = izgara(guc(x, p, int(min(a, 1.5) * SR / HOP) + 1), a - .012); G[k, :, :len(z)] = z_
    var = np.isfinite(G[:, 0]).sum(0) >= (1 if len(U) < 4 else 2); D = np.nanmedian(G[:, :, var], 0); return dict(ara=round(I, 4), dB=np.round(D - D.max(), 1).tolist(), n=len(U))
def yukle(f): return np.frombuffer(subprocess.run(['ffmpeg', '-v', 'error', '-i', f, '-vn', '-ac', '1', '-ar', str(SR), '-f', 'f32le', 'pipe:1'], capture_output=True, check=True).stdout, 'f4').astype(float)
if __name__ == '__main__':
    H = json.load(open(YER)) if os.path.exists(YER) else {}
    for a in sys.argv[1:]: ad, f = a.split('=', 1); H[ad] = olc(yukle(f)); print(ad, 'atış', H[ad]['n'], 'ara', H[ad]['ara'], 'ölçülen süre', ZAMAN[len(H[ad]['dB'][0]) - 1])
    json.dump(H, open(YER, 'w'), separators=(',', ':'))
