# Ali'nin hareketleri nasıl üretildi (106–112)
Ham kayıtlar depoda değildir; şu adreslerden iner ve bu klasöre açılır:
- `accad/` : ACCAD Open Motion Project, The Ohio State University (Male1, Male2, Female1, sprint BVH) · CC-BY 3.0
- `emm/` : Environment-aware Motion Matching veri kümesi, Ponton, Andrews, Andújar ve Pelechano, zenodo.org/records/17220516 · CC-BY 4.0
- `sr/`, `100style/` ve öteki 100STYLE BVH dosyaları : The 100STYLE Dataset, zenodo.org/records/8127870 · CC-BY 4.0
- `mmvr/` : “Combining Motion Matching and Orientation Prediction to Animate Avatars for Consumer-Grade VR Devices” veri kümesi (MMVR), Ponton, Yun, Andújar ve Pelechano, zenodo.org/records/7048601 · CC-BY 4.0

Sıra: `python3 sec.py` (çevrimler) → `python3 gecis.py` (bekleme, kalkış, duruş, dönüş) → `python3 comel.py` (108: çömelme) → `python3 dosya.py ../../../aliKlip.js` → `python3 ../../v80/esitle80.py aliKlip.js`.
Gövde aktarımı `aktar.py`, ayak basışı ve döngü `paket.py`. Denetim: `../hareket106.cjs` (39 hareket), `../oyun106.cjs` (oyun içi görüntü ve maliyet).
Kalite ölçüsü: `python3 kal.py` (hız, adım/dk, adım boyu, zıplama, gövde/kalça/kol salınımı). Aday arama: `python3 tara.py 0.7 emm/dosya.bvh` (yönü sabit parçalar).
Sekiz koşu yönünün hepsi gerçek kayıttır. Sağ ve sol aynı kaydın aynasıdır (yan → yan, çapraz → çapraz); ileri koşu hiçbir yöne çevrilmez.
`bicim`: gövde, kalça ve kol salınımının aşırısı kısılır. `simetri`: ileri, geri ve deparda iki adım aynı kalitededir.

## Çömelme (108, `comel.py`)
- Bekleme, nefes, sağa ve sola dönüş, gövde duruşu: MMVR `locomotion_squat_vr_high` (gerçek derin çömelme). 45/90/135° dönüş aynı kayıttan; 180° oyunda 135 klibiyle yapılır.
- İleri, sağ, sol: 100STYLE Crouched_FR / Crouched_SR; geri: ACCAD Male1_B6; çaprazlar: Environment-aware Motion Matching (karşı yan aynadır). Bu adımların kalçası kayıtta yüksektir, çömelme yüksekliğine IK ile indirildi.
- Çömelme ve kalkma: ACCAD Male1_A7; kalkış: Male1_C27; duruş: Male1_C26 (ikisi de yalnız ileri kayıttır; öteki yönlerde geçiş motoru çalışır).
Denetim: `../../v108/comel108.cjs` (hareketler), `oyun108.cjs` (oyun içi), `mac108.cjs` (iki oyuncu), `ayni108.cjs` (ayaktaki hareket değişmedi).

## Yatma ve sürünme (109, `yatham.py`, `yat.py`, `yat2.py`, `yat3.py`, `dosya_yat.py`)
Sıra (yat*.py `jax[cpu]` ister): `yat2.py` (sürünme, dönüş) → `yat3.py` (duruş geçişleri, bekleme) → `dosya_yat.py ../../../aliYatKlip.js` → esitle80.py. Kaynağın hepsi ACCAD, CC-BY 3.0.
- Gerçek kayıt: ileri `Male2_A11_Crawl`, hızlı ileri `Male1_A11_CrawlForward`, geri `Male1_A12_CrawlBackward`, hızlı geri `Male2_A12_CrawlBackwards`, bekleme ve nefes `Male1_A9_LieDown` (nefes 1,6 kat belirgin), çömelikten yatma `Male2_A8_CrouchToLie`, kalkış `Male2_A10_LieToCrouch`.
- Birleştirme: ayaktan yatma ve ayağa kalkma, yukarıdaki kayıtların ayakta duruşla birleşimidir.
- **Üretilmiş (kaydı yoktur):** sağ, sol ve dört çapraz sürünme (normal ve hızlı), yerde sağa ve sola dönüş. Zamanlama ve gövde gerçek sürünmeden gelir; dirsek ve diz basışları gidiş yönüne göre yeniden çözülür. Gövde o yöne döndürülmez. Sol, sağın aynasıdır.
- Çözücü gövde yüzeyini yere batırmaz, basan dirseği ve dizi kaydırmaz.
Denetim: `../../v109/yat109.cjs` (28 davranış), `oyun109.cjs` (oyun içi), `mac109.cjs` (iki oyuncu).

## Zıplama, düşme ve iniş (110, `zip.py`)
`python3 zip.py ../../../aliZipKlip.js` → esitle80.py. Her kayıt üçe bölünür: kalkış (`_K`, en derin çöküş → ayak kesilir), uçuş (`_U`), iniş (`In_`). Yükseklik ve yol klipte yoktur, oyunun fiziğinden gelir. Oynatan: `aliZip.js`.
- Gerçek kayıt, Environment-aware Motion Matching (CC-BY 4.0): dururken `jumps` 4,78 sn, ileri `jump_extra` 9,20 sn, yürürken `jumps` 24,73 sn, koşarken `jumps` 52,65 sn, deparda `jumps` 65,93 sn; bu kayıtların kendi inişleri normal, yürüme, koşu ve depar inişidir.
- Gerçek kayıt, 100STYLE TwoFootJump (CC-BY 4.0): hafif iniş `SW` 54,92 sn.
- Karışım: yana (`SR` 14,82 sn) ve geri (`BW` 18,13 sn) kayıtları alçak sekmelerdir; %35–45 oranında dururken zıplama duruşuyla karıştırıldı. Sol, sağın aynasıdır. Dört çapraz, oyunda ileri/geri ile yan kaydın karışımıdır. Sert iniş `jump_extra` 23,30 sn inişidir, çöküşü 1,45 kat derinleştirildi.
- **Üretilmiş (kaydı yoktur):** düşme döngüsü (`Dusme`). Kayıttaki alçalma duruşundan, kollar ve bacaklar ağır ağır hareket ettirilerek yapıldı.
- Bilek ve parmak ucundaki kayıt titremesi yumuşatıldı. ACCAD'deki koşu-zıplama kayıtları denendi; iskeleti farklı olan ya da daha düşük kalan parçalar kullanılmadı.
Denetim: `../../v110/zip110.cjs` (25 davranış ve zorlamalar), `oyun110.cjs` (oyun içi, dokunuşla), `mac110.cjs` (iki oyuncu).

## Engelden geçme, pencere, tırmanma (111, `tir.py`)
`python3 tir.py ../../.. ../../../aliTirKlip.js` → esitle80.py. Üç kayıt, yalnız kemik dönüşleri; yolu ve temasları `aliTir.js` engelin ölçüsünden çözer (ölçüyü `tirman.js` verir).
- Gerçek kayıt, Environment-aware Motion Matching (CC-BY 4.0): `Kos` `jumps` 77,45 sn (koşarak yüksek engel aşma), `Dur` `jumps` 13,35 sn (dururken, kollar yukarı, bacaklar toplanır).
- Gerçek kayıt, CMU (ticari kullanım serbest): `Kenar` (kenara el basıp diz üstünden doğrulma); oyunda 51'den beri vardı.
- **Üretilmiş (kaydı yoktur):** asılı durma ve kendini çekme, ayakların duvara basması, tek elle destek, pencerede eğilme, alçak çıkışta adım. Kalça yolu ile iki kemikli IK'dan çıkar.
Denetim: `../../v111/tir111.cjs` a–e (25 davranış ve zorlamalar; `DOK=1 IZ='High Climb'` kare kare döker, son değişken resim klasörüdür), `oyun111.cjs` a–e (oyun içi, dokunuşla; Çanakkale kayaları), `mac111.cjs` (iki oyuncu).

## Silahlı hareket (112, `aliSilah.js`)
Yeni klip yoktur. Bacaklar 106–111'in kliplerinden gelir; silah ve üst gövde her karede klibin üstüne kurulur.
- Gerçek kayıttan ölçülen duruş: Environment-aware Motion Matching `weapon` (CC-BY 4.0, iki elle silah taşıyan oyuncu). Silahın alçak hazır, nişan ve çömelme açıları, köprücük ve dirsek yönü bu kayıttan okunur. Kaydın bacakları kullanılmadı.
- **Üretilmiş (kaydı yoktur):** silahlı sekiz yönün üst gövdesi, silahlı sürünme, tabancayla depar, sırta alma ve sırttan çekme yayı. İki kemikli IK, omuz çukuru ve silahın kendi tutma noktaları (`EL`) ile çözülür.
- Tutuş profilleri `TUTUS`: taarruz, keskin, smg, pompali, agir, fuze, hafif, tabanca.
- 11. aşama için hazır alanlar (`rig.anim.S`): `egim` (bakış eğimi), `sag`/`sol` (el ağırlıkları), `hata` (IK hatası), `nis` (nişan ağırlığı).
- Silahlıyken ve depar yokken gövde bakış yönünde kalır (`ali103.js`, `silahli`); hız her yönde aynıdır. Geri ve yan koşu kaydında kalçanın ileri geri savrulması azaltıldı (`aliAnim.js`, geri ×0,5 ve 3 cm alçak, yan ×0,6); ayak basışları aynıdır.
- Sürünürken silahı taşıyan sağ dirsek yere basıp çekmez, gövdeyle ilerler; iki diz ve sol dirsek basar.
- Ticari kullanıma açık, eksiksiz ve ücretsiz bir silahlı kayıt takımı bulunamadı. Bandai Namco veri kümesi ticari değildir, kullanılmadı.
Denetim: `../../v112/sil112.cjs` a–g [silah], `silah112.cjs` 0–3 (14 silah), `oyun112.cjs` a–c (oyun içi, dokunuşla), `mac112.cjs` (iki oyuncu).

## 115.0-1 – Aşama 12, 13, 14
- **Ölüm (aliOlum.js):** projede zaten bulunan CMU kayıtları (`anim51klip.js`: Olum_Arka, Olum_Diz, Olum_Sag, Olum_Sol). Kaynak: Carnegie Mellon University Graphics Lab Motion Capture Database (mocap.cs.cmu.edu), ticari kullanım serbest. Yerdeyken vurulma kayıt değildir, hesaplanır.
- **Nişan eğimi, eğilme, geri tepme, vurulma tepkisi (aliUst.js), şarjör ve silah değiştirme (aliSilah.js), bomba ve kaldırma (aliEl.js):** kayıt kullanılmadı; anahtar duruşlar ve el IK ile hesaplanır.
- **Yaralı:** 109'un yatma ve sürünme kayıtları (kaynağı yukarıda).
- Yeni dosya, hesap ya da ücretli içerik indirilmedi.

## Kelebek Dansı (RP60) – `dans.py` → `aliDansKlip.js`
- Kaynak: CMU Graphics Lab Motion Capture Database, kayıt **94_13** (sağa sola adım, kol yukarı) ve **05_02** (dönüş, bir ayak geride duruş). Kayıtlar ücretsizdir ve oyunda kullanılabilir; ham dosyalar depoya konmaz.
- Çalıştırma: `python3 dans.py CMU_KLASORU ../../../aliDansKlip.js [önizleme.jpg]` (klasörde `94_13.bvh` ve `05_02.bvh`); çıktı elle değiştirilmez.
- Kayıtta olmayan tek bölüm: iki elle kalp. Kollar göğsün önündeki hedefe iki kemikli çözümle, parmaklar `aliDans.js` içindeki PAY oranıyla getirilir.
- Basan ayak yerde kilitlidir (ölçüm: en çok 0,23 cm kayma). Oynatıcı `aliDans.js`; sınama `testler/rp1/mac_dans.cjs`.
