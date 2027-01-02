// Görüntü ile çarpışma karşılaştırması (büyük haritalar): görünmeyen kutu, çarpışması olmayan nesne, havada duran nesne. mantik_calistir.py HaritaGorunTesti.cs <Art/Web/Veri> <canakkale|ada> [ayrıntı]
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading; using System.Threading.Tasks; using SonCephe.Map; using SonCephe.Web.Harita;
static class HaritaGorunTesti
{
    static string V; static HaritaPaketi Oku(string y) => new HaritaPaketi(File.ReadAllBytes(Path.Combine(V, y + ".bytes")));
    static HaritaPaketi P0; static readonly ThreadLocal<HaritaCarpisma> TC = new ThreadLocal<HaritaCarpisma>(() => new HaritaCarpisma(P0)); static HaritaCarpisma C => TC.Value; static int[] vur; static bool SiperGec = Environment.GetEnvironmentVariable("SIPER_GEC") == "1"; const float Ad = .22f, Pay = .12f;
    const double Kn = .5; sealed class Hucre { public double G; public uint Bit; public int Gec; public string Ad; } sealed class Kova { public Dictionary<long, Hucre> Hc = new Dictionary<long, Hucre>(); public Dictionary<string, int[]> Gec = new Dictionary<string, int[]>(); public Dictionary<string, List<string>> Hava = new Dictionary<string, List<string>>(); public HashSet<int> H = new HashSet<int>(); public HashSet<long> Gor = new HashSet<long>(); public HaritaCarpisma C; public double[] Yerel; public Dictionary<string, Dictionary<string, int>> YH = new Dictionary<string, Dictionary<string, int>>(); public Dictionary<string, List<string>> Yer = new Dictionary<string, List<string>>(); }
    // nokta: kutuyu işaretle; insan boyundaysa içinden geçiliyor mu bak
    static void Nokta(Kova k, string ad, double x, double y, double z)
    {
        const double Vx = 6; if (!k.Gor.Add(((long)((x + 3000) * Vx) * 40000 + (long)((z + 3000) * Vx)) * 4000 + (long)((y + 100) * Vx))) return; var C = k.C; k.H.Clear(); C.KutulariAl(x - Pay, z - Pay, x + Pay, z + Pay, k.H); var B = C.B; foreach (int i in k.H) { int j = i * 6; if (vur[i] < 1000 && x >= B[j] - Pay && x <= B[j + 1] + Pay && z >= B[j + 2] - Pay && z <= B[j + 3] + Pay && y >= B[j + 4] - Pay && y <= B[j + 5] + Pay) Interlocked.Increment(ref vur[i]); }
        if (ad == null) return; double g = C.Zemin(x, z, y); bool gov = ad != "siper"; Hucre hu = null; if (gov && y - g > -.3 && y - g < 6) { long hk = (long)Math.Floor((x + 3000) / Kn) * 20000 + (long)Math.Floor((z + 3000) / Kn); if (!k.Hc.TryGetValue(hk, out hu)) k.Hc[hk] = hu = new Hucre { G = g, Ad = ad }; if (Math.Abs(g - hu.G) < 1.5) { hu.Bit |= 1u << Math.Max(0, (int)((y - g) / .2)); if (g < hu.G) hu.G = g; } } if (y - g < .7 || y - g > 1.4) return; double a = x, b = z; C.It(ref a, ref b, .25, g); if (C.Buyuk) { double sx = x, sz = z; if (C.Arazi.SinirIcine(ref sx, ref sz)) return; } bool it = Math.Abs(a - x) + Math.Abs(b - z) > 1e-4; if (!k.Gec.TryGetValue(ad, out var s)) k.Gec[ad] = s = new int[2]; s[0]++; if (!it) { s[1]++; if (hu != null) hu.Gec++; if (!k.Yer.TryGetValue(ad, out var l)) k.Yer[ad] = l = new List<string>(); if (k.Yerel != null) { var q = k.Yerel; double dx = x - q[0], dz = z - q[1], c = Math.Cos(q[2]), d = Math.Sin(q[2]); string yk = $"{Math.Round(dx * c - dz * d):0} {Math.Round(y - q[3]):0} {Math.Round(dx * d + dz * c):0}"; if (!k.YH.TryGetValue(ad, out var yh)) k.YH[ad] = yh = new Dictionary<string, int>(); yh.TryGetValue(yk, out int yn); yh[yk] = yn + 1; } if (l.Count < 400) l.Add($"{x:0.0} {y:0.0} {z:0.0}"); }
    }
    static void Ucgen(Kova k, string ad, double[] a, double[] b, double[] c)
    {
        double L(double[] p, double[] q) => Math.Sqrt((p[0] - q[0]) * (p[0] - q[0]) + (p[1] - q[1]) * (p[1] - q[1]) + (p[2] - q[2]) * (p[2] - q[2])); int n = Math.Min(60, 1 + (int)(Math.Max(L(a, b), Math.Max(L(b, c), L(a, c))) / Ad));
        for (int i = 0; i <= n; i++) for (int j = 0; j <= n - i; j++) { double u = (double)i / n, v = (double)j / n, w = 1 - u - v; Nokta(k, ad, a[0] * w + b[0] * u + c[0] * v, a[1] * w + b[1] * u + c[1] * v, a[2] * w + b[2] * u + c[2] * v); }
    }
    static void Siper(Kova k, SiperOrucu o, float[] m) { for (int t = 0; t < 3; t++) { var w = o.K[t]; for (int i = 0; i < w.Ni; i += 3) { var P = new double[3][]; for (int q = 0; q < 3; q++) { int v = w.I[i + q] * 3; P[q] = new[] { -w.P[v] + (double)m[0], w.P[v + 1] + (double)m[1], w.P[v + 2] + (double)m[2] }; } Ucgen(k, t == 2 || !SiperGec ? null : "siper", P[0], P[1], P[2]); } } }
    static void Nesne(Kova k, HaritaPaketi p, string on)
    {
        var ag = p.L("ag"); var ay = p.F4("ay"); var ai = p.U2("ai"); var ai4 = p.U4("ai4"); var Y = SiperPaketi.Sutun(p.I4("ny"), 3); var Q = p.I2("nq"); var S = p.F4("no"); var kk = p.U1("kk"); var mal = p.L("mal");
        foreach (var o in p.L("grup"))
        {
            var g = SCJson.O(o); string ad = SCJson.S(g["ad"]); int n0 = SCJson.I(g["n0"]), n = SCJson.I(g["n"]); if (ad.StartsWith("agacp") || ad.EndsWith("ufuk") || ad.EndsWith("_uzak") || ad.EndsWith("cikartma") || ad == "obus_zemin" || ad.StartsWith("yol") && !SCJson.S(p.L("mal")[SCJson.I(SCJson.L(SCJson.L(SCJson.L(SCJson.L(g["K"])[0])[3])[0])[1])]).EndsWith("_bet") || ad == "cali" || ad == "Bitki") continue; bool yaprak = ad.StartsWith("agac_") || ad.StartsWith("yol"); /* yaprak geçilir */
            foreach (var kl in SCJson.L(g["K"])) { var kd = SCJson.L(kl); if (SCJson.F(kd[0]) > 0 || SCJson.I(kd[2]) == 2) continue; foreach (var pr in SCJson.L(kd[3])) { var A = SCJson.L(ag[SCJson.I(SCJson.L(pr)[0])]); int v0 = SCJson.I(A[1]), vn = SCJson.I(A[2]), i0 = SCJson.I(A[3]), im = SCJson.I(A[4]); bool kit = SCJson.I(A[5]) == -2; string ml = SCJson.S(mal[SCJson.I(SCJson.L(pr)[1])]); if (ml == "su15" || ml.EndsWith("_ot") || ml.EndsWith("kaldirim") || ml.EndsWith("_uzak")) continue; bool gec = yaprak || ml.EndsWith("yaprak") || ml.EndsWith("cali"); double K(int v, int c) => kit ? BitConverter.ToInt16(kk, v * 20 + c * 2) / 32767.0 : ay[v * 3 + c];
                for (int e = n0; e < n0 + n; e++)
                {
                    double x = Q[e * 4], y = Q[e * 4 + 1], z = Q[e * 4 + 2], w = Q[e * 4 + 3], l = Math.Sqrt(x * x + y * y + z * z + w * w); x /= l; y /= l; z /= l; w /= l; k.Yerel = new[] { Y[e * 3] * .001, Y[e * 3 + 2] * .001, 2 * Math.Atan2(y, w), Y[e * 3 + 1] * .001 }; double sx = S[e * 3], sy = S[e * 3 + 1], sz = S[e * 3 + 2]; double[] W(int v) { double a = -K(v, 0) * sx, b = K(v, 1) * sy, c = K(v, 2) * sz, tx = 2 * (y * c - z * b), ty = 2 * (z * a - x * c), tz = 2 * (x * b - y * a); return new[] { a + w * tx + y * tz - z * ty + Y[e * 3] * .001, b + w * ty + z * tx - x * tz + Y[e * 3 + 1] * .001, c + w * tz + x * ty - y * tx + Y[e * 3 + 2] * .001 }; }
                    double en = 1e9; double[] ea = null; for (int v = v0; v < v0 + vn; v++) { var q = W(v); double h = q[1] - Math.Max(C.Yer(q[0], q[2]), C.Zemin(q[0], q[2], q[1] + .3)); if (h < en || ea == null) { en = h; ea = q; } } string isim = on + ad; if (en > .12 && ea != null) { if (!k.Hava.TryGetValue(isim, out var hl)) k.Hava[isim] = hl = new List<string>(); hl.Add($"{en:0.00} ({ea[0]:0.0} {ea[1]:0.0} {ea[2]:0.0})"); }
                    for (int i = 0; i < im; i += 3) { int I(int q) => v0 + (vn > 65535 ? (int)ai4[i0 + i + q] : ai[i0 + i + q]); Ucgen(k, gec ? null : isim, W(I(0)), W(I(1)), W(I(2))); }
                } } }
        }
    }
    // Görüneni olup çarpışması olmayan yer için kutu: yerden kesintisiz yükselen kütle (asılı bez, lento sayılmaz). En çok 5,4 m: sunucu yerden 6 m yüksekte tırmananı geri çeker.
    static void Uret(List<Kova> T, string cikti)
    {
        // yerden yükselen kütle + (alt > .5 m) havada başlayan ama gövdeye değen parça: düşmüş kanat, eğik blok. Çadır bezi ve bariyer kolu sayılmaz: girişi kapatmasın
        var S = new Dictionary<(int, int), (double g, double u, double a)>(); var say = new Dictionary<string, int>(); foreach (var k in T) foreach (var e in k.Hc)
        {
            var h = e.Value; if (h.Gec < 2 || h.Ad.StartsWith("Cadir") || h.Ad == "AskeriCadir" || h.Ad == "Nobetci" || h.Ad.StartsWith("ev/") || h.Ad.StartsWith("kale") || h.Ad == "Istasyon" || h.Ad == "Gozetleme" || h.Ad.StartsWith("merdiven") || h.Ad.StartsWith("torba") || h.Ad.EndsWith("bayrak") || h.Ad.StartsWith("es_") || h.Ad.StartsWith("don_")) continue;
            int b = 0, son = -1, bosluk = 0; for (; b < 30; b++) if ((h.Bit >> b & 1) != 0) { son = b; bosluk = 0; } else if (++bosluk > 3) break; double alt = 0;
            if (son < 3) { son = -1; for (b = 2; b < 8 && (h.Bit >> b & 1) == 0; b++) { } if (b > 7) continue; alt = b * .2; bosluk = 0; for (; b < 30; b++) if ((h.Bit >> b & 1) != 0) { son = b; bosluk = 0; } else if (++bosluk > 3) break; if (son < 3) continue; }
            double u = Math.Min(5.4, (son + 1) * .2); int hx = (int)(e.Key / 20000), hz = (int)(e.Key % 20000); string ad = alt > 0 ? h.Ad + "*" : h.Ad; say.TryGetValue(ad, out int n); say[ad] = n + 1; if (!S.TryGetValue((hx, hz), out var o)) S[(hx, hz)] = (h.G, u, alt); else S[(hx, hz)] = (Math.Min(o.g, h.G), Math.Max(o.g + o.u, h.G + u) - Math.Min(o.g, h.G), o.a == 0 || alt == 0 ? 0 : Math.Min(o.g + o.a, h.G + alt) - Math.Min(o.g, h.G));
        }
        var L = new List<float>(); foreach (var h in S.Keys.OrderBy(q => q.Item1).ThenBy(q => q.Item2).ToList())
        {
            if (!S.TryGetValue(h, out var o)) continue; double A(double g, double al) => al > 0 ? g + al : g - .4; double ust = o.g + o.u, alt = A(o.g, o.a); int zn = h.Item2, xn = h.Item1; S.Remove(h); bool Uy(int x, int z) => S.TryGetValue((x, z), out var q) && Math.Abs(q.g + q.u - ust) < .3 && (q.a > 0) == (o.a > 0) && (o.a == 0 || Math.Abs(q.g + q.a - alt) < .3);
            while (zn - h.Item2 < 7 && Uy(xn, zn + 1)) { zn++; var q = S[(xn, zn)]; alt = Math.Min(alt, A(q.g, q.a)); S.Remove((xn, zn)); }
            while (xn - h.Item1 < 7) { bool tam = true; for (int z = h.Item2; z <= zn; z++) tam &= Uy(xn + 1, z); if (!tam) break; xn++; for (int z = h.Item2; z <= zn; z++) { var q = S[(xn, z)]; alt = Math.Min(alt, A(q.g, q.a)); S.Remove((xn, z)); } }
            L.Add((float)(h.Item1 * Kn - 3000)); L.Add((float)((xn + 1) * Kn - 3000)); L.Add((float)(h.Item2 * Kn - 3000)); L.Add((float)((zn + 1) * Kn - 3000)); L.Add((float)alt); L.Add((float)ust);
        }
        var by = new byte[L.Count * 4]; Buffer.BlockCopy(L.ToArray(), 0, by, 0, by.Length); File.WriteAllBytes(cikti, by); Console.WriteLine($"== ek kutu {L.Count / 6}: " + string.Join(", ", say.OrderByDescending(e => e.Value).Select(e => e.Key + " " + e.Value)));
    }
    static int Main(string[] a)
    {
        V = a[0]; string h = a[1]; HaritaCarpisma.Web = a.Length > 3; int ay = a.Length > 2 ? int.Parse(a[2]) : 8; var sa = System.Diagnostics.Stopwatch.StartNew(); var P = Oku("harita_" + h); P0 = P; vur = new int[C.Sayi]; var isler = new List<Action<Kova>>();
        if (h == "canakkale")
        {
            var q = new SiperParcalari(Oku("harita_canakkale_parca")); foreach (var f in Directory.GetFiles(V, "harita_canakkale_b" + (Environment.GetEnvironmentVariable("BOLGE") ?? "??") + ".bytes")) { var ad = Path.GetFileNameWithoutExtension(f); var p = new SiperPaketi(Oku(ad)); for (int b = 0; b < 1; b++) { int bb = b; isler.Add(k => { var o = new SiperOrucu(q, k.C.Arazi); for (int d = bb; d < p.DilimSayi; d++) { int tur = p.Dilim[d * 23 + 2]; if (tur != SiperPaketi.L1 && tur != SiperPaketi.TorbaY && tur != SiperPaketi.Tel) continue; o.Sifir(); o.Yaz(p, d, p.Kare); var m = new float[3]; Array.Copy(p.Kare, p.Dilim[d * 23] * 4, m, 0, 3); Siper(k, o, m); } }); } }
            isler.Add(k => Nesne(k, Oku("harita_canakkale_nesne"), ""));
        }
        else { isler.Add(k => Nesne(k, Oku("harita_ada_nesne"), "")); foreach (var f in Directory.GetFiles(V, "harita_ada_e*_*.bytes")) { var ad = Path.GetFileNameWithoutExtension(f); isler.Add(k => Nesne(k, Oku(ad), "ev/")); } }
        var T = new List<Kova>(); Parallel.ForEach(isler, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => { var k = new Kova { C = C }; i(k); k.Gor = null; lock (T) T.Add(k); });
        Console.WriteLine($"süre {sa.ElapsedMilliseconds} ms, kutu {C.Sayi}");
        var G = new Dictionary<string, int[]>(); var Y = new Dictionary<string, List<string>>(); foreach (var k in T) { foreach (var e in k.Gec) { if (!G.TryGetValue(e.Key, out var s)) G[e.Key] = s = new int[2]; s[0] += e.Value[0]; s[1] += e.Value[1]; } foreach (var e in k.Yer) { if (!Y.TryGetValue(e.Key, out var s)) Y[e.Key] = s = new List<string>(); s.AddRange(e.Value); } }
        Console.WriteLine("== içinden geçilen (insan boyu nokta, geçilen)"); var r = new Random(1); foreach (var e in G.OrderByDescending(e => e.Value[1]).Take(40)) if (e.Value[1] > 20) Console.WriteLine($"  {e.Key}: {e.Value[0]} / {e.Value[1]} (%{100.0 * e.Value[1] / e.Value[0]:0}) " + string.Join(" | ", Y[e.Key].OrderBy(_ => r.Next()).Take(ay)));
        Console.WriteLine("== içinden geçilen, modelin kendi yerinde (x y z: nokta)"); foreach (var k in T) foreach (var e in k.YH.OrderByDescending(e => e.Value.Values.Sum()).Take(12)) Console.WriteLine($"  {e.Key}: " + string.Join(" | ", e.Value.OrderByDescending(v => v.Value).Take(ay * 3).Select(v => v.Key + ": " + v.Value))); Console.WriteLine("== havada"); foreach (var k in T) foreach (var e in k.Hava) Console.WriteLine($"  {e.Key}: {e.Value.Count} adet " + string.Join(" | ", e.Value.OrderByDescending(s => s).Take(ay)));
        if (a.Length > 3) Uret(T, a[3]); var bos = new List<int>(); var B = C.B; for (int i = 0; i < C.Sayi; i++) if (vur[i] == 0) bos.Add(i); Console.WriteLine($"== görüntüsü olmayan kutu {bos.Count}"); var E = bos.Select(i => { int j = i * 6; double x = (B[j] + B[j + 1]) / 2, z = (B[j + 2] + B[j + 3]) / 2, g = C.Arazi.Al(x, z); return (i, x, z, g, ust: B[j + 5] - g, alt: B[j + 4] - g, sx: B[j + 1] - B[j], sz: B[j + 3] - B[j + 2]); }).ToList();
        foreach (var gr in E.GroupBy(e => (C.Ray[e.i], C.Mat[e.i], Yukseklik(e.ust))).OrderByDescending(g => g.Count())) Console.WriteLine($"  ray {gr.Key.Item1} mat {C.MalzemeAdlari[gr.Key.Item2]} üst {gr.Key.Item3}: {gr.Count()}  " + string.Join(" | ", gr.OrderBy(_ => r.Next()).Take(ay).Select(e => $"{e.x:0.0} {e.z:0.0} alt {e.alt:0.0} üst {e.ust:0.0} {e.sx:0.0}x{e.sz:0.0}"))); return 0;
    }
    static string Yukseklik(double u) => u < .35 ? "yerde" : u < 1.2 ? "alçak" : "yüksek";
}
