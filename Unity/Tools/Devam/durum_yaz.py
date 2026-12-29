#!/usr/bin/env python3
"""ILERLEME.md'deki kol tablosunu git'ten yeniler: son commit, değişen dosya, son ara kayıt.  durum_yaz.py [S klasörü]"""
import subprocess as sp, sys, os, re, datetime
D = sp.run(['git', 'rev-parse', '--show-toplevel'], capture_output=True, text=True).stdout.strip(); P = D + '/Unity/Belgeler/ILERLEME.md'; S = sys.argv[1] if len(sys.argv) > 1 else ''
def g(*a): return sp.run(['git', '-C', D, *a], capture_output=True, text=True).stdout.strip()
KAPSAM = {'insa': 'Bulut derleme zinciri incelemesi', 'acilis': 'İlk açılış ve Eğitim yolu incelemesi', 'doku': 'Araç lastiği kabartması düzeltmesi', 'karakter': 'Karakterler, kıyafetler, kumaş, köpek', 'harita': 'Beş harita ve sunucuyla aynı çarpışma', 'catisma': 'Ateş, hasar, bomba, eşya, efekt', 'surus': 'Araç, uçak, paraşüt, ağır silah',
          'lobi': 'Arayüz çekirdeği, giriş, lobi, envanter, RP', 'hud': 'Maç içi göstergeler ve ekranlar', 'agtest': 'Bomba araştırması, ağ testleri, LiveKit', 'oyun': 'Sahne bağlantıları ve bütün akış'}
BITEN = open(D + '/Unity/Tools/Devam/biten.txt').read().split()
sat = []
for r in g('for-each-ref', '--format=%(refname:short)', 'refs/remotes/origin/calisma/').split():
    k = r.split('/')[-1]
    if k in BITEN: sat.append(f'| {k} | {KAPSAM.get(k, "")} | Birleşti | | | |'); continue
    dal = 'is/' + k if g('rev-parse', '-q', '--verify', 'is/' + k) else r
    bitti = sp.run(['git', '-C', D, 'merge-base', '--is-ancestor', dal, 'HEAD']).returncode == 0 and not os.path.isdir(f'{S}/is/{k}')
    kok = g('merge-base', dal, 'HEAD'); son = g('log', '--no-merges', '-1', '--format=%h %s', kok + '..' + dal); ds = g('diff', '--name-only', kok, r).split('\n'); ds = [x for x in ds if x]
    kl = {}
    for x in ds:
        m = re.match(r'Unity/(?:Assets/SonCephe/(?:Scripts/(?:Runtime/Web|Runtime|Editor)/|Art/Web/|Art/)?|)([^/]+)', x); a = m[1] if m else x.split('/')[0]; kl[a] = kl.get(a, 0) + 1
    kl = ', '.join(f'{a} ({n})' for a, n in sorted(kl.items(), key=lambda t: -t[1])[:6])
    sat.append(f'| {k} | {KAPSAM.get(k, "")} | {"Birleşti" if bitti else "Sürüyor"} | {son[:110] or "ilk commit bekleniyor"} | {len(ds)}: {kl} | `{g("rev-parse", "--short", r)}` {g("log", "-1", "--format=%cd", "--date=format:%d.%m %H:%M", r)} |')
t = f'Güncelleme: {datetime.datetime.utcnow():%d.%m.%Y %H:%M} UTC, unity-migration `{g("rev-parse", "--short", "HEAD")}` üstünde. Ayrıntı: `git log calisma/<kol>`.\n\n| Kol | Kapsam | Durum | Son commit | Değişen dosyalar | Ara kayıt (calisma/) |\n|---|---|---|---|---|---|\n' + '\n'.join(sat)
s = open(P).read(); s = re.sub(r'(<!-- DURUM -->\n).*?(<!-- /DURUM -->)', lambda m: m[1] + t + '\n' + m[2], s, flags=re.S); open(P, 'w').write(s)
