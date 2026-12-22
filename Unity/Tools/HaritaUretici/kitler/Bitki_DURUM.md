# Bitki kiti - durum
- 2026-12-22: önceki kart kaynakları (S/ph/src_Bitki/kart_*) BOZUK çıktı: Bitki_kart.py'de kamera yönü hatası (to_track_quat('-Z','Z')) 0 derece dışındaki
  görünümleri yan yatırıyordu; shrub_04 tek mesh değil, yan yana dizili dallar. Betik düzeltilip yeniden yazılıyor (2 görünüm, 90 derece, çoklu kart düzeni).
- Plan: 3 çim + 4 çalı + ısırgan + çiçekli ot (kart), 2 eğrelti (gerçek geometri, <=700), 1 tel çit paneli (Bitki_cit.py, kendi geometrisi).
- Bitki_kart.py yeniden yazıldı (kamera düzeltildi, yarı yayıcı malzeme, çift kat + yukarı normal, 16 üçgen/kart); Bitki_cit.py (tel çit), Bitki.json, Bitki_son.py yazıldı.
- Yeniden üretim (sırayla):
  `S/venv/bin/python -I T/kitler/Bitki_kart.py -- T/kitler/Bitki_kart.json S/ph/src S/ph/src_Bitki`   (9 kart, ~4 dk)
  `S/venv/bin/python -I T/kitler/Bitki_cit.py S/ph/src/modular_chainlink_fence S/ph/src_Bitki` ; `ln -sfn S/ph/src/fern_02 S/ph/src_Bitki/fern_02`
  `S/venv/bin/python -I T/ph_kit.py -- T/kitler/Bitki.json S/ph/src_Bitki S/ph/out/Bitki` ; `python3 -I T/kitler/Bitki_son.py S/ph/out/Bitki S/ph/src_Bitki S/ph/models.json`
- BİTTİ (2026-12-22): S/ph/out/Bitki üretildi (12 model, web GLB 1.10 MB, 1649 üçgen, tek malzeme, MASK 0.5, çift taraflı). kit_gor.cjs + Sokak_yakin.cjs ile bakıldı, FBX'ler Blender'da açılıp sayıldı.
- DİKKAT: Bitki.json'da PH_Egrelti_2 ilk sırada kalmalı (ph_kit.py ilk modelde decimate olmazsa o modelin FBX'ini boş yazıyor).
- Eski bozuk kartlar: S/ph/src_Bitki_eski (silinebilir). Denemeler: S/ph/out_test/BitkiT, S/ph/bitki_work.
- Bilinen kusur: PH_Funda_1 yakından kart düzlemlerini belli ediyor; tel örgü ~15-20 m'den sonra mip'lerde incelip kaybolur (direk/ray kalır).
