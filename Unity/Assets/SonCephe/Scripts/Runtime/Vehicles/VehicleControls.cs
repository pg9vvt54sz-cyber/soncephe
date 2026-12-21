using SonCephe.Core;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SonCephe.Vehicles
{
    /// <summary>Sürücünün bu karedeki komutları (oyuncu, bot veya ağ bu yapıyı doldurur).</summary>
    public struct VehicleInput
    {
        /// <summary>Kara aracı: gaz (+) / fren-geri (-).</summary>
        public float throttle;
        /// <summary>Kara aracı: direksiyon (-1 sol, +1 sağ).</summary>
        public float steer;
        /// <summary>Hava aracı: burun aşağı (+) / yukarı (-).</summary>
        public float pitch;
        /// <summary>Hava aracı: sağa yatış (+).</summary>
        public float roll;
        /// <summary>Hava aracı: sağa dönüş (+).</summary>
        public float yaw;
        /// <summary>Helikopter: yüksel (+) / alçal (-). Uçak: gaz kolunu artır (+) / azalt (-).</summary>
        public float lift;
        /// <summary>El freni (uçakta tekerlek freni).</summary>
        public bool handbrake;
        /// <summary>Turbo (kara aracı).</summary>
        public bool boost;
    }

    /// <summary>
    /// Araç kontrolleri. Klavye: W/S gaz-fren, A/D direksiyon, Space el freni, Shift turbo.
    /// Helikopter: W/S ileri-geri eğim, A/D yana yatış, Q/E dönüş, Shift/Space yüksel, Ctrl/C alçal.
    /// Uçak: W/S burun aşağı-yukarı, A/D yatış, Q/E dönüş, Shift/Ctrl gaz kolu, Space tekerlek freni.
    /// Dokunmatik (Aşama 8): sanal joystick SCInput.Move'a, butonlar SCInput.PressVirtual ile aynı eylemlere yazar
    /// (Zıplama = el freni/yüksel, Depar = turbo/yüksel, Yürü = alçal, Sol/Sağ eğilme = dönüş).
    /// </summary>
    public static class VehicleControls
    {
        public static VehicleInput Read(VehicleKind kind)
        {
            var i = new VehicleInput();
            if (SCInput.BlockGameplay) return i;
            Vector2 mv = SCInput.Move;
            bool space = SCInput.Held(SCAction.Jump) || KeyHeld(0);
            bool down = SCInput.Held(SCAction.Walk) || SCInput.Held(SCAction.Crouch) || KeyHeld(1);
            bool shift = SCInput.Held(SCAction.Sprint);
            float yaw = (SCInput.Held(SCAction.LeanRight) ? 1f : 0f) - (SCInput.Held(SCAction.LeanLeft) ? 1f : 0f);
            switch (kind)
            {
                case VehicleKind.Helicopter:
                    i.pitch = mv.y; i.roll = mv.x; i.yaw = yaw;
                    i.lift = ((shift || space) ? 1f : 0f) - (down ? 1f : 0f);
                    break;
                case VehicleKind.Airplane:
                    i.pitch = mv.y; i.roll = mv.x; i.yaw = yaw;
                    i.lift = (shift ? 1f : 0f) - (down ? 1f : 0f);
                    i.handbrake = space;
                    break;
                default:
                    i.throttle = mv.y; i.steer = mv.x;
                    i.handbrake = space; i.boost = shift;
                    break;
            }
            return i;
        }

        /// <summary>SCInput'ta "basılı tutma" okunmayan tuşlar: 0 = Space, 1 = C.</summary>
        static bool KeyHeld(int k)
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null) return false;
            return k == 0 ? kb.spaceKey.isPressed : kb.cKey.isPressed;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(k == 0 ? KeyCode.Space : KeyCode.C);
#else
            return false;
#endif
        }
    }

    /// <summary>Unity 6 (linearVelocity) ile eski sürümler (velocity) arasında Rigidbody uyumu.</summary>
    public static class RbCompat
    {
        public static Vector3 Velocity(Rigidbody rb)
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }

        public static void SetVelocity(Rigidbody rb, Vector3 v)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = v;
#else
            rb.velocity = v;
#endif
        }

        public static void SetDamping(Rigidbody rb, float linear, float angular)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearDamping = linear;
            rb.angularDamping = angular;
#else
            rb.drag = linear;
            rb.angularDrag = angular;
#endif
        }
    }
}
