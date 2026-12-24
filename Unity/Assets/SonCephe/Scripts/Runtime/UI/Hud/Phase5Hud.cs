using SonCephe.AI;
using SonCephe.World;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.UI.Hud
{
    /// <summary>Aşama 5 göstergeleri: füze uyarısı, saat ve hava durumu, el feneri butonu (mobil), kalan terörist sayısı.</summary>
    public class Phase5Hud : MonoBehaviour
    {
        public BotDirector bots;
        Text m_Warning, m_Clock;
        Button m_Light;
        Vector3 m_MissileTarget; float m_MissileUntil, m_Slow;
        int m_cWarn = int.MinValue, m_cMinute = int.MinValue, m_cWeather = int.MinValue, m_cEnemies = int.MinValue;

        void Awake()
        {
            var canvasGo = new GameObject("Asama5HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 40;
            var sc = canvasGo.GetComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920f, 1080f); sc.matchWidthOrHeight = 1f;
            var safe = new GameObject("GuvenliAlan", typeof(RectTransform));
            safe.transform.SetParent(canvasGo.transform, false);
            var srt = (RectTransform)safe.transform; srt.anchorMin = Vector2.zero; srt.anchorMax = Vector2.one; srt.offsetMin = srt.offsetMax = Vector2.zero;
            var sa = Screen.safeArea;
            srt.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            srt.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);

            m_Warning = MakeText(srt, "FuzeUyarisi", new Vector2(0.5f, 0.72f), new Vector2(900f, 70f), 40, new Color(1f, 0.25f, 0.2f));
            m_Clock = MakeText(srt, "SaatHava", new Vector2(0.5f, 0.97f), new Vector2(520f, 36f), 22, new Color(0.95f, 0.85f, 0.55f));
            m_Light = MakeButton(srt, "ElFeneriButonu", new Vector2(0.06f, 0.5f), "FENER");
            m_Light.onClick.AddListener(() => { if (Flashlight.Local != null) Flashlight.Local.Toggle(); });
            MissileStrike.Warned += OnWarned;
        }

        void OnDestroy() { MissileStrike.Warned -= OnWarned; }

        void OnWarned(Vector3 p, float t) { m_MissileTarget = p; m_MissileUntil = Time.time + t; }

        void Update()
        {
            bool inDanger = false;
            var cam = Camera.main;
            if (Time.time < m_MissileUntil && cam != null) inDanger = MissileStrike.IsInside(cam.transform.position, m_MissileTarget);
            // -1: uyarı yok, 0: genel uyarı, >0: tehlikede (kalan saniye)
            int warn = inDanger ? Mathf.Max(1, Mathf.CeilToInt(m_MissileUntil - Time.time)) : Time.time < m_MissileUntil ? 0 : -1;
            if (UIKit.Changed(ref m_cWarn, warn))
                m_Warning.text = warn > 0 ? "FÜZE SALDIRISI! KIRMIZI ALANDAN UZAKLAŞ (" + warn + ")" : warn == 0 ? "Füze saldırısı uyarısı" : "";

            // saat, hava, kalan terörist: saniyede dört kez denetlenir, yalnızca değişince yazılır
            m_Slow -= Time.unscaledDeltaTime;
            if (m_Slow > 0f) return;
            m_Slow = 0.25f;
            var dn = DayNightCycle.Instance; var w = WeatherSystem.Instance;
            bool minute = UIKit.Changed(ref m_cMinute, dn != null ? Mathf.FloorToInt(dn.hour * 60f) : -1);
            bool weatherCh = UIKit.Changed(ref m_cWeather, w != null ? (int)w.current : -1);
            bool enemiesCh = UIKit.Changed(ref m_cEnemies, bots != null ? bots.AliveCount : -1);
            bool light = Flashlight.Local != null;
            if (m_Light.gameObject.activeSelf != light) m_Light.gameObject.SetActive(light);
            if (!minute && !weatherCh && !enemiesCh) return;
            string clock = dn != null ? string.Format("{0:00}:{1:00}", Mathf.FloorToInt(dn.hour), Mathf.FloorToInt(dn.hour % 1f * 60f)) : "";
            string weather = w != null ? WeatherName(w.current) : "";
            string enemies = bots != null ? "  ·  Terörist: " + m_cEnemies : "";
            m_Clock.text = clock + (weather.Length > 0 ? "  ·  " + weather : "") + enemies;
        }

        public static string WeatherName(WeatherKind k) => k switch
        {
            WeatherKind.Bulutlu => "Bulutlu", WeatherKind.Yagmur => "Yağmurlu", WeatherKind.Sis => "Sisli", WeatherKind.Firtina => "Fırtınalı", _ => "Açık"
        };

        static Text MakeText(RectTransform parent, string name, Vector2 anchor, Vector2 size, int fontSize, Color c)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = anchor; rt.sizeDelta = size;
            var t = go.GetComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize; t.alignment = TextAnchor.MiddleCenter; t.color = c; t.fontStyle = FontStyle.Bold; t.raycastTarget = false;
            go.GetComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.8f);
            return t;
        }

        static Button MakeButton(RectTransform parent, string name, Vector2 anchor, string label)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform; rt.anchorMin = rt.anchorMax = anchor; rt.sizeDelta = new Vector2(110f, 110f);
            go.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.1f, 0.55f);
            var txt = MakeText(rt, "Yazi", new Vector2(0.5f, 0.5f), new Vector2(110f, 110f), 22, new Color(0.95f, 0.8f, 0.35f));
            txt.text = label;
            return go.GetComponent<Button>();
        }
    }
}
