using System;
using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Yeni tasarımın ortak parçaları: üst şerit, altın çerçeveli koyu yeşil pano, turuncu düğme, anahtar, seçenek, sürgü. Bütün ölçüler tasarım pikselidir (1844 × 853); <see cref="u"/> bir tasarım pikselinin ekrandaki boyudur.
    /// İçerik <see cref="X0"/> ile <see cref="X1"/> arasındadır: çentik ve köşe payının içinde kalır, geniş ekranda açılır.
    /// </summary>
    public abstract class TasarimEkrani : Sayfa
    {
        public const string Krem = "#f3ead8", Turuncu = "#ff7a1a", Sari = "#ffb52a", Altin = "#d9b06a", Soluk = "#b9bdb8", Koyu = "#0a161b", Cam = "rgba(20,30,34,.82)", Ince = "rgba(243,234,216,.72)", Silik = "rgba(217,176,106,.45)", G2 = "0 1px 3px rgba(0,0,0,.8)",
            TuruncuZemin = "linear-gradient(100deg,#ff8420,#f2500f 42%,#c42606)", SariZemin = "linear-gradient(#ffbf3f,#f09a17)", SeciliZemin = "linear-gradient(100deg,#b9560d,#e07a14 50%,#a84808)";
        protected float u, X0, X1, H; protected LobiOlcu olcu;
        /// <summary>Ekranın tasarım pikseli cinsinden eni; H boyu.</summary>
        protected float W => Y.En / u;
        protected const float Serit = 68;
        protected float Ust => Serit + Y.GU / u;
        /// <summary>Panoların alt kenarı: güvenli alanın üstünde.</summary>
        protected float Alt => H - Math.Max(48, Y.GA / u + 4);
        protected void Olc()
        {
            olcu = new LobiOlcu(Y); u = olcu.K; H = Y.Boy / u; X0 = Math.Max(olcu.Sol / u + 12, W * .05f); X1 = W - Math.Max(olcu.Sag / u + 19, W * .031f);
        }
        protected static Func<float, float, float[]> Kesik(float a) => Kesik(a, a, a, a);
        /// <summary>Kesik köşeler: sol üst, sağ üst, sağ alt, sol alt.</summary>
        protected static Func<float, float, float[]> Kesik(float a, float b, float c, float d) => (w, h) => new[] { a, 0, w - b, 0, w, b, w, h - c, w - c, h, d, h, 0, h - d, 0, a };
        /// <summary>Kutuyu tasarımdaki yerine koyar (sol üst köşe, en, boy).</summary>
        protected Dugum Koy(Dugum d, float x, float y, float w, float h) => d.En(w * u).Boy(h * u).Mutlak(y * u, float.NaN, float.NaN, x * u);
        /// <summary>Altta boşluk kalmasın diye arka plan ekranı kaplar; panolar üstüne gelir.</summary>
        protected Dugum Arka(string resim) => new Dugum().Dolu().Zemin("#070d12").Ekle(Dugum.Res(resim).Dolu());

        // ---------------------------------------------------------------- yazı
        protected Dugum T(string s, float boy, string renk = Krem, Tip tip = Tip.C7) => Dugum.Yaz(s, boy * u, tip, renk).Lh(1.1f).Ara(.2f).Tek();
        protected Dugum Cizgi(string renk = Silik) => new Dugum().Boy(1).Kucul(0).Zemin(renk);
        protected Dugum Dikme(float boy, string renk = Ince) => new Dugum().En(1).Boy(boy * u).Kucul(0).Zemin(renk);

        // ---------------------------------------------------------------- üst şerit
        /// <summary>altin: özel odadaki gibi altın marka (oda logosu) ve uzun başlık çizgisi.</summary>
        protected Dugum UstSerit(string baslik, Dugum sag = null, bool altin = false)
        {
            float h = Serit * u; var d = new Dugum().Mutlak(0, 0, float.NaN, 0).Boy(Y.GU + h).Zemin("linear-gradient(#060b14,#0a101a)").KenarA(1, "rgba(243,234,216,.2)").Ekle(
                Dugum.Satir(Dugum.Satir(Dugum.Sim("so_sol", 40 * u, altin ? "#f0c368" : Krem)).Ortala().En(Math.Max(40, 88 * u)).Boy(new Olcu(0, 100)).Kucul(0).Tikla(Geri).Ad("geri"), Dikme(28), (altin ? Dugum.Res("Arayuz/Lobi/tas_oda_logo", Sigdir.Icer).En(112 * u).Boy(61 * u) : Dugum.Res("yerel:logo", Sigdir.Icer).En(103 * u).Boy(58.6f * u)).Kucul(0).Dis(0, 0, 0, 16 * u), T("SON CEPHE", 41, altin ? "#f2c57a" : Krem).Italik().Kucul(0).Dis(0, 0, 0, 5 * u))
                    .Diz(Hiza.Orta).Boy(h).Mutlak(Y.GU, float.NaN, float.NaN, Math.Max(2, olcu.Sol - Math.Max(40, 88 * u) * .5f - 18 * u)),
                Dugum.Satir(new Dugum().Boy(h).Ekle(T(baslik, 35).YOrta().Boy(63 * u).EnAz((altin ? 232 : 174) * u).Ic(0, 11 * u), AltCizgi(0, 0, 7))).Mutlak(Y.GU, float.NaN, float.NaN, Y.En / 2).Otele(-50, 0));
            if (sag != null) d.Ekle(sag.Boy(h).Mutlak(Y.GU, Math.Max(10, olcu.Sag - 4), float.NaN)); return d.Canlandir(Canli.YukaridanGel, .3f);
        }
        /// <summary>Başlığın altındaki parlak turuncu çizgi.</summary>
        protected Dugum AltCizgi(float sol, float sag, float alt) => new Dugum().Boy(Math.Max(2, 4.5f * u)).Kose(2).Zemin("linear-gradient(90deg,#ff8a12,#ffc04a 50%,#ff8a12)").Golge("0 0 7px rgba(255,140,20,.9)").Mutlak(float.NaN, sag * u, alt * u, sol * u);

        // ---------------------------------------------------------------- pano
        /// <summary>Koyu yeşil zeminli, kesik köşeli, altın çerçeveli pano.</summary>
        protected Dugum Pano(float kose = 38, bool cizgi = true)
        {
            var k = Kesik(kose * u); Dugum K(int x, int y) => Dugum.Res("yerel:pano_kose", Sigdir.Doldur).Kesit(x * .5f, y * .5f, .5f, .5f).En(200 * u).Boy(150 * u).Mutlak(y == 0 ? 0 : float.NaN, x == 1 ? 0 : float.NaN, y == 1 ? 0 : float.NaN, x == 0 ? 0 : float.NaN);
            return new Dugum().Ekle(Dugum.Res("yerel:pano").Dolu().Cokgen(k), cizgi ? K(0, 0) : null, cizgi ? K(1, 0) : null, cizgi ? K(0, 1) : null, cizgi ? K(1, 1) : null, new Dugum().Dolu().Kenar(Math.Max(1.2f, 2.6f * u), "#e2b877").Golge("0 0 7px rgba(255,170,70,.35)").Cokgen(k));
        }

        // ---------------------------------------------------------------- düğmeler
        /// <summary>Büyük turuncu düğme: sol üst ve sağ alt köşesi kesiktir.</summary>
        protected Dugum AnaDugme(string yazi, string simge, float boy, Action a, bool bekle = false, float kose = 36) => Dugum.Satir(bekle ? Kit.Halka(boy * .74f * u, "#fff") : simge != null ? Dugum.Sim(simge, boy * .92f * u, "#fff") : null, Dugum.Yaz(yazi, boy * u, Tip.C7, "#fff").Italik().Lh(1).Ara(.3f).Tek().YGolge("0 2px 4px rgba(90,15,0,.6)"))
            .Ortala().Bosluk(boy * .42f * u).Zemin(TuruncuZemin).Kenar(Math.Max(1.2f, 2.6f * u), "#ffc98a").Golge("0 0 12px rgba(255,95,20,.7)").Cokgen(Kesik(kose * u, 0, kose * u, 0)).Tikla(a);
        /// <summary>Küçük düğme: 0 koyu, 1 sarı, 2 turuncu, 3 kırmızı çerçeveli.</summary>
        protected Dugum Dg(string yazi, Action a, int tur = 0, float boy = 27, string simge = null) => Dugum.Satir(simge != null ? Dugum.Sim(simge, boy * 1.1f * u, tur == 1 ? "#1a1206" : Krem) : null, T(yazi, boy, tur == 1 ? "#1a1206" : "#fff").Lh(1)).Ortala().Bosluk(10 * u).Boy(Math.Max(28, 62 * u)).Ic(0, 24 * u).Kucul(0).Kose(7 * u)
            .Zemin(tur == 1 ? SariZemin : tur == 2 ? TuruncuZemin : tur == 3 ? "rgba(70,14,10,.55)" : Cam).Kenar(1.3f, tur == 1 ? "#ffe0a0" : tur == 2 ? "#ffc08a" : tur == 3 ? "#e5482c" : Ince).Tikla(a);
        /// <summary>Turuncu çerçeveli aç/kapa anahtarı.</summary>
        protected Dugum Anahtar_(bool acik, Action a, float boy = 40)
        {
            float h = Math.Max(18, boy * u), w = h * 1.95f, t = h * .8f; return new Dugum().En(w).Boy(h).Kucul(0).Kose(h / 2).Zemin(acik ? "linear-gradient(90deg,#3a1a06,#ff8a1e)" : "rgba(40,48,54,.9)").Kenar(Math.Max(1.4f, 2.6f * u), acik ? "#ff9a30" : "#7d8488").Golge(acik ? "0 0 6px rgba(255,130,20,.6)" : "")
                .Ekle(new Dugum().Kare(t).Kose(t / 2).Zemin("#fff").Golge("0 1px 3px rgba(0,0,0,.5)").Mutlak((h - t) / 2, float.NaN, float.NaN, acik ? w - t - (h - t) / 2 : (h - t) / 2)).Tikla(a);
        }
        /// <summary>Yan yana seçenekler: seçili olan sarıdır.</summary>
        protected Dugum Secim<V>(IReadOnlyList<(V deger, string ad)> l, V secili, Action<V> sec, float h, float yazi, string adOn = null)
        {
            var d = Dugum.Satir().Diz(Hiza.Esnet).Boy(Math.Max(26, h * u)); var es = EqualityComparer<V>.Default; float r = 7 * u; int i = 0;
            foreach (var (v, ad) in l)
            {
                bool s = es.Equals(v, secili), ilk = i == 0, son = i == l.Count - 1; var q = v; float a = ilk ? r : 0, b = son ? r : 0;
                d.Ekle(Dugum.Satir(T(ad, yazi, s ? "#151006" : Krem).Lh(1)).Ortala().Ic(0, 6 * u).Esne().Kose(a, b, b, a).Zemin(s ? SariZemin : Cam).Kenar(s ? Math.Max(1.4f, 2.6f * u) : 1, s ? "#ffd277" : Ince).Golge(s ? "0 0 6px rgba(255,160,30,.55)" : "").Dis(0, 0, 0, ilk ? 0 : -1).Tikla(() => sec(q)).Ad(adOn == null ? null : adOn + v)); i++;
            }
            return d;
        }
        /// <summary>Sol menü düğmesi: simge ve yazı; seçili olan turuncudur.</summary>
        protected Dugum Menu(string yazi, string simge, bool secili, Action a, float h, float yaziBoy = 31, int isaret = 0) => Dugum.Satir(Dugum.Sim(simge, Math.Min(46, h * .6f) * u, Krem), T(yazi, yaziBoy, secili ? "#fff" : Krem).YGolge(G2)).Diz(Hiza.Orta).Bosluk(25 * u).Ic(0, 2 * u, 0, 26 * u).Boy(h * u)
            .Zemin(secili ? SeciliZemin : Cam).Kenar(secili ? Math.Max(1.4f, 2.8f * u) : 1.1f, secili ? "#ffb54a" : "rgba(217,190,140,.7)").Golge(secili ? "0 0 9px rgba(255,130,20,.65)" : "").Cokgen(Kesik(10 * u)).Ekle(isaret > 0 ? Oge.Isaret(isaret).Mutlak(4 * u, 6 * u) : null).Tikla(a);

        // ---------------------------------------------------------------- kaydırma çubuğu
        Dugum ray; string rayAd;
        /// <summary>Kaydırılan kutunun yanındaki altın çubuk; kutu sığıyorsa görünmez.</summary>
        protected Dugum KaydirmaCubugu(Dugum kutu)
        {
            rayAd = kutu.ad; kutu.KaydirInce(k => { if (ray != null && ray.gor != null) { rayK = k; ray.CizimYenile(); } }); rayK = float.NaN;
            return ray = new Dugum().Cizim((d, m, px) =>
            {
                var es = Kok == null ? null : Kok.Bul(rayAd); if (es == null || es.icerikBoy <= es.h + 1) return; float k = float.IsNaN(rayK) ? kayma.TryGetValue(rayAd, out float q) ? q : 0 : rayK, en = es.icerikBoy - es.h, b = Math.Max(24 * u, d.h * es.h / es.icerikBoy), y = (d.h - b) * Math.Max(0, Math.Min(1, k / en));
                void Kutu(float y0, float y1, Renk c) { int n = m.N(0, y0, c); m.N(d.w, y0, c); m.N(d.w, y1, c); m.N(0, y1, c); m.U(n, n + 1, n + 2); m.U(n, n + 2, n + 3); } Kutu(0, d.h, "rgba(120,134,136,.4)"); Kutu(y, y + b, "#d9b06a");
            });
        }
        float rayK = float.NaN;
        public override void Cizildi() { if (ray != null) ray.CizimYenile(); }

        // ---------------------------------------------------------------- yazı alanı
        /// <summary>Solda simgesi, dikme ve yazısı olan alan.</summary>
        protected Dugum AlanKutu(GirisAlani g, string ad, string simge, float h, bool odak, bool yanlis, Dugum sag = null, float yazi = 31, float sagPay = 0)
        {
            g.boy = yazi * u; g.tip = Tip.C6; g.renk = "#fff"; g.yerRenk = "#8e979a"; float s = simge != null ? 126 * u : 24 * u;
            return new Dugum().Boy(h * u).Kucul(0).Kose(9 * u).Zemin(odak ? "rgba(46,56,58,.92)" : "rgba(28,38,41,.88)").Kenar(1.3f, yanlis ? "#ff6a4a" : odak ? Sari : Ince).Ekle(
                simge != null ? Dugum.Satir(Dugum.Satir(Dugum.Sim(simge, 42 * u, Krem)).Ortala().En(92 * u), Dikme(36)).Diz(Hiza.Orta).Mutlak(0, float.NaN, 0, 0) : null,
                new Dugum { giris = g }.Ad(ad).Ic(0, 12 * u + sagPay * u, 0, s).Dolu(), sag);
        }
    }
}
