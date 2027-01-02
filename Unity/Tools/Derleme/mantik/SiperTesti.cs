// Siper örücüsü (SiperOrucu.cs) web'in serit()/sert() çıktısıyla karşılaştırılır: is_canakkale.mjs siper koşusunun SC_OLCUM dosyası. a: ölçüm.json, Veri klasörü
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Harita;
static class SiperTesti
{
    static HaritaPaketi Oku(string y) => new HaritaPaketi(File.ReadAllBytes(y));
    static int Main(string[] a)
    {
        var J = SCJson.O(SCJson.Parse(File.ReadAllText(a[0]))); string v = a[1]; int bi = SCJson.I(J["bi"]), bj = SCJson.I(J["bj"]); var c = new HaritaCarpisma(Oku(v + "/harita_canakkale.bytes")); var p = new SiperPaketi(Oku($"{v}/harita_canakkale_b{bi:x}{bj:x}.bytes")); var o = new SiperOrucu(new SiperParcalari(Oku(v + "/harita_canakkale_parca.bytes")), c.Arazi);
        var yer = new Dictionary<int, float[]>(); for (int d = 0; d < p.DilimSayi; d++) { int j = d * SiperPaketi.Dn, tur = p.Dilim[j + 2]; var kr = tur == SiperPaketi.L2 ? p.Kare2 : p.Kare; int k = p.Dilim[j] * 4; for (int i = 0; i < p.Dilim[j + 4]; i++) yer[p.Dilim[j + 3] + i] = new[] { kr[k], kr[k + 1], kr[k + 2] }; }
        double fp = 0, fu = 0; int fn = 0, fc = 0, kose = 0, fark = 0, ky = 0; foreach (var x in SCJson.L(J["OL"]))
        {
            var l = SCJson.L(x); int no = SCJson.I(l[0]); double[] P = HaritaPaketi.Dizi(l[1]), N = HaritaPaketi.Dizi(l[2]), U = HaritaPaketi.Dizi(l[3]), C = HaritaPaketi.Dizi(l[4]); var m = yer[no]; o.Sifir(); o.Islem(p, no, m[0], m[1], m[2]); SiperOrucu.Katman w = null; foreach (var q in o.K) if (q.Nv > 0) w = q; if (w == null) { if (P.Length > 0) return Hata("boş işlem " + no); continue; } if (w.Nv * 3 != P.Length) return Hata("köşe sayısı " + no);
            for (int i = 0; i < w.Nv; i++) { kose++; double dp = Math.Max(Math.Abs(-w.P[i * 3] + m[0] - P[i * 3]), Math.Max(Math.Abs(w.P[i * 3 + 1] + m[1] - P[i * 3 + 1]), Math.Abs(w.P[i * 3 + 2] + m[2] - P[i * 3 + 2]))); if (dp > 2e-3) fark++; if (dp > fp) fp = dp; fu = Math.Max(fu, Math.Max(Math.Abs(w.U[i * 2] - U[i * 2]), Math.Abs(w.U[i * 2 + 1] - U[i * 2 + 1]))); fn = Math.Max(fn, Math.Max(Math.Abs(-(sbyte)w.B[i * 8] - (int)N[i * 4]), Math.Max(Math.Abs((sbyte)w.B[i * 8 + 1] - (int)N[i * 4 + 1]), Math.Abs((sbyte)w.B[i * 8 + 2] - (int)N[i * 4 + 2])))); for (int k = 0; k < 4; k++) fc = Math.Max(fc, Math.Abs(w.B[i * 8 + 4 + k] - (int)C[i * 4 + k])); }
        }
        // bütün dilimler örülür: süre ve dizin sınırı
        var sa = System.Diagnostics.Stopwatch.StartNew(); long tv = 0, ti = 0; for (int d = 0; d < p.DilimSayi; d++) { o.Sifir(); o.Yaz(p, d, p.Dilim[d * 23 + 2] == SiperPaketi.L2 ? p.Kare2 : p.Kare); for (int k = 0; k < 3; k++) { var w = o.K[k]; int j = d * 23 + 5 + k * 6; if (w.Nv != p.Dilim[j + 4] + p.Dilim[j + 1] || w.Ni != p.Dilim[j + 5] + p.Dilim[j + 3]) ky++; tv += w.Nv; ti += w.Ni; for (int i = 0; i < w.Ni; i++) if (w.I[i] < 0 || w.I[i] >= w.Nv) return Hata("dizin"); } }
        Console.WriteLine($"işlem {SCJson.L(J["OL"]).Count}, köşe {kose}: en büyük konum farkı {fp:0.######} m (2 mm üstü {fark}), uv {fu:0.######}, normal {fn}/127, renk {fc}/255; bölge {p.DilimSayi} dilim {tv} köşe {ti} dizin {sa.ElapsedMilliseconds} ms, sayı uyuşmayan {ky}"); return fp < .01 && fn <= 1 && fc <= 1 && ky == 0 ? 0 : 1;
    }
    static int Hata(string s) { Console.WriteLine("HATA " + s); return 1; }
}
