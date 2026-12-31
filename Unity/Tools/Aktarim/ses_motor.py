#!/usr/bin/env python3
"""Motor döngüleri telefonda boğuk çıkmasın: kayıtlar gerçek (CC0, SES_LISANS_EK.md), güçleri telefon hoparlörünün veremediği 250 Hz altındaydı. Üst harmonikler açılır, bas dengelenir; döngünün ucu bozulmaz (halka süzgeç).
arac_yol.wav (lastik ve rüzgâr) kendi üretimimizdir. Kaynak: TEMEL kaydı. ffmpeg ister."""
import os, subprocess, io, numpy as np
from scipy.io import wavfile
from ses_silah import D, KOK, TEMEL, oku, SR
B = np.array([45, 90, 160, 250, 420, 700, 1200, 2000, 3500, 6000, 10000.])   # bant ortaları
H = {'araba': [-11, -5, -2, 0, -1, -3, -6, -9, -14, -20, -30], 'spor': [-14, -7, -3, 0, 0, -1, -3, -6, -10, -16, -26], 'moto': [-14, -7, -3, 0, 0, -1, -3, -5, -10, -16, -26], 'agir': [-6, -2, 0, 0, -2, -4, -7, -10, -15, -22, -32]}
def halka(x, sr, hedef, guc):
    x = x - x.mean(); x = x / np.sqrt((x ** 2).mean()); n = len(x); y = np.tanh(x * guc) + .35 * np.tanh(np.abs(x) * guc * .8) * np.sign(np.roll(x, 7)) ; y -= y.mean(); F = np.fft.rfft(y); f = np.fft.rfftfreq(n, 1 / sr); P = np.abs(F) ** 2; g = []
    for i, m in enumerate(B): a, b = m / 1.4, m * 1.4; e = 10 * np.log10(P[(f >= a) & (f < b)].sum() + 1e-9); g.append(hedef[i] - e)
    g = np.array(g); g = np.clip(g - g.max(), -60, 0); g = np.maximum(g, np.median(g) - 26); G = np.interp(np.log(np.maximum(f, 20)), np.log(B), g); G[f > sr * .45] -= 40; y = np.fft.irfft(F * 10 ** (G / 20), n); y /= np.sqrt((y ** 2).mean()); y = np.tanh(y * .24 * 1.6) / 1.0; return y / max(np.abs(y).max() / .82, 1e-9)
def main():
    for ad in [f'{a}{i}' for a, k in (('araba', 4), ('spor', 4), ('moto', 3), ('agir', 3)) for i in range(k)] + ['_sipertankimg']:
        dos = 'motor' + ('_' if ad[0] != '_' else '') + ad + '.wav'; h = subprocess.run(['git', '-C', KOK, 'show', f'{TEMEL}:Unity/Assets/SonCephe/Art/Web/Ses/{dos}'], capture_output=True, check=True).stdout; sr, x = wavfile.read(io.BytesIO(h)); x = x.astype(float) / 32768; aile = 'agir' if ad[0] == '_' else ad[:-1]; y = halka(x, sr, np.array(H[aile], float), 1.5); y *= .17 / np.sqrt((y ** 2).mean()); y = np.clip(y, -.95, .95); wavfile.write(f'{D}/{dos}', sr, (y * 32767).astype('i2'))
    h = oku('siper_motor'); y = halka(h, SR, np.array(H['agir'], float), 1.4); y *= .20 / np.sqrt((y ** 2).mean()); subprocess.run(['ffmpeg', '-v', 'error', '-y', '-f', 'f32le', '-ar', str(SR), '-ac', '1', '-i', 'pipe:0', '-c:a', 'libmp3lame', '-b:a', '128k', f'{D}/siper_motor.mp3'], input=np.clip(y, -.95, .95).astype('f4').tobytes(), check=True)
    sr = 32000; n = sr * 4; r = np.random.default_rng(3); f = np.fft.rfftfreq(n, 1 / sr); F = np.fft.rfft(r.normal(size=n)); g = 1 / np.maximum(f, 60) ** .75 * (f > 70) * np.exp(-(f / 5200) ** 2) * (1 + 1.6 * np.exp(-((f - 620) / 260) ** 2) + .8 * np.exp(-((f - 1500) / 500) ** 2)); y = np.fft.irfft(F * g, n); t = np.arange(n) / n * 2 * np.pi; y *= 1 + .10 * np.sin(3 * t) + .07 * np.sin(11 * t + 1); y *= .16 / np.sqrt((y ** 2).mean()); wavfile.write(f'{D}/arac_yol.wav', sr, (np.clip(y, -.95, .95) * 32767).astype('i2'))
if __name__ == '__main__': main()
