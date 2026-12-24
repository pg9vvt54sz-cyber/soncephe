using System;
using System.Collections.Generic;
using SonCephe.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.Match
{
    /// <summary>
    /// Maç yöneticisi (sahnede tek). Yalnızca gerçekten kaydolan katılımcıları sayar; sahte oyuncu üretmez.
    /// Takım elenmesi, kazanan takım, istatistikler, XP ve yerel oyuncunun ölüm/maç sonu akışı buradadır.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class MatchManager : MonoBehaviour
    {
        public static MatchManager Instance { get; private set; }
        static readonly List<MatchParticipant> s_Pending = new List<MatchParticipant>();

        [Tooltip("Lobiye dön: bu ad derleme listesinde varsa yüklenir, yoksa derleme listesindeki ilk sahne")]
        public string lobbySceneName = "Lobi";

        public readonly List<MatchParticipant> Participants = new List<MatchParticipant>();
        public TeamTracker Teams { get; } = new TeamTracker();
        public float StartTime { get; private set; }
        public bool Ended { get; private set; }
        public MatchParticipant LocalPlayer { get; private set; }

        /// <summary>Katılımcı öldü (katılımcı, öldüren veya null).</summary>
        public event Action<MatchParticipant, MatchParticipant> ParticipantDied;
        /// <summary>Takım elendi (takım, sıralama).</summary>
        public event Action<int, int> TeamEliminated;
        /// <summary>Yerel oyuncu öldü.</summary>
        public event Action<MatchParticipant> LocalPlayerDied;
        /// <summary>Yerel oyuncunun takımı için maç bitti (sıralama, kazandı mı).</summary>
        public event Action<int, bool> LocalMatchEnded;

        int m_NextId;

        public static void PendingRegister(MatchParticipant p) { if (!s_Pending.Contains(p)) s_Pending.Add(p); }

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            StartTime = Time.time;
            CombatEvents.Damaged += OnDamaged;
            CombatEvents.Killed += OnKilled;
            foreach (var p in s_Pending) if (p != null) Register(p);
            s_Pending.Clear();
        }

        void OnDestroy()
        {
            CombatEvents.Damaged -= OnDamaged;
            CombatEvents.Killed -= OnKilled;
            if (Instance == this) Instance = null;
        }

        public void Register(MatchParticipant p)
        {
            if (p == null || Participants.Contains(p) || Ended) return;
            if (p.Id >= 0 && Teams.IsDead(p.Id)) return;   // ölü katılımcı yeniden doğamaz
            p.Id = m_NextId++;
            p.Stats = new MatchStats { joinTime = Time.time };
            Teams.Register(p.Id, p.team);
            Participants.Add(p);
            if (p.isLocalPlayer) LocalPlayer = p;
        }

        public int AliveCount => Teams.AliveParticipants;
        public int AliveTeams => Teams.AliveTeams;
        public int TotalTeams => Teams.TotalTeams;

        public MatchParticipant Find(GameObject go)
        {
            if (go == null) return null;
            return go.GetComponentInParent<MatchParticipant>();
        }

        public List<MatchParticipant> AliveTeammates(MatchParticipant of)
        {
            var list = new List<MatchParticipant>();
            foreach (var p in Participants)
                if (p != null && p != of && p.team == of.team && !p.IsDead) list.Add(p);
            return list;
        }

        public List<MatchParticipant> TeamMembers(int team)
        {
            var list = new List<MatchParticipant>();
            foreach (var p in Participants) if (p != null && p.team == team) list.Add(p);
            return list;
        }

        void OnDamaged(GameObject victim, DamageInfo d, float applied)
        {
            if (applied <= 0f) return;
            var v = Find(victim);
            var a = Find(d.instigator);
            if (v != null && v.Stats != null) v.Stats.damageTaken += applied;
            if (a != null && a.Stats != null && a != v && (v == null || v.team != a.team)) a.Stats.damageDealt += applied;
        }

        void OnKilled(GameObject victim, DamageInfo d)
        {
            var v = Find(victim);
            if (v == null || v.Stats == null || v.IsDead) return;
            var a = Find(d.instigator);
            v.Stats.deathTime = Time.time;
            v.Stats.killedWith = d.weaponId;
            if (a != null && a != v)
            {
                v.Stats.knockedBy = a.Id;
                if (a.team != v.team) a.Stats.kills++;
            }
            Teams.MarkDead(v.Id, out int elimTeam, out int placement);
            ParticipantDied?.Invoke(v, a);
            if (v == LocalPlayer) LocalPlayerDied?.Invoke(v);
            if (elimTeam >= 0)
            {
                foreach (var m in TeamMembers(elimTeam)) m.Stats.placement = placement;
                TeamEliminated?.Invoke(elimTeam, placement);
                if (LocalPlayer != null && elimTeam == LocalPlayer.team) EndForLocal(placement, false);
            }
            if (Teams.HasWinner)
            {
                foreach (var m in TeamMembers(Teams.WinnerTeam)) m.Stats.placement = 1;
                if (LocalPlayer != null && Teams.WinnerTeam == LocalPlayer.team) EndForLocal(1, true);
                Ended = true;
            }
        }

        void EndForLocal(int placement, bool won)
        {
            LocalMatchEnded?.Invoke(placement, won);
        }

        public int XpFor(MatchParticipant p)
        {
            if (p == null || p.Stats == null) return 0;
            return MatchRules.ComputeXp(p.Stats.SurvivalSeconds(Time.time), p.Stats.kills, p.Stats.damageDealt, p.Stats.placement, TotalTeams);
        }

        public int ScoreFor(MatchParticipant p)
        {
            if (p == null || p.Stats == null) return 0;
            return MatchRules.ComputeScore(p.Stats.kills, p.Stats.damageDealt, p.Stats.placement, TotalTeams);
        }

        /// <summary>Lobiye dön: lobi sahnesi derleme listesindeyse onu, değilse derleme listesindeki ilk sahneyi yükler.</summary>
        public void ReturnToLobby()
        {
            Time.timeScale = 1f;
            int idx = -1;
            for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string path = SceneUtility.GetScenePathByBuildIndex(i);
                if (System.IO.Path.GetFileNameWithoutExtension(path) == lobbySceneName) { idx = i; break; }
            }
            Performance.MobilePerformanceManager.LoadingScreen();
            SceneManager.LoadScene(idx >= 0 ? idx : 0);
        }
    }
}
