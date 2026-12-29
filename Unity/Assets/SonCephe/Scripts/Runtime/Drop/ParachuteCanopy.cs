using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Drop
{
    public enum CanopyStyle { Kamuflaj = 0, Turuncu = 1 }

    /// <summary>
    /// Kodla üretilen hücreli, kemerli kanat paraşüt (ram-air). Kumaş her karede yeniden şekillendirilir:
    /// açılma (0.8 sn), rüzgârda dalgalanma, dönüşte yatma; iniş sonrası karakterden ayrılıp söner ve kaybolur.
    /// İpler LineRenderer ile kanat altından karakterin omuzlarına (ve fren ipleri ellere) bağlanır.
    /// </summary>
    public class ParachuteCanopy : MonoBehaviour
    {
        // ------------------------------------------------------------ biçim
        public float span = 8.6f;
        public float chord = 3.3f;
        public int cells = 9;
        public int segmentsPerCell = 4;
        public int chordSegments = 12;
        [Tooltip("Kanat kemerinin yarım açısı (derece)")] public float arcHalfAngle = 30f;
        [Tooltip("Ayak tabanından kanat merkezine yükseklik (m)")] public float hangHeight = 6.1f;
        public float openDuration = 0.8f;
        public float detachDuration = 3f;

        public Transform Character { get; private set; }
        public bool Detached { get; private set; }
        public float OpenAmount => Mathf.Clamp01(m_Open);

        Animator m_Anim;
        Transform m_LShoulder, m_RShoulder, m_LHand, m_RHand;
        Mesh m_Mesh;
        Material m_Mat, m_RopeMat;
        Vector3[] m_Verts;
        Vector2[] m_UV;
        int m_Cols, m_Rows, m_TopStart, m_BotStart, m_CapStart, m_CapCount;
        float m_Open, m_Deflate, m_DetachT, m_Time;
        float m_Roll, m_RollVel, m_LastYaw;
        Vector3 m_Vel;
        bool m_Init;

        struct Rope { public LineRenderer lr; public float u, v; public int bone; public Vector3 lastEnd; }
        readonly List<Rope> m_Ropes = new List<Rope>();

        static readonly Dictionary<CanopyStyle, Texture2D> s_Tex = new Dictionary<CanopyStyle, Texture2D>();

        // ------------------------------------------------------------ kurulum
        public static ParachuteCanopy Create(Transform character, Animator anim, CanopyStyle style, Material template, Material ropeTemplate)
        {
            var go = new GameObject("Parasut_" + character.name);
            var c = go.AddComponent<ParachuteCanopy>();
            c.Setup(character, anim, style, template, ropeTemplate);
            return c;
        }

        void Setup(Transform character, Animator anim, CanopyStyle style, Material template, Material ropeTemplate)
        {
            Character = character;
            m_Anim = anim;
            if (anim != null && anim.isHuman)
            {
                m_LShoulder = anim.GetBoneTransform(HumanBodyBones.LeftUpperArm);
                if (m_LShoulder == null) m_LShoulder = anim.GetBoneTransform(HumanBodyBones.LeftShoulder);
                m_RShoulder = anim.GetBoneTransform(HumanBodyBones.RightUpperArm);
                if (m_RShoulder == null) m_RShoulder = anim.GetBoneTransform(HumanBodyBones.RightShoulder);
                m_LHand = anim.GetBoneTransform(HumanBodyBones.LeftHand);
                m_RHand = anim.GetBoneTransform(HumanBodyBones.RightHand);
            }

            m_Mat = template != null ? new Material(template) : new Material(FindShader("Universal Render Pipeline/Lit", "Standard"));
            var tex = StyleTexture(style);
            if (m_Mat.HasProperty("_BaseMap")) m_Mat.SetTexture("_BaseMap", tex);
            if (m_Mat.HasProperty("_MainTex")) m_Mat.SetTexture("_MainTex", tex);
            if (m_Mat.HasProperty("_BaseColor")) m_Mat.SetColor("_BaseColor", Color.white);
            if (m_Mat.HasProperty("_Cull")) m_Mat.SetFloat("_Cull", 0f);
            if (m_Mat.HasProperty("_Smoothness")) m_Mat.SetFloat("_Smoothness", 0.22f);
            m_Mat.doubleSidedGI = true;
            m_Mat.name = "M_Parasut_Calisma";

            m_RopeMat = ropeTemplate != null ? new Material(ropeTemplate) : new Material(FindShader("Universal Render Pipeline/Unlit", "Sprites/Default"));
            SetColor(m_RopeMat, new Color(0.13f, 0.13f, 0.11f, 1f));

            BuildMesh();
            var mf = gameObject.AddComponent<MeshFilter>(); mf.sharedMesh = m_Mesh;
            var mr = gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = m_Mat;
            mr.shadowCastingMode = ShadowCastingMode.On;
            BuildRopes();

            m_Open = 0f;
            m_LastYaw = character.eulerAngles.y;
            transform.SetPositionAndRotation(character.position + Vector3.up * 1.9f, Quaternion.Euler(0f, m_LastYaw, 0f));
            m_Init = true;
            Reshape();
        }

        static Shader FindShader(string a, string b)
        {
            var s = Shader.Find(a);
            if (s == null) s = Shader.Find(b);
            return s;
        }

        static void SetColor(Material m, Color c)
        {
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }

        // ------------------------------------------------------------ mesh
        void BuildMesh()
        {
            m_Cols = cells * segmentsPerCell + 1;
            m_Rows = chordSegments + 1;
            int grid = m_Cols * m_Rows;
            m_TopStart = 0; m_BotStart = grid; m_CapStart = grid * 2;
            m_CapCount = m_Rows * 2;   // her uç kaburgada üst+alt profil
            int vcount = grid * 2 + m_CapCount * 2;
            m_Verts = new Vector3[vcount];
            m_UV = new Vector2[vcount];
            var tris = new List<int>((m_Cols - 1) * (m_Rows - 1) * 12 + m_CapCount * 6);

            for (int r = 0; r < m_Rows; r++)
                for (int c = 0; c < m_Cols; c++)
                {
                    var uv = new Vector2(c / (float)segmentsPerCell * 0.5f, r / (float)(m_Rows - 1));
                    m_UV[m_TopStart + r * m_Cols + c] = uv;
                    m_UV[m_BotStart + r * m_Cols + c] = uv;
                }
            for (int r = 0; r < m_Rows - 1; r++)
                for (int c = 0; c < m_Cols - 1; c++)
                {
                    int a = r * m_Cols + c, b = a + 1, d = a + m_Cols, e = d + 1;
                    // üst yüzey dışa (yukarı) bakar
                    tris.Add(m_TopStart + a); tris.Add(m_TopStart + b); tris.Add(m_TopStart + d);
                    tris.Add(m_TopStart + b); tris.Add(m_TopStart + e); tris.Add(m_TopStart + d);
                    // alt yüzey aşağı bakar
                    tris.Add(m_BotStart + a); tris.Add(m_BotStart + d); tris.Add(m_BotStart + b);
                    tris.Add(m_BotStart + b); tris.Add(m_BotStart + d); tris.Add(m_BotStart + e);
                }
            // uç kaburgalar (yan kapaklar): üst profil r=0..R-1, alt profil r=0..R-1 şerit üçgenleme
            for (int side = 0; side < 2; side++)
            {
                int baseIdx = m_CapStart + side * m_CapCount;
                for (int r = 0; r < m_Rows; r++)
                {
                    m_UV[baseIdx + r] = new Vector2(0.02f, r / (float)(m_Rows - 1));
                    m_UV[baseIdx + m_Rows + r] = new Vector2(0.04f, r / (float)(m_Rows - 1));
                }
                for (int r = 0; r < m_Rows - 1; r++)
                {
                    int t0 = baseIdx + r, t1 = t0 + 1, b0 = baseIdx + m_Rows + r, b1 = b0 + 1;
                    // Unity'de ön yüz saat yönündedir: sol kapak -X'e, sağ kapak +X'e bakar
                    if (side == 0) { tris.Add(t0); tris.Add(t1); tris.Add(b0); tris.Add(t1); tris.Add(b1); tris.Add(b0); }
                    else { tris.Add(t0); tris.Add(b0); tris.Add(t1); tris.Add(t1); tris.Add(b0); tris.Add(b1); }
                }
            }

            m_Mesh = new Mesh { name = "Parasut_Kanat" };
            m_Mesh.MarkDynamic();
            m_Mesh.vertices = m_Verts;
            m_Mesh.uv = m_UV;
            m_Mesh.SetTriangles(tris, 0);
        }

        static float Thick(float v)
        {
            v = Mathf.Clamp01(v);
            // NACA 00xx yarım kalınlık dağılımı (göreli kalınlık %17), firar kenarı kapalı
            return 5f * 0.17f * (0.2969f * Mathf.Sqrt(v) - 0.1260f * v - 0.3516f * v * v + 0.2843f * v * v * v - 0.1036f * v * v * v * v);
        }

        static float EaseOutBack(float x)
        {
            x = Mathf.Clamp01(x);
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }

        /// <summary>Kanat yüzeyinde (u: -1..1 açıklık, v: 0 hücum kenarı..1 firar kenarı) yerel nokta.</summary>
        Vector3 Shape(float u, float v, bool top, float cellFrac)
        {
            float o = EaseOutBack(m_Open);
            float oLin = Mathf.Clamp01(m_Open);
            float d = m_Deflate;
            float spanK = Mathf.LerpUnclamped(0.18f, 1f, o) * (1f - 0.35f * d);
            float halfArc = Mathf.Lerp(1.3f, arcHalfAngle * Mathf.Deg2Rad, oLin) + d * 0.7f;
            float R = Mathf.Max(0.5f, span * spanK * 0.5f / halfArc);
            float th = u * halfArc;
            float inflate = Mathf.Clamp01(oLin * 1.15f) * (1f - d * 0.92f);
            float yt = Mathf.Max(0.004f, Thick(v) * chord * inflate);
            float camber = 0.035f * chord * Mathf.Sin(Mathf.PI * v) * inflate;
            float bulge = (top ? 1f : -0.45f) * Mathf.Sin(Mathf.PI * cellFrac) * 0.24f * yt;
            float off = top ? camber + yt * 0.62f + bulge : camber - yt * 0.38f + bulge;
            // rüzgârda kumaş dalgası: firar kenarına doğru artar
            float t = m_Time;
            float flutter = (Mathf.Sin(t * 9.0f + u * 5.0f + v * 3.0f) * 0.045f * v * v
                             + Mathf.Sin(t * 23.0f + u * 11.0f + v * 7.0f) * 0.012f * v
                             + Mathf.Sin(t * 1.7f + u * 1.3f) * 0.02f) * (0.35f + 0.65f * inflate);
            if (d > 0f) flutter += Mathf.Sin(t * 13f + u * 7f + v * 5f) * 0.12f * d;
            off += flutter;
            float chordK = Mathf.Lerp(0.55f, 1f, oLin);
            float z = (0.45f - v) * chord * chordK;
            var n = new Vector3(Mathf.Sin(th), Mathf.Cos(th), 0f);
            var p = new Vector3(R * n.x, R * n.y - R, z) + n * off;
            if (d > 0f) p.y -= d * d * (Mathf.Abs(u) * 1.4f + v * 0.9f);
            return p;
        }

        void Reshape()
        {
            int segs = cells * segmentsPerCell;
            for (int c = 0; c < m_Cols; c++)
            {
                float u = c / (float)segs * 2f - 1f;
                float cf = (c % segmentsPerCell) / (float)segmentsPerCell;
                for (int r = 0; r < m_Rows; r++)
                {
                    float v = r / (float)(m_Rows - 1);
                    int i = r * m_Cols + c;
                    m_Verts[m_TopStart + i] = Shape(u, v, true, cf);
                    m_Verts[m_BotStart + i] = Shape(u, v, false, cf);
                }
            }
            for (int side = 0; side < 2; side++)
            {
                int col = side == 0 ? 0 : m_Cols - 1;
                int baseIdx = m_CapStart + side * m_CapCount;
                for (int r = 0; r < m_Rows; r++)
                {
                    m_Verts[baseIdx + r] = m_Verts[m_TopStart + r * m_Cols + col];
                    m_Verts[baseIdx + m_Rows + r] = m_Verts[m_BotStart + r * m_Cols + col];
                }
            }
            m_Mesh.vertices = m_Verts;
            m_Mesh.RecalculateNormals();
            m_Mesh.RecalculateBounds();
        }

        // ------------------------------------------------------------ ipler
        const int BoneL = 0, BoneR = 1, HandL = 2, HandR = 3;

        void BuildRopes()
        {
            // her yarı kanatta 3 kaburga × 2 kiriş noktası omuza, uç firar kenarından ele fren ipi
            int ribs = cells;
            int[] leftRibs = { 0, 2, 4 };
            float[] chordPts = { 0.12f, 0.55f };
            foreach (int rib in leftRibs)
                foreach (float v in chordPts)
                {
                    float u = rib / (float)ribs * 2f - 1f;
                    AddRope(u, v, BoneL);
                    AddRope(-u, v, BoneR);
                }
            AddRope(-1f, 0.98f, HandL);
            AddRope(1f, 0.98f, HandR);
        }

        void AddRope(float u, float v, int bone)
        {
            var go = new GameObject("Ip");
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.positionCount = 2;
            lr.widthMultiplier = bone >= HandL ? 0.01f : 0.014f;
            lr.sharedMaterial = m_RopeMat;
            lr.shadowCastingMode = ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.numCapVertices = 0;
            m_Ropes.Add(new Rope { lr = lr, u = u, v = v, bone = bone });
        }

        Vector3 BonePoint(int bone)
        {
            Transform t = bone == BoneL ? m_LShoulder : bone == BoneR ? m_RShoulder : bone == HandL ? m_LHand : m_RHand;
            if (t != null) return t.position + (bone < HandL ? Vector3.up * 0.08f : Vector3.zero);
            var ch = Character;
            float side = bone == BoneL || bone == HandL ? -1f : 1f;
            return ch.position + Vector3.up * (bone < HandL ? 1.5f : 1.2f) + ch.right * (0.22f * side);
        }

        void UpdateRopes()
        {
            float fade = Detached ? Mathf.Clamp01(1f - (m_DetachT - 1.2f) / (detachDuration - 1.2f)) : 1f;
            for (int i = 0; i < m_Ropes.Count; i++)
            {
                var r = m_Ropes[i];
                int col = Mathf.RoundToInt((r.u * 0.5f + 0.5f) * cells * segmentsPerCell);
                float cf = (col % segmentsPerCell) / (float)segmentsPerCell;
                Vector3 top = transform.TransformPoint(Shape(r.u, r.v, false, cf));
                Vector3 end;
                if (!Detached && Character != null) { end = BonePoint(r.bone); r.lastEnd = end - transform.position; }
                else end = transform.position + r.lastEnd * (1f - 0.55f * m_Deflate) + Vector3.down * m_Deflate * 0.6f;
                r.lr.SetPosition(0, top);
                r.lr.SetPosition(1, end);
                r.lr.widthMultiplier = (r.bone >= HandL ? 0.01f : 0.014f) * fade;
                m_Ropes[i] = r;
            }
        }

        // ------------------------------------------------------------ güncelleme
        void LateUpdate()
        {
            if (!m_Init) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            m_Time += dt;

            if (!Detached)
            {
                if (Character == null) { Detach(Vector3.zero); return; }
                m_Open = Mathf.Min(1f, m_Open + dt / Mathf.Max(0.05f, openDuration));
                float yaw = Character.eulerAngles.y;
                float turnRate = Mathf.DeltaAngle(m_LastYaw, yaw) / dt;
                m_LastYaw = yaw;
                // dönüşte kanat içe yatar; yay-sönüm ile sarkaç hissi
                float targetRoll = Mathf.Clamp(-turnRate * 0.32f, -28f, 28f);
                m_RollVel += ((targetRoll - m_Roll) * 18f - m_RollVel * 5.5f) * dt;
                m_Roll += m_RollVel * dt;
                float h = Mathf.Lerp(1.9f, hangHeight, Mathf.SmoothStep(0f, 1f, m_Open));
                var rot = Quaternion.Euler(7f, yaw, m_Roll);
                Vector3 pos = Character.position + Vector3.up * h + Character.forward * 0.45f
                              + (Quaternion.Euler(0f, yaw, 0f) * Vector3.right) * (Mathf.Sin(m_Roll * Mathf.Deg2Rad) * -h * 0.35f);
                transform.SetPositionAndRotation(pos, rot);
            }
            else
            {
                m_DetachT += dt;
                m_Deflate = Mathf.Clamp01(m_DetachT / 1.4f);
                // hava direnciyle yavaş düşen kumaş, hafif rüzgâr kayması
                m_Vel.y = Mathf.MoveTowards(m_Vel.y, -3.5f, 6f * dt);
                m_Vel.x = Mathf.MoveTowards(m_Vel.x, 0.8f, 2.5f * dt);
                m_Vel.z = Mathf.MoveTowards(m_Vel.z, 0.3f, 2.5f * dt);
                Vector3 p = transform.position + m_Vel * dt;
                float gy = DropGround.GroundY(p) + 0.25f;
                if (p.y < gy) { p.y = gy; m_Vel.y = 0f; }
                var e = transform.eulerAngles;
                transform.SetPositionAndRotation(p, Quaternion.Euler(Mathf.Lerp(e.x, 25f, dt), e.y, Mathf.Lerp(e.z, 0f, dt)));
                float alpha = Mathf.Clamp01(1f - (m_DetachT - 1.5f) / (detachDuration - 1.5f));
                SetAlpha(alpha);
                if (m_DetachT >= detachDuration) { Destroy(gameObject); return; }
            }
            // uzaktaki paraşüt (mobil): kumaş ağı her karede değil seyrek yeniden kurulur; 1 cm'lik ipler çok uzakta çizilmez
            float far = 0f;
            if (Performance.PerfState.Mobile)
            {
                if (m_View == null) m_View = Camera.main;
                if (m_View != null) far = Vector3.Distance(m_View.transform.position, transform.position) / Mathf.Max(1f, Performance.PerfState.Zoom);
            }
            m_ShapeT -= dt;
            if (far < 60f || m_ShapeT <= 0f) { m_ShapeT = far < 150f ? 0.08f : 0.25f; Reshape(); }
            bool ropes = far < 140f;
            if (ropes != m_RopesOn) { m_RopesOn = ropes; for (int i = 0; i < m_Ropes.Count; i++) m_Ropes[i].lr.enabled = ropes; }
            if (ropes) UpdateRopes();
        }
        Camera m_View; float m_ShapeT; bool m_RopesOn = true;

        /// <summary>Karakterden ayır: kumaş taşıdığı hızla süzülür, söner, saydamlaşır ve 3 sn içinde yok olur.</summary>
        public void Detach(Vector3 velocity)
        {
            if (Detached) return;
            Detached = true;
            m_Vel = new Vector3(velocity.x * 0.6f, Mathf.Max(velocity.y, -2f), velocity.z * 0.6f);
            m_DetachT = 0f;
            MakeTransparent(m_Mat);
            Character = null;
        }

        void SetAlpha(float a)
        {
            if (m_Mat.HasProperty("_BaseColor")) m_Mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, a));
            if (m_Mat.HasProperty("_Color")) m_Mat.SetColor("_Color", new Color(1f, 1f, 1f, a));
            if (a < 0.5f) transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, a * 2f);
        }

        /// <summary>URP Lit (veya Standard) malzemesini çalışma zamanında saydam karışıma geçirir.</summary>
        static void MakeTransparent(Material m)
        {
            if (m.HasProperty("_Surface"))
            {
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetOverrideTag("RenderType", "Transparent");
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }
            else if (m.HasProperty("_Mode"))
            {
                m.SetFloat("_Mode", 2f);
                m.EnableKeyword("_ALPHABLEND_ON");
            }
            if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
            m.renderQueue = (int)RenderQueue.Transparent;
        }

        void OnDestroy()
        {
            if (m_Mesh != null) Destroy(m_Mesh);
            if (m_Mat != null) Destroy(m_Mat);
            if (m_RopeMat != null) Destroy(m_RopeMat);
        }

        // ------------------------------------------------------------ kumaş dokusu
        /// <summary>İki hücrelik döşenen kumaş dokusu: hücre dikişleri, kiriş boyu dikişler, dokuma pürüzü.</summary>
        public static Texture2D StyleTexture(CanopyStyle style)
        {
            if (s_Tex.TryGetValue(style, out var cached) && cached != null) return cached;
            const int W = 256, H = 128;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, true) { name = "SC_ParasutKumas_" + style, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, anisoLevel = 4 };
            var px = new Color32[W * H];
            var olive = new Color(0.34f, 0.37f, 0.23f); var dark = new Color(0.17f, 0.21f, 0.12f);
            var brown = new Color(0.37f, 0.29f, 0.18f); var khaki = new Color(0.56f, 0.51f, 0.36f);
            var orange = new Color(0.93f, 0.40f, 0.07f); var white = new Color(0.90f, 0.88f, 0.83f);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float fx = x / (float)W, fy = y / (float)H;
                    bool cellB = x >= W / 2;
                    Color c;
                    if (style == CanopyStyle.Kamuflaj)
                    {
                        // döşenebilir gürültü: periyodik sinüs toplamı + değer gürültüsü
                        float n1 = Fbm(fx * 4f, fy * 2f, 4);
                        float n2 = Fbm(fx * 4f + 17.3f, fy * 2f + 5.1f, 4);
                        c = olive;
                        if (n1 > 0.58f) c = dark; else if (n1 < 0.36f) c = khaki;
                        if (n2 > 0.63f) c = brown;
                        if (cellB) c *= 0.93f;
                    }
                    else c = cellB ? white : orange;
                    // dokuma pürüzü
                    float weave = ((x + y) % 2 == 0 ? 0.03f : -0.03f) + (Hash(x, y) - 0.5f) * 0.05f;
                    c = new Color(c.r + weave, c.g + weave, c.b + weave);
                    // hücre dikişleri (kaburgalar) ve kiriş boyu dikişler
                    int cx = x % (W / 2);
                    if (cx < 2 || cx > W / 2 - 3) c *= 0.62f;
                    if (y % (H / 4) == 0) c *= 0.85f;
                    c.a = 1f;
                    px[y * W + x] = c;
                }
            t.SetPixels32(px);
            t.Apply(true, true);   // mipmap üretilir, bir daha okunmayan CPU kopyası bırakılır
            s_Tex[style] = t;
            return t;
        }

        static float Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return (h ^ (h >> 16)) / (float)uint.MaxValue;
            }
        }

        // döşenebilir değer gürültüsü (periyot = 1 doku)
        static float Fbm(float x, float y, int oct)
        {
            float sum = 0f, amp = 0.5f, norm = 0f;
            int px = 4, py = 2;
            for (int i = 0; i < oct; i++)
            {
                sum += amp * TileNoise(x * (1 << i) / 4f * px, y * (1 << i) / 2f * py, px << i, py << i);
                norm += amp; amp *= 0.5f;
            }
            return sum / norm;
        }

        static float TileNoise(float x, float y, int periodX, int periodY)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            int ax = Mod(x0, periodX), bx = Mod(x0 + 1, periodX), ay = Mod(y0, periodY), by = Mod(y0 + 1, periodY);
            float a = Hash(ax, ay), b = Hash(bx, ay), c = Hash(ax, by), d = Hash(bx, by);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        static int Mod(int a, int m) { int r = a % m; return r < 0 ? r + m : r; }
    }
}
