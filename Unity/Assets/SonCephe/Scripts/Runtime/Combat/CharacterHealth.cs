using System;
using SonCephe.Character;
using UnityEngine;

namespace SonCephe.Combat
{
    /// <summary>
    /// Karakter canı (oyuncu, bot, zombi). 100 can; isabet bölgesine göre çarpan, kask/zırh (IArmorProvider) azaltması,
    /// düşme hasarı, ölüm (CharacterMotor → Dead, Animator ölüm durumu) ve HUD için son hasar yönleri.
    /// </summary>
    [DisallowMultipleComponent]
    public class CharacterHealth : MonoBehaviour, IDamageable, IHealable
    {
        public struct DamageMark
        {
            public Vector3 direction;   // dünya uzayı, kaynaktan kurbana
            public float time;
            public float amount;
        }

        public const float HeadMultiplier = 2.3f, BodyMultiplier = 1f, ArmMultiplier = 0.9f, LegMultiplier = 0.85f;

        [Min(1f)] public float maxHealth = 100f;
        [Tooltip("Lobide veya ara sahnede hasarı kapatır.")]
        public bool invulnerable;

        [Header("Düşme hasarı")]
        [Tooltip("Bu yükseklikten (m) az düşüşte hasar yok.")]
        public float fallSafeHeight = 4f;
        [Tooltip("hasar = (yükseklik - güvenli)^üs * çarpan  → ~6 m: 11, ~10 m: 49, ~14 m: 100")]
        public float fallDamageScale = 4f;
        public float fallDamageExponent = 1.4f;

        [Header("Bağlantılar (boşsa otomatik)")]
        public CharacterMotor motor;
        public CharacterAnimatorDriver animDriver;

        bool m_Init;
        float m_Health;
        /// <summary>Awake çağrılmamış olsa da (EditMode testleri, devre dışı nesne) doğru başlangıç değeri döner.</summary>
        public float Health { get { EnsureInit(); return m_Health; } private set { EnsureInit(); m_Health = value; } }

        void EnsureInit()
        {
            if (m_Init) return;
            m_Init = true;
            m_Health = maxHealth;
            for (int i = 0; i < MarkCount; i++) m_Marks[i].time = -1f;
        }
        public float MaxHealth => maxHealth;
        public bool IsAlive => Health > 0f;
        public float Normalized => Health / maxHealth;
        public DamageInfo LastDamage { get; private set; }
        public float LastDamageTime { get; private set; } = -999f;

        /// <summary>(yeni can, değişim)</summary>
        public event Action<float, float> HealthChanged;
        public event Action<DamageInfo> Died;
        /// <summary>(bilgi, düşen can)</summary>
        public event Action<DamageInfo, float> Damaged;

        const int MarkCount = 5;
        readonly DamageMark[] m_Marks = new DamageMark[MarkCount];
        int m_MarkHead;
        IArmorProvider m_Armor;

        /// <summary>HUD hasar yönü göstergesi: son 5 hasar (en yenisi index 0). time &lt; 0 ise boş.</summary>
        public DamageMark GetRecentDamage(int i)
        {
            EnsureInit();
            if (i < 0 || i >= MarkCount) return new DamageMark { time = -1f };
            return m_Marks[(m_MarkHead - 1 - i + MarkCount * 2) % MarkCount];
        }
        public int RecentDamageCapacity => MarkCount;

        void Awake()
        {
            EnsureInit();
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (animDriver == null) animDriver = GetComponent<CharacterAnimatorDriver>();
        }

        void OnEnable() { if (motor != null) motor.Landed += OnLanded; }
        void OnDisable() { if (motor != null) motor.Landed -= OnLanded; }

        void OnLanded(float height)
        {
            float dmg = FallDamage(height, fallSafeHeight, fallDamageScale, fallDamageExponent);
            if (dmg <= 0f) return;
            ApplyDamage(new DamageInfo { amount = dmg, type = DamageType.Fall, zone = HitZone.Leg, point = transform.position, direction = Vector3.down, weaponId = "Dusme" });
        }

        // ---------------------------------------------------------------- saf hesaplar (testlerde de kullanılır)
        public static float ZoneMultiplier(HitZone z)
        {
            switch (z)
            {
                case HitZone.Head: return HeadMultiplier;
                case HitZone.Arm: return ArmMultiplier;
                case HitZone.Leg: return LegMultiplier;
                default: return BodyMultiplier;
            }
        }

        public static float FallDamage(float height, float safe, float scale, float exponent)
        {
            float over = height - safe;
            return over <= 0f ? 0f : Mathf.Pow(over, exponent) * scale;
        }

        /// <summary>Bölge çarpanı (yalnızca mermi ve yakın dövüş) + zırh azaltması sonrası hasar.</summary>
        public static float ComputeDamage(in DamageInfo d, IArmorProvider armor)
        {
            float amount = Mathf.Max(0f, d.amount);
            if (d.type == DamageType.Bullet || d.type == DamageType.Melee) amount *= ZoneMultiplier(d.zone);
            if (armor != null && d.type != DamageType.Fall && d.type != DamageType.Zone) amount = Mathf.Max(0f, armor.Absorb(d.zone, d.type, amount));
            return amount;
        }

        // ---------------------------------------------------------------- IDamageable
        public float ApplyDamage(in DamageInfo d)
        {
            if (!IsAlive || invulnerable) return 0f;
            if (m_Armor == null) m_Armor = GetComponent<IArmorProvider>();
            float amount = ComputeDamage(d, m_Armor);
            if (amount <= 0f) return 0f;
            float before = Health;
            Health = Mathf.Max(0f, Health - amount);
            float applied = before - Health;
            LastDamage = d;
            LastDamageTime = Time.time;

            m_Marks[m_MarkHead] = new DamageMark { direction = d.direction, time = Time.time, amount = applied };
            m_MarkHead = (m_MarkHead + 1) % MarkCount;

            HealthChanged?.Invoke(Health, -applied);
            Damaged?.Invoke(d, applied);
            CombatEvents.RaiseDamaged(gameObject, d, applied);

            if (Health <= 0f) Die(d);
            else if (animDriver != null && d.type != DamageType.Fall) animDriver.PlayHit(d.direction, d.zone == HitZone.Head);
            return applied;
        }

        void Die(in DamageInfo d)
        {
            if (animDriver != null) animDriver.SetDeathType(d.type == DamageType.Explosion ? 2 : d.zone == HitZone.Head ? 1 : 0);
            if (motor != null) motor.SetMode(MoveMode.Dead);
            Died?.Invoke(d);
            CombatEvents.RaiseKilled(gameObject, d);
        }

        // ---------------------------------------------------------------- IHealable
        public void Heal(float amount, float cap)
        {
            if (!IsAlive || amount <= 0f) return;
            cap = Mathf.Min(cap, maxHealth);
            if (Health >= cap) return;
            float before = Health;
            Health = Mathf.Min(cap, Health + amount);
            HealthChanged?.Invoke(Health, Health - before);
        }

        /// <summary>Canlandırma (takım arkadaşı kaldırma / test). Tam ölümden sonra maç içinde kullanılmaz.</summary>
        public void Revive(float health)
        {
            Health = Mathf.Clamp(health, 1f, maxHealth);
            if (motor != null && motor.Mode == MoveMode.Dead) motor.SetMode(MoveMode.Normal);
            HealthChanged?.Invoke(Health, Health);
        }
    }
}
