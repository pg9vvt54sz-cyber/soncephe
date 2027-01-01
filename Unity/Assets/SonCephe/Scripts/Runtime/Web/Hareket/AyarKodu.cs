using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Paylaşım kodları (web/kod118.js): SCB1 düğme düzeni, SCH1 hassasiyet. Web'de kopyalanan kod burada, buradaki orada aynen çalışır.
    /// Kod başkasından gelir: okunan her değer sınırlanır, tanınmayan düğme atlanır, bozuk ya da eksik kod hiç uygulanmaz.
    /// </summary>
    public static class AyarKodu
    {
        /// <summary>Sıra değişmez, yeni düğme yalnız sona eklenir.</summary>
        public static readonly string[] Dugmeler = { "joy", "bFire", "bFire2", "bAim", "bYan", "bDur", "zmK", "bReload", "bJump", "bCrouch", "bProne", "bLeanL", "bLeanR", "bKnife", "bKos", "bJest", "bUse", "bCam", "bGoz", "bOmuz", "bElD", "bBag", "bSpk", "bMic", "sMed", "sNade", "s1", "s2", "s3", "yazB", "mm", "pauseBtn", "bBil", "aGor", "pick", "bAct", "bChute", "compass", "bIsr" };
        public static readonly string[] SX = { "tpp", "fpp", "tppOmuz", "fppOmuz", "demir", "kirmizi", "yan", "x2", "x3", "x4", "x6", "x8" };
        public static readonly string[] GX = { "tpp", "fpp", "demir", "kirmizi", "yan", "x2", "x3", "x4", "x6", "x8" };
        const string Kenar = "bso", On64 = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";

        /// <summary>Bir düğmenin yeri: kx/ky kenar (b: baştan, s: sondan, o: ortadan), x/y uzaklık (px, 844×390 düzeni), s ölçek, a saydamlık, g gizli.</summary>
        public struct Yer { public char kx, ky; public double x, y, s, a; public bool g; }

        static void Ozet(List<byte> B, int n, out byte a, out byte b)
        {
            uint h = 2166136261; for (int i = 0; i < n; i++) h = unchecked((h ^ B[i]) * 16777619u);
            h ^= h >> 15; a = (byte)(h & 255); b = (byte)(h >> 8 & 255);
        }

        static string Yaz(string on, List<byte> B)
        {
            Ozet(B, B.Count, out var a, out var b); B.Add(a); B.Add(b);
            var s = new System.Text.StringBuilder(on);
            for (int i = 0; i < B.Count; i += 3)
            {
                int k = B.Count - i, v = B[i] << 16 | (k > 1 ? B[i + 1] << 8 : 0) | (k > 2 ? B[i + 2] : 0);
                s.Append(On64[v >> 18 & 63]).Append(On64[v >> 12 & 63]); if (k > 1) s.Append(On64[v >> 6 & 63]); if (k > 2) s.Append(On64[v & 63]);
            }
            return s.ToString();
        }

        static List<byte> Oku(string on, string kod)
        {
            if (string.IsNullOrEmpty(kod)) return null;
            var t = new System.Text.StringBuilder(); foreach (char c in kod) if (!char.IsWhiteSpace(c)) t.Append(c);
            string m = t.ToString(); int i = m.ToUpperInvariant().IndexOf(on, StringComparison.Ordinal); if (i < 0) return null;
            int bas = i + on.Length, son = bas; while (son < m.Length && On64.IndexOf(m[son]) >= 0) son++;
            int n = son - bas; if (n < 3 || n > 900 || n % 4 == 1) return null;
            var B = new List<byte>(n); int v = 0, bit = 0;
            for (int j = bas; j < son; j++) { v = v << 6 | On64.IndexOf(m[j]); bit += 6; if (bit >= 8) { bit -= 8; B.Add((byte)(v >> bit & 255)); v &= (1 << bit) - 1; } }
            if (B.Count < 2) return null;
            Ozet(B, B.Count - 2, out var a, out var b); if (B[B.Count - 2] != a || B[B.Count - 1] != b) return null;
            B.RemoveRange(B.Count - 2, 2); return B;
        }

        static void Iki(List<byte> B, int v) { B.Add((byte)(v & 255)); B.Add((byte)(v >> 8 & 255)); }
        static int Kis(double v, int a, int b) => (int)HM.Kis(HM.Yuvarla(v), a, b);

        public static string DugmeKodu(IReadOnlyList<KeyValuePair<string, Yer>> L)
        {
            var B = new List<byte>();
            for (int j = 0; j < L.Count; j++)
            {
                int n = Array.IndexOf(Dugmeler, L[j].Key); if (n < 0) continue; var c = L[j].Value;
                B.Add((byte)(n | (c.g ? 128 : 0)));
                Iki(B, Math.Max(0, Kenar.IndexOf(c.kx)) << 14 | Kis(c.x * 2, -8191, 8191) + 8191); Iki(B, Math.Max(0, Kenar.IndexOf(c.ky)) << 14 | Kis(c.y * 2, -8191, 8191) + 8191);
                B.Add((byte)Kis(c.s * 100, 50, 200)); B.Add((byte)Kis(c.a * 100, 15, 100));
            }
            return Yaz("SCB1.", B);
        }

        /// <summary>kal: gizlenemeyen düğmeler. Bozuk kodda null.</summary>
        public static Dictionary<string, Yer> DugmeOku(string kod, ICollection<string> kal)
        {
            var B = Oku("SCB1.", kod); if (B == null || B.Count % 7 != 0) return null;
            var L = new Dictionary<string, Yer>();
            for (int i = 0; i < B.Count; i += 7)
            {
                int n = B[i] & 127; if (n >= Dugmeler.Length) continue; string id = Dugmeler[n]; var y = new Yer();
                int v = B[i + 1] | B[i + 2] << 8; y.kx = v >> 14 < 3 ? Kenar[v >> 14] : 'o'; y.x = ((v & 16383) - 8191) / 2.0;
                v = B[i + 3] | B[i + 4] << 8; y.ky = v >> 14 < 3 ? Kenar[v >> 14] : 'o'; y.y = ((v & 16383) - 8191) / 2.0;
                y.s = HM.Kis(B[i + 5] / 100.0, .5, 2); y.a = HM.Kis(B[i + 6] / 100.0, .15, 1); y.g = (B[i] & 128) != 0 && (kal == null || !kal.Contains(id)); L[id] = y;
            }
            return L;
        }

        public static string HassasKodu(Hassasiyet h)
        {
            var B = new List<byte> { (byte)((h.ters ? 4 : 0) | (h.jiroTersX ? 8 : 0) | (h.jiroTersY ? 16 : 0)), (byte)Kis((h.dikey != 0 ? h.dikey : 1) * 100, 50, 150) };
            for (int k = 0; k < SX.Length; k++) { Iki(B, Kis(h.sx[k, 0], 1, 300)); if (k > 3) Iki(B, Kis(h.sx[k, 1], 1, 300)); }
            for (int k = 0; k < GX.Length; k++) Iki(B, Kis(h.gx[k], 1, 400));
            return Yaz("SCH1.", B);
        }

        /// <summary>Bozuk kodda null.</summary>
        public static Hassasiyet HassasOku(string kod)
        {
            var B = Oku("SCH1.", kod); if (B == null || B.Count != 2 + 20 * 2 + GX.Length * 2) return null;
            int i = 2; double Al(int en) { int v = B[i] | B[i + 1] << 8; i += 2; return HM.Kis(v, 1, en); }
            var h = new Hassasiyet { ters = (B[0] & 4) != 0, jiroTersX = (B[0] & 8) != 0, jiroTersY = (B[0] & 16) != 0, dikey = HM.Kis(B[1] / 100.0, .5, 1.5) };
            for (int k = 0; k < SX.Length; k++) { h.sx[k, 0] = Al(300); h.sx[k, 1] = k > 3 ? Al(300) : h.sx[k, 0]; }
            for (int k = 0; k < GX.Length; k++) h.gx[k] = Al(400);
            return h;
        }
    }

    /// <summary>Bakış ve jiroskop hassasiyetleri, yüzde (web/game.js settings.sx, gx). sx[k,0] dürbün modu, sx[k,1] ateş ederken; ilk dört değerin tek sayısı vardır.</summary>
    public sealed class Hassasiyet
    {
        public readonly double[,] sx = new double[12, 2]; public readonly double[] gx = new double[10];
        public double dikey = 1; public bool ters, jiroTersX, jiroTersY;
        // game.js SENS_DEF, GYRO_DEF
        static readonly double[] SDef = { 120, 90, 120, 91, 70, 70, 75, 65, 70, 72, 75, 75 }, GDef = { 120, 120, 100, 100, 105, 90, 80, 70, 60, 50 };
        public Hassasiyet() { for (int i = 0; i < 12; i++) sx[i, 0] = sx[i, 1] = SDef[i]; for (int i = 0; i < 10; i++) gx[i] = GDef[i]; }
        public static int SNo(string k) { int i = Array.IndexOf(AyarKodu.SX, k); return i < 0 ? 5 : i; } // tanınmayan dürbün: refleks
        public static int GNo(string k) => Array.IndexOf(AyarKodu.GX, k);

        /// <summary>game.js sensNow. durbun: takılı dürbünün adı (demir, kirmizi, x3…); fovOran: anlık/taban görüş açısı.</summary>
        public double Simdi(bool elDurbunu, bool nisan, string durbun, bool ates, bool fpp, double fovOran)
        {
            if (elDurbunu) return sx[11, 0] / 100 * Math.Min(1, fovOran * 1.25);
            if (nisan) return sx[SNo(durbun), ates ? 1 : 0] / 100 * fovOran;
            return sx[(ates ? 2 : 0) + (fpp ? 1 : 0), 0] / 100;
        }

        /// <summary>game.js onMotion: derece/sn → radyan çarpanı (dt hariç). oran: 6x/8x kısılınca en çok büyütme / anlık büyütme.</summary>
        public double Jiro(bool elDurbunu, bool nisan, string durbun, bool fpp, double oran)
        {
            int k = elDurbunu ? 9 : nisan ? GNo(durbun) : fpp ? 1 : 0; double v = k < 0 ? 100 : gx[k];
            return v / 100 * HM.PI / 180 * (nisan && oran > 1 ? Math.Sqrt(oran) : 1);
        }
    }
}
