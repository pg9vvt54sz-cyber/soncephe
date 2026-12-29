using System;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>3×3 dönüş + yer + ölçek (sağ el, sütun vektör). three.js'in kök → Yatma → Kasa → Kule → Namlu zincirinin karşılığı.</summary>
    public struct UzayM
    {
        public double a00, a01, a02, a10, a11, a12, a20, a21, a22, tx, ty, tz;
        public static readonly UzayM Birim = new UzayM { a00 = 1, a11 = 1, a22 = 1 };
        public UzayM Otele(double x, double y, double z) { var m = this; m.tx += a00 * x + a01 * y + a02 * z; m.ty += a10 * x + a11 * y + a12 * z; m.tz += a20 * x + a21 * y + a22 * z; return m; }
        public UzayM DonX(double r) { double c = Math.Cos(r), s = Math.Sin(r); var m = this; m.a01 = a01 * c + a02 * s; m.a02 = a02 * c - a01 * s; m.a11 = a11 * c + a12 * s; m.a12 = a12 * c - a11 * s; m.a21 = a21 * c + a22 * s; m.a22 = a22 * c - a21 * s; return m; }
        public UzayM DonY(double r) { double c = Math.Cos(r), s = Math.Sin(r); var m = this; m.a00 = a00 * c - a02 * s; m.a02 = a02 * c + a00 * s; m.a10 = a10 * c - a12 * s; m.a12 = a12 * c + a10 * s; m.a20 = a20 * c - a22 * s; m.a22 = a22 * c + a20 * s; return m; }
        public UzayM DonZ(double r) { double c = Math.Cos(r), s = Math.Sin(r); var m = this; m.a00 = a00 * c + a01 * s; m.a01 = a01 * c - a00 * s; m.a10 = a10 * c + a11 * s; m.a11 = a11 * c - a10 * s; m.a20 = a20 * c + a21 * s; m.a21 = a21 * c - a20 * s; return m; }
        public UzayM Olcek(double k) { var m = this; m.a00 *= k; m.a01 *= k; m.a02 *= k; m.a10 *= k; m.a11 *= k; m.a12 *= k; m.a20 *= k; m.a21 *= k; m.a22 *= k; return m; }
        public void Nokta(double x, double y, double z, Nokta o) { o.x = a00 * x + a01 * y + a02 * z + tx; o.y = a10 * x + a11 * y + a12 * z + ty; o.z = a20 * x + a21 * y + a22 * z + tz; }
        /// <summary>Yön (ölçek 1 sayılır).</summary>
        public void Yon(double x, double y, double z, Nokta o) { o.x = a00 * x + a01 * y + a02 * z; o.y = a10 * x + a11 * y + a12 * z; o.z = a20 * x + a21 * y + a22 * z; }
        /// <summary>Dünya yönünü bu uzaya çevirir (dönüşün tersi).</summary>
        public void TersYon(double x, double y, double z, Nokta o) { o.x = a00 * x + a10 * y + a20 * z; o.y = a01 * x + a11 * y + a21 * z; o.z = a02 * x + a12 * y + a22 * z; }
        public void TersNokta(double x, double y, double z, double k, Nokta o) { TersYon(x - tx, y - ty, z - tz, o); o.x /= k * k; o.y /= k * k; o.z /= k * k; }
    }

    public static class AracUzay
    {
        /// <summary>Kasanın dünya dönüşümü. olcekli: koltuk gibi model noktaları için kök ölçeğiyle.</summary>
        public static UzayM Kasa(AracDurum v, bool olcekli = true)
        {
            var m = UzayM.Birim; m.tx = v.pos.x; m.ty = v.pos.y; m.tz = v.pos.z; m = m.DonY(v.yaw);
            if (v.Hava)
            {   // yatma 'YXZ' (−burun, 0, yan), ağırlık merkezi etrafında
                HavaSurus.Merkez(v, out double py, out double pz); double x = -v.pi, z = v.ro, cx = Math.Cos(x), sx = Math.Sin(x), cz = Math.Cos(z), sz = Math.Sin(z); double ax = -sz * py, ay = cx * cz * py - sx * pz, az = sx * cz * py + cx * pz; return m.Otele(-ax, py - ay, pz - az).DonX(x).DonZ(z);
            }
            double k = olcekli ? v.olcu.olcek : 1; if (k != 1) m = m.Olcek(k); return m.DonX(v.yatRx).DonZ(v.yatRz).Otele(0, v.kasaY, 0).DonX(v.kasaRx).DonZ(v.kasaRz);
        }
        public static UzayM Kule(AracDurum v) { var g = v.olcu.kuleG; var m = Kasa(v); return g == null ? m : m.Otele(g[0], g[1], g[2]).DonY(v.ky); }
        public static UzayM Namlu(AracDurum v) { var p = v.olcu.kuleP; var m = Kule(v); return p == null ? m : m.Otele(p[0], p[1], p[2]).DonX(-(v.kp - v.olcu.kuleDin)); }
        /// <summary>Koltuktaki oyuncunun mantıksal konumu: ayakta duranın kökü gibi, kalça 0,95 m yukarıda (arac.js A.konum). sark: dışarı çıkma payı 0–1.</summary>
        public static void Konum(AracDurum v, int koltuk, double sark, Nokta o)
        {
            KoltukYeri(v, koltuk, sark, out double x, out double y, out double z); Kasa(v).Nokta(x, y, z, o); o.y -= .95;
        }
        public static void KoltukYeri(AracDurum v, int s, double sk, out double x, out double y, out double z)
        {
            var K = v.bil.koltuk; if (s < 0 || s >= K.Length) s = 0; var k = K[s]; x = -SurusVeri.Tam(k.yer.x); y = SurusVeri.Tam(k.yer.y); z = SurusVeri.Tam(k.yer.z); int m = k.sark;
            if (m == 1 || m == -1) { double hw = SurusVeri.Tam(v.bil.icYariEn), yb = v.olcu.yb; x += (m * (hw + .14) - x) * sk; y += (yb + .05 - y) * sk; z += .10 * sk; } else if (m == 2) y += (v.olcu.hgt - .30 - y) * sk; else if (m == 4) y += .06 * sk;
        }
    }
}
