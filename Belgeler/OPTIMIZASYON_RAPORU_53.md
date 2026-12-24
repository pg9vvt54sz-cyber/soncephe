# SON CEPHE – Mobil performans raporu (sürüm 53)

**Gerçek telefonda sürüm 53 henüz denenmedi.** "Önce" telefon değerleri canlı sürüm 52'den geldi. Öteki sayılar 4 çekirdekli bulut bilgisayarında, telefon görünümünde (800×360, Dengeli) ve gerçek oyun sunucusuyla 100 oyunculu Çanakkale maçında ölçüldü. Bu bilgisayarda ekran kartı yok; bu yüzden orada FPS ve ekran kartı süresi ölçülmez.

İki ayrı sürüm var:
- **Telefondaki oyun** (APK, IPA, tarayıcı): bu raporun ana konusu.
- **Unity projesi:** aynı istek orada da uygulandı, yalnız derlendi. Ayrıntı: `Unity/Belgeler/PERFORMANS_UNITY.md`.

Grafik menüsü, FPS seçenekleri, butonlar, harita boyutu, modeller ve oynanış değişmedi. Kayıtlı grafik ve FPS tercihlerine dokunulmaz.

## 1. Tespit edilen sorunlar

Gerçek iPhone ölçümü (sürüm 52, Çanakkale, yerde): 28–39 kare/sn. Oyunun kendi hesabı kare başına 6–13 ms, çizim komutlarının işlenmesi 9–17 ms. İkisi büyük olasılıkla birbirini bekliyor; toplamları 16,7 ms'lik kare süresini aşıyor. Telefonun işlem hızı maç boyunca sabit kaldı; bu ölçümlerde ısınıp yavaşlama görülmedi.

| Sorun | Etkisi |
|---|---|
| Her karakterin kemikleri ekran kartına ayrı gönderiliyordu | karede yaklaşık 29–32 gönderim |
| Ekranda olmayan karakterler de çizim listesinde hesaplanıyordu | boşa işlemci işi |
| Bazı parçalar için her karede yeniden gölgelendirici seçiliyordu | karede 6–7 kez |
| Karakter, füze, kaya ve siper modelleri ilk göründükleri anda hazırlanıyordu | 57 ms'ye varan anlık donma |
| Yerdeki eşya listesi baştan çiziliyordu | arayüz takılması |
| Her karede çok sayıda geçici nesne oluşuyordu | çöp temizliği sırasında takılma |
| Çözünürlük, sorun işlemcideyken de düşürülüyordu | görüntü bozuluyor, hız artmıyor |
| Uzun oyunda ısınmaya karşı bir önlem yoktu | — |

## 2. Düzeltilenler ve ölçümler (telefondaki oyun)

| Değer | Önce (52) | Sonra (53) |
|---|---|---|
| Kemik gönderimi, kare başına | yaklaşık 29 | 1 |
| Karenin işlemci süresi (bulut bilgisayarı) | 9,2 ms | 7,8 ms |
| Gereksiz gölgelendirici seçimi, kare başına | 6–6,8 | yaklaşık 1 |
| Geçici bellek (GC), kare başına | 293 KB | 242 KB |
| Geçici bellek (GC), saniyede | 17,2 MB | 14,2 MB |
| Uçaktan atlarken en uzun hesap | 58,7 ms | 27,4 ms |
| Havada en uzun hesap | 65,9 ms | 11 ms |
| Yerde en uzun hesap | 37,1 ms | 17,9 ms |
| Atladıktan sonra 50 ms'yi aşan kare | 4 | 0 |
| En yüksek üçgen sayısı | 402 bin | 377 bin |
| Ortalama üçgen sayısı | 259 bin | 265–268 bin (**azalmadı**) |
| 8 maç üst üste, maçlar arasında bellek | Test edilmedi | 27,0 → 26,9 MB, model ve doku sayısı sabit |

Takılma değerleri birer maçtan alındı; maçtan maça birkaç ms oynar.

## 3. İstenen başlıklar

| Başlık | Sonuç |
|---|---|
| Önceki FPS | iPhone, Çanakkale, yerde: 28–39 (sürüm 52, gerçek telefon) |
| Sonraki FPS | Test edilmedi |
| %1 düşük FPS | önce 10–29 (gerçek iPhone); sonra Test edilmedi |
| %0,1 düşük FPS | önce ölçülmüyordu; sürüm 53 bunu telefondan toplar |
| CPU | bulut bilgisayarında 9,2 → 7,8 ms; telefonda Test edilmedi |
| GPU | önce 17–29 ms (gerçek iPhone, yaklaşık ölçüm); sonra Test edilmedi |
| RAM | maçlar arası büyüme yok; telefondaki toplam RAM Test edilmedi |
| Draw call | önce 88–163 (gerçek iPhone); sonra Test edilmedi |
| Batches | bu motorda ayrı bir değer değil, draw call ile aynı |
| Üçgen | yukarıdaki tablo |
| GC Alloc | 293 → 242 KB/kare. Hedef olan 0 B'ye ulaşılmadı |
| Yükleme süresi | Test edilmedi |
| Termal | kural denemesi 6/6; gerçek ısınma Test edilmedi |

## 4. Eklenen ve geliştirilen sistemler

- **Tek kemik dokusu:** bütün karakterlerin kemikleri karede bir kez gönderilir. Görüntü önceki sürümle piksel piksel karşılaştırıldı, aynı.
- **Ekran dışı atlama:** görünmeyen ayaktaki karakter çizim listesine girmez. Oyun hesabı, sesi ve gölgesi sürer; oyuncu görünmez olmaz.
- **Önceden hazırlama:** düşman, silah, füze, kaya ve siper parçaları yükleme sırasında hazırlanır; siper parçaları karede bir tane gönderilir.
- **Dinamik çözünürlük:** sorun işlemcideyse çözünürlük düşmez, yalnız gölge seyrekleşir. Arayüz hep tam çözünürlükte.
- **Isınma yönetimi:** aynı hesap 20 saniye boyunca belirgin yavaşlarsa ve kare hızı hedefin altındaysa gölge, uzaktaki karakter animasyonu ve uzak dekor kademeli azalır. Soğuyunca geri gelir. Tarayıcı telefonun sıcaklığını vermediği için bu bir tahmindir.
- **Ölçüm:** telefon artık %0,1 düşük FPS'i ve ısınma basamağını da bildirir. Ad, kimlik, konum gönderilmez.
- **Unity:** cihaz sınıfı ölçümü, dinamik çözünürlük, ısınma, bellek bütçesi, harita akışı, nesne havuzu ve kayıt sistemleri.

## 5. Değiştirilen dosyalar

- **Oyun** (`Gelistirme/WebOyun/`): ara, buyuk, durbun, game, giris, golge, heli52, index.html, kalite, karlod, kavrama, kaya51, kovan, mac, olcum, siper52, siperciz52, tank52, yerde; ayrıca `lib/three.module.js` (yalnız sayı önbelleği).
- **Sunucu:** `mac.js`, `olcum.js`, `buyuk/siper52.mjs` (tankın ezdiği tel herkeste ezik görünür).
- **Unity:** 30 yeni, 48 değişen dosya; liste kendi raporunda.
- **Geri alma:** önceki hâl bu deponun geçmişinde, sürüm 52.0-1.

## 6. Desteklenen en düşük cihazlar

Hedef: iPhone 8 Plus / iOS 15 ve 3 GB RAM / Android 8.0. Bu cihazlarda **test edilmedi**. Ölçüm gelen gerçek telefonlar: iPhone 11/XR sınıfı ve iki Android telefon.

## 7. Kalan sorunlar

- Ortalama üçgen sayısı 220 bin hedefine inmedi. En büyük pay arazinin; telefonda darboğaz üçgen değil komut işleme olduğu için görüntü bozulmadan bırakıldı.
- Maça girerken (bekleme alanı) bir kez yaklaşık 0,4–0,5 saniyelik, uçağa binerken karartma sırasında 0,1–0,2 saniyelik duraklama sürüyor.
- Geçici bellek hedefi (0 B) tutmadı.
- Menüde 40 FPS yok, 45 var. "FPS seçeneklerini değiştirme" kuralı yüzünden dokunulmadı.
- Unity'de çevrim içi oyun kodu olmadığı için ağ bölümü orada uygulanmadı.

## 8. Gerçek telefonda doğrulanacaklar

Belgedeki 20 senaryonun hiçbiri gerçek telefonda yapılmadı: **Test edilmedi**. Önce bakılacaklar: Çanakkale'de yerdeki FPS, yakın çatışma, 30 dakikalık maçta ısınma, arka plandan dönüş, 3 GB RAM'li Android.

Oyun açıkken ölçümler kendiliğinden sunucuya gelir. Ek olarak Ayarlar › Grafik ve FPS › "TESTİ BAŞLAT (20 SN)" kullanılabilir.

## 9. Unity'de elle yapılacaklar

1. Projeyi 6000.0.32f1 ile açın.
2. `Son Cephe > Performans > Mobil Performans Kurulumu` komutunu çalıştırın.
3. Test Runner'da EditMode testlerini çalıştırın.
4. Telefona geliştirme derlemesi kurun; kayıtlar CSV olarak kendiliğinden tutulur.

Unity'de yapılan denetim: dört derleme (iki Runtime, Editor, Tests) 0 hata. Editor, telefon ve iOS'a özel kod çalıştırılmadı.
