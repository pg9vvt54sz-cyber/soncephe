using System;
using System.Collections.Generic;
using System.IO;

namespace Rehine
{
    public struct Nokta { public V3 p; public float yaw; public byte tur; }   // tur: 0 oda, 1 çatı, 2 ateş, 3 pencere
    public struct Isabet { public float t; public V3 p, n; public bool var; }

    /// <summary>
    /// Haritanın çarpışması: dönük kutular, rampalar (merdiven, devrik döşeme) ve moloz tepeleri.
    /// Kaynak: Araclar/Harita/sehir.py → carpisma.bytes. Sunucu ve telefon aynı dosyayı okur.
    /// </summary>
    public sealed class Harita
    {
        public const float KENAR = 120f; const float KAL = .35f;   // merdiven ve devrik döşeme kalınlığı: altı boştur
        const float HUCRE = 4f; const int N = 64; const float BAS = -128f;
        struct Kutu { public V3 c, h; public float cs, sn; public byte tur; }
        struct Rampa { public V3 c; public float L, G, H, cs, sn; }
        struct Yigin { public V3 c; public float R, H; }
        Kutu[] kutu; Rampa[] rampa; Yigin[] yigin; public Nokta[] noktalar;
        int[][] izgara;   // hücre → nesne no; 0..kutu, sonra rampa, sonra yığın
        int[] damga; int damgaNo;

        public static Harita Oku(byte[] veri)
        {
            var h = new Harita();
            using (var r = new BinaryReader(new MemoryStream(veri)))
            {
                if (r.ReadInt32() != 0x31484552) throw new InvalidDataException("çarpışma dosyası tanınmadı");
                h.kutu = new Kutu[r.ReadInt32()]; h.rampa = new Rampa[r.ReadInt32()]; h.yigin = new Yigin[r.ReadInt32()]; h.noktalar = new Nokta[r.ReadInt32()];
                V3 V() => new V3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                for (int i = 0; i < h.kutu.Length; i++) { var k = new Kutu { c = V(), h = V() }; float a = r.ReadSingle() * Mat.DER; k.cs = Mat.Cos(a); k.sn = Mat.Sin(a); k.tur = r.ReadByte(); h.kutu[i] = k; }
                for (int i = 0; i < h.rampa.Length; i++) { var k = new Rampa { c = V(), L = r.ReadSingle(), G = r.ReadSingle(), H = r.ReadSingle() }; float a = r.ReadSingle() * Mat.DER; k.cs = Mat.Cos(a); k.sn = Mat.Sin(a); h.rampa[i] = k; }
                for (int i = 0; i < h.yigin.Length; i++) h.yigin[i] = new Yigin { c = V(), R = r.ReadSingle(), H = r.ReadSingle() };
                for (int i = 0; i < h.noktalar.Length; i++) h.noktalar[i] = new Nokta { p = V(), yaw = r.ReadSingle(), tur = r.ReadByte() };
            }
            h.Diz(); return h;
        }

        void Diz()
        {
            var g = new List<int>[N * N];
            void Ekle(int no, float x0, float z0, float x1, float z1)
            {
                int a = H(x0), b = H(x1), c = H(z0), d = H(z1);
                for (int j = c; j <= d; j++) for (int i = a; i <= b; i++) (g[j * N + i] ?? (g[j * N + i] = new List<int>())).Add(no);
            }
            const float P = .6f;
            for (int i = 0; i < kutu.Length; i++) { var k = kutu[i]; float ex = Math.Abs(k.cs) * k.h.x + Math.Abs(k.sn) * k.h.z + P, ez = Math.Abs(k.sn) * k.h.x + Math.Abs(k.cs) * k.h.z + P; Ekle(i, k.c.x - ex, k.c.z - ez, k.c.x + ex, k.c.z + ez); }
            for (int i = 0; i < rampa.Length; i++) { var k = rampa[i]; float e = k.L + k.G + P; Ekle(kutu.Length + i, k.c.x - e, k.c.z - e, k.c.x + e, k.c.z + e); }
            for (int i = 0; i < yigin.Length; i++) { var k = yigin[i]; float e = k.R + P; Ekle(kutu.Length + rampa.Length + i, k.c.x - e, k.c.z - e, k.c.x + e, k.c.z + e); }
            izgara = new int[N * N][]; for (int i = 0; i < izgara.Length; i++) izgara[i] = g[i] == null ? Array.Empty<int>() : g[i].ToArray();
            damga = new int[kutu.Length + rampa.Length + yigin.Length];
        }
        static int H(float v) { int i = (int)Math.Floor((v - BAS) / HUCRE); return i < 0 ? 0 : i >= N ? N - 1 : i; }
        int[] Hucre(float x, float z) => izgara[H(z) * N + H(x)];
        static void Yerel(float dx, float dz, float cs, float sn, out float lx, out float lz) { lx = dx * cs - dz * sn; lz = dx * sn + dz * cs; }

        /// <summary>Ayağın basabileceği en yüksek yüzey (üst sınırın altında kalan).</summary>
        public float ZeminY(float x, float z, float ust, float r = .16f)
        {
            float en = 0f;
            foreach (int no in Hucre(x, z))
            {
                if (no < kutu.Length)
                {
                    ref var k = ref kutu[no]; float t = k.c.y + k.h.y; if (t <= en || t > ust) continue;
                    Yerel(x - k.c.x, z - k.c.z, k.cs, k.sn, out float lx, out float lz);
                    if (Math.Abs(lx) <= k.h.x + r && Math.Abs(lz) <= k.h.z + r) en = t;
                }
                else if (no < kutu.Length + rampa.Length)
                {
                    ref var k = ref rampa[no - kutu.Length]; Yerel(x - k.c.x, z - k.c.z, k.cs, k.sn, out float lx, out float lz);
                    if (Math.Abs(lx) > k.L + r || Math.Abs(lz) > k.G + r) continue;
                    float t = k.c.y + k.H * Mat.Kis((lx + k.L) / (2 * k.L), 0, 1); if (t > en && t <= ust) en = t;
                }
                else
                {
                    ref var k = ref yigin[no - kutu.Length - rampa.Length]; float d = (float)Math.Sqrt((x - k.c.x) * (x - k.c.x) + (z - k.c.z) * (z - k.c.z)); if (d >= k.R) continue;
                    float t = k.c.y + k.H * (1 - d / k.R); if (t > en && t <= ust) en = t;
                }
            }
            return en;
        }

        /// <summary>Daireyi duvarlardan dışarı iter. ayak..bas arası gövde; adım kadar alçak engelin üstüne çıkılır.</summary>
        public bool It(ref float x, ref float z, float ayak, float bas, float r, float adim)
        {
            bool carpti = false;
            for (int tur = 0; tur < 3; tur++)
            {
                bool oldu = false;
                foreach (int no in Hucre(x, z))
                {
                    V3 c, h; float cs, sn;
                    if (no < kutu.Length)
                    {
                        ref var k = ref kutu[no]; if (k.c.y + k.h.y <= ayak + adim || k.c.y - k.h.y >= bas) continue;
                        c = k.c; h = k.h; cs = k.cs; sn = k.sn;
                    }
                    else if (no < kutu.Length + rampa.Length)
                    {
                        ref var k = ref rampa[no - kutu.Length]; if (k.c.y - KAL >= bas || k.c.y + k.H <= ayak + adim) continue;
                        Yerel(x - k.c.x, z - k.c.z, k.cs, k.sn, out float ax, out float az); if (Math.Abs(ax) > k.L + r || Math.Abs(az) > k.G + r) continue;
                        float yz = k.c.y + k.H * Mat.Kis((ax + k.L) / (2 * k.L), 0, 1); if (yz <= ayak + adim || yz - KAL >= bas) continue;
                        if (Math.Abs(ax) <= k.L && Math.Abs(az) <= k.G) { float it = Math.Min(.12f, (bas + KAL - yz) * 2 * k.L / k.H + .005f); x += it * k.cs; z -= it * k.sn; oldu = carpti = true; continue; }   // altına giren, başı değmeyecek yere kayar
                        c = k.c; h = new V3(k.L, k.H, k.G); cs = k.cs; sn = k.sn;
                    }
                    else continue;
                    Yerel(x - c.x, z - c.z, cs, sn, out float lx, out float lz);
                    float qx = Mat.Kis(lx, -h.x, h.x), qz = Mat.Kis(lz, -h.z, h.z), dx = lx - qx, dz = lz - qz, d2 = dx * dx + dz * dz;
                    if (d2 >= r * r) continue;
                    if (d2 > 1e-8f) { float d = (float)Math.Sqrt(d2), i = (r - d) / d; lx += dx * i; lz += dz * i; }
                    else if (h.x - Math.Abs(lx) < h.z - Math.Abs(lz)) lx = (lx < 0 ? -1 : 1) * (h.x + r); else lz = (lz < 0 ? -1 : 1) * (h.z + r);
                    x = c.x + lx * cs + lz * sn; z = c.z - lx * sn + lz * cs; oldu = carpti = true;
                }
                if (!oldu) break;
            }
            float K = KENAR - .8f; if (Math.Abs(x) > K) { x = Mat.Kis(x, -K, K); carpti = true; } if (Math.Abs(z) > K) { z = Mat.Kis(z, -K, K); carpti = true; }
            return carpti;
        }

        /// <summary>Bu gövde aralığında kutu var mı (ayağa kalkabilir mi, burada durulabilir mi)?</summary>
        public bool Dolu(float x, float z, float alt, float ust, float r)
        {
            foreach (int no in Hucre(x, z))
            {
                if (no < kutu.Length)
                {
                    ref var k = ref kutu[no]; if (k.c.y + k.h.y <= alt || k.c.y - k.h.y >= ust) continue;
                    Yerel(x - k.c.x, z - k.c.z, k.cs, k.sn, out float lx, out float lz); if (Math.Abs(lx) < k.h.x + r && Math.Abs(lz) < k.h.z + r) return true;
                }
                else if (no < kutu.Length + rampa.Length)
                {
                    ref var k = ref rampa[no - kutu.Length]; if (k.c.y - KAL >= ust) continue; Yerel(x - k.c.x, z - k.c.z, k.cs, k.sn, out float lx, out float lz); if (Math.Abs(lx) >= k.L + r || Math.Abs(lz) >= k.G + r) continue;
                    float yz = k.c.y + k.H * Mat.Kis((lx + k.L) / (2 * k.L), 0, 1); if (yz > alt && yz - KAL < ust) return true;
                }
            }
            return false;
        }

        public Isabet Isin(V3 a, V3 yon, float boy)
        {
            var s = new Isabet { t = boy }; if (++damgaNo == int.MaxValue) { Array.Clear(damga, 0, damga.Length); damgaNo = 1; }
            if (yon.y < -1e-5f) { float t = -a.y / yon.y; if (t >= 0 && t < s.t) { s.t = t; s.n = new V3(0, 1, 0); s.var = true; } }
            int i = H(a.x), j = H(a.z), di = yon.x > 0 ? 1 : -1, dj = yon.z > 0 ? 1 : -1;
            float tx = Math.Abs(yon.x) < 1e-7f ? 1e9f : (BAS + (i + (di > 0 ? 1 : 0)) * HUCRE - a.x) / yon.x, tz = Math.Abs(yon.z) < 1e-7f ? 1e9f : (BAS + (j + (dj > 0 ? 1 : 0)) * HUCRE - a.z) / yon.z;
            float ax = Math.Abs(yon.x) < 1e-7f ? 1e9f : HUCRE / Math.Abs(yon.x), az = Math.Abs(yon.z) < 1e-7f ? 1e9f : HUCRE / Math.Abs(yon.z), gir = 0;
            while (i >= 0 && j >= 0 && i < N && j < N && gir <= s.t)
            {
                foreach (int no in izgara[j * N + i]) if (damga[no] != damgaNo) { damga[no] = damgaNo; Sina(no, a, yon, ref s); }
                if (tx < tz) { gir = tx; tx += ax; i += di; } else { gir = tz; tz += az; j += dj; }
            }
            s.p = a + yon * s.t; return s;
        }

        void Sina(int no, V3 a, V3 d, ref Isabet s)
        {
            if (no < kutu.Length)
            {
                ref var k = ref kutu[no]; Yerel(a.x - k.c.x, a.z - k.c.z, k.cs, k.sn, out float ox, out float oz); Yerel(d.x, d.z, k.cs, k.sn, out float dx, out float dz);
                if (Levha(ox, a.y - k.c.y, oz, dx, d.y, dz, k.h, out float t0, out _, out int e, out float yn) && t0 >= 0 && t0 < s.t) { s.t = t0; s.var = true; s.n = e == 1 ? new V3(0, yn, 0) : e == 0 ? new V3(yn * k.cs, 0, -yn * k.sn) : new V3(yn * k.sn, 0, yn * k.cs); }
            }
            else if (no < kutu.Length + rampa.Length)
            {
                ref var k = ref rampa[no - kutu.Length]; Yerel(a.x - k.c.x, a.z - k.c.z, k.cs, k.sn, out float ox, out float oz); Yerel(d.x, d.z, k.cs, k.sn, out float dx, out float dz);
                if (!Levha(ox, a.y - k.c.y - (k.H - KAL) / 2, oz, dx, d.y, dz, new V3(k.L, (k.H + KAL) / 2, k.G), out float t0, out float t1, out _, out _)) return;
                float m = k.H / (2 * k.L), ky = a.y - k.c.y, kl = ox + k.L; t0 = Math.Max(t0, 0); t1 = Math.Min(t1, s.t); if (t1 <= t0) return;
                float u = ky + d.y * t0 - m * (kl + dx * t0), v = ky + d.y * t1 - m * (kl + dx * t1); if ((u > 0 && v > 0) || (u < -KAL && v < -KAL)) return;
                float t2 = u > 0 ? t0 + (t1 - t0) * u / (u - v) : u < -KAL ? t0 + (t1 - t0) * (-KAL - u) / (v - u) : t0;
                if (t2 < s.t) { s.t = t2; s.var = true; s.n = new V3(-m * k.cs, 1, m * k.sn).Birim * (u < -KAL ? -1 : 1); }
            }
            else
            {
                ref var k = ref yigin[no - kutu.Length - rampa.Length]; float ox = a.x - k.c.x, oz = a.z - k.c.z, A = d.x * d.x + d.z * d.z; float t0 = 0, t1 = s.t;
                if (A > 1e-7f) { float b = ox * d.x + oz * d.z, c = ox * ox + oz * oz - k.R * k.R, q = b * b - A * c; if (q <= 0) return; q = (float)Math.Sqrt(q); t0 = Math.Max(0, (-b - q) / A); t1 = Math.Min(t1, (-b + q) / A); if (t1 <= t0) return; }
                else if (ox * ox + oz * oz > k.R * k.R) return;
                float once = 0;
                for (int i = 0; i <= 14; i++)
                {
                    float t = t0 + (t1 - t0) * i / 14f, px = ox + d.x * t, pz = oz + d.z * t, f = a.y + d.y * t - k.c.y - k.H * (1 - (float)Math.Sqrt(px * px + pz * pz) / k.R);
                    if (f < 0) { float t2 = i == 0 ? t : t - (t1 - t0) / 14f * (-f / Math.Max(1e-5f, once - f)); if (t2 < s.t) { s.t = t2; s.var = true; s.n = new V3(px * k.H / k.R, k.R * .6f, pz * k.H / k.R).Birim; } return; }
                    once = f;
                }
            }
        }
        static bool Levha(float ox, float oy, float oz, float dx, float dy, float dz, V3 h, out float t0, out float t1, out int e, out float yn)
        {
            t0 = -1e9f; t1 = 1e9f; e = 0; yn = 0;
            for (int i = 0; i < 3; i++)
            {
                float o = i == 0 ? ox : i == 1 ? oy : oz, d = i == 0 ? dx : i == 1 ? dy : dz, b = i == 0 ? h.x : i == 1 ? h.y : h.z;
                if (Math.Abs(d) < 1e-8f) { if (Math.Abs(o) > b) return false; continue; }
                float a = (-b - o) / d, c = (b - o) / d; float y = -1; if (a > c) { float q = a; a = c; c = q; y = 1; }
                if (a > t0) { t0 = a; e = i; yn = y; } if (c < t1) t1 = c; if (t0 > t1) return false;
            }
            return true;
        }

        public bool Gorur(V3 a, V3 b) { var d = b - a; float l = d.Boy; return l < .01f || !Isin(a, d * (1f / l), l - .05f).var; }

        /// <summary>Gezinme ağı için bir sütundaki bütün basılabilir yükseklikler.</summary>
        public void Yuzeyler(float x, float z, List<float> liste)
        {
            liste.Clear(); liste.Add(0);
            foreach (int no in Hucre(x, z))
            {
                float t;
                if (no < kutu.Length) { ref var k = ref kutu[no]; Yerel(x - k.c.x, z - k.c.z, k.cs, k.sn, out float lx, out float lz); if (Math.Abs(lx) > k.h.x || Math.Abs(lz) > k.h.z) continue; t = k.c.y + k.h.y; }
                else if (no < kutu.Length + rampa.Length) { ref var k = ref rampa[no - kutu.Length]; Yerel(x - k.c.x, z - k.c.z, k.cs, k.sn, out float lx, out float lz); if (Math.Abs(lx) > k.L || Math.Abs(lz) > k.G) continue; t = k.c.y + k.H * (lx + k.L) / (2 * k.L); }
                else { ref var k = ref yigin[no - kutu.Length - rampa.Length]; float d = (float)Math.Sqrt((x - k.c.x) * (x - k.c.x) + (z - k.c.z) * (z - k.c.z)); if (d >= k.R) continue; t = k.c.y + k.H * (1 - d / k.R); }
                bool ayni = false; for (int i = 0; i < liste.Count; i++) if (Math.Abs(liste[i] - t) < .06f) { ayni = true; if (t > liste[i]) liste[i] = t; }
                if (!ayni) liste.Add(t);
            }
            liste.Sort();
        }
    }
}
