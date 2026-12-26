using UnityEngine;

namespace AliCharacter
{
    /// <summary>Kamera su altındayken mavi sis ve boğuk ses.</summary>
    [RequireComponent(typeof(Camera))]
    public class AliUnderwaterFx : MonoBehaviour
    {
        public Color fog = new Color(0.05f, 0.27f, 0.34f); public float density = 0.075f, cutoff = 650f; AudioLowPassFilter m_Low; bool m_On, m_Fog; Color m_Color; FogMode m_Mode; float m_Density;
        void Awake() { if (GetComponent<AudioListener>() != null) { m_Low = GetComponent<AudioLowPassFilter>() ?? gameObject.AddComponent<AudioLowPassFilter>(); m_Low.cutoffFrequency = cutoff; m_Low.enabled = false; } }
        void LateUpdate() { bool on = AliWaterVolume.Find(transform.position, out float s) && transform.position.y < s; if (on != m_On) Set(on); }
        void OnDisable() { if (m_On) Set(false); }
        void Set(bool on)
        {
            m_On = on; if (m_Low != null) m_Low.enabled = on; if (on) { m_Fog = RenderSettings.fog; m_Color = RenderSettings.fogColor; m_Mode = RenderSettings.fogMode; m_Density = RenderSettings.fogDensity; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared; RenderSettings.fogColor = fog; RenderSettings.fogDensity = density; } else { RenderSettings.fog = m_Fog; RenderSettings.fogColor = m_Color; RenderSettings.fogMode = m_Mode; RenderSettings.fogDensity = m_Density; }
        }
    }
}
