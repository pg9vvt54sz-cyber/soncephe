using System;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Ekranın izlediği veriler: değişince ekran yeniden kurulur.</summary>
    [Flags]
    public enum Konu
    {
        Yok = 0, Hesap = 1, Cuzdan = 2, Arkadas = 4, Lobi = 8, Oda = 16, Sohbet = 32, Klan = 64, Rp = 128, Uc = 256, Sans = 512, Rutbe = 1024, Eslesme = 2048, Mac = 4096, Baglanti = 8192, Ses = 16384
    }

    /// <summary>Ekranların uygulamadan istedikleri. Unity'de LobiUygulamasi, sınamada düz bir sınıf yerine getirir.</summary>
    public interface IUygulama
    {
        /// <summary>null: geçerli sunucu adresi yok (<see cref="Neden"/>).</summary>
        AgIstemci Istemci { get; }
        string Neden { get; }
        string Adres { get; }
        /// <summary>Geliştirme yapısı: sunucu adresi ekrandan girilebilir.</summary>
        bool Gelistirme { get; }
        void AdresYaz(string adres);
        event Action IstemciDegisti;
        string Surum { get; }
        /// <summary>Uygulamayı baştan açar (yeni içerik, yeni sürüm).</summary>
        void YenidenAc();
        /// <summary>Maç sahnesine geçer.</summary>
        void MacaGir(MacBaslangic b);
    }

    /// <summary>Açık oturum: istemci olaylarını ilgilenen ekranlara dağıtır, bitince giriş ekranına döner.</summary>
    public sealed partial class Oturum
    {
        public readonly IUygulama Uygulama; public readonly ArayuzYonetici Y;
        public AgIstemci Istemci { get; private set; }
        /// <summary>Oturum açılınca gösterilecek ilk ekranı kurar (lobi).</summary>
        public Func<Ekran> Anasayfa = () => null;

        public Oturum(IUygulama u, ArayuzYonetici y) { Uygulama = u; Y = y; y.Baglam = this; u.IstemciDegisti += Kur; Kur(); }
        public void Birak() { Uygulama.IstemciDegisti -= Kur; }

        /// <summary>Verilen konulardan birini izleyen açık ekranları yeniler.</summary>
        public void Duyur(Konu k) { var L = Y.Yigin; for (int i = 0; i < L.Count; i++) if (L[i] is OyunEkrani e && (e.Konular & k) != 0) e.Yenile(); }

        void Kur()
        {
            var a = Uygulama.Istemci; if (a == Istemci) return; Istemci = a; if (a == null) return;
            a.Hesap.Degisti += () => Duyur(Konu.Hesap); a.Profil.Yazildi += () => Duyur(Konu.Hesap); a.Cuzdan.Degisti += () => Duyur(Konu.Cuzdan); a.Arkadaslar.Degisti += () => Duyur(Konu.Arkadas);
            a.Lobi.Degisti += () => Duyur(Konu.Lobi); a.OzelOda.Degisti += () => Duyur(Konu.Oda); a.Sohbet.Degisti += () => Duyur(Konu.Sohbet); a.Klan.Degisti += () => Duyur(Konu.Klan); a.Rp.Degisti += () => Duyur(Konu.Rp);
            a.Uc.Degisti += () => Duyur(Konu.Uc); a.Sans.Degisti += () => Duyur(Konu.Sans); a.Rutbe.Degisti += () => Duyur(Konu.Rutbe); a.Eslesme.Degisti += () => Duyur(Konu.Eslesme);
            a.Baglanti.BaglantiDegisti += _ => Duyur(Konu.Baglanti); a.Arkadaslar.Bildirim += Uyari; a.Lobi.Bildirim += Uyari; a.Klan.Bildirim += Uyari;
            a.OturumBitti += (n, yazi) => { if (a == Istemci) Bitti(n, yazi); }; a.Hesap.CikisYapildi += () => { if (a == Istemci) GiriseDon(null); };
            a.Mac.Basladi += b => { if (a == Istemci) MacBasladi(b); };
            Baglan(a);
        }
        partial void Baglan(AgIstemci a);
        void Uyari(string s) => Y.Uyari(s);
        void MacBasladi(MacBaslangic b) { Duyur(Konu.Mac | Konu.Lobi); Uygulama.MacaGir(b); }

        void Bitti(BaglantiSonu n, string yazi)
        {
            if (n == BaglantiSonu.Oturum) GiriseDon(string.IsNullOrEmpty(yazi) ? "Oturumun sona erdi. Yeniden giriş yap." : yazi);
            else if (n == BaglantiSonu.BaskaCihaz) Kapi().Hata("Hesabın başka bir cihazda açıldı. Aynı anda tek cihazda oynanabilir.", "Burada Devam Et", null);
            else Kapi().Hata("Oyunun yeni sürümü çıktı.", "Güncelle", Uygulama.YenidenAc);
        }
        /// <summary>Giriş ekranı dışındakileri kapatıp onu öne alır.</summary>
        AcilisEkrani Kapi() { Y.HepsiniKapat(e => !(e is AcilisEkrani) && e.Kat < 200); return Y.Bul<AcilisEkrani>() ?? Y.Ac(new AcilisEkrani { bekle = true }); }
        void GiriseDon(string yazi) { Kapi().Form(KapiFormu.Giris, yazi); }

        /// <summary>Oturum açıldı: giriş ekranı kapanır, ana sayfa gelir.</summary>
        public void Girildi() { var g = Y.Bul<AcilisEkrani>(); var e = Anasayfa(); if (e != null) Y.Ac(e); if (g != null) Y.Kapat(g); }

        /// <summary>Kısa kesinti hata sayılmaz: n kez kendiliğinden denenir (web/kapi.js agDene).</summary>
        public async Task Dene(Func<Task> f, int n = 4)
        {
            for (int i = 1; ; i++)
            {
                try { await f(); return; } catch (AgHata h) when (h.Belirsiz && i < n && Y.Cihaz.InternetVar) { }
                await Istemci.Baglanti.Bekle(1000 * i);
            }
        }
    }

    /// <summary>Oturuma bağlı ekranların tabanı.</summary>
    public abstract class OyunEkrani : Ekran
    {
        protected Oturum O => (Oturum)Y.Baglam;
        protected AgIstemci A => O.Istemci;
        public virtual Konu Konular => Konu.Yok;
    }
}
