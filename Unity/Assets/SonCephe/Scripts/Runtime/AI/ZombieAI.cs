using System.Collections.Generic;
using SonCephe.Character;
using SonCephe.Combat;
using SonCephe.Match;
using SonCephe.World;
using UnityEngine;

namespace SonCephe.AI
{
    public enum ZombieType { Yavas = 0, Kosan = 1, Guclu = 2 }

    public struct ZombieStats
    {
        public float health, damage, attackInterval, sprintChance, senseRange, scale;
        public bool runs;

        public static ZombieStats For(ZombieType t)
        {
            switch (t)
            {
                case ZombieType.Kosan: return new ZombieStats { health = 70f, damage = 12f, attackInterval = 0.9f, runs = true, senseRange = 45f, scale = 0.97f };
                case ZombieType.Guclu: return new ZombieStats { health = 320f, damage = 32f, attackInterval = 1.6f, runs = false, senseRange = 30f, scale = 1.18f };
                default: return new ZombieStats { health = 100f, damage = 18f, attackInterval = 1.3f, runs = false, senseRange = 25f, scale = 1f };
            }
        }
    }

    /// <summary>
    /// Zombi: oyunculara ve terörist botlara saldırır, seslere (atış/patlama) gelir, sürüdeki zombiler lideri izler.
    /// Ölünce bir süre sonra havuza döner. Sabah olunca uzaktakiler çekilir (ZombieSpawner).
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class ZombieAI : MonoBehaviour
    {
        public static readonly List<ZombieAI> All = new List<ZombieAI>();

        public ZombieType type;
        public CharacterMotor motor;
        public CharacterHealth health;
        public AIMover mover;
        public Animator animator;
        public AudioSource voice;
        public AudioClip[] groans;
        public float attackRange = 1.6f;

        public ZombieAI HordeLeader { get; set; }
        public Transform Target { get; private set; }
        public ZombieStats Stats { get; private set; }
        public bool IsDead => health != null && !health.IsAlive;
        public float DeathTime { get; private set; }
        public System.Action<ZombieAI> Returned;

        static readonly int AttackHash = Animator.StringToHash("Attack");
        float m_Think, m_NextAttack, m_Groan;
        Vector3 m_Wander;

        void Awake()
        {
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (health == null) health = GetComponent<CharacterHealth>();
            if (mover == null) mover = GetComponent<AIMover>() ?? gameObject.AddComponent<AIMover>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            mover.arriveDistance = 1.2f;
        }

        /// <summary>Havuzdan alınırken: tür, konum ve can ayarlanır.</summary>
        public void Spawn(ZombieType t, Vector3 pos, ZombieAI leader)
        {
            type = t; Stats = ZombieStats.For(t); HordeLeader = leader;
            transform.localScale = Vector3.one * Stats.scale;
            gameObject.SetActive(true);
            motor.Teleport(pos, Random.Range(0f, 360f));
            motor.SetMode(MoveMode.Normal);
            if (health != null) { health.maxHealth = Stats.health; health.Revive(Stats.health); }
            if (animator != null) animator.SetTrigger(SCAnim.Revive);
            Target = null; m_Wander = pos; DeathTime = 0f;
            m_Groan = Random.Range(2f, 8f);
        }

        void OnEnable() { All.Add(this); if (health != null) health.Died += OnDied; }
        void OnDisable() { All.Remove(this); if (health != null) health.Died -= OnDied; }

        void OnDied(DamageInfo d) { DeathTime = Time.time; mover.Stop(); }

        void Update()
        {
            if (IsDead)
            {
                if (Time.time - DeathTime > 8f) { gameObject.SetActive(false); Returned?.Invoke(this); }
                return;
            }
            float dt = Time.deltaTime;
            m_Think -= dt;
            if (m_Think <= 0f)
            {
                int lod = AILod.Level(transform.position, out float interval);
                m_Think = interval;
                if (animator != null) animator.cullingMode = lod == 2 ? AnimatorCullingMode.CullCompletely : AnimatorCullingMode.CullUpdateTransforms;
                Think();
            }
            mover.Tick(dt, Target != null && Dist(Target) < 3f ? Target.position : (Vector3?)null);
            if (Target != null) Attack();

            m_Groan -= dt;
            if (m_Groan <= 0f)
            {
                m_Groan = Random.Range(4f, 11f);
                if (voice != null && groans != null && groans.Length > 0) voice.PlayOneShot(groans[Random.Range(0, groans.Length)]);
            }
        }

        float Dist(Transform t) => Vector3.Distance(transform.position, t.position);

        static bool IsPrey(Transform t)
        {
            if (t == null || !t.gameObject.activeInHierarchy) return false;
            if (t.GetComponent<ZombieAI>() != null) return false;
            var h = t.GetComponent<CharacterHealth>();
            if (h == null || !h.IsAlive) return false;
            return t.GetComponent<MatchParticipant>() != null || t.GetComponent<BotBrain>() != null;
        }

        void Think()
        {
            Vector3 eye = transform.position + Vector3.up * 1.6f;
            float dark = DayNightCycle.Instance != null ? DayNightCycle.Instance.Darkness : 1f;
            // zombiler karanlıkta iyi görür, gündüz daha az
            float range = Stats.senseRange * Mathf.Lerp(0.7f, 1f, dark);
            Transform best = null; float bestD = float.MaxValue;
            var mm = MatchManager.Instance;
            if (mm != null) foreach (var p in mm.Participants) Check(p != null ? p.transform : null);
            foreach (var b in BotBrain.All) Check(b != null ? b.transform : null);
            void Check(Transform t)
            {
                // önce ucuz uzaklık elemesi, sonra bileşen aramaları (sonuç aynı)
                if (t == null) return;
                float d = Dist(t);
                if (d > range || d >= bestD) return;
                if (!IsPrey(t) || Drop.DropDirector.IsInDrop(t.gameObject)) return;
                if (d > 4f && Physics.Linecast(eye, t.position + Vector3.up * 1.2f, Core.SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore)) return;
                best = t; bestD = d;
            }

            if (best == null && Target != null && IsPrey(Target) && Dist(Target) < range * 1.5f) best = Target;   // kısa süre peşini bırakmaz
            Target = best;

            if (Target != null)
            {
                mover.SetDestination(Target.position, Stats.runs || Dist(Target) < 6f);
                AINoise.Emit(transform.position, 18f, gameObject);   // yakındakiler de gelsin
                return;
            }
            if (AINoise.Hear(transform.position, 1.2f, 4f, gameObject, out var n) && n.source != null && n.source.GetComponent<ZombieAI>() == null)
            {
                mover.SetDestination(n.position, Stats.runs);
                return;
            }
            // sürü: lideri takip et; lider yoksa dolaş
            if (HordeLeader != null && HordeLeader != this && !HordeLeader.IsDead && HordeLeader.isActiveAndEnabled)
            {
                Vector3 off = new Vector3(Mathf.Sin(GetInstanceID()), 0f, Mathf.Cos(GetInstanceID())) * 2.5f;
                mover.SetDestination(HordeLeader.transform.position + off, false, true);
            }
            else if (mover.Arrived) mover.SetDestination(AIMover.RandomPointNear(m_Wander, 25f), false, true);
        }

        void Attack()
        {
            if (Time.time < m_NextAttack || Dist(Target) > attackRange * Stats.scale) return;
            m_NextAttack = Time.time + Stats.attackInterval;
            if (animator != null) animator.SetTrigger(AttackHash);
            var dmg = Target.GetComponent<IDamageable>();
            if (dmg == null) return;
            Vector3 dir = (Target.position - transform.position).normalized;
            dmg.ApplyDamage(new DamageInfo
            {
                amount = Stats.damage, type = DamageType.Melee, zone = HitZone.Body,
                point = Target.position + Vector3.up, direction = dir, instigator = gameObject, weaponId = "Zombi"
            });
        }
    }
}
