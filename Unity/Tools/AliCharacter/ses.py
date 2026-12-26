# Ali sesleri: web/s içindeki lisanslı kayıtları alır, döngüleri dikişsiz OGG yapar, kaydı olmayan su seslerini üretir ve LISANS.md yazar.
# Kullanım (depo kökünden): python -B Unity/Tools/AliCharacter/ses.py      (numpy + ffmpeg gerekir)
import re, shutil, subprocess, sys, wave, os, tempfile
import numpy as np
W = 'web/s/'; C = 'Unity/Assets/AliCharacter/Audio/'; T = open('Unity/Assets/AliCharacter/Scripts/Logic/AliSoundTable.cs').read(); SR = 44100; os.makedirs(C, exist_ok=True)
tek, dongu = [], re.findall(r'L\(AliSound\.\w+, [\d.]+f, [\d.]+f, "(\w+)"\)', T)
for v in re.findall(r'S\(AliSound\.\w+, [^;]*;', T):
    m = re.search(r'([NM])\("(\w+)", (\d)\)', v)
    if m: tek += [f'{m[2]}_{i}' if m[1] == 'N' or i > 1 else m[2] for i in range(1, int(m[3]) + 1)]
    else: tek += re.findall(r'"(\w+)"', v)
def ff(*a): subprocess.run(['ffmpeg', '-v', 'error', '-y', *a], check=True)
def yaz(x, ad, uz):
    x = np.clip(x / abs(x).max() * .8, -1, 1); f = tempfile.mktemp('.wav'); w = wave.open(f, 'w'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((x * 32767).astype(np.int16).tobytes()); w.close()
    ff('-i', f, *(['-c:a', 'libvorbis', '-q:a', '5'] if uz == '.ogg' else ['-c:a', 'libmp3lame', '-b:a', '112k']), '-map_metadata', '-1', C + ad + uz); os.remove(f)
R = np.random.default_rng(7)
def bant(x, lo, hi):
    F = np.fft.rfft(x); f = np.fft.rfftfreq(len(x), 1 / SR); F *= 1 / (1 + (lo / np.maximum(f, 1)) ** 6) / (1 + (f / hi) ** 6); return np.fft.irfft(F, len(x))
def kabarcik(n, adet, lo, hi, guc, tur=False):          # yükselen perdeli kısa sönümlü tonlar: gerçek kabarcık böyle öter
    y = np.zeros(n)
    for _ in range(adet):
        d = R.uniform(.02, .09); k = int(d * SR); t = np.arange(k) / SR; f = np.exp(R.uniform(np.log(lo), np.log(hi))); s = np.sin(2 * np.pi * (f * t + f * R.uniform(.5, 2.5) * t * t)) * np.exp(-t * 5 / d) * np.minimum(1, t / .002) * R.uniform(.2, 1) * guc
        p = R.integers(0, n if tur else max(1, n - k)); y[(p + np.arange(k)) % n] += s
    return y
def zarf(n, a, k): t = np.arange(n) / SR; return np.minimum(1, t / a) * np.exp(-t * k)
def uret(ad):
    if ad == 'su_sicrama': n = int(1.3 * SR); g = R.standard_normal(n); return bant(g, 90, 900) * zarf(n, .008, 7) * 1.6 + bant(g[::-1], 900, 7000) * zarf(n, .03, 4.5) * .8 + kabarcik(n, 70, 350, 1600, .16) * zarf(n, .15, 1.6)
    if ad.startswith('su_kulac'): n = int(.75 * SR); t = np.arange(n) / n; return bant(R.standard_normal(n), 250, 3200) * np.sin(np.pi * t ** .6) ** 2 + kabarcik(n, 26, 400, 1500, .12) * np.sin(np.pi * t)
    if ad == 'su_alti': n = 7 * SR; return bant(R.standard_normal(n), 40, 260) * 1.2 + kabarcik(n, 60, 220, 900, .22, True)      # FFT süzgeci çevrimsel olduğundan dikiş yok
def main():
    for f in os.listdir(C):
        if f.endswith(('.mp3', '.ogg')) and f.rsplit('.', 1)[0] not in tek + dongu: sys.exit('Tabloda olmayan dosya: ' + f)
    uretim = []
    for a in tek:
        if a == 'fisek_tak': ff('-i', W + 'sarjor_pompali.mp3', '-t', '0.66', '-af', 'afade=t=out:st=0.6:d=0.06', '-c:a', 'libmp3lame', '-b:a', '112k', '-map_metadata', '-1', C + a + '.mp3')
        elif os.path.exists(W + a + '.mp3'): shutil.copyfile(W + a + '.mp3', C + a + '.mp3')
        else: yaz(uret(a), a, '.mp3'); uretim.append(a)
    for a in dongu:
        if os.path.exists(W + a + '.mp3'): ff('-i', W + a + '.mp3', '-c:a', 'libvorbis', '-q:a', '5', '-map_metadata', '-1', C + a + '.ogg')
        else: yaz(uret(a), a, '.ogg'); uretim.append(a)
    # lisans satırları: sonraki tablo öncekini geçersiz kılar
    satir = {}
    for l in open(W + 'SES_LISANS_EK.md').read().split('\n') + ['']:
        h = [x.strip() for x in l.strip('|').split('|')]
        if len(h) < 6 or not l.startswith('|'): continue
        for p in re.split(r'[;/]| ve ', re.sub(r'\(.*?\)', '', h[0])):
            q = [x.strip() for x in p.split(',')]; kok = q[0]; m = re.match(r'(\w+?)(\d)\.\.(\d)$', kok); adlar = [m[1] + str(i) for i in range(int(m[2]), int(m[3]) + 1)] if m else [kok] + [kok + x for x in q[1:] if x.startswith('_')]
            for ad in adlar: satir[ad] = h
    s1 = open(W + 'SES_LISANS.md').read(); out, yok, by = [], [], set()
    for a in tek + dongu:
        k = 'sarjor_pompali' if a == 'fisek_tak' else a
        if a in uretim: out.append(f'| {a} | Bu proje için kodla üretildi (kayıt değil) | – | özgün | |'); continue
        if k in satir: h = satir[k]; out.append(f'| {a} | {h[2]} | {h[3]} | {h[5]} | {h[4]} |'); by.add(h[5])
        elif re.search(r'\b' + k + r'(\.mp3)?\b', s1): out.append(f'| {a} | The Free Firearm Sound Library | Ben Jaszczak, Brian Nelson, Kevin Heras, Matthew Nanney | CC0 1.0 | https://github.com/buddingmonkey/FreeFirearmsSFXLibrary |')
        else: yok.append(a)
    zor = [l for l in open(W + 'SES_LISANS_EK.md').read().split('\n') if l.startswith('- "') and any(x in l for x in ('Oculus Audio', 'Super Foley', 'Footsteps on', 'tire squeal', 'Airplane Prop'))]
    open(C + 'LISANS.md', 'w').write('# Ses kaynakları\n\nKayıtlar oyunun web sürümünden alındı; kırpma, süzme ve katmanlama bilgisi `web/s/SES_LISANS_EK.md` içindedir. Döngüler burada OGG\'ye çevrildi, `fisek_tak` sarjor_pompali kaydının ilk 0,66 saniyesidir.\n\n| Dosya | Kaynak | Yapan | Lisans | Adres |\n|---|---|---|---|---|\n' + '\n'.join(out) + '\n\n## Oyunda gösterilmesi zorunlu atıflar (CC BY)\n\n' + '\n'.join(zor) + '\n')
    print(len(tek), 'tek', len(dongu), 'döngü; üretilen', uretim, '; LİSANSI BULUNAMAYAN', yok, '; zorunlu atıf', len(zor)); print(by)
if __name__ == '__main__': main()
