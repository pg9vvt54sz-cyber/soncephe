using SonCephe.Items;
using UnityEngine;

namespace SonCephe.Combat
{
    public enum FireMode { Single = 0, Burst = 1, Auto = 2 }

    /// <summary>Silah oynanış değerleri (görsel değil). Varlıklar: Assets/SonCephe/Data/Silahlar/Silah_&lt;id&gt;.asset</summary>
    [CreateAssetMenu(menuName = "Son Cephe/Silah İstatistiği", fileName = "Silah_")]
    public class GunStats : ScriptableObject
    {
        public string weaponId = ItemIds.AKM;
        public string ammoId = ItemIds.Mermi762;

        [Header("Hasar")]
        public float damage = 48f;
        [Tooltip("Bu mesafeye kadar tam hasar (m).")]
        public float falloffStart = 50f;
        [Tooltip("Bu mesafede en düşük hasar çarpanına iner (m).")]
        public float falloffEnd = 300f;
        [Range(0.1f, 1f)] public float minDamageMultiplier = 0.55f;
        public float maxRange = 800f;

        [Header("Ateş")]
        public float rpm = 600f;
        public int magazineSize = 30;
        public FireMode[] fireModes = { FireMode.Auto, FireMode.Single };
        public int burstCount = 3;
        public float reloadTime = 2.4f;

        [Header("Yayılma (derece)")]
        public float hipSpread = 2.6f;
        public float aimSpread = 0.15f;
        public float moveSpread = 1.8f;
        public float airSpread = 5f;
        public float spreadPerShot = 0.22f;
        public float maxShotSpread = 2.2f;
        public float spreadRecovery = 5f;
        [Range(0f, 1.5f)] public float crouchMultiplier = 0.75f;
        [Range(0f, 1.5f)] public float proneMultiplier = 0.5f;

        [Header("Geri tepme (kamera, derece)")]
        [Tooltip("Atış başına dikey/yatay geri tepme deseni; uzunluğu aşınca son eleman tekrarlanır.")]
        public Vector2[] recoilPattern = { new Vector2(0.9f, 0.05f) };
        public float recoilRandomYaw = 0.25f;
        [Range(0f, 1f)] public float aimRecoilMultiplier = 0.7f;

        [Header("Görsel ve ses")]
        public int tracerEvery = 2;
        public AudioClip fireSound;
        public AudioClip reloadSound;
        public AudioClip dryFireSound;

        public float SecondsPerShot => 60f / Mathf.Max(1f, rpm);

        /// <summary>Mesafeye göre hasar (bölge çarpanı ve zırh öncesi).</summary>
        public static float DamageAtDistance(GunStats s, float distance)
        {
            if (distance <= s.falloffStart) return s.damage;
            float t = Mathf.InverseLerp(s.falloffStart, Mathf.Max(s.falloffStart + 0.01f, s.falloffEnd), distance);
            return s.damage * Mathf.Lerp(1f, s.minDamageMultiplier, t);
        }

        public Vector2 RecoilForShot(int shotIndex)
        {
            if (recoilPattern == null || recoilPattern.Length == 0) return new Vector2(0.8f, 0f);
            return recoilPattern[Mathf.Clamp(shotIndex, 0, recoilPattern.Length - 1)];
        }

        // ---------------------------------------------------------------- varsayılan tablo
        static Vector2[] Pattern(float basePitch, float growth, float yawDrift, int n)
        {
            var p = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float k = Mathf.Min(1f, i / 8f);
                float yaw = Mathf.Sin(i * 0.9f) * yawDrift * k + (i > 10 ? yawDrift * 0.6f : 0f);
                p[i] = new Vector2(basePitch * (1f + growth * k), yaw);
            }
            return p;
        }

        /// <summary>Kodla tanımlı varsayılan değerler (varlık yoksa da çalışır). Bilinmeyen id için null.</summary>
        public static GunStats CreateDefault(string weaponId)
        {
            var s = CreateInstance<GunStats>();
            s.name = "Silah_" + weaponId;
            s.weaponId = weaponId;
            switch (weaponId)
            {
                case ItemIds.AKM:
                    s.ammoId = ItemIds.Mermi762; s.damage = 48f; s.rpm = 600f; s.magazineSize = 30;
                    s.fireModes = new[] { FireMode.Auto, FireMode.Single };
                    s.falloffStart = 45f; s.falloffEnd = 300f; s.minDamageMultiplier = 0.55f;
                    s.hipSpread = 3.0f; s.aimSpread = 0.2f; s.spreadPerShot = 0.28f; s.reloadTime = 2.6f;
                    s.recoilPattern = Pattern(1.15f, 0.45f, 0.35f, 30);
                    break;
                case ItemIds.M416:
                    s.ammoId = ItemIds.Mermi556; s.damage = 41f; s.rpm = 680f; s.magazineSize = 30;
                    s.fireModes = new[] { FireMode.Auto, FireMode.Single };
                    s.falloffStart = 50f; s.falloffEnd = 320f; s.minDamageMultiplier = 0.6f;
                    s.hipSpread = 2.5f; s.aimSpread = 0.15f; s.spreadPerShot = 0.2f; s.reloadTime = 2.3f;
                    s.recoilPattern = Pattern(0.85f, 0.35f, 0.25f, 30);
                    break;
                case ItemIds.M16:
                    s.ammoId = ItemIds.Mermi556; s.damage = 43f; s.rpm = 800f; s.magazineSize = 30; s.burstCount = 3;
                    s.fireModes = new[] { FireMode.Burst, FireMode.Single };
                    s.falloffStart = 60f; s.falloffEnd = 380f; s.minDamageMultiplier = 0.62f;
                    s.hipSpread = 2.4f; s.aimSpread = 0.12f; s.spreadPerShot = 0.18f; s.reloadTime = 2.3f;
                    s.recoilPattern = Pattern(0.8f, 0.3f, 0.2f, 30);
                    break;
                case ItemIds.KSR29:   // sürgülü keskin nişancı: tek atış, yüksek hasar
                    s.ammoId = ItemIds.Mermi762; s.damage = 105f; s.rpm = 63f; s.magazineSize = 5;
                    s.fireModes = new[] { FireMode.Single };
                    s.falloffStart = 150f; s.falloffEnd = 600f; s.minDamageMultiplier = 0.75f; s.maxRange = 1000f;
                    s.hipSpread = 4.5f; s.aimSpread = 0.03f; s.spreadPerShot = 0.6f; s.reloadTime = 3.0f;
                    s.recoilPattern = new[] { new Vector2(3.4f, 0.3f) };
                    break;
                case ItemIds.R870:    // pompalı: yakın mesafe, tek tek fişek (saçma taneleri tek mermi olarak hesaplanır)
                    s.ammoId = ItemIds.Mermi12; s.damage = 92f; s.rpm = 70f; s.magazineSize = 5;
                    s.fireModes = new[] { FireMode.Single };
                    s.falloffStart = 10f; s.falloffEnd = 45f; s.minDamageMultiplier = 0.2f; s.maxRange = 90f;
                    s.hipSpread = 3.2f; s.aimSpread = 1.4f; s.spreadPerShot = 0.8f; s.reloadTime = 3.4f;
                    s.recoilPattern = new[] { new Vector2(3.6f, 0.5f) };
                    break;
                case ItemIds.M60:     // ağır makineli: 100'lük şerit, uzun dolum
                    s.ammoId = ItemIds.Mermi762; s.damage = 45f; s.rpm = 570f; s.magazineSize = 100;
                    s.fireModes = new[] { FireMode.Auto };
                    s.falloffStart = 55f; s.falloffEnd = 340f; s.minDamageMultiplier = 0.6f;
                    s.hipSpread = 3.6f; s.aimSpread = 0.3f; s.spreadPerShot = 0.16f; s.reloadTime = 4.4f;
                    s.recoilPattern = Pattern(0.95f, 0.3f, 0.4f, 40);
                    break;
                case ItemIds.VZ61:    // hafif makineli: hızlı, düşük hasar
                    s.ammoId = ItemIds.Mermi9mm; s.damage = 26f; s.rpm = 900f; s.magazineSize = 20;
                    s.fireModes = new[] { FireMode.Auto, FireMode.Single };
                    s.falloffStart = 25f; s.falloffEnd = 120f; s.minDamageMultiplier = 0.5f; s.maxRange = 300f;
                    s.hipSpread = 2.0f; s.aimSpread = 0.3f; s.spreadPerShot = 0.14f; s.reloadTime = 1.9f;
                    s.recoilPattern = Pattern(0.6f, 0.25f, 0.3f, 20);
                    break;
                case ItemIds.M1911:   // tabanca
                    s.ammoId = ItemIds.Mermi9mm; s.damage = 46f; s.rpm = 375f; s.magazineSize = 7;
                    s.fireModes = new[] { FireMode.Single };
                    s.falloffStart = 20f; s.falloffEnd = 90f; s.minDamageMultiplier = 0.5f; s.maxRange = 200f;
                    s.hipSpread = 1.6f; s.aimSpread = 0.3f; s.spreadPerShot = 0.35f; s.reloadTime = 1.8f;
                    s.recoilPattern = new[] { new Vector2(1.7f, 0.1f) };
                    break;
                case "Tabanca":
                    s.ammoId = "Mermi_9mm"; s.damage = 35f; s.rpm = 360f; s.magazineSize = 15;
                    s.fireModes = new[] { FireMode.Single };
                    s.falloffStart = 20f; s.falloffEnd = 100f; s.minDamageMultiplier = 0.5f; s.maxRange = 200f;
                    s.hipSpread = 1.6f; s.aimSpread = 0.3f; s.spreadPerShot = 0.35f; s.reloadTime = 1.7f;
                    s.recoilPattern = new[] { new Vector2(1.4f, 0.1f) };
                    break;
                default:
                    DestroyImmediate(s);
                    return null;
            }
            return s;
        }

        public static readonly string[] DefaultIds = { ItemIds.AKM, ItemIds.M416, ItemIds.M16, "Tabanca", ItemIds.KSR29, ItemIds.R870, ItemIds.M60, ItemIds.VZ61, ItemIds.M1911 };
    }
}
