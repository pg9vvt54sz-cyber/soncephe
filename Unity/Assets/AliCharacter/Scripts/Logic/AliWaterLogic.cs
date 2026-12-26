using System;

namespace AliCharacter
{
    /// <summary>Su derinliği → yürüme/yüzme. Giriş ve çıkış eşikleri farklıdır; kıyıda iki durum arasında titremez.</summary>
    [Serializable]
    public sealed class WaterRules
    {
        public float swimEnter = 1.35f, swimExit = 1.12f, minStateTime = 0.35f, wadeStart = 0.25f, wadeSlow = 0.55f, diveMinDepth = 2f;
        /// <summary>Yüzerken ayak tabanının (karakter kökünün) su yüzüne göre derinliği.</summary>
        public float floatDepth = 1.32f;

        /// <param name="depth">Tabandan su yüzüne yükseklik; su yoksa 0.</param>
        public bool Swimming(bool now, float depth, float sinceChange) => sinceChange < minStateTime ? now : now ? depth > swimExit : depth > swimEnter;
        public float WadeFactor(float depth) { float k = (depth - wadeStart) / Math.Max(0.01f, swimEnter - wadeStart); k = k < 0f ? 0f : k > 1f ? 1f : k; return 1f + (wadeSlow - 1f) * k; }
        public bool CanDive(float depth) => depth >= diveMinDepth;
    }

    [Serializable]
    public sealed class OxygenLogic
    {
        public float capacity = 35f, recover = 9f, damagePerSecond = 9f;
        [NonSerialized] public float left = 35f;
        public float Ratio => capacity <= 0f ? 0f : left / capacity;
        /// <summary>Boğulma hasarı döndürür.</summary>
        public float Tick(bool underwater, float dt)
        {
            if (!underwater) { left = Math.Min(capacity, left + recover * dt); return 0f; }
            float over = dt - left; left = Math.Max(0f, left - dt); return over > 0f ? damagePerSecond * over : 0f;
        }
    }

    [Serializable]
    public sealed class ParachuteRules
    {
        public float autoOpen = 95f, minOpen = 28f, fallNormal = 46f, fallDive = 66f, fallGlide = 36f, forwardNormal = 16f, forwardDive = 24f, forwardGlide = 28f;
        public float sink = 6.2f, sinkBrake = 3f, sinkFast = 9.5f, glide = 9f, glideFast = 14f, glideBrake = 4f, turnRate = 62f, flareHeight = 7f;

        public bool ShouldAutoOpen(float height) => height <= autoOpen;
        public bool CanOpen(float height) => height > minOpen;
        /// <summary>y: -1 aşağı bakış (dalış) … +1 yukarı (süzülme).</summary>
        public void Freefall(float pitch, float push, out float down, out float forward)
        {
            float d = Math.Max(0f, -pitch) * push, g = Math.Max(0f, pitch) * push;
            down = fallNormal + (fallDive - fallNormal) * d + (fallGlide - fallNormal) * g; forward = push * (forwardNormal + (forwardDive - forwardNormal) * d + (forwardGlide - forwardNormal) * g);
        }
        /// <summary>stick: ileri +1 hızlı alçalır, geri -1 frenler; yere yakınken kendiliğinden yumuşar (flare).</summary>
        public void Canopy(float stick, float height, out float down, out float forward)
        {
            down = stick >= 0f ? sink + (sinkFast - sink) * stick : sink + (sinkBrake - sink) * -stick; forward = stick >= 0f ? glide + (glideFast - glide) * stick : glide + (glideBrake - glide) * -stick;
            if (height < flareHeight) { float k = 1f - Math.Max(0f, height) / flareHeight; down += (sinkBrake * 0.8f - down) * k; }
        }
    }

    /// <summary>Can, yere düşme (yaralı), kanama, kaldırma ve ölüm.</summary>
    [Serializable]
    public sealed class HealthLogic
    {
        public float max = 100f, knockMax = 100f, bleedPerSecond = 1.6f, reviveHealth = 20f, injuredBelow = 35f, invulnerableAfterKnock = 0.4f;
        public bool canBeKnocked = true;
        [NonSerialized] public float hp = 100f, knockHp;
        [NonSerialized] public LifeState state = LifeState.Healthy;
        [NonSerialized] public int knockCount;
        float m_Grace;

        public void Reset() { hp = max; knockHp = 0f; knockCount = 0; m_Grace = 0f; state = LifeState.Healthy; }

        public LifeState Damage(float d)
        {
            if (state == LifeState.Dead || d <= 0f) return state;
            if (state == LifeState.Knocked) { if (m_Grace <= 0f) { knockHp -= d; if (knockHp <= 0f) Die(); } return state; }
            hp -= d;
            if (hp > 0f) state = hp < injuredBelow ? LifeState.Injured : LifeState.Healthy;
            else if (canBeKnocked && d < max * 5f) { hp = 0f; knockCount++; knockHp = knockMax / knockCount; m_Grace = invulnerableAfterKnock; state = LifeState.Knocked; }
            else Die();
            return state;
        }
        public void Tick(float dt, bool beingRevived)
        {
            if (state != LifeState.Knocked) return;
            m_Grace -= dt; if (!beingRevived) { knockHp -= bleedPerSecond * dt; if (knockHp <= 0f) Die(); }
        }
        public bool Revive() { if (state != LifeState.Knocked) return false; hp = reviveHealth; knockHp = 0f; state = hp < injuredBelow ? LifeState.Injured : LifeState.Healthy; return true; }
        public void Heal(float a) { if (state == LifeState.Knocked || state == LifeState.Dead) return; hp = Math.Min(max, hp + a); state = hp < injuredBelow ? LifeState.Injured : LifeState.Healthy; }
        void Die() { hp = knockHp = 0f; state = LifeState.Dead; }
    }
}
