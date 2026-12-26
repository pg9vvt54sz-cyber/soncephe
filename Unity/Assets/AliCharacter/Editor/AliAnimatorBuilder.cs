using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    /// <summary>
    /// Ali.controller: 5 katman. Durum adları AliAnim/AliUpper ile aynıdır; geçişleri AliAnimatorDriver sabit süreyle yapar (Has Exit Time yoktur).
    /// Yeniden çalıştırınca aynı dosyanın içi yenilenir, bağlantılar kopmaz.
    /// </summary>
    public static class AliAnimatorBuilder
    {
        public static List<string> Missing { get; private set; } = new List<string>();

        public static AnimatorController Run(List<string> log)
        {
            Missing = new List<string>(); AliEd.Folder(AliEd.Controller); var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(AliEd.Controller);
            if (c == null) c = AnimatorController.CreateAnimatorControllerAtPath(AliEd.Controller);
            c.layers = new AnimatorControllerLayer[0]; c.parameters = new AnimatorControllerParameter[0]; foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AliEd.Controller)) if (o != null && o != c) UnityEngine.Object.DestroyImmediate(o, true);
            foreach (string p in AliHash.Floats) c.AddParameter(new AnimatorControllerParameter { name = p, type = AnimatorControllerParameterType.Float, defaultFloat = p == "StrideRate" || p == "OnceSpeed" || p == "UpperSpeed" ? 1f : 0f }); foreach (string p in AliHash.Ints) c.AddParameter(p, AnimatorControllerParameterType.Int); foreach (string p in AliHash.Bools) c.AddParameter(p, AnimatorControllerParameterType.Bool);

            var upper = AssetDatabase.LoadAssetAtPath<AvatarMask>(AliEd.MaskUpper); var noLegs = AssetDatabase.LoadAssetAtPath<AvatarMask>(AliEd.MaskNoLegs);
            var b = Layer(c, "Base Layer", null, false, 1f, true); int n = 0; foreach (AliAnim a in Enum.GetValues(typeof(AliAnim)))
            {
                if (a == AliAnim.None) continue; var info = AliAnimTable.Full[a]; Motion m = AliAnimTable.Trees.ContainsKey(a) ? AliBlendTreeBuilder.Build(a, c, Missing) : Get(info.Clip); var s = State(b, a.ToString(), m, n++, info.Loop ? "StrideRate" : "OnceSpeed"); if (a == AliAnim.Loco_Unarmed) b.defaultState = s;
            }
            var u = Layer(c, "Upper Body", upper, false, 0f); n = 0; u.defaultState = State(u, AliUpper.None.ToString(), null, n++, null); foreach (AliUpper a in Enum.GetValues(typeof(AliUpper))) if (a != AliUpper.None) State(u, a.ToString(), Get(AliAnimTable.Upper[a].Clip), n++, "UpperSpeed");
            var r = Layer(c, "Recoil and Hit (Additive)", noLegs, true, 1f); n = 0; r.defaultState = State(r, "Rest", null, n++, null); foreach (string k in AliAnimTable.RecoilClips) State(r, k, Get(k), n++, null);
            var l = Layer(c, "Lean (Additive)", noLegs, true, 0f); l.defaultState = State(l, "Lean", AliBlendTreeBuilder.Lean(c, Missing), 0, null); var aim = Layer(c, "Aim Offset (Additive)", noLegs, true, 0f); aim.defaultState = State(aim, "Aim", AliBlendTreeBuilder.Aim(c, Missing), 0, null);
            Missing = Missing.Distinct().ToList(); EditorUtility.SetDirty(c); AssetDatabase.SaveAssets(); AssetDatabase.ImportAsset(AliEd.Controller); log.Add($"Animator: {c.layers.Length} katman, {c.layers.Sum(x => x.stateMachine.states.Length)} durum, {c.parameters.Length} parametre, eksik klip {Missing.Count}" + (Missing.Count > 0 ? ": " + string.Join(", ", Missing) : ".")); return c;
        }
        static AnimationClip Get(string clip) { var k = AliEd.Clip(clip); if (k == null) Missing.Add(clip); return k; }

        static AnimatorStateMachine Layer(AnimatorController c, string name, AvatarMask mask, bool additive, float weight, bool ik = false)
        {
            var sm = new AnimatorStateMachine { name = name, hideFlags = HideFlags.HideInHierarchy, entryPosition = new Vector3(0f, -120f), anyStatePosition = new Vector3(0f, -60f), exitPosition = new Vector3(0f, -180f) }; AssetDatabase.AddObjectToAsset(sm, c); var l = new AnimatorControllerLayer { name = name, avatarMask = mask, blendingMode = additive ? AnimatorLayerBlendingMode.Additive : AnimatorLayerBlendingMode.Override, defaultWeight = weight, iKPass = ik, stateMachine = sm }; c.AddLayer(l); return sm;
        }
        static AnimatorState State(AnimatorStateMachine sm, string name, Motion m, int i, string speed) { var s = sm.AddState(name, new Vector3(260f + i % 5 * 240f, i / 5 * 60f)); s.motion = m; s.writeDefaultValues = true; if (speed != null) { s.speedParameterActive = true; s.speedParameter = speed; } return s; }
    }
}
