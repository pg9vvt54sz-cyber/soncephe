using UnityEngine;

namespace SonCephe.Weapons
{
    public enum WeaponCategory { None = 0, AssaultRifle = 1, Pistol = 2, Knife = 3, Grenade = 4, SMG = 5, Shotgun = 6, Sniper = 7, DMR = 8 }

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
        public Sprite icon;

        [Header("Noktalar")]
        public Transform grip;
        public Transform foreGrip;
        public Transform muzzle;
        public Transform magazine;
        public Transform sight;

        [Tooltip("Şarjör ayrı bir model ise buraya atanır (yoksa şarjör değiştirmede yalnızca el hareket eder).")]
        public GameObject magazineMesh;

        Renderer[] m_Renderers;
        public Renderer[] Renderers => m_Renderers ??= GetComponentsInChildren<Renderer>(true);

        public HoldType Hold
        {
            get
            {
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
            if (muzzle != null) { Gizmos.color = Color.red; Gizmos.DrawRay(muzzle.position, muzzle.forward * 0.3f); }
        }
    }
}
