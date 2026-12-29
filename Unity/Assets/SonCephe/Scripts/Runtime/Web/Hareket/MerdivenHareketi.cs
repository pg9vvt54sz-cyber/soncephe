using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    /// <summary>Duvara dayalı merdiven (web/merdiven95.js). (x, z) duvar yüzündeki nokta, (nx, nz) duvarın içine doğru yön, y0 taban, y1 çıkılan döşeme.</summary>
    public sealed class Merdiven
    {
        public double x, z, nx, nz, y0, y1, yaw, basamak = .28;
        /// <summary>Çanakkale'nin ahşap siper merdiveni duvara yaslıdır: o yükseklikte basamağın duvardan fazladan uzaklığı (siper52.js).</summary>
        public bool ahsap; public double ust, cikIle = .72, cikY = double.NaN;
        public Merdiven(double x, double z, double nx, double nz, double y0, double y1) { this.x = x; this.z = z; this.nx = nx; this.nz = nz; this.y0 = y0; this.y1 = y1; yaw = Math.Atan2(-nx, -nz); }
        public static Merdiven Siper(double x, double z, double nx, double nz, double y, double ust, double cikIle, double cikY) => new Merdiven(x, z, nx, nz, y, ust) { ahsap = true, basamak = .3, ust = ust, cikIle = cikIle, cikY = cikY };
        public double Dis(double y) => ahsap ? .395 - .46 * HM.Kis((y - y0 + .05) / (ust - y0 + .5), 0, 1) : 0;
    }

    public enum MerdivenEvresi { Tut, Don, Tir, Cik, At }
    public enum MerdivenSonu { Suruyor, Yer, Hava }

    /// <summary>
    /// Merdiven hareketi (web/merdiven95.js). Çubuk ileri çıkar, geri iner, bırakınca tutunup bekler; KOŞ hızlı, ZIPLA geriye atlar, EĞİL kayarak iner; üstten kenara yürüyen döner ve iner.
    /// </summary>
    public sealed class MerdivenHareketi
    {
        // M95
        public const double Uzak = .44, CikHiz = 1.15, HizliHiz = 1.75, InHiz = 1.35, KayHiz = 3.4, Yan = .45, Tutma = .95;

        readonly IHareketDunyasi C;
        public readonly List<Merdiven> liste = new List<Merdiven>();
        public Merdiven m; public MerdivenEvresi evre;
        public double kare, v; double bx, by, bz, qx, qz, hy, r0, sx, sz, vy; int yon; bool kay;
        /// <summary>Zıplayarak tutunan kendiliğinden çıkar (çubuk bırakılmışken).</summary>
        public bool oto;
        public bool Var => m != null;

        public MerdivenHareketi(IHareketDunyasi c) { C = c; }

        static double Fark(double a, double b) => Math.Atan2(Math.Sin(a - b), Math.Cos(a - b));
        static double Y1(double x) { x = HM.Kis(x, 0, 1); return x * x * (3 - 2 * x); }

        /// <summary>(dx, dz): gidilen yön (birim). Alttan tutunma ya da üstten inme varsa merdiven; ust: üstten.</summary>
        public Merdiven Bul(Nokta P, double dx, double dz, out bool ustten)
        {
            ustten = false;
            for (int i = 0; i < liste.Count; i++)
            {
                var q = liste[i]; double px = P.x - q.x, pz = P.z - q.z;
                if (px > 2 || px < -2 || pz > 2 || pz < -2) continue;
                double d = -(px * q.nx + pz * q.nz), w = pz * q.nx - px * q.nz, k = dx * q.nx + dz * q.nz;
                if (Math.Abs(w) > Yan) continue;
                if (d > 0 && d < Tutma && k > .7 && P.y > q.y0 - .6 && P.y < q.y1 - 1) return q;
                if (d > -.5 && d <= .15 && k < -.7 && Math.Abs(P.y - q.y1) < .5) { ustten = true; return q; }
            }
            return null;
        }

        void Yer(double d, out double x, out double z) { x = m.x - m.nx * d; z = m.z - m.nz * d; }

        public void Basla(Merdiven q, bool ustten, Nokta P, double kokAci)
        {
            m = q; Yer(Uzak + q.Dis(P.y + .9), out qx, out qz); evre = ustten ? MerdivenEvresi.Don : MerdivenEvresi.Tut;
            kare = 0; bx = P.x; by = P.y; bz = P.z; hy = ustten ? q.y1 - .95 : P.y; r0 = kokAci; yon = 0; kay = oto = false; v = 0; vy = 0;
        }

        public void Birak() { m = null; }
        public void Zipla() { if (m == null || evre == MerdivenEvresi.At || evre == MerdivenEvresi.Cik) return; evre = MerdivenEvresi.At; kare = 0; vy = 2.6; }
        public void Kay() { if (m != null && evre == MerdivenEvresi.Tir) kay = !kay; }

        /// <summary>my: çubuk ileri (−1…1), l: çubuğun itilmesi. Biten hareketin merdiveni bırakılır.</summary>
        public MerdivenSonu Kare(Nokta P, double yaw, double dt, double my, double l, bool hizli, double r, bool ayakta)
        {
            var s = Ic(P, yaw, dt, my, l, hizli, r, ayakta);
            if (s != MerdivenSonu.Suruyor) m = null;
            return s;
        }

        MerdivenSonu Ic(Nokta P, double yaw, double dt, double my, double l, bool hizli, double r, bool ayakta)
        {
            kare += dt;
            if (!ayakta) { P.y = C.Zemin(P.x, P.z, P.y); return MerdivenSonu.Yer; }
            if (HM.Boy(P.x - m.x, P.z - m.z) > 3) return MerdivenSonu.Hava; // başka yere alındı (yeniden doğma, sunucu düzeltmesi)
            switch (evre)
            {
                case MerdivenEvresi.Tut:
                    { double k = Y1(kare / .18); P.x = bx + (qx - bx) * k; P.z = bz + (qz - bz) * k; if (kare >= .18) evre = MerdivenEvresi.Tir; return MerdivenSonu.Suruyor; }
                case MerdivenEvresi.Don:
                    { double t = kare / .75, k = Y1(t / .6), h = Y1((t - .3) / .7); P.x = bx + (qx - bx) * k; P.z = bz + (qz - bz) * k; P.y = by + (hy - by) * h; if (t >= 1) evre = MerdivenEvresi.Tir; return MerdivenSonu.Suruyor; }
                case MerdivenEvresi.At:
                    {
                        P.x -= m.nx * 3.4 * dt; P.z -= m.nz * 3.4 * dt; vy -= 14 * dt; P.y += vy * dt; C.Carp(P, r, P.y, 0);
                        double g = C.Zemin(P.x, P.z, P.y + .1); if (P.y <= g) { P.y = g; return MerdivenSonu.Yer; }
                        return kare > .32 ? MerdivenSonu.Hava : MerdivenSonu.Suruyor;
                    }
                case MerdivenEvresi.Cik:
                    { double t = kare / .62, h = Y1(t / .62), k = Y1((t - .3) / .7); P.y = by + ((double.IsNaN(m.cikY) ? m.y1 : m.cikY) - by) * h; P.x = bx + (sx - bx) * k; P.z = bz + (sz - bz) * k; return t >= 1 ? MerdivenSonu.Yer : MerdivenSonu.Suruyor; }
            }
            // tırmanış: çubuk basılıyken yön değişmez (bakış dönse de)
            double hv = 0;
            if (l > .12 && Math.Abs(my) > .25)
            {
                if (yon == 0) yon = Math.Abs(Fark(yaw, m.yaw)) > 1.75 ? -1 : 1;
                double y = HM.Isaret(my) * yon; if (y > 0) kay = false;
                hv = y > 0 ? hizli ? HizliHiz : CikHiz : -(hizli ? HizliHiz : InHiz);
            }
            else if (l <= .12) { yon = 0; if (oto) hv = CikHiz; }
            if (kay) hv = -KayHiz;
            v += (hv - v) * HM.Pay(dt, 16); if (hv == 0 && Math.Abs(v) < .05) v = 0;
            P.y += v * dt;
            if (m.ahsap) Yer(Uzak + m.Dis(P.y + .9), out qx, out qz);
            P.x = qx; P.z = qz;
            if (P.y >= m.y1 - .95)
            {
                if (v > 0 && hv > 0) { evre = MerdivenEvresi.Cik; kare = 0; bx = P.x; by = P.y; bz = P.z; Yer(-m.cikIle, out sx, out sz); return MerdivenSonu.Suruyor; }
                P.y = m.y1 - .95;
            }
            double z0 = C.Zemin(P.x, P.z, P.y + .2); if (v < 0 && P.y <= z0 + .02) { P.y = z0; return MerdivenSonu.Yer; }
            return MerdivenSonu.Suruyor;
        }

        /// <summary>Gövdenin yönü: yüzü hep merdivende; üstten inişte döner.</summary>
        public double Aci()
        {
            double h = m.yaw + HM.PI, k = Y1(kare / (evre == MerdivenEvresi.Don ? .5 : .2));
            return evre == MerdivenEvresi.Don || evre == MerdivenEvresi.Tut ? r0 + Fark(h, r0) * k : h;
        }
    }
}
