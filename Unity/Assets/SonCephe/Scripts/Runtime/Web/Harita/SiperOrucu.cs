using System;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Siper dilimlerini tek ağa örer: siperciz52.js serit() ve sert() ile aynı formül. Çıktı Unity eksenindedir (x ters, üçgen yönü ters), konum karenin ortasına göredir.
    /// Her iş parçacığı kendi örücüsünü kullanır; arazi soruları (Al, KrY) durum tutmaz.
    /// </summary>
    public sealed class SiperOrucu
    {
        /// <summary>Bir katmanın yazılan ağı: 0 katı, 1 kesme, 2 tel.</summary>
        public sealed class Katman
        {
            public float[] P = new float[3 * 4096], U = new float[2 * 4096]; public byte[] B = new byte[8 * 4096]; public int[] I = new int[3 * 8192]; public int Nv, Ni;
            /// <summary>Bitir'in hazırladığı: 16 bitlik dizinler (köşe 65536'dan azsa) ve sınır kutusu. Ana iş parçacığında yalnız yükleme kalır.</summary>
            public ushort[] Kisa = Array.Empty<ushort>(); public Vector3 EnAz, EnCok; public bool KisaMi => Nv < 65536;
            public void Bitir()
            {
                if (Ni == 0) return; if (KisaMi) { if (Kisa.Length < Ni) Kisa = new ushort[Ni * 5 / 4]; for (int i = 0; i < Ni; i++) Kisa[i] = (ushort)I[i]; }
                float x0 = 1e9f, y0 = 1e9f, z0 = 1e9f, x1 = -1e9f, y1 = -1e9f, z1 = -1e9f; for (int i = 0, n = Nv * 3; i < n; i += 3) { float x = P[i], y = P[i + 1], z = P[i + 2]; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; if (z < z0) z0 = z; if (z > z1) z1 = z; }
                EnAz = new Vector3(x0, y0, z0); EnCok = new Vector3(x1, y1, z1);
            }
            internal void Sifir() { Nv = Ni = 0; }
            internal void Yer(int v, int i)
            {
                if ((Nv + v) * 3 > P.Length) { int n = Math.Max(P.Length / 3 * 2, Nv + v); Array.Resize(ref P, n * 3); Array.Resize(ref U, n * 2); Array.Resize(ref B, n * 8); }
                if (Ni + i > I.Length) Array.Resize(ref I, Math.Max(I.Length * 2, Ni + i));
            }
        }
        public readonly Katman[] K = { new Katman(), new Katman(), new Katman() };
        readonly SiperParcalari _q; readonly AraziVeri _a; readonly SiperSorgu _sp;

        public SiperOrucu(SiperParcalari q, AraziVeri a) { _q = q; _a = a; _sp = a.Siper; }
        public void Sifir() { K[0].Sifir(); K[1].Sifir(); K[2].Sifir(); }
        /// <summary>Örme bitti: dizinler ve sınırlar iş parçacığında hazırlanır.</summary>
        public void Bitir() { K[0].Bitir(); K[1].Bitir(); K[2].Bitir(); }

        /// <summary>Paketteki d'inci dilimi yazar. kare: ait olduğu karenin merkezi (Kare ya da Kare2).</summary>
        public void Yaz(SiperPaketi p, int d, float[] kare)
        {
            int j = d * SiperPaketi.Dn, k0 = p.Dilim[j] * 4; double cx = kare[k0], cy = kare[k0 + 1], cz = kare[k0 + 2]; double olc = 1.0 / kare[k0 + 3];
            for (int o = p.Dilim[j + 3], e = o + p.Dilim[j + 4]; o < e; o++) Islem(p, o, cx, cy, cz);
            for (int c = 0; c < 3; c++)
            {
                int h = j + 5 + c * 6, v0 = p.Dilim[h], n = p.Dilim[h + 1], i0 = p.Dilim[h + 2], m = p.Dilim[h + 3]; if (m == 0) continue; var w = K[c]; w.Yer(n, m); int b = w.Nv;
                for (int i = 0; i < n; i++)
                {
                    int s = v0 + i, v = b + i; double x = p.P[s * 3] * olc, y = p.P[s * 3 + 1] * olc, z = p.P[s * 3 + 2] * olc; w.P[v * 3] = (float)-x; w.P[v * 3 + 1] = (float)y; w.P[v * 3 + 2] = (float)z;
                    double u, t; int mt = p.M[s]; if (mt == 0) { int uy = p.UYer[s] * 2; u = p.U[uy] / 2048.0; t = p.U[uy + 1] / 2048.0; } else if (mt == 1) { u = (x + cx) * _q.Zo; t = (z + cz) * _q.Zo; } else { u = (x + cx) * _q.Zo * 2; t = (z + cz + y + cy) * _q.Zo * 2; }
                    w.U[v * 2] = (float)u; w.U[v * 2 + 1] = (float)t; int a = v * 8; w.B[a] = unchecked((byte)-p.N[s * 3]); w.B[a + 1] = unchecked((byte)p.N[s * 3 + 1]); w.B[a + 2] = unchecked((byte)p.N[s * 3 + 2]); w.B[a + 3] = 0; w.B[a + 4] = p.C[s * 4]; w.B[a + 5] = p.C[s * 4 + 1]; w.B[a + 6] = p.C[s * 4 + 2]; w.B[a + 7] = p.C[s * 4 + 3];
                }
                for (int i = 0; i < m; i += 3) { w.I[w.Ni++] = b + p.I[i0 + i]; w.I[w.Ni++] = b + p.I[i0 + i + 2]; w.I[w.Ni++] = b + p.I[i0 + i + 1]; }
                w.Nv += n;
            }
        }

        /// <summary>Tek işlem (sınama da bunu çağırır).</summary>
        public void Islem(SiperPaketi p, int no, double cx, double cy, double cz)
        {
            int t = p.Opt[no], q = (t & 16383) * 4, ip = p.Oi[no] * SiperPaketi.Opn; var w = K[(t >> 15) & 3]; int v0 = _q.Liste[q], n = _q.Liste[q + 1], i0 = _q.Liste[q + 2], m = _q.Liste[q + 3], tel = (int)p.Op[ip + 21] - 1; bool ezik = tel >= 0 && _sp.TelEz[tel] != 0;
            if ((t & 1 << 14) != 0) { if (ezik) return; w.Yer(n, m); Sert(w, p.Op, ip, v0, n, cx, cy, cz); } else { w.Yer(n, m); Serit(w, p.Op, ip, v0, n, (t & 1 << 17) != 0, ezik, cx, cy, cz); }
            int b = w.Nv; for (int i = 0; i < m; i += 3) { w.I[w.Ni++] = b + _q.I[i0 + i]; w.I[w.Ni++] = b + _q.I[i0 + i + 2]; w.I[w.Ni++] = b + _q.I[i0 + i + 1]; }
            w.Nv += n;
        }

        static byte S8(double v) => unchecked((byte)(sbyte)(int)v);
        static byte U8(double v) => v >= 255 ? (byte)255 : (byte)(int)v;

        // şerit: parçanın x aralığı p0→p1'e oturur; kip 0 üst çizgiye asılı, 1 araziyi izler, 2 siper tabanını izler
        void Serit(Katman w, float[] o, int s, int v0, int n, bool kes, bool ezik, double cx, double cy, double cz)
        {
            double x0 = o[s] + cx, z0 = o[s + 1] + cz, x1 = o[s + 2] + cx, z1 = o[s + 3] + cz, m0x = o[s + 4], m0z = o[s + 5], m1x = o[s + 6], m1z = o[s + 7], y0 = o[s + 8], y1 = o[s + 9], xa = o[s + 11], sy = ezik ? .07 : o[s + 13], kz = o[s + 16], alt0 = o[s + 19], ton = o[s + 20]; int kip = (int)o[s + 10]; bool bas = o[s + 15] > 0, mut = o[s + 17] > 0, duvar = o[s + 18] > 0;
            double k = 1 / (o[s + 12] - xa), l = Math.Sqrt((x1 - x0) * (x1 - x0) + (z1 - z0) * (z1 - z0)); if (l == 0) l = 1; double ex = (x1 - x0) / l, ez = (z1 - z0) / l, fx = -ez, fz = ex, du = kes ? 0 : o[s + 14]; float[] P = _q.P, N = _q.N, U = _q.U; var C = _q.C;
            for (int i = 0; i < n; i++)
            {
                int g = v0 + i, j = g * 3, v = w.Nv + i, a = v * 8; double u = (P[j] - xa) * k, y = P[j + 1], z = bas ? P[j + 2] * kz * (1 - WebSayi.Kis(y / .55, 0, 1) * .08) : P[j + 2], px = x0 + (x1 - x0) * u + (m0x + (m1x - m0x) * u) * z, pz = z0 + (z1 - z0) * u + (m0z + (m1z - m0z) * u) * z, py;
                if (kip == 0) py = y0 + (y1 - y0) * u + (y < .03 && !kes ? y - .12 : y) * sy; else if (kip == 1) py = _sp.KrY(px, pz) + (y > 0 ? y * sy : y); else py = (mut ? 0 : _a.Al(px, pz)) + y0 + (y1 - y0) * u + y * sy;
                w.P[v * 3] = (float)-(px - cx); w.P[v * 3 + 1] = (float)(py - cy); w.P[v * 3 + 2] = (float)(pz - cz); double nx = N[j], nz = N[j + 2]; w.B[a] = S8(-(double)(int)((nx * ex + nz * fx) * 127)); w.B[a + 1] = S8(N[j + 1] * 127); w.B[a + 2] = S8((nx * ez + nz * fz) * 127); w.B[a + 3] = 0;
                if (kip == 1) { w.U[v * 2] = (float)(px * _q.Zo); w.U[v * 2 + 1] = (float)(pz * _q.Zo); byte f = U8(255 * (.66 + .34 * C[g * 4 + 1] / 255.0)); w.B[a + 4] = w.B[a + 5] = w.B[a + 6] = f; w.B[a + 7] = (byte)_q.Zemin; }
                else { w.U[v * 2] = (float)(U[g * 2] + du); w.U[v * 2 + 1] = U[g * 2 + 1]; double f = duvar ? ton * (.80 + .20 * WebSayi.Kis((y + alt0) / 1.5, 0, 1)) : ton; w.B[a + 4] = U8(C[g * 4] * f); w.B[a + 5] = U8(C[g * 4 + 1] * f); w.B[a + 6] = U8(C[g * 4 + 2] * f); w.B[a + 7] = C[g * 4 + 3]; }
            }
        }

        // sert yerleşim: (parça − merkez) → dönüş, ölçek, konum
        void Sert(Katman w, float[] o, int s, int v0, int n, double cx, double cy, double cz)
        {
            double x = o[s], y = o[s + 1] - cy, z = o[s + 2], yaw = o[s + 3], sc = o[s + 4], ton = o[s + 5], a0 = o[s + 6], a1 = o[s + 7], a2 = o[s + 8], c = Math.Cos(yaw), d = Math.Sin(yaw); float[] P = _q.P, N = _q.N, U = _q.U; var C = _q.C;
            for (int i = 0; i < n; i++)
            {
                int g = v0 + i, j = g * 3, v = w.Nv + i, a = v * 8; double lx = (P[j] - a0) * sc, lz = (P[j + 2] - a2) * sc, nx = N[j] * c + N[j + 2] * d, nz = -N[j] * d + N[j + 2] * c;
                w.P[v * 3] = (float)-(x + lx * c + lz * d); w.P[v * 3 + 1] = (float)(y + (P[j + 1] - a1) * sc); w.P[v * 3 + 2] = (float)(z - lx * d + lz * c); w.B[a] = S8(-(double)(int)(nx * 127)); w.B[a + 1] = S8(N[j + 1] * 127); w.B[a + 2] = S8(nz * 127); w.B[a + 3] = 0; w.U[v * 2] = U[g * 2]; w.U[v * 2 + 1] = U[g * 2 + 1];
                w.B[a + 4] = U8(C[g * 4] * ton); w.B[a + 5] = U8(C[g * 4 + 1] * ton); w.B[a + 6] = U8(C[g * 4 + 2] * ton); w.B[a + 7] = C[g * 4 + 3];
            }
        }
    }
}
