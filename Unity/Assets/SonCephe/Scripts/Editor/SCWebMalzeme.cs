using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.EditorTools
{
    /// <summary>URP Lit/Unlit yüzey ayarları (saydam, ekleme, kesme, iki yüz): Inspector'un yaptığını kodla, eksiksiz yazar.</summary>
    public static class SCWebMalzeme
    {
        /// <param name="kesme">0-1 arası alfa eşiği; eksi: kesme yok</param>
        /// <param name="cull">0 iki yüz, 1 ön yüz gizli, 2 arka yüz gizli</param>
        public static void Yuzey(Material m, bool saydam, bool ekle, float kesme, int cull)
        {
            m.SetFloat("_Cull", cull);
            m.doubleSidedGI = cull == 0;
            m.SetFloat("_Surface", saydam ? 1f : 0f);
            m.SetFloat("_Blend", ekle ? 2f : 0f);
            m.SetFloat("_AlphaClip", kesme >= 0f ? 1f : 0f);
            if (kesme >= 0f) { m.SetFloat("_Cutoff", kesme); m.EnableKeyword("_ALPHATEST_ON"); } else m.DisableKeyword("_ALPHATEST_ON");
            if (saydam)
            {
                m.SetOverrideTag("RenderType", "Transparent");
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)(ekle ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
                m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
                m.SetFloat("_DstBlendAlpha", (float)(ekle ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
                m.SetFloat("_ZWrite", 0f);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.SetShaderPassEnabled("ShadowCaster", false);
                m.SetShaderPassEnabled("DepthOnly", false);
                m.renderQueue = (int)RenderQueue.Transparent;
            }
            else
            {
                m.SetOverrideTag("RenderType", kesme >= 0f ? "TransparentCutout" : "Opaque");
                m.SetFloat("_SrcBlend", 1f); m.SetFloat("_DstBlend", 0f); m.SetFloat("_SrcBlendAlpha", 1f); m.SetFloat("_DstBlendAlpha", 0f);
                m.SetFloat("_ZWrite", 1f);
                m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = kesme >= 0f ? (int)RenderQueue.AlphaTest : (int)RenderQueue.Geometry;
            }
        }
    }
}
