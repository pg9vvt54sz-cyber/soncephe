// Zafer töreninin yeri bütün maç haritalarında: düz, kuru, üstü açık ve kameranın yolu engelsiz mi. mantik_calistir.py TorenTesti.cs <Art/Web/Veri>
using System; using System.Diagnostics; using System.IO; using SonCephe.Web.Harita; using SonCephe.Web.Oyun;
static class TorenTesti
{
    static int Main(string[] a)
    {
        int kal = 0; foreach (var ad in new[] { "ambar", "arena", "ada", "canakkale" })
        {
            var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[0], "harita_" + ad + ".bytes"))); var C = new HaritaCarpisma(P); var H = new HaritaCarpismaKoprusu(C, P); bool kap = !C.Buyuk; var r = new Random(5); int n = 0, duz = 0, acik = 0, kuru = 0, yayli = 0, engelsiz = 0, tamYay = 0; double enUzak = 0, enCokMs = 0, topMs = 0;
            for (int i = 0; i < 60; i++)
            {
                double x, z; int d = 0; do { x = (r.NextDouble() * 2 - 1) * (C.X - 30); z = (r.NextDouble() * 2 - 1) * (C.Z - 30); if (kap) { x = (r.NextDouble() * 2 - 1) * (C.X - 3); z = (r.NextDouble() * 2 - 1) * (C.Z - 3); } } while (d++ < 500 && (C.Buyuk && (C.Suda(x, z) || C.Arazi.Sinir(x, z) > -5) || C.Engel(x, z, .4, kap ? 0 : C.Arazi.Yer(x, z))));
                double y = H.Zemin(x, z, kap ? .5 : 400); var w = Stopwatch.StartNew(); var T = new TorenYeri(C, (p, q, s) => H.Zemin(p, q, s), x, y, z, kap); foreach (var _ in T.Ara()) { } double ms = w.Elapsed.TotalMilliseconds; topMs += ms; if (ms > enCokMs) enCokMs = ms; var o = T.Sonuc; n++; enUzak = Math.Max(enUzak, Math.Sqrt((o.x - x) * (o.x - x) + (o.z - z) * (o.z - z)));
                double fark = 0; for (int k = 0; k < 16; k++) { double b = k * Math.PI / 8; fark = Math.Max(fark, Math.Abs(H.Zemin(o.x + Math.Sin(b) * 1.75, o.z + Math.Cos(b) * 1.75, kap ? o.y + 2 : 400) - o.y)); } if (fark < .6) duz++; if (C.Isin(o.x, o.y + .4, o.z, 0, 1, 0, 7) >= 6.9) acik++; if (!C.Suda(o.x, o.z)) kuru++; if (o.yay == null) continue; yayli++;
                TorenYeri.Yerlesim(o, 0, kap, out _, out _, out bool tam, out double orta, out double gen); if (tam) tamYay++; int dolu = 0; for (int k = 0; k <= 24; k++) { double g = tam ? k * Math.PI / 12 : orta + gen * (k / 12.0 - 1), dx = Math.Sin(g), dz = Math.Cos(g), l = o.yay.d - .5; if (C.Isin(o.x + dx * .3, o.y + 1.5, o.z + dz * .3, dx, .02, dz, l) < l - .01) dolu++; } if (dolu <= 5) engelsiz++; // kamera ince bir direğin önünden geçebilir
            }
            bool ok = yayli == n && kuru == n && duz >= n * .9 && acik == n && engelsiz >= n * .85; if (!ok) kal++; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + ad + ": " + n + " yer · düz " + duz + " · üstü açık " + acik + " · kuru " + kuru + " · kamera yayı " + yayli + " (tam çember " + tamYay + ", yolu en az %80 boş " + engelsiz + ") · en uzak " + enUzak.ToString("0") + " m · ort " + (topMs / n).ToString("0") + " ms, en çok " + enCokMs.ToString("0") + " ms");
        }
        return kal == 0 ? 0 : 1;
    }
}
