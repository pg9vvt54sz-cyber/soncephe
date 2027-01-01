using System;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Harita seçimi: arkada harita, solda adı ve bilgisi; sağdaki panoda rütbe, kamera, takım ve otomatik eşleştirme.</summary>
    public sealed class HaritaEkrani : TasarimEkrani
    {
        static readonly string[] Takimlar = { "Tekli", "İkili", "4’lü" };
        bool liste;
        public override Konu Konular => Konu.Lobi | Konu.Rutbe | Konu.Hesap;
        public override void Acildi() => Is(A.Rutbe.Yenile, _ => { });
        public override void Geri() { if (liste) { liste = false; Yenile(); } else Kapat(); }
        string BuMod => new[] { "tekli", "ikili", "manga" }[O.Tur] + (O.Fpp ? "1" : "");

        public override Dugum Ciz()
        {
            Olc(); var h = O.Harita; float alt = Math.Max(Y.GA / u, 48), sol = Math.Max(olcu.Sol / u + 8, 72); var b = h.Kisa.Split('·');
            Dugum B(string sim, string y) => Dugum.Satir(Dugum.Sim(sim, 41 * u, Sari), T(y, 31).YGolge(G2)).Diz(Hiza.Orta).Bosluk(13 * u); Dugum C() => new Dugum().En(1.5f).Boy(36 * u).Zemin(Sari).Kucul(0);
            var ad = Dugum.Sutun(
                Dugum.Satir(Dugum.Sim("onay", 32 * u, "#fff"), T("SEÇİLİ", 30, "#fff").Italik()).Ortala().Bosluk(11 * u).En(158 * u).Boy(45 * u).Zemin("linear-gradient(90deg,#d8101c,#a60a12)").Cokgen((w, y) => new[] { 15 * u, 0, w, 0, w - 15 * u, y, 0, y }).Dis(0, 0, 0, -6 * u),
                Dugum.Yaz(h.Ad, 112 * u, Tip.C7, Krem).Italik().Lh(1.12f).Tek().YGolge("0 3px 10px rgba(0,0,0,.75)"),
                Dugum.Satir(B("tas_olcu", h.Boy), C(), B("lb_kisi", b[0].Trim()), C(), B("tas_sure", "Yaklaşık " + b[1].Trim().Replace("yaklaşık ", "").Replace("dakika", "dk"))).Diz(Hiza.Orta).Bosluk(27 * u).Dis(6 * u, 0, 0, 0),
                Dugum.Yaz("Siperler   •   Yeraltı tünelleri   •   Tanklar", 28 * u, Tip.B5, "#fff").Lh(1.2f).Tek().YGolge(G2).Dis(19 * u, 0, 0, 0)).Diz(Hiza.Bas).Mutlak(float.NaN, float.NaN, (alt + 10) * u, sol * u).Tikla(() => O.HaritaSec(h.Anahtar)).Ad("hr_" + h.Anahtar);
            var k = new Dugum().Dolu().Ekle(Arka("Arayuz/Lobi/tas_harita"), new Dugum().Mutlak(float.NaN, 0, 0, 0).BoyY(52).Zemin("linear-gradient(rgba(5,8,11,0),rgba(5,8,11,.6))"), UstSerit("Klasik Mod"), ad, Panel()); return k;
        }

        Dugum Panel()
        {
            const float w = 565, bo = 658; int tur = O.Tur, puan = 0, kad = 0; if (A.Rutbe.Modlar.TryGetValue(BuMod, out var r)) { puan = r.Puan; kad = r.Kademe; } var (oran, kalan) = Kademe.Ilerleme(puan, kad); bool son = kad >= Kademe.Fatih, tek = Oturum.TurunBoyu(tur) < 2, oto = O.OtoTakim && !tek;
            float ust = Ust + 40, yer = Math.Max(ust, ust + (H - Ust - bo - 40 - Math.Max(48, Y.GA / u)) * .5f); var p = Koy(Pano(), X1 - w + 4, yer, w, bo).Canlandir(Canli.SagdanGel, .35f);
            var cubuk = new Dugum().Boy(12 * u).Kose(6 * u).Zemin("rgba(150,160,160,.55)").Ekle(new Dugum().Mutlak(0, float.NaN, 0, 0).EnY((float)Math.Min(1, Math.Max(.03, oran)) * 100).Kose(6 * u).Zemin("linear-gradient(#ffc93c,#f5a418)"));
            p.Ekle(Koy(Dugum.Satir(Oge.Rozet(kad, 112 * u)).Ortala(), 38, 30, 112, 128).Tikla(() => O.Sayfa("rutbe")),
                Koy(Dugum.Sutun(Dugum.Satir(T(Kademe.Ad(kad), Math.Min(38, 420f / Kademe.Ad(kad).Length)).Esne(), T(son ? Kit.Sayi(puan) : Kit.Sayi(puan) + " / " + Kit.Sayi(puan + kalan), 29, Krem, Tip.C6)).Diz(Hiza.Orta).Boy(52 * u), cubuk.Dis(8 * u, 0, 8 * u, 0), T(son ? "En yüksek rütbe" : $"Sonraki rütbeye {Kit.Sayi(kalan)} puan", 26, Krem, Tip.C6)), 168, 35, 369, 112).Tikla(() => O.Sayfa("rutbe")).Ad("rutbe"),
                Koy(Cizgi("rgba(226,184,119,.8)"), 37, 170, 497, 1).Boy(1), Koy(T("Kamera", 33), 50, 182, 300, 40),
                Koy(Secim(new[] { (false, "3. Şahıs"), (true, "1. Şahıs") }, O.Fpp, v => O.BakisSec(v), 65, 33), 45, 231, 484, 65),
                Koy(Dugum.Satir(Dugum.Satir(Dugum.Sim("lb_kisi", 42 * u, Krem)).Ortala().En(84 * u), Dikme(34), T("Takım", 33).Dis(0, 0, 0, 24 * u).Esne(), T(Takimlar[tur], 33), Dugum.Sim("ok_ince", 32 * u, Krem).Don(liste ? -90 : 90)).Diz(Hiza.Orta).Bosluk(18 * u).Ic(0, 18 * u, 0, 0).Kose(8 * u).Zemin(Cam).Kenar(1.3f, Ince).Tikla(() => { liste = !liste; Yenile(); }).Ad("tur"), 37, 324, 492, 60),
                Koy(Dugum.Satir(T("Otomatik eşleştirme", 32).Esne(), Anahtar_(oto, null)).Diz(Hiza.Orta).Saydam(tek ? .5f : 1).Tikla(() => { if (tek) Y.Uyari("Tekli maçta herkes tek başına oynar."); else O.OtoDegis(); }).Ad("oto"), 50, 402, 478, 58),
                Koy(AnaDugme("TAMAM", "onay", 68, Kapat), 30, 492, 507, 106));
            if (liste)
            {
                var L = Dugum.Sutun().Kose(8 * u).Zemin("#101c21").Kenar(1.3f, Ince).Golge("0 8px 20px rgba(0,0,0,.7)").Kirp(); for (int i = 0; i < 3; i++) { int j = i; L.Ekle(Dugum.Satir(Dugum.Sim("onay", 28 * u, i == tur ? "#151006" : "rgba(0,0,0,0)"), T(Takimlar[i], 33, i == tur ? "#151006" : Krem)).Diz(Hiza.Orta).Bosluk(18 * u).Ic(0, 24 * u).Esne().Zemin(i == tur ? SariZemin : null).Tikla(() => { O.TurSec(j); liste = false; Yenile(); }).Ad("tur" + i)); }
                p.Ekle(Koy(L, 37, 388, 492, 210));
            }
            return p;
        }
    }
}
