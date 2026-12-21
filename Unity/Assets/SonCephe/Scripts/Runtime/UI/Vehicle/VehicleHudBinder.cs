using System;
using SonCephe.Vehicles;
using UnityEngine;

namespace SonCephe.UI
{
    /// <summary>
    /// Savaş HUD'unun etkileşim yazısına araç istemini ekler: önce yerdeki eşya ve kapı (Phase3HudBinder),
    /// yoksa araç ("BİN: Askerî Araç", "ARAÇTAN İN", "ARACI ÇEVİR", "Araç dolu"...). F tuşunun yaptığı işle aynı sıra.
    /// Start'ta zincirler (Phase3HudBinder Awake'te sağlayıcıyı kurar).
    /// </summary>
    public class VehicleHudBinder : MonoBehaviour
    {
        Func<string> m_Prev;
        Func<string> m_Mine;

        void Start()
        {
            m_Prev = CombatHud.PickupPromptProvider;
            m_Mine = () =>
            {
                // araçtayken eşya/kapı taraması kapalı: araç yazısı önce
                var it = VehicleInteractor.Local;
                if (it != null && it.Current != null) return VehicleInteractor.PromptText;
                string p = m_Prev != null ? m_Prev() : null;
                return !string.IsNullOrEmpty(p) ? p : VehicleInteractor.PromptText;
            };
            CombatHud.PickupPromptProvider = m_Mine;
        }

        void OnDestroy()
        {
            if (CombatHud.PickupPromptProvider == m_Mine) CombatHud.PickupPromptProvider = m_Prev;
        }
    }
}
