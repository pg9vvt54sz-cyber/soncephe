using System;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Vurulabilir gövde: yeri, duruşu ve o anki iskelet noktaları. Kemik yerleri <see cref="SilahVeri.Isabet"/> sırasıyladır; konumlar Unity eksenindedir.
    /// </summary>
    public sealed class GovdeOlcu
    {
        public Vector3 konum;
        /// <summary>0 ayakta, 1 çömelik, 2 yatık. yon: Unity y açısı (derece); olcek: karakterin boy ölçeği.</summary>
        public int durus; public float yon, olcek = 1f;
        /// <summary>İskelet hesaplanmış mı; değilse duruşa göre dar kapsül kullanılır.</summary>
        public bool kemikVar;
        public Vector3 kalca, boyun; public bool boyunVar;
        /// <summary>Parça başına iki uç ve uçların bulunup bulunmadığı.</summary>
        public Vector3[] a = Array.Empty<Vector3>(), b = Array.Empty<Vector3>(); public bool[] var_ = Array.Empty<bool>();
        public void Hazirla(int n) { if (a.Length == n) return; a = new Vector3[n]; b = new Vector3[n]; var_ = new bool[n]; }
    }

    /// <summary>Merminin görünen gövdeye isabeti (web/isabet.js): ışın baş, gövde, kol ya da bacağın kendisinden geçmiyorsa vurmaz.</summary>
    public static class IsabetHesabi
    {
        /// <summary>Işın–kapsül: girişteki uzaklık; değmiyorsa -1, başlangıç içerideyse 0.</summary>
        public static double Kapsul(Vector3 o, Vector3 d, Vector3 a, Vector3 b, double r)
        {
            double bx = (double)b.x - a.x, by = (double)b.y - a.y, bz = (double)b.z - a.z, ox = (double)o.x - a.x, oy = (double)o.y - a.y, oz = (double)o.z - a.z,
                bb = bx * bx + by * by + bz * bz, bd = bx * d.x + by * d.y + bz * d.z, bo = bx * ox + by * oy + bz * oz, od = d.x * ox + d.y * oy + d.z * oz, oo = ox * ox + oy * oy + oz * oz;
            double s = bb > 1e-9 ? Math.Max(0, Math.Min(1, bo / bb)) : 0, ex = ox - bx * s, ey = oy - by * s, ez = oz - bz * s;
            if (ex * ex + ey * ey + ez * ez <= r * r) return 0;
            double A = bb - bd * bd;
            if (bb > 1e-9 && A > 1e-9)
            {
                double B = bb * od - bo * bd, C = bb * oo - bo * bo - r * r * bb, h = B * B - A * C;
                if (h >= 0) { double t = (-B - Math.Sqrt(h)) / A, y = bo + t * bd; if (y > 0 && y < bb) return t >= 0 ? t : -1; }
            }
            double en = -1;
            for (int u = 0; u < 2; u++)
            {
                double px = ox - bx * u, py = oy - by * u, pz = oz - bz * u, q = px * d.x + py * d.y + pz * d.z, h = q * q - (px * px + py * py + pz * pz - r * r);
                if (h >= 0) { double t = -q - Math.Sqrt(h); if (t >= 0 && (en < 0 || t < en)) en = t; }
            }
            return en;
        }

        /// <summary>Kendi mermimin gövdeye isabet payı (m). Oyun sahibinin istediği iki hesapta (sunucunun doğruladığı Ali ve Esma) 5 cm, 200 m'ye kadar; herkeste 0. MacSahnesi yazar.</summary>
        public static double Pay; public const double PayMenzil = 200;
        public static double HesapPayi(string ozelKarakter) => ozelKarakter == "Ali" || ozelKarakter == "Askim" ? .05 : 0;
        /// <summary>Düşman gövdesine isabet. d birim yön; best: o ana kadarki en yakın engel. t: girişteki uzaklık.</summary>
        public static bool Govde(GovdeOlcu u, Vector3 o, Vector3 d, double best, out double t, out bool kafa)
        {
            t = -1; kafa = false; var p = u.konum; double x = (double)p.x - o.x, y = (double)p.y + .85 - o.y, z = (double)p.z - o.z, tt = x * d.x + y * d.y + z * d.z;
            if (tt < -1.6 || tt > best + 1.6 || x * x + y * y + z * z - tt * tt > 2.6) return false;
            double bk = u.olcek, pay = Math.Min(.04, Math.Max(0, tt) * .0005) + (tt <= PayMenzil ? Pay : 0);
            if (u.kemikVar && Hypot(u.kalca.x - p.x, u.kalca.z - p.z) < 1.5 && Math.Abs(u.kalca.y - p.y) < 2)
            {
                var P = SilahVeri.Isabet;
                for (int i = 0; i < P.Length && i < u.a.Length; i++)
                {
                    if (!u.var_[i]) continue; var a = u.a[i]; Vector3 b;
                    if (P[i].bas) { if (u.boyunVar) a += (a - u.boyun).normalized * (float)(.055 * bk); b = a; b.y += 1e-6f; }
                    else { b = u.b[i]; if (P[i].uzat != 0) b += (b - a).normalized * P[i].uzat; }
                    double q = Kapsul(o, d, a, b, P[i].r * bk + pay);
                    if (q >= 0 && q <= best && (t < 0 || q < t)) { t = q; kafa = P[i].bas; }
                }
                return t >= 0;
            }
            bool yat = u.durus == 2; double top = (yat ? .3 : u.durus == 1 ? 1.15 : 1.68) * bk, r = .23 * bk + pay; Vector3 k1 = new Vector3(p.x, p.y + (yat ? .22f : .25f), p.z), k2;
            if (yat) { float s = Mathf.Sin(u.yon * Mathf.Deg2Rad) * .75f, c = Mathf.Cos(u.yon * Mathf.Deg2Rad) * .75f; k2 = new Vector3(p.x + s, p.y + .22f, p.z + c); k1.x -= s; k1.z -= c; } else k2 = new Vector3(p.x, p.y + (float)(top - r), p.z);
            t = Kapsul(o, d, k1, k2, r); if (t < 0 || t > best) { t = -1; return false; }
            kafa = !yat && o.y + d.y * t - p.y > top - .28; return true;
        }

        /// <summary>Oyuncu tarafına düşman ateşi: dikey silindir (web/game.js rayUnit).</summary>
        public static bool Silindir(Vector3 konum, int durus, Vector3 o, Vector3 d, double best, out double t, out bool kafa)
        {
            t = -1; kafa = false; double top = durus == 2 ? .5 : durus == 1 ? 1.2 : 1.75, x = (double)o.x - konum.x, z = (double)o.z - konum.z, a = (double)d.x * d.x + (double)d.z * d.z;
            if (a < 1e-8) return false; double b = 2 * (x * d.x + z * d.z), c = x * x + z * z - .16, h = b * b - 4 * a * c; if (h < 0) return false;
            double q = (-b - Math.Sqrt(h)) / (2 * a); if (q < 0 || q > best) return false; double y = o.y + d.y * q - konum.y; if (y < 0 || y > top) return false;
            t = q; kafa = y > top - .28; return true;
        }

        /// <summary>Nişan yardımının ve işaretin eşiği: ışın bu kişinin ne kadar yakınından geçiyor. t: ışın üzerindeki uzaklık.</summary>
        public static double Yakinlik(Vector3 konum, int durus, Vector3 o, Vector3 d, out double t)
        {
            double x = (double)konum.x - o.x, y = (double)konum.y + (durus == 2 ? .3 : 1) - o.y, z = (double)konum.z - o.z; t = x * d.x + y * d.y + z * d.z;
            double ex = x - d.x * t, ey = (y - d.y * t) * .5, ez = z - d.z * t; return Math.Sqrt(ex * ex + ey * ey + ez * ez);
        }
        static double Hypot(double a, double b) => Math.Sqrt(a * a + b * b);
    }
}
