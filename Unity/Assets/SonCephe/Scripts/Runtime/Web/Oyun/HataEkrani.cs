using System;
using System.IO;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Guncelleme;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Son çare ekranı: oyunun kendi arayüzü kurulamasa da çalışır (yalnız uGUI ve yerleşik yazı tipi ister). Siyah ekran yerine Türkçe nedeni ve ne yapılacağını yazar; kayıt telefonun paylaşma penceresiyle ya da panoyla gönderilir.
    /// Kayıt her açılışta baştan başlar, önceki açılışınki saklanır: uygulama kendiliğinden kapandıysa neden kapandığı sonraki açılışta paylaşılabilir. Deneme paketinde (geliştirme yapısı ya da yayın sunucusu girilmemiş) hata olunca ekranın solunda küçük bir düğme belirir; mağaza sürümünde çıkmaz.
    /// </summary>
    [DefaultExecutionOrder(-990), DisallowMultipleComponent]
    public sealed class HataEkrani : MonoBehaviour
    {
        /// <summary>Açılış bu kadar sürerse beklemenin nedeni yazılır (sn). Sahnedeki akış hiç başlamadıysa daha erken.</summary>
        const float AcilisSiniri = 45f, SahneSiniri = 15f; const int Sira = 32000;
        static HataEkrani s_Tek; static readonly HataKaydi s_Kayit = new HataKaydi(); static readonly System.Diagnostics.Stopwatch s_Saat = System.Diagnostics.Stopwatch.StartNew(); static int s_Onemli; static bool s_Bagli;
        string _klasor, _onceki = "", _bilgi = ""; int _yazilan = -1; float _yazT, _acilis; bool _acildi, _yarida, _kapaniyor, _deneme; GameObject _pencere, _dugme; Text _dugmeYazi, _durum; int _dugmeSayi = -1; Action _yeniden; string _neden;

        /// <summary>Güncelleme ekranı oyuncuyu ya da indirmeyi bekliyor: açılış süresi işlemez.</summary>
        static bool Bekletiliyor { get { var d = IcerikGuncelleyici.Durum; return d == IcerikGuncelleyici.Asama.Onay || d == IcerikGuncelleyici.Asama.Indirme || d == IcerikGuncelleyici.Asama.Duraklatildi || d == IcerikGuncelleyici.Asama.Hata; } }
        static double Sn => s_Saat.Elapsed.TotalSeconds;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Baslat()
        {
            if (!SCOyunAyar.YeniAkis || s_Tek != null) return; if (!s_Bagli) { s_Bagli = true; Application.logMessageReceivedThreaded += Gunluk; TaskScheduler.UnobservedTaskException += Gozlenmeyen; Application.lowMemory += BellekAz; }
            var g = new GameObject("SC Hata Ekranı"); DontDestroyOnLoad(g); g.AddComponent<HataEkrani>();
        }
        static void Gunluk(string yazi, string yigin, LogType tur)
        {
            if (tur == LogType.Log || tur == LogType.Warning) return; s_Kayit.Ekle(Sn, tur == LogType.Exception ? "istisna" : "hata", yazi, yigin); if (tur == LogType.Exception || yazi != null && yazi.StartsWith("[SonCephe]", StringComparison.Ordinal)) System.Threading.Interlocked.Increment(ref s_Onemli);
        }
        // beklenmeyen (await edilmeyen) işlerin hatası Unity günlüğüne düşmez
        static void Gozlenmeyen(object s, UnobservedTaskExceptionEventArgs e) { e.SetObserved(); var x = e.Exception != null ? e.Exception.GetBaseException() : null; if (x == null || x is OperationCanceledException) return; s_Kayit.Ekle(Sn, "beklenmeyen iş", x.GetType().Name + ": " + x.Message, x.StackTrace); System.Threading.Interlocked.Increment(ref s_Onemli); }
        static void BellekAz() => Adim("bellek azaldı (" + SceneManager.GetActiveScene().name + ")");

        void Awake()
        {
            s_Tek = this; _bilgi = Bilgi(); var ayar = AgAyar.Yukle(); _deneme = AgAyar.Gelistirme || string.IsNullOrWhiteSpace(ayar.sunucu); try
            {
                _klasor = Path.Combine(Application.persistentDataPath, "kayit"); Directory.CreateDirectory(_klasor); string k = Oku("kayit.txt"); _yarida = HataKaydi.Yarida(Oku("oturum.txt"), out string adim);
                if (_yarida) k = "Uygulama kendiliğinden kapandı. Son adım: " + adim + "\n" + k; if (_yarida || k.Contains("] ")) Yaz("onceki.txt", Kis(k, 24000)); _onceki = Oku("onceki.txt");
            }
            catch (Exception e) { _klasor = null; Debug.LogWarning("[SonCephe] hata kaydı dosyaya yazılamıyor: " + e.Message); }
            Adim("açılış"); Oturum("on");
        }
        string Oku(string ad) { string y = Path.Combine(_klasor, ad); return File.Exists(y) ? File.ReadAllText(y) : ""; }
        void Yaz(string ad, string s) { if (_klasor == null) return; try { File.WriteAllText(Path.Combine(_klasor, ad), s); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
        void Oturum(string hal) => Yaz("oturum.txt", HataKaydi.OturumYaz(hal, s_Kayit.SonAdim));
        void OnApplicationPause(bool durdu) { if (!_kapaniyor) Oturum(durdu ? "arka" : "on"); if (durdu) DosyayaYaz(true); }
        void OnApplicationQuit() { _kapaniyor = true; Oturum("kapandi"); DosyayaYaz(true); }
        void OnDestroy() { if (s_Tek == this) s_Tek = null; }
        void DosyayaYaz(bool zorla = false) { int s = s_Kayit.Surum; if (s == _yazilan && !zorla) return; _yazilan = s; Yaz("kayit.txt", Kis(s_Kayit.Metin(_bilgi, null), 60000)); }
        static string Kis(string s, int n) => s.Length > n ? s.Substring(0, n) + "\n…" : s;
        static string Bilgi() => "sürüm " + Application.version + " · " + Application.platform + (Debug.isDebugBuild ? " · geliştirme" : "") + "\n" + SystemInfo.deviceModel + " · " + SystemInfo.operatingSystem + "\nbellek " + SystemInfo.systemMemorySize + " MB · " + SystemInfo.graphicsDeviceName + " (" + SystemInfo.graphicsMemorySize + " MB) · " + SystemInfo.graphicsDeviceType + "\nekran " + Screen.width + "×" + Screen.height + " · " + Mathf.RoundToInt(Screen.dpi) + " dpi\n" + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm") + " UTC";

        // ------------------------------------------------------------ dışarıdan
        /// <summary>Atılan adımı kayda yazar.</summary>
        public static void Adim(string yazi) { if (s_Kayit.Adim(Sn, yazi) && s_Tek != null && !s_Tek._kapaniyor) s_Tek.Oturum("on"); }
        /// <summary>İlk ekran geldi: açılış beklemesi biter; süre dolduğu için açılmış pencere kapanır.</summary>
        public static void Acildi() { var t = s_Tek; if (t == null || t._acildi) return; t._acildi = true; t.Kapat(); }
        /// <summary>Kayıt penceresi (yükleme hatasındaki düğmeden).</summary>
        public static void Ac() { if (s_Tek != null) s_Tek._yarida = false; Goster("Hata kaydı", "Olan biteni anlatan kayıt aşağıda. PAYLAŞ ile gönder.", null); }
        /// <summary>Oyunun sürdürülemediği hata. neden: ne oldu, cozum: ne yapmalı, yeniden: tekrar deneme işi (null: düğme çıkmaz).</summary>
        public static void Goster(string neden, string cozum, Action yeniden)
        {
            if (s_Tek == null || s_Tek._pencere != null && s_Tek._neden == neden) return; /* her karede yinelenen hata pencereyi yeniden kurmasın */ Adim("hata ekranı: " + neden); try { s_Tek.Kur(neden, cozum, yeniden); } catch (Exception e) { Debug.LogException(e); }
        }

        // ------------------------------------------------------------ kare
        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, .25f);
            if (!_acildi && _pencere == null && !Bekletiliyor) { _acilis += dt; if (_acilis > (UygulamaAkisi.Aktif == null ? SahneSiniri : AcilisSiniri)) { _acilis = 0f; if (UygulamaAkisi.Aktif == null) Goster("Oyunun açılış sahnesi çalışmadı.", "Uygulamayı kapatıp yeniden aç. Düzelmezse kaydı paylaş ve paketi yeniden kur.", null); else Goster("Açılış beklenenden uzun sürüyor.", "Biraz daha bekleyebilirsin; bu pencere oyun açılınca kendiliğinden kapanır. Açılmazsa kaydı paylaş.", null); } }
            if ((_yazT -= dt) > 0f) return; _yazT = 1f; DosyayaYaz(); DugmeBak();
        }
        void DugmeBak()
        {
            if (!_deneme || _pencere != null) return; int n = s_Onemli; if (n == _dugmeSayi || n == 0 && !_yarida) return; _dugmeSayi = n; if (_dugme == null)
            {
                _dugme = Tuval("Hata Düğmesi", Sira - 1); var r = Kutu(_dugme.transform, "zemin", new Color(.55f, .12f, .08f, .82f), true); r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, .62f); r.sizeDelta = new Vector2(76f, 24f); r.anchoredPosition = new Vector2(Sol(), 0f); r.gameObject.AddComponent<Button>().onClick.AddListener(Ac); _dugmeYazi = Yazi(r, "", 12, TextAnchor.MiddleCenter, Color.white); Doldur(_dugmeYazi.rectTransform, 2f);
            }
            _dugmeYazi.text = n > 0 ? "HATA " + n : "KAPANMIŞTI";
        }

        // ------------------------------------------------------------ pencere
        void Kapat() { if (_pencere != null) Destroy(_pencere); _pencere = null; _durum = null; _yeniden = null; _dugmeSayi = -1; }
        void Kur(string neden, string cozum, Action yeniden)
        {
            Kapat(); if (_dugme != null) { Destroy(_dugme); _dugme = null; } OlaySistemi(); _yeniden = yeniden; _neden = neden; _pencere = Tuval("Hata Penceresi", Sira); var z = Kutu(_pencere.transform, "zemin", new Color(.035f, .04f, .047f, .97f), true); Doldur(z, 0f);
            var i = Bos(z, "ic"); i.anchorMin = Vector2.zero; i.anchorMax = Vector2.one; i.offsetMin = new Vector2(Sol() + 24f, 16f); i.offsetMax = new Vector2(-Sag() - 24f, -16f);
            Ust(Yazi(i, neden.Length > 170 ? neden.Substring(0, 170) + "…" : neden, 20, TextAnchor.UpperLeft, new Color(.945f, .776f, .36f)), 0f, 52f); Ust(Yazi(i, cozum, 14, TextAnchor.UpperLeft, Color.white), 54f, 42f); string h = s_Kayit.SonHata; string k = (h.Length > 0 ? "Son hata: " + h + "\n\n" : "") + s_Kayit.Metin(_bilgi, _onceki);
            var g = Kutu(i, "kayit", new Color(1f, 1f, 1f, .05f), false); g.anchorMin = Vector2.zero; g.anchorMax = Vector2.one; g.offsetMin = new Vector2(0f, 74f); g.offsetMax = new Vector2(0f, -100f); var y = Yazi(g, Kis(k, 1800), 10, TextAnchor.UpperLeft, new Color(.75f, .79f, .82f)); y.verticalOverflow = VerticalWrapMode.Truncate; Doldur(y.rectTransform, 8f);
            _durum = Yazi(i, "", 12, TextAnchor.LowerLeft, new Color(.73f, .89f, .63f)); var d = _durum.rectTransform; d.anchorMin = Vector2.zero; d.anchorMax = new Vector2(1f, 0f); d.pivot = Vector2.zero; d.sizeDelta = new Vector2(0f, 18f); d.anchoredPosition = new Vector2(0f, 52f);
            float x = 0f; if (yeniden != null) x = Dugme(i, "TEKRAR DENE", x, true, () => { var f = _yeniden; Kapat(); if (f != null) f(); }); x = Dugme(i, "PAYLAŞ", x, yeniden == null, Paylas); x = Dugme(i, "KOPYALA", x, false, () => { Kopyala(); Durum("Kayıt kopyalandı. Mesaja yapıştırıp gönder."); }); Dugme(i, "KAPAT", x, false, Kapat);
        }
        void Durum(string s) { if (_durum != null) _durum.text = s; }
        string Tam() => s_Kayit.Metin(_bilgi, _onceki); void Kopyala() => GUIUtility.systemCopyBuffer = Kis(Tam(), 60000);
        void Paylas() { DosyayaYaz(); if (Paylasim.Metin(Kis(Tam(), 60000), "SonCephe-hata-kaydi.txt")) { Durum(""); return; } Kopyala(); Durum("Paylaşma penceresi açılamadı; kayıt kopyalandı. Mesaja yapıştırıp gönder."); }

        // ------------------------------------------------------------ küçük arayüz parçaları
        static void OlaySistemi()
        {
            if (EventSystem.current != null || FindFirstObjectByType<EventSystem>() != null) return; var g = new GameObject("EventSystem"); DontDestroyOnLoad(g); g.AddComponent<EventSystem>().sendNavigationEvents = false;
#if SC_INPUT_SYSTEM
            g.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            g.AddComponent<StandaloneInputModule>();
#endif
        }
        static float Olcek => ArayuzCizici.OlcekBul(Mathf.Max(1, Screen.width), Mathf.Max(1, Screen.height), Screen.dpi); static float Sol() => Screen.safeArea.xMin / Olcek; static float Sag() => (Screen.width - Screen.safeArea.xMax) / Olcek;
        GameObject Tuval(string ad, int sira) { var g = new GameObject(ad); g.transform.SetParent(transform, false); var c = g.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = sira; c.scaleFactor = Olcek; g.AddComponent<GraphicRaycaster>(); return g; }
        static RectTransform Bos(Transform ust, string ad) { var g = new GameObject(ad, typeof(RectTransform)); g.transform.SetParent(ust, false); return (RectTransform)g.transform; }
        static RectTransform Kutu(Transform ust, string ad, Color r, bool dokunulur) { var t = Bos(ust, ad); var i = t.gameObject.AddComponent<Image>(); i.color = r; i.raycastTarget = dokunulur; return t; }
        static void Doldur(RectTransform t, float pay) { t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = new Vector2(pay, pay); t.offsetMax = new Vector2(-pay, -pay); }
        static void Ust(Text y, float ust, float boy) { var t = y.rectTransform; t.anchorMin = new Vector2(0f, 1f); t.anchorMax = Vector2.one; t.pivot = new Vector2(0f, 1f); t.sizeDelta = new Vector2(0f, boy); t.anchoredPosition = new Vector2(0f, -ust); }
        static Text Yazi(Transform ust, string s, int boy, TextAnchor yer, Color r) { var y = Bos(ust, "yazi").gameObject.AddComponent<Text>(); y.font = YaziGrafik.Yazi(Tip.B5); y.fontSize = boy; y.alignment = yer; y.color = r; y.raycastTarget = false; y.supportRichText = false; y.horizontalOverflow = HorizontalWrapMode.Wrap; y.verticalOverflow = VerticalWrapMode.Overflow; y.text = s; return y; }
        static float Dugme(Transform ust, string s, float x, bool altin, UnityEngine.Events.UnityAction bas)
        {
            float en = 40f + s.Length * 9.5f; var t = Kutu(ust, s, altin ? new Color(.886f, .678f, .212f) : new Color(.2f, .22f, .25f), true); t.anchorMin = t.anchorMax = t.pivot = Vector2.zero; t.sizeDelta = new Vector2(en, 42f); t.anchoredPosition = new Vector2(x, 0f); t.gameObject.AddComponent<Button>().onClick.AddListener(bas); Doldur(Yazi(t, s, 15, TextAnchor.MiddleCenter, altin ? new Color(.1f, .07f, .02f) : Color.white).rectTransform, 0f); return x + en + 12f;
        }
    }
}
