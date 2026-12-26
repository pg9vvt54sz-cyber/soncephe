using UnityEngine;

namespace AliCharacter
{
    [RequireComponent(typeof(AliPlane))]
    public class AliPlaneAudio : MonoBehaviour
    {
        AliPlane m_P; AudioSource m_Loop; void Awake() => m_P = GetComponent<AliPlane>();
        void Update() { if (AliSfx.Bank == null) return; if (m_Loop == null) m_Loop = AliSfx.Source(AliSound.Plane, transform); AliSfx.Fade(m_Loop, AliSound.Plane, m_P.Flying ? 1f : 0f, 1f, Time.deltaTime, 1.2f); }
    }
}
