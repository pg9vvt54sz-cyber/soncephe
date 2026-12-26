using System;
using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    public static class AliHash
    {
        public static readonly int MoveX = Animator.StringToHash("MoveX"), MoveY = Animator.StringToHash("MoveY"), Speed = Animator.StringToHash("Speed"), VerticalSpeed = Animator.StringToHash("VerticalSpeed"), StrideRate = Animator.StringToHash("StrideRate"), OnceSpeed = Animator.StringToHash("OnceSpeed"), UpperSpeed = Animator.StringToHash("UpperSpeed"),
            Lean = Animator.StringToHash("Lean"), AimPitch = Animator.StringToHash("AimPitch"), AimYaw = Animator.StringToHash("AimYaw"), Stance = Animator.StringToHash("Stance"), WeaponType = Animator.StringToHash("WeaponType"),
            Grounded = Animator.StringToHash("Grounded"), IsMoving = Animator.StringToHash("IsMoving"), IsSprinting = Animator.StringToHash("IsSprinting"), IsArmed = Animator.StringToHash("IsArmed"), IsAiming = Animator.StringToHash("IsAiming"), IsReloading = Animator.StringToHash("IsReloading"), IsFiring = Animator.StringToHash("IsFiring"),
            Mode = Animator.StringToHash("Mode"), Life = Animator.StringToHash("Life");
        /// <summary>Kurucu bu listeyle parametre açar. Mode ve Life; IsJumping, IsFalling, IsClimbing, IsSwimming, IsDiving, IsParachuting, IsInVehicle, IsKnocked ve IsDead'in yerine geçer (çelişen iki bayrak olamaz).</summary>
        public static readonly string[] Floats = { "MoveX", "MoveY", "Speed", "VerticalSpeed", "StrideRate", "OnceSpeed", "UpperSpeed", "Lean", "AimPitch", "AimYaw" }, Ints = { "Stance", "WeaponType", "Mode", "Life" }, Bools = { "Grounded", "IsMoving", "IsSprinting", "IsArmed", "IsAiming", "IsReloading", "IsFiring" };
    }

    /// <summary>
    /// Animator'ı süren tek yer. Durum seçimi AliAnimResolver'dan gelir; geçişler kodla, sabit süreli karışımla yapılır.
    /// Yürüyüş ağaçları arasında geçerken adım evresi korunur, klip baştan başlamaz.
    /// </summary>
    public class AliAnimatorDriver : AliModule
    {
        public const int Base = 0, Upper = 1, Recoil = 2, LeanLayer = 3, Aim = 4;
        public AliAnim Current { get; private set; }
        public AliUpper CurrentUpper { get; private set; }
        public bool PlayingOnce => m_OnceLeft > 0f;
        /// <summary>Nişan alma oranı 0..1 (AliTuning.aimTime sürede). Kamera ve gövde düzeltmesi de bunu kullanır.</summary>
        public float AimBlend { get; private set; }

        readonly Dictionary<string, float> m_Length = new Dictionary<string, float>();
        readonly Dictionary<AliAnim, int> m_Full = new Dictionary<AliAnim, int>(); readonly Dictionary<AliUpper, int> m_Up = new Dictionary<AliUpper, int>();
        static readonly int s_Rifle = Animator.StringToHash("Ali_Rifle_Fire"), s_Crouch = Animator.StringToHash("Ali_Crouch_Fire"), s_Prone = Animator.StringToHash("Ali_Prone_Fire"), s_Pistol = Animator.StringToHash("Ali_Pistol_Fire");
        static readonly int[] s_Hit = { Animator.StringToHash("Ali_Hit_F"), Animator.StringToHash("Ali_Hit_B"), Animator.StringToHash("Ali_Hit_L"), Animator.StringToHash("Ali_Hit_R") }; static readonly int s_Head = Animator.StringToHash("Ali_Hit_Head");
        float m_OnceLeft, m_UpperWeight; bool m_Locked, m_HoldLast; int m_ActionId = -1; Vector2 m_Pos; float m_Rate = 1f; bool m_Ready;

        public override void Init(AliContext c)
        {
            base.Init(c);
            foreach (AliAnim a in Enum.GetValues(typeof(AliAnim))) m_Full[a] = Animator.StringToHash(a.ToString());
            foreach (AliUpper a in Enum.GetValues(typeof(AliUpper))) m_Up[a] = Animator.StringToHash(a.ToString());
            m_Ready = c.Animator != null && c.Animator.runtimeAnimatorController != null;
            if (!m_Ready) { Debug.LogError("Ali: Animator Controller yok. Tools > Ali Character > Setup All çalıştırılmalı.", this); return; }
            c.Animator.applyRootMotion = false; foreach (var k in c.Animator.runtimeAnimatorController.animationClips) m_Length[k.name] = k.length;
            c.Animator.SetFloat(AliHash.StrideRate, 1f); c.Animator.SetFloat(AliHash.OnceSpeed, 1f); c.Animator.SetFloat(AliHash.UpperSpeed, 1f);
        }

        public float Length(AliAnim a) => AliAnimTable.Full.TryGetValue(a, out var i) && m_Length.TryGetValue(i.Clip, out float l) ? l : 0.5f;
        public float Length(AliUpper a) => AliAnimTable.Upper.TryGetValue(a, out var i) && m_Length.TryGetValue(i.Clip, out float l) ? l : 0.5f;

        /// <summary>Tek seferlik tam gövde klibi. locked: hareket girdisi yarıda kesmez. hold: son karede kalır (ölüm).</summary>
        public void PlayOnce(AliAnim a, float speed = 1f, bool locked = false, bool hold = false)
        {
            if (a == AliAnim.None || !m_Ready) return; var info = AliAnimTable.Full[a];
            C.Animator.SetFloat(AliHash.OnceSpeed, speed); C.Animator.CrossFadeInFixedTime(m_Full[a], info.Fade, Base, 0f);
            Current = a; m_OnceLeft = Mathf.Max(0.05f, Length(a) / Mathf.Max(0.01f, speed) - 0.1f); m_Locked = locked; m_HoldLast = hold;
        }
        public void PlayLoop(AliAnim a) { m_OnceLeft = 0f; m_HoldLast = false; Enter(a); }
        public void StopOnce() { m_OnceLeft = 0f; m_HoldLast = false; }
        public override void OnModeChanged(MoveMode from, MoveMode to) => m_OnceLeft = 0f;

        public void FireKick() { if (!m_Ready) return; int h = C.S.Weapon == WeaponClass.Pistol ? s_Pistol : C.S.Stance == Stance.Prone ? s_Prone : C.S.Stance == Stance.Crouch ? s_Crouch : s_Rifle; C.Animator.Play(h, Recoil, 0f); }
        public void Flinch(HitDirection d, bool head) { if (m_Ready) C.Animator.CrossFadeInFixedTime(head ? s_Head : s_Hit[(int)d], 0.04f, Recoil, 0f); }

        public void Tick(float dt)
        {
            if (!m_Ready) return; ref AliSnapshot s = ref C.S; var an = C.Animator;
            m_OnceLeft -= dt;
            if (m_OnceLeft > 0f && !m_Locked)
            {
                bool stops = Current == AliAnim.Run_Stop || Current == AliAnim.Rifle_Run_Stop || (Current >= AliAnim.Turn_L90 && Current <= AliAnim.Crouch_Turn_R180) || (Current >= AliAnim.Stand_To_Crouch && Current <= AliAnim.Crouch_To_Stand) || Current == AliAnim.Land_Light || Current == AliAnim.Rifle_Land;
                bool starts = Current == AliAnim.Run_Start || Current == AliAnim.Rifle_Run_Start || Current == AliAnim.Run_Turn180 || Current == AliAnim.Rifle_Run_Turn180;
                if ((stops && C.Wish != Vector2.zero) || (starts && (C.Wish == Vector2.zero || s.Stance != Stance.Stand))) m_OnceLeft = 0f;
            }
            if (m_OnceLeft <= 0f && !m_HoldLast) { AliAnim want = AliAnimResolver.Loop(s); if (want != Current) Enter(want); }

            Blend(dt);
            bool aimOk = (s.Aiming || s.Firing || C.Weapons.FireHold > 0f) && s.Gun && !s.Reloading; AimBlend = Mathf.MoveTowards(AimBlend, aimOk ? 1f : 0f, dt / Mathf.Max(0.02f, C.T.aimTime));
            an.SetFloat(AliHash.Speed, s.Speed); an.SetFloat(AliHash.VerticalSpeed, s.VerticalSpeed); an.SetFloat(AliHash.Lean, C.Lean.Value);
            float yaw = Mathf.DeltaAngle(C.Root.eulerAngles.y, C.Yaw); an.SetFloat(AliHash.AimPitch, Mathf.Clamp(-C.Pitch, -AliAnimTable.AimDownDeg, AliAnimTable.AimUpDeg)); an.SetFloat(AliHash.AimYaw, Mathf.Clamp(yaw, -AliAnimTable.AimSideDeg, AliAnimTable.AimSideDeg));
            an.SetInteger(AliHash.Stance, (int)s.Stance); an.SetInteger(AliHash.WeaponType, (int)s.Weapon); an.SetInteger(AliHash.Mode, (int)s.Mode); an.SetInteger(AliHash.Life, (int)s.Life);
            an.SetBool(AliHash.Grounded, s.Grounded); an.SetBool(AliHash.IsMoving, s.Moving); an.SetBool(AliHash.IsSprinting, s.Gait == Gait.Sprint && s.Moving); an.SetBool(AliHash.IsArmed, s.Armed); an.SetBool(AliHash.IsAiming, s.Aiming); an.SetBool(AliHash.IsReloading, s.Reloading); an.SetBool(AliHash.IsFiring, s.Firing);
            an.SetLayerWeight(LeanLayer, Mathf.Clamp01(Mathf.Abs(C.Lean.Value) * 20f)); an.SetLayerWeight(Aim, AimBlend); an.SetLayerWeight(Recoil, s.Able ? 1f : 0f);
            UpperBody(dt);
            if (C.Rig != null) C.Rig.Tick(dt);
        }

        void Enter(AliAnim a)
        {
            var info = AliAnimTable.Full[a]; var an = C.Animator;
            if (AliAnimResolver.IsLocomotion(a) && AliAnimResolver.IsLocomotion(Current))
            {
                var st = an.IsInTransition(Base) ? an.GetNextAnimatorStateInfo(Base) : an.GetCurrentAnimatorStateInfo(Base);
                an.CrossFade(m_Full[a], info.Fade / Mathf.Max(0.05f, st.length), Base, st.normalizedTime - Mathf.Floor(st.normalizedTime));       // aynı adım evresinden sürer
            }
            else an.CrossFadeInFixedTime(m_Full[a], info.Fade, Base, a == AliAnim.Ladder ? LadderRules.Phase(C.Ladder.Height) * Length(a) : 0f);
            Current = a;
        }

        void Blend(float dt)
        {
            ref AliSnapshot s = ref C.S; Vector2 p = Vector2.zero; float rate = 1f; Vector3 local = Quaternion.Inverse(C.Root.rotation) * C.Velocity; Vector2 d = new Vector2(local.x, local.z); bool sprint = s.Gait == Gait.Sprint;
            switch (s.Mode)
            {
                case MoveMode.Swim: p = C.Swim.Blend; rate = C.Swim.Rate; break;
                case MoveMode.Dive: p = C.Swim.Blend; rate = C.Swim.Rate; break;
                case MoveMode.Freefall: case MoveMode.Parachute: p = C.Parachute.Blend; break;
                case MoveMode.Ladder: rate = LadderRate(dt); break;
                case MoveMode.Air: p = d.sqrMagnitude > 1f ? d.normalized : Vector2.zero; break;
                case MoveMode.Ground:
                    GaitMap g = s.Life == LifeState.Knocked ? C.T.knocked : s.Stance == Stance.Prone ? C.T.prone : s.Stance == Stance.Crouch ? C.T.crouch : s.LongGun ? C.T.rifle : C.T.unarmed;
                    float v = s.Speed; if (s.Stance == Stance.Prone && v < 0.1f && C.Motor.ProneTurn != 0f) { v = 0.4f * Mathf.Abs(C.Motor.ProneTurn); d = new Vector2(C.Motor.ProneTurn, 0f); }
                    g.Sample(v, d.x, d.y, sprint, out p.x, out p.y, out rate);
                    if (Current == AliAnim.Loco_Wounded) rate = Mathf.Clamp(v / 1.17f, 0.5f, 2f);
                    break;
            }
            float k = AliMath.Damp(s.Mode == MoveMode.Ground ? 16f : 6f, dt); m_Pos = Vector2.Lerp(m_Pos, p, k); m_Rate = s.Mode == MoveMode.Ladder ? rate : Mathf.Lerp(m_Rate, rate, k);
            C.Animator.SetFloat(AliHash.MoveX, m_Pos.x); C.Animator.SetFloat(AliHash.MoveY, m_Pos.y); C.Animator.SetFloat(AliHash.StrideRate, m_Rate);
        }

        /// <summary>Merdiven klibinin evresi yüksekliğe kilitlenir: durunca durur, inerken geri oynar.</summary>
        float LadderRate(float dt)
        {
            int id = m_Full[AliAnim.Ladder]; var a = C.Animator.IsInTransition(Base) ? C.Animator.GetNextAnimatorStateInfo(Base) : C.Animator.GetCurrentAnimatorStateInfo(Base); float want = LadderRules.Phase(C.Ladder.Height);
            return LadderRules.Rate(C.Ladder.Speed, Length(AliAnim.Ladder), want, a.shortNameHash == id ? Mathf.Repeat(a.normalizedTime, 1f) : want, dt);
        }

        void UpperBody(float dt)
        {
            AliSnapshot s = C.S; if (C.Weapons.FireHold > 0f) s.Firing = true;                 // ateşten sonra silah kısa süre omuzda kalır
            AliUpper want = PlayingOnce && m_Locked && s.Action == UpperAction.None && s.Stance == Stance.Prone ? AliUpper.None : AliAnimResolver.Upper(s); bool again = s.Action != UpperAction.None && C.Weapons.ActionId != m_ActionId;
            if (want != AliUpper.None && (want != CurrentUpper || again))
            {
                var info = AliAnimTable.Upper[want]; C.Animator.SetFloat(AliHash.UpperSpeed, info.Loop ? 1f : Length(want) / Mathf.Max(0.05f, C.Weapons.ActionLength));
                float start = s.Action != UpperAction.None ? C.Weapons.ActionProgress * Length(want) : 0f; C.Animator.CrossFadeInFixedTime(m_Up[want], m_UpperWeight < 0.05f ? 0f : info.Fade, Upper, start);       // duruş değişse de şarjör kaldığı yerden sürer
            }
            CurrentUpper = want; m_ActionId = C.Weapons.ActionId;
            m_UpperWeight = Mathf.MoveTowards(m_UpperWeight, want == AliUpper.None ? 0f : 1f, dt / 0.12f); C.Animator.SetLayerWeight(Upper, AliMath.Smooth(m_UpperWeight));
        }
    }
}
