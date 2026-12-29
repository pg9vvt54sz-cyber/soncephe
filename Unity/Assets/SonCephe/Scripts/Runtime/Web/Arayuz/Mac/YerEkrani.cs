using System.Collections.Generic;
using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Yakındaki eşyaların listesi (#pick, web/yerde.js) ve açık ölüm/yardım sandığı (#sandik, web/kutu.js). Dokunulan eşya alınır; ✕ listeyi "Yerde N" düğmesine küçültür ve bu seçim hatırlanır.</summary>
    public sealed class YerEkrani : HudEkrani
    {
        public override int Kat => -7; int surum = -1, sandik = -1; bool var, kapali; readonly List<YerEsyasi> L = new List<YerEsyasi>(); float x, y, s;
        public override void Acildi() { kapali = H.Yerel.Oku("yerde", "acik") == "kapali"; }
        static string Kalibre(string id) { var v = id.StartsWith("m_", System.StringComparison.Ordinal) ? Web.Silah.SilahVeri.Bul(id.Substring(2)) : null; return id.StartsWith("mermi:", System.StringComparison.Ordinal) ? id.Substring(6) : v != null ? v.kalibre : null; }
        // sol kenar rengi ve açıklama (game.js yerdeKur renk, alt)
        static Renk Kenar(string id) { string k = Kalibre(id); if (k != null) return CantaEkrani.MermiRengi(k); return id.StartsWith("w_", System.StringComparison.Ordinal) ? "#7fc4ff" : id == "med" || id == "bandaj" || id == "enerji" ? "#7de07f" : "#ffc94d"; }
        static readonly Dictionary<string, string> Aciklama = new Dictionary<string, string> { { "med", "Canı yeniler" }, { "bandaj", "Canın bir kısmını yeniler" }, { "enerji", "Enerji verir" }, { "armor", "Gövdeyi korur" }, { "armor3", "Gövdeyi en iyi korur" }, { "helmet1", "Başı biraz korur" }, { "helmet2", "Başı korur" }, { "helmet3", "Başı en iyi korur" }, { "kamo_t", "Toprakta seçilmen zorlaşır" }, { "kamo_y", "Otta seçilmen zorlaşır" }, { "canta2", "Daha çok eşya taşır" }, { "canta3", "En çok eşya taşır" } };
        static string Alt(string id) { if (id.StartsWith("w_", System.StringComparison.Ordinal)) { var v = Web.Silah.SilahVeri.Bul(id.Substring(2)); return v != null ? v.kalibre + " mermi kullanır" : null; } return Aciklama.TryGetValue(id, out var a) ? a : null; }
        static string Ad(YerEsyasi e) => string.IsNullOrEmpty(e.ad) ? MacHud.EsyaAd(e.id) : e.ad;
        static Dugum Resim(string id) => Dugum.Res(MacResim.Esya(id), Sigdir.Icer);

        public override Dugum Ciz()
        {
            surum = D.yakinSurumu; sandik = D.sandikSurumu; var = Gorunur; var k = Yuzey(); if (!var) return k; if (D.sandikAdi.Length > 0) k.Ekle(Sandik()); L.Clear(); foreach (var e in D.yakinda) if (!e.sandikta || D.sandikAdi.Length == 0) L.Add(e);
            L.Sort((a, b) => { int c = (b.onerilen ? 1 : 0) - (a.onerilen ? 1 : 0); return c != 0 ? c : a.uzaklik.CompareTo(b.uzaklik); }); if (L.Count > 12) L.RemoveRange(12, L.Count - 12); if (L.Count > 0 && H.YerBul("pick", out x, out y, out s, out _)) k.Ekle(Liste()); return k;
        }
        Dugum Liste()
        {
            bool dar = H.Y.En <= 760; float w = dar ? 126 : 144, r = H.Y.Boy <= 380 ? 32 : 37, enCok = H.Y.Boy <= 380 ? 132 : 152; if (kapali) return Dugum.Satir(Dugum.Yaz("Yerde " + L.Count, 13, Tip.C7, "#fff").Tek().Lh(1), Dugum.Sim("ok_yukari", 10, "#fff").Don(180)).Diz(Hiza.Orta).Bosluk(5).Boy(26).Ic(0, 10).Zemin("rgba(14,17,20,.72)").Kose(3).Mutlak(y - 13, float.NaN, float.NaN, x - w / 2).Olcek(s).Tikla(() => Kucult(false)).Ad("yerAc");
            float lb = Mathf.Min(enCok, L.Count * (r + 1)); var li = Dugum.Sutun().Boy(lb).Kaydir("yer"); foreach (var e in L)
            {
                string an = e.anahtar; string alt = Alt(e.id); var d = Dugum.Satir(Dugum.Satir(Resim(e.id).En(40).Boy(r - 4)).Ortala().En(42).Kucul(0).Zemin("rgba(20,25,29,.5)"), Dugum.Sutun(Dugum.Yaz(Ad(e), 13, Tip.C7, "#14181b").Lh(1).Satirlar(2), alt != null ? Dugum.Yaz(alt, 10.5f, Tip.C6, "#3a4146").Tek().Lh(1.05f) : null).Dagit(Dagit.Orta).Esne().EnAz(0).Ic(0, e.adet > 1 ? 24 : 4, 0, 6)).Diz(Hiza.Esnet).Boy(r).Kucul(0).Dis(0, 0, 1, 0).Zemin(e.onerilen ? "linear-gradient(90deg,rgba(255,214,110,.95),rgba(240,232,208,.9))" : "rgba(232,235,236,.86)").Tikla(() => H.Islem.Al(an)).Ad("yer:" + an);
                d.kS = 3; d.kenarRenkS = Kenar(e.id); if (e.adet > 1) d.Ekle(Dugum.Yaz(Sayilar.Al(e.adet), 13, Tip.C7, "#14181b").Tek().Lh(1).Mutlak(float.NaN, 5, 3)); li.Ekle(d);
            }
            return Dugum.Sutun(Dugum.Satir(Dugum.Yaz("Yerde:", 13, Tip.C7, "#fff").Tek().Lh(1).YGolge("0 1px 2px #000").Esne(), Dugum.Satir(Dugum.Sim("carpi", 9)).Ortala().Kare(19).Kose(9.5f).Zemin("rgba(12,15,18,.7)").Tikla(() => Kucult(true)).Ad("yerX")).Diz(Hiza.Orta).Boy(24).Kucul(0), li).En(w).Mutlak(y - (lb + 24) / 2, float.NaN, float.NaN, x - w / 2).Olcek(s);
        }
        void Kucult(bool k) { kapali = k; H.Yerel.Yaz("yerde", k ? "kapali" : "acik"); Yenile(); }
        Dugum Sandik()
        {
            float w = Mathf.Max(236, Mathf.Min(312, H.Y.En - 420)); int n = D.sandikta.Count; var g = new Dugum().Izgara(3).Bosluk(4); foreach (var e in D.sandikta) { string an = e.anahtar; g.Ekle(Dugum.Sutun(Resim(e.id).EnY(100).Boy(33), Dugum.Yaz(Ad(e), 11, Tip.C6, "#eef0f2").YOrta().Satirlar(2).Lh(1)).Diz(Hiza.Esnet).Dagit(Dagit.Orta).Bosluk(2).Boy(64).Ic(3).Kose(3).Zemin(e.onerilen ? "rgba(255,200,61,.2)" : "rgba(255,255,255,.07)").Ekle(e.adet > 1 ? Dugum.Yaz(Sayilar.Al(e.adet), 12, Tip.C7, "#ffd777").Tek().Lh(1).Mutlak(3, 4) : null).Tikla(() => H.Islem.Al(an)).Ad("sn:" + an)); }
            float boy = Mathf.Min(H.Y.Boy - 130, 34 + 10 + Mathf.CeilToInt(n / 3f) * 68); return Dugum.Sutun(Dugum.Satir(Dugum.Yaz(D.sandikAdi, 14, Tip.C7, "#fff").Tek().Lh(1).EnAz(0), Dugum.Yaz(n + " eşya", 12, Tip.C6, "#a9b5be").Tek().Lh(1).Esne(), H.Ek != null && n > 1 ? Dugum.Yaz("Hepsini al", 12, Tip.C7, "#1b1305").Tek().Lh(22 / 12f).Ic(0, 8).Kose(3).Zemin("#f1b62c").Tikla(H.Ek.HepsiniAl).Ad("snH") : null, Dugum.Satir(Dugum.Sim("carpi", 13)).Ortala().En(34).Boy(30).Tikla(() => H.Islem.Eylem("sandik_kapat")).Ad("snX")).Diz(Hiza.Orta).Bosluk(8).Boy(34).Kucul(0).Ic(0, 0, 0, 10), Dugum.Sutun(g).Esne().BoyAz(0).Kaydir("sn").Ic(0, 6, 6, 6))
                .Mutlak(46 + H.Y.GU, 252 + H.Y.GR).En(w).Boy(boy).Zemin("rgba(16,19,22,.84)").KenarU(2, "#6be36f").Tikla(() => { }, true).Ad("sandik");
        }
        bool Gorunur => H.Gorunur("bBag") && !H.Aracta && !H.Havanda && !H.Izle && !H.Duzenleniyor && H.Y.Bul<CantaEkrani>() == null && H.Y.Bul<BuyukHaritaEkrani>() == null;
        public override void Kare(float dt) { if (dt > 0 && (surum != D.yakinSurumu || sandik != D.sandikSurumu || var != Gorunur)) Yenile(); }
    }
}
