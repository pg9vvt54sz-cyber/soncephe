using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Sahneye dokununca karakterin hareket yapması (ILobiSahne'nin eki).</summary>
    public interface ILobiDokunus { void Dokun(); }

    /// <summary>Fatih lobiye girince üstten geçen altın şerit (web/stil49.css #fatGir): 4,3 sn durur; aynı anda birkaç Fatih gelirse sırayla. Dokunmayı engellemez.</summary>
    public sealed class FatihSeridi : Ekran
    {
        string ad; double t; bool caldi; static readonly Queue<string> sira = new Queue<string>(); public override bool Kaplar => false; public override int Kat => 90; public override Canli Giris => Canli.YukaridanGel;
        public static void Goster(ArayuzYonetici y, string ad) { if (y.Bul<FatihSeridi>() != null) sira.Enqueue(ad); else y.Ac(new FatihSeridi { ad = ad }); }
        public override Dugum Ciz()
        {
            bool buyuk = Y.Boy > 520; float u = Y.U, h = buyuk ? 72 * u : 62, r = buyuk ? 70 * u : 62, b = buyuk ? 29 * u : 25, k = buyuk ? 15 * u : 13; string alt = "#ffe9a6";
            var zemin = new Dugum().Mutlak(7, 0, 7, 0).Zemin("linear-gradient(90deg,rgba(59,31,0,0),#3b1f00 6%,#a35c06 26%,#e9a21c 52%,#a35c06 78%,#3b1f00 94%,rgba(59,31,0,0))").KenarU(2, alt).KenarA(2, alt);
            var parla = new Dugum().Mutlak(7, float.NaN, 7, 0).En(90).Zemin("linear-gradient(105deg,transparent 30%,rgba(255,255,255,.55) 50%,transparent 70%)").Canlandir(Canli.SoldanGel, 1.5f, .5f);
            return new Dugum().Dolu().Ekle(Dugum.Satir(Dugum.Satir(zemin, parla, Dugum.Satir(Oge.Rozet(100, r * .82f, false)).Ortala().Kare(r).Kucul(0).Canlandir(Canli.Buyu, .7f, .25f),
                Dugum.Sutun(Dugum.Yaz(ad, b, Tip.O7, "#fff").Lh(1.08f).Tek().YGolge("0 2px 0 #5a2c00,0 0 12px rgba(255,220,120,.8)").EnCok(Y.En * .62f - r - 104), Dugum.Satir(Dugum.Yaz("GEÇİLMEZ", k, Tip.C7, "#fff6c9").Lh(1.35f).Tek().YGolge("0 1px 2px #4a2200"), Dugum.Yaz("LOBİYE GİRDİ", k, Tip.C7, "#3a1c00").Lh(1.35f).Tek()).Bosluk(5)).Lh(1)).Diz(Hiza.Orta).Bosluk(10).Boy(h).EnAz(buyuk ? 360 * u : 300).Ic(0, 54, 0, 40)).Dagit(Dagit.Orta).Mutlak(System.Math.Max(Y.Boy * .15f, 54), 0, float.NaN, 0));
        }
        public override void Kare(double sn)
        {
            t += sn; if (!caldi && t > .62) { caldi = true; Cal(); } if (t < 4.3) return; Kapat();
        }
        public override void Kapandi() { if (sira.Count > 0 && Y.Bul<LobiEkrani>() != null) Y.Ac(new FatihSeridi { ad = sira.Dequeue() }); else sira.Clear(); }
        async void Cal() { float[] s = await Task.Run(() => RutbeSesi.Uret(9, true)); if (Acik) Y.Cihaz.SesCal(s, RutbeSesi.Hz); }
    }
}
