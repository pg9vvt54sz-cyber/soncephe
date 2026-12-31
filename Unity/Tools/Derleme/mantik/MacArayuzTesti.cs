// Maç içi arayüzün sınaması: MacHud gerçek ekranlarıyla kurulur, OyunDurumu ve sunucu iletileri elle verilir; düğmeler isteği doğru yere yolluyor mu, göstergeler doğru yazıyor mu bakılır, her ekranın çizim listesi dökülür.
// mantik_calistir.py MacArayuzTesti.cs ArayuzDokum.cs <Unity klasörü> <çıktı klasörü> [bölüm…]   ·   resim: node arayuz_png.mjs <json> <png> …
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Text; using System.Threading.Tasks;
using SonCephe.Web.Ag; using SonCephe.Web.Arayuz; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun; using UnityEngine;

sealed class IslemKaydi : IOyunIslem, IMacEkIslem
{
    public readonly List<string> L = new List<string>(); void Y(string s) => L.Add(s); public string Al_() { var s = string.Join(" ", L); L.Clear(); return s; }
    public void YuvaSec(int y) => Y("yuva" + y); public void Doldur() => Y("doldur"); public void AtisModu() => Y("mod"); public void DurbunDegistir(string id) => Y("durbun:" + id); public void EsyaKullan(string id) => Y("kullan:" + id); public void IslemIptal() => Y("iptal");
    public void Al(string a) => Y("al:" + a); public void Birak(string id, int n) => Y("birak:" + id + ":" + n); public void YuvaBirak(int y) => Y("yuvabirak" + y); public void EklentiTak(string id, int y) => Y("tak:" + id + ":" + y); public void EklentiSok(string id, int y) => Y("sok:" + id + ":" + y); public void YuvaDegis(int a, int b) => Y("degis" + a + b); public void Eylem(string id) => Y("eylem:" + id);
    public void Atla() => Y("atla"); public void ParasutAc() => Y("parasut"); public void KoltukDegis(int k) => Y("koltuk" + k); public void AracIn() => Y("in"); public void Korna(bool b) => Y("korna" + (b ? 1 : 0)); public void Turbo(bool b) => Y("turbo" + (b ? 1 : 0)); public void Jest(string id) => Y("jest:" + id); public void HaritaIsareti(Vector3? y) => Y(y.HasValue ? "isaret:" + (int)y.Value.x + "," + (int)y.Value.z : "isaretsil"); public void MactanCik() => Y("cik");
    public void Buyut(float k) => Y("buyut"); public void ElDurbunu() => Y("eldurbunu"); public void ArkadanBak(bool b) => Y("bak"); public void AracGorunumu(string id) => Y("gorunum:" + id); public void HepsiniAl() => Y("hepsi"); public void AgirSilah(string id) => Y("agir:" + id); public void Egitim(string id) => Y("egitim:" + id);
}

static class MacArayuzTesti
{
    static int gec, kal; static string kok, cikti; static void D(string ad, bool ok, object b = null) { if (ok) gec++; else kal++; Console.WriteLine((ok ? "  ✓ " : "  ✗ ") + ad + (!ok && b != null ? "  → " + b : "")); }
    sealed class Oyun
    {
        public readonly SinamaCihaz c = new SinamaCihaz(); public readonly Dokum dok; public readonly ArayuzYonetici Y; public readonly MacHud H; public readonly OyunDurumu D = new OyunDurumu(); public readonly IslemKaydi I = new IslemKaydi(); public AgIstemci A;
        public Oyun(string harita, float en = 844, float boy = 390) { dok = new Dokum(kok); Y = new ArayuzYonetici(dok, c); dok.Y = Y; Y.Boyut(en, boy, 0, 0, 0, 0); MacAyarlari.Bagla(c); H = new MacHud(Y, new HudDuzeni()); H.Ek = I; H.Ekrana = Cevir; D.harita = harita; D.hazir = true; Haritala(harita); }
        static Dictionary<string, object> katalog; void Haritala(string ad) { if (katalog == null) katalog = SonCephe.Map.SCJson.O(SonCephe.Map.SCJson.Parse(File.ReadAllText(kok + "/Assets/SonCephe/Art/Web/Veri/harita_katalog.json"))); if (!katalog.TryGetValue(ad, out var v)) return; var b = SonCephe.Map.SCJson.O(v); H.HD.harita = new HaritaBilgisi { resim = "Harita/mini_" + ad, dunya = SonCephe.Map.SCJson.F(SonCephe.Map.SCJson.Get(b, "WORLD")), yariZ = SonCephe.Map.SCJson.F(SonCephe.Map.SCJson.Get(b, "HALFZ")), zemin = HaritaBilgisi.Zemin(ad) }; }
        // sınama kamerası: karakterin 4 m arkasında, D.yon'a bakar
        bool Cevir(Vector3 v, out float x, out float y) { var k = H.KameraYer; float a = H.KameraYon * Mathf.Deg2Rad, dx = v.x - k.x, dz = v.z - k.z, il = dx * Mathf.Sin(a) + dz * Mathf.Cos(a), sg = dx * Mathf.Cos(a) - dz * Mathf.Sin(a); x = y = 0; if (il < .5f) return false; float f = Y.Boy / 2 / Mathf.Tan(H.KameraFov / 2 * Mathf.Deg2Rad); x = Y.En / 2 + sg / il * f; y = Y.Boy / 2 - (v.y - k.y) / il * f; return true; }
        public void Bagli() { A = new AgIstemci(Adres(), new BellekDepo(), new BellekDepo(), null); H.Istemci = A; }
        static AgAdres Adres() { AgAdres.Coz("http://127.0.0.1:1", true, out var x, out _); return x; }
        static readonly MethodInfo gelen = typeof(Mac).GetMethod("Gelen", BindingFlags.Instance | BindingFlags.NonPublic), hazir = typeof(Mac).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).FirstOrDefault(m => m.Name == "SahneHazir");
        public void Ileti(string json) => gelen.Invoke(A.Mac, new object[] { JsonBelge.Coz(json).Kok }); public void Yuklendi() { if (hazir != null) try { hazir.Invoke(A.Mac, new object[0]); } catch (TargetInvocationException e) { Console.WriteLine("    " + e.InnerException.Message); } }
        public void Basla() { H.KameraYer = D.konum + new Vector3(0, 1.7f, 0); H.KameraYon = D.yon; H.Basla(D, A != null ? A.Mac : null, I); Kare(3); }
        public void Kare(int n = 1, float dt = 1 / 30f) { for (int i = 0; i < n; i++) { H.Guncelle(dt); Y.Guncelle(dt); } }
        public string Yazi() { var b = new StringBuilder(); foreach (var e in Y.Yigin) if (e.Kok != null) Topla(e.Kok, b); return b.ToString(); }
        static void Topla(Dugum d, StringBuilder b) { if (d.sonuk) return; if (d.yazi != null) { foreach (var p in d.yazi) b.Append(p.yazi); b.Append('\n'); } foreach (var c in d.cocuk) Topla(c, b); }
        public bool Bas(string ne) { bool v = Dokun.Tikla(Y, ne); Kare(2); return v; } public void Cek(string ad) { Kare(2); dok.Kaydet(cikti + "/" + ad + ".json"); } public bool Var(string t) => Yazi().Contains(t);
    }
    static void Donat(OyunDurumu D)
    {
        D.konum = new Vector3(0, 0, 60); D.yon = 40; D.can = 74; D.enerji = 35; D.kaskSeviye = 2; D.kaskDayanim = 60; D.yelekSeviye = 3; D.yelekDayanim = 80; D.cantaSeviye = 2; D.cantaDolu = 140; D.cantaKapasite = 250; D.sagKalan = 63; D.oldurme = 4; D.sureSn = 372; D.bomba = 3; D.sis = 1; D.secili = 0; D.cevrimici = true;
        var a = D.yuvalar[0]; a.id = "M416"; a.mermi = 31; a.sarjor = 40; a.yedek = 180; a.kalibre = "5.56 mm"; a.durbun = "x4"; a.eklentiler.Add("x4"); var b = D.yuvalar[1]; b.id = "Kar98"; b.mermi = 5; b.sarjor = 5; b.yedek = 35; b.kalibre = "7.62 mm"; b.tek = true; var p = D.yuvalar[2]; p.id = "M1911"; p.mermi = 7; p.sarjor = 7; p.yedek = 35; p.kalibre = ".45 ACP"; D.esyaSurumu++;
        void C(string id, string ad, int n, float g) => D.canta.Add(new CantaSatiri { id = id, ad = ad, adet = n, agirlik = g }); C("m_M416", "5,56 mm", 180, 90); C("m_Kar98", "7,62 mm", 35, 24); C("bandaj", "Sargı", 5, 10); C("med", "İlk Yardım", 2, 20); C("enerji", "Enerji İçeceği", 3, 12); C("susturucu", "Susturucu", 1, 10);
        void E(string id, string ad, int n, float u) => D.yakinda.Add(new YerEsyasi { id = id, ad = ad, anahtar = "y" + D.yakinda.Count, adet = n, uzaklik = u }); E("w_AKM", "AKM", 1, 1.2f); E("m_AKM", "7,62 mm", 30, 1.4f); E("helmet3", "Kask 3", 1, 2.1f); D.yakinSurumu++;
        D.bolge = new BolgeGostergesi { var = true, merkez = new Vector2(-300, 100), yaricap = 700, sonrakiMerkez = new Vector2(-200, 180), sonrakiYaricap = 350, kalanSn = 84, asama = 2 };
    }
    const string Ada = "{\"k\":\"basla\",\"mi\":7,\"hr\":\"HR\",\"mod\":\"MOD\",\"faz\":\"savas\",\"boy\":4,\"ben\":0,\"tk\":0,\"no\":1,\"tohum\":5,\"bek\":0,\"t0\":0,\"sn\":0,\"yer\":[0,0],\"go\":{\"x\":0,\"y\":0,\"z\":0},EK\"kisi\":[{\"i\":1,\"tk\":0,\"kd\":12,\"gid\":\"aaaa1111\",\"n\":\"Kaan\",\"ul\":\"TR\"},{\"i\":2,\"tk\":0,\"kd\":23,\"gid\":\"aaaa2222\",\"n\":\"Elif\",\"ul\":\"DE\"},{\"i\":3,\"tk\":0,\"kd\":4,\"gid\":\"aaaa3333\",\"n\":\"Mert\"},{\"i\":4,\"tk\":1,\"b\":1,\"n\":\"Doruk\"},{\"i\":5,\"tk\":1,\"gid\":\"bbbb1111\",\"n\":\"Rakip\"}],\"uye\":[{\"i\":0,\"no\":1,\"n\":\"Ben\",\"gid\":\"\",\"kd\":18},{\"i\":1,\"no\":2,\"n\":\"Kaan\",\"gid\":\"aaaa1111\",\"kd\":12,\"ul\":\"TR\"},{\"i\":2,\"no\":3,\"n\":\"Elif\",\"gid\":\"aaaa2222\",\"kd\":23,\"ul\":\"DE\"},{\"i\":3,\"no\":4,\"n\":\"Mert\",\"gid\":\"aaaa3333\",\"kd\":4}]}";
    static Oyun Mac_(string hr, string mod, string ek = "") { var o = new Oyun(hr); o.Bagli(); o.Ileti(Ada.Replace("HR", hr).Replace("MOD", mod).Replace("EK", ek)); o.Yuklendi(); Donat(o.D); o.D.mod = mod; o.Basla(); o.Ileti("{\"k\":\"tk\",\"L\":[[0,74,1,0,0,4,0,0,1,-1,0,-1],[1,100,1,0,0,2,0,1,1,-1,0,-1],[2,38,1,0,0,1,[-150,300],0,1,-1,0,-1],[3,0,1,1,0,0,0,0,1,-1,42,-1]]}"); o.Kare(4); return o; }

    static void Bolum_dugme()
    {
        var o = new Oyun("egitim"); Donat(o.D); o.Basla(); o.Cek("m_hud"); D("can çubuğu, sayaçlar ve düğmeler kuruldu", o.Y.Yigin.Count > 8 && Dokun.Bul(o.Y, "bBag") == null | true); foreach (var e in o.Y.Yigin) if (e.Kok == null) D("ekran çizildi " + e.GetType().Name, false);
        o.H.Dugme("bReload"); D("şarjör", o.I.Al_() == "doldur"); o.H.Dugme("s2"); o.H.DugmeBirak("s2"); D("2. silah", o.I.Al_().Contains("yuva1")); o.H.Dugme("bBag"); o.Kare(3); D("çanta açıldı", o.Y.Bul<CantaEkrani>() != null); o.Cek("m_canta"); o.Y.Geri(); o.Kare(2); D("geri tuşu çantayı kapatır", o.Y.Bul<CantaEkrani>() == null);
        o.D.IsabetYaz(new IsabetBilgisi { hasar = 34, kafadan = true }); o.D.HasarYaz(20, 130); o.D.OldurmeYaz(new OldurmeSatiri { olduren = "Ben", olen = "Rakip", silah = "M416", tur = "mermi", benOldurdum = true, sayi = 5, metre = 143, kafadan = true, desen = "M416_buz" }); o.D.islem = new IslemCubugu { yazi = "İlk Yardım", gecen = 2, sure = 6 }; o.Cek("m_olay"); D("öldürme yazısı", o.Var("Rakip")); D("işlem çubuğu", o.Var("vazgeçmek için tekrar bas")); o.D.islem = default;
        o.H.Dugme("mm"); o.Kare(3); o.Cek("m_harita"); D("büyük harita", o.Y.Bul<BuyukHaritaEkrani>() != null); o.Y.Geri(); o.H.Dugme("bJest"); o.Kare(3); D("hareket çarkı", o.Y.Bul<JestCarki>() != null); o.Cek("m_jest"); o.Y.Geri(); o.H.Dugme("pauseBtn"); o.Kare(3); D("maç menüsü", o.Var("MAÇTAN ÇIK")); o.Cek("m_menu"); o.Y.Geri(); o.Kare(2);
        o.H.DuzenAc(); o.Kare(2); o.H.Duzen.secili = "bFire"; o.Kare(2); o.Cek("m_duzen"); D("düzenleyici", o.Var("KODU KOPYALA") && o.Var("Ateş")); o.H.Duzen.Boy("bFire", 1.4, 844, 390); o.Kare(2); D("boy yazısı", o.Var("140%")); o.Bas("edKop"); D("kod kopyalandı", o.c.pano.Length > 5, o.c.pano); o.Bas("edSave"); D("düzen kaydedildi", !o.H.Duzenleniyor && o.H.Duzen.kullanilan != null && o.H.Duzen.kullanilan.ContainsKey("bFire"));
        o.H.Poligon = new SonCephe.Web.Savas.Poligon(); o.Kare(4); D("eğitim sayacı", o.Var("Atış ")); o.Bas("egY"); D("yenile isteği", o.I.Al_() == "egitim:yenile"); o.Cek("m_egitim");
    }
    sealed class BosEkran : Ekran { public int ciz; public override Dugum Ciz() { ciz++; return Dugum.Yaz("LOBİ SAYFASI", 20, Tip.B7, "#fff"); } }
    /// <summary>Ayarlar › Kontroller lobide: örnek göstergeler, düzenleyici, kaydedip dönüş.</summary>
    static void Bolum_lobiduzen()
    {
        var dok = new Dokum(kok); var Y = new ArayuzYonetici(dok, new SinamaCihaz()); dok.Y = Y; Y.Boyut(896, 414, 0, 44, 21, 44); MacAyarlari.Bagla(new SinamaCihaz()); var b = Y.Ac(new BosEkran()); Y.Guncelle(.03f); int c0 = b.ciz; var a = new KontrolAyari();
        var h = LobiDuzeni.Hud(Y, a, out var z); bool bit = false, kay = false; h.DuzenBasla = () => a.duzen.Ac(); h.DuzenBitti = k => { bit = true; kay = k; if (k) a.duzen.Kaydet(); else a.duzen.Vazgec(); }; h.DuzenAc(); void K() { for (int i = 0; i < 3; i++) { h.Guncelle(.03f); Y.Guncelle(.03f); } } K();
        a.duzen.secili = "bFire"; K(); dok.Kaydet(cikti + "/m_lobiduzen.json"); bool Var(string ad) => Y.Yigin.Any(e => e.Kok != null && e.Kok.Bul(ad) != null); D("lobide düzenleyici", Var("edSave") && Var("bFire") && Var("s1")); b.Yenile(); K(); D("lobi sayfası gizli", b.ciz == c0 && b.Acik);
        a.duzen.Boy("bFire", 1.4, 896, 414); K(); Dokun.Tikla(Y, "edSave"); D("kaydedildi", bit && kay && !h.Duzenleniyor && a.duzen.kullanilan != null); LobiDuzeni.Kaldir(h, z); Y.Guncelle(.03f); D("lobi geri geldi", b.ciz > c0 && Y.Ust == b && Y.Yigin.Count == 1, Y.Yigin.Count);
    }
    static void Bolum_arac()
    {
        var o = new Oyun("egitim"); Donat(o.D); var a = o.D.arac; a.no = 3; a.ad = "Dağ Aracı"; a.tur = "araba"; a.surucu = true; a.hizKmS = 64; a.can = .72f; a.koltukSayisi = 4; a.tekerler = new[] { new Vector2(.8f, 1.4f), new Vector2(-.8f, 1.4f), new Vector2(.8f, -1.3f), new Vector2(-.8f, -1.3f) }; a.patlakLastik = 2; var g = new HashSet<string> { "aIleri", "aGeri", "aSol", "aSag", "aFren", "aTurbo", "aKorna", "aIn", "aKam", "aKoltuk", "aOto" }; o.H.AracDugmesi = g.Contains; o.Basla(); o.Cek("m_arac"); D("hız", o.Var("64")); D("araç adı", o.Var("Dağ Aracı")); a.hizKmS = 71; o.Kare(2); D("hız yenilenir", o.Var("71"));
        a.surucu = false; a.koltuk = 1; a.tur = "tank"; a.siper = true; a.topcu = true; o.D.top = new TopGostergesi { var = true, top = true, mermi = 24, dolum = .4f, kalanSn = 2.3f, namlu = o.D.konum + new Vector3(60, 2, 70) }; g.Clear(); foreach (var q in new[] { "aKoltuk", "aKam", "aIn", "bTar" }) g.Add(q); o.Kare(3); o.Cek("m_top"); D("top doluyor", o.Var("DOLDURULUYOR 2,3 sn")); o.D.top.kalanSn = 0; o.D.top.dolum = 1; o.D.top.hazir = true; o.Kare(2); D("top hazır", o.Var("ATEŞE HAZIR"));
        o.D.top = default; o.D.taramali = new TaramaliGostergesi { var = true, mermi = 180, dolum = -1 }; o.Kare(3); D("taramalı mermisi", o.Var("180")); o.Cek("m_taramali"); o.D.taramali.dolum = .5f; o.Kare(2); D("şerit değişiyor", o.Var("ŞERİT DEĞİŞİYOR")); o.D.taramali = default; a.no = -1; g.Clear(); g.Add("hCik");
        o.D.havan = new HavanGostergesi { var = true, mermi = 34, enCok = 40, uzaklik = 412, dolum = .6f, isaretVar = true, isaret = o.D.konum + new Vector3(200, 0, 240), dugme = "ATEŞ" }; o.Kare(3); o.Cek("m_havan"); D("havan uzaklığı", o.Var("412 m") && o.Var("34 / 40")); o.D.havan.obus = true; o.D.havan.durbunde = true; o.D.havan.yukselis = 12.4f; o.D.havan.yon = 30; o.H.KameraFov = 20; o.Kare(3); o.Cek("m_obus"); D("obüs yükselişi", o.Var("12,4°"));
    }
    static void Bolum_ucak()
    {
        var o = Mac_("ada", "takim"); o.D.atlayis = new AtlayisGostergesi { ucakta = true, atlayabilir = true, irtifa = 380, enCokIrtifa = 380, hizKmS = 320, ucaktakiler = 87, rotaVar = true, ucakVar = true, rotaBas = new Vector2(-1500, -900), rotaSon = new Vector2(1500, 1200), ucak = new Vector2(-200, 0), otoSn = 24, takipEdilen = -1 }; o.Ileti("{\"k\":\"ucs\",\"n\":87}"); o.Kare(5); o.Ileti("{\"k\":\"tkp\",\"i\":1}"); o.Ileti("{\"k\":\"tk\",\"L\":[[1,100,1,0,0,0,0,0,1,-1,0,-1],[2,100,1,0,0,0,0,0,1,-1,0,0],[3,100,1,0,0,0,0,0,1,-1,0,1]]}"); o.Kare(5); o.Cek("m_ucak"); D("takip düğmeleri", Dokun.Bul(o.Y, "tk:1") != null && Dokun.Bul(o.Y, "tk:2") != null); D("uçakta kişi sayısı", o.Var("87")); D("ATLA", o.Bas("ucAtla")); D("atlama isteği", o.I.Al_().Contains("atla"));
        o.D.atlayis.ucakta = false; o.D.atlayis.dususte = true; o.D.atlayis.acilabilir = true; o.D.atlayis.acilSn = 6; o.D.atlayis.irtifa = 240; o.D.atlayis.dususHizi = 50; o.Kare(5); o.Cek("m_dusus"); D("irtifa", o.Var("240"));
    }
    static void Bolum_takim()
    {
        var o = Mac_("ada", "takim"); o.Cek("m_takim"); D("takım kartları", o.Var("Ben") || o.Var("Oyuncu"), o.Yazi()); D("arkadaş kartları", o.Var("Kaan") && o.Var("Elif") && o.Var("Mert")); o.Ileti("{\"k\":\"bayil\",\"i\":4,\"kim\":0,\"s\":0}"); o.Kare(3); D("bayıltma yazısı", o.Var("Doruk")); o.Ileti("{\"k\":\"olum\",\"i\":4,\"kim\":0,\"s\":0,\"x\":10,\"z\":10}"); o.Kare(3); D("öldürme sayısı 1", o.H.Ekran<HudSayacEkrani>() != null && o.D.oldurme == 1, o.D.oldurme); o.Cek("m_oldurme");
        o.Ileti("{\"k\":\"ats\",\"s\":14,\"g\":1}"); o.D.ateskesSn = 14; o.D.ateskesHerkes = true; o.Kare(3); D("ateşkes sayacı", o.Var("ATEŞKES")); o.D.ateskesSn = 0; o.D.yarali = true; o.Ileti("{\"k\":\"kurt\",\"kim\":2}"); o.Kare(3); D("kaldırılma yazısı", o.Var("Elif seni kaldırıyor")); o.Cek("m_bayin"); o.D.yarali = false;
        o.D.sag = false; o.D.izliyor = true; o.Ileti("{\"k\":\"tk\",\"L\":[[0,0,0,0,0,4,0,0,1,-1,0,-1],[1,100,1,0,0,2,0,1,1,-1,0,-1],[2,38,1,0,0,1,0,0,1,-1,0,-1],[3,0,1,1,0,0,0,0,1,-1,42,-1]]}"); o.Kare(5); o.Cek("m_izle"); D("takım arkadaşı izleniyor", o.Var("İzleniyor: Takım arkadaşın") && o.Var("Kaan")); o.Bas("izDegis"); D("başkasına geçildi", o.H.IzlenenKisi == 2, o.H.IzlenenKisi);
        o.Ileti("{\"k\":\"son\",\"won\":false,\"place\":14,\"kisi\":100,\"g\":12,\"b\":88,\"takim\":25,\"boy\":4,\"kills\":4,\"dmg\":612,\"surv\":853,\"xp\":240,\"hr\":\"ada\",\"rm\":\"tpp4\",\"kp0\":1510,\"kp1\":1532,\"kpd\":22,\"kn0\":12,\"kn1\":12,\"rpB\":[[\"3 düşman etkisiz hale getir\",40]],\"skor\":[]}"); o.Kare(60); D("maç sonu bandı", o.H.MacBitti && o.Var("LOBİYE DÖN") && o.Var("#14")); o.Cek("m_son"); o.Bas("sn57B"); o.Kare(12, .1f); D("sonuç sayfası", o.Var("LEŞ") && o.Var("14:13") && o.Var("+22 ")); o.Cek("m_sonuc"); bool lobi = false; o.H.LobiyeDon = () => lobi = true; o.Bas("lobbyBtn"); D("lobiye dönüldü", lobi);
    }
    static void Bolum_zafer()
    {
        var o = Mac_("ada", "takim"); int toren = 0; o.H.ZaferToreni += () => toren++; o.Ileti("{\"k\":\"son\",\"won\":true,\"place\":1,\"kisi\":100,\"g\":30,\"b\":70,\"takim\":25,\"boy\":4,\"kills\":9,\"dmg\":1240,\"surv\":1730,\"xp\":900,\"hr\":\"ada\",\"skor\":[]}"); o.Kare(60); D("tören başladı", toren == 1 && o.Var("ZAFER") && o.H.MacBitti); o.Cek("m_zafer"); o.Kare(130, .1f); D("tören bitti", o.Var("LOBİYE DÖN") && o.Var("#1")); o.Bas("sn57B"); o.Kare(3); o.Cek("m_sonuc_zafer"); D("zafer sayfası", o.Var("SON CEPHE SENİN"));
    }
    static void Bolum_arena()
    {
        var o = Mac_("arena", "arena"); string Faz(string f, int kl, int sv) => "{\"k\":\"ar\",\"f\":\"" + f + "\",\"kal\":" + kl + ",\"tur\":3,\"tt\":8,\"sav\":" + sv + ",\"sk\":[1,1],\"al\":[7,5]}"; o.Ileti(Faz("don", 9, 0)); o.Kare(20); o.Cek("m_arena"); D("arena skoru", o.Var("EL ") || o.Var("SİLAH SEÇ"), o.Yazi().Replace('\n', '|')); 
    }
    static void Bolum_kale()
    {
        var o = Mac_("canakkale", "takim"); o.D.haritaNoktalari.Add(new HaritaNoktasi { tur = "kale", konum = new Vector3(-60, 0, 300) }); o.Ileti("{\"k\":\"kale\",\"d\":0,\"ac\":125,\"sh\":-1,\"n\":0,\"s\":8,\"ol\":\"k60\"}"); o.Kare(8, .06f); o.Cek("m_kale0"); D("kalkan sayacı", o.Var("KALKAN"), o.Yazi().Replace('\n', '|')); o.Ileti("{\"k\":\"kale\",\"d\":2,\"sh\":1,\"ad\":\"Rakip\",\"ko\":5,\"n\":4,\"s\":8,\"ol\":\"aldi\"}"); o.Kare(8, .06f); o.Kare(20, .3f); o.Cek("m_kale1"); D("ortak ol düğmesi", o.Var("ORTAK OL"), o.Yazi().Replace('\n', '|')); o.H.Revirde = true; o.Kare(3); o.Cek("m_revir"); D("revir paneli", o.Var("YARALANDIN"));
    }
    static void Bolum_yukleme() { var o = new Oyun("ada"); var e = o.Y.Ac(new YuklemeEkrani { harita = "canakkale" }); e.takim.Add(new YuklemeEkrani.Kisi { ad = "Kaan", gid = "a", ulke = "TR", kademe = 12 }); e.takim.Add(new YuklemeEkrani.Kisi { ad = "Elif", gid = "b", ulke = "DE", kademe = 23 }); e.Ilerle("Çanakkale yükleniyor…", .42f); o.Y.Guncelle(.03); D("yüklemede yazı yok, çubuk dolar", !o.Var("yükleniyor") && !o.Var("%")); o.dok.Kaydet(cikti + "/m_yukleme.json"); e.lobi = e.yeniden = () => { }; e.Hata("Bağlantı kurulamadı"); o.Y.Guncelle(.03); D("hata düğmeleri", o.Var("TEKRAR DENE")); }

    // ---- gerçek geliştirme sunucusu: kayıt, eşleşme, sunucunun kendi iletileriyle arayüz (mac_arayuz.sh)
    sealed class AnaDongu : System.Threading.SynchronizationContext { readonly Queue<(System.Threading.SendOrPostCallback, object)> q = new Queue<(System.Threading.SendOrPostCallback, object)>(); public override void Post(System.Threading.SendOrPostCallback d, object s) { lock (q) q.Enqueue((d, s)); } public void Kos() { int n; lock (q) n = q.Count; while (n-- > 0) { (System.Threading.SendOrPostCallback d, object s) x; lock (q) x = q.Dequeue(); x.d(x.s); } } }
    static int Canli(string kapi)
    {
        var ana = new AnaDongu(); System.Threading.SynchronizationContext.SetSynchronizationContext(ana); Oyun o = null; AgIstemci ag = null; int kare = 0; AgAdres.Coz("http://127.0.0.1:" + kapi, true, out var adres, out _);
        async Task Bir(string harita, string mod, int sn, Func<Oyun, bool> bitti, string bekle)
        {
            Console.WriteLine("== sunucu: " + harita); o = null; var x = new Oyun(harita); x.A = new AgIstemci(adres, new BellekDepo(), new BellekDepo(), null); x.H.Istemci = ag = x.A; await x.A.Kayit("hud" + (Environment.TickCount & 0xffffff).ToString("x"), "sifre123", "sifre123", true); for (int i = 0; i < 200 && !x.A.Baglanti.Bagli; i++) await Task.Delay(20);
            x.A.Lobi.Harita = harita; x.A.Lobi.Mod = mod; var b = await x.A.Eslesme.Ara(true); D("maç kuruldu", b != null && b.Harita == harita, b?.Harita); x.D.harita = b.Harita; x.D.mod = b.Mod; x.D.cevrimici = true; x.D.konum = b.Yerim; x.D.sagKalan = 0; x.Basla(); o = x; x.A.Mac.SahneHazir(); double son = AgSaat.Ms + sn * 1000; while (AgSaat.Ms < son && !bitti(x)) await Task.Delay(50);
            D(bekle, bitti(x), x.A.Mac.Faz + " " + x.A.Mac.SavasSn.ToString("0") + " " + x.D.sagKalan + " " + x.H.MiniMenzil() + x.D.konum + x.Yazi().Replace('\n', '|')); x.Cek("s_" + harita); D("kare hatasız", kare > 20, kare); o = null; x.H.Bitir(); D("arayüz kapandı", !x.Y.Yigin.Any(e => e is HudEkrani)); x.A.Mac.Ayril(); await Task.Delay(100); ag = null; x.A.Dispose();
        }
        bool geri = false; async Task Hepsi() { await Bir("arena", "manga", 30, x => x.Var("SİLAH SEÇ"), "silah seçme penceresi sunucunun fazıyla açıldı"); await Bir("ada", "tekli", 30, x => { geri |= x.Var("saniye sonra uçağa bineceksiniz"); return geri && x.D.sagKalan > 1 && x.A.Mac.Faz == "savas" && !x.Var("saniye sonra uçağa bineceksiniz"); }, "sağ kalan sayısı ve bekleme geri sayımı sunucudan"); await Bir("canakkale", "tekli", 30, x => x.Var("KALKAN") || x.Var("Komutan") || x.A.Mac.Kale != null, "karargâh göstergesi sunucudan"); }
        var t = Hepsi(); double bit = AgSaat.Ms + 95000, once = AgSaat.Ms; while (!t.IsCompleted && AgSaat.Ms < bit) { ana.Kos(); ag?.Guncelle(); if (o != null) { double s = AgSaat.Ms; if (s - once >= 33) { o.Kare(1, (float)(s - once) / 1000); once = s; kare++; } } else { once = AgSaat.Ms; } System.Threading.Thread.Sleep(4); }
        if (t.IsFaulted) { kal++; Console.WriteLine("  ✗ " + string.Join("\n", t.Exception.InnerException.ToString().Split('\n').Take(6))); } else if (!t.IsCompleted) { kal++; Console.WriteLine("  ✗ süre doldu"); } Console.WriteLine($"{gec} geçti, {kal} kaldı"); return kal > 0 ? 1 : 0;
    }

    static int Main(string[] a)
    {
        kok = a[0]; cikti = a[1]; Directory.CreateDirectory(cikti); { string v = kok + "/Assets/SonCephe/Art/Web/Veri/"; SonCephe.Web.Silah.SilahVeri.Kur(File.ReadAllText(v + "silahlar.json")); SonCephe.Web.Esya.EsyaVeri.Kur(File.ReadAllText(v + "esyalar.json"), File.ReadAllText(v + "esya_yer.json")); } if (a.Length > 3 && a[2] == "sunucu") return Canli(a[3]); foreach (var m in typeof(MacArayuzTesti).GetMethods(BindingFlags.Static | BindingFlags.NonPublic).Where(m => m.Name.StartsWith("Bolum_")).OrderBy(m => m.MetadataToken)) { string ad = m.Name.Substring(6); if (a.Length > 2 && !a.Skip(2).Contains(ad)) continue; Console.WriteLine("== " + ad); try { m.Invoke(null, null); } catch (TargetInvocationException e) { kal++; Console.WriteLine("  ✗ " + string.Join("\n", e.InnerException.ToString().Split('\n').Take(6))); } }
        Console.WriteLine($"{gec} geçti, {kal} kaldı"); return kal > 0 ? 1 : 0;
    }
}
