using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Match
{
    /// <summary>XP ve skor formülleri (saf, test edilebilir).</summary>
    public static class MatchRules
    {
        /// <summary>Sıralama bonusu: 1. 300, 2. 200, 3. 150, ilk yarı 75, diğerleri 0.</summary>
        public static int PlacementBonus(int placement, int totalTeams)
        {
            if (placement <= 0) return 0;
            if (placement == 1) return 300;
            if (placement == 2) return 200;
            if (placement == 3) return 150;
            return placement <= Mathf.CeilToInt(totalTeams * 0.5f) ? 75 : 0;
        }

        /// <summary>XP = hayatta kalma dakikası × 10 + öldürme × 50 + verilen hasar / 5 + sıralama bonusu.</summary>
        public static int ComputeXp(float survivalSeconds, int kills, float damageDealt, int placement, int totalTeams)
        {
            float xp = Mathf.Max(0f, survivalSeconds) / 60f * 10f + Mathf.Max(0, kills) * 50f + Mathf.Max(0f, damageDealt) / 5f
                       + PlacementBonus(placement, totalTeams);
            return Mathf.RoundToInt(xp);
        }

        /// <summary>Skor = öldürme × 100 + verilen hasar + sıralama bonusu.</summary>
        public static int ComputeScore(int kills, float damageDealt, int placement, int totalTeams)
            => Mathf.RoundToInt(Mathf.Max(0, kills) * 100f + Mathf.Max(0f, damageDealt) + PlacementBonus(placement, totalTeams));

        public static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{s / 60:00}:{s % 60:00}";
        }
    }

    /// <summary>
    /// Takım elenme mantığı (saf). Katılımcılar kimlik + takım no ile kaydolur; ölen geri gelmez.
    /// Bir takımın son üyesi ölünce takım elenir ve sıralaması = elenme anında hâlâ yaşayan takım sayısı + 1.
    /// </summary>
    public class TeamTracker
    {
        readonly Dictionary<int, int> m_TeamOf = new Dictionary<int, int>();
        readonly HashSet<int> m_Dead = new HashSet<int>();
        readonly Dictionary<int, int> m_Placement = new Dictionary<int, int>();   // takım -> sıralama
        bool m_Locked;

        public int TotalTeams { get; private set; }
        public int ParticipantCount => m_TeamOf.Count;
        public int AliveParticipants => m_TeamOf.Count - m_Dead.Count;
        public bool HasWinner => WinnerTeam >= 0;
        public int WinnerTeam { get; private set; } = -1;

        /// <summary>Maç başladıktan sonra gelen kayıtlar yine kabul edilir (geç katılan bot); ölü kimlik yeniden kaydolamaz.</summary>
        public bool Register(int id, int team)
        {
            if (m_TeamOf.ContainsKey(id) || m_Dead.Contains(id)) return false;
            if (!TeamExists(team)) TotalTeams++;
            m_TeamOf[id] = team;
            return true;
        }

        public bool TeamExists(int team)
        {
            foreach (var kv in m_TeamOf) if (kv.Value == team) return true;
            return false;
        }

        public bool IsDead(int id) => m_Dead.Contains(id);
        public int TeamOf(int id) => m_TeamOf.TryGetValue(id, out var t) ? t : -1;

        public bool IsTeamAlive(int team)
        {
            foreach (var kv in m_TeamOf) if (kv.Value == team && !m_Dead.Contains(kv.Key)) return true;
            return false;
        }

        public int AliveTeams
        {
            get
            {
                var set = new HashSet<int>();
                foreach (var kv in m_TeamOf) if (!m_Dead.Contains(kv.Key)) set.Add(kv.Value);
                return set.Count;
            }
        }

        public int PlacementOf(int team) => m_Placement.TryGetValue(team, out var p) ? p : 0;

        /// <summary>Ölümü işler. Takım elendiyse eliminatedTeam ve placement döner; tek takım kaldıysa kazanan belirlenir.</summary>
        public bool MarkDead(int id, out int eliminatedTeam, out int placement)
        {
            eliminatedTeam = -1; placement = 0;
            if (!m_TeamOf.TryGetValue(id, out int team) || m_Dead.Contains(id)) return false;
            m_Dead.Add(id);
            if (!IsTeamAlive(team))
            {
                eliminatedTeam = team;
                placement = AliveTeams + 1;
                m_Placement[team] = placement;
            }
            // Kazanan: en az iki takımın yarıştığı bir maçta tek takım kaldıysa
            if (!HasWinner && TotalTeams >= 2 && AliveTeams == 1)
            {
                foreach (var kv in m_TeamOf)
                    if (!m_Dead.Contains(kv.Key)) { WinnerTeam = kv.Value; break; }
                m_Placement[WinnerTeam] = 1;
            }
            return true;
        }
    }
}
