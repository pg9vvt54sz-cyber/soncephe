using System;
using UnityEngine;

namespace AliCharacter
{
    [Serializable] public class CameraPose { public float distance = 2.7f, height = 1.55f, shoulder = 0.45f, fov = 62f; public CameraPose() { } public CameraPose(float d, float h, float s, float f) { distance = d; height = h; shoulder = s; fov = f; } }

    /// <summary>Bütün ayarlar tek varlıkta; hepsi Inspector'dan değişir.</summary>
    [CreateAssetMenu(menuName = "Ali Character/Tuning", fileName = "AliTuning")]
    public class AliTuning : ScriptableObject
    {
        [Header("Hızlar (m/sn)")] public AliSpeedTable speeds = new AliSpeedTable();
        [Tooltip("Hızlanma / yavaşlama (m/sn²)")] public float acceleration = 26f, deceleration = 30f, airControl = 7f;
        [Header("Zıplama ve düşme")] public float jumpHeight = 1.05f, gravity = 19f, terminalSpeed = 45f, coyoteTime = 0.1f, jumpBuffer = 0.14f;
        public FallRules fall = new FallRules();
        [Header("Gövde (yükseklik, yarıçap)")] public float standHeight = 1.78f, crouchHeight = 1.25f, proneHeight = 0.62f, radius = 0.28f, slopeLimit = 48f, stepOffset = 0.35f, stanceTime = 0.22f;
        [Header("Dönüş")] public float faceSpeed = 14f, proneFaceSpeed = 110f, turnThreshold = 62f, aimTurnThreshold = 45f;
        [Header("Eğilme")] public float leanTime = 0.15f, leanCamera = 0.42f, leanCameraRoll = 7f; public bool leanToggle;
        [Header("Nişan")] public float aimTime = 0.18f; public bool aimToggle = true; public float lookSpeed = 0.13f;
        [Range(0.05f, 2f)] public float generalSensitivity = 1f, aimSensitivity = 0.75f, scopeSensitivity = 1f, freeLookSensitivity = 1f; [Tooltip("Gez, kırmızı nokta, holo, 2x, 3x, 4x, 6x, 8x")] public float[] perScope = { 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f }; public float minPitch = -75f, maxPitch = 72f;
        [Header("Adım eşleme (klipler.json'dan kurulum doldurur)")] public GaitMap unarmed = new GaitMap(), rifle = new GaitMap(), crouch = new GaitMap(), prone = new GaitMap(), knocked = new GaitMap();
        [Header("Tırmanma")] public ParkourRules parkour = new ParkourRules(); public LadderRules ladder = new LadderRules();
        [Header("Su")] public WaterRules water = new WaterRules(); public OxygenLogic oxygen = new OxygenLogic();
        [Header("Paraşüt")] public ParachuteRules parachute = new ParachuteRules();
        [Header("Can")] public HealthLogic health = new HealthLogic(); public float reviveTime = 5f, healTime = 4f, healAmount = 45f;
        [Header("Kamera")] public CameraPose camStand = new CameraPose(2.75f, 1.55f, 0.48f, 62f); public CameraPose camCrouch = new CameraPose(2.55f, 1.12f, 0.48f, 62f), camProne = new CameraPose(2.6f, 0.62f, 0.4f, 62f), camAim = new CameraPose(1.35f, 1.52f, 0.5f, 50f);
        public CameraPose camSwim = new CameraPose(3.2f, 1.45f, 0.2f, 62f), camDive = new CameraPose(3.2f, 0.9f, 0f, 66f), camAir = new CameraPose(5.2f, 1.1f, 0f, 70f), camChute = new CameraPose(7.5f, 2.6f, 0f, 68f), camVehicle = new CameraPose(6.2f, 2.3f, 0f, 65f), camKnocked = new CameraPose(2.8f, 0.8f, 0.2f, 62f);
        public float sprintFov = 6f, cameraDamp = 9f, cameraRadius = 0.18f, scopeRelief = 0.11f;
        [Header("Başarım")] public float ikDistance = 28f;
    }
}
