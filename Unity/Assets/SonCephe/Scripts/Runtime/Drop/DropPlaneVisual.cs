using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Drop
{
    /// <summary>
    /// Nakliye uçağı modeli (NakliyeUcagi.fbx) yoksa kullanılan yedek görsel: kodla kurulan dört motorlu, yüksek kanatlı
    /// askerî nakliye uçağı (gövde, arka rampa, kanatlar, T kuyruk, motor gövdeleri, dönen pervaneler). Ön +Z, ~34 m.
    /// </summary>
    public static class DropPlaneVisual
    {
        public const float Length = 34f;
        public const float Span = 40f;

        public static GameObject Build(Transform parent, Material bodyMaterial, out Transform[] propellers)
        {
            var root = new GameObject("NakliyeUcagi_Yedek");
            root.transform.SetParent(parent, false);

            var parts = new List<CombineInstance>();
            parts.Add(Part(Fuselage(), Matrix4x4.identity));
            // kanatlar: gövde üstünde, hafif önde
            parts.Add(Part(Wing(Span, 4.6f, 2.6f, 0.55f, 0.28f), Matrix4x4.TRS(new Vector3(0f, 2.05f, 1.2f), Quaternion.identity, Vector3.one)));
            // yatay kuyruk
            parts.Add(Part(Wing(15f, 3.6f, 2.0f, 0.32f, 0.18f), Matrix4x4.TRS(new Vector3(0f, 3.0f, -15.4f), Quaternion.identity, Vector3.one)));
            // dikey kuyruk (kanat profili 90° döndürülmüş, yarı açıklık yukarı)
            parts.Add(Part(Fin(7.2f, 5.6f, 2.8f, 0.4f), Matrix4x4.TRS(new Vector3(0f, 2.2f, -14.2f), Quaternion.identity, Vector3.one)));
            // motor gövdeleri ve iniş takımı yuvaları
            float[] engineX = { -11.6f, -6.1f, 6.1f, 11.6f };
            foreach (float x in engineX)
                parts.Add(Part(Nacelle(0.78f, 5.4f), Matrix4x4.TRS(new Vector3(x, 1.55f, 1.6f), Quaternion.identity, Vector3.one)));
            parts.Add(Part(Box(new Vector3(1.0f, 1.3f, 6.5f)), Matrix4x4.TRS(new Vector3(-2.35f, -1.35f, -0.5f), Quaternion.identity, Vector3.one)));
            parts.Add(Part(Box(new Vector3(1.0f, 1.3f, 6.5f)), Matrix4x4.TRS(new Vector3(2.35f, -1.35f, -0.5f), Quaternion.identity, Vector3.one)));

            var body = new Mesh { name = "NakliyeUcagi_Govde" };
            body.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            body.CombineMeshes(parts.ToArray(), true, true);
            BoxUV(body, 3f);
            body.RecalculateNormals();
            body.RecalculateTangents();
            body.RecalculateBounds();
            var bodyGo = new GameObject("Govde");
            bodyGo.transform.SetParent(root.transform, false);
            bodyGo.AddComponent<MeshFilter>().sharedMesh = body;
            var mat = bodyMaterial != null ? new Material(bodyMaterial) : DefaultMaterial();
            ApplyPanelTexture(mat);
            bodyGo.AddComponent<MeshRenderer>().sharedMaterial = mat;

            // kokpit camları (koyu, parlak)
            var glassMat = new Material(mat) { name = "NakliyeUcagi_Cam" };
            if (glassMat.HasProperty("_BaseMap")) glassMat.SetTexture("_BaseMap", null);
            if (glassMat.HasProperty("_MainTex")) glassMat.SetTexture("_MainTex", null);
            SetColor(glassMat, new Color(0.05f, 0.07f, 0.09f));
            if (glassMat.HasProperty("_Smoothness")) glassMat.SetFloat("_Smoothness", 0.9f);
            var glass = new GameObject("KokpitCami");
            glass.transform.SetParent(root.transform, false);
            glass.transform.localPosition = new Vector3(0f, 1.15f, 15.0f);
            glass.transform.localRotation = Quaternion.Euler(-28f, 0f, 0f);
            glass.AddComponent<MeshFilter>().sharedMesh = Box(new Vector3(2.4f, 0.55f, 0.9f));
            glass.AddComponent<MeshRenderer>().sharedMaterial = glassMat;

            // pervaneler (4 pal)
            propellers = new Transform[engineX.Length];
            var blade = PropMesh();
            var propMat = new Material(mat) { name = "NakliyeUcagi_Pervane" };
            if (propMat.HasProperty("_BaseMap")) propMat.SetTexture("_BaseMap", null);
            SetColor(propMat, new Color(0.08f, 0.08f, 0.08f));
            for (int i = 0; i < engineX.Length; i++)
            {
                var p = new GameObject("Pervane_" + i);
                p.transform.SetParent(root.transform, false);
                p.transform.localPosition = new Vector3(engineX[i], 1.55f, 4.55f);
                p.AddComponent<MeshFilter>().sharedMesh = blade;
                p.AddComponent<MeshRenderer>().sharedMaterial = propMat;
                propellers[i] = p.transform;
            }
            return root;
        }

        static CombineInstance Part(Mesh m, Matrix4x4 t) => new CombineInstance { mesh = m, transform = t };

        static Material DefaultMaterial()
        {
            var s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            var m = new Material(s) { name = "NakliyeUcagi_Yedek" };
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.35f);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.38f);
            return m;
        }

        static void SetColor(Material m, Color c)
        {
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }

        /// <summary>Askerî gri-zeytin boya, panel çizgileri, perçin sıraları ve kir lekeleri (512² prosedürel).</summary>
        static void ApplyPanelTexture(Material m)
        {
            const int N = 512;
            var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "SC_NakliyeUcagi_Boya", wrapMode = TextureWrapMode.Repeat, anisoLevel = 4 };
            var px = new Color32[N * N];
            var baseCol = new Color(0.36f, 0.39f, 0.35f);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float n = Noise(x * 0.02f, y * 0.02f) * 0.6f + Noise(x * 0.08f, y * 0.08f) * 0.4f;
                    var c = baseCol * (0.9f + n * 0.18f);
                    // panel çizgileri (128 px'lik paneller, kayık sıralar)
                    int ox = (y / 128) % 2 == 0 ? 0 : 64;
                    if ((x + ox) % 128 < 2 || y % 128 < 2) c *= 0.72f;
                    // perçin sıraları
                    if (((x + ox) % 128 == 6 || y % 128 == 6) && (x + y) % 8 < 2) c *= 0.85f;
                    // yağ/is lekesi
                    float stain = Noise(x * 0.012f + 31f, y * 0.012f + 7f);
                    if (stain > 0.68f) c *= 1f - (stain - 0.68f) * 1.2f;
                    c.a = 1f;
                    px[y * N + x] = c;
                }
            t.SetPixels32(px);
            t.Apply(true, true);   // mipmap üretilir, bir daha okunmayan CPU kopyası bırakılır
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", t);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", t);
            SetColor(m, Color.white);
        }

        static float Noise(float x, float y) => Mathf.PerlinNoise(x, y);

        // ------------------------------------------------------------ parçalar
        /// <summary>Gövde: süper-elips kesitler boyunca loft; burun yuvarlak, kuyrukta yukarı kalkan rampa.</summary>
        static Mesh Fuselage()
        {
            const int ring = 28, stations = 34;
            float half = Length * 0.5f;
            var verts = new List<Vector3>();
            var tris = new List<int>();
            for (int s = 0; s <= stations; s++)
            {
                float z = Mathf.Lerp(-half, half, s / (float)stations);
                float w = 2.25f, h = 2.45f, cy = 0f;
                if (z > 10f) { float k = (z - 10f) / (half - 10f); float f = Mathf.Sqrt(Mathf.Max(0f, 1f - k * k)); w *= Mathf.Max(0.08f, f); h *= Mathf.Max(0.1f, f * 0.9f + 0.1f); cy = k * 0.45f; }
                if (z < -6f)
                {
                    float k = (-6f - z) / (half - 6f);
                    // alt kenar yukarı kalkar (arka rampa), kesit daralır
                    float bottomLift = k * k * 2.6f;
                    h *= Mathf.Lerp(1f, 0.3f, k); w *= Mathf.Lerp(1f, 0.25f, k);
                    cy = bottomLift * 0.85f;
                }
                for (int i = 0; i < ring; i++)
                {
                    float a = i / (float)ring * Mathf.PI * 2f;
                    float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    // süper-elips (n = 2.6): kutumsu nakliye gövdesi
                    float px = Mathf.Sign(ca) * Mathf.Pow(Mathf.Abs(ca), 2f / 2.6f) * w;
                    float py = Mathf.Sign(sa) * Mathf.Pow(Mathf.Abs(sa), 2f / 2.6f) * h;
                    verts.Add(new Vector3(px, py + cy, z));
                }
            }
            for (int s = 0; s < stations; s++)
                for (int i = 0; i < ring; i++)
                {
                    int a = s * ring + i, b = s * ring + (i + 1) % ring, c = a + ring, d = b + ring;
                    tris.Add(a); tris.Add(b); tris.Add(c);
                    tris.Add(b); tris.Add(d); tris.Add(c);
                }
            // uç kapakları
            int nose = verts.Count; verts.Add(new Vector3(0f, 0.45f, half + 0.3f));
            int tail = verts.Count; verts.Add(new Vector3(0f, 2.2f, -half - 0.2f));
            int last = stations * ring;
            for (int i = 0; i < ring; i++)
            {
                tris.Add(last + i); tris.Add(last + (i + 1) % ring); tris.Add(nose);
                tris.Add(i); tris.Add(tail); tris.Add((i + 1) % ring);
            }
            var m = new Mesh();
            m.SetVertices(verts); m.SetTriangles(tris, 0);
            return m;
        }

        /// <summary>Sivrilen kanat: kök/uç kirişi ve kalınlığı; 8 noktalı profil, X boyunca simetrik.</summary>
        static Mesh Wing(float span, float rootChord, float tipChord, float rootThick, float tipThick)
        {
            Vector2[] prof = { new Vector2(0.5f, 0f), new Vector2(0.35f, 0.45f), new Vector2(0.05f, 0.5f), new Vector2(-0.3f, 0.3f), new Vector2(-0.5f, 0f),
                               new Vector2(-0.3f, -0.15f), new Vector2(0.05f, -0.25f), new Vector2(0.35f, -0.2f) };
            const int seg = 6;
            var verts = new List<Vector3>(); var tris = new List<int>();
            int n = prof.Length;
            for (int s = 0; s <= seg * 2; s++)
            {
                float u = s / (float)(seg * 2) * 2f - 1f;   // -1..1
                float k = Mathf.Abs(u);
                float chord = Mathf.Lerp(rootChord, tipChord, k), th = Mathf.Lerp(rootThick, tipThick, k);
                float sweep = k * 0.6f;
                foreach (var p in prof) verts.Add(new Vector3(u * span * 0.5f, p.y * th * 2f, p.x * chord - sweep));
            }
            for (int s = 0; s < seg * 2; s++)
                for (int i = 0; i < n; i++)
                {
                    int a = s * n + i, b = s * n + (i + 1) % n, c = a + n, d = b + n;
                    tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
                }
            int lastRow = seg * 2 * n;
            for (int i = 1; i < n - 1; i++)
            {
                tris.Add(0); tris.Add(i); tris.Add(i + 1);
                tris.Add(lastRow); tris.Add(lastRow + i + 1); tris.Add(lastRow + i);
            }
            var m = new Mesh();
            m.SetVertices(verts); m.SetTriangles(tris, 0);
            return m;
        }

        static Mesh Fin(float height, float rootChord, float tipChord, float thick)
        {
            var w = Wing(height * 2f, rootChord, tipChord, thick, thick * 0.6f);
            // yarısını al: X>=0 kısmı yukarı (Y) çevrilir
            var src = w.vertices; var tri = w.triangles;
            var verts = new List<Vector3>(); var map = new Dictionary<int, int>(); var tris = new List<int>();
            for (int i = 0; i < tri.Length; i += 3)
            {
                bool keep = true;
                for (int j = 0; j < 3; j++) if (src[tri[i + j]].x < -0.01f) keep = false;
                if (!keep) continue;
                for (int j = 0; j < 3; j++)
                {
                    int vi = tri[i + j];
                    if (!map.TryGetValue(vi, out int ni)) { ni = verts.Count; map[vi] = ni; var v = src[vi]; verts.Add(new Vector3(v.y, v.x, v.z - v.x * 0.25f)); }
                    tris.Add(ni);
                }
            }
            var m = new Mesh();
            m.SetVertices(verts); m.SetTriangles(tris, 0);
            // X↔Y takası bir yansımadır: üçgen sırasını ters çevir
            ReverseWinding(m);
            return m;
        }

        static Mesh Nacelle(float r, float len)
        {
            const int ring = 14, st = 6;
            var verts = new List<Vector3>(); var tris = new List<int>();
            for (int s = 0; s <= st; s++)
            {
                float k = s / (float)st;
                float z = Mathf.Lerp(-len * 0.5f, len * 0.5f, k);
                float rr = r * (k > 0.8f ? Mathf.Lerp(1f, 0.55f, (k - 0.8f) / 0.2f) : k < 0.2f ? Mathf.Lerp(0.6f, 1f, k / 0.2f) : 1f);
                for (int i = 0; i < ring; i++)
                {
                    float a = i / (float)ring * Mathf.PI * 2f;
                    verts.Add(new Vector3(Mathf.Cos(a) * rr, Mathf.Sin(a) * rr * 1.1f, z));
                }
            }
            for (int s = 0; s < st; s++)
                for (int i = 0; i < ring; i++)
                {
                    int a = s * ring + i, b = s * ring + (i + 1) % ring, c = a + ring, d = b + ring;
                    tris.Add(a); tris.Add(b); tris.Add(c); tris.Add(b); tris.Add(d); tris.Add(c);
                }
            int front = verts.Count; verts.Add(new Vector3(0f, 0f, len * 0.5f + 0.35f));
            int back = verts.Count; verts.Add(new Vector3(0f, 0f, -len * 0.5f));
            int last = st * ring;
            for (int i = 0; i < ring; i++)
            {
                tris.Add(last + i); tris.Add(last + (i + 1) % ring); tris.Add(front);
                tris.Add(i); tris.Add(back); tris.Add((i + 1) % ring);
            }
            var m = new Mesh();
            m.SetVertices(verts); m.SetTriangles(tris, 0);
            return m;
        }

        static Mesh PropMesh()
        {
            var parts = new List<CombineInstance>();
            var blade = Box(new Vector3(0.28f, 2.1f, 0.06f));
            for (int i = 0; i < 4; i++)
                parts.Add(Part(blade, Matrix4x4.TRS(Quaternion.Euler(0f, 0f, i * 90f) * new Vector3(0f, 1.1f, 0f), Quaternion.Euler(0f, 18f, i * 90f), Vector3.one)));
            parts.Add(Part(Box(new Vector3(0.5f, 0.5f, 0.6f)), Matrix4x4.identity));
            var m = new Mesh { name = "NakliyeUcagi_Pervane" };
            m.CombineMeshes(parts.ToArray(), true, true);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        public static Mesh Box(Vector3 size)
        {
            Vector3 h = size * 0.5f;
            Vector3[] c = { new Vector3(-h.x, -h.y, -h.z), new Vector3(h.x, -h.y, -h.z), new Vector3(h.x, h.y, -h.z), new Vector3(-h.x, h.y, -h.z),
                            new Vector3(-h.x, -h.y, h.z), new Vector3(h.x, -h.y, h.z), new Vector3(h.x, h.y, h.z), new Vector3(-h.x, h.y, h.z) };
            int[][] faces = { new[] { 0, 3, 2, 1 }, new[] { 5, 6, 7, 4 }, new[] { 4, 7, 3, 0 }, new[] { 1, 2, 6, 5 }, new[] { 3, 7, 6, 2 }, new[] { 4, 0, 1, 5 } };
            var verts = new List<Vector3>(); var tris = new List<int>();
            foreach (var f in faces)
            {
                int b = verts.Count;
                foreach (int i in f) verts.Add(c[i]);
                tris.Add(b); tris.Add(b + 1); tris.Add(b + 2); tris.Add(b); tris.Add(b + 2); tris.Add(b + 3);
            }
            var m = new Mesh();
            m.SetVertices(verts); m.SetTriangles(tris, 0);
            m.RecalculateNormals();
            return m;
        }

        static void ReverseWinding(Mesh m)
        {
            var t = m.triangles;
            for (int i = 0; i < t.Length; i += 3) { int tmp = t[i + 1]; t[i + 1] = t[i + 2]; t[i + 2] = tmp; }
            m.triangles = t;
        }

        /// <summary>Kutu izdüşümü UV (baskın normal ekseni), <paramref name="tile"/> m'de bir doku tekrarı.</summary>
        static void BoxUV(Mesh m, float tile)
        {
            var v = m.vertices; var t = m.triangles;
            var uv = new Vector2[v.Length];
            var nrm = new Vector3[v.Length];
            for (int i = 0; i < t.Length; i += 3)
            {
                var n = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
                for (int j = 0; j < 3; j++) nrm[t[i + j]] += n;
            }
            for (int i = 0; i < v.Length; i++)
            {
                var n = nrm[i]; var p = v[i] / tile;
                float ax = Mathf.Abs(n.x), ay = Mathf.Abs(n.y), az = Mathf.Abs(n.z);
                uv[i] = ax >= ay && ax >= az ? new Vector2(p.z, p.y) : ay >= az ? new Vector2(p.x, p.z) : new Vector2(p.x, p.y);
            }
            m.uv = uv;
        }
    }
}
