namespace SonCephe.Web.Arayuz
{
    /// <summary>Harita kartlarının yazıları (web/haritalar.js).</summary>
    public sealed class HaritaBilgi
    {
        public string Anahtar, Ad, Boy, Kisa, Gorsel, Yukleme, Grup; public bool Arena, Yerel;
        /// <summary>Girmeden önce cihazda olması gereken içerik birimleri.</summary>
        public string[] Birimler = new string[0];

        public static readonly HaritaBilgi[] Hepsi = {
            new HaritaBilgi { Anahtar = "ada", Grup = "klasik", Ad = "Karayel Adası", Boy = "4 × 4 km", Kisa = "100 oyuncu · yaklaşık 29 dakika · 19 bölge, liman, askerî üs, içine girilen evler", Birimler = new[] { "Arac", "Harita_Ada" } },
            new HaritaBilgi { Anahtar = "canakkale", Grup = "klasik", Ad = "Çanakkale", Boy = "2 × 2 km", Kisa = "52 oyuncu · yaklaşık 33 dakika · siperler, yeraltı tünelleri, tanklar", Birimler = new[] { "Arac", "Harita_Canakkale" } },
            new HaritaBilgi { Anahtar = "arena", Grup = "ambar", Arena = true, Ad = "Kum Kale", Boy = "8’e 8", Kisa = "8 el, 4. elden sonra takımlar yer değiştirir · bütün silahlar ücretsiz" },
            new HaritaBilgi { Anahtar = "ambar", Grup = "ambar", Arena = true, Ad = "Ambar", Boy = "4’e 4", Kisa = "Silahlar masalarda, AWM ortada · ölen yeniden doğar · 30 öldürmeye ulaşan kazanır" },
            new HaritaBilgi { Anahtar = "egitim", Grup = "egitim", Yerel = true, Ad = "Eğitim Alanı", Boy = "Tek kişilik", Kisa = "Bütün silahlar, malzemeler ve araçlar · atış poligonu, sürüş yolu, uçak pisti", Birimler = new[] { "Arac" } } };
        HaritaBilgi() { }
        static HaritaBilgi() { foreach (var h in Hepsi) { h.Gorsel = "Arayuz/Kart/harita_" + h.Anahtar; h.Yukleme = "yerel:yuk_" + h.Anahtar; } }
        /// <summary>Bilinmeyen ad Çanakkale sayılır.</summary>
        public static HaritaBilgi Al(string k) { foreach (var h in Hepsi) if (h.Anahtar == k) return h; return Hepsi[1]; }
        /// <summary>Eski maç kayıtlarındaki haritalar dahil ad.</summary>
        public static string AdBul(string k) { foreach (var h in Hepsi) if (h.Anahtar == k) return h.Ad; return k == "sehir" ? "Yıkık Şehir" : k == "vadi" ? "Yeşil Vadi" : k ?? ""; }
    }
}
