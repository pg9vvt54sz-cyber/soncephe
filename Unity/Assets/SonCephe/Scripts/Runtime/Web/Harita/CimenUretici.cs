using System;
using System.Collections.Generic;

namespace SonCephe.Web.Harita
{
    /// <summary>Karayel Adası'nın çimeni: buyuk.js cimKare ile aynı rastgele sayılardan aynı yerler; hangi adayın kaldığı hazır haritadan okunur (motor bağımsız; mantik/CimenTesti.cs web çıktısıyla karşılaştırır).</summary>
    public static class CimenUretici
    {
        public const int Boy = 14, Aday = 248;
        /// <summary>Kare (i, j): x, z, yön, ölçek, tür (1 çimen, 2 buğday, 3 yeşil tarla) eklenir. bas, n: haritanın ilk karesi ve kare sayısı.</summary>
        public static void Uret(int i, int j, int bas, int n, byte[] cm, List<double> o)
        {
            if (i < bas || j < bas || i >= bas + n || j >= bas + n) return; int no = ((j - bas) * n + i - bas) * Aday; var r = new WebSayi.Zar(unchecked((uint)(long)(WebSayi.Kar(i, j, 61) * 4e9)));
            for (int k = 0; k < Aday; k++, no++)
            {
                double x = i * Boy + r.Sonraki() * Boy, z = j * Boy + r.Sonraki() * Boy, s = r.Sonraki(), y = r.Sonraki(); r.Sonraki(); int v = cm[no >> 2] >> (no & 3) * 2 & 3; if (v == 0) continue;
                o.Add(x); o.Add(z); o.Add(y * 6.28); o.Add((.5 + s * .5) * (v > 1 ? 1.35 : 1)); o.Add(v);
            }
        }
    }
}
