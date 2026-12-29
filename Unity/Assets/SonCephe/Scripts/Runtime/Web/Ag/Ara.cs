using System;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Ağdan gelen konumların akıcı oynatılması: web/ara.js'in birebir karşılığı. Paketler gönderenin saatiyle damgalanır,
    /// alıcı 56–320 ms arasında kendini ayarlayan bir gecikmeyle iki paketin arasını doldurur. Hesap web eksenlerinde ve çift duyarlıkla yapılır;
    /// Unity eksenine çevirme bu sınıfın dışındadır. Bellek ayırmaz.
    /// </summary>
    public sealed class Ara
    {
        struct Ornek { public double T, X, Y, Z, R, Vx, Vz; public bool V; }
        const int En = 24;
        // Halka yerine kayan dizi: en çok 24 öğe, silme hep baştan
        readonly Ornek[] L = new Ornek[En + 1];
        int n;
        double of, ge = 140, dal = 20, ar = 100, ac, ex, ez, vx, vz;
        bool ofVar, dis;

        public double X { get; private set; }
        public double Y { get; private set; }
        public double Z { get; private set; }
        public double R { get; private set; }
        /// <summary>O anki oynatma gecikmesi (ms).</summary>
        public double Gecikme => ge;
        public bool Bos => n == 0;
        /// <summary>Son çerçevedeki yatay hız (m/sn).</summary>
        public double Hiz => Math.Sqrt(vx * vx + vz * vz);

        public void Sifirla()
        {
            n = 0; of = 0; ofVar = false; ge = 140; dal = 20; ar = 100; ac = 0; ex = ez = vx = vz = 0; dis = false;
            X = Y = Z = R = 0;
        }

        static double Hypot(double a, double b) => Math.Sqrt(a * a + b * b);
        static double Sinir(double v, double m) => v > m ? m : v < -m ? -m : v;
        void Kes(int adet) { if (adet <= 0) return; Array.Copy(L, adet, L, 0, n - adet); n -= adet; }

        /// <param name="t">Paketin gönderen saatiyle anı (ms).</param>
        /// <param name="simdi">Paketin vardığı an, bu cihazın sayacıyla (ms).</param>
        public void Ekle(double t, double x, double y, double z, double r, double simdi)
        {
            bool sVar = n > 0;
            Ornek s = sVar ? L[n - 1] : default; // web'de de dizi boşaltılsa bile son öğeyle karşılaştırılır
            if (sVar && t <= s.T)
            {
                if (s.T - t < 4000) return;
                n = 0; ofVar = false; // gönderen yeniden başladı
            }
            double f = simdi - t;
            if (!ofVar || Math.Abs(f - of) > 3000) { of = f; ofVar = true; }
            else { dal += (Math.Abs(f - of) - dal) * 0.1; of += (f - of) * (f < of ? 0.3 : 0.03); }
            if (sVar)
            {
                if (Hypot(x - s.X, z - s.Z) > 25) n = 0;
                else ar += (Math.Min(400, t - s.T) - ar) * 0.15;
            }
            L[n++] = new Ornek { T = t, X = x, Y = y, Z = z, R = r };
            if (n > En) Kes(1);
        }

        /// <returns>false: henüz konum yok.</returns>
        public bool Oku(double simdi, double dt)
        {
            double ox = X, oz = Z;
            bool d0 = dis;
            if (!Ham(simdi, dt)) return false;
            if (d0 && !dis) // açlık bitti: kaldığı yerden yumuşak yetişir (6 m üstü gerçek yer değiştirmedir)
            {
                ex = ox + vx * dt - X; ez = oz + vz * dt - Z;
                if (Hypot(ex, ez) > 6) ex = ez = 0;
            }
            if (ex != 0 || ez != 0)
            {
                double k = Math.Exp(-dt / .11);
                ex *= k; ez *= k;
                if (Math.Abs(ex) + Math.Abs(ez) < .004) ex = ez = 0;
                X += ex; Z += ez;
            }
            if (dt > 0) { vx = (X - ox) / dt; vz = (Z - oz) / dt; }
            return true;
        }

        bool Ham(double simdi, double dt)
        {
            if (n == 0) return false;
            ac *= Math.Exp(-dt / 5);
            double h = Math.Max(ar < 62 ? 56 : 90, Math.Min(320, ar * 1.15 + dal * 2 + ac));
            ge += (h - ge) * Math.Min(1, dt * 1.5);
            double t = simdi - of - ge;
            int i = n - 1;
            while (i > 0 && L[i].T > t) i--;
            if (i > 2) { Kes(i - 2); i = 2; }
            ref Ornek a = ref L[i];
            if (i + 1 >= n)
            {
                bool qv = n >= 2;
                double gec = Math.Max(0, t - a.T), g = Math.Min(240, gec), k = 0;
                dis = gec > 0;
                double qx = qv ? L[n - 2].X : 0, qz = qv ? L[n - 2].Z : 0, qt = qv ? L[n - 2].T : 0;
                if (qv && a.T > qt && a.T - qt < 400)
                {
                    k = (g - g * g / 600) / (a.T - qt);
                    if (gec > 40 && Hypot(a.X - qx, a.Z - qz) > .05) ac = Math.Max(ac, Math.Min(110, gec));
                }
                X = a.X + (qv ? (a.X - qx) * k : 0);
                Y = a.Y;
                Z = a.Z + (qv ? (a.Z - qz) * k : 0);
                R = a.R;
                return true;
            }
            dis = false;
            ref Ornek b = ref L[i + 1];
            {
                double k = Math.Max(0, Math.Min(1, (t - a.T) / (b.T - a.T))), T = b.T - a.T;
                bool pv = i > 0, nv = i + 2 < n;
                if (T > 60 && (pv || nv)) // seyrek paketlerde komşu paketlerin hızıyla eğri geçiş: köşeli hareket yok; duran kişi ileri taşmaz
                {
                    double d = Hypot(b.X - a.X, b.Z - a.Z), k2 = k * k, k3 = k2 * k, h1 = k3 - 2 * k2 + k, h2 = k3 - k2, h3 = 3 * k2 - 2 * k3, m = d < .01 ? 0 : d * 1.6;
                    double dx = (b.X - a.X) / T, dz = (b.Z - a.Z) / T;
                    if (!a.V) // paketin hızı bir kez belirlenir: yeni paket gelince eğri ortasında değişip zıplamaz
                    {
                        a.V = true; a.Vx = dx; a.Vz = dz;
                        if (pv && b.T - L[i - 1].T < 900) { a.Vx = (b.X - L[i - 1].X) / (b.T - L[i - 1].T); a.Vz = (b.Z - L[i - 1].Z) / (b.T - L[i - 1].T); }
                    }
                    if (!b.V)
                    {
                        b.V = true; b.Vx = dx; b.Vz = dz;
                        if (nv && L[i + 2].T - a.T < 900) { b.Vx = (L[i + 2].X - a.X) / (L[i + 2].T - a.T); b.Vz = (L[i + 2].Z - a.Z) / (L[i + 2].T - a.T); }
                    }
                    X = a.X + (b.X - a.X) * h3 + Sinir(a.Vx * T, m) * h1 + Sinir(b.Vx * T, m) * h2;
                    Z = a.Z + (b.Z - a.Z) * h3 + Sinir(a.Vz * T, m) * h1 + Sinir(b.Vz * T, m) * h2;
                }
                else { X = a.X + (b.X - a.X) * k; Z = a.Z + (b.Z - a.Z) * k; }
                Y = a.Y + (b.Y - a.Y) * k;
                R = a.R + Math.Atan2(Math.Sin(b.R - a.R), Math.Cos(b.R - a.R)) * k;
                return true;
            }
        }
    }
}
