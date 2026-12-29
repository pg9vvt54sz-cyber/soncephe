#!/usr/bin/env python3
"""Assets altındaki eksik .meta dosyalarını üretir. VAR OLAN .meta'ya ASLA dokunmaz (GUID'ler korunur).

GUID yoldan türetilir (md5): kim çalıştırırsa çalıştırsın aynı dosya aynı GUID'i alır, bulut derlemeleri arasında başvurular kopmaz.
Model, doku ve seslerde yalnız GUID yazılır; içe aktarma ayarlarını Unity ve projenin AssetPostprocessor'ları tamamlar.
  python3 meta_uret.py            eksikleri üret
  python3 meta_uret.py --denetle  yalnız denetle (eksik, yinelenen ya da sahipsiz varsa çıkış kodu 1)
"""
import os, re, sys, hashlib
KOK = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')); os.chdir(KOK)
SON = '  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
CS = 'MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n' + SON


def govde(yol):
    if os.path.isdir(yol): return 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n' + SON
    u = os.path.splitext(yol)[1].lower()
    if u == '.cs': return CS
    if u in ('.asmdef', '.asmref'): return 'AssemblyDefinitionImporter:\n  externalObjects: {}\n' + SON
    if u in ('.json', '.txt', '.md', '.xml', '.csv'): return 'TextScriptImporter:\n  externalObjects: {}\n' + SON
    if u in ('.fbx', '.png', '.jpg', '.jpeg', '.tga', '.wav', '.ogg', '.mp3'): return ''
    if u in ('.asset', '.mat', '.controller'): return 'NativeFormatImporter:\n  externalObjects: {}\n  mainObjectFileID: 0\n' + SON
    return 'DefaultImporter:\n  externalObjects: {}\n' + SON


gizli = lambda ad: ad.startswith('.') or ad.endswith('~') or ad.lower() == 'cvs'
varlik, meta = [], []
for d, alt, fs in os.walk('Assets'):
    alt[:] = sorted(a for a in alt if not gizli(a))
    varlik += [os.path.join(d, a) for a in alt] + [os.path.join(d, f) for f in fs if not gizli(f) and not f.endswith('.meta')]
    meta += [os.path.join(d, f) for f in fs if f.endswith('.meta')]
guid = {}
kotu = 0
for m in sorted(meta):
    g = re.search(r'(?m)^guid: ([0-9a-f]{32})\s*$', open(m, encoding='utf-8').read())
    if not g: print('GUID okunamadı:', m); kotu += 1; continue
    if g[1] in guid: print('YİNELENEN GUID:', m, guid[g[1]]); kotu += 1
    guid[g[1]] = m
    if not os.path.exists(m[:-5]): print('sahipsiz meta:', m); kotu += 1
eksik = sorted(v for v in varlik if not os.path.exists(v + '.meta'))
if '--denetle' in sys.argv:
    for v in eksik[:20]: print('meta yok:', v)
    print(f'{len(varlik)} varlık, {len(meta)} meta, {len(eksik)} eksik, {kotu} sorun'); sys.exit(1 if eksik or kotu else 0)
for v in eksik:
    g = hashlib.md5(('SonCephe/' + v.replace(os.sep, '/')).encode()).hexdigest()
    if g in guid: sys.exit('GUID çakışması: ' + v)
    guid[g] = v
    with open(v + '.meta', 'w', encoding='utf-8', newline='\n') as f: f.write(f'fileFormatVersion: 2\nguid: {g}\n' + govde(v))
print(f'{len(eksik)} meta üretildi, {len(meta)} mevcut meta olduğu gibi kaldı'); sys.exit(1 if kotu else 0)
