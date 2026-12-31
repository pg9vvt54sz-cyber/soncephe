using System;
using System.Collections.Generic;

namespace Rehine
{
    /// <summary>Katlı gezinme ağı: her yarım metrede basılabilir yükseklikler. Terörist ve rehineler yollarını bununla bulur.</summary>
    public sealed class Gezinme
    {
        public const float A = .5f; public const int N = 480; const float B = -Harita.KENAR;
        readonly int[] bas = new int[N * N + 1]; float[] y; short[] sx, sz; byte[] parca; float[] g; int[] onceki, damga; int dn; readonly Harita h;
        readonly List<long> yigin = new List<long>(4096);
        static readonly int[] DX = { 1, -1, 0, 0, 1, 1, -1, -1 }, DZ = { 0, 0, 1, -1, 1, -1, 1, -1 };
        public int Dugum => y.Length;

        public Gezinme(Harita h, V3 baslangic)
        {
            this.h = h; var ly = new List<float>(330000); var lx = new List<short>(330000); var lz = new List<short>(330000); var g0 = new List<float>(8);
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                {
                    bas[j * N + i] = ly.Count; float x = B + (i + .5f) * A, z = B + (j + .5f) * A; h.Yuzeyler(x, z, g0);
                    foreach (float t in g0) if (!h.Dolu(x, z, t + .455f, t + 1.75f, .305f)) { ly.Add(t); lx.Add((short)i); lz.Add((short)j); }
                }
            bas[N * N] = ly.Count; y = ly.ToArray(); sx = lx.ToArray(); sz = lz.ToArray(); g = new float[y.Length]; onceki = new int[y.Length]; damga = new int[y.Length]; parca = new byte[y.Length];
            // başlangıçtan ulaşılabilen yerler
            int s = Bul(baslangic); if (s < 0) return; var q = new Stack<int>(); q.Push(s); parca[s] = 1;
            while (q.Count > 0) { int n = q.Pop(); for (int k = 0; k < 8; k++) { int m = Komsu(n, k); if (m >= 0 && parca[m] == 0 && Komsu(m, k < 4 ? k ^ 1 : 11 - k) == n) { parca[m] = 1; q.Push(m); } } }
        }

        int Sutun(int i, int j, float yy, float pay)
        {
            if (i < 0 || j < 0 || i >= N || j >= N) return -1; int en = -1; float d = pay;
            for (int k = bas[j * N + i]; k < bas[j * N + i + 1]; k++) { float f = Math.Abs(y[k] - yy); if (f <= d) { d = f; en = k; } }
            return en;
        }
        /// <summary>Bir adımda basılacak yer: adım boyu içindeki en yüksek yüzey (yürüyüş kuralının aynısı).</summary>
        int Basamak(int i, int j, float yy)
        {
            if (i < 0 || j < 0 || i >= N || j >= N) return -1;
            for (int k = bas[j * N + i + 1] - 1; k >= bas[j * N + i]; k--) if (y[k] <= yy + .44f) return y[k] >= yy - .44f ? k : -1;
            return -1;
        }
        int Komsu(int n, int k)
        {
            int i = sx[n] + DX[k], j = sz[n] + DZ[k], m = Basamak(i, j, y[n]);
            if (m >= 0 && k > 3 && (Basamak(sx[n], j, y[n]) < 0 || Basamak(i, sz[n], y[n]) < 0)) return -1;
            return m;
        }
        public V3 Yer(int n) => new V3(B + (sx[n] + .5f) * A, y[n], B + (sz[n] + .5f) * A);
        public int Bul(V3 p, bool ulasilir = false)
        {
            int ci = (int)Math.Floor((p.x - B) / A), cj = (int)Math.Floor((p.z - B) / A), en = -1; float d = 1e9f;
            for (int r = 0; r <= 4 && en < 0; r++) for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++)
                    {
                        if (Math.Max(Math.Abs(i), Math.Abs(j)) != r) continue; int m = Sutun(ci + i, cj + j, p.y, 1.1f); if (m < 0 || (ulasilir && parca[m] == 0)) continue;
                        float f = (Yer(m) - p).Kare; if (f < d) { d = f; en = m; }
                    }
            return en;
        }
        public bool Ulasilir(V3 p) => Bul(p, true) >= 0;
        public bool Rastgele(Random r, V3 merkez, float yari, out V3 p)
        {
            for (int d = 0; d < 24; d++)
            {
                double a = r.NextDouble() * Math.PI * 2, u = Math.Sqrt(r.NextDouble()) * yari; int n = Bul(new V3(merkez.x + (float)(Math.Cos(a) * u), merkez.y, merkez.z + (float)(Math.Sin(a) * u)), true);
                if (n >= 0) { p = Yer(n); return true; }
            }
            p = merkez; return false;
        }

        /// <summary>Yol bulur; sonuç köşe köşe sadeleştirilir. Bulunamazsa false.</summary>
        public bool Yol(V3 a, V3 b, List<V3> yol, int sinir = 60000)
        {
            yol.Clear(); int s = Bul(a, true), e = Bul(b, true); if (s < 0 || e < 0) return false; if (++dn == int.MaxValue) { Array.Clear(damga, 0, damga.Length); dn = 1; }
            yigin.Clear(); V3 hedef = Yer(e); g[s] = 0; onceki[s] = -1; damga[s] = dn; Koy(0, s); int bak = 0;
            while (yigin.Count > 0)
            {
                int n = Al(out float f0); if (n == e) { Kur(n, yol, b); return true; } if (++bak > sinir) return false;
                float beklenen = g[n] + (Yer(n) - hedef).Boy * 1.001f; if (f0 > beklenen + .01f) continue;   // eskimiş kayıt
                for (int k = 0; k < 8; k++)
                {
                    int m = Komsu(n, k); if (m < 0) continue; float c = g[n] + (k < 4 ? A : A * 1.4142f) + Math.Abs(y[m] - y[n]) * .5f;
                    if (damga[m] == dn && g[m] <= c + 1e-4f) continue; damga[m] = dn; g[m] = c; onceki[m] = n; Koy(c + (Yer(m) - hedef).Boy * 1.001f, m);
                }
            }
            return false;
        }
        void Koy(float f, int n)
        {
            long v = ((long)(f * 1024f) << 24) | (uint)n; yigin.Add(v); int i = yigin.Count - 1;
            while (i > 0) { int u = (i - 1) >> 1; if (yigin[u] <= v) break; yigin[i] = yigin[u]; i = u; }
            yigin[i] = v;
        }
        int Al(out float f)
        {
            long t = yigin[0], v = yigin[yigin.Count - 1]; yigin.RemoveAt(yigin.Count - 1); int c = yigin.Count;
            if (c > 0) { int i = 0; while (true) { int k = 2 * i + 1; if (k >= c) break; if (k + 1 < c && yigin[k + 1] < yigin[k]) k++; if (yigin[k] >= v) break; yigin[i] = yigin[k]; i = k; } yigin[i] = v; }
            f = (t >> 24) / 1024f; return (int)(t & 0xFFFFFF);
        }
        readonly List<int> ham = new List<int>(512);
        void Kur(int n, List<V3> yol, V3 son)
        {
            ham.Clear(); for (; n >= 0; n = onceki[n]) ham.Add(n); ham.Reverse(); int i = 0;
            while (i < ham.Count - 1) { int j = Math.Min(ham.Count - 1, i + 24); while (j > i + 1 && !Duz(ham[i], ham[j])) j--; yol.Add(Yer(ham[j])); i = j; }
            if (yol.Count == 0) yol.Add(son);
        }
        /// <summary>İki düğüm arası düz yürünebilir mi?</summary>
        bool Duz(int a, int b)
        {
            V3 p = Yer(a), q = Yer(b); float l = V3.YatayUzaklik(p, q); int n = Math.Max(1, (int)(l / .22f)); float yy = p.y;
            for (int i = 1; i <= n; i++) { V3 r = V3.Ara(p, q, i / (float)n); int m = Basamak((int)Math.Floor((r.x - B) / A), (int)Math.Floor((r.z - B) / A), yy); if (m < 0) return false; yy = y[m]; }
            return Math.Abs(yy - q.y) < .3f;
        }
    }
}
