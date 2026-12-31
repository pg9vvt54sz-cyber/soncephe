// Silah, araç, eşya ve ses mantığını web oyununun kendi sonuçlarıyla (silah_web.mjs) karşılaştırır, sonra katalogları denetler.
//   node silah_web.mjs web.json && python3 mantik_calistir.py mantik/SilahTesti.cs web.json <Assets/SonCephe/Art/Web>
using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.EditorTools;
using SonCephe.Map;
using SonCephe.Web.Arac;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

static class SilahTesti
{
    static int s_Kotu;
    static float[] F(object o) { var l = SCJson.L(o); var r = new float[l.Count]; for (int i = 0; i < r.Length; i++) r[i] = SCJson.F(l[i]); return r; }
    static Dictionary<string, object> O(object o) => SCJson.O(o);
    static string S(Dictionary<string, object> d, string k) => SCJson.S(SCJson.Get(d, k));
    static float N(Dictionary<string, object> d, string k) => SCJson.F(SCJson.Get(d, k));
    static float Aci(float a) { a %= 2f * (float)Math.PI; return a > Math.PI ? a - 2f * (float)Math.PI : a < -Math.PI ? a + 2f * (float)Math.PI : a; }
    static void Sonuc(string ad, int n, float enBuyuk, float sinir, string yer = "") { bool iyi = enBuyuk <= sinir; if (!iyi) s_Kotu++; Console.WriteLine((iyi ? "geçti " : "KALDI ") + ad + ": " + n + " örnek, en büyük fark " + enBuyuk.ToString("0.#####") + (iyi ? "" : " " + yer)); }

    static int Main(string[] a)
    {
        var w = O(SCJson.Parse(File.ReadAllText(a[0]))); string kok = a[1]; string V(string ad) => File.ReadAllText(Path.Combine(kok, "Veri", ad + ".json"));
        SilahVeri.GercekHiz = false; SilahVeri.Kur(V("silahlar")); DesenVeri.Kur(V("desenler"), V("desen_sinir")); AracVeri.Kur(V("araclar")); SesVeri.Kur(V("sesler"));

        float eb = 0f; string yer = ""; int n = 0;
        foreach (var o in SCJson.L(w["kutu"]))
        {
            var d = O(o); var m = F(d["mil"]); var b = F(d["v"]); KutuHareket.Kare(S(d, "ad"), N(d, "z"), N(d, "u"), m[0], m[1], m[2], S(d, "ek"), out var g, out var k, out var e, out var q); n++;
            int i = 0; foreach (var p in new[] { g, k, e, q }) { var c = new[] { p.x, p.y, p.z, p.rx, p.ry, p.rz, p.sx, p.sy, p.sz }; for (int j = 0; j < 9; j++, i++) { float f = Math.Abs(j > 2 && j < 6 ? Aci(c[j] - b[i]) : c[j] - b[i]); if (f > eb) { eb = f; yer = S(d, "ad") + " t=" + N(d, "z") + " parça " + i / 9 + " alan " + j; } } }
        }
        Sonuc("sandık hareketleri (kutu50.js)", n, eb, 2e-3f, yer);

        eb = 0f; n = 0;
        foreach (var o in SCJson.L(w["mots"]))
        {
            var d = O(o); var M = AracVeri.Motor(S(d, "id")); var k = F(d["k"]); var h = F(d["h"]); var pk = new float[k.Length]; var ph = new float[k.Length];
            SesKurallari.Karisim(M.frekans, M.devirAz, M.devirCok, N(d, "d"), N(d, "pr"), pk, ph); n++; for (int i = 0; i < k.Length; i++) { float f = Math.Max(Math.Abs(k[i] - pk[i]), Math.Abs(h[i] - ph[i])); if (f > eb) { eb = f; yer = M.id + " " + N(d, "d"); } }
        }
        Sonuc("motor karışımı (motorses.js)", n, eb, 1e-3f, yer);
        eb = 0f; n = 0; foreach (var o in SCJson.L(w["perde"])) { var l = SCJson.L(o); eb = Math.Max(eb, Math.Abs(SCJson.F(l[1]) - SesKurallari.Perde(SCJson.S(l[0])))); n++; }
        Sonuc("motor perdesi", n, eb, 1e-5f);

        eb = 0f; n = 0;
        foreach (var o in SCJson.L(w["sal"]))
        {
            var d = O(o); var s = new AracSallanma(); string tip = S(d, "tip");
            foreach (var x in SCJson.L(d["ad"])) { var v = F(x); for (int k = 0; k < 6; k++) s.Adim(tip == "siper" ? "agir" : tip, tip == "siper", v[0], v[1], v[2], v[3]); n++; float f = Math.Max(Math.Abs(s.x - v[4]), Math.Abs(s.z - v[5])); if (f > eb) { eb = f; yer = tip; } }
        }
        Sonuc("gövde yaylanması (arac.js, tank52.js)", n, eb, 1e-4f, yer);

        n = 0; int fark = 0; string ilk = "";
        foreach (var o in SCJson.L(w["kod"]))
        {
            var d = O(o); var v = SCJson.L(d["v"]); string A = S(d, "a"), B = S(d, "b"), g = S(d, "g"), h = S(d, "h"), tur = S(d, "tur"), ar = S(d, "ar");
            var c = new[] { DesenVeri.Silah(A, g), DesenVeri.BicakDeseni(A), DesenVeri.BicakTuru(A), DesenVeri.Bomba(A, false), DesenVeri.Bomba(A, true), DesenVeri.Eldiven(A), DesenVeri.Olduren(B, h, tur, ar), DesenVeri.OlumSandigi(A, g, B, h, tur, ar) };
            for (int i = 0; i < 8; i++) { n++; if (v[i] == null || SCJson.S(v[i]) == c[i]) continue; if (fark++ < 5) ilk += "\n   " + i + " " + g + "/" + h + "/" + tur + "/" + ar + " web " + SCJson.S(v[i]) + " Unity " + c[i]; }
        }
        Sonuc("desen kodu, öldürme efekti ve sandık seçimi (desen.js)", n, fark, 0f, ilk);

        eb = 0f; n = 0;
        foreach (var o in SCJson.L(w["hat"]))
        {
            var d = O(o); string g = S(d, "g"); bool var_ = SilahVeri.Hat(g, S(d, "an"), N(d, "y") > 0f, out var p, out float eg, out float ya, out float uz); var v = d["v"] == null ? null : F(d["v"]);
            n++; if (v == null) { if (var_) { eb = 9f; yer = g + ": web'de nişan hattı yok"; } continue; }
            if (!var_) { eb = 9f; yer = g + ": hat bulunamadı"; continue; }
            // Unity x = −web x; web rx radyan (+ yukarı), rz radyan
            var c = new[] { -p.x, p.y, p.z, eg * Mathf.Deg2Rad, -ya * Mathf.Deg2Rad, uz }; for (int i = 0; i < 6; i++) { float f = Math.Abs(c[i] - v[i]); if (f > eb) { eb = f; yer = g + "|" + S(d, "an") + "|" + N(d, "y") + " alan " + i + " web " + v[i] + " Unity " + c[i]; } }
        }
        Sonuc("nişan hattı (durbun.js hat)", n, eb, 1e-3f, yer);

        fark = 0; n = 0; foreach (var b in SesVeri.Sesler.Values) { n++; if (SesKurali.Onem(b.ad) != b.onem) { fark++; yer = b.ad; } }
        Sonuc("ses önceliği: SesKurali = sesler.json", n, fark, 0f, yer);
        // sıkıştırıcı: eşiğin altında dokunmaz, üstünde 8:1
        float az = Math.Abs(Sikistirici.Azalt(-20f)), cok = Math.Abs(Sikistirici.Azalt(0f) - (9f - 4f) * .875f); Sonuc("sıkıştırıcı eğrisi", 2, Math.Max(az, cok), 1e-4f);

        var L = new List<string>(); int say = WebKatalogKontrol.Hepsi(kok, L); foreach (var x in L) Console.WriteLine("   " + x); Sonuc("katalog dosyaları ve düğümleri", say, L.Count, 0f);
        return s_Kotu == 0 ? 0 : 1;
    }
}
