// Gezgin: her haritada yüzlerce deneme oyuncusu oyundaki hareket motoruyla dolaşır (koşar, zıplar, tırmanır, yatar, kapıdan girer). Yakalanan: sıkışma, yerin altına düşme, ışınlanma, titreme, duvarın içinde kalma, NaN.
// mantik_calistir.py GezginTesti.cs <Art/Web/Veri> <harita> <oyuncu> <saniye> [tohum]
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading; using System.Threading.Tasks; using SonCephe.Web.Harita; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun;
static class GezginTesti
{
    sealed class Olay : IHareketOlay { public double hasar; public void Ses(string a, double s) { } public void Hasar(double n) { hasar += n; } public void Ayak(Nokta p, double h) { } }
    static readonly int IZ = int.Parse(Environment.GetEnvironmentVariable("IZ") ?? "4"); static readonly int TEK = int.Parse(Environment.GetEnvironmentVariable("TEK") ?? "-1"); static readonly object K = new object(); static readonly BinaryWriter IZYAZ = Environment.GetEnvironmentVariable("IZYAZ") is string iy && iy != "" ? new BinaryWriter(File.Create(iy)) : null; /* yürüyüş izleri 20 Hz: yer_denetimi.cjs bunları sunucunun kuralından geçirir */ static readonly SortedDictionary<string, List<string>> S = new SortedDictionary<string, List<string>>();
    static void Yaz(string tur, double x, double y, double z, string ek) { lock (K) { if (!S.TryGetValue(tur, out var l)) S[tur] = l = new List<string>(); l.Add($"{x:F1},{y:F1},{z:F1} {ek}"); } }
    static string Kutular(HaritaCarpisma C, double x, double z, double r, double y)
    {
        var h = new HashSet<int>(); C.KutulariAl(x - r, z - r, x + r, z + r, h); var b = new System.Text.StringBuilder(); foreach (int i in h) { int j = i * 6; if (C.B[j + 5] < y - .5 || C.B[j + 4] > y + 2) continue; b.Append($" [x{C.B[j]:F2}..{C.B[j + 1]:F2} z{C.B[j + 2]:F2}..{C.B[j + 3]:F2} {C.B[j + 4] - y:F2}..{C.B[j + 5] - y:F2} ray{C.Ray[i]} {C.MalzemeAdlari[C.Mat[i]]}]"); }
        var e = new List<HaritaCarpisma.EkKutu>(); C.EkleriAl(x - r, z - r, x + r, z + r, e); foreach (var k in e) if (k.Acik && k.X1 > x - r && k.X0 < x + r && k.Z1 > z - r && k.Z0 < z + r) b.Append(" [kapı]"); h.Clear(); C.KatlariAl(x, z, x, z, h); foreach (int i in h) b.Append($" (kat {C.Kat[i * 6 + 4] - y:F2}..{C.Kat[i * 6 + 5] - y:F2} e{C.Eksen[i]})"); return b.ToString();
    }
    static int Main(string[] a)
    {
        string ad = a[1]; int N = int.Parse(a[2]); double sn = double.Parse(a[3]); int toh = a.Length > 4 ? int.Parse(a[4]) : 1; var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[0], "harita_" + ad + ".bytes"))); long kare = 0; double yol = 0; int kapiAcilan = 0, tirSay = 0;
        var G = P.Var("ganimet") || P.L("ganimet") != null ? P.L("ganimet") : new List<object>(); int no = -1;
        var T = Enumerable.Range(0, 4).Select(t => Task.Run(() =>
        {
            var C = new HaritaCarpisma(P); var H = new HaritaCarpismaKoprusu(C, P); var KP = KapiVeri.Oku(P.L("kapi")); var kk = new HaritaCarpisma.EkKutu[KP.Length][]; var kd = new int[KP.Length]; var iz = new Dictionary<(int, int), List<int>>(); var mer = new List<Merdiven>(); HaritaCarpismaKoprusu.Merdivenler(C, P, mer);
            void KY(int i, int d) { kd[i] = d; for (int j = 0; j < kk[i].Length; j++) { var b = kk[i][j]; b.Acik = KP[i].Kutu(d, j, out var x0, out var x1, out var z0, out var z1, out var y0, out var y1); if (b.Acik) { b.X0 = x0; b.X1 = x1; b.Z0 = z0; b.Z1 = z1; b.Y0 = y0; b.H = y1; } } }
            for (int i = 0; i < KP.Length; i++) { var v = KP[i]; kk[i] = new HaritaCarpisma.EkKutu[v.KanatSayisi]; if (v.Ilk != 3) { for (int j = 0; j < kk[i].Length; j++) { double r = v.W + .2; C.EkleKutu(kk[i][j] = new HaritaCarpisma.EkKutu { X0 = v.X - r, X1 = v.X + r, Z0 = v.Z - r, Z1 = v.Z + r, Y0 = v.Yb, H = v.Y + v.H, Sahip = v }); } KY(i, v.Ilk); var h = ((int)Math.Floor(v.X / 16), (int)Math.Floor(v.Z / 16)); if (!iz.TryGetValue(h, out var q)) iz[h] = q = new List<int>(); q.Add(i); } }
            for (int n; (n = TEK >= 0 ? Interlocked.Increment(ref no) == 0 ? TEK : N : Interlocked.Increment(ref no)) < N;)
            {
                var r = new Random(toh * 100000 + n); double x = 0, y = 0, z = 0; bool ok = false; var q = new Nokta(); var o = new Olay(); var p = new HareketGovde(); var m = new OyuncuMantigi(H, o, p); m.merdiven.liste.AddRange(mer);
                for (int d = 0; d < 200 && !ok; d++)
                {   // başlangıç: yarısı ganimet yerinde (ev içi), yarısı rastgele açık yer
                    if (G.Count > 0 && n % 2 == 0) { var g = HaritaPaketi.Dizi(G[r.Next(G.Count)]); x = g[0]; y = g[1] + .1; z = g[2]; y = H.Zemin(x, z, y); } else { x = (r.NextDouble() - .5) * 2 * (C.X - 6); z = (r.NextDouble() - .5) * 2 * (C.Z - 6); y = C.Buyuk ? C.Yer(x, z) : 0; y = H.Zemin(x, z, y); if (H.Derin(x, z) > 1) continue; }
                    q.x = x; q.y = y; q.z = z; H.Carp(q, .3, y, 1.6); bool alt = Math.Abs(q.x - x) + Math.Abs(q.z - z) < .01; H.Alti(q, 1.78, null); ok = alt && Math.Abs(q.x - x) + Math.Abs(q.z - z) < .01 && H.Tavan(x, z, y) > y + 1.7;
                }
                if (!ok) continue; m.Sifirla(x, y, z, r.NextDouble() * 6.28); var gr = new OyuncuGirdi { cubukY = 1, bos = n % 3 == 0, silahli = n % 3 != 0, depar = n % 4 != 0 }; double t = 0, ax = x, az = z, at = 0, dt = 1 / 60.0, yonT = 0; int tit = 0, sik = 0; double sx = x, sy = y, sz = z; bool rap = false; int tirOnce = 0; var iz20 = new List<float>(); var iz5 = new Queue<string>();
                for (int c = 0; c < sn * 60; c++)
                {
                    t += dt; if ((c & 7) == 0) for (int bi = -1; bi < 2; bi++) for (int bj = -1; bj < 2; bj++) if (iz.TryGetValue(((int)Math.Floor(p.pos.x / 16) + bi, (int)Math.Floor(p.pos.z / 16) + bj), out var L)) foreach (int i in L) if (kd[i] == 0 && Math.Abs(KP[i].X - p.pos.x) < 1.55 && Math.Abs(KP[i].Z - p.pos.z) < 1.55 && Math.Abs(KP[i].Yb - p.pos.y) < 1.5) { KY(i, KP[i].AcYonu(p.pos.x, p.pos.z)); Interlocked.Increment(ref kapiAcilan); }
                    if (t > yonT) { p.yaw = r.NextDouble() * 6.28; yonT = t + .6 + r.NextDouble() * 4; int w = r.Next(12); if (w == 0) m.DurusYap(1); else if (w == 1) m.DurusYap(2); else if (w < 8) m.DurusYap(0); gr.nisan = r.Next(8) == 0; }
                    if (r.Next(70) == 0) m.Zipla(); int d0 = p.durus; double ox = p.pos.x, oy = p.pos.y, oz = p.pos.z; bool tirV = m.yuruyus.tir != null, mrd = m.hal == HareketHali.Merdiven; m.Kare(dt, t, gr); Interlocked.Increment(ref kare); if (m.yuruyus.tir != null && !tirV) Interlocked.Increment(ref tirSay); tirOnce = m.yuruyus.tir != null || tirV || mrd || m.hal == HareketHali.Merdiven ? 6 : Math.Max(0, tirOnce - 1);
                    double dx = p.pos.x - ox, dy = p.pos.y - oy, dz = p.pos.z - oz, dh = Math.Sqrt(dx * dx + dz * dz);
                    iz5.Enqueue($"({ox:F2},{oy:F2},{oz:F2} d{d0}{(m.yuruyus.S.yerde ? "" : "h")}{(tirV ? "t" : "")} b{m.yuruyus.S.bak:F2} y{m.yuruyus.durus.Yerdelik:F2})"); if (iz5.Count > IZ) iz5.Dequeue();
                    if (double.IsNaN(p.pos.x + p.pos.y + p.pos.z)) { Yaz("NaN", ox, oy, oz, ""); break; }
                    if (dh > .55 && tirOnce == 0) Yaz("ışınlanma", ox, oy, oz, $"{dh:F2} m → {p.pos.x:F1},{p.pos.y:F1},{p.pos.z:F1} n{n} duruş {d0}→{p.durus} hız {m.yuruyus.S.hiz:F1} t{c} | " + Kutular(C, ox, oz, .3, oy) + " << " + string.Join(" ", iz5));
                    if (dy > .5 && tirOnce == 0) Yaz("yukarı sıçrama", ox, oy, oz, $"{dy:F2} m n{n} t{c} duruş {p.durus} | " + Kutular(C, p.pos.x, p.pos.z, .3, p.pos.y) + " << " + string.Join(" ", iz5));
                    if (IZYAZ != null && c % 3 == 0) iz20.AddRange(new[] { (float)p.pos.x, (float)p.pos.y, (float)p.pos.z }); double yer = C.Buyuk ? C.Arazi.YerY(p.pos.x, p.pos.z, p.pos.y + (C.Arazi.Siper != null ? 0 : .5)) : 0; if (tirOnce == 0 && p.pos.y < yer - .6 && H.Derin(p.pos.x, p.pos.z) < 1) { Yaz("yerin altı", ox, oy, oz, $"n{n} t{c} zemin {yer:F1} y {p.pos.y:F2} arazi {(C.Buyuk ? C.Arazi.Al(p.pos.x, p.pos.z) : 0):F2} " + Kutular(C, p.pos.x, p.pos.z, .3, p.pos.y) + " << " + string.Join(" ", iz5)); break; }
                    if (t - at > 3) { double u = Math.Sqrt((p.pos.x - ax) * (p.pos.x - ax) + (p.pos.z - az) * (p.pos.z - az)); if (u < .9) { if (++sik >= 6 && !rap) { rap = true; Yaz("sıkışma (18+ sn)", p.pos.x, p.pos.y, p.pos.z, $"duruş {p.durus} n{n} hal {m.hal} tavan {H.Tavan(p.pos.x, p.pos.z, p.pos.y) - p.pos.y:F1} |" + Kutular(C, p.pos.x, p.pos.z, .5, p.pos.y)); } } else { if (rap) Yaz("  sonradan kurtulan", p.pos.x, p.pos.y, p.pos.z, ""); sik = 0; rap = false; } ax = p.pos.x; az = p.pos.z; at = t; if (sik >= 14) break; }
                    if (c % 900 == 899)
                    {   // durur: titriyor mu, duvarın içinde mi
                        var bg = gr; bg.cubukY = 0; bg.depar = bg.nisan = false; double top = 0; for (int e = 0; e < 150; e++) { double hx = p.pos.x, hy = p.pos.y, hz = p.pos.z; m.Kare(dt, t += dt, bg); if (IZYAZ != null && e % 3 == 0) iz20.AddRange(new[] { (float)p.pos.x, (float)p.pos.y, (float)p.pos.z }); if (e > 130) top += Math.Abs(p.pos.x - hx) + Math.Abs(p.pos.y - hy) + Math.Abs(p.pos.z - hz); }
                        if (top > .05 && m.hal == HareketHali.Yer && m.yuruyus.S.yerde && !p.suda && m.yuruyus.tir == null) Yaz("dururken titreme", p.pos.x, p.pos.y, p.pos.z, $"{top:F2} m/20 kare duruş {p.durus} | " + Kutular(C, p.pos.x, p.pos.z, .4, p.pos.y));
                        q.Al(p.pos); if (p.durus == 0 && m.hal == HareketHali.Yer && m.yuruyus.S.yerde && !p.suda) { H.Carp(q, .28, p.pos.y, 1.6); if (Math.Abs(q.x - p.pos.x) + Math.Abs(q.z - p.pos.z) > .1) Yaz("duvarın içinde", p.pos.x, p.pos.y, p.pos.z, $"{q.x - p.pos.x:F2} {q.z - p.pos.z:F2} | " + Kutular(C, p.pos.x, p.pos.z, .28, p.pos.y)); }
                        ax = p.pos.x; az = p.pos.z; at = t;
                    }
                    lock (o) yol += dh;
                }
                if (IZYAZ != null) lock (K) { IZYAZ.Write(n); IZYAZ.Write(iz20.Count / 3); foreach (float f in iz20) IZYAZ.Write(f); }
            }
        })).ToArray(); Task.WaitAll(T); if (IZYAZ != null) IZYAZ.Dispose();
        Console.WriteLine($"{ad}: {N} oyuncu × {sn} sn, {kare} kare, {yol / 1000:F0} km, {kapiAcilan} kapı, {tirSay} tırmanma"); int kotu = 0; foreach (var s in S) { if (!s.Key.StartsWith(" ")) kotu += s.Value.Count; Console.WriteLine($"  {s.Key}: {s.Value.Count}"); foreach (var l in s.Value.Take(14)) Console.WriteLine("      " + l); }
        return kotu == 0 ? 0 : 1;
    }
}
