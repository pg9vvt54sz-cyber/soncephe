using System.Collections.Generic;
using System.IO;
using SonCephe.EditorTools;
using UnityEditor;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    /// <summary>
    /// Ali'nin modeli ve klipleri için içe aktarma ayarı: Humanoid, doğru döngü, kök hareketi kapalı (hareketi kod yapar), toplamalı kliplerde ilk kare başvuru.
    /// Ayar yalnız ilk seferde yazılır; Inspector'daki değişiklikler korunur (Setup All yeniden yazar).
    /// </summary>
    public class AliAnimationImporter : AssetPostprocessor
    {
        const string Marker = "ali-import-v1", AvatarMarker = "ali-avatar-v1"; const float Scale = 1.8387f;
        bool Ours => assetPath.StartsWith(AliEd.Root + "/") && assetPath.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase);
        bool IsModel => assetPath == AliEd.Model || IsLod; bool IsLod => assetPath == AliEd.Lod;

        void OnPreprocessModel()
        {
            if (!Ours) return; var mi = (ModelImporter)assetImporter; if (mi.userData != null && mi.userData.Contains(Marker)) return; mi.useFileScale = true; mi.globalScale = Scale; mi.bakeAxisConversion = true; mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importBlendShapes = mi.importCameras = mi.importLights = mi.importVisibility = false; mi.isReadable = false;
            mi.importNormals = ModelImporterNormals.Import; mi.importTangents = ModelImporterTangents.CalculateMikk; mi.meshCompression = ModelImporterMeshCompression.Off; mi.addCollider = false; mi.animationType = IsLod ? ModelImporterAnimationType.Generic : ModelImporterAnimationType.Human; mi.avatarSetup = IsLod ? ModelImporterAvatarSetup.NoAvatar : ModelImporterAvatarSetup.CreateFromThisModel; mi.optimizeGameObjects = false; mi.importAnimation = !IsModel; mi.animationCompression = ModelImporterAnimationCompression.Optimal; mi.resampleCurves = true; mi.userData = Marker;
        }

        void OnPreprocessAnimation()
        {
            if (!Ours || IsModel) return; var mi = (ModelImporter)assetImporter; if (mi.clipAnimations != null && mi.clipAnimations.Length > 0) return; var list = new List<ModelImporterClipAnimation>(); var additive = new HashSet<string>(AliAnimTable.RecoilClips); additive.UnionWith(AliAnimTable.LeanClips); additive.UnionWith(AliAnimTable.AimClips);
            foreach (var src in mi.defaultClipAnimations)
            {
                string n = src.takeName; int bar = n.LastIndexOf('|'); if (bar >= 0) n = n.Substring(bar + 1); if (!n.StartsWith("Ali_")) continue; bool loop = AliEd.Info.TryGetValue(n, out var i) && i.dongu;
                var c = new ModelImporterClipAnimation { name = n, takeName = src.takeName, firstFrame = src.firstFrame, lastFrame = src.lastFrame, loopTime = loop, loopPose = false, lockRootRotation = true, lockRootHeightY = true, lockRootPositionXZ = true, keepOriginalOrientation = true, keepOriginalPositionY = true, keepOriginalPositionXZ = true, heightFromFeet = false };
                if (additive.Contains(n)) { c.hasAdditiveReferencePose = true; c.additiveReferencePoseFrame = src.firstFrame; } list.Add(c);
            }
            mi.clipAnimations = list.ToArray();
        }

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(AliEd.Root + "/")) return; var ti = (TextureImporter)assetImporter; if (ti.userData == Marker) return; ti.userData = Marker;
            if (assetPath.StartsWith(AliEd.Icons)) { ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single; ti.mipmapEnabled = false; ti.alphaIsTransparency = true; ti.maxTextureSize = assetPath.EndsWith("_Scope.png") ? 1024 : 256; ti.textureCompression = TextureImporterCompression.CompressedHQ; return; }
            if (assetPath.EndsWith("_Normal.jpg")) ti.textureType = TextureImporterType.NormalMap; ti.maxTextureSize = 2048; ti.mipmapEnabled = true; ti.streamingMipmaps = true; foreach (string p in new[] { "Android", "iPhone" }) ti.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = p, overridden = true, maxTextureSize = 1024, format = TextureImporterFormat.ASTC_6x6 });
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(AliEd.AudioFolder)) return; var ai = (AudioImporter)assetImporter; if (ai.userData == Marker) return; ai.userData = Marker; bool loop = assetPath.EndsWith(".ogg"); ai.forceToMono = true; ai.loadInBackground = false;
            var s = ai.defaultSampleSettings; s.loadType = loop ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = 0.6f; s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate; s.preloadAudioData = true; ai.defaultSampleSettings = s;
        }

        static List<string> Files() { var l = new List<string> { AliEd.Model }; foreach (var i in AliEd.Info.Values) { string p = AliEd.Root + "/" + i.dosya; if (!l.Contains(p)) l.Add(p); } return l; }

        /// <summary>Klip listesini dosyadan yeniden kurar ve bütün dosyalarda aynı kemik eşlemesini kullanır (mesh ile klip ayrı eşlenirse poz kayar).</summary>
        public static void Run(List<string> log, bool force)
        {
            AliEd.Forget(); int done = 0, bad = 0; foreach (string f in Files())
            {
                if (!File.Exists(f)) { log.Add("EKSİK DOSYA: " + f); bad++; continue; } var mi = AssetImporter.GetAtPath(f) as ModelImporter; if (mi == null) { AssetDatabase.ImportAsset(f, ImportAssetOptions.ForceUpdate); mi = AssetImporter.GetAtPath(f) as ModelImporter; } if (mi == null) { log.Add("İÇE AKTARILAMADI: " + f); bad++; continue; }
                Avatar a = SCAvatarTools.LoadAvatar(f); bool ok = a != null && a.isValid && a.isHuman && mi.userData.Contains(AvatarMarker); if (ok && !force) continue;
                if (f != AliEd.Model) mi.clipAnimations = new ModelImporterClipAnimation[0]; mi.userData = Marker + ";" + AvatarMarker; SCAvatarTools.Fix(f); done++; a = SCAvatarTools.LoadAvatar(f); if (a == null || !a.isValid || !a.isHuman) { log.Add("AVATAR GEÇERSİZ: " + f); bad++; }
            }
            AliEd.Forget(); log.Add($"Modeller ve klipler: {done} dosya ayarlandı, {bad} sorun, {AliEd.Clips.Count} klip okundu.");
        }
    }
}
