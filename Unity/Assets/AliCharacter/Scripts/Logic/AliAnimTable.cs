using System;
using System.Collections.Generic;

namespace AliCharacter
{
    /// <summary>Tam gövde (Base Layer) durumları. Animator durum adları bu adlarla birebir aynıdır.</summary>
    public enum AliAnim
    {
        None,
        Loco_Unarmed, Loco_Rifle, Loco_Crouch, Loco_Prone, Loco_Wounded, Loco_Knocked,
        Jump_Start, Jump_Run, Jump_Air, Fall, Rifle_Jump_Start, Rifle_Jump_Air, Land_Light, Land_Hard, Land_Roll, Rifle_Land,
        Run_Start, Run_Stop, Run_Turn180, Rifle_Run_Start, Rifle_Run_Stop, Rifle_Run_Turn180,
        Turn_L90, Turn_R90, Turn_L180, Turn_R180, Rifle_Turn_L90, Rifle_Turn_R90, Rifle_Turn_L180, Rifle_Turn_R180, Crouch_Turn_L90, Crouch_Turn_R90, Crouch_Turn_L180, Crouch_Turn_R180,
        Stand_To_Crouch, Crouch_To_Stand, Stand_To_Prone, Prone_To_Stand, Crouch_To_Prone, Prone_To_Crouch,
        Vault, Window, Climb_Onto, Climb_Wall, Climb_Low, Ledge_Up, Hang_Idle, Ladder,
        Swim, Dive, Dive_Start, Water_Jump, Water_Exit,
        Plane_Idle, Plane_Jump, Freefall, Para_Open, Para, Para_Land,
        Seat_Enter, Seat_Exit, Drive, Passenger, Passenger_Aim, Seat_Switch,
        Knock_Down, Knocked_GetUp, Revive, Hit_Heavy, Death_Forward, Death_Back, Death_Left, Death_Right, Death_Knees
    }

    /// <summary>Üst gövde katmanı durumları.</summary>
    public enum AliUpper
    {
        None, Rifle_Ready, Rifle_Aim, Crouch_Aim, Prone_Aim, Pistol_Ready, Pistol_Aim,
        Rifle_Reload, Rifle_Reload_Empty, Crouch_Reload, Prone_Reload, Pistol_Reload, Pistol_Reload_Empty,
        Rifle_Equip, Rifle_Holster, Pistol_Equip, Pistol_Holster, Knife_Slash, Knife_Stab, Knife_Attack, Throw, Heal, Pickup, Crouch_Pickup, Prone_Pickup, Open, Interact, Inspect
    }

    public struct AnimInfo { public string Clip; public float Fade; public bool Loop; public AnimInfo(string clip, float fade, bool loop) { Clip = clip; Fade = fade; Loop = loop; } }

    /// <summary>Blend Tree çocuğu: klip ve ağaçtaki yeri (Place 0: klibin doğal hızı kullanılır, yön X/Y'den).</summary>
    public struct TreeChild { public string Clip; public float X, Y; public bool Natural; public float Rate; public TreeChild(string c, float x, float y, bool natural = false, float rate = 1f) { Clip = c; X = x; Y = y; Natural = natural; Rate = rate; } }

    /// <summary>Durum → klip tablosu. Editor'deki Animator kurucusu ve oyun aynı tabloyu kullanır; adlar ayrışamaz.</summary>
    public static class AliAnimTable
    {
        public const float FastCrawlPlace = 0.9f;
        public static readonly Dictionary<AliAnim, AnimInfo> Full = new Dictionary<AliAnim, AnimInfo>();
        public static readonly Dictionary<AliAnim, TreeChild[]> Trees = new Dictionary<AliAnim, TreeChild[]>();
        public static readonly Dictionary<AliUpper, AnimInfo> Upper = new Dictionary<AliUpper, AnimInfo>();
        /// <summary>Toplamalı katmanlar: ilk kare başvuru pozudur.</summary>
        public static readonly string[] RecoilClips = { "Ali_Rifle_Fire", "Ali_Crouch_Fire", "Ali_Prone_Fire", "Ali_Pistol_Fire", "Ali_Hit_F", "Ali_Hit_B", "Ali_Hit_L", "Ali_Hit_R", "Ali_Hit_Head" };
        public static readonly string[] LeanClips = { "Ali_Lean_L", "Ali_Lean_R" };
        public static readonly string[] AimClips = { "Ali_Aim_Up", "Ali_Aim_Down", "Ali_Aim_Left", "Ali_Aim_Right" };
        /// <summary>Aim_* kliplerinin gövdeyi döndürdüğü açı.</summary>
        public const float AimUpDeg = 55f, AimDownDeg = 50f, AimSideDeg = 50f;

        static void F(AliAnim a, float fade = 0.1f, bool loop = false, string clip = null) => Full[a] = new AnimInfo(clip ?? "Ali_" + a, fade, loop);
        static void U(AliUpper a, float fade = 0.1f, bool loop = false, string clip = null) => Upper[a] = new AnimInfo(clip ?? "Ali_" + a, fade, loop);

        static TreeChild[] Gaits(string idle, string walk, string run, string sprint, float sprintPlace = 0f)
        {
            var l = new List<TreeChild> { new TreeChild(idle, 0, 0) };
            foreach (string p in new[] { walk, run })
            {
                if (p == null) continue;
                for (int i = 0; i < 8; i++) { GaitRing.Direction(i, out float x, out float y); l.Add(new TreeChild(p + "_" + GaitRing.Suffix[i], x, y, true)); }
            }
            if (sprint != null) l.Add(sprintPlace > 0f ? new TreeChild(sprint, 0, sprintPlace) : new TreeChild(sprint, 0, 1, true));
            return l.ToArray();
        }

        static AliAnimTable()
        {
            F(AliAnim.Loco_Unarmed, 0.12f, true, "Ali_Idle"); Trees[AliAnim.Loco_Unarmed] = Gaits("Ali_Idle", "Ali_Walk", "Ali_Run", "Ali_Sprint_F");
            F(AliAnim.Loco_Rifle, 0.12f, true, "Ali_Rifle_Idle"); Trees[AliAnim.Loco_Rifle] = Gaits("Ali_Rifle_Idle", "Ali_Rifle_Walk", "Ali_Rifle_Run", "Ali_Rifle_Sprint_F");
            F(AliAnim.Loco_Crouch, 0.13f, true, "Ali_Crouch_Idle"); Trees[AliAnim.Loco_Crouch] = Gaits("Ali_Crouch_Idle", "Ali_Crouch_Walk", null, null);
            F(AliAnim.Loco_Prone, 0.14f, true, "Ali_Prone_Idle"); Trees[AliAnim.Loco_Prone] = Gaits("Ali_Prone_Idle", "Ali_Prone_Crawl", null, "Ali_Prone_Crawl_Fast", FastCrawlPlace);
            F(AliAnim.Loco_Wounded, 0.15f, true, "Ali_Wounded_Walk");
            F(AliAnim.Loco_Knocked, 0.15f, true, "Ali_Knocked_Idle");
            Trees[AliAnim.Loco_Knocked] = new[] { new TreeChild("Ali_Knocked_Idle", 0, 0), new TreeChild("Ali_Knocked_Crawl_F", 0, 1, true), new TreeChild("Ali_Knocked_Crawl_B", 0, -1, true), new TreeChild("Ali_Knocked_Crawl_L", -1, 0, true), new TreeChild("Ali_Knocked_Crawl_R", 1, 0, true) };

            F(AliAnim.Jump_Start, 0.06f); F(AliAnim.Jump_Run, 0.08f); F(AliAnim.Fall, 0.2f, true);
            F(AliAnim.Jump_Air, 0.12f, true);
            Trees[AliAnim.Jump_Air] = new[] { new TreeChild("Ali_Jump_Air", 0, 0), new TreeChild("Ali_Jump_Air", 0, 1), new TreeChild("Ali_Jump_Air_B", 0, -1), new TreeChild("Ali_Jump_Air_L", -1, 0), new TreeChild("Ali_Jump_Air_R", 1, 0) };
            F(AliAnim.Rifle_Jump_Start, 0.06f); F(AliAnim.Rifle_Jump_Air, 0.12f, true); F(AliAnim.Land_Light, 0.06f); F(AliAnim.Land_Hard, 0.06f); F(AliAnim.Land_Roll, 0.08f); F(AliAnim.Rifle_Land, 0.06f);
            foreach (AliAnim a in new[] { AliAnim.Run_Start, AliAnim.Run_Stop, AliAnim.Run_Turn180, AliAnim.Rifle_Run_Start, AliAnim.Rifle_Run_Stop, AliAnim.Rifle_Run_Turn180 }) F(a, 0.08f);
            for (AliAnim a = AliAnim.Turn_L90; a <= AliAnim.Crouch_Turn_R180; a++) F(a, 0.1f);
            for (AliAnim a = AliAnim.Stand_To_Crouch; a <= AliAnim.Prone_To_Crouch; a++) F(a, 0.1f);
            for (AliAnim a = AliAnim.Vault; a <= AliAnim.Ledge_Up; a++) F(a, 0.1f);
            F(AliAnim.Hang_Idle, 0.12f, true); F(AliAnim.Ladder, 0.12f, true);

            F(AliAnim.Swim, 0.15f, true, "Ali_Swim_Idle");
            Trees[AliAnim.Swim] = new[] { new TreeChild("Ali_Swim_Idle", 0, 0), new TreeChild("Ali_Swim_F", 0, 1), new TreeChild("Ali_Swim_Fast", 0, 2), new TreeChild("Ali_Swim_B", 0, -1), new TreeChild("Ali_Swim_L", -1, 0), new TreeChild("Ali_Swim_R", 1, 0) };
            F(AliAnim.Dive, 0.18f, true, "Ali_Dive_Idle");   // Y ileri, X dikey (−1 aşağı, +1 yukarı)
            Trees[AliAnim.Dive] = new[] { new TreeChild("Ali_Dive_Idle", 0, 0), new TreeChild("Ali_Swim_F", 0, 1), new TreeChild("Ali_Dive_Down", -1, 1), new TreeChild("Ali_Dive_Up", 1, 1), new TreeChild("Ali_Dive_Down", -1, 0), new TreeChild("Ali_Dive_Up", 1, 0) };
            F(AliAnim.Dive_Start, 0.12f); F(AliAnim.Water_Jump, 0.08f); F(AliAnim.Water_Exit, 0.12f);

            F(AliAnim.Plane_Idle, 0.2f, true, "Ali_Plane_Sit"); F(AliAnim.Plane_Jump, 0.1f); F(AliAnim.Freefall, 0.25f, true);
            Trees[AliAnim.Freefall] = new[] { new TreeChild("Ali_Freefall", 0, 0), new TreeChild("Ali_Freefall_Glide", 0, 1), new TreeChild("Ali_Freefall_Dive", 0, -1), new TreeChild("Ali_Freefall_L", -1, 0), new TreeChild("Ali_Freefall_R", 1, 0) };
            F(AliAnim.Para_Open, 0.1f); F(AliAnim.Para, 0.2f, true, "Ali_Para_Idle"); F(AliAnim.Para_Land, 0.08f);
            Trees[AliAnim.Para] = new[] { new TreeChild("Ali_Para_Idle", 0, 0), new TreeChild("Ali_Para_F", 0, 1), new TreeChild("Ali_Para_Brake", 0, -1), new TreeChild("Ali_Para_L", -1, 0), new TreeChild("Ali_Para_R", 1, 0) };

            F(AliAnim.Seat_Enter, 0.12f); F(AliAnim.Seat_Exit, 0.12f); F(AliAnim.Drive, 0.2f, true); F(AliAnim.Passenger, 0.2f, true); F(AliAnim.Passenger_Aim, 0.15f, true); F(AliAnim.Seat_Switch, 0.15f);
            F(AliAnim.Knock_Down, 0.08f); F(AliAnim.Knocked_GetUp, 0.1f); F(AliAnim.Revive, 0.15f); F(AliAnim.Hit_Heavy, 0.05f);
            for (AliAnim a = AliAnim.Death_Forward; a <= AliAnim.Death_Knees; a++) F(a, 0.08f);

            U(AliUpper.Rifle_Ready, 0.12f, true, "Ali_Rifle_Idle"); U(AliUpper.Rifle_Aim, 0.15f, true); U(AliUpper.Crouch_Aim, 0.15f, true); U(AliUpper.Prone_Aim, 0.15f, true);
            U(AliUpper.Pistol_Ready, 0.12f, true, "Ali_Pistol_Idle"); U(AliUpper.Pistol_Aim, 0.15f, true);
            for (AliUpper a = AliUpper.Rifle_Reload; a <= AliUpper.Knife_Attack; a++) U(a);
            U(AliUpper.Throw); U(AliUpper.Heal, 0.12f, false, "Ali_Heal_Use"); U(AliUpper.Pickup); U(AliUpper.Crouch_Pickup); U(AliUpper.Prone_Pickup); U(AliUpper.Open); U(AliUpper.Interact); U(AliUpper.Inspect, 0.15f);
        }

        public static IEnumerable<string> AllClips()
        {
            foreach (var f in Full.Values) yield return f.Clip;
            foreach (var t in Trees.Values) foreach (var c in t) yield return c.Clip;
            foreach (var u in Upper.Values) yield return u.Clip;
            foreach (string s in RecoilClips) yield return s;
            foreach (string s in LeanClips) yield return s;
            foreach (string s in AimClips) yield return s;
        }
    }

    /// <summary>Hâlden animasyon seçimi. Tek yerde ve yan etkisiz; geçişler oyunda sabit süreli karışımla yapılır (Has Exit Time yok, tuş gecikmesi yok).</summary>
    public static class AliAnimResolver
    {
        /// <summary>Tek seferlik klip oynamıyorken görünmesi gereken döngü.</summary>
        public static AliAnim Loop(in AliSnapshot s)
        {
            switch (s.Mode)
            {
                case MoveMode.Swim: return AliAnim.Swim;
                case MoveMode.Dive: return AliAnim.Dive;
                case MoveMode.Plane: return AliAnim.Plane_Idle;
                case MoveMode.Freefall: return AliAnim.Freefall;
                case MoveMode.Parachute: return AliAnim.Para;
                case MoveMode.Vehicle: return s.Driver ? AliAnim.Drive : s.LongGun && (s.Aiming || s.Firing || s.Reloading) ? AliAnim.Passenger_Aim : AliAnim.Passenger;
                case MoveMode.Parkour: return AliAnim.Hang_Idle;
                case MoveMode.Ladder: return AliAnim.Ladder;
            }
            if (s.Life == LifeState.Knocked) return AliAnim.Loco_Knocked;
            bool rifle = s.LongGun;
            if (s.Mode == MoveMode.Air) return rifle ? AliAnim.Rifle_Jump_Air : s.VerticalSpeed < -7f ? AliAnim.Fall : AliAnim.Jump_Air;
            if (s.Stance == Stance.Prone) return AliAnim.Loco_Prone;
            if (s.Stance == Stance.Crouch) return AliAnim.Loco_Crouch;
            if (rifle) return AliAnim.Loco_Rifle;
            if (s.Life == LifeState.Injured && s.Gait == Gait.Walk && s.Moving && !s.Armed && s.DirY > 0.7f) return AliAnim.Loco_Wounded;
            return AliAnim.Loco_Unarmed;
        }

        public static bool IsLocomotion(AliAnim a) => a >= AliAnim.Loco_Unarmed && a <= AliAnim.Loco_Knocked;

        public static AliUpper Upper(in AliSnapshot s)
        {
            bool seat = s.Mode == MoveMode.Vehicle && !s.Driver;
            if (!s.Able || s.Reviving || !(s.Mode == MoveMode.Ground || s.Mode == MoveMode.Air || seat)) return AliUpper.None;
            bool pistol = s.Weapon == WeaponClass.Pistol; bool prone = s.Stance == Stance.Prone && !seat, crouch = s.Stance == Stance.Crouch && !seat;
            switch (s.Action)
            {
                case UpperAction.Reload: return prone ? AliUpper.Prone_Reload : pistol ? AliUpper.Pistol_Reload : crouch ? AliUpper.Crouch_Reload : AliUpper.Rifle_Reload;
                case UpperAction.ReloadEmpty: return prone ? AliUpper.Prone_Reload : pistol ? AliUpper.Pistol_Reload_Empty : crouch ? AliUpper.Crouch_Reload : AliUpper.Rifle_Reload_Empty;
                case UpperAction.Equip: return s.LongGun ? AliUpper.Rifle_Equip : AliUpper.Pistol_Equip;
                case UpperAction.Holster: return s.LongGun ? AliUpper.Rifle_Holster : AliUpper.Pistol_Holster;
                case UpperAction.Pickup: return prone ? AliUpper.Prone_Pickup : crouch ? AliUpper.Crouch_Pickup : AliUpper.Pickup;
                case UpperAction.Heal: return AliUpper.Heal;
                case UpperAction.Open: return AliUpper.Open;
                case UpperAction.Interact: return AliUpper.Interact;
                case UpperAction.Throw: return AliUpper.Throw;
                case UpperAction.MeleeSlash: return AliUpper.Knife_Slash;
                case UpperAction.MeleeStab: return AliUpper.Knife_Stab;
                case UpperAction.MeleeAttack: return AliUpper.Knife_Attack;
                case UpperAction.Inspect: return AliUpper.Inspect;
            }
            if (!s.Gun) return AliUpper.None;
            bool aim = s.Aiming || s.Firing;
            if (prone) return s.Moving ? AliUpper.None : AliUpper.Prone_Aim;
            if (pistol) return aim ? AliUpper.Pistol_Aim : AliUpper.Pistol_Ready;
            if (seat) return AliUpper.None;                      // Passenger_Aim tam gövde klibidir
            if (crouch) return AliUpper.Crouch_Aim;
            return aim ? AliUpper.Rifle_Aim : AliUpper.None;     // tüfekli yürüyüş/koşu kliplerinde kollar zaten silahtadır
        }

        /// <summary>Sol el silahtaki hedefe ne kadar bağlı (el IK). Şarjör, çekme, sürünme ve bıçakta bırakır.</summary>
        public static float LeftHandWeight(in AliSnapshot s)
        {
            if (!s.Gun || !AliRules.WeaponVisibleInHand(s) || (s.Stance == Stance.Prone && s.Moving && s.Mode == MoveMode.Ground)) return 0f;
            return s.Action == UpperAction.None ? 1f : 0f;
        }

        public static AliAnim StanceChange(Stance from, Stance to)
        {
            if (from == Stance.Stand) return to == Stance.Crouch ? AliAnim.Stand_To_Crouch : to == Stance.Prone ? AliAnim.Stand_To_Prone : AliAnim.None;
            if (from == Stance.Crouch) return to == Stance.Stand ? AliAnim.Crouch_To_Stand : to == Stance.Prone ? AliAnim.Crouch_To_Prone : AliAnim.None;
            return to == Stance.Stand ? AliAnim.Prone_To_Stand : to == Stance.Crouch ? AliAnim.Prone_To_Crouch : AliAnim.None;
        }

        public static AliAnim Turn(in AliSnapshot s, float degrees)
        {
            if (s.Stance == Stance.Prone) return AliAnim.None;
            int i = (degrees > 0f ? 1 : 0) + (Math.Abs(degrees) > 135f ? 2 : 0);   // + sağa
            return (s.Stance == Stance.Crouch ? AliAnim.Crouch_Turn_L90 : s.LongGun ? AliAnim.Rifle_Turn_L90 : AliAnim.Turn_L90) + i;
        }

        public static AliAnim Death(HitDirection from, bool onKnees) => onKnees ? AliAnim.Death_Knees : from == HitDirection.Front ? AliAnim.Death_Back : from == HitDirection.Back ? AliAnim.Death_Forward : from == HitDirection.Left ? AliAnim.Death_Right : AliAnim.Death_Left;

        public static AliAnim Land(LandKind k, bool rifle) => k == LandKind.Hard ? AliAnim.Land_Hard : k == LandKind.Roll ? AliAnim.Land_Roll : rifle ? AliAnim.Rifle_Land : AliAnim.Land_Light;
    }

    /// <summary>Engel ölçüsünden hareket seçimi.</summary>
    public enum ParkourKind { None, StepUp, Vault, Window, ClimbLow, ClimbOnto, ClimbWall, LedgeHang }
    [Serializable]
    public sealed class ParkourRules
    {
        public float stepHeight = 0.4f, vaultMin = 0.5f, vaultMax = 1.25f, thinDepth = 0.75f, lowMax = 1.35f, ontoMax = 2.05f, wallMax = 2.75f, hangMax = 3.15f, windowHeadroom = 1.45f, standHeadroom = 1.8f, crouchHeadroom = 1.25f;

        /// <param name="height">Engelin üstü (tabandan).</param>
        /// <param name="depth">Engelin kalınlığı.</param>
        /// <param name="above">Engelin üstünde tavana kadar boşluk.</param>
        /// <param name="farDrop">Arkada zemin var mı ve ne kadar aşağıda (engelin üstünden; negatif: yok).</param>
        public ParkourKind Choose(float height, float depth, float above, float farDrop, bool running)
        {
            if (height <= stepHeight) return ParkourKind.None;
            bool thin = depth <= thinDepth && farDrop > height * 0.45f && farDrop < 4.5f;
            if (above < windowHeadroom) return thin && height <= vaultMax && above >= 0.75f ? ParkourKind.Window : above >= crouchHeadroom && height <= ontoMax ? ParkourKind.ClimbOnto : ParkourKind.None;
            if (thin && height >= vaultMin && height <= vaultMax) return ParkourKind.Vault;
            if (height <= lowMax) return ParkourKind.ClimbLow;
            if (height <= ontoMax) return ParkourKind.ClimbOnto;
            if (height <= wallMax) return ParkourKind.ClimbWall;
            return height <= hangMax ? ParkourKind.LedgeHang : ParkourKind.None;
        }
    }
}
