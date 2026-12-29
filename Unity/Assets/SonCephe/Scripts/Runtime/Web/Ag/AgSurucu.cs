using System;
using System.Collections.Generic;
using SonCephe.Web.Performans;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// İstemcinin Unity'deki sahibi: her kare kuyruğu ana iş parçacığında boşaltır, uygulama arkadan dönünce hattı hemen yeniler. Sahne değişince yaşar.
    /// Kullanım: AgSurucu.Al().Istemci
    /// </summary>
    [DefaultExecutionOrder(-900)]
    [DisallowMultipleComponent]
    public sealed class AgSurucu : MonoBehaviour
    {
        static AgSurucu tek;
        SesAygiti ses;

        /// <summary>null: geçerli bir sunucu adresi yok (<see cref="Neden"/>).</summary>
        public AgIstemci Istemci { get; private set; }
        public string Neden { get; private set; } = "";
        public string Adres { get; private set; } = "";
        public AgAyar Ayar { get; private set; }
        /// <summary>İstemci yeniden kuruldu (adres değişti): olaylara yeniden abone olunur.</summary>
        public event Action IstemciDegisti;

        public static AgSurucu Al()
        {
            if (tek != null) return tek;
            var g = new GameObject("SC Ağ");
            DontDestroyOnLoad(g);
            return g.AddComponent<AgSurucu>();
        }

        void Awake()
        {
            if (tek != null && tek != this) { Destroy(gameObject); return; }
            tek = this;
            Ayar = AgAyar.Yukle();
            Kur(Ayar.Gecerli);
            OlcumKaydi.Yolla = OlcumYolla;
        }

        void OlcumYolla(Dictionary<string, object> d) { if (Istemci != null) Istemci.OlcumYolla(d); }

        /// <summary>Geliştirme ekranı: sunucu adresini değiştirir ve istemciyi yeniden kurar. Boş metin kayıtlı ayara döner.</summary>
        public void AdresYaz(string adres)
        {
            AgAyar.YerelAdres = adres;
            Kur(Ayar.Gecerli);
        }

        void Kur(string adres)
        {
            if (Istemci != null) { Istemci.Dispose(); Istemci = null; }
            Adres = adres;
            if (AgAdres.Coz(adres, AgAyar.Gelistirme, out var a, out string neden))
            {
                Istemci = new AgIstemci(a, new CihazKasasi(), new YerelDepo(), Gunluk);
                Istemci.Hesap.Cihaz = SystemInfo.deviceModel;
                if (ses == null) ses = gameObject.AddComponent<SesAygiti>();
                Istemci.Ses.Aygit = ses;
                Neden = "";
            }
            else Neden = neden;
            IstemciDegisti?.Invoke();
        }

        static void Gunluk(string s) { if (AgAyar.Gelistirme) Debug.Log("[Ağ] " + s); }

        void Update() { if (Istemci != null) Istemci.Guncelle(); }

        void OnApplicationPause(bool durdu) { if (Istemci != null) Istemci.Odak(!durdu); }

        void OnDestroy()
        {
            if (tek != this) return;
            tek = null;
            OlcumKaydi.Yolla = null;
            if (Istemci != null) { Istemci.Dispose(); Istemci = null; }
        }
    }
}
