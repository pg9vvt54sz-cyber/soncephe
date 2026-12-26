using UnityEngine;

namespace AliCharacter
{
    /// <summary>Kurulum aracının eklediği gövde parçaları. Yaşarken çarpışmazlar.</summary>
    public class AliRagdoll : MonoBehaviour
    {
        public Animator animator; public Rigidbody[] bodies = new Rigidbody[0]; public Collider[] colliders = new Collider[0]; CharacterController m_Body; public bool Active { get; private set; }
        void Awake() { m_Body = GetComponentInParent<CharacterController>(); Set(false); }
        void Set(bool on) { Active = on; foreach (var b in bodies) if (b != null) { b.isKinematic = !on; b.interpolation = on ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None; } foreach (var c in colliders) if (c != null) c.enabled = on; }
        public void Activate(Vector3 v) { if (Active || bodies.Length == 0) return; if (m_Body != null) m_Body.enabled = false; animator.enabled = false; Set(true); foreach (var b in bodies) if (b != null) b.linearVelocity = v; }
        public void Deactivate() { if (!Active) return; Set(false); animator.enabled = true; animator.Rebind(); if (animator.TryGetComponent(out UnityEngine.Animations.Rigging.RigBuilder rig)) rig.Build(); /* Rebind, Animation Rigging bağlantılarını koparır */ if (m_Body != null) m_Body.enabled = true; }
    }
}
