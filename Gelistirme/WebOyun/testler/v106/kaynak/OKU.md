# Ali'nin hareketleri nasıl üretildi (106)
Ham kayıtlar depoda değildir; şu adreslerden iner ve bu klasöre açılır:
- `accad/` : ACCAD Open Motion Project, The Ohio State University (Male1, Male2, sprint BVH) · CC-BY 3.0
- `sr/` ve öteki 100STYLE BVH dosyaları : The 100STYLE Dataset, zenodo.org/records/8127870 · CC-BY 4.0

Sıra: `python3 sec.py` (çevrimler) → `python3 gecis.py` (bekleme, kalkış, duruş, dönüş) → `python3 dosya.py ../../../aliKlip.js` → `python3 ../../v80/esitle80.py aliKlip.js`.
Gövde aktarımı `aktar.py`, ayak basışı ve döngü `paket.py`. Denetim: `../hareket106.cjs` (39 hareket), `../oyun106.cjs` (oyun içi görüntü ve maliyet).
Koşarak geri-sol ve geri-sağ için ayrı kayıt yoktur: oyunda geri koşu + yan koşu birleşir.
