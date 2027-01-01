using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    public enum KapiFormu { Yok, Kayit, Giris, Kurtar, Sunucu }

    /// <summary>Açılış, kayıt, giriş ve kurtarma kodu (web/kapi.js, kapi.css). Oturum onaylanmadan lobi açılmaz.</summary>
    public sealed class AcilisEkrani : TasarimEkrani
    {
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

        // ---------------------------------------------------------------- görünüş (tasarım: asker ve köpek solda, oyunun adı sol altta, form sağdaki panoda)
        public override Dugum Ciz()
        {
            Olc(); float yan = Math.Max(olcu.Sol / u + 8, 65), alt = Math.Max(Y.GA / u + 4, 48);
            var d = new Dugum().Dolu().Zemin("#0c0e10").Ekle(Dugum.Res("yerel:acilis").Dolu()); if (form == KapiFormu.Yok && hataYazi == null) return d; // oyuna girerken yalnız görsel (tasarım)
            d.Ekle(Dugum.Satir(Dugum.Res("yerel:logo", Sigdir.Icer).En(252 * u).Boy(143 * u).Kucul(0), Dugum.Yaz("SON CEPHE", 121 * u, Tip.C7, Krem).Italik().Lh(1).Tek().YGolge("0 3px 12px rgba(0,0,0,.7)").Dis(0, 0, 0, 2 * u)).Diz(Hiza.Orta).Boy(137 * u).Mutlak(float.NaN, float.NaN, alt * u, yan * u));
            if (hataYazi != null) d.Ekle(Kart(Dugum.Yaz(hataYazi, 31 * u, Tip.C6, "#ffb4a4").Lh(1.4f).YOrta().Dis(6 * u, 0, 26 * u, 0), AnaDugme(hataDugme, null, 48, hataIsi).Boy(98 * u).Dis(0, -6 * u), O.Uygulama.Gelistirme ? Dugum.Satir(Baglanti("Sunucuyu Değiştir", () => Form(KapiFormu.Sunucu, ""))).Ortala().Dis(20 * u, 0, 0, 0) : null));
            if (form != KapiFormu.Yok) d.Ekle(FormCiz()); return d;
        }
        /// <summary>Sağdaki pano: boyu içeriği kadardır, ekranda dikey ortadadır.</summary>
        Dugum Kart(params Dugum[] ic)
        {
            float w = 645; var p = Pano().En(w * u).Ic(36 * u, 41 * u, 38 * u, 41 * u).Ekle(ic); float sag = Math.Max(olcu.Sag / u + 19, W * .048f);
            return Dugum.Sutun(p).Dagit(Dagit.Orta).Mutlak(Y.GU, sag * u, Math.Max(Y.GA, 30 * u)).En(w * u).Canlandir(Canli.SagdanGel, .35f).Anahtar("f" + form + (hataYazi != null));
        }
        Dugum FormCiz()
        {
            bool kayit = form == KapiFormu.Kayit, kurtar = form == KapiFormu.Kurtar, dar = kayit || kurtar; var L = new List<Dugum>();
            string b = kayit ? "Kayıt Ol" : form == KapiFormu.Giris ? "Giriş Yap" : kurtar ? "Yeni Şifre" : "Oyun Sunucusu", dg, bk;
            L.Add(new Dugum().Boy((dar ? 92 : 104) * u).Dis(0, 0, (dar ? 22 : 16) * u, 0).Ekle(Dugum.Yaz(b, 66 * u, Tip.C7, Krem).Italik().Lh(1.05f).Tek().YOrta().YGolge(G2), AltCizgi(208, 208, dar ? 2 : 12)));
            switch (form)
            {
                case KapiFormu.Kayit:
                    L.Add(Alan("ad", "Kullanıcı adı", ad, v => ad = v, 20)); L.Add(Alan("sifre", "Şifre (en az 6 karakter)", sifre, v => sifre = v, 72, 0)); L.Add(Alan("sifre2", "Şifre tekrar", sifre2, v => sifre2 = v, 72, 1));
                    L.Add(Dugum.Satir(new Dugum().Kare(32 * u).Kucul(0).Kose(5 * u).Zemin(kosul ? SariZemin : Cam).Kenar(1.3f, kosul ? "#ffd277" : Ince).Ortala().Ekle(kosul ? Dugum.Sim("onay", 24 * u, "#1a1206") : null).Dis(0, 8 * u, 0, 0), Baglanti("Kullanım koşullarını", () => Y.Ac(new MetinEkrani { kosul = true }), 25), Yz("ve", 25), Baglanti("gizlilik politikasını", () => Y.Ac(new MetinEkrani()), 25), Yz("kabul ediyorum", 25))
                        .Diz(Hiza.Orta).Bosluk(5 * u).Boy(44 * u).Kucul(0).Ad("kosul").Tikla(() => { kosul = !kosul; mesaj = ""; Yenile(); }));
                    dg = "KAYIT OL"; bk = "HESAP AÇILIYOR"; break;
                case KapiFormu.Giris: L.Add(Alan("ad", "Kullanıcı adı veya oyuncu ID", ad, v => ad = v, 20)); L.Add(Alan("sifre", "Şifre", sifre, v => sifre = v, 72, 0)); dg = "GİRİŞ YAP"; bk = "GİRİLİYOR"; break;
                case KapiFormu.Kurtar: L.Add(Alan("ad", "Kullanıcı adı veya oyuncu ID", ad, v => ad = v, 20)); L.Add(Alan("kod", "Kurtarma kodu", kod, v => kod = v, 24)); L.Add(Alan("sifre", "Yeni şifre (en az 6 karakter)", sifre, v => sifre = v, 72, 0)); dg = "YENİLE"; bk = "YENİLENİYOR"; break;
                default: L.Add(Yz("Geliştirme yapısı: denenecek sunucunun adresini yaz (ör. wss://alan.adi:8444/ws). Boş bırakılırsa kayıtlı ayar kullanılır.", 25).Lh(1.35f).Dis(0, 0, 18 * u, 0)); L.Add(Alan("sunucu", "wss://alan.adi:8444/ws", sunucu, v => sunucu = v, 90)); dg = "BAĞLAN"; bk = "BAĞLANIYOR"; break;
            }
            // uyarı ve "Şifremi unuttum" aynı satırdadır
            bool giris = form == KapiFormu.Giris; L.Add(Dugum.Satir(Dugum.Yaz(mesaj, 25 * u, Tip.C6, iyi ? "#b9e3a0" : "#ff9a84").Lh(1.25f).Esne(), giris ? Baglanti("Şifremi unuttum", () => Form(KapiFormu.Kurtar, ""), 28).Lh(1.1f).Ic(3 * u, 4 * u, 8 * u, 20 * u) : null).Bosluk(14 * u).BoyAz((giris ? 62 : 14) * u).Dis(giris ? -6 * u : 0, 0, (mesaj.Length > 0 && !giris ? 10 : 0) * u, 0));
            L.Add(AnaDugme(sunucuBekle ? bk : dg, "lb_cift", 64, Gonder, sunucuBekle).Boy((dar ? 100 : 111) * u).Dis(0, -7 * u).Ad("gonder"));
            Dugum Son(string y, string bg, Action a) => Dugum.Satir(Yz(y, 30), Baglanti(bg, a, 32).Ic(8 * u, 6 * u)).Diz(Hiza.Orta).Dagit(Dagit.Orta).Bosluk(5 * u).Dis((dar ? 16 : 30) * u, 0, 0, 0);
            if (kayit) L.Add(Son("Zaten hesabın var mı?", "Giriş Yap", () => Form(KapiFormu.Giris, ""))); else if (giris) L.Add(Son("Hesabın yok mu?", "Kayıt Ol", () => Form(KapiFormu.Kayit, "")));
            else if (kurtar) { L.Add(Yz("Kodu Ayarlar › Hesap bölümünde oluşturmuş olmalısın.", 24).YOrta().Dis(18 * u, 0, 0, 0)); L.Add(Dugum.Satir(Baglanti("Geri", () => Form(KapiFormu.Giris, ""), 32).Ic(6 * u, 20 * u)).Ortala()); }
            if (O.Uygulama.Gelistirme && form != KapiFormu.Sunucu) L.Add(Dugum.Satir(Yz("Sunucu: " + O.Uygulama.Adres, 20).Tek().Kucul(1), Baglanti("Değiştir", () => Form(KapiFormu.Sunucu, ""), 20)).Ortala().Bosluk(8).Mutlak(float.NaN, 41 * u, 8 * u, 41 * u));
            return Kart(L.ToArray());
        }
        Dugum Yz(string s, float boy) => Dugum.Yaz(s, boy * u, Tip.C6, Krem).Lh(1.3f).Ara(.1f).Kucul(0);
        Dugum Baglanti(string s, Action a, float boy = 30) => Dugum.Yaz(s, boy * u, boy >= 32 ? Tip.C7 : Tip.C6, boy >= 32 ? "#ff9d1e" : "#ffc45a").Lh(1.3f).Ara(.1f).Kucul(0).Tek().Tikla(a);
        Dugum Alan(string id, string yer, string deger, Action<string> yaz, int enCok, int goz = -1)
        {
            bool gizli = goz >= 0 && !acik[goz], kisa = form != KapiFormu.Giris; float h = kisa ? 63 : 70;
            var g = new GirisAlani { deger = deger, yer = yer, enCok = enCok, tur = gizli ? GirisTuru.Sifre : GirisTuru.Yazi, gonder = _ => Gonder(), degisti = v => { yaz(v); if (yanlis == id || mesaj.Length > 0) { yanlis = null; mesaj = ""; Yenile(); } }, odak = o => { odak = o ? id : odak == id ? null : odak; Yenile(); } };
            return AlanKutu(g, id, id == "ad" ? "tas_kisi" : id == "sunucu" ? "so_glb" : "tas_kilit", h, odak == id, yanlis == id, goz < 0 ? null : Dugum.Satir(Dugum.Sim(gizli ? "goz_kapali" : "goz", 42 * u, gizli ? "#c6ccca" : Sari)).Ortala().En(Math.Max(38, 84 * u)).Mutlak(0, 0, 0).Ad(id + "Goz").Tikla(() => { acik[goz] = !acik[goz]; Yenile(); }), 31, goz < 0 ? 0 : 76)
                .Dis(0, 0, (kisa ? 15 : 28) * u, 0);
        }
    }
}
