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
    /// <summary>Ekranın sağ tarafında kaydırarak etrafa bakma (her parmak ayrı izlenir).</summary>
    public class TouchLookArea : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        readonly HashSet<int> m_Pointers = new HashSet<int>();
        public void OnPointerDown(PointerEventData e) { if (MobileHud.Instance != null && MobileHud.Instance.Editing) { MobileHud.Instance.Select(null); return; } m_Pointers.Add(e.pointerId); }
        public void OnPointerUp(PointerEventData e) => m_Pointers.Remove(e.pointerId);
        public void OnDrag(PointerEventData e) { if (m_Pointers.Contains(e.pointerId)) SCInput.AddVirtualLook(e.delta); }
    }
}
