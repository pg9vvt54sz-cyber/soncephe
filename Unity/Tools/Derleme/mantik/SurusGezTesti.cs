// Gezgin araçlar: her kara aracı oyundaki sürüş motoruyla haritalarda sürülür (gaz, direksiyon, turbo, fren, çarpınca geri). Yakalanan: kalıcı takılma, ışınlanma, sıçrama, yerin altı, duvarın içinde kalma, uzun süre havada kalma, NaN.
// mantik_calistir.py SurusGezTesti.cs <Art/Web/Veri> <harita> <sürüş sayısı> <saniye> [tohum]
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Threading; using System.Threading.Tasks; using SonCephe.Web.Arac; using SonCephe.Web.Harita; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun; using SonCephe.Web.Surus;
static class SurusGezTesti
{
    sealed class Olay : ISurusOlay { public int carpma; public double hasar; public void Ses(string a, double x, double y, double z, double s, double p, double m) { } public void Sars(double s, double t) { } public void Yazi(string y, double s) { } public void CarpmaHasari(AracDurum v, int m) { carpma++; hasar += m; } public void Turbo(AracDurum v, bool a) { } public void YakitBitti(AracDurum v) { } public void Ez(AracDurum v, double s, double c) { } }
    static readonly int TEK = int.Parse(Environment.GetEnvironmentVariable("TEK") ?? "-1"); static readonly SortedDictionary<string, List<string>> S = new SortedDictionary<string, List<string>>();
    static void Yaz(string t, string s) { lock (S) { if (!S.TryGetValue(t, out var l)) S[t] = l = new List<string>(); l.Add(s); } }
    static string Kutular(HaritaCarpisma C, int asil, double x, double z, double r, double y)
    {
        var h = new HashSet<int>(); C.KutulariAl(x - r, z - r, x + r, z + r, h); var b = new System.Text.StringBuilder(); foreach (int i in h) { int j = i * 6; if (C.B[j + 5] < y + .3 || C.B[j + 4] > y + 2 || C.B[j] > x + r || C.B[j + 1] < x - r || C.B[j + 2] > z + r || C.B[j + 3] < z - r) continue; b.Append($" [{(i < asil ? "" : "EK ")}x{C.B[j] - x:F1}..{C.B[j + 1] - x:F1} z{C.B[j + 2] - z:F1}..{C.B[j + 3] - z:F1} y{C.B[j + 4] - y:F1}..{C.B[j + 5] - y:F1} ray{C.Ray[i]} {C.MalzemeAdlari[C.Mat[i]]}]"); } return b.ToString();
    }
    // sunucunun araç hızı sınırı (mac.js ARAC_T hv, arac56.js, hava51.js); durumAl ve denetim.js dikey ile aynı hesap, saniyede 20 konum
    static double Hv(string ad) => ad == "Uaz" ? 38 : ad == "Motosiklet" ? 44 : ad == "ZirhliArac" ? 32 : ad == "AskeriKamyon" ? 26 : ad.StartsWith("SiperTanki") ? 17 : 39;
    static int Main(string[] a)
    {
        SurusHizi.Web = Environment.GetEnvironmentVariable("ESKI") == "1"; // web hızlarıyla karşılaştırma
        AracVeri.Kur(File.ReadAllText(Path.Combine(a[0], "araclar.json"))); SurusVeri.Kur(File.ReadAllText(Path.Combine(a[0], "surus.json"))); string ad = a[1]; int N = int.Parse(a[2]), toh = a.Length > 4 ? int.Parse(a[4]) : 1; double sn = double.Parse(a[3]);
        var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[0], "harita_" + ad + ".bytes"))); int asil = P.U1("mat").Length; var bas = P.L("arac").Select(o => (List<object>)o).Select(l => (ad: (string)l[0], x: Convert.ToDouble(l[1]), z: Convert.ToDouble(l[2]), yaw: Convert.ToDouble(l[3]))).ToArray();
        var turler = new[] { "Toros", "Taksi", "Uaz", "Motosiklet", "ZirhliArac", "SiperTankiMG", "SporAraba", "AskeriKamyon" }; int no = -1; double yol = 0, suda = 0; int inis = 0; int carp = 0; var enHiz = new Dictionary<string, double>();
        var T = Enumerable.Range(0, 4).Select(t => Task.Run(() =>
        {
            var C = new HaritaCarpisma(P); var H = new HaritaCarpismaKoprusu(C, P); var D = new SurusDunyasi(H, H, new List<AracDurum>()) { SinirX = C.X, SinirZ = C.Z }; if (C.Buyuk) { var A = C.Arazi; D.disari = (x, z) => A.Sinir(x, z); D.icte = p => { double x = p.x, z = p.z; if (!A.SinirIcine(ref x, ref z)) return false; p.x = x; p.z = z; return true; }; var tt = typeof(SurusBaglari).GetNestedType("Taslar", BindingFlags.NonPublic); var to = Activator.CreateInstance(tt, A); D.taslar = (Action<double, double, double, List<SurusTasi>>)Delegate.CreateDelegate(typeof(Action<double, double, double, List<SurusTasi>>), to, tt.GetMethod("Al")); }
            for (int n; (n = TEK >= 0 ? Interlocked.Increment(ref no) == 0 ? TEK : N : Interlocked.Increment(ref no)) < N;)
            {
                var r = new Random(toh * 100000 + n); var b = bas[n % bas.Length]; var o = new Olay(); var K = new KaraSurus(D, o); var v = new AracDurum(); string tur = n < bas.Length ? b.ad : turler[r.Next(turler.Length)]; if (tur == "HiperAraba") tur = "Toros"; /* sunucu da böyle yapar */ if (!SurusKara(tur)) tur = "ZirhliArac"; v.Kur(tur, null); double y0 = C.Buyuk ? C.Yer(b.x, b.z) : 0; v.Sifirla(b.x, H.Zemin(b.x, b.z, y0 + .3), b.z, b.yaw); v.yakit = 100;
                double dt = 1 / 60.0, t = 0, hed = r.NextDouble() * 6.28, hedT = 0, geriT = 0, durT = 0, don = 1, bx = v.pos.x, bz = v.pos.z, bt = 0, sx = v.pos.x, sy = v.pos.y, sz = v.pos.z, sHv = Hv(tur), sHak = sHv * 2, yHak = 24; int sik = 0; bool rap = false; string iz = "";
                for (int c = 0; c < sn * 60; c++)
                {
                    t += dt; K.simdi = t * 1000; v.yakit = 100; if (t > hedT) { hed = r.NextDouble() * 6.28; hedT = t + 3 + r.NextDouble() * 9; K.TurboTut(v, r.Next(4) == 0); }
                    double f = HM.Sar(hed - v.yaw); var g = new SurusGirdi(HM.Kis(-f * 1.6, -1, 1), 1, r.Next(400) == 0); if (geriT > 0) { geriT -= dt; g = new SurusGirdi(don, -1); } else if (Math.Abs(v.speed) < .6) { durT += dt; if (durT > .8) { durT = 0; geriT = .8 + r.NextDouble() * 1.6; don = r.Next(2) * 2 - 1; } } else durT = 0;
                    double ox = v.pos.x, oy = v.pos.y, oz = v.pos.z, hv = HM.Boy(v.vx, v.vz), oyaw = v.yaw; K.Sur(v, dt, g, true); double dx = v.pos.x - ox, dz = v.pos.z - oz, dh = HM.Boy(dx, dz), dy = v.pos.y - oy; string nr = $"{v.ad} {ox:F1},{oy:F1},{oz:F1} n{n} t{t:F1} hız {v.speed:F1}";
                    if (double.IsNaN(v.pos.x + v.pos.y + v.pos.z + v.yaw)) { Yaz("NaN", nr); break; }
                    if (c % 3 == 2) { double sd = HM.Boy(v.pos.x - sx, v.pos.z - sz), yk = v.pos.y - sy; sHak = Math.Min(sHv * 2, sHak + sHv * .05); yHak = Math.Min(24, yHak + 24 * .05); if (sd > sHak + 1.5 || yk > 4.2 || yk > yHak + .3) Yaz("sunucu geri çeker", $"{nr} {sd:F2} m, hak {sHak:F1}, yukarı {yk:F2}"); else { sHak -= sd; if (yk > 0) yHak -= yk; } sx = v.pos.x; sy = v.pos.y; sz = v.pos.z; }
                    if (dh > hv * dt + .62) Yaz("ışınlanma", $"{nr} {dh:F2} m |" + Kutular(C, asil, ox, oz, 3, oy)); if (dy > .3 + 1.3 * dh) Yaz("yukarı sıçrama", $"{nr} {dy:F2} m |" + Kutular(C, asil, v.pos.x, v.pos.z, 2, v.pos.y)); if (Math.Abs(HM.Sar(v.yaw - oyaw)) > .2) Yaz("savrulma", $"{nr} {HM.Sar(v.yaw - oyaw):F2} rad");
                    if (C.Buyuk) { double yer = C.Arazi.YerY(v.pos.x, v.pos.z, v.pos.y + .5); if (v.pos.y < yer - .9) { Yaz("yerin altı", $"{nr} zemin {yer:F1}"); break; } if (Math.Min(-v.pos.y, H.Derin(v.pos.x, v.pos.z)) > 1.5) { lock (S) suda += dt; if (!rap) { rap = true; Yaz("suyun altında sürüş", nr + $" derin {H.Derin(v.pos.x, v.pos.z):F1}"); } break; } } if (v.havaT > 4) { Yaz("uzun süre havada", nr); v.havaT = 0; }
                    if (c % 90 == 0 && HM.Boy(v.vx, v.vz) < 4)
                    {   // inilen yer: duvarın içinde ya da öte yanında olmasın
                        var q = new Nokta(); Binis.InisYeri(D, v, r.Next(Math.Max(1, v.bil.koltuk.Length)), q); double L = HM.Boy(q.x - v.pos.x, q.z - v.pos.z), ix = q.x, iz2 = q.z, yy = q.y; inis++; H.Carp(q, .3, q.y, 1.6); if (HM.Boy(q.x - ix, q.z - iz2) > .12) Yaz("inince duvarın içinde", $"{nr} → {ix:F1},{yy:F1},{iz2:F1}"); else if (D.Isin(v.pos.x, v.pos.y + 1.2, v.pos.z, (ix - v.pos.x) / L, 0, (iz2 - v.pos.z) / L, L) < L - .1) Yaz("inince duvarın öte yanında", $"{nr} → {ix:F1},{yy:F1},{iz2:F1}"); if (v.havaT < .1 && Math.Abs(yy - v.pos.y) > 2.5) /* havada düşen araçtan inen doğrudan yere iner */ Yaz("inince düşüyor", $"{nr} → {ix:F1},{yy:F1},{iz2:F1}");
                    }
                    lock (o) yol += dh; lock (enHiz) { enHiz.TryGetValue(v.ad, out double eh); if (v.speed > eh) enHiz[v.ad] = v.speed; }
                    if (t - bt > 5) { double u = HM.Boy(v.pos.x - bx, v.pos.z - bz); if (u < 2) { if (++sik == 5) Yaz("takıldı (25 sn)", $"{v.ad} {v.pos.x:F1},{v.pos.y:F1},{v.pos.z:F1} n{n} başlangıç {HM.Boy(v.pos.x - b.x, v.pos.z - b.z):F0} m yaw {v.yaw:F2} |" + Kutular(C, asil, v.pos.x, v.pos.z, v.olcu.len / 2, v.pos.y)); } else { if (sik >= 5) Yaz("  sonradan kurtulan", nr); sik = 0; } bx = v.pos.x; bz = v.pos.z; bt = t; if (sik > 9) break; }
                }
                lock (S) carp += o.carpma;
            }
        })).ToArray(); Task.WaitAll(T);
        Console.WriteLine($"{ad}: {N} sürüş × {sn} sn, {yol / 1000:F0} km, {carp} çarpma, {inis} iniş, en yüksek hız " + string.Join(" ", enHiz.Select(e => $"{e.Key} {e.Value * 3.6:F0}"))); int kotu = 0; foreach (var s in S) { if (!s.Key.StartsWith(" ")) kotu += s.Value.Count; Console.WriteLine($"  {s.Key}: {s.Value.Count}"); foreach (var l in s.Value.Where((q, i) => i % Math.Max(1, s.Value.Count / 12) == 0).Take(14)) Console.WriteLine("      " + l); } return kotu == 0 ? 0 : 1;
    }
    static bool SurusKara(string a) { var v = new AracDurum(); v.Kur(a, null); return !v.Hava; }
}
