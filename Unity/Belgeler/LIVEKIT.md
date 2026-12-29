# LiveKit sesli konuşma: hazırlık durumu

**Kısa durum:** Unity tarafındaki bağlayıcı yazıldı ve gerçek SDK 2.2.0 kaynağıyla derlendi; paket projede **yok**, bu yüzden kapalı. Paket yokken takım konuşması oyun sunucusunun aktarmasıyla çalışır. Gerçek bir LiveKit sunucusuna bağlanma ve telefonda konuşma **denenmedi**.

## 1. Nasıl çalışır
| Parça | Dosya | Görev |
|---|---|---|
| Karar ve kurallar | `Assets/SonCephe/Scripts/Runtime/Web/Ag/SesKonusma.cs` | oda açma, kanal, susturma, uzaklık, izin, arka plan, yeniden bağlanma, yedek yol |
| LiveKit bağlayıcısı | `Assets/SonCephe/Scripts/SesLiveKit/LiveKitOda.cs` | SDK çağrıları; paket kurulunca `SC_LIVEKIT` kendiliğinden tanımlanır |
| Mikrofon ve hoparlör | `Assets/SonCephe/Scripts/Runtime/Web/Ag/SesAygiti.cs` | aktarma yolunun sesi, izin penceresi |
| Jeton | `sunucu/sesoda.js` (değişmedi) | `{t:'ses'}` → `{tur:'livekit', url, takim:{oda,jeton}, mac:{oda,jeton}}` ya da `{tur:'aktarma'}` |

Odalar takım kurulunca, maç başlayınca, ölünce ve maç bitince kendiliğinden açılır ve kapanır; ekranın yapacağı tek şey mikrofonu oyuncunun dokunuşuyla açmaktır.

| Özellik | Davranış |
|---|---|
| Takım | takım odası; lobide, maçta ve ölünce sürer |
| Yakın | maç odası; 5 m'ye kadar tam, 60 m'de sessiz, en çok 8 kişi |
| Herkes | maç odası; en çok 24 kişi |
| Uçakta | herkes birbirini duyar; atlayınca önceki kanala dönülür |
| Susturma | kendi mikrofonum, tek kişi, hoparlör, "yalnız takımım"; kişi düzeyi 0-2 kat (LiveKit'te 1'in üstü 1'de kalır) |
| İzin | yalnız dokununca istenir. iOS metni `SCSetup`/`SCAgKurulum` yazar; Android iznini Unity, `Microphone` kullanıldığı için ekler |
| Arka plan | mikrofon hemen bırakılır; 60 sn içinde dönülürse açılır, dönülmezse kapalı kalır |
| Kopma | 1, 2, 4, 8 sn aralarla yeniden denenir, yeni jeton alınır |
| Yedek yol | paket yoksa ya da 5 deneme tutmazsa takım konuşması sunucu aktarmasına düşer |

**Yedek yolun sınırı:** aktarmayla konuşanı Unity oyuncuları duyar. Web sürümü LiveKit kipindeyken aktarma sesini çalmaz, yani web'deki arkadaş duymaz. Canlı sunucuda LiveKit açıksa Unity ile web arasında ses için paket gerekir.

## 2. Eksik bağımlılık
| | |
|---|---|
| Paket | `io.livekit.livekit-sdk` 2.2.0 (Apache-2.0, resmî) |
| Etiket ve commit | `v2.2.0` = `ff7621631ec94838bac7a364ade2d9d216a1fe2c` |
| Git URL | `https://github.com/livekit/client-sdk-unity.git#v2.2.0` |
| Bağımlılığı | `com.unity.nuget.newtonsoft-json` 3.2.1 (Unity 6000.3.31f1 ile 3.2.2 gelir) |

Paketin yerel kitaplıkları Git LFS'tedir: 15 dosya, toplam ~261 MB. Yol, boyut ve SHA-256 listesi tek yerde durur: **`Unity/Tools/Derleme/livekit_kontrol.py`**. 15 değerin tümü `v2.2.0` LFS işaretçileriyle karşılaştırıldı, aynı. İndirilen paket klasörü şöyle denetlenir:
```
python3 Unity/Tools/Derleme/livekit_kontrol.py /sdk/klasoru
```
Oyunun gerçekten kullanacağı dosyalar:

| Platform | Dosya | Boyut |
|---|---|---|
| Android arm64 | `ffi-android-arm64/liblivekit_ffi.so` | 18,1 MB (sıkışınca 8,3 MB) |
| Android arm64 | `ffi-android-arm64/libwebrtc.jar` | 0,6 MB |
| iOS arm64 | `ffi-ios-arm64/liblivekit_ffi.a` | 49,4 MB (bağlanınca küçülür; ölçülmedi) |
| Hepsi | `Google.Protobuf.dll`, `System.Runtime.CompilerServices.Unsafe.dll` | 0,5 MB |

Proje yalnız ARM64 derlediği için Android paketi yaklaşık **9 MB** büyür (gzip ölçümü; gerçek APK ölçülmedi). iOS etkisi ilk derlemede ölçülmelidir.

## 3. Neden projeye alınmadı: denenen yollar (29.12.2026)
| Adres | Sonuç |
|---|---|
| `git lfs pull` (github.com LFS) | `batch response: access denied by the git proxy: livekit/client-sdk-unity is not in this session's authorized repository set` |
| GitHub release sayfası ve `api.github.com` | 403 `GitHub access to this repository is not enabled for this session` |
| `package.openupm.com` | vekil CONNECT 403 |
| `registry.npmjs.org/io.livekit.livekit-sdk` | 404, npm'de yok (`@livekit/rtc-node` Node içindir, Unity'de işe yaramaz) |
| `media.githubusercontent.com/media/livekit/client-sdk-unity/v2.2.0/<yol>` | 200; 15 dosya geldi, SHA-256'ları doğru |

Son satır GitHub'ın herkese açık LFS dosya adresidir ve bu oturumun ağ izninde açıktı. Ama aynı deponun LFS'i oturumun depo izinlerinde kapalı olduğu için dosyalar yalnız derleme denemesinde geçici klasörde kullanıldı; projeye, dala ya da manifest'e **eklenmedi**. Kullanılıp kullanılmayacağına kullanıcı karar verir.

**Manifest'e şimdi eklenmemeli:** LFS dosyaları çözülmezse yerlerine 130 baytlık metin işaretçileri gelir; Android ve iOS bağlayıcısı bozuk kitaplıkla durur.

## 4. Kullanıcının seçebileceği iki yol
**A. Unity Build Automation indirsin (telefondan yapılır)**
1. GitHub → `unity-migration` dalı → `Unity/Packages/manifest.json` → kalem simgesi.
2. `"dependencies": {` satırının altına ekle:
   ```
   "io.livekit.livekit-sdk": "https://github.com/livekit/client-sdk-unity.git#v2.2.0",
   ```
3. "Commit changes" de, Unity panelinden derlemeyi elle başlat.
4. Derleme LiveKit dosyasında durursa aynı satırı sil; oyun aktarmayla çalışmaya devam eder.

Derleme makinesinin LFS indirip indirmediği denenmedi. Çalışan bir 4. derleme görülmeden bu adıma geçilmemeli; yoksa hatanın kaynağı karışır.

**B. Dosyalar depoya konsun**
Kullanıcı onaylarsa geliştirme oturumunda SDK `Unity/Packages/io.livekit.livekit-sdk/` klasörüne yerleştirilir (yalnız Android arm64, iOS arm64 ve Windows Editor kitaplıkları, ~93 MB). Manifest satırı gerekmez. Depo büyür; telefondan yapılamaz, çünkü GitHub'ın web yüklemesi dosya başına 25 MB ile sınırlıdır.

İki yolda da sonra şunlar yapılır: `derleme_denetimi.py` (editor, android, ios), bir Android derlemesi ve iki gerçek telefonla konuşma.

## 5. Yapılan sınamalar
| Sınama | Sonuç |
|---|---|
| Bağlayıcı, gerçek SDK 2.2.0 kaynağıyla Android ve iOS derlemesi | 40/40 derleme temiz |
| Kurallar, sahte odalar ve gerçek jeton akışıyla (`ag_testi.sh ses`) | `AG_TESTLERI.md` › Ses |
| Gerçek LiveKit sunucusu, gerçek telefon, Bluetooth kulaklık, gelen arama | **Yapılmadı** |

Paket eklenince bakılacaklar: iOS bağlama sırası (SDK'nın `Editor/IosLinkOrderDiagnostics.cs` denetimi uyarırsa Xcode ayarı), hoparlörden yankı, `AudioSource` gecikmesi.
