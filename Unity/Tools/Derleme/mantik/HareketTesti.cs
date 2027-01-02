// Hareket motorunun web ile kare kare karşılaştırması. Web tarafı: node hareket_web.mjs çıktı.json · çalıştırma: python3 ../mantik_calistir.py HareketTesti.cs çıktı.json
using System; using System.Collections.Generic; using System.IO; using SonCephe.Map; using SonCephe.Web.Hareket;
static class HareketTesti
{
    static int hata; static double D(object o) => Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture); static List<object> L(object o) => (List<object>)o; static bool B(object o) => o is bool b ? b : D(o) != 0;
    static void Bak(string ad, bool tamam, string ek) { Console.WriteLine((tamam ? "  tamam  " : "  HATA   ") + ad + " · " + ek); if (!tamam) hata++; }
    sealed class Olay : IHareketOlay { public double hasar; public int ayak; public void Ses(string a, double s) { } public void Hasar(double n) { hasar += n; } public void Ayak(Nokta p, double h) { ayak++; } }
    sealed class Kam : IKameraDunyasi
    {
        public List<HareketKutu> k = new List<HareketKutu>();
        public double Isin(Nokta o, double dx, double dy, double dz, double en)
        {
            double t = en; foreach (var b in k) { double a = 0, c = t; if (Dilim(o.x, dx, b.x0, b.x1, ref a, ref c) && Dilim(o.y, dy, b.Asili ? b.y0 : -5, b.h, ref a, ref c) && Dilim(o.z, dz, b.z0, b.z1, ref a, ref c) && a > 0 && a < t) t = a; } return t;
        }
        static bool Dilim(double q, double v, double n, double m, ref double a, ref double c) { if (Math.Abs(v) < 1e-12) return !(q < n || q > m); double i = (n - q) / v, j = (m - q) / v; if (i > j) { var w = i; i = j; j = w; } a = Math.Max(a, i); c = Math.Min(c, j); return a <= c; }
        public double Kat(Nokta a, Nokta b, double pay) => 1; public bool KatYer(Nokta a, Nokta b, double h, out double kay) { kay = 0; return false; } public void It(Nokta p, double r) { } public double BasEgik(Nokta c, double ayak) => c.y; public double Zemin(double x, double z, double y) => 0;
    }
    static HareketKutu Kutu(List<object> b) => new HareketKutu { x0 = D(b[0]), x1 = D(b[1]), z0 = D(b[2]), z1 = D(b[3]), h = D(b[4]), y0 = b[5] == null ? double.NaN : D(b[5]) };
    static readonly string[] AD = { "x", "y", "z", "yön", "hız", "dikey hız", "basamak yumuşatma", "çömelme", "yerdelik", "dalış", "durum", "çöküş", "nefes", "yüzme eğim", "yüzme yatış", "hasar" };

    static void Yuruyus(Dictionary<string, object> s)
    {
        var w = new KutuDunyasi { sinirX = 200, sinirZ = 200 }; double su = D(s["su"]); foreach (var b in L(s["kutu"])) w.Ekle(Kutu(L(b)));
        foreach (var f in L(s["doseme"])) { var q = L(f); w.dosemeler.Add(new KutuDunyasi.Doseme { x0 = D(q[0]), x1 = D(q[1]), z0 = D(q[2]), z1 = D(q[3]), eksen = (int)D(q[4]), y0 = D(q[5]), y1 = D(q[6]) }); }
        if (su < 1e8) { w.taban = (x, z) => x <= su ? 0 : Math.Max(-6, -(x - su) * .8); w.derin = (x, z) => Math.Max(0, -w.taban(x, z)); }
        var o = new Olay(); var g = new HareketGovde(); var M = new OyuncuMantigi(w, o, g); foreach (var m in L(s["merdiven"])) { var q = L(m); M.merdiven.liste.Add(new Merdiven(D(q[0]), D(q[1]), D(q[2]), D(q[3]), D(q[4]), D(q[5]))); }
        var bas = L(s["bas"]); M.Sifirla(D(bas[0]), D(bas[1]), D(bas[2]), 0); var K = L(s["girdi"]); var F = L(s["faz"]); var R = L(s["sonuc"]); double t = 1000, enUzak = 0; var en = new double[16]; int ilk = -1, durumSay = 0; var gor = new HashSet<int>(); var KM = L(s["kam"]); var TK = new KameraTakip(); double gec = 0;
        for (int i = 0; i < K.Count; i++)
        {
            var k = L(K[i]); double dt = D(k[0]); int bit = (int)D(k[5]), ds = (int)D(k[6]); t += dt; g.yaw = D(k[1]); g.pitch = D(k[2]); M.yuruyus.faz = D(F[i]); if (ds >= 0) M.DurusYap(ds); if ((bit & 16) != 0) M.Zipla();
            var G = new OyuncuGirdi { cubukY = D(k[3]), cubukX = D(k[4]), depar = (bit & 1) != 0, ates = (bit & 2) != 0, nisan = (bit & 4) != 0, bos = (bit & 8) != 0, silahli = (bit & 8) == 0, silahHazir = (bit & 128) != 0, inTus = (bit & 32) != 0, cikTus = (bit & 64) != 0, iyi = (bit & 1024) != 0 };
            M.Kare(dt, t, G); var S = M.yuruyus.S; bool mer = M.hal == HareketHali.Merdiven;
            int durum = (S.yerde ? 1 : 0) | (M.yuruyus.tir != null ? 2 : 0) | (mer ? 4 : 0) | (g.suda ? 8 : 0) | g.durus << 4; gor.Add(durum);
            var c = new[] { g.pos.x, g.pos.y, g.pos.z, g.kok, g.hiz, S.vy, S.gorY, M.yuruyus.durus.com, M.yuruyus.durus.Yerdelik, g.dalD, durum, M.yuruyus.hazir, M.yuzme.dalis.nefes, g.suda ? M.yuzme.durum.eg : 0, g.suda ? M.yuzme.durum.ro : 0, o.hasar };
            var r = L(R[i]); for (int j = 0; j < 16; j++) { double f = j == 3 ? Math.Abs(HM.Sar(c[3] - D(r[3]))) : Math.Abs(c[j] - D(r[j])); if (f > en[j]) en[j] = f; if (f > 1e-4 && ilk < 0) { ilk = i; Console.WriteLine($"    kare {i}: {AD[j]} C# {c[j]:F5} web {D(r[j]):F5} · durum C# {durum} web {D(r[10])} · yer {c[0]:F2},{c[1]:F2},{c[2]:F2} web {D(r[0]):F2},{D(r[1]):F2},{D(r[2]):F2}"); } }
            { int o1 = i % 400 > 340 ? i % 800 > 400 ? 1 : -1 : 0; gec = HM.Kis(gec + ((bit & 4) != 0 ? dt / .10 : -dt / .15), 0, 1); KamBak(L(KM[i]), TK.Kare(g, M.yuruyus, dt, gec, false, false, false, o1, i % 900 >= 600, 1 + (i % 700 < 200 ? .3 : 0), i % 50 < 4 ? .02 : 0, i % 310 < 25 ? .2 : 0, 0, 0), i); }
            enUzak = Math.Max(enUzak, HM.Boy(g.pos.x, g.pos.z)); durumSay = gor.Count;
        }
        for (int j = 0; j < 400; j++) { g.pos.y = 60 - j * .15; KamBak(L(KM[K.Count + j]), TK.Kare(g, M.yuruyus, 1 / 60.0, 0, false, true, j > 150, 0, (K.Count - 1) % 900 >= 600, 1 + ((K.Count - 1) % 700 < 200 ? .3 : 0), (K.Count - 1) % 50 < 4 ? .02 : 0, 0, 0, (j % 90) / 90.0), K.Count + j); }
        Zipla(L(s["zip"]), D(s["no"])); double top = 0; foreach (var e in en) top = Math.Max(top, e); Bak("yürüyüş senaryosu " + D(s["no"]), ilk < 0, $"{K.Count} kare, {durumSay} ayrı durum, en büyük fark {top:E1}");
    }

    static int kamKare, kamHata; static double kamEn; static readonly string[] KAD = { "x", "y", "z", "yaw", "pitch", "omuz", "uzak", "gec", "geri", "comel", "surun", "acele", "taban", "hava", "havaUzak" };
    static void KamBak(List<object> r, KameraMotoru.Girdi q, int i)
    {
        var c = new double[] { q.x, q.y, q.z, q.yaw, q.pitch, q.omuz, q.uzak, q.gec, q.geri, q.comel, q.surun, q.acele, q.taban, q.hava, q.havaUzak }; kamKare++; bool kotu = false; for (int j = 0; j < 15; j++) { double f = j == 3 ? Math.Abs(HM.Sar(c[3] - D(r[3]))) : Math.Abs(c[j] - D(r[j])); kamEn = Math.Max(kamEn, f); if (f > 1e-4) { if (!kotu && kamHata < 6) Console.WriteLine($"    kamera kare {i}: {KAD[j]} C# {c[j]:F5} web {D(r[j]):F5}"); kotu = true; } } if (kotu) kamHata++;
    }

    static int zipKare, zipHata; static double zipEn;
    static void Zipla(List<object> K, double no)
    {
        ZiplamaEvresi Z = null; int say = 0; double bek = 0; bool once = false; foreach (var k in K)
        {
            var q = L(k); if (q[1] == null) { Z = null; once = true; continue; } if (once) { once = false; continue; } /* yatmanın bittiği karede web zipKare'yi çağırmaz (aliSade.js yatKare true) */ if (Z == null) { if ((int)D(q[9]) != 0) continue; Z = new ZiplamaEvresi(); }
            Z.Kare(D(q[15]), D(q[1]), double.NaN, D(q[2]), D(q[3]), D(q[4]), D(q[5]) != 0, D(q[6]), D(q[7]), D(q[8])); zipKare++; double f = Math.Max(Math.Abs((int)Z.hal - D(q[9])), Z.hal == ZiplaHali.Ucus ? Math.Max(Math.Max(Math.Abs(Z.p - D(q[10])), Math.Abs(Z.kf - D(q[11]))), Math.Abs(Z.dus - D(q[12]))) : 0);
            if (Z.hal == ZiplaHali.Inis && Z.inis != (string)q[13]) f = 9; if (Z.hal == ZiplaHali.Yok && (int)D(q[9]) == 3) { bek += D(q[15]); if (bek <= .11) f = 0; } else bek = 0; /* web poz hızını sınırlarken bitmiş inişi (ağırlığı 0) en çok .1 sn açık tutar (aliZip.js Z.hizli); Unity'de bu işi PozAtalet yapar */ if (f > zipEn) zipEn = f; if (f > 1e-4) { zipHata++; if (say++ < 1) Console.WriteLine($"    zıplama {no} kare {D(q[0])}: hal C# {Z.hal} web {q[9]} p {Z.p:F4}/{D(q[10]):F4} kf {Z.kf:F4}/{D(q[11]):F4} düşüş {Z.dus:F4}/{D(q[12]):F4} iniş {Z.inis}/{q[13]}"); Z = null; }
        }
    }

    static void Tablo(string ad, List<object> K, Func<List<object>, double[]> f, double tol = 1e-6)
    {
        double en = 0; int ilk = -1; for (int i = 0; i < K.Count; i++) { var q = L(K[i]); var c = f(q); var r = L(q[q.Count - 1]); for (int j = 0; j < c.Length; j++) { double d = Math.Abs(c[j] - (r[j] is bool b ? b ? 1 : 0 : D(r[j]))); if (d > en) en = d; if (d > tol && ilk < 0) { ilk = i; Console.WriteLine($"    {ad} kare {i} sütun {j}: C# {c[j]:F6} web {D(r[j]):F6}"); } } }
        Bak(ad, ilk < 0, $"{K.Count} kare, en büyük fark {en:E1}");
    }

    static int Main(string[] a)
    { HareketHizi.Web = true; /* web ile birebir ölçülür */
        var O = SCJson.O(SCJson.Parse(File.ReadAllText(a[0]))); foreach (var s in L(O["yuruyus"])) Yuruyus(SCJson.O(s));
        Bak("kamera takibi (aliKamera)", kamHata == 0, $"{kamKare} kare, en büyük fark {kamEn:E1}, sapan {kamHata}");
        Bak("zıplama evreleri (aliZip)", zipHata == 0, $"{zipKare} kare, en büyük fark {zipEn:E1}, sapan {zipHata}");
        { var C = new CubukMotoru(); Tablo("joystik (cubuk104)", L(O["cubuk"]), q => { var s = L(q[0]); switch ((string)s[0]) { case "d": C.Dugme(B(s[1])); break; case "s": C.Sifirla(); break; default: C.Cek(D(s[1]), D(s[2]), D(s[3]), D(s[4])); break; } return new[] { C.x, C.y, C.L, C.ax, C.ay, C.depar ? 1 : 0, C.kos ? 1 : 0, C.kilit ? 1.0 : 0 }; }); }
        { var J = new JiroskopMotoru(); double en = 0; int n = 0; foreach (var k in L(O["jiro"])) { var q = L(k); if (B(q[0])) J.Sifirla(); var w = L(q[3]); var g = q[4] == null ? null : L(q[4]); J.Adim(D(w[0]), D(w[1]), D(w[2]), g != null, g != null ? D(g[0]) : 0, g != null ? D(g[1]) : 0, g != null ? D(g[2]) : 0, (int)D(q[1]), D(q[2])); en = Math.Max(en, Math.Max(Math.Abs(J.yaw - D(q[5])), Math.Abs(J.pitch - D(q[6])))); n++; } Bak("jiroskop", en < 1e-6, $"{n} ölçüm, en büyük fark {en:E1}"); }
        { HavaHareketi H = null; HavaDurusu h = null; Tablo("serbest düşüş ve paraşüt (havaSur, havaDurum)", L(O["hava"]), q => { var s = L(q[0]); if (B(s[0])) { H = new HavaHareketi(); h = new HavaDurusu(); } bool p = B(s[6]); double dt = D(s[7]); H.Sur(D(s[1]), D(s[2]), D(s[3]), D(s[4]), D(s[5]), p, dt); h.Kare(HM.Boy(H.vx, H.vz), H.vy, D(s[1]) * 8, p, H.fren, p ? H.yon : double.NaN, dt); return new[] { H.vx, H.vz, H.vy, H.k, H.kd, H.fren, H.yon, H.y, h.dal, h.il, h.fr, h.yan, h.par, h.ac, h.x, h.z }; }); }
        { var W = SCJson.O(O["kamera"]); var k = new Kam(); foreach (var b in L(W["kutu"])) k.k.Add(Kutu(L(b))); var K = new KameraMotoru(k); var p = new HareketGovde(); var g = new KameraMotoru.Girdi(); Tablo("üçüncü şahıs kamerası (kamera105)", L(W["kare"]), q => { var s = L(q[0]); int o = (int)D(s[1]); if ((o & 4) != 0) K.tut = true; if ((o & 1) != 0) K.Birak(); if (K.tut) K.SerbestBak(D(s[2]) * 3, D(s[3]), p.pitch); else KameraMotoru.Bak(p, D(s[2]), D(s[3])); g.x = D(s[4]); g.y = 0; g.z = D(s[5]); g.omuz = D(s[6]); g.uzak = D(s[7]); g.gec = D(s[8]); g.geri = D(s[9]); g.comel = D(s[10]); g.surun = D(s[11]); g.yat = B(s[12]); g.hava = D(s[13]); g.havaUzak = 4.5; g.acele = D(s[14]); g.yaw = p.yaw; g.pitch = p.pitch; K.Kare(g, D(s[0])); return new[] { K.poz.x, K.poz.y, K.poz.z, K.asil.x, K.asil.y, K.asil.z, K.yaw, K.pitch, K.gizli ? 1.0 : 0 }; }); }
        { UstGovde U = null; double en = 0; int n = 0; var kare = L(O["ust"]); var tek = new UstGovde(); foreach (var k in kare) { var q = L(k); var s = L(q[0]); if (B(s[0])) { tek.Sifirla(); } U = tek; int v = (int)D(s[14]); if (v >= 0) U.Vurul((VurusYonu)v, D(s[15])); U.Kare(D(s[2]), new UstGovde.Girdi { sinif = (SilahSinifi)(int)D(s[1]), pitch = D(s[3]), egil = D(s[4]), ads = B(s[5]), kapali = B(s[6]), ben = B(s[7]), dep = D(s[8]), com = D(s[9]), yat = D(s[10]), nis = D(s[11]), el = D(s[12]), atis = B(s[13]) }); var r = L(q[1]); var c = new[] { U.gov, U.sil, U.bas, U.yan, U.donus, U.oneri, U.geri, U.kalk, Math.Abs(U.yana), U.egri, U.kalca, U.Ads }; for (int j = 0; j < 12; j++) { double d = Math.Abs(c[j] - (j == 8 ? Math.Abs(D(r[j])) : D(r[j]))); if (d > 1e-6 && en <= 1e-6) Console.WriteLine($"    üst gövde kare {n} sütun {j}: {c[j]:F6} web {D(r[j]):F6}"); en = Math.Max(en, d); } n++; } Bak("üst gövde (aliUst)", en < 1e-6, $"{n} kare, en büyük fark {en:E1}"); }
        { int n = 0, iyi = 0; var kal = new HashSet<string> { "joy" }; foreach (var k in L(O["dugme"])) { var q = L(k); string kod = (string)q[0]; var W = SCJson.O(q[1]); var c = AyarKodu.DugmeOku(kod, null); var c1 = AyarKodu.DugmeOku(" " + kod.Insert(12, "\n ") + " ", kal); n++; bool t = c != null && c1 != null && c.Count == W.Count; if (t) { var dz = new List<KeyValuePair<string, AyarKodu.Yer>>(); foreach (var e in c) dz.Add(e); t = AyarKodu.DugmeKodu(dz) == kod; foreach (var e in W) { var w = SCJson.O(e.Value); var y = c1[e.Key]; var x = L(w["x"]); var z = L(w["y"]); t &= (string)x[0] == y.kx.ToString() && D(x[1]) == y.x && (string)z[0] == y.ky.ToString() && D(z[1]) == y.y && D(w["s"]) == y.s && D(w["a"]) == y.a && (w.ContainsKey("g") == y.g); } } if (t) iyi++; } Bak("düğme düzeni kodu SCB1 (iki yönlü)", iyi == n, $"{iyi}/{n}"); }
        { int n = 0, iyi = 0; foreach (var k in L(O["hassas"])) { var q = L(k); string kod = (string)q[0]; var W = SCJson.O(q[1]); var h = AyarKodu.HassasOku(kod); n++; bool t = h != null && AyarKodu.HassasKodu(h) == kod && h.dikey == D(W["vertMul"]) && h.ters == B(W["invert"]) && h.jiroTersX == B(W["gyroInvX"]); if (t) { var sx = SCJson.O(W["sx"]); var gx = SCJson.O(W["gx"]); for (int i = 0; i < 12; i++) { object v = sx[AyarKodu.SX[i]]; if (v is List<object> l) t &= D(l[0]) == h.sx[i, 0] && D(l[1]) == h.sx[i, 1]; else t &= D(v) == h.sx[i, 0]; } for (int i = 0; i < 10; i++) t &= D(gx[AyarKodu.GX[i]]) == h.gx[i]; t &= AyarKodu.HassasOku(kod.Substring(0, kod.Length - 1) + (kod.EndsWith("A") ? "Q" : "A")) == null; } if (t) iyi++; } Bak("hassasiyet kodu SCH1 (iki yönlü, bozuk kod reddi)", iyi == n, $"{iyi}/{n}"); }
        Istekler(); Console.WriteLine(hata == 0 ? "SONUÇ: hepsi geçti" : "SONUÇ: " + hata + " hata"); return hata == 0 ? 0 : 1;
    }

    // oyuncunun özel istekleri: duruş joystickle ve deparla değişmez
    static void Istekler()
    {
        var w = new KutuDunyasi(); var g = new HareketGovde(); var M = new OyuncuMantigi(w, new Olay(), g); double t = 10; OyuncuGirdi G = default; void Kos(double s, Action once = null) { for (double u = 0; u < s; u += 1 / 60.0) { t += 1 / 60.0; if (once != null) once(); M.Kare(1 / 60.0, t, G); } }
        M.Sifirla(0, 0, 0, 0); G.bos = true; M.DurusDugmesi(1); Kos(.4); bool hep = true; double enHiz = 0; for (int i = 0; i < 12; i++) { double a = i * HM.PI / 6; G.cubukX = Math.Sin(a); G.cubukY = Math.Cos(a); G.depar = i % 2 == 1; Kos(.5, () => { hep &= g.durus == 1 && M.yuruyus.durus.com > .99; enHiz = Math.Max(enHiz, g.hiz); }); }
        Bak("çömelikken her yöne ve deparla hareket: ayağa kalkmaz", hep && enHiz > 3.2 && enHiz < 3.31, $"en yüksek hız {enHiz:F2} m/sn");
        G = default; G.bos = true; Kos(.5); M.DurusDugmesi(2); Kos(1.2); G.cubukY = 1; Kos(1.5); double yav = g.hiz; G.depar = true; hep = true; Kos(1.5, () => hep &= g.durus == 2 && M.yuruyus.durus.Yerdelik > .99); Bak("sürünürken depar: yerde kalır, hızlanır", hep && g.hiz > yav * 1.4, $"{yav:F2} → {g.hiz:F2} m/sn");
        G = default; G.bos = true; Kos(1); M.DurusDugmesi(2); Kos(1.5); G.cubukY = 1; G.depar = true; Kos(1); double ust = 0, son = g.hiz; Bak("ayakta depar", g.durus == 0 && Math.Abs(g.hiz - 26.5 / 3.6) < .02, $"{g.hiz * 3.6:F1} km/sa"); M.Zipla(); Kos(1.2, () => ust = Math.Max(ust, g.pos.y)); Bak("koşarken zıplama: yükselir, iner, koşu sürer", ust > .8 && ust < 1.1 && g.yerde && g.hiz > son * .95, $"{ust:F2} m");
        G = default; G.bos = true; Kos(.5); w.Ekle(new HareketKutu { x0 = g.pos.x - 2, x1 = g.pos.x + 2, z0 = g.pos.z - 1, z1 = g.pos.z + 1, y0 = 1.3, h = 1.5 }); M.DurusYap(1); string il = null; M.Ileti += s => il = s; Kos(.4); M.DurusYap(0); Bak("alçak tavan altında ayağa kalkılmaz", g.durus == 1 && il != null, il ?? "ileti yok");
        // duvara dayanıp bakışı yavaşça çeviren oyuncu: kayma yönü döner dönmez öbür yana kayar, takılmaz (titreme önleyici onu tutmamalı)
        { HareketHizi.Web = false; double enG = 0; string nere = ""; foreach (int fps in new[] { 24, 30, 60, 120 }) foreach (int dr in new[] { 0, 1, 2 }) foreach (double w0 in new[] { .08, .25, .8, 2.5 })
        {
            var W = new KutuDunyasi(); W.Ekle(new HareketKutu { x0 = -60, x1 = 60, z0 = -2, z1 = -1, y0 = double.NaN, h = 5 }); var q = new HareketGovde(); var N = new OyuncuMantigi(W, new Olay(), q); N.Sifirla(0, 0, 0, .5); double dt = 1.0 / fps, s = 10, gec = 0; if (dr > 0) N.DurusYap(dr); var I = new OyuncuGirdi { cubukY = 1, bos = true };
            for (double u = 0; u < 2; u += dt) N.Kare(dt, s += dt, I); while (q.yaw > -.5) { double ox = q.pos.x; q.yaw -= w0 * dt; N.Kare(dt, s += dt, I); double hx = (q.pos.x - ox) / dt, is_ = -Math.Sin(q.yaw) * q.hiz; if (q.yaw < -.03 && hx < .2 * is_) gec += dt; } if (gec > enG) { enG = gec; nere = $"{fps} kare/sn duruş {dr} dönüş {w0}"; }
        } Bak("duvarda bakışı çevirince kayma yönü hemen döner", enG < .35, $"en geç {enG:F2} sn ({nere})"); }
        { var Y = new YurumeEvresi(); double yol = 0, cev = 0, e0 = 0; for (int i = 0; i < 600; i++) { Y.Kare(1 / 60.0, 6.9444, 0, 0, false, false); yol += 6.9444 / 60; double d = Y.evre - e0; e0 = Y.evre; cev += d < 0 ? d + 1 : d; } Bak("adım evresi gövdenin yoluyla yürür (ayak kaymaz)", Math.Abs(yol / cev - 6.9444 * .4535) < .02, $"çevrim başına {yol / cev:F3} m, klip {6.9444 * .4535:F3} m"); }
        { var T = new DonusTakibi(); double psi = 0; T.Sifirla(0); double enB = 0; int say = 0; for (int i = 0; i < 180; i++) { if (i < 24) psi += HM.PI / 2 / 24; T.Kare(1 / 60.0, psi, true, false); enB = Math.Max(enB, Math.Abs(T.bir)); say = T.sayac; } Bak("yerinde 90° dönüş: bacaklar geride kalır, adımla yetişir", enB > .4 && Math.Abs(T.bir) < .02 && !T.Var, $"en çok {enB * 57.3:F0}°, son {T.bir * 57.3:F1}°, {say} adım klibi"); }
        var h = new Hassasiyet(); Bak("dürbün başına hassasiyet", Math.Abs(h.Simdi(false, true, "x4", false, false, .25) - .18) < 1e-9 && Math.Abs(h.Simdi(false, false, "x4", true, true, 1) - .91) < 1e-9, "4x " + h.Simdi(false, true, "x4", false, false, .25)); Bak("görüş açısı", Math.Abs(Gorus.TabanFov(false, 80, 90) - 50.5) < .1, Gorus.TabanFov(false, 80, 90).ToString("F2") + "°");
    }
}
