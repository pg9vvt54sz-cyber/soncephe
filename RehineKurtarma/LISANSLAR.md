# Kaynaklar ve lisanslar
- Askerler, tüfek, tabanca, bıçak, zırhlı araç: kullanıcının yüklediği FBX dosyaları. Terörist ve rehineler aynı modellerden türetildi. Bu modellerin kaynağını ve kullanım hakkını kullanıcı bilir; mağazaya konmadan önce denetlenmeli.
- Hareketler: depodaki hareket kitaplığından yeniden hedeflendi (Mixamo klipleri, Quaternius CC0, CMU mocap).
- Şehir, evler, eşya, helikopter ve simgeler: Blender ile bu proje için üretildi.
- Ortam dokuları: Poly Haven (CC0). Yazı tipi: Barlow (SIL OFL 1.1). Oyun sesleri: `Araclar/Blender/sesler.py` ile üretildi.
- Sesli sohbet: LiveKit Unity SDK 2.2.0 (Apache 2.0), `Packages/io.livekit.livekit-sdk`. Değişiklik: yalnız Android arm64 ve iOS arm64 kitaplıkları kondu, istemci Unity Editor içinde başlatılmıyor (`FFIClient.cs`), örnekler çıkarıldı.
