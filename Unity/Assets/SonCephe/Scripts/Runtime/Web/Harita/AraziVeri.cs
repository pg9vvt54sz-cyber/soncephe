using System;
using System.Collections.Generic;
using SonCephe.Map;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Büyük haritanın arazisi (arazi.mjs araziAc): yükseklik, karışım, sınır, köprü, ağaç/kaya listesi. Motor bağımsızdır; bütün koordinatlar WEB düzenindedir (x doğu, z güney).
    /// Seyreltme ve düzleme aktarımda yapılmıştır (is_harita_veri.mjs): burada yalnız okunur.
    /// </summary>
    public sealed class AraziVeri
    {
        public const double Dip = -1.3, Yuzme = -1.15;
        public const int Doga = 64;

        public readonly string Ad;
        public readonly double W, Y, B, EnY;
        public readonly int N, MN, DN;
        public readonly short[] H;
        public readonly byte[] Mac;
        public readonly uint[] DogaBas;
        public readonly byte[] DogaT, DogaY;
        public readonly float[] DogaX, DogaZ, DogaS;
        public readonly SiperSorgu Siper;
        readonly float[] _sinir;
        readonly int _sn;
        readonly double _sc;

        public struct Kopru { public double Ax, Ay, Az, Bx, By, Bz, L, Ux, Uz, X0, X1, Z0, Z1; }
        public readonly Kopru[] Kopruler;

        public struct Kaya { public string Ad; public double X, Z, H; public double[] G; }
        public readonly Kaya[] Kayalar, BuyukKayalar;
        readonly bool _kyl;

        public AraziVeri(HaritaPaketi p)
        {
            Ad = p.Yazi("ad"); W = p.S("W"); N = (int)p.S("N"); MN = (int)p.S("MN"); DN = (int)p.S("DN"); EnY = p.S("ENY");
            Y = W / 2; B = W / (N - 1);
            H = p.I2("yukseklik"); Mac = p.U1("mac");
            DogaBas = p.U4("dogaBas"); DogaT = p.U1("dogaT"); DogaY = p.U1("dogaY"); DogaX = p.F4("dogaX"); DogaZ = p.F4("dogaZ"); DogaS = p.F4("dogaS");
            _sinir = p.F4("sinir"); _sn = (int)p.S("sinirN"); if (_sn > 0) _sc = W / (_sn - 1);
            var k = p.L("KOPRU"); Kopruler = new Kopru[k.Count];
            for (int i = 0; i < k.Count; i++)
            {
                var q = HaritaPaketi.Dizi(k[i]); double ax = q[0], ay = q[1], az = q[2], bx = q[3], by = q[4], bz = q[5], l = Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az));
                Kopruler[i] = new Kopru { Ax = ax, Ay = ay, Az = az, Bx = bx, By = by, Bz = bz, L = l, Ux = (bx - ax) / l, Uz = (bz - az) / l, X0 = Math.Min(ax, bx) - 6, X1 = Math.Max(ax, bx) + 6, Z0 = Math.Min(az, bz) - 6, Z1 = Math.Max(az, bz) + 6 };
            }
            Kayalar = KayaAl(p.L("KAYA")); BuyukKayalar = KayaAl(p.L("KAYAB")); _kyl = p.L("KYL").Count > 0;
            if (p.L("SIP").Count > 0) Siper = new SiperSorgu(p, this);
        }

        static Kaya[] KayaAl(List<object> l)
        {
            var o = new Kaya[l.Count];
            for (int i = 0; i < o.Length; i++) { var d = SCJson.O(l[i]); o[i] = new Kaya { Ad = SCJson.S(d["n"]), X = HaritaPaketi.Sayi(d["x"]), Z = HaritaPaketi.Sayi(d["z"]), H = HaritaPaketi.Sayi(d["h"]), G = HaritaPaketi.Dizi(SCJson.Get(d, "g")) }; }
            return o;
        }

        /// <summary>Ham arazi yüksekliği: ağdaki üçgenlerle aynı ara değer.</summary>
        public double Al(double x, double z)
        {
            double u = WebSayi.Kis((x + Y) / B, 0, N - 1.001), v = WebSayi.Kis((z + Y) / B, 0, N - 1.001);
            int i = (int)u, j = (int)v, k = j * N + i; double a = u - i, b = v - j;
            return (a + b <= 1 ? H[k] + (H[k + 1] - H[k]) * a + (H[k + N] - H[k]) * b
                : H[k + N + 1] + (H[k + N] - H[k + N + 1]) * (1 - a) + (H[k + 1] - H[k + N + 1]) * (1 - b)) / 64;
        }

        public double Zem(double x, double z) { double h = Al(x, z); return h < Dip ? Dip : h; }

        /// <summary>Harita sınırına uzaklık (m; + dışarıda). Sınırı olmayan haritada -∞.</summary>
        public double Sinir(double x, double z)
        {
            if (_sn == 0) return double.NegativeInfinity;
            double a = WebSayi.Kis((x + Y) / _sc, 0, _sn - 1.001), b = WebSayi.Kis((z + Y) / _sc, 0, _sn - 1.001);
            int i = (int)a, j = (int)b, k = j * _sn + i; double p = a - i, q = b - j;
            return ((double)_sinir[k] * (1 - p) + (double)_sinir[k + 1] * p) * (1 - q) + ((double)_sinir[k + _sn] * (1 - p) + (double)_sinir[k + _sn + 1] * p) * q;
        }

        /// <summary>Dışarıda kalan noktayı en yakın sınıra getirir; değiştiyse true (arazi.mjs icte).</summary>
        public bool SinirIcine(ref double x, ref double z)
        {
            if (_sn == 0) return false;
            double d = Sinir(x, z);
            if (d <= 0) return false;
            for (int t = 0; t < 12 && d > 0; t++)
            {
                double h = _sc * .5, gx = Sinir(x + h, z) - Sinir(x - h, z), gz = Sinir(x, z + h) - Sinir(x, z - h), l = Math.Sqrt(gx * gx + gz * gz);
                if (l == 0) l = 1;
                x -= gx / l * (d + .02); z -= gz / l * (d + .02); d = Sinir(x, z);
            }
            return true;
        }

        public double Egim(double x, double z)
        {
            double a = Al(x + B, z) - Al(x - B, z), b = Al(x, z + B) - Al(x, z - B);
            return Math.Sqrt(a * a + b * b) / (2 * B);
        }

        /// <summary>Karışım haritası (0…1). Kanal: 0 orman, 1 toprak, 2 ton, 3 tarla/kaya.</summary>
        public double Mk(double x, double z, int q)
        {
            int j = (int)WebSayi.Kis(WebSayi.Tam((z + Y) / W * MN), 0, MN - 1), i = (int)WebSayi.Kis(WebSayi.Tam((x + Y) / W * MN), 0, MN - 1);
            return Mac[(j * MN + i) * 4 + q] / 255.0;
        }

        /// <summary>Köprü tabliyesinin yüksekliği; köprüde değilse -99.</summary>
        public double KopruY(double x, double z)
        {
            for (int i = 0; i < Kopruler.Length; i++)
            {
                ref readonly var k = ref Kopruler[i];
                if (x < k.X0 || x > k.X1 || z < k.Z0 || z > k.Z1) continue;
                double t = (x - k.Ax) * k.Ux + (z - k.Az) * k.Uz, s = (x - k.Ax) * -k.Uz + (z - k.Az) * k.Ux;
                if (t >= -.3 && t <= k.L + .3 && Math.Abs(s) <= 5) return k.Ay + (k.By - k.Ay) * WebSayi.Kis(t / k.L, 0, 1);
            }
            return -99;
        }

        /// <summary>Ayağı y yüksekliğinde olanın bastığı arazi: köprü, siper, tünel ve krater dahil.</summary>
        public double YerY(double x, double z, double y)
        {
            if (Siper != null) return Siper.YerY(x, z, y);
            double h = Zem(x, z);
            if (Kopruler.Length > 0) { double k = KopruY(x, z); if (k > h && k <= y + .9) return k; }
            return h;
        }

        public double Yer(double x, double z)
        {
            if (Siper != null) return Siper.Yer(x, z);
            double h = Zem(x, z), k = Kopruler.Length > 0 ? KopruY(x, z) : -99;
            return k > h ? k : h;
        }

        /// <summary>Bölge dairesinin ortası olabilecek kara (web/buyuk.js kara; sunucu/buyukharita.js ile aynı).</summary>
        public bool Karada(double x, double z) => _sn > 0 ? Sinir(x, z) < -14 : Al(x, z) > .5;
        /// <summary>Denizi gerçek su olan harita (Karayel Adası, Çanakkale 1915). Sınır çizgisi olan haritada su yoktur.</summary>
        public bool DenizVar => _sn == 0;
        /// <summary>Yüzülecek derinlikte su (sınır çizgisi olan haritada "harita dışı" demektir).</summary>
        public bool Suda(double x, double z) => _sn > 0 ? Sinir(x, z) > 0 : Al(x, z) < Yuzme;

        double Fark(double x, double y, double z)
        {
            double g = Zem(x, z);
            if (Kopruler.Length > 0) { double k = KopruY(x, z); if (k > g && y < k && y > k - .8) return -.01; }
            return y - g;
        }

        /// <summary>Arazi ışını: ilk değen uzaklık, değmezse en. Yön birim uzunlukta olmalı.</summary>
        public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en)
        {
            if (Siper != null) return Siper.Isin(ox, oy, oz, dx, dy, dz, en);
            double t = 0, f = Fark(ox, oy, oz), on;
            if (f < 0) return f > -.6 ? en : 0;
            while (t < en)
            {
                if (dy >= 0 && oy + dy * t > EnY) return en;
                on = t; t += Math.Max(.5, f * .55); if (t > en) t = en;
                f = Fark(ox + dx * t, oy + dy * t, oz + dz * t);
                if (f < 0)
                {
                    double a = on, b = t;
                    for (int i = 0; i < 9; i++) { double m = (a + b) / 2; if (Fark(ox + dx * m, oy + dy * m, oz + dz * m) < 0) b = m; else a = m; }
                    return b;
                }
                if (t >= en) return en;
            }
            return en;
        }

        /// <summary>Küçük kayanın türü (kayaNo).</summary>
        public int KayaNo(double x, double z) => WebSayi.Tam(WebSayi.Kar(x * 4, z * 4, 4) * Kayalar.Length);
        public int BuyukKayaNo(double x, double z) => WebSayi.Tam(WebSayi.Kar(x * 4, z * 4, 9) * BuyukKayalar.Length);
        /// <summary>Büyük kayanın tabanı: dört yanının en alçağı (buyukKaya).</summary>
        public double BuyukKayaY(double x, double z, double s, int no)
        {
            double r = (BuyukKayalar[no].X + BuyukKayalar[no].Z) * s * (_kyl ? .3 : .2);
            return Math.Min(Math.Min(Al(x + r, z), Al(x - r, z)), Math.Min(Al(x, z + r), Al(x, z - r))) - .06 * s;
        }
    }
}
