// Paketin ilk açılışından Eğitim'e kadar olan yolun motorsuz sınanabilen parçaları: hata kaydı, çizilemeyen ekran, sunucu adresi yokken giriş formu, Eğitim'in başlangıç yerleri ve ilk hareketler, havadaki araçtan inişte ilk durum.
//   mantik_calistir.py AcilisTesti.cs ArayuzDokum.cs <Unity klasörü>
using System; using System.IO; using System.Linq; using System.Threading; using SonCephe.Map; using SonCephe.Web; using SonCephe.Web.Arayuz; using SonCephe.Web.Hareket; using SonCephe.Web.Harita; using SonCephe.Web.Oyun; using SonCephe.Web.Savas; using UnityEngine;
static class AcilisTesti
{
    static int gec, kal; static void D(string ad, bool ok, object ek = null) { if (ok) gec++; else kal++; Console.WriteLine((ok ? "GEÇTİ " : "KALDI ") + ad + (ek == null ? "" : ": " + ek)); }
    sealed class Sessiz : IHareketOlay { public double hasar; public void Ses(string a, double v) { } public void Hasar(double n) => hasar += n; public void Ayak(SonCephe.Web.Hareket.Nokta p, double h) { } }
    sealed class Bozuk : Ekran { public bool boz = true; public int n; public override bool Kaplar => false; public override Dugum Ciz() { n++; if (boz) throw new InvalidOperationException("sınama"); return Dugum.Yaz("tamam", 12, Tip.B5, "#fff"); } }
    sealed class Duz : Ekran { public override bool Kaplar => false; public override Dugum Ciz() => Dugum.Yaz("sağlam", 12, Tip.B5, "#fff"); }

    static int Main(string[] a)
    {
        Kayit(); Ekranlar(a[0]); string v = Path.Combine(a[0], "Assets/SonCephe/Art/Web/Veri"); foreach (var h in new[] { "egitim", "arena", "ambar" }) Yerler(h, v); Egitim(v); Console.WriteLine($"SONUÇ: {gec} geçti, {kal} kaldı"); return kal == 0 ? 0 : 1;
    }

    static void Kayit()
    {
        var k = new HataKaydi(); D("boş kayıt", k.Sayi == 0 && k.SonHata == ""); D("yeni hata", k.Ekle(1, "istisna", "A", "x\ny")); int s = k.Surum; for (int i = 0; i < 500; i++) k.Ekle(2, "istisna", "A", "x\ny"); D("yinelenen bir kez yazılır, dosya yeniden yazılmaz", k.Sayi == 501 && k.Surum == s && k.Metin("", null).Contains("×501"));
        for (int i = 0; i < 200; i++) k.Ekle(3, "hata", "B" + i, null); var m = k.Metin("cihaz", "eski"); D("ilk hata ve son hatalar kalır, arası atlanır", m.Contains("] ×501 A") && m.Contains("B0\n") && m.Contains("B199") && !m.Contains("B100\n") && m.Contains("ayrı hata atlandı") && m.Contains("cihaz") && m.EndsWith("eski"), m.Length + " harf");
        D("uzun yığın kısalır", k.Ekle(4, "istisna", new string('z', 9000), string.Join("\n", Enumerable.Range(0, 400).Select(i => "satır " + i))) && k.Metin("", null).Length < m.Length + 4000); D("adım", k.Adim(1, "lobi") && !k.Adim(2, "lobi") && k.SonAdim == "lobi"); for (int i = 0; i < 300; i++) k.Adim(i, "a" + i); D("adımlar sınırlı", !k.Metin("", null).Contains(" a200\n") && k.Metin("", null).Contains(" a299\n"));
        D("yarıda kapanma", HataKaydi.Yarida(HataKaydi.OturumYaz("on", "Eğitim yükleniyor"), out var ad) && ad == "Eğitim yükleniyor" && !HataKaydi.Yarida(HataKaydi.OturumYaz("arka", "x"), out _) && !HataKaydi.Yarida("", out _) && !HataKaydi.Yarida(null, out _));
        var q = new HataKaydi(); var t = Enumerable.Range(0, 8).Select(i => new Thread(() => { for (int j = 0; j < 2000; j++) { q.Ekle(j, "hata", "t" + (j % 90), null); if (j % 200 == 0) q.Metin("", null); } })).ToArray(); foreach (var x in t) x.Start(); foreach (var x in t) x.Join(); D("sekiz iş parçacığından yazılır", q.Sayi == 16000);
    }

    static void Ekranlar(string kok)
    {
        var c = new Dokum(kok); var Y = new ArayuzYonetici(c, new SinamaCihaz()); c.Y = Y; Y.Boyut(844, 390, 0, 0, 0, 0); var b = Y.Ac(new Bozuk()); var d = Y.Ac(new Duz()); bool atti = false; try { Y.Guncelle(.016); } catch (InvalidOperationException) { atti = true; } D("dinleyen yoksa hata yukarı gider", atti);
        Ekran bozulan = null; int n = 0; Y.CizimHatasi = (e, h) => { bozulan = e; n++; }; b.Yenile(); d.Yenile(); Y.Guncelle(.016); D("çizilemeyen ekran bildirilir, öteki ekran çizilir", bozulan == b && b.Kok == null && d.Kok != null && n == 1); Y.Guncelle(.016); D("her karede yinelenmez", n == 1); b.boz = false; b.Yenile(); Y.Guncelle(.016); D("düzelince çizilir", b.Kok != null && n == 1);
        var once = b.Kok; b.boz = true; b.Yenile(); Y.Guncelle(.016); D("çizilmiş ekranın eski görüntüsü kalır", b.Kok == once && n == 2);
    }

    // haritanın bütün başlangıç, doğuş, araç ve masa yerleri yerin üstünde ve engelsiz mi
    static void Yerler(string ad, string v)
    {
        var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(v, "harita_" + ad + ".bytes"))); var H = new HaritaCarpisma(P); int n = 0, alt = 0, engel = 0; void Bak(double x, double z) { double y = H.Yer(x, z); n++; if (H.Zemin(x, z, y) > y + .02) alt++; if (H.Engel(x, z, .35, y)) engel++; }
        foreach (var o in P.L("inis")) { var q = HaritaPaketi.Dizi(o); Bak(q[0], q[1]); } foreach (var l in P.L("dogus")) foreach (var o in SCJson.L(l)) { var q = HaritaPaketi.Dizi(o); Bak(q[0], q[1]); } D(ad + ": başlangıç yerleri yerin altında ya da engelin içinde değil", n > 0 && alt == 0 && engel == 0, $"{n} yer, altta {alt}, engelde {engel}");
    }

    static void Egitim(string v)
    {
        var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(v, "harita_egitim.bytes"))); var C = new HaritaCarpisma(P); var K = new HaritaCarpismaKoprusu(C, P); var ol = new Sessiz(); var M = new OyuncuMantigi(K, ol, new HareketGovde()); HaritaCarpismaKoprusu.Merdivenler(C, P, M.merdiven.liste); M.p.yasiyor = true; var b = HaritaPaketi.Dizi(P.L("inis")[0]); double t = 10; OyuncuGirdi G = default; G.bos = true;
        void Kos(double s, Action her = null) { for (double u = 0; u < s; u += 1 / 60.0) { t += 1 / 60.0; M.Kare(1 / 60.0, t, G); if (her != null) her(); } }
        float yon = b.Length > 2 ? WebKoordinat.Yon((float)b[2]) : 0f; double y0 = C.Yer(b[0], b[1]); M.Sifirla(b[0], y0, b[1], HM.PI - yon * Mathf.Deg2Rad); Kos(2); D("Eğitim'de 2 sn durunca düşmez, kaymaz, hasar almaz", Math.Abs(M.p.pos.y - y0) < .02 && HM.Boy(M.p.pos.x - b[0], M.p.pos.z - b[1]) < .02 && ol.hasar == 0 && M.hal == HareketHali.Yer, $"y {y0:0.00} → {M.p.pos.y:0.00}");
        double Git(double sn, bool depar, double cubuk = 1) { M.Sifirla(b[0], y0, b[1], HM.PI - yon * Mathf.Deg2Rad); double x = M.p.pos.x, z = M.p.pos.z; G.cubukY = cubuk; G.depar = depar; Kos(sn); G.cubukY = 0; G.depar = false; return HM.Boy(M.p.pos.x - x, M.p.pos.z - z); }
        double yr = Git(2, false, .5), ks = Git(2, false), dp = Git(2, true); D("yarım çubukla yürür, tam çubukla koşar, deparda en hızlı", yr > 1 && ks > yr * 1.1 && dp > ks, $"{yr:0.0} m, {ks:0.0} m, {dp:0.0} m"); Kos(1); double en = 0; M.Zipla(); Kos(1.5, () => en = Math.Max(en, M.p.pos.y - y0)); D("zıplar ve yere iner", en > .4 && Math.Abs(M.p.pos.y - C.Zemin(M.p.pos.x, M.p.pos.z, M.p.pos.y)) < .02, $"{en:0.00} m");
        D("çömelir, sürünür, kalkar", M.DurusDugmesi(1) && M.p.durus == 1 && M.DurusDugmesi(2) && M.p.durus == 2 && M.DurusDugmesi(2) && M.p.durus == 0);
        // eğitim araçları ve hedef askerler
        int ar = 0, kt = 0; foreach (var o in P.L("arac")) { var l = SCJson.L(o); double x = HaritaPaketi.Sayi(l[1]), z = HaritaPaketi.Sayi(l[2]); ar++; if (C.Zemin(x, z, C.Yer(x, z)) > C.Yer(x, z) + .3) kt++; } D("araçlar yerin üstünde", ar > 0 && kt == 0, ar); int kn = 0; foreach (var (y, _) in Poligon.Kuklalar) if (Math.Abs(C.Zemin(-y.x, y.z, y.y + .3) - y.y) > .05) kn++; D("hedef askerler yerde", Poligon.Kuklalar.Length > 0 && kn == 0, Poligon.Kuklalar.Length + ", havada/altta " + kn); foreach (var e in Poligon.Masalar()) if (e.yer.y < C.Yer(-e.yer.x, e.yer.z)) kn++; D("masadaki eşyalar yerin üstünde", kn == 0);
        // havadaki araçtan iniş: AracSurucu.In → Sifirla + HavayaBirak. Sunucuya giden ilk paket (UcakAtlayis.Yer) bu hâle bakar: 'hava' olmazsa sunucu düşüşü atlar
        M.Sifirla(b[0], 60, b[1], 0); M.HavayaBirak(3, -4, 2); D("havada araçtan inince ilk durum: hava", M.hal == HareketHali.Hava && !M.parasut); G = default; Kos(1 / 60.0); D("ilk kareden sonra da hava", M.hal == HareketHali.Hava && M.p.pos.y > 55, M.p.pos.y.ToString("0.0")); Kos(12); D("sonunda iner", M.hal == HareketHali.Yer && M.p.pos.y < 5, M.p.pos.y.ToString("0.0"));
    }
}
