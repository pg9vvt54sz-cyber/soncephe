using System;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    public enum KapiFormu { Yok, Kayit, Giris, Kurtar, Sunucu }

    /// <summary>Açılış, kayıt, giriş ve kurtarma kodu (web/kapi.js, kapi.css). Oturum onaylanmadan lobi açılmaz.</summary>
    public sealed class AcilisEkrani : OyunEkrani
    {
        const string SariYazi = "#f1c65c";
        KapiFormu form; string ad = "", sifre = "", sifre2 = "", kod = "", sunucu = "", mesaj = "", yanlis, odak, hataYazi, hataDugme; bool iyi, kosul, sunucuBekle, deniyor, agHatasi; Action hataIsi; int yeniden;
        readonly bool[] acik = new bool[2];
        /// <summary>Açılınca kendiliğinden bağlanmaz (oturum kapanınca kullanılır).</summary>
        internal bool bekle;
        public override Canli Giris => Canli.Yok;
        public override void Acildi() { ad = SonAd(); if (!bekle) Basla(); }
        public override void Geri() { if (form == KapiFormu.Kayit || form == KapiFormu.Kurtar || form == KapiFormu.Sunucu && A != null) Form(KapiFormu.Giris, ""); }
        string SonAd() => A == null ? "" : A.Hesap.SonAd;

        // ---------------------------------------------------------------- akış
        /// <summary>Sunucu → kayıtlı oturum → lobi. Oturum yoksa giriş formu.</summary>
        public async void Basla()
        {
            if (deniyor) return; if (A == null) { AdresYok(); return; }
            deniyor = true; form = KapiFormu.Yok; hataYazi = null; Yenile();
            try { if (A.Hesap.AnahtarVar) { await O.Dene(() => A.Surdur()); O.Girildi(); } else { await O.Dene(() => A.Hesap.SunucuDurumu()); Form(KapiFormu.Giris, ""); } }
            catch (AgHata h)
            {
                if (h.Durum == 401) Form(KapiFormu.Giris, h.Message);
                else { Hata(!Y.Cihaz.InternetVar ? "İnternet bağlantın yok" : h.Belirsiz ? "Sunucuya ulaşılamadı" : h.Message, "Tekrar Dene", null); agHatasi = h.Belirsiz; yeniden = 6; }
            }
            finally { deniyor = false; }
        }
        void AdresYok() { if (O.Uygulama.Gelistirme) Form(KapiFormu.Sunucu, O.Uygulama.Neden); else Hata(O.Uygulama.Neden.Length > 0 ? O.Uygulama.Neden : "Sunucu adresi ayarlı değil", "Tekrar Dene", null); }
        /// <summary>Bağlantı hatası çıktıysa arkada denemeye devam eder.</summary>
        public override void Saniye() { if (hataYazi != null && agHatasi && !deniyor && --yeniden <= 0) Basla(); }

        public void Hata(string yazi, string dugme, Action isi) { form = KapiFormu.Yok; agHatasi = false; hataYazi = yazi; hataDugme = dugme; hataIsi = isi ?? Basla; Yenile(); }
        public void Form(KapiFormu f, string yazi, bool iyi = false)
        {
            form = f; hataYazi = null; mesaj = yazi ?? ""; this.iyi = iyi; yanlis = null; sifre = sifre2 = kod = ""; acik[0] = acik[1] = false; if (f == KapiFormu.Kayit) ad = ""; else if (ad.Length == 0) ad = SonAd();
            if (f == KapiFormu.Sunucu) sunucu = O.Uygulama.Adres; Yenile();
        }
        void Yanlis(string alan, string t) { yanlis = alan; mesaj = t; iyi = false; Yenile(); }

        async void Gonder()
        {
            if (sunucuBekle) return; string a = ad.Trim();
            if (form == KapiFormu.Sunucu) { O.Uygulama.AdresYaz(sunucu); if (O.Istemci == null) Yanlis("sunucu", O.Uygulama.Neden); else Basla(); return; } if (A == null) { AdresYok(); return; }
            if (a.Length == 0) { Yanlis("ad", "Kullanıcı adını yaz"); return; }
            if (form == KapiFormu.Kayit)
            {
                if (!AdUygun(a)) { Yanlis("ad", "Kullanıcı adı 3-20 karakter olmalı: harf, rakam ve _ (Türkçe harf olmaz)"); return; }
                if (sifre.Length < 6) { Yanlis("sifre", "Şifre en az 6 karakter olmalı"); return; }
                if (sifre != sifre2) { Yanlis("sifre2", "Şifreler birbiriyle aynı değil"); return; }
                if (!kosul) { Yanlis(null, "Devam etmek için koşulları kabul etmelisin"); return; }
            }
            else if (form == KapiFormu.Giris) { if (sifre.Length == 0) { Yanlis("sifre", "Şifreni yaz"); return; } }
            else { if (kod.Trim().Length == 0) { Yanlis("kod", "Kurtarma kodunu yaz"); return; } if (sifre.Length < 6) { Yanlis("sifre", "Yeni şifre en az 6 karakter olmalı"); return; } }
            sunucuBekle = true; mesaj = ""; Yenile();
            try
            {
                var f = form; if (f == KapiFormu.Kayit) await A.Kayit(a, sifre, sifre2, true); else if (f == KapiFormu.Giris) await O.Dene(() => A.Giris(a, sifre), 2); else await A.Kurtar(a, kod.Trim(), sifre);
                sifre = sifre2 = kod = ""; O.Girildi();
            }
            catch (AgHata h)
            {
                string alan = h.Kod == "ad" || h.Kod == "sifre" || h.Kod == "sifre2" || h.Kod == "kod" ? h.Kod : h.Kod == "giris" ? "sifre" : null; Yanlis(alan, Hata(h));
                if (h.BanBitis > 0 && h.BanNeden.Length > 0) mesaj = h.Message;
            }
            finally { sunucuBekle = false; Yenile(); }
        }
        static bool AdUygun(string s) { if (s.Length < 3 || s.Length > 20) return false; foreach (char c in s) if (!(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c >= '0' && c <= '9' || c == '_')) return false; return true; }

        // ---------------------------------------------------------------- görünüş
        public override Dugum Ciz()
        {
            bool bas = form == KapiFormu.Yok; float yan = Math.Max(Y.GS + 26, Y.En * .05f), alt = Math.Max(Y.GA + 24, Y.Boy * .09f), k = bas ? 1.35f : 1;
            var d = Dugum.Sutun(
                Dugum.Res("yerel:acilis").Yer(new Olcu(0, -2), new Olcu(0, -2), new Olcu(0, -2), new Olcu(0, -2)).ResimYer(.5f, .4f),
                new Dugum().Dolu().Zemin(bas ? "linear-gradient(0deg,rgba(8,10,12,.86),rgba(8,10,12,.2) 45%,transparent)" : "linear-gradient(90deg,rgba(8,10,12,.35),rgba(8,10,12,.1) 38%,rgba(8,10,12,.78) 72%,rgba(8,10,12,.9)),linear-gradient(0deg,rgba(8,10,12,.75),transparent 40%)"),
                Dugum.Satir(Dugum.Res("yerel:amblem", Sigdir.Icer).Kare(54 * k).Kucul(0), Dugum.Yaz("SON CEPHE", 38 * k, Tip.O7, SariYazi).Lh(1).Ara(2.66f * k).Tek().YGolge("0 3px 22px rgba(0,0,0,.65)")).Diz(Hiza.Orta).Bosluk(14 * k).Mutlak(float.NaN, float.NaN, alt, yan))
                .Zemin("#0c0e10");
            if (hataYazi != null) d.Ekle(Dugum.Sutun(Dugum.Yaz(hataYazi, 12, Tip.B5, "#ffb4a4").Lh(1.45f).YOrta(),
                Dugum.Satir(Ince(hataDugme, hataIsi), O.Uygulama.Gelistirme ? Ince("Sunucuyu Değiştir", () => Form(KapiFormu.Sunucu, ""), true) : null).Bosluk(8).Ortala().Dis(12, 0, 0, 0))
                .Mutlak(float.NaN, Math.Max(Y.GR + 26, Y.En * .05f), alt, float.NaN).En(Math.Min(300, Y.En * .36f))); // sağda: ortada olunca geniş ekranda oyunun adının üstüne biniyordu
            if (form != KapiFormu.Yok) d.Ekle(FormCiz());
            return d;
        }
        Dugum FormCiz()
        {
            bool dar = Y.Boy <= 340; var d = Dugum.Sutun().Dagit(Dagit.Orta).Mutlak(0, Math.Max(Y.GR + 18, Y.En * .055f), 0).En(Math.Min(318, Y.En * .46f)).Canlandir(Canli.SagdanGel, .35f).Anahtar("f" + form);
            string b = form == KapiFormu.Kayit ? "Hesap oluştur" : form == KapiFormu.Giris ? "Giriş yap" : form == KapiFormu.Kurtar ? "Kurtarma koduyla yeni şifre" : "Oyun sunucusu";
            d.Ekle(Dugum.Yaz(b, dar ? 18 : 21, Tip.C7, "#fff").Lh(1.1f).Ara(.6f).Dis(0, 0, dar ? 6 : 14, 0));
            string dg, bk;
            switch (form)
            {
                case KapiFormu.Kayit:
                    d.Ekle(Alan("ad", "Kullanıcı adı", ad, v => ad = v, 20), Alan("sifre", "Şifre (en az 6 karakter)", sifre, v => sifre = v, 72, 0), Alan("sifre2", "Şifre tekrar", sifre2, v => sifre2 = v, 72, 1),
                        Dugum.Satir(new Dugum().Kare(17).Kucul(0).Kose(2).Zemin(kosul ? "#d9a62e" : "#fff").Kenar(kosul ? 0 : 1, "#767676").Ortala().Ekle(kosul ? Dugum.Sim("onay", 15, "#22262b") : null).Dis(0, 5, 0, 0), Baglanti("Kullanım koşullarını", () => Y.Ac(new MetinEkrani { kosul = true }), 11.5f), Yz("ve", 11.5f, "#c3c9cf"), Baglanti("gizlilik politikasını", () => Y.Ac(new MetinEkrani()), 11.5f), Yz("kabul ediyorum", 11.5f, "#c3c9cf"))
                            .Diz(Hiza.Orta).Bosluk(3).Ic(4, 0, 10, 0).Ad("kosul").Tikla(() => { kosul = !kosul; mesaj = ""; Yenile(); }));
                    dg = "Kayıt Ol"; bk = "Hesap açılıyor"; break;
                case KapiFormu.Giris: d.Ekle(Alan("ad", "Kullanıcı adı veya oyuncu ID", ad, v => ad = v, 20), Alan("sifre", "Şifre", sifre, v => sifre = v, 72, 0)); dg = "Giriş Yap"; bk = "Giriş yapılıyor"; break;
                case KapiFormu.Kurtar: d.Ekle(Alan("ad", "Kullanıcı adı veya oyuncu ID", ad, v => ad = v, 20), Alan("kod", "Kurtarma kodu", kod, v => kod = v, 24), Alan("sifre", "Yeni şifre (en az 6 karakter)", sifre, v => sifre = v, 72, 0)); dg = "Şifreyi Yenile"; bk = "Yenileniyor"; break;
                default: d.Ekle(Dugum.Yaz("Geliştirme yapısı: denenecek sunucunun adresini yaz (ör. wss://alan.adi:8444/ws). Boş bırakılırsa kayıtlı ayar kullanılır.", 12, Tip.B5, "#c3c9cf").Lh(1.45f).Dis(0, 0, 10, 0), Alan("sunucu", "wss://alan.adi:8444/ws", sunucu, v => sunucu = v, 90)); dg = "Bağlan"; bk = "Bağlanılıyor"; break;
            }
            d.Ekle((sunucuBekle ? Dugum.Satir(Dugum.Sim("halka", 14, "#1a1306").Canlandir(Canli.Don, .7f), Dugum.Yaz(bk, 15, Tip.C7, "#1a1306").Lh(1).Ara(.45f).Tek()).Bosluk(8) : Dugum.Satir(Dugum.Yaz(dg, 15, Tip.C7, "#1a1306").Lh(1).Ara(.45f).Tek())).Ortala().Boy(dar ? 32 : 36).Kose(3).Zemin(sunucuBekle ? "#a68543" : "#e2ad36").Ad("gonder").Tikla(Gonder),
                Yz(mesaj, 12, iyi ? "#b9e3a0" : "#ffb4a4").Lh(1.45f).BoyAz(17).Dis(7, 0, 0, 0));
            var a = Dugum.Satir().Dagit(Dagit.Arasi).Bosluk(10).Dis(10, 0, 0, 0);
            if (form == KapiFormu.Kayit) a.Ekle(Dugum.Satir(Yz("Zaten hesabın var mı?"), Baglanti("Giriş Yap", () => Form(KapiFormu.Giris, ""))).Bosluk(3));
            else if (form == KapiFormu.Giris) a.Ekle(Dugum.Satir(Yz("Hesabın yok mu?"), Baglanti("Kayıt Ol", () => Form(KapiFormu.Kayit, ""))).Bosluk(3), Baglanti("Şifremi unuttum", () => Form(KapiFormu.Kurtar, "")));
            else if (form == KapiFormu.Kurtar) a.Ekle(Yz("Kodu Ayarlar › Hesap bölümünde oluşturmuş olmalısın.").Kucul(1), Baglanti("Geri", () => Form(KapiFormu.Giris, ""))).Bosluk(3);
            d.Ekle(a); if (O.Uygulama.Gelistirme && form != KapiFormu.Sunucu) d.Ekle(Dugum.Satir(Yz("Sunucu: " + O.Uygulama.Adres, 10.5f, "rgba(185,192,199,.7)").Tek().Kucul(1), Baglanti("Değiştir", () => Form(KapiFormu.Sunucu, ""), 10.5f)).Bosluk(8).Dis(10, 0, 0, 0));
            return d;
        }
        static Dugum Yz(string s, float boy = 12, string renk = "#b9c0c7") => Dugum.Yaz(s, boy, Tip.B5, renk).Lh(1.45f).Kucul(0);
        static Dugum Baglanti(string s, Action a, float boy = 12) => Dugum.Yaz(s, boy, Tip.B5, SariYazi).Lh(1.45f).Kucul(0).Tikla(a);
        static Dugum Ince(string s, Action a, bool bos = false) => Dugum.Yaz(s, 14, Tip.C7, bos ? "#fff" : "#1a1306").Ara(.42f).Tek().YOrta().Boy(32).Ic(0, 18).Kose(3).Zemin(bos ? "rgba(255,255,255,.12)" : "#e2ad36").Tikla(a);
        Dugum Alan(string id, string yer, string deger, Action<string> yaz, int enCok, int goz = -1)
        {
            bool dar = Y.Boy <= 340; float h = dar ? 32 : 36; bool f = odak == id, gizli = goz >= 0 && !acik[goz];
            var d = new Dugum
            {
                giris = new GirisAlani
                {
                    deger = deger, yer = yer, enCok = enCok, tur = gizli ? GirisTuru.Sifre : GirisTuru.Yazi, boy = 14, tip = Tip.B5, yerRenk = "#a6adb5", gonder = _ => Gonder(),
                    degisti = v => { yaz(v); if (yanlis == id || mesaj.Length > 0) { yanlis = null; mesaj = ""; Yenile(); } }, odak = o => { odak = o ? id : odak == id ? null : odak; Yenile(); }
                }
            }.Ad(id).Boy(h).Ic(0, goz >= 0 ? 38 : 12, 0, 12).Kose(3, 3, 0, 0).Zemin(f ? "rgba(255,255,255,.15)" : "rgba(255,255,255,.09)").KenarA(1, yanlis == id ? "#ff7c62" : f ? SariYazi : "rgba(255,255,255,.28)");
            var k = new Dugum().Dis(0, 0, dar ? 8 : 18, 0).Ekle(d);
            if (goz >= 0) k.Ekle(Dugum.Satir(Dugum.Sim(gizli ? "goz_kapali" : "goz", 18, gizli ? "#aeb5bd" : SariYazi)).Ortala().En(38).Boy(h).Mutlak(0, 0).Ad(id + "Goz").Tikla(() => { acik[goz] = !acik[goz]; Yenile(); }));
            return k;
        }
    }
}
