// Savaş çekirdeğini web'in ve sunucunun kendi sonuçlarıyla karşılaştırır (savas_web.mjs üretir).
//   node savas_web.mjs web.json && python3 mantik_calistir.py mantik/SavasTesti.cs web.json <Assets/SonCephe/Art/Web/Veri>
using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Map;
using SonCephe.Web.Esya;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using UnityEngine;

static class SavasTesti
{
    static int s_Kotu;
    static double D(object o) => o == null ? double.NaN : Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture);
    static List<object> L(object o) => SCJson.L(o);
    static Dictionary<string, object> O(object o) => SCJson.O(o);
    static Vector3 P(object o) { var l = L(o); return new Vector3(-(float)D(l[0]), (float)D(l[1]), (float)D(l[2])); }
    static void Sonuc(string ad, int n, double en, double sinir, string yer = "") { bool iyi = en <= sinir && n > 0; if (!iyi) s_Kotu++; Console.WriteLine((iyi ? "geçti " : "KALDI ") + ad + ": " + n + " örnek, en büyük fark " + en.ToString("0.########") + (iyi ? "" : " · " + yer)); }

    /// <summary>Web'in kutulu dünyası: ışın eksene paralel kutulara, zemin y+0,45'ten yüksek olmayan üst yüze bakar.</summary>
    sealed class Kutular : ISavasDunyasi
    {
        public List<double[]> B = new List<double[]>();
        public float Zemin(float x, float z, float y) { double t = 0; foreach (var b in B) if (-x > b[0] && -x < b[1] && z > b[2] && z < b[3] && b[4] <= y + .45 && b[4] > t) t = b[4]; return (float)t; }
        public bool Isin(Vector3 o, Vector3 d, float en, out SavasVurus v)
        {
            v = default; double iyi = en; bool var_ = false; double[] O = { -o.x, o.y, o.z }, Y = { -d.x, d.y, d.z };
            foreach (var b in B)
            {
                double[] a = { b[0], 0, b[2] }, c = { b[1], b[4], b[3] }; double t0 = 0, t1 = iyi; int ek = -1; bool ok = true;
                for (int i = 0; i < 3 && ok; i++) { if (Math.Abs(Y[i]) < 1e-12) { ok = O[i] >= a[i] && O[i] <= c[i]; continue; } double p = (a[i] - O[i]) / Y[i], q = (c[i] - O[i]) / Y[i]; if (p > q) (p, q) = (q, p); if (p > t0) { t0 = p; ek = i; } if (q < t1) t1 = q; ok = t0 <= t1; }
                if (!ok || ek < 0) continue; iyi = t0; var_ = true; v.t = (float)t0; v.nokta = o + d * (float)t0; v.normal = ek == 0 ? new Vector3(Y[0] > 0 ? 1 : -1, 0, 0) : ek == 1 ? new Vector3(0, Y[1] > 0 ? -1 : 1, 0) : new Vector3(0, 0, Y[2] > 0 ? -1 : 1);
            }
            return var_;
        }
    }

    static int Main(string[] a)
    {
        var w = O(SCJson.Parse(File.ReadAllText(a[0]))); SilahVeri.GercekHiz = false; // web tablosuyla karşılaştırılır
        SilahVeri.Kur(File.ReadAllText(Path.Combine(a[1], "silahlar.json"))); EsyaVeri.Kur(File.ReadAllText(Path.Combine(a[1], "esyalar.json")), File.ReadAllText(Path.Combine(a[1], "esya_yer.json")));
        TutusVeri.Kur(File.ReadAllText(Path.Combine(a[1], "tutus.json"))); Yagma(w); Dolum(w); Isabet(w); Bomba(w); Tepme(w); Canta(w); Atis(w); Diger(w); Efektler(w, a[1]); Kurallar();
        Console.WriteLine(s_Kotu == 0 ? "SAVAŞ: hepsi geçti" : "SAVAŞ: " + s_Kotu + " bölüm KALDI"); return s_Kotu == 0 ? 0 : 1;
    }

    sealed class Toplayan : IEfektYazici
    {
        public int n; public double[] t = new double[13]; public System.Text.StringBuilder g = new System.Text.StringBuilder();
        public void Yaz(in EfektParcasi o) { n++; double[] v = { o.x, o.y, o.z, o.s, o.e, o.u, o.r, o.a, o.k, o.m, o.q, o.c }; for (int i = 0; i < 12; i++) t[i] += v[i] * n; t[12] += o.on ? 1 : 0; g.Append(o.goz).Append(' '); }
        public double Fark(object w) { var l = L(w); if (n != (int)D(l[0]) || g.ToString() != (string)l[2]) return 9; var q = L(l[1]); double e = 0; for (int i = 0; i < 13; i++) e = Math.Max(e, Math.Abs(t[i] - D(q[i])) / Math.Max(1, Math.Abs(t[i]))); return e; }
    }
    static void Efektler(Dictionary<string, object> w, string veri)
    {
        DesenVeri.Kur(File.ReadAllText(Path.Combine(veri, "desenler.json")), File.ReadAllText(Path.Combine(veri, "desen_sinir.json"))); int n = 0; double en = 0; string yer = "";
        foreach (var o in L(w["efekt"]))
        {
            var q = L(o); var E = DesenVeri.Efekt((string)q[0]); if (E == null) continue; /* oyundan kalkan araç */ double t = D(q[1]); Toplayan a = new Toplayan(), b = new Toplayan(), c = new Toplayan(); n++;
            EfektHareketi.Kare(E, t, a); EfektHareketi.Kare(E, t, b, .3); EfektHareketi.Isabet(E, t, c); double f = Math.Max(Math.Max(a.Fark(q[2]), b.Fark(q[3])), Math.Max(c.Fark(q[4]), Math.Abs(EfektHareketi.SureBul(E.id) - D(q[5])))); if (f > en) { en = f; yer = E.id + " " + t + " " + E.hareket + "/" + E.amblemHareket; }
        }
        Sonuc("desen efekti (öldürme, uzak, isabet)", n, en, 1e-6, yer); n = 0; en = 0;
        double Kel(Kelebek k, List<object> P, List<object> S, int i) { double[] v = { k.x, k.y, k.z, k.boy, k.yon, k.evre, k.hiz, k.a }; double f = 0; if (k.a < .01) return Math.Abs(D(S[i * 4 + 3]) - k.a); for (int j = 0; j < 8; j++) f = Math.Max(f, Math.Abs(v[j] - D((j < 4 ? P : S)[i * 4 + j % 4]))); return f; }
        foreach (var o in L(w["kelebek"])) { var q = L(o); for (int i = 0; i < KelebekHareketi.SahneSayisi; i++) { n++; en = Math.Max(en, Kel(KelebekHareketi.Sahne(i, D(q[0])), L(q[1]), L(q[2]), i)); } }
        Sonuc("kelebek öldürme sahnesi", n, en, 1e-5); n = 0; en = 0;
        foreach (var o in L(w["halka"])) { var q = L(o); for (int i = 0; i < 9; i++) { n++; en = Math.Max(en, Kel(KelebekHareketi.Halka(i, D(q[0]), .52, 1.02, .034), L(q[1]), L(q[2]), i)); } }
        Sonuc("kelebek halkası", n, en, 1e-5);
    }

    static void Yagma(Dictionary<string, object> w)
    {
        int n = 0; double en = 0; string yer = "";
        foreach (var o in L(w["ganimet"]))
        {
            var g = O(o); var S = L(g["soru"]); int s = 0; bool soru = true; var N = new List<double[]>(); foreach (var q in L(g["nokta"])) { var l = L(q); var r = new double[l.Count]; for (int i = 0; i < r.Length; i++) r[i] = D(l[i]); N.Add(r); }
            var tun = new List<TunelObegi>(); if (g["tun"] != null) foreach (var t in L(g["tun"])) { if (t is Dictionary<string, object> q) tun.Add(new TunelObegi { X = D(q["x"]), Y = D(q["y"]), Z = D(q["z"]), Ux = D(q["ux"]), Uz = D(q["uz"]), Tur = q.ContainsKey("t") ? (int)D(q["t"]) : 0 }); else { var l = L(t); tun.Add(new TunelObegi { X = D(l[0]), Y = D(l[1]), Z = D(l[2]), Ux = D(l[3]), Uz = D(l[4]), Tur = (int)D(l[5]) }); } }
            var h = new GanimetHaritasi { Nokta = N, X = D(g["X"]), Z = D(g["Z"]), Dis = g["dis"] == null ? (int?)null : (int)D(g["dis"]), Cnk = (bool)g["cnk"], Tunel = tun.Count > 0 ? tun : null,
                Dolu = (x, z, r, y) => { if (s + 4 >= S.Count + 0 && s >= S.Count) { soru = false; return false; } bool e = Math.Abs(D(S[s]) - x) < 1e-12 && Math.Abs(D(S[s + 1]) - z) < 1e-12 && (D(S[s + 2]) < 0 || D(S[s + 2]) == r) && (D(S[s + 3]) < 0 || D(S[s + 3]) == y); if (!e && soru) { soru = false; yer = g["ad"] + " soru " + s / 5 + ": " + S[s] + "," + S[s + 1] + "," + S[s + 2] + "," + S[s + 3] + " ≠ " + x + "," + z + "," + r + "," + y; } bool c = D(S[s + 4]) == 1; s += 5; return c; } };
            // sin/cos V8 ile .NET arasında son basamakta ayrılabilir
            var B = Ganimet.Mac((uint)D(g["tohum"]), h); var W = L(g["L"]); if (B.Count != W.Count || !soru) { en = 1; if (yer == "") yer = g["ad"] + " " + g["tohum"] + ": " + B.Count + " ≠ " + W.Count; }
            for (int i = 0; i < Math.Min(B.Count, W.Count); i++) { var q = L(W[i]); var e = B[i]; n++; if (e.Id != (string)q[0] || e.Tur != (string)q[1] || e.Adet != (int)D(q[2]) || Math.Abs(e.X - D(q[3])) > 1e-12 || Math.Abs(e.Y - D(q[4])) > 1e-9 || Math.Abs(e.Z - D(q[5])) > 1e-12) { if (en == 0) yer = g["ad"] + " " + g["tohum"] + " #" + i + ": " + e.Id + " " + e.Tur + " " + e.X + "," + e.Y + "," + e.Z + " ≠ " + string.Join(",", q); en = 1; } }
        }
        Sonuc("yağma (4 harita × 4 tohum; kimlik, tür, adet birebir, yer 1e-12)", n, en, 0, yer);
        n = 0; en = 0; bool Ayni(List<(string tur, int adet)> A, object o) { var W = L(o); if (A.Count != W.Count) return false; for (int i = 0; i < A.Count; i++) { var q = L(W[i]); if (A[i].tur != (string)q[0] || A[i].adet != (int)D(q[1])) return false; } return true; }
        foreach (var o in L(w["bot"])) { var q = L(o); n++; string g = q[0] as string; bool c = D(q[1]) == 1; if (!Ayni(Ganimet.BotIcerik(g, new WebRastgele((uint)D(q[2])), c), q[4]) || Ganimet.BotDurbun((int)D(q[3]), g, c) != (q[5] as string)) { en = 1; yer = g + " " + c; } }
        foreach (var o in L(w["yardim"])) { var q = L(o); n++; if (!Ayni(Ganimet.YardimIcerik(new WebRastgele((uint)D(q[1])), D(q[0]) == 1), q[2])) { en = 1; yer = "yardım " + q[1]; } }
        Sonuc("sandık içeriği", n, en, 0, yer);
    }

    static void Isabet(Dictionary<string, object> w)
    {
        int n = 0, vur = 0; double en = 0; string yer = ""; var u = new GovdeOlcu(); u.Hazirla(SilahVeri.Isabet.Length);
        foreach (var o in L(w["isabet"]))
        {
            var g = O(o); n++; u.konum = P(g["p"]); u.durus = (int)D(g["st"]); u.yon = 180f - (float)(D(g["yaw"]) * 180 / Math.PI); u.olcek = (float)D(g["bk"]); u.kemikVar = g["K"] != null;
            if (u.kemikVar) { var K = O(g["K"]); u.kalca = P(K["Hips"]); u.boyun = P(K["Neck"]); u.boyunVar = true; for (int i = 0; i < SilahVeri.Isabet.Length; i++) { var q = SilahVeri.Isabet[i]; u.a[i] = P(K[q.kemik]); u.b[i] = P(K[q.uc]); u.var_[i] = true; } }
            var oo = P(g["o"]); var d = P(g["d"]); bool v = IsabetHesabi.Govde(u, oo, d, D(g["en"]), out double t, out bool kafa); var r = L(g["r"]); bool wv = g["r"] != null;
            double f = v != wv ? (Kenar(u, oo, d, D(g["en"])) ? 0 : 9) : v ? Math.Max(Math.Abs(t - D(r[0])), kafa != (D(r[1]) == 1) ? 9 : 0) : 0; if (v) vur++; if (DusmanIsaretleri.Yavasla(u.konum, u.durus, oo, d) != (D(g["y"]) == 1)) f = 9; if (f > en) { en = f; yer = "#" + n + " " + v + "/" + wv; }
        }
        Sonuc("isabet (iskelet ve yedek kapsül, " + vur + " vuruş)", n, en, .005, yer);
        n = 0; en = 0; foreach (var o in L(w["keskin"])) { var q = L(o); n++; en = Math.Max(en, Math.Abs(HasarHesabi.Keskin((string)q[0], D(q[1]), 100) - D(q[2]))); } Sonuc("keskin nişancı hasarı", n, en, 1e-6);
    }
    /// <summary>Tek duyarlıkta tam sınırdan geçen ışın: iki yanda da sonuç değişiyorsa fark sayılmaz.</summary>
    static bool Kenar(GovdeOlcu u, Vector3 o, Vector3 d, double en) { bool ilk = IsabetHesabi.Govde(u, o, d, en, out _, out _); for (int i = 0; i < 6; i++) { var e = new Vector3(i == 0 ? 1 : i == 1 ? -1 : 0, i == 2 ? 1 : i == 3 ? -1 : 0, i == 4 ? 1 : i == 5 ? -1 : 0) * 2e-5f; if (IsabetHesabi.Govde(u, o + e, d, en, out _, out _) != ilk) return true; } return false; }

    static void Bomba(Dictionary<string, object> w)
    {
        int n = 0; double en = 0, es = 0; string yer = "", ys = ""; var Y = new Vector3[302]; var K = new Kutular(); int nd = 0;
        foreach (var o in L(w["bomba"]))
        {
            var g = O(o); K.B.Clear(); foreach (var b in L(g["KU"])) { var l = L(b); K.B.Add(new[] { D(l[0]), D(l[1]), D(l[2]), D(l[3]), D(l[4]) }); } var d = P(g["d"]); n++;
            int s = BombaMotoru.Cizgi(new Vector3(0f, 1.7f, 0f), d, K, Y, out int c, out _); double f = (Y[s - 1] - P(g["son"])).magnitude; if (c != (int)D(g["c"]) || s - 1 != (int)D(g["say"])) f = Math.Max(f, .5); if (f > en) { en = f; yer = "#" + n + " c " + c + "/" + g["c"] + " adım " + (s - 1) + "/" + g["say"]; }
            var p = new Vector3(0f, 1.7f, 0f); var v = BombaMotoru.IlkHiz(d); int k = 0; foreach (var q in L(g["yer"])) { for (int i = 0; i < 16; i++) BombaMotoru.Kare(ref p, ref v, 1f / 60f, K); nd++; f = (p - P(q)).magnitude; if (f > es) { es = f; ys = "#" + n + " kare " + k * 16; } k++; }
        }
        Sonuc("bomba atış çizgisi", n, en, .02, yer); Sonuc("bomba sekmesi (3,2 sn)", nd, es, .35, ys);
    }

    static void Tepme(Dictionary<string, object> w)
    {
        int n = 0; double en = 0; string yer = ""; var asil = Zar.Kaynak;
        foreach (var o in L(w["tepme"]))
        {
            var g = O(o); var R = L(g["rr"]); int r = 0; Zar.Kaynak = () => D(R[r++]); var K = new TepmeMotoru(); double yaw = .4, pitch = .1; int s = 0; var W = L(g["L"]); var b = SilahVeri.Bul((string)g["g"]); if (b == null) continue;
            for (int i = 0; i < 90; i++) { if (i % 6 == 0 && i < 50) K.Atis(b.tepme, .9, D(g["nis"]) == 1, D(g["zoom"]), (int)D(g["st"]), D(g["arac"]) == 1); K.Kare(1.0 / 60, ref yaw, ref pitch, i < 50); if (i % 10 == 9) { var q = L(W[s++]); n++; double f = Math.Max(Math.Max(Math.Abs(yaw - D(q[0])), Math.Abs(pitch - D(q[1]))), Math.Max(Math.Abs(K.Roll - D(q[2])), Math.Abs(K.Geri - D(q[3])))); if (f > en) { en = f; yer = g["g"] + " " + i; } } }
        }
        Zar.Kaynak = asil; Sonuc("tepme (14 silah × 4 duruş)", n, en, 1e-6, yer);
    }

    static SavasCantasi Kur(Dictionary<string, object> g)
    {
        var c = new SavasCantasi(); var es = new Dictionary<string, int>(); foreach (var q in O(g["esya"])) es[q.Key] = (int)D(q.Value); var S = L(g["slots"]); var ad = new List<string>(); c.Basla(es, 150);
        var Y = O(g["Y"]); for (int i = 0; i < 3; i++) if (S[i] is string s) { c.Yuva[i] = s; if (c.MermiAl(s) == null) c.MermiEkle(s, 30, (int)D(Y[s])); var ek = new SiraliTablo<string>(); foreach (var q in O(O(g["ek"])[s])) ek.Koy(q.Key, (string)q.Value); c.Ekler.Koy(s, ek); }
        if (c.IkizMi) c.Ikiz = new IkizDurum { yuva = 1, mermi = 30 }; return c;
    }
    static void Canta(Dictionary<string, object> w)
    {
        int n = 0; double en = 0; string yer = "";
        foreach (var o in L(w["deger"])) { var q = L(o); var e = O(q[1]); var d = SilahDegeri.Hesapla(SilahVeri.Bul((string)q[0]), y => e.TryGetValue(y, out var v) ? (string)v : null); n++; double f = Math.Max(Math.Max(Math.Abs(d.Sarjor - D(q[2])), Math.Abs(d.Sacilma - D(q[3]))), Math.Max(Math.Abs(d.Dolum - D(q[4])), Math.Abs(d.Tepme - D(q[5])))); if (f > en) { en = f; yer = (string)q[0]; } } Sonuc("eklentili silah değeri", n, en, 1e-6, yer);
        n = 0; en = 0; foreach (var o in L(w["enerji"])) { var q = L(o); var m = new IyilesmeMotoru { Enerji = D(q[0]) }; double can = D(q[1]); for (int i = 0; i < 30; i++) can = m.EnerjiKare(.1, can); n++; en = Math.Max(en, Math.Max(Math.Abs(m.Enerji - D(q[2])), Math.Max(Math.Abs(can - D(q[3])), Math.Abs(IyilesmeMotoru.Hiz(m.Enerji) - D(q[4]))))); } Sonuc("enerji", n, en, 1e-6);
        n = 0; en = 0; yer = ""; double yuk = 0; var ES = L(w["otoES"]);
        foreach (var o in L(w["oto"])) { var g = O(o); var c = Kur(g); var W = L(g["L"]); yuk = Math.Max(yuk, Math.Max(Math.Abs(c.Yuk - D(g["yuk"])), Math.Abs(c.OtoYuk - D(g["ot"])))); for (int i = 0; i < ES.Count; i++) { if (D(W[i]) < 0) continue; n++; string k = (string)ES[i]; if (c.OtoAlinir(k) != (D(W[i]) == 1)) { if (en == 0) yer = k + " " + string.Join(",", c.Yuva) + " web " + W[i]; en++; } } }
        Sonuc("kendiliğinden alma (500 çanta)", n, en, 0, yer); Sonuc("çanta yükü", 500, yuk, 1e-6);
    }

    static void Atis(Dictionary<string, object> w)
    {
        int n = 0; double en = 0; string yer = "";
        foreach (var o in L(w["atis"]))
        {
            var g = O(o); string ad = (string)g["ad"]; double dt = D(g["dt"]); string F = (string)g["F"]; var W = L(g["L"]); var d = SilahDegeri.Hesapla(SilahVeri.Bul(ad), _ => null); var m = new SilahMermisi { sarjor = d.Sarjor, kutu = new YedekKutu() }; var A = new AtisMotoru(); int s = 0;
            for (int i = 0; i < F.Length; i++) { var q = new AtisGirdi { tetik = F[i] == '1', kaldirildi = F[i] == '0', birakinca = D(g["brk"]) == 1, tekli = D(g["tekM"]) == 1 }; var r = A.Kare(dt, d, m, q, out _); if (r == AtisSonuc.Yok) continue; n++; int e = r == AtisSonuc.Bos ? -i : i; if (s >= W.Count || (int)D(W[s]) != e) { if (en == 0) yer = ad + " dt " + dt + " bırak " + g["brk"] + ": atış " + s + " kare " + e + " ≠ " + (s < W.Count ? W[s] : "yok"); en++; } if (r == AtisSonuc.Bos) m.sarjor = d.Sarjor; s++; }
            if (s != W.Count) { en++; yer += " sayı " + s + "/" + W.Count; }
        }
        Sonuc("tetik ve ateş hızı (atış kareleri)", n, en, 0, yer);
    }

    static void Diger(Dictionary<string, object> w)
    {
        int n = 0; double en = 0; string yer = ""; var S = new SisAlani(); S.Ekle(new Vector3(-3f, 0f, -8f), 13); S.Ekle(new Vector3(9f, 1f, 4f), 13); int i = 0;
        foreach (var o in L(w["sis"])) { var q = L(o); if (i++ % 3 == 0) S.Kare(.12, Vector3.zero); n++; double f = S.Kapali(P(q[0]), P(q[1])) != (D(q[2]) == 1) ? 1 : Math.Abs((S.Perdeler.Count > 0 ? S.Perdeler[0].Guc : -1) - D(q[3])); if (f > en) { en = f; yer = "#" + i; } } Sonuc("sis görüşü", n, en, 1e-6, yer);
        n = 0; en = 0; foreach (var o in L(w["fuze"])) { var q = L(o); var x = P(q[0]); var h = P(q[1]); var d = P(q[2]); for (int k = 0; k < 40; k++) { d = FuzeMotoru.Gudum(d, x, h, 1f / 60f); x += d * (90f / 60f); } n++; en = Math.Max(en, (x - P(q[3])).magnitude); } Sonuc("füze güdümü (60 m yol)", n, en, .02);
        n = 0; en = 0; yer = ""; var G = new Poligon();
        foreach (var o in L(w["poligon"])) { var q = L(o); G.Kare(1.0 / 60); n++; bool v = G.Isin(P(q[0]), P(q[1]), 400f, out var r); var s = q[2] == null ? null : L(q[2]); double f = v != (s != null) ? 9 : 0; if (v && s != null) { var c = G.Vuruldu(r, new Vector3(-4f, 0f, 41f)); f = Math.Max(Math.Abs(r.t - D(s[0])), G.Hedefler.IndexOf(r.h) != (int)D(s[1]) || c.puan != (int)D(s[2]) || c.tam != (D(s[3]) == 1) || G.Son != (string)s[4] ? 9 : 0); if (f > en) yer = "#" + n + " " + G.Son + " ≠ " + s[4]; } else if (f > en) yer = "#" + n + " " + v; en = Math.Max(en, f); }
        Sonuc("poligon", n, en, .002, yer);
        n = 0; en = 0; var M = Poligon.Masalar(); var W = L(w["masa"]); if (M.Count != W.Count) en = 9; for (int k = 0; k < Math.Min(M.Count, W.Count); k++) { var q = L(W[k]); n++; if (M[k].tur != (string)q[0]) en = 9; en = Math.Max(en, (M[k].yer - new Vector3(-(float)D(q[1]), (float)D(q[2]), (float)D(q[3]))).magnitude); } Sonuc("eğitim masaları", n, en, 1e-4);
    }

    static void Dolum(Dictionary<string, object> w)
    {
        int n = 0; double en = 0; string yer = ""; foreach (var o in L(w["dolum"]))
        {
            var q = L(o); var g = SilahVeri.Bul((string)q[0]); if (g == null) continue; n++; float t = (float)D(q[1]); var e = DolumEgrisi.Al(g, t); double f = Math.Max(Math.Abs(e.a - D(q[2])), Math.Max(Math.Abs(e.d - D(q[3])), Math.Abs(e.k - D(q[4])))); if (e.gor != (D(q[5]) == 1) || e.tak != (D(q[6]) == 1) || e.fisek != (D(q[7]) == 1)) f = 9;
            f = Math.Max(f, (DolumEgrisi.Cekme(g, e.d) - P(q[8])).magnitude); bool z = DolumEgrisi.Surgu(g, t, out var v); if (z != (q[9] != null)) f = Math.Max(f, z && v.magnitude < 1e-3 || !z && P(q[9]).magnitude < 1e-3 ? 0 : 9); else if (z) f = Math.Max(f, (v - P(q[9])).magnitude); if (f > en) { en = f; yer = q[0] + " t " + t; }
        }
        Sonuc("şarjör değiştirme ve sürgü eğrileri", n, en, .002, yer);
    }

    static void Ist(string ad, bool iyi) => Sonuc(ad, 1, iyi ? 0 : 1, 0, "beklenen olmadı");
    static void Kurallar()
    {
        var y = new YakinDovus(); Ist("bıçak: iki hafif sırayla, ağır ayrı", y.Vur(false) == Vurus.Sag && y.Vur(false) == Vurus.Yok); int kare = 0; Vurus vu = Vurus.Yok; while (vu == Vurus.Yok && kare < 60) { vu = y.Kare(1.0 / 60); kare++; } Ist("bıçak: isabet anı .15 sn", vu == Vurus.Sag && kare >= 9 && kare <= 10); for (int i = 0; i < 40; i++) y.Kare(1.0 / 60); Ist("bıçak: ikinci hafif soldan", y.Vur(false) == Vurus.Sol);
        var e = new BombaEli(); e.Al(false, true, false); Ist("bomba: ele alırken basılı düğme germez", e.Kare(.016, true, false, false, Vector3.forward, 2) == BombaOlayi.Yok); e.Kare(.016, false, false, false, Vector3.forward, 2); bool ger = e.Kare(.016, true, false, false, Vector3.forward, 2) == BombaOlayi.Gerildi, vaz = e.Kare(.016, true, true, false, Vector3.forward, 2) == BombaOlayi.Indirildi; e.Kare(.016, false, false, false, Vector3.forward, 2); e.Kare(.016, true, false, false, Vector3.forward, 2); bool at = e.Kare(.016, false, false, false, Vector3.forward, 2) == BombaOlayi.AtisBasladi; int k = 0; BombaOlayi b = BombaOlayi.Yok; while (b != BombaOlayi.ElindenCikti && k++ < 60) b = e.Kare(1.0 / 60, false, false, false, Vector3.forward, 2); Ist("bomba: ger, vazgeç, at, .22 sn'de elden çıkar", ger && vaz && at && k >= 12 && k <= 15);
        var f = new FuzeKilidi { Aday = (h, d) => 3 }; int yol = -9; f.Bildir = h => yol = h; f.Tetik(.016, true, false); for (int i = 0; i < 20; i++) { f.Tetik(.016, true, false); f.Kare(.016, true, true, false); } bool ara = f.Hedef == 3 && yol == 3 && !f.Kilitli; for (int i = 0; i < 80; i++) { f.Tetik(.016, true, false); f.Kare(.016, true, true, false); } Ist("füze: arama, 1,2 sn'de kilit, bırakınca atış", ara && f.Kilitli && f.Tetik(.016, false, false) == FuzeIstek.At); f.Kare(.016, false, true, false); Ist("füze: el boşalınca kilit düşer", f.Hedef == -1 && yol == -1);
        var z = new BulaniklikMotoru { Telefon = true }; bool v1 = z.Isabet(30, 60); double en = 0; z.Kare(1.0 / 60); for (int i = 0; i < 20; i++) { z.Kare(1.0 / 60); en = Math.Max(en, z.Bulanik); } for (int i = 0; i < 120; i++) z.Kare(1.0 / 60); z.Isabet(60, 60); z.Kare(.05); Ist("bulanıklık: 6 sn içinde ikinci kez yalnız kenar kararır", v1 && en > .9 && z.Bulanik == 0 && z.Perde > 0);
        { var g = new SavasCantasi(); g.Basla(new Dictionary<string, int>(), 150); g.Ekle("helmet3", 1, true, false); g.Ekle("armor3", 1, true, false); g.Ekle("canta3", 1, true, false); bool a1 = g.UstKask == "helmet3" && g.UstYelek == "armor3" && g.UstCanta == "canta3"; bool a2 = g.Birak("helmet2", 1) == 0 && g.Birak("helmet3", 1) == 1 && g.UstKask == null && !g.OtoAlinir("helmet3"); g.Yelek = 30; bool a3 = g.UstYelek == "armor3" && g.Birak("armor3", 1) == 1 && g.Yelek == 0 && g.UstYelek == null; for (int i = 0; i < 40; i++) { g.Ekle("med", 1, true, false); g.Ekle("nade", 1, true, false); } double yuk = g.Yuk; bool a4 = yuk > 150 && !g.CantaCikar && g.Birak("canta3", 1) == 0 && g.CantaSeviye == 3; g.Birak("med", 99); g.Birak("nade", 99); bool a5 = g.CantaCikar && g.Birak("canta3", 1) == 1 && g.CantaSeviye == 1; Ist("kask, yelek, çanta atılır; dolu çanta çıkmaz (" + a1 + a2 + a3 + a4 + a5 + " yük " + yuk + ")", a1 && a2 && a3 && a4 && a5); }
        var c = new SavasCantasi(); c.Basla(new Dictionary<string, int>(), 150); var T = new ToplamaSirasi(c); string al = ""; T.Al = (q, el) => { al += q.tur + " "; if (q.Silah) c.SilahAl(q.tur.Substring(2), -1, el); else c.Ekle(q.tur, q.adet, el, false); }; double ms = 1000; c.Simdi = () => ms; var Y = new List<YerdekiEsya> { new YerdekiEsya { id = "a", tur = "w_M416" }, new YerdekiEsya { id = "b", tur = "bandaj" }, new YerdekiEsya { id = "c", tur = "m_M416", adet = 60 } }; T.Al += (q, el) => Y.Remove(q);
        double ilk = 0, son = 0; for (int i = 0; i < 600; i++) { ms += 1000.0 / 60; T.Kare(1.0 / 60, ms, Y, true, false); if (al.Length > 0 && ilk == 0) ilk = ms - 1000; if (Y.Count == 0 && son == 0) son = ms - 1000; } Ist("hızlı toplama: önce bandaj 0,2 sn içinde, silah, sonra mermisi; üçü " + son.ToString("0") + " ms (" + al.Trim() + ", ilk " + ilk.ToString("0") + " ms)", Y.Count == 0 && al.StartsWith("bandaj") && al.IndexOf("w_M416", StringComparison.Ordinal) < al.IndexOf("m_M416", StringComparison.Ordinal) && ilk > 60 && ilk < 200 && son < 900);
        var p = new OptikMotoru(); for (int i = 0; i < 60; i++) p.Kare(1.0 / 60, true, "x6", 0, 0); p.Ayarla("x6", 3); for (int i = 0; i < 60; i++) p.Kare(1.0 / 60, true, "x6", 0, 0); Ist("optik: 6x 3'e iner, boru gözde", p.BuyutmeSu("x6") < 3.01 && p.K == 1 && p.Gorunur(false) == 1 && !p.SilahGorunur(true)); p.Atis(1); p.Kare(1.0 / 60, true, "x6", 0, 0); Ist("optik: atışta sarsılır ve cam ısınır", p.Ty > 0 && p.Isi > .4);
    }
}
