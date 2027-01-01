// Sürüş çekirdeğini (Web/Surus) web oyununun kendi arac.js, tank52.js, hava51.js, top51.js, tarama83.js sonuçlarıyla (surus_web.mjs) kare kare karşılaştırır.
//   node surus_web.mjs web.json && python3 mantik_calistir.py mantik/SurusTesti.cs web.json <Assets/SonCephe/Art/Web/Veri>
using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Map;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Surus;

static class SurusTesti
{
    static int s_Kotu; static Dictionary<string, object> O(object o) => SCJson.O(o); static double D(object o) => o == null ? 0 : Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture); static double[] Dz(object o) { var l = SCJson.L(o); var r = new double[l.Count]; for (int i = 0; i < r.Length; i++) r[i] = D(l[i]); return r; }
    static object G(Dictionary<string, object> d, string k) => SCJson.Get(d, k);
    static void Sonuc(string ad, int n, double fark, double sinir, string yer = "") { bool iyi = fark <= sinir; if (!iyi) s_Kotu++; Console.WriteLine((iyi ? "geçti " : "KALDI ") + ad + ": " + n + " örnek, en büyük fark " + fark.ToString("0.########") + (iyi ? "" : " · " + yer)); }
    static void Dogru(string ad, bool iyi, string ek = "") { if (!iyi) s_Kotu++; Console.WriteLine((iyi ? "geçti " : "KALDI ") + ad + (iyi ? "" : " · " + ek)); }

    /// <summary>surus_web.js'teki deneme dünyasının aynısı.</summary>
    sealed class Dunya : ISurusDunyasi
    {
        public double a, b, c, d; public double[] R = { 1e9, 1e9, 1e9, 1e9, 0 }; public List<double[]> K = new List<double[]>(), T = new List<double[]>();
        public Dunya(object o) { var w = O(o); a = D(G(w, "a")); b = D(G(w, "b")); c = D(G(w, "c")); d = D(G(w, "d")); R = Dz(G(w, "rampa")); foreach (var k in SCJson.L(G(w, "k"))) K.Add(Dz(k)); foreach (var k in SCJson.L(G(w, "t"))) T.Add(Dz(k)); }
        double Yuk(double x, double z) => a * Math.Sin(x * b) + c * Math.Sin(z * d);
        double Taban(double[] k) => Yuk((k[0] + k[2]) / 2, (k[1] + k[3]) / 2);
        public double Zemin(double x, double z, double y) { double g = Yuk(x, z); if (x >= R[0] && x <= R[2] && z >= R[1] && z <= R[3]) { double t = g + (x - R[0]) / (R[2] - R[0]) * R[4]; if (t <= y + .45 && t > g) g = t; } return g; }
        public double KutuUstu(double x, double z, double y) { double g = -1; foreach (var k in K) { if (x < k[0] || x > k[2] || z < k[1] || z > k[3]) continue; double h = Taban(k) + k[4]; if (h <= y + .45 && h > g) g = h; } return g; }
        public void Carp(Nokta p, double r, double yMin, AracDurum haric)
        {
            foreach (var k in K)
            {
                double t0 = Taban(k), h = t0 + k[4]; if (yMin > h - .3 || k[5] > 0 && yMin + 1.6 < t0 + 1.2) continue; double cx = HM.Kis(p.x, k[0], k[2]), cz = HM.Kis(p.z, k[1], k[3]), dx = p.x - cx, dz = p.z - cz, d2 = dx * dx + dz * dz; if (d2 >= r * r) continue;
                if (d2 > 1e-6) { double q = Math.Sqrt(d2); p.x = cx + dx / q * r; p.z = cz + dz / q * r; } else { double l = p.x - k[0], rr = k[2] - p.x, t = p.z - k[1], bb = k[3] - p.z, m = Math.Min(Math.Min(l, rr), Math.Min(t, bb)); if (m == l) p.x = k[0] - r; else if (m == rr) p.x = k[2] + r; else if (m == t) p.z = k[1] - r; else p.z = k[3] + r; }
            }
        }
        public void Taslar(double x, double z, double r, List<SurusTasi> L) { foreach (var t in T) if (Math.Abs(t[0] - x) < r + t[2] && Math.Abs(t[1] - z) < r + t[2]) { double g = Yuk(t[0], t[1]); L.Add(new SurusTasi(t[0], t[1], t[2], g + t[3], g)); } }
        public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en) => en;
        public double Derin(double x, double z) => 0; public double SinirX => 160; public double SinirZ => 160; public double Disari(double x, double z) => -1e3; public bool Icte(Nokta p) => false;
    }
    /// <summary>Web'de çevrim dışı oyunun yaptığı: çarpma hasarı canı düşürür, can bitince araç bozulur.</summary>
    sealed class Olay : ISurusOlay
    {
        public readonly List<string> yazi = new List<string>(); public bool bitti; public bool turbo;
        public void Ses(string ad, double x, double y, double z, double ses, double perde, double menzil) { } public void Sars(double a, double t) { } public void Yazi(string y, double s) => yazi.Add(y);
        public void CarpmaHasari(AracDurum v, int n) { v.can = Math.Max(0, v.can - n); if (v.can <= 0 && !v.bozuk) { v.bozuk = true; if (!v.Hava && !v.Siper) { v.speed = v.vx = v.vz = v.yawV = 0; bitti = true; } } }
        public void Turbo(AracDurum v, bool acik) => turbo = acik; public void YakitBitti(AracDurum v) => bitti = true; public void Ez(AracDurum v, double s, double c) { }
    }

    static void Kos(object o)
    {
        var d = O(o); string ad = SCJson.S(G(d, "ad")); var W = new Dunya(G(d, "W")); var ol = new Olay(); var bas = Dz(G(d, "bas")); var hal = O(G(d, "hal")); var v = new AracDurum(); { var g = ad.Split('>'); v.Kur(g[0], g.Length > 1 ? g[1] : null); } v.Sifirla(0, bas[1], 0, bas[0]); var kara = new KaraSurus(W, ol) { simdi = bas[3] }; var hava = new HavaSurus(W, ol) { simdi = bas[3] }; v.pi = bas[2];
        if (v.Hava && G(hal, "havada") is bool b && b) { v.havada = true; v.rot = 1; v.hizU = 45; v.speed = 45; v.gaz = .8; }
        foreach (var i in SCJson.L(G(hal, "las"))) kara.LastikPatla(v, (int)D(i), true, true); if (G(hal, "yakit") != null) v.yakit = D(G(hal, "yakit"));
        double eb = 0, T = bas[3]; string yer = ""; int n = 0, ilk = -1; string[] alan = v.Hava ? new[] { "x", "y", "z", "yaw", "hız", "burun", "yatış", "rotor", "gaz", "havada", "can" } : new[] { "x", "y", "z", "yaw", "hız", "eğim", "yan", "kasa x", "kasa z", "yakıt", "can" };
        foreach (var ko in SCJson.L(G(d, "K")))
        {
            var k = Dz(ko); double dt = k[0]; T += dt * 1000; kara.simdi = hava.simdi = T; double[] c; double can0 = v.can; bool dur = false;
            if (v.Hava) { hava.Pilot(v, dt, new SurusGirdi(k[1], k[2], false, k[3]), k[4]); c = new[] { v.pos.x, v.pos.y, v.pos.z, v.yaw, v.speed, v.pi, v.ro, v.rot, v.gaz, v.havada ? 1 : 0, v.can }; }
            else { kara.turboTut = k[4] > 0; kara.Sur(v, dt, new SurusGirdi(k[1], k[2], k[3] > 0), true); dur = ol.bitti; c = new[] { v.pos.x, v.pos.y, v.pos.z, v.yaw, v.speed, v.zx, v.zz, v.kasaRx, v.kasaRz, v.yakit, v.can }; }
            for (int i = 0; i < c.Length; i++) { double f = Math.Abs(i == 3 ? HM.Sar(c[i] - k[6 + i]) : c[i] - k[6 + i]); if (f > 1e-5 && ilk < 0) ilk = n; if (f > eb) { eb = f; yer = "kare " + n + " " + alan[i] + " web " + k[6 + i] + " Unity " + c[i] + " ilk ayrılma " + ilk; } } n++; if (dur) break;
        }
        var wy = SCJson.L(G(d, "yazi")); string a1 = "", a2 = string.Join("|", ol.yazi); foreach (var q in wy) if (!SCJson.S(q).StartsWith("VURULDUN")) a1 += (a1.Length > 0 ? "|" : "") + SCJson.S(q); Sonuc("sürüş " + ad + (hal.Count > 0 ? " " + string.Join(",", hal.Keys) : ""), n, eb, 1e-5, yer);
        if (v.Hava && a1 != a2) Dogru("yazılar " + ad, false, "web " + a1 + " Unity " + a2);
    }

    static int Main(string[] a)
    {
        SurusYardim.Web = true; AracVeri.Kur(File.ReadAllText(Path.Combine(a[1], "araclar.json"))); SurusVeri.Kur(File.ReadAllText(Path.Combine(a[1], "surus.json"))); var w = O(SCJson.Parse(File.ReadAllText(a[0])));
        foreach (var o in SCJson.L(G(w, "kos"))) Kos(o);
        foreach (var o in SCJson.L(G(w, "uzak")))
        {
            var d = O(o); string ad = SCJson.S(G(d, "ad")); var W = new Dunya(G(d, "W")); var v = new AracDurum(); v.Kur(ad, null); v.Sifirla(0, D(G(d, "y0")), 0, 0); var K = new KaraSurus(W); double T = 1e6, eb = 0; string yer = ""; int n = 0;
            foreach (var ko in SCJson.L(G(d, "K"))) { var k = Dz(ko); T += k[0] * 1000; K.simdi = T; v.pos.x = k[1]; v.pos.z = k[2]; v.yaw = k[3]; v.speed = k[4]; K.Uzak(v, k[0], true); var c = new[] { v.pos.y, v.zx, v.zz, v.aci, v.dir }; for (int i = 0; i < 5; i++) { double f = Math.Abs(c[i] - k[5 + i]); if (f > eb) { eb = f; yer = "kare " + n + " alan " + i + " web " + k[5 + i] + " Unity " + c[i]; } } n++; }
            Sonuc("uzak araç " + ad, n, eb, 1e-5, yer);
        }
        foreach (var o in SCJson.L(G(w, "nisan")))
        {
            var d = O(o); string ad = SCJson.S(G(d, "ad")); var ek = Dz(G(d, "ek")); var v = new AracDurum(); v.Kur(ad, null); v.Sifirla(0, ek[1], 0, ek[0]); if (v.Hava) { v.pi = ek[2]; v.ro = ek[3]; v.yzS = 1; } else { v.yatRx = ek[2]; v.yatRz = ek[3]; } var S = new AracSilah(); double T = 1e6, eb = 0; string yer = ""; int n = 0, at = 0; var uc = new Nokta();
            foreach (var ko in SCJson.L(G(d, "K")))
            {
                var k = Dz(ko); T += 1000 / 60.0; bool ates = k[6] > 0; AracSilah.Dinlen(v, k[0], true); S.Nisan(v, k[0], new NisanGirdi { hx = k[1], hy = k[2], hz = k[3], yaw = k[4], pitch = k[5], ates = ates }); if (v.olcu.kuleTop) { if (ates && S.TopAt(v, T, uc)) at++; } else at += S.MakineliAt(v, k[0], T, ates);
                double wm = k[9] < 0 ? AracSilah.Hak(v) : k[9]; var c = new[] { v.ky, v.kp, AracSilah.Hak(v) }; for (int i = 0; i < 3; i++) { double b = i == 2 ? wm : k[7 + i], f = Math.Abs(i == 0 ? HM.Sar(c[0] - b) : c[i] - b); if (i == 1 && v.Hava && v.bil.hava == 2) continue; if (i == 0 && v.bil.hava == 2) continue; if (f > eb) { eb = f; yer = "kare " + n + " alan " + i + " web " + b + " Unity " + c[i]; } }
                if (v.olcu.kuleTop) { var u = v.olcu.kuleUc; AracUzay.Namlu(v).Nokta(u[0], u[1], u[2], uc); double f = Math.Abs(uc.x - k[10]) + Math.Abs(uc.y - k[11]) + Math.Abs(uc.z - k[12]); if (f > eb) { eb = f; yer = "kare " + n + " namlu ucu web " + k[10] + "," + k[11] + "," + k[12] + " Unity " + uc.x + "," + uc.y + "," + uc.z; } } n++;
            }
            Sonuc("nişan ve atış " + ad + " (" + at + " atış)", n, eb, 1e-4, yer);
        }
        foreach (var o in SCJson.L(G(w, "koltuk")))
        {
            var d = O(o); string ad = SCJson.S(G(d, "ad")); var kg = Dz(G(d, "kg")); var v = new AracDurum(); v.Kur(ad, null); v.Sifirla(5, D(G(d, "y")), 9, 1.1); v.kasaY = kg[0]; double eb = 0; string yer = ""; int n = 0; var p = new Nokta(); foreach (var q in SCJson.L(G(d, "L"))) { var k = Dz(q); AracUzay.Konum(v, (int)k[0], k[1], p); double f = Math.Abs(p.x - k[2]) + Math.Abs(p.y - k[3]) + Math.Abs(p.z - k[4]); if (f > eb) { eb = f; yer = "koltuk " + k[0] + " sark " + k[1] + " web " + k[2] + "," + k[3] + "," + k[4] + " Unity " + p.x + "," + p.y + "," + p.z; } n++; }
            Sonuc("koltuk yeri " + ad, n, eb, 2e-4, yer);
        }
        Console.WriteLine(s_Kotu == 0 ? "HEPSİ GEÇTİ" : s_Kotu + " KALDI"); return s_Kotu == 0 ? 0 : 1;
    }
}
