# APK ve IPA alma

**Durum (31.12.2026):** Android derlemesi #1 başarılı (Unity Cloud, 21,3 dakika, APK 120 MB). Telefonda denenmedi. **iOS derlemesi #2 başarılı (31.12.2026, 7,7 Mac dakikası): Unity Cloud imzasız `build.ipa` verdi** (113.168.850 bayt, arm64, iOS 15+, `com.soncephe.rehine`, imza ve profil yok); telefonda denenmedi. iOS derlemesi #1 5,2 dakikada durdu: LiveKit paketindeki kamera kodu yüzünden iOS kamera açıklaması istiyordu, eklendi. Unity Cloud, imza kaydı bağlı olmayan iOS yapılandırmasını derlemiyor; bu yüzden SON CEPHE'nin kaydı bağlı ve yapılandırmada `com.soncephe.unity` yazıyor. Paket yine `com.soncephe.rehine` kimliğiyle çıkar (`RehineKurulum.Kimlik`), Xcode adımı imzalamaz (`Araclar/iOS`).

Unity Cloud → Son Cephe projesi → Build Automation → Configurations → yeni yapılandırma. SON CEPHE'nin yapılandırmaları olduğu gibi kalır.

| Ayar | Android | iPhone |
|---|---|---|
| Ad | `rehine-android` | `rehine-ios` |
| Branch | `claude/gifted-keller-gatrln` | aynı |
| Project subfolder | `RehineKurtarma` | aynı |
| Unity | 6000.3.31f1 | aynı |
| Builder | Windows Micro | Mac (ücretsiz plandaki en küçük) |
| Bundle ID | `com.soncephe.rehine` | `com.soncephe.rehine` |
| Auto Build | kapalı | kapalı |
| Pre-export method | `Rehine.EditorTools.RehineKurulum.OnExport` | aynı |
| İmza | otomatik debug anahtarı | SON CEPHE iOS'ta kullanılan dosyalar (yalnız kayıt için istenir) |

## APK
`rehine-android` → Build. Bitince APK Unity Cloud'dan iner.

## IPA
Unity Cloud, ücretsiz Apple hesabının profiliyle imzalayamıyor. Bu yüzden Unity Cloud yalnız Xcode projesini üretir, GitHub'ın Mac makinesi imzasız `Rehine.ipa` çıkarır, kullanıcı Siboot ile imzalar.
1. `rehine-ios` → Advanced settings → Environment variables: `SC_UNITY_KEY_ID`, `SC_UNITY_KEY_SECRET`, `SC_GITHUB_TOKEN`, `SC_ZIP_PAROLA`. SON CEPHE iOS'taki değerlerin aynısı; `SC_ZIP_PAROLA` GitHub'daki gizli değerle aynı olmalı.
2. Build. İlk adım anahtarları dener; yanlışsa dakika harcamadan durur.
3. Unity Cloud'daki yapı sonunda **kırmızı görünür, beklenen sonuçtur**: Xcode projesi yüklenince bilerek durur.
4. GitHub → Actions → "Xcode projesinden IPA" kendiliğinden başlar. Bitince sayfanın altındaki `Rehine_imzasiz_ipa` iner.

Bu yol SON CEPHE'de bağlantı denemesini geçti, ama **şimdiye kadar hiç IPA üretmedi**. Ayrıntı: `unity-migration` dalında `Unity/Belgeler/GITHUB_DERLEME.md`.

Ücretsiz sınır (ayda 100 Mac ya da 200 Windows dakikası) aşılırsa Build Automation ertesi ay da kapanabilir. Her derlemeden önce Usage allowance sayfasına bakılır.
