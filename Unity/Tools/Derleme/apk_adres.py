# apk_adres.py KAYNAK.apk HEDEF.apk ADRES (pip: UnityPy). Unity derlemeden, hazır APK'nın SCAgAyar varlığına sunucu adresini yazar. Öteki dosyalar bayt bayt aynı kalır; çıkan APK imzasızdır, hizalanıp imzalanmalıdır.
import sys, struct, zipfile, UnityPy
def metin(s): b=s.encode(); return struct.pack('<i',len(b))+b+b'\0'*(-len(b)%4)
def oku(b,p): n=struct.unpack_from('<i',b,p)[0]; assert 0<=n<4096; return b[p+4:p+4+n].decode(), p+4+n+(-n%4)
kaynak,hedef,adres=sys.argv[1:]; assert adres.startswith('https://')
z=zipfile.ZipFile(kaynak); bulunan=[]
for i in z.infolist():
    if i.filename.startswith('assets/bin/Data/') and '/Managed/' not in i.filename:
        b=z.read(i)
        if b'http://127.0.0.1:8790' in b and b'SCAgAyar' in b: bulunan.append((i.filename,b))
assert len(bulunan)==1,[a for a,_ in bulunan]; ad,b=bulunan[0]; e=UnityPy.load(b); n=0
for o in e.objects:
    if o.type.name!='MonoBehaviour': continue
    r=bytes(o.get_raw_data())
    if b'SCAgAyar' not in r: continue
    bas=12+4+12; isim,p=oku(r,bas); eski,q=oku(r,p); gel,s=oku(r,q); assert isim=='SCAgAyar' and gel.startswith('http://127.0.0.1') and s==len(r),(isim,eski,gel,s,len(r))
    o.set_raw_data(r[:p]+metin(adres)+r[q:]); n+=1; print('eski adres:',repr(eski),'→',adres)
assert n==1; yeni=e.file.save(); d=UnityPy.load(yeni); eskiler={o.path_id:bytes(o.get_raw_data()) for o in UnityPy.load(b).objects}; fark=[o.path_id for o in d.objects if bytes(o.get_raw_data())!=eskiler.pop(o.path_id)]
assert len(fark)==1 and not eskiler; print(ad,len(b),'→',len(yeni),'bayt; değişen nesne:',len(fark))
with zipfile.ZipFile(hedef,'w') as h:
    for i in z.infolist():
        u=i.filename.upper()
        if u.startswith('META-INF/') and u.endswith(('.SF','.RSA','.DSA','.EC','MANIFEST.MF')): continue
        y=zipfile.ZipInfo(i.filename,(1981,1,1,1,1,2)); y.compress_type=i.compress_type; y.external_attr=i.external_attr; h.writestr(y, yeni if i.filename==ad else z.read(i))
