#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Telefonun jiroskopu (Input System). Girdi sistemi eksenleri ekran yönüne kendisi çevirir (InputSettings.compensateForScreenOrientation); kapalıysa ekran açısı motora verilir.
    /// Sensör yalnız ayar açıkken çalışır: pil harcamaz.
    /// </summary>
    public sealed class Jiroskop
    {
        public readonly JiroskopMotoru motor = new JiroskopMotoru(); bool _acik;
        /// <summary>Son 1,5 saniyede ölçüm geldi mi (Ayarlar'daki "Sensör çalışıyor").</summary>
        public bool Calisiyor => _son > 0f && Time.unscaledTime - _son < 1.5f; float _son; bool _iste;

        /// <summary>acik: ayar açık · etkin: şu an kamerayı çevirsin.</summary>
        public void Kare(bool acik, bool etkin, float dt, KontrolMantigi k)
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var g = UnityEngine.InputSystem.Gyroscope.current; if (g == null) return; var y = GravitySensor.current; var iv = Accelerometer.current;
            if (acik != _iste) { _iste = acik; Ac(g, acik); if (y != null) Ac(y, acik); else if (iv != null) Ac(iv, acik); }
            if (!acik) return; if (etkin && !_acik) motor.Sifirla(); _acik = etkin; Vector3 w = g.angularVelocity.ReadValue() * Mathf.Rad2Deg; if (w.sqrMagnitude > 0f) _son = Time.unscaledTime;
            bool gv = y != null || iv != null; Vector3 yc = y != null ? y.gravity.ReadValue() : iv != null ? iv.acceleration.ReadValue() : Vector3.zero; yc *= 9.81f;
            motor.Adim(w.x, w.y, w.z, gv, yc.x, yc.y, yc.z, InputSystem.settings.compensateForScreenOrientation ? 0 : EkranAcisi(), dt); if (etkin) k.Jiro(motor.yaw, motor.pitch, dt);
#endif
        }
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
        static void Ac(InputDevice d, bool a) { if (a) { InputSystem.EnableDevice(d); if (d is Sensor s) s.samplingFrequency = 120f; } else InputSystem.DisableDevice(d); }
#endif
        // W3C ekran açısı: 90 = telefonun üstü solda
        static int EkranAcisi() => Screen.orientation == ScreenOrientation.LandscapeLeft ? 90 : Screen.orientation == ScreenOrientation.LandscapeRight ? 270 : Screen.orientation == ScreenOrientation.PortraitUpsideDown ? 180 : 0;
    }
}
