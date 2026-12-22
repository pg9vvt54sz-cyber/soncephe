# Silah tutuş çözücü (el bağlantı noktaları ve parmak pozları)

Eller silaha "göz kararı" değil, modelin gerçek yüzeyine göre oturtulur. Çözücü her karakter × silah için bileğin
silah uzayındaki konumunu/dönüşünü ve 15 parmak ekleminin açısını bulur: avuç ve parmak içleri yüzeye değer, iç içe geçme olmaz.

## Akış
1. `dok_al.cjs`, `dok_kar.cjs`, `dok_m.cjs`: tarayıcıdaki modelden (web/olcum.html) silah ve el geometrisini `geo/` klasörüne yazar.
2. `tarif.py`: her silahın tutuş tarifi (kabza, el kundağı, tetik, şarjör yeri).
3. `uret.py <Karakter> <silah,...>`: çözücüyü çalıştırır (`kavra.py`), sonucu `sonuc/<Karakter>_<silah>.json` olarak yazar. `hepsi.sh` hepsini sırayla çalıştırır.
4. `paketle.py`: sonuçları tarayıcı için `tutus.js`, Unity için `tutus_unity.json` yapar.

Gerekenler: Python 3 + numpy, scipy, libigl, trimesh; Node + Playwright.

## Uzaylar
- Tarayıcı / `tutus.js`: silah uzayı +Z namlu, +Y yukarı, +X karakterin solu (metre).
- Unity / `tutus_unity.json`: aynı veriler; Unity'ye alınırken X çevrilir (konum: -x,y,z; dönüş: x,-y,-z,w).
  El ve parmak dönüşleri "dinlenme pozundan fark" olarak saklanır, bu yüzden kemiklerin yerel eksenlerinden bağımsızdır.

## Sonuçlar (30 tutuş: 3 karakter × 10 silah)
- İç içe geçme en çok 1,7 mm.
- Zayıf kalanlar: Erkek M1911 sol el (avuç 17–25 mm açıkta), Erkek M16 şarjör tutuşu (avuç ~14 mm açıkta),
  Erkek KSR-29 ve M60 sağ avuç bir eksende 10–20 mm açıkta.

## Doğrulama (web/)
- `dene.mjs` + `olcum.js` + `olcum.py`: 3 karakter × 8 silah × 13 hareket ölçümü (elin bağlantı noktasından sapması, kare başına
  silah sıçraması, gövdeye girme, zemin). Son tablo: `Belgeler/Olcum_SilahTutusu_v17.txt`.
- `g1.cjs`, `g3.cjs`: ön/arka/yan görüntü sayfaları. `t50.cjs`: oyunda birinci şahıs. `t51.cjs`: oyunda üçüncü şahıs.
- `t52.cjs`: bıçak/bomba/silah değiştirme sonrası elin geri dönüşü ve silahlı botlar. `t53.cjs`: şarjör. `t41b.cjs`: iki oyuncu, gerçek sunucu.
- `yama17.py`: v16 `game.js` dosyasını v17'ye çeviren yama (kaynak: depo geçmişindeki v16 sürümü).

## Unity'ye aktarım
- `unity_aktar.py tutus_unity.json <Unity>/Assets/SonCephe/Data/Tutus/tutus_unity.json`: veriyi Unity prefab uzayına çevirir
  (X aynalı; bütün konumlar kabza noktasına göre; dönüşler x,-y,-z,w). Unity'de `SCGripBuilder` (menü: Son Cephe > Araçlar > Silah Tutuşlarını Kur) okur.
- Dönüş kuralı: el = silahDönüşü × r × elinDinlenmeDönüşü. Parmak farkları üst kemiğe göre zincirlenir
  (kök = el × x0, orta = kök × x1, uç = orta × x2); `HandGripPoser` bunu ele göre dönüşe çevirir.
- `unity_denetle.sh <numpy+scipy python> [bpy python]`: Unity Editor gerektirmeyen bütün denetimler:
  - `unity_dogrula.py`: el/parmak eklemleri tarayıcı verisiyle ayna eşit mi (78 tutuş).
  - `unity_yerlesim_kiyas.py`: silahın gövdeye yerleşimi, kavrama.js ↔ WeaponHolder.Grip.cs (576 durum).
  - `unity_poz_kontrol.py`, `unity_rest_kiyas.py`: karakter FBX'lerinin dinlenme pozu veriyle aynı mı (Blender python gerekir).
  - `unity_model_kiyas.py`: silah FBX'leri veri kutusuna oturunca tarayıcı geometrisiyle çakışıyor mu.
- `../unity_fbx_yap.py`: yeni silahları (KSR29, R870, M60, VZ61, M1911) GLB'den Unity FBX'ine + dokulara + malzeme yuvası tablosuna çevirir.
