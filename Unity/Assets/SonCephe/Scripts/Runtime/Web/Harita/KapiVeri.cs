using System;
using System.Collections.Generic;
using SonCephe.Map;

namespace SonCephe.Web.Harita
{
    /// <summary>Kapıların saf verisi ve kuralları (kapiveri50.js). WEB koordinatı. Durum: 0 kapalı, 1 artı yöne açık, 2 eksi yöne açık, 3 kapı yok, 4 kırık, menteşede asılı.</summary>
    public sealed class KapiVeri
    {
        public const double Sure = .35, Kalin = .05, KutuEn = .07;
        public int No, Ev, Kat, Eks, Me, Ilk, Ce, Yon; public string Tur; public bool Ic, Iki; public double X, Z, Y, Yb, H, Hb, W, Wb, Th, Renk;

        /// <summary>Paketteki satır: [ev, tür, kat, iç, x, z, y, yb, h, hb, w, wb, th, eks, iki, me, ilk, ce, renk, yön].</summary>
        public static KapiVeri[] Oku(List<object> L)
        {
            var o = new KapiVeri[L.Count];
            for (int i = 0; i < o.Length; i++) { var r = SCJson.L(L[i]); double S(int k) => HaritaPaketi.Sayi(r[k]); o[i] = new KapiVeri { No = i, Ev = (int)S(0), Tur = SCJson.S(r[1]), Kat = (int)S(2), Ic = S(3) > 0, X = S(4), Z = S(5), Y = S(6), Yb = S(7), H = S(8), Hb = S(9), W = S(10), Wb = S(11), Th = S(12), Eks = (int)S(13), Iki = S(14) > 0, Me = (int)S(15), Ilk = (int)S(16), Ce = (int)S(17), Renk = S(18), Yon = (int)S(19) }; }
            return o;
        }

        public int KanatSayisi => Iki ? 2 : 1;
        /// <summary>Kanat: menteşe noktası, kapalıyken serbest uca giden birim yön, uzunluk.</summary>
        public void Kanat(int j, out double hx, out double hz, out double dx, out double dz, out double uz)
        {
            int ex = Eks != 0 ? 0 : 1, ez = Eks != 0 ? 1 : 0; double y = W / 2; int s = Iki ? j == 0 ? 1 : -1 : Me;
            hx = X + ex * s * y; hz = Z + ez * s * y; dx = -ex * s; dz = -ez * s; uz = Iki ? y - .006 : W - .008;
        }
        /// <summary>Kanadın çarpışma kutusu; bu durumda kutusu yoksa false.</summary>
        public bool Kutu(int durum, int j, out double x0, out double x1, out double z0, out double z1, out double y0, out double y1)
        {
            x0 = x1 = z0 = z1 = y0 = 0; y1 = Y + H; if (durum == 3 || durum < 0) return false; double e = KutuEn / 2; int ex = Eks != 0 ? 0 : 1, ez = Eks != 0 ? 1 : 0;
            if (durum == 0) { if (j > 0) return false; y0 = Yb - (Ic ? 0 : .3); x0 = X - ex * W / 2 - ez * e; x1 = X + ex * W / 2 + ez * e; z0 = Z - ez * W / 2 - ex * e; z1 = Z + ez * W / 2 + ex * e; return true; }
            int s = (durum == 4 ? Yon : durum) == 1 ? 1 : -1; Kanat(j, out var hx, out var hz, out var dx, out var dz, out var l); double ax = hx + dx * KutuEn / 2, az = hz + dz * KutuEn / 2, bx = ax + ez * s * l, bz = az + ex * s * l;
            x0 = Math.Min(ax, bx) - ex * e; x1 = Math.Max(ax, bx) + ex * e; z0 = Math.Min(az, bz) - ez * e; z1 = Math.Max(az, bz) + ez * e; y0 = Yb; return true;
        }
        public int Yan(double x, double z) => (Eks != 0 ? x - X : z - Z) >= 0 ? 1 : -1;
        /// <summary>(x, z)'deki kişinin açacağı yön: kendinden öteye.</summary>
        public int AcYonu(double x, double z) => Yan(x, z) > 0 ? 2 : 1;
        /// <summary>Boşlukta duran var mı (kapanmayı durdurur).</summary>
        public bool Arada(double x, double y, double z, double r = .42) { double n = Eks != 0 ? x - X : z - Z, u = Eks != 0 ? z - Z : x - X; return Math.Abs(n) < r && Math.Abs(u) < W / 2 + .15 && y > Yb - 1.6 && y < Y + H - .2; }

        /// <summary>Kapı listesinin özeti: sunucununkiyle (B.kp.h) aynıysa numaralar aynıdır.</summary>
        public static string Ozet(IReadOnlyList<KapiVeri> K)
        {
            int h = K.Count; double Yuv(double v) => Math.Floor(v + .5);
            foreach (var k in K) h = unchecked((h ^ (int)(long)Yuv(k.X * 50) ^ (int)(long)(Yuv(k.Z * 50) * 7) ^ (int)(long)Yuv(k.W * 500) ^ k.Ilk * 131 ^ k.Me * 17) * 0x01000193);
            return Otuzalti((uint)h);
        }
        internal static string Otuzalti(uint v) { if (v == 0) return "0"; var c = new char[8]; int i = 8; while (v > 0) { uint r = v % 36; c[--i] = (char)(r < 10 ? '0' + r : 'a' + r - 10); v /= 36; } return new string(c, i, 8 - i); }
    }
}
