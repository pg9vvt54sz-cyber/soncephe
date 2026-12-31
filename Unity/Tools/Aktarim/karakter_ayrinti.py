"""SON CEPHE – karakter üniformalarının asıl ayrıntısı (dikiş, cep, yelek, kumaş) geri gelir; v65'te tek renge boyanmıştı (kullanıcının isteği, 31.12.2026: "karakterler net olsun").
karakter_ayrinti.py <kaynak klasörü> [Ad…]   kaynak: ktx_coz.mjs'nin PNG'leri + Askim_u.jpg, Erkek_u.jpg (b0030666^:Unity/Assets/SonCephe/Art/Textures/*/…_BaseColor.jpg)
Yerleşim (UV) aynıdır, yalnız renk dosyasının içi değişir; ad ve .meta korunur. Yüz, saç ve ten kaynaktaki gibidir. Göğüs ve koldaki bayrak kaynaktaki gibi kalır.
Kamuflaj yumuşatılır, ışık-gölge ve dikiş keskinleşir. is_karakter.mjs yeniden koşulursa bu da yeniden koşulmalıdır."""
import sys, os
import numpy as np
from PIL import Image, ImageFilter
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/SonCephe/Art/Web/Dokular/')
# ad: kaynak, hedef, kumaşın orta parlaklığı (sRGB 0–1; 0: dokunma), renk yumuşatma
T = {'Ahu': ('Ahu_0.png', '995431ed392f626f', .305, .35), 'Ali': ('Erkek_u.jpg', 'f0cb952ddaad6ba3', .305, .35), 'Askim': ('Askim_u.jpg', '03e5fd5bdb262721', .305, .35), 'Aysun': ('Aysun_0.png', '5e1e26fae445ff7c', .305, .35),
     'Kumru': ('Kumru_0.png', '58ef47be1728be6a', .305, .35), 'Can': ('45ed1f1fd220e5ce_Renk.jpg', '066add21504df89b', 0, 0), 'Elif': ('Elif_1.png', '9825dd2bb8e9f2e6', 0, 0)}
LUM = np.array([.299, .587, .114])

def bul(a, r): return np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype('u1')).filter(ImageFilter.GaussianBlur(r)), float) / 255
def yap(ad, K):
    kay, hed, orta, yum = T[ad]; yol = D + hed + '_Renk.jpg'; f = os.path.join(K, kay); f = f if os.path.exists(f) else D + kay
    a = np.asarray(Image.open(f).convert('RGB').resize((2048, 2048), Image.LANCZOS), float) / 255; l = a @ LUM; r, g, b = a[..., 0], a[..., 1], a[..., 2]
    if orta:
        ten = np.clip((r / np.maximum(g, .02) - 1.22) / .12, 0, 1) * np.clip((r - .25) / .1, 0, 1)
        ortu = np.clip((np.abs(a - l[..., None]).max(2) - .012) / .02, 0, 1) * (l > .06) * (b < r + .01); kum = np.clip(ortu * (1 - ten), 0, 1); m = bul(np.repeat(kum[..., None], 3, 2), 1.2)[..., :1]
        sec = (kum > .9) & (l > .12); ort = np.median(a[sec], 0); om = ort @ LUM; k = a.copy()
        kl = (k @ LUM)[..., None]; k = k * (1 - yum) + (ort / om) * kl * yum                       # kamuflajın renk farkı azalır
        ge = bul(k, 26); k = k + (ort * (ge @ LUM)[..., None] / om - ge) * .25                       # büyük lekeler yumuşar, dikiş ve kıvrım kalır
        k = np.clip(k, 1e-4, 1); us = np.log(orta) / np.log(max(.05, np.median((k @ LUM)[sec]))); k = k * ((k @ LUM)[..., None] ** (us - 1)); a = a * (1 - m) + k * m
    if ad == 'Elif':   # dizlerdeki kızarıklık turuncu leke gibi duruyordu: ten doygunluğu sınırlanır
        r, g, b = a[..., 0], a[..., 1], a[..., 2]; q = (r > .3) & (r > 1.5 * g) & (b < g * 1.05); a = a.copy(); a[..., 1] = np.where(q, r / (1.5 + .25 * np.clip(r / np.maximum(g, .02) - 1.5, 0, .3)), g); a[..., 2] = np.where(q, b + (a[..., 1] - g) * .85, b)
    a = a + .75 * (a - bul(a, 1.1)) + .22 * (a - bul(a, 7.0)); Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype('u1')).save(yol, quality=90, subsampling=0, optimize=True); print(ad, os.path.getsize(yol) // 1024, 'KB')
if __name__ == '__main__':
    for ad in sys.argv[2:] or T: yap(ad, sys.argv[1])
