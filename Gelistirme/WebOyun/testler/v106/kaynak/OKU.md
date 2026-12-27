# Ali'nin hareketleri nasıl üretildi (106, 107)
Ham kayıtlar depoda değildir; şu adreslerden iner ve bu klasöre açılır:
- `accad/` : ACCAD Open Motion Project, The Ohio State University (Male1, Male2, Female1, sprint BVH) · CC-BY 3.0
- `emm/` : Environment-aware Motion Matching veri kümesi, Ponton, Andrews, Andújar ve Pelechano, zenodo.org/records/17220516 · CC-BY 4.0
- `sr/` ve öteki 100STYLE BVH dosyaları : The 100STYLE Dataset, zenodo.org/records/8127870 · CC-BY 4.0

Sıra: `python3 sec.py` (çevrimler) → `python3 gecis.py` (bekleme, kalkış, duruş, dönüş) → `python3 dosya.py ../../../aliKlip.js` → `python3 ../../v80/esitle80.py aliKlip.js`.
Gövde aktarımı `aktar.py`, ayak basışı ve döngü `paket.py`. Denetim: `../hareket106.cjs` (39 hareket), `../oyun106.cjs` (oyun içi görüntü ve maliyet).
Kalite ölçüsü: `python3 kal.py` (hız, adım/dk, adım boyu, zıplama, gövde/kalça/kol salınımı). Aday arama: `python3 tara.py 0.7 emm/dosya.bvh` (yönü sabit parçalar).
Sekiz koşu yönünün hepsi gerçek kayıttır. Sağ ve sol aynı kaydın aynasıdır (yan → yan, çapraz → çapraz); ileri koşu hiçbir yöne çevrilmez.
`bicim`: gövde, kalça ve kol salınımının aşırısı kısılır. `simetri`: ileri, geri ve deparda iki adım aynı kalitededir.
