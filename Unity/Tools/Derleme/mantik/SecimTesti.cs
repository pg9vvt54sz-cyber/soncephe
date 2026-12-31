// Harita seçiminin sınaması: (1) OrnekSecimi hücreli eleme, tek tek elemeyle aynı kopyaları aynı sırada seçer; (2) KameraSuzgeci.GolgeDuser, gölgesi görünen hiçbir nesneyi elemez;
// (3) gerçek Çanakkale verisinde gölge haritasına giden üçgenler eskisine göre ne kadar azalır. a: Veri klasörü. Ek kaynak: Runtime/Web/Harita/KameraSuzgeci.cs, OrnekSecimi.cs
using System; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Reflection; using SonCephe.Map; using SonCephe.Web.Harita; using UnityEngine;
namespace SonCephe.Web.Harita { public sealed class OrnekListesi { public Matrix4x4[] D = new Matrix4x4[20000]; public Vector4[] R = new Vector4[20000]; public int N; public void Sifirla() { N = 0; } public void Ekle(in Matrix4x4 m, Vector4 r) { D[N] = m; R[N++] = r; } public void Ekle(Matrix4x4[] m, Vector4[] r, int b, int n) { Array.Copy(m, b, D, N, n); Array.Copy(r, b, R, N, n); N += n; } } }
static class SecimTesti
{
    static readonly System.Random Z = new System.Random(7); static float R(float a, float b) => a + (float)Z.NextDouble() * (b - a);
    static readonly FieldInfo Fd = typeof(KameraSuzgeci).GetField("_d", BindingFlags.NonPublic | BindingFlags.Instance);
    struct Kam { public Vector3 y, f, r, u; public float ty, tx, uzak; }
    static Kam Kamera(Vector3 y, float bak, float eg, float yari, float eb, float uzak) { float c = Mathf.Cos(eg), s = Mathf.Sin(eg), a = Mathf.Cos(bak), b = Mathf.Sin(bak); var k = new Kam { y = y, f = new Vector3(b * c, s, a * c), r = new Vector3(a, 0, -b), ty = Mathf.Tan(yari * Mathf.Deg2Rad), uzak = uzak }; k.u = Vector3.Cross(k.f, k.r); k.tx = k.ty * eb; return k; }
    static KameraSuzgeci Suz(Kam k)
    {
        var s = new KameraSuzgeci { Yer = k.y }; var d = (Vector4[])Fd.GetValue(s); void P(int i, Vector3 n, float yak = 0) { n /= n.magnitude; d[i] = new Vector4(n.x, n.y, n.z, -Vector3.Dot(n, k.y) - yak); }
        P(0, k.f * k.tx + k.r); P(1, k.f * k.tx - k.r); P(2, k.f * k.ty + k.u); P(3, k.f * k.ty - k.u); P(4, k.f, .1f); P(5, -k.f, -k.uzak); return s;
    }
    static int Main(string[] a)
    {
        int h = 0; h += Secim(a[0]); h += Golge(); h += Kazanc(a[0]); Console.WriteLine(h == 0 ? "GEÇTİ" : "HATA: " + h); return h == 0 ? 0 : 1;
    }
    static int Secim(string veri)
    {
        // gerçek çalı listesi, oyundaki 64 m'lik hücreleriyle
        var p = new HaritaPaketi(File.ReadAllBytes(veri + "/harita_canakkale_bitki.bytes")); var c = p.F4("cali"); var cb = p.I4("cb"); var L = new OrnekSecimi(20000); var X = new List<Matrix4x4>(); var V = new List<Vector4>(); int hata = 0, kare = 0; long secilen = 0; var e = new OrnekListesi(); var y = new OrnekListesi(); double te = 0, ty = 0;
        for (int yer = 0; yer < 60; yer++)
        {
            float x = R(-850, 850), z = R(-850, 850); L.Sifirla(); X.Clear(); V.Clear();
            for (int q = 0; q < cb.Length - 1; q++) { for (int k = cb[q]; k < cb[q + 1]; k++) { int i = k * 8; float dx = c[i] - x, dz = c[i + 1] - z; if (dx * dx + dz * dz > 308 * 308) continue; var m = Matrix4x4.identity; m.m00 = m.m22 = c[i + 2]; m.m11 = c[i + 3]; m.m03 = -c[i]; m.m13 = c[i + 7] - .06f; m.m23 = c[i + 1]; var r = new Vector4(k, 0, 0, 0); X.Add(m); V.Add(r); L.Ekle(m, r, new Vector4(m.m03, m.m13 + .5f * m.m11, m.m23, 1.2f * m.m11 + m.m22 * .5f)); } L.HucreBitti(); }
            var xa = X.ToArray(); var va = V.ToArray();
            for (int b = 0; b < 40; b++)
            {
                var f = Suz(Kamera(new Vector3(-x, R(1, 40), z), R(0, 6.283f), R(-.6f, .4f), R(5, 35), R(1.3f, 2.3f), 700)); kare++;
                long t0 = Stopwatch.GetTimestamp(); e.Sifirla(); for (int i = 0; i < xa.Length; i++) { ref var m = ref xa[i]; if (f.Kure(m.m03, m.m13 + .5f * m.m11, m.m23, 1.2f * m.m11 + m.m22 * .5f) != 0) e.Ekle(m, va[i]); }
                long t1 = Stopwatch.GetTimestamp(); L.Sec(f, y); long t2 = Stopwatch.GetTimestamp(); if (kare > 200) { te += t1 - t0; ty += t2 - t1; }
                secilen += e.N; bool ayni = e.N == y.N; for (int i = 0; ayni && i < e.N; i++) if (e.R[i].x != y.R[i].x || e.D[i] != y.D[i]) ayni = false; if (!ayni) hata++;
            }
        }
        double ms = 1000.0 / Stopwatch.Frequency / (kare - 200); Console.WriteLine($"seçim: {kare} kamera, ortalama {secilen / kare} kopya; farklı sonuç {hata}; kare başına {te * ms:0.0000} ms → {ty * ms:0.0000} ms (bu makinede)"); return hata + (secilen < 1000 ? 1 : 0);
    }
    static int Golge()
    {
        // Görünen bir nokta (görüş alanında, gölge haritasının küresi içinde) bir nesnenin gölgesindeyse o nesne elenmemeli
        int hata = 0, dusen = 0, elenen = 0; for (int n = 0; n < 400000; n++)
        {
            float yari = R(4, 38), eb = R(1.2f, 2.4f), S = R(20, 130); var k = Kamera(new Vector3(R(-900, 900), R(1, 60), R(-900, 900)), R(0, 6.283f), R(-.9f, .6f), yari, eb, 700); float gy = R(-3.14f, 3.14f), ge = R(.08f, 1.5f); var L = new Vector3(-Mathf.Cos(gy) * Mathf.Cos(ge), -Mathf.Sin(ge), -Mathf.Sin(gy) * Mathf.Cos(ge));
            var f = Suz(k); f.Golge(S, L, yari, eb);
            // alıcı: görüş alanındaki nokta; haritanın kapsadığı küre (tepe ve S derinliğindeki köşelerden geçen en küçük küre)
            float k2 = k.tx * k.tx + k.ty * k.ty, md = k2 < 1 ? S * (1 + k2) / 2 : S, mr = k2 < 1 ? md : S * Mathf.Sqrt(k2); float d = R(.2f, md + mr); var p = k.y + k.f * d + k.r * (R(-1, 1) * d * k.tx) + k.u * (R(-1, 1) * d * k.ty); if ((p - (k.y + k.f * md)).magnitude > mr) continue;
            float r = R(.5f, 55), t = R(0, 400); Vector3 w; do w = new Vector3(R(-1, 1), R(-1, 1), R(-1, 1)); while (w.sqrMagnitude > 1); var c = p - L * t + w * r; dusen++; if (!f.GolgeDuser(c.x, c.y, c.z, r)) hata++;
            var u = k.y + new Vector3(R(-700, 700), R(-20, 60), R(-700, 700)); if (!f.GolgeDuser(u.x, u.y, u.z, 10)) elenen++;
        }
        var g = new KameraSuzgeci(); g.Golge(0, Vector3.down, 30, 2); if (g.GolgeDuser(0, 0, 0, 5)) hata++; g.Golge(-1, Vector3.down, 30, 2); if (!g.GolgeDuser(1e4f, 0, 0, 5)) hata++; if (!new KameraSuzgeci().GolgeDuser(1e4f, 0, 0, 5)) hata++;
        Console.WriteLine($"gölge: gölgesi görünen {dusen} nesneden yanlış elenen {hata}; rastgele nesnelerin %{100.0 * elenen / dusen:0}'i eleniyor"); return hata;
    }
    static int Kazanc(string veri)
    {
        var p = new HaritaPaketi(File.ReadAllBytes(veri + "/harita_canakkale_nesne.bytes")); var P = SiperPaketi.Sutun(p.I4("ny"), 3); var S = p.F4("no"); var nh = p.I4("nh"); var ag = p.L("ag"); double[] eski = new double[6], yeni = new double[6]; float[] gm = { 0, 30, 45, 70, 100, 130 }, lod = { .6f, .7f, .9f, 1.2f, 1.4f, 2f }; int[] kas = { 1, 1, 1, 2, 2, 4 }; int kare = 0;
        for (int n = 0; n < 400; n++)
        {
            var goz = new Vector3(R(-700, 700), 12, R(-700, 700)); var k = Kamera(goz, R(0, 6.283f), R(-.15f, .1f), 30, 2.17f, 700); var f = Suz(k); var L = new Vector3(-.6f, -.55f, .58f); kare++;
            for (int d = 0; d < 6; d++)
            {
                f.Golge(gm[d], L, 30, 2.17f);
                foreach (var o in p.L("grup"))
                {
                    var g = SCJson.O(o); float G(string ad, float y) { var v = SCJson.Get(g, ad); return v == null ? y : SCJson.F(v); } float ra = G("r", 0), en = G("enuz", 1e6f), yr = G("yari", 0); int h0 = (int)G("h0", 0), hn = (int)G("hn", 0), olc = (int)G("olc", 0);
                    foreach (var ko in SCJson.L(g["K"])) { var q = SCJson.L(ko); int tur = SCJson.I(q[2]); if (tur == 0) continue; float d0 = SCJson.F(q[0]) * lod[d], d1 = SCJson.F(q[1]); d1 = d1 > 9e5f ? 1e9f : d1 * lod[d]; int uc = 0; foreach (var pr in SCJson.L(q[3])) uc += SCJson.I(SCJson.L(ag[SCJson.I(SCJson.L(pr)[0])])[4]) / 3;
                        for (int h = h0; h < h0 + hn; h++) for (int i = nh[h * 2]; i < nh[h * 2] + nh[h * 2 + 1]; i++) { float x = -P[i * 3] * .001f, y = P[i * 3 + 1] * .001f, z = P[i * 3 + 2] * .001f, s = Mathf.Max(S[i * 3], Mathf.Max(S[i * 3 + 1], S[i * 3 + 2])), u = Mathf.Max(0, Mathf.Sqrt((x - goz.x) * (x - goz.x) + (z - goz.z) * (z - goz.z)) - yr), lim = Mathf.Min(730, en * (en < 2000 ? lod[d] : 1)), c = olc == 2 ? s : 1; if (u > lim || u < d0 * c || u >= d1 * c || f.Kure(x, y, z, ra * s + 14) == 0) continue; if (gm[d] > 0) eski[d] += uc * kas[d]; if (f.GolgeDuser(x, y, z, ra * s)) yeni[d] += uc * kas[d]; } }
                }
            }
        }
        for (int d = 0; d < 6; d++) Console.WriteLine($"  düzey {d} (gölge {gm[d]} m): gölge haritasına gönderilen nesne üçgeni {eski[d] / kare / 1000:0} bin → {yeni[d] / kare / 1000:0} bin"); return yeni[3] < eski[3] ? 0 : 1;
    }
}
