using System;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Ayarlar (web/game.js settingsHtml, genel118.js, kod118.js): Genel, Grafikler ve Ses, Kontroller, Hassasiyet, Hesap; yetkili hesapta Yönetim. Kontroller doğrudan düğme düzenleyicisini açar.</summary>
    public sealed class AyarlarEkrani : Sayfa
    {
        /// <summary>Maçta açıldıysa "MAÇTAN ÇIK" düğmesinin işi.</summary>
        public Action macBirak; string sekme { get => O.ayarSekme; set => O.ayarSekme = value; } string alt { get => O.ayarAlt; set => O.ayarAlt = value; } string acik = "", kod = "", eski = "", yeni = "", kSifre = "", sMsg = "", kMsg = "", kKod = ""; bool sAc, kAc; YonetimBolumu yon; AyarKaydi K_ => O.Ayar; AyarModeli M => O.Ayarlar;
        public override Konu Konular => Konu.Yok; bool Yonetir => A != null && A.Hesap.Bilgi != null && (A.Hesap.Bilgi.Yonetici || A.Hesap.Bilgi.Yetkili);
        public void YonetimYeni() { if (yon != null && sekme == "yonetim") yon.Yeni(); }
        public void YetkiDegisti() { if (!Yonetir && sekme == "yonetim") sekme = "genel"; yon = null; Yenile(); }
        public void Sekme(string k) { sekme = k; Yenile(); }

        public override Dugum Ciz()
        {
            if (sekme == "yonetim" && !Yonetir) sekme = "genel"; var nav = Dugum.Sutun().Bosluk(3).En(132).Kucul(0).Kaydir("ayN");
            foreach (var (k, ad) in new[] { ("genel", "Genel"), ("grafik", "Grafikler"), ("kontrol", "Kontroller"), ("hassasiyet", "Hassasiyet"), ("hesap", "Hesap"), ("yonetim", "Yönetim") })
            {
                if (k == "yonetim" && !Yonetir) continue; string s = k; bool on = sekme == k;
                nav.Ekle(Dugum.Yaz(ad, 13, Tip.O7, on ? "#fff" : "#c3c8ce").Tek().Lh(31 / 13f).Ic(0, 12).Kucul(0).KenarS(3, on ? "#ffd777" : "transparent").Zemin(on ? "linear-gradient(90deg,rgba(232,178,58,.28),rgba(255,255,255,.04))" : "rgba(255,255,255,.05)").Tikla(() => { if (s == "kontrol") { var f = O.Uygulama.DugmeDuzenle; if (f == null) Y.Uyari("Düğme düzenleyicisi açılamadı"); else f(); return; } sekme = s; acik = ""; Yenile(); }).Ad("ay:" + k));
            }
            var g = Dugum.Sutun().Esne().EnAz(0).BoyAz(0).Kaydir("ay" + sekme + alt).Ic(0, 10, 16, 2);
            switch (sekme) { case "genel": Genel(g); break; case "grafik": Grafik(g); break; case "hassasiyet": Hassas(g); break; case "hesap": Hesap(g); break; case "yonetim": if (yon == null) yon = new YonetimBolumu(this); g.Ic(0, 10, 16, 2); yon.Ciz(g); break; }
            return Kabuk(Baslik("AYARLAR"), macBirak != null ? Dg("MAÇTAN ÇIK", () => { Kapat(); macBirak(); }, "macbirak") : null, Dugum.Satir(nav, g).Diz(Hiza.Esnet).Bosluk(12).Esne().BoyAz(0).Ic(8, 0, 0, 0), "linear-gradient(#171a1e,#0f1114)");
        }

        // ---------------------------------------------------------------- parçalar
        static Dugum Dg(string s, Action a, string ad, bool on = false, float boy = 30) => Dugum.Yaz(s, 12, Tip.O7, on ? "#1b1305" : "#eef0f2").Tek().YOrta().Ara(.3f).Lh(1).Ic((boy - 14) / 2, 12).BoyAz(boy).Kose(3).Zemin(on ? Tema.AltinZemin : Tema.DugmeZemin).Kenar(1, on ? "#ffe39b" : Tema.Cizgi).Tikla(a).Ad(ad);
        static Dugum Bas_(string s) => Dugum.Yaz(s, 13, Tip.O7, "#ffd777").Ara(.5f).Lh(1.5f).Ic(4, 8).Dis(8, 0, 5, 0).Kucul(0).KenarS(3, "#e8b23a").Zemin("linear-gradient(90deg,rgba(232,178,58,.22),transparent)");
        static Dugum Sol(string s, float boy = 12, string renk = "#a7aeb6") => Dugum.Yaz(s, boy, Tip.B5, renk).Lh(1.4f).Dis(5, 0).Kucul(0);
        static Dugum Kutu() => new Dugum().Izgara(2).Bosluk(26, 0).Ic(7, 14).Dis(0, 0, 6, 0).Kose(3).Kucul(0).Zemin("rgba(255,255,255,.05)");
        Dugum Ad_(string ad, string not) => Dugum.Satir(Dugum.Yaz(ad, 13.5f, Tip.B5, "#e3e6ea").Lh(1.2f), not == null ? null : Dugum.Satir(Dugum.Yaz("?", 11, Tip.B7, "#e3e6ea").Lh(1)).Ortala().Kare(17).Kucul(0).Kose(8.5f).Kenar(1.5f, "#c3c8ce").Tikla(() => { acik = acik == ad ? "" : ad; Yenile(); }).Ad("?" + ad)).Diz(Hiza.Orta).Bosluk(7);
        Dugum Not_(string ad, string not) => not != null && acik == ad ? Dugum.Yaz(not, 11.5f, Tip.B5, "#aeb5bd").Lh(1.35f).Ic(3, 0, 2, 0) : null;
        static Dugum Anahtar(bool on)
        {
            var t = new Dugum().Mutlak(-1, float.NaN, float.NaN, on ? 31 : 0).En(31).Boy(22).Zemin("linear-gradient(#f4f7f8,#b9c3c7)").Golge("0 1px 3px rgba(0,0,0,.55)"); for (int i = 0; i < 3; i++) t.Ekle(new Dugum().Mutlak(6.5f, float.NaN, float.NaN, 10 + i * 5).En(1).Boy(9).Zemin("#7c878c"));
            return new Dugum().En(62).Boy(20).Kucul(0).Zemin(on ? "linear-gradient(90deg,#e8b23a,#c98a1c)" : "#3a4047").Ekle(t);
        }
        Dugum An(string k, string ad, string not = null) { bool on = M.Acik(k); return Dugum.Sutun(Dugum.Satir(Ad_(ad, not).Esne().EnAz(0), Anahtar(on)).Diz(Hiza.Orta).Bosluk(8).BoyAz(30).Tikla(() => { K_.Yaz(k, !on); Yenile(); }).Ad("b:" + k), Not_(ad, not)).Ic(3, 0); }
        Dugum Se(string k, string ad, (string v, string ad)[] L, string not, bool genis = false)
        {
            string si = M.Secim(k); var s = Dugum.Satir().Zemin("rgba(0,0,0,.35)").Kendi(Hiza.Bas); foreach (var (v, a) in L) { bool on = v == si; string d = v; s.Ekle(Dugum.Yaz(a, 13, on ? Tip.B7 : Tip.B5, on ? "#1b1305" : "#c3c8ce").Tek().YOrta().EnAz(74).Lh(27 / 13f).Ic(0, 9).Zemin(on ? "linear-gradient(#f0c04c,#d99c26)" : null).Tikla(() => { K_.Yaz(k, d); Yenile(); }).Ad("s:" + k + ":" + v)); }
            return genis ? Dugum.Sutun(Dugum.Satir(Ad_(ad, not), s.Kendi(Hiza.Orta)).Diz(Hiza.Orta).Bosluk(12), Not_(ad, not)).Ic(3, 0).Kapla(2) : Dugum.Sutun(Ad_(ad, not), s, Not_(ad, not)).Bosluk(4).Ic(3, 0);
        }
        /// <summary>Çekerken değer hemen geçerli olur, bırakınca saklanır.</summary>
        Dugum Sr(double v, double a, double b, double adim, Action<double, bool> f, string ad) { double Y_(float t) => Math.Round((a + (b - a) * t) / adim) * adim; return Kit.Surgu((float)((v - a) / (b - a)), t => { f(Y_(t), false); Yenile(); }, t => { f(Y_(t), true); Yenile(); }).Ad(ad); }

        // ---------------------------------------------------------------- Genel
        static readonly (string, string)[] DB = { ("dokun", "Dokun"), ("birak", "Bırak") }, UC = { ("dokun", "Dokun"), ("tut", "Basılı Tut"), ("karma", "Karma") }, NI = { ("nokta", "Kırmızı Nokta"), ("ucgen", "Yeşil Üçgen"), ("beyaz", "Beyaz Nokta"), ("siyah", "Siyah Nokta") };
        void Genel(Dugum g)
        {
            g.Ekle(Kutu().Ekle(An("aimAssist", "Nişan Yardımı", "Nişangâh düşmanın üstündeyken bakış yavaşlar. Mermiyi yönlendirmez."), An("duvarE", "Duvar Engellemesi", "Silahının önü duvarla kapalıysa nişangâhta kırmızı çarpı çıkar."),
                Se("kurAtes", "Kurmalı Tüfek Atış Modu", DB, "Kar98k, M24, AWM. Dokun: basınca ateş eder. Bırak: basılıyken nişan alırsın, parmağını kaldırınca ateş eder."), Se("pomAtes", "Pompalı Atış Modu", DB, "Dokun: basınca ateş eder. Bırak: parmağını kaldırınca ateş eder."),
                Se("nisIsr", "Nişan İşareti", NI, "Silahta dürbün yokken nişan alınca ekranın ortasında görünen işaret. 3x, 4x, 6x ve 8x dürbünlerin çizgisi değişmez.", true)));
            g.Ekle(Kutu().Ekle(An("leanAds", "Eğil & Dürbün Aç", "Sağa ya da sola eğilince dürbün de açılır."), An("dikiz", "Dikiz & Ateş", "Kapatırsan sağa ve sola eğilme düğmeleri kalkar."),
                Se("egMod", "Eğilme Modu", UC, "Dokun: dokununca eğilir, yeniden dokununca doğrulur. Basılı Tut: basılıyken eğilir. Karma: kısa dokunursan kalır, basılı tutarsan bırakınca doğrulur."), An("egKam", "Eğilirken Kamera Dönüşü", "Eğilme düğmesine basan parmağını sürükleyerek kamerayı da çevirirsin."),
                Se("aimMode", "Dürbün Modu", UC, "Dokun: dokununca açılır, yeniden dokununca kapanır. Basılı Tut: basılıyken açıktır. Karma: kısa dokunursan açık kalır, basılı tutarsan bırakınca kapanır."), An("nisKam", "Nişan Alırken Kamera Dönüşü", "Nişan düğmesine basan parmağını sürükleyerek kamerayı da çevirirsin.")));
            double u = M.Sayi("tppUz"); void Uz(double v, bool b) { v = Math.Round(Math.Max(.7, Math.Min(1.6, v)), 2); if (b) K_.Yaz("tppUz", v); else K_.Gecici("tppUz", v); } const string un = "Sola çekince karakterin yakınlaşır, sağa çekince uzaklaşır. Duvara yaslanınca kamera yine öne gelir.", ua = "3. Şahıs Kamera Uzaklığı";
            g.Ekle(Kutu().Ekle(Dugum.Sutun(Dugum.Satir(Ad_(ua, un), Pm("−", () => { Uz(u - .05, true); Yenile(); }, "uz-", 34), Sr(u, .7, 1.6, .05, Uz, "uz").Esne(), Pm("+", () => { Uz(u + .05, true); Yenile(); }, "uz+", 34), Dugum.Yaz(Math.Round(u * 100) + "%", 14, Tip.O7, "#ffd777").Lh(1).Tek().En(46).YSag()).Diz(Hiza.Orta).Bosluk(8), Not_(ua, un)).Ic(3, 0).Kapla(2),
                An("gozB", "Göz Butonu", "Gözü basılı tutup sürükle: yönün ve ateşin değişmeden etrafına bakarsın."), An("tirman", "Tırmanma", "Zıpla düğmesi önündeki pencereden geçirir, duvardan atlatır, sandığın üstüne çıkarır. Kapalıyken yalnız zıplar."), An("otoKapi", "Otomatik Kapı", "Koşarak yaklaştığın kapalı kapı kendiliğinden açılır."), An("autoPick", "Otomatik Eşya Toplama"),
                An("autoHelmet", "İyi Kaskı Otomatik Tak"), An("hideHelmet", "Kaskı Gizle", "Kask kafada görünmez, koruması sürer."), An("rotMap", "Mini Harita Dönsün", "Mini harita baktığın yöne göre döner."), An("vibrate", "Titreşim", "Hasar alınca telefon titrer.")));
            if (O.Uygulama.Bilgisayar) g.Ekle(Dugum.Satir(Dg("OYUNDAN ÇIK", () => Y.Onayla(macBirak != null ? "Maç sürüyor. Oyundan çıkmak istediğine emin misin?" : "Oyundan çıkmak istediğine emin misin?", "Çık", () => { O.Uygulama.OyundanCik(); return Task.CompletedTask; }), "oyundancik")));
        }
        static Dugum Pm(string s, Action a, string ad, float en = 32) => Dugum.Yaz(s, 18, Tip.O7, "#eef0f2").Tek().YOrta().Lh(28 / 18f).En(en).Boy(30).Kucul(0).Kose(6).Zemin(Tema.DugmeZemin).Kenar(1, Tema.Cizgi).Tikla(a).Ad(ad);

        // ---------------------------------------------------------------- Grafikler | Ses
        static readonly (string k, string ad, string kutu, bool y)[] SES = { ("vol", "Ana Ses", "aVol", false), ("efVol", "Efektler", "aEf", false), ("sfxVol", "Silah", "aSilah", true), ("aracVol", "Araç", "aArac", true), ("adimVol", "Ayak ve Hareket", "aAdim", true), ("uiVol", "Arayüz", "aUi", false), ("muzikVol", "Fon Müziği", "aMz", false), ("sesDuzey", "Sesli Konuşma", "aKs", false), ("mikDuzey", "Mikrofon", "", true) };
        static Dugum Sira() => Dugum.Satir().Bosluk(6).Dis(0, 0, 10, 0).Kucul(0);
        void Grafik(Dugum g)
        {
            var ust = Dugum.Satir().Dis(0, 0, 8, 0).Kucul(0).KenarA(2, "rgba(255,255,255,.14)"); foreach (var (k, ad) in new[] { ("grafik", "Grafikler"), ("ses", "Ses") }) { bool on = alt == k; string s = k; ust.Ekle(Dugum.Yaz(ad, 14, Tip.B7, on ? "#1b1305" : "#c3c8ce").Tek().YOrta().Lh(32 / 14f).EnAz(104).Ic(0, 16).Zemin(on ? "linear-gradient(#f0c04c,#d99c26)" : "rgba(255,255,255,.06)").Tikla(() => { alt = s; acik = ""; Yenile(); }).Ad("alt:" + k)); }
            g.Ekle(ust); if (alt == "ses") { SesCiz(g); return; } bool lobi = M.Secim("gtab") == "lobi";
            g.Ekle(Sira().Ekle(Dg("Savaş", () => { K_.Yaz("gtab", "savas"); Yenile(); }, "gt:savas", !lobi).Esne(), Dg("Lobi", () => { K_.Yaz("gtab", "lobi"); Yenile(); }, "gt:lobi", lobi).Esne())); int fs = M.Fps(lobi), du = M.Duzey(lobi), en = O.Uygulama.EnFps;
            var f = Sira(); foreach (int v in M.FpsListesi()) { int n = v; f.Ekle(Dg(v + " FPS", () => { M.FpsSec(lobi, n); Yenile(); }, "fps:" + v, fs == v).Esne()); } g.Ekle(f); var d = Sira().Dis(0, 0, 3, 0); for (int i = 1; i <= AyarModeli.Sinir(fs); i++) { int n = i; d.Ekle(Dg(AyarModeli.DuzeyAdlari[i], () => { M.DuzeySec(lobi, n); Yenile(); }, "gl:" + i, Math.Max(1, du) == i).Esne()); } g.Ekle(d);
            g.Ekle(Dugum.Yaz((en > 60 ? "90 FPS'te HD'ye, 120 FPS'te Dengeli'ye kadar grafik seçilir; daha yükseği için FPS'i düşür. " : "") + "Seçtiğin FPS ve grafik kendiliğinden değişmez; telefon çok zorlanırsa yalnız çözünürlük kısa süre azalır. Doku boyu bir sonraki maçta değişir.", 11, Tip.B5, "rgba(238,240,242,.7)").Lh(1.35f).Kucul(0));
            var st = Dugum.Satir().Bosluk(8).Dis(10, 0, 5, 0).Kaydir("ayStil", 2).Kucul(0); string si = M.Secim("stil"); for (int i = 0; i < 5; i++) { string k = AyarModeli.Stiller[i]; bool on = k == si; st.Ekle(Dugum.Sutun(Dugum.Res("Arayuz/Kart/stil_" + k).En(70).Boy(39).Kose(5).Kendi(Hiza.Orta), Dugum.Yaz(AyarModeli.StilAdlari[i], 13, Tip.O7).Lh(1.35f).Tek().YOrta()).En(96).Ic(3).Kucul(0).Kose(3).Zemin(Tema.DugmeZemin).Kenar(on ? 2 : 1, on ? "#ffd777" : Tema.Cizgi).Tikla(() => { K_.Yaz("stil", k); Yenile(); }).Ad("stil:" + k)); }
            g.Ekle(st, Kutu().Ekle(An("bellek", "Yüksek Bellek Tasarrufu", "Oyun maça girerken kapanıyorsa aç; dokular küçülür. Oyun yeniden açılınca uygulanır.")));
        }
        void SesCiz(Dugum g)
        {
            g.Ekle(Kutu().Ekle(Se("sesKal", "Ses Kalitesi", new[] { ("dusuk", "Düşük"), ("yuksek", "Yüksek"), ("asiri", "Aşırı Yüksek") }, "Düşük: aynı anda daha az ses çalar, telefonu en az yorar. Aşırı Yüksek: bütün sesler tam kalitede açılır, daha çok bellek ister.", true)), Dugum.Yaz("Ses Kontrolleri", 14, Tip.B7, "#e3e6ea").Lh(1.3f).Dis(8, 2, 6, 2).Kucul(0)); var z = Kutu().Bosluk(26, 4);
            foreach (var x in SES)
            {
                var s = x; bool on = s.kutu.Length == 0 || M.Acik(s.kutu); double v = M.Sayi(s.k); void Yz(double d, bool b) { if (s.kutu.Length > 0 && !M.Acik(s.kutu) && d > 0) K_.Ham[s.kutu] = true; d = Math.Round(d, 2); if (b) K_.Yaz(s.k, d); else K_.Gecici(s.k, d); }
                z.Ekle(Dugum.Sutun(Dugum.Satir(s.kutu.Length > 0 ? new Dugum().Kare(19).Kucul(0).Kose(2).Kenar(1.5f, "#c3c8ce").Ekle(on ? new Dugum().Mutlak(2, 2, 2, 2).Zemin("linear-gradient(#f0c04c,#d99c26)") : null) : null, Dugum.Yaz(s.ad, 13.5f, Tip.B5, "#e3e6ea").Lh(1.2f).Tek(), s.y ? Dugum.Yaz("%" + (v * 100).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), 13.5f, Tip.B7, "#ffd777").Lh(1.2f).Tek() : null).Diz(Hiza.Orta).Bosluk(9).BoyAz(26).Tikla(s.kutu.Length > 0 ? () => { K_.Yaz(s.kutu, !on); Yenile(); } : (Action)null).Ad("kt:" + s.k),
                    Dugum.Satir(Dugum.Sim("ay_ses", 18, "#c3c8ce"), Sr(v, 0, 1, .01, Yz, "v:" + s.k).Esne()).Diz(Hiza.Orta).Bosluk(8).Saydam(on ? 1 : .35f)));
            }
            g.Ekle(z, Sol("Hoparlör butonu yalnız oyuncu seslerini kapatır; oyun sesleri buradaki düzeyle sürer."));
        }

        // ---------------------------------------------------------------- Hassasiyet
        static readonly (int s, int g, string ad)[] DUR = { (4, 2, "Demir nişangâh"), (5, 3, "Refleks nişangâh"), (6, 4, "Yan nişangâh"), (8, 6, "3x dürbün"), (9, 7, "4x dürbün"), (10, 8, "6x dürbün"), (11, 9, "8x dürbün") };
        void Hassas(Dugum g)
        {
            var h = M.Hassas(); Dugum Sat(string ad, bool ji, int i, int j) { double v = ji ? h.gx[i] : h.sx[i, j]; int en = ji ? 400 : 300; string k = (ji ? "g" : "h") + i + "." + j; return Dugum.Sutun(Dugum.Satir(Dugum.Yaz(ad, 12, Tip.B5, "rgba(238,240,242,.9)").Lh(1.35f).Tek(), Dugum.Yaz(v + "%", 13, Tip.O7, "#ffd777").Lh(1.35f).Tek()).Dagit(Dagit.Arasi), Dugum.Satir(Pm("−", () => { M.HassasYaz(ji, i, j, v - 1, true); Yenile(); }, k + "-"), Sr(v, 1, en, 1, (d, b) => M.HassasYaz(ji, i, j, d, b), k).Esne(), Pm("+", () => { M.HassasYaz(ji, i, j, v + 1, true); Yenile(); }, k + "+")).Diz(Hiza.Orta).Bosluk(6)); }
            Dugum Iki_(params Dugum[] c) => new Dugum().Izgara(2).Bosluk(22, 4).Kucul(0).Ekle(c); g.Ekle(Bas_("KAMERA HASSASİYETİ"), Iki_(Sat("TPP Kamera · GENEL", false, 0, 0), Sat("FPP Kamera · GENEL", false, 1, 0), Sat("TPP Omuz Kamerası · ateş ederken", false, 2, 0), Sat("FPP Omuz Kamerası · ateş ederken", false, 3, 0)));
            g.Ekle(Dugum.Satir(Bas_("NİŞANGÂH VE DÜRBÜN HASSASİYETİ").Dis(0).Zemin(null).Esne(), Bas_("DÜRBÜN MODU").Dis(0).Zemin(null).KenarS(0, "transparent").Esne(.5f), Bas_("ATEŞ").Dis(0).Zemin(null).KenarS(0, "transparent").Esne(.5f)).Dis(8, 0, 5, 0).Kucul(0).Zemin("linear-gradient(90deg,rgba(232,178,58,.22),transparent)")); foreach (var d in DUR) g.Ekle(Dugum.Yaz(d.ad, 14, Tip.O7, "rgba(238,240,242,.9)").Lh(1.4f).Dis(10, 0, 2, 0).Kucul(0), Iki_(Sat("Dürbün modu", false, d.s, 0), Sat("ATEŞ", false, d.s, 1)));
            void Dk(double v, bool b) { v = Math.Round(v, 2); if (b) K_.Yaz("vertMul", v); else K_.Gecici("vertMul", v); } double dv = h.dikey; g.Ekle(Bas_("DİĞER"), Sol("Dikey hassasiyet çarpanı: " + dv.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), 12, "#e3e6ea"), Sr(dv, .5, 1.5, .05, Dk, "dikey").Kucul(0), Sira().Dis(5, 0).Ekle(Dg("VARSAYILANA DÖN", () => { M.Varsayilan(false); Yenile(); }, "sxdef").Esne(), M.YedekVar ? Dg("ÖNCEKİ HASSASİYETİME DÖN", () => { if (M.YedekYukle()) Y.Uyari("Önceki hassasiyetin geri geldi"); Yenile(); }, "hasgeri").Esne() : null));
            string gm = M.Secim("gyroMode"); Dugum Gm(string k, string ad) => Dg(ad, () => { K_.Yaz("gyroMode", k); if (k != "kapali" && O.Uygulama.Jiroskop == 0) Y.Uyari("Bu cihazda hareket sensörü yok"); Yenile(); }, "gm:" + k, gm == k).Esne(); g.Ekle(Bas_("JİROSKOP"), Sol("Telefonu oynatarak nişan alma", 12, "#e3e6ea"), Sira().Dis(0).Ekle(Gm("kapali", "KAPALI"), Gm("nisan", "YALNIZ NİŞAN ALIRKEN"), Gm("her", "HER ZAMAN AÇIK")), Sol("Her zaman açık: ayakta, çömelikken ve yürürken telefonu sağa sola çevirince kamera ve karakter birlikte döner.", 14, "rgba(238,240,242,.8)"), Bas_("JİROSKOP HASSASİYETİ"));
            var gx = Iki_(Sat("TPP · dürbünsüz", true, 0, 0), Sat("FPP · dürbünsüz", true, 1, 0)); foreach (var d in DUR) gx.Ekle(Sat(d.ad, true, d.g, 0)); int jd = O.Uygulama.Jiroskop; g.Ekle(gx, Sira().Dis(5, 0).Ekle(Dg("VARSAYILANA DÖN", () => { M.Varsayilan(true); Yenile(); }, "gxdef").Esne()),
                Sol(gm == "kapali" ? "Jiroskop kapalı." : "Jiroskop hazır. Telefonu yukarı kaldırınca bakış yukarı, sağa çevirince sağa gider.", 14, "rgba(238,240,242,.8)"), jd == 2 ? Sol("Sensör çalışıyor", 14, "#6fdc7a") : jd == 0 ? Sol("Bu cihazda hareket sensörü yok: jiroskop kullanılamaz.", 14, "#ffb347") : null);
            g.Ekle(Bas_("KOD İLE PAYLAŞ"), Sol("Kodda bütün hassasiyet ve jiroskop ayarların var. Arkadaşın yapıştırınca aynısını kullanır."), Sira().Dis(5, 0).Ekle(Dg("KODUMU KOPYALA", () => { Y.Cihaz.PanoYaz(M.Kod()); Y.Uyari("Kod kopyalandı"); }, "kodkop", true).Esne()), Dugum.Satir(Kit.Alan("kodgir", kod, "Kodu buraya yapıştır", s => kod = s, 1200).Boy(36).Kose(3).Esne(), Dg("KODU YÜKLE", KodYukle, "kodyuk", false, 36).Kucul(0)).Bosluk(6).Kucul(0));
        }
        void KodYukle()
        {
            string k = kod.Trim(); if (k.Length == 0) { Y.Uyari("Önce kodu yapıştır"); return; } if (SonCephe.Web.Hareket.AyarKodu.HassasOku(k) == null) { Y.Uyari(k.IndexOf("SCB1.", StringComparison.OrdinalIgnoreCase) >= 0 ? "Bu bir buton kodu: buton düzenleme panelinden yükle" : "Kod geçersiz ya da eksik kopyalanmış"); return; }
            Y.Onayla("Hassasiyetin bu kodla değişsin mi?", "Yükle", () => { M.KodYukle(k); kod = ""; Y.Uyari("Kod yüklendi. Eski ayarın yedekte"); Yenile(); return Task.CompletedTask; });
        }

        // ---------------------------------------------------------------- Hesap
        void Hesap(Dugum g)
        {
            g.Ekle(Bas_("HESAP")); if (A == null || A.Hesap.Bilgi == null) { g.Ekle(Sol("Hesap bilgisi sunucuya bağlıyken açılır.")); return; } var b = A.Hesap.Bilgi; Dugum Bi(string ad, string v) => Dugum.Sutun(Dugum.Yaz(ad, 11, Tip.B5, "#a7aeb6").Lh(1.3f), Dugum.Yaz(v, 15, Tip.B7, "#eef0f2").Lh(1.2f).Tek());
            g.Ekle(Dugum.Satir(Bi("Kullanıcı adı", b.Ad), Dugum.Satir(Bi("Oyuncu ID", b.Gid), Dugum.Sim("ay_kopya", 15, "#c3c8ce").Dis(0, 0, 2, 0).Ic(4).Tikla(() => { Y.Cihaz.PanoYaz(b.Gid); Y.Uyari("ID kopyalandı"); }).Ad("idkop")).Diz(Hiza.Son).Bosluk(6)).Bosluk(26).Dis(6, 0).Kucul(0), Sol("Rütben, UC bakiyen, istatistiklerin, envanterin, arkadaşların ve ayarların sunucuda saklanır. Uygulamayı silsen ya da telefon değiştirsen de kullanıcı adın veya ID'nle giriş yapınca geri gelir."));
            Dugum Ac(string ad, bool on, Action f, string k) => Dugum.Satir(Dugum.Sim("pf_ileri", 9, "#e3e6ea").Don(on ? 90 : 0), Dugum.Yaz(ad, 13, Tip.B5, "#e3e6ea").Lh(1.4f).Tek()).Diz(Hiza.Orta).Bosluk(6).Ic(6, 0).Kucul(0).KenarU(1, "rgba(255,255,255,.1)").Tikla(f).Ad(k); Dugum Al(string k, string v, string yer, Action<string> f) { var d = Kit.Alan(k, v, yer, f, 72, GirisTuru.Sifre).Boy(32).Kose(3).Esne(); d.giris.boy = 13; return d; }
            g.Ekle(Ac("Şifreyi değiştir", sAc, () => { sAc = !sAc; Yenile(); }, "sAc")); if (sAc) g.Ekle(Dugum.Satir(Al("hsEski", eski, "Şu anki şifre", s => eski = s), Al("hsYeni", yeni, "Yeni şifre (en az 6)", s => yeni = s), Dg("DEĞİŞTİR", Sifre, "hsSifre", false, 32).Kucul(0)).Bosluk(6).Dis(6, 0).Kucul(0), Sol(sMsg.Length > 0 ? sMsg : "Değiştirince diğer cihazlardaki oturumların kapanır."));
            g.Ekle(Ac("Kurtarma kodu" + (b.KurtarmaVar ? " · oluşturuldu" : ""), kAc, () => { kAc = !kAc; Yenile(); }, "kAc")); if (kAc) g.Ekle(Sol("Şifreni unutursan hesabına yalnız bu kodla girebilirsin. Kod bir kez gösterilir; yenisini oluşturunca eskisi geçersiz olur."), Dugum.Satir(Al("hsKs", kSifre, "Şifren", s => kSifre = s), Dg("KOD OLUŞTUR", KodOl, "hsKod", false, 32).Kucul(0)).Bosluk(6).Dis(6, 0).Kucul(0), kKod.Length > 0 ? Dugum.Satir(Dugum.Yaz(17, Tip.B7, "#e8b23a", Dugum.P("Kodun: ", "#a7aeb6", 12, Tip.B5), Dugum.P(kKod)).Lh(1.3f).Ara(1).Tek(), Dg("KOPYALA", () => { Y.Cihaz.PanoYaz(kKod); Y.Uyari("Kod kopyalandı"); }, "kodkopya")).Diz(Hiza.Orta).Bosluk(10).Kucul(0) : null, kMsg.Length > 0 ? Sol(kMsg) : null);
            g.Ekle(Dugum.Satir(Dg("ÇIKIŞ YAP", () => Y.Onayla("Hesabınızdan çıkış yapmak istediğinize emin misiniz?", "Çıkış Yap", Cikis), "hsCikis")).Dis(9, 0, 5, 0).Kucul(0), Bas_("Oyun dili"), Dg("Türkçe", null, "dil", true), Sol("Oyun şu an yalnız Türkçe. Başka dil eklenmedi."));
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
