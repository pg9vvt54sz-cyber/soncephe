// Kullanıcıya gösterilen ekran resimleri: bütün yeni tasarımlar gerçek adlarla (gerçek geliştirme sunucusu, altı oyuncu). Sınama değil; "galeri" bölümü adıyla çalışır.
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;
static partial class ArayuzTesti
{
    static async Task<SinamaUygulamasi> Adli(string ad) { var u = Yeni(844, 390); await u.Istemci.Kayit(ad, "sifre123", "sifre123", true); u.O.Anasayfa = () => new LobiEkrani(); u.O.Girildi(); await Uyu(250); return u; }
    static async Task Bolum_galeri()
    {
        var z = Yeni(844, 390); var yk = new YuklemeEkrani(); z.Y.Ac(yk); yk.Ilerle("", .62f); await Cek(z, "00_acilis", 300);
        var g = Yeni(844, 390); g.Y.Ac(new AcilisEkrani()); await Uyu(300); await Cek(g, "01_giris", 200); await Bas(g, "Kayıt Ol"); await Cek(g, "01b_kayit", 200);
        var a = await Adli("Ali"); string[] ad = { "heli", "tvertugrul", "Esma", "deniz", "Poyraz" }; var L = new SinamaUygulamasi[5]; for (int i = 0; i < 5; i++) L[i] = await Adli(ad[i]);
        await Ver(a.O.Ben, "\"name\":\"Ali\",\"uk\":\"tr\"," + RutbeAlan(5200, 295, 135)); int[] rp = { 4300, 3950, 5600, 2400, 1700 }; for (int i = 0; i < 5; i++) await Ver(L[i].O.Ben, "\"name\":\"" + ad[i] + "\",\"uk\":\"tr\"," + RutbeAlan(rp[i], 40 + i * 9, 9 + i));
        await Uyu(900); await a.Istemci.Istatistik.BayrakSec("tr"); foreach (var x in L) await x.Istemci.Istatistik.BayrakSec("tr"); var p = a.Istemci.Profil; a.Istemci.Hesap.Bilgi.OzelKarakter = "Ali"; a.O.LobiAracSec("SporAraba"); a.O.Dolap.KarakterSec("Ali"); await Uyu(300);
        await Cek(a, "02_lobi", 500); await Bas(a, "harita"); await Cek(a, "03_harita", 300); await Bas(a, "TAMAM");
        a.O.Sayfa("klan"); await Uyu(100); await Bas(a, "t:kur"); await Yaz(a, "ad", "Son Cephe"); await Yaz(a, "et", "74"); await Bas(a, "lg:0:1"); await Bas(a, "lg:1:3"); await Bas(a, "lg:2:11"); await Bas(a, "kaydet"); await Bekle(() => a.Istemci.Klan.Benim != null);
        for (int i = 0; i < 3; i++) { await a.Istemci.Klan.DavetEtAra(L[i].O.Ben); int n = i; await Bekle(() => L[n].Istemci.Klan.GelenDavetler.Length == 1); await L[i].Istemci.Klan.Katil(a.Istemci.Klan.Benim.Id); } await Bekle(() => a.Istemci.Klan.Benim.Uyeler.Length == 4); await a.Istemci.Klan.RolVer(L[1].O.Ben, 1); await Bas(a, "t:uye"); await Uyu(5200); await Cek(a, "04_klan", 200); a.Y.Ust.Geri();
        await Uyu(300); await Cek(a, "02_lobi", 500); a.O.Sayfa("rutbe"); await Uyu(200); await Bas(a, "t:rutbe"); await Cek(a, "17_rutbeler", 300); a.Y.Ust.Geri(); a.Y.Ust.Geri();
        a.O.Sayfa("karakter"); await Cek(a, "05_karakter", 300); a.Y.Ust.Geri(); a.O.Sayfa("rutbe"); await Uyu(200); await Bas(a, "t:sira"); await Uyu(900); await Cek(a, "06_siralama", 300); a.Y.Ust.Geri(); a.O.Sayfa("envanter"); await Cek(a, "07_envanter", 300); a.Y.Ust.Geri(); a.O.Sayfa("ayarlar"); await Cek(a, "08_ayarlar", 300); a.Y.Ust.Geri();
        a.O.Sayfa("profil"); await Uyu(400); await Cek(a, "09_profilim", 300); a.Y.Ust.Geri(); a.O.ProfilAc(L[2].O.Ben); await Uyu(600); await Cek(a, "10_baska", 300); a.Y.Ust.Geri();
        string mac(string d, int boy, int yer, int kisi, int k, int kp, int kn, int kpd, int kal) => $"{{\"d\":\"{d}\",\"hr\":\"canakkale\",\"rm\":\"m\",\"boy\":{boy},\"won\":{(yer == 1 ? "true" : "false")},\"place\":{yer},\"kills\":{k},\"dmg\":{k * 120},\"surv\":1260,\"takim\":25,\"kisi\":{kisi},\"g\":14,\"b\":86,\"kal\":{kal},\"uc\":{k},\"kp\":{kp},\"kn\":{kn},\"kpd\":{kpd}}}";
        await Ver(a.O.Ben, "\"prof.history\":[" + string.Join(",", mac("01.01.2027 21:03", 2, 9, 17, 8, 5174, Kademe.No(5174), -23, 0), mac("01.01.2027 21:06", 2, 21, 41, 1, 5166, Kademe.No(5166), -8, 0), mac("01.01.2027 21:42", 4, 10, 37, 7, 5154, Kademe.No(5154), -12, 1), mac("01.01.2027 21:59", 2, 1, 1, 10, 5157, Kademe.No(5157), 3, 0), mac("01.01.2027 22:17", 2, 17, 33, 3, 5134, Kademe.No(5134), -23, 0), mac("01.01.2027 22:28", 2, 6, 12, 4, 5123, Kademe.No(5123), -11, 1)) + "]"); await Uyu(900);
        var w = L[2]; w.O.ProfilAc(a.O.Ben); await Bekle(() => w.Y.Bul<ProfilEkrani>()?.baska?.Gid == a.O.Ben); await Uyu(250); await Bas(w, "gec"); await Cek(w, "11_gecmis", 400);
        foreach (var x in L) await Arkadas(a, x); await L[3].Istemci.Cikis(); await L[4].Istemci.Cikis(); await Uyu(5200); await Bas(a, "arkadas"); await Cek(a, "12_arkadas", 400); await Bas(a, "kapa");
        foreach (var (n, m) in new[] { (1, "Selam millet 👋"), (0, "İkili için bir kişi arıyorum"), (2, "Ben gelirim, davet at"), (1, "İyi oyunlar herkese") }) { await L[n].Istemci.Sohbet.GenelYaz(m); await Uyu(150); }
        await Bas(a, "sohbet"); await Bas(a, "t:glb"); await Cek(a, "13_mesaj", 500); await Bas(a, "kapa");
        a.O.Sayfa("envanter"); await Bas(a, "a:muhimmat"); await Bas(a, "w:M416"); await Cek(a, "14_silah_m416", 300); await Bas(a, "w:AKM"); await Cek(a, "15_silah_akm", 300); await Bas(a, "a:arac"); await Bas(a, "v:sedan"); await Cek(a, "16_arac", 300);
    }
}
