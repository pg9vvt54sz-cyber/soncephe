using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    /// <summary>Kurulum araçlarının ortak yolları ve küçük yardımcıları.</summary>
    public static class AliEd
    {
        public const string Root = "Assets/AliCharacter", Model = Root + "/Models/Ali.fbx", Lod = Root + "/Models/Ali_LOD.fbx", Manifest = Root + "/Animations/klipler.json", Controller = Root + "/Animator/Ali.controller", MaskUpper = Root + "/AvatarMasks/Ali_UpperBody.mask", MaskNoLegs = Root + "/AvatarMasks/Ali_NoLegs.mask",
            Tuning = Root + "/ScriptableObjects/AliTuning.asset", WeaponDefs = Root + "/ScriptableObjects/Weapons", WeaponPrefabs = Root + "/Weapons", Prefabs = Root + "/Prefabs", AliPrefab = Prefabs + "/Ali.prefab", CameraPrefab = Prefabs + "/AliCamera.prefab", HudPrefab = Root + "/UI/AliHUD.prefab", AudioFolder = Root + "/Audio", AudioBank = Root + "/ScriptableObjects/AliAudioBank.asset", Icons = Root + "/UI/Icons", Materials = Root + "/Materials", Scene = Root + "/Scenes/AliTest.unity";

        [Serializable] public class ClipInfo { public string ad, kategori, dosya, kaynak; public bool dongu; public float sure, hiz; }
        [Serializable] class ManifestFile { public ClipInfo[] klipler; }
        static Dictionary<string, ClipInfo> s_Info; static Dictionary<string, AnimationClip> s_Clips;

        public static Dictionary<string, ClipInfo> Info
        {
            get { if (s_Info != null) return s_Info; s_Info = new Dictionary<string, ClipInfo>(); if (!File.Exists(Manifest)) return s_Info; foreach (var c in JsonUtility.FromJson<ManifestFile>(File.ReadAllText(Manifest)).klipler) s_Info[c.ad] = c; return s_Info; }
        }
        public static void Forget() { s_Info = null; s_Clips = null; }
        public static Dictionary<string, AnimationClip> Clips
        {
            get
            {
                if (s_Clips != null) return s_Clips; s_Clips = new Dictionary<string, AnimationClip>(); var files = new HashSet<string>(); foreach (var i in Info.Values) files.Add(Root + "/" + i.dosya);
                foreach (string f in files) foreach (var o in AssetDatabase.LoadAllAssetsAtPath(f)) if (o is AnimationClip c && !c.name.StartsWith("__preview__")) s_Clips[c.name] = c; return s_Clips;
            }
        }
        public static AnimationClip Clip(string name) => Clips.TryGetValue(name, out var c) ? c : null;

        public static void Folder(string assetPath) { string d = Path.HasExtension(assetPath) ? Path.GetDirectoryName(assetPath) : assetPath; if (!Directory.Exists(d)) { Directory.CreateDirectory(d); AssetDatabase.Refresh(); } }
        public static T LoadOrCreate<T>(string path) where T : ScriptableObject { var a = AssetDatabase.LoadAssetAtPath<T>(path); if (a != null) return a; Folder(path); a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, path); return a; }

        /// <summary>URP malzemesi; varsa güncellenir, GUID değişmez.</summary>
        public static Material Mat(string name, Color c, float metallic = 0f, float smooth = 0.25f, bool clear = false, bool unlit = false, bool twoSided = false)
        {
            string path = Materials + "/M_" + name + ".mat"; var sh = Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"); if (sh == null) { Debug.LogError("[Ali] URP gölgelendiricisi yok; URP kurulumu tamamlanmamış."); return null; }
            var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) { Folder(path); m = new Material(sh); AssetDatabase.CreateAsset(m, path); } else m.shader = sh; m.SetColor("_BaseColor", c); m.SetFloat("_Metallic", metallic); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Cull", twoSided ? 0f : 2f); m.doubleSidedGI = twoSided; m.enableInstancing = true;
            if (clear) { m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetFloat("_SrcBlendAlpha", 1f); m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent; }
            EditorUtility.SetDirty(m); return m;
        }
        public static GameObject Save(GameObject g, string path) { Folder(path); var p = PrefabUtility.SaveAsPrefabAsset(g, path, out bool ok); UnityEngine.Object.DestroyImmediate(g); if (!ok) Debug.LogError("[Ali] Prefab kaydedilemedi: " + path); return p; }
        public static Transform Find(Transform t, string name) { if (t.name == name) return t; for (int i = 0; i < t.childCount; i++) { var r = Find(t.GetChild(i), name); if (r != null) return r; } return null; }
        public static Transform Child(Transform parent, string name, Vector3 p = default, Quaternion? q = null) { var g = new GameObject(name).transform; g.SetParent(parent, false); g.localPosition = p; g.localRotation = q ?? Quaternion.identity; return g; }
        public static GameObject Prim(PrimitiveType t, Transform parent, string name, Vector3 p, Vector3 s, Material m, bool collider = true, Quaternion? q = null) { var g = GameObject.CreatePrimitive(t); g.name = name; g.transform.SetParent(parent, false); g.transform.localPosition = p; g.transform.localScale = s; g.transform.localRotation = q ?? Quaternion.identity; if (m != null) g.GetComponent<Renderer>().sharedMaterial = m; if (!collider) UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>()); return g; }
        public static string Models(string f) => Root + "/Models/" + f;
        public static Vector3 Inverse(Vector3 s) => new Vector3(1f / Mathf.Max(1e-5f, s.x), 1f / Mathf.Max(1e-5f, s.y), 1f / Mathf.Max(1e-5f, s.z));
    }
}
