using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Aşama 4 (araçlar, uçaktan atlama, paraşüt) sistemlerini prefab, test sahnesi ve harita kurulumuna bağlar.
    /// Diğer kurucular yalnızca buradaki çağrıları kullanır; böylece Aşama 4 tek yerden açılıp kapatılabilir.
    /// </summary>
    public static class SCPhase4Integration
    {
        /// <summary>Test sahnesinde araçların dizildiği yer: statik proplardan (Araba, Helikopter, YıkıkBina) uzakta, zeminin güney kenarı.</summary>
        public static readonly Vector3 TestVehicleOrigin = new Vector3(-50f, 0f, -40f);

        /// <summary>Araç prefablarını kurar (Art/Models/Araclar modelleri + ZIP Araba/Helikopter).</summary>
        public static string BuildAssets()
        {
            var list = SCVehicleSetup.BuildVehiclePrefabs();
            var names = new List<string>();
            foreach (var go in list) if (go != null) names.Add(go.name);
            return "Araç prefabları: " + (names.Count > 0 ? string.Join(", ", names) : "yok");
        }

        /// <summary>Oyuncu prefabı: araç etkileşimi ve paraşüt bileşenleri.</summary>
        public static void InstallOnPlayer(GameObject player)
        {
            if (player == null) return;
            SCVehicleSetup.InstallOnPlayer(player);
            SCDropSetup.InstallOnPlayer(player);
        }

        /// <summary>Yapay zekâ/takım karakterleri: yalnızca paraşüt (uçaktan atlayabilmeleri için).</summary>
        public static void InstallOnCharacter(GameObject character)
        {
            if (character == null) return;
            SCDropSetup.InstallOnCharacter(character);
        }

        /// <summary>Test sahnesi: araç HUD'u, araçlar yan yana; atlama yöneticisi kapalı başlar (oyuncu yerde).</summary>
        public static void InstallInTestScene()
        {
            SCVehicleSetup.InstallInScene();
            SCVehicleSetup.PlaceVehiclesInTestScene(TestVehicleOrigin);
            SCDropSetup.InstallInScene(false);
        }

        /// <summary>Harita ana sahnesi: araç HUD'u ve maç başında nakliye uçağından atlama. Sahne kaydedildikten sonra çağrılır.</summary>
        public static void InstallInMapScene()
        {
            SCVehicleSetup.InstallInScene();
            SCDropSetup.InstallInScene(true);
            SCVehicleSetup.PlaceVehiclesInMap(); // sahneyi kendisi kaydeder
        }
    }
}
