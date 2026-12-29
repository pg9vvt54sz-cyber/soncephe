using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Combat
{
    public enum SurfaceKind { Concrete = 0, Metal = 1, Dirt = 2, Wood = 3, Flesh = 4, Glass = 5, Water = 6 }

    /// <summary>
    /// Savaş görselleri ve sesleri: mermi izi, namlu alevi, yüzeye göre çarpma efekti, mermi deliği (decal), çarpma sesi.
    /// Her şey havuzlanmıştır (çalışma sırasında bellek ayrılmaz). Sahnede yoksa ilk kullanımda kendini oluşturur.
    /// Malzemeler editör kurulumunda (SCCombatSetup) atanır; atanmazsa çalışma anında URP Particles/Unlit ile oluşturulur
    /// (mobil derlemede shader'ın dahil olması için malzemelerin atanması önerilir).
    /// </summary>
    public class CombatEffects : MonoBehaviour
    {
        static CombatEffects s_Instance;
        public static CombatEffects Instance
        {
            get
            {
                if (s_Instance != null) return s_Instance;
                s_Instance = FindFirstObjectByType<CombatEffects>();
                if (s_Instance == null) s_Instance = new GameObject("SavasEfektleri").AddComponent<CombatEffects>();
                return s_Instance;
            }
        }
        public static bool Exists => s_Instance != null;

        [Header("Malzemeler (boşsa çalışma anında oluşturulur)")]
        public Material tracerMaterial;
        public Material particleMaterial;
        public Material decalMaterial;

        [Header("Havuz boyutları")]
        public int tracerCount = 24;
        public int decalCount = 64;
        public int flashLightCount = 4;
        public int audioCount = 8;

        [Header("Mermi izi")]
        public float tracerSpeed = 650f;
        public float tracerLength = 7f;
        public float tracerWidth = 0.025f;
        public Color tracerColor = new Color(1f, 0.82f, 0.45f, 0.9f);

        [Header("Mermi deliği")]
        public float decalSize = 0.11f;

        [Header("Sesler (ZIP'te ses yok: boş kalabilir)")]
        public AudioClip[] impactConcrete, impactMetal, impactDirt, impactWood, impactFlesh, impactGlass, impactWater;

        // ---------------------------------------------------------------- havuz durumları
        struct TracerState { public LineRenderer lr; public Vector3 from, dir; public float dist, traveled; public bool active; }
        TracerState[] m_Tracers;
        int m_TracerNext;

        Transform[] m_Decals;
        int m_DecalNext;
        Light[] m_Flash;
        float[] m_FlashOff;
        int m_FlashNext;
        AudioSource[] m_Audio;
        int m_AudioNext;
        ParticleSystem[] m_Impact;          // SurfaceKind başına
        ParticleSystem m_MuzzlePs;
        bool m_Built;

        struct SurfaceInfo { public SurfaceKind kind; public bool moving; }
        const int SurfaceCacheMax = 2048;   // akışla gelip giden harita hücrelerinin çarpıştırıcıları sonsuza dek birikmesin
        static readonly Dictionary<int, SurfaceInfo> s_SurfaceCache = new Dictionary<int, SurfaceInfo>(256);
        Mesh m_Quad;

        void Awake()
        {
            if (s_Instance != null && s_Instance != this) { Destroy(gameObject); return; }
            s_Instance = this;
            Build();
        }

        void OnDestroy()
        {
            if (s_Instance == this) s_Instance = null;
            foreach (var o in m_Uretilen) if (o != null) Destroy(o);   // sahneyle birlikte silinmeyen kodla üretilmiş doku/malzeme/ağ
            m_Uretilen.Clear();
        }

        readonly List<Object> m_Uretilen = new List<Object>();
        T Uretilen<T>(T o) where T : Object { m_Uretilen.Add(o); return o; }

        // ---------------------------------------------------------------- kurulum
        /// <summary>URP Particles/Unlit saydam (ya da toplamalı) malzeme.</summary>
        public static Material MakeMat(Texture2D tex, bool additive, Color c)
        {
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            var m = new Material(sh) { name = additive ? "SC_Efekt_Toplamali" : "SC_Efekt" };
            m.SetColor("_BaseColor", c);
            m.SetColor("_Color", c);
            m.SetTexture("_BaseMap", tex);
            m.mainTexture = tex;
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", additive ? 2f : 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            return m;
        }

        /// <summary>
        /// Yumuşak nokta (parçacık) veya mermi deliği dokusu üretir. okunabilir: CPU'daki piksel kopyası korunur; editör kurulumu
        /// PNG'ye çevireceği için ister. Oyunda kopya silinir (yalnız GPU belleği kullanılır).
        /// </summary>
        public static Texture2D SoftDot(bool hole, bool okunabilir = false)
        {
            const int N = 64;
            var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { name = hole ? "SC_MermiDeligi" : "SC_YumusakNokta", wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(N * 0.5f, N * 0.5f)) / (N * 0.5f);
                    float a = Mathf.Clamp01(1f - d);
                    if (hole)
                    {
                        // koyu merkez + düzensiz kenar
                        float ring = Mathf.Clamp01(1f - Mathf.Abs(d - 0.55f) * 3f) * (0.5f + 0.5f * Mathf.PerlinNoise(x * 0.35f, y * 0.35f));
                        float core = d < 0.28f ? 1f : 0f;
                        byte v = (byte)(core > 0f ? 12 : 55);
                        px[y * N + x] = new Color32(v, v, v, (byte)(255 * Mathf.Clamp01(core + ring * 0.75f)));
                    }
                    else px[y * N + x] = new Color32(255, 255, 255, (byte)(255 * a * a));
                }
            t.SetPixels32(px);
            t.Apply(false, !okunabilir);
            return t;
        }

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            // doku yalnız malzemesi atanmamışsa üretilir (kurulum malzemeleri diskten bağlar)
            if (tracerMaterial == null || particleMaterial == null)
            {
                var dot = Uretilen(SoftDot(false));
                if (tracerMaterial == null) tracerMaterial = Uretilen(MakeMat(dot, true, Color.white));
                if (particleMaterial == null) particleMaterial = Uretilen(MakeMat(dot, false, Color.white));
            }
            if (decalMaterial == null) decalMaterial = Uretilen(MakeMat(Uretilen(SoftDot(true)), false, Color.white));

            // mermi izleri
            m_Tracers = new TracerState[tracerCount];
            for (int i = 0; i < tracerCount; i++)
            {
                var go = new GameObject("Iz_" + i);
                go.transform.SetParent(transform, false);
                var lr = go.AddComponent<LineRenderer>();
                lr.sharedMaterial = tracerMaterial;
                lr.positionCount = 2;
                lr.useWorldSpace = true;
                lr.startWidth = tracerWidth * 0.4f; lr.endWidth = tracerWidth;
                lr.startColor = new Color(tracerColor.r, tracerColor.g, tracerColor.b, 0f); lr.endColor = tracerColor;
                lr.shadowCastingMode = ShadowCastingMode.Off; lr.receiveShadows = false;
                lr.enabled = false;
                m_Tracers[i].lr = lr;
            }

            // mermi delikleri (tek quad ağı paylaşılır)
            var quad = m_Quad = Uretilen(new Mesh { name = "SC_DecalQuad" });
            quad.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f) };
            quad.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
            quad.triangles = new[] { 0, 2, 1, 2, 3, 1 };
            quad.RecalculateNormals(); quad.RecalculateBounds();
            m_Decals = new Transform[decalCount];
            for (int i = 0; i < decalCount; i++)
            {
                m_Decals[i] = MakeDecal(i);
            }

            // namlu ışıkları
            m_Flash = new Light[flashLightCount];
            m_FlashOff = new float[flashLightCount];
            for (int i = 0; i < flashLightCount; i++)
            {
                var go = new GameObject("NamluIsigi_" + i);
                go.transform.SetParent(transform, false);
                var l = go.AddComponent<Light>();
                l.type = LightType.Point; l.range = 6f; l.intensity = 3f; l.color = new Color(1f, 0.72f, 0.35f);
                l.shadows = LightShadows.None;
                l.enabled = false;
                m_Flash[i] = l;
            }

            // ses kaynakları
            m_Audio = new AudioSource[audioCount];
            for (int i = 0; i < audioCount; i++)
            {
                var go = new GameObject("CarpmaSesi_" + i);
                go.transform.SetParent(transform, false);
                var a = go.AddComponent<AudioSource>();
                a.playOnAwake = false; a.spatialBlend = 1f; a.minDistance = 2f; a.maxDistance = 60f; a.rolloffMode = AudioRolloffMode.Linear;
                m_Audio[i] = a;
            }

            // çarpma partikülleri (yüzey türü başına bir sistem, Emit ile kullanılır)
            m_Impact = new ParticleSystem[7];
            m_Impact[(int)SurfaceKind.Concrete] = MakePs("Carpma_Beton", new Color(0.62f, 0.6f, 0.56f, 0.8f), 0.08f, 0.22f, 2.2f, 0.6f, 0.5f);
            m_Impact[(int)SurfaceKind.Metal] = MakePs("Carpma_Metal", new Color(1f, 0.75f, 0.35f, 1f), 0.02f, 0.04f, 6f, 0.25f, 1f, true);
            m_Impact[(int)SurfaceKind.Dirt] = MakePs("Carpma_Toprak", new Color(0.36f, 0.29f, 0.2f, 0.85f), 0.07f, 0.2f, 2.8f, 0.7f, 1f);
            m_Impact[(int)SurfaceKind.Wood] = MakePs("Carpma_Ahsap", new Color(0.55f, 0.4f, 0.24f, 0.9f), 0.03f, 0.07f, 3.2f, 0.5f, 1f);
            m_Impact[(int)SurfaceKind.Flesh] = MakePs("Carpma_Kan", new Color(0.45f, 0.02f, 0.02f, 0.9f), 0.04f, 0.12f, 1.8f, 0.4f, 1f);
            m_Impact[(int)SurfaceKind.Glass] = MakePs("Carpma_Cam", new Color(0.8f, 0.9f, 0.95f, 0.8f), 0.015f, 0.035f, 3.5f, 0.6f, 1f);
            m_Impact[(int)SurfaceKind.Water] = MakePs("Carpma_Su", new Color(0.75f, 0.82f, 0.85f, 0.7f), 0.05f, 0.14f, 3.5f, 0.6f, 1f);
            m_MuzzlePs = MakePs("NamluAlevi", new Color(1f, 0.7f, 0.3f, 1f), 0.12f, 0.26f, 0.6f, 0.05f, 0f, true);
        }

        Transform MakeDecal(int i)
        {
            var go = new GameObject("Delik_" + i);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = m_Quad;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = decalMaterial;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            go.SetActive(false);
            return go.transform;
        }

        ParticleSystem MakePs(string n, Color c, float sizeMin, float sizeMax, float speed, float life, float gravity, bool additive = false)
        {
            var go = new GameObject(n);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = true;          // yayım kapalı; sistem sürekli oynar, Emit ile parçacık eklenir
            main.startColor = c;
            main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startSpeed = speed;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 256;
            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = additive ? tracerMaterial : particleMaterial;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            ps.Play();
            return ps;
        }

        // ---------------------------------------------------------------- yüzey sınıflandırma
        static bool Has(string s, string k) => s.IndexOf(k, System.StringComparison.OrdinalIgnoreCase) >= 0;

        public static SurfaceKind ClassifyName(string n)
        {
            if (string.IsNullOrEmpty(n)) return SurfaceKind.Concrete;
            if (Has(n, "nehir") || n == "Su" || n.StartsWith("Su_", System.StringComparison.Ordinal) && !Has(n, "kule")) return SurfaceKind.Water;
            if (Has(n, "cam") && !Has(n, "camera")) return SurfaceKind.Glass;
            if (Has(n, "metal") || Has(n, "pasli") || Has(n, "konteyner") || Has(n, "varil") || Has(n, "oluklu") || Has(n, "araba") ||
                Has(n, "otobus") || Has(n, "kamyon") || Has(n, "tank") || Has(n, "ucak") || Has(n, "helikopter") || Has(n, "demir") ||
                Has(n, "celik") || Has(n, "kule")) return SurfaceKind.Metal;
            if (Has(n, "ahsap") || Has(n, "kasa") || Has(n, "palet") || Has(n, "tahta") || Has(n, "parke") || Has(n, "mobilya")) return SurfaceKind.Wood;
            if (Has(n, "cim") || Has(n, "toprak") || Has(n, "orman") || Has(n, "arazi") || Has(n, "yaprak") || Has(n, "agac") ||
                Has(n, "kum") || Has(n, "cali")) return SurfaceKind.Dirt;
            return SurfaceKind.Concrete;
        }

        public static SurfaceKind Classify(Collider c) => Info(c).kind;

        static SurfaceInfo Info(Collider c)
        {
            if (c == null) return default;
            int id = c.GetInstanceID();
            if (s_SurfaceCache.TryGetValue(id, out var info)) return info;
            SurfaceKind k;
            if (c.GetComponent<Hitbox>() != null || c.GetComponentInParent<CharacterHealth>() != null) k = SurfaceKind.Flesh;
            else if (c is TerrainCollider) k = SurfaceKind.Dirt;
            else
            {
                string n = c.sharedMaterial != null ? c.sharedMaterial.name : null;
                if (string.IsNullOrEmpty(n))
                {
                    // harita prefablarında collider ayrı bir alt nesnededir: kardeş görsel ağın malzemesine bak
                    var r = c.GetComponent<Renderer>();
                    if (r == null && c.transform.parent != null) r = c.transform.parent.GetComponentInChildren<Renderer>();
                    n = r != null && r.sharedMaterial != null ? r.sharedMaterial.name : c.transform.root.name;
                }
                k = ClassifyName(n);
                if (k == SurfaceKind.Concrete) k = ClassifyName(c.transform.root.name) == SurfaceKind.Metal ? SurfaceKind.Metal : k;
            }
            // hareketli yüzey: araç/atılan nesne (Rigidbody) ya da kapı; mermi deliği onunla birlikte taşınır
            info = new SurfaceInfo { kind = k, moving = k != SurfaceKind.Flesh && (c.attachedRigidbody != null || c.GetComponentInParent<Map.MapDoor>() != null) };
            if (s_SurfaceCache.Count >= SurfaceCacheMax) s_SurfaceCache.Clear();
            s_SurfaceCache[id] = info;
            return info;
        }

        // ---------------------------------------------------------------- genel API
        public void Tracer(Vector3 from, Vector3 to)
        {
            Vector3 d = to - from;
            float dist = d.magnitude;
            if (dist < 2f) return;
            ref var t = ref m_Tracers[m_TracerNext];
            m_TracerNext = (m_TracerNext + 1) % m_Tracers.Length;
            t.from = from; t.dir = d / dist; t.dist = dist; t.traveled = 0f; t.active = true;
            t.lr.enabled = true;
            t.lr.SetPosition(0, from); t.lr.SetPosition(1, from);
        }

        public void MuzzleFlash(Vector3 pos, Vector3 forward)
        {
            var l = m_Flash[m_FlashNext];
            m_FlashOff[m_FlashNext] = Time.time + 0.045f;
            m_FlashNext = (m_FlashNext + 1) % m_Flash.Length;
            l.transform.position = pos + forward * 0.05f;
            l.intensity = Random.Range(2.2f, 3.4f);
            l.enabled = true;
            var ep = new ParticleSystem.EmitParams { position = pos + forward * 0.04f, applyShapeToPosition = false };
            for (int i = 0; i < 3; i++)
            {
                ep.velocity = forward * Random.Range(0.5f, 2f) + Random.insideUnitSphere * 0.3f;
                ep.startSize = Random.Range(0.1f, 0.24f);
                m_MuzzlePs.Emit(ep, 1);
            }
        }

        public void Impact(Vector3 point, Vector3 normal, Collider hitCollider, SurfaceKind kind)
        {
            var ps = m_Impact[(int)kind];
            int count = kind == SurfaceKind.Metal ? 10 : kind == SurfaceKind.Flesh ? 6 : 8;
            count = Mathf.Max(2, Mathf.RoundToInt(count * Performance.PerfState.Particles));
            var ep = new ParticleSystem.EmitParams { position = point + normal * 0.02f, applyShapeToPosition = false };
            var main = ps.main;
            float speed = main.startSpeed.constant;
            for (int i = 0; i < count; i++)
            {
                Vector3 v = (normal + Random.insideUnitSphere * 0.65f).normalized * speed * Random.Range(0.4f, 1f);
                ep.velocity = v;
                ps.Emit(ep, 1);
            }
            if (kind != SurfaceKind.Flesh && kind != SurfaceKind.Water && kind != SurfaceKind.Dirt) PlaceDecal(point, normal, hitCollider);
            PlayImpactSound(point, kind);
        }

        void PlaceDecal(Vector3 point, Vector3 normal, Collider c)
        {
            var t = m_Decals[m_DecalNext];
            if (t == null) t = m_Decals[m_DecalNext] = MakeDecal(m_DecalNext);   // bağlı olduğu araç/kapı yok edilmiş
            m_DecalNext = (m_DecalNext + 1) % m_Decals.Length;
            t.gameObject.SetActive(true);
            // yalnızca hareketli nesnelere (kapı, araç) bağla. Önceki isStatic denetimi derlenmiş oyunda her zaman false olduğundan
            // bütün delikler harita hücrelerinin çocuğu oluyor, hücre boşalınca havuz nesneleri yok oluyordu.
            Transform parent = transform;
            if (Info(c).moving)
            {
                var ls = c.transform.lossyScale;
                if (Mathf.Abs(ls.x - ls.y) < 0.01f && Mathf.Abs(ls.y - ls.z) < 0.01f) parent = c.transform;
            }
            t.SetParent(parent, true);
            t.SetPositionAndRotation(point + normal * 0.008f, Quaternion.LookRotation(-normal) * Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
            float s = decalSize * Random.Range(0.8f, 1.2f);
            var pls = parent.lossyScale;
            t.localScale = new Vector3(s / Mathf.Max(0.0001f, pls.x), s / Mathf.Max(0.0001f, pls.y), s / Mathf.Max(0.0001f, pls.z));
        }

        void PlayImpactSound(Vector3 point, SurfaceKind kind)
        {
            AudioClip[] set;
            switch (kind)
            {
                case SurfaceKind.Metal: set = impactMetal; break;
                case SurfaceKind.Dirt: set = impactDirt; break;
                case SurfaceKind.Wood: set = impactWood; break;
                case SurfaceKind.Flesh: set = impactFlesh; break;
                case SurfaceKind.Glass: set = impactGlass; break;
                case SurfaceKind.Water: set = impactWater; break;
                default: set = impactConcrete; break;
            }
            if (set == null || set.Length == 0) return;
            var clip = set[Random.Range(0, set.Length)];
            if (clip == null) return;
            var a = m_Audio[m_AudioNext];
            m_AudioNext = (m_AudioNext + 1) % m_Audio.Length;
            a.transform.position = point;
            a.pitch = Random.Range(0.92f, 1.08f);
            a.PlayOneShot(clip);
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < m_Tracers.Length; i++)
            {
                ref var t = ref m_Tracers[i];
                if (!t.active) continue;
                t.traveled += tracerSpeed * dt;
                float head = Mathf.Min(t.traveled, t.dist);
                float tail = Mathf.Max(0f, head - tracerLength);
                t.lr.SetPosition(0, t.from + t.dir * tail);
                t.lr.SetPosition(1, t.from + t.dir * head);
                if (tail >= t.dist - 0.01f || t.traveled > t.dist + tracerLength) { t.active = false; t.lr.enabled = false; }
            }
            float now = Time.time;
            for (int i = 0; i < m_Flash.Length; i++)
                if (m_Flash[i].enabled && now >= m_FlashOff[i]) m_Flash[i].enabled = false;
        }
    }
}
