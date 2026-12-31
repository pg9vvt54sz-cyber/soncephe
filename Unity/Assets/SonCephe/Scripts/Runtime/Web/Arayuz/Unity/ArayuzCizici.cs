using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.Web.Arayuz
{
    /// <summary>3B önizleme (karakter, silah, araç, rozet) üretici: istenen kimliğin canlı görüntüsünü verir.</summary>
    public interface ISahneSaglayici
    {
        /// <summary>Görüntü dokusu; hazır değilse null döner, hazır olunca yenidenIste çağrılır.</summary>
        Texture Ac(string kimlik, int en, int boy, Action yenidenIste);
        void Kapat(string kimlik);
    }

    /// <summary>
    /// Arayüz ağacını uGUI'ye döken taraf. Her ekran ayrı bir Canvas'tır; ağaç yeniden kurulunca eldeki nesneler eşlenir, yalnız görünüşü değişenin ağı yenilenir, gereksiz kalan havuza döner.
    /// Her karede yapılan tek iş: kirli ekran varsa kurmak, süren canlandırmalar ve sayaç yazıları.
    /// Kullanım: ArayuzCizici.Al().Yonetici.Ac(new GirisEkrani(…))
    /// </summary>
    [DefaultExecutionOrder(-500)]
    [DisallowMultipleComponent]
    public sealed class ArayuzCizici : MonoBehaviour, ICizici, IArayuzCihaz
    {
        static ArayuzCizici tek;
        /// <summary>Canvas sırasının tabanı: maç içi göstergeler bunun altında kalır.</summary>
        public const int SiraTabani = 100;

        sealed class Yuzey { public Ekran e; public GameObject g; public Canvas c; public CanvasGroup grup; public GraphicRaycaster isin; public Gorunum kok; public float girisT = -1; }
        readonly Dictionary<Ekran, Yuzey> Y = new Dictionary<Ekran, Yuzey>(); readonly Dictionary<int, Stack<Gorunum>> havuz = new Dictionary<int, Stack<Gorunum>>();
        readonly List<Gorunum> canlilar = new List<Gorunum>(), sayaclar = new List<Gorunum>(); readonly List<DokunusAlani> uzun = new List<DokunusAlani>(); Transform depo;
        float olcek = 1; int sonEn, sonBoy; Rect sonGuvenli; float klavye;
        internal readonly ArayuzDokulari Dokular = new ArayuzDokulari();

        public ArayuzYonetici Yonetici { get; private set; }
        /// <summary>3B önizlemeleri çizen taraf (LobiSahnesi). Sahne ekrandan sonra açılırsa bekleyen önizlemeler yeniden istenir.</summary>
        public ISahneSaglayici Sahne { get => sahne; set { if (ReferenceEquals(sahne, value)) return; sahne = value; if (value != null) foreach (var e in Y.Keys) e.Yenile(); } }
        ISahneSaglayici sahne;
        /// <summary>Titreşim ayarı (Ayarlar › Genel).</summary>
        public static bool TitresimAcik = true;

        public static ArayuzCizici Al()
        {
            if (tek != null) return tek; var g = new GameObject("SC Arayüz"); DontDestroyOnLoad(g); return g.AddComponent<ArayuzCizici>();
        }

        void Awake()
        {
            if (tek != null && tek != this) { Destroy(gameObject); return; }
            tek = this; var h = new GameObject("Havuz"); h.SetActive(false); h.transform.SetParent(transform, false); depo = h.transform;
            Yonetici = new ArayuzYonetici(this, this); OlaySistemi(); BoyutBak();
        }
        void OnDestroy() { if (tek == this) tek = null; Dokular.Birak(); }

        void OlaySistemi()
        {
            if (EventSystem.current != null || FindFirstObjectByType<EventSystem>() != null) return;
            var g = new GameObject("EventSystem"); g.transform.SetParent(transform, false); var es = g.AddComponent<EventSystem>(); es.sendNavigationEvents = false;
#if SC_INPUT_SYSTEM
            g.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            g.AddComponent<StandaloneInputModule>();
#endif
        }

        /// <summary>Web'deki CSS pikseline karşılık gelen ölçek: telefonda ekran boyu ~390 px, tablette 820 px'e kadar.</summary>
        public static float OlcekBul(int en, int boy, float dpi)
        {
            int kisa = Mathf.Min(en, boy); float dp = dpi > 40 ? kisa / (dpi / 160f) : 390f; dp = Mathf.Clamp(dp, 360f, 820f);
            float yatay = Mathf.Max(en, boy) / (kisa / dp); if (yatay < 640f) dp *= 640f / yatay; // çok dar ekranda düğmeler taşmasın
            return kisa / dp;
        }

        void BoyutBak()
        {
            var g = Screen.safeArea; float kl = 0;
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
            if (TouchScreenKeyboard.visible) kl = TouchScreenKeyboard.area.height;
#endif
            if (kl != klavye) { klavye = kl; KlavyeKaydir(); }
            if (Screen.width == sonEn && Screen.height == sonBoy && g == sonGuvenli && Screen.orientation == sonYon || Screen.width <= 0) return; sonYon = Screen.orientation;
            sonEn = Screen.width; sonBoy = Screen.height; sonGuvenli = g; olcek = OlcekBul(sonEn, sonBoy, Screen.dpi);
            foreach (var y in Y.Values) y.c.scaleFactor = olcek; SurukleEsigi();
            Yonetici.Boyut(sonEn / olcek, sonBoy / olcek, (sonBoy - g.yMax) / olcek, (sonEn - g.xMax) / olcek, g.yMin / olcek, g.xMin / olcek, SolCentik(g) / olcek);
        }

        ScreenOrientation sonYon;
        /// <summary>Çentik sol kenardaysa derinliği (piksel). Kesikler bildirilmiyorsa yöne bakılır: LandscapeLeft'te telefonun üstü soldadır.</summary>
        static float SolCentik(Rect g)
        {
            if (g.xMin <= 0f) return 0f; var k = Screen.cutouts; float d = 0f; bool var_ = false; if (k != null) foreach (var r in k) { if (r.width <= 0f || r.height <= 0f) continue; var_ = true; if (r.center.x < Screen.width * .25f) d = Mathf.Max(d, r.xMax); }
            return var_ ? Mathf.Min(d, g.xMin) : Screen.orientation == ScreenOrientation.LandscapeRight ? 0f : g.xMin * .84f;
        }

        /// <summary>Parmak basarken bir iki nokta kayar: varsayılan 10 piksel yoğun ekranda dokunuşu kaydırma sayardı.</summary>
        void SurukleEsigi() { var es = EventSystem.current != null ? EventSystem.current : FindFirstObjectByType<EventSystem>(); if (es != null) es.pixelDragThreshold = Mathf.Max(10, Mathf.RoundToInt(SurukleEsik * olcek)); }
        const float SurukleEsik = 8f; // CSS pikseli

        void Update()
        {
            BoyutBak(); Yonetici.Guncelle(Time.unscaledDeltaTime);
#if SC_INPUT_SYSTEM
            var k = UnityEngine.InputSystem.Keyboard.current; if (k != null && k.escapeKey.wasPressedThisFrame) Yonetici.Geri();
#endif
            float t = Time.unscaledTime;
            foreach (var y in Y.Values) if (y.girisT >= 0) { float o = Mathf.Clamp01((t - y.girisT) / .18f); y.grup.alpha = o; if (o >= 1) y.girisT = -1; }
            for (int i = canlilar.Count - 1; i >= 0; i--) if (!canlilar[i].Canlandir(t)) canlilar.RemoveAt(i);
            for (int i = 0; i < sayaclar.Count; i++) sayaclar[i].Say(t);
            for (int i = uzun.Count - 1; i >= 0; i--) if (uzun[i] == null || !uzun[i].UzunBak()) uzun.RemoveAt(i);
        }

        internal void UzunIzle(DokunusAlani a) { if (!uzun.Contains(a)) uzun.Add(a); }
        internal void CanliEkle(Gorunum g) { if (!canlilar.Contains(g)) canlilar.Add(g); }
        internal void SayacEkle(Gorunum g) { if (!sayaclar.Contains(g)) sayaclar.Add(g); }
        internal void Cikar(Gorunum g) { canlilar.Remove(g); sayaclar.Remove(g); }

        // ---------------------------------------------------------------- ICizici
        public void Uygula(Ekran e, Dugum k)
        {
            if (!Y.TryGetValue(e, out var y))
            {
                y = new Yuzey { e = e, g = new GameObject(e.GetType().Name) }; y.g.transform.SetParent(transform, false); y.c = y.g.AddComponent<Canvas>(); y.c.renderMode = RenderMode.ScreenSpaceOverlay; y.c.vertexColorAlwaysGammaSpace = true; y.c.scaleFactor = olcek;
                y.isin = y.g.AddComponent<GraphicRaycaster>(); y.grup = y.g.AddComponent<CanvasGroup>(); Y[e] = y; Sirala();
                if (e.Giris != Canli.Yok) { y.girisT = Time.unscaledTime; y.grup.alpha = 0; }
            }
            int im = Gorunum.Imza(k); float kay = 0; if (y.kok != null && y.kok.imza != im) { kay = y.kok.Kay; Geri(y.kok); y.kok = null; }
            if (y.kok == null) { y.kok = Al(im); y.kok.rt.SetParent(y.g.transform, false); y.kok.kok = true; y.kok.KayKoy(kay); }
            y.kok.Uygula(this, e, k, 1);
        }
        void Sirala() { var L = Yonetici.Yigin; for (int i = 0; i < L.Count; i++) if (Y.TryGetValue(L[i], out var y)) y.c.sortingOrder = SiraTabani + L[i].Kat * 10 + i; }
        public void Kaldir(Ekran e) { if (!Y.TryGetValue(e, out var y)) return; Y.Remove(e); if (y.kok != null) Geri(y.kok); Destroy(y.g); }
        /// <summary>Örtülen ekran bütünüyle kapanır: yalnız Canvas kapatılırsa içindeki ayrı Canvas'lar (sayaçlar, 3B önizlemeler) kök sayılıp yer değiştirir ve üstte çizilmeyi sürdürür.</summary>
        public void Goster(Ekran e, bool g) { if (Y.TryGetValue(e, out var y)) { if (y.g.activeSelf != g) { y.g.SetActive(g); if (g) e.Yenile(); } Sirala(); } }
        public void OdakBirak() { var es = EventSystem.current; if (es != null && es.currentSelectedGameObject != null && es.currentSelectedGameObject.GetComponent<InputField>() != null) es.SetSelectedGameObject(null); }

        internal Gorunum Al(int imza)
        {
            if (havuz.TryGetValue(imza, out var s) && s.Count > 0) return s.Pop();
            return new Gorunum(this, imza);
        }
        /// <summary>Görseli ve altındakileri havuza verir.</summary>
        internal void Geri(Gorunum g)
        {
            for (int i = 0; i < g.cocuk.Count; i++) Geri(g.cocuk[i]); g.cocuk.Clear(); g.Bosalt();
            if (!havuz.TryGetValue(g.imza, out var s)) havuz[g.imza] = s = new Stack<Gorunum>();
            if (s.Count > 80) { Destroy(g.rt.gameObject); return; }
            g.rt.SetParent(depo, false); s.Push(g);
        }

        // ---------------------------------------------------------------- klavye: odaklı alan görünür kalsın
        void KlavyeKaydir()
        {
            float kay = 0; var es = EventSystem.current; var o = es != null ? es.currentSelectedGameObject : null; Yuzey sahip = null;
            if (klavye > 0 && o != null && o.GetComponent<InputField>() != null)
            {
                var k = new Vector3[4]; ((RectTransform)o.transform).GetWorldCorners(k); foreach (var y in Y.Values) if (y.kok != null && o.transform.IsChildOf(y.g.transform)) { sahip = y; kay = Mathf.Max(0, klavye + 14 * olcek - (k[0].y - y.kok.Kay * olcek)) / olcek; }
            }
            foreach (var y in Y.Values) if (y.kok != null) y.kok.KayKoy(y == sahip ? kay : 0);
        }

        // ---------------------------------------------------------------- IArayuzCihaz
        void IArayuzCihaz.Ses(string ad) => Ses.SesCalar.Cal(ad);
        AudioSource uretilen; AudioClip uretilenKlip;
        public void SesCal(float[] ornek, int hz)
        {
            SesSus(); if (ornek == null || ornek.Length == 0) return; if (uretilen == null) { uretilen = gameObject.AddComponent<AudioSource>(); uretilen.playOnAwake = false; uretilen.spatialBlend = 0; uretilen.bypassReverbZones = true; }
            uretilenKlip = AudioClip.Create("uretilen", ornek.Length, 1, hz, false); uretilenKlip.SetData(ornek, 0); uretilen.clip = uretilenKlip; uretilen.volume = Performans.SesHavuzu.Duzey[(int)Performans.SesGrubu.Arayuz]; uretilen.Play();
        }
        public void SesSus() { if (uretilen != null) uretilen.Stop(); if (uretilenKlip != null) { Destroy(uretilenKlip); uretilenKlip = null; } }
        public void Tik() { Ses.SesCalar.Cal("ui_tik"); if (TitresimAcik) Titresim.Kisa(); }
        public void Titret(int ms) { if (TitresimAcik) Titresim.Kisa(ms); }
        public void PanoYaz(string s) => GUIUtility.systemCopyBuffer = s;
        public string PanoOku() => GUIUtility.systemCopyBuffer ?? "";
        public string Oku(string ad, string yoksa) => PlayerPrefs.GetString("sc_" + ad, yoksa);
        public void Yaz(string ad, string deger) { PlayerPrefs.SetString("sc_" + ad, deger); PlayerPrefs.Save(); }
        public bool InternetVar => Application.internetReachability != NetworkReachability.NotReachable;
    }
}
