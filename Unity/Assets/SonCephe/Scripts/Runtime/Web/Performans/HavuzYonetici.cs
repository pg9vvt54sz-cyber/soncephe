using System.Collections.Generic;
using SonCephe.Performance;
using UnityEngine;

namespace SonCephe.Web.Performans
{
    /// <summary>Havuzdan alınıp bırakılırken durumunu sıfırlaması gereken bileşenler uygular.</summary>
    public interface IHavuzNesnesi { void Alindi(); void Birakildi(); }

    /// <summary>
    /// Prefab havuzu: patlama, mermi kovanı, iz, vuruş efekti gibi sık oluşan her nesne buradan alınır. Çalışırken bellek ayırmaz.
    /// Süreli nesneler tek zamanlayıcı listesinden geri alınır (nesnelerde Update ya da Destroy(süre) yok). Sayaç, küçültme ve bellek uyarısı ObjectPoolManager'dadır.
    /// </summary>
    public static class HavuzYonetici
    {
        sealed class Uye { public Transform t; public IHavuzNesnesi[] sifir; public ParticleSystem[] parcacik; public Havuz h; public int surum; }
        sealed class Havuz { public BoundedPool<Transform> p; public GameObject prefab; }
        struct Sure { public Uye u; public int surum; public float bitis; }

        static readonly Dictionary<GameObject, Havuz> s_H = new Dictionary<GameObject, Havuz>(32);
        static readonly Dictionary<Transform, Uye> s_U = new Dictionary<Transform, Uye>(256);
        static Sure[] s_S = new Sure[128]; static int s_SN; static float s_Saat;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_H.Clear(); s_U.Clear(); s_S = new Sure[128]; s_SN = 0; s_Saat = 0f; }

        /// <summary>Üst sınırı belirler ve istenen sayıda nesneyi önceden kurar (yükleme ekranında). Çağrılmazsa sınır 64'tür.</summary>
        public static void Isit(GameObject prefab, int sayi, int enCok = 64) { if (prefab != null) Bul(prefab, enCok).p.Prewarm(sayi); }

        static Havuz Bul(GameObject prefab, int enCok)
        {
            if (s_H.TryGetValue(prefab, out var h)) return h;
            KareYonetici.Uyandir();
            h = new Havuz { prefab = prefab };
            var hv = h;
            h.p = ObjectPoolManager.Create<Transform>(prefab.name, enCok, () => Kur(hv), Alindi, Birakildi);
            return s_H[prefab] = h;
        }

        static Transform Kur(Havuz h)
        {
            var go = Object.Instantiate(h.prefab, ObjectPoolManager.Root, false); go.name = h.prefab.name; go.SetActive(false);
            var u = new Uye { t = go.transform, sifir = go.GetComponentsInChildren<IHavuzNesnesi>(true), parcacik = go.GetComponentsInChildren<ParticleSystem>(true), h = h };
            s_U[u.t] = u;
            return u.t;
        }

        static void Alindi(Transform t) { if (!s_U.TryGetValue(t, out var u)) return; u.surum++; foreach (var s in u.sifir) s.Alindi(); }

        static void Birakildi(Transform t)
        {
            if (!s_U.TryGetValue(t, out var u)) return;
            u.surum++;   // eski süre kaydı bu nesneyi bir daha bırakamaz
            foreach (var p in u.parcacik) if (p != null) p.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            foreach (var s in u.sifir) s.Birakildi();
        }

        /// <summary>Nesneyi alır, yerleştirir ve açar. sure &gt; 0 ise o kadar saniye sonra kendiliğinden geri döner. ebeveyn verilirse konum dünya konumudur.</summary>
        public static GameObject Al(GameObject prefab, Vector3 konum, Quaternion donus, float sure = 0f, Transform ebeveyn = null)
        {
            if (prefab == null) return null;
            var t = Bul(prefab, 64).p.Get(); if (t == null) return null;
            t.SetParent(ebeveyn, false);
            t.localScale = prefab.transform.localScale; t.SetPositionAndRotation(konum, donus);
            if (!s_U.TryGetValue(t, out var u)) return t.gameObject;
            for (int i = 0; i < u.parcacik.Length; i++) if (u.parcacik[i] != null && u.parcacik[i].main.playOnAwake) { u.parcacik[i].Clear(false); u.parcacik[i].Play(false); }
            if (sure > 0f)
            {
                if (s_SN == s_S.Length) System.Array.Resize(ref s_S, s_SN * 2);
                s_S[s_SN++] = new Sure { u = u, surum = u.surum, bitis = s_Saat + sure };
            }
            return t.gameObject;
        }

        /// <summary>Geri verir. Havuzdan gelmeyen nesne için false.</summary>
        public static bool Birak(GameObject go) => go != null && s_U.TryGetValue(go.transform, out var u) && u.h.p.Release(u.t);

        /// <summary>Prefabın içeriği boşaltılmadan önce (harita değişimi): bütün kopyalar yok edilir, havuz kapanır.</summary>
        public static void Sil(GameObject prefab)
        {
            if (ReferenceEquals(prefab, null) || !s_H.TryGetValue(prefab, out var h)) return;
            s_H.Remove(prefab); h.p.Clear(); ObjectPoolManager.Remove(h.p); Ayikla();
        }

        static readonly List<Transform> s_Olu = new List<Transform>(32);
        static void Ayikla()
        {
            s_Olu.Clear();
            foreach (var k in s_U) if (k.Key == null || !s_H.TryGetValue(k.Value.h.prefab, out var h) || h != k.Value.h) s_Olu.Add(k.Key);
            for (int i = 0; i < s_Olu.Count; i++) s_U.Remove(s_Olu[i]);
            s_Olu.Clear();
        }

        internal static void Kare(float dt)
        {
            s_Saat += dt;
            for (int i = s_SN - 1; i >= 0; i--)
            {
                ref var s = ref s_S[i];
                if (s.surum == s.u.surum && s.bitis > s_Saat) continue;
                var u = s.surum == s.u.surum ? s.u : null;
                s_S[i] = s_S[--s_SN]; s_S[s_SN] = default;
                if (u != null) u.h.p.Release(u.t);
            }
        }

        /// <summary>Dakikada bir: havuz küçülürken yok edilen nesnelerin kayıtları silinir.</summary>
        internal static void Bakim() { if (s_U.Count > 0) Ayikla(); }
    }
}
