using System.Collections.Generic;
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
        /// <summary>Sunucusuz, tek kişilik eğitim alanı.</summary>
        /// <summary>Sonradan inen içerik (büyük haritalar, araçlar).</summary>
        IPaketler Paketler { get; }
        /// <summary>Lobinin 3B sahnesi; null: yalnız arka plan resmi gösterilir.</summary>
        ILobiSahne Sahne { get; }
        /// <summary>Sayfalardaki 3B önizleme; null: yerine küçük resim gösterilir.</summary>
        IOnizleme Onizleme { get; }
        /// <summary>Envanter, karakter ve profil sayfalarında arkada duran 3B sahne; null: sayfa düz zeminle açılır.</summary>
        IVitrinSahne Vitrin { get; }
        /// <summary>Profil garajının 3B sahnesi; null: çizilmiş arka plan ve küçük resimler gösterilir.</summary>
        IGarajSahne Garaj { get; }
        /// <summary>Pil doluluğu 0-1; bilinmiyorsa -1.</summary>
        float Pil { get; }
        void OyundanCik();
        /// <summary>Klavye ve fareyle oynanıyor.</summary>
        bool Bilgisayar { get; }
        /// <summary>Ekranın gösterebildiği en yüksek kare hızı seçeneği (30, 45, 60, 90, 120).</summary>
        int EnFps { get; }
        /// <summary>Cihaza uygun grafik düzeyi 0-5 (web/duzey.js cihazDuzey).</summary>
        int UygunDuzey { get; }
        /// <summary>Jiroskop: 0 cihazda yok, 1 var, 2 şu an veri geliyor.</summary>
        int Jiroskop { get; }
        /// <summary>Maçtaki düğme düzenleyicisini açar; null: bu yapıda yok.</summary>
        Action DugmeDuzenle { get; }
    }

    /// <summary>Sonradan inen içerik birimleri; Unity'de IcerikGuncelleyici.</summary>
    public interface IPaketler
    {
        /// <summary>İnmesi gereken bayt; hazırsa 0.</summary>
        long Eksik(string birim);
        bool Iniyor { get; }
        /// <summary>Süren indirmenin birimi ve ilerlemesi.</summary>
        string InenBirim { get; }
        long Inen { get; } long Toplam { get; }
        string Hata { get; }
        Task<bool> Indir(params string[] birimler);
        void Dur();
    }

    /// <summary>
    /// Sayfalardaki 3B önizleme. Kimlik Dugum.Sahne(kimlik) ile verilir: "karakter", "odul:hak", "silah:ad:desen", "bicak:tür:desen", "bomba:Bomba:desen", "sandik:desen", "eldiven:id", "parasut:id", "arac:ad", "rutbe:kademe".
    /// </summary>
    public interface IOnizleme
    {
        bool Var(string kimlik);
        void Dondur(string kimlik, float dx, float dy);
        void Yakin(string kimlik, float kat);
    }

    /// <summary>Lobi sahnesinin sayfa görünümü (web/sayfalar.js C.gorunum, giy, desenGoster, aracGoster, kutuGoster): kamera yaklaşır, seçilen eşya kuşanmadan karakterin üstünde görünür.</summary>
    public interface IVitrinSahne
    {
        /// <summary>"inv:kat", "char" ya da "prof"; null: lobi görünümüne döner ve bütün denemeleri bırakır.</summary>
        void Bakis(string bolum, bool sirt);
        void Cevir(float dx);
        /// <summary>0: sıfırla; 1'den büyük yakınlaştırır.</summary>
        void Yakin(float kat);
        /// <summary>Denenen kuşam; null: kuşanılan.</summary>
        void Giy(Dictionary<string, object> eq);
        /// <summary>Elde gösterilen silah; null: birinci silah.</summary>
        void Silah(string ad);
        /// <summary>Denenen desen: ad silah, "Bicak", "eldiven", "Bomba" ya da "Sis"; ad null: kuşanılan.</summary>
        void Desen(string ad, string id);
        /// <summary>Karakterin yanında büyük bıçak modeli; null: gizli.</summary>
        void Bicak(string tur);
        void Arac(string ad);
        /// <summary>Öldürme efekti ve ölüm kutusu: desen kimliği ya da "a.Araç"; boş: gizli.</summary>
        void Kutu(string id, bool yalnizKutu);
        /// <summary>Başka oyuncunun profili; null: kendim.</summary>
        void Oyuncu(OyuncuProfili p);
    }

    /// <summary>Lobideki araç 3B olarak duruyor mu; değilse ekran küçük resmini gösterir (araç paketi inmemişse).</summary>
    public interface ILobiArac { bool AracHazir { get; } }
    /// <summary>Lobideki 3B sahne: karakterler, köpek, araç. Ekran yalnız kimin nerede durduğunu sorar.</summary>
    public interface ILobiSahne
    {
        /// <summary>Kişinin ekrandaki yeri (web pikseli): bas true ise başının üstü, değilse isim kutusunun yeri. Sahnede değilse false.</summary>
        bool Yer(string gid, bool bas, out float x, out float y);
        /// <summary>Yerler değişti (kişi geldi, gitti, ekran döndü).</summary>
        event Action Degisti;
        /// <summary>Seçim değişti: kendi karakteri yeniden kurulur.</summary>
        void Tazele();
        /// <summary>Karakteri parmakla çevirme (piksel).</summary>
        void Dondur(float dx);
        /// <summary>Kişi bir hareket yapar (web/jest.js sırası).</summary>
        void Jest(string gid, int hareket);
        /// <summary>Lobi görünür mü (tam ekran sayfa açıkken sahne durur).</summary>
        void Goster(bool gorunur);
    }

    /// <summary>Açık oturum: istemci olaylarını ilgilenen ekranlara dağıtır, bitince giriş ekranına döner.</summary>
    public sealed partial class Oturum
    {
        public readonly IUygulama Uygulama; public readonly ArayuzYonetici Y;
        public AgIstemci Istemci { get; private set; }
        /// <summary>Oturum açılınca gösterilecek ilk ekranı kurar (lobi).</summary>
        public Func<Ekran> Anasayfa = () => null;

        /// <summary>Oturum kuruldu (true) ya da bırakıldı (false): motor tarafı ayarları buradan bağlar.</summary>
        public static event Action<Oturum, bool> Kuruldu;
        public Oturum(IUygulama u, ArayuzYonetici y) { Uygulama = u; Y = y; y.Baglam = this; u.IstemciDegisti += Kur; Kur(); Kuruldu?.Invoke(this, true); }
        public void Birak() { Uygulama.IstemciDegisti -= Kur; Kuruldu?.Invoke(this, false); }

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
