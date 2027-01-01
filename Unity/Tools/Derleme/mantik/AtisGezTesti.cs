// Her silah oyundaki atış ve tepme motoruyla, farklı kare hızlarında şarjör bitene kadar sıkılır: atış hızı, sekme, toparlanma, şarjör, silah değiştirme.
// mantik_calistir.py AtisGezTesti.cs <Art/Web/Veri>
using System; using System.Collections.Generic; using System.IO; using System.Linq; using SonCephe.Web.Savas; using SonCephe.Web.Silah;
static class AtisGezTesti
{
    static int kotu; static void Bak(bool iyi, string s) { if (!iyi) { kotu++; Console.WriteLine("  KALDI " + s); } }
    static int Main(string[] a)
    {
        SilahVeri.Kur(File.ReadAllText(Path.Combine(a[0], "silahlar.json"))); var r = new Random(4); Zar.Kaynak = r.NextDouble; const double DER = 180 / Math.PI;
        foreach (var id in new[] { "M416", "M16", "AUG", "M249", "AKM", "Groza", "Kar98", "M24", "AWM", "Uzi", "UMP", "R870", "M1911" })
        {
            var g = SilahVeri.Bul(id); string satir = $"{id,-6}";
            foreach (int fps in new[] { 20, 30, 60, 120 })
            {
                double dt = 1.0 / fps; var d = SilahDegeri.Hesapla(g, _ => null); var m = new SilahMermisi { sarjor = d.Sarjor, kutu = new YedekKutu { n = 200 } }; var A = new AtisMotoru(); var T = new TepmeMotoru(); double yaw = 0, pitch = 0, t = 0, ilk = -1, son = 0, tepe = 0, yanEn = 0, sekEn = 0; int n = 0; bool seri = g.atis == "seri"; bool bas = true;
                for (int c = 0; c < fps * 40 && m.sarjor > 0; c++) { t += dt; if (!seri) bas = !bas; var i = new AtisGirdi { tetik = bas, kaldirildi = !bas, yerde = true, nisanda = true, buyutme = 1 }; var s = A.Kare(dt, d, m, i, out _); T.Kare(dt, ref yaw, ref pitch, A.Basili); if (s == AtisSonuc.Ates) { if (ilk < 0) ilk = t; son = t; n++; T.Atis(g.tepme, d.TepmeOrani, true, 1, 0, false); A.AtisSonrasi(); } tepe = Math.Max(tepe, pitch); yanEn = Math.Max(yanEn, Math.Abs(yaw)); sekEn = Math.Max(sekEn, T.Sekme); }
                double ara = n > 1 ? (son - ilk) / (n - 1) : 0, hed = SilahDegeri.Tam(g.aralik); double en = seri ? hed : Math.Max(hed, 2 * dt); Bak(n == d.Sarjor, $"{id} {fps} fps: {n}/{d.Sarjor} atış"); Bak(Math.Abs(ara - en) < (seri ? .008 : 2 * dt + .01), $"{id} {fps} fps: atış arası {ara:F3}, olması gereken {en:F3}"); double kal = 0; for (int c = 0; c < fps * 3; c++) { A.Kare(dt, d, m, new AtisGirdi { yerde = true }, out _); T.Kare(dt, ref yaw, ref pitch, false); } kal = pitch;
                Bak(Math.Abs(kal) * DER < .35, $"{id} {fps} fps: atış bitince nişan {kal * DER:F2}° yukarıda kaldı"); Bak(!double.IsNaN(pitch + yaw + T.Sekme + T.Roll), id + " NaN"); Bak(T.Sekme == 0 || T.Sekme < .001, id + " sekme sönmedi"); satir += $" | {fps}: {60 / Math.Max(ara, .001),4:F0}/dk tepe {tepe * DER,4:F1}° yan {yanEn * DER,3:F1}° sek {sekEn * DER,3:F1}°";
                Bak(A.DolumBasla(d, m), id + " şarjör değişmiyor"); double ds = 0; bool bit = false; while (!bit && ds < 10) { ds += dt; A.Kare(dt, d, m, new AtisGirdi { yerde = true }, out bit); } Bak(bit && m.sarjor == d.Sarjor && Math.Abs(ds - d.Dolum) < 2 * dt, $"{id} şarjör {m.sarjor} {ds:F2} sn");
            }
            Console.WriteLine(satir);
        }
        // Kar98 atıp tabancaya geçen hemen ateş eder; Kar98'e dönen beklemeyi atlatamaz
        { var A = new AtisMotoru(); var k = SilahDegeri.Hesapla(SilahVeri.Bul("Kar98"), _ => null); var t = SilahDegeri.Hesapla(SilahVeri.Bul("M416"), _ => null); var mk = new SilahMermisi { sarjor = 5, kutu = new YedekKutu { n = 9 } }; var mt = new SilahMermisi { sarjor = 30, kutu = new YedekKutu { n = 9 } }; var bas = new AtisGirdi { tetik = true, yerde = true }; var bos = new AtisGirdi { yerde = true }; A.SilahDegisti(0, "Kar98"); A.Kare(.016, k, mk, bas, out _); Bak(mk.sarjor == 4, "Kar98 atmadı"); A.SilahDegisti(.4, "M416"); double s = 0; while (mt.sarjor == 30 && s < 3) { s += .016; A.Kare(.016, t, mt, bas, out _); } Bak(s < .45, $"silah değişince {s:F2} sn ateş etmiyor"); A.SilahDegisti(.4, "Kar98"); double s2 = 0; while (mk.sarjor == 4 && s2 < 3) { s2 += .016; A.Kare(.016, k, mk, s2 % .05 < .025 ? bas : bos, out _); } Bak(s + s2 > 1.2, $"Kar98 {s + s2:F2} sn'de ikinci kez attı"); Console.WriteLine($"silah değiştirme: M416 {s:F2} sn sonra, Kar98 {s + s2:F2} sn sonra"); }
        // yarım şarjörde dolum: şarjörlüde ×0,88; Kar98, M24 ve R870'te girecek fişek kadar. Sunucuya en seyrek aralıkta (78 ms) giden evre %55'i mutlaka geçer, yoksa atış sayacı sıfırlanmaz
        foreach (var id in new[] { "M416", "AWM", "M1911", "M249", "Kar98", "M24", "R870" })
        {
            var d = SilahDegeri.Hesapla(SilahVeri.Bul(id), _ => null); bool tek = id == "Kar98" || id == "M24" || id == "R870"; string satir = $"dolum {id,-6} boş {d.Dolum:F2}"; double once = 0;
            foreach (int kalan in new[] { d.Sarjor - 1, d.Sarjor / 2, 0 }) foreach (int yedek in new[] { 200, 1 })
            {
                var m = new SilahMermisi { sarjor = kalan, kutu = new YedekKutu { n = yedek } }; var A = new AtisMotoru(); int gir = Math.Min(d.Sarjor - kalan, yedek); double bek = d.Dolum * (tek ? .35 + .65 * gir / d.Sarjor : kalan > 0 ? .88 : 1), s = 0, ag = 0, sonAg = 0; bool bit = false; Bak(A.DolumBasla(d, m) && A.DolumFisek == gir, $"{id} {kalan}: dolum başlamadı");
                while (!bit && s < 10) { s += 1.0 / 60; A.Kare(1.0 / 60, d, m, new AtisGirdi { yerde = true }, out bit); if (!bit && s - ag >= .078) { ag = s; sonAg = 1 - A.DolumKalan / A.DolumSuresi; } }
                Bak(Math.Abs(s - bek) < .035, $"{id} {kalan}: {s:F2} sn, olması gereken {bek:F2}"); Bak(m.sarjor == kalan + gir && m.Yedek == yedek - gir, $"{id} {kalan}: mermi sayısı {m.sarjor}+{m.Yedek}"); Bak(sonAg > .8, $"{id} {kalan}: ağa giden son evre {sonAg:F2}"); if (yedek == 200) { satir += $" | {kalan} varken {s:F2}"; Bak(s >= once - .02, id + " az eksikte daha uzun"); once = s; }
            }
            Console.WriteLine(satir);
        }
        Console.WriteLine(kotu == 0 ? "ATIŞ: hepsi geçti" : $"ATIŞ: {kotu} KALDI"); return kotu == 0 ? 0 : 1;
    }
}
