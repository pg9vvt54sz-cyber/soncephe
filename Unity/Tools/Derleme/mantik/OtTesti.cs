// Çanakkale'nin kuru otları: OtUretici.OtUret web'in maki56.js otlar() çıktısıyla karşılaştırılır (is_canakkale.mjs nesne koşusunun olcum_ot.json dosyası). a: ölçüm, Veri klasörü
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Harita;
static class OtTesti
{
    static int Main(string[] a)
    {
        var pk = new HaritaPaketi(File.ReadAllBytes(a[1] + "/harita_canakkale_bitki.bytes")); var om = pk.U1("om"); var bas = new int[250 * 250 + 1]; for (int k = 0; k < 62500; k++) bas[k + 1] = bas[k] + OtUretici.OtSayi(k % 250, k / 250, out _);
        var o = new List<double>(); int hucre = 0, ot = 0, hata = 0; double en = 0; foreach (var x in SCJson.L(SCJson.Parse(File.ReadAllText(a[0]))))
        {
            var l = SCJson.L(x); int i = SCJson.I(l[0]), j = SCJson.I(l[1]); var L = SCJson.L(l[2]); o.Clear(); OtUretici.OtUret(i, j, bas[j * 250 + i], om, o); hucre++; if (o.Count != L.Count * 6) { hata++; continue; }
            for (int k = 0; k < L.Count; k++) { var q = HaritaPaketi.Dizi(L[k]); ot++; for (int c = 0; c < 6; c++) en = Math.Max(en, Math.Abs(q[c] - o[k * 6 + c])); }
        }
        Console.WriteLine($"{hucre} hücre, {ot} ot: sayısı uyuşmayan hücre {hata}, en büyük fark {en:0.###E+0}"); return hata > 0 || en > 1e-9 || ot < 100 ? 1 : 0;
    }
}
