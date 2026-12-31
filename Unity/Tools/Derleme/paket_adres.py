# paket_adres.py KAYNAK HEDEF ADRES : Unity derlemeden, hazır APK ya da IPA'nın SCAgAyar varlığına sunucu adresini yazar.
# Veri dosyasının boyu ve düzeni değişmez: boş "sunucu" ile yayında kullanılmayan "gelistirmeSunucusu" alanlarının 32 baytı yeniden yazılır. Öteki dosyalar bayt bayt aynıdır.
# Çıkan paket imzasızdır; APK ayrıca hizalanıp imzalanır.
import struct
import sys
import zipfile


def metin(s):
    b = s.encode()
    return struct.pack('<i', len(b)) + b + b'\0' * (-len(b) % 4)


ESKI = metin('SCAgAyar') + metin('') + metin('http://127.0.0.1:8790')
kaynak, hedef, adres = sys.argv[1:]
adres = adres.strip().rstrip('/')
if not adres.startswith('https://') or not adres.isascii() or any(c in adres for c in ' "\\'):
    sys.exit('Adres https:// ile başlamalı')
while len(metin(adres)) < len(metin('')) * 7:  # sondaki "/" istemcide atılır (AgAdres.Coz)
    adres += '/'
YENI = metin('SCAgAyar') + metin(adres) + metin('')
if len(YENI) != len(ESKI):
    sys.exit('Adres bu yöntem için uzun (en çok 24 harf)')

z = zipfile.ZipFile(kaynak)
yer = []
for i in z.infolist():
    if i.filename.startswith('assets/bin/Data/') or i.filename.startswith('Payload/') and '.app/Data/' in i.filename:
        n = z.read(i).count(ESKI)
        yer += [i.filename] * n
if len(yer) != 1:
    sys.exit('SCAgAyar bir kez bulunmalıydı: %r' % yer)
with zipfile.ZipFile(hedef, 'w') as h:
    for i in z.infolist():
        u = i.filename.upper()
        if u.startswith('META-INF/') and u.endswith(('.SF', '.RSA', '.DSA', '.EC', 'MANIFEST.MF')):
            continue
        y = zipfile.ZipInfo(i.filename, (1981, 1, 1, 1, 1, 2))
        y.create_system, y.compress_type, y.external_attr = i.create_system, i.compress_type, i.external_attr
        b = z.read(i)
        h.writestr(y, b.replace(ESKI, YENI) if i.filename == yer[0] else b)
h = zipfile.ZipFile(hedef)
fark = [i.filename for i in h.infolist() if i.CRC != z.getinfo(i.filename).CRC]
if fark != yer or h.getinfo(yer[0]).file_size != z.getinfo(yer[0]).file_size:
    sys.exit('Beklenmeyen değişiklik: %r' % fark)
print('Sunucu adresi yazıldı:', adres, '| değişen tek dosya:', yer[0], z.getinfo(yer[0]).file_size, 'bayt, boyu aynı')
