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
        Transform K(string n) => ad.TryGetValue(n, out var t) ? t : null; var tut = new LobiTutus(); var b = SilahVeri.Bul(sil); var tt = TutusVeri.Bul(kar, sil); if (lobi) tut.Kur(new SonCephe.Web.Karakter.KarakterGorunum { Karakter = kar, Kok = kok, Bul = K }); else tut.Kur(kar, kok, K); if (!tut.Hazir && !lobi) { Console.WriteLine("tutuş kurulamadı"); return 1; }
        var ust = new UstGovde(); var o = new StringBuilder("["); bool ilk = true; double enSol = 0;
        foreach (var k in SCJson.L(SCJson.Get(j, "kare")))
        {
            var d = SCJson.O(k); var Q = SCJson.L(d["q"]); for (int i = 0; i < T.Length; i++) { var q = WebTablo.Sayilar(Q[i]); T[i].localRotation = WebKoordinat.Donus(q[0], q[1], q[2], q[3]); } var hp = WebTablo.Sayilar(d["hip"]); K("Hips").localPosition = WebKoordinat.Nokta(hp[0], hp[1], hp[2]);
            float dt = F(d, "dt", 1f / 30), nis = F(d, "nisan"), pit = F(d, "pitch"); if (lobi) { tut.Kare(sil, 1f); }
            else
            {
                ust.Kare(dt, new UstGovde.Girdi { pitch = pit, nis = nis, el = 1, yat = F(d, "yat"), com = F(d, "com"), dep = F(d, "depar"), ads = nis > .9f, atis = F(d, "atis") > 0, sinif = SilahSinifi.Taarruz });
                var g = new LobiTutus.MacGirdi { dt = dt, hiz = F(d, "hiz"), yon = F(d, "yon"), evre = F(d, "evre"), com = F(d, "com"), yat = F(d, "yat"), surun = F(d, "surun"), hava = F(d, "hava"), nisan = nis, depar = F(d, "depar"), dolum = F(d, "dolum", -1), cek = -1, koy = -1, incele = F(d, "incele", -1), duvar = F(d, "duvar"), atisGecen = 9, tetik = nis > .5f, ust = ust, bak = new Vector3(0, Mathf.Sin(pit), Mathf.Cos(pit)) };
                void Don(string n, Quaternion q) { var t = K(n); t.rotation = q * t.rotation; } var bas = K("Head"); { float bd = LobiTutus.BasDuz(K("Yuva_Kafa").forward, LobiTutus.BasEgik(g, 1f), F(d, "zip")); Don("Neck", A(bd * .5f, Vector3.right)); Don("Head", A(bd * .5f, Vector3.right)); } var h0 = bas.rotation; var w = tut.Gogus(b, g, 1f); var p3 = Quaternion.Slerp(Quaternion.identity, w, 1f / 3); Don("Spine", p3); Don("Chest", p3); Don("UpperChest", p3); Don("Neck", Quaternion.Slerp(Quaternion.identity, h0 * Quaternion.Inverse(bas.rotation), .5f)); bas.rotation = h0; tut.GogusSon();
                Vector3 yuk = Vector3.up, ile = Vector3.forward, sag = Vector3.right; var top = A(-ust.yan, ile) * A(-ust.donus, yuk) * A(-ust.gov + ust.oneri, sag); p3 = Quaternion.Slerp(Quaternion.identity, top, 1f / 3); Don("Spine", p3); Don("Chest", p3); Don("UpperChest", p3); p3 = Quaternion.Slerp(Quaternion.identity, A(ust.yan * .45 - .13 * ust.Ads, ile) * A(ust.donus * .7, yuk) * A(-(ust.bas - ust.gov) - ust.oneri * .5 + .10 * ust.Ads + LobiTutus.BasEgik(g, 1f), sag), .5f); Don("Neck", p3); Don("Head", p3);
                tut.Mac(b, tt, g, 1f, top);
            }
            var el = K("Right_Hand"); var iq = Quaternion.Inverse(tt.sag.donus); var c = tut.SilahEkDonus; var wq = el.rotation * c * iq; var wp = el.position + el.rotation * (c * (iq * -tt.sag.yer) + tut.SilahEkYer); var so = K("Left_Hand").position - (wp + wq * tt.sol.yer);
            if (F(d, "dolum", -1) < 0 && F(d, "surun") <= 0) enSol = Math.Max(enSol, so.magnitude); var nm = wq * Vector3.forward; var yk = wq * Vector3.up;
            Console.WriteLine($"{WebTablo.S(d, "ad"),-10} namlu ({nm.x:0.00},{nm.y:0.00},{nm.z:0.00}) üst.y {yk.y:0.00} kabza ({(wp + wq * b.kabza).x:0.00},{(wp + wq * b.kabza).y:0.00},{(wp + wq * b.kabza).z:0.00}) sol el sapması {so.magnitude * 100:0.0} cm bilek sağ {tut.Bilek(true).x:0}/{tut.Bilek(true).y:0} sol {tut.Bilek(false).x:0}/{tut.Bilek(false).y:0}");
            o.Append(ilk ? "" : ",").Append("{\"silah\":[" + S(wp) + "," + S(wq) + "],\"k\":["); ilk = false; for (int i = 0; i < T.Length; i++) o.Append(i > 0 ? "," : "").Append("[" + S(T[i].position) + "," + S(T[i].rotation) + "]"); o.Append("]}");
        }
        File.WriteAllText(a[2], o.Append("]").ToString()); Console.WriteLine($"en büyük sol el sapması {enSol * 100:0.0} cm"); return 0;
    }
    static string S(Vector3 v) => $"{v.x:0.#####},{v.y:0.#####},{v.z:0.#####}"; static string S(Quaternion q) => $"{q.x:0.######},{q.y:0.######},{q.z:0.######},{q.w:0.######}";
}
