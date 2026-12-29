using System;
using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Web'in ortak renkleri (index.html :root).</summary>
    public static class Tema
    {
        public const string Altin = "#e8b23a", Altin2 = "#ffd36b", Koyu = "#14171b", Pano = "rgba(16,19,23,.86)", Cizgi = "rgba(232,178,58,.35)", Yazi = "#eef0f2", Kirmizi = "#e5483b", Yesil = "#3ad65a",
            AltinZemin = "linear-gradient(#ffd36b,#d99a1e)", DugmeZemin = "linear-gradient(#2a2f36,#191c21)";
    }

    /// <summary>Ortak parçalar: düğme, sekme, anahtar, sürgü, çubuk, halka, alan. Ölçü ve renkler web/index.html ve stil*.css'ten.</summary>
    public static class Kit
    {
        /// <summary>Web'deki genel düğme.</summary>
        public static Dugum Dugme(string yazi, Action a, float boy = 44) => Dugum.Yaz(yazi, 15, Tip.O7, Tema.Yazi).Tek().YOrta().Ara(.3f).Zemin(Tema.DugmeZemin).Kenar(1, Tema.Cizgi).Kose(8).BoyAz(boy).Ic(0, 16).Tikla(a);
        public static Dugum AltinDugme(string yazi, Action a, float boy = 44) => Dugum.Yaz(yazi, 15, Tip.O7, "#1b1305").Tek().YOrta().Ara(.3f).Zemin(Tema.AltinZemin).Kenar(1, "#ffe39b").Kose(8).BoyAz(boy).Ic(0, 16).Tikla(a);
        /// <summary>Kapatma düğmesi (✕).</summary>
        public static Dugum Carpi(Action a, float boy = 40, string zemin = null) => Dugum.Satir(Dugum.Sim("carpi", boy * .45f, "#fff")).Ortala().Kare(boy).Kucul(0).Zemin(zemin).Tikla(a);

        /// <summary>Aç/kapa anahtarı.</summary>
        public static Dugum Anahtar(bool acik, Action<bool> degisti) => new Dugum().En(46).Boy(26).Kucul(0).Kose(13).Zemin(acik ? "#e8b23a" : "#3a4048").Tikla(() => degisti(!acik))
            .Ekle(new Dugum().Kare(20).Kose(10).Zemin("#fff").Golge("0 1px 3px rgba(0,0,0,.4)").Mutlak(3, float.NaN, float.NaN, acik ? 23 : 3));

        /// <summary>Sürgü: değer 0-1. Sürerken degisti, bırakınca bitti çağrılır.</summary>
        public static Dugum Surgu(float deger, Action<float> degisti, Action<float> bitti = null, string renk = Tema.Altin)
        {
            float v = Math.Max(0, Math.Min(1, deger));
            return new Dugum().Boy(30).Cek(c => { float t = Math.Max(0, Math.Min(1, (c.x - 8) / Math.Max(1, c.en - 16))); if (c.bitti && bitti != null) bitti(t); else degisti(t); })
                .Ekle(new Dugum().Mutlak(13, 8, float.NaN, 8).Boy(4).Kose(2).Zemin("rgba(255,255,255,.18)").Ekle(new Dugum().Mutlak(0, float.NaN, 0, 0).EnY(v * 100).Kose(2).Zemin(renk)),
                    new Dugum().Yer(7f, default, default, new Olcu(-16 * v, v * 100)).Kare(16).Kose(8).Zemin(renk).Golge("0 1px 4px rgba(0,0,0,.5)"));
        }

        /// <summary>İlerleme çubuğu (0-1).</summary>
        public static Dugum Cubuk(float v, float boy, string renk, string zemin = "rgba(255,255,255,.15)", float kose = 0) =>
            new Dugum().Boy(boy).Zemin(zemin).Kose(kose).Ekle(v <= 0 ? null : new Dugum().Mutlak(0, float.NaN, 0, 0).EnY(Math.Min(1, v) * 100).Kose(kose).Zemin(renk));

        /// <summary>Dönen yükleme halkası.</summary>
        public static Dugum Halka(float boy = 22, string renk = Tema.Altin) => Dugum.Sim("halka", boy, renk).Canlandir(Canli.Don, .8f);

        /// <summary>Yan yana seçenekler; seçili olan altın çerçevelidir.</summary>
        public static Dugum Secenekler<T>(IReadOnlyList<(T deger, string ad)> l, T secili, Action<T> sec, float enAz = 110)
        {
            var d = Dugum.Satir().Sar().Bosluk(6); var es = EqualityComparer<T>.Default;
            foreach (var (v, ad) in l) { bool s = es.Equals(v, secili); var q = v; d.Ekle(Dugme(ad, () => sec(q), 40).Buyu(1, enAz).Zemin(s ? "linear-gradient(#3a3220,#211c12)" : Tema.DugmeZemin).Kenar(s ? 2 : 1, s ? Tema.Altin2 : Tema.Cizgi)); }
            return d;
        }

        /// <summary>Yazı giriş kutusu.</summary>
        public static Dugum Alan(string ad, string deger, string yer, Action<string> degisti, int enCok = 0, GirisTuru tur = GirisTuru.Yazi, Action<string> gonder = null) =>
            new Dugum { giris = new GirisAlani { deger = deger ?? "", yer = yer, degisti = degisti, gonder = gonder, enCok = enCok, tur = tur, tip = Tip.B5, boy = 16 } }.Ad(ad).Boy(44).Ic(0, 10).Zemin("#0f1114").Kenar(1, "#39404a").Kose(8);

        /// <summary>Ortada kısa bilgi: yükleniyor, boş liste, hata.</summary>
        public static Dugum Bilgi(string yazi, bool halka = false, Action yeniden = null) => Dugum.Sutun(halka ? Halka(26) : null, Dugum.Yaz(yazi, 14, Tip.B5, "rgba(238,240,242,.65)").YOrta(), yeniden != null ? Dugme("Tekrar dene", yeniden, 38) : null).Ortala().Bosluk(12).Esne().Ic(16);

        /// <summary>1234567 → "1.234.567".</summary>
        public static string Sayi(double v) => Math.Round(v).ToString("#,0", Tr);
        public static readonly System.Globalization.NumberFormatInfo Tr = new System.Globalization.NumberFormatInfo { NumberGroupSeparator = ".", NumberDecimalSeparator = ",", NumberGroupSizes = new[] { 3 } };
        /// <summary>Türkçe büyük harf.</summary>
        public static string Buyuk(string s) => (s ?? "").Replace('i', 'İ').Replace('ı', 'I').ToUpperInvariant();
        /// <summary>Kalan süre: "2 gün 3 saat", "3 saat 5 dk", "5 dk".</summary>
        public static string Kalan(double ms)
        {
            if (ms <= 0) return "0 dk"; long dk = (long)(ms / 60000), g = dk / 1440, s = dk / 60 % 24; dk %= 60;
            return g > 0 ? g + " gün " + s + " saat" : s > 0 ? s + " saat " + dk + " dk" : Math.Max(1, dk) + " dk";
        }
    }
}
