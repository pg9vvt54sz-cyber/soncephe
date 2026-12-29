// Ağ istemcisinin web ile sayısal karşılaştırması. node ag_sayi.cjs <web150> x.json; mantik_calistir.py AgSayi.cs x.json (hepsi: ag_testi.sh sayi)
using System;
using System.IO;
using SonCephe.Web.Ag;

static class AgSayi
{
    static int kal;
    static void D(string ad, bool ok, string ek) { if (!ok) kal++; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + ad + " " + ek); }
    static byte[] Hex(string s) { var b = new byte[s.Length / 2]; for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(s.Substring(i * 2, 2), 16); return b; }
    static float[] F(byte[] b) { var f = new float[b.Length / 4]; Buffer.BlockCopy(b, 0, f, 0, b.Length); return f; }

    static int Main(string[] a)
    {
        var k = JsonBelge.Coz(File.ReadAllBytes(a[0]), 0, (int)new FileInfo(a[0]).Length).Kok;

        double en = 0; int n = 0;
        foreach (var s in k["ara"])
        {
            var ara = new Ara(); int e = 0; var ek = s["ek"]; var ok = s["ok"];
            for (int i = 0; i < ok.Adet; i++)
            {
                while (e < ek.Adet && ek[e][0].Tam() == i) { var p = ek[e++]; ara.Ekle(p[1].Sayi(), p[2].Sayi(), p[3].Sayi(), p[4].Sayi(), p[5].Sayi(), p[6].Sayi()); }
                var b = ok[i]; bool v = ara.Oku(b[0].Sayi(), b[1].Sayi());
                if (v != (b[2].Tur == JsonTur.Sayi)) { en = 1e9; continue; }
                if (!v) continue;
                n++;
                en = Math.Max(en, Math.Max(Math.Max(Math.Abs(ara.X - b[2].Sayi()), Math.Abs(ara.Y - b[3].Sayi())), Math.Max(Math.Abs(ara.Z - b[4].Sayi()), Math.Abs(ara.R - b[5].Sayi()))));
            }
        }
        D("ara değer (web/ara.js)", en < 1e-6 && n > 1000, n + " kare, en büyük fark " + en.ToString("0.0e0"));

        en = 0; n = 0; int yanlis = 0; Func<double, double, bool> kara = (x, z) => Math.Sin(x / 170) + Math.Cos(z / 210) > -.9;
        foreach (var b in k["bolge"])
        {
            bool ada = b[0].Tam() == 1; double L = ada ? 2000 : 1000;
            var q = new Bolge(ada ? "ada" : "canakkale", (uint)b[1].Uzun(), L, L, b[2].Tam() == 1 ? kara : null).An(b[3].Sayi());
            if (q.Asama != b[4].Tam() || q.Daraliyor != b[5].Evet || q.Belli != b[6].Evet || q.Bitti != b[7].Evet) yanlis++;
            double[] v = { q.X, q.Z, q.R, q.SiradakiX, q.SiradakiZ, q.SiradakiR, q.Kalan, q.Hasar };
            for (int i = 0; i < v.Length; i++) en = Math.Max(en, Math.Abs(v[i] - b[8 + i].Sayi()));
            n++;
        }
        D("güvenli bölge (sunucu/bolge.mjs)", en < 1e-6 && yanlis == 0, n + " an, en büyük fark " + en.ToString("0.0e0") + ", yanlış durum " + yanlis);

        n = 0; yanlis = 0; string ilk = ""; var o = new byte[29];
        foreach (var p in k["paket"])
        {
            var d = new WebDurum
            {
                Ds = p[0].Tam(), Bayrak = p[1].Tam(), X = p[2].Sayi(), Y = p[3].Sayi(), Z = p[4].Sayi(), Yaw = p[5].Sayi(), Pitch = p[6].Sayi(), Leg = p[7].Sayi(), Klip = p[8].Tam(), Silah = p[9].Tam(), Atis = p[10].Tam(),
                SarjorVar = p[11].Evet, Sarjor = p[12].Sayi(), SarjorBos = p[13].Evet, Arac = p[14].Tam(), SurHiz = p[15].Sayi(), Durbun = p[16].Tam(), Bomba = p[17].Evet, Lean = p[18].Tam(), Ek = p[19].Evet, Pilot = p[19].Evet,
                Pi = p[20].Sayi(), Ro = p[21].Sayi(), KuleYaw = p[22].Sayi(), KulePitch = p[23].Sayi(), Rot = p[24].Sayi(), Hiz = p[25].Sayi()
            };
            int u = MacPaket.Yaz(o, d); string h = BitConverter.ToString(o, 0, u).Replace("-", "").ToLowerInvariant();
            if (h != p[26].Metin()) { yanlis++; if (ilk == "") ilk = "\n  beklenen " + p[26].Metin() + "\n  çıkan    " + h; }
            n++;
        }
        D("konum paketi bayt bayt (web/mac.js gonder)", yanlis == 0 && n > 100, n + " paket, farklı " + yanlis + ilk);

        yanlis = 0; n = 0; en = 0; var kd = new SesKodek(); var cz = new float[2000]; ilk = "";
        foreach (var s in k["ses"])
        {
            var f = F(Hex(s["f"].Metin())); var c = new byte[4 + f.Length / 2]; kd.Kodla(f, 0, c, 0);
            string h = BitConverter.ToString(c).Replace("-", "").ToLowerInvariant(); if (h != s["o"].Metin()) { yanlis++; if (ilk == "") ilk = "\n" + h.Substring(0, 60) + "\n" + s["o"].Metin().Substring(0, 60); }
            var b = F(Hex(s["c"].Metin())); int m = SesKodek.Coz(Hex(s["o"].Metin()), 0, c.Length, cz); if (m != b.Length) yanlis++;
            for (int i = 0; i < b.Length; i++) en = Math.Max(en, Math.Abs(b[i] - cz[i]));
            n++;
        }
        D("ses ADPCM (web/ses.js)", yanlis == 0 && en == 0, n + " paket, farklı " + yanlis + ", çözme farkı " + en + ilk);

        yanlis = 0;
        var kl = k["klip"]; if (kl.Adet != AgTablo.Klip.Length) yanlis++; else for (int i = 0; i < kl.Adet; i++) if (kl[i].Metin() != AgTablo.KlipAdi(i)) yanlis++;
        var sl = k["silah"]; if (sl.Adet != AgTablo.Silah.Length) yanlis++; else for (int i = 0; i < sl.Adet; i++) if (sl[i].Metin() != AgTablo.SilahAdi(i)) yanlis++;
        D("hareket ve silah tabloları", yanlis == 0, kl.Adet + " klip, " + sl.Adet + " silah");
        Console.WriteLine(kal == 0 ? "SONUÇ: sayısal karşılaştırma temiz" : "SONUÇ: " + kal + " KALDI");
        return kal == 0 ? 0 : 1;
    }
}
