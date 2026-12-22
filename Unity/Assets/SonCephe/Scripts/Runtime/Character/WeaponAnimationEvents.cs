using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>
    /// Animation Event alıcısı (Animator ile aynı GameObject'te). Klipler içindeki olaylar el IK ağırlıklarını ve
    /// şarjörün takılıp çıkmasını kliple aynı karede tetikler. Olaylar SCGripBuilder tarafından kliplere yazılır.
    /// Bir "tut" olayı kaçsa bile WeaponHolder özel animasyon bitince ağırlıkları kendiliğinden geri getirir.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class WeaponAnimationEvents : MonoBehaviour
    {
        public const string LeftOff = "SC_SolElBirak", LeftOn = "SC_SolElTut", RightOff = "SC_SagElBirak", RightOn = "SC_SagElTut";
        public const string HandsOff = "SC_EllerBirak", HandsOn = "SC_EllerTut", MagOut = "SC_SarjorCikar", MagIn = "SC_SarjorTak";

        WeaponHolder m_Weapons;
        /// <summary>Son alınan olayın adı (test ve hata ayıklama).</summary>
        public string LastEvent { get; private set; }

        void Awake() => m_Weapons = GetComponentInParent<WeaponHolder>();

        void Set(string name, bool right, bool left, float w)
        {
            LastEvent = name;
            if (m_Weapons == null) return;
            if (right) m_Weapons.SetEventHandIK(true, w);
            if (left) m_Weapons.SetEventHandIK(false, w);
        }

        public void SC_SolElBirak() => Set(LeftOff, false, true, 0f);
        public void SC_SolElTut() => Set(LeftOn, false, true, 1f);
        public void SC_SagElBirak() => Set(RightOff, true, false, 0f);
        public void SC_SagElTut() => Set(RightOn, true, false, 1f);
        public void SC_EllerBirak() => Set(HandsOff, true, true, 0f);
        public void SC_EllerTut() => Set(HandsOn, true, true, 1f);
        public void SC_SarjorCikar() { LastEvent = MagOut; if (m_Weapons != null) m_Weapons.OnMagazineEvent(true); }
        public void SC_SarjorTak() { LastEvent = MagIn; if (m_Weapons != null) m_Weapons.OnMagazineEvent(false); }
    }
}
