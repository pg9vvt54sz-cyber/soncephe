#!/usr/bin/env python3
"""Assets altındaki eksik .meta dosyalarını üretir. VAR OLAN .meta'ya ASLA dokunmaz (GUID'ler korunur).

GUID yoldan türetilir (md5): kim çalıştırırsa çalıştırsın aynı dosya aynı GUID'i alır, bulut derlemeleri arasında başvurular kopmaz.
Model ve dokularda içe aktarıcının sürüm numarası ve kaplama şekli de yazılır. Yalnız GUID'li bir .meta'yı Unity "çok eski sürüm" sayıp
yükseltir; bu yükseltme dokuyu Cube şekline, modelin malzemelerini de dış klasöre çevirebilir ("Error assigning CUBE texture to 2D
texture property"). Geri kalan ayarları projenin AssetPostprocessor'ları yazar.
  python3 meta_uret.py            eksikleri üret
  python3 meta_uret.py --tamamla  yalnız GUID içeren doku ve model .meta'larına içe aktarıcı bölümünü ekle (GUID değişmez)
  python3 meta_uret.py --denetle  yalnız denetle (eksik, yinelenen, sahipsiz ya da içe aktarıcısız varsa çıkış kodu 1)
"""
import os, re, sys, hashlib
KOK = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')); os.chdir(KOK)
SON = '  userData: \n  assetBundleName: \n  assetBundleVariant: \n'
CS = 'MonoImporter:\n  externalObjects: {}\n  serializedVersion: 2\n  defaultReferences: []\n  executionOrder: 0\n  icon: {instanceID: 0}\n' + SON

DOKU = ('.png', '.jpg', '.jpeg', '.tga', '.exr', '.psd')


def govde(yol):
    if os.path.isdir(yol): return 'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n' + SON
    u = os.path.splitext(yol)[1].lower()
    if u == '.cs': return CS
    if u in ('.asmdef', '.asmref'): return 'AssemblyDefinitionImporter:\n  externalObjects: {}\n' + SON
    if u in ('.json', '.txt', '.md', '.xml', '.csv', '.bytes'): return 'TextScriptImporter:\n  externalObjects: {}\n' + SON
    if u in DOKU: return 'TextureImporter:\n  externalObjects: {}\n  serializedVersion: 13\n  generateCubemap: 6\n  textureShape: 1\n' + SON
    if u == '.fbx': return 'ModelImporter:\n  serializedVersion: 24200\n  externalObjects: {}\n  materials:\n    materialImportMode: 2\n    materialName: 0\n    materialSearch: 1\n    materialLocation: 1\n' + SON
    if u in ('.wav', '.ogg', '.mp3'): return ''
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
yalin = []   # yalnız GUID'li doku/model
for m in sorted(meta):
    if not m[:-5].lower().endswith(DOKU + ('.fbx',)): continue
    y = open(m, encoding='utf-8').read()
    if 'Importer:' not in y: yalin.append(m)
    elif 'TextureImporter:' in y and re.search(r'(?m)^  textureShape: (?!1\s*$)', y): print('2D olmayan doku:', m); kotu += 1
eksik = sorted(v for v in varlik if not os.path.exists(v + '.meta'))
if '--denetle' in sys.argv:
    for v in eksik[:20]: print('meta yok:', v)
    for m in yalin[:20]: print('içe aktarıcı bölümü yok (meta_uret.py --tamamla):', m)
    print(f'{len(varlik)} varlık, {len(meta)} meta, {len(eksik)} eksik, {len(yalin)} yalın, {kotu} sorun'); sys.exit(1 if eksik or kotu or yalin else 0)
if '--tamamla' in sys.argv:
    for m in yalin:
        y = open(m, encoding='utf-8').read()
        with open(m, 'w', encoding='utf-8', newline='\n') as f: f.write(y.rstrip('\n') + '\n' + govde(m[:-5]))
    print(f'{len(yalin)} meta tamamlandı')
for v in eksik:
    g = hashlib.md5(('RehineKurtarma/' + v.replace(os.sep, '/')).encode()).hexdigest()
    if g in guid: sys.exit('GUID çakışması: ' + v)
    guid[g] = v
    with open(v + '.meta', 'w', encoding='utf-8', newline='\n') as f: f.write(f'fileFormatVersion: 2\nguid: {g}\n' + govde(v))
print(f'{len(eksik)} meta üretildi, {len(meta)} mevcut meta olduğu gibi kaldı'); sys.exit(1 if kotu else 0)
