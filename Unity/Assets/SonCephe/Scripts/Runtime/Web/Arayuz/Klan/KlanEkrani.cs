using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>KLAN sayfası (web/ajans.js): arama, katılma, kurma, davetler; klandaysa üyeler ve yetkiler, sohbet, istekler, sıralama, olaylar, düzenleme. Kuralların tamamı sunucudadır.</summary>
    public sealed class KlanEkrani : Sayfa
    {
        static readonly string[] Turler = { "acik", "onay", "kapali" }, TurAd = { "Herkese açık", "Onayla girilir", "Yalnız davetle" };
        const string Sari = "#ffc94d", Soluk = "#b9c1c8"; const string Arka = "radial-gradient(circle at 16% 42%,rgba(92,78,48,.45),transparent 46%),linear-gradient(#171a1e,#0b0d0f)";
        string tab = "", q = "", aranan = "", davet = "", yazi = "", uye, klanId; bool hafta, araniyor, yuklendi; KlanOzet[] bul; KlanTam bak; (KlanOzet[] liste, int benim)? sira; Form kur, duz;
        sealed class Form { public string ad = "", et = "", ac = "", dy = "", tur = "onay"; public int[] lg = { 0, 1, 11 }; }

        public override Konu Konular => Konu.Klan | Konu.Hesap | Konu.Baglanti;
        /// <summary>"uye", "soh", "ist", "sir", "kay", "duz"; klansızken "bul", "dav", "kur", "sir".</summary>
        public void Sekme(string t) { tab = t; bak = null; uye = null; if (t == "sir") sira = null; if (t == "duz") duz = null; kayma.Remove("ajG"); Yukle(); Yenile(); }
        public override void Acildi() => Is(async () => { await A.Klan.Yenile(); yuklendi = true; Yukle(); });
        public override void Geri() { if (bak != null) { bak = null; Yenile(); } else Kapat(); }
        void Yukle() { if (A.Klan.Benim == null && Sec() == "bul" && bul == null) Ara(); if (Sec() == "sir" && sira == null) Sirala(); }
        async void Ara() { if (araniyor) return; araniyor = true; string s = aranan; try { var r = await A.Klan.Ara(s); if (s == aranan) bul = r; } catch (AgHata h) { Y.Uyari(Hata(h)); if (bul == null) bul = Array.Empty<KlanOzet>(); } finally { araniyor = false; if (s != aranan) Ara(); Yenile(); } }
        async void Sirala() { bool h = hafta; try { var r = await A.Klan.Siralama(h); if (h == hafta) sira = r; } catch (AgHata e) { Y.Uyari(Hata(e)); } Yenile(); }
        void Yap(Func<Task> f, string tamam) => Is(async () => { try { await f(); if (tamam != null) Y.Uyari(tamam); } catch (AgHata) { A.Klan.Yenile().ContinueWith(t => { var _ = t.Exception; }, TaskScheduler.Default).GetAwaiter(); throw; } });
        void Sor(string soru, string evet, Func<Task> f, string tamam) => Y.Onayla(soru, evet, async () => { await f(); if (tamam != null) Y.Uyari(tamam); });

        // ---------------------------------------------------------------- sayfa
        string Sec()
        {
            var a = A.Klan.Benim; if (a?.Id != klanId) { klanId = a?.Id; tab = ""; uye = null; bak = null; kur = duz = null; bul = null; }
            bool var = a == null ? tab == "bul" || tab == "dav" || tab == "kur" || tab == "sir" : tab == "uye" || tab == "soh" || tab == "sir" || tab == "kay" || a.Rolum > 0 && (tab == "ist" || tab == "duz");
            if (!var) tab = a != null ? "uye" : A.Klan.GelenDavetler.Length > 0 ? "dav" : "bul"; return tab;
        }
        public override Dugum Ciz()
        {
            if (A == null) return new Dugum(); var a = A.Klan.Benim; if (a == null && !yuklendi) return Kabuk(Baslik("KLAN"), null, A.Baglanti.Bagli ? Kit.Bilgi("Yükleniyor…", true) : Kit.Bilgi("Klanlar oyun sunucusuna bağlıyken açılır"), Arka);
            string t = Sec(); if (a == null && t == "bul" && bul == null) Ara(); if (t == "soh" && a != null && bak == null && A.Klan.Okunmamis > 0) Okundu(); var nav = Dugum.Satir().Bosluk(2).Kucul(0).KenarA(1, "rgba(255,255,255,.12)");
            void N(string k, string ad, int n = 0) { bool s = t == k && bak == null; nav.Ekle(Dugum.Satir(Dugum.Yaz(ad, 15, Tip.C7, s ? "#fff" : Soluk).Lh(1.1f).Tek(), Oge.Isaret(n)).Ortala().Bosluk(6).Ic(0, 12).Boy(44).Buyu(1).Kucul(0).Zemin(s ? "rgba(255,255,255,.07)" : null).KenarA(2, s ? Sari : "transparent").Tikla(() => Sekme(k)).Ad("t:" + k)); }
            if (a != null) { N("uye", "Üyeler"); N("soh", "Sohbet", A.Klan.Okunmamis); if (a.Rolum > 0) N("ist", "İstekler", a.Istekler.Length); N("sir", "Sıralama"); N("kay", "Olaylar"); if (a.Rolum > 0) N("duz", "Düzenle"); }
            else { N("bul", "Klan bul"); N("dav", "Davetler", A.Klan.GelenDavetler.Length); N("kur", "Klan kur"); N("sir", "Sıralama"); }
            var G = Dugum.Sutun().Esne().BoyAz(0).Ic(0, 4, 0, 0).Kaydir("ajG"); if (bak != null) Bak(G); else switch (t) { case "uye": Uyeler(G, a); break; case "soh": SohbetCiz(G, a); break; case "ist": Istekler(G, a); break; case "kay": Olaylar(G, a); break; case "duz": Duzenle(G, a); break; case "dav": Davetler(G); break; case "kur": FormCiz(G, kur ??= new Form(), true, true); break; case "sir": Siralar(G, a); break; default: Bul(G); break; }
            var sag = Dugum.Sutun(nav, G).Esne().Bosluk(6); if (t == "soh" && bak == null) sag.Ekle(Dugum.Satir(Giris("ajmesaj", yazi, "Klanına yaz", s => yazi = s, 160, Gonder).Esne(), Altin("GÖNDER", () => Gonder(yazi), "ajgonder").EnAz(96)).Bosluk(6).Kucul(0));
            return Kabuk(Baslik("KLAN"), null, Dugum.Satir(a != null ? Sol(a) : null, sag).Diz(Hiza.Esnet).Bosluk(10).Ic(6, 0), Arka);
        }

        // ---------------------------------------------------------------- parçalar
        static Dugum D(string ad, Action a, string k, string tur = null) => Dugum.Yaz(ad, 13, Tip.C7, tur == "sade" ? Sari : "#eef1f4").Lh(1.1f).Tek().YOrta().Ara(.2f).Boy(44).Ic(15, 12).Kucul(0).Kose(4)
            .Zemin(tur == "kir" ? "#a8322a" : tur == "sade" ? null : Tema.DugmeZemin).Kenar(1, tur == "kir" ? "#d4584e" : tur == "sade" ? "transparent" : Tema.Cizgi).Tikla(a).Ad(k);
        static Dugum Altin(string ad, Action a, string k) => Dugum.Yaz(ad, 13, Tip.C7, "#1b1305").Lh(1.1f).Tek().YOrta().Ara(.2f).Boy(44).Ic(15, 12).Kucul(0).Kose(4).Zemin(Tema.AltinZemin).Kenar(1, "#ffe39b").Tikla(a).Ad(k);
        static Dugum Giris(string ad, string v, string yer, Action<string> f, int en, Action<string> g = null) { var d = Kit.Alan(ad, v, yer, f, en, GirisTuru.Yazi, g).Boy(44).Ic(0, 12).Zemin("rgba(0,0,0,.42)").Kenar(1, "rgba(255,255,255,.28)").Kose(4); d.giris.tip = Tip.C6; return d; }
        static Dugum Y1(string s, float b, string r = Soluk) => Dugum.Yaz(s, b, Tip.C6, r).Lh(1.3f);
        static Dugum H(string s) => Dugum.Yaz(s, 13, Tip.C7, "#ffd98a").Ara(.8f).Lh(1.3f).Dis(8, 0, 4, 0).Kucul(0);
        static Dugum Bos(string a, string b = null) => Dugum.Sutun(Dugum.Yaz(a, 16, Tip.C7, "#e6eaed").YOrta().Lh(1.3f), b != null ? Y1(b, 14).YOrta() : null).Bosluk(3).Ic(16, 8).Kucul(0);
        static Dugum AdSatiri(string ad, string et) => Dugum.Satir(Dugum.Yaz(ad, 16, Tip.C7, "#eef1f4").Lh(1.2f).Tek().Kucul(1), Dugum.Yaz("[" + et + "]", 13, Tip.C7, Sari).Lh(1.2f).Tek().Kucul(0)).Diz(Hiza.Orta).Bosluk(5);
        static string TurAdi(string t) { int i = Array.IndexOf(Turler, t); return i < 0 ? "" : TurAd[i]; }
        Dugum KartUst(KlanOzet a, params Dugum[] ek) => Dugum.Sutun(Oge.KlanLogo(a.Logo, 74), Dugum.Yaz(a.Ad, 20, Tip.O7, "#eef1f4").Lh(1.1f).YOrta().Dis(2, 0, 0, 0),
            Dugum.Satir(Y1($"[{a.Etiket}] · ID {a.Id}", 13).Tek(), Dugum.Yaz("KOPYALA", 12, Tip.C7, Sari).Tek().YOrta().Boy(30).Lh(2.5f).Ic(0, 6).Dis(-6, 0).Tikla(() => { Y.Cihaz.PanoYaz(a.Id); Y.Uyari("Klan ID kopyalandı"); }).Ad("kop")).Diz(Hiza.Orta)).Diz(Hiza.Orta).Bosluk(3).Kucul(0).Ekle(ek);
        Dugum Satir(KlanOzet a, params Dugum[] sag) => Dugum.Satir(Oge.KlanLogo(a.Logo, 44), Dugum.Sutun(AdSatiri(a.Ad, a.Etiket), Y1(a.DavetEden.Length > 0 && tab == "dav" ? $"{a.DavetEden} seni davet etti · Seviye {a.Seviye} · {a.Uye}/{a.EnCokUye} üye" : $"Seviye {a.Seviye} · {a.Uye}/{a.EnCokUye} üye · {TurAdi(a.Tur)}", 13).Tek()).Esne()).Diz(Hiza.Orta).Bosluk(8).BoyAz(54).Ic(4, 8).Kucul(0).KenarA(1, "rgba(255,255,255,.09)").Ekle(sag);
        Dugum Incele(KlanOzet a) => D("İNCELE", () => Is(async () => { bak = await A.Klan.Bak(a.Id); kayma.Remove("ajG"); }), "bak:" + a.Id);
        Dugum KatilD(KlanOzet a)
        {
            if (A.Klan.Benim != null) return null; bool dolu = a.Uye >= a.EnCokUye; if (a.IstekGonderdim) return D("İSTEĞİ GERİ ÇEK", () => Yap(async () => { await A.Klan.IstekGeriAl(a.Id); bak = null; bul = null; }, "İstek geri çekildi"), "geri:" + a.Id);
            if (a.Tur == "kapali" && !a.DavetliyimBuKlana) return Y1("Davetle girilir", 14).Tek().Kucul(0).Ic(0, 8); return Altin(dolu ? "DOLU" : a.DavetliyimBuKlana || a.Tur == "acik" ? "KATIL" : "İSTEK GÖNDER", () => Katil(a.Id), "katil:" + a.Id).Etkin(!dolu);
        }
        void Katil(string id) => Yap(async () => { await A.Klan.Katil(id); if (A.Klan.Benim != null) Y.Uyari(A.Klan.Benim.Ad + " klanına katıldın"); else { Y.Uyari("İstek gönderildi. Yönetici onaylayınca katılırsın."); bak = null; bul = null; } }, null);
        Dugum Kisi(KlanUyesi u, Dugum alt, Dugum[] sag, bool sec = false)
        {
            var o = u.Kisi; bool ben = o.Gid == O.Ben; return Dugum.Satir(ben ? Oge.Benim(A, 42) : Oge.Avatar(42, null, o.Gid, o.Ad, o.Cerceve), Dugum.Sutun(Dugum.Satir(Oge.Rozet(o.Kademe, 20, false), Oge.Bayrak(o.Ulke, 11), Dugum.Yaz(o.Ad, 16, Tip.C7, "#eef1f4").Lh(1.2f).Tek().Kucul(1),
                u.Rol > 0 ? Dugum.Yaz(Oge.RolAdi(u.Rol), 11.5f, Tip.C7, u.Rol == 2 ? "#1b1305" : "#fff").Lh(1.48f).Tek().Ic(0, 6).Kose(3).Kucul(0).Zemin(u.Rol == 2 ? Sari : "#3f7ff0") : null).Diz(Hiza.Orta).Bosluk(5), alt).Esne()).Diz(Hiza.Orta).Bosluk(8).BoyAz(54).Ic(4, 8).Kucul(0).KenarA(1, "rgba(255,255,255,.09)").Zemin(sec ? "rgba(255,201,77,.1)" : null).Ekle(sag);
        }
        Dugum Sol(KlanTam a)
        {
            Dugum K(string ad, string v) => Dugum.Sutun(Y1(ad, 12).Tek(), Dugum.Yaz(v, 15, Tip.O7, "#fff").Lh(1.2f).Tek()).Ic(4, 6).Zemin("rgba(255,255,255,.06)"); float en = Math.Max(180, Math.Min(300, (Y.En - Y.GS - Y.GR - 20) * .3f)), o = a.SeviyeUst > 0 ? (a.Xp - a.SeviyeAlt) / (float)(a.SeviyeUst - a.SeviyeAlt) : 1;
            return Dugum.Sutun(KartUst(a, Dugum.Sutun(Dugum.Yaz("Seviye " + a.Seviye, 15, Tip.C7, "#eef1f4").Lh(1.3f).YOrta(), Kit.Cubuk(o, 6, "linear-gradient(90deg,#ff9b1f,#ffc94d)", "rgba(255,255,255,.15)", 3), Y1(a.SeviyeUst > 0 ? $"{Kit.Sayi(a.Xp)} / {Kit.Sayi(a.SeviyeUst)} puan" : Kit.Sayi(a.Xp) + " puan · en üst seviye", 13).YOrta()).Bosluk(3).Kendi(Hiza.Esnet).Dis(3, 0, 0, 0)),
                new Dugum().Izgara(-1, -1, -1).Bosluk(4).Dis(8, 0, 0, 0).Kucul(0).Ekle(K("Sıra", a.Sira + "."), K("Üye", a.Uye + "/" + a.EnCokUye), K("Çevrim içi", a.CevrimiciUye.ToString()), K("Bu hafta", Kit.Sayi(a.HaftaPuani)), K("Maç", Kit.Sayi(a.ToplamMac)), K("Galibiyet", Kit.Sayi(a.ToplamGalibiyet))),
                a.Duyuru.Length > 0 ? Dugum.Sutun(Dugum.Yaz("DUYURU", 13, Tip.C7, Sari).Ara(.8f).Lh(1.3f), Y1(a.Duyuru, 14, "#d5dbe0")).Ic(7, 9).Dis(8, 0, 0, 0).Kucul(0).Zemin("rgba(255,201,77,.13)") : null, a.Aciklama.Length > 0 ? Y1(a.Aciklama, 14, "#d5dbe0").Dis(8, 0, 0, 0).Kucul(0) : null,
                D("KLANDAN AYRIL", () => Ayril(a), "ayril").Zemin(null).Kenar(1, "rgba(226,87,76,.6)").Dis(10, 0, 0, 0)).En(en).Kucul(0).Ic(8, 10).Zemin("rgba(0,0,0,.28)").Kaydir("ajSol");
        }
        void Ayril(KlanTam a) { bool tek = a.Uye == 1; Sor(tek ? "Klanda senden başka üye yok. Ayrılırsan klan kapanır." : a.Rolum == 2 ? "Klan liderisin. Ayrılırsan sahiplik en eski yöneticiye, yönetici yoksa en eski üyeye geçer." : a.Ad + " klanından ayrılmak istiyor musun?", "Ayrıl", () => A.Klan.Ayril(), tek ? "Klan kapandı" : "Klandan ayrıldın"); }

        // ---------------------------------------------------------------- klandaki sekmeler
        void Uyeler(Dugum G, KlanTam a)
        {
            if (a.Rolum > 0) G.Ekle(Dugum.Satir(Giris("davet", davet, "Davet et: kullanıcı adı veya oyuncu ID", s => davet = s, 20, _ => DavetEt()).Esne(), Altin("DAVET ET", DavetEt, "davetet").EnAz(96)).Bosluk(6).Dis(0, 0, 4, 0).Kucul(0));
            foreach (var u in a.Uyeler)
            {
                string g = u.Kisi.Gid; bool ben = g == O.Ben, sec = uye == g && !ben; int on = u.Kisi.Cevrimici;
                var alt = Dugum.Yaz(13, Tip.C6, Soluk, Dugum.P(on == 2 ? "Maçta" : on > 0 ? "Lobide" : u.SonGorulme > 0 ? Oge.Once(A.Baglanti.SunucuSaati, u.SonGorulme) : "Çevrim dışı", on == 2 ? "#ffb65c" : on > 0 ? "#7de07f" : null), Dugum.P($" · {Kit.Sayi(u.Xp)} puan · {Kit.Sayi(u.Oldurme)} etkisiz")).Lh(1.3f).Tek();
                G.Ekle(Kisi(u, alt, new[] { ben ? Y1("Sen", 14).Kucul(0).Ic(0, 8) : Dugum.Satir(Dugum.Sim("ok_yukari", 12, Sari).Don(sec ? 0 : 180)).Ortala().Kare(44).Kucul(0).Tikla(() => { uye = sec ? null : g; Yenile(); }).Ad("ac:" + g) }, sec)); if (!sec) continue;
                G.Ekle(Dugum.Satir(D("PROFİL", () => O.KartAc(g), "kart"), on == 1 ? Altin("TAKIMA DAVET ET", () => Yap(async () => { if (A.Lobi.TakimKodu == null) A.Lobi.TakimaKatil(AgArac.TakimKodu(), O.Ben); await A.Klan.TakimaDavet(g); }, "Takım daveti gönderildi"), "takim") : null,
                    a.Rolum == 2 ? D(u.Rol > 0 ? "YÖNETİCİLİĞİ AL" : "YÖNETİCİ YAP", () => Yap(() => A.Klan.RolVer(g, u.Rol > 0 ? 0 : 1), u.Rol > 0 ? "Yöneticilik alındı" : "Yönetici yapıldı"), "rol") : null, a.Rolum == 2 ? D("SAHİPLİĞİ DEVRET", () => Sor($"Klan sahipliği {u.Kisi.Ad} adlı oyuncuya geçsin mi? Sen yönetici olarak kalırsın.", "Devret", () => A.Klan.Devret(g), "Sahiplik devredildi"), "dev") : null,
                    a.Rolum > u.Rol ? D("ÇIKAR", () => Sor(u.Kisi.Ad + " klandan çıkarılsın mı?", "Çıkar", () => A.Klan.Cikar(g), "Üye çıkarıldı"), "cik", "kir") : null).Sar().Bosluk(6).Ic(7, 8, 9, 8).Kucul(0).Zemin("rgba(255,201,77,.1)").KenarA(1, "rgba(255,255,255,.09)"));
            }
        }
        void DavetEt() { string v = davet.Trim(); if (v.Length == 0) return; Yap(async () => { await A.Klan.DavetEtAra(v); davet = ""; }, "Davet gönderildi"); }
        async void Okundu() { try { await A.Klan.Okundu(); } catch (AgHata) { } }
        async void Gonder(string s) { s = (s ?? "").Trim(); if (s.Length == 0) return; yazi = ""; Yenile(); try { await A.Klan.Yaz(s); } catch (AgHata h) { if (yazi.Length == 0) yazi = s; Y.Uyari(Hata(h)); Yenile(); } }
        bool sohbetteydi;
        void SohbetCiz(Dugum G, KlanTam a)
        {
            if (a.Iletiler.Count == 0) { G.Ekle(Bos("Henüz mesaj yok", "İlk mesajı sen yaz.")); return; } var es = Kok?.Bul("ajG"); if (!sohbetteydi || es == null || es.icerikBoy - es.kayma - es.h < 80) kayma["ajG"] = 1e6f; sohbetteydi = true; string g0 = "";
            G.Bosluk(5).Ekle(Dugum.Bos().Kucul(0)); foreach (var m in a.Iletiler)
            {
                bool ben = m.Gonderen == O.Ben; string g = Oge.GunAy(m.Zaman); if (g != g0) { g0 = g; G.Ekle(Dugum.Yaz(g, 12, Tip.C6, "#aeb6bd").YOrta().Lh(1.3f).Dis(6, 0, 0, 0).Kucul(0)); }
                G.Ekle(Dugum.Satir(Dugum.Sutun(ben ? null : Dugum.Yaz(m.Ad, 13, Tip.C7, Sari).Lh(1.3f).Tek(), Emoji.Yazi(m.Metin, 16, Tip.C6, "#eef1f4", 1.3f), Dugum.Yaz(Oge.Saat(m.Zaman), 11.5f, Tip.C6, "#c3cad0").Lh(1.3f).YSag()).EnCok(new Olcu(0, 78)).Ic(5, 9).Kose(7).Zemin(ben ? "rgba(70,120,74,.6)" : "rgba(255,255,255,.09)")).Dagit(ben ? Dagit.Son : Dagit.Bas).Kucul(0));
            }
        }
        void Istekler(Dugum G, KlanTam a)
        {
            G.Ekle(H("KATILMA İSTEKLERİ")); if (a.Istekler.Length == 0) G.Ekle(Bos("Bekleyen istek yok"));
            foreach (var u in a.Istekler) { string g = u.Kisi.Gid; u.Rol = 0; G.Ekle(Kisi(u, Y1($"{Kit.Sayi(u.Mac)} maç · {Kit.Sayi(u.Oldurme)} etkisiz · {Oge.Once(A.Baglanti.SunucuSaati, u.Katilma)}", 13).Tek(), new[] { D("PROFİL", () => O.KartAc(g), "kart:" + g), Altin("KABUL ET", () => Yap(() => A.Klan.IstekKabul(g), "Üye kabul edildi"), "kabul:" + g), D("REDDET", () => Yap(() => A.Klan.IstekReddet(g), "İstek reddedildi"), "ret:" + g) })); }
            G.Ekle(H("GÖNDERİLEN DAVETLER")); if (a.Davetler.Length == 0) G.Ekle(Bos("Yanıt bekleyen davet yok"));
            foreach (var u in a.Davetler) { string g = u.Kisi.Gid; G.Ekle(Dugum.Satir(Dugum.Sutun(Dugum.Yaz(u.Kisi.Ad, 16, Tip.C7, "#eef1f4").Lh(1.2f).Tek(), Y1(Oge.Once(A.Baglanti.SunucuSaati, u.Katilma), 13)).Esne(), D("GERİ ÇEK", () => Yap(() => A.Klan.DavetGeriAl(g), "Davet geri çekildi"), "dgeri:" + g)).Diz(Hiza.Orta).Bosluk(8).BoyAz(54).Ic(4, 8).Kucul(0).KenarA(1, "rgba(255,255,255,.09)")); }
        }
        void Olaylar(Dugum G, KlanTam a) { if (a.Kayitlar.Length == 0) G.Ekle(Bos("Henüz olay yok")); foreach (var (z, m) in a.Kayitlar) G.Ekle(Dugum.Satir(Y1(m, 14, "#eef1f4").Kucul(1), Y1(Oge.Once(A.Baglanti.SunucuSaati, z), 12, "#aeb6bd").Tek().Kucul(0)).Dagit(Dagit.Arasi).Bosluk(10).Ic(8).Kucul(0).KenarA(1, "rgba(255,255,255,.08)")); }
        void Duzenle(Dugum G, KlanTam a)
        {
            duz ??= new Form { ad = a.Ad, et = a.Etiket, ac = a.Aciklama, dy = a.Duyuru, tur = a.Tur, lg = (int[])a.Logo.Clone() }; FormCiz(G, duz, false, a.Rolum == 2);
            if (a.Rolum == 2) G.Ekle(Dugum.Satir(Y1("Klanı kapatırsan üyeler, sohbet ve puanlar silinir. Geri alınamaz.", 14, "#ffc2bb").Esne(), D("KLANI KAPAT", () => Y.Ac(new KlanKapatma { klan = a.Ad }), "kapat", "kir")).Diz(Hiza.Orta).Bosluk(10).Ic(8, 10).Dis(10, 0, 0, 0).Kucul(0).Kenar(1, "rgba(226,87,76,.5)"));
        }
        void FormCiz(Dugum G, Form f, bool yeni, bool adli)
        {
            Dugum Secim(string baslik, int kac, Func<int, Dugum> uret) { var d = Dugum.Satir().Sar().Bosluk(4); for (int i = 0; i < kac; i++) d.Ekle(uret(i)); return Dugum.Sutun(Y1(baslik, 14).Dis(4, 0, 2, 0), d); }
            Dugum Renk(int k, int i) { bool s = f.lg[k] == i; return new Dugum().Kare(32).Kose(16).Kucul(0).Zemin(Oge.KlanRenk[i]).Kenar(1, "rgba(255,255,255,.12)").Ekle(s ? new Dugum().Mutlak(-4, -4, -4, -4).Kose(20).Kenar(2, Sari) : null).Tikla(() => { f.lg[k] = i; Yenile(); }).Ad("lg:" + k + ":" + i); }
            Dugum Alan(string baslik, string ad, string v, string yer, int en, Action<string> g) => Dugum.Sutun(Y1(baslik, 13), Giris(ad, v, yer, g, en)).Bosluk(2);
            var tur = Dugum.Satir(Y1("Katılma", 13).Kucul(0)).Sar().Diz(Hiza.Orta).Bosluk(6); for (int i = 0; i < 3; i++) { string t = Turler[i]; bool s = f.tur == t; tur.Ekle(D(TurAd[i], () => { f.tur = t; Yenile(); }, "tur:" + t).Zemin(s ? Sari : "rgba(255,255,255,.06)").Kenar(1, s ? Sari : "rgba(255,255,255,.18)")); if (s) tur.cocuk[tur.cocuk.Count - 1].renk = "#1b1305"; }
            var sag = Dugum.Sutun().Bosluk(7).Esne(1.08f); if (adli) sag.Ekle(Dugum.Satir(Alan("Klan adı", "ad", f.ad, "3-20 karakter", 20, s => f.ad = s).Esne(1.75f), Alan("Etiket", "et", f.et, "2-5 harf", 5, s => f.et = s).Esne()).Bosluk(7)); sag.Ekle(Alan("Açıklama", "ac", f.ac, "Klanını tanıt", 140, s => f.ac = s)); if (!yeni) sag.Ekle(Alan("Duyuru", "dy", f.dy, "Üyelerin göreceği duyuru", 200, s => f.dy = s));
            sag.Ekle(tur, Altin(yeni ? "KLANI KUR" : "KAYDET", () => Kaydet(f, yeni, adli), "kaydet").Etkin(!Mesgul));
            G.Ekle(Dugum.Satir(Dugum.Satir(Oge.KlanLogo(f.lg, 84), Dugum.Sutun(Secim("Simge", Oge.KlanSimgeSayisi, i => { bool s = f.lg[0] == i; return Dugum.Satir(Oge.KlanLogo(new[] { i, f.lg[1], f.lg[2] }, 30)).Ortala().Kare(38).Kucul(0).Kose(4).Zemin("rgba(255,255,255,.05)").Kenar(s ? 2 : 1, s ? Sari : "rgba(255,255,255,.12)").Tikla(() => { f.lg[0] = i; Yenile(); }).Ad("lg:0:" + i); }),
                Secim("Simge rengi", 12, i => Renk(1, i)), Secim("Zemin rengi", 12, i => Renk(2, i))).Esne()).Diz(Hiza.Bas).Bosluk(10).Esne(), sag).Diz(Hiza.Bas).Bosluk(14).Ic(4, 2, 8, 2).Kucul(0));
        }
        void Kaydet(Form f, bool yeni, bool adli) => Yap(async () => { var b = new KlanBicimi { Aciklama = f.ac, Tur = f.tur, Logo = f.lg }; if (adli) { b.Ad = f.ad; b.Etiket = f.et; } if (yeni) await A.Klan.Kur(b); else { b.Duyuru = f.dy; await A.Klan.Duzenle(b); duz = null; } }, yeni ? "Klanın kuruldu" : "Kaydedildi");

        // ---------------------------------------------------------------- klansız sekmeler ve sıralama
        void Bul(Dugum G)
        {
            void Ac() { aranan = q.Trim(); bul = null; Ara(); Yenile(); }
            G.Ekle(Dugum.Satir(Giris("klanara", q, "Klan adı, etiketi veya 6 haneli ID", s => q = s, 20, _ => Ac()).Esne(), Altin("ARA", Ac, "klanbul").EnAz(96)).Bosluk(6).Dis(0, 0, 4, 0).Kucul(0));
            if (A.Klan.Isteklerim.Length > 0) { G.Ekle(H("BEKLEYEN İSTEKLERİN")); foreach (var a in A.Klan.Isteklerim) { a.IstekGonderdim = true; G.Ekle(Satir(a, Incele(a), KatilD(a))); } }
            G.Ekle(H(aranan.Length > 0 ? "SONUÇLAR" : "ÖNERİLEN KLANLAR")); if (bul == null) G.Ekle(Bos("Aranıyor…")); else if (bul.Length == 0) G.Ekle(aranan.Length > 0 ? Bos("Bu adla klan bulunamadı", "İlk klanı sen kurabilirsin.") : Bos("Henüz klan yok", "İlk klanı sen kurabilirsin.")); else foreach (var a in bul) G.Ekle(Satir(a, Incele(a), KatilD(a)));
        }
        void Davetler(Dugum G)
        {
            if (A.Klan.GelenDavetler.Length == 0) G.Ekle(Bos("Davetin yok", "Bir klan yöneticisi seni davet ederse burada görünür."));
            foreach (var a in A.Klan.GelenDavetler) G.Ekle(Satir(a, Incele(a), Altin("KATIL", () => Katil(a.Id), "katil:" + a.Id), D("REDDET", () => Yap(() => A.Klan.DavetReddet(a.Id), "Davet reddedildi"), "dret:" + a.Id)));
        }
        static readonly string[] SiraRenk = { "#ffd65a", "#dfe7ef", "#e0a071" };
        void Siralar(Dugum G, KlanTam ben)
        {
            Dugum T(string ad, bool h) { bool s = hafta == h; var d = D(ad, () => { hafta = h; sira = null; Sirala(); Yenile(); }, h ? "st:hafta" : "st:toplam").Zemin(s ? Sari : "rgba(255,255,255,.06)").Kenar(1, s ? Sari : "rgba(255,255,255,.18)"); if (s) d.renk = "#1b1305"; return d; }
            G.Ekle(Dugum.Satir(T("Genel", false), T("Bu hafta", true), sira?.benim > 0 ? Y1($"Klanın {sira.Value.benim}. sırada", 13) : null).Diz(Hiza.Orta).Bosluk(6).Kucul(0)); if (sira == null) { G.Ekle(Bos("Yükleniyor…")); return; } var L = sira.Value.liste; if (L.Length == 0) G.Ekle(Bos("Sıralamada klan yok"));
            for (int i = 0; i < L.Length; i++) { var a = L[i]; G.Ekle(Dugum.Satir(Dugum.Yaz((i + 1).ToString(), 18, Tip.O7, i < 3 ? SiraRenk[i] : "#eef1f4").Tek().YOrta().En(30).Kucul(0), Oge.KlanLogo(a.Logo, 38), Dugum.Sutun(AdSatiri(a.Ad, a.Etiket), Y1($"Seviye {a.Seviye} · {a.Uye}/{a.EnCokUye} üye · {a.SahipAd}", 13).Tek()).Esne(), Dugum.Yaz(Kit.Sayi(hafta ? a.HaftaPuani : a.Xp), 16, Tip.O7, "#eef1f4").Tek().Kucul(0), Incele(a)).Diz(Hiza.Orta).Bosluk(8).BoyAz(54).Ic(4, 8).Kucul(0).KenarA(1, "rgba(255,255,255,.09)").Zemin(ben != null && a.Id == ben.Id ? "rgba(255,201,77,.1)" : null)); }
        }
        void Bak(Dugum G)
        {
            var b = bak; G.Ekle(Dugum.Satir(Dugum.Sim("so_sol", 11, Sari), Dugum.Yaz("LİSTEYE DÖN", 13, Tip.C7, Sari).Tek()).Diz(Hiza.Orta).Bosluk(4).Ic(0, 6).Boy(44).Kendi(Hiza.Bas).Kucul(0).Tikla(Geri).Ad("listeye"), KartUst(b, Y1($"Seviye {b.Seviye} · {Kit.Sayi(b.Xp)} puan · {b.Sira}. sıra · {b.Uye}/{b.EnCokUye} üye · {TurAdi(b.Tur)}", 13).YOrta(), b.Aciklama.Length > 0 ? Y1(b.Aciklama, 14, "#eef1f4").YOrta().Dis(4, 0) : null, KatilD(b)).Ic(4, 0), H("ÜYELER"));
            foreach (var u in b.Uyeler) { string g = u.Kisi.Gid; G.Ekle(Kisi(u, Y1(Kit.Sayi(u.Xp) + " puan", 13), g == O.Ben ? null : new[] { D("PROFİL", () => O.KartAc(g), "kart:" + g) })); }
        }
    }

    /// <summary>Klanı kapatma: onay için klanın adı yazılır.</summary>
    public sealed class KlanKapatma : OyunEkrani
    {
        public string klan = ""; string ad = "", hata; public override bool Kaplar => false; public override int Kat => 150;
        public override Dugum Ciz() => Dugum.Sutun(Dugum.Sutun(Dugum.Yaz(klan + " klanı kalıcı olarak kapanacak. Onaylamak için klan adını yaz.", 14, Tip.B5, "#fff").Lh(1.4f), Kit.Alan("kapatad", ad, "", s => ad = s, 20), Dugum.Yaz(hata ?? " ", 12, Tip.B5, "#ff9d8f"),
            Dugum.Satir(Kit.Dugme("Vazgeç", Kapat, 38), Kit.AltinDugme("Kapat", () => Is(async () => { hata = null; await A.Klan.Dagit(ad.Trim()); Y.Uyari("Klan kapatıldı"); Kapat(); }, h => hata = h), 38).Etkin(!Mesgul).Ad("kapatevet")).Dagit(Dagit.Son).Bosluk(8)).Bosluk(8).Ic(16, 18).En(340).EnCok(new Olcu(0, 92)).Zemin("#1b1f24").Kose(4).Tikla(() => { }, true)).Ortala().Zemin("rgba(6,8,10,.62)").Mutlak(0, 0, 0, 0);
    }
}
