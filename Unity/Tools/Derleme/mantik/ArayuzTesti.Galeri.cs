// Kullanıcıya gösterilen ekran resimleri: bütün yeni tasarımlar gerçek adlarla (gerçek geliştirme sunucusu, altı oyuncu). Sınama değil; "galeri" bölümü adıyla çalışır.
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;
static partial class ArayuzTesti
{
    static async Task<SinamaUygulamasi> Adli(string ad) { var u = Yeni(844, 390); await u.Istemci.Kayit(ad, "sifre123", "sifre123", true); u.O.Anasayfa = () => new LobiEkrani(); u.O.Girildi(); await Uyu(250); return u; }
    static async Task Bolum_galeri()
    {
        var g = Yeni(844, 390); g.Y.Ac(new AcilisEkrani()); await Uyu(300); await Cek(g, "01_giris", 200); await Bas(g, "Kayıt Ol"); await Cek(g, "01b_kayit", 200);
        var a = await Adli("Ali"); string[] ad = { "heli", "tvertugrul", "Esma", "deniz", "Poyraz" }; var L = new SinamaUygulamasi[5]; for (int i = 0; i < 5; i++) L[i] = await Adli(ad[i]);
        await Ver(a.O.Ben, "\"name\":\"Ali\",\"uk\":\"tr\"," + RutbeAlan(5200, 295, 135)); int[] rp = { 4300, 3950, 5600, 2400, 1700 }; for (int i = 0; i < 5; i++) await Ver(L[i].O.Ben, "\"name\":\"" + ad[i] + "\",\"uk\":\"tr\"," + RutbeAlan(rp[i], 40 + i * 9, 9 + i));
        await Uyu(900); await a.Istemci.Istatistik.BayrakSec("tr"); foreach (var x in L) await x.Istemci.Istatistik.BayrakSec("tr"); var p = a.Istemci.Profil; a.Istemci.Hesap.Bilgi.OzelKarakter = "Ali"; a.O.LobiAracSec("SporAraba"); a.O.Dolap.KarakterSec("Ali"); await Uyu(300);
        await Cek(a, "02_lobi", 500); await Bas(a, "harita"); await Cek(a, "03_harita", 300); await Bas(a, "TAMAM");
        a.O.Sayfa("klan"); await Uyu(100); await Bas(a, "t:kur"); await Yaz(a, "ad", "Son Cephe"); await Yaz(a, "et", "74"); await Bas(a, "lg:0:1"); await Bas(a, "lg:1:3"); await Bas(a, "lg:2:11"); await Bas(a, "kaydet"); await Bekle(() => a.Istemci.Klan.Benim != null);
        for (int i = 0; i < 3; i++) { await a.Istemci.Klan.DavetEtAra(L[i].O.Ben); int n = i; await Bekle(() => L[n].Istemci.Klan.GelenDavetler.Length == 1); await L[i].Istemci.Klan.Katil(a.Istemci.Klan.Benim.Id); } await Bekle(() => a.Istemci.Klan.Benim.Uyeler.Length == 4); await a.Istemci.Klan.RolVer(L[1].O.Ben, 1); await Bas(a, "t:uye"); await Uyu(5200); await Cek(a, "04_klan", 200); a.Y.Ust.Geri();
        a.O.Sayfa("karakter"); await Cek(a, "05_karakter", 300); a.Y.Ust.Geri(); a.O.Sayfa("rutbe"); await Uyu(200); await Bas(a, "t:sira"); await Uyu(900); await Cek(a, "06_siralama", 300); a.Y.Ust.Geri(); a.O.Sayfa("envanter"); await Cek(a, "07_envanter", 300); a.Y.Ust.Geri(); a.O.Sayfa("ayarlar"); await Cek(a, "08_ayarlar", 300); a.Y.Ust.Geri();
        a.O.Sayfa("profil"); await Uyu(400); await Cek(a, "09_profilim", 300); a.Y.Ust.Geri(); a.O.ProfilAc(L[2].O.Ben); await Uyu(600); await Cek(a, "10_baska", 300);
    }
}
