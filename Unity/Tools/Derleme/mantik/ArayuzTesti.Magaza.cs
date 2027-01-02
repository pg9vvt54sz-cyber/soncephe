// Mağaza sandığı: (159) satılan eşya kalmadı; sayfa boş olduğunu söyler, açma düğmesi yoktur, sunucu çevirmeyi reddeder ve UC harcanmaz (gerçek sunucu).
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

static partial class ArayuzTesti
{
    static async Task Bolum_magaza()
    {
        var a = await Oyuncu("mga"); var S = a.Istemci.Sans; await Ver(a.O.Ben, "\"sans.uc\":5000"); await Bas(a, "sepet"); D("alışveriş arabası mağazayı açtı", a.Ust is SansEkrani); await S.Yenile(); await Uyu(300); D("satılan eşya yok", S.Liste.Count == 0 && Metin(a).Contains("Mağazada şu an satılan eşya yok."), S.Liste.Count); D("açma düğmesi yok", a.Ust.Kok.Bul("cevir1") == null && a.Ust.Kok.Bul("cevir5") == null && !Metin(a).Contains("5 AÇ")); D("UC görünür", a.Istemci.Cuzdan.Uc == 5000, a.Istemci.Cuzdan.Uc); await Cek(a, "mg1", 400);
        string kod = ""; try { await S.Cevir(1); } catch (AgHata h) { kod = h.Kod; } D("çevirme reddedildi, UC durdu", kod == "bos" && a.Istemci.Cuzdan.Uc == 5000, kod); await Bas(a, "geri"); D("lobiye döndü", a.Ust is LobiEkrani); D("lobi kartında mağaza yok", !Metin(a).Contains("MASKARA"));
        a.O.SansAc("a.SporAraba"); await Uyu(300); D("Kızıl GT etkinliği açılır", a.Ust is EtkinlikEkrani); a.Y.Ust.Geri();
    }
}
