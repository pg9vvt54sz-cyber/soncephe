using UnityEngine;
using UnityEngine.Rendering;
#if SC_URP
using UnityEngine.Rendering.Universal;
#else
using System.Collections.Generic;
using System.Reflection;
#endif

namespace SonCephe.Performance
{
    /// <summary>
    /// Etkin URP varlığına erişim. Paket varken (SC_URP, asmdef sürüm tanımı) doğrudan tür erişimi kullanılır:
    /// yansıma yok, kutulama yok ve IL2CPP kod ayıklaması bu özellikleri silemez. Aynı değer yeniden yazılmaz
    /// (renderScale/MSAA yazımı çizim hedeflerinin yeniden ayrılmasına yol açabilir).
    /// </summary>
    public static class UrpAccess
    {
#if SC_URP
        static UniversalRenderPipelineAsset Asset => GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        public static bool Available => Asset != null;
        public static float RenderScale
        {
            get { var a = Asset; return a != null ? a.renderScale : 1f; }
            set { var a = Asset; if (a != null && Mathf.Abs(a.renderScale - value) > 0.001f) a.renderScale = value; }
        }
        public static void SetMsaa(int samples) { var a = Asset; if (a != null && a.msaaSampleCount != samples) a.msaaSampleCount = samples; }
        public static void SetHdr(bool on) { var a = Asset; if (a != null && a.supportsHDR != on) a.supportsHDR = on; }
        /// <summary>Etkin gölge mesafesi. Okunamıyorsa eksi: çağıran bunu "bilinmiyor" sayar.</summary>
        public static float ShadowDistance { get { var a = Asset; return a != null ? a.shadowDistance : -1f; } }
        public static void SetShadowDistance(float d) { var a = Asset; if (a != null && !Mathf.Approximately(a.shadowDistance, d)) a.shadowDistance = d; }
        public static void SetShadowCascades(int n) { var a = Asset; n = Mathf.Clamp(n, 1, 4); if (a != null && a.shadowCascadeCount != n) a.shadowCascadeCount = n; }
        public static void SetShadowResolution(int px) { var a = Asset; if (a != null && a.mainLightShadowmapResolution != px) a.mainLightShadowmapResolution = px; }
        public static void SetAdditionalLights(int n) { var a = Asset; if (a != null && a.maxAdditionalLightsCount != n) a.maxAdditionalLightsCount = n; }

        /// <summary>Oyun kamerası: ucuz kenar yumuşatma açık/kapalı. Son işleme (ton eşleme) her düzeyde açık kalır, görüntünün rengi değişmez.</summary>
        public static void SetCameraAa(Camera cam, bool fxaa)
        {
            var d = cam != null ? cam.GetComponent<UniversalAdditionalCameraData>() : null;
            if (d == null) return;
            var want = fxaa ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None;
            if (d.antialiasing != want) d.antialiasing = want;
        }

        /// <summary>Yardımcı kamera (küçük harita): gölge, son işleme, kenar yumuşatma, derinlik ve renk kopyası kapalı.</summary>
        public static void StripCamera(Camera cam)
        {
            if (cam == null) return;
            cam.allowHDR = false; cam.allowMSAA = false;
            var d = cam.GetComponent<UniversalAdditionalCameraData>();
            if (d == null) d = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            d.renderShadows = false; d.renderPostProcessing = false; d.antialiasing = AntialiasingMode.None;
            d.requiresDepthOption = CameraOverrideOption.Off; d.requiresColorOption = CameraOverrideOption.Off;
        }

        /// <summary>
        /// Sahnedeki genel son işleme hacimlerinde Bloom'u açar/kapatır. Paylaşılan profil dosyası değişmesin diye hacmin kendi kopyası kullanılır.
        /// </summary>
        public static void SetBloom(bool on)
        {
            foreach (var v in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
            {
                if (v == null || v.sharedProfile == null || !v.sharedProfile.TryGet(out Bloom shared)) continue;
                if (on && !v.HasInstantiatedProfile()) continue;   // hiç kapatılmadı: kaynağın kendi değeri geçerli
                if (v.profile.TryGet(out Bloom b)) { bool want = on && shared.active; if (b.active != want) b.active = want; }
            }
        }
#else
        // URP paketi görünmüyorsa: yansıma ile, özellik bilgisi bir kez aranır
        static readonly Dictionary<string, PropertyInfo> s_Props = new Dictionary<string, PropertyInfo>();
        static System.Type s_Type;

        static PropertyInfo Prop(string name, out RenderPipelineAsset rp)
        {
            rp = GraphicsSettings.currentRenderPipeline;
            if (rp == null) return null;
            if (rp.GetType() != s_Type) { s_Type = rp.GetType(); s_Props.Clear(); }
            if (!s_Props.TryGetValue(name, out var p)) s_Props[name] = p = s_Type.GetProperty(name);
            return p;
        }
        static void Set(string name, object value)
        {
            var p = Prop(name, out var rp);
            if (p == null || !p.CanWrite || p.GetSetMethod() == null) return;
            object v = System.Convert.ChangeType(value, p.PropertyType);
            if (!Equals(p.GetValue(rp), v)) p.SetValue(rp, v);
        }

        public static bool Available => GraphicsSettings.currentRenderPipeline != null;
        public static float RenderScale
        {
            get { var p = Prop("renderScale", out var rp); return p != null ? (float)p.GetValue(rp) : 1f; }
            set => Set("renderScale", value);
        }
        public static void SetMsaa(int samples) => Set("msaaSampleCount", samples);
        public static void SetHdr(bool on) => Set("supportsHDR", on);
        public static float ShadowDistance { get { var p = Prop("shadowDistance", out var rp); return p != null ? (float)p.GetValue(rp) : -1f; } }
        public static void SetShadowDistance(float d) => Set("shadowDistance", d);
        public static void SetShadowCascades(int n) => Set("shadowCascadeCount", Mathf.Clamp(n, 1, 4));
        public static void SetShadowResolution(int px) => Set("mainLightShadowmapResolution", px);
        public static void SetAdditionalLights(int n) => Set("maxAdditionalLightsCount", n);
        public static void SetCameraAa(Camera cam, bool fxaa) { }   // FXAA yalnızca URP kamera verisinden yönetilir
        public static void StripCamera(Camera cam) { if (cam != null) { cam.allowHDR = false; cam.allowMSAA = false; } }
        public static void SetBloom(bool on) { }
#endif
    }
}
