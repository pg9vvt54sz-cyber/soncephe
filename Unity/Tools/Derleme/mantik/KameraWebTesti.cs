// Çanakkale'nin gerçek haritasında merdiven, alçak duvar, yokuş ve kamera: C# ile web'in aynı girdiye yanıtları. Önce: SC_WEB=… node kamera_web.mjs çıktı.json. mantik_calistir.py KameraWebTesti.cs çıktı.json <Veri klasörü>
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Harita; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun;
static class KameraWebTesti
{
    static double D(object o) => Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture); static List<object> L(object o) => (List<object>)o; static int kal;
    static void Bak(string ad, int n, int kotu, double en, double izin) { bool ok = n > 0 && kotu <= n * izin; if (!ok) kal++; Console.WriteLine($"{(ok ? "GEÇTİ" : "KALDI")} {ad}: {n} soru, ayrılan {kotu} (%{100.0 * kotu / Math.Max(1, n):F2}), en büyük fark {en:E1}"); }
    sealed class Dunya : HareketMotoru.IDunya
    {
        public HaritaCarpismaKoprusu H; public HareketMotoru M; double Su(double x, double z, double g) => H.Derin(x, z) > 1.15 ? Math.Max(g, -1.15) : g;
        public double Zemin(double x, double z, double y) => Su(x, z, H.Zemin(x, z, y)); public void It(Nokta p, double r, double y) => H.Carp(p, r, y, 1.6); public void Siper(Nokta p, double r, double y) => H.Siper(p, r, y); public double Tavan(double x, double z, double y) => H.Tavan(x, z, y) - 2.1;
        public void Son(Nokta p, Nokta o, double dt) { H.Kenar(p, o, dt); if (M.yerde) H.Alti(p, 1.78, o); }
    }
    static int Main(string[] a)
    {
        HareketHizi.Web = true; HaritaCarpisma.Web = true; var O = SCJson.O(SCJson.Parse(File.ReadAllText(a[0]))); var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[1], "harita_canakkale.bytes"))); var C = new HaritaCarpisma(P); var H = new HaritaCarpismaKoprusu(C, P); IKameraDunyasi K = H; int orn = int.Parse(Environment.GetEnvironmentVariable("ORN") ?? "3");
        int yn = 0, yk = 0, kn = 0, kk = 0; double ye = 0, ke = 0; foreach (var o in L(O["kos"]))
        {
            var q = L(o); var b = L(q[0]); var w = new Dunya { H = H }; var m = new HareketMotoru(w); w.M = m; var p = new Nokta(D(b[0]), D(b[1]), D(b[2])); double yon = D(q[1]), don = D(q[2]), hiz = D(q[3]); int zip = (int)D(q[4]); var I = L(q[11]); var KR = L(q[12]); double en = 0; int ilk = -1;
            for (int i = 0; i < 90; i++) { double y = yon + don * i / 60; m.Kare(p, new HareketMotoru.Girdi { x = Math.Sin(y), z = Math.Cos(y), hiz = hiz, zipla = i == zip ? 5.2 : 0 }, 1 / 60.0, .3, y); double f = Math.Max(Math.Max(Math.Abs(p.x - D(I[i * 4])), Math.Abs(p.y - D(I[i * 4 + 1]))), Math.Abs(p.z - D(I[i * 4 + 2]))); if (f > 1e-3 && ilk < 0) { ilk = i; if (yk < orn) Console.WriteLine($"   yürüyüş {yn} kare {i}: C# {p.x:F3},{p.y:F3},{p.z:F3} web {D(I[i * 4]):F3},{D(I[i * 4 + 1]):F3},{D(I[i * 4 + 2]):F3} hız {hiz} zıpla {zip}"); } if (ilk < 0) en = Math.Max(en, f); }
            yn++; if (ilk >= 0) yk++; ye = Math.Max(ye, en);
            var M = new KameraMotoru(K); var g = new KameraMotoru.Girdi { pitch = D(q[6]), omuz = D(q[8]), comel = D(q[9]), gec = D(q[10]) }; double ky = D(q[5]), kd = D(q[7]); for (int i = 0; i < 90; i++) { g.x = D(KR[i * 6]); g.y = D(KR[i * 6 + 1]); g.z = D(KR[i * 6 + 2]); g.yaw = ky + kd * i / 60; M.Kare(g, 1 / 60.0); double f = Math.Max(Math.Max(Math.Abs(M.poz.x - D(KR[i * 6 + 3])), Math.Abs(M.poz.y - D(KR[i * 6 + 4]))), Math.Abs(M.poz.z - D(KR[i * 6 + 5]))); kn++; if (f > 5e-3) { if (kk++ < orn) Console.WriteLine($"   kamera {yn - 1} kare {i}: C# {M.poz.x:F3},{M.poz.y:F3},{M.poz.z:F3} web {D(KR[i * 6 + 3]):F3},{D(KR[i * 6 + 4]):F3},{D(KR[i * 6 + 5]):F3} baş {g.x:F2},{g.y:F2},{g.z:F2}"); } else ke = Math.Max(ke, f); }
        }
        Bak("yürüyüş (90 karelik koşu)", yn, yk, ye, .02); Bak("kamera karesi", kn, kk, ke, .02);
        void Tablo(string ad, string k, Func<List<object>, double> f, double tol, double izin) { int n = 0, kotu = 0; double en = 0; foreach (var o in L(O[k])) { var q = L(o); double v = f(q); n++; if (!(v <= tol)) { if (kotu++ < orn) Console.WriteLine($"   {ad}: fark {v:F4} | {string.Join(" ", q.ConvertAll(x => D(x).ToString("F3")))}"); } else en = Math.Max(en, v); } Bak(ad, n, kotu, en, izin); }
        Nokta N(List<object> q, int i) => new Nokta(D(q[i]), D(q[i + 1]), D(q[i + 2]));
        Tablo("döşeme kesişimi (katKes)", "kat", q => Math.Abs(K.Kat(N(q, 0), N(q, 3), D(q[6])) - D(q[8])), 1e-6, .002); Tablo("düşey kayma (katYer)", "kat", q => Math.Abs((K.KatYer(N(q, 0), N(q, 3), D(q[7]), out double u) ? u : 9) - D(q[9])), 1e-4, .03);
        Tablo("açığa itme (kamIt)", "it", q => { var c = N(q, 0); K.It(c, KameraMotoru.Kure); return Math.Max(Math.Max(Math.Abs(c.x - D(q[3])), Math.Abs(c.y - D(q[4]))), Math.Abs(c.z - D(q[5]))); }, 1e-3, .01); Tablo("baş eğme (basEg)", "egik", q => Math.Abs(K.BasEgik(N(q, 0), D(q[3])) - D(q[4])), 1.1e-3, .005);
        Tablo("merdiven yanı (kenar)", "kenar", q => { var p = new Nokta(D(q[3]), D(q[1]), D(q[4])); H.Kenar(p, N(q, 0), 1 / 120.0); return Math.Max(Math.Abs(p.x - D(q[5])), Math.Abs(p.z - D(q[6]))); }, 1e-6, .01); Tablo("merdiven altı (alti)", "alti", q => { var p = new Nokta(D(q[3]), D(q[1]), D(q[4])); H.Alti(p, 1.78, N(q, 0)); return Math.Max(Math.Abs(p.x - D(q[5])), Math.Abs(p.z - D(q[6]))); }, 1e-3, .03);
        Tablo("ayağın basamağı (ayakZemin)", "ayak", q => Math.Abs(Math.Max(H.Cevre.BasamakUstu(D(q[0]), D(q[2]), H.Zemin(D(q[0]), D(q[2]), D(q[1]))), -9) - D(q[3])), 1e-4, .005); Tablo("gövdenin basamak payı (basGor)", "ayak", q => Math.Abs(H.Cevre.BasamakPayi(D(q[0]), D(q[1]), D(q[2])) - D(q[4])), 1e-4, .005);
        return kal == 0 ? 0 : 1;
    }
}
