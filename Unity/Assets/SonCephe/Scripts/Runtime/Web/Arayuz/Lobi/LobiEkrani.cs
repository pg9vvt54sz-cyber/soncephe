using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Lobi (web/index.html #lobby, stil31lobi.css, lobiad.js): 3B sahnenin üstündeki profil, arkadaş yuvaları, etkinlik kartı, harita kartı, BAŞLAT / HAZIR OL,
    /// isim kutuları ve alt menü. Karakterler ILobiSahne'dedir; sahne yoksa yalnız arka plan resmi görünür.
    /// </summary>
    public sealed class LobiEkrani : OyunEkrani
    {
        const string Koyu = "linear-gradient(100deg,rgba(24,26,29,.9),rgba(30,32,36,.62))", G2 = "0 1px 2px #000";
        string menu; bool jest, mikMesgul; int slayt; double slaytT; ILobiSahne sahne; bool indGit; float indX = float.NaN, indY, cekX, cekY, cekT;
        readonly List<(string gid, Dugum ust, Dugum alt)> kutular = new List<(string, Dugum, Dugum)>(); readonly List<LobiKisi> gelen = new List<LobiKisi>();
        public override Konu Konular => (Konu)~0;

        public override void Acildi()
        {
            SahneBagla(); slaytT = Y.Zaman;
            string s = Y.Cihaz.Oku("indYer", ""); int n = s.IndexOf(' '); var C = System.Globalization.CultureInfo.InvariantCulture; var F = System.Globalization.NumberStyles.Float; if (n > 0 && float.TryParse(s.Substring(0, n), F, C, out float x) && float.TryParse(s.Substring(n + 1), F, C, out float y)) { indX = x; indY = y; }
        }
        /// <summary>3B sahne ekrandan sonra da açılabilir (Unity sahnesi yüklenirken).</summary>
        void SahneBagla() { var s = O.LobiSahne; if (ReferenceEquals(s, sahne)) return; if (sahne != null) sahne.Degisti -= KutuYer; sahne = s; if (s != null) { s.Degisti += KutuYer; s.Tazele(); } Yenile(); }
        public override void Kare(double sn) => SahneBagla();
        public override void Dondu() => O.YukselmeGoster();
        public override void Kapandi() { if (sahne != null) sahne.Degisti -= KutuYer; sahne = null; }
        public override void Geri() { if (menu != null || jest) { menu = null; jest = false; Yenile(); } else Y.Onayla("Oyundan çıkılsın mı?", "ÇIK", () => { O.Uygulama.OyundanCik(); return System.Threading.Tasks.Task.CompletedTask; }); }
        public override void Saniye()
        {
            if (Y.Zaman - slaytT >= 5) { slaytT = Y.Zaman; slayt = (slayt + 1) % 3; Yenile(); }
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
        static readonly float[][] Dizilis = { new[] { 0f }, new[] { -.17f, .17f }, new[] { -.26f, 0, .26f }, new[] { -.37f, -.12f, .125f, .365f } };

        public override Dugum Ciz()
        {
            float u = U; var a = A; kutular.Clear(); if (a == null) return new Dugum(); var ks = Kisiler();
            var kok = new Dugum().Mutlak(0, 0, 0, 0);
            if (O.LobiSahne == null) kok.Ekle(Dugum.Res("Arayuz/Lobi/lobi_us").Dolu());
            kok.Ekle(new Dugum().Dolu().Cek(c => { if (sahne != null) sahne.Dondur(c.dx); }).Tikla(() => { if (menu != null || jest) { menu = null; jest = false; Yenile(); } else if (sahne is ILobiDokunus d) d.Dokun(); }, true));
            var ic = new Dugum().Mutlak(Y.GU, Y.GR, Y.GA, Y.GS); kok.Ekle(ic);
            var kutu = new Dugum().Dolu(); kok.Ekle(kutu); for (int i = 0; i < ks.Count; i++) KutuEkle(kutu, ks, i, u);
            ic.Ekle(Profil(u), Arkadas(u), SagUst(u), Oyna(u, ks), Menu(u), Durum(u), Indirme(u)); if (jest) ic.Ekle(Jest(u)); if (menu != null) MenuKutusu(kok, ks);
            return kok;
        }

        /// <summary>Sol sütunun yeri (güvenli alana göre): ekranın kenarına yakın; çentik soldaysa hemen yanında, köşe yuvarlaksa ondan içeride.</summary>
        float Sol(float u) => Y.GS <= 0 ? 8 * u : (Y.CentikS > 0 ? Math.Min(Y.CentikS + 2, Y.GS + 8 * u) : Math.Min(18, Y.GS + 8 * u)) - Y.GS;
        // ---------------------------------------------------------------- sol üst
        Dugum Profil(float u) => Dugum.Satir(new Dugum().Kucul(0).Ekle(Oge.Benim(A, 47 * u), Dugum.Yaz(A.Profil.Seviye.ToString(), 11.5f * u, Tip.C7, "#fff").Lh(1).YSag().Tek().YGolge("0 0 2px #000,0 1px 2px #000").En(24 * u).Mutlak(float.NaN, 1 * u, 2 * u)),
            Dugum.Yaz(A.Profil.Ad, 18 * u, Tip.C7, "#fff").Lh(1.2f).Tek().Ara(.3f).YGolge("0 1px 3px #000,0 0 6px rgba(0,0,0,.6)").EnCok(150 * u)).Diz(Hiza.Orta).Bosluk(8 * u).Boy(46 * u).Mutlak(7 * u, float.NaN, float.NaN, Sol(u)).Tikla(() => O.Sayfa("profil")).Ad("profil").Canlandir(Canli.YukaridanGel, .5f);

        Dugum Arkadas(float u)
        {
            var ar = A.Arkadaslar; gelen.Clear(); ar.GelenIstekler(gelen); var y = Dugum.Satir().Bosluk(5 * u).Ic(1 * u, 0, 0, 6 * u); int n = 0, cev = 0; foreach (var x in ar.Liste) { var k = ar.Kisi(x.Key); if (k != null && k.Cevrimici) cev++; }
            foreach (var m in A.Lobi.Uyeler) if (n < 4) { n++; y.Ekle(Yuva(m.Gid, m.Ad, "", u, m.Gid == A.Lobi.Lider ? "#ffd36b" : "#3ad65a")); }
            foreach (var x in ar.Liste) { if (n >= 4) break; var k = ar.Kisi(x.Key); if (k == null || !k.Cevrimici || UyeMi(x.Key)) continue; n++; y.Ekle(Yuva(x.Key, x.Value, k.Cerceve, u, "#3ad65a")); }
            foreach (var x in ar.Liste) { if (n >= 4) break; var k = ar.Kisi(x.Key); if (k != null && k.Cevrimici || UyeMi(x.Key)) continue; n++; y.Ekle(Yuva(x.Key, x.Value, "", u, null)); }
            for (; n < 4; n++) y.Ekle(Dugum.Satir(Dugum.Sim("kisi", 16 * u, "rgba(255,255,255,.3)")).Ortala().Kare(28 * u).Zemin("rgba(16,19,24,.62)").Kenar(1, "rgba(255,255,255,.22)").Kose(2));
            return Dugum.Sutun(Dugum.Satir(Dugum.Yaz(cev + "/" + ar.Liste.Count, 14.5f * u, Tip.C7, "#b9c1cc").Lh(1).Tek().Ara(.4f), Dugum.Satir(Dugum.Sim("zil", 18 * u, "#ffb400")).Ortala().En(24 * u).Boy(22 * u).Kucul(0).Ekle(gelen.Count > 0 ? new Dugum().Kare(7).Kose(4).Zemin("#ff2f55").Mutlak(0, 0) : null).Tikla(() => O.Sayfa(gelen.Count > 0 ? "istekler" : "arkadas")).Ad("zil")).Dagit(Dagit.Arasi).Diz(Hiza.Orta).Ic(0, 2 * u, 0, 7 * u).Boy(20 * u), y)
                .En(Math.Max(104, 123.2f * u) + 26 * u).Boy(53 * u).Mutlak(58 * u, float.NaN, float.NaN, Sol(u)).Zemin("linear-gradient(rgba(58,66,80,.84),rgba(40,46,57,.84))").Tikla(() => O.Sayfa("arkadas")).Ad("arkadas").Canlandir(Canli.SoldanGel, .5f);
        }
        bool UyeMi(string g) { foreach (var m in A.Lobi.Uyeler) if (m.Gid == g) return true; return false; }
        static Dugum Yuva(string gid, string ad, string cer, float u, string nokta) => new Dugum().Kare(28 * u).Saydam(nokta == null ? .5f : 1).Ekle(Oge.Avatar(28 * u, null, gid, ad, cer), nokta != null ? new Dugum().Kare(7 * u).Kose(4 * u).Zemin(nokta).Kenar(1, "#14181d").Mutlak(float.NaN, -1, -1) : null);

        Dugum Indirme(float u)
        {
            float b = Math.Max(38, 45 * u), en = Y.En - Y.GS - Y.GR, boy = Y.Boy - Y.GU - Y.GA; var p = O.Uygulama.Paketler; bool iniyor = p != null && p.Iniyor, eksik = p != null && p.Eksik("Harita_Ada") + p.Eksik("Harita_Canakkale") + p.Eksik("Arac") > 0;
            float x = float.IsNaN(indX) ? 222 * u : Kis(indX * (en - b), en - b), y = float.IsNaN(indX) ? 17 * u : Kis(indY * (boy - b), boy - b); Dugum d = null; const float pay = 4; float Kis(float v, float e) => Math.Max(pay, Math.Min(e - pay, v));
            d = Dugum.Satir(iniyor ? Dugum.Yaz("%" + (p.Toplam > 0 ? (int)(p.Inen * 100.0 / p.Toplam) : 0), 12, Tip.C7, "#ffd36b").Lh(1).Tek() : Dugum.Sim("indir", b * .52f, "#ffd36b")).Ortala().Kare(b).Mutlak(y, float.NaN, float.NaN, x).Zemin(Koyu).Kenar(iniyor ? 2 : 1, iniyor ? "#ffd36b" : "rgba(255,255,255,.16)").Kose(b / 2)
                .Ekle(eksik && !iniyor ? new Dugum().Kare(9).Kose(5).Zemin("#ff2f55").Mutlak(0, 1) : null).Ad("indir").Tikla(() => Y.Ac(new IndirmelerEkrani()))
                .Cek(c => { if (c.basladi) { indGit = false; cekX = d.x; cekY = d.y; cekT = 0; } cekX += c.dx; cekY += c.dy; cekT += Math.Abs(c.dx) + Math.Abs(c.dy); if (!indGit && cekT < 8) return; indGit = true; float nx = Kis(cekX, en - b), ny = Kis(cekY, boy - b); indX = nx / (en - b); indY = ny / (boy - b); d.YerKoy(nx, ny); if (c.bitti) { Y.Cihaz.Yaz("indYer", indX.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture) + " " + indY.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)); } });
            return d;
        }

        // ---------------------------------------------------------------- sağ üst: UC, RP, mağaza, etkinlik kartı
        Dugum SagUst(float u)
        {
            float en = Math.Max(112, 163 * u); var rp = A.Rp; bool bekler = rp.Bekleyen > 0 || GorevBekler();
            var slaytlar = new[] {
                Slayt("Etkinlikler", "Arayuz/Esya/arac_SporAraba", "KIZIL GT", "linear-gradient(105deg,#f29a7c,#f7c3a4 34%,#8ed8cf 70%,#2b3b47 78%)", .7f, .82f, "etkinlik"),
                Slayt(rp.SetAdi.Length > 0 ? Kit.Buyuk(rp.SetAdi) : "ROYALE PASS", "Arayuz/Rp/av_kralice", rp.Bitis > 0 ? Math.Max(0, (int)Math.Ceiling((rp.Bitis - AgSaat.Simdi) / 864e5)) + " gün kaldı" : "Royale Pass", "linear-gradient(120deg,#8a2a78,#d94f9b)", .44f, 1.04f, "rp"),
                Slayt("Mağaza", "Arayuz/Esya/kostum_gecekralicesi", "BUZ DİYARI · MASKARA", "linear-gradient(105deg,#2a0709,#a3161c 46%,#e0463a 76%,#2a0709 82%)", .66f, 1.12f, "sans") };
            Dugum Slayt(string ad, string gor, string et, string zemin, float ge, float be, string sayfa)
            {
                float h = 58.3f * en / 137.6f; return new Dugum().Dolu().Zemin(zemin).Kirp().Tikla(sayfa == null ? null : (Action)(() => { if (sayfa == "sans") O.SansAc(""); else O.Sayfa(sayfa); })).Ekle(Dugum.Res(gor, Sigdir.Icer).En(en * ge).Boy(h * be).Mutlak(h * (1 - be) / 2 + 1, float.NaN, float.NaN, en * (sayfa == "rp" ? .2f : .09f)),
                    Dugum.Yaz(ad, 11.3f * en / 137.6f, Tip.C7, "#fff").Lh(1).Tek().YGolge("0 0 3px #000,0 1px 2px #000").Mutlak(float.NaN, float.NaN, 2.9f, 5.5f), Dugum.Yaz(et, 7.7f * en / 137.6f, Tip.C7, "#14181c").Lh(1.1f).Tek().Ic(1.2f, 3.9f).Mutlak(4.1f, float.NaN, float.NaN, 5.5f).Zemin("#ffe03a"));
            }
            var nokta = Dugum.Satir().Bosluk(3).Mutlak(float.NaN, en * .2f, 4.1f); for (int i = 0; i < 3; i++) nokta.Ekle(new Dugum().En(i == slayt ? 12.4f : 5.5f).Boy(2).Zemin(i == slayt ? "#ffd21f" : "rgba(10,14,18,.75)"));
            return Dugum.Sutun(
                Dugum.Satir(Oge.Uc(A.Cuzdan.Uc, 14.4f * en / 137.6f), Dugum.Satir(Dugum.Yaz("+", 13, Tip.O7, "#fff").Lh(.7f).Tek()).Ortala().Kare(12).Zemin("rgba(20,26,32,.8)")).Diz(Hiza.Orta).Bosluk(4.8f).Boy(23.4f).Kendi(Hiza.Son).Tikla(() => O.Sayfa("uc")).Ad("uc"),
                Dugum.Satir(
                    Dugum.Satir(Dugum.Sim("rp", 28, "#ffd0e8"), Dugum.Yaz("RP", 8.5f, Tip.O7, "#ffd0e8").Lh(1).Tek().Yer(new Olcu(0, 50), default, default, new Olcu(0, 50)).Otele(-50, -50)).Ortala().Esne().Zemin("linear-gradient(150deg,rgba(255,95,176,.75),rgba(110,30,130,.8))").Tikla(() => O.Sayfa("rp")).Ad("rp")
                        .Ekle(Dugum.Yaz(rp.Seviye.ToString(), 11, Tip.C7, "#c02a7c").Lh(1.45f).Ara(.3f).Tek().YOrta().Ic(0, 3).EnAz(17).Mutlak(float.NaN, -3, -3).Zemin("#fff").Kose(8).Ustte(), bekler ? new Dugum().Kare(9).Kose(5).Zemin("#ff2f55").Mutlak(-3, -3) : null),
                    Dugum.Satir(Dugum.Sim("sepet", 26, "#fff")).Ortala().Esne().Tikla(() => O.SansAc("")).Ad("sepet")).Diz(Hiza.Esnet).Boy(Math.Max(33, 41.6f * u)).Zemin("rgba(30,40,54,.9)"),
                new Dugum().Boy(58.3f * en / 137.6f).Zemin("#1c232c").Kirp().Ekle(slaytlar[slayt].Anahtar("s" + slayt).Canlandir(Canli.SolukBelir, .3f), Dugum.Satir(Dugum.Yaz((slayt + 1).ToString(), 12.4f, Tip.C7, "#fff").Lh(1).Tek(), Dugum.Sim("ok_sag", 10, "#fff")).Ortala().Bosluk(3).En(26).Mutlak(0, 0, 0).Zemin("linear-gradient(90deg,transparent,rgba(12,16,20,.82) 40%)").Tikla(() => { slayt = (slayt + 1) % 3; slaytT = Y.Zaman; Yenile(); }).Ad("sonraki"), nokta))
                .En(en).Mutlak(4, 8).Canlandir(Canli.SagdanGel, .5f);
        }
        bool GorevBekler() { var r = A.Rp; foreach (var g in r.Gunluk) if (g.Durum == 1) return true; foreach (var h in r.Haftalik) foreach (var g in h.Gorevler) if (g.Durum == 1) return true; foreach (var g in r.SezonGorevleri) if (g.Durum == 1) return true; return false; }

        // ---------------------------------------------------------------- sol alt: oda, harita, başlat
        Dugum Oyna(float u, List<Kisi> ks)
        {
            float en = 176 * u; var h = O.Harita; var oda = A.OzelOda.Oda; var E = A.Eslesme; Dugum bas;
            if (E.Durum != EslesmeDurumu.Yok)
                bas = Dugum.Satir(Dugum.Sutun(Dugum.Yaz(E.Durum == EslesmeDurumu.Sirada && E.Sira > 0 ? "Sırada: " + E.Sira : "Maç aranıyor", 14 * u, Tip.C7, "#ffd36b").Lh(1.1f).Tek(), Dugum.Yaz("", 26 * u, Tip.C7, "#fff").Lh(1).Tek().CanliYazi(() => Sure(Y.Zaman - O.AramaBasi))).Bosluk(2).Esne().Ic(0, 0, 0, 10 * u), Dugum.Yaz("İptal", 17 * u, Tip.C7, "#fff").Lh(1).Tek().YOrta().Ic(0, 12 * u).Boy(new Olcu(0, 100)).Zemin("rgba(229,72,59,.85)").Tikla(O.AramayiBirak).Ad("iptal"))
                    .Diz(Hiza.Orta).Boy(Math.Max(44, 65 * u)).Zemin("rgba(16,20,25,.92)").Kenar(1, "#ffe81f");
            else
            {
                string y = O.BaslaYazisi; bool hz = y == "HAZIR"; bas = Dugum.Satir(Dugum.Yaz(y, (y.Length > 7 ? 36 : 41.4f) * u, Tip.C7, "#0c0c0a").Lh(1).Ara(.5f).Tek(), hz ? Dugum.Sim("onay", 26 * u, "#0c0c0a") : null).Ortala().Bosluk(8 * u).Boy(Math.Max(44, 65 * u)).Zemin(hz ? "linear-gradient(#8df07a,#4ed23f)" : "linear-gradient(#fff34d,#ffe81f)").Tikla(O.Basla).Ad("basla");
            }
            return Dugum.Sutun(
                Dugum.Satir(Dugum.Sim("ev", 15.4f * u, "#06262b"), Dugum.Yaz(oda != null ? $"ODA {oda.No} · {oda.Oyuncular.Length} kişi" : "Oda Kur", 16 * u, Tip.C7, "#06262b").Lh(1).Tek().Ara(.3f)).Ortala().Bosluk(6).Boy(Math.Max(21, 24.9f * u)).Dis(0, 0, -4 * u, 0).Zemin("#22dbe8").Tikla(O.OdaAc).Ad("oda"),
                new Dugum().Boy(88 * u).Zemin("#1a1e22").Kirp().Tikla(() => Y.Ac(new HaritaEkrani())).Ad("harita").Ekle(Dugum.Res(h.Gorsel).Dolu(), new Dugum().Dolu().Zemin("linear-gradient(rgba(0,0,0,.38),transparent 38%,transparent 52%,rgba(6,9,12,.86))"),
                    Dugum.Yaz(O.EtiketYazisi, 13.5f * u, Tip.C7, "#fff").Lh(1.1f).Tek().YGolge("0 0 3px #000," + G2).Mutlak(5 * u, 6 * u), O.OtoGorunur ? Dugum.Yaz("Oto takım: " + (O.OtoTakim ? "Açık" : "Kapalı"), 11.8f * u, Tip.C7, O.OtoTakim ? "#7dff97" : "#ffb3a8").Lh(1.1f).Tek().YGolge(G2).Mutlak(21.2f * u, 6 * u) : null,
                    Dugum.Satir(Dugum.Sim("takim", 19 * u, "#fff"), Dugum.Yaz(O.TurYazisi, 14 * u, Tip.C6, "#fff").Lh(1.15f).Tek().YGolge(G2), new Dugum().En(1).Boy(15 * u).Zemin("rgba(255,255,255,.6)"), Dugum.Yaz(h.Ad, 14 * u, Tip.C6, "#fff").Lh(1.15f).Tek().YGolge(G2).Kucul(1)).Diz(Hiza.Orta).Bosluk(5 * u).Ic(0, 6 * u).Boy(24 * u).Mutlak(float.NaN, 0, 0, 0)),
                bas).Bosluk(4 * u).En(en).Mutlak(float.NaN, float.NaN, 10 - Y.GA * .5f, Sol(u)).Canlandir(Canli.SoldanGel, .5f);
        }
        static string Sure(double s) { int n = Math.Max(0, (int)s); return n / 60 + ":" + (n % 60).ToString("00"); }

        // ---------------------------------------------------------------- alt: menü, yazışma satırı, ses
        Dugum Menu(float u)
        {
            Dugum B(string ad, string sim, string sayfa, int isaret = 0) => Dugum.Sutun(Dugum.Sim(sim, 20 * u, "#ffd36b"), Dugum.Yaz(ad, 13 * u, Tip.C7, "#fff").Italik().Lh(1.2f).Ara(.2f).Tek().YGolge("0 1px 3px #000")).Ortala().Bosluk(3 * u).En(82 * u).Boy(43).Tikla(() => O.Sayfa(sayfa)).Ad("m_" + sayfa).Ekle(isaret > 0 ? Oge.Isaret(isaret, 10).Mutlak(0, 18 * u) : null);
            var ses = A.Ses; bool tk = O.Takimda && A.Lobi.Uyeler.Count > 0 && ses.Tur != SesTuru.Yok; bool mik = ses.MikrofonAcik, hop = ses.Hoparlor, bk = ses.BasKonusKipi;
            // yalnız simge: arkasında kutu ve çerçeve yok, zeminden koyu gölgesiyle ayrılır; kapalıyken üstü kırmızı çizilir
            Dugum S(string sim, string renk, bool acik, string yazi = null) { Dugum K(string s, string r, float kay = 0) => Dugum.Sim(s, 30, r).Mutlak(kay, float.NaN, float.NaN, kay); return Dugum.Sutun(new Dugum().Kare(30).Ekle(K(sim, "rgba(0,0,0,.6)", 1.5f), K(sim, renk), acik ? null : K("capraz", "#ff6a5c")), yazi == null ? null : Dugum.Yaz(yazi, 11.5f * u, Tip.C7, "#fff").Lh(1).Tek().YGolge("0 1px 3px #000")).Ortala().Bosluk(1).En(Math.Max(44, 46 * u)).Boy(Math.Max(42, 44 * u)); }
            Dugum mb = null, hb = null;
            if (tk)
            {
                mb = S("mikrofon", mik ? "#5fe07c" : "#fff", mik, bk ? "Bas-konuş" : null).Ad("mik").Saydam(mikMesgul ? .7f : 1);
                if (bk) mb.Bas(() => { ses.Bas(true); Yenile(); }, () => { ses.Bas(false); Yenile(); }); else mb.Tikla(MikDegis);
                hb = S(hop ? "hoparlor" : "hoparlor_kapali", "#fff", hop).Ad("hop").Tikla(() => { ses.Hoparlor = !ses.Hoparlor; Yenile(); });
            }
            var konus = mb == null ? null : Dugum.Satir(mb, hb).Bosluk(4 * u).Kucul(0); // yazışma satırının üstünde, sağda: dördüncü oyuncunun isim kutusuna değmez
            var ust = Dugum.Satir(SohbetSatiri(u, tk), Dugum.Satir(Dugum.Sim("jest", 28, "#fff").Saydam(.95f)).Ortala().En(46 * u).Boy(Math.Max(26, 28 * u)).Kucul(0).Ad("jest").Tikla(() => { jest = !jest; menu = null; Yenile(); })).Diz(Hiza.Son).Bosluk(6 * u);
            return Dugum.Sutun(konus, ust, Dugum.Satir(B("SIRALAMA", "sira", "siralama"), B("KLAN", "klan", "klan", A.Klan.Benim != null ? A.Klan.Okunmamis : 0), B("KARAKTER", "karakter", "karakter"), B("ENVANTER", "envanter", "envanter"), B("AYARLAR", "ayar", "ayarlar")).Bosluk(6 * u).Kucul(0)).Diz(Hiza.Son).Bosluk(8 * u).Mutlak(float.NaN, 8 * u, 4 - Y.GA * .5f).Canlandir(Canli.AsagidanGel, .5f);
        }
        async void MikDegis() { if (mikMesgul) return; var s = A.Ses; if (s.MikrofonAcik) { s.MikrofonKapat(); Yenile(); return; } mikMesgul = true; Yenile(); bool ok = false; try { ok = await s.MikrofonAc(); } finally { mikMesgul = false; Yenile(); } if (!ok && s.Hata.Length > 0) Y.Uyari(s.Hata); }

        Dugum SohbetSatiri(float u, bool dar)
        {
            var s = A.Sohbet; int okn = s.OzelOkunmamis; bool genel = okn == 0; string ad = "Global", metin = "Yazışmak için dokun", kanal = "global"; SohbetIletisi son = null;
            if (!genel) { double en = 0; foreach (var o in s.Ozel) if (o.Value.Okunmamis > 0 && o.Value.Iletiler.Count > 0) { var m = o.Value.Iletiler[o.Value.Iletiler.Count - 1]; if (m.Zaman >= en) { en = m.Zaman; son = m; kanal = o.Key; } } ad = "Arkadaş"; } else if (s.Genel.Count > 0) son = s.Genel[s.Genel.Count - 1];
            if (son != null) metin = son.Ad + ": " + son.Metin;
            return Dugum.Satir(Dugum.Sim("yazisma", 16 * u, "#dfe4e8"), Dugum.Yaz(ad, 15 * u, Tip.C7, genel ? "#7fd08a" : "#ffd36b").Lh(1).Tek(), Dugum.Yaz(metin, 14 * u, Tip.B5, "#eef0f2").Lh(1.2f).Tek().Kucul(1).Esne(), Oge.Isaret(okn > 0 ? okn : s.GenelOkunmamis, 10)).Diz(Hiza.Orta).Bosluk(6 * u).Ic(0, 9 * u)
                .En(dar ? 150 * u : Math.Max(150, 210 * u)).Boy(Math.Max(26, 28 * u)).Zemin("linear-gradient(rgba(30,33,38,.88),rgba(16,18,21,.88))").Kose(3).Tikla(() => O.SohbetAc(kanal)).Ad("sohbet");
        }

        Dugum Durum(float u)
        {
            float p = O.Uygulama.Pil; bool b = A.Baglanti.Bagli, k = b && A.Baglanti.PingMs > 180; string r = !b ? "#e5483b" : k ? "#ffc53a" : "#3ad65a"; var c = Dugum.Satir().Diz(Hiza.Son).Bosluk(1.5f); for (int i = 0; i < 4; i++) c.Ekle(new Dugum().En(2.2f).Boy(3 + i * 2.3f).Zemin(!b && i > 0 || k && i > 2 ? "rgba(255,255,255,.3)" : r));
            return Dugum.Satir(c, p < 0 ? null : Dugum.Satir(new Dugum().En(19).Boy(10).Kenar(1.4f, "#dfe4e8").Kose(2).Ekle(new Dugum().Mutlak(.8f, float.NaN, .8f, .8f).En(14.6f * p).Zemin(p < .2f ? "#e5483b" : "#3ad65a").Kose(1)), new Dugum().En(1.6f).Boy(4).Zemin("#dfe4e8")).Diz(Hiza.Orta)).Diz(Hiza.Orta).Bosluk(5).Mutlak(float.NaN, float.NaN, 10 - Y.GA * .5f, Sol(u) + 184 * u); // BAŞLAT'ın sağında
        }

        public void HareketAc() { jest = true; menu = null; Yenile(); }
        // ---------------------------------------------------------------- hareket çarkı (web/jest.js; yalnız lobide geçerli olanlar)
        static readonly (int no, string ad, string sim, string hak)[] Hareketler = { (0, "Asker selamı", "jest_selam", null), (1, "El salla", "jest_el_salla", null), (2, "Zafer", "jest_zafer", null), (3, "Onayla", "jest_onayla", null), (4, "Dans", "jest_dans", null), (5, "Tavuk dansı", "jest_tavuk", null), (6, "Salsa", "jest_salsa", null), (7, "Perende", "jest_perende", null), (12, "Kelebek Dansı", "jest_kelebek", "j.Dans_Kelebek") };
        Dugum Jest(float u)
        {
            var g = new Dugum().Izgara(3).Bosluk(6);
            foreach (var j in Hareketler) { if (j.hak != null && !A.Profil.HakVar(j.hak)) continue; int no = j.no; g.Ekle(Dugum.Sutun(Dugum.Sim(j.sim, 26, "#fff"), Dugum.Yaz(j.ad, 12, Tip.C7, "#eef0f2").Lh(1.1f).Tek()).Ortala().Bosluk(3).Boy(56).Kose(6).Zemin("rgba(16,20,25,.9)").Kenar(1, "rgba(255,255,255,.18)").Tikla(() => { A.Lobi.JestYap(no); if (sahne != null) sahne.Jest(O.Ben, no); jest = false; Yenile(); })); }
            return Dugum.Sutun(g).En(276).Ic(8).Kose(10).Zemin("rgba(12,15,19,.92)").Kenar(1, "rgba(255,255,255,.18)").Mutlak(float.NaN, 8 * u, 74 + 60 * u).Canlandir(Canli.Buyu, .15f).Tikla(() => { }, true);
        }

        // ---------------------------------------------------------------- isim kutuları
        void KutuEkle(Dugum kap, List<Kisi> ks, int i, float u)
        {
            var k = ks[i]; bool tk = ks.Count > 1, lider = tk && k.gid == A.Lobi.Lider; float l = u * (ks.Count > 2 ? .86f : 1) / .844f, en = Math.Min(164 * l, Aralik(ks)); string gid = k.gid; bool sec = menu == gid;
            var n = Dugum.Satir(!tk || lider ? Dugum.Sim("oda_sahibi", 15 * l) : Dugum.Sim(k.hazir ? "hazir_tik" : "hazir_degil", 15 * l), Oge.Rozet(k.kademe, 20 * l), Oge.Bayrak(k.ulke, 11 * l), Dugum.Yaz(k.ad, 14 * l, Tip.C7, k.koptu ? "#a9b0b6" : "#fff").Lh(1.4f).Ara(.3f).Tek().Kucul(1).Esne(), k.pc ? Oge.Pc() : null,
                    A.Ses.Konusuyor(gid) || k.ben && A.Ses.BenKonusuyorum ? Dugum.Sim("mikrofon_kucuk", 12 * l, "#6fe88a") : null,
                    k.ben && O.Takimda && ks.Count > 2 ? null : k.ben && O.Takimda ? Dugum.Satir(Dugum.Sim("cikis", 15 * l, "#fff")).Ortala().Kare(22 * l).Kucul(0).Tikla(() => { menu = null; A.Lobi.TakimdanAyril(); Y.Uyari("Takımdan ayrıldın"); }).Ad("ayril") : Dugum.Sim("ok_yukari", 11 * l, "#fff"))
                .Diz(Hiza.Orta).Bosluk(4 * l).Ic(0, 5 * l).Boy(25 * l).Kose(3).Zemin(sec ? "linear-gradient(rgba(62,52,18,.92),rgba(22,18,8,.92))" : "linear-gradient(rgba(24,27,33,.86),rgba(9,11,14,.86))").Kenar(1, k.koptu ? "#6d7278" : "#e6dc4f").KenarU(2, k.koptu ? "#6d7278" : "#f0c640").Golge("0 0 5px rgba(240,215,70,.3)");
            var alt = Dugum.Sutun(n).En(en).Mutlak(0, float.NaN, float.NaN, 0).Otele(-50, 0).Ad("kisi_" + gid).Tikla(() => { menu = sec ? null : gid; jest = false; Yenile(); });
            if (k.ben && O.Takimda && ks.Count > 2) alt.Ekle(Dugum.Satir(Dugum.Sim("cikis", 15 * l, "#fff")).Ortala().Kare(24 * l).Kose(3).Zemin("rgba(9,11,14,.86)").Kenar(1, "#e6dc4f").Mutlak(-28 * l, 0).Tikla(() => { menu = null; A.Lobi.TakimdanAyril(); Y.Uyari("Takımdan ayrıldın"); }).Ad("ayril")); // dar kutuda ada yer kalsın
            if (k.kademe == Kademe.Fatih) alt.Ekle(Dugum.Satir(Dugum.Yaz($"SNCH S{A.Rutbe.SezonNo} Fatih", 11.5f * l, Tip.C7, "#fff").Lh(1.2f).Ara(.3f).Tek().YGolge("0 1px 1px rgba(40,0,0,.8)")).Diz(Hiza.Orta).Ic(0, 13 * l, 0, 13 * l).Boy(14 * l).Dis(3 * l, 0, 0, 14 * l).Kendi(Hiza.Bas).Zemin("linear-gradient(90deg,#4c0508,#8f1015 34%,#c3191f 80%,#a11318)").Cokgen((w, h) => new[] { 0, 0, w, 0, w - 10 * l, h, 0, h }).Ekle(Dugum.Sim("fatih_goz", 20 * l).Mutlak(-3 * l, float.NaN, float.NaN, -10 * l)));
            if (k.klan != null) alt.Ekle(Dugum.Satir(Oge.KlanLogo(k.klan.Logo, 16 * l), Dugum.Yaz(k.klan.Ad + " · " + Oge.RolAdi(k.klan.Rol), 12.5f * l, Tip.C7, "#f6c838").Lh(1.35f).Tek().YGolge("0 0 2px #000,0 1px 1px #000").Kucul(1)).Diz(Hiza.Orta).Bosluk(4 * l).Boy(17 * l).Dis(2 * l, 0, 0, 10 * l));
            bool cv = !k.koptu; var ust = Dugum.Satir(new Dugum().Kare(6).Kose(3).Zemin(cv ? "#3ad65a" : "#8b9197").Golge(cv ? "0 0 5px #3ad65a" : ""), Dugum.Yaz(cv ? "Çevrim içi" : "Çevrim dışı", 11.5f * u, Tip.B7, cv ? "#8df0a2" : "#b4bac0").Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(4).Boy(16 * u).Ic(0, 6).Kose(8 * u).Zemin("rgba(8,11,14,.62)").Mutlak(0, float.NaN, float.NaN, 0).Otele(-50, -100);
            if (!Yer(ks, i, out float bx, out float by, out float ax, out float ay)) { ust.Gizle(true); alt.Gizle(true); } ust.Mutlak(by, float.NaN, float.NaN, bx).Otele(-50, -100); alt.Mutlak(ay, float.NaN, float.NaN, ax).Otele(-50, 0);
            kap.Ekle(ust, alt); kutular.Add((gid, ust, alt));
        }
        /// <summary>Aynı hizadaki kutuların en dar aralığı.</summary>
        float Aralik(List<Kisi> ks)
        {
            float a = 999; for (int i = 0; i < ks.Count; i++) for (int j = 0; j < i; j++) if (Yer(ks, i, out _, out _, out float x, out float y) && Yer(ks, j, out _, out _, out float p, out float q) && Math.Abs(y - q) < 40) a = Math.Min(a, Math.Abs(x - p)); return Math.Max(90, a - 5);
        }
        /// <summary>Baş üstü ve isim kutusu yerleri; kutu alttaki menünün üstüne taşmaz.</summary>
        bool Yer(List<Kisi> ks, int i, out float bx, out float by, out float ax, out float ay)
        {
            var s = O.LobiSahne; ax = ay = 0; if (s != null) { if (!s.Yer(ks[i].gid, true, out bx, out by) || !s.Yer(ks[i].gid, false, out ax, out ay)) return false; }
            else { int n = ks.Count; float k = Math.Max(.74f, Math.Min(1.08f, Y.En / Y.Boy / 2)); bx = ax = n == 1 ? .475f * Y.En : .525f * Y.En + Dizilis[n - 1][i] * k * Y.Boy; by = (n == 1 ? .085f : .2f) * Y.Boy; ay = (n == 1 ? .65f : .7f) * Y.Boy; }
            ay = Math.Min(ay, Y.Boy - Y.GA - 63 - (ks.Count > 1 ? 34 : 60) * U); return true;
        }
        /// <summary>Sahnedeki kişiler kıpırdadı: kutular yeniden dizilmeden taşınır.</summary>
        void KutuYer()
        {
            if (!Acik || sahne == null) return; for (int i = 0; i < kutular.Count; i++) { var (g, ust, alt) = kutular[i]; bool v = sahne.Yer(g, true, out float bx, out float by) & sahne.Yer(g, false, out float ax, out float ay); if (v == ust.gizli) { Yenile(); return; } if (!v) continue; ust.YerKoy(bx, by); alt.YerKoy(ax, Math.Min(ay, Y.Boy - Y.GA - 63 - (kutular.Count > 1 ? 34 : 60) * U)); }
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
