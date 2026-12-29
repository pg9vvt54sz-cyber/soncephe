using System;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Çanakkale siperlerinin dökümü (sayfa/siperdok.js). Kit parçalarının yerleşimi işlem (Op) olarak, elle örülen yüzeyler köşe olarak gelir; ikisini SiperOrucu birleştirir.
    /// Koordinatlar WEB düzenindedir.
    /// </summary>
    public sealed class SiperPaketi
    {
        /// <summary>Dilim türleri (siperdok.js TUR).</summary>
        public const int L0 = 0, L0G = 1, L1 = 2, Torba = 3, TorbaY = 4, L1G = 5, Tel = 6, TelG = 7, L2 = 8;
        public const int Opn = 22, Dn = 23;

        public readonly int Bi, Bj; public readonly float[] Kare, Kare2; public readonly int[] Dilim; public readonly int DilimSayi;
        internal readonly float[] Op; internal readonly int[] Oi, Opt; internal readonly short[] P, U; internal readonly sbyte[] N; internal readonly byte[] M, C; internal readonly ushort[] I; internal readonly int[] UYer;
        /// <summary>Arazi kesikleri: adım, a, b, cy, köşe başı, köşe, dizin başı, dizin (8'li).</summary>
        public readonly int[] Kesik; internal readonly short[] Kv; internal readonly sbyte[] Kn; internal readonly ushort[] Ki;

        public SiperPaketi(HaritaPaketi p)
        {
            var b = p.L("bolge"); if (b.Count == 2) { Bi = (int)HaritaPaketi.Sayi(b[0]); Bj = (int)HaritaPaketi.Sayi(b[1]); }
            Kare = p.F4("kare"); Kare2 = p.F4("kare2"); Dilim = Sutun(p.I4("dilim"), Dn); DilimSayi = Dilim.Length / Dn;
            Op = Duz(p.F4("op"), Opn); Oi = Sutun(p.I4("oi"), 1); Opt = p.I4("opt");
            P = Sutun(p.I2("p"), 3); N = Sutun(p.S1("n"), 3); M = p.U1("m"); U = Sutun(p.I2("u"), 2); C = Sutun(p.U1("c"), 4); I = Isaretsiz(Sutun(p.I2("i"), 1));
            UYer = new int[M.Length]; for (int i = 0, k = 0; i < M.Length; i++) UYer[i] = M[i] == 0 ? k++ : -1;
            Kesik = p.Var("kesik") ? p.I4("kesik") : Array.Empty<int>(); if (Kesik.Length > 0) { Kv = Sutun(p.I2("kv"), 3); Kn = Sutun(p.S1("kn"), 3); Ki = Isaretsiz(Sutun(p.I2("ki"), 1)); }
        }

        // sütun sütun, komşu farkı alınmış diziyi satır düzenine çevirir (siperdok.js sutun)
        public static int[] Sutun(int[] a, int k) { int n = a.Length / k, o = 0; var r = new int[a.Length]; for (int c = 0; c < k; c++) { int e = 0; for (int i = 0; i < n; i++) r[i * k + c] = e = unchecked(e + a[o++]); } return r; }
        public static short[] Sutun(short[] a, int k) { int n = a.Length / k, o = 0; var r = new short[a.Length]; for (int c = 0; c < k; c++) { short e = 0; for (int i = 0; i < n; i++) r[i * k + c] = e = unchecked((short)(e + a[o++])); } return r; }
        public static sbyte[] Sutun(sbyte[] a, int k) { int n = a.Length / k, o = 0; var r = new sbyte[a.Length]; for (int c = 0; c < k; c++) { sbyte e = 0; for (int i = 0; i < n; i++) r[i * k + c] = e = unchecked((sbyte)(e + a[o++])); } return r; }
        public static byte[] Sutun(byte[] a, int k) { int n = a.Length / k, o = 0; var r = new byte[a.Length]; for (int c = 0; c < k; c++) { byte e = 0; for (int i = 0; i < n; i++) r[i * k + c] = e = unchecked((byte)(e + a[o++])); } return r; }
        static float[] Duz(float[] a, int k) { int n = a.Length / k, o = 0; var r = new float[a.Length]; for (int c = 0; c < k; c++) for (int i = 0; i < n; i++) r[i * k + c] = a[o++]; return r; }
        static ushort[] Isaretsiz(short[] a) { var r = new ushort[a.Length]; Buffer.BlockCopy(a, 0, r, 0, a.Length * 2); return r; }
    }

    /// <summary>İşlemlerin başvurduğu kit parçaları (duvar, torba, tahta yol, basamak, tel…).</summary>
    public sealed class SiperParcalari
    {
        public readonly int Sayi; internal readonly int[] Liste; internal readonly float[] P, N, U; internal readonly byte[] C; internal readonly ushort[] I; public readonly int Zemin, Isik; public readonly double Zo;
        public SiperParcalari(HaritaPaketi p) { Sayi = (int)p.S("say"); var s = SonCephe.Map.SCJson.O(p.Bilgi["sec"]); Zemin = (int)HaritaPaketi.Sayi(s["zemin"]); Isik = (int)HaritaPaketi.Sayi(s["isik"]); Zo = p.S("zO"); Liste = p.I4("liste"); P = p.F4("p"); N = p.F4("n"); U = p.F4("u"); C = p.U1("c"); I = p.U2("i"); }
    }
}
