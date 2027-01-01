using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Özel oda (web/odaui.js): oda kurma, numarayla girme, açık odalar; odanın içinde takım yerleri, çağırma, ayarlar, atma, devretme ve başlatma. Bütün kararlar sunucudadır.</summary>
    public sealed class OdaEkrani : OyunEkrani
    {
        static readonly string[] Turler = { "tekli", "ikili", "manga" };
        string hr = "canakkale", mod = "manga", sifre = "", no = "", girSifre = "", menu = "", oncekiNo = ""; bool bot = true, ayar; OdaSatiri[] liste; double listeT; readonly Dictionary<string, double> davetli = new Dictionary<string, double>();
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
        static int Kisi(string h) => h == "canakkale" ? 52 : h == "ada" ? 100 : h == "arena" ? 16 : 8;
        static string TurAd(string h, string m) => h == "arena" ? "8’e 8" : h == "ambar" ? "4’e 4" : Oturum.TurunAdi(Math.Max(0, Array.IndexOf(Turler, Kok1(m)))) + (Bir(m) ? " · 1. Şahıs" : "");

        public override Dugum Ciz()
        {
            var o = Od; if (o != null && o.No != oncekiNo) { oncekiNo = o.No; davetli.Clear(); ayar = false; menu = ""; sifre = o.Sifre ?? ""; } else if (o == null && oncekiNo.Length > 0) { oncekiNo = ""; sifre = ""; Listele(); }
            var kok = Tam(o == null ? Kapisi() : Oda(o)).Zemin("#14181b"); return kok.Ic(6 + Y.GU, 12 + Y.GR, 8 + Y.GA, 12 + Y.GS);
        }
        static Dugum D(string y, Action a, bool sec = false, bool esne = true) => Dugum.Yaz(y, 15.5f, Tip.C6, "#eef1f3").Buyu(esne ? 1 : 0).Kucul(0).Lh(1.2f).Ara(.3f).Tek().YOrta().Ic(0, 8).Boy(34).Zemin(sec ? "#4a3a0f" : "#1d2327").Kenar(1, sec ? "#e8b23a" : "rgba(255,255,255,.16)").Kose(4).Tikla(a);
        static Dugum Gri(string y, Action a, float boy = 34) => Dugum.Yaz(y, 15, Tip.C7, "#eef1f3").Lh(1.2f).Ara(.3f).Tek().YOrta().Ic(0, 16).Boy(boy).Kucul(0).Zemin("rgba(255,255,255,.1)").Kose(4).Tikla(a);
        static Dugum Sari(string y, Action a, float boy = 42, float yazi = 20) => Dugum.Yaz(y, yazi, Tip.C7, "#14100a").Lh(1.2f).Ara(.4f).Tek().YOrta().Ic(0, 16).Boy(boy).Kucul(0).Zemin("linear-gradient(100deg,#ffd21f,#ff9d0a)").Kose(4).Tikla(a);
        static Dugum H(string y) => Dugum.Yaz(y, 17, Tip.O7, "#eef1f3").Lh(1.18f).Tek().Kucul(0);
        static Dugum Not(string y) => Dugum.Yaz(y, 14, Tip.C6, "#aab2b8").Lh(1.21f).Kucul(0);
        static Dugum Alan(string ad, string deger, string yer, Action<string> d, int cok, GirisTuru t = GirisTuru.Yazi, Action<string> gonder = null) => Kit.Alan(ad, deger, yer, d, cok, t, gonder).Boy(36).Ic(0, 10).Esne().Zemin("#0d1012").Kenar(1, "rgba(255,255,255,.22)").Kose(4);
        Dugum Bot(bool b, Action a) => Dugum.Satir(new Dugum().En(32).Boy(18).Kucul(0).Kose(9).Zemin(b ? "#5fae4c" : "#4a5158").Ekle(new Dugum().Kare(14).Kose(7).Zemin("#fff").Mutlak(2, float.NaN, float.NaN, b ? 16 : 2)), Dugum.Yaz("Boş yerlere bot", 15, Tip.C6, "#eef1f3").Lh(1.2f).Ara(.3f).Tek()).Diz(Hiza.Orta).Bosluk(9).Ic(0, 11).Boy(36).Esne().Zemin("#1d2327").Kenar(1, "rgba(255,255,255,.16)").Kose(4).Tikla(a).Ad("bot");
        Dugum Bas(params Dugum[] c) => Dugum.Satir(c).Ekle(new Dugum().Esne(), Gri("KAPAT", Kapat)).Diz(Hiza.Orta).Bosluk(14).Boy(42).Kucul(0).KenarA(1, "rgba(255,255,255,.12)");

        Dugum Kartlar(string h, Action<string> sec, int kolon)
        {
            var g = new Dugum().Izgara(kolon).Bosluk(6).Kucul(0);
            foreach (var b in HaritaBilgi.Hepsi) { string k = b.Anahtar; bool s = k == h; g.Ekle(Dugum.Sutun(Dugum.Res(b.Gorsel).Oran(1.5f), Dugum.Yaz(b.Ad, 15.5f, Tip.C7, "#eef1f3").Lh(1.1f).Ara(.3f).Tek().Ic(4, 7, 0, 7), Dugum.Yaz(Kisi(k) + " kişi", 12.5f, Tip.C7, "#aab2b8").Lh(1.12f).Ara(.3f).Tek().Ic(0, 7)).Ic(0, 0, 5, 0).Zemin(s ? "#33290f" : "#1d2327").Kenar(1, s ? "#e8b23a" : "rgba(255,255,255,.16)").Kose(4).Kirp().Tikla(() => sec(k)).Ad("oh_" + k)); }
            return g;
        }
        Dugum[] TurDugme(string h, string m, Action<string> sec)
        {
            var a = Dugum.Satir().Bosluk(6).Kucul(0); for (int i = 0; i < 3; i++) { string t = Turler[i] + (Bir(m) ? "1" : ""); a.Ekle(D(Oturum.TurunAdi(i), () => sec(t), Turler[i] == Kok1(m))); }
            return new[] { a, Dugum.Satir(D("3. Şahıs", () => sec(Kok1(m)), !Bir(m)), D("1. Şahıs", () => sec(Kok1(m) + "1"), Bir(m))).Bosluk(6).Kucul(0) };
        }

        // ---------------------------------------------------------------- odasızken
        Dugum[] Kapisi()
        {
            var sol = Dugum.Sutun(H("Oda kur"), Kartlar(hr, k => { hr = k; Yenile(); }, 4)).Ekle(TurDugme(hr, mod, m => { mod = m; Yenile(); })).Ekle(
                Dugum.Satir(Alan("sifre", sifre, "Şifre (istersen)", v => sifre = v, 12), Bot(bot, () => { bot = !bot; Yenile(); })).Bosluk(7).Kucul(0), Sari("ODAYI KUR", () => Iste(() => A.OzelOda.Kur(hr, mod, bot, sifre))).Etkin(!Mesgul).Saydam(Mesgul ? .55f : 1).Ad("kur")).Bosluk(7).Kaydir("kur");
            var L = Dugum.Sutun().Bosluk(5).Kaydir("odalar").Esne();
            if (liste == null) L.Ekle(Not("Odalar getiriliyor…")); else if (!A.Baglanti.Bagli) L.Ekle(Not("Özel oda için sunucuya bağlı olman gerekir.")); else if (liste.Length == 0) L.Ekle(Not("Şu an açık oda yok. İlk odayı sen kur."));
            else foreach (var x in liste) { var y = x; if (!Ag.Lobi.HaritaMi(y.Harita)) continue; L.Ekle(Satir(y.Kuran, HaritaBilgi.AdBul(y.Harita) + " · " + TurAd(y.Harita, y.Mod) + (y.Kilitli ? " · şifreli" : ""), y.Kisi + "/" + y.EnCok, () => { if (y.Kilitli) { no = y.No; Yenile(); Y.Uyari("Bu oda şifreli. Şifreyi yazıp GİR’e dokun."); } else Gir(y.No, ""); }).Ad("oda_" + y.No)); }
            var sag = Dugum.Sutun(H("Odaya gir"), Dugum.Satir(Alan("no", no, "Oda numarası", v => no = v, 6, GirisTuru.Sayi, _ => Gir(no, girSifre)), Alan("gsif", girSifre, "Şifre", v => girSifre = v, 12, GirisTuru.Yazi, _ => Gir(no, girSifre)), Sari("GİR", () => Gir(no, girSifre), 36, 15).Ad("gir")).Bosluk(7).Kucul(0),
                Dugum.Satir(H("Açık odalar"), new Dugum().Esne(), Gri("YENİLE", Listele, 28)).Diz(Hiza.Orta).Kucul(0), L).Bosluk(7);
            return new[] { Bas(Dugum.Yaz("ÖZEL ODA", 22, Tip.O7, "#eef1f3").Lh(1.05f).Tek()), Dugum.Satir(sol.Esne(1.25f), sag.Esne(1)).Diz(Hiza.Esnet).Bosluk(16).Ic(7, 0, 0, 0).Esne().BoyAz(0) };
        }
        static Dugum Satir(string ad, string alt, string sag, Action a) => Dugum.Satir(Dugum.Sutun(Dugum.Yaz(ad, 15.5f, Tip.C7, "#eef1f3").Lh(1.15f).Tek(), Dugum.Yaz(alt, 13, Tip.C6, "#aab2b8").Lh(1.15f).Tek()).Esne().Kucul(1), Dugum.Yaz(sag, 14.5f, Tip.C7, "#ffd97a").Lh(1.2f).Tek().Kucul(0)).Diz(Hiza.Orta).Bosluk(8).Ic(0, 10).BoyAz(42).Kucul(0).Zemin("#1d2327").Kenar(1, "rgba(255,255,255,.16)").Kose(4).Tikla(a);
        void Gir(string n, string s) { n = (n ?? "").Trim(); if (n.Length != 6) { Y.Uyari("Oda numarası 6 rakamdır"); return; } Iste(async () => { try { await A.OzelOda.Gir(n, s ?? ""); no = girSifre = ""; var q = Od; if (q != null && !Ag.Lobi.HaritaMi(q.Harita)) { await A.OzelOda.Ayril(); Y.Uyari(HaritaBilgi.AdBul(q.Harita) + " bu sürümde yok"); } } catch (AgHata h) when (h.Kod == "sifre") { no = n; Yenile(); throw; } }); }

        // ---------------------------------------------------------------- odanın içi
        Dugum[] Oda(OdaDurumu o)
        {
            bool s = Sahip, iki = o.Harita == "arena" || o.Harita == "ambar"; int en = o.TakimBoyu * o.TakimSayisi, tk = o.TakimSayisi;
            float solEn = Y.En - Y.GS - Y.GR - 24 - 290 - 16; int kolon = iki ? 2 : Math.Max(1, (int)((solEn - 3 + 7) / 157));
            var T = new Dugum().Izgara(kolon).Bosluk(7).Ic(0, 3, 0, 0); for (int t = 0; t < tk; t++) T.Ekle(Takim(o, t, iki));
            Dugum sag = Dugum.Sutun().Bosluk(7); if (s) sag.Ekle(Dugum.Satir(D("Çağır", () => { ayar = false; Yenile(); }, !ayar), D("Ayarlar", () => { ayar = true; Yenile(); }, ayar)).Bosluk(6).Kucul(0));
            if (s && ayar) sag.Ekle(H("Oda ayarları"), Dugum.Sutun(Kartlar(o.Harita, k => { if (k != o.Harita) Iste(() => A.OzelOda.Ayarla(harita: k)); }, 2)).Ekle(TurDugme(o.Harita, o.Mod, m => { if (m != o.Mod) Iste(() => A.OzelOda.Ayarla(mod: m)); })).Ekle(Dugum.Satir(Bot(o.Bot, () => Iste(() => A.OzelOda.Ayarla(bot: !o.Bot)))).Kucul(0),
                Dugum.Satir(Alan("sifre", sifre, "Şifre yok", v => sifre = v, 12), Gri(string.IsNullOrEmpty(o.Sifre) ? "ŞİFRE KOY" : "DEĞİŞTİR", () => Iste(async () => { await A.OzelOda.Ayarla(sifre: sifre); Y.Uyari(sifre.Trim().Length > 0 ? "Şifre değişti" : "Şifre kaldırıldı"); }), 36)).Bosluk(7).Kucul(0)).Bosluk(7).Kaydir("oayar").Esne());
            else sag.Ekle(H("Arkadaş çağır"), Cagir(o));
            sag.Ekle(Not(o.Macta ? "Odanın maçı sürüyor. Bitince yeniden başlatılabilir." : o.Basliyor ? "Maç açılıyor…" : s ? "Boş bir yere dokunup takımını değiştirebilirsin. Oyuncuya dokununca profil, devret ve odadan at çıkar. Maç başlayınca oda kapanır." : "Boş bir yere dokunup takımını seç. Maçı oda sahibi başlatır."));
            bool olmaz = o.Macta || o.Basliyor || Mesgul; sag.Ekle(Dugum.Satir(Gri("ODADAN AYRIL", () => Iste(A.OzelOda.Ayril), 42).Esne(), s ? Sari(o.Basliyor ? "AÇILIYOR…" : "BAŞLAT", () => O.HaritaHazirla(o.Harita, () => Iste(A.OzelOda.Baslat)), 42, 21).Esne(1.2f).Etkin(!olmaz).Saydam(olmaz ? .55f : 1).Ad("obasla") : null).Bosluk(7).Kucul(0));
            var bilgi = Dugum.Yaz(16, Tip.C6, "#c3cad0", Dugum.P(HaritaBilgi.AdBul(o.Harita) + " · " + TurAd(o.Harita, o.Mod) + " · "), Dugum.P(o.Oyuncular.Length + "/" + en, "#fff", 0, Tip.C7), Dugum.P(o.Kilitli ? s && !string.IsNullOrEmpty(o.Sifre) ? " · şifre " + o.Sifre : " · şifreli" : ""), Dugum.P(o.Bot ? "" : " · botsuz")).Lh(1.4f).Tek().Kucul(1);
            return new[] { Bas(Dugum.Satir(Dugum.Yaz("ODA", 22, Tip.O7, "#eef1f3").Lh(1.05f), Dugum.Satir(Dugum.Yaz(o.No, 21, Tip.O7, "#ffd97a").Lh(1).Ara(1.1f).Tek(), Dugum.Yaz("KOPYALA", 12, Tip.C6, "#fff").Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(8).Ic(0, 9).Boy(32).Zemin("rgba(232,178,58,.16)").Kenar(1, "rgba(232,178,58,.55)").Kose(4).Tikla(() => { Y.Cihaz.PanoYaz(o.No); Y.Uyari("Oda numarası kopyalandı"); })).Diz(Hiza.Orta).Bosluk(8).Kucul(0), bilgi),
                Dugum.Satir().Diz(Hiza.Esnet).Bosluk(16).Ic(7, 0, 0, 0).Esne().BoyAz(0).Tikla(menu.Length > 0 ? () => { menu = ""; Yenile(); } : (Action)null, true).Ekle(Dugum.Sutun(T).Kaydir("takimlar").Esne(), sag.En(290).Kucul(0)) };
        }
        /// <summary>Oyuncuya basınca çıkan seçenek: arkası boş, yalnız yazı.</summary>
        static Dugum Sc(string y, Action a, string renk = "#fff") => Dugum.Yaz(y, 18, Tip.C7, renk).Lh(1).Tek().YOrta().YGolge("0 1px 2px #000").Boy(36).Tikla(a).Ad(y);
        Dugum Takim(OdaDurumu o, int t, bool iki)
        {
            int n = 0; var d = Dugum.Sutun(); for (int y = 0; y < o.TakimBoyu; y++)
            {
                OdaOyuncusu u = null; foreach (var x in o.Oyuncular) if (x.Takim == t && x.Yer == y) u = x; int yy = y;
                if (u == null) { d.Ekle(Dugum.Satir(Dugum.Yaz(o.Bot && iki ? "Boş · bot" : "Boş yer", 15.5f, Tip.C7, "#eef1f3").Lh(1.2f).Ara(.3f).Tek()).Diz(Hiza.Orta).Ic(0, 8).Boy(32).Dis(4, 0, 0, 0).Kenar(1, "rgba(255,255,255,.24)").Kose(4).Saydam(.6f).Tikla(() => Iste(() => A.OzelOda.YerDegistir(t, yy))).Ad("yer_" + t + "_" + y)); continue; }
                n++; string g = u.Kisi.Gid; bool ben = g == O.Ben, al = Sahip && !ben;
                d.Ekle(Dugum.Satir(Oge.Bayrak(u.Kisi.Ulke, 11), Dugum.Yaz(u.Kisi.Ad, 15.5f, Tip.C6, "#eef1f3").Lh(1.2f).Ara(.3f).Tek().Kucul(1), g == o.Sahip ? Dugum.Yaz("SAHİBİ", 11.5f, Tip.C7, "#14100a").Lh(1.2f).Ara(.3f).Tek().Ic(1, 4).Kucul(0).Zemin("#ffcf4a").Kose(2) : null, !u.Bagli ? Dugum.Yaz("koptu", 12, Tip.C6, "#ff9a8f").Tek().Kucul(0) : u.Macta ? Dugum.Yaz("maçta", 12, Tip.C6, "#ffd97a").Tek().Kucul(0) : null, new Dugum().Esne(), Dugum.Sim("ok_ince", 11, "#c3cad0").Don(menu == g ? -90 : 90))
                    .Diz(Hiza.Orta).Bosluk(6).Ic(0, 8).Dis(4, 0, 0, 0).Boy(32).Zemin("rgba(255,255,255,.1)").Kenar(1, ben ? "rgba(255,217,122,.75)" : "rgba(255,255,255,.16)").Kose(4).Saydam(u.Bagli ? 1 : .55f).Tikla(() => { menu = menu == g ? "" : g; Yenile(); }).Ad("ou_" + g));
                // oda sahibi: profil, devret, odadan at; öbür oyuncular yalnız profil; kendi satırında odadan ayrıl
                if (menu == g) { bool sat = iki && Y.En - Y.GS - Y.GR >= 790; var m = (sat ? Dugum.Satir() : Dugum.Sutun()).Ekle(Sc("Profil", () => { menu = ""; Yenile(); O.ProfilAc(g); }), al ? Sc("Devret", () => { menu = ""; Iste(() => A.OzelOda.Devret(g)); }) : null, al ? Sc("Odadan at", () => { menu = ""; Iste(() => A.OzelOda.Cikar(g)); }, "#ff8a7e") : null, ben ? Sc("Ayrıl", () => { menu = ""; Iste(A.OzelOda.Ayril); }, "#ff8a7e") : null).Bosluk(4).Dis(4, 0, 0, 0); if (sat) foreach (var q in m.cocuk) q.Esne(); d.Ekle(m); }
            }
            string renk = iki ? t == 0 ? "#5b9cf0" : "#ea5b4d" : "rgba(255,255,255,.35)";
            return d.Ic(3, 6, 6, 6).Zemin("#1a1f23").KenarU(3, renk).Kose(0, 0, 4, 4).Kendi(Hiza.Bas).Basa(Dugum.Satir(Dugum.Yaz(iki ? t == 0 ? "Mavi Takım" : "Kızıl Takım" : (o.TakimBoyu > 1 ? "Takım " : "Yer ") + (t + 1), 15, Tip.C7, "#eef1f3").Lh(1.53f).Tek(), Dugum.Yaz(n + "/" + o.TakimBoyu, 15, Tip.C6, "#aab2b8").Lh(1.53f)).Dagit(Dagit.Arasi));
        }
        Dugum Cagir(OdaDurumu o)
        {
            var L = Dugum.Sutun().Bosluk(5).Kaydir("cagir").Esne(); int n = 0;
            foreach (var x in A.Arkadaslar.Liste)
            {
                string g = x.Key; var k = A.Arkadaslar.Kisi(g); if (k == null || !k.Cevrimici) continue; bool ic = false; foreach (var u in o.Oyuncular) if (u.Kisi.Gid == g) ic = true; if (ic) continue; n++; bool d = davetli.TryGetValue(g, out double t) && t > Y.Zaman; if (!d) davetli.Remove(g);
                L.Ekle(Satir(x.Value, k.Macta ? "Maçta" : "Çevrim içi", d ? "ÇAĞRILDI" : "ÇAĞIR", () => Iste(async () => { await A.OzelOda.DavetEt(g); davetli[g] = Y.Zaman + 15; Y.Uyari("Davet gönderildi"); })).Etkin(!d).Saydam(d ? .6f : 1).Ad("cagir_" + g));
            }
            if (n == 0) L.Ekle(Not("Çevrim içi arkadaşın yok. Oda numarasını söylersen numarayla da girebilirler.")); return L;
        }
    }
}
