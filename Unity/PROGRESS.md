# Ali karakter sistemi (Unity) – ilerleme

Güncelleme: 2026-12-26. Dal: `claude/optimistic-planck-av6mxc`. Unity 6000.0.32f1. Canlı web oyunu (`claude/oyun`) bu çalışmadan etkilenmez.

## En önemli not
**Unity Editor bu ortamda hiç açılmadı** (lisans yok). Kod gerçek Unity kütüphaneleriyle derlendi ve hareket kuralları motorsuz test edildi. Prefab, sahne, Animator ve URP malzemeleri depoda hazır dosya olarak YOK: Editor ilk açıldığında ya da `Setup All` ile üretilir. Görüntü, his, IK, fizik ve performans denenmedi.

## Durum
| Aşama | Durum | Nasıl denetlendi |
|---|---|---|
| Ali modeli + 189 klip | Bitti | Blender'da üretildi, ölçüldü; Unity Humanoid eşlemesi denenmedi |
| Kural çekirdeği (`Scripts/Logic`) | Bitti | 45 kural denemesi + klip tablosu denetimi geçti |
| Bileşenler (hareket, kamera, silah, IK, yüzme, araç, paraşüt, sağlık, dokunmatik) | Yazıldı | Editor/Android/iOS için derleniyor; çalıştırılmadı |
| Kurulum araçları (`Editor/`) | Yazıldı | Derleniyor; çalıştırılmadı |
| Editor ve Play testleri (`Tests/`) | Yazıldı | Derleniyor; çalıştırılmadı |
| Bulut kurulumu (`.github/workflows/ali-unity.yml`) | Yazıldı | Lisans gizli ayarı bekliyor; çalıştırılmadı |

## Çalıştırma
- Bilgisayarda: `Unity` klasörünü aç. İlk açılışta kurulum kendiliğinden başlar; elle: **Tools > Ali Character > Setup All**, sonra **Open Test Scene** ve Play. Yeni Input System için Editor bir kez yeniden başlatılır.
- Bilgisayarsız: GitHub gizli ayarlarına UNITY_LICENSE, UNITY_EMAIL, UNITY_PASSWORD ekle, `Unity/ALI_DERLE.txt` içindeki sayıyı değiştir. Sonuç Actions sayfasında `Ali-Unity-sonuc` olarak iner.
- Editor'süz denetim: `Gelistirme/UnityDerlemeDenetimi/derle.py`, `Gelistirme/AliTest`. Yeni dosyadan sonra `python3 -B Unity/Tools/AliCharacter/meta.py`.
- iOS uygulaması: macOS + Xcode + Apple imzası gerekir.

## Bilinen eksikler
- Kendi kaydı olmayan hareketler var olan kayıtlardan türetildi (çapraz yönler, yerinde dönüş, şarjör, tabanca çek/koy, bazı yüzme ve paraşüt yönleri). Her klibin kaynağı `Animations/klipler.json` içinde `kaynak` alanında; `türetildi` yazanlar gerçek kayıt değildir.
- Pompalı, keskin nişancı, hafif ve ağır makineli kendi klip setine sahip değil: tüfek klipleri + silaha özel el yeri kullanılır.
- Bıçak ve bombada ölçülmüş el tutuşu yok; yaklaşık değer kullanılır.
- `Ali_Ladder` klibi var, merdivene tırmanma kodu yok. `Ali_Land_Roll` (yuvarlanarak iniş) ve `Ali_Knife_Attack` klipleri hiçbir harekete bağlı değil. Ses dosyası yok.
- Hızlı sürünmede klip 2,8 kata kadar hızlanır. Birkaç geçiş ve ölüm klibinde en çok 5,6 cm yere girme var.
- Ali için LOD ağı yok. Çok oyunculu bağlantı yok; bu yalnız karakter sistemi.

## Sıradaki
1. Lisansla ilk gerçek Setup All; rapordaki sorunları düzelt.
2. Editor ve Play testleri; düşenleri düzelt.
3. Telefonda APK: el-silah oturması, ayak kayması, FPS, düğme yerleri.
4. Merdiven, sesler, silah türüne özel klipler.
