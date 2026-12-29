using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Map;
using SonCephe.Web;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Web'den aktarılan GLB'leri içe aktarır (üretici: Tools/Aktarim). Ağ, iskelet, URP malzemesi, çoklu kopya (OrnekCizici) ve klip üretir.
    /// Belgede "insan" yazıyorsa Humanoid avatar kurulur, klipler Humanoid kas eğrilerine çevrilir; böylece bütün karakterlerde oynar.
    /// Dokular dosyanın dışındadır (../Dokular) ve SCImportPostprocessor kurallarıyla içe aktarılır.
    /// </summary>
    [ScriptedImporter(3, "glb", 2000)]
    public sealed class SCWebModelImporter : ScriptedImporter
    {
        const string LitYol = "Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader";
        const string UnlitYol = "Packages/com.unity.render-pipelines.universal/Shaders/Unlit.shader";
        public const string WebLitYol = "Assets/SonCephe/Art/Shaders/SC_WebLit.shader";

        /// <summary>Çalışırken ağ verisi okunacak modeller (çarpışma, etek kumaşı).</summary>
        public bool okunabilir;

        static string Coz(string glb, string uri)
        {
            string k = Path.GetDirectoryName(glb).Replace('\\', '/') + "/" + Uri.UnescapeDataString(uri);
            var p = new List<string>();
            foreach (var x in k.Split('/')) { if (x == "..") p.RemoveAt(p.Count - 1); else if (x != "." && x.Length > 0) p.Add(x); }
            return string.Join("/", p);
        }

        // Unity bu işlevi adıyla bulur: dönen varlıklar bu dosyadan önce içe aktarılır
        static string[] GatherDependenciesFromSourceFile(string path)
        {
            var l = new List<string> { LitYol, UnlitYol, WebLitYol };
            try
            {
                var g = new GlbBelge(File.ReadAllBytes(path));
                foreach (var u in g.DokuYollari()) l.Add(Coz(path, u));
                for (int i = 0; i < g.Liste("materials").Count; i++) { string y = OzelGolge(GlbBelge.Sc(g.Oge("materials", i))); if (y != null && !l.Contains(y)) l.Add(y); }
                SCWebAgEk.Bagimli(g, l);
            }
            catch (Exception e) { Debug.LogError("[SonCephe] " + path + ": " + e.Message); }
            return l.ToArray();
        }

        public override void OnImportAsset(AssetImportContext ctx)
        {
            GlbBelge g;
            try { g = new GlbBelge(File.ReadAllBytes(ctx.assetPath)); }
            catch (Exception e) { ctx.LogImportError(ctx.assetPath + ": GLB okunamadı: " + e.Message); return; }
            var bilgi = g.Bilgi;
            bool insan = SCJson.B(SCJson.Get(bilgi, "insan"));
            SCWebAgEk.Basla();

            var malzeme = new Material[g.Liste("materials").Count];
            for (int i = 0; i < malzeme.Length; i++)
            {
                malzeme[i] = MalzemeYap(ctx, g, i);
                ctx.AddObjectToAsset("mat" + i, malzeme[i]);
            }

            // ---- düğümler
            var dugum = g.Liste("nodes");
            var T = new Transform[dugum.Count];
            var kok = new GameObject(Path.GetFileNameWithoutExtension(ctx.assetPath));
            var adlar = new HashSet<string>();
            for (int i = 0; i < T.Length; i++)
            {
                var d = SCJson.O(dugum[i]);
                string ad = SCJson.S(SCJson.Get(d, "name"));
                if (ad.Length == 0) ad = "dugum" + i;
                // avatar kemikleri adıyla bulunur: adlar tek olmalı
                if (!adlar.Add(ad)) { int n = 1; while (!adlar.Add(ad + "_" + n)) n++; ad += "_" + n; }
                T[i] = new GameObject(ad).transform;
                T[i].SetParent(kok.transform, false);
            }
            for (int i = 0; i < T.Length; i++)
                foreach (var c in SCJson.L(SCJson.Get(SCJson.O(dugum[i]), "children"))) T[SCJson.I(c)].SetParent(T[i], false);
            for (int i = 0; i < T.Length; i++)
            {
                var d = SCJson.O(dugum[i]);
                if (SCJson.Get(d, "translation") != null) T[i].localPosition = WebKoordinat.Nokta(SCJson.V3(SCJson.Get(d, "translation")));
                var q = SCJson.L(SCJson.Get(d, "rotation"));
                if (q.Count == 4) T[i].localRotation = WebKoordinat.Donus(SCJson.F(q[0]), SCJson.F(q[1]), SCJson.F(q[2]), SCJson.F(q[3])).normalized;
                if (SCJson.Get(d, "scale") != null) T[i].localScale = SCJson.V3(SCJson.Get(d, "scale"));
            }

            // ---- ağlar
            var aglar = new Dictionary<string, Mesh>();
            for (int i = 0; i < T.Length; i++)
            {
                var d = SCJson.O(dugum[i]);
                if (SCJson.Get(d, "mesh") == null) continue;
                int m = SCJson.I(SCJson.Get(d, "mesh")), deri = SCJson.I(SCJson.Get(d, "skin"), -1);
                string anahtar = m + "/" + deri;
                var md = g.Oge("meshes", m);
                var pr = SCJson.L(SCJson.Get(md, "primitives"));
                if (!aglar.TryGetValue(anahtar, out var ag))
                {
                    ag = SCWebAgEk.Var(pr) ? SCWebAgEk.AgYap(ctx, g, md, SCJson.O(pr[0]), malzeme, deri >= 0 ? Bagla(g, deri) : null, anahtar) : AgYap(ctx, g, md, pr, malzeme);
                    if (deri >= 0) ag.bindposes = Bagla(g, deri);
                    ag.UploadMeshData(!okunabilir && !SCWebAgEk.Okunur(ag.name));
                    aglar[anahtar] = ag;
                    ctx.AddObjectToAsset("ag" + anahtar, ag);
                }
                var ml = new Material[pr.Count];
                for (int k = 0; k < ml.Length; k++) ml[k] = malzeme[SCJson.I(SCJson.Get(SCJson.O(pr[k]), "material"))];
                bool golge = SCJson.I(SCJson.Get(GlbBelge.Sc(d), "golge")) == 1;
                var ornek = SCJson.O(SCJson.Get(SCJson.O(SCJson.Get(d, "extensions")), "EXT_mesh_gpu_instancing"));
                if (ornek != null)
                {
                    OrnekYap(g, SCJson.O(SCJson.Get(ornek, "attributes")), T[i].gameObject.AddComponent<OrnekCizici>(), ag, ml, golge);
                    continue;
                }
                Renderer r;
                if (deri >= 0)
                {
                    var s = T[i].gameObject.AddComponent<SkinnedMeshRenderer>();
                    var kemik = SCJson.L(SCJson.Get(g.Oge("skins", deri), "joints"));
                    var b = new Transform[kemik.Count];
                    for (int k = 0; k < b.Length; k++) b[k] = T[SCJson.I(kemik[k])];
                    s.bones = b;
                    s.sharedMesh = ag;
                    s.rootBone = Array.Find(b, x => x.name == "Hips") ?? b[0];
                    s.localBounds = DeriSiniri(ag, s);
                    s.updateWhenOffscreen = false;
                    r = s;
                }
                else
                {
                    T[i].gameObject.AddComponent<MeshFilter>().sharedMesh = ag;
                    r = T[i].gameObject.AddComponent<MeshRenderer>();
                }
                r.sharedMaterials = ml;
                SCWebAgEk.Tak(T[i].gameObject, ag);
                r.shadowCastingMode = golge || deri >= 0 ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }

            // ---- avatar ve klipler
            Avatar avatar = null;
            if (insan)
            {
                avatar = SCWebAvatar.Kur(kok, out string hata);
                if (avatar == null || !avatar.isValid || !avatar.isHuman) { ctx.LogImportError(ctx.assetPath + ": Humanoid avatar kurulamadı: " + hata); avatar = null; }
                else
                {
                    avatar.name = kok.name + "Avatar";
                    ctx.AddObjectToAsset("avatar", avatar);
                    var an = kok.AddComponent<Animator>();
                    an.avatar = avatar;
                    an.applyRootMotion = false;
                    an.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                }
            }
            var kl = g.Liste("animations");
            for (int i = 0; i < kl.Count; i++)
            {
                var c = SCWebKlip.Yap(g, SCJson.O(kl[i]), T, kok, avatar);
                if (c != null) ctx.AddObjectToAsset("klip" + c.name, c);
            }
            if (!insan && kl.Count > 0) kok.AddComponent<Animator>().cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            ctx.AddObjectToAsset("kok", kok);
            ctx.SetMainObject(kok);
        }

        // ------------------------------------------------------------ ağ
        static Vector3[] V3(float[] d, bool cevir)
        {
            var o = new Vector3[d.Length / 3];
            float s = cevir ? -1f : 1f;
            for (int i = 0; i < o.Length; i++) o[i] = new Vector3(s * d[i * 3], d[i * 3 + 1], d[i * 3 + 2]);
            return o;
        }

        static Mesh AgYap(AssetImportContext ctx, GlbBelge g, Dictionary<string, object> md, List<object> pr, Material[] malzeme)
        {
            // aktarıcı bir ağın bütün parçalarını aynı köşe dizisine yazar; başka kaynaktan gelirse diziler art arda eklenir
            var mesh = new Mesh { name = SCJson.S(SCJson.Get(md, "name"), "ag") };
            var P = new List<Vector3>(); var N = new List<Vector3>(); var U0 = new List<Vector2>(); var U1 = new List<Vector2>(); var U2 = new List<Vector4>(); var U3 = new List<Vector4>(); var C = new List<Color>(); var W = new List<BoneWeight>();
            var tabanlar = new Dictionary<int, int>();
            var alt = new List<int[]>();
            bool egim = false;
            foreach (var o in pr)
            {
                var p = SCJson.O(o);
                var a = SCJson.O(SCJson.Get(p, "attributes"));
                int pos = SCJson.I(SCJson.Get(a, "POSITION"));
                if (!tabanlar.TryGetValue(pos, out int b))
                {
                    tabanlar[pos] = b = P.Count;
                    var v = V3(g.Ondalik(pos, out _), true);
                    P.AddRange(v);
                    if (SCJson.Get(a, "NORMAL") != null) N.AddRange(V3(g.Ondalik(SCJson.I(a["NORMAL"]), out _), true));
                    Uv(g, a, "TEXCOORD_0", U0, P.Count); Uv(g, a, "TEXCOORD_1", U1, P.Count);
                    Ozel(g, a, "_UV2", U2, P.Count); Ozel(g, a, "_UV3", U3, P.Count);
                    if (SCJson.Get(a, "COLOR_0") != null)
                    {
                        var c = g.Ondalik(SCJson.I(a["COLOR_0"]), out int k);
                        while (C.Count < b) C.Add(Color.white);
                        for (int i = 0; i < v.Length; i++) C.Add(new Color(c[i * k], c[i * k + 1], c[i * k + 2], k > 3 ? c[i * k + 3] : 1f));
                    }
                    if (SCJson.Get(a, "JOINTS_0") != null)
                    {
                        var j = g.Tam(SCJson.I(a["JOINTS_0"]), out _); var w = g.Ondalik(SCJson.I(a["WEIGHTS_0"]), out _);
                        while (W.Count < b) W.Add(new BoneWeight { weight0 = 1f });
                        for (int i = 0; i < v.Length; i++) W.Add(Agirlik(j, w, i * 4));
                    }
                }
                var ix = g.Tam(SCJson.I(SCJson.Get(p, "indices")), out _);
                for (int i = 0; i + 2 < ix.Length; i += 3) { int t = ix[i + 1]; ix[i] += b; ix[i + 1] = ix[i + 2] + b; ix[i + 2] = t + b; }
                alt.Add(ix);
                int mt = SCJson.I(SCJson.Get(p, "material"), -1);
                if (mt >= 0 && malzeme[mt].HasProperty("_BumpMap") && malzeme[mt].GetTexture("_BumpMap") != null) egim = true;
            }
            if (P.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(P);
            if (U0.Count > 0) { Tamamla(U0, P.Count); mesh.SetUVs(0, U0); }
            if (U1.Count > 0) { Tamamla(U1, P.Count); mesh.SetUVs(1, U1); }
            if (U2.Count > 0) { while (U2.Count < P.Count) U2.Add(Vector4.zero); mesh.SetUVs(2, U2); }
            if (U3.Count > 0) { while (U3.Count < P.Count) U3.Add(Vector4.zero); mesh.SetUVs(3, U3); }
            if (C.Count > 0) { while (C.Count < P.Count) C.Add(Color.white); mesh.SetColors(C); }
            if (W.Count > 0) { while (W.Count < P.Count) W.Add(new BoneWeight { weight0 = 1f }); mesh.boneWeights = W.ToArray(); }
            mesh.subMeshCount = alt.Count;
            for (int i = 0; i < alt.Count; i++) mesh.SetTriangles(alt[i], i, false);
            if (N.Count == P.Count) mesh.SetNormals(N); else mesh.RecalculateNormals();
            if (egim && U0.Count > 0) mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            MeshUtility.Optimize(mesh);
            return mesh;
        }

        static void Tamamla(List<Vector2> l, int n) { while (l.Count < n) l.Add(Vector2.zero); }

        static void Uv(GlbBelge g, Dictionary<string, object> a, string k, List<Vector2> l, int son)
        {
            if (SCJson.Get(a, k) == null) return;
            var d = g.Ondalik(SCJson.I(a[k]), out _);
            Tamamla(l, son - d.Length / 2);
            for (int i = 0; i < d.Length; i += 2) l.Add(new Vector2(d[i], 1f - d[i + 1]));
        }

        /// <summary>Gölgelendiricinin köşe verisi (4'lü): değerler web'deki gibi durur, eksen çevrimi gölgelendiricidedir.</summary>
        static void Ozel(GlbBelge g, Dictionary<string, object> a, string k, List<Vector4> l, int son)
        {
            if (SCJson.Get(a, k) == null) return;
            var d = g.Ondalik(SCJson.I(a[k]), out _);
            while (l.Count < son - d.Length / 4) l.Add(Vector4.zero);
            for (int i = 0; i + 3 < d.Length; i += 4) l.Add(new Vector4(d[i], d[i + 1], d[i + 2], d[i + 3]));
        }

        internal static BoneWeight Agirlik(int[] j, float[] w, int i)
        {
            // Unity ağırlıkları büyükten küçüğe bekler
            for (int a = 0; a < 3; a++)
                for (int b = a + 1; b < 4; b++)
                    if (w[i + b] > w[i + a]) { (w[i + a], w[i + b]) = (w[i + b], w[i + a]); (j[i + a], j[i + b]) = (j[i + b], j[i + a]); }
            return new BoneWeight
            {
                boneIndex0 = j[i], boneIndex1 = j[i + 1], boneIndex2 = j[i + 2], boneIndex3 = j[i + 3],
                weight0 = w[i], weight1 = w[i + 1], weight2 = w[i + 2], weight3 = w[i + 3],
            };
        }

        static Matrix4x4[] Bagla(GlbBelge g, int deri)
        {
            var d = g.Ondalik(SCJson.I(SCJson.Get(g.Oge("skins", deri), "inverseBindMatrices")), out _);
            var o = new Matrix4x4[d.Length / 16];
            for (int i = 0; i < o.Length; i++)
            {
                var m = new Matrix4x4();
                for (int k = 0; k < 16; k++) m[k] = d[i * 16 + k];   // ikisi de sütun sıralı
                o[i] = WebKoordinat.Matris(m);
            }
            return o;
        }

        /// <summary>Kök kemiğe göre sınır: her duruşu (yatma, zıplama) içine alacak kadar geniş; yoksa karakter kamera kenarında kaybolur.</summary>
        static Bounds DeriSiniri(Mesh ag, SkinnedMeshRenderer s)
        {
            var b = ag.bounds;
            var kok = s.rootBone;
            float k = Mathf.Max(1e-4f, kok.lossyScale.y / Mathf.Max(1e-4f, s.transform.lossyScale.y));
            return new Bounds(Vector3.zero, Vector3.one * (b.size.magnitude * 1.25f / k));
        }

        static void OrnekYap(GlbBelge g, Dictionary<string, object> a, OrnekCizici o, Mesh ag, Material[] ml, bool golge)
        {
            var q = g.Ondalik(SCJson.I(a["ROTATION"]), out _);
            var d = new Quaternion[q.Length / 4];
            for (int i = 0; i < d.Length; i++) d[i] = WebKoordinat.Donus(q[i * 4], q[i * 4 + 1], q[i * 4 + 2], q[i * 4 + 3]).normalized;
            o.ag = ag; o.malzemeler = ml; o.donusler = d;
            o.yerler = V3(g.Ondalik(SCJson.I(a["TRANSLATION"]), out _), true);
            o.olcekler = V3(g.Ondalik(SCJson.I(a["SCALE"]), out _), false);
            o.golge = golge ? ShadowCastingMode.On : ShadowCastingMode.Off;
            if (SCJson.Get(a, "_COLOR_0") == null) return;
            var c = g.Ondalik(SCJson.I(a["_COLOR_0"]), out _);
            o.renkler = new Color32[d.Length];
            for (int i = 0; i < d.Length; i++) o.renkler[i] = new Color(c[i * 3], c[i * 3 + 1], c[i * 3 + 2]).gamma;   // web kopya rengi doğrusaldır
        }

        // ------------------------------------------------------------ malzeme
        internal static Texture2D Doku(AssetImportContext ctx, GlbBelge g, int no, string ne)
        {
            string y = Coz(ctx.assetPath, g.DokuYolu(no));
            ctx.DependsOnArtifact(y);
            var t = AssetDatabase.LoadAssetAtPath<Texture2D>(y);
            if (t == null) ctx.LogImportError(ctx.assetPath + ": " + ne + " dokusu bulunamadı: " + y);
            return t;
        }

        static void Koy(AssetImportContext ctx, GlbBelge g, Material m, string ozellik, Dictionary<string, object> bilgi, bool donusum)
        {
            m.SetTexture(ozellik, Doku(ctx, g, SCJson.I(SCJson.Get(bilgi, "index")), ozellik));
            var or = SCJson.L(SCJson.Get(SCJson.O(SCJson.Get(bilgi, "extras")), "or"));
            if (!donusum || or.Count != 4) return;
            float rx = SCJson.F(or[0]), ry = SCJson.F(or[1]), ox = SCJson.F(or[2]), oy = SCJson.F(or[3]);
            m.SetTextureScale(ozellik, new Vector2(rx, ry));
            m.SetTextureOffset(ozellik, new Vector2(ox, 1f - ry - oy));
        }

        /// <summary>Web'de gölgelendiriciyle yapılan görünüm (extras.sc.sh, örn. "SC_Buz") → Art/Shaders'taki karşılığı; yoksa null.</summary>
        static string OzelGolge(Dictionary<string, object> x)
        {
            string ad = SCJson.S(SCJson.Get(x, "sh"));
            return ad.Length > 0 ? "Assets/SonCephe/Art/Shaders/" + ad + ".shader" : null;
        }

        static Material MalzemeYap(AssetImportContext ctx, GlbBelge g, int no)
        {
            var d = g.Oge("materials", no);
            var x = GlbBelge.Sc(d);
            if (SCJson.Get(x, "golgeci") != null) return SCWebAgEk.Malzeme(ctx, g, d, x, no);
            var p = SCJson.O(SCJson.Get(d, "pbrMetallicRoughness"));
            bool isiksiz = SCJson.I(SCJson.Get(x, "isiksiz")) == 1, noktaRenk = SCJson.I(SCJson.Get(x, "noktaRenk")) == 1 || SCJson.I(SCJson.Get(x, "ornekRenk")) == 1 || SCJson.Get(x, "kay") != null || SCJson.I(SCJson.Get(x, "tekNormal")) == 1;
            string yol = OzelGolge(x) ?? (noktaRenk ? WebLitYol : isiksiz ? UnlitYol : LitYol);
            ctx.DependsOnArtifact(yol);
            var sh = AssetDatabase.LoadAssetAtPath<Shader>(yol);
            if (sh == null) { ctx.LogImportError(ctx.assetPath + ": gölgelendirici yok: " + yol); sh = Shader.Find("Universal Render Pipeline/Lit"); }
            var m = new Material(sh) { name = SCJson.S(SCJson.Get(d, "name"), "mat" + no), enableInstancing = true };
            var c = SCJson.L(SCJson.Get(p, "baseColorFactor"));
            if (c.Count == 4) { var r = new Color(SCJson.F(c[0]), SCJson.F(c[1]), SCJson.F(c[2])).gamma; r.a = SCJson.F(c[3]); m.SetColor("_BaseColor", r); }
            if (SCJson.Get(p, "baseColorTexture") != null) Koy(ctx, g, m, "_BaseMap", SCJson.O(p["baseColorTexture"]), true);
            if (noktaRenk) { m.SetFloat("_Isiksiz", isiksiz ? 1f : 0f); if (isiksiz) m.EnableKeyword("_ISIKSIZ"); }
            if (SCJson.I(SCJson.Get(x, "tekNormal")) == 1) m.SetFloat("_TekNormal", 1);
            var kay = SCJson.L(SCJson.Get(x, "kay"));   // web'in polygonOffset'i: aynı düzlemdeki çizgi ve lekeler titremesin
            if (kay.Count == 2) { m.SetFloat("_KayF", SCJson.F(kay[0])); m.SetFloat("_KayU", SCJson.F(kay[1])); }
            if (!isiksiz)
            {
                m.SetFloat("_Metallic", SCJson.F(SCJson.Get(p, "metallicFactor"), 0f));
                m.SetFloat("_Smoothness", 1f - SCJson.F(SCJson.Get(p, "roughnessFactor"), 1f));
                var n = SCJson.O(SCJson.Get(d, "normalTexture"));
                if (n != null) { Koy(ctx, g, m, "_BumpMap", n, false); m.SetFloat("_BumpScale", SCJson.F(SCJson.Get(n, "scale"), 1f)); m.EnableKeyword("_NORMALMAP"); }
                if (SCJson.Get(x, "mos") != null)
                {
                    var t = Doku(ctx, g, SCJson.I(x["mos"]), "_MetallicGlossMap");
                    m.SetTexture("_MetallicGlossMap", t); m.SetFloat("_Smoothness", 1f); m.EnableKeyword("_METALLICSPECGLOSSMAP");
                    float k = SCJson.F(SCJson.Get(x, "kapanma"));
                    if (k > 0f) { m.SetTexture("_OcclusionMap", t); m.SetFloat("_OcclusionStrength", Mathf.Clamp01(k)); m.EnableKeyword("_OCCLUSIONMAP"); }
                }
                var e = SCJson.L(SCJson.Get(d, "emissiveFactor"));
                if (e.Count == 3)
                {
                    m.SetColor("_EmissionColor", new Color(SCJson.F(e[0]), SCJson.F(e[1]), SCJson.F(e[2])).gamma);
                    if (SCJson.Get(d, "emissiveTexture") != null) Koy(ctx, g, m, "_EmissionMap", SCJson.O(d["emissiveTexture"]), false);
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                }
            }
            var sayi = SCJson.O(SCJson.Get(x, "sayi"));
            if (sayi != null) foreach (var kv in sayi) m.SetFloat(kv.Key, SCJson.F(kv.Value));
            string alfa = SCJson.S(SCJson.Get(d, "alphaMode"));
            SCWebMalzeme.Yuzey(m, alfa == "BLEND", SCJson.I(SCJson.Get(x, "ekle")) == 1, alfa == "MASK" ? SCJson.F(SCJson.Get(d, "alphaCutoff"), .5f) : -1f,
                SCJson.B(SCJson.Get(d, "doubleSided")) ? 0 : SCJson.I(SCJson.Get(x, "ters")) == 1 ? 1 : 2);
            return m;
        }
    }
}
