using System.Collections.Generic;
using SonCephe.Cameras;
using SonCephe.Combat;
using SonCephe.Player;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Match
{
    /// <summary>
    /// Yerel oyuncu ölünce: girişi kapatır, kamerayı yaşayan takım arkadaşına bağlar (CameraRig.Bind).
    /// Sonraki / önceki takım arkadaşı; izlenen kişinin canı ve silahı gerçek zamanlı okunur.
    /// </summary>
    public class SpectatorController : MonoBehaviour
    {
        public CameraRig rig;
        public MatchParticipant Target { get; private set; }
        public bool Active { get; private set; }

        public string TargetName => Target != null ? Target.displayName : "";
        public float TargetHealth => Target != null ? Target.Health : 0f;
        public float TargetMaxHealth => Target != null ? Target.MaxHealth : 100f;
        public string TargetWeapon
        {
            get
            {
                if (Target == null) return "";
                var w = Target.GetComponent<WeaponHolder>();
                return w != null && w.CurrentWeapon != null ? w.CurrentWeapon.displayName : "Silahsız";
            }
        }

        MatchManager m_Match;

        void Start()
        {
            m_Match = MatchManager.Instance;
            if (rig == null) rig = FindFirstObjectByType<CameraRig>();
            if (m_Match != null) { m_Match.LocalPlayerDied += OnLocalDied; m_Match.ParticipantDied += OnSomeoneDied; }
        }

        void OnDestroy()
        {
            if (m_Match != null) { m_Match.LocalPlayerDied -= OnLocalDied; m_Match.ParticipantDied -= OnSomeoneDied; }
        }

        void OnLocalDied(MatchParticipant me)
        {
            var pc = me.GetComponent<PlayerController>();
            if (pc != null) pc.enabled = false;
        }

        void OnSomeoneDied(MatchParticipant p, MatchParticipant killer)
        {
            if (Active && p == Target)
            {
                if (!Next()) Stop();
            }
        }

        List<MatchParticipant> Candidates()
        {
            var me = m_Match != null ? m_Match.LocalPlayer : null;
            return me != null ? m_Match.AliveTeammates(me) : new List<MatchParticipant>();
        }

        public bool HasCandidates => Candidates().Count > 0;

        /// <summary>Takım arkadaşını izlemeye başla. İzlenecek kimse yoksa false.</summary>
        public bool Begin()
        {
            var c = Candidates();
            if (c.Count == 0 || rig == null) return false;
            Active = true;
            SetTarget(c[0]);
            return true;
        }

        public bool Next() => Step(+1);
        public bool Previous() => Step(-1);

        bool Step(int dir)
        {
            var c = Candidates();
            if (c.Count == 0 || rig == null) return false;
            if (!Active) return Begin();
            int i = Target != null ? c.IndexOf(Target) : -1;
            i = i < 0 ? 0 : ((i + dir) % c.Count + c.Count) % c.Count;
            SetTarget(c[i]);
            return true;
        }

        public void Stop()
        {
            Active = false;
            Target = null;
            // kamera yerel oyuncunun cesedinde kalsın
            var me = m_Match != null ? m_Match.LocalPlayer : null;
            if (rig != null && me != null) rig.Bind(me.transform);
        }

        void SetTarget(MatchParticipant p)
        {
            Target = p;
            rig.Bind(p.transform);
            if (rig.Mode != CameraMode.TPP) rig.SetMode(CameraMode.TPP);
        }
    }
}
