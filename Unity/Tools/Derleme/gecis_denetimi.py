#!/usr/bin/env python3
"""Geçiş listesi web oyununu eksiksiz kapsıyor mu? Hiçbir dosyayı değiştirmez.
Web ve sunucu kaynak dosyalarından Belgeler/GECIS_LISTESI.md'de `adı` geçmeyenleri ve listeden sonra çıkan web sürümlerini yazar.
  git fetch origin claude/oyun && python3 Unity/Tools/Derleme/gecis_denetimi.py   (yeni çekilen FETCH_HEAD ile karşılaştırır; başka kayıt için adını ver)
"""
import os, re, subprocess, sys
KOK = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..'))
DAL = sys.argv[1] if len(sys.argv) > 1 else "FETCH_HEAD"
git = lambda *a: subprocess.run(['git', '-C', KOK, *a], check=True, capture_output=True, text=True).stdout
liste = open(os.path.join(KOK, 'Unity/Belgeler/GECIS_LISTESI.md'), encoding='utf-8').read()
bolum13 = liste.index('## 13. Sunucu'); son13 = liste.index('## 14.')
var = {False: set(re.findall(r'`([\w-]+)`', liste[:bolum13] + liste[son13:])), True: set(re.findall(r'`([\w-]+)`', liste[bolum13:son13]))}
eksik, sayi = [], 0
for klasor in ('Gelistirme/WebOyun', 'web', 'sunucu'):
    adlar = {f[:-3] for f in (y.rsplit('/', 1)[-1] for y in git('ls-tree', '--name-only', DAL, klasor + '/').split('\n')) if f.endswith('.js')}
    adlar = {a for a in adlar if not a.endswith('_v17')}  # eski yedek kopyalar
    sayi += len(adlar); eksik += [f'{klasor}/{a}.js' for a in sorted(adlar - var[klasor == 'sunucu'])]
for e in eksik: print('listede yok:', e)
temel = re.search(r'İncelenen web sürümü: \*\*[^*]+\*\* \(`([0-9a-f]+)`', liste)[1]
yeni = git('log', '--format=%h %s', f'{temel}..{DAL}').strip()
if yeni: print('Listeden sonra çıkan web sürümleri (incelenmeli):\n' + yeni)
print(f'{sayi} kaynak dosya, {len(eksik)} eksik, {len(yeni.splitlines())} incelenmemiş web kaydı')
sys.exit(1 if eksik or yeni else 0)
