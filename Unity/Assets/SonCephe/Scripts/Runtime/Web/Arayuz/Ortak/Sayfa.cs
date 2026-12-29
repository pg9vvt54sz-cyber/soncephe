using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Tam ekran sayfaların ortak kabuğu (web/sayfalar.js kabuk): üstte GERİ, başlık ve sağdaki düğmeler; altında içerik.</summary>
    public abstract class Sayfa : OyunEkrani
    {
        /// <summary>Web'deki --u: sayfa ölçüsü 414 px yüksekliğe göredir.</summary>
        protected float K => Math.Min(1.7f, Math.Max(.76f, Y.Boy / 414f));
        protected const string Zemin = "radial-gradient(120% 90% at 70% 0,#34393f,#1a1d21 62%,#121417)";
        protected Dugum Kabuk(Dugum baslik, Dugum sag, Dugum govde, string zemin = Zemin, string cizgi = "rgba(255,255,255,.12)", float boy = 44) =>
            Dugum.Sutun(Dugum.Satir(Dugum.Satir(Dugum.Sim("so_sol", 16), Dugum.Yaz("GERİ", 14, Tip.C7, "#eef0f2").Italik().Lh(1).Ara(.3f).Tek()).Diz(Hiza.Orta).Bosluk(6).Ic(0, 12).Boy(32).Kucul(0).Zemin("rgba(255,255,255,.08)").Kose(3).Tikla(Geri).Ad("geri"), baslik, new Dugum().Esne(), sag).Diz(Hiza.Orta).Bosluk(12).Boy(boy).Kucul(0).KenarA(1, cizgi), govde.Esne().BoyAz(0))
                .Ic(Y.GU, 10 + Y.GR, Y.GA, 10 + Y.GS).Mutlak(0, 0, 0, 0).Zemin(zemin);
        protected Dugum Baslik(string s) => Dugum.Yaz(s, 21, Tip.C7, "#eef0f2").Italik().Lh(1.1f).Ara(.4f).Tek();
        /// <summary>3B önizleme varsa sahne, yoksa verilen küçük resim.</summary>
        protected Dugum Onizle(string kimlik, float en, float boy, Func<Dugum> resim)
        {
            var o = O.Uygulama.Onizleme; if (o == null || !o.Var(kimlik)) return Dugum.Satir(resim()).Ortala().En(en).Boy(boy);
            return new Dugum().En(en).Boy(boy).Sahne(kimlik).AyriCanvas().Cek(c => o.Dondur(kimlik, c.dx, c.dy)).Ad("onizleme");
        }
        protected static string Iki(int n) => n.ToString("00");
        /// <summary>"3 gün 04:05:06".</summary>
        protected static string Sayac(double ms) { long s = (long)Math.Max(0, Math.Floor(ms / 1000)), g = s / 86400; return (g > 0 ? g + " gün " : "") + Iki((int)(s % 86400 / 3600)) + ":" + Iki((int)(s % 3600 / 60)) + ":" + Iki((int)(s % 60)); }
    }
}
