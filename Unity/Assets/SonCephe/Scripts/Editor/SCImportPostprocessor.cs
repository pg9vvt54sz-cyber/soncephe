using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// SON CEPHE modelleri ve dokuları için otomatik içe aktarma ayarları.
    /// - İnsan karakterler: Humanoid avatar (her biri kendi avatarı), gerçek boy ölçeği, eksen dönüşümü fırınlanmış.
    ///   Animasyonlar Erkek'ten gelir; Humanoid retarget ile Aşkım'a aktarılır.
    /// - Köpek: Generic rig. Silah/prop: rig yok.
    /// - Klipler: "Armature|" öneki silinir, döngü ve root motion ayarları yapılır, Kneel_Shoot ikiye bölünür.
    /// Ayarlar yalnızca ilk içe aktarmada yazılır; sonradan Inspector'da yapılan değişiklikler korunur.
    /// </summary>
    public class SCImportPostprocessor : AssetPostprocessor
    {
        public const string Marker = "soncephe-import-v2";

        static readonly HashSet<string> Loop = new HashSet<string>
        {
            "Idle", "Walk_F", "Walk_L", "Crouch_Idle", "Crouch_Walk_F", "Crouch_Walk_L", "Prone_Idle", "Prone_Crawl_F",
            "Jump_Air", "Rifle_Hold", "Rifle_Sprint", "Pistol_Hold", "Pistol_Aim", "Knife_Hold", "Grenade_Hold", "Unarmed_Arms",
            "Freefall", "Parachute", "Vehicle_Driver", "Vehicle_Passenger", "Fire_Rifle", "Run_F", "Kneel_Aim",
            "Dog_Idle", "Dog_Walk", "Dog_Run", "Dog_Sit",
        };

        /// <summary>Yatay kök hareketi pozda fırınlanmayan (averageSpeed ölçülen) yürüyüş klipleri.</summary>
        static readonly HashSet<string> Locomotion = new HashSet<string>
        {
            "Walk_F", "Walk_L", "Crouch_Walk_F", "Crouch_Walk_L", "Prone_Crawl_F", "Run_F",
        };

        string ModelName => Path.GetFileNameWithoutExtension(assetPath);
        bool IsLibrary => SCAnimLibrary.IsLibraryAsset(assetPath);
        bool IsOurModel => IsLibrary || (assetPath.StartsWith(SCPaths.Models + "/") && assetPath.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase));

        void OnPreprocessModel()
        {
            if (!IsOurModel) return;
            var mi = (ModelImporter)assetImporter;
            if (mi.userData != null && mi.userData.Contains(Marker)) return;
            string n = ModelName;

            SCMobilIceAktarma.ModelTemel(mi);
            mi.useFileScale = true;
            mi.bakeAxisConversion = true;
            mi.materialImportMode = ModelImporterMaterialImportMode.None;
            mi.importBlendShapes = false;
            mi.importCameras = false;
            mi.importLights = false;
            mi.importVisibility = false;
            mi.isReadable = false;
            mi.importNormals = ModelImporterNormals.Import;
            mi.importTangents = ModelImporterTangents.CalculateMikk;
            mi.meshCompression = ModelImporterMeshCompression.Off;
            mi.addCollider = false;

            if (IsLibrary)
            {
                // Ortak animasyon kütüphanesi: Erkek iskeleti (yalnız kemikler), Erkek ile aynı ölçek, kendi Humanoid avatarı
                mi.globalScale = SCPaths.GlobalScale["Erkek"];
                mi.animationType = ModelImporterAnimationType.Human;
                mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                mi.optimizeGameObjects = false;
                mi.importAnimation = true;
                mi.animationCompression = ModelImporterAnimationCompression.Optimal;
                mi.resampleCurves = true;
                SCAnimLibrary.ClearCache();
            }
            else if (SCPaths.IsHuman(n))
            {
                mi.globalScale = SCPaths.GlobalScale[n];
                mi.animationType = ModelImporterAnimationType.Human;
                mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                mi.optimizeGameObjects = false;     // kemiklere yuva/IK bağlanacak
                mi.importAnimation = n == "Erkek";
                mi.animationCompression = ModelImporterAnimationCompression.Optimal;
                mi.resampleCurves = true;
            }
            else if (n == SCPaths.Dog)
            {
                mi.globalScale = SCPaths.GlobalScale[n];
                mi.animationType = ModelImporterAnimationType.Generic;
                mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                mi.optimizeGameObjects = false;
                mi.importAnimation = true;
                mi.animationCompression = ModelImporterAnimationCompression.Optimal;
            }
            else
            {
                mi.globalScale = 1f;
                mi.animationType = ModelImporterAnimationType.None;
                mi.importAnimation = false;
            }
            mi.userData = Marker;
        }

        void OnPreprocessAnimation()
        {
            if (!IsOurModel) return;
            var mi = (ModelImporter)assetImporter;
            if (!mi.importAnimation) return;
            if (mi.clipAnimations != null && mi.clipAnimations.Length > 0) return; // kullanıcı ayarlarını ezme
            bool human = mi.animationType == ModelImporterAnimationType.Human;
            var result = new List<ModelImporterClipAnimation>();
            foreach (var src in mi.defaultClipAnimations)
            {
                string clean = CleanName(src.takeName);
                if (clean == "Kneel_Shoot")
                {
                    var a = Make(src, "Slide_To_Kneel", human);
                    a.lastFrame = Mathf.Min(src.lastFrame, src.firstFrame + 48);
                    result.Add(a);
                    var b = Make(src, "Kneel_Aim", human);
                    b.firstFrame = Mathf.Min(src.lastFrame - 1, src.firstFrame + 50);
                    result.Add(b);
                    continue;
                }
                result.Add(Make(src, clean, human, IsLibrary));
            }
            mi.clipAnimations = result.ToArray();
        }

        public static string CleanName(string take)
        {
            if (string.IsNullOrEmpty(take)) return take;
            int i = take.LastIndexOf('|');
            return i >= 0 ? take.Substring(i + 1) : take;
        }

        static ModelImporterClipAnimation Make(ModelImporterClipAnimation src, string name, bool human, bool library = false)
        {
            var c = new ModelImporterClipAnimation
            {
                name = name,
                takeName = src.takeName,
                firstFrame = src.firstFrame,
                lastFrame = src.lastFrame,
                loopTime = library ? SCAnimLibrary.IsLoop(name) : Loop.Contains(name),
                loopPose = false,
                wrapMode = WrapMode.Default,
            };
            if (human)
            {
                bool loco = Locomotion.Contains(name);
                c.lockRootRotation = true;
                c.keepOriginalOrientation = true;
                c.lockRootHeightY = true;
                c.keepOriginalPositionY = true;
                c.heightFromFeet = false;
                c.lockRootPositionXZ = !loco;
                c.keepOriginalPositionXZ = true;
                // durağan döngülerde başlangıç/bitiş farkını yumuşat
                c.loopPose = c.loopTime && !loco;
                if (library)
                {
                    // kütüphane klipleri yerinde (Blender'da kayma çıkarıldı, doğal hız rapora yazıldı): hepsi pozda fırınlanır.
                    // Hareketi CharacterMotor yapar; animasyon karakteri ikinci kez taşımaz.
                    c.lockRootPositionXZ = true;
                    c.loopPose = c.loopTime;
                }
                // silah tutuşu: şarjör çıkar/tak ve el bırak/tut olayları (WeaponAnimationEvents)
                var ev = SCGripBuilder.EventsFor(name);
                if (ev != null) c.events = ev;
            }
            return c;
        }

        public override uint GetVersion() => SCMobilIceAktarma.Surum;

        /// <summary>Sesler: mobil sıkıştırma (motor/ortam döngüsü Vorbis bellekte sıkışık, kısa efekt ADPCM). Bilgisayar ayarı değişmez.</summary>
        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(SCPaths.Root + "/")) return;
            var ai = (AudioImporter)assetImporter;
            if (ai.userData == null || !ai.userData.Contains(Marker))
            {
                // yalın .meta'dan gelebilecek eski sürüm değerleri yerine Unity'nin bugünkü varsayılanları açıkça yazılır
                ai.userData = Marker;
                ai.forceToMono = false;
                ai.ambisonic = false;
                ai.loadInBackground = false;
                var s = ai.defaultSampleSettings;
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 1f;
                s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                s.preloadAudioData = true;
                ai.defaultSampleSettings = s;
            }
            SCMobilIceAktarma.Ses(ai);
        }

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(SCPaths.Root + "/Art/")) return;
            // harita dokularının kuralı SCMapImportPostprocessor'dadır; ikisi birden yazarsa sonuç çalışma sırasına kalır
            if (assetPath.StartsWith(SCMapImportPostprocessor.MapRoot) || assetPath.StartsWith(SCMapImportPostprocessor.MapUI)) return;
            var ti = (TextureImporter)assetImporter;
            SCMobilIceAktarma.Duz2D(ti);
            // yalnızca ilk içe aktarmada. importSettingsMissing yalnız .meta hiç yokken doğrudur; depodaki sade (yalnız GUID'li) .meta'larda
            // yanlış döner ve normal haritaları düz renk dokusu olarak içe aktarılırdı. Bu yüzden modellerdeki gibi işaret kullanılır.
            if (ti.userData != null && ti.userData.Contains(Marker)) return;
            ti.userData = Marker;
            string file = Path.GetFileNameWithoutExtension(assetPath);
            bool ui = assetPath.StartsWith(SCPaths.UI + "/");
            if (ui)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.mipmapEnabled = false;
                ti.alphaIsTransparency = true;
                ti.sRGBTexture = true;
                ti.maxTextureSize = 2048;
                SCMobilIceAktarma.Doku(ti, SCMobilIceAktarma.Kalite.Normal, 2048);
                return;
            }
            ti.mipmapEnabled = true;
            ti.streamingMipmaps = true;
            ti.maxTextureSize = 2048;
            ti.anisoLevel = 4;
            if (file.EndsWith("_Normal"))
            {
                ti.textureType = TextureImporterType.NormalMap;
                ti.sRGBTexture = false;
                SCMobilIceAktarma.Doku(ti, SCMobilIceAktarma.Kalite.Normal, 2048);
            }
            else if (file.EndsWith("_Ham"))
            {
                // web gölgelendiricilerinin ham sayı dokusu (kabartma + metal, bölge maskesi): doğrusal, tam boy
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = false;
                SCMobilIceAktarma.Doku(ti, SCMobilIceAktarma.Kalite.Normal, 2048);
            }
            else if (file.EndsWith("_MetallicSmoothness"))
            {
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = false;
                ti.alphaSource = TextureImporterAlphaSource.FromInput;
                SCMobilIceAktarma.Doku(ti, SCMobilIceAktarma.Kalite.Normal, 1024);
            }
            else
            {
                ti.textureType = TextureImporterType.Default;
                ti.sRGBTexture = true;
                SCMobilIceAktarma.Doku(ti, SCMobilIceAktarma.Kalite.Normal, 2048);
            }
        }
    }
}
