// SON CEPHE – gövdenin dikliği (158): omurların doğrulması (LobiTutus.GovdeDik, HareketIK'in dağıttığı gibi) ve silahlı göğüs eğimi web ile aynı mı.
//   SC_WEB=<158+ web> node govde_web.mjs /tmp/govde.json && python3 ../mantik_calistir.py GovdeTesti.cs /tmp/govde.json
using System; using System.Collections.Generic; using System.IO; using System.Reflection; using System.Runtime.Serialization; using SonCephe.Map; using SonCephe.Web.Arayuz.Sahneler; using UnityEngine;
static class GovdeTesti
{
    static double D(object o) => Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture);
    static int Main(string[] a)
    {
        int kotu = 0; void Sonuc(string ad, bool iyi, string ek) { if (!iyi) kotu++; Console.WriteLine((iyi ? "geçti " : "KALDI ") + ad + " · " + ek); } var J = SCJson.O(SCJson.Parse(File.ReadAllText(a[0])));
        // omurlar: bel, göğüs, üst göğüs toplamda gd/3, 2gd/3, gd geriye; boyun yarısını, baş tamamını geri alır
        var H = new Dictionary<string, double[]>(); double eb = 0, yan = 0, kal = 0; int n = 0; double[] pay = { 1 / 3.0, 2 / 3.0, 1, .5, 0 };
        foreach (var o in SCJson.L(SCJson.Get(J, "kare")))
        {
            var k = SCJson.L(o); string ad = (string)k[0]; double gd = LobiTutus.GovdeDik(new Vector3(-(float)D(k[1]), (float)D(k[2]), (float)D(k[3])), new Vector3(0, 1, 0), new Vector3(0, 0, 1), (float)D(k[4])); n++;
            if (!H.TryGetValue(ad, out var h)) H[ad] = h = new double[4]; h[0]++; h[1] += Math.Atan2(D(k[3]), D(k[2])) * 57.3; h[2] += gd * 57.3; for (int i = 0; i < 5; i++) { double f = Math.Abs(D(k[5 + 2 * i]) + gd * pay[i]); eb = Math.Max(eb, f); h[3] = Math.Max(h[3], f * 57.3); yan = Math.Max(yan, D(k[6 + 2 * i])); } kal = Math.Max(kal, Math.Max(D(k[15]), D(k[16])));
        }
        foreach (var h in H) Console.WriteLine($"   {h.Key,-12} öne eğim {h.Value[1] / h.Value[0]:0.0}°, geri alınan {h.Value[2] / h.Value[0]:0.0}°, en büyük fark {h.Value[3]:0.000}°");
        Sonuc("omurların doğrulması", n > 300 && eb < .002, n + " kare, en büyük fark " + (eb * 57.3).ToString("0.000") + "°, yana sapma " + (yan * 57.3).ToString("0.000") + "°"); Sonuc("kalça ve ayak yerinde", kal < .001, (kal * 1000).ToString("0.00") + " mm");
        // göğsün silahlı eğimi
        var T = typeof(LobiTutus); var t = (LobiTutus)FormatterServices.GetUninitializedObject(T); const BindingFlags B = BindingFlags.NonPublic | BindingFlags.Instance; void Koy(string ad, object v) => T.GetField(ad, B).SetValue(t, v); var M = T.GetMethod("GogusHedef", B | BindingFlags.Public); Koy("_p", new float[8]); double eg = 0; int m = 0;
        foreach (var o in SCJson.L(SCJson.Get(J, "gogus")))
        {
            var k = SCJson.L(o); float F(int i) => (float)D(k[i]); Koy("_wk", F(1)); Koy("_wd", F(2)); Koy("_wh", F(4)); Koy("_ws", 0f); Koy("_wy", 0f); Koy("_ad", 0f); Koy("_faz", F(8) * .5f); var g = new LobiTutus.MacGirdi { nisan = F(3), savas = F(5), com = F(6), yon = F(7) };
            var p = new object[] { 0f, 0f, 0f, g, 0f, 0f, 0f }; M.Invoke(t, p); eg = Math.Max(eg, Math.Abs((float)p[4] - D(k[9]))); m++;
        }
        Sonuc("silahlı göğüs eğimi", m > 1000 && eg < 2e-6, m + " rastgele durum, en büyük fark " + eg.ToString("0.0e+0") + " rad"); Console.WriteLine(kotu == 0 ? "HEPSİ GEÇTİ" : kotu + " KALDI"); return kotu == 0 ? 0 : 1;
    }
}
