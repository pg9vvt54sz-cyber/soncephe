// Çanakkale'nin kuru otları: OtUretici.OtUret web'in maki56.js otlar() çıktısıyla karşılaştırılır (is_canakkale.mjs nesne koşusunun olcum_ot.json dosyası). a: ölçüm, Veri klasörü, [çakıl ölçümü: harabeciz126.js tasSer]
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Harita;
static class OtTesti
{
    static int Main(string[] a)
    {
        var pk = new HaritaPaketi(File.ReadAllBytes(a[1] + "/harita_canakkale_bitki.bytes")); var om = pk.U1("om"); var bas = new int[250 * 250 + 1]; for (int k = 0; k < 62500; k++) bas[k + 1] = bas[k] + OtUretici.OtSayi(k % 250, k / 250, out _);
        var o = new List<double>(); int hucre = 0, ot = 0, hata = 0; double en = 0; foreach (var x in SCJson.L(SCJson.Parse(File.ReadAllText(a[0]))))
        {
            var l = SCJson.L(x); int i = SCJson.I(l[0]), j = SCJson.I(l[1]); var L = SCJson.L(l[2]); o.Clear(); OtUretici.OtUret(i, j, bas[j * 250 + i], om, o); hucre++; if (o.Count != L.Count * 6) { hata++; continue; }
            for (int k = 0; k < L.Count; k++) { var q = HaritaPaketi.Dizi(L[k]); ot++; for (int c = 0; c < 6; c++) en = Math.Max(en, Math.Abs(q[c] - o[k * 6 + c])); }
        }
        Console.WriteLine($"{hucre} hücre, {ot} ot: sayısı uyuşmayan hücre {hata}, en büyük fark {en:0.###E+0}"); int k0 = a.Length > 2 ? Cakil(a[2], a[1]) : 0; return hata > 0 || en > 1e-9 || ot < 100 || k0 > 0 ? 1 : 0;
    }
    // web'in örnek matrisleri tek duyarlıklıdır: yer 0,1 mm, dönüş 1e-4 içinde aynı olmalı
    static int Cakil(string f, string veri)
    {
        var hp = new HaritaPaketi(File.ReadAllBytes(veri + "/harita_canakkale.bytes")); var h = new HaritaCarpisma(hp); var n = new HaritaPaketi(File.ReadAllBytes(veri + "/harita_canakkale_nesne.bytes")); var al = n.L("harabeAlan"); var ha = new List<double[]>(); foreach (var q in al) ha.Add(HaritaPaketi.Dizi(q)); var kl = SCJson.O(SCJson.Get(hp.Bilgi, "kale")); double kx = HaritaPaketi.Sayi(kl["x"]), kz = HaritaPaketi.Sayi(kl["z"]), ky = HaritaPaketi.Sayi(kl["yari"]); var av = new[] { kx - ky, kx + ky, kz - ky, kz + ky };
        int say = 0, hata = 0; double en = 0, ed = 0; foreach (var o in SCJson.L(SCJson.Parse(File.ReadAllText(f))))
        {
            var l = SCJson.L(o); double x = HaritaPaketi.Sayi(l[0]), z = HaritaPaketi.Sayi(l[1]); const double R = 42 /* ölçüm masaüstü ayarında */; const int C = YakinUretici.Hucre; var L = new List<double[]>(); var t = new List<double>();
            for (int j = (int)Math.Floor((z - R) / C); j <= (z + R) / C; j++) for (int i = (int)Math.Floor((x - R) / C); i <= (x + R) / C; i++) { t.Clear(); YakinUretici.Cakil(i, j, h.Arazi.Siper, ha, av, t); for (int k = 0; k < t.Count; k += 7) { double dx = t[k] - x, dz = t[k + 1] - z, u = Math.Sqrt(dx * dx + dz * dz), b = t[k + 2]; if (u > R || b < .06 && u > R * .55) continue; double s = b * (u > R - 6 ? (R - u) / 6 : 1); L.Add(new[] { t[k + 3], t[k], h.Arazi.Al(t[k], t[k + 1]) + b * .12, t[k + 1], s, t[k + 4], t[k + 5], t[k + 6] }); } }
            var W = SCJson.L(l[2]); if (W.Count != L.Count) { hata++; Console.WriteLine($"  ({x}, {z}): web {W.Count}, C# {L.Count}"); } foreach (var w0 in W)
            {
                var w = HaritaPaketi.Dizi(w0); double[] e = null; double y = 1e9; foreach (var q in L) { double u = Math.Abs(q[1] - w[10]) + Math.Abs(q[3] - w[12]); if (u < y) { y = u; e = q; } } if (e == null || e[0] != w[0] || y > .01) { hata++; continue; } say++; en = Math.Max(en, Math.Max(y, Math.Abs(e[2] - w[11]))); if (e[4] < .005) continue;
                double a = Math.Cos(e[5]), b = Math.Sin(e[5]), c = Math.Cos(e[6]), d = Math.Sin(e[6]), g = Math.Cos(e[7]), s = Math.Sin(e[7]); var M = new[] { c * g, a * s + b * g * d, b * s - a * g * d, -c * s, a * g - b * s * d, b * g + a * s * d, d, -b * c, a * c }; for (int i = 0; i < 9; i++) ed = Math.Max(ed, Math.Abs(M[i] - w[1 + i] / e[4]));
            }
        }
        Console.WriteLine($"{say} çakıl: uyuşmayan {hata}, en büyük yer farkı {en:0.###E+0} m, dönüş {ed:0.###E+0}"); return hata > 0 || en > 2e-4 || ed > 1e-3 || say < 100 ? 1 : 0;
    }
}
