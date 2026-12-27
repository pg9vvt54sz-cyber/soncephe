# Ali'nin hareketleri nasıl üretildi (106, 107, 108, 109)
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
