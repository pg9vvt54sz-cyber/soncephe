# Web oyunundan Unity'ye geçiş listesi

İncelenen web sürümü: **150.0-1** (`d289c1c`, dal `claude/oyun`). Unity dalının başlangıcı: 149.0-2 (`cf88e3b`).
Sürüm notlarından, sürüm geçmişinden ve bütün web ve sunucu kaynak dosyalarından çıkarıldı. `python3 Unity/Tools/Derleme/gecis_denetimi.py` listede geçmeyen dosya ve incelenmemiş yeni web sürümü olup olmadığını söyler (dosya bazında; bir dosyanın içindeki her ayrıntıyı denetlemez, o iş maddeye başlanınca kaynak okunarak yapılır).

**İşaretler**
- `[ ]` Unity'de yok.
- `[~]` Unity'de kodu ya da içeriği var (tam ya da kısmi; ayrıntı `ILERLEME.md`) ama Unity'de çalıştığı GÖRÜLMEDİ.
- `[x]` Unity'de çalıştığı görüldü. **Şu an hiçbir madde bu durumda değil.**

`A2`–`A7`: maddenin yapılacağı aşama. A2 Ambar dilimi, A3 ağ, A4 varlıklar, A5 haritalar, A6 arayüz, A7 yayın.
Değerlerin (hasar, hız, fiyat, puan) tek doğru kaynağı `sunucu/` ve adı yazılı web dosyasıdır; Unity'ye oradan alınır, tahmin edilmez.

---

## 1. 149.0-2 ile 150.0-1 arasındaki bütün fark

Arada tek sürüm var (150.0-1, 65 dosya). İçeriğin tamamı:

- [~] **Buz Perisi kıyafeti** (A4): kürk yakalı buz mavisi üst, bir yanı uzun kısa etek, ten gösteren ince yarım çorap, kürklü bot, kendi eldiveni. Bütün karakterlere oturur. Hak kimliği `y.kostum.buzperisi`.
  - Kaynak modeller: `web/img/rp/kiyafet_buzperisi.bin` ve `.webp`, karakter başına `kiyafet_buzperisi_<Ahu, Ali, Askim, Aysun, Can, Elif, Kumru>.bin`; üretici `Unity/Tools/RP1/kis.py`, `kis_doku.py`, `kis_giy.py`, `giy_ortak.py` (yalnız `claude/oyun` dalında).
- [~] **Etek kumaşı** (A4): bacak kemiklerine bağlı salınım; uyluk öne kalkınca kumaş üstüne iner, çömelince uyluğa oturur, koşuda katlanmaz.
- [~] **Kıyafetin kendi eldiveni** (A4): oyuncu eldiven seçmediyse kıyafetle gelir; seçtiyse oyuncununki görünür. Eldivenin avuç rengi artık eldivene göre değişir (Pembe Kız Eldiveni pembe, Buz Perisi buz mavisi).
- [~] **RP ücretsiz sırası** (A6): 20. seviye Buz Perisi (sıranın ana ödülü), 22. seviye AKM - Gül Kurusu, 82. seviye Pembe Takım premium sıradan ücretsiz sıraya geçti.
- [~] **RP premium sırası** (A6): 20. seviyede Pembe Tomurcuk arka planı; 22 ve 82'de 5 UC; 53 ve 59. seviyeler 10 UC yerine 5 UC. Toplam 600 UC aynı.
- [~] **RP saçı kalktı** (A4, A6): "Kelebek Prenses Saçı" ve envanterdeki Saçlar bölümü yok. Hakkı olan hesap Buz Perisi hakkını alır (`sunucu/rp.js`, `goc`). Unity'ye saç **aktarılmaz**; ağdaki `sac` yeri sıra bozulmasın diye boş durur.
- [~] **Sezon sürerken ödül tablosu değişirse** (A3): alınmış seviyenin bugünkü eşyası hesaba yazılır, UC ikinci kez verilmez. Bu iş sunucudadır, Unity yalnız sonucu gösterir.
- [~] **RP ekranı** (A6): "Sıradaki büyük ödül" kartı ücretsiz sırayı da gösterir ve doğru sıradaki ödülü açar.
- [~] **Taç** (A4): yalnız Pembe Kraliçe ile değil, bütün RP kıyafetleriyle birlikte takılabilir.
- [~] **1. şahıs kolu düzeltmesi** (A4): uzun üçgenli kol kumaşında ön kola değen her üçgen çizilir, kol yarım kalmaz.
- [~] **Eldiven düzeltmesi** (A4): kıyafetten sonra eldiven takılınca yüz eldiven desenine boyanmaz.

**Silah tutuşu:** 150.0-1'de silahı tutma pozlarına, el IK'sine ya da tutuş verisine (`tutus`, `kavrama`) dokunulmadı; düzeltmeler yalnız 1. şahıs kol kumaşı ve eldivendir. Oyunun güncel silah tutuşu ve 149'a kadarki kol düzeltmeleri 3. ve 4. bölümdedir, onlar da aktarılacaktır.

---

## 2. Karakterler ve kıyafetler

- [~] Karakterler (A2 Ali, A4 ötekiler): Çanakkale Askeri (Can, varsayılan ve botlar), Kobra (Elif), Ali, Esma (Askim), Ahu, Aysun, Kumru. Unity'de `Erkek` (Ali'nin eski kimliği) ve `Askim` modelleri var; web'deki güncel modellerle karşılaştırılacak, ötekiler yok.
- [~] Kişisel karakter hakkı (A3): Ali, Esma, Ahu, Aysun ve Kumru'yu yalnız sahibinin hesabı seçer, herkes görür.
- [~] Destansı kıyafetler (A4): Firavun X, Kuzgun X, Mavi/Sarı/Beyaz Mumya, Köpekbalığı Takımı, Pembe Kraliçe Seti, Buz Perisi.
- [~] Asker takımları (A4): üst, pantolon, bot, eldiven; renkler Standart, Orman, Çöl, Gece, Şehir, Kar, Lacivert, Bordo, Pembe (RP 82).
- [~] Sivil giysiler (A4): tişört, uzun kollu, şort, pantolon, etek (yalnız kadın karakterler), spor ayakkabı; 12 renk.
- [~] Kask (5 renk), gizleme ve tak/çıkar hareketi (A4).
- [~] Gaz maskesi, güneş gözlüğü, altın çerçeve gözlük (A4).
- [~] Çantalar (A4): taktik ve büyük (çöl, siyah), Firavun 1-3, RP oyuncak ayı 1-3, Ay Yıldız Çantası (mağaza); kapasite 150/250/300/350.
- [~] Taç, melek kanatları (açılıp kapanır), kemer ilk yardım çantası, kemer mermi kutusu (A4).
- [~] Paraşüt görünümleri (A4): Haki, Siyah, Kum, Lacivert, Kırmızı beyaz, Turuncu, Pembe Kelebek (RP).
- [~] Eldivenler (A4): 15 desen, Pembe Kız Eldiveni (RP 43), Buz Perisi eldiveni.
- [~] Harita kıyafetleri (A5): Çanakkale'de herkese 1915 üniforması, düşmana mavi-gri üniforma; Kum Kale ve Ambar'da takım kıyafeti; kamuflaj takımı (toprak, yeşil).
- [~] Savaş köpeği (A4): takip, araç, lobi, havlama.
- [~] İnce gövde oranı, maçta 2,00 m boy, araç ölçeği, isabetin görünen gövdeye göre hesabı (A2).

Kaynak: `karakterler` `ince` `boy59` `kemik` `kiyafet` `sivil61` `kostum50` `eldiven` `firavuncanta` `rpesya` `rpmodel` `uniforma55` `kamo52` `doktor55` `kopek51` `karlod` `parasut`

## 3. Hareket, animasyon ve kamera

- [~] Hareket motoru (A2): 360° analog yön, sekiz yönlü yürüme ve koşma, depar, kalkış ve duruş, yerinde dönüş, silahlı ve silahsız hız farkı, koşu eğimi, KOŞ düğmesi ve depar kilidi.
- [~] Çömelme, yatma, sürünme (A2): dört yön, duruş geçişleri, çömelik dönüş, alçak tavan altında kalkmama, zemine uyma.
- [~] Zıplama, düşme, iniş (A2).
- [~] Engelden atlama, pencereden geçme, kutuya ve duvara tırmanma (A2, A5). Silah eldeyken de çalışır.
- [~] Demir merdiven, siper merdiveni, karargâh merdiveninde düşmeme (A5).
- [~] Yüzme, dalma, su altı, nefes, suya giriş ve sığda kalkış (A5).
- [~] Serbest düşüş, süzülme, başaşağı dalış, frenleme, paraşütte oturuş (A5).
- [~] Üst gövde katmanı (A2): nişan, dürbüne eğilme, sağa ve sola eğilme, geri tepme, vurulma sarsıntısı, şarjör, silah değiştirme, bomba, kaldırma.
- [~] El ve ayak IK, elin, ayağın ve namlunun duvardan geçmemesi (A2).
- [~] Yönlü ölme, cesedin yamaca ve duvara uyması, kol, bacak ve başın fizikle düşmesi; Unity'de yalnız animasyon var (A2, A4).
- [~] Yerden alma (durarak, yürürken, koşarken, yatarken), yaralı emekleme ve geri gitme (A2, A4).
- [~] Silahı inceleme, 1. ve 3. şahısta aynı (A4).
- [~] Hareket çarkı (A4): Asker selamı, El salla, Zafer, Onayla, Dans, Tavuk dansı, Salsa, Perende, Firavun Selamı, Mumya, Kelebek Dansı (RP 60).
- [~] Yumruk (sağ, sol) (A4).
- [~] 3. şahıs kamerası: uzaklık, omuz değiştirme, çarpışma, basamakta yumuşaklık (A2).
- [~] 1. şahıs: kendi gövdesi ve kolları gerçek iskeletten çizilir, kol tam görünür (A2).
- [~] Göz butonu (serbest bakış) ve jiroskop: kamera ile karakter aynı açıda döner (A2, A6).
- [~] Vurulunca ve yakına bomba düşünce bulanıklaşma (A4).

Kaynak: `hareketMotoru` `hareket` `ali103` `cubuk104` `joystik100` `kamera105` `aliAnim` `aliKlip` `aliKatman` `aliSade` `aliUst` `aliEl` `aliAl` `aliYat` `aliYatKlip` `aliZip` `aliZipKlip` `aliTir` `aliTirKlip` `aliYuz` `aliHava` `havaSur` `aliOlum` `aliIncele` `aliIsk` `aliDans` `aliDansKlip` `anim51` `anim51klip` `anim62` `klip62` `kosuklip` `salin` `savas55` `savasklip55` `sosyalklip` `jest` `mumya87` `comel99` `yatis100` `eksik98` `dalis97` `tirman` `tirmanklip` `merdiven56` `merdiven95` `uzuv` `govde1` `gozbak` `jiroskop` `yumruk` `yumrukklip` `bulanik133`

## 4. Silahlar, dürbünler, tutuş ve bombalar

- [~] Silahlar (A2 bir silah, A4 ötekiler): M416, M16, AUG, M249, AKM, Groza, Kar98, M24, AWM, Uzi, UMP, R870, M1911, omuz füzesi (Fuzeatar). Unity'de AKM, M416, M16, R870 ve M1911 var ama değerleri ve AKM/M416/M16 modelleri 50.0-1 öncesinden; ötekiler yok.
- [~] Tutuş (A2, A4): her silahın her karakterin eline ayrı oturtulması, 15 parmak kemiği, 1. ve 3. şahısta sol ve sağ el. Unity'deki tutuş verisi yalnız eski silahlar ve karakterler içindir.
- [~] Tepme, saçılma, menzile göre hasar, kask ve yelek; kafa vuruşunda "tık" ve kırmızı işaret (A2).
- [~] Eklentiler (A4): susturucu, kompansatör, alev gizleyen, dikey ve açılı kabza, genişletilmiş ve hızlı şarjör, taktik dipçik.
- [~] Dürbünler (A4): refleks, 3x, 4x, 6x, 8x, yan nişangâh; her silahın ayrı dürbünü, optik görüntü, keskin nişancı dürbünü, takma ve geçiş.
- [~] Çift gözlü el dürbünü 4x/8x/16x ve uzaklık göstergesi (A4).
- [~] Aynı silahtan iki tane, ortak kalibre yedeği, otomatik ve elle alma kuralları (A4).
- [~] Namlu alevi, uçan mermi izi, isabet efektleri; boş kovan yok (A2).
- [~] Bıçaklar (A4): Komando, Karambit, Avcı, Kelebek, Pala; iki hafif savuruş, ağır saplama, inceleme. Unity'de tek bıçak modeli var.
- [~] El bombası ve sis (A4): elde hazırlama, atış çizgisi ve düşme işareti, vazgeçme.
- [~] Omuz füzesi: arama ve kilit çerçevesi, güdüm, duman izi, hedefe uyarı (A5).

Kaynak: `silahlar` `tutus` `kavrama` `aliSilah` `tepme56` `isabet` `ates` `kovan` `havuz` `durbun` `durbunray` `durbuncanta` `optik` `keskin81` `eldurbun` `ikiz` `otoal` `bicak` `bicaktut` `bicakvur` `bombaat` `sis` `fuzeatar52`

## 5. Desenler ve efektler

- [~] Ortak desenler (A4): 11 temel + 16 v27 deseni (Karbon Kırmızı … Altın Ejder, Dalgalı Çelik … Anka); silah, bıçak, eldiven ve sandıkta.
- [~] Silaha özel desenler (A4): `M416.1`-`6`, `AKM.1`-`6`, `M16`, `Groza`, `AUG`, `M249`, `Kar98`, `M24`, `Uzi`, `UMP`, `R870`, `M1911` (3'er), `AWM` (4), bıçak (6), el bombası (5), sis (5).
- [~] Vitrin desenleri (A4): M416 Buz Diyarı, M416 Maskara, AKM Buz Diyarı, M416 Kelebek Kraliçesi (RP 50); gerçek 3B parçalar, 3B öldürme sahneleri.
- [~] Öldürme, isabet ve atış efektleri (A4).
- [~] Ölüm sandığı (A4): 8 sandık deseni, 36 gövde, 25 hareket, üstünde asker heykeli; ortak pencere; RP pembe kelebekli sandık.
- [~] Öldürme bildirimi: desen zeminli kayan şerit (A6).

Kaynak: `desen` `desen2` `desen50` `desenek50` `desenizgara` `efekt` `efekt50` `efekt50veri` `glif50` `silahefekt` `vitrin50` `kutu50` `heykel` `kelebek` `sandik` `serit`

## 6. Eşya, çanta ve yağma

- [~] Çanta paneli, kapasite, sürükleyip takma ve atma, silahın eksik parçasını kendiliğinden takma (A4).
- [~] Sargı bezi (+15, en çok 80), ilk yardım (+60) (A4).
- [~] Enerji içeceği: enerji barı, yavaş iyileşme, hız desteği (A4).
- [~] Kask ve yelek 1-3. seviye, dayanıklılık, iyi kaskı otomatik takma (A4).
- [~] Yakındaki eşya kartları (A6) ve tohumlu yağma dağılımı: sunucuyla aynı liste çıkmalı (A3).
- [~] Yardım uçağı ve sandığı, kırmızı duman (A5).
- [~] Eşya modelleri: renkli kalibre kutuları, fişekler, sargı, çantalar (A4).

Kaynak: `canta` `esya3d` `enerji` `ganimet` `yerde` `iyisec` `drop` `malzeme52`

## 7. Araçlar

- [~] Binek (A4): Toros, Alevli, Buzlu, Ay Yıldız ve Galaksi Toros, Mavi Cabrio, Turuncu Roadster, Mavi Hatch, Kızıl GT, Pembe Kraliçe Cabrio (RP 75).
- [~] Taksi, Klasik Taksi, Lüks Taksi, UAZ (A4). Motosiklet, Şahin Yarış, Kafe Klasik, Dağ Krosu (A4).
- [~] Zırhlı araç, Çöl Tankı (dönen kule, top) (A4).
- [~] Siper Tankı ve Taramalı Siper Tankı (A5).
- [~] Askerî kamyon (kasasında 6 kişi), helikopter, küçük uçak (A5); [~] savaş uçağı: sınırsız bomba ve bomba kamerası (A5).
- [~] Sürüş (A4): dört teker ayrı basar, devrilmez, alçak taşın üstünden geçer; [~] turbo izi ve rüzgâr, otomatik gaz, korna, lastik patlatma, yakıt, çarpma hasarı, alevsiz gri enkaz.
- [~] Koltuklar, sarkıp ateş etme, araçta iyileşme, sürücü ve yolcu oturuşu (A4).
- [~] Araca özel kokpit, camlar, helikopter ve uçak kokpiti (A4).
- [~] Maçta görünüm değiştirme ve garaj (A4, A6).

Kaynak: `arac` `aracsec` `arabacam` `kokpit` `kokpit51` `turboiz` `takla145` `motorses` `top51` `hava51` `tank52` `tarama83` `arac56` `rparac` `garaj`

## 8. Haritalar

- [~] **Ambar** 4'e 4 (A2): kapalı harita, silahlar masalarda, AWM ortada, ölen 4 sn sonra doğar, 30 öldürme kazanır, 4 sn sonra can yenilenir.
- [~] **Kum Kale** 8'e 8 (A5): 8 el, 4. elden sonra yer değişimi, silah seçme penceresi, puan tablosu.
- [~] **Eğitim Alanı** (A5): 400 × 400 m, sunucusuz; poligon, hedefler ve puan, silah ve malzeme masaları, araç parkı, sürüş yolu, pist, siper evi.
- [~] **Çanakkale** 2 × 2 km, 52 oyuncu (A5):
  - siperler, yeraltı tünelleri, gözetleme kuleleri, dikenli tel ve demir engeller, bunların üstünden atlama;
  - yıkık kaleler, kışlalar, kerpiç burçlar, çukurlar, kayalıklar, at arabaları, bitki örtüsü, ayak izleri;
  - karargâh: kalkan, ele geçirme, ortaklık, duyuru, komutan uyarıları;
  - 30 havan, 20 obüs, hava saldırısı, siperden bomba, tanklar;
  - yerden başlama, ateşkes (1915'te 10 sn), bir kez yeniden doğma, revir ve doktor (1915'te yok), takım rolleri;
  - gökyüzü ve toz, telsiz, asker sesleri, türkü. "Allah Allah" sesi **eklenmez**.
- [~] **Karayel Adası** 4 × 4 km, 100 oyuncu (A5): 19 bölge, içine girilen 319 ev, liman, askerî üs, deniz, köprü, kırılan camlar.
- [~] **Çanakkale 1915, 4 × 4 km** (A5): web'in yeni haritası. Kod ve veri taşındı, sayısal sınamalar web ile aynı sonucu verir; **Unity'de açılıp görülmedi, telefonda ölçülmedi**. Web dosyaları değişince bütün veri tek komutla yeniden çıkar: `Unity/Tools/Aktarim/canakkale1915.sh` (sonunda elle taşınan gölgelendiricilerden hangisinin değiştiğini yazar).
  - Veri: 2 m ızgara (2001 × 2001), 1536'lık zemin haritası, 16 × 16 siper bölgesi (`harita_canakkale_b00`…`bff`), 5 tünel, yeni yapı takımı (`kit15`, kullanılmayan modeller pakete girmez), taş döşeli şehir sokakları ve kale meydanı (`kaldirim`, `kaldirim1`), yanık ağaçlar, 20 obüs, 30 havan, 78 iniş yeri.
  - Islak çamur (`zemin52.js` → `SCZemin.hlsl`, `SC_HaritaArazi`, `SC_HaritaSiper`): gerçek çamur dokusu, birikinti, gökyüzünün yansıması, kabartma; 100 m'den ötede ince kat okunmaz.
  - Islak taş döşemede su birikintisi, yosunlu kaya, soluk kiremit, yeşil yaprak ve ot (`cnk1915.js`, `zemin52.js` → `SC_Harita1915`, `SC_HaritaYaprak1915`, `SCZemin.hlsl`). Kullanıcının isteğiyle bütün bitkiler yeşildir; renk `yaprak.png`'den gelir. Kale burçlarından göğü tarayan ışıldaklar: `SC_HaritaDuman1915` (`_HUZME`), `Sahne1915`.
  - Fırtınalı alacakaranlık (`gok52.js` → `SC_HaritaGok`, `IsikHesap`), yerdeki taşlar (`cnk1915.js` otKare → `Ot1915`, `Sahne1915`), üç dakika kalan derin ayak izi (`ayakizi126.js` → `SC_HaritaToz`, `YakinAkisi`; telefonda en çok 420 iz), yeni bölge takvimi; son alan 15 bölgeden birinde biter (`sunucu/bolge.mjs` → `Bolge`).
  - Maç kuralları (sunucu yönetir, `yerde145.js`, `can55.js`): ilk 10 sn ateşkes; botlar da içinde herkesin iki canı var, ölen 6 sn sonra rastgele bir yerde silahsız doğar ve 10 sn korunur, ikinci ölüm kesindir; revir bu haritada yok (`KaleEkrani`, `MacSahnesi.Akis`). Botun ikinci sandığı ayrı numaralıdır (`sn` → `MacOlaylari`). "Düşman vuruldu!" bayıltmadan öldürünce de duyulur (`AskerSesleri`).
  - En çok 8 siper tankı (4 topçu, 4 makineli; makineli tank haki boyalı, `Tools/Aktarim/tank_haki.mjs`): yerleri sunucu bildirir, modelleri `Art/Web/Arac/SiperTanki*.glb`.
  - Suyla dolan büyük ayak izi, koşuda ara iz (`ayakizi126.js` çamur kipi → `SC_HaritaToz` _AYAK, `YakinAkisi`); siperde eğik yüzde birikinti ve parlama yok, tünel tavanında çim yok (`siperciz52.js` gDz → `SC_HaritaSiper`, `SCZemin.hlsl`). 1. şahıs kolu üniformayı zaten giyer (`KarakterGorunum`, aynı plan).
  - Merdiven, engel ve kamera düzeltmeleri (`hareketMotoru.js`, `merdiven56.js`, `kamera105.js`, `ali103.js`, `arazi.js`, `game.js` kamIt/katKes/katYer/basEg → `HareketMotoru`, `KameraMotoru`, `KameraCevresi`, `KameraKontrol`, `HareketIK`, `HaritaCarpismaKoprusu`): merdivenden düşülmez, ayak basamağa basar, kamera duvarın, döşemenin ve toprağın içine ya da arkasına geçmez, alçak tavanda baş eğilir. Bütün haritalarda geçerlidir. Sınamalar: `mantik/kamera_web.mjs` + `KameraWebTesti.cs` (web ile aynı girdi), `MerdivenKameraTesti.cs` (bütün merdivenler). Merdivenin yan duvarı ve boşluğu (`eksen` 8, `bas`) harita verisiyle gelir: `canakkale1915.sh` koşulmadan eksiktir. **Unity'de açılıp görülmedi.**
  - Binilen savaş gemileri (`gemi1915.js`, `parca15.js`, `sunucu/gemi1915.js` → `Gemiler`, `GemiHesap`, `GemiKopugu`, `Parca1915`, `SC_HaritaKopuk1915`, `GemiEkrani`): yüzerek ya da iskeleden binme, dokuz yer (dümen, iki kule, altı yolcu), makine kolu ve dümen, dolan ikiz top, su sütunu, yangın, batma ve bağlama yerinde yeniden doğma. Ağ kısmı gerçek geliştirme sunucusuyla sınandı; görüntüsü ve dokunma düzeni görülmedi.
  - Tünel ağzı roketatarları ve siper bombası sandıkları (`roket1915.js`, `sunucu/roket1915.js` → `Roketler`, `RoketHesap`, `AgirEller`): elle doldurma, nişan, sandıktan üçer bomba. Ağ kısmı sunucuyla sınandı, görülmedi.
  - Akıcılık (2.1.2027, `Harita/*Akisi`, `HaritaPaketi`, `AgPaketi`, `DurbunEkrani`, `SCZemin.hlsl`): seçim üç kareye bölündü; siper dizini ve sınırı iş parçacığında, tünel ağı karelere bölünerek yüklenir; açılan paketler maçta bellekte tutulmaz; ön ısıtma her malzemeyi kendi köşe düzeniyle çizer; zemin gürültüsü yalnız sonucu değiştirdiği yerde hesaplanır, Akıcı düzeylerde ek taş okuması yapılmaz (web AZ_AYRINTI). Çizim çağrısı ve üçgen sayımı: `Tools/Derleme/mantik/CizimSayimi.cs`. Telefonda ölçülmedi.
  - Ortak yakınlaştırmalı dürbün (`nisan15.js`, `havan56.js`, `obus56.js`, `optik.js` → `Nisan15`, `DurbunEkrani`, `AgirSilahlar`, `OptikMotoru`): havan, obüs, gemi topu ve roketatarda 1x/3x/6x/8x, omuz füzeatarında 3–6x; Blender havan modeli. Görülmedi.
  - Web'in `uKesD` deniz kesmesi (`zemin52.js`) Unity'de gerekmez: burada deniz tek düzlemdir, arazi onun altında kalır.
- [~] Ortak harita sistemleri (A5): açılan kapılar, kırılan camlar, yollar, ağaç, kaya ve çimen kademeleri, su yüzeyi, duman ve yangın.
- [~] Çarpışma verisinin sunucuyla aynı olması (A3): `web/harita/canakkale`, `web/harita/ada`, `sunucu/ambar.json.gz`, `sunucu/arena.json.gz`.

Kaynak: `haritalar` `ambar` `ambarplan` `arena` `arenaplan` `arenaui` `egitim` `egitimui` `buyuk` `arazi` `ada89` `adayapi89` `cam89` `camveri89` `evler` `kapi50` `kapicek50` `kapiveri50` `yol` `deniz` `doku` `kitveri` `kaya51` `enkaz51` `tunel51` `sehir` `bolgeler` `siper52` `siperag52` `siperciz52` `siperyol52` `siperbomba126` `cnk1915` `harabe126` `harabeciz126` `zemin52` `yesil56` `maki56` `gok52` `ayakizi126` `ates55` `ates145` `kale56` `kale56ui` `kaleciz56` `havan56` `havanmodel56` `obus56` `obusmodel56` `kurulu56` `hucum52` `can55` `telsiz56` `haykir126`

## 9. Maç akışı ve ağ

- [~] Mevcut sunucuya giriş ve maç protokolü (A3). Önce ayrı test sunucusunda; canlı sunucuya bağlanılmaz.
  - Ayrı geliştirme sunucusu hazır: `node sunucu/gelistirme.js` (kendi veri klasörü, RP sezonu açık). Canlı kurulumun içinde ve canlı veriyle açılmaz.
- [~] Hesap: kayıt, giriş, oturum, kurtarma kodu (A3).
- [~] Eşleşme (A3): tekli, ikili, 4'lü; 1. ve 3. şahıs ayrı; otomatik takım; süren maça katılma; maça ve takıma geri dönme.
- [~] Bekleme alanı, uçak (5 desen, rota çizgisi, rütbe kartı, ATLA), takip et ve devret (A5).
- [~] Daralan güvenli bölge, kırmızı bölge (A5).
- [~] Bayılma, kaldırma, yardım isteme, duruma göre eleme (A3).
- [~] Botlar (A3): çevrim içinde sunucudakiler; siper, tünel, kat ve engel yolları sunucudadır.
- [~] İzleme (A6): önce takım, sonra bizi bitiren takım; arkadaşın maçını izleme; beni izleyenler.
- [~] Zafer töreni, maç sonu sayfası (A6).
- [~] Karşı oyuncuların akıcı oynatılması, kesintide yeniden bağlanma (A3).
- [~] Sesli konuşma: kendi LiveKit sunucusu, takım ve maç odaları (A6).

Kaynak: `game` `config` `kapi` `net-vps` `ws-isci` `ara` `mac` `takim` `takip` `giris` `ucakui` `rota` `bolge` `bolgeciz` `kirmizi` `izle121` `zafer55` `sonuc57` `sohbet` `ses` `sesag` `izin`

## 10. Arayüz

- [~] Dokunmatik düğmeler, çoklu dokunma, HUD düzenleyici, 5 parmak (A2 temel, A6 tamamı).
- [~] Pusula, yuvarlak mini harita, ses yönleri, işaretler; [~] sağ yarıda büyük harita (A6).
- [~] Takım kartları (4 renk), "Düşman" işareti ve metre yazısı (A6).
- [~] Maç içi mesaj, lobi yazışması (Global, özel), engelleme (A6).
- [~] Lobi: karakter, takım, harita kartı, BAŞLAT; [~] isim kutuları, HAZIR OL, Fatih girişi, sürüklenen indirme düğmesi (A6).
- [~] Harita sayfası, özel oda (numara, şifre, yer seçme, devretme) (A6).
- [~] Arkadaşlar, En Son, davet, bildirim; Klan: kurma, istek, yetki, sohbet, sıralama, seviye (A6).
- [~] Profil garajı: üç araç, dört silah, karakter; beğeni ve hediye, maç geçmişi, istatistik, bayrak seçimi (A6).
- [~] Rütbe (A6): Bronz'dan Fatih'e, sezon, sıralama, çerçeveler, 3B rozet, rütbe yükselme sahnesi.
- [~] **RP sistemi** (A3 bağlantı, A6 ekran), Sezon 01 "Pembe Kraliçe": 100 seviye, RP'yi açma 660 UC, günlük, haftalık ve sezon görevleri, kalan süre, geçmiş sezonlar, 3B önizleme, kutlama. Sezon rütbe sezonuyla aynı gün 03.00'te biter. İleti biçimi: `RP_SUNUCU.md`.
- [~] **UC ile seviye atlama** (A3, A6), yeni; web'de **yok**, yalnız Unity'de olacak: seviye başına 50 UC, 1, 5, 10 ya da istenen sayıda, haftaları beklemeden 100'e kadar.
  - Sunucu: hazır ve test edildi, yalnız `unity-migration` dalında (`sunucu/rp.js`, `seviyeSatin`). Canlı sunucuda yok.
  - Unity'de yapılacak: RP ekranında "Seviye al" düğmesi; adet seçimi (1, 5, 10, 100'e kadar), toplam fiyat, bakiye ve açılacak ödüllerin görüldüğü onay penceresi; UC yetmezse UC sayfasına geçiş; seviye atlama kutlaması. RP'yi açmamış oyuncuya yalnız ücretsiz ödüllerin açılacağı yazılır.
- [~] **RP ödül sistemi** (A3, A4, A6): 100 premium ve ücretsiz ödül sırası, tek tek ve "tümünü al", kilit, alındı ve alınabilir durumları, sıradaki büyük ödül, RP'yi sonradan açınca geçmiş seviyelerin ödülleri, sezon sonunda kendiliğinden teslim, toplam 600 UC. 9 avatar, 6 arka plan, 5 ünvan, 12 emoji, 3 çerçeve ve ana ödüller. Ödül tablosu yalnız `sunucu/rp_veri.js`; Unity'ye elle yazılmaz, sunucudan gelir.
- [~] Mağaza (60 / 500 UC sandık: kırmızı Buz Diyarı ve Maskara, 4 yeni kıyafet, kamuflaj tişört/şort/etek; 30.12.2026, `Unity/Belgeler/MAGAZA.md`), UC bakiyesi, 6 UC paketi ve yönetici onayı, etkinlik kartı (A6). Etkinlik kartı Kızıl GT yarış yolunu açar (30.12.2026; `Unity/Belgeler/ETKINLIK.md`). Mağaza sürümünde ödeme kuralları ayrıca incelenecek.
- [~] Envanter: karakter, bölümler, arama, sıralama, desen ızgaraları (A6).
- [~] Ayarlar (A6): Genel, grafik (Akıcı, Dengeli, HD, HDR, Ultra HD), FPS 30-120, renk stili, ses grupları ve kutuları, hassasiyet, jiroskop, atış, eğilme ve dürbün modları, titreşim; düzen ve hassasiyet paylaşım kodları.
- [~] Bildirme, yönetim, yetkili görünümü (A6).
- [ ] Klavye ve fare, pencere ayarları (A7, yalnız bilgisayar sürümü yapılırsa).

Kaynak: `dokun` `dokunma` `tuslar` `pencere` `gosterge` `pusula` `harita` `dusman` `oyunyaz` `sosyal` `bildir` `yonetim` `haritasayfa` `odaui` `ajans` `lobiad` `surukle` `fatihgir` `bayrak` `profil50` `profilsalon` `kademe` `rutbe` `rozet3b` `rpui` `rpsahne` `rpsus` `sans` `uc` `sayfalar` `genel118` `kod118` `duzey` `kaydir`

## 11. Ses

- [~] Ses motoru (A2 temel, A4): gruplar, 3B konum, uzaklık gecikmesi, duvar boğukluğu, bina yankısı, eşzamanlı ses sınırı.
- [~] Gerçek kayıtlar (A4): her silahın kendi atışı (2-3 çeşit), uzak atış, şarjör ve sürgü, 8 zeminde ayak sesi, su, kapı, cam, devir devir motor sesleri. Unity'deki 40 ses eskidir.
- [~] Türkçe sesler (A5): telsiz, asker sözleri, "Düşman vuruldu", "İlk yardım", uçakta "Kazamız mübarek olsun"; lobi müziği, Çanakkale türküsü.
- [~] Her sesin lisansı `web/s/SES_LISANS.md` ve `SES_LISANS_EK.md` ile birlikte taşınır (A4).

Kaynak: `sesler`

## 12. Unity'nin kendi karşılığı olan web altyapısı

Bunlar birebir yazılmaz; aynı sonuç Unity sistemleriyle sağlanır ve telefonda ölçülür (A2'den itibaren).

- [~] Uyarlamalı çözünürlük, ısınma ve bellek yönetimi, LOD, gölge sıklığı, nesne havuzu: Unity'de `Performance/` klasöründe kod var, telefonda denenmedi.
- [~] Paketlerin telefona inmesi (haritalar, karakterler, araçlar), sürüm bildirimi, akıcılık ölçümünün sunucuya gönderilmesi (A7).

Kaynak: `kalite` `akici98` `akis` `bellek` `golge` `hafif50` `isik` `ikili` `gece` `fpstest51` `olcum` `depo` `paketler` `yukle` `dokual56` `boyut` `surum` `sw` `kenar` `yatay`

## 13. Sunucu

Sunucu Node.js olarak kalır, Unity'ye yazılmaz. Unity istemcisi onun kurallarına uyar. Aşağıdakilerin hepsi korunur:

- Çalışma ve bakım: `server` `kok` `ac` `bekci` `tani` `devir` `yonetici` `isci` `uzak` `izle` `yedek` `caddy_ayar` `sikistir` `paket_uret` `olcum`; geliştirme sunucusu (yalnız bu dalda): `gelistirme`
- Maç: `mac` `denetim` `bot` `botkat51` `siperyol52` `harita` `buyukharita` `ganimet` `malzeme52` `kapi50` `cam89` `ucak` `yerde145` `kirmizi` `hucum52` `siperbomba126` `hava51` `arac56` `kurulu56` `havan56` `obus56` `fuzeatar52` `kale56` `can55` `kar55` `arena` `ambarmac` `sonuc57` `izle63` `izleyen121`
- Hesap ve sosyal: `hesap` `yetki` `yonet` `bildir` `sosyal` `salon` `ajans` `oda` `sesoda` `ulke`
- İlerleme: `kademe` `rank` `rp` `rp_veri` `rpolc` `sans` `uc`

## 14. Canlı oyunda artık olmayanlar

Web'den kaldırıldı; kullanıcı istemedikçe Unity'ye **yeniden eklenmez**: KSR-29, M60, VZ61 (yerlerine M24, M249, Uzi), holografik ve 2x dürbün, Mavi Hiper ve görünümleri, Kutup Tankı, Kızıl Tank ve Spor Taksi (modelleri duruyor, seçilemiyor), Mert ve Terörist, Yeşil Vadi, gece modu ve fener, HIZ çubuğu, RP saçı, düşmanı duvar arkasından gösterme, araçların takla atması, Çanakkale'de topçu gemileri ve deniz.

Unity projesinde olup canlı oyunda olmayanlar: eski Yıkık Şehir, gece-gündüz, yağmur ve fırtına, füze botları. Kodları silinmez; oyuna alınıp alınmayacağına kullanıcı karar verir.

Terörist ve Zombi karakterleri kullanıcının isteğiyle 29.12.2026'da Unity projesinden de tamamen kaldırıldı, yeniden eklenmez. Düşman botlar `Bot_Dusman` prefabıdır ve şimdilik oyuncuyla aynı Erkek modelini kullanır; web'deki farklı düşman üniforması Unity'ye henüz aktarılmadı.
