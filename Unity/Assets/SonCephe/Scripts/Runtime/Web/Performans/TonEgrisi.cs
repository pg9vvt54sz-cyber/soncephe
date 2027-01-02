using System;

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Web oyununun ton eşlemesi ve renk stilleri (gece.js), sayısı sayısına: ACES (Hill yaklaşımı) → HDR belirginliği → gece görüşü → sRGB → renk stili.
    /// URP'de bu hesap 32'lik bir renk tablosuna (Color Lookup) yazılır; tablo URP'nin "Neutral" ton eşlemesinin sRGB çıktısıyla okunur, o yüzden Neutral burada tersine çevrilir.
    /// Bütün işlevler saftır ve bellek ayırmaz.
    /// </summary>
    public static class TonEgrisi
    {
        /// <summary>gece.js STIL_NO.</summary>
        public enum Stil { Klasik = 0, Renkli = 1, Savas = 2, Gercekci = 3, Yumusak = 4, Sinematik = 5 }
        public const int Boy = 32;

        static double Kes(double v, double a, double b) => v < a ? a : v > b ? b : v;
        static double Yumusak(double a, double b, double x) { x = Kes((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }
        static double Rrt(double v) => (v * (v + 0.0245786) - 0.000090537) / (v * (0.983729 * v + 0.4329510) + 0.238081);   // three.js RRTAndODTFit

        /// <summary>Doğrusal sahne rengi (pozlama uygulanmış) → doğrusal ekran rengi. gece.js CustomToneMapping.</summary>
        public static void TonEsle(ref double r, ref double g, ref double b, bool hdr, double gece)
        {
            r /= 0.6; g /= 0.6; b /= 0.6;
            double x = Rrt(0.59719 * r + 0.35458 * g + 0.04823 * b), y = Rrt(0.07600 * r + 0.90834 * g + 0.01566 * b), z = Rrt(0.02840 * r + 0.13383 * g + 0.83777 * b);
            r = Kes(1.60475 * x - 0.53108 * y - 0.07367 * z, 0, 1); g = Kes(-0.10208 * x + 1.10813 * y - 0.00605 * z, 0, 1); b = Kes(-0.00327 * x - 0.07276 * y + 1.07602 * z, 0, 1);
            if (hdr)
            {
                double h = 0.2126 * r + 0.7152 * g + 0.0722 * b, e = 0.018 * Yumusak(0.7, 1, h);
                r = Hdr(r, h, e); g = Hdr(g, h, e); b = Hdr(b, h, e);
            }
            if (gece > 0)
            {
                double l = Math.Pow(Math.Max(0, 0.34 * r + 0.5 * g + 0.16 * b), 0.82) * 1.18, s = Yumusak(0.62, 1.15, l);
                r += (Kes(0.10 * l + 0.45 * s, 0, 1) - r) * gece; g += (Kes(0.86 * l + 0.55 * s, 0, 1) - g) * gece; b += (Kes(0.24 * l + 0.42 * s, 0, 1) - b) * gece;
            }
        }

        static double Hdr(double c, double h, double e) { c = h + (c - h) * 1.20; return Kes(c + (c * c * (3 - 2 * c) - c) * 0.32 + e, 0, 1); }

        // gece.js stilHesap: sütun sütun 3x3 matris, ekleme, üst sınır
        internal static readonly double[][] M =
        {
            null,
            new[] { 1.33922, -0.07828, -0.07828, -0.26276, 1.15474, -0.26276, -0.02646, -0.02646, 1.39104, -0.025, -0.025, -0.025, 1.0 },
            new[] { 1.21316, -0.03874, -0.03874, -0.13006, 1.12184, -0.13006, -0.01310, -0.01310, 1.23880, -0.035, -0.035, -0.035, 1.0 },
            new[] { 0.98380, 0.02777, 0.02777, 0.09321, 1.04925, 0.09321, 0.00939, 0.00939, 0.96542, -0.05820, -0.05820, -0.05820, 0.97 },
            new[] { 0.89394, 0.01626, 0.01626, 0.05457, 0.93225, 0.05457, 0.00550, 0.00550, 0.88318, 0.053, 0.053, 0.053, 1.0 },
            new[] { 0.82799, 0.10315, 0.08880, 0.28708, 0.98654, 0.23846, 0.04646, 0.04274, 0.75284, -0.07575, -0.07385, -0.07044, 0.95 },
        };

        // maç görüntüsü: düzey yükseldikçe renk canlanır, gölge ile ışık daha çok ayrılır; ortalama parlaklık aynı kalır. renk, doygun renkten inen pay, orta tonu aydınlatma, karşıtlık (gece.js stilHesap P)
        static readonly double[][] P = { null, new[] { .04, .22, .20, .30 }, new[] { .10, .20, .20, .38 }, new[] { .17, .18, .20, .46 }, new[] { .12, .16, .42, .42 }, new[] { .19, .15, .44, .52 } };

        /// <summary>sRGB ekran rengine stil. mac: 0 yalnız stil, 1 Akıcı, 2 Dengeli, 3 HD, 4 HDR, 5 Ultra HD maç görüntüsü.</summary>
        public static void StilUygula(ref double r, ref double g, ref double b, Stil stil, int mac)
        {
            if (mac > 0)
            {
                var p = P[mac]; double gri = 0.2126 * r + 0.7152 * g + 0.0722 * b, fark = Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b)), c = p[0] - p[1] * Yumusak(0.10, 0.45, fark);
                r = Kes(r + (r - gri) * c, 0, 1); g = Kes(g + (g - gri) * c, 0, 1); b = Kes(b + (b - gri) * c, 0, 1);
                r += r * (1 - r) * (p[2] + p[3] * (2 * r - 1)); g += g * (1 - g) * (p[2] + p[3] * (2 * g - 1)); b += b * (1 - b) * (p[2] + p[3] * (2 * b - 1));
            }
            var m = M[(int)stil]; if (m == null) return;
            double x = m[0] * r + m[3] * g + m[6] * b + m[9], y = m[1] * r + m[4] * g + m[7] * b + m[10], z = m[2] * r + m[5] * g + m[8] * b + m[11];
            r = Kes(x, 0, m[12]); g = Kes(y, 0, m[12]); b = Kes(z, 0, m[12]);
        }

        public static double SrgbYap(double c) => c <= 0.0031308 ? c * 12.92 : 1.055 * Math.Pow(c, 1 / 2.4) - 0.055;
        public static double SrgbCoz(double c) => c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);

        // ---- URP'nin Neutral ton eşlemesi (com.unity.render-pipelines.core ShaderLibrary/Color.hlsl NeutralTonemap)
        const double A = 0.2, B = 0.29, C = 0.24, D = 0.272, E = 0.02, F = 0.3, Beyaz = 5.3;
        static double Egri(double x) => (x * (A * x + C * B) + D * E) / (x * (A * x + B) + D * F) - E / F;
        static readonly double Olcek = 1 / Egri(Beyaz);
        public static double Notr(double x) => Egri(Math.Max(0, x) * Olcek) * Olcek;

        /// <summary>Neutral'ın tersi: ekran değeri (0..1) → sahne değeri. İkinci derece denklemin artı kökü.</summary>
        public static double NotrTers(double y)
        {
            double k = Kes(y, 0, 1) / Olcek + E / F, a = A * (k - 1), b = B * (k - C), c = D * (F * k - E);
            if (a >= -1e-12) return 1e4;
            double x = (-b - Math.Sqrt(Math.Max(0, b * b - 4 * a * c))) / (2 * a);
            return Math.Max(0, x / Olcek);
        }

        /// <summary>Tablonun bir gözü: Neutral'dan çıkmış sRGB renk → web oyununun ekrandaki sRGB rengi.</summary>
        public static void Goz(ref double r, ref double g, ref double b, Stil stil, int mac, bool hdr, double gece)
        {
            r = NotrTers(SrgbCoz(r)); g = NotrTers(SrgbCoz(g)); b = NotrTers(SrgbCoz(b));
            TonEsle(ref r, ref g, ref b, hdr, gece);
            r = SrgbYap(r); g = SrgbYap(g); b = SrgbYap(b);
            StilUygula(ref r, ref g, ref b, stil, mac);
        }

        /// <summary>Şerit tabloyu (Boy²×Boy, satır başına mavi dilimler) yarım duyarlıkta doldurur: RGBA. d uzunluğu Boy³×4.</summary>
        public static void Tablo(ushort[] d, Stil stil, int mac, bool hdr, double gece, int satirBas, int satirSon)
        {
            for (int j = satirBas; j < satirSon; j++)
                for (int k = 0; k < Boy; k++)
                    for (int i = 0; i < Boy; i++)
                    {
                        double r = i / (Boy - 1.0), g = j / (Boy - 1.0), b = k / (Boy - 1.0);
                        Goz(ref r, ref g, ref b, stil, mac, hdr, gece);
                        int o = (j * Boy * Boy + k * Boy + i) * 4;
                        d[o] = Yarim(r); d[o + 1] = Yarim(g); d[o + 2] = Yarim(b); d[o + 3] = 0x3C00;
                    }
        }

        /// <summary>0..1 arası sayıyı IEEE yarım duyarlığa çevirir (yuvarlayarak).</summary>
        public static ushort Yarim(double v)
        {
            if (!(v > 0)) return 0;
            if (v >= 1) return 0x3C00;
            int e = 0; while (v < 1 && e > -14) { v *= 2; e--; }
            if (v < 1) return (ushort)Math.Round(v * 1024);         // normal altı
            int m = (int)Math.Round((v - 1) * 1024); if (m == 1024) { m = 0; e++; }
            return (ushort)((e + 15) << 10 | m);
        }

        public static double YarimCoz(ushort h) { int e = h >> 10 & 31, m = h & 1023; return e == 0 ? m / 1024.0 * Math.Pow(2, -14) : (1 + m / 1024.0) * Math.Pow(2, e - 15); }

        /// <summary>
        /// Ekranda istenen renk için sahneye yazılacak doğrusal renk (ton eşlemenin tersi). Web'de sis ve bazı gök renkleri ton eşlemeden SONRA karışır;
        /// Unity'de sis ton eşlemeden öncedir. Girdi web'in ekrana yazdığı sayı (sRGB, stil öncesi), çıktı RenderSettings.fogColor için doğrusal renk.
        /// </summary>
        public static void EkranTers(ref double r, ref double g, ref double b, double pozlama)
        {
            r = SrgbCoz(Kes(r, 0, 0.995)); g = SrgbCoz(Kes(g, 0, 0.995)); b = SrgbCoz(Kes(b, 0, 0.995));
            Carp(BT, ref r, ref g, ref b); r = RrtTers(r); g = RrtTers(g); b = RrtTers(b); Carp(AT, ref r, ref g, ref b);
            double k = 0.6 / Math.Max(1e-3, pozlama); r = Math.Max(0, r * k); g = Math.Max(0, g * k); b = Math.Max(0, b * k);
        }

        static double RrtTers(double y)
        {
            y = Kes(y, 0, 1); double a = 0.983729 * y - 1, b = 0.4329510 * y - 0.0245786, c = 0.238081 * y + 0.000090537;
            return Math.Max(0, (-b - Math.Sqrt(Math.Max(0, b * b - 4 * a * c))) / (2 * a));
        }

        static void Carp(double[] m, ref double r, ref double g, ref double b) { double x = m[0] * r + m[1] * g + m[2] * b, y = m[3] * r + m[4] * g + m[5] * b, z = m[6] * r + m[7] * g + m[8] * b; r = x; g = y; b = z; }
        static readonly double[] AT = Tersi(0.59719, 0.35458, 0.04823, 0.07600, 0.90834, 0.01566, 0.02840, 0.13383, 0.83777), BT = Tersi(1.60475, -0.53108, -0.07367, -0.10208, 1.10813, -0.00605, -0.00327, -0.07276, 1.07602);
        static double[] Tersi(double a, double b, double c, double d, double e, double f, double g, double h, double i)
        {
            double A = e * i - f * h, B = f * g - d * i, C = d * h - e * g, t = 1 / (a * A + b * B + c * C);
            return new[] { A * t, (c * h - b * i) * t, (b * f - c * e) * t, B * t, (a * i - c * g) * t, (c * d - a * f) * t, C * t, (b * g - a * h) * t, (a * e - b * d) * t };
        }
    }
}
