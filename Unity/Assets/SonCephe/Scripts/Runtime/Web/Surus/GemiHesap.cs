using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Surus
{
    /// <summary>3×4 dönüşüm, web ekseninde (three.js Matrix4'ün ilk üç satırı). Unity'ye <see cref="Parca"/> ile geçer.</summary>
    public struct Donusum
    {
        public double a0, a1, a2, a3, b0, b1, b2, b3, c0, c1, c2, c3;
        public static Donusum Tasi(double x, double y, double z) => new Donusum { a0 = 1, b1 = 1, c2 = 1, a3 = x, b3 = y, c3 = z };
        /// <summary>three.js Euler 'YXZ': önce z (yatış), sonra x (eğim), sonra y (yön).</summary>
        public static Donusum Yxz(double px, double py, double pz, double x, double y, double z)
        {
            double a = Math.Cos(x), b = Math.Sin(x), c = Math.Cos(y), d = Math.Sin(y), e = Math.Cos(z), f = Math.Sin(z); return new Donusum { a0 = c * e + d * b * f, a1 = d * b * e - c * f, a2 = a * d, b0 = a * f, b1 = a * e, b2 = -b, c0 = c * b * f - d * e, c1 = d * f + c * b * e, c2 = a * c, a3 = px, b3 = py, c3 = pz };
        }
        public static Donusum operator *(Donusum p, Donusum q) => new Donusum
        {
            a0 = p.a0 * q.a0 + p.a1 * q.b0 + p.a2 * q.c0, a1 = p.a0 * q.a1 + p.a1 * q.b1 + p.a2 * q.c1, a2 = p.a0 * q.a2 + p.a1 * q.b2 + p.a2 * q.c2, a3 = p.a0 * q.a3 + p.a1 * q.b3 + p.a2 * q.c3 + p.a3,
            b0 = p.b0 * q.a0 + p.b1 * q.b0 + p.b2 * q.c0, b1 = p.b0 * q.a1 + p.b1 * q.b1 + p.b2 * q.c1, b2 = p.b0 * q.a2 + p.b1 * q.b2 + p.b2 * q.c2, b3 = p.b0 * q.a3 + p.b1 * q.b3 + p.b2 * q.c3 + p.b3,
            c0 = p.c0 * q.a0 + p.c1 * q.b0 + p.c2 * q.c0, c1 = p.c0 * q.a1 + p.c1 * q.b1 + p.c2 * q.c1, c2 = p.c0 * q.a2 + p.c1 * q.b2 + p.c2 * q.c2, c3 = p.c0 * q.a3 + p.c1 * q.b3 + p.c2 * q.c3 + p.c3
        };
        public void Nokta(double x, double y, double z, Nokta o) { o.x = a0 * x + a1 * y + a2 * z + a3; o.y = b0 * x + b1 * y + b2 * z + b3; o.z = c0 * x + c1 * y + c2 * z + c3; }
        /// <summary>Takım modelinin Unity dönüşümü: ağlar da yansıtılmış olduğundan M, x ekseninin iki yanından çarpılır. s: modelin ölçeği.</summary>
        public UnityEngine.Matrix4x4 Parca(double s = 1)
        {
            var m = default(UnityEngine.Matrix4x4); m.m00 = (float)(a0 * s); m.m01 = -(float)(a1 * s); m.m02 = -(float)(a2 * s); m.m03 = -(float)a3; m.m10 = -(float)(b0 * s); m.m11 = (float)(b1 * s); m.m12 = (float)(b2 * s); m.m13 = (float)b3; m.m20 = -(float)(c0 * s); m.m21 = (float)(c1 * s); m.m22 = (float)(c2 * s); m.m23 = (float)c3; m.m33 = 1f; return m;
        }
    }

    public sealed class GemiKulesi { /// <summary>a, e sunucunun (ya da nişancının) yönü ve yükselişi; ca, ce çizilen; hz dolma anı; at atıştan beri geçen süre.</summary>
        public double a, e, ca, ce, hz = -99, at = 99; public int n; }

    /// <summary>Savaş gemisinin durumu ve görünen yeri (web/gemi1915.js). h* sunucunun yürüttüğü yer, x z yaw v w yumuşatılmış hâli.</summary>
    public sealed class Gemi
    {
        public struct Iz { public double x, z, yx, yz, t, v; }
        public int i, can = 100, hal, bc; public bool s; public double x, z, yaw, v, w, hx, hz, hyaw, hv, hw, g, d, bt, u = 1e9, dT, sT; public int[] kol = Array.Empty<int>(); public readonly GemiKulesi[] K = { new GemiKulesi(), new GemiKulesi() }; public Donusum m; public readonly List<Iz> iz = new List<Iz>();
        /// <summary>Aldığı isabet ve yanan yerler, gemi ekseninde [x, y, z, boy] · yb: alevlerin çizilen boyu · yat: vurulan yana yatış · gorunur: üstündeki yazı görülebilir.</summary>
        public int isabet; public double[][] yanan = Array.Empty<double[]>(); public readonly double[] yb = new double[GemiHesap.Isabet]; public double yat; public bool gorunur;

        public static Gemi Kur(MacGemisi o) { var q = new Gemi { i = o.No, can = o.Can, hal = o.Hal, bt = o.BatmaSn, g = o.Gaz, d = o.Dumen, kol = o.Koltuk, isabet = o.Isabet, yanan = o.Yanan }; q.Koy(o.X, o.Z, o.Yon, o.Hiz, o.Donus); for (int t = 0; t < 2; t++) { var k = q.K[t]; k.a = k.ca = o.KuleYon[t]; k.e = k.ce = o.KuleEgim[t]; k.n = o.KuleMermi[t]; } q.Matris(0); return q; }
        void Koy(double X, double Z, double Yon, double V, double W) { x = hx = X; z = hz = Z; yaw = hyaw = Yon; v = hv = V; w = hw = W; }
        /// <summary>gmS: sunucunun yeni durumu.</summary>
        public void Durum(GemiDurumu m) { hx = m.X; hz = m.Z; hyaw = m.Yon; hv = m.Hiz; hw = m.Donus; g = m.Gaz; d = m.Dumen; can = m.Can; s = m.Sig; if (m.Hal != hal) { hal = m.Hal; if (hal == 2) iz.Clear(); } if (m.BatmaSn >= 0 && Math.Abs(m.BatmaSn - bt) > 1) bt = m.BatmaSn; }
        /// <summary>gmG: gemi bağlama yerinde yeniden doğdu.</summary>
        public void Yenile(GemiDurumu m) { Koy(m.X, m.Z, m.Yon, 0, 0); g = d = bt = 0; hal = isabet = 0; can = 100; yanan = Array.Empty<double[]>(); s = false; iz.Clear(); foreach (var k in K) { k.a = k.ca = 0; k.e = k.ce = 4 * GemiHesap.D2; k.n = GemiHesap.Mermi; k.hz = -99; } }
        /// <summary>Yerin yumuşatılması. kule: yerel oyuncunun çevirdiği kule (0, 1); yoksa -1.</summary>
        public void Kare(double dt, double zaman, int kule)
        {
            if (hal == 2) return; if (hal == 1) bt += dt; hyaw += hw * dt; hx += Math.Sin(hyaw) * hv * dt; hz += Math.Cos(hyaw) * hv * dt; double k = 1 - Math.Exp(-dt * 2.6), ex = hx - x, ez = hz - z, k4 = 1 - Math.Exp(-dt * 4); w += (hw - w) * k4; v += (hv - v) * k4;
            if (ex * ex + ez * ez > 900) { x = hx; z = hz; yaw = hyaw; } else { yaw = HM.Sar(yaw + w * dt + HM.Sar(hyaw - yaw) * k); x += Math.Sin(yaw) * v * dt + ex * k; z += Math.Cos(yaw) * v * dt + ez * k; }
            Matris(zaman); for (int t = 0; t < 2; t++) { var q = K[t]; q.at += dt; if (t == kule) continue; double e = 1 - Math.Exp(-dt * 7); q.ca += (q.a - q.ca) * e; q.ce += (q.e - q.ce) * e; }
        }
        public double Cokme => hal == 1 ? Math.Min(7, Math.Pow(Math.Max(0, bt - 4) / 41, 1.6) * 16) : 0;
        /// <summary>Gemi matrisi: yalpa, baş-kıç ve batma yatışı içinde.</summary>
        public void Matris(double zaman)
        {
            double t = zaman + i * 7, h = Math.Min(1, Math.Abs(v) / 6), b = hal == 1 ? HM.Yum(2, 40, bt) : 0, tp = 0; foreach (var q in yanan) tp += q[0] * q[3]; double yn = tp < 0 ? 1 : -1; /* vurulan yana yatar */ yat += ((hal != 0 ? 0 : Math.Max(0, isabet - 2) * .014) - yat) * .02; m = Donusum.Yxz(x, Math.Sin(t * .55) * .07 - Cokme, z, Math.Sin(t * .62) * (.004 + .004 * h) - b * .13 - h * .006 * (v < 0 ? -1 : 1), yaw, Math.Sin(t * .47 + 1) * .010 - w * v * .05 + yn * (b * .42 + yat));
        }
        public Donusum KuleM(int t) => m * Donusum.Yxz(0, GemiHesap.KuleY[t], GemiHesap.KuleZ[t], 0, GemiHesap.KuleW[t] + K[t].ca, 0);
        /// <summary>Namlunun dönüşümü; atıştan sonra geri teper.</summary>
        public Donusum NamluM(int t, Donusum kule) { var q = K[t]; double tp = q.at < .1 ? q.at / .1 : Math.Pow(1 - HM.Kis((q.at - .1) / 1.4, 0, 1), 2); return kule * Donusum.Yxz(0, GemiHesap.NamluY, GemiHesap.NamluZ, -q.ce, 0, 0) * Donusum.Tasi(0, 0, q.at > 5 ? 0 : -.42 * tp); }
        /// <summary>Yalpasız yerel nokta (x iskele, z pruva).</summary>
        public void Duz(double a, double b, out double X, out double Z) { double S = Math.Sin(yaw), c = Math.Cos(yaw); X = x + a * c + b * S; Z = z - a * S + b * c; }
        /// <summary>Tekneye yatay uzaklık (içteyse 0).</summary>
        public double Uzaklik(double px, double pz) { double S = Math.Sin(yaw), c = Math.Cos(yaw), dx = px - x, dz = pz - z, a = dx * c - dz * S, b = dx * S + dz * c, k = HM.Kis(b, -32, 33); return HM.Boy(b - k, Math.Max(0, Math.Abs(a) - GemiHesap.Yari(k))); }
    }

    /// <summary>Savaş gemilerinin sayıları ve hesabı (web/gemi1915.js; sunucu/gemi1915.js ile aynı).</summary>
    public static class GemiHesap
    {
        public const double D2 = Math.PI / 180, V = 150, G = 12, Yon = 135 * D2, Az = -4 * D2, En = 18 * D2, Don = 18 * D2, Dol = 8, Yaricap = 10, Bin = 11, /* duran gemiye kıyıdan sandalla */ Sandal = 50, /* haritadan atışın menzili */ HedefAz = 120, HedefEn = 1500; public const int Mermi = 60, KoltukSayisi = 9, /* bu kadar isabette kullanılmaz */ Isabet = 6;
        /// <summary>Dokuz yer: [x iskele +, ayak y, z pruva +, tür 0 dümen / 1 top / 2 yolcu].</summary>
        public static readonly double[][] Kol = { new[] { 0, 8.29, 7.95, 0 }, new[] { 0, 4.7, 18.1, 1 }, new[] { 0, 4.2, -20.6, 1 }, new[] { 3.9, 8.29, 7.4, 2 }, new[] { -3.9, 8.29, 7.4, 2 }, new[] { 3.3, 5.71, 10.2, 2 }, new[] { -3.3, 5.71, 10.2, 2 }, new[] { 1.6, 3.34, -26.4, 2 }, new[] { -1.6, 3.34, -26.4, 2 } };
        public static int Tur(int k) => (int)Kol[k][3];
        public static readonly double[] KuleY = { 4.58, 4.08 }, KuleZ = { 18.5, -21 }, KuleW = { 0, Math.PI }; public const double NamluZ = 1.6, NamluY = 1.15, NamluBoy = 7.7;
        public static readonly double[][] Baca = { new[] { 0, 16.6, -1.3 }, new[] { 0, 16.6, -6.6 } };
        static readonly double[][] Kutu = { new[] { -6.1, 6.1, -2.7, 3.25, -23, 16 }, new[] { -5.3, 5.3, -2.7, 3.8, 16, 23 }, new[] { -3.5, 3.5, -2.7, 4.3, 23, 28.5 }, new[] { -1.5, 1.5, -2.7, 4.7, 28.5, 33 }, new[] { -4.6, 4.6, -1, 3.2, -28.5, -23 }, new[] { -2.6, 2.6, .2, 3.5, -32.4, -28.5 }, new[] { -4.1, 4.1, 3.2, 5.66, -13, 10.5 }, new[] { -1.75, 1.75, 5.66, 7.95, 7.2, 10.6 }, new[] { -2, 2, 5.66, 8.2, 3.3, 7.2 }, new[] { -2.5, 2.5, 8.12, 8.27, 2.6, 10.9 }, new[] { -5.3, 5.3, 8.12, 8.27, 6.2, 8.4 }, new[] { -1.75, 1.75, 5.66, 7, -8.9, 1.5 }, new[] { -1.2, 1.2, 7, 16.2, -2.5, -.1 }, new[] { -1.2, 1.2, 7, 16.2, -7.8, -5.4 }, new[] { -2.5, 2.5, 3.3, 6.6, 16, 21 }, new[] { -2.5, 2.5, 3.2, 6.1, -23.6, -18.4 } };
        public static readonly string[] Isim = { "HAMİDİYE", "NUSRET", "PEYK", "BERK", "DEMİRHİSAR", "AYDIN REİS" };
        /// <summary>Makine telgrafı.</summary>
        public static readonly string[] YolAdi = { "TAM YOL", "YARIM YOL", "AĞIR YOL", "STOP", "TORNİSTAN" }; public static readonly double[] YolGazi = { 1, .5, .22, 0, -1 };
        public static int YolSirasi(double gaz) { int en = 0; for (int i = 1; i < YolGazi.Length; i++) if (Math.Abs(YolGazi[i] - gaz) < Math.Abs(YolGazi[en] - gaz)) en = i; return en; }
        /// <summary>Yanan gemide güvertenin kaynakları: [x, y, z, tür (1 ateş, 0 duman), boy].</summary>
        public static readonly double[][] Yangin = { new[] { 1.5, 5.6, 9, 1, 4.6 }, new[] { -1.6, 5.8, -3, 1, 5.2 }, new[] { 1.2, 3.5, -15, 1, 4 }, new[] { -2, 3.5, 20, 1, 3.6 }, new[] { 0, 8.4, 4, 1, 3.4 }, new[] { 0, 8.0, 5, 0, 5 }, new[] { 0, 7.0, -9, 0, 5.5 }, new[] { 0, 4.5, 18, 0, 3.6 } };
        /// <summary>Teknenin z'deki yarı eni.</summary>
        public static double Yari(double z) => z > 14 ? 6.2 * Math.Pow(Math.Max(0, 1 - Math.Pow((z - 14) / 19.3, 2)), .8) : z < -22 ? 6.2 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((-22 - z) / 11, 2))) : 6.2;

        static double KutuIsin(double[] K, double ox, double oy, double oz, double dx, double dy, double dz, double en)
        {
            double t0 = 0, t1 = en; for (int i = 0; i < 3; i++) { double o = i == 0 ? ox : i == 1 ? oy : oz, d = i == 0 ? dx : i == 1 ? dy : dz, a = K[i * 2], b = K[i * 2 + 1]; if (Math.Abs(d) < 1e-8) { if (o < a || o > b) return en; continue; } double u = (a - o) / d, v = (b - o) / d; if (u > v) { double w = u; u = v; v = w; } if (u > t0) t0 = u; if (v < t1) t1 = v; if (t0 > t1) return en; } return t0;
        }
        static bool Yok(Gemi g) => g.hal == 2 || g.hal == 1 && g.bt > 12;
        /// <summary>Işının gemilere değdiği uzaklık; değmezse en.</summary>
        public static double Isin(List<Gemi> L, double ox, double oy, double oz, double dx, double dy, double dz, double en)
        {
            for (int i = 0; i < L.Count; i++) { var g = L[i]; if (Yok(g)) continue; double ex = g.x - ox, ez = g.z - oz, yt = dx * dx + dz * dz, t = ex * dx + ez * dz; if (ex * ex + ez * ez - (yt > 1e-9 ? t * t / yt : 0) > 1200 || t < -35 || t > en + 35) continue; double s = Math.Sin(g.yaw), c = Math.Cos(g.yaw), px = -ex * c + ez * s, pz = -ex * s - ez * c, vx = dx * c - dz * s, vz = dx * s + dz * c; foreach (var K in Kutu) en = KutuIsin(K, px, oy, pz, vx, dy, vz, en); } return en;
        }
        /// <summary>Gövde yürüyeni ve yüzeni dışarı iter.</summary>
        public static void It(List<Gemi> L, Nokta p, double r, double y)
        {
            if (y > 4.5) return; for (int i = 0; i < L.Count; i++) { var g = L[i]; if (Yok(g) || Math.Abs(p.x - g.x) > 36 || Math.Abs(p.z - g.z) > 36) continue; double s = Math.Sin(g.yaw), c = Math.Cos(g.yaw), dx = p.x - g.x, dz = p.z - g.z, a = dx * c - dz * s, b = dx * s + dz * c; if (b < -33 || b > 34) continue; double w = Yari(b) + r; if (Math.Abs(a) < w) { double q = a < 0 ? -w : w; p.x = g.x + q * c + b * s; p.z = g.z - q * s + b * c; } }
        }

        static double Yer(ISurusDunyasi d, double x, double z, double y) => Math.Max(0, d.Zemin(x, z, y + 2.5));
        /// <summary>Merminin varacağı yer: deniz yüzü, kara ya da önüne çıkan engel.</summary>
        public static void Varis(ISurusDunyasi d, AgirMermi s)
        {
            double ox = s.x0, oy = s.y0, oz = s.z0; for (double t = .06; t < 30; t += .06 + (t > 1 ? .05 : 0))
            {
                double x = s.x0 + s.vx * t, y = s.y0 + s.vy * t - s.g * t * t / 2, z = s.z0 + s.vz * t; bool vur = y < Yer(d, x, z, y); if (!vur) { double ex = x - ox, ey = y - oy, ez = z - oz, L = Math.Sqrt(ex * ex + ey * ey + ez * ez); vur = d.Isin(ox, oy, oz, ex / L, ey / L, ez / L, L) < L; }
                if (vur) { double lo = 0, hi = 1; for (int k = 0; k < 5; k++) { double o = (lo + hi) / 2; if (oy + (y - oy) * o < Yer(d, ox + (x - ox) * o, oz + (z - oz) * o, oy + (y - oy) * o)) hi = o; else lo = o; } s.T = t; s.tx = ox + (x - ox) * hi; s.ty = oy + (y - oy) * hi; s.tz = oz + (z - oz) * hi; return; }
                ox = x; oy = y; oz = z;
            }
            s.T = 30; s.tx = ox; s.ty = Math.Max(0, oy); s.tz = oz;
        }
        /// <summary>Nişan kestirimi: iki namlunun ortasından.</summary>
        public static void Yol(ISurusDunyasi d, Gemi g, int t, double a, double e, AgirMermi s)
        {
            double w = g.yaw + KuleW[t] + a, c = Math.Cos(e), dx = Math.Sin(w) * c, dy = Math.Sin(e), dz = Math.Cos(w) * c, gs = Math.Sin(g.yaw), gc = Math.Cos(g.yaw); s.g = G; s.x0 = g.x + gs * KuleZ[t] + Math.Sin(w) * NamluZ + dx * NamluBoy; s.y0 = KuleY[t] + NamluY + dy * NamluBoy; s.z0 = g.z + gc * KuleZ[t] + Math.Cos(w) * NamluZ + dz * NamluBoy; s.vx = dx * V + gs * g.v; s.vy = dy * V; s.vz = dz * V + gc * g.v; Varis(d, s);
        }

        /// <summary>Makine kolu: çubuk ileri-geri itilince yürür ve orada kalır; 0'da, çubuk bırakılana kadar bekler. bek: beklenen yön.</summary>
        public static double Gaz(double gaz, double my, double dt, ref double bek)
        {
            double il = Math.Abs(my) > .35 ? my : 0; if (il == 0) { bek = 0; return gaz; } if (gaz == 0 && bek == Math.Sign(il)) return gaz; double e = gaz; gaz = HM.Kis(gaz + il * dt * 1.2, -1, 1); if (e != 0 && Math.Sign(e) != Math.Sign(gaz)) { gaz = 0; bek = Math.Sign(il); } return gaz;
        }
        /// <summary>Pusula yönü (derece, kuzey 0).</summary>
        public static int Rota(double yaw) => (int)(((180 - HM.Yuvarla(yaw / D2)) % 360 + 360) % 360);
    }
}
