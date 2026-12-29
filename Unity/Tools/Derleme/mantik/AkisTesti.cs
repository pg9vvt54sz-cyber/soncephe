// Uygulama akışının sınaması: önce AkisMakinesi tek başına, sonra gerçek geliştirme sunucusuna karşı gerçek Oturum, ekranlar ve ağ istemcisiyle:
// giriş → lobi → Ambar → sonuç → lobi → ikinci maç → kopma → aynı maça dönme → uygulama kapanıp açılınca dönme → Kum Kale (8 el, sonuç, el ortasında kopma) → Çanakkale. Sahnenin kendisi (Unity) yerine kukla oyuncu durur; UygulamaAkisi'nin Unity tarafı burada koşmaz.
//   AG_TEST=AkisTesti.cs AG_ORTAM="ARENA_HIZ=5" ag_testi.sh sunucu   (~90 sn; hız verilmezse Kum Kale dakikalar sürer)
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks; using SonCephe.Web; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz; using SonCephe.Web.Harita; using SonCephe.Web.Oyun; using SonCephe.Web.Savas; using UnityEngine; using static T;

/// <summary>UygulamaAkisi'nin Unity'siz karşılığı: aynı olay bağları, sahne yerine kukla.</summary>
sealed class SinamaAkisi : IUygulama, IAkisIsleri
{
    public AkisMakinesi M; public Oturum O; public ArayuzYonetici Y; public AgIstemci Istemci { get; set; } public Oyuncu Kukla; public List<string> iz = new List<string>(); public string hataVer; public int kurMs = 200, kurulan; public bool kapandi; public long KayitliMac { get; set; }
    public string Neden { get; set; } = ""; public string Adres => ""; public bool Gelistirme => true; public void AdresYaz(string a) { } public event Action IstemciDegisti; public string Surum => "sınama"; public void YenidenAc() { } public IPaketler Paketler => null; public ILobiSahne Sahne => null; public IOnizleme Onizleme => null; public IVitrinSahne Vitrin => null; public IGarajSahne Garaj => null;
    public float Pil => -1; public void OyundanCik() { } public bool Bilgisayar => false; public int EnFps => 60; public int UygunDuzey => 1; public int Jiroskop => 0; public Action DugmeDuzenle => null; double t = AgSaat.Ms;
    public SinamaAkisi(AgIstemci a, string kok) { Istemci = a; var c = new Dokum(kok); Y = new ArayuzYonetici(c, new SinamaCihaz()); c.Y = Y; Y.Boyut(844, 390, 0, 0, 0, 0); M = new AkisMakinesi(this); if (a != null) { a.OturumBitti += (n, y) => M.OturumBitti(); a.Hesap.CikisYapildi += M.OturumBitti; a.Mac.DonusOnerisi += m => M.DonusOnerisi(m.MacNo); a.Mac.Kapandi += n => M.MacKapandi("kapandı"); a.Mac.KendiligindenKabul = () => M.MacAlir; } O = new Oturum(this, Y) { Anasayfa = () => M.OturumAcildi() ? new LobiEkrani() : null }; }
    public void MacaGir(MacBaslangic b) { if (b != null) M.MacBasladi(b.MacNo, !string.IsNullOrEmpty(b.Izlenen)); } public void EgitimeGir() => M.EgitimIste();
    void IAkisIsleri.KapiAc(string y) { iz.Add("kapi"); if (Y.Bul<AcilisEkrani>() == null) Y.Ac(new AcilisEkrani()); if (Y.Bul<EgitimDugmesi>() == null) Y.Ac(new EgitimDugmesi(EgitimeGir, () => Istemci == null ? "Sunucu ayarlı değil: " + Neden : "")); }
    void IAkisIsleri.LobiAc(string y) { iz.Add("lobi"); if (Y.Bul<LobiEkrani>() == null) Y.Ac(new LobiEkrani()); }
    async void IAkisIsleri.SahneKur(int nesil, bool eg) { iz.Add(eg ? "kur-egitim" : "kur"); Y.HepsiniKapat(e => e.Kat < 200); await Uyu(kurMs); if (nesil != M.Nesil) { iz.Add("bayat"); M.Kuruldu(nesil, null); return; } if (hataVer == null && !eg && Kukla != null) { Istemci.Mac.SahneHazir(); Kukla.Hareketli = true; } kurulan++; M.Kuruldu(nesil, hataVer); }
    void IAkisIsleri.OyunBasladi() => iz.Add("oyun"); void IAkisIsleri.HataGoster(string y) => iz.Add("hata:" + y); void IAkisIsleri.MacBirak() { iz.Add("birak"); if (Kukla != null) Kukla.Hareketli = false; if (Istemci != null) { if (Istemci.Mac.Durum != MacDurumu.Yok) Istemci.Mac.Birak(); Istemci.Izleme.Birak(); } }
    async void IAkisIsleri.MacaDon() { iz.Add("don"); if (Istemci == null) return; try { await Istemci.Eslesme.Don(); } catch (AgHata h) { iz.Add("don-olmadi:" + h.Kod); } }
    public void Kare() { double s = AgSaat.Ms; if (!kapandi) Y.Guncelle((s - t) / 1000); t = s; }
    public string Metin() => string.Join("|", Y.Yigin.Where(e => e.Kok != null).Select(e => e.Kok.Metin()));
}

static class AkisTesti
{
    static readonly List<SinamaAkisi> U = new List<SinamaAkisi>(); static string kok, haritaVeri;
    static int Main(string[] a) { kok = Environment.GetEnvironmentVariable("AG_UNITY"); Her = () => { for (int i = U.Count - 1; i >= 0; i--) U[i].Kare(); }; return Kos(a, async q => { await Cevrimdisi(); await Sunucuyla(q[3]); }, 300); }

    static async Task Cevrimdisi()
    {
        bolum = "çevrim dışı/ "; Oturum kurulan = null; Action<Oturum, bool> dinle = (o, acik) => { if (acik) kurulan = o; }; Oturum.Kuruldu += dinle; var u = new SinamaAkisi(null, kok) { Neden = "geliştirme sunucusunun adresi girilmemiş", kurMs = 120 }; Oturum.Kuruldu -= dinle; U.Add(u);
        // AyarKoprusu bu olaya bağlanır (kendisi Unity ister: WebAkisTestleri); ayar kaydı ve modeli sunucusuz da çalışmalı
        D("giriş yapılmadan ayarlar bağlanır", kurulan != null && kurulan.Istemci == null && kurulan.Ayar != null); int de = 0; kurulan.Ayar.Degisti += () => de++; var am = new AyarModeli(kurulan.Ayar, u); am.FpsSec(false, 60); kurulan.Ayar.Yaz("vol", .25); var ok = new AyarKaydi(u.Y.Cihaz); D("çevrim dışı değişen ayar cihazda kalır", de == 2 && ok.Sayi("vol") == .25 && ok.Zaman > 0 && am.Fps(false) == 60, de + " " + ok.Sayi("vol") + " " + am.Fps(false)); D("açılmadan Eğitim istenemez", !u.M.EgitimIste() && u.M.Hal == AkisHali.Acilis); u.M.HazirlikBitti(); await Uyu(80);
        D("sunucu adresi yokken giriş ekranı açılır", u.M.Hal == AkisHali.Kapi && u.Y.Bul<AcilisEkrani>() != null); D("nedeni yazar", u.Metin().Contains("Sunucu ayarlı değil: " + u.Neden), u.Metin()); u.Y.Geri(); u.Y.Bul<AcilisEkrani>().Geri(); await Uyu(60); D("sunucu yokken geri tuşu giriş formunu açmaz", u.Metin().Contains("Oyun sunucusu") && !u.Metin().Contains("Giriş yap"), u.Metin()); u.Y.Bul<AcilisEkrani>().Form(KapiFormu.Giris, ""); await Uyu(60); Dokun.Yaz(u.Y, "ad", "deneme"); Dokun.Yaz(u.Y, "sifre", "sifre123"); Dokun.Tikla(u.Y, "gonder"); await Uyu(60); D("sunucu yokken giriş denenirse nedeni yazılır", u.Metin().Contains("Oyun sunucusu") && u.Metin().Contains(u.Neden), u.Metin()); D("Eğitim düğmesine basıldı", Dokun.Tikla(u.Y, "egitim")); D("yükleniyor", u.M.Hal == AkisHali.Yukleme && u.M.Egitim); D("Eğitim açıldı", await Bekle(() => u.M.Hal == AkisHali.Oyun), u.M.Hal);
        D("Eğitim'de maç kabul edilmez", !u.M.MacAlir && !u.M.MacBasladi(5, false)); u.M.LobiyeDon(null); D("çıkınca giriş ekranı (oturum yok)", u.M.Hal == AkisHali.Kapi && u.Y.Bul<AcilisEkrani>() != null && !u.iz.Contains("birak"), string.Join(",", u.iz));
        u.hataVer = "harita yüklenemedi"; u.M.EgitimIste(); await Bekle(() => u.M.Hal == AkisHali.Hata); D("kurulum hatası gösterilir", u.iz.Last() == "hata:harita yüklenemedi"); u.hataVer = null; u.M.TekrarDene(); D("tekrar dene", await Bekle(() => u.M.Hal == AkisHali.Oyun)); u.M.LobiyeDon(null);
        u.iz.Clear(); u.M.EgitimIste(); u.M.LobiyeDon(null); u.M.EgitimIste(); await Uyu(400); D("yarıda bırakılan kurulumun sonucu yok sayılır", u.M.Hal == AkisHali.Oyun && u.iz.Count(x => x == "bayat") == 1 && u.iz.Count(x => x == "oyun") == 1, string.Join(",", u.iz)); u.M.LobiyeDon(null);
        // oturumla ilgili geçişler
        D("oturum açıldı", u.M.OturumAcildi() && u.M.Hal == AkisHali.Lobi); D("maç başladı, numarası saklandı", u.M.MacBasladi(42, false) && u.KayitliMac == 42); D("yüklenirken oturum yeniden açılırsa lobi açılmaz", !u.M.OturumAcildi()); u.M.MacKapandi("bitti"); D("yüklenirken maç kapandı: lobi", u.M.Hal == AkisHali.Lobi && u.KayitliMac == 0);
        u.KayitliMac = 7; D("başka maçın önerisi sorulur", !u.M.DonusOnerisi(8)); D("yarıda kalan maça sormadan dönülür", !u.iz.Contains("don") && u.M.DonusOnerisi(7) && u.iz.Contains("don")); u.M.MacBasladi(7, true); D("izleme numara saklamaz", u.KayitliMac == 7); await Bekle(() => u.M.Hal == AkisHali.Oyun); u.M.OturumBitti(); D("oyundayken oturum bitti: giriş", u.M.Hal == AkisHali.Kapi && !u.M.Oturum && u.iz.Contains("birak"));
        u.kapandi = true; U.Remove(u);
    }

    static async Task Yol(Oyuncu o, params Vector3[] L) { foreach (var p in L) { if (o.Can.Can <= 0 || !o.C.Mac.Acik) return; await o.Yuru(p, 7); } }
    /// <summary>A, B'yi sunucunun sınama kapısıyla yanına konmuşken öldürür; hasar sunucunun kendi yolundan geçer.</summary>
    static async Task Bitir(Oyuncu A, Oyuncu B)
    {
        double son = AgSaat.Ms + 75000; int sn = 0; var q = await Denetim.Mac("acik", A.C.Mac.Baslangic.MacNo, "\"r\":4"); double qx = q["x"].Sayi(), qz = q["z"].Sayi(); await A.Koy(qx - 2, qz); while (A.Sonuc == null && AgSaat.Ms < son)
        {
            if (B.Can.Can <= 0 || A.C.Mac.Arena.Faz != "oyna") { await Uyu(60); continue; }
            await B.Koy(qx + 2, qz); await B.Ayar("\"kor\":0,\"hp\":100,\"zirh\":0"); B.Hareketli = true; int o0 = B.Olum; double s2 = AgSaat.Ms + 6000;
            while (B.Olum == o0 && A.Sonuc == null && AgSaat.Ms < s2) { var h = B.Yer + Vector3.up * 1.1f; var n = A.Yer + Vector3.up * 1.4f; var y = (h - n).normalized; A.Yon = Mathf.Atan2(y.x, y.z) * Mathf.Rad2Deg; A.Egim = Mathf.Asin(y.y) * Mathf.Rad2Deg; await Uyu(150); A.Atis++; A.C.Mac.MermiVurdu(B.C.Mac.Ben, A.Silah, n, y, false); } sn++;
            B.Hareketli = false; int d0 = B.Dogum; await Bekle(() => B.Dogum > d0 || A.Sonuc != null, 9000);
        }
        Not("öldürme turu: " + sn);
    }

    /// <summary>Kum Kale uçtan uca: oda → yükleme → 8 el (5 kazanan bitirir) → sonuç → lobi; ikinci maçta el ortasında kopma ve dönüş.</summary>
    static async Task KumKale(SinamaAkisi v, AgIstemci a, SinamaAkisi ub, Oyuncu B, Vekil hat)
    {
        bolum = "Kum Kale/ "; var A = v.Kukla; A.Gid = a.Hesap.Bilgi.Gid; await Bekle(() => ub.M.Hal == AkisHali.Lobi, 3000); if (ub.M.Hal != AkisHali.Lobi) { ub.M.LobiyeDon(null); await Uyu(700); } a.Lobi.Harita = "arena";
        async Task Oda() { A.Sonuc = B.Sonuc = null; if (a.OzelOda.Oda != null) await Kod(a.OzelOda.Ayril()); if (B.C.OzelOda.Oda != null) await Kod(B.C.OzelOda.Ayril()); await a.OzelOda.Kur("arena", "manga", false, ""); await B.C.OzelOda.Gir(a.OzelOda.Oda.No, ""); await B.C.OzelOda.YerDegistir(1, 0); await Bekle(() => a.OzelOda.Oda.Oyuncular.Length == 2); await a.OzelOda.Baslat(); }
        await Oda(); D("yükleme ekranı, sonra oyun", await Bekle(() => v.M.Hal == AkisHali.Yukleme || v.M.Hal == AkisHali.Oyun, 20000) && await Bekle(() => v.M.Hal == AkisHali.Oyun && ub.M.Hal == AkisHali.Oyun), v.M.Hal + " " + ub.M.Hal); var b = a.Mac.Baslangic; D("arena maçı, uçak ve bekleme yok", b.Arena && b.Harita == "arena" && v.KayitliMac == b.MacNo, b.Harita + " " + a.Mac.Faz);
        var c = new HaritaCarpisma(new HaritaPaketi(File.ReadAllBytes(Path.Combine(kok, "Assets/SonCephe/Art/Web/Veri/harita_arena.bytes")))); var w = WebKoordinat.Nokta(b.Yerim); D("doğuş yeri bizim haritada boş ve yerde", c.Yer(w.x, w.z) >= 0 && !c.Engel(w.x, w.z, .35, c.Yer(w.x, w.z)), b.Yerim);
        int el = 0, yari = 0; bool sonEl = false; int k0 = 0, k1 = 0; ArenaDogusu? dg = null; int dogus = 0, kotu = 0; a.Mac.ArenaBitti += s => { el++; if (s.YariBitti) yari++; k0 = s.Skor0; k1 = s.Skor1; sonEl = s.MacBitti; }; a.Mac.ArenadaDogdum += x => { dg = x; dogus++; var p = WebKoordinat.Nokta(x.Konum); if (c.Engel(p.x, p.z, .35, c.Yer(p.x, p.z))) kotu++; }; ArenaSilahi? sl = null; a.Mac.ArenaSilahSecimi += x => sl = x;
        D("satın alma süresi", await Bekle(() => a.Mac.Arena.Faz == "don" || a.Mac.Arena.Faz == "oyna", 25000), a.Mac.Arena.Faz); a.Mac.ArenaSilahSec("AKM"); D("silah seçildi", await Bekle(() => sl != null, 3000) && sl.Value.Oldu, sl?.Silah + " " + sl?.Neden);
        for (int e = 0; e < 8 && A.Sonuc == null; e++)
        {
            int e0 = el; if (!await Bekle(() => a.Mac.Arena.Faz == "oyna" && a.Mac.Arena.Tur == e + 1 || A.Sonuc != null, 40000) || A.Sonuc != null) break; var (iyi, kot) = e % 3 == 1 ? (B, A) : (A, B); await Uyu(150);
            var q = await Denetim.Mac("acik", b.MacNo, "\"r\":3.5"); double qx = q["x"].Sayi(), qz = q["z"].Sayi(); await iyi.Koy(qx - 1.8, qz); await kot.Koy(qx + 1.8, qz); await kot.Ayar("\"kor\":0,\"hp\":2,\"zirh\":0"); iyi.Silah = AgTablo.SilahNo(e == 0 && iyi == A ? "AKM" : "M416"); double son = AgSaat.Ms + 8000;
            while (el == e0 && AgSaat.Ms < son && a.Mac.Arena.Faz == "oyna") { var n = iyi.Yer + Vector3.up * 1.4f; var y = (kot.Yer + Vector3.up * 1.1f - n).normalized; iyi.Yon = Mathf.Atan2(y.x, y.z) * Mathf.Rad2Deg; iyi.Egim = Mathf.Asin(y.y) * Mathf.Rad2Deg; await Uyu(150); iyi.Atis++; iyi.C.Mac.MermiVurdu(kot.C.Mac.Ben, iyi.Silah, n, y, false); }
            if (!await Bekle(() => el > e0, 30000)) { D((e + 1) + ". el bitti", false, a.Mac.Arena.Faz); break; }
        }
        D("eller oynandı, yarıda taraf değişti, maç bitti", el >= 5 && yari == 1 && sonEl, el + " el, yarı " + yari + ", " + k0 + "-" + k1); D("her elde doğuş geldi, engelin içine doğulmadı", dogus >= el - 1 && kotu == 0, dogus + " doğuş, kötü " + kotu); D("sonuç geldi, akış kendiliğinden lobiye atlamaz", await Bekle(() => A.Sonuc != null && B.Sonuc != null, 15000) && v.M.Hal == AkisHali.Oyun && A.Sonuc.Kazandi != B.Sonuc.Kazandi, Skor(a));
        v.M.LobiyeDon(null); ub.M.LobiyeDon(null); D("sonuçtan lobiye", v.M.Hal == AkisHali.Lobi && v.Y.Bul<LobiEkrani>() != null && v.KayitliMac == 0 && a.Mac.Durum == MacDurumu.Yok); await Bekle(() => !a.Lobi.Macta && !B.C.Lobi.Macta, 5000); await Uyu(500);
        // ikinci maç: el ortasında kopma
        await Oda(); D("ikinci maç açıldı", await Bekle(() => v.M.Hal == AkisHali.Oyun && ub.M.Hal == AkisHali.Oyun, 25000), v.M.Hal); await Bekle(() => a.Mac.Arena.Faz == "oyna", 30000); long no = a.Mac.Baslangic.MacNo; int kn = v.kurulan, tur = a.Mac.Arena.Tur; MacBaslangic dn = null; Action<MacBaslangic> dinle = x => dn = x; a.Mac.GeriDonuldu += dinle; hat.Kopar();
        D("kopunca aynı maça, sahne yeniden kurulmadan döndü", await Bekle(() => dn != null, 15000) && dn.MacNo == no && v.kurulan == kn && v.M.Hal == AkisHali.Oyun, dn?.MacNo); D("dönüşte el ve faz geldi", await Bekle(() => a.Mac.Arena.Tur >= tur && a.Mac.Arena.Faz.Length > 0, 5000), a.Mac.Arena.Tur + " " + a.Mac.Arena.Faz); a.Mac.GeriDonuldu -= dinle; v.M.LobiyeDon(null); ub.M.LobiyeDon(null); D("maçtan çıkıp lobiye", v.M.Hal == AkisHali.Lobi); await Uyu(700);
    }

    static async Task Sunucuyla(string ambar)
    {
        bolum = "akış/ "; var kasa = new BellekDepo(); var hat = new Vekil(int.Parse(kapi)); var a = Yeni(kasa, "A", hat.Kapi); var u = new SinamaAkisi(a, kok); U.Add(u); u.M.HazirlikBitti(); await Uyu(60); D("giriş ekranı", u.Y.Bul<AcilisEkrani>() != null);
        string ad = "akis" + DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() % 100000000; await Bekle(() => u.Metin().Contains("Kayıt Ol")); Dokun.Tikla(u.Y, "Kayıt Ol"); await Uyu(60); Dokun.Yaz(u.Y, "ad", ad); Dokun.Yaz(u.Y, "sifre", "sifre123"); Dokun.Yaz(u.Y, "sifre2", "sifre123"); Dokun.Tikla(u.Y, "kosul"); await Uyu(60); Dokun.Tikla(u.Y, "gonder");
        D("kayıt olundu, lobi açıldı", await Bekle(() => u.M.Hal == AkisHali.Lobi && u.Y.Bul<LobiEkrani>() != null && a.Baglanti.Bagli, 12000), u.M.Hal + " " + u.Metin()); await Bekle(() => a.Hesap.Bilgi != null && a.Hesap.Bilgi.Gid.Length == 9); D("giriş ekranı kapandı", await Bekle(() => u.Y.Bul<AcilisEkrani>() == null, 2000));
        a.Lobi.SecimYaz(new KisiSecimi { Ad = ad, Karakter = "Can", Silah = "M416" }); var A = u.Kukla = Bagla(a); A.Gid = a.Hesap.Bilgi.Gid; var B = await Kisi("Rakip"); var ub = new SinamaAkisi(B.C, kok) { Kukla = B }; U.Add(ub); ub.M.HazirlikBitti(); ub.O.Girildi(); await Uyu(100); D("rakip lobide", ub.M.Hal == AkisHali.Lobi, ub.M.Hal);

        // lobiden eşleşme düğmesinin yaptığı istek, iki kişi özel odada karşı takımda
        for (int tur = 1; tur <= 2; tur++)
        {
            bolum = "maç " + tur + "/ "; A.Sonuc = null; B.Sonuc = null; if (a.OzelOda.Oda != null) await Kod(a.OzelOda.Ayril()); if (B.C.OzelOda.Oda != null) await Kod(B.C.OzelOda.Ayril()); await a.OzelOda.Kur("ambar", "manga", false, ""); await B.C.OzelOda.Gir(a.OzelOda.Oda.No, ""); await B.C.OzelOda.YerDegistir(1, 0); await Bekle(() => a.OzelOda.Oda.Oyuncular.Length == 2); await a.OzelOda.Baslat();
            D("iki istemci de yükleme ekranında", await Bekle(() => u.M.Hal == AkisHali.Yukleme && ub.M.Hal == AkisHali.Yukleme || u.M.Hal == AkisHali.Oyun, 20000), u.M.Hal + " " + ub.M.Hal); D("oyun başladı", await Bekle(() => u.M.Hal == AkisHali.Oyun && ub.M.Hal == AkisHali.Oyun), u.M.Hal); D("lobi ekranı kapalı", u.Y.Bul<LobiEkrani>() == null); D("sürdürülecek maç saklandı", u.KayitliMac == a.Mac.Baslangic.MacNo);
            D("çatışma başladı", await Bekle(() => a.Mac.Arena.Faz == "oyna", 25000), a.Mac.Arena.Faz); if (tur == 2) break; await Bitir(A, B); D("sonuç geldi", A.Sonuc != null && await Bekle(() => B.Sonuc != null), Skor(a)); D("sonuç gelince akış kendiliğinden lobiye atlamaz", u.M.Hal == AkisHali.Oyun, u.M.Hal);
            u.M.LobiyeDon(null); ub.M.LobiyeDon(null); D("sonuçtan lobiye", u.M.Hal == AkisHali.Lobi && u.Y.Bul<LobiEkrani>() != null && a.Mac.Durum == MacDurumu.Yok && u.KayitliMac == 0); D("sunucu da lobide görüyor", await Bekle(() => !a.Lobi.Macta, 5000)); await Uyu(500);
        }
        bolum = "kopma/ "; long no = a.Mac.Baslangic.MacNo; MacBaslangic dn = null; a.Mac.GeriDonuldu += b => dn = b; int kn = u.kurulan; hat.Kopar(); D("hat koptu", await Bekle(() => !a.Baglanti.Bagli, 4000)); D("kendiliğinden aynı maça döndü", await Bekle(() => dn != null, 15000) && dn.MacNo == no, dn?.MacNo); D("sahne yeniden kurulmadı, oyun sürüyor", u.M.Hal == AkisHali.Oyun && u.kurulan == kn && a.Mac.Acik);
        long gk = a.Mac.GidenKonum; await Uyu(700); D("konum göndermeyi sürdürüyor", a.Mac.GidenKonum > gk);

        bolum = "yeniden açılış/ "; long kayit = u.KayitliMac; u.kapandi = true; U.Remove(u); oyuncular.Remove(A); hepsi.Remove(a); a.Dispose(); await Uyu(600); var a2 = Yeni(kasa, "A2", hat.Kapi); var v = new SinamaAkisi(a2, kok) { KayitliMac = kayit }; v.Kukla = Bagla(a2); U.Add(v); v.M.HazirlikBitti();
        D("oturum sorulmadan sürdü, süren maça dönüldü", await Bekle(() => v.M.Hal == AkisHali.Oyun, 20000) && v.iz.Contains("don") && a2.Mac.Baslangic.MacNo == no, v.M.Hal + " " + string.Join(",", v.iz)); D("dönüşte yeri ve canı geldi", a2.Mac.Baslangic?.Donus != null, a2.Mac.Baslangic?.Donus?.Konum); D("oturum açık sayılıyor", await Bekle(() => v.M.Oturum, 5000));
        v.M.LobiyeDon(null); D("maçtan çıkıp lobiye", v.M.Hal == AkisHali.Lobi && v.Y.Bul<LobiEkrani>() != null); await Uyu(700);

        await KumKale(v, a2, ub, B, hat);

        // büyük harita: eşleşmeden doğrudan
        bolum = "büyük harita/ "; a2.Lobi.Harita = "canakkale"; a2.Lobi.Mod = "tekli"; double t0 = AgSaat.Ms; await a2.Eslesme.Ara(true); D("Çanakkale maçı başladı", await Bekle(() => v.M.Hal == AkisHali.Oyun, 25000) && a2.Mac.Baslangic.Harita == "canakkale", v.M.Hal + " " + ((AgSaat.Ms - t0) / 1000).ToString("0.0") + " sn, " + a2.Mac.Baslangic?.Kisiler.Count + " kişi");
        haritaVeri = Path.Combine(kok, "Assets/SonCephe/Art/Web/Veri/harita_canakkale.bytes"); if (File.Exists(haritaVeri) && a2.Mac.Baslangic != null)
        {
            var p = new HaritaPaketi(File.ReadAllBytes(haritaVeri)); var c = new HaritaCarpisma(p); var g = GanimetKurucu.Al(p, c, a2.Mac.Baslangic.Tohum); var s = await Denetim.Mac("yagma", a2.Mac.Baslangic.MacNo); var L = s["L"]; int n = 0, fark = 0; string ilk = ""; var bz = new Dictionary<string, GanimetEsyasi>(); foreach (var e in g) bz[e.Id] = e; int alinan = 0; foreach (var e in s["al"]) if (e.Metin()[0] == 'g') alinan++;
            foreach (var e in L) { n++; if (!bz.TryGetValue(e["id"].Metin(), out var q) || q.Tur != e["t"].Metin() || q.Adet != Math.Max(1, e["n"].Tam()) || Math.Abs(q.X - e["x"].Sayi()) > .001 || Math.Abs(q.Y - e["y"].Sayi()) > .001 || Math.Abs(q.Z - e["z"].Sayi()) > .001) { if (fark++ == 0) ilk = e["id"].Metin() + " " + e["t"].Metin(); } } D("yerdeki eşyalar sunucuyla aynı (" + n + ")", n > 50 && fark == 0 && bz.Count == n + alinan, "bizde " + bz.Count + ", sunucuda " + n + ", fark " + fark + " " + ilk);
        }
        _ = a2.Cikis(); D("çıkış: giriş ekranı", await Bekle(() => v.M.Hal == AkisHali.Kapi && v.Y.Bul<AcilisEkrani>() != null, 6000), v.M.Hal);
    }
}
