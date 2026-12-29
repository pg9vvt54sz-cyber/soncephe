using System;

namespace SonCephe.Web.Harita
{
    /// <summary>Web'in rastgelelik ve yuvarlama kuralları (arazi.mjs kar/rasgele). Ağaç, taş, ot ve bina yerleri buradan çıkar: sonuç tarayıcıyla bit bit aynı olmalıdır.</summary>
    public static class WebSayi
    {
        public static int Imul(int a, int b) => unchecked(a * b);
        /// <summary>JS'in "x | 0" işlemi: sıfıra doğru keser, 32 bite sarar.</summary>
        public static int Tam(double v) => double.IsNaN(v) || double.IsInfinity(v) ? 0 : unchecked((int)(long)v);
        public static int Sag(int h, int n) => (int)((uint)h >> n);
        public static double Kis(double v, double a, double b) => v < a ? a : v > b ? b : v;

        /// <summary>maki56.js'in kendi karması: arazi.js'inkinden son iki adımı eksiktir.</summary>
        public static double KarMaki(int i, int j, int t) { unchecked { int h = i * 374761393 ^ j * 668265263 ^ t * 1274126177; h = (h ^ Sag(h, 13)) * 1103515245; h ^= Sag(h, 16); return (uint)h / 4294967296.0; } }

        public static double Kar(double x, double z, double s)
        {
            unchecked
            {
                int h = Tam(x) * 374761393 ^ Tam(z) * 668265263 ^ Tam(s) * 1274126177;
                h = (h ^ Sag(h, 13)) * 1103515245;
                h ^= Sag(h, 16);
                h *= (int)2246822519;
                return (uint)(h ^ Sag(h, 15)) / 4294967296.0;
            }
        }

        /// <summary>rasgele(tohum): mulberry32.</summary>
        public struct Zar
        {
            int _a;
            public Zar(uint tohum) { _a = tohum == 0 ? 1 : unchecked((int)tohum); }
            public double Sonraki()
            {
                unchecked
                {
                    _a += 0x6D2B79F5;
                    int t = (_a ^ Sag(_a, 15)) * (1 | _a);
                    t = t + (t ^ Sag(t, 7)) * (61 | t) ^ t;
                    return (uint)(t ^ Sag(t, 14)) / 4294967296.0;
                }
            }
        }
    }
}
