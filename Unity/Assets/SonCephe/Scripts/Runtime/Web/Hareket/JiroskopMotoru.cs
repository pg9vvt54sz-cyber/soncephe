using System;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Jiroskop matematiği (web/jiroskop.js). Dönüş hızı derece/sn, cihaz ekseninde: +X sağ, +Y yukarı, +Z ekrandan dışarı. Yerçekimi vektörü yatık tutuşta gerçek düşey ekseni verir.
    /// Unity'nin eksenleri her aygıtta aynı olduğu için web'deki tarayıcıya göre eksen sırası tahmini burada yoktur.
    /// </summary>
    public sealed class JiroskopMotoru
    {
        double f0, f1, isin = .12;
        public double yaw, pitch;
        /// <summary>Açılınca ilk 0,12 sn yok sayılır: ani sıçrama olmaz.</summary>
        public void Sifirla() { f0 = f1 = 0; isin = .12; yaw = pitch = 0; }
        static double Olu(double v) { double m = Math.Abs(v); return m < .35 ? 0 : m < 1.2 ? v * (m - .35) / .85 : v; }

        /// <summary>aci: ekran açısı (0/90/180/270). Sonuç derece/sn: yaw + sola, pitch + yukarı.</summary>
        public void Adim(double wx, double wy, double wz, bool gVar, double gx, double gy, double gz, int aci, double dt)
        {
            double sx = 1, sy = 0, ux = 0, uy = 1; if (aci == 90) { sx = 0; sy = -1; ux = 1; uy = 0; } else if (aci == 270) { sx = 0; sy = 1; ux = -1; uy = 0; } else if (aci == 180) { sx = -1; uy = -1; }
            double wu = wx * ux + wy * uy, p = wx * sx + wy * sy, y = wu;
            // telefon yatık tutuluyorsa sağa sola dönüş ekran normalinde de görünür: gerçek düşey eksene izdüşür
            if (gVar && gx * gx + gy * gy + gz * gz > 16)
            {
                double a = gx * ux + gy * uy, b = gz, L = HM.Boy(a, b);
                if (L > 3) { a /= L; b /= L; double s = Math.Abs(a) > .35 ? HM.Isaret(a) : b != 0 ? HM.Isaret(b) : 1; a *= s; b *= s; y = wu * a + wz * b; }
            }
            if (isin > 0) { isin -= dt; yaw = pitch = 0; return; }
            f0 += (Olu(y) - f0) * .65; f1 += (Olu(p) - f1) * .65; yaw = f0; pitch = f1;
        }
    }
}
