// Uçak, atlayış ve araçların GERÇEK sunucuyla sınaması. surus_ag.sh ile koşulur. Değişkenler: <kapı> <sunucu klasörü> <geçici klasör> <Art/Web/Veri>
// İki istemci aynı süreçtedir. Hareket ve sürüş oyundaki sınıflarla (OyuncuMantigi, UcusHesap, KaraSurus) hesaplanır; zemin sunucunun kendisinden alınır.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Surus;
using UnityEngine;

sealed class Ana : SynchronizationContext
{
    readonly Queue<(SendOrPostCallback, object)> q = new Queue<(SendOrPostCallback, object)>(); public override void Post(SendOrPostCallback d, object s) { lock (q) q.Enqueue((d, s)); }
    public void Kos() { int n; lock (q) n = q.Count; while (n-- > 0) { (SendOrPostCallback d, object s) x; lock (q) x = q.Dequeue(); x.d(x.s); } }
}

/// <summary>Sunucudan alınan 1 m'lik zemin parçası; dışında tek yükseklik.</summary>
sealed class Zemin : ISurusDunyasi
{
    public double x0, z0, dis; public int n; public double[] L;
    public double Al(double x, double z) { if (L == null) return dis; double u = x - x0, v = z - z0; if (u < 0 || v < 0 || u >= n - 1 || v >= n - 1) return dis; int i = (int)u, j = (int)v; double a = u - i, b = v - j; return (L[j * n + i] * (1 - a) + L[j * n + i + 1] * a) * (1 - b) + (L[(j + 1) * n + i] * (1 - a) + L[(j + 1) * n + i + 1] * a) * b; }
    double ISurusDunyasi.Zemin(double x, double z, double y) => Al(x, z); public double KutuUstu(double x, double z, double y) => -99; public void Carp(Nokta p, double r, double y, AracDurum h) { } public void Taslar(double x, double z, double r, List<SurusTasi> T) { } public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en) => en; public double Derin(double x, double z) => 0; public double SinirX => 2048; public double SinirZ => 2048; public double Disari(double x, double z) => -1e3; public bool Icte(Nokta p) => false;
}

sealed class Oyuncu : IHareketOlay, IUcusKurali, ISurusOlay
{
    public AgIstemci C; public readonly KutuDunyasi dunya = new KutuDunyasi(); public OyuncuMantigi m; public UcusHesap ucus; public MacYeri yer = MacYeri.Bekleme; public bool gonder, takipte; public double mx = 0, my; public int duzelt, arac = -1; public AracDurum v; public KaraSurus kara; public Zemin zemin; public SurusGirdi suru; public bool sofor; public BinmeSonucu? binme; public double T; public int paket; public Vector3 sonDuzelt;
    public Oyuncu(AgIstemci c, Zemin z) { C = c; zemin = z; dunya.taban = z.Al; m = new OyuncuMantigi(dunya, this, new HareketGovde()); m.p.yasiyor = true; m.ucusKurali = this; c.Mac.YerDuzeltildi += y => { duzelt++; sonDuzelt = y; if (v != null && sofor) { v.pos.x = -y.x; v.pos.y = y.y; v.pos.z = y.z; } else { m.p.pos.x = -y.x; m.p.pos.y = y.y; m.p.pos.z = y.z; } }; c.Mac.BinmeYaniti += b => binme = b; }
    public Vector3 Yer => v != null && sofor ? new Vector3(-(float)v.pos.x, (float)v.pos.y, (float)v.pos.z) : new Vector3(-(float)m.p.pos.x, (float)m.p.pos.y, (float)m.p.pos.z);
    public void Kare(double dt)
    {
        if (!gonder || C.Mac.Durum != MacDurumu.Oyunda) return; T += dt; var p = m.p; if (yer == MacYeri.Ucak) { var q = new Nokta(); ucus.Konum(C.Mac.SavasSn, q); p.pos.x = q.x; p.pos.y = q.y - 3; p.pos.z = q.z; }
        else if (arac >= 0) { if (sofor) { kara.simdi = T * 1000; kara.Sur(v, dt, suru, true); } }
        else if (yer == MacYeri.Hava) { m.Kare(dt, T, new OyuncuGirdi { cubukX = mx, cubukY = my }); if (m.hal != HareketHali.Hava) yer = MacYeri.Yer; }
        else p.pos.y = yer == MacYeri.Bekleme ? 0 : zemin.Al(p.pos.x, p.pos.z);
        var d = new YerelDurum { Yer = yer, Konum = Yer, Yon = -(float)(sofor ? v.yaw : p.yaw + HM.PI) * Mathf.Rad2Deg, Klip = AgTablo.KlipNo(sofor ? "Vehicle_Driver" : yer == MacYeri.Hava ? m.parasut ? "Parachute" : "Freefall" : "Rifle_Idle"), Arac = arac, Surucu = sofor, AracHizi = sofor ? (float)v.speed : 0f, Parasut = yer == MacYeri.Hava && m.parasut }; if (C.Mac.DurumGonder(d)) paket++;
    }
    public void Atla() { double t = C.Mac.SavasSn; var q = new Nokta(); ucus.Konum(t, q); var p = m.p; p.pos.x = q.x; p.pos.y = q.y - 3; p.pos.z = q.z; p.yaw = Math.Atan2(-ucus.yonX, -ucus.yonZ); p.pitch = -.35; double h = UcusHesap.OlaganHiz * .35; m.HavayaBirak(ucus.yonX * h, -6, ucus.yonZ * h); yer = MacYeri.Hava; }
    public bool Takip(double dt, out UcusHedefi h) { h = default; takipte = false; if (C.Mac.Takip.Lider < 0 || !C.Mac.Takip.UcusAl(Yer, (float)dt, out var u, out _)) return false; takipte = true; h = new UcusHedefi { vx = -u.Hiz.x, vz = u.Hiz.z, dy = u.YukseklikFarki, yaw = WebKoordinat.WebYon(u.Yon) - HM.PI, parasut = u.ParasutAc }; return true; }
    public void TakipBirak() => C.Mac.Takip.Birak(); public void Sinir(OyuncuMantigi a, double alt, double dt) { } public void Ses(string ad, double s) { } public void Hasar(double n) { } public void Ayak(Nokta p, double h) { }
    public void Ses(string ad, double x, double y, double z, double ses, double perde, double menzil) { } public void Sars(double a, double t) { } public void Yazi(string y, double s) => Console.WriteLine("   yazı: " + y); public void CarpmaHasari(AracDurum a, int n) { C.Mac.AracCarpti(n); } public void Turbo(AracDurum a, bool acik) => C.Mac.TurboYaz(acik); public void YakitBitti(AracDurum a) { } public void Ez(AracDurum a, double s, double c) { }
}

static class SurusAgTesti
{
    static int gec, kal; static readonly Ana ana = new Ana(); static readonly List<AgIstemci> hepsi = new List<AgIstemci>(); static readonly List<Oyuncu> oyn = new List<Oyuncu>(); static string kapi, sunucu, gecici;
    static bool D(string ad, bool ok, object ek = null) { if (ok) gec++; else kal++; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + (AgSaat.Ms / 1000).ToString("000 ") + ad + (ek == null ? "" : ": " + ek)); return ok; }
    static async Task<bool> Bekle(Func<bool> f, int ms = 6000) { double son = AgSaat.Ms + ms; while (!f()) { if (AgSaat.Ms > son) return false; await Task.Yield(); } return true; }
    static async Task Uyu(int ms) { double son = AgSaat.Ms + ms; while (AgSaat.Ms < son) await Task.Yield(); }
    static AgIstemci Yeni() { AgAdres.Coz("ws://127.0.0.1:" + kapi, true, out var a, out _); var c = new AgIstemci(a, new BellekDepo(), new BellekDepo(), Environment.GetEnvironmentVariable("AG_GUNLUK") == "1" ? s => Console.WriteLine("   " + s) : (Action<string>)null); hepsi.Add(c); return c; }

    static int Main(string[] a)
    {
        kapi = a[0]; sunucu = a[1]; gecici = a[2]; string V(string f) => File.ReadAllText(Path.Combine(a[3], f)); AracVeri.Kur(V("araclar.json")); SurusVeri.Kur(V("surus.json")); BeklemeVeri.Kur(V("bekleme.json")); SynchronizationContext.SetSynchronizationContext(ana);
        var t = Hepsi(); double s0 = AgSaat.Ms, bas = s0; while (!t.IsCompleted && AgSaat.Ms - bas < 240000) { double s = AgSaat.Ms, dt = Math.Min(.05, (s - s0) / 1000); s0 = s; foreach (var c in hepsi.ToArray()) c.Guncelle(); foreach (var o in oyn) o.Kare(dt); ana.Kos(); Thread.Sleep(8); }
        if (!t.IsCompleted) { kal++; Console.WriteLine("KALDI süre doldu"); } else if (t.IsFaulted) { kal++; Console.WriteLine("KALDI beklenmeyen hata: " + t.Exception.InnerException); } foreach (var c in hepsi) c.Dispose(); Console.WriteLine($"SONUÇ: {gec} geçti, {kal} kaldı"); return kal == 0 ? 0 : 1;
    }

    static Zemin ZeminAl(string harita, double x, double z, double y)
    {
        string f = Path.Combine(gecici, "zemin.json"); var i = new ProcessStartInfo("node") { RedirectStandardError = true }; string N(double k) => k.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture); i.ArgumentList.Add(Path.Combine(Environment.GetEnvironmentVariable("SURUS_BU"), "surus_zemin.cjs")); foreach (var s in new[] { sunucu, harita, N(x), N(z), N(y), "110", f }) i.ArgumentList.Add(s);
        using var p = Process.Start(i); string e = p.StandardError.ReadToEnd(); p.WaitForExit(); if (p.ExitCode != 0) throw new Exception("zemin: " + e); var d = SCJson.O(SCJson.Parse(File.ReadAllText(f))); double S(object o) => Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture); return new Zemin { x0 = S(d["x"]), z0 = S(d["z"]), n = (int)S(d["n"]), L = SCJson.L(d["L"]).Select(S).ToArray(), dis = y };
    }

    static async Task Hepsi()
    {
        AgIstemci A = Yeni(), B = Yeni(); string ek = (DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 100000).ToString(); await A.Kayit("SrA_" + ek, "gizliA77", "gizliA77", true); await B.Kayit("SrB_" + ek, "gizliB77", "gizliB77", true); await Bekle(() => A.Baglanti.Bagli && B.Baglanti.Bagli && A.Hesap.Bilgi.Gid.Length == 9 && B.Hesap.Bilgi.Gid.Length == 9); string gA = A.Hesap.Bilgi.Gid, gB = B.Hesap.Bilgi.Gid;
        await A.Arkadaslar.Bul("SrB_" + ek); D("iki hesap", gA.Length == 9 && gB.Length == 9); await Bekle(() => A.Arkadaslar.Cevrimici.ContainsKey(gB) && B.Arkadaslar.Cevrimici.ContainsKey(gA), 5000); A.Arkadaslar.IstekYolla(gB); var gl = new List<LobiKisi>(); await Bekle(() => { B.Arkadaslar.GelenIstekler(gl); return gl.Any(x => x.Gid == gA); }, 9000); B.Arkadaslar.Kabul(gA); D("arkadaş", await Bekle(() => A.Arkadaslar.Arkadas(gB) && B.Arkadaslar.Arkadas(gA), 9000)); await Bekle(() => A.Arkadaslar.Kisi(gB) is LobiKisi k && k.Cevrimici, 9000);
        TakimDaveti td = null; B.Lobi.DavetGeldi += x => td = x; A.Lobi.SecimYaz(new KisiSecimi { Ad = "A", Karakter = "Elif", Silah = "M416" }); B.Lobi.SecimYaz(new KisiSecimi { Ad = "B", Karakter = "Elif", Silah = "AKM" }); A.Lobi.Harita = "ada"; A.Lobi.Mod = "manga"; await A.Lobi.DavetEt(gB); await Bekle(() => td != null); B.Lobi.DavetYanitla(td, true); D("aynı takımda", await Bekle(() => A.Lobi.KisiSayisi == 2 && B.Lobi.KisiSayisi == 2, 9000)); B.Lobi.Hazir = true; await Uyu(700);
        var z = new Zemin(); var oA = new Oyuncu(A, z); var oB = new Oyuncu(B, z); oyn.Add(oA); oyn.Add(oB); MacBaslangic bB = null; B.Mac.Basladi += b => bB = b; var bA = await A.Eslesme.Ara(true); D("ada maçı bekleme alanında başladı", await Bekle(() => bB != null, 20000) && bA.MacNo == bB.MacNo && bA.Harita == "ada" && bA.Faz == "bekle" && !bA.YerdeDogma, $"{bA.Kisiler.Count} kişi, bekleme {bA.BeklemeSn} sn");
        var U = new UcusHesap(bA.Giris.Yol, BeklemeVeri.UcakHizi(bA.Harita)); foreach (var (o, b) in new[] { (oA, bA), (oB, bB) }) { o.ucus = U; o.m.Sifirla(-b.Yerim.x, 0, b.Yerim.z, 0); o.C.Mac.SahneHazir(); o.gonder = true; } D("alandaki doğuş yeri", BeklemeAlani.Icinde(bA.Yerim), bA.Yerim); await Uyu(1500); D("bekleme alanında birbirini görür", B.Mac.AnlikKisi(A.Mac.Ben) is AgKisi k0 && k0.Yer == MacYeri.Bekleme && (k0.Konum - oA.Yer).magnitude < 1.5f);
        B.Mac.Takip.Et(A.Mac.Ben); D("takip iki tarafta", await Bekle(() => B.Mac.Takip.Lider == A.Mac.Ben && A.Mac.Takip.Izleyenler.Contains(B.Mac.Ben), 4000));
        D("savaş başladı", await Bekle(() => A.Mac.Faz == "savas" && B.Mac.Faz == "savas", 15000)); oA.yer = oB.yer = MacYeri.Ucak; D("uçaktaki sayaç", await Bekle(() => A.Mac.Ucakta > 0, 4000), A.Mac.Ucakta);
        // hedef: uçuş çizgisine yakın, düz yerde duran kara aracı
        MacAraci H = null; double tH = 0, en = 1e9; foreach (var x in A.Mac.Araclar) { var bil = AracVeri.Bul(x.Ad); if (x.Hava || bil == null || bil.koltuk.Length < 2 || x.Ad.Contains("Moto") || x.Ad.Contains("Tank")) continue; double wx = -x.Konum.x, wz = x.Konum.z, boy = (wx - U.r[0]) * U.yonX + (wz - U.r[1]) * U.yonZ, yn = Math.Abs((wx - U.r[0]) * U.yonZ - (wz - U.r[1]) * U.yonX), t = UcusHesap.Atla + (boy - 500) / U.hiz; if (t < 9 || t > U.oto - 1) continue; double p = yn + Math.Max(0, t - 9) * 12; if (p < en) { en = p; H = x; tH = t; } }
        if (!D("hedef araç", H != null, H == null ? "yok" : $"{H.No} {H.Ad} {H.Konum}, atlama {tH:0.0}. sn")) return; double hx = -H.Konum.x, hz = H.Konum.z; var zz = ZeminAl("ada", hx, hz, H.Konum.y); z.x0 = zz.x0; z.z0 = zz.z0; z.n = zz.n; z.dis = zz.dis; z.L = zz.L;
        await Bekle(() => A.Mac.SavasSn >= tH, 120000); oA.Atla(); var atlama = oA.Yer; D("karşıdan havada görünür", await Bekle(() => B.Mac.AnlikKisi(A.Mac.Ben)?.Yer == MacYeri.Hava, 3000)); D("takipçi önderi atlayınca atlar", await Bekle(() => B.Mac.Takip.AtlamaZamani(), 3000)); oB.Atla(); await Uyu(300); D("sunucu atlama yerini kabul etti (uçak hızı doğru)", oA.duzelt == 0, oA.duzelt + " düzeltme");
        // düşüş: hedefe yönel; dalış ve fren oyuncunun yapacağı gibi
        double yakin = 1e9, takipSn = 0, t0 = AgSaat.Ms; bool parGor = false; double hv0 = 0; while (oA.yer == MacYeri.Hava && AgSaat.Ms - t0 < 100000) { var p = oA.m.p; double dx = hx + 5 - p.pos.x, dz = hz - p.pos.z, l = Math.Sqrt(dx * dx + dz * dz); p.yaw = Math.Atan2(-dx, -dz); double alt = p.pos.y - z.Al(p.pos.x, p.pos.z), sn = Math.Max(1, (alt - 88) / Math.Max(20, -oA.m.dusus)); if (!oA.m.parasut) { oA.my = l > sn * 14 ? 1 : l > 25 ? .3 : 0; p.pitch = l < sn * 13 ? -1.1 : -.2; if (l < 60) oA.my = l < 12 ? 0 : .5; } else { oA.my = l > 40 ? 1 : l > 6 ? .45 : -1; p.pitch = -.2; } if (oB.takipte) { takipSn += 1; double u = (oA.Yer - oB.Yer).magnitude; if (AgSaat.Ms - t0 > 6000) yakin = Math.Min(yakin, u); hv0 = u; } if (B.Mac.AnlikKisi(A.Mac.Ben) is AgKisi g && g.Parasut) parGor = true; await Task.Yield(); }
        D("yere indi", oA.yer == MacYeri.Yer, $"{(AgSaat.Ms - t0) / 1000:0.0} sn, araca {Uz(oA.Yer, H.Konum):0.0} m, düzeltme {oA.duzelt}"); D("paraşüt karşıdan görünür", parGor); D("takip eden yanında uçtu", takipSn > 100 && yakin < 9, $"en yakın {yakin:0.0} m, takip edilen son an {hv0:0.0} m"); D("takipçi de indi", await Bekle(() => oB.yer == MacYeri.Yer, 25000), $"araca {Uz(oB.Yer, H.Konum):0.0} m, düzeltme {oB.duzelt}");
        foreach (var (o, ek2) in new[] { (oA, 2.6), (oB, -2.6) }) await Yuru(o, hx + ek2, hz, z); D("araca yaklaştılar", Uz(oA.Yer, H.Konum) < 5 && Uz(oB.Yer, H.Konum) < 5, $"{Uz(oA.Yer, H.Konum):0.0} m, {Uz(oB.Yer, H.Konum):0.0} m"); await Uyu(400);
        // binme
        D("uzaktaki araca binilmez", await Red(oA, A.Mac.Araclar.First(x => !x.Hava && (x.Konum - oA.Yer).magnitude > 60).No)); oA.binme = null; A.Mac.Bin(H.No, 0); D("şoför bindi", await Bekle(() => oA.binme != null, 3000) && oA.binme.Value.Oldu && oA.binme.Value.Koltuk == 0, oA.binme?.Neden); if (oA.binme == null || !oA.binme.Value.Oldu) return; var v = new AracDurum { no = H.No }; v.Kur(H.Ad, H.Gorunum); v.Sifirla(hx, z.Al(hx, hz), hz, WebKoordinat.WebYon(H.Yon)); if (H.Yakit >= 0) v.yakit = H.Yakit; oA.kara = new KaraSurus(z, oA); oA.v = v; oA.arac = H.No; oA.sofor = true;
        oB.binme = null; B.Mac.Bin(H.No); D("yolcu bindi", await Bekle(() => oB.binme != null, 3000) && oB.binme.Value.Oldu && oB.binme.Value.Koltuk > 0, "koltuk " + oB.binme?.Koltuk); oB.arac = H.No; D("karşıdan binmiş görünür", await Bekle(() => B.Mac.AnlikKisi(A.Mac.Ben)?.Arac == H.No && A.Mac.AnlikKisi(B.Mac.Ben)?.Arac == H.No, 3000)); int dz0 = oA.duzelt;
        // sürüş: gaz, viraj, el freni; karşı tarafta ara değerli yer
        var bas = oA.Yer; var bv = B.Mac.Araclar[H.No]; float enU = 0, enS = 0, yol = 0; Vector3 on = default; bool ilk = true; int n = 0; t0 = AgSaat.Ms; double s1 = t0; while (AgSaat.Ms - t0 < 9000) { double g = (AgSaat.Ms - t0) / 1000; oA.suru = g < 3.2 ? new SurusGirdi(0, .8, false) : g < 5.5 ? new SurusGirdi(.6, .5, false) : g < 7 ? new SurusGirdi(0, 0, true) : new SurusGirdi(0, 0, true); double s = AgSaat.Ms; float dt = (float)(s - s1) / 1000; s1 = s; if (bv.Oku(s, Math.Max(.001, dt), out var y, out _)) { y.y = oA.Yer.y; if (!ilk) { float a = (y - on).magnitude; yol += a; enS = Mathf.Max(enS, a - 34 * dt); } ilk = false; on = y; if (g > 1) enU = Mathf.Max(enU, (y - oA.Yer).magnitude - (float)Math.Abs(oA.v.speed) * .35f); n++; } await Task.Yield(); }
        D("araç gitti", (oA.Yer - bas).magnitude > 12, $"{(oA.Yer - bas).magnitude:0.0} m, sunucu düzeltmesi {oA.duzelt - dz0}"); D("sunucu sürüşü kabul etti", oA.duzelt == dz0); D("karşıdan akıcı ve yerinde", n > 200 && yol > 10 && enS < .5f && enU < 2f, $"{n} kare, {yol:0.0} m, sıçrama {enS * 100:0} cm, payı aşan uzaklık {enU:0.00} m"); await Uyu(500); D("durunca iki tarafta aynı yer", bv.Oku(AgSaat.Ms, .016, out var sy, out var sr) && new Vector2(sy.x - oA.Yer.x, sy.z - oA.Yer.z).magnitude < .4f && Mathf.Abs(Mathf.DeltaAngle(sr, -(float)oA.v.yaw * Mathf.Rad2Deg)) < 4, $"{new Vector2(sy.x - oA.Yer.x, sy.z - oA.Yer.z).magnitude:0.00} m"); var byk = B.Mac.AnlikKisi(A.Mac.Ben);
        // inme
        double iy = v.yaw; var yan = new Vector3(-(float)(v.pos.x + Math.Cos(iy) * 2.2), 0, (float)(v.pos.z - Math.Sin(iy) * 2.2)); A.Mac.AractanIn(); oA.sofor = false; oA.arac = -1; oA.v = null; oA.m.p.pos.x = -yan.x; oA.m.p.pos.z = yan.z; D("şoför indi, karşıdan görünür", await Bekle(() => B.Mac.AnlikKisi(A.Mac.Ben)?.Arac == -1 && B.Mac.Araclar[H.No].Surucu < 0, 4000), $"sürücü {B.Mac.Araclar[H.No].Surucu}"); D("yolcu yerinde", A.Mac.AnlikKisi(B.Mac.Ben)?.Arac == H.No); await Uyu(500); D("inen, aracın yanında", (B.Mac.AnlikKisi(A.Mac.Ben).Konum - oA.Yer).magnitude < 1f && (oA.Yer - on).magnitude < 6, $"{(B.Mac.AnlikKisi(A.Mac.Ben).Konum - oA.Yer).magnitude:0.00} m");
        oB.binme = null; B.Mac.Bin(H.No, 0); D("yolcu direksiyona geçti", await Bekle(() => oB.binme != null, 3000) && oB.binme.Value.Oldu && oB.binme.Value.Koltuk == 0, oB.binme?.Neden); A.Mac.Birak(); B.Mac.Birak(); await Uyu(300);
    }
    static float Uz(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude; // kara aracının yüksekliği başta 0 gelir, zeminden bulunur
    static async Task<bool> Red(Oyuncu o, int no) { o.binme = null; o.C.Mac.Bin(no, 0); return await Bekle(() => o.binme != null, 3000) && !o.binme.Value.Oldu; }
    static async Task Yuru(Oyuncu o, double x, double z, Zemin zm) { double t = AgSaat.Ms, son = t + 60000; while (AgSaat.Ms < son) { double s = AgSaat.Ms, dt = Math.Min(.05, (s - t) / 1000); t = s; var p = o.m.p.pos; double dx = x - p.x, dz = z - p.z, l = Math.Sqrt(dx * dx + dz * dz); if (l < .1) return; double u = Math.Min(l, 5.5 * dt); p.x += dx / l * u; p.z += dz / l * u; o.m.p.yaw = Math.Atan2(-dx, -dz); await Task.Yield(); } }
}
