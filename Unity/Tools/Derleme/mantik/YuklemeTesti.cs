// SON CEPHE – yükleme çubuğunun sayısı (YuklemeOrani) web'deki YUK ile adım adım aynı mı, geri gidiyor mu, aşamanın sonunu aşıyor mu.
//   SC_WEB=<158+ web> node yukleme_web.mjs /tmp/yuk.json && python3 ../mantik_calistir.py YuklemeTesti.cs /tmp/yuk.json
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Arayuz;
static class YuklemeTesti
{
    static double D(object o) => Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture);
    static int Main(string[] a)
    {
        int n = 0, yazi = 0, geri = 0, asti = 0, kotu = 0; double eb = 0; void Sonuc(string ad, bool iyi, string ek) { if (!iyi) kotu++; Console.WriteLine((iyi ? "geçti " : "KALDI ") + ad + " · " + ek); }
        foreach (var so in SCJson.L(SCJson.Parse(File.ReadAllText(a[0]))))
        {
            var Y = new YuklemeOrani(); Y.Bitti(); Y.Sifirla(); double once = 0, son = 1;
            foreach (var ko in SCJson.L(so))
            {
                var k = SCJson.L(ko); switch ((int)D(k[0]))
                {
                    case 0: Y.Bas(D(k[1]), D(k[2])); son = D(k[2]); break;
                    case 1: Y.Oran(D(k[1])); break;
                    case 2: Y.Kare(D(k[1])); n++; eb = Math.Max(eb, Math.Abs(Y.Deger - D(k[2]))); if (Y.Sayi != (int)D(k[3])) yazi++; if (Y.Deger < once) geri++; if (Y.Deger > son + 1e-9) asti++; once = Y.Deger; break;
                    default: Y.Bitti(); if (Y.Sayi != 100 || D(k[2]) != 100) yazi++; break;
                }
            }
        }
        Sonuc("web ile aynı", n > 500 && eb < 1e-9 && yazi == 0, n + " kare, en büyük fark " + eb.ToString("0.0e+0") + ", yanlış sayı " + yazi); Sonuc("geri gitmez, aşamayı aşmaz", geri == 0 && asti == 0, geri + " geri, " + asti + " aşım");
        var q = new YuklemeOrani(); q.Bildir(10, 60, .5); for (int i = 0; i < 100; i++) q.Kare(.05); double v = q.Deger; q.Bildir(10, 60, .2); q.Kare(.05); q.Bildir(4, 10, 0); q.Kare(.05); Sonuc("küçük oran ve eski aşama çubuğu geri çekmez", q.Deger >= v && v > 34, v.ToString("0.0") + " → " + q.Deger.ToString("0.0"));
        q.Oran(double.NaN); q.Kare(5); Sonuc("bitmeden 100 yazmaz", q.Sayi < 100, q.Sayi.ToString()); Console.WriteLine(kotu == 0 ? "HEPSİ GEÇTİ" : kotu + " KALDI"); return kotu == 0 ? 0 : 1;
    }
}
