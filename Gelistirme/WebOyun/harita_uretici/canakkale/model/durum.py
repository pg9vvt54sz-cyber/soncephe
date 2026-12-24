# DURUM.md üret: kitjson.py'nin tablosu + sabit notlar + boyut
import os, json
S = '/tmp/claude-0/s/063057783081/scratchpad/v53/O/'; AD = ('SiperTanki', 'SiperKit', 'TankEnkaz', 'KayaKit', 'SavasUcagi'); b = {a: os.path.getsize(f'{S}cikti/{a}.glb') for a in AD}
t = open(S + 'ara/tablo.md').read(); ic = dict(SiperTanki='oynanan tank', SiperKit='55 model', TankEnkaz='A/B/C', KayaKit='Ucurum_A/B/C, KiyiKaya_A/B', SavasUcagi='uçak + Fuze')
open(S + 'DURUM.md', 'w').write(f"""# O (modeller) durum – sürüm 3
Çıktı cikti/ (EXT_meshopt_compression + KTX2; oyundaki modelAc açar): {' · '.join(f'{a}.glb {b[a] / 1e6:.2f} MB ({ic[a]})' for a in AD)}. TOPLAM {sum(b.values()) / 1e6:.2f} MB. Dokular en çok 1024 px. Ölçü, çarpışma kutusu, kat, rampa, birleşme, namlu/füze/duman noktaları: kit.json. Lisans: LISANS.md. Yeniden üretme: kod/hepsi.sh (sıkıştırma), kod/kitjson.py, kod/durum.py; denetim: kod/denetle.mjs <klasör>.
- Birim metre; y yukarı; modelin önü +z; sol +x; kök yerde ortada (uçakta ağırlık merkezi, uçurumda deniz yüzü).
- Düzen: üst düğüm <Ad>, altında <Ad>_LOD0/1/2. COLOR_0 = ışık kapanması × ton. Uzaklık önerisi (m): siper 14/45, kule 35/110, tel 12/45/120 (sonrası çizilmez), ötekiler 20/70.
- SiperKit malzemeleri: kit, toprak, kesme, teluzak, isik, metal, ot. 'toprak' uv 1 birim = 2 m; z52_* ile değiştirilebilir. 'ot' = kuru ot/çalı: TEK yüz (FrontSide) kalmalı, iki sarımda çift kopya var.
- YENİ 'teluzak' = dikenli tel (TelCit_A/B, TelRulo_A/B, bütün düzeyler). alphaTest YOK: O/tel_uzak.js içindeki telUzak(THREE, malzeme) saydam karışım kurar (önceden çarpılmış alfa, renk çıktı uzayına çevrildikten sonra; depthWrite kapalı; pas kahvesi; 60 m'den sonra söner, 120 m'de yok). Birleştirilmiş ağda 'kesme' ile karıştırma, ayrı ağ yap; gölge atmasın.
- kesme dokusu 1024×1024 oldu; mip düzeyleri alfa kapsamı korunarak dosyada hazır, yeniden üretme.
- Ucurum_A ve Ucurum_C ÖLÇÜSÜ DEĞİŞTİ (köşe boşluğu kayayla kapandı, etek dokusu yenilendi); çarpışma kutuları kit.json'da güncel. Öteki adlar ve ölçüler aynı.
- SiperTanki düğümleri: govde, kule > namlu, palet_sol, palet_sag, teker_on, teker_arka; her birinin altında <düğüm>_LOD0/1/2.
- SavasUcagi düğümleri: govde, pervane (z ekseninde döner), fuzeler (ateşlenince gizle); burun +z. Tek füze: Fuze.
- KayaKit: Ucurum yüzü +z (denize), y=0 deniz yüzü, eteği suyun altına iner; arkası açık, araziye gömülür. x/y ölçeği .8–1,8 serbest.
- HAZIR: hepsi.

{t}""")
print(sum(b.values()))
