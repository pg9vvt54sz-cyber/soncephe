// Ağ sınamalarının ortak parçaları: kukla oyuncu, bozuk hat, sınama sunucusunun denetim kapısı ve ana döngü. ag_testi.sh ile koşulur.
#pragma warning disable CS0649 // her sınama bütün alanları kullanmaz
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SonCephe.Web;
using SonCephe.Web.Ag;
using UnityEngine;

sealed class Ana : SynchronizationContext
{
    readonly Queue<(SendOrPostCallback, object)> q = new Queue<(SendOrPostCallback, object)>();
    public override void Post(SendOrPostCallback d, object s) { lock (q) q.Enqueue((d, s)); }
    public void Kos() { int n; lock (q) n = q.Count; while (n-- > 0) { (SendOrPostCallback d, object s) x; lock (q) x = q.Dequeue(); x.d(x.s); } }
}

sealed class SahteSes : ISesAygiti
{
    public Action<float[]> Parca; public SesKuyrugu Kuyruk; public string Gid; public bool Izin = true; public int IzinN, AcN;
    public Task<bool> IzinIste() { IzinN++; return Task.FromResult(Izin); }
    public bool MikrofonAc(Action<float[]> p) { Parca = p; AcN++; return true; }
    public void MikrofonKapat() { Parca = null; }
    public void Cal(string g, SesKuyrugu k) { Gid = g; Kuyruk = k; }
    public void Duzey(string g, float d) { }
    public void HepsiniSustur() { Kuyruk = null; }
}

/// <summary>İstemcinin hattı buradan geçer: gerçek bir ağ gibi geciktirir, dalgalandırır, takar ve (kapanış iletisi olmadan) keser. TCP olduğu için sıra korunur.</summary>
sealed class Vekil
{
    readonly TcpListener d = new TcpListener(IPAddress.Loopback, 0); readonly List<TcpClient> acik = new List<TcpClient>(); readonly int hedef; readonly System.Random rs = new System.Random(7);
    /// <summary>Tek yön gecikme ve en çok ek dalgalanma (ms). Takili: hat açık ama hiçbir şey geçmiyor. Kapali: yeni bağlantı kabul edilmez.</summary>
    public volatile int Gecikme, Dalga; public volatile bool Takili, Kapali;
    public int Kapi => ((IPEndPoint)d.LocalEndpoint).Port;
    public Vekil(int h) { hedef = h; d.Start(); Task.Run(Kabul); }
    async Task Kabul()
    {
        while (true)
        {
            var a = await d.AcceptTcpClientAsync().ConfigureAwait(false); var b = new TcpClient();
            if (Kapali) { a.Close(); continue; }
            try { await b.ConnectAsync(IPAddress.Loopback, hedef).ConfigureAwait(false); } catch { a.Close(); continue; }
            a.NoDelay = b.NoDelay = true;
            lock (acik) { acik.Add(a); acik.Add(b); }
            _ = Tasi(a, b); _ = Tasi(b, a);
        }
    }
    async Task Tasi(TcpClient a, TcpClient b)
    {
        var yol = System.Threading.Channels.Channel.CreateUnbounded<(double, byte[])>();
        var yaz = Task.Run(async () =>
        {
            try { while (await yol.Reader.WaitToReadAsync().ConfigureAwait(false)) while (yol.Reader.TryRead(out var p)) { double k = p.Item1 - AgSaat.Ms; if (k > 1) await Task.Delay((int)k).ConfigureAwait(false); while (Takili) await Task.Delay(5).ConfigureAwait(false); await b.GetStream().WriteAsync(p.Item2, 0, p.Item2.Length).ConfigureAwait(false); } }
            catch { }
            a.Close(); b.Close();
        });
        var t = new byte[65536]; double son = 0;
        try { int n; while ((n = await a.GetStream().ReadAsync(t, 0, t.Length).ConfigureAwait(false)) > 0) { double v = AgSaat.Ms; int ek = 0; if (Dalga > 0) lock (rs) ek = rs.Next(Dalga); v = Math.Max(son, v + Gecikme + ek); son = v; var c = new byte[n]; Buffer.BlockCopy(t, 0, c, 0, n); yol.Writer.TryWrite((v, c)); } }
        catch { }
        yol.Writer.TryComplete(); await yaz.ConfigureAwait(false);
    }
    public void Kopar() { lock (acik) { foreach (var c in acik) { try { c.Client.LingerState = new LingerOption(true, 0); } catch { } c.Close(); } acik.Clear(); } }
}

/// <summary>Sınama sunucusunun denetim kapısı (ag_sunucu.cjs): sunucunun gerçek durumu, zemin ve engel kutuları, kukla yerleştirme. Değerler WEB eksenindedir.</summary>
static class Denetim
{
    static readonly HttpClient h = new HttpClient(new HttpClientHandler { UseProxy = false }) { Timeout = TimeSpan.FromSeconds(20) };
    public static int Kapi; public static string S(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);
    public static async Task<JsonDeger> Iste(string ad, string govde)
    {
        var y = await h.PostAsync("http://127.0.0.1:" + Kapi + "/" + ad, new StringContent(govde, Encoding.UTF8, "application/json")); var o = JsonBelge.Coz(await y.Content.ReadAsStringAsync()).Kok;
        if (o["hata"].Var) throw new Exception("denetim " + ad + " " + govde + ": " + o["hata"].Metin()); return o;
    }
    public static Task<JsonDeger> Mac(string ad, long mi, string ek = "") => Iste(ad, "{\"mi\":" + mi + (ek.Length > 0 ? "," + ek : "") + "}");
    public static Vector3 U(JsonDeger o) => WebKoordinat.Nokta(o["x"].F(), o["y"].F(), o["z"].F());
}

/// <summary>Maçtaki sahte oyuncu: konumunu gerçek sürücü gibi her karede yollar, yürürken yerin yüksekliğini izler.</summary>
sealed class Oyuncu
{
    public AgIstemci C; public Vector3 Yer, Hedef; public float Yon, Egim; public bool Hareketli; public int Atis, Silah; public List<string> Olay = new List<string>(); public string Klip = "Rifle_Hold", Gid = "";
    public CanOlayi Can; public int IsabetN, Olum, Oldurme, Dogum; public float SonIsabet; public MacSonucu Sonuc; public BinmeSonucu? Binme; public int Duz;
    /// <summary>Bindiği araç; -1 yaya. Sürücü aracın yerini yollar, yolcu kendi numarasını.</summary>
    public int Arac = -1, Koltuk; public float AracHizi; public bool Pilot, Kule, Havada; public float KuleYonu, KuleEgim, AracEgim, AracYatis, Rotor; public MacYeri Durak = MacYeri.Yer; public bool Parasut;
    public YerelDurum Durum() => new YerelDurum { Yer = Durak, Konum = Yer, Yon = Yon, Egim = Egim, Klip = AgTablo.KlipNo(Klip), Silah = Silah, AtisSayisi = Atis, Arac = Arac, Surucu = Arac >= 0 && Koltuk == 0, AracHizi = AracHizi, Pilot = Pilot, KuleNisancisi = Kule, KuleYonu = KuleYonu, KuleEgim = KuleEgim, AracEgim = AracEgim, AracYatis = AracYatis, Rotor = Rotor, Parasut = Parasut };
    public void Kare()
    {
        if (!Hareketli || C.Mac.Durum != MacDurumu.Oyunda) return;
        if (Arac >= 0 && Koltuk > 0) { var a = C.Mac.Arac(Arac); if (a != null) Yer = new Vector3(a.Konum.x, a.Hava ? a.Konum.y : Yer.y, a.Konum.z); } // yolcu araçla birlikte gider: inerken eski yerini bildirmesin
        C.Mac.DurumGonder(Durum());
    }

    /// <summary>Kuklayı olduğu yerde zemine indirir (sınama düzeni).</summary>
    public async Task YereBas() { var w = WebKoordinat.Nokta(Yer); var o = await Denetim.Mac("yer", C.Mac.Baslangic.MacNo, $"\"L\":[[{Denetim.S(w.x)},{Denetim.S(w.z)}]]"); Yer.y = o["y"][0].F(); }

    /// <summary>Düz çizgide yürür; yerin yüksekliği yol boyunca önceden sorulur. Yol kapalıysa sunucu geri koyar ('duz'), süre dolunca bırakılır.</summary>
    public async Task<bool> Yuru(Vector3 h, float hiz = 6)
    {
        Hedef = h; var bas = Yer; float boy = new Vector2(h.x - bas.x, h.z - bas.z).magnitude; int n = Mathf.Max(1, Mathf.CeilToInt(boy / .5f)); var yk = new float[n + 1]; int dz = Duz;
        if (Denetim.Kapi > 0)
        {
            var s = new StringBuilder("\"L\":["); float y0 = Yer.y; for (int i = 0; i <= n; i++) { var w = WebKoordinat.Nokta(Vector3.Lerp(bas, h, (float)i / n)); s.Append(i > 0 ? "," : "").Append('[').Append(Denetim.S(w.x)).Append(',').Append(Denetim.S(w.z)).Append(']'); }
            var o = await Denetim.Mac("yer", C.Mac.Baslangic.MacNo, s.Append(']').ToString()); for (int i = 0; i <= n; i++) yk[i] = o["y"][i].F();
        }
        else for (int i = 0; i <= n; i++) yk[i] = Yer.y;
        double t = AgSaat.Ms, son = t + boy / hiz * 1000 + 2500; var yn = new Vector3(h.x - bas.x, 0, h.z - bas.z).normalized; if (boy > .1f) Yon = Mathf.Atan2(yn.x, yn.z) * Mathf.Rad2Deg; float g = 0;
        while (g < boy && AgSaat.Ms < son && Duz == dz) { double s = AgSaat.Ms; g = Mathf.Min(boy, g + hiz * (float)(s - t) / 1000); t = s; float k = g / boy * n; int i = Mathf.Min(n - 1, (int)k); Yer = new Vector3(bas.x + yn.x * g, Mathf.Lerp(yk[i], yk[i + 1], k - i), bas.z + yn.z * g); await Task.Yield(); }
        return Duz == dz;
    }
    /// <summary>Yaralı arkadaşın yanına yürür; yol kapalıysa (kukla engeli görmez) yanına konur.</summary>
    public async Task Yanina(Oyuncu o)
    {
        if (string.IsNullOrEmpty(Gid)) Gid = C.Hesap.Bilgi.Gid; await Yuru(o.Yer + Vector3.right * 1.5f); await T.Uyu(300); if ((Yer - o.Yer).magnitude < 3 || Denetim.Kapi == 0) return;
        var w = WebKoordinat.Nokta(o.Yer); await Koy(w.x + .8, w.z, w.y);
    }
    /// <summary>Sınama düzeni: kuklayı doğrudan bir yere koyar (web ekseni). İstemci yerini 'duz' ile öğrenir.</summary>
    public async Task Koy(double x, double z, double? y = null)
    {
        // yoldaki eski konum paketi sunucuda oyuncuyu geri çekebilir: yerinde durduğu görülene kadar yeniden konur
        for (int i = 0; i < 4; i++)
        {
            int d = Duz; var o = await Denetim.Mac("koy", C.Mac.Baslangic.MacNo, $"\"gid\":\"{Gid}\",\"x\":{Denetim.S(x)},\"z\":{Denetim.S(z)}" + (y.HasValue ? ",\"y\":" + Denetim.S(y.Value) : "")); await T.Bekle(() => Duz > d, 3000); Yer = Denetim.U(o); await T.Uyu(120);
            var s = await Sunucuda(); if ((Denetim.U(s) - Yer).magnitude < 1.5f) return; await T.Uyu(150);
        }
    }
    public Task<JsonDeger> Ayar(string ek) => Denetim.Mac("ayar", C.Mac.Baslangic.MacNo, $"\"gid\":\"{Gid}\"," + ek);
    public Task<JsonDeger> Sunucuda() => Denetim.Mac("kisi", C.Mac.Baslangic.MacNo, $"\"gid\":\"{Gid}\"");
}

/// <summary>Sınama yardımcıları ve ana döngü.</summary>
static class T
{
    public static int gec, kal; public static string adim = "", bolum = ""; public static long Kareler;
    public static readonly Ana ana = new Ana(); public static readonly List<AgIstemci> hepsi = new List<AgIstemci>(); public static readonly List<Oyuncu> oyuncular = new List<Oyuncu>(); public static Action Her;
    public static string kapi, sunucu, veri; public static readonly CultureInfo K = CultureInfo.InvariantCulture;

    public static bool D(string ad, bool ok, object ek = null) { if (ok) gec++; else kal++; adim = ad; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + (AgSaat.Ms / 1000).ToString("000 ") + bolum + ad + (ek == null ? "" : ": " + ek)); return ok; }
    public static void Not(string s) { adim = s; Console.WriteLine("   " + s); }
    public static async Task<bool> Bekle(Func<bool> f, int ms = 6000) { double son = AgSaat.Ms + ms; while (!f()) { if (AgSaat.Ms > son) return false; await Task.Yield(); } return true; }
    public static async Task Uyu(int ms) { double son = AgSaat.Ms + ms; while (AgSaat.Ms < son) await Task.Yield(); }
    public static string Skor(AgIstemci c) => c.Mac.Arena.Skor0 + "-" + c.Mac.Arena.Skor1;
    public static async Task<string> Kod(Task t) { try { await t; return "ok"; } catch (AgHata h) { return h.Kod; } }

    public static AgIstemci Yeni(IDepo kasa, string ad, int k = 0)
    {
        if (!AgAdres.Coz("ws://127.0.0.1:" + (k > 0 ? k.ToString() : kapi), true, out var a, out var n)) throw new Exception(n);
        var c = new AgIstemci(a, kasa, new BellekDepo(), Environment.GetEnvironmentVariable("AG_GUNLUK") == "1" ? s => Console.WriteLine("   [" + ad + "] " + s) : (Action<string>)null);
        c.Baglanti.Bilinmeyen += (t, m) => Console.WriteLine("   BİLİNMEYEN ileti [" + ad + "]: " + t);
        c.Mac.Bilinmeyen += q => { Console.WriteLine("   BİLİNMEYEN maç iletisi [" + ad + "]: " + q); kal++; };
        hepsi.Add(c);
        return c;
    }

    static int hesapNo;
    /// <summary>Yeni hesap açar, bağlanır, kuklasını kurar.</summary>
    public static async Task<Oyuncu> Kisi(string ad, int k = 0, IDepo kasa = null)
    {
        string g = ad.Substring(0, Math.Min(8, ad.Length)) + "_" + (DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 100000) + (char)('a' + hesapNo % 26) + (hesapNo++ / 26); var c = Yeni(kasa ?? new BellekDepo(), ad, k); await c.Kayit(g, "gizli" + g, "gizli" + g, true);
        if (!await Bekle(() => c.Baglanti.Bagli && c.Hesap.Bilgi != null && c.Hesap.Bilgi.Gid.Length == 9, 15000)) throw new Exception("bağlanamadı: " + ad); c.Lobi.SecimYaz(new KisiSecimi { Ad = ad, Karakter = "Can", Silah = "M416" }); var o = Bagla(c); return o;
    }
    public static Oyuncu Bagla(AgIstemci c)
    {
        var o = new Oyuncu { C = c, Silah = AgTablo.SilahNo("M1911"), Gid = c.Hesap.Bilgi?.Gid ?? "" }; oyuncular.Add(o); var m = c.Mac; o.Can.Can = 100;
        m.CantaKaynagi = () => new Dictionary<string, object> { ["med"] = 2, ["w"] = "M416" }; m.CanDegisti += x => o.Can = x; m.Isabet += x => { o.IsabetN++; o.SonIsabet = x.Hasar; }; m.Oldu += x => { if (x.Kisi == m.Ben) { o.Olum++; o.Can.Can = 0; } if (x.Olduren == m.Ben && x.Kisi != m.Ben) o.Oldurme++; }; m.YerDuzeltildi += v => { o.Olay.Add("yer"); o.Duz++; o.Yer = v; };
        m.ArenadaDogdum += x => { o.Dogum++; o.Yer = x.Konum; o.Yon = x.Yon; if (x.Sag) o.Can.Can = 100; }; m.ArenadaDogan += x => o.Olay.Add("dogan"); m.SonucGeldi += s => o.Sonuc = s; m.AtesEngellendi += b => o.Olay.Add("ates-engel");
        m.BinmeYaniti += x => { o.Binme = x; if (x.Oldu) { o.Arac = x.Arac; o.Koltuk = x.Koltuk; var a = m.Arac(x.Arac); if (a != null && x.Koltuk == 0) { o.Yer = a.Konum; o.Yon = a.Yon; } } }; m.AractanIndirildi += () => { o.Arac = -1; o.Pilot = o.Kule = false; };
        m.RevirdenKalktim += x => { o.Yer = x.Konum; o.Yon = x.Yon; o.Can.Can = 100; };
        m.Basladi += b => { o.Yer = b.Yerim; o.Hareketli = false; o.Sonuc = null; o.Arac = -1; o.Pilot = o.Kule = false; o.Durak = MacYeri.Yer; }; m.GeriDonuldu += b => { if (b.Donus != null) { o.Yer = b.Donus.Konum; o.Yon = b.Donus.Yon; o.Arac = b.Donus.Arac; o.Koltuk = b.Donus.Koltuk; if (b.Donus.KalanCan >= 0) o.Can.Can = b.Donus.KalanCan; } };
        return o;
    }
    /// <summary>İki hesap arkadaş olur, B A'nın takımına girer.</summary>
    public static async Task Takim(Oyuncu A, Oyuncu B, string harita, string mod)
    {
        var gl = new List<LobiKisi>(); if (!A.C.Arkadaslar.Arkadas(B.Gid)) { await Bekle(() => A.C.Arkadaslar.Kisi(B.Gid) != null, 9000); A.C.Arkadaslar.IstekYolla(B.Gid, "Kukla"); await Bekle(() => { B.C.Arkadaslar.GelenIstekler(gl); return gl.Any(x => x.Gid == A.Gid); }, 9000); B.C.Arkadaslar.Kabul(A.Gid); if (!await Bekle(() => A.C.Arkadaslar.Arkadas(B.Gid) && B.C.Arkadaslar.Arkadas(A.Gid), 9000)) throw new Exception("arkadaş olunamadı"); }
        TakimDaveti td = null; Action<TakimDaveti> f = x => td = x; B.C.Lobi.DavetGeldi += f; A.C.Lobi.Harita = harita; A.C.Lobi.Mod = mod; for (int i = 0; i < 12; i++) { string k = await Kod(A.C.Lobi.DavetEt(B.Gid)); if (k == "ok") break; await Uyu(700); }
        await Bekle(() => td != null, 9000); B.C.Lobi.DavetGeldi -= f; if (td == null) throw new Exception("takım daveti gelmedi"); B.C.Lobi.DavetYanitla(td, true); if (!await Bekle(() => A.C.Lobi.KisiSayisi == 2 && B.C.Lobi.KisiSayisi == 2, 9000)) throw new Exception("takım kurulamadı");
    }
    /// <summary>Sahne kuruldu: kukla başlangıç iletisindeki yerinden (Yerim, yüksekliğiyle) konum göndermeye başlar.</summary>
    public static async Task Dogdur(params Oyuncu[] L)
    {
        foreach (var o in L) { o.C.Mac.SahneHazir(); o.Hareketli = true; }
        await Uyu(300);
    }
    /// <summary>Özel oda: takim[i] = L[i]'nin takımı. Hepsi maça girince döner.</summary>
    public static async Task<MacBaslangic> OdaMaci(string harita, string mod, bool bot, params (Oyuncu o, int tk)[] L)
    {
        var A = L[0].o; var gel = new Dictionary<Oyuncu, MacBaslangic>(); var ab = new List<Action>(); foreach (var q in L) { var o = q.o; Action<MacBaslangic> f = b => gel[o] = b; o.C.Mac.Basladi += f; ab.Add(() => o.C.Mac.Basladi -= f); if (o.C.OzelOda.Oda != null) await Kod(o.C.OzelOda.Ayril()); }
        await A.C.OzelOda.Kur(harita, mod, bot, ""); await A.C.OzelOda.YerDegistir(L[0].tk, 0); var s = new Dictionary<int, int> { [L[0].tk] = 1 };
        for (int i = 1; i < L.Length; i++) { await L[i].o.C.OzelOda.Gir(A.C.OzelOda.Oda.No, ""); s.TryGetValue(L[i].tk, out int n); await L[i].o.C.OzelOda.YerDegistir(L[i].tk, n); s[L[i].tk] = n + 1; }
        await Bekle(() => A.C.OzelOda.Oda.Oyuncular.Length == L.Length); await A.C.OzelOda.Baslat(); if (!await Bekle(() => gel.Count == L.Length, 20000)) throw new Exception("maç başlamadı: " + harita + " " + gel.Count + "/" + L.Length); foreach (var f in ab) f(); return gel[A];
    }
    public static async Task Bitir(params Oyuncu[] L) { foreach (var o in L) { o.Hareketli = false; o.C.Mac.Birak(); } await Uyu(500); }

    /// <summary>Ana döngü: istemcileri ve kuklaları ~8 ms'de bir ilerletir. Bekçi: 90 sn ilerleme yoksa nerede kaldığını yazar.</summary>
    public static int Kos(string[] a, Func<string[], Task> is_, int bekci = 90)
    {
        kapi = a[0]; sunucu = a[1]; veri = a[2]; int.TryParse(Environment.GetEnvironmentVariable("AG_DENETIM"), out Denetim.Kapi); CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = K;
        SynchronizationContext.SetSynchronizationContext(ana); var t = is_(a);
        new Thread(() => { int sn = 0, on = -1; string oa = null; long k0 = 0; while (true) { Thread.Sleep(1000); int n = gec + kal; if (n != on || oa != adim) { on = n; oa = adim; sn = 0; k0 = Kareler; continue; } if (++sn < bekci) continue; Console.WriteLine($"TAKILDI: {bolum} {bekci} sn'dir ilerleme yok, bu sürede {Kareler - k0} kare; adım {adim}"); foreach (var o in oyuncular) Console.WriteLine($"   yer {o.Yer} hedef {o.Hedef} durum {o.C.Mac.Durum} bağlı {o.C.Baglanti.Bagli} olay {string.Join(",", o.Olay.Distinct())}"); Environment.Exit(3); } }) { IsBackground = true }.Start();
        while (!t.IsCompleted) { for (int i = hepsi.Count - 1; i >= 0; i--) hepsi[i].Guncelle(); for (int i = oyuncular.Count - 1; i >= 0; i--) oyuncular[i].Kare(); Her?.Invoke(); ana.Kos(); Kareler++; Thread.Sleep(8); }
        if (t.IsFaulted) { kal++; Console.WriteLine("KALDI beklenmeyen hata: " + t.Exception.InnerException); }
        foreach (var c in hepsi) c.Dispose(); Console.WriteLine($"SONUÇ: {gec} geçti, {kal} kaldı ({Kareler} kare)"); return kal == 0 ? 0 : 1;
    }
}
