// Ağ istemcisinin GERÇEK sunucuyla sınaması: iki istemci aynı süreçte, geliştirme sunucusuna bağlanır (canlı sunucuya asla).
// Doğrudan değil ag_testi.sh ile koşulur. Değişkenler: <kapı> <sunucu klasörü> <veri klasörü> <ambar.json> [bölüm]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using SonCephe.Web;
using SonCephe.Web.Ag;
using UnityEngine;

/// <summary>Unity'nin ana iş parçacığı bağlamının karşılığı: bütün devamlar döngüde, tek iş parçacığında çalışır.</summary>
sealed class Ana : SynchronizationContext
{
    readonly Queue<(SendOrPostCallback, object)> q = new Queue<(SendOrPostCallback, object)>();
    public override void Post(SendOrPostCallback d, object s) { lock (q) q.Enqueue((d, s)); }
    public void Kos() { int n; lock (q) n = q.Count; while (n-- > 0) { (SendOrPostCallback d, object s) x; lock (q) x = q.Dequeue(); x.d(x.s); } }
}

sealed class SahteSes : ISesAygiti
{
    public Action<float[]> Parca; public SesKuyrugu Kuyruk; public string Gid;
    public Task<bool> IzinIste() => Task.FromResult(true);
    public bool MikrofonAc(Action<float[]> p) { Parca = p; return true; }
    public void MikrofonKapat() { Parca = null; }
    public void Cal(string g, SesKuyrugu k) { Gid = g; Kuyruk = k; }
    public void Duzey(string g, float d) { }
    public void HepsiniSustur() { Kuyruk = null; }
}

/// <summary>B'nin hattı buradan geçer: sınama hattı gerçek bir ağ kopması gibi (kapanış iletisi olmadan) keser.</summary>
sealed class Vekil
{
    readonly TcpListener d = new TcpListener(IPAddress.Loopback, 0); readonly List<TcpClient> acik = new List<TcpClient>(); readonly int hedef;
    public int Kapi => ((IPEndPoint)d.LocalEndpoint).Port;
    public Vekil(int h) { hedef = h; d.Start(); Task.Run(Kabul); }
    async Task Kabul()
    {
        while (true)
        {
            var a = await d.AcceptTcpClientAsync(); var b = new TcpClient(); await b.ConnectAsync(IPAddress.Loopback, hedef); a.NoDelay = b.NoDelay = true;
            lock (acik) { acik.Add(a); acik.Add(b); }
            _ = Tasi(a, b); _ = Tasi(b, a);
        }
    }
    static async Task Tasi(TcpClient a, TcpClient b) { try { await a.GetStream().CopyToAsync(b.GetStream()); } catch { } a.Close(); b.Close(); }
    public void Kopar() { lock (acik) { foreach (var c in acik) { try { c.Client.LingerState = new LingerOption(true, 0); } catch { } c.Close(); } acik.Clear(); } }
}

/// <summary>Maçtaki sahte oyuncu: konumunu gerçek sürücü gibi her karede yollar.</summary>
sealed class Oyuncu
{
    public AgIstemci C; public Vector3 Yer, Hedef; public float Yon; public bool Hareketli; public int Atis, Silah; public List<string> Olay = new List<string>();
    public CanOlayi Can; public int IsabetN, Olum, Oldurme, Dogum; public float SonIsabet; public MacSonucu Sonuc;
    public void Kare() { if (Hareketli && C.Mac.Durum == MacDurumu.Oyunda) C.Mac.DurumGonder(new YerelDurum { Yer = MacYeri.Yer, Konum = Yer, Yon = Yon, Klip = AgTablo.KlipNo("Rifle_Idle"), Silah = Silah, AtisSayisi = Atis, Arac = -1 }); }
    public async Task Yuru(Vector3 h, float hiz = 6)
    {
        double t = AgSaat.Ms, son = t + (h - Yer).magnitude / hiz * 1000 + 2500; Hedef = h; // yol kapalıysa sunucu geri koyar (duz): süre dolunca bırakılır
        while ((h - Yer).magnitude > .02f && AgSaat.Ms < son) { double s = AgSaat.Ms; float dt = (float)(s - t) / 1000; t = s; var f = h - Yer; float u = Mathf.Min(f.magnitude, hiz * dt); Yer += f.normalized * u; if (f.sqrMagnitude > .01f) Yon = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; await Task.Yield(); }
    }
}

static class AgTesti
{
    static int gec, kal; static string adim = ""; static string bolum = "";
    static readonly Ana ana = new Ana();
    static readonly List<AgIstemci> hepsi = new List<AgIstemci>();
    static readonly List<Oyuncu> oyuncular = new List<Oyuncu>();
    static string kapi, sunucu, veri; static Vekil vekil;

    static bool D(string ad, bool ok, object ek = null) { if (ok) gec++; else kal++; adim = ad; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + (AgSaat.Ms / 1000).ToString("000 ") + bolum + ad + (ek == null ? "" : ": " + ek)); return ok; }
    static async Task<bool> Bekle(Func<bool> f, int ms = 6000) { double son = AgSaat.Ms + ms; while (!f()) { if (AgSaat.Ms > son) return false; await Task.Yield(); } return true; }
    static async Task Uyu(int ms) { double son = AgSaat.Ms + ms; while (AgSaat.Ms < son) await Task.Yield(); }
    static string Skor(AgIstemci c) => c.Mac.Arena.Skor0 + "-" + c.Mac.Arena.Skor1;
    static async Task<string> Kod(Task t) { try { await t; return "ok"; } catch (AgHata h) { return h.Kod; } }

    static AgIstemci Yeni(IDepo kasa, string ad, int k = 0)
    {
        if (!AgAdres.Coz("ws://127.0.0.1:" + (k > 0 ? k.ToString() : kapi), true, out var a, out var n)) throw new Exception(n);
        var c = new AgIstemci(a, kasa, new BellekDepo(), Environment.GetEnvironmentVariable("AG_GUNLUK") == "1" ? s => Console.WriteLine("   [" + ad + "] " + s) : (Action<string>)null);
        c.Baglanti.Bilinmeyen += (t, m) => Console.WriteLine("   BİLİNMEYEN ileti [" + ad + "]: " + t);
        c.Mac.Bilinmeyen += k => { Console.WriteLine("   BİLİNMEYEN maç iletisi [" + ad + "]: " + k); kal++; };
        hepsi.Add(c);
        return c;
    }
    static int Node(params string[] a)
    {
        var p = new ProcessStartInfo("node") { WorkingDirectory = sunucu, RedirectStandardOutput = true, RedirectStandardError = true };
        foreach (var x in a) p.ArgumentList.Add(x);
        p.Environment["DATA_DIR"] = veri;
        using var s = Process.Start(p); string o = s.StandardOutput.ReadToEnd() + s.StandardError.ReadToEnd(); s.WaitForExit();
        if (s.ExitCode != 0) Console.WriteLine("   " + o.Trim());
        return s.ExitCode;
    }

    static int Main(string[] a)
    {
        kapi = a[0]; sunucu = a[1]; veri = a[2];
        SynchronizationContext.SetSynchronizationContext(ana);
        vekil = new Vekil(int.Parse(kapi));
        var t = Hepsi(a[3], a.Length > 4 ? a[4] : "");
        long kare = 0;
        // bekçi: sınama 60 sn ilerlemezse nerede kaldığını yazar ve çıkar
        new Thread(() => { int sn = 0, on = -1; long k0 = 0; while (true) { Thread.Sleep(1000); int n = gec + kal; if (n != on) { on = n; sn = 0; k0 = kare; continue; } if (++sn < 60) continue; Console.WriteLine($"TAKILDI: {bolum} 60 sn'dir ilerleme yok, bu sürede {kare - k0} kare; adım {adim}"); foreach (var o in oyuncular) Console.WriteLine($"   yer {o.Yer} hedef {o.Hedef} durum {o.C.Mac.Durum} bağlı {o.C.Baglanti.Bagli} olay {string.Join(",", o.Olay.Distinct())}"); Environment.Exit(3); } }) { IsBackground = true }.Start();
        while (!t.IsCompleted) { foreach (var c in hepsi.ToArray()) c.Guncelle(); foreach (var o in oyuncular) o.Kare(); ana.Kos(); kare++; Thread.Sleep(8); }
        if (t.IsFaulted) { kal++; Console.WriteLine("KALDI beklenmeyen hata: " + t.Exception.InnerException); }
        foreach (var c in hepsi) c.Dispose();
        Console.WriteLine($"SONUÇ: {gec} geçti, {kal} kaldı ({kare} kare)");
        return kal == 0 ? 0 : 1;
    }

    static async Task Hepsi(string ambarJson, string sec)
    {
        var kasaA = new BellekDepo(); var kasaB = new BellekDepo();
        AgIstemci A = Yeni(kasaA, "A"), B = Yeni(kasaB, "B", vekil.Kapi);
        string ek = (DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 100000).ToString(), adA = "AgA_" + ek, adB = "AgB_" + ek, sfA = "gizliA77", sfB = "gizliB77";

        // ---------------------------------------------------------------- hesap
        bolum = "hesap/ ";
        var d = await A.Hesap.SunucuDurumu(); D("sunucu durumu", d.Surum > 0, "sürüm " + d.Surum + ", LiveKit " + d.LiveKit);
        D("zayıf şifre istemcide durur", await Kod(A.Kayit(adA, "123", "123", true)) != "ok");
        D("koşul onayı olmadan kayıt yok", await Kod(A.Kayit(adA, sfA, sfA, false)) != "ok");
        await A.Kayit(adA, sfA, sfA, true); await B.Kayit(adB, sfB, sfB, true);
        D("iki hesap açıldı", await Bekle(() => A.Baglanti.Bagli && B.Baglanti.Bagli && A.Hesap.Bilgi.Gid.Length == 9 && B.Hesap.Bilgi.Gid.Length == 9), A.Hesap.Bilgi?.Gid + " " + B.Hesap.Bilgi?.Gid);
        D("aynı adla ikinci kayıt reddedilir", await Kod(Yeni(new BellekDepo(), "C").Kayit(adA, sfA, sfA, true)) != "ok");
        D("yanlış şifre reddedilir", await Kod(Yeni(new BellekDepo(), "C").Giris(adA, "yanlis99")) != "ok");
        D("kasada şifre yok", !string.Join("|", new[] { "sc_oturum", "oturum", "sc_yt" }.Select(k => kasaA.Oku(k) ?? "")).Contains(sfA) && A.Hesap.AnahtarVar);
        D("başlangıç UC'si sunucudan", A.Cuzdan.Biliniyor && A.Cuzdan.Uc == 560, A.Cuzdan.Uc);
        D("saat eşleme ve gecikme", await Bekle(() => A.Baglanti.SaatVar && A.Baglanti.PingMs >= 0, 9000) && Math.Abs(A.Baglanti.SunucuSaati - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) < 60, "ping " + A.Baglanti.PingMs + " ms, fark " + A.Baglanti.SaatFarki.ToString("0.0"));
        string kod = await A.Hesap.KurtarmaKodu(sfA); D("kurtarma kodu", kod.Length >= 8 && A.Hesap.Bilgi.KurtarmaVar);
        A.Profil.Ad = "Kaptan"; A.Profil.Karakter = "Elif"; await A.ProfilKaydet();

        // yeni istemci aynı kasayla: şifre sormadan girer
        A.Dispose(); hepsi.Remove(A); A = Yeni(kasaA, "A2"); await A.Surdur();
        D("kasadaki oturumla giriş", await Bekle(() => A.Baglanti.Bagli && A.Hesap.Bilgi != null && A.Hesap.Bilgi.Ad == adA) && A.Profil.Ad == "Kaptan" && A.Profil.Karakter == "Elif", A.Profil.Ad + " " + A.Profil.Karakter);
        await A.Cikis(); D("çıkış: anahtar silindi, hat kapandı", !A.Hesap.AnahtarVar && !A.Baglanti.Bagli && await Kod(A.Surdur()) != "ok");
        sfA = "yeniSifre88"; await A.Kurtar(adA, kod, sfA); D("kurtarma koduyla yeni şifre", await Bekle(() => A.Baglanti.Bagli));
        await A.Hesap.SifreDegistir(sfA, sfA + "x"); D("şifre değişti, oturum sürüyor", await Kod(A.Hesap.Yenile()) == "ok"); sfA += "x";
        // aynı hesap ikinci cihazda: ilki düşer
        BaglantiSonu? son = null; A.OturumBitti += (s, m) => son = s; var A3 = Yeni(new BellekDepo(), "A3"); await A3.Giris(adA, sfA);
        D("başka cihazda açılınca ilk cihaz düşer", await Bekle(() => son != null) && !A.Baglanti.Bagli, son); hepsi.Remove(A); A = A3;
        string gA = A.Hesap.Bilgi.Gid, gB = B.Hesap.Bilgi.Gid;

        // ---------------------------------------------------------------- arkadaş
        bolum = "arkadaş/ ";
        var bul = await A.Arkadaslar.Bul(adB); D("oyuncu arama", bul != null && bul.Gid == gB, bul?.Ad);
        await Bekle(() => B.Arkadaslar.Cevrimici.ContainsKey(gA) || A.Arkadaslar.Cevrimici.ContainsKey(gB), 3000);
        D("istek gitti", A.Arkadaslar.IstekYolla(gB) && A.Arkadaslar.IstekGitti(gB));
        var gl = new List<LobiKisi>(); D("istek karşıya ulaştı", await Bekle(() => { B.Arkadaslar.GelenIstekler(gl); return gl.Any(x => x.Gid == gA); }, 9000));
        B.Arkadaslar.Kabul(gA); D("iki tarafta da arkadaş", await Bekle(() => A.Arkadaslar.Arkadas(gB) && B.Arkadaslar.Arkadas(gA), 9000));
        D("varlık: çevrimiçi görünür", await Bekle(() => A.Arkadaslar.Kisi(gB) is LobiKisi k && k.Cevrimici));

        // ---------------------------------------------------------------- sohbet
        bolum = "sohbet/ "; SohbetIletisi oz = null; string kim = null; B.Sohbet.OzelGeldi += (g, m) => { kim = g; oz = m; };
        await A.Sohbet.GenelYaz("Selam cephe"); D("genel ileti", await Bekle(() => B.Sohbet.Genel.Any(m => m.Gonderen == gA && m.Metin == "Selam cephe")));
        await A.Sohbet.OzelYaz(gB, "Hazır mısın? \"evet\" \\ ğüşiöç"); D("özel ileti", await Bekle(() => oz != null) && kim == gA && oz.Metin == "Hazır mısın? \"evet\" \\ ğüşiöç" && B.Sohbet.OzelOkunmamis == 1, oz?.Metin);
        B.Sohbet.KanalAc(gA); D("okundu", await Bekle(() => B.Sohbet.OzelOkunmamis == 0));
        await B.Sohbet.Engelle(gA); D("engelleyince ileti gitmez", await Kod(A.Sohbet.OzelYaz(gB, "duyuyor musun")) != "ok" && B.Sohbet.Engelliler.ContainsKey(gA)); await B.Sohbet.EngelKaldir(gA); D("engel kalktı", !B.Sohbet.Engelliler.ContainsKey(gA));
        D("engellenen arkadaşlıktan çıkar", await Bekle(() => !A.Arkadaslar.Arkadas(gB) && !B.Arkadaslar.Arkadas(gA), 9000));
        A.Arkadaslar.IstekYolla(gB); await Bekle(() => { B.Arkadaslar.GelenIstekler(gl); return gl.Any(x => x.Gid == gA) || B.Arkadaslar.Arkadas(gA); }, 6000); if (!B.Arkadaslar.Arkadas(gA)) B.Arkadaslar.Kabul(gA); D("yeniden arkadaş", await Bekle(() => A.Arkadaslar.Arkadas(gB) && B.Arkadaslar.Arkadas(gA), 9000));

        // ---------------------------------------------------------------- klan
        bolum = "klan/ "; string klanAd = "Cephe" + ek;
        await A.Klan.Kur(new KlanBicimi { Ad = klanAd, Etiket = "CPH", Aciklama = "sınama", Tur = "acik", Logo = new[] { 1, 2, 3 } }); D("kuruldu", A.Klan.Benim != null && A.Klan.Benim.Ad == klanAd && A.Klan.Benim.Uyeler.Length == 1, A.Klan.Benim?.Id);
        D("arama", (await B.Klan.Ara(klanAd)).Any(k => k.Ad == klanAd)); await A.Klan.DavetEt(gB); D("davet ulaştı", await Bekle(() => B.Klan.GelenDavetler.Length == 1));
        await B.Klan.Katil(A.Klan.Benim.Id); D("katıldı", B.Klan.Benim != null && await Bekle(() => A.Klan.Benim.Uyeler.Length == 2));
        SohbetIletisi ki = null; B.Klan.IletiGeldi += m => ki = m; await A.Klan.Yaz("klan sınaması"); D("klan yazışması", await Bekle(() => ki != null) && ki.Metin == "klan sınaması"); var sr = await A.Klan.Siralama(true); D("klan sıralaması", sr.liste != null, sr.liste?.Length + " klan");
        await B.Klan.Ayril(); D("ayrıldı", B.Klan.Benim == null && await Bekle(() => A.Klan.Benim.Uyeler.Length == 1));

        // ---------------------------------------------------------------- UC, RP, şans
        bolum = "uc-rp/ "; D("yönetici yapıldı (yetki.js)", Node("yetki.js", "yonetici", "ver", gA) == 0);
        await B.Rp.Yenile(); D("RP açık", B.Rp.Durum == RpDurumu.Acik && B.Rp.PremiumOduller.Length > 0 && B.Rp.Fiyat == 660 && B.Rp.SeviyeFiyati == 50, $"sezon {B.Rp.SezonNo} \"{B.Rp.SezonAdi}\", {B.Rp.Gunluk.Length} günlük, {B.Rp.Haftalik.Length} hafta, {B.Rp.UcretsizOduller.Length}+{B.Rp.PremiumOduller.Length} ödül");
        D("UC yetmeyince RP açılmaz", await Kod(B.Rp.PremiumAc()) == "uc" && !B.Rp.Premium && B.Cuzdan.Uc == 560, B.Cuzdan.Uc);
        D("1 seviye 50 UC", await B.Rp.SeviyeAl(1) >= 0 && B.Cuzdan.Uc == 510 && B.Rp.Seviye == 1, $"seviye {B.Rp.Seviye}, UC {B.Cuzdan.Uc}");
        var t1 = B.Rp.SeviyeAl(1); var t2 = Kod(B.Rp.SeviyeAl(1)); await Kod(t1); await t2; D("çift basış bir kez çeker", B.Cuzdan.Uc == 460 && B.Rp.Seviye == 2, $"seviye {B.Rp.Seviye}, UC {B.Cuzdan.Uc}");
        int us = 0; for (int i = 1; i <= 2 && us == 0; i++) if (B.Rp.OdulAlinabilir(false, i)) us = i;
        if (us > 0) { var o = await B.Rp.OdulAl(false, us); D("ücretsiz ödül", o.Length == 1 && B.Rp.AlinanUcretsiz.Contains(us), "seviye " + us + " " + B.Rp.UcretsizOduller[us]?.Ad); D("aynı ödül ikinci kez alınmaz", await Kod(B.Rp.OdulAl(false, us)) != "ok"); } else D("ücretsiz ödül", false, "1-2. seviyede alınabilir ücretsiz ödül yok");
        D("RP'siz premium ödül alınmaz", await Kod(B.Rp.OdulAl(true, 1)) == "premium"); D("bitmemiş görev alınmaz", await Kod(B.Rp.GorevAl(B.Rp.Gunluk.First(g => g.Durum == 0).Anahtar)) != "ok");
        await B.Uc.Yenile(); int pk = Array.FindIndex(B.Uc.Paketler, p => p.Uc + p.Hediye >= 700); (bool ok, int uc)? on = null; B.Uc.TalepSonuclandi += (o, u) => on = (o, u); bool yt = false; A.Uc.YeniTalep += (n, p, s) => yt = true; long once = B.Cuzdan.Uc;
        await B.Uc.TalepAc(pk); D("talep UC vermez", B.Cuzdan.Uc == once && B.Uc.Talepler.Length == 1 && B.Uc.Talepler[0].Durum == UcTalepDurumu.Bekliyor); D("yöneticiye haber", await Bekle(() => yt)); D("yetkisiz onaylayamaz", await Kod(B.Uc.Onayla(B.Uc.Talepler[0].No)) != "ok" && B.Cuzdan.Uc == once);
        var bt = await A.Uc.BekleyenTalepler(); D("bekleyen talepler", bt.Length == 1 && bt[0].Gid == gB); await A.Uc.Onayla(bt[0].No); D("onaylanınca UC geldi", await Bekle(() => on != null && B.Cuzdan.Uc > once) && on.Value.ok, once + " → " + B.Cuzdan.Uc);
        once = B.Cuzdan.Uc; await B.Rp.PremiumAc(); D("RP 660 UC ile açıldı", B.Rp.Premium && B.Cuzdan.Uc == once - 660, once + " → " + B.Cuzdan.Uc); D("ikinci kez satılmaz", await Kod(B.Rp.PremiumAc()) != "ok" && B.Cuzdan.Uc == once - 660);
        int hk = B.Profil.Haklar.Count; var po = await B.Rp.OdullerinHepsiniAl(); D("bütün hazır ödüller", po.Length > 0 && !B.Rp.OdulAlinabilir(true, 1) && !B.Rp.OdulAlinabilir(true, 2), string.Join(",", po.Select(x => (x.premium ? "p" : "u") + x.seviye)) + $"; hak {hk} → {B.Profil.Haklar.Count}");
        int pu = B.Rp.Puan; if (B.Rp.Gunluk.Concat(B.Rp.SezonGorevleri).Any(g => g.Durum == 1)) { int gp = await B.Rp.GorevlerinHepsiniAl(); D("biten görevlerin puanı", gp > 0 && B.Rp.Puan == pu + gp, "+" + gp); }
        await B.Sans.Yenile(); once = B.Cuzdan.Uc; if (once >= B.Sans.TekFiyat) { var s = await B.Sans.Cevir(1); D("şans sandığı", s.Length == 1 && B.Cuzdan.Uc == once - B.Sans.TekFiyat + s[0].Uc + s[0].Iade, $"{s[0].Esya ?? s[0].Uc + " UC"}, {once} → {B.Cuzdan.Uc}"); } else D("şans sandığı", false, "UC yetmedi");
        B.Profil.Ham["uc"] = 999999; await Uyu(50); B.Profil.Isaretle(); await B.ProfilKaydet(); long gercek = B.Cuzdan.Uc; await B.Sans.Yenile(); D("profile yazılan uydurma UC sunucuya geçmez", B.Cuzdan.Uc == gercek);

        // ---------------------------------------------------------------- rütbe, kart, salon, bildirim
        bolum = "profil/ "; await A.Rutbe.Yenile(); D("rütbe", A.Rutbe.SezonNo > 0 && A.Rutbe.Modlar.Count == 6, "sezon " + A.Rutbe.SezonNo); var si = await A.Rutbe.SiralamaAl("genel"); D("sıralama", si.Satirlar != null, si.Satirlar?.Length);
        D("oyuncu kartı", (await A.Istatistik.Kart(gB)).Kisi.Gid == gB); var pr = await A.Istatistik.ProfilAl(gB); D("başkasının profili", pr.Gid == gB, pr.Ad); D("beğeni", await A.Istatistik.Begen(gB) == 1); await A.Istatistik.HediyeYolla(gB, "cicek"); D("hediye", await Bekle(() => true) && (await B.Istatistik.Salonum()).Populerlik > 0); D("bayrak", await A.Istatistik.BayrakSec("tr") == "tr" && A.Hesap.Bilgi.Ulke == "tr");
        string bk = await Kod(B.Bildirme.Bildir(gA, BildirimNedeni.Hile, "sınama")); D("birlikte oynamadan bildirim reddedilir", bk == "mac", bk);
        var bl = await Kod(B.Bildirme.Liste()); D("yetkisiz bildirim listesi göremez", bl != "ok", bl); D("yönetici listesi", (await A.Bildirme.Liste()).Yonetici);
        await A.Bildirme.HediyeGonder(gB, new[] { "d.karbon" }); D("yönetici hediyesi hak olarak geldi", await Bekle(() => B.Profil.HakVar("d.karbon")));

        A.OlcumYolla(new Dictionary<string, object> { ["fps"] = 59.94, ["dus"] = 41.5, ["takilma"] = 3, ["sn"] = 60, ["gpu"] = "Sınama GPU", ["ist"] = "unity" }); string of = Path.Combine(veri, "olcum.json"); D("akıcılık ölçümü sunucuya yazıldı", await Bekle(() => File.Exists(of), 9000) && File.ReadAllText(of).Contains("59.94") && File.ReadAllText(of).Contains("Sınama GPU"));

        // ---------------------------------------------------------------- takım
        bolum = "takım/ "; TakimDaveti td = null; B.Lobi.DavetGeldi += x => td = x;
        A.Lobi.SecimYaz(new KisiSecimi { Ad = "Kaptan", Karakter = "Elif", Silah = "M416" }); B.Lobi.SecimYaz(new KisiSecimi { Ad = "Yoldaş", Karakter = "Elif", Silah = "AKM" });
        A.Lobi.Harita = "ambar"; A.Lobi.Mod = "manga"; await A.Lobi.DavetEt(gB); D("davet", await Bekle(() => td != null) && td.Gid == gA, td?.Takim); B.Lobi.DavetYanitla(td, true);
        D("ikisi aynı takımda", await Bekle(() => A.Lobi.KisiSayisi == 2 && B.Lobi.KisiSayisi == 2 && B.Lobi.TakimKodu == A.Lobi.TakimKodu, 9000) && A.Lobi.BenLider && !B.Lobi.BenLider, A.Lobi.TakimKodu); D("liderin seçimi görünür", await Bekle(() => B.Lobi.GecerliHarita == "ambar"), B.Lobi.GecerliHarita + " " + B.Lobi.GecerliMod);
        D("üyenin kişiliği görünür", await Bekle(() => A.Lobi.Uyeler.Any(u => u.Gid == gB && u.Karakter == "Elif" && u.Silah == "AKM")), string.Join(" | ", A.Lobi.Uyeler.Select(u => u.Gid + " " + u.Ad + " " + u.Karakter + " " + u.Silah))); B.Lobi.Hazir = true; D("hazır", await Bekle(() => A.Lobi.Uyeler.Any(u => u.Gid == gB && u.Hazir)));
        await A.Lobi.LiderlikDevret(gB); D("liderlik devri", await Bekle(() => B.Lobi.BenLider && !A.Lobi.BenLider)); await B.Lobi.LiderlikDevret(gA); await Bekle(() => A.Lobi.BenLider); D("üye maç açamaz", await Kod(B.Eslesme.Ara()) == "lider");

        // ---------------------------------------------------------------- takım sesi (sunucu üzerinden aktarma)
        bolum = "ses/ "; var sA = new SahteSes(); var sB = new SahteSes(); A.Ses.Aygit = sA; B.Ses.Aygit = sB; A.Ses.TakimAc(true); B.Ses.TakimAc(true); D("yol: aktarma", await Bekle(() => A.Ses.Tur == SesTuru.Aktarma && B.Ses.Tur == SesTuru.Aktarma), A.Ses.Tur + " " + A.Ses.Hata);
        D("mikrofon izinle açılır", await A.Ses.MikrofonAc() && await Bekle(() => sA.Parca != null)); var tn = new float[SesKodek.Parca]; double vs0 = AgSaat.Ms; int pn = 0; while (pn < 30) { if (AgSaat.Ms - vs0 < pn * 40) { await Task.Yield(); continue; } for (int i = 0; i < tn.Length; i++) tn[i] = Mathf.Sin((pn * tn.Length + i) * .12f) * .4f; sA.Parca(tn); pn++; }
        D("arkadaş duyar, konuşan görünür", await Bekle(() => sB.Kuyruk != null, 2000) && B.Ses.Konusuyor(gA) && sB.Gid == gA && !B.Ses.Konusuyor(gB)); var dy = new float[4000]; sB.Kuyruk?.Oku(dy, dy.Length, 1); float tepe = 0; foreach (float v in dy) tepe = Mathf.Max(tepe, Mathf.Abs(v)); D("ses düzeyi korunur", tepe > .3f && tepe < .5f, tepe.ToString("0.00"));
        A.Ses.MikrofonKapat(); D("mikrofon kapanınca aygıt bırakılır", sA.Parca == null); A.Ses.TakimAc(false); B.Ses.TakimAc(false);

        var oA = Bagla(A); var oB = Bagla(B); if (sec == "lobi") return;

        // ---------------------------------------------------------------- eşleşme ile Ambar
        bolum = "eşleşme/ "; B.Lobi.Hazir = true; await Uyu(700); MacBaslangic bB = null; B.Mac.Basladi += b => bB = b;
        var bA = await A.Eslesme.Ara(true); D("Ambar maçı başladı, ikisi aynı takımda", await Bekle(() => bB != null) && bA.MacNo == bB.MacNo && bA.Harita == "ambar" && bA.Takim == bB.Takim && bA.Ben != bB.Ben, $"maç {bA.MacNo}, {bA.Kisiler.Count} kişi, takım boyu {bA.TakimBoyu}"); D("lobi: maçta görünür", A.Lobi.Macta, A.Mac.Durum);
        await Dogdur(oA, oB); D("arena fazı", await Bekle(() => A.Mac.Arena.Faz == "oyna", 25000), A.Mac.Arena.Faz); await Uyu(1500);
        D("takım arkadaşı görüntüde", A.Mac.AnlikKisi(bB.Ben) != null && B.Mac.AnlikKisi(bA.Ben) != null); D("botlar görüntüde", A.Mac.Kisiler.Count(k => k.Bot && A.Mac.AnlikKisi(k.No) != null) > 0);
        if (Environment.GetEnvironmentVariable("AG_GUNLUK") == "1") Console.WriteLine($"   A durum {A.Mac.Durum} ben {A.Mac.Ben} giden {A.Mac.GidenKonum} yer {oA.Yer} bağlı {A.Baglanti.Bagli}; B'de A: {B.Mac.AnlikKisi(bA.Ben)?.Konum} yer {B.Mac.AnlikKisi(bA.Ben)?.Yer}; olay {string.Join(",", oA.Olay)}");
        await Izle(oB, oA, "yürüyen arkadaş akıcı");
        A.Mac.MikrofonYaz(true); D("takım durumu: mikrofon işareti", await Bekle(() => B.Mac.Uye(bA.Ben)?.Mikrofon == true, 3000)); A.Mac.MikrofonYaz(false);
        B.Mac.Birak(); A.Mac.Birak(); D("maçtan çıkıldı", A.Mac.Durum == MacDurumu.Yok && await Bekle(() => !A.Lobi.Macta && !B.Lobi.Macta)); B.Lobi.TakimdanAyril(); D("takımdan ayrıldı", await Bekle(() => A.Lobi.KisiSayisi <= 1 && B.Lobi.KisiSayisi <= 1, 9000));

        // ---------------------------------------------------------------- özel oda: karşı takımlar
        bolum = "oda/ "; await Uyu(500); OdaDaveti od = null; B.OzelOda.DavetGeldi += x => od = x; await A.OzelOda.Kur("ambar", "manga", false, "1234"); D("oda kuruldu", A.OzelOda.Oda != null, A.OzelOda.Oda?.No);
        D("yanlış şifre", await Kod(B.OzelOda.Gir(A.OzelOda.Oda.No, "9")) != "ok"); await A.OzelOda.DavetEt(gB); D("davet", await Bekle(() => od != null)); await B.OzelOda.Gir(A.OzelOda.Oda.No, "1234"); await B.OzelOda.YerDegistir(1, 0); D("karşı takıma geçti", await Bekle(() => A.OzelOda.Oda.Oyuncular.Any(o => o.Kisi.Gid == gB && o.Takim == 1)));
        bB = null; MacBaslangic b2 = null; A.Mac.Basladi += b => b2 = b; await A.OzelOda.Baslat(); D("maç başladı, karşı takımlar", await Bekle(() => bB != null && b2 != null, 15000) && bB.MacNo == b2.MacNo && bB.Takim != b2.Takim, $"takım {b2?.Takim} / {bB?.Takim}");
        await Dogdur(oA, oB); D("oyun fazı", await Bekle(() => A.Mac.Arena.Faz == "oyna", 25000)); int iA = A.Mac.Ben, iB = B.Mac.Ben;
        D("doğuş kenarları karşılıklı", Mathf.Abs(oA.Yer.x - oB.Yer.x) > 45, oA.Yer + " " + oB.Yer);

        bolum = "çatışma/ ";
        // masadan silah
        var masa = JsonBelge.Coz(File.ReadAllText(ambarJson)).Kok["masa"]; string id = null; Vector3 my = default; for (int i = 0; i < masa.Adet; i++) if (masa[i][0].Metin() == "w_M416") { var y = WebKoordinat.Nokta((float)masa[i][1].Sayi(), (float)masa[i][2].Sayi(), (float)masa[i][3].Sayi()); if ((y - oA.Yer).magnitude < 12 || id == null) { id = "t" + i; my = y; } }
        AmbarMasasi? ms = null; A.Mac.MasadanAlindi += m => ms = m; var onu = new Vector3(my.x - Mathf.Sign(my.x) * 1.6f, oA.Yer.y, my.z); await oA.Yuru(onu); await Uyu(300); A.Mac.EsyaAl(id, true); D("masadan M416", await Bekle(() => ms != null, 3000), ms?.Silah + " " + ms?.Adet + " mermi"); if (ms != null) oA.Silah = AgTablo.SilahNo("M416");

        // iki yandan ortada buluşma (yollar: sunucu/ambarmac.js YOL)
        float ya = Mathf.Sign(oA.Yer.x), yb = -ya; float yk = oA.Yer.y; Vector3 N(float x, float z) => new Vector3(x, yk, z);
        // web ekseninde 0. takım (-20.6,14)(-12,14.6)(-5.4,15.4); 1. takım (20.6,14)(12,14.6)(1.4,12.6). Unity'de x ters.
        await Task.WhenAll(Yol(oA, N(ya * 27, 13), N(ya * 20.6f, 14), N(ya * 12, 14.6f), N(ya * 6.5f, 14.8f)), Yol(oB, N(yb * 27, 13), N(yb * 20.6f, 14), N(yb * 12, 14.6f), N(yb * 3, 14.2f)));
        await Uyu(500); var gB2 = A.Mac.AnlikKisi(iB); D("rakip görüntüde, yeri doğru", gB2 != null && gB2.Oku(AgSaat.Ms, .016, out var gy, out _) && (gy - oB.Yer).magnitude < .6f, gB2 == null ? "yok" : (gB2.Konum - oB.Yer).magnitude.ToString("0.00") + " m"); D("yer düzeltmesi gelmedi", !oA.Olay.Contains("yer") && !oB.Olay.Contains("yer"));
        float can0 = 100; int za = oB.Can.Zirh; bool ilkOlum = await Ates(oA, oB, 9000); D("ateş: isabet ve hasar sunucudan", oA.IsabetN > 0 && oB.Can.Can < can0, $"{oA.IsabetN} isabet, son {oA.SonIsabet}, can {oB.Can.Can}, zırh {za} → {oB.Can.Zirh}");
        D("ölüm iki tarafta", ilkOlum && await Bekle(() => oB.Olum == 1 && oA.Oldurme == 1)); D("skor", await Bekle(() => A.Mac.Arena.Skor0 + A.Mac.Arena.Skor1 >= 1), Skor(A));
        double t0 = AgSaat.Ms; oB.Hareketli = false; int dg = oB.Dogum; D("yeniden doğdu", await Bekle(() => oB.Dogum > dg, 9000), ((AgSaat.Ms - t0) / 1000).ToString("0.0") + " sn"); oB.Hareketli = true; D("karşı taraf doğuşu gördü", await Bekle(() => oA.Olay.Contains("dogan"), 2000)); await Uyu(600); D("doğan rakip yeni yerinde", A.Mac.AnlikKisi(iB) is AgKisi q2 && q2.Sag && (q2.Konum - oB.Yer).magnitude < 1.5f, (A.Mac.AnlikKisi(iB).Konum - oB.Yer).magnitude.ToString("0.00") + " m");

        // ---------------------------------------------------------------- kopma ve dönüş
        bolum = "dönüş/ "; MacBaslangic dn = null; B.Mac.GeriDonuldu += b => dn = b; var yer0 = oB.Yer; vekil.Kopar(); D("hat koptu", await Bekle(() => !B.Baglanti.Bagli, 4000)); D("kendiliğinden bağlandı", await Bekle(() => B.Baglanti.Bagli, 15000)); await Bekle(() => dn != null, 6000);
        D("aynı maça döndü", dn != null && dn.MacNo == bB.MacNo && dn.Donus != null && B.Mac.Acik, dn == null ? "gelmedi" : $"yer farkı {(dn.Donus.Konum - yer0).magnitude:0.00} m, can {dn.Donus.KalanCan}"); long gk = B.Mac.GidenKonum; await Uyu(800); D("konum göndermeyi sürdürüyor", B.Mac.GidenKonum > gk);
        // uygulama kapanıp açıldı: yeni istemci, sunucu maçı önerir
        B.Dispose(); hepsi.Remove(B); oyuncular.Remove(oB); var B2 = Yeni(kasaB, "B2", vekil.Kapi); oB = Bagla(B2); SurenMac sm = null; B2.Mac.DonusOnerisi += x => sm = x; dn = null; B2.Mac.GeriDonuldu += b => dn = b; await B2.Surdur(); D("açılışta süren maç önerisi", await Bekle(() => sm != null), sm?.Harita + " " + sm?.Faz); if (B2.Mac.SurenMac != null) await B2.Eslesme.Don(); D("yeni uygulamadan maça dönüş", await Bekle(() => B2.Mac.Acik, 6000)); B = B2; await Dogdur(oB); iB = B.Mac.Ben;

        // ---------------------------------------------------------------- maç sonu (AMBAR_HEDEF öldürme)
        bolum = "sonuç/ "; oB.Olay.Clear(); oA.Olay.Clear(); double sn = AgSaat.Ms + 60000;
        while (oA.Sonuc == null && AgSaat.Ms < sn)
        {
            if (oB.Can.Can > 0 && B.Mac.Durum == MacDurumu.Oyunda && !oB.Olay.Contains("bekle")) { oB.Hareketli = true; await Yol(oB, N(yb * 26.5f, oB.Yer.z), N(yb * 26.5f, 13), N(yb * 20.6f, 14), N(yb * 12, 14.6f), N(yb * 3, 14.2f)); await Uyu(250); await Ates(oA, oB, 7000); oB.Hareketli = false; int g0 = oB.Dogum; await Bekle(() => oB.Dogum > g0 || oA.Sonuc != null, 9000); }
            else await Uyu(100);
        }
        await Bekle(() => oB.Sonuc != null, 6000);
        D("maç sonucu iki tarafa geldi", oA.Sonuc != null && oB.Sonuc != null, oA.Sonuc == null ? "gelmedi, skor " + Skor(A) : $"yer {oA.Sonuc.Yer}/{oB.Sonuc?.Yer}, öldürme {oA.Sonuc.Oldurme}, XP {oA.Sonuc.Xp}"); D("arena tablosu", A.Mac.Arena.Skor0 + A.Mac.Arena.Skor1 >= 3, Skor(A));
        A.Mac.Birak(); B.Mac.Birak(); await Uyu(400); var kr = await Kod(B.Bildirme.Bildir(gA, BildirimNedeni.Hile, "sınama")); D("birlikte oynanınca bildirim", kr == "ok", kr);
        if (sec == "ambar") return;

        // ---------------------------------------------------------------- büyük harita: takım, eşya, bomba, kaldırma, çanta
        bolum = "çanakkale/ "; td = null; B.Lobi.DavetGeldi += x => td = x; await Uyu(600); A.Lobi.Harita = "canakkale"; A.Lobi.Mod = "manga"; await A.Lobi.DavetEt(gB); await Bekle(() => td != null); B.Lobi.DavetYanitla(td, true); await Bekle(() => A.Lobi.KisiSayisi == 2 && B.Lobi.KisiSayisi == 2, 9000); B.Lobi.Hazir = true;
        bB = null; B.Mac.Basladi += b => bB = b; SavasBilgisi sv = null; A.Mac.SavasBasladi += x => sv = x; double b0 = AgSaat.Ms; bA = await A.Eslesme.Ara(true);
        D("maç başladı", await Bekle(() => bB != null) && bA.Harita == "canakkale" && bA.MacNo == bB.MacNo && bA.Takim == bB.Takim, $"{(AgSaat.Ms - b0) / 1000:0.0} sn, {bA.Kisiler.Count} kişi, faz {bA.Faz}, yerde doğma {bA.YerdeDogma}, araç {A.Mac.Araclar.Count}, havan {bA.Savas?.Havanlar.Length}, obüs {bA.Savas?.Obusler.Length}, kale {A.Mac.Kale?.Durum}");
        await Dogdur(oA, oB); D("savaş sürüyor", await Bekle(() => A.Mac.Faz == "savas", 20000), A.Mac.Faz); await Uyu(1500); D("üye görüntüde", A.Mac.AnlikKisi(B.Mac.Ben) is AgKisi ab && (ab.Konum - oB.Yer).magnitude < 1, $"{A.Mac.Anlik.Count} kişi görüntüde, aramız {(oA.Yer - oB.Yer).magnitude:0.0} m");
        MacYazisi? yz = null; B.Mac.YaziGeldi += y => yz = y; A.Mac.YaziYaz("yanıma gel"); D("maç içi yazışma", await Bekle(() => yz != null, 3000) && yz.Value.Metin == "yanıma gel");
        var isr = oA.Yer + new Vector3(100, 0, 50); A.Mac.IsaretYaz(isr); D("harita işareti", await Bekle(() => B.Mac.Uye(A.Mac.Ben)?.Isaret != null, 3000) && Mathf.Abs(B.Mac.Uye(A.Mac.Ben).Isaret.Value.x - isr.x) < 1 && Mathf.Abs(B.Mac.Uye(A.Mac.Ben).Isaret.Value.z - isr.z) < 1);
        MacEsyasi dr = null; B.Mac.EsyaDustu += x => dr = x; A.Mac.EsyaBirak("med", 1, oA.Yer + Vector3.forward); D("bırakılan eşya görüldü", await Bekle(() => dr != null, 3000) && dr.Tur == "med" && (dr.Konum - oA.Yer - Vector3.forward).magnitude < 1.5f, dr?.Id);
        EsyaAlindi? al = null; A.Mac.EsyaKalkti += x => al = x; if (dr != null) { await oB.Yuru(new Vector3(dr.Konum.x, oB.Yer.y, dr.Konum.z) + Vector3.right * .8f); await Uyu(300); B.Mac.EsyaAl(dr.Id, true); } D("eşyayı arkadaş aldı", await Bekle(() => al != null, 3000) && al.Value.Id == dr.Id && al.Value.Kisi == B.Mac.Ben);
        AtilanBomba? nd = null; PatlamaOlayi? pt = null; BayilmaOlayi? by = null; B.Mac.BombaAtildi += x => nd = x; B.Mac.Patladi += x => pt = x; A.Mac.Bayildi += x => { if (x.Kisi == A.Mac.Ben) by = x; };
        for (int n = 0; n < 8 && (oB.Yer - oA.Yer).magnitude < 11; n++) { float ac = n * Mathf.PI / 4; await oB.Yuru(oB.Yer + new Vector3(Mathf.Sin(ac), 0, Mathf.Cos(ac)) * 13); } // kukla araziyi bilmez: açık yönü arar
        Console.WriteLine($"   patlamadan önce aramız {(oB.Yer - oA.Yer).magnitude:0} m, B'nin yer düzeltmesi {oB.Olay.Count(x => x == "yer")}");
        for (int n = 0; n < 2 && by == null; n++) { nd = null; pt = null; A.Mac.BombaAt(oA.Yer + Vector3.up * 1.4f, Vector3.down, false); if (n == 0) D("bomba görüldü", await Bekle(() => nd != null, 2000)); await Bekle(() => pt != null, 6000); await Uyu(400); } D("patlama ve hasar", pt != null && oA.Can.Can < 100, $"can {oA.Can.Can}, bayılma {by != null}");
        if (by != null) { oA.Hareketli = false; bool? ks = null; KaldirmaOlayi? kd = null; B.Mac.KaldirmaSonucu += (o, k) => ks = o; A.Mac.Kaldirildi += x => kd = x; await oB.Yuru(oA.Yer + Vector3.right * 1.5f); await Uyu(300); double k0 = AgSaat.Ms; B.Mac.KaldirmayaBasla(A.Mac.Ben); D("arkadaş kaldırdı", await Bekle(() => kd != null, 8000) && kd.Value.Kaldiran == B.Mac.Ben, ((AgSaat.Ms - k0) / 1000).ToString("0.0") + " sn, sonuç " + ks); oA.Hareketli = true; }
        CanOlayi c1 = oA.Can; A.Mac.Iyiles("bandaj"); D("iyileşme sunucudan", await Bekle(() => oA.Can.Can > c1.Can, 3000), c1.Can + " → " + oA.Can.Can);
        await Uyu(3200); dn = null; B.Mac.GeriDonuldu += b => dn = b; vekil.Kopar(); await Bekle(() => dn != null, 15000); D("kopup dönünce çanta sunucudan", dn?.Donus?.Canta != null && dn.Donus.Canta.TryGetValue("med", out var md) && Convert.ToInt32(md) == 2, dn?.Donus?.Canta == null ? "yok" : JsonYaz.Yaz(dn.Donus.Canta)); D("dönünce yerdeki eşyalar", dn?.Donus != null && dn.Donus.AlinanEsyalar.Contains(dr.Id), dn?.Donus?.AlinanEsyalar.Length);
        var ar = A.Mac.Araclar.Where(x => !x.Hava).OrderBy(x => (x.Konum - oA.Yer).magnitude).FirstOrDefault(); Console.WriteLine($"   en yakın araç {ar?.Ad} {(ar == null ? 0 : (ar.Konum - oA.Yer).magnitude):0} m; bölge {A.Mac.SavasSn:0} sn; giden {A.Mac.GidenKonum}, gelen {A.Baglanti.GelenPaket}");
        oA.Sonuc = null; A.Mac.Ayril(); D("ayrılınca sonuç geldi", await Bekle(() => oA.Sonuc != null, 5000), oA.Sonuc == null ? "yok" : $"yer {oA.Sonuc.Yer}, kaldırma {oB.Sonuc?.Kaldirma}, XP {oA.Sonuc.Xp}"); A.Mac.Birak(); B.Mac.Birak(); await Uyu(300);
    }

    static Oyuncu Bagla(AgIstemci c)
    {
        var o = new Oyuncu { C = c, Silah = AgTablo.SilahNo("M1911") }; oyuncular.Add(o); var m = c.Mac; o.Can.Can = 100;
        m.CantaKaynagi = () => new Dictionary<string, object> { ["med"] = 2, ["w"] = "M416" }; m.CanDegisti += x => o.Can = x; m.Isabet += x => { o.IsabetN++; o.SonIsabet = x.Hasar; }; m.Oldu += x => { if (x.Kisi == m.Ben) { o.Olum++; o.Can.Can = 0; } if (x.Olduren == m.Ben && x.Kisi != m.Ben) o.Oldurme++; }; m.YerDuzeltildi += v => { o.Olay.Add("yer"); o.Yer = v; };
        m.ArenadaDogdum += x => { o.Dogum++; o.Yer = x.Konum; o.Yon = x.Yon; o.Can.Can = 100; }; m.ArenadaDogan += x => o.Olay.Add("dogan"); m.SonucGeldi += s => o.Sonuc = s; m.AtesEngellendi += b => o.Olay.Add("ates-engel");
        m.Basladi += b => { o.Yer = b.Yerim; o.Hareketli = false; o.Sonuc = null; }; m.GeriDonuldu += b => { if (b.Donus != null) { o.Yer = b.Donus.Konum; o.Yon = b.Donus.Yon; if (b.Donus.KalanCan >= 0) o.Can.Can = b.Donus.KalanCan; } };
        return o;
    }
    static async Task Dogdur(params Oyuncu[] L) { foreach (var o in L) { o.C.Mac.SahneHazir(); o.Hareketli = true; } await Uyu(300); }
    static async Task Yol(Oyuncu o, params Vector3[] p) { foreach (var v in p) await o.Yuru(new Vector3(v.x, o.Yer.y, v.z)); }

    /// <summary>B'nin ekranında A'nın oynatılması: her karede okunur, en büyük sıçrama ve gerçek yere uzaklık ölçülür.</summary>
    static async Task Izle(Oyuncu bakan, Oyuncu yuruyen, string ad)
    {
        var k = bakan.C.Mac.AnlikKisi(yuruyen.C.Mac.Ben); if (k == null) { D(ad, false, "görüntü yok"); return; }
        var t = Yol(yuruyen, yuruyen.Yer + new Vector3(0, 0, yuruyen.Yer.z > 0 ? -4 : 4), yuruyen.Yer); double s0 = AgSaat.Ms, son = 0; Vector3 o = default; bool ilk = true; float enS = 0, enU = 0, yol = 0; int n = 0;
        while (!t.IsCompleted || AgSaat.Ms - son < 0) { double s = AgSaat.Ms; float dt = (float)(s - s0) / 1000; s0 = s; if (k.Oku(s, Math.Max(dt, .001), out var y, out _)) { if (!ilk && dt > 0) { float a = (y - o).magnitude; yol += a; enS = Mathf.Max(enS, a - 9 * dt); } enU = Mathf.Max(enU, (y - yuruyen.Yer).magnitude); o = y; ilk = false; n++; } await Task.Yield(); }
        D(ad, n > 60 && yol > 5 && enS < .15f && enU < 2.5f, $"{n} kare, {yol:0.0} m, 9 m/sn üstünde en büyük sıçrama {enS * 100:0} cm, en çok geride {enU:0.00} m; yürüyen ölüm {yuruyen.Olum}, sağ {k.Sag}, giden {yuruyen.C.Mac.GidenKonum}");
    }

    /// <summary>A, B'ye ateş eder: yalnız isabet bildirilir, hasarı sunucu verir. true: B öldü.</summary>
    static async Task<bool> Ates(Oyuncu a, Oyuncu b, int ms)
    {
        double son = AgSaat.Ms + ms; int ol = b.Olum;
        while (AgSaat.Ms < son && b.Olum == ol) { var namlu = a.Yer + Vector3.up * 1.4f; var h = b.Yer + Vector3.up * 1.1f; var y = (h - namlu).normalized; a.Yon = Mathf.Atan2(y.x, y.z) * Mathf.Rad2Deg; a.Atis++; await Uyu(90); a.C.Mac.MermiVurdu(b.C.Mac.Ben, a.Silah, namlu, y, false); await Uyu(120); }
        return b.Olum > ol;
    }
}
