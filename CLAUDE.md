# SON CEPHE: geliştirme kuralları

> **Ayrı oyun:** `RehineKurtarma/` (dal `claude/gifted-keller-gatrln`) SON CEPHE'den bağımsız, yalnız Android/iOS bir Unity projesidir. Orada SON CEPHE'nin modeli ve içeriği kullanılmaz, yalnız birinci şahıstır, web sürümü yapılmaz. Bilgi: `RehineKurtarma/BENIOKU.md`, paket alma: `RehineKurtarma/DERLEME.md`. Aşağıdaki kurallar SON CEPHE içindir.

Kullanıcı Türkçe konuşur, bilgisayarı yoktur; her işi iPhone, GitHub ve bulut üzerinden yapar.

## Ana platform: Unity 6
- Ana geliştirme platformu Unity 6'dır.
- Bütün yeni oyun geliştirmeleri `unity-migration` dalındaki `Unity/` klasöründe yapılır.
- Yeni özellikler C# ve Unity sistemleriyle yazılır.
- `web/` klasörüne yeni oyun özelliği eklenmez.
- Mevcut web sürümü silinmez ve bozulmaz.
- VPS ve sunucu altyapısı (`sunucu/`) korunur.
- Yeni özelliklerin sunucu kısmı bu dalda hazırlanır ve ayrı geliştirme sunucusunda denenir (`node sunucu/gelistirme.js`). Canlı sunucu ve onu besleyen `claude/oyun` dalı değiştirilmez.

## Unity geçişinde geçerli kurallar
- Unity sürümü doğrulanana kadar canlı oyunun yerine geçirilmez.
- Kullanıcı 29.12.2026'da toplu aktarımı başlattı: 4. derlemenin sonucu beklenmeden bütün içerik ve sistemler aktarılır. Sıra ve durum: `Unity/Belgeler/ILERLEME.md`; kesilen iş oradan sürer.
- iOS önceliklidir, Android derlemesi de doğrulanır.
- Optimizasyon grafik kalitesi düşürülmeden yapılır.
- Mevcut `.meta` GUID'leri, C#, FBX ve kaynak dosyaları korunur.
- Ücretli hizmetler otomatik etkinleştirilmez.
- Çalıştırılmayan ya da derlenmeyen hiçbir şey çalışıyor diye gösterilmez. Her aşamanın sonunda yapılanlar, değişen dosyalar, hatalar ve gerçek test sonuçları raporlanır.

## Derleme: resmî Unity Build Automation
- Paketler yalnız Unity Build Automation ile derlenir.
- Kullanıcı 29.12.2026'da elle başlatılan bir GitHub Actions derlemesi (`unity-paket.yml`) hazırlanmasını istedi; kilitli durur, çalıştırılmadı. Sonra Unity Cloud yolunu seçti: Android orada derlenir, iOS'ta Unity Cloud yalnız Xcode projesini üretir (ücretsiz Apple hesabının profilini kabul etmiyor), imzasız IPA'yı GitHub'ın Mac makinesi çıkarır (`unity-xcode-ipa.yml`; ZIP hazır olunca Unity Cloud kendisi başlatır), kullanıcı Siboot ile imzalar. Ayrıntı: `Unity/Belgeler/GITHUB_DERLEME.md` → "GEÇERLİ YOL".
- `UNITY_EMAIL` ve `UNITY_PASSWORD` kullanılmaz. GitHub Actions üzerinden üçüncü taraf Unity lisanslama yöntemi kullanılmaz.

| Ayar | Değer |
|---|---|
| Proje | Son Cephe |
| Branch | `unity-migration` |
| Project subfolder | `Unity` |
| Unity sürümü | 6000.3.31f1 |
| Platform | Android |
| Builder | Windows Micro |
| Bundle ID | `com.soncephe.unity` |
| Auto Build | Kapalı; derlemeyi kullanıcı elle başlatır |
| Pre-export method | `SonCephe.EditorTools.SCBulut.OnExport` (sahneleri üretir, projeyi denetler); #3'te çalıştı |

Android derlemeleri #3 ve #4 (29.12.2026) proje kurulumunda durdu; pre-export yöntemi çalışıyor. Nedenler düzeltildi (ayrıntı: `Unity/Belgeler/GECIS_DURUMU.md`), **Android derlemesi #5 başarılı** (29.12.2026, kullanıcı bildirdi): başarıyla biten ilk Unity derlemesi. Paket telefonda henüz denenmedi, iOS derlemesi #1 C# aşamasında durdu (asmdef başvuruları eksikti, düzeltildi; Android'i de durdururdu), #2 ve #4 imzada durdu (profil "Xcode managed"). **31.12.2026: Android #8 başarılı** (42,4 Windows dakikası, 571.870.832 bayt) ve **ilk imzasız IPA çıktı** (`sc-ios-xcode` #2, 15,6 Mac dakikası, 512.908.278 bayt); ikisi de `claude/gifted-keller-gatrln` dalından. iOS #3 telefonda oynandı (canlı hesap); çıkan hatalar düzeltildi, **iOS #4 başarılı** (16,8 dakika), telefonda denenmedi. İkinci telefon listesinin düzeltmeleri **yeni kuruluştaki `son-cephe-ios` #1**'de (18 dakika, başarılı, telefonda denenmedi); oyun içi güncelleme listesi pakete girmedi (ayrıntı: GECIS_DURUMU.md). Üçüncü telefon listesinin düzeltmeleri **`son-cephe-ios` #2**'de (17 dakika, başarılı, güncelleme listesi içinde, telefonda denenmedi). Yeni kuruluştaki Android **`sc-android-apk` #2 başarılı** (31.12.2026, 48 Windows dakikası, telefonda denenmedi). Karayel, zıplarken baş ve yeni silah sesleri **`son-cephe-ios` #3** (19 dakika) ve **`sc-android-apk` #3**'te (ikisi de başarılı, `625ec9cb`, telefonda denenmedi). Dördüncü telefon listesi **`son-cephe-ios` #4** (20 dakika, `94caa62c`) ve **`sc-android-apk` #4**'te (54 dakika, `ddfbfb2a`); ikisi de başarılı, telefonda denenmedi. 1.1.2027 düzeltmeleri ve yeni Kumru **`son-cephe-ios` #5**'te (19 dakika, `2033196e`, başarılı, telefonda denenmedi); Android'i derlenmedi. Direksiyon, yolcu, araçta harita, 5 cm mermi payı ve yankı düzeltmeleri **`son-cephe-ios` #6** (22,6 dakika) ve **`sc-android-apk` #5**'te (ikisi de başarılı, `530742b3`, telefonda denenmedi). Yeni tasarımlar, hareketler 01-18, Çanakkale 1915 ve 158.0-1 **`son-cephe-ios` #8**'de (2.1.2027, 22,9 dakika, `190de841`, başarılı, telefonda denenmedi; #7 kaldırılan Eğitim Alanı'nın zorunlu adresleri yüzünden durdu, düzeltildi); Android'i derlenmedi. Ocak 2027 Mac süresi ≈86/100: ay içinde yeni iOS derlemesi sığmaz. Ücretsiz dakika aşılırsa derleme kalıcı kilitlenir. Yeni sonuç gelince burası ve GECIS_DURUMU.md güncellenir.

## Web içeriğinin aktarımı
- Hiçbir mevcut oyun özelliği unutulmaz. Tam liste `Unity/Belgeler/GECIS_LISTESI.md`; bir madde ancak Unity'de çalıştığı görülünce `[x]` olur.
- Unity dalı 149.0-2'den açıldı; 150.0-1 farkı (Buz Perisi, RP değişiklikleri, kol ve eldiven düzeltmeleri) listededir.

## Teknik notlar
- **"Devam et" denince:** `Unity/Belgeler/ILERLEME.md` → "Devam et" bölümü. Yarım işler `calisma/<kol>` dallarındadır (ara kayıt; doğrudan birleştirilmez), ortamı `Unity/Tools/Devam/devam_kur.sh` kurar.
- Toplu aktarım: `Unity/Tools/Aktarim/BENIOKU.md`. Kaynak web sürümü `claude/oyun` dalındaki 150.0-1'dir (toplu aktarım onunla yapıldı; 2.1.2027'den beri bu daldaki `web/` ve `sunucu/` canlı daldaki 158.0-1 ile aynıdır).
- Durum ve derleme yolları: `Unity/Belgeler/GECIS_DURUMU.md`
- Unity sürümü: `Unity/ProjectSettings/ProjectVersion.txt`
- `Unity/Assets` altına dosya ekledikten sonra: `python3 Unity/Tools/Derleme/meta_uret.py`
- Commit'ten önce: `python3 Unity/Tools/Derleme/kaynak_denetimi.py` (Unity gerekmez, ~10 sn). Unity içindeki denetim: `SCDenetim.cs`; sorun varken paket çıkmaz.
- Prefaba ya da sahneye eklenen her MonoBehaviour/ScriptableObject kendi adını taşıyan dosyada durur ("Missing Script" nedeni). `GetComponent<X>() ?? ...`, `Shader.Find(..) ?? ...` ve `?.` kullanılmaz; `== null` ile bakılır.
- Kodla üretilen doku diske yalnız `SCDokuYazici` ile yazılır; oyunda `Apply(.., true)` ile CPU kopyası bırakılır. FBX'ler malzemesiz içe aktarılır: sahneye doğrudan konan modele `SCPrefabBuilder.Boya` ile malzeme atanır.
- Yeni bir paket türü kullanılınca derlemesi ilgili `.asmdef` dosyasına yazılır; dolaylı bağımlılık yetmez.
- C# denetimi: `Unity/Tools/Derleme/derleme_denetimi.py`; `Unity/` değişince GitHub'da da çalışır (`unity-kontrol.yml`). Sahne, görüntü ve paketleri denetlemez.
- RP iletileri ve UC ile seviye alma: `Unity/Belgeler/RP_SUNUCU.md`
- Web'den aktarılacak her şey: `Unity/Belgeler/GECIS_LISTESI.md`. Eksik ya da incelenmemiş web sürümü var mı: `git fetch origin claude/oyun && python3 Unity/Tools/Derleme/gecis_denetimi.py`
- Unity paket kimliği `com.soncephe.unity`. Yayındaki uygulama `com.soncephe.oyun` kullanır; aynı yapılırsa onun üstüne kurulur.
