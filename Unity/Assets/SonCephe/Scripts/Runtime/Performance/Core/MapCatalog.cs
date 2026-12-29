using System;

namespace SonCephe.Performance
{
    /// <summary>Oyunun haritaları. Yeni harita eklenince buraya ve MapOptimizationProfile.Default'a bir satır eklenir.</summary>
    public enum GameMap { Bilinmiyor = 0, Sehir = 1, Canakkale = 2, Ambar = 3, KarayelAdasi = 4, KumKale8v8 = 5 }

    /// <summary>Etkin haritanın sahne adından tanınması (saf). Büyük/küçük harf ve Türkçe harfler fark etmez.</summary>
    public static class MapCatalog
    {
        static readonly (GameMap map, string[] keys)[] s_Keys =
        {
            // özel adlar önce: "Harita_Canakkale" şehir sayılmasın
            (GameMap.Canakkale, new[] { "canakkale", "gelibolu" }),
            (GameMap.KarayelAdasi, new[] { "karayel", "adasi" }),
            (GameMap.KumKale8v8, new[] { "8v8", "kumkale", "arena" }),
            (GameMap.Ambar, new[] { "ambar" }),
            (GameMap.Sehir, new[] { "haritasoncephe", "sehir" }),
        };

        /// <summary>Harf ve rakam dışındakileri atar, Türkçe harfleri sadeleştirir.</summary>
        public static string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var b = new char[s.Length]; int n = 0;
            foreach (char c0 in s)
            {
                char c = c0;
                switch (c)
                {
                    case 'ç': case 'Ç': c = 'c'; break;
                    case 'ğ': case 'Ğ': c = 'g'; break;
                    case 'ı': case 'I': case 'İ': c = 'i'; break;
                    case 'ö': case 'Ö': c = 'o'; break;
                    case 'ş': case 'Ş': c = 's'; break;
                    case 'ü': case 'Ü': c = 'u'; break;
                    default: c = char.ToLowerInvariant(c); break;
                }
                if (char.IsLetterOrDigit(c)) b[n++] = c;
            }
            return new string(b, 0, n);
        }

        public static GameMap Detect(string sceneName)
        {
            string s = Normalize(sceneName);
            if (s.Length == 0) return GameMap.Bilinmiyor;
            foreach (var (map, keys) in s_Keys)
                foreach (var k in keys)
                    if (s.IndexOf(k, StringComparison.Ordinal) >= 0) return map;
            return GameMap.Bilinmiyor;
        }
    }
}
