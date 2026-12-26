using System.Collections.Generic;
using UnityEngine;

namespace AliCharacter
{
    [RequireComponent(typeof(Rigidbody))]
    public class AliThrowable : MonoBehaviour
    {
        static readonly Collider[] s_Hits = new Collider[48]; static readonly HashSet<IAliDamageable> s_Done = new HashSet<IAliDamageable>();
        float m_Left; AliWeaponDefinition m_Def; GameObject m_Source, m_Blast;
        public void Launch(Vector3 v, AliWeaponDefinition d, GameObject source, GameObject blast, Collider ignore)
        {
            m_Def = d; m_Source = source; m_Blast = blast; m_Left = d.fuse; var b = GetComponent<Rigidbody>(); b.linearVelocity = v; b.angularVelocity = Random.insideUnitSphere * 9f; if (ignore != null && ignore.enabled) foreach (var c in GetComponentsInChildren<Collider>()) Physics.IgnoreCollision(c, ignore);
        }
        void OnCollisionEnter(Collision c) { float v = c.relativeVelocity.magnitude; if (m_Def != null && v > 1.2f) AliSfx.Play(AliSound.Grenade_Bounce, transform.position, Mathf.Clamp01(v / 8f)); }
        void Update()
        {
            if (m_Def == null || (m_Left -= Time.deltaTime) > 0f) return; Vector3 p = transform.position + Vector3.up * 0.15f; int n = Physics.OverlapSphereNonAlloc(p, m_Def.blastRadius, s_Hits, ~0, QueryTriggerInteraction.Ignore); s_Done.Clear();
            for (int i = 0; i < n; i++)
            {
                Vector3 at = s_Hits[i].bounds.center; float k = 1f - Mathf.Clamp01(Vector3.Distance(p, at) / m_Def.blastRadius); if (Physics.Linecast(p, at, out RaycastHit h, AliLayers.Shoot, QueryTriggerInteraction.Ignore) && h.collider != s_Hits[i] && !h.transform.IsChildOf(s_Hits[i].transform.root)) continue;       // siper korur
                var t = s_Hits[i].GetComponentInParent<IAliDamageable>(); if (t != null && s_Done.Add(t)) t.TakeHit(new AliHit { Damage = m_Def.damage * k, Point = at, Direction = (at - p).normalized, Normal = Vector3.up, Source = m_Source, Explosion = true }); if (s_Hits[i].attachedRigidbody != null) s_Hits[i].attachedRigidbody.AddExplosionForce(260f, p, m_Def.blastRadius, 0.4f, ForceMode.Impulse);
            }
            AliSfx.Play(AliSound.Explosion, p); AliPool.Get(m_Blast, p, Quaternion.identity); m_Def = null; AliPool.Release(gameObject);
        }
    }
}
