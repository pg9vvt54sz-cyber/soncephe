using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Oyun sunucusu istemcisinin tamamı. Motor bağımsızdır; Unity'de <see cref="AgSurucu"/> kurar ve her kare <see cref="Guncelle"/> çağırır.
    /// Bütün olaylar ve Task devamları Guncelle'nin çağrıldığı iş parçacığında çalışır.
    /// </summary>
    public sealed class AgIstemci : IDisposable
    {
        const double KayitGecikmesi = 1500; // web/game.js: profil değişince 1,5 sn sonra kaydedilir

        readonly AgAdres adres;
        double kayitMs;
        bool kayitYolda;

        public AgBaglanti Baglanti { get; } = new AgBaglanti();
        public AgHttp Http { get; }
        public Hesap Hesap { get; }
        public Profil Profil => Hesap.Profil;
        public Cuzdan Cuzdan { get; }
        public Arkadaslar Arkadaslar { get; }
        public Lobi Lobi { get; }
        public OzelOda OzelOda { get; }
        public Sohbet Sohbet { get; }
        public Klan Klan { get; }
        public Rp Rp { get; }
        public UcMagaza Uc { get; }
        public Sans Sans { get; }
        public Etkinlik Etkinlik { get; }
        public Rutbe Rutbe { get; }
        public Istatistik Istatistik { get; }
        public Bildirme Bildirme { get; }
        public Mac Mac { get; }
        public Eslesme Eslesme { get; }
        public Izleme Izleme { get; }
        public SesKonusma Ses { get; }

        /// <summary>Oturum bitti (süresi doldu, başka cihazda açıldı ya da sürüm eski); neden ve oyuncuya gösterilecek yazı.</summary>
        public event Action<BaglantiSonu, string> OturumBitti;

        /// <param name="kasa">Oturum anahtarının güvenli deposu (Unity'de <see cref="CihazKasasi"/>).</param>
        /// <param name="yerel">Gizli olmayan küçük kayıtlar.</param>
        public AgIstemci(AgAdres adres, IDepo kasa, IDepo yerel, Action<string> gunluk = null)
        {
            this.adres = adres;
            var ag = Baglanti;
            ag.Gunluk = gunluk;
            Http = new AgHttp(ag.AnadaYap) { Kok = adres.Api };
            Hesap = new Hesap(Http, kasa, yerel);
            Cuzdan = new Cuzdan(Hesap.Profil);
            Arkadaslar = new Arkadaslar(ag, Hesap, yerel);
            Lobi = new Lobi(ag, Hesap, Arkadaslar, yerel);
            OzelOda = new OzelOda(ag);
            Sohbet = new Sohbet(ag, Arkadaslar) { TakimIletisi = Lobi.Yz };
            Klan = new Klan(ag);
            Rp = new Rp(ag, Cuzdan);
            Uc = new UcMagaza(ag, Cuzdan);
            Sans = new Sans(ag, Cuzdan);
            Etkinlik = new Etkinlik(ag, Cuzdan);
            Rutbe = new Rutbe(ag, Hesap);
            Istatistik = new Istatistik(ag, Hesap);
            Bildirme = new Bildirme(ag, Hesap, Cuzdan);
            Mac = new Mac(ag, Hesap.Profil);
            Eslesme = new Eslesme(ag, Mac, Lobi);
            Izleme = new Izleme(Mac, Eslesme);
            Ses = new SesKonusma(ag, Mac, Lobi) { Kulak = () => { var k = Mac.AnlikKisi(Izleme.Kisi); return k != null ? k.Konum : Mac.SonYerim; } };
            Mac.Basladi += b => Lobi.Macta = true;

            ag.ErisimAnahtari = Hesap.Erisim;
            ag.AnahtarGecersiz = Hesap.ErisimGecersiz;
            ag.Hosgeldin += Hosgeldin;
            ag.BaglantiDegisti += b => { if (!b) Koptu(); };
            ag.Bitti += (s, m) =>
            {
                Birak();
                OturumBitti?.Invoke(s, m);
            };
            Hesap.CikisYapildi += Birak;
        }

        // ---------------------------------------------------------------- oturum
        /// <summary>Kasadaki anahtarla girer ve bağlanır. 401 hatası: giriş ekranı açılmalı.</summary>
        public async Task Surdur() { await Hesap.Yenile(); await Baglan(); }
        public async Task Giris(string ad, string sifre) { await Hesap.Giris(ad, sifre); await Baglan(); }
        public async Task Kayit(string ad, string sifre, string sifre2, bool kosul) { await Hesap.Kayit(ad, sifre, sifre2, kosul); await Baglan(); }
        public async Task Kurtar(string ad, string kod, string yeniSifre) { await Hesap.Kurtar(ad, kod, yeniSifre); await Baglan(); }
        /// <summary>WebSocket hattını açar; giriş yapılmış olmalıdır.</summary>
        public Task Baglan() => Baglanti.Baglan(adres.Ws);
        /// <summary>Oturumu kapatır; kaydedilmemiş profil önce yollanır.</summary>
        public async Task Cikis()
        {
            await ProfilKaydet();
            await Hesap.Cikis();
        }

        void Hosgeldin(JsonDeger m)
        {
            var a = m["acct"];
            Hesap.Hosgeldin(m);
            if (Profil.Metin("name").Length == 0) Profil.Ad = Hesap.Bilgi.Ad; // yeni hesap: oyundaki ad hesap adıyla başlar
            string gid = Hesap.Bilgi.Gid, uid = Hesap.Bilgi.OyuncuId;
            Ses.benGid = gid;
            if (a["sans"].Var) Sans.Giris(a["sans"]);
            if (a["rp"].Var) Rp.Kisa(a["rp"]);
            Arkadaslar.Hosgeldin(gid);
            Lobi.Hosgeldin(uid, gid);
            Sohbet.Hosgeldin(gid);
            Klan.Hosgeldin(gid);
            OzelOda.Hosgeldin();
            Mac.Hosgeldin(m["mac"]);
            Ses.Baglandi();
        }

        void Koptu()
        {
            Eslesme.Koptu();
            Arkadaslar.Koptu();
            Lobi.Koptu();
            Ses.Koptu();
        }

        void Birak()
        {
            Baglanti.Kapat();
            Mac.Cikis(); Eslesme.Koptu(); Ses.Cikis(); Lobi.Cikis(); Arkadaslar.Cikis(); OzelOda.Cikis(); Sohbet.Cikis(); Klan.Cikis(); Rp.Cikis(); Sans.Cikis(); Etkinlik.Cikis(); Cuzdan.Cikis();
        }

        // ---------------------------------------------------------------- her kare
        public void Guncelle()
        {
            Baglanti.Guncelle();
            Lobi.Guncelle();
            Sohbet.Guncelle();
            Eslesme.Guncelle();
            Mac.Guncelle();
            Ses.Guncelle();
            if (Lobi.Macta && Mac.Durum == MacDurumu.Yok) Lobi.Macta = false;
            if (Profil.Kirli && !kayitYolda && Baglanti.Bagli && AgSaat.Ms - Profil.KirliMs >= KayitGecikmesi && AgSaat.Ms >= kayitMs) ProfilKaydet().Unut(Baglanti.Gunluk);
        }

        /// <summary>Bekleyen profil değişikliğini hemen kaydeder (uygulama arkaya giderken, çıkarken).</summary>
        public async Task ProfilKaydet()
        {
            if (!Profil.Kirli || kayitYolda || !Baglanti.Bagli) return;
            kayitYolda = true;
            try { await Baglanti.Istek(Ileti.Yeni("psave").Nesne("prof", Profil.Kayit(Arkadaslar.Yedek()))); }
            catch (AgHata h)
            {
                if (h.Belirsiz) { Profil.KayitOlmadi(); kayitMs = AgSaat.Ms + 3000; }
                else Baglanti.Gunluk?.Invoke("profil: " + h.Message);
            }
            finally { kayitYolda = false; }
        }

        /// <summary>Akıcılık ölçümünü yollar ('olc', yanıtsız); bağlı değilken ölçüm atılır.</summary>
        public bool OlcumYolla(Dictionary<string, object> alanlar)
        {
            if (!Baglanti.Bagli) return false;
            var i = Ileti.Yeni("olc");
            foreach (var a in alanlar) if (a.Value != null) i.Nesne(a.Key, a.Value);
            return Baglanti.Gonder(i);
        }

        /// <summary>Uygulama öne geldi / arkaya gitti.</summary>
        public void Odak(bool onde)
        {
            Ses.Arka(!onde);
            if (onde) Baglanti.OneGeldi(); else ProfilKaydet().Unut(Baglanti.Gunluk);
        }

        public void Dispose() { Ses.Cikis(); Baglanti.Dispose(); }
    }
}
