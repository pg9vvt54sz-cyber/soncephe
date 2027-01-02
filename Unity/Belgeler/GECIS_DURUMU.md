# Unity 6 geçişi: durum

Dal: `unity-migration`. Temel: `claude/oyun` 149.0-2 (`cf88e3b`). `web/`, `sunucu/`, `uygulama/` ve mevcut iş akışları değişmedi.

**İlk başarılı Unity derlemesi: Android #5 (29.12.2026).** Proje kurulumu, `SCDenetim`, IL2CPP ve paketleme bu derlemede geçti. Paket telefonda açılmadı: görüntü, dokunma, FPS, RAM ve ısınma **test edilmedi**. iOS derlemesi yapılmadı.

| Konu | Durum |
|---|---|
| Sürüm | 6000.3.31f1 (6.3 LTS), changeset 52445af23368 |
| Paketler | URP 17.3.0, Input System 1.20.2, AI Navigation 2.0.17, Animation Rigging 1.4.1, Test Framework 1.6.0: bu Editor'ün kendi listesiyle aynı |
| C# | 206 dosya; Editor, Android ve iOS tanımlarıyla 0 hata, 0 uyarı |
| ProjectSettings | Unity'nin bu sürümle gelen URP şablonundan; katmanlar, 6 kalite düzeyi, iOS 15+, Android 8+, ARM64, IL2CPP |
| .meta | 38 mevcut GUID korundu, eksikler üretildi (`Tools/Derleme/meta_uret.py`) |
| Paket kimliği | `com.soncephe.unity`. Yayındaki uygulama `com.soncephe.oyun`; aynı olsaydı telefonda onun üstüne kurulurdu |

## Bulutta kurulum sırasında üretilenler
Sahneler, prefablar, malzemeler ve Animator'lar `SCSetup.RunAll` ile üretilir, `SCDenetim` ile denetlenir: ayarlar, betikler, dokular, modeller, malzemeler, prefablar, karakterler, sahneler. Her sorun "dosya → nesne: neden" diye yazılır ve derleme durur. Kaynaklar değişmemişse sağlam dosyalar korunur; korunan dosyada sorun çıkarsa kurulum bir kez baştan yapılır.
İlk derlemede yalnız Lobi ve Sahne_KarakterTest vardır. Harita aktarımı ilk başarılı derlemeden sonra başlar (önce Ambar).

## Derleme: Unity Build Automation
Kullanıcı 29.12.2026'da kurdu: proje Son Cephe, dal `unity-migration`, proje klasörü `Unity`, sürüm 6000.3.31f1, Android, Windows Micro, paket kimliği `com.soncephe.unity`, Auto Build kapalı.

- **Pre-export method** alanında `SonCephe.EditorTools.SCBulut.OnExport` yazmalıdır. Sahneler depoda yoktur, bu yöntem üretir. Boşsa derleme açıklamalı hatayla durur.
- iPhone paketi için Apple Developer üyeliği ve imza dosyaları gerekir.
- `UNITY_EMAIL` / `UNITY_PASSWORD` ile GitHub Actions üzerinden lisans açma yolu kullanıcının kararıyla kaldırıldı.

Lisanssız C# denetimi sürer: `.github/workflows/unity-kontrol.yml` ya da `Tools/Derleme/derleme_denetimi.py`.

| Derleme | Sonuç |
|---|---|
| Android #3, 29.12.2026, elle başlatıldı | Başarısız: proje kurulumu durdu (aşağıda) |
| Android #4, 29.12.2026, elle başlatıldı | Başarısız: test sahnesi kurulurken `SC_YumusakNokta is not readable`. #3'ün hataları görünmedi |
| Android #5, 29.12.2026, elle başlatıldı | **Başarılı** (kullanıcı bildirdi; günlük ve hangi commit olduğu buradan görülemiyor) |
| iOS #1, elle başlatıldı | Başarısız: `HaritaCamlari.cs(20,343)` CS0234 `Unity.Mathematics`. Unity Cloud ücretsiz Apple hesabının imza dosyalarıyla yapılandırmayı başlattı; imzalama adımına gelinmedi |
| iOS #2, elle başlatıldı | Başarısız: imza profili "Xcode managed", Unity Cloud kabul etmiyor. C# hatası bildirilmedi. Yeni yol: Xcode projesi ZIP → GitHub Mac (`GITHUB_DERLEME.md`, "GEÇERLİ YOL") |
| iOS #4, elle başlatıldı | Başarısız: yine imzada. Unity aşaması bitti (kullanıcı bildirdi), Xcode ZIP aktarımı çalışmadı; nedeni ve düzeltmesi `GITHUB_DERLEME.md` → "iOS #4". #3'ün sonucu bildirilmedi |

## iOS #1'in nedeni ve düzeltmeler
| Sorun | Neden | Düzeltme |
|---|---|---|
| CS0234 `Unity.Mathematics` | Paket kuruluydu ama `SonCephe.Runtime.asmdef` ona başvurmuyordu. Unity dolaylı bağımlılığı (URP → Mathematics) derleyiciye vermez | Başvuru eklendi; paket `manifest.json`'a da açıkça yazıldı (1.3.3) |
| (Günlükte yoktu, sırada bekliyordu) `SCPerformansKurulumu.cs(163)` `GPUResidentDrawerMode` CS0012 | `SonCephe.Editor.asmdef` içinde `Unity.RenderPipelines.GPUDriven.Runtime` yoktu | Başvuru eklendi |
| Yerel ve GitHub denetimi ikisini de "temiz" gösterdi | `derleme_denetimi.py` dolaylı başvuruları ve kapalı motor modüllerini de derleyiciye veriyordu | Yalnız asmdef'te yazılı başvurular ve açık modüller verilir; olmayan başvuru adı da hatadır. Düzeltmeden önce iki hatayı aynı satırlarda üretti |

Aynı kod Android'i de durdururdu. iOS eklentilerinin çerçeveleri (Foundation, UIKit, Security) Unity'nin varsayılan Xcode listesindedir.

## Derleme #4'ün nedeni ve düzeltmeler (29.12.2026)
| Sorun | Neden | Düzeltme |
|---|---|---|
| `ArgumentException: Texture 'SC_YumusakNokta' is not readable` | `CombatEffects.SoftDot`, `Apply(false, true)` ile CPU kopyasını siliyordu; kurulum aynı dokuyu PNG'ye çeviriyor | Kurulum okunabilir kopya ister (`SoftDot(delik, true)`), oyunda kopya yine silinir. Bütün PNG'ler `SCDokuYazici` ile yazılır |
| (Günlükte yoktu, sırada bekliyordu) Test sahnesindeki nakliye uçağı malzemesiz | Modeller malzemesiz içe aktarılır, uçak doğrudan FBX'ten konuyordu | Araç prefabıyla aynı gövde, parça ve enkaz malzemeleri atanır |
| (Günlükte yoktu) Prefab örneklerine kodla verilen bağlantılar sahne kaydında kaybolabilirdi | Unity, işaretlenmeyen örnek değişikliğini kaydetmez | Sahneler `SCSahneKayit.Kaydet` ile kaydedilir; kaydedilemezse kurulum durur |
| (Günlükte yoktu) Lobi dumanı opak kareler olarak çizilirdi | Malzemesi dokusuz ve opaktı | Savaş efektlerinin saydam, yumuşak kenarlı parçacık malzemesi kullanılır |

- `kaynak_denetimi.py` "piksel" kuralı: CPU kopyası silinen dokunun okunmasını ve `SCDokuYazici` dışında PNG yazılmasını yakalar. `SCDenetim` üç efekt malzemesini ve dokularını da denetler.
- Çalışırken üretilen uçak boyası, paraşüt kumaşı ve mini harita daireleri CPU kopyasını artık tutmaz; efekt nesnesi silinince ürettiği doku ve malzemeler de silinir.

## Derleme #3'ün nedenleri ve düzeltmeler (29.12.2026)
| Hata | Neden | Düzeltme |
|---|---|---|
| `Missing Script: Bot_Tererist.prefab` | 23 bileşen sınıfı başka adlı dosyalardaydı; Unity böyle bir betiği prefaba kaydedemez | Her sınıf kendi dosyasında. Terörist ve Zombi kullanıcı isteğiyle kaldırıldı |
| `MissingComponentException: Zombi_Gece AudioSource` | `GetComponent() ?? AddComponent()`: Editor'de bulunamayan bileşen C# null'ı değildir, ekleme çalışmaz | `TryGetComponent`; aynı kalıp bütün kodda temizlendi |
| `Error assigning CUBE texture to 2D texture property` | En güçlü açıklama: elle üretilen kısa `.meta` dosyalarında doku şekli yoktu. Gerçek derlemede doğrulanacak | `.meta` dosyaları tam ayarlı; içe aktarıcı 2B'yi zorunlu kılar, denetim küp dokuyu yakalar |
| (Günlükte yoktu) | 28 harita kaplaması `.png` adlıydı, içeriği JPEG'di | Adları `.jpg` oldu, GUID'leri aynı |
| (Günlükte yoktu) | Çok malzemeli modellerde yalnız ilk yuva dolduruluyordu, kalanlar pembe çıkardı | Bütün yuvalar doldurulur |

## Denetim kayıtları
- 29.12.2026, kapsamlı düzeltmeden sonra: 50/50 C# derlemesi temiz (Editor 20, Android 15, iOS 15), kaynak denetimi 0 sorun (206 betik, 311 doku, 253 model, 53 klip). Bozuk kopyada kaynak denetimi yerleştirilen hataların hepsini yakaladı. Unity Editor bu ortamda yok: `SCDenetim`, EditMode testleri, sahne üretimi ve paket **çalıştırılmadı**; performans ölçülmedi.
- 29.12.2026, GitHub'da `Unity Kod Denetimi` (522a827): 50/50 C# derlemesi temiz, 959 varlığın tamamında `.meta` var, yinelenen GUID yok.
- Bilerek hatalı dosya eklenen kopyada denetim hatayı yakaladı (CS0029).

## 31.12.2026: Android #8 ve ilk imzasız IPA

Dal `claude/gifted-keller-gatrln`. İki paket de derlendi, bozuk olmadıkları denetlendi, **telefonda denenmedi**.

- Android: `son-cephe-android` #8 (yapılandırma değişmedi, yalnız dal başlatırken verildi). `com.soncephe.unity`, arm64, 42,4 Windows dakikası.
- iOS: `sc-ios-xcode` #2. İmzasız, profil yok, arm64, iOS 15+, 15,6 Mac dakikası. #1 imzada durdu: `customFastlaneConfigPath` depo köküne değil **proje klasörüne** göre yazılır (`Tools/Derleme/iOS/fastlane.json`).
- GitHub'ın Mac'i iki kez denendi, 15 dakikada makine verilmedi; o yol sınanmadı.
- Unity'nin indirme bağlantısı 5 dakika geçerlidir, saklanmaz. Telefona vermek için `unity-xcode-ipa.yml` işi `tasima` ve `acik_ad` ile çalıştırılır; dosya GitHub'da 7 gün durur.
- Kalan ücretsiz süre (kullanıcının verdiği 78/83 dakikadan hesaplandı): Windows yaklaşık 14, Mac yaklaşık 25 dakika (iOS #3 sonrası).
- **IPA telefonda açıldı** (kullanıcı, 31.12.2026): giriş ekranı geldi, "Sunucu adresi yok" yazdı. Kullanıcı kararı: Unity sürümü canlı oyuna bağlanır, kendi hesabıyla ve arkadaşlarıyla oynar. Adres depoda durmaz; Unity Cloud yapılandırmasındaki `SC_SUNUCU` ortam değişkeninden `SCAgKurulum` yazar (`sc-ios-xcode`, `sc-android-apk`). Canlı sunucuda bir şey değiştirilmedi.
- Canlı sunucunun kodunda "UC ile seviye al" yok; Unity'deki düğme bu durumda gizlenir.
- Unity dakikası yetmeyince adres hazır pakete sonradan yazılır: `unity-xcode-ipa.yml`, `apk_adres` (adres), `apk_is` (dosyayı taşıyan iş), IPA için `acik_ad=SonCephe.ipa`. Yalnız adres değişir (`paket_adres.py`); kod değişiklikleri bu yolla pakete girmez.
- iOS `sc-ios-xcode` #3 başarılı (16 Mac dakikası, 512.907.995 bayt): sunucu adresi, giriş ekranı ve RP düzeltmeleri içinde. Telefonda denenmedi. Oyun içi içerik güncellemesi kapalı (`SC_ICERIK_ADRES` boş).

## 31.12.2026: ilk telefon denemesi (iPhone, `SonCephe_yeni.ipa`)
Kullanıcı canlı hesabıyla girdi, maç oynadı, araç sürdü. Bildirdiği hatalar ve bulunan nedenler (düzeltmeler telefonda henüz denenmedi):

| Belirti | Neden | Düzeltme |
|---|---|---|
| Butonlar, harita, lobi, desen sayfası kayıyor ya da görünmüyor | Bir ekranın kökü olan parça (orta dayanaklı) havuzdan başka ekrana çocuk olarak veriliyor, yarım ekran kayıyordu; örtülen ekranın iç Canvas'ları açık kalıyordu | `Gorunum.kok`: dayanak her yerleşimde denetlenir; örtülen ekran `SetActive(false)` |
| Araçtan inince karakter yok | Koltukta modelin kökü dünyada yazılıyor, inince geri alınmıyordu | `AracOturus.KokSifirla` |
| Nişangâh görünmüyor | Kameranın yakın kırpması 10 cm; nişangâh göze 3,6–8 cm | Silah görünürken yakın kırpma 2,7 cm (`GozSilahi.YAKIN`) |
| İlk girişte takılma | Gölgelendirici listesi 7 sn'de bitmezse oyun sırasında sürüyordu | Yalnız yüklemede (en çok 20 sn); ilk maçta kamera yükleme arkasında çevreye bir kez döner. Kazanç ölçülmedi |
| Lobiye dönmüyor | Akışta hata bulunamadı; sonuç sayfası aynı kaymadan etkileniyordu | Kayma düzeltmesi; ikinci basış beklemeden lobiye döner |

Ayrıca: "Unity" açılış görüntüsü kapalı, uygulama adı "Son Cephe", girişte Eğitim düğmesi yok (lobide duruyor), yükleme ekranında yazı yerine altta çubuk.

iOS `sc-ios-xcode` #4 başarılı (commit `ee6d84d0`, 16,8 Mac dakikası, 512.833.818 bayt): bu düzeltmeler ve oyun içi güncelleme adresi içinde. Telefonda denenmedi. Kalan ücretsiz süre (hesap): Windows yaklaşık 14, Mac yaklaşık 8 dakika. APK aylık hak yenilenince derlenir (Android #8 42 dakika sürdü).

**iOS: yeni kuruluşta `son-cephe-ios` #1 başarılı** (31.12.2026, commit `a6215fee`, 18,0 Mac dakikası, 569.909.155 bayt, imzasız). Kullanıcı yeni kuruluşu, Unity desteğinden olumlu yanıt aldığını bildirerek kullandırdı; yanıtın kendisi görülmedi. Ayar, eski `sc-ios-xcode` ile aynı yapıldı. İkinci telefon listesinin düzeltmeleri içinde. Telefonda denenmedi.

**Açık sorun: oyun içi güncelleme bu pakette çalışmaz.** IPA'da `aa/paket_listesi.json` yok (katalog ve paketler var). `IcerikGuncelleyici.Acilis` liste yoksa güncellemeyi atlar; oyun eldeki içerikle açılır. Günlükte paketlerin üretildiği görülüyor, ama `BuildScript.buildCompleted` kancamız çalışmamış (iz yok); Unity Cloud'un kendi kodunun kancayı değiştirdiği düşünülüyor, doğrulanmadı. **Düzeltme yazıldı:** `SCIcerikListeAdimi` (Addressables'tan sonra, sıra 2) liste yoksa onu üretilen paketlerden kurup pakete ekler. iOS #1'in 269 gerçek paket adıyla denendi; Unity'de ilk sınanması Android derlemesi. Paket çıkınca `aa/paket_listesi.json` var mı bakılır.
**Ücretsiz dakika bir kez bile aşılırsa** derleme kilitlenir ve yeni ayda da açılmaz, ödeme yöntemi ister ([Unity destek](https://support.unity.com/hc/en-us/articles/56054026379540)). Yetmeyeceği belli olan derleme başlatılmaz.

## 31.12.2026: ikinci telefon listesi (kod hazır, paket yok, telefonda denenmedi)
Kullanıcının 31.12.2026'da bildirdiği hatalar ve isteklerin hepsi `claude/gifted-keller-gatrln` dalında. Aylık ücretsiz dakika yenilenince tek paket çıkar (iOS #5, sonra Android). Unity burada çalışmadığı için görüntüler yaklaşık çizicilerle bakıldı.

| Konu | Yapılan | Üretici / yer |
|---|---|---|
| Karakterler net değil | v65'te silinen asıl üniforma dokusu (dikiş, yelek, kamuflaj, bot) geri geldi; Ali ve Askim 2048; karakter dokuları akışa girmez, ASTC 4x4; tam ağ 1,6 kat uzağa; yakında dolgu ışığı az, uzakta düz renge dönüş 60 m'den sonra ve yarım; görüş açısı 80 → 75 (rakip %8 büyük). Ali'nin Çanakkale yakası çeneye batmıyor | `Tools/Aktarim/ktx_coz.mjs`, `karakter_ayrinti.py`, `uniforma_yaka.py`; `SC_Karakter.shader`, `KarakterLod.Netlik`, `SCWebDokuNetligi.Karakter`, `KontrolAyari.FovT` |
| Araçlar | Boya, cam, plaka, lamba, motor, zırh | `arac_parlat.py`, `arac_zirh.py`, `arac_moto.py`, `arac_plaka.py`, `arac_kaplama.py` (MESHOPT ister) |
| Araçtan ateş, biniş, iniş | Yan koltuk kapı üstüne oturur; biniş ve iniş hareketi. Modellerde ayrı kapı yok, kapı açılmaz | `AracOturus.cs` |
| Yardım sandığı | 1,65 kat büyük (2,25 m), içinden geçilmez, üstüne çıkılır | `YardimSandiklari.Buyutme` |
| Silah ve araç sesi | Kendi ve CC0 seslerden yeniden işlendi | `ses_silah.py`, `ses_motor.py` |
| Hareket | Joystick, duruş, zıplama, tırmanma hızlı; web'den bilerek farklı | `HareketHizi.cs`, `GercekHiz` |
| Haritalar | Görünmez engel, havada kaya, içinden geçilen moloz | `harita_onar.py` (`yer` → `HaritaGorunTesti.cs` → `kutu`); ek kutular ganimet hesabına girmez (`HaritaCarpisma.AsilEngel`) |
| Öldürme satırı | Sunucu bota ad vermiyor: istemci maça göre sabit ad verir. Bayıltılanı bitirenin kill alması `sunucu/mac.js` içinde hazır, **canlıda değil** | `Ag/BotAdlari.cs`, `sunucu/testler/bitiren.cjs` |

Web'den yeniden aktarım yapılırsa bu üreticiler yeniden koşulur; yoksa web'in eski hâli geri gelir.

## 31.12.2026: üçüncü telefon listesi (kod hazır, telefonda denenmedi)
| İstek | Yapılan | Yer |
|---|---|---|
| Haritada evler ve adlar net değil | Harita görüntüleri yeniden üretildi, evlerin dış hattı yakınlaşınca çizilir, adlar kenarlı | `is_harita_net.mjs`, `HaritaCizimi.cs` |
| Karayel'de adamlar ve ateş eden görünmüyor | Ateş eden ya da gerçekten görülen düşman haritada işaretlenir (duvar arkası değil; sunucu düşmanı en çok 440 m'den, nişanda 640 m'den yollar) | `UzakSavas.cs`, `MacHudOlay.cs` |
| Uçakta ve atlarken evler sis altında | Asıl neden kameranın uzak kırpmasıydı (yaklaşık 700 m, yüklemede bir kez yazılıyordu); havada sis ve kırpma açılır, inince yumuşakça döner | `HaritaIsik.cs` |
| Ateşte dönüş, nişanda namlu, boşta tutuş | Hızlı dönüş, namlu bakılan yere, silah göğüs hizasında | `HareketHizi.cs`, `HareketIK.cs`, `LobiTutus.Mac.cs` |
| Yerden alma yavaş | Silah, eşya, mermi üçü 0,53 sn (web'den bilerek farklı) | `ToplamaSirasi.cs` |
| Araç butonları, jiroskop, bakışlar | Butonlar düzenleyicide; araç yalnız butonla döner; 1. ve 3. şahıs bakışı yeni | `AracOge.cs`, `DuzenEkrani.cs`, `AracKamera.cs` |
| Çanta | Silah kartı sürüklenip yer değişir, doluluk göstergesi, kask/yelek/çanta seviyesi yazar ve atılır | `CantaEkrani.cs` |
| RP günlük görevleri | Dar ve uzun panel, başlığından kapanır ve açılır (seçim saklanır): çantada seviyelerin sağında, büyük haritanın solunda | `GorevPaneli.cs` |
| Silah sesleri | Kendi ve CC0 seslerden; PUBG dosyası kullanılmadı, dinlenmedi | `ses_silah.py` |

**Kask ve yelek atma sunucu ister:** `sunucu/mac.js` (`ustunden`, `zt`, `basla.zat`) `claude/oyun` dalına gönderildi (31.12.2026, kullanıcı onayıyla); kullanıcı VPS komutunu çalıştırınca canlıya geçer. Canlı sunucu `zat` yollamadıkça uygulama atmayı açmaz ve bunu yazar; çanta atma şimdi de çalışır. Sınama: `sunucu/testler/zirh_at.cjs`.
Yeni kuruluştaki Android derlemesi #1, kullanıcının Unity hesabından silindi; yeniden başlatılmadı.

**`son-cephe-ios` #2 başarılı** (31.12.2026, commit `279850c0`, 17 Mac dakikası, 582.570.041 bayt, imzasız): üçüncü telefon listesi içinde, `aa/paket_listesi.json` pakete girdi (derleme günlüğünden). Telefonda denenmedi. Ardından `sc-android-apk` #2 başlatıldı.

## 31.12.2026: Karayel'de görünmez adam (düzeltildi, pakette değil)
Kullanıcı bildirdi: Karayel'de adam karşıda ama görünmüyor, ateş edince mini haritada simge çıkmıyor. **Neden:** Karayel'de botlar maça `savas` iletisiyle sonradan gelir; istemci onları listeye yazıyor ama savaş sistemine duyurmuyordu. 98 bottan hiçbirinin gövdesi, atışı, simgesi ve vurulacak hedefi oluşmuyordu. Çanakkale'de botlar baştan listede olduğu için görünüyorlardı. Yukarıdaki listede yazan "haritada işaretlenir" satırı bu yüzden Karayel'de çalışmıyordu. Bekleme alanına sonradan gelen oyuncular da aynı nedenle görünmüyordu.
**Düzeltme:** `Mac.KisileriAl`, `MacOlaylari` (`savas`), `SavasYonetici.KisilerDegisti` (numarası başkasına geçen kişi baştan kurulur); araçta otururken bırakılan gövdenin kayması da sıfırlanır (`AracYonetici.GovdeSil`). Sınama: `MacTesti` → "Karayel bot" (gerçek sunucu, botlu maç: önce 1, sonra 99 / 99). iOS #2 ve Android #2 bu düzeltmeyi içermez.

## 31.12.2026: silahla zıplarken baş yukarı bakıyordu (düzeltildi, pakette değil)
**Neden:** koşu tutuşu başı öne eğik gövdeye göre geri kaldırır; koşarak zıplayınca gövde dikleşir, baş 13-30° göğe bakıyordu. **Düzeltme:** zıplama, düşme ve inişte (0,1 sn'de girer, 0,3 sn'de çıkar) baş koşudaki gibi yaklaşık 11° aşağıda durur, nişan yukarı ya da aşağıysa ona uyar (`LobiTutus.BasDuz`, `HareketIK.BasDuz`; yüzün yönü `Yuva_Kafa`'dan). Sınama: `tutus_sim.py <klasör> Can M416 ziphepsi`, ardından `bas_olc.py <klasör>` (`basham`: eski hâl). Telefonda denenmedi.

**`sc-android-apk` #2 başarılı** (31.12.2026, commit `c6c014f7`, 48 Windows dakikası, 645.364.116 bayt): güncelleme listesi pakette (derleme günlüğünden), GitHub'a taşındı. Karayel ve baş düzeltmeleri içinde değil; telefonda denenmedi.

## 31.12.2026: silah sesleri, örnek kayıtlara göre (oyuna yazıldı, pakette değil, telefonda dinlenmedi)
Kullanıcı 11 silah için YouTube ekran kaydı verdi; çoğu PUBG Mobile sesi olduğundan kayıtlar depoya ve oyuna konmaz. `Tools/Aktarim/ses_olc.py` kayıtların bant güçlerini ve sönüşünü ölçer (`ses_hedef.json`, ses içermez), `ses_silah.py` kendi CC0 kayıtlarımızı bu ölçülere oturtur (ortalama uzaklık 5,0-9,9 dB'den 1,1-4,1 dB'ye indi; kulakla denetlenmedi). Kullanıcı onayladı; `python3 Unity/Tools/Aktarim/ses_silah.py` (numpy, scipy, ffmpeg) çalıştırıldı: 11 silahın 30 atış sesi ve `uzak_m416`, `uzak_akm` yenilendi. iOS #2 ve Android #2 bu sesleri içermez.

## 31.12.2026: iOS #3 ve Android #3
`son-cephe-ios` #3 ve `sc-android-apk` #3 başarılı (commit `625ec9cb`): Karayel düzeltmesi, zıplarken baş ve 11 silahın yeni sesi içinde; güncelleme listesi iki pakette de var (derleme günlüğünden). IPA 582.582.472 bayt, imzasız. GitHub'a taşındı (7 gün durur). Telefonda denenmedi.

## 31.12.2026: dördüncü telefon listesi (iOS #4 ve Android #4'te, telefonda denenmedi)
| İstek | Yapılan | Yer |
|---|---|---|
| Mikrofon açılınca yankı | Hoparlöre giden karışım mikrofondan çıkarılır, kalanı bölge bölge kısılır. İlk açılışta yankı yolu öğrenilene kadar (en çok 5 sn) hoparlör konuşurken mikrofon susar. Benzetimde 40-42 dB; gerçek telefonda ölçülmedi. Yankıyı **konuşanın** telefonu siler: arkadaşlarda da yeni sürüm olmalı | `YankiSuzgeci.cs`, `SesAygiti.cs`, `SesSikistirici.cs`, `YankiTesti.cs` |
| Arabada nişangâh | Camdan sarkıp nişan alınca silah yayadaki gibi göz önünde | `OyuncuSavas.Gorunum.cs` |
| Lobi | Alt butonlar, BAŞLAT ve harita kutusu aşağıda; BAŞLAT ve profil sol kenarda (yalnız çentik kadar pay); mikrofon ve hoparlör yazışma satırının üstünde, en sağda, kutusuz simge; kendi bayrağı görünür; 3-4 kişide çıkış düğmesi kutunun köşesinde | `LobiEkrani.cs`, `Ekran.cs` (`CentikS`), `ArayuzCizici.cs` |
| Maç ekranı | Öldürme iletileri en solda, sağlık çubuğu en altta | `SeritEkrani.cs`, `HudDugmeEkrani.cs` |
| Çevre sesi | Kuş, rüzgâr, uzak ateş ve paraşüt rüzgârı kaldırıldı; ayarlardan "Çevre" satırı çıktı | `HaritaBaglari.cs`, `AyarlarEkrani.cs`, `MacMenusu.cs` |
| Profil şeridi | Kısaldı, ada göre genişler, sağı söner | `ProfilEkrani.cs` |
| Atış hızı | Web tablosunun 1,2 katı (M416: 0,086 → 0,125 sn); sunucu dolu şarjörün her vuruşunu sayar | `SilahVeri.cs` |
| Geri tepme | Tırmanma ×1,25, yana savrulma ×1,35, her atışta görüntü ve silah seker. Mermi yine nişangâhın gösterdiği yere gider | `TepmeMotoru.cs`, `KameraKontrol.cs`, `GozSilahi.cs` |
| Havada kalan kutu, vurulmayan bot | Asıl neden sunucuda: siperi olmayan haritalarda bayılan bot zemine uymuyordu (3,5 m'ye kadar toprağın içinde ya da 1 m havada). Telefonda da kutu dört köşesi basan yere konur, yaklaşınca yeniden ölçülür, yamaca yatar | `sunucu/bot.js`, `OlumSandigi.cs`, `YardimSandigi.cs`, `YerEsyalari.cs` |
| UC ile RP seviyesi | Unity ekranı hazırdı; canlı dalda sunucu kısmı eksikti (`rp.js`, `rp_veri.js`: seviye başına 50 UC, 100'e kadar) | `sunucu/` |

**Sunucu kısmı canlıda** (31.12.2026): `bot.js` ve RP seviyesi kullanıcı onayıyla `claude/oyun` dalına gönderildi (`2a75f866`), kullanıcı VPS komutunu çalıştırdı ("HEPSI KURULDU"); öldürme hakkı ile kask ve yelek atma da böylece canlıda. Ağ sınamaları: 110/110 ve Karayel 46/46. Sunucu benzetimi: düzeltmeden önce Karayel'de 36 kutudan 6'sı bozuk, sonra 89 kutuda 0.

**`son-cephe-ios` #4 başarılı** (31.12.2026, commit `94caa62c`, 20 Mac dakikası, 582.592.691 bayt, imzasız): bu liste ve güncelleme listesi içinde (derleme günlüğünden), GitHub'a taşındı. Telefonda denenmedi.

**`sc-android-apk` #4 başarılı** (31.12.2026, commit `ddfbfb2a`, oyun kodu iOS #4 ile aynı, 54 Windows dakikası, 645.378.432 bayt): güncelleme listesi pakette, GitHub'a taşındı. Telefonda denenmedi. Kalan ücretsiz süre (kayıtlardan hesap): Windows yaklaşık 13, Mac yaklaşık 25 dakika.

## 1.1.2027: baştan sona hata taraması (kod hazır, pakette değil, telefonda denenmedi)
Kullanıcı isteği: bütün haritalar, silahlar, araçlar, evler, kayalar, lobi, ayarlar, karakter ve animasyon. Unity burada açılamadığı için oyunun gerçek kodu, haritaları ve canlı sunucunun kodu otomatik oyuncularla koşturuldu; bulunan hatalar:

| Alan | Düzeltilen |
|---|---|
| Hareket | Merdiven altında zıplayınca atılma, yatarken duvardan geçme, yamaçta gömülme, kayanın içine yürüme, dar yerde sıkışma (sıkışan oyuncu kendiliğinden kurtulur) |
| Haritalar | İçinden geçilen uçak kanadı, enkaz, kule ve kayalar katı; gömülü ve havada kalan eşyalar yerde (`GanimetKurucu.Duzelt`) |
| Araçlar | Dik yamaç, derin su, iki engel arasında titreme, sıkışan araç (`SurusYardim.cs`); inince duvarın öte yanına çıkma (`Binis.AcikYer`) |
| Silahlar | Atış arası her silahın kendisinde: Kar98 ya da AWM'den sonra öteki silah hemen ateş eder (`AtisMotoru.SilahDegisti`) |
| Lobi | Küçük ve çentikli telefonlarda üst üste binen ya da taşan düğmeler: harita üst sırası, RP ödül kutusu, mağaza oranları, oda oyuncu menüsü, profil seçim şeridi |
| Bıçak | Sol savuruş ve ağır saplamada kol hiç oynamıyordu (klip adı denetleyicide yoktu). Üç vuruşun web'deki kol yolu aktarıldı (`BicakYolu.cs`, `HareketIK.Bicak`); bıçak ve bomba tutan elin parmakları kapanır |
| İyileşme, arkadaşını kaldırma | Hareket bütün süreye yayılıp ağır çekimde oynuyordu, artık kendi hızında yinelenir; kaldıran oyuncunun kol hareketi ötekilerde de görünür |
| Silah sırta | İyileşirken, kaldırırken, tırmanırken, merdivende, selamda ve kask takarken silah elde sallanmaz, sırta gider (`HareketAnimator.IkiEl`) |
| Donma | Bir oyuncunun gövdesindeki hata bütün kareyi durdurabiliyordu; her oyuncu ayrı korunur, hata bir kez yazılır (`HareketYonetici`, `SavasYonetici`) |

Yeni sınamalar (`Tools/Derleme/mantik`): `GezginTesti` (yürüyen oyuncular), `SurusGezTesti` (sürülen araçlar), `GanimetTesti` (her eşyanın yeri), `AtisGezTesti` (13 silah × 4 kare hızı). `AR_UST=1` arayüz dökümünde üst üste binen düğmeleri yazar. `tutus/tutus_sim.py <klasör> Elif Bicak_komando` bıçak vuruşlarını çizer. `kaynak_denetimi.py` artık oynatılan her hareket adının denetleyicide ve klip dosyasında olduğuna bakar.

Botlar canlı sunucu koduyla 200-240 sn izlendi: gömülen ya da vurulamayan bot yok. Görülüp bırakılan: `PembeCabrio` sunucudaki vitrin listesinde (`sunucu/salon.js`) yok (sunucu değişikliği ister).

## 1.1.2027: PUBG Mobile'a yakın hareket, kamera ve araç (kod hazır, pakette değil, telefonda denenmedi)

| Konu | Yapılan |
|---|---|
| Hareketler | Duruştan duruşa keskin geçişler yumuşadı (`PozAtalet.cs`); alçak engelde dizin ters bükülmesi düzeldi (`HareketIK._diz`) |
| El işleri | Sargı sarma, içecek içme, kask takma ve arkadaşını kaldırma kollarla gerçekten yapılır (`ElIsleri.cs`), sargı ve kutu elde görünür; öteki oyuncularda da |
| Koşu hızı | Silahın sınıfına göre: tabanca boş el kadar hızlı, hafif makineli biraz hızlı, pompalı biraz ağır (`HareketHizi.Silah`) |
| Kamera | İnişte çöker, vurulunca itilir ve yatar, koşuda geride kalır (`KameraHissi.cs`); bakış ekseni oynamaz, mermi nişangâhın gösterdiği yere gider |
| Araç hızı | Otomobil 120 (turboyla 133), jip 103/116, motosiklet 149, zırhlı 90/103, kamyon 77/87 km/sa (`SurusHizi.cs`). Hepsi sunucunun `mac.js ARAC_T hv` ve `arac56.js` sınırlarının altındadır; sunucu değişmeden artırılmaz |
| Araç sürüşü | Hızlı giderken kare bölünür, ince engel atlanmaz (`KaraSurus.Sur`); hızla dik yamaca tırmanma kapandı (`SurusYardim.Engel`); hızlı aracın arkasında hafif toz |

`Tools/Derleme/mantik/film/film.py <klasör> <film,film*|hepsi> [karakter] [silah]`: karakterin hareketini kare kare hesaplar ve çizer, kare arası sıçramayı ölçer (`YALNIZ=1` yalnız ölçüm). `SurusGezTesti` için `ESKI=1`: web hızlarıyla karşılaştırma.

## 1.1.2027: dürbünler, nişan işareti, gecikme ve takılma (kod hazır, pakette değil, telefonda denenmedi)

| Konu | Ne değişti |
|---|---|
| Keskin nişancı | Silah hazırken basılan karede ateş eder; erken dokunuş (0,35 sn) saklanır. Atış arası Kar98 0,9, M24 0,8, AWM 1,0 sn (`SilahVeri.s_Kurmali`); sunucunun atış hakkı hiçbir atışı reddetmez. "Kurmalı Tüfek Atış Modu" bir kereliğine "Dokun" yapılır (`sc.kurAtes.dokun`) |
| Dürbünler | 3x, 4x, 6x, 8x'in kendi gövdesi ve çizgisi (`Silah/Optik/govde_*`, `cizgi_*`; çizen: `Tools/Aktarim/durbun_govde.py`, `durbun_cizgi.py`). Camın dışı bulanık (`SC_Bulaniklik` 4. geçiş; en düşük kalitede yok), üstte ve altta boşluk var (`OptikMotoru.Boyu`) |
| Nişan | Nişan açıkken beyaz artı yok; kendi alevim, ışığı ve mermi izim çizilmez (başkaları görür). Ayar `nisIsr`: kırmızı nokta, yeşil üçgen, beyaz nokta, siyah çizgi (dört ayrı çizgi, ortası boş) |
| İsabet payı | Sunucunun doğruladığı Ali ve Esma (Askim) hesabında 2 cm (`IsabetHesabi.Pay`), ötekilerde 0 |
| Uzak oyuncu ve araç | Ayrı oynatma saati (`Ag/Oynatim.cs`): kayıpta ve kopmada ışınlanmaz; temiz hatta araç gecikmesi 248 → 120 ms. Sunucunun yer düzeltmesi yayaya da uygulanır (`YerDuzeltme`) |
| Takılma | Kutudan inerken yana sıçrama, köşede ve alçak pencerede titreme, dik yamaçtaki çukur, sıkışmadan sonra NaN; uçuruma koşarak çıkma |
| Dolum | Mermi varken ×0,88; Kar98, M24, R870 eksik fişek kadar sürer |
| Yeni | Araçta iyileşme; 12 m içindeki el bombasının yönü; 8 hazır söz; işaret düğmesi (`bIsr`; özel düzende boş yere konur); düşman adımı 25 m, araç 120 m mini haritada; motosiklet 149 km/sa |

Yeni sınamalar: `GecikmeTesti.cs` (hat oynaması ve kopma), `CetinTesti.cs` (11 zor durum), `yer_denetimi.cjs` (yürüyüş izlerini sunucunun yaya kuralından geçirir: 335 bin konumda ret 0). Sunucu değişikliği isteyenler yapılmadı: pim bekletme, alçak atış, yaralıyı taşıma, ölen arkadaşı geri çağırma.

## 1.1.2027: yeni Kumru (kod hazır, pakette değil, telefonda denenmedi)
- Kumru'nun modeli kullanıcının gönderdiğiyle değişti (uzun dalgalı saç, 32.000 üçgen, normal haritası); eski model ve dokusu silindi. Eski iskelete oturtuldu: hareketler, silah tutuşu ve kıyafetler değişmedi.
- Kraliçe, Buz Perisi ve sivil kıyafette yeni baş ve saç var; menüdeki resmi yenilendi.
- Yalnız Kumru adlı hesap seçebilir (sunucudaki kural değişmedi), herkes görür. Web sürümü değişmedi.
- Modelin dokusundaki bayrakların ay yıldızı bozuk çizilmiş; kullanıcının gönderdiği gibi bırakıldı.
- Yeniden üretmek: `Tools/Aktarim/kumru/BENIOKU.md`

**`son-cephe-ios` #5 başarılı** (1.1.2027, commit `2033196e`, 19 Mac dakikası, 593.868.684 bayt, imzasız): 1.1.2027 başlıklarındaki bütün düzeltmeler ve yeni Kumru içinde, güncelleme listesi pakette (derleme günlüğünden), GitHub'a taşındı. Telefonda denenmedi. Android'de bu düzeltmeler yok (son APK #4). Sunucu değişikliği gerekmedi.

## 1.1.2027: araç, mermi payı, konuşma ve sayımda çıkma (iOS #6 ve Android #5'te, telefonda denenmedi)
- **Direksiyon:** eller direksiyondan yaklaşık 30 cm dışarıdaydı, çünkü yarıçap ortadaki amblemin 1 metrelik ağından ölçülüyordu. Artık gerçek çemberden ölçülür; 13 araçta modelin kendi ölçüsüyle karşılaştırıldı (0,17–0,22 m). Kol yetişmezse omuz öne uzanır.
- **Yolcu:** oturan yolcu başkalarına ayakta duruyor bildiriliyordu, o yüzden kapının üstünde görünüyordu. Artık koltukta oturur; yalnız nişan alır, ateş eder ya da şarjör değiştirirken dışarı çıkar.
- **Harita:** araçtayken oyuncunun yeri koltuğu izler; haritadaki işaret, bölge uyarısı ve yakın ayrıntılar arabayla birlikte ilerler.
- **Ali ve Esma:** mermi payı 2 cm'den 5 cm'ye çıktı, 200 m'ye kadar geçerli. Sunucu değişmedi.
- **Konuşma:** yalnız insan sesi gönderilir (ses telinin titreşimi aranır); ayak sesi, silah ve tıkırtı gitmez. Telefon takılınca kayan yankı süzgeci yeniden hizalanır, hizalanana kadar hoparlörden gelen ses gönderilmez. Kulaklıkta konuşma kesilmez. Fısıltı gönderilmez. Hoparlör çok açık ve ses bozuksa, arkadaş konuşurken kendi sesin yer yer kesilebilir.
- **Sayımda çıkma (sunucu):** Çanakkale'de uçak yoktur; ilk 60 saniyelik sayımda çıkan maçtan kaçmış sayılıp puan kaybediyordu. Artık yazılmaz. Sayımda bağlantısı kopup dönmeyen de eksi almaz. Uçak kalkınca ya da sayım bitince çıkan kaybeder. Sınama: `node sunucu/testler/sayim_cikis.cjs`.

**`son-cephe-ios` #6** (22,6 dakika, 593.872.084 bayt, imzasız) ve **`sc-android-apk` #5 başarılı** (55,4 dakika, 657.227.349 bayt, 1.1.2027, commit `530742b3`): yukarıdaki düzeltmeler içinde, güncelleme listesi ikisinde de pakette (derleme günlüğünden). Telefonda denenmedi. Sayımda çıkma kuralı sunucudadır: `claude/oyun` `d1221456`, kullanıcı 1.1.2027'de canlıya kurdu (kurulumun bittiğini kullanıcı bildirdi; canlıda oynanarak denenmedi).

## 1.1.2027: yeni tasarım, tek harita (kod hazır, iOS #8'de, telefonda denenmedi)

- **Ekranlar kullanıcının görsellerine göre yeniden çizildi:** açılış, giriş/kayıt, lobi, harita seçimi, klan, karakter, sıralama, envanter, ayarlar, kendi profilim, başkasının profili, maç geçmişi, arkadaşlar ve mesajlar. Ortak parçalar `Arayuz/Ortak/Tasarim.cs`; resimler `Art/Web/Arayuz/Lobi/tas_*` ve `Resources/Arayuz/acilis.jpg`.
- **Açılış:** oyun yüklenirken ve oturum açılırken yalnız görsel (yüklemede altta ince çubuk) görünür; logo ve form ancak giriş gerekirse gelir.
- **Arkadaşlar ve mesajlar:** panel lobideki profil kısmından global mesaj satırının altına kadar uzanır; genişliği görselin oranıyla boydan gelir. Çevrim dışı arkadaşta mesaj, çevrim içi olanda davet simgesi vardır; satıra dokununca bütün işlemler açılır.
- **Envanter:** sütunda her silah, her bıçak ve her araç ayrı düğmedir; ızgarada yalnız seçilenin desenleri görünür. Karışık silah/araç listesi kalktı.
- **Sıralama ve klan:** oyuncuya dokununca doğrudan profil lobisi açılır (eski kart ekranı atlanır).
- **Haritalar:** Karayel, Ambar, Kum Kale (8v8) ve Eğitim Alanı oyundan kalktı; yalnız Çanakkale var. Web sürümünde bu haritalar duruyor.
- **Rozetler ve rütbe adları:** kullanıcının gönderdiği on rozet (`Arayuz/Rutbe/rozet*.png`, 5×2). Adlar: Tunç Çapa, Gümüş Pençe, Altın Kanat, Kutup Yıldızı, Zümrüt Hisar, Gece Avcısı, Kızıl Anka, Fırtına Tacı, Boğazın Hâkimi, Geçilmez. Puanlar ve sunucu kodları (`bronz`…`fatih`) değişmedi; adlar yalnız `Kademe.GrupAdi` içindedir. 3B rozet artık onunda da resimden kurulur, eski metal modeller silindi. Rütbeler sayfası tam ekran on karttır. Profilde rozetin altında kurdelede adı yazar.
- **İsim kartı:** lobide kişinin altındaki kart (`Arayuz/Lobi/isim_kart.png`) kendi rozeti, bayrağı, adı ve klanıyla; klanı yoksa rütbe adı yazar. Takımda yer daralınca kart kısalır.
- **Çerçeveler:** kullanıcının gönderdiği on rütbe çerçevesi (`Arayuz/Rutbe/cer4.png`, 5×2; küçüğü `cer4k.png`). Eski çerçeveler ve "Çerçevesiz" seçeneği kalktı: herkes rütbesinin çerçevesini takar. RP'den kazanılan üç çerçeve duruyor. Geçilmez'in plakasında sezon yazar (S1, S2…; `sezon.png`). Lobide çerçeveli fotoğraf hep sol üsttedir.
- **Ünvan kartları:** Fırtına Tacı, Boğazın Hâkimi ve Geçilmez rütbesindekilerin başının üstünde (`unvan_*.png`), lobide, takım arkadaşlarında ve profilde. Takımdayken değişen rütbe arkadaşlara hemen gider.
- **Bağlantı:** "Çevrim içi" yazısı yok. Bağlantısı kopan kişi, kartı ve adı hafif kırmızı olur (`LobiKisi.Kizart`; 3B görünüşü telefonda denenmedi).
- **Kişi menüsü:** karta basınca takımın ya da özel odanın sahibi Profil, Devret, Odadan at görür; öbür oyuncular yalnız Profil. Kendi kartında Profil ve Ayrıl. Arkası boştur, yalnız yazı görünür; kapı simgesi kalktı.
- **Sunucu:** çerçeve kodları `sunucu/kademe.js` ve `rank.js`, sınaması `testler/cerceve.cjs`. Web sürümü eskisi gibi görür. Canlıya alınmadan da uygulama çalışır, ama başkalarının yeni çerçevesi tam görünmez.
- **Web önizlemesi:** `Belgeler/onizleme.tar.gz`; uygulamanın ekran resimleri, düğmeleri basılabilir. VPS'te `/opt/soncephe/web/unity-icerik/onizleme/` klasörüne açılır, `agsohbet.app/unity-icerik/onizleme/` adresinde görünür. Oyun değildir; web oyununa dokunmaz.
- **Kaldırılan kıyafetler:** Firavun X, Mavi, Sarı ve Beyaz Mumya (katalog, veri, mumya modelleri, selam hareketleri). Zümrüt Firavun aynı modeli kullandığı için `Kostum/firavun_*.glb` durur. Kaydında bu kıyafet olan oyuncu normal giysisiyle görünür. Web sürümünde ve sunucuda duruyorlar.
- **Bulunan hata:** `LobiSahnesi.cs` içinde bir yorum satırı kurulum kodunu yutuyordu (3B sahne açılmazdı); düzeltildi.
- **Denetim:** C# üç hedefte temiz, kaynak denetimi sorunsuz, arayüz bölümleri 844×390, 667×375, 932×430 ve 1024×768'de, bütün mantık sınamaları geçti. 3B karakter ve aracın ekrandaki yeri burada yalnız Blender önizlemesiyle görüldü.

## Web sürümü yeni tasarımda (152.0-1, 1.1.2027)
- Kullanıcı yeni tasarımı önce tarayıcıda (agsohbet.app) görmek istedi; uygulamadaki ekranların aynısı web sürümüne taşındı ve onayıyla `claude/oyun` dalına gönderildi (`a3db6352`).
- Kullanıcı Termius komutunu çalıştırdı; canlı site 152.0-1 (1.1.2027, `paket.json` ile görüldü).
- Web'de nişan işareti seçimi yoktur. `testler/joystick.mjs` ve `testler/mobil-koruma.mjs` bu işten önce de takılıyordu (dokunulmayan dosyalar).
- Yeni IPA ve APK derlenmedi; kullanıcı önce web'e bakacak.

## Yükleme ekranı (web 153.0-1 ve uygulama)
- Oyun açılırken ve maça girerken aynı görsel durur (hangar, asker, köpek); harita resmi, harita adı ve takım adları kalktı. Uygulamada alttaki ilerleme çubuğu kaldı. Görselin sağındaki birleşme çizgisi temizlendi.
- Uygulama: `YuklemeEkrani`, `HaritaBilgi.Yukleme` ve `yuk_canakkale.jpg` kaldırıldı; C# üç hedefte temiz, maç arayüzü sınaması 113/113. Yeni IPA ve APK derlenmedi.
- Web: 2.1.2027'de `claude/oyun` dalına gönderildi (153.0-1).

## Mesajların iki kez gitmesi (global ve özel)
- Neden (uygulama): telefon klavyesinin "gönder"i `InputField`'da önce `onSubmit`'i, hemen ardından `onEndEdit`'i çağırıyor; `Gorunum.cs` ikisinde de yolluyordu. Özel mesaj iki kez gidiyor, globalde ikincisi reddedilip yazı kutuya geri dönüyordu.
- Düzeltme: uygulama bir kez yollar; sunucu aynı kişiden aynı kanala 2 saniye içinde gelen aynı yazıyı tek sayar (yüklü eski uygulamada da işler); web ve uygulama aynı numaralı iletiyi bir kez gösterir. Sınama: `sunucu/testler/mesaj.cjs`.
- Web'de tekrar görülmedi: iki gerçek oyuncuyla, düğme ve klavyeyle, sunucu yenilenirken de denendi.

## Özel oda ekranları (web 153.0-1 ve uygulama, 2.1.2027)
- Oda kurma ve oda lobisi kullanıcının iki görselindeki tasarımla yenilendi: `web/odaui.js` + `stil152s.css`, `Arayuz/Lobi/OdaEkrani.cs`. Resimler `tas_oda*` adlıdır, görsellerden ayrıldı; harita boyu ve oyuncu sayısı tasarımdaki 4 × 4 km / 100 değil, gerçek değerlerdir (2 × 2 km / 52).
- Takımlar sayfalıdır: dörtlüde 4 takım, ikilide 8 takım, teklide dörder oyuncu. Oyuncu seçenekleri (Profil, Devret, Odadan at, Ayrıl) yandaki satırın yerinde, zeminsiz çıkar.
- Sınama: web'de iki gerçek oyuncuyla 35 denetim (kurma, şifre, liste, yer, davet, devretme, atma, maç başlatma), 5 ekran boyu; uygulamada `oda` bölümü 15/0 (4 ekran boyu), `lobi` 26/0, C# editor 28/28, ios 21/21, android 21/21. Gerçek telefonda denenmedi.
- Web yayın dalına (`claude/oyun`) 2.1.2027'de gönderildi.

## Mağaza, araba, RP ve UC sayfaları (web 153.0-1 ve uygulama, 2.1.2027)
- Dört sayfa kullanıcının dört görselindeki tasarımla yenilendi. Web: `sans.js`, `etkinlik.js`, `rpui.js`, `uc.js`, `stil152s.css` (`.mz`). Uygulama: `Arayuz/Uc/MagazaTabani.cs` (ortak düzen), `SansEkrani`, `EtkinlikEkrani`, `UcEkrani`, `Rp/RpEkrani`. Resimler görsellerden ayrıldı: `web/img/y/mz_*`, `Art/Web/Arayuz/Magaza/`. Fiyat, sayı, oran ve ödüller gerçek değerlerdir.
- Araba atışı: 2 adım (kırmızı) şansı %50'den %10'a indi (`sunucu/etkinlik.js` `KIRMIZI`); her atış yine en az 1 adımdır, yol 5–10 atışta biter (ortalama 9,15 atış, 23.400 UC). Işık dönerken ekranın kenarları o renkte yanar, araba ışık durmadan ilerlemez.
- Yazıya dikey renk geçişi geldi (`Dugum.YGecis`). Mağazanın 3B önizlemesi doğal ışıktadır (`sade:` kimliği).
- Sınama: uygulamada `magaza` 24, `etkinlik` 16, `rp` 22, `uc` 8 (üç ekran boyu), öteki arayüz bölümleri ve maç arayüzü temiz; C# editor 28/28, ios 21/21, android 21/21. Web'de mağaza 15, UC 5, araba 15, RP 9; sunucu sınamaları temiz. 3B önizleme telefonda denenmedi.
- Canlı site, kullanıcı Termius komutunu çalıştırınca yenilenir. Yeni IPA ve APK derlenmedi.
- Kalan: bazı RP görev yazıları hâlâ kaldırılan Karayel'i anıyor (`sunucu/rp_veri.js`).

## Mağaza sonucu, RP seviye alma ve UC talebi pencereleri (web 154.0-1 ve uygulama, 2.1.2027)
- Dört pencere kullanıcının dört görselindeki tasarımla yenilendi. Web: `pencere153.js` (ortak düzen), `sans.js`, `rpui.js`, `uc.js`, `stil152s.css` (`.mzW`; 154.0-1'de `.pn` idi). Uygulama: `Arayuz/Uc/Pencere.cs` (ortak düzen), `SansEkrani.Sonuc`, `UcEkrani.Kart`, `Rp/RpSeviyeEkrani`. Çerçeve ve süsler tek resimdir (`pn_*`), yazı, eşya ve düğmeler canlıdır. Kesilmiş resmi olan dokuz eşya tasarımdaki gibi, ötekiler nadirlik renginde kartta küçük resmiyle durur.
- 10'lu açılış kalktı, 5'li geldi: 250 UC (birim fiyat aynı). Sunucu 10'luyu yalnız önceki uygulama sürümleri için kabul eder.
- Sınama: uygulamada `magaza` 28, `rp` 22, `uc` 8 (üç ekran boyu); C# editor 28/28, ios 21/21, android 21/21. Web'de mağaza 15, UC 5, araba 14, RP 9; sunucu sınamaları temiz. Telefonda denenmedi; yeni IPA ve APK derlenmedi.
- `unity-migration` dalı 2.1.2027'de güncellendi: uygulama, web (155.0-1) ve sunucunun son hâli aynı daldadır.

## Maç geçmişi geri tuşu ve boş ayarlar (web 155.0-1, 2.1.2027)
- Neden: 154.0-1'deki pencerelerin sınıf adı `pn`, panoların eski `pn` sınıfıyla aynıydı; pencere stili maç geçmişi, ayarlar, klan, sıralama, envanter gibi ekranları kaplıyordu. Pencere sınıfı `mzW` oldu; `cerceve.cjs` aynı hatayı arar.
- Sınama (web): 17 ekran üç ekran boyunda eski stille öğe öğe karşılaştırıldı, fark 0; mağaza 15, UC 5, RP 9, çerçeve 155. Uygulamada bu hata yoktu: maç geçmişinde geri tuşu ve ayarların bütün sekmeleri yerinde (`profil` 22, `ayar` 18).

## Ali'nin hareketleri, sayfa 01-08 (2.1.2027, kod hazır, iOS #8'de, telefonda denenmedi)
- Kullanıcının sekiz poz sayfası ve ölçü notu: duruş ve nişan, yana eğilme, çömelme, yatma, zıplama, pencereden atlama, duvara tırmanma. Bütün karakterler aynı klipleri kullanır.
- Klipleri `Tools/Animasyon/ali_hareket/uret.py` yazar (pozlar `hareketler.py`): `tir`, `comel`, `yat`, `zip` GLB'leri. Ölçüler: pencerede 0,75 m'de başlar, 0,80 m ileriye iner; duvarda 0,55 m'de başlar. Düğmeye erken basılırsa o uzaklığa kadar beklenir (en çok 0,6 sn). Üst yüzeyde 0,90 m derinlik varsa oraya çıkılır, yoksa eskisi gibi.
- Nişan duruşu ve bacakları açarak eğilme `HareketIK.Durus` içindedir; yalnız dururken işler. Eller kenara `HareketIK.Kenar` ile oturur (uzaktaki oyuncuda yalnız klip).
- Sınama: haritada 600 pencere geçişinin 600'ü öbür yana indi, duvarda kalan 0 (önce 594 ve 11); tırmanma 496/500 (aynı); web'le birebir karşılaştırma, savaş, silah, karakter sınamaları geçti; C# editor 28/28, ios 21/21, android 21/21.

## Hareketler 01-18 ve araç boyu (web 156.0-1 ve uygulama, 2.1.2027)
- Gönderilen hareket sayfalarındaki pozlar bütün karakterlerde: duruş, eğilme, çömelme, yatma, zıplama, pencereden geçme, tırmanma, silahlı ve silahsız depar, bayılma ve sürünme, arkadaşını kaldırma, yerden eşya ve silah alma, bomba atma, sandıktan alma, araca binme ve inme.
- Binek araçların kapısı menteşeden açılır (uygulamada `KapiBinis.cs`, web'de `kapibinis.js` + `arackapi.js`); binme 1,15 sn, inme 1,05 sn sürer ve oyuncuyu bekletmez. Kapısı olmayan araçlarda (motor, tank, zırhlı) eski geçiş durur. Birinci şahısta ve uzaktaki araçta kapı açılmaz.
- Ganimet sandığının kapağı açılır ve kapanır.
- Arabalar karaktere göre 1,21 yerine 1,08, motorlar 1,11 kat: kişi aracın yanında ve içinde küçük görünmez. Sunucudaki karşılığı `sunucu/mac.js`.
- Oturan kişinin ayağı döşemenin altına inmez (alçak arabalarda aracın altından görünüyordu).
- Web 156 yatma kayıtlarını ve tırmanma planını uygulamadan aldı; `HareketHizi.Web` dalındaki eski web değerleri kaldırıldı. `HareketTesti` verisi artık yeni web'den üretilir.
- Sınama: web'de bütün karakterlerle film, sekiz kapılı araçta biniş ve iniş, botlu maç ve deneme sunucusuna bağlı maç hatasız; C# editor 28/28, ios 21/21, android 21/21 ve mantık sınamaları temiz. Gerçek Unity motorunda ve telefonda görülmedi.

## Çanakkale 1915 baştan (web 157.0-1 ve uygulama, 2.1.2027; iOS #8'de, telefonda denenmedi)
- Eski Çanakkale kalktı (Git'te `f0c59dff` ve öncesi). Yeni harita 4 × 4 km, 100 kişi, yedi referans bölgesi + Çanakkale şehri ve kaleler. Kaynaklar: yerleşim `Gelistirme/WebOyun/harita_uretici/canakkale1915/pisir1915.mjs`, Blender modelleri `Gelistirme/Blender1915/`, web çizimi `cnk1915.js`, `kit1915.js`, `zemin52.js`. Uygulamaya aktarım tek komut: `Unity/Tools/Aktarim/canakkale1915.sh`.
- Oynanış: binilen 6 gambot, doldurulan havan ve toplar, tünel ağzında roketatar ve bomba sandığı, yakınlaştırma, 8 tank (4 top, 4 taramalı), rastgele doğuş, doğunca 10 sn vurulmazlık, herkese 2 can, maçların %75'i alacakaranlık (oran `sunucu/buyukharita.js` içinde ortam değişkeniyle değişir).
- `gmN`, `gmM`, `gmA` iletilerinde kule numarası `ku` alanındadır; `t` maç iletisinin zarfıdır, iletinin içinde kullanılmaz.
- Telefonda ıslak zemin (web): çamurun dört dokusu tek dokuda birleşir, gürültü dokudan okunur. Yazılımla çizimde aynı kare 2016 ms'den 871 ms'ye indi; gerçek telefon ölçümü yoktur. Uygulamadaki zemin gölgelendiricisi gürültüyü yalnız gereken yerde hesaplar, tek dokulu çamur orada yoktur.
- Sınama: sonuçlar `GECIS_LISTESI.md` ve commit iletilerinde. Unity Editor'de, telefonda ve pakette hiç çalıştırılmadı.
- Bilinen sınırlar: gemide koltuktan koltuğa geçilir, güvertede yürünmez; maçın son bölümünde yeniden doğuş kapanır; web'de haritanın indirme paketi yaklaşık 111 MB (eskisi 33 MB).

## Çanakkale'de bekleme, askerî uçak ve paraşüt; yükleme çubuğu (158, 2.1.2027; iOS #8'de, telefonda denenmedi)
- Çanakkale'de maç 30 sn bekleme alanıyla başlar, askerî nakliye uçağından (92 m/sn) askerî paraşütle atlanır. Rastgele yerde doğma yalnız süren maça katılanda (`yd`), havadaki uçağa katılma `hv` iledir. Bölge takvimi 60 sn kaydı (`Bolge.cs`). Askerî boya ve paraşüt dolapta ve mağazada yoktur (`UcusHesap.Askeri`, `kiyafet.json` yalnız `parasutDesen`).
- Düşüş: çubuğa dokunmadan dik aşağı bakınca da dalınır (`HavaHareketi.cs`, web `havaSur.js` ile aynı). Bekleme alanında haritanın deniz düzlemi gizlenir (`Sahne1915.cs`).
- Yükleme çubuğu bütün haritalarda sol üstünde "NN/100" yazar, geri gitmez; payları web ile aynıdır (`YuklemeOrani.cs`, `MacSahnesi.cs`). Ana iş parçacığı uzun bir işle doluyken çubuk durur.
- Sınama: `YuklemeTesti` (web `YUK` ile 3.076 kare aynı), `UcusTesti` (24 düşüş aynı), `AgSayi` (960 bölge anı aynı), `MacArayuzTesti` 136/136. Unity Editor'de, pakette ve telefonda çalıştırılmadı.

## Gemi ateşi, harita, kapalı yer kamerası, gövde (158, üçüncü bölüm, 2.1.2027; iOS #8'de, telefonda denenmedi)
- Gemi: haritaya dokununca top oraya döner ve atar (`gmH`, `gmR`), isabet yerinde yangın ve duman, 6 isabette batma (`gmY`, `gmV`, `gmB`), düşman gemisinde kırmızı "DÜŞMAN GEMİSİ" ve uzaklık, menzil halkası, HEDEFİ BIRAK. Kod: `GemiHesap.cs`, `Gemiler.cs`, `GemiEkrani.cs`, `BuyukHaritaEkrani.cs`.
- Harita: yapılar uzaktan en küçük boyun altına inmez (`HaritaYapilari.cs`). Derenin çizgisi ve yapı renkleri harita resmiyle gelir.
- Gökten bakınca büyük yapılar daha uzaktan çizilir (`NesneAkisi.GoktenKat`); zeminin dokusu 110–480 m arasında ortalamaya söner (`SCZemin.hlsl`).
- Kapalı yerde kamera tavanın altında kalır (`KameraMotoru.cs`, web `kamera105.js`).
- Gövde daha dik: bel–boyun eğiminin bir kısmı üç omurda geri alınır, baş baktığı yönde kalır (`LobiTutus.GovdeDik`, `HareketIK.cs`; web `aliAnim.js` DIK). Koşu, savaş duruşu ve deparda silahlı eğim azaldı. Klip aktarımı (`sayfa/klip.js`) DIK'i kapatır: kliplere işlenirse iki kez uygulanır.
- `HareketTesti`'ndeki 6 hata: beklenen değerler eskiydi. Uygulamanın yatma eğrileri ve tırmanma planı web 156 ile aynıymış, sınama eski web değerleriyle çalışıyordu. Zıplamadaki tek kare web'in poz hızı sınırlayıcısıdır (ağırlığı 0). Webden gerçekten ayrı olan tek yer inerken çömelmeydi, eklendi.
- .35 m'lik taşların ve çadırların çarpışması, çadır içinde ot bitmemesi harita aktarımıyla geldi; kod değişikliği yoktur. Harita verisi web 158.0-1'den aktarıldı (Komuta Kalesi, doldurulan arazi, yeni çarpışmalar).
- Aktarım sonrası sınama: `HaritaTesti` 3.000 soruda web ile sıfır fark; `HaritaBagTesti` 914 merdiven; `MerdivenKameraTesti` 2.439 çıkış ve 1.455 iniş tamam, 1 inişte 59 cm'lik basamak atlama (137.6, 63.9), 1.500 alçak engelde 3 içinden geçme ve 2 ani sıçrama (açık kusur); `GanimetTesti` 14.966 eşyadan 1'ine ulaşılamıyor (1089.5, -1262.6).
- Sınama: `HareketTesti` 12 senaryo × 1.200 kare temiz; `GovdeTesti` (yeni) 400 kare ve 2.000 eğim aynı; `KameraWebTesti` 108.000 kamera karesinin %0,38'i ayrı (sınır içinde); `MacTesti` gemi 44, `MacArayuzTesti` 149, `PerformansTesti` 324 denetim, hepsi geçti; C# editor 28/28, ios 21/21, android 21/21, gölgelendirici 755 çeşit hatasız. Unity Editor'de, pakette ve telefonda çalıştırılmadı.

## Derlemeler: iOS #7 durdu, iOS #8 başarılı (2.1.2027)
- **`son-cephe-ios` #7** (18,2 dakika, `2174073e`) kurulum denetiminde durdu: `OyunSahneKurulumu.Gerekli` listesi kaldırılan Eğitim Alanı'nın üç adresini (`Veri/harita_egitim`, `Harita/egitim`, `Harita/mini_egitim`) istiyordu. Liste Çanakkale'ye çevrildi; `kaynak_denetimi.py` artık zorunlu adreslerin dosyasını derlemeden önce arar. Aynı hata Android'i de durdururdu.
- **`son-cephe-ios` #8 başarılı** (22,9 dakika, 634.668.177 bayt, imzasız, `190de841`): #6'dan sonraki her şey (yeni tasarımlar, hareketler 01-18, araç boyu, Çanakkale 1915, 158.0-1) içindedir. Telefonda denenmedi.
- **`sc-android-apk` #6 kullanıcının isteğiyle iptal edildi** (`1cc9d0d9`, 49,7 dakika): kurulum denetimi 0 sorun, APK üretildi ama önbellek kaydedilirken durduruldu, paket teslim edilmedi. Kullanıcı oyunda hatalar gördü; düzeltilince yeniden derlenir. Ocak 2027 Windows süresi yaklaşık 105 / 200 dakika.
- Ocak 2027'de yeni kuruluşta kullanılan Mac süresi yaklaşık 86 dakika (#5-#8 toplamı); ücretsiz sınır 100. Ay içinde bir iOS derlemesi daha sığmaz.

## 2.1.2027: telefon listesi, RP dışındaki bütün eşyaların kaldırılması (web 159.0-1)

- **Düzeltilen:** gemide ateş düğmesinin altına giren düğmeler; gemi topu karadaki kişiyi öldürür; gemi karaya ve iskeleye takılmadan yürür; araçta ateş ve dürbün düğmeleri ayarlandığı yerde kalır; zemin dokuları uzakta bulanmaz; Ayarlar > Grafik'te parlaklık.
- **Grafik düzeyleri:** Akıcı → Dengeli → HD → HDR → Ultra HD sırasıyla netlik, renk ve belirginlik artar (`TonEgrisi.cs` `P` tablosu, web `gece.js`; iki sürüm arasındaki en büyük renk farkı 0,66/255).
- **Kaldırılan (herkesten):** RP'den kazanılmayan bütün silah, bıçak, bomba, sandık ve eldiven desenleri, araç görünüşleri, paraşütler, köpek ve bütün kıyafetler. `sunucu/kademe.js` içinde `yok: 1` ile işaretlidir; hesap kaydı silinmez, satırlar kaldırılınca geri gelir. Duran: RP eşyaları, standart görünüşler, bıçak türleri, Kızıl GT (araba mağazasının ödülü).
- **Sonucu:** Mağaza sandığında satılan eşya kalmadı; sayfa bunu yazar, çevirme `bos` hatasıyla reddedilir ve UC düşmez. UC mağazasındaki satın alma bonusu bölümü ve lobideki Mağaza kartı kalktı.
- **Envanter:** yalnız sahip olunan görünür; yeni üyede her silah ve araç "0 desen".
- **Bir kerelik sıfırlama:** `node yetki.js esyasifirla <korunacak adlar>`; sunucu sonraki açılışta uygular, önce `veri/esya_yedek_<t>.json` yazar; `esyageri` geri alır.
- **Sınanan:** sunucu testleri, arayüz bölümleri (Unity), botlu web maçı, gerçek sunucuyla gemi, havan, obüs, roketatar ve tank bölümleri. `AgTesti.cs` eşleşme bölümleri kaldırılan Ambar haritasını aradığı için geçmez (oyunla ilgisi yok). Telefonda denenmedi.
