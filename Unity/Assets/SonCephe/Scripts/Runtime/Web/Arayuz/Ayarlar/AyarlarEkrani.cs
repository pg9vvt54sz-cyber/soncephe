using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Ayarlar (web/game.js settingsHtml, genel118.js, kod118.js): Genel, Grafikler ve Ses, Kontroller, Hassasiyet, Hesap; yetkili hesapta Yönetim. Kontroller doğrudan düğme düzenleyicisini açar.</summary>
    public sealed class AyarlarEkrani : TasarimEkrani
    {
        /// <summary>Maçta açıldıysa "MAÇTAN ÇIK" düğmesinin işi.</summary>
        public Action macBirak; string sekme { get => O.ayarSekme; set => O.ayarSekme = value; } string alt { get => O.ayarAlt; set => O.ayarAlt = value; } string acik = "", kod = "", eski = "", yeni = "", kSifre = "", sMsg = "", kMsg = "", kKod = ""; bool sAc, kAc; YonetimBolumu yon; AyarKaydi K_ => O.Ayar; AyarModeli M => O.Ayarlar;
        public override Konu Konular => Konu.Yok; bool Yonetir => A != null && A.Hesap.Bilgi != null && (A.Hesap.Bilgi.Yonetici || A.Hesap.Bilgi.Yetkili);
        public void YonetimYeni() { if (yon != null && sekme == "yonetim") yon.Yeni(); }
        public void YetkiDegisti() { if (!Yonetir && sekme == "yonetim") sekme = "genel"; yon = null; Yenile(); }
        public void Sekme(string k) { sekme = k; Yenile(); }

        static readonly (string k, string ad, string sim)[] Bolumler = { ("genel", "Genel", "ayar"), ("grafik", "Grafikler", "tas_ekran"), ("kontrol", "Kontroller", "tas_kol"), ("hassasiyet", "Hassasiyet", "tas_nisan"), ("hesap", "Hesap", "tas_cerceve"), ("yonetim", "Yönetim", "pr_kalkan") };
        public override Dugum Ciz()
        {
            Olc(); if (sekme == "yonetim" && !Yonetir) sekme = "genel"; float son = Alt - 12; var sol = Koy(Pano(34), X0, 108, 329, son - 108).Ekle(Koy(Dugum.Res("Arayuz/Lobi/tas_bayrak", Sigdir.Doldur), -1, -3, 331, 188)); int i = 0;
            foreach (var (k, ad, sim) in Bolumler)
            {
                if (k == "yonetim" && !Yonetir) continue; string s = k; sol.Ekle(Koy(Menu(ad, sim, sekme == k, () => { if (s == "kontrol") { var f = O.Uygulama.DugmeDuzenle; if (f == null) Y.Uyari("Düğme düzenleyicisi açılamadı"); else f(); return; } sekme = s; acik = ""; Yenile(); }, 71, 32), 17, 186 + i++ * 75, 297, 71).Ad("ay:" + k));
            }
            var g = Dugum.Sutun().Kaydir("ay" + sekme + alt).Bosluk(10 * u).Ic(4 * u, 4 * u, 6 * u, 4 * u);
            switch (sekme) { case "genel": Genel(g); break; case "grafik": Grafik(g); break; case "hassasiyet": Hassas(g); break; case "hesap": Hesap(g); break; case "yonetim": if (yon == null) yon = new YonetimBolumu(this); { var p = Pk(false).Ic(22 * u, 26 * u); g.Ekle(p); yon.Ciz(p); } break; }
            return new Dugum().Dolu().Ekle(Arka("Arayuz/Lobi/tas_salon"), UstSerit("Ayarlar", macBirak != null ? Dugum.Satir(Dg("MAÇTAN ÇIK", () => { Kapat(); macBirak(); }, 3, 28).Boy(50 * u).Ad("macbirak")).Diz(Hiza.Orta) : null), sol, Koy(g, X0 + 338, 131, X1 - X0 - 334, son - 127));
        }

        // ---------------------------------------------------------------- parçalar
        const string Yaz_ = "#dfe0d8"; static readonly string Bolu = "rgba(217,190,140,.38)";
        /// <summary>Ayar panosu. iki: iki sütun.</summary>
        Dugum Pk(bool iki = true) { var p = Pano(26, false).Kucul(0).Ic(0, 50 * u, 0, 40 * u); return iki ? p.Izgara(-550, -606).Bosluk(80 * u, 0) : p; }
        /// <summary>Son satır dışındaki ayarların altına ince çizgi.</summary>
        static Dugum Ayrac(Dugum d) => d.KenarA(1, Bolu);
        Dugum Bt(string s, Action a, string ad, bool on = false) => Dg(s, a, on ? 1 : 0, 27).Boy(Math.Max(27, 54 * u)).Ic(0, 16 * u).Ad(ad);
        Dugum Bas_(string s) => Dugum.Satir(T(s, 31, Sari)).Diz(Hiza.Orta).Boy(58 * u).Kucul(0).KenarA(1, Bolu);
        Dugum Sol(string s, float boy = 25, string renk = Soluk) => Dugum.Yaz(s, boy * u, Tip.C6, renk).Lh(1.35f).Dis(9 * u, 0).Kucul(0);
        Dugum Ad_(string ad, string not) => Dugum.Satir(T(ad, 32).Kucul(1), not == null ? null : Dugum.Satir(Dugum.Satir(Dugum.Yaz("?", 24 * u, Tip.C7, Krem).Lh(1).Tek()).Ortala().Kare(33 * u).Kucul(0).Kose(17 * u).Kenar(Math.Max(1.2f, 2.4f * u), Krem)).Ortala().Ic(8 * u, 12 * u).Kucul(0).Tikla(() => { acik = acik == ad ? "" : ad; Yenile(); }).Ad("?" + ad)).Diz(Hiza.Orta).Bosluk(2 * u);
        Dugum Not_(string ad, string not) => not != null && acik == ad ? Dugum.Yaz(not, 24 * u, Tip.C6, Soluk).Lh(1.3f).Ic(0, 0, 10 * u, 0) : null;
        Dugum An(string k, string ad, string not = null) { bool on = M.Acik(k); return Ayrac(Dugum.Sutun(Dugum.Satir(Ad_(ad, not).Esne().EnAz(0), Anahtar_(on, null)).Diz(Hiza.Orta).Bosluk(8 * u).Ic(0, 18 * u, 0, 0).BoyAz(66 * u).Tikla(() => { K_.Yaz(k, !on); Yenile(); }).Ad("b:" + k), Not_(ad, not)).Dagit(Dagit.Orta)); }
        Dugum Se(string k, string ad, (string v, string ad)[] L, string not, bool cizgi = false) { var d = Dugum.Sutun(Ad_(ad, not).Boy(48 * u), Secim(L, M.Secim(k), v => { K_.Yaz(k, v); Yenile(); }, 48, 31, "s:" + k + ":").En((L.Length == 2 ? 353 : 513) * u).Kendi(Hiza.Bas), Not_(ad, not)).Ic(1 * u, 0, (cizgi ? 16 : 4) * u, 0); return cizgi ? Ayrac(d) : d; }
        /// <summary>Çekerken değer hemen geçerli olur, bırakınca saklanır.</summary>
        Dugum Sr(double v, double a, double b, double adim, Action<double, bool> f, string ad) { double Y_(float t) => Math.Round((a + (b - a) * t) / adim) * adim; return Kay((float)((v - a) / (b - a)), t => { f(Y_(t), false); Yenile(); }, t => { f(Y_(t), true); Yenile(); }).Ad(ad); }
        static Dugum Kay(float v, Action<float> f, Action<float> b) => Kit.Surgu(v, f, b, Sari);

        // ---------------------------------------------------------------- Genel
        static readonly (string, string)[] DB = { ("dokun", "Dokun"), ("birak", "Bırak") }, UC = { ("dokun", "Dokun"), ("tut", "Basılı Tut"), ("karma", "Karma") }, NI = { ("nokta", "Kırmızı Nokta"), ("ucgen", "Yeşil Üçgen"), ("beyaz", "Beyaz Nokta"), ("siyah", "Siyah Çizgi") };
        Dugum NisanSec()
        {
            string si = M.Secim("nisIsr"); var d = Dugum.Satir().Bosluk(9 * u).Esne().Boy(Math.Max(26, 49 * u));
            foreach (var (v, ad) in NI)
            {
                string q = v; bool on = v == si; Dugum im = v == "nokta" ? new Dugum().Kare(15 * u).Kose(8 * u).Zemin("#ff1e14") : v == "beyaz" ? new Dugum().Kare(18 * u).Kose(9 * u).Zemin("#fff") : v == "ucgen" ? new Dugum().En(27 * u).Boy(24 * u).Zemin("#22e01c").Cokgen((w, h) => new[] { w / 2, 0, w, h, 0, h }) : new Dugum().En(28 * u).Boy(5 * u).Zemin("#fff");
                d.Ekle(Dugum.Satir(im.Kucul(0), T(ad, 29, on ? "#fff" : Krem).YGolge(G2)).Ortala().Bosluk(20 * u).Esne().Kose(7 * u).Zemin(on ? SariZemin : Cam).Kenar(on ? Math.Max(1.4f, 2.6f * u) : 1, on ? "#ffd277" : Ince).Golge(on ? "0 0 6px rgba(255,160,30,.55)" : "").Tikla(() => { K_.Yaz("nisIsr", q); Yenile(); }).Ad("s:nisIsr:" + v));
            }
            return d;
        }
        void Genel(Dugum g)
        {
            const string nn = "Silahta dürbün yokken nişan alınca ekranın ortasında görünen işaret. 3x, 4x, 6x ve 8x dürbünlerin çizgisi değişmez.";
            g.Ekle(Pk().Ekle(An("aimAssist", "Nişan Yardımı", "Nişangâh düşmanın üstündeyken bakış yavaşlar. Mermiyi yönlendirmez."), An("duvarE", "Duvar Engellemesi", "Silahının önü duvarla kapalıysa nişangâhta kırmızı çarpı çıkar."),
                Se("kurAtes", "Kurmalı Tüfek Atış Modu", DB, "Kar98k, M24, AWM. Dokun: basınca ateş eder. Bırak: basılıyken nişan alırsın, parmağını kaldırınca ateş eder.", true), Se("pomAtes", "Pompalı Atış Modu", DB, "Dokun: basınca ateş eder. Bırak: parmağını kaldırınca ateş eder.", true),
                Dugum.Sutun(Dugum.Satir(Ad_("Nişan İşareti", nn).Kucul(0), NisanSec()).Diz(Hiza.Orta).Bosluk(8 * u).BoyAz(63 * u), Not_("Nişan İşareti", nn)).Ic(0, 0, 7 * u, 0).Kapla(2)));
            g.Ekle(Pk().Ic(0, 50 * u, 9 * u, 40 * u).Ekle(An("leanAds", "Eğil & Dürbün Aç", "Sağa ya da sola eğilince dürbün de açılır."), An("dikiz", "Dikiz & Ateş", "Kapatırsan sağa ve sola eğilme düğmeleri kalkar."),
                Se("egMod", "Eğilme Modu", UC, "Dokun: dokununca eğilir, yeniden dokununca doğrulur. Basılı Tut: basılıyken eğilir. Karma: kısa dokunursan kalır, basılı tutarsan bırakınca doğrulur."), An("egKam", "Eğilirken Kamera Dönüşü", "Eğilme düğmesine basan parmağını sürükleyerek kamerayı da çevirirsin."),
                Se("aimMode", "Dürbün Modu", UC, "Dokun: dokununca açılır, yeniden dokununca kapanır. Basılı Tut: basılıyken açıktır. Karma: kısa dokunursan açık kalır, basılı tutarsan bırakınca kapanır."), An("nisKam", "Nişan Alırken Kamera Dönüşü", "Nişan düğmesine basan parmağını sürükleyerek kamerayı da çevirirsin.").KenarA(0, "transparent")));
            double z = M.Sayi("tppUz"); void Uz(double v, bool b) { v = Math.Round(Math.Max(.7, Math.Min(1.6, v)), 2); if (b) K_.Yaz("tppUz", v); else K_.Gecici("tppUz", v); } const string un = "Sola çekince karakterin yakınlaşır, sağa çekince uzaklaşır. Duvara yaslanınca kamera yine öne gelir.", ua = "3. Şahıs Kamera Uzaklığı";
            g.Ekle(Pk(false).Ekle(Dugum.Satir(Ad_(ua, un).Kucul(0), Pm("−", () => { Uz(z - .05, true); Yenile(); }, "uz-").Dis(0, 0, 0, 14 * u), Sr(z, .7, 1.6, .05, Uz, "uz").Esne(), Pm("+", () => { Uz(z + .05, true); Yenile(); }, "uz+"), T(Math.Round(z * 100) + "%", 40, "#ffdf9a").En(104 * u).YSag()).Diz(Hiza.Orta).Bosluk(18 * u).BoyAz(77 * u), Not_(ua, un)));
            g.Ekle(Pk().Ekle(An("gozB", "Göz Butonu", "Gözü basılı tutup sürükle: yönün ve ateşin değişmeden etrafına bakarsın."), An("tirman", "Tırmanma", "Zıpla düğmesi önündeki pencereden geçirir, duvardan atlatır, sandığın üstüne çıkarır. Kapalıyken yalnız zıplar."), An("otoKapi", "Otomatik Kapı", "Koşarak yaklaştığın kapalı kapı kendiliğinden açılır."), An("autoPick", "Otomatik Eşya Toplama"),
                An("autoHelmet", "İyi Kaskı Otomatik Tak"), An("hideHelmet", "Kaskı Gizle", "Kask kafada görünmez, koruması sürer."), An("rotMap", "Mini Harita Dönsün", "Mini harita baktığın yöne göre döner.").KenarA(0, "transparent"), An("vibrate", "Titreşim", "Hasar alınca telefon titrer.").KenarA(0, "transparent")));
            if (O.Uygulama.Bilgisayar) g.Ekle(Dugum.Satir(Bt("OYUNDAN ÇIK", () => Y.Onayla(macBirak != null ? "Maç sürüyor. Oyundan çıkmak istediğine emin misin?" : "Oyundan çıkmak istediğine emin misin?", "Çık", () => { O.Uygulama.OyundanCik(); return Task.CompletedTask; }), "oyundancik")).Kucul(0));
        }
        Dugum Pm(string s, Action a, string ad) => Dugum.Satir(Dugum.Yaz(s, 44 * u, Tip.C7, Krem).Lh(.9f).Tek()).Ortala().En(Math.Max(32, 69 * u)).Boy(Math.Max(26, 52 * u)).Kucul(0).Kose(7 * u).Zemin(Cam).Kenar(1.2f, Ince).Tikla(a).Ad(ad);

        // ---------------------------------------------------------------- Grafikler | Ses
        static readonly (string k, string ad, string kutu, bool y)[] SES = { ("vol", "Ana Ses", "aVol", false), ("efVol", "Efektler", "aEf", false), ("sfxVol", "Silah", "aSilah", true), ("aracVol", "Araç", "aArac", true), ("adimVol", "Ayak ve Hareket", "aAdim", true), ("uiVol", "Arayüz", "aUi", false), ("muzikVol", "Fon Müziği", "aMz", false), ("sesDuzey", "Sesli Konuşma", "aKs", false), ("mikDuzey", "Mikrofon", "", true) };
        Dugum Sira() => Dugum.Satir().Bosluk(12 * u).Dis(7 * u, 0).Kucul(0);
        void Grafik(Dugum g)
        {
            g.Ekle(Pk(false).Ic(15 * u, 40 * u).Ekle(Secim(new[] { ("grafik", "Grafikler"), ("ses", "Ses") }, alt, v => { alt = v; acik = ""; Yenile(); }, 58, 32, "alt:"))); if (alt == "ses") { SesCiz(g); return; } bool lobi = M.Secim("gtab") == "lobi"; int fs = M.Fps(lobi), du = M.Duzey(lobi), en = O.Uygulama.EnFps;
            var fl = new List<(int, string)>(); foreach (int v in M.FpsListesi()) fl.Add((v, v + " FPS")); var dl = new List<(int, string)>(); for (int i = 1; i <= AyarModeli.Sinir(fs); i++) dl.Add((i, AyarModeli.DuzeyAdlari[i])); Dugum Sat(string ad, Dugum s, bool c = true) { var d = Dugum.Satir(T(ad, 32).En(250 * u).Kucul(0), s.Esne()).Diz(Hiza.Orta).Boy(81 * u); return c ? Ayrac(d) : d; }
            g.Ekle(Pk(false).Ekle(Sat("Nerede", Secim(new[] { ("savas", "Savaş"), ("lobi", "Lobi") }, lobi ? "lobi" : "savas", v => { K_.Yaz("gtab", v); Yenile(); }, 52, 31, "gt:")), Sat("Kare Hızı", Secim(fl, fs, v => { M.FpsSec(lobi, v); Yenile(); }, 52, 31, "fps:")), Sat("Grafik", Secim(dl, Math.Max(1, du), v => { M.DuzeySec(lobi, v); Yenile(); }, 52, 30, "gl:")),
                Sol((en > 60 ? "90 FPS'te HD'ye, 120 FPS'te Dengeli'ye kadar grafik seçilir; daha yükseği için FPS'i düşür. " : "") + "Seçtiğin FPS ve grafik kendiliğinden değişmez; telefon çok zorlanırsa yalnız çözünürlük kısa süre azalır. Doku boyu bir sonraki maçta değişir.", 24)));
            double pr = M.ParlakOran(); void Pr(double v, bool b) => M.ParlakYaz(v, b); // parlaklık: − sürgü + ve değer; %100 oyunun kendi görünümü
            g.Ekle(Pk(false).Ekle(Dugum.Satir(T("Parlaklık", 32).En(250 * u).Kucul(0), Pm("−", () => { Pr(pr - .05, true); Yenile(); }, "parlak-"), Sr(pr, AyarModeli.ParlakAz, AyarModeli.ParlakCok, .05, Pr, "parlak").Esne(), Pm("+", () => { Pr(pr + .05, true); Yenile(); }, "parlak+"), T("%" + Math.Round(pr * 100), 40, "#ffdf9a").En(120 * u).YSag()).Diz(Hiza.Orta).Bosluk(18 * u).BoyAz(81 * u), Sol("Savaş ekranı karanlık geliyorsa yükselt. Lobi ve maç birlikte değişir; %100 oyunun kendi görünümüdür.", 24)));
            var st = Dugum.Satir().Bosluk(14 * u); string si = M.Secim("stil"); for (int i = 0; i < 5; i++) { string k = AyarModeli.Stiller[i]; bool on = k == si; st.Ekle(Dugum.Sutun(Dugum.Res("Arayuz/Kart/stil_" + k).Boy(104 * u).Kose(6 * u), T(AyarModeli.StilAdlari[i], 29, on ? "#151006" : Krem).YOrta()).Bosluk(4 * u).Esne().Ic(6 * u, 6 * u, 5 * u, 6 * u).Kose(8 * u).Zemin(on ? SariZemin : Cam).Kenar(on ? Math.Max(1.4f, 2.6f * u) : 1, on ? "#ffd277" : Ince).Golge(on ? "0 0 6px rgba(255,160,30,.55)" : "").Tikla(() => { K_.Yaz("stil", k); Yenile(); }).Ad("stil:" + k)); }
            g.Ekle(Pk(false).Ekle(st.Dis(18 * u, 0, 14 * u, 0), new Dugum().Boy(1).Zemin(Bolu), An("bellek", "Yüksek Bellek Tasarrufu", "Oyun maça girerken kapanıyorsa aç; dokular küçülür. Oyun yeniden açılınca uygulanır.").KenarA(0, "transparent")));
        }
        void SesCiz(Dugum g)
        {
            g.Ekle(Pk(false).Ic(2 * u, 40 * u, 12 * u, 40 * u).Ekle(Se("sesKal", "Ses Kalitesi", new[] { ("dusuk", "Düşük"), ("yuksek", "Yüksek"), ("asiri", "Aşırı Yüksek") }, "Düşük: aynı anda daha az ses çalar, telefonu en az yorar. Aşırı Yüksek: bütün sesler tam kalitede açılır, daha çok bellek ister."))); var z = Pk().Ic(8 * u, 50 * u, 12 * u, 40 * u);
            foreach (var x in SES)
            {
                var s = x; bool on = s.kutu.Length == 0 || M.Acik(s.kutu); double v = M.Sayi(s.k); void Yz(double d, bool b) { if (s.kutu.Length > 0 && !M.Acik(s.kutu) && d > 0) K_.Ham[s.kutu] = true; d = Math.Round(d, 2); if (b) K_.Yaz(s.k, d); else K_.Gecici(s.k, d); }
                z.Ekle(Dugum.Sutun(Dugum.Satir(T(s.ad, 31).Esne(), T("%" + Math.Round(v * 100), 30, "#ffdf9a"), s.kutu.Length > 0 ? Anahtar_(on, null, 34) : null).Diz(Hiza.Orta).Bosluk(16 * u).BoyAz(50 * u).Tikla(s.kutu.Length > 0 ? () => { K_.Yaz(s.kutu, !on); Yenile(); } : (Action)null).Ad("kt:" + s.k),
                    Dugum.Satir(Dugum.Sim("ay_ses", 36 * u, Krem), Sr(v, 0, 1, .01, Yz, "v:" + s.k).Esne()).Diz(Hiza.Orta).Bosluk(12 * u).Boy(46 * u).Saydam(on ? 1 : .35f)));
            }
            g.Ekle(z, Pk(false).Ekle(Sol("Hoparlör butonu yalnız oyuncu seslerini kapatır; oyun sesleri buradaki düzeyle sürer.")));
        }

        // ---------------------------------------------------------------- Hassasiyet
        static readonly (int s, int g, string ad)[] DUR = { (4, 2, "Demir nişangâh"), (5, 3, "Refleks nişangâh"), (6, 4, "Yan nişangâh"), (8, 6, "3x dürbün"), (9, 7, "4x dürbün"), (10, 8, "6x dürbün"), (11, 9, "8x dürbün") };
        void Hassas(Dugum g)
        {
            var h = M.Hassas(); Dugum Sat(string ad, bool ji, int i, int j) { double v = ji ? h.gx[i] : h.sx[i, j]; int en = ji ? 400 : 300; string k = (ji ? "g" : "h") + i + "." + j; return Dugum.Sutun(Dugum.Satir(T(ad, 28).Esne(), T(v + "%", 30, "#ffdf9a")).Diz(Hiza.Orta).Boy(42 * u), Dugum.Satir(Pm("−", () => { M.HassasYaz(ji, i, j, v - 1, true); Yenile(); }, k + "-"), Sr(v, 1, en, 1, (d, b) => M.HassasYaz(ji, i, j, d, b), k).Esne(), Pm("+", () => { M.HassasYaz(ji, i, j, v + 1, true); Yenile(); }, k + "+")).Diz(Hiza.Orta).Bosluk(12 * u)).Ic(5 * u, 0, 12 * u, 0); }
            Dugum Iki_(params Dugum[] c) => new Dugum().Izgara(2).Bosluk(64 * u, 0).Kucul(0).Ekle(c); Dugum P(params Dugum[] c) => Pk(false).Ic(0, 44 * u, 12 * u, 40 * u).Ekle(c);
            g.Ekle(P(Bas_("Kamera Hassasiyeti"), Iki_(Sat("3. Şahıs Kamera · genel", false, 0, 0), Sat("1. Şahıs Kamera · genel", false, 1, 0), Sat("3. Şahıs Omuz · ateş ederken", false, 2, 0), Sat("1. Şahıs Omuz · ateş ederken", false, 3, 0))));
            var dn = new List<Dugum> { Bas_("Nişangâh ve Dürbün Hassasiyeti") }; foreach (var d in DUR) dn.Add(Iki_(Sat(d.ad, false, d.s, 0), Sat(d.ad + " · ateş", false, d.s, 1)).KenarA(1, Bolu)); g.Ekle(P(dn.ToArray()));
            void Dk(double v, bool b) { v = Math.Round(v, 2); if (b) K_.Yaz("vertMul", v); else K_.Gecici("vertMul", v); } double dv = h.dikey; g.Ekle(P(Bas_("Diğer"), Dugum.Satir(T("Dikey hassasiyet çarpanı", 30).Kucul(0), Sr(dv, .5, 1.5, .05, Dk, "dikey").Esne(), T(dv.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), 32, "#ffdf9a")).Diz(Hiza.Orta).Bosluk(24 * u).Boy(70 * u), Sira().Ekle(Bt("VARSAYILANA DÖN", () => { M.Varsayilan(false); Yenile(); }, "sxdef").Esne(), M.YedekVar ? Bt("ÖNCEKİ HASSASİYETİME DÖN", () => { if (M.YedekYukle()) Y.Uyari("Önceki hassasiyetin geri geldi"); Yenile(); }, "hasgeri").Esne() : null)));
            string gm = M.Secim("gyroMode"); int jd = O.Uygulama.Jiroskop; g.Ekle(P(Bas_("Jiroskop"), Sol("Telefonu oynatarak nişan alma. Her zaman açık: ayakta, çömelikken ve yürürken telefonu sağa sola çevirince kamera ve karakter birlikte döner."), Secim(new[] { ("kapali", "Kapalı"), ("nisan", "Yalnız Nişan Alırken"), ("her", "Her Zaman Açık") }, gm, k => { K_.Yaz("gyroMode", k); if (k != "kapali" && O.Uygulama.Jiroskop == 0) Y.Uyari("Bu cihazda hareket sensörü yok"); Yenile(); }, 54, 31, "gm:"),
                Sol(gm == "kapali" ? "Jiroskop kapalı." : "Jiroskop hazır. Telefonu yukarı kaldırınca bakış yukarı, sağa çevirince sağa gider."), jd == 2 ? Sol("Sensör çalışıyor", 25, "#6fdc7a") : jd == 0 ? Sol("Bu cihazda hareket sensörü yok: jiroskop kullanılamaz.", 25, "#ffb347") : null));
            var gx = Iki_(Sat("3. Şahıs · dürbünsüz", true, 0, 0), Sat("1. Şahıs · dürbünsüz", true, 1, 0)); foreach (var d in DUR) gx.Ekle(Sat(d.ad, true, d.g, 0)); g.Ekle(P(Bas_("Jiroskop Hassasiyeti"), gx, Sira().Ekle(Bt("VARSAYILANA DÖN", () => { M.Varsayilan(true); Yenile(); }, "gxdef").Esne())));
            g.Ekle(P(Bas_("Kod ile Paylaş"), Sol("Kodda bütün hassasiyet ve jiroskop ayarların var. Arkadaşın yapıştırınca aynısını kullanır."), Dugum.Satir(Bt("KODUMU KOPYALA", () => { Y.Cihaz.PanoYaz(M.Kod()); Y.Uyari("Kod kopyalandı"); }, "kodkop", true), Al("kodgir", kod, "Kodu buraya yapıştır", s => kod = s, 1200, false), Bt("KODU YÜKLE", KodYukle, "kodyuk")).Diz(Hiza.Orta).Bosluk(12 * u).Dis(6 * u, 0).Kucul(0)));
        }
        Dugum Al(string k, string v, string yer, Action<string> f, int enCok = 72, bool gizli = true) => AlanKutu(new GirisAlani { deger = v, yer = yer, degisti = f, enCok = enCok, tur = gizli ? GirisTuru.Sifre : GirisTuru.Yazi }, k, null, 58, false, false, null, 27).Esne();
        void KodYukle()
        {
            string k = kod.Trim(); if (k.Length == 0) { Y.Uyari("Önce kodu yapıştır"); return; } if (SonCephe.Web.Hareket.AyarKodu.HassasOku(k) == null) { Y.Uyari(k.IndexOf("SCB1.", StringComparison.OrdinalIgnoreCase) >= 0 ? "Bu bir buton kodu: buton düzenleme panelinden yükle" : "Kod geçersiz ya da eksik kopyalanmış"); return; }
            Y.Onayla("Hassasiyetin bu kodla değişsin mi?", "Yükle", () => { M.KodYukle(k); kod = ""; Y.Uyari("Kod yüklendi. Eski ayarın yedekte"); Yenile(); return Task.CompletedTask; });
        }

        // ---------------------------------------------------------------- Hesap
        void Hesap(Dugum g)
        {
            Dugum P(params Dugum[] c) => Pk(false).Ic(0, 44 * u, 14 * u, 40 * u).Ekle(c); if (A == null || A.Hesap.Bilgi == null) { g.Ekle(P(Bas_("Hesap"), Sol("Hesap bilgisi sunucuya bağlıyken açılır."))); return; } var b = A.Hesap.Bilgi; Dugum Bi(string ad, string v) => Dugum.Sutun(T(ad, 24, Soluk, Tip.C6), T(v, 36, "#fff"));
            g.Ekle(P(Bas_("Hesap"), Dugum.Satir(Bi("Kullanıcı adı", b.Ad), Dugum.Satir(Bi("Oyuncu ID", b.Gid), Dugum.Sim("ay_kopya", 32 * u, Krem)).Diz(Hiza.Son).Bosluk(14 * u).Tikla(() => { Y.Cihaz.PanoYaz(b.Gid); Y.Uyari("ID kopyalandı"); }).Ad("idkop"), new Dugum().Esne(), Bt("ÇIKIŞ YAP", () => Y.Onayla("Hesabınızdan çıkış yapmak istediğinize emin misiniz?", "Çıkış Yap", Cikis), "hsCikis").Zemin("rgba(70,14,10,.55)").Kenar(1.3f, "#e5482c")).Diz(Hiza.Orta).Bosluk(70 * u).Dis(12 * u, 0).Kucul(0), Sol("Rütben, UC bakiyen, istatistiklerin, envanterin, arkadaşların ve ayarların sunucuda saklanır. Uygulamayı silsen ya da telefon değiştirsen de kullanıcı adın veya ID'nle giriş yapınca geri gelir.")));
            Dugum Ac(string ad, bool on, Action f, string k) => Dugum.Satir(T(ad, 31).Esne(), Dugum.Sim("ok_ince", 30 * u, Krem).Don(on ? -90 : 90)).Diz(Hiza.Orta).Boy(66 * u).Kucul(0).Tikla(f).Ad(k);
            g.Ekle(P(Ac("Şifreyi değiştir", sAc, () => { sAc = !sAc; Yenile(); }, "sAc"), sAc ? Dugum.Satir(Al("hsEski", eski, "Şu anki şifre", s => eski = s), Al("hsYeni", yeni, "Yeni şifre (en az 6)", s => yeni = s), Bt("DEĞİŞTİR", Sifre, "hsSifre", true)).Diz(Hiza.Orta).Bosluk(12 * u).Kucul(0) : null, sAc ? Sol(sMsg.Length > 0 ? sMsg : "Değiştirince diğer cihazlardaki oturumların kapanır.") : null).Ic(0, 44 * u, sAc ? 8 * u : 0, 40 * u));
            g.Ekle(P(Ac("Kurtarma kodu" + (b.KurtarmaVar ? " · oluşturuldu" : ""), kAc, () => { kAc = !kAc; Yenile(); }, "kAc"), kAc ? Sol("Şifreni unutursan hesabına yalnız bu kodla girebilirsin. Kod bir kez gösterilir; yenisini oluşturunca eskisi geçersiz olur.") : null, kAc ? Dugum.Satir(Al("hsKs", kSifre, "Şifren", s => kSifre = s), Bt("KOD OLUŞTUR", KodOl, "hsKod", true)).Diz(Hiza.Orta).Bosluk(12 * u).Kucul(0) : null,
                kAc && kKod.Length > 0 ? Dugum.Satir(Dugum.Yaz(38 * u, Tip.C7, Sari, Dugum.P("Kodun: ", Soluk, 27 * u, Tip.C6), Dugum.P(kKod)).Lh(1.3f).Ara(1).Tek(), Bt("KOPYALA", () => { Y.Cihaz.PanoYaz(kKod); Y.Uyari("Kod kopyalandı"); }, "kodkopya")).Diz(Hiza.Orta).Bosluk(24 * u).Dis(8 * u, 0, 0, 0).Kucul(0) : null, kAc && kMsg.Length > 0 ? Sol(kMsg) : null).Ic(0, 44 * u, kAc ? 8 * u : 0, 40 * u));
            g.Ekle(P(Dugum.Satir(T("Oyun dili", 31).Kucul(0), T("Oyun şu an yalnız Türkçe.", 25, Soluk, Tip.C6).Esne(), Bt("Türkçe", null, "dil", true)).Diz(Hiza.Orta).Bosluk(24 * u).Boy(80 * u)).Ic(0, 44 * u, 0, 40 * u));
        }
        async Task Cikis() { try { await A.Hesap.Cikis(); } catch (AgHata h) when (h.Kod != "oturum") { throw new AgHata(h.Kod, "Sunucuya ulaşılamadı. Oturumunu güvenle kapatmak için internet bağlantısı gerekiyor.", h.Durum); } }
        async void Sifre()
        {
            if (eski.Length == 0) sMsg = "Şu anki şifreni yaz"; else if (yeni.Length < 6) sMsg = "Yeni şifre en az 6 karakter olmalı";
            else { sMsg = "Değiştiriliyor…"; Yenile(); try { await A.Hesap.SifreDegistir(eski, yeni); sMsg = "Şifren değişti. Diğer cihazlardaki oturumlar kapandı."; eski = yeni = ""; } catch (AgHata h) { sMsg = Ekran.Hata(h); } } Yenile();
        }
        async void KodOl() { kKod = ""; if (kSifre.Length == 0) kMsg = "Şifreni yaz"; else { kMsg = "Oluşturuluyor…"; Yenile(); try { kKod = await A.Hesap.KurtarmaKodu(kSifre); kSifre = ""; kMsg = "Ekran görüntüsü al ya da bir yere yaz."; } catch (AgHata h) { kMsg = Ekran.Hata(h); } } Yenile(); }
    }
}
