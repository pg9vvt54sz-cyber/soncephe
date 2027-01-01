using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>KLAN sayfası (web/ajans.js): arama, katılma, kurma, davetler; klandaysa üyeler ve yetkiler, sohbet, istekler, sıralama, olaylar, düzenleme. Kuralların tamamı sunucudadır.</summary>
    public sealed class KlanEkrani : TasarimEkrani
    {
        static readonly string[] Turler = { "acik", "onay", "kapali" }, TurAd = { "Herkese açık", "Onayla girilir", "Yalnız davetle" };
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
        /// <summary>Eski ölçüler (telefonda px) tasarım ölçüsüne.</summary>
        float P(float px) => px * 2.2f * u;
        public override Dugum Ciz()
        {
            Olc(); if (A == null) return new Dugum(); var a = A.Klan.Benim; var K = new Dugum().Dolu().Ekle(Arka("Arayuz/Lobi/tas_klan"), UstSerit("Klan")); float x0 = X0 + 12, x1 = X1 - 44, son = Alt - 2;
            if (a == null && !yuklendi) return K.Ekle(Koy(Pano().Ekle((A.Baglanti.Bagli ? Kit.Bilgi("Yükleniyor…", true) : Kit.Bilgi("Klanlar oyun sunucusuna bağlıyken açılır")).Dolu()), x0, 175, x1 - x0, son - 175));
            string t = Sec(); if (a == null && t == "bul" && bul == null) Ara(); if (t == "soh" && a != null && bak == null && A.Klan.Okunmamis > 0) Okundu(); var nav = Dugum.Satir().Boy(70 * u).Kucul(0).KenarA(1, "rgba(217,176,106,.55)");
            void N(string k, string ad, int n = 0) { bool s = t == k && bak == null; nav.Ekle(Dugum.Satir(T(ad, 31, s ? "#fff" : Krem), Oge.Isaret(n)).Ortala().Bosluk(8 * u).Esne().Tikla(() => Sekme(k)).Ad("t:" + k).Ekle(s ? AltCizgi(0, 0, -2) : null)); }
            if (a != null) { N("uye", "Üyeler"); N("soh", "Sohbet", A.Klan.Okunmamis); if (a.Rolum > 0) N("ist", "İstekler", a.Istekler.Length); N("sir", "Sıralama"); N("kay", "Olaylar"); if (a.Rolum > 0) N("duz", "Düzenle"); }
            else { N("bul", "Klan Bul"); N("dav", "Davetler", A.Klan.GelenDavetler.Length); N("kur", "Klan Kur"); N("sir", "Sıralama"); }
            var ust = Dugum.Sutun().Kucul(0); var G = Dugum.Sutun().Esne().BoyAz(0).Ic(0, 32 * u, 0, 0).Kaydir("ajG"); if (bak != null) Bak(G); else switch (t) { case "uye": Uyeler(ust, G, a); break; case "soh": SohbetCiz(G, a); break; case "ist": Istekler(G, a); break; case "kay": Olaylar(G, a); break; case "duz": Duzenle(G, a); break; case "dav": Davetler(G); break; case "kur": FormCiz(G, kur ??= new Form(), true, true); break; case "sir": Siralar(ust, G, a); break; default: Bul(ust, G); break; }
            var sag = Dugum.Sutun(nav, ust, Dugum.Satir(G, KaydirmaCubugu(G).En(9 * u).Kose(4 * u).Kucul(0).Dis(4 * u, 0)).Diz(Hiza.Esnet).Esne().BoyAz(0)); if (t == "soh" && bak == null) sag.Ekle(Dugum.Satir(Giris("ajmesaj", yazi, "Klanına yaz", s => yazi = s, 160, Gonder).Esne(), Davet("GÖNDER", "so_gon", () => Gonder(yazi), "ajgonder")).Diz(Hiza.Orta).Bosluk(22 * u).Dis(10 * u, 0, 12 * u, 0).Kucul(0));
            float sx = a != null ? x0 + 512 : x0, sy = a != null ? 192 : 130; if (a != null) Sol(K, a, x0, son); return K.Ekle(Koy(Pano().Ekle(sag.Mutlak(0, 15 * u, 14 * u, 24 * u)), sx, sy, x1 - sx, son - 3 - sy));
        }

        // ---------------------------------------------------------------- parçalar
        Dugum D(string ad, Action a, string k, string tur = null) => Dg(ad, a, tur == "kir" ? 3 : 0, 26).Boy(Math.Max(28, 56 * u)).Ic(0, 20 * u).Ad(k);
        Dugum Altin(string ad, Action a, string k) => Dg(ad, a, 1, 27).Boy(Math.Max(28, 56 * u)).Ic(0, 22 * u).Ad(k);
        /// <summary>Kırmızı parlak düğme: simge, dikme, yazı.</summary>
        Dugum Davet(string ad, string sim, Action a, string k) => Dugum.Satir(Dugum.Sim(sim, 42 * u, "#fff"), Dikme(36, "#ffc46a"), T(ad, 32, "#ffe9c4").YGolge(G2)).Ortala().Bosluk(20 * u).En(281 * u).Boy(Math.Max(28, 62 * u)).Kucul(0).Kose(8 * u).Zemin("linear-gradient(#e03016,#b30e06)").Kenar(Math.Max(1.4f, 2.8f * u), "#ffa53a").Golge("0 0 9px rgba(255,90,20,.7)").Tikla(a).Ad(k);
        Dugum Giris(string ad, string v, string yer, Action<string> f, int en, Action<string> g = null, string sim = null)
        {
            var q = new GirisAlani { deger = v ?? "", yer = yer, degisti = f, gonder = g, enCok = en }; if (sim == null) return AlanKutu(q, ad, null, 62, false, false, null, 29).Boy(Math.Max(28, 62 * u));
            var d = AlanKutu(q, ad, null, 62, false, false, Dugum.Satir(Dugum.Sim(sim, 42 * u, Krem)).Ortala().En(74 * u).Mutlak(0, float.NaN, 0, 0), 29).Boy(Math.Max(28, 62 * u)); d.cocuk[0].Ic(0, 12 * u, 0, 70 * u); return d;
        }
        Dugum Y1(string s, float b, string r = "#c9ccc6") => Dugum.Yaz(s, P(b), Tip.C6, r).Lh(1.3f);
        Dugum H(string s) => Dugum.Yaz(s, P(13), Tip.C7, Sari).Ara(.4f).Lh(1.3f).Dis(14 * u, 0, 6 * u, 0).Kucul(0);
        Dugum Bos(string a, string b = null) => Dugum.Sutun(Dugum.Yaz(a, P(16), Tip.C7, Krem).YOrta().Lh(1.3f), b != null ? Y1(b, 14).YOrta() : null).Bosluk(3).Ic(36 * u, 16 * u).Kucul(0);
        const string Ayrac = "rgba(217,176,106,.6)";
        Dugum AdSatiri(string ad, string et) => Dugum.Satir(Dugum.Yaz(ad, P(16), Tip.C7, Krem).Lh(1.2f).Tek().Kucul(1), Dugum.Yaz("[" + et + "]", P(13), Tip.C7, Sari).Lh(1.2f).Tek().Kucul(0)).Diz(Hiza.Orta).Bosluk(5);
        static string TurAdi(string t) { int i = Array.IndexOf(Turler, t); return i < 0 ? "" : TurAd[i]; }
        Dugum Kopya(KlanOzet a) => Dugum.Satir(Y1($"[{a.Etiket}] · ID {a.Id}", 12.5f).Tek(), Dugum.Satir(Dugum.Sim("ay_kopya", 28 * u, Sari), T("KOPYALA", 27, Sari)).Diz(Hiza.Orta).Bosluk(10 * u).Ic(6 * u, 8 * u).Tikla(() => { Y.Cihaz.PanoYaz(a.Id); Y.Uyari("Klan ID kopyalandı"); }).Ad("kop")).Ortala().Bosluk(14 * u);
        /// <summary>Sancak ve defneli kalkan; içinde klanın kendi simgesi, kendi renkleriyle.</summary>
        Dugum Arma(int[] l, float k)
        {
            int s = l != null && l.Length > 0 && l[0] >= 0 && l[0] < Oge.KlanSimgeSayisi ? l[0] : 0, r = l != null && l.Length > 1 && l[1] >= 0 && l[1] < 12 ? l[1] : 0, z = l != null && l.Length > 2 && l[2] >= 0 && l[2] < 12 ? l[2] : 11; float e = 328 * k * u, y = 192 * k * u, b = 128 * k * u;
            return new Dugum().En(e).Boy(y).Kucul(0).Ekle(Dugum.Res("Arayuz/Lobi/tas_arma", Sigdir.Doldur).Dolu(), z == 11 ? null : new Dugum().En(118 * k * u).Boy(130 * k * u).Mutlak(42 * k * u, float.NaN, float.NaN, 105 * k * u).Zemin(Oge.KlanRenk[z]).Saydam(.6f).Cokgen((w, h) => new[] { w * .5f, 0, w, h * .16f, w, h * .6f, w * .87f, h * .8f, w * .5f, h, w * .13f, h * .8f, 0, h * .6f, 0, h * .16f }),
                Dugum.Sim("klan_s" + s, b, Oge.KlanRenk[r == 11 && z == 11 ? 0 : r]).Mutlak(104 * k * u - b / 2, float.NaN, float.NaN, 164 * k * u - b / 2));
        }
        Dugum KartUst(KlanOzet a, params Dugum[] ek) => Dugum.Sutun(Arma(a.Logo, .8f), Dugum.Yaz(a.Ad, 48 * u, Tip.C7, Krem).Lh(1.1f).YOrta().Dis(4 * u, 0, 0, 0), Kopya(a)).Diz(Hiza.Orta).Bosluk(4 * u).Kucul(0).Ekle(ek);
        Dugum Satir(KlanOzet a, params Dugum[] sag) => Dugum.Satir(Oge.KlanLogo(a.Logo, 84 * u), Dugum.Sutun(AdSatiri(a.Ad, a.Etiket), Y1(a.DavetEden.Length > 0 && tab == "dav" ? $"{a.DavetEden} seni davet etti · Seviye {a.Seviye} · {a.Uye}/{a.EnCokUye} üye" : $"Seviye {a.Seviye} · {a.Uye}/{a.EnCokUye} üye · {TurAdi(a.Tur)}", 13).Tek()).Esne()).Diz(Hiza.Orta).Bosluk(16 * u).BoyAz(103 * u).Ic(4 * u, 8 * u).Kucul(0).KenarA(1, Ayrac).Ekle(sag);
        Dugum Incele(KlanOzet a) => D("İNCELE", () => Is(async () => { bak = await A.Klan.Bak(a.Id); kayma.Remove("ajG"); }), "bak:" + a.Id);
        Dugum KatilD(KlanOzet a)
        {
            if (A.Klan.Benim != null) return null; bool dolu = a.Uye >= a.EnCokUye; if (a.IstekGonderdim) return D("İSTEĞİ GERİ ÇEK", () => Yap(async () => { await A.Klan.IstekGeriAl(a.Id); bak = null; bul = null; }, "İstek geri çekildi"), "geri:" + a.Id);
            if (a.Tur == "kapali" && !a.DavetliyimBuKlana) return Y1("Davetle girilir", 14).Tek().Kucul(0).Ic(0, 8); return Altin(dolu ? "DOLU" : a.DavetliyimBuKlana || a.Tur == "acik" ? "KATIL" : "İSTEK GÖNDER", () => Katil(a.Id), "katil:" + a.Id).Etkin(!dolu);
        }
        void Katil(string id) => Yap(async () => { await A.Klan.Katil(id); if (A.Klan.Benim != null) Y.Uyari(A.Klan.Benim.Ad + " klanına katıldın"); else { Y.Uyari("İstek gönderildi. Yönetici onaylayınca katılırsın."); bak = null; bul = null; } }, null);
        Dugum Kisi(KlanUyesi u, Dugum alt, Dugum[] sag, bool sec = false)
        {
            var o = u.Kisi; bool ben = o.Gid == O.Ben; float ab = 94 * this.u; return Dugum.Satir(Dugum.Satir(ben ? Oge.Benim(A, ab) : Oge.Avatar(ab, null, o.Gid, o.Ad, o.Cerceve)).Ortala().En(102 * this.u).Kucul(0).Tikla(() => O.ProfilAc(o.Gid)).Ad("pr:" + o.Gid), Dugum.Sutun(Dugum.Satir(Oge.Rozet(o.Kademe, 42 * this.u, false), Oge.Bayrak(o.Ulke, 24 * this.u), T(o.Ad, 36).Kucul(1),
                u.Rol > 0 ? T(Oge.RolAdi(u.Rol), 25, u.Rol == 2 ? "#1b1305" : "#fff").YOrta().Ic(4 * this.u, 13 * this.u).Kose(5 * this.u).Kucul(0).Zemin(u.Rol == 2 ? "#ffbf36" : "#2f6fe8") : null).Diz(Hiza.Orta).Bosluk(13 * this.u), alt).Esne().Tikla(() => O.ProfilAc(o.Gid)).Ad("pa:" + o.Gid)).Diz(Hiza.Orta).Bosluk(20 * this.u).BoyAz(103 * this.u).Ic(2 * this.u, 8 * this.u).Kucul(0).KenarA(1, Ayrac).Zemin(sec ? "rgba(255,181,42,.1)" : null).Ekle(sag);
        }
        /// <summary>Sol pano: sancak, ad, seviye, sayılar, ayrıl.</summary>
        void Sol(Dugum K, KlanTam a, float x, float son)
        {
            Dugum S(string ad, string v) => Dugum.Sutun(T(ad, 26, Krem, Tip.C6), T(v, 38, "#fff")).Dagit(Dagit.Orta).Ic(0, 0, 0, 19 * u); float o = a.SeviyeUst > 0 ? (a.Xp - a.SeviyeAlt) / (float)(a.SeviyeUst - a.SeviyeAlt) : 1, h = son - 175; var p = Koy(Pano(), x, 175, 500, h);
            p.Ekle(Koy(Arma(a.Logo, 1), 94, -59, 328, 192), Koy(Dugum.Yaz(a.Ad, (a.Ad.Length > 14 ? 42 : 54) * u, Tip.C7, Krem).Lh(1.05f).Tek().YOrta().YGolge(G2), 20, 128, 460, 60), Koy(Kopya(a), 10, 186, 480, 44), Koy(T("Seviye " + a.Seviye, 36).YOrta(), 20, 229, 460, 44),
                Koy(new Dugum().Kose(7 * u).Zemin("rgba(150,160,160,.5)").Ekle(new Dugum().Mutlak(0, float.NaN, 0, 0).EnY(Math.Max(3, Math.Min(1, o) * 100)).Kose(7 * u).Zemin("linear-gradient(#ffd04a,#f5a418)").Golge("0 0 5px rgba(255,170,40,.5)")), 35, 276, 436, 14), Koy(T(a.SeviyeUst > 0 ? $"{Kit.Sayi(a.Xp)} / {Kit.Sayi(a.SeviyeUst)} puan" : Kit.Sayi(a.Xp) + " puan · En üst seviye", 28, Krem, Tip.C6).YOrta(), 20, 294, 460, 36));
            string[] ad = { "Sıra", "Üye", "Çevrim içi", "Bu hafta", "Maç", "Galibiyet" }, v = { a.Sira + ".", a.Uye + "/" + a.EnCokUye, a.CevrimiciUye.ToString(), Kit.Sayi(a.HaftaPuani), Kit.Sayi(a.ToplamMac), Kit.Sayi(a.ToplamGalibiyet) }; float[] sx = { 28, 181, 335, 476 };
            for (int i = 0; i < 6; i++) p.Ekle(Koy(S(ad[i], v[i]), sx[i % 3], 341 + i / 3 * 84, sx[i % 3 + 1] - sx[i % 3], 84)); for (int i = 0; i < 3; i++) p.Ekle(Koy(Cizgi(Ayrac), 28, 341 + i * 84.5f, 448, 1).Boy(1)); for (int i = 0; i < 4; i++) p.Ekle(Koy(new Dugum().Zemin(Ayrac), sx[1 + i % 2], 351 + i / 2 * 84, 1, 66).En(1));
            K.Ekle(p.Ekle(Koy(Dugum.Satir(Dugum.Sim("cikis", 46 * u, "#ff4a2e"), Dikme(38, "#e8a07a"), T("KLANDAN AYRIL", 32)).Ortala().Bosluk(19 * u).Kose(10 * u).Zemin("rgba(20,14,14,.75)").Kenar(Math.Max(1.3f, 2.4f * u), "#e5402a").Tikla(() => Ayril(a)).Ad("ayril"), 35, h - 98, 436, 69)));
        }
        void Ayril(KlanTam a) { bool tek = a.Uye == 1; Sor(tek ? "Klanda senden başka üye yok. Ayrılırsan klan kapanır." : a.Rolum == 2 ? "Klan liderisin. Ayrılırsan sahiplik en eski yöneticiye, yönetici yoksa en eski üyeye geçer." : a.Ad + " klanından ayrılmak istiyor musun?", "Ayrıl", () => A.Klan.Ayril(), tek ? "Klan kapandı" : "Klandan ayrıldın"); }

        // ---------------------------------------------------------------- klandaki sekmeler
        void Uyeler(Dugum ust, Dugum G, KlanTam a)
        {
            if (a.Rolum > 0) ust.Ekle(Dugum.Satir(Giris("davet", davet, "Kullanıcı adı veya oyuncu ID", s => davet = s, 20, _ => DavetEt(), "eny_ara").Esne(), Davet("DAVET ET", "pf_ekle", DavetEt, "davetet")).Diz(Hiza.Orta).Bosluk(22 * u).Dis(19 * u, 0, 14 * u, 0).KenarA(0, Ayrac), Cizgi(Ayrac).Dis(0, 34 * u, 0, 0));
            if (a.Duyuru.Length > 0) G.Ekle(Dugum.Satir(T("Duyuru", 28, Sari).Kucul(0), Y1(a.Duyuru, 13, Krem).Esne()).Diz(Hiza.Orta).Bosluk(20 * u).Ic(12 * u, 10 * u).Kucul(0).KenarA(1, Ayrac)); if (a.Aciklama.Length > 0) G.Ekle(Y1(a.Aciklama, 13, Krem).Ic(12 * u, 10 * u).Kucul(0).KenarA(1, Ayrac));
            foreach (var u in a.Uyeler)
            {
                string g = u.Kisi.Gid; bool ben = g == O.Ben, sec = uye == g && !ben; int on = u.Kisi.Cevrimici;
                var alt = Dugum.Yaz(29 * this.u, Tip.C6, "#c9ccc6", Dugum.P(on == 2 ? "Maçta" : on > 0 ? "Lobide" : u.SonGorulme > 0 ? Oge.Once(A.Baglanti.SunucuSaati, u.SonGorulme) : "Çevrim dışı", on == 2 ? "#ffb65c" : on > 0 ? "#4fe04a" : null), Dugum.P($"  •  {Kit.Sayi(u.Xp)} puan  •  {Kit.Sayi(u.Oldurme)} etkisiz")).Lh(1.3f).Tek();
                G.Ekle(Kisi(u, alt, new[] { ben ? T("Sen", 31).Kucul(0).Ic(0, 28 * this.u) : Dugum.Satir(new Dugum().En(27 * this.u).Boy(14 * this.u).Zemin("#ffc52e").Cokgen((w, h) => new[] { 0, 0, w, 0, w / 2, h }).Don(sec ? 180 : 0)).Ortala().En(Math.Max(40, 86 * this.u)).Boy(Math.Max(40, 90 * this.u)).Kucul(0).Tikla(() => { uye = sec ? null : g; Yenile(); }).Ad("ac:" + g) }, sec)); if (!sec) continue;
                G.Ekle(Dugum.Satir(D("PROFİL", () => O.ProfilAc(g), "kart"), on == 1 ? Altin("TAKIMA DAVET ET", () => Yap(async () => { if (A.Lobi.TakimKodu == null) A.Lobi.TakimaKatil(AgArac.TakimKodu(), O.Ben); await A.Klan.TakimaDavet(g); }, "Takım daveti gönderildi"), "takim") : null,
                    a.Rolum == 2 ? D(u.Rol > 0 ? "YÖNETİCİLİĞİ AL" : "YÖNETİCİ YAP", () => Yap(() => A.Klan.RolVer(g, u.Rol > 0 ? 0 : 1), u.Rol > 0 ? "Yöneticilik alındı" : "Yönetici yapıldı"), "rol") : null, a.Rolum == 2 ? D("SAHİPLİĞİ DEVRET", () => Sor($"Klan sahipliği {u.Kisi.Ad} adlı oyuncuya geçsin mi? Sen yönetici olarak kalırsın.", "Devret", () => A.Klan.Devret(g), "Sahiplik devredildi"), "dev") : null,
                    a.Rolum > u.Rol ? D("ÇIKAR", () => Sor(u.Kisi.Ad + " klandan çıkarılsın mı?", "Çıkar", () => A.Klan.Cikar(g), "Üye çıkarıldı"), "cik", "kir") : null).Sar().Bosluk(12 * this.u).Ic(12 * this.u, 10 * this.u).Kucul(0).Zemin("rgba(255,181,42,.1)").KenarA(1, Ayrac));
            }
        }
        void DavetEt() { string v = davet.Trim(); if (v.Length == 0) return; Yap(async () => { await A.Klan.DavetEtAra(v); davet = ""; }, "Davet gönderildi"); }
        async void Okundu() { try { await A.Klan.Okundu(); } catch (AgHata) { } }
        async void Gonder(string s) { s = (s ?? "").Trim(); if (s.Length == 0) return; yazi = ""; Yenile(); try { await A.Klan.Yaz(s); } catch (AgHata h) { if (yazi.Length == 0) yazi = s; Y.Uyari(Hata(h)); Yenile(); } }
        bool sohbetteydi;
        void SohbetCiz(Dugum G, KlanTam a)
        {
            if (a.Iletiler.Count == 0) { G.Ekle(Bos("Henüz mesaj yok", "İlk mesajı sen yaz.")); return; } var es = Kok?.Bul("ajG"); if (!sohbetteydi || es == null || es.icerikBoy - es.kayma - es.h < 80) kayma["ajG"] = 1e6f; sohbetteydi = true; string g0 = "";
            G.Bosluk(10 * u).Ekle(Dugum.Bos().Kucul(0)); foreach (var m in a.Iletiler)
            {
                bool ben = m.Gonderen == O.Ben; string g = Oge.GunAy(m.Zaman); if (g != g0) { g0 = g; G.Ekle(Dugum.Yaz(g, P(12), Tip.C6, "#aeb6b4").YOrta().Lh(1.3f).Dis(6, 0, 0, 0).Kucul(0)); }
                G.Ekle(Dugum.Satir(Dugum.Sutun(ben ? null : Dugum.Yaz(m.Ad, P(13), Tip.C7, Sari).Lh(1.3f).Tek(), Emoji.Yazi(m.Metin, P(15), Tip.C6, Krem, 1.3f), Dugum.Yaz(Oge.Saat(m.Zaman), P(11.5f), Tip.C6, "#c3cad0").Lh(1.3f).YSag()).EnCok(new Olcu(0, 78)).Ic(10 * u, 20 * u).Kose(12 * u).Zemin(ben ? "rgba(150,84,20,.6)" : "rgba(44,60,64,.75)").Kenar(1, ben ? "rgba(255,170,70,.55)" : "rgba(243,234,216,.2)")).Dagit(ben ? Dagit.Son : Dagit.Bas).Kucul(0));
            }
        }
        void Istekler(Dugum G, KlanTam a)
        {
            G.Ekle(H("KATILMA İSTEKLERİ")); if (a.Istekler.Length == 0) G.Ekle(Bos("Bekleyen istek yok"));
            foreach (var u in a.Istekler) { string g = u.Kisi.Gid; u.Rol = 0; G.Ekle(Kisi(u, Y1($"{Kit.Sayi(u.Mac)} maç · {Kit.Sayi(u.Oldurme)} etkisiz · {Oge.Once(A.Baglanti.SunucuSaati, u.Katilma)}", 13).Tek(), new[] { D("PROFİL", () => O.ProfilAc(g), "kart:" + g), Altin("KABUL ET", () => Yap(() => A.Klan.IstekKabul(g), "Üye kabul edildi"), "kabul:" + g), D("REDDET", () => Yap(() => A.Klan.IstekReddet(g), "İstek reddedildi"), "ret:" + g) })); }
            G.Ekle(H("GÖNDERİLEN DAVETLER")); if (a.Davetler.Length == 0) G.Ekle(Bos("Yanıt bekleyen davet yok"));
            foreach (var u in a.Davetler) { string g = u.Kisi.Gid; G.Ekle(Dugum.Satir(Dugum.Sutun(T(u.Kisi.Ad, 35), Y1(Oge.Once(A.Baglanti.SunucuSaati, u.Katilma), 13)).Esne(), D("GERİ ÇEK", () => Yap(() => A.Klan.DavetGeriAl(g), "Davet geri çekildi"), "dgeri:" + g)).Diz(Hiza.Orta).Bosluk(16 * this.u).BoyAz(103 * this.u).Ic(4 * this.u, 8 * this.u).Kucul(0).KenarA(1, Ayrac)); }
        }
        void Olaylar(Dugum G, KlanTam a) { if (a.Kayitlar.Length == 0) G.Ekle(Bos("Henüz olay yok")); foreach (var (z, m) in a.Kayitlar) G.Ekle(Dugum.Satir(Y1(m, 14, Krem).Kucul(1), Y1(Oge.Once(A.Baglanti.SunucuSaati, z), 12, "#aeb6bd").Tek().Kucul(0)).Dagit(Dagit.Arasi).Diz(Hiza.Orta).Bosluk(20 * u).Ic(17 * u, 8 * u).Kucul(0).KenarA(1, Ayrac)); }
        void Duzenle(Dugum G, KlanTam a)
        {
            duz ??= new Form { ad = a.Ad, et = a.Etiket, ac = a.Aciklama, dy = a.Duyuru, tur = a.Tur, lg = (int[])a.Logo.Clone() }; FormCiz(G, duz, false, a.Rolum == 2);
            if (a.Rolum == 2) G.Ekle(Dugum.Satir(Y1("Klanı kapatırsan üyeler, sohbet ve puanlar silinir. Geri alınamaz.", 14, "#ffc2bb").Esne(), D("KLANI KAPAT", () => Y.Ac(new KlanKapatma { klan = a.Ad }), "kapat", "kir")).Diz(Hiza.Orta).Bosluk(20 * u).Ic(14 * u, 20 * u).Dis(20 * u, 0).Kucul(0).Kose(8 * u).Kenar(1.3f, "rgba(229,72,44,.7)"));
        }
        void FormCiz(Dugum G, Form f, bool yeni, bool adli)
        {
            Dugum Sec_(string baslik, int kac, Func<int, Dugum> uret) { var d = Dugum.Satir().Sar().Bosluk(9 * u); for (int i = 0; i < kac; i++) d.Ekle(uret(i)); return Dugum.Sutun(Y1(baslik, 14).Dis(4, 0, 2, 0), d); }
            Dugum Renk(int k, int i) { bool s = f.lg[k] == i; return new Dugum().Kare(62 * u).Kose(31 * u).Kucul(0).Zemin(Oge.KlanRenk[i]).Kenar(1, "rgba(255,255,255,.12)").Ekle(s ? new Dugum().Mutlak(-3, -3, -3, -3).Kose(40 * u).Kenar(2, Sari) : null).Tikla(() => { f.lg[k] = i; Yenile(); }).Ad("lg:" + k + ":" + i); }
            Dugum Alan(string baslik, string ad, string v, string yer, int en, Action<string> g) => Dugum.Sutun(Y1(baslik, 13), Giris(ad, v, yer, g, en)).Bosluk(2);
            var tl = new List<(string, string)>(); for (int i = 0; i < 3; i++) tl.Add((Turler[i], TurAd[i])); var tur = Dugum.Sutun(Y1("Katılma", 13), Secim(tl, f.tur, t => { f.tur = t; Yenile(); }, 58, 27, "tur:")).Bosluk(2);
            var sag = Dugum.Sutun().Bosluk(12 * u).Esne(1.08f); if (adli) sag.Ekle(Dugum.Satir(Alan("Klan adı", "ad", f.ad, "3-20 karakter", 20, s => f.ad = s).Esne(1.75f), Alan("Etiket", "et", f.et, "2-5 harf", 5, s => f.et = s).Esne()).Bosluk(14 * u)); sag.Ekle(Alan("Açıklama", "ac", f.ac, "Klanını tanıt", 140, s => f.ac = s)); if (!yeni) sag.Ekle(Alan("Duyuru", "dy", f.dy, "Üyelerin göreceği duyuru", 200, s => f.dy = s));
            sag.Ekle(tur, AnaDugme(yeni ? "KLANI KUR" : "KAYDET", "onay", 40, () => Kaydet(f, yeni, adli), false, 22).Boy(74 * u).Dis(6 * u, 0, 0, 0).Etkin(!Mesgul).Ad("kaydet"));
            G.Ekle(Dugum.Satir(Dugum.Satir(Oge.KlanLogo(f.lg, 150 * u), Dugum.Sutun(Sec_("Simge", Oge.KlanSimgeSayisi, i => { bool s = f.lg[0] == i; return Dugum.Satir(Oge.KlanLogo(new[] { i, f.lg[1], f.lg[2] }, 60 * u)).Ortala().Kare(74 * u).Kucul(0).Kose(7 * u).Zemin(Cam).Kenar(s ? 2 : 1, s ? Sari : "rgba(243,234,216,.3)").Tikla(() => { f.lg[0] = i; Yenile(); }).Ad("lg:0:" + i); }),
                Sec_("Simge rengi", 12, i => Renk(1, i)), Sec_("Zemin rengi", 12, i => Renk(2, i))).Esne()).Diz(Hiza.Bas).Bosluk(20 * u).Esne(), sag).Diz(Hiza.Bas).Bosluk(30 * u).Ic(8 * u, 4 * u, 16 * u, 4 * u).Kucul(0));
        }
        void Kaydet(Form f, bool yeni, bool adli) => Yap(async () => { var b = new KlanBicimi { Aciklama = f.ac, Tur = f.tur, Logo = f.lg }; if (adli) { b.Ad = f.ad; b.Etiket = f.et; } if (yeni) await A.Klan.Kur(b); else { b.Duyuru = f.dy; await A.Klan.Duzenle(b); duz = null; } }, yeni ? "Klanın kuruldu" : "Kaydedildi");

        // ---------------------------------------------------------------- klansız sekmeler ve sıralama
        void Bul(Dugum ust, Dugum G)
        {
            void Ac() { aranan = q.Trim(); bul = null; Ara(); Yenile(); }
            ust.Ekle(Dugum.Satir(Giris("klanara", q, "Klan adı, etiketi veya 6 haneli ID", s => q = s, 20, _ => Ac(), "eny_ara").Esne(), Davet("ARA", "eny_ara", Ac, "klanbul")).Diz(Hiza.Orta).Bosluk(22 * u).Dis(19 * u, 0, 10 * u, 0));
            if (A.Klan.Isteklerim.Length > 0) { G.Ekle(H("BEKLEYEN İSTEKLERİN")); foreach (var a in A.Klan.Isteklerim) { a.IstekGonderdim = true; G.Ekle(Satir(a, Incele(a), KatilD(a))); } }
            G.Ekle(H(aranan.Length > 0 ? "SONUÇLAR" : "ÖNERİLEN KLANLAR")); if (bul == null) G.Ekle(Bos("Aranıyor…")); else if (bul.Length == 0) G.Ekle(aranan.Length > 0 ? Bos("Bu adla klan bulunamadı", "İlk klanı sen kurabilirsin.") : Bos("Henüz klan yok", "İlk klanı sen kurabilirsin.")); else foreach (var a in bul) G.Ekle(Satir(a, Incele(a), KatilD(a)));
        }
        void Davetler(Dugum G)
        {
            if (A.Klan.GelenDavetler.Length == 0) G.Ekle(Bos("Davetin yok", "Bir klan yöneticisi seni davet ederse burada görünür."));
            foreach (var a in A.Klan.GelenDavetler) G.Ekle(Satir(a, Incele(a), Altin("KATIL", () => Katil(a.Id), "katil:" + a.Id), D("REDDET", () => Yap(() => A.Klan.DavetReddet(a.Id), "Davet reddedildi"), "dret:" + a.Id)));
        }
        static readonly string[] SiraRenk = { "#ffd65a", "#dfe7ef", "#e0a071" };
        void Siralar(Dugum ust, Dugum G, KlanTam ben)
        {
            ust.Ekle(Dugum.Satir(Secim(new[] { ("toplam", "Genel"), ("hafta", "Bu Hafta") }, hafta ? "hafta" : "toplam", v => { hafta = v == "hafta"; sira = null; Sirala(); Yenile(); }, 58, 30, "st:").En(420 * u), new Dugum().Esne(), sira?.benim > 0 ? T($"Klanın {sira.Value.benim}. sırada", 29) : null).Diz(Hiza.Orta).Dis(19 * u, 34 * u, 12 * u, 0), Cizgi(Ayrac).Dis(0, 34 * u, 0, 0)); if (sira == null) { G.Ekle(Bos("Yükleniyor…")); return; } var L = sira.Value.liste; if (L.Length == 0) G.Ekle(Bos("Sıralamada klan yok"));
            for (int i = 0; i < L.Length; i++) { var a = L[i]; G.Ekle(Dugum.Satir(T((i + 1).ToString(), 44, i < 3 ? SiraRenk[i] : Krem).YOrta().En(70 * u).Kucul(0), Oge.KlanLogo(a.Logo, 80 * u), Dugum.Sutun(AdSatiri(a.Ad, a.Etiket), Y1($"Seviye {a.Seviye} · {a.Uye}/{a.EnCokUye} üye · {a.SahipAd}", 13).Tek()).Esne(), T(Kit.Sayi(hafta ? a.HaftaPuani : a.Xp), 37, "#ffd23c").Kucul(0), Incele(a)).Diz(Hiza.Orta).Bosluk(16 * u).BoyAz(103 * u).Ic(4 * u, 8 * u).Kucul(0).KenarA(1, Ayrac).Zemin(ben != null && a.Id == ben.Id ? "rgba(255,181,42,.1)" : null)); }
        }
        void Bak(Dugum G)
        {
            var b = bak; G.Ekle(Dugum.Satir(Dugum.Sim("so_sol", 26 * u, Sari), T("LİSTEYE DÖN", 28, Sari)).Diz(Hiza.Orta).Bosluk(8 * u).Ic(0, 12 * u).Boy(70 * u).Kendi(Hiza.Bas).Kucul(0).Tikla(Geri).Ad("listeye"), KartUst(b, Y1($"Seviye {b.Seviye} · {Kit.Sayi(b.Xp)} puan · {b.Sira}. sıra · {b.Uye}/{b.EnCokUye} üye · {TurAdi(b.Tur)}", 13).YOrta(), b.Aciklama.Length > 0 ? Y1(b.Aciklama, 14, "#eef1f4").YOrta().Dis(4, 0) : null, KatilD(b)).Ic(4, 0), H("ÜYELER"));
            foreach (var u in b.Uyeler) { string g = u.Kisi.Gid; G.Ekle(Kisi(u, Y1(Kit.Sayi(u.Xp) + " puan", 13), g == O.Ben ? null : new[] { D("PROFİL", () => O.ProfilAc(g), "kart:" + g) })); }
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
