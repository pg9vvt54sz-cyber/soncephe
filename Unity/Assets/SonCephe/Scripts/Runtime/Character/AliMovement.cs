using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>
    /// Yalnız Ali: PUBG Mobile benzeri akıcı hareketin ayarları ve gövde yönü hesabı. CharacterMotor, PlayerController,
    /// CharacterAnimatorDriver, HumanoidIK, WeaponHolder ve CameraRig bunu motor.ali üzerinden okur; bileşen yoksa (Esma, bot,
    /// Terörist, zombi) hepsi eskisi gibi çalışır. Kendi Update'i yoktur: oyuncu denetleyicisi karede bir kez Tick çağırır.
    /// Prefabda yoksa ve denetleyici SC_Ali ise CharacterAnimatorDriver çalışırken ekler.
    /// </summary>
    [DisallowMultipleComponent]
    public class AliMovement : MonoBehaviour
    {
        /// <summary>Animator düğümleri de bu değerlere kurulur (SCAnimatorBuilder); değişirse Son Cephe/Ali/Hareket Sistemini Kur.</summary>
        public const float ProneSprintMul = 1.6f;
        /// <summary>
        /// Çömelme kaydının doğal hızı ve bozulmadan oynatıldığı en yüksek hız (m/sn). Oyuncu çömelerek normal koşu hızında gider;
        /// bu hızın üstünde bacaklar koşu kaydından gelir, kalça IK ile çömelme yüksekliğinde tutulur (çömelme kaydı 3,8 kat hızlanıp titremesin).
        /// </summary>
        public const float CrouchClipSpeed = 1.112f, CrouchClipMax = 1.78f;
        /// <summary>Koşu / geri yürüme kaydı ile çömelme kaydı arasındaki kalça yüksekliği farkı (boy oranı; Tools/Animasyon/ali77 ölçümü).</summary>
        public const float CrouchHipDrop = 0.19f, CrouchHipDropBack = 0.25f;

        [Header("Gövde yönü (derece)")]
        [Tooltip("Tam sola / sağa giderken bütün vücudun kameraya göre döndüğü açı. Geri giderken yine azalır.")]
        public float turnLeft = 53f;
        public float turnRight = 42f;
        [Tooltip("Sürünürken tam yana giderken gövdenin döndüğü açı.")]
        public float turnProne = 60f;
        public float turnSharpness = 10f, returnSharpness = 16f;
        [Tooltip("Gövdenin kamerayı izleme keskinliği (1/sn) ve en yüksek dönüş hızı (derece/sn).")]
        public float followSharpness = 20f, combatFollowSharpness = 32f, maxTurnRate = 900f, proneTurnRate = 160f;
        [Tooltip("Ateşten sonra gövdenin nişana dönük kaldığı süre (sn).")]
        public float combatHold = 0.9f;

        [Header("Hız geçişi (1/sn)")]
        public float accelSharpness = 11f, stopSharpness = 13f;
        [Range(0f, 0.4f)] public float joystickDeadZone = 0.12f;

        [Header("Üst gövde katmanı (AliGovde) ağırlıkları")]
        [Range(0f, 1f)] public float torsoArmed = 0.75f;
        [Range(0f, 1f)] public float torsoUnarmed = 0.35f, torsoSprint = 0.6f, torsoCrouch = 0.85f, torsoProne = 0.4f;

        [Header("IK")]
        [Tooltip("Gövdenin yana yatmasının giderilme oranı.")]
        [Range(0f, 1f)] public float uprightCrouch = 1f;
        [Range(0f, 1f)] public float uprightArmed = 0.5f, uprightUnarmed = 0.25f;
        [Tooltip("Çömelme kaydında kalça sağa bu kadar dönüktür (ölçülen 24–29°); ters yönde döndürülüp düzeltilir.")]
        public float crouchHipYaw = 26f;
        [Tooltip("Çömelirken ayak ucunun kalçaya göre en çok dışa bakışı.")]
        public float crouchToeOut = 18f;
        [Range(0f, 1f)] public float lookBodyRelaxed = 0.06f;

        [Header("Silah ve kamera")]
        [Range(0f, 1f)] public float weaponSwayScale = 0.45f;
        [Tooltip("Bakış girdisinin yumuşatılması (1/sn): girdi kaybolmaz, birkaç kareye yayılır.")]
        public float lookSharpness = 28f, aimLookSharpness = 60f;
        public float cameraVerticalSharpness = 14f;

        /// <summary>Gövdenin kameraya göre açısı (derece, + sağ).</summary>
        public float BodyOffset { get; private set; }
        /// <summary>0 serbest hareket, 1 nişan/ateş: gövde karşıya bakar.</summary>
        public float Combat { get; private set; }
        /// <summary>Silahın nişan noktası yerine gövdeyle birlikte dönme oranı.</summary>
        public float BodyFollow => Mathf.Clamp01(Mathf.Abs(BodyOffset) / 12f) * (1f - Combat);
        /// <summary>Çömelme ağacında ayakta kaydedilmiş koşunun payı (0..1) ve geri gidiş payı; CharacterAnimatorDriver yazar, HumanoidIK okur.</summary>
        [System.NonSerialized] public float crouchRun, crouchBack;
        /// <summary>Uzak karakterde üst gövde katmanı kapatılır (LODOptimizationManager).</summary>
        [System.NonSerialized] public bool lodFar;

        float m_CombatUntil = -1f;

        /// <summary>Ateş edildi (WeaponHolder.FireVisual).</summary>
        public void NotifyFire() => m_CombatUntil = Time.time + combatHold;

        /// <summary>Joystick ölü bölgesi: merkezde titreme olmaz, bölge sınırında hız sıçramaz.</summary>
        public static Vector2 DeadZone(Vector2 v, float zone)
        {
            float m = v.magnitude;
            if (m <= zone) return Vector2.zero;
            return v / m * Mathf.Clamp01((m - zone) / Mathf.Max(0.01f, 1f - zone));
        }

        /// <summary>
        /// Gidiş açısından (derece, 0 ileri, + sağ) gövde açısı: tam yanda en büyük, ileri ve geride sıfır; arada doğrusal, hiçbir yönde sıçramaz.
        /// </summary>
        public static float TurnFor(float travel, float left, float right)
        {
            float a = Mathf.DeltaAngle(0f, travel), m = Mathf.Abs(a);
            float k = (m < 90f ? m : 180f - m) / 90f;
            return a >= 0f ? right * k : -left * k;
        }

        /// <param name="move">Kameraya göre giriş (x sağ, y ileri).</param>
        /// <param name="facing">Nişan, basılı ateş ya da birinci şahıs: gövde kameraya döner.</param>
        /// <param name="turnAllowed">Yerde ve normal kipte.</param>
        public void Tick(Vector2 move, bool facing, bool turnAllowed, Stance stance, float dt)
        {
            bool combat = facing || Time.time < m_CombatUntil;
            float target = 0f;
            if (!combat && turnAllowed && move.sqrMagnitude > 0.0064f)
            {
                float travel = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg;
                target = stance == Stance.Prone ? TurnFor(travel, turnProne, turnProne) : TurnFor(travel, turnLeft, turnRight);
            }
            float k = target == 0f ? returnSharpness : turnSharpness;
            if (stance == Stance.Prone) k *= 0.4f;
            BodyOffset = Mathf.Lerp(BodyOffset, target, 1f - Mathf.Exp(-k * dt));
            if (Mathf.Abs(BodyOffset - target) < 0.05f) BodyOffset = target;
            Combat = Mathf.MoveTowards(Combat, combat ? 1f : 0f, dt * (combat ? 9f : 4f));
        }

        public void ResetTurn() { BodyOffset = 0f; Combat = 0f; m_CombatUntil = -1f; }
    }
}
