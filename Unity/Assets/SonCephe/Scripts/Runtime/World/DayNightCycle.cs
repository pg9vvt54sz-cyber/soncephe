using SonCephe.Map;
using UnityEngine;

namespace SonCephe.World
{
    /// <summary>
    /// Dinamik gece-gündüz: güneş ve ay yörüngesi, gün doğumu/batımı renkleri, ortam ışığı, sis rengi, prosedürel gökyüzü
    /// pozlaması, yıldızlar, sokak lambaları (MapLightManager). Darkness 0 (öğle) .. 1 (gece yarısı).
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class DayNightCycle : MonoBehaviour
    {
        public static DayNightCycle Instance { get; private set; }

        [Range(0f, 24f)] public float hour = 17.5f;
        [Tooltip("Gerçek zamanlı bir tam gün (dakika)")] public float dayLengthMinutes = 24f;
        public bool running = true;
        public Light sun;
        public Light moon;
        public float sunIntensity = 1.4f, moonIntensity = 0.12f;
        public Gradient sunColor;
        public Gradient ambientColor;
        public Gradient fogColor;
        public ParticleSystem stars;
        [Tooltip("Kuzey ekseni etrafında güneş yörüngesi sapması")] public float orbitYaw = 35f;

        public float Darkness { get; private set; }
        public bool IsNight { get; private set; }
        public static event System.Action<bool> NightChanged;

        Material m_Sky;

        void Awake()
        {
            Instance = this;
            if (sun == null) sun = RenderSettings.sun;
            if (sun == null) foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { sun = l; break; }
            if (moon == null)
            {
                var go = new GameObject("Ay");
                go.transform.SetParent(transform, false);
                moon = go.AddComponent<Light>();
                moon.type = LightType.Directional;
                moon.color = new Color(0.55f, 0.65f, 0.9f);
                moon.shadows = LightShadows.Soft;
                moon.shadowStrength = 0.6f;
            }
            if (sunColor == null || sunColor.colorKeys.Length < 2) sunColor = DefaultSunColor();
            if (ambientColor == null || ambientColor.colorKeys.Length < 2) ambientColor = DefaultAmbient();
            if (fogColor == null || fogColor.colorKeys.Length < 2) fogColor = DefaultFog();
            if (RenderSettings.skybox != null) { m_Sky = new Material(RenderSettings.skybox); RenderSettings.skybox = m_Sky; }
            if (stars == null) stars = BuildStars();
            Apply(true);
        }

        Material m_YildizMat;
        void OnDestroy() { if (Instance == this) Instance = null; if (m_Sky != null) Destroy(m_Sky); if (m_YildizMat != null) Destroy(m_YildizMat); }

        float m_ApplyT; ParticleSystemRenderer m_StarsR;

        void Update()
        {
            if (running && dayLengthMinutes > 0.01f) hour = Mathf.Repeat(hour + Time.deltaTime * 24f / (dayLengthMinutes * 60f), 24f);
            // güneş saniyede derecenin küçük bir kesri kadar döner: mobilde ışık ve gökyüzü saniyede 5 kez yazılır (gölge titremesi de azalır)
            m_ApplyT -= Time.deltaTime;
            if (!Performance.PerfState.Mobile || m_ApplyT <= 0f) { m_ApplyT = 0.2f; Apply(false); }
            if (stars != null)
            {
                var cam = Camera.main;
                if (cam != null) stars.transform.position = cam.transform.position;
            }
        }

        /// <summary>Saat → güneş yüksekliği (-1..1). 6:00 doğuş, 12:00 tepe, 18:00 batış (saf).</summary>
        public static float SunElevation(float h) => Mathf.Sin((h - 6f) / 24f * Mathf.PI * 2f);

        /// <summary>Güneş yüksekliğinden karanlık (saf): ufkun 6° altında tam gece başlar.</summary>
        public static float DarknessFrom(float elevation) => Mathf.Clamp01(Mathf.InverseLerp(0.15f, -0.12f, elevation));

        void Apply(bool force)
        {
            float e = SunElevation(hour);
            float t = (e + 1f) * 0.5f; // 0 gece, 1 öğle
            Darkness = DarknessFrom(e);
            bool night = Darkness > 0.6f;
            if (night != IsNight || force)
            {
                IsNight = night;
                MapLightManager.SetNight(night);
                if (!force) NightChanged?.Invoke(night);
            }

            float angle = (hour - 6f) / 24f * 360f;
            Quaternion rot = Quaternion.Euler(0f, orbitYaw, 0f) * Quaternion.Euler(angle, 0f, 0f);
            if (sun != null)
            {
                sun.transform.rotation = rot;
                sun.color = sunColor.Evaluate(t);
                sun.intensity = sunIntensity * Mathf.Clamp01(e * 4f + 0.15f);
                sun.enabled = e > -0.08f;
            }
            if (moon != null)
            {
                moon.transform.rotation = rot * Quaternion.Euler(180f, 0f, 0f);
                moon.intensity = moonIntensity * Mathf.Clamp01(-e * 4f + 0.1f);
                moon.enabled = e < 0.08f;
            }
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientColor.Evaluate(t);
            RenderSettings.fogColor = fogColor.Evaluate(t);
            if (m_Sky != null)
            {
                if (m_Sky.HasProperty("_Exposure")) m_Sky.SetFloat("_Exposure", Mathf.Lerp(0.08f, 1.25f, Mathf.Clamp01(e * 2.5f + 0.35f)));
                if (m_Sky.HasProperty("_AtmosphereThickness")) m_Sky.SetFloat("_AtmosphereThickness", Mathf.Lerp(1.6f, 1f, Mathf.Clamp01(e * 3f)));
            }
            if (stars != null)
            {
                var main = stars.main;
                main.startColor = new Color(1f, 1f, 1f, Mathf.Clamp01((Darkness - 0.4f) * 1.8f));
                if (m_StarsR == null) m_StarsR = stars.GetComponent<ParticleSystemRenderer>();
                if (m_StarsR != null) m_StarsR.enabled = Darkness > 0.4f;
            }
        }

        ParticleSystem BuildStars()
        {
            var go = new GameObject("Yildizlar");
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.loop = true; main.startLifetime = 1e6f; main.startSpeed = 0f; main.maxParticles = 900;
            main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 3.2f);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var em = ps.emission; em.rateOverTime = 0f; em.SetBursts(new[] { new ParticleSystem.Burst(0f, 900) });
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Hemisphere; sh.radius = 900f; sh.radiusThickness = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            var golgelendirici = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (golgelendirici == null) golgelendirici = Shader.Find("Sprites/Default");
            r.sharedMaterial = m_YildizMat = new Material(golgelendirici);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            ps.Play();
            return ps;
        }

        static Gradient G(params (float t, Color c)[] keys)
        {
            var g = new Gradient();
            var ck = new GradientColorKey[keys.Length];
            for (int i = 0; i < keys.Length; i++) ck[i] = new GradientColorKey(keys[i].c, keys[i].t);
            g.SetKeys(ck, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return g;
        }
        static Gradient DefaultSunColor() => G((0.45f, new Color(0.9f, 0.35f, 0.15f)), (0.55f, new Color(1f, 0.62f, 0.35f)), (0.7f, new Color(1f, 0.9f, 0.78f)), (1f, new Color(1f, 0.97f, 0.92f)));
        static Gradient DefaultAmbient() => G((0f, new Color(0.04f, 0.05f, 0.09f)), (0.45f, new Color(0.18f, 0.14f, 0.16f)), (0.6f, new Color(0.42f, 0.36f, 0.32f)), (1f, new Color(0.55f, 0.57f, 0.6f)));
        static Gradient DefaultFog() => G((0f, new Color(0.03f, 0.04f, 0.07f)), (0.45f, new Color(0.35f, 0.22f, 0.18f)), (0.6f, new Color(0.62f, 0.5f, 0.42f)), (1f, new Color(0.62f, 0.66f, 0.7f)));
    }
}
