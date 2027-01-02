// SON CEPHE – uçak rotası, uçak kamerası, atlama, düşüş, takip ve harita kenarı: web ile kare kare karşılaştırma.
//   node ucus_web.mjs /tmp/ucus.json && python3 ../mantik_calistir.py UcusTesti.cs /tmp/ucus.json <Assets/SonCephe/Art/Web/Veri>
using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Map;
using SonCephe.Web.Hareket;
using SonCephe.Web.Surus;

static class UcusTesti
{
    static int s_Kotu; static double D(object o) => Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture); static Dictionary<string, object> O(object o) => SCJson.O(o); static object G(Dictionary<string, object> d, string k) => SCJson.Get(d, k); static double[] Dz(object o) { var l = SCJson.L(o); var r = new double[l.Count]; for (int i = 0; i < r.Length; i++) r[i] = D(l[i]); return r; }
    static void Sonuc(string ad, int n, double f, double s, string yer = "") { bool iyi = f <= s && n > 0; if (!iyi) s_Kotu++; Console.WriteLine((iyi ? "geçti " : "KALDI ") + ad + ": " + n + " ölçü, en büyük fark " + f.ToString("0.0e+0") + (iyi ? "" : " · " + yer)); }
    static Func<double> Rast(uint t) { uint s = t; return () => { unchecked { s += 0x6D2B79F5u; uint x = (s ^ s >> 15) * (1u | s); x = x + (x ^ x >> 7) * (61u | x) ^ x; return (x ^ x >> 14) / 4294967296.0; } }; }

    sealed class Sessiz : IHareketOlay { public void Ses(string ad, double s) { } public void Hasar(double n) { } public void Ayak(Nokta p, double h) { } }
    sealed class Kural : IUcusKurali
    {
        public bool var; public UcusHedefi h; public double E; readonly Nokta q = new Nokta();
        public bool Takip(double dt, out UcusHedefi o) { o = h; return var; } public void TakipBirak() { }
        public void Sinir(OyuncuMantigi m, double alt, double dt) { var P = m.p.pos; double d = Math.Max(Math.Abs(P.x), Math.Abs(P.z)) - E; if (d + 8 <= 0) return; double x = HM.Kis(P.x, -E, E), z = HM.Kis(P.z, -E, E); if (x == P.x && z == P.z) { x -= m.avX * .5; z -= m.avZ * .5; } UcusHesap.SinirCek(P, m.avX, m.avZ, m.dusus, d, x, z, alt, dt); }
    }

    static int Main(string[] a)
    {
        var w = O(SCJson.Parse(File.ReadAllText(a[0]))); double eb = 0; int n = 0; string yer = "";
        void Fark(double u, double b, string ad) { double f = Math.Abs(u - b); n++; if (f > eb) { eb = f; yer = ad + " web " + b + " Unity " + u; } }
        foreach (var o in SCJson.L(G(w, "rota"))) { var k = Dz(o); int i = (int)k[0]; var r = UcusHesap.Rota(i % 3 != 0 ? 2048 : 1024, i % 2 != 0 ? 2048 : 1024, Rast((uint)i)); for (int j = 0; j < 4; j++) Fark(r[j], k[j + 1], "rota " + i); }
        Sonuc("uçuş çizgisi", n, eb, 1e-6, yer);
        var sb = Dz(G(w, "sabit")); BeklemeVeri.Kur(File.ReadAllText(Path.Combine(a[1], "bekleme.json"))); n = 0; eb = 0; Fark(BeklemeVeri.Sure, sb[0], "süre"); Fark(BeklemeVeri.X, sb[1], "x"); Fark(BeklemeVeri.Z, sb[2], "z"); Fark(UcusHesap.DesenSayisi, D(G(w, "desen")), "desen"); Fark(UcusHesap.Bekle, sb[0], "sabit"); if (D(G(w, "askeri")) >= 0) Fark(UcusHesap.Askeri, D(G(w, "askeri")), "askerî boya"); Fark(UcusHesap.Desen("canakkale", 2, 7), UcusHesap.Askeri, "Çanakkale uçağı"); Fark(UcusHesap.Desen("ada", 2, 7), 2, "ada uçağı"); Fark(UcusHesap.Desen("ada", 5, 7), 2, "ada uçağı askerî olmaz"); Fark(BeklemeVeri.UcakHizi("canakkale"), 92, "Çanakkale uçak hızı"); Sonuc("bekleme alanı sayıları (" + BeklemeVeri.Kutular.Count + " kutu, ada " + BeklemeVeri.UcakHizi("ada") + " m/sn)", n, eb, 0, yer);
        foreach (var o in SCJson.L(G(w, "ucus")))
        {
            var d = O(o); n = 0; eb = 0; var U = new UcusHesap(Dz(G(d, "r")), D(G(d, "hiz")), D(G(d, "irt"))); double L = D(G(d, "L")); var P = new Nokta(); var y = new Nokta(); var h = new Nokta(); Fark(U.bakis0, D(G(d, "yaw0")), "ilk bakış");
            foreach (var ko in SCJson.L(G(d, "K"))) { var k = Dz(ko); U.Konum(k[0], P); UcusHesap.Salinim(k[0], out double sx, out double sz); U.Kamera(k[0], P, k[1], k[2], L, y, h); double ex = h.x - y.x, ey = h.y - y.y, ez = h.z - y.z, l = Math.Sqrt(ex * ex + ey * ey + ez * ez); var c = new[] { P.x, P.y, P.z, sx, sz, y.x, y.y, y.z, ex / l, ey / l, ez / l }; for (int i = 0; i < c.Length; i++) Fark(c[i], k[3 + i], "t " + k[0] + " alan " + i); }
            foreach (var ko in SCJson.L(G(d, "A"))) { var k = Dz(ko); U.Konum(Math.Min(k[1], U.oto), P); double hz = UcusHesap.OlaganHiz * .35; var c = new[] { P.x, P.y - 3, P.z, U.AtlamaBakisi(U.bakis0 + k[0]), U.yonX * hz, U.yonZ * hz }; for (int i = 0; i < c.Length; i++) Fark(c[i], k[2 + i], "atlama " + k[1] + " alan " + i); }
            Sonuc("uçak " + U.hiz + " m/sn, " + U.irtifa + " m", n, eb, 1e-6, yer);
        }
        int no = 0; foreach (var o in SCJson.L(G(w, "dusus")))
        {
            var d = O(o); n = 0; eb = 0; var b = Dz(G(d, "bas")); var K = new KutuDunyasi(); var m = new OyuncuMantigi(K, new Sessiz(), new HareketGovde()); var kr = new Kural { E = D(G(d, "E")) }; m.ucusKurali = kr; m.Sifirla(b[0], b[1], b[2], b[5]); m.p.yasiyor = true; m.HavayaBirak(b[3], -6, b[4]); double T = 0; int kare = 0;
            foreach (var ko in SCJson.L(G(d, "K")))
            {
                var c = SCJson.L(ko); var g = Dz(c[0]); var s = Dz(c[1]); T += g[0]; m.p.yaw = g[3]; m.p.pitch = g[4]; kr.var = g.Length > 5; if (kr.var) kr.h = new UcusHedefi { vx = g[5], vz = g[6], dy = g[7], yaw = g[8], parasut = g[9] > 0 };
                m.Kare(g[0], T, new OyuncuGirdi { cubukX = g[1], cubukY = g[2] }); bool indi = m.hal != HareketHali.Hava; var u = new[] { m.p.pos.x, m.p.pos.y, m.p.pos.z, m.avX, m.avZ, m.dusus, m.parasut ? 1 : 0 }; for (int i = 0; i < (indi ? 3 : 7); i++) Fark(u[i], s[i], "kare " + kare + " alan " + i); kare++; if (indi) break;
            }
            Sonuc("düşüş " + ++no + (G(d, "tk") is bool q && q ? " (takip)" : "") + " " + T.ToString("0.0") + " sn", n, eb, 1e-6, yer);
        }
        Console.WriteLine(s_Kotu == 0 ? "HEPSİ GEÇTİ" : s_Kotu + " KALDI"); return s_Kotu == 0 ? 0 : 1;
    }
}
