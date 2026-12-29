// Oyun içi güncellemeyi GERÇEK bir yerel HTTP sunucusuyla (TcpListener) sınar: yalnız değişen iner, kesilen kaldığı yerden sürer, bozuk dosya yeniden iner,
// açılamayan sürüm geri alınır. Oyundaki motorun aynısı çalışır; yalnız UnityWebRequest yerine HttpClient vardır.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SonCephe.Web.Guncelleme;

sealed class Sunucu : IDisposable
{
    readonly TcpListener _l = new TcpListener(IPAddress.Loopback, 0);
    public readonly string Kok; public string Taban;
    /// <summary>yol → istek sayısı, yol → gönderilen gövde baytı, istenen Range başlıkları</summary>
    public readonly ConcurrentDictionary<string, int> Istek = new(); public long Gonderilen; public readonly ConcurrentQueue<string> Aralik = new();
    /// <summary>İstek için özel davranış: null = normal.</summary>
    public Func<string, int, Bozma> Kural = (y, n) => null;
    public sealed class Bozma { public long kes = -1; public int durum; public bool boz, aralikYok, sus; public int yavasMs; public byte[] ek; }
    public Sunucu(string kok) { Kok = kok; _l.Start(); Taban = "http://127.0.0.1:" + ((IPEndPoint)_l.LocalEndpoint).Port + "/"; _ = Dinle(); }
    public void Sifirla() { Istek.Clear(); Gonderilen = 0; Aralik.Clear(); Kural = (y, n) => null; }
    async Task Dinle() { try { while (true) { var c = await _l.AcceptTcpClientAsync(); _ = Task.Run(() => Cevapla(c)); } } catch { } }
    async Task Cevapla(TcpClient c)
    {
        using (c) try
        {
            var s = c.GetStream(); var h = new StringBuilder(); var b = new byte[1];
            while (!h.ToString().EndsWith("\r\n\r\n")) { if (await s.ReadAsync(b, 0, 1) == 0) return; h.Append((char)b[0]); }
            var sat = h.ToString().Split("\r\n"); string yol = Uri.UnescapeDataString(sat[0].Split(' ')[1].Split('?')[0]).TrimStart('/');
            int no = Istek.AddOrUpdate(yol, 1, (k, v) => v + 1); var k2 = Kural(yol, no) ?? new Bozma();
            async Task Bas(string x) { var q = Encoding.ASCII.GetBytes(x + "\r\nConnection: close\r\n\r\n"); await s.WriteAsync(q, 0, q.Length); }
            if (k2.sus) { await Task.Delay(8000); return; }
            string f = Path.Combine(Kok, yol);
            if (k2.durum > 0) { await Bas("HTTP/1.1 " + k2.durum + " X\r\nContent-Length: 0"); return; }
            if (!File.Exists(f)) { await Bas("HTTP/1.1 404 Yok\r\nContent-Length: 0"); return; }
            var v = File.ReadAllBytes(f); if (k2.boz) { v = (byte[])v.Clone(); v[v.Length / 2] ^= 1; } if (k2.ek != null) v = v.Concat(k2.ek).ToArray();
            long bas = 0; var r = sat.FirstOrDefault(x => x.StartsWith("Range: bytes=", StringComparison.OrdinalIgnoreCase));
            if (r != null) { Aralik.Enqueue(r); if (!k2.aralikYok) bas = long.Parse(r.Substring(13).Split('-')[0]); }
            if (bas > 0 && bas >= v.Length) { await Bas("HTTP/1.1 416 X\r\nContent-Length: 0"); return; }
            await Bas(bas > 0 ? $"HTTP/1.1 206 X\r\nContent-Length: {v.Length - bas}\r\nContent-Range: bytes {bas}-{v.Length - 1}/{v.Length}" : $"HTTP/1.1 200 OK\r\nContent-Length: {v.Length}");
            long son = k2.kes >= 0 ? Math.Min(v.Length, bas + k2.kes) : v.Length;
            for (long i = bas; i < son;) { int n = (int)Math.Min(16384, son - i); await s.WriteAsync(v, (int)i, n); Interlocked.Add(ref Gonderilen, n); i += n; if (k2.yavasMs > 0) await Task.Delay(k2.yavasMs); }
            await s.FlushAsync(); if (k2.kes >= 0) await Task.Delay(30);
        }
        catch { }
    }
    public void Dispose() => _l.Stop();
}

sealed class Istemci : IIndirici
{
    readonly HttpClient _h = new HttpClient(new HttpClientHandler { UseProxy = false }) { Timeout = Timeout.InfiniteTimeSpan };
    public async Task Al(string adres, long bas, IIndirmeAlici a, CancellationToken dur)
    {
        using var q = new HttpRequestMessage(HttpMethod.Get, adres); if (bas > 0) q.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(bas, null);
        using var r = await _h.SendAsync(q, HttpCompletionOption.ResponseHeadersRead, dur);
        if (!a.Basla((int)r.StatusCode, r.Content.Headers.ContentRange?.From ?? -1)) return;
        using var s = await r.Content.ReadAsStreamAsync(dur); var b = new byte[8192]; int n;
        while ((n = await s.ReadAsync(b, 0, b.Length, dur)) > 0) if (!a.Veri(b, n)) return;
    }
}

static class GuncellemeTesti
{
    static int s_Kotu, s_N; static string s_Kok; static Random s_R = new Random(7);
    static void Bak(bool ok, string ad) { s_N++; if (!ok) { s_Kotu++; Console.WriteLine("  KALDI: " + ad); } }
    static byte[] Rast(int n) { var b = new byte[n]; s_R.NextBytes(b); return b; }

    /// <summary>Sunucu klasörüne sürüm koyar: dosyalar dosya/&lt;özet&gt;.uzantı, liste en son.</summary>
    static PaketListesi Yayimla(string kok, Dictionary<string, (byte[] v, string grup)> D, int kabuk = 1, string unity = "6000.3.31f1", params string[] istege)
    {
        var l = new PaketListesi { ad = "deneme", unity = unity, platform = "Android", katalog = "catalog_1.bin", kabuk = kabuk }; Directory.CreateDirectory(kok + "/dosya");
        foreach (var x in D)
        {
            string g = kok + "/dosya/_"; File.WriteAllBytes(g, x.Value.v);
            var d = new PaketListesi.Dosya { ad = x.Key, boyut = x.Value.v.Length, sha = PaketListesi.Ozet(g), grup = x.Value.grup }; File.Move(g, kok + "/dosya/" + d.DepoAdi, true); l.dosyalar.Add(d.ad, d);
        }
        foreach (var i in istege) l.istege.Add(i);
        l.surum = l.Kimlik(); File.WriteAllText(kok + "/" + PaketListesi.DosyaAdi, l.Yaz()); return l;
    }

    static GuncellemeMotoru Ac(Sunucu s, string depo, PaketListesi ic)
    {
        var m = new GuncellemeMotoru(new Istemci(), new IcerikDeposu(depo), ic, s.Taban); m.Indirme.AraMs = 10; m.Acilis(); return m;
    }

    static async Task<GuncellemeHatasi> Hata(Func<Task> f) { try { await f(); return null; } catch (GuncellemeHatasi e) { return e; } }

    static async Task Kos()
    {
        var no = CancellationToken.None; string sk = s_Kok + "/sunucu", dk = s_Kok + "/depo";
        using var s = new Sunucu(sk); Directory.CreateDirectory(sk);
        byte[] kat1 = Rast(5000), a = Rast(700000), b = Rast(400000), c = Rast(300000), harita = Rast(500000);
        var D = new Dictionary<string, (byte[], string)> { ["catalog_1.bin"] = (kat1, "Katalog"), ["a.bundle"] = (a, "Karakter"), ["b.bundle"] = (b, "Silah"), ["c.bundle"] = (c, "Ses"), ["h.bundle"] = (harita, "Canakkale") };
        var l1 = Yayimla(sk, D, istege: "Canakkale");
        // uygulamanın kendi listesi: her şey içinde, yalnız harita sonradan iner
        var ic = PaketListesi.Oku(l1.Yaz()); foreach (var d in ic.dosyalar.Values) if (d.grup != "Canakkale") { d.yerel = true; d.yol = "Android/" + d.ad; }
        ic = PaketListesi.Oku(ic.Yaz());
        Bak(ic.surum == l1.surum && ic.dosyalar["a.bundle"].yerel && ic.dosyalar["a.bundle"].yol == "Android/a.bundle" && !ic.dosyalar["h.bundle"].yerel, "liste yaz-oku");

        Console.WriteLine("1) aynı sürüm: hiçbir şey inmez");
        var m = Ac(s, dk, ic); var r = await m.Denetle(no);
        Bak(r.sonuc == GuncellemeMotoru.Sonuc.Guncel, "güncel"); Bak(s.Istek.Count == 1, "yalnız liste istendi");

        Console.WriteLine("2) yeni sürümde yalnız değişen iner");
        var b2 = Rast(450000); D["b.bundle"] = (b2, "Silah"); D["catalog_1.bin"] = (Rast(5100), "Katalog"); var l2 = Yayimla(sk, D, istege: "Canakkale"); s.Sifirla();
        r = await m.Denetle(no); Bak(r.sonuc == GuncellemeMotoru.Sonuc.Var && r.dosya == 2 && r.boyut == 455100, "indirilecek boyut 455100: " + r.boyut);
        await m.Guncelle(r.liste, no); Bak(s.Gonderilen - new FileInfo(sk + "/paket_listesi.json").Length == 455100, "ağdan tam o kadar geldi: " + s.Gonderilen);
        Bak(m.Etkin == ic && m.Bekleyen != null && m.Indirme.Inen == 455100 && m.Indirme.Biten == 2, "oturum ortasında sürüm değişmez");
        m = Ac(s, dk, ic); Bak(m.Etkin.surum == l2.surum && m.Depo.D.deneme == 1, "sonraki açılışta etkin, deneniyor"); m.Hazir(); Bak(m.Depo.D.deneme == -1, "hazır: sağlam");
        Bak(File.ReadAllBytes(m.Depo.DepoYolu(m.Etkin.dosyalar["b.bundle"])).SequenceEqual(b2), "depodaki dosya bayt bayt aynı");

        Console.WriteLine("3) kesilen indirme kaldığı yerden sürer");
        var a3 = Rast(900000); D["a.bundle"] = (a3, "Karakter"); var l3 = Yayimla(sk, D, istege: "Canakkale"); s.Sifirla(); string ya = "dosya/" + l3.dosyalar["a.bundle"].DepoAdi;
        s.Kural = (y, n) => y == ya && n <= 3 ? new Sunucu.Bozma { kes = 200000 } : null; r = await m.Denetle(no); await m.Guncelle(r.liste, no);
        Bak(s.Istek[ya] == 4, "3 kesinti + 1: " + s.Istek[ya]); Bak(s.Aralik.Count == 3 && s.Aralik.All(x => long.Parse(x.Substring(13).TrimEnd('-')) >= 150000), "Range ile sürdü: " + string.Join(" ", s.Aralik));
        Bak(m.Indirme.AgdanGelen == 455100 + 900000 || m.Indirme.AgdanGelen == 900000, "hiçbir bayt iki kez inmedi: " + m.Indirme.AgdanGelen);

        Console.WriteLine("4) uygulama kapanıp açılınca da sürer; duraklat/sürdür");
        m = Ac(s, dk, ic); m.Hazir(); var a4 = Rast(1200000); D["a.bundle"] = (a4, "Karakter"); var l4 = Yayimla(sk, D, istege: "Canakkale"); s.Sifirla(); ya = "dosya/" + l4.dosyalar["a.bundle"].DepoAdi;
        s.Kural = (y, n) => y == ya && n == 1 ? new Sunucu.Bozma { yavasMs = 15 } : null; r = await m.Denetle(no); var dur = new CancellationTokenSource(); var is4 = m.Guncelle(r.liste, dur.Token);
        while (m.Indirme.Inen < 300000) await Task.Delay(5); dur.Cancel(); var h = await Hata(() => is4); long yarim = m.Indirme.Inen;
        Bak(h != null && h.Tur == HataTuru.Durduruldu && yarim >= 300000 && yarim < 1200000, "duraklatıldı " + yarim); Bak(m.Etkin.surum == l3.surum && m.Bekleyen == null, "yarım sürüm etkinleşmedi");
        m = Ac(s, dk, ic); r = await m.Denetle(no); await m.Guncelle(r.liste, no); Bak(m.Indirme.AgdanGelen == 1200000 - yarim, "yalnız kalan indi: " + m.Indirme.AgdanGelen + " = 1200000-" + yarim); m.Gec(); Bak(m.Etkin.surum == l4.surum && m.Depo.D.deneme == 1, "başlangıçta geçiş"); m.Hazir();

        Console.WriteLine("5) bozuk inen dosya bir kez yeniden iner; hep bozuksa sürüm değişmez");
        D["c.bundle"] = (Rast(310000), "Ses"); var l5 = Yayimla(sk, D, istege: "Canakkale"); s.Sifirla(); string yc = "dosya/" + l5.dosyalar["c.bundle"].DepoAdi;
        s.Kural = (y, n) => y == yc ? new Sunucu.Bozma { boz = true } : null; r = await m.Denetle(no); h = await Hata(() => m.Guncelle(r.liste, no)); Bak(h != null && h.Tur == HataTuru.Dosya && s.Istek[yc] == 2 && m.Etkin.surum == l4.surum, "hep bozuk: Dosya hatası, eski sürüm");
        Bak(!File.Exists(m.Depo.DepoYolu(l5.dosyalar["c.bundle"])), "bozuk dosya depoya girmedi");
        s.Sifirla(); s.Kural = (y, n) => y == yc && n == 1 ? new Sunucu.Bozma { boz = true } : null; await m.Guncelle(r.liste, no); Bak(s.Istek[yc] == 2 && m.Indirme.Inen == 310000, "ikinci iniş sağlam"); m.Gec(); m.Hazir();

        Console.WriteLine("6) sunucu Range bilmiyor, 503, 404, fazla veri, sessizlik, ulaşılamıyor");
        async Task Yeni(string ad, Func<string, Func<string, int, Sunucu.Bozma>> kural, Action<GuncellemeHatasi, string> bak)
        {
            D["c.bundle"] = (Rast(320000), "Ses"); var l = Yayimla(sk, D, istege: "Canakkale"); s.Sifirla(); string y = "dosya/" + l.dosyalar["c.bundle"].DepoAdi; s.Kural = kural(y);
            var q = await m.Denetle(no); var e = await Hata(() => m.Guncelle(q.liste, no)); bak(e, y); s.Kural = (x, n) => null; if (e != null) { await m.Guncelle(q.liste, no); } m.Gec(); m.Hazir(); Bak(m.Etkin.surum == l.surum, ad + ": sonunda etkin");
        }
        await Yeni("aralıksız", y => (x, n) => x == y ? new Sunucu.Bozma { aralikYok = true, kes = n == 1 ? 100000 : -1 } : null, (e, y) => Bak(e == null && s.Istek[y] == 2 && m.Indirme.Inen == 320000, "aralık yok sayılınca baştan, sayaç doğru " + m.Indirme.Inen));
        await Yeni("503", y => (x, n) => x == y && n <= 3 ? new Sunucu.Bozma { durum = 503 } : null, (e, y) => Bak(e == null && s.Istek[y] == 4, "503 yeniden denendi"));
        await Yeni("404", y => (x, n) => x == y ? new Sunucu.Bozma { durum = 404 } : null, (e, y) => Bak(e != null && e.Tur == HataTuru.Dosya && s.Istek[y] == 1, "404 boşuna denenmedi"));
        await Yeni("fazla", y => (x, n) => x == y ? new Sunucu.Bozma { ek = new byte[9] } : null, (e, y) => Bak(e != null && e.Tur == HataTuru.Dosya, "beklenenden büyük"));
        m.Indirme.TakilmaMs = 400; await Yeni("sessiz", y => (x, n) => x == y && n == 1 ? new Sunucu.Bozma { sus = true } : null, (e, y) => Bak(e == null && s.Istek[y] == 2, "susan sunucuda yeniden bağlandı")); m.Indirme.TakilmaMs = 20000;
        s.Sifirla(); s.Kural = (y, n) => new Sunucu.Bozma { durum = 500 }; h = await Hata(() => m.Denetle(no)); Bak(h != null && h.Tur == HataTuru.Ag, "sunucu çökük: Ag");
        s.Sifirla(); File.WriteAllText(sk + "/paket_listesi.json", File.ReadAllText(sk + "/paket_listesi.json").Replace("\"boyut\":320000", "\"boyut\":320001")); h = await Hata(() => m.Denetle(no)); Bak(h != null && h.Tur == HataTuru.Liste, "elle değişmiş liste reddedildi");

        Console.WriteLine("7) açılamayan sürüm iki açılışta geri alınır ve bir daha önerilmez");
        string saglam = m.Etkin.surum; D["b.bundle"] = (Rast(410000), "Silah"); var l7 = Yayimla(sk, D, istege: "Canakkale"); s.Sifirla(); r = await m.Denetle(no); await m.Guncelle(r.liste, no);
        m = Ac(s, dk, ic); Bak(m.Etkin.surum == l7.surum && m.Depo.D.deneme == 1, "1. açılış"); m = Ac(s, dk, ic); Bak(m.Etkin.surum == l7.surum && m.Depo.D.deneme == 2, "2. açılış");
        m = Ac(s, dk, ic); Bak(m.Etkin.surum == saglam && m.Depo.D.kotu.Contains(l7.surum), "3. açılış: son çalışana döndü"); m.Hazir(); r = await m.Denetle(no); Bak(r.sonuc == GuncellemeMotoru.Sonuc.Guncel, "kötü sürüm önerilmez");
        D["b.bundle"] = (Rast(420000), "Silah"); var l8 = Yayimla(sk, D, istege: "Canakkale"); r = await m.Denetle(no); Bak(r.sonuc == GuncellemeMotoru.Sonuc.Var, "düzeltilmiş sürüm önerilir"); await m.Guncelle(r.liste, no); m.Gec(); m.Basarisiz(); Bak(m.Etkin.surum == saglam, "katalog açılamadı: aynı oturumda geri dönüş");

        Console.WriteLine("8) uyum: yeni kod ya da başka Unity isteyen içerik inmez");
        Yayimla(sk, D, kabuk: 2); r = await m.Denetle(no); Bak(r.sonuc == GuncellemeMotoru.Sonuc.UygulamaGerek, "kabuk 2"); Yayimla(sk, D, unity: "6000.4.1f1"); r = await m.Denetle(no); Bak(r.sonuc == GuncellemeMotoru.Sonuc.UygulamaGerek, "başka Unity");

        Console.WriteLine("9) isteğe bağlı harita, silme, bozulan dosyanın onarımı, yeni uygulama");
        D["a.bundle"] = (Rast(100000), "Karakter"); var l9 = Yayimla(sk, D, istege: "Canakkale"); s.Sifirla(); r = await m.Denetle(no); await m.Guncelle(r.liste, no); m.Gec(); m.Hazir();
        Bak(!m.PaketHazir("Canakkale") && m.PaketBoyutu("Canakkale") == 500000, "harita inmemiş, 500000 bayt"); await m.PaketIndir(new[] { "Canakkale" }, no); Bak(m.PaketHazir("Canakkale"), "harita indi");
        string hy = m.Depo.DepoYolu(m.Etkin.dosyalar["h.bundle"]); var bz = File.ReadAllBytes(hy); bz[9] ^= 4; File.WriteAllBytes(hy, bz); m = Ac(s, dk, ic); m.Hazir(); Bak(await m.TamDenetim(true, no) == 1 && !m.PaketHazir("Canakkale"), "sessiz bozulma bulundu");
        r = await m.Denetle(no); Bak(r.sonuc == GuncellemeMotoru.Sonuc.Var && r.dosya == 1, "onarım önerildi"); await m.Guncelle(r.liste, no); Bak(m.PaketHazir("Canakkale") && m.Etkin.surum == l9.surum, "onarıldı");
        m.PaketSil("Canakkale"); Bak(!File.Exists(hy) && Ac(s, dk, ic).Etkin.surum == l9.surum, "silindi, sürüm bozulmadı");
        var ic2 = PaketListesi.Oku(l9.Yaz()); foreach (var d in ic2.dosyalar.Values) if (d.grup != "Canakkale") d.yerel = true; m = Ac(s, dk, ic2); Bak(m.Etkin == ic2 && m.Depo.D.etkin == "", "yeni uygulama: içindeki sürüm"); m.Hazir(); Bak(Directory.GetFiles(dk + "/depo").All(f => l9.dosyalar.Values.Any(d => d.DepoAdi == Path.GetFileName(f))), "eski dosyalar temizlendi");
        File.WriteAllText(dk + "/durum.json", "{bozuk"); m = Ac(s, dk, ic2); Bak(m.Etkin == ic2, "bozuk durum dosyası: oyun yine açılır"); m = Ac(s, dk, ic2);

        D["ada.bundle"] = (Rast(60000), "Ada"); D["ho.bundle"] = (Rast(70000), "HaritaOrtak"); D["arac.bundle"] = (Rast(80000), "Arac"); var lb = PaketListesi.Oku(Yayimla(sk, D, istege: new[] { "Canakkale", "Ada", "HaritaOrtak", "Arac" }).Yaz());
        lb.bag["Ada"] = new List<string> { "HaritaOrtak", "Arac" }; lb.bag["Canakkale"] = new List<string> { "HaritaOrtak" }; File.WriteAllText(sk + "/paket_listesi.json", lb.Yaz()); r = await m.Denetle(no); await m.Guncelle(r.liste, no); m.Gec();
        Bak(m.PaketBoyutu("Ada") == 210000, "bağlı birimler boyuta girer: " + m.PaketBoyutu("Ada")); await m.PaketIndir(new[] { "Ada", "Canakkale" }, no); m.PaketSil("Ada");
        Bak(m.PaketHazir("Canakkale") && m.PaketBoyutu("Ada") == 140000, "silinen haritanın ortak dosyası öbürü için durur: " + m.PaketBoyutu("Ada")); m = Ac(s, dk, ic2); Bak(m.Etkin.surum == lb.surum && m.PaketHazir("Canakkale"), "seçim kalıcı");

        Console.WriteLine("10) hız, kalan süre, liste ve adres denetimi");
        var z = new HizOlcer(); for (int i = 0; i <= 100; i++) z.Ekle(i * 0.1, i * 100000L); Bak(Math.Abs(z.Hiz() - 1e6) < 3e4, "hız " + z.Hiz()); Bak(Math.Abs(z.Kalan(5000000) - 5) < 0.3, "kalan " + z.Kalan(5000000)); Bak(z.Hiz(20) < 5e5, "takılınca düşer"); Bak(HizOlcer.SureYazi(125) == "2 dk 5 sn" && HizOlcer.BoyutYazi(1572864) == "1,5 MB", "yazılar");
        Bak(PaketListesi.Taban("https://a.b/c") == "https://a.b/c/" && PaketListesi.Taban("http://a.b/") == "" && PaketListesi.Taban("https://u:p@a.b/") == "" && PaketListesi.Taban("") == "" && PaketListesi.Taban("http://127.0.0.1:80/x") != "", "adres kuralı");
        foreach (var kt in new[] { "../a.bundle", "a/b.bundle", ".x.bundle", "a.exe", "" }) { bool atti = false; try { PaketListesi.Oku(l9.Yaz().Replace("\"a.bundle\"", "\"" + kt + "\"")); } catch (GuncellemeHatasi) { atti = true; } Bak(atti, "kötü ad reddi: " + kt); }
    }

    static int Main(string[] arg)
    {
        if (arg.Length > 0) { var l = PaketListesi.Oku(File.ReadAllText(arg[0])); Console.WriteLine("liste okundu: " + l.surum + ", " + l.dosyalar.Count + " dosya"); return 0; }   // icerik_paketle_testi.mjs çıktısı
        s_Kok = Path.Combine(Path.GetTempPath(), "sc_guncelleme_" + Environment.ProcessId); Directory.CreateDirectory(s_Kok);
        try { if (!Kos().Wait(80000)) { Console.WriteLine("  KALDI: süre doldu"); s_Kotu++; } }
        catch (Exception e) { Console.WriteLine("  KALDI: " + e); s_Kotu++; }
        finally { Directory.Delete(s_Kok, true); }
        Console.WriteLine("Güncelleme: " + s_N + " denetim, " + s_Kotu + " hatalı"); return s_Kotu == 0 ? 0 : 1;
    }
}
