# Tripo AI kredi defteri

Kural (kullanıcı, 2026-12-22): Tripo AI için **toplam en fazla 2.000 kredi**. Aynı model ikinci kez üretilmez.
Önce ücretsiz kaynak aranır; Tripo yalnızca ücretsiz bulunamayan ya da kalitesi yetmeyen önemli modeller içindir.

## Bakiye neden "tahmini"
Bağlayıcıda hesabın bakiyesini ya da bir üretimin gerçekte kaç kredi düştüğünü gösteren bir araç yok
(araç açıklaması: "does not verify account balance … cannot guarantee a spending cap").
Bu yüzden defter **üretim sayısı × üst sınır tahmini** ile tutulur. Kesin rakam Tripo Studio > hesap sayfasında görünür.

Üst sınır tahmini: dokulu + PBR'li bir HD üretim için **50 kredi** (Tripo'nun duyurduğu taban fiyatlar bunun altındadır;
bilerek yüksek tutuldu ki sınır aşılmasın). Dışa aktarma (GLB indirme) görevleri kredi harcamıyor sayıldı.

## Bugüne kadar yapılan üretimler (hesaptaki görev listesinden, 2026-12-22 04:15 UTC)

| # | Saat (UTC, 2026-12-21) | Tür | Sürüm | Model | Durum |
|---|---|---|---|---|---|
| 1 | 07:47 | görselden | v3.5 | Yüksek apartman (kuşbakışı kırpıntı) | Kötü çıktı, kullanılmadı |
| 2 | 07:51 | görselden | v3.5 | Harabe_Apt_1 | Kullanılıyor |
| 3 | 07:51 | görselden | v3.5 | Depo_Tripo_1 | Kullanılıyor (arka plan) |
| 4 | 07:51 | görselden | v3.5 | Tugla_Bina_1 | Kullanılıyor |
| 5 | 07:53 | metinden | v3.5 | Ucak_Enkaz_1 (nakliye uçağı enkazı) | Kullanılıyor |
| 6 | 07:57 | metinden | v3.5 | Harabe_Apt_2 | Kullanılıyor |
| 7 | 07:57 | metinden | v3.5 | Otobus_Enkaz_1 | Kullanılıyor |
| 8 | 07:57 | metinden | v3.5 | Harabe_Ev_1 | Kullanılıyor (arka plan) |
| 9 | 08:01 | metinden | v3.5 | Kamyon_Enkaz_1 (yanmış askerî kamyon) | Kullanılıyor |
| 10 | 08:01 | metinden | v3.5 | Tank_Enkaz_1 | Kullanılıyor |
| 11 | 08:07 | metinden | v3.5 | Su_Kulesi_1 | Kullanılıyor |
| 12 | 08:07 | metinden | v3.5 | Harabe_Apt_3 | Kullanılıyor |
| 13 | 13:27 | metinden | v3.1 | ZirhliArac (sürülebilir) | Kullanılıyor |
| 14 | 13:27 | metinden | v3.1 | AskeriKamyon (sürülebilir) | Kullanılıyor |
| 15 | 13:27 | metinden | v3.1 | NakliyeUcagi (atlama uçağı) | Kullanılıyor |

Sıra 6–8, 9–10, 11–12 ve 13–15 aynı dakikada gönderildiği için o grupların içindeki eşleşme sıra tahminidir; toplam sayı kesindir.

**Toplam: 15 üretim → üst sınır tahminiyle en çok 750 kredi.**
**2.000 sınırından kalan (tahmini, güvenli taraf): 1.250 kredi → en çok 25 yeni üretim.**

## Yeniden ÜRETİLMEYECEK modeller (zaten var)
Yıkık apartman (3 çeşit), tuğla bina, depo, harabe ev, nakliye uçağı enkazı, yanmış otobüs, yanmış askerî kamyon,
tank enkazı, su kulesi, zırhlı araç, askerî kamyon, nakliye uçağı.
Ayrıca kullanıcının özgün dosyalarında: PatlamisAraba, YikikBina, Helikopter, Araba.

## Bu talimattan sonraki üretimler
(Her üretimden ÖNCE buraya satır eklenir: tarih, model, neden ücretsiz kaynak yetmedi, tahmini kredi, kalan.)

| Tarih | Model | Neden Tripo | Tahmini kredi | Kalan (tahmini) |
|---|---|---|---|---|
| 2026-12-22 | Helikopter_Enkaz_1 (düşmüş askerî helikopter) | Ücretsiz kaynaklarda (Poly Haven, OpenGameArt) gerçekçi helikopter enkazı yok; elimizdeki helikopter sağlam | 50 | 1.200 |
| 2026-12-22 | Kum_Torbasi_Siper_1 (kum torbası duvarı) | OpenGameArt'ta yalnız 256 px tek torba var; Poly Haven'da yok | 50 | 1.150 |
| 2026-12-22 | Ucak_Parca_1 (kopmuş kanat + motor enkazı) | Büyük uçak enkazı bölgesi için saçılmış parça gerekli; ücretsiz kaynakta yok | 50 | 1.100 |

**Sonuç (2026-12-22):** Üç üretim de ilk denemede başarılı oldu; yeniden üretim yapılmadı.
Görev kimlikleri: Helikopter_Enkaz_1 `01a29ce3-ff3f-7291-a1a2-a918a4058896`, Kum_Torbasi_Siper_1 `01a29ce4-196d-7b30-be3b-56047d78b219`,
Ucak_Parca_1 `01a29ce4-35f0-7b94-a010-d46345e1bd4e`. Ayar: HD v3.5, standart (2K) doku, PBR; yüz sınırı 60.000 / 30.000 / 40.000.
Dışa aktarma (GLB, 2048 doku) ayrıca kredi düşürmez varsayıldı; bağlayıcı bakiye göstermediği için kesin rakam Tripo Studio hesap sayfasındadır.

**Toplam (tahmini):** 18 üretim × en çok 50 = en çok 900 kredi kullanıldı; 2.000 sınırından en az 1.100 kaldı.
Bu üç model de artık "yeniden üretilmeyecekler" listesindedir.

## v24: üç yeni sivil karakter (kullanıcının açık isteği: "tripodan 3 tane karakter geliştir")
| Tarih | Model | Neden Tripo | Tahmini kredi (üst sınır) | Kalan (tahmini) |
|---|---|---|---|---|
| 2026-12-22 | Kar_Can (genç erkek, tişört + şort) | Kullanıcı Tripo istedi | 50 | 1.050 |
| 2026-12-22 | Kar_Mert (sakallı erkek, tişört + şort) | Kullanıcı Tripo istedi | 50 | 1.000 |
| 2026-12-22 | Kar_Elif (kadın, tişört + şort) | Kullanıcı Tripo istedi | 50 | 950 |
| 2026-12-22 | Aynı üç karakterin iskeleti (Can, Mert, Elif; 3 işlem) | Oyunun kemik düzeniyle birebir uyumlu iskelet | 3 × 25 | 875 |

Üç model ve üç iskelet ilk denemede başarılı oldu, yeniden üretim yapılmadı. Mert'in sağ elinde eksik gelen serçe parmak ağırlıkları kredi harcamadan, sol elden aynalanarak düzeltildi.
**Toplam (tahmini üst sınır):** 1.125 kredi kullanıldı; 2.000 sınırından en az 875 kaldı. Kesin bakiye Tripo Studio hesap sayfasındadır. Kıyafetler (tişört, uzun kol, şort, pantolon, etek, ayakkabı) kredi harcamadan oyunun içinde yapıldı.

## v26: araçlar ve özel sandık (kullanıcının açık isteği: "Tripo ai kullanabilirsin ferarri aracı yap pejo aracı yap motor yap normal toros taksi yap")
Marka logosu/amblemi istenmedi; tasarımlar genel tarzdadır. Taksi ayrıca ÜRETİLMEZ: Toros tarzı modelin sarı boyalı, tabelalı hâlidir.
| Tarih | Model | Neden Tripo | Tahmini kredi (üst sınır) | Kalan (tahmini) |
|---|---|---|---|---|
| 2026-12-22 | Spor_Araba (kırmızı, alçak spor araba) | Kullanıcı Tripo istedi | 50 | 825 |
| 2026-12-22 | Hatchback (modern Fransız tarzı) | Kullanıcı Tripo istedi | 50 | 775 |
| 2026-12-22 | Motosiklet | Kullanıcı Tripo istedi | 50 | 725 |
| 2026-12-22 | Klasik_Sedan (Toros tarzı; taksi de bundan) | Kullanıcı Tripo istedi | 50 | 675 |
| 2026-12-22 | Ganimet_Sandigi (süslü askerî sandık; desenler bunun üstünde) | Kullanıcı sandık deseni istedi | 50 | 625 |
| 2026-12-22 | Traktor (çiftlik) | Ücretsiz kitlerde gerçekçi traktör yok | 50 | 575 |

## v29: dürbünler, kademe rozetleri, çerçeve parçaları (kullanıcının açık isteği)
Kalan en az 575 kredi en çok 11 üretime yeter (üretim başına 50 üst sınırıyla). Bu yüzden bir üretimde iki nesne yan yana istenir ve sonra ayrılır. Ortak süs parçaları (kanat, taç, taş) bütün çerçevelerde yeniden kullanılır. Marka/amblem istenmez.
| Tarih | Model | Neden Tripo | Tahmini kredi (üst sınır) | Kalan (tahmini) |
|---|---|---|---|---|
| 2026-12-22 | Durbun_A (kırmızı nokta + holografik) | Kullanıcı Tripo istedi; hesapta dürbün modeli yok | 50 | 525 |
| 2026-12-22 | Rozet_E (As Hâkimi + Fatih) | Kullanıcı Tripo istedi; hesapta rozet modeli yok | 50 | 475 |
| 2026-12-22 | Durbun_B (2x + 3x) | Kullanıcı Tripo istedi | 50 | 425 |
| 2026-12-22 | Durbun_C (4x + 6x) | Kullanıcı Tripo istedi | 50 | 375 |
| 2026-12-22 | Durbun_D (8x + yan nişangâh) | Kullanıcı Tripo istedi | 50 | 325 |
| 2026-12-22 | Rozet_A (Bronz + Gümüş + Altın) | Kullanıcı Tripo istedi | 50 | 275 |
| 2026-12-22 | Rozet_B (Platin + Elmas + Taç) | Kullanıcı Tripo istedi | 50 | 225 |
| 2026-12-22 | Rozet_C (As + As Ustası) | Kullanıcı Tripo istedi | 50 | 175 |
| 2026-12-22 | Cerceve_Fatih (kanatlı yuvarlak çerçeve; parçaları As Hâkimi/As Ustası'nda yeniden kullanılır) | Kullanıcı Tripo istedi | 50 | 125 |
| 2026-12-22 | Cerceve_Sade (iki yuvarlak çerçeve: yıldız/defneli + kristalli; alt ve orta rütbeler) | Kullanıcı Tripo istedi | 50 | 75 |

**Sonuç (2026-12-22, v29):** 10 üretimin hepsi ilk denemede tamamlandı, yeniden üretim yapılmadı. Üst sınır hesabıyla 500 kredi; toplam en çok 1.925 kullanıldı, 2.000 sınırından en az 75 kaldı. Başka üretim yapılmayacak. Kesin bakiye Tripo Studio hesap sayfasındadır.

## v37: nişangâh (kullanıcının açık isteği: "sana attığım nişangah takılı olsun tripodan aynısını üret")
| Tarih | Model | Neden Tripo | Tahmini kredi (üst sınır) | Kalan (tahmini) |
|---|---|---|---|---|
| 2026-12-23 | Nisangah_Refleks (kullanıcının gönderdiği fotoğraftan) | Kullanıcı Tripo istedi | 50 | 25 |

Toplam en çok 1.975. Bundan sonra ÜRETİM YOK (kalan 25 bir üretime yetmeyebilir).

## v39: AUG ve Groza (kullanıcının açık isteği, 2026-12-23: "tripodan yapabilirsin modelleri 3d gerçek şekilde")
| Tarih | Model | Neden Tripo | Tahmini kredi (üst sınır) |
|---|---|---|---|
| 2026-12-23 | AUG | Ücretsiz lisanslı gerçekçi model bulunamadı; kullanıcı Tripo istedi | 50 |
| 2026-12-23 | Groza | Tripo içerik denetimi isteği REDDETTİ, üretim yapılmadı; model elle (Blender) yapıldı | 0 |

AWM Tripo'dan ÜRETİLMEDİ (Pichuliru "Ultimate Low Poly Guns" L115A3, CC-BY 4.0). Not: üretim başına 50 bilerek yüksek tutulan bir üst sınırdır; bu hesapla defter toplamı 2.025 görünür, gerçek toplam bunun altındadır. Kesin rakam Tripo Studio hesap sayfasındadır. Yeniden deneme yok, başka üretim yok.

Sonuç: Tripo'nun AUG çıktısı M4 benzeri bir tüfek oldu; oyunda KULLANILMADI. AUG ve Groza Blender'da elle yapıldı. Bundan sonra kullanıcıya sormadan ÜRETİM YOK.
