# Esya kiti - durum
- Kaynaklar: S/ph/src_Esya (24 hazır model; Esya_hazirla.py old_military_crate ve flood_lights düğümlerini ayıklar, kalanı sembolik bağ).
- 24 modelin hepsi denendi (S/ph/out_test/EsyaT*, yakın plan: S/ph/esya_work/yakin*.png). Seçilen 16: T/kitler/Esya.json.
- Yeniden üretim: `S/venv/bin/python -I T/ph_kit.py -- T/kitler/Esya.json S/ph/src_Esya S/ph/out/Esya` sonra `python3 -I T/kitler/Esya_son.py S/ph/out/Esya/kit_Esya.json S/ph/models.json`
- BİTTİ (2026-12-22): S/ph/out/Esya üretildi (16 model, web GLB 1.53 MB, 8017 üçgen, tek malzeme), kit_gor.cjs + Sokak_yakin.cjs ile bakıldı.
- Elenenler: propane_tank / old_military_compressor / plastic_crate_01 / hand_truck / portable_searchlight (ince sac-boru geometri collapse ile parçalanıyor),
  barrel_stove (delikleri opacity dokusu istiyor, kit opak), metal_jerrycan (yeşiliyle aynı tür), cardboard_box_01 (iyi; 16 sınırı yüzünden dışarıda, eklenebilir).
- Bidon: yalnız gövde düğümü (kapak mekanizması collapse'ta parçalanıyor).
