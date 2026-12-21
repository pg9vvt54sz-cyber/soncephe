using SonCephe.Combat;
using UnityEngine;

namespace SonCephe.Match
{
    /// <summary>
    /// Maçtaki gerçek bir katılımcı (oyuncu ya da ileride bot). MatchManager'a kaydolur.
    /// Ölüm CombatEvents.Killed ile algılanır; ölen katılımcı aynı maçta yeniden doğamaz.
    /// </summary>
    [DisallowMultipleComponent]
    public class MatchParticipant : MonoBehaviour
    {
        [Tooltip("Takım numarası (aynı numaralılar takım arkadaşı)")] public int team = 1;
        public string displayName = "Oyuncu";
        [Tooltip("Bu cihazı kullanan yerel oyuncu mu")] public bool isLocalPlayer;

        public int Id { get; internal set; } = -1;
        public MatchStats Stats { get; internal set; }
        public bool IsDead => Stats != null && Stats.IsDead;
        public IHealable Healable { get; private set; }
        public IDamageable Damageable { get; private set; }

        void Awake()
        {
            Healable = GetComponentInChildren<IHealable>();
            Damageable = GetComponentInChildren<IDamageable>();
        }

        void OnEnable()
        {
            if (MatchManager.Instance != null) MatchManager.Instance.Register(this);
            else MatchManager.PendingRegister(this);
        }

        public float Health => Healable != null ? Healable.Health : (Damageable != null && Damageable.IsAlive ? 1f : 0f);
        public float MaxHealth => Healable != null ? Healable.MaxHealth : 1f;
    }
}
