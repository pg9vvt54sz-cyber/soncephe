using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Harita;
// SON CEPHE – IsikHesap ile web'in updateSky'ı (isik_sorular.mjs) karşılaştırması
static class IsikTesti
{
    static int Main(string[] a)
    {
        double enb = 0; string yer = ""; int n = 0;
        foreach (var o in SCJson.L(SCJson.Parse(File.ReadAllText(a[0]))))
        {
            var r = SCJson.L(o); double S(int i) => Convert.ToDouble(r[i]); string ad = SCJson.S(r[0]);
            var h = new IsikHesap(ad, S(1), S(2), true); h.Hesapla(new IsikHesap.Durum { MacSn = S(3), Havada = S(4) > 0, OyuncuY = S(5), Buyut = S(6), TunelKoyu = S(7), Gorus = 1 });
            var c = new List<double>(); c.AddRange(h.Yon); c.AddRange(h.Gun); c.Add(h.GunG); c.Add(h.HemiG); c.AddRange(h.Ust); c.AddRange(h.Alt); c.AddRange(h.Sis); c.Add(h.SisYakin); c.Add(h.SisUzak); c.Add(h.KameraUzak); c.Add(h.KameraYakin); c.AddRange(h.GokUst); c.AddRange(h.GokOrta); c.AddRange(h.GokAlt); c.AddRange(h.GunesYon); c.AddRange(h.GunesRenk); c.Add(h.Pozlama);
            if (ad == "canakkale") { c.Add(h.Aksam); c.Add(h.GunesGor); c.Add(h.GunesRes); c.Add(h.HuzmeG); c.AddRange(h.Dag); c.AddRange(h.Dag2); c.AddRange(h.Huzme); }
            var w = SCJson.L(r[8]); if (w.Count != c.Count) { Console.WriteLine("sayı farklı " + w.Count + " " + c.Count); return 1; }
            for (int i = 0; i < c.Count; i++) { double f = Math.Abs(Convert.ToDouble(w[i]) - c[i]); if (f > enb) { enb = f; yer = ad + " sn " + S(3) + " alan " + i + " web " + w[i] + " unity " + c[i]; } n++; }
        }
        double tb = 0; var q = new double[3]; var p = new double[3]; for (int i = 1; i < 20; i++) for (int j = 1; j < 20; j++) for (int k = 1; k < 20; k++) { var e = new[] { i / 21.0, j / 21.0, k / 21.0 }; IsikHesap.TonTersi(e, 1.495, q); if (q[0] <= 0 || q[1] <= 0 || q[2] <= 0) continue; IsikHesap.Ton(q, 1.495, p); for (int s = 0; s < 3; s++) tb = Math.Max(tb, Math.Abs(p[s] - e[s])); }
        Console.WriteLine($"{n} sayı, en büyük fark {enb:E2} ({yer}); ton tersi en büyük fark {tb:E2}"); return enb < 1e-6 && tb < 2e-3 ? 0 : 1;
    }
}
