def E(p,a,b):
    s=open(p).read(); assert a in s,(p,a); open(p,'w').write(s.replace(a,b,1))
n=open('RELEASE_NOTES.md').read()
open('RELEASE_NOTES.md','w').write("""# SON CEPHE 38.0-1 – Yenilikler

**Uygulama ve sunucu birlikte güncellenmeli:** arenada yerden silah alma ve hızlı konum iletimi iki tarafta da değişti.

- Bekleme alanında karakterin yere gömülmesi düzeldi (Yeşil Vadi).
- 8v8 arena: ölenin satın aldığı silah yere düşer, isteyen alır. Elindeki uzun silah onun yerine yere kalır. Yeni turda yer temizlenir.
- 8v8 arena: joystick'in yanındaki para yazısı kalktı; para SATIN AL butonunda, dükkânda ve puan tablosunda durur.
- Yakındaki oyuncuların hareketi daha erken görünür.
- Pusula, can çubukları, nişan dairesi ve mini harita telefonu daha az yorar.
- Telefon ölçümüne iki yeni değer eklendi: hattın gerçek süresi ve tarayıcının ekranı hazırlama süresi.

Hatalar: BUG_FIX_REPORT.md. Ölçümler: PERFORMANCE_REPORT.md. Testler: TEST_REPORT.md.

---

"""+n)
E('BUG_FIX_REPORT.md','## Sürüm 37\n',"""## Sürüm 38

| Hata | Düzeltme |
|---|---|
| Yeşil Vadi'de bekleme alanı "deniz" sayılıyordu: karakter pistte yüzüyor, 1,3 metre yere batıyordu | Kıyı hesabı yalnız haritanın içinde yapılır (`game.js`) |
| 60 Hz iPhone ekranı 67–72 Hz sanılıyordu; otomatik grafik ulaşılamayacak bir hedefe göre kaliteyi düşürüyordu | Kare zamanlarının ekran adımlarına oturması aranır (`duzey.js`) |
| Görme katmanı ekran boyu bir tuvali saniyede 30 kez silip çiziyordu | Can çubukları ve daire küçük öğeler oldu (`gorme.js`) |
| Pusulanın gölgeli yazıları her karede yeniden çiziliyordu | Şerit bir kez çizilir, sonra kaydırılır (`pusula.js`) |
| Görünmeyen saat yazısı her karede, sayaçlar değişmese de saniyede 10 kez yeniden yazılıyordu | Saat yazısı kalktı, sayaçlar yalnız değişince yazılır |

## Sürüm 37
""")
E('PERFORMANCE_REPORT.md','(sürüm 37)','(sürüm 38)')
E('PERFORMANCE_REPORT.md','## Sürüm 37: ağ gecikmesi',"""## Sürüm 38: telefondan gelen ölçümler ve konum iletimi

Gerçek iPhone'dan gelen 12 ölçüm (sürüm 37, 8v8 arena): 40–56 kare/sn, oyunun kendi hesabı kare başına 3,8–7,8 ms, MS 121–143. Oyunun hesabı 16,7 ms'lik kare süresinin çok altında; gecikme ekrana çizme aşamasında. Bu yüzden arayüz çizimi hafifletildi. **Sürüm 38'in telefondaki kare hızı henüz ölçülmedi.**

| Konumun gönderilip karşı oyuncuya yollanması (sunucu tarafı, bulut makinesi, arena) | Ortalama | En kötü %5 |
|---|---|---|
| Sürüm 37 | 82 ms | 118 ms |
| Sürüm 38 | 34 ms | 49 ms |

Bu süre telefon ile sunucu arasındaki hat süresini içermez. Hat süresi oyun kodundan bağımsızdır; artık `/saglik` yanıtında `hat` olarak ayrıca görünür.

## Sürüm 37: ağ gecikmesi""")
