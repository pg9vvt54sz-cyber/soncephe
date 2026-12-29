using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Kodla kurulan sahnelerin kaydı. Prefab örneğinin bileşenine kodla yazılan değer (köpeğin sahibi, silahın kamera bağlantısı…)
    /// örnek değişikliği olarak işaretlenmezse kaydedilmez ve sahne yeniden açılınca prefabdaki boş değere döner.
    /// </summary>
    public static class SCSahneKayit
    {
        /// <summary>Örnek değişikliklerini işaretler ve sahneyi kaydeder; kaydedilemezse kurulumu durduran istisna atar.</summary>
        public static void Kaydet(Scene sahne, string yol = null)
        {
            foreach (var kok in sahne.GetRootGameObjects()) OrnekleriIsaretle(kok);
            if (yol != null) Directory.CreateDirectory(Path.GetDirectoryName(yol));
            if (!(yol == null ? EditorSceneManager.SaveScene(sahne) : EditorSceneManager.SaveScene(sahne, yol)))
                throw new InvalidOperationException("Sahne kaydedilemedi: " + (yol ?? sahne.path));
        }

        public static void OrnekleriIsaretle(GameObject kok)
        {
            foreach (var c in kok.GetComponentsInChildren<Component>(true))
                if (c != null && PrefabUtility.IsPartOfPrefabInstance(c)) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
        }
    }
}
