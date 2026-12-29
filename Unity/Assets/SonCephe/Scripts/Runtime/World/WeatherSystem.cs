using UnityEngine;

namespace SonCephe.World
{
    public enum WeatherKind { Acik = 0, Bulutlu = 1, Yagmur = 2, Sis = 3, Firtina = 4 }

    /// <summary>
    /// Hava durumu: açık, bulutlu, yağmur, sis, fırtına. Kameranın etrafında yağmur parçacıkları, sis yoğunluğu,
    /// rüzgâr (WindZone: ağaçlar ve çimenler sallanır), ıslaklık değeri (_SC_Islaklik genel shader değişkeni).
    /// Geçişler yumuşak; durumlar rastgele süreyle değişir.
    /// </summary>
    public class WeatherSystem : MonoBehaviour
    {
        public static WeatherSystem Instance { get; private set; }
        public WeatherKind current = WeatherKind.Acik;
        public bool randomize = true;
        public Vector2 durationMinutes = new Vector2(4f, 9f);
        public float transitionSeconds = 25f;
        public float baseFogDensity = 0.0025f;

        public WindZone wind;
        public ParticleSystem rain;
        public float Rain01 { get; private set; }
        public float Fog01 { get; private set; }
        public float Wind01 { get; private set; }
        public float Wetness01 { get; private set; }
        public static readonly int WetnessId = Shader.PropertyToID("_SC_Islaklik");

        float m_Timer;

        public struct Targets { public float rain, fog, wind; }

        /// <summary>Durum → hedef değerler (saf).</summary>
        public static Targets For(WeatherKind k)
        {
            switch (k)
            {
                case WeatherKind.Bulutlu: return new Targets { rain = 0f, fog = 0.25f, wind = 0.45f };
                case WeatherKind.Yagmur: return new Targets { rain = 0.65f, fog = 0.45f, wind = 0.55f };
                case WeatherKind.Sis: return new Targets { rain = 0f, fog = 1f, wind = 0.1f };
                case WeatherKind.Firtina: return new Targets { rain = 1f, fog = 0.6f, wind = 1f };
                default: return new Targets { rain = 0f, fog = 0.1f, wind = 0.25f };
            }
        }

        void Awake()
        {
            Instance = this;
            if (wind == null)
            {
                wind = FindFirstObjectByType<WindZone>();
                if (wind == null) { var go = new GameObject("Ruzgar"); go.transform.SetParent(transform, false); wind = go.AddComponent<WindZone>(); }
                wind.mode = WindZoneMode.Directional;
            }
            if (rain == null) rain = BuildRain();
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            m_Timer = Random.Range(durationMinutes.x, durationMinutes.y) * 60f;
        }

        Material m_YagmurMat;
        void OnDestroy() { if (Instance == this) Instance = null; if (m_YagmurMat != null) Destroy(m_YagmurMat); }

        public void Set(WeatherKind k) { current = k; m_Timer = Random.Range(durationMinutes.x, durationMinutes.y) * 60f; }

        void Update()
        {
            if (randomize && (m_Timer -= Time.deltaTime) <= 0f)
            {
                // yağmurlu günler daha az sıklıkta
                float r = Random.value;
                Set(r < 0.4f ? WeatherKind.Acik : r < 0.65f ? WeatherKind.Bulutlu : r < 0.82f ? WeatherKind.Yagmur : r < 0.93f ? WeatherKind.Sis : WeatherKind.Firtina);
            }
            var t = For(current);
            float k = Time.deltaTime / Mathf.Max(0.1f, transitionSeconds);
            Rain01 = Mathf.MoveTowards(Rain01, t.rain, k);
            Fog01 = Mathf.MoveTowards(Fog01, t.fog, k);
            Wind01 = Mathf.MoveTowards(Wind01, t.wind, k);
            Wetness01 = Mathf.MoveTowards(Wetness01, Rain01 > 0.05f ? 1f : 0f, Time.deltaTime / (Rain01 > 0.05f ? 60f : 240f));

            RenderSettings.fogDensity = baseFogDensity * (1f + Fog01 * 7f);
            Shader.SetGlobalFloat(WetnessId, Wetness01);
            if (wind != null) { wind.windMain = 0.2f + Wind01 * 1.6f; wind.windTurbulence = 0.2f + Wind01 * 1.2f; wind.windPulseMagnitude = 0.5f + Wind01; }
            if (rain != null)
            {
                var cam = Camera.main;
                if (cam != null) rain.transform.position = cam.transform.position + Vector3.up * 12f;
                var em = rain.emission; em.rateOverTime = Rain01 * 2800f * Mathf.Lerp(0.3f, 1f, Performance.PerfState.Particles);   // her damla çarpışma ışını atar: sayı grafik seviyesine uyar
                var main = rain.main; main.startSpeed = 22f + Wind01 * 6f;
                if (Rain01 > 0.01f && !rain.isPlaying) rain.Play();
                else if (Rain01 <= 0.01f && rain.isPlaying) rain.Stop();
            }
        }

        ParticleSystem BuildRain()
        {
            var go = new GameObject("Yagmur");
            go.transform.SetParent(transform, false);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 1.1f; main.startSpeed = 22f; main.maxParticles = 4000;
            main.startSize3D = true; main.startSizeX = 0.02f; main.startSizeY = 0.55f; main.startSizeZ = 0.02f;
            main.startColor = new Color(0.75f, 0.8f, 0.88f, 0.45f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(40f, 40f, 1f);
            var col = ps.collision; col.enabled = true; col.type = ParticleSystemCollisionType.World; col.quality = ParticleSystemCollisionQuality.Low;
            col.lifetimeLoss = 1f; col.collidesWith = Core.SCLayers.EnvironmentMask;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = 0.03f; r.lengthScale = 1f;
            var golgelendirici = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (golgelendirici == null) golgelendirici = Shader.Find("Sprites/Default");
            r.sharedMaterial = m_YagmurMat = new Material(golgelendirici);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            ps.Stop();
            return ps;
        }
    }
}
