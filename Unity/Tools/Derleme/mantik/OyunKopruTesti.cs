// Web/Oyun köprüsünün hesapları web'in kendi sonucuyla: karargâh kalkanı (itme, ışın, sekme) ve siper duvarı / dikenli tel tırmanışı. node kopru_web.mjs <web> <json>; mantik_calistir.py OyunKopruTesti.cs <json> <Art/Web/Veri>
using System; using System.IO; using SonCephe.Map; using SonCephe.Web.Hareket; using SonCephe.Web.Harita; using SonCephe.Web.Oyun;
static class OyunKopruTesti
{
    static int gec, kal; static void D(string ad, int n, int fark, double en) { bool ok = fark == 0 && n > 0; if (ok) gec++; else kal++; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + ad + ": " + n + " örnek, " + fark + " fark, en büyük " + en.ToString("0.0000000")); }
    static int Main(string[] a)
    {
        var J = SCJson.O(SCJson.Parse(File.ReadAllText(a[0]))); var K = new KalkanHesabi(0, 40.609375, 0, 62) { Kapali = true }; int n = 0, f = 0; double en = 0; void F(params double[] q) { double m = 0; for (int i = 0; i < q.Length; i += 2) m = Math.Max(m, Math.Abs(q[i] - q[i + 1])); n++; if (m > en) en = m; if (!(m < 1e-6)) f++; } void Son(string ad) { D(ad, n, f, en); n = f = 0; en = 0; }
        var p = new Nokta(); foreach (var o in SCJson.L(J["it"])) { var q = HaritaPaketi.Dizi(o); p.x = q[0]; p.y = q[1]; p.z = q[2]; K.Havada = q[3] == 1; K.It(p, .38, p.y, true); F(p.x, q[4], p.y, q[5], p.z, q[6]); } Son("kalkan itmesi");
        foreach (var o in SCJson.L(J["isin"])) { var q = HaritaPaketi.Dizi(o); F(K.Isin(q[0], q[1], q[2], q[3], q[4], q[5], q[6]), q[7]); } Son("kalkan ışını");
        foreach (var o in SCJson.L(J["sek"])) { var q = HaritaPaketi.Dizi(o); double x = q[0], y = q[1], z = q[2], vx = q[3], vy = q[4], vz = q[5]; K.Sek(ref x, ref y, ref z, ref vx, ref vy, ref vz); F(x, q[6], y, q[7], z, q[8], vx, q[9], vy, q[10], vz, q[11]); } Son("bomba sekmesi");
        var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[1], "harita_canakkale.bytes"))); var C = new HaritaCarpisma(P); var S = C.Arazi.Siper; var H = new HaritaCarpismaKoprusu(C, P); int tel = 0, duvar = 0, kapali = 0, kutu = 0; SiperSorgu.BosMu bos = (x, y, z, r) => true;
        foreach (var o in SCJson.L(J["sip"]))
        {
            var q = HaritaPaketi.Dizi(o); p.x = q[0]; p.y = q[1]; p.z = q[2]; var t = S.Tirman(q[0], q[1], q[2], q[3], .38, bos, false, out bool yok); if (t == null && !yok) t = S.EngelTir(q[0], q[1], q[2], q[3], .38, 3, bos); int tur = yok ? 1 : t == null ? 0 : t.Merdivenle ? 2 : 3; if (tur != (int)q[4]) { F(tur, q[4]); continue; } if (tur < 3) { F(0, 0); if (tur == 1) kapali++; } else { F(t.H, q[5], t.Ust, q[6], t.G, q[7], t.D[0], q[8], t.D[1], q[9], t.D[2], q[10], t.Yaw, q[11], t.Tel ? t.Uc : -999, q[12], t.P[9], q[13], t.P[10], q[14], t.P[11], q[15]); if (t.Tel) tel++; else duvar++; }
            var e = H.EkEngel(p, q[3], .38, 3, out bool y2); if (tur == 3 && e == null) kutu++; if (e != null && !(e.h > 0 && e.d2 > 0 && Math.Abs(e.P0.x - p.x) < 1e-9)) f++; if (tur == 1 && !y2) f++;
        }
        Son("siper duvarı (" + duvar + "), tel (" + tel + "), siper içi (" + kapali + ")"); Console.WriteLine("   kutular yüzünden kapalı: " + kutu);
        // araç: siperin üstünden geçer, yaya geçemez; ağır araç teli ezer
        int gecen = 0, it = 0, ez = 0; foreach (var e in S.E) if (e.Tel && ez < 40) { p.x = (e.Ax + e.Bx) / 2 + e.Uz * .1; p.z = (e.Az + e.Bz) / 2 - e.Ux * .1; double y = C.Zemin(p.x, p.z, C.Arazi.Al(p.x, p.z) + .3), x0 = p.x, z0 = p.z; p.y = y; H.AracCarp(p, 1.2, y, true); if (S.TelEz[e.I] != 0) ez++; it++; if (it > 60) break; } F(ez > 10 ? 1 : 0, 1); gecen = ez; Son("ağır araç teli ezer (" + gecen + "/" + it + ")"); return kal == 0 ? 0 : 1;
    }
}
