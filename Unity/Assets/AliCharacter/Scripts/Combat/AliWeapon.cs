using UnityEngine;

namespace AliCharacter
{
    /// <summary>Sahnedeki silah örneği: mermi durumu, takılı dürbün, namlu ve nişangâh noktaları.</summary>
    public class AliWeapon : MonoBehaviour
    {
        public AliWeaponDefinition definition; public Transform muzzle, sight; [Tooltip("Silah orijininde duran, içinde şarjör görseli olan nesne")] public Transform magazine; [Tooltip("Silahın üstündeki şarjör (varsa); eldeyken gizlenir")] public Renderer gunMagazine; public float scopeRaise = 0.045f; Vector3 m_Sight0; public GameObject[] scopeModels = new GameObject[8]; public Renderer[] bodyRenderers = new Renderer[0];
        public AmmoState Ammo { get; private set; } = new AmmoState();
        public AliScopeType Scope { get; private set; }
        public Transform Sight => sight != null ? sight : transform;
        public Transform Muzzle => muzzle != null ? muzzle : transform;
        bool m_Ready, m_MagInHand;

        public void Setup()
        {
            if (m_Ready) return; m_Ready = true; if (sight != null) m_Sight0 = sight.localPosition; Ammo.magSize = definition.magazine; Ammo.mag = definition.magazine; Ammo.reserve = definition.startReserve; Mount(definition.scope); foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false; if (magazine != null) magazine.gameObject.SetActive(false);
        }
        public void Mount(AliScopeType t) { Scope = t; if (sight != null && m_Ready) sight.localPosition = m_Sight0 + (t == AliScopeType.Iron ? Vector3.zero : Vector3.up * scopeRaise); for (int i = 0; i < scopeModels.Length; i++) if (scopeModels[i] != null) scopeModels[i].SetActive(i == (int)t); }
        public void ShowBody(bool on) { foreach (var r in bodyRenderers) if (r != null && r != gunMagazine && r.enabled != on) r.enabled = on; if (gunMagazine != null) gunMagazine.enabled = on && !m_MagInHand; var sm = scopeModels[(int)Scope]; if (sm != null && sm.activeSelf != on) sm.SetActive(on); }

        /// <summary>Şarjör değiştirirken elde görünen şarjör; ölçülmüş el-şarjör ilişkisiyle avuçta durur.</summary>
        public void UpdateMagazine(Transform hand, Quaternion restLeft, bool inHand)
        {
            if (magazine == null || !definition.magazineHand.valid) return; if (inHand != m_MagInHand) { m_MagInHand = inHand; magazine.gameObject.SetActive(inHand); if (gunMagazine != null) gunMagazine.enabled = !inHand; }
            if (!inHand) return; Quaternion q = hand.rotation * Quaternion.Inverse(definition.magazineHand.rotation * restLeft); magazine.SetPositionAndRotation(hand.position - q * definition.magazineHand.wrist, q);
        }
    }
}
