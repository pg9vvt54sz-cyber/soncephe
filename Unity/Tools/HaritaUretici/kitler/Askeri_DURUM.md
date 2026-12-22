# Askeri kiti (OpenGameArt CC0) - DURUM
- BITTI (7 model): Konteyner_20ft, Hesco_Kum, Hesco_Tas, T_Duvar, Beton_Kup, Tetrapod, Beton_Cit_PO2. Cikti: S/ph/out/Askeri (web GLB 0.89 MB, 1882 ucgen, atlas 12/16 karo).
- Kaynaklar (sayfalar tek tek kontrol edildi, hepsi CC0): hesco-box + concrete-barriers (Yughues/Nobiax), container-0 (rubberduck),
  post-soviet-fence-po-2-and-grate (Mixazzz). Arsivler S/oga/{hesco,container,po2_fence,concrete_barriers}/x altinda acik (7z icin S/oga/venv7z).
- Yeniden uretim:
    S/venv/bin/python -I T/kitler/Askeri_hazirla.py -- S/oga S/ph/src_Askeri [slug ...]
    S/venv/bin/python -I T/ph_kit.py -- T/kitler/Askeri.json S/ph/src_Askeri S/ph/out/Askeri
    python3 -I T/kitler/OGA_kayit.py S/ph/out/Askeri/kit_Askeri.json T/kitler/Askeri_kaynak.json
- Notlar: konteyner dokusundaki sablon yazilar (gercek kurum adi) silindi; konteyner eksen bazinda 6.06x2.44x2.59 m'ye olceklendi.
  Cit paneli kaynak oraniyla 2.4x2.5 m (ayaklarla 3.07 m); dokusu 512 px bulanik foto, elmas kabartma yok. Jersey bariyer (Sokak kitinde var) ve silindir alinmadi.
