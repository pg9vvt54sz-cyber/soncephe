using System;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Uzaktaki kişinin ve aracın yolunu akıcı oynatır. web/ara.js'in (<see cref="Ara"/>) yerini alır; ondan farkı ayrı bir oynatma saati tutmasıdır:
    /// saat hiç geri gitmez, gecikme değişince yolu belli belirsiz yavaş ya da hızlı oynatır, hat takılıp açılınca birikeni yoldan hızla yetişir (ışınlanmaz).
    /// Duran kişinin seyrek yinelenen paketi gecikmeyi büyütmez; yürümeye başlayınca hemen görünür. Hesap web eksenlerindedir. Takılma dışında bellek ayırmaz.
    /// </summary>
    public sealed class Oynatim
    {
        struct Ornek { public double T, X, Y, Z, R, Vx, Vz; public bool V; }
        const int IlkBoy = 24, EnBoy = 96;
        /// <summary>Paket gelmeyince yol en çok bu kadar ileri kestirilir (ms).</summary>
        const double Kestirim = 240;
        Ornek[] L = new Ornek[IlkBoy];
        int n;
        double of, ge = 140, dal = 20, ar = 100, ac, ex, ey, ez, er, vx, vz, pt, sonMs, gecBas = -1, gecEn;
        double sx, sz, svx, svz, hamX, hamZ;
        bool ofVar, ptVar, dis, yeni;

        public double X { get; private set; }
        public double Y { get; private set; }
        public double Z { get; private set; }
        public double R { get; private set; }
        /// <summary>O anki oynatma gecikmesi (ms).</summary>
        public double Gecikme => ge;
        public bool Bos => n == 0;
        /// <summary>Son karedeki yatay hız (m/sn).</summary>
        public double Hiz => Math.Sqrt(vx * vx + vz * vz);
        /// <summary>Son örneğin anı (gönderenin saati, ms); yoksa eksi sonsuz.</summary>
        public double SonAn => n > 0 ? L[n - 1].T : double.NegativeInfinity;

        public void Sifirla()
        {
            of = 0; sonT = vOrt = 0; ofVar = false; ge = 140; dal = 20; ar = 100; ac = 0; Kopar(); vx = vz = 0; gecBas = -1;
            X = Y = Z = R = 0;
        }
        void Kopar() { n = 0; vOrt = 0; ptVar = dis = yeni = false; ex = ey = ez = er = 0; }

        static double Hypot(double a, double b) => Math.Sqrt(a * a + b * b);
        static double Sinir(double v, double m) => v > m ? m : v < -m ? -m : v;
        static double Sar(double a) => Math.Atan2(Math.Sin(a), Math.Cos(a));
        void Kes(int adet) { if (adet <= 0) return; Array.Copy(L, adet, L, 0, n - adet); n -= adet; }
        bool Ayni(int i, int j) => Hypot(L[i].X - L[j].X, L[i].Z - L[j].Z) < .011;
        void Koy(double t, double x, double y, double z, double r)
        {
            if (n == L.Length) { if (n < EnBoy) Array.Resize(ref L, n * 2); else Kes(1); }
            L[n++] = new Ornek { T = t, X = x, Y = y, Z = z, R = r };
        }

        /// <param name="t">Paketin gönderen saatiyle anı (ms).</param>
        /// <param name="simdi">Paketin vardığı an, bu cihazın sayacıyla (ms).</param>
        public void Ekle(double t, double x, double y, double z, double r, double simdi)
        {
            double an = t;
            if (n > 0)
            {
                ref Ornek s = ref L[n - 1]; double g = t - sonT, yol = Hypot(x - s.X, z - s.Z);
                if (g <= 0) { if (g > -4000) return; Kopar(); ofVar = false; } // gönderen yeniden başladı
                else if (g < 6 && yol < .011) return; // sunucunun yinelediği aynı paket (yaşı 4 ms adımla yazılır): yolu durdurmasın
                else if (g > 4000 || yol > 25 && yol > g * .06) Kopar(); // uzun süre görünmedi ya da gerçekten yer değiştirdi
                else
                {
                    if (n == 1) vOrt = yol / g; // ilk iki paket: hızı bilinmiyor, yavaş sanılmasın
                    double v = vOrt, enHiz = Math.Max(.009, v * 1.4 + .002); // m/ms
                    vOrt += (yol / g - vOrt) * Math.Min(1, g / 200);
                    if (yol < .011) { if (g < 250) ar += (g - ar) * .15; } // duruyorsa seyrek yineleme aralık sayılmaz
                    else
                    {
                        double bas = s.T; bool durdu = g > 200 && g > ar * 1.7;
                        // durup yürüdü: yola şimdi çıktı, bütün boşlukta kaymadı (uzun yol: durmamış, hattı takılmış)
                        if (durdu && n > 1 && Ayni(n - 1, n - 2) && yol < enHiz * ar * 1.5) { bas = Math.Max(s.T, t - Math.Min(ar, g * .5)); double sx = s.X, sy = s.Y, sz = s.Z, sr = s.R; if (bas > s.T) Koy(bas, sx, sy, sz, sr); }
                        else ar += (Math.Min(400, g) - ar) * .15;
                        if (ptVar && pt > bas && DuranSon()) pt = bas; // ekranda hâlâ orada duruyor: yolu baştan, hızla yetişerek oynar
                        an = Zamanla(t, L[n - 1].T, yol, v, enHiz);
                    }
                }
            }
            Saat(simdi - t, simdi);
            sonT = t;
            Koy(an, x, y, z, r);
            yeni = true;
        }
        double sonT, vOrt;

        /// <summary>vOrt: son ~0,2 sn'nin ortalama hızı (m/ms).</summary>
        bool DuranSon() => n < 2 || Ayni(n - 1, n - 2);

        /// <summary>
        /// Paketin anı gönderenin değil sunucuya varışın anıdır: onun hattı oynayınca yol bir hızlı bir yavaş görünür. Hız birden değişemeyeceği için an, alınan yoldan düzeltilir;
        /// birikip birlikte varan paketler de yolu bir anda atlatmaz.
        /// </summary>
        double Zamanla(double t, double once, double yol, double v, double enHiz)
        {
            double an = t;
            if (v > .0025) { double b = once + yol / v, o = (t - once) * v / yol; if (o > .65 && o < 1.8) an = t + Sinir((b - t) * .75, 45); }
            return Math.Max(Math.Min(an, t + 45), Math.Min(once + yol / enHiz, t + 400)) is double q && q > once ? q : once + 1;
        }

        /// <summary>İki saatin farkı ve hattın oynaması. Takılan hattın birikmiş paketleri saati kaydırmaz; 1,5 sn'den uzun süren artış gerçek gecikmedir.</summary>
        void Saat(double f, double simdi)
        {
            if (!ofVar || f < of - 3000) { of = f; ofVar = true; gecBas = -1; return; }
            double d = f - of;
            dal += (Math.Min(150, Math.Abs(d)) - dal) * .1;
            if (d <= 250) { gecBas = -1; of += d * (d < 0 ? .3 : .03); return; }
            if (gecBas < 0) { gecBas = simdi; gecEn = f; } else if (f < gecEn) gecEn = f;
            if (simdi - gecBas > 1500) { of = gecEn; gecBas = -1; }
        }

        /// <returns>false: henüz konum yok.</returns>
        public bool Oku(double simdi, double dt)
        {
            if (n == 0) return false;
            double ox = X, oy = Y, oz = Z, or = R, gecen = ptVar ? Math.Max(0, Math.Min(1000, simdi - sonMs)) : 0, sn = gecen / 1000; bool d0 = dis, ilk = !ptVar;
            if (ptVar && simdi - sonMs > 600) { ptVar = false; ilk = true; gecen = sn = 0; ex = ey = ez = er = 0; } // bir süredir okunmadı (kendim sürüyordum, uygulama arkadaydı): eski yerden oynatmaz
            sonMs = simdi;
            Ilerle(simdi, gecen);
            Yol();
            if (!ilk && yeni && d0) // kestirilen yolun yerine gerçeği geldi: kaldığı yerden yumuşak geçer
            {
                double hx = Hypot(vx, vz) < 60 ? sn : 0;
                ex = ox + vx * hx - X; ez = oz + vz * hx - Z; ey = oy - Y; er = Sar(or - R);
                if (Hypot(ex, ez) > 10) ex = ey = ez = er = 0;
            }
            yeni = false;
            if (ex != 0 || ez != 0 || ey != 0 || er != 0)
            {
                double k = Math.Exp(-sn / .11); ex *= k; ey *= k; ez *= k; er *= k;
                if (Math.Abs(ex) + Math.Abs(ez) + Math.Abs(ey) + Math.Abs(er) < .004) ex = ey = ez = er = 0;
                X += ex; Y += ey; Z += ez; R += er;
            }
            if (ilk || Hypot(X - hamX, Z - hamZ) > 10) { sx = X; sz = Z; svx = svz = 0; } // 5 cm'lik adımla gelen yerin hızı titrer: hız süzülür, yer gecikmez (düz yolda süzgecin payı sıfırdır)
            else if (sn > 0)
            {
                double hx = (X - hamX) / sn, hz = (Z - hamZ) / sn, kv = 1 - Math.Exp(-sn / .05), kp = 1 - Math.Exp(-sn / .07); svx += (hx - svx) * kv; svz += (hz - svz) * kv; sx += svx * sn; sz += svz * sn; sx += (X - sx) * kp; sz += (Z - sz) * kp;
            }
            hamX = X; hamZ = Z; X = sx; Z = sz;
            if (ilk) vx = vz = 0; else if (sn > 0) { vx = (X - ox) / sn; vz = (Z - oz) / sn; }
            return true;
        }

        /// <summary>Oynatma saati: hedefe (şimdi − gecikme) hızını hafifçe değiştirerek yaklaşır, hiç geri gitmez.</summary>
        void Ilerle(double simdi, double gecen)
        {
            ac *= Math.Exp(-gecen / 5000);
            double h = Math.Max(ar < 62 ? 56 : 90, Math.Min(320, ar * 1.15 + dal * 2 + ac));
            ge += (h - ge) * Math.Min(1, gecen * .0015);
            double hedef = simdi - of - ge;
            if (!ptVar) { pt = hedef; ptVar = true; return; }
            double once = pt; pt += gecen;
            double fark = hedef - pt, en = gecen * (fark > 60 ? Math.Min(9, .15 + (fark - 60) / 200) : fark > -120 ? .15 : .6);
            if (fark > 5000) pt = hedef; else pt += Sinir(fark * (1 - Math.Exp(-gecen / 240)), en);
            // yürürken paket kesildiyse kestirimin sonunda bekler; duran kişide saat işler (yürümeye başlayınca geç kalmasın)
            double son = L[n - 1].T + Kestirim;
            if (pt > son && !DuranSon()) pt = Math.Max(once, son);
        }

        void Yol()
        {
            int i = n - 1;
            while (i > 0 && L[i].T > pt) i--;
            if (i > 2) { Kes(i - 2); i = 2; }
            ref Ornek a = ref L[i];
            if (i + 1 >= n)
            {
                double gec = Math.Max(0, pt - a.T), g = Math.Min(Kestirim, gec), k = 0, qx = 0, qz = 0;
                dis = gec > 0;
                if (n >= 2)
                {
                    int j = n - 2; while (j > 0 && a.T - L[j].T < 60) j--; // birlikte varan iki paketin hızı gerçek değildir
                    ref Ornek q = ref L[j]; qx = a.X - q.X; qz = a.Z - q.Z; double T0 = Math.Max(60, a.T - q.T);
                    if (T0 < 400 && !Ayni(n - 1, n - 2)) { k = (g - g * g / 600) / T0; if (gec > 40 && Hypot(qx, qz) > .05) ac = Math.Max(ac, Math.Min(110, gec)); }
                }
                X = a.X + qx * k; Y = a.Y; Z = a.Z + qz * k; R = a.R;
                return;
            }
            dis = false;
            ref Ornek b = ref L[i + 1];
            double u = Math.Max(0, Math.Min(1, (pt - a.T) / (b.T - a.T))), T = b.T - a.T; bool pv = i > 0, nv = i + 2 < n;
            if (T > 60 && (pv || nv)) // seyrek paketlerde komşu paketlerin hızıyla eğri geçiş: köşeli hareket yok; duran kişi ileri taşmaz
            {
                double d = Hypot(b.X - a.X, b.Z - a.Z), u2 = u * u, u3 = u2 * u, h1 = u3 - 2 * u2 + u, h2 = u3 - u2, h3 = 3 * u2 - 2 * u3, m = d < .01 ? 0 : d * 1.6, dx = (b.X - a.X) / T, dz = (b.Z - a.Z) / T;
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
            else { X = a.X + (b.X - a.X) * u; Z = a.Z + (b.Z - a.Z) * u; }
            Y = a.Y + (b.Y - a.Y) * u;
            R = a.R + Sar(b.R - a.R) * u;
        }
    }
}
