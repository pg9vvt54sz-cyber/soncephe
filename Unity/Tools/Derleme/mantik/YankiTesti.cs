using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

/// <summary>Yankı süzgeci: hoparlör sesi oda yankısı, gecikme ve hoparlör bozmasıyla mikrofona girer; yalnız yankı, yalnız konuşma ve ikisi birden ölçülür.</summary>
static class YankiTesti
{
    static int gecti, kaldi; static void D(string ad, bool t, object x) { if (t) gecti++; else kaldi++; Console.WriteLine((t ? "  ✓ " : "  ✗ ") + ad + ": " + x); }
    // konuşmaya benzer ses: titreşim darbeleri, üç tını, hece ve sus aralıkları
    static float[] Konusma(int n, int tohum, double f0, float g)
    {
        var r = new Random(tohum); var o = new float[n]; double faz = 0; double[] y1 = new double[3], y2 = new double[3], F = { 500, 1500, 2500 }; int hece = 0; double gen = 0, hed = 0, seslilik = 1;
        for (int i = 0; i < n; i++)
        {
            if (--hece <= 0) { hece = 1600 + r.Next(2800); hed = r.NextDouble() < .25 ? 0 : .4 + .6 * r.NextDouble(); F[0] = 300 + 500 * r.NextDouble(); F[1] = 900 + 1200 * r.NextDouble(); F[2] = 2300 + 800 * r.NextDouble(); seslilik = r.NextDouble() < .8 ? 1 : 0; }
            gen += (hed - gen) * .003; faz += f0 * (1 + .1 * Math.Sin(i / 5000.0)) / 16000; double x = 0; if (faz >= 1) { faz -= 1; x = seslilik * 9; } x += (r.NextDouble() - .5) * (seslilik > 0 ? .25 : 1.6); double t = 0;
            for (int k = 0; k < 3; k++) { double q = Math.Exp(-Math.PI * (80 + 40 * k) / 16000), v = x * (1 - q) + 2 * q * Math.Cos(2 * Math.PI * F[k] / 16000) * y1[k] - q * q * y2[k]; y2[k] = y1[k]; y1[k] = v; t += v / (1 + k * .7); }
            o[i] = (float)(t * gen * g);
        }
        return o;
    }
    static void Silah(float[] o, int tohum) { var r = new Random(tohum); for (int i = 4000; i < o.Length - 16000; i += r.Next(9000, 40000)) for (int s = 0; s < r.Next(1, 8); s++) for (int k = 0; k < 6000 && i + s * 2000 + k < o.Length; k++) o[i + s * 2000 + k] += (float)((r.NextDouble() - .5) * 1.1 * Math.Exp(-k / 900.0)); }
    static float[] Oda(float[] x, int gecikme, double rt, float g, int tohum, bool boz)
    {
        var r = new Random(tohum); int L = (int)(rt * 16000); var h = new float[L]; for (int i = 0; i < L; i++) h[i] = (float)((r.NextDouble() - .5) * Math.Exp(-6.9 * i / L) * .22); h[0] = 1; var y = new float[x.Length];
        for (int i = 0; i < x.Length; i++) { float v = x[i]; if (boz) v = (float)Math.Tanh(v * 1.6) / 1.6f; if (v == 0) continue; for (int k = 0, j = i + gecikme; k < L && j < y.Length; k++, j++) y[j] += v * h[k] * g; } return y;
    }
    static double Guc(float[] a, int b, int s) { double e = 0; for (int i = b; i < s; i++) e += a[i] * a[i]; return Math.Sqrt(e / (s - b)); }
    static double Db(double a, double b) => 20 * Math.Log10((a + 1e-9) / (b + 1e-9));

    static void Dene(string ad, int gecikme, double rt, float g, bool boz, int titreme, YankiHatti hat = null, bool ikinci = false)
    {
        const int S = 16000, T = 24 * S; var uzak = Konusma(T, 5, 118, .5f); Silah(uzak, 9); for (int i = 0; i < T; i++) uzak[i] = Math.Max(-1, Math.Min(1, uzak[i])); for (int i = 16 * S; i < 18 * S; i++) uzak[i] = 0; // 16–18: hoparlör sessiz
        var yakin = Konusma(T, 77, 190, .42f); for (int i = 0; i < 10 * S && !ikinci; i++) yakin[i] = 0; for (int i = 21 * S; i < T; i++) yakin[i] = 0; var y = Oda(uzak, gecikme, rt, g, 3, boz); var r = new Random(1); var mik = new float[T]; for (int i = 0; i < T; i++) mik[i] = Math.Max(-1, Math.Min(1, y[i] + yakin[i] + (float)(r.NextDouble() - .5) * .002f));
        // gerçek düzen: ses iş parçacığı 48 kHz çift kanal 1024'lük, mikrofon kare kare
        hat ??= new YankiHatti(); HoparlorKaydi.Acik = true; hat.Basla(); var cik = new List<float>(T); int gond = 0, gondYanki = 0; var kod = new SesKodek(); int mi = 0; double ses = 0; int ui = 0; var tam = new float[2048]; double dt; var sure = System.Diagnostics.Stopwatch.StartNew();
        while (mi < T - 1600)
        {
            dt = (16 + r.Next(0, titreme)) / 1000.0; ses += dt; while ((ui + 1024) / 48000.0 <= ses && ui + 1024 < T * 3) { for (int i = 0; i < 1024; i++) tam[i * 2] = tam[i * 2 + 1] = uzak[(ui + i) / 3]; HoparlorKaydi.Yaz(tam, 2, 48000); ui += 1024; }
            int son = Math.Min(T, (int)(ses * S)); for (; mi < son; mi++) hat.Ekle(mik[mi]); hat.Isle(p => { double t = cik.Count / (double)S; bool k = kod.Konusuyor(p, 0); if (k && t > 4 && t < 10) gondYanki++; if (k) gond++; cik.AddRange(p); });
        }
        sure.Stop(); while (cik.Count < T) cik.Add(0); var c = cik.ToArray(); Console.WriteLine(ad + $"  ({sure.ElapsedMilliseconds / 24.0:0.0} ms/sn işlem)");
        if (ikinci) { double b = Ben(yakin, c, S, 4 * S); D("ikinci açılış: ilk saniyelerde konuşma seçilir", b > .5, $"benzerlik {b:0.00} · süzgeçsiz {Ben(yakin, mik, S, 4 * S):0.00}"); return; }
        double ilk = Db(Guc(c, 1 * S, 4 * S), Guc(mik, 1 * S, 4 * S)), sonra = Db(Guc(c, 4 * S, 10 * S), Guc(mik, 4 * S, 10 * S)), bitis = Db(Guc(c, (int)(21.6 * S), 23 * S), Guc(mik, (int)(21.6 * S), 23 * S));
        if (g > .01f) { D("yalnız yankı, ilk saniyeler", ilk < -18, $"{ilk:0.0} dB"); D("yalnız yankı", sonra < -28, $"{sonra:0.0} dB"); D("konuşma bitince yankı", bitis < -25, $"{bitis:0.0} dB"); } D("yankıyla gönderilen parça", gondYanki <= 8, gondYanki + " / 150");
        double tek = Ben(yakin, c, 16 * S + 2000, 18 * S), cift = Ben(yakin, c, 10 * S, 16 * S), cift2 = Ben(yakin, c, 18 * S, 21 * S); D("yalnız konuşma korunur", tek > .9, $"benzerlik {tek:0.00}"); D("ikisi birden: konuşma duyulur", cift > .55 && cift2 > .55, $"benzerlik {cift:0.00} {cift2:0.00} · süzgeçsiz {Ben(yakin, mik, 10 * S, 16 * S):0.00}");
        double sev = Db(Guc(c, 16 * S + 2000, 18 * S), Guc(yakin, 16 * S + 2000, 18 * S)); D("konuşmanın düzeyi", Math.Abs(sev) < 3, $"{sev:0.0} dB");
    }
    // kısa dönem enerji zarflarının (8 bölge) bağıntısı: konuşma ne kadar anlaşılır kaldı
    static double Ben(float[] a, float[] b, int bas, int son)
    {
        double en = -1; for (int k = 0; k <= 800; k += 32) { double ab = 0, aa = 0, bb = 0; for (int q = 0; q < 8; q++) { double f = 250 * Math.Pow(1.4, q); var A = Zarf(a, bas, son, f); var Z = Zarf(b, bas + k, Math.Min(b.Length, son + k), f); for (int i = 0; i < Math.Min(A.Length, Z.Length); i++) { ab += A[i] * Z[i]; aa += A[i] * A[i]; bb += Z[i] * Z[i]; } } en = Math.Max(en, ab / Math.Sqrt(aa * bb + 1e-12)); } return en;
    }
    static double[] Zarf(float[] x, int b, int s, double f) { const int P = 320; var o = new double[(s - b) / P]; double w = 2 * Math.PI * f / 16000, c = 2 * Math.Cos(w); for (int i = 0; i < o.Length; i++) { double p = 0, q = 0; for (int k = 0; k < P; k++) { double v = x[b + i * P + k] + c * p - q; q = p; p = v; } o[i] = Math.Sqrt(Math.Max(0, p * p + q * q - c * p * q)); } return o; }

    static int Main()
    {
        Dene("iPhone hoparlörü (90 ms, küçük oda)", 1440, .18, .5f, false, 10); var h = new YankiHatti(); Dene("Android hoparlörü (220 ms, bozuk ses, büyük oda)", 3520, .3, .8f, true, 40, h); Dene("aynı telefonda mikrofon kapanıp açılınca", 3900, .3, .8f, true, 40, h, true); Dene("kulaklık (sızıntı yok)", 1440, .05, .0005f, false, 10);
        {   // ses kapısı: insan sesi geçer, ayak sesi ve silah geçmez
            Console.WriteLine("ses kapısı"); var rk = new Random(9); float[] Uret(int n, Func<int, double> f) { var o = new float[n]; for (int i = 0; i < n; i++) o[i] = (float)f(i); return o; }
            int Say(float[] v) { var k = new SesKapisi(); int c = 0; var p = new float[640]; for (int i = 0; i + 640 <= v.Length; i += 640) { Array.Copy(v, i, p, 0, 640); k.Ver(p, _ => c++); } return c; }
            double f1 = 0; var adim = Uret(160000, i => { int t = i % 5600; double g = Math.Exp(-t / 420.0); f1 += (rk.NextDouble() - .5 - f1) * .4; return g * (f1 * .5 + .18 * Math.Sin(2 * Math.PI * 85 * t / 16000)) + (rk.NextDouble() - .5) * .002; }); int a1 = Say(adim); D("ayak sesi gönderilmez", a1 == 0, a1 + " / 250");
            var ates = Uret(160000, i => { int t = i % 1600; return i % 24000 > 8000 ? 0 : (rk.NextDouble() - .5) * 1.6 * Math.Exp(-t / 500.0); }); int a2 = Say(ates); D("silah sesi gönderilmez", a2 == 0, a2 + " / 250");
            foreach (double hz in new[] { 95.0, 140, 220, 330 }) { double y1 = 0, y2 = 0, faz = 0; var ben = Uret(160000, i => { bool ac = i % 32000 < 20000; faz += hz * (1 + .04 * Math.Sin(i / 2400.0)) / 16000; double x = 0; if (faz >= 1) { faz -= 1; x = ac ? .5 : 0; } double y = x + 1.72 * y1 - .81 * y2; y2 = y1; y1 = y; return y * .2 + (rk.NextDouble() - .5) * .004; }); int b = Say(ben); D("konuşma gönderilir, susunca kesilir (" + hz + " Hz)", b >= 156 && b <= 225, b + " / 250"); }
        }
        Console.WriteLine($"{gecti} geçti, {kaldi} kaldı"); return kaldi == 0 ? 0 : 1;
    }
}
