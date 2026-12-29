using System;

namespace SonCephe.Web.Savas
{
    /// <summary>Tohumlu rastgele (web/ganimet.js tohumla): aynı tohum sunucuda, web'de ve burada aynı sayıları verir.</summary>
    public sealed class WebRastgele
    {
        int _a;
        public WebRastgele(uint tohum) { _a = unchecked((int)tohum); }
        /// <summary>JavaScript sayısından tohum (t >>> 0).</summary>
        public WebRastgele(long tohum) { _a = unchecked((int)tohum); }

        /// <summary>[0, 1) arası sayı.</summary>
        public double Al()
        {
            unchecked
            {
                _a += 0x6d2b79f5;
                int q = (_a ^ (int)((uint)_a >> 15)) * (1 | _a);
                q = (q + (q ^ (int)((uint)q >> 7)) * (61 | q)) ^ q;
                return (uint)(q ^ (int)((uint)q >> 14)) / 4294967296.0;
            }
        }
        public string Sec(string[] l) => l[(int)(Al() * l.Length)];
        /// <summary>Uçlar dahil tam sayı.</summary>
        public int Arasi(int a, int b) => a + (int)Math.Floor(Al() * (b - a + 1));
    }
}
