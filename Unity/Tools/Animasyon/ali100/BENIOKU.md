# Ali'nin hareketleri

`Ali_Animasyon.blend`: Ali'nin gövdesi, iskeleti ve 73 hareket (Action). Blender'da Dope Sheet > Action Editor listesinden seçilir. 30 kare/sn.

Yön ekleri: F ileri, FL ileri sol, L sol, BL geri sol, B geri, BR geri sağ, R sağ, FR ileri sağ.

| Hareket | Silahsız | Silahlı |
|---|---|---|
| Yürüme, 8 yön | `Ali_Yuru_*` | `Ali_SYuru_*` |
| Koşma, 8 yön | `Ali_Kos_*` | `Ali_SKos_*` |
| Eğilerek yürüme, 8 yön | `Ali_Crouch_Walk_*` | `Ali_SCrouch_Walk_*` |
| Depar, 5 yön (F, FL, L, R, FR) | `Ali_Depar_*` | `Ali_SDepar_*` |
| Durma | `Ali_Bekle`, `Ali_Crouch_Idle` | `Ali_SBekle` (nişan), `Ali_Crouch_IdleS` |

Diğerleri: `Ali_Prone_Idle`, `Ali_Prone_Crawl_F`, `Ali_Prone_Crawl_B`, `Ali_Sarjor`, `Ali_Bomba`, `Ali_Zipla`, `Ali_Inis`, `Ali_KosZipla`, `Ali_KosInis`, `Ali_Dus`, `Ali_Yuvarlan`.

Yeniden üretmek için: `dok.py` ve `dok6.py` (FBX okur), `uret100.py` (`ali100.js` ve `hepsi.pkl`), `blend100.py` (.blend). Kaynaklar ve lisanslar: `Gelistirme/WebOyun/LISANSLAR.md`.
