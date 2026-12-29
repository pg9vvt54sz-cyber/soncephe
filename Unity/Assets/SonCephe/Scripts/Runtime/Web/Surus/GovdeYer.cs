using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Araç gövdesi ve yer (web/takla145.js): dört teker ayrı yere basar, gövdenin altı toprağa ve küçük taşa değmez, araç hiçbir durumda devrilmez.
    /// </summary>
    public sealed class GovdeYer
    {
        /// <summary>Bu yükseklik + 0,3 m'ye kadar olan engelin üstünden geçilir; en çok eğim (radyan) ve eğilme hızı.</summary>
        public const double Tirman = .35, EgX = .42, EgZ = .30, EgHiz = 1.4;
        static readonly double TX = Math.Tan(EgX), TZ = Math.Tan(EgZ);
        readonly ISurusDunyasi d; readonly List<SurusTasi> L = new List<SurusTasi>(16);
        // son ölçüm: gövde yüksekliği, öne/yana eğim, teker yükseklikleri
        public double hy, eg, yan, ex, ez; public readonly double[] w = new double[4];
        static readonly double[] _alt = new double[14];
        public GovdeYer(ISurusDunyasi dunya) { d = dunya; }

        double Kutu(double x, double z, double y) => d.KutuUstu(x, z, y + .2);
        static double TasY(List<SurusTasi> L, double x, double z)
        {
            double g = -99; for (int i = 0; i < L.Count; i++) { var t = L[i]; double u = HM.Boy(x - t.x, z - t.z), r = t.r; if (u > r + .55) continue; double k = HM.Kis((r + .55 - u) / (r * .45 + .55), 0, 1), h = t.alt + (t.ust - t.alt) * k * k * (3 - 2 * k); if (h > g) g = h; }
            return g;
        }
        double Yer(double X, double Z, double y) => Math.Max(Math.Max(d.Zemin(X, Z, y), Kutu(X, Z, y)), L.Count > 0 ? TasY(L, X, Z) : -99);

        public void Zemin(AracDurum v, double x, double z, double y)
        {
            var o = v.olcu; double s = Math.Sin(v.yaw), c = Math.Cos(v.yaw), b = o.taban / 2, e = o.wid * .42; L.Clear(); d.Taslar(x, z, o.len / 2 + 1.6, L); for (int i = L.Count - 1; i >= 0; i--) if (L[i].ust > y + Tirman + .5) L.RemoveAt(i);
            w[0] = Yer(x + s * b + c * e, z + c * b - s * e, y); w[1] = Yer(x + s * b - c * e, z + c * b + s * e, y); w[2] = Yer(x - s * b + c * e, z - c * b - s * e, y); w[3] = Yer(x - s * b - c * e, z - c * b + s * e, y);
            double on = (w[0] + w[1]) / 2, ark = (w[2] + w[3]) / 2, sol = (w[0] + w[2]) / 2, sag = (w[1] + w[3]) / 2; ex = HM.Kis((on - ark) / o.taban, -TX, TX); ez = HM.Kis((sol - sag) / (2 * e), -TZ, TZ);
            double m = (on + ark) / 2 + Math.Max(0, Math.Max(Math.Abs(on - ark) / 2 - TX * b, Math.Abs(sol - sag) / 2 - TZ * e)), ac = Math.Max(.06, o.alt - .03), k = 0; // eğim sınırdayken yüksekteki teker gömülmez
            // gövdenin altı: orta hat, tamponlar ve yanlar; altta kalan taş
            var n = _alt; n[0] = 0; n[1] = 0; n[2] = 0; n[3] = o.len * .46; n[4] = 0; n[5] = -o.len * .46; n[6] = 0; n[7] = b * .5; n[8] = 0; n[9] = -b * .5; n[10] = o.hx * .9; n[11] = 0; n[12] = -o.hx * .9; n[13] = 0;
            for (int i = 0; i < 14; i += 2) { double lx = n[i], lz = n[i + 1], X = x + s * lz + c * lx, U = z + c * lz - s * lx, g = Math.Max(d.Zemin(X, U, y), Kutu(X, U, y)); k = Math.Max(k, g - (m + lz * ex + lx * ez) - ac); }
            for (int i = 0; i < L.Count; i++)
            {
                var t = L[i]; double dx = t.x - x, dz = t.z - z, lz = dx * s + dz * c, lx = dx * c - dz * s, uz = Math.Max(0, Math.Abs(lz) - o.len / 2), ux = Math.Max(0, Math.Abs(lx) - o.hx), u = HM.Boy(ux, uz); if (u > t.r + .3) continue;
                double q = HM.Kis((t.r + .3 - u) / (t.r * .5 + .3), 0, 1); k = Math.Max(k, (t.ust - (m + HM.Kis(lz, -o.len / 2, o.len / 2) * ex + HM.Kis(lx, -o.hx, o.hx) * ez) - ac) * q * q * (3 - 2 * q));
            }
            hy = m + Math.Min(.6, Math.Max(0, k)); eg = -Math.Atan(ex); yan = Math.Atan(ez);
        }

        /// <summary>Asılı tekerler: her biri kendi yerine iner ya da kalkar. zemin yoksa (havada) sarkar.</summary>
        public void Teker(AracDurum v, double dt, bool zeminVar)
        {
            var T = v.olcu.tek; if (T.Length != 4) return; double k = v.olcu.olcek;
            for (int j = 0; j < 4; j++) { double X = T[j][0] * k, U = T[j][2] * k; int i = (U > 0 ? 0 : 2) + (X > 0 ? 0 : 1); double h = zeminVar ? HM.Kis((w[i] - (v.pos.y + U * ex + X * ez)) / k, -.13, .10) : -.11; v.tekSus[j] += (h - v.tekSus[j]) * Math.Min(1, dt * 18); }
        }

        static double Don(double e, double h, double k, double m) => e + HM.Kis((h - e) * k, -m, m);
        /// <summary>Gövdeyi eğime yatırır: öne/arkaya en çok 24°, yana en çok 17°, saniyede en çok 80°.</summary>
        public static void Egil(AracDurum v, double dt, double x, double z, double kx)
        {
            double m = EgHiz * dt, k = Math.Min(1, dt * kx); v.zx = Don(HM.Kis(v.zx, -EgX, EgX), HM.Kis(x, -EgX, EgX), k, m); v.zz = Don(HM.Kis(v.zz, -EgZ, EgZ), HM.Kis(z, -EgZ, EgZ), k, m);
        }
    }
}
