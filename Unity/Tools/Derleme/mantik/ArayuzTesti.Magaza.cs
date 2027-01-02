// Mağaza (60 / 500 UC sandık): lobiden açılış, içerik ve olasılıklar, 1 ve 10 açma, UC yetmemesi, mağazada olmayan eşya, envanterden geçiş (gerçek sunucu).
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

static partial class ArayuzTesti
{
    static async Task Bolum_magaza()
    {
        var a = await Oyuncu("mga"); var S = a.Istemci.Sans; await Ver(a.O.Ben, "\"sans.uc\":5000"); await Bas(a, "sepet"); D("alışveriş arabası mağazayı açtı", a.Ust is SansEkrani); D("mağaza listesi", await Bekle(() => S.Liste.Count > 0)); await Uyu(200); D("UC güncel", a.Istemci.Cuzdan.Uc == 5000, a.Istemci.Cuzdan.Uc); await Cek(a, "mg1", 400);
        string[] h = S.Liste.Select(l => (string)((System.Collections.Generic.List<object>)l)[0]).ToArray(); D("yalnız iki silah, kıyafet ve eldiven", h.Where(k => k[0] == 'o').OrderBy(k => k).SequenceEqual(new[] { "o.M416.1", "o.M416.5" }) && h.All(k => k[0] == 'o' || k[0] == 'e' || k[0] == 'y'), h.Length); D("her eşya katalogda", h.All(k => EsyaKatalogu.Hak(k) != null && EsyaKatalogu.Hak(k).Magazada)); D("çanta mağazada", h.Contains("y.canta.turk"));
        D("fiyatlar 60 ve 500", Metin(a).Contains("60 UC") && Metin(a).Contains("500 UC") && Metin(a).Contains("10 AÇ")); D("başlık ve kırmızı sınıf", Metin(a).Contains("MAĞAZA") && Metin(a).Contains("Kızıl Efsane") && Metin(a).Contains("Buz Diyarı") && Metin(a).Contains("Maskara"));
        await BasL(a, "kat-y"); await Cek(a, "mg2", 300); a.O.SansAc("o.M416.1"); await Uyu(300); await Bas(a, "olasilik"); D("kırmızı silahın şansı %0,15", Metin(a).Contains("çıkma şansı %0,15"), Metin(a).Length); await Cek(a, "mg3", 300); a.O.SansAc("y.canta.turk"); await Uyu(300); await Bas(a, "sonraki"); await Bas(a, "onceki"); await Bas(a, "tamekran"); await Cek(a, "mg3b"); D("ön izleme açıldı", !Metin(a).Contains("10 AÇ")); await Bas(a, "tamekran"); await Bas(a, "olasilik"); D("çantanın şansı %1", Metin(a).Contains("Ay Yıldız Çantası") && Metin(a).Contains("çıkma şansı %1")); await Cek(a, "mg4", 300); await Bas(a, "olaskapat"); D("olasılıklar kapandı", !Metin(a).Contains("çıkma şansı"));
        await Bas(a, "cevir1"); await Uyu(600); await Cek(a, "mg5"); D("tekli sonuç", await Bekle(() => Metin(a).Contains("Bakiye"), 12000)); await Cek(a, "mg6", 700); long s1 = a.Istemci.Cuzdan.Uc; D("tekli 60 UC düştü", s1 >= 4940 && s1 <= 4960 || s1 > 4960 && s1 <= 5440, s1); await Bas(a, "TAMAM");
        await Bas(a, "cevir10"); await Uyu(600); D("onlu sonuç", await Bekle(() => Metin(a).Contains("Bakiye"), 12000)); await Cek(a, "mg7", 700); long s2 = a.Istemci.Cuzdan.Uc; D("onlu 500 UC düştü", s2 < s1 && s2 >= s1 - 500, s2); D("bakiye yazısı sunucununki", Metin(a).Contains("Bakiye " + Kit.Sayi(s2) + " UC")); await Bas(a, "TAMAM");
        await Ver(a.O.Ben, "\"sans.uc\":3"); await S.Yenile(); await Bas(a, "cevir1"); D("yetersiz UC", Metin(a).Contains("Yeterli UC yok: 3/")); await Bas(a, "geri"); D("lobiye döndü", a.Ust is LobiEkrani);
        a.O.SansAc("k.buz"); await Uyu(200); D("mağazada olmayan eşya açılmaz", a.Ust is LobiEkrani && Metin(a).Contains("şu an mağazada yok"));
        var b = await Oyuncu("mgb", 1024, 768); b.O.EnvanterAc("o.M416.1"); await Uyu(300); await Cek(b, "mg8", 300); D("envanterde kilitli, mağazaya yönlendirir", Metin(b).Contains("Mağaza sandığından çıkar")); await Bas(b, "b:MAĞAZAYA GİT"); D("mağaza açıldı", b.Ust is SansEkrani); await Bekle(() => b.Istemci.Sans.Liste.Count > 0); await Cek(b, "mg9", 400);
        b.O.EnvanterAc("y.canta.turk"); await Uyu(300); D("çanta envanterde", Metin(b).Contains("Ay Yıldız Çantası")); await Cek(b, "mg10", 300); b.O.EnvanterAc("k.buz"); await Uyu(300); D("sandık deseni kilitli", Metin(b).Contains("KİLİTLİ") && Metin(b).Contains("şu an mağazada yok"));
    }
}
