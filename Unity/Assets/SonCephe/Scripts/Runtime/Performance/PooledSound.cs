using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>Havuzdaki tek seferlik ses: süresi dolunca kendini geri verir (kare başına Update yok, tek zamanlayıcı).</summary>
    public class PooledSound : MonoBehaviour
    {
        [NonSerialized] public AudioSource source;
        BoundedPool<PooledSound> m_Pool;

        public void Play(AudioClip clip, Vector3 pos, float volume, float min, float max, BoundedPool<PooledSound> pool)
        {
            m_Pool = pool;
            transform.position = pos;
            source.clip = clip; source.volume = volume; source.minDistance = min; source.maxDistance = max; source.pitch = 1f;
            source.Play();
            CancelInvoke();
            Invoke(nameof(Done), clip.length + 0.1f);
        }

        void Done() { if (m_Pool != null) m_Pool.Release(this); }
        void OnDisable() => CancelInvoke();
    }
}
