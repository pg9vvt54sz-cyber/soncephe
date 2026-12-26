using System.Collections;
using UnityEngine;

namespace AliCharacter
{
    public enum AliPickupKind { Weapon, Ammo, Bag, Health, Grenade, Scope }

    /// <summary>Yerdeki eşya. Eğitim alanında bir süre sonra yeniden belirir.</summary>
    public class AliPickup : MonoBehaviour
    {
        public AliPickupKind kind; public AliWeaponDefinition weapon; public AliScopeType scope = AliScopeType.RedDot; public int amount = 60; public float respawn = 8f; public Transform grip; public GameObject visual; public string label;
        public bool Available { get; private set; } = true;
        public Vector3 HandPoint => grip != null ? grip.position : transform.position + Vector3.up * 0.08f;
        public string Label => !string.IsNullOrEmpty(label) ? label : kind == AliPickupKind.Weapon && weapon != null ? weapon.displayName : kind == AliPickupKind.Scope ? AliScope.Label(scope) : kind.ToString();

        public bool Take(AliContext c)
        {
            if (!Available) return false;
            switch (kind)
            {
                case AliPickupKind.Weapon: AliWeaponDefinition old = c.Weapons.Give(weapon, true); if (old != null && old != weapon) { Drop(old, c.Root.position + c.YawRotation * new Vector3(0.5f, 0f, 0.4f)); } break;
                case AliPickupKind.Ammo: c.Weapons.AddAmmo(amount); break;
                case AliPickupKind.Bag: if (c.Weapons.BagLevel >= amount) return false; c.Weapons.BagLevel = amount; break;
                case AliPickupKind.Health: c.Weapons.medkits += amount; break;
                case AliPickupKind.Grenade: c.Weapons.grenades += amount; if (weapon != null && c.Weapons.Slots[AliWeaponController.Grenade] == null) c.Weapons.Give(weapon, false); break;
                case AliPickupKind.Scope: if (!c.Weapons.MountScope(scope)) return false; break;
            }
            AliSfx.Play(AliSound.Pickup, transform.position); Available = false; if (visual != null) visual.SetActive(false); if (respawn > 0f) StartCoroutine(Back()); else Destroy(gameObject, 0.1f); return true;
        }
        IEnumerator Back() { yield return new WaitForSeconds(respawn); Available = true; if (visual != null) visual.SetActive(true); }

        /// <summary>Değiştirilen silah yere düşer.</summary>
        public static AliPickup Drop(AliWeaponDefinition d, Vector3 at)
        {
            if (Physics.Raycast(at + Vector3.up, Vector3.down, out RaycastHit h, 4f, AliLayers.Solid, QueryTriggerInteraction.Ignore)) at = h.point; var g = new GameObject("Drop_" + d.name); g.transform.SetPositionAndRotation(at + Vector3.up * 0.06f, Quaternion.Euler(0f, Random.Range(0f, 360f), 90f));
            var v = Instantiate(d.prefab, g.transform, false); foreach (var c in v.GetComponentsInChildren<Collider>()) c.enabled = false; var w = v.GetComponent<AliWeapon>(); if (w != null) { if (w.magazine != null) w.magazine.gameObject.SetActive(false); w.enabled = false; }
            var s = g.AddComponent<SphereCollider>(); s.isTrigger = true; s.radius = 0.4f; int l = LayerMask.NameToLayer(AliLayers.Pickup); if (l >= 0) AliLayers.SetRecursive(g, l); var p = g.AddComponent<AliPickup>(); p.kind = AliPickupKind.Weapon; p.weapon = d; p.respawn = 0f; p.visual = v; return p;
        }
    }
}
