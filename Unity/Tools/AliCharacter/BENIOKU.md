# Ali animasyon üreticisi
Oyundaki gerçek hareket kayıtlarını Ali'nin iskeletinde birleştirip eksik yönleri türetir ve Unity için FBX yazar.

1. `node klip_al.cjs …` oyundaki klipleri `klip.json` olarak alır.
2. `python uret_anim.py klip.json web/mj/Ali.glb Unity/Assets/AliCharacter [Model | kategori …]` (bpy 5.x kurulu Python) `Models/Ali.fbx`, `Animations/<kategori>/Ali_<kategori>.fbx` ve `Animations/klipler.json` yazar; her FBX geri okunup kaynakla karşılaştırılır.
3. `python meta.py` sabit GUID'li `.meta` dosyalarını tamamlar.

`klipler.py` klip listesidir. `klipler.json` içindeki `kaynak` alanı her klibin gerçek kayıt mı, türetilmiş mi olduğunu söyler. `hiz`, ayağın kaymadığı yer hızıdır.
Kaynak kayıtların lisansları: `Assets/SonCephe/Art/Animations/Kutuphane/BENIOKU.md`.
