using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rehine
{
    /// <summary>Bütün modeller, dokular ve sesler. Modeller kendi biçimimizdedir (Araclar/*.py üretir), içe aktarma ayarına bağlı değildir.</summary>
    public static class Varlik
    {
        [StructLayout(LayoutKind.Sequential, Pack = 1)] struct HK { public float x, y, z; public uint n, c; public float u, v; }
        public static Iskelet iskelet; public static Harita harita; public static Gezinme gezinme; public static Transform sehir; public static Font yazi; public static float ilerleme;
        static readonly Dictionary<string, Mesh[]> ag = new Dictionary<string, Mesh[]>(); static readonly Dictionary<string, Mesh> esya = new Dictionary<string, Mesh>(); static readonly Dictionary<string, Material> malz = new Dictionary<string, Material>(); static readonly Dictionary<string, Sprite> ikon = new Dictionary<string, Sprite>(); static readonly Dictionary<string, AudioClip> ses = new Dictionary<string, AudioClip>();
        public static Vector3 V(V3 v) => new Vector3(v.x, v.y, v.z); public static V3 V(Vector3 v) => new V3(v.x, v.y, v.z); public static Quaternion Q(Q4 q) => new Quaternion(q.x, q.y, q.z, q.w);

        static byte[] Veri(string yol) { var t = Resources.Load<TextAsset>(yol); if (t == null) throw new Exception("dosya yok: " + yol); var b = t.bytes; Resources.UnloadAsset(t); return b; }
        public static T Al<T>(string yol) where T : UnityEngine.Object { var o = Resources.Load<T>(yol); if (o == null) Debug.LogError("Kaynak yok: " + yol); return o; }
        public static Sprite Ikon(string ad) { if (!ikon.TryGetValue(ad, out var s)) { var t = Al<Texture2D>("Ikon/" + ad); float k = ad.StartsWith("kutu") ? 14 : ad == "hap" ? 31 : 0; s = t == null ? null : Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, new Vector4(k, k, k, k)); ikon[ad] = s; } return s; }
        public static AudioClip Ses(string ad) { if (!ses.TryGetValue(ad, out var s)) { s = Al<AudioClip>("Ses/" + ad); ses[ad] = s; } return s; }
        public static Shader Golge(string ad) => Al<Shader>("Golge/" + ad);

        public static IEnumerator Yukle()
        {
            yazi = Al<Font>("Yazi/Barlow"); iskelet = Iskelet.Oku(Veri("Model/Iskelet"), Veri("Model/Hareket")); ilerleme = .06f; yield return null;
            harita = Harita.Oku(Veri("Carpisma")); ilerleme = .1f; yield return null; gezinme = new Gezinme(harita, Kural.BASLANGIC); ilerleme = .16f; yield return null;
            foreach (var a in new[] { "Ali", "Gurbet", "Terorist" }) { Kisi(a); ilerleme += .03f; yield return null; } foreach (var a in new[] { "Tufek", "Tabanca", "Bicak", "Zirhli" }) { Kati(a); ilerleme += .02f; yield return null; }
            foreach (var _ in Sirala("Model/Esya", (ad, m, mat) => { esya[ad] = m; esyaMat[ad] = mat; })) { }
            var kok = new GameObject("Sehir").transform; UnityEngine.Object.DontDestroyOnLoad(kok.gameObject); sehir = kok; int n = 0;
            foreach (var _ in Sirala("Model/Sehir", (ad, m, mat) => { var g = new GameObject(ad); g.transform.SetParent(kok, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = mat; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; if (ad.StartsWith("uzak") || ad == "zemin") r.shadowCastingMode = ShadowCastingMode.Off; g.isStatic = true; })) { if (++n % 6 == 0) { ilerleme = Mathf.Min(.98f, ilerleme + .038f); yield return null; } }
            GC.Collect(); ilerleme = 1;
        }

        static IEnumerable<int> Sirala(string yol, Action<string, Mesh, Material[]> ver) { var e = Haritadan(Veri(yol), ver); while (e.MoveNext()) yield return 0; }
        static IEnumerator<int> Haritadan(byte[] b, Action<string, Mesh, Material[]> ver)
        {
            int p = 0; int I() { int v = BitConverter.ToInt32(b, p); p += 4; return v; } string S() { int l = b[p++]; string s = Encoding.UTF8.GetString(b, p, l); p += l; return s; }
            if (I() != 0x31484152) throw new Exception("harita modeli tanınmadı"); var mat = new Material[I()]; for (int i = 0; i < mat.Length; i++) mat[i] = YuzeyMalz(S()); int say = I();
            for (int k = 0; k < say; k++)
            {
                string ad = S(); int n = I(), alt = I(); var m = new Mesh { name = ad }; m.SetVertexBufferParams(n, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2));
                var d = new NativeArray<HK>(n, Allocator.Temp, NativeArrayOptions.UninitializedMemory); Kopyala(b, p, d, n); m.SetVertexBufferData(d, 0, 0, n, 0, MeshUpdateFlags.DontRecalculateBounds); d.Dispose(); p += n * 28;
                int q = p, top = 0; for (int i = 0; i < alt; i++) { int c = BitConverter.ToInt32(b, q + 4); q += 8 + c * (n < 65536 ? 2 : 4); top += c; }
                m.SetIndexBufferParams(top, n < 65536 ? IndexFormat.UInt16 : IndexFormat.UInt32); m.subMeshCount = alt; var kul = new Material[alt]; int bas = 0; var f = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
                for (int i = 0; i < alt; i++)
                {
                    kul[i] = mat[I()]; int c = I(); if (n < 65536) { var x = new NativeArray<ushort>(c, Allocator.Temp, NativeArrayOptions.UninitializedMemory); Kopyala(b, p, x, c); m.SetIndexBufferData(x, 0, bas, c, f); x.Dispose(); p += c * 2; } else { var x = new NativeArray<int>(c, Allocator.Temp, NativeArrayOptions.UninitializedMemory); Kopyala(b, p, x, c); m.SetIndexBufferData(x, 0, bas, c, f); x.Dispose(); p += c * 4; }
                    m.SetSubMesh(i, new SubMeshDescriptor(bas, c), f); bas += c;
                }
                m.RecalculateBounds(); m.UploadMeshData(true); ver(ad, m, kul); yield return k;
            }
        }
        static void Kopyala<T>(byte[] b, int p, NativeArray<T> d, int n) where T : struct { MemoryMarshal.Cast<byte, T>(new ReadOnlySpan<byte>(b, p, n * Marshal.SizeOf<T>())).CopyTo(d.AsSpan()); }

        static Vector3[] V3Oku(byte[] b, ref int p, int n) { var o = new Vector3[n]; for (int i = 0; i < n; i++, p += 12) o[i] = new Vector3(BitConverter.ToSingle(b, p), BitConverter.ToSingle(b, p + 4), BitConverter.ToSingle(b, p + 8)); return o; }
        static Mesh[] Model(string ad, bool kemikli)
        {
            var b = Veri("Model/" + ad); int p = 8, L = BitConverter.ToInt32(b, 4); var o = new Mesh[L]; Matrix4x4[] bp = null;
            if (kemikli) { int g = ad == "Gurbet" ? 1 : 0; bp = new Matrix4x4[iskelet.Say]; for (int i = 0; i < bp.Length; i++) bp[i] = Matrix4x4.TRS(V(iskelet.yerDunya[g][i]), Q(iskelet.donDunya[i]), Vector3.one).inverse; }
            for (int l = 0; l < L; l++)
            {
                int n = BitConverter.ToInt32(b, p), c = BitConverter.ToInt32(b, p + 4); p += 8; var m = new Mesh { name = ad + "_LOD" + l }; m.vertices = V3Oku(b, ref p, n); m.normals = V3Oku(b, ref p, n); var uv = new Vector2[n]; for (int i = 0; i < n; i++, p += 8) uv[i] = new Vector2(BitConverter.ToSingle(b, p), BitConverter.ToSingle(b, p + 4)); m.uv = uv;
                if (kemikli) { var w = new BoneWeight[n]; const float K = 1 / 255f; for (int i = 0; i < n; i++) { int a = p + i * 4, z = p + n * 4 + i * 4; w[i] = new BoneWeight { boneIndex0 = b[a], boneIndex1 = b[a + 1], boneIndex2 = b[a + 2], boneIndex3 = b[a + 3], weight0 = b[z] * K, weight1 = b[z + 1] * K, weight2 = b[z + 2] * K, weight3 = b[z + 3] * K }; } p += n * 8; m.boneWeights = w; m.bindposes = bp; }
                var t = new int[c]; Buffer.BlockCopy(b, p, t, 0, c * 4); p += c * 4; m.SetTriangles(t, 0, true); m.UploadMeshData(true); o[l] = m;
            }
            return o;
        }
        public static Mesh[] Kisi(string ad) { if (!ag.TryGetValue(ad, out var m)) ag[ad] = m = Model(ad, true); return m; }
        public static Mesh[] Kati(string ad) { if (!ag.TryGetValue(ad, out var m)) ag[ad] = m = Model(ad, false); return m; }
        static readonly Dictionary<string, Material[]> esyaMat = new Dictionary<string, Material[]>(); public static Mesh Esya(string ad) => esya[ad]; public static Material[] EsyaMalz(string ad) => esyaMat[ad];

        static Material YuzeyMalz(string ad)
        {
            string k = "H_" + ad; if (malz.TryGetValue(k, out var m)) return m; m = new Material(Golge("Yuzey")) { name = k }; m.SetTexture("_MainTex", Al<Texture2D>("Doku/" + k + "_Renk")); m.SetTexture("_NormalMap", Al<Texture2D>("Doku/" + k + "_Normal")); m.SetFloat("_Parlak", ad == "Boya" ? .5f : ad == "Oluklu" || ad == "Pas" ? .35f : ad.StartsWith("Asfalt") || ad == "Karo" ? .22f : .07f); malz[k] = m; return m;
        }
        public static Material YuzeyM(string ad) => YuzeyMalz(ad);
        /// <summary>Karakter ve silah malzemesi. Doku adı normalinkinden farklı olabilir (terörist ve rehine renkleri).</summary>
        public static Material KarakterM(string renk, string normal, bool mp)
        {
            string k = "K_" + renk; if (malz.TryGetValue(k, out var m)) return m; m = new Material(Golge("Karakter")) { name = k }; m.SetTexture("_MainTex", Al<Texture2D>("Doku/K_" + renk + "_Renk")); m.SetTexture("_NormalMap", Al<Texture2D>("Doku/K_" + normal + "_Normal")); if (mp) { m.SetTexture("_MP", Al<Texture2D>("Doku/K_" + renk + "_MP")); m.SetFloat("_MPVar", 1); } malz[k] = m; return m;
        }
        public static Material ParcaM(string ikonAd, bool ekle, bool isikli)
        {
            string k = "P_" + ikonAd + ekle + isikli; if (malz.TryGetValue(k, out var m)) return m; m = new Material(Golge("Parca")) { name = k }; m.SetTexture("_MainTex", ikonAd == "" ? Texture2D.whiteTexture : (Texture)Al<Texture2D>("Ikon/" + ikonAd)); m.SetFloat("_Src", (float)BlendMode.SrcAlpha); m.SetFloat("_Dst", (float)(ekle ? BlendMode.One : BlendMode.OneMinusSrcAlpha)); m.SetFloat("_Isikli", isikli ? 1 : 0); malz[k] = m; return m;
        }
        public static void IsiParlaklik(float v) { foreach (var e in malz) if (e.Key.StartsWith("K_") && !e.Key.Contains("Tufek") && !e.Key.Contains("Tabanca") && !e.Key.Contains("Bicak")) e.Value.SetFloat("_Isi", v); }
    }
}
