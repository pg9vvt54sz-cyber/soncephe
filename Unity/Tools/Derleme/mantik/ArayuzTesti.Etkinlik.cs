// Etkinlik sayfası (Kızıl GT yarış yolu): lobiden açılış, atış, fiyatın kademeli artması, UC yetmemesi, arabanın kazanılması, garaj (gerçek sunucu).
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

static partial class ArayuzTesti
{
    static async Task Bolum_etkinlik()
    {
        var a = await Oyuncu("etk"); var E = a.Istemci.Etkinlik; await Cek(a, "etk0"); await Bas(a, "sonraki"); await Bas(a, "etkinlik"); D("lobi kartı sayfayı açtı", a.Ust is EtkinlikEkrani); await a.Istemci.Sans.Yenile(); await Ver(a.O.Ben, "\"sans.uc\":600"); await E.Yenile(); D("durum geldi", await Bekle(() => Metin(a).Contains("ADIM KALDI"))); await Cek(a, "etk1", 300);
        async Task<bool> At() { int n = E.Durum.Atis; await Bas(a, "at"); return await Bekle(() => E.Durum.Atis == n + 1 && (Metin(a).Contains($"{n + 2}. atış") || Metin(a).Contains("TEBRİKLER")), 9000); }
        await Bas(a, "at", 700); await Cek(a, "etk2"); D("ışık dönerken araba kıpırdamaz", Metin(a).Contains("1. atış") && a.Ust.Kok.Bul("sayi").Metin().Trim() == "10"); D("ekran yanıyor", !a.Ust.Kok.Bul("ekran1").sonuk || !a.Ust.Kok.Bul("ekran2").sonuk); D("2 adım %10", E.Durum.Kirmizi == 10 && Metin(a).Contains("%90"), E.Durum.Kirmizi); D("ilk atış bitti", await Bekle(() => Metin(a).Contains("2. atış"), 9000)); D("500 UC düştü", a.Istemci.Cuzdan.Uc == 100, a.Istemci.Cuzdan.Uc); D("1 ya da 2 adım", E.Durum.Adim == 1 || E.Durum.Adim == 2); D("sıradaki 1.000", E.Durum.Fiyat == 1000); await Cek(a, "etk3");
        await Bas(a, "at"); D("UC yetmeyince atılmaz", Metin(a).Contains("Yetersiz UC") && E.Durum.Atis == 1); await Uyu(300);
        await Ver(a.O.Ben, "\"sans.uc\":30000"); await E.Yenile(); int i = 0; while (!E.Durum.Var && i++ < 10) { if (!await At()) { D("atış bitmedi", false, i); break; } if (i == 2) await Cek(a, "etk4"); }
        D("Kızıl GT kazanıldı", E.Durum.Var && E.Durum.Adim == 10 && a.Istemci.Profil.Haklar.Contains(Etkinlik.Odul)); D("harcanan doğru", E.Durum.Harcanan == E.Durum.Toplam(E.Durum.Atis) && 30000 - a.Istemci.Cuzdan.Uc == E.Durum.Harcanan - 500, E.Durum.Harcanan + "/" + a.Istemci.Cuzdan.Uc); await Cek(a, "etk5", 600);
        await Bas(a, "TAMAM"); await Cek(a, "etk6"); D("yeniden atılamaz", Metin(a).Contains("SENİN") && Metin(a).Contains("GARAJDA GÖR") && !Metin(a).Contains("ADIM KALDI")); await Bas(a, "garaj", 400); D("garajda açıldı", a.Ust is EnvanterEkrani && Metin(a).Contains("KULLAN")); await Cek(a, "etk7");
        var b = await Oyuncu("etb", 1024, 768); b.O.EnvanterAc(Etkinlik.Odul); await Uyu(300); D("envanterde etkinliğe yönlendirir", Metin(b).Contains("Kızıl GT etkinliğinde kazanılır")); await Bas(b, "b:ETKİNLİĞE GİT"); D("etkinlik açıldı", b.Ust is EtkinlikEkrani); await Bekle(() => Metin(b).Contains("ADIM KALDI")); await Cek(b, "etk8", 300);
    }
}
