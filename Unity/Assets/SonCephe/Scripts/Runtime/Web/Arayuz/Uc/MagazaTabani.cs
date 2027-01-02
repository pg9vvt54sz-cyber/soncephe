using System;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Mağaza, yarış yolu, RP ve UC sayfalarının ortak düzeni (web/stil152s.css .mz). Tasarım 1844 × 853'tür: <see cref="q"/> arka plan resminin bir pikseli (resim ekran genişliğini doldurur),
    /// <see cref="TasarimEkrani.u"/> ekranın kenarlarına göre duran parçaların bir pikselidir. Uzun ekranda ikisi de dikeyde ortalanır.
    /// </summary>
    public abstract class MagazaTabani : TasarimEkrani
    {
        protected const string Kok_ = "Arayuz/Magaza/", AltinR = "#f0c368", Cer = "#dcae62", Gece = "#060b14";
        protected float q, qy, dy, ls, rs;
        protected void Hesapla()
        {
            Olc(); u = Math.Min(Y.Boy / 853, (Y.En - olcu.Sol - olcu.Sag + 24) / 1790); H = Y.Boy / u; q = Y.En / 1844; float yus = Serit * u + Y.GU; ls = olcu.Sol - 12; rs = olcu.Sag - 12;
            qy = yus + (Y.Boy - yus - 785 * q) / 2 - 68 * q; dy = yus + (Y.Boy - yus - 785 * u) / 2 - 68 * u;
        }
        /// <summary>Arka plan resmine göre yer.</summary>
        protected Dugum Q(Dugum d, float x, float y, float w, float h) => d.En(w * q).Boy(h * q).Mutlak(qy + y * q, float.NaN, float.NaN, x * q);
        /// <summary>Ekranın sol kenarına göre yer.</summary>
        protected Dugum L(Dugum d, float x, float y, float w, float h) => d.En(w * u).Boy(h * u).Mutlak(dy + y * u, float.NaN, float.NaN, ls + x * u);
        /// <summary>Ekranın sağ kenarına göre yer: sag, parçanın sağ kenarının uzaklığıdır.</summary>
        protected Dugum R(Dugum d, float sag, float y, float w, float h) => d.En(w * u).Boy(h * u).Mutlak(dy + y * u, rs + sag * u);
        protected static Dugum Rs(string ad, Sigdir s = Sigdir.Doldur) => Dugum.Res(Kok_ + ad, s);
        /// <summary>Ekranın arka planı: resim enine dolar; üstte ve altta boşluk kalıyorsa resmin kenarları zemine karışır.</summary>
        protected Dugum Zemin_(string resim, string renk, string saydam)
        {
            var d = new Dugum().Dolu().Zemin(renk).Ekle(Q(Rs(resim), 0, 0, 1844, 853)); float f = Math.Max(0, Math.Min((Y.Boy - Y.En * .463f) * .5f, Y.Boy * .09f)); if (f < 1) return d;
            return d.Ekle(new Dugum().Mutlak(qy - 1, 0, float.NaN, 0).Boy(f + 1).Zemin($"linear-gradient({renk},{saydam})"), new Dugum().Mutlak(qy + 853 * q - f, 0, float.NaN, 0).Boy(f + 1).Zemin($"linear-gradient({saydam},{renk})"));
        }

        // ---------------------------------------------------------------- üst şerit
        protected Dugum Serit_(Dugum baslik, Dugum sag, float orta = .501f, string zemin = "linear-gradient(rgba(3,8,16,.94),rgba(5,11,20,.86))", string cizgi = "#c99a4b", string renk = AltinR)
        {
            float h = Serit * u, gen = Math.Max(40, 88 * u); return new Dugum().Mutlak(0, 0, float.NaN, 0).Boy(Y.GU + h).Zemin(zemin).KenarA(Math.Max(1, 2 * u), cizgi).Ekle(
                Dugum.Satir(Dugum.Satir(Dugum.Sim("so_sol", 40 * u, renk)).Ortala().En(gen).Boy(new Olcu(0, 100)).Kucul(0).Tikla(Geri).Ad("geri"), Dikme(28, "#b98d4c"), Dugum.Res("Arayuz/Lobi/tas_oda_logo", Sigdir.Doldur).En(112 * u).Boy(61 * u).Kucul(0).Dis(0, 0, 0, 16 * u), T("SON CEPHE", 41, "#ffe5ac").YGecis("#dfa145").Italik().Kucul(0).Dis(0, 0, 0, 5 * u))
                    .Diz(Hiza.Orta).Boy(h).Mutlak(Y.GU, float.NaN, float.NaN, Math.Max(2, olcu.Sol - gen * .5f - 18 * u)),
                Dugum.Satir(baslik).Ortala().Boy(h).Mutlak(Y.GU, float.NaN, float.NaN, Y.En * orta).Otele(-50, 0), sag == null ? null : sag.Boy(h).Mutlak(Y.GU, rs + 26 * u)).Canlandir(Canli.YukaridanGel, .3f);
        }
        protected Dugum Bas_(string s, bool egik = false) { var d = T(s, 49, "#fffdf2").YGecis("#ecdcb2").Lh(1.2f); return egik ? d.Italik() : d; }
        /// <summary>UC bakiyesi. tur 0: paralı, sarı artılı; 1: levhalı, çizgili artı; 2: RP'deki; 3: kutusuz, büyük.</summary>
        protected Dugum UcKutu(int tur, Action a)
        {
            string s = A.Cuzdan.Biliniyor ? Kit.Sayi(A.Cuzdan.Uc) : "–"; float h = 42 * u, k = Math.Max(1.2f, 2.2f * u); var i = Dugum.Satir().Diz(Hiza.Orta).Bosluk((tur == 3 ? 14 : 13) * u).Boy(h).Kucul(0);
            if (tur == 0) i.Ekle(Dugum.Sim("uc_yildiz", 31 * u), T("UC", 26, "#f3dcaa").Lh(1).Dis(0, 3 * u, 0, -2 * u)); else i.Ekle(Oge.UcSimge((tur == 3 ? 36 : 31) * u)); i.Ekle(T(s, tur == 3 ? 42 : 37, "#fff6e2").Lh(1).Ad("bakiye"));
            Dugum arti = Dugum.Satir(T("+", 42, tur == 0 ? "#1f1505" : tur == 3 ? "#f9dfab" : "#f6d089").Lh(.9f)).Ortala().Kucul(0); if (tur == 0) arti.En(44 * u).Boy(h).Zemin("linear-gradient(#ffdb7c,#f0a72c)").Cokgen(Kesik(0, 9 * u, 9 * u, 0)).Dis(0, 0, 0, 7 * u);
            else if (tur == 3) arti.Kare(40 * u).Kenar(Math.Max(1.2f, 2.4f * u), "#e6bd74").Kose(4 * u).Dis(0, 0, 0, 9 * u); else { arti.En(44 * u).Boy(h); if (tur == 1) arti.En(54 * u).KenarS(1, "#b98d4c").Dis(0, 0, 0, 7 * u); }
            i.Ekle(arti); if (tur != 3) i.Ic(0, 0, 0, 20 * u).Zemin("rgba(8,12,20,.7)").Ekle(new Dugum().Dolu().Kenar(k, "#d9a95d").Cokgen(Kesik(9 * u))).Cokgen(Kesik(9 * u)); return Dugum.Satir(i).Diz(Hiza.Orta).Ic(0, 0, 0, 22 * u).Tikla(a).Ad("uc");
        }
        // ---------------------------------------------------------------- parçalar
        /// <summary>Kesik köşeli, altın çerçeveli kutu.</summary>
        protected Dugum Ks(Dugum d, float kose, string zemin, string cer = Cer, float kalin = 1.8f) => d.Zemin(zemin).Kenar(Math.Max(1, kalin * u), cer).Cokgen(Kesik(kose * u));
        protected Dugum Bekle(string hata, Action yeniden, string renk = "#fff") => Dugum.Sutun(hata.Length == 0 ? Kit.Halka(30, "#ffcf6a") : null, T(hata.Length > 0 ? hata : "Yükleniyor…", 34, renk, Tip.C6).Lh(1.4f).YGolge("0 1px 4px #000"), hata.Length > 0 && yeniden != null ? T("YENİDEN DENE", 32, "#1b1305").Lh(1).YOrta().Ic(18 * u, 40 * u).Zemin(SariZemin).Kose(6 * u).Tikla(yeniden).Ad("yeniden") : null).Ortala().Bosluk(16 * u).Dolu();
    }
}
