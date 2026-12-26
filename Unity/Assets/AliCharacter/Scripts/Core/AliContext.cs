using System;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>Modüllerin ortak gördüğü tek yer: bileşenler ve o anki hâl.</summary>
    public sealed class AliContext
    {
        public AliCharacterController Owner; public Transform Root; public Transform Model; public Animator Animator; public CharacterController Body;
        public AliTuning T; public AliInputHub Input; public AliCamera Camera;
        public AliMotor Motor; public AliStance Stance; public AliLean Lean; public AliParkour Parkour; public AliLadderClimb Ladder; public AliAnimatorDriver Anim; public AliRigController Rig;
        public AliWeaponController Weapons; public AliInteractor Interactor; public AliHealth Health; public AliSwim Swim; public AliParachute Parachute; public AliVehicleOccupant Vehicle;

        public AliSnapshot S;
        /// <summary>Bakışın (kontrolün) yönü. Gövde bu yöne döner; serbest bakışta değişmez.</summary>
        public float Yaw, Pitch;
        /// <summary>Oyuncunun istediği yön: Yaw'a göre yerel, birim ya da sıfır.</summary>
        public Vector2 Wish; public Gait WishGait;
        public Vector3 Velocity;
        public float ModeTime;

        public Quaternion YawRotation => Quaternion.Euler(0f, Yaw, 0f);
        public Vector3 WishWorld => YawRotation * new Vector3(Wish.x, 0f, Wish.y);
        public Vector3 AimDirection => Quaternion.Euler(Pitch, Yaw, 0f) * Vector3.forward;
    }

    /// <summary>Modül tabanı: Unity'nin Update sırası yerine denetleyicinin belirlediği sırada çalışır.</summary>
    public abstract class AliModule : MonoBehaviour
    {
        protected AliContext C;
        public virtual void Init(AliContext c) => C = c;
        /// <summary>Kendi ortamı (Swim, Vehicle …) etkinken her kare; karakteri o modül hareket ettirir.</summary>
        public virtual void TickMode(float dt) { }
        public virtual void OnModeChanged(MoveMode from, MoveMode to) { }
    }

    public static class AliMath
    {
        /// <summary>FPS'ten bağımsız üstel yaklaşma oranı.</summary>
        public static float Damp(float rate, float dt) => 1f - Mathf.Exp(-rate * dt);
        public static float Smooth(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
        public static Vector3 Flat(this Vector3 v) { v.y = 0f; return v; }
    }

    /// <summary>Katman adları. Kurulum aracı eksik olanları ekler; bulunamazsa Default'a düşer.</summary>
    public static class AliLayers
    {
        public const string Character = "AliCharacter", Vehicle = "AliVehicle", Pickup = "AliPickup", Hurt = "AliHitbox";
        public static readonly string[] Needed = { Character, Vehicle, Pickup, Hurt };
        static int s_Solid = -1, s_Shoot, s_Pickup;
        static void Load()
        {
            if (s_Solid != -1) return;
            int not = LayerMask.GetMask(Character, Pickup, Hurt, "Water", "Ignore Raycast", "UI", "TransparentFX"); s_Solid = ~not; s_Shoot = ~LayerMask.GetMask(Character, Pickup, "Water", "Ignore Raycast", "UI", "TransparentFX"); s_Pickup = LayerMask.GetMask(Pickup); if (s_Pickup == 0) s_Pickup = ~0;
        }
        /// <summary>Üstünde durulan / çarpılan her şey.</summary>
        public static int Solid { get { Load(); return s_Solid; } }
        public static int Shoot { get { Load(); return s_Shoot; } }
        public static int Pickups { get { Load(); return s_Pickup; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() => s_Solid = -1;
        public static void SetRecursive(GameObject g, int layer) { if (layer < 0) return; foreach (var t in g.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer; }
    }
}
