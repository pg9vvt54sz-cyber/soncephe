// UC sayfası, şans sandığı, envanter ve karakter (gerçek sunucu).
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

static partial class ArayuzTesti
{
    static async Task Kay(SinamaUygulamasi a, string ad, float v) { a.Y.Ust.kayma[ad] = v; a.Y.Ust.Yenile(); await Uyu(60); }
    /// <summary>Sanal ızgarada öğe görünene kadar kaydırıp basar.</summary>
    static async Task BasL(SinamaUygulamasi a, string ne) { for (int i = 0; i < 40 && a.Y.Ust.Kok.Bul(ne) == null; i++) await Kay(a, "iz", i * 200); await Bas(a, ne); }
    static async Task Bolum_uc()
    {
        var a = await Oyuncu("uca"); a.O.Sayfa("uc"); D("UC paketleri geldi", await Bekle(() => a.Istemci.Uc.Paketler.Length > 0)); await Cek(a, "uc1", 400); D("bonus yazısı", Metin(a).Contains("SATIN ALMA BONUSU") && Metin(a).Contains("₺"));
        await Bas(a, "paket2"); await Cek(a, "uc2"); D("paket kartı", Metin(a).Contains("Oyunun içinden ödeme alınmaz")); await Bas(a, "talep"); D("talep açıldı", await Bekle(() => a.Istemci.Uc.Talepler.Any(t => t.Durum == UcTalepDurumu.Bekliyor)) && Metin(a).Contains("Talep kodun")); await Cek(a, "uc3", 300); var uc0 = a.Istemci.Cuzdan.Uc; D("talep UC vermez", uc0 == a.Istemci.Cuzdan.Uc); await Bas(a, "TAMAM"); D("onay bekliyor", Metin(a).Contains("ONAY BEKLİYOR"));
        await Bas(a, "paket2"); await Bas(a, "VAZGEÇ"); D("talepten vazgeçildi", await Bekle(() => !Metin(a).Contains("ONAY BEKLİYOR"))); await Bas(a, "geri"); D("lobi", a.Ust is LobiEkrani);
        // şans sandığı
        await Ver(a.O.Ben, "\"sans.uc\":5000"); a.O.SansAc("k.buz"); D("sandık listesi", await Bekle(() => a.Istemci.Sans.Liste.Count > 0)); await Uyu(200); D("UC güncel", a.Istemci.Cuzdan.Uc == 5000); await Cek(a, "sans1", 300); D("seçili eşyanın şansı", Metin(a).Contains("Buz Sandığı") && Metin(a).Contains("çıkma şansı %"));
        await Bas(a, "cevir10"); await Uyu(600); await Cek(a, "sans2"); D("sonuç", await Bekle(() => Metin(a).Contains("Bakiye"), 12000)); await Cek(a, "sans3", 700); D("UC düştü", a.Istemci.Cuzdan.Uc < 5000); var uc1 = a.Istemci.Cuzdan.Uc; D("bakiye yazısı sunucununki", Metin(a).Contains("Bakiye " + Kit.Sayi(uc1) + " UC")); await Bas(a, "TAMAM"); await Ver(a.O.Ben, "\"sans.uc\":3"); await a.Istemci.Sans.Yenile(); await Bas(a, "cevir1"); D("yetersiz UC", Metin(a).Contains("Yeterli UC yok: 3/"));
    }
    static async Task Bolum_envanter()
    {
        var a = await Oyuncu("enva"); var p = a.Istemci.Profil; a.O.Sayfa("envanter"); await Cek(a, "iv1", 300); D("üst kıyafetler", Metin(a).Contains("Üst kıyafetler") && Metin(a).Contains("Tamamlandı"));
        var ust = EsyaKatalogu.Bolum("y:ust").First(e => a.O.Dolap.Acik(e) && !a.O.Dolap.Takili(e)); await BasL(a, "e:" + ust.Hak); D("seçince kuşanılmaz", a.O.Dolap.Eq("ust") == "std"); await Cek(a, "iv1b"); await Bas(a, "b:KUŞAN"); D("kuşanıldı", a.O.Dolap.Eq("ust") == ust.Id && a.O.Dolap.KusamKodu().StartsWith(ust.Id + ",std,std,std,std,,,kucuk_col,haki,ilkyardim"));
        await Bas(a, "k:kostum"); var kos = EsyaKatalogu.Bolum("y:kostum").First(e => a.O.Dolap.Acik(e)); await BasL(a, "e:" + kos.Hak); await Bas(a, "b:KUŞAN"); D("destansı", a.O.Dolap.Eq("kostum") == kos.Id); await Cek(a, "iv1c"); await Bas(a, "k:ust"); await BasL(a, "e:y.ust.std"); await Bas(a, "b:KUŞAN"); D("parça seçilince destansı çıkar", a.O.Dolap.Eq("kostum") == "" && a.O.Dolap.Eq("ust") == "std"); await Bas(a, "iki"); await Cek(a, "iv1d"); D("tamamlananlar", Metin(a).Contains("1/1"));
        await Bas(a, "a:muhimmat"); await Cek(a, "iv2"); await BasL(a, "e:AKM"); await Cek(a, "iv3"); D("AKM desenleri", Metin(a).Contains("AKM · ")); var des = EsyaKatalogu.Desenler("AKM").First(e => a.O.Dolap.Acik(e) && e.Id != a.O.Dolap.Desen("AKM")); await BasL(a, "e:" + (des.Hak.Length > 0 ? des.Hak : des.Id)); await Bas(a, "b:KULLAN"); D("desen takıldı", a.O.Dolap.Desen("AKM") == des.Id && a.O.Dolap.DesenKodu()[1] == des.Harf[0]); D("kod 25 harf", a.O.Dolap.DesenKodu().Length == 25); await Bas(a, "b:1"); D("1. silah AKM, 2. silah M416", p.Silah == "AKM" && p.Silah2 == "M416"); await Bas(a, "dsGeri");
        await Bas(a, "k:bicak"); await Cek(a, "iv4"); await BasL(a, "e:b.karambit"); await Cek(a, "iv4b"); await Bas(a, "b:KUŞAN"); D("karambit", a.O.Dolap.Bicak == "karambit" && a.O.Dolap.DesenKodu()[10] == 'r'); await Bas(a, "k:bomba"); await Cek(a, "iv4c"); await Bas(a, "k:eldd"); await BasL(a, "e:e.karbon"); await Bas(a, "b:KULLAN"); D("eldiven", a.O.Dolap.Eldiven == "karbon"); await Cek(a, "iv4d");
        await Bas(a, "a:arac"); await Cek(a, "iv5"); D("araçlar", Metin(a).Contains("Bir araca dokun")); await BasL(a, "e:a.Toros"); await Cek(a, "iv6"); await BasL(a, "e:a.TorosAlev"); await Bas(a, "b:KULLAN"); D("araç seçildi", a.O.Dolap.Arac("sedan") == "TorosAlev"); await Kay(a, "iz", 600); await Cek(a, "iv6b"); D("kilitli araç", Metin(a).Contains("RP 75"));
        await Bas(a, "a:techizat"); await Cek(a, "iv7a"); await Bas(a, "a:kasa"); await BasL(a, "e:k.karbon"); await Bas(a, "b:KULLAN"); D("sandık", a.O.Dolap.Kasa == "karbon" && a.O.Dolap.DesenKodu()[8] == 'k'); await Cek(a, "iv7");
        await Bas(a, "a:giysi"); await Bas(a, "ara"); await Uyu(100); await Yaz(a, "ara", "şapka"); await Cek(a, "iv9"); await Yaz(a, "ara", "KOT"); D("arama", Metin(a).Contains("1/1")); await Yaz(a, "ara", "zzz"); D("boş arama", Metin(a).Contains("Burada sahip olduğun eşya yok."));
        await Bas(a, "kar"); await Cek(a, "iv8", 300); D("yalnız Can ve Elif", a.Ust.Kok.Bul("kar:Can") != null && a.Ust.Kok.Bul("kar:Elif") != null && a.Ust.Kok.Bul("kar:Ali") == null); await Bas(a, "kar:Elif"); D("Elif", p.Karakter == "Elif" && p.Silah == "AKM"); await Bas(a, "geri"); await Bas(a, "kapat"); D("lobi", a.Ust is LobiEkrani);
        // kayıt sunucuya gitti mi: başka cihazdan girince aynı
        D("sunucu kaydetti", await Bekle(() => a.Istemci.Profil.Karakter == "Elif", 100)); await Uyu(3500); a.O.EnvanterAc("a.PembeCabrio"); await Cek(a, "iv10", 200); D("kilitli eşyaya git", Metin(a).Contains("RP’YE GİT")); await Bas(a, "b:RP’YE GİT"); D("RP önizlemesi", await Bekle(() => Metin(a).Contains("RP 75 · PREMIUM")));
    }
}
