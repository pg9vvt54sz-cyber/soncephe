using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Match;
using UnityEngine;

namespace SonCephe.Profile
{
    /// <summary>Maç sonunda yerel oyuncunun sonucunu profile yazar (MatchManager.LocalMatchEnded).</summary>
    public class MatchProfileRecorder : MonoBehaviour
    {
        public string mapName = "Yıkık Şehir";
        MatchManager m_M; bool m_Done;

        void Start()
        {
            m_M = MatchManager.Instance;
            if (m_M != null) m_M.LocalMatchEnded += OnEnded;
        }

        void OnDestroy() { if (m_M != null) m_M.LocalMatchEnded -= OnEnded; }

        void OnEnded(int placement, bool won)
        {
            if (m_Done || m_M == null) return;
            m_Done = true;
            MatchParticipant local = null;
            foreach (var p in m_M.Participants) if (p != null && p.isLocalPlayer) local = p;
            var s = local != null ? local.Stats : null;
            int kills = s != null ? s.kills : 0;
            float dmg = s != null ? s.damageDealt : 0f;
            float surv = s != null ? s.SurvivalSeconds(Time.time) : 0f;
            int xp = MatchRules.ComputeXp(surv, kills, dmg, placement, Mathf.Max(1, m_M.TotalTeams));
            PlayerProfile.Current.RecordMatch(mapName, LobbyChoice.ModeName, placement, kills, dmg, surv, xp, won);
        }
    }
}
