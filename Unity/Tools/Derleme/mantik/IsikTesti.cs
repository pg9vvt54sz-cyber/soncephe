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
            var h = new IsikHesap(ad, S(1), S(2), true) { Kip = (int)S(9) }; h.Hesapla(new IsikHesap.Durum { MacSn = S(3), Havada = S(4) > 0, OyuncuY = S(5), Buyut = S(6), TunelKoyu = S(7), Gorus = 1 });
            var c = new List<double>(); c.AddRange(h.Yon); c.AddRange(h.Gun); c.Add(h.GunG); c.Add(h.HemiG); c.AddRange(h.Ust); c.AddRange(h.Alt); c.AddRange(h.Sis); c.Add(h.SisYakin); c.Add(h.SisUzak); c.Add(h.KameraUzak); c.Add(h.KameraYakin); c.AddRange(h.GokUst); c.AddRange(h.GokOrta); c.AddRange(h.GokAlt); c.AddRange(h.GunesYon); c.AddRange(h.GunesRenk); c.Add(h.Pozlama);
            if (ad == "canakkale") { c.Add(h.Aksam); c.Add(h.GunesGor); c.Add(h.GunesRes); c.Add(h.HuzmeG); c.AddRange(h.Dag); c.AddRange(h.Dag2); c.AddRange(h.Huzme); c.AddRange(h.Br); c.AddRange(h.Bk); c.AddRange(h.Ton); }
            var w = SCJson.L(r[8]); if (w.Count != c.Count) { Console.WriteLine("sayı farklı " + w.Count + " " + c.Count); return 1; }
            for (int i = 0; i < c.Count; i++) { double f = Math.Abs(Convert.ToDouble(w[i]) - c[i]); if (f > enb) { enb = f; yer = ad + " ışık " + S(9) + " sn " + S(3) + " alan " + i + " web " + w[i] + " unity " + c[i]; } n++; }
        }
        // oda ortamının dağınık ışığı: Unity'nin sonda işleviyle her eksenin iki ucunun ortalaması, küpün o iki yüzünün ortalamasıdır; uçlardaki sapma bilgi içindir
        var y = new[] { .20, .32, .96, .01, 1.02, .09 }; var k = OrtamKubu.Dagin(y); double sap = 0, ort = 0; Func<double, double, double, double> E = (p, q, z) => k[0] - k[6] + k[3] * p + k[1] * q + k[2] * z + 3 * k[6] * z * z + k[8] * (p * p - q * q);
        for (int i = 0; i < 3; i++) { double u = E(i == 0 ? 1 : 0, i == 1 ? 1 : 0, i == 2 ? 1 : 0), v = E(i == 0 ? -1 : 0, i == 1 ? -1 : 0, i == 2 ? -1 : 0); ort = Math.Max(ort, Math.Abs(u + v - y[i * 2] - y[i * 2 + 1])); sap = Math.Max(sap, Math.Max(Math.Abs(u - y[i * 2]), Math.Abs(v - y[i * 2 + 1]))); }
        Console.WriteLine($"oda ışığı: eksen ortalaması farkı {ort:E1}, uçlarda en çok {sap * .28:F3} (.28 ile)"); if (ort > 1e-9) return 1;
        Console.WriteLine($"{n} sayı, en büyük fark {enb:E2} ({yer})"); return enb < 1e-6 ? 0 : 1;
    }
}
