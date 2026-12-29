using System;
using System.Collections.Generic;

namespace SonCephe.Performance
{
    /// <summary>Havuzların ortak yüzü (ObjectPoolManager toplu küçültme, durum ve temizlik için kullanır).</summary>
    public interface IPool
    {
        string Name { get; }
        int ActiveCount { get; }
        int IdleCount { get; }
        int Created { get; }
        int Recycled { get; }
        void Tick(float dt);
        void Trim(int keepIdle);
        void ReleaseAll();
        void Clear();
    }

    /// <summary>
    /// Kapasite sınırlı genel havuz (saf). Toplam nesne sayısı maxTotal'ı aşmaz: sınırda en eski etkin nesne geri alınıp yeniden verilir.
    /// Boşta bekleyenler, son dönemin en yüksek kullanımına göre kademeli küçültülür. Alırken ve bırakırken durum sıfırlama çağrılır.
    /// Dışarıdan yok edilmiş nesneler (sahne kapanması) isAlive ile ayıklanır.
    /// </summary>
    public sealed class BoundedPool<T> : IPool where T : class
    {
        readonly Func<T> m_Create;
        readonly Action<T> m_OnGet, m_OnRelease, m_Destroy;
        readonly Func<T, bool> m_Alive;
        readonly List<T> m_Idle;
        readonly List<T> m_Active;
        readonly int m_MaxTotal;
        readonly float m_ShrinkAfter;
        float m_Timer; int m_Peak;

        /// <summary>Maç boyunca hazır tutulacak nesne sayısı: süreyle küçültme bunun altına inmez (bellek uyarısı ve yükleme ekranı yine boşaltır).</summary>
        public int Reserve { get; set; }

        public string Name { get; }
        public int MaxTotal => m_MaxTotal;
        public int ActiveCount => m_Active.Count;
        public int IdleCount => m_Idle.Count;
        public int Total => m_Active.Count + m_Idle.Count;
        public int Created { get; private set; }
        public int Recycled { get; private set; }

        public BoundedPool(string name, int maxTotal, Func<T> create, Action<T> onGet, Action<T> onRelease, Action<T> destroy, Func<T, bool> isAlive = null, float shrinkAfter = 20f)
        {
            Name = name; m_MaxTotal = Math.Max(1, maxTotal);
            m_Create = create ?? throw new ArgumentNullException(nameof(create));
            m_OnGet = onGet; m_OnRelease = onRelease; m_Destroy = destroy; m_Alive = isAlive; m_ShrinkAfter = shrinkAfter;
            m_Idle = new List<T>(Math.Min(16, m_MaxTotal)); m_Active = new List<T>(Math.Min(16, m_MaxTotal));
        }

        bool Alive(T x) => x != null && (m_Alive == null || m_Alive(x));

        public T Get()
        {
            T x = null;
            while (m_Idle.Count > 0 && x == null)
            {
                int i = m_Idle.Count - 1;
                var c = m_Idle[i]; m_Idle.RemoveAt(i);
                if (Alive(c)) x = c;
            }
            if (x == null && m_Active.Count >= m_MaxTotal) x = Oldest();
            if (x == null) { x = m_Create(); if (x == null) return null; Created++; }
            m_Active.Add(x);
            if (m_Active.Count > m_Peak) m_Peak = m_Active.Count;
            m_OnGet?.Invoke(x);
            return x;
        }

        /// <summary>Sınırda: en eski etkin nesne bırakılmış gibi sıfırlanır ve yeniden kullanılır.</summary>
        T Oldest()
        {
            while (m_Active.Count >= m_MaxTotal)
            {
                var c = m_Active[0]; m_Active.RemoveAt(0);
                if (!Alive(c)) continue;   // ölü kayıt yer açtı
                m_OnRelease?.Invoke(c); Recycled++;
                return c;
            }
            return null;
        }

        /// <summary>Nesneyi geri verir. Havuza ait olmayan ya da zaten bırakılmış nesne yok sayılır (çift bırakma koruması).</summary>
        public bool Release(T x)
        {
            if (x == null) return false;
            int i = m_Active.IndexOf(x);
            if (i < 0) return false;
            m_Active.RemoveAt(i);
            if (!Alive(x)) return false;
            m_OnRelease?.Invoke(x);
            m_Idle.Add(x);
            return true;
        }

        public void Prewarm(int n)
        {
            n = Math.Min(n, m_MaxTotal);
            while (Total < n) { var x = m_Create(); if (x == null) return; Created++; m_OnRelease?.Invoke(x); m_Idle.Add(x); }
        }

        /// <summary>Küçültme zamanlayıcısı: dönem sonunda, o dönemin en yüksek kullanımını aşan boşların yarısı bırakılır.</summary>
        public void Tick(float dt)
        {
            m_Timer += dt;
            if (m_Timer < m_ShrinkAfter) return;
            m_Timer = 0f;
            int keep = Math.Max(0, Math.Max(m_Peak, Math.Min(Reserve, m_MaxTotal)) - m_Active.Count);
            m_Peak = m_Active.Count;
            int extra = m_Idle.Count - keep;
            if (extra > 0) Trim(m_Idle.Count - (extra + 1) / 2);
        }

        public void Trim(int keepIdle)
        {
            keepIdle = Math.Max(0, keepIdle);
            while (m_Idle.Count > keepIdle)
            {
                int i = m_Idle.Count - 1;
                var x = m_Idle[i]; m_Idle.RemoveAt(i);
                if (Alive(x)) m_Destroy?.Invoke(x);
            }
        }

        /// <summary>Bütün etkin nesneleri geri alır (sahne değişimi).</summary>
        public void ReleaseAll() { while (m_Active.Count > 0) { int n = m_Active.Count; Release(m_Active[n - 1]); if (m_Active.Count == n) m_Active.RemoveAt(n - 1); } }

        public void Clear()
        {
            Trim(0);
            for (int i = 0; i < m_Active.Count; i++) if (Alive(m_Active[i])) m_Destroy?.Invoke(m_Active[i]);
            m_Active.Clear(); m_Peak = 0;
        }
    }
}
