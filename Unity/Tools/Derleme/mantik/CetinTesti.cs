// Çetin: GezginTesti'nin denemediği durumlar. Her oyuncu bir "kip" ile oynar: yan/geri gidiş ve ateş, çömelik, yatık, düğme delisi (zıpla-çömel-yat art arda), duvara dayanma, köşe, merdiven, su, tırmanırken bayılma/ışınlanma, düşük ve oynak kare hızı, aracın yanı.
// Yakalanan: NaN, ışınlanma, yerin altı, duvarın içinde kalma (her duruşta), sabit çubukta titreme (yatay, düşey, gövde yönü), sıkışma, havada asılı kalma, hız sınırını aşma.
// mantik_calistir.py CetinTesti.cs <Art/Web/Veri> <harita> <oyuncu> <saniye> [tohum] [kip]
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading; using System.Threading.Tasks; using SonCephe.Web.Harita; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun;
static class CetinTesti
{
    sealed class Olay : IHareketOlay { public double hasar; public void Ses(string a, double s) { } public void Hasar(double n) { hasar += n; } public void Ayak(Nokta p, double h) { } }
    static readonly string[] Kip = { "ateş-yan", "çömelik", "yatık", "düğme", "duvar", "köşe", "merdiven", "su", "bayılma", "kare", "araç" };
    static readonly int TEK = int.Parse(Environment.GetEnvironmentVariable("TEK") ?? "-1"), ORN = int.Parse(Environment.GetEnvironmentVariable("ORN") ?? "6"); static readonly double IZ0 = double.Parse(Environment.GetEnvironmentVariable("IZ0") ?? "0"), IZ1 = double.Parse(Environment.GetEnvironmentVariable("IZ1") ?? "0"); static readonly object K = new object(); static readonly SortedDictionary<string, List<string>> S = new SortedDictionary<string, List<string>>();
    static void Yaz(string tur, Nokta p, string ek) { lock (K) { if (!S.TryGetValue(tur, out var l)) S[tur] = l = new List<string>(); l.Add($"{p.x:F2},{p.y:F2},{p.z:F2} {ek}"); } }
    static string Kutular(HaritaCarpisma C, Nokta p, double r)
    {
        var h = new HashSet<int>(); C.KutulariAl(p.x - r, p.z - r, p.x + r, p.z + r, h); var b = new System.Text.StringBuilder(); foreach (int i in h) { int j = i * 6; if (C.B[j + 5] < p.y - .5 || C.B[j + 4] > p.y + 2) continue; b.Append($" [x{C.B[j]:F2}..{C.B[j + 1]:F2} z{C.B[j + 2]:F2}..{C.B[j + 3]:F2} {C.B[j + 4] - p.y:F2}..{C.B[j + 5] - p.y:F2} ray{C.Ray[i]} {C.MalzemeAdlari[C.Mat[i]]}]"); }
        h.Clear(); C.KatlariAl(p.x, p.z, p.x, p.z, h); foreach (int i in h) b.Append($" (kat {C.Kat[i * 6 + 4] - p.y:F2}..{C.Kat[i * 6 + 5] - p.y:F2} e{C.Eksen[i]})"); return b.ToString();
    }
    static int Main(string[] a)
    {
        string ad = a[1]; int N = int.Parse(a[2]); double sn = double.Parse(a[3]); int toh = a.Length > 4 ? int.Parse(a[4]) : 1, kipSabit = a.Length > 5 ? Array.IndexOf(Kip, a[5]) : -1; var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[0], "harita_" + ad + ".bytes")));
        var G = P.L("ganimet") ?? new List<object>(); int no = -1; long kare = 0; int tirSay = 0; double yol = 0; var kipSay = new int[Kip.Length];
        var T = Enumerable.Range(0, 3).Select(_ => Task.Run(() =>
        {
            var C = new HaritaCarpisma(P); var H = new HaritaCarpismaKoprusu(C, P); var mer = new List<Merdiven>(); HaritaCarpismaKoprusu.Merdivenler(C, P, mer); var q = new Nokta();
            for (int n; (n = TEK >= 0 ? Interlocked.Increment(ref no) == 0 ? TEK : N : Interlocked.Increment(ref no)) < N;)
            {
                var r = new Random(toh * 100000 + n); int kip = kipSabit >= 0 ? kipSabit : n % Kip.Length; if (kip == 6 && mer.Count == 0 || kip == 7 && ad != "ada") kip = 4; Interlocked.Increment(ref kipSay[kip]); double x = 0, y = 0, z = 0; bool ok = false; var o = new Olay(); var p = new HareketGovde(); var m = new OyuncuMantigi(H, o, p); m.merdiven.liste.AddRange(mer); double R() => r.NextDouble();
                for (int d = 0; d < 400 && !ok; d++)
                {
                    if (kip == 6) { var me = mer[r.Next(mer.Count)]; double u = .6 + R() * .8; bool ustte = R() < .4; x = me.x - me.nx * (ustte ? -u : u); z = me.z - me.nz * (ustte ? -u : u); y = H.Zemin(x, z, (ustte ? me.y1 : me.y0) + .1); }
                    else if (kip == 7) { x = (R() - .5) * 2 * (C.X - 6); z = (R() - .5) * 2 * (C.Z - 6); double de = H.Derin(x, z); if (de < -1.5 || de > 3) continue; y = de > 1.2 ? -1.15 : H.Zemin(x, z, C.Yer(x, z)); ok = true; break; }
                    else if (G.Count > 0 && R() < .6) { var g = HaritaPaketi.Dizi(G[r.Next(G.Count)]); x = g[0]; y = g[1] + .1; z = g[2]; y = H.Zemin(x, z, y); } else { x = (R() - .5) * 2 * (C.X - 6); z = (R() - .5) * 2 * (C.Z - 6); y = C.Buyuk ? C.Yer(x, z) : 0; y = H.Zemin(x, z, y); if (H.Derin(x, z) > 1) continue; }
                    q.x = x; q.y = y; q.z = z; H.Carp(q, .3, y, 1.6); bool alt = Math.Abs(q.x - x) + Math.Abs(q.z - z) < .01; H.Alti(q, 1.78, null); ok = alt && Math.Abs(q.x - x) + Math.Abs(q.z - z) < .01 && H.Tavan(x, z, y) > y + 1.7;
                }
                if (!ok) continue; HaritaCarpisma.EkKutu ar = null; if (kip == 10) { double w = .9 + R() * .4, l = 1.9 + R() * 1.2, ax0 = x + 1.6, az0 = z + 1.2; bool yn = R() < .5; ar = new HaritaCarpisma.EkKutu { X0 = ax0 - (yn ? w : l), X1 = ax0 + (yn ? w : l), Z0 = az0 - (yn ? l : w), Z1 = az0 + (yn ? l : w), Y0 = y + .2, H = y + 1.3 + R() * .5 }; C.EkleKutu(ar); q.x = x; q.y = y; q.z = z; H.Carp(q, .3, y, 1.6); x = q.x; z = q.z; }
                m.Sifirla(x, y, z, R() * 6.28); var gr = new OyuncuGirdi { cubukY = 1, bos = n % 3 == 0, silahli = n % 3 != 0 }; double t = 0, yonT = 0, sabT = 0, ax = x, az = z, ay = y, at = 0, icT = 0, asT = 0, hizT = 0, hx1 = x, hz1 = z; int tOnce = 0, yT = 0, dT = 0, kT = 0, sik = 0, yonSay = 0; double gen = 0, pdx = 0, pdz = 0, pdy = 0, pk = 0, pky = 0, gy0 = y; bool rap = false; int c = 0; double fps = kip == 9 ? new[] { 20, 24, 30, 45, 90, 120 }[r.Next(6)] : 60; string E(string s) => $"n{n} {Kip[kip]} t{t:F2} duruş {p.durus} hız {p.hiz:F1} çubuk {gr.cubukX:F1},{gr.cubukY:F1} {(gr.ates ? "ateş " : "")}{(gr.nisan ? "nişan " : "")}{s}";
                for (; t < sn; c++)
                {
                    double dt = 1 / fps; if (kip == 9 && r.Next(40) == 0) dt = .05 + R() * .05; // takılan kare
                    if (t > yonT)
                    {
                        yonT = t + .5 + R() * 3; yonSay++; if (kip != 4 && kip != 5 || r.Next(4) == 0) p.yaw = R() * 6.28; double ca = kip == 1 || kip == 2 || kip == 0 || r.Next(3) == 0 ? R() * 6.28 : 0, cb = r.Next(8) == 0 ? 0 : r.Next(4) == 0 ? .2 + R() * .5 : 1; gr.cubukX = Math.Sin(ca) * cb; gr.cubukY = Math.Cos(ca) * cb; gr.depar = r.Next(2) == 0; gr.ates = kip == 0 ? r.Next(2) == 0 : r.Next(8) == 0; gr.nisan = kip == 0 ? r.Next(2) == 0 : r.Next(8) == 0; gr.silahHazir = gr.silahli && r.Next(3) == 0; if (gr.bos) gr.ates = gr.nisan = false; sabT = 0;
                        if (kip == 1) { if (p.durus != 1) m.DurusYap(1); } else if (kip == 2) { if (p.durus != 2) m.DurusYap(2); } else if (kip == 4 || kip == 5)
                        {   // en yakın duvara dön, hafif açıyla dayan
                            double en = 9, by = p.yaw; for (int i = 0; i < 16; i++) { double w = i * Math.PI / 8, u = C.Isin(p.pos.x, p.pos.y + .8, p.pos.z, -Math.Sin(w), 0, -Math.Cos(w), 9); if (u < en && u > .05) { en = u; by = w; } } p.yaw = by + (R() - .5) * (kip == 5 ? 1.6 : .9); int w2 = r.Next(6); m.DurusYap(w2 == 0 ? 2 : w2 == 1 ? 1 : 0);
                        }
                        else if (kip == 6 && m.hal != HareketHali.Merdiven && yonSay % 4 == 0) { var me = mer.OrderBy(w => (w.x - p.pos.x) * (w.x - p.pos.x) + (w.z - p.pos.z) * (w.z - p.pos.z)).First(); p.yaw = Math.Atan2(-(me.x - p.pos.x), -(me.z - p.pos.z)); gr.cubukY = 1; gr.cubukX = 0; }
                        else if (kip == 10 && r.Next(2) == 0) p.yaw = Math.Atan2(-((ar.X0 + ar.X1) / 2 - p.pos.x), -((ar.Z0 + ar.Z1) / 2 - p.pos.z));
                        else if (r.Next(5) == 0) m.DurusYap(r.Next(3));
                    }
                    int once = p.durus; bool dok = false; if (kip == 3) { if (r.Next(9) == 0) { dok = true; int w = r.Next(5); if (w < 2) m.Zipla(); else if (w == 2) m.DurusDugmesi(1); else if (w == 3) m.DurusDugmesi(2); else { m.Zipla(); m.DurusDugmesi(1 + r.Next(2)); } } } else if (r.Next(kip == 4 || kip == 6 || kip == 10 ? 50 : 110) == 0) { dok = true; m.Zipla(); } else if (kip == 6 && m.hal == HareketHali.Merdiven && r.Next(140) == 0) { dok = true; m.DurusDugmesi(1); } else if (kip == 7) { gr.inTus = r.Next(60) == 0 || gr.inTus && r.Next(60) != 0; gr.cikTus = !gr.inTus && r.Next(5) == 0; }
                    if (kip == 8 && m.yuruyus.tir != null && r.Next(20) == 0) { dok = true; int w = r.Next(3); if (w == 0) { p.yarali = true; p.durus = 2; } else if (w == 1) p.yaw += 2.5; else m.Sifirla(p.pos.x, p.pos.y, p.pos.z, p.yaw); } else if (p.yarali && r.Next(200) == 0) { p.yarali = false; p.durus = 2; dok = true; if (!m.DurusYap(0)) m.DurusYap(1); }
                    double ox = p.pos.x, oy = p.pos.y, oz = p.pos.z; bool tv = m.yuruyus.tir != null, mv = m.hal == HareketHali.Merdiven; m.Kare(dt, t += dt, gr); kare++; if (!tv && m.yuruyus.tir != null) Interlocked.Increment(ref tirSay); bool oz2 = tv || mv || m.yuruyus.tir != null || m.hal == HareketHali.Merdiven || m.KurtulSuruyor; tOnce = oz2 ? 8 : Math.Max(0, tOnce - 1); sabT = dok || once != p.durus || oz2 ? 0 : sabT + dt;
                    if (TEK >= 0 && t > IZ0 && t < IZ1) lock (K) Console.WriteLine($"  t{t:F3} {p.pos.x:F4},{p.pos.y:F4},{p.pos.z:F4} v {m.yuruyus.S.vx:F3},{m.yuruyus.S.vz:F3} bak {p.kok:F3} gorY {m.yuruyus.S.gorY:F3} {(m.yuruyus.S.yerde ? "yer" : "hava")}{(m.yuruyus.S.dik ? " dik" : "")}{(oz2 ? " özel" : "")}{(p.suda ? " suda" : "")} d{p.durus} yaw {p.yaw:F2} çubuk {gr.cubukX:F2},{gr.cubukY:F2}"); double dx = p.pos.x - ox, dy = p.pos.y - oy, dz = p.pos.z - oz, dh = Math.Sqrt(dx * dx + dz * dz); yol += dh;
                    if (double.IsNaN(p.pos.x + p.pos.y + p.pos.z + p.kok)) { Yaz("NaN", new Nokta(ox, oy, oz), E("")); break; }
                    if (dh > 9.3 * dt + .06 && tOnce == 0) Yaz("ışınlanma", p.pos, E($"{dh:F2} m önce {ox:F2},{oy:F2},{oz:F2} dt {dt:F3} {once}→{p.durus} |{Kutular(C, new Nokta(ox, oy, oz), .35)}"));
                    if (dy > .5 && dy > 11 * dt && tOnce == 0) Yaz("yukarı sıçrama", p.pos, E($"{dy:F2} m dt {dt:F3} |{Kutular(C, p.pos, .35)}"));
                    bool yer = m.hal == HareketHali.Yer && m.yuruyus.S.yerde && !p.suda && m.yuruyus.tir == null && !oz2;
                    double ye = C.Buyuk ? C.Arazi.YerY(p.pos.x, p.pos.z, p.pos.y + (C.Arazi.Siper != null ? 0 : .5)) : 0; if (tOnce == 0 && p.pos.y < ye - .6 && H.Derin(p.pos.x, p.pos.z) < 1) { Yaz("yerin altı", p.pos, E($"zemin {ye:F2}")); if (Environment.GetEnvironmentVariable("DEVAM") == null) break; }
                    // duvarın içinde: gövde boyu duruşa göre, 0,35 sn'den uzun
                    if (yer) { q.Al(p.pos); H.Carp(q, p.durus == 2 ? .16 : .24, p.pos.y + .16, p.durus == 0 ? 1.4 : OyuncuMantigi.Boy98[p.durus] - .2); double ic = Math.Abs(q.x - p.pos.x) + Math.Abs(q.z - p.pos.z); icT = ic > .09 ? icT + dt : 0; if (icT > .35 && icT - dt <= .35) Yaz("duvarın içinde", p.pos, E($"itme {q.x - p.pos.x:F2},{q.z - p.pos.z:F2} |{Kutular(C, p.pos, .3)}")); } else icT = 0;
                    // sabit çubukta titreme: bir saniyede yön değiştiren adımlar
                    if (sabT > .5 && yer)
                    {
                        if (dx * pdx + dz * pdz < 0 && dh > .0015 && Math.Sqrt(pdx * pdx + pdz * pdz) > .0015) { yT++; gen = Math.Max(gen, dh); } double gy = p.pos.y + m.yuruyus.S.gorY, gd = gy - gy0; if (gd * pdy < 0 && Math.Abs(gd) > .012 && Math.Abs(pdy) > .012) dT++; pdy = gd; double kd = HM.Sar(p.kok - pk); if (kd * pky < 0 && Math.Abs(kd) > .01 && Math.Abs(pky) > .01) kT++; pky = kd; hizT += dt;
                        if (hizT >= 1) { double f = fps; if (yT > 8) Yaz("yatay titreme", p.pos, E($"{yT}/sn genlik {gen * 1000:F0} mm |{Kutular(C, p.pos, .4)}")); if (dT > 8) Yaz("düşey titreme", p.pos, E($"{dT}/sn |{Kutular(C, p.pos, .4)}")); if (kT > 8) Yaz("gövde titremesi", p.pos, E($"{kT}/sn |{Kutular(C, p.pos, .4)}")); double v = Math.Sqrt((p.pos.x - hx1) * (p.pos.x - hx1) + (p.pos.z - hz1) * (p.pos.z - hz1)) / hizT; if (v > 7.7) Yaz("hız sınırı", p.pos, E($"{v:F2} m/sn")); hizT = gen = 0; yT = dT = kT = 0; hx1 = p.pos.x; hz1 = p.pos.z; }
                    }
                    else { hizT = gen = 0; yT = dT = kT = 0; pdy = pky = 0; hx1 = p.pos.x; hz1 = p.pos.z; }
                    pdx = dx; pdz = dz; pk = p.kok; gy0 = p.pos.y + m.yuruyus.S.gorY;
                    // havada asılı
                    if (m.hal == HareketHali.Yer && !m.yuruyus.S.yerde && !p.suda && m.yuruyus.tir == null && Math.Abs(dy) < .001) asT += dt; else asT = 0; if (asT > .4 && asT - dt <= .4) Yaz("havada asılı", p.pos, E($"vy {m.yuruyus.S.vy:F2} |{Kutular(C, p.pos, .4)}"));
                    if (t - at > 4) { double u = Math.Sqrt((p.pos.x - ax) * (p.pos.x - ax) + (p.pos.z - az) * (p.pos.z - az)) + Math.Abs(p.pos.y - ay); if (u < (p.durus == 2 || p.yarali ? .35 : .6) && kip != 4 && kip != 5) { if (++sik >= 4 && !rap) { rap = true; Yaz("sıkışma (16+ sn)", p.pos, E($"tavan {H.Tavan(p.pos.x, p.pos.z, p.pos.y) - p.pos.y:F1} dik {m.yuruyus.S.dik} |{Kutular(C, p.pos, .5)}")); } } else { if (rap) Yaz("  sonradan kurtulan", p.pos, E("")); sik = 0; rap = false; } ax = p.pos.x; az = p.pos.z; ay = p.pos.y; at = t; if (sik > 10) break; }
                }
                if (ar != null) C.CikarKutu(ar);
            }
        })).ToArray(); Task.WaitAll(T);
        Console.WriteLine($"{ad}: {N} oyuncu × {sn} sn, {kare} kare, {yol / 1000:F0} km, {tirSay} tırmanma | " + string.Join(" ", Kip.Select((k, i) => k + ":" + kipSay[i]))); int kotu = 0; foreach (var s in S) { if (!s.Key.StartsWith(" ")) kotu += s.Value.Count; Console.WriteLine($"  {s.Key}: {s.Value.Count}"); foreach (var l in s.Value.Take(ORN)) Console.WriteLine("      " + l); }
        return kotu == 0 ? 0 : 1;
    }
}
