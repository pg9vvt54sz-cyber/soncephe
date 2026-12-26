# SON CEPHE – Kendi sunucunda (VPS) çalıştırma

Bu paket, oyunun tarayıcı sürümünü ve çok oyunculu sunucusunu içerir:

| Klasör | Ne işe yarar |
|---|---|
| `web/` | Oyunun kendisi (three.js, modeller, sesler). Telefonda tarayıcıdan oynanır. |
| `sunucu/` | Node.js sunucusu: oyunu yayınlar, arkadaş ekleme, hesapları tutar ve 100 kişilik maçları (botlar, hasar, araçlar, ganimet) hesaplar (WebSocket `/ws`). |
| `kurulum.sh` | Ubuntu/Debian VPS'e tek komutla kurulum (Node.js, servis, isteğe bağlı HTTPS). |
| `Dockerfile`, `docker-compose.yml` | Docker ile çalıştırmak istersen. |
| `uygulama/` | iPhone (imzasız IPA), Android (APK) ve Windows (`uygulama/windows`, Electron) uygulamaları; ortak güncelleme kodu `uygulama/ortak`. |
| `.github/workflows/mobil.yml` | GitHub'da Android ve iPhone uygulamasını derleyip benzeticide deneyen iş akışı (Windows: `uygulama.yml`). |
| `mobil.sh` | VPS'te: uygulama durumu, tarayıcıyı kapatma / açma. |
| `apk_paketle.sh`, `uygulama/kabuk/` | Android uygulamasını sunucuda hazırlar ve `/indir/` altında yayınlar (kurulum.sh kendisi çalıştırır). |

Gereken: Ubuntu 20.04+ veya Debian 11+ bir VPS, en az 1 GB RAM. Oyun dosyaları yaklaşık 96 MB.

---

## 1. Dosyaları VPS'e yükle

Bilgisayarın yoksa iPhone'dan şu yollardan biri:

- **VPS sağlayıcının paneli:** Çoğu panelde (Hetzner, Contabo, DigitalOcean, Hostinger…) dosya yöneticisi veya web konsolu vardır. ZIP'i oradan yükle.
- **iPhone SSH uygulaması:** SFTP destekleyen bir SSH uygulamasıyla ZIP'i Dosyalar uygulamasından VPS'e gönder.
- **GitHub üzerinden:** Paket bir GitHub deposundaysa VPS'te `git clone DEPO_ADRESI` yeterli.

Sonra VPS'te (SSH ile):

```bash
sudo apt-get install -y unzip
unzip SonCephe_VPS.zip
cd SonCephe_VPS
```

## 2. Kur

### a) Alan adın varsa (önerilen)
Alan adının (ör. `oyun.alanadin.com`) A kaydını VPS'in IP adresine yönlendir, birkaç dakika bekle, sonra:

```bash
sudo bash kurulum.sh oyun.alanadin.com
```

Oyun adresi: **https://oyun.alanadin.com**. SSL sertifikası otomatik alınır (Caddy).

### b) Alan adın yoksa
```bash
sudo bash kurulum.sh --ip
```

Sunucunun IP adresine Let's Encrypt'ten ücretsiz, geçerli bir sertifika alınır (6 günlük; Caddy kendi yeniler). Uygulama `wss://SUNUCU_IP/ws` adresine bağlanır. 80 ve 443 kapıları dışarıya açık olmalıdır. Başka kapı: `sudo IP_KAPI=8443 bash kurulum.sh --ip`.

Alan adıyla kurunca da IP sertifikası alınır: uygulama önce IP'yi, olmazsa alan adını dener. Yani alan adı ileride kapansa da uygulama çalışır. İstemezsen `IP_HTTPS=0`. Sesli konuşma sunucusu (LiveKit) alan adı ister; yoksa ses oyun sunucusundan aktarılır.

### Sesli konuşma için kapılar
Alan adıyla kurulumda ücretsiz ses sunucusu (LiveKit) da kendi VPS'ine kurulur; anahtarı VPS'te üretilir, depoya ve uygulamaya yazılmaz. VPS sağlayıcının panelinde ayrı bir güvenlik duvarı varsa şu kapıları aç:

| Kapı | Neden |
|---|---|
| 80/TCP, 443/TCP | Oyun, hesap ve ses bağlantısının kurulması |
| 7882/UDP | Ses (asıl yol) |
| 7881/TCP | UDP kapalı ağlarda ses |
| 3478/UDP | Bazı mobil ağlarda ses (TURN) |

7880 kapısını dışarı açma. Ses sunucusunu istemiyorsan: `SES=0 bash kurulum.sh oyun.alanadin.com`. Kaldırmak için: `bash livekit_kaldir.sh`. Caddy'de başka sitelerin varsa korunur; eski ayar `/etc/caddy/Caddyfile.yedek-…` olarak saklanır.

Kurulum bitince betik oyun adresini yazar. Sunucu her açılışta kendiliğinden başlar.

| İşlem | Komut |
|---|---|
| Durum | `systemctl status soncephe` |
| Kayıtlar | `journalctl -u soncephe -f` |
| Yeniden başlat | `sudo systemctl restart soncephe` |
| Sağlık kontrolü | `curl http://127.0.0.1:8080/saglik` |
| Hesaplar ve oyuncu kayıtları | `/opt/soncephe/sunucu/veri/` |

**Güncelleme:** Yeni paketi aç ve `sudo bash kurulum.sh` (alan adınla) komutunu yeniden çalıştır. Oyuncu kayıtları silinmez.

Güncelleme sırasında betik kendiliğinden şunları yapar:

- Yeni sürümü önce ayrı bir kapıda, boş ve geçici bir veri klasörüyle dener. Açılmazsa durur; canlı oyun değişmez.
- Oyuncu olsa da beklemez ve kimseyi düşürmez: yeni sürüm ayrı süreçte açılır, bağlantıları devralır; süren maçlar eski süreçte biter (`sunucu/kok.js`, `sunucu/devir.js`). Yalnız bu düzene ilk geçişte hizmet bir kez yeniden başlar.
- Çalışan sürümü `/opt/soncephe_onceki` olarak saklar (yalnız bir adet). Yeni sürüm 30 saniye içinde açılmazsa ona kendiliğinden döner.
- Sonradan elle dönmek istersen: `sudo bash kurulum.sh --geri` (hesaplar ve oyuncu verisi değişmez)

**Günlük yedek:** Her gece 04.20-04.30 arasında (sunucu saatiyle) `/opt/soncephe_yedek/gunluk-YYYYAAGG.tar.gz` yazılır, en yeni 7'si kalır; klasörü yalnız root okur. Kurulumdan önce alınan `hesaplar-…tar.gz` yedekleri de oradadır (en yeni 5).

| İşlem | Komut |
|---|---|
| Şimdi yedek al | `sudo node /opt/soncephe/sunucu/yedek.js /opt/soncephe_yedek /opt/soncephe/sunucu/veri --zorla` |
| Yedek zamanlayıcısı | `systemctl list-timers soncephe-yedek` |
| Yedeği geri yükle | `sudo systemctl stop soncephe`, sonra `sudo tar -xzf /opt/soncephe_yedek/gunluk-YYYYAAGG.tar.gz -C /opt/soncephe/sunucu`, sonra `sudo chown -R soncephe: /opt/soncephe/sunucu/veri`, sonra `sudo systemctl start soncephe` |

Geri yükleme, yedekten sonraki kazanımları siler; yalnız veri bozulursa kullan.

### Kalabalık: kaç oyuncu, hangi sunucu

Aynı anda açılabilecek maç sayısını sunucu kendi işlemci ve belleğine göre belirler (çekirdek × 14, bellek yetiyorsa). İşlemci %80'i geçerse yeni maçlar sıraya girer; süren maçlar etkilenmez.

| Çekirdek / bellek | En çok maç |
|---|---|
| 2 / 4 GB | 28 |
| 4 / 8 GB | 56 |
| 8 / 16 GB | 112 |

Bu tablo yalnız üst sınırdır; dolu maçlarda işlemci koruması daha önce devreye girer. Ölçülen, 4 çekirdekli deneme makinesi: 1.000 oyuncu rahat (işlemcinin yaklaşık yarısı), 2.000 oyuncu sınırda (paketler seyrekleşiyor). Sonuçlar `PERFORMANCE_REPORT.md` içinde. Sesli konuşma bu ölçüme dahil değildir; işlemci ve internet hattı payı bırak. 1.000 oyuncunun oyun verisi yaklaşık 50 Mbit/sn gönderim ister.

**Yük kaydı:** Sunucu her dakika yükünü yazar. Özet: `sudo node /opt/soncephe/sunucu/izle.js /opt/soncephe/sunucu/veri 24` (son 24 saat). Anlık durum: `https://ALAN_ADIN/saglik`

**İkinci sunucu eklemek (isteğe bağlı):** Hesaplar ve bağlantılar ana sunucuda kalır, yeni maçlar ikinci makinede de açılır. İki makinede de aynı sürüm olmalıdır; değilse bağlantı reddedilir.

1. Ana sunucuda anahtar üret: `openssl rand -hex 24`
2. İkinci sunucuda (dosyaları kopyaladıktan ve `npm install --omit=dev` dedikten sonra) `sunucu` klasöründe: `MAC_ANAHTAR=<anahtar> node uzak.js 9100`
3. İkinci sunucunun güvenlik duvarında 9100 kapısını yalnız ana sunucunun IP adresine aç.
4. Ana sunucuda `/etc/soncephe/mac.env` dosyasına yaz (`chmod 600`): `MAC_UZAK=<ikinci sunucu IP>:9100*4` ve `MAC_ANAHTAR=<anahtar>`. `*4`, ikinci makinedeki çekirdek sayısıdır.
5. `sudo systemctl restart soncephe`

Bağlantı şifrelidir. İkinci sunucu kapanırsa yalnız oradaki maçlar biter; ana sunucu kendiliğinden yeniden bağlanmayı dener. Bu yapı aynı makinede iki ayrı işlemle denendi, iki ayrı VPS arasında denenmedi.

### c) Docker ile
```bash
docker compose up -d
```
Adres: `http://SUNUCU_IP:8080`. HTTPS için önüne kendi ters vekil sunucunu (Caddy/Nginx) koy.

## 3. Oyun yalnız uygulamada: tarayıcıyı kapatma

```bash
sudo bash /opt/soncephe/mobil.sh durum            # kaç oyuncu uygulamada, kaç oyuncu tarayıcıda
sudo bash /opt/soncephe/mobil.sh tarayici-kapat   # oyun yalnız Android ve iPhone uygulamasında açılır
sudo bash /opt/soncephe/mobil.sh tarayici-ac      # geri açar
```

- Kapatınca site yalnız "oyun artık uygulamada" sayfasını ve `/indir/` sayfasını gösterir; giriş, kayıt ve WebSocket tarayıcıya kapanır. API, yönetim, güncelleme ve maçlar sürer. Hesaplara dokunulmaz.
- Henüz hiçbir telefon yeni uygulamayla giriş yapmadıysa komut bekler: ilk uygulama girişinden sonra en geç 1 dakikada kendiliğinden kapanır.
- Denetim yalnız `User-Agent`a bakmaz: uygulama, telefonun güvenli anahtar kasasındaki bir anahtarla sunucunun tek kullanımlık sorusunu imzalar. Oturum o telefona bağlıdır. Android'de Google'ın donanım belgesi de denetlenir ve sayılır. iPhone'da aynı kanıt (App Attest) ücretli Apple hesabı ister; o zamana kadar iPhone'da yalnız cihaz anahtarı vardır.
- Uygulamayı Google Play'den yayınlarsan Play'in imza özetini tanıt: `sudo bash mobil.sh imza-ekle SHA256`.

## 4. Android uygulaması (APK) ve kendiliğinden güncelleme

`kurulum.sh` bitince Android uygulaması arka planda hazırlanır (1-3 dakika). Oyunculara şu sayfayı ver:

**https://oyun.alanadin.com/indir/index.html**

- Oyuncu APK'yı **bir kez** bu sayfadan kurar. Sonra sen `git pull && sudo bash kurulum.sh oyun.alanadin.com` yaptığında oyuncu oyunu açınca **"Yeni sürüm 31.1 (sende 31.0)"** ekranını ve **"Oyunu güncelle"** butonunu görür. Yalnız değişen dosyalar iner, sonra oyun açılır. Hesap açık kalır.
- Uygulamanın kendisi (yerel kod) değiştiyse aynı butonla yeni APK iner, SHA-256 özeti ve imzası denetlenir, Android'in kurulum ekranı açılır. **Android sessiz kuruluma izin vermez:** oyuncu ilk seferde "Bu kaynaktan izin ver"i açar, sonra "Güncelle"ye basar.
- Maçta, eşleşirken ve yarım kalan maça dönerken güncelleme sorulmaz.
- iPhone uygulaması (IPA) kendini yenileyemez (Apple izin vermez). Orada oyun dosyaları aynı ekranla güncellenir; yalnız kabuk değişirse "yeni IPA'yı kur" yazısı çıkar.
- Güncelleme listesi sunucudaki özel anahtarla imzalanır (`/etc/soncephe/guncelleme/ozel.pem`). Uygulama yalnız bu imzayı taşıyan listeyi kurar. **Bu klasörü de yedekle:** kaybolursa kurulu uygulamalar yeni güncelleme almaz, yeniden kurmak gerekir.

**Tarayıcı ve Cloudflare.** Site Cloudflare'in arkasındaysa da güncellemeden sonraki ilk açılışta yeni kod gelir: sayfa sürümünü kendisi denetler, eski kopyaları yeniler ve bir kez yeniden açılır. Yine de eski görsel görünürse Cloudflare panelinde Caching → Purge Everything'e bir kez bas.

**İmza anahtarı (önemli).** Android bir uygulamanın üstüne yalnız **aynı anahtarla** imzalanmış olanı kurar. Anahtar ilk kurulumda sunucuda üretilir: `/etc/soncephe/apk/` (yalnız root okur). Depo herkese açık olduğundan anahtar depoya konmaz.

- Bu klasörü **bir kez yedekle** (iki dosya: `anahtar.p12`, `parola`). VPS'i değiştirirsen `kurulum.sh`'tan önce aynı yere geri koy. Kaybolursa herkes uygulamayı silip yeniden kurmak zorunda kalır.
- **Daha önce kurulan APK'lar** (GitHub'dan inen ya da elle gönderilen) başka anahtarla imzalıydı. Onları kullananlar **bir kez** eski uygulamayı silip yeni APK'yı kurmalı ve giriş yapmalıdır. Hesap ve ilerleme sunucuda durur.

| İşlem | Komut |
|---|---|
| Hazırlık günlüğü | `cat /var/log/soncephe-apk.log` |
| APK'yı elle yeniden hazırla | `sudo bash apk_paketle.sh wss://oyun.alanadin.com/ws` |
| APK hazırlamadan kur | `sudo APK=0 bash kurulum.sh oyun.alanadin.com` |

Geliştirici notu: `uygulama/kabuk/android.kabuk`, uygulamanın oyun dosyası ve imza içermeyen derlenmiş hâlidir (3 MB). `uygulama/yerel/android`, `android_ayarla.sh`, `manifest_ayarla.js`, `package.json` ya da `capacitor.config.json` değişirse `surum.txt` artırılıp `bash uygulama/kabuk/kabuk_yap.sh` ile yeniden derlenir. Oyuncuya yeni APK yalnız kabuğun sürüm kodu büyüyünce önerilir.

## 4b. GitHub derlemesi (kabuk, APK, AAB, IPA)

`uygulama/` değişip `claude/mobil` dalına gönderilince **SON CEPHE Mobil** iş akışı çalışır: Android ve iPhone kabuklarını derler, Android ve iPhone benzeticisinde oyunu baştan sona dener (açılış, kayıt, iki oyunculu maç, dokunma, arka plan, kopan bağlantı, güncelleme, geri dönüş) ve sonucu **Releases** altında ön sürüm olarak yayınlar.

| Dosya | Ne işe yarar |
|---|---|
| `android.kabuk`, `ios.kabuk` ve `.json`ları | `uygulama/kabuk/` klasörüne konur; sunucu bunlardan APK ve IPA yapar |
| `SON_CEPHE-imzasiz.aab` / `SON_CEPHE.aab` | Google Play. İmza için depo gizli değerleri: `ANDROID_YUKLEME_ANAHTARI`, `ANDROID_YUKLEME_PAROLA` |
| `SON_CEPHE-imzasiz.ipa` / `SON_CEPHE.ipa` | iPhone. İmza için: `IOS_SERTIFIKA`, `IOS_SERTIFIKA_PAROLA`, `IOS_PROFIL`, `IOS_TAKIM` (ücretli Apple Developer hesabı) |

Gizli değerler yalnız **Settings → Secrets and variables → Actions** altına yazılır; dosyaya ya da sohbete yazılmaz.

Mağaza paketlerinde (`MAGAZA=1`) uygulama kendini kurmaz; yerel kod değişince mağazadan güncellenir. Oyun dosyaları yine oyun içinden güncellenir.

### Windows kurulumu (SON_CEPHE_Setup.exe)

Windows 10 veya 11, 64 bit. Dosyaya çift tıkla, klasörü seç, kur. Masaüstüne ve Başlat menüsüne **SON CEPHE** kısayolu gelir. "Yalnız benim için" seçilirse yönetici izni gerekmez.

**"Windows kişisel bilgisayarınızı korudu" uyarısı:** Kurulumun ücretli kod imza sertifikası yoktur, bu yüzden SmartScreen ilk açılışta mavi bir uyarı gösterebilir. **Ek bilgi (Diğer bilgiler)** → **Yine de çalıştır**. Tarayıcı "yaygın olarak indirilmiyor" derse indirilen dosyanın menüsünden **Sakla** seç. Dosyayı yalnız kendi derlemenden ya da güvendiğin yerden al. Uyarıyı kaldırmanın yolu sertifika almaktır.

- Tam ekran açılır. **F11** ya da **Alt+Enter** pencere kipine geçirir; Ayarlar → Grafik → Ekran bölümünde pencere boyu ve 3B çözünürlük seçilir.
- Oyun dosyaları bilgisayardaki klasörden okunur; işlemci, bellek ve ekran kartı oyuncunun bilgisayarındandır.
- Güncellenen dosyalar, ayar ve günlük: `%APPDATA%\SON CEPHE` (günlük: `gunluk.txt`). Kaldırma bu klasörü silmez.

Elle derlemek için (Windows'ta Git Bash ya da Linux):

```bash
cd uygulama/windows
npm install
bash hazirla.sh wss://oyun.alanadin.com/ws
npm run kur        # çıktı: cikti/SON_CEPHE_Setup.exe
```

### Uygulamalar nasıl güncellenir

APK, IPA ve EXE bütün oyun dosyalarını içinde taşır: oyuncu bir kez kurar, sonra yalnız değişen dosyalar iner. Daha küçük kurulum istersen `KUCUK=1 bash hazirla.sh …`: haritalar, araçlar, karakterler ve desenler dışarıda kalır, oyuncu lobideki **İNDİR** sayfasından bir kez indirir (tanım: `web/paketler.js`). Uygulama her açılışta sunucudaki `/paket.json` listesine (her dosyanın yolu, boyutu, SHA-256 özeti) bakar:

- Değişen dosya yoksa hiçbir şey inmez ve indirme yazısı çıkmaz.
- Varsa "Yeni sürüm" ekranı çıkar; "Oyunu güncelle"ye basılınca yalnız değişen dosyalar iner, uygulamanın kalıcı klasöründe saklanır. Yarım kalan indirme kaldığı yerden sürer, her dosyanın özeti denetlenir.
- Yeni sürüm açılamazsa uygulama önceki sürüme kendisi döner. Sunucuya ulaşılamazsa eldeki sürüm açılır. Maç sırasında güncelleme yapılmaz.

Liste `kurulum.sh` çalışınca kendiliğinden yenilenir. Elle: `node sunucu/paket_uret.js web`. Dosyaları elle değiştirirsen listeyi yeniden üret; yoksa uygulamalar değişikliği almaz.

Şartlar: güncelleme yalnız `wss://` (HTTPS) adresiyle hazırlanan uygulamada çalışır. Uygulama kabuğunun kendisi değiştiğinde (`sunucu/paket_uret.js` ve `uygulama/ortak/guncelle.js` içindeki `KABUK` birlikte artırılır) eski uygulamalar "yeni uygulamayı kur" der.

## 5. Neyin test edildiği

Bu paketin kendi testleri (bulut ortamında, 21.12.2026):

| Durum | Ne |
|---|---|
| Test edildi | `kurulum.sh`, boş bir Ubuntu 24.04'te: Node kurulumu, dosyalar, servis kullanıcısı, sunucunun açılması ve `/saglik` yanıtı. |
| Test edildi | Docker imajı derlendi ve çalıştı: oyun sayfası, modeller, WebSocket bağlantısı, oyuncu kaydının diske yazılması. |
| Test edildi | İki ayrı tarayıcı aynı sunucuda: ID ile arama, istek, kabul, takıma davet, lider başlatınca ikisinin aynı noktadan maça girmesi, takım panelinde birbirini görmesi. Gerçek oyuncu sayısına göre bot sayısının azalması. |
| Test edildi | Haritada 8 farklı noktada yürüyüş, tam ekran harita, gece görüşü, eğilme/yatma/yan eğilme. Uygulama modunda sunucu adresi girme. |
| Test edilmedi | Gerçek bir VPS'te `systemd` servisi ve Caddy ile HTTPS (test ortamında systemd ve alan adı yoktu). |
| Test edilmedi | Gerçek iPhone'da performans. Testler yazılımsal grafikle yapıldı. |

Bilinen sorunlar:
- Askerin sağ kalçasının yanında küçük, havada duran bir parça görünebiliyor; kaynağı bulunamadı.
- Çevrimiçi maçta düşmanlar, hasar ve ganimet sunucuda hesaplanır; herkes aynısını görür.

## 6. Android yerel kodunu sunucuda derleme (genelde gerekmez)
```bash
sudo bash apk_derle.sh wss://oyun.alanadin.com/ws
```
Android SDK ve Java kurulur (ilk sefer ~10 dk, ~3 GB, en az 2 GB RAM). Yalnız `uygulama/yerel/android` kodunu değiştirdiysen kullan; imza yine `/etc/soncephe/apk` anahtarıyla atılır.
IPA Linux sunucuda derlenemez (Apple yalnızca macOS/Xcode'a izin verir): bölüm 4'teki GitHub yolunu kullan.
