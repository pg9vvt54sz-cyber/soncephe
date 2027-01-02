using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Performance
{
    /// <summary>
    /// Mobilde seçili grafik seviyesini (PerformanceProfile satırı) ve geçici kalite basamağını Unity'ye uygular.
    /// MonoBehaviour değildir; MobilePerformanceManager sürer. Kayıtlı tercih (GraphicsManager) burada hiç değiştirilmez.
    /// Pahalı ayarlar (çimen yoğunluğu, doku sınırı, gölge haritası boyutu, HDR) yalnızca seviye değişince ya da sahne açılınca yazılır.
    /// </summary>
    public sealed class AdaptiveQualityManager
    {
        struct TerrainBase { public Terrain t; public float density, detail, tree, billboard, pixelError; public int fullLod; }

        public readonly QualityGovernor Governor = new QualityGovernor();
        readonly List<TerrainBase> m_Terrains = new List<TerrainBase>(2);
        PerformanceProfile m_Profile;
        QualityRow m_Base = QualityRow.Defaults()[2], m_Now;

        public int Level { get; private set; } = 2;
        public QualityRow Base => m_Base;
        public QualityRow Now => m_Now ?? m_Base;

        /// <summary>Grafik seviyesi uygulanır (açılış, menü değişikliği). chosen: oyuncu elle seçti.</summary>
        public void SetLevel(PerformanceProfile p, int level, bool chosen)
        {
            m_Profile = p; Level = level; m_Base = p.Row(level);
            var s = p.quality; if (chosen) s.maxDrop = Mathf.Min(s.maxDrop, p.maxDropWhenChosen);
            Governor.settings = s; Governor.Reset();
            m_Now = m_Base;

            QualitySettings.vSyncCount = 0;
            QualitySettings.streamingMipmapsActive = true;
            QualitySettings.streamingMipmapsMaxLevelReduction = 2;
            // Akıcı'yı belleği yeten telefonda seçen oyuncu dokuları bulanık görmez: yarım boy yalnız 4 GB'ın altında. Belleği doku akışının bütçesi (textureBudgetMb) sınırlar.
            int mip = level == 1 && SystemInfo.systemMemorySize >= 3600 ? 0 : m_Base.textureMipLimit; if (UnityApi.TextureMipLimit != mip) UnityApi.TextureMipLimit = mip;
            QualitySettings.anisotropicFiltering = m_Base.anisotropic <= 0 ? AnisotropicFiltering.Disable : m_Base.anisotropic == 1 ? AnisotropicFiltering.Enable : AnisotropicFiltering.ForceEnable;
            QualitySettings.skinWeights = m_Base.skinBones >= 4 ? SkinWeights.FourBones : SkinWeights.TwoBones;
            QualitySettings.maximumLODLevel = m_Base.maximumLodLevel;
            UrpAccess.SetHdr(true);   // ton eşleme (web gece.js) bütün düzeylerde HDR tampon ister; satırdaki hdr yalnız görünümü seçer
            UrpAccess.SetShadowResolution(m_Base.shadowResolution);
            // doku yükleme ana iş parçacığını kare başına en çok bu kadar meşgul eder
            QualitySettings.asyncUploadTimeSlice = 2;
            QualitySettings.asyncUploadBufferSize = 16;
            QualitySettings.asyncUploadPersistentBuffer = true;
            ApplyLight();
            ApplyScene();
            Web.Performans.RenkYonetici.DuzeyDegisti(level, m_Base.hdr);
        }

        /// <summary>Kalite basamağı değişince: yalnızca ucuz ayarlar.</summary>
        public void ApplyDrop()
        {
            m_Now = Governor.Drop > 0 ? m_Base.Reduced(Governor.Drop) : m_Base;
            ApplyLight();
            ApplyTerrain(false);
            UrpAccess.SetCameraAa(Camera.main, m_Now.fxaa);
            UrpAccess.SetBloom(m_Now.bloom);
        }

        void ApplyLight()
        {
            var r = Now;
            QualitySettings.shadowDistance = r.shadowDistance;
            UrpAccess.SetShadowDistance(r.shadowDistance);
            UrpAccess.SetShadowCascades(r.shadowCascades);
            UrpAccess.SetMsaa(r.msaa);
            UrpAccess.SetAdditionalLights(r.additionalLights);
            QualitySettings.softParticles = r.softParticles;
            QualitySettings.realtimeReflectionProbes = r.reflections;
            QualitySettings.lodBias = LodPolicy.ScopedBias(r.lodBias, PerfState.Zoom);
            PerfState.Particles = Mathf.Clamp01(r.particles);
            PerfState.MinimapHz = r.minimapHz;
            PerfState.MinimapTexture = m_Profile != null && Level <= m_Profile.minimapTextureUpToLevel;
            PerfState.CharNear = r.charNear; PerfState.CharMid = r.charMid; PerfState.CharFar = r.charFar;
            PerfState.SkinBones = r.skinBones;
        }

        /// <summary>Yeni (tekil) sahne açılınca ve seviye değişince: arazi, oyun kamerası, son işleme.</summary>
        public void ApplyScene()
        {
            ApplyTerrain(true);
            UrpAccess.SetCameraAa(Camera.main, Now.fxaa);
            UrpAccess.SetBloom(Now.bloom);
        }

        void ApplyTerrain(bool density)
        {
            for (int i = m_Terrains.Count - 1; i >= 0; i--) if (m_Terrains[i].t == null) m_Terrains.RemoveAt(i);
            if (density)
                foreach (var t in Terrain.activeTerrains)
                {
                    bool known = false;
                    for (int i = 0; i < m_Terrains.Count && !known; i++) known = m_Terrains[i].t == t;
                    if (!known) m_Terrains.Add(new TerrainBase
                    {
                        t = t, density = t.detailObjectDensity, detail = t.detailObjectDistance, tree = t.treeDistance,
                        billboard = t.treeBillboardDistance, pixelError = t.heightmapPixelError, fullLod = t.treeMaximumFullLODCount,
                    });
                }
            var r = Now;
            for (int i = 0; i < m_Terrains.Count; i++)
            {
                var b = m_Terrains[i];
                float dens = b.density * m_Base.grassDensity;
                if (density && Mathf.Abs(b.t.detailObjectDensity - dens) > 0.001f) b.t.detailObjectDensity = dens;   // bütün çimen parçaları yeniden kurulur: yalnız seviye/sahne değişince
                b.t.detailObjectDistance = b.detail * r.grassDistance;
                b.t.treeDistance = b.tree * r.treeDistance;
                b.t.treeBillboardDistance = b.billboard * Mathf.Lerp(0.6f, 1f, r.treeDistance);
                b.t.treeMaximumFullLODCount = Mathf.RoundToInt(b.fullLod * Mathf.Lerp(0.4f, 1f, r.treeDistance));
                b.t.heightmapPixelError = b.pixelError * r.terrainPixelError;
            }
        }
    }
}
