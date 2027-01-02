#!/usr/bin/env python3
"""Unity projesinin kaynak denetimi: Unity Editor ve lisans GEREKMEZ, birkaç saniye sürer, hiçbir dosyayı değiştirmez.

    python3 Unity/Tools/Derleme/kaynak_denetimi.py

Derleyicinin (derleme_denetimi.py) göremediği, Unity'de ancak derleme sırasında ortaya çıkan hataları arar:
  sinif    MonoBehaviour/ScriptableObject kendi adını taşıyan dosyada mı ("Missing Script" nedeni)
  bilesen  GetComponent/Find sonucunda ?? ve ?. ("MissingComponentException" nedeni)
  piksel   CPU kopyası silinen (Apply(…, true)) dokunun sonradan okunması ("Texture is not readable" nedeni)
  editor   çalışma zamanı kodunda korumasız UnityEditor (Android/iOS derlemesini bozar)
  platform çalışma zamanı kodunda korumasız Android/iOS çağrısı
  doku     bozuk ya da uzantısı içeriğine uymayan görsel, küp doku ayarı, normal haritası adı
  model    bozuk FBX; Animator'ın istediği kliplerin FBX'lerde bulunması
  yol      kodda geçen sabit Assets/... yollarının diskte bulunması
  ayar     paketi sessizce bozan proje ayarları: sis varyantı, köşe verisi ayıklama; korumasız eski girdi (Input) çağrısı
  adlar    Windows'ta açılmayan ya da yalnız harf büyüklüğüyle ayrılan dosya adı, uzun yol
  kaldirilan  oyundan kaldırılan karakterlerin izi
Her sorun "dosya:satır: nesne: neden" biçimindedir; sorun varsa çıkış kodu 1.
Sahneyi, prefabı ve malzemeyi üretilince denetleyen: Unity içindeki SCDenetim.cs (SCBulut.OnExport çağırır).
"""
import json
import os
import re
import struct
import sys

KOK = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
SC = os.path.join(KOK, 'Assets', 'SonCephe')
sorunlar, sayim = [], {}


def sorun(yol, satir, nesne, neden):
    y = os.path.relpath(yol, os.path.dirname(KOK))
    sorunlar.append(f'{y}{":" + str(satir) if satir else ""}: {nesne + ": " if nesne else ""}{neden}')


def dosyalar(kok, *uz):
    for d, k, fs in os.walk(kok):
        k.sort()
        for f in sorted(fs):
            if f.lower().endswith(uz): yield os.path.join(d, f)


def oku(f):
    with open(f, encoding='utf-8-sig') as h: return h.read()


def temizle(s):
    """Yorumları (ve istenirse yazıları) boşlukla değiştirir; satır numaraları ve konumlar korunur. İkinci dönüş: yazılar yerinde kalır."""
    desen = re.compile(r'//[^\n]*|/\*.*?\*/|\$?@"(?:[^"]|"")*"|@\$"(?:[^"]|"")*"|\$?"(?:\\.|[^"\\\n])*"|\'(?:\\.|[^\'\\\n])+\'', re.S)
    bos = lambda t: re.sub(r'[^\n]', ' ', t)
    kod = desen.sub(lambda m: bos(m[0]), s)
    yazili = desen.sub(lambda m: bos(m[0]) if m[0].startswith('/') else m[0], s)
    return kod, yazili


def satir(s, i): return s.count('\n', 0, i) + 1


# ------------------------------------------------------------------ C#
CS = {f: oku(f) for f in dosyalar(SC, '.cs')}
TEMIZ = {f: temizle(s) for f, s in CS.items()}
CALISMA = [f for f in CS if os.sep + 'Runtime' + os.sep in f]
sayim['betik'] = len(CS)

SINIF = re.compile(r'(?m)^[ \t]*(?:\[[^\]\n]*\]\s*)*((?:(?:public|internal|sealed|abstract|static|partial|private|protected|new)\s+)*)class\s+(\w+)(<[^>]*>)?\s*(?::\s*([^\{]+?))?\s*(?:where[^\{]*)?\{')
MOTOR = {'MonoBehaviour', 'ScriptableObject', 'UIBehaviour', 'Graphic', 'MaskableGraphic', 'Image', 'RawImage', 'Text', 'Selectable', 'Button',
         'BaseMeshEffect', 'ScrollRect', 'StateMachineBehaviour', 'OnScreenControl', 'EventTrigger'}
siniflar = {}      # ad -> [(dosya, satır, taban, değiştirici)]; aynı ad iki ad alanında bulunabilir
for f, (kod, _) in TEMIZ.items():
    for m in SINIF.finditer(kod):
        taban = re.split(r'[,<\s]', (m[4] or '').strip())[0].split('.')[-1]
        siniflar.setdefault(m[2], []).append((f, satir(kod, m.start(2)), taban, m[1]))


def motor_turu(taban, derinlik=0):
    if taban in MOTOR: return True
    return derinlik < 10 and any(motor_turu(t, derinlik + 1) for _, _, t, _ in siniflar.get(taban, []) if t != taban)


yer = {}
for ad, liste in sorted(siniflar.items()):
    for f, no, taban, degis in liste:
        if not motor_turu(taban): continue
        sayim['bileşen sınıfı'] = sayim.get('bileşen sınıfı', 0) + 1
        dosya = os.path.splitext(os.path.basename(f))[0]
        # parçalı (partial) sınıfta dosyalardan birinin adı sınıfla aynı olmalı
        uygun = dosya == ad or ('partial' in degis and any(os.path.basename(x[0]) == ad + '.cs' for x in liste))
        if not uygun: sorun(f, no, ad, f'sınıf kendi adını taşıyan dosyada değil ({ad}.cs olmalı); prefabda "Missing Script" olur')
        if dosya == ad:
            if ad in yer: sorun(f, no, ad, 'aynı adlı bileşen iki dosyada: ' + os.path.basename(os.path.dirname(yer[ad])) + ' klasöründe de var')
            yer[ad] = f

BILESEN = re.compile(r'\b(?:(?:Try)?GetComponent(?:InChildren|InParent)?|AddComponent|FindFirstObjectByType|FindAnyObjectByType|LoadAssetAtPath|Load)\s*<[^>]+>\s*\([^()]*\)\s*(\?\?|\?\.)|\bShader\s*\.\s*Find\s*\([^()]*\)\s*(\?\?|\?\.)')
for f, (kod, _) in TEMIZ.items():
    if os.sep + 'Tests' + os.sep in f: continue
    for m in BILESEN.finditer(kod):
        if m[0].startswith('Load') and 'MonoScript' in m[0]: continue      # MonoScript?.GetClass(): bileşen değil, gerçek null
        sorun(f, satir(kod, m.start()), m[0].split('(')[0].strip(), f'sonucunda "{m[1] or m[2]}" kullanılmış; Unity\'nin eksik nesnesi C# null\'ı değildir (== null ile bakılmalı)')


# Apply(x, true) dokunun CPU kopyasını siler: sonrasında PNG'ye çevirme ve piksel okuma/yazma istisna atar.
METOT = re.compile(r'(?m)^(        |    )(?:(?:public|private|internal|protected|static|override|virtual|sealed|async)\s+)*[\w<>\[\],. ]+?\s(\w+)\s*\([^;{}]*\)\s*\{')
SILEN = re.compile(r'\b(\w+)\s*\.\s*Apply\s*\([^(),]*,\s*(?:makeNoLongerReadable\s*:\s*)?true\s*\)')
okunamaz = set()      # Sınıf.Metot: okunamayan doku üreten metotlar
for f, (kod, _) in TEMIZ.items():
    for m in METOT.finditer(kod):
        son = kod.find('\n' + m[1] + '}', m.end())
        govde = kod[m.end():son if son > 0 else len(kod)]
        for a in SILEN.finditer(govde):
            if re.search(r'\breturn\s+' + a[1] + r'\s*;', govde): okunamaz.add(os.path.splitext(os.path.basename(f))[0] + '.' + m[2])
            k = re.search(r'\b' + a[1] + r'\s*\.\s*(EncodeTo\w+|[GS]etPixel\w*|GetRawTextureData|Apply)\b', govde[a.end():])
            if k: sorun(f, satir(kod, m.end() + a.end() + k.start()), a[1] + '.' + k[1], 'dokunun CPU kopyası daha önce Apply(…, true) ile silinmiş')
for f, (kod, _) in TEMIZ.items():
    if os.path.basename(f) != 'SCDokuYazici.cs':
        for m in re.finditer(r'\bEncodeTo(?:PNG|JPG|EXR|TGA)\b', kod): sorun(f, satir(kod, m.start()), m[0], 'doku yalnız SCDokuYazici ile kaydedilir (okunabilirliği denetler, geçici dokuyu siler)')
    for m in re.finditer(r'\bSCDokuYazici\s*\.\s*\w+\s*\(\s*(?:\w+\.)*?(\w+\.\w+)\s*\(', kod):
        if m[1] in okunamaz: sorun(f, satir(kod, m.start()), m[1], 'CPU kopyası silinmiş doku döndürüyor; PNG\'ye çevrilemez')


def korumasiz(kod, desen):
    """#if içinde olmayan (ya da koşulu desenin platformuyla ilgisiz olan) satırlardaki eşleşmeler: (satır, metin, etkin koşullar)."""
    yigin = []
    for no, s in enumerate(kod.split('\n'), 1):
        t = s.strip()
        if t.startswith('#if'): yigin.append(t[3:].strip())
        elif t.startswith('#elif'): yigin[-1] = t[5:].strip()
        elif t.startswith('#else'): yigin[-1] = '!(' + yigin[-1] + ')'
        elif t.startswith('#endif'): yigin.pop()
        else:
            m = re.search(desen, s)
            if m: yield no, m[0], yigin


for f in CALISMA:
    kod = TEMIZ[f][0]
    for no, metin, k in korumasiz(kod, r'\bUnityEditor\b|\bAssetDatabase\b|\bEditorUtility\b'):
        if not any('UNITY_EDITOR' in x and '!UNITY_EDITOR' not in x for x in k): sorun(f, no, metin, 'çalışma zamanı kodunda #if UNITY_EDITOR dışında; Android ve iOS derlemesi durur')
    for no, metin, k in korumasiz(kod, r'\bAndroidJava\w+|\bUnityEngine\.Android\b|\bUnityEngine\.iOS\b|\bDllImport\b'):
        gerek = 'UNITY_ANDROID' if 'Android' in metin else 'UNITY_IOS'
        if not any(gerek in x for x in k): sorun(f, no, metin, f'#if {gerek} koruması yok; öteki platformun derlemesi bozulabilir')

# ------------------------------------------------------------------ dokular
sayim['doku'] = 0
for f in dosyalar(SC, '.png', '.jpg', '.jpeg', '.tga', '.exr', '.hdr'):
    sayim['doku'] += 1
    with open(f, 'rb') as h: bas = h.read(32); h.seek(0, 2); boy = h.tell(); h.seek(max(0, boy - 16)); son = h.read()
    uz = os.path.splitext(f)[1].lower()
    if bas.startswith(b'version https://git-lfs'): sorun(f, 0, '', 'Git LFS işaretçisi, gerçek dosya inmemiş'); continue
    if uz == '.png':
        if bas[:8] != b'\x89PNG\r\n\x1a\n': sorun(f, 0, '', 'uzantısı .png ama içeriği PNG değil'); continue
        if b'IEND' not in son: sorun(f, 0, '', 'PNG yarım kalmış')
        g, y = struct.unpack('>II', bas[16:24])
        if max(g, y) > 16384: sorun(f, 0, f'{g}x{y}', 'Unity\'nin en büyük doku boyutunu aşıyor')
    elif uz in ('.jpg', '.jpeg'):
        if bas[:3] != b'\xff\xd8\xff': sorun(f, 0, '', 'uzantısı .jpg ama içeriği JPEG değil'); continue
        if b'\xff\xd9' not in son: sorun(f, 0, '', 'JPEG yarım kalmış')
    meta = f + '.meta'
    if os.path.isfile(meta):
        m = re.search(r'textureShape: (\d+)', oku(meta))
        if m and m[1] != '1': sorun(meta, 0, '', 'küp doku olarak ayarlı (textureShape ' + m[1] + ')')
    if re.search(r'_(normal|nrm|nor|n)$', os.path.splitext(os.path.basename(f))[0]) : sorun(f, 0, '', 'normal haritası adı "_Normal" ile bitmeli; yoksa renk dokusu olarak içe aktarılır')

# ------------------------------------------------------------------ modeller ve klipler
sayim['model'] = 0
KLIP = {}
for f in dosyalar(SC, '.fbx'):
    sayim['model'] += 1
    with open(f, 'rb') as h: v = h.read()
    if v.startswith(b'version https://git-lfs'): sorun(f, 0, '', 'Git LFS işaretçisi, gerçek dosya inmemiş'); continue
    if not v.startswith(b'Kaydara FBX Binary  \x00') and b'FBXHeaderExtension' not in v[:4096]: sorun(f, 0, '', 'geçerli bir FBX değil'); continue
    if v.startswith(b'Kaydara') and struct.unpack('<I', v[23:27])[0] < 7100: sorun(f, 0, '', 'FBX sürümü 7.1\'den eski')
    adlar = {a.decode('utf-8', 'replace').split('|')[-1] for a in re.findall(rb'([\w |.\-]+)\x00\x01AnimStack', v)}
    KLIP[os.path.basename(f)] = adlar

CB = [f for f in CS if f.endswith('SCAnimatorBuilder.cs')]
# web'den aktarılan GLB'ler: dosya bütün mü, gösterdiği dokular yerinde mi
for f in dosyalar(SC, '.glb'):
    sayim['model'] += 1
    v = open(f, 'rb').read()
    if v[:4] != b'glTF' or struct.unpack('<I', v[8:12])[0] != len(v): sorun(f, 0, '', 'geçerli bir GLB değil'); continue
    try: gj = json.loads(v[20:20 + struct.unpack('<I', v[12:16])[0]])
    except ValueError: sorun(f, 0, '', 'GLB başlığı okunamadı'); continue
    for im in gj.get('images', []):
        if 'uri' in im and not os.path.exists(os.path.join(os.path.dirname(f), im['uri'])): sorun(f, 0, im['uri'], 'gösterdiği doku yok')
if CB and 'Erkek.fbx' in KLIP:
    kod = TEMIZ[CB[0]][1]
    insan = set().union(*(k for a, k in KLIP.items() if a.startswith(('SC_A', 'Erkek'))))
    if 'Kneel_Shoot' in insan: insan |= {'Slide_To_Kneel', 'Kneel_Aim'}   # içe aktarıcı bu kaydı ikiye böler
    for m in re.finditer(r'\bC\(\s*\w+\s*,\s*(own \+ )?"(\w+)"(\s*\+ s\b)?', kod):
        # own: ortak ve Ali'ye özel ad; "+ s": sol ve sağ eş klipler
        for ad in [o + m[2] + y for o in (('', 'Ali_') if m[1] else ('',)) for y in (('_L', '_R') if m[3] else ('',))]:
            sayim['klip'] = sayim.get('klip', 0) + 1
            if ad not in insan and ad not in KLIP.get('Kopek.fbx', ()): sorun(CB[0], satir(kod, m.start()), ad, 'Animator\'ın istediği klip hiçbir FBX\'te yok')

# ------------------------------------------------------------------ sabit yollar
URETILEN = ('/Prefabs', '/Materials', '/Scenes', '/Data', '/Animation/', '/Settings', '/Resources/Performans', '/Klip/WebHareket.controller', '/Generated')
for f, (_, yazili) in TEMIZ.items():
    for m in re.finditer(r'"(Assets/SonCephe/[^"{}*]+)"', yazili):
        y = m[1].rstrip('/')
        if any(u in y + '/' for u in URETILEN): continue
        sayim['yol'] = sayim.get('yol', 0) + 1
        if not os.path.exists(os.path.join(KOK, y)): sorun(f, satir(yazili, m.start()), y, 'kodda geçen dosya ya da klasör projede yok')

TUM = {os.path.basename(f) for f in dosyalar(KOK + '/Assets', '.png', '.jpg', '.jpeg', '.tga')}
for f in dosyalar(KOK + '/Assets', '.json'):
    try: json.loads(oku(f))
    except ValueError as e: sorun(f, 0, '', 'JSON bozuk: ' + str(e)); continue
    if os.path.basename(f).startswith('_foto'): continue      # indirilen kaynakların lisans kaydı; adlar projedeki dosyalar değil
    t = oku(f)
    for m in re.finditer(r'"([^"\n]+\.(?:png|jpg|jpeg|tga))"', t):
        if os.path.basename(m[1]) not in TUM: sorun(f, satir(t, m.start()), m[1], 'JSON kaydındaki kaplama projede yok')

# ------------------------------------------------------------------ proje ayarları (derleme durmaz ama paket bozulur)
def ayar(dosya, ad):
    m = re.search(r'^\s*' + ad + r': *(\S*)', oku(dosya), re.M)
    return m[1] if m else None

GS, PS = (os.path.join(KOK, 'ProjectSettings', a) for a in ('GraphicsSettings.asset', 'ProjectSettings.asset'))
SIS = {'Linear': 'm_FogKeepLinear', 'Exponential': 'm_FogKeepExp', 'ExponentialSquared': 'm_FogKeepExp2'}
if ayar(GS, 'm_FogStripping') != '1': sorun(GS, 0, 'm_FogStripping', 'Custom (1) değil; içerik paketlerinde sahne olmadığından sis varyantları atılır')
for f, (kod, _) in TEMIZ.items():
    if os.sep + os.path.join('Runtime', 'Web') + os.sep not in f: continue
    for m in re.finditer(r'fogMode\s*=\s*FogMode\.(\w+)', kod):
        sayim['ayar'] = sayim.get('ayar', 0) + 1
        if ayar(GS, SIS[m[1]]) != '1': sorun(f, satir(kod, m.start()), 'FogMode.' + m[1], 'bu sisin varyantı pakete girmiyor (GraphicsSettings)')
if ayar(PS, 'StripUnusedMeshComponents') != '0': sorun(PS, 0, 'StripUnusedMeshComponents', 'Optimize Mesh Data açık; malzemesi oyunda değişen silah ve araçların desen verisi (uv2, uv3) atılır')
if ayar(PS, 'activeInputHandler') == '1':      # yalnız yeni girdi sistemi: UnityEngine.Input istisna atar
    for f, (kod, _) in TEMIZ.items():
        if os.sep + 'Runtime' + os.sep not in f: continue
        for no, metin, k in korumasiz(kod, r'(?<![\w.])Input\.(?:[a-z]\w*|Get\w+)'):
            if not any('INPUT' in x for x in k): sorun(f, no, metin, 'yeni girdi sistemi açıkken istisna atar; #if ENABLE_LEGACY_INPUT_MANAGER içinde olmalı')

# ------------------------------------------------------------------ dosya adları (derleme makinesi Windows)
gor = {}
for d, k, fs in os.walk(KOK + '/Assets'):
    for a in k + fs:
        y = os.path.relpath(os.path.join(d, a), KOK); sayim['ad'] = sayim.get('ad', 0) + 1
        if re.search(r'[<>:"|?*\\]|[. ]$', a) or re.match(r'(?i)(con|prn|aux|nul|com\d|lpt\d)(\.|$)', a): sorun(os.path.join(d, a), 0, '', "Windows'ta geçersiz ad")
        if gor.setdefault(y.lower(), y) != y: sorun(os.path.join(d, a), 0, gor[y.lower()], "yalnız harf büyüklüğü farklı; Windows'ta tek dosya olur")
        if len(y) > 150: sorun(os.path.join(d, a), 0, '', f"yol {len(y)} karakter; Windows'un 260 sınırına yaklaşır")

# ------------------------------------------------------------------ kaldırılan karakterler
KALDIRILAN = re.compile(r'Tererist|Zombi(?!e)|ZombieAI')
for f, (_, yazili) in TEMIZ.items():
    if f.endswith('SCBulut.cs'): continue      # önceki derlemelerin kalıntısını silen liste burada
    for m in KALDIRILAN.finditer(yazili): sorun(f, satir(yazili, m.start()), m[0], 'oyundan kaldırılan karaktere başvuru')
for f in dosyalar(SC, '.fbx', '.png', '.jpg', '.wav', '.ogg', '.asset', '.prefab', '.controller', '.mat'):
    if KALDIRILAN.search(os.path.basename(f)): sorun(f, 0, '', 'oyundan kaldırılan karakterin dosyası')

# ------------------------------------------------------------------ oynatılan hareket adları: denetleyicide olmayan ad sessizce hiçbir şey oynatmaz
import json, struct
HA = os.path.join(SC, 'Scripts', 'Runtime', 'Web', 'Hareket', 'HareketAdlari.cs'); KL = os.path.join(SC, 'Art', 'Web', 'Klip'); liste = {}
def klipler(aile, _m={}):
    if aile not in _m:
        y = os.path.join(KL, aile + '.glb'); _m[aile] = set()
        if os.path.exists(y):
            with open(y, 'rb') as g: n = struct.unpack('<5I', g.read(20))[3]; _m[aile] = {x['name'] for x in json.loads(g.read(n)).get('animations', [])}
    return _m[aile]
if os.path.exists(HA):
    kod = TEMIZ[HA][1]
    for ad, bas in (('Zamanli', 1), ('Serbest', 0), ('Eylemler', 0)):
        g = re.search(r'string\[\]\[\] ' + ad + r' =\s*\{(.*?)\n        \};', kod, re.S); liste[ad] = set()
        for s in re.findall(r'new\[\] \{([^}]*)\}', g[1]):
            x = re.findall(r'"([^"]+)"', s); aile, adlar = x[0], x[1:]; liste[ad] |= set(adlar); sayim['hareket'] = sayim.get('hareket', 0) + len(adlar)
            for k in adlar:
                if k not in klipler(aile): sorun(HA, 0, aile + '|' + k, 'klip dosyasında yok')
    BIC = set(re.findall(r'ad == "(Knife_\w+)"', TEMIZ[os.path.join(os.path.dirname(HA), 'BicakYolu.cs')][1])); gecer = liste['Eylemler'] | BIC
    for f, (_, yazili) in TEMIZ.items():
        for m in re.finditer(r'\b(?:an|[aA]nimator)\.(Eylem|AracPozu)\(([^;]*?)\)', yazili):
            for k in re.findall(r'"([A-Z]\w+)"', m[2]):
                if k not in (gecer if m[1] == 'Eylem' else liste['Serbest']): sorun(f, satir(yazili, m.start()), k, 'hareket denetleyicisinde böyle bir ' + ('eylem' if m[1] == 'Eylem' else 'duruş') + ' yok')
    g = {}                                       # yinelenen eylemin turu klibin süresiyle aynı olmalı; değilse hareket atlar
    for ail in ('el', 'eski_temel', 'eski_anim51'):
        with open(os.path.join(KL, ail + '.glb'), 'rb') as d: n = struct.unpack('<5I', d.read(20))[3]; g.update({x['name']: x.get('extras', {}).get('sc', {}) for x in json.loads(d.read(n))['animations']})
    for k, s in re.findall(r'ad == "(\w+)" \? ([\d.]+)f', re.search(r'float EylemTuru.*', kod)[0]):
        if not g[k].get('dongu') or abs(g[k]['sure'] - float(s)) > .005: sorun(HA, 0, k, f'eylem turu {s} sn, klip {g[k]}')
    with open(os.path.join(SC, 'Art', 'Web', 'Veri', 'silahlar.json'), encoding='utf-8') as g:
        for k in json.load(g)['bicakKlip'].values():
            if k not in gecer: sorun(HA, 0, k, 'bıçak vuruşunun hareketi yok')

# ------------------------------------------------------------------ paketin zorunlu saydığı içerik adresleri: dosyası olmayan adres derlemeyi kurulum denetiminde durdurur
OK = os.path.join(SC, 'Scripts', 'Editor', 'WebOyun', 'OyunSahneKurulumu.cs'); AW = os.path.join(SC, 'Art', 'Web'); URETILEN = {'Performans/Varyantlar'}   # kurulumda üretilir
if os.path.exists(OK):
    with open(OK, encoding='utf-8') as g: kod = g.read()
    g = re.search(r'string\[\] Gerekli =\s*\{(.*?)\};', kod, re.S)
    if g is None: sorun(OK, 0, 'Gerekli', 'zorunlu adres listesi okunamadı')
    else:
        for y in re.findall(r'"([^"]+)"', g[1]):
            k, ad = os.path.split(os.path.join(AW, y)); sayim['zorunlu adres'] = sayim.get('zorunlu adres', 0) + 1
            if y not in URETILEN and not (os.path.isdir(k) and any(os.path.splitext(f)[0] == ad for f in os.listdir(k) if not f.endswith('.meta'))): sorun(OK, 0, y, 'zorunlu içerik adresinin dosyası yok; paket kurulum denetiminde durur')

print('Denetlenen: ' + ', '.join(f'{v} {k}' for k, v in sayim.items()))
for s in sorunlar: print('SORUN', s)
print('SONUÇ:', f'{len(sorunlar)} sorun' if sorunlar else 'sorun yok')
sys.exit(1 if sorunlar else 0)
