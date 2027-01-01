using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Envanter (web/sayfalar.js envanter, desenizgara.js, garaj.js): giysi, silahlar ve desenleri, araçlar, teçhizat, sandık desenleri. Seçilen eşya kuşanmadan lobi sahnesindeki karakterde görünür;
    /// kilitler <see cref="Dolap"/>'tan gelir, sunucu ayrıca denetler.
    /// </summary>
    public sealed class EnvanterEkrani : Sayfa
    {
        static readonly (string k, string ad, string ilk, string iki)[] Ana = { ("giysi", "Giysi", "ust", "Tamamlandı"), ("muhimmat", "Silahlar", "tufek", "Kuşanılan"), ("arac", "Araçlar", "arac", ""), ("techizat", "Teçhizat", "kask", "Kuşanılan"), ("kasa", "Sandık desenleri", "kasa", "") };
        static readonly (string k, string ad, string ana)[] Kat_ = {
            ("kostum", "Destansı kıyafetler", "giysi"), ("set", "Kıyafet setleri", "giysi"), ("ust", "Üst kıyafetler", "giysi"), ("pantolon", "Pantolonlar", "giysi"), ("ayakkabi", "Ayakkabılar", "giysi"), ("eldiven", "Eldivenler", "giysi"), ("kask", "Kasklar", "techizat"), ("maske", "Maskeler", "giysi"), ("gozluk", "Gözlükler", "giysi"), ("canta", "Çantalar", "techizat"), ("tac", "Taçlar", "giysi"), ("kanat", "Kanatlar", "giysi"), ("parasut", "Paraşütler", "techizat"), ("aksesuar", "Aksesuarlar", "techizat"),
            ("tufek", "Tüfekler", "muhimmat"), ("keskin", "Keskin nişancı tüfekleri", "muhimmat"), ("diger", "Diğer silahlar", "muhimmat"), ("tabanca", "Tabancalar", "muhimmat"), ("bicak", "Bıçaklar", "muhimmat"), ("bomba", "El bombası desenleri", "muhimmat"), ("sis", "Sis bombası desenleri", "muhimmat"), ("eldd", "Eldiven desenleri", "muhimmat"), ("kasa", "Sandık desenleri", "kasa"), ("arac", "Araçlar", "arac") };
        static readonly (string sinif, string arac, string binince)[] Garaj = { ("sedan", "Toros", "Sedana (Toros)"), ("jip", "Uaz", "UAZ’a"), ("taksi", "Taksi", "Taksiye"), ("motor", "Motosiklet", "Motosiklete"), ("zirh", "ZirhliArac", "Zırhlı araca") };
        static readonly Esya Standart = new Esya { Tur = 'd', Bolum = "", Id = "", Ad = "Standart", Harf = "", Renk = "#8d959b", Hak = "" }.Duz(), KiyafetEldiveni = new Esya { Tur = 'e', Bolum = "", Id = "", Ad = "Kıyafetin eldiveni", Harf = "", Renk = "#8d959b", Hak = "" }.Duz(), StandartKasa = new Esya { Tur = 'k', Bolum = "", Id = "", Ad = "Standart", Harf = "", Renk = "#5b97c9", Hak = "" }.Duz();

        string sekme = "giysi", kat = "ust", ara = "", des = "", desTur = "", sinif = "", arac = ""; bool bit, tar, sirt, araAc; Esya sec; string desSec, ozSec;
        public override Konu Konular => Konu.Hesap;
        Dolap D => O.Dolap; IVitrinSahne V => O.Vitrin; Profil P => A.Profil;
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
        public override void Acildi() { if (ilk == null) SilahIlk(); KatKaydir(); Bakis(); Onizle_(); }
        public override void Dondu() { Bakis(); Onizle_(); }
        public override void Kapandi() { if (V != null) V.Bakis(null, false); }
        /// <summary>Alt bölüm sütunu seçili düğme görünecek kadar kayar.</summary>
        void KatKaydir() { int n = 0; foreach (var k in Kat_) { if (k.k == kat) break; if (k.ana == sekme) n++; } kayma["kat"] = Math.Max(0, n * Math.Max(36, Math.Max(292, Math.Min(560, Y.En * .385f)) * .115f * 1.16f) - 60); }
        void Bakis() { if (V != null) V.Bakis("inv:" + kat, sirt); }
        void Birak() { if (V == null) return; V.Giy(null); V.Silah(null); V.Desen(null, null); V.Bicak(null); V.Arac(null); V.Kutu("", false); }
        void SilahIlk() { if (sec != null || !Uzun(kat) && kat != "tabanca") return; var L = EsyaKatalogu.Bolum("s:" + kat); foreach (var e in L) if (e.Id == P.Silah) { sec = e; return; } foreach (var e in L) if (e.Id == P.Silah2) { sec = e; return; } if (L.Count > 0) sec = L[0]; }
        void Bolum(string yeni) { kat = yeni; sekme = AnaBul(yeni); Temiz(); SilahIlk(); Bakis(); Onizle_(); kayma["iz"] = 0; if (Ana_(yeni)) KatKaydir(); Yenile(); }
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
        float iw, solEn;
        float M(float az, float k) => Math.Max(az, iw * k);
        public override Dugum Ciz()
        {
            float En = Y.En; iw = Math.Max(292, Math.Min(560, En * .385f)); float ana = iw * .2f, alt = iw * .115f, ibs = Math.Max(33, Math.Min(54, Y.Boy * .09f)); solEn = iw - ana - alt;
            var kok = new Dugum().Dolu(); if (V == null) kok.Zemin(Zemin).Ekle(Dugum.Satir(BosOnizleme()).Ortala().Mutlak(ibs, iw + Y.GR, 0, 0));
            kok.Ekle(new Dugum().Mutlak(0, iw + Y.GR, 0, 0).Cek(c => { if (V != null) V.Cevir(c.dx); }), new Dugum().Mutlak(0, 0, float.NaN, 0).Boy(ibs).Zemin("linear-gradient(90deg,transparent 45%,rgba(9,14,18,.62) 70%)"));
            var sutun = Dugum.Sutun(Sekmeler(), Suzgec(), new Dugum().Esne().BoyAz(0).Ekle(Izgara_()), Alt()).En(solEn).Zemin("rgba(9,14,18,.62)").KenarU(1, "rgba(140,214,226,.4)");
            kok.Ekle(Dugum.Satir(sutun, Katlar(alt), Analar(ana)).Diz(Hiza.Esnet).Mutlak(ibs, Y.GR, 0).En(iw), Ust(ibs), Dugmeler()); return kok;
        }
        Dugum BosOnizleme() { float b = Y.Boy * .55f; if (kat == "arac") return EsyaResim.Hak("a." + (arac.Length > 0 ? arac : AracTakili(sinif.Length > 0 ? sinif : "sedan")), b * 1.7f, b); if (kat == "kasa") return EsyaResim.Desen("kasa", ozSec ?? D.Kasa).Kare(b); if (kat == "eldd") return EsyaResim.Desen("eldiven", ozSec ?? D.Eldiven).Kare(b); if (DesAd.Length > 0) return EsyaResim.Desen(DesAd == "Bicak" ? "b_" + BicakTur : DesAd, desSec ?? D.Desen(DesAd)).Kare(b); return sec == null ? new Dugum() : EsyaRes(sec).Kare(b); }
        static Dugum EsyaRes(Esya e) => e.Tur == 's' || e.Tur == 'y' ? Dugum.Res("Arayuz/Esya/" + e.Bolum + "_" + e.Id, Sigdir.Icer) : e.Tur == 'a' ? EsyaResim.Hak(e.Hak, 1, 1) : new Dugum();
        /// <summary>Deseni gösterilen eşya: silah adı, "Bicak", "Bomba", "Sis"; yoksa boş.</summary>
        string DesAd => bit ? "" : kat == "bomba" ? "Bomba" : kat == "sis" ? "Sis" : des; string BicakTur => desTur.Length > 0 ? desTur : D.Bicak;
        Dugum Ust(float ibs)
        {
            int say = 0; foreach (var e in EsyaKatalogu.Hepsi) if ((e.Tur == 'y' || e.Tur == 's') && D.Acik(e)) say++; Dugum H(string s, double n, string r) => Dugum.Satir(Dugum.Sim(s, 14, r), Dugum.Yaz(Kit.Sayi(n), 12.6f, Tip.C7, "#eef0f2").Lh(1).Tek().YGolge("0 1px 2px #000")).Diz(Hiza.Orta).Bosluk(5).Kucul(0);
            var a = araAc || ara.Length > 0 ? Dugum.Satir(Dugum.Sim("eny_ara", 14, "#cfd6db"), Kit.Alan("ara", ara, "Eşya ara", s => { ara = s.Trim(); bit = false; Yenile(); }, 24).Esne().Boy(ibs - 7)).Diz(Hiza.Orta).Bosluk(4).En(170) : null;
            return Dugum.Satir(a, H("enh_yil", Math.Max(1, P.Sayi("level")), "#ffc94d"), H("enh_les", P.Sayi("kills"), "#cdd5da"), H("enh_say", say, "#ffb13d"), Dugum.Satir(Dugum.Sim("carpi", ibs * .66f, "#fff")).Ortala().En(ibs * 1.25f).Boy(ibs).Tikla(Kapat).Ad("kapat")).Diz(Hiza.Orta).Dagit(Dagit.Son).Bosluk(18).Boy(ibs).Mutlak(0, Y.GR, float.NaN, 0);
        }
        Dugum Dugmeler()
        {
            float b = Math.Max(34, Math.Min(46, Y.Boy * .086f)); var s = Dugum.Sutun().Bosluk(Math.Max(4, Math.Min(10, Y.Boy * .013f))).Mutlak(float.NaN, float.NaN, Math.Max(24, Y.GA), Math.Max(Y.GS, Math.Max(12, Math.Min(46, Y.En * .046f)))); void E(string ad, string sim, string yz, Action f, bool on = false) => s.Ekle(Dugum.Satir(sim != null ? Dugum.Sim(sim, b * .56f, "#fff") : Dugum.Yaz(yz, 20, Tip.O7, "#fff").Lh(1)).Ortala().Kare(b).Kose(b / 2).Zemin(on ? "rgba(74,140,152,.75)" : "rgba(20,26,30,.7)").Kenar(1, "rgba(255,255,255,.4)").Tikla(f).Ad(ad));
            E("kar", "eny_kar", null, () => O.Sayfa("karakter")); E("don", "eny_don", null, () => { sirt = !sirt; Bakis(); }); if (V != null) { E("arti", null, "+", () => V.Yakin(1.18f)); E("eksi", null, "-", () => V.Yakin(1 / 1.18f)); E("sifir", null, "⟲", () => { sirt = false; V.Yakin(0); Bakis(); }); } E("ara", "eny_ara", null, () => { araAc = !araAc; if (!araAc) ara = ""; Yenile(); }, araAc); return s;
        }
        Dugum Sekmeler()
        {
            string iki = ""; foreach (var a in Ana) if (a.k == sekme) iki = a.iki; float b = M(29, .092f); Dugum S(string yz, bool on, bool v) { var d = Dugum.Yaz(yz, M(12, .039f), Tip.C6, on ? "#fff" : "#aeb9bf").Lh(1).Tek().YOrta().Ic(0, 4).Boy(b).Esne().EnAz(0).Tikla(() => { if (v == bit && des.Length == 0) return; Temiz(); bit = v; if (!v) SilahIlk(); kayma["iz"] = 0; Yenile(); }).Ad(v ? "iki" : "bir"); if (on) d.Zemin("linear-gradient(180deg,rgba(74,156,172,.62),rgba(46,104,118,.5))").KenarA(2, "#9be6f1"); return d; }
            return Dugum.Satir(S(KatAdi(kat), !bit, false), iki.Length > 0 ? S(iki, bit, true) : null).Zemin("rgba(14,24,30,.8)").Kucul(0);
        }
        Dugum Suzgec()
        {
            string geri = null; if (!bit && kat == "arac" && sinif.Length > 0) geri = GarajAdi(sinif) + " · " + EsyaKatalogu.Bolum("a:" + sinif).Count + " desen"; else if (DesAd.Length > 0) geri = DesIsim() + " · " + DesSay(DesAd) + " desen"; bool dus = kat != "bomba" && kat != "sis";
            if (geri != null) return Dugum.Satir(Dugum.Satir(dus ? Dugum.Sim("so_sol", 13) : null, Dugum.Yaz(geri, M(14, .048f), Tip.C7, "#fff").Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(7).Ic(0, 9).Boy(M(23, .074f)).Zemin("rgba(30,40,46,.7)").Kenar(1, "rgba(255,255,255,.22)").Tikla(dus ? GeriListe : (Action)null).Ad("dsGeri")).Diz(Hiza.Orta).Ic(5, iw * .016f, 4, iw * .016f).Kucul(0);
            float k = M(13, .041f); return Dugum.Satir(Dugum.Satir(Dugum.Satir(tar ? Dugum.Sim("onay", k * .8f, "#ffd21f") : null).Ortala().Kare(k).Kucul(0).Kenar(1.5f, tar ? "#ffd21f" : "#aeb9bf").Zemin("rgba(0,0,0,.4)"), Dugum.Yaz("Alınma Tarihine Göre", M(11.5f, .035f), Tip.C6, "#d5dde1").Lh(1).Ara(.25f).Tek()).Diz(Hiza.Orta).Bosluk(7).Tikla(() => { tar = !tar; Yenile(); }).Ad("tarih")).Diz(Hiza.Orta).BoyAz(M(23, .074f)).Ic(0, iw * .016f).Kucul(0);
        }
        void GeriListe() { if (kat == "arac") { sinif = arac = ""; } else { des = desTur = ""; desSec = null; } kayma["iz"] = 0; Onizle_(); Yenile(); }
        public override void Geri() { if (!bit && (kat == "arac" && sinif.Length > 0 || des.Length > 0)) GeriListe(); else Kapat(); }
        static string GarajAdi(string s) { foreach (var g in Garaj) if (g.sinif == s) return EsyaKatalogu.Bul("a:" + g.arac).Ad; return ""; }
        string DesIsim() { string ad = DesAd; if (ad == "Bicak") return EsyaKatalogu.Bul("b:" + BicakTur).Ad; if (ad == "Bomba") return "El bombası"; if (ad == "Sis") return "Sis bombası"; var e = EsyaKatalogu.Bul("s:" + ad); return e != null ? e.Ad : ad; }
        int DesSay(string ad) { int n = 1; foreach (var e in EsyaKatalogu.Desenler(ad)) if (D.Acik(e)) n++; return n; }

        static string Karis(string a, string b, float p) { Renk x = Css.Renk(a), y = Css.Renk(b); int K(float u, float v) => (int)Math.Round(u * p + v * (1 - p)); return $"rgb({K(x.r, y.r)},{K(x.g, y.g)},{K(x.b, y.b)})"; }
        Dugum Kart(Esya e, Dugum resim, bool acik, bool secili, bool takili, char renk, bool ad, string et, Action a, float en, float boy, bool silah = false)
        {
            string z, kn; bool dsn = renk == 'c'; string c = e.Renk.Length > 0 ? e.Renk : "#3c78b5"; switch (renk)
            {
                case 'k': kn = "#b3372f"; z = silah ? "linear-gradient(180deg,#260b09 8%,#6d1814 62%,#ab271f)" : "linear-gradient(180deg,#1b0807 8%,#5b1210 62%,#9b2019)"; break; case 'm': kn = "#7d50b8"; z = silah ? "linear-gradient(180deg,#1b1130 8%,#3f2070 62%,#6836aa)" : "linear-gradient(180deg,#140c22 8%,#33195a 62%,#5a2f96)"; break;
                case 'v': kn = "#d8483c"; z = "linear-gradient(180deg,#2a0907 8%,#7a1710 60%,#c62d20)"; break; case 'c': kn = Karis(c, "#20262c", .7f); z = $"linear-gradient(180deg,#0f1317 8%,{Karis(c, "#12171c", .34f)} 66%,{Karis(c, "#12171c", .58f)})"; break; default: kn = "#3c5f9b"; z = silah ? "linear-gradient(180deg,#131f33 8%,#22406f 62%,#33609f)" : "linear-gradient(180deg,#0c1524 8%,#1b3158 62%,#2c528f)"; break;
            }
            if (silah) z = (renk == 'v' ? "radial-gradient(75% 60% at 50% 42%,rgba(255,226,214,.5),transparent 72%)," : renk == 'k' ? "radial-gradient(75% 60% at 50% 42%,rgba(255,220,205,.42),transparent 72%)," : renk == 'm' ? "radial-gradient(75% 60% at 50% 42%,rgba(232,214,255,.42),transparent 72%)," : dsn ? "radial-gradient(75% 60% at 50% 42%,rgba(235,242,248,.36),transparent 72%)," : "radial-gradient(75% 60% at 50% 42%,rgba(205,226,255,.42),transparent 72%),") + z; float uc = iw * .058f;
            var k = new Dugum().En(en).Boy(boy).Kirp().Zemin(z).Kenar(1, kn).Tikla(a).Ad("e:" + (e.Hak.Length > 0 ? e.Hak : e.Id)); resim.saydam *= acik ? 1 : .55f;
            k.Ekle(resim, takili ? new Dugum().Mutlak(-1, float.NaN, float.NaN, -1).Kare(uc).Zemin("#ffd21f").Cokgen((w, h) => new[] { 0, 0, w, 0, 0, h }) : null, takili ? Dugum.Sim("onay", uc * .5f, "#171307").Mutlak(0, float.NaN, float.NaN, 1) : null, ad ? Dugum.Yaz(e.Ad, M(10.5f, .031f), Tip.C6, "#fff").Lh(dsn ? 1.05f : 1.25f).Mutlak(float.NaN, dsn ? 22 : 24, 2, 4).Satirlar(dsn ? 2 : 1).YGolge("0 1px 2px #000") : null,
                et != null || acik ? Dugum.Satir(et == null || acik ? null : Dugum.Sim("kilit", 9, "#ffc36b"), Dugum.Yaz(et ?? "1/1", M(11, .036f), Tip.C7, acik ? "#fff" : "#ffc36b").Lh(1.1f).Tek().YGolge("0 1px 2px #000")).Diz(Hiza.Orta).Bosluk(3).Mutlak(ad && !acik ? 3 : float.NaN, 4, ad && !acik ? float.NaN : 2) : null, secili ? new Dugum().Dolu().Dis(-1).Kenar(2, "#fff") : null); return k;
        }
        Dugum Egik(Dugum r, float en, float boy, float kat_ = 1.32f) { float w = en * kat_; return r.En(w).Boy(w).Mutlak(boy * .44f - w / 2, float.NaN, float.NaN, (en - w) / 2).Don(-36); }
        /// <summary>Silah kartı PUBG Mobile'daki gibi geniştir: silah yatay ve boydan boya durur, sol altta adı, sağ altta desen sayısı, taşınan silahın köşesinde yuvasının numarası.</summary>
        Dugum SilahKarti(Esya e, Dugum resim, bool acik, bool secili, int yuva, char renk, string et, Action a, float en, float boy)
        {
            float w = en * .96f, h = w / 2; if (h > boy * 1.02f) { h = boy * 1.02f; w = h * 2; } var k = Kart(e, resim.En(w).Boy(h).Mutlak((boy - h) * .36f, float.NaN, float.NaN, (en - w) / 2), acik, secili, false, renk, true, et, a, en, boy, true);
            if (yuva > 0) k.Ekle(Dugum.Satir(yuva == 3 ? Dugum.Sim("onay", M(8, .026f), "#171307") : Dugum.Yaz(yuva.ToString(), M(11, .034f), Tip.C7, "#171307").Lh(1).Tek()).Ortala().En(iw * .052f).Boy(iw * .046f).Zemin("#ffd21f").Mutlak(0, float.NaN, float.NaN, 0)); return k;
        }
        int YuvaNo(Esya e) => e.Bolum == "tabanca" ? D.Takili(e) ? 3 : 0 : P.Silah == e.Id ? 1 : P.Silah2 == e.Id ? 2 : 0;
        static readonly (string ad, Func<Silah.SilahBilgi, float> al, float cok)[] Guc = { ("Hasar", s => s.hasar, 80), ("Atış hızı", s => s.aralik > 0 ? 1 / Math.Max(s.aralik, s.kurma) : 0, 13), ("Menzil", s => s.menzil, 700), ("Şarjör", s => s.sarjor, 60) };
        /// <summary>Seçili silahın güç çubukları; sayılar maçtaki silah verisidir.</summary>
        Dugum GucTablosu(string id)
        {
            var s = Silah.SilahVeri.Bul(id); if (s == null) return null; var g = new Dugum().Izgara(2).Bosluk(10, 3).Dis(4, 0, 1, 0);
            foreach (var (ad, al, cok) in Guc) { float v = al(s); g.Ekle(Dugum.Satir(Dugum.Yaz(ad, M(10, .029f), Tip.C6, "#b9c4ca").Lh(1).Tek().En(iw * .125f).Kucul(0), new Dugum().Boy(4).Esne().EnAz(0).Zemin("rgba(255,255,255,.14)").Ekle(new Dugum().Mutlak(0, float.NaN, 0, 0).EnY(Math.Max(4, Math.Min(100, v / cok * 100))).Zemin("linear-gradient(90deg,#7fd6e4,#d9fbff)"))).Diz(Hiza.Orta).Bosluk(5)); } return g;
        }
        Dugum Izgara_()
        {
            float b = iw * .015f, yan = iw * .016f, en = (solEn - 2 * yan - 2 * b) / 3 - .01f, boy = en * 72 / 64, gen = (solEn - 2 * yan - b) / 2 - .01f, gboy = gen * .6f; Dugum Sar(int n, int kolon, float oboy, Func<int, Dugum> f) => n == 0 ? Dugum.Yaz(DesAd.Length > 0 ? "Sahip olduğun desen yok." : "Burada sahip olduğun eşya yok.", 12.5f, Tip.B5, "#c3cad0").YOrta().Mutlak(20, 8, float.NaN, 8) : Dugum.Liste(n, kolon, oboy, b, f).Mutlak(iw * .004f, yan, 0, yan).Kaydir("iz");
            if (kat == "arac" && !bit)
            {
                float ab = (solEn - 2 * yan) / 2.3f, ae = solEn - 2 * yan; Dugum Ar(string id) => EsyaResim.Hak("a." + id, 1, 1).En(ae * .9f).Boy(ab * .86f).Mutlak(ab * .03f, float.NaN, float.NaN, ae * .05f);
                if (sinif.Length == 0) return Sar(Garaj.Length, 1, ab, i => { var g = Garaj[i]; return Kart(EsyaKatalogu.Bul("a:" + g.arac), Ar(AracTakili(g.sinif)), true, false, false, 'b', true, EsyaKatalogu.Bolum("a:" + g.sinif).Count + " desen", () => { sinif = g.sinif; arac = AracTakili(g.sinif); kayma["iz"] = 0; Onizle_(); Yenile(); }, ae, ab); });
                var L = Sirala(new List<Esya>(EsyaKatalogu.Bolum("a:" + sinif))); return Sar(L.Count, 1, ab, i => { var e = L[i]; bool ac = D.Acik(e); return Kart(e, Ar(e.Id), ac, arac == e.Id, D.Arac(sinif) == e.Id, 'b', true, ac ? null : e.Rp > 0 ? "RP " + e.Rp : e.Hak == Etkinlik.Odul ? "Etkinlik" : Etiket(e), () => { arac = e.Id; Onizle_(); Yenile(); }, ae, ab); });
            }
            if (!bit && kat == "kasa") { var L = Basla(StandartKasa, EsyaKatalogu.Bolum("k:")); string t = D.Kasa, s = ozSec ?? t; return Sar(L.Count, 3, boy, i => { var e = L[i]; return Kart(e, EsyaResim.Desen("kasa", e.Id).En(en * .9f).Boy(boy * .8f).Mutlak(boy * .04f, float.NaN, float.NaN, en * .05f), D.Acik(e), s == e.Id, t == e.Id, 'b', true, D.Acik(e) ? null : Etiket(e), () => { ozSec = e.Id; Onizle_(); Yenile(); }, en, boy); }); }
            if (!bit && kat == "eldd") { var L = Basla(KiyafetEldiveni, EsyaKatalogu.Bolum("e:")); string t = D.Eldiven, s = ozSec ?? t; return Sar(L.Count, 3, boy, i => { var e = L[i]; return Kart(e, EsyaResim.Desen("eldiven", e.Id).En(en * .9f).Boy(boy * .8f).Mutlak(boy * .04f, float.NaN, float.NaN, en * .05f), D.Acik(e), s == e.Id, t == e.Id, 'c', true, D.Acik(e) ? null : e.Rp > 0 ? "RP" : Etiket(e), () => { ozSec = e.Id; Onizle_(); Yenile(); }, en, boy, true); }); }
            if (DesAd.Length > 0) { string ad = DesAd, t = D.Desen(ad), s = desSec ?? t, res = ad == "Bicak" ? "b_" + BicakTur : ad; bool bmb = ad == "Bomba" || ad == "Sis"; var L = Basla(Standart, EsyaKatalogu.Desenler(ad)); if (!bmb && ad != "Bicak") return Sar(L.Count, 2, gboy, i => { var e = L[i]; return SilahKarti(e, EsyaResim.Desen(res, e.Id), D.Acik(e), s == e.Id, t == e.Id ? 3 : 0, e.Var('V') ? 'v' : 'c', D.Acik(e) ? "" : e.Rp > 0 ? "RP" : Etiket(e), () => { desSec = e.Id; Onizle_(); Yenile(); }, gen, gboy); }); return Sar(L.Count, 3, boy, i => { var e = L[i]; return Kart(e, bmb ? EsyaResim.Desen(res, e.Id).Kare(en * 1.32f).Mutlak(boy * .42f - en * .66f, float.NaN, float.NaN, -en * .16f) : Egik(EsyaResim.Desen(res, e.Id), en, boy), D.Acik(e), s == e.Id, t == e.Id, e.Var('V') ? 'v' : 'c', true, D.Acik(e) ? null : e.Rp > 0 ? "RP" : Etiket(e), () => { desSec = e.Id; Onizle_(); Yenile(); }, en, boy, true); }); }
            if (!bit && kat == "bicak") { var L = Suz(EsyaKatalogu.Bolum("b:")); string t = D.Bicak, dd = D.Desen("Bicak"); return Sar(L.Count, 3, boy, i => { var e = L[i]; return Kart(e, Egik(EsyaResim.Desen("b_" + e.Id, dd), en, boy), D.Acik(e), t == e.Id, t == e.Id, 'c', true, D.Acik(e) ? null : Etiket(e), () => { des = "Bicak"; desTur = e.Id; desSec = null; kayma["iz"] = 0; Onizle_(); Yenile(); }, en, boy, true); }); }
            var G = Liste(); bool hepSilah = G.Count > 0; foreach (var e in G) if (e.Tur != 's' || !Uzun(e.Bolum) && e.Bolum != "tabanca") { hepSilah = false; break; }
            if (hepSilah) return Sar(G.Count, 2, gboy, i => { var e = G[i]; char r = e.Var('D') || e.Rp > 0 || e.Id == "AWM" || e.Id == "AUG" || e.Id == "Groza" ? 'k' : e.Bolum == "keskin" ? 'm' : 'b'; string ds = DesenAdi(e); return SilahKarti(e, ds.Length > 0 && D.Desen(ds).Length > 0 ? EsyaResim.Desen(ds, D.Desen(ds)) : EsyaRes(e), D.Acik(e), sec == e, YuvaNo(e), r, D.Acik(e) ? ds.Length > 0 ? DesSay(ds) + " desen" : "" : e.Rp > 0 ? "RP" : Etiket(e), () => Dokun(e), gen, gboy); });
            return Sar(G.Count, 3, boy, i => { var e = G[i]; bool sl = e.Tur == 's'; char r = e.Bolum == "set" || e.Var('D') || e.Rp > 0 ? 'k' : sl ? e.Id == "AWM" || e.Id == "AUG" || e.Id == "Groza" ? 'k' : e.Bolum == "keskin" ? 'm' : 'b' : e.Sn >= 2 ? 'k' : e.Sn == 1 ? 'm' : 'b'; return Kart(e, sl ? Egik(EsyaRes(e), en, boy) : EsyaRes(e).En(en * .9f).Boy(boy * .86f).Mutlak(boy * .03f, float.NaN, float.NaN, en * .05f), D.Acik(e), sec == e, D.Takili(e), r, sl, D.Acik(e) ? null : e.Rp > 0 ? "RP" : Etiket(e), () => Dokun(e), en, boy, sl); });
        }
        List<Esya> Basla(Esya s, List<Esya> k) { var L = new List<Esya> { s }; L.AddRange(k); return Suz(L); }
        void Dokun(Esya e) { sec = e; desSec = null; string ad = DesenAdi(e); if (bit && sekme != "giysi") { bit = false; kat = e.Bolum; Bakis(); } if (e.Bolum == "bicak") { kat = "bicak"; des = desTur = ""; } else if (e.Bolum == "bomba") kat = "bomba"; else if (ad.Length > 0) { des = ad; kayma["iz"] = 0; } Onizle_(); Yenile(); }

        static string Etiket(Esya e) => e.Magazada ? "Mağaza" : "Kilitli";

        // ---------------------------------------------------------------- alt pano
        Dugum Alt()
        {
            string ad, ac, gucu = null; var dg = Dugum.Satir().Bosluk(5); float db = M(32, .095f); void B(string yz, Action f, bool altin, bool acik = true, float en = 0) { var d = Dugum.Yaz(yz, M(13, .041f), Tip.C7, altin ? "#0c0c0a" : "#eef0f2").Lh(1).Tek().YOrta().Boy(db).Ic(0, 6).Zemin(altin ? "linear-gradient(180deg,#fff34d,#ffe01f)" : Tema.DugmeZemin).Kenar(1, altin ? "#ffe39b" : Tema.Cizgi).Tikla(f).Ad("b:" + yz); if (en > 0) d.En(en).Kucul(0); else d.Esne().EnAz(0); if (!acik) d.Etkin(false); dg.Ekle(d); }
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
            return Dugum.Sutun(Dugum.Yaz(ad, M(13, .042f), Tip.C7, "#fff").Lh(1.15f).Tek(), Dugum.Yaz(ac, M(10.5f, .03f), Tip.B5, "rgba(238,240,242,.75)").Lh(1.25f).Satirlar(2), gucu != null ? GucTablosu(gucu) : null, dg.cocuk.Count > 0 ? dg.Dis(5, 0, 0, 0) : null).Bosluk(1).Ic(6, 6, 6 + Y.GA, 6).Zemin("rgba(9,13,17,.92)").KenarU(1, "rgba(140,214,226,.4)").Kucul(0).Ad("altPano");
        }
        // ---------------------------------------------------------------- bölümler
        Dugum Katlar(float en)
        {
            var s = Dugum.Sutun().Kaydir("kat").En(en).Kucul(0).Zemin("rgba(9,14,18,.74)"); float b = Math.Max(36, en * 1.16f); foreach (var k in Kat_) if (k.ana == sekme) { string kk = k.k; bool on = kat == kk && !bit; var d = Dugum.Satir(KatResim(kk, en, b)).Ortala().Boy(b).Kucul(0).Kirp().Tikla(() => Bolum(kk)).Ad("k:" + kk); if (on) d.Zemin("linear-gradient(180deg,rgba(122,190,202,.75),rgba(74,140,152,.6))"); s.Ekle(d); } return s;
        }
        /// <summary>Alt bölümün küçük resmi: o bölümde kuşandığın (yoksa ilk sahip olduğun) eşya.</summary>
        Dugum KatResim(string k, float en, float b)
        {
            float m = en * .86f; switch (k) { case "kasa": return EsyaResim.Desen("kasa", D.Kasa).Kare(m); case "eldd": return EsyaResim.Desen("eldiven", D.Eldiven).Kare(m); case "bicak": return EsyaResim.Desen("b_" + D.Bicak, D.Desen("Bicak")).Kare(en * 1.15f).Kucul(0).Don(-36); case "bomba": return EsyaResim.Desen("Bomba", D.Desen("Bomba")).Kare(m * 1.2f).Kucul(0); case "sis": return EsyaResim.Desen("Sis", D.Desen("Sis")).Kare(m * 1.2f).Kucul(0); case "arac": return EsyaResim.Hak("a." + AracTakili("sedan"), m, m); }
            Esya x = null; foreach (var e in EsyaKatalogu.Bolum(EsyaKatalogu.Bolum("y:" + k).Count > 0 ? "y:" + k : "s:" + k)) { if (!D.Acik(e) || !D.Giyer(e)) continue; if (x == null) x = e; if (e.Tur == 's' ? P.Silah == e.Id : D.Takili(e)) { x = e; break; } } if (x == null) return Dugum.Sim("en_" + k, en * .6f, "#aeb9bf"); if (x.Tur == 's') { var r = MacResim.SilahKirpik(x.Id).Kare(en * 1.12f).Kucul(0).Don(-30); r.parlak = true; return r; } return EsyaRes(x).Kare(m);
        }
        Dugum Analar(float en)
        {
            var s = Dugum.Sutun().Kaydir("ana").En(en).Kucul(0).Zemin("rgba(9,14,18,.5)"); foreach (var a in Ana) { string ilkK = a.ilk, k = a.k; bool on = sekme == k; var d = Dugum.Satir(Dugum.Sim("ena_" + k, en * .44f, on ? "#ffd21f" : "#d6dee3")).Ortala().Boy(en * 1.04f).Kucul(0).KenarA(1, "rgba(255,255,255,.09)").Tikla(() => Bolum(ilkK)).Ad("a:" + k); if (on) d.Zemin("linear-gradient(90deg,rgba(150,214,224,.5),rgba(92,150,160,.32))").KenarS(3, "#ffd21f"); s.Ekle(d); } return s;
        }
    }
}
