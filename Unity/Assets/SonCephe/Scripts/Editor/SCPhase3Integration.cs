using SonCephe.Items;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 3 sistemlerini (savaş, envanter/yağma, bomba/iyileştirme/maç) prefablara ve sahnelere bağlayan tek nokta.
    /// SCPrefabBuilder, SCSceneBuilder ve SCMapBuilder buradan çağırır.
    /// </summary>
    public static class SCPhase3Integration
    {
        const string DbPath = "Assets/SonCephe/Data/Esyalar/EsyaVeritabani.asset";

        public static string BuildItemAssets()
        {
            var db = SCItemBuilder.BuildItems();
            return "Eşya tanımları ve veritabanı: " + (db != null ? AssetDatabase.GetAssetPath(db) : "OLUŞTURULAMADI");
        }

        public static void InstallOnPlayer(GameObject player)
        {
            SCItemBuilder.InstallOnPlayer(player);
            SCMatchSetup.InstallOnPlayer(player);
        }

        /// <summary>Oyun sahnesine (test sahnesi, harita) savaş efektleri, yağma, envanter ekranı, maç yöneticisi ve HUD ekler.</summary>
        public static void InstallInScene()
        {
            SCCombatSetup.InstallEffectsInScene();
            var db = AssetDatabase.LoadAssetAtPath<ItemDatabase>(DbPath);
            if (db == null) db = SCItemBuilder.BuildItems();
            SCItemBuilder.InstallInScene(db);
            SCMatchSetup.InstallInScene();
            if (Object.FindFirstObjectByType<SonCephe.UI.Phase3HudBinder>() == null)
                new GameObject("HudBaglantisi").AddComponent<SonCephe.UI.Phase3HudBinder>();
        }

        /// <summary>Battle royale haritası: oyuncu boş çantayla başlar, eşyayı yağmadan toplar.</summary>
        public static void ConfigureForBattleRoyale(GameObject player)
        {
            var inv = player != null ? player.GetComponent<Inventory>() : null;
            if (inv == null) return;
            inv.startEmpty = true;
            if (PrefabUtility.IsPartOfPrefabInstance(inv)) PrefabUtility.RecordPrefabInstancePropertyModifications(inv);
            EditorUtility.SetDirty(inv);
        }
    }
}
