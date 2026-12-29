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
            bool dar = H.Y.En <= 760, kis = H.Y.Boy <= 380; float w = dar ? 140 : kis ? 152 : 158, r = kis ? 39 : 43, enCok = kis ? 117 : 129; bool ozel = H.Duzen.Ozel("pick"); Dugum Koy(Dugum d, float b) => ozel ? d.Mutlak(y - b / 2, float.NaN, float.NaN, x - w / 2).Olcek(s) : d.Mutlak(40 + H.Y.GU, (dar ? 224 : 234) + H.Y.GR); // stil96.css
            if (kapali) return Koy(Dugum.Satir(Dugum.Yaz("Yerde " + L.Count, 13, Tip.C7, "#fff").Tek().Lh(1), Dugum.Sim("ok_yukari", 10, "#fff").Don(180)).Diz(Hiza.Orta).Bosluk(5).Boy(26).Ic(0, 10).Zemin("rgba(14,17,20,.72)").Kose(3).Tikla(() => Kucult(false)).Ad("yerAc"), 26);
            float lb = Mathf.Min(enCok, L.Count * r); var li = Dugum.Sutun().Boy(lb).Kaydir("yer"); foreach (var e in L)
            {
                string an = e.anahtar; string alt = Alt(e.id); var d = Dugum.Satir(Dugum.Satir(Resim(e.id).En(kis ? 42 : 48).Boy(r - 6)).Ortala().En(kis ? 46 : 52).Kucul(0), Dugum.Sutun(Dugum.Yaz(Ad(e), 12.5f, Tip.C7, "#14181b").Lh(1.02f).Satirlar(2), alt != null ? Dugum.Yaz(alt, 10.5f, Tip.C6, "#565c61").Tek().Lh(1.05f) : null).Bosluk(2).Esne().EnAz(0).Ic(kis ? 4 : 6, 6, 0, 5)).Diz(Hiza.Esnet).Boy(r).Kucul(0).Zemin("linear-gradient(100deg,rgba(226,229,231,.95),rgba(250,251,251,.95) 42%,rgba(240,242,243,.93))").Tikla(() => H.Islem.Al(an)).Ad("yer:" + an);
                if (e != L[L.Count - 1]) d.Ekle(new Dugum().Zemin("rgba(38,42,46,.72)").Boy(1.5f).Mutlak(float.NaN, 0, 0, 0)); if (e.adet > 1) d.Ekle(Dugum.Yaz(Sayilar.Al(e.adet), 14, Tip.C7, "#14181b").Tek().Lh(1).Mutlak(float.NaN, 6, 4)); li.Ekle(d);
            }
            li.Golge("0 0 0 1.5px rgba(38,42,46,.75)"); return Koy(Dugum.Sutun(Dugum.Satir(Dugum.Yaz("Yerde:", 15, Tip.C7, "#fff").Tek().Lh(1).YGolge("0 1px 2px #000").Esne(), Dugum.Satir(Dugum.Satir(Dugum.Sim("carpi", 11)).Ortala().Kare(25).Kose(12.5f).Zemin("rgba(46,52,58,.78)").Golge("inset 0 0 0 1px rgba(255,255,255,.22)")).Ortala().En(38).Boy(28).Dis(0, -5, 0, 0).Tikla(() => Kucult(true)).Ad("yerX")).Diz(Hiza.Orta).Boy(28).Ic(0, 0, 3, 1).Kucul(0), li).En(w), lb + 28);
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
