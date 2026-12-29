using System;

namespace SonCephe.Web.Arayuz
{
    public enum GuncellemeAsamasi { Yok, Denetim, Onay, Indirme, Duraklatildi, Hata, Yukleme }

    /// <summary>İçerik güncellemesinin ekrana verdikleri; Unity'de IcerikGuncelleyici'den okunur.</summary>
    public interface IGuncellemeBilgi
    {
        GuncellemeAsamasi Asama { get; } bool Zorunlu { get; } bool UygulamaGerek { get; } string HataYazisi { get; } string SurumAdi { get; }
        long Toplam { get; } long Inen { get; } double Hiz { get; } double KalanSn { get; }
        void Surdur(); void Duraklat(); void Sonra(); void MagazaAc();
    }

    /// <summary>Açılıştaki indirme ekranı: yüzde, inen/toplam boyut, hız, kalan süre; Duraklat, Sürdür, Sonra. Saniyede dört kez yenilenir, iş bitince kapanır.</summary>
    public sealed class GuncellemeEkrani : Ekran
    {
        readonly IGuncellemeBilgi b;
        public GuncellemeEkrani(IGuncellemeBilgi b) { this.b = b; }
        public override int Kat => 210; public override Canli Giris => Canli.Yok; public override void Geri() { }
        public float Yuzde => b.Toplam > 0 ? Math.Min(1, (float)((double)b.Inen / b.Toplam)) : 0;
        public override Dugum Ciz()
        {
            var a = b.Asama; bool in_ = a == GuncellemeAsamasi.Indirme || a == GuncellemeAsamasi.Duraklatildi; string by = Guncelleme.HizOlcer.BoyutYazi(b.Toplam);
            string bas = a == GuncellemeAsamasi.Onay ? "Yeni içerik var" : a == GuncellemeAsamasi.Indirme ? "İçerik indiriliyor" : a == GuncellemeAsamasi.Duraklatildi ? "Duraklatıldı" : a == GuncellemeAsamasi.Hata ? (b.UygulamaGerek ? "Uygulamayı güncelle" : "İndirme tamamlanamadı") : a == GuncellemeAsamasi.Denetim ? "Sürüm denetleniyor" : "İçerik hazırlanıyor";
            string alt = a == GuncellemeAsamasi.Onay ? by + " indirilecek. Wi-Fi önerilir." : a == GuncellemeAsamasi.Hata ? b.HataYazisi : "";
            var kutu = Dugum.Sutun(
                Dugum.Satir(Dugum.Yaz(bas, 22, Tip.C7, "#fff").Lh(1.1f).Ara(.5f).Ad("baslik"), Dugum.Bos(), in_ ? Dugum.Yaz("%" + (int)(Yuzde * 100), 26, Tip.O7, "#f1c65c").Lh(1).Ad("yuzde") : a == GuncellemeAsamasi.Denetim || a == GuncellemeAsamasi.Yukleme ? Kit.Halka(20) : null).Diz(Hiza.Son),
                in_ ? Kit.Cubuk(Yuzde, 6, "linear-gradient(90deg,#d99a1e,#ffd36b)", "rgba(255,255,255,.16)", 3) : null,
                in_ ? Dugum.Satir(Bilgi(Guncelleme.HizOlcer.BoyutYazi(b.Inen) + " / " + by), a == GuncellemeAsamasi.Indirme ? Bilgi(Guncelleme.HizOlcer.BoyutYazi(b.Hiz) + "/sn") : null, a == GuncellemeAsamasi.Indirme ? Bilgi("Kalan süre: " + Guncelleme.HizOlcer.SureYazi(b.KalanSn)) : null).Dagit(Dagit.Arasi) : alt.Length > 0 ? Dugum.Yaz(alt, 13, Tip.B5, a == GuncellemeAsamasi.Hata ? "#ffb4a4" : "#c9ced4").Lh(1.45f) : null,
                Dugumler(a)).Bosluk(10).Yer(default, default, Math.Max(Y.GA + 24, Y.Boy * .09f), new Olcu(0, 50)).Otele(-50, 0).En(Math.Min(560, Y.En * .7f));
            return Dugum.Sutun(Dugum.Res("yerel:yuk_canakkale").Dolu().ResimYer(.5f, .4f), new Dugum().Dolu().Zemin("linear-gradient(0deg,rgba(8,10,12,.94),rgba(8,10,12,.55) 45%,rgba(8,10,12,.15))"),
                Dugum.Satir(Dugum.Res("yerel:amblem", Sigdir.Icer).Kare(40), Dugum.Yaz("SON CEPHE", 27, Tip.O7, "#f1c65c").Lh(1).Ara(1.9f).Tek()).Diz(Hiza.Orta).Bosluk(11).Mutlak(Math.Max(Y.GU + 18, 18), float.NaN, float.NaN, Math.Max(Y.GS + 26, Y.En * .05f)), kutu).Zemin("#0c0e10");
        }
        static Dugum Bilgi(string s) => Dugum.Yaz(s, 13, Tip.B5, "#dfe3e8").Lh(1.3f).Tek();
        Dugum Dugumler(GuncellemeAsamasi a)
        {
            var d = Dugum.Satir().Bosluk(10).Dagit(Dagit.Son).Dis(4, 0, 0, 0); void E(string s, Action f, bool bos = false) => d.Ekle(Dugum.Yaz(s, 15, Tip.C7, bos ? "#fff" : "#1a1306").Ara(.45f).Tek().YOrta().Boy(36).Ic(0, 22).EnAz(120).Kose(3).Zemin(bos ? "rgba(255,255,255,.14)" : "#e2ad36").Tikla(() => { f(); Yenile(); }));
            if ((a == GuncellemeAsamasi.Onay || a == GuncellemeAsamasi.Hata || a == GuncellemeAsamasi.Duraklatildi) && !b.Zorunlu) E("Sonra", b.Sonra, true);
            if (a == GuncellemeAsamasi.Onay) E("İndir", b.Surdur); else if (a == GuncellemeAsamasi.Indirme) E("Duraklat", b.Duraklat, true); else if (a == GuncellemeAsamasi.Duraklatildi) E("Sürdür", b.Surdur);
            else if (a == GuncellemeAsamasi.Hata) { if (b.UygulamaGerek) E("Mağazayı Aç", b.MagazaAc); E("Yeniden Dene", b.Surdur, b.UygulamaGerek); } else return null;
            return d;
        }
    }
}
