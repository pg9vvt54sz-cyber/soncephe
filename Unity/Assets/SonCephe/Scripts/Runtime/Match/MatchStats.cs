using System;

namespace SonCephe.Match
{
    /// <summary>Bir katılımcının maç istatistikleri (CombatEvents ile MatchManager doldurur).</summary>
    [Serializable]
    public class MatchStats
    {
        public float damageDealt;
        public float damageTaken;
        public int kills;
        public int knockedBy = -1;       // öldüren katılımcı kimliği (yoksa -1)
        public string killedWith;        // öldüren silah
        public float joinTime;
        public float deathTime = -1f;
        public int placement;            // takım sıralaması (maç bitince / takım elenince)

        public bool IsDead => deathTime >= 0f;
        public float SurvivalSeconds(float now) => (IsDead ? deathTime : now) - joinTime;
    }
}
