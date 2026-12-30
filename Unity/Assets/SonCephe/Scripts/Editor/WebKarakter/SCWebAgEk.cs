using System;
using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.Web;
using SonCephe.Web.Karakter;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// SCWebModelImporter'ın karakter eki: extras.sc.tur taşıyan ağlarda ayrıntı düzeyleri, 1. şahıs kolu, kol/paça uzatma biçimleri ve gölgelendirici kanalları;
    /// extras.sc.golgeci taşıyan malzemelerde web'in kendi gölgelendirici eklerinin karşılığı (SC_Karakter, SC_KarakterRP, SC_Parasut).
    /// </summary>
    public static class SCWebAgEk
    {
        const string KOK = "Assets/SonCephe/Art/Shaders/";
        static readonly Dictionary<string, string> Golgeci = new Dictionary<string, string>
        {
            { "SonCephe/Karakter", KOK + "SC_Karakter.shader" }, { "SonCephe/KarakterRP", KOK + "SC_KarakterRP.shader" },
            { "SonCephe/Parasut", KOK + "SC_Parasut.shader" }, { "SonCephe/ParasutIp", KOK + "SC_ParasutIp.shader" }, { "SonCephe/FiravunIsik", KOK + "SC_FiravunIsik.shader" },
        };
        sealed class Ek { public string tur; public float birim, yaricap; public Mesh[] lod; public Mesh kol, kolUzun; }
        static readonly Dictionary<Mesh, Ek> Ekler = new Dictionary<Mesh, Ek>();

        public static void Basla() => Ekler.Clear();
        /// <summary>Ayı çantasının kolçağı oyunda omuza göre bükülür (AyiAski): köşeleri okunabilir kalır.</summary>
        public static bool Okunur(string ag) => ag == "RP_aski";
        static Dictionary<string, object> Sc(Dictionary<string, object> pr) => SCJson.O(SCJson.Get(SCJson.O(SCJson.Get(pr, "extras")), "sc"));
        public static bool Var(List<object> pr) => pr.Count > 0 && SCJson.Get(Sc(SCJson.O(pr[0])), "tur") != null;

        public static void Bagimli(GlbBelge g, List<string> l)
        {
            foreach (var m in g.Liste("materials"))
                if (Golgeci.TryGetValue(SCJson.S(SCJson.Get(GlbBelge.Sc(SCJson.O(m)), "golgeci")), out var y) && !l.Contains(y)) l.Add(y);
        }

        public static void Tak(GameObject o, Mesh ag)
        {
            if (!Ekler.TryGetValue(ag, out var e)) return;
            var k = o.AddComponent<KarakterAg>();
            k.tur = e.tur; k.birim = e.birim; k.lod = e.lod; k.kol = e.kol; k.kolUzun = e.kolUzun; k.yaricap = e.yaricap;
        }

        // ------------------------------------------------------------ malzeme
        public static Material Malzeme(AssetImportContext ctx, GlbBelge g, Dictionary<string, object> d, Dictionary<string, object> x, int no)
        {
            string ad = SCJson.S(SCJson.Get(x, "golgeci"));
            Shader sh = null;
            if (Golgeci.TryGetValue(ad, out var yol)) { ctx.DependsOnArtifact(yol); sh = AssetDatabase.LoadAssetAtPath<Shader>(yol); }
            if (sh == null) { ctx.LogImportError(ctx.assetPath + ": gölgelendirici yok: " + ad); sh = Shader.Find("Universal Render Pipeline/Lit"); }
            var m = new Material(sh) { name = SCJson.S(SCJson.Get(d, "name"), "mat" + no) };
            var c = SCJson.L(SCJson.Get(SCJson.O(SCJson.Get(d, "pbrMetallicRoughness")), "baseColorFactor"));
            if (c.Count == 4 && m.HasProperty("_BaseColor")) { var r = new Color(SCJson.F(c[0]), SCJson.F(c[1]), SCJson.F(c[2])).gamma; r.a = 1f; m.SetColor("_BaseColor", r); }
            foreach (var k in SCJson.L(SCJson.Get(x, "anahtar"))) m.EnableKeyword(SCJson.S(k));
            foreach (var k in SCJson.O(SCJson.Get(x, "sayi")) ?? new Dictionary<string, object>()) m.SetFloat(k.Key, SCJson.F(k.Value));
            foreach (var k in SCJson.O(SCJson.Get(x, "vektor")) ?? new Dictionary<string, object>()) { var v = SCJson.L(k.Value); m.SetVector(k.Key, new Vector4(SCJson.F(v[0]), SCJson.F(v[1]), SCJson.F(v[2]), v.Count > 3 ? SCJson.F(v[3]) : 0f)); }
            foreach (var k in SCJson.O(SCJson.Get(x, "doku")) ?? new Dictionary<string, object>()) m.SetTexture(k.Key, SCWebModelImporter.Doku(ctx, g, SCJson.I(k.Value), k.Key));
            m.SetFloat("_Cull", SCJson.B(SCJson.Get(d, "doubleSided")) ? 0f : 2f);
            m.doubleSidedGI = SCJson.B(SCJson.Get(d, "doubleSided"));
            return m;
        }

        // ------------------------------------------------------------ ağ
        sealed class Kose
        {
            public int n; public Vector3[] p, nr; public Vector2[] uv; public Vector4[] u1, u2, u3, egim; public Color[] c; public BoneWeight[] w;
            public Vector3[] pacaP, pacaN, kolP, kolN;
        }

        static float[] Al(GlbBelge g, Dictionary<string, object> a, string k, out int b) { b = 0; return SCJson.Get(a, k) == null ? null : g.Ondalik(SCJson.I(a[k]), out b); }
        static float Paket(float x, float y) => Mathf.Round(Mathf.Clamp01(x) * 255f) + Mathf.Round(Mathf.Clamp01(y) * 255f) * 256f;
        static Vector2 Sekizyuz(Vector3 n)
        {
            n /= Mathf.Abs(n.x) + Mathf.Abs(n.y) + Mathf.Abs(n.z);
            if (n.z >= 0f) return new Vector2(n.x, n.y);
            return new Vector2((1f - Mathf.Abs(n.y)) * (n.x >= 0f ? 1f : -1f), (1f - Mathf.Abs(n.x)) * (n.y >= 0f ? 1f : -1f));
        }

        public static Mesh AgYap(AssetImportContext ctx, GlbBelge g, Dictionary<string, object> md, Dictionary<string, object> pr, Material[] malzeme, Matrix4x4[] bagla, string anahtar)
        {
            var sc = Sc(pr); var a = SCJson.O(SCJson.Get(pr, "attributes"));
            string tur = SCJson.S(SCJson.Get(sc, "tur")), ad = SCJson.S(SCJson.Get(md, "name"), "ag");
            float birim = SCJson.F(SCJson.Get(sc, "birim"), 1f);
            var ml = malzeme[SCJson.I(SCJson.Get(pr, "material"))];
            var p = Al(g, a, "POSITION", out _); var nr = Al(g, a, "NORMAL", out _); var uv = Al(g, a, "TEXCOORD_0", out _); var c = Al(g, a, "COLOR_0", out int cb); var w = Al(g, a, "WEIGHTS_0", out _);
            var bolge = Al(g, a, "_BOLGE", out _); var mal = Al(g, a, "_MAL", out _); var sal = Al(g, a, "_SAL", out _); var ksal = Al(g, a, "_KSAL", out _); var kp = Al(g, a, "_KP", out _);
            var pan = Al(g, a, "__PAN", out _); var pann = Al(g, a, "__PANN", out _); var kn = Al(g, a, "_KN", out _); var dk = Al(g, a, "_DK", out _); var oteki = Al(g, a, "_OTEKI", out _); var kno = Al(g, a, "_KNO", out _);
            var eld = SCJson.L(SCJson.Get(sc, "eld")); bool elVar = eld.Count == 4 && bolge != null, kumas = ksal != null, rp = mal != null, kabart = tur == "kostum";
            Vector4 ek = elVar ? new Vector4(SCJson.F(eld[0]), SCJson.F(eld[1]), SCJson.F(eld[2]), SCJson.F(eld[3])) : Vector4.zero;
            int n = p.Length / 3;
            var K = new Kose { n = n, p = new Vector3[n], nr = nr == null ? null : new Vector3[n], uv = uv == null ? null : new Vector2[n], c = c == null ? null : new Color[n] };
            bool u1 = rp || kabart || pan != null || kn != null || ad == "Etek" /* kamuflaj lekelerinin yeri */, u2 = bolge != null || rp || dk != null || oteki != null, u3 = elVar || kumas || kno != null;
            if (u1) K.u1 = new Vector4[n]; if (u2) K.u2 = new Vector4[n]; if (u3) K.u3 = new Vector4[n]; if (kumas) K.egim = new Vector4[n];
            if (pan != null) { K.pacaP = new Vector3[n]; K.pacaN = new Vector3[n]; K.kolP = new Vector3[n]; K.kolN = new Vector3[n]; }
            for (int i = 0; i < n; i++)
            {
                var wp = new Vector3(p[i * 3], p[i * 3 + 1], p[i * 3 + 2]); var wn = nr == null ? Vector3.up : new Vector3(nr[i * 3], nr[i * 3 + 1], nr[i * 3 + 2]).normalized;
                K.p[i] = WebKoordinat.Nokta(wp); if (nr != null) K.nr[i] = WebKoordinat.Nokta(wn);
                if (uv != null) K.uv[i] = new Vector2(uv[i * 2], 1f - uv[i * 2 + 1]);
                if (c != null) K.c[i] = new Color(c[i * cb], c[i * cb + 1], c[i * cb + 2], cb > 3 ? c[i * cb + 3] : 1f);
                var ham = wp / birim;
                if (kn != null) K.u1[i] = new Vector4(kn[i * 3], kn[i * 3 + 1], kn[i * 3 + 2], 0f);
                else if (u1) K.u1[i] = kp != null ? new Vector4(kp[i * 4], kp[i * 4 + 1], kp[i * 4 + 2], 0f) * 1.1f : new Vector4(ham.x, ham.y, ham.z, 0f);
                if (dk != null) K.u2[i] = new Vector4(dk[i * 3], dk[i * 3 + 1], dk[i * 3 + 2], 0f);
                else if (oteki != null) K.u2[i] = new Vector4(oteki[i * 4], oteki[i * 4 + 1], oteki[i * 4 + 2], oteki[i * 4 + 3]);
                else if (rp) K.u2[i] = new Vector4(Paket(mal[i * 4], mal[i * 4 + 1]), Paket(mal[i * 4 + 2], mal[i * 4 + 3]), sal == null ? 0f : Paket(sal[i * 4], sal[i * 4 + 1]), sal == null ? 0f : Paket(sal[i * 4 + 2], sal[i * 4 + 3]));
                else if (bolge != null) K.u2[i] = new Vector4(Paket(bolge[i * 4], bolge[i * 4 + 1]), Paket(bolge[i * 4 + 2], bolge[i * 4 + 3]), elVar ? .014f / ek.y * birim : 0f, 0f);
                if (kno != null) K.u3[i] = new Vector4(kno[i * 3], kno[i * 3 + 1], kno[i * 3 + 2], 0f);
                else if (kumas) { var s = Sekizyuz(wn); K.u3[i] = new Vector4(Paket(ksal[i * 4], ksal[i * 4 + 1]), Paket(ksal[i * 4 + 2], ksal[i * 4 + 3]), s.x, s.y); K.egim[i] = new Vector4(0f, -1f, 0f, 1f); /* gölgelendirici deri dönüşünü bundan bulur: SC_KarakterOrtak.hlsl › DeriKur */ }
                else if (elVar) K.u3[i] = new Vector4((Mathf.Abs(ham.x) - ek.x) * ek.y, (ham.z - ek.z) * ek.y, (ham.y - ek.w) * ek.y, wn.y);
                if (pan != null)
                {   // sivil61.js ve kiyafet.js: kısa paça/kol, bağlama duruşunda uzatılır (sK)
                    float yer = kp != null ? kp[i * 4 + 1] * 1.1f : ham.y; var dp = WebKoordinat.Nokta(new Vector3(pan[i * 4], pan[i * 4 + 1], pan[i * 4 + 2])) * ((kp != null ? 1f : .1f) * birim);
                    var dn = WebKoordinat.Nokta(new Vector3(pann[i * 4], pann[i * 4 + 1], pann[i * 4 + 2])) - K.nr[i];
                    if (yer > .6f) { K.kolP[i] = dp; K.kolN[i] = dn; } else { K.pacaP[i] = dp; K.pacaN[i] = dn; }
                }
            }
            if (w != null)
            {
                var j = g.Tam(SCJson.I(a["JOINTS_0"]), out _); K.w = new BoneWeight[n];
                for (int i = 0; i < n; i++) K.w[i] = SCWebModelImporter.Agirlik(j, w, i * 4);
            }
            var tam = g.Tam(SCJson.I(SCJson.Get(pr, "indices")), out _);
            if (!kumas && K.uv != null && ml.HasProperty("_BumpMap") && ml.GetTexture("_BumpMap") != null)
            {   // eğim tam ağdan bir kez: düzeyler arasında ışık değişmez
                var gecici = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, vertices = K.p, normals = K.nr, uv = K.uv, triangles = Cevir(tam) };
                gecici.RecalculateTangents(); K.egim = gecici.tangents; for (int i = 0; i < K.egim.Length; i++) if (!(((Vector3)K.egim[i]).sqrMagnitude > .25f)) { var e = Vector3.Cross(K.nr[i], Mathf.Abs(K.nr[i].y) < .9f ? Vector3.up : Vector3.right).normalized; K.egim[i] = new Vector4(e.x, e.y, e.z, 1f); } /* düz renk parçada (tek uv noktası) eğim tanımsızdır */ UnityEngine.Object.DestroyImmediate(gecici);
            }
            var o = new Ek { tur = tur, birim = birim };
            var L = new List<Mesh> { Kur(K, tam, ad, bagla) };
            foreach (var q in SCJson.L(SCJson.Get(sc, "lod"))) L.Add(Kur(K, g.Tam(SCJson.I(q), out _), ad + "_d" + L.Count, bagla));
            if (SCJson.Get(sc, "kol") != null) o.kol = Kur(K, g.Tam(SCJson.I(sc["kol"]), out _), ad + "_kol", bagla);
            if (SCJson.Get(sc, "kolUzun") != null) o.kolUzun = Kur(K, g.Tam(SCJson.I(sc["kolUzun"]), out _), ad + "_kolUzun", bagla);
            bool oku = Okunur(ad);
            for (int i = 1; i < L.Count; i++) { L[i].UploadMeshData(!oku); ctx.AddObjectToAsset("ag" + anahtar + "_d" + i, L[i]); }
            if (o.kol != null) { o.kol.UploadMeshData(true); ctx.AddObjectToAsset("ag" + anahtar + "_kol", o.kol); }
            if (o.kolUzun != null) { o.kolUzun.UploadMeshData(true); ctx.AddObjectToAsset("ag" + anahtar + "_kolUzun", o.kolUzun); }
            o.lod = L.ToArray(); o.yaricap = L[0].bounds.extents.magnitude; Ekler[L[0]] = o;
            return L[0];
        }

        static int[] Cevir(int[] ix) { var o = (int[])ix.Clone(); for (int i = 0; i + 2 < o.Length; i += 3) (o[i + 1], o[i + 2]) = (o[i + 2], o[i + 1]); return o; }

        static Mesh Kur(Kose k, int[] ix, string ad, Matrix4x4[] bagla)
        {
            var yer = new int[k.n]; var L = new List<int>(); var o = new int[ix.Length];
            for (int i = 0; i < ix.Length; i++) { int v = ix[i]; if (yer[v] == 0) { L.Add(v); yer[v] = L.Count; } o[i] = yer[v] - 1; }
            T[] Sec<T>(T[] d) { if (d == null) return null; var y = new T[L.Count]; for (int i = 0; i < y.Length; i++) y[i] = d[L[i]]; return y; }
            var m = new Mesh { name = ad }; if (L.Count > 65535) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            m.vertices = Sec(k.p);
            if (k.uv != null) m.SetUVs(0, Sec(k.uv)); if (k.u1 != null) m.SetUVs(1, Sec(k.u1)); if (k.u2 != null) m.SetUVs(2, Sec(k.u2)); if (k.u3 != null) m.SetUVs(3, Sec(k.u3));
            if (k.c != null) m.colors = Sec(k.c);
            if (k.w != null) { m.boneWeights = Sec(k.w); if (bagla != null) m.bindposes = bagla; }
            m.SetTriangles(Cevir(o), 0, false);
            if (k.nr != null) m.normals = Sec(k.nr); else m.RecalculateNormals();
            if (k.egim != null) m.tangents = Sec(k.egim);
            if (k.pacaP != null) { m.AddBlendShapeFrame("Paca", 100f, Sec(k.pacaP), Sec(k.pacaN), null); m.AddBlendShapeFrame("Kol", 100f, Sec(k.kolP), Sec(k.kolN), null); }
            m.RecalculateBounds();
            MeshUtility.Optimize(m);
            return m;
        }
    }
}
