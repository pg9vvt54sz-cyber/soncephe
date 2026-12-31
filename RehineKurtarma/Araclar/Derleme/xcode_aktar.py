#!/usr/bin/env python3
"""Unity'nin ürettiği Xcode projesini imzalamadan önce Unity Build Automation'ın resmî Artifact API'siyle yapıya ekler.

  xcode_aktar.py deneme          derlemeden önce: anahtar, yetki ve yükleme küçük bir dosyayla denenir (boşa dakika harcanmasın)
  xcode_aktar.py yukle KLASÖR    Xcode projesi ZIP yapılır, yüklenir, GitHub'daki IPA işi başlatılır
  xcode_aktar.py coz             GitHub'da: şifreli denemeyi çözer (parola iki yerde aynı mı)
  xcode_aktar.py indir DOSYA     GitHub Mac'inde: ZIP şifreli bağlantıdan (SC_SIFRELI), düz bağlantıdan (SC_BAGLANTI) ya da anahtarla
                                 (SC_YAPI_NO + SC_HEDEF) iner

Gizli değerler DEPOYA ve GÜNLÜĞE YAZILMAZ; Unity Build Automation'ın iOS yapılandırmasındaki ortam değişkenlerinden okunur:
  SC_UNITY_KEY_ID, SC_UNITY_KEY_SECRET   Unity hizmet hesabı ("Automation User")
  SC_GITHUB_TOKEN                        yalnız bu depoda, yalnız "Actions: Read and write" yetkili GitHub anahtarı
  SC_ZIP_PAROLA                          bağlantıyı şifreler; aynısı GitHub'da SC_ZIP_PAROLA adlı gizli değerdir
Son ikisi olmadan (elle başlatma, bağlantı Unity günlüğünde) çalışmak için SC_ELLE=1 verilir.
PROJECT_GUID, TARGET_ID, UCB_BUILD_NUMBER değerlerini Unity Build Automation verir. Belge: RehineKurtarma/DERLEME.md
"""
import hashlib, json, os, re, secrets, shutil, subprocess, sys, tempfile, time
from urllib.parse import quote, urlparse

API = os.environ.get('SC_API', 'https://build-automation.services.api.unity.com/v2').rstrip('/')
PARCA = int(os.environ.get('SC_PARCA', 64 * 1024 * 1024))
BEKLE = float(os.environ.get('SC_BEKLE', 5))
DURGUN = int(os.environ.get('SC_DURGUN', 120))   # bu kadar saniye veri akmazsa bağlantı kopmuş sayılır
SINIR = 5 * 1000 ** 3          # hizmetin dosya sınırı
AD, DOSYA = 'xcode_projesi', 'Rehine_Xcode.zip'
TUS = 'Tus-Resumable: 1.0.0'
GITHUB = os.environ.get('SC_GITHUB_API', 'https://api.github.com').rstrip('/') + '/repos/pg9vvt54sz-cyber/soncephe/actions'
IS_AKISI, DAL = 'unity-xcode-ipa.yml', 'claude/gifted-keller-gatrln'   # iş bu daldaki dosyayla çalışır


class Hata(Exception):
    pass


def yaz(*a):
    print('[Rehine]', *a, flush=True)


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
    yer, hata, bas, parca = 0, 0, time.time(), PARCA
    with open(yerel, 'rb') as f:
        while yer < boy:
            f.seek(yer)
            p = f.read(parca)
            d, _, m = curl('PATCH', API + yol, [TUS, 'Upload-Offset: %d' % yer, 'Content-Type: application/offset+octet-stream', 'Expect:'], p)
            if d in (200, 204):
                yer += len(p)
                hata = 0
                yaz('Yüklenen: %.0f / %.0f MB' % (yer / 1e6, boy / 1e6))
                continue
            if (d == 413 or hata >= 2) and parca > 1 << 20:   # hizmetin istek başına sınırı belgede yazmıyor: parça küçültülür
                parca = max(parca // 4, 1 << 20)
                hata = 0
                yaz('Parça boyutu %.0f MB yapıldı (%s).' % (parca / 1e6, 'HTTP %d' % d if d else 'bağlantı koptu'))
            hata += 1
            if hata > 5 or d in (401, 403, 404) or d == 413 and len(p) <= 1 << 20:
                raise Hata('Yükleme %d. baytta durdu: %s' % (yer, aciklama(d, m)))
            time.sleep(BEKLE * hata)
            y = konum(yol)
            yer = yer if y is None else y
    son = konum(yol)
    if son is not None and son != boy:
        raise Hata('Yükleme eksik: %d / %d bayt.' % (son, boy))
    yaz('%s yüklendi: %.1f MB, %.0f sn.' % (dosya, boy / 1e6, time.time() - bas))


def baglanti(kok, ad):
    """(indirme bağlantısı, md5). Yapı sürerken bağlantının listeye girmesi gecikebilir."""
    for i in range(8):
        for a in json.loads(istek('GET', kok + '?internalUrls=false')[2]):
            if ad in (a.get('name'), a.get('key')):
                for f in a.get('files') or []:
                    if str(f.get('href') or '').startswith('http'):
                        return f['href'], f.get('md5sum')
        time.sleep(BEKLE)
    return None, None


def otomatik():
    """GitHub işi kendiliğinden başlatılacak mı? Yarım ayar sessizce elle kullanıma düşmez."""
    if not os.environ.get('SC_GITHUB_TOKEN', '').strip() and not os.environ.get('SC_ZIP_PAROLA', '').strip():
        return False
    ortam('SC_GITHUB_TOKEN')
    if len(ortam('SC_ZIP_PAROLA')) < 16:
        raise Hata('SC_ZIP_PAROLA en az 16 karakter olmalı.')
    return True


def openssl(veri, coz=False):
    # parola komut satırında değil ortamda durur
    r = subprocess.run(['openssl', 'enc', '-aes-256-cbc', '-md', 'sha256', '-pbkdf2', '-iter', '200000', '-base64', '-A', '-pass', 'env:SC_P'] + (['-d'] if coz else ['-salt']),
                       input=veri, stdout=subprocess.PIPE, stderr=subprocess.PIPE, env=dict(os.environ, SC_P=ortam('SC_ZIP_PAROLA')))
    return r.stdout if r.returncode == 0 else None


def sifrele(bilgi):
    s = openssl(json.dumps(bilgi).encode())
    if not s:
        raise Hata('Bağlantı şifrelenemedi (openssl).')
    return s.decode().strip()


def coz(metin):
    try:
        b = json.loads(openssl(''.join(metin.split()).encode(), True) or b'')
    except ValueError:
        b = None
    if not isinstance(b, dict):
        raise Hata('Şifre çözülemedi: SC_ZIP_PAROLA Unity Cloud ile GitHub\'da aynı değil.')
    return b


def github(yontem, yol, govde=None):
    b = ['Authorization: Bearer ' + ortam('SC_GITHUB_TOKEN'), 'Accept: application/vnd.github+json', 'X-GitHub-Api-Version: 2022-11-28', 'User-Agent: unity-derleme']
    for i in range(4):
        s = curl(yontem, GITHUB + yol, b, None if govde is None else json.dumps(govde).encode(), kimlik=False, sure=60)
        if s[0] and s[0] < 500 and s[0] != 429:
            break
        time.sleep(BEKLE * (i + 1))
    if s[0] not in (200, 204):
        ek = {401: 'GitHub anahtarı geçersiz ya da süresi dolmuş', 403: 'GitHub anahtarında "Actions: Read and write" yetkisi yok',
              404: 'GitHub anahtarı bu depoyu görmüyor', 422: 'iş akışı bu girdileri kabul etmedi'}.get(s[0], 'GitHub yanıt vermedi')
        raise Hata('%s (HTTP %d).' % (ek, s[0]))
    return json.loads(s[2]) if s[2].strip() else {}


def tetikle(bilgi, sinama):
    """GitHub işini başlatır, çalışmanın kimliğini ve sayfasını döndürür."""
    etiket = '%s #%s · %s' % (ortam('TARGET_ID'), ortam('UCB_BUILD_NUMBER'), secrets.token_hex(4))
    y = github('POST', '/workflows/' + IS_AKISI + '/dispatches', {'ref': DAL, 'return_run_details': True,
               'inputs': {'sifreli': sifrele(bilgi), 'sinama': 'true' if sinama else 'false', 'etiket': etiket}})
    if y.get('workflow_run_id'):
        return y['workflow_run_id'], y.get('html_url')
    for _ in range(6):   # kimlik dönmediyse çalışma adındaki etiketle bulunur
        time.sleep(BEKLE)
        for c in github('GET', '/workflows/' + IS_AKISI + '/runs?event=workflow_dispatch&per_page=10').get('workflow_runs') or []:
            if etiket in (c.get('display_title') or ''):
                return c['id'], c.get('html_url')
    return None, None


def github_dene():
    kimlik, sayfa = tetikle({'sinama': True}, True)
    yaz('GitHub denemesi başlatıldı.', sayfa or '')
    son = time.time() + 24 * BEKLE
    while kimlik and time.time() < son:
        time.sleep(BEKLE)
        c = github('GET', '/runs/%s' % kimlik)
        if c.get('status') == 'completed':
            if c.get('conclusion') != 'success':
                raise Hata('GitHub denemesi başarısız; büyük olasılıkla SC_ZIP_PAROLA GitHub\'da yok ya da farklı. Ayrıntı: %s' % sayfa)
            yaz('GitHub otomatik başlatma çalışıyor.')
            return
    yaz('UYARI: GitHub denemesinin sonucu zamanında gelmedi; derleme sürüyor.')


def deneme():
    eksik = [k for k in ('SC_UNITY_KEY_ID', 'SC_UNITY_KEY_SECRET') + (() if os.environ.get('SC_ELLE') == '1' else ('SC_GITHUB_TOKEN', 'SC_ZIP_PAROLA'))
             if not os.environ.get(k, '').strip()]
    if eksik:
        raise Hata('Unity Cloud → iOS yapılandırması → Advanced settings → Environment variables bölümünde eksik: ' + ', '.join(eksik))
    oto = otomatik()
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
        ad = 'yukleme_denemesi_' + secrets.token_hex(3)
        yukle(kok, ad, 'deneme.txt', y)
        # GitHub'ın yapacağı indirme: bağlantı anahtarsız açılıyor mu, içerik aynı mı
        b, _ = baglanti(kok, ad)
        if not b:
            raise Hata('Dosya yüklendi ama Unity indirme bağlantısı vermedi.')
        g = os.path.join(t, 'geri.txt')
        s, _, _ = curl('GET', b, cikti=g, kimlik=False, sure=60)
        if s != 200 or open(g, 'rb').read() != open(y, 'rb').read():
            raise Hata('Yüklenen dosya bağlantısından geri inmedi (HTTP %s).' % s)
        yaz('Yüklenen dosya bağlantısından geri indi.')
    if oto:
        github_dene()
    else:
        yaz('GitHub otomatik başlatma kapalı (SC_GITHUB_TOKEN ve SC_ZIP_PAROLA boş).')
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
    b, ozet = baglanti(kok, AD)
    if not b:
        raise Hata('ZIP yüklendi ama Unity indirme bağlantısı vermedi.')
    if otomatik():
        try:
            _, sayfa = tetikle({'baglanti': b, 'md5': ozet}, False)
            yaz('GitHub IPA işi KENDİLİĞİNDEN BAŞLADI:', sayfa or 'GitHub → Actions → Xcode projesinden IPA')
            return
        except Hata as e:
            yaz('UYARI: GitHub işi başlatılamadı:', e, 'ZIP hazır; aşağıdaki bağlantıyla elle başlatın.')
    yaz('XCODE ZIP BAĞLANTISI (GitHub iş akışına yapıştırın, kimseyle paylaşmayın):')
    print(b, flush=True)


def indir(hedef):
    url, ozet = os.environ.get('SC_BAGLANTI', '').strip(), None
    if os.environ.get('SC_SIFRELI', '').strip():
        b = coz(os.environ['SC_SIFRELI'])
        url, ozet = str(b.get('baglanti') or ''), b.get('md5')
        if not url:
            raise Hata('Şifreli girdide bağlantı yok.')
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
        elif k == ['coz']:
            coz(ortam('SC_SIFRELI'))
            yaz('Şifre çözüldü: parola iki yerde aynı.')
        elif len(k) == 2 and k[0] == 'indir':
            indir(k[1])
        else:
            raise Hata('Kullanım: deneme | yukle KLASÖR | coz | indir DOSYA')
    except Hata as e:
        yaz('HATA:', e)
        sys.exit(1)
