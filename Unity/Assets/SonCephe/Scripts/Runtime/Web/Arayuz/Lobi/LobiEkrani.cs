using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Lobi: üstte logo ve sayfa sekmeleri; solda profil, takım, RP kartı ve yazışma satırı; sağda harita kartı, oda ve BAŞLAT / HAZIR OL. Ölçüler 1844 × 853'lük tasarımdandır (LobiOlcu).
    /// Karakterler, köpek ve seçilen araç ILobiSahne'dedir; sahne yoksa arka plan ve aracın küçük resmi görünür.
    /// </summary>
    public sealed class LobiEkrani : OyunEkrani
    {
        const string Krem = "#f3ead8", Turuncu = "#ff6a1e", Cizgi = "rgba(243,234,216,.42)", G2 = "0 1px 3px rgba(0,0,0,.85)";
        string menu; bool jest, mikMesgul, aracVar; int slayt; double slaytT; ILobiSahne sahne; LobiOlcu olcu;
        readonly List<(string gid, Dugum ust, Dugum alt)> kutular = new List<(string, Dugum, Dugum)>(); readonly List<LobiKisi> gelen = new List<LobiKisi>();
        public override Konu Konular => (Konu)~0;

        public override void Acildi()
        {
            SahneBagla(); slaytT = Y.Zaman;
        }
        /// <summary>3B sahne ekrandan sonra da açılabilir (Unity sahnesi yüklenirken).</summary>
        void SahneBagla() { var s = O.LobiSahne; if (ReferenceEquals(s, sahne)) return; if (sahne != null) sahne.Degisti -= KutuYer; sahne = s; if (s != null) { s.Degisti += KutuYer; s.Tazele(); } Yenile(); }
        public override void Kare(double sn) => SahneBagla();
        public override void Dondu() => O.YukselmeGoster();
        public override void Kapandi() { if (sahne != null) sahne.Degisti -= KutuYer; sahne = null; }
        public override void Geri() { if (menu != null || jest) { menu = null; jest = false; Yenile(); } else Y.Onayla("Oyundan çıkılsın mı?", "ÇIK", () => { O.Uygulama.OyundanCik(); return System.Threading.Tasks.Task.CompletedTask; }); }
        public override void Saniye()
        {
            if (Y.Zaman - slaytT >= 5) { slaytT = Y.Zaman; slayt = (slayt + 1) % Slaytlar; Yenile(); }
            var p = O.Uygulama.Paketler; if (p != null && p.Iniyor || A != null && O.Takimda) Yenile();
        }

        // ---------------------------------------------------------------- kişiler
        sealed class Kisi { public string gid, ad, ulke; public int kademe; public bool ben, hazir, koptu, pc; public KlanEtiketi klan; }
        List<Kisi> Kisiler()
        {
            var a = A; var L = new List<Kisi> { new Kisi { gid = O.Ben, ad = a.Profil.Ad, ulke = a.Hesap.Bilgi != null ? a.Hesap.Bilgi.Ulke : "", kademe = a.Profil.Kademe, ben = true, hazir = a.Lobi.Hazir, koptu = !a.Baglanti.Bagli, klan = a.Klan.Benim is KlanTam b ? new KlanEtiketi { Ad = b.Ad, Rol = b.Rolum, Logo = b.Logo } : null } };
            void E(TakimUyesi u, bool k) => L.Add(new Kisi { gid = u.Gid, ad = u.Ad, ulke = u.Ulke, kademe = u.Kademe, hazir = u.Hazir, koptu = k || u.Koptu, pc = u.Bilgisayar, klan = u.Klan });
            foreach (var u in a.Lobi.Uyeler) E(u, false); foreach (var u in a.Lobi.KopukUyeler) if (L.Count < 4 && !L.Exists(x => x.gid == u.Gid)) E(u, true); return L;
        }

        public override Dugum Ciz()
        {
            float u = U; var a = A; kutular.Clear(); if (a == null) return new Dugum(); var ks = Kisiler(); olcu = new LobiOlcu(Y); float k = olcu.K;
            var kok = new Dugum().Mutlak(0, 0, 0, 0);
            if (O.LobiSahne == null) kok.Ekle(Dugum.Res("Arayuz/Lobi/lobi_hangar").Dolu());
            kok.Ekle(new Dugum().Dolu().Cek(c => { if (sahne != null) sahne.Dondur(c.dx); }).Tikla(() => { if (menu != null || jest) { menu = null; jest = false; Yenile(); } else if (sahne is ILobiDokunus d) d.Dokun(); }, true), Arac(k));
            // tek başınayken adım sol üstteki profilde yazar; takımda herkesin adı kendi önündedir
            var kutu = new Dugum().Dolu(); kok.Ekle(kutu); for (int i = 0; i < ks.Count; i++) KutuEkle(kutu, ks, i, u);
            kok.Ekle(UstCubuk(k), Profil(k), RpKarti(k), AltSatir(k), HaritaKarti(k), Basla(k)); if (jest) kok.Ekle(Jest(k)); if (menu != null) MenuKutusu(kok, ks);
            return kok;
        }
        /// <summary>Kesik köşeli kutu: sol üst, sağ üst, sağ alt, sol alt köşenin payı.</summary>
        static Func<float, float, float[]> Kesik(float a, float b, float c, float d) => (w, h) => new[] { a, 0, w - b, 0, w, b, w, h - c, w - c, h, d, h, 0, h - d, 0, a };

        // ---------------------------------------------------------------- lobideki araç: dokununca seçilir
        Dugum Arac(float k)
        {
            aracVar = sahne is ILobiArac la && la.AracHazir; float w = olcu.AracEn, h = olcu.AracBoy; var d = new Dugum().En(w).Boy(h).Mutlak(olcu.AracY - h, float.NaN, float.NaN, olcu.AracX - w / 2).Tikla(() => Y.Ac(new LobiAracEkrani())).Ad("larac");
            return aracVar ? d : d.Ekle(EsyaResim.Hak("a." + O.LobiArac, w, h).Dolu());
        }

        // ---------------------------------------------------------------- üst çubuk: logo, sekmeler, UC, bildirim, indirme, ayarlar
        Dugum UstCubuk(float k)
        {
            float h = 76 * k; Dugum C() => new Dugum().En(1).Boy(28 * k).Kucul(0).Zemin(Cizgi);
            Dugum S(string yazi, string ad, Action a, bool acik = false, int isaret = 0) => Dugum.Satir(Dugum.Yaz(yazi, 29 * k, Tip.C7, acik ? "#fff" : Krem).Lh(1).Ara(.3f).Tek().YGolge(G2)).Ortala().Buyu(1, float.NaN).Kucul(0).Boy(h).Ic(0, 8 * k).Tikla(a).Ad(ad).Ekle(acik ? new Dugum().Boy(Math.Max(2, 5 * k)).Zemin(Turuncu).Golge("0 0 6px rgba(255,106,30,.8)").Yer(default, new Olcu(0, 22), 14 * k, new Olcu(0, 22)) : null, isaret > 0 ? Oge.Isaret(isaret, 9).Mutlak(8 * k, 0) : null);
            Dugum I(string sim, float b, string ad, Action a) => Dugum.Satir(Dugum.Sim(sim, b * k, Krem)).Ortala().En(Math.Max(32, 64 * k)).Boy(h).Kucul(0).Tikla(a).Ad(ad);
            gelen.Clear(); A.Arkadaslar.GelenIstekler(gelen); var p = O.Uygulama.Paketler; bool iniyor = p != null && p.Iniyor, eksik = p != null && p.Eksik("Harita_Canakkale") + p.Eksik("Arac") > 0; var nokta = new Dugum().Kare(Math.Max(6, 12 * k)).Kose(6).Zemin("#ff4a1e");
            var zil = I("zil", 36, "zil", () => O.Sayfa(gelen.Count > 0 ? "istekler" : "arkadas")); if (gelen.Count > 0) zil.Ekle(nokta.Mutlak(14 * k, 12 * k));
            var ind = I("indir", 36, "indir", () => Y.Ac(new IndirmelerEkrani())); if (iniyor) ind.Ekle(Dugum.Yaz("%" + (p.Toplam > 0 ? (int)(p.Inen * 100.0 / p.Toplam) : 0), Math.Max(9, 18 * k), Tip.C7, "#ffb48a").Lh(1).Tek().YOrta().Mutlak(float.NaN, 0, 1, 0)); else if (eksik) ind.Ekle(new Dugum().Kare(Math.Max(6, 12 * k)).Kose(6).Zemin("#ff4a1e").Mutlak(14 * k, 12 * k));
            return new Dugum().Mutlak(0, 0, float.NaN, 0).Boy(Y.GU + h).Zemin("linear-gradient(rgba(7,9,12,.9),rgba(9,11,15,.72) 72%,rgba(9,11,15,0))").Ekle(
                Dugum.Satir(Dugum.Res("Arayuz/Lobi/lobi_logo", Sigdir.Icer).En(116 * k).Boy(66 * k).Kucul(0), Dugum.Yaz("SON CEPHE", 45 * k, Tip.C7, Krem).Italik().Lh(1).Ara(.2f).Tek().Kucul(0).Dis(0, 34 * k, 0, 8 * k).YGolge(G2), C(),
                    Dugum.Satir(S("Lobi", "m_lobi", () => { }, true), C(), S("Karakter", "m_karakter", () => O.Sayfa("karakter")), C(), S("Envanter", "m_envanter", () => O.Sayfa("envanter")), C(), S("Klan", "m_klan", () => O.Sayfa("klan"), false, A.Klan.Benim != null ? A.Klan.Okunmamis : 0), C(), S("Sıralama", "m_siralama", () => O.Sayfa("siralama")), C(), S("Mağaza", "sepet", () => O.SansAc(""))).Diz(Hiza.Orta).Esne(), C(),
                    Dugum.Satir(Oge.Uc(A.Cuzdan.Uc, 29 * k), Dugum.Satir(Dugum.Yaz("+", 24 * k, Tip.C7, Krem).Lh(.8f).Tek()).Ortala().Kare(25 * k).Kenar(1, Krem)).Ortala().Bosluk(9 * k).Boy(h).Ic(0, 18 * k).Kucul(0).Tikla(() => O.Sayfa("uc")).Ad("uc"), C(),
                    zil, ind, I("ayar", 36, "m_ayarlar", () => O.Sayfa("ayarlar"))).Diz(Hiza.Orta).Boy(h).Mutlak(Y.GU, Math.Max(2, olcu.Sag - 12 * k), float.NaN, olcu.Sol + 12 * k)).Canlandir(Canli.YukaridanGel, .4f);
        }

        // ---------------------------------------------------------------- sol üst: rütbe, ad, klan, takım
        Dugum Profil(float k)
        {
            var p = A.Profil; bool b = A.Baglanti.Bagli; var kl = A.Klan.Benim; int kad = p.Kademe;
            var kim = Dugum.Sutun(
                Dugum.Satir(new Dugum().Kare(86 * k).Kucul(0).Ekle(Oge.Rozet(kad, 86 * k, false), Dugum.Yaz(p.Seviye.ToString(), 21 * k, Tip.C7, Krem).Lh(1.15f).Tek().YOrta().EnAz(31 * k).Ic(0, 4 * k).Kose(5 * k).Zemin("rgba(18,20,24,.92)").Kenar(1.2f, Krem).Mutlak(float.NaN, -2 * k, -2 * k)),
                    Dugum.Sutun(Dugum.Satir(Oge.Bayrak(A.Hesap.Bilgi.Ulke, 28 * k), Dugum.Yaz(p.Ad, 36 * k, Tip.C7, "#fff").Lh(1.05f).Ara(.2f).Tek().YGolge(G2).EnCok(250 * k)).Diz(Hiza.Orta).Bosluk(11 * k),
                        Dugum.Satir(new Dugum().Kare(12 * k).Kose(6 * k).Kucul(0).Zemin(b ? "#3ad65a" : "#8b9197").Golge(b ? "0 0 5px #3ad65a" : ""), Dugum.Yaz(b ? "Çevrim içi" : "Bağlanıyor", 23 * k, Tip.C7, b ? "#63e57f" : "#c0c6cc").Lh(1.1f).Ara(.2f).Tek().YGolge(G2)).Diz(Hiza.Orta).Bosluk(8 * k)).Bosluk(4 * k)).Diz(Hiza.Orta).Bosluk(16 * k),
                Dugum.Satir(kl != null ? Oge.KlanLogo(kl.Logo, 27 * k) : Dugum.Sim("klan", 26 * k, Turuncu), Dugum.Yaz(kl != null ? kl.Ad + "  •  " + Oge.RolAdi(kl.Rolum) : Kademe.Ad(kad), 23 * k, Tip.C7, Krem).Lh(1.2f).Ara(.2f).Tek().YGolge(G2).EnCok(330 * k)).Diz(Hiza.Orta).Bosluk(10 * k).Dis(8 * k, 0, 0, 14 * k),
                kad == Kademe.Fatih ? Dugum.Satir(Dugum.Yaz($"SNCH S{A.Rutbe.SezonNo} {Kademe.GrupAdi[9]}", 21 * k, Tip.C7, "#fff").Lh(1.2f).Ara(.3f).Tek().YGolge("0 1px 1px rgba(40,0,0,.8)")).Diz(Hiza.Orta).Ic(0, 24 * k, 0, 30 * k).Boy(26 * k).Dis(6 * k, 0, 0, 22 * k).Kendi(Hiza.Bas).Zemin("linear-gradient(90deg,#4c0508,#8f1015 34%,#c3191f 80%,#a11318)").Cokgen((w, h) => new[] { 0, 0, w, 0, w - 18 * k, h, 0, h }).Ekle(Dugum.Sim("fatih_goz", 36 * k).Mutlak(-5 * k, float.NaN, float.NaN, -14 * k)) : null)
                .Tikla(() => O.Sayfa("profil")).Ad("profil");
            int n = 1, cev = 0; foreach (var x in A.Arkadaslar.Liste) { var a = A.Arkadaslar.Kisi(x.Key); if (a != null && a.Cevrimici) cev++; } var y = Dugum.Satir().Bosluk(22 * k); float yb = Math.Max(24, 53 * k);
            foreach (var m in A.Lobi.Uyeler) if (n < 4) { n++; y.Ekle(new Dugum().Kare(yb).Kucul(0).Kose(yb / 2).Kenar(1.5f, m.Gid == A.Lobi.Lider ? "#ffd36b" : m.Hazir ? "#3ad65a" : Krem).Ekle(Oge.Avatar(yb - 5, null, m.Gid, m.Ad, "").Mutlak(1, float.NaN, float.NaN, 1))); }
            int kisi = n; for (; n < 4; n++) y.Ekle(Dugum.Satir(Dugum.Yaz("+", yb * .62f, Tip.B5, "#fff").Lh(.9f).Tek()).Ortala().Kare(yb).Kucul(0).Kose(yb / 2).Zemin("rgba(14,17,22,.6)").Kenar(1.3f, "rgba(243,234,216,.85)"));
            var takim = Dugum.Sutun(Dugum.Satir(Dugum.Sim("lb_kisi", 30 * k, Krem), Dugum.Yaz(25 * k, Tip.C7, Krem, Dugum.P($"Takım  {kisi}/4"), cev > 0 ? Dugum.P($"   {cev} arkadaş çevrim içi", "#63e57f", 20 * k) : Dugum.P("")).Lh(1.1f).Ara(.2f).Tek().YGolge(G2)).Diz(Hiza.Orta).Bosluk(12 * k).Dis(0, 0, 10 * k, 14 * k), y.Dis(0, 0, 0, 18 * k)).Ic(13 * k, 20 * k, 8 * k, 0).Tikla(() => O.Sayfa("arkadas")).Ad("arkadas");
            return Dugum.Sutun(kim, new Dugum().En(266 * k).Boy(1).Dis(9 * k, 0, 0, 0).Zemin(Cizgi), takim).Diz(Hiza.Bas).Mutlak(Y.GU + 92 * k, float.NaN, float.NaN, olcu.Sol + 14 * k).Canlandir(Canli.SoldanGel, .5f);
        }

        // ---------------------------------------------------------------- sol alt: RP, etkinlik, mağaza, rütbe kartı
        const int Slaytlar = 4;
        Dugum RpKarti(float k)
        {
            float en = LobiOlcu.RpEn * k, boy = 112 * k; var rp = A.Rp; bool bekler = rp.Bekleyen > 0 || GorevBekler(); string ad, alt, zemin = null, yer, kenar = "#cfd9e8"; Dugum gor, rz = null; Action ac; int kad = A.Profil.Kademe;
            switch (slayt)
            {
                case 0: ad = "Buz Diyarı"; alt = "RP " + rp.Seviye; yer = "rp"; ac = () => O.Sayfa("rp"); gor = Dugum.Res("Arayuz/Lobi/lobi_kralice", Sigdir.Icer).En(204 * k).Boy(186 * k).Mutlak(float.NaN, float.NaN, 1.2f, 2 * k); rz = Dugum.Sim("lb_rp", 54 * k, "#e8eef6"); break;
                case 1: ad = "Etkinlikler"; alt = "KIZIL GT"; yer = "etkinlik"; ac = () => O.Sayfa("etkinlik"); gor = Dugum.Res("Arayuz/Esya/arac_SporAraba", Sigdir.Icer).En(252 * k).Boy(126 * k).Mutlak(float.NaN, float.NaN, 8 * k, 4 * k); zemin = "linear-gradient(105deg,#3a1208,#a8321a 48%,#2a1512)"; kenar = "#ffc7a8"; break;
                case 2: ad = "Mağaza"; alt = "MASKARA · BUZ DİYARI"; yer = "magaza"; ac = () => O.SansAc(""); gor = Dugum.Res("Arayuz/Esya/kostum_gecekralicesi", Sigdir.Icer).En(190 * k).Boy(190 * k).Mutlak(float.NaN, float.NaN, -60 * k, 20 * k).ResimYer(.5f, 0); gor = new Dugum().En(230 * k).Boy(176 * k).Kirp().Mutlak(float.NaN, float.NaN, 1.2f, 2 * k).Ekle(Dugum.Res("Arayuz/Esya/kostum_gecekralicesi", Sigdir.Icer).En(360 * k).Boy(360 * k).Mutlak(4 * k, float.NaN, float.NaN, -72 * k)); zemin = "linear-gradient(105deg,#1d1030,#5a2f96 50%,#1a1230)"; kenar = "#d8c7ff"; break;
                default: ad = Kademe.Ad(kad); alt = "Rütbe · Sezon " + A.Rutbe.SezonNo; yer = "rutbe"; ac = () => O.Sayfa("rutbe"); gor = Oge.Rozet(kad, 150 * k).Mutlak(float.NaN, float.NaN, 12 * k, 26 * k); zemin = "linear-gradient(105deg,#15191f,#5c4317 50%,#1a1712)"; kenar = "#ffe0a0"; break;
            }
            var nokta = Dugum.Satir().Bosluk(7 * k).Mutlak(float.NaN, 28 * k, 11 * k); for (int i = 0; i < Slaytlar; i++) nokta.Ekle(new Dugum().En(21 * k).Boy(Math.Max(2, 5 * k)).Zemin(i == slayt ? Turuncu : "rgba(225,232,240,.5)"));
            var kart = zemin != null ? new Dugum().Dolu().Zemin(zemin) : Dugum.Res("Arayuz/Lobi/lobi_kart_buz").Dolu(); kart.Cokgen(Kesik(16 * k, 16 * k, 16 * k, 16 * k));
            return new Dugum().En(en).Boy(boy).Mutlak(float.NaN, float.NaN, 93 * k, olcu.Sol).Ekle(new Dugum().Dolu().Golge("0 4px 14px rgba(0,0,0,.55)").Ekle(kart, new Dugum().Dolu().Kenar(1.3f, kenar).Cokgen(Kesik(16 * k, 16 * k, 16 * k, 16 * k)), gor,
                Dugum.Satir(rz, Dugum.Sutun(Dugum.Yaz(ad, (ad.Length > 11 ? 33 : 40) * k, Tip.C7, "#fff").Italik().Lh(1).Tek().YGolge(G2), Dugum.Yaz(alt, 23 * k, Tip.C7, "#fff").Lh(1.15f).Ara(.2f).Tek().Ic(1 * k, 11 * k).Kendi(Hiza.Bas).Zemin("rgba(12,18,28,.8)").Cokgen(Kesik(0, 7 * k, 0, 7 * k))).Bosluk(5 * k)).Diz(Hiza.Bas).Bosluk(12 * k).Mutlak(12 * k, float.NaN, float.NaN, (rz != null ? 186 : 236) * k)).Anahtar("s" + slayt).Canlandir(Canli.SolukBelir, .3f).Tikla(ac).Ad(yer),
                bekler && slayt == 0 ? new Dugum().Kare(8).Kose(4).Zemin("#ff4a1e").Mutlak(-3, 8 * k) : null, nokta, Dugum.Satir(Dugum.Sim("ok_sag", 34 * k, "#fff")).Ortala().En(Math.Max(30, 50 * k)).Mutlak(0, 0, 0).Tikla(() => { slayt = (slayt + 1) % Slaytlar; slaytT = Y.Zaman; Yenile(); }).Ad("sonraki"));
        }
        bool GorevBekler() { var r = A.Rp; foreach (var g in r.Gunluk) if (g.Durum == 1) return true; foreach (var h in r.Haftalik) foreach (var g in h.Gorevler) if (g.Durum == 1) return true; foreach (var g in r.SezonGorevleri) if (g.Durum == 1) return true; return false; }

        // ---------------------------------------------------------------- sağ: harita kartı, tür, oda, başlat
        /// <summary>Uzun ekranlarda (tablet) harita bölümü uzar.</summary>
        float KartUst(float k) => Math.Max(Y.GU + 88 * k, Y.Boy - (LobiOlcu.TasBoy - 88 + 150) * k);
        Dugum HaritaKarti(float k)
        {
            var h = O.Harita; var oda = A.OzelOda.Oda; bool oto = O.OtoTakim; Action ac = () => Y.Ac(new HaritaEkrani()); Dugum C() => new Dugum().Boy(1).Kucul(0).Zemin("rgba(243,234,216,.3)"); string tur = "Klasik  •  " + (O.Fpp ? "1" : "3") + ". Şahıs";
            return Dugum.Sutun(
                new Dugum().Esne().Tikla(ac).Ad("harita").Ekle(Dugum.Res(h.Kart).Dolu().Cokgen(Kesik(20 * k, 20 * k, 0, 0)), new Dugum().Mutlak(float.NaN, 0, 0, 0).Boy(90 * k).Zemin("linear-gradient(rgba(11,22,32,0),rgba(11,22,32,.9))"),
                    Dugum.Sutun(Dugum.Yaz("OPERASYON", 25 * k, Tip.C7, Turuncu).Lh(1).Ara(10 * k).Tek(), Dugum.Satir(Dugum.Yaz(h.Ad, 58 * k, Tip.C7, "#fff").Lh(1).Tek().YGolge("0 2px 6px rgba(0,0,0,.6)"), Dugum.Sim("ok_sag", 32 * k, Krem).Don(90)).Diz(Hiza.Orta).Bosluk(26 * k), Dugum.Yaz(tur, 25 * k, Tip.C7, Krem).Lh(1.1f).Ara(.3f).Tek().YGolge(G2)).Diz(Hiza.Bas).Bosluk(5 * k).Mutlak(17 * k, float.NaN, float.NaN, 40 * k)),
                C(), Dugum.Satir(Dugum.Satir(Dugum.Sim("lb_kisi", 34 * k, Krem), Dugum.Yaz(O.TurYazisi, 26 * k, Tip.C7, Krem).Lh(1).Ara(.2f).Tek()).Diz(Hiza.Orta).Bosluk(12 * k).Boy(new Olcu(0, 100)).Esne().Tikla(ac).Ad("turu"),
                    O.OtoGorunur ? new Dugum().En(1).Boy(28 * k).Zemin(Cizgi) : null, O.OtoGorunur ? Dugum.Satir(Dugum.Yaz("Oto takım", 26 * k, Tip.C7, Krem).Lh(1).Ara(.2f).Tek(), new Dugum().En(57 * k).Boy(27 * k).Kucul(0).Kose(14 * k).Zemin(oto ? Turuncu : "#454d56").Golge(oto ? "0 0 6px rgba(255,106,30,.6)" : "").Ekle(new Dugum().Kare(19 * k).Kose(10 * k).Zemin("#fff").Mutlak(4 * k, float.NaN, float.NaN, (oto ? 34 : 4) * k))).Diz(Hiza.Orta).Bosluk(16 * k).Boy(new Olcu(0, 100)).Ic(0, 0, 0, 18 * k).Kucul(0).Tikla(O.OtoDegis).Ad("oto") : null)
                    .Diz(Hiza.Orta).Bosluk(10 * k).Boy(53 * k).Kucul(0).Ic(0, 26 * k), C(),
                Dugum.Satir(oda != null ? Dugum.Sim("ev", 26 * k, Krem) : Dugum.Yaz("+", 46 * k, Tip.B5, Krem).Lh(.8f).Tek(), Dugum.Yaz(oda != null ? $"ODA {oda.No} · {oda.Oyuncular.Length} kişi" : "Oda Kur", 29 * k, Tip.C7, Krem).Lh(1).Ara(.3f).Tek()).Ortala().Bosluk(18 * k).Boy(54 * k).Kucul(0).Dis(12 * k, 22 * k, 110 * k, 22 * k).Zemin("rgba(10,20,29,.75)").Kenar(1.3f, "rgba(243,234,216,.85)").Cokgen(Kesik(10 * k, 10 * k, 10 * k, 10 * k)).Tikla(O.OdaAc).Ad("oda"))
                .En(LobiOlcu.KartEn * k).Mutlak(KartUst(k), olcu.Sag, 101 * k).Zemin("linear-gradient(rgba(12,24,35,.95),rgba(10,17,24,.95))").Kenar(1.4f, "rgba(243,234,216,.9)").Cokgen(Kesik(22 * k, 22 * k, 0, 0)).Canlandir(Canli.SagdanGel, .5f);
        }
        Dugum Basla(float k)
        {
            var E = A.Eslesme; float en = (LobiOlcu.KartEn - 14) * k; Dugum bas;
            if (E.Durum != EslesmeDurumu.Yok)
                bas = Dugum.Satir(Dugum.Sutun(Dugum.Yaz(E.Durum == EslesmeDurumu.Sirada && E.Sira > 0 ? "Sırada: " + E.Sira : "Maç aranıyor", 27 * k, Tip.C7, "#ffb48a").Lh(1.1f).Tek(), Dugum.Yaz("", 48 * k, Tip.C7, "#fff").Lh(1).Tek().CanliYazi(() => Sure(Y.Zaman - O.AramaBasi))).Bosluk(2).Esne().Ic(0, 0, 0, 34 * k), Dugum.Yaz("İptal", 32 * k, Tip.C7, "#fff").Lh(1).Tek().YOrta().Ic(0, 30 * k).Boy(new Olcu(0, 100)).Zemin("rgba(214,58,34,.92)").Cokgen(Kesik(0, 0, 28 * k, 0)).Tikla(O.AramayiBirak).Ad("iptal"))
                    .Diz(Hiza.Orta).Zemin("rgba(14,18,23,.95)").Kenar(1.5f, Turuncu).Golge("0 0 12px rgba(255,90,20,.5)");
            else
            {
                string y = O.BaslaYazisi; bool hz = y == "HAZIR"; float f = y.Length > 7 ? 64 : 80; bas = Dugum.Satir(hz ? Dugum.Sim("onay", 52 * k, "#fff") : Dugum.Sim("lb_cift", 58 * k, "#fff"), Dugum.Yaz(y, f * k, Tip.C7, "#fff").Italik().Lh(1).Ara(.3f).Tek().YGolge("0 2px 5px rgba(60,10,0,.6)")).Ortala().Bosluk(26 * k).Zemin(hz ? "linear-gradient(100deg,#2c9a3c,#3fbf4f 50%,#1f7a2e)" : "linear-gradient(100deg,#ff7433,#ee4412 46%,#b52d08)").Kenar(1.5f, hz ? "#b9ffc4" : "#ffb37e").Golge(hz ? "0 0 14px rgba(60,220,90,.55)" : "0 0 16px rgba(255,90,20,.75)").Tikla(O.Basla).Ad("basla");
            }
            return bas.En(en).Boy(Math.Max(42, 103 * k)).Cokgen(Kesik(28 * k, 0, 28 * k, 0)).Mutlak(float.NaN, olcu.Sag + 6 * k, 89 * k).Canlandir(Canli.SagdanGel, .5f);
        }
        static string Sure(double s) { int n = Math.Max(0, (int)s); return n / 60 + ":" + (n % 60).ToString("00"); }

        // ---------------------------------------------------------------- en alt: yazışma, hareket, mikrofon, hoparlör, bağlantı, pil
        Dugum AltSatir(float k)
        {
            var ses = A.Ses; bool tk = O.Takimda && A.Lobi.Uyeler.Count > 0 && ses.Tur != SesTuru.Yok, mik = tk && ses.MikrofonAcik, hop = ses.Hoparlor, bk = ses.BasKonusKipi; float h = Math.Max(23, 48 * k), ib = Math.Max(30, 52 * k);
            Dugum I(string sim, string renk, bool kapali, float s = 1) => new Dugum().En(ib).Boy(h + 10).Dis(-5, 0).Kucul(0).Ortala().Saydam(s).Ekle(new Dugum().Kare(32 * k).Ekle(Dugum.Sim(sim, 32 * k, renk).Dolu(), kapali ? Dugum.Sim("capraz", 32 * k, "#ff6a5c").Dolu() : null));
            Action takimsiz = () => Y.Uyari("Arkadaşların takımına gelince konuşabilirsin");
            var mb = I("mikrofon", mik ? "#63e57f" : Krem, tk && !mik, !tk ? .6f : mikMesgul ? .7f : 1).Ad("mik"); if (!tk) mb.Tikla(takimsiz); else if (bk) { mb.Bas(() => { ses.Bas(true); Yenile(); }, () => { ses.Bas(false); Yenile(); }); mb.Ekle(Dugum.Yaz("bas", 8, Tip.C7, Krem).Lh(1).Tek().Mutlak(float.NaN, float.NaN, 1)); } else mb.Tikla(MikDegis);
            var hb = I(hop ? "hoparlor" : "hoparlor_kapali", Krem, false, tk ? 1 : .6f).Ad("hop").Tikla(() => { if (!tk) { takimsiz(); return; } ses.Hoparlor = !ses.Hoparlor; Yenile(); });
            var satir = Dugum.Satir(SohbetSatiri(k, h), I("jest", Krem, false).Ad("jest").Tikla(() => { jest = !jest; menu = null; Yenile(); }), mb, hb).Diz(Hiza.Orta).En(Math.Max(212, 490 * k)).Boy(h).Kucul(0).Zemin("rgba(12,15,19,.72)").Kenar(1, "rgba(243,234,216,.32)").Cokgen(Kesik(0, 12 * k, 12 * k, 0));
            return Dugum.Satir(satir, Durum(k)).Diz(Hiza.Orta).Bosluk(20 * k).Mutlak(float.NaN, float.NaN, 33 * k, olcu.Sol).Canlandir(Canli.AsagidanGel, .5f);
        }
        async void MikDegis() { if (mikMesgul) return; var s = A.Ses; if (s.MikrofonAcik) { s.MikrofonKapat(); Yenile(); return; } mikMesgul = true; Yenile(); bool ok = false; try { ok = await s.MikrofonAc(); } finally { mikMesgul = false; Yenile(); } if (!ok && s.Hata.Length > 0) Y.Uyari(s.Hata); }

        Dugum SohbetSatiri(float k, float h)
        {
            var s = A.Sohbet; int okn = s.OzelOkunmamis; bool genel = okn == 0; string ad = "Global", metin = "Yazışmak için dokun", kanal = "global"; SohbetIletisi son = null;
            if (!genel) { double en = 0; foreach (var o in s.Ozel) if (o.Value.Okunmamis > 0 && o.Value.Iletiler.Count > 0) { var m = o.Value.Iletiler[o.Value.Iletiler.Count - 1]; if (m.Zaman >= en) { en = m.Zaman; son = m; kanal = o.Key; } } ad = "Arkadaş"; } else if (s.Genel.Count > 0) son = s.Genel[s.Genel.Count - 1];
            if (son != null) metin = son.Ad + ": " + son.Metin;
            return Dugum.Satir(Dugum.Sim("yazisma", 27 * k, Krem), Dugum.Yaz(ad, 26 * k, Tip.C7, genel ? Turuncu : "#ffd36b").Italik().Lh(1).Tek(), new Dugum().En(1).Boy(h * .55f).Kucul(0).Zemin(Cizgi), Dugum.Yaz(metin, 24 * k, Tip.C6, "#f0ece2").Lh(1.2f).Tek().Kucul(1).Esne(), Oge.Isaret(okn > 0 ? okn : s.GenelOkunmamis, 9)).Diz(Hiza.Orta).Bosluk(12 * k).Ic(0, 6 * k, 0, 13 * k).Esne().Boy(h).Tikla(() => O.SohbetAc(kanal)).Ad("sohbet");
        }

        Dugum Durum(float k)
        {
            float p = O.Uygulama.Pil; bool b = A.Baglanti.Bagli, yv = b && A.Baglanti.PingMs > 180; string r = !b ? "#e5483b" : yv ? "#ffc53a" : "#57dd6f"; var c = Dugum.Satir().Diz(Hiza.Son).Bosluk(2.5f * k); for (int i = 0; i < 4; i++) c.Ekle(new Dugum().En(4.4f * k).Boy((8 + i * 4.6f) * k).Zemin(!b && i > 0 || yv && i > 2 ? "rgba(255,255,255,.3)" : r));
            return Dugum.Satir(c, p < 0 ? null : Dugum.Satir(new Dugum().En(30 * k).Boy(18 * k).Kenar(1.2f, Krem).Kose(3 * k).Ekle(new Dugum().Mutlak(.8f, float.NaN, .8f, .8f).En((30 * k - 4) * p).Zemin(p < .2f ? "#e5483b" : "#57dd6f").Kose(1)), new Dugum().En(1.6f).Boy(7 * k).Zemin(Krem)).Diz(Hiza.Orta)).Diz(Hiza.Orta).Bosluk(12 * k);
        }

        public void HareketAc() { jest = true; menu = null; Yenile(); }
        // ---------------------------------------------------------------- hareket çarkı (web/jest.js; yalnız lobide geçerli olanlar)
        static readonly (int no, string ad, string sim, string hak)[] Hareketler = { (0, "Asker selamı", "jest_selam", null), (1, "El salla", "jest_el_salla", null), (2, "Zafer", "jest_zafer", null), (3, "Onayla", "jest_onayla", null), (4, "Dans", "jest_dans", null), (5, "Tavuk dansı", "jest_tavuk", null), (6, "Salsa", "jest_salsa", null), (7, "Perende", "jest_perende", null), (12, "Kelebek Dansı", "jest_kelebek", "j.Dans_Kelebek") };
        Dugum Jest(float k)
        {
            var g = new Dugum().Izgara(3).Bosluk(6);
            foreach (var j in Hareketler) { if (j.hak != null && !A.Profil.HakVar(j.hak)) continue; int no = j.no; g.Ekle(Dugum.Sutun(Dugum.Sim(j.sim, 26, "#fff"), Dugum.Yaz(j.ad, 12, Tip.C7, "#eef0f2").Lh(1.1f).Tek()).Ortala().Bosluk(3).Boy(56).Kose(6).Zemin("rgba(16,20,25,.9)").Kenar(1, "rgba(255,255,255,.18)").Tikla(() => { A.Lobi.JestYap(no); if (sahne != null) sahne.Jest(O.Ben, no); jest = false; Yenile(); })); }
            return Dugum.Sutun(g).En(276).Ic(8).Kose(10).Zemin("rgba(12,15,19,.92)").Kenar(1, "rgba(255,255,255,.18)").Mutlak(float.NaN, float.NaN, 88 * k, olcu.Sol + 190 * k).Canlandir(Canli.Buyu, .15f).Tikla(() => { }, true);
        }

        // ---------------------------------------------------------------- isim kutuları
        /// <summary>Kartın tasarımdaki ölçüleri (isim_kart.png iki katı): en, boy; dar kartta boy bu enden aşağısına göre küçülmez.</summary>
        const float KartW = 2130, KartH = 412, KartDar = 150;
        /// <summary>Oyuncu kartı: altın çerçeveli plaka, solda kişinin rütbe rozeti, bayrak ve ad, altında klanı ve görevi.</summary>
        void KutuEkle(Dugum kap, List<Kisi> ks, int i, float u)
        {
            var k = ks[i]; bool tk = ks.Count > 1, lider = tk && k.gid == A.Lobi.Lider; float l = u / .844f, en = Math.Min(205 * l, Aralik(ks)), s = Math.Max(en, KartDar * l) / KartW, h = KartH * s, tam = en / s; bool dar = tam < KartW - 1; string gid = k.gid; bool sec = menu == gid, cik = k.ben && O.Takimda; string renk = k.koptu ? "#a9b0b6" : "#fbf3e2";
            Dugum Dl(float a, float b, float x, float w) => Dugum.Res("Arayuz/Lobi/isim_kart", Sigdir.Doldur).Kesit(a / 2144, 0, (b - a) / 2144, 1).En(w * s).Boy(418 * s).Mutlak(-2 * s, float.NaN, float.NaN, x * s);
            var n = new Dugum().En(en).Boy(h); if (dar) { float sl = 786, sg = 190, o = tam + 14 - sl - sg; n.Ekle(Dl(786, 1226, sl - 8, o + 2), Dl(0, sl, -7, sl), Dl(2144 - sg, 2144, tam + 7 - sg, sg)); } else n.Ekle(Dl(0, 2144, -7, 2144));
            float rb = dar ? 470 : 634, rx = dar ? -20 : -1, sol = dar ? 440 : 644; n.Ekle(Oge.Rozet(k.kademe, rb * s, false).Mutlak((162 - rb / 2) * s, float.NaN, float.NaN, rx * s)); if (k.koptu) n.Saydam(.72f);
            Dugum sag = cik && ks.Count > 2 ? null : dar ? null : cik ? Dugum.Satir(Dugum.Sim("cikis", 120 * s, "#fff")).Ortala().Kare(190 * s).Dis(0, -60 * s).Kucul(0).Tikla(() => { menu = null; A.Lobi.TakimdanAyril(); Y.Uyari("Takımdan ayrıldın"); }).Ad("ayril") : Dugum.Sim("ok_yukari", 84 * s, sec ? "#ffc23a" : "#fbf3e2");
            n.Ekle(Dugum.Satir(Oge.Bayrak(k.ulke, (dar ? 110 : 140) * s)?.Kose(10 * s), Dugum.Yaz(k.ad, (dar ? 176 : 190) * s, Tip.C7, renk).Lh(1.15f).Tek().YGolge("0 1px 2px rgba(0,0,0,.8)").Kucul(1).Esne(), k.pc ? Oge.Pc() : null, A.Ses.Konusuyor(gid) || k.ben && A.Ses.BenKonusuyorum ? Dugum.Sim("mikrofon_kucuk", 110 * s, "#6fe88a") : null,
                    dar && !lider ? k.hazir || !tk ? null : Dugum.Sim("hazir_degil", 90 * s) : !tk || lider ? Dugum.Sim("oda_sahibi", 112 * s, "#fbf3e2") : Dugum.Sim(k.hazir ? "hazir_tik" : "hazir_degil", 112 * s), dar ? null : new Dugum().En(36 * s).Kucul(0), sag != null ? new Dugum().Kucul(0).Ekle(sag) : null)
                .Diz(Hiza.Orta).Bosluk((dar ? 20 : 34) * s).Boy(210 * s).Mutlak(33 * s, (dar ? 70 : 88) * s, float.NaN, sol * s));
            string ak = k.klan != null ? k.klan.Ad + " • " + Oge.RolAdi(k.klan.Rol) : Kademe.Ad(k.kademe);
            n.Ekle(Dugum.Satir(k.klan != null ? Oge.KlanLogo(k.klan.Logo, 134 * s) : null, Dugum.Yaz(ak, 112 * s, Tip.C7, "#f6bf45").Lh(1.2f).Tek().YGolge("0 1px 2px rgba(0,0,0,.8)").Kucul(1)).Diz(Hiza.Orta).Bosluk((dar ? 16 : 34) * s).Boy(150 * s).Mutlak(244 * s, 90 * s, float.NaN, (dar ? sol : k.klan != null ? 614 : sol) * s));
            var alt = Dugum.Sutun(n).En(en).Mutlak(0, float.NaN, float.NaN, 0).Otele(-50, 0).Ad("kisi_" + gid).Tikla(() => { menu = sec ? null : gid; jest = false; Yenile(); });
            if (cik && ks.Count > 2) alt.Ekle(Dugum.Satir(Dugum.Sim("cikis", 15 * l, "#fff")).Ortala().Kare(24 * l).Kose(3).Zemin("rgba(4,20,24,.92)").Kenar(1, "#e2b877").Mutlak(-28 * l, 0).Tikla(() => { menu = null; A.Lobi.TakimdanAyril(); Y.Uyari("Takımdan ayrıldın"); }).Ad("ayril")); // dar kartta ada yer kalsın
            bool cv = !k.koptu; var ust = !tk ? new Dugum().Mutlak(0, float.NaN, float.NaN, 0) /* durumu sol üstte yazar */ : Dugum.Satir(new Dugum().Kare(6).Kose(3).Zemin(cv ? "#3ad65a" : "#8b9197").Golge(cv ? "0 0 5px #3ad65a" : ""), Dugum.Yaz(cv ? "Çevrim içi" : "Çevrim dışı", 11.5f * u, Tip.B7, cv ? "#8df0a2" : "#b4bac0").Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(4).Boy(16 * u).Ic(0, 6).Kose(8 * u).Zemin("rgba(8,11,14,.62)").Mutlak(0, float.NaN, float.NaN, 0).Otele(-50, -100);
            if (!Yer(ks, i, out float bx, out float by, out float ax, out float ay)) { ust.Gizle(true); alt.Gizle(true); } ust.Mutlak(by, float.NaN, float.NaN, bx).Otele(-50, -100); alt.Mutlak(ay, float.NaN, float.NaN, ax).Otele(-50, 0);
            kap.Ekle(ust, alt); kutular.Add((gid, ust, alt));
        }
        /// <summary>Aynı hizadaki kutuların en dar aralığı.</summary>
        float Aralik(List<Kisi> ks)
        {
            float a = 999; for (int i = 0; i < ks.Count; i++) for (int j = 0; j < i; j++) if (Yer(ks, i, out _, out _, out float x, out float y) && Yer(ks, j, out _, out _, out float p, out float q) && Math.Abs(y - q) < 40) a = Math.Min(a, Math.Abs(x - p)); return Math.Max(74, a - 5);
        }
        /// <summary>İsim kutusu en alttaki yazışma satırına değmez.</summary>
        float KutuAlt => Y.Boy - 90 * olcu.K - 58 * U;
        /// <summary>Tek kişinin büyük kartı soldaki RP kartına değmez.</summary>
        float KutuX(float ax, int kisi) => kisi > 1 ? ax : Math.Max(ax, olcu.RpSag + 16 * olcu.K + 205 * U / .844f / 2);
        /// <summary>Baş üstü ve isim kutusu yerleri.</summary>
        bool Yer(List<Kisi> ks, int i, out float bx, out float by, out float ax, out float ay)
        {
            var s = O.LobiSahne; ax = ay = 0; if (s != null) { if (!s.Yer(ks[i].gid, true, out bx, out by) || !s.Yer(ks[i].gid, false, out ax, out ay)) return false; }
            else { var d = new Sahneler.LobiDuzen { Kisi = ks.Count }; d.Ekran(olcu); var kam = d.KameraYeri(d.Lobi); var y = d.Diz(i); d.Yansit(kam, y.x, d.Boy, y.z, out bx, out by); d.Yansit(kam, y.x, 0, y.z, out ax, out ay); }
            ax = KutuX(ax, ks.Count); ay = Math.Min(ay, KutuAlt); return true;
        }
        /// <summary>Sahnedeki kişiler kıpırdadı: kutular yeniden dizilmeden taşınır.</summary>
        void KutuYer()
        {
            if (!Acik || sahne == null) return; if (sahne is ILobiArac la && la.AracHazir != aracVar) { Yenile(); return; } for (int i = 0; i < kutular.Count; i++) { var (g, ust, alt) = kutular[i]; bool v = sahne.Yer(g, true, out float bx, out float by) & sahne.Yer(g, false, out float ax, out float ay); if (v == ust.gizli) { Yenile(); return; } if (!v) continue; ust.YerKoy(bx, by); alt.YerKoy(KutuX(ax, kutular.Count), Math.Min(ay, KutuAlt)); }
        }
        void MenuKutusu(Dugum kok, List<Kisi> ks)
        {
            int i = ks.FindIndex(x => x.gid == menu); if (i < 0) { menu = null; return; } var k = ks[i]; if (!Yer(ks, i, out _, out _, out float ax, out float ay)) return; string g = k.gid, ad = k.ad;
            var L = Dugum.Sutun().En(156).Zemin("rgba(17,21,26,.96)").Kenar(1, "rgba(255,255,255,.18)").Kose(5).Golge("0 8px 24px rgba(0,0,0,.6)").Kirp();
            void E(string y, Action a, string renk = "#eef1f3") { L.Ekle(Dugum.Yaz(y, 15, Tip.C7, renk).Lh(1).Tek().YOrta().Boy(44).KenarU(L.cocuk.Count > 0 ? 1 : 0, "rgba(255,255,255,.1)").Tikla(() => { menu = null; Yenile(); a(); })); }
            E("Profil", () => O.ProfilAc(g)); if (O.Takimda && O.Lider && !k.ben) { if (!k.koptu) E("Lobiyi devret", () => Is(async () => { await A.Lobi.LiderlikDevret(g); Y.Uyari($"Lobi {ad} adlı oyuncuya devredildi"); }, Y_Uyari)); E("Odadan at", () => Is(async () => { await A.Lobi.TakimdanCikar(g); Y.Uyari($"{ad} odadan çıkarıldı"); }, Y_Uyari), "#ff8a7e"); }
            float h = L.cocuk.Count * 44 + 2; kok.Ekle(L.Mutlak(Math.Max(6, Math.Min(Y.Boy - h - 6, ay - h - 6)), float.NaN, float.NaN, Math.Max(6, Math.Min(Y.En - 162, ax - 78))));
        }
        void Y_Uyari(string s) => Y.Uyari(s);
    }
}
