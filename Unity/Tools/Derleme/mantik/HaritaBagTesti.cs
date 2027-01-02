// Oyunun haritaya bağlandığı yerler: sesin duvarla kesilmesi (HaritaDunyasi.Gorur), dik merdivenler, su derinliği. mantik_calistir.py HaritaBagTesti.cs <Art/Web/Veri>
using System; using System.Collections.Generic; using System.IO; using SonCephe.Web.Harita; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun;
static class HaritaBagTesti
{
    static int kal; static void D(string ad, bool ok, string ek) { if (!ok) kal++; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + ad + ": " + ek); }
    static int Main(string[] a)
    {
        foreach (var ad in new[] { "canakkale" })
        {
            var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[0], "harita_" + ad + ".bytes"))); var C = new HaritaCarpisma(P); var H = new HaritaCarpismaKoprusu(C, P); var r = new Random(3);
            // kutunun iki yanı birbirini görmez, aynı yandaki iki nokta görür
            int n = 0, kes = 0, ayni = 0, bos = 0; for (int i = 0; i < 200000 && n < 400; i++)
            {
                int k = r.Next(C.Sayi); double x0 = C.B[k * 6], x1 = C.B[k * 6 + 1], z0 = C.B[k * 6 + 2], z1 = C.B[k * 6 + 3], y0 = C.B[k * 6 + 4], y1 = C.B[k * 6 + 5]; if (C.Ray[k] == 2 || C.Ray[k] == 1 && C.Buyuk || /* 2: tel örgü, ses geçer */ y1 - y0 < 2 || x1 - x0 > 1 || z1 - z0 < 2) continue; double z = (z0 + z1) / 2, y = (y0 + y1) / 2;
                if (C.Engel(x0 - .6, z, .1, y) || C.Engel(x1 + .6, z, .1, y)) continue; n++; if (!C.Gorur(x0 - .6, y, z, x1 + .6, y, z)) kes++; if (C.Gorur(x0 - .6, y, z, x0 - .5, y, z)) bos++;
            }
            D(ad + " ses: duvar keser", n == 0 ? C.Buyuk : kes == n && bos == n, n + " duvar, kesen " + kes + ", aynı yanda açık " + bos);
            var L = new List<Merdiven>(); HaritaCarpismaKoprusu.Merdivenler(C, P, L); int cik = 0, tut = 0, bak = 0; foreach (var m in L)
            {
                var h = new MerdivenHareketi(H); h.liste.Add(m); double g = m.y0; var p = new Nokta { x = m.x - m.nx * .55, y = g, z = m.z - m.nz * .55 }; var b = h.Bul(p, m.nx, m.nz, out bool ust); if (b == null || ust) continue; tut++; double yaw = m.yaw; h.Basla(b, false, p, yaw); var son = MerdivenSonu.Suruyor; double en = p.y; for (int t = 0; t < 3000 && son == MerdivenSonu.Suruyor; t++) { son = h.Kare(p, yaw, 1 / 60.0, 1, 1, false, .38, true); en = Math.Max(en, p.y); } if (son == MerdivenSonu.Yer && Math.Abs(p.y - (double.IsNaN(m.cikY) ? m.y1 : m.cikY)) < .05) cik++; else if (++bak < 9) Console.WriteLine($"   {son} y {p.y:0.00} en {en:0.00} · y0 {m.y0:0.00} y1 {m.y1:0.00} cikY {m.cikY:0.00} cikIle {m.cikIle:0.00} basta zemin {H.Zemin(m.x - m.nx * .55, m.z - m.nz * .55, m.y0 + .4):0.00} evre {h.evre}");
            }
            D(ad + " merdiven", L.Count == 0 ? ad == "arena" : tut >= L.Count * .95 && cik >= L.Count * .95, L.Count + " merdiven, alttan tutunulan " + tut + ", üste çıkılan " + cik);
            { int yz = 0, fk = 0; double ed = 0; for (int i = 0; i < 20000; i++) { double x = (r.NextDouble() * 2 - 1) * C.X, z = (r.NextDouble() * 2 - 1) * C.Z, d0 = C.Arazi.Al(x, z), de = H.Derin(x, z); if (de > 1.1) yz++; if (Math.Abs(de + d0) > 1e-9 || d0 < 0 && C.SuYuksekligi(x, z) != 0) fk++; ed = Math.Max(ed, de); } D(ad + " deniz", C.Arazi.DenizVar && yz > 2000 && fk == 0, $"yüzülen nokta {yz}/20000, en derin {ed:0.0} m, uyuşmayan {fk}"); if (ad != "ada") continue; }
            int su = 0, uy = 0, der = 0; for (int i = 0; i < 20000; i++) { double x = (r.NextDouble() * 2 - 1) * C.X, z = (r.NextDouble() * 2 - 1) * C.Z, d = H.Derin(x, z); if (z < HaritaCarpismaKoprusu.BekZ == false) continue; if (Math.Abs(d + C.Arazi.Al(x, z)) < 1e-9) uy++; su++; if (d > 1.15) der++; } D("ada su derinliği arazinin altı", uy == su && der > 200, su + " nokta, yüzülecek kadar derin " + der);
        }
        return kal == 0 ? 0 : 1;
    }
}
