// Karakter mantığı ↔ web: kıyafet kodu, giydirme planı, kumaş yayı, ayrıntı düzeyi, ayı kolçağı, paraşüt.
//   mantik_calistir.py mantik/KarakterTesti.cs <Art/Web/Veri> <mantik klasörü>
// Örnekler oyunun kendi kodundan gelir: is_karakter.mjs (kiyafet_ornek.json), karakter_ornek.mjs (karakter_ornek.json).
using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Map;
using SonCephe.Web.Karakter;
using UnityEngine;

static class KarakterTesti
{
    static int _hata, _say;
    static void Bak(bool tamam, string ne) { _say++; if (tamam) return; if (++_hata <= 25) Console.WriteLine("  FARK " + ne); }
    static object G(object o, string k) => SCJson.Get(SCJson.O(o), k);
    static float F(object o, int i) => SCJson.F(SCJson.L(o)[i]);
    static bool Yakin(double a, double b, double pay) => Math.Abs(a - b) <= pay;
    static void Bol(string ad) { Console.WriteLine($"{ad}: {_say} karşılaştırma, {_hata} fark"); _top += _hata; _say = _hata = 0; }
    static int _top;
    static void Renk(object w, Vector3 v, string ne) { for (int i = 0; i < 3; i++) Bak(Yakin(F(w, i), v[i], 2e-5), $"{ne}[{i}] web {F(w, i)} unity {v[i]}"); }

    static int Main(string[] a)
    {
        var K = new KarakterKatalog(File.ReadAllText(a[0] + "/kiyafet.json"), File.ReadAllText(a[0] + "/aski.json"));
        Console.WriteLine($"katalog {K.esyalar.Count}, karakter {K.kisiler.Count}, kıyafet {K.kostumler.Count}, eldiven {K.eldivenler.Count}, paraşüt {K.parasutler.Count}");
        foreach (var o in SCJson.L(SCJson.Parse(File.ReadAllText(a[1] + "/kiyafet_ornek.json")))) { string k = SCJson.S(SCJson.L(o)[0]), w = SCJson.S(SCJson.L(o)[1]), u = KarakterEq.Coz(k, K).Kodla(); Bak(u == w, $"'{k}' web '{w}' unity '{u}'"); }
        Bol("kıyafet kodu");
        var J = SCJson.O(SCJson.Parse(File.ReadAllText(a[1] + "/karakter_ornek.json")));

        foreach (var o in SCJson.L(J["giyim"])) Plan(K, o, false); Bol("giydirme");
        foreach (var o in SCJson.L(J["uniforma"])) Plan(K, o, true); Bol("üniforma");

        var y = new KumasYayi(); double t0 = -1; var son = Vector3.zero; bool ilk = true;
        foreach (var o in SCJson.L(J["kumas"]))
        {   // ilk adımda web'in önceki saati 0'dır: dt üst sınıra (.05) takılır
            double t = SCJson.F(SCJson.L(o)[0]); float dt = ilk ? .05f : (float)(t - t0) / 1000f; ilk = false; t0 = t; bool ar = F(o, 4) != 0, yz = F(o, 5) != 0; y.Adim(new Vector3(F(o, 1), F(o, 2), F(o, 3)), dt, ar, yz);
            var asa = new Vector3(F(o, 10), F(o, 11), F(o, 12)); var r = y.Ruzgar; float b = r.magnitude; var w = new Vector3(F(o, 6), F(o, 7), F(o, 8)); if (yz) w += asa * .7f;   // boy karşılaştırılır: web değeri kıyafetin uzayına döndürülmüştür
            Bak(Yakin(w.magnitude, b, .004), $"rüzgâr web {w.magnitude} unity {b}"); Bak(Yakin(F(o, 9), y.Cirpinma, 3e-4), $"çırpınma web {F(o, 9)} unity {y.Cirpinma}");
        }
        Bol("kumaş yayı");

        foreach (var o in SCJson.L(J["lod"]))
        {
            float f = F(o, 0), h = F(o, 1), b = F(o, 2), d = F(o, 3); int yuk = (int)F(o, 4); float p = KarakterLod.PikselBoy(KarakterLod.Olcek(h, f, b), d);
            Bak(Yakin(p / F(o, 5), 1, 1e-4), $"piksel {F(o, 5)} {p}"); Bak(Yakin(KarakterLod.YukBoy(p, yuk) / F(o, 6), 1, 1e-4), "yük"); Bak(Yakin(KarakterLod.KenarUzaklik(b), F(o, 8), 1e-5), "kenar");
        }
        Bol("ayrıntı düzeyi");

        var ay = J["ayi"]; var P0 = V(G(ay, "p")); var N0 = V(G(ay, "n")); double en = 0;
        foreach (var o in SCJson.L(G(ay, "O")))
        {
            string kos = SCJson.S(G(o, "kos")), kar = SCJson.S(G(o, "kar")), id = SCJson.S(G(o, "id")); var W = V(G(o, "P")); AyiAski.Kur(K.AskiOlcu(kar, kos), K.ayiOl[id], kos.Length > 0, P0, N0, out var P, out _);
            Bak(P.Length == W.Length, "köşe sayısı"); double m = 0; for (int i = 0; i < Math.Min(P.Length, W.Length); i++) m = Math.Max(m, (P[i] - W[i]).magnitude); en = Math.Max(en, m); Bak(m < .0015, $"{kar}|{kos}|{id} en çok {m * 1000:0.00} mm");
        }
        Console.WriteLine($"  en büyük köşe farkı {en * 1000:0.000} mm"); Bol("ayı kolçağı");

        var s = new ParasutHesap(); s.Acil(); var du = new ParasutHesap.Dusus(); int n = 0;
        foreach (var o in SCJson.L(J["parasut"]))
        {
            if (n++ == 190) s.Kapan(); s.Adim(F(o, 0), F(o, 1), F(o, 2)); Bak(Yakin(s.Saat, F(o, 3), 1e-3), "saat"); Bak(Yakin(s.Ac, F(o, 4), 1e-4), "açılma"); Bak(Yakin(s.Sol, F(o, 5), 1e-4), "sol"); Bak(Yakin(s.Sag, F(o, 6), 1e-4), "sağ"); Bak(Yakin(Math.Min(1f, s.Kap), F(o, 7), 1e-4), "kapanma");
            Bak(Yakin(ParasutHesap.DususEgim(ref du, F(o, 8), F(o, 9), F(o, 0)), F(o, 10), 2e-3), "düşüş eğimi " + n);
        }
        Bol("paraşüt");
        Console.WriteLine(_top == 0 ? "GEÇTİ" : "KALDI: " + _top); return _top == 0 ? 0 : 1;
    }

    static Vector3[] V(object o) { var l = SCJson.L(o); var v = new Vector3[l.Count / 3]; for (int i = 0; i < v.Length; i++) v[i] = new Vector3(SCJson.F(l[i * 3]), SCJson.F(l[i * 3 + 1]), SCJson.F(l[i * 3 + 2])); return v; }

    static void Plan(KarakterKatalog K, object o, bool uni)
    {
        string kar = SCJson.S(G(o, "kar")), kod = SCJson.S(G(o, "eq")); var v = G(o, "v"); var eq = KarakterEq.Coz(kod, K);
        var d = uni ? new GiyimDurum { uniforma = true, dusman = SCJson.F(G(o, "dus")) != 0, rol = SCJson.S(G(o, "rol")), bulunanKask = SCJson.I(G(o, "kask55")), haritaCantasi = SCJson.F(G(o, "canta55")) != 0 }
            : new GiyimDurum { lobi = (bool)G(o, "lobi"), kaskYok = (bool)G(o, "kaskYok"), eldiven = SCJson.S(G(o, "eld")) };
        var p = GiyimPlani.Kur(K, kar, eq, d); string ne = kar + " " + kod + (d.lobi ? " lobi" : "") + ": ";
        string wk = SCJson.S(G(v, "kos")), uk = p.tur == GiyimPlani.Ust.Sivil ? "sivil|" + kar : p.tur == GiyimPlani.Ust.Uniforma ? "asker55|" + (int)Web(p.uni) + (d.dusman ? "d" : "") : p.kostum;
        Bak(wk == uk, ne + $"gövde web '{wk}' unity '{uk}'");
        bool canUni = uni && kar == "Can" && d.bulunanKask > 0 && eq[KarakterEq.Kask] == "std";   // bilerek farklı: bulunan kask çizilir
        void S(string ad, string u) => Bak(SCJson.S(G(v, ad)) == u, ne + $"{ad} web '{SCJson.S(G(v, ad))}' unity '{u}'");
        void B(string ad, bool u) => Bak((bool)G(v, ad) == u, ne + $"{ad} web {G(v, ad)} unity {u}");
        B("migfer", p.migfer); if (!canUni) B("kask", p.kask); S("maske", p.maske); S("gozluk", p.gozluk); S("canta", p.canta); if (!uni) S("tac", p.tac); S("aksesuar", p.aksesuar.Length == 0 && !uni && p.kostum.Length == 0 && eq[KarakterEq.Aksesuar] == "kopek" ? "kopek" : p.aksesuar); if (!uni) B("etek", p.etek);
        S("kanat", p.kanat.Length == 0 ? "" : p.kanat + (d.lobi ? "|l" : "|m") + (p.kostum.Length > 0 ? "|k" : "")); if (!uni || p.canta.Length > 0 || !d.haritaCantasi) Bak(Yakin(SCJson.F(G(v, "sirtEk")), p.sirtEk, 1e-5), ne + $"sirtEk {G(v, "sirtEk")} {p.sirtEk}"); if (!uni) S("eldiven", p.eldiven);
        if (G(v, "kK") != null && p.tur == GiyimPlani.Ust.Kendi) for (int i = 0; i < 4; i++) { float g = F(G(v, "kK"), i); Bak(Yakin(g, p.guc[i], 1e-5), ne + "güç " + i); if (g == 0) continue; Renk(SCJson.L(G(v, "c1"))[i], p.r1[i], ne + "r1." + i); Renk(SCJson.L(G(v, "c2"))[i], p.r2[i], ne + "r2." + i); }
        if (G(v, "sAc") == null || p.tur != GiyimPlani.Ust.Sivil && p.tur != GiyimPlani.Ust.Kendi) return;
        for (int i = 0; i < 3; i++) { float g = F(G(v, "sAc"), i); Bak(g == p.sAc[i], ne + $"sAc{i} {g} {p.sAc[i]}"); if (g != 0) Renk(SCJson.L(G(v, "sR"))[i], p.sr[i], ne + "sivil renk " + i); }
        var uz = G(v, "sUz"); if (p.sAc.y != 0) Bak(F(uz, 0) == p.sUz.x, ne + "paça"); if (p.sAc.x != 0) { Bak(F(uz, 1) == p.sUz.y, ne + "kol"); Bak(F(uz, 2) == p.sUz.z, ne + "çizgi"); }
        if (G(v, "sEl") != null) { Bak(F(G(v, "sEl"), 3) == p.sEl.w, ne + "eldiven var"); if (p.sEl.w != 0) Renk(G(v, "sEl"), new Vector3(p.sEl.x, p.sEl.y, p.sEl.z), ne + "kumaş eldiven"); }
    }
    // uniforma55.js bit sırası: BAZ, KABALAK, TECHIZAT, CANTA, CAVUS, KOMUTAN, MIGFER
    static GiyimPlani.UniParca Web(GiyimPlani.UniParca p) => p;
}
