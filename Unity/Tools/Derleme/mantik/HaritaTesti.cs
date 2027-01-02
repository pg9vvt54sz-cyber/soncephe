// Haritanın C# çarpışma sorgularını canlı sunucunun işlevleriyle karşılaştırır. Kullanım: node harita_sorular.mjs s.json 4000 && mantik_calistir.py mantik/HaritaTesti.cs s.json <Art/Web/Veri klasörü>
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Harita;
static class HaritaTesti
{
    static readonly Dictionary<string, (int n, int kotu, double en, string ornek)> F = new();
    static void Bak(string ad, double bek, double gel, string yer) { F.TryGetValue(ad, out var f); double d = bek == gel ? 0 : Math.Abs(bek - gel); if (double.IsNaN(d)) d = 1e9; f.n++; if (d > 1e-6) { f.kotu++; if (f.ornek == null) f.ornek = yer + " beklenen " + bek + " gelen " + gel; } if (d > f.en) f.en = d; F[ad] = f; }
    static double S(double v) => double.IsPositiveInfinity(v) ? 1e30 : double.IsNegativeInfinity(v) ? -1e30 : v;
    static double[] Yol(SiperSorgu.Tirmanis t) { if (t == null) return Array.Empty<double>(); var o = new double[17]; t.P.CopyTo(o, 0); o[12] = t.H; t.D.CopyTo(o, 13); o[16] = t.Yaw; return o; }
    static int Main(string[] a)
    { HaritaCarpisma.Web = true;
        var J = SCJson.O(SCJson.Parse(File.ReadAllText(a[0]))); int kotu = 0;
        foreach (var kv in J)
        { if (!File.Exists(Path.Combine(a[1], "harita_" + kv.Key + ".bytes"))) continue;   // soru dosyasında kaldırılan haritalar da olabilir
            F.Clear(); var sw = System.Diagnostics.Stopwatch.StartNew(); var H = new HaritaCarpisma(new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[1], "harita_" + kv.Key + ".bytes")))); long ms = sw.ElapsedMilliseconds; var d = SCJson.O(kv.Value); int say = 0;
            foreach (var o in SCJson.L(d["q"]))
            {
                var l = SCJson.L(o); var q = new double[l.Count]; for (int i = 0; i < q.Length; i++) q[i] = l[i] is List<object> ? 0 : HaritaPaketi.Sayi(l[i]); say++;
                double x = q[0], z = q[1], y = q[2], r = q[6]; string yer = $"#{say} ({x:F3},{z:F3},{y:F3})";
                if (H.Buyuk) Bak("yer", q[7], H.Yer(x, z), yer);
                Bak("zemin", q[8], H.Zemin(x, z, y), yer); Bak("ışın", q[9], H.Isin(x, y + 1.5, z, q[3], q[4], q[5], 220), yer); Bak("ışın türü", q[10], H.SonIsinKutu < 0 ? H.SonIsinKutu : 0, yer);
                double px = x, pz = z; H.It(ref px, ref pz, r, y, 1.6, true); Bak("itme", 0, Math.Abs(px - q[11]) + Math.Abs(pz - q[12]), yer); Bak("engel", q[13], H.Engel(x, z, r, y) ? 1 : 0, yer); Bak("suda", q[14], H.Suda(x, z) ? 1 : 0, yer);
                var P = H.Buyuk ? H.Arazi.Siper : null; if (P == null) continue;
                Bak("tavan", q[15], S(P.Tavan(x, z, y)), yer); Bak("yeraltı", q[16], P.Yeralti(x, z, y) ? 1 : 0, yer); Bak("siperde", q[17], P.Siperde(x, z, y) ? 1 : 0, yer); Bak("yakın", q[18], P.Yakin(x, z, r) ? 1 : 0, yer);
                px = x; pz = z; P.ItArac(ref px, ref pz, .5, H.Yer(x, z)); Bak("araç itme", 0, Math.Abs(px - q[19]) + Math.Abs(pz - q[20]), yer); if (!H.Arazi.DenizVar) Bak("sınır", q[21], H.Arazi.Sinir(x, z), yer); var m = P.MerdivenBul(x, y, z); Bak("merdiven", q[22], m == null ? -1 : m.I, yer);
                double yaw = q[24], g = H.Zemin(x, z, y); SiperSorgu.BosMu bos = (bx, by, bz, br) => H.Bos(bx, by, bz, br, 1.7); var t = P.Tirman(x, g, z, yaw, .38, bos, false, out bool kapali); Kiyas("tırmanma", SCJson.L(l[25]), Yol(t), yer); Bak("tırmanma kapalı", q[26], kapali ? 1 : 0, yer); Kiyas("engelden atlama", SCJson.L(l[27]), Yol(P.EngelTir(x, g, z, yaw, .38, 4, bos)), yer);
            }
            if (d.ContainsKey("a")) { int i = 0; foreach (var o in SCJson.L(d["a"])) { var q = HaritaPaketi.Dizi(o); double x = q[0], z = q[1]; var A = H.Arazi; string yer = $"a{i} ({x:F3},{z:F3})"; Bak("arazi", q[2], A.Al(x, z), yer); Bak("eğim", q[3], A.Egim(x, z), yer); Bak("karışım", q[4], A.Mk(x, z, i % 4), yer); Bak("kar()", q[5], WebSayi.Kar(x, z, i), yer); Bak("kaya no", q[6], A.KayaNo(x, z), yer); if (A.BuyukKayalar.Length > 0) { int n = A.BuyukKayaNo(x, z); Bak("büyük kaya", q[7], n, yer); Bak("büyük kaya y", q[8], A.BuyukKayaY(x, z, q[10], n), yer); } if (A.Siper != null) Bak("krater y", q[9], A.Siper.KrY(x, z), yer); i++; } }
            Console.WriteLine($"{kv.Key}: {say} nokta, açılış {ms} ms, kutu {H.Sayi}"); foreach (var f in F) { Console.WriteLine($"  {f.Key,-18} {f.Value.n} soru, farklı {f.Value.kotu}, en büyük fark {f.Value.en:G3}" + (f.Value.kotu > 0 ? " | " + f.Value.ornek : "")); kotu += f.Value.kotu; }
        }
        Console.WriteLine(kotu == 0 ? "GEÇTİ" : "FARK VAR: " + kotu); return kotu == 0 ? 0 : 1;
    }
    static void Kiyas(string ad, List<object> b, double[] g, string yer) { if (b.Count != g.Length) { Bak(ad, b.Count, g.Length, yer + " boy"); return; } double en = 0; for (int i = 0; i < g.Length; i++) en = Math.Max(en, Math.Abs(HaritaPaketi.Sayi(b[i]) - g[i])); Bak(ad, 0, en, yer); }
}
