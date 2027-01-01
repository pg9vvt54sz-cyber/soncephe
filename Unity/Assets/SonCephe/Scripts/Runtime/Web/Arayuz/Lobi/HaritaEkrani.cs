using System;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Tam ekran harita sayfası (web/haritasayfa.js): rütbe, Klasik / Ambar / Eğitim sekmeleri, bakış, Tekli / İkili / 4’lü ve büyük harita kartları.</summary>
    public sealed class HaritaEkrani : OyunEkrani
    {
        static readonly (string k, string ad, string alt)[] Sekmeler = {
            ("klasik", "Klasik Mod", "Aynı maç türünü ve bakışı seçen oyuncular aynı maça girer."), ("ambar", "Ambar", "Küçük haritalarda sınıf ve silah maç içinde seçilir, ölen yeniden doğar."), ("egitim", "Eğitim", "Tek kişiliktir, sunucuya bağlanmadan da oynanır. Kazanım verilmez.") };
        /// <summary>Seçili büyük haritanın oyuncu sayısına göre: Karayel 100, Çanakkale 52 kişi.</summary>
        string TurAlt(int i) { int n = O.HaritaAdi == "ada" ? 100 : O.HaritaAdi == "canakkale" ? 52 : 0; return i == 0 ? n > 0 ? $"Tek başına {n - 1} rakibe karşı" : "Tek başına" : i == 1 ? n > 0 ? $"İki kişilik {n / 2} takım" : "İki kişilik takımlar" : n > 0 ? $"Dört kişilik {n / 4} takım" : "Dört kişilik takımlar"; }
        string sek; bool liste;
        public override Konu Konular => Konu.Lobi | Konu.Rutbe | Konu.Hesap;
        public override void Acildi() { sek = O.Harita.Grup; Is(A.Rutbe.Yenile, _ => { }); }
        public override void Geri() { if (liste) { liste = false; Yenile(); } else Kapat(); }
        string BuMod => new[] { "tekli", "ikili", "manga" }[O.Tur] + (O.Fpp ? "1" : "");

        public override Dugum Ciz()
        {
            bool buyuk = sek == "klasik"; int tur = O.Tur; int puan = 0, kad = 0; if (A.Rutbe.Modlar.TryGetValue(BuMod, out var r)) { puan = r.Puan; kad = r.Kademe; } var (oran, kalan) = Kademe.Ilerleme(puan, kad);
            var bas = Dugum.Satir(Dugum.Satir(Dugum.Sim("so_sol", 26)).Ortala().Kare(44).Tikla(Geri).Ad("geri"),
                Dugum.Satir(Oge.Rozet(kad, 46), Dugum.Sutun(Dugum.Yaz(18, Tip.C7, "#eef1f3", Dugum.P(Kademe.Ad(kad) + " "), Dugum.P(kalan > 0 && kad < Kademe.Fatih ? $"({puan} / {puan + kalan})" : $"({puan})", "#d6dbdf")).Lh(1.05f).Ara(.3f).Tek(),
                    Dugum.Yaz(kad >= Kademe.Fatih ? "En yüksek rütbe" : $"Sonraki rütbeye {kalan} puan", 13, Tip.B5, "#aab2ba").Lh(1.1f).Ara(.3f), Kit.Cubuk((float)oran, 4, "#ffc94d", "rgba(255,255,255,.18)", 2).En(170)).Bosluk(2)).Diz(Hiza.Orta).Bosluk(10).Ic(0, 10, 0, 4).Boy(54).Tikla(() => O.Sayfa("rutbe"))).Diz(Hiza.Orta).Bosluk(6).Boy(58).Kucul(0);
            bool dar = Y.En - Y.GS - Y.GR < 790; /* çentikli ve küçük telefonlarda üst sıra ekrana sığsın */ var cub = Dugum.Satir().Boy(44).Kucul(0).KenarA(1, "rgba(255,255,255,.2)").Diz(Hiza.Esnet).Ustte();
            foreach (var x in Sekmeler) { string k = x.k; bool s = k == sek; cub.Ekle(Dugum.Yaz(x.ad, 18, Tip.C7, s ? "#d8fff2" : "#a4acb4").Lh(1.2f).Ara(.4f).YOrta().Tek().Ic(0, dar ? 10 : 20).EnAz(dar ? 88 : 120).Zemin(s ? "linear-gradient(rgba(120,220,190,.05),rgba(120,220,190,.3))" : null).KenarA(3, s ? "#a9f0dc" : "transparent").Tikla(() => { sek = k; liste = false; kayma.Remove("hrt"); Yenile(); })); }
            cub.Ekle(new Dugum().Esne());
            if (buyuk)
            {
                Dugum B(string y, bool s, bool b) => Dugum.Yaz(y, 16, Tip.C7, s ? "#15181c" : "#eef1f3").Lh(1.2f).Tek().Ara(.3f).YOrta().Ic(0, dar ? 10 : 15).Zemin(s ? "#ffc94d" : null).Tikla(() => O.BakisSec(b));
                cub.Ekle(Dugum.Satir(B("3. Şahıs", !O.Fpp, false), B("1. Şahıs", O.Fpp, true)).Boy(38).Kendi(Hiza.Orta).Diz(Hiza.Esnet).Zemin("rgba(18,21,25,.7)").Kenar(1, "rgba(255,255,255,.45)").Kucul(0));
                cub.Ekle(Dugum.Satir(Dugum.Sim("takim", 20), Dugum.Yaz(Oturum.TurunAdi(tur), 16, Tip.C7, "#eef1f3").Lh(1.2f).Ara(.3f).Tek(), Oturum.TurunBoyu(tur) > 1 ? Dugum.Yaz(O.OtoTakim ? dar ? "Otomatik" : "Otomatik Eşleme" : dar ? "Kapalı" : "Eşleme kapalı", 16, Tip.C7, "#c7ced4").Lh(1.2f).Ara(.3f).Tek() : null, Dugum.Sim("ok_ince", 16).Don(liste ? -90 : 90))
                    .Diz(Hiza.Orta).Bosluk(8).Ic(0, 12).Boy(38).Kendi(Hiza.Orta).Dis(0, 0, 0, 10).Zemin("rgba(18,21,25,.7)").Kenar(1, "rgba(255,255,255,.45)").Kucul(0).Tikla(() => { liste = !liste; Yenile(); }).Ad("tur"));
            }
            var kart = new Dugum().Izgara(2).Bosluk(10).Ic(10, 0).Dis(6, 0); int n = 0; foreach (var h in HaritaBilgi.Hepsi) if (h.Grup == sek) n++;
            foreach (var h in HaritaBilgi.Hepsi)
            {
                if (h.Grup != sek) continue; bool s = O.HaritaAdi == h.Anahtar; string k = h.Anahtar;
                kart.Ekle(new Dugum().Kapla(n == 1 ? 2 : 1).BoyAz(Math.Max(150, Y.Boy - 200)).Zemin("#0d1013").Kenar(2, s ? "#ffc94d" : "transparent").Kirp().Tikla(() => O.HaritaSec(k)).Ad("hr_" + k).Ekle(
                    Dugum.Res(h.Gorsel).Dolu(), new Dugum().Yer(new Olcu(0, 45), 0, 0, 0).Zemin("linear-gradient(transparent,rgba(6,8,10,.88))"), s ? Dugum.Yaz("SEÇİLİ", 14, Tip.C7, "#15181c").Lh(1.29f).Ara(.3f).Tek().Ic(3, 10).Mutlak(0, float.NaN, float.NaN, 0).Zemin("#ffc94d") : null,
                    Dugum.Sutun(Dugum.Yaz(23, Tip.C7, "#eef1f3", Dugum.P(h.Ad + " "), Dugum.P(h.Boy, "#dfe4e8", 16, Tip.C6)).Lh(1).Ara(.3f).YGolge("0 1px 3px #000"), Dugum.Yaz(h.Kisa, 13, Tip.B5, "#dfe4e8").Lh(1.25f).Ara(.3f).YGolge("0 1px 2px #000")).Bosluk(2).Mutlak(float.NaN, 12, 9, 12)));
            }
            string alt = ""; foreach (var x in Sekmeler) if (x.k == sek) alt = x.alt;
            var kok = Tam(bas, cub, Dugum.Sutun(kart).Kaydir("hrt").Esne(), Dugum.Satir(Dugum.Yaz(alt, 12.5f, Tip.B5, "#aab2ba").Lh(1.3f).Kucul(1),
                Dugum.Yaz("TAMAM", 17, Tip.C7, "#15181c").Lh(1.2f).Ara(.3f).YOrta().Tek().Ic(0, 30).Boy(38).Kucul(0).Zemin(Tema.AltinZemin).Kenar(1, "#ffe39b").Tikla(Kapat)).Dagit(Dagit.Arasi).Diz(Hiza.Orta).Bosluk(14).Kucul(0)).Zemin("radial-gradient(120% 90% at 70% 0,#34393f,#1a1d21 62%,#121417)");
            kok.Ic(Y.GU, 14 + Y.GR, 8 + Y.GA, 14 + Y.GS);
            if (liste && buyuk)
            {
                var L = Dugum.Sutun().En(Math.Min(330, Y.En * .6f)).Mutlak(Y.GU + 58 + 46, 14 + Y.GR).Zemin("#23282e").Kenar(1, "rgba(255,255,255,.25)").Golge("0 10px 30px rgba(0,0,0,.6)").Tikla(() => { }, true);
                for (int i = 0; i < 3; i++) { int j = i; L.Ekle(Dugum.Satir(Dugum.Yaz(Oturum.TurunAdi(i), 18, Tip.C7, i == tur ? "#ffd777" : "#eef1f3").Lh(1.2f).Ara(.3f).EnAz(44).Tek(), Dugum.Yaz(TurAlt(i), 13, Tip.B5, "#aab2ba").Lh(1.2f).Ara(.3f)).Diz(Hiza.Orta).Bosluk(12).Ic(0, 14).Boy(46).KenarA(1, "rgba(255,255,255,.1)").Tikla(() => { O.TurSec(j); liste = false; Yenile(); })); }
                bool tek = Oturum.TurunBoyu(tur) < 2, oto = O.OtoTakim;
                L.Ekle(Dugum.Satir(Dugum.Sutun(Dugum.Yaz("OTOMATİK TAKIM", 18, Tip.O7, "#eef1f3").Lh(1.2f).Ara(.4f).Tek(), Dugum.Yaz(tek ? "Tekli maçta herkes tek başına oynar." : oto ? "Aynı türü arayan gerçek oyuncular takımındaki boş yerlere gelir." : "Yalnız davet ettiğin arkadaşlarla oynarsın; boş yer açık kalır.", 12.5f, Tip.B5, "#aab3ba").Lh(1.3f).Dis(2, 0, 0, 0)).Esne(),
                    tek ? null : Dugum.Yaz(oto ? "AÇIK" : "KAPALI", 15, Tip.C7, oto ? "#7fe596" : "#ff9a8f").Lh(1).Ara(.3f).YSag().EnAz(52).Kucul(0).Tek(),
                    tek ? null : new Dugum().En(50).Boy(28).Kucul(0).Kose(14).Zemin(oto ? "#2fae52" : "#4a5058").Ekle(new Dugum().Kare(22).Kose(11).Zemin("#fff").Mutlak(3, float.NaN, float.NaN, oto ? 25 : 3))).Diz(Hiza.Orta).Bosluk(12).Ic(8, 12).Zemin("#1b1f24").Tikla(tek ? null : (Action)O.OtoDegis).Ad("oto"));
                kok.Ekle(new Dugum().Mutlak(0, 0, 0, 0).Tikla(() => { liste = false; Yenile(); }, true), L);
            }
            return kok;
        }
    }
}
