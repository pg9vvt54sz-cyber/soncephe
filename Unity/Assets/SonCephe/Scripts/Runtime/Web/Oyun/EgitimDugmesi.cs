using System;
using SonCephe.Web.Arayuz;

namespace SonCephe.Web.Oyun
{
    /// <summary>Giriş ekranının üstündeki "çevrim dışı Eğitim" düğmesi: sunucu adresi, internet ve hesap gerektirmez.</summary>
    public sealed class EgitimDugmesi : Ekran
    {
        readonly Action _bas; readonly Func<string> _neden; public EgitimDugmesi(Action bas, Func<string> neden) { _bas = bas; _neden = neden; }
        public override bool Kaplar => false; public override int Kat => 5; public override Canli Giris => Canli.Yok; public override void Geri() { } string _son = ""; string Neden() => _neden() ?? "";
        public override void Saniye() { if (Neden() != _son) Yenile(); }
        public override Dugum Ciz()
        {
            _son = Neden(); var k = Dugum.Sutun(
                Dugum.Satir(Dugum.Yaz("EĞİTİM ALANI", 16, Tip.C7, "#1a1306").Lh(1).Ara(.6f).Tek()).Ortala().Boy(44).Ic(0, 22).Kose(4).Zemin("#e2ad36").Ad("egitim").Tikla(_bas),
                Dugum.Yaz("Çevrim dışı · internet ve hesap gerekmez", 12, Tip.B5, "#dfe4e8").Lh(1.4f).YGolge("0 1px 4px #000").Dis(6, 0, 0, 0),
                _son.Length > 0 ? Dugum.Yaz(_son, 12, Tip.B5, "#ffb4a4").Lh(1.4f).YGolge("0 1px 4px #000").Dis(4, 0, 0, 0) : null);
            return new Dugum().Ekle(k.Mutlak(Math.Max(Y.GU + 18, Y.Boy * .07f), float.NaN, float.NaN, Math.Max(Y.GS + 26, Y.En * .05f)).Diz(Hiza.Bas).EnCok(Math.Min(300, Y.En * .42f)));
        }
    }
}
