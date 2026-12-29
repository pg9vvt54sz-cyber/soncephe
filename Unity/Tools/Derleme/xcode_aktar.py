#!/usr/bin/env python3
"""Unity'nin ürettiği Xcode projesini imzalamadan önce Unity Build Automation'ın resmî Artifact API'siyle yapıya ekler.

  xcode_aktar.py deneme          derlemeden önce: anahtar, yetki ve yükleme küçük bir dosyayla denenir (boşa dakika harcanmasın)
  xcode_aktar.py yukle KLASÖR    Xcode projesi ZIP yapılır, yüklenir, indirme bağlantısı günlüğe yazılır
  xcode_aktar.py indir DOSYA     GitHub Mac'inde: ZIP bağlantıdan (SC_BAGLANTI) ya da anahtarla (SC_YAPI_NO + SC_HEDEF) iner

Anahtar DEPOYA YAZILMAZ: SC_UNITY_KEY_ID ve SC_UNITY_KEY_SECRET ortam değişkenlerinden okunur (Unity hizmet hesabı, "Automation User").
PROJECT_GUID, TARGET_ID, UCB_BUILD_NUMBER değerlerini Unity Build Automation verir. Belge: Unity/Belgeler/GITHUB_DERLEME.md
"""
import hashlib, json, os, re, shutil, subprocess, sys, tempfile, time
from urllib.parse import quote, urlparse

API = os.environ.get('SC_API', 'https://build-automation.services.api.unity.com/v2').rstrip('/')
PARCA = int(os.environ.get('SC_PARCA', 64 * 1024 * 1024))
BEKLE = float(os.environ.get('SC_BEKLE', 5))
DURGUN = int(os.environ.get('SC_DURGUN', 120))   # bu kadar saniye veri akmazsa bağlantı kopmuş sayılır
SINIR = 5 * 1000 ** 3          # hizmetin dosya sınırı
AD, DOSYA = 'xcode_projesi', 'SonCephe_Xcode.zip'
TUS = 'Tus-Resumable: 1.0.0'


class Hata(Exception):
    pass


def yaz(*a):
    print('[SonCephe]', *a, flush=True)


def ortam(ad):
    d = os.environ.get(ad, '').strip()
    if not d:
        raise Hata(ad + ' ortam değişkeni boş.')
    return d


def tirnak(s):
    return '"' + str(s).replace('\\', '\\\\').replace('"', '\\"') + '"'


def curl(yontem, url, basliklar=(), govde=None, cikti=None, kimlik=True, sure=1800):
    """(durum, başlıklar, gövde). Anahtar komut satırında görünmesin diye ayarlar stdin'den verilir."""
    with tempfile.TemporaryDirectory() as t:
        b, g = os.path.join(t, 'b'), cikti or os.path.join(t, 'g')
        a = ['url = ' + tirnak(url), 'silent', 'show-error', 'connect-timeout = 30', 'max-time = %d' % sure, 'speed-limit = 1', 'speed-time = %d' % DURGUN,
             'dump-header = ' + tirnak(b), 'output = ' + tirnak(g), 'write-out = "%{http_code}"']
        a.append('head' if yontem == 'HEAD' else 'request = ' + yontem)
        if kimlik:
            a.append('user = ' + tirnak(ortam('SC_UNITY_KEY_ID') + ':' + ortam('SC_UNITY_KEY_SECRET')))
        if cikti:
            a.append('location')
        a += ['header = ' + tirnak(h) for h in basliklar]
        if govde is not None:
            v = os.path.join(t, 'v')
            with open(v, 'wb') as f:
                f.write(govde)
            a.append('data-binary = ' + tirnak('@' + v))
        r = subprocess.run(['curl', '-q', '--config', '-'], input='\n'.join(a).encode(), stdout=subprocess.PIPE, stderr=subprocess.PIPE)
        durum = int(r.stdout[-3:] or b'0') if r.returncode == 0 else 0
        bas = {}
        if os.path.exists(b):
            for s in open(b, encoding='latin-1'):
                if ':' in s:
                    k, d = s.split(':', 1)
                    bas[k.strip().lower()] = d.strip()
        metin = b''
        if not cikti and os.path.exists(g):
            metin = open(g, 'rb').read()
        if durum == 0:
            metin = r.stderr[-300:]
        return durum, bas, metin


def aciklama(durum, metin):
    ek = {0: 'bağlantı kurulamadı', 401: 'anahtar kabul edilmedi', 403: 'hizmet hesabında yetki yok ("Automation User" rolünü verin)',
          404: 'proje, yapılandırma ya da yapı bulunamadı', 413: 'dosya sınırı aşıldı'}.get(durum, '')
    return 'HTTP %s %s: %s' % (durum, ek, metin[:300].decode('utf-8', 'replace'))


def istek(yontem, yol, basliklar=(), govde=None, kabul=(200,), deneme=4):
    for i in range(deneme):
        s = curl(yontem, API + yol, basliklar, govde)
        if s[0] in kabul:
            return s
        if s[0] and s[0] < 500 and s[0] != 429:
            break
        time.sleep(BEKLE * (i + 1))
    raise Hata(yontem + ' ' + yol.split('?')[0].rsplit('/', 1)[-1] + ' → ' + aciklama(s[0], s[2]))


def yapi_yolu():
    proje = ortam('PROJECT_GUID')
    # API numaralı kuruluş kimliği (orgFk) ister; ORG_ID ortam değişkeni çoğu hesapta GUID'dir ve kabul edilmez
    org = os.environ.get('SC_UNITY_ORG', '').strip()
    if not org:
        org = str(json.loads(istek('GET', '/projects/' + quote(proje))[2]).get('orgFk') or '')
        if not org:
            raise Hata('Kuruluş numarası (orgFk) alınamadı.')
    return org, '/orgs/%s/projects/%s/buildtargets/%s/builds/%s/artifacts' % (
        quote(org), quote(proje), quote(ortam('TARGET_ID')), quote(ortam('UCB_BUILD_NUMBER')))


def konum(yol):
    """Sunucunun aldığı bayt sayısı; yarım kalan yükleme buradan sürer."""
    d, b, _ = curl('HEAD', API + yol, [TUS], sure=60)
    return int(b['upload-offset']) if d == 200 and b.get('upload-offset', '').isdigit() else None


def yukle(kok, ad, dosya, yerel):
    boy = os.path.getsize(yerel)
    if boy > SINIR:
        raise Hata('%s %.2f GB; Unity en çok 5 GB kabul ediyor.' % (dosya, boy / 1e9))
    ozet = hashlib.md5()
    with open(yerel, 'rb') as f:
        for p in iter(lambda: f.read(1 << 20), b''):
            ozet.update(p)
    kayit = {'name': ad, 'key': ad, 'primary': False, 'public': False, 'files': [{'filename': dosya, 'size': boy, 'md5sum': ozet.hexdigest()}]}
    istek('POST', kok, ['Content-Type: application/json'], json.dumps(kayit).encode(), (200, 201))
    yol = kok + '/' + quote(ad) + '/upload/' + quote(dosya)
    istek('POST', yol, [TUS, 'Upload-Length: %d' % boy], b'', (200, 201))
    yer, hata, bas = 0, 0, time.time()
    with open(yerel, 'rb') as f:
        while yer < boy:
            f.seek(yer)
            p = f.read(PARCA)
            d, _, m = curl('PATCH', API + yol, [TUS, 'Upload-Offset: %d' % yer, 'Content-Type: application/offset+octet-stream', 'Expect:'], p)
            if d in (200, 204):
                yer += len(p)
                hata = 0
                yaz('Yüklenen: %.0f / %.0f MB' % (yer / 1e6, boy / 1e6))
                continue
            hata += 1
            if hata > 5 or d in (401, 403, 404, 413):
                raise Hata('Yükleme %d. baytta durdu: %s' % (yer, aciklama(d, m)))
            time.sleep(BEKLE * hata)
            y = konum(yol)
            yer = yer if y is None else y
    son = konum(yol)
    if son is not None and son != boy:
        raise Hata('Yükleme eksik: %d / %d bayt.' % (son, boy))
    yaz('%s yüklendi: %.1f MB, %.0f sn.' % (dosya, boy / 1e6, time.time() - bas))


def baglanti(kok, ad):
    for a in json.loads(istek('GET', kok + '?internalUrls=false')[2]):
        if ad in (a.get('name'), a.get('key')):
            for f in a.get('files') or []:
                if f.get('href'):
                    return f['href'], f.get('md5sum')
    return None, None


def deneme():
    org, kok = yapi_yolu()
    yaz('Anahtar kabul edildi.')
    d, _, m = curl('GET', API + '/orgs/%s/free-tier-status' % quote(org), sure=60)
    if d == 200:
        s = json.loads(m)
        yaz('Ücretsiz plan:', 'evet' if s.get('isFreeTier') else 'hayır', '| aylık sınır doldu:', 'EVET' if s.get('freeTierLimitReached') else 'hayır')
    with tempfile.TemporaryDirectory() as t:
        y = os.path.join(t, 'deneme.txt')
        with open(y, 'w') as f:
            f.write('Yükleme denemesi\n')
        yukle(kok, 'yukleme_denemesi', 'deneme.txt', y)
    yaz('Ek dosya yükleme çalışıyor; Unity derlemesi başlayabilir.')


def gonder(klasor):
    klasor = os.path.abspath(klasor)
    if not os.path.isdir(os.path.join(klasor, 'Unity-iPhone.xcodeproj')):
        raise Hata('Xcode projesi bulunamadı: ' + klasor)
    _, kok = yapi_yolu()
    gecici = tempfile.mkdtemp()
    try:
        z = os.path.join(gecici, DOSYA)
        # -y: simgesel bağlar bağ kalır; zip çalıştırma izinlerini de saklar (Xcode aşamasındaki il2cpp için gerekli)
        r = subprocess.run(['zip', '-qry1', z, os.path.basename(klasor)], cwd=os.path.dirname(klasor), stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
        if r.returncode:
            raise Hata('ZIP yapılamadı: ' + r.stdout[-500:].decode('utf-8', 'replace'))
        yaz('ZIP hazır: %.1f MB' % (os.path.getsize(z) / 1e6))
        yukle(kok, AD, DOSYA, z)
    finally:
        shutil.rmtree(gecici, ignore_errors=True)
    yaz('Yapı no:', ortam('UCB_BUILD_NUMBER'), '| yapılandırma kimliği:', ortam('TARGET_ID'), '| proje kimliği:', ortam('PROJECT_GUID'))
    try:
        b, _ = baglanti(kok, AD)
    except Hata as e:
        b = None
        yaz('Bağlantı alınamadı:', e)
    yaz('XCODE ZIP BAĞLANTISI (GitHub iş akışına yapıştırın, kimseyle paylaşmayın):' if b else 'Unity bağlantı vermedi; dosyayı GitHub yapı numarasıyla indirebilir.')
    if b:
        print(b, flush=True)


def indir(hedef):
    url, ozet = os.environ.get('SC_BAGLANTI', '').strip(), None
    if url:
        # günlük herkese açık: yapıştırırken bölünen bağlantı birleştirilir, yoksa maske yalnız ilk satırı gizlerdi
        url = ''.join(url.split())
        print('::add-mask::' + url, flush=True)
    else:
        os.environ['UCB_BUILD_NUMBER'], os.environ['TARGET_ID'] = ortam('SC_YAPI_NO'), ortam('SC_HEDEF')
        url, ozet = baglanti(yapi_yolu()[1], AD)
        if not url:
            raise Hata('Bu yapıda ' + AD + ' dosyası yok.')
        print('::add-mask::' + url, flush=True)
    if urlparse(url).scheme != 'https' and not API.startswith('http://127.0.0.1'):
        raise Hata('Bağlantı https ile başlamalı.')
    d, _, _ = curl('GET', url, cikti=hedef, kimlik=False, sure=3600)
    if d != 200:
        raise Hata('ZIP inmedi (HTTP %s). Bağlantının süresi dolmuş olabilir.' % d)
    with open(hedef, 'rb') as f:
        if f.read(2) != b'PK':
            raise Hata('İnen dosya ZIP değil; bağlantı bir web sayfasına ait olabilir.')
    if ozet and re.fullmatch('[0-9a-f]{32}', ozet):
        h = hashlib.md5()
        with open(hedef, 'rb') as f:
            for p in iter(lambda: f.read(1 << 20), b''):
                h.update(p)
        if h.hexdigest() != ozet:
            raise Hata('ZIP bozuk indi (MD5 tutmuyor).')
    yaz('ZIP indi: %.1f MB' % (os.path.getsize(hedef) / 1e6))


if __name__ == '__main__':
    k = sys.argv[1:]
    try:
        if k == ['deneme']:
            deneme()
        elif len(k) == 2 and k[0] == 'yukle':
            gonder(k[1])
        elif len(k) == 2 and k[0] == 'indir':
            indir(k[1])
        else:
            raise Hata('Kullanım: deneme | yukle KLASÖR | indir DOSYA')
    except Hata as e:
        yaz('HATA:', e)
        sys.exit(1)
