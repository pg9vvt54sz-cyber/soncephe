using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Vurulunca ya da yakına bomba düşünce oyun görüntüsünü bulanıklaştıran URP geçişi (web/bulanik133.js). Yalnız bulanıkken kameraya eklenir: boş karede maliyeti yoktur, çizim ayarı dosyasına dokunmaz.
    /// </summary>
    public sealed class BulaniklikGecisi : ScriptableRenderPass
    {
        const string ADRES = "Efekt/Bulaniklik"; static readonly int Adim = Shader.PropertyToID("_Adim"), Buyutme = Shader.PropertyToID("_Buyutme");
        readonly BulaniklikMotoru _b; readonly Camera _k; Material _m; bool _bitti;

        BulaniklikGecisi(BulaniklikMotoru b, Camera k) { _b = b; _k = k; renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing; requiresIntermediateTexture = true; }
        /// <summary>Kameraya bağlar; Kapat() ile çözülür.</summary>
        public static async Task<BulaniklikGecisi> Olustur(BulaniklikMotoru b, Camera k)
        {
            var g = new BulaniklikGecisi(b, k); var m = await Icerik.Al<Material>(ADRES); if (m == null) return null; if (g._bitti) { Icerik.Birak<Material>(ADRES); return null; } g._m = new Material(m) { hideFlags = HideFlags.HideAndDontSave }; Icerik.Birak<Material>(ADRES); RenderPipelineManager.beginCameraRendering += g.Kamera; return g;
        }
        public void Kapat() { _bitti = true; RenderPipelineManager.beginCameraRendering -= Kamera; if (_m != null) Object.Destroy(_m); _m = null; }
        void Kamera(ScriptableRenderContext c, Camera k) { if (k != _k || _m == null || !(_b.Yaricap > .05)) return; var d = k.GetUniversalAdditionalCameraData(); if (d != null && d.scriptableRenderer != null) d.scriptableRenderer.EnqueuePass(this); }

        public override void RecordRenderGraph(RenderGraph g, ContextContainer cerceve)
        {
            var r = cerceve.Get<UniversalResourceData>(); if (_m == null || r.isActiveTargetBackBuffer) return; var kaynak = r.activeColorTexture; if (!kaynak.IsValid()) return; var d = g.GetTextureDesc(kaynak); d.depthBufferBits = DepthBits.None; d.msaaSamples = MSAASamples.None; d.clearBuffer = false; d.filterMode = FilterMode.Bilinear; d.useMipMap = false;
            int en = Mathf.Max(8, _k.pixelWidth), boy = Mathf.Max(8, _k.pixelHeight); d.sizeMode = TextureSizeMode.Explicit; d.width = Mathf.Max(8, en / 3); d.height = Mathf.Max(8, boy / 3); d.name = "SC_BulanikA"; var a = g.CreateTexture(d); d.name = "SC_BulanikB"; var b = g.CreateTexture(d);
            // yarıçap web'de 420 satırlık görüntünün noktasıdır; örnekler yarım sigma aralıklı
            float s = (float)_b.Yaricap / 420f * .5f; _m.SetVector(Adim, new Vector4(s * boy / en, s, 0f, 0f)); _m.SetFloat(Buyutme, (float)_b.Buyutme);
            g.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(kaynak, a, _m, 0), "SC Bulanık yatay"); g.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(a, b, _m, 1), "SC Bulanık dikey"); g.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(b, kaynak, _m, 2), "SC Bulanık geri");
        }
    }
}
