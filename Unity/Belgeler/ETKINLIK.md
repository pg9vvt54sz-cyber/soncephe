# Etkinlik: Kızıl GT yarış yolu

30.12.2026'da kullanıcı isteğiyle hem web'e (`claude/oyun`) hem Unity'ye eklendi. Kural ve sayılar yalnız `sunucu/etkinlik.js` içindedir; iki dalda aynı dosyadır.

- 10 adımlık yol. Atışta mavi gelirse 1, kırmızı gelirse 2 adım (%50 / %50, ekranda yazar). Sonda kalıcı Kızıl GT (`a.SporAraba`).
- 1. atış 500 UC, her atışta 500 UC artar, 10. atış 5.000 UC. En az 5 atış (7.500 UC), en çok 10 atış (27.500 UC); 4.000 denemenin ortalaması yaklaşık 6,9 atış ve 13.700 UC.
- İleti: `{t:'etk', is:'al'}` ve `{t:'etk', is:'at', no}`. `no` istemcinin ürettiği istek numarasıdır; aynı numara ikinci kez gelirse UC alınmaz, aynı sonuç döner.
- Yanıt: `uc, hk, odul, yol, fiyat[], kirmizi, p (adım), n (atış), har (harcanan), f (sıradaki fiyat), var`; atışta ayrıca `s:{z,f,p0,p,bitti}`.
- Unity: `Ag/Etkinlik.cs`, `Arayuz/Uc/EtkinlikEkrani.cs`. Web: `web/etkinlik.js`, `web/stil151etk.css`.
- Sınama: `sunucu/testler/etkinlik.cjs`, `Unity/Tools/Derleme/mantik/ArayuzTesti.Etkinlik.cs`. Telefonda henüz denenmedi.
