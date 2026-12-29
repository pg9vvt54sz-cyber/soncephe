using UnityEngine;

namespace SonCephe.UI
{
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
