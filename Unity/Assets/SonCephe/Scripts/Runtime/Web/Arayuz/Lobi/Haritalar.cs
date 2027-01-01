namespace SonCephe.Web.Arayuz
{
    /// <summary>Harita kartlarının yazıları (web/haritalar.js).</summary>
    public sealed class HaritaBilgi
    {
        public string Anahtar, Ad, Boy, Kisa, Gorsel, Kart, Yukleme, Grup; public bool Arena;
        /// <summary>Girmeden önce cihazda olması gereken içerik birimleri.</summary>
        public string[] Birimler = new string[0];

        /// <summary>Oyundaki haritalar. Karayel Adası, Kum Kale (8v8), Ambar ve Eğitim Alanı kaldırıldı.</summary>
        public static readonly HaritaBilgi[] Hepsi = {
            new HaritaBilgi { Anahtar = "canakkale", Grup = "klasik", Ad = "Çanakkale", Boy = "2 × 2 km", Kisa = "52 oyuncu · yaklaşık 33 dakika · siperler, yeraltı tünelleri, tanklar", Birimler = new[] { "Arac", "Harita_Canakkale" } } };
        HaritaBilgi() { }
        static HaritaBilgi() { foreach (var h in Hepsi) { h.Gorsel = "Arayuz/Kart/harita_" + h.Anahtar; h.Kart = "Arayuz/Lobi/lobi_harita_" + h.Anahtar; h.Yukleme = "yerel:yuk_" + h.Anahtar; } }
        /// <summary>Bilinmeyen ad Çanakkale sayılır.</summary>
        public static HaritaBilgi Al(string k) { foreach (var h in Hepsi) if (h.Anahtar == k) return h; return Hepsi[0]; }
        /// <summary>Eski maç kayıtlarındaki haritalar dahil ad.</summary>
        public static string AdBul(string k) { foreach (var h in Hepsi) if (h.Anahtar == k) return h.Ad; return k == "ada" ? "Karayel Adası" : k == "arena" ? "Kum Kale" : k == "ambar" ? "Ambar" : k == "sehir" ? "Yıkık Şehir" : k == "vadi" ? "Yeşil Vadi" : k ?? ""; }
    }
}
