#!/usr/bin/env python3
"""Web'in yazı tiplerini (web/img/f_*.woff2: Barlow, Barlow Condensed, Oswald; hepsi SIL OFL 1.1) Unity'nin okuduğu TTF'e çevirir: latin ve latin-ek dosyaları tek dosyada birleşir.
Çıktı: Resources/Arayuz/Yazi/*.ttf, OFL.txt ve harf genişlikleri (Runtime/Web/Arayuz/Cekirdek/YaziVerisi.cs; yerleşim hesabı Unity'den bağımsız olsun diye).
  pip install fonttools brotli;  SC_WEB=…/web python3 is_yazitipi.py"""
import os, sys, io
if os.environ.get('SC_PY'): sys.path.insert(0, os.environ['SC_PY'])
from fontTools.ttLib import TTFont
from fontTools.merge import Merger, Options
BU = os.path.dirname(os.path.abspath(__file__)); U = os.path.join(BU, '../../Assets/SonCephe'); W = os.environ.get('SC_WEB', os.path.join(BU, '../../../web')) + '/img/'
AD = [('ba500', 'Barlow-500'), ('ba700', 'Barlow-700'), ('bc600', 'BarlowCondensed-600'), ('bc700', 'BarlowCondensed-700'), ('os500', 'Oswald-500'), ('os700', 'Oswald-700')]
HEDEF = U + '/Resources/Arayuz/Yazi'; os.makedirs(HEDEF, exist_ok=True); CM = []; OLCU = []; os.makedirs('/tmp/sc_yazi', exist_ok=True)
for k, ad in AD:
    yol = []
    for ek in ('', 'x'):
        t = TTFont(f'{W}f_{k}{ek}.woff2'); t.flavor = None
        for tab in ('GPOS', 'GSUB', 'GDEF', 'DSIG', 'STAT', 'gasp', 'kern'):
            if tab in t: del t[tab]
        y = f'/tmp/sc_yazi/{k}{ek}.ttf'; t.save(y); yol.append(y)
    o = Options(); o.drop_tables = ['vmtx', 'vhea']; m = Merger(options=o).merge(yol)
    n = m['name']; aile = ad.replace('-', ' ').replace('Condensed', ' Condensed')
    for r in list(n.names):
        if r.nameID in (1, 4, 16): r.string = aile
        elif r.nameID == 6: r.string = ad
        elif r.nameID in (2, 17): r.string = 'Regular'  # her kalınlık ayrı bir Unity Font'u: kalın benzetimi yapılmasın
    m['OS/2'].fsSelection = 0x40; m['head'].macStyle = 0
    b = io.BytesIO(); m.save(b); b = b.getvalue(); y = f'{HEDEF}/{ad}.ttf'
    if not os.path.exists(y) or open(y, 'rb').read() != b: open(y, 'wb').write(b)
    c, h = m.getBestCmap(), m['hmtx']; CM.append({u: h[g][0] for u, g in c.items() if u < 65536}); OLCU.append((ad, m['hhea'].ascent, -m['hhea'].descent)); assert m['head'].unitsPerEm == 1000; print(ad, len(c), len(b))
harf = sorted(set().union(*CM)); ar = []; i = 0
while i < len(harf):
    j = i
    while j + 1 < len(harf) and harf[j + 1] == harf[j] + 1: j += 1
    ar.append((harf[i], harf[j])); i = j + 1
s = '// Unity/Tools/Aktarim/is_yazitipi.py üretir; elle değiştirilmez.\nnamespace SonCephe.Web.Arayuz\n{\n    /// <summary>Yazı tiplerinin harf genişlikleri (1000 birim em). Sıra: YaziTipi.</summary>\n    static class YaziVerisi\n    {\n'
s += '        public static readonly string[] Ad = { ' + ', '.join(f'"{a[0]}"' for a in OLCU) + ' };\n        public static readonly short[] Ust = { ' + ', '.join(str(a[1]) for a in OLCU) + ' }, Alt = { ' + ', '.join(str(a[2]) for a in OLCU) + ' };\n'
s += '        /// <summary>Harf aralıkları (ilk, son); genişlikler bu sırayla dizilidir. 0: yazı tipinde yok.</summary>\n        public static readonly ushort[] Aralik = { ' + ', '.join(f'{a}, {b}' for a, b in ar) + ' };\n        public static readonly short[][] En =\n        {\n'
s += ',\n'.join('            new short[] { ' + ','.join(str(c.get(u, 0)) for u in harf) + ' }' for c in CM) + '\n        };\n    }\n}\n'
y = U + '/Scripts/Runtime/Web/Arayuz/Cekirdek'; os.makedirs(y, exist_ok=True); open(y + '/YaziVerisi.cs', 'w').write(s); print(len(harf), 'harf')
