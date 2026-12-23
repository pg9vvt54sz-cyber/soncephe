# SON CEPHE – Hata düzeltme raporu (sürüm 34)

Hatalar önem sırasıyla yazıldı. "Önce / sonra" sütunu aynı testin düzeltmeden önceki ve sonraki sonucudur. Testler bulut bilgisayarında yapıldı; gerçek telefonda ve gerçek VPS'te denenmedi.

## Yüksek önem

| Hata | Düzeltme | Önce / sonra |
|---|---|---|
| Sunucudaki hesap klasörü (şifre özetleri) diğer kullanıcılarca okunabiliyordu | Klasör yalnız oyunun kendi kullanıcısına açık | Kurulum testi geçti |
| Aynı anda yollanan isteklerle giriş ve kod deneme sınırı aşılıyordu | Sınır istek başlarken sayılıyor | 80 denemenin 80'i geçiyordu, şimdi 6'sı |
| Alınmamış eşya yere atılarak çoğaltılabiliyordu | Sunucu yalnız gerçekten taşınan eşyayı kabul ediyor | Hata testi 0/9, şimdi 9/9 |
| Yanıtları okumayan bir bağlantı sunucu belleğini şişiriyordu | 4 MB birikince bağlantı kesiliyor | Hata testi 0/9, şimdi 9/9 |
| Maç kurulurken kopan oyuncu maçta hayalet olarak kalıyordu | Kopan oyuncu maça alınmıyor | Hata testi 0/9, şimdi 9/9 |
| İki kare arasında basılıp bırakılan ateş yutuluyordu | Basış bir kare bekletiliyor | HUD testi 34/38, şimdi 38/38 |

## Orta önem

| Hata | Düzeltme |
|---|---|
| Bomba butona basınca hemen atılıyordu | Bomba ele geliyor, yalnız ateş bırakılınca atılıyor, çarpıyla iptal ediliyor |
| Koşarken ve depar atarken ayak kayıyordu | Basan ayak yere kilitli (koşuda 23,6 cm'den 0,2 cm'ye) |
| Merdivende ayak basamağa giriyordu | Her ayak kendi basamağına basıyor (karelerin %25'inden %0,5'ine) |
| Sağa ve sola eğilince bütün gövde ayaklarla birlikte yatıyordu, karşı oyuncu bunu görmüyordu | Belden eğiliyor, ayaklar yerinde, karşı oyuncu da görüyor |
| Silahsız çömelirken gövde öne çöküyordu | Gövde dik |
| 120 Hz ekran açılışta 60 Hz sanılıyordu, 144 Hz ekranda 120 sınırı işlemiyordu | Ölçüm yükleme bitince yapılıyor (benzetim 52/52) |
| Her aracın direksiyon mili ekran kartı belleğinde ayrı kopya bırakıyordu | 12 araç tek kopyayı paylaşıyor |
| Bozulan oyuncu dosyası hesapları kaybettirebilirdi | Bozuk dosya ayrı saklanıyor, her gece yedek alınıyor (13/13) |
| Docker kurulumunda bir dosya eksikti | Eklendi (Docker derlemesi denenmedi) |

## Düşük önem (ekranlar)

- "Görüş açısı" ayarı çalışmıyordu. Kaldırıldı.
- Profildeki ENVANTER levhası dokunuş almıyordu.
- Arkadaş kartında rütbe simgesi adın ilk harfini örtüyordu.
- Karakter kartlarının ikinci sırası kesikti, grafik kartları sıkışıktı.
- Maçta ses kanalı seçimi fener düğmesiyle karışıyordu.
- Büyük haritanın düğmeleri telefon çentiğinin altında kalıyordu.
- Bilgisayarda "telefonunda" yazan metinler düzeltildi.

## Bilinen ve açık kalan

- Kafa vuruşunu sunucu istemcinin bildirimine göre sayıyor. Hileye karşı tam korumalı değil.
- Sunucunun dikey hız denetimi gevşek.
- Sunucu, kilitli kıyafetin giyilip giyilmediğini denetlemiyor.
- Sunucu, bıçak vuruşunda arada duvar olup olmadığına bakmıyor.
- Hafif koşuya kalkarken ayak en çok 11,7 cm kayabiliyor.
- Zıpla düğmesi üç denemenin birinde algılanmadı, sonraki ikisinde geçti. Nedeni bulunamadı.
