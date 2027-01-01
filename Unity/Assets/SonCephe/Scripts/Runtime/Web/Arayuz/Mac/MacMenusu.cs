using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Ayarlar (web/genel118.js, game.js settingsHtml): Genel, Grafikler ve Ses, Kontroller (düğme düzeni), Hassasiyet. Maçta açılınca sağ üstte MAÇTAN ÇIK durur; oyun arkada sürer.
    /// Lobiden de açılabilir: new MacMenusu { Ayar = …, }. Değişen değer hemen geçerlidir.
    /// </summary>
    public sealed class MacMenusu : Ekran
    {
        public override int Kat => 20; public MacHud H { get; internal set; } public KontrolAyari Ayar; public Action AyarKaydet; string sekme = "genel", acik, kod = ""; bool ses; bool kirliAyar;
        static readonly (string k, string ad)[] Sekmeler = { ("genel", "Genel"), ("grafik", "Grafikler"), ("kontrol", "Kontroller"), ("hassasiyet", "Hassasiyet") };
        const string Zemin = "radial-gradient(120% 90% at 70% 0,#34393f,#1a1d21 62%,#121417)", AltinZ = "linear-gradient(#f0c04c,#d99c26)";
        public override void Acildi() { if (Ayar == null && H != null) { Ayar = H.Ayar; AyarKaydet = H.AyarKaydet; } }
        public override void Kapandi() { if (kirliAyar && AyarKaydet != null) AyarKaydet(); }
        void K_() { kirliAyar = true; }

        public override Dugum Ciz()
        {
            var ust = Dugum.Satir(Dugum.Satir(Dugum.Sim("so_sol", 16), Dugum.Yaz("GERİ", 14, Tip.C7, "#eef0f2").Italik().Lh(1).Ara(.3f).Tek()).Diz(Hiza.Orta).Bosluk(6).Ic(0, 12).Boy(32).Kucul(0).Zemin("rgba(255,255,255,.08)").Kose(3).Tikla(Geri).Ad("geri"), Dugum.Yaz("AYARLAR", 21, Tip.C7, "#eef0f2").Italik().Lh(1.1f).Ara(.4f).Tek(), Dugum.Bos(), H != null ? Dugum.Yaz("MAÇTAN ÇIK", 13, Tip.O7, "#eef0f2").Tek().Ara(.3f).Lh(30 / 13f).Ic(0, 12).Kose(3).Zemin(Tema.DugmeZemin).Kenar(1, Tema.Cizgi).Tikla(Cik).Ad("giveUp") : null).Diz(Hiza.Orta).Bosluk(12).Boy(44).Kucul(0).KenarA(1, "rgba(255,255,255,.12)");
            var nav = Dugum.Sutun().Bosluk(3).En(132).Kucul(0); foreach (var (k, ad) in Sekmeler) { string s = k; bool on = sekme == k; nav.Ekle(Dugum.Yaz(ad, 13, Tip.O7, on ? "#fff" : "#c3c8ce").Tek().Lh(31 / 13f).Ic(0, 12).KenarS(3, on ? Tema.Altin2 : "rgba(0,0,0,0)").Zemin(on ? "linear-gradient(90deg,rgba(232,178,58,.28),rgba(255,255,255,.04))" : "rgba(255,255,255,.05)").Tikla(() => { if (s == "kontrol" && H != null) { Kapat(); H.DuzenAc(); return; } sekme = s; acik = null; Yenile(); }).Ad("tab:" + k)); }
            var g = Dugum.Sutun().Esne().EnAz(0).Kaydir("ay" + sekme + ses).Ic(0, 10, 16, 2); if (Ayar != null) switch (sekme) { case "genel": Genel(g); break; case "grafik": Grafik(g); break; case "kontrol": Kontrol(g); break; default: Hassas(g); break; }
            return Dugum.Sutun(ust, Dugum.Satir(nav, g).Diz(Hiza.Esnet).Bosluk(12).Esne().BoyAz(0).Dis(8, 0, 0, 0)).Ic(Y.GU, 10 + Y.GR, Y.GA, 10 + Y.GS).Dolu().Zemin(Zemin);
        }
        void Cik() { Y.Onayla("Maçtan ayrılmak istediğine emin misin?", "MAÇTAN AYRIL", () => { Kapat(); H.Lobi(); return System.Threading.Tasks.Task.CompletedTask; }); }

        // ---------------------------------------------------------------- parçalar
        static Dugum Kutu(params Dugum[] c) => new Dugum().Izgara(2).Bosluk(26, 0).Ic(7, 14).Dis(0, 0, 6, 0).Kose(3).Kucul(0).Zemin("rgba(255,255,255,.05)").Ekle(c);
        Dugum Ad_(string ad, string not) => Dugum.Satir(Dugum.Yaz(ad, 13.5f, Tip.B5, "#e3e6ea").Lh(1.2f), not == null ? null : Dugum.Satir(Dugum.Yaz("?", 11, Tip.B7, "#e3e6ea").Lh(1)).Ortala().Kare(17).Kucul(0).Kose(8.5f).Kenar(1.5f, "#c3c8ce").Tikla(() => { acik = acik == ad ? null : ad; Yenile(); })).Diz(Hiza.Orta).Bosluk(7);
        Dugum Not(string ad, string not) => not != null && acik == ad ? Dugum.Yaz(not, 11.5f, Tip.B5, "#aeb5bd").Lh(1.35f).Ic(3, 0, 2, 0) : null;
        internal static Dugum Anahtar(bool on, Action<bool> f)
        {
            var b = new Dugum().Mutlak(-1, float.NaN, float.NaN, on ? 31 : 0).En(31).Boy(22).Zemin("linear-gradient(#f4f7f8,#c3ccd0)").Golge("0 1px 3px rgba(0,0,0,.5)"); for (int i = 0; i < 3; i++) b.Ekle(new Dugum().Mutlak(6.5f, float.NaN, float.NaN, 10 + i * 5).En(1).Boy(9).Zemin("#7c878c")); return new Dugum().En(62).Boy(20).Kucul(0).Zemin(on ? "linear-gradient(90deg,#e8b23a,#c98a1c)" : "#3a4047").Ekle(b).Tikla(() => f(!on));
        }
        Dugum A(string ad, bool on, Action<bool> f, string not = null) => Dugum.Sutun(Dugum.Satir(Ad_(ad, not).Esne().EnAz(0), Anahtar(on, v => { f(v); K_(); Yenile(); }).Ad("k:" + ad)).Diz(Hiza.Orta).Bosluk(8).BoyAz(30), Not(ad, not)).Ic(3, 0);
        Dugum B(string ad, string simdi, (string v, string ad)[] L, Action<string> f, string not = null, bool genis = false)
        {
            var s = Dugum.Satir().Zemin("rgba(0,0,0,.35)").Kendi(Hiza.Bas); foreach (var (v, a) in L) { bool on = v == simdi; string d = v; s.Ekle(Dugum.Yaz(a, 13, on ? Tip.B7 : Tip.B5, on ? "#1b1305" : "#c3c8ce").Tek().YOrta().EnAz(74).Lh(27 / 13f).Ic(0, 9).Zemin(on ? AltinZ : null).Tikla(() => { f(d); K_(); Yenile(); }).Ad("s:" + ad + ":" + v)); } if (genis) return Dugum.Sutun(Dugum.Satir(Ad_(ad, not), s).Diz(Hiza.Orta).Bosluk(12), Not(ad, not)).Ic(3, 0).Kapla(2); return Dugum.Sutun(Ad_(ad, not), s, Not(ad, not)).Bosluk(4).Ic(3, 0);
        }
        /// <summary>Canlı sürgü: ağaç yeniden kurulmadan topuz, dolum ve yazı kayar.</summary>
        static Dugum Surgu(float min, float max, float adim, float v, Dugum yazi, Func<float, string> bicim, Action<float> f, float boy, out Action<float> koy)
        {
            Dugum yol, topuz, dolu; float simdi = v; float O(float q) => (q - min) / (max - min); var s = new Dugum().Boy(boy).Ekle(yol = new Dugum().Mutlak(boy / 2 - 3, 0, float.NaN, 0).Boy(6).Kose(3).Zemin("rgba(255,255,255,.12)").Kenar(1, "rgba(255,255,255,.35)").Ekle(dolu = new Dugum().Mutlak(0, float.NaN, 0, 0).EnY(O(v) * 100).Kose(3).Zemin(Tema.Altin)), topuz = new Dugum().Yer(boy / 2 - 8, default, default, new Olcu(-16 * O(v), O(v) * 100)).Kare(16).Kose(8).Zemin(Tema.Altin));
            void Koy(float q) { q = Math.Max(min, Math.Min(max, (float)Math.Round(q / adim) * adim)); if (q == simdi) return; simdi = q; float o = O(q); dolu.EnKoy((yol.w - 2) * o); topuz.YerKoy((s.w - 16) * o, topuz.y); if (yazi != null) yazi.YaziKoy(bicim(q)); f(q); } koy = Koy; return s.Cek(e => Koy(min + (max - min) * Math.Max(0, Math.Min(1, (e.x - 8) / Math.Max(1, e.en - 16)))));
        }
        static Dugum Arti(string t, Action a, float en, float boy) => Dugum.Satir(Dugum.Yaz(t, 18, Tip.O7, "#eef0f2").Lh(1)).Ortala().En(en).Boy(boy).Kucul(0).Kose(3).Zemin(Tema.DugmeZemin).Kenar(1, Tema.Cizgi).Tikla(a);
        static string Yuzde(float v) => Math.Round(v * 100) + "%";

        // ---------------------------------------------------------------- Genel
        static readonly (string, string)[] DB = { ("dokun", "Dokun"), ("birak", "Bırak") }, UC = { ("dokun", "Dokun"), ("tut", "Basılı Tut"), ("karma", "Karma") }, NI = { ("nokta", "Kırmızı Nokta"), ("ucgen", "Yeşil Üçgen"), ("beyaz", "Beyaz Nokta"), ("siyah", "Siyah Çizgi") };
        Dugum AM(string k, string ad, string not = null) => A(ad, MacAyarlari.Acik(k), v => MacAyarlari.Yaz(k, v), not);
        void Genel(Dugum g)
        {
            var S = Ayar; g.Ekle(Kutu(A("Nişan Yardımı", S.aimAssist, v => S.aimAssist = v, "Nişangâh düşmanın üstündeyken bakış yavaşlar. Mermiyi yönlendirmez."), AM("duvarE", "Duvar Engellemesi", "Silahının önü duvarla kapalıysa nişangâhta kırmızı çarpı çıkar."),
                B("Kurmalı Tüfek Atış Modu", MacAyarlari.Secim("kurAtes"), DB, v => MacAyarlari.Yaz("kurAtes", v), "Kar98k, M24, AWM. Dokun: basınca ateş eder. Bırak: basılıyken nişan alırsın, parmağını kaldırınca ateş eder."), B("Pompalı Atış Modu", MacAyarlari.Secim("pomAtes"), DB, v => MacAyarlari.Yaz("pomAtes", v), "Dokun: basınca ateş eder. Bırak: parmağını kaldırınca ateş eder."),
                B("Nişan İşareti", MacAyarlari.Secim("nisIsr"), NI, v => MacAyarlari.Yaz("nisIsr", v), "Silahta dürbün yokken nişan alınca ekranın ortasında görünen işaret. 3x, 4x, 6x ve 8x dürbünlerin çizgisi değişmez.", true)),
            Kutu(A("Eğil & Dürbün Aç", S.leanAds, v => S.leanAds = v, "Sağa ya da sola eğilince dürbün de açılır."), A("Dikiz & Ateş", S.dikiz, v => S.dikiz = v, "Kapatırsan sağa ve sola eğilme düğmeleri kalkar."),
                B("Eğilme Modu", S.egMod, UC, v => S.egMod = v, "Dokun: dokununca eğilir, yeniden dokununca doğrulur. Basılı Tut: basılıyken eğilir. Karma: kısa dokunursan kalır, basılı tutarsan bırakınca doğrulur."), A("Eğilirken Kamera Dönüşü", S.egKam, v => S.egKam = v, "Eğilme düğmesine basan parmağını sürükleyerek kamerayı da çevirirsin."),
                B("Dürbün Modu", S.aimMode, UC, v => S.aimMode = v, "Dokun: dokununca açılır, yeniden dokununca kapanır. Basılı Tut: basılıyken açıktır. Karma: kısa dokunursan açık kalır, basılı tutarsan bırakınca kapanır."), A("Nişan Alırken Kamera Dönüşü", S.nisKam, v => S.nisKam = v, "Nişan düğmesine basan parmağını sürükleyerek kamerayı da çevirirsin.")));
            const string uz = "3. Şahıs Kamera Uzaklığı", uzN = "Sola çekince karakterin yakınlaşır, sağa çekince uzaklaşır. Duvara yaslanınca kamera yine öne gelir."; var y = Dugum.Yaz(Yuzde((float)S.tppUz), 14, Tip.O7, Tema.Altin2).Tek().YSag().En(46); var sr = Surgu(.7f, 1.6f, .05f, (float)S.tppUz, y, Yuzde, v => { S.tppUz = Math.Round(v, 2); K_(); }, 30, out var koy);
            g.Ekle(Kutu(Dugum.Sutun(Dugum.Satir(Ad_(uz, uzN), Dugum.Satir(Arti("−", () => koy((float)S.tppUz - .05f), 34, 30), sr.Esne(), Arti("+", () => koy((float)S.tppUz + .05f), 34, 30), y).Diz(Hiza.Orta).Bosluk(8).Esne()).Diz(Hiza.Orta).Bosluk(12), Not(uz, uzN)).Ic(3, 0).Kapla(2),
                A("Göz Butonu", S.gozB, v => S.gozB = v, "Gözü basılı tutup sürükle: yönün ve ateşin değişmeden etrafına bakarsın."), A("Tırmanma", S.tirman, v => S.tirman = v, "Zıpla düğmesi önündeki pencereden geçirir, duvardan atlatır, sandığın üstüne çıkarır. Kapalıyken yalnız zıplar."),
                AM("otoKapi", "Otomatik Kapı", "Koşarak yaklaştığın kapalı kapı kendiliğinden açılır."), AM("autoPick", "Otomatik Eşya Toplama"), AM("autoHelmet", "İyi Kaskı Otomatik Tak"), AM("hideHelmet", "Kaskı Gizle", "Kask kafada görünmez, koruması sürer."), AM("rotMap", "Mini Harita Dönsün", "Mini harita baktığın yöne göre döner."), A("Titreşim", S.vibrate, v => S.vibrate = v, "Hasar alınca.")));
        }

        // ---------------------------------------------------------------- Grafikler ve Ses
        static readonly (string k, string ad, string kutu, bool yuzde)[] Sesler = { ("vol", "Ana Ses", "aVol", false), ("efVol", "Efektler", "aEf", false), ("sfxVol", "Silah", "aSilah", true), ("aracVol", "Araç", "aArac", true), ("adimVol", "Ayak ve Hareket", "aAdim", true), ("uiVol", "Arayüz", "aUi", false), ("muzikVol", "Fon Müziği", "aMz", false), ("sesDuzey", "Sesli Konuşma", "aKs", false), ("mikDuzey", "Mikrofon", "", true) };
        static string Yuzde1(float v) => "%" + (v * 100).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        void Grafik(Dugum g)
        {
            Dugum T(string ad, bool s) => Dugum.Yaz(ad, 13, Tip.O7, ses == s ? "#1b1305" : "#c3c8ce").Tek().YOrta().EnAz(104).Lh(32 / 13f).Ic(0, 16).Zemin(ses == s ? AltinZ : "rgba(255,255,255,.05)").Tikla(() => { ses = s; acik = null; Yenile(); }).Ad("alt:" + ad); g.Ekle(Dugum.Satir(T("Grafikler", false), T("Ses", true)).Dis(0, 0, 8, 0).KenarA(2, "rgba(255,255,255,.14)")); if (ses) { SesCiz(g); return; }
            var G = MacAyarlari.Grafik; if (G == null) { g.Ekle(Dugum.Yaz("Grafik ayarları bu ekranda kullanılamıyor.", 12, Tip.B5, "#aeb5bd")); return; } Dugum D(string t, bool on, Action a) => Dugum.Yaz(t, 12, Tip.O7, on ? "#1b1305" : "#eef0f2").Tek().YOrta().Lh(28 / 12f).Buyu(1, 90).Kose(3).Zemin(on ? Tema.AltinZemin : Tema.DugmeZemin).Kenar(1, on ? "#ffe39b" : Tema.Cizgi).Tikla(() => { a(); Yenile(); });
            var f = Dugum.Satir().Bosluk(6).Dis(4, 0, 10, 0); foreach (int q in G.FpsSecenekleri) { int h = q; f.Ekle(D(q + " FPS", G.Fps == q, () => G.Fps = h).Ad("fps" + q)); } var d = Dugum.Satir().Bosluk(6).Dis(0, 0, 8, 0); for (int i = 0; i < G.Duzeyler.Length && i <= G.DuzeySiniri; i++) { int h = i; d.Ekle(D(G.Duzeyler[i], G.Duzey == i, () => G.Duzey = h).Ad("gfx" + i)); }
            bool cok = false; foreach (int q in G.FpsSecenekleri) if (q > 60) cok = true; g.Ekle(f, d, Dugum.Yaz((cok ? "90 FPS'te HD'ye, 120 FPS'te Dengeli'ye kadar grafik seçilir; daha yükseği için FPS'i düşür. " : "") + "Seçtiğin FPS ve grafik kendiliğinden değişmez; telefon çok zorlanırsa yalnız çözünürlük kısa süre azalır. Doku boyu bir sonraki maçta değişir.", 11, Tip.B5, "rgba(238,240,242,.7)").Lh(1.4f));
        }
        void SesCiz(Dugum g)
        {
            g.Ekle(Kutu(B("Ses Kalitesi", MacAyarlari.Secim("sesKal"), new[] { ("dusuk", "Düşük"), ("yuksek", "Yüksek"), ("asiri", "Aşırı Yüksek") }, v => MacAyarlari.Yaz("sesKal", v), "Düşük: aynı anda daha az ses çalar, telefonu en az yorar. Aşırı Yüksek: bütün sesler tam kalitede açılır, daha çok bellek ister.", true)), Dugum.Yaz("Ses Kontrolleri", 14, Tip.B7, "#e3e6ea").Dis(8, 2, 6, 2).Kucul(0)); var k = Kutu().Bosluk(26, 4).Ic(9, 14);
            foreach (var (ad, yz, kt, yuz) in Sesler)
            {
                bool ac = kt.Length == 0 || MacAyarlari.Acik(kt); string a = ad, q = kt; var y = yuz ? Dugum.Yaz(Yuzde1(MacAyarlari.Sayi(ad)), 13.5f, Tip.B7, Tema.Altin2).Tek() : null; var kutu = kt.Length > 0 ? new Dugum().Kare(19).Kucul(0).Kose(2).Kenar(1.5f, "#c3c8ce").Ekle(ac ? new Dugum().Mutlak(2, 2, 2, 2).Zemin(AltinZ) : null) : null;
                var us = Dugum.Satir(kutu, Dugum.Yaz(yz, 13.5f, Tip.B5, "#e3e6ea").Tek(), y).Diz(Hiza.Orta).Bosluk(9).BoyAz(26); if (kutu != null) us.Tikla(() => { MacAyarlari.Yaz(q, !ac); Yenile(); }).Ad("kt:" + kt); var s = Surgu(0, 1, .01f, MacAyarlari.Sayi(ad), y, Yuzde1, v => { MacAyarlari.Yaz(a, v); if (!ac && v > 0) { MacAyarlari.Yaz(q, true); Yenile(); } }, 26, out _); if (!ac) s.saydam = .35f; k.Ekle(Dugum.Sutun(us, Dugum.Satir(Dugum.Sim("spk", 18, "#c3c8ce"), s.Esne()).Diz(Hiza.Orta).Bosluk(8)));
            }
            g.Ekle(k, Dugum.Yaz("Hoparlör butonu yalnız oyuncu seslerini kapatır; oyun sesleri buradaki düzeyle sürer.", 12, Tip.B5, "rgba(238,240,242,.6)").Lh(1.4f));
            if (H == null || H.Surus == null) return; var K = H.Surus; string Dy(float v) => Math.Round(v * 100) + "%"; var dy = Dugum.Yaz(Dy(K.Duyar), 13.5f, Tip.B7, Tema.Altin2).Tek();
            g.Ekle(Kutu(Dugum.Satir(Ad_("Araç Butonları", null).Esne(), Dugum.Yaz("YERİNİ AYARLA", 12, Tip.O7, "#1b1305").Tek().YOrta().Lh(30 / 12f).Ic(0, 16).Kose(3).Zemin(Tema.AltinZemin).Tikla(() => H.DuzenAc(true)).Ad("aracDuz")).Diz(Hiza.Orta).Bosluk(8).BoyAz(34).Kapla(2), Dugum.Sutun(Dugum.Satir(Ad_("Araçta Bakış Hassasiyeti", null).Esne(), dy).Diz(Hiza.Orta), Surgu(.3f, 2, .05f, K.Duyar, dy, Dy, v => K.Duyar = v, 28, out _)).Kapla(2)));
        }

        // ---------------------------------------------------------------- Kontroller (lobiden açılınca) ve Hassasiyet
        void Kontrol(Dugum g) => g.Ekle(Dugum.Yaz("Düğme düzenini maçın ya da eğitimin içinde Ayarlar › Kontroller bölümünden değiştirirsin.", 12, Tip.B5, "#aeb5bd").Lh(1.4f));
        static readonly (string k, string ad)[] Durbunler = { ("demir", "Refleks"), ("kirmizi", "Kırmızı Nokta"), ("yan", "Yan Nişangâh"), ("x3", "3x"), ("x4", "4x"), ("x6", "6x"), ("x8", "8x") };
        static string DAd(string k, string yoksa) { var d = Web.Silah.SilahVeri.Durbun(k); return d != null && !string.IsNullOrEmpty(d.ad) ? d.ad : yoksa; }
        static Dugum Bas(string t) => Dugum.Yaz(t, 13, Tip.O7, Tema.Altin2).Tek().Ara(.5f).Ic(4, 8).Dis(8, 0, 5, 0).Kucul(0).Zemin("linear-gradient(90deg,rgba(232,178,58,.22),rgba(232,178,58,0))").KenarS(3, Tema.Altin);
        Dugum Satir_(string ad, double v, float max, Action<double> f)
        {
            string P(float q) => Math.Round(q) + "%"; var y = Dugum.Yaz(P((float)v), 13, Tip.O7, Tema.Altin2).Tek(); double simdi = v; var s = Surgu(1, max, 1, (float)v, y, P, q => { simdi = q; f(q); K_(); }, 30, out var koy); return Dugum.Sutun(Dugum.Satir(Dugum.Yaz(ad, 12, Tip.B5, "rgba(238,240,242,.9)").Tek().Esne(), y).Diz(Hiza.Orta), Dugum.Satir(Arti("−", () => koy((float)simdi - 1), 32, 30), s.Esne(), Arti("+", () => koy((float)simdi + 1), 32, 30)).Diz(Hiza.Orta).Bosluk(6)).Bosluk(2).Ad("h:" + ad);
        }
        void Hassas(Dugum g)
        {
            var h = Ayar.hassas; Dugum Iki(params Dugum[] c) => new Dugum().Izgara(2).Bosluk(16, 6).Kucul(0).Ekle(c); int S(string k) => Hassasiyet.SNo(k); int G(string k) => Hassasiyet.GNo(k); Dugum Sx(string k, int j, string ad) { int i = S(k); return Satir_(ad, h.sx[i, j], 300, v => { h.sx[i, j] = v; if (i < 4) h.sx[i, 1] = v; }); } Dugum Gx(string k, string ad) { int i = G(k); return Satir_(ad, h.gx[i], 400, v => h.gx[i] = v); }
            g.Ekle(Bas("KAMERA HASSASİYETİ"), Iki(Sx("tpp", 0, "TPP Kamera · GENEL"), Sx("fpp", 0, "FPP Kamera · GENEL"), Sx("tppOmuz", 0, "TPP Omuz Kamerası · ateş ederken"), Sx("fppOmuz", 0, "FPP Omuz Kamerası · ateş ederken")), Bas("NİŞANGÂH VE DÜRBÜN HASSASİYETİ")); foreach (var (k, ad) in Durbunler) g.Ekle(Dugum.Yaz(DAd(k, ad), 13, Tip.O7, "#eef0f2").Tek().Dis(6, 0, 2, 0).Kucul(0), Iki(Sx(k, 0, "Dürbün modu"), Sx(k, 1, "ATEŞ")));
            var dy = Dugum.Yaz(h.dikey.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), 13, Tip.O7, Tema.Altin2).Tek(); g.Ekle(Bas("DİĞER"), Dugum.Satir(Dugum.Yaz("Dikey hassasiyet çarpanı", 12, Tip.B5, "#eef0f2").Tek(), dy).Bosluk(6).Kucul(0), Surgu(.5f, 1.5f, .05f, (float)h.dikey, dy, v => v.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), v => { h.dikey = Math.Round(v, 2); K_(); }, 30, out _).Kucul(0), Kit.Dugme("VARSAYILANA DÖN", () => { var y = new Hassasiyet(); for (int i = 0; i < 12; i++) { h.sx[i, 0] = y.sx[i, 0]; h.sx[i, 1] = y.sx[i, 1]; } h.dikey = 1; K_(); Yenile(); }, 30).Kendi(Hiza.Bas), Y.Cihaz.Oku(Yedek, "").Length > 0 ? Kit.Dugme("ÖNCEKİ HASSASİYETİME DÖN", Onceki, 30).Kendi(Hiza.Bas).Dis(5, 0, 0, 0) : null,
                Bas("JİROSKOP"), B("Telefonu oynatarak nişan alma", Ayar.gyroMode, new[] { ("kapali", "KAPALI"), ("nisan", "YALNIZ NİŞAN ALIRKEN"), ("her", "HER ZAMAN AÇIK") }, v => Ayar.gyroMode = v), Dugum.Yaz("Her zaman açık: ayakta, çömelikken ve yürürken telefonu sağa sola çevirince kamera ve karakter birlikte döner.", 12, Tip.B5, "rgba(238,240,242,.8)").Lh(1.4f), Bas("JİROSKOP HASSASİYETİ")); var gx = Iki(Gx("tpp", "TPP · dürbünsüz"), Gx("fpp", "FPP · dürbünsüz")); foreach (var (k, ad) in Durbunler) gx.Ekle(Gx(k, DAd(k, ad)));
            g.Ekle(gx, Kit.Dugme("VARSAYILANA DÖN", () => { var y = new Hassasiyet(); for (int i = 0; i < 10; i++) h.gx[i] = y.gx[i]; K_(); Yenile(); }, 30).Kendi(Hiza.Bas), Bas("KOD İLE PAYLAŞ"), Dugum.Yaz("Kodda bütün hassasiyet ve jiroskop ayarların var. Arkadaşın yapıştırınca aynısını kullanır.", 12, Tip.B5, "rgba(238,240,242,.6)").Lh(1.4f), Kit.AltinDugme("KODUMU KOPYALA", () => { Y.Cihaz.PanoYaz(AyarKodu.HassasKodu(h)); Y.Uyari("Kod kopyalandı"); }, 32),
                Dugum.Satir(Kit.Alan("kod", kod, "Kodu buraya yapıştır", v => kod = v, 1200).Boy(36).Esne(), Kit.Dugme("KODU YÜKLE", KodYukle, 36)).Bosluk(6));
        }
        const string Yedek = "ayar.hasYedek";
        void HassasYukle(Hassasiyet n) { var h = Ayar.hassas; for (int i = 0; i < 12; i++) { h.sx[i, 0] = n.sx[i, 0]; h.sx[i, 1] = n.sx[i, 1]; } for (int i = 0; i < 10; i++) h.gx[i] = n.gx[i]; h.dikey = n.dikey; h.ters = n.ters; h.jiroTersX = n.jiroTersX; h.jiroTersY = n.jiroTersY; K_(); }
        void KodYukle()
        {
            string v = kod.Trim(); if (v.Length == 0) { Y.Uyari("Önce kodu yapıştır"); return; } var n = AyarKodu.HassasOku(v); if (n == null) { Y.Uyari(v.IndexOf("SCB1.", StringComparison.OrdinalIgnoreCase) >= 0 ? "Bu bir buton kodu: buton düzenleme panelinden yükle" : "Kod geçersiz ya da eksik kopyalanmış"); return; }
            Y.Onayla("Hassasiyetin bu kodla değişsin mi?", "Yükle", () => { Y.Cihaz.Yaz(Yedek, AyarKodu.HassasKodu(Ayar.hassas)); HassasYukle(n); kod = ""; Y.Uyari("Kod yüklendi. Eski ayarın yedekte"); Yenile(); return System.Threading.Tasks.Task.CompletedTask; });
        }
        void Onceki() { var n = AyarKodu.HassasOku(Y.Cihaz.Oku(Yedek, "")); if (n == null) return; Y.Cihaz.Yaz(Yedek, AyarKodu.HassasKodu(Ayar.hassas)); HassasYukle(n); Y.Uyari("Önceki hassasiyetin geri geldi"); Yenile(); }
    }
}
