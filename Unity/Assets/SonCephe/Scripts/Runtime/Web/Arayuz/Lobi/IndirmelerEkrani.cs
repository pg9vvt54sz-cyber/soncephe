using System;
using System.Threading.Tasks;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Lobideki indirme sayfası (web/depo.js ac): sonradan inen içerik birimleri, boyutları ve ilerlemesi.</summary>
    public sealed class IndirmelerEkrani : OyunEkrani
    {
        static readonly (string birim, string ad, string alt, string gorsel)[] Satirlar = {
            ("Harita_Canakkale", "Çanakkale", "Harita", "Arayuz/Kart/harita_canakkale"), ("Harita_Ada", "Karayel Adası", "Harita", "Arayuz/Kart/harita_ada"), ("Arac", "Araçlar", "Arabalar, motosikletler, zırhlı, tanklar, uçaklar", "Arayuz/Kart/pk_arac") };
        public override bool Kaplar => false; public override int Kat => 105;
        IPaketler P => O.Uygulama.Paketler;
        public override void Saniye() { if (P != null && P.Iniyor) Yenile(); }
        async void Indir(params string[] b) { var t = P.Indir(b); Yenile(); bool ok = await t; if (!ok && P.Hata.Length > 0) Y.Uyari(P.Hata); else if (ok) Y.Uyari("Paket indirildi, artık cihazından açılır."); if (Acik) Yenile(); O.Duyur(Konu.Lobi); }
        static string B(long n) => Guncelleme.HizOlcer.BoyutYazi(n);
        public override Dugum Ciz()
        {
            var L = Dugum.Sutun().Bosluk(6).Dis(8, 0); long eksik = 0; bool iniyor = P != null && P.Iniyor;
            foreach (var s in Satirlar)
            {
                long e = P == null ? 0 : P.Eksik(s.birim); eksik += e; bool bu = iniyor && P.InenBirim == s.birim; float o = e == 0 ? 1 : bu && P.Toplam > 0 ? (float)((double)P.Inen / P.Toplam) : 0; string birim = s.birim;
                L.Ekle(Dugum.Satir(Dugum.Res(s.gorsel).En(62).Boy(44).Kucul(0).Kose(4), Dugum.Sutun(Dugum.Yaz(s.ad, 15, Tip.B7).Lh(1.15f), Dugum.Yaz(s.alt, 12, Tip.B5, "rgba(238,240,242,.72)").Lh(1.2f).Tek(), Kit.Cubuk(o, 4, "#e8b23a", "rgba(255,255,255,.14)", 2).Dis(3, 0, 0, 0)).Bosluk(2).Esne(),
                    e == 0 ? Dugum.Satir(Dugum.Sim("onay", 13, "#8df0a2"), Dugum.Yaz("Cihazda", 13, Tip.O7, "#8df0a2").Tek()).Ortala().Bosluk(4).EnAz(112)
                        : Kit.Dugme(bu ? "DURDUR · %" + (int)(o * 100) : "İNDİR · " + B(e), () => { if (P.Iniyor) P.Dur(); else Indir(birim); }, 40).EnAz(112).Ic(0, 8).Etkin(!iniyor || bu)).Diz(Hiza.Orta).Bosluk(10).Ic(8).Zemin("rgba(255,255,255,.05)").Kenar(1, "rgba(255,255,255,.13)").Kose(6));
            }
            return Oge.Kutu(Y, "İNDİRMELER", Kapat, 430, "ind",
                Dugum.Yaz(eksik == 0 ? "Bütün paketler cihazında" : iniyor ? "İniyor · " + B(P.Inen) + " / " + B(P.Toplam) : B(eksik) + " indirilmeyi bekliyor", 14, Tip.B7).Lh(1.4f),
                Dugum.Yaz("Paket bir kez iner, cihazında kalır. İndirmediğin haritaya giremezsin; güncelleme çıkınca yalnız değişen dosyalar iner.", 12.5f, Tip.B5, "rgba(238,240,242,.65)").Lh(1.35f).Dis(6, 0),
                eksik == 0 ? null : Kit.AltinDugme(iniyor ? "DURDUR" : "HEPSİNİ İNDİR · " + B(eksik), () => { if (P.Iniyor) P.Dur(); else Indir("Harita_Canakkale", "Harita_Ada", "Arac"); }, 40), L);
        }
    }
}
