# Ağ sınamaları: sonuçlar (29.12.2026)

C# istemcisi (`Web/Ag`), web 150.0-1'in **gerçek sunucu koduna** karşı yerel olarak koştu: 2-4 sahte oyuncu, ayrı kapı, geçici veri. Canlı sunucuya bağlanılmadı. Sunucu dosyaları değişmedi.
Bunlar **ağ ve kural** sınamalarıdır. Ekran, sahne, görüntü, telefon ve gerçek mobil hat burada denenmedi.

Koşma: `AG_PROTOKOLU.md` › 8.

## Bomba hasarı

**Belirti:** Çanakkale'de atan oyuncu ayağının dibindeki bombadan bazen hiç hasar almıyordu.

**Kök neden (kanıtlı): oyuncunun yeri y = 0 bildiriliyordu.** Başlangıç iletisinin `yer` alanı yalnız `[x, z]`'dir; yükseklik `konum` alanındadır. İstemci `Yerim`'i `yer`'den dolduruyor, sınama kuklası da onu olduğu gibi yolluyordu. Sunucu yerin 5 m altına kadar olan konumu kabul eder; bomba zeminin üstünde patlayınca arada arazi kalır ve hasar 0 olur. Zemin 5 m'den yüksekse sunucu yeri düzelttiği için sorun görünmüyordu: "bazen" oluşunun nedeni budur.

| Kanıt | Sonuç |
|---|---|
| Eski kukla, 60 koşu | yerin altında 8/8 hasarsız, zeminde 52/52 hasarlı |
| Aynı yerde y = 0, zemin 1,8-4,8 m | 12/12 hasarsız |
| Aynı yerde y = 0, zemin 6 m'den yüksek | 12/12 hasarlı (sunucu düzeltti) |
| Aynı yerde, zemine basan oyuncu | 24/24 hesaplanan hasarı aldı |
| Düzeltmeden sonra eski senaryo (Çanakkale, bot ve rastgele bombardıman açık, 2 iş parçacığı yük) | art arda 42/42: tek bomba, bayılma, kaldırma ve iyileşme tam; hata 0. Tek sınama çiftiyle ayrıca 12/12 |

**Düzeltme:** `MacBaslangic.Yerim` artık `konum`'dan yüksekliğiyle okunur; kukla araziyi izler. Sunucuda bomba uçuşu, görüş, hasar ve takım kuralı doğru çalışıyor.

**Sunucuda isteğe bağlı sertleştirme (yapılmadı):** `sunucu/denetim.js` `dikey` içindeki `- 5` payı, hileli bir telefonun yerin altından konum bildirip patlamadan korunmasına izin verir. Pay 1,5 m'ye indirilebilir; merdiven, köprü ve siperlerde ayrıca denenmeden canlıya alınmamalıdır.

**Sınamanın kendi hatası (düzeltildi):** Daha önceki koşularda kaldırma bazen olmuyor, ölçüt de bunu geçti sayıyordu (ör. 30 koşunun 8'i). İzlenen beş örnekte neden aynıydı: yakında başka bir sınama çiftinin bombası patlayınca kukla onu kendisininki sanıyor, gereksiz ikinci bombayı atıyor ve yerdeki oyuncuyu öldürüyordu. Kukla artık tek bomba atar; akışın bir adımı eksikse koşu geçmez. Eski 30/30 gibi toplamlar yalnız "bomba işledi" anlamına gelir.
O yabancı bombalar 2-2,5 m'den hasar vermedi. Görüş açık, doğuş koruması bitmişti; kodda geriye takım arkadaşı kuralı kalıyor (`mac.js` `dost`). Takımları ayrıca yazdırılmadı.

### Mesafe tablosu
Beklenen hasar istemci tarafında bağımsız hesaplandı: `120 × (1 − d/8)^1,2`, yelek payı, arazi ve kutu görüşü. Sayılar doğru/deneme; parantezde en büyük sapma (can). Her düşman satırında ayakta, çömelik, yatık × yelekli, yeleksiz × 5 tekrar vardır.

| Durum | Ambar | Kum Kale | Çanakkale | Karayel |
|---|---|---|---|---|
| Düşman 0 m | 30/30 (0,04) | 30/30 (0,04) | 30/30 (0,37) | 30/30 (0,43) |
| Düşman 1 m | 30/30 (0,41) | 30/30 (0,51) | 30/30 (0,55) | 30/30 (0,49) |
| Düşman 2 m | 30/30 (0,35) | 30/30 (0,55) | 30/30 (0,55) | 30/30 (0,35) |
| Düşman 3 m | 30/30 (0,46) | 30/30 (0,46) | 30/30 (0,41) | 30/30 (0,34) |
| Düşman 4 m | 30/30 (0,39) | 30/30 (0,39) | 30/30 (0,35) | 30/30 (0,42) |
| Düşman 5 m | 30/30 (0,30) | 30/30 (0,40) | 30/30 (0,28) | 30/30 (0,36) |
| Düşman 6 m | 30/30 (0,30) | 30/30 (0,40) | 30/30 (0,35) | 30/30 (0,30) |
| Düşman 7,85 m | 30/30 (0,25) | 30/30 (0,25) | 30/30 (0,20) | 30/30 (0,25) |
| Düşman 8,1 m | 30/30 (0,00) | 30/30 (0,00) | 30/30 (0,00) | 30/30 (0,00) |
| Düşman 10 m | 30/30 (0,00) | 30/30 (0,04) | 30/30 (0,00) | 30/30 (0,00) |
| Düşman, ileri atılan bomba | 20/20 (0,18) | 20/20 (0,14) | 20/20 (0,24) | 20/20 (0,38) |
| Düşman, duvar arkası (0 beklenir) | 10/10 (0,00) | 10/10 (0,00) | 10/10 (0,00) | 10/10 (0,00) |
| Düşman, duvarın aynı yanı | 10/10 (0,03) | 10/10 (0,03) | 10/10 (0,37) | 10/10 (0,43) |
| Atanın kendisi | 150/150 (0,06) | 150/150 (0,04) | 150/150 (0,37) | 150/150 (0,47) |
| Kendisi, ileri atış | 10/10 (0,25) | 10/10 (0,10) | 10/10 (0,15) | 10/10 (0,21) |
| Takım arkadaşı (0 beklenir) | 150/150 (0,00) | 150/150 (0,00) | 150/150 (0,00) | 150/150 (0,00) |
| Takım arkadaşı, ileri atış | 10/10 (0,00) | 10/10 (0,00) | 10/10 (0,00) | 10/10 (0,00) |
| Takım arkadaşı, siper | 10/10 (0,00) | 10/10 (0,00) | 10/10 (0,00) | 10/10 (0,00) |
| Sis bombası (0 beklenir) | 10/10 (0,00) | 10/10 (0,00) | 10/10 (0,00) | 10/10 (0,00) |

Toplam **2720/2720** ölçüm. Bir patlama birden çok kişide ölçülür; bir haritanın turu 171 patlamadır, dört haritada 600'ü aşar. Takım arkadaşı ve 8 m dışı 0 hasar aldı. 100 canla: Ambar ve Kum Kale'de ölür, Çanakkale ve Karayel'de bayılır; yelekli 1 m'de sağ kalır (49-50 can).
Yalıtılmış sunucu denetimi (`ag_saha.cjs`): 264 denetimli patlama ve 256 doğuş denemesi, 0 hata.

## Maç sistemleri

| Koşu | Son sonuç |
|---|---|
| Çanakkale: araç, tank, havan, obüs, füze, karargâh, helikopter, uçak, revir, izleme | 110 geçti, 0 kaldı (art arda dört koşu) |
| Karayel Adası: uçak, takip, kapı, cam, araç, yardım, kırmızı bölge, alan | 42 geçti, 0 kaldı |
| Kum Kale: 8 el, silah, yer değişimi, puan, kapı, AWM | 27 geçti, 0 kaldı |
| Bozuk hat | 13 geçti, 0 kaldı (üç koşu) |
| Ses | 38 geçti, 0 kaldı |
| Lobi, Ambar ve Çanakkale akışı (`hepsi`) | sayılar temiz; akış 134 geçti, 0 kaldı (art arda üç koşu) |

| Sistem | Ölçülen |
|---|---|
| Araç | 9 m'den uzaktan binilmez; düşman binemez; koltuklar dört ekranda aynı; 110 m sürüşte sıçrama 0 cm, karşı ekran en çok 2,7 m geride; yakıt sunucu 97,80 = hesap 97,80; bitince ikisi de iner |
| Araç hasarı | mermi, lastik, çarpma (tek seferde canın %12'si), hızlı araçla ezme 200; patlayınca içindeki ölür |
| Sürücü kopunca | araç durur, yolcu inebilir; sürücü aynı koltuğa döner ve sürer |
| Tank | top 1000 → 663 can; dolmadan atmaz; araca 900; patlayınca içindeki ölmez; makineli 15/15, şoför atamaz |
| Havan | 3/3 atış, hasar uzaklığa uygun; uçuş süresi 5,35 sn (hesap 5,37); dolu havana ikinci kişi geçemez; uzaklaşan düşer |
| Obüs | nişancı ve doldurucu; ikiyle dolum 4,0 sn; 3/3 atış; nişancı çıkınca doldurucu nişancı olur |
| Füze | kilit 1,2 sn, hedefe uyarı, tek füzede araç yok olur, 3,5 sn ara |
| Karargâh | sahipsizken aracına binilmez; ele geçirme üç ekranda aynı; helikopter ve kamyon yalnız sahibine |
| Helikopter | 40 m kalkış, 200-390 m uçuş; sıçrama en çok 9 cm; makineli 12/12; havada inen düşer; iniş; patlama; yeniden gelme |
| Savaş uçağı | uçuş ve 3 bomba (r 13). Bugün hiçbir haritaya konmuyor; sınama için eklendi |
| Revir, izleme | tek hak, 2,4 sn sonra yatak, 8,2 sn sonra canlanma; takım arkadaşı ve öldüren takım izlenir; lobiden izleyen konum göndermez, çıkınca listeden düşer |
| Uçak (Karayel) | yer sunucuyla 0,0 m fark; erken atlama reddi; takipçi liderle atlar ve ~8 m yanına iner |
| Kapı, cam | 1409 kapı, 5891 cam; açma ve kırma üç istemcide aynı; kopup dönen ve sonradan giren de görür; açanı yalnız takımı bilir |
| Yardım sandığı | yer ve içerik iki ekranda aynı; aynı eşyayı ikinci kişi alamaz |
| Kırmızı bölge | uyarı 12,0 sn; 6/6 hasar formüle uygun |
| Güvenli alan | 9/9 an sunucuyla aynı; dışarıda 2,49 can/sn (kural 2,60) |
| Kum Kale | 5-3 biten 8 elin puanı iki yanda aynı; 4. elden sonra yer değişti; her elde ayrı silah seçildi; yeni elde kapılar sıfırlandı |

Zırhlı araçta bomba, yakın dövüş, tabanca ve yağma ayrıca `SavasAgTesti.cs` ile sınanır (18/18).

### Bozuk hat
| Durum | Karşı ekranda sıçrama | En çok geride | Sunucu düzeltmesi |
|---|---|---|---|
| Temiz | 1 cm | 1,4 m | 0 |
| 120 ms | 2 cm | 1,9 m | 0 |
| 120 ± 80 ms | 28 cm | 2,7 m | 0 |
| 300 ± 100 ms | 14 cm | 4,0 m | 0 |

Hat 4 sn takılınca bağlantı kopmadı, kaçan iletiler sırayla geldi. Art arda 6 kopmanın 6'sında aynı maça ve aynı yere dönüldü (en uzun 0,6 sn). Sunucu yeniden başlayınca 4,6 sn'de bağlanıldı; maç kapandı (maçlar bellektedir), oturum sürdü, yeni maç açıldı. Paketler WebSocket/TCP üzerinden sırayla gelir; sıra bozulması bu yüzden denenmedi.

### Ses
Sahte LiveKit odaları, gerçek sunucu jetonu: takım, yakın (11 uzaklıkta düzey doğru) ve herkes kanalı, kişi susturma, bas-konuş, izin reddi, arka plan (62 sn), yeni jetonla dönüş (1,0 sn), ses sunucusu yokken aktarmaya düşüş (16,6 sn) ve geri dönüş. Gerçek LiveKit sunucusu ve telefon denenmedi: `LIVEKIT.md`.

## Bulunup düzeltilen istemci hataları
| Hata | Etkisi |
|---|---|
| `Yerim` yüksekliği 0 | oyuncu yerin altında sayılır, bomba işlemez |
| Uçak hızı her haritada 58 | Karayel'de (92) uçağın yeri 10 saniyede ~470 m kayar, atlama anı yanlış |
| Uçağın boyası okunmuyordu | uçağın deseni sunucununkiyle eşleşmezdi |
| Havan ve obüsün listedeki durumu güncellenmiyordu | dolu, boş ve kullanan bilgisi başlangıçta kalırdı |
| Ses odaları elle açılmazsa kurulmuyordu; paket yoksa ses hiç çalışmıyordu | artık kendiliğinden kurulur, aktarmaya düşer |
| Sıralamada galibiyet sayısı "oran" adıyla geliyordu; gizli istatistik ayırt edilmiyordu | `Galibiyet` ve `Gizli` |
| Son oynananlarda maç türü yanlış türde okunuyor, takım arkadaşı bilgisi atılıyordu | `Mod` ve `TakimArkadasi`; listede görünür |
| Maç geçmişinde takım boyu, kaldırma, gerçek ve bot sayısı, beraberlik yoktu | eklendi (`Dereceli` ve `OzelOda` ile) |
| Yönetici hediyesi yanıt döndürmüyordu | `HediyeSonucu`: yeni eşya sayısı ve bildirim |
| Takım daveti yalnız çevrim içi arkadaşa gidiyordu | bugün birlikte oynanana da gider; kararı sunucu verir |
| Kişisel karakterin yalnız varlığı okunuyordu | kimliği okunur (sahibi olan hesapla sınanmadı) |

## Açık kalanlar
- Füze bir uzun koşuda patladı ama aracı bulmadı; sonraki 11 koşuda tekrarlamadı. Arada kalan arazi tümseği olabilir, kanıtlanmadı.
- Ağır yük altında (makinede işlemci sayısının 10 katı iş) karşı oyuncunun görüntüsü iki koşuda ilk okumada yerinden 0,6 m'den fazla geride kaldı; son paketi doğruydu. Oyundaki gibi her karede okununca dokuz koşuda tekrarlamadı.
- Sunucuda (değiştirilmedi): havada araçtan inen oyuncunun reddedilen bir paketi de düşüş sınırını (`hava51.js` `dusus`, `hvY`) aşağı çeker; ardından her paket reddedilir ve oyuncu havada asılı kalır. Yolcu inerken eski yerini bildirirse olur; istemci bildirmediği sürece görülmez. En küçük düzeltme: `hvY`'yi yalnız konum kabul edilince yazmak.
- `PembeCabrio` sunucunun vitrin araç listesinde yok (`salon.js` `ARAC`, "arac.js ile aynı liste" diyor ama eksik): RP ile kazanan bile vitrine koyamaz, `kilitli` yanıtı alır. Koddan okundu, sunucu değiştirilmedi. Düzeltme: listeye `'PembeCabrio'` eklemek; sahiplik denetimi de gerekir, çünkü `aracGecer` yalnız `sn` işaretli araçta hakka bakar, bu araç ise `rp` işaretlidir.
- Havada araçtan inen, kara durumu bildirirse sunucu düşüşü atlar; oyuncu kodu inerken `Hava` bildirmelidir.
