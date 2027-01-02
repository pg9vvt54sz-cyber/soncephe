#!/usr/bin/env python3
"""Çizimlerdeki hareketleri Art/Web/Klip/*.glb içine yazar: uret.py [dosya…]  (numpy yeter; kaynak duruşlar hareketler.py)"""
import sys
from poz import *; import hareketler as HR
for d, ad in HR.DOSYA.items():
    if len(sys.argv) > 1 and d not in sys.argv[1:]: continue
    yeni = {}
    for a in ad: x, h, q, *_ = HR.KLIP[a](); yeni[a] = (x, h, q)
    yaz(d, yeni, HR.DONGU); print(d, ', '.join(f'{a} {v[0][-1]:.3f} sn' for a, v in yeni.items()))
# yatma ve kalkmanın yükselme eğrileri (kalçanın yüksekliği): kamera ve hız bunları okur
import re; f = UN + '/Assets/SonCephe/Scripts/Runtime/Web/Hareket/HareketVeri.cs'; s = open(f).read()
for a in HR.DOSYA['yat']: h = HR.KLIP[a]()[1][:, 1]; u, d = (h[-1], h[0]) if a[:3] == 'Yat' else (h[0], h[-1]); e = np.clip((h - u) / (d - u), 0, 1); e = np.minimum.accumulate(np.minimum(e, .5 + .5*np.cos(np.pi*np.linspace(0, 1, len(e))))) if a == 'YatCom' else e; s, n = re.subn(r'(double\[\] ' + a + r' = \{ )[^}]*\}', lambda m: m[1] + ', '.join(f'{v:.5g}' for v in e) + ' }', s); assert n == 1
open(f, 'w').write(s)
