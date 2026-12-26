using SonCephe.Cameras;
using SonCephe.Character;
using SonCephe.Combat;
using SonCephe.Core;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Player
{
    /// <summary>
    /// Yerel oyuncu girişi → hareket, duruş, silah, kamera. Giriş SCInput'tan okunur (klavye/fare, gamepad, dokunmatik).
    /// Ateş, şarjör ve bıçak WeaponController'a (Aşama 3) yönlendirilir; o yoksa yalnızca görsel ateş yapılır.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class PlayerController : MonoBehaviour
    {
        public CharacterMotor motor;
        public CharacterAnimatorDriver animDriver;
        public WeaponHolder weapons;
        public HumanoidIK ik;
        public CameraRig rig;
        public WeaponController weaponController;
        public bool lockCursorOnDesktop = true;

        [Header("Görsel ateş (WeaponController yoksa)")]
        public float rifleRpm = 600f;
        public float pistolRpm = 360f;

        bool m_AutoRun;
        bool m_ProneRun;   // Ali: otomatik koşu yatarken yalnız hız kilididir
        bool m_AimToggle;
        float m_Lean;
        float m_NextShot;

        public bool AutoRun => m_AutoRun;

        void Awake()
        {
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (animDriver == null) animDriver = GetComponent<CharacterAnimatorDriver>();
            if (weapons == null) weapons = GetComponent<WeaponHolder>();
            if (ik == null) ik = GetComponentInChildren<HumanoidIK>();
            if (weaponController == null) weaponController = GetComponent<WeaponController>();
            m_Throw = GetComponent<SonCephe.Throwables.ThrowController>();
            m_Heal = GetComponent<SonCephe.Healing.HealingUser>();
        }

        SonCephe.Throwables.ThrowController m_Throw;   // varsa el bombası atışını o yönetir
        SonCephe.Healing.HealingUser m_Heal;           // iyileştirirken koşu yok (yavaş yürüme serbest)

        void Start()
        {
            if (rig == null) rig = FindFirstObjectByType<CameraRig>();
            if (rig != null && rig.target != transform) rig.Bind(transform);
            motor.Landed += OnLanded;
            motor.Jumped += () => animDriver?.PlayJump();
        }

        void OnDestroy()
        {
            if (motor != null) motor.Landed -= OnLanded;
        }

        void OnLanded(float height)
        {
            if (rig != null && height > 1.2f) rig.AddShake(Mathf.Clamp01(height / 12f));
        }

        void Update()
        {
            if (lockCursorOnDesktop && !Application.isMobilePlatform) SCInput.UpdateCursorLock();
            if (rig == null || motor == null) return;
            float dt = Time.deltaTime;

            if (motor.Mode == MoveMode.Dead)
            {
                motor.SetMoveInput(Vector3.zero, false, false);
                if (ik != null) ik.lookWeight = 0f;
                return;
            }

            // ---------------- kamera
            rig.FreeLook = SCInput.Held(SCAction.FreeLook);
            if (SCInput.Down(SCAction.CameraToggle)) rig.ToggleMode();
            if (SCInput.Down(SCAction.ShoulderSwap)) rig.SwapShoulder();

            // Aşama 4: araçta oturan oyuncunun sürüş, koltuk ve silah girişini araç sistemi (VehicleInteractor) okur
            if (motor.Mode == MoveMode.Seated)
            {
                motor.SetMoveInput(Vector3.zero, false, false);
                m_AutoRun = false; m_Lean = 0f; rig.Lean = 0f; rig.Aiming = false;
                if (weapons != null) weapons.wantsAim = false;
                if (ik != null) { ik.lean = 0f; ik.lookTarget = rig.AimPoint; ik.lookWeight = 0.6f; }
                if (animDriver != null) animDriver.lean = 0f;
                return;
            }

            bool normal = motor.Mode == MoveMode.Normal;
            float leanIn = (SCInput.Held(SCAction.LeanRight) ? 1f : 0f) - (SCInput.Held(SCAction.LeanLeft) ? 1f : 0f);
            if (!normal || motor.IsSprinting || motor.Stance == Stance.Prone) leanIn = 0f;
            m_Lean = Mathf.MoveTowards(m_Lean, leanIn, dt * 5f);
            rig.Lean = m_Lean;
            if (ik != null) ik.lean = m_Lean;
            if (animDriver != null) { animDriver.lean = m_Lean; animDriver.aimPitch = -rig.Pitch; } // kamera aşağı +, animasyon yukarı +

            // ---------------- nişan
            bool aim;
            if (SCSettings.AimHold) aim = SCInput.Held(SCAction.Aim);
            else { if (SCInput.Down(SCAction.Aim)) m_AimToggle = !m_AimToggle; aim = m_AimToggle; }
            if (weapons != null)
            {
                weapons.wantsAim = aim && normal;
                weapons.aimPoint = rig.AimPoint;
            }
            rig.Aiming = motor.IsAiming;

            // ---------------- hareket
            Vector2 mv = SCInput.Move;
            AliMovement ali = motor.ali;
            if (ali != null) mv = AliMovement.DeadZone(mv, ali.joystickDeadZone);
            bool aliProne = ali != null && motor.Stance == Stance.Prone;
            if (m_ProneRun && !aliProne) { m_ProneRun = false; m_AutoRun = false; }   // ayağa kalkınca kendiliğinden koşmasın
            if (SCInput.Down(SCAction.AutoRun)) m_AutoRun = !m_AutoRun;
            if (m_AutoRun && aliProne) { m_ProneRun = true; if (!normal) m_AutoRun = false; }
            else if (m_AutoRun)
            {
                if (mv.y < -0.3f || !normal) m_AutoRun = false;
                else mv = new Vector2(mv.x, 1f);
            }
            Quaternion yawRot = Quaternion.Euler(0f, rig.BodyYaw, 0f);
            Vector3 world = yawRot * new Vector3(mv.x, 0f, mv.y);
            bool sprint = (SCInput.Held(SCAction.Sprint) || m_AutoRun) && !(m_Heal != null && m_Heal.IsHealing);
            bool walk = SCInput.Held(SCAction.Walk);
            var sprintHold = weapons != null ? weapons.CurrentHold : HoldType.None;
            motor.SetMoveInput(world, sprint, walk, ali != null &&
                (sprintHold == HoldType.Rifle || sprintHold == HoldType.Pistol));
            if (ali != null && normal)
            {
                bool armed = weapons != null && weapons.CurrentHold != HoldType.None;
                bool facing = motor.IsAiming || (armed && SCInput.Held(SCAction.Fire)) || rig.Mode == CameraMode.FPP || Mathf.Abs(m_Lean) > 0.05f;
                ali.Tick(mv, facing, motor.IsGrounded, motor.Stance, dt);
                bool prone = motor.Stance == Stance.Prone;
                motor.FaceYawSmooth(rig.BodyYaw + ali.BodyOffset, rig.BodyYaw, prone ? 10f : Mathf.Lerp(ali.followSharpness, ali.combatFollowSharpness, ali.Combat),
                    prone ? ali.proneTurnRate : ali.maxTurnRate);
            }
            else
            {
                ali?.ResetTurn();
                if (normal || motor.Mode == MoveMode.Freefall) motor.FaceYaw(rig.BodyYaw);
            }

            // koşarken çömelmeden kalk (Ali kalkmaz: duruşu yalnız duruş tuşları ve zıplama değiştirir)
            if (ali == null && sprint && motor.Stance == Stance.Crouch && mv.y > 0.5f) motor.TrySetStance(Stance.Stand);

            // ---------------- duruş
            if (SCInput.Down(SCAction.Crouch)) motor.TrySetStance(motor.Stance == Stance.Crouch ? Stance.Stand : Stance.Crouch);
            if (SCInput.Down(SCAction.Prone))
            {
                if (motor.Stance == Stance.Prone) { if (!motor.TrySetStance(Stance.Stand)) motor.TrySetStance(Stance.Crouch); }
                else motor.TrySetStance(Stance.Prone);
            }
            if (SCInput.Down(SCAction.Jump))
            {
                if (motor.Mode == MoveMode.Freefall) motor.SetMode(MoveMode.Parachute);   // paraşütü aç
                else motor.RequestJump();
            }

            // ---------------- silahlar
            if (weapons != null)
            {
                if (SCInput.Down(SCAction.Primary)) weapons.Equip((int)WeaponSlot.Primary);
                if (SCInput.Down(SCAction.Secondary)) weapons.Equip((int)WeaponSlot.Secondary);
                if (SCInput.Down(SCAction.Pistol)) weapons.Equip((int)WeaponSlot.Pistol);
                if (SCInput.Down(SCAction.Knife)) weapons.Equip((int)WeaponSlot.Knife);
                if (SCInput.Down(SCAction.Grenade)) weapons.Equip((int)WeaponSlot.Grenade);
                if (SCInput.Down(SCAction.NextWeapon)) weapons.CycleNext();
                if (SCInput.Down(SCAction.Reload)) { if (weaponController != null) weaponController.TryReload(); else weapons.Reload(); }
                if (normal) HandleFire();
            }

            // ---------------- bakış IK (serbest bakışta kafa kameranın baktığı yere döner)
            if (ik != null)
            {
                ik.lookTarget = rig.AimPoint;
                ik.lookWeight = normal ? 1f : motor.Mode == MoveMode.Seated ? 0.6f : 0.3f;
            }
        }

        void HandleFire()
        {
            var hold = weapons.CurrentHold;
            if (hold == HoldType.Grenade) { if (m_Throw == null && SCInput.Down(SCAction.Fire)) animDriver?.PlayThrow(); return; }
            if (weaponController != null)
            {
                // mermi, hasar, şarjör, atış modu ve bıçak hasarı
                weaponController.Tick(SCInput.Down(SCAction.Fire), SCInput.Held(SCAction.Fire));
                return;
            }
            if (hold == HoldType.Knife) { if (SCInput.Down(SCAction.Fire)) animDriver?.PlayKnifeAttack(); return; }
            if (hold == HoldType.Grenade) { if (SCInput.Down(SCAction.Fire)) animDriver?.PlayThrow(); return; }
            if (hold == HoldType.None || weapons.IsSwitching || (animDriver != null && animDriver.IsReloading)) return;
            bool auto = hold == HoldType.Rifle;
            bool trigger = auto ? SCInput.Held(SCAction.Fire) : SCInput.Down(SCAction.Fire);
            if (!trigger || Time.time < m_NextShot || motor.IsSprinting) return;
            m_NextShot = Time.time + 60f / (auto ? rifleRpm : pistolRpm);
            weapons.FireVisual();
            var p = weapons.CurrentWeapon != null ? weapons.CurrentWeapon.pose : null;
            if (p != null) rig.AddRecoil(p.cameraRecoilPitch, Random.Range(-p.cameraRecoilYaw, p.cameraRecoilYaw));
            rig.AddShake(0.06f);
        }
    }
}
