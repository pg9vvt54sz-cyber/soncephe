using System;
using UnityEngine;

// AŞAMA 3 ORTAK SÖZLEŞMELER: Savaş, envanter, iyileştirme ve maç sistemleri bu türler üzerinden konuşur.
// Bu dosyayı değiştirirken diğer bütün sistemleri birlikte derleyin.
namespace SonCephe.Combat
{
    public enum DamageType { Bullet = 0, Melee = 1, Explosion = 2, Fall = 3, Vehicle = 4, Zone = 5, Fire = 6 }
    public enum HitZone { Body = 0, Head = 1, Arm = 2, Leg = 3 }

    public struct DamageInfo
    {
        public float amount;            // ham hasar (zırh/kask öncesi, bölge çarpanı öncesi)
        public DamageType type;
        public HitZone zone;
        public Vector3 point;
        public Vector3 direction;       // hasarın geliş yönü (kaynaktan kurbana)
        public GameObject instigator;   // ateş eden / bombayı atan (yoksa null)
        public string weaponId;         // "AKM", "ElBombasi", "Dusme" ...
    }

    /// <summary>Hasar alabilen her şey (oyuncu, bot, zombi, araç, kırılabilir nesne).</summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        /// <returns>Gerçekte düşen can.</returns>
        float ApplyDamage(in DamageInfo d);
    }

    /// <summary>Canı olan ve iyileşebilen karakter.</summary>
    public interface IHealable
    {
        float Health { get; }
        float MaxHealth { get; }
        /// <summary>Canı amount kadar artırır ama cap'i geçirmez (bandaj 75'e kadar, ilk yardım 75, sağlık çantası 100).</summary>
        void Heal(float amount, float cap);
    }

    /// <summary>Kask ve zırh: hasarı azaltır, dayanıklılığı düşürür. Envanter sistemi uygular.</summary>
    public interface IArmorProvider
    {
        /// <returns>Azaltılmış hasar.</returns>
        float Absorb(HitZone zone, DamageType type, float damage);
    }

    /// <summary>Mermi kaynağı (envanter). Silah şarjör değiştirirken buradan çeker.</summary>
    public interface IAmmoSource
    {
        int CountAmmo(string ammoId);
        int TakeAmmo(string ammoId, int want);
    }

    /// <summary>Genel eşya tüketimi (el bombası, sağlık eşyası).</summary>
    public interface IConsumableSource
    {
        int Count(string itemId);
        bool Consume(string itemId, int n = 1);
    }

    public static class CombatEvents
    {
        /// <summary>(kurban, bilgi, düşen can)</summary>
        public static event Action<GameObject, DamageInfo, float> Damaged;
        /// <summary>(kurban, öldüren hasar)</summary>
        public static event Action<GameObject, DamageInfo> Killed;

        public static void RaiseDamaged(GameObject victim, in DamageInfo d, float applied) => Damaged?.Invoke(victim, d, applied);
        public static void RaiseKilled(GameObject victim, in DamageInfo d) => Killed?.Invoke(victim, d);

        /// <summary>Bir nesnede (veya ebeveyninde) IDamageable arar.</summary>
        public static IDamageable FindDamageable(Component c)
        {
            if (c == null) return null;
            return c.GetComponentInParent<IDamageable>();
        }
    }
}
