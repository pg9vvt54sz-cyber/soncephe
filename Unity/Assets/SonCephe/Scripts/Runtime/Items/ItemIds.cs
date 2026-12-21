// AŞAMA 3 ORTAK SÖZLEŞME: eşya kimlikleri. Envanter, savaş, iyileştirme ve yağma bu kimlikleri kullanır.
namespace SonCephe.Items
{
    public static class ItemIds
    {
        // silahlar (WeaponModel.weaponId ile aynı)
        public const string AKM = "AKM", M416 = "M416", M16 = "M16", Bicak = "Bicak", ElBombasi = "ElBombasi";
        public const string SisBombasi = "SisBombasi";      // modeli yok: el bombası modeli gri renkle kullanılır

        // mermi
        public const string Mermi762 = "Mermi_762";      // AKM
        public const string Mermi556 = "Mermi_556";      // M416, M16

        // koruma (seviye 1-3)
        public const string Kask1 = "Kask_1", Kask2 = "Kask_2", Kask3 = "Kask_3";
        public const string Zirh1 = "Zirh_1", Zirh2 = "Zirh_2", Zirh3 = "Zirh_3";
        public const string Canta1 = "Canta_1", Canta2 = "Canta_2", Canta3 = "Canta_3";

        // iyileştirme
        public const string Bandaj = "Bandaj", IlkYardim = "IlkYardim", SaglikCantasi = "SaglikCantasi";

        public static string AmmoFor(string weaponId)
        {
            switch (weaponId)
            {
                case AKM: return Mermi762;
                case M416:
                case M16: return Mermi556;
                default: return null;
            }
        }
    }
}
