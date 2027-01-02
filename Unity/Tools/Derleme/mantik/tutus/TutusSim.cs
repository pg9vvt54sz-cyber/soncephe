// Silahlı duruşun motorsuz sınaması: klibin iskelet pozu + LobiTutus.Mac → kemiklerin ve silahın dünya yeri. Girdi ve çıktı tutus_sim.py'dedir.
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Text; using UnityEngine; using SonCephe.Map; using SonCephe.Web; using SonCephe.Web.Hareket; using SonCephe.Web.Silah; using SonCephe.Web.Arayuz.Sahneler;
static class TutusSim
{
    static float F(Dictionary<string, object> d, string k, float y = 0) => WebTablo.F(d, k, y);
    static Quaternion A(double r, Vector3 e) => Quaternion.AngleAxis((float)(r * 57.29577951308232), e);
    static int Main(string[] a)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; Icerik.Kok = a[0]; TutusVeri.Yukle().Wait(); SilahVeri.Yukle().Wait(); LobiTutus.Yukle().Wait(); var j = WebTablo.Coz(File.ReadAllText(a[1])); string kar = WebTablo.S(j, "kar"), sil = WebTablo.S(j, "silah"); bool lobi = WebTablo.B(j, "lobi");
        var L = SCJson.L(SCJson.Get(j, "kemik")); var T = new Transform[L.Count]; var ad = new Dictionary<string, Transform>(); var kok = new Transform { name = "Kok" };
        for (int i = 0; i < T.Length; i++) { var d = SCJson.O(L[i]); int u = WebTablo.I(d, "ust", -1); T[i] = new Transform { name = WebTablo.S(d, "ad"), parent = u < 0 ? kok : T[u] }; ad[T[i].name] = T[i]; var p = WebTablo.Sayilar(d["p"]); T[i].localPosition = WebKoordinat.Nokta(p[0], p[1], p[2]); var q = WebTablo.Sayilar(d["q"]); T[i].localRotation = WebKoordinat.Donus(q[0], q[1], q[2], q[3]); }
        Transform K(string n) => ad.TryGetValue(n, out var t) ? t : null; var tut = new LobiTutus(); var b = SilahVeri.Bul(sil); bool bic = sil.StartsWith("Bicak_"); var tt = bic ? new SilahTutus { sag = TutusVeri.Bicak(kar, sil.Substring(6)) ?? TutusVeri.Bicak("Erkek", sil.Substring(6)) } : TutusVeri.Bul(kar, sil); if (lobi) tut.Kur(new SonCephe.Web.Karakter.KarakterGorunum { Karakter = kar, Kok = kok, Bul = K }); else tut.Kur(kar, kok, K); if (!tut.Hazir && !lobi) { Console.WriteLine("tutuş kurulamadı"); return 1; }
        var ust = new UstGovde(); var o = new StringBuilder("["); bool ilk = true; double enSol = 0;
        foreach (var k in SCJson.L(SCJson.Get(j, "kare")))
        {
            var d = SCJson.O(k); var Q = SCJson.L(d["q"]); for (int i = 0; i < T.Length; i++) { var q = WebTablo.Sayilar(Q[i]); T[i].localRotation = WebKoordinat.Donus(q[0], q[1], q[2], q[3]); } var hp = WebTablo.Sayilar(d["hip"]); K("Hips").localPosition = WebKoordinat.Nokta(hp[0], hp[1], hp[2]);
            float dt = F(d, "dt", 1f / 30), nis = F(d, "nisan"), pit = F(d, "pitch"); if (bic) { Bicak(K, tt.sag, (int)F(d, "no"), F(d, "evre"), sil.EndsWith("karambit")); tut.Kavra(tt.sag, 1f); } else if (lobi) { tut.Kare(sil, 1f); }
            else
            {
                ust.Kare(dt, new UstGovde.Girdi { pitch = pit, nis = nis, el = 1, yat = F(d, "yat"), com = F(d, "com"), dep = F(d, "depar"), ads = nis > .9f, atis = F(d, "atis") > 0, sinif = SilahSinifi.Taarruz });
                var g = new LobiTutus.MacGirdi { dt = dt, hiz = F(d, "hiz"), yon = F(d, "yon"), evre = F(d, "evre"), com = F(d, "com"), yat = F(d, "yat"), surun = F(d, "surun"), hava = F(d, "hava"), nisan = nis, depar = F(d, "depar"), dolum = F(d, "dolum", -1), cek = -1, koy = -1, incele = F(d, "incele", -1), duvar = F(d, "duvar"), atisGecen = 9, tetik = nis > .5f, ust = ust, bak = new Vector3(0, Mathf.Sin(pit), Mathf.Cos(pit)) };
                void Don(string n, Quaternion q) { var t = K(n); t.rotation = q * t.rotation; } var bas = K("Head"); { float gd = LobiTutus.GovdeDik(K("Neck").position - K("Spine").position, Vector3.up, Vector3.forward, F(d, "com")); var gq = A(-gd / 3, Vector3.right); Don("Spine", gq); Don("Chest", gq); Don("UpperChest", gq); gq = A(gd * .5f, Vector3.right); Don("Neck", gq); Don("Head", gq); } { float bd = LobiTutus.BasDuz(K("Yuva_Kafa").forward, LobiTutus.BasEgik(g, 1f), F(d, "zip")); Don("Neck", A(bd * .5f, Vector3.right)); Don("Head", A(bd * .5f, Vector3.right)); } var h0 = bas.rotation; var w = tut.Gogus(b, g, 1f); var p3 = Quaternion.Slerp(Quaternion.identity, w, 1f / 3); Don("Spine", p3); Don("Chest", p3); Don("UpperChest", p3); Don("Neck", Quaternion.Slerp(Quaternion.identity, h0 * Quaternion.Inverse(bas.rotation), .5f)); bas.rotation = h0; tut.GogusSon();
                Vector3 yuk = Vector3.up, ile = Vector3.forward, sag = Vector3.right; var top = A(-ust.yan, ile) * A(-ust.donus, yuk) * A(-ust.gov + ust.oneri, sag); p3 = Quaternion.Slerp(Quaternion.identity, top, 1f / 3); Don("Spine", p3); Don("Chest", p3); Don("UpperChest", p3); p3 = Quaternion.Slerp(Quaternion.identity, A(ust.yan * .45 - .13 * ust.Ads, ile) * A(ust.donus * .7, yuk) * A(-(ust.bas - ust.gov) - ust.oneri * .5 + .10 * ust.Ads + LobiTutus.BasEgik(g, 1f), sag), .5f); Don("Neck", p3); Don("Head", p3);
                tut.Mac(b, tt, g, 1f, top);
            }
            var el = K("Right_Hand"); var iq = Quaternion.Inverse(tt.sag.donus); var c = tut.SilahEkDonus; var wq = el.rotation * c * iq; var wp = el.position + el.rotation * (c * (iq * -tt.sag.yer) + tut.SilahEkYer); var so = bic ? default : K("Left_Hand").position - (wp + wq * tt.sol.yer); if (bic) { var bn = wq * Vector3.forward; Console.WriteLine($"{WebTablo.S(d, "ad"),-10} bıçak ({wp.x:0.00},{wp.y:0.00},{wp.z:0.00}) uç ({bn.x:0.00},{bn.y:0.00},{bn.z:0.00}) yolda sapma {s_Sap * 100:0.0} cm"); Yaz(o, ref ilk, wp, wq, T); continue; }
            if (F(d, "dolum", -1) < 0 && F(d, "surun") <= 0) enSol = Math.Max(enSol, so.magnitude); var nm = wq * Vector3.forward; var yk = wq * Vector3.up;
            Console.WriteLine($"{WebTablo.S(d, "ad"),-10} namlu ({nm.x:0.00},{nm.y:0.00},{nm.z:0.00}) üst.y {yk.y:0.00} kabza ({(wp + wq * b.kabza).x:0.00},{(wp + wq * b.kabza).y:0.00},{(wp + wq * b.kabza).z:0.00}) sol el sapması {so.magnitude * 100:0.0} cm bilek sağ {tut.Bilek(true).x:0}/{tut.Bilek(true).y:0} sol {tut.Bilek(false).x:0}/{tut.Bilek(false).y:0}");
            Yaz(o, ref ilk, wp, wq, T);
        }
        File.WriteAllText(a[2], o.Append("]").ToString()); Console.WriteLine($"en büyük sol el sapması {enSol * 100:0.0} cm"); return 0;
    }
    static void Yaz(StringBuilder o, ref bool ilk, Vector3 wp, Quaternion wq, Transform[] T) { o.Append(ilk ? "" : ",").Append("{\"silah\":[" + S(wp) + "," + S(wq) + "],\"k\":["); ilk = false; for (int i = 0; i < T.Length; i++) o.Append(i > 0 ? "," : "").Append("[" + S(T[i].position) + "," + S(T[i].rotation) + "]"); o.Append("]}"); }
    // HareketIK.Bicak ile aynı sıra
    static float s_Sap;
    static void Bicak(Func<string, Transform> K, ElTutus t, int no, float evre, bool ters)
    {
        void Don(string n, Quaternion q) { var x = K(n); if (x != null) x.rotation = q * x.rotation; } void Yana(float w) { Don("Right_UpperArm", A(.17 * w, Vector3.forward)); Don("Right_Hand", A(.55 * w, Vector3.up)); }
        s_Sap = 0; if (no == 0) { Yana(1f); return; } Transform a = K("Right_UpperArm"), b = K("Right_LowerArm"), c = K("Right_Hand"); float kol = Vector3.Distance(a.position, b.position) + Vector3.Distance(b.position, c.position); BicakYolu.Poz(no, evre, ters, kol, out var yer, out var don, out float g, out float w);
        var p3 = A(g * w / 3, Vector3.up); Don("Spine", p3); Don("Chest", p3); Don("UpperChest", p3); Don("Head", A(-g * .8 * w, Vector3.up)); Yana(1f - w); yer = a.position + yer; BicakYolu.El(t, yer, don, out var el, out var ed); var h = Vector3.Lerp(c.position, el, w); Ik(a, b, c, h); c.rotation = Quaternion.Slerp(c.rotation, ed, w); s_Sap = Vector3.Distance(c.position, h);
    }
    static void Ik(Transform A, Transform B, Transform C, Vector3 hedef)
    {
        Vector3 a = A.position, b = B.position, c = C.position; float ab = Vector3.Distance(a, b), bc = Vector3.Distance(b, c), at = Mathf.Clamp(Vector3.Distance(a, hedef), Mathf.Abs(ab - bc) + .002f, (ab + bc) * .9985f); var e = Vector3.Cross(b - a, c - b).normalized; float g0 = Ac(ab, bc, Vector3.Distance(a, c)), g1 = Ac(ab, bc, at); B.rotation = Quaternion.AngleAxis((g0 - g1) * Mathf.Rad2Deg, e) * B.rotation;
        Vector3 u = (C.position - a).normalized, v = (hedef - a).normalized; A.rotation = Quaternion.AngleAxis(Mathf.Acos(Mathf.Clamp(Vector3.Dot(u, v), -1f, 1f)) * Mathf.Rad2Deg, Vector3.Cross(u, v)) * A.rotation;
    }
    static float Ac(float ab, float bc, float ac) => Mathf.Acos(Mathf.Clamp((ab * ab + bc * bc - ac * ac) / (2f * ab * bc), -1f, 1f));
    static string S(Vector3 v) => $"{v.x:0.#####},{v.y:0.#####},{v.z:0.#####}"; static string S(Quaternion q) => $"{q.x:0.######},{q.y:0.######},{q.z:0.######},{q.w:0.######}";
}
