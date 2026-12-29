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
    /// <summary>Tam ekran haritaya dokununca işaret koyar.</summary>
    public class FullMapClick : MonoBehaviour, IPointerClickHandler
    {
        MiniMap m_Map; Map.MapInfoAsset m_Info;
        public void Init(MiniMap m, Map.MapInfoAsset info) { m_Map = m; m_Info = info; }
        public void OnPointerClick(PointerEventData e)
        {
            if (m_Info == null || m_Info.mapTexture == null) return;   // harita görseli yoksa koordinat bilinemez
            var rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var lp)) return;
            Vector2 uv = Rect.PointToNormalized(rt.rect, lp);
            m_Map.PlaceMarkerUV(uv);
        }
    }
}
