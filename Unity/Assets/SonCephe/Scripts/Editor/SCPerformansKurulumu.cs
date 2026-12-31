using System.Collections.Generic;
using System.IO;
using System.Text;
using SonCephe.Combat;
using SonCephe.Core;
using SonCephe.Performance;
using SonCephe.Web.Performans;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Mobil performans kurulumu: "Son Cephe/Performans/Mobil Performans Kurulumu". Oyuncu ayarları, URP varlığı, katman çarpışma matrisi,
    /// performans profili, gölgelendirici varyantları, doku/ses/model içe aktarma ve denetim raporu.
    /// Tekrar çalıştırılabilir: zaten doğru olan ayar yazılmaz, doğru içe aktarılmış varlık yeniden içe aktarılmaz.
    /// Kurulum (SCSetup.RunAll) ve bulut derlemesi (SCBuild.CI) de çağırır.
    /// </summary>
    public static class SCPerformansKurulumu
    {
        const string Menu0 = "Son Cephe/Performans/";
        const string ProfilKlasoru = SCPaths.Root + "/Resources/Performans";
        const string ProfilYolu = ProfilKlasoru + "/PerformansProfili.asset";

        [MenuItem(Menu0 + "Mobil Performans Kurulumu", priority = 20)]
        public static void KurulumMenu()
        {
            var log = new StringBuilder();
            try { Uygula(log, true); log.AppendLine().AppendLine("DENETİM"); Denetle(log); }
            catch (System.Exception e) { Debug.LogException(e); log.AppendLine("HATA: " + e.Message); }
            finally { EditorUtility.ClearProgressBar(); }
            Debug.Log("[Performans] Kurulum:\n" + log);
            EditorUtility.DisplayDialog("Son Cephe – Mobil performans", log.ToString(), "Tamam");
        }

        [MenuItem(Menu0 + "Yalnızca Denetle (değişiklik yapmaz)", priority = 21)]
        public static void DenetleMenu() { var log = new StringBuilder(); Denetle(log); Debug.Log("[Performans] Denetim:\n" + log); }

        // ------------------------------------------------------------ Editor'de deneme ve kayıt
        [MenuItem(Menu0 + "Mobil Ayarları Editor'de Dene", priority = 40)]
        public static void DeneMenu()
        {
            PerfState.SimulateInEditor = !PerfState.SimulateInEditor;
            if (!PerfState.SimulateInEditor && EditorApplication.isPlaying) LODOptimizationManager.ResetAll();
            Debug.Log("[Performans] Mobil ayarları Editor'de deneme: " + (PerfState.SimulateInEditor ? "AÇIK" : "KAPALI") + " (sonraki Play'de tam geçerli olur)");
        }
        [MenuItem(Menu0 + "Mobil Ayarları Editor'de Dene", true)]
        static bool DeneMenuDurum() { Menu.SetChecked(Menu0 + "Mobil Ayarları Editor'de Dene", PerfState.SimulateInEditor); return true; }

        [MenuItem(Menu0 + "Performans Kaydı Tut (CSV)", priority = 41)]
        public static void KayitMenu() => PerformanceMonitor.Record = !PerformanceMonitor.Record;
        [MenuItem(Menu0 + "Performans Kaydı Tut (CSV)", true)]
        static bool KayitMenuDurum() { Menu.SetChecked(Menu0 + "Performans Kaydı Tut (CSV)", PerformanceMonitor.Record); return true; }

        [MenuItem(Menu0 + "Kayıt Klasörünü Göster", priority = 42)]
        public static void KlasorMenu()
        {
            string dir = Path.Combine(Application.persistentDataPath, "performans");
            Directory.CreateDirectory(dir);
            EditorUtility.RevealInFinder(dir);
        }

        [MenuItem(Menu0 + "Cihaz Sınıfı Ölçümünü Unut", priority = 43)]
        public static void UnutMenu() { DevicePerformanceDetector.Forget(); Debug.Log("[Performans] İlk açılış ölçümü bir sonraki Play'de yeniden yapılacak."); }

        // ------------------------------------------------------------ kurulum
        /// <summary>varliklar: dokular, sesler ve modeller de gözden geçirilir (ilk seferde uzun sürebilir).</summary>
        public static void Uygula(StringBuilder log, bool varliklar)
        {
            OyuncuAyarlari(log);
            UrpAyarlari(log);
            SCLayers.ApplyCollisionMatrix();
            KaydetYonetici("ProjectSettings/DynamicsManager.asset");
            log.AppendLine("Çarpışma matrisi: Hitbox, Pickup ve FirstPerson katmanları fiziksel eşleşmeden çıkarıldı (sorgular aynı).");
            Profil(log);
            Varyantlar(log);
            if (varliklar) { Dokular(log); Sesler(log); Modeller(log); }
            AssetDatabase.SaveAssets();
        }

        static void KaydetYonetici(string yol)
        {
            var a = AssetDatabase.LoadAllAssetsAtPath(yol);
            if (a != null && a.Length > 0 && a[0] != null) EditorUtility.SetDirty(a[0]);
        }

        static void OyuncuAyarlari(StringBuilder log)
        {
            PlayerSettings.enableFrameTimingStats = true;       // CPU/GPU kare süresi (dinamik çözünürlük ve CSV bunu kullanır)
            PlayerSettings.gcIncremental = true;
            PlayerSettings.bakeCollisionMeshes = true;          // çarpışma ağları derlemede hazırlanır: hücre yüklenirken takılma azalır (paket büyür)
#if UNITY_6000_0_OR_NEWER
            PlayerSettings.Android.optimizedFramePacing = true; // kareler eşit aralıkla sunulur
#endif
            PlayerSettings.SetMobileMTRendering(NamedBuildTarget.Android, true);
            PlayerSettings.SetMobileMTRendering(NamedBuildTarget.iOS, true);
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, Il2CppCompilerConfiguration.Release);
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.iOS, Il2CppCompilerConfiguration.Release);
            if ((int)PlayerSettings.Android.minSdkVersion < 26) PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)26;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;

            // iPhone ProMotion ekranlarda 60 Hz üstü yalnızca bu izinle verilir (genel API'si yok)
            bool pro = false;
            var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (ps != null && ps.Length > 0 && ps[0] != null)
            {
                var so = new SerializedObject(ps[0]);
                var p = so.FindProperty("appleEnableProMotion");
                if (p != null)
                {
                    pro = true;
                    if (p.propertyType == SerializedPropertyType.Boolean) { if (!p.boolValue) p.boolValue = true; }
                    else if (p.intValue != 1) p.intValue = 1;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            log.AppendLine("Oyuncu ayarları: kare zamanlaması, artımlı çöp toplama, hazır çarpışma ağları, eşit kare aralığı, çok iş parçacıklı çizim, IL2CPP Release, ASTC; ProMotion " +
                           (pro ? "açık." : "alanı bulunamadı → Player Settings > iOS > \"ProMotion Support\" kutusunu elle işaretleyin."));
        }

        /// <summary>Paket türüne göre Android doku biçimleri. APK tek biçim taşır (ASTC); AAB'de cihaza göre ASTC ya da ETC2 iner.</summary>
        public static void AndroidPaket(bool aab)
        {
#if UNITY_6000_0_OR_NEWER
            PlayerSettings.Android.textureCompressionFormats = aab ? new[] { TextureCompressionFormat.ASTC, TextureCompressionFormat.ETC2 } : new[] { TextureCompressionFormat.ASTC };
            PlayerSettings.Android.splitApplicationBinary = aab;   // biçime göre bölme varlık paketleriyle çalışır; tek parça paket boyut sınırını da aşabilir
#endif
        }

        static void UrpAyarlari(StringBuilder log)
        {
            var a = GraphicsSettings.defaultRenderPipeline as UniversalRenderPipelineAsset;
            if (a == null) { log.AppendLine("URP: varlık yok → önce \"Son Cephe/Kurulumu Çalıştır\"."); return; }
            // her grafik düzeyinin kendi varlığı: URP derlemede yalnız bu varlıkların istediği varyantları tutar (MSAA, yumuşak gölge, kaskad)
            int cur = QualitySettings.GetQualityLevel(), bagli = 0;
            for (int i = 0; i < QualitySettings.names.Length && i < 6; i++)
            {
                var d = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(SCPaths.Settings + "/SC_URP_Duzey" + i + ".asset");
                if (d == null) continue;
                Duzelt(d);
                QualitySettings.SetQualityLevel(i, false);
                if (QualitySettings.renderPipeline != d) { QualitySettings.renderPipeline = d; bagli++; }
            }
            QualitySettings.SetQualityLevel(cur, false);
            log.AppendLine("URP: SRP Batcher açık, dinamik toplama kapalı, LDR renk tablosu" + (Duzelt(a) ? " (düzeltildi)" : "") + "; düzey varlıkları " + (bagli == 0 ? "bağlı." : bagli + " düzeye bağlandı."));
        }

        /// <summary>Bütün URP varlıklarında aynı olması gerekenler. Değiştiyse true.</summary>
        static bool Duzelt(UniversalRenderPipelineAsset a)
        {
            bool d = false;
            if (!a.useSRPBatcher) { a.useSRPBatcher = true; d = true; }
            // SRP Batcher + GPU instancing varken dinamik toplama yalnızca CPU harcar
            if (a.supportsDynamicBatching) { a.supportsDynamicBatching = false; d = true; }
            // RenkYonetici'nin 32'lik tablosu Neutral + sRGB çıktısıyla okunur (LDR yolu). HDR yolu ve hızlı sRGB yaklaşımı rengi kaydırır
            if (a.colorGradingMode != ColorGradingMode.LowDynamicRange) { a.colorGradingMode = ColorGradingMode.LowDynamicRange; d = true; }
            if (a.colorGradingLutSize != TonEgrisi.Boy) { a.colorGradingLutSize = TonEgrisi.Boy; d = true; }
            if (!a.supportsHDR) { a.supportsHDR = true; d = true; }
            // GPU Resident Drawer kapalı: Forward+ ve bütün BRG varyantları ister, OpenGL ES'te çalışmaz, MaterialPropertyBlock'lu nesneleri zaten dışarıda bırakır (Belgeler/PERFORMANS_UNITY.md)
            if (a.gpuResidentDrawerMode != GPUResidentDrawerMode.Disabled) { a.gpuResidentDrawerMode = GPUResidentDrawerMode.Disabled; d = true; }
            var so = new SerializedObject(a); var p = so.FindProperty("m_UseFastSRGBLinearConversion");
            if (p != null && p.boolValue) { p.boolValue = false; so.ApplyModifiedPropertiesWithoutUndo(); d = true; }
            // oyunda ışık çerezi, ışık katmanı ve yansıma küresi yok: açık kalırsa URP/Lit'in varyantları (derleme süresi ve paket) katlanır, görüntü değişmez
            foreach (var ad in new[] { "m_SupportsLightCookies", "m_SupportsLightLayers", "m_ReflectionProbeBlending", "m_ReflectionProbeBoxProjection" })
            {
                p = so.FindProperty(ad);
                if (p != null && p.boolValue) { p.boolValue = false; so.ApplyModifiedPropertiesWithoutUndo(); d = true; }
            }
            if (d) EditorUtility.SetDirty(a);
            return d;
        }

        static void Profil(StringBuilder log)
        {
            var eski = AssetDatabase.LoadAssetAtPath<PerformanceProfile>(ProfilYolu);
            if (eski != null && eski.surum == PerformanceProfile.Surum) { log.AppendLine("Profil: " + ProfilYolu + " mevcut, değerlerine dokunulmadı."); return; }
            Directory.CreateDirectory(ProfilKlasoru);
            var p = ScriptableObject.CreateInstance<PerformanceProfile>();
            p.surum = PerformanceProfile.Surum; p.Validate();
            if (eski != null)
            {   // kimlik (GUID) korunur, değerler yeni sürüme geçer
                p.name = eski.name; EditorUtility.CopySerialized(p, eski); Object.DestroyImmediate(p); EditorUtility.SetDirty(eski);
                log.AppendLine("Profil: " + ProfilYolu + " yeni sürüme geçirildi."); return;
            }
            AssetDatabase.CreateAsset(p, ProfilYolu);
            log.AppendLine("Profil: " + ProfilYolu + " oluşturuldu.");
        }

        /// <summary>
        /// Oyun, bazı malzemeleri çalışma anında üretip saydam yapar (patlama halkası, sönen paraşüt, parçacıklar). Hiçbir varlık o anahtar sözcüğü
        /// kullanmıyorsa varyant pakete girmez ve malzeme telefonda opak/pembe görünür. Resources'taki bu küçük malzemeler varyantı pakette tutar.
        /// </summary>
        static void Varyantlar(StringBuilder log)
        {
            Directory.CreateDirectory(ProfilKlasoru);
            int n = 0;
            n += Varyant("V_Unlit_Saydam", "Universal Render Pipeline/Unlit", null);
            n += Varyant("V_Lit_Saydam", "Universal Render Pipeline/Lit", null);
            n += Varyant("V_Parcacik_Alfa", null, () => CombatEffects.MakeMat(null, false, Color.white));
            n += Varyant("V_Parcacik_Toplamali", null, () => CombatEffects.MakeMat(null, true, Color.white));
            log.AppendLine("Gölgelendirici varyantları: " + (n == 0 ? "hazır." : n + " malzeme eklendi (Resources/Performans)."));
        }

        static int Varyant(string ad, string golgelendirici, System.Func<Material> yap)
        {
            string yol = ProfilKlasoru + "/" + ad + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(yol) != null) return 0;
            Material m;
            if (yap != null) m = yap();
            else
            {
                var sh = Shader.Find(golgelendirici);
                if (sh == null) return 0;
                m = new Material(sh);
                m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0f);
                m.SetOverrideTag("RenderType", "Transparent");
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = (int)RenderQueue.Transparent;
            }
            if (m == null) return 0;
            m.name = ad;
            AssetDatabase.CreateAsset(m, yol);
            return 1;
        }

        // ------------------------------------------------------------ varlıklar
        static IEnumerable<string> Yollar(string filtre)
        {
            foreach (var g in AssetDatabase.FindAssets(filtre, new[] { SCPaths.Root })) yield return AssetDatabase.GUIDToAssetPath(g);
        }

        static void Dokular(StringBuilder log)
        {
            int ok = 0, yeni = 0; var yollar = new List<string>(Yollar("t:Texture2D t:Cubemap"));
            for (int i = 0; i < yollar.Count; i++)
            {
                string p = yollar[i];
                if (!(AssetImporter.GetAtPath(p) is TextureImporter ti)) continue;
                if (HaritaDokuAyari.Ozel(p, ti)) { ok++; continue; }   // haritanın sayı ve dizi dokuları
                if (p.StartsWith(SCWebArayuzIceAktarma.Kok) || p.StartsWith(SCWebArayuzIceAktarma.Yerel)) { ok++; continue; }   // web arayüzünün kuralı ayrı: burada değişirse her kurulumda yeniden içe aktarılır
                if (SCMobilIceAktarma.Duz2D(ti)) { ti.SaveAndReimport(); yeni++; log.AppendLine("  küp dokuydu, 2B yapıldı: " + p); }
                if (p.Contains("/Duzen/")) continue;
                if ((i & 15) == 0) EditorUtility.DisplayProgressBar("Mobil performans", "Dokular: " + p, i / (float)yollar.Count);
                bool arayuz = p.StartsWith(SCPaths.UI + "/");
                KuralOku(ti, p, arayuz, out var k, out int max);
                bool d = SCMobilIceAktarma.Doku(ti, k, max);
                if (ti.isReadable) { ti.isReadable = false; d = true; }
                // doku akışı yalnızca mipmap'i olan 3B dokularda; arayüz dokuları her zaman tam boy kalır
                // silah deseni ağın UV'sinden değil yerinden okunur: akış hangi düzeyin gerektiğini bilemez ve deseni bulanık tek renge düşürür
                bool akis = !p.StartsWith(SCWebSilahIceAktarma.Desen) && !SCWebDokuNetligi.Karakter(p); if (!arayuz && ti.mipmapEnabled && ti.streamingMipmaps != akis) { ti.streamingMipmaps = akis; d = true; }
                if (d) { ti.SaveAndReimport(); yeni++; } else ok++;
            }
            log.AppendLine($"Dokular: {ok} doğru, {yeni} düzeltildi (iOS ASTC; Android ASTC, AAB'de ETC2 yedeği).");
        }

        /// <summary>İçe aktarıcılardaki kuralın aynısı: harita en çok 1024, karakter/silah 2048, metal/pürüzsüzlük 1024, harita görseli 2048 (4x4).</summary>
        static void KuralOku(TextureImporter ti, string p, bool arayuz, out SCMobilIceAktarma.Kalite k, out int max)
        {
            string ad = Path.GetFileNameWithoutExtension(p);
            bool harita = p.StartsWith(SCMapImportPostprocessor.MapRoot), maske = ad.EndsWith("_MetallicSmoothness");
            k = SCMobilIceAktarma.Kalite.Normal; max = harita || maske ? 1024 : 2048;
            if (p.StartsWith(SCMapImportPostprocessor.MapUI)) { k = SCMobilIceAktarma.Kalite.Yuksek; max = 2048; }
            else if (p.StartsWith(SCWebSilahIceAktarma.Optik)) max = 4096;   // SCWebSilahIceAktarma'daki kural
            else if (SCWebDokuNetligi.Karakter(p)) k = SCMobilIceAktarma.Kalite.Yuksek;   // yüz ve üniforma net
            else if (harita && maske) k = SCMobilIceAktarma.Kalite.Dusuk;
            else if (harita && (ad.StartsWith("Yaprak") || ad.StartsWith("Cim_Detay"))) k = SCMobilIceAktarma.Kalite.Yuksek;
        }

        static void Sesler(StringBuilder log)
        {
            int ok = 0, yeni = 0;
            foreach (var p in Yollar("t:AudioClip"))
            {
                if (!(AssetImporter.GetAtPath(p) is AudioImporter ai)) continue;
                if (SCMobilIceAktarma.Ses(ai)) { ai.SaveAndReimport(); yeni++; } else ok++;
            }
            log.AppendLine($"Sesler: {ok} doğru, {yeni} düzeltildi (döngü Vorbis, kısa efekt ADPCM; yalnız Android/iOS).");
        }

        static void Modeller(StringBuilder log)
        {
            int ok = 0, yeni = 0;
            if (!EditorPrefs.GetBool(SCMapImportPostprocessor.ReadablePref, false))   // uzak görünüm birleştirilirken okunabilir olması gerekir
                foreach (var p in Yollar("t:Model"))
                {
                    if (!(AssetImporter.GetAtPath(p) is ModelImporter mi)) continue;
                    if (!mi.isReadable && !mi.importCameras && !mi.importLights) { ok++; continue; }
                    mi.isReadable = false; mi.importCameras = false; mi.importLights = false;
                    mi.SaveAndReimport(); yeni++;
                }
            log.AppendLine($"Modeller: {ok} doğru, {yeni} düzeltildi (Read/Write, kamera ve ışık içe aktarma kapalı).");
        }

        // ------------------------------------------------------------ denetim
        /// <summary>Yalnızca okur; sorunları listeler.</summary>
        public static void Denetle(StringBuilder log)
        {
            int sorun = 0;
            void S(string m) { sorun++; if (sorun <= 40) log.AppendLine("• " + m); }

            if (!(GraphicsSettings.defaultRenderPipeline is UniversalRenderPipelineAsset urp)) S("URP varlığı atanmamış.");
            else
            {
                if (!urp.useSRPBatcher) S("SRP Batcher kapalı.");
                if (urp.supportsCameraOpaqueTexture) S("URP: Opaque Texture açık (her karede ekran kopyası). Kullanan gölgelendirici yoksa kapatın.");
            }
            if (QualitySettings.names.Length < 6) S("Kalite düzeyi sayısı " + QualitySettings.names.Length + " (oyun 6 seviye kullanır; değerler yine koddan uygulanır).");
            if (AssetDatabase.LoadAssetAtPath<PerformanceProfile>(ProfilYolu) == null) S("Performans profili varlığı yok (koddaki değerler kullanılır).");
            if (!PlayerSettings.enableFrameTimingStats) S("Frame Timing Stats kapalı: CPU/GPU süresi ölçülemez, dinamik çözünürlük kare süresine göre çalışır.");
            if ((PlayerSettings.Android.targetArchitectures & AndroidArchitecture.ARM64) == 0) S("Android ARM64 hedefi kapalı.");
            var api = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            if (api.Length < 2 || api[0] != GraphicsDeviceType.Vulkan) S("Android grafik arabirimleri Vulkan + OpenGLES3 değil.");

            int hit = LayerMask.NameToLayer(SCLayers.Hitbox);
            if (hit < 0) S("Proje katmanları eklenmemiş.");
            else if (!Physics.GetIgnoreLayerCollision(hit, 0)) S("Çarpışma matrisi uygulanmamış (oyun açılışta yine uygular).");

            foreach (var p in Yollar("t:Texture2D t:Cubemap"))
            {
                if (!(AssetImporter.GetAtPath(p) is TextureImporter ti)) continue;
                if (ti.textureShape != TextureImporterShape.Texture2D) S("Küp doku olarak içe aktarılmış: " + p);
                if (p.Contains("/Duzen/")) continue;
                bool arayuz = p.StartsWith(SCPaths.UI + "/");
                if (ti.isReadable) S("Read/Write açık doku: " + p);
                if (arayuz && ti.mipmapEnabled) S("Arayüz dokusunda mipmap açık (düşük kalitede bulanıklaşır): " + p);
                if (!arayuz && !ti.mipmapEnabled) S("3B dokuda mipmap kapalı: " + p);
                if (!ti.GetPlatformTextureSettings("Android").overridden || !ti.GetPlatformTextureSettings("iPhone").overridden) S("Mobil sıkıştırma ayarı yok: " + p);
            }
            foreach (var p in Yollar("t:Model"))
                if (AssetImporter.GetAtPath(p) is ModelImporter mi && mi.isReadable) S("Read/Write açık model: " + p);
            foreach (var p in Yollar("t:Prefab"))
            {
                if (!p.Contains("/Harita/")) continue;
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go == null || go.GetComponentInChildren<LODGroup>(true) != null) continue;
                long ucgen = 0;
                foreach (var f in go.GetComponentsInChildren<MeshFilter>(true)) if (f.sharedMesh != null) for (int i = 0; i < f.sharedMesh.subMeshCount; i++) ucgen += f.sharedMesh.GetIndexCount(i) / 3;
                if (ucgen > 1500) S("LODGroup'suz harita prefabı (" + ucgen + " üçgen): " + p);
            }
            if (sorun > 40) log.AppendLine("… ve " + (sorun - 40) + " sorun daha.");
            log.AppendLine(sorun == 0 ? "Sorun bulunmadı." : "Toplam " + sorun + " uyarı.");
        }
    }

    /// <summary>
    /// Oyun çalışırken URP varlığına yazılan ölçek/gölge/MSAA değerleri Editor'de dosyada kalıcı olur. Play'den önceki değerler saklanır ve
    /// çıkışta geri yazılır; mobil ayarları denemek bilgisayar sürümünün URP dosyasını değiştirmez.
    /// </summary>
    [InitializeOnLoad]
    static class SCPlayUrpKorumasi
    {
        const string Key = "SonCephe.UrpOncesi.";
        static SCPlayUrpKorumasi() { EditorApplication.playModeStateChanged += Degisti; }

        static void Degisti(PlayModeStateChange s)
        {
            if (s != PlayModeStateChange.ExitingEditMode && s != PlayModeStateChange.EnteredEditMode) return;
            foreach (var g in AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset", new[] { SCPaths.Settings }))
            {
                var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(g));
                if (a == null) continue;
                if (s == PlayModeStateChange.ExitingEditMode) { SessionState.SetString(Key + g, EditorJsonUtility.ToJson(a)); continue; }
                string j = SessionState.GetString(Key + g, ""); SessionState.EraseString(Key + g);
                if (j.Length > 0 && j != EditorJsonUtility.ToJson(a)) EditorJsonUtility.FromJsonOverwrite(j, a);
            }
        }
    }
}
