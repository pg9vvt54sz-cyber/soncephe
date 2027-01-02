using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Lobide soldan açılan panel (web/sosyal.js). İki dar görünüm: arkadaş sayfası (Arkadaşlar, En Son, Klan; üstte bildirim, ekleme ve işlemler)
    /// ve mesaj penceresi (Global, Mesaj: yazışılan kişiler, dokununca yazışma).
    /// </summary>
    public sealed class SosyalEkrani : OyunEkrani
    {
        static readonly string[] Hizli = { "Takım olalım mı?", "Hazırım", "Bekle, geliyorum", "Maça giriyoruz", "İyi oyundu" }, Yuzler = { "👍", "😂", "🔥", "❤️", "😎", "🎯", "💪", "🙏" };
        const string Soluk = "#a5a5a0";
        string tab = "ark", mod, kanal = "global", yazi = "", aranan = "", araMesaj = "", acikKisi; bool msj, menu, ara, emo, ariyor; long acikIleti = -1; OyuncuOzet bulunan; double sonListe; string dipKanal;
        readonly List<LobiKisi> gelen = new List<LobiKisi>(); readonly List<SohbetIletisi> gun = new List<SohbetIletisi>();

        public override bool Kaplar => false; public override int Kat => 40; public override Canli Giris => Canli.SoldanGel;
        public override Konu Konular => Konu.Arkadas | Konu.Sohbet | Konu.Lobi | Konu.Klan | Konu.Hesap | Konu.Baglanti;

        /// <summary>"ark", "son", "ajs", "ist" ya da yazışma: "global", "" (kişi listesi), arkadaş numarası.</summary>
        public void Sekme(string t) { if (t == "msj") { KanalAc(""); return; } Birak(); msj = false; tab = t; Temizle(); if (t == "son") ListeAl(); if (t == "ajs") Is(() => A.Klan.Yenile()); }
        public void KanalAc(string k) { msj = true; tab = "msj"; kanal = k ?? ""; Temizle(); yazi = ""; dipKanal = null; if (kanal.Length > 0) A.Sohbet.KanalAc(kanal); else A.Sohbet.KanalKapat(); }
        void Birak() { if (A != null) A.Sohbet.KanalKapat(); }
        void Temizle() { mod = null; menu = ara = emo = false; acikKisi = null; acikIleti = -1; kayma.Remove("soL"); Yenile(); }
        public override void Acildi() { Y.UyariYeri = 70; if (tab == "msj" && kanal.Length > 0) A.Sohbet.KanalAc(kanal); if (!A.Sohbet.Hazir) Is(() => A.Sohbet.Yenile()); else ListeAl(); }
        public override void Kapandi() { Y.UyariYeri = 50; Birak(); }
        void ListeAl() { sonListe = Y.Zaman; if (A.Baglanti.Bagli) Is(() => A.Sohbet.ListeYenile(), _ => { }); }
        // açık listede kişi odaya girince düğme kendiliğinden değişsin
        public override void Saniye() { if (Y.Zaman - sonListe > 6) { sonListe = Y.Zaman; if (tab == "son") ListeAl(); else if (!(msj && kanal == "global")) Yenile(); } }
        public override void Geri() { if (menu || ara || emo) { menu = ara = emo = false; Yenile(); } else if (mod != null) { mod = null; Yenile(); } else if (msj && kanal.Length > 0 && kanal != "global") KanalAc(""); else Kapat(); }

        // ---------------------------------------------------------------- kişinin durumu
        List<string> Sabitler => O.Ayar.Liste("sabit");
        /// <summary>(yazı, 0 çevrimdışı · 1 boşta · 2 meşgul)</summary>
        (string, int) Durum(string g)
        {
            var p = A.Arkadaslar.Kisi(g); if (p == null || !p.Cevrimici) return ("Çevrim dışı", 0);
            if (p.MacMod != null) { int d = (int)Math.Max(0, (A.Baglanti.SunucuSaati - p.MacBaslangic) / 60000); return (p.MacBaslangic > 0 ? d < 1 ? "Maça yeni girdi" : d + " dk’dır maçta" : "Maçta", 2); }
            if (p.Macta && !p.Izliyor) return ("Maçta", 2); if (p.Eslesiyor) return ($"Eşleşiyor {Math.Max(1, p.TakimBoyu)}/4", 2); if (p.Izliyor) return ("Maç izliyor", 1); if (p.TakimBoyu > 1) return ($"Takımda {p.TakimBoyu}/4", 2); return ("Çevrim içi", 1);
        }
        string AdBul(string g) { var k = A.Arkadaslar.Kisi(g); if (k != null) return k.Ad; if (A.Arkadaslar.Liste.TryGetValue(g, out var s)) return s; return A.Sohbet.Ozel.TryGetValue(g, out var o) ? o.Ad : "Oyuncu"; }
        TakimDaveti Cagri(string g) { foreach (var d in A.Lobi.Davetler) if (d.Gid == g && d.Takim != A.Lobi.TakimKodu) return d; return null; }
        bool Uye(string g) { foreach (var u in A.Lobi.Uyeler) if (u.Gid == g) return true; return false; }

        // ---------------------------------------------------------------- işlemler
        void Davet(string g) => Is(async () => { await A.Lobi.DavetEt(g); O.davetli[g] = Y.Zaman; Y.Uyari("Takım daveti gönderildi"); });
        void Katilma(string g) => Is(async () => { await A.Lobi.KatilmaIste(g); O.katilma[g] = Y.Zaman; Y.Uyari("Katılma isteği takım liderine gönderildi"); });
        void Engelle(string g) => Is(async () => { await A.Sohbet.Engelle(g); if (kanal == g) KanalAc("global"); acikKisi = null; Y.Uyari("Engellendi · mesaj, davet ve istek gönderemez"); });
        void EngelKaldir(string g) => Is(async () => { await A.Sohbet.EngelKaldir(g); Y.Uyari("Engel kaldırıldı"); await A.Sohbet.Yenile(); });
        void Iste(string g, string ad) { A.Arkadaslar.IstekYolla(g, ad); acikIleti = -1; Yenile(); }
        void Sabitle(string g) { var l = Sabitler; if (!l.Remove(g)) { l.Insert(0, g); if (l.Count > 20) l.RemoveRange(20, l.Count - 20); } O.Ayar.Yaz("sabit", l); Yenile(); }
        async void Ara()
        {
            string v = aranan.Trim(); if (v.Length == 0 || ariyor) return; bulunan = null; araMesaj = ""; if (v == O.Ben || string.Equals(v, A.Hesap.Bilgi.Ad, StringComparison.OrdinalIgnoreCase)) { araMesaj = "Bu senin ID’n."; Yenile(); return; }
            if (!A.Baglanti.Bagli) { araMesaj = "Arama için çevrim içi bağlantı gerekiyor."; Yenile(); return; }
            ariyor = true; araMesaj = "Aranıyor…"; Yenile(); try { bulunan = await A.Arkadaslar.Bul(v); araMesaj = bulunan == null ? "Oyuncu bulunamadı" : ""; } catch (AgHata h) { araMesaj = Hata(h); } finally { ariyor = false; Yenile(); }
        }
        string sonGiden; double sonGidenZ = -9;
        async void Gonder(string t)
        {
            t = (t ?? "").Trim(); if (t.Length == 0 || kanal.Length == 0) return; string k = kanal; yazi = ""; emo = false; Yenile(); if (sonGiden == k + "|" + t && Y.Zaman - sonGidenZ < 1) return; sonGiden = k + "|" + t; sonGidenZ = Y.Zaman; // aynı yazı aynı anda iki kez gitmez
            try { if (k == "global") await A.Sohbet.GenelYaz(t); else await A.Sohbet.OzelYaz(k, t); } catch (AgHata h) { Y.Uyari(Hata(h)); if (yazi.Length == 0 && kanal == k) { yazi = t; Yenile(); } }
        }
        void YazismaSil(string g) => Y.Onayla(g == null ? "Bütün özel mesajların silinsin mi?" : AdBul(g) + " ile yazışman silinsin mi?", "SİL", async () => { if (g == null) await A.Sohbet.HepsiniSil(); else await A.Sohbet.YazismaSil(g); if (kanal != "global") KanalAc(""); });

        // ---------------------------------------------------------------- çizim (tasarım pikseli: 1122 × 1402'lik panel görseli)
        const float PBoy = 1314, PEn = 1055, KenarR = 48; const string Yesil = "#9df04a", Acik = "#63e57f", Mesgul_ = "#ffd23e", Ayr = "rgba(217,200,170,.6)", Kutucuk = "rgba(255,255,255,.1)";
        /// <summary>v: panel pikselinin ekrandaki boyu. Panel lobideki profil kısmından global mesaj satırının altına kadar uzanır.</summary>
        float v, pEn, pBoy, pUst, pSol; LobiOlcu olcu;
        void Olc() { olcu = new LobiOlcu(Y); pUst = Y.GU + 84 * olcu.K; pBoy = Y.Boy - pUst - Math.Max(30 * olcu.K, Y.GA * .5f); v = Math.Min(.42f, pBoy / PBoy); pEn = PEn * v; pSol = olcu.Sol; }
        Dugum T(string s, float boy, string renk = Krem, Tip tip = Tip.C7) => Dugum.Yaz(s, boy * v, tip, renk).Lh(1.12f).Ara(.1f).Tek();
        Dugum Cizgi() => new Dugum().Boy(1).Kucul(0).Zemin("linear-gradient(90deg,rgba(217,200,170,.15),rgba(217,200,170,.75) 12%,rgba(217,200,170,.75) 92%,rgba(217,200,170,.2))");
        static Func<float, float, float[]> Kesik(float a) => (w, h) => new[] { a, 0, w - a, 0, w, a, w, h - a, w - a, h, a, h, 0, h - a, 0, a };
        const string Krem = TasarimEkrani.Krem, Cerceve = "#e9b765";
        Dugum Simge_(string sim, float b, Action a, string ad, string renk = Krem, int n = 0) => Dugum.Satir(Dugum.Sim(sim, b * v, renk), n > 0 ? Oge.Isaret(n, 10).Mutlak(2, 0) : null).Ortala().En(Math.Max(34, 112 * v)).Boy(Math.Max(34, 110 * v)).Kucul(0).Tikla(a).Ad(ad);

        public override Dugum Ciz()
        {
            if (A == null) return new Dugum(); Olc(); gelen.Clear(); A.Arkadaslar.GelenIstekler(gelen); bool yaz = msj && kanal.Length > 0, kisi = yaz && kanal != "global";
            var ic = Dugum.Sutun(kisi ? KisiBasligi() : Baslik(), Sekmeler()).Mutlak(0, 0, 0, 0).Ic(0, 42 * v, 30 * v, 46 * v); if (ara) ic.Ekle(Arama()); ic.Ekle(Govde()); if (yaz) { if (emo) ic.Ekle(HizliSatir()); ic.Ekle(YaziSatiri()); }
            if (mod != null) ic.Ekle(Dugum.Satir(Dug("BİTTİ", () => { mod = null; Yenile(); }, "bitti", true).Esne()).Ic(16 * v, 0, 0, 0).Kucul(0)); if (menu) ic.Ekle(Menu());
            float ce = Math.Max(1.3f, 6.5f * v); var k = Kesik(KenarR * v); var p = new Dugum().Mutlak(pUst, float.NaN, float.NaN, pSol).En(pEn).Boy(pBoy).Tikla(() => { if (menu) { menu = false; Yenile(); } }, true).Ekle(new Dugum().Dolu().Zemin("linear-gradient(#020f15,#031419)").Cokgen(k),
                msj ? Dugum.Res("Arayuz/Lobi/tas_mesaj", Sigdir.Doldur).Boy(490 * v).Mutlak(float.NaN, 9 * v, 198 * v, 9 * v) : null, new Dugum().Dolu().Kenar(ce, Cerceve).Golge("0 0 8px rgba(255,170,70,.35)").Cokgen(k));
            // sağ kenardaki kapatma çıkıntısı panoyla bütündür: çerçevenin o parçası örtülür
            float cb = 195 * v, cw = 42 * v; var cik = new Dugum().En(Math.Max(cw, 16)).Boy(Math.Max(cb, 56)).Yer(new Olcu(0, 49), default, default, pEn - ce).Otele(0, -50).Ekle(new Dugum().Dolu().Zemin("#03141a").Kenar(ce, Cerceve).Cokgen((w, h) => new[] { 0, 0, w, w, w, h - w, 0, h }), new Dugum().En(ce * 1.25f).Mutlak(ce * 1.4f, float.NaN, ce * 1.4f, -ce * .1f).Zemin("#03141a"));
            p.Ekle(cik, ic, Dugum.Satir(Dugum.Sim("so_sol", 52 * v, Krem)).Ortala().En(Math.Max(30, 84 * v)).Boy(Math.Max(60, 195 * v)).Yer(new Olcu(0, 49), default, default, pEn - 38 * v).Otele(0, -50).Tikla(Kapat).Ad("kapa"));
            return new Dugum().Dolu().Ekle(new Dugum().Dolu().Tikla(Kapat, true).Ad("disari"), p);
        }

        Dugum Baslik()
        {
            string b = mod == "eng" ? "Engellenenler" : msj ? "Mesajlar" : tab == "ist" ? "Bildirimler" : mod == "sil" ? "Silinecekler" : mod == "sabit" ? "Sabitle" : "Arkadaşlar";
            var d = Dugum.Satir(Dugum.Satir(Dugum.Sim(msj ? "so_msj" : "sos_defter", 76 * v, Krem), T(b, 62)).Diz(Hiza.Orta).Bosluk(28 * v).Esne().EnAz(0).Ic(0, 0, 0, 30 * v)).Diz(Hiza.Orta).Boy(128 * v).Kucul(0);
            if (!msj) d.Ekle(Simge_("so_zil", 70, () => Sekme(tab == "ist" ? "ark" : "ist"), "bil", gelen.Count > 0 || tab == "ist" ? TasarimEkrani.Sari : Krem, gelen.Count), Simge_("so_ist", 78, () => { bool a = !ara; if (tab == "ist") tab = "ark"; Temizle(); ara = a; aranan = ""; araMesaj = ""; bulunan = null; }, "ekle", ara ? TasarimEkrani.Sari : Krem), Simge_("so_kis", 78, () => { menu = !menu; ara = false; Yenile(); }, "menu", menu ? TasarimEkrani.Sari : Krem));
            return d.Ekle(Simge_("carpi", 66, Kapat, "kapat"));
        }
        /// <summary>Arkadaşlar · En Son · Klan ya da Global · Mesaj; seçili olanın altı parlak sarıdır.</summary>
        Dugum Sekmeler()
        {
            string sec = mod == "eng" ? "" : msj ? kanal == "global" ? "glb" : "msj" : tab; var d = Dugum.Satir().Diz(Hiza.Esnet).Boy(136 * v).Kucul(0);
            Dugum S(string k, string ad, Action a, string sim = null, int n = 0)
            {
                bool s = k == sec; return new Dugum().Esne().EnAz(0).Tikla(a).Ad("t:" + k).Ekle(Dugum.Satir(sim != null ? Dugum.Sim(sim, 72 * v, s ? "#ffc52e" : Krem) : null, T(ad, 53).Lh(1), n > 0 ? Oge.Isaret(n) : null).Ortala().Bosluk(24 * v).Mutlak(10 * v, 0, 20 * v, 0),
                    s ? new Dugum().Boy(Math.Max(2.4f, 13 * v)).Mutlak(float.NaN, (msj ? 62 : 4) * v, 6 * v, (msj ? 62 : 4) * v).Zemin("linear-gradient(90deg,#ffd200,#ffec1a 50%,#ffd200)").Golge("0 0 7px rgba(255,90,0,.95)") : null);
            }
            Dugum Dik() => new Dugum().En(Math.Max(1, 3 * v)).Kucul(0).Dis(34 * v, 0).Zemin(Ayr);
            if (msj) d.Ekle(S("glb", "Global", () => KanalAc("global"), "so_glb"), Dik(), S("msj", "Mesaj", () => KanalAc(""), "so_msj", A.Sohbet.OzelOkunmamis)); else d.Ekle(S("ark", "Arkadaşlar", () => Sekme("ark")), Dik(), S("son", "En Son", () => Sekme("son")), Dik(), S("ajs", "Klan", () => Sekme("ajs")));
            return Dugum.Sutun(msj ? Cizgi() : null, d, Cizgi()).Kucul(0);
        }
        Dugum Menu()
        {
            Dugum M(string ad, string k, bool cizgi) => Dugum.Satir(T(ad, 50)).Diz(Hiza.Orta).Ic(0, 40 * v).Boy(Math.Max(38, 120 * v)).KenarU(cizgi ? 1 : 0, "rgba(217,200,170,.3)").Tikla(() => { Birak(); msj = false; Temizle(); if (k != "eng") tab = "ark"; mod = k; }).Ad("m:" + k);
            return Dugum.Sutun(M("Sil", "sil", false), M("Engellenenler", "eng", true), M("Sabitle", "sabit", true)).Mutlak(128 * v, 60 * v).En(440 * v).Zemin("#06202a").Kenar(1.2f, Cerceve).Golge("0 8px 22px rgba(0,0,0,.6)");
        }
        Dugum Kutu(Dugum alan, float h = 110) { alan.giris.boy = 46 * v; alan.giris.tip = Tip.C6; alan.giris.renk = "#fff"; alan.giris.yerRenk = "#a39a90"; return alan.Boy(Math.Max(34, h * v)).BoyAz(Math.Max(34, h * v)).Ic(0, 34 * v).Esne().Zemin("rgba(2,14,20,.75)").Kenar(Math.Max(1, 3 * v), "rgba(243,222,205,.75)").Kose(18 * v); }
        Dugum Arama()
        {
            Dugum son = araMesaj.Length > 0 ? T(araMesaj, 42, "#b9bdb8", Tip.C6) : null;
            if (bulunan != null) { string g = bulunan.Gid; son = Kart(g, bulunan.Ad, bulunan.Cerceve, bulunan.Kademe, bulunan.Seviye, bulunan.Ulke, bulunan.Cevrimici > 0, "ID " + g, Soluk, A.Arkadaslar.Arkadas(g) ? Not("Arkadaşın") : A.Arkadaslar.IstekGitti(g) ? Not("İstek gönderildi") : Dug("ARKADAŞ EKLE", () => Iste(g, bulunan.Ad), "rq", true), false, null); }
            return Dugum.Sutun(Dugum.Satir(Kutu(Kit.Alan("ara", aranan, "Kullanıcı adı veya oyuncu ID", s => aranan = s, 20, GirisTuru.Yazi, _ => Ara()), 104), Dug("ARA", Ara, "arabul", true).Boy(Math.Max(34, 104 * v)).EnAz(150 * v)).Bosluk(16 * v).Diz(Hiza.Orta),
                Dugum.Satir(Dugum.Yaz(42 * v, Tip.C6, "#b9bdb8", Dugum.P("Senin ID’n: "), Dugum.P(O.Ben, "#fff", 0, Tip.C7)).Tek(), Dugum.Satir(T("KOPYALA", 42, TasarimEkrani.Sari)).Diz(Hiza.Orta).Boy(Math.Max(28, 80 * v)).Ic(0, 20 * v).Tikla(() => { Y.Cihaz.PanoYaz(O.Ben); Y.Uyari("Kopyalandı"); }).Ad("kop")).Diz(Hiza.Orta).Bosluk(14 * v), son).Ic(16 * v, 0, 10 * v, 0).KenarA(1, Ayr).Kucul(0);
        }

        // ---------------------------------------------------------------- kişi satırı
        static readonly string[] HarfZemin = { "#7d3b3b", "#7c5a2c", "#3f7a2a", "#2f7a4c", "#2f6f78", "#33539a", "#4c3b96", "#7b3a80" };
        static string Harf(string ad) => Kit.Buyuk(string.IsNullOrEmpty(ad) ? "?" : ad.Substring(0, 1)); static string HarfRengi(string g) { int n = g != null && g.Length > 3 && int.TryParse(g.Substring(g.Length - 4), out int x) ? x : 0; return HarfZemin[n * 47 % 360 / 45]; }
        Dugum Yuz(string g, string ad, string cer, float b)
        {
            if (!string.IsNullOrEmpty(cer) && cer != "yok") return new Dugum().Kare(b).Kucul(0).Ekle(Oge.Avatar(b * 1.06f, null, g, ad, cer).Mutlak(-b * .03f, float.NaN, float.NaN, -b * .03f));
            return Dugum.Satir(Dugum.Yaz(Harf(ad), b * .5f, Tip.C7, "#fff").Lh(1).Tek()).Ortala().Kare(b * .94f).Dis(b * .03f).Kucul(0).Kose(16 * v).Zemin(HarfRengi(g)).Kenar(Math.Max(1, 4 * v), "rgba(255,255,255,.25)");
        }
        Dugum Dug(string ad, Action a, string k, bool altin = false, bool kir = false) => Dugum.Satir(T(ad, 42, altin ? "#151006" : kir ? "#ff9d86" : "#fff").Lh(1)).Ortala().Boy(Math.Max(30, 88 * v)).Ic(0, 30 * v).Kucul(0).Kose(14 * v).Zemin(altin ? TasarimEkrani.SariZemin : Kutucuk).Kenar(1, altin ? "#ffd277" : "rgba(243,222,205,.5)").Tikla(a).Ad(k);
        Dugum Not(string s) => T(s, 40, "#b9bdb8", Tip.C6).Kucul(0).Dis(0, 12 * v, 0, 0);
        /// <summary>Satırın sağındaki simge: mesaj, davet, katıl, izle.</summary>
        Dugum Simge(string sim, string k, Action a, string renk = Krem, int n = 0) => Dugum.Satir(Dugum.Sim(sim, 70 * v, renk), n > 0 ? Oge.Isaret(n).Mutlak(2, 0) : null).Ortala().En(Math.Max(32, 96 * v)).Boy(Math.Max(38, 150 * v)).Kucul(0).Tikla(a).Ad(k);
        /// <summary>Rozet ve ucu çatallı şerit.</summary>
        Dugum Rutbe(int k)
        {
            int g = Kademe.Grup(k); string ad = Kademe.GrupAdi[g], z = g == 9 ? "linear-gradient(#b8231b,#7d100c)" : $"linear-gradient(rgba(255,255,255,.1),rgba(0,0,0,.28)),{Oge.RutbeKurdele(k)}"; float f = Math.Min(46, 350f / ad.Length);
            return new Dugum().En(268 * v).Boy(112 * v).Kucul(0).Ekle(Dugum.Satir(Dugum.Yaz(ad, f * v, Tip.C7, "#fff").Italik().Lh(1).Tek().YGolge("0 1px 2px rgba(0,0,0,.7)")).Ortala().Ic(0, 22 * v, 0, 46 * v).Boy(66 * v).Mutlak(24 * v, 0, float.NaN, 54 * v).Zemin(z).Cokgen((w, h) => new[] { 0, 0, w, 0, w - h * .33f, h / 2, w, h, 0, h }), Oge.Rozet(k, 112 * v, false).Mutlak(0, float.NaN, float.NaN, 0));
        }

        Dugum Kart(string g, string ad, string cer, int kd, int lv, string ulke, bool on, string alt, string altRenk, Dugum sag, bool uclu, Dugum[] islem, string ek = null, bool igne = false, bool yeni = false)
        {
            bool ac = islem != null && acikKisi == g && mod == null; var k = A.Arkadaslar.Kisi(g); if (k != null) { ad = k.Ad; ulke = k.Ulke; kd = k.Kademe; lv = k.Seviye; } float ab = Math.Max(34, 160 * v);
            var bilgi = Dugum.Sutun(Dugum.Satir(Oge.Bayrak(ulke, 50 * v), T(ad, ad.Length > 11 ? 50 : 60, "#fff").Kucul(1), k != null && k.Bilgisayar ? Oge.Pc() : null, igne ? Dugum.Sim("so_igne", 40 * v, TasarimEkrani.Sari) : null).Diz(Hiza.Orta).Bosluk(26 * v),
                Dugum.Satir(uclu ? new Dugum().Kare(30 * v).Kose(15 * v).Kucul(0).Zemin(on ? altRenk == Mesgul_ ? Mesgul_ : Acik : "#9a9a98") : null, uclu ? T("Sv. " + lv, 46).Kucul(0) : null, T(alt, alt.Length > 13 ? 38 : 45, altRenk, Tip.C6).Kucul(1)).Diz(Hiza.Orta).Bosluk(22 * v).Dis(8 * v, 0, 0, 4 * v), ek != null ? T(ek, 37, yeni ? "#7cc4ff" : "#b9bdb8", Tip.C6).Dis(3 * v, 0, 0, 4 * v) : null).Esne().EnAz(0);
            var y = Yuz(g, ad, cer, ab); if (!on && mod == null) y.Saydam(.92f); var d = Dugum.Sutun(Dugum.Satir(y, bilgi, uclu && mod == null ? Rutbe(kd) : null, sag).Diz(Hiza.Orta).Bosluk(20 * v).BoyAz(Math.Max(48, 184 * v)).Ic(0, 0, 0, 2 * v), ac ? Dugum.Satir(Dug("PROFİL", () => O.ProfilAc(g), "kart:" + g)).Ekle(islem).Sar().Diz(Hiza.Orta).Bosluk(16 * v).Ic(4 * v, 0, 22 * v, 8 * v) : null, Cizgi()).Kucul(0).Zemin(ac ? "rgba(255,190,80,.07)" : null);
            if (islem != null && mod == null) d.Tikla(() => { acikKisi = acikKisi == g ? null : g; menu = false; Yenile(); }, true).Ad("k:" + g); return d;
        }
        /// <summary>Sağdaki simge: çevrim içi kişide takımına katıl, maçını izle ya da davet; ötekilerde (ve arkadaşta) mesaj.</summary>
        Dugum Sag(string g, int on, int boy)
        {
            var p = A.Arkadaslar.Kisi(g); bool cev = p != null && p.Cevrimici; var ms = Msj(g); if (Uye(g)) return ms; var c = Cagri(g); if (c != null) return Simge("so_kat", "kt:" + g, () => { A.Lobi.DavetYanitla(c, true); Yenile(); }, TasarimEkrani.Sari);
            if (cev && p.MacMod != null) return Simge("so_izle", "izle:" + g, () => O.MacIzle(g)); if (on == 2 || cev && p.Macta && !p.Izliyor || !cev && on == 0) return ms; int k = boy > 0 ? boy : cev && p.TakimBoyu > 0 ? p.TakimBoyu : 1;
            if (k > 1) return k > 3 ? ms : O.katilma.TryGetValue(g, out double t) && Y.Zaman - t < 30 ? Simge("so_tik", "is2", null, Acik).Saydam(.6f) : Simge("so_kat", "is2:" + g, () => Katilma(g));
            return O.Davetli(g) ? Simge("so_tik", "iv:" + g, () => Davet(g), Acik) : Simge("so_arti", "iv:" + g, () => Davet(g));
        }
        Dugum Msj(string g) => A.Arkadaslar.Arkadas(g) ? Simge("sos_balon", "mk:" + g, () => KanalAc(g), Krem, A.Sohbet.Ozel.TryGetValue(g, out var o) ? o.Okunmamis : 0) : null;
        Dugum Bos(string a, string b = null) => Dugum.Sutun(T(a, 52).YOrta().Satirlar(2), b != null ? Dugum.Yaz(b, 43 * v, Tip.C6, "#b9bdb8").Lh(1.4f).YOrta().Dis(14 * v, 0, 0, 0) : null).Ic(70 * v, 40 * v);
        Dugum[] KisiIsleri(string g, string ad, bool engel)
        {
            var L = new List<Dugum>(); if (A.Arkadaslar.Arkadas(g)) L.Add(Dug("MESAJ", () => KanalAc(g), "ms:" + g)); else if (A.Arkadaslar.IstekGitti(g)) L.Add(Not("İstek gönderildi")); else L.Add(Dug("ARKADAŞ EKLE", () => Iste(g, ad), "rq:" + g));
            if (engel) L.Add(Dug("ENGELLE", () => Engelle(g), "en:" + g)); return L.ToArray();
        }


        // ---------------------------------------------------------------- listeler
        Dugum Govde()
        {
            var L = Dugum.Sutun().Esne().BoyAz(0).Ic(0, 0, 8 * v, 0).Kaydir("soL");
            if (mod == "eng") { foreach (var e in A.Sohbet.Engelliler) { string g = e.Key; L.Ekle(Kart(g, e.Value, "", 0, 1, "", false, "Engellendi", Soluk, Dug("ENGELİ KALDIR", () => EngelKaldir(g), "ek:" + g), false, null)); } if (A.Sohbet.Engelliler.Count == 0) L.Ekle(Bos("Engellediğin kimse yok")); return L; }
            if (msj) { if (kanal.Length == 0) Kisiler(L); else Iletiler(L); return L; }
            switch (tab) { case "ark": Arkadaslar(L); break; case "son": Sonlar(L); break; case "ajs": KlanListesi(L); break; default: Istekler(L); break; }
            return L;
        }
        void Arkadaslar(Dugum L)
        {
            var sb = Sabitler; var S = new List<(string g, string ad, string y, int r, int s)>(); foreach (var x in A.Arkadaslar.Liste) { var (y, r) = Durum(x.Key); int i = sb.IndexOf(x.Key); S.Add((x.Key, x.Value, y, r, i < 0 ? 1 : 0)); }
            S.Sort((a, b) => a.s != b.s ? a.s - b.s : a.r > 0 != b.r > 0 ? a.r > 0 ? -1 : 1 : Oge.Karsilastir(Oge.Kucult(a.ad), Oge.Kucult(b.ad)));
            foreach (var a in S)
            {
                string g = a.g; var k = A.Arkadaslar.Kisi(g); int yn = A.Sohbet.Ozel.TryGetValue(g, out var o) ? o.Okunmamis : 0; bool sab = a.s == 0;
                Dugum sag = mod == "sil" ? Dug("SİL", () => { A.Arkadaslar.Cikar(g); Yenile(); }, "sil:" + g, false, true) : mod == "sabit" ? Dug(sab ? "KALDIR" : "SABİTLE", () => Sabitle(g), "sab:" + g, !sab) : Sag(g, a.r > 0 ? 1 : 0, 0);
                L.Ekle(Kart(g, a.ad, k != null ? k.Cerceve : "", k != null ? k.Kademe : 0, k != null ? k.Seviye : 1, k != null ? k.Ulke : "", a.r > 0, a.y, a.r == 2 ? Mesgul_ : a.r == 1 ? Acik : Soluk, sag, true,
                    new[] { Dug("MESAJ", () => KanalAc(g), "ms:" + g), Dug("ENGELLE", () => Engelle(g), "en:" + g), Dug("SİL", () => { A.Arkadaslar.Cikar(g); Yenile(); }, "sil:" + g, false, true) }, yn > 0 ? yn + " yeni mesaj" : null, sab, true));
            }
            if (S.Count == 0) L.Ekle(Bos("Henüz arkadaşın yok", "Üstteki kişi ekleme simgesine dokunup arkadaşının adını ya da oyuncu ID’sini yaz."));
        }
        static string SonMod(string m) => m == "tekli" ? "Tekli" : m == "ikili" ? "İkili" : m == "manga" ? "Manga" : "Maç";
        void Sonlar(Dugum L)
        {
            foreach (var s in A.Sohbet.SonOynananlar)
            {
                var k = s.Kisi; string g = k.Gid; string d = k.Cevrimici == 2 ? "Maçta" : k.Cevrimici > 0 && k.TakimBoyu > 1 ? $"Takımda {k.TakimBoyu}/4" : k.Cevrimici > 0 ? "Çevrim içi" : "Çevrim dışı";
                L.Ekle(Kart(g, k.Ad, k.Cerceve, k.Kademe, k.Seviye, k.Ulke, k.Cevrimici > 0, d, k.Cevrimici == 2 ? Mesgul_ : k.Cevrimici > 0 ? Acik : Soluk, Sag(g, k.Cevrimici, k.TakimBoyu), true, KisiIsleri(g, k.Ad, true), (s.TakimArkadasi ? "Takım arkadaşı" : "Rakip") + " · " + SonMod(s.Mod) + " · " + Oge.Once(A.Baglanti.SunucuSaati, s.Zaman)));
            }
            if (A.Sohbet.SonOynananlar.Count == 0) L.Ekle(Bos("Bugün gerçek oyuncuyla maçın yok", "Bugün karşılaştığın en çok 10 gerçek oyuncu burada listelenir. Liste her gece 00.00’da (Türkiye saati) sıfırlanır."));
        }
        void KlanListesi(Dugum L)
        {
            var k = A.Klan.Benim; Dugum ac(bool altin) => Dug("KLAN SAYFASI", () => { Kapat(); O.Sayfa("klan"); }, "aj", altin);
            if (k == null) { L.Ekle(Bos("Bir klanın yok", "Klan sayfasından bir klana katılabilir ya da kendi klanını kurabilirsin."), Dugum.Satir(ac(true)).Dagit(Dagit.Orta)); return; }
            L.Ekle(Dugum.Satir(Dugum.Yaz(50 * v, Tip.C7, Krem, Dugum.P(k.Ad), Dugum.P($" [{k.Etiket}] · {k.Uyeler.Length}/{k.EnCokUye}", Soluk)).Tek().Kucul(1), ac(false)).Dagit(Dagit.Arasi).Diz(Hiza.Orta).Bosluk(20 * v).Ic(16 * v, 0).KenarA(1, Ayr).Kucul(0));
            var S = new List<KlanUyesi>(k.Uyeler); S.RemoveAll(u => u.Kisi.Gid == O.Ben); S.Sort((a, b) => (b.Kisi.Cevrimici > 0 ? 1 : 0) - (a.Kisi.Cevrimici > 0 ? 1 : 0));
            foreach (var u in S)
            {
                var o = u.Kisi; string g = o.Gid; var p = A.Arkadaslar.Kisi(g); var (y, r) = p != null && p.Cevrimici ? Durum(g) : o.Cevrimici == 2 ? ("Maçta", 2) : o.Cevrimici > 0 ? ("Çevrim içi", 1) : ("Çevrim dışı", 0);
                L.Ekle(Kart(g, o.Ad, o.Cerceve, o.Kademe, o.Seviye, o.Ulke, r > 0, y, r == 2 ? Mesgul_ : r == 1 ? Acik : Soluk, Sag(g, o.Cevrimici, 0), true, KisiIsleri(g, o.Ad, false), Oge.RolAdi(u.Rol)));
            }
            if (S.Count == 0) L.Ekle(Bos("Klanında senden başka üye yok"));
        }
        void Istekler(Dugum L)
        {
            Dugum H(string s) => T(s, 42, TasarimEkrani.Sari).Dis(24 * v, 0, 10 * v, 4 * v).Kucul(0); Dugum N(string s) => T(s, 44, Soluk, Tip.C6).Dis(0, 0, 20 * v, 4 * v).Kucul(0);
            L.Ekle(H("GELEN İSTEKLER")); foreach (var v in gelen) { string g = v.Gid; L.Ekle(Kart(g, v.Ad, "", v.Kademe, v.Seviye, v.Ulke, true, "ID " + g, Soluk, Dugum.Satir(Dug("KABUL ET", () => { A.Arkadaslar.Kabul(g); Yenile(); }, "ac:" + g, true), Dug("REDDET", () => { A.Arkadaslar.Reddet(g); Yenile(); }, "rj:" + g)).Bosluk(6).Kucul(0), false, null)); }
            if (gelen.Count == 0) L.Ekle(N("Bekleyen istek yok.")); L.Ekle(H("GÖNDERDİKLERİN"));
            foreach (var x in A.Arkadaslar.GidenIstekler) { string g = x.Key; L.Ekle(Kart(g, x.Value, "", 0, 1, "", false, "Yanıt bekleniyor", Soluk, Dug("GERİ ÇEK", () => { A.Arkadaslar.Cikar(g); Yenile(); }, "gc:" + g), false, null)); }
            if (A.Arkadaslar.GidenIstekler.Count == 0) L.Ekle(N("Yanıt bekleyen isteğin yok."));
        }

        // ---------------------------------------------------------------- yazışma
        /// <summary>Altın halkalı yuvarlak harf; çevrim içi arkadaşta yeşil nokta.</summary>
        Dugum YuzN(string g, string ad, float b) { var k = A.Arkadaslar.Kisi(g); return Dugum.Satir(Dugum.Yaz(Harf(ad), b * .5f, Tip.C7, "#fff").Lh(1).Tek()).Ortala().Kare(b).Kucul(0).Kose(b / 2).Zemin(HarfRengi(g)).Kenar(Math.Max(1.3f, b * .06f), "#f0b55c").Ekle(k != null && k.Cevrimici ? new Dugum().Kare(b * .28f).Kose(b * .14f).Zemin("#5fdc7a").Kenar(1.5f, "#04141a").Mutlak(float.NaN, -1, -1) : null); }
        Dugum KisiBasligi()
        {
            string g = kanal, ad = AdBul(g); bool var = A.Sohbet.Ozel.TryGetValue(g, out var o) && o.Iletiler.Count > 0;
            return Dugum.Satir(Simge_("so_sol", 56, () => KanalAc(""), "kn"), Dugum.Satir(YuzN(g, ad, 96 * v), Dugum.Sutun(T(ad, 52, "#fff"), T(Durum(g).Item1, 38, Soluk, Tip.C6)).Esne()).Diz(Hiza.Orta).Bosluk(24 * v).Esne().EnAz(0).Boy(128 * v).Tikla(() => O.ProfilAc(g)).Ad("soKi"), var ? Simge_("so_cop", 58, () => YazismaSil(g), "ys") : null, Simge_("carpi", 66, Kapat, "kapat")).Diz(Hiza.Orta).Boy(128 * v).Kucul(0).Dis(0, 0, 0, -24 * v);
        }
        void Kisiler(Dugum L)
        {
            var S = new List<OzelYazisma>(); foreach (var o in A.Sohbet.Ozel.Values) if (A.Arkadaslar.Arkadas(o.Gid) && o.Iletiler.Count > 0) S.Add(o); if (S.Count == 0) { L.Ekle(Bos("Henüz yazışman yok", "Arkadaşına yazmak için arkadaş listesinde adına, sonra MESAJ’a dokun.")); return; }
            S.Sort((a, b) => b.Iletiler[b.Iletiler.Count - 1].Zaman.CompareTo(a.Iletiler[a.Iletiler.Count - 1].Zaman));
            L.Ekle(Dugum.Satir(Dugum.Satir(Dugum.Sim("so_cop", 46 * v, "#c9c3b6"), T("Tümünü sil", 42, "#c9c3b6")).Diz(Hiza.Orta).Bosluk(14 * v).Boy(Math.Max(30, 90 * v)).Ic(0, 20 * v).Tikla(() => YazismaSil(null)).Ad("hepsi")).Dagit(Dagit.Son).Kucul(0));
            foreach (var o in S)
            {
                string g = o.Gid, ad = AdBul(g); var m = o.Iletiler[o.Iletiler.Count - 1]; bool y = o.Okunmamis > 0;
                L.Ekle(Dugum.Satir(Dugum.Satir(YuzN(g, ad, Math.Max(32, 124 * v)), Dugum.Sutun(T(ad, 54, "#fff"), Emoji.Yazi((m.Gonderen == O.Ben ? "Sen: " : "") + m.Metin, 42 * v, y ? Tip.C7 : Tip.C6, y ? "#fff" : "#b9bdb8", 1.3f, true)).Esne().EnAz(0).Kirp(),
                    Dugum.Sutun(T(Oge.Saat(m.Zaman), 36, "#a7a197", Tip.C6), y ? Oge.Isaret(o.Okunmamis) : null).Diz(Hiza.Son).Bosluk(8 * v).Kucul(0)).Diz(Hiza.Orta).Bosluk(28 * v).BoyAz(Math.Max(46, 170 * v)).Ic(0, 8 * v).Esne().EnAz(0).Tikla(() => KanalAc(g)).Ad("kn:" + g), Simge_("so_cop", 50, () => YazismaSil(g), "ys:" + g, "#c9c3b6")).Diz(Hiza.Orta).Kucul(0).KenarA(1, Ayr));
            }
        }
        void Iletiler(Dugum L)
        {
            bool genel = kanal == "global"; IReadOnlyList<SohbetIletisi> M = genel ? A.Sohbet.Genel : A.Sohbet.Ozel.TryGetValue(kanal, out var o) ? o.Iletiler : (IReadOnlyList<SohbetIletisi>)gun; if (M.Count == 0) { L.Ekle(Bos(genel ? "Global sohbette henüz mesaj yok" : "İlk mesajı sen yaz")); return; }
            // yeni ileti gelince, en alttaysa altta kalır
            var es = Kok?.Bul("soL"); bool dip = dipKanal != kanal || es == null || es.icerikBoy - es.kayma - es.h < 60; if (dip) kayma["soL"] = 1e6f; dipKanal = kanal; string g0 = "";
            foreach (var m in M)
            {
                bool ben = m.Gonderen == O.Ben, ac = acikIleti == m.No; string d = Oge.GunAy(m.Zaman), f = m.Gonderen, ad = genel ? m.Ad : AdBul(kanal); if (d != g0) { g0 = d; Dugum Ci() => new Dugum().Esne().EnCok(212 * v).Boy(Math.Max(1, 2.5f * v)).Zemin(Krem); L.Ekle(Dugum.Satir(Ci(), T(d, 48), Ci()).Ortala().Bosluk(42 * v).Dis(34 * v, 20 * v, 26 * v, 20 * v).Kucul(0)); } long n = m.No;
                var b = Dugum.Sutun(ben ? null : T(ad, 46, Yesil), Emoji.Yazi(m.Metin, 54 * v, Tip.C7, "#fff"), T(Oge.Saat(m.Zaman), 42, ben ? "#c3dcdf" : "#9b938a", Tip.C6)).Ic(18 * v, 42 * v, 18 * v, 42 * v).EnCok(new Olcu(0, 80)).Kucul(1).Kose(24 * v).Zemin(ben ? "rgba(24,92,104,.92)" : "rgba(38,58,66,.92)");
                if (ac) b.Ekle(genel ? Dugum.Satir(A.Arkadaslar.Arkadas(f) ? Dug("MESAJ", () => KanalAc(f), "ms:" + f) : A.Arkadaslar.IstekGitti(f) ? Not("İstek gönderildi") : Dug("ARKADAŞ EKLE", () => Iste(f, m.Ad), "rq:" + f, true), Dug("PROFİL", () => O.ProfilAc(f), "kart:" + f), Dug("ENGELLE", () => Engelle(f), "en:" + f)).Sar().Diz(Hiza.Orta).Bosluk(16 * v).Ic(14 * v, 0, 4 * v, 0) : Dugum.Satir(Dug("SİL", () => Is(() => A.Sohbet.Sil(kanal, n)), "ms1", false, true)).Ic(14 * v, 0, 4 * v, 0));
                var s = Dugum.Satir(ben ? null : YuzN(f, ad, Math.Max(30, 124 * v)).Dis(14 * v, 0, 0, 0), b).Diz(Hiza.Bas).Dagit(ben ? Dagit.Son : Dagit.Bas).Bosluk(28 * v).Dis(0, 6 * v, 22 * v, 14 * v).Kucul(0); if (!ben || !genel) s.Tikla(() => { acikIleti = acikIleti == n ? -1 : n; Yenile(); }, true).Ad("i:" + n); L.Ekle(s);
            }
        }
        Dugum HizliSatir()
        {
            var d = Dugum.Satir().Sar().Bosluk(14 * v).Ic(16 * v, 0).KenarU(1, Ayr).Kucul(0); foreach (var h in Hizli) d.Ekle(Dug(h, () => Gonder(h), "hz:" + h));
            foreach (var h in Yuzler) d.Ekle(Dugum.Satir(Emoji.Resim(h, 54 * v)).Ortala().Boy(Math.Max(30, 88 * v)).Ic(0, 28 * v).Kose(14 * v).Zemin(Kutucuk).Kenar(1, "rgba(243,222,205,.5)").Tikla(() => { yazi += h; Yenile(); }).Ad("hz:" + h)); return d;
        }
        Dugum YaziSatiri()
        {
            float h = Math.Max(34, 112 * v); return Dugum.Satir(Dugum.Satir(Dugum.Sim("so_gul", 84 * v, emo ? TasarimEkrani.Sari : Krem)).Ortala().En(Math.Max(34, 116 * v)).Boy(h).Kucul(0).Tikla(() => { emo = !emo; Yenile(); }).Ad("emo"), Kutu(Kit.Alan("mesaj", yazi, "Mesaj yaz", s => yazi = s, Sohbet.EnUzun, GirisTuru.Yazi, Gonder)),
                Dugum.Satir(Dugum.Sim("sos_ucak", 78 * v, "#fff0dc")).Ortala().En(Math.Max(42, 148 * v)).Boy(h).Kucul(0).Dis(0, 0, 0, 14 * v).Zemin("radial-gradient(80% 90% at 50% 50%,#8e1d02,#d8400a)").Kenar(Math.Max(1.4f, 5 * v), "#ffc23a").Golge("0 0 10px rgba(255,80,10,.85)").Cokgen(Kesik(20 * v)).Tikla(() => Gonder(yazi)).Ad("gonder")).Diz(Hiza.Orta).Bosluk(20 * v).Ic(34 * v, 0, 14 * v, 0).KenarU(1, Ayr).Kucul(0);
        }
    }

    public sealed partial class Oturum
    {
        internal readonly Dictionary<string, double> davetli = new Dictionary<string, double>(), katilma = new Dictionary<string, double>();
        /// <summary>Son iki dakikada takımıma çağırdığım kişi.</summary>
        public bool Davetli(string g) => davetli.TryGetValue(g, out double t) && Y.Zaman - t < 120;
        partial void BaglanSosyal(AgIstemci a)
        {
            BaglanAyar(a); a.Hesap.CikisYapildi += () => { davetli.Clear(); katilma.Clear(); };
            a.Sohbet.OzelGeldi += (g, m) => { if (a == Istemci && Lobide && m.Gonderen != Ben && a.Sohbet.AcikKanal != g) Y.Cihaz.Ses("ui_onay"); };
        }
        /// <summary>Arkadaş paneli: "ark", "son", "ajs", "ist" (istekler).</summary>
        public void ArkadasAc(string sekme) { var e = Y.Bul<SosyalEkrani>() ?? Y.Ac(new SosyalEkrani()); e.Sekme(sekme); }
    }
}
