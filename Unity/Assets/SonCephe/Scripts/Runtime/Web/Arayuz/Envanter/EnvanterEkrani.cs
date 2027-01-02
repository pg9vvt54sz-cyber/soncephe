using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Envanter (web/sayfalar.js envanter, desenizgara.js, garaj.js): giysi, silahlar ve desenleri, araçlar, teçhizat, sandık desenleri. Seçilen eşya kuşanmadan lobi sahnesindeki karakterde görünür;
    /// kilitler <see cref="Dolap"/>'tan gelir, sunucu ayrıca denetler.
    /// </summary>
    public sealed class EnvanterEkrani : VitrinEkrani
    {
        static readonly (string k, string ad, string ilk, string iki)[] Ana = { ("giysi", "Giysi", "ust", "Tamamlandı"), ("muhimmat", "Silahlar", "tufek", "Kuşanılan"), ("arac", "Araçlar", "arac", ""), ("techizat", "Teçhizat", "kask", "Kuşanılan"), ("kasa", "Sandık desenleri", "kasa", "") };
        static readonly (string k, string ad, string ana)[] Kat_ = {
            ("kostum", "Destansı kıyafetler", "giysi"), ("set", "Kıyafet setleri", "giysi"), ("ust", "Üst kıyafetler", "giysi"), ("pantolon", "Pantolonlar", "giysi"), ("ayakkabi", "Ayakkabılar", "giysi"), ("eldiven", "Eldivenler", "giysi"), ("kask", "Kasklar", "techizat"), ("maske", "Maskeler", "giysi"), ("gozluk", "Gözlükler", "giysi"), ("canta", "Çantalar", "techizat"), ("tac", "Taçlar", "giysi"), ("kanat", "Kanatlar", "giysi"), ("parasut", "Paraşütler", "techizat"), ("aksesuar", "Aksesuarlar", "techizat"),
            ("tufek", "Tüfekler", "muhimmat"), ("keskin", "Keskin nişancı tüfekleri", "muhimmat"), ("diger", "Diğer silahlar", "muhimmat"), ("tabanca", "Tabancalar", "muhimmat"), ("bicak", "Bıçaklar", "muhimmat"), ("bomba", "El bombası desenleri", "muhimmat"), ("sis", "Sis bombası desenleri", "muhimmat"), ("eldd", "Eldiven desenleri", "muhimmat"), ("kasa", "Sandık desenleri", "kasa"), ("arac", "Araçlar", "arac") };
        static readonly (string sinif, string arac, string binince)[] Garaj = { ("sedan", "Toros", "Sedana (Toros)"), ("jip", "Uaz", "UAZ’a"), ("taksi", "Taksi", "Taksiye"), ("motor", "Motosiklet", "Motosiklete"), ("zirh", "ZirhliArac", "Zırhlı araca") };
        static readonly Esya Standart = new Esya { Tur = 'd', Bolum = "", Id = "", Ad = "Standart", Harf = "", Renk = "#8d959b", Hak = "" }.Duz(), KiyafetEldiveni = new Esya { Tur = 'e', Bolum = "", Id = "", Ad = "Kıyafetin eldiveni", Harf = "", Renk = "#8d959b", Hak = "" }.Duz(), StandartKasa = new Esya { Tur = 'k', Bolum = "", Id = "", Ad = "Standart", Harf = "", Renk = "#5b97c9", Hak = "" }.Duz();

        string sekme = "giysi", kat = "ust", ara = "", des = "", desTur = "", sinif = "", arac = ""; bool bit, tar, sirt, araAc; Esya sec; string desSec, ozSec;
        public override Konu Konular => Konu.Hesap;
        Dolap D => O.Dolap; Profil P => A.Profil;
        static bool Uzun(string k) => k == "tufek" || k == "keskin" || k == "diger"; static string KatAdi(string k) { foreach (var x in Kat_) if (x.k == k) return x.ad; return ""; } static string AnaBul(string k) { foreach (var x in Kat_) if (x.k == k) return x.ana; return "giysi"; }
        static string DesenAdi(Esya e) => e == null || e.Tur != 's' ? "" : e.Bolum == "bomba" ? "" : e.Id;

        /// <summary>Açılışta gösterilecek eşya ("y.ust.std", "o.M416.6", "d.gece", "k.buz", "e.fatih", "b.pala", "a.Taksi"); boşsa son bölüm.</summary>
        public void Sec(string hak)
        {
            if (string.IsNullOrEmpty(hak)) return; var e = EsyaKatalogu.Hak(hak); if (e == null) return; ilk = e; switch (e.Tur)
            {
                case 'y': kat = e.Bolum; sec = e; break; case 'k': kat = "kasa"; ozSec = e.Id; break; case 'e': kat = "eldd"; ozSec = e.Id; break; case 'b': kat = "bicak"; des = "Bicak"; desTur = e.Id; break; case 'a': kat = "arac"; sinif = e.Bolum; arac = e.Id; break;
                case 'd': if (e.Bolum == "Bomba" || e.Bolum == "Sis") { kat = e.Bolum == "Sis" ? "sis" : "bomba"; desSec = e.Id; } else if (e.Bolum == "Bicak") { kat = "bicak"; des = "Bicak"; desSec = e.Id; } else { sec = EsyaKatalogu.Bul("s:" + (e.Bolum.Length > 0 ? e.Bolum : "M416")); if (sec == null) sec = EsyaKatalogu.Bul("s:M416"); kat = sec.Bolum; des = sec.Id; desSec = e.Id; } break;
            }
            sekme = AnaBul(kat);
        }
        Esya ilk;
        public override void Acildi() { if (ilk == null) SilahIlk(); IlkAc(); KatKaydir(); Bakis(); Onizle_(); }
        public override void Dondu() { Bakis(); Onizle_(); }
        public override void Kapandi() { if (V != null) V.Bakis(null, false); }
        /// <summary>Alt bölüm sütunu seçili düğme görünecek kadar kayar.</summary>
        void KatKaydir() { float y = 0; foreach (var x in KatListe()) { if (x.on) break; y += KatBoy(x.ad) + 2 * Ol; } kayma["kat"] = Math.Max(0, y - 200 * Ol); }
        float Ol => new LobiOlcu(Y).K;
        /// <summary>Silahlar ve araçlar tek tek açılır: bölüme girince kuşanılan silah ya da binilen araç seçilidir, ızgarada yalnız onun desenleri görünür.</summary>
        void IlkAc() { if (bit) return; if (kat == "arac") { if (sinif.Length == 0) { sinif = Garaj[0].sinif; foreach (var g in Garaj) if (D.Arac(g.sinif).Length > 0) { sinif = g.sinif; break; } } if (arac.Length == 0) arac = AracTakili(sinif); } else if (kat == "bicak") { des = "Bicak"; if (desTur.Length == 0) desTur = D.Bicak; } else if (sec != null && sec.Tur == 's' && des.Length == 0) des = DesenAdi(sec); }
        void Bakis() { if (V != null) V.Bakis("inv:" + kat, sirt); }
        void Birak() { if (V == null) return; V.Giy(null); V.Silah(null); V.Desen(null, null); V.Bicak(null); V.Arac(null); V.Kutu("", false); }
        void SilahIlk() { if (sec != null || !Uzun(kat) && kat != "tabanca") return; var L = EsyaKatalogu.Bolum("s:" + kat); foreach (var e in L) if (e.Id == P.Silah) { sec = e; return; } foreach (var e in L) if (e.Id == P.Silah2) { sec = e; return; } if (L.Count > 0) sec = L[0]; }
        void Bolum(string yeni) { kat = yeni; sekme = AnaBul(yeni); Temiz(); SilahIlk(); IlkAc(); Bakis(); Onizle_(); kayma["iz"] = 0; if (Ana_(yeni)) KatKaydir(); Yenile(); }
        static bool Ana_(string k) { foreach (var a in Ana) if (a.ilk == k) return true; return false; }
        void Temiz() { ara = sinif = des = desTur = arac = ""; sec = null; desSec = ozSec = null; bit = false; Birak(); }

        /// <summary>Seçilen eşyayı sahnede dener.</summary>
        void Onizle_()
        {
            if (V == null) return; if (kat == "arac") { V.Arac(arac.Length > 0 ? arac : AracTakili(sinif.Length > 0 ? sinif : "sedan")); V.Kutu(sinif.Length > 0 && arac.Length > 0 ? "a." + arac : "", false); return; } V.Arac(null);
            if (kat == "kasa") { var k = EsyaKatalogu.Bul("k:" + (ozSec ?? D.Kasa)); V.Kutu(k != null ? k.Id : "", true); return; } if (kat == "eldd") { var e = EsyaKatalogu.Bul("e:" + (ozSec ?? D.Eldiven)); V.Desen("eldiven", e != null ? e.Id : ""); V.Kutu(e != null ? e.Id : "", false); return; }
            if (kat == "bomba" || kat == "sis") { string ad = kat == "sis" ? "Sis" : "Bomba"; V.Desen(ad, desSec ?? D.Desen(ad)); V.Kutu(kat == "sis" ? "" : desSec ?? D.Desen(ad), false); return; }
            if (kat == "bicak") { V.Bicak(desTur.Length > 0 ? desTur : D.Bicak); V.Desen("Bicak", desSec ?? D.Desen("Bicak")); V.Kutu(desSec ?? D.Desen("Bicak"), false); return; } V.Bicak(null);
            if (des.Length > 0) { V.Silah(des); V.Desen(des, desSec ?? D.Desen(des)); V.Kutu(desSec ?? D.Desen(des), false); return; } V.Kutu("", false); if (sec == null) { V.Giy(null); return; } if (sec.Tur == 's') { if (Uzun(sec.Bolum) || sec.Bolum == "tabanca") V.Silah(sec.Id); return; }
            var eq = new Dictionary<string, object>(P.Kusam); Dolap.Uygula(eq, sec, false); V.Giy(eq);
        }
        string AracTakili(string s) { string t = D.Arac(s); if (t.Length > 0) return t; var L = EsyaKatalogu.Bolum("a:" + s); foreach (var e in L) if (D.Acik(e)) return e.Id; return L.Count > 0 ? L[0].Id : ""; }

        // ---------------------------------------------------------------- listeler
        bool Ara_(Esya e) => ara.Length == 0 || Oge.Kucult(e.Ad).Contains(Oge.Kucult(ara));
        /// <summary>"Alınma Tarihine Göre": sunucunun hak listesindeki sıra (yeni alınan önce); ötekiler olduğu yerde kalır.</summary>
        List<Esya> Sirala(List<Esya> L) { if (!tar) return L; var h = P.Al("hk") as List<object> ?? new List<object>(); var s = new (Esya e, int n, int i)[L.Count]; for (int i = 0; i < L.Count; i++) { int n = -1; for (int j = 0; j < h.Count; j++) if (h[j] as string == L[i].Hak) { n = j; break; } s[i] = (L[i], n, i); } Array.Sort(s, (a, b) => a.n != b.n ? b.n.CompareTo(a.n) : a.i.CompareTo(b.i)); L = new List<Esya>(); foreach (var x in s) L.Add(x.e); return L; }
        List<Esya> Suz(IEnumerable<Esya> k) { var L = new List<Esya>(); foreach (var e in k) if ((D.Acik(e) || e == ilk) && Ara_(e)) L.Add(e); return Sirala(L); }
        /// <summary>Giysi ve silah ızgarası.</summary>
        public List<Esya> Liste()
        {
            var L = new List<Esya>(); foreach (var e in EsyaKatalogu.Hepsi) { if (e.Tur != 'y' && e.Tur != 's' || !D.Giyer(e) || !D.Acik(e) && e != ilk) continue; if (bit ? sekme == "giysi" ? D.Tamam(e) : AnaBul(e.Bolum) == sekme && D.Takili(e) : ara.Length > 0 ? Ara_(e) && AnaBul(e.Bolum) == sekme : e.Bolum == kat) L.Add(e); }
            if (!bit) { bool sivil = P.Karakter == "Elif"; var a = new List<Esya>(); foreach (var e in L) if (e.Var('S') == sivil) a.Add(e); foreach (var e in L) if (e.Var('S') != sivil) a.Add(e); L = a; } return Sirala(L);
        }

        // ---------------------------------------------------------------- çizim
        const float Ig = 695;
        float M(float az, float k) => Math.Max(az, 900 * u * k);
        public override Dugum Ciz()
        {
            Olc(); float x = X1 - 980, son = Alt - 5, h = son - 92; var p = Koy(Pano(26, false), x, 92, 995, h); bool kisi = V != null || BosOnizlemeKisi;
            var K = new Dugum().Dolu().Ekle(Zemin_(x - 8, V != null ? null : kisi ? Dugum.Res("Arayuz/Esya/kar_" + KarBolum(), Sigdir.Icer).ResimYer(.5f, 1) : BosOnizleme(), kisi, kat != "arac")); var alt = AltPano();
            p.Ekle(Koy(Sekmeler(), 24, 8, 690, 68), Koy(Suzgec(), 24, 78, Ig + 6, 52), Koy(Dugum.Sutun(new Dugum().Esne().BoyAz(0).Ekle(Izgara_()), alt), 24, 139, Ig + 4, h - 139 - 27), Koy(Katlar(), 731, 37, 92, h - 37 - 31), Koy(new Dugum().Zemin("#d9b06a"), 833, 37, 2, h - 37 - 31).En(Math.Max(1, 2 * u)), Koy(Analar(), 834, 37, 148, h - 37 - 31));
            K.Ekle(UstSerit("Envanter", Ust_()), p); float yy = 372, ad = 81.7f; void E(string n, string sim, Action f, bool on = false) { K.Ekle(Yuvarlak(sim, yy, 36, f, n, on)); yy += ad; }
            E("kar", "tas_kisi", () => O.Sayfa("karakter")); E("don", "tas_don", () => { sirt = !sirt; Bakis(); }); if (V != null) { E("arti", "tas_arti", () => V.Yakin(1.18f)); E("eksi", "tas_eksi", () => V.Yakin(1 / 1.18f)); } else yy += 2 * ad; E("ara", "eny_ara", () => { araAc = !araAc; if (!araAc) ara = ""; Yenile(); }, araAc); return K;
        }
        string KarBolum() { var e = EsyaKatalogu.Bul("c:" + P.Karakter); return e != null ? e.Bolum : "asker"; }
        bool BosOnizlemeKisi => kat != "arac" && kat != "kasa" && kat != "eldd" && DesAd.Length == 0 && (sec == null || sec.Tur != 's');
        Dugum BosOnizleme() { float b = Y.Boy * .55f; if (kat == "arac") return EsyaResim.Hak("a." + (arac.Length > 0 ? arac : AracTakili(sinif.Length > 0 ? sinif : "sedan")), b * 1.7f, b); if (kat == "kasa") return EsyaResim.Desen("kasa", ozSec ?? D.Kasa).Kare(b); if (kat == "eldd") return EsyaResim.Desen("eldiven", ozSec ?? D.Eldiven).Kare(b); if (DesAd.Length > 0) return EsyaResim.Desen(DesAd == "Bicak" ? "b_" + BicakTur : DesAd, desSec ?? D.Desen(DesAd)).Kare(b); return sec == null ? new Dugum() : EsyaRes(sec).Kare(b); }
        static Dugum EsyaRes(Esya e) => e.Tur == 's' || e.Tur == 'y' ? Dugum.Res("Arayuz/Esya/" + e.Bolum + "_" + e.Id, Sigdir.Icer) : e.Tur == 'a' ? EsyaResim.Hak(e.Hak, 1, 1) : new Dugum();
        /// <summary>Deseni gösterilen eşya: silah adı, "Bicak", "Bomba", "Sis"; yoksa boş.</summary>
        string DesAd => bit ? "" : kat == "bomba" ? "Bomba" : kat == "sis" ? "Sis" : des; string BicakTur => desTur.Length > 0 ? desTur : D.Bicak;
        Dugum Ust_()
        {
            int say = 0; foreach (var e in EsyaKatalogu.Hepsi) if ((e.Tur == 'y' || e.Tur == 's') && D.Acik(e)) say++; Dugum H(string s, double n, string r) => Dugum.Satir(Dugum.Sim(s, 36 * u, r), T(Kit.Sayi(n), 34).Lh(1)).Diz(Hiza.Orta).Bosluk(13 * u).Kucul(0);
            return Dugum.Satir(H("enh_yil", Math.Max(1, P.Sayi("level")), "#ffa51f"), H("enh_les", P.Sayi("kills"), "#e8dcc6"), H("enh_say", say, "#ff9f1c"), Dikme(32, "rgba(217,176,106,.7)"), Dugum.Satir(Dugum.Sim("carpi", 50 * u, Krem)).Ortala().En(Math.Max(40, 70 * u)).Boy(new Olcu(0, 100)).Dis(0, 0, 0, -12 * u).Tikla(Kapat).Ad("kapat")).Diz(Hiza.Orta).Dagit(Dagit.Son).Bosluk(44 * u);
        }
        Dugum Sekmeler()
        {
            string iki = ""; foreach (var a in Ana) if (a.k == sekme) iki = a.iki; var d = Dugum.Satir().Diz(Hiza.Esnet);
            Dugum S(string yz, bool on, bool v) => new Dugum().Esne().EnAz(0).Ekle(Dugum.Satir(T(yz, 33, on ? Krem : "#a3a49c")).Ortala().Dolu(), on ? AltCizgi(26, 26, 1) : null).Tikla(() => { if (v == bit) return; Temiz(); bit = v; if (!v) { SilahIlk(); IlkAc(); } Bakis(); Onizle_(); kayma["iz"] = 0; Yenile(); }).Ad(v ? "iki" : "bir");
            return d.Ekle(S(bit || ara.Length > 0 && sekme == "giysi" ? KatAdi(kat) : kat == "arac" && sinif.Length > 0 ? GarajAdi(sinif) : DesAd.Length > 0 ? DesIsim() : KatAdi(kat), !bit, false), iki.Length > 0 ? S(iki, bit, true) : new Dugum().Esne()).KenarA(1, "rgba(217,176,106,.4)");
        }
        Dugum Suzgec()
        {
            string adet = bit ? null : kat == "arac" && sinif.Length > 0 ? AracSay(sinif) + " desen" : DesAd.Length > 0 ? DesSay(DesAd) + " desen" : null; var d = Dugum.Satir().Diz(Hiza.Orta).Bosluk(20 * u);
            if (adet != null) d.Ekle(Dugum.Satir(T(adet, 29)).Diz(Hiza.Orta).Ic(0, 18 * u).Boy(46 * u).Kose(6 * u).Zemin(Cam).Kenar(1, Ince).Ad("adet"));
            else d.Ekle(Dugum.Satir(Dugum.Satir(tar ? Dugum.Sim("onay", 24 * u, "#1a1206") : null).Ortala().Kare(32 * u).Kucul(0).Kose(3 * u).Kenar(Math.Max(1.2f, 2.2f * u), tar ? "#ffd277" : Krem).Zemin(tar ? SariZemin : "rgba(0,0,0,.35)"), T("Alınma Tarihine Göre", 27.5f, Krem, Tip.C6)).Diz(Hiza.Orta).Bosluk(17 * u).Boy(new Olcu(0, 100)).Ic(0, 2 * u).Tikla(() => { tar = !tar; Yenile(); }).Ad("tarih"));
            if (araAc || ara.Length > 0) d.Ekle(new Dugum().Esne(), AlanKutu(new GirisAlani { deger = ara, yer = "Eşya ara", degisti = s => { ara = s.Trim(); bit = false; Yenile(); }, enCok = 24 }, "ara", null, 46, false, false, null, 27).En(300 * u)); return d;
        }
        static string GarajAdi(string s) { foreach (var g in Garaj) if (g.sinif == s) return EsyaKatalogu.Bul("a:" + g.arac).Ad; return ""; }
        string DesIsim() { string ad = DesAd; if (ad == "Bicak") return EsyaKatalogu.Bul("b:" + BicakTur).Ad; if (ad == "Bomba") return "El bombası"; if (ad == "Sis") return "Sis bombası"; var e = EsyaKatalogu.Bul("s:" + ad); return e != null ? e.Ad : ad; }
        /// <summary>Sahip olunan desen ve araç görünümü sayısı; standart sayılmaz, yeni üyede 0.</summary>
        int AracSay(string s) { int n = 0; foreach (var e in EsyaKatalogu.Bolum("a:" + s)) if (e.Sn > 0 && D.Acik(e)) n++; return n; }
        int DesSay(string ad) { int n = 0; foreach (var e in EsyaKatalogu.Desenler(ad)) if (D.Acik(e)) n++; return n; }

        static string Karis(string a, string b, float p) { Renk x = Css.Renk(a), y = Css.Renk(b); int K(float u, float v) => (int)Math.Round(u * p + v * (1 - p)); return $"rgb({K(x.r, y.r)},{K(x.g, y.g)},{K(x.b, y.b)})"; }
        Dugum Kart(Esya e, Dugum resim, bool acik, bool secili, bool takili, char renk, bool ad, string et, Action a, float en, float boy, bool silah = false)
        {
            string z, kn; bool dsn = renk == 'c'; string c = e.Renk.Length > 0 ? e.Renk : "#3c78b5"; switch (renk)
            {
                case 'k': kn = "#c4503f"; z = "linear-gradient(165deg,#1d0907 12%,#5c140f 58%,#a8281a)"; break; case 'm': kn = "#8757c9"; z = "linear-gradient(165deg,#150d24 12%,#38196a 58%,#6a31b0)"; break; case 'v': kn = "#e05a48"; z = "linear-gradient(165deg,#2a0907 8%,#7a1710 60%,#c62d20)"; break;
                case 'c': kn = Karis(c, "#20262c", .75f); z = $"linear-gradient(165deg,#0f1317 12%,{Karis(c, "#12171c", .34f)} 60%,{Karis(c, "#12171c", .6f)})"; break; default: kn = "#4a78bd"; z = "linear-gradient(165deg,#081020 12%,#0f2c58 58%,#17488c)"; break;
            }
            if (silah) z = "radial-gradient(75% 60% at 50% 42%,rgba(225,232,245,.34),transparent 72%)," + z; float uc = 50 * u;
            var k = new Dugum().En(en).Boy(boy).Kirp().Zemin(z).Kenar(Math.Max(1, 1.6f * u), kn).Tikla(a).Ad("e:" + (e.Hak.Length > 0 ? e.Hak : e.Id)); resim.saydam *= acik ? 1 : .55f;
            k.Ekle(resim, takili ? new Dugum().Mutlak(-1, float.NaN, float.NaN, -1).Kare(uc).Zemin("#ffb71f").Cokgen((w, h) => new[] { 0, 0, w, 0, 0, h }) : null, takili ? Dugum.Sim("onay", uc * .5f, "#171307").Mutlak(1, float.NaN, float.NaN, 2) : null, ad ? Dugum.Yaz(e.Ad, M(10.5f, .0275f), Tip.C6, "#fff").Lh(dsn ? 1.05f : 1.2f).Mutlak(float.NaN, 42 * u, 5 * u, 9 * u).Satirlar(dsn && en < 200 * u ? 2 : 1).YGolge("0 1px 2px #000") : null,
                et != null || acik ? Dugum.Satir(et == null || acik ? null : Dugum.Sim("kilit", 20 * u, "#ffc36b"), Dugum.Yaz(et ?? "1/1", 27 * u, Tip.C7, acik ? "#fff" : "#ffc36b").Lh(1.1f).Tek().YGolge("0 1px 2px #000")).Diz(Hiza.Orta).Bosluk(5 * u).Mutlak(ad && !acik ? 6 * u : float.NaN, 8 * u, ad && !acik ? float.NaN : 4 * u) : null,
                secili || takili ? new Dugum().Dolu().Dis(-1).Kenar(Math.Max(2, 4 * u), takili ? "#ff9a2a" : "#fff2d8") : null); return k;
        }
        Dugum Egik(Dugum r, float en, float boy, float kat_ = 1.32f) { float w = en * kat_; return r.En(w).Boy(w).Mutlak(boy * .44f - w / 2, float.NaN, float.NaN, (en - w) / 2).Don(-36); }
        /// <summary>Silah kartı PUBG Mobile'daki gibi geniştir: silah yatay ve boydan boya durur, sol altta adı, sağ altta desen sayısı, taşınan silahın köşesinde yuvasının numarası.</summary>
        Dugum SilahKarti(Esya e, Dugum resim, bool acik, bool secili, int yuva, char renk, string et, Action a, float en, float boy)
        {
            float w = en * .96f, h = w / 2; if (h > boy * 1.02f) { h = boy * 1.02f; w = h * 2; } var k = Kart(e, resim.En(w).Boy(h).Mutlak((boy - h) * .36f, float.NaN, float.NaN, (en - w) / 2), acik, secili && yuva == 0, false, renk, true, et, a, en, boy, true);
            if (yuva > 0) k.Ekle(new Dugum().Dolu().Dis(-1).Kenar(Math.Max(2, 4 * u), "#ff9a2a"), Dugum.Satir(yuva == 3 ? Dugum.Sim("onay", 24 * u, "#171307") : Dugum.Yaz(yuva.ToString(), 29 * u, Tip.C7, "#171307").Lh(1).Tek()).Ortala().En(44 * u).Boy(40 * u).Zemin("#ffb71f").Mutlak(0, float.NaN, float.NaN, 0)); return k;
        }
        int YuvaNo(Esya e) => e.Bolum == "tabanca" ? D.Takili(e) ? 3 : 0 : P.Silah == e.Id ? 1 : P.Silah2 == e.Id ? 2 : 0;
        static readonly (string ad, Func<Silah.SilahBilgi, float> al, float cok)[] Guc = { ("Hasar", s => s.hasar, 80), ("Atış hızı", s => s.aralik > 0 ? 1 / Math.Max(s.aralik, s.kurma) : 0, 13), ("Menzil", s => s.menzil, 700), ("Şarjör", s => s.sarjor, 60) };
        /// <summary>Seçili silahın güç çubukları; sayılar maçtaki silah verisidir.</summary>
        Dugum GucTablosu(string id)
        {
            var s = Silah.SilahVeri.Bul(id); if (s == null) return null; var g = new Dugum().Izgara(4).Bosluk(14 * u, 3).Dis(4 * u, 0, 2 * u, 0);
            foreach (var (ad, al, cok) in Guc) { float v = al(s); g.Ekle(Dugum.Satir(Dugum.Yaz(ad, M(10, .026f), Tip.C6, "#d5cfc0").Lh(1).Tek().En(84 * u).Kucul(0), new Dugum().Boy(4).Esne().EnAz(0).Zemin("rgba(255,255,255,.14)").Ekle(new Dugum().Mutlak(0, float.NaN, 0, 0).EnY(Math.Max(4, Math.Min(100, v / cok * 100))).Zemin("linear-gradient(90deg,#ff9a1f,#ffd27a)"))).Diz(Hiza.Orta).Bosluk(5)); } return g;
        }
        Dugum Izgara_()
        {
            float b = 9 * u, en = (Ig * u - 3 * b) / 4 - .01f, boy = 172.5f * u, gen = (Ig * u - b) / 2 - .01f, gboy = gen * .52f; Dugum Sar(int n, int kolon, float oboy, Func<int, Dugum> f) => n == 0 ? T(DesAd.Length > 0 ? "Sahip olduğun desen yok." : "Burada sahip olduğun eşya yok.", 28, Krem, Tip.C6).YOrta().Mutlak(60 * u, 8, float.NaN, 8) : Dugum.Liste(n, kolon, oboy, b, f).Mutlak(0, float.NaN, 0, 0).En(Ig * u).Kaydir("iz");
            if (kat == "arac" && !bit)
            {
                float ae = gen, ab = gen * .62f; Dugum Ar(string id) => EsyaResim.Hak("a." + id, 1, 1).En(ae * .9f).Boy(ab * .86f).Mutlak(ab * .03f, float.NaN, float.NaN, ae * .05f);
                if (sinif.Length == 0) return Sar(Garaj.Length, 2, ab, i => { var g = Garaj[i]; return Kart(EsyaKatalogu.Bul("a:" + g.arac), Ar(AracTakili(g.sinif)), true, false, false, 'b', true, AracSay(g.sinif) + " desen", () => { sinif = g.sinif; arac = AracTakili(g.sinif); kayma["iz"] = 0; Onizle_(); Yenile(); }, ae, ab); });
                var L = new List<Esya>(); foreach (var e in EsyaKatalogu.Bolum("a:" + sinif)) if (D.Acik(e) || e.Hak == Etkinlik.Odul && arac == e.Id) L.Add(e); L = Sirala(L); return Sar(L.Count, 2, ab, i => { var e = L[i]; bool ac = D.Acik(e); return Kart(e, Ar(e.Id), ac, arac == e.Id, D.Arac(sinif) == e.Id, 'b', true, ac ? e.Sn == 0 ? "Standart" : null : e.Rp > 0 ? "RP " + e.Rp : e.Hak == Etkinlik.Odul ? "Etkinlik" : Etiket(e), () => { arac = e.Id; Onizle_(); Yenile(); }, ae, ab); });
            }
            if (!bit && kat == "kasa") { var L = Basla(StandartKasa, EsyaKatalogu.Bolum("k:")); string t = D.Kasa, s = ozSec ?? t; return Sar(L.Count, 4, boy, i => { var e = L[i]; return Kart(e, EsyaResim.Desen("kasa", e.Id).En(en * .9f).Boy(boy * .8f).Mutlak(boy * .04f, float.NaN, float.NaN, en * .05f), D.Acik(e), s == e.Id, t == e.Id, 'b', true, D.Acik(e) ? null : Etiket(e), () => { ozSec = e.Id; Onizle_(); Yenile(); }, en, boy); }); }
            if (!bit && kat == "eldd") { var L = Basla(KiyafetEldiveni, EsyaKatalogu.Bolum("e:")); string t = D.Eldiven, s = ozSec ?? t; return Sar(L.Count, 4, boy, i => { var e = L[i]; return Kart(e, EsyaResim.Desen("eldiven", e.Id).En(en * .9f).Boy(boy * .8f).Mutlak(boy * .04f, float.NaN, float.NaN, en * .05f), D.Acik(e), s == e.Id, t == e.Id, 'c', true, D.Acik(e) ? null : e.Rp > 0 ? "RP" : Etiket(e), () => { ozSec = e.Id; Onizle_(); Yenile(); }, en, boy, true); }); }
            if (DesAd.Length > 0) { string ad = DesAd, t = D.Desen(ad), s = desSec ?? t, res = ad == "Bicak" ? "b_" + BicakTur : ad; bool bmb = ad == "Bomba" || ad == "Sis"; var L = Basla(Standart, EsyaKatalogu.Desenler(ad)); if (!bmb && ad != "Bicak") return Sar(L.Count, 2, gboy, i => { var e = L[i]; return SilahKarti(e, EsyaResim.Desen(res, e.Id), D.Acik(e), s == e.Id, t == e.Id ? 3 : 0, e.Var('V') ? 'v' : 'c', D.Acik(e) ? "" : e.Rp > 0 ? "RP" : Etiket(e), () => { desSec = e.Id; Onizle_(); Yenile(); }, gen, gboy); }); return Sar(L.Count, 4, boy, i => { var e = L[i]; return Kart(e, bmb ? EsyaResim.Desen(res, e.Id).Kare(en * 1.32f).Mutlak(boy * .42f - en * .66f, float.NaN, float.NaN, -en * .16f) : Egik(EsyaResim.Desen(res, e.Id), en, boy), D.Acik(e), s == e.Id, t == e.Id, e.Var('V') ? 'v' : 'c', true, D.Acik(e) ? null : e.Rp > 0 ? "RP" : Etiket(e), () => { desSec = e.Id; Onizle_(); Yenile(); }, en, boy, true); }); }
            if (!bit && kat == "bicak") { var L = Suz(EsyaKatalogu.Bolum("b:")); string t = D.Bicak, dd = D.Desen("Bicak"); return Sar(L.Count, 4, boy, i => { var e = L[i]; return Kart(e, Egik(EsyaResim.Desen("b_" + e.Id, dd), en, boy), D.Acik(e), t == e.Id, t == e.Id, 'c', true, D.Acik(e) ? null : Etiket(e), () => { des = "Bicak"; desTur = e.Id; desSec = null; kayma["iz"] = 0; Onizle_(); Yenile(); }, en, boy, true); }); }
            var G = Liste(); bool hepSilah = G.Count > 0; foreach (var e in G) if (e.Tur != 's' || !Uzun(e.Bolum) && e.Bolum != "tabanca") { hepSilah = false; break; }
            if (hepSilah) return Sar(G.Count, 2, gboy, i => { var e = G[i]; char r = e.Var('D') || e.Rp > 0 || e.Id == "AWM" || e.Id == "AUG" || e.Id == "Groza" ? 'k' : e.Bolum == "keskin" ? 'm' : 'b'; string ds = DesenAdi(e); return SilahKarti(e, ds.Length > 0 && D.Desen(ds).Length > 0 ? EsyaResim.Desen(ds, D.Desen(ds)) : EsyaRes(e), D.Acik(e), sec == e, YuvaNo(e), r, D.Acik(e) ? ds.Length > 0 ? DesSay(ds) > 0 ? DesSay(ds) + " desen" : "" : "" : e.Rp > 0 ? "RP" : Etiket(e), () => Dokun(e), gen, gboy); });
            return Sar(G.Count, 4, boy, i => { var e = G[i]; bool sl = e.Tur == 's'; char r = e.Bolum == "set" || e.Var('D') || e.Rp > 0 ? 'k' : sl ? e.Id == "AWM" || e.Id == "AUG" || e.Id == "Groza" ? 'k' : e.Bolum == "keskin" ? 'm' : 'b' : e.Sn >= 2 ? 'k' : e.Sn == 1 ? 'm' : 'b'; return Kart(e, sl ? Egik(EsyaRes(e), en, boy) : EsyaRes(e).En(en * .84f).Boy(boy * .8f).Mutlak(boy * .06f, float.NaN, float.NaN, en * .08f), D.Acik(e), sec == e, D.Takili(e), r, sl, D.Acik(e) ? null : e.Rp > 0 ? "RP" : Etiket(e), () => Dokun(e), en, boy, sl); });
        }
        List<Esya> Basla(Esya s, List<Esya> k) { var L = new List<Esya> { s }; L.AddRange(k); return Suz(L); }
        void Dokun(Esya e) { sec = e; desSec = null; string ad = DesenAdi(e); if (bit && sekme != "giysi") { bit = false; kat = e.Bolum; Bakis(); } if (e.Bolum == "bicak") { kat = "bicak"; des = desTur = ""; } else if (e.Bolum == "bomba") kat = "bomba"; else if (ad.Length > 0) { des = ad; kayma["iz"] = 0; } Onizle_(); Yenile(); }

        static string Etiket(Esya e) => e.Magazada ? "Mağaza" : "Kilitli";

        // ---------------------------------------------------------------- alt pano
        Dugum AltPano()
        {
            string ad, ac, gucu = null; var dg = Dugum.Satir().Bosluk(10 * u).Kucul(0); void B(string yz, Action f, bool altin, bool acik = true, float en = 0) { var d = Dugum.Satir(T(yz, 29, altin ? "#151006" : Krem).Lh(1)).Ortala().Boy(Math.Max(30, 64 * u)).Ic(0, 10 * u).Kucul(0).Kose(6 * u).Zemin(altin ? SariZemin : Cam).Kenar(Math.Max(1, 2 * u), altin ? "#ffd277" : Ince).Tikla(f).Ad("b:" + yz); if (en > 0) d.En(62 * u); else d.EnAz(158 * u).Ic(0, 20 * u); if (!acik) d.Etkin(false); dg.Ekle(d); }
            void Kilit(Esya e) { bool rp = e.Rp > 0, et = e.Hak == Etkinlik.Odul; if (!rp && !et && !e.Magazada) { B("KİLİTLİ", null, false, false); return; } B(rp ? "RP’YE GİT" : et ? "ETKİNLİĞE GİT" : "MAĞAZAYA GİT", () => { if (rp) O.RpAc(e.Hak); else O.SansAc(e.Hak); }, true); }
            if (bit && sec == null) return null;
            if (!bit && kat == "arac")
            {
                if (sinif.Length == 0) { ad = "Araçlar"; ac = "Bir araca dokun: bütün desenleri açılır"; } else { var e = EsyaKatalogu.Bul("a:" + arac); bool k = D.Acik(e), t = D.Arac(sinif) == arac; string nr = ""; foreach (var g in Garaj) if (g.sinif == sinif) nr = g.binince; ad = e.Ad; ac = !k ? e.Rp > 0 ? e.Sart : e.Hak == Etkinlik.Odul ? "Kızıl GT etkinliğinde kazanılır" : e.Sart : $"{e.Koltuk} kişilik · {nr} binince {(t ? "araç buna dönüşür" : "kullanılabilir")} · ezince bu efekt ve kutu çıkar"; if (!k) Kilit(e); else B(t ? "KALDIR" : "KULLAN", () => { D.AracYaz(sinif, t ? "" : arac); if (!t) O.LobiAracSec(arac); Yenile(); }, !t); }
            }
            else if (!bit && (kat == "kasa" || kat == "eldd"))
            {
                bool ks = kat == "kasa"; string t = ks ? D.Kasa : D.Eldiven, s = ozSec ?? t; var e = s.Length == 0 ? ks ? StandartKasa : KiyafetEldiveni : EsyaKatalogu.Bul((ks ? "k:" : "e:") + s); bool k = D.Acik(e); ad = e.Ad; ac = !k ? e.Sart : ks ? "Silahında desen yoksa ölüm kutusu bununla çıkar" : "Birinci ve üçüncü şahısta elinde görünür · herkes görür"; if (!k) Kilit(e); else B(s == t ? ks ? "KULLANILIYOR" : "TAKILI" : "KULLAN", () => { if (ks) D.KasaYaz(s); else D.EldivenYaz(s); Yenile(); }, s != t, s != t);
            }
            else if (DesAd.Length > 0)
            {
                string d = DesAd, t = D.Desen(d), s = desSec ?? t, isim = DesIsim(); var e = s.Length == 0 ? Standart : Dolap.DesenBul(d, s); bool k = D.Acik(e), bc = d == "Bicak", uz = sec != null && sec.Id == d && Uzun(sec.Bolum); var bm = bc ? EsyaKatalogu.Bul("b:" + BicakTur) : null; bool bk = bc && !D.Acik(bm); ad = e.Ad;
                ac = !k ? e.Sart : bk ? isim + ": " + bm.Sart : uz ? isim + " · 1 ve 2: hangi silah olarak taşınacağı" : d == "Sis" ? "Yalnız görünüş · herkes görür" : isim + (s.Length > 0 && !e.Var('S') ? " · efekti ve kutusu herkeste görünür" : " · düz görünüş, efekti yok");
                if (!k) Kilit(e); else B(s == t ? "TAKILI" : "KULLAN", () => { D.DesenYaz(d, s); desSec = null; Onizle_(); Yenile(); }, s != t, s != t); if (!bc) gucu = d == "Bomba" || d == "Sis" ? null : d; if (uz) { B("1", () => { D.SilahSec(sec, false); Yenile(); }, P.Silah == d, true, 40); B("2", () => { D.SilahSec(sec, true); Yenile(); }, P.Silah2 == d, true, 40); } if (bc && D.Bicak != BicakTur) { if (!bk) B("KUŞAN", () => { D.BicakYaz(BicakTur); Yenile(); }, true); else if (k) Kilit(bm); }
            }
            else if (!bit && kat == "bicak") { var e = EsyaKatalogu.Bul("b:" + D.Bicak); ad = e.Ad; ac = e.Bolum; B("KUŞANILI", null, false, false); }
            else
            {
                if (sec == null) return null; var e = sec; bool k = D.Acik(e), t = D.Takili(e); ad = e.Ad; if (e.Tur == 's') gucu = e.Id; ac = e.Tur == 's' ? e.Harf : !k ? e.Sart : e.Var('D') ? "Destansı · bütün karakterler giyer, herkes görür" : "Sahip olunan eşya"; bool cik = t && (e.Var('A') || e.Bolum == "kask" || e.Bolum == "maske" || e.Bolum == "gozluk" || e.Bolum == "canta" || e.Bolum == "aksesuar" || e.Bolum == "kostum");
                if (!k) Kilit(e); else if (e.Tur == 's' && Uzun(e.Bolum)) { B("1. SİLAH", () => { D.SilahSec(e, false); Yenile(); }, P.Silah != e.Id, P.Silah != e.Id); B("2. SİLAH", () => { D.SilahSec(e, true); Yenile(); }, P.Silah2 != e.Id, P.Silah2 != e.Id); } else if (e.Tur == 's') B("KUŞANILI", null, false, false); else if (cik) B("ÇIKAR", () => { D.Giy(e, true); sec = null; Onizle_(); sec = e; Yenile(); }, false); else B(t ? "KUŞANILI" : "KUŞAN", () => { D.Giy(e, false); Onizle_(); Yenile(); }, true, !t);
            }
            return Dugum.Sutun(Dugum.Satir(Dugum.Sutun(T(ad, 31), Dugum.Yaz(ac, M(10.5f, .0265f), Tip.C6, "#cfc9ba").Lh(1.15f).Satirlar(2)).Bosluk(2 * u).Esne().EnAz(0), dg.cocuk.Count > 0 ? dg : null).Diz(Hiza.Orta).Bosluk(16 * u), gucu != null ? GucTablosu(gucu) : null).Bosluk(4 * u).Ic(9 * u, 12 * u).Dis(8 * u, 0, 0, 0).Kose(8 * u).Zemin("rgba(9,20,24,.95)").Kenar(1, "rgba(217,176,106,.7)").Kucul(0).Ad("altPano");
        }
        // ---------------------------------------------------------------- bölümler
        /// <summary>Sütundaki bölümler: giyside eşya türü; silahlarda her silah ve bıçak, araçlarda her araç ayrı bir düğmedir.</summary>
        List<(string ad, string kimlik, bool on, Func<float, float, Dugum> resim, Action a)> KatListe()
        {
            var L = new List<(string, string, bool, Func<float, float, Dugum>, Action)>();
            if (sekme == "arac") { foreach (var g in Garaj) { string sn = g.sinif; L.Add((GarajAdi(sn), "v:" + sn, !bit && sinif == sn, (en, b) => EsyaResim.Hak("a." + AracTakili(sn), en, b), () => { sinif = sn; arac = AracTakili(sn); kayma["iz"] = 0; Onizle_(); Yenile(); })); } return L; }
            if (sekme == "muhimmat")
            {
                foreach (var k in new[] { "tufek", "keskin", "diger", "tabanca" }) foreach (var e0 in EsyaKatalogu.Bolum("s:" + k)) { var e = e0; if (e.Tur != 's' || !D.Acik(e)) continue; L.Add((e.Ad, "w:" + e.Id, !bit && des == e.Id, (en, b) => { var r = MacResim.SilahKirpik(e.Id).Kare(en * 1.05f).Kucul(0).Don(-30); r.parlak = true; return r; }, () => { bit = false; kat = e.Bolum; desTur = ""; Bakis(); Dokun(e); })); }
                foreach (var e0 in EsyaKatalogu.Bolum("b:")) { var e = e0; if (!D.Acik(e)) continue; L.Add((e.Ad, "w:" + e.Id, !bit && des == "Bicak" && BicakTur == e.Id, (en, b) => EsyaResim.Desen("b_" + e.Id, D.Desen("Bicak")).Kare(en * 1.1f).Kucul(0).Don(-36), () => { Bolum("bicak"); desTur = e.Id; desSec = null; Onizle_(); Yenile(); })); }
            }
            foreach (var k in Kat_) { string kk = k.k; if (k.ana != sekme || sekme == "muhimmat" && (Uzun(kk) || kk == "tabanca" || kk == "bicak")) continue; L.Add((sekme == "muhimmat" ? kk == "bomba" ? "El bombası" : kk == "sis" ? "Sis" : "Eldiven" : "", "k:" + kk, kat == kk && !bit, (en, b) => KatResim(kk, en, b), () => Bolum(kk))); } return L;
        }
        float KatBoy(string ad) => Math.Max(34, 84 * Ol) + (ad.Length > 0 ? YaziB * 1.25f : 0); float YaziB => Math.Max(8.5f, 21 * Ol);
        Dugum Katlar()
        {
            float b = Math.Max(34, 84 * u); var s = Dugum.Sutun().Bosluk(2 * u).Ic(2 * u, 3 * u).Kaydir("kat").Dolu(); int n = 0;
            foreach (var x in KatListe())
            {
                bool on = x.on; var r = Dugum.Satir(x.resim(84 * u, b)).Ortala().Boy(b).Kucul(0).Kirp(); s.Ekle(Dugum.Sutun(r, x.ad.Length > 0 ? Dugum.Yaz(x.ad, YaziB, Tip.C7, on ? "#ffd277" : Krem).Lh(1.1f).Tek().YOrta().Dis(0, 1, 0, 1) : null).Boy(KatBoy(x.ad)).Kucul(0).Kirp().Kose(4 * u).KenarU(!on && n++ > 0 ? 1 : 0, "rgba(217,176,106,.28)").Zemin(on ? "radial-gradient(70% 70% at 50% 60%,rgba(190,110,20,.55),rgba(40,26,10,.6))" : null).Tikla(x.a).Ad(x.kimlik).Ekle(on ? new Dugum().Dolu().Dis(-1).Kose(4 * u).Kenar(Math.Max(1.6f, 3.4f * u), "#ffa53a").Golge("0 0 7px rgba(255,140,30,.7)") : null));
            }
            return new Dugum().Kose(8 * u).Zemin("rgba(4,12,16,.55)").Kenar(1, "rgba(217,176,106,.65)").Ekle(s);
        }
        /// <summary>Alt bölümün küçük resmi: o bölümde kuşandığın (yoksa ilk sahip olduğun) eşya.</summary>
        Dugum KatResim(string k, float en, float b)
        {
            float m = en * .86f; switch (k) { case "kasa": return EsyaResim.Desen("kasa", D.Kasa).Kare(m); case "eldd": return EsyaResim.Desen("eldiven", D.Eldiven).Kare(m); case "bicak": return EsyaResim.Desen("b_" + D.Bicak, D.Desen("Bicak")).Kare(en * 1.15f).Kucul(0).Don(-36); case "bomba": return EsyaResim.Desen("Bomba", D.Desen("Bomba")).Kare(m * 1.2f).Kucul(0); case "sis": return EsyaResim.Desen("Sis", D.Desen("Sis")).Kare(m * 1.2f).Kucul(0); case "arac": return EsyaResim.Hak("a." + AracTakili("sedan"), m, m); }
            Esya x = null; foreach (var e in EsyaKatalogu.Bolum(EsyaKatalogu.Bolum("y:" + k).Count > 0 ? "y:" + k : "s:" + k)) { if (!D.Acik(e) || !D.Giyer(e)) continue; if (x == null) x = e; if (e.Tur == 's' ? P.Silah == e.Id : D.Takili(e)) { x = e; break; } } if (x == null) return Dugum.Sim("en_" + k, en * .6f, "#aeb9bf"); if (x.Tur == 's') { var r = MacResim.SilahKirpik(x.Id).Kare(en * 1.12f).Kucul(0).Don(-30); r.parlak = true; return r; } return EsyaRes(x).Kare(m);
        }
        Dugum Analar()
        {
            float b = 118 * u; var s = Dugum.Sutun().Kaydir("ana"); foreach (var a in Ana) { string ilkK = a.ilk, k = a.k; bool on = sekme == k; s.Ekle(Dugum.Satir(Dugum.Sim("ena_" + k, 66 * u, on ? "#ffab22" : "#ece0c8")).Ortala().Boy(b).Kucul(0).Zemin(on ? "linear-gradient(90deg,rgba(214,112,14,.62),rgba(120,62,10,.18))" : null).KenarS(on ? Math.Max(2, 4 * u) : 0, "#ffa53a").Tikla(() => Bolum(ilkK)).Ad("a:" + k).Ekle(new Dugum().Boy(1).Mutlak(float.NaN, 2 * u, 0, 10 * u).Zemin("rgba(217,176,106,.6)"))); } return s;
        }
    }
}
