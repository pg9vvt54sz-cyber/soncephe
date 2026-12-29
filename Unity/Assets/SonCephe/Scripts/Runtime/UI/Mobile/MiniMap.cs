using System;
using System.Collections.Generic;
using SonCephe.AI;
using SonCephe.Cameras;
using SonCephe.Core;
using SonCephe.Match;
using SonCephe.UI.Hud;
using SonCephe.Vehicles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.UI.Mobile
{
    /// <summary>Yuvarlak mini harita (yukarıdan ortografik kamera), pusula, atış yönü işaretleri, takım arkadaşları; dokununca tam ekran harita ve işaret koyma.</summary>
    public class MiniMap : MonoBehaviour, IPointerClickHandler
    {
        static Sprite s_Circle, s_Ring;
        public static Sprite CircleSprite => s_Circle != null ? s_Circle : s_Circle = MakeCircle(false);
        public static Sprite RingSprite => s_Ring != null ? s_Ring : s_Ring = MakeCircle(true);
        public static Vector3? Marker { get; set; }

        Camera m_Cam; RenderTexture m_Rt; RawImage m_Img; Text m_Compass; RectTransform m_Root, m_Dots, m_Full;
        Map.MapInfoAsset m_Info;
        readonly List<Image> m_DotPool = new List<Image>();
        readonly List<AINoise.Noise> m_Noises = new List<AINoise.Noise>();
        const float Size = 260f, Range = 120f;

        static Sprite MakeCircle(bool ring)
        {
            const int n = 128;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                    float a = ring ? Mathf.Clamp01(1f - Mathf.Abs(d - 0.93f) * 25f) : Mathf.Clamp01((1f - d) * 40f);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            t.Apply(false, true);   // bir daha okunmaz: CPU kopyası bırakılır
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        public void Build(RectTransform safe, Map.MapInfoAsset info)
        {
            m_Info = info;
            m_Root = (RectTransform)transform;
            m_Root.SetParent(safe, false);
            m_Root.anchorMin = m_Root.anchorMax = new Vector2(1f, 1f); m_Root.pivot = new Vector2(1f, 1f);
            m_Root.anchoredPosition = new Vector2(-20f, -20f); m_Root.sizeDelta = new Vector2(Size, Size);
            var mask = gameObject.AddComponent<Image>(); mask.sprite = CircleSprite; mask.color = Color.white;
            gameObject.AddComponent<Mask>().showMaskGraphic = false;
            m_Rt = new RenderTexture(256, 256, 16) { name = "MiniHarita" };
            m_Img = UIKit.Stretch(m_Root, "Goruntu").gameObject.AddComponent<RawImage>();
            m_Img.texture = m_Rt; m_Img.raycastTarget = true;
            m_Dots = UIKit.Stretch(m_Root, "Isaretler");
            var frame = UIKit.Img(safe, "MiniCerceve", UIKit.Gold, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f - Size / 2f, -20f - Size / 2f), new Vector2(Size + 8f, Size + 8f));
            frame.sprite = RingSprite;
            m_Compass = UIKit.Txt(safe, "Pusula", "", 22, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f - Size / 2f, -Size - 40f), new Vector2(Size, 30f), true);

            var cg = new GameObject("MiniHaritaKamerasi");
            cg.transform.SetParent(transform, false);
            m_Cam = cg.AddComponent<Camera>();
            m_Cam.orthographic = true; m_Cam.orthographicSize = Range; m_Cam.targetTexture = m_Rt;
            m_Cam.clearFlags = CameraClearFlags.SolidColor; m_Cam.backgroundColor = new Color(0.12f, 0.13f, 0.12f);
            m_Cam.farClipPlane = 400f; m_Cam.useOcclusionCulling = false;
            m_Cam.cullingMask = Core.SCLayers.EnvironmentMask;
            // yukarıdan küçük görüntüde gölge, son işleme ve derinlik kopyası görünmez; mobilde ikinci kameranın yükü azalır
            if (Performance.PerfState.Mobile) Performance.UrpAccess.StripCamera(m_Cam);

            m_Full = UIKit.Stretch(safe, "TamHarita");
            var bg = m_Full.gameObject.AddComponent<Image>(); bg.color = new Color(0f, 0f, 0f, 0.85f);
            var fullImg = UIKit.Rect(m_Full, "Harita", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 900f)).gameObject.AddComponent<RawImage>();
            fullImg.texture = info != null && info.mapTexture != null ? (Texture)info.mapTexture : m_Rt;
            fullImg.gameObject.AddComponent<FullMapClick>().Init(this, info);
            UIKit.Btn(m_Full, "Kapat", "KAPAT", () => m_Full.gameObject.SetActive(false), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-110f, -50f), new Vector2(160f, 56f), true);
            UIKit.Btn(m_Full, "IsaretSil", "İŞARETİ SİL", () => Marker = null, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-110f, -120f), new Vector2(200f, 56f));
            UIKit.Txt(m_Full, "Ipucu", "Haritaya dokunarak işaret koyun", 22, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(600f, 30f));
            m_Full.gameObject.SetActive(false);
        }

        public void OnPointerClick(PointerEventData e) { if (MobileHud.Instance == null || !MobileHud.Instance.Editing) m_Full.gameObject.SetActive(true); }

        void OnDestroy() { if (m_Rt != null) m_Rt.Release(); }

        int m_Frame, m_cYaw = int.MinValue;
        float m_NextShot, m_ShotYaw; Vector3 m_ShotPos; bool m_Static;
        const float Margin = 1.08f;   // seyrek çizimde kaydırma payı: çember kenarında boşluk görünmesin

        /// <summary>
        /// Harita görüntüsü. Masaüstünde önceki gibi 3 karede bir çizilir. Mobilde saniyede PerfState.MinimapHz kez çizilir;
        /// aradaki karelerde son görüntü kaydırılıp döndürülür, böylece seyrek çizim gözle fark edilmez.
        /// Profilde açılırsa (minimapTextureUpToLevel) kamera hiç kullanılmaz, hazır harita görselinin ilgili parçası gösterilir.
        /// </summary>
        void UpdateImage(Vector3 p, float yaw)
        {
            bool still = Performance.PerfState.Mobile && Performance.PerfState.MinimapTexture && m_Info != null && m_Info.mapTexture != null;
            if (still != m_Static)
            {
                m_Static = still; m_Img.texture = still ? (Texture)m_Info.mapTexture : m_Rt;
                m_Img.uvRect = new Rect(0f, 0f, 1f, 1f); m_NextShot = 0f;
            }
            var rt = m_Img.rectTransform;
            if (still)
            {
                m_Cam.enabled = false;
                float w = Mathf.Max(1f, m_Info.worldSize), s = Range * 2f * 1.42f / w;   // dönünce köşeler boş kalmasın: köşegen kadar geniş parça
                m_Img.uvRect = new Rect(p.x / w - s * 0.5f, p.z / w - s * 0.5f, s, s);
                rt.localScale = Vector3.one * 1.42f; rt.anchoredPosition = Vector2.zero; rt.localRotation = Quaternion.Euler(0f, 0f, yaw);
                return;
            }
            float hz = Performance.PerfState.MinimapHz;
            if (!Performance.PerfState.Mobile || hz <= 0f)
            {
                m_Cam.enabled = (m_Frame++ % 3) == 0;
                m_Cam.transform.SetPositionAndRotation(new Vector3(p.x, p.y + 150f, p.z), Quaternion.Euler(90f, yaw, 0f));
                return;
            }
            bool shoot = Time.unscaledTime >= m_NextShot || (p - m_ShotPos).sqrMagnitude > 12f * 12f;
            m_Cam.enabled = shoot;
            if (shoot)
            {
                m_NextShot = Time.unscaledTime + 1f / hz;
                m_ShotPos = p; m_ShotYaw = yaw;
                m_Cam.orthographicSize = Range * Margin; rt.localScale = Vector3.one * Margin;
                m_Cam.transform.SetPositionAndRotation(new Vector3(p.x, p.y + 150f, p.z), Quaternion.Euler(90f, yaw, 0f));
            }
            Vector3 d = Quaternion.Euler(0f, -yaw, 0f) * (m_ShotPos - p);
            rt.anchoredPosition = new Vector2(d.x, d.z) / Range * (Size * 0.5f);
            rt.localRotation = Quaternion.Euler(0f, 0f, yaw - m_ShotYaw);
        }

        void LateUpdate()
        {
            var view = Camera.main;
            if (view == null || m_Cam == null) return;
            float yaw = view.transform.eulerAngles.y;
            Vector3 p = view.transform.position;
            UpdateImage(p, yaw);
            if (UIKit.Changed(ref m_cYaw, Mathf.RoundToInt(Mathf.Repeat(yaw, 360f)))) m_Compass.text = CompassText(yaw);

            int used = 0;
            var mm = MatchManager.Instance;
            MatchParticipant me = null;
            if (mm != null) foreach (var q in mm.Participants) if (q != null && q.isLocalPlayer) me = q;
            if (mm != null && me != null)
                foreach (var q in mm.Participants)
                    if (q != null && q != me && q.team == me.team && !q.IsDead) Dot(ref used, q.transform.position, p, yaw, new Color(0.3f, 0.8f, 1f), 14f);
            AINoise.Recent(2.5f, m_Noises);
            foreach (var n in m_Noises)
                if (n.source != null && (me == null || n.source != me.gameObject) && n.radius >= 100f && (n.position - p).sqrMagnitude < 250f * 250f)
                    Dot(ref used, n.position, p, yaw, new Color(1f, 0.25f, 0.2f), 12f, true);
            if (Marker.HasValue) Dot(ref used, Marker.Value, p, yaw, UIKit.Gold, 18f, true);
            Dot(ref used, p, p, yaw, Color.white, 16f);
            for (int i = used; i < m_DotPool.Count; i++) m_DotPool[i].enabled = false;
        }

        void Dot(ref int used, Vector3 world, Vector3 center, float yaw, Color c, float size, bool clampToEdge = false)
        {
            Vector3 d = Quaternion.Euler(0f, -yaw, 0f) * (world - center);
            Vector2 uv = new Vector2(d.x, d.z) / Range * (Size * 0.5f);
            if (uv.magnitude > Size * 0.47f) { if (!clampToEdge) return; uv = uv.normalized * Size * 0.47f; }
            if (used >= m_DotPool.Count)
            {
                var img = UIKit.Img(m_Dots, "Nokta", c, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
                img.sprite = CircleSprite; m_DotPool.Add(img);
            }
            var im = m_DotPool[used++];
            im.enabled = true; im.color = c; im.rectTransform.sizeDelta = new Vector2(size, size); im.rectTransform.anchoredPosition = uv;
        }

        static readonly string[] s_Yon = { "K", "KD", "D", "GD", "G", "GB", "B", "KB" };
        /// <summary>Yön adı (saf): 0 K, 90 D, 180 G, 270 B.</summary>
        public static string CompassText(float yaw)
        {
            var names = s_Yon;
            int i = Mathf.RoundToInt(Mathf.Repeat(yaw, 360f) / 45f) % 8;
            return names[i] + "  " + Mathf.RoundToInt(Mathf.Repeat(yaw, 360f)) + "°";
        }

        public void PlaceMarkerUV(Vector2 uv)
        {
            float size = m_Info != null ? m_Info.worldSize : 2048f;
            Marker = new Vector3(uv.x * size, 0f, uv.y * size);
        }
    }
}
