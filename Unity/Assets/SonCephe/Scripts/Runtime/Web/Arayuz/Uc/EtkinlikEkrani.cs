using System;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Kızıl GT yarış yolu (web/etkinlik.js): atışta ışık mavi ile kırmızı arasında döner, sunucunun sonucunda durur; mavi 1, kırmızı 2 adım.
    /// Araba yolda ilerler, sonunda oyuncunun olur. Fiyatlar, oran ve sonuç sunucudan gelir.
    /// </summary>
    public sealed class EtkinlikEkrani : Sayfa
    {
        const string Vitrin = "Arayuz/Etkinlik/kizilgt", Yan = "Arayuz/Etkinlik/kizilgt_yan"; const float VitrinOran = 1100f / 517, YanOran = 320f / 98;
        public override Konu Konular => Konu.Cuzdan | Konu.Hesap;
        enum Asama : byte { Yok, Donuyor, Yavasliyor, Durdu, Ilerliyor }
        // g: ekranda gösterilen durum. Atış sürerken eski hâl kalır; sonuç, araba yerine varınca yazılır
        EtkinlikDurumu g; EtkinlikAtisi sonuc; Asama asama; int isik, kalan, toplam, sonTik; double bas, sonraki; float yer; string hata = ""; bool kutla;
        Etkinlik E => A.Etkinlik; float u, x0, adimEn;
        public override void Acildi() { if (E.Durum != null) Yerles(E.Durum); Cek(); }
        void Yerles(EtkinlikDurumu d) { g = d; yer = d.Adim; }
        async void Cek() { hata = ""; if (!A.Baglanti.Bagli) hata = "Etkinlik için oyun sunucusuna bağlı olmalısın."; else try { await E.Yenile(); if (asama == Asama.Yok) Yerles(E.Durum); } catch (AgHata h) { hata = Hata(h); } if (Acik) Yenile(); }
        public override void Geri() { if (kutla) { kutla = false; Yenile(); return; } Kapat(); }
        void Garaj() { Kapat(); O.EnvanterAc(Etkinlik.Odul); }

        public override Dugum Ciz()
        {
            u = Math.Min(1.7f, Math.Max(.76f, Math.Min(Y.Boy / 414f, Y.En / 760f)));
            var sag = Oge.Uc(A.Cuzdan.Uc, 16, "#ffe2a0").Ic(0, 12).Boy(32).Kose(16).Zemin("rgba(255,201,77,.14)").Tikla(() => { if (asama == Asama.Yok) O.Sayfa("uc"); }).Ad("uc");
            const string zemin = "radial-gradient(60% 75% at 30% 36%,rgba(214,38,46,.42),transparent 70%),radial-gradient(55% 75% at 84% 34%,rgba(28,110,220,.4),transparent 70%),linear-gradient(104deg,#1c1118,#12161f 55%,#0d1626)";
            if (g == null) return Kabuk(Baslik("KIZIL GT YARIŞ YOLU"), sag, Kit.Bilgi(hata.Length > 0 ? hata : "Yükleniyor…", hata.Length == 0, hata.Length > 0 ? Cek : (Action)null), zemin);
            var k = Kabuk(Baslik("KIZIL GT YARIŞ YOLU"), sag, Dugum.Sutun(Ust(), Yol(), Fiyatlar()).Bosluk(6 * u).Ic(4 * u, 0, 6 * u, 0), zemin); if (kutla) k.Ekle(Kutlama()); return k;
        }
        float IcEn => Y.En - 20 - Y.GS - Y.GR;

        Dugum Ust()
        {
            float sagEn = Math.Min(350 * u, IcEn * .43f), solEn = IcEn - sagEn - 14 * u, boy = Y.Boy - Y.GU - Y.GA - 44 - (80 + 24 + 6 * 2 + 10) * u, aEn = Math.Min(solEn * .92f, boy * .84f * VitrinOran), aBoy = aEn / VitrinOran;
            var sol = new Dugum().En(solEn).Kucul(0).Ekle(new Dugum().Mutlak(float.NaN, float.NaN, -aBoy * .05f, (solEn - aEn) / 2).En(aEn).Boy(aBoy * .2f).Zemin("radial-gradient(50% 50% at 50% 50%,rgba(0,0,0,.7),transparent)"),
                Dugum.Res(Vitrin, Sigdir.Icer).En(aEn).Boy(aBoy).Mutlak(float.NaN, float.NaN, 0, (solEn - aEn) / 2),
                Dugum.Sutun(Dugum.Yaz("KIZIL GT", 32 * u, Tip.C7, "#fff").Italik().Lh(1).Ara(.6f).Tek().YGolge("0 1px 4px #000"), Dugum.Yaz("2 kişilik spor araba · kalıcı", 14 * u, Tip.C6, "#ffd0c8").Lh(1.2f).Tek().YGolge("0 1px 4px #000")).Bosluk(3 * u).Mutlak(0, float.NaN, float.NaN, 6 * u));
            bool donuyor = asama != Asama.Yok, az = !g.Var && A.Cuzdan.Uc < g.Fiyat && !E.Belirsiz; float db = Math.Max(44, 50 * u);
            var at = g.Var ? Dugum.Satir(Dugum.Yaz("KIZIL GT SENİN", 20 * u, Tip.C7, "#0e2413").Lh(1).Tek(), Dugum.Yaz("GARAJDA GÖR", 16 * u, Tip.C7, "#0e2413").Lh(1).Tek()).Zemin("linear-gradient(#5be07a,#2aa84a)").Tikla(Garaj).Ad("garaj")
                : Dugum.Satir(Dugum.Yaz(E.Belirsiz && !donuyor ? "YENİDEN DENE" : "AT", 25 * u, Tip.C7, "#1b1305").Lh(1).Ara(.7f).Tek(), Oge.Uc(g.Fiyat, 21 * u, "#1b1305")).Zemin(az || donuyor ? "linear-gradient(#b3a568,#a88545)" : "linear-gradient(#ffe36a,#ffb81f)").Tikla(At).Ad("at");
            string bilgi = g.Var ? (g.Atis > 0 ? g.Atis + " atışta kazandın · " : "") + "Garajdan kullanabilirsin" : $"{g.Atis + 1}. atış · araba için {g.Yol - g.Adim} adım kaldı";
            return Dugum.Satir(sol, Dugum.Sutun(Dugum.Satir(Kutu(1, 100 - g.Kirmizi), Kutu(2, g.Kirmizi)).Bosluk(10 * u).Diz(Hiza.Esnet).Esne().BoyCok(150 * u), at.Ortala().Bosluk(12 * u).Boy(db).Kucul(0).Kose(5 * u), Dugum.Yaz(bilgi, 15 * u, Tip.C6, "#dfe6ee").Lh(1.2f).YOrta()).Bosluk(8 * u).Dagit(Dagit.Orta).En(sagEn).Kucul(0)).Bosluk(14 * u).Diz(Hiza.Esnet).Esne().BoyAz(0);
        }
        /// <summary>Mavi (1) ve kırmızı (2) kutu: soluk zemin, üstünde yanan hâli.</summary>
        Dugum Kutu(int n, int yuzde)
        {
            string z = n == 1 ? "linear-gradient(160deg,#2f8dff,#0d3f9c)" : "linear-gradient(160deg,#ff4a44,#a30f1c)", r = n == 1 ? "#2f8dff" : "#ff3b36"; bool yanik = isik == n;
            return new Dugum().Esne().EnAz(0).Ekle(new Dugum().Dolu().Kose(8 * u).Golge($"0 0 {(int)(24 * u)}px {r}").Zemin(r).Ad("isik" + n).Sonuk(!yanik),
                Dugum.Sutun(Dugum.Yaz(n.ToString(), 66 * u, Tip.C7, "#fff").Italik().Lh(.9f).Tek(), Dugum.Yaz("ADIM", 19 * u, Tip.C7, "#fff").Lh(1.1f).Ara(1).Tek()).Ortala().Dolu().Kose(8 * u).Zemin(z).Kenar(2, "rgba(255,255,255,.3)").Solar(yanik ? 1 : .5f).Ad("kutu" + n),
                new Dugum().Dolu().Kose(8 * u).Kenar(2, "#fff").Ad("cer" + n).Sonuk(!yanik), Dugum.Yaz("%" + yuzde, 13 * u, Tip.C7, "#fff").Lh(1).Tek().Mutlak(6 * u, 8 * u));
        }

        // ---------------------------------------------------------------- yol
        float Orta(float p) => x0 + adimEn * p;
        Dugum Yol()
        {
            float en = IcEn, aEn = 94 * u, aBoy = aEn / YanOran, cizgi = 55 * u; x0 = 52 * u; adimEn = (en - 2 * x0) / g.Yol; int p = (int)Math.Floor(yer + .001f);
            var y = new Dugum().Boy(80 * u).Kucul(0).Kose(6 * u).Zemin("linear-gradient(#23272e,#15181d)").Kenar(1, "rgba(255,255,255,.16)").Ekle(new Dugum().Mutlak(cizgi, float.NaN, float.NaN, x0).En(adimEn * g.Yol).Boy(5 * u).Kose(3).Zemin("rgba(255,255,255,.16)"),
                new Dugum().Mutlak(cizgi, float.NaN, float.NaN, x0).En(Math.Max(.01f, adimEn * yer)).Boy(5 * u).Kose(3).Zemin("linear-gradient(90deg,#2f8dff,#ff3b36)").Ad("dolu"));
            for (int i = 0; i < g.Yol; i++)
            {
                float w = i == 0 ? 44 * u : 22 * u; Dugum D(bool gecti) => Dugum.Yaz(i == 0 ? "START" : i.ToString(), (i == 0 ? 12 : 13) * u, Tip.C7, gecti ? "#fff" : "#c9d1da").Lh(1).Tek().YOrta().En(w).Boy(22 * u).Mutlak(47 * u, float.NaN, float.NaN, Orta(i) - w / 2).Kose(i == 0 ? 5 * u : 11 * u).Zemin(gecti ? "#ff3b36" : "#3a414b").Kenar(2, gecti ? "#fff" : "#59626e");
                y.Ekle(D(false)); y.Ekle(D(true).Ad("n" + i).Sonuk(i > p));
            }
            // bitiş bayrağı
            float kare = 5.5f * u; var b = new Dugum().En(kare * 4 + 4).Boy(kare * 8 + 4).Mutlak(25 * u, float.NaN, float.NaN, Orta(g.Yol) - kare * 2 - 2).Zemin("#fff").Kenar(2, "#ffc94d").Kose(3); for (int i = 0; i < 32; i++) if ((i / 4 + i % 4) % 2 == 0) b.Ekle(new Dugum().Mutlak(2 + i / 4 * kare, float.NaN, float.NaN, 2 + i % 4 * kare).Kare(kare).Zemin("#111")); y.Ekle(b);
            return y.Ekle(Dugum.Res(Yan, Sigdir.Icer).En(aEn).Boy(aBoy).Mutlak(13 * u, float.NaN, float.NaN, Orta(yer) - aEn / 2).Ustte().Ad("araba"));
        }
        Dugum Fiyatlar()
        {
            int enAz = (g.Yol + 1) / 2; var d = Dugum.Satir(Dugum.Yaz("Atış fiyatı", 13 * u, Tip.C6, "#cfd6de").Lh(1.2f).Tek()).Diz(Hiza.Orta).Bosluk(5 * u).Boy(24 * u).Kucul(0);
            for (int i = 0; i < g.Fiyatlar.Length; i++) { bool on = i == g.Atis && !g.Var; d.Ekle(Dugum.Yaz(Kit.Sayi(g.Fiyatlar[i]), 13 * u, Tip.C7, on ? "#1b1305" : "#cfd6de").Lh(1.2f).Tek().Ic(3 * u, 7 * u).Kose(3).Kucul(0).Zemin(on ? "#ffc94d" : "rgba(255,255,255,.08)").Saydam(i < g.Atis ? .42f : 1)); }
            return d.Ekle(Dugum.Bos(), Dugum.Yaz($"En az {enAz} atış ({Kit.Sayi(g.Toplam(enAz))} UC), en çok {g.Yol} atış ({Kit.Sayi(g.Toplam(g.Yol))} UC)", 13 * u, Tip.C6, "#ffe2a0").Lh(1.2f).Tek());
        }

        // ---------------------------------------------------------------- atış
        void At()
        {
            if (asama != Asama.Yok || g == null || g.Var) return; if (!A.Baglanti.Bagli) { Y.Uyari("Sunucuya bağlı değilsin"); return; }
            if (A.Cuzdan.Uc < g.Fiyat && !E.Belirsiz) { Y.Uyari($"Yetersiz UC: {Kit.Sayi(A.Cuzdan.Uc)} / {Kit.Sayi(g.Fiyat)}"); return; }
            asama = Asama.Donuyor; sonuc = null; isik = 1; bas = sonraki = Y.Zaman; Yenile(); Iste();
        }
        async void Iste() { try { sonuc = await E.At(); } catch (AgHata h) { asama = Asama.Yok; isik = 0; Y.Uyari(Hata(h)); if (Acik) Cek(); } }
        public override void Kare(double dt)
        {
            if (asama == Asama.Yok) return; double t = Y.Zaman;
            if (asama == Asama.Ilerliyor)
            {
                double s = (t - bas) / .42, son = sonuc.Sonra - sonuc.Once; int tam = (int)Math.Min(son, Math.Floor(s)); double k = Math.Min(1, s - tam); k = k * k * (3 - 2 * k); yer = (float)Math.Min(sonuc.Sonra, sonuc.Once + tam + k); if (tam > sonTik) { sonTik = tam; Y.Cihaz.Ses("ui_tik"); }
                Yurut(); if (s >= son) Bitti(); return;
            }
            if (t < sonraki) return;
            if (asama == Asama.Donuyor)
            {
                if (sonuc != null && t - bas > 1.1) { asama = Asama.Yavasliyor; kalan = toplam = 6 + (isik == sonuc.Adim ? 0 : 1); } else { sonraki = t + .085; Isik(3 - isik); return; }
            }
            if (asama == Asama.Yavasliyor)
            {
                if (kalan > 0) { kalan--; Isik(3 - isik); double o = 1 - (double)kalan / toplam; sonraki = t + .09 + .33 * Math.Pow(o, 2.4); return; }
                asama = Asama.Durdu; Y.Cihaz.Titret(15); sonraki = t + .35; return;
            }
            asama = Asama.Ilerliyor; bas = t; sonTik = 0;
        }
        void Isik(int n) { isik = n; Y.Cihaz.Ses("ui_tik"); if (Kok == null) return; for (int i = 1; i < 3; i++) { bool y = i == n; Kok.Bul("isik" + i)?.Gorun(y); Kok.Bul("cer" + i)?.Gorun(y); Kok.Bul("kutu" + i)?.SolmaKoy(y ? 1 : .5f); } }
        void Yurut() { if (Kok == null) return; var a = Kok.Bul("araba"); if (a == null) return; a.YerKoy(Orta(yer) - a.w / 2, a.y); Kok.Bul("dolu").EnKoy(Math.Max(.01f, adimEn * yer)); for (int i = 0; i < g.Yol; i++) Kok.Bul("n" + i).Gorun(i <= yer + .001f); }
        void Bitti() { asama = Asama.Yok; bool b = sonuc.Bitti; Yerles(sonuc.Durum); sonuc = null; if (b) { kutla = true; Y.Cihaz.Ses("esya_al"); Y.Cihaz.Titret(40); } Yenile(); }
        Dugum Kutlama()
        {
            float boy = 200 * u; return Dugum.Sutun(Dugum.Yaz("TEBRİKLER", 38 * u, Tip.C7, "#ffe2a0").Italik().Lh(1).Tek(), Dugum.Res(Vitrin, Sigdir.Icer).En(boy * VitrinOran).Boy(boy).Canlandir(Canli.Buyu, .35f), Dugum.Yaz($"KIZIL GT artık senin · {g.Atis} atış, {Kit.Sayi(g.Harcanan)} UC", 18 * u, Tip.C6, "#fff").Lh(1.2f).Tek(),
                Dugum.Satir(Kit.Dugme("TAMAM", Geri, 46).EnAz(130), Kit.AltinDugme("GARAJDA GÖR", Garaj, 46).EnAz(130)).Bosluk(10)).Ortala().Bosluk(8 * u).Dolu().Zemin("radial-gradient(70% 70% at 50% 46%,rgba(170,24,34,.97),rgba(12,8,14,.98))").Tikla(() => { }, true).Ad("kutlama");
        }
    }
}
