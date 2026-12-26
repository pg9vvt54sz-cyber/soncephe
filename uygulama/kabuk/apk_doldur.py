# İmzasız Android ya da iPhone kabuğunun içine oyunu (www) koyar ve dosyaları Android'in istediği gibi 4 bayta hizalar. İmzayı sonra apksigner atar.
# python3 -I apk_doldur.py <android.kabuk> <www> <çıkan.apk>        python3 -I apk_doldur.py <ios.kabuk> <www> <çıkan.ipa>
import os, sys, zipfile
kabuk, www, cikan = sys.argv[1:4]
a = zipfile.ZipFile(kabuk); ADLAR = set(a.namelist()); IOS = 'Payload/App.app/Info.plist' in ADLAR
K = 'Payload/App.app/public/' if IOS else 'assets/public/'; KAL = {'cordova.js', 'cordova_plugins.js'}
SIKI = ('.js', '.mjs', '.json', '.css', '.html', '.md', '.txt', '.svg')  # yalnız yazı dosyaları sıkıştırılır; model, resim, ses zaten sıkışık
if not ('Payload/App.app/App' in ADLAR if IOS else 'AndroidManifest.xml' in ADLAR and 'classes.dex' in ADLAR): sys.exit('kabuk dosyası bozuk')
with zipfile.ZipFile(cikan, 'w') as z:
    def ekle(ad, veri, tur, izin=0o100644):
        q = zipfile.ZipInfo(ad, (1981, 1, 1, 1, 1, 2)); q.compress_type = tur; q.external_attr = izin << 16; q.create_system = 3 if IOS else 0
        if tur == zipfile.ZIP_STORED:
            bas = z.fp.tell() + 30 + len(ad.encode()); dol = -bas % 4
            if dol: q.extra = b'\0' * dol
        z.writestr(q, veri, compress_type=tur, compresslevel=6)
    for i in a.infolist():
        if i.is_dir() or (i.filename.startswith(K) and i.filename[len(K):] not in KAL): continue
        ekle(i.filename, a.read(i), i.compress_type, i.external_attr >> 16 if IOS else 0o100644)  # iPhone: çalıştırma izni korunur
    n = 0
    for r, D, F in os.walk(www):
        D.sort()
        for f in sorted(F):
            p = os.path.join(r, f); ad = os.path.relpath(p, www).replace(os.sep, '/')
            with open(p, 'rb') as h: ekle(K + ad, h.read(), zipfile.ZIP_DEFLATED if f.lower().endswith(SIKI) else zipfile.ZIP_STORED)
            n += 1
if not n: sys.exit('oyun dosyası yok')
z = zipfile.ZipFile(cikan); assert K + 'oyun/index.html' in z.namelist() and z.testzip() is None
print(f'{n} oyun dosyası eklendi, {os.path.getsize(cikan) / 1048576:.1f} MB')
