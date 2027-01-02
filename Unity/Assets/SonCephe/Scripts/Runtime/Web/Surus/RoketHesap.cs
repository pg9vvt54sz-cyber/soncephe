using System;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>Tünel ağzındaki çubuklu roketatar (web/roket1915.js). dol: 0 boş, 1 dolu, 2 dolduruluyor; t dolumun süresi, at atıştan beri.</summary>
    public sealed class Roketatar : AgirSilah
    {
        public int b = -1, dol; public double e; public float at = 99f; public double sandikY = double.NaN;
        internal override void Ciz(UnityEngine.Transform[] p) { }
        public Donusum Ray => Donusum.Yxz(x, y + RoketHesap.Pim, z, -ce, yaw + ca, 0);
        public void YerelWeb(double X, double Y, double Z, Nokta o) { double s = Math.Sin(yaw), c = Math.Cos(yaw); o.x = x + X * c + Z * s; o.y = y + Y; o.z = z - X * s + Z * c; }
    }
    /// <summary>Siper bombası sandığı.</summary>
    public sealed class BombaSandigi { public int i, n; public double x, y, z, yaw, u = 1e9; }

    /// <summary>Roketatarın sayıları ve hesabı (sunucu/roket1915.js ile aynı).</summary>
    public static class RoketHesap
    {
        const double D2 = Math.PI / 180; public const double V = 88, G = 10, Aci = 55 * D2, Az = -12 * D2, En = 32 * D2, Don = 50 * D2, Dol = 4.5, Yaricap = 6.5, Yakin = 2.8, H = 1.4, Uz = 1.1, Pim = 1.12; public const int Mermi = 30, BombaEn = 6;
        /// <summary>Kullananın, roket sandığının ve sürerken durulan yer (yerel x sol, z ileri).</summary>
        public static readonly double[] Kon = { -.34, -1.02 }, San = { -1.5, .1 }, Sur = { 0, -1.25 };
        public static void Yol(ISurusDunyasi d, Roketatar m, double a, double e, AgirMermi s)
        {
            double w = m.yaw + a, c = Math.Cos(e), dx = Math.Sin(w) * c, dy = Math.Sin(e), dz = Math.Cos(w) * c; s.g = G; s.x0 = m.x + dx * Uz; s.y0 = m.y + H + dy * Uz; s.z0 = m.z + dz * Uz; s.vx = dx * V; s.vy = dy * V; s.vz = dz * V; Varis(d, s);
        }
        public static void Varis(ISurusDunyasi d, AgirMermi s)
        {
            double ox = s.x0, oy = s.y0, oz = s.z0; for (double t = .05; t < 20; t += .05 + (t > 1 ? .04 : 0))
            {
                double x = s.x0 + s.vx * t, y = s.y0 + s.vy * t - s.g * t * t / 2, z = s.z0 + s.vz * t, ex = x - ox, ey = y - oy, ez = z - oz, L = Math.Sqrt(ex * ex + ey * ey + ez * ez), q = d.Isin(ox, oy, oz, ex / L, ey / L, ez / L, L); bool zm = y < d.Zemin(x, z, y + 2.5);
                if (q < L || zm) { double k = q < L ? q / L : 1; if (zm) { double lo = 0, hi = k; for (int i = 0; i < 5; i++) { double o = (lo + hi) / 2, Y = oy + ey * o; if (Y < d.Zemin(ox + ex * o, oz + ez * o, Y + 2.5)) hi = o; else lo = o; } k = hi; } s.T = t; s.tx = ox + ex * k; s.ty = oy + ey * k; s.tz = oz + ez * k; return; }
                ox = x; oy = y; oz = z;
            }
            s.T = 20; s.tx = ox; s.ty = oy; s.tz = oz;
        }
        /// <summary>Roketin kızağa sürülme payı: 1 kızakta, 0 yok.</summary>
        public static double Giris(Roketatar m) => m.dol == 1 ? 1 : m.dol == 2 ? HM.Yum(2.9, 3.6, m.t) : 0;
        /// <summary>Kullananın duracağı yer (yerel): nişanda kızağın solu, dolumda önce sandık, sonra kızağın arkası.</summary>
        public static void Durus(Roketatar m, out double x, out double z)
        {
            double s = Math.Sin(m.ca), c = Math.Cos(m.ca); var q = Kon; if (m.dol == 2) { double t = m.t / Dol; if (t < .34) { x = San[0] + .1; z = San[1] - .75; return; } if (t < .9) q = Sur; } x = q[0] * c + q[1] * s; z = q[1] * c - q[0] * s;
        }
    }
}
