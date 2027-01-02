// Performans çekirdekleri: web'in gerçek koduyla karşılaştırma (performans_web.json, performans_web.mjs üretir) ve kendi kuralları.
//   python3 mantik_calistir.py mantik/PerformansTesti.cs mantik/performans_web.json
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using SonCephe.Map;
using SonCephe.Web.Performans;

static class PerformansTesti
{
    static int s_Kotu, s_N;
    static void Bak(bool ok, string ad) { s_N++; if (!ok) { s_Kotu++; Console.WriteLine("  KALDI: " + ad); } }
    static double S(object o) => Convert.ToDouble(o);
    static List<object> L(object o) => (List<object>)o;

    sealed class Is : IKareIsi { public int n, yapilan; public Action her; public bool Adim() { yapilan++; her?.Invoke(); return --n <= 0; } }
    sealed class T : ITik { public int n; public float top; public Action her; public void Tik(float dt) { n++; top += dt; her?.Invoke(); } }

    static int Main(string[] a)
    {
        var w = (Dictionary<string, object>)SCJson.Parse(File.ReadAllText(a[0]));
        TempoBak(w); TonBak(w); TabloBak(); KuyrukBak(); OlcumBak(); SesBak(); KuralBak(w);
        Console.WriteLine($"{s_N} denetim, {s_Kotu} hata"); return s_Kotu == 0 ? 0 : 1;
    }

    static void TempoBak(Dictionary<string, object> w)
    {
        int yari = 0;
        foreach (Dictionary<string, object> t in L(w["tempo"]))
        {
            var x = new Tempo(); if (S(t["yari"]) > 0) x.Hazirla(true); var iz = new StringBuilder(); double hedef = S(t["hedef"]);
            foreach (var e in L(t["ev"])) { var v = L(e); int n = (int)S(v[4]); for (int i = 0; i < n; i++) { x.Kare(1 / S(v[0]), hedef, S(v[1]), (int)S(v[2]), S(v[3]) > 0); if (i % 40 == 39) { iz.Append(x.Hal); if (x.Hal > 1) yari++; } } iz.Append('|').Append(x.Bekle).Append('|'); }
            Bak(iz.ToString() == (string)t["iz"], "Tempo hedef " + hedef);
        }
        Bak(yari > 50, "Tempo yarı hız evreleri de sınandı: " + yari);
        foreach (var o in L(w["lobi"])) { var v = L(o); Bak(Tempo.LobiHizi((int)S(v[0]), S(v[1]), S(v[2]) > 0, S(v[3]) > 0) == (int)S(v[4]), "LobiHizi"); }
    }

    static void TonBak(Dictionary<string, object> w)
    {
        var nk = L(w["nokta"]); var pz = L(w["poz"]); var rk = L(w["renk"]); double en = 0; int o = 0;
        foreach (var p in pz) foreach (var q in nk)
        {
            var P = L(p); var Q = L(q); int k = (int)S(P[0]); int mac = k < 6 ? 0 : k < 12 ? 1 : 2 + (k - 12) / 2; k = k < 6 ? k : k < 12 ? k - 6 : 1 + (k - 12) % 2; double e = S(P[3]), r = S(Q[0]) * e, g = S(Q[1]) * e, b = S(Q[2]) * e;
            TonEgrisi.TonEsle(ref r, ref g, ref b, S(P[1]) > 0, S(P[2])); r = TonEgrisi.SrgbYap(r); g = TonEgrisi.SrgbYap(g); b = TonEgrisi.SrgbYap(b);
            TonEgrisi.StilUygula(ref r, ref g, ref b, (TonEgrisi.Stil)k, mac);
            en = Math.Max(en, Math.Max(Math.Abs(r - S(rk[o])), Math.Max(Math.Abs(g - S(rk[o + 1])), Math.Abs(b - S(rk[o + 2]))))); o += 3;
        }
        Console.WriteLine($"  ton+stil: {o / 3} renk, web'in GLSL'iyle en büyük fark {en * 255:0.00}/255"); Bak(en < 0.004, "ton eşleme ve stil web ile aynı");
        double t = 0; for (double x = 0.001; TonEgrisi.Notr(x) < 1; x *= 1.1) t = Math.Max(t, Math.Abs(TonEgrisi.NotrTers(TonEgrisi.Notr(x)) / x - 1)); Bak(t < 1e-6, "Neutral tersi " + t);
        double m = 0; foreach (var c in new[] { new[] { .2, .5, .8 }, new[] { .72, .78, .85 }, new[] { .1, .12, .2 }, new[] { .9, .6, .4 } })
        { double r = c[0], g = c[1], b = c[2]; TonEgrisi.EkranTers(ref r, ref g, ref b, 1.3); r *= 1.3; g *= 1.3; b *= 1.3; TonEgrisi.TonEsle(ref r, ref g, ref b, false, 0); m = Math.Max(m, Math.Abs(TonEgrisi.SrgbYap(r) - c[0]) + Math.Abs(TonEgrisi.SrgbYap(g) - c[1]) + Math.Abs(TonEgrisi.SrgbYap(b) - c[2])); }
        Bak(m < 1e-6, "EkranTers gidiş dönüş " + m);
        double h = 0; for (double v = 0; v <= 1; v += 0.0007) h = Math.Max(h, Math.Abs(TonEgrisi.YarimCoz(TonEgrisi.Yarim(v)) - v)); Bak(h < 0.0003, "yarım duyarlık " + h);
    }

    // URP'nin LDR yolunu taklit eder: Neutral → hızlı olmayan sRGB → tablo (üç yönlü doğrusal okuma). Tek renk hatası ekran sayısı olarak.
    static void TabloBak()
    {
        const int B = TonEgrisi.Boy; var d = new ushort[B * B * B * 4]; var sw = Stopwatch.StartNew();
        foreach (var (st, ak, hdr, gece) in new[] { (TonEgrisi.Stil.Renkli, 0, false, 0.0), (TonEgrisi.Stil.Renkli, 1, false, 0.0), (TonEgrisi.Stil.Savas, 2, false, 0.0), (TonEgrisi.Stil.Savas, 3, false, 0.0), (TonEgrisi.Stil.Savas, 4, true, 0.0), (TonEgrisi.Stil.Savas, 5, true, 0.0), (TonEgrisi.Stil.Sinematik, 0, true, 0.0), (TonEgrisi.Stil.Klasik, 0, false, 1.0) })
        {
            sw.Restart(); TonEgrisi.Tablo(d, st, ak, hdr, gece, 0, B); double sure = sw.Elapsed.TotalMilliseconds;
            var rs = new Random(5); double en = 0, top = 0; int n = 0; var hepsi = new List<double>();
            for (int i = 0; i < 40000; i++)
            {
                double p = Math.Pow(10, -2.3 + rs.NextDouble() * 2.6), doy = rs.NextDouble(), r = p * (1 - doy * rs.NextDouble()), g = p * (1 - doy * rs.NextDouble()), b = p * (1 - doy * rs.NextDouble());
                double x = Math.Min(1, TonEgrisi.SrgbYap(TonEgrisi.Notr(r))) * (B - 1), y = Math.Min(1, TonEgrisi.SrgbYap(TonEgrisi.Notr(g))) * (B - 1), z = Math.Min(1, TonEgrisi.SrgbYap(TonEgrisi.Notr(b))) * (B - 1);
                int xi = Math.Min(B - 2, (int)x), yi = Math.Min(B - 2, (int)y), zi = Math.Min(B - 2, (int)z);
                TonEgrisi.TonEsle(ref r, ref g, ref b, hdr, gece); r = TonEgrisi.SrgbYap(r); g = TonEgrisi.SrgbYap(g); b = TonEgrisi.SrgbYap(b); TonEgrisi.StilUygula(ref r, ref g, ref b, st, ak);
                for (int c = 0; c < 3; c++)
                {
                    double v = 0; for (int q = 0; q < 8; q++) { int X = xi + (q & 1), Y = yi + (q >> 1 & 1), Z = zi + (q >> 2); double k = ((q & 1) == 1 ? x - xi : 1 - x + xi) * ((q & 2) != 0 ? y - yi : 1 - y + yi) * (q > 3 ? z - zi : 1 - z + zi); v += k * TonEgrisi.YarimCoz(d[(Y * B * B + Z * B + X) * 4 + c]); }
                    double f = Math.Abs(v - (c == 0 ? r : c == 1 ? g : b)); en = Math.Max(en, f); top += f; n++; hepsi.Add(f);
                }
            }
            hepsi.Sort(); double p99 = hepsi[(int)(hepsi.Count * .99)];
            Console.WriteLine($"  tablo {st}{(ak > 0 ? "+maç" + ak : "")}{(hdr ? "+hdr" : "")}{(gece > 0 ? "+gece" : "")}: ortalama {top / n * 255:0.00}, %99 {p99 * 255:0.0}, en çok {en * 255:0.0} /255, {sure:0} ms");
            Bak(top / n * 255 < 1.0 && p99 * 255 < 8, "tablo doğruluğu " + st);
        }
    }

    static void KuyrukBak()
    {
        double saat = 0; int hata = 0; var k = new KareKuyrugu(() => saat, e => hata++);
        var x = new Is { n = 5, her = () => saat += 1 }; var y = new Is { n = 1, her = () => saat += 1 }; var z = new Is { n = 1 };
        k.Ekle(x); k.Ekle(z, IsOnceligi.Bos); k.Ekle(y, IsOnceligi.Yuksek);
        Bak(k.Calistir(2, false) == 2 && y.yapilan == 1 && x.yapilan == 1, "yüksek öncelik önce, bütçede durur"); Bak(k.Calistir(0, false) == 1 && x.yapilan == 2, "bütçe 0 olsa da bir adım"); k.Calistir(100, false); Bak(x.yapilan == 5 && z.yapilan == 0 && k.Bekleyen == 1, "boş iş yalnız rahat karede"); k.Calistir(100, true); Bak(k.Bekleyen == 0, "boş iş yapıldı");
        k.Ekle(new Is { n = 9, her = () => throw new Exception() }); var s = new Is { n = 1 }; k.Ekle(s); k.Calistir(100, false); Bak(hata == 1 && s.yapilan == 1 && k.Bekleyen == 0, "hatalı iş düşer, sıradaki çalışır");
        for (int i = 0; i < 100; i++) k.Ekle(new Is { n = 1 }); Bak(k.Calistir(100, false) == 100, "halka büyür");
        var t10 = new T(); var t2 = new T(); k.TikEkle(t10, 10); k.TikEkle(t2, 2); for (int i = 0; i < 600; i++) k.TikKare(1 / 60f);
        Bak(Math.Abs(t10.n - 100) <= 15 && Math.Abs(t2.n - 20) <= 1 && Math.Abs(t2.top - 10) < .6, $"tik sıklığı {t10.n} {t2.n} {t2.top}");
        var cik = new T(); cik.her = () => { k.TikCikar(cik); k.TikEkle(new T(), 5); }; k.TikEkle(cik, 60); for (int i = 0; i < 10; i++) k.TikKare(1 / 30f); Bak(cik.n == 1 && k.TikSayisi == 3, $"Tik içinden çıkar/ekle {cik.n} {k.TikSayisi}");
        int en = 0; var k2 = new KareKuyrugu(() => 0, e => { }); var hep = new T[30]; int kare = 0; for (int i = 0; i < 30; i++) { hep[i] = new T { her = () => kare++ }; k2.TikEkle(hep[i], 10); }
        for (int i = 0; i < 120; i++) { kare = 0; k2.TikKare(1 / 60f); if (i > 12) en = Math.Max(en, kare); } Bak(en <= 10, "aynı sıklıktakiler karelere dağılır: en çok " + en);
        long b0 = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 1000; i++) { k2.TikKare(1 / 60f); k2.Calistir(1, true); } Bak(GC.GetAllocatedBytesForCurrentThread() - b0 == 0, "kare başına bellek ayrılmaz");
    }

    static void OlcumBak()
    {
        var o = new OlcumOzeti(); o.Sifirla(); int dk = 0; o.Kare(1800, 0, 0, 0, 1); for (int i = 0; i < 400; i++) o.Kare(16.6f, 8, 0, 0, 1); Bak(o.YarimSn < 1, "ilk 6 sn sayılmaz");
        o.Sifirla(0); for (int i = 0; dk < 8 && i < 100000; i++) if (o.Kare(i % 100 == 0 ? 50f : dk < 4 ? 16.75f : 25.25f, 9, dk > 5 ? 2 : 0, 1, .9f)) { o.Kapat(60, 3, 900, 1200); dk++; }
        var d = o.Dakikalar[0]; Bak(Math.Abs(d.fps - 1000 / (16.75 * .99 + .5)) < .1 && Math.Abs(d.dusuk1 - 20) < .3 && d.takilma == 0 && Math.Abs(d.isMs - 9) < .01, $"dakika özeti {d.fps} {d.dusuk1}");
        var m = o.Metin("Son Cephe ölçümü"); Bak(m.Contains("Süreyle değişim: -3") && m.Contains("sıcak") && m.Contains("3-1 x0.90") && m.Contains("900 (1200)"), "metin\n" + m);
        long b0 = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 1000; i++) o.Kare(17, 9, 0, 0, 1); Bak(GC.GetAllocatedBytesForCurrentThread() == b0, "ölçüm bellek ayırmaz"); Bak(Math.Abs(d.p95 - 16.75) < .01 && Math.Abs(d.p999 - 50.25) < .01, $"yüzdelikler {d.p95} {d.p999}"); Bak(new OlcumOzeti().Metin("x").Contains("Henüz"), "boş metin");
    }

    static void KuralBak(Dictionary<string, object> w)
    {
        foreach (var o in L(w["anim"])) { var v = L(o); Bak(Math.Abs(AnimasyonKurali.Aralik((float)S(v[0]), S(v[1]) > 0, (float)S(v[2]), (int)S(v[3])) - S(v[4])) < 1e-4, "animAra"); }
        foreach (var o in L(w["boy"])) { var v = L(o); Bak(Math.Abs(AnimasyonKurali.PikselBoy((float)S(v[0]), (float)S(v[1]), (float)S(v[2]), (float)S(v[3])) / S(v[4]) - 1) < 1e-3, "pikselBoy"); }
        foreach (var o in L(w["mesafe"])) { var v = L(o); Bak(Math.Abs(AnimasyonKurali.MesafeOrani((int)S(v[0]), (int)S(v[1]), (int)S(v[2])) - S(v[3])) < 1e-5, "mesafeOrani"); }
        foreach (var o in L(w["sinir"])) { var v = L(o); Bak(SonCephe.Profile.GraphicsManager.DuzeySinir((int)S(v[0])) == (int)S(v[1]), "duzeySinir"); }
        for (int d = 0; d < 6; d++) for (int s = 0; s < 6; s++)
        {
            RenkYonetici.Sec((TonEgrisi.Stil)s, false, d % 2 == 0, d, out var st, out int ak); bool re = s == 1;
            Bak(st == (re && d % 2 == 0 ? TonEgrisi.Stil.Savas : (TonEgrisi.Stil)s) && ak == (d < 2 ? 1 : re ? d : 0), "stil seçimi"); RenkYonetici.Sec((TonEgrisi.Stil)s, true, false, d, out st, out ak); Bak(ak == 0 && st == (re ? TonEgrisi.Stil.Savas : (TonEgrisi.Stil)s), "lobi stili");
        }
        float y = 0; bool acik = GorunurlukKapisi.Karar(false, true, .1f, ref y); Bak(acik, "görününce hemen açılır"); int n = 0; while (acik && n < 50) { acik = GorunurlukKapisi.Karar(acik, false, .1f, ref y); n++; } Bak(n >= 5 && n <= 6, "yarım saniye sonra kapanır " + n); Bak(!GorunurlukKapisi.Karar(false, false, 1, ref y), "kapalı kalır");
        KareYonetici.Butce(16.7f, 8f, false, out double ms, out bool bos); Bak(ms == 4 && bos, "rahat kare bütçesi"); KareYonetici.Butce(16.7f, 16f, false, out ms, out bos); Bak(ms == .5 && !bos, "dolu kare bütçesi"); KareYonetici.Butce(16.7f, 16f, true, out ms, out bos); Bak(ms == 14 && bos, "yükleme bütçesi");
    }

    static void SesBak()
    {
        Bak(SesKurali.Onem("ates_akm_1") == 3 && SesKurali.Onem("ad_beton_2") == 2 && SesKurali.Onem("carpma_metal") == 2 && SesKurali.Onem("ruzgar") == 1, "ses önemi");
        Bak(Math.Abs(SesHavuzu.Azalma(true, 2, 4) - 1) < 1e-6 && Math.Abs(SesHavuzu.Azalma(true, 44, 4) - 4 / 48.0) < 1e-6 && SesHavuzu.Azalma(false, 99, 4) == 1, "ses azalması");
        Bak(SesKurali.Sinir(1, true) == 22 && SesKurali.Sinir(0, false) == 14 && SesKurali.Sinir(2, true) == 40, "ses sınırı");
        Bak(!SesKurali.Calinir(1, 5, 120, 22, 22) && SesKurali.Calinir(3, 5, 120, 30, 22) && !SesKurali.Calinir(3, 5, 120, 34, 22) && !SesKurali.Calinir(3, 121, 120, 0, 22), "çalınma kararı");
        Bak(SesKurali.Gecikme(40) == 0 && Math.Abs(SesKurali.Gecikme(343) - 1) < 1e-5 && SesKurali.Gecikme(900) == 1.2f && SesKurali.Kesim(10, false) == 20000 && SesKurali.Kesim(10, true) == 1100 && Math.Abs(SesKurali.Kesim(94, false) - 10000) < .1, "gecikme ve kesim");
    }
}
