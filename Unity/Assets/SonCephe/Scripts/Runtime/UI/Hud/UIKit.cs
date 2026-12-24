using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonCephe.UI
{
    /// <summary>Kodla uGUI kurmak için küçük araç takımı (Son Cephe renkleri: koyu metalik + altın sarısı).</summary>
    public static class UIKit
    {
        public static readonly Color Dark = new Color(0.07f, 0.08f, 0.09f, 0.86f);
        public static readonly Color Dark2 = new Color(0.13f, 0.14f, 0.15f, 0.92f);
        public static readonly Color Gold = new Color(0.96f, 0.76f, 0.26f, 1f);
        public static readonly Color TextCol = new Color(0.93f, 0.92f, 0.88f, 1f);
        public static readonly Color Red = new Color(0.86f, 0.18f, 0.14f, 1f);

        static Font s_Font;
        static Sprite s_White;

        public static Font Font
        {
            get
            {
                if (s_Font != null) return s_Font;
                try { s_Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch (Exception) { }
                if (s_Font == null) { try { s_Font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch (Exception) { } }
                return s_Font;
            }
        }

        public static Sprite White
        {
            get
            {
                if (s_White != null) return s_White;
                var t = Texture2D.whiteTexture;
                s_White = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
                return s_White;
            }
        }

        /// <summary>Ekran kaplamalı Canvas + güvenli alana oturan kök döner.</summary>
        public static RectTransform Canvas(string name, int sortOrder, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = sortOrder;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1920f, 1080f);
            sc.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            sc.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            var safe = Rect(go.transform, "GuvenliAlan", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            return safe;
        }

        public static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static RectTransform Stretch(Transform parent, string name)
            => Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        public static Image Img(Transform parent, string name, Color c, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, bool raycast = false)
        {
            var rt = Rect(parent, name, anchorMin, anchorMax, pos, size);
            var im = rt.gameObject.AddComponent<Image>();
            im.sprite = White;
            im.color = c;
            im.raycastTarget = raycast;
            return im;
        }

        public static Text Txt(Transform parent, string name, string text, int size, TextAnchor align, Color c,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 sizeDelta, bool bold = false)
        {
            var rt = Rect(parent, name, anchorMin, anchorMax, pos, sizeDelta);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = c;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var sh = rt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.7f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);
            return t;
        }

        public static Button Btn(Transform parent, string name, string label, UnityAction onClick, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, bool primary = false)
        {
            var bg = Img(parent, name, primary ? Gold : Dark2, anchorMin, anchorMax, pos, size, true);
            var border = Img(bg.transform, "Kenar", Gold, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(3f, 0f), new Vector2(6f, 0f));
            border.raycastTarget = false;
            var b = bg.gameObject.AddComponent<Button>();
            b.targetGraphic = bg;
            if (onClick != null) b.onClick.AddListener(onClick);
            Txt(bg.transform, "Yazi", label, 30, TextAnchor.MiddleCenter, primary ? new Color(0.1f, 0.08f, 0.04f) : TextCol,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            return b;
        }

        /// <summary>Yatay çubuk: arka plan + doluluk. SetBar ile 0..1 ayarlanır.</summary>
        public static RectTransform Bar(Transform parent, string name, Color fill, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
        {
            var bg = Img(parent, name, new Color(0f, 0f, 0f, 0.55f), anchorMin, anchorMax, pos, size);
            var f = Img(bg.transform, "Dolu", fill, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var rt = f.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(2f, 2f); rt.offsetMax = new Vector2(-2f, -2f);
            return rt;
        }

        public static void SetBar(RectTransform fill, float v)
        {
            if (fill == null) return;
            v = Mathf.Clamp01(v);
            if (Mathf.Abs(fill.anchorMax.x - v) > 0.0005f || (v <= 0f && fill.anchorMax.x > 0f)) fill.anchorMax = new Vector2(v, 1f);   // değişmeyen çubuk Canvas'ı kirletmesin
        }

        /// <summary>
        /// Gösterge yazıları için: değer değiştiyse saklar ve true döner. Yazı yalnızca o zaman kurulur;
        /// aynı sayı için her karede yeni metin ayrılıp çöp üretilmez.
        /// </summary>
        public static bool Changed(ref int cache, int v) { if (cache == v) return false; cache = v; return true; }
        public static bool Changed(ref string cache, string v) { if (ReferenceEquals(cache, v) || string.Equals(cache, v)) return false; cache = v; return true; }

        public static Texture2D Vignette(Color c, int size = 128)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "SC_Vinyet" };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
                    float d = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) * 0.6f + new Vector2(dx, dy).magnitude * 0.4f;
                    float a = Mathf.Clamp01((d - 0.55f) / 0.45f); a *= a;
                    px[y * size + x] = new Color(c.r, c.g, c.b, a * c.a);
                }
            t.SetPixels32(px); t.Apply(false, true);
            return t;
        }

        public static Sprite Arrow()
        {
            const int W = 64, H = 64;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "SC_HasarOku" };
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    // yukarıyı gösteren kalın yay biçimli ok
                    float u = (x + 0.5f) / W - 0.5f, v = (y + 0.5f) / H;
                    float halfW = 0.5f * (1f - v);
                    float a = Mathf.Abs(u) < halfW && v > 0.15f ? 1f : 0f;
                    a *= Mathf.Clamp01((halfW - Mathf.Abs(u)) * 20f);
                    px[y * W + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels32(px); t.Apply(false, true);
            return Sprite.Create(t, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f));
        }

        /// <summary>Menü açıkken imleci serbest bırak ve oyun girişini kapat.</summary>
        public static void SetMenuMode(bool menu)
        {
            SonCephe.Core.SCInput.BlockGameplay = menu;
            SonCephe.Core.SCInput.CursorLookEnabled = !menu;
            Cursor.lockState = menu ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = menu;
        }
    }

    /// <summary>RectTransform'u Screen.safeArea'ya (çentik, yuvarlak köşe) oturtur.</summary>
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : MonoBehaviour
    {
        Rect m_Last;
        Vector2Int m_LastScreen;

        void OnEnable() => Apply();
        void Update() { if (Screen.safeArea != m_Last || m_LastScreen.x != Screen.width || m_LastScreen.y != Screen.height) Apply(); }

        void Apply()
        {
            var r = Screen.safeArea;
            m_Last = r; m_LastScreen = new Vector2Int(Screen.width, Screen.height);
            if (Screen.width <= 0 || Screen.height <= 0) return;
            var rt = (RectTransform)transform;
            rt.anchorMin = new Vector2(r.xMin / Screen.width, r.yMin / Screen.height);
            rt.anchorMax = new Vector2(r.xMax / Screen.width, r.yMax / Screen.height);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
