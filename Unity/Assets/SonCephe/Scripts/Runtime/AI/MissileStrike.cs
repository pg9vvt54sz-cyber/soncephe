using SonCephe.Combat;
using UnityEngine;

namespace SonCephe.AI
{
    /// <summary>
    /// Kurgusal füze saldırısı: hedef bölgede 5 sn kırmızı uyarı halkası ve ekran uyarısı, ardından gökten düşen füze ve
    /// alan hasarı (merkezde 95, kenarda azalır; duvar arkasındakiler korunur). Dengeli: bot başına 75-120 sn bekleme.
    /// </summary>
    public class MissileStrike : MonoBehaviour
    {
        public const float WarningTime = 5f, Radius = 9f, MaxDamage = 95f;
        public static event System.Action<Vector3, float> Warned;   // HUD: konum, kalan süre
        public static string ActiveWarning { get; private set; }
        static int s_Active;
        static Material s_TrailMat;

        Vector3 m_Target; GameObject m_Owner; float m_T; Transform m_Ring, m_Missile; Material m_RingMat; bool m_Done;

        public static MissileStrike Launch(Vector3 target, GameObject owner)
        {
            // zemine oturt
            if (Physics.Raycast(target + Vector3.up * 60f, Vector3.down, out var g, 200f, Core.SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore))
                target = g.point;
            var go = new GameObject("FuzeSaldirisi");
            var m = go.AddComponent<MissileStrike>();
            m.m_Target = target; m.m_Owner = owner;
            Warned?.Invoke(target, WarningTime);
            return m;
        }

        void Start()
        {
            s_Active++;
            ActiveWarning = "FÜZE SALDIRISI! Kırmızı alandan uzaklaşın";
            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(ring.GetComponent<Collider>());
            ring.name = "Uyari";
            m_Ring = ring.transform;
            m_Ring.position = m_Target + Vector3.up * 0.05f;
            m_Ring.localScale = new Vector3(Radius * 2f, 0.02f, Radius * 2f);
            var sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (sh == null) sh = Shader.Find("Unlit/Color");
            m_RingMat = new Material(sh);
            SetTransparent(m_RingMat);
            ring.GetComponent<Renderer>().sharedMaterial = m_RingMat;
            ring.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        static void SetTransparent(Material m)
        {
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.renderQueue = 3000;
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        }

        void Update()
        {
            m_T += Time.deltaTime;
            float pulse = 0.25f + 0.25f * Mathf.Abs(Mathf.Sin(m_T * Mathf.Lerp(3f, 12f, m_T / WarningTime)));
            var c = new Color(1f, 0.08f, 0.05f, pulse);
            m_RingMat.SetColor("_BaseColor", c); m_RingMat.color = c;

            if (m_T > WarningTime - 1.2f && m_Missile == null)
            {
                var mis = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Destroy(mis.GetComponent<Collider>());
                mis.name = "Fuze";
                m_Missile = mis.transform;
                m_Missile.localScale = new Vector3(0.45f, 1.6f, 0.45f);
                var tr = mis.AddComponent<TrailRenderer>();
                tr.time = 0.8f; tr.startWidth = 0.7f; tr.endWidth = 0f;
                if (s_TrailMat == null) s_TrailMat = new Material(Shader.Find("Sprites/Default"));
                tr.sharedMaterial = s_TrailMat;   // her füzede yeni malzeme oluşup sızmasın
                tr.startColor = new Color(1f, 0.7f, 0.3f, 0.9f); tr.endColor = new Color(0.3f, 0.3f, 0.3f, 0f);
            }
            if (m_Missile != null)
            {
                float k = Mathf.Clamp01((m_T - (WarningTime - 1.2f)) / 1.2f);
                m_Missile.position = Vector3.Lerp(m_Target + new Vector3(40f, 260f, 25f), m_Target, k * k);
                m_Missile.up = (m_Target + new Vector3(40f, 260f, 25f) - m_Missile.position).normalized;
            }
            if (!m_Done && m_T >= WarningTime)
            {
                m_Done = true;
                Explosion.Apply(m_Target + Vector3.up * 0.5f, Radius, MaxDamage, m_Owner, "Fuze", Core.SCLayers.EnvironmentMask, 1400f);
                AINoise.Emit(m_Target, 180f, m_Owner);
                Throwables.ExplosionFx.Play(m_Target, 2.2f);
                Throwables.ExplosionFx.ShakeCameras(m_Target, 60f);
                Destroy(gameObject, 0.05f);
            }
        }

        void OnDestroy()
        {
            if (m_Ring != null) Destroy(m_Ring.gameObject);
            if (m_Missile != null) Destroy(m_Missile.gameObject);
            if (m_RingMat != null) Destroy(m_RingMat);
            s_Active = Mathf.Max(0, s_Active - 1);
            if (s_Active == 0) ActiveWarning = null;
        }

        /// <summary>Yerel oyuncu uyarı alanında mı (HUD uyarısı için).</summary>
        public static bool IsInside(Vector3 p, Vector3 target) => (new Vector3(p.x - target.x, 0f, p.z - target.z)).sqrMagnitude < Radius * Radius * 1.4f;
    }
}
