# Mağaza (60 / 500 UC sandık)

30.12.2026'da kullanıcı isteğiyle hem web'e (`claude/oyun`) hem Unity'ye eklendi. Eski "şans sandığı" açılıp yeniden kuruldu. Kural ve sayılar yalnız `sunucu/sans.js` içindedir; iki dalda aynı dosyadır, çekilişi sunucu yapar.

- 1 açma 60 UC, 10 açma 500 UC. 69 eşya, payların toplamı 100.000 (`pay`).
- Kırmızı (Kızıl Efsane, `sn` 5): M416 Buz Diyarı ve Maskara, %0,15'er. Mağazadaki silah desenleri yalnız bu ikisidir; öteki silah, araç, sandık ve bıçak desenleri kullanıcı isteğiyle mağazada yoktur (envanterde "Kilitli").
- Ay Yıldız Çantası %1. Kapasitesi 350: en büyük ücretsiz çantayla aynı, üstünlük vermez.
- 4 yeni kıyafet %0,5'er: Ateş Perisi, Gece Kraliçesi (kız); Zümrüt Firavun, Buz Kuzgunu (erkek). Var olan kıyafetlerin yeni renkleridir: ağ aynıdır, yalnız renk dokusu ayrıdır (`KarakterDoku/kostum_<kimlik>_Renk`).
- Kamuflaj tişört, şort, etek: orman ve çöl %1,25'er, gece ve kar %0,75'er. Desen gölgelendiricide üretilir (`SCKamuflaj`), doku eklemez.
- Sende olan eşya yeniden çıkarsa UC iadesi: 10 / 20 / 40 / 150 / 500. Eşya çıkmazsa 5–20 UC teselli.
- Buz Diyarı ve Maskara önceden ücretsizdi. O an kullanan hesaplara hak bir kez verilir, ötekiler sandıktan kazanır.
- İleti: `{t:'sa', is:'al'}` ve `{t:'sa', is:'cevir', n, no}`; aynı `no` ikinci kez gelirse UC alınmaz.
- Unity: `Ag/Sans.cs`, `Arayuz/Uc/SansEkrani.cs`; lobideki alışveriş arabası ve "Mağaza" kartı açar. Web: `web/sans.js`, `web/turkcanta.js`. Küçük resimler: `Unity/Tools/Magaza/`.
- Sınama: `sunucu/testler/magaza.cjs`, `Unity/Tools/Derleme/mantik/ArayuzTesti.Magaza.cs`. Gerçek Unity derlemesinde ve telefonda henüz denenmedi.
