using SonCephe.Combat;
using SonCephe.Items;
using SonCephe.Map;
using SonCephe.Player;
using UnityEngine;

namespace SonCephe.UI
{
    /// <summary>
    /// Savaş HUD'unu yerel oyuncunun silahına (şarjör/yedek mermi, silah adı) ve envanterine (kask/zırh seviye ve dayanıklılığı)
    /// bağlar; etkileşim yazısı için önce yerdeki eşya, sonra kapı.
    /// </summary>
    public class Phase3HudBinder : MonoBehaviour
    {
        WeaponController m_Weapon;
        Inventory m_Inv;
        bool m_Bound;

        void Awake()
        {
            CombatHud.PickupPromptProvider = () => ItemPickup.FocusText ?? DoorInteractor.FocusText;
        }

        float m_Retry;

        void Update()
        {
            if (m_Bound && m_Weapon != null) return;
            if ((m_Retry -= Time.unscaledDeltaTime) > 0f) return;   // oyuncu henüz yoksa sahneyi her karede tarama
            m_Retry = 0.25f;
            var hud = CombatHud.Instance;
            var pc = FindFirstObjectByType<PlayerController>();
            if (hud == null || pc == null) return;
            m_Weapon = pc.GetComponent<WeaponController>();
            m_Inv = pc.GetComponent<Inventory>();
            if (m_Weapon != null)
            {
                hud.magAmmo = () => m_Weapon != null && m_Weapon.CurrentStats != null ? m_Weapon.MagazineAmmo : -1;
                hud.reserveAmmo = () => m_Weapon != null && m_Weapon.CurrentStats != null ? m_Weapon.ReserveAmmo : -1;
                hud.weaponName = () => m_Weapon != null && m_Weapon.Current != null ? m_Weapon.Current.displayName : "";
            }
            if (m_Inv != null)
            {
                hud.helmetLevel = () => Level(m_Inv.Model.Helmet);
                hud.armorLevel = () => Level(m_Inv.Model.Armor);
                hud.helmetDurability = () => Durability(m_Inv.Model.Helmet);
                hud.armorDurability = () => Durability(m_Inv.Model.Armor);
            }
            m_Bound = true;
        }

        static int Level(ItemStack s) => s != null && s.def != null ? s.def.level : 0;

        /// <summary>0-1; takılı değilse -1 (HUD "yok" gösterir).</summary>
        static float Durability(ItemStack s)
        {
            if (s == null || s.def == null) return -1f;
            return s.def.durability > 0f ? Mathf.Clamp01(s.durability / s.def.durability) : 1f;
        }

        void OnDestroy()
        {
            CombatHud.PickupPromptProvider = null;
        }
    }
}
