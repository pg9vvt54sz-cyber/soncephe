// RP sayfası: ödül şeridi, önizleme, UC ile açma, UC ile seviye alma, görevler, sezon sonu (gerçek sunucu).
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

static partial class ArayuzTesti
{
    static async Task Bolum_rp()
    {
        var a = await Oyuncu("rpa"); await Bas(a, "rp"); D("RP sayfası", await Bekle(() => Metin(a).Contains("RP SEVİYESİ"))); await Cek(a, "rp1", 300); D("sezon adı", Metin(a).Contains("PEMBE KRALİÇE"));
        await Bas(a, "p3"); await Cek(a, "rp2"); D("önizleme", Metin(a).Contains("RP 3 · PREMIUM")); await Bas(a, "sonraki"); D("sonraki ödül", Metin(a).Contains("RP 4 · PREMIUM")); await Bas(a, "KAPAT");
        await Ver(a.O.Ben, "\"sans.uc\":100"); await a.Istemci.Sans.Yenile(); await Bas(a, "rpac"); D("yetersiz UC", Metin(a).Contains("YETERSİZ UC")); await Cek(a, "rp3"); await Bas(a, "İPTAL");
        await Bas(a, "seviyeal"); await Cek(a, "rp4"); D("seviye penceresi", Metin(a).Contains("SEVİYE SATIN AL") && Metin(a).Contains("Tutar") && Metin(a).Contains("Bakiye")); await Bas(a, "n5"); D("UC yetmiyor", Metin(a).Contains("UC AL") && a.Ust.Kok.Bul("satinal") == null); await Bas(a, "n1"); await Bas(a, "satinal"); D("bir seviye alındı, 50 UC düştü", await Bekle(() => a.Istemci.Rp.Seviye == 1 && a.Istemci.Cuzdan.Uc == 50), a.Istemci.Rp.Seviye + "/" + a.Istemci.Cuzdan.Uc); await Cek(a, "rp5", 700); await Uyu(2600);
        await Ver(a.O.Ben, "\"sans.uc\":9000"); await a.Istemci.Sans.Yenile(); await Bas(a, "rpac"); await Cek(a, "rp6"); await Bas(a, "satinal"); D("RP açıldı", await Bekle(() => a.Istemci.Rp.Premium) && a.Istemci.Cuzdan.Uc == 9000 - a.Istemci.Rp.Fiyat); await Cek(a, "rp7", 700); await Bas(a, "ÖDÜLÜ AL"); D("ödüller alındı", await Bekle(() => a.Istemci.Rp.AlinanPremium.Count > 0)); await Cek(a, "rp8", 700); await Bas(a, "TAMAM");
        await Bas(a, "seviyeal"); await Bas(a, "n10"); await Bas(a, "arti"); D("adet 11", Metin(a).Contains("+11")); await Cek(a, "rp9"); await Bas(a, "n100"); await Bas(a, "satinal"); D("100. seviye", await Bekle(() => a.Istemci.Rp.Seviye == 100)); await Uyu(2600); await Cek(a, "rp10"); D("100. seviyede satın alma kapalı", !Metin(a).Contains("SEVİYE AL")); long uc0 = a.Istemci.Cuzdan.Uc;
        await Bas(a, "tumu"); D("kutlama", await Bekle(() => Metin(a).Contains("TEBRİKLER"))); await Cek(a, "rp11", 700); await Bas(a, "ÖDÜLLERİ GÖR"); await Cek(a, "rp12", 700); D("ödül UC'si geldi", a.Istemci.Cuzdan.Uc > uc0); await Bas(a, "TAMAM"); D("alınacak ödül kalmadı", !Enumerable.Range(1, 100).Any(i => a.Istemci.Rp.OdulAlinabilir(true, i) || a.Istemci.Rp.OdulAlinabilir(false, i)));
        await Bas(a, "rs_gun"); await Cek(a, "rp13"); D("giriş görevi alınabilir", a.Istemci.Rp.Gunluk.Any(g => g.Durum == 1)); int p0 = a.Istemci.Rp.Puan; await Bas(a, "gorevtumu"); D("görev puanı", await Bekle(() => a.Istemci.Rp.Puan > p0 || a.Istemci.Rp.Gunluk.All(g => g.Durum != 1))); await Cek(a, "rp14"); await Bas(a, "rs_haf"); await Cek(a, "rp15"); await Bas(a, "hf3"); D("kilitli hafta", Metin(a).Contains("sonra açılır")); await Bas(a, "rs_sez"); await Cek(a, "rp16"); await Bas(a, "rs_bil"); await Cek(a, "rp17"); D("bilgi", Metin(a).Contains("SEZON BİLGİLERİ"));
        await Bas(a, "geri"); D("lobiye dönüldü", a.Ust is LobiEkrani); a.O.RpAc(a.Istemci.Rp.PremiumOduller.Last(o => o != null).Anahtarlar[0]); await Uyu(400); D("envanterden ödüle", Metin(a).Contains("RP 100 · PREMIUM")); await Cek(a, "rp18");
    }
}
