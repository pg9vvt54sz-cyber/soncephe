using System;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Kızıl GT yarış yolu (web/etkinlik.js): atışta ışık mavi ile kırmızı arasında döner, sunucunun sonucunda durur; mavi 1, kırmızı 2 adım.
    /// Işık dönerken ekranın kenarları da o renkte yanar; araba ışık durmadan kıpırdamaz, sonra yolda ilerler, sonunda oyuncunun olur. Fiyatlar, oran ve sonuç sunucudan gelir.
    /// </summary>
    public sealed class EtkinlikEkrani : MagazaTabani
    {
        const string Vitrin = "Arayuz/Etkinlik/kizilgt"; const float VitrinOran = 1100f / 517;
        public override Konu Konular => Konu.Cuzdan | Konu.Hesap;
        enum Asama : byte { Yok, Donuyor, Yavasliyor, Durdu, Ilerliyor }
        // g: ekranda gösterilen durum. Atış sürerken eski hâl kalır; sonuç, araba yerine varınca yazılır
        EtkinlikDurumu g; EtkinlikAtisi sonuc; Asama asama; int isik, kalan, toplam, sonTik; double bas, sonraki; float yer; string hata = ""; bool kutla;
        Etkinlik E => A.Etkinlik; float yolEn;
        public override void Acildi() { if (E.Durum != null) Yerles(E.Durum); Cek(); }
        void Yerles(EtkinlikDurumu d) { g = d; yer = d.Adim; }
        async void Cek() { hata = ""; if (!A.Baglanti.Bagli) hata = "Etkinlik için oyun sunucusuna bağlı olmalısın."; else try { await E.Yenile(); if (asama == Asama.Yok) Yerles(E.Durum); } catch (AgHata h) { hata = Hata(h); } if (Acik) Yenile(); }
        public override void Geri() { if (kutla) { kutla = false; Yenile(); return; } Kapat(); }
        void Garaj() { Kapat(); O.EnvanterAc(Etkinlik.Odul); }

        public override Dugum Ciz()
        {
            Hesapla(); var k = new Dugum().Dolu().Ekle(Zemin_("gt", Gece, "rgba(6,11,20,0)")); var serit = Serit_(Bas_("KIZIL GT YARIŞ YOLU", true), UcKutu(1, () => { if (asama == Asama.Yok) O.Sayfa("uc"); })); if (g == null) return k.Ekle(Bekle(hata, Cek), serit);
            k.Ekle(L(Rs("logo"), 76, 86, 706, 106), Dugum.Satir(T("2 kişilik spor araba", 31, "#f6e7c6", Tip.C6).Italik().Lh(1.2f).Ara(.6f * u).YGolge("0 1px 3px #000"), T("•", 31, "#f6e7c6").Dis(0, 24 * u), T("Kalıcı", 31, "#f6e7c6", Tip.C6).Italik().Lh(1.2f).Ara(.6f * u).YGolge("0 1px 3px #000")).Diz(Hiza.Orta).Mutlak(dy + 189 * u, float.NaN, float.NaN, ls + 98 * u), Gosterge(), Yol(), Fiyatlar(), serit);
            // atışta ekranın kenarları seçili renkte yanar
            k.Ekle(new Dugum().Dolu().Zemin("radial-gradient(74% 80% at 50% 50%,rgba(20,120,255,0) 52%,rgba(20,120,255,.6))").Solar(.9f).Ad("ekran1").Sonuk(isik != 1 || asama == Asama.Yok), new Dugum().Dolu().Zemin("radial-gradient(70% 76% at 50% 50%,rgba(255,20,10,.08) 30%,rgba(255,16,8,.8))").Solar(.9f).Ad("ekran2").Sonuk(isik != 2 || asama == Asama.Yok));
            if (kutla) k.Ekle(Kutlama()); return k;
        }

        // ---------------------------------------------------------------- sağ taraf: gösterge, adımlar, atış düğmesi
        Dugum Gosterge()
        {
            Dugum P(Dugum d, float x, float y, float w, float h) => d.En(w * u).Boy(h * u).Mutlak(y * u, float.NaN, float.NaN, x * u); int kl = g.Yol - (int)Math.Floor(yer + .001f); bool donuyor = asama != Asama.Yok, az = !g.Var && A.Cuzdan.Uc < g.Fiyat && !E.Belirsiz;
            var s = new Dugum().Ekle(P(Rs("sayac"), 54, 0, 410, 250), g.Var ? P(Dugum.Yaz("SENİN", 92 * u, Tip.C7, "#fffaf0").YGecis("#d3a75c").Italik().Lh(1).Tek().YOrta(), 54, 92, 400, 100) : P(Dugum.Yaz(kl.ToString(), 148 * u, Tip.C7, "#fffaf0").YGecis("#d3a75c").Italik().Lh(1).Tek().YOrta().Ad("sayi"), 54, 66, 392, 140), P(T(g.Var ? "KIZIL GT" : "ADIM KALDI", 43, "#fff3d8").Italik().YOrta().YGolge("0 2px 3px rgba(0,0,0,.85)"), 54, 202, 400, 48),
                P(Adim(1, 100 - g.Kirmizi), 58, 262, 170, 142), P(Adim(2, g.Kirmizi), 283, 262, 170, 142), P(new Dugum().Zemin("linear-gradient(rgba(217,178,115,0),#d9b273,rgba(217,178,115,0))").Don(7), 252, 268, 2, 108),
                P(Dugum.Satir(new Dugum().Boy(Math.Max(1, 2 * u)).Esne().Zemin("linear-gradient(90deg,rgba(201,150,63,0),#c9963f)"), T(g.Var ? g.Atis > 0 ? g.Atis + " atışta kazandın" : "Garajında" : g.Atis + 1 + ". atış", 31, "#fff1d2", Tip.C6).Italik().Lh(1), new Dugum().Boy(Math.Max(1, 2 * u)).Esne().Zemin("linear-gradient(90deg,#c9963f,rgba(201,150,63,0))")).Diz(Hiza.Orta).Bosluk(24 * u), 50, 402, 406, 38));
            Func<float, float, float[]> kb = (w, h) => new[] { 40 * u, 0, w - 12 * u, 0, w, 12 * u, w - 28 * u, h - 8 * u, w - 40 * u, h, 10 * u, h, 0, h - 12 * u, 30 * u, 8 * u };
            var ic = g.Var ? Dugum.Satir(T("GARAJDA GÖR", 46, "#fff5de").Italik().Lh(1)) : Dugum.Satir(Rs("zar", Sigdir.Icer).En(100 * u).Boy(80 * u).Kucul(0), new Dugum().En(Math.Max(1, 2.5f * u)).Boy(64 * u).Zemin("#ffd98a").Don(17).Dis(0, 2 * u, 0, 10 * u), T(E.Belirsiz && !donuyor ? "YENİDEN DENE" : "AT", 46, "#fff5de").Italik().Lh(1), T(Kit.Sayi(g.Fiyat) + " UC", 46, "#fff5de").Italik().Lh(1).Dis(0, 0, 0, 14 * u));
            s.Ekle(P(new Dugum().Zemin(g.Var ? "linear-gradient(170deg,#3cb45a,#157a30)" : donuyor ? "linear-gradient(170deg,#93191a,#67080c 55%,#82100b)" : "linear-gradient(170deg,#e0261c,#9c0d10 55%,#c5170f)").Kenar(Math.Max(1.5f, 3 * u), g.Var ? "#7be892" : "#ff7f60").Golge(g.Var ? "0 0 9px rgba(40,220,90,.5)" : "0 0 9px rgba(255,40,20,.65)").Cokgen(kb).Ekle(ic.Ortala().Bosluk(16 * u).Dolu().Saydam(az ? .66f : donuyor ? .7f : 1)).Tikla(g.Var ? Garaj : (Action)At).Ad(g.Var ? "garaj" : "at"), 0, 452, 486, 98)); return R(s, 34, 80, 490, 556);
        }
        /// <summary>Mavi (1) ve kırmızı (2) ok: ışık dönerken sırayla yanar; son sonuç, sonraki atışa kadar yanık kalır.</summary>
        Dugum Adim(int n, int yuzde)
        {
            bool yanik = isik == n; return new Dugum().Ekle(new Dugum().Mutlak(-14 * u, -22 * u, -8 * u, -22 * u).Zemin(n == 1 ? "radial-gradient(50% 50% at 50% 50%,rgba(40,160,255,.8),rgba(40,160,255,0))" : "radial-gradient(50% 50% at 50% 50%,rgba(255,40,30,.9),rgba(255,40,30,0))").Ad("isik" + n).Sonuk(!yanik),
                Dugum.Sutun(Rs("ok" + n, Sigdir.Icer).En((n == 1 ? 99 : 132) * u).Boy(60 * u), T(n + " ADIM", 38, "#fff3d8").Italik().Lh(1).Dis(4 * u, 0, 0, 0), T("%" + yuzde, 30, n == 1 ? "#7fd8ff" : "#ff7d72", Tip.C6).Italik()).Diz(Hiza.Orta).Dolu().Solar(yanik || asama == Asama.Yok ? 1 : .4f).Ad("kutu" + n));
        }

        // ---------------------------------------------------------------- yol
        static readonly float[] Durak = { 262, 356, 499, 641, 781, 926, 1066, 1208, 1354, 1496, 1660 };
        /// <summary>Yolun durakları tasarımdaki yerlerindedir; yol uzunluğu değişirse eşit aralıklı dizilir.</summary>
        float Orta(float p) { float t; if (g.Yol == Durak.Length - 1) { int i = Math.Max(0, Math.Min(Durak.Length - 2, (int)p)); t = Durak[i] + (Durak[i + 1] - Durak[i]) * (p - i); } else t = 262 + 1398 * p / g.Yol; return (t - 22) / 1798 * yolEn; }
        /// <summary>Araba başlangıçta START levhasının üstünde durur.</summary>
        float ArabaX(float p) { float b = .082f * yolEn; return p >= 1 ? Orta(p) : b + (Orta(1) - b) * Math.Max(0, p); }
        Dugum Yol()
        {
            yolEn = Y.En - ls - rs - 46 * u; int p = (int)Math.Floor(yer + .001f); float x0 = Orta(0), aEn = 142 * u; var y = new Dugum().En(yolEn).Boy(116 * u).Mutlak(dy + 640 * u, float.NaN, float.NaN, ls + 22 * u).Ekle(new Dugum().Mutlak(73 * u, yolEn * .09f, float.NaN, x0).Boy(Math.Max(2, 4 * u)).Zemin("linear-gradient(90deg,#8f98a4,#6f7884)").Saydam(.8f),
                new Dugum().Mutlak(73 * u, float.NaN, float.NaN, x0).En(Math.Max(.01f, Orta(yer) - x0)).Boy(Math.Max(2, 4 * u)).Zemin("#ff5a4c").Golge("0 0 6px #ff2416").Ad("dolu"), Rs("start").En(190 * u).Boy(80 * u).Mutlak(40 * u, float.NaN, float.NaN, yolEn * .033f));
            for (int i = 1; i < g.Yol; i++) { float w = 48 * u; Dugum D(bool gecti) => T(i.ToString(), 34, gecti ? "#fff" : "#dfe3e8", Tip.C6).Lh(1).YOrta().Kare(w).Mutlak(51 * u, float.NaN, float.NaN, Orta(i) - w / 2).Kose(w / 2).Zemin(gecti ? "radial-gradient(50% 50% at 50% 50%,#8c1013,#4c0609)" : "#222932").Kenar(Math.Max(1.3f, 3 * u), gecti ? "#ff6a58" : "#8b94a0").Golge(gecti ? "0 0 7px #ff2a1c" : ""); y.Ekle(D(false)); y.Ekle(D(true).Ad("n" + i).Sonuk(i > p)); }
            return y.Ekle(Rs("bitis").En(135 * u).Boy(105 * u).Mutlak(15 * u, yolEn * .033f), Rs("mini").En(aEn).Boy(48 * u).Mutlak(12 * u, float.NaN, float.NaN, ArabaX(yer) - aEn / 2).Ustte().Ad("araba"));
        }
        Dugum Fiyatlar()
        {
            int enAz = (g.Yol + 1) / 2; Dugum C(float sol, float sag) => new Dugum().En(Math.Max(1, 1.5f * u)).Boy(32 * u).Kucul(0).Zemin("#b98d4c").Dis(0, sag * u, 0, sol * u); Dugum K(string s) => T(s, 25, "#f7e6c0", Tip.C6).Italik().Lh(1).Kucul(0);
            var d = Dugum.Satir(T("Atış fiyatı", 29, "#ffe9c0", Tip.C6).Italik().Lh(1).Kucul(0).Dis(0, 12 * u, 0, 0), C(6, 14)).Diz(Hiza.Orta).Bosluk(8 * u).Ic(0, 20 * u, 0, 30 * u).Kose(14 * u).Zemin("linear-gradient(rgba(22,28,40,.9),rgba(12,16,25,.9))").Kenar(Math.Max(1, 1.6f * u), "rgba(160,172,200,.5)");
            for (int i = 0; i < g.Fiyatlar.Length; i++) { bool on = i == g.Atis && !g.Var; d.Ekle(T(Kit.Sayi(g.Fiyatlar[i]), 28, on ? "#1a1204" : i < g.Atis ? "#9aa0a8" : "#f3ead8", on ? Tip.C7 : Tip.C6).Italik().Lh(1).YOrta().Boy(40 * u).Esne().EnCok(97 * u).Kose(6 * u).Zemin(on ? "linear-gradient(#ffdf66,#f2a81f)" : "rgba(8,11,17,.75)").Kenar(1, on ? "#ffe9a8" : "rgba(150,160,178,.5)")); }
            return d.Ekle(C(6, 14), K($"En az {enAz} atış ({Kit.Sayi(g.Toplam(enAz))} UC)"), C(6, 14), K($"En çok {g.Yol} atış ({Kit.Sayi(g.Toplam(g.Yol))} UC)")).Boy(62 * u).Mutlak(dy + 756 * u, rs + 24 * u, float.NaN, ls + 22 * u);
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
            if (asama == Asama.Durdu && Kok != null) { var f = Kok.Bul("ekran" + isik); double z = (t - bas) / .75; if (f != null) f.SolmaKoy((float)(z < .4 ? .72 + .28 * Math.Cos(z * Math.PI * 10) : 1 - .5 * (z - .4) / .6)); } // sonuç rengi iki kez çakar
            if (t < sonraki) return;
            if (asama == Asama.Donuyor)
            {
                if (sonuc != null && t - bas > 1.1) { asama = Asama.Yavasliyor; kalan = toplam = 6 + (isik == sonuc.Adim ? 0 : 1); } else { sonraki = t + .085; Isik(3 - isik); return; }
            }
            if (asama == Asama.Yavasliyor)
            {
                if (kalan > 0) { kalan--; Isik(3 - isik); double o = 1 - (double)kalan / toplam; sonraki = t + .09 + .33 * Math.Pow(o, 2.4); return; }
                asama = Asama.Durdu; Y.Cihaz.Titret(isik == 2 ? 40 : 15); bas = t; sonraki = t + .75; return;
            }
            asama = Asama.Ilerliyor; bas = t; sonTik = 0; for (int i = 1; i < 3 && Kok != null; i++) { var f = Kok.Bul("ekran" + i); if (f != null) f.Gorun(false); }
        }
        void Isik(int n)
        {
            isik = n; Y.Cihaz.Ses("ui_tik"); if (Kok == null) return; for (int i = 1; i < 3; i++) { bool y = i == n; var a = Kok.Bul("isik" + i); if (a == null) return; a.Gorun(y); Kok.Bul("kutu" + i).SolmaKoy(y ? 1 : .4f); var f = Kok.Bul("ekran" + i); f.Gorun(y); f.SolmaKoy(.9f); }
        }
        void Yurut() { if (Kok == null) return; var a = Kok.Bul("araba"); if (a == null) return; a.YerKoy(ArabaX(yer) - a.w / 2, a.y); Kok.Bul("dolu").EnKoy(Math.Max(.01f, Orta(yer) - Orta(0))); for (int i = 1; i < g.Yol; i++) Kok.Bul("n" + i).Gorun(i <= yer + .001f); var s = Kok.Bul("sayi"); if (s != null) s.YaziKoy((g.Yol - (int)Math.Floor(yer + .001f)).ToString()); }
        void Bitti() { asama = Asama.Yok; bool b = sonuc.Bitti; Yerles(sonuc.Durum); sonuc = null; if (b) { kutla = true; Y.Cihaz.Ses("esya_al"); Y.Cihaz.Titret(40); } Yenile(); }
        Dugum Kutlama()
        {
            float boy = 200 * u; return Dugum.Sutun(Dugum.Yaz("TEBRİKLER", 38 * u, Tip.C7, "#ffe2a0").Italik().Lh(1).Tek(), Dugum.Res(Vitrin, Sigdir.Icer).En(boy * VitrinOran).Boy(boy).Canlandir(Canli.Buyu, .35f), Dugum.Yaz($"KIZIL GT artık senin · {g.Atis} atış, {Kit.Sayi(g.Harcanan)} UC", 18 * u, Tip.C6, "#fff").Lh(1.2f).Tek(),
                Dugum.Satir(Kit.Dugme("TAMAM", Geri, 46).EnAz(130), Kit.AltinDugme("GARAJDA GÖR", Garaj, 46).EnAz(130)).Bosluk(10)).Ortala().Bosluk(8 * u).Dolu().Zemin("radial-gradient(70% 70% at 50% 46%,rgba(170,24,34,.97),rgba(12,8,14,.98))").Tikla(() => { }, true).Ad("kutlama");
        }
    }
}
