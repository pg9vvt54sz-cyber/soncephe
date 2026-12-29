// Karayel Adası'nın çimeni: CimenUretici.Uret, web'in buyuk.js cimKare sayılarıyla karşılaştırılır (is_ada.mjs hepsi koşusunun olcum_adaot.json dosyası). a: ölçüm, Veri klasörü
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Harita;
static class CimenTesti
{
    static int Main(string[] a)
    {
        var p = new HaritaPaketi(File.ReadAllBytes(a[1] + "/harita_ada_bitki.bytes")); var cm = p.U1("cm"); int bas = (int)p.S("cb"), n = (int)p.S("cn"); var o = new List<double>(); int kare = 0, ot = 0, hata = 0; double en = 0;
        foreach (var x in SCJson.L(SCJson.Parse(File.ReadAllText(a[0])))) { var l = SCJson.L(x); var L = SCJson.L(l[2]); o.Clear(); CimenUretici.Uret(SCJson.I(l[0]), SCJson.I(l[1]), bas, n, cm, o); kare++; if (o.Count != L.Count * 5) { hata++; continue; } for (int k = 0; k < L.Count; k++) { var q = HaritaPaketi.Dizi(L[k]); ot++; for (int c = 0; c < 5; c++) en = Math.Max(en, Math.Abs(q[c] - o[k * 5 + c])); } }
        Console.WriteLine($"{kare} kare, {ot} çimen: sayısı uyuşmayan {hata}, en büyük fark {en:0.###E+0}"); return hata > 0 || en > 1e-9 || ot < 100 ? 1 : 0;
    }
}
