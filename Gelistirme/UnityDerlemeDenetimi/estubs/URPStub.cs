// DERLEME KONTROLU ICIN STUB (URP 17 / Core RP API yüzeyi)
using System.Collections.Generic;
namespace UnityEngine.Rendering {
    public class VolumeComponent : ScriptableObject { public bool active = true; }
    public class VolumeParameter<T> { public T value; public void Override(T x) { value = x; } }
    public class ClampedFloatParameter : VolumeParameter<float> { }
    public class MinFloatParameter : VolumeParameter<float> { }
    public class FloatParameter : VolumeParameter<float> { }
    public class ColorParameter : VolumeParameter<Color> { }
    public class VolumeProfile : ScriptableObject { public List<VolumeComponent> components = new List<VolumeComponent>(); public T Add<T>(bool overrides = false) where T : VolumeComponent => null; }
    public class Volume : MonoBehaviour { public bool isGlobal; public VolumeProfile sharedProfile; public float weight = 1; public float priority; }
}
namespace UnityEngine.Rendering.Universal {
    public class ScriptableRendererData : ScriptableObject { }
    public class PostProcessData : ScriptableObject { }
    public class UniversalRendererData : ScriptableRendererData { public PostProcessData postProcessData; }
    public class UniversalRenderPipelineAsset : RenderPipelineAsset {
        public static UniversalRenderPipelineAsset Create(ScriptableRendererData d = null) => null;
        public bool supportsHDR { get; set; } public int msaaSampleCount { get; set; } public float renderScale { get; set; }
        public float shadowDistance { get; set; } public int shadowCascadeCount { get; set; }
        public override RenderPipeline CreatePipeline() => null;
    }
    public enum AntialiasingMode { None, FastApproximateAntialiasing, SubpixelMorphologicalAntiAliasing, TemporalAntiAliasing }
    public class UniversalAdditionalCameraData : MonoBehaviour { public bool renderPostProcessing { get; set; } public AntialiasingMode antialiasing { get; set; } public bool renderShadows { get; set; } }
    public enum TonemappingMode { None, Neutral, ACES }
    public class TonemappingModeParameter : VolumeParameter<TonemappingMode> { }
    public class Tonemapping : VolumeComponent { public TonemappingModeParameter mode = new TonemappingModeParameter(); }
    public class Bloom : VolumeComponent { public MinFloatParameter intensity = new MinFloatParameter(); public MinFloatParameter threshold = new MinFloatParameter(); }
    public class ColorAdjustments : VolumeComponent { public FloatParameter postExposure = new FloatParameter(); public ClampedFloatParameter contrast = new ClampedFloatParameter(); public ClampedFloatParameter saturation = new ClampedFloatParameter(); public ColorParameter colorFilter = new ColorParameter(); }
    public class Vignette : VolumeComponent { public ClampedFloatParameter intensity = new ClampedFloatParameter(); }
    public class WhiteBalance : VolumeComponent { public ClampedFloatParameter temperature = new ClampedFloatParameter(); public ClampedFloatParameter tint = new ClampedFloatParameter(); }
}
