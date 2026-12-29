using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Bir sis perdesi ve yumakları (web/sis.js).</summary>
    public sealed class SisPerdesi
    {
        public struct Yumak { public float x, y, z, boy, ton, donus, gecik, son, saydam, aci; }
        public Vector3 yer; public double t; public Yumak[] yumak; public int parca;
        /// <summary>0–1 yoğunluk: 1,3 sn'de yayılır, 7 sn durur, 4,5 sn'de dağılır.</summary>
        public double Guc => t < SisAlani.Yay ? SisAlani.Yum(t / SisAlani.Yay) : t < SisAlani.Yay + SisAlani.Dur ? 1 : 1 - SisAlani.Yum((t - SisAlani.Yay - SisAlani.Dur) / SisAlani.Sol);
    }

    /// <summary>Süren sis perdeleri: görüşü keser (nişan yardımı, düşman adı, çevrim dışı botlar) ve içindekinin gözünü kapatır.</summary>
    public sealed class SisAlani
    {
        public const double Yay = 1.3, Dur = 7, Sol = 4.5, R = 4.4; public const int ParcaTelefon = 13, ParcaMasaustu = 20;
        public readonly List<SisPerdesi> Perdeler = new List<SisPerdesi>(); readonly Stack<SisPerdesi> _bos = new Stack<SisPerdesi>();
        /// <summary>Gözün önünün kapalılığı 0–1 (ekrandaki perde bunun 0,9'udur).</summary>
        public double Perde { get; private set; }
        public static double Yum(double t) { t = Math.Min(1, Math.Max(0, t)); return t * t * (3 - 2 * t); }

        public SisPerdesi Ekle(Vector3 yer, int parca)
        {
            var o = _bos.Count > 0 ? _bos.Pop() : new SisPerdesi { yumak = new SisPerdesi.Yumak[ParcaMasaustu] }; o.yer = yer; o.t = 0; o.parca = Math.Min(parca, o.yumak.Length); float r(double a, double b) => (float)Zar.Arasi(a, b);
            for (int i = 0; i < o.parca; i++)
            {
                double a = i * 2.4 + r(-.3, .3), k = Math.Sqrt((i + .5) / o.parca);
                o.yumak[i] = new SisPerdesi.Yumak { aci = r(0, 6.28), x = (float)(Math.Cos(a) * k * R * .74), z = (float)(Math.Sin(a) * k * R * .74), y = (float)(.4 + (1 - k) * r(.8, 2.1) + r(0, .4)), boy = r(4.2, 5.8), ton = r(.82, 1), donus = r(-.12, .12), gecik = (float)(k * .45), son = r(0, .35), saydam = r(.8, .95) };
            }
            Perdeler.Add(o); return o;
        }

        /// <summary>İki nokta arasında yoğun sis var mı.</summary>
        public bool Kapali(Vector3 a, Vector3 b)
        {
            for (int i = 0; i < Perdeler.Count; i++)
            {
                var o = Perdeler[i]; if (o.Guc < .5) continue;
                double dx = (double)b.x - a.x, dy = (double)b.y - a.y, dz = (double)b.z - a.z, u = dx * dx + dy * dy + dz * dz; if (u == 0) u = 1;
                double k = Math.Min(1, Math.Max(0, ((o.yer.x - a.x) * dx + (o.yer.y + 1.2 - a.y) * dy + (o.yer.z - a.z) * dz) / u)), ex = a.x + dx * k - o.yer.x, ey = (a.y + dy * k - o.yer.y - 1.2) * 1.3, ez = a.z + dz * k - o.yer.z;
                if (Math.Sqrt(ex * ex + ey * ey + ez * ez) < R) return true;
            }
            return false;
        }

        public void Kare(double dt, Vector3 goz)
        {
            double ic = 0;
            for (int i = Perdeler.Count - 1; i >= 0; i--)
            {
                var o = Perdeler[i]; o.t += dt; if (o.t > Yay + Dur + Sol) { Perdeler.RemoveAt(i); _bos.Push(o); continue; }
                for (int j = 0; j < o.parca; j++) o.yumak[j].aci += (float)(o.yumak[j].donus * dt);
                double x = (double)goz.x - o.yer.x, y = (goz.y - o.yer.y - 1.2) * 1.2, z = (double)goz.z - o.yer.z; ic = Math.Max(ic, o.Guc * Math.Min(1, Math.Max(0, (R + .3 - Math.Sqrt(x * x + y * y + z * z)) / 1.5)));
            }
            Perde += (ic - Perde) * Math.Min(1, dt * 7); if (Perde < .01 && ic == 0) Perde = 0;
        }

        /// <summary>Yumağın o anki yeri, boyu ve saydamlığı.</summary>
        public static void Yumakta(SisPerdesi o, int i, out Vector3 yer, out float boy, out float saydam)
        {
            ref var b = ref o.yumak[i]; double sn = Math.Max(0, o.t - Yay - Dur), a = Yum((o.t - b.gecik) / Yay), sl = 1 - Yum((sn - b.son * 1.6) / (Sol - b.son * 1.6));
            yer = new Vector3((float)(o.yer.x + b.x * a - sn * .16), (float)(o.yer.y - .1 + b.y * a + sn * .22), (float)(o.yer.z + b.z * a)); boy = (float)(b.boy * (.22 + .78 * a) * (1 + sn * .07)); saydam = (float)(b.saydam * Math.Min(1, a * 2.2) * sl);
        }
        public void Temizle() { for (int i = 0; i < Perdeler.Count; i++) _bos.Push(Perdeler[i]); Perdeler.Clear(); Perde = 0; }
    }
}
