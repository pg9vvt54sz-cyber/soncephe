using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Combat
{
    /// <summary>İsabet kutusu: kemiğe bağlı collider + bölge. Mermi ışınları bu kutulara çarpar.</summary>
    public class Hitbox : MonoBehaviour
    {
        public HitZone zone = HitZone.Body;
        public CharacterHealth owner;
        public Collider Collider { get; private set; }

        void Awake()
        {
            Collider = GetComponent<Collider>();
            if (owner == null) owner = GetComponentInParent<CharacterHealth>();
        }
    }
}
