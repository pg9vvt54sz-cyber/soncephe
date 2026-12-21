using SonCephe.Character;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.DebugTools
{
    /// <summary>
    /// Girişsiz karakter: test sahnesindeki yan yana dizilmiş karakterlerin (Erkek, Aşkım, Terörist, Zombi)
    /// aynı komutları yerinde oynaması için. Retarget karşılaştırması bu sayede yapılır.
    /// </summary>
    public class CharacterPuppet : MonoBehaviour
    {
        public CharacterMotor motor;
        public CharacterAnimatorDriver animDriver;
        public WeaponHolder weapons;
        public HumanoidIK ik;
        public Transform lookAt;

        bool m_Aim, m_Fire;
        float m_NextShot;

        void Awake()
        {
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (animDriver == null) animDriver = GetComponent<CharacterAnimatorDriver>();
            if (weapons == null) weapons = GetComponent<WeaponHolder>();
            if (ik == null) ik = GetComponentInChildren<HumanoidIK>();
            if (animDriver != null) animDriver.previewMode = true;
        }

        void Update()
        {
            if (motor != null) motor.SetMoveInput(Vector3.zero, false, false);
            if (weapons != null)
            {
                weapons.wantsAim = m_Aim;
                weapons.aimPoint = transform.position + transform.forward * 30f + Vector3.up * 1.45f;
            }
            if (ik != null)
            {
                ik.lookTarget = lookAt != null ? lookAt.position : transform.position + transform.forward * 10f + Vector3.up * 1.6f;
                ik.lookWeight = motor != null && motor.Mode == MoveMode.Normal ? 0.6f : 0f;
            }
            if (m_Fire && weapons != null && Time.time >= m_NextShot && weapons.CurrentHold == HoldType.Rifle)
            {
                weapons.FireVisual();
                m_NextShot = Time.time + 0.1f;
            }
        }

        /// <summary>Yerinde yürüyüş/koşu: yerel hız (m/sn), x sağ, z ileri.</summary>
        public void SetMove(Vector3 localVelocity) { if (animDriver != null) animDriver.previewLocalVelocity = localVelocity; }
        public void SetSprint(bool on) { /* önizlemede koşu hızı yeterli; depar görsel olarak Run_F hızlandırılmış */ }
        public void SetStance(Stance s) { motor?.TrySetStance(s); }
        public void SetAim(bool on) => m_Aim = on;
        public void SetFire(bool on) => m_Fire = on;
        public void Equip(int slot) => weapons?.Equip(slot);
        public void Reload() => weapons?.Reload();
        public void Knife() => animDriver?.PlayKnifeAttack();
        public void Throw() => animDriver?.PlayThrow();
        public void Hit() => animDriver?.PlayHit();
        public void Jump() => animDriver?.PlayJump();
        public void LookAround() => animDriver?.PlayLookAround();
        public void Die() { motor?.SetMode(MoveMode.Dead); }
        public void Revive() { motor?.SetMode(MoveMode.Normal); if (animDriver != null) animDriver.previewModeOverride = -1; }
        /// <summary>Hava/koltuk pozunu yerinde göster: 1 serbest düşüş, 2 paraşüt, 3 koltuk, -1 normal.</summary>
        public void PreviewMode(int mode, int seat = 0)
        {
            if (animDriver == null) return;
            animDriver.previewModeOverride = mode;
            animDriver.seat = seat;
        }
    }
}
