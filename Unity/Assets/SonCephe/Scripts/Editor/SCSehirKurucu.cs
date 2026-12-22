using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SonCephe.Core;
using SonCephe.Map;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static SonCephe.Map.SCJson;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Şehir v2 kurulumu: tarayıcı oyunundaki şehrin dökümünden (Art/Map/Duzen/sehir_duzeni.json) aynı şehri kurar.
    /// "Son Cephe/Harita/Şehri Kur (v2)":
    ///  1) Malzemeler: kit atlasları (Art/Map/Kitler), Tripo malzemeleri, yol/kaldırım/duvar (fotoğraf dokuları), levha atlası, efektler
    ///  2) Prefablar: model başına TEK prefab (Prefabs/Harita/Sehir): LODGroup (FBX LOD0/1/2), basit çarpıştırıcı
    ///     (kutu → BoxCollider, ağaç → kapsül, mesh → _COL ağı), statik bayraklar, GPU Instancing açık malzeme
    ///  3) Sahne (Scenes/Harita/Sehir_v2.unity): 115 m'lik "Sektor_i_j" kökleri; yol/çizgi/kaldırım/duvar birleşik ağları,
    ///     splat boyalı zemin, özel yapılar, girilebilir binalar, örnekler (dönüş + ölçek + renk), lambalar, ateş/duman havuzu,
    ///     yanık izleri, sektör yükleyici; sonunda Belgeler/Sehir_v2_Tekrar_Kullanim.json
    /// Eski harita hattına (SCMapBuilder, _harita_duzeni.json) dokunmaz; bina prefablarını ondan alır.
    /// Koordinat dönüşümü: SehirDonusum (three.js sağ el, +Z güney → Unity sol el, +Z kuzey).
    /// </summary>
    public static class SCSehirKurucu
    {
        public const string ArtMap = SCMapBuilder.ArtMap;
        public const string DuzenYolu = ArtMap + "/Duzen/sehir_duzeni.json";
        public const string KitKaydi = ArtMap + "/Kitler/_kitler.json";
        public const string BinaKaydi = ArtMap + "/Binalar/_binalar.json";
        public const string SplatYolu = ArtMap + "/Duzen/Sehir_Splat_1024.png";
        public const string PrefabDir = SCMapBuilder.PrefabDir + "/Sehir";
        public const string VeriDir = SCMapBuilder.DataDir + "/Sehir";
        public const string AgDir = VeriDir + "/Aglar";
        public const string Sahne = SCMapBuilder.SceneDir + "/Sehir_v2.unity";
        public const string SayimYolu = "Belgeler/Sehir_v2_Tekrar_Kullanim.json";
        const string MatDir = SCMapBuilder.MatDir;

        // z-kavgasını azaltmak için tarayıcıdaki yüksekliklerden 1-2 cm ayrık (ara 0,02 / ana 0,026 / çizgi 0,04 / iz 0,05)
        const float YolAraY = 0.03f, YolAnaY = 0.04f, CizgiY = 0.055f, YanikY = 0.065f, KaldirimY = 0.09f;

        static readonly StringBuilder s_Log = new StringBuilder();
        static int s_Env;
        static readonly Dictionary<string, float> s_Tile = new Dictionary<string, float>();

        // ------------------------------------------------------------------ menüler
        [MenuItem("Son Cephe/Harita/Şehri Kur (v2)", priority = 60)]
        public static void KurMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Calistir(() => { Malzemeler(); Prefablar(); SahneyiKur(); });
        }

        /// <summary>Soru sormadan kurar (toplu iş / bulut derlemesi).</summary>
        public static void KurOtomatik() => Calistir(() => { Malzemeler(); Prefablar(); SahneyiKur(); });

        [MenuItem("Son Cephe/Harita/Şehir v2/1 - Malzemeler", priority = 61)]
        public static void MalzemeMenu() => Calistir(Malzemeler);

        [MenuItem("Son Cephe/Harita/Şehir v2/2 - Prefablar", priority = 62)]
        public static void PrefabMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Calistir(Prefablar);
        }

        [MenuItem("Son Cephe/Harita/Şehir v2/3 - Sahne", priority = 63)]
        public static void SahneMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Calistir(SahneyiKur);
        }

        [MenuItem("Son Cephe/Harita/Şehir v2/4 - Occlusion Culling Fırınla (uzun sürer)", priority = 64)]
        public static void OcclusionMenu()
        {
            if (!File.Exists(Sahne)) { Debug.LogWarning("[Şehir] Önce 'Şehri Kur (v2)' çalıştırın."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var sc = EditorSceneManager.OpenScene(Sahne);
            // fırınlama sırasında bütün sektörler açık olmalı
            foreach (var kokNesne in sc.GetRootGameObjects())
                foreach (var s in kokNesne.GetComponentsInChildren<SehirSektor>(true))
                {
                    if (s.ana != null) s.ana.SetActive(true);
                    if (s.ayrinti != null) s.ayrinti.SetActive(true);
                }
            StaticOcclusionCulling.smallestOccluder = 6f;
            StaticOcclusionCulling.smallestHole = 0.5f;
            StaticOcclusionCulling.Compute();
            EditorSceneManager.SaveScene(sc);
            Debug.Log("[Şehir] Occlusion culling fırınlandı.");
        }

        [MenuItem("Son Cephe/Harita/Şehir v2/Sahneyi Aç", priority = 70)]
        public static void SahneyiAc()
        {
            if (!File.Exists(Sahne)) { Debug.LogWarning("[Şehir] Önce 'Şehri Kur (v2)' çalıştırın."); return; }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(Sahne);
        }

        static void Calistir(Action a)
        {
            s_Log.Clear();
            s_Log.AppendLine("SON CEPHE şehir v2 kurulumu " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            s_Env = SCLayers.Get(SCLayers.Environment);
            try { a(); }
            catch (Exception e) { s_Log.AppendLine("HATA: " + e); Debug.LogException(e); }
            finally
            {
                EditorUtility.ClearProgressBar();
                Directory.CreateDirectory(VeriDir);
                File.WriteAllText(VeriDir + "/Kurulum_Raporu.txt", s_Log.ToString());
                AssetDatabase.Refresh();
                Debug.Log("[Şehir] Bitti. Rapor: " + VeriDir + "/Kurulum_Raporu.txt\n" + s_Log);
            }
        }

        static void Ilerleme(string t, float p) => EditorUtility.DisplayProgressBar("Son Cephe - Şehir v2", t, p);
        static Dictionary<string, object> Json(string path) => O(Parse(File.ReadAllText(path)));
        static void Klasor(string d) { if (!AssetDatabase.IsValidFolder(d)) { Directory.CreateDirectory(d); AssetDatabase.Refresh(); } }
        static Texture2D Doku(string p) => string.IsNullOrEmpty(p) ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(p);

        public static SehirVerisi VeriOku() => SehirVerisi.Coz(File.ReadAllText(DuzenYolu));
        public static SehirKitKayitlari KayitOku() => SehirKitKayitlari.Coz(File.ReadAllText(KitKaydi));
        public static string PrefabYolu(string ad) => PrefabDir + "/" + ad + ".prefab";

        // ------------------------------------------------------------------ 1) malzemeler
        static Material MatVarlik(string name, Shader sh = null)
        {
            Klasor(MatDir);
            string p = MatDir + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (m == null)
            {
                m = new Material(sh != null ? sh : SCMaterialBuilder.LitShader()) { name = name };
                AssetDatabase.CreateAsset(m, p);
            }
            else if (sh != null && m.shader != sh) m.shader = sh;
            return m;
        }

        // SCMapBuilder.SetupLit ile aynı kurulum (orada özel olduğu için burada yinelenir)
        static void Lit(Material m, Texture2D baseTex, Color baseCol, Texture2D nrm, Texture2D ms, float smooth, float metal)
        {
            var lit = SCMaterialBuilder.LitShader();
            if (lit != null && m.shader != lit) m.shader = lit;
            m.SetTexture("_BaseMap", baseTex);
            m.mainTexture = baseTex;
            m.SetColor("_BaseColor", baseCol);
            if (nrm != null) { m.SetTexture("_BumpMap", nrm); m.SetFloat("_BumpScale", 1f); m.EnableKeyword("_NORMALMAP"); }
            else { m.SetTexture("_BumpMap", null); m.DisableKeyword("_NORMALMAP"); }
            if (ms != null)
            {
                m.SetTexture("_MetallicGlossMap", ms);
                m.SetFloat("_Smoothness", 1f);
                m.SetFloat("_SmoothnessTextureChannel", 0f);
                m.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            else
            {
                m.SetTexture("_MetallicGlossMap", null);
                m.DisableKeyword("_METALLICSPECGLOSSMAP");
                m.SetFloat("_Smoothness", smooth);
                m.SetFloat("_Metallic", metal);
            }
            m.enableInstancing = true;   // aynı model + aynı malzeme: GPU instancing
            EditorUtility.SetDirty(m);
        }

        static void AlfaKirp(Material m, float esik, bool ciftYuzlu)
        {
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", esik);
            m.EnableKeyword("_ALPHATEST_ON");
            m.SetFloat("_Cull", ciftYuzlu ? 0f : 2f);
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.renderQueue = (int)RenderQueue.AlphaTest;
        }

        static void Saydam(Material m, bool toplamali = false)
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", toplamali ? 2f : 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", toplamali ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("ShadowCaster", false);
        }

        /// <summary>Doku kaydından (_map_materials.json) malzeme; önce fotoğraf seti (Foto_*), yoksa eski set.</summary>
        static Material DokuMalzemesi(string name, Dictionary<string, object> reg, string set, Color tint, float smooth = 0.25f)
        {
            var e = O(Get(reg, "Foto_" + set)) ?? O(Get(reg, set));
            var m = MatVarlik(name);
            string dir = ArtMap + "/Textures/";
            if (e != null)
            {
                Lit(m, Doku(dir + S(Get(e, "baseColor"))), tint, Doku(dir + S(Get(e, "normal"))), Doku(dir + S(Get(e, "ms"))), smooth, 0f);
                s_Tile[name] = F(Get(e, "tile_m"), 4f);
            }
            else
            {
                Lit(m, null, tint * 0.5f, null, null, smooth, 0f);
                s_Tile[name] = 4f;
                s_Log.AppendLine("  doku seti yok: " + set);
            }
            return m;
        }

        static float Tile(string mat) => s_Tile.TryGetValue(mat, out float t) && t > 0.01f ? t : 4f;

        static Texture2D PngYaz(string path, int w, int h, Color32[] px, bool alfa, TextureWrapMode wrap, bool srgb = true)
        {
            Klasor(Path.GetDirectoryName(path).Replace('\\', '/'));
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(px);
            File.WriteAllBytes(path, t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(path);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null && path.StartsWith(VeriDir))
            {
                ti.alphaIsTransparency = alfa; ti.wrapMode = wrap; ti.sRGBTexture = srgb; ti.mipmapEnabled = true;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static Texture2D YumusakNokta()
        {
            const int n = 64;
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n * 0.5f, n * 0.5f)) / (n * 0.5f);
                    float a = Mathf.Clamp01(1f - d); a = a * a * (3f - 2f * a);
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            return PngYaz(VeriDir + "/Sehir_YumusakNokta.png", n, n, px, true, TextureWrapMode.Clamp);
        }

        /// <summary>Yanık/çukur izi: ortada koyu (alfa 0,78), %55'te 0,42, kenarda 0 (tarayıcıdaki ile aynı geçiş).</summary>
        static Texture2D YanikDokusu()
        {
            const int n = 128;
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n * 0.5f, n * 0.5f)) / (n * 0.5f);
                    float a = d < 0.06f ? 0.78f : d < 0.55f ? Mathf.Lerp(0.78f, 0.42f, (d - 0.06f) / 0.49f) : Mathf.Lerp(0.42f, 0f, Mathf.Clamp01((d - 0.55f) / 0.45f));
                    px[y * n + x] = new Color32(13, 11, 9, (byte)(a * 255f));
                }
            return PngYaz(VeriDir + "/Sehir_Yanik.png", n, n, px, true, TextureWrapMode.Clamp);
        }

        static Texture2D YanikZeminDokusu()
        {
            const int n = 256;
            var px = new Color32[n * n];
            var r = SehirZemin.Tohumla(31);
            for (int i = 0; i < px.Length; i++)
            {
                int k = (int)(r() * 22) - 11;
                px[i] = new Color32((byte)(42 + k), (byte)(38 + k), (byte)(34 + k), 255);
            }
            return PngYaz(VeriDir + "/Sehir_Yanik_Zemin.png", n, n, px, false, TextureWrapMode.Repeat);
        }

        // ---- trafik levhası atlası (512x256: üst yarı ön yüzler, alt yarı gri arka yüzler; sütunlar: DUR, 50, park yasağı, yaya)
        static readonly Dictionary<char, string[]> s_Harf = new Dictionary<char, string[]>
        {
            { 'D', new[] { "1110", "1001", "1001", "1001", "1001", "1001", "1110" } },
            { 'U', new[] { "1001", "1001", "1001", "1001", "1001", "1001", "0110" } },
            { 'R', new[] { "1110", "1001", "1001", "1110", "1010", "1001", "1001" } },
            { '5', new[] { "1111", "1000", "1110", "0001", "0001", "1001", "0110" } },
            { '0', new[] { "0110", "1001", "1001", "1001", "1001", "1001", "0110" } },
        };

        static Texture2D LevhaAtlasi()
        {
            const int W = 512, H = 256;
            var px = new Color32[W * H];
            var kirmizi = new Color32(195, 38, 28, 255); var beyaz = new Color32(244, 244, 240, 255); var mavi = new Color32(29, 76, 158, 255);
            var siyah = new Color32(21, 21, 21, 255); var gri = new Color32(132, 135, 139, 255);
            float okt = 60f * Mathf.Cos(Mathf.PI / 8f);
            bool Sekil(int i, float dx, float dy, float pay)
            {
                if (i == 0) { float ax = Mathf.Abs(dx), ay = Mathf.Abs(dy), a = okt - pay; return ax <= a && ay <= a && ax + ay <= a * 1.41421f; }
                if (i == 3) return Mathf.Abs(dx) <= 56f - pay && Mathf.Abs(dy) <= 56f - pay;
                return dx * dx + dy * dy <= (58f - pay) * (58f - pay);
            }
            void Yazi(string s, int cx, int cy, int olcek, Color32 c)
            {
                int gen = s.Length * 5 * olcek - olcek, x0 = cx - gen / 2, y0 = cy + 7 * olcek / 2;
                for (int k = 0; k < s.Length; k++)
                {
                    var g = s_Harf[s[k]];
                    for (int r = 0; r < 7; r++)
                        for (int col = 0; col < 4; col++)
                        {
                            if (g[r][col] != '1') continue;
                            for (int yy = 0; yy < olcek; yy++)
                                for (int xx = 0; xx < olcek; xx++)
                                {
                                    int X = x0 + (k * 5 + col) * olcek + xx, Y = y0 - (r + 1) * olcek + yy;
                                    if (X >= 0 && X < W && Y >= 0 && Y < H) px[Y * W + X] = c;
                                }
                        }
                }
            }
            for (int i = 0; i < 4; i++)
            {
                int cx = i * 128 + 64;
                for (int y = 0; y < H; y++)
                    for (int x = i * 128; x < (i + 1) * 128; x++)
                    {
                        bool on = y >= 128;
                        float dx = x + 0.5f - cx, dy = y + 0.5f - (on ? 192f : 64f);
                        if (!Sekil(i, dx, dy, 0f)) { px[y * W + x] = new Color32(132, 135, 139, 0); continue; }
                        if (!on) { px[y * W + x] = gri; continue; }
                        Color32 c;
                        float rr = Mathf.Sqrt(dx * dx + dy * dy);
                        switch (i)
                        {
                            case 0: c = Sekil(0, dx, dy, 5f) ? kirmizi : beyaz; break;
                            case 1: c = rr > 44f && rr <= 56f ? kirmizi : beyaz; break;
                            case 2: c = (rr > 45.5f && rr <= 56.5f) || (Mathf.Abs(dx + dy) < 7.8f && rr <= 56.5f) ? kirmizi : mavi; break;   // sol üstten sağ alta çizgi
                            default:
                                // beyaz üçgen: tepe yukarıda (dy = +46), taban dy = -42, yarı genişlik 48
                                float t = (46f - dy) / 88f;
                                bool ucgen = dy <= 46f && dy >= -42f && Mathf.Abs(dx) <= 48f * t;
                                bool adam = (dx * dx + (dy - 14f) * (dy - 14f) <= 49f) || (Mathf.Abs(dx) <= 4f && dy <= 6f && dy >= -16f)
                                            || (dy < -16f && dy >= -34f && Mathf.Abs(Mathf.Abs(dx) - (-16f - dy) * 0.66f) <= 2.6f)
                                            || (dy <= 0f && dy >= -6f && Mathf.Abs(dx) <= 14f);
                                c = ucgen ? (adam ? siyah : beyaz) : mavi; break;
                        }
                        px[y * W + x] = c;
                    }
            }
            Yazi("DUR", 64, 192, 6, beyaz);
            Yazi("50", 128 + 64, 192, 8, siyah);
            return PngYaz(VeriDir + "/Sehir_Levha_Atlas.png", W, H, px, true, TextureWrapMode.Clamp);
        }

        static Material ParcacikMat(string name, Color c, bool toplamali, Texture2D doku)
        {
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            var m = MatVarlik(name, sh);
            m.SetColor("_BaseColor", c);
            Saydam(m, toplamali);
            m.SetTexture("_BaseMap", doku);
            m.mainTexture = doku;
            EditorUtility.SetDirty(m);
            return m;
        }

        public static void Malzemeler()
        {
            Klasor(MatDir); Klasor(VeriDir);
            var kayit = KayitOku();
            var reg = Json(ArtMap + "/Textures/_map_materials.json");
            int n = 0;
            // kit atlasları: kit başına tek malzeme
            foreach (var k in kayit.kitler.Values)
            {
                if (k.prosedurel || string.IsNullOrEmpty(k.klasor)) continue;
                Ilerleme("Kit malzemesi " + k.mat, 0.02f + 0.1f * n++ / kayit.kitler.Count);
                string dir = ArtMap + "/" + k.klasor + "/";
                if (k.alfa)
                {
                    var ti = AssetImporter.GetAtPath(dir + k.baseColor) as TextureImporter;
                    if (ti != null && !ti.alphaIsTransparency) { ti.alphaIsTransparency = true; ti.SaveAndReimport(); }
                }
                var m = MatVarlik(k.mat);
                Lit(m, Doku(dir + k.baseColor), Color.white, Doku(dir + k.normal), Doku(dir + k.ms), 0.3f, 0f);
                if (k.alfa) AlfaKirp(m, k.alfaEsik, k.ciftYuzlu);
                if (m.GetTexture("_BaseMap") == null) s_Log.AppendLine("  EKSİK kit dokusu: " + dir + k.baseColor);
            }
            // Tripo modelleri (eski hat da aynı adla kurar; burada eksikse oluşturulur)
            foreach (var mk in kayit.modeller.Values)
            {
                if (mk.tur != "tripo") continue;
                string dir = ArtMap + "/Tripo/" + mk.ad;
                var var_ = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/T_" + mk.ad + ".mat");
                if (var_ != null)
                {
                    // eski hattın kurduğu malzemeye dokunulmaz; yalnız GPU instancing açılır
                    if (!var_.enableInstancing) { var_.enableInstancing = true; EditorUtility.SetDirty(var_); }
                    continue;
                }
                var m = MatVarlik("T_" + mk.ad);
                Lit(m, Doku($"{dir}/{mk.ad}_BaseColor.png"), Color.white, Doku($"{dir}/{mk.ad}_Normal.png"), Doku($"{dir}/{mk.ad}_MetallicSmoothness.png"), 0.4f, 0f);
            }
            // altyapı
            DokuMalzemesi("Sehir_Yol", reg, "Asfalt", Color.white, 0.2f);
            DokuMalzemesi("Sehir_Kaldirim", reg, "Kaldirim", Color.white, 0.15f);
            DokuMalzemesi("Sehir_Beton", reg, "Beton", Color.white, 0.12f);
            DokuMalzemesi("Sehir_Tas", reg, "Beton", new Color(0.92f, 0.87f, 0.78f), 0.2f);
            DokuMalzemesi("Sehir_Tugla", reg, "Tugla", Color.white, 0.12f);
            var cadir = DokuMalzemesi("Sehir_Cadir", reg, "Kumas", new Color(0.42f, 0.45f, 0.31f), 0.05f);
            cadir.SetFloat("_Cull", 0f);
            foreach (var (ad, renk) in new[] { ("Sehir_Cizgi_Beyaz", new Color(0.88f, 0.86f, 0.8f, 0.55f)), ("Sehir_Cizgi_Sari", new Color(0.95f, 0.8f, 0.42f, 0.55f)) })
            {
                var cm = MatVarlik(ad);
                Lit(cm, null, renk, null, null, 0.15f, 0f);
                Saydam(cm);
                cm.renderQueue = (int)RenderQueue.Transparent - 10;
            }
            var nokta = YumusakNokta();
            ParcacikMat("Sehir_Efekt_Ates", new Color(1f, 0.6f, 0.2f, 1f), true, nokta);
            ParcacikMat("Sehir_Efekt_Duman", new Color(0.3f, 0.29f, 0.28f, 0.6f), false, nokta);
            var ym = ParcacikMat("Sehir_Yanik", Color.white, false, YanikDokusu());
            ym.renderQueue = (int)RenderQueue.Transparent - 20;
            var lm = MatVarlik("Sehir_Levha");
            Lit(lm, LevhaAtlasi(), Color.white, null, null, 0.4f, 0.35f);
            AlfaKirp(lm, 0.5f, false);

            // zemin katmanları: çim, toprak, taş döşeme, yanık
            Klasor(VeriDir);
            string tdir = ArtMap + "/Textures/";
            ZeminKatmani("Cim", reg, "Cim", tdir, null);
            ZeminKatmani("Toprak", reg, "Toprak", tdir, null);
            ZeminKatmani("Tas", reg, "Kaldirim", tdir, null);
            ZeminKatmani("Yanik", reg, null, tdir, YanikZeminDokusu());
            AssetDatabase.SaveAssets();
            s_Log.AppendLine($"Malzemeler: {kayit.kitler.Values.Count(k => !k.prosedurel)} kit + {kayit.modeller.Values.Count(m => m.tur == "tripo")} Tripo + altyapı/efekt/levha");
            ModelEsle(kayit);
        }

        static readonly string[] ZeminKatmanlari = { "Cim", "Toprak", "Tas", "Yanik" };
        static string KatmanYolu(string ad) => VeriDir + "/TL_Sehir_" + ad + ".terrainlayer";

        static void ZeminKatmani(string ad, Dictionary<string, object> reg, string set, string dir, Texture2D hazir)
        {
            string p = KatmanYolu(ad);
            var tl = AssetDatabase.LoadAssetAtPath<TerrainLayer>(p);
            if (tl == null) { tl = new TerrainLayer(); AssetDatabase.CreateAsset(tl, p); }
            float tile = 5f;
            if (set != null)
            {
                var e = O(Get(reg, "Foto_" + set)) ?? O(Get(reg, set));
                if (e != null)
                {
                    tl.diffuseTexture = Doku(dir + S(Get(e, "baseColor")));
                    tl.normalMapTexture = Doku(dir + S(Get(e, "normal")));
                    tile = F(Get(e, "tile_m"), 5f);
                }
            }
            else { tl.diffuseTexture = hazir; tl.normalMapTexture = null; tile = 6f; }
            tl.tileSize = new Vector2(tile, tile);
            tl.metallic = 0f; tl.smoothness = 0.08f; tl.normalScale = 1f;
            EditorUtility.SetDirty(tl);
        }

        /// <summary>Kit ve Tripo FBX'lerinin gömülü malzemelerini Materials/Harita'daki URP malzemelerine bağlar.</summary>
        static void ModelEsle(SehirKitKayitlari kayit)
        {
            var mats = new Dictionary<string, Material>();
            foreach (var g in AssetDatabase.FindAssets("t:Material", new[] { MatDir }))
            {
                var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
                if (m != null) mats[m.name] = m;
            }
            var dosyalar = new List<string>();
            int bag = 0, i = 0; var eksik = new HashSet<string>();
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var mk in kayit.modeller.Values)
                {
                    if (string.IsNullOrEmpty(mk.fbx) || string.IsNullOrEmpty(mk.mat)) continue;
                    string f = ArtMap + "/" + mk.fbx;
                    Ilerleme("Malzeme eşleme " + mk.ad, 0.15f + 0.1f * i++ / kayit.modeller.Count);
                    var imp = AssetImporter.GetAtPath(f) as ModelImporter;
                    if (imp == null) { eksik.Add(mk.fbx); continue; }
                    if (!mats.TryGetValue(mk.mat, out var hedef)) { eksik.Add(mk.mat); continue; }
                    bool degisti = false;
                    foreach (var o in AssetDatabase.LoadAllAssetsAtPath(f))
                    {
                        if (!(o is Material em)) continue;
                        imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), em.name), hedef);
                        degisti = true; bag++;
                    }
                    if (degisti) { AssetDatabase.WriteImportSettingsIfDirty(f); dosyalar.Add(f); }
                }
            }
            finally { AssetDatabase.StopAssetEditing(); }
            foreach (var f in dosyalar) AssetDatabase.ImportAsset(f, ImportAssetOptions.ForceUpdate);
            s_Log.AppendLine($"Malzeme eşleme: {dosyalar.Count} FBX, {bag} bağlantı" + (eksik.Count > 0 ? ", eksik: " + string.Join(", ", eksik) : ""));
        }

        // ------------------------------------------------------------------ 2) prefablar
        public static void Prefablar()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Klasor(PrefabDir); Klasor(AgDir);
            var kayit = KayitOku();
            int ok = 0, hata = 0, i = 0;
            foreach (var m in kayit.modeller.Values)
            {
                Ilerleme("Prefab " + m.ad, 0.3f + 0.2f * i++ / kayit.modeller.Count);
                kayit.kitler.TryGetValue(m.kit, out var kit);
                GameObject inst = null;
                switch (m.tur)
                {
                    case "kit":
                    case "tripo": inst = FbxOrnegi(m, kit); break;
                    case "zip": inst = ZipOrnegi(m); break;
                    case "prosedurel": inst = LevhaOrnegi(m); break;
                }
                if (inst == null) { hata++; continue; }
                foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
                    foreach (var mat in r.sharedMaterials)
                        if (mat != null && !mat.enableInstancing) { mat.enableInstancing = true; EditorUtility.SetDirty(mat); }
                PrefabUtility.SaveAsPrefabAsset(inst, PrefabYolu(m.ad));
                UnityEngine.Object.DestroyImmediate(inst);
                ok++;
            }
            AssetDatabase.SaveAssets();
            s_Log.AppendLine($"Şehir prefabları: {ok} oluşturuldu, {hata} başarısız ({PrefabDir})");
        }

        /// <summary>Çocuğun ağ sınırını kök uzayında eksen hizalı kutuya çevirir.</summary>
        static Bounds KokSiniri(Transform kok, Transform tr, Bounds b)
        {
            var sonuc = new Bounds(kok.InverseTransformPoint(tr.TransformPoint(b.center)), Vector3.zero);
            for (int k = 0; k < 8; k++)
            {
                var c = b.center + Vector3.Scale(b.extents, new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1));
                sonuc.Encapsulate(kok.InverseTransformPoint(tr.TransformPoint(c)));
            }
            return sonuc;
        }

        static StaticEditorFlags Bayraklar(SehirModelKaydi m, SehirKitKaydi kit)
        {
            // örnekler GPU instancing ile çizilir: BatchingStatic verilmez (statik birleştirme belleği şişirir, instancing'i bozar)
            var f = StaticEditorFlags.OccludeeStatic;
            bool buyukKati = m.gor >= 2 && (kit == null || !kit.alfa) && m.col != "none" && m.Boy.y >= 2.5f;
            if (buyukKati) f |= StaticEditorFlags.OccluderStatic;
            return f;
        }

        static void BayrakVer(GameObject kok, StaticEditorFlags f)
        {
            foreach (var tr in kok.GetComponentsInChildren<Transform>(true))
            {
                if (tr.GetComponent<Light>() != null || tr.GetComponent<ParticleSystem>() != null) continue;
                GameObjectUtility.SetStaticEditorFlags(tr.gameObject, f);
            }
        }

        static GameObject FbxOrnegi(SehirModelKaydi m, SehirKitKaydi kit)
        {
            string fbx = ArtMap + "/" + m.fbx;
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
            if (model == null) { s_Log.AppendLine("  EKSİK model: " + fbx); return null; }
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model);
            PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            inst.name = m.ad;
            inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            SCLayers.SetLayerRecursive(inst, s_Env);

            var lod = new[] { new List<Renderer>(), new List<Renderer>(), new List<Renderer>() };
            Mesh colMesh = null; Transform colTr = null;
            foreach (var mf in inst.GetComponentsInChildren<MeshFilter>(true))
            {
                var tr = mf.transform;
                // tek ağlı FBX'te Unity ağı köke koyar: ad ağdan okunur
                string n = tr == inst.transform && mf.sharedMesh != null ? mf.sharedMesh.name : tr.name;
                var r = mf.GetComponent<MeshRenderer>();
                if (n.EndsWith("_COL"))
                {
                    colMesh = mf.sharedMesh; colTr = tr;
                    if (r != null) UnityEngine.Object.DestroyImmediate(r);
                    UnityEngine.Object.DestroyImmediate(mf);
                    continue;
                }
                if (r == null) continue;
                int k = n.EndsWith("_LOD1") ? 1 : n.EndsWith("_LOD2") ? 2 : 0;
                lod[k].Add(r);
                r.lightProbeUsage = LightProbeUsage.Off;
                r.reflectionProbeUsage = ReflectionProbeUsage.Off;
                bool golge = m.Boy.y > 0.5f && m.kit != "Bitki" && m.kit != "Mobilya" && k < 2;
                r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }

            // çarpışma
            bool colKok = colTr == inst.transform;
            switch (m.col)
            {
                case "box":
                    {
                        var b = colMesh != null && colTr != null ? KokSiniri(inst.transform, colTr, colMesh.bounds) : new Bounds((m.sinirMin + m.sinirMax) * 0.5f, m.Boy);
                        var bc = inst.AddComponent<BoxCollider>();
                        bc.center = b.center; bc.size = Vector3.Max(b.size, new Vector3(0.05f, 0.05f, 0.05f));
                        if (colTr != null && !colKok) UnityEngine.Object.DestroyImmediate(colTr.gameObject);
                        break;
                    }
                case "capsule":
                    {
                        var cc = inst.AddComponent<CapsuleCollider>();
                        float r = Mathf.Max(0.05f, m.kapsulVar ? m.kapsulR : Mathf.Min(m.Boy.x, m.Boy.z) * 0.15f);
                        float h = m.kapsulVar ? m.kapsulH : m.Boy.y;
                        cc.direction = 1; cc.radius = r; cc.height = Mathf.Max(h, r * 2f);
                        cc.center = m.kapsulVar ? m.kapsulMerkez : new Vector3(0f, h * 0.5f, 0f);
                        if (colTr != null && !colKok) UnityEngine.Object.DestroyImmediate(colTr.gameObject);
                        break;
                    }
                case "mesh":
                    if (colMesh != null && colTr != null)
                    {
                        var mc = colTr.gameObject.AddComponent<MeshCollider>();
                        mc.sharedMesh = colMesh;
                    }
                    else
                    {
                        var bc = inst.AddComponent<BoxCollider>();
                        bc.center = (m.sinirMin + m.sinirMax) * 0.5f; bc.size = Vector3.Max(m.Boy, new Vector3(0.05f, 0.05f, 0.05f));
                    }
                    break;
                default:
                    if (colTr != null && !colKok) UnityEngine.Object.DestroyImmediate(colTr.gameObject);
                    break;
            }

            // LOD eşikleri: [LOD0, LOD1, kırpma] (ekran yüksekliği oranı)
            float[] t = m.tur == "tripo" ? new[] { 0.28f, 0.07f, 0.008f }
                : m.kit == "Agac" ? new[] { 0.3f, 0.08f, 0.01f }
                : m.gor == 0 ? new[] { 0.2f, 0.07f, 0.02f }
                : new[] { 0.12f, 0.04f, 0.006f };
            var seviyeler = new List<Renderer[]>();
            for (int k = 0; k < 3; k++) if (lod[k].Count > 0) seviyeler.Add(lod[k].ToArray());
            // yalnız LOD0'ı olan küçük ayrıntı (çim kartı): LODGroup yok, sektörün Ayrinti katmanı kapatır
            if (seviyeler.Count > 1 || (seviyeler.Count == 1 && m.gor > 0))
            {
                var lods = new LOD[seviyeler.Count];
                for (int k = 0; k < seviyeler.Count; k++) lods[k] = new LOD(k == seviyeler.Count - 1 ? t[2] : t[k], seviyeler[k]);
                var lg = inst.AddComponent<LODGroup>();
                lg.fadeMode = LODFadeMode.None;
                lg.SetLODs(lods);
                lg.RecalculateBounds();
            }
            BayrakVer(inst, Bayraklar(m, kit));
            return inst;
        }

        /// <summary>Art/Models altındaki ZIP modelleri (PatlamisAraba, Helikopter): hazır prop prefabından, statik birleştirme kapatılarak.</summary>
        static GameObject ZipOrnegi(SehirModelKaydi m)
        {
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PropPrefabPath(m.ad));
            if (src == null) { s_Log.AppendLine("  EKSİK prop prefabı (önce Son Cephe kurulumu): " + SCPrefabBuilder.PropPrefabPath(m.ad)); return null; }
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(src);
            PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            inst.name = m.ad;
            inst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            SCLayers.SetLayerRecursive(inst, s_Env);
            BayrakVer(inst, StaticEditorFlags.OccludeeStatic);
            return inst;
        }

        /// <summary>Trafik levhası: 2,3 m direk (6 cm) + 0,62 m levha; ön yüz yerel +Z, arka yüz gri.</summary>
        static GameObject LevhaOrnegi(SehirModelKaydi m)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Sehir_Levha.mat");
            int i = Mathf.Clamp(m.atlasSira, 0, 3);
            var ag = new Ag();
            var griUv = new Vector2((i + 0.5f) / 4f, 0.25f);
            ag.Kutu(new Vector3(-0.03f, 0f, -0.03f), new Vector3(0.03f, 2.3f, 0.03f), 1f, 0, true, griUv);
            const float y0 = 2.11f, y1 = 2.73f, h = 0.31f;
            // ön yüz (+Z): Unity'de +Z'den bakana +X soldadır; yazı düz okunsun diye u, −X yönünde artar
            ag.Dortgen(new Vector3(h, y0, 0.036f), new Vector3(-h, y0, 0.036f), new Vector3(-h, y1, 0.036f), new Vector3(h, y1, 0.036f), Vector3.forward,
                new Vector2(i / 4f, 0.5f), new Vector2((i + 1) / 4f, 0.5f), new Vector2((i + 1) / 4f, 1f), new Vector2(i / 4f, 1f));
            ag.Dortgen(new Vector3(-h, y0, 0.03f), new Vector3(h, y0, 0.03f), new Vector3(h, y1, 0.03f), new Vector3(-h, y1, 0.03f), Vector3.back,
                new Vector2(i / 4f, 0f), new Vector2((i + 1) / 4f, 0f), new Vector2((i + 1) / 4f, 0.5f), new Vector2(i / 4f, 0.5f));
            var mesh = ag.Bitir(m.ad);
            string yol = AgDir + "/" + m.ad + ".asset";
            AssetDatabase.CreateAsset(mesh, yol);
            var go = new GameObject(m.ad) { layer = s_Env };
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var cc = go.AddComponent<CapsuleCollider>();
            cc.direction = 1; cc.radius = m.kapsulVar ? m.kapsulR : 0.05f; cc.height = m.kapsulVar ? m.kapsulH : 2.3f;
            cc.center = m.kapsulVar ? m.kapsulMerkez : new Vector3(0f, 1.15f, 0f);
            var lg = go.AddComponent<LODGroup>();
            lg.fadeMode = LODFadeMode.None;
            lg.SetLODs(new[] { new LOD(0.012f, new Renderer[] { r }) });
            lg.RecalculateBounds();
            BayrakVer(go, StaticEditorFlags.OccludeeStatic);
            return go;
        }

        // ------------------------------------------------------------------ ağ kurucu
        /// <summary>
        /// Birleşik ağ biriktirici. Köşeler Unity DÜNYA uzayında verilir, <see cref="ofset"/> (sektör merkezi) çıkarılarak saklanır.
        /// Üçgen yönü verilen normale göre düzeltilir (Unity'de ön yüz normali = (b−a)×(c−a)).
        /// </summary>
        sealed class Ag
        {
            public Vector3 ofset;
            readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>();
            readonly List<Vector2> uv = new List<Vector2>();
            readonly List<Color32> renk = new List<Color32>();
            readonly List<List<int>> alt = new List<List<int>> { new List<int>() };
            bool renkli;

            public int KoseSayisi => v.Count;
            public int UcgenSayisi { get { int t = 0; foreach (var a in alt) t += a.Count / 3; return t; } }

            List<int> Alt(int i) { while (alt.Count <= i) alt.Add(new List<int>()); return alt[i]; }

            int Kose(Vector3 p, Vector3 nn, Vector2 u, Color32 c)
            {
                v.Add(p - ofset); n.Add(nn); uv.Add(u); renk.Add(c);
                return v.Count - 1;
            }

            public void Dortgen(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, int altAg = 0, Color32? r = null)
                => DortgenN(a, b, c, d, normal, normal, normal, normal, normal, ua, ub, uc, ud, altAg, r);

            public void DortgenN(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 yon, Vector3 na, Vector3 nb, Vector3 nc, Vector3 nd,
                Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, int altAg = 0, Color32? r = null)
            {
                var col = r ?? new Color32(255, 255, 255, 255);
                if (r.HasValue) renkli = true;
                int i0 = Kose(a, na, ua, col), i1 = Kose(b, nb, ub, col), i2 = Kose(c, nc, uc, col), i3 = Kose(d, nd, ud, col);
                var t = Alt(altAg);
                var cr = Vector3.Cross(b - a, c - a);
                if (cr.sqrMagnitude < 1e-12f) cr = Vector3.Cross(c - a, d - a);
                if (Vector3.Dot(cr, yon) >= 0f) { t.Add(i0); t.Add(i1); t.Add(i2); t.Add(i0); t.Add(i2); t.Add(i3); }
                else { t.Add(i0); t.Add(i2); t.Add(i1); t.Add(i0); t.Add(i3); t.Add(i2); }
            }

            /// <summary>Verilen sırayla (Unity ön yüz yönünde) düz gölgeli üçgen.</summary>
            public void Ucgen(Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc, int altAg = 0)
            {
                var nn = Vector3.Cross(b - a, c - a).normalized;
                var col = new Color32(255, 255, 255, 255);
                var t = Alt(altAg);
                t.Add(Kose(a, nn, ua, col)); t.Add(Kose(b, nn, ub, col)); t.Add(Kose(c, nn, uc, col));
            }

            /// <summary>Eksen hizalı kutu; UV dünya koordinatından (kaplama m'de bir tekrar) ya da sabit.</summary>
            public void Kutu(Vector3 mn, Vector3 mx, float kaplama, int altAg = 0, bool altYuz = false, Vector2? sabitUv = null)
            {
                Vector2 U(float a, float b) => sabitUv ?? new Vector2(a / kaplama, b / kaplama);
                // ±X
                Dortgen(new Vector3(mx.x, mn.y, mn.z), new Vector3(mx.x, mn.y, mx.z), new Vector3(mx.x, mx.y, mx.z), new Vector3(mx.x, mx.y, mn.z), Vector3.right,
                    U(mn.z, mn.y), U(mx.z, mn.y), U(mx.z, mx.y), U(mn.z, mx.y), altAg);
                Dortgen(new Vector3(mn.x, mn.y, mn.z), new Vector3(mn.x, mn.y, mx.z), new Vector3(mn.x, mx.y, mx.z), new Vector3(mn.x, mx.y, mn.z), Vector3.left,
                    U(mn.z, mn.y), U(mx.z, mn.y), U(mx.z, mx.y), U(mn.z, mx.y), altAg);
                // ±Z
                Dortgen(new Vector3(mn.x, mn.y, mx.z), new Vector3(mx.x, mn.y, mx.z), new Vector3(mx.x, mx.y, mx.z), new Vector3(mn.x, mx.y, mx.z), Vector3.forward,
                    U(mn.x, mn.y), U(mx.x, mn.y), U(mx.x, mx.y), U(mn.x, mx.y), altAg);
                Dortgen(new Vector3(mn.x, mn.y, mn.z), new Vector3(mx.x, mn.y, mn.z), new Vector3(mx.x, mx.y, mn.z), new Vector3(mn.x, mx.y, mn.z), Vector3.back,
                    U(mn.x, mn.y), U(mx.x, mn.y), U(mx.x, mx.y), U(mn.x, mx.y), altAg);
                // ±Y
                Dortgen(new Vector3(mn.x, mx.y, mn.z), new Vector3(mx.x, mx.y, mn.z), new Vector3(mx.x, mx.y, mx.z), new Vector3(mn.x, mx.y, mx.z), Vector3.up,
                    U(mn.x, mn.z), U(mx.x, mn.z), U(mx.x, mx.z), U(mn.x, mx.z), altAg);
                if (altYuz)
                    Dortgen(new Vector3(mn.x, mn.y, mn.z), new Vector3(mx.x, mn.y, mn.z), new Vector3(mx.x, mn.y, mx.z), new Vector3(mn.x, mn.y, mx.z), Vector3.down,
                        U(mn.x, mn.z), U(mx.x, mn.z), U(mx.x, mx.z), U(mn.x, mx.z), altAg);
            }

            /// <summary>Düşey (koni kesiği) silindir. puruzsuz=false ise yüzler düz gölgelenir (dikilitaş).</summary>
            public void Silindir(Vector3 taban, float rAlt, float rUst, float h, int dilim, float uTekrar, float vTekrar, float donus, bool puruzsuz, int altAg = 0)
            {
                for (int k = 0; k < dilim; k++)
                {
                    float a0 = donus + k * Mathf.PI * 2f / dilim, a1 = donus + (k + 1) * Mathf.PI * 2f / dilim, am = (a0 + a1) * 0.5f;
                    Vector3 d0 = new Vector3(Mathf.Cos(a0), 0f, Mathf.Sin(a0)), d1 = new Vector3(Mathf.Cos(a1), 0f, Mathf.Sin(a1)), dm = new Vector3(Mathf.Cos(am), 0f, Mathf.Sin(am));
                    Vector3 p0 = taban + d0 * rAlt, p1 = taban + d1 * rAlt, p2 = taban + d1 * rUst + Vector3.up * h, p3 = taban + d0 * rUst + Vector3.up * h;
                    float u0 = (float)k / dilim * uTekrar, u1 = (float)(k + 1) / dilim * uTekrar;
                    DortgenN(p0, p1, p2, p3, dm, puruzsuz ? d0 : dm, puruzsuz ? d1 : dm, puruzsuz ? d1 : dm, puruzsuz ? d0 : dm,
                        new Vector2(u0, 0f), new Vector2(u1, 0f), new Vector2(u1, vTekrar), new Vector2(u0, vTekrar), altAg);
                    // üst kapak
                    var tepe = taban + Vector3.up * h;
                    Dortgen(tepe, p3, p2, tepe, Vector3.up, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), altAg);
                }
            }

            /// <summary>Yatay simit (havuz kenarı).</summary>
            public void Simit(Vector3 merkez, float R, float r, int halka, int dilim, float kaplama, int altAg = 0)
            {
                Vector3 P(int i, int j, out Vector3 nn)
                {
                    float a = i * Mathf.PI * 2f / halka, b = j * Mathf.PI * 2f / dilim;
                    var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    nn = d * Mathf.Cos(b) + Vector3.up * Mathf.Sin(b);
                    return merkez + d * R + nn * r;
                }
                for (int i = 0; i < halka; i++)
                    for (int j = 0; j < dilim; j++)
                    {
                        var p0 = P(i, j, out var n0); var p1 = P(i + 1, j, out var n1); var p2 = P(i + 1, j + 1, out var n2); var p3 = P(i, j + 1, out var n3);
                        float u0 = i * Mathf.PI * 2f * R / halka / kaplama, u1 = (i + 1) * Mathf.PI * 2f * R / halka / kaplama;
                        float v0 = j * Mathf.PI * 2f * r / dilim / kaplama, v1 = (j + 1) * Mathf.PI * 2f * r / dilim / kaplama;
                        DortgenN(p0, p1, p2, p3, (n0 + n2).normalized, n0, n1, n2, n3, new Vector2(u0, v0), new Vector2(u1, v0), new Vector2(u1, v1), new Vector2(u0, v1), altAg);
                    }
            }

            public Mesh Bitir(string ad, bool tegetler = false)
            {
                var m = new Mesh { name = ad };
                if (v.Count > 65000) m.indexFormat = IndexFormat.UInt32;
                m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
                if (renkli) m.SetColors(renk);
                m.subMeshCount = alt.Count;
                for (int i = 0; i < alt.Count; i++) m.SetTriangles(alt[i], i);
                m.RecalculateBounds();
                if (tegetler) m.RecalculateTangents();
                return m;
            }
        }

        // ------------------------------------------------------------------ 3) sahne
        sealed class Sek
        {
            public int i, j;
            public Vector3 merkez;
            public SehirSektor bilesen;
            public Transform kok, sabit, ana, ayrinti, isiklar, evler;
            public readonly Ag yol = new Ag(), cizgi = new Ag(), kaldirim = new Ag(), duvar = new Ag(), yanik = new Ag();
            public readonly List<SehirDuvar> duvarlar = new List<SehirDuvar>();
            public readonly List<Renderer> renkliler = new List<Renderer>();
            public readonly List<Color32> renkler = new List<Color32>();
            public readonly Dictionary<string, Transform> gruplar = new Dictionary<string, Transform>();
            public int ornek, ev;
            public string agYolu; public bool agVar;
        }

        static void AgKaydet(Sek s, Mesh m)
        {
            if (!s.agVar) { AssetDatabase.CreateAsset(m, s.agYolu); s.agVar = true; }
            else AssetDatabase.AddObjectToAsset(m, s.agYolu);
        }

        static GameObject AgNesnesi(Sek s, Transform ust, string ad, Mesh mesh, Material[] mats, bool golgeAtar, bool carpisma, StaticEditorFlags bayrak)
        {
            AgKaydet(s, mesh);
            var go = new GameObject(ad) { layer = s_Env };
            go.transform.SetParent(ust, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = mats;
            r.shadowCastingMode = golgeAtar ? ShadowCastingMode.On : ShadowCastingMode.Off;
            r.receiveShadows = true;
            r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            if (carpisma) go.AddComponent<MeshCollider>().sharedMesh = mesh;
            GameObjectUtility.SetStaticEditorFlags(go, bayrak);
            return go;
        }

        /// <summary>Dikdörtgeni 115 m'lik sektör hücrelerine böler (kenar sektörler dünya dışını da alır).</summary>
        static IEnumerable<(Vector2Int s, SehirDortgen d)> Bol(SehirDortgen r, float dunya)
        {
            float h = dunya * 0.5f, B = SehirDonusum.SektorBoyu; int n = SehirDonusum.SektorSayisi(dunya);
            var a = SehirDonusum.Sektor(r.x0 + 1e-3f, r.z0 + 1e-3f, dunya); var b = SehirDonusum.Sektor(r.x1 - 1e-3f, r.z1 - 1e-3f, dunya);
            for (int i = a.x; i <= b.x; i++)
                for (int j = a.y; j <= b.y; j++)
                {
                    float x0 = Mathf.Max(r.x0, i == 0 ? float.NegativeInfinity : i * B - h), x1 = Mathf.Min(r.x1, i == n - 1 ? float.PositiveInfinity : (i + 1) * B - h);
                    float z0 = Mathf.Max(r.z0, j == 0 ? float.NegativeInfinity : j * B - h), z1 = Mathf.Min(r.z1, j == n - 1 ? float.PositiveInfinity : (j + 1) * B - h);
                    if (x1 - x0 < 1e-3f || z1 - z0 < 1e-3f) continue;
                    yield return (new Vector2Int(i, j), new SehirDortgen(x0, x1, z0, z1));
                }
        }

        /// <summary>three.js dikdörtgeninden yatay yüz (normal yukarı), UV = konum / kaplama.</summary>
        static void YatayYuz(Ag ag, SehirDortgen d, float y, float kaplama, int altAg = 0)
        {
            ag.Dortgen(new Vector3(d.x0, y, -d.z0), new Vector3(d.x1, y, -d.z0), new Vector3(d.x1, y, -d.z1), new Vector3(d.x0, y, -d.z1), Vector3.up,
                new Vector2(d.x0 / kaplama, d.z0 / kaplama), new Vector2(d.x1 / kaplama, d.z0 / kaplama), new Vector2(d.x1 / kaplama, d.z1 / kaplama), new Vector2(d.x0 / kaplama, d.z1 / kaplama), altAg);
        }

        static Material M(string ad)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/" + ad + ".mat");
            if (m == null) s_Log.AppendLine("  EKSİK malzeme: " + ad);
            return m;
        }

        public static void SahneyiKur()
        {
            var v = VeriOku();
            var kayit = KayitOku();
            var binalar = SehirEvEsleme.Adaylar(File.ReadAllText(BinaKaydi));
            var secim = SehirEvEsleme.HepsiniSec(v, binalar);
            Klasor(SCMapBuilder.SceneDir); Klasor(VeriDir); Klasor(AgDir);

            // önkoşullar: malzemeler, şehir prefabları, eski hattın bina prefabları
            if (AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/Sehir_Yol.mat") == null) Malzemeler();
            else
            {
                // kaplama ölçüleri malzemede saklanmaz: kayıttan yeniden okunur
                var reg0 = Json(ArtMap + "/Textures/_map_materials.json");
                foreach (var (ad, set) in new[] { ("Sehir_Yol", "Asfalt"), ("Sehir_Kaldirim", "Kaldirim"), ("Sehir_Beton", "Beton"), ("Sehir_Tas", "Beton"), ("Sehir_Tugla", "Tugla"), ("Sehir_Cadir", "Kumas") })
                {
                    var e = O(Get(reg0, "Foto_" + set)) ?? O(Get(reg0, set));
                    s_Tile[ad] = e != null ? F(Get(e, "tile_m"), 4f) : 4f;
                }
            }
            bool prefabEksik = false;
            foreach (var ad in v.ornek.Keys) if (!File.Exists(PrefabYolu(ad))) { prefabEksik = true; break; }
            if (prefabEksik) Prefablar();
            var gerekliBina = new HashSet<string>(secim.Select(s => s.bina));
            if (gerekliBina.Any(b => !File.Exists(SCMapBuilder.PrefabPath("bina", b))))
            {
                s_Log.AppendLine("Bina prefabları eksik: eski hattın 'Malzemeler' ve 'Prefablar' adımları çalıştırılıyor.");
                SCMapBuilder.MaterialsMenu();
                SCMapBuilder.PrefabsMenu();
            }

            var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var kok = new GameObject("Sehir_v2").transform;
            int ns = SehirDonusum.SektorSayisi(v.dunya);
            var sek = new Sek[ns, ns];
            var sektorKoku = new GameObject("Sektorler").transform; sektorKoku.SetParent(kok, false);
            for (int j = 0; j < ns; j++)
                for (int i = 0; i < ns; i++)
                {
                    var s = new Sek { i = i, j = j, merkez = SehirDonusum.SektorMerkezi(i, j, v.dunya), agYolu = $"{AgDir}/Sektor_{i}_{j}.asset" };
                    var go = new GameObject($"Sektor_{i}_{j}");
                    s.kok = go.transform; s.kok.SetParent(sektorKoku, false); s.kok.position = s.merkez;
                    s.bilesen = go.AddComponent<SehirSektor>();
                    s.bilesen.koordinat = new Vector2Int(i, j);
                    s.bilesen.sinir = new Bounds(s.merkez + Vector3.up * 30f, new Vector3(SehirDonusum.SektorBoyu, 80f, SehirDonusum.SektorBoyu));
                    s.sabit = Alt(s.kok, "Sabit"); s.ana = Alt(s.kok, "Ana"); s.ayrinti = Alt(s.kok, "Ayrinti");
                    s.bilesen.sabit = s.sabit.gameObject; s.bilesen.ana = s.ana.gameObject; s.bilesen.ayrinti = s.ayrinti.gameObject;
                    foreach (var ag in new[] { s.yol, s.cizgi, s.kaldirim, s.duvar, s.yanik }) ag.ofset = s.merkez;
                    sek[i, j] = s;
                }
            Sek Sektor(float x, float z3) { var k = SehirDonusum.Sektor(x, z3, v.dunya); return sek[k.x, k.y]; }

            // ---- yollar, çizgiler, kaldırımlar, duvarlar, yanık izleri (sektör başına birleşik ağ)
            Ilerleme("Yollar ve kaldırımlar", 0.52f);
            float yolT = Tile("Sehir_Yol"), kalT = Tile("Sehir_Kaldirim"), betT = Tile("Sehir_Beton");
            foreach (var y in v.yollar)
                foreach (var (k, d) in Bol(y.d, v.dunya)) YatayYuz(sek[k.x, k.y].yol, d, y.Ana ? YolAnaY : YolAraY, yolT);
            foreach (var c in v.cizgiler) YatayYuz(Sektor(c.d.MerkezX, c.d.MerkezZ).cizgi, c.d, CizgiY, 1f, c.sari ? 1 : 0);
            foreach (var kd in v.kaldirimlar)
            {
                if (kd.Gen < 0.05f || kd.Der < 0.05f) continue;
                foreach (var (k, d) in Bol(kd, v.dunya))
                {
                    var ag = sek[k.x, k.y].kaldirim;
                    YatayYuz(ag, d, KaldirimY, kalT);
                    // yan yüzler yalnız gerçek kenarlarda (sektör kesiminde değil)
                    void Yan(Vector3 a, Vector3 b, Vector3 nn, float u0, float u1)
                        => ag.Dortgen(a, b, b + Vector3.up * KaldirimY, a + Vector3.up * KaldirimY, nn, new Vector2(u0 / kalT, 0f), new Vector2(u1 / kalT, 0f), new Vector2(u1 / kalT, KaldirimY / kalT), new Vector2(u0 / kalT, KaldirimY / kalT));
                    if (Mathf.Abs(d.x0 - kd.x0) < 1e-3f) Yan(new Vector3(d.x0, 0f, -d.z0), new Vector3(d.x0, 0f, -d.z1), Vector3.left, d.z0, d.z1);
                    if (Mathf.Abs(d.x1 - kd.x1) < 1e-3f) Yan(new Vector3(d.x1, 0f, -d.z0), new Vector3(d.x1, 0f, -d.z1), Vector3.right, d.z0, d.z1);
                    if (Mathf.Abs(d.z0 - kd.z0) < 1e-3f) Yan(new Vector3(d.x0, 0f, -d.z0), new Vector3(d.x1, 0f, -d.z0), Vector3.forward, d.x0, d.x1);
                    if (Mathf.Abs(d.z1 - kd.z1) < 1e-3f) Yan(new Vector3(d.x0, 0f, -d.z1), new Vector3(d.x1, 0f, -d.z1), Vector3.back, d.x0, d.x1);
                }
            }
            foreach (var dv in v.duvarlar)
            {
                var s = Sektor(dv.d.MerkezX, dv.d.MerkezZ);
                s.duvar.Kutu(new Vector3(dv.d.x0, 0f, -dv.d.z1), new Vector3(dv.d.x1, dv.h, -dv.d.z0), betT);
                s.duvar.Kutu(new Vector3(dv.d.x0 - 0.05f, dv.h, -dv.d.z1 - 0.05f), new Vector3(dv.d.x1 + 0.05f, dv.h + 0.12f, -dv.d.z0 + 0.05f), betT, 0, true);
                s.duvarlar.Add(dv);
            }
            for (int n = 0; n < v.yanik.Count; n++)
            {
                var yk = v.yanik[n];
                var s = Sektor(yk.x, yk.z);
                float a = n * 1.7f, c = Mathf.Cos(a) * yk.r, sn = Mathf.Sin(a) * yk.r, yy = YanikY + (n % 7) * 0.003f;
                var p = new Vector3(yk.x, yy, -yk.z); Vector3 ex = new Vector3(c, 0f, sn), ez = new Vector3(-sn, 0f, c);
                byte k = (byte)(yk.pist ? 140 : 255);
                s.yanik.Dortgen(p - ex - ez, p + ex - ez, p + ex + ez, p - ex + ez, Vector3.up, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f), 0,
                    new Color32(k, k, k, (byte)(Mathf.Clamp01(yk.alfa) * 255f)));
            }
            Material mYol = M("Sehir_Yol"), mKal = M("Sehir_Kaldirim"), mBet = M("Sehir_Beton"), mYan = M("Sehir_Yanik"), mTas = M("Sehir_Tas"), mTug = M("Sehir_Tugla"), mCad = M("Sehir_Cadir");
            var mCiz = new[] { M("Sehir_Cizgi_Beyaz"), M("Sehir_Cizgi_Sari") };
            const StaticEditorFlags duz = StaticEditorFlags.OccludeeStatic;
            const StaticEditorFlags kati = StaticEditorFlags.OccludeeStatic | StaticEditorFlags.OccluderStatic;
            int ucgenAltyapi = 0;
            foreach (var s in sek)
            {
                string e = $"_{s.i}_{s.j}";
                if (s.yol.KoseSayisi > 0) { ucgenAltyapi += s.yol.UcgenSayisi; AgNesnesi(s, s.sabit, "Yol", s.yol.Bitir("Yol" + e, true), new[] { mYol }, false, false, duz); }
                if (s.cizgi.KoseSayisi > 0) { ucgenAltyapi += s.cizgi.UcgenSayisi; var m = s.cizgi.Bitir("Cizgi" + e); AgNesnesi(s, s.sabit, "Cizgi", m, m.subMeshCount > 1 ? mCiz : new[] { mCiz[0] }, false, false, duz); }
                if (s.kaldirim.KoseSayisi > 0) { ucgenAltyapi += s.kaldirim.UcgenSayisi; AgNesnesi(s, s.sabit, "Kaldirim", s.kaldirim.Bitir("Kaldirim" + e, true), new[] { mKal }, false, true, duz); }
                if (s.yanik.KoseSayisi > 0) AgNesnesi(s, s.sabit, "YanikIzleri", s.yanik.Bitir("Yanik" + e), new[] { mYan }, false, false, 0);
                if (s.duvar.KoseSayisi > 0)
                {
                    ucgenAltyapi += s.duvar.UcgenSayisi;
                    var go = AgNesnesi(s, s.sabit, "Duvar", s.duvar.Bitir("Duvar" + e, true), new[] { mBet }, true, false, kati);
                    foreach (var dv in s.duvarlar)
                    {
                        var bc = go.AddComponent<BoxCollider>();   // gerçek kutu çarpıştırıcı (ağ çarpıştırıcı değil)
                        bc.center = new Vector3(dv.d.MerkezX, (dv.h + 0.12f) * 0.5f, -dv.d.MerkezZ) - s.merkez;
                        bc.size = new Vector3(dv.d.Gen, dv.h + 0.12f, dv.d.Der);
                    }
                }
            }

            // ---- özel yapılar
            Ilerleme("Özel yapılar", 0.58f);
            int ozelSay = 0;
            foreach (var o in v.ozel)
            {
                var s = Sektor(o.x, o.z);
                var ag = new Ag { ofset = s.merkez };
                var merkez = new Vector3(o.x, 0f, -o.z);
                var go = new GameObject($"Ozel_{o.tur}_{ozelSay++}") { layer = s_Env };
                go.transform.SetParent(s.sabit, false);
                Material mat = mTas; float kap = Tile("Sehir_Tas");
                switch (o.tur)
                {
                    case "cadir":
                        {
                            mat = mCad;
                            const float w = 5.2f, l = 7.5f, h = 2.7f, kh = 1.3f;
                            float[][] P =
                            {
                                new[] { -w / 2, 0, -l / 2 }, new[] { w / 2, 0, -l / 2 }, new[] { w / 2, kh, -l / 2 }, new[] { 0, h, -l / 2 }, new[] { -w / 2, kh, -l / 2 },
                                new[] { -w / 2, 0, l / 2 }, new[] { w / 2, 0, l / 2 }, new[] { w / 2, kh, l / 2 }, new[] { 0, h, l / 2 }, new[] { -w / 2, kh, l / 2 },
                            };
                            int[][] Fc = { new[] { 0, 1, 2 }, new[] { 0, 2, 4 }, new[] { 4, 2, 3 }, new[] { 6, 5, 9 }, new[] { 6, 9, 7 }, new[] { 7, 9, 8 }, new[] { 1, 6, 7 }, new[] { 1, 7, 2 },
                                new[] { 5, 0, 4 }, new[] { 5, 4, 9 }, new[] { 2, 7, 8 }, new[] { 2, 8, 3 }, new[] { 9, 4, 3 }, new[] { 9, 3, 8 } };
                            float cy = Mathf.Cos(o.yaw), sy = Mathf.Sin(o.yaw);
                            // three.js yerel → three.js dünya (Ry(yaw)) → Unity (z aynası). Ayna, sağ el CCW ön yüzünü Unity ön yüzüne çevirir: sıra korunur.
                            Vector3 W(float[] p) => new Vector3(o.x + p[0] * cy + p[2] * sy, p[1], -(o.z - p[0] * sy + p[2] * cy));
                            Vector2 U(float[] p) => new Vector2((p[0] + p[2]) / 2.2f, p[1] / 2.2f);
                            foreach (var f in Fc) ag.Ucgen(W(P[f[0]]), W(P[f[1]]), W(P[f[2]]), U(P[f[0]]), U(P[f[1]]), U(P[f[2]]));
                            float ac = Mathf.Abs(cy), asn = Mathf.Abs(sy);
                            var bc = go.AddComponent<BoxCollider>();
                            bc.center = merkez + Vector3.up * 1.1f - s.merkez; bc.size = new Vector3((w * ac + l * asn), 2.2f, (w * asn + l * ac));
                            break;
                        }
                    case "anit":
                        for (int k = 0; k < 3; k++)
                        {
                            float r = 5.5f - k * 1.5f;
                            ag.Kutu(merkez + new Vector3(-r, k * 0.35f, -r), merkez + new Vector3(r, (k + 1) * 0.35f, r), kap);
                        }
                        ag.Silindir(merkez + Vector3.up * 1.05f, 1.15f, 0.5f, 11f, 4, 2f, 4f, Mathf.PI / 4f, false);
                        Kutu(go, merkez + Vector3.up * 0.2f - s.merkez, new Vector3(11f, 0.4f, 11f));
                        Kutu(go, merkez + Vector3.up * 0.525f - s.merkez, new Vector3(5f, 1.05f, 5f));
                        Kutu(go, merkez + Vector3.up * 6f - s.merkez, new Vector3(1.8f, 12f, 1.8f));
                        break;
                    case "baca":
                        {
                            mat = mTug;
                            ag.Silindir(merkez, 1.9f, 1.25f, 32f, 14, 5f, 13f, 0f, true);
                            var cc = go.AddComponent<CapsuleCollider>();
                            cc.direction = 1; cc.radius = 1.6f; cc.height = 32f; cc.center = merkez + Vector3.up * 16f - s.merkez;
                            break;
                        }
                    case "havuz":
                        ag.Simit(merkez + Vector3.up * 0.35f, 6f, 0.45f, 22, 6, kap);
                        ag.Silindir(merkez, 1.2f, 0.9f, 1.6f, 10, 2f, 1f, 0f, true);
                        Kutu(go, merkez + Vector3.up * 0.8f - s.merkez, new Vector3(2.2f, 1.6f, 2.2f));
                        break;
                    default:
                        s_Log.AppendLine("  bilinmeyen özel yapı türü: " + o.tur);
                        break;
                }
                if (ag.KoseSayisi == 0) { UnityEngine.Object.DestroyImmediate(go); continue; }
                var mesh = ag.Bitir(go.name, true);
                AgKaydet(s, mesh);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat; mr.lightProbeUsage = LightProbeUsage.Off; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
                GameObjectUtility.SetStaticEditorFlags(go, o.tur == "havuz" ? duz : kati);
            }

            // ---- zemin (splat boyalı arazi)
            Ilerleme("Zemin", 0.62f);
            var zemin = ZeminKur(v);
            zemin.transform.SetParent(kok, true);

            // ---- girilebilir binalar
            Ilerleme("Binalar", 0.66f);
            var binaPrefab = new Dictionary<string, GameObject>();
            int evKonan = 0; var evEksik = new HashSet<string>();
            for (int n = 0; n < v.evler.Count; n++)
            {
                var e = v.evler[n]; var sc = secim[n];
                if (!binaPrefab.TryGetValue(sc.bina, out var pf)) binaPrefab[sc.bina] = pf = AssetDatabase.LoadAssetAtPath<GameObject>(SCMapBuilder.PrefabPath("bina", sc.bina));
                if (pf == null) { evEksik.Add(sc.bina); continue; }
                var s = Sektor(e.x, e.z);
                if (s.evler == null) s.evler = Alt(s.ana, "Evler");
                var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, s.evler);
                go.name = $"{sc.bina}_{n:000}";
                go.transform.SetPositionAndRotation(SehirDonusum.Konum(e.x, 0f, e.z), Quaternion.Euler(0f, SehirDonusum.BinaYawDerece(e.yaw), 0f));
                go.transform.localScale = new Vector3(sc.sx, 1f, sc.sz);   // yalnız taban ölçeklenir (±%15); kat yüksekliği korunur
                s.ev++; evKonan++;
            }

            // ---- örnekler: model başına tek prefab; örnek başına dönüş + ölçek + renk
            int konan = 0, renkli = 0, sira = 0; var prefabEksikleri = new List<string>();
            foreach (var kv in v.ornek)
            {
                Ilerleme("Örnekler: " + kv.Key, 0.7f + 0.2f * sira++ / v.ornek.Count);
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabYolu(kv.Key));
                kayit.modeller.TryGetValue(kv.Key, out var mk);
                if (pf == null || mk == null) { prefabEksikleri.Add(kv.Key + " (" + kv.Value.Count + ")"); continue; }
                bool ayrinti = mk.gor == 0;
                foreach (var o in kv.Value)
                {
                    var s = Sektor(o.x, o.z);
                    string gk = (ayrinti ? "y/" : "a/") + kv.Key;
                    if (!s.gruplar.TryGetValue(gk, out var grup)) s.gruplar[gk] = grup = Alt(ayrinti ? s.ayrinti : s.ana, kv.Key);
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, grup);
                    go.transform.SetPositionAndRotation(SehirDonusum.Konum(o.x, o.y, o.z), SehirDonusum.OrnekDonus(o.yaw, o.egimX, o.egimZ));
                    go.transform.localScale = SehirDonusum.OrnekOlcek(o, mk.webOlcek);
                    s.ornek++; konan++;
                    if (!o.Renkli) continue;
                    var c = SehirDonusum.Renk(o.renk);
                    foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                    {
                        if (r is ParticleSystemRenderer) continue;
                        s.renkliler.Add(r); s.renkler.Add(c);
                    }
                    renkli++;
                }
            }

            // ---- lambalar (gece ışıkları): bozukların yarısı titrek, yarısı kapalı
            Ilerleme("Lambalar ve efektler", 0.92f);
            int isik = 0, titrek = 0, kapali = 0, bozukSira = 0;
            foreach (var l in v.lamba)
            {
                bool titrer = false;
                if (l.bozuk) { if (bozukSira++ % 2 == 1) { kapali++; continue; } titrer = true; titrek++; }
                var s = Sektor(l.x, l.z);
                if (s.isiklar == null) s.isiklar = Alt(s.ana, "Isiklar");
                var go = new GameObject($"Lamba_{isik++:000}");
                go.transform.SetParent(s.isiklar, false);
                go.transform.SetPositionAndRotation(SehirDonusum.Konum(l.x, l.y, l.z), Quaternion.Euler(90f, 0f, 0f));
                var lt = go.AddComponent<Light>();
                lt.type = LightType.Spot; lt.spotAngle = 115f; lt.innerSpotAngle = 60f; lt.range = 16f; lt.intensity = 2f;
                lt.color = new Color(1f, 0.76f, 0.48f); lt.shadows = LightShadows.None; lt.enabled = false;
                var ml = go.AddComponent<MapLight>();
                ml.kind = "sokak"; ml.flicker = titrer; ml.baseIntensity = 2f;
            }

            // ---- yönetim: sektör yükleyici, efekt havuzu, ışık yöneticisi
            var yon = new GameObject("SehirYonetimi"); yon.transform.SetParent(kok, false);
            var yuk = yon.AddComponent<SehirSektorYukleyici>();
            foreach (var s in sek)
            {
                s.bilesen.renkliler = s.renkliler.ToArray(); s.bilesen.renkler = s.renkler.ToArray();
                s.bilesen.ornekSayisi = s.ornek; s.bilesen.evSayisi = s.ev;
                s.bilesen.RenkleriUygula();
                yuk.sektorler.Add(s.bilesen);
            }
            var efekt = yon.AddComponent<SehirEfektHavuzu>();
            efekt.atesMalzemesi = M("Sehir_Efekt_Ates"); efekt.dumanMalzemesi = M("Sehir_Efekt_Duman");
            efekt.atesler = v.ates.Select(a => new SehirEfektHavuzu.Nokta { konum = SehirDonusum.Konum(a.x, a.y, a.z), boy = a.boy }).ToArray();
            efekt.dumanlar = v.duman.Select(a => new SehirEfektHavuzu.Nokta { konum = SehirDonusum.Konum(a.x, a.y, a.z), boy = a.boy, yukseklik = a.yukseklik }).ToArray();
            yon.AddComponent<MapLightManager>();   // gece: en yakın birkaç lambayı açar (DayNightCycle SetNight çağırır)

            // ---- işaretler: araç noktaları, parklar, bölge adları (oyun sistemleri buradan okur)
            var isaret = new GameObject("Isaretler").transform; isaret.SetParent(kok, false);
            for (int n = 0; n < v.arac.Count; n++)
            {
                var a = v.arac[n];
                var go = new GameObject($"AracNoktasi_{a.ad}_{n}"); go.transform.SetParent(isaret, false);
                go.transform.SetPositionAndRotation(SehirDonusum.Konum(a.x, 0f, a.z), SehirDonusum.IleriZDonus(a.yaw));
            }
            for (int n = 0; n < v.park.Count; n++) { var go = new GameObject($"Park_{n}"); go.transform.SetParent(isaret, false); go.transform.position = SehirDonusum.Konum(v.park[n].x, 0f, v.park[n].y); }
            foreach (var et in v.etiketler) { var go = new GameObject("Bolge_" + et.ad); go.transform.SetParent(isaret, false); go.transform.position = SehirDonusum.Konum(et.x, 0f, et.z); }

            Isiklandirma(kok);
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(sahne, Sahne);

            // ---- sayım
            var ev = SehirSayim.Evler(v, secim);
            var ek = new Dictionary<string, string>
            {
                ["kurulum"] = "{\"sahne\": \"" + Sahne + "\", \"konan_ornek\": " + konan + ", \"renkli_ornek\": " + renkli + ", \"konan_bina\": " + evKonan
                              + ", \"isik\": " + isik + ", \"titrek_isik\": " + titrek + ", \"kapali_lamba\": " + kapali + ", \"altyapi_ucgen\": " + ucgenAltyapi
                              + ", \"prefabi_olmayan\": [" + string.Join(", ", prefabEksikleri.Concat(evEksik).Select(x => "\"" + x + "\"")) + "]}",
            };
            Directory.CreateDirectory(Path.GetDirectoryName(SayimYolu));
            File.WriteAllText(SayimYolu, SehirSayim.Json(v, kayit, secim, DateTime.Now.ToString("yyyy-MM-dd HH:mm"), ek), new UTF8Encoding(false));

            s_Log.AppendLine($"Sahne: {Sahne}; sektör {ns}x{ns} ({SehirDonusum.SektorBoyu} m)");
            s_Log.AppendLine($"Örnek: {konan}/{v.OrnekSayisi} ({v.ornek.Count} model, {renkli} renkli)" + (prefabEksikleri.Count > 0 ? "; prefabı olmayan: " + string.Join(", ", prefabEksikleri) : ""));
            s_Log.AppendLine($"Bina: {evKonan}/{v.evler.Count}; sığmayan {ev.sigmayan}, türü uymayan {ev.turUymayan}, katı uymayan {ev.katUymayan}, ölçeği sınırda {ev.olcekSinirda}"
                             + (evEksik.Count > 0 ? "; prefabı olmayan bina: " + string.Join(", ", evEksik) : ""));
            foreach (var kv in ev.esleme) s_Log.AppendLine($"  {kv.Key}: {kv.Value}");
            s_Log.AppendLine($"Işık: {isik} (titrek {titrek}, kapalı bozuk {kapali}); ateş {v.ates.Count}, duman {v.duman.Count} (havuz {efekt.atesHavuzu}+{efekt.dumanHavuzu})");
            s_Log.AppendLine($"Altyapı ağları: {ucgenAltyapi} üçgen; özel yapı {ozelSay}");
            s_Log.AppendLine("Sayım: " + SayimYolu);
            s_Log.AppendLine("Occlusion: statik bayraklar verildi; fırınlama için 'Şehir v2/4 - Occlusion Culling Fırınla'.");
        }

        static Transform Alt(Transform ust, string ad)
        {
            var go = new GameObject(ad) { layer = s_Env };
            go.transform.SetParent(ust, false);
            return go.transform;
        }

        static void Kutu(GameObject go, Vector3 merkez, Vector3 boyut)
        {
            var bc = go.AddComponent<BoxCollider>();
            bc.center = merkez; bc.size = boyut;
        }

        static GameObject ZeminKur(SehirVerisi v)
        {
            const int N = 1024;
            float G = SehirZemin.Kenar(v);
            var splat = SehirZemin.Splat(v, N);
            // splat dokusu (R toprak, G taş, B yanık): araçlar ve denetim için saklanır
            var px = new Color32[N * N];
            var a = new float[N, N, 4];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float r = splat[y, x, 0], g = splat[y, x, 1], b = splat[y, x, 2];
                    px[y * N + x] = new Color32((byte)(r * 255f), (byte)(g * 255f), (byte)(b * 255f), 255);
                    SehirZemin.Agirliklar(r, g, b, out a[y, x, 0], out a[y, x, 1], out a[y, x, 2], out a[y, x, 3]);
                }
            var t = new Texture2D(N, N, TextureFormat.RGBA32, false);
            t.SetPixels32(px);
            File.WriteAllBytes(SplatYolu, t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t);

            string tdYolu = VeriDir + "/Sehir_Zemin.asset";
            var td = AssetDatabase.LoadAssetAtPath<TerrainData>(tdYolu);
            if (td == null) { td = new TerrainData(); AssetDatabase.CreateAsset(td, tdYolu); }
            td.heightmapResolution = 33;            // düz zemin
            td.size = new Vector3(G, 20f, G);
            td.terrainLayers = ZeminKatmanlari.Select(k => AssetDatabase.LoadAssetAtPath<TerrainLayer>(KatmanYolu(k))).ToArray();
            td.alphamapResolution = N;
            td.SetAlphamaps(0, 0, a);
            EditorUtility.SetDirty(td);

            var go = Terrain.CreateTerrainGameObject(td);
            go.name = "Zemin";
            go.layer = s_Env;
            go.transform.position = new Vector3(-G * 0.5f, 0f, -G * 0.5f);
            var terrain = go.GetComponent<Terrain>();
            terrain.heightmapPixelError = 8f;
            terrain.basemapDistance = 220f;
            terrain.drawInstanced = true;
            terrain.shadowCastingMode = ShadowCastingMode.Off;
            var tsh = Shader.Find("Universal Render Pipeline/Terrain/Lit");
            if (tsh != null)
            {
                var tm = MatVarlik("Sehir_Zemin", tsh);
                tm.enableInstancing = true;
                terrain.materialTemplate = tm;
            }
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.OccludeeStatic);
            s_Log.AppendLine($"Zemin: {G} m, splat {N}x{N} ({SplatYolu}), katman: {string.Join(", ", ZeminKatmanlari)}");
            return go;
        }

        static void Isiklandirma(Transform kok)
        {
            var sun = new GameObject("Gunes");
            sun.transform.SetParent(kok, false);
            sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            var l = sun.AddComponent<Light>();
            l.type = LightType.Directional; l.color = new Color(1f, 0.95f, 0.86f); l.intensity = 1.15f; l.shadows = LightShadows.Soft;
            RenderSettings.sun = l;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.56f, 0.62f, 0.7f);
            RenderSettings.ambientEquatorColor = new Color(0.46f, 0.45f, 0.42f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.2f, 0.18f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.62f, 0.64f, 0.66f);
            RenderSettings.fogStartDistance = 140f;
            RenderSettings.fogEndDistance = 420f;
        }
    }
}
