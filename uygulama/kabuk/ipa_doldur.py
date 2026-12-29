#!/usr/bin/env python3
"""İmzasız IPA'yı Mac beklemeden hazırlar: daha önce Mac'te derlenmiş uygulama kabuğunun içine yeni oyun dosyalarını koyar.
GitHub çoğu zaman 15 dakikada boş Mac veremiyor ve iş iptal oluyor. Oyunun kendisi web dosyalarıdır; Mac'te derlenen kabuk yalnız
aşağıdaki YEREL listesi değişince değişir. Liste aynıysa eski kabuk kullanılır, değiştiyse IPA Mac'te derlenir.

  ipa_doldur.py bul KLASÖR                          bu depodaki en yeni, kabuğu aynı IPA'yı indirir (gh ve GH_TOKEN ister); yoksa çıkış kodu 3
  ipa_doldur.py doldur ESKİ.ipa www SÜRÜM ÇIKTI.ipa  içini doldurur ve sonucu denetler
"""
import hashlib, json, os, plistlib, struct, subprocess, sys, zipfile

AD = 'SonCephe_iOS_imzasiz'; UYG = 'Payload/App.app/'; PUB = UYG + 'public/'
# kabuğu belirleyen dosyalar: klasör → adlar
YEREL = {'uygulama': ['capacitor.config.json', 'package.json', 'ios_ayarla.sh', 'kaynak'], 'uygulama/yerel': ['ios'], '.github/workflows': ['ios-derle.yml']}


def gh(yol):
    return json.loads(subprocess.run(['gh', 'api', yol], check=True, capture_output=True, text=True).stdout)


def kabuk_kimligi(depo, sha):
    k = {}
    for klasor, adlar in YEREL.items():
        var = {e['name']: e['sha'] for e in gh(f'repos/{depo}/contents/{klasor}?ref={sha}')}
        for a in adlar:
            k[f'{klasor}/{a}'] = var.get(a)
    return k


def bul(hedef):
    depo, sha = os.environ['GITHUB_REPOSITORY'], os.environ['GITHUB_SHA']
    yeni = kabuk_kimligi(depo, sha)
    if None in yeni.values():
        sys.exit(f'kabuk dosyası eksik: {[k for k, v in yeni.items() if v is None]}')
    for a in gh(f'repos/{depo}/actions/artifacts?name={AD}&per_page=20')['artifacts']:
        w = a.get('workflow_run') or {}
        if a['expired'] or not w.get('head_sha') or w.get('head_repository_id') != w.get('repository_id'):
            continue
        eski = kabuk_kimligi(depo, w['head_sha'])
        if eski != yeni:
            print('kabuk farklı:', w['head_sha'][:8], [k for k in yeni if eski[k] != yeni[k]]); continue
        os.makedirs(hedef, exist_ok=True); z = os.path.join(hedef, 'eski.zip')
        with open(z, 'wb') as f:
            subprocess.run(['gh', 'api', f"repos/{depo}/actions/artifacts/{a['id']}/zip"], check=True, stdout=f)
        with zipfile.ZipFile(z) as f:
            f.extract('SON_CEPHE.ipa', hedef)
        os.remove(z); print('kabuk aynı:', w['head_sha'][:8], a['created_at']); return
    print('uygun kabuk yok, IPA Mac\'te derlenecek'); sys.exit(3)


def denetle(ipa, www, surum):
    """Paketin içi www ile birebir aynı mı, kabuk sağlam ve imzasız mı."""
    with zipfile.ZipFile(ipa) as z:
        adlar = z.namelist(); assert len(adlar) == len(set(adlar)), 'aynı ad iki kez'
        p = plistlib.loads(z.read(UYG + 'Info.plist'))
        assert p['CFBundleIdentifier'] == 'com.soncephe.oyun', p['CFBundleIdentifier']
        assert p['CFBundleShortVersionString'] == surum, p['CFBundleShortVersionString']
        ust = z.read(UYG + p['CFBundleExecutable'])[:8]
        assert struct.unpack('<II', ust) == (0xfeedfacf, 0x0100000c), 'arm64 iPhone uygulaması değil'
        assert (z.getinfo(UYG + p['CFBundleExecutable']).external_attr >> 16) & 0o111, 'çalıştırma izni yok'
        assert not any('embedded.mobileprovision' in a or '/_CodeSignature/' in a for a in adlar), 'imza kalıntısı var'
        icte = {a[len(PUB):] for a in adlar if a.startswith(PUB) and not a.endswith('/')}
        n = 0
        for kok, _, L in os.walk(www):
            for f in L:
                y = os.path.join(kok, f); r = os.path.relpath(y, www).replace(os.sep, '/')
                assert hashlib.sha256(z.read(PUB + r)).digest() == hashlib.sha256(open(y, 'rb').read()).digest(), r
                icte.discard(r); n += 1
        assert all(a.startswith('cordova') for a in icte), f'fazla dosya: {sorted(icte)[:5]}'
    print(f'denetim tamam: {n} oyun dosyası birebir aynı, sürüm {surum}, arm64, imzasız, {os.path.getsize(ipa) / 1e6:.1f} MB')


def doldur(eski, www, surum, cikti):
    surum = surum.split('-')[0]
    with zipfile.ZipFile(eski) as e, zipfile.ZipFile(cikti, 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as y:
        ustler = {a[len(PUB):].split('/')[0] for a in e.namelist() if a.startswith(PUB)} - {''}
        yeni = set(os.listdir(www)); kalan = {a for a in ustler if a.startswith('cordova')}
        assert ustler - kalan == yeni, f'paket düzeni değişmiş: {sorted(ustler ^ yeni)}'
        for i in e.infolist():  # izinler ve bağlantılar ZipInfo ile olduğu gibi taşınır
            if i.filename.startswith(PUB) and i.filename != PUB and not i.filename[len(PUB):].startswith('cordova'):
                continue
            v = e.read(i)
            if i.filename == UYG + 'Info.plist':
                p = plistlib.loads(v); p['CFBundleShortVersionString'] = surum; v = plistlib.dumps(p, fmt=plistlib.FMT_BINARY)
            y.writestr(i, v)
        for kok, ds, L in os.walk(www):
            ds.sort()
            for f in sorted(L):
                t = os.path.join(kok, f); y.write(t, PUB + os.path.relpath(t, www).replace(os.sep, '/'))
    denetle(cikti, www, surum)


if __name__ == '__main__':
    if sys.argv[1:2] == ['bul'] and len(sys.argv) == 3:
        bul(sys.argv[2])
    elif sys.argv[1:2] == ['doldur'] and len(sys.argv) == 6:
        doldur(*sys.argv[2:])
    else:
        sys.exit(__doc__)
