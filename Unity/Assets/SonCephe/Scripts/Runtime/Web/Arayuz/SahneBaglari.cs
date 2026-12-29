namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// 3B sahnelerin ekranlara bağlandığı yer. Sahne bileşeni açılınca kendini buraya yazar, kapanınca siler; ekranlar önce uygulamanın verdiğine, yoksa buradakine bakar.
    /// Böylece uygulama akışı 3B sahneyi tanımak zorunda kalmaz ve sahnesiz de çalışır.
    /// </summary>
    public static class SahneBaglari
    {
        public static ILobiSahne Lobi; public static IVitrinSahne Vitrin; public static IGarajSahne Garaj; public static IOnizleme Onizleme;
        /// <summary>Garaj ya da tam ekran önizleme gibi kendi kamerası olan bir sahne açık: lobi çizilmese de 3B kare hızı düşürülmez.</summary>
        public static bool BaskaSahne => BaskaSayisi > 0; public static int BaskaSayisi;
        /// <summary>Oyun yeniden başlarken (Editor'de alan yenilenmeden) eski kayıtlar silinir.</summary>
        public static void Sifirla() { Lobi = null; Vitrin = null; Garaj = null; Onizleme = null; BaskaSayisi = 0; }
    }

    public sealed partial class Oturum
    {
        public ILobiSahne LobiSahne { get { var s = Uygulama.Sahne; return s != null ? s : SahneBaglari.Lobi; } }
        public IVitrinSahne Vitrin { get { var s = Uygulama.Vitrin; return s != null ? s : SahneBaglari.Vitrin; } }
        public IGarajSahne Garaj { get { var s = Uygulama.Garaj; return s != null ? s : SahneBaglari.Garaj; } }
        public IOnizleme Onizleme { get { var s = Uygulama.Onizleme; return s != null ? s : SahneBaglari.Onizleme; } }
    }
}
