# Ali'nin hareket sistemi (yalnız Erkek modeli / SC_Ali)

Proje açılınca kendiliğinden kurulur: `SCAliMovementSetup`, `SC_Ali.controller` üzerindeki sürüm etiketine bakar; eskiyse denetleyiciyi
GUID'i değişmeden yeniden kurar ve `Oyuncu_Erkek` / `Karakter_Erkek` prefablarına `AliMovement` bileşenini ve ağaç hızlarını yazar.
Prefablar baştan üretilmez, sahnelere ve öteki karakterlere dokunulmaz. Elle: **Son Cephe/Ali/Hareket Sistemini Kur** ve **…/Denetle**.

| Konu | Nasıl çalışır | Yer |
|---|---|---|
| 8 yön, 360° joystick | Ölü bölge 0,12; ayakta, çömelme ve yatma ağaçlarının üçü de `FreeformDirectional2D` | `AliMovement`, `SCAnimatorBuilder` |
| Gövde yönü | Yana giderken vücut tek parça döner (sol 53°, sağ 42°, sürünürken 60°); nişan, ateş ve ateşten sonraki 0,9 sn karşıya bakar | `AliMovement.Tick` |
| Ani yön değişimi | Hız ve gövde üstel yaklaşır; %90'ına ~0,25 sn (30/60/120 karede aynı) | `CharacterMotor` |
| Çömelme | Normal koşu hızı (4,2 m/sn); KOŞ ayağa kaldırmaz. 1,78 m/sn üstünde bacaklar koşu kaydından, kalça IK ile alçakta | `CharacterMotor`, `HumanoidIK` |
| Sürünme | 0,6 m/sn, KOŞ ile 0,96; duruş değişmez | aynı |
| Koşu çentiği | Topuz yukarı 1,35 yarıçapı geçip 0,18 sn tutulunca koşar, orada bırakılırsa kilitlenir, yeni dokunuş bırakır | `TouchJoystick` |
| Üst gövde | 3. katman `AliGovde` (maske: gövde + baş); ağırlık silahlı 0,75, silahsız 0,35, çömelme 0,85 | `CharacterAnimatorDriver` |
| IK | Çömelme kaydındaki 26° kalça dönüklüğü ve yana yatma giderilir, ayaklar kaydındaki yolda tutulur | `HumanoidIK` |
| Kamera | Bakış girdisi kayıpsız yumuşatılır, basamakta yükseklik yumuşak izler | `CameraRig` |

Bütün ayarlar prefabdaki `AliMovement` bileşenindedir. Hızlar `HareketProfili` varlığındadır (öteki karakterlerle
ortak); değişirse menüden yeniden kurulur, çünkü ağaç düğümleri bu hızlara yerleştirilir.

## Ölçümle bulunan kayıt sorunları (`Tools/Animasyon/ali77`)
- `Ali_Crouch_*`: omurga öne 47°, sağa 32° bükük. Bekleme omurgasıyla 4° ve 2–5°.
- `Ali_Crouch_Walk_L` sağa, `_R` sola adım atıyor (adlar ters). Ağaçta doğru yöne konuldu; dosya değişmedi.
- Koşu, yan ve çapraz kayıtların adım evresi farklıydı; `cycleOffset` ile eşitlendi.

## Eksik animasyonlar
Kayıt gelene kadar yerine ne oynadığı menüdeki **Denetle** çıktısında da yazar (`SCAnimatorBuilder.AliMissingMoves`).

1. Çapraz koşu (FL, FR) ve geri koşu (B, BL, BR)
2. Çömelerek hızlı gidiş (ileri, geri, sola, sağa), çömelerek geri ve dört çapraz yürüme
3. Sürünerek geri, sola, sağa
4. Yerinde dönüş: 90° sol/sağ, 180°
5. Kalkış, duruş, koşarken 180° dönüş
6. Duruş geçişleri: ayakta ↔ çömelme ↔ yatma
7. Ali'ye özel bekleme ve ileri yürüme, tüfekli bekleme ve yürüme
8. Yatarken ateş ve şarjör değiştirme

## Denetlenen ve denetlenmeyen
Denetlendi: Unity 6000.0.32f1'in gerçek dll'leri ve paketleriyle derleme (Editor, Android, iOS; `Gelistirme/UnityDerlemeDenetimi/derle.py`);
hareket hesabının sayısal benzetimi; kliplerin FBX ölçümü.

**Denetlenmedi (Unity Editor çalıştırılamadı):** otomatik kurulumun kendisi, EditMode testleri (`AliHareketTestleri`), sahnedeki görünüm,
AliGovde ağırlıklarının ve ayak IK'sının gözle ayarı, silah tutuşuyla uyum, Android/iOS derlemesi ve telefonda kare hızı.
KOŞ'lu sürünmede kayıt en çok 3,2 kat hızlanır (gereken 3,8): ellerde ve dizlerde hafif kayma beklenir.

## Tarayıcıdaki oyun (80.0-1)
Aynı kurallar `Gelistirme/WebOyun` içinde de geçerlidir (yalnız Ali): hız ve yön tek vektör olarak yumuşar, sürünürken gövde 60°'ye kadar
gidilen yöne döner, dokunmatik bakış kareye yayılır (fare ham), basamakta kamera zıplamaz. Ölçüm: `testler/v80/akici80.cjs`, `uzak80.cjs`.
