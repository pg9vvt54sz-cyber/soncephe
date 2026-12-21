using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>
    /// Hareket hızları ve kapsül ölçüleri. Çok oyunculu adalet için bütün karakterler aynı profili kullanır;
    /// boy farkından doğan adım farkı animasyon tarafında (Animator.humanScale) dengelenir.
    /// </summary>
    [CreateAssetMenu(menuName = "Son Cephe/Hareket Profili", fileName = "HareketProfili")]
    public class LocomotionProfile : ScriptableObject
    {
        [Header("Ayakta (m/sn)")]
        public float walkSpeed = 1.25f;
        public float runSpeed = 4.2f;
        public float sprintSpeed = 5.6f;
        [Range(0.3f, 1f)] public float strafeMultiplier = 0.85f;
        [Range(0.3f, 1f)] public float backwardMultiplier = 0.7f;
        [Range(0.2f, 1f)] public float aimMultiplier = 0.6f;

        [Header("Çömelme / Yatma (m/sn)")]
        public float crouchSpeed = 1.45f;
        public float proneSpeed = 0.6f;

        [Header("İvme")]
        public float acceleration = 16f;
        public float deceleration = 20f;
        [Range(0f, 1f)] public float airControl = 0.25f;
        public float turnSpeed = 720f;

        [Header("Zıplama / Yerçekimi")]
        public float jumpHeight = 0.85f;
        public float gravity = -19.6f;
        public float maxFallSpeed = 55f;
        public float groundSnapDistance = 0.45f;

        [Header("Kapsül (m)")]
        public float radius = 0.3f;
        public float standHeight = 1.8f;
        public float crouchHeight = 1.2f;
        public float proneHeight = 0.55f;
        public float stepOffset = 0.38f;
        public float slopeLimit = 48f;
        public float stanceChangeSpeed = 4f;
        [Tooltip("Yatarken gövde uzunluğu (kafadan ayağa); duvar içine girmeyi önlemek için kontrol edilir.")]
        public float proneBodyLength = 1.7f;

        [Header("Serbest düşüş / Paraşüt (m/sn)")]
        public float freefallSpeed = 48f;
        public float freefallDiveSpeed = 65f;
        public float freefallHorizontal = 16f;
        public float parachuteFallSpeed = 5.5f;
        public float parachuteDiveFall = 9f;
        public float parachuteForward = 9f;
        public float parachuteMaxForward = 14f;
        public float parachuteTurnSpeed = 70f;

        [Header("Düşme hasarı")]
        public float safeFallHeight = 3.5f;
        public float lethalFallHeight = 18f;
    }
}
