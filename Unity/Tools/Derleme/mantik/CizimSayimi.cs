// Çanakkale 1915'te kare başına çizim çağrısı ve üçgen hesabı: her bölgenin ortasında, sekiz yöne bakan oyuncu kamerası. NesneAkisi, AraziAkisi ve SiperAkisi'nin seçim kuralları aynen uygulanır, motor gerekmez.
//   python3 mantik_calistir.py mantik/CizimSayimi.cs <Art/Web/Veri> [ayrıntı payı 0.9] [gölge m 45] [kaskad 1] [görüş m 720] [döküm]
// Ot, çiçek, yerdeki taş, duman, araç, kişi ve arayüz sayılmaz. Süreler bu makinenindir, telefonun değil.
using System; using System.Collections.Generic; using System.Diagnostics; using System.Globalization; using System.IO; using System.Linq; using System.Threading.Tasks; using SonCephe.Map; using SonCephe.Web.Harita;
static class CizimSayimi
{
    static string V; static HaritaPaketi Oku(string y) => new HaritaPaketi(File.ReadAllBytes(Path.Combine(V, y + ".bytes")));
    sealed class Kd { public float D0, D1; public int G; public int[] Uc; public string[] Mal; public int N; public int[] Sec = new int[64]; } sealed class Gr { public string Ad; public int Olc, H0, Hn; public float Yari, Hx, Hz, Hava, Enuz, R; public bool Tam; public Kd[] K; }
    static float[] yx, yy, yz, ys; static int[] hc; static float[] hx, hy, hz, hr, hs; static readonly List<Gr> G = new List<Gr>(); static readonly string[] kendi = { "agac", "cali", "cukur", "merdiven", "kaya" };
    sealed class Kam
    {
        readonly double[,] d = new double[6, 4]; public double X, Y, Z;
        public Kam(double x, double y, double z, double yon, double fov, double oran, double uzak)
        {
            X = x; Y = y; Z = z; double a = fov / 2 * Math.PI / 180, b = Math.Atan(Math.Tan(a) * oran), s = Math.Sin(yon), c = Math.Cos(yon); void P(int i, double nx, double ny, double nz, double k) { d[i, 0] = nx; d[i, 1] = ny; d[i, 2] = nz; d[i, 3] = -(nx * x + ny * y + nz * z) + k; } // ileri (s, 0, c), sağ (c, 0, -s)
            P(0, s, 0, c, -.1); P(1, -s, 0, -c, uzak); double sb = Math.Sin(b), cb = Math.Cos(b), sa = Math.Sin(a), ca = Math.Cos(a); P(2, s * sb + c * cb, 0, c * sb - s * cb, 0); P(3, s * sb - c * cb, 0, c * sb + s * cb, 0); P(4, s * sa, ca, c * sa, 0); P(5, s * sa, -ca, c * sa, 0);
        }
        public int Kure(double x, double y, double z, double r) { int s = 2; for (int i = 0; i < 6; i++) { double u = d[i, 0] * x + d[i, 1] * y + d[i, 2] * z + d[i, 3]; if (u < -r) return 0; if (u < r) s = 1; } return s; }
        public double Gu; public bool Golge(double x, double y, double z, double r) { if (Gu < 0) return false; x = X - x; y = Y - y; z = Z - z; const double lx = -.35, ly = -.45, lz = -.82; double t = x * lx + y * ly + z * lz; if (t > 0) { x -= lx * t; y -= ly * t; z -= lz * t; } r += Gu; return x * x + y * y + z * z <= r * r; }
    }
    static void NesneOku()
    {
        var p = Oku("harita_canakkale_nesne"); var P = SiperPaketi.Sutun(p.I4("ny"), 3); var S = p.F4("no"); hc = p.I4("nh"); int n = P.Length / 3; yx = new float[n]; yy = new float[n]; yz = new float[n]; ys = new float[n]; for (int i = 0; i < n; i++) { yx[i] = P[i * 3] * .001f; yy[i] = P[i * 3 + 1] * .001f; yz[i] = P[i * 3 + 2] * .001f; ys[i] = Math.Max(S[i * 3], Math.Max(S[i * 3 + 1], S[i * 3 + 2])); }
        int H = hc.Length / 2; hx = new float[H]; hy = new float[H]; hz = new float[H]; hr = new float[H]; hs = new float[H]; for (int h = 0; h < H; h++) { int a = hc[h * 2], m = hc[h * 2 + 1]; float x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f, z0 = 1e9f, z1 = -1e9f, s = 0; for (int i = a; i < a + m; i++) { x0 = Math.Min(x0, yx[i]); x1 = Math.Max(x1, yx[i]); y0 = Math.Min(y0, yy[i]); y1 = Math.Max(y1, yy[i]); z0 = Math.Min(z0, yz[i]); z1 = Math.Max(z1, yz[i]); s = Math.Max(s, ys[i]); } hx[h] = (x0 + x1) / 2; hy[h] = (y0 + y1) / 2; hz[h] = (z0 + z1) / 2; hr[h] = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0) + (z1 - z0) * (z1 - z0)) / 2; hs[h] = s; }
        var ag = p.L("ag"); var ml = p.L("mal"); foreach (var q in p.L("grup"))
        {
            var o = SCJson.O(q); float F(string k, float y = 0) { var v = SCJson.Get(o, k); return v == null ? y : SCJson.F(v); } var kl = SCJson.L(o["K"]); var g = new Gr { Ad = SCJson.S(o["ad"]), Olc = (int)F("olc"), H0 = (int)F("h0"), Hn = (int)F("hn"), Yari = F("yari"), Hx = F("hx"), Hz = F("hz"), Hava = F("hava", 1e6f), Enuz = F("enuz", 1e6f), R = F("r"), Tam = F("tam") > 0, K = new Kd[kl.Count] };
            for (int i = 0; i < g.K.Length; i++) { var l = SCJson.L(kl[i]); var pr = SCJson.L(l[3]); g.K[i] = new Kd { D0 = SCJson.F(l[0]), D1 = SCJson.F(l[1]), G = SCJson.I(l[2]), Uc = pr.Select(e => SCJson.I(SCJson.L(ag[SCJson.I(SCJson.L(e)[0])])[4]) / 3).ToArray(), Mal = pr.Select(e => SCJson.S(ml[SCJson.I(SCJson.L(e)[1])])).ToArray() }; }
            if (g.Enuz >= 100 && g.Enuz < 2000 && Array.FindIndex(kendi, a => g.Ad.StartsWith(a, StringComparison.Ordinal)) < 0) { var son = g.K[g.K.Length - 1]; if (son.D1 >= g.Enuz * .99f) { son.D1 = 1e6f; g.Enuz = Math.Max(g.Enuz, Math.Min(900, 2 * g.R / .045f)); } } G.Add(g);
        }
    }
    static void Planla(float x, float z, float gorus, float q)
    {
        foreach (var g in G)
        {
            foreach (var k in g.K) k.N = 0; float en = g.Enuz * (g.Enuz < 2000 ? Math.Max(1, q) : 1), gr = g.Tam ? en : gorus + 30, lim = Math.Min(gr, en);
            for (int h = g.H0; h < g.H0 + g.Hn; h++)
            {
                float pay = hr[h] + g.Yari + g.Hx + g.Hz, dx = hx[h] - x, dz = hz[h] - z, sl = g.Olc == 1 ? Math.Min(gr, en * Math.Max(.6f, hs[h])) : lim; if (MathF.Sqrt(dx * dx + dz * dz) - pay > sl) continue;
                for (int i = hc[h * 2], e = i + hc[h * 2 + 1]; i < e; i++)
                {
                    float px = Math.Abs(yx[i] - x), pz = Math.Abs(yz[i] - z), s = ys[i], u; if (g.Hx > 0) { px = Math.Max(0, px - g.Hx); pz = Math.Max(0, pz - g.Hz); u = MathF.Sqrt(px * px + pz * pz); } else u = Math.Max(0, MathF.Sqrt(px * px + pz * pz) - g.Yari);
                    if (u > (g.Olc == 1 ? Math.Min(gr, en * Math.Max(.6f, s)) : lim)) continue; float w = g.Olc == 2 ? q * s : q; foreach (var k in g.K) if (u >= k.D0 * w && (u < k.D1 * w || k.D1 > 9e5f)) { if (k.N >= k.Sec.Length) Array.Resize(ref k.Sec, k.N * 2); k.Sec[k.N++] = i; }
                }
            }
        }
    }
    struct Say { public int Cagri, Golge; public long Uc, GUc; }
    static Say Ciz(Kam f, int kaskad, Dictionary<string, long[]> dok)
    {
        var s = new Say(); foreach (var g in G) foreach (var k in g.K)
            {
                int l = 0, u = 0; for (int j = 0; j < k.N; j++) { int i = k.Sec[j]; double r = g.R * ys[i]; if (f.Kure(-0 + yx[i], yy[i], yz[i], r + (k.G > 0 ? 14 : 0)) == 0) continue; if (k.G > 0 && !f.Golge(yx[i], yy[i], yz[i], r)) { if (k.G == 2 || f.Kure(yx[i], yy[i], yz[i], r) == 0) continue; u++; } else l++; }
                if (l + u == 0) continue; int uc = k.Uc.Sum(), d = k.Uc.Length; int D(int a) => (a + 510) / 511; if (k.G != 2) { s.Cagri += d * (D(l) + D(u)); s.Uc += (long)uc * (l + u); } if (k.G > 0) { s.Golge += d * D(l) * kaskad; s.GUc += (long)uc * l * kaskad; }
                if (dok != null) { string ad = g.Ad + " " + k.D0.ToString("0"); if (!dok.TryGetValue(ad, out var t)) dok[ad] = t = new long[3]; t[0] += (long)uc * (l + u); t[1] += k.G > 0 ? (long)uc * l * kaskad : 0; t[2] += l + u; }
            }
        return s;
    }
    // siper: kare başına üçgen (Tur 1 ve 2: 32 ve 128 m; uzak: 256 m)
    static readonly Dictionary<(int, int, int), int[]> SU = new Dictionary<(int, int, int), int[]>();
    static void SiperOku(AraziVeri arazi)
    {
        var q = new SiperParcalari(Oku("harita_canakkale_parca")); void Ekle(int t, double x, double z, double b, int ka, int ke, int te) { var a = (t, (int)Math.Floor((x + 2000) / b), (int)Math.Floor((z + 2000) / b)); lock (SU) { if (!SU.TryGetValue(a, out var s)) SU[a] = s = new int[3]; s[0] += ka; s[1] += ke; s[2] += te; } }
        Parallel.ForEach(Directory.GetFiles(V, "harita_canakkale_b??.bytes").Concat(new[] { Path.Combine(V, "harita_canakkale_uzak.bytes") }), new ParallelOptions { MaxDegreeOfParallelism = 2 }, y =>
        {
            bool uz = y.Contains("_uzak"); var p = new SiperPaketi(Oku(Path.GetFileNameWithoutExtension(y))); var o = new SiperOrucu(q, arazi); for (int d = 0; d < p.DilimSayi; d++) { int tur = p.Dilim[d * 23 + 2]; if (!uz && (tur == SiperPaketi.L0 || tur == SiperPaketi.L0G || tur == SiperPaketi.TorbaY)) continue; bool iki = !uz && tur == SiperPaketi.L2; var K = iki ? p.Kare2 : p.Kare; int k = p.Dilim[d * 23] * 4; if (k + 2 >= K.Length) continue; o.Sifir(); o.Yaz(p, d, K); Ekle(uz ? 3 : iki ? 2 : 1, K[k], K[k + 2], uz ? 256 : iki ? 128 : 32, o.K[0].Ni / 3, o.K[1].Ni / 3, o.K[2].Ni / 3); }
        });
    }
    static Say Siper(Kam f, AraziVeri a, double gorus)
    {
        var s = new Say(); double Uz(double b, int i, int j) { double x0 = i * b - 2000, z0 = j * b - 2000, dx = Math.Max(Math.Max(x0 - f.X, 0), f.X - x0 - b), dz = Math.Max(Math.Max(z0 - f.Z, 0), f.Z - z0 - b); return Math.Sqrt(dx * dx + dz * dz); }
        void Koy(int t, int i, int j, double b, double pay) { if (!SU.TryGetValue((t, i, j), out var q)) return; double x = (i + .5) * b - 2000, z = (j + .5) * b - 2000; if (f.Kure(x, a.Yer(x, z), z, b * .72) == 0) return; for (int k = 0; k < 3; k++) if (q[k] > 0) { s.Cagri += k == 0 && t == 1 ? 2 : 1; s.Uc += (long)(q[k] * pay); } if (t == 1 && Uz(b, i, j) < 40) { s.Golge++; s.GUc += q[0]; } }
        for (int j = 0; j < 16; j++) for (int i = 0; i < 16; i++) { double u = Uz(256, i, j); if (u > gorus) continue; if (u >= 140) { Koy(3, i, j, 256, 1); continue; } for (int q = 0; q < 4; q++) { int c = i * 2 + (q & 1), d = j * 2 + (q >> 1), yk = 0; for (int g = 0; g < 16; g++) if (Uz(32, c * 4 + (g & 3), d * 4 + (g >> 2)) < 24) { yk++; Koy(1, c * 4 + (g & 3), d * 4 + (g >> 2), 32, 1); } Koy(2, c, d, 128, 1 - yk / 16.0); } } return s;
    }
    static Say Arazi(Kam f, AraziVeri a)
    {
        var s = new Say(); var esik = new[] { 1000.0, 170, 30 }; void Sec(int d, int i, int j) { double b = 512 >> d, x0 = i * b - a.W / 2, z0 = j * b - a.W / 2, dx = Math.Max(Math.Max(x0 - f.X, 0), f.X - x0 - b), dz = Math.Max(Math.Max(z0 - f.Z, 0), f.Z - z0 - b); if (d < 3 && Math.Sqrt(dx * dx + dz * dz) < esik[d]) { for (int q = 0; q < 4; q++) Sec(d + 1, i * 2 + (q & 1), j * 2 + (q >> 1)); return; } double x = x0 + b / 2, z = z0 + b / 2; if (f.Kure(x, a.Yer(x, z), z, b * .75) == 0) return; s.Cagri++; s.Uc += 2312; }
        int n = (int)Math.Ceiling(a.W / 512); for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) Sec(0, i, j); return s;
    }
    static int Main(string[] a)
    {
        V = a[0]; double A(int i, double y) => a.Length > i ? double.Parse(a[i], CultureInfo.InvariantCulture) : y; double q = A(1, .9), gol = A(2, 45), kas = A(3, 1), gorus = A(4, 720); bool dk = a.Length > 5; var P = Oku("harita_canakkale"); var C = new HaritaCarpisma(P); NesneOku(); var sa = Stopwatch.StartNew(); SiperOku(C.Arazi);
        Console.WriteLine($"ayrıntı payı {q}, gölge {gol} m × {kas}, görüş {gorus} m; kopya {yx.Length}, hücre {hc.Length / 2}, grup {G.Count} (siper sayımı {sa.Elapsed.TotalSeconds:0} s)\nbölge: çizim çağrısı (gölge) ve bin üçgen (gölge), sekiz yönün en kötüsü · nesne | siper | arazi | toplam");
        var dok = dk ? new Dictionary<string, long[]>() : null; double tp = 0, tc = 0; int say = 0; long enU = 0; int enC = 0; var yerler = P.L("YER").Select(e => { var l = SCJson.L(e); return (SCJson.S(l[0]), HaritaPaketi.Sayi(l[1]), HaritaPaketi.Sayi(l[2])); }).ToList(); var agir = SU.Where(e => e.Key.Item1 == 1).OrderByDescending(e => e.Value.Sum()).Take(5).ToList(); foreach (var e in agir) yerler.Add(($"ağır siper {e.Value.Sum() / 1000}b", (e.Key.Item2 + .5) * 32 - 2000, (e.Key.Item3 + .5) * 32 - 2000));
        foreach (var (yad, x, z) in yerler)
        {
            double y = C.Yer(x, z) + 1.9; sa.Restart(); Planla((float)x, (float)z, (float)gorus, (float)q); tp += sa.Elapsed.TotalMilliseconds; Say[] en = null; long eu = -1;
            for (int yn = 0; yn < 8; yn++) { double t = Math.Tan(Math.PI / 6), k2 = t * t * (1 + 2.16 * 2.16); var f = new Kam(x, y, z, yn * Math.PI / 4, 60, 2.16, Math.Max(gorus, 2400)) { Gu = gol > 0 ? gol * (1 + (k2 < 1 ? k2 : Math.Sqrt(k2))) + 4 : -1 }; sa.Restart(); var n = Ciz(f, (int)kas, null); tc += sa.Elapsed.TotalMilliseconds; say++; var s = Siper(f, C.Arazi, gorus); var r = Arazi(f, C.Arazi); long u = n.Uc + n.GUc + s.Uc + s.GUc + r.Uc; if (u > eu) { eu = u; en = new[] { n, s, r }; if (dok != null) { } } }
            string M(Say s) => $"{s.Cagri}({s.Golge}) {s.Uc / 1000}({s.GUc / 1000})"; var tt = new Say { Cagri = en.Sum(e => e.Cagri), Golge = en.Sum(e => e.Golge), Uc = en.Sum(e => e.Uc), GUc = en.Sum(e => e.GUc) }; enU = Math.Max(enU, tt.Uc + tt.GUc); enC = Math.Max(enC, tt.Cagri + tt.Golge); Console.WriteLine($"  {yad,-22} {M(en[0]),-26}| {M(en[1]),-20}| {M(en[2]),-14}| {M(tt)}");
            if (dok != null) { dok.Clear(); for (int yn = 0; yn < 8; yn++) Ciz(new Kam(x, y, z, yn * Math.PI / 4, 60, 2.16, 2400) { Gu = gol * 2 }, (int)kas, dok); Console.WriteLine("     " + string.Join(" · ", dok.OrderByDescending(e => e.Value[0] + e.Value[1]).Take(7).Select(e => $"{e.Key} m: {e.Value[2] / 8.0:0.0} kopya {e.Value[0] / 8000}+{e.Value[1] / 8000}b"))); }
        }
        Console.WriteLine($"en kötü: {enC} çağrı, {enU / 1000} bin üçgen; seçim {tp / yerler.Count:0.00} ms, eleme {tc / say:0.00} ms (bu makinede)"); return 0;
    }
}
