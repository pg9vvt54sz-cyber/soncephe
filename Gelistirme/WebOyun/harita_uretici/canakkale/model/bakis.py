# bakis.py cikti.jpg modul[,modul] Ad[:lod][@kam x,y,z>hx,hy,hz] ... : parçaları ayrı karelerde çizer
import sys, importlib
from ciz import *
from parca import yerles
mods = [importlib.import_module(m) for m in sys.argv[2].split(',')]; K = {}
for m in mods: K.update({k: (m, k) for k in m.KITLER})
im = []
for a in sys.argv[3:]:
    a, kam = (a.split('@') + [None])[:2]; ad, d = (a.split(':') + ['0'])[:2]; m = K[ad][0]; B = m.pis(ad, int(d)); L = yerles(B); X = B[0]; mn, mx = X.min(0), X.max(0); o = (mn + mx) / 2; r = np.linalg.norm(mx - mn) / 2
    if kam: k, h = [A([float(q) for q in w.split(',')]) for w in kam.split('>')]
    else: h = o; k = o + birim(A([.55, .38, 1.])) * r * 3.1
    im.append(ciz(L, k, h, 640, 480, 40, gunes=(.45, .6, .7), zemin=min(0, mn[1]) if m.KITLER[ad]['bilgi'].get('zeminsiz') is None else None, zr=(.50, .42, .33))); print(ad, d, len(X) // 3, 'boy', np.round(mx - mn, 2), 'min', np.round(mn, 2))
n = len(im); s = min(n, 3); im2 = Image.new('RGB', (640 * s, 480 * ((n + s - 1) // s))); [im2.paste(q, (i % s * 640, i // s * 480)) for i, q in enumerate(im)]; im2.save(f'{KOK}/../g/{sys.argv[1]}', quality=88)
