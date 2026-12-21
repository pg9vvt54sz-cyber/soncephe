using SonCephe.Cameras;
using SonCephe.Healing;
using SonCephe.Match;
using SonCephe.Throwables;
using SonCephe.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SonCephe.EditorTools
{
    /// <summary>Aşama 3: bomba/iyileştirme/maç bileşenlerini oyuncuya ve sahneye kurar.</summary>
    public static class SCMatchSetup
    {
        /// <summary>Oyuncuya ThrowController, HealingUser ve MatchParticipant (yerel, takım 1) ekler. Var olanları korur.</summary>
        public static void InstallOnPlayer(GameObject player)
        {
            if (player == null) return;
            var tc = player.GetComponent<ThrowController>();
            if (tc == null) tc = Undo.AddComponent<ThrowController>(player);
            if (tc.rig == null) tc.rig = Object.FindFirstObjectByType<CameraRig>();
            if (player.GetComponent<HealingUser>() == null) Undo.AddComponent<HealingUser>(player);
            var mp = player.GetComponent<MatchParticipant>();
            if (mp == null) mp = Undo.AddComponent<MatchParticipant>(player);
            mp.isLocalPlayer = true;
            if (mp.team <= 0) mp.team = 1;
            if (string.IsNullOrEmpty(mp.displayName) || mp.displayName == "Oyuncu") mp.displayName = "Asker";
            EditorUtility.SetDirty(player);
        }

        /// <summary>Sahneye maç yönetimi, savaş arayüzü, ölüm ve maç sonu ekranlarını ve EventSystem'i kurar.</summary>
        public static void InstallInScene()
        {
            var mm = Object.FindFirstObjectByType<MatchManager>();
            if (mm == null)
            {
                var go = new GameObject("MacYonetimi");
                Undo.RegisterCreatedObjectUndo(go, "Maç yönetimi");
                mm = go.AddComponent<MatchManager>();
            }
            var spec = mm.GetComponent<SpectatorController>();
            if (spec == null) spec = mm.gameObject.AddComponent<SpectatorController>();
            if (spec.rig == null) spec.rig = Object.FindFirstObjectByType<CameraRig>();

            if (Object.FindFirstObjectByType<CombatHud>() == null)
            {
                var ui = new GameObject("SavasArayuzu");
                Undo.RegisterCreatedObjectUndo(ui, "Savaş arayüzü");
                ui.AddComponent<CombatHud>();
                var ds = ui.AddComponent<DeathScreen>();
                ds.spectator = spec;
                ui.AddComponent<MatchEndScreen>();
            }

            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                Undo.RegisterCreatedObjectUndo(es, "EventSystem");
                es.AddComponent<EventSystem>();
#if SC_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }

            var player = Object.FindFirstObjectByType<SonCephe.Player.PlayerController>();
            if (player != null) InstallOnPlayer(player.gameObject);
        }

        [MenuItem("Son Cephe/Savaş/Maç Sistemini Sahneye Kur")]
        static void Menu()
        {
            InstallInScene();
            Debug.Log("[Son Cephe] Maç sistemi kuruldu: MacYonetimi, SavasArayuzu, EventSystem.");
        }
    }
}
