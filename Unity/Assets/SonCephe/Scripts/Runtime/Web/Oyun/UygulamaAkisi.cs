using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Performance;
using SonCephe.Profile;
using SonCephe.Web.Ag;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Guncelleme;
using SonCephe.Web.Harita;
using SonCephe.Web.Karakter;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Uygulamanın tek kalıcı kökü (Web_Acilis sahnesinde durur): içerik güncellemesi, veri tabloları, ağ istemcisi, ekranlar ve sahne geçişleri. Hangi geçişin ne zaman olacağına AkisMakinesi karar verir.
    /// Sahne geçişleri sıraya dizilir: biri bitmeden öteki başlamaz; geri kalmış geçiş atlanır.
    /// </summary>
    [DefaultExecutionOrder(-950), DisallowMultipleComponent]
    public sealed class UygulamaAkisi : MonoBehaviour, IUygulama, IAkisIsleri
    {
        const string KMac = "sc.web.surenmac"; public static UygulamaAkisi Aktif { get; private set; }
        public AkisMakinesi Makine { get; private set; } public Oturum Oturum { get; private set; } ArayuzYonetici Y; AgSurucu _ag; AgIstemci _bagli; readonly IcerikPaketleri _paket = new IcerikPaketleri(); Task _gecis = Task.CompletedTask; int _gecNo; YuklemeEkrani _yuk; string _yazi; float _yaziT; bool _kapaniyor;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Baslat() => Aktif = null;
        void Awake()
        {
            if (Aktif != null && Aktif != this) { Destroy(gameObject); return; } Aktif = this; transform.SetParent(null); DontDestroyOnLoad(gameObject); Makine = new AkisMakinesi(this); Makine.Degisti += HalDegisti; Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }
        async void Start()
        {
            if (Aktif != this) return; try
            {
                Y = ArayuzCizici.Al().Yonetici; _yuk = Y.Ac(new YuklemeEkrani()); _yuk.Ilerle("", -1f); await Icerik.Hazirlik; if (_kapaniyor) return; await Tablolar(); if (_kapaniyor) return;
                MacArayuzu.AyarlariBagla(); _ag = AgSurucu.Al(); _ag.IstemciDegisti += IstemciYenilendi; Oturum = new Oturum(this, Y) { Anasayfa = Anasayfa }; IstemciYenilendi();
            }
            catch (Exception e) { Debug.LogException(e, this); }
            if (!_kapaniyor) Makine.HazirlikBitti();
        }
        /// <summary>Giriş ekranını bekletmeden önce açılan veri tabloları. Biri açılamazsa oyun yine açılır; eksik tablo sahne kurulurken yeniden istenir.</summary>
        static async Task Tablolar()
        {
            var L = new Func<Task>[] { HaritaKatalog.Yukle, SesVeri.Yukle, SilahVeri.Yukle, DesenVeri.Yukle, () => KarakterKatalog.Yukle() };
            foreach (var f in L) try { await f(); } catch (Exception e) { Debug.LogException(e); }
        }
        void OnDestroy() { if (Aktif != this) return; _kapaniyor = true; Aktif = null; if (_ag != null) _ag.IstemciDegisti -= IstemciYenilendi; Birak(_bagli); if (Oturum != null) Oturum.Birak(); }
        void OnApplicationQuit() => _kapaniyor = true;

        // ------------------------------------------------------------ ağ istemcisi
        void IstemciYenilendi()
        {
            var a = _ag.Istemci; if (a != _bagli) { Birak(_bagli); _bagli = a; if (a != null) { a.OturumBitti += OturumBitti; a.Hesap.CikisYapildi += CikisYapildi; a.Mac.DonusOnerisi += Donus; a.Mac.Kapandi += MacKapandi; a.Mac.KendiligindenKabul = MacAlir; } if (Makine.Hal != AkisHali.Acilis) Makine.OturumBitti(); }
            var e = IstemciDegisti; if (e != null) e();
        }
        void Birak(AgIstemci a) { if (a == null) return; a.OturumBitti -= OturumBitti; a.Hesap.CikisYapildi -= CikisYapildi; a.Mac.DonusOnerisi -= Donus; a.Mac.Kapandi -= MacKapandi; a.Mac.KendiligindenKabul = null; if (_bagli == a) _bagli = null; }
        bool MacAlir() => Makine.MacAlir; void OturumBitti(BaglantiSonu n, string yazi) => Makine.OturumBitti(); void CikisYapildi() => Makine.OturumBitti();
        void MacKapandi(MacKapanisi n) => Makine.MacKapandi(n == MacKapanisi.IzlemeKoptu ? "Bağlantı koptu, izleme kapandı" : "Maç sen yokken sona erdi");
        void Donus(SurenMac m) { if (Makine.DonusOnerisi(m.MacNo)) { var o = Y.Bul<OnayPenceresi>(); if (o != null) Y.Kapat(o); } }
        Ekran Anasayfa() { if (!Makine.OturumAcildi()) return null; LobiSahnesineGec(); return new LobiEkrani(); }

        // ------------------------------------------------------------ IUygulama
        public AgIstemci Istemci => _ag != null ? _ag.Istemci : null; public string Neden => _ag != null ? _ag.Neden : ""; public string Adres => _ag != null ? _ag.Adres : ""; public bool Gelistirme => AgAyar.Gelistirme; public void AdresYaz(string adres) { if (_ag != null) _ag.AdresYaz(adres); }
        public event Action IstemciDegisti; public string Surum => Application.version; public IPaketler Paketler => _paket; public ILobiSahne Sahne { get; set; } public IOnizleme Onizleme { get; set; } public IVitrinSahne Vitrin { get; set; } public IGarajSahne Garaj { get; set; }
        public int EnFps { get { int en = 60; var L = GraphicsManager.FpsOptions(); foreach (var f in L) if (f > en) en = f; return en; } } public int UygunDuzey => (int)GraphicsManager.Recommended(); public int Jiroskop => !SystemInfo.supportsGyroscope ? 0 : JiroskopVar ? 2 : 1;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
        static bool JiroskopVar { get { var j = UnityEngine.InputSystem.Gyroscope.current; return j != null && j.enabled && j.wasUpdatedThisFrame; } }
#else
        static bool JiroskopVar => Input.gyro.enabled && Input.gyro.rotationRateUnbiased != Vector3.zero;
#endif
        /// <summary>Düğme düzeni maçın kendi ekranında düzenlenir; lobide açılacak ekran yoktur.</summary>
        public Action DugmeDuzenle { get { var m = MacArayuzu.Aktif; if (m == null || m.Hud == null || !Makine.Oyunda) return null; return m.Hud.DuzenAc; } }
        public float Pil => SystemInfo.batteryStatus == BatteryStatus.Unknown ? -1f : SystemInfo.batteryLevel; public bool Bilgisayar => !PerfState.Mobile;
        public void MacaGir(MacBaslangic b) { if (b != null) Makine.MacBasladi(b.MacNo, !string.IsNullOrEmpty(b.Izlenen)); } public void EgitimeGir() => Makine.EgitimIste();
        public void OyundanCik() { _kapaniyor = true; Application.Quit(); }
        /// <summary>Yeni içerik ya da sürüm: uygulama kapanır; açılışta güncelleyici yeniden bakar. Mobil sistemde kendini yeniden açma yolu yoktur.</summary>
        public void YenidenAc() => OyundanCik();

        // ------------------------------------------------------------ IAkisIsleri
        public long KayitliMac { get => long.TryParse(PlayerPrefs.GetString(KMac, "0"), out long v) ? v : 0; set { PlayerPrefs.SetString(KMac, value.ToString()); PlayerPrefs.Save(); } }
        void IAkisIsleri.KapiAc(string yazi) { YuklemeKapat(); LobiSahnesineGec(); Kapi(); Soyle(yazi); }
        void Kapi() { if (Y.Bul<AcilisEkrani>() == null) Y.Ac(new AcilisEkrani()); EgitimDugmesiKoy(); }
        void EgitimDugmesiKoy() { if (Y.Bul<EgitimDugmesi>() == null) Y.Ac(new EgitimDugmesi(EgitimeGir, () => Istemci == null ? "Sunucu ayarlı değil: " + Neden : !Y.Cihaz.InternetVar ? "İnternet bağlantın yok" : "")); }
        void IAkisIsleri.LobiAc(string yazi) { LobiSahnesineGec(); if (Y.Bul<LobiEkrani>() == null) Y.Ac(new LobiEkrani()); Soyle(yazi); }
        void IAkisIsleri.MacBirak() { var a = Istemci; if (a != null && a.Mac.Durum != MacDurumu.Yok) a.Mac.Birak(); if (a != null) a.Izleme.Birak(); }
        async void IAkisIsleri.MacaDon() { try { await Istemci.Eslesme.Don(); } catch (AgHata h) { KayitliMac = 0; if (h.Kod != "iptal") Soyle("Maçına dönülemedi: " + Ekran.Hata(h)); } catch (Exception e) { Debug.LogException(e, this); } }
        void IAkisIsleri.HataGoster(string yazi) { if (_yuk == null || !_yuk.Acik) YuklemeAc(HaritaAdi()); _yuk.yeniden = Makine.TekrarDene; _yuk.lobi = () => Makine.LobiyeDon(null); _yuk.Hata(yazi); }
        void IAkisIsleri.OyunBasladi() { YuklemeKapat(); IcerikGuncelleyici.Hazir(); }
        void IAkisIsleri.SahneKur(int nesil, bool egitim) { Y.HepsiniKapat(e => e.Kat < 200 && !(e is YuklemeEkrani)); YuklemeAc(egitim ? MacSahnesi.EgitimHaritasi : HaritaAdi()); Sirala(() => OyunKur(nesil, egitim)); }
        string HaritaAdi() { var a = Istemci; return !Makine.Egitim && a != null && a.Mac.Baslangic != null ? a.Mac.Baslangic.Harita : MacSahnesi.EgitimHaritasi; }
        void Soyle(string yazi) { if (string.IsNullOrEmpty(yazi)) return; _yazi = yazi; _yaziT = .15f; }

        void HalDegisti(AkisHali h)
        {
            if (h != AkisHali.Kapi && Y != null) { var e = Y.Bul<EgitimDugmesi>(); if (e != null) Y.Kapat(e); } else if (h == AkisHali.Kapi && Oturum != null) EgitimDugmesiKoy(); if (h == AkisHali.Lobi) IcerikGuncelleyici.Hazir();
        }

        // ------------------------------------------------------------ yükleme ekranı
        void YuklemeAc(string harita)
        {
            YuklemeKapat(); _yuk = new YuklemeEkrani { harita = harita }; var m = Istemci != null && !Makine.Egitim ? Istemci.Mac : null; if (m != null && m.Baslangic != null) foreach (var u in m.Uyeler) _yuk.takim.Add(new YuklemeEkrani.Kisi { gid = u.Gid, ad = u.Ad, ulke = u.Ulke }); Y.Ac(_yuk); Ilerle("Yükleniyor…", 0f);
        }
        void YuklemeKapat() { if (_yuk != null && _yuk.Acik) Y.Kapat(_yuk); _yuk = null; }
        void Ilerle(string yazi, float o) { if (_yuk != null && _yuk.Acik) _yuk.Ilerle(yazi, o); }

        // ------------------------------------------------------------ sahneler
        void Sirala(Func<Task> f) { int no = ++_gecNo; _gecis = Sirada(_gecis, f, no); }
        async Task Sirada(Task once, Func<Task> f, int no) { try { await once; } catch (Exception e) { Debug.LogException(e, this); } if (_kapaniyor || no != _gecNo) return; try { await f(); } catch (Exception e) { Debug.LogException(e, this); } }

        void LobiSahnesineGec() { if (SceneManager.GetActiveScene().name == SCOyunAyar.Lobi && MacSahnesi.Aktif == null && _gecis.IsCompleted) return; if (MacSahnesi.Aktif != null) MacSahnesi.Aktif.Kapat(); Sirala(LobiKur); }
        async Task LobiKur() { MobilePerformanceManager.LoadingScreen(); RenkYonetici.Lobi(); KareYonetici.Yukleniyor = false; if (!await SahneAc(SCOyunAyar.Lobi)) return; await Temizle(); }

        async Task OyunKur(int nesil, bool egitim)
        {
            if (nesil != Makine.Nesil) return; MobilePerformanceManager.LoadingScreen(); if (MacSahnesi.Aktif != null) MacSahnesi.Aktif.Kapat(); if (!await SahneAc(SCOyunAyar.Mac)) { Makine.Kuruldu(nesil, "Oyun sahnesi açılamadı. Uygulamayı kapatıp yeniden aç."); return; }
            await Temizle(); if (_kapaniyor || nesil != Makine.Nesil) return; var s = MacSahnesi.Aktif; if (s == null) { Makine.Kuruldu(nesil, "Oyun sahnesi eksik. Uygulamayı yeniden kur."); return; }
            s.Bitti += Makine.LobiyeDon; string h; try { h = await s.Kur(Istemci, egitim, Istemci != null ? Istemci.Lobi.Secim : null, (y, o) => { if (nesil == Makine.Nesil) Ilerle(y, o); }); } catch (Exception e) { Debug.LogException(e, this); h = "Oyun kurulamadı: " + e.Message; } if (_kapaniyor) return; if (h != null && s != null) s.Kapat(); if (nesil == Makine.Nesil) Makine.Kuruldu(nesil, h);
        }
        /// <summary>Sahneyi tek başına açar; eskisi bellekten çıkar.</summary>
        async Task<bool> SahneAc(string ad)
        {
            if (!Application.CanStreamedLevelBeLoaded(ad)) { Debug.LogError("[SonCephe] sahne derleme listesinde yok: " + ad); return false; }
            var i = SceneManager.LoadSceneAsync(ad, LoadSceneMode.Single); if (i == null) return false; while (!i.isDone) { if (_kapaniyor) return false; await Task.Yield(); } return !_kapaniyor;
        }
        /// <summary>Önceki haritadan kalan ağ, doku ve sesler bırakılır; bir haritadan ötekine bellek birikmez.</summary>
        async Task Temizle() { var i = Resources.UnloadUnusedAssets(); while (!i.isDone) { if (_kapaniyor) return; await Task.Yield(); } GC.Collect(); }

        void Update()
        {
            if (Y == null) return; if (_yazi != null && (_yaziT -= Time.unscaledDeltaTime) <= 0f && (_yuk == null || !_yuk.Acik)) { Y.Uyari(_yazi, 3.5f); _yazi = null; }
            if (Makine.Hal == AkisHali.Oyun || Makine.Hal == AkisHali.Yukleme) return; var u = Y.Ust; /* lobinin 3B sahnesi (LobiSahnesi) bunu kendisi yazar */ if (Sahne != null) KareYonetici.LobiOrtulu = u != null && u.Kaplar && !(u is LobiEkrani);
        }
    }
}
