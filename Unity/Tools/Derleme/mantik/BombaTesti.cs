// Bomba hasarının sınaması: gerçek geliştirme sunucusu, gerçek istemciler, bozuk hat. Beklenen hasar burada, sunucudan bağımsız hesaplanır
// (yarıçap 8 m, 120 × (1 − d/8)^1,2, yelek yarısını emer, görüş engelleri ham kutu ve arazi verisinden) ve sunucunun verdiğiyle karşılaştırılır.
//   ag_testi.sh bomba [neden|mesafe|eski] [harita,harita…]   AG_TEKRAR: her durumun tekrarı (5), AG_ESKI: eski senaryonun koşu sayısı (12)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SonCephe.Web;
using SonCephe.Web.Ag;
using UnityEngine;
using static T;

static class BombaTesti
{
    static readonly System.Random R = new System.Random(int.TryParse(Environment.GetEnvironmentVariable("AG_TOHUM"), out int t) ? t : Environment.TickCount);
    static int Tekrar => int.TryParse(Environment.GetEnvironmentVariable("AG_TEKRAR"), out int n) ? n : 5;
    static int patlama;

    static int Main(string[] a) => Kos(a, Hepsi, 120);
    static async Task Hepsi(string[] a)
    {
        string ne = a.Length > 4 ? a[4] : "hepsi"; var H = (a.Length > 5 ? a[5] : "ambar,arena,canakkale,ada").Split(',');
        if (ne == "neden" || ne == "hepsi") await Neden();
        if (ne == "mesafe" || ne == "hepsi") await Task.WhenAll(H.Select(Harita));
        if (ne == "eski" || ne == "hepsi") await Eski();
        Not($"toplam patlama: {patlama}");
    }

    // ---------------------------------------------------------------- beklenen hasar
    struct Beklenen { public float Ham, Can, Yelek; public double Uzaklik; public bool Gorus; }
    /// <param name="p">Patlama yeri, web ekseni.</param>
    static async Task<Beklenen> Hesap(long mi, double px, double py, double pz, double x, double y, double z, int durus, float yelek)
    {
        var o = new Beklenen(); double dx = x - px, dy = y + 1 - (py + .6), dz = z - pz; o.Uzaklik = Math.Sqrt(dx * dx + dy * dy + dz * dz);
        if (o.Uzaklik > 8) return o;
        o.Gorus = await Gorur(mi, px, py + .6, pz, x, y + (durus == 2 ? .4 : 1), z); if (!o.Gorus) return o;
        o.Ham = (float)(120 * Math.Pow(1 - o.Uzaklik / 8, 1.2)); o.Yelek = Mathf.Min(yelek, o.Ham / 2); o.Can = o.Ham - o.Yelek; return o;
    }
    /// <summary>İki nokta arasında kutu ya da arazi var mı. Son 30 cm sayılmaz (hedefin kendi gövdesi).</summary>
    static async Task<bool> Gorur(long mi, double ax, double ay, double az, double bx, double by, double bz)
    {
        double dx = bx - ax, dy = by - ay, dz = bz - az, L = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (L < .01) return true; double son = (L - .3) / L; if (son <= 0) return true;
        var k = await Denetim.Mac("kutu", mi, $"\"x\":{Denetim.S((ax + bx) / 2)},\"z\":{Denetim.S((az + bz) / 2)},\"r\":{Denetim.S(L / 2 + 1)}");
        foreach (var q in k["L"])
        {
            if (q[6].Sayi() == 2) continue; double t0 = 0, t1 = 1; bool ok = true; double[] o = { ax, az, ay }, d = { dx, dz, dy };
            for (int i = 0; i < 3 && ok; i++) { double a = q[i * 2].Sayi(), b = q[i * 2 + 1].Sayi(); if (Math.Abs(d[i]) < 1e-9) { ok = o[i] >= a && o[i] <= b; continue; } double u = (a - o[i]) / d[i], v = (b - o[i]) / d[i]; if (u > v) (u, v) = (v, u); t0 = Math.Max(t0, u); t1 = Math.Min(t1, v); ok = t0 <= t1; }
            if (ok && t0 < son) return false;
        }
        const int N = 40; var s = new List<string>(); for (int i = 0; i <= N; i++) { double f = son * i / N; s.Add($"[{Denetim.S(ax + dx * f)},{Denetim.S(az + dz * f)}]"); }
        var y = await Denetim.Mac("taban", mi, "\"L\":[" + string.Join(",", s) + "]"); for (int i = 0; i <= N; i++) if (y["y"][i].Sayi() > ay + dy * son * i / N) return false;
        return true;
    }

    // ---------------------------------------------------------------- bir patlama
    sealed class Kurban { public Oyuncu O; public float Yelek; public int Durus; public string Kim; public bool Hasarsiz; public float Alinan; }
    static readonly string[] KLIP = { "Rifle_Hold", "Crouch_Idle", "Prone_Idle" }, DURUS = { "ayakta", "çömelik", "yatık" };
    static readonly Dictionary<string, (int n, int ok, double enHata, double top)> tablo = new Dictionary<string, (int, int, double, double)>();

    /// <summary>A bombayı atar; patlayınca her kurbanın aldığı hasar beklenenle karşılaştırılır.</summary>
    static async Task<bool> Patlat(string hr, string durum, Oyuncu A, Vector3 yon, Kurban[] K, bool sis = false)
    {
        long mi = A.C.Mac.Baslangic.MacNo; if (patlama % 25 == 0) Not($"{hr} {durum}: {patlama}. patlama"); adim = $"{hr} {durum} {patlama}"; await Hazir(A, 7000); foreach (var k in K) k.O.Klip = KLIP[k.Durus];
        await Task.WhenAll(K.Select(k => k.O.Ayar($"\"hp\":1000,\"zirh\":{Denetim.S(k.Yelek)},\"kor\":-1"))); await A.Ayar("\"esya\":{\"nade\":9,\"sis\":9}"); if (!K.Any(k => k.O == A)) await A.Ayar("\"hp\":1000,\"kor\":-1"); await Denetim.Mac("saat", mi, "\"t\":90,\"en\":300"); await Uyu(260);
        PatlamaOlayi? pt = null; Vector3? ss = null; Action<PatlamaOlayi> f = x => pt = x; Action<Vector3> g = x => ss = x; A.C.Mac.Patladi += f; A.C.Mac.SisAcildi += g; foreach (var k in K) k.Alinan = 0; var dinle = K.Select(k => { Action<CanOlayi> c = x => { if (x.HasarTuru == "patlama") k.Alinan += x.Hasar; }; k.O.C.Mac.CanDegisti += c; return c; }).ToArray();
        long bas = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(); A.C.Mac.BombaAt(A.Yer + Vector3.up * 1.4f, yon, sis); bool geldi = await Bekle(() => sis ? ss != null : pt != null, 7000); await Uyu(sis ? 1500 : 250);
        A.C.Mac.Patladi -= f; A.C.Mac.SisAcildi -= g; for (int i = 0; i < K.Length; i++) K[i].O.C.Mac.CanDegisti -= dinle[i];
        if (!geldi) { D($"{hr}: {durum}", false, sis ? "sis açılmadı" : "patlama gelmedi"); return false; }
        bool hep = true; var iz = await Denetim.Iste("iz", $"{{\"iz\":\"patla\",\"mi\":{mi},\"bas\":{bas}}}"); JsonDeger P = default; bool baska = false; foreach (var q in iz["L"]) if (q["by"].Tam() == A.C.Mac.Ben && !P.Var) P = q; else if (q["en"].Sayi() > 0) foreach (var u in q["L"]) if (u["d"].Sayi() < q["r"].Sayi() && K.Any(k => k.O.C.Mac.Ben == u["i"].Tam())) baska = true;
        if (sis) { foreach (var k in K) hep &= Say(hr, "sis bombası hasar vermez", k.Alinan == 0 && !P.Var, k.Alinan); if (!hep) D($"{hr}: sis hasar verdi", false); return hep; }
        if (baska || !P.Var) { Not($"{hr}: araya başka patlama girdi, yinelenir"); return await Patlat(hr, durum, A, yon, K, sis); }
        patlama++; double px = P["x"].Sayi(), py = P["y"].Sayi(), pz = P["z"].Sayi(); var pw = WebKoordinat.Nokta(pt.Value.Konum); if (Math.Abs(pw.x - px) > .06 || Math.Abs(pw.y - py) > .06 || Math.Abs(pw.z - pz) > .06) { hep = false; D($"{hr}: patlama yeri istemcide", false, $"{pw} / {px} {py} {pz}"); }
        foreach (var k in K)
        {
            var w = WebKoordinat.Nokta(k.O.Yer); var b = await Hesap(mi, px, py, pz, w.x, w.y, w.z, k.Durus, k.Yelek); float bek = k.Hasarsiz ? 0 : b.Can; double fark = Math.Abs(bek - k.Alinan); bool ok = fark <= 1.2; hep &= ok;
            Say(hr, $"{k.Kim} {durum}", ok, fark); if (!ok) { JsonDeger s = default; foreach (var q in P["L"]) if (q["i"].Tam() == k.O.C.Mac.Ben) s = q; D($"{hr}: {k.Kim} {durum} {DURUS[k.Durus]} yelek {k.Yelek}", false, $"beklenen {bek:0.0}, alınan {k.Alinan:0.0}, uzaklık {b.Uzaklik:0.00}, görüş {b.Gorus}; sunucuda uzaklık {s["d"].Sayi()} görüş {s["g"].Tam()} yer {s["x"].Sayi()} {s["y"].Sayi()} {s["z"].Sayi()} koruma {s["kor"].Sayi()}; kukla {w}; patlama {px:0.00} {py:0.00} {pz:0.00}"); }
        }
        return hep;
    }
    static bool Say(string hr, string ad, bool ok, double hata) { string a = hr + "|" + ad; tablo.TryGetValue(a, out var v); tablo[a] = (v.n + 1, v.ok + (ok ? 1 : 0), Math.Max(v.enHata, hata), v.top + hata); return ok; }

    /// <summary>Kum Kale'de yalnız el sürerken hasar vardır: el bitiyorsa yenisi beklenir. true: yeni ele geçildi, kuklalar yeniden yerleşmeli.</summary>
    static async Task<bool> Hazir(Oyuncu A, int ms)
    {
        if (!A.C.Mac.Baslangic.Arena) return false; var m = await Denetim.Mac("mac", A.C.Mac.Baslangic.MacNo); int el = m["tur"].Tam(); if (A.C.Mac.Arena.Faz == "oyna" && Kalan(A) > ms) return false; await Bekle(() => A.C.Mac.Arena.Faz == "oyna" && Kalan(A) > ms, 40000); return true;
    }
    static readonly Dictionary<Oyuncu, (double son, string faz)> sureler = new Dictionary<Oyuncu, (double, string)>();
    static double Kalan(Oyuncu A) => sureler.TryGetValue(A, out var v) ? v.son - AgSaat.Ms : 0;

    // ---------------------------------------------------------------- mesafeler, duruşlar, yelek, siper, taraflar
    static async Task Harita(string hr)
    {
        var A = await Kisi("Atan" + hr); var F = await Kisi("Dost" + hr); var B = await Kisi("DusB" + hr); var E = await Kisi("DusE" + hr); A.C.Mac.ArenaDegisti += x => sureler[A] = (AgSaat.Ms + x.Kalan * 1000, x.Faz);
        await OdaMaci(hr, "ikili", false, (A, 0), (F, 0), (B, 1), (E, 1)); await Dogdur(A, F, B, E); long mi = A.C.Mac.Baslangic.MacNo;
        if (A.C.Mac.Baslangic.Arena) await Hazir(A, 20000); else await Bekle(() => A.C.Mac.Faz == "savas", 30000);
        double[] MES = { 0, 1, 2, 3, 4, 5, 6, 7.85, 8.1, 10 }; var isler = new List<(double d, int dur, float y)>(); for (int t = 0; t < Tekrar; t++) foreach (double d in MES) for (int s = 0; s < 3; s++) foreach (float y in new[] { 0f, 100f }) isler.Add((d, s, y));
        for (int i = isler.Count - 1; i > 0; i--) { int j = R.Next(i + 1); (isler[i], isler[j]) = (isler[j], isler[i]); }
        double ax = 0, az = 0; int kalanYer = 0; bool dar = hr == "ambar";
        for (int i = 0; i + 1 < isler.Count; i += 2)
        {
            if (await Hazir(A, 9000)) kalanYer = 0;
            var p = isler[i]; var q = isler[i + 1];
            if (kalanYer-- <= 0 || dar) { double r = dar ? Math.Min(4.5, Math.Max(1.2, Math.Min(p.d, q.d) * .5)) : hr == "arena" ? 5 : 10.5; var y = await Denetim.Mac("acik", mi, $"\"r\":{Denetim.S(r)},\"egim\":1.2"); if (y["yok"].Var) y = await Denetim.Mac("acik", mi, "\"r\":1.2,\"egim\":2"); ax = y["x"].Sayi(); az = y["z"].Sayi(); kalanYer = 5; }
            // uzaklık ekseni: hedefin duracağı açık yön aranır (kapalı haritada kutunun içine konmaz)
            double[] a0 = await Yon2(mi, ax, az, p.d, q.d); if (a0 == null) { kalanYer = 0; i -= 2; continue; }
            await A.Koy(ax, az); await B.Koy(ax + Math.Sin(a0[0]) * p.d, az + Math.Cos(a0[0]) * p.d); await E.Koy(ax + Math.Sin(a0[1]) * q.d, az + Math.Cos(a0[1]) * q.d); await F.Koy(ax + Math.Sin(a0[0]) * p.d + .1, az + Math.Cos(a0[0]) * p.d);
            await Patlat(hr, "açıkta", A, Vector3.down, new[] { new Kurban { O = A, Kim = "kendi", Yelek = i % 4 < 2 ? 0 : 100, Durus = i / 2 % 3 }, new Kurban { O = B, Kim = "düşman " + p.d.ToString("0.##") + " m", Durus = p.dur, Yelek = p.y }, new Kurban { O = E, Kim = "düşman " + q.d.ToString("0.##") + " m", Durus = q.dur, Yelek = q.y }, new Kurban { O = F, Kim = "takım arkadaşı", Durus = p.dur, Hasarsiz = true } });
        }
        // duvar arkası: patlama bir yanda, düşman öteki yanda; sonra düşman aynı yana geçer
        for (int i = 0; i < Tekrar * 2; i++)
        {
            await Hazir(A, 14000); var s = await Denetim.Mac("siper", mi); if (s["yok"].Var) { D($"{hr}: siper bulunamadı", false); break; } var a = s["a"]; var b = s["b"];
            await A.Koy(a[0].Sayi(), a[2].Sayi()); await B.Koy(b[0].Sayi(), b[2].Sayi()); await E.Koy(a[0].Sayi(), a[2].Sayi()); await F.Koy(b[0].Sayi(), b[2].Sayi());
            await Patlat(hr, "siper", A, Vector3.down, new[] { new Kurban { O = B, Kim = "düşman, duvar arkası", Durus = i % 3 }, new Kurban { O = E, Kim = "düşman, duvarın aynı yanı", Durus = i % 3 }, new Kurban { O = F, Kim = "takım arkadaşı", Hasarsiz = true } });
        }
        // ileri atış: sekme ve yuvarlanma sunucuda; hasar patlama yerine göre
        for (int i = 0; i < Tekrar * 2; i++)
        {
            await Hazir(A, 14000); var y = await Denetim.Mac("acik", mi, $"\"r\":{(dar ? 1.5 : 5)},\"egim\":1.5"); double x = y["x"].Sayi(), z = y["z"].Sayi(), ac = R.NextDouble() * 6.28, u = 6 + R.NextDouble() * 14; await A.Koy(x, z); var o = await Denetim.Mac("acik", mi, "\"r\":0.8,\"egim\":2");
            var h = await Yakin(mi, x + Math.Sin(ac) * u, z + Math.Cos(ac) * u) ?? new[] { o["x"].Sayi(), o["z"].Sayi() }; await B.Koy(h[0], h[1]); await E.Koy(h[0] + .5, h[1]); await F.Koy(h[0], h[1]); var yn = WebKoordinat.Nokta((float)Math.Sin(ac), -.35f + (float)R.NextDouble() * .5f, (float)Math.Cos(ac));
            await Patlat(hr, "ileri atış", A, yn.normalized, new[] { new Kurban { O = A, Kim = "kendi" }, new Kurban { O = B, Kim = "düşman", Durus = i % 3 }, new Kurban { O = E, Kim = "düşman", Yelek = 100 }, new Kurban { O = F, Kim = "takım arkadaşı", Hasarsiz = true } });
        }
        for (int i = 0; i < Tekrar; i++) { await Hazir(A, 9000); var y = await Denetim.Mac("acik", mi, "\"r\":1.5,\"egim\":2"); double x = y["x"].Sayi(), z = y["z"].Sayi(); await A.Koy(x, z); await B.Koy(x + 1, z); await Patlat(hr, "", A, Vector3.down, new[] { new Kurban { O = A }, new Kurban { O = B } }, true); }
        // gerçek can: 100 canla ayağının dibinde patlayan bomba düşürür; Çanakkale ve Karayel'de arkadaşı varken bayılır
        await Hazir(A, 14000); int ol = B.Olum; BayilmaOlayi? by = null; B.C.Mac.Bayildi += v => { if (v.Kisi == B.C.Mac.Ben) by = v; }; { var y = await Denetim.Mac("acik", mi, "\"r\":1.5,\"egim\":2"); double x = y["x"].Sayi(), z = y["z"].Sayi(); await A.Koy(x, z); await B.Koy(x, z); await E.Koy(x + 1, z); await A.Ayar("\"hp\":1000,\"esya\":{\"nade\":3}"); await B.Ayar("\"hp\":100,\"zirh\":0,\"kor\":-1"); await E.Ayar("\"hp\":100,\"zirh\":100,\"kor\":-1"); await Uyu(200); A.C.Mac.BombaAt(A.Yer + Vector3.up * 1.4f, Vector3.down, false); await Bekle(() => by != null || B.Olum > ol, 6000); await Uyu(200); D($"{hr}: 100 canla {(A.C.Mac.Baslangic.Arena ? "ölür" : "bayılır")}, yelekli 1 m'de sağ kalır", (A.C.Mac.Baslangic.Arena ? B.Olum > ol : by != null) && E.Can.Can > 20 && E.Can.Can < 70 && E.Can.Zirh < 60, $"düşman bayılma {by != null}, ölüm {B.Olum - ol}; yelekli can {E.Can.Can}, yelek {E.Can.Zirh}"); patlama++; }
        foreach (var k in tablo.Where(k => k.Key.StartsWith(hr + "|")).OrderBy(k => k.Key, StringComparer.Ordinal)) D(k.Key.Replace("|", ": "), k.Value.ok == k.Value.n, $"{k.Value.ok}/{k.Value.n} doğru, en büyük sapma {k.Value.enHata:0.00} can");
        await Bitir(A, F, B, E);
    }
    static async Task<double[]> Yakin(long mi, double x, double z) { for (int i = 0; i < 24; i++) { double a = R.NextDouble() * 6.28, r = i * .25, px = x + Math.Sin(a) * r, pz = z + Math.Cos(a) * r; if (await Bos(mi, px, pz)) return new[] { px, pz }; } return null; }
    /// <summary>Kutuların dışında ve haritanın içinde mi (kendi hesabımız).</summary>
    static async Task<bool> Bos(long mi, double x, double z)
    {
        var y = (await Denetim.Mac("yer", mi, $"\"L\":[[{Denetim.S(x)},{Denetim.S(z)}]]"))["y"][0].Sayi(); var m = await Denetim.Mac("mac", mi); if (Math.Abs(x) > m["X"].Sayi() - 1 || Math.Abs(z) > m["Z"].Sayi() - 1) return false;
        var k = await Denetim.Mac("kutu", mi, $"\"x\":{Denetim.S(x)},\"z\":{Denetim.S(z)},\"r\":0.4"); foreach (var q in k["L"]) if (q[5].Sayi() > y + .1 && q[4].Sayi() < y + 1.7) return false; return true;
    }
    static async Task<double[]> Yon2(long mi, double x, double z, double a, double b)
    {
        double[] o = new double[2]; for (int k = 0; k < 2; k++) { double d = k == 0 ? a : b; bool ok = false; double bas = R.NextDouble() * 6.28; for (int i = 0; i < 12 && !ok; i++) { o[k] = bas + i * .5236; ok = await Bos(mi, x + Math.Sin(o[k]) * d, z + Math.Cos(o[k]) * d); } if (!ok) return null; } return o;
    }

    // ---------------------------------------------------------------- kök neden: yüksekliği bilinmeyen kukla
    /// <summary>Aynı yerde iki kukla: biri yere basar, öteki başlangıç iletisindeki y = 0 ile durur (düzeltilmeden önceki sınama kuklası).</summary>
    static async Task Neden()
    {
        var A = await Kisi("NedenA"); var B = await Kisi("NedenB"); await OdaMaci("canakkale", "ikili", false, (A, 0), (B, 1)); await Dogdur(A, B); long mi = A.C.Mac.Baslangic.MacNo; { var yw = WebKoordinat.Nokta(A.C.Mac.Baslangic.Yerim); var yz = (await Denetim.Mac("yer", mi, $"\"L\":[[{Denetim.S(yw.x)},{Denetim.S(yw.z)}]]"))["y"][0].Sayi(); D("neden: başlangıç yeri yüksekliğiyle gelir", Math.Abs(yz - yw.y) < .1, $"{yw.y:0.00} / zemin {yz:0.00}"); } int altYok = 0, altN = 0, ustYok = 0, ustN = 0, yerYok = 0, yerN = 0;
        for (int i = 0; i < 24; i++)
        {
            JsonDeger y; double h; int den = 0; bool alcak = i % 2 == 0; do { y = await Denetim.Mac("acik", mi, "\"r\":1.5,\"egim\":1.5," + (alcak ? "\"az\":1.8,\"en\":4.8" : "\"az\":6")); h = y["y"].Sayi(); } while (y["yok"].Var && ++den < 20); await A.Koy(y["x"].Sayi(), y["z"].Sayi());
            foreach (bool sifir in new[] { true, false })
            {
                adim = $"neden {i} {sifir}";
                if (sifir) A.Yer.y = 0; else await A.Koy(y["x"].Sayi(), y["z"].Sayi()); // (y = 0'dan 4,2 m'den fazla yükselme sunucuda kabul edilmez: doğrudan yerine konur)
                await A.Ayar("\"hp\":1000,\"zirh\":0,\"kor\":-1,\"esya\":{\"nade\":3}"); await Uyu(700); float al = 0; Action<CanOlayi> f = x => { if (x.HasarTuru == "patlama") al += x.Hasar; }; A.C.Mac.CanDegisti += f; PatlamaOlayi? pt = null; Action<PatlamaOlayi> g = x => { if (Yatay2(x.Konum, A.Yer) < 6) pt = x; }; A.C.Mac.Patladi += g; int dz = A.Duz; long bas = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                A.C.Mac.BombaAt(A.Yer + Vector3.up * 1.4f, Vector3.down, false); await Bekle(() => pt != null, 6000); await Uyu(250); A.C.Mac.CanDegisti -= f; A.C.Mac.Patladi -= g; patlama++; var s = await A.Sunucuda(); if (!sifir)
                {
                    // Yamaçta bomba sekip tepenin ardına gidebilir: beklenen hasar patladığı yere göre bağımsız hesaplanır (arazi ve kutu görüşü dahil)
                    yerN++; var iz = await Denetim.Iste("iz", $"{{\"iz\":\"patla\",\"mi\":{mi},\"bas\":{bas}}}"); bool bulundu = false; foreach (var q in iz["L"]) if (q["by"].Tam() == A.C.Mac.Ben && !bulundu) { bulundu = true; var w = WebKoordinat.Nokta(A.Yer); double px = q["x"].Sayi(), py = q["y"].Sayi(), pz = q["z"].Sayi(); var b = await Hesap(mi, px, py, pz, w.x, w.y, w.z, 0, 0); if (Math.Abs(b.Can - al) > 1.2) yerYok++; if (al < 100) Not($"yamaç: zemin {h:0.00}, bomba ({px - w.x:0.0} {py - w.y:0.0} {pz - w.z:0.0}) m öteye sekti, beklenen {b.Can:0.0}, alınan {al:0.0}"); }
                    if (!bulundu) yerYok++;
                } else if (alcak) { altN++; if (al == 0) altYok++; } else { ustN++; if (al == 0) ustYok++; }
                if (i < 4) Not($"neden: zemin {h:0.00} m, kukla {(sifir ? "y=0" : "yerde")}: sunucuda y {s["y"].Sayi():0.00}, hasar {al:0.0}");
            }
        }
        D("neden: y = 0 kukla, zemin 1,8-4,8 m: hasar YOK (eski sınamanın arızası yeniden üretildi)", altYok == altN, $"{altYok}/{altN}"); D("neden: y = 0 kukla, zemin > 5 m: sunucu yerini düzeltir, hasar var", ustYok == 0, $"hasarsız {ustYok}/{ustN}"); D("neden: yere basan kukla hesaplanan hasarı alır", yerYok == 0, $"{yerN - yerYok}/{yerN}"); await Bitir(A, B);
    }

    // ---------------------------------------------------------------- eski senaryo, arka arkaya
    /// <summary>AgTesti'nin Çanakkale bölümündeki akış: eşleşmeyle maç (50 bot), arkadaş uzaklaşır, bomba ayağın dibinde patlar, arkadaş kaldırır. AG_YUK: işlemciyi meşgul eden iş parçacığı.</summary>
    static float Yatay2(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
    static async Task Eski()
    {
        int N = int.TryParse(Environment.GetEnvironmentVariable("AG_ESKI"), out int n) ? n : 12, yuk = int.TryParse(Environment.GetEnvironmentVariable("AG_YUK"), out int yy) ? yy : 2; bool eskiKukla = Environment.GetEnvironmentVariable("AG_ESKI_KUKLA") == "1", dur = false; for (int i = 0; i < yuk; i++) new System.Threading.Thread(() => { double v = 0; while (!dur) v += Math.Sqrt(v + 1); }) { IsBackground = true, Priority = System.Threading.ThreadPriority.BelowNormal }.Start();
        int P = int.TryParse(Environment.GetEnvironmentVariable("AG_CIFT"), out int cf) ? cf : 3; int say = 0, iyi = 0, kotu = 0, kesik = 0; async Task Cift(int no)
        {
            var A = await Kisi("Eski" + no + "A"); var B = await Kisi("Eski" + no + "B"); await Takim(A, B, "canakkale", "manga");
            while (iyi + kotu < N && say < N * 3) // botun kestiği koşu sayılmaz, yerine yenisi yapılır
            {
                int k = ++say; B.C.Lobi.Hazir = true; await Uyu(400); MacBaslangic bB = null; Action<MacBaslangic> f = b => bB = b; B.C.Mac.Basladi += f; try { await A.C.Eslesme.Ara(true); } catch (AgHata h) { Not($"eski {k}: eşleşme {h.Kod}"); say--; await Uyu(1500); continue; } await Bekle(() => bB != null); B.C.Mac.Basladi -= f; long mi = A.C.Mac.Baslangic.MacNo; A.Can.Can = B.Can.Can = 100;
                if (eskiKukla) { foreach (var o in new[] { A, B }) { o.Yer.y = 0; o.C.Mac.SahneHazir(); o.Hareketli = true; } await Uyu(300); } else await Dogdur(A, B); await Uyu(800); BayilmaOlayi? by = null; Action<BayilmaOlayi> bf = x => { if (x.Kisi == A.C.Mac.Ben) by = x; }; A.C.Mac.Bayildi += bf; int olA = A.Olum, olB = B.Olum; string olum = ""; long mno = mi; Action<OlumOlayi> of = x => { if (A.C.Mac.Baslangic != null && A.C.Mac.Baslangic.MacNo == mno && (x.Kisi == A.C.Mac.Ben || x.Kisi == B.C.Mac.Ben)) olum += $" [{(x.Kisi == A.C.Mac.Ben ? "atan" : "kaldıran")} öldü: tür {x.Tur}, öldüren {(x.Olduren == A.C.Mac.Ben ? "kendisi" : x.Olduren == B.C.Mac.Ben ? "arkadaşı" : x.Olduren < 0 ? "yok" : "bot " + x.Olduren)}]"; }; A.C.Mac.Oldu += of;
                for (int i = 0; i < 8 && (B.Yer - A.Yer).magnitude < 11; i++) { float ac = i * Mathf.PI / 4; if (eskiKukla) { var h = B.Yer + new Vector3(Mathf.Sin(ac), 0, Mathf.Cos(ac)) * 13; double t = AgSaat.Ms; while ((h - B.Yer).magnitude > .1f && AgSaat.Ms < t + 4000) { B.Yer = Vector3.MoveTowards(B.Yer, h, .05f); await Uyu(8); } } else await B.Yuru(B.Yer + new Vector3(Mathf.Sin(ac), 0, Mathf.Cos(ac)) * 13); }
                var s0 = await A.Sunucuda(); bool bot = by != null || A.Olum > olA; PatlamaOlayi? pt = null; Action<PatlamaOlayi> pf = x => { if ((x.Konum - A.Yer).magnitude < 6) pt = x; }; A.C.Mac.Patladi += pf; string atis = ""; for (int i = 0; i < 1; i++) // tek bomba yetmeli: ikinci bomba yerdekini öldürür
                {
                    pt = null; double ta = AgSaat.Ms; var i0 = await Denetim.Iste("iz", $"{{\"iz\":\"patla\",\"mi\":{mi}}}"); int nb = i0["L"].Adet; A.C.Mac.BombaAt(A.Yer + Vector3.up * 1.4f, Vector3.down, false); await Bekle(() => by != null, 4500); patlama++; double tp = AgSaat.Ms - ta; await Uyu(400);
                    atis += $" <{i + 1}. bomba: {(pt == null ? "patlama gelmedi" : $"patlama {tp / 1000:0.00} sn sonra, {(pt.Value.Konum - A.Yer).magnitude:0.0} m")}, bayılma {by != null}, can {A.Can.Can}; sunucu:"; var i1 = await Denetim.Iste("iz", $"{{\"iz\":\"patla\",\"mi\":{mi}}}"); for (int j = nb; j < i1["L"].Adet; j++) { var q = i1["L"][j]; string kim = ""; foreach (var u in q["L"]) if (u["i"].Tam() == A.C.Mac.Ben) kim = $"{q["tur"].Metin()} r {q["r"].Sayi():0} en {q["en"].Sayi():0}, koruma {u["kor"].Sayi():0.0} sn, d {u["d"].Sayi():0.0} g {u["g"].Tam()} hp {u["hp"].Sayi():0}→{u["hp2"].Sayi():0}"; if (kim != "") atis += $" [by {q["by"].Tam()} {kim}]"; } atis += ">";
                }
                A.C.Mac.Patladi -= pf; A.C.Mac.Bayildi -= bf; var z = await Denetim.Mac("yer", mi, $"\"L\":[[{Denetim.S(s0["x"].Sayi())},{Denetim.S(s0["z"].Sayi())}]]"); double zm = z["y"][0].Sayi(); bool ok = by != null && by.Value.Vuran == A.C.Mac.Ben; string ek = $"zemin {zm:0.00}, sunucuda y {s0["y"].Sayi():0.00}, can {A.Can.Can}, bayılma {by != null}{(bot ? ", bot vurdu" : "")}";
                if (ok) { KaldirmaOlayi? kd = null; Action<KaldirmaOlayi> kf = x => { if (x.Kisi == A.C.Mac.Ben) kd = x; }; A.C.Mac.Kaldirildi += kf; A.Hareketli = false; await B.Yanina(A); var sa = await A.Sunucuda(); var sb = await B.Sunucuda(); ek += $", kaldıran {Math.Sqrt(Math.Pow(sa["x"].Sayi() - sb["x"].Sayi(), 2) + Math.Pow(sa["z"].Sayi() - sb["z"].Sayi(), 2)):0.0} m ötede (yerde {sb["dn"].Tam()})"; bool? ks = null; Action<bool, int> ksf = (o, _) => ks = o; B.C.Mac.KaldirmaSonucu += ksf; B.C.Mac.KaldirmayaBasla(A.C.Mac.Ben); bool kk = await Bekle(() => kd != null, 8000); A.C.Mac.Kaldirildi -= kf; B.C.Mac.KaldirmaSonucu -= ksf; await Uyu(400); float c1 = A.Can.Can; A.C.Mac.Iyiles("bandaj"); bool iy = await Bekle(() => A.Can.Can > c1, 3000); var s1 = await A.Sunucuda(); ek += $", kaldırma {kk} (yanıt {ks}), iyileşme {c1} → {A.Can.Can} (sunucu: sağ {s1["al"].Tam()}, yerde {s1["dn"].Tam()}, can {s1["hp"].Sayi():0}; ölüm {A.Olum - olA})"; var s2 = await B.Sunucuda(); ok = kk && iy; if (!ok) bot |= A.Olum > olA || B.Olum > olB || s2["dn"].Tam() == 1 || s2["al"].Tam() == 0; }
                // Yalnız bütün akış (bomba, kaldırma, iyileşme) tamamsa geçer. Botun öldürdüğü ya da düşürdüğü koşu "kesildi" sayılır, geçti sayılmaz.
                A.C.Mac.Oldu -= of; ek += olum; if (!ok || atis.Contains("]") && atis.IndexOf("[by", StringComparison.Ordinal) != atis.LastIndexOf("[by", StringComparison.Ordinal)) ek += atis;
                if (ok) { iyi++; D($"eski senaryo {k}", true, ek); } else if (bot && !eskiKukla) { kesik++; Not($"eski senaryo {k} KESİLDİ (bot): {ek}"); } else { kotu++; if (eskiKukla) Not($"eski senaryo {k} hatalı: {ek}"); else D($"eski senaryo {k}", false, ek); }
                await Bitir(A, B); await Bekle(() => !A.C.Lobi.Macta && !B.C.Lobi.Macta);
            }
        }
        await Task.WhenAll(Enumerable.Range(0, P).Select(Cift)); dur = true; D("eski senaryo toplam", eskiKukla || kotu == 0 && iyi >= N, $"tam {iyi}, hatalı {kotu}, bot kesti {kesik} / {say} koşu{(eskiKukla ? " (düzeltilmemiş kuklayla)" : "")}, yük {yuk} iş parçacığı");
    }
}
