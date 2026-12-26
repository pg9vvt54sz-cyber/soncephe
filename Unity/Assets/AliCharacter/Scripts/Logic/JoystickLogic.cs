using System;

namespace AliCharacter
{
    public enum JoystickKind { Floating, Fixed, Dynamic }

    /// <summary>
    /// 360° joystick matematiği (piksel cinsinden, çözünürlükten bağımsız). Tek parmağa kilitlidir: başka parmaklar onu etkileyemez.
    /// Hafif itme yürüme, dolu itme koşu; yukarıdaki çentiğe kadar çekince depar. Çentikte bırakılırsa otomatik koşu kilitlenir, yarım çekişte kilitlenmez.
    /// </summary>
    public sealed class JoystickLogic
    {
        public const int NoFinger = int.MinValue;

        public JoystickKind Kind = JoystickKind.Floating;
        public float Radius = 110f;
        public float DeadZone = 0.08f;
        public float Sensitivity = 1f;
        /// <summary>Bu itme oranının altı yürüme.</summary>
        public float WalkEdge = 0.55f;
        /// <summary>Depar çentiğinin merkezden uzaklığı (yarıçap katı).</summary>
        public float SprintNotch = 1.45f;
        /// <summary>Depar için yukarıdan izin verilen sapma (derece).</summary>
        public float SprintCone = 32f;

        public int Finger { get; private set; } = NoFinger;
        public bool Held => Finger != NoFinger;
        public bool AutoRun { get; private set; }
        public bool InSprintZone { get; private set; }
        /// <summary>Çentiğe yaklaşma 0..1 (arayüz oku için).</summary>
        public float SprintProgress { get; private set; }
        public float BaseX { get; private set; }
        public float BaseY { get; private set; }
        /// <summary>Topuzun merkeze göre yeri (piksel).</summary>
        public float KnobX { get; private set; }
        public float KnobY { get; private set; }

        float m_X, m_Y, m_Mag;
        /// <summary>Birim yön.</summary>
        public float X => Held ? m_X : 0f;
        public float Y => Held ? m_Y : AutoRun ? 1f : 0f;
        /// <summary>Ölü bölge çıkarılmış itme 0..1. Çaprazda 1'i geçmez.</summary>
        public float Magnitude => Held ? m_Mag : AutoRun ? 1f : 0f;
        public Gait Gait => !Held ? (AutoRun ? Gait.Sprint : Gait.Idle) : m_Mag <= 0f ? Gait.Idle : InSprintZone ? Gait.Sprint : m_Mag < WalkEdge ? Gait.Walk : Gait.Run;

        public bool Down(int finger, float x, float y, float homeX, float homeY)
        {
            if (Held || finger == NoFinger) return false;
            Finger = finger;
            bool home = Kind == JoystickKind.Fixed;
            BaseX = home ? homeX : x; BaseY = home ? homeY : y;
            Clear();
            Drag(finger, x, y);
            return true;
        }

        public bool Drag(int finger, float x, float y)
        {
            if (finger != Finger || !Held) return false;
            float r = Math.Max(1f, Radius), dx = x - BaseX, dy = y - BaseY, len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (Kind == JoystickKind.Dynamic && len > r * SprintNotch * 1.12f)
            {
                float k = (len - r * SprintNotch * 1.12f) / len;      // taban parmağı izler; çentik mesafesi korunur
                BaseX += dx * k; BaseY += dy * k; dx -= dx * k; dy -= dy * k; len = (float)Math.Sqrt(dx * dx + dy * dy);
            }
            float push = Math.Min(1f, len / r * Sensitivity), dead = Math.Min(0.9f, Math.Max(0f, DeadZone));
            if (push <= dead || len < 1e-4f) { Clear(); return true; }
            m_X = dx / len; m_Y = dy / len; m_Mag = Math.Min(1f, (push - dead) / (1f - dead));
            bool cone = dy > 0f && Math.Atan2(Math.Abs(dx), dy) * 180.0 / Math.PI <= SprintCone;
            InSprintZone = cone && len >= r * SprintNotch * 0.97f;
            SprintProgress = cone ? Math.Min(1f, Math.Max(0f, (len / r - 1f) / Math.Max(0.05f, SprintNotch - 1f))) : 0f;
            float show = Math.Min(len, r * (cone ? SprintNotch : 1f));
            KnobX = m_X * show; KnobY = m_Y * show;
            AutoRun = false;                                           // çubuk yeniden kullanılınca (aşağı çekmek dahil) kilit açılır
            return true;
        }

        public bool Up(int finger)
        {
            if (finger != Finger || !Held) return false;
            bool latch = InSprintZone;
            Finger = NoFinger; Clear();
            if (latch) AutoRun = true;
            return true;
        }

        public void SetAutoRun(bool on) => AutoRun = on;

        /// <summary>Odak kaybı, telefon araması, uygulama değişimi: takılı tuş kalmaz.</summary>
        public void Cancel() { Finger = NoFinger; AutoRun = false; Clear(); }

        void Clear() { m_X = m_Y = m_Mag = KnobX = KnobY = SprintProgress = 0f; InSprintZone = false; }
    }
}
