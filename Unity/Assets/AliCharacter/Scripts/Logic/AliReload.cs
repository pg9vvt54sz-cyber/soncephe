using System;

namespace AliCharacter
{
    [Serializable]
    public sealed class AmmoState
    {
        public int mag, magSize = 30, reserve = 90;
        public bool CanReload => mag < magSize && reserve > 0;
        public bool TryFire() { if (mag <= 0) return false; mag--; return true; }
        /// <summary>Yedekten şarjöre en çok n mermi geçirir; toplam değişmez.</summary>
        public int Transfer(int n) { int k = Math.Max(0, Math.Min(n, Math.Min(magSize - mag, reserve))); mag += k; reserve -= k; return k; }
    }

    /// <summary>
    /// Şarjör değiştirme. Mermi yalnız şarjör takıldığı anda, yalnız bir kez geçer: takılmadan iptalde mermi değişmez, takıldıktan sonra iptalde geri alınmaz.
    /// Pompalıda fişekler tek tek girer ve istenince kesilir.
    /// </summary>
    public sealed class AliReload
    {
        /// <summary>Kliplerdeki olay anları (klibin oranı). uret_anim.py/klipler.py içindeki el yoluyla aynıdır.</summary>
        public const float MagOut = 0.22f, MagInTactical = 0.76f, EmptyScale = 65f / 89f;
        public static float MagOutAt(bool empty) => empty ? MagOut * EmptyScale : MagOut;
        public static float MagInAt(bool empty) => empty ? MagInTactical * EmptyScale : MagInTactical;

        AmmoState m_Ammo; float m_Duration; bool m_PerShell, m_Applied, m_StopAfter;
        public bool Running { get; private set; }
        public bool Empty { get; private set; }
        public float Progress { get; private set; }
        public float Duration => m_Duration;
        /// <summary>Şarjör sol elde (görsel).</summary>
        public bool MagInHand => Running && !m_PerShell && Progress >= MagOutAt(Empty) && Progress < MagInAt(Empty);

        public bool Start(AmmoState ammo, float tactical, float empty, bool perShell)
        {
            if (Running || ammo == null || !ammo.CanReload) return false;
            m_Ammo = ammo; Empty = ammo.mag == 0; m_PerShell = perShell; m_Duration = Math.Max(0.05f, Empty && !perShell ? empty : tactical);
            Progress = 0f; m_Applied = m_StopAfter = false; Running = true; return true;
        }

        /// <summary>true: bu adımda mermi geçti.</summary>
        public bool Tick(float dt)
        {
            if (!Running) return false;
            bool moved = false; Progress += dt / m_Duration;
            if (!m_Applied && Progress >= (m_PerShell ? 0.6f : MagInAt(Empty))) { m_Applied = true; moved = m_Ammo.Transfer(m_PerShell ? 1 : m_Ammo.magSize) > 0; }
            if (Progress < 1f) return moved;
            if (m_PerShell && !m_StopAfter && m_Ammo.CanReload) { Progress -= 1f; if (Progress >= 1f) Progress = 0f; m_Applied = false; }
            else { Running = false; Progress = 0f; }
            return moved;
        }

        public void Cancel() { Running = false; Progress = 0f; m_Ammo = null; }
        /// <summary>Pompalı: elindeki fişek girsin, sonra dursun.</summary>
        public void StopAfterShell() => m_StopAfter = true;
    }
}
