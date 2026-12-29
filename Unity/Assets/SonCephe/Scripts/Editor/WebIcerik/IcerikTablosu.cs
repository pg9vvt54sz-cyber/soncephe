using System;
using System.Collections.Generic;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Hangi içerik hangi indirme birimine girer, uygulamayla mı gelir sonradan mı iner: tek tablo.
    /// Uzak adres ayarlanmamışsa (SC_ICERIK_ADRES boş) "Uzak" satırlar da uygulamanın içine girer ve oyun eksiksiz çalışır.
    /// Birimler web oyunundaki paketler.js PAKET ile aynı mantıktadır: temel oyun, araçlar ve büyük haritalar ayrı iner.
    /// </summary>
    public static class IcerikTablosu
    {
        public enum Yer { Yerel, Uzak }
        /// <summary>Birlikte: tek paket. Ayri: dosya başına paket (yalnız değişen kostüm iner). Kova: ada göre sabit dağıtılmış birkaç paket.</summary>
        public enum Paketleme { Birlikte, Ayri, Kova }

        public sealed class Satir
        {
            public readonly string klasor, birim; public readonly Paketleme paket; public readonly Yer yer; public readonly int kova;
            public Satir(string klasor, string birim, Paketleme paket, Yer yer = Yer.Yerel, int kova = 1) { this.klasor = klasor; this.birim = birim; this.paket = paket; this.yer = yer; this.kova = kova; }
        }

        /// <summary>Art/Web altındaki klasörler.</summary>
        public static readonly Satir[] Klasorler =
        {
            new Satir("Karakter", "Karakter", Paketleme.Ayri),
            new Satir("Kostum", "Kostum", Paketleme.Ayri),
            new Satir("Aksesuar", "Kostum", Paketleme.Kova, Yer.Yerel, 4),
            new Satir("Silah", "Silah", Paketleme.Ayri),
            new Satir("Esya", "Silah", Paketleme.Kova, Yer.Yerel, 2),
            new Satir("Malzeme", "Silah", Paketleme.Birlikte),
            new Satir("Desen", "Desen", Paketleme.Kova, Yer.Yerel, 16),
            new Satir("Klip", "Klip", Paketleme.Ayri),
            new Satir("Ses", "Ses", Paketleme.Kova, Yer.Yerel, 8),
            new Satir("Muzik", "Ses", Paketleme.Ayri),
            new Satir("Veri", "Veri", Paketleme.Birlikte),
            new Satir("Rp", "Rp", Paketleme.Kova, Yer.Yerel, 4),
            new Satir("Efekt", "Efekt", Paketleme.Birlikte),
            new Satir("Arayuz", "Arayuz", Paketleme.Kova, Yer.Yerel, 8),
            new Satir("Arac", "Arac", Paketleme.Ayri, Yer.Uzak),
            new Satir("Harita", "Harita", Paketleme.Birlikte),
            new Satir("Agir", "Agir", Paketleme.Birlikte),   // havan, obüs, top ve bombalar
            new Satir("Ucus", "Ucus", Paketleme.Birlikte),   // bekleme alanı
        };

        public sealed class Harita
        {
            public readonly string ad, birim; public readonly Yer yer; public readonly string[] bag;
            public Harita(string ad, Yer yer, params string[] bag) { this.ad = ad; birim = "Harita_" + char.ToUpperInvariant(ad[0]) + ad.Substring(1); this.yer = yer; this.bag = bag; }
        }

        /// <summary>
        /// Harita dosyaları (Harita/&lt;ad&gt;*, Veri/harita_&lt;ad&gt;*). paketler.js: arena dışındaki haritalar araç paketini de ister; ambar ve eğitim küçüktür, uygulamayla gelir.
        /// Küçük harita resimleri (mini_*) seçim ekranı için hep uygulamadadır.
        /// </summary>
        public static readonly Harita[] Haritalar =
        {
            new Harita("arena", Yer.Yerel), new Harita("ambar", Yer.Yerel), new Harita("egitim", Yer.Yerel),
            new Harita("canakkale", Yer.Uzak, "Arac"), new Harita("ada", Yer.Uzak, "Arac"),
        };

        /// <summary>Yalnız uzak birimlerin paylaştığı kaynaklar burada toplanır; onları kullanan birimle birlikte iner.</summary>
        public const string UzakOrtak = "UzakOrtak";
        /// <summary>Birden çok birimin paylaştığı kaynaklar ve shader'lar; hep uygulamayla gelir.</summary>
        public const string Ortak = "Ortak";

        public static bool Uzak(string birim)
        {
            if (birim == UzakOrtak) return true;
            foreach (var h in Haritalar) if (h.birim == birim) return h.yer == Yer.Uzak;
            foreach (var s in Klasorler) if (s.birim == birim) return s.yer == Yer.Uzak;
            return false;
        }

        /// <summary>
        /// Art/Web'e göre yolun birimi ve paketi ("Kostum/buzperisi.prefab" → Kostum, "buzperisi"). Dokular null döner: kullanana göre yerleşir.
        /// Tabloda olmayan klasör kendi adıyla tek yerel pakettir; bilinmeyen=true.
        /// </summary>
        public static (string birim, string paket)? Bul(string yol, out bool bilinmeyen)
        {
            bilinmeyen = false;
            int i = yol.IndexOf('/'); if (i < 0) { bilinmeyen = true; return ("Diger", "diger"); }
            string k = yol.Substring(0, i), ad = Uzantisiz(yol.Substring(i + 1));
            if (k == "Dokular") return null;
            string h = k == "Harita" ? ad : k == "Veri" && ad.StartsWith("harita_", StringComparison.Ordinal) ? ad.Substring(7) : null;
            if (h != null) foreach (var x in Haritalar)
                if (h.StartsWith(x.ad, StringComparison.OrdinalIgnoreCase) && (h.Length == x.ad.Length || !char.IsLetterOrDigit(h[x.ad.Length]))) return (x.birim, Etiket(x.birim));
            foreach (var s in Klasorler)
            {
                if (s.klasor != k) continue;
                switch (s.paket)
                {
                    case Paketleme.Birlikte: return (s.birim, Etiket(s.birim));
                    case Paketleme.Ayri: return (s.birim, Etiket(s.klasor + "_" + ad));
                    default: return (s.birim, Etiket(s.klasor) + "_" + Kova(ad, s.kova));
                }
            }
            bilinmeyen = true; return (Birim(k), Etiket(k));
        }

        public static string Uzantisiz(string y) { int n = y.LastIndexOf('.'), b = y.LastIndexOf('/'); return n > b + 1 ? y.Substring(0, n) : y; }

        /// <summary>Paket (dosya) adı: küçük harf, rakam, alt çizgi. Türkçe harfler sadeleşir.</summary>
        public static string Etiket(string s)
        {
            var c = s.ToLowerInvariant().ToCharArray();
            for (int i = 0; i < c.Length; i++)
            {
                int k = "çğıöşüâîû".IndexOf(c[i]);
                if (k >= 0) c[i] = "cgiosuaiu"[k]; else if (!(c[i] >= 'a' && c[i] <= 'z' || c[i] >= '0' && c[i] <= '9')) c[i] = '_';
            }
            return new string(c);
        }

        static string Birim(string s) { var e = Etiket(s); return char.ToUpperInvariant(e[0]) + e.Substring(1); }

        /// <summary>Ada bağlı, makineden bağımsız sabit kova (FNV-1a): yeni dosya eklenince öbürlerinin paketi değişmez.</summary>
        public static int Kova(string ad, int n)
        {
            uint h = 2166136261; foreach (char c in ad) { h ^= c; h *= 16777619; }
            return (int)((h ^ h >> 15) % (uint)Math.Max(1, n));
        }

        public static string GrupAdi(string birim) => "SC_" + birim;
    }
}
