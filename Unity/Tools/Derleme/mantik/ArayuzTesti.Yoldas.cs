// Web istemcisiyle karşılaştırma için çevrim içi tutulan hesaplar: yalnız SC_YOLDAS=<gid> verilirse çalışır, sınama sayılmaz.
using System; using System.Threading.Tasks; using SonCephe.Web.Ag;

static partial class ArayuzTesti
{
    static async Task Bolum_yoldas()
    {
        string g = Environment.GetEnvironmentVariable("SC_YOLDAS"); if (string.IsNullOrEmpty(g)) return; int sn = int.TryParse(Environment.GetEnvironmentVariable("SC_YOLDAS_SN"), out int n) ? n : 70;
        var a = await Oyuncu("yola"); var b = await Oyuncu("yolb"); var c = await Oyuncu("yolc"); await Ver(a.O.Ben, "\"name\":\"Kaptan\",\"uk\":\"tr\"," + RutbeAlan(3900, 25, 9)); await Ver(b.O.Ben, "\"name\":\"Uzun İsimli Oyuncu\""); await Ver(c.O.Ben, "\"name\":\"Gökçe\"");
        foreach (var x in new[] { a, b, c }) { await x.Istemci.Baglanti.Istek(Ileti.Yeni("ara").Ek("q", g)); x.Istemci.Arkadaslar.IstekYolla(g, "deneme1"); await Uyu(120); } Console.WriteLine("hazır " + a.O.Ben + " " + b.O.Ben + " " + c.O.Ben);
        await Bekle(() => a.Istemci.Arkadaslar.Arkadas(g), 40000); await a.Istemci.Sohbet.GenelYaz("Selam, takım arıyorum"); await Uyu(300); await c.Istemci.Sohbet.GenelYaz("Çanakkale dörtlü, bir kişi eksik. Hazır olan yazsın, hemen giriyoruz."); await Bekle(() => a.Istemci.Arkadaslar.Arkadas(g), 40000); await a.Istemci.Sohbet.OzelYaz(g, "Maça giriyoruz"); await Uyu(300); await a.Istemci.Sohbet.OzelYaz(g, "Hazırım 👍 sen de gel"); Console.WriteLine("yazıldı"); var kl = await a.Istemci.Klan.Ara("Deneme Birligi"); if (kl.Length > 0) { await a.Istemci.Klan.Katil(kl[0].Id); await a.Istemci.Klan.Yaz("Akşam dokuzda toplanıyoruz"); await b.Istemci.Klan.Katil(kl[0].Id); Console.WriteLine("klana girildi"); } await Uyu(sn * 1000);
    }
}
