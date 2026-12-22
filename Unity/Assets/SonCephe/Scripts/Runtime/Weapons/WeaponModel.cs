using UnityEngine;

namespace SonCephe.Weapons
{
    public enum WeaponCategory { None = 0, AssaultRifle = 1, Pistol = 2, Knife = 3, Grenade = 4, SMG = 5, Shotgun = 6, Sniper = 7, DMR = 8, LMG = 9 }

    /// <summary>
    /// Silah modelinin görsel tarafı: kabza (orijin), ön tutamak, namlu ucu, şarjör ve nişangâh noktaları.
    /// Prefab oluşturucu bu noktaları FBX dışa aktarma raporundaki ölçülerden yerleştirir.
    /// Unity'de silahın ileri yönü +Z (namlu), yukarısı +Y'dir.
    /// </summary>
    public class WeaponModel : MonoBehaviour
    {
        public string weaponId = "AKM";
        public string displayName = "AKM";
        public WeaponCategory category = WeaponCategory.AssaultRifle;
        public WeaponPoseProfile pose;
        [Tooltip("Silah türünün tutuş profili (duruşlar, depar taşıması, şarjör zamanlaması).")]
        public WeaponGripProfile gripProfile;
        [Tooltip("Karakter başına hesaplanmış el bağlantıları ve parmak pozları.")]
        public WeaponGripSet grips;
        public Sprite icon;

        [Header("Noktalar")]
        public Transform grip;
        public Transform foreGrip;
        public Transform muzzle;
        public Transform magazine;
        public Transform sight;
        [Tooltip("Dipçiğin omza yaslanan ucu (dipçiksiz silahta boş).")]
        public Transform stock;
        public Transform trigger;
        [Tooltip("Kovan/fişek yuvası (pompalıda fişek buradan sürülür).")]
        public Transform ejection;
        [Tooltip("Karakter başına el hedefleri: ElHedefleri/<Karakter>/SagEl, SolEl, SarjorEli.")]
        public Transform handTargetRoot;
        [Tooltip("Nişangâh çizgisinin silah orijininden yüksekliği (m).")]
        public float sightHeight = 0.2f;
        [Tooltip("Pompalı tüfeğin el kundağı: atıştan sonra geri-ileri kayar, sol el onunla gider.")]
        public Transform pump;
        [Tooltip("Silahın kutusu (silah uzayı, m): yere ve gövdeye girmeme hesabı için.")]
        public Vector3 boundsMin = new Vector3(-0.04f, 0f, -0.4f);
        public Vector3 boundsMax = new Vector3(0.04f, 0.3f, 0.4f);

        public const string TargetRight = "SagEl", TargetLeft = "SolEl", TargetMagazine = "SarjorEli";

        [Tooltip("Şarjör ayrı bir model ise buraya atanır (yoksa şarjör değiştirmede yalnızca el hareket eder).")]
        public GameObject magazineMesh;

        Renderer[] m_Renderers;
        public Renderer[] Renderers => m_Renderers ??= GetComponentsInChildren<Renderer>(true);

        public HoldType Hold
        {
            get
            {
                if (gripProfile != null) return gripProfile.holdType;
                if (pose != null) return pose.holdType;
                switch (category)
                {
                    case WeaponCategory.Pistol: return HoldType.Pistol;
                    case WeaponCategory.Knife: return HoldType.Knife;
                    case WeaponCategory.Grenade: return HoldType.Grenade;
                    case WeaponCategory.None: return HoldType.None;
                    default: return HoldType.Rifle;
                }
            }
        }

        public bool IsHandAttached => Hold == HoldType.Knife || Hold == HoldType.Grenade;

        public GripType Grip => gripProfile != null ? gripProfile.gripType : GripTypeOf(category);

        public static GripType GripTypeOf(WeaponCategory c)
        {
            switch (c)
            {
                case WeaponCategory.Pistol: return GripType.Pistol;
                case WeaponCategory.Knife: return GripType.Knife;
                case WeaponCategory.Grenade: return GripType.Grenade;
                case WeaponCategory.SMG: return GripType.SMG;
                case WeaponCategory.Shotgun: return GripType.Shotgun;
                case WeaponCategory.Sniper: case WeaponCategory.DMR: return GripType.Sniper;
                case WeaponCategory.LMG: return GripType.LMG;
                case WeaponCategory.None: return GripType.None;
                default: return GripType.AssaultRifle;
            }
        }

        /// <summary>Prefabdaki el hedefi (ElHedefleri/&lt;Karakter&gt;/&lt;ad&gt;); karakter yoksa ilk karakterinki.</summary>
        public Transform HandTarget(string character, string targetName)
        {
            if (handTargetRoot == null || handTargetRoot.childCount == 0) return null;
            Transform set = handTargetRoot.Find(character);
            if (set == null) set = handTargetRoot.GetChild(0);
            return set.Find(targetName);
        }

        public void SetLayer(int layer)
        {
            foreach (var t in GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
        }

        public void SetShadowsOnly(bool shadowsOnly)
        {
            foreach (var r in Renderers)
                r.shadowCastingMode = shadowsOnly ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly : UnityEngine.Rendering.ShadowCastingMode.On;
        }

        void OnDrawGizmosSelected()
        {
            void P(Transform t, Color c, float r) { if (t == null) return; Gizmos.color = c; Gizmos.DrawWireSphere(t.position, r); }
            P(grip, Color.green, 0.02f);
            P(foreGrip, Color.cyan, 0.02f);
            P(muzzle, Color.red, 0.015f);
            P(magazine, Color.yellow, 0.02f);
            P(sight, Color.magenta, 0.012f);
            P(stock, Color.white, 0.015f);
            if (handTargetRoot != null)
                foreach (Transform set in handTargetRoot)
                    foreach (Transform t in set) { Gizmos.color = t.name.StartsWith("Sag") ? Color.green : Color.cyan; Gizmos.DrawWireCube(t.position, Vector3.one * 0.015f); }
            if (muzzle != null) { Gizmos.color = Color.red; Gizmos.DrawRay(muzzle.position, muzzle.forward * 0.3f); }
        }
    }
}
