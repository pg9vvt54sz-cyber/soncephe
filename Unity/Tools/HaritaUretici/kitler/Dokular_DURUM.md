# Dokular (Poly Haven CC0 fotoğraf dokuları) - durum: TAMAM (2026-12-22)
- Üretim (≈100 sn): `S/venv/bin/python -I T/kitler/Dokular_uret.py T/kitler/Dokular.json S/ph/src_doku S/ph/out/Dokular [yalnız_ad ...]`
- Doğrulama: `S/venv/bin/python -I T/kitler/Dokular_dogrula.py S/ph/out/Dokular` (biçim, kenar dikişi, normal ortalaması, web toplamı)
- Çıktı: unity/ 25 set x 3 dosya (mevcut set adlarıyla birebir), web/ 15 renk + 5 normal = 855 KB, dokular.json, onizleme/web.jpg|unity.jpg|unity_isikli.jpg.
- Karşılığı olmayan setler (dokunulmadı): Yaprak, Cim_Detay, Cam, Is_Lekesi, Kagit, Lamba.
- Bilinen: Kaldirim normalinde sol/sağ kenar bir derz çizgisine denk geliyor (kaynakta da öyle; gözle dikiş yok). Kiremit normal ortalaması bilerek eğik.
- Ara bellek S/ph/out/.onbellek_Dokular her çalıştırmada yeniden oluşur (web jpg kalite ayarı için); iş bitince silinebilir.
- Sonraki olası iş: oyuna bağlama (game.js/evler.js canvas yerine TextureLoader; Unity'de dosyaları Art/Map/Textures üstüne kopyalama) - bu ajan YAPMADI.
