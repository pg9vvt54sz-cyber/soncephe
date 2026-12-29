using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Merkezi nesne havuzu: patlama, sis, füze, roket, araç sesi gibi sık oluşup yok olan nesneler tek kayıtta tutulur.
    /// Her havuzun üst sınırı vardır (sınırda en eskisi geri alınır); boştakiler kullanım azalınca küçülür; bellek uyarısında boşaltılır.
    /// Kurşun izi / mermi deliği / namlu alevi zaten CombatEffects'in sabit halkalarındadır, yerdeki eşya WorldItem'dadır: ikinci havuz kurulmadı.
    /// </summary>
    public static class ObjectPoolManager
    {
        static readonly List<IPool> s_Pools = new List<IPool>(8);
        static Transform s_Root;

        public static IReadOnlyList<IPool> Pools => s_Pools;

        /// <summary>Havuz nesnelerinin durduğu, sahneler arası kalıcı kök.</summary>
        public static Transform Root
        {
            get
            {
                if (s_Root == null) { s_Root = new GameObject("NesneHavuzu").transform; if (Application.isPlaying) UnityEngine.Object.DontDestroyOnLoad(s_Root.gameObject); }
                return s_Root;
            }
        }

        /// <summary>
        /// Bileşen havuzu kurar. create: kapalı nesne üretir. Alırken nesne açılır, bırakırken kapatılıp köke taşınır;
        /// onGet/onRelease durum sıfırlaması içindir.
        /// </summary>
        public static BoundedPool<T> Create<T>(string name, int maxTotal, Func<T> create, Action<T> onGet = null, Action<T> onRelease = null) where T : Component
        {
            var p = new BoundedPool<T>(name, maxTotal, create,
                x => { x.gameObject.SetActive(true); onGet?.Invoke(x); },
                x => { onRelease?.Invoke(x); x.gameObject.SetActive(false); x.transform.SetParent(Root, false); },
                x => UnityEngine.Object.Destroy(x.gameObject),
                x => x != null);
            s_Pools.Add(p);
            return p;
        }

        /// <summary>Saniyede bir (MobilePerformanceManager).</summary>
        public static void Tick(float dt) { for (int i = 0; i < s_Pools.Count; i++) s_Pools[i].Tick(dt); }

        public static void TrimAll(int keepIdle) { for (int i = 0; i < s_Pools.Count; i++) s_Pools[i].Trim(keepIdle); }

        /// <summary>Tekil sahne değişince (MobilePerformanceManager): önceki sahneden süren duman, patlama, ses geri alınır.</summary>
        public static void ReleaseAll() { for (int i = 0; i < s_Pools.Count; i++) s_Pools[i].ReleaseAll(); }

        public static int TotalActive { get { int n = 0; for (int i = 0; i < s_Pools.Count; i++) n += s_Pools[i].ActiveCount; return n; } }
        public static int TotalIdle { get { int n = 0; for (int i = 0; i < s_Pools.Count; i++) n += s_Pools[i].IdleCount; return n; } }

        // ------------------------------------------------------------ ortak: konumlu tek seferlik ses
        static BoundedPool<PooledSound> s_Sounds;

        /// <summary>AudioSource.PlayClipAtPoint yerine: her seferinde nesne oluşturup yok etmez (varsayılan uzaklıklar aynıdır, ses değişmez).</summary>
        public static void PlaySound(AudioClip clip, Vector3 pos, float volume, float minDistance = 1f, float maxDistance = 500f)
        {
            if (clip == null) return;
            var p = Sounds.Get();
            if (p != null) p.Play(clip, pos, volume, minDistance, maxDistance, s_Sounds);
        }

        static BoundedPool<PooledSound> Sounds => s_Sounds ??= Create("Ses", 12, () =>
        {
            var go = new GameObject("HavuzSes"); go.transform.SetParent(Root, false); go.SetActive(false);
            var a = go.AddComponent<AudioSource>(); a.playOnAwake = false; a.spatialBlend = 1f; a.rolloffMode = AudioRolloffMode.Logarithmic;
            var ps = go.AddComponent<PooledSound>(); ps.source = a;
            return ps;
        }, null, s => s.source.Stop());

        /// <summary>Maç başında hazırlanan ses kaynakları (GameOptimizationManager).</summary>
        public static void WarmSounds(int total, int reserve) { Sounds.Reserve = reserve; Sounds.Prewarm(total); }
    }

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
