using SonCephe.Combat;
using SonCephe.Items;
using UnityEngine;

namespace SonCephe.Throwables
{
    public enum ThrowableKind { Frag = 0, Smoke = 1 }

    /// <summary>
    /// Fırlatılan el bombası / sis bombası. Gerçek Rigidbody fiziği: duvar ve zeminden seker, yuvarlanır.
    /// Fünye süresi dolunca: el bombası Explosion.Apply (yarıçap 9 m, en çok 160 hasar, duvar arkasına geçmez) + efekt;
    /// sis bombası 18 sn'lik SmokeVolume bırakır.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class ThrowableProjectile : MonoBehaviour
    {
        public ThrowableKind kind = ThrowableKind.Frag;
        public float fuse = 4.5f;
        public float radius = 9f;
        public float maxDamage = 160f;
        public AudioClip bounceClip;

        public GameObject Instigator { get; private set; }
        public float TimeLeft => fuse - m_T;

        Rigidbody m_Rb;
        AudioSource m_Audio;
        float m_T;
        bool m_Done;

#if UNITY_6000_0_OR_NEWER
        static PhysicsMaterial s_Bouncy;
        static PhysicsMaterial Bouncy => s_Bouncy != null ? s_Bouncy : (s_Bouncy = new PhysicsMaterial("SC_Bomba") { bounciness = 0.35f, dynamicFriction = 0.55f, staticFriction = 0.7f, bounceCombine = PhysicsMaterialCombine.Maximum, frictionCombine = PhysicsMaterialCombine.Average });
#else
        static PhysicMaterial s_Bouncy;
        static PhysicMaterial Bouncy => s_Bouncy != null ? s_Bouncy : (s_Bouncy = new PhysicMaterial("SC_Bomba") { bounciness = 0.35f, dynamicFriction = 0.55f, staticFriction = 0.7f, bounceCombine = PhysicMaterialCombine.Maximum, frictionCombine = PhysicMaterialCombine.Average });
#endif

        /// <summary>Görsel modelden fırlatılabilir nesne kurar (collider, rigidbody, fizik malzemesi).</summary>
        public static ThrowableProjectile Build(GameObject visual, ThrowableKind kind)
        {
            var go = visual;
            go.name = kind == ThrowableKind.Frag ? "ElBombasi_Firlatilan" : "SisBombasi_Firlatilan";
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) Destroy(c);
            var rb = go.GetComponent<Rigidbody>(); if (rb == null) rb = go.AddComponent<Rigidbody>();
            rb.mass = 0.45f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var col = go.AddComponent<SphereCollider>();
            col.radius = 0.05f;
            col.sharedMaterial = Bouncy;
            var p = go.AddComponent<ThrowableProjectile>();
            p.kind = kind;
            return p;
        }

        void Awake()
        {
            m_Rb = GetComponent<Rigidbody>();
            m_Audio = gameObject.AddComponent<AudioSource>();
            m_Audio.spatialBlend = 1f; m_Audio.maxDistance = 40f; m_Audio.playOnAwake = false;
            Audio.SoundBank.Assign(this);
        }

        public void Launch(Vector3 velocity, Vector3 angular, GameObject instigator, float fuseLeft)
        {
            Instigator = instigator;
            fuse = fuseLeft;
            m_T = 0f;
            transform.SetParent(null, true);
            m_Rb.isKinematic = false;
#if UNITY_6000_0_OR_NEWER
            m_Rb.linearVelocity = velocity;
#else
            m_Rb.velocity = velocity;
#endif
            m_Rb.angularVelocity = angular;
            if (instigator != null)
            {
                var mine = GetComponent<Collider>();
                foreach (var c in instigator.GetComponentsInChildren<Collider>()) Physics.IgnoreCollision(mine, c, true);
            }
        }

        void OnCollisionEnter(Collision c)
        {
            if (bounceClip != null && c.relativeVelocity.sqrMagnitude > 1f) m_Audio.PlayOneShot(bounceClip, Mathf.Clamp01(c.relativeVelocity.magnitude / 10f));
        }

        void Update()
        {
            if (m_Done) return;
            m_T += Time.deltaTime;
            if (m_T >= fuse) Detonate();
        }

        public void Detonate()
        {
            if (m_Done) return;
            m_Done = true;
            Vector3 pos = transform.position + Vector3.up * 0.15f;
            if (kind == ThrowableKind.Frag)
            {
                Explosion.Apply(pos, radius, maxDamage, Instigator, ItemIds.ElBombasi);
                ExplosionFx.Play(pos);
                Destroy(gameObject);
            }
            else
            {
                SmokeVolume.Spawn(transform.position);
                // sis bombası kabı yerde kalır, bir süre sonra kaybolur
                Destroy(gameObject, 20f);
            }
        }
    }
}
