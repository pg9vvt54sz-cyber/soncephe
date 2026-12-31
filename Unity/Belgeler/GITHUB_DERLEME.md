# GitHub Actions ile APK ve imzasız IPA

İş akışı: `.github/workflows/unity-paket.yml` (yalnız elle). **Hiç çalıştırılmadı.** Lisans yolu seçilmediği için "Ön denetim" bilerek durur.

## Eksik olanlar
1. **Unity lisansı.** Karar kullanıcının. Seçilen yol `Unity/Tools/Derleme/lisans_ac.sh` ve `lisans_birak.sh` olarak yazılır; gizli değerler yalnız GitHub'daki `unity-lisans` ortamında durur, depoya girmez.
2. **Run workflow düğmesi.** GitHub düğmeyi yalnız varsayılan daldaki (`main`) iş akışı için gösterir. Aynı dosya `main` dalına da konmalı (kullanıcı onayı gerekir). Kod her durumda `unity-migration` dalından alınır.

## Lisans seçenekleri (29.12.2026 araması; unity.com sayfaları buradan doğrudan açılamadı)
| Yol | Durum |
|---|---|
| Personal + GitHub makinesi | Resmî belge Personal'ı yalnız Unity Hub'da oturum açarak etkinleştiriyor. Komut satırı yolları belgesiz ve üçüncü taraf; hesap şifresi ister. Koşullar Personal ile Build Server'ı yasaklıyor, GitHub makinesinin buna girip girmediği açık değil. Kullanıcı bu yolu daha önce kaldırdı |
| Ücretli lisans (seri no ya da Build Server) | Resmî, ücretli |
| Unity Build Automation | Resmî; ayda 200 dk Windows, 100 dk Mac ücretsiz (Unity forumu). iOS için imzasız çıktı verip vermediği doğrulanmadı |

## Güvenlik
- Depo herkese açık: artifact'ları GitHub hesabı olan herkes indirebilir.
- `pull_request` tetikleyicisi yok, yetki `contents: read`, yalnız GitHub'ın kendi action'ları kullanılır.
- Kalıcı Android anahtarı bağlı değil: APK, makinenin geçici hata ayıklama anahtarıyla imzalanır; yeni sürüm eskisinin üstüne kurulmaz, önce eskisi silinir.

## Karar (29.12.2026)
Kullanıcı Unity Cloud yolunu seçti: Android APK Unity Cloud'da derlenir. `unity-paket.yml` korunur, kilitli kalır. Ücretli hizmet açılmaz, şifre üçüncü taraf araca verilmez.

## iPhone: Unity Cloud + GitHub Mac (araştırma, hiçbiri denenmedi)
unity.com belgeleri buradan açılamadı; bilgiler arama özetlerinden.

- Unity Cloud'da doğrudan imzasız IPA ya da Xcode projesi seçeneği belgelerde bulunamadı. Eski forum yanıtları (4 ve 10 yıllık) "yok" diyor. iOS ayarı .p12 ve provisioning profile istiyor; bunlarsız kaydedilip kaydedilmediği **bilinmiyor**.
- Belgeli açık kapı: "Post-export method", Xcode başlamadan önce Xcode projesinin yolunu alır. Yöntem projeyi ZIP yapabilir. ZIP'in imzalama düşerse indirilebilir kalıp kalmayacağı bilinmiyor.
- Xcode projesi elde olursa kalan adım Unity lisansı istemez: `ipa_olustur.sh` standart Mac makinesinde `CODE_SIGNING_ALLOWED=NO` ile derler (`unity-paket.yml` içindeki `ipa` işi). Gerçek Unity projesiyle denenmedi.
- Taşıma: ZIP elle GitHub Release'e konabilir (dosya sınırı 2 GB) ya da yöntem kendisi yükler. İkincisi Unity Cloud'a depoya yazabilen bir GitHub anahtarı koymayı gerektirir.
- Ücretsiz Mac süresi ayda 100 dk; sıfırdan içe aktarma ve IL2CPP'nin buna sığacağı bilinmiyor.

Sıra: (1) Android #6 sonucu, (2) kullanıcı Unity Cloud'da iOS ayarının imza dosyasız kaydedilip kaydedilmediğine bakar, derleme başlatmaz, (3) kaydediliyorsa ZIP yöntemi ve yalnız Mac adımını çalıştıran ayrı iş akışı yazılır.

### Güncelleme: Cloud iOS ayarı imzasız kaydedilmiyor (kullanıcı denedi, 29.12.2026)
Credentials alanı zorunlu; yukarıdaki sıranın 2-3. adımı düştü. Ücretli Apple üyeliği alınmayacak. Bütün yollarda son adım aynı: Xcode projesi → GitHub Mac'inde `ipa_olustur.sh`. Açık soru yalnız Xcode projesinin nerede üretileceği. Hiçbiri denenmedi.

| Yol | Lisans | Bilinmeyen |
|---|---|---|
| 1. Ödünç bilgisayar (Windows/Mac), Unity Hub'da kullanıcının oturumu, menü "Son Cephe → Derleme → iOS Xcode Projesi" | Personal'ın belgeli kullanımı | Forumda Windows'ta bozuk Xcode projesi bildirimi var; bizimki denenmedi |
| 2. Unity Cloud'da imza istemeyen ayrı bir yapılandırma, içinde iOS dışa aktarma | Unity'nin kendi lisanslı hizmeti; bu kullanım belgelenmemiş, Unity'ye sorulmalı | O makinede iOS modülü var mı (`BuildPipeline.IsBuildTargetSupported`), ek dosya indirilebiliyor mu, ücretsiz dakika yeter mi |
| 3. GitHub Codespaces'te uzak masaüstü, Hub'a kullanıcı kendi girer, dışa aktarma elle | Belirsiz: Unity belgeleri kapsayıcıda (Docker) Personal'ın desteklenmediğini yazıyor | Hub oturumu, disk, bellek; ücretsiz kota ayda 120 çekirdek-saat, 15 GB-ay |

Elenenler: GitHub Actions'ta Personal (Build Server Personal'da yasak, komut satırı etkinleştirmesi belgesiz, şifre ister); sahte ya da başkasına ait imza dosyası (Apple koşulları); Student ve Education (iOS sorununu çözmez); Unity Pro ve kiralık Mac (ücretli).

### Güncel öneri: Siboot + Unity Cloud (29.12.2026, denenmedi)
Kullanıcının bilgisayarı yok, bu yüzden 1. yol düştü. 3. yol da düştü: Codespaces bir kapsayıcı; Unity belgeleri kapsayıcıda hem Personal'ı hem grafik arayüzlü Editor'ü desteklenmiyor sayıyor.

Kullanıcı IPA'yı Siboot (`github.com/FrizzleM/siboot`) ile kendi Apple hesabıyla imzalıyor. Siboot'un belgesine göre ücretsiz hesabın **gerçek** sertifikası `.p12` (Tools > Certificates > Export), profili `.mobileprovision` (Settings > Developer portal > App IDs) olarak kaydedilebiliyor. Unity Cloud'un Credentials alanı bu iki dosyayı istiyor. Böylece IPA'yı lisanslı Unity Cloud doğrudan üretir; GitHub Mac adımı gerekmez. Çıkan IPA kullanıcının sertifikasıyla imzalı olur, Siboot yeniden imzalar.

Bilinmeyenler: Unity Cloud ücretsiz hesabın dosyalarını kabul ediyor mu (Unity belgesi Apple Developer Program'dan söz ediyor); ayda 100 dakika Mac süresi yetiyor mu; Siboot bu boyutta IPA'yı işliyor mu. Ücretsiz hesapta profil 7 gün geçerli, derleme bu sürede bitmeli. Uygulama kimliği `com.soncephe.unity`, Pre-export method Android ile aynı.
Tutmazsa: imzasız yapılandırmada iOS dışa aktarma (2. yol); önce Unity desteğine yazılı sorulur.
`.p12`, `.mobileprovision` ve parolaları depoya ya da sohbete konmaz; depo herkese açıktır.

## Rehine Kurtarma ile ortak yeni yol (31.12.2026)
Eski iki yapılandırmaya (`son-cephe-android`, `son-cephe-ios`) dokunulmadı. Yanlarına `claude/gifted-keller-gatrln` dalını derleyen iki yenisi eklendi: **`SC Android APK`** (`sc-android-apk`) ve **`SC iOS Xcode`** (`sc-ios-xcode`). Otomatik derleme kapalı.

- iOS: anahtar gerekmez. Xcode projesini Unity Cloud'un kendi `uploadXcodeProject` ayarı yapıya ekler (`SCXcodeAktar.Yerlesik`; dört `SC_` değişkeni boşken geçerli). Unity Cloud imza kaydı bağlanmadan iOS derlemesini başlatmıyor (HTTP 409, Rehine'de görüldü); kayıt bağlanmalı. Bağlansa da imzalamanın başarısız olması, yapının kırmızı bitmesi beklenir.
- IPA: o dalda `unity-xcode-ipa.yml`, `oyun` = `SonCephe`, `baglanti` = yapının Xcode ZIP bağlantısı. Çıktı `SonCephe_imzasiz_ipa`. Paket kimliği yanlışsa iş durur.
- İki oyun aynı anda derlenmez; Unity Cloud'da biri bitmeden öteki başlatılmaz, GitHub'da ortak sıra vardır.
- **Durum: SON CEPHE için henüz çalıştırılmadı.**

## GEÇERLİ YOL: Xcode projesi Unity Cloud'dan, imzasız IPA GitHub Mac'inden (29.12.2026)
Yukarıdaki Siboot + Unity Cloud imzalaması **kapandı**. iOS #2: "provisioning profile … is an Xcode managed profile which Unity Build Automation cannot use for signing". Ücretsiz Apple hesabı yalnız bu tür profil verir.

Unity belgeleri bu kez doğrudan okundu (docs.unity.com ve support.unity.com ortamın izinli adreslerine eklendi). Projeyi imzalamadan önce almanın yolları:

| Yol | Belge | Durum |
|---|---|---|
| **Post-export method + Artifact API** | [Post-export](https://docs.unity.com/en-us/build-automation/advanced-build-configuration/run-custom-scripts-during-the-build-process): iOS'ta Xcode projesinin yolunu, Xcode başlamadan önce verir. [Ek dosya yükleme](https://support.unity.com/hc/en-us/articles/34871575587348-How-do-I-upload-an-additional-artifact-in-Unity-Build-Automation), [API v2](https://docs.unity.com/en-us/oas-build-automation-client/2.0.0) | **Seçildi ve yazıldı.** İmzalamanın sonucuna bağlı değil |
| `uploadXcodeProject` ayarı | API v2, `settings.platform.xcode`: "upload xcode project with the build artifacts" | Resmî, ama imzalama düşünce yüklenip yüklenmediği yazmıyor; panelde görünüp görünmediği bilinmiyor |
| Özel Fastlane ayarı (Gymfile) | [Fastlane](https://docs.unity.com/en-us/build-automation/advanced-build-configuration/customize-fastlane-configurations-for-ios-builds) | İmzasız derlemeye izin verdiği yazmıyor |

Unity çalışanının 2017 tarihli [forum yanıtı](https://discussions.unity.com/t/provisioning-profile-xcode-generated-vs-apple-developer-portal-generated/672580) (arama özetinden) bu iletinin profili Xcode reddedince çıktığını söylüyor; demek ki Post-export daha önce çalışır. iOS #2 günlüğü görülmedi. Kotadan 12 dk 5 sn düştü (kullanıcı bildirdi); bu, Unity aşamasının çalıştığını düşündürür, kanıtlamaz.

### Dosyalar
- `Tools/Derleme/xcode_aktar.py`: `deneme`, `yukle`, `coz`, `indir`. Kopan yükleme kaldığı bayttan sürer, 120 sn veri akmazsa yeniden bağlanır.
- `Tools/Derleme/xcode_on_denetim.sh`: Unity başlamadan anahtarı ve yüklemeyi küçük bir dosyayla dener; olmuyorsa Mac dakikası harcanmadan durur.
- `Scripts/Editor/SCXcodeAktar.cs`: Unity Xcode projesini yazınca **kendiliğinden** çalışır (`IPostprocessBuildWithReport`); panel alanı gerekmez. Yalnız iOS'ta ve yalnız Unity Cloud'da. Eksik değişken varsa `SCBulut.OnExport` ilk adımında adını yazıp durur. Yükleme bitince yapıyı bilerek durdurur (**kırmızı görünür, beklenen sonuç**); geçerli bir profil olursa `SC_IMZALA=1` ile Xcode aşaması da sürer.
- `.github/workflows/unity-xcode-ipa.yml`: yalnız elle. ZIP'i indirir, standart Mac'te `ipa_olustur.sh` ile imzasız derler, `SonCephe_imzasiz_ipa` artifact'ını verir. Düğmesi görünsün diye aynısı `main` dalında da durur (kullanıcı izniyle yalnız bu dosya); burada değişirse oradaki de güncellenmeli, bunun için yeniden izin istenir.

### Unity Cloud: yalnız iOS yapılandırması
| Alan | Değer |
|---|---|
| Pre-Build Script (isteğe bağlı) | `Unity/Tools/Derleme/xcode_on_denetim.sh`; hatası yapıyı düşürsün diye varsa "fails build" kutusu açılır. Boşsa aynı denetim proje içe aktarıldıktan sonra yapılır |
| Pre-export method | `SonCephe.EditorTools.SCBulut.OnExport` (değişmez) |
| Post-export method (isteğe bağlı) | `SonCephe.EditorTools.SCXcodeAktar.PostExport`; doluysa ikinci kez yüklemez |
| Environment variables | `SC_UNITY_KEY_ID`, `SC_UNITY_KEY_SECRET`, `SC_GITHUB_TOKEN`, `SC_ZIP_PAROLA` |

Anahtar: Unity Dashboard → Administration → Service Accounts → yeni hesap → Create key; Manage project roles → Automation → "Automation User". Sohbete ve depoya yazılmaz.

### Otomatik başlatma (kullanıcı istedi, 29.12.2026)
ZIP yüklenince `xcode_aktar.py`, GitHub'daki "Xcode projesinden IPA" işini `workflow_dispatch` ile başlatır; elle bağlantı kopyalanmaz. Unity derlemesini yine kullanıcı elle başlatır.
- `SC_GITHUB_TOKEN`: ince ayarlı GitHub anahtarı; yalnız `soncephe` deposu, yalnız "Actions: Read and write", süreli. Kod yazamaz. `repository_dispatch` seçilmedi, çünkü depoya yazma yetkisi isterdi.
- `SC_ZIP_PAROLA`: en az 16 karakter. Unity Cloud'da ortam değişkeni, GitHub'da aynı adlı gizli değer (Settings → Secrets and variables → Actions). İndirme bağlantısı bununla şifrelenir (AES-256); Unity anahtarı GitHub'a hiç girmez.
- İş `unity-migration` dalındaki dosyayla çalışır; `main`deki eski kopya yalnız düğme içindir ve değişmesi gerekmez.
- Ön denetim, GitHub'da küçük bir "Bağlantı denemesi" çalıştırıp sonucunu bekler (en çok 2 dk). Anahtar ya da parola yanlışsa derleme başlamadan durur.
- ZIP yüklendikten sonra GitHub başlatılamazsa bağlantı yalnız Unity'nin özel günlüğüne yazılır ve iş elle başlatılabilir. GitHub'ın Unity anahtarıyla indirmesi (`UNITY_KEY_ID`, `UNITY_KEY_SECRET`, `UNITY_PROJECT_GUID`) isteğe bağlı yedektir.

### iOS #4 neden imzalamaya geçti (29.12.2026)
O yapıda `PostExport` çalışmadı. Kanıt: çalışsaydı `SC_IMZALA=1` olmadıkça her durumda hata verip dururdu; GitHub'da da Unity'den gelen ne deneme ne IPA işi var. Aktarım yalnız paneldeki alana bağlıydı ve atlandığında uyarı vermiyordu (tasarım hatası). Alanın neden etkin olmadığı (boş, kaydedilmemiş ya da eski commit) günlük görülmeden **kesin değil**. Düzeltme: yukarıdaki kendiliğinden çalışan kanca ve ön denetim. Durdurma artık `BuildFailedException` ile.

### iOS #5-#7 (29.12.2026, GitHub kayıtlarından)
#5 bağlantı denemesinde durdu (parola farklıydı). #6 ve #7'de deneme geçti: Unity anahtarı, küçük dosya yükleme, GitHub anahtarı ve parola çalışıyor. İkisinden de IPA işi gelmedi (20.46 UTC itibarıyla); nedeni Unity günlüğü görülmeden **bilinmiyor**. Olası iki açık kapatıldı: istek boyutu sınırına (HTTP 413) takılan parça küçültülür; ön denetim artık yüklenen dosyayı bağlantısından geri indirip karşılaştırır, geciken bağlantı beklenir.

### Maliyet: ücretsiz sınır AŞILMAMALI
Unity destek [yazısı](https://support.unity.com/hc/en-us/articles/56054026379540-Build-Automation-blocked-after-exceeding-Free-plan-build-minutes-in-a-previous-month): ücretsiz planda 100 Mac ya da 200 Windows dakikası aşılırsa Build Automation **ertesi ay da kapalı kalır**, ancak ödeme yöntemi eklenince açılır. Yazı Android'i ayırmıyor; o da kapanabilir. Her derlemeden önce Manage organization → Usage allowance bakılır.

### Test durumu
Belgeye göre yazılmış sahte sunucuyla 5 senaryo geçti: normal, kopan/donan bağlantı, yanlış anahtar, yetkisiz hesap, dosya sınırı. İnen içerik, çalıştırma izinleri ve bağlar aynı. C# 70/70 temiz. Otomatik başlatma sahte GitHub'la 8 senaryoda denendi (iş akışının kendi adımlarıyla): başarılı, farklı parola, geçersiz ve yetkisiz anahtar, kimlik dönmeyen yanıt, sonradan reddedilme, kısa parola, yarım ayar; gizli değer günlüklere çıkmadı. `SCXcodeAktar.cs` Unity sınıflarının taklitleriyle gerçekten çalıştırıldı, 7 senaryo doğru: panel alanı boş/dolu, eksik değişkenler, Android, `SC_IMZALA=1`, bulut dışı, ön betik geçmiş. **Gerçek Unity Cloud'da ve GitHub Mac'inde çalıştırılmadı.** Bilinmeyenler: "Automation User" rolünün yüklemeye yetip yetmediği, bağlantının geçerlilik süresi, gerçek projenin GitHub'daki Xcode ile derlenmesi.
