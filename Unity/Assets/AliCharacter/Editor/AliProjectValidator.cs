using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Rendering;

namespace AliCharacter.EditorTools
{
    /// <summary>Kurulumun gerçekten tamam olup olmadığını denetler. Sorun varsa batch modda hata koduyla çıkılır.</summary>
    public static class AliProjectValidator
    {
        public static List<string> Check()
        {
            var e = new List<string>(); void Need(bool ok, string msg) { if (!ok) e.Add(msg); } Need(GraphicsSettings.defaultRenderPipeline != null, "URP etkin değil"); foreach (string l in AliLayers.Needed) Need(LayerMask.NameToLayer(l) >= 0, "Katman yok: " + l);
            foreach (string n in AliAnimTable.AllClips().Distinct()) { var c = AliEd.Clip(n); if (c == null) { e.Add("Klip yok: " + n); continue; } Need(c.isHumanMotion, "Humanoid değil: " + n); Need(!c.empty && c.length > 0.02f, "Boş klip: " + n); if (AliEd.Info.TryGetValue(n, out var i)) { Need(c.isLooping == i.dongu, "Döngü ayarı yanlış: " + n); Need(Mathf.Abs(c.length - i.sure) < 0.09f, $"Süre farklı: {n} ({c.length:0.00} / {i.sure:0.00})"); } }
            var ctl = AssetDatabase.LoadAssetAtPath<AnimatorController>(AliEd.Controller); Need(ctl != null && ctl.layers.Length == 5, "Animator eksik"); if (ctl != null) foreach (var l in ctl.layers) foreach (var s in l.stateMachine.states) { Need(s.state.motion != null || s.state.name == "None" || s.state.name == "Rest", $"Boş durum: {l.name}/{s.state.name}"); foreach (var t in s.state.transitions) Need(!t.hasExitTime, "Exit Time: " + s.state.name); }
            var ali = AssetDatabase.LoadAssetAtPath<GameObject>(AliEd.AliPrefab); Need(ali != null, "Ali prefabı yok"); if (ali != null)
            {
                foreach (var t in ali.GetComponentsInChildren<Transform>(true)) Need(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) == 0, "Eksik betik: " + t.name); var c = ali.GetComponent<AliCharacterController>(); Need(c != null && c.tuning != null && c.animator != null && c.animator.avatar != null && c.animator.avatar.isValid && c.animator.avatar.isHuman, "Ali: ayar/animator/avatar bağlı değil"); var r = ali.GetComponentInChildren<AliRigController>(); Need(r != null && r.leftArm != null && r.rightArm != null && r.headAim != null && r.socket != null, "Ali: rig bağlı değil"); if (r != null) { Need(r.leftArm != null && r.leftArm.data.target == r.leftGrip, "Sol el hedefi silaha bağlı değil"); Need(r.fingersRight.All(x => x != null) && r.fingersLeft.All(x => x != null), "Parmak kemiği eksik"); } Need(ali.GetComponentInChildren<RigBuilder>() != null, "RigBuilder yok"); Need(ali.GetComponentInChildren<AliFootIK>() != null, "Ayak IK yok");
                var smr = ali.GetComponentsInChildren<SkinnedMeshRenderer>(true); Need(smr.Length > 0 && smr.All(x => x.sharedMesh != null && x.sharedMaterial != null), "Ali ağı/malzemesi eksik"); float h = smr.Length > 0 ? smr.Max(x => x.bounds.max.y) - smr.Min(x => x.bounds.min.y) : 0f; Need(h > 1.4f && h < 2.6f, $"Ali boyu beklenmedik: {h:0.00} m");
                Transform m = c != null ? c.model : ali.transform; var foot = AliEd.Find(m, "Left_Foot"); var toe = AliEd.Find(m, "Left_Toes"); if (foot != null && toe != null) { Need(Vector3.Dot(toe.position - foot.position, m.forward) > 0.02f, "Ali ileri (+Z) bakmıyor"); Need(Vector3.Dot(foot.position - m.position, m.right) < 0f, "Ali'nin sol ayağı solda değil (ayna)"); }
            }
            foreach (string n in AliWeaponBuilder.All) { var d = AliWeaponBuilder.Def(n); Need(d != null && d.prefab != null && d.right.valid, "Silah eksik: " + n); if (d != null && d.weaponClass >= WeaponClass.Pistol && d.weaponClass <= WeaponClass.LMG) Need(d.left.valid && d.left.fingers.Length == 15, "Sol el tutuşu eksik: " + n); }
            var bank = AssetDatabase.LoadAssetAtPath<AliAudioBank>(AliEd.AudioBank); Need(bank != null && bank.entries.Length == (int)AliSound.Count, "Ses bankası yok"); if (bank != null) for (int i = 1; i < bank.entries.Length; i++) Need(bank.entries[i].clips.Length > 0 && bank.entries[i].clips.All(x => x != null), "Ses eksik: " + (AliSound)i); if (ali != null) Need(ali.GetComponent<AliAudio>() != null && ali.GetComponent<AliAudio>().bank != null && ali.GetComponent<AliLadderClimb>() != null, "Ali: ses ya da merdiven bağlı değil");
            Need(File.Exists(AliEd.HudPrefab), "Arayüz prefabı yok"); Need(File.Exists(AliEd.Scene), "Test sahnesi yok"); return e;
        }

        [MenuItem("Tools/Ali Character/Validate", priority = 50)]
        public static void Menu() { AliEd.Forget(); var e = Check(); string t = e.Count == 0 ? "Bütün denetimler geçti." : e.Count + " sorun:\n" + string.Join("\n", e); if (e.Count == 0) Debug.Log("[Ali] " + t); else Debug.LogError("[Ali] " + t); if (!Application.isBatchMode) EditorUtility.DisplayDialog("Ali Character", t.Length > 1500 ? t.Substring(0, 1500) + "…" : t, "Tamam"); }
    }
}
