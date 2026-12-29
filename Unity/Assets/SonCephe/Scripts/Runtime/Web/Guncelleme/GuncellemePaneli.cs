using SonCephe.Web.Arayuz;
using UnityEngine;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>
    /// Açılıştaki güncelleme ekranının sahibi: iş varsa <see cref="GuncellemeEkrani"/>'nı açar, bitince kapatır. İndirilecek bir şey yoksa hiçbir şey görünmez.
    /// Yeni sürümü sağlam sayana kadar durur, sonra kendini siler.
    /// </summary>
    public sealed class GuncellemePaneli : MonoBehaviour, IGuncellemeBilgi
    {
        const float SaglamSn = 15f;   // bu kadar süre çökmeden çalışan yeni içerik sağlam sayılır (guncelle.js "hazir")
        const float GecikmeSn = 1.2f; // denetim ve yükleme bundan kısaysa ekran hiç çıkmaz
        GuncellemeEkrani _ekran;
        float _sonraki, _saglam, _bas;

        void Awake() { _bas = Time.unscaledTime; }

        void Update()
        {
            float t = Time.unscaledTime;
            if (IcerikGuncelleyici.Durum == IcerikGuncelleyici.Asama.Bitti)
            {
                if (_ekran != null) { _ekran.Kapat(); _ekran = null; }
                _saglam += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                if (_saglam >= SaglamSn) { IcerikGuncelleyici.Hazir(); Destroy(gameObject); }
                return;
            }
            if (t < _sonraki) return;
            _sonraki = t + 0.25f;
            IcerikGuncelleyici.HizOrnegi();
            var a = Asama;
            if (_ekran == null) { if (a == GuncellemeAsamasi.Yok || (a == GuncellemeAsamasi.Denetim || a == GuncellemeAsamasi.Yukleme) && t - _bas < GecikmeSn) return; _ekran = ArayuzCizici.Al().Yonetici.Ac(new GuncellemeEkrani(this)); }
            _ekran.Yenile();
        }

        /// <summary>Oyuncu oyundan çıkıyor: çökme değildir, sürüm kötü sayılmasın.</summary>
        void OnApplicationPause(bool durdu) { if (durdu && _saglam > 2f) IcerikGuncelleyici.Hazir(); }
        void OnApplicationQuit() { if (_saglam > 2f) IcerikGuncelleyici.Hazir(); }

        // ---------------------------------------------------------------- IGuncellemeBilgi
        public GuncellemeAsamasi Asama
        {
            get
            {
                switch (IcerikGuncelleyici.Durum)
                {
                    case IcerikGuncelleyici.Asama.Denetim: return GuncellemeAsamasi.Denetim;
                    case IcerikGuncelleyici.Asama.Onay: return GuncellemeAsamasi.Onay;
                    case IcerikGuncelleyici.Asama.Indirme: return GuncellemeAsamasi.Indirme;
                    case IcerikGuncelleyici.Asama.Duraklatildi: return GuncellemeAsamasi.Duraklatildi;
                    case IcerikGuncelleyici.Asama.Hata: return GuncellemeAsamasi.Hata;
                    case IcerikGuncelleyici.Asama.Yukleme: return GuncellemeAsamasi.Yukleme;
                    default: return GuncellemeAsamasi.Yok;
                }
            }
        }
        public bool Zorunlu => IcerikGuncelleyici.Zorunlu;
        public bool UygulamaGerek => IcerikGuncelleyici.UygulamaGerek;
        public string HataYazisi => IcerikGuncelleyici.HataYazisi;
        public string SurumAdi => IcerikGuncelleyici.SurumAdi;
        public long Toplam => IcerikGuncelleyici.Toplam;
        public long Inen => IcerikGuncelleyici.Inen;
        public double Hiz => IcerikGuncelleyici.Hiz;
        public double KalanSn => IcerikGuncelleyici.KalanSure;
        public void Surdur() { IcerikGuncelleyici.Surdur(); }
        public void Duraklat() { IcerikGuncelleyici.Duraklat(); }
        public void Sonra() { IcerikGuncelleyici.Sonra(); }
        /// <summary>Mağaza sayfası: Android'de paket adıyla; iOS'ta uygulama numarası olmadığından mağazanın kendisi açılır.</summary>
        public void MagazaAc()
        {
#if UNITY_ANDROID
            Application.OpenURL("market://details?id=" + Application.identifier);
#else
            Application.OpenURL("itms-apps://apps.apple.com");
#endif
        }
    }
}
