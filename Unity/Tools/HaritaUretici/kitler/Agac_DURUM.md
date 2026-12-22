# Agac kiti durum (melez ağaç: gerçek gövde + alfa-testli taç kartları)
S=/tmp/claude-0/s/063057783081/scratchpad  T=/home/user/SonCephe/Tools/HaritaUretici
- Betik: T/ph_agac.py (iki aşama: hazirla = ağır, ağaç başına ayrı süreç; kit = hafif). Ayar: T/kitler/Agac.json. Önbellek: S/ph/src_Agac/<ad>/
- [1] hazirla aşaması YAZILDI ve PH_Agac_Kucuk için çalıştı (3.7 dk; yan_0/60/120 + tepe çizimleri, kabuk pişirme, govde.npz, meta.json).
  Yeniden: `S/venv/bin/python -I T/ph_agac.py -- hazirla T/kitler/Agac.json S/ph/src S/ph/src_Agac <ad>`
- [2] Kalan 5 ağaç sırayla arka planda hazırlanıyor (günlük: S/ph/agac_work/hazirla_<ad>.log, sıra: hazirla_sira.log). meta.json varsa o ağaç bitmiştir.
- SIRADAKİ: kit aşaması (atlas paketleme + mesh + GLB/FBX + manifest) -> `... ph_agac.py -- kit T/kitler/Agac.json S/ph/src_Agac S/ph/out/Agac`
- [3] kit aşaması YAZILDI (ph_agac.py içinde `kit`): ufuk-çizgisi atlas paketleme, kartlar ön+arka çift sarımlı geometri (three.js çift yüz
  normal çevirmesi yüzünden; malzeme tek yüzlü yazılıyor, Agac.json "cift_yuzlu": true ile değişir), kubbe/koni tepe kartları, `<ad>_L` uzak ağ (11 üçgen),
  GLB sonradan düzeltiliyor (MASK + kendi WebP'lerimiz). Denetim: `bash T/kitler/Agac_bak.sh <kit klasörü> <çıktı>` (uzak.jpg, yakin.jpg).
- [4] 6 ağacın hazirla'sı bitti/bitiyor. DİKKAT: jacaranda gövdesi çift kabuk (yinelenen yüz) -> düzeltildi; Jakaranda gövdesi yeniden:
  `... ph_agac.py -- hazirla T/kitler/Agac.json S/ph/src S/ph/src_Agac PH_Agac_Jakaranda govde` (yalnız gövde, saniyeler)
- SIRADAKİ: son kit `... ph_agac.py -- kit T/kitler/Agac.json S/ph/src_Agac S/ph/out/Agac`, kit_gor + Agac_bak ile bak, ayar (Agac.json), rapor.
- [5] BİTTİ (2026-12-22). 6 ağaç: PH_Agac_Jakaranda 11.0 m, PH_Agac_Kucuk 6.5, PH_Agac_Kiyi 5.8, PH_Agac_Koknar 13.4, PH_Agac_Kuru 5.4 (çıplak), PH_Agac_Yanik 9.0 (yanık).
  Çıktı: S/ph/out/Agac (web/Kit_Agac.glb 1.30 MB: 6 ağaç + 6 `<ad>_L` uzak ağ; unity/Proplar/*.fbx LOD0/1/2; unity/Textures; kit_Agac.json; onizleme/).
  Yeniden kur (10 sn): `S/venv/bin/python -I T/ph_agac.py -- kit T/kitler/Agac.json S/ph/src_Agac S/ph/out/Agac`
  sonra `node T/kit_gor.cjs S/web/site/lib S/ph/out/Agac/web/Kit_Agac.glb S/ph/out/Agac/onizleme/Kit_Agac.png 2400 760` ve `bash T/kitler/Agac_bak.sh S/ph/out/Agac <çıktı>`.
  Ayarlar Agac.json'da: yukseklik, yanik, alfa_kazanc, tepe (kubbe/koni), yogunluk, "cift_yuzlu" (varsayılan false = tek yüzlü malzeme + çift sarımlı kartlar).
  Yeni ağaç eklemek: Agac.json'a satır + `hazirla <ad>` (2-5 dk) + `kit`. Bilinen kusurlar: 4 m'de yapraklar öbek öbek (≈47-60 px/m), gölge ALAN kartlar koyulaşır.
