using UnityEngine;

namespace SonCephe.Weapons
{
    /// <summary>Animator'daki WeaponType parametresi ile aynı sıralama.</summary>
    public enum HoldType { None = 0, Rifle = 1, Pistol = 2, Knife = 3, Grenade = 4 }

    /// <summary>
    /// Silah başına tutuş pozları. Konumlar metre, açılar derece.
    /// TPP pozları omuz pivotuna göre (pivot ileri = nişan yönü), FPP pozları kameraya göredir.
    /// El IK hedefleri silahın Grip/ForeGrip noktalarından gelir; buradaki açılar elin T-pozdan dönüşüdür.
    /// Değerler Play modunda canlı ayarlanabilir.
    /// </summary>
    [CreateAssetMenu(menuName = "Son Cephe/Silah Tutuş Profili", fileName = "TutusProfili")]
    public class WeaponPoseProfile : ScriptableObject
    {
        public HoldType holdType = HoldType.Rifle;

        [Header("TPP (omuz pivotuna göre)")]
        public Vector3 hipPosition = new Vector3(0.02f, -0.10f, 0.24f);
        public Vector3 hipEuler = new Vector3(0f, 0f, -4f);
        public Vector3 aimPosition = new Vector3(-0.06f, 0.02f, 0.22f);
        public Vector3 aimEuler = Vector3.zero;
        public Vector3 sprintPosition = new Vector3(-0.12f, -0.30f, 0.18f);
        public Vector3 sprintEuler = new Vector3(25f, -45f, 25f);
        public Vector3 pronePosition = new Vector3(-0.08f, -0.02f, 0.30f);
        public Vector3 proneEuler = Vector3.zero;
        [Tooltip("Silah namlusu bu kadar oranda nişan noktasına çevrilir (0 = pozun açısı, 1 = tam hedefe).")]
        [Range(0f, 1f)] public float aimConvergence = 1f;

        [Header("FPP (kameraya göre)")]
        public Vector3 fppHipPosition = new Vector3(0.13f, -0.17f, 0.30f);
        public Vector3 fppHipEuler = new Vector3(0f, -2f, -3f);
        [Tooltip("Nişan alırken gez/arpacık ile göz arasındaki mesafe.")]
        public float fppAdsEyeDistance = 0.14f;
        [Tooltip("Demir nişangâh büyütmesi (dürbünsüz). Dürbün takılınca dürbünün büyütmesi kullanılır.")]
        public float adsZoom = 1.25f;

        [Header("El IK (silah uzayında yönler)")]
        [Tooltip("Sağ el: bilekten parmak köküne yön.")]
        public Vector3 rightFingerDir = new Vector3(0f, -0.25f, 1f);
        [Tooltip("Sağ el: avuç içinin baktığı yön (kabzaya doğru).")]
        public Vector3 rightPalmDir = new Vector3(-1f, 0f, 0f);
        public Vector3 rightHandOffset = Vector3.zero;
        public Vector3 leftFingerDir = new Vector3(0.5f, 0.1f, 0.85f);
        public Vector3 leftPalmDir = new Vector3(0.45f, 0.85f, 0f);
        public Vector3 leftHandOffset = Vector3.zero;
        [Tooltip("Dirsek ipucu (karakter uzayında, omza göre).")]
        public Vector3 rightElbowHint = new Vector3(0.35f, -0.35f, -0.15f);
        public Vector3 leftElbowHint = new Vector3(-0.35f, -0.40f, 0.10f);
        public bool twoHanded = true;

        [Header("Geri tepme")]
        public float recoilBack = 0.045f;
        public float recoilPitch = 4f;
        public float recoilYawRandom = 1.2f;
        public float recoilReturn = 14f;
        [Tooltip("Kameraya uygulanan geri tepme (derece).")]
        public float cameraRecoilPitch = 0.9f;
        public float cameraRecoilYaw = 0.35f;

        [Header("Sallanma")]
        public float bobAmount = 0.012f;
        public float swayAmount = 0.02f;
        public float swaySmooth = 10f;

        [Header("Şarjör değiştirme (normalize zaman 0..1)")]
        public float reloadLeftHandRelease = 0.08f;
        public float reloadLeftHandReturn = 0.88f;
        public float reloadMagDetach = 0.22f;
        public float reloadMagAttach = 0.66f;
        public Vector3 reloadWeaponOffset = new Vector3(-0.04f, -0.06f, -0.02f);
        public Vector3 reloadWeaponEuler = new Vector3(-10f, 10f, 30f);

        [Header("Taşıma (sırt / kılıf)")]
        public Vector3 holsterPosition = Vector3.zero;
        public Vector3 holsterEuler = Vector3.zero;
    }
}
