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
