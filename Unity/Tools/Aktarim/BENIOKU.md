# Web → Unity aktarımı

Web oyunu (**`claude/oyun` dalı, 150.0-1**) değiştirilmeden başsız tarayıcıda açılır; modeller, haritalar, desenler, klipler ve veri tabloları **oyunun kendi kodundan** dökülür. Koordinat, ölçü ya da denge değeri elle yazılmaz, tahmin edilmez.

## Ortam
```
git worktree add <yer>/web150 origin/claude/oyun        # kaynak; hiçbir dosyası değiştirilmez
export SC_WEB=<yer>/web150/web                           # verilmezse depodaki web/ (149.0-2) kullanılır, 150.0-1 içeriği eksik kalır
export SC_UNITY=<yer>/Editor SC_IS=<geçici> SC_DXC=<yer>/dxc   # denetimler için
```

## Parçalar
| Dosya | İş |
|---|---|
| `tarayici.mjs` | `oyunAc()`: oyunu lobiye kadar açar (~5 sn). Sayfada `window.__scL` oyunun bütün iç nesnelerini verir (ASSETS, GUNS, ARACLAR, DS, Rig, haritaSec, dunyaKur…) |
| `sayfa/dok.js` | Sayfa içinde: `Dokucu` (dokular, içerik özetiyle tek kopya), `glb(kök, D, {ad, olcek, insan, klipler, sc, tut, adla})`, `gonder(yol, bayt)` |
| `yaz.mjs` | Dosya yazma, PNG, iş kaydı (`guncelMi`, `isBitti`): kaynağı değişmeyen iş yeniden yapılmaz |
| `goster.mjs` | Çıkan GLB'yi oyundan bağımsız, düz GLTFLoader ile açıp görüntüsünü alır |

Her konu kendi `is_<konu>.mjs` dosyasını yazar; dosya tek başına çalışır, ikinci çalıştırmada değişmeyeni atlar.

## Haritalar
| Komut | Çıktı |
|---|---|
| `node is_harita.mjs` / `is_harita_veri.mjs` / `is_ortak.mjs` | Küçük haritaların GLB'si, katalog, mini harita; beş haritanın çarpışma verisi (`Veri/harita_<ad>.bytes`); kapı, cam ve gök malzemeleri |
| `node is_canakkale.mjs [siper] [tunel] [nesne] [mini]`, `node is_ada.mjs [hepsi] [mini]` | Büyük haritaların akış paketleri (`Veri/harita_<ad>_*.bytes`), malzemeleri (`harita_malzeme_<ad>.json`), mini harita. Ada ~10 dk sürer |
| `node canakkale_kiyas.mjs <harita> <klasör> [sıra]` | Paketlerden C# ile kurulan sahneyi (`mantik/SahneDokumu.cs`) web'in aynı noktadaki görüntüsüyle yan yana çizer |

`SC_OLCUM=olcum.json` verilirse `mantik/` sınamalarının (SiperTesti, OtTesti, CimenTesti) web tarafı da yazılır.

## Kurallar
- Çıktı `Assets/SonCephe/Art/Web/<Klasör>/<ad>.glb`, dokular `Art/Web/Dokular` (adları içerik özeti + `_Renk`, `_Normal`, `_MetallicSmoothness`, `_Isima`), tablolar `Art/Web/Veri/<ad>.json`, sesler `Art/Web/Ses`.
- Ölçü metredir (`olcek` geometriye işlenir). Dosyada web ekseni durur; Unity'ye çevirme tek yerdedir: `WebKoordinat` (x işaret değiştirir).
- Unity'de `SCWebModelImporter` ağı, iskeleti, URP malzemesini, `EXT_mesh_gpu_instancing` için `OrnekCizici`'yi, `insan: true` ise Humanoid avatarı ve kas kliplerini üretir. Klip `extras.sc`: `{dongu, kare, hiz, olaylar}`.
- Çalışırken yükleme yalnız `Icerik.Al<T>("Klasör/ad")` ile. Editor kurulumu `[WebKurulum(sıra, ad)]`, paket denetimi `[WebDenetim]` ile eklenir; SCSetup'a dokunulmaz.
- Köşe rengi ya da kopya rengi olan malzeme `SonCephe/WebLit` kullanır, gerisi URP/Lit.

## Denetim (Unity Editor gerekmez)
```
python3 Unity/Tools/Derleme/derleme_denetimi.py editor      # C# (son turda android ve ios da)
python3 Unity/Tools/Derleme/golge_denetimi.py               # .shader dosyaları, gerçek URP kaynaklarıyla
python3 Unity/Tools/Derleme/mantik_calistir.py X.cs         # C# mantığını çalıştırır (GlbTesti.cs: bütün GLB'ler)
python3 Unity/Tools/Derleme/meta_uret.py && python3 Unity/Tools/Derleme/kaynak_denetimi.py
```
Bunların hiçbiri Unity'de içe aktarmayı, görüntüyü ya da telefonu sınamaz.
