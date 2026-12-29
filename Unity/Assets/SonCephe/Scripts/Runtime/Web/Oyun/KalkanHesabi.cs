using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Oyun
{
    /// <summary>Karargâh kubbesinin geometrisi (web/kale56ui.js KL56, sunucudaki hesabın aynısı): kapalıyken kişi, araç, mermi ve bomba giremez. Web koordinatı; motor bağımsız.</summary>
    public sealed class KalkanHesabi
    {
        public readonly double X, Y, Z, R; /// <summary>Kubbe duruyor.</summary>
        public bool Kapali; /// <summary>Yerel oyuncu havada: yüzeyden kayarak iner.</summary>
        public bool Havada; public double Dt = .016;
        public KalkanHesabi(double x, double y, double z, double r) { X = x; Y = y; Z = z; R = r; }

        /// <summary>Işının kubbeyi ilk kestiği uzaklık. Kısa ışınlar (kamera) sayılmaz.</summary>
        public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en)
        {
            if (!Kapali || en < 14) return en; double a = ox - X, b = oy - Y, c = oz - Z, q = a * dx + b * dy + c * dz, k = a * a + b * b + c * c - R * R; if (k > 0 && q > 0) return en;
            double s = q * q - k; if (s < 0) return en; double w = Math.Sqrt(s), t = k > 0 ? -q - w : -q + w; return t >= 0 && t < en ? t : en;
        }
        /// <summary>Yürüyen kişiyi ve aracı kubbenin dışına kaydırır.</summary>
        public void It(Nokta p, double r, double y, bool ben)
        {
            if (!Kapali || p.z > 5000) return; double h = Math.Max(0, y - Y); if (h >= R) return; double a = p.x - X, b = p.z - Z, L = Math.Sqrt(a * a + b * b), k = Math.Sqrt(R * R - h * h) + Math.Min(r, .6); if (L >= k) return;
            if (ben && Havada) { double yeni = Math.Min(k, L + 15 * Dt), kx = L > .05 ? a / L : 1, kz = L > .05 ? b / L : 0; p.x = X + kx * yeni; p.z = Z + kz * yeni; p.y = Math.Max(p.y, Y + Math.Sqrt(Math.Max(0, R * R - yeni * yeni))); return; }
            if (L < .01) { p.x = X + k; return; } p.x = X + a / L * k; p.z = Z + b / L * k;
        }
        /// <summary>Bomba yüzeyden seker. Dönen: değdi.</summary>
        public bool Sek(ref double x, ref double y, ref double z, ref double vx, ref double vy, ref double vz)
        {
            if (!Kapali || z > 5000) return false; double a = x - X, b = y - Y, c = z - Z, L = Math.Sqrt(a * a + b * b + c * c); if (L >= R) return false; if (L == 0) L = 1; double nx = a / L, ny = b / L, nz = c / L, k = R + .05, q = vx * nx + vy * ny + vz * nz;
            x = X + nx * k; y = Y + ny * k; z = Z + nz * k; if (q < 0) { vx = (vx - 1.45 * q * nx) * .8; vy = (vy - 1.45 * q * ny) * .8; vz = (vz - 1.45 * q * nz) * .8; } return true;
        }
    }
}
