using System;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Arazi parçasının ağı (buyuk.js araziDilim): boy/adım ızgarası, çevresinde komşu kademeyle arasını kapatan etek. Siperin geçtiği parçalarda aktarımda hazırlanmış kesik (eklenen köşeler + yeni dizin) uygulanır.
    /// Çıktı Unity eksenindedir, konum parçanın ortasına ve Cy yüksekliğine göredir. Motor bağımsızdır, iş parçacığında çalışır.
    /// </summary>
    public sealed class AraziOrucu
    {
        public const int N = 32, En = N + 3; // 32 aralık + iki yanda etek
        public float[] P = new float[En * En * 3 * 2]; public short[] Nr = new short[En * En * 4 * 2]; public ushort[] I = new ushort[(En - 1) * (En - 1) * 6 * 2]; public int Nv, Ni; public double Cx, Cy, Cz; public float EnAz, EnCok;
        static readonly ushort[] Duz = Izgara(); readonly double[] _h = new double[En * En]; readonly AraziVeri _a;
        public AraziOrucu(AraziVeri a) { _a = a; }

        static ushort[] Izgara()
        {
            var o = new ushort[(En - 1) * (En - 1) * 6]; int q = 0;
            for (int j = 0; j < En - 1; j++) for (int i = 0; i < En - 1; i++) { int a = j * En + i; o[q++] = (ushort)a; o[q++] = (ushort)(a + 1); o[q++] = (ushort)(a + En); o[q++] = (ushort)(a + 1); o[q++] = (ushort)(a + En + 1); o[q++] = (ushort)(a + En); }
            return o;
        }
        static short S16(double v) => (short)Math.Round(v * 32767);
        static int Kis(int v) => v < 0 ? 0 : v > N ? N : v;

        /// <param name="p">Bölge paketi (kesikler için) ya da null.</param><param name="kesik">SiperPaketi.Kesik içindeki sıra ya da −1.</param>
        public void Kur(double x0, double z0, double adm, SiperPaketi p, int kesik)
        {
            double boy = N * adm; Cx = x0 + boy / 2; Cz = z0 + boy / 2; Cy = kesik >= 0 ? p.Kesik[kesik * 8 + 3] : Math.Round(_a.Al(Cx, Cz)); float az = 1e9f, cok = -1e9f;
            for (int j = -1; j <= N + 1; j++) for (int i = -1; i <= N + 1; i++) _h[(j + 1) * En + i + 1] = _a.Al(x0 + i * adm, z0 + j * adm);
            int v = 0; for (int j = -1; j <= N + 1; j++) for (int i = -1; i <= N + 1; i++, v++)
                {
                    bool etek = i < 0 || j < 0 || i > N || j > N; int ki = Kis(i), kj = Kis(j), at = (kj + 1) * En + ki + 1; float y = (float)(_h[at] - (etek ? adm * .9 : 0) - Cy); P[v * 3] = (float)-(ki * adm - boy / 2); P[v * 3 + 1] = y; P[v * 3 + 2] = (float)(kj * adm - boy / 2); if (y < az) az = y; if (y > cok) cok = y;
                    double nx = _h[at - 1] - _h[at + 1], nz = _h[at - En] - _h[at + En], l = Math.Sqrt(nx * nx + 4 * adm * adm + nz * nz); Nr[v * 4] = S16(-nx / l); Nr[v * 4 + 1] = S16(2 * adm / l); Nr[v * 4 + 2] = S16(nz / l); Nr[v * 4 + 3] = 0;
                }
            Nv = v; if (kesik < 0) { Array.Copy(Duz, I, Duz.Length); Ni = Duz.Length; EnAz = az; EnCok = cok; return; }
            int k = kesik * 8, s = p.Kesik[k + 4], n = p.Kesik[k + 5], i0 = p.Kesik[k + 6], m = p.Kesik[k + 7]; if ((Nv + n) * 3 > P.Length) { Array.Resize(ref P, (Nv + n) * 3 + 600); Array.Resize(ref Nr, (P.Length / 3) * 4); } if (m > I.Length) I = new ushort[m + 600];
            for (int i = 0; i < n; i++, v++) { float y = p.Kv[(s + i) * 3 + 1] / 400f; P[v * 3] = -p.Kv[(s + i) * 3] / 400f; P[v * 3 + 1] = y; P[v * 3 + 2] = p.Kv[(s + i) * 3 + 2] / 400f; if (y < az) az = y; if (y > cok) cok = y; for (int c = 0; c < 3; c++) Nr[v * 4 + c] = (short)((c == 0 ? -1 : 1) * p.Kn[(s + i) * 3 + c] * 258); Nr[v * 4 + 3] = 0; }
            for (int i = 0; i < m; i += 3) { I[i] = p.Ki[i0 + i]; I[i + 1] = p.Ki[i0 + i + 2]; I[i + 2] = p.Ki[i0 + i + 1]; }
            Nv = v; Ni = m; EnAz = az; EnCok = cok;
        }
    }
}
