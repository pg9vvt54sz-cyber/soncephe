# SON CEPHE – Kendi sunucunda (VPS) çalıştırma

Bu paket, oyunun tarayıcı sürümünü ve çok oyunculu sunucusunu içerir:

| Klasör | Ne işe yarar |
|---|---|
| `web/` | Oyunun kendisi (three.js, modeller, sesler). Telefonda tarayıcıdan oynanır. |
| `sunucu/` | Node.js sunucusu: oyunu yayınlar, arkadaş ekleme, hesapları tutar ve 100 kişilik maçları (botlar, hasar, araçlar, ganimet) hesaplar (WebSocket `/ws`). |
| `kurulum.sh` | Ubuntu/Debian VPS'e tek komutla kurulum (Node.js, servis, isteğe bağlı HTTPS). |
| `Dockerfile`, `docker-compose.yml` | Docker ile çalıştırmak istersen. |
| `uygulama/` | iPhone (imzasız IPA), Android (APK) ve Windows (`uygulama/windows`, Electron) uygulamaları; ortak güncelleme kodu `uygulama/ortak`. |
| `.github/workflows/uygulama.yml` | GitHub'da IPA, APK ve Windows kurulumunu otomatik derleyen iş akışı. |
| `derlenmis/SonCephe.apk` | Hazır Android APK (bu ortamda derlendi). Sunucu adresi uygulamada **Arkadaşlar → Oyun sunucusu** alanından girilir. |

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
sudo bash kurulum.sh
```

Oyun adresi: **http://SUNUCU_IP:8080**

> HTTPS olmadan iPhone'da oyun açılır ve oynanır. Ancak **ana ekrana tam ekran uygulama gibi ekleme** ve **jiroskop** için HTTPS (alan adı) gerekir.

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
| Oyuncu kayıtlarının yedeği | `/opt/soncephe/sunucu/veri/oyuncular.json` |

**Güncelleme:** Yeni paketi aç ve `sudo bash kurulum.sh` (alan adınla) komutunu yeniden çalıştır. Oyuncu kayıtları silinmez.

### c) Docker ile
```bash
docker compose up -d
```
Adres: `http://SUNUCU_IP:8080`. HTTPS için önüne kendi ters vekil sunucunu (Caddy/Nginx) koy.

## 3. iPhone'da oynama

1. Safari'de oyun adresini aç.
2. Paylaş düğmesi → **Ana Ekrana Ekle**. Oyun tam ekran, yatay açılır.
3. Arkadaşlarına aynı adresi gönder. Lobide **Arkadaşlar** → 9 haneli oyuncu ID'si ile ara → istek gönder → kabul → takıma davet → lider **BAŞLAT**.

Her cihaz kendi oyuncu kimliğini tarayıcıda saklar. Safari verileri silinirse yeni ID alınır.

## 4. İmzasız IPA (iPhone) ve APK (Android)

IPA'yı yalnızca Mac'teki Xcode derleyebilir. Bu yüzden derleme GitHub'ın ücretsiz Mac makinesinde yapılır:

1. GitHub'da **açık (public)** bir depo oluştur (açık depoda Mac dakikaları ücretsizdir).
2. Bu paketin içeriğini depoya yükle. `.github` klasörü de gitmeli.
3. Depoda **Actions** → **SON CEPHE Uygulama Derleme** → **Run workflow**.
4. **sunucu** kutusuna oyun sunucunun adresini yaz:
   - alan adınla: `wss://oyun.alanadin.com/ws`
   - alan adı yoksa: `ws://SUNUCU_IP:8080/ws`

   Boş da bırakabilirsin: adres sonradan uygulamada **Arkadaşlar → Oyun sunucusu** alanından girilebilir.
5. Yaklaşık 10–20 dakika sonra sayfanın altındaki **Artifacts** bölümünden indir:
   - `SonCephe_iOS_imzasiz` içinde `SON_CEPHE.ipa`
   - `SonCephe_Android` içinde `SON_CEPHE.apk`
   - `SonCephe_Windows` içinde `SON_CEPHE_Setup.exe`
6. IPA'yı kendi yönteminle imzala ve yükle.

Uygulama ayarları:
- Paket kimliği `com.soncephe.oyun`, ad "Son Cephe".
- Yalnızca yatay ekran, tam ekran.
- Oyun dosyaları uygulamanın içindedir, sunucuya yalnızca çok oyunculu bağlantı için gidilir.

Mac'te elle derlemek istersen:

```bash
cd uygulama
npm install
bash hazirla.sh wss://oyun.alanadin.com/ws
npx cap add ios
bash ios_ayarla.sh
npx cap sync ios
npx cap open ios
```

Ayrıca: Unity sürümü (ayrı ZIP'teki `SonCephe` klasörü) için de `SonCephe/.github/workflows/derleme.yml` ve `SonCephe/Tools/Derleme/ipa_olustur.sh` vardır. O yol Unity lisansı ister.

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

Uygulama (APK, IPA, EXE) bütün oyun dosyalarını içinde taşır. Her açılışta sunucudaki `/paket.json` listesine (her dosyanın yolu, boyutu, SHA-256 özeti) bakar:

- Değişen dosya yoksa hiçbir şey inmez ve indirme yazısı çıkmaz.
- Varsa yalnız değişen dosyalar iner, uygulamanın kalıcı klasöründe saklanır. Yarım kalan indirme kaldığı yerden sürer, her dosyanın özeti denetlenir.
- Yeni sürüm açılamazsa uygulama önceki sürüme kendisi döner. Sunucuya ulaşılamazsa eldeki sürüm açılır. Maç sırasında güncelleme yapılmaz.

Liste `kurulum.sh` çalışınca kendiliğinden yenilenir. Elle: `node sunucu/paket_uret.js web`. Dosyaları elle değiştirirsen listeyi yeniden üret; yoksa uygulamalar değişikliği almaz.

Şartlar: güncelleme yalnız `wss://` (HTTPS) adresiyle derlenen uygulamada çalışır. Uygulama kabuğunun kendisi değiştiğinde (`sunucu/paket_uret.js` ve `uygulama/ortak/guncelle.js` içindeki `KABUK` birlikte artırılır) eski uygulamalar "yeni uygulamayı kur" der.

## 5. Neyin test edildiği

Bu paketin kendi testleri (bulut ortamında, 21.12.2026):

| Durum | Ne |
|---|---|
| Test edildi | `kurulum.sh`, boş bir Ubuntu 24.04'te: Node kurulumu, dosyalar, servis kullanıcısı, sunucunun açılması ve `/saglik` yanıtı. |
| Test edildi | Docker imajı derlendi ve çalıştı: oyun sayfası, modeller, WebSocket bağlantısı, oyuncu kaydının diske yazılması. |
| Test edildi | İki ayrı tarayıcı aynı sunucuda: ID ile arama, istek, kabul, takıma davet, lider başlatınca ikisinin aynı noktadan maça girmesi, takım panelinde birbirini görmesi. Gerçek oyuncu sayısına göre bot sayısının azalması. |
| Test edildi | Haritada 8 farklı noktada yürüyüş, tam ekran harita, gece görüşü, eğilme/yatma/yan eğilme. Uygulama modunda sunucu adresi girme. |
| Test edilmedi | Gerçek bir VPS'te `systemd` servisi ve Caddy ile HTTPS (test ortamında systemd ve alan adı yoktu). |
| Derlendi | `derlenmis/SonCephe.apk`: Android SDK ile burada derlendi. Paket adı, yatay ekran ve oyun dosyaları kontrol edildi. Hata ayıklama anahtarıyla imzalı, doğrudan kurulabilir. Gerçek telefonda denenmedi. |
| Test edilmedi | GitHub'da IPA/APK iş akışı. Bu ortamda Mac yok, bu yüzden IPA burada üretilemedi. |
| Test edilmedi | Gerçek iPhone'da performans. Testler yazılımsal grafikle yapıldı. |

Bilinen sorunlar:
- Askerin sağ kalçasının yanında küçük, havada duran bir parça görünebiliyor; kaynağı bulunamadı.
- Çevrimiçi maçta düşmanlar, hasar ve ganimet sunucuda hesaplanır; herkes aynısını görür.

## 6. APK'yı sunucuda derleme
```bash
bash apk_derle.sh ws://SUNUCU_IP:8080/ws
```
Android SDK ve Java kurulur (ilk sefer ~10 dk, ~3 GB). APK: `derlenmis/SonCephe.apk`, telefondan indirme: `http://SUNUCU_IP:8080/indir/SonCephe.apk`.
IPA Linux sunucuda derlenemez (Apple yalnızca macOS/Xcode'a izin verir): bölüm 4'teki GitHub yolunu kullan.
