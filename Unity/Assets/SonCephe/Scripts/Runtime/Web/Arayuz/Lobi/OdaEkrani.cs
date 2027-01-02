using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Özel oda (web/odaui.js): oda kurma, numarayla girme, açık odalar; oda lobisinde takım panoları, çağırma, ayarlar, atma, devretme ve başlatma. Bütün kararlar sunucudadır. Ölçüler tasarım pikselidir.</summary>
    public sealed class OdaEkrani : TasarimEkrani
    {
        static readonly string[] Turler = { "tekli", "ikili", "manga" }, TurSim = { "kisi", "pf_ark", "lb_kisi" };
        const string Alt1 = "#f0c368", Kirmizi = "#ff8a7a";
        string hr = "canakkale", mod = "manga", sifre = "", no = "", girSifre = "", menu = "", oncekiNo = ""; bool bot = true, ayar; int sayfa, oncekiBoy; OdaSatiri[] liste; double listeT; readonly Dictionary<string, double> davetli = new Dictionary<string, double>();
        public override Konu Konular => Konu.Oda | Konu.Arkadas;
        OdaDurumu Od => A.OzelOda.Oda;
        bool Sahip => Od != null && Od.Sahip == O.Ben;
        const string Uyari = "Olmadı, yeniden dene";

        public override void Acildi() { Listele(); Is(A.OzelOda.Yenile, _ => { }); }
        public override void Geri() { if (menu.Length > 0) { menu = ""; Yenile(); } else Kapat(); }
        public override void Saniye() { if (Y.Zaman - listeT > 6 && Od == null) Listele(); if (davetli.Count > 0) Yenile(); }
        async void Listele() { listeT = Y.Zaman; if (!A.Baglanti.Bagli) { liste = liste ?? new OdaSatiri[0]; Yenile(); return; } try { liste = await A.OzelOda.Liste(); } catch (AgHata) { liste = liste ?? new OdaSatiri[0]; } if (Acik) Yenile(); }
        void Iste(Func<Task> f) => Is(f, s => Y.Uyari(s.Length > 0 ? s : Uyari));

        static bool Bir(string m) => m.EndsWith("1", StringComparison.Ordinal);
        static string Kok1(string m) => Bir(m) ? m.Substring(0, m.Length - 1) : m;
        static int TurNo(string m) => Math.Max(0, Array.IndexOf(Turler, Kok1(m)));
        static int Kisi(string h) => h == "canakkale" ? 52 : h == "ada" ? 100 : h == "arena" ? 16 : 8;
        static bool Iki(string h) => h == "arena" || h == "ambar";
        static string TurAd(string h, string m) => h == "arena" ? "8’e 8" : h == "ambar" ? "4’e 4" : Oturum.TurunAdi(TurNo(m)) + (Bir(m) ? " · 1. Şahıs" : "");
        static string HaritaBoy(string h) { foreach (var b in HaritaBilgi.Hepsi) if (b.Anahtar == h) return b.Boy; return ""; }

        public override Dugum Ciz()
        {
            var o = Od; if (o != null && o.No != oncekiNo) { oncekiNo = o.No; oncekiBoy = o.TakimBoyu; davetli.Clear(); ayar = false; menu = ""; sifre = o.Sifre ?? ""; sayfa = BenSayfa(o); } else if (o == null && oncekiNo.Length > 0) { oncekiNo = ""; sifre = ""; menu = ""; Listele(); }
            if (o != null && o.TakimBoyu != oncekiBoy) { oncekiBoy = o.TakimBoyu; sayfa = BenSayfa(o); menu = ""; }
            Olc(); u = Math.Min(u, (Y.En - olcu.Sol - olcu.Sag) / 1626f); H = Y.Boy / u; float w = o == null ? 1542 : 1616, h = o == null ? 706 : 728, pay = Math.Max(0, (H - Ust - 785) / 2);
            var s = Koy(new Dugum(), Math.Max(olcu.Sol / u + 4, W / 2 - (o == null ? 796 : 807)), Ust + (o == null ? 42 : 22) + pay, w, h); if (o == null) Kapisi(s); else Oda(s, o);
            return new Dugum().Dolu().Tikla(menu.Length > 0 ? () => { menu = ""; Yenile(); } : (Action)null, true).Ekle(Arka("Arayuz/Lobi/tas_oda"), UstSerit(o == null ? "ÖZEL ODA" : "ODA LOBİSİ", Dugum.Satir(Dugum.Sim("carpi", 42 * u, "#ffd890")).Ortala().EnAz(Math.Max(44, 80 * u)).Tikla(Kapat).Ad("kapat"), true), s);
        }

        // ---------------------------------------------------------------- parçalar
        enum Tur { Koyu, Sari, Altin, Secili, Gri, Bos, Kisi, Cikis }
        /// <summary>Kesik köşeli düğme zemini.</summary>
        Dugum Kutu(Dugum d, Tur t, float kose = 11)
        {
            float a = Math.Max(1, 1.7f * u), b = Math.Max(1.3f, 2.6f * u); d.Cokgen(Kesik(kose * u));
            switch (t)
            {
                case Tur.Sari: return d.Zemin("linear-gradient(100deg,#eb9f12,#ffc834 50%,#eda21a)").Kenar(b, "#ffe29a").Golge("0 0 7px rgba(255,165,30,.6)");
                case Tur.Altin: return d.Zemin("rgba(3,17,22,.72)").Kenar(Math.Max(1.2f, 2.3f * u), "#e6b55e");
                case Tur.Secili: return d.Zemin("linear-gradient(90deg,#55400a,#2e2708 60%,#4c3a0a)").Kenar(Math.Max(1.4f, 3 * u), "#ffc832").Golge("0 0 6px rgba(255,190,40,.5)");
                case Tur.Gri: return d.Zemin("rgba(30,36,40,.85)").Kenar(a, "rgba(200,196,186,.45)");
                case Tur.Cikis: return d.Zemin("rgba(30,35,38,.88)").Kenar(Math.Max(1.1f, 2 * u), "#a98a55");
                case Tur.Bos: return d.Zemin("rgba(3,17,22,.45)").Kenar(a, "rgba(214,210,198,.42)");
                case Tur.Kisi: return d.Zemin("linear-gradient(90deg,#2d2a12,#151d14)").Kenar(Math.Max(1, 2 * u), "#a98d4a");
                default: return d.Zemin("rgba(3,17,22,.72)").Kenar(a, "rgba(226,214,190,.6)");
            }
        }
        Dugum B(string simge, string yazi, Tur t, Action a, float boy = 31, float sim = 38, float ara = 15) { string c = t == Tur.Sari ? "#15120a" : t == Tur.Gri ? "#c3c5c0" : Krem; return Kutu(Dugum.Satir(simge != null ? Dugum.Sim(simge, sim * u, t == Tur.Sari ? c : Alt1) : null, T(yazi, boy, c).Lh(1)).Ortala().Bosluk(ara * u), t).Tikla(a); }
        /// <summary>Seçenek: seçili olan sarıdır, sağında onay işareti vardır.</summary>
        Dugum Sec(string simge, string yazi, bool on, Action a, bool dar) => B(simge, yazi, on ? Tur.Sari : Tur.Koyu, a, 31, 36, dar ? 9 : 15).Ekle(on ? Dugum.Sim("onay", (dar ? 26 : 34) * u, "#15120a").Mutlak((dar ? 18 : 14) * u, (dar ? 8 : 18) * u) : null).Esne();
        Dugum Buyuk(string yazi, float boy, Action a, bool olur) => Kutu(Dugum.Satir(Dugum.Sim("lb_cift", boy * .96f * u, "#fff3df"), Dugum.Yaz(yazi, boy * u, Tip.C7, "#fff3df").Italik().Lh(1).Ara(.3f).Tek().YGolge("0 2px 4px rgba(70,8,0,.75)")).Ortala().Bosluk(boy * .45f * u), Tur.Koyu, 16)
            .Zemin("linear-gradient(100deg,#9c1a06,#d8390b 50%,#9c1a06)").Kenar(Math.Max(1.6f, 3.6f * u), "#ffa468").Golge("0 0 10px rgba(255,70,15,.85)").Tikla(a).Etkin(olur);
        Dugum Alan(string ad, string deger, string yer, string simge, Action<string> d, int cok, GirisTuru t = GirisTuru.Yazi, Action<string> gonder = null)
        {
            var g = new Dugum { giris = new GirisAlani { deger = deger ?? "", yer = yer, degisti = d, gonder = gonder, enCok = cok, tur = t, tip = Tip.C6, boy = 31 * u, renk = "#fff", yerRenk = "#9aa1a0" } }.Ad(ad).Ic(0, 6 * u, 0, 70 * u).Dolu();
            return Kutu(Dugum.Satir(Dugum.Sim(simge, 34 * u, Alt1)).Diz(Hiza.Orta).Ic(0, 0, 0, 24 * u), Tur.Koyu).Ekle(g);
        }
        Dugum Bot(bool b, Action a, bool sol) => Kutu(Dugum.Satir(new Dugum().En(62 * u).Boy(35 * u).Kucul(0).Kose(18 * u).Zemin(b ? "linear-gradient(90deg,#8a4c08,#ffab1e)" : "#55595b").Ekle(new Dugum().Kare(31 * u).Kose(16 * u).Zemin("#f4f4f2").Mutlak(2 * u, float.NaN, float.NaN, (b ? 29 : 2) * u)), T("Boş yerlere bot", 31).Lh(1)).Diz(Hiza.Orta).Dagit(sol ? Dagit.Bas : Dagit.Orta).Bosluk(16 * u).Ic(0, 0, 0, sol ? 24 * u : 0), Tur.Koyu).Tikla(a).Ad("bot");
        Dugum Baslik(string simge, string yazi, float sim) => Dugum.Satir(Dugum.Sim(simge, sim * u, Alt1), T(yazi, 42).Lh(1)).Diz(Hiza.Orta).Bosluk(22 * u);
        Dugum PanoK(float kose, bool cizgi = true) { var p = Pano(kose, cizgi); for (int i = 1; cizgi && i < 5; i++) p.cocuk[i].Saydam(.45f); return p; }
        void TurDugme(Dugum p, string m, float x, float y, float w, bool dar, Action<string> sec)
        {
            var a = Dugum.Satir().Diz(Hiza.Esnet).Bosluk(10 * u); for (int i = 0; i < 3; i++) { string t = Turler[i] + (Bir(m) ? "1" : ""); a.Ekle(Sec(TurSim[i], Oturum.TurunAdi(i), Turler[i] == Kok1(m), () => sec(t), dar).Ad("om_" + Turler[i])); }
            p.Ekle(Koy(a, x, y, w, 62), Koy(Dugum.Satir(Sec("tas_nisan", "3. Şahıs", !Bir(m), () => sec(Kok1(m)), false).Ad("om_3"), Sec("tas_nisan", "1. Şahıs", Bir(m), () => sec(Kok1(m) + "1"), false).Ad("om_1")).Diz(Hiza.Esnet).Bosluk(10 * u), x, y + 74, w, 62));
        }
        Dugum Satir(string ad, string alt, string sag, bool kilit, Action a) => Kutu(Dugum.Satir(Dugum.Sutun(T(ad, 31, "#fff"), T(alt, 24, Soluk, Tip.C6)).Bosluk(3 * u).Esne().Kucul(1), kilit ? Dugum.Sim("kilit", 30 * u, Alt1) : null, T(sag, 31, "#ffc94a").Lh(1).Kucul(0)).Diz(Hiza.Orta).Bosluk(16 * u).Ic(0, 20 * u).Boy(74 * u).Kucul(0), Tur.Koyu).Tikla(a);

        // ---------------------------------------------------------------- odasızken
        void Kapisi(Dugum s)
        {
            var p = Koy(PanoK(30), 0, 0, 862, 706); var q = Koy(PanoK(30), 872, 0, 670, 698); s.Ekle(p, q); Func<float, float, float[]> kk = Kesik(16 * u);
            p.Ekle(Koy(Baslik("tas_arti", "Oda Kur", 46), 48, 12, 400, 44),
                Koy(new Dugum().Ekle(Dugum.Res("Arayuz/Lobi/tas_oda_harita").Dolu().Cokgen(kk), Koy(Dugum.Yaz(HaritaBilgi.AdBul(hr).ToUpper(new System.Globalization.CultureInfo("tr-TR")), 52 * u, Tip.C7, "#fbf0d8").Italik().Lh(1.15f).Tek().YGolge("0 2px 5px #000"), 20, 194, 600, 60),
                    Koy(Dugum.Satir(Dugum.Sim("od_yer", 33 * u, Alt1), T(HaritaBoy(hr), 31, "#fff").YGolge("0 1px 4px #000"), new Dugum().En(1.5f).Boy(26 * u).Kucul(0).Dis(0, 16 * u).Zemin("rgba(240,195,104,.7)"), Dugum.Sim("lb_kisi", 40 * u, Alt1), T(Kisi(hr) + " oyuncu", 31, "#fff").YGolge("0 1px 4px #000")).Diz(Hiza.Orta).Bosluk(10 * u), 18, 256, 700, 40), new Dugum().Dolu().Kenar(Math.Max(1, 1.8f * u), "#a98a55").Cokgen(kk)), 22, 64, 819, 303));
            TurDugme(p, mod, 28, 379, 806, false, m => { mod = m; Yenile(); });
            p.Ekle(Koy(Alan("sifre", sifre, "Şifre (isteğe bağlı)", "kilit", v => sifre = v, 12), 28, 528, 432, 62), Koy(Bot(bot, () => { bot = !bot; Yenile(); }, false), 472, 528, 362, 62), Koy(Buyuk("ODAYI KUR", 56, () => Iste(() => A.OzelOda.Kur(hr, mod, bot, sifre)), !Mesgul), 20, 605, 822, 84).Ad("kur"));

            q.Ekle(Koy(Baslik("od_gir", "Odaya Gir", 48), 38, 17, 400, 44), Koy(Alan("no", no, "Oda numarası", "od_no", v => no = v, 6, GirisTuru.Sayi, _ => Gir(no, girSifre)), 25, 87, 256, 67), Koy(Alan("gsif", girSifre, "Şifre", "kilit", v => girSifre = v, 12, GirisTuru.Yazi, _ => Gir(no, girSifre)), 293, 87, 230, 67), Koy(B(null, "GİR", Tur.Sari, () => Gir(no, girSifre)), 533, 87, 110, 67).Ad("gir"),
                Koy(Cizgi("rgba(217,176,106,.75)"), 26, 177, 618, 1).Boy(1), Koy(Baslik("lb_kisi", "Açık Odalar", 50), 26, 199, 420, 44), Koy(B("od_yenile", "YENİLE", Tur.Altin, Listele, 30, 30, 14), 484, 197, 160, 51));
            if (liste == null || !A.Baglanti.Bagli) { q.Ekle(Koy(Dugum.Yaz(liste == null ? "Odalar getiriliyor…" : "Özel oda için sunucuya bağlı olman gerekir.", 34 * u, Tip.C7, Soluk).YOrta(), 40, 400, 590, 90)); return; }
            var L = Dugum.Sutun().Bosluk(9 * u).Kaydir("odalar"); int n = 0;
            foreach (var x in liste) { var y = x; if (!Ag.Lobi.HaritaMi(y.Harita)) continue; n++; L.Ekle(Satir(y.Kuran, HaritaBilgi.AdBul(y.Harita) + " · " + TurAd(y.Harita, y.Mod), y.Kisi + "/" + y.EnCok, y.Kilitli, () => { if (y.Kilitli) { no = y.No; Yenile(); Y.Uyari("Bu oda şifreli. Şifreyi yazıp GİR’e dokun."); } else Gir(y.No, ""); }).Ad("oda_" + y.No)); }
            if (n > 0) q.Ekle(Koy(L, 23, 262, 624, 412));
            else q.Ekle(Koy(Dugum.Res("Arayuz/Lobi/tas_oda_kule", Sigdir.Icer), 80, 262, 510, 242), Koy(T("Şu an açık oda yok.", 50).Italik().YOrta(), 20, 512, 630, 58), Koy(T("İlk odayı sen kur.", 36, Sari).Italik().YOrta(), 20, 583, 630, 42));
        }
        void Gir(string n, string s) { n = (n ?? "").Trim(); if (n.Length != 6) { Y.Uyari("Oda numarası 6 rakamdır"); return; } Iste(async () => { try { await A.OzelOda.Gir(n, s ?? ""); no = girSifre = ""; var q = Od; if (q != null && !Ag.Lobi.HaritaMi(q.Harita)) { await A.OzelOda.Ayril(); Y.Uyari(HaritaBilgi.AdBul(q.Harita) + " bu sürümde yok"); } } catch (AgHata h) when (h.Kod == "sifre") { no = n; Yenile(); throw; } }); }

        // ---------------------------------------------------------------- oda lobisi
        /// <summary>Panolar: dörtlüde bir takım, ikilide iki kişilik takım, teklide dörder oyuncu.</summary>
        static List<(string ad, (int t, int y)[] yer)> Panolar(OdaDurumu o)
        {
            var P = new List<(string, (int, int)[])>(); if (o.TakimBoyu == 1) { for (int t = 0; t < o.TakimSayisi; t += 4) { var y = new (int, int)[Math.Min(4, o.TakimSayisi - t)]; for (int i = 0; i < y.Length; i++) y[i] = (t + i, 0); P.Add(("Oyuncu " + (t + 1) + " – " + (t + y.Length), y)); } return P; }
            for (int t = 0; t < o.TakimSayisi; t++) { var y = new (int, int)[o.TakimBoyu]; for (int i = 0; i < y.Length; i++) y[i] = (t, i); P.Add((Iki(o.Harita) ? t == 0 ? "Mavi Takım" : "Kızıl Takım" : "Takım " + (t + 1), y)); } return P;
        }
        int BenSayfa(OdaDurumu o) { foreach (var x in o.Oyuncular) if (x.Kisi.Gid == O.Ben) return x.Takim / (o.TakimBoyu == 4 ? 4 : 16); return 0; }
        static OdaOyuncusu Kim(OdaDurumu o, int t, int y) { foreach (var x in o.Oyuncular) if (x.Takim == t && x.Yer == y) return x; return null; }

        void Oda(Dugum s, OdaDurumu o)
        {
            bool sah = Sahip, ay = sah && ayar; var P = Panolar(o); int adet = o.TakimBoyu == 2 ? 8 : 4, sn = (P.Count + adet - 1) / adet; sayfa = Math.Max(0, Math.Min(sn - 1, sayfa)); Kunye(s, o, sah);
            float[] X = { 4, 492 }, En = { 480, 476 }; for (int i = 0; i < adet && sayfa * adet + i < P.Count; i++) { int c = i % 2, r = i / 2; var (ad, yer) = P[sayfa * adet + i]; float y = adet == 8 ? 84 + r * 147.7f : r == 0 ? 84 : 383, h = adet == 8 ? 139.7f : o.TakimBoyu > 4 ? 583 : r == 0 ? 291 : 284; s.Ekle(TakimPano(o, ad, yer, X[c], y, En[c], h, adet == 8)); }
            if (sn > 1)
            {
                Dugum Ok(string sim, int d, bool olur) => Dugum.Satir(Dugum.Sim(sim, 34 * u, "#ffcb5c").Saydam(olur ? 1 : .35f)).Ortala().Tikla(() => { if (!olur) return; sayfa += d; menu = ""; Yenile(); }).Ad(d < 0 ? "osol" : "osag");
                s.Ekle(Koy(new Dugum().Zemin("linear-gradient(90deg,rgba(217,162,76,0),#d9a24c)"), 46, 706, 300, 2.4f), Koy(new Dugum().Zemin("linear-gradient(90deg,#d9a24c,rgba(217,162,76,0))"), 626, 706, 300, 2.4f),
                    Koy(PanoK(12, false).Ekle(Koy(Dugum.Yaz(sayfa + 1 + " / " + sn, 36 * u, Tip.C7, Krem).Lh(1.2f).Tek().YOrta(), 50, 0, 118, 44)), 377, 685, 218, 44), Koy(Ok("so_sol", -1, sayfa > 0), 363, 668, 90, 78), Koy(Ok("ok_sag", 1, sayfa < sn - 1), 519, 668, 90, 78));
            }
            // sağdaki pano
            var p = Koy(PanoK(30), 980, 81, 635, 638); s.Ekle(p); Dugum Sek(string sim, string y, bool on, bool deger) => B(sim, y, on ? Tur.Secili : Tur.Gri, () => { ayar = deger; Yenile(); }, 34, 42, 22).Esne();
            p.Ekle(Koy(Dugum.Satir(Sek("pf_ekle", "Çağır", !ay, false).Ad("Çağır"), sah ? Sek("ayar", "Ayarlar", ay, true).Ad("Ayarlar") : null).Diz(Hiza.Esnet).Bosluk(4 * u), 22, 12, 592, 59), Koy(T(ay ? "Oda Ayarları" : "Arkadaş Çağır", 46).Italik().YOrta(), 0, 82, 635, 52));
            if (ay)
            {
                TurDugme(p, o.Mod, 22, 144, 592, true, m => { if (m != o.Mod) Iste(() => A.OzelOda.Ayarla(mod: m)); });
                p.Ekle(Koy(Bot(o.Bot, () => Iste(() => A.OzelOda.Ayarla(bot: !o.Bot)), true), 22, 292, 592, 62), Koy(Alan("sifre", sifre, "Şifre yok", "kilit", v => sifre = v, 12), 22, 366, 392, 62),
                    Koy(B(null, string.IsNullOrEmpty(o.Sifre) ? "ŞİFRE KOY" : "DEĞİŞTİR", Tur.Sari, () => Iste(async () => { await A.OzelOda.Ayarla(sifre: sifre); Y.Uyari(sifre.Trim().Length > 0 ? "Şifre değişti" : "Şifre kaldırıldı"); }), 29), 424, 366, 190, 62));
            }
            else Cagir(p, o);
            p.Ekle(Koy(new Dugum().Zemin("linear-gradient(90deg,rgba(217,162,76,0),#d9a24c)"), 60, 456, 242, 2), Koy(new Dugum().Zemin("linear-gradient(90deg,#d9a24c,rgba(217,162,76,0))"), 334, 456, 242, 2), Koy(new Dugum().Kenar(Math.Max(1, 2.2f * u), "#ffcb5c").Don(45), 312, 451.5f, 11, 11),
                Koy(Dugum.Satir(Dugum.Yaz(o.Macta ? "Odanın maçı sürüyor. Bitince yeniden başlatılabilir." : o.Basliyor ? "Maç açılıyor…" : sah ? "Takım değiştirmek için boş bir yere dokun." : "Takımını seçmek için boş bir yere dokun. Maçı oda sahibi başlatır.", 27 * u, Tip.C6, "#cfcabd").Lh(1.05f).YOrta()).Ortala(), 22, 466, 591, 50));
            bool olmaz = o.Macta || o.Basliyor || Mesgul; p.Ekle(Koy(Kutu(B("od_gir", "ODADAN AYRIL", Tur.Cikis, () => Iste(A.OzelOda.Ayril), 35, 42, 18), Tur.Cikis, 14), 19, 526, sah ? 278 : 598, 84).Ad("oayril"), sah ? Koy(Buyuk(o.Basliyor ? "AÇILIYOR" : "BAŞLAT", o.Basliyor ? 46 : 53, () => O.HaritaHazirla(o.Harita, () => Iste(A.OzelOda.Baslat)), !olmaz), 314, 525, 303, 86).Ad("obasla") : null);
        }
        void Kopyala(string n) { Y.Cihaz.PanoYaz(n); Y.Uyari("Oda numarası kopyalandı"); }
        void Kunye(Dugum s, OdaDurumu o, bool sah)
        {
            Dugum P(string sim, string y) => Dugum.Satir(Dugum.Sim(sim, 37 * u, Alt1), T(y, 31)).Diz(Hiza.Orta).Bosluk(14 * u).Kucul(0); Dugum C() => new Dugum().En(1.5f).Boy(30 * u).Kucul(0).Zemin("#b98d4c");
            s.Ekle(Koy(PanoK(14, false), 0, 0, 1616, 61), Koy(Dugum.Satir(Dugum.Satir(T("Oda No", 31), Dugum.Yaz(o.No, 47 * u, Tip.C7, "#ffcb5c").Lh(1).Tek().Dis(0, 8 * u, 0, 7 * u), B("od_kopya", "KOPYALA", Tur.Altin, () => Kopyala(o.No), 25, 28, 16).En(151 * u).Boy(45 * u)).Diz(Hiza.Orta).Bosluk(14 * u).Kucul(0), C(),
                P("od_yer", HaritaBilgi.AdBul(o.Harita)).Ekle(T(HaritaBoy(o.Harita), 31).Dis(0, 0, 0, 14 * u)), C(), P(TurSim[TurNo(o.Mod)], Iki(o.Harita) ? TurAd(o.Harita, o.Mod) : Oturum.TurunAdi(TurNo(o.Mod))), C(), P("tas_nisan", Bir(o.Mod) ? "1. Şahıs" : "3. Şahıs"), C(), P("pf_ark", o.Oyuncular.Length + "/" + o.TakimBoyu * o.TakimSayisi), C(), P(o.Bot ? "od_bot" : "od_botsuz", o.Bot ? "Botlu" : "Botsuz"),
                o.Kilitli ? C() : null, o.Kilitli ? P("kilit", sah && !string.IsNullOrEmpty(o.Sifre) ? o.Sifre : "Şifreli") : null).Diz(Hiza.Orta).Dagit(Dagit.Arasi), 28, 0, 1554, 61));
        }
        /// <summary>Oyuncuya basınca çıkan seçenek: arkası boş, yalnız yazı.</summary>
        Dugum Sc(string y, Action a, string renk = "#fff") => Dugum.Satir(T(y, 33, renk).Lh(1).YGolge("0 1px 2px #000")).Ortala().Esne().Tikla(() => { menu = ""; Yenile(); a(); }).Ad(y);
        Dugum TakimPano(OdaDurumu o, string ad, (int t, int y)[] yer, float x, float y, float w, float h, bool dar)
        {
            bool uzun = yer.Length > 4; var p = Koy(PanoK(22), x, y, w, h); int n = 0, mi = -1; OdaOyuncusu mk = null; float bas = dar ? 44 : 61, ara = dar ? 45 : uzun ? 64 : 53.4f, bo = dar ? 42 : 48;
            for (int i = 0; i < yer.Length; i++) { var k = Kim(o, yer[i].t, yer[i].y); if (k == null) continue; n++; if (k.Kisi.Gid == menu) { mk = k; mi = i + 1 < yer.Length ? i + 1 : i - 1; } }
            p.Ekle(Koy(Dugum.Satir(T(ad, dar ? 33 : 39).Italik().Lh(1), T(n + "/" + yer.Length, dar ? 30 : 34, "#e4dfd3", Tip.C6).Lh(1)).Diz(Hiza.Orta).Dagit(Dagit.Arasi), 28, dar ? 3 : 9, w - 53, dar ? 40 : 44));
            for (int i = 0; i < yer.Length; i++)
            {
                float yy = bas + i * ara; var (t, s) = yer[i]; if (i == mi) { p.Ekle(Koy(Secenek(mk.Kisi.Gid), 22, yy, w - 42, bo)); continue; } var k = Kim(o, t, s);
                if (k == null) p.Ekle(Koy(Kutu(Dugum.Satir(Dugum.Sim("tas_arti", 32 * u, Alt1), T(o.Bot && Iki(o.Harita) ? "Boş · bot" : "Boş yer", 31, Soluk, Tip.C6).Lh(1)).Diz(Hiza.Orta).Bosluk(46 * u).Ic(0, 20 * u, 0, 28 * u), Tur.Bos).Tikla(() => Iste(() => A.OzelOda.YerDegistir(t, s))), 22, yy, w - 42, bo).Ad("yer_" + t + "_" + s));
                else p.Ekle(Koy(KisiSatir(o, k, dar), 22, dar ? yy : yy - 4, w - 42, dar ? bo : 56).Ad("ou_" + k.Kisi.Gid));
            }
            return p;
        }
        Dugum KisiSatir(OdaDurumu o, OdaOyuncusu k, bool dar)
        {
            string g = k.Kisi.Gid; bool uz = k.Kisi.Ad.Length > 7, sah = g == o.Sahip; float r = dar ? 42 : 54;
            return Kutu(Dugum.Satir(Oge.Rozet(k.Kisi.Kademe, r * u, false), Oge.Bayrak(k.Kisi.Ulke, 29 * u), T(k.Kisi.Ad, uz ? 27 : 34, k.Bagli ? "#fff" : "#ff9d90").Esne().Kucul(1), !k.Bagli ? T("koptu", 25, "#ffb0a2", Tip.C6).Kucul(0) : k.Macta ? T("maçta", 25, "#ffb0a2", Tip.C6).Kucul(0) : null, sah ? Dugum.Sim("od_tac", (uz ? 30 : 36) * u, Alt1) : null,
                sah ? Dugum.Satir(T("ODA SAHİBİ", uz ? 20 : 24, "#15120a").Lh(1)).Ortala().Boy((uz ? 26 : 29) * u).Ic(0, (uz ? 7 : 9) * u).Kucul(0).Kose(3 * u).Zemin("linear-gradient(#ffd25a,#eab02e)") : null).Diz(Hiza.Orta).Bosluk((uz ? 10 : 16) * u).Ic(0, (uz ? 13 : 20) * u, 0, 16 * u), g == O.Ben ? Tur.Secili : Tur.Kisi).Tikla(() => { menu = menu == g ? "" : g; Yenile(); });
        }
        /// <summary>Oda sahibi: profil, devret, odadan at; öbür oyuncular yalnız profil; kendi satırında ayrıl. Yandaki satırın yerinde çıkar.</summary>
        Dugum Secenek(string g) { bool ben = g == O.Ben, al = Sahip && !ben; return Dugum.Satir(Sc("Profil", () => O.ProfilAc(g)), al ? Sc("Devret", () => Iste(() => A.OzelOda.Devret(g))) : null, al ? Sc("Odadan at", () => Iste(() => A.OzelOda.Cikar(g)), Kirmizi) : null, ben ? Sc("Ayrıl", () => Iste(A.OzelOda.Ayril), Kirmizi) : null).Diz(Hiza.Esnet); }
        void Cagir(Dugum p, OdaDurumu o)
        {
            var L = Dugum.Sutun().Bosluk(9 * u).Kaydir("cagir"); int n = 0;
            foreach (var x in A.Arkadaslar.Liste)
            {
                string g = x.Key; var k = A.Arkadaslar.Kisi(g); if (k == null || !k.Cevrimici) continue; bool ic = false; foreach (var q in o.Oyuncular) if (q.Kisi.Gid == g) ic = true; if (ic) continue; n++; bool d = davetli.TryGetValue(g, out double t) && t > Y.Zaman; if (!d) davetli.Remove(g);
                L.Ekle(Satir(x.Value, k.Macta ? "Maçta" : "Çevrim içi", d ? "ÇAĞRILDI" : "ÇAĞIR", false, () => Iste(async () => { await A.OzelOda.DavetEt(g); davetli[g] = Y.Zaman + 15; Y.Uyari("Davet gönderildi"); })).Etkin(!d).Ad("cagir_" + g));
            }
            if (n > 0) p.Ekle(Koy(L, 22, 140, 592, 222));
            else p.Ekle(Koy(Dugum.Res("Arayuz/Lobi/tas_oda_asker", Sigdir.Icer), 173, 137, 280, 138), Koy(Dugum.Yaz("Çevrim içi arkadaşın yok.", 40 * u, Tip.B7, Krem).Italik().Lh(1.1f).Tek().YOrta(), 10, 276, 615, 46), Koy(Dugum.Yaz("Oda numarasını paylaşarak davet et.", 24 * u, Tip.B5, "#d5d0c4").Italik().Lh(1.1f).Tek().YOrta(), 10, 327, 615, 30));
            p.Ekle(Koy(B("od_kopya", "Davet Et", Tur.Altin, () => Kopyala(o.No), 34, 38, 22), 181, 369, 277, 60).Ad("davetet"));
        }
    }
}
