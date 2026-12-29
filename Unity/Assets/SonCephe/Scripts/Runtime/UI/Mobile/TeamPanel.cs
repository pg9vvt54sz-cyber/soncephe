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
    /// <summary>Sol üst: takım arkadaşları (numara, isim, can barı, durum).</summary>
    public class TeamPanel : MonoBehaviour
    {
        readonly List<(Text name, RectTransform bar)> m_Rows = new List<(Text, RectTransform)>();
        RectTransform m_Root;

        public void Build(RectTransform safe)
        {
            m_Root = (RectTransform)transform;
            m_Root.SetParent(safe, false);
            m_Root.anchorMin = m_Root.anchorMax = new Vector2(0f, 1f); m_Root.pivot = new Vector2(0f, 1f);
            m_Root.anchoredPosition = new Vector2(20f, -20f); m_Root.sizeDelta = new Vector2(320f, 200f);
            for (int i = 0; i < 4; i++)
            {
                var name = UIKit.Txt(m_Root, "Ad" + i, "", 20, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(150f, -18f - i * 46f), new Vector2(300f, 26f), true);
                var bar = UIKit.Bar(m_Root, "Can" + i, new Color(0.9f, 0.9f, 0.9f, 0.9f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(150f, -38f - i * 46f), new Vector2(280f, 6f));
                m_Rows.Add((name, bar));
            }
        }

        float m_T;
        void Update()
        {
            if ((m_T -= Time.unscaledDeltaTime) > 0f) return;
            m_T = 0.2f;
            var mm = MatchManager.Instance;
            MatchParticipant me = null;
            if (mm != null) foreach (var q in mm.Participants) if (q != null && q.isLocalPlayer) me = q;
            int row = 0;
            if (mm != null && me != null)
                foreach (var q in mm.Participants)
                {
                    if (q == null || q.team != me.team || row >= m_Rows.Count) continue;
                    var (name, bar) = m_Rows[row];
                    name.text = (row + 1) + "  " + q.displayName + (q.IsDead ? "  (öldü)" : "");
                    name.color = q.IsDead ? new Color(0.6f, 0.6f, 0.6f) : q == me ? UIKit.Gold : UIKit.TextCol;
                    UIKit.SetBar(bar, q.MaxHealth > 0f ? q.Health / q.MaxHealth : 0f);
                    name.gameObject.SetActive(true); bar.parent.gameObject.SetActive(true);
                    row++;
                }
            for (int i = row; i < m_Rows.Count; i++) { m_Rows[i].name.gameObject.SetActive(false); m_Rows[i].bar.parent.gameObject.SetActive(false); }
        }
    }
}
