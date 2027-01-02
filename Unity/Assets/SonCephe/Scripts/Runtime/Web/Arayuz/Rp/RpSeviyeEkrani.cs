using System;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>UC ile RP seviyesi alma: adet, tutar ve bakiye (tasarım: Pencere). Seviye ve UC yalnız sunucu yanıtıyla değişir; yanıt yolda kaybolursa yeniden denemek ikinci kez UC çekmez.</summary>
    public sealed class RpSeviyeEkrani : Sayfa
    {
        int adet = 1;
        public override bool Kaplar => false; public override int Kat => 105; public override Canli Giris => Canli.Buyu; public override Konu Konular => Konu.Rp | Konu.Cuzdan;
        Rp R => A.Rp; int EnCok => Math.Max(0, R.EnSeviye - R.Seviye);
        public override void Acildi() { if (R.BelirsizSeviye > 0) adet = R.BelirsizSeviye; }
        void Sec(int n) { adet = Math.Max(1, Math.Min(EnCok, n)); Y.Cihaz.Tik(); Yenile(); }

        public override Dugum Ciz()
        {
            if (EnCok == 0) return new Dugum().Dolu(); adet = Math.Min(adet, EnCok); long tutar = (long)adet * R.SeviyeFiyati; bool belirsiz = R.BelirsizSeviye == adet, yeter = A.Cuzdan.Uc >= tutar || belirsiz; var d = new Pencere(Y, "sv"); float p = d.p; string uyr = yeter ? "#fdf3d8" : "#ff8f86"; Action kapa = () => { if (!Mesgul) Kapat(); };
            d.Koy(d.Sira(0, d.Krem("SEVİYE SATIN AL", 77).Italik()), 650, 126, 542, 92); d.Koy(new Dugum().Tikla(kapa), 1356, 110, 98, 92).Ad("kapat");
            Dugum No(int n) => d.Sira(0, d.T(n.ToString(), n > 99 ? 46 : 62)); d.Koy(No(R.Seviye), 650, 262, 104, 76); d.Koy(No(R.Seviye + adet), 1088, 262, 104, 76); d.Koy(d.Sira(14, d.T("+" + adet, 66).Italik(), d.T("seviye", 56).Italik()), 786, 226, 250, 74);
            void Ay(int n, float x, float w, string ad) { bool ok = adet + n >= 1 && adet + n <= EnCok; d.Koy(new Dugum().Kose(12 * p).Zemin(ok ? "rgba(0,0,0,0)" : "rgba(38,10,46,.6)").Tikla(() => Sec(adet + n)).Etkin(ok), x, 254, w, 92).Ad(ad); } Ay(-1, 492, 102, "eksi"); Ay(1, 1263, 96, "arti");
            var H = new (int n, float x, float w)[] { (1, 434, 228), (5, 682, 232), (10, 934, 221), (EnCok, 1175, 241) }; int sc = Array.FindIndex(H, h => h.n == adet);
            for (int i = 0; i < 4; i++) { var (n, x, w) = H[i]; bool s = i == sc, son = i == 3; var k = d.Sira(0, d.T(son ? R.EnSeviye + "’e kadar" : "+" + n, son ? s ? 42 : 47 : 55).Dis(0, son && s ? w * .12f * p : 0, 0, 0)).Tikla(() => Sec(n)).Etkin(n <= EnCok); if (s) d.Koy(Pencere.R("pn_sec"), x - w * .062f, 394 - 13.3f, w * 1.126f, 125); d.Koy(k, x, 394, w, 95).Ad("n" + (son ? 100 : n)); }
            Dugum Tt(string a, long v, string r) => d.Sira(14, d.T(a, 50, r, Tip.C6), d.Resim("uclev", 98, 56), d.T(Kit.Sayi(v), 50, r)); d.Koy(Tt("Tutar", tutar, "#fdf3d8"), 446, 526, 470, 74); d.Koy(Tt("Bakiye", A.Cuzdan.Uc, uyr), 916, 526, 494, 74);
            d.Koy(d.Sira(0, d.Krem("İptal", 64).Italik()).Kose(12 * p).Tikla(kapa), 440, 640, 441, 107).Ad("iptal"); d.Koy(d.Sira(30, d.Sim("mz_canta", 64, "#ffe9d2"), d.Krem(!yeter ? "UC AL" : Mesgul ? "Alınıyor…" : belirsiz ? "Yeniden Dene" : "Satın Al", 64).Italik()).Kose(12 * p).Tikla(yeter ? (Action)SatinAl : () => { Kapat(); O.Sayfa("uc"); }).Etkin(!Mesgul), 925, 640, 492, 107).Ad(yeter ? "satinal" : "ucal");
            return d.Bitir("#1d0b26", kapa);
        }
        void SatinAl() => Is(async () => { int s0 = R.Seviye; int s = await R.SeviyeAl(adet); Kapat(); Y.Cihaz.Titret(40); if (s > s0) RpEkrani.SeviyeGoster(O, s0, s); }, s => { Y.Uyari(R.BelirsizSeviye > 0 ? "Sonuç gelmedi. Yeniden denersen ikinci kez UC çekilmez." : s); if (Acik) Yenile(); });
    }
}
