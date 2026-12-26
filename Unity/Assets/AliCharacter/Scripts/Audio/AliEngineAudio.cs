using UnityEngine;

namespace AliCharacter
{
    /// <summary>Araç: marş, devire göre motor, lastik kayması. Sürücü inince motor susar.</summary>
    [RequireComponent(typeof(AliVehicle))]
    public class AliEngineAudio : MonoBehaviour
    {
        AliVehicle m_V; AudioSource m_Loop; float m_Wait, m_Skid; bool m_On;
        void Awake() => m_V = GetComponent<AliVehicle>();
        void Update()
        {
            if (AliSfx.Bank == null) return; if (m_Loop == null) m_Loop = AliSfx.Source(AliSound.Engine, transform); float dt = Time.deltaTime; var d = m_V.Driver; bool on = d != null && !d.Free && !d.occupant.Busy; if (d == null || d.Free) on = false; else if (m_On) on = true;        // koltuk değişirken kesilmez
            if (on != m_On) { m_On = on; if (on) { AliSfx.Play(AliSound.Engine_Start, transform.position); m_Wait = 0.9f; } } m_Wait -= dt; float v = Mathf.Abs(m_V.Speed), gear = v < 7f ? v / 7f : v < 15f ? 0.35f + (v - 7f) / 8f * 0.65f : 0.5f + (v - 15f) / 14f * 0.5f, load = Mathf.Abs(m_V.Throttle);      // üç vitesli duyum
            AliSfx.Fade(m_Loop, AliSound.Engine, on && m_Wait <= 0f ? 0.55f + 0.45f * load : 0f, 0.8f + gear * 0.75f + load * 0.12f, dt, 2.5f);
            m_Skid -= dt; if (m_Skid > 0f || v < 5f) return; foreach (var w in m_V.wheels) if (w.collider != null && w.collider.GetGroundHit(out WheelHit h) && Mathf.Abs(h.sidewaysSlip) > 0.42f) { m_Skid = 1.1f; AliSfx.Play(AliSound.Skid, h.point, Mathf.Clamp01(v / 14f)); break; }
        }
    }
}
