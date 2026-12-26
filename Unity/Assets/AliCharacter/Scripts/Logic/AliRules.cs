using System;

namespace AliCharacter
{
    /// <summary>İzinler tek yerde: hangi durumda ne yapılabilir. Uyumsuz iki durum buradan geçemez.</summary>
    public static class AliRules
    {
        public static bool CanMove(in AliSnapshot s) => s.Alive && s.Mode != MoveMode.Parkour && s.Mode != MoveMode.Vehicle && s.Mode != MoveMode.Plane && s.Mode != MoveMode.Ladder && !s.Reviving;

        /// <summary>Depar hızı. Çömelme ve yatmada da geçerlidir ama duruşu asla değiştirmez.</summary>
        public static bool CanSprint(in AliSnapshot s) =>
            s.Able && !s.Aiming && !s.Firing && s.DirY > 0.55f && (s.Mode == MoveMode.Ground || s.Mode == MoveMode.Air || s.Mode == MoveMode.Swim || s.Mode == MoveMode.Dive)
            && s.Action != UpperAction.Heal && s.Action != UpperAction.Pickup && s.Action != UpperAction.Open;

        public static bool CanJump(in AliSnapshot s) => s.Able && s.Mode == MoveMode.Ground && s.Grounded && s.Stance == Stance.Stand && !s.Reviving;
        public static bool CanParkour(in AliSnapshot s) => s.Able && (s.Mode == MoveMode.Ground || s.Mode == MoveMode.Air || s.Mode == MoveMode.Swim) && s.Stance != Stance.Prone && !s.Reviving;
        public static bool CanLadder(in AliSnapshot s) => CanParkour(s);
        public static bool CanChangeStance(in AliSnapshot s) => s.Able && s.Mode == MoveMode.Ground && s.Grounded && !s.Reviving;

        static bool HandsFree(in AliSnapshot s) => s.Able && !s.Reviving && (s.Mode == MoveMode.Ground || s.Mode == MoveMode.Air || (s.Mode == MoveMode.Vehicle && !s.Driver));
        public static bool CanUseWeapon(in AliSnapshot s) => HandsFree(s) && s.Armed;
        public static bool CanAim(in AliSnapshot s) => HandsFree(s) && s.Gun && (s.Action == UpperAction.None || s.Action == UpperAction.Inspect);
        public static bool CanFire(in AliSnapshot s) => HandsFree(s) && s.Gun && (s.Action == UpperAction.None || s.Action == UpperAction.Inspect) && !(s.Stance == Stance.Prone && s.Moving);
        public static bool CanReload(in AliSnapshot s) => HandsFree(s) && s.Gun && s.Action == UpperAction.None;
        public static bool CanSwitch(in AliSnapshot s) => HandsFree(s) && s.Action != UpperAction.Equip && s.Action != UpperAction.Holster && s.Action != UpperAction.Pickup;
        public static bool CanPickUp(in AliSnapshot s) => s.Able && s.Mode == MoveMode.Ground && s.Action == UpperAction.None && !s.Reviving;
        public static bool CanHeal(in AliSnapshot s) => s.Able && (s.Mode == MoveMode.Ground || (s.Mode == MoveMode.Vehicle && !s.Driver)) && s.Action == UpperAction.None && !s.Reviving;
        public static bool CanLean(in AliSnapshot s) => s.Able && s.Mode == MoveMode.Ground && s.Stance != Stance.Prone && s.Gait != Gait.Sprint && !s.Reviving;
        public static bool CanRevive(in AliSnapshot s) => s.Able && s.Mode == MoveMode.Ground && s.Action == UpperAction.None;
        public static bool WeaponVisibleInHand(in AliSnapshot s) => s.Able && s.Armed && (s.Mode == MoveMode.Ground || s.Mode == MoveMode.Air || (s.Mode == MoveMode.Vehicle && !s.Driver));
        /// <summary>Bu ortamlarda silah sırta alınır; çıkınca eski silah geri gelir.</summary>
        public static bool MustStow(MoveMode m, bool driver) => m == MoveMode.Swim || m == MoveMode.Dive || m == MoveMode.Parkour || m == MoveMode.Plane || m == MoveMode.Freefall || m == MoveMode.Parachute || m == MoveMode.Ladder || (m == MoveMode.Vehicle && driver);

        /// <summary>Duruş düğmesi: aynı duruşa ikinci basış ayağa kaldırır. Tavan alçaksa (maxStance) o kadar kalkılır.</summary>
        public static Stance Press(Stance now, AliButton button, Stance highestFit)
        {
            Stance want = button == AliButton.Crouch ? (now == Stance.Crouch ? Stance.Stand : Stance.Crouch)
                        : button == AliButton.Prone ? (now == Stance.Prone ? Stance.Stand : Stance.Prone)
                        : button == AliButton.Jump || button == AliButton.Climb ? (now == Stance.Prone ? Stance.Crouch : Stance.Stand)
                        : now;                                   // depar dahil öbür düğmeler duruşa dokunmaz
            return want < highestFit ? highestFit : want;
        }

        public static AliState Describe(in AliSnapshot s)
        {
            if (s.Life == LifeState.Dead) return AliState.Dead;
            if (s.Life == LifeState.Knocked) return AliState.Knocked;
            if (s.Reviving) return AliState.Reviving;
            switch (s.Mode)
            {
                case MoveMode.Vehicle: return s.Driver ? AliState.Driving : AliState.Passenger;
                case MoveMode.Swim: return AliState.Swimming;
                case MoveMode.Dive: return AliState.Diving;
                case MoveMode.Freefall: return AliState.Freefall;
                case MoveMode.Parachute: return AliState.Parachuting;
                case MoveMode.Plane: return AliState.Standing;
                case MoveMode.Ladder: return AliState.Climbing;
                case MoveMode.Parkour: return s.Climbing || s.Hanging ? AliState.Climbing : AliState.Vaulting;
                case MoveMode.Air: return s.VerticalSpeed > 0f ? AliState.Jumping : AliState.Falling;
            }
            if (s.Landing) return AliState.Landing;
            if (s.Stance == Stance.Prone) return s.Moving ? AliState.Crawling : AliState.Prone;
            if (s.Stance == Stance.Crouch) return AliState.Crouching;
            if (!s.Moving) return s.Life == LifeState.Injured ? AliState.Injured : AliState.Standing;
            return s.Gait == Gait.Sprint ? AliState.Sprinting : s.Gait == Gait.Walk ? AliState.Walking : AliState.Running;
        }
    }

    /// <summary>Düşme: yükseklikten hasar ve iniş türü.</summary>
    public enum LandKind { None, Light, Hard, Roll }
    [Serializable]
    public sealed class FallRules
    {
        public float softHeight = 0.7f, hardHeight = 3.6f, safeHeight = 5f, lethalHeight = 17f, rollSpeed = 3.8f;
        public float Damage(float h) => h <= safeHeight ? 0f : h >= lethalHeight ? 1000f : 100f * (float)Math.Pow((h - safeHeight) / (lethalHeight - safeHeight), 1.25);
        public LandKind Kind(float h, float speed) => h < softHeight ? LandKind.None : h < hardHeight ? LandKind.Light : speed > rollSpeed && h < safeHeight + 3f ? LandKind.Roll : LandKind.Hard;
    }

    /// <summary>Sağa/sola eğilme. Basılı tutma ya da aç-kapa; joystick'in sağ-solundan bağımsızdır.</summary>
    public sealed class LeanLogic
    {
        public bool Toggle;
        public float Time = 0.15f;
        public float Value { get; private set; }
        public int Side { get; private set; }

        public void Tick(bool leftDown, bool rightDown, bool leftHeld, bool rightHeld, bool allowed, float roomLeft, float roomRight, float dt)
        {
            if (!allowed) Side = 0;
            else if (Toggle) { if (leftDown) Side = Side == -1 ? 0 : -1; if (rightDown) Side = Side == 1 ? 0 : 1; }
            else Side = leftHeld == rightHeld ? 0 : leftHeld ? -1 : 1;
            float want = Side < 0 ? -Clamp01(roomLeft) : Side > 0 ? Clamp01(roomRight) : 0f, step = dt / Math.Max(0.02f, Time);
            Value = Math.Abs(want - Value) <= step ? want : Value + Math.Sign(want - Value) * step;
        }
        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
