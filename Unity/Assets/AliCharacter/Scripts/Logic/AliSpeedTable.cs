using System;

namespace AliCharacter
{
    /// <summary>Bütün hızlar (m/sn). AliTuning varlığında Inspector'dan değişir.</summary>
    [Serializable]
    public sealed class AliSpeedTable
    {
        public float sprintUnarmed = 6.3f, sprintArmed = 5.7f, run = 4.2f, walk = 1.8f, back = 2.8f, backWalk = 1.4f;
        public float crouch = 1.8f, crouchSprint = 2.4f, crawl = 0.7f, crawlFast = 1.2f, crawlBack = 0.55f, knocked = 0.8f, wounded = 0.85f, aimFactor = 0.72f;
        public float swim = 1.7f, swimFast = 2.6f, swimBack = 1.1f, dive = 1.8f, diveVertical = 1.5f;

        /// <summary>
        /// Yöne göre hedef hız. Yön birim uzunlukta olduğundan çapraz gidiş düz gidişten hızlı olamaz.
        /// Çömelme ve yatmada depar tuşu yalnız o duruşun hızını artırır; duruşu değiştirmez.
        /// </summary>
        public float Ground(Stance stance, Gait gait, bool armed, bool aiming, LifeState life, float dirX, float dirY)
        {
            if (gait == Gait.Idle || life == LifeState.Dead) return 0f;
            float len = (float)Math.Sqrt(dirX * dirX + dirY * dirY);
            if (len < 1e-4f) return 0f;
            float y = dirY / len;
            if (life == LifeState.Knocked) return knocked * (y < -0.3f ? 0.8f : 1f);
            float fwd, side, bk;
            switch (stance)
            {
                case Stance.Prone:
                    fwd = gait == Gait.Sprint ? crawlFast : gait == Gait.Walk ? crawl * 0.7f : crawl; side = Math.Min(fwd, crawl); bk = Math.Min(crawlBack, fwd); break;
                case Stance.Crouch:
                    fwd = gait == Gait.Sprint ? crouchSprint : gait == Gait.Walk ? crouch * 0.6f : crouch; side = Math.Min(fwd, crouch); bk = Math.Min(fwd, crouch * 0.85f); break;
                default:
                    fwd = gait == Gait.Sprint ? (armed ? sprintArmed : sprintUnarmed) : gait == Gait.Walk ? walk : run;
                    side = gait == Gait.Walk ? walk : run; bk = gait == Gait.Walk ? backWalk : back; break;
            }
            float s = y >= 0f ? side + (fwd - side) * y * y : side + (bk - side) * y * y;
            if (aiming && stance == Stance.Stand) s *= aimFactor;
            if (life == LifeState.Injured) s *= wounded;
            return s;
        }

        public float Water(bool diving, bool fast, float dirY) => diving ? dive * (fast ? 1.25f : 1f) : dirY < -0.3f ? swimBack : fast ? swimFast : swim;
    }

    /// <summary>Sekiz yönde ayağın kaymadığı doğal hızlar: F, FR, R, BR, B, BL, L, FL (saat yönü, 45°).</summary>
    [Serializable]
    public sealed class GaitRing
    {
        public float[] speed = new float[8];
        public static readonly string[] Suffix = { "F", "FR", "R", "BR", "B", "BL", "L", "FL" };

        public GaitRing() { }
        public GaitRing(params float[] s) { speed = s; }

        public static void Direction(int i, out float x, out float y) { double a = i * Math.PI / 4.0; x = (float)Math.Sin(a); y = (float)Math.Cos(a); }

        public float At(float x, float y)
        {
            double a = Math.Atan2(x, y) / (Math.PI / 4.0); if (a < 0) a += 8.0;
            int i = (int)Math.Floor(a) % 8; float f = (float)(a - Math.Floor(a));
            return speed[i] * (1f - f) + speed[(i + 1) % 8] * f;
        }
    }

    /// <summary>
    /// Adım eşleme: Blend Tree'de her klip kendi doğal hızının yerinde durur (yön × m/sn). Gerçek hıza en yakın nokta seçilir,
    /// kalan fark oynatma hızıyla kapatılır; böylece adım boyu hızla uyumlu kalır ve ayak kaymaz.
    /// </summary>
    [Serializable]
    public sealed class GaitMap
    {
        public GaitRing walk = new GaitRing(1, 1, 1, 1, 1, 1, 1, 1);
        public GaitRing run;             // boşsa tek halka
        public float sprint;             // 0 ise yok
        /// <summary>Hızlı sürünme gibi, doğal hızı halkayla çakışan ileri klibin ağaçtaki yeri (0: doğal hızında).</summary>
        public float sprintPlace;
        public float maxRate = 2.8f;

        public bool HasRun => run != null && run.speed != null && run.speed.Length == 8 && run.speed[0] > 0f;
        public float SprintY => sprintPlace > 0f ? sprintPlace : sprint;

        public void Sample(float speed, float dirX, float dirY, bool sprinting, out float px, out float py, out float rate)
        {
            float len = (float)Math.Sqrt(dirX * dirX + dirY * dirY);
            if (speed < 0.1f || len < 1e-4f) { px = py = 0f; rate = 1f; return; }
            float x = dirX / len, y = dirY / len, lo = walk.At(x, y), hi = HasRun ? run.At(x, y) : lo;
            if (sprinting && sprint > 0f && y > 0.7f)
            {
                float k = (y - 0.7f) / 0.3f; k = k * k * (3f - 2f * k);
                float natural = hi + (sprint - hi) * k, place = hi + (SprintY - hi) * k;
                px = x * place; py = y * place; rate = Clamp(speed / natural); return;
            }
            float r = Math.Max(lo, Math.Min(hi, speed));
            px = x * r; py = y * r; rate = Clamp(speed / r);
        }

        float Clamp(float r) => Math.Max(0.55f, Math.Min(maxRate, r));
    }
}
