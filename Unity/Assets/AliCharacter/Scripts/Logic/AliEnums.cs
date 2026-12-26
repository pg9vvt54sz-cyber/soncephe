namespace AliCharacter
{
    // Duruş, hız, ortam, sağlık ve silah birbirinden bağımsız tutulur; görünen tek durum (AliState) bunlardan türetilir.
    public enum Stance { Stand, Crouch, Prone }
    public enum Gait { Idle, Walk, Run, Sprint }
    public enum MoveMode { Ground, Air, Parkour, Swim, Dive, Plane, Freefall, Parachute, Vehicle, Ladder }
    public enum LifeState { Healthy, Injured, Knocked, Dead }
    public enum WeaponClass { Unarmed, Pistol, Rifle, SMG, Shotgun, Sniper, LMG, Melee, Throwable }
    public enum UpperAction { None, Reload, ReloadEmpty, Equip, Holster, Pickup, Heal, Interact, Open, Throw, MeleeSlash, MeleeStab, Inspect, Revive, MeleeAttack }
    public enum HitDirection { Front, Back, Left, Right }

    public enum AliState
    {
        Standing, Walking, Running, Sprinting, Crouching, Prone, Crawling, Jumping, Falling, Landing, Vaulting, Climbing,
        Swimming, Diving, Freefall, Parachuting, Driving, Passenger, Injured, Knocked, Reviving, Dead
    }

    public enum AliButton
    {
        Sprint, AutoRun, FireRight, FireLeft, Aim, Scope, Crouch, Prone, Jump, Climb, LeanLeft, LeanRight, Reload, SwitchWeapon,
        Holster, PickUp, Vehicle, ChangeSeat, Dive, Surface, Parachute, FreeLook, Heal, Throw, Melee, Revive, ShoulderSwap, Count
    }

    /// <summary>Karakterin o anki hâli. Kurallar ve animasyon seçimi yalnız buna bakar; Unity'ye bağlı değildir.</summary>
    public struct AliSnapshot
    {
        public Stance Stance; public Gait Gait; public MoveMode Mode; public LifeState Life; public WeaponClass Weapon; public UpperAction Action;
        /// <summary>Yerel hareket yönü (birim ya da sıfır): X sağ, Y ileri.</summary>
        public float DirX, DirY;
        public float Speed, VerticalSpeed;
        public bool Grounded, Aiming, Firing, Driver, Climbing, Hanging, Landing, Reviving;

        public bool Moving => Speed > 0.12f;
        public bool Armed => Weapon != WeaponClass.Unarmed;
        public bool LongGun => Weapon >= WeaponClass.Rifle && Weapon <= WeaponClass.LMG;
        public bool Gun => LongGun || Weapon == WeaponClass.Pistol;
        public bool Reloading => Action == UpperAction.Reload || Action == UpperAction.ReloadEmpty;
        public bool Alive => Life != LifeState.Dead;
        public bool Able => Life == LifeState.Healthy || Life == LifeState.Injured;
    }
}
