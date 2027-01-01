# Kumru (1.1.2027'de kullanıcının gönderdiği model)

Kaynak: `KaynakVarliklar/Tripo_ham/Kumru_2027/` (FBX, renk, normal). Yalnız Kumru adlı hesap seçebilir: `sunucu/kar55.js` ve `karakter-sahipleri.json`; burada değişen bir şey yoktur. Web sürümünün `mj/Kumru.glb` dosyasına dokunulmaz.

`uret.sh <klasör>` sırayla:
1. `oku.py` FBX'i okur, `maske.py` saçı ayırır.
2. `oturt.py` modeli eski Kumru'nun iskeletine oturtur (silah tutuşu, hareketler ve kıyafetler değişmesin diye), 32.000 üçgene indirir, üç uzaklık kademesi yazar. Saç kola ve omuza değil başa, boyna ve sırta bağlanır. `_SAC`: 1 saç, .3 çene.
3. `bas.py` sivil gövdenin başını ve `lod.bin`'i yeniler (web **kopyasında**).
4. `../is_kumru.mjs` oyunun kendi koduyla dışa aktarır: saç kesilmez, çene yaka sanılıp kesilmez, kol ve bacak teni yüze uyar.
5. `sac_ustte.py` Kraliçe ve Buz Perisi'nde saçı kapüşonun ve yakanın üstünden indirir.

Gerekenler: `WEB` (`claude/oyun` dalındaki `web/`), `PY` (bpy, numpy, scipy, PIL olan Python), `MESHOPT` (npm `meshoptimizer` → `index.js`). Öteki Kumru kıyafetlerinde kendi ağı yoktur, değişmezler.

Bakmak için: `gor.py <çıktı.png> <durum.json>` (kıyafet, çanta, kask) · `film_renk.py` (`Tools/Derleme/mantik/film` karelerini dokulu çizer; `IKON=1` ile menü resmi).
