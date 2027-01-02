// Çanakkale 1915'in otu, gelinciği, sarı çiçeği ve yerdeki taşları: Ot1915.Uret web'in cnk1915.js otKare çıktısıyla karşılaştırılır (is_canakkale.mjs nesne koşusunun olcum_ot.json dosyası). a: ölçüm, Veri klasörü
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Harita;
static class OtTesti
{
    static int Main(string[] a)
    {
        var pk = new HaritaPaketi(File.ReadAllBytes(a[1] + "/harita_canakkale_bitki.bytes")); int b = (int)pk.S("b"); var c = new HaritaCarpisma(new HaritaPaketi(File.ReadAllBytes(a[1] + "/harita_canakkale.bytes"))); string[] ad = { "Ot", "Gelincik", "SariCicek", "Tas1", "Tas2", "Tas3" };
        var o = new List<double>(); int kare = 0, ot = 0, tas = 0, hata = 0; double en = 0; var J = SCJson.O(SCJson.Parse(File.ReadAllText(a[0]))); foreach (var (kat, n, adim) in new[] { ("om", (int)pk.S("n"), 5), ("om8", (int)pk.S("n8"), 8) }) foreach (var x in SCJson.L(J[kat]))
        {
            var om = pk.U1(kat);
            var l = SCJson.L(x); var L = SCJson.L(l[2]); o.Clear(); Ot1915.Uret(SCJson.I(l[0]), SCJson.I(l[1]), b, n, adim, om, o); kare++; if (o.Count != L.Count * Ot1915.Boy) { hata++; if (hata < 4) Console.WriteLine($"  kare {l[0]},{l[1]}: web {L.Count}, C# {o.Count / Ot1915.Boy}"); continue; }
            for (int k = 0; k < L.Count; k++) { var q = SCJson.L(L[k]); int p = k * Ot1915.Boy; double S(int i) => Convert.ToDouble(q[i]); ot++; if (o[p] > 2) tas++; if (SCJson.S(q[0]) != ad[(int)o[p]]) hata++; double y = c.Arazi.Al(o[p + 1], o[p + 2]) - (o[p] > 2 ? .03 : .04); foreach (double f in new[] { S(1) - o[p + 1], S(2) - y, S(3) - o[p + 2], S(4) - o[p + 3], S(5) - o[p + 4], S(6) - o[p + 5], S(7) - o[p + 6], S(8) - o[p + 7] }) en = Math.Max(en, Math.Abs(f)); }
        }
        Console.WriteLine($"{kare} kare, {ot} kopya ({tas} taş): uyuşmayan {hata}, en büyük fark {en:0.###E+0}"); return hata > 0 || en > 1e-6 || ot < 100 ? 1 : 0;
    }
}
