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
        { var A = new AtisMotoru(); var k = SilahDegeri.Hesapla(SilahVeri.Bul("Kar98"), _ => null); var t = SilahDegeri.Hesapla(SilahVeri.Bul("M416"), _ => null); var mk = new SilahMermisi { sarjor = 5, kutu = new YedekKutu { n = 9 } }; var mt = new SilahMermisi { sarjor = 30, kutu = new YedekKutu { n = 9 } }; var bas = new AtisGirdi { tetik = true, yerde = true }; var bos = new AtisGirdi { yerde = true }; A.SilahDegisti(0, "Kar98"); A.Kare(.016, k, mk, bas, out _); Bak(mk.sarjor == 4, "Kar98 atmadı"); A.SilahDegisti(.4, "M416"); double s = 0; while (mt.sarjor == 30 && s < 3) { s += .016; A.Kare(.016, t, mt, bas, out _); } Bak(s < .45, $"silah değişince {s:F2} sn ateş etmiyor"); A.SilahDegisti(.4, "Kar98"); double s2 = 0; while (mk.sarjor == 4 && s2 < 3) { s2 += .016; A.Kare(.016, k, mk, s2 % .05 < .025 ? bas : bos, out _); } Bak(s + s2 >= SilahDegeri.Tam(k.Bilgi.aralik) - .02, $"Kar98 {s + s2:F2} sn'de ikinci kez attı"); Console.WriteLine($"silah değiştirme: M416 {s:F2} sn sonra, Kar98 {s + s2:F2} sn sonra"); }
        // kurmalı tüfek: hazırken bastığın karede ateş; sürgü biterken erken dokunuş kaybolmaz; çok erken dokunuş sonradan patlamaz; silah değişince unutulur
        foreach (var id in new[] { "Kar98", "M24", "AWM", "R870" }) foreach (int fps in new[] { 20, 30, 60, 120 })
        {
            double dt = 1.0 / fps; var g = SilahVeri.Bul(id); var d = SilahDegeri.Hesapla(g, _ => null); SilahMermisi Dolu() => new SilahMermisi { sarjor = d.Sarjor, kutu = new YedekKutu { n = 99 } }; AtisGirdi G(bool b) => new AtisGirdi { tetik = b, kaldirildi = !b, yerde = true, nisanda = true, buyutme = 8 };
            var A = new AtisMotoru(); var m = Dolu(); Bak(A.Kare(dt, d, m, G(true), out _) == AtisSonuc.Ates, $"{id} {fps} fps: hazırken basınca aynı karede ateş etmedi");
            A.Kare(dt, d, m, G(false), out _); while (A.Bekleme > .25) A.Kare(dt, d, m, G(false), out _); double kal = A.Bekleme, gec = 0; var r1 = A.Kare(dt, d, m, G(true), out _); gec += dt; while (r1 != AtisSonuc.Ates && gec < 1) { r1 = A.Kare(dt, d, m, G(false), out _); gec += dt; } Bak(r1 == AtisSonuc.Ates && gec <= kal + 2 * dt, $"{id} {fps} fps: erken dokunuş kayboldu ({gec:F2}/{kal:F2})");
            int fz = 0; for (int c = 0; c < fps * 2; c++) if (A.Kare(dt, d, m, G(false), out _) == AtisSonuc.Ates) fz++; Bak(fz == 0, $"{id} {fps} fps: bir dokunuşta fazladan {fz} atış");
            A = new AtisMotoru(); m = Dolu(); A.Kare(dt, d, m, G(true), out _); A.Kare(dt, d, m, G(false), out _); A.Kare(dt, d, m, G(true), out _); fz = 0; for (int c = 0; c < fps * 2; c++) if (A.Kare(dt, d, m, G(false), out _) == AtisSonuc.Ates) fz++; Bak(fz == 0, $"{id} {fps} fps: çok erken dokunuş sonradan patladı");
            A = new AtisMotoru(); m = Dolu(); A.SilahDegisti(0, id); A.Kare(dt, d, m, G(true), out _); while (A.Bekleme > .25) A.Kare(dt, d, m, G(false), out _); A.Kare(dt, d, m, G(true), out _); A.SilahDegisti(.1, "M416"); A.SilahDegisti(.1, id); fz = 0; for (int c = 0; c < fps * 2; c++) if (A.Kare(dt, d, m, G(false), out _) == AtisSonuc.Ates) fz++; Bak(fz == 0, $"{id} {fps} fps: silah değişince eski dokunuş ateşledi");
            // sunucu/mac.js atisHak: en hızlı ateşte ve her boşalışta dolumla hiçbir vuruş reddedilmez (sa: web'in atış arası)
            double sa = id == "Kar98" ? 1.25 : id == "M24" ? 1.05 : id == "AWM" ? 1.4 : .95; foreach (int doldur in new[] { 5, 1, 2 }) { A = new AtisMotoru(); m = Dolu(); double hak = 3, son = 0, t = 0; int atis = 0, red = 0; bool b = false; while (t < 60) { t += dt; b = !b; if (A.Kare(dt, d, m, G(b), out _) == AtisSonuc.Ates) { hak = Math.Min(3, hak + (t - son) / sa * 1.15); son = t; atis++; if (hak < 1) red++; else hak--; } if (d.Sarjor - m.sarjor >= doldur && !A.Dolduruyor) A.DolumBasla(d, m); m.kutu.n = 99; } Bak(red == 0, $"{id} {fps} fps, {doldur} mermide bir dolum: sunucu {atis} atışın {red} tanesini saymaz"); if (fps == 60) Console.WriteLine($"  {id} {doldur} mermide dolum: 60 sn'de {atis} atış, sunucunun reddettiği {red}"); }
        }
        // isabet payı: yalnız Ali ve Esma (Askim) hesabında 5 cm, 200 m'ye kadar; yandan 4,5 cm kaçan mermi değer, 6 cm kaçan değmez
        {
            Bak(IsabetHesabi.HesapPayi("Ali") == .05 && IsabetHesabi.HesapPayi("Askim") == .05 && IsabetHesabi.HesapPayi("") == 0 && IsabetHesabi.HesapPayi("Ahu") == 0 && IsabetHesabi.HesapPayi(null) == 0, "isabet payı hesapları"); Bak(IsabetHesabi.Pay == 0, "pay baştan açık");
            var u = new GovdeOlcu { konum = UnityEngine.Vector3.zero, olcek = 1 }; bool V(float kac, string h, float uz = 10f) { IsabetHesabi.Pay = IsabetHesabi.HesapPayi(h); bool r0 = IsabetHesabi.Govde(u, new UnityEngine.Vector3(.235f + kac, 1f, -uz), UnityEngine.Vector3.forward, 400, out _, out _); IsabetHesabi.Pay = 0; return r0; }
            Bak(V(-.01f, "") && !V(.015f, "") && V(.045f, "Ali") && V(.045f, "Askim") && !V(.06f, "Ali") && !V(.045f, ""), "isabet payı 5 cm değil"); const float U = .04f; /* herkesteki uzaklık payı (80 m'den sonra 4 cm) */ Bak(V(U + .04f, "Ali", 195f) && V(U + .04f, "Askim", 195f) && !V(U + .04f, "", 195f) && !V(U + .04f, "Ali", 205f) && V(U - .01f, "", 205f), "isabet payı 200 m'ye kadar değil"); Console.WriteLine("  isabet payı: 4,5 cm yandan herkes " + V(.045f, "") + ", Ali " + V(.045f, "Ali") + "; 195 m'de Ali " + V(U + .04f, "Ali", 195f) + ", 205 m'de " + V(U + .04f, "Ali", 205f));
        }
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
