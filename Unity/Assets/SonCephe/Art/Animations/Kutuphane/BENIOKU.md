# SON CEPHE – Animasyon kütüphanesi

Ortak animasyon kütüphanesi `Assets/SonCephe/Art/Animations/Kutuphane/SC_AnimKutuphanesi.fbx`.
Bu dosyada 64 gerçek animasyon klibi var: elle yapılmış animasyonlar ve hareket yakalama (mocap) kayıtları.
Klipler Erkek (Ali) iskeletine aktarıldı. Unity Humanoid sistemi aynı klipleri şu karakterlerde oynatır:

- Aşkım (Esma)
- Terörist
- Bütün botlar
- Zombi

Her karakter için ayrı dosya yok. Orijinal modeller değiştirilmedi.

## Kaynaklar ve lisanslar

| Kaynak | Klip | Lisans |
|---|---|---|
| Quaternius – Universal Animation Library 1 + 2 (Standard) | 46 | CC0 (kamu malı), `Kaynak/Quaternius/LISANS_CC0.md` |
| CMU Graphics Lab Motion Capture Database (BVH dönüşümü) | 10 | Araştırma ve ticari kullanımda ücretsiz. Verinin kendisi satılamaz. `Kaynak/CMU/READMEFIRST.txt` |
| OpenGameArt – Humanoid SoulsLike Animations (Gres) | 8 (4 yönlü hasar, 4 çapraz yürüyüş) | CC0, `Kaynak/OpenGameArt/LISANS_CC0.md` |

Quaternius ve CMU dosyaları GitHub aynalarından indirildi:

- IAFahim/humanoid-clips (Quaternius, CC0)
- una-dinosauria/cmu-mocap

Hiçbir ücretli içerik satın alınmadı.

## Erişilemeyen kaynaklar

| Kaynak | Durum |
|---|---|
| Mixamo | Site açılıyor ama indirmek için Adobe hesabıyla giriş gerekiyor. |
| Unity Asset Store | Unity hesabı gerekiyor. |
| ActorCore | Reallusion hesabı gerekiyor. |
| itch.io, cgtrader | Otomatik erişimi reddediyor (403/429, bot kontrolü). Aşılmaya çalışılmadı. |
| quaternius.com | Diğer paketleri Google Drive üzerinden veriyor; bu ortamdan indirilemedi. |
| opengameart.org | Tarandı, 8 klip alındı. "Character: US soldier" paketindeki emekleme (CC-BY 3.0) denendi: eller ve ayaklar üzerinde, kalça yüksek olduğu için kullanılmadı. |

## Klipleri yeniden üretme (Blender 4.x / 5.x)

```
cd Tools/Animasyon
blender -b -P sc_retarget.py -- ayar.json
```

`ayar.json` hangi kaynak klibin hangi ada aktarılacağını belirler.
Betik bütün klipleri yeniden üretir; FBX dosyasını ve `SC_AnimKutuphanesi_rapor.json` dosyasını baştan yazar.

Rapor dosyası her klip için şunları içerir:

- Döngü olup olmadığı
- Süresi
- Ayak kaymadan oynadığı doğal hız (m/sn)

Kullanılan yöntem kemik yönü hizalamalı dünya uzayı aktarımıdır:

- Kalça yüksekliği bacak boyuna göre ölçeklenir.
- Ayak zemine oturtulur.
- CMU kayıtlarında döngü ve yön otomatik bulunur. Kayma çıkarılır, yani klip yerinde oynar.

## Dışa aktarma kontrolü

`python3 klip_kontrol.py Cikti/SC_AnimKutuphanesi.glb` her klipte kemiklerin gerçekten dönüp dönmediğini ölçer.
Yalnız üç sabit tabanca nişan pozu hareketsiz çıkmalıdır.

## Unity kurulumu

Menüden **Son Cephe → Araçlar → Animasyon Kütüphanesini Kur** komutunu çalıştır.
**Son Cephe → Kurulumu Çalıştır** komutu da bu kurulumu yapar. Komut şu adımları izler:

1. FBX'i Humanoid olarak içe aktarır (Erkek ölçeği 1.8387).
2. Avatarı doğrular.
3. `SC_Insan`, `SC_Ali` ve `SC_Kopek` Animator'larını yeniden kurar.

Kütüphanedeki bir klip, Erkek.fbx'teki aynı adlı prosedürel klibin yerine geçer.

### Animator'a eklenenler

- **Yürüme:** İleri, geri, sol, sağ ve dört çapraz yön için ayrı klip var. Ayna veya tersine oynatma kullanılmıyor.
- **Koşu ve depar:** Oyun hızına yerleştirilir. Oynatma hızı, klibin doğal hızına oranlanır. Bu sayede ayak kaymaz.
- **Çömelerek yürüme:** İleri için kütüphane klibi kullanılır. CMU'nun yan ve geri kayıtları yeterince çömelik olmadığı için devre dışı (`SCAnimLibrary.Skipped`). Yan ve geri yürüme `Erkek.fbx` klipleriyle yapılır.
- **Zıplama:** Başlama, havada kalma ve iniş klipleri. Sert inişte yuvarlanma oynar (`Roll` tetiği, 4.5 m üstü düşüş).
- **Tırmanma ve engel aşma:** `MoveMode.Climb`. Zıplama tuşuna önde 0.5–2.3 m'lik bir kenar varken basılırsa karakter tırmanır.
  - Hareketi `CharacterMotor` yapar. Animasyon karakteri ikinci kez taşımaz.
  - Klip hızı tırmanma süresine eşlenir.
  - Tırmanırken üst gövde katmanı kapanır ve silah askıya alınır.
- **Ölüm:** Öne, arkaya ve patlamayla geriye savrulma. Canlanınca yüzüstü yatıştan kalkma klibi oynar.
- **Araç:** Koltuğa oturma ve koltuktan kalkma klipleri. Ardından sürücü ya da yolcu pozu.
- **Tabanca:** Nişan alma, yukarı/aşağı açıyla karışır (`AimPitch`). Ayrıca ateş ve şarjör değiştirme klipleri var.
- **Silahsız:** Yumruk (düz ve çapraz). 
- **Hasar:** Tepki, kurşunun geldiği yöne göre seçilir (ön, arka, sol, sağ). Kafadan vurulmada baş tepkisi oynar.
- **Eşya ve iyileştirme:** Eşya alma, sağlık kiti kullanma (`HealingUser` başlatır), sandık açma ve kapı.
- **Takım arkadaşını kaldırma:** Diz çökme klibi (`reviving`).
- **Lobi hareketleri:** Dans, onaylama ve kollarını kavuşturma.
- **Zombi klipleri:** Kütüphane dosyasında duruyor, hiçbir karakter kullanmıyor (zombi oyundan kaldırıldı).

## Hâlâ prosedürel ya da eksik olanlar

Bunlar ücretsiz kaynaklarda bulunamadı:

- Tüfekle yürüme/koşma için mocap. Tüfek tutuşu üst gövde katmanıyla ve el IK'sıyla yapılıyor.
- Yüzüstü askerî sürünme, yatarak ateş etme, yatarak şarjör değiştirme.
- Yana düşerek ölme.
- Merdiven çıkma ve inme. CMU 143_37 kaydı kullanılamaz durumdaydı.
- Pencereden geçme, duvara asılı kalma, araç kapısından binip inme.
- Kask takma, bandaj sarma, kapı kapatma, silahı inceleme, tabancayı kılıfa koyma ve kılıftan çekme.
- Koşmaya başlama ve durma, yerinde dönme, 180° dönme.
- Sudan çıkma, su altında yüzme.

Mixamo hesabı bağlanırsa bu klipler aynı betikle eklenebilir.
Mixamo FBX'leri için `ayar.json` dosyasına yeni bir `sources` girdisi ve `MAP_MIXAMO` kemik eşlemesi eklenmesi gerekir.

## SC_AnimSosyal.fbx (sürüm 34)

Altı ek klip: el sallama, zafer, tavuk dansı, salsa, perende ve içecek içme. Kaynak ve lisans her klip için `SC_AnimSosyal_rapor.json` içinde, özet tablo `Belgeler/ANIMASYON_RAPORU.md` içinde.

## SC_AnimAli.fbx (sürüm 68)

Ali'nin kendi hareketleri: `Ali_Run_F`, `Ali_Sprint_F`, `Ali_Walk_L/R`, `Ali_Jog_L/R`, `Ali_Run_L/R` (yerinde, 60 kare/sn). Kaynak, proje sahibinin yüklediği Mixamo (Adobe) dosyalarıdır: Running, sola gidiş ve sağa gidiş (Strafe). Ham FBX depoda yoktur.

- Üretim: `Tools/Animasyon/ali68/uret68.py` kaydı oyunun iskeletine aktarır, `unity_fbx.py` bu FBX'i yazar, geri okuyup karşılaştırır (sapma 0). Doğal hızlar `SC_AnimAli_rapor.json` içindedir.
- `SCAnimatorBuilder.BuildAli` bunlardan `SC_Ali.controller` dosyasını kurar: ayakta hareket iki boyutlu Blend Tree'dir (MoveX, MoveZ), sol ve sağ hızları eşittir. Öteki karakterler eski denetleyicide kalır.
- Kurulum: Unity'de "Son Cephe → Araçlar → Animasyon Kütüphanesini Kur" komutunu çalıştırın. Unity Editor'de denenmedi, yalnız derlendi.

## SC_AliTirman.fbx (sürüm 71)

Ali'nin engel aşması ve tırmanması: `Ali_Climb_Vault` (alçak ince engel, açık pencere), `Ali_Climb_Onto` (kutu, kaya, orta duvar), `Ali_Climb_Wall` (yüksek duvar). Rig Humanoid, 30 kare/sn, yerinde. Kaynak, proje sahibinin yüklediği Mixamo dosyalarıdır: Vault Over Box, Braced Hang To Crouch, Climbing. Ham FBX depoda yoktur.

- Üretim: `Tools/Animasyon/ali71/uret71.py` kaydı oyunun iskeletine aktarır; `unity_fbx71.py` bu FBX'i ve kökün yolunu (`AliClimbPathData.cs`) yazar, geri okuyup karşılaştırır.
- `CharacterMotor` engeli ölçer (yükseklik, kalınlık, üst boşluk, arkadaki zemin), türü seçer; `HumanoidIK` elleri kenara oturtur; silah tırmanırken sırta gider, bitince aynı yuvaya döner. Yalnız `SC_Ali` denetleyicisinde çalışır, öteki karakterler eskisi gibidir.
- Kurulum: "Son Cephe → Araçlar → Animasyon Kütüphanesini Kur". Unity Editor'de denenmedi; kod Unity kütüphanelerine karşı derlendi, yolun hesabı ayrıca sınandı.

## Ali_Crouch_Walk_L / _R
Adlar ters: `_L` sağa, `_R` sola adım atar (`Tools/Animasyon/ali77/yon.py`). Dosya değişmedi, `SCAnimatorBuilder` doğru yöne koyar.
