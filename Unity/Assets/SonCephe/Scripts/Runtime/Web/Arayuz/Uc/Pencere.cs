using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Mağaza sonucu, RP seviye alma ve UC talebi pencerelerinin ortak düzeni (web/pencere153.js). Tasarım 1844 × 853'tür: <see cref="p"/> bir tasarım pikselinin ekrandaki boyudur.
    /// Pencerenin çerçevesi ve süsleri tek resimdir (pn_…), arkasını bulanık sayfa resmi doldurur (pa_…); yazı, eşya ve düğmeler üstüne canlı gelir.
    /// </summary>
    public sealed class Pencere
    {
        public readonly float p; readonly ArayuzYonetici Y; readonly string tur; readonly int x0, y0, w, h; readonly LobiOlcu olcu; readonly Dugum ic;
        public Pencere(ArayuzYonetici y, string tur)
        {
            Y = y; this.tur = tur; olcu = new LobiOlcu(y); (x0, y0, w, h) = tur == "s1" ? (430, 0, 984, 853) : tur == "s10" ? (176, 0, 1492, 853) : tur == "sv" ? (340, 0, 1164, 853) : (270, 30, 1304, 776);
            p = Math.Min(Y.Boy / 853, (Y.En - 8) / w); ic = new Dugum().En(w * p).Boy(h * p).Kucul(0).Tikla(() => { }, true).Ekle(R("pn_" + tur).Dolu());
        }
        /// <summary>Tasarımdaki yere koyar: sol üst köşe, en, boy (1844 × 853 ölçüsünde). Verilen kutunun içi ortalanır.</summary>
        public Dugum Koy(Dugum d, float x, float y, float en, float boy) { ic.Ekle(d.En(en * p).Boy(boy * p).Mutlak((y - y0) * p, float.NaN, float.NaN, (x - x0) * p)); return d; }
        public static Dugum R(string ad, Sigdir s = Sigdir.Doldur) => Dugum.Res("Arayuz/Magaza/" + ad, s);
        public Dugum Resim(string ad, float en, float boy) => R(ad, Sigdir.Icer).En(en * p).Boy(boy * p).Kucul(0);
        /// <summary>Krem yazı; <paramref name="gecis"/> verilirse yukarıdan aşağı o renge geçer.</summary>
        public Dugum T(string s, float boy, string renk = "#fdf3d8", Tip tip = Tip.C7, string gecis = null) { var d = Dugum.Yaz(s, boy * p, tip, renk).Lh(1.15f).Tek().YGolge("0 1px 2px rgba(0,0,0,.75)"); return gecis == null ? d : d.YGecis(gecis); }
        public Dugum Krem(string s, float boy) => T(s, boy, "#fffef4", Tip.C7, "#e6d19c");
        public Dugum Altin(string s, float boy) => T(s, boy, "#ffe88a", Tip.C7, "#f2a41c");
        public Dugum Sira(float ara, params Dugum[] c) => Dugum.Satir(c).Ortala().Bosluk(ara * p);
        public Dugum Sim(string ad, float boy, string renk) => Dugum.Sim(ad, boy * p, renk);
        /// <summary>Kesesi, "Bakiye" ve UC: sonuç pencerelerinin alt satırı.</summary>
        public Dugum Bakiye(long uc, float kese) => Sira(14, Resim("cuzdan", kese, kese * .82f), T("Bakiye", 44, "#fdf3d8", Tip.C6), T(Kit.Sayi(uc) + " UC", 44, "#fdf3d8", Tip.C6).Ad("bakiye"));
        /// <summary>Bütün ekran. <paramref name="geri"/> verilirse sol üstte geri oku, <paramref name="sag"/> sağ üstte durur.</summary>
        public Dugum Bitir(string zemin, Action kapa, Action geri = null, Dugum sag = null)
        {
            float sb = 58 * p, g = Math.Max(44, 60 * p); var marka = Dugum.Satir().Diz(Hiza.Orta).Bosluk(6 * p).Boy(sb).Mutlak(Y.GU + 2 * p, float.NaN, float.NaN, Math.Max(olcu.Sol - 6, 34 * p));
            if (geri != null) marka.Ekle(Dugum.Satir(Sim("so_sol", 40, "#f0c368")).Ortala().En(g).Boy(Math.Max(40, sb)).Dis(0, 0, 0, -10).Kucul(0).Tikla(geri).Ad("pngeri"), new Dugum().En(1).Boy(28 * p).Zemin("#b98d4c").Dis(0, 10 * p, 0, 0).Kucul(0));
            marka.Ekle(Dugum.Res("Arayuz/Lobi/tas_oda_logo", Sigdir.Doldur).En(78 * p).Boy(47 * p).Kucul(0), T("SON CEPHE", 39, "#ffe9b4", Tip.C7, "#d99a3c").Italik().Kucul(0));
            return new Dugum().Dolu().Zemin(zemin).Tikla(kapa, true).Ekle(R("pa_" + (tur == "s10" ? "s1" : tur), Sigdir.Kapla).Dolu(), marka, sag == null ? null : sag.Boy(sb).Mutlak(Y.GU + 2 * p, Math.Max(olcu.Sag - 6, 58 * p)),
                Dugum.Sutun(ic.Canlandir(Canli.Buyu, .2f)).Ortala().Mutlak(tur == "tl" ? -17 * p : 0, 0, 0, 0));
        }
    }
}
