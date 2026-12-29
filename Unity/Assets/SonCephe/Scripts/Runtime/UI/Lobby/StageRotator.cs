using System.Collections;
using System.Collections.Generic;
using SonCephe.Profile;
using SonCephe.UI.Hud;
using SonCephe.UI.Mobile;
using SonCephe.Weapons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SonCephe.UI.Lobby
{
    /// <summary>Lobideki karakteri parmakla/fareyle döndürür; bırakınca yavaşça öne döner.</summary>
    public class StageRotator : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        public Transform target;
        float m_Yaw, m_Vel; bool m_Held; float m_Idle;
        public void OnPointerDown(PointerEventData e) { m_Held = true; }
        public void OnPointerUp(PointerEventData e) { m_Held = false; m_Idle = 0f; }
        public void OnDrag(PointerEventData e) { m_Vel = -e.delta.x * 0.35f; m_Yaw += m_Vel; }
        void Update()
        {
            if (target == null) return;
            if (!m_Held) { m_Yaw += m_Vel; m_Vel = Mathf.Lerp(m_Vel, 0f, Time.deltaTime * 4f); m_Idle += Time.deltaTime; if (m_Idle > 4f) m_Yaw = Mathf.LerpAngle(m_Yaw, 0f, Time.deltaTime * 1.5f); }
            target.localRotation = Quaternion.Euler(0f, m_Yaw, 0f);
        }
    }
}
