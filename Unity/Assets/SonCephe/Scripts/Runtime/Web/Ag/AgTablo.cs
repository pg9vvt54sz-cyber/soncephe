using System;
using System.Collections.Generic;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Ağdaki numara tabloları: sıra numarası sunucu/mac.js ANIM ve GUN ile aynıdır, DEĞİŞTİRİLMEZ (sona ekleme dışında).
    /// Tools/Derleme/mantik/AgTesti.cs sunucudaki listeyle karşılaştırır.
    /// </summary>
    public static class AgTablo
    {
        /// <summary>Hareket (klip) adları.</summary>
        public static readonly string[] Klip =
        {
            "Rifle_Hold", "Fire_Rifle", "Run_F", "Walk_F", "Rifle_Sprint", "Crouch_Idle", "Crouch_Walk_F", "Prone_Idle", "Prone_Crawl_F", "Reload_Rifle", "Freefall", "Parachute", "Jump_Air",
            "Death_Forward", "Knife_Attack", "Grenade_Throw", "Vehicle_Driver", "Idle", "Walk_B", "Walk_L", "Walk_R", "Sprint_F", "Crouch_Walk_B", "Crouch_Walk_L", "Crouch_Walk_R",
            "Climb_1m", "Roll", "Jump_Land", "Death_Back", "Hit_Knockback", "Heal_Use", "Revive_Kneel", "Pickup", "Downed_Crawl", "Hit_Chest", "Hit_Head", "Hit_Front", "Hit_Back",
            "Hit_Left", "Hit_Right", "Pistol_Hold", "Pistol_Fire", "Pistol_Reload", "Dive", "Takla", "Run_B", "Knife_Slash_L", "Knife_Stab", "Pencere_Gec", "Icecek", "El_Salla",
            "Asker_Selami", "Zafer", "Emote_Yes", "Emote_Dance", "Dans_Tavuk", "Dans_Salsa", "Perende", "Seat_Exit", "Swim_F", "Swim_Idle", "Loot_Open", "Firavun_Selami", "One_Atil",
            "Kenar_Cik", "Kask_Tak", "Kask_Cikar", "Silah_Incele", "Yarali_Yuru", "Merdiven_Tirman", "Mumya_Selami", "Dans_Kelebek",
        };

        /// <summary>Silah adları. KSR29, M60 ve VZ61 oyundan kalktı, yer tutar.</summary>
        public static readonly string[] Silah =
        {
            "M416", "AKM", "M1911", "M16", "KSR29", "R870", "M60", "VZ61", "AUG", "Groza", "AWM", "M249", "Uzi", "UMP", "Kar98", "M24", "Fuzeatar",
        };

        static readonly Dictionary<string, int> klipNo = Dizin(Klip), silahNo = Dizin(Silah);
        static Dictionary<string, int> Dizin(string[] l)
        {
            var d = new Dictionary<string, int>(l.Length, StringComparer.Ordinal);
            for (int i = 0; i < l.Length; i++) d[l[i]] = i;
            return d;
        }
        /// <summary>Bilinmeyen klip -1.</summary>
        public static int KlipNo(string ad) => ad != null && klipNo.TryGetValue(ad, out int i) ? i : -1;
        /// <summary>Bilinmeyen silah -1.</summary>
        public static int SilahNo(string ad) => ad != null && silahNo.TryGetValue(ad, out int i) ? i : -1;
        public static string KlipAdi(int i) => i >= 0 && i < Klip.Length ? Klip[i] : Klip[0];
        /// <summary>Numara tabloda yoksa null (eli boş).</summary>
        public static string SilahAdi(int i) => i >= 0 && i < Silah.Length ? Silah[i] : null;
    }
}
