using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// URP/Lit PBR malzemeleri: BaseColor (sRGB), Normal, MetallicSmoothness (R metal, A pürüzsüzlük).
    /// Kaynak glTF'deki metal/pürüzlülük haritaları URP biçimine çevrilmiş olarak Art/Textures altındadır.
    /// </summary>
    public static class SCMaterialBuilder
    {
        public static Shader LitShader()
        {
            var s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) Debug.LogError("[SonCephe] URP Lit shader bulunamadı. Proje URP kullanmalı (Kurulum URP varlığını oluşturur).");
            return s;
        }

        public static Material GetOrCreate(string name)
        {
            string path = SCPaths.MaterialPath(name);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            var shader = LitShader();
            if (shader == null) return null;
            if (mat == null)
            {
                Directory.CreateDirectory(SCPaths.Materials);
                mat = new Material(shader) { name = "M_" + name };
                AssetDatabase.CreateAsset(mat, path);
            }
            else if (mat.shader != shader) mat.shader = shader;

            string dir = SCPaths.Textures + "/" + name + "/";
            var baseTex = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + name + "_BaseColor.jpg");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + name + "_Normal.jpg");
            var ms = AssetDatabase.LoadAssetAtPath<Texture2D>(dir + name + "_MetallicSmoothness.png");

            mat.SetColor("_BaseColor", Color.white);
            if (baseTex != null) { mat.SetTexture("_BaseMap", baseTex); mat.mainTexture = baseTex; }
            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.SetFloat("_BumpScale", 1f);
                mat.EnableKeyword("_NORMALMAP");
            }
            else mat.DisableKeyword("_NORMALMAP");

            if (ms != null)
            {
                mat.SetTexture("_MetallicGlossMap", ms);
                mat.SetFloat("_Smoothness", 1f);       // haritanın alfa kanalı ile çarpılır
                mat.SetFloat("_SmoothnessTextureChannel", 0f);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            else
            {
                mat.DisableKeyword("_METALLICSPECGLOSSMAP");
                Vector2 f = SCPaths.MaterialFactors.TryGetValue(name, out var v) ? v : new Vector2(0f, 0.6f);
                mat.SetFloat("_Metallic", f.x);
                mat.SetFloat("_Smoothness", 1f - f.y);
            }

            bool character = SCPaths.IsCharacter(name);
            // kaynak modeller çift yüzlü (doubleSided); karakter kıyafet/saç kenarları için arka yüzü de çiz
            mat.SetFloat("_Cull", character ? (float)CullMode.Off : (float)CullMode.Back);
            mat.doubleSidedGI = character;
            mat.enableInstancing = !character;
            mat.SetFloat("_EnvironmentReflections", 1f);
            mat.SetFloat("_SpecularHighlights", 1f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        public static void BuildAll()
        {
            foreach (var n in SCPaths.Humans) GetOrCreate(n);
            GetOrCreate(SCPaths.Dog);
            foreach (var n in SCPaths.Weapons) GetOrCreate(n);
            foreach (var n in SCPaths.Props) GetOrCreate(n);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Basit tek renkli URP malzemesi (test sahnesi zemini, rampalar).</summary>
        public static Material Solid(string name, Color c, float smooth = 0.2f, Texture2D tex = null)
        {
            string path = SCPaths.Materials + "/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Directory.CreateDirectory(SCPaths.Materials);
                mat = new Material(LitShader()) { name = name };
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", c);
            mat.SetFloat("_Smoothness", smooth);
            mat.SetFloat("_Metallic", 0f);
            if (tex != null) { mat.SetTexture("_BaseMap", tex); mat.SetTextureScale("_BaseMap", new Vector2(1f, 1f)); }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        /// <summary>Ölçek algısı için 1 m'lik ızgara dokusu (PNG olarak kaydedilir).</summary>
        public static Texture2D GridTexture()
        {
            string path = SCPaths.Materials + "/T_Izgara.png";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex != null) return tex;
            const int N = 256;
            var t = new Texture2D(N, N, TextureFormat.RGB24, true);
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    bool line = x < 3 || y < 3 || x > N - 4 || y > N - 4;
                    bool mid = (x > N / 2 - 1 && x < N / 2 + 1) || (y > N / 2 - 1 && y < N / 2 + 1);
                    float n = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.08f;
                    float v = line ? 0.28f : mid ? 0.42f : 0.5f + n;
                    t.SetPixel(x, y, new Color(v, v * 0.98f, v * 0.95f));
                }
            t.Apply();
            Directory.CreateDirectory(SCPaths.Materials);
            File.WriteAllBytes(path, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
