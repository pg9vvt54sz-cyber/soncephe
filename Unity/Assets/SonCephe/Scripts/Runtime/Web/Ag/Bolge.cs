using System;
using System.Collections.Generic;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Daralan güvenli bölge (web/bolge.js, sunucu/bolge.mjs). Bütün daireler maçın tohumundan ve maç saatinden çıkar, ayrıca ileti gerekmez.
    /// Konumlar web eksenindedir; Unity için <see cref="BolgeAni"/> içindeki Unity alanları kullanılır.
    /// </summary>
    public sealed class Bolge
    {
        // [daralma başlangıcı, daralma süresi, yeni yarıçap, dışarıda saniyede can]
        static readonly double[][] Canakkale = { new double[] { 540, 260, 1050, 0.3 }, new double[] { 880, 150, 620, 0.7 }, new double[] { 1110, 110, 350, 1.2 }, new double[] { 1290, 95, 190, 2.2 }, new double[] { 1455, 85, 100, 3.5 }, new double[] { 1605, 70, 50, 5.5 }, new double[] { 1740, 60, 22, 8.5 }, new double[] { 1890, 80, 0.1, 12 } };
        static readonly double[][] Ada = { new double[] { 420, 230, 1050, 0.3 }, new double[] { 760, 150, 620, 0.7 }, new double[] { 1000, 110, 350, 1.4 }, new double[] { 1190, 90, 190, 2.6 }, new double[] { 1350, 70, 95, 4.5 }, new double[] { 1480, 60, 42, 7 }, new double[] { 1595, 50, 16, 10 }, new double[] { 1690, 50, 0.1, 12 } };

        // son alanın bittiği yerler [x, z, yarıçap] (BITIS.canakkale): her maç biri, tohuma göre eşit olasılıkla
        static readonly double[][] Bitis = { new double[] { 400, -235, 150 }, new double[] { -560, 310, 190 }, new double[] { -500, -310, 190 }, new double[] { 620, -30, 120 }, new double[] { -60, 40, 110 }, new double[] { 640, 500, 120 }, new double[] { 90, -560, 210 }, new double[] { 1150, -1275, 190 }, new double[] { 1400, -1232, 90 }, new double[] { 1745, -330, 110 }, new double[] { 400, 1610, 140 }, new double[] { -1440, -230, 220 }, new double[] { -1280, 880, 130 }, new double[] { -480, 1240, 130 }, new double[] { -1150, -1270, 170 } };

        readonly double[][] asama;
        readonly List<(double x, double z, double r)> C = new List<(double, double, double)>();

        public static bool Var(string harita) => harita == "canakkale" || harita == "ada";

        /// <summary>mulberry32: web/ganimet.js tohumla.</summary>
        public static Func<double> Tohumla(uint t)
        {
            uint a = t;
            return () =>
            {
                unchecked
                {
                    a += 0x6D2B79F5;
                    uint q = (a ^ a >> 15) * (1 | a);
                    q = q + (q ^ q >> 7) * (61 | q) ^ q;
                    return (q ^ q >> 14) / 4294967296.0;
                }
            };
        }

        /// <param name="X">Haritanın yarı genişliği (web/haritalar.js X, Z).</param>
        /// <param name="kara">Web ekseninde (x, z) karada mı: dairelerin ortası hep karada kalır. Sunucuyla aynı sonucu vermelidir.</param>
        public Bolge(string harita, uint tohum, double X, double Z, Func<double, double, bool> kara)
        {
            if (!Var(harita)) throw new ArgumentException("bölgesi olmayan harita: " + harita);
            asama = harita == "ada" ? Ada : Canakkale;
            var R = Tohumla(tohum ^ 0x5bd1e995);
            C.Add((0, 0, Math.Sqrt(X * X + Z * Z) + 12));
            if (harita == "canakkale") { Bitisli(R, X, Z, kara); return; }
            for (int i = 0; i < asama.Length; i++)
            {
                double r = asama[i][2], nx = 0, nz = 0;
                var o = C[i];
                for (int t = 0; t < (kara != null ? 60 : 1); t++)
                {
                    double a = R() * 6.283185, k = Math.Sqrt(R()), d = (o.r - r) * 0.85 * k;
                    if (i == 0) { nx = Math.Cos(a) * k * Math.Max(X * .4, X - r * .72); nz = Math.Sin(a) * k * Math.Max(Z * .4, Z - r * .72); }
                    else { nx = Kis(o.x + Math.Cos(a) * d, X - 95); nz = Kis(o.z + Math.Sin(a) * d, Z - 95); }
                    if (kara == null || kara(nx, nz)) break;
                }
                C.Add((nx, nz, r));
            }
        }
        // bolgeKur'un S'li kolu: rastgele sayı sırası web ile aynı kalmalıdır
        void Bitisli(Func<double> R, double X, double Z, Func<double, double, bool> kara)
        {
            bool Icinde(double x, double z) => Math.Abs(x) < X - 95 && Math.Abs(z) < Z - 95;
            bool Kara(double x, double z) { if (kara == null) return true; for (int i = 0; i < 6; i++) if (!kara(x + Math.Cos(i * 1.0472) * 45, z + Math.Sin(i * 1.0472) * 45)) return false; return kara(x, z); } // çevresi de kara olsun
            var b = Bitis[Math.Min(Bitis.Length - 1, (int)Math.Floor(R() * Bitis.Length))]; double sx = b[0], sz = b[1];
            for (int t = 0; t < 30; t++) { double a = R() * 6.283185, k = Math.Sqrt(R()) * b[2] * .8, x = b[0] + Math.Cos(a) * k, z = b[1] + Math.Sin(a) * k; if (Icinde(x, z) && Kara(x, z)) { sx = x; sz = z; break; } }
            for (int i = 0; i < asama.Length; i++)
            {
                double r = asama[i][2]; var o = C[i]; double P = r * .7, D = i > 0 ? o.r - r : 0, ux = sx - o.x, uz = sz - o.z, L = Uzunluk(ux, uz); if (L == 0) L = 1; if (r < 1) { C.Add((sx, sz, r)); continue; }
                bool var = false; double nx = 0, nz = 0;
                for (int t = 0; t < 60 && !var; t++)
                {
                    double a = R() * 6.283185, k = Math.Sqrt(R()); nx = i > 0 ? o.x + Math.Cos(a) * D * k : sx + Math.Cos(a) * P * k; nz = i > 0 ? o.z + Math.Sin(a) * D * k : sz + Math.Sin(a) * P * k;
                    var = Uzunluk(nx - sx, nz - sz) <= P && Math.Abs(nx) <= X - 95 && Math.Abs(nz) <= Z - 95 && (kara == null || kara(nx, nz));
                }
                double m = Math.Min(L, D); C.Add(var ? (nx, nz, r) : (o.x + ux / L * m, o.z + uz / L * m, r));
            }
        }
        static double Uzunluk(double x, double z) => Math.Sqrt(x * x + z * z);
        static double Kis(double v, double e) => Math.Max(-e, Math.Min(e, v));

        /// <param name="t">Uçağa binildiğinden beri geçen saniye (<see cref="Mac.SavasSn"/>).</param>
        public BolgeAni An(double t)
        {
            int i = 0;
            while (i < asama.Length && t >= asama[i][0] + asama[i][1]) i++;
            var s = C[i];
            var y = C[Math.Min(i + 1, C.Count - 1)];
            var A = i < asama.Length ? asama[i] : null;
            double k = A != null ? Math.Max(0, Math.Min(1, (t - A[0]) / A[1])) : 1;
            bool dar = A != null && t >= A[0];
            return new BolgeAni
            {
                Asama = i, Daraliyor = dar, X = s.x + (y.x - s.x) * k, Z = s.z + (y.z - s.z) * k, R = s.r + (y.r - s.r) * k, SiradakiX = y.x, SiradakiZ = y.z, SiradakiR = y.r,
                Kalan = A != null ? Math.Max(0, dar ? A[0] + A[1] - t : A[0] - t) : 0, Hasar = i > 0 || dar ? asama[Math.Min(i, asama.Length - 1)][3] : 0, Belli = t >= asama[0][0], Bitti = A == null
            };
        }
    }

    public struct BolgeAni
    {
        public int Asama;
        public bool Daraliyor, Bitti;
        /// <summary>İlk alan belirdi mi: ondan önce haritada gösterilmez.</summary>
        public bool Belli;
        /// <summary>Web ekseninde merkez ve yarıçap; sıradaki daire.</summary>
        public double X, Z, R, SiradakiX, SiradakiZ, SiradakiR;
        /// <summary>Daralmanın başlamasına ya da bitmesine kalan saniye.</summary>
        public double Kalan;
        /// <summary>Alan dışında saniyede can.</summary>
        public double Hasar;
        public UnityEngine.Vector3 Merkez => WebKoordinat.Nokta((float)X, 0, (float)Z);
        public UnityEngine.Vector3 SiradakiMerkez => WebKoordinat.Nokta((float)SiradakiX, 0, (float)SiradakiZ);
    }
}
