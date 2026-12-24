using System.Collections.Generic;
using SonCephe.Character;
using SonCephe.Combat;
using SonCephe.Match;
using SonCephe.Weapons;
using SonCephe.World;
using UnityEngine;

namespace SonCephe.AI
{
    public enum BotDifficulty { Kolay = 0, Orta = 1, Zor = 2 }

    /// <summary>Zorluk değerleri (saf veri: testlerde de kullanılır).</summary>
    public struct BotSkill
    {
        public float reaction;      // hedefi görünce ateşe başlama süresi (sn)
        public float spreadDeg;     // isabet sapması
        public float viewRange;     // görüş mesafesi (m)
        public float fov;           // görüş açısı
        public float burst;         // seri uzunluğu (sn)
        public float hearing;       // duyma çarpanı
        public float health;

        public static BotSkill For(BotDifficulty d)
        {
            switch (d)
            {
                case BotDifficulty.Kolay: return new BotSkill { reaction = 1.1f, spreadDeg = 5.5f, viewRange = 70f, fov = 110f, burst = 0.45f, hearing = 0.7f, health = 80f };
                case BotDifficulty.Zor: return new BotSkill { reaction = 0.35f, spreadDeg = 1.4f, viewRange = 160f, fov = 150f, burst = 1.1f, hearing = 1.25f, health = 110f };
                default: return new BotSkill { reaction = 0.7f, spreadDeg = 3f, viewRange = 110f, fov = 130f, burst = 0.75f, hearing = 1f, health = 100f };
            }
        }
    }

    public enum BotState { Devriye = 0, Arastir = 1, Catisma = 2, Siper = 3, Olu = 4 }

    /// <summary>
    /// Terörist bot: devriye, oyuncu/zombi algılama (duvar arkasını görmez), sese tepki, çatışma (eğilme, yan adım, siper),
    /// şarjör ve silah değiştirme, binalara girme (kapı açar, NavMesh merdivenleri). Uzaktaki botlar seyrek düşünür.
    /// </summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class BotBrain : MonoBehaviour, Drop.IDropSuspendable
    {
        public static readonly List<BotBrain> All = new List<BotBrain>();

        public BotDifficulty difficulty = BotDifficulty.Orta;
        [Tooltip("Kurgusal füze saldırısı çağırabilir")] public bool canCallMissile;
        public float patrolRadius = 45f;
        public Vector3 home;

        public CharacterMotor motor;
        public CharacterHealth health;
        public WeaponController weapons;
        public WeaponHolder holder;
        public AIMover mover;
        public Animator animator;

        public BotState State { get; private set; }
        public Transform Target { get; private set; }
        public BotSkill Skill { get; private set; }
        public bool Suspended { get; set; }
        public void SetDropSuspended(bool suspended) { Suspended = suspended; if (suspended) mover.Stop(); }

        float m_Think, m_SeenTime, m_LastSeen = -99f, m_FireUntil, m_NextBurst, m_StrafeTimer, m_StrafeSign = 1f, m_MissileReady;
        Vector3 m_LastKnown;
        bool m_HasLastKnown, m_TargetIsZombie;
        CharacterHealth m_TargetHealth; CharacterMotor m_TargetMotor;   // hedef değişince bir kez aranır
        int m_Lod;

        void Awake()
        {
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (health == null) health = GetComponent<CharacterHealth>();
            if (weapons == null) weapons = GetComponent<WeaponController>();
            if (holder == null) holder = GetComponent<WeaponHolder>();
            if (mover == null) mover = GetComponent<AIMover>() ?? gameObject.AddComponent<AIMover>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            ApplyDifficulty(difficulty);
        }

        public void ApplyDifficulty(BotDifficulty d)
        {
            difficulty = d;
            Skill = BotSkill.For(d);
            if (health != null) health.maxHealth = Skill.health;
        }

        void OnEnable()
        {
            All.Add(this);
            if (home == Vector3.zero) home = transform.position;
            if (health != null) health.Died += OnDied;
            m_MissileReady = Time.time + Random.Range(30f, 90f);
            m_Think = Random.Range(0f, 0.5f);
        }

        void OnDisable()
        {
            All.Remove(this);
            if (health != null) health.Died -= OnDied;
        }

        void OnDied(DamageInfo d)
        {
            State = BotState.Olu;
            mover.Stop();
            enabled = false;
        }

        // ------------------------------------------------------------ hedefler
        /// <summary>Bot için düşman mı: oyuncular (katılımcılar) ve zombiler. Diğer teröristler değil.</summary>
        public static bool IsHostile(Transform t)
        {
            if (t == null) return false;
            if (t.GetComponent<ZombieAI>() != null) return true;
            return t.GetComponent<MatchParticipant>() != null && t.GetComponent<BotBrain>() == null;
        }

        static bool Alive(Transform t)
        {
            var h = t != null ? t.GetComponent<CharacterHealth>() : null;
            return h != null ? h.IsAlive : t != null && t.gameObject.activeInHierarchy;
        }

        Transform FindVisibleTarget(Vector3 eye, float darkness)
        {
            Transform best = null; float bestD = float.MaxValue;
            var mm = MatchManager.Instance;
            if (mm != null)
                foreach (var p in mm.Participants)
                    Consider(p != null ? p.transform : null, eye, darkness, ref best, ref bestD);
            foreach (var z in ZombieAI.All)
                if (z != null && !z.IsDead) See(z.transform, z.motor, eye, darkness, ref best, ref bestD);
            return best;
        }

        /// <summary>Ucuz ön eleme: görüş menzilinin (en çok 1,6 m'lik nişan yüksekliği payıyla) dışındaki aday için bileşen aranmaz.</summary>
        bool OutOfRange(Transform t, Vector3 eye) { float r = Skill.viewRange + 3f; return (t.position - eye).sqrMagnitude > r * r; }

        void Consider(Transform t, Vector3 eye, float darkness, ref Transform best, ref float bestD)
        {
            if (t == null || t == transform || OutOfRange(t, eye) || !IsHostile(t) || !Alive(t) || Drop.DropDirector.IsInDrop(t.gameObject)) return;
            See(t, t.GetComponent<CharacterMotor>(), eye, darkness, ref best, ref bestD);
        }

        void See(Transform t, CharacterMotor m, Vector3 eye, float darkness, ref Transform best, ref float bestD)
        {
            if (m != null && m.Mode == MoveMode.Seated && t.GetComponentInParent<Vehicles.Vehicle>() == null) return;
            Vector3 aim = AIPerception.AimPoint(t, m != null ? m.Stance : Stance.Stand);
            float d = (aim - eye).sqrMagnitude;
            if (d >= bestD) return;
            // dikkat: hedefi zaten takip ediyorsa açı sınırı yok (arkasına geçen hedefi kaybetmesin)
            float fov = t == Target ? 360f : Skill.fov;
            if (AIPerception.CanSee(eye, transform.forward, aim, Skill.viewRange, fov, darkness)) { best = t; bestD = d; }
        }

        // ------------------------------------------------------------ döngü
        void Update()
        {
            if (Suspended || health != null && !health.IsAlive) return;
            float dt = Time.deltaTime;
            m_Think -= dt;
            if (m_Think <= 0f)
            {
                m_Lod = AILod.Level(transform.position, out float interval);
                m_Think = interval;
                if (animator != null) animator.cullingMode = m_Lod == 2 ? AnimatorCullingMode.CullCompletely : AnimatorCullingMode.CullUpdateTransforms;
                Think(interval);
            }
            Vector3? face = State == BotState.Catisma && Target != null ? AIPerception.AimPoint(Target, Stance.Stand) : (Vector3?)null;
            mover.Tick(dt, face);
            if (State == BotState.Catisma) Combat(dt);
        }

        void Think(float interval)
        {
            float darkness = DayNightCycle.Instance != null ? DayNightCycle.Instance.Darkness : 0f;
            Vector3 eye = transform.position + Vector3.up * (motor.Stance == Stance.Crouch ? 1.0f : 1.6f);
            var seen = FindVisibleTarget(eye, darkness);
            if (seen != null)
            {
                if (Target != seen) { m_SeenTime = Time.time; m_TargetHealth = seen.GetComponent<CharacterHealth>(); m_TargetMotor = seen.GetComponent<CharacterMotor>(); m_TargetIsZombie = seen.GetComponent<ZombieAI>() != null; }
                Target = seen; m_LastSeen = Time.time;
                m_LastKnown = seen.position; m_HasLastKnown = true;
                State = BotState.Catisma;
                TryMissile();
            }
            else if (State == BotState.Catisma && Time.time - m_LastSeen > 4f)
            {
                State = m_HasLastKnown ? BotState.Arastir : BotState.Devriye;
                Target = null;
                if (motor.Stance != Stance.Stand) motor.TrySetStance(Stance.Stand);
            }
            else if (State != BotState.Catisma && AINoise.Hear(transform.position, Skill.hearing, 3f, gameObject, out var n))
            {
                // atış/patlama/zombi sesi: araştır
                m_LastKnown = n.position; m_HasLastKnown = true;
                State = BotState.Arastir;
            }

            switch (State)
            {
                case BotState.Devriye:
                    if (mover.Arrived) mover.SetDestination(AIMover.RandomPointNear(home, patrolRadius), false, Random.value < 0.6f);
                    break;
                case BotState.Arastir:
                    mover.SetDestination(m_LastKnown, true);
                    if (mover.Arrived) { m_HasLastKnown = false; State = BotState.Devriye; }
                    break;
                case BotState.Catisma:
                    CombatMove();
                    break;
            }
            ManageWeapon();
        }

        void CombatMove()
        {
            if (Target == null) return;
            float d = Vector3.Distance(transform.position, Target.position);
            bool isZombie = m_TargetIsZombie;
            var w = holder != null ? holder.CurrentWeapon : null;
            bool melee = w != null && w.Hold == HoldType.Knife;
            if (melee || d > Skill.viewRange * 0.7f) { mover.SetDestination(Target.position, !melee); return; }
            if (isZombie && d < 8f)
            {
                // zombiden geri çekil
                Vector3 away = (transform.position - Target.position).normalized;
                mover.SetDestination(transform.position + away * 8f, true);
                return;
            }
            // yan adım (strafe) ve zaman zaman eğilme
            m_StrafeTimer -= m_Think;
            if (m_StrafeTimer <= 0f)
            {
                m_StrafeTimer = Random.Range(1.2f, 3f);
                m_StrafeSign = Random.value < 0.5f ? -1f : 1f;
                if (difficulty != BotDifficulty.Kolay && Random.value < 0.35f) motor.TrySetStance(motor.Stance == Stance.Crouch ? Stance.Stand : Stance.Crouch);
            }
            Vector3 side = Vector3.Cross(Vector3.up, (Target.position - transform.position).normalized) * m_StrafeSign;
            mover.SetDestination(transform.position + side * 3f, false);
        }

        void Combat(float dt)
        {
            if (Target == null || weapons == null || holder == null) return;
            if (m_TargetHealth != null ? !m_TargetHealth.IsAlive : !Target.gameObject.activeInHierarchy) { Target = null; State = BotState.Devriye; return; }
            if (Time.time - m_SeenTime < Skill.reaction || Time.time - m_LastSeen > 0.6f) return;
            var w = holder.CurrentWeapon;
            if (w == null) return;
            if (w.Hold == HoldType.Knife)
            {
                if (Vector3.Distance(transform.position, Target.position) < weapons.knifeRange + 0.3f) weapons.MeleeAttack();
                return;
            }
            if (weapons.IsReloading) return;
            var s = weapons.StatsFor(w);
            if (s == null) return;
            if (weapons.MagazineAmmo <= 0) { weapons.TryReload(); return; }

            // seri atış: burst süresi boyunca ateş, sonra kısa ara
            if (Time.time > m_FireUntil)
            {
                if (Time.time < m_NextBurst) return;
                m_FireUntil = Time.time + Skill.burst;
                m_NextBurst = m_FireUntil + Random.Range(0.4f, 1.1f);
            }
            if (Time.time < m_NextShotTime) return;
            m_NextShotTime = Time.time + s.SecondsPerShot;

            var tm = m_TargetMotor;
            Vector3 aim = AIPerception.AimPoint(Target, tm != null ? tm.Stance : Stance.Stand);
            Vector3 muzzle = w.muzzle != null ? w.muzzle.position : transform.position + Vector3.up * 1.45f;
            Vector3 origin = transform.position + Vector3.up * 1.55f;
            float moveMul = motor.LocalVelocity.sqrMagnitude > 1f ? 1.6f : 1f;
            Vector3 dir = Ballistics.SpreadDirection((aim - origin).normalized, Skill.spreadDeg * moveMul, Random.insideUnitCircle);
            weapons.SetMagazine(w, weapons.MagazineAmmo - 1);
            Ballistics.Fire(s, origin, dir, muzzle, gameObject, true, out _, out _);
            if (CombatEffects.Instance != null) CombatEffects.Instance.MuzzleFlash(muzzle, dir);
            if (weapons.audioSource != null && s.fireSound != null) weapons.audioSource.PlayOneShot(s.fireSound);
            holder.FireVisual();
        }
        float m_NextShotTime;

        /// <summary>Silah değiştirme: yakın mesafede ve mermisi bitince bıçak/diğer silah; şarjör boşsa değiştir.</summary>
        void ManageWeapon()
        {
            if (holder == null || weapons == null || holder.IsSwitching || weapons.IsReloading) return;
            var w = holder.CurrentWeapon;
            if (w == null) { holder.Equip((int)WeaponSlot.Primary); return; }
            if (State != BotState.Catisma && w.Hold != HoldType.Knife && weapons.StatsFor(w) != null &&
                weapons.MagazineAmmo < weapons.StatsFor(w).magazineSize / 2)
                weapons.TryReload();   // çatışma dışında şarjör tamamla
            if (State == BotState.Catisma && w.Hold == HoldType.Knife && Target != null &&
                Vector3.Distance(transform.position, Target.position) > 6f)
                holder.Equip((int)WeaponSlot.Primary);
        }

        void TryMissile()
        {
            if (!canCallMissile || Target == null || Time.time < m_MissileReady) return;
            if (Target.GetComponent<MatchParticipant>() == null) return;   // yalnızca oyunculara
            float d = Vector3.Distance(transform.position, Target.position);
            if (d < 35f || d > 220f) return;                                 // çok yakında kendini vurmasın
            m_MissileReady = Time.time + Random.Range(75f, 120f);
            MissileStrike.Launch(Target.position, gameObject);
        }
    }
}
