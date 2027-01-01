using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Lobide duran aracın seçimi: oyuncunun sahip olduğu bütün araçlar. Yalnız görünüştür, seçim cihazda saklanır.</summary>
    public sealed class LobiAracEkrani : OyunEkrani
    {
        public override bool Kaplar => false; public override int Kat => 104; public override Konu Konular => Konu.Hesap;
        public override Dugum Ciz()
        {
            string sec = O.LobiArac; float en = System.Math.Min(640, Y.En - Y.GS - Y.GR - 24); int k = en > 520 ? 4 : 3; var g = new Dugum().Izgara(k).Bosluk(8).Dis(8, 0); float w = (en - 30 - 8 * (k - 1)) / k;
            foreach (var e in O.LobiAraclari())
            {
                bool s = e.Id == sec; string id = e.Id;
                g.Ekle(Dugum.Sutun(Dugum.Satir(EsyaResim.Hak("a." + id, w * .84f, w * .44f)).Ortala().Boy(w * .48f), Dugum.Yaz(e.Ad, 14, Tip.C7, s ? "#ffb48a" : "#f3ead8").Lh(1.2f).Tek().YOrta()).Ic(6, 4).Kose(4).Zemin(s ? "linear-gradient(rgba(255,106,30,.28),rgba(120,40,10,.35))" : "linear-gradient(rgba(38,54,68,.85),rgba(18,28,38,.9))").Kenar(s ? 2 : 1, s ? "#ff6a1e" : "rgba(243,234,216,.3)").Tikla(() => { O.LobiAracSec(id); Kapat(); }).Ad("la_" + id));
            }
            return Oge.Kutu(Y, "LOBİ ARACI", Kapat, en, "larac", Dugum.Yaz("Seçtiğin araç lobide arkanda durur. Garajındaki bütün araçlar burada.", 12.5f, Tip.B5, "rgba(238,240,242,.7)").Lh(1.35f), g);
        }
    }

    public sealed partial class Oturum
    {
        // lobide durabilen kara araçları (3B modeli ve küçük resmi olanlar)
        static readonly string[] LobiSinif = { "sedan", "jip", "taksi", "motor", "zirh" };
        /// <summary>Oyuncunun lobiye koyabileceği araçlar.</summary>
        public List<Esya> LobiAraclari() { var L = new List<Esya>(); foreach (var s in LobiSinif) foreach (var e in EsyaKatalogu.Bolum("a:" + s)) if (Dolap.Acik(e)) L.Add(e); return L; }
        /// <summary>Lobide duran araç: seçilen, yoksa garajda kuşanılan, o da yoksa Toros.</summary>
        public string LobiArac
        {
            get
            {
                var e = EsyaKatalogu.Bul("a:" + Y.Cihaz.Oku("lobiArac", "")); if (e != null && System.Array.IndexOf(LobiSinif, e.Bolum) >= 0 && Dolap.Acik(e)) return e.Id;
                foreach (var s in LobiSinif) { string t = Dolap.Arac(s); if (t.Length > 0) return t; } return "Toros";
            }
        }
        public void LobiAracSec(string id) { var e = EsyaKatalogu.Bul("a:" + id); if (e == null || System.Array.IndexOf(LobiSinif, e.Bolum) < 0 || !Dolap.Acik(e)) return; Y.Cihaz.Yaz("lobiArac", id); if (LobiSahne != null) LobiSahne.Tazele(); Duyur(Konu.Hesap); }
    }
}
