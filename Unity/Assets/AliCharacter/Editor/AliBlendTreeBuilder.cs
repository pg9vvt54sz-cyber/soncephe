using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    /// <summary>AliAnimTable'daki ağaçları kurar. Her yürüyüş klibi "yön × doğal hız" noktasında durur; oyun da aynı haritayı (GaitMap) kullanır.</summary>
    public static class AliBlendTreeBuilder
    {
        public static BlendTree Build(AliAnim a, AnimatorController owner, List<string> missing)
        {
            var t = new BlendTree { name = a + "_Tree", blendType = BlendTreeType.FreeformDirectional2D, blendParameter = "MoveX", blendParameterY = "MoveY", useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy }; AssetDatabase.AddObjectToAsset(t, owner); var kids = new List<ChildMotion>();
            foreach (var c in AliAnimTable.Trees[a]) { var clip = AliEd.Clip(c.Clip); if (clip == null) { missing.Add(c.Clip); continue; } float v = c.Natural ? Speed(c.Clip) : 1f; kids.Add(new ChildMotion { motion = clip, position = new Vector2(c.X, c.Y) * v, timeScale = c.Rate, directBlendParameter = "MoveX" }); }
            t.children = kids.ToArray(); return t;
        }
        public static BlendTree Lean(AnimatorController owner, List<string> missing) { var t = New("Lean_Tree", owner, BlendTreeType.Simple1D, "Lean", "Lean"); t.children = new[] { Kid(AliAnimTable.LeanClips[0], missing, new Vector2(0f, 0f), -1f), Kid(AliAnimTable.LeanClips[1], missing, Vector2.zero, 1f) }; return t; }
        public static BlendTree Aim(AnimatorController owner, List<string> missing) { var t = New("Aim_Tree", owner, BlendTreeType.FreeformCartesian2D, "AimYaw", "AimPitch"); t.children = new[] { Kid(AliAnimTable.AimClips[0], missing, new Vector2(0f, AliAnimTable.AimUpDeg)), Kid(AliAnimTable.AimClips[1], missing, new Vector2(0f, -AliAnimTable.AimDownDeg)), Kid(AliAnimTable.AimClips[2], missing, new Vector2(-AliAnimTable.AimSideDeg, 0f)), Kid(AliAnimTable.AimClips[3], missing, new Vector2(AliAnimTable.AimSideDeg, 0f)) }; return t; }
        static BlendTree New(string n, AnimatorController o, BlendTreeType k, string x, string y) { var t = new BlendTree { name = n, blendType = k, blendParameter = x, blendParameterY = y, useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy }; AssetDatabase.AddObjectToAsset(t, o); return t; }
        static ChildMotion Kid(string clip, List<string> missing, Vector2 p, float threshold = 0f) { var c = AliEd.Clip(clip); if (c == null) missing.Add(clip); return new ChildMotion { motion = c, position = p, threshold = threshold, timeScale = 1f, directBlendParameter = "Lean" }; }

        /// <summary>Klibin ayağın kaymadığı yer hızı; klipleri üreten araç ölçüp klipler.json'a yazar.</summary>
        public static float Speed(string clip) => AliEd.Info.TryGetValue(clip, out var i) && i.hiz > 0.01f ? i.hiz : 1f;
        static GaitRing Ring(string prefix) { var s = new float[8]; for (int i = 0; i < 8; i++) s[i] = Speed(prefix + "_" + GaitRing.Suffix[i]); return new GaitRing(s); }

        public static void FillTuning(List<string> log)
        {
            var t = AliEd.LoadOrCreate<AliTuning>(AliEd.Tuning); t.unarmed = new GaitMap { walk = Ring("Ali_Walk"), run = Ring("Ali_Run"), sprint = Speed("Ali_Sprint_F") }; t.rifle = new GaitMap { walk = Ring("Ali_Rifle_Walk"), run = Ring("Ali_Rifle_Run"), sprint = Speed("Ali_Rifle_Sprint_F") }; t.crouch = new GaitMap { walk = Ring("Ali_Crouch_Walk"), run = new GaitRing() };
            t.prone = new GaitMap { walk = Ring("Ali_Prone_Crawl"), run = new GaitRing(), sprint = Speed("Ali_Prone_Crawl_Fast"), sprintPlace = AliAnimTable.FastCrawlPlace }; float k = Speed("Ali_Knocked_Crawl_F"); t.knocked = new GaitMap { walk = new GaitRing(k, k, k, k, k, k, k, k), run = new GaitRing() }; EditorUtility.SetDirty(t); log.Add("Ayar varlığı: adım hızları kliplerden yazıldı (diğer ayarlarına dokunulmadı).");
        }
    }
}
