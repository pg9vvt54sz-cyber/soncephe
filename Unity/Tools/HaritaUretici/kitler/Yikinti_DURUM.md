# Yikinti kiti - durum (S = /tmp/claude-0/s/063057783081/scratchpad, T = /home/user/SonCephe/Tools/HaritaUretici)
- Kaynak: OGA "Destroyed City Assets" (Fleurman, CC0, https://opengameart.org/content/destroyed-city-assets); lisans sayfadan dogrulandi.
  FBX: S/oga/destroyed_city/Destroyed_City_Assets.fbx (61 mesh, minyatur olcek: kat plakasi 2x2 birim; dokular gomulu, yalniz renk).
- Karar: kaynak meshler sekil olarak kullaniliyor, dokular Poly Haven CC0 (S/ph/src_doku) ile kutu izdusumu + Cycles bake.
- Siradaki: T/kitler/Yikinti_hazirla.py yaz -> S/ph/src_Yikinti/<slug>/ ; sonra T/kitler/Yikinti.json -> S/ph/out/Yikinti.
- Yikinti_hazirla.py calisiyor (S2A bake, kabuk tek UV adasi, normal sikistirma). Parca basina cikti: S/ph/src_Yikinti/<slug>/ (+ olcu.json).
  Yeniden uretim: S/venv/bin/python -I T/kitler/Yikinti_hazirla.py -- S/oga/destroyed_city/Destroyed_City_Assets.fbx S/ph/src_doku S/ph/src_Yikinti [slug...]
  (slug verilmezse hepsi; ~15 dk). Sonra: S/venv/bin/python -I T/ph_kit.py -- T/kitler/Yikinti.json S/ph/src_Yikinti S/ph/out/Yikinti
- Kit 2 kaynak sayfalari dogrulandi (hepsi CC0: hesco-box Yughues, container-0 rubberduck, po-2 fence Mixazzz, concrete-barriers Yughues); arsivler S/oga/<ad>/.
- 2. tur: FBX'in bozuk ozel normalleri atildi (golge()), AO yumusatildi, kolon_mesh + yasla/yatir eklendi, yik_bina_1 eklendi (11 parca).
  Tam yeniden pisirme calisiyor -> gunluk S/oga/work/hazirla_all2.log. Sonra: T/kitler/Yikinti.json (11 model) ile ph_kit.py + kit_gor.cjs + Yikinti_bak.py.
- Kit 2 (Askeri): T/kitler/Askeri_hazirla.py yazildi (hesco / t_duvar / beton_kup / tetrapod hazir; konteyner ve po2 cit kesfi siradaki).
  Kaynaklar S/oga/{hesco,container,po2_fence,concrete_barriers}/x altinda acik. py7zr: S/oga/venv7z.
- BITTI (11 model). Son durum: S/ph/out/Yikinti (web GLB 1.53 MB, 8142 ucgen, atlas 15.75/16 karo), uyarisiz.
  Yeniden uretim (S, T = ORTAK.md):
    S/venv/bin/python -I T/kitler/Yikinti_hazirla.py -- S/oga/destroyed_city/Destroyed_City_Assets.fbx S/ph/src_doku S/ph/src_Yikinti [slug ...]   (tumu ~15 dk; YIK_OLCU=1 = pisirmeden yalniz olcu)
    S/venv/bin/python -I T/ph_kit.py -- T/kitler/Yikinti.json S/ph/src_Yikinti S/ph/out/Yikinti
    python3 -I T/kitler/OGA_kayit.py S/ph/out/Yikinti/kit_Yikinti.json T/kitler/Yikinti_kaynak.json   (manifestte kaynak/yazar/lisans; ph_kit her calistiginda tekrarla)
  Bakis: node T/kit_gor.cjs ... (on) + S/venv/bin/python -I T/kitler/Yikinti_bak.py -- <glb> <png> (arka + ust).
- Yapilmadi: catlak yol parcasi (kaynak yol seritleri minyatur duz serit, atlas doldu), 2. bina kabugu.
