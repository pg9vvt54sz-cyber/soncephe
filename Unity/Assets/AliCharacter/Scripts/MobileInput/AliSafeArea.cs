using UnityEngine;

namespace AliCharacter
{
    /// <summary>Çentik ve yuvarlak köşelerden uzak durur; ekran dönünce yenilenir.</summary>
    [RequireComponent(typeof(RectTransform))]
    public class AliSafeArea : MonoBehaviour
    {
        Rect m_Last; Vector2Int m_Size;
        void OnEnable() => Apply();
        void Update() { if (Screen.safeArea != m_Last || m_Size.x != Screen.width || m_Size.y != Screen.height) Apply(); }
        void Apply()
        {
            m_Last = Screen.safeArea; m_Size = new Vector2Int(Screen.width, Screen.height); if (m_Size.x <= 0 || m_Size.y <= 0) return;
            var r = (RectTransform)transform; r.anchorMin = new Vector2(m_Last.xMin / m_Size.x, m_Last.yMin / m_Size.y); r.anchorMax = new Vector2(m_Last.xMax / m_Size.x, m_Last.yMax / m_Size.y); r.offsetMin = r.offsetMax = Vector2.zero;
        }
    }
}
