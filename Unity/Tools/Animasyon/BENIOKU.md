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
3. `SC_Insan` ve `SC_Zombi` Animator'larını yeniden kurar.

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
- **Zombi:** Bekleme ve tırmalama saldırısı.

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

## sosyal_paketle.py (sürüm 34)

Ek klipleri tarayıcı oyununun `sosyalklip.js` dosyasına paketler. Oyun sürümünün hareket üst katmanları (`salin.js`, `kavrama.js`, `bombaat.js`) klip değil, kod olarak hesaplanır.

## hareket62 (sürüm 62, istek 120)
Tarayıcı oyunundaki yürüme, koşma, yana/geriye gidiş, zıplama, eğilme, yatma ve sürünme klipleri (25 klip, `klip62.js`). Unity projesindeki Animator bu sürümde değişmedi.
1. `bash al.sh 35_01` gibi: CMU kaydını `bvh/` içine indirir (ham kayıt depoya konmaz).
2. `python3 uret62.py [klip adı …]`: `ayar62.py` içindeki ayarlarla üretir, `klip62.json` dosyasına ekler, önizleme şeridi çizer.
3. `python3 klipyaz.py`: `klip62.json` → oyunun `klip62.js` dosyası. (Betiklerdeki yollar çalışma klasörüne göredir.)
`glb_ayikla.py` model paketinden eski klipleri çıkarır. Seçici: `anim62.js` (`sec62` klip, `yatik62`/`durus62` geçişteki duruş). Ölçüm: `Gelistirme/WebOyun/testler/v62/gecis62.cjs`.
Kolların sallanışı `sal`, gövde eğimi `egim`, adım sıklığı `kad`, doğal hız `hiz` ile ayarlanır. `kalca` çok yüksek, `kad` çok düşük olursa bacak uzanamaz ve diz kırılır; `dizbak.py` ile bakılır.

