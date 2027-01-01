// Rütbe, sıralama, çerçeve, geçmiş sezon, oyuncu kartı ve yükselme sahnesi (gerçek sunucu).
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

static partial class ArayuzTesti
{
    static string RutbeAlan(int kp, int mac, int win) => $"\"rank.m.manga.kp\":{kp},\"rank.m.manga.mac\":{mac},\"rank.m.manga.win\":{win},\"rank.m.manga.kill\":{mac * 2},\"rank.m.manga.olum\":{mac - win},\"rank.en\":27,\"rank.sen\":27";
    static async Task Bolum_rutbe()
    {
        var a = await Oyuncu("rka"); var b = await Oyuncu("rkb"); await Ver(a.O.Ben, RutbeAlan(3570, 21, 8)); await Ver(b.O.Ben, RutbeAlan(3900 + (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 60 % 90), 25, 9)); await Ver(a.O.Ben, "\"rank.gs\":[{\"no\":1,\"en\":31,\"kn\":28,\"bas\":1780000000000,\"bit\":1785000000000,\"m\":{\"manga\":{\"kp\":3300,\"kn\":28,\"en\":3500,\"mac\":44,\"win\":7,\"kill\":90,\"olum\":37,\"sira\":12},\"tekli\":{\"kp\":900,\"kn\":10,\"en\":900,\"mac\":4,\"win\":1,\"kill\":9,\"olum\":3}}}],\"rank.cv\":[\"tac.1\"]");
        a.O.Sayfa("rutbe"); D("sezon", await Bekle(() => Metin(a).Contains("Gece Avcısı III"))); await Cek(a, "rk_sezon", 200); D("kalan puan", Metin(a).Contains("Gece Avcısı IV için 180 puan") && Metin(a).Contains("Gece Avcısı · 1. Sezon çerçevesi")); await Bas(a, "bak1"); D("1. şahıs ayrı", Metin(a).Contains("Tunç Çapa I")); await Bas(a, "bak0");
        await Bas(a, "t:sira"); D("sıralama", await Bekle(() => Metin(a).Contains("güncellendi"))); await Cek(a, "rk_sira", 200); await Bas(a, "s:" + b.O.Ben); D("basınca oyuncunun profili", await Bekle(() => Metin(a).Contains("ID " + b.O.Ben))); await Cek(a, "rk_kart", 200); await Bas(a, "geri");
        await Bas(a, "t:rutbe"); await Cek(a, "rk_rutbe"); D("on rütbe ve puanı", Metin(a).Contains("Boğazın Hâkimi") && Metin(a).Contains("5.450 puan") && Metin(a).Contains("Geçilmez") && Metin(a).Contains("İlk 100") && Enumerable.Range(0, 10).All(g => Metin(a).Contains(Kademe.GrupAdi[g]))); await Bas(a, "geri"); D("geri sekmeye döner", a.Ust is RutbeEkrani && Metin(a).Contains("güncellendi"));
        await Bas(a, "t:cer"); await Cek(a, "rk_cer"); D("on rütbe çerçevesi, çerçevesiz seçeneği yok", Kademe.GrupKodu.All(c => Dokun.Bul(a.Y, "c:" + c) != null) && !Metin(a).Contains("Çerçevesiz")); await Bas(a, "c:bronz"); await Bas(a, "cerTak"); D("Tunç Çapa takıldı", await Bekle(() => a.Istemci.Profil.Cerceve == "bronz")); await Bas(a, "c:elmas"); await Bas(a, "cerTak"); D("çerçeve sunucuda takıldı", await Bekle(() => a.Istemci.Profil.Cerceve == "elmas")); D("TAKILI", await Bekle(() => Metin(a).Contains("TAKILI"))); await Bas(a, "c:fatih"); D("kilitli takılmaz", !Dokun.Bul(a.Y, "cerTak").etkin && Metin(a).Contains("Kilitli · sezon sıralamasında ilk")); await Cek(a, "rk_cer2"); await Bas(a, "f:sezon"); D("damgalı", Metin(a).Contains("Gece Avcısı · 1. Sezon"));
        await Bas(a, "t:gec"); await Cek(a, "rk_gec"); D("geçmiş", Metin(a).Contains("En yüksek Kızıl Anka ★2") && Metin(a).Contains("#12")); await Bas(a, "geri");
        // sıralamadan gelen Fatih: bildirim ve yükselme sahnesi
        await Ver(a.O.Ben, "\"rank.m.manga.kp\":6200"); D("Fatih haberi", await Bekle(() => a.Y.Bul<YukselmeEkrani>() != null)); await Cek(a, "ru1", 300); await Cek(a, "ru2", 900); await Cek(a, "ru3", 900); await Uyu(2300); await Cek(a, "ru4"); D("ZİRVEDESİN", Metin(a).Contains("ZİRVEDESİN") && Metin(a).Contains("Geçilmez çerçevesi") && Metin(a).Contains("6.200")); await Bas(a, "yukselme"); await Uyu(500); D("kapandı", a.Y.Bul<YukselmeEkrani>() == null);
        var s = RutbeSesi.Uret(9, true); float en = s.Max(x => Math.Abs(x)); D("ses üretildi", en > .1f && en <= 1 && !s.Any(float.IsNaN), en);
    }
}
