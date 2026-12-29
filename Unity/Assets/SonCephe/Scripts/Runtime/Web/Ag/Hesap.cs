using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>Küçük anahtar-değer deposu. Oturum anahtarı için güvenli kasa (iOS Keychain, Android Keystore), kalanlar için yerel kayıt kullanılır.</summary>
    public interface IDepo
    {
        string Oku(string ad);
        /// <returns>false: yazılamadı.</returns>
        bool Yaz(string ad, string deger);
        void Sil(string ad);
    }

    /// <summary>Yalnız bellekte duran depo (sınama ve kasası olmayan ortam).</summary>
    public sealed class BellekDepo : IDepo
    {
        readonly Dictionary<string, string> d = new Dictionary<string, string>();
        public string Oku(string ad) => d.TryGetValue(ad, out var v) ? v : null;
        public bool Yaz(string ad, string deger) { d[ad] = deger; return true; }
        public void Sil(string ad) => d.Remove(ad);
    }

    /// <summary>Sunucunun bildirdiği hesap bilgisi (giriş yanıtı ve 'welcome'.acct).</summary>
    public sealed class HesapBilgi
    {
        public string Ad = "", Gid = "", OyuncuId = "", Ulke = "";
        /// <summary>Hesaba tanımlı kişisel karakterin kimliği; yoksa boş.</summary>
        public string OzelKarakter = "";
        public bool KurtarmaVar, Ozel, Yonetici, Yetkili, YeniHesap;
        /// <summary>Rütbe sezonu numarası.</summary>
        public int Sezon;
    }

    public sealed class SunucuDurumu
    {
        public int Surum, Cevrimici;
        public double Saat;
        /// <summary>true: LiveKit; false: sunucu aktarması.</summary>
        public bool LiveKit;
    }

    /// <summary>
    /// Hesap: kayıt, giriş, oturumu sürdürme, şifre, kurtarma kodu, çıkış (web/net-vps.js SC_HS, web/giris.js, sunucu/hesap.js).
    /// Şifre hiçbir yerde saklanmaz; kasada yalnız sunucunun verdiği yenileme anahtarı durur ve o da yalnız başarılı çıkışta silinir.
    /// </summary>
    public sealed class Hesap
    {
        const string KasaAdi = "sc_yt", SonAdAdi = "sc_sonAd";
        const double TazeMs = 780000; // net-vps.js taze(): anahtar 15 dk geçerli, 13 dk sonra yenilenir
        static readonly Regex AdKural = new Regex("^(?=.*[A-Za-z])[A-Za-z0-9_]{3,20}$", RegexOptions.CultureInvariant); // sunucu/hesap.js

        readonly AgHttp http;
        readonly IDepo kasa, yerel;
        string et, bellekYt;
        double etMs;
        Task yenileme;

        /// <summary>"iPhone uygulama", "Android uygulama" gibi: oturum listesinde görünür.</summary>
        public string Cihaz = "Unity uygulama";
        public HesapBilgi Bilgi { get; private set; }
        public Profil Profil { get; } = new Profil();
        public bool OturumAcik => et != null;
        public string SonAd => yerel.Oku(SonAdAdi) ?? "";
        /// <summary>Kasada anahtar var: oyun açılırken giriş ekranı göstermeden <see cref="Yenile"/> denenir.</summary>
        public bool AnahtarVar => !string.IsNullOrEmpty(bellekYt ?? kasa.Oku(KasaAdi));
        /// <summary>Hesap ya da profil bilgisi değişti.</summary>
        public event Action Degisti;
        public event Action CikisYapildi;
        /// <summary>Kasa anahtarı saklayamadı: oturum uygulama kapanınca sürmez.</summary>
        public bool KasaHatasi { get; private set; }

        internal Hesap(AgHttp http, IDepo kasa, IDepo yerel) { this.http = http; this.kasa = kasa; this.yerel = yerel; }

        /// <summary>Kayıt alanlarını sunucuyla aynı kurallarla denetler; sorun yoksa null (son karar sunucunundur).</summary>
        public static string KayitDenetle(string ad, string sifre, string sifre2, bool kosul)
        {
            if (!AdKural.IsMatch(ad ?? "")) return "Kullanıcı adı 3-20 karakter olmalı; harf, rakam ve alt çizgi kullanılabilir, en az bir harf gerekir";
            if (sifre == null || sifre.Length < 6 || sifre.Length > 72) return "Şifre 6-72 karakter olmalı";
            if (string.Equals(sifre, ad, StringComparison.OrdinalIgnoreCase)) return "Şifre kullanıcı adıyla aynı olamaz";
            if (sifre != sifre2) return "Şifreler aynı değil";
            return kosul ? null : "Kullanım koşullarını kabul etmelisin";
        }

        public async Task<SunucuDurumu> SunucuDurumu()
        {
            var d = await http.Cagir("durum", null, 9000);
            return new SunucuDurumu { Surum = d["surum"].Tam(), Cevrimici = d["cevrimici"].Tam(), Saat = d["saat"].Sayi(), LiveKit = d["ses"].Esit("livekit") };
        }

        public async Task<HesapBilgi> Kayit(string ad, string sifre, string sifre2, bool kosul)
            => Oturum(await http.Cagir("kayit", Ileti.Bos().Ek("ad", ad).Ek("sifre", sifre).Ek("sifre2", sifre2).Ek("kosul", kosul).Ek("cihaz", Cihaz)));

        /// <param name="ad">Kullanıcı adı ya da 9 haneli oyuncu numarası.</param>
        public async Task<HesapBilgi> Giris(string ad, string sifre)
            => Oturum(await http.Cagir("giris", Ileti.Bos().Ek("ad", ad).Ek("sifre", sifre).Ek("cihaz", Cihaz)));

        /// <summary>Kurtarma koduyla yeni şifre belirler; kod bir kez kullanılır.</summary>
        public async Task<HesapBilgi> Kurtar(string ad, string kod, string yeniSifre)
            => Oturum(await http.Cagir("kurtar", Ileti.Bos().Ek("ad", ad).Ek("kod", kod).Ek("yeni", yeniSifre).Ek("cihaz", Cihaz)));

        /// <summary>Kasadaki anahtarla oturumu sürdürür. 401: giriş ekranı açılmalı. Aynı anda yapılan çağrılar tek isteği paylaşır.</summary>
        public Task Yenile()
        {
            if (yenileme != null) return yenileme;
            var t = YenileYap();
            if (!t.IsCompleted) yenileme = t;
            return t;
        }

        async Task YenileYap()
        {
            try
            {
                string yt = bellekYt ?? kasa.Oku(KasaAdi);
                if (string.IsNullOrEmpty(yt)) throw new AgHata("oturum", "Giriş yapmalısın", 401);
                Oturum(await http.Cagir("yenile", Ileti.Bos().Ek("yt", yt)));
            }
            finally { yenileme = null; }
        }

        /// <summary>Geçerli erişim anahtarı; gerekirse yenilenir.</summary>
        internal async Task<string> Erisim()
        {
            if (et == null || AgSaat.Simdi - etMs >= TazeMs) await Yenile();
            return et;
        }

        internal void ErisimGecersiz() => etMs = 0;

        public async Task SifreDegistir(string eski, string yeni)
            => await http.Cagir("sifre", Ileti.Bos().Ek("et", await Erisim()).Ek("sifre", eski).Ek("yeni", yeni));

        /// <summary>Yeni kurtarma kodu üretir. Kod yalnız bu yanıtta görünür; saklanmaz, oyuncuya gösterilir.</summary>
        public async Task<string> KurtarmaKodu(string sifre)
        {
            var d = await http.Cagir("kod", Ileti.Bos().Ek("et", await Erisim()).Ek("sifre", sifre));
            if (Bilgi != null) { Bilgi.KurtarmaVar = true; Degisti?.Invoke(); }
            return d["kod"].Metin();
        }

        /// <summary>Sunucuda oturumu kapatır ve kasadaki anahtarı siler. Sunucuya ulaşılamazsa anahtar silinmez, hata döner.</summary>
        public async Task Cikis()
        {
            await http.Cagir("cikis", Ileti.Bos().Ek("et", et).Ek("yt", bellekYt ?? kasa.Oku(KasaAdi)), 8000);
            Unut();
            CikisYapildi?.Invoke();
        }

        void Unut()
        {
            et = null;
            etMs = 0;
            bellekYt = null;
            Bilgi = null;
            Profil.Sifirla();
            kasa.Sil(KasaAdi);
            Degisti?.Invoke();
        }

        HesapBilgi Oturum(JsonDeger j)
        {
            et = j["et"].Metin(null);
            etMs = AgSaat.Simdi;
            string yt = j["yt"].Metin(null);
            // Yeni anahtar kasaya yazılamazsa bellekte tutulur: sunucu eskisini yenisi kullanılana kadar geçerli sayar
            if (yt != null) { KasaHatasi = !kasa.Yaz(KasaAdi, yt); bellekYt = KasaHatasi ? yt : null; }
            BilgiAl(j["hesap"]);
            Bilgi.YeniHesap = j["yeni"].Evet;
            if (Bilgi.Ad.Length > 0) yerel.Yaz(SonAdAdi, Bilgi.Ad);
            Degisti?.Invoke();
            return Bilgi;
        }

        void BilgiAl(JsonDeger a)
        {
            var b = Bilgi ?? (Bilgi = new HesapBilgi());
            if (!a.Var) return;
            b.Ad = a["ad"].Metin(b.Ad);
            b.Gid = a["id"].Metin(b.Gid);
            if (a["ozelKar"].Geldi) b.OzelKarakter = a["ozelKar"].Metin();
            if (a["kurtarma"].Geldi) b.KurtarmaVar = a["kurtarma"].Evet;
            if (a["prof"].Var) Profil.SunucudanAl(a["prof"]);
        }

        internal void Hosgeldin(JsonDeger m)
        {
            var a = m["acct"];
            BilgiAl(a);
            Bilgi.OyuncuId = m["id"].Metin(Bilgi.OyuncuId);
            Bilgi.Ulke = a["ul"].Metin();
            Bilgi.Sezon = a["sz"].Tam();
            Bilgi.Ozel = a["ozel"].Evet;
            Bilgi.Yonetici = a["yon"].Evet;
            Bilgi.Yetkili = a["yet"].Evet;
            Degisti?.Invoke();
        }

        internal void UlkeYaz(string ul) { if (Bilgi != null) { Bilgi.Ulke = ul; Degisti?.Invoke(); } }
        internal void Haber() => Degisti?.Invoke();
    }
}
