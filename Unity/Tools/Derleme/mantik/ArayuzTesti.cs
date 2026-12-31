// Maç dışı ekranların sınaması: ekranlar gerçek geliştirme sunucusuna bağlı istemciyle açılır, düğmelere basılır, sonuç sunucudan doğrulanır, her ekranın çizim listesi döker.
// mantik_calistir.py ArayuzTesti.cs ArayuzDokum.cs ArayuzTesti.*.cs <kapı> <Unity klasörü> <çıktı klasörü> [bölüm…]
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Threading; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

sealed class AnaDongu : SynchronizationContext
{
    readonly Queue<(SendOrPostCallback, object)> q = new Queue<(SendOrPostCallback, object)>();
    public override void Post(SendOrPostCallback d, object s) { lock (q) q.Enqueue((d, s)); }
    public override void Send(SendOrPostCallback d, object s) => d(s);
    public void Kos() { int n; lock (q) n = q.Count; while (n-- > 0) { (SendOrPostCallback d, object s) x; lock (q) x = q.Dequeue(); x.d(x.s); } }
}
/// <summary>Bir oyuncunun cihazı: istemci + arayüz.</summary>
public sealed class SinamaUygulamasi : IUygulama
{
    public AgIstemci Istemci { get; private set; } public string Neden { get; private set; } = ""; public string Adres { get; private set; } = ""; public bool Gelistirme { get; set; } = true; public event Action IstemciDegisti; public string Surum => "sınama"; public int yenidenAc; public MacBaslangic Mac;
    public readonly BellekDepo Kasa = new BellekDepo(), Yerel = new BellekDepo(); public readonly SinamaCihaz Cihaz = new SinamaCihaz(); public readonly Dokum Cizim; public readonly ArayuzYonetici Y; public readonly Oturum O; double t = AgSaat.Ms;
    public SinamaUygulamasi(string adres, string kok, float en = 844, float boy = 390) { var ek = Environment.GetEnvironmentVariable("AR_EKRAN"); /* "896,414,0,44,21,44": en, boy, üst, sağ, alt, sol pay (çentikli telefon) */ var q = string.IsNullOrEmpty(ek) ? new[] { en, boy, 0, 0, 0, 0 } : ek.Split(',').Select(float.Parse).ToArray(); Cizim = new Dokum(kok); Y = new ArayuzYonetici(Cizim, Cihaz); Cizim.Y = Y; Y.Boyut(q[0], q[1], q[2], q[3], q[4], q[5], q.Length > 6 ? q[6] : 0); /* yedinci: soldaki çentik */ Kur(adres); O = new Oturum(this, Y); }
    public void AdresYaz(string a) => Kur(a);
    void Kur(string a) { Istemci?.Dispose(); Istemci = null; Adres = a; if (AgAdres.Coz(a, true, out var c, out var n)) { Istemci = new AgIstemci(c, Kasa, Yerel, null); Neden = ""; } else Neden = n; IstemciDegisti?.Invoke(); }
    public void YenidenAc() => yenidenAc++; public void MacaGir(MacBaslangic b) => Mac = b;
    public void EgitimeGir() => egitim++; public int egitim; public readonly SinamaPaketleri Paket = new SinamaPaketleri(); public IPaketler Paketler => Paket; public ILobiSahne Sahne { get; set; } public float Pil => .72f; public IOnizleme Onizleme => null; public IVitrinSahne Vitrin => null; public IGarajSahne Garaj => null; public void OyundanCik() { } public bool Bilgisayar => false; public int EnFps { get; set; } = 60; public int UygunDuzey { get; set; } = 1; public int Jiroskop => 1; public int duzenle; public System.Action DugmeDuzenle => () => duzenle++;
    public void Kare() { double s = AgSaat.Ms; Istemci?.Guncelle(); Y.Guncelle((s - t) / 1000); t = s; }
    public Ekran Ust => Y.Yigin.LastOrDefault(e => e.Kat < 300);
}

/// <summary>İndirme sınaması için bellekteki paketler (gerçek indirme GuncellemeTesti'nde sınanır).</summary>
public sealed class SinamaPaketleri : IPaketler
{
    public readonly Dictionary<string, long> eksik = new Dictionary<string, long>(); public long Eksik(string b) => eksik.TryGetValue(b, out long n) ? n : 0; public bool Iniyor { get; set; } public string InenBirim { get; set; } = ""; public long Inen { get; set; } public long Toplam { get; set; } public string Hata { get; set; } = "";
    public TaskCompletionSource<bool> bekleyen; public Task<bool> Indir(params string[] b) { Iniyor = true; InenBirim = b[0]; Toplam = b.Sum(Eksik); Inen = Toplam / 3; bekleyen = new TaskCompletionSource<bool>(); var l = b; return Son(); async Task<bool> Son() { bool r = await bekleyen.Task; Iniyor = false; if (r) foreach (var x in l) eksik.Remove(x); return r; } }
    public void Dur() => bekleyen?.TrySetResult(false);
}

static partial class ArayuzTesti
{
    static int gec, kal; static string adres, kok, cikti; static readonly List<SinamaUygulamasi> hepsi = new List<SinamaUygulamasi>(); static readonly string ek = (DateTime.UtcNow.Ticks / 1000000 % 100000000).ToString();
    public static void D(string ad, bool ok, object bilgi = null) { if (ok) gec++; else kal++; Console.WriteLine((ok ? "  ✓ " : "  ✗ ") + ad + (bilgi != null && !ok ? "  → " + bilgi : "")); }
    public static async Task<bool> Bekle(Func<bool> f, int ms = 6000) { double son = AgSaat.Ms + ms; while (!f()) { if (AgSaat.Ms > son) return false; await Task.Yield(); } return true; }
    public static async Task Uyu(int ms) { double son = AgSaat.Ms + ms; while (AgSaat.Ms < son) await Task.Yield(); }
    public static SinamaUygulamasi Yeni(float en = 844, float boy = 390) { var u = new SinamaUygulamasi(adres, kok, en, boy); hepsi.Add(u); return u; }
    /// <summary>Ekranın çizim listesini döker.</summary>
    public static async Task Cek(SinamaUygulamasi u, string ad, int bekle = 60) { await Uyu(bekle); u.Cizim.Kaydet(cikti + "/" + ad + ".json"); foreach (var e in u.Cizim.eksik) Console.WriteLine("    eksik resim: " + e); u.Cizim.eksik.Clear(); }
    public static async Task<bool> Bas(SinamaUygulamasi u, string ne, int bekle = 60) { await Uyu(20); bool r = Dokun.Tikla(u.Y, ne); if (!r) Console.WriteLine("    basılamadı: " + ne); await Uyu(bekle); return r; }
    public static async Task Yaz(SinamaUygulamasi u, string alan, string v) { await Uyu(20); if (!Dokun.Yaz(u.Y, alan, v)) Console.WriteLine("    alan yok: " + alan); await Uyu(20); }
    public static string Metin(SinamaUygulamasi u) => string.Join("|", u.Y.Yigin.Where(e => e.Kok != null).Select(e => e.Kok.Metin()));
    static int hs; /// <summary>Yeni hesapla lobiye kadar girmiş oyuncu.</summary>
    public static async Task<SinamaUygulamasi> Oyuncu(string on = "ary", float en = 844, float boy = 390) { var u = Yeni(en, boy); await u.Istemci.Kayit(on + ek + hs++, "sifre123", "sifre123", true); u.O.Anasayfa = () => new LobiEkrani(); u.O.Girildi(); await Uyu(250); return u; }
    /// <summary>Sınama hesabının sunucudaki kaydına alan yazar (sinama_sunucusu.cjs). alan: JSON nesnesinin içi, ör. "\"sans.uc\":5000".</summary>
    public static Task Ver(string gid, string alan) => Kapi("{\"gid\":\"" + gid + "\",\"alan\":{" + alan + "}}");
    public static async Task Kapi(string govde) { using var h = new System.Net.Http.HttpClient(); var r = await h.PostAsync("http://127.0.0.1:" + (int.Parse(adres.Substring(adres.LastIndexOf(':') + 1)) + 70), new System.Net.Http.StringContent(govde)); if (!r.IsSuccessStatusCode) throw new Exception("ayar kapısı: " + await r.Content.ReadAsStringAsync()); }

    static int Main(string[] a)
    {
        adres = "http://127.0.0.1:" + a[0]; kok = a[1]; cikti = a[2]; Directory.CreateDirectory(cikti); { string v = kok + "/Assets/SonCephe/Art/Web/Veri/"; SonCephe.Web.Silah.SilahVeri.Kur(File.ReadAllText(v + "silahlar.json")); } var ana = new AnaDongu(); SynchronizationContext.SetSynchronizationContext(ana);
        var B = typeof(ArayuzTesti).GetMethods(BindingFlags.Static | BindingFlags.NonPublic).Where(m => m.Name.StartsWith("Bolum_")).OrderBy(m => m.MetadataToken).Where(m => a.Length < 4 || a.Skip(3).Contains(m.Name.Substring(6))).ToArray();
        async Task Hepsi() { foreach (var m in B) { Console.WriteLine("== " + m.Name.Substring(6)); await (Task)m.Invoke(null, null); foreach (var u in hepsi) u.Istemci?.Dispose(); hepsi.Clear(); } }
        var t = Hepsi(); double son = AgSaat.Ms + 88000; while (!t.IsCompleted && AgSaat.Ms < son) { foreach (var u in hepsi.ToArray()) u.Kare(); ana.Kos(); Thread.Sleep(4); }
        if (t.IsFaulted) { kal++; Console.WriteLine(t.Exception.InnerException); } else if (!t.IsCompleted) { kal++; Console.WriteLine("  ✗ süre doldu"); }
        Console.WriteLine($"{gec} geçti, {kal} kaldı"); return kal > 0 ? 1 : 0;
    }

    static async Task Bolum_giris()
    {
        var u = Yeni(); u.O.Anasayfa = () => null; u.Y.Ac(new AcilisEkrani()); await Cek(u, "giris0", 10);
        D("oturum yoksa giriş formu", await Bekle(() => Metin(u).Contains("Şifremi unuttum"))); await Cek(u, "giris1");
        await Bas(u, "gonder"); D("boş ad uyarısı", Metin(u).Contains("Kullanıcı adını yaz")); await Bas(u, "Kayıt Ol"); string ad = "ary" + ek + "g";
        await Yaz(u, "ad", "çok kötü"); await Yaz(u, "sifre", "123"); await Bas(u, "gonder"); D("ad kuralı", Metin(u).Contains("Türkçe harf olmaz")); await Yaz(u, "ad", ad); await Bas(u, "gonder"); D("kısa şifre", Metin(u).Contains("en az 6 karakter olmalı"));
        await Yaz(u, "sifre", "sifre123"); await Yaz(u, "sifre2", "sifre124"); await Bas(u, "gonder"); D("şifre tekrarı", Metin(u).Contains("aynı değil")); await Yaz(u, "sifre2", "sifre123"); await Bas(u, "gonder"); D("koşul gerekir", Metin(u).Contains("koşulları kabul"));
        await Bas(u, "Kullanım koşullarını"); await Cek(u, "giris_metin"); D("koşul metni", Metin(u).Contains("Hile yazılımı")); await Bas(u, "Kapat"); await Bas(u, "kosul"); await Cek(u, "giris2"); await Bas(u, "gonder");
        D("hesap açıldı, oturum bağlı", await Bekle(() => u.Istemci.Baglanti.Bagli)); D("giriş ekranı kapandı", await Bekle(() => u.Y.Bul<AcilisEkrani>() == null)); string kod = await u.Istemci.Hesap.KurtarmaKodu("sifre123");
        var v = Yeni(); v.Y.Ac(new AcilisEkrani()); await Bekle(() => Metin(v).Contains("Şifremi unuttum")); await Yaz(v, "ad", ad); await Yaz(v, "sifre", "yanlis123"); await Bas(v, "gonder"); D("yanlış şifre yazısı sunucudan", await Bekle(() => Metin(v).Contains("hatalı") || Metin(v).Contains("yanlış")), Metin(v)); await Cek(v, "giris3");
        await Bas(v, "Şifremi unuttum"); await Yaz(v, "kod", kod); await Yaz(v, "sifre", "yeni1234"); await Cek(v, "giris4"); await Bas(v, "gonder"); D("kurtarma koduyla girildi", await Bekle(() => v.Istemci.Baglanti.Bagli));
        D("öteki cihaz kapatıldı", await Bekle(() => Metin(u).Contains("başka bir cihazda") || Metin(u).Contains("Giriş yap")), Metin(u)); await Cek(u, "giris5");
        var k = new SinamaUygulamasi("http://127.0.0.1:19199", kok); hepsi.Add(k); k.Y.Ac(new AcilisEkrani()); D("sunucu yoksa hata", await Bekle(() => Metin(k).Contains("Sunucuya ulaşılamadı"), 15000), Metin(k)); await Bas(k, "Sunucuyu Değiştir"); await Yaz(k, "sunucu", adres); await Bas(k, "gonder"); D("geliştirme adresi çalışır", await Bekle(() => Metin(k).Contains("Şifremi unuttum")));
        var y = new SinamaUygulamasi("", kok) { Gelistirme = false }; hepsi.Add(y); y.Y.Ac(new AcilisEkrani()); await Uyu(60); D("yayın yapısında adres alanı yok", !Metin(y).Contains("Sunucu:") && !Metin(y).Contains("Değiştir"), Metin(y)); await Cek(y, "giris6");
        var g = new SahteGuncelleme(); u = Yeni(); u.Y.Ac(new GuncellemeEkrani(g)); foreach (var x in new[] { GuncellemeAsamasi.Onay, GuncellemeAsamasi.Indirme, GuncellemeAsamasi.Hata }) { g.Asama = x; u.Y.Bul<GuncellemeEkrani>().Yenile(); await Cek(u, "gunc_" + x); }
        D("indirme yazıları", Metin(u).Length > 0);
    }
    sealed class SahteGuncelleme : IGuncellemeBilgi
    {
        public GuncellemeAsamasi Asama { get; set; } public bool Zorunlu => false; public bool UygulamaGerek => Asama == GuncellemeAsamasi.Hata; public string HataYazisi => "Bu sürüm artık desteklenmiyor. Mağazadan oyunu güncelle."; public string SurumAdi => "1"; public long Toplam => 640L << 20; public long Inen => 251L << 20; public double Hiz => 8.4 * 1048576; public double KalanSn => 46;
        public void Surdur() { } public void Duraklat() { } public void Sonra() { } public void MagazaAc() { }
    }
}
