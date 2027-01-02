// Haritada gerçek yürüyüş: bütün merdivenler çıkılır ve inilir, fıçı ve alçak duvara yürünür, yokuş yukarı zıplanır, siperde ve binada gezilir; her karede kamera da kurulur.
// Sayılan: merdivenden düşme, ışınlanma, yarıda kalma; engelin içinden geçme; toprağa gömülme; kameranın duvarın, döşemenin, toprağın içinde ya da arkasında kalması. mantik_calistir.py MerdivenKameraTesti.cs <Veri> [harita]
// Eski sürümle karşılaştırma: SC_IS=eski DLL klasörü ve ESKI=1 (verideki 'yan' işaretini yok sayar: eski aktarımda yoktu). Yalnız eski ve yeni sürümde ortak işlevler çağrılır.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using SonCephe.Web.Harita; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun;
static class MerdivenKameraTesti
{
    sealed class Sus : IHareketOlay { public void Ses(string a, double s) { } public void Hasar(double n) { } public void Ayak(Nokta p, double h) { } }
    static HaritaCarpisma C; static HaritaCarpismaKoprusu H; static IKameraDunyasi K; static readonly HashSet<int> h = new HashSet<int>(); static readonly List<string> ornek = new List<string>();
    sealed class Kam { public string ad; public long kare, duvar, doseme, toprak, kesik, gomulu, sicrama; public double yakin; public void Yaz() { double y(long v) => 100.0 * v / Math.Max(1, kare); Console.WriteLine($"  kamera {ad}: {kare} kare | duvarın içinde %{y(duvar):F2} | döşemeye < 8 cm %{y(doseme):F2} | toprağın içinde %{y(toprak):F2} | baş görünmüyor %{y(kesik):F2} | bir karede > 60 cm %{y(sicrama):F2} | uzaklık ort. {yakin / Math.Max(1, kare):F2} m"); } }
    static double Ust(int i, double x, double z) { int j = i * 6, e = C.Eksen[i] & 3; var k = C.Kat; x = HM.Kis(x, k[j], k[j + 1]); z = HM.Kis(z, k[j + 2], k[j + 3]); return e == 0 ? k[j + 4] : k[j + 4] + (k[j + 5] - k[j + 4]) * (e == 1 ? (x - k[j]) / (k[j + 1] - k[j]) : (z - k[j + 2]) / (k[j + 3] - k[j + 2])); }
    static bool Kesik(Nokta a, Nokta b)
    {
        double x = b.x - a.x, y = b.y - a.y, z = b.z - a.z, l = Math.Sqrt(x * x + y * y + z * z); if (l < .05) return false; if (K.Isin(a, x / l, y / l, z / l, l) < l - .01) return true; // kutu ve arazi
        h.Clear(); C.KatlariAl(Math.Min(a.x, b.x), Math.Min(a.z, b.z), Math.Max(a.x, b.x), Math.Max(a.z, b.z), h); foreach (int i in h) { int j = i * 6; bool v = false; double o = 0; for (int s = 0; s <= 24; s++) { double t = s / 24.0, px = a.x + x * t, pz = a.z + z * t; if (px < C.Kat[j] || px > C.Kat[j + 1] || pz < C.Kat[j + 2] || pz > C.Kat[j + 3]) { v = false; continue; } double d = a.y + y * t - Ust(i, px, pz); if (v && d * o < 0) return true; o = d; v = true; } } return false;
    }
    sealed class Oyuncu
    {
        public readonly HareketGovde p = new HareketGovde(); public readonly OyuncuMantigi m; readonly KameraTakip T = new KameraTakip(); readonly KameraMotoru M = new KameraMotoru(K); readonly Nokta _o = new Nokta(); double t; bool ilk = true; public OyuncuGirdi g; public double oncex, oncey, oncez;
        public Oyuncu(double x, double y, double z, double yon, double bak) { m = new OyuncuMantigi(H, new Sus(), p); m.Sifirla(x, y, z, bak); p.yaw = bak; double a = yon - HM.PI - bak; g = new OyuncuGirdi { bos = true, cubukY = Math.Cos(a), cubukX = -Math.Sin(a) }; }
        public void Kare(Kam k, double dt = 1 / 60.0)
        {
            oncex = p.pos.x; oncey = p.pos.y; oncez = p.pos.z; m.Kare(dt, t += dt, g); var q = T.Kare(p, m.yuruyus, dt, 0, false, false, false, 0, false, 1, 0, 0, p.pos.y, 0); M.Kare(q, dt); var c = M.poz; k.kare++; k.yakin += Math.Sqrt((c.x - p.pos.x) * (c.x - p.pos.x) + (c.z - p.pos.z) * (c.z - p.pos.z));
            bool du = false; h.Clear(); C.KutulariAl(c.x, c.z, c.x, c.z, h); foreach (int i in h) { int j = i * 6; if (C.Ray[i] != 2 && c.y > C.B[j + 4] + .01 && c.y < C.B[j + 5] - .01 && c.x > C.B[j] + .01 && c.x < C.B[j + 1] - .01 && c.z > C.B[j + 2] + .01 && c.z < C.B[j + 3] - .01) du = true; } if (du) k.duvar++;
            bool ds = false; h.Clear(); C.KatlariAl(c.x, c.z, c.x, c.z, h); foreach (int i in h) if (Math.Abs(c.y - Ust(i, c.x, c.z)) < .08) ds = true; if (ds) k.doseme++; if (c.y < C.Zemin(c.x, c.z, c.y - .3) - .01) k.toprak++;
            var bas = new Nokta(q.x, q.y + 1.15, q.z); { double g = KameraMotoru.Goz - .48 * q.comel; bas.y = q.y + Math.Min(g, 1.15 + Math.Max(0, K.Isin(bas, 0, 1, 0, g - 1.15 + .3) - .2)); } /* kameranın döndüğü nokta */ if (m.yuruyus.tir == null && Kesik(bas, c)) k.kesik++; if (!ilk && Math.Abs(c.x - _o.x) + Math.Abs(c.y - _o.y) + Math.Abs(c.z - _o.z) > .6) k.sicrama++; _o.Al(c); ilk = false;
            if (m.yuruyus.tir == null && p.pos.y < H.Zemin(p.pos.x, p.pos.z, p.pos.y) - .05 && H.Derin(p.pos.x, p.pos.z) < 1) k.gomulu++;
        }
        public double Git => Math.Sqrt((p.pos.x - oncex) * (p.pos.x - oncex) + (p.pos.z - oncez) * (p.pos.z - oncez));
    }
    static int Main(string[] a)
    {
        string ad = a.Length > 1 ? a[1] : "canakkale"; var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[0], "harita_" + ad + ".bytes"))); C = new HaritaCarpisma(P); H = new HaritaCarpismaKoprusu(C, P); K = H; var mer = new List<int>(); for (int i = 0; i < C.Eksen.Length; i++) if ((C.Eksen[i] & 3) != 0 && Math.Abs(C.Kat[i * 6 + 5] - C.Kat[i * 6 + 4]) > .8) mer.Add(i); if (Environment.GetEnvironmentVariable("ESKI") != null) for (int i = 0; i < C.Eksen.Length; i++) if ((C.Eksen[i] & 8) != 0) C.Eksen[i] &= 3;
        var r = new Random(7); double R() => r.NextDouble(); int kotu = 0; var q = new Nokta(); string OR = Environment.GetEnvironmentVariable("ORNEK");
        foreach (bool inis in new[] { false, true })
        {
            var k = new Kam { ad = inis ? "merdiven iniş" : "merdiven çıkış" }; int n = 0, tam = 0, dus = 0, isin = 0, yari = 0; var ork = new List<string>();
            foreach (int i in mer) for (int v = 0; v < 6; v++)
            {
                int j = i * 6; var S = C.Kat; bool X = (C.Eksen[i] & 3) == 1, art = S[j + 5] > S[j + 4]; double y0 = Math.Min(S[j + 4], S[j + 5]), y1 = Math.Max(S[j + 4], S[j + 5]), yan = .3 + R() * .4, u0 = inis ? .96 : .03, u = art ? u0 : 1 - u0, x = X ? S[j] + (S[j + 1] - S[j]) * u : S[j] + (S[j + 1] - S[j]) * yan, z = X ? S[j + 2] + (S[j + 3] - S[j + 2]) * yan : S[j + 2] + (S[j + 3] - S[j + 2]) * u, y = Ust(i, x, z) + .02;
                q.x = x; q.y = y; q.z = z; H.Carp(q, .3, y, 1.6); if (Math.Abs(q.x - x) + Math.Abs(q.z - z) > .02 || H.Tavan(x, z, y) < y + 1.75) continue; n++; double yon = (X ? HM.PI / 2 : 0) + (art != inis ? 0 : HM.PI), sap = v < 3 ? 0 : (R() - .5) * .8; var o = new Oyuncu(x, y, z, yon + sap, yon + sap - HM.PI + (v % 2 == 0 ? 0 : (R() - .5) * 2.4)); if (v % 3 == 0) { o.g.cubukX *= .35; o.g.cubukY *= .35; } o.g.depar = v % 3 == 2;
                double en = y, al = y; int ha = 0; bool b = false, d = false, s = false; for (int c = 0; c < 420 && !b && !d; c++)
                {
                    o.Kare(k); var p = o.p.pos; if (o.Git > 9.3 / 60 + .1 || Math.Abs(p.y - o.oncey) > .5) { s = true; if (ork.Count < 40) ork.Add($"ışınlandı {o.oncex:F2},{o.oncey:F2},{o.oncez:F2} → {p.x:F2},{p.y:F2},{p.z:F2}"); } en = Math.Max(en, p.y); al = Math.Min(al, p.y); ha = o.m.yuruyus.S.yerde ? 0 : ha + 1;
                    double ek = art ? 1 : -1, t = ((X ? (p.x - S[j]) / (S[j + 1] - S[j]) : (p.z - S[j + 2]) / (S[j + 3] - S[j + 2])) - .5) * ek + .5; if (!inis) { if (p.y >= y1 - .25) b = true; else if (p.y < en - .8) d = true; } else { if (p.y <= y0 + .25 || t < .02 && p.y < y0 + .6) b = ha < 15; if (ha >= 15) d = true; }
                }
                if (s) isin++; if (b) tam++; else if (d) { dus++; if (ork.Count < 40) ork.Add($"düştü {(X ? "x" : "z")} {S[j]:F1}..{S[j + 1]:F1} {S[j + 2]:F1}..{S[j + 3]:F1} y {y0:F1}..{y1:F1} son {o.p.pos.x:F2},{o.p.pos.y:F2},{o.p.pos.z:F2} sap {sap:F2}"); } else { yari++; if (ork.Count < 40) ork.Add($"yarıda {(X ? "x" : "z")} {S[j]:F1}..{S[j + 1]:F1} {S[j + 2]:F1}..{S[j + 3]:F1} y {y0:F1}..{y1:F1} son {o.p.pos.x:F2},{o.p.pos.y:F2},{o.p.pos.z:F2} sap {sap:F2}"); }
            }
            Console.WriteLine($"{ad} {(inis ? "merdiven inişi" : "merdiven çıkışı")}: {n} koşu, tamam {tam}, düşen {dus}, yarıda kalan {yari}, ışınlanan {isin}"); k.Yaz(); if (OR != null) foreach (var s in ork.Take(int.Parse(OR))) Console.WriteLine("     " + s); kotu += isin;
        }
        {   // fıçı, sandık, alçak duvar: tırmanmadan yürüyen gövde içinden geçemez
            var k = new Kam { ad = "alçak engel" }; int n = 0, ic = 0, isin = 0; for (int i = 0; i < 40000 && n < 1500; i++)
            {
                int e = r.Next(C.Sayi), j = e * 6; double hh = C.B[j + 5] - C.B[j + 4]; if (C.Ray[e] != 0 || hh < .5 || hh > 1.5) continue; double w = R() * 6.283, mx = (C.B[j] + C.B[j + 1]) / 2, mz = (C.B[j + 2] + C.B[j + 3]) / 2, uz = 1 + Math.Sqrt(Math.Pow(C.B[j + 1] - C.B[j], 2) + Math.Pow(C.B[j + 3] - C.B[j + 2], 2)) / 2, x = mx - Math.Sin(w) * uz, z = mz - Math.Cos(w) * uz, y = H.Zemin(x, z, C.B[j + 4] + .2); if (C.B[j + 5] - y < .5 || C.B[j + 4] > y + 1 || H.Derin(x, z) > .5) continue; q.x = x; q.y = y; q.z = z; H.Carp(q, .3, y, 1.6); if (Math.Abs(q.x - x) + Math.Abs(q.z - z) > .02) continue; n++;
                var o = new Oyuncu(x, y, z, w, w - HM.PI + (R() - .5)); if (i % 3 == 0) o.g.depar = true; else if (i % 3 == 1) { o.g.cubukX *= .5; o.g.cubukY *= .5; } bool g = false, s = false; for (int c = 0; c < 110; c++) { o.Kare(k); var p = o.p.pos; if (o.m.yuruyus.S.yerde) { h.Clear(); C.KutulariAl(p.x, p.z, p.x, p.z, h); foreach (int b in h) if (C.Ray[b] == 0 && p.y < C.B[b * 6 + 5] - .32 && p.y + 1.5 > C.B[b * 6 + 4]) g = true; } if (o.Git > .3 || p.y - o.oncey > .5) s = true; } if (g) ic++; if (s) isin++;
            }
            Console.WriteLine($"{ad} alçak engele yürüyüş: {n} koşu, içinden geçen {ic}, ışınlanan {isin}"); k.Yaz(); kotu += isin;
        }
        if (C.Buyuk) {   // yokuş yukarı koşarken zıplama
            var k = new Kam { ad = "yokuş" }; int n = 0, top = 0; for (int i = 0; i < 90000 && n < 1000; i++) { double x = (R() - .5) * 1.8 * C.X, z = (R() - .5) * 1.8 * C.Z, y = C.Arazi.Al(x, z); if (y < 1) continue; double gx = C.Arazi.Al(x + .5, z) - C.Arazi.Al(x - .5, z), gz = C.Arazi.Al(x, z + .5) - C.Arazi.Al(x, z - .5), e = Math.Sqrt(gx * gx + gz * gz); if (e < .25 || e > 1.3) continue; y = H.Zemin(x, z, y); q.x = x; q.y = y; q.z = z; H.Carp(q, .3, y, 1.6); if (Math.Abs(q.x - x) + Math.Abs(q.z - z) > .02) continue; n++; double w = Math.Atan2(gx, gz) + (R() - .5); var o = new Oyuncu(x, y, z, w, w - HM.PI); long g0 = k.gomulu; for (int c = 0; c < 90; c++) { if (c == 20 || c == 65) o.m.Zipla(); o.Kare(k); } if (k.gomulu > g0) top++; }
            Console.WriteLine($"{ad} yokuş yukarı zıplama: {n} koşu, ayağı toprağa gömülen {top} (toplam {k.gomulu} kare)"); k.Yaz();
        }
        {   // siper, bina içi: bakış ve gidiş sürekli değişir
            var G = P.L("ganimet") ?? new List<object>(); foreach (bool sip in new[] { true, false }) { if (sip && (!C.Buyuk || C.Arazi.Siper == null)) continue; var k = new Kam { ad = sip ? "siper" : "ganimet yerleri (bina)" }; for (int n = 0; n < 250; n++) { double x = 0, y = 0, z = 0; bool ok = false; for (int d = 0; d < 400 && !ok; d++) { if (sip) { x = (R() - .5) * 1.8 * C.X; z = (R() - .5) * 1.8 * C.Z; double yz = C.Arazi.YerY(x, z, -99); if (d < 399 && yz > C.Arazi.Al(x, z) - 1) { d = Math.Min(d, 300); if (R() > .0005) { d--; continue; } } y = H.Zemin(x, z, yz); } else { var g = HaritaPaketi.Dizi(G[r.Next(G.Count)]); x = g[0]; z = g[2]; y = H.Zemin(x, z, g[1] + .1); } q.x = x; q.y = y; q.z = z; H.Carp(q, .3, y, 1.6); ok = Math.Abs(q.x - x) + Math.Abs(q.z - z) < .02 && H.Derin(x, z) < .5; } if (!ok) continue; var o = new Oyuncu(x, y, z, 0, R() * 6.28); o.g.cubukX = 0; o.g.cubukY = 1; double yt = 0, hd = o.p.yaw; for (int c = 0; c < 900; c++) { if (c / 60.0 > yt) { hd = R() * 6.28; yt += .4 + R() * 1.6; } o.p.yaw += HM.Sar(hd - o.p.yaw) * .12; o.p.pitch += ((n % 7 - 3) * .18 - o.p.pitch) * .05; if (r.Next(150) == 0) o.m.Zipla(); o.Kare(k); } } k.Yaz(); }
        }
        return kotu == 0 ? 0 : 1;
    }
}
