using System;
using UnityEngine;

namespace AliCharacter
{
    public enum AliScopeType { Iron, RedDot, Holo, X2, X3, X4, X6, X8 }
    public enum AliStowSlot { Back, Hip, Hidden }

    /// <summary>Bir elin silah üstündeki ölçülmüş yeri (silah uzayı: kabza orijin, +Z namlu, +Y yukarı).</summary>
    [Serializable]
    public struct AliHandGrip
    {
        public bool valid; public Vector3 wrist; public Quaternion rotation;
        [Tooltip("15 parmak kemiği (başparmak→serçe, 3'er)")] public Quaternion[] fingers; [Tooltip("Tetikten çekili işaret parmağı")] public Quaternion[] indexOff;
    }

    /// <summary>Bir silahın bütün bilgisi: tutuş, atış, tepme, şarjör. Yeni silah eklemek için kod gerekmez.</summary>
    [CreateAssetMenu(menuName = "Ali Character/Weapon", fileName = "Weapon")]
    public class AliWeaponDefinition : ScriptableObject
    {
        public string displayName = "Silah"; public WeaponClass weaponClass = WeaponClass.Rifle; public GameObject prefab;
        [Header("Tutuş")] public AliHandGrip right, left, magazineHand; [Range(0f, 1f)] public float leftHandWeight = 1f;
        [Header("Sırt / bel")] public AliStowSlot stow = AliStowSlot.Back; public Vector3 stowOffset; public Vector3 stowEuler;
        [Header("Atış")] public bool automatic = true; public float roundsPerMinute = 600f, damage = 40f, range = 400f, hipSpread = 2.4f, aimSpread = 0.35f, moveSpread = 1.2f; public int pellets = 1;
        [Header("Tepme (derece)")] public float recoilUp = 0.75f, recoilSide = 0.3f; [Range(0.2f, 1f)] public float crouchRecoil = 0.75f, proneRecoil = 0.5f;
        [Header("Şarjör")] public int magazine = 30; public int startReserve = 90; public float reloadTime = 2.3f, reloadEmptyTime = 3.1f; public bool perShell;
        [Header("Süreler")] public float equipTime = 0.55f, holsterTime = 0.4f;
        [Header("Dürbün")] public bool canMountScope = true; public AliScopeType scope = AliScopeType.Iron;
        [Header("Ses")] public AliSound fireSound = AliSound.Shot_M416, reloadSound = AliSound.Reload_Rifle; [Tooltip("Atıştan sonra kurma (pompa, sürgü)")] public AliSound cycleSound = AliSound.None;
        [Header("Yakın / bomba")] public float meleeRange = 1.7f, throwSpeed = 15f, fuse = 4f, blastRadius = 7f;
    }

    public static class AliScope
    {
        public static readonly float[] Zooms = { 1.25f, 1.35f, 1.35f, 2f, 3f, 4f, 6f, 8f };
        public static float Zoom(AliScopeType t) => Zooms[(int)t];
        /// <summary>2x ve üstü tam ekran dürbün çizimi kullanır.</summary>
        public static bool FullScreen(AliScopeType t) => t >= AliScopeType.X2;
        public static string Label(AliScopeType t) => t == AliScopeType.Iron ? "Gez-arpacık" : t == AliScopeType.RedDot ? "Kırmızı nokta" : t == AliScopeType.Holo ? "Holo" : Zoom(t).ToString("0") + "x";
    }

    public struct AliHit { public float Damage; public Vector3 Point, Normal, Direction; public GameObject Source; public bool Explosion; }
    public interface IAliDamageable { void TakeHit(in AliHit hit); }
}
