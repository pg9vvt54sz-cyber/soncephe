using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Combat
{
    /// <summary>Alan hasarı: mesafeyle azalır, duvarın arkasındakilere geçmez (görüş hattı kontrolü).</summary>
    public static class Explosion
    {
        static readonly Collider[] s_Hits = new Collider[64];
        static readonly HashSet<IDamageable> s_Done = new HashSet<IDamageable>();

        /// <param name="blockMask">Hasarı kesen katmanlar (duvarlar, zemin).</param>
        public static int Apply(Vector3 pos, float radius, float maxDamage, GameObject instigator, string weaponId, int blockMask = ~0, float physicsForce = 600f)
        {
            AI.AINoise.Emit(pos, 160f, instigator);
            int n = Physics.OverlapSphereNonAlloc(pos, radius, s_Hits, ~0, QueryTriggerInteraction.Ignore);
            s_Done.Clear();
            int hitCount = 0;
            for (int i = 0; i < n; i++)
            {
                var c = s_Hits[i];
                var rb = c.attachedRigidbody;
                if (rb != null && !rb.isKinematic) rb.AddExplosionForce(physicsForce, pos, radius, 0.6f, ForceMode.Impulse);
                var dmg = CombatEvents.FindDamageable(c);
                if (dmg == null || !dmg.IsAlive || s_Done.Contains(dmg)) continue;
                Vector3 target = c.bounds.center;
                float dist = Vector3.Distance(pos, target);
                if (dist > radius) continue;
                // görüş hattı: aradaki ilk engel hedefin kendisi değilse hasar yok
                Vector3 dir = target - pos;
                if (dir.sqrMagnitude > 0.01f && Physics.Raycast(pos, dir.normalized, out var hit, dist, blockMask, QueryTriggerInteraction.Ignore))
                {
                    var other = CombatEvents.FindDamageable(hit.collider);
                    if (other != dmg && hit.distance < dist - 0.3f) continue;
                }
                s_Done.Add(dmg);
                float k = 1f - Mathf.Clamp01(dist / radius);
                float amount = maxDamage * (0.15f + 0.85f * k * k);
                dmg.ApplyDamage(new DamageInfo
                {
                    amount = amount, type = DamageType.Explosion, zone = HitZone.Body, point = target,
                    direction = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector3.up, instigator = instigator, weaponId = weaponId,
                });
                hitCount++;
            }
            return hitCount;
        }
    }
}
