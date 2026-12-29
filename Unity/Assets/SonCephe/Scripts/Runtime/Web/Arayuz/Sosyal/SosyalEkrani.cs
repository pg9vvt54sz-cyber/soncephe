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
        static readonly string[] GrupRenk = { "#7c4a26", "#59636f", "#8a6410", "#285a9e", "#17748f", "#94600c", "#9d431b", "#6a35a3", "#8d2230", "#8d2230" };
        const string KartZemin = "linear-gradient(90deg,rgba(255,255,255,.1),rgba(255,255,255,.035))", Soluk = "#a9b2b9";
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
        async void Gonder(string t)
        {
            t = (t ?? "").Trim(); if (t.Length == 0 || kanal.Length == 0) return; string k = kanal; yazi = ""; emo = false; Yenile();
            try { if (k == "global") await A.Sohbet.GenelYaz(t); else await A.Sohbet.OzelYaz(k, t); } catch (AgHata h) { Y.Uyari(Hata(h)); if (yazi.Length == 0 && kanal == k) { yazi = t; Yenile(); } }
        }
        void YazismaSil(string g) => Y.Onayla(g == null ? "Bütün özel mesajların silinsin mi?" : AdBul(g) + " ile yazışman silinsin mi?", "SİL", async () => { if (g == null) await A.Sohbet.HepsiniSil(); else await A.Sohbet.YazismaSil(g); if (kanal != "global") KanalAc(""); });

        // ---------------------------------------------------------------- çizim
        public override Dugum Ciz()
        {
            if (A == null) return new Dugum(); float en = Math.Min(348, Y.En * .58f); gelen.Clear(); A.Arkadaslar.GelenIstekler(gelen);
            var sol = Dugum.Sutun().En(66).Kucul(0).Zemin("rgba(34,38,45,.92)").KenarR(1, "rgba(255,255,255,.1)").Ic(Y.GU, 0, 0, 0);
            string sec = mod == "eng" ? "" : msj ? kanal == "global" ? "glb" : "msj" : tab;
            if (msj) sol.Ekle(Sek("glb", "Global", "so_glb", 0, sec, () => KanalAc("global")), Sek("msj", "Mesaj", "so_msj", A.Sohbet.OzelOkunmamis, sec, () => KanalAc("")));
            else sol.Ekle(Sek("ark", "Arkadaşlar", "so_ark", 0, sec, () => Sekme("ark")), Sek("son", "En Son", "so_son", 0, sec, () => Sekme("son")), Sek("ajs", "Klan", "so_ajs", 0, sec, () => Sekme("ajs")));
            var sag = Dugum.Sutun().Esne().BoyAz(0).Ic(Y.GU, 0, 0, 0); bool kisi = msj && kanal.Length > 0 && kanal != "global"; if (kisi) sag.Ekle(KisiBasligi()); else sag.Ekle(Baslik()); if (ara) sag.Ekle(Arama());
            sag.Ekle(Govde()); if (msj && kanal.Length > 0) { if (emo) sag.Ekle(HizliSatir()); sag.Ekle(YaziSatiri()); }
            if (mod != null) sag.Ekle(Dugum.Satir(Dugum.Yaz("BİTTİ", 14.5f, Tip.C7).Tek().YOrta().Kenar(1, "rgba(255,255,255,.42)").Kose(7).Boy(38).Esne().Tikla(() => { mod = null; Yenile(); }).Ad("bitti")).Ic(7, 8, 8 + Y.GA, 8).Kucul(0));
            if (menu) sag.Ekle(Menu());
            var p = Dugum.Satir(new Dugum().En(Y.GS).Kucul(0).Zemin("rgba(34,38,45,.92)").Gizle(Y.GS <= 0), sol, sag).Diz(Hiza.Esnet).Mutlak(0, float.NaN, 0, 0).En(Y.GS + en).Zemin("linear-gradient(rgba(24,27,32,.97),rgba(15,18,22,.95))").Golge("10px 0 34px rgba(0,0,0,.55)").Tikla(() => { if (menu) { menu = false; Yenile(); } }, true);
            return new Dugum().Dolu().Ekle(new Dugum().Dolu().Tikla(Kapat, true).Ad("disari"), p,
                Dugum.Satir(Dugum.Sim("so_sol", 16)).Ortala().En(26).Boy(58).Zemin("rgba(17,20,25,.97)").Kose(0, 6, 6, 0).Yer(new Olcu(-29, 50), default, default, Y.GS + en).Tikla(Kapat).Ad("kapa"));
        }

        static Dugum Sek(string k, string ad, string sim, int n, string sec, Action a)
        {
            bool s = k == sec; return Dugum.Sutun(Dugum.Sim(sim, 23, s ? "#ffd777" : "#aab2ba"), Dugum.Yaz(ad, 13, Tip.C7, s ? "#ffd777" : "#aab2ba").Lh(1.1f).Tek().Ara(-.1f), n > 0 ? Oge.Isaret(n).Mutlak(5, 7) : null)
                .Ortala().Bosluk(4).Boy(62).Kucul(0).KenarA(1, "rgba(255,255,255,.07)").Zemin(s ? "linear-gradient(rgba(255,201,77,.05),rgba(255,201,77,.24))" : null).Ekle(s ? new Dugum().Mutlak(0, float.NaN, 0, 0).En(3).Zemin("#ffc94d") : null).Tikla(a).Ad("t:" + k);
        }
        Dugum UstDugme(string sim, string ad, Action a, int n = 0) => Dugum.Satir(Dugum.Sim(sim, 22, n > 0 ? "#ffc94d" : "#cdd4d9"), n > 0 ? Oge.Isaret(n, 10).Mutlak(6, 5) : null).Ortala().En(38).Boy(46).Kucul(0).Tikla(a).Ad(ad);
        Dugum Baslik()
        {
            string b = mod == "eng" ? "Engellenenler" : msj ? "Mesajlar" : tab == "ist" ? "Bildirimler" : "Arkadaş", alt = mod == "sil" ? "silmek için seç" : mod == "sabit" ? "sabitlemek için seç" : null;
            return Dugum.Satir(Dugum.Yaz(20, Tip.C7, "#eef1f3", Dugum.P(b), alt != null ? Dugum.P("  " + alt, Soluk, 15) : Dugum.P("")).Lh(1.2f).Tek().Esne(),
                msj ? null : UstDugme("so_zil", "bil", () => { Sekme(tab == "ist" ? "ark" : "ist"); }, gelen.Count), msj ? null : UstDugme("so_ist", "ekle", () => { bool a = !ara; if (tab == "ist") tab = "ark"; Temizle(); ara = a; aranan = ""; araMesaj = ""; bulunan = null; }), msj ? null : UstDugme("so_kis", "menu", () => { menu = !menu; ara = false; Yenile(); }))
                .Diz(Hiza.Orta).Boy(46).Kucul(0).Ic(0, 2, 0, 12).Zemin("rgba(70,74,82,.42)");
        }
        Dugum Menu()
        {
            Dugum M(string ad, string k, bool cizgi) => Dugum.Yaz(ad, 16, Tip.C7, "#eef1f3").Tek().Ic(0, 14).Boy(44).Lh(2.75f).KenarU(cizgi ? 1 : 0, "rgba(255,255,255,.08)").Tikla(() => { Birak(); msj = false; Temizle(); if (k != "eng") tab = "ark"; mod = k; }).Ad("m:" + k);
            return Dugum.Sutun(M("Sil", "sil", false), M("Engellenenler", "eng", true), M("Sabitle", "sabit", true)).Mutlak(Y.GU + 46, 4).En(160).Zemin("#22272d").Golge("0 8px 22px rgba(0,0,0,.55)");
        }
        Dugum Arama()
        {
            Dugum son = araMesaj.Length > 0 ? Dugum.Yaz(araMesaj, 13, Tip.B5, "#b5bdc4").Dis(8, 0, 0, 0) : null;
            if (bulunan != null) { string g = bulunan.Gid; son = Kart(g, bulunan.Ad, bulunan.Cerceve, bulunan.Kademe, bulunan.Seviye, bulunan.Ulke, bulunan.Cevrimici > 0, Alt("ID " + g), A.Arkadaslar.Arkadas(g) ? Not("Arkadaşın") : A.Arkadaslar.IstekGitti(g) ? Not("İstek gönderildi") : Dug("ARKADAŞ EKLE", () => Iste(g, bulunan.Ad), "rq", true), false, null).Dis(8, 0, 0, 0); }
            return Dugum.Sutun(Dugum.Satir(Kutu(Kit.Alan("ara", aranan, "Kullanıcı adı veya oyuncu ID", s => aranan = s, 20, GirisTuru.Yazi, _ => Ara())), Dugum.Yaz("ARA", 15, Tip.C7, "#15181c").Tek().YOrta().En(62).Boy(38).Kucul(0).Zemin("#e8b23a").Tikla(Ara).Ad("arabul")).Bosluk(6).Diz(Hiza.Orta),
                Dugum.Satir(Dugum.Yaz(13, Tip.B5, "#b5bdc4", Dugum.P("Senin ID’n: "), Dugum.P(O.Ben, "#fff", 0, Tip.B7)).Tek(), Dugum.Yaz("KOPYALA", 13, Tip.C7, "#ffd777").Tek().YOrta().Boy(30).Lh(2.3f).Ic(0, 8).Tikla(() => { Y.Cihaz.PanoYaz(O.Ben); Y.Uyari("Kopyalandı"); }).Ad("kop")).Diz(Hiza.Orta).Bosluk(6).Dis(3, 0, 0, 0), son).Ic(10, 12).Zemin("rgba(0,0,0,.28)").Kucul(0);
        }
        static Dugum Kutu(Dugum alan) => alan.Boy(38).BoyAz(38).Esne().Zemin("rgba(0,0,0,.45)").Kenar(1, "rgba(255,255,255,.18)").Kose(3);

        // ---------------------------------------------------------------- kişi kartı
        static readonly string[] HarfZemin = { "#6b3a3a", "#6b5a35", "#4f6b35", "#356b47", "#356b6b", "#35496b", "#4c356b", "#6b3562" };
        static Dugum Yuz(string g, string ad, string cer, float b)
        {
            if (!string.IsNullOrEmpty(cer) && cer != "yok") return new Dugum().Kare(b).Kucul(0).Ekle(Oge.Avatar(b + 8, null, g, ad, cer).Mutlak(-4, float.NaN, float.NaN, -4)); int n = g != null && g.Length > 3 && int.TryParse(g.Substring(g.Length - 4), out int x) ? x : 0;
            return Dugum.Satir(Dugum.Yaz(Kit.Buyuk(string.IsNullOrEmpty(ad) ? "?" : ad.Substring(0, 1)), b * .5f, Tip.C7, "#fff").Lh(1).Tek()).Ortala().Kare(b).Kucul(0).Kose(7).Zemin(HarfZemin[n * 47 % 360 / 45]);
        }
        static Dugum Dug(string ad, Action a, string k, bool altin = false, bool kir = false) => Dugum.Yaz(ad, altin ? 12.5f : 13.5f, Tip.C7, altin ? "#15181c" : kir ? "#ff9d92" : "#eef1f3").Tek().YOrta().Boy(altin ? 34 : 36).Lh(altin ? 2.7f : 2.6f).Ic(0, 10).Kucul(0).Zemin(altin ? "#e8b23a" : "rgba(255,255,255,.12)").Tikla(a).Ad(k);
        static Dugum Not(string s) => Dugum.Yaz(s, 12, Tip.B5, Soluk).Tek().Kucul(0).Dis(0, 6, 0, 0);
        static Dugum Alt(string s, string renk = Soluk) => Dugum.Yaz(s, 12, Tip.B5, renk).Lh(1.35f).Tek();
        static Dugum Simge(string sim, string k, Action a, string tur = null) => Dugum.Satir(Dugum.Sim(sim, 23, tur == "altin" ? "#15181c" : tur == "bek" ? "#8fe39b" : "#fff")).Ortala().Kare(38).Kucul(0).Zemin(tur == "altin" ? "#ffc94d" : "rgba(255,255,255,.1)").Kenar(1, tur == "altin" ? "#ffc94d" : tur == "bek" ? "rgba(127,208,138,.6)" : "rgba(255,255,255,.32)").Tikla(a).Ad(k);
        static Dugum Etiket(int k) => Dugum.Yaz(Kademe.Ad(k), 11.5f, Tip.C7, "#fff").Italik().Lh(1.39f).Tek().Ic(0, 9, 0, 7).Zemin(GrupRenk[Kademe.Grup(k)]).Cokgen((w, h) => new[] { 0, 0, w, 0, w - 6, h / 2, w, h, 0, h }).Kucul(1);

        Dugum Kart(string g, string ad, string cer, int kd, int lv, string ulke, bool on, Dugum alt, Dugum sag, bool uclu, Dugum[] islem, string ek = null, bool igne = false, bool yeni = false)
        {
            bool ac = islem != null && acikKisi == g && mod == null, cv = !string.IsNullOrEmpty(cer) && cer != "yok"; var k = A.Arkadaslar.Kisi(g); if (k != null) { ad = k.Ad; ulke = k.Ulke; kd = k.Kademe; lv = k.Seviye; }
            var bilgi = Dugum.Sutun(Dugum.Satir(Oge.Rozet(kd, 22, false).Dis(-3, 0, -3, -2), Oge.Bayrak(ulke, 11), Dugum.Yaz(ad, 14.5f, Tip.B7, "#eef1f3").Lh(1.3f).Tek().Kucul(1), k != null && k.Bilgisayar ? Oge.Pc() : null, igne ? Dugum.Sim("so_igne", 12, "#ffd777") : null).Diz(Hiza.Orta).Bosluk(6),
                uclu ? Dugum.Satir(Dugum.Sim("so_kulak", 13, "#c9d0d6"), Dugum.Yaz(12, Tip.B5, Soluk, Dugum.P("Seviye " + lv), ek != null ? Dugum.P(" · " + ek, yeni ? "#7cc4ff" : null) : Dugum.P("")).Lh(1.35f).Tek().Kucul(1)).Diz(Hiza.Orta).Bosluk(5).Dis(2, 0, 0, 0) : null,
                Dugum.Satir(alt, uclu ? Etiket(kd) : null).Diz(Hiza.Orta).Bosluk(6).Dis(2, 0, 0, 0)).Esne();
            var y = Yuz(g, ad, cer, 42); if (cv) y.Dis(0, 5, 0, 10); if (!on) y.Saydam(.7f); var d = Dugum.Sutun(Dugum.Satir(y, bilgi, sag).Diz(Hiza.Orta).Bosluk(8)).Ic(5, 6).Dis(0, 0, 3, 0).Kose(7).Kucul(0).Zemin(ac ? "rgba(255,255,255,.13)" : KartZemin);
            if (ac) d.Ekle(Dugum.Satir(Dug("PROFİL", () => O.KartAc(g), "kart:" + g)).Ekle(islem).Sar().Diz(Hiza.Orta).Bosluk(6).Ic(7, 0, 3, 0));
            if (islem != null && mod == null) d.Tikla(() => { acikKisi = acikKisi == g ? null : g; menu = false; Yenile(); }, true).Ad("k:" + g); return d;
        }
        /// <summary>Sağdaki tek düğme: takımına katıl, maçını izle, katılma isteği ya da davet.</summary>
        Dugum Sag(string g, int on, int boy)
        {
            var p = A.Arkadaslar.Kisi(g); bool cev = p != null && p.Cevrimici; if (Uye(g)) return Not("Takımında"); var c = Cagri(g); if (c != null) return Simge("so_kat", "kt:" + g, () => { A.Lobi.DavetYanitla(c, true); Yenile(); }, "altin");
            if (cev && p.MacMod != null) return Simge("so_izle", "izle:" + g, () => O.MacIzle(g)); if (on == 2 || cev && p.Macta && !p.Izliyor) return null; if (!cev && on == 0) return null; int k = boy > 0 ? boy : cev && p.TakimBoyu > 0 ? p.TakimBoyu : 1;
            if (k > 1) return k > 3 ? Not("Dolu") : O.katilma.TryGetValue(g, out double t) && Y.Zaman - t < 30 ? Simge("so_tik", "is2", null, "bek").Saydam(.6f) : Simge("so_kat", "is2:" + g, () => Katilma(g));
            return O.Davetli(g) ? Simge("so_tik", "iv:" + g, () => Davet(g), "bek") : Simge("so_arti", "iv:" + g, () => Davet(g));
        }
        static Dugum Bos(string a, string b = null) => Dugum.Sutun(Dugum.Yaz(a, 15.5f, Tip.B7, "#eef1f3").YOrta(), b != null ? Dugum.Yaz(b, 13.5f, Tip.B5, "#b0b8bf").Lh(1.5f).YOrta().Dis(5, 0, 0, 0) : null).Ic(26, 18);
        Dugum[] KisiIsleri(string g, string ad, bool engel)
        {
            var L = new List<Dugum>(); if (A.Arkadaslar.Arkadas(g)) L.Add(Dug("MESAJ", () => KanalAc(g), "ms:" + g)); else if (A.Arkadaslar.IstekGitti(g)) L.Add(Not("İstek gönderildi")); else L.Add(Dug("ARKADAŞ EKLE", () => Iste(g, ad), "rq:" + g));
            if (engel) L.Add(Dug("ENGELLE", () => Engelle(g), "en:" + g)); return L.ToArray();
        }

        // ---------------------------------------------------------------- listeler
        Dugum Govde()
        {
            var L = Dugum.Sutun().Esne().BoyAz(0).Ic(4, 6, (msj && kanal.Length > 0 ? 6 : 30) + Y.GA, 6).Kaydir("soL");
            if (mod == "eng") { foreach (var e in A.Sohbet.Engelliler) { string g = e.Key; L.Ekle(Kart(g, e.Value, "", 0, 1, "", false, Alt("Engellendi"), Dug("ENGELİ KALDIR", () => EngelKaldir(g), "ek:" + g), false, null)); } if (A.Sohbet.Engelliler.Count == 0) L.Ekle(Bos("Engellediğin kimse yok")); return L; }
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
                L.Ekle(Kart(g, a.ad, k != null ? k.Cerceve : "", k != null ? k.Kademe : 0, k != null ? k.Seviye : 1, k != null ? k.Ulke : "", a.r > 0, Alt(a.y, a.r == 2 ? "#ffd23e" : a.r == 1 ? "#7fd08a" : "#8c959d"), sag, true,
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
                L.Ekle(Kart(g, k.Ad, k.Cerceve, k.Kademe, k.Seviye, k.Ulke, k.Cevrimici > 0, Alt(d + " · " + Oge.Once(A.Baglanti.SunucuSaati, s.Zaman), k.Cevrimici == 2 ? "#ffd23e" : k.Cevrimici > 0 ? "#7fd08a" : "#8c959d"), Sag(g, k.Cevrimici, k.TakimBoyu), true, KisiIsleri(g, k.Ad, true), (s.TakimArkadasi ? "Takım arkadaşı" : "Rakip") + " · " + SonMod(s.Mod)));
            }
            if (A.Sohbet.SonOynananlar.Count == 0) L.Ekle(Bos("Bugün gerçek oyuncuyla maçın yok", "Bugün karşılaştığın en çok 10 gerçek oyuncu burada listelenir. Liste her gece 00.00’da (Türkiye saati) sıfırlanır."));
        }
        void KlanListesi(Dugum L)
        {
            var k = A.Klan.Benim; Dugum ac(bool altin) => Dug("KLAN SAYFASI", () => { Kapat(); O.Sayfa("klan"); }, "aj", altin);
            if (k == null) { L.Ekle(Bos("Bir klanın yok", "Klan sayfasından bir klana katılabilir ya da kendi klanını kurabilirsin."), Dugum.Satir(ac(true)).Dagit(Dagit.Orta)); return; }
            L.Ekle(Dugum.Satir(Dugum.Yaz(16, Tip.C7, "#eef1f3", Dugum.P(k.Ad), Dugum.P($" [{k.Etiket}] · {k.Uyeler.Length}/{k.EnCokUye}", Soluk)).Tek().Kucul(1), ac(false)).Dagit(Dagit.Arasi).Diz(Hiza.Orta).Bosluk(8).Ic(6, 6, 8, 6).Kucul(0));
            var S = new List<KlanUyesi>(k.Uyeler); S.RemoveAll(u => u.Kisi.Gid == O.Ben); S.Sort((a, b) => (b.Kisi.Cevrimici > 0 ? 1 : 0) - (a.Kisi.Cevrimici > 0 ? 1 : 0));
            foreach (var u in S)
            {
                var o = u.Kisi; string g = o.Gid; var p = A.Arkadaslar.Kisi(g); var (y, r) = p != null && p.Cevrimici ? Durum(g) : o.Cevrimici == 2 ? ("Maçta", 2) : o.Cevrimici > 0 ? ("Çevrim içi", 1) : ("Çevrim dışı", 0);
                L.Ekle(Kart(g, o.Ad, o.Cerceve, o.Kademe, o.Seviye, o.Ulke, r > 0, Alt(y, r == 2 ? "#ffd23e" : r == 1 ? "#7fd08a" : "#8c959d"), Sag(g, o.Cevrimici, 0), true, KisiIsleri(g, o.Ad, false), Oge.RolAdi(u.Rol)));
            }
            if (S.Count == 0) L.Ekle(Bos("Klanında senden başka üye yok"));
        }
        void Istekler(Dugum L)
        {
            Dugum H(string s) => Dugum.Yaz(s, 13, Tip.C7, Soluk).Lh(1).Dis(4, 2, 6, 2).Kucul(0); Dugum N(string s) => Dugum.Yaz(s, 13, Tip.B5, Soluk).Dis(0, 2, 14, 2).Kucul(0);
            L.Ekle(H("GELEN İSTEKLER")); foreach (var v in gelen) { string g = v.Gid; L.Ekle(Kart(g, v.Ad, "", v.Kademe, v.Seviye, v.Ulke, true, Alt("ID " + g), Dugum.Satir(Dug("KABUL ET", () => { A.Arkadaslar.Kabul(g); Yenile(); }, "ac:" + g, true).Boy(36).Lh(2.88f), Dug("REDDET", () => { A.Arkadaslar.Reddet(g); Yenile(); }, "rj:" + g)).Bosluk(6).Kucul(0), false, null)); }
            if (gelen.Count == 0) L.Ekle(N("Bekleyen istek yok.")); L.Ekle(H("GÖNDERDİKLERİN").Dis(8, 2, 6, 2));
            foreach (var x in A.Arkadaslar.GidenIstekler) { string g = x.Key; L.Ekle(Kart(g, x.Value, "", 0, 1, "", false, Alt("Yanıt bekleniyor"), Dug("GERİ ÇEK", () => { A.Arkadaslar.Cikar(g); Yenile(); }, "gc:" + g), false, null)); }
            if (A.Arkadaslar.GidenIstekler.Count == 0) L.Ekle(N("Yanıt bekleyen isteğin yok."));
        }

        // ---------------------------------------------------------------- yazışma
        Dugum YuzN(string g, string ad, float b) { var k = A.Arkadaslar.Kisi(g); return new Dugum().Kare(b).Kucul(0).Ekle(Oge.Avatar(b, null, g, ad, k != null ? k.Cerceve : ""), k != null && k.Cevrimici ? new Dugum().Kare(11).Kose(6).Zemin("#5fdc7a").Kenar(2, "#14181d").Mutlak(float.NaN, -2, -2) : null); }
        Dugum KisiBasligi()
        {
            string g = kanal, ad = AdBul(g); bool var = A.Sohbet.Ozel.TryGetValue(g, out var o) && o.Iletiler.Count > 0;
            return Dugum.Satir(Dugum.Satir(Dugum.Sim("so_sol", 18)).Ortala().En(36).Boy(44).Kucul(0).Tikla(() => KanalAc("")).Ad("kn"),
                Dugum.Satir(YuzN(g, ad, 36), Dugum.Sutun(Dugum.Yaz(ad, 16, Tip.C7, "#fff").Lh(1.2f).Tek(), Dugum.Yaz(Durum(g).Item1, 12.5f, Tip.B5, Soluk).Lh(1.3f).Tek()).Esne()).Diz(Hiza.Orta).Bosluk(10).Esne().Boy(44).Tikla(() => O.KartAc(g)).Ad("soKi"),
                var ? Cop(() => YazismaSil(g), "ys").Zemin(null) : null).Diz(Hiza.Orta).Bosluk(2).Ic(5, 6).Kucul(0).Zemin("rgba(255,255,255,.05)");
        }
        static Dugum Cop(Action a, string k) => Dugum.Satir(Dugum.Sim("so_cop", 20, "#c9d0d5")).Ortala().En(44).BoyAz(44).Kucul(0).Zemin("rgba(255,255,255,.06)").Tikla(a).Ad(k);
        void Kisiler(Dugum L)
        {
            var S = new List<OzelYazisma>(); foreach (var o in A.Sohbet.Ozel.Values) if (A.Arkadaslar.Arkadas(o.Gid) && o.Iletiler.Count > 0) S.Add(o); if (S.Count == 0) { L.Ekle(Bos("Henüz yazışman yok", "Arkadaşına yazmak için arkadaş listesinde adına, sonra MESAJ’a dokun.")); return; }
            S.Sort((a, b) => b.Iletiler[b.Iletiler.Count - 1].Zaman.CompareTo(a.Iletiler[a.Iletiler.Count - 1].Zaman));
            L.Ekle(Dugum.Satir(Dugum.Satir(Dugum.Sim("so_cop", 20, "#c9d0d5"), Dugum.Yaz("Tümünü sil", 13.5f, Tip.B7, "#c9d0d5").Tek()).Diz(Hiza.Orta).Bosluk(6).Boy(36).Ic(0, 10).Tikla(() => YazismaSil(null)).Ad("hepsi")).Dagit(Dagit.Son).Kucul(0).Dis(0, 0, 3, 0));
            foreach (var o in S)
            {
                string g = o.Gid, ad = AdBul(g); var m = o.Iletiler[o.Iletiler.Count - 1]; bool y = o.Okunmamis > 0;
                L.Ekle(Dugum.Satir(Dugum.Satir(YuzN(g, ad, 36), Dugum.Sutun(Dugum.Yaz(ad, 16, Tip.C7, "#fff").Lh(1.2f).Tek(), Emoji.Yazi((m.Gonderen == O.Ben ? "Sen: " : "") + m.Metin, 12.5f, y ? Tip.B7 : Tip.B5, y ? "#e9eef1" : Soluk, 1.3f, true)).Esne().Kirp(),
                    Dugum.Sutun(Dugum.Yaz(Oge.Saat(m.Zaman), 11, Tip.B5, "#98a1a9").Lh(1).Tek(), y ? Oge.Isaret(o.Okunmamis) : null).Diz(Hiza.Son).Bosluk(4).Kucul(0)).Diz(Hiza.Orta).Bosluk(11).BoyAz(56).Ic(6, 8, 6, 10).Esne().Zemin(KartZemin).Tikla(() => KanalAc(g)).Ad("kn:" + g),
                    Cop(() => YazismaSil(g), "ys:" + g)).Diz(Hiza.Esnet).Bosluk(3).Dis(0, 0, 3, 0).Kucul(0));
            }
        }
        void Iletiler(Dugum L)
        {
            bool genel = kanal == "global"; IReadOnlyList<SohbetIletisi> M = genel ? A.Sohbet.Genel : A.Sohbet.Ozel.TryGetValue(kanal, out var o) ? o.Iletiler : (IReadOnlyList<SohbetIletisi>)gun; if (M.Count == 0) { L.Ekle(Bos(genel ? "Global sohbette henüz mesaj yok" : "İlk mesajı sen yaz")); return; }
            // yeni ileti gelince, en alttaysa altta kalır
            var es = Kok?.Bul("soL"); bool dip = dipKanal != kanal || es == null || es.icerikBoy - es.kayma - es.h < 60; if (dip) kayma["soL"] = 1e6f; dipKanal = kanal; string g0 = "";
            foreach (var m in M)
            {
                bool ben = m.Gonderen == O.Ben, ac = acikIleti == m.No; string d = Oge.GunAy(m.Zaman), f = m.Gonderen, ad = genel ? m.Ad : AdBul(kanal); if (d != g0) { g0 = d; L.Ekle(Dugum.Yaz(d, 12, Tip.B5, "#98a1a9").YOrta().Dis(8, 0).Kucul(0)); } long n = m.No;
                var b = Dugum.Sutun(ben ? null : Dugum.Yaz(ad, 12.5f, Tip.B7, "#7fd08a").Lh(1.3f).Tek(), Emoji.Yazi(m.Metin, 14.5f, Tip.B5, "#eef1f3").Dis(1, 0, 0, 0), Dugum.Yaz(Oge.Saat(m.Zaman), 11, Tip.B5, ben ? "#c3dcdf" : "#98a1a9").Lh(1.35f).Tek()).Ic(6, 10).EnCok(new Olcu(0, 78)).Kucul(1).Zemin(ben ? "#1f5f68" : "rgba(255,255,255,.09)");
                if (ben) b.Kose(6, 0, 6, 6); else b.Kose(0, 6, 6, 6);
                if (ac) b.Ekle(genel ? Dugum.Satir(A.Arkadaslar.Arkadas(f) ? Dug("MESAJ", () => KanalAc(f), "ms:" + f) : A.Arkadaslar.IstekGitti(f) ? Not("İstek gönderildi") : Dug("ARKADAŞ EKLE", () => Iste(f, m.Ad), "rq:" + f, true), Dug("PROFİL", () => O.KartAc(f), "kart:" + f), Dug("ENGELLE", () => Engelle(f), "en:" + f)).Sar().Diz(Hiza.Orta).Bosluk(6).Ic(7, 0, 3, 0) : Dugum.Satir(Dug("SİL", () => Is(() => A.Sohbet.Sil(kanal, n)), "ms1", false, true)).Ic(7, 0, 3, 0));
                var s = Dugum.Satir(ben ? null : YuzN(f, ad, 32).Dis(2, 0, 0, 0), b).Diz(Hiza.Bas).Dagit(ben ? Dagit.Son : Dagit.Bas).Bosluk(8).Dis(0, 0, 8, 0).Kucul(0); if (!ben || !genel) s.Tikla(() => { acikIleti = acikIleti == n ? -1 : n; Yenile(); }, true).Ad("i:" + n); L.Ekle(s);
            }
        }
        Dugum HizliSatir()
        {
            var d = Dugum.Satir().Sar().Bosluk(6).Ic(8, 10, 0, 10).Kucul(0); foreach (var h in Hizli) d.Ekle(Dugum.Yaz(h, 14, Tip.C7, "#eef1f3").Tek().YOrta().Boy(36).Lh(2.57f).Ic(0, 10).Zemin("rgba(255,255,255,.1)").Tikla(() => Gonder(h)).Ad("hz:" + h));
            foreach (var h in Yuzler) d.Ekle(Dugum.Satir(Emoji.Resim(h, 18)).Ortala().Boy(36).Ic(0, 10).Zemin("rgba(255,255,255,.1)").Tikla(() => { yazi += h; Yenile(); }).Ad("hz:" + h)); return d;
        }
        Dugum YaziSatiri() => Dugum.Satir(Dugum.Satir(Dugum.Sim("so_gul", 22)).Ortala().En(44).Boy(38).Kucul(0).Tikla(() => { emo = !emo; Yenile(); }).Ad("emo"), Kutu(Kit.Alan("mesaj", yazi, "Mesaj yaz", s => yazi = s, Sohbet.EnUzun, GirisTuru.Yazi, Gonder)),
            Dugum.Satir(Dugum.Sim("so_gon", 22, "#15181c")).Ortala().En(44).Boy(38).Kucul(0).Zemin("#e8b23a").Tikla(() => Gonder(yazi)).Ad("gonder")).Diz(Hiza.Orta).Bosluk(6).Ic(6, 8, Math.Max(30, 8 + Y.GA), 8).Kucul(0).Zemin("rgba(0,0,0,.28)");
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
