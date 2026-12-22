using System;
using UnityEngine;

namespace SonCephe.Weapons
{
    /// <summary>Silah türü: her türün ayrı tutuş profili vardır.</summary>
    public enum GripType { None = 0, AssaultRifle = 1, Sniper = 2, SMG = 3, Shotgun = 4, LMG = 5, Pistol = 6, Knife = 7, Grenade = 8 }

    public enum ReloadStyle { None = 0, BoxMagazine = 1, Shell = 2, Belt = 3, PistolMagazine = 4 }

    /// <summary>
    /// Bir duruştaki silah yeri. Dipçikli silahlarda offset dipçiğin omuz cebine göre kaymasıdır (karakter uzayı, m);
    /// tabancada x,y kayma, z ise kol boyunun kaçta kaçı kadar ileride tutulduğudur.
    /// euler: nişan yönüne eklenen açı (derece): x aşağı, y sağa, z sağa yatma.
    /// </summary>
    [Serializable]
    public struct GripPose
    {
        public Vector3 offset;
        public Vector3 euler;

        public GripPose(float x, float y, float z, float pitchDown, float yawRight, float roll)
        {
            offset = new Vector3(x, y, z);
            euler = new Vector3(pitchDown, yawRight, roll);
        }

        public static GripPose Lerp(GripPose a, GripPose b, float t) =>
            new GripPose { offset = Vector3.Lerp(a.offset, b.offset, t), euler = Vector3.Lerp(a.euler, b.euler, t) };
    }

    /// <summary>
    /// Silah türü başına tutuş profili (Weapon Grip Profile): duruş pozları, omuz/gövde ayarı, depar taşıması,
    /// şarjör değiştirme zamanlaması ve özel animasyonlarda el IK ağırlıkları.
    /// Değerler tarayıcı sürümünde 3 karakter × 8 silah × 13 hareket ölçülerek ayarlanan profillerin karşılığıdır
    /// (Tools/Silah/tutus). Silah değişince WeaponHolder silahın profilini kendiliğinden kullanır.
    /// </summary>
    [CreateAssetMenu(menuName = "Son Cephe/Silah Tutuş Türü Profili", fileName = "TutusTuru")]
    public class WeaponGripProfile : ScriptableObject
    {
        public GripType gripType = GripType.AssaultRifle;
        [Tooltip("Animator'daki WeaponType: hangi üst gövde katmanı durumu oynar.")]
        public HoldType holdType = HoldType.Rifle;
        public bool twoHanded = true;

        [Header("Duruşlar")]
        public GripPose ready = new GripPose(-0.01f, -0.055f, 0f, 11.5f, -9.2f, 0f);
        public GripPose aim = new GripPose(0f, 0.035f, 0f, 0f, 0f, 0f);
        public GripPose run = new GripPose(-0.02f, -0.085f, 0.01f, 17.2f, -19.5f, 4.6f);
        public GripPose sprint = new GripPose(0.04f, -0.03f, 0.03f, 28.6f, -45.8f, 5.7f);
        public GripPose prone = new GripPose(0f, 0.02f, 0f, 0f, 0f, 0f);
        public GripPose lobby = new GripPose(-0.045f, -0.13f, 0.03f, 24f, -41.3f, 17.2f);

        [Header("Depar: silah göğsün önünde çapraz, iki elde")]
        public bool portArms = true;
        [Tooltip("Çapraz taşımada silahın gövdeden ileri payı (m): uzun/dürbünlü silahlar başa değmesin.")]
        public float portArmsForward = 0f;

        [Header("Dirsek ipuçları (karakter uzayı, omza göre)")]
        public Vector3 rightElbowHint = new Vector3(0.30f, -0.34f, -0.10f);
        public Vector3 leftElbowHint = new Vector3(-0.26f, -0.36f, 0.14f);

        [Header("Geri tepme")]
        public float recoilBack = 0.020f;
        public float recoilPitch = 1.7f;

        [Header("Şarjör değiştirme (klibin normalize zamanı 0..1)")]
        public ReloadStyle reloadStyle = ReloadStyle.BoxMagazine;
        public float reloadLeftOff = 0.10f;
        public float reloadMagOut = 0.24f;
        public float reloadAtPouch = 0.46f;
        public float reloadMagIn = 0.70f;
        public float reloadLeftOn = 0.86f;
        [Tooltip("Şarjör değişirken silahın eğilmesi (derece): şarjör yuvası sol ele döner.")]
        public Vector3 reloadEuler = new Vector3(-8f, 0f, 18.3f);
        [Tooltip("Şarjör değişirken silahın kayması (nişan yönüne göre: sağ, yukarı, ileri; m).")]
        public Vector3 reloadOffset = new Vector3(0f, -0.045f, 0f);
        [Tooltip("Şarjörün yuvadan çıkma yönü ve miktarı (silah uzayı, m).")]
        public Vector3 magazinePull = new Vector3(0f, -0.15f, 0.035f);
        [Tooltip("Yedek şarjör kesesi: kalçaya göre, karakter uzayı (m).")]
        public Vector3 pouchOffset = new Vector3(-0.19f, 0.04f, 0.17f);

        [Header("Özel animasyonlar (Animation Event ile el bırakma / tutma)")]
        [Tooltip("El IK ağırlığının hedefe yaklaşma hızı (1/sn).")]
        public float ikBlendSpeed = 8f;

        public bool IsHandItem => gripType == GripType.Knife || gripType == GripType.Grenade;

        /// <summary>Türün varsayılan değerlerini yazar (tarayıcı sürümündeki PROFIL tablosu, Unity eksenlerine çevrilmiş).</summary>
        public void ApplyDefaults(GripType t)
        {
            gripType = t;
            holdType = HoldType.Rifle; twoHanded = true; portArms = true; portArmsForward = 0f; reloadStyle = ReloadStyle.BoxMagazine;
            reloadEuler = new Vector3(-8f, 0f, 18.3f); reloadOffset = new Vector3(0f, -0.045f, 0f); magazinePull = new Vector3(0f, -0.15f, 0.035f);
            // dirsek yönü: aşağı, biraz dışa ve geriye (omuza göre; sağ dirsek daha açık)
            rightElbowHint = new Vector3(0.31f, -0.50f, -0.09f); leftElbowHint = new Vector3(-0.15f, -0.50f, -0.09f);
            switch (t)
            {
                case GripType.AssaultRifle:
                    Set(P(.01f, -.055f, 0f, .20f, .16f, 0f), P(0f, .035f, 0f, 0f, 0f, 0f), P(.02f, -.085f, .01f, .30f, .34f, -.08f), P(-.04f, -.03f, .03f, .50f, .80f, -.10f), P(0f, .02f, 0f, 0f, 0f, 0f), P(.045f, -.13f, .03f, .42f, .72f, -.30f));
                    recoilBack = .020f; recoilPitch = 1.7f;
                    break;
                case GripType.Sniper:
                    Set(P(.01f, -.06f, 0f, .20f, .15f, 0f), P(0f, .03f, 0f, 0f, 0f, 0f), P(.02f, -.09f, .01f, .28f, .36f, -.08f), P(-.04f, -.03f, .03f, .46f, .80f, -.10f), P(0f, .02f, 0f, 0f, 0f, 0f), P(.045f, -.13f, .03f, .40f, .72f, -.28f));
                    recoilBack = .045f; recoilPitch = 4.0f; portArmsForward = .045f; magazinePull = new Vector3(0f, -0.15f, 0f);
                    break;
                case GripType.SMG:
                    Set(P(.02f, -.06f, .02f, .22f, .14f, 0f), P(.03f, .05f, .02f, 0f, 0f, 0f), P(.03f, -.09f, .02f, .34f, .30f, -.08f), P(.02f, -.08f, .08f, .50f, .55f, -.15f), P(0f, .04f, .15f, 0f, 0f, 0f), P(.05f, -.14f, .04f, .45f, .62f, -.25f));
                    recoilBack = .012f; recoilPitch = 1.4f; portArms = false; magazinePull = new Vector3(0f, -0.15f, 0f);
                    break;
                case GripType.Shotgun:
                    Set(P(.01f, -.055f, 0f, .20f, .17f, 0f), P(0f, .035f, 0f, 0f, 0f, 0f), P(.02f, -.085f, .01f, .30f, .36f, -.06f), P(-.04f, -.03f, .03f, .48f, .80f, -.10f), P(0f, .02f, 0f, 0f, 0f, 0f), P(.045f, -.13f, .03f, .42f, .74f, -.24f));
                    recoilBack = .050f; recoilPitch = 4.9f; reloadStyle = ReloadStyle.Shell;
                    reloadEuler = new Vector3(-8f, 0f, -28.6f); magazinePull = new Vector3(0f, -0.05f, 0f);
                    break;
                case GripType.LMG:
                    Set(P(.01f, -.10f, 0f, .16f, .16f, 0f), P(0f, .01f, 0f, 0f, 0f, 0f), P(.02f, -.13f, .01f, .22f, .36f, -.06f), P(-.04f, -.03f, .03f, .34f, .80f, -.10f), P(0f, .02f, 0f, 0f, 0f, 0f), P(.045f, -.16f, .03f, .30f, .72f, -.18f));
                    recoilBack = .024f; recoilPitch = 1.5f; reloadStyle = ReloadStyle.Belt;
                    reloadEuler = new Vector3(-8f, 0f, 6.9f); magazinePull = new Vector3(-0.05f, -0.12f, 0f);
                    break;
                case GripType.Pistol:
                    Set(P(0f, -.16f, .80f, .42f, .03f, 0f), P(0f, 0f, 1f, 0f, 0f, 0f), P(0f, -.17f, .66f, .60f, .10f, 0f), P(.03f, -.36f, .50f, .62f, .30f, 0f), P(0f, 0f, 1f, 0f, 0f, 0f), P(0f, -.26f, .60f, .66f, .12f, 0f));
                    holdType = HoldType.Pistol; recoilBack = .018f; recoilPitch = 6.3f; portArms = false; reloadStyle = ReloadStyle.PistolMagazine;
                    reloadEuler = new Vector3(-17.2f, 0f, 18.3f); reloadOffset = new Vector3(0.02f, -0.11f, -0.10f); magazinePull = new Vector3(0f, -0.115f, -0.041f);
                    break;
                case GripType.Knife:
                    holdType = HoldType.Knife; twoHanded = false; portArms = false; reloadStyle = ReloadStyle.None; recoilBack = 0f; recoilPitch = 0f;
                    break;
                case GripType.Grenade:
                    holdType = HoldType.Grenade; twoHanded = false; portArms = false; reloadStyle = ReloadStyle.None; recoilBack = 0f; recoilPitch = 0f;
                    break;
                default:
                    holdType = HoldType.None; twoHanded = false; portArms = false; reloadStyle = ReloadStyle.None;
                    break;
            }
        }

        void Set(GripPose r, GripPose a, GripPose ru, GripPose s, GripPose p, GripPose l) { ready = r; aim = a; run = ru; sprint = s; prone = p; lobby = l; }

        /// <summary>Tarayıcı pozu (x sola, açılar radyan: aşağı, sola, yatma) → Unity pozu (x sağa, derece).</summary>
        public static GripPose P(float xLeft, float y, float z, float pitchDown, float yawLeft, float roll) =>
            new GripPose(-xLeft, y, z, pitchDown * Mathf.Rad2Deg, -yawLeft * Mathf.Rad2Deg, -roll * Mathf.Rad2Deg);

        public static GripType FromCode(string tur)
        {
            switch (tur)
            {
                case "taarruz": return GripType.AssaultRifle;
                case "keskin": return GripType.Sniper;
                case "hafif": return GripType.SMG;
                case "pompali": return GripType.Shotgun;
                case "agir": return GripType.LMG;
                case "tabanca": return GripType.Pistol;
                case "bicak": return GripType.Knife;
                case "bomba": return GripType.Grenade;
                default: return GripType.None;
            }
        }
    }
}
