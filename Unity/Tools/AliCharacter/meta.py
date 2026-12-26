# Assets/AliCharacter altındaki her dosya/klasör için sabit GUID'li .meta yazar (yola bağlı uuid5; var olan .meta'ya dokunmaz).
import os, uuid
K = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets')); n = 0
def yaz(p):
    global n
    m = p + '.meta'
    if os.path.exists(m): return
    g = uuid.uuid5(uuid.NAMESPACE_URL, 'soncephe/' + os.path.relpath(p, K)).hex; open(m, 'w').write(f'fileFormatVersion: 2\nguid: {g}\n' + ('folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n' if os.path.isdir(p) else '')); n += 1
yaz(os.path.join(K, 'AliCharacter'))
for d, s, f in os.walk(os.path.join(K, 'AliCharacter')): [yaz(os.path.join(d, x)) for x in s + [y for y in f if not y.endswith('.meta')]]
print(n, 'yeni .meta')
