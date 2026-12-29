// Savaş çekirdeğinin GERÇEK sunucuyla sınaması: iki C# istemcisi, geliştirme sunucusu (canlı sunucuya asla).
//   AG_TEST=SavasAgTesti.cs AG_VERI=<Assets/SonCephe/Art/Web/Veri> ag_testi.sh sunucu        Değişkenler: <kapı> <sunucu klasörü> <veri klasörü> <ambar.json>
// Bakılan: sunucunun verdiği hasar, zırh ve kask çekirdeğin hesabıyla aynı mı; maçın tohumundan üretilen yağma sunucudakiyle aynı mı; çanta kaydı gidip gelince aynı mı; bomba, sis, ölüm sandığı.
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
using SonCephe.Web.Esya;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using UnityEngine;

sealed class Dongu : SynchronizationContext
{
    readonly Queue<(SendOrPostCallback, object)> q = new Queue<(SendOrPostCallback, object)>(); public override void Post(SendOrPostCallback d, object s) { lock (q) q.Enqueue((d, s)); }
    public void Kos() { int n; lock (q) n = q.Count; while (n-- > 0) { (SendOrPostCallback d, object s) x; lock (q) x = q.Dequeue(); x.d(x.s); } }
}

sealed class Kisi
{
    public AgIstemci C; public Mac M => C.Mac; public Vector3 Yer; public float Yon; public bool Yolla, Sirtta; public int Atis, Silah, Duzeltme, Dogum, Olum; public readonly SavasCantasi Canta = new SavasCantasi(); public CanOlayi Can; public readonly List<CanOlayi> Canlar = new List<CanOlayi>(); public readonly List<IsabetOlayi> Vurus = new List<IsabetOlayi>(); public readonly List<OlumOlayi> Olumler = new List<OlumOlayi>(); public MacBaslangic Bas;
    public void Kare() { if (Yolla && M.Durum == MacDurumu.Oyunda) M.DurumGonder(new YerelDurum { Yer = MacYeri.Yer, Konum = Yer, Yon = Yon, Klip = AgTablo.KlipNo("Rifle_Idle"), Silah = Silah, AtisSayisi = Atis, Arac = -1, SilahSirtta = Sirtta }); }
    public void Bak(Vector3 h) { var d = h - Yer; Yon = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
    public async Task Yuru(Vector3 h) { double t = AgSaat.Ms, son = t + (h - Yer).magnitude / 6 * 1000 + 2500; while ((h - Yer).magnitude > .02f && AgSaat.Ms < son) { double s = AgSaat.Ms; float dt = (float)(s - t) / 1000; t = s; var f = h - Yer; Yer += f.normalized * Mathf.Min(f.magnitude, 6 * dt); await Task.Yield(); } }
}

static class SavasAgTesti
{
    static int gec, kal; static readonly Dongu dongu = new Dongu(); static readonly List<Kisi> L = new List<Kisi>(); static string kapi, sunucu, veri, web;
    static bool D(string ad, bool ok, object ek = null) { if (ok) gec++; else kal++; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + (AgSaat.Ms / 1000).ToString("000 ") + ad + (ek == null ? "" : ": " + ek)); return ok; }
    static async Task<bool> Bekle(Func<bool> f, int ms = 6000) { double son = AgSaat.Ms + ms; while (!f()) { if (AgSaat.Ms > son) return false; await Task.Yield(); } return true; }
    static async Task Uyu(int ms) { double son = AgSaat.Ms + ms; while (AgSaat.Ms < son) await Task.Yield(); }
    static double S(object o) => Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture);

    static Kisi Yeni(string ad)
    {
        if (!AgAdres.Coz("ws://127.0.0.1:" + kapi, true, out var a, out var n)) throw new Exception(n); var k = new Kisi { C = new AgIstemci(a, new BellekDepo(), new BellekDepo(), null) }; L.Add(k); var m = k.M; k.Can.Can = 100;
        m.CanDegisti += x => { k.Can = x; k.Canlar.Add(x); }; m.Isabet += x => k.Vurus.Add(x); m.Oldu += x => { k.Olumler.Add(x); if (x.Kisi == m.Ben) k.Olum++; }; m.YerDuzeltildi += v => { k.Duzeltme++; k.Yer = v; }; m.ArenadaDogdum += x => { k.Dogum++; k.Yer = x.Konum; k.Yon = x.Yon; k.Can = new CanOlayi { Can = 100 }; }; m.Basladi += b => { k.Bas = b; k.Yer = b.Yerim; k.Yolla = false; }; m.GeriDonuldu += b => { if (b.Donus != null) k.Yer = b.Donus.Konum; }; m.CantaKaynagi = () => k.Canta.Kaydet(); return k;
    }

    static int Main(string[] a)
    {
        kapi = a[0]; sunucu = a[1]; veri = Environment.GetEnvironmentVariable("AG_VERI"); web = Path.Combine(Environment.GetEnvironmentVariable("AG_WEB"), "web"); SilahVeri.Kur(File.ReadAllText(Path.Combine(veri, "silahlar.json"))); EsyaVeri.Kur(File.ReadAllText(Path.Combine(veri, "esyalar.json")), File.ReadAllText(Path.Combine(veri, "esya_yer.json"))); SynchronizationContext.SetSynchronizationContext(dongu);
        var t = Hepsi(a[2]); double bas = AgSaat.Ms; while (!t.IsCompleted) { foreach (var k in L) { k.C.Guncelle(); k.Kare(); } dongu.Kos(); Thread.Sleep(8); if (AgSaat.Ms - bas > 270000) { Console.WriteLine("KALDI: süre doldu"); kal++; break; } }
        if (t.IsFaulted) { kal++; Console.WriteLine("KALDI beklenmeyen hata: " + t.Exception.InnerException); } foreach (var k in L) k.C.Dispose(); Console.WriteLine($"SAVAŞ AĞ: {gec} geçti, {kal} kaldı"); return kal == 0 ? 0 : 1;
    }

    static CanDurumu Durum(CanOlayi c) => new CanDurumu { Can = c.Can, Yelek = c.Zirh, Kask = c.KaskSeviyesi, KaskDayanim = c.KaskDayanimi };

    /// <summary>A, B'ye tek tek vurur; her isabette sunucunun yolladığı hasar ve can, çekirdeğin aynı girdilerle hesapladığıyla karşılaştırılır.</summary>
    static async Task Vur(Kisi A, Kisi B, string ad, string tur, string silah, int adet, int araMs, Action yolla, Func<double> taban)
    {
        double en = 0; int n = 0; string ayr = ""; int v0 = A.Vurus.Count, c0 = B.Canlar.Count, o0 = B.Olum;
        for (int i = 0; i < adet && B.Olum == o0; i++)
        {
            var once = B.Can; int v = A.Vurus.Count, c = B.Canlar.Count; yolla(); if (!await Bekle(() => A.Vurus.Count > v && (B.Canlar.Count > c || B.Olum > o0), 700)) { await Uyu(araMs); continue; } var u = Durum(once); double h = HasarHesabi.Uygula(ref u, taban(), tur, A.Vurus[v].Kafadan, silah); n++; double f = Math.Abs(h - A.Vurus[v].Hasar); if (B.Olum == o0) f = Math.Max(f, Math.Abs(u.Can - B.Can.Can)); en = Math.Max(en, f); ayr += $" {A.Vurus[v].Hasar:0.0}/{h:0.0}"; await Uyu(araMs);
        }
        D(ad, n >= Math.Min(2, adet) && en < 1.06, $"{n} isabet, en büyük fark {en:0.00} (sunucu/çekirdek){ayr}");
    }

    static async Task Hepsi(string sunVeri)
    {
        Kisi A = Yeni("A"), B = Yeni("B"); string ek = (DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 100000).ToString(); await A.C.Kayit("SvA_" + ek, "gizliA77", "gizliA77", true); await B.C.Kayit("SvB_" + ek, "gizliB77", "gizliB77", true); await Bekle(() => A.C.Baglanti.Bagli && B.C.Baglanti.Bagli && A.C.Hesap.Bilgi != null && B.C.Hesap.Bilgi != null); string gA = A.C.Hesap.Bilgi.Gid, gB = B.C.Hesap.Bilgi.Gid; A.C.Arkadaslar.IstekYolla(gB); var gl = new List<LobiKisi>(); await Bekle(() => { B.C.Arkadaslar.GelenIstekler(gl); return gl.Any(x => x.Gid == gA); }, 9000); B.C.Arkadaslar.Kabul(gA); await Bekle(() => A.C.Arkadaslar.Arkadas(gB), 9000);
        // ---------------------------------------------------------------- Ambar, karşı takımlar: hasar
        OdaDaveti od = null; B.C.OzelOda.DavetGeldi += x => od = x; await A.C.OzelOda.Kur("ambar", "manga", false, "1234"); await A.C.OzelOda.DavetEt(gB); await Bekle(() => od != null); await B.C.OzelOda.Gir(A.C.OzelOda.Oda.No, "1234"); await B.C.OzelOda.YerDegistir(1, 0); await Bekle(() => A.C.OzelOda.Oda.Oyuncular.Any(o => o.Kisi.Gid == gB && o.Takim == 1)); await A.C.OzelOda.Baslat(); D("Ambar maçı", await Bekle(() => A.Bas != null && B.Bas != null, 15000)); foreach (var k in L) { k.M.SahneHazir(); k.Yolla = true; k.Canta.Basla(null, 999, "M1911"); k.Silah = AgTablo.SilahNo("M1911"); }
        await Bekle(() => A.M.Arena.Faz == "oyna", 25000); int iB = B.M.Ben, dg = 0; float yk = A.Yer.y; Vector3 N(float x, float z) => new Vector3(x, yk, z); float ya = Mathf.Sign(A.Yer.x), yb = -ya;
        async Task Bulus() { async Task G(Kisi k, params Vector3[] p) { foreach (var v in p) await k.Yuru(v); } await Task.WhenAll(G(A, N(ya * 27, 13), N(ya * 20.6f, 14), N(ya * 12, 14.6f), N(ya * 6.5f, 14.8f), N(ya * 1f, 14.5f)), G(B, N(yb * 27, 13), N(yb * 20.6f, 14), N(yb * 12, 14.6f), N(yb * 1f, 14.5f))); A.Bak(B.Yer); B.Bak(A.Yer); await Uyu(700); }
        await Bulus(); var once = B.Can; A.Sirtta = true; await Uyu(400); await Vur(A, B, "yumruk 22", "yumruk", "", 2, 450, () => A.M.YumrukVurdu(iB), () => 22); A.Sirtta = false; await Uyu(700);
        await Vur(A, B, "bıçak hafif 70", "bicak", "", 1, 900, () => A.M.BicakVurdu(iB, false), () => 70); if (B.Olum == 0) await Vur(A, B, "bıçak ağır 105", "bicak", "", 1, 900, () => A.M.BicakVurdu(iB, true), () => 105); dg = B.Dogum; D("bıçakla öldü", await Bekle(() => B.Olum == 1, 1500)); await Bekle(() => B.Dogum > dg, 9000);
        await A.Yuru(N(ya * 6.5f, 14.8f)); await A.Yuru(N(ya * 12f, 14.6f)); async Task Gel() { await B.Yuru(N(yb * 27, 13)); await B.Yuru(N(yb * 20.6f, 14)); await B.Yuru(N(yb * 12, 14.6f)); await B.Yuru(N(yb * 3, 14.2f)); A.Bak(B.Yer); await Uyu(600); }
        await Gel(); var s = SilahVeri.Bul("M1911"); await Vur(A, B, "M1911 mermisi", "mermi", "M1911", 12, 260, () => { var namlu = A.Yer + Vector3.up * 1.4f; var y = (B.Yer + Vector3.up * 1.1f - namlu).normalized; A.Bak(B.Yer); A.Atis++; A.M.MermiVurdu(iB, A.Silah, namlu, y, false); }, () => HasarHesabi.Mermi(SilahDegeri.Tam(s.hasar), (B.Yer - A.Yer).magnitude, SilahDegeri.Tam(s.menzil), false)); var son = A.Olumler.LastOrDefault(); D("ölüm olayı: öldüren, tür, silah", B.Olum == 2 && son.Olduren == A.M.Ben && son.Tur == "mermi" && AgTablo.SilahAdi(son.Silah) == "M1911", $"{son.Olduren} {son.Tur} {AgTablo.SilahAdi(son.Silah)} efekt \"{son.Efekt}\"");
        A.M.Birak(); B.M.Birak(); A.Yolla = B.Yolla = false; await Uyu(1500); A.Bas = B.Bas = null;

        // ---------------------------------------------------------------- Çanakkale, aynı takım: yağma, çanta, bomba, sandık
        TakimDaveti td = null; B.C.Lobi.DavetGeldi += x => td = x; A.C.Lobi.Harita = "canakkale"; A.C.Lobi.Mod = "manga"; await A.C.Lobi.DavetEt(gB); await Bekle(() => td != null); B.C.Lobi.DavetYanitla(td, true); await Bekle(() => A.C.Lobi.KisiSayisi == 2 && B.C.Lobi.KisiSayisi == 2, 9000); B.C.Lobi.Hazir = true; await A.C.Eslesme.Ara(true); D("Çanakkale maçı", await Bekle(() => A.Bas != null && B.Bas != null, 15000) && A.Bas.Harita == "canakkale", "tohum " + A.Bas?.Tohum); foreach (var k in L) { k.M.SahneHazir(); k.Yolla = true; k.Silah = -1; k.Can.Can = 100; var e = new Dictionary<string, int>(); foreach (var kv in EsyaVeri.Baslangic) e[kv.Key] = kv.Key == "nade" ? 2 : kv.Key == "sis" || kv.Key == "med" ? 1 : kv.Value; k.Canta.Basla(e, EsyaVeri.Kapasite("")); }
        await Bekle(() => A.M.Faz == "savas", 20000); string dosya = Path.Combine(sunVeri, "yagma.json"); var ps = new ProcessStartInfo("node") { RedirectStandardError = true }; ps.Environment["SC_WEB"] = web; foreach (var x in new[] { Environment.GetEnvironmentVariable("AG_YAGMA"), "canakkale", A.Bas.Tohum.ToString(), dosya }) ps.ArgumentList.Add(x); var pr = Process.Start(ps); await Bekle(() => pr.HasExited, 60000);
        var g = SCJson.O(SCJson.Parse(File.ReadAllText(dosya))); var so = SCJson.L(g["soru"]); int si = 0; var no = SCJson.L(g["nokta"]).Select(q => SCJson.L(q).Select(S).ToArray()).ToList(); var tun = new List<TunelObegi>(); if (g["tun"] != null) foreach (var t in SCJson.L(g["tun"])) { if (t is Dictionary<string, object> q) tun.Add(new TunelObegi { X = S(q["x"]), Y = S(q["y"]), Z = S(q["z"]), Ux = S(q["ux"]), Uz = S(q["uz"]), Tur = q.ContainsKey("t") ? (int)S(q["t"]) : 0 }); else { var l = SCJson.L(t); tun.Add(new TunelObegi { X = S(l[0]), Y = S(l[1]), Z = S(l[2]), Ux = S(l[3]), Uz = S(l[4]), Tur = (int)S(l[5]) }); } }
        var Y = Ganimet.Mac((uint)A.Bas.Tohum, new GanimetHaritasi { Nokta = no, X = S(g["X"]), Z = S(g["Z"]), Dis = g["dis"] == null ? (int?)null : (int)S(g["dis"]), Cnk = (bool)g["cnk"], Tunel = tun.Count > 0 ? tun : null, Dolu = (x, z, r, y) => S(so[si++]) == 1 }); D("maç tohumundan yağma", Y.Count > 100 && si == so.Count, Y.Count + " eşya");

        EsyaAlindi? al = null; bool? yok = null; string iste = null; A.M.EsyaKalkti += x => { if (x.Id == iste) al = x; }; A.M.EsyaAlinamadi += (id, y) => { if (id == iste) yok = y; }; int alinan = 0, denenen = 0, olmayan = 0; string yazi = ""; var bitti = new HashSet<string>(); double sonMs = AgSaat.Ms + 60000;
        while (alinan < 5 && denenen < 25 && AgSaat.Ms < sonMs)
        {
            GanimetEsyasi e = default; float eu = 1e9f; Vector3 ey = default; foreach (var x in Y) { if (bitti.Contains(x.Id)) continue; var p = new Vector3(-(float)x.X, (float)x.Y, (float)x.Z); float u = (p - A.Yer).magnitude; if (u < eu) { eu = u; e = x; ey = p; } } if (e.Id == null) break; bitti.Add(e.Id); denenen++; await A.Yuru(ey); await Uyu(250); al = null; yok = null; iste = e.Id; A.M.EsyaAl(e.Id, true); await Bekle(() => al != null || yok != null, 1500);
            if (al != null) { alinan++; yazi += $" {e.Id}:{e.Tur}×{e.Adet}"; if (al.Value.Kisi != A.M.Ben || al.Value.Adet > 0 && al.Value.Adet != e.Adet) olmayan++; int ad = al.Value.Adet > 0 ? al.Value.Adet : e.Adet; string t = SavasCantasi.YerelAd(e.Tur); if (SavasCantasi.SilahMi(t)) A.Canta.SilahAl(t.Substring(2), -1, true); else A.Canta.Ekle(t, ad, true, true); } else if (yok == true) olmayan++;
        }
        D("yerdeki eşya sunucudakiyle aynı", alinan >= 2 && olmayan == 0, $"{denenen} denendi, {alinan} alındı, sunucuda olmayan ya da adedi farklı {olmayan};{yazi}; yer düzeltmesi {A.Duzeltme}");

        // çanta: sunucuya yazılır, kopup dönünce aynısı gelir
        await Uyu(3500); string k0 = JsonYaz.Yaz(A.Canta.Kaydet()); MacBaslangic dn = null; A.M.GeriDonuldu += b => dn = b; A.C.Baglanti.Kapat(); await A.C.Surdur(); await Bekle(() => dn != null || A.M.SurenMac != null, 8000); if (dn == null) await A.C.Eslesme.Don(); await Bekle(() => dn != null, 8000); var yeni = new SavasCantasi(); yeni.Basla(null, EsyaVeri.Kapasite("")); if (dn?.Donus?.Canta != null) yeni.Yukle(dn.Donus.Canta); string k1 = JsonYaz.Yaz(yeni.Kaydet()); D("çanta kaydı gidip geldi", dn?.Donus?.Canta != null && k0 == k1, k0 == k1 ? k0 : k0 + " ≠ " + k1); D("dönüşte alınan eşyalar", dn?.Donus != null && dn.Donus.AlinanEsyalar.Length >= alinan, dn?.Donus?.AlinanEsyalar.Length); A.M.SahneHazir();

        // sis ve bomba
        Vector3? sis = null; PatlamaOlayi? pt = null; AtilanBomba? nd = null; B.M.SisAcildi += v => sis = v; A.M.Patladi += x => { if ((x.Konum - A.Yer).magnitude < 15) pt = x; }; B.M.BombaAtildi += x => nd = x; A.M.BombaAt(A.Yer + Vector3.up * 1.5f, new Vector3(0, .5f, .8f).normalized, true); A.Canta.Kullan("sis"); double z0 = AgSaat.Ms; bool ss = await Bekle(() => sis != null, 6000); D("sis fitili " + BombaMotoru.SisFitil + " sn", ss && Math.Abs((AgSaat.Ms - z0) / 1000 - BombaMotoru.SisFitil) < .35, ((AgSaat.Ms - z0) / 1000).ToString("0.00") + " sn"); var y0 = new Vector3(0, .5f, .8f).normalized; D("ötekine giden atış yönü aynı", nd != null && (nd.Value.Hiz - y0).magnitude < .02f, nd?.Hiz + " / " + y0);
        await Uyu(1500); int c1; CanOlayi cA;
        // kendi üstüne: hasar çekirdekle aynı
        for (int i = 0; i < 2 && !A.Can.Yarali; i++) { cA = A.Can; c1 = A.Canlar.Count; pt = null; A.Canta.Kullan("nade"); z0 = AgSaat.Ms; A.M.BombaAt(A.Yer + Vector3.up * 1.4f + Vector3.forward * (i == 0 ? 3.2f : .3f), Vector3.down, false); await Bekle(() => pt != null, 7000); if (i == 0) D("bomba fitili " + BombaMotoru.Fitil(false) + " sn", pt != null && Math.Abs((AgSaat.Ms - z0) / 1000 - BombaMotoru.Fitil(false)) < .35, ((AgSaat.Ms - z0) / 1000).ToString("0.00") + " sn"); await Uyu(500); if (i > 0 || pt == null) continue; var p = pt.Value.Konum; double d = new Vector3(A.Yer.x - p.x, A.Yer.y + 1f - p.y - .6f, A.Yer.z - p.z).magnitude, h = HasarHesabi.Patlama(d, 8, 120); var u = Durum(cA); HasarHesabi.Uygula(ref u, h, "patlama", false, ""); D("patlama hasarı", A.Canlar.Count > c1 && Math.Abs(u.Can - A.Can.Can) < 2.5, $"{d:0.00} m, can {cA.Can} → sunucu {A.Can.Can}, çekirdek {u.Can:0.0}"); }
        // ölüm sandığı: bayılan A ölünce çantası yere konur
        D("bayıldı", A.Can.Yarali || A.Olum > 0, $"can {A.Can.Can}, kan {A.Can.Kan}"); MacSandigi sk = null; B.M.SandikKondu += x => { if (x.Kisi == A.M.Ben) sk = x; }; int ol = A.Olum; await Bekle(() => A.Olum > ol, 70000); var ic = A.Canta.Icerik(); A.M.SandigaKoy(ic); D("ölüm sandığı ötekinde göründü", await Bekle(() => sk != null, 4000) && sk.Icerik.Count() == ic.Count, sk == null ? "gelmedi, ölüm " + A.Olum : string.Join(",", sk.Icerik) + " / " + string.Join(",", ic)); A.M.Birak(); B.M.Birak(); await Uyu(300);
    }
}
