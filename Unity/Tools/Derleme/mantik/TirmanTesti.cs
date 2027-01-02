// Tırmanma: her haritada rastgele engellerin önünde (değişik açı, uzaklık, silahlı/silahsız) zıplama düğmesine basılır; kaçında tırmanılıp üstüne çıkılıyor ya da aşılıyor. mantik_calistir.py TirmanTesti.cs <Art/Web/Veri>
using System; using System.Collections.Generic; using System.IO; using SonCephe.Web.Harita; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun;
static class TirmanTesti
{
    sealed class Sus : IHareketOlay { public void Ses(string a, double s) { } public void Hasar(double n) { } public void Ayak(Nokta p, double h) { } }
    static int Main(string[] a)
    {
        int kal = 0; foreach (var ad in new[] { "canakkale" })
        {
            var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[0], "harita_" + ad + ".bytes"))); var C = new HaritaCarpisma(P); var H = new HaritaCarpismaKoprusu(C, P);
            foreach (bool sil in new[] { false, true })
            {
                var r = new Random(5); int n = 0, ok = 0, yarim = 0, icte = 0; var boy = new SortedDictionary<int, int[]>(); var ornek = new List<string>();
                for (int i = 0; i < 60000 && n < 500; i++)
                {
                    int k = r.Next(C.Sayi), j = k * 6; if (C.Ray[k] == 1) continue; double x0 = C.B[j], x1 = C.B[j + 1], z0 = C.B[j + 2], z1 = C.B[j + 3], ust = C.B[j + 5]; bool xy = r.Next(2) == 0; int s = r.Next(2) * 2 - 1;
                    double en = xy ? z1 - z0 : x1 - x0; if (en < .5) continue; double u = r.Next(1000) / 1000.0, uz = .32 + r.Next(1000) / 1000.0 * .75, sap = (r.Next(1000) / 1000.0 - .5) * 1.1;
                    double x = xy ? (s > 0 ? x1 + uz : x0 - uz) : x0 + .2 + (en - .4) * u, z = xy ? z0 + .2 + (en - .4) * u : (s > 0 ? z1 + uz : z0 - uz), nx = xy ? -s : 0, nz = xy ? 0 : -s;
                    double y = H.Zemin(x, z, ust - .4), h = ust - y; if (h < .55 || h > 2.6 || C.B[j + 4] > y + 1.2) continue; var q = new Nokta { x = x, y = y, z = z }; H.Carp(q, .3, y, 1.6); if (Math.Abs(q.x - x) + Math.Abs(q.z - z) > .02) continue;
                    double tx = xy ? (s > 0 ? x1 : x0) + nx * .35 : x, tz = xy ? z : (s > 0 ? z1 : z0) + nz * .35; q.x = tx; q.y = ust; q.z = tz; if (H.Tavan(x, z, y) < ust + 1.4 || H.Tavan(tx, tz, ust - .5) < ust + 1.3) continue; // üstü kapalı: insan sığmaz
                    bool sig = false; for (double e = .3; e <= .62; e += .1) { double sx = xy ? (s > 0 ? x1 : x0) + nx * e : x, sz = xy ? z : (s > 0 ? z1 : z0) + nz * e; q.x = sx; q.y = ust; q.z = sz; if (Math.Abs(H.Zemin(sx, sz, ust) - ust) > .1) continue; H.Carp(q, .3, ust, 1.6); if (Math.Abs(q.x - sx) + Math.Abs(q.z - sz) < .02) sig = true; } if (!sig) continue; // üstünde duracak yer yok
                    n++; var p = new HareketGovde(); var m = new OyuncuMantigi(H, new Sus(), p); double yaw = Math.Atan2(-nx, -nz) + sap; m.Sifirla(x, y, z, yaw); var g = new OyuncuGirdi { cubukY = 0, silahli = sil, bos = !sil, silahHazir = sil }; double t = 0;
                    for (int c = 0; c < 6; c++) m.Kare(1 / 60.0, t += 1 / 60.0, g); m.Zipla(); bool tir = false; double en2 = y; for (int c = 0; c < 170; c++) { if (c > 6) g.cubukY = tir ? .6 : 0; m.Kare(1 / 60.0, t += 1 / 60.0, g); if (m.yuruyus.tir != null) tir = true; en2 = Math.Max(en2, p.pos.y); if (tir && m.yuruyus.tir == null && c > 20) break; }
                    q.x = p.pos.x; q.y = p.pos.y; q.z = p.pos.z; H.Carp(q, .25, p.pos.y, 1.6); if (Math.Abs(q.x - p.pos.x) + Math.Abs(q.z - p.pos.z) > .12) icte++;
                    int b = (int)(h * 4); if (!boy.TryGetValue(b, out var l)) boy[b] = l = new int[2]; l[1]++; if (tir) { ok++; l[0]++; if (en2 < ust - .3) yarim++; } else if (ornek.Count < 14) ornek.Add($"{x:F1},{y:F1},{z:F1} h{h:F2} sap{sap:F2} uz{uz:F2} en{en:F1} kal{(xy ? x1 - x0 : z1 - z0):F2} {C.MalzemeAdlari[C.Mat[k]]}");
                }
                Console.Write($"{ad} {(sil ? "silahlı" : "boş")}: {ok}/{n} tırmandı, yarım {yarim}, engelin içinde kalan {icte} |"); foreach (var b in boy) Console.Write($" {b.Key / 4.0:F2}:{b.Value[0]}/{b.Value[1]}"); Console.WriteLine(); if (Environment.GetEnvironmentVariable("ORNEK") != null && sil) foreach (var o in ornek) Console.WriteLine("   " + o);
                if (n > 0 && ok < n * .93 || icte > n * .01) kal++;
            }
            Pencereler(ad, H, P, a, ref kal);
        }
        return kal == 0 ? 0 : 1;
    }
    // Pencere: haritada pencere diye tanınan açıklıklar; dururken ve koşarken düğmeye basılır. Öbür yana inmeli, kafa üst duvara ve gövde yanlara girmemeli.
    static void Pencereler(string ad, HaritaCarpismaKoprusu H, HaritaPaketi P, string[] a, ref int kal)
    {
        var C = new HaritaCarpisma(P); var r = new Random(9); var nx = new double[] { 0, 1, 0, -1 }; var nz = new double[] { 1, 0, -1, 0 };
        foreach (bool kos in new[] { false, true })
        {
            int n = 0, ok = 0, icte = 0; double inis = 0; var ornek = new List<string>();
            for (int i = 0; i < 400000 && n < 300; i++)
            {
                int k = r.Next(C.Sayi), j = k * 6, yn = r.Next(4); double x0 = C.B[j], x1 = C.B[j + 1], z0 = C.B[j + 2], z1 = C.B[j + 3], ust = C.B[j + 5]; if (x1 - x0 > 6 || z1 - z0 > 6) continue;
                double cx = (x0 + x1) / 2, cz = (z0 + z1) / 2, uz = (kos ? 2.6 : .55) + (nx[yn] != 0 ? x1 - x0 : z1 - z0) / 2, x = cx - nx[yn] * uz, z = cz - nz[yn] * uz, y = H.Zemin(x, z, ust - .4), h = ust - y; if (h < .5 || h > 1.4 || C.B[j + 4] > y + .6) continue;
                double tv = H.Tavan(cx, cz, ust - .05); if (tv > ust + 1.75 || tv < ust + 1.0) continue; var q = new Nokta { x = x, y = y, z = z }; H.Carp(q, .3, y, 1.6); if (Math.Abs(q.x - x) + Math.Abs(q.z - z) > .02) continue;
                var p = new HareketGovde(); var m = new OyuncuMantigi(H, new Sus(), p); m.Sifirla(x, y, z, Math.Atan2(-nx[yn], -nz[yn])); var g = new OyuncuGirdi { cubukY = kos ? 1 : 0, depar = kos, bos = true }; double t = 0; bool pen = false; string tipi = "";
                for (int c = 0; c < (kos ? 15 : 6); c++) m.Kare(1 / 60.0, t += 1 / 60.0, g); m.Zipla(); for (int c = 0; c < 150; c++) { m.Kare(1 / 60.0, t += 1 / 60.0, g); var T = m.yuruyus.tir; if (T != null) { tipi = T.o.tip.ToString(); pen |= T.o.tip == EngelTipi.Pencere; } else if (pen) break; }
                if (!pen) { if (ornek.Count < 8) ornek.Add($"{x:F1},{y:F1},{z:F1} h{h:F2} açıklık{tv - ust:F2} {tipi}"); continue; } n++; g.cubukY = 0; g.depar = false; double ile = (p.pos.x - cx) * nx[yn] + (p.pos.z - cz) * nz[yn]; if (ile > .25) { ok++; inis += ile; }
                q.x = p.pos.x; q.y = p.pos.y; q.z = p.pos.z; H.Carp(q, .25, p.pos.y, 1.0); if (Math.Abs(q.x - p.pos.x) + Math.Abs(q.z - p.pos.z) > .12) icte++;
            }
            Console.WriteLine($"{ad} pencere {(kos ? "koşarken" : "dururken")}: {ok}/{n} öbür yana indi, iniş ort {inis / Math.Max(1, ok):F2} m, duvarın içinde kalan {icte}"); if (Environment.GetEnvironmentVariable("ORNEK") != null) foreach (var o in ornek) Console.WriteLine("   " + o);
            if (n > 0 && (ok < n * .9 || icte > n * .02)) kal++;
        }
    }
}
