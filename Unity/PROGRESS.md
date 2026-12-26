# Ali karakter sistemi (Unity) – ilerleme

Güncelleme: 2026-12-26. Dal: `claude/optimistic-planck-av6mxc`. Unity 6000.0.32f1. Canlı web oyunu (`claude/oyun`) bu çalışmadan etkilenmez.

## En önemli not
**Unity Editor bu ortamda hiç açılmadı** (lisans yok). Kod gerçek Unity kütüphaneleriyle derlendi ve hareket kuralları motorsuz test edildi. Prefab, sahne, Animator ve URP malzemeleri depoda hazır dosya olarak YOK: Editor ilk açıldığında ya da `Setup All` ile üretilir. Görüntü, his, IK, fizik ve performans denenmedi.

## Durum
| Aşama | Durum | Nasıl denetlendi |
|---|---|---|
| Ali modeli + 189 klip | Bitti | Blender'da üretildi, ölçüldü; Unity Humanoid eşlemesi denenmedi. 3 kademeli LOD: `Tools/AliCharacter/lod.py` |
| Kural çekirdeği (`Scripts/Logic`) | Bitti | 52 kural denemesi + klip ve ses tablosu denetimi geçti |
| Bileşenler (hareket, kamera, silah, IK, yüzme, araç, paraşüt, sağlık, dokunmatik) | Yazıldı | Editor/Android/iOS için derleniyor; çalıştırılmadı |
| Merdiven (`AliLadder`, `AliLadderClimb`) | Yazıldı | Basamak aralığı klipten ölçüldü (28 cm), evre ve el yeri kuralları test edildi; ekranda görülmedi |
| Sesler (`Scripts/Audio`, `Audio/`) | Yazıldı | 95 dosya, her birinin kaynağı `Audio/LISANS.md` içinde; oyun içinde dinlenmedi |
| Kurulum araçları (`Editor/`) | Yazıldı | Derleniyor; çalıştırılmadı |
| Editor ve Play testleri (`Tests/`) | Yazıldı | Derleniyor; çalıştırılmadı |
| Bulut kurulumu (`.github/workflows/ali-unity.yml`) | Yazıldı | Lisans gizli ayarı bekliyor; çalıştırılmadı |

## Çalıştırma
- Bilgisayarda: `Unity` klasörünü aç. İlk açılışta kurulum kendiliğinden başlar; elle: **Tools > Ali Character > Setup All**, sonra **Open Test Scene** ve Play. Yeni Input System için Editor bir kez yeniden başlatılır.
- Bilgisayarsız: GitHub gizli ayarlarına UNITY_LICENSE, UNITY_EMAIL, UNITY_PASSWORD ekle, `Unity/ALI_DERLE.txt` içindeki sayıyı değiştir. Sonuç Actions sayfasında `Ali-Unity-sonuc` olarak iner.
- Editor'süz denetim: `Gelistirme/UnityDerlemeDenetimi/derle.py`, `Gelistirme/AliTest`. Ses eklemek: `AliSoundTable.cs` tablosuna yaz, `ses.py` çalıştır. Yeni dosyadan sonra `python3 -B Unity/Tools/AliCharacter/meta.py`.
- iOS uygulaması: macOS + Xcode + Apple imzası gerekir.

## Bilinen eksikler
- Kendi kaydı olmayan hareketler var olan kayıtlardan türetildi (çapraz yönler, yerinde dönüş, şarjör, tabanca çek/koy, bazı yüzme ve paraşüt yönleri). Her klibin kaynağı `Animations/klipler.json` içinde `kaynak` alanında; `türetildi` yazanlar gerçek kayıt değildir.
- Pompalı, keskin nişancı, hafif ve ağır makineli kendi klip setine sahip değil: tüfek klipleri + silaha özel el yeri kullanılır.
- Bıçak ve bombada ölçülmüş el tutuşu yok; yaklaşık değer kullanılır.
- `Ali_Roll` klibi `Ali_Land_Roll` ile aynı kayıttır, kullanılmıyor.
- Merdivene tepeden binişin kendi klibi yok: karakter dönüp kenardan aşağı kayarak tutunur. Merdivende silah kullanılmaz.
- Su sesleri (sıçrama, kulaç, su altı) kayıt değil, `Unity/Tools/AliCharacter/ses.py` ile üretildi. M60, VZ61 ve KSR29 için o silahın kendi kaydı yok: benzer silahların kayıtları kullanıldı. Yaralanma için insan sesi yok.
- CC BY sesler için `Audio/LISANS.md` sonundaki atıflar oyunun hakkında ekranında gösterilmelidir; bu ekran henüz yok.
- Hızlı sürünmede klip 2,8 kata kadar hızlanır. Birkaç geçiş ve ölüm klibinde en çok 5,6 cm yere girme var.
- Uzak ağlar (`Models/Ali_LOD.fbx`, %45 ve %16 üçgen) Blender'da ölçüldü; geçiş uzaklıkları Editor'de görülmedi. Çok oyunculu bağlantı yok; bu yalnız karakter sistemi.

## Sıradaki
1. Lisansla ilk gerçek Setup All; rapordaki sorunları düzelt.
2. Editor ve Play testleri; düşenleri düzelt.
3. Telefonda APK: el-silah oturması, ayak kayması, FPS, düğme yerleri.
4. Silah türüne özel klipler, ses atıf ekranı.
