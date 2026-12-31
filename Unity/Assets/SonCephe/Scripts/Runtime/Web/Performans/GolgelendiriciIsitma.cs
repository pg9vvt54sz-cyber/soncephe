using System;
using System.IO;
using System.Threading.Tasks;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Gölgelendirici ısıtma: ilk atışta, ilk patlamada takılma olmasın. Üç yol birlikte çalışır:
    /// 1) telefonda görülen çizim durumları kaydedilir (GraphicsStateCollection; Vulkan, Metal) ve sonraki açılışta arka planda önceden kurulur,
    /// 2) paketle gelen varyant listesi (Editor üretir, "Performans/Varyantlar") yükleme ekranında ısıtılır,
    /// 3) Isit(nesneler): yeni yüklenen modeller yükleme ekranında küçük bir hedefe bir kez çizilir; doku ve ağlar ekran kartına o sırada gider (web'de isindir).
    /// </summary>
    public static class GolgelendiriciIsitma
    {
        const string KIz = "isitmaIz";
        static GraphicsStateCollection s_K; static int s_Bilinen; static bool s_Izliyor, s_Basladi;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_K = null; s_Bilinen = 0; s_Izliyor = s_Basladi = false; }

        /// <summary>Kayıt cihaza, çizim arabirimine, uygulama sürümüne ve grafik düzeyine özeldir: sürücü ya da düzey değişince eskisi işe yaramaz.</summary>
        static string Yol()
        {
            string ad = SystemInfo.graphicsDeviceType + "_" + SystemInfo.graphicsDeviceVersion + "_" + Application.version + "_" + QualitySettings.GetQualityLevel();
            uint h = 2166136261; foreach (char c in ad) h = (h ^ c) * 16777619;
            return Path.Combine(Application.persistentDataPath, "isitma", h.ToString("x8") + ".graphicsstate");
        }

        /// <summary>Lobi açılınca çağrılır (kendiliğinden, KareYonetici). Kayıt varsa arka planda ısıtır, sonra bu oturumun yeni durumlarını izler.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Basla()
        {
            if (s_Basladi || Application.isEditor) return;
            s_Basladi = true;
            var t = SystemInfo.graphicsDeviceType;
            if (t != GraphicsDeviceType.Vulkan && t != GraphicsDeviceType.Metal && t != GraphicsDeviceType.Direct3D12) return;   // GLES'te durum nesnesi yok
            try
            {
                string y = Yol(); s_K = new GraphicsStateCollection();
                if (File.Exists(y) && s_K.LoadFromFile(y) && s_K.totalGraphicsStateCount > 0) { s_Bilinen = s_K.totalGraphicsStateCount; KareYonetici.Ekle(new DurumIsi(s_K), IsOnceligi.Bos); }
                else { s_K = new GraphicsStateCollection(); Izle(); }
            }
            catch (Exception e) { s_K = null; Debug.LogWarning("[Isıtma] durum kaydı kullanılamadı: " + e.Message); }
        }

        sealed class DurumIsi : IKareIsi
        {
            readonly GraphicsStateCollection m_K; JobHandle m_Is; bool m_Var; int m_Tur;
            public DurumIsi(GraphicsStateCollection k) { m_K = k; }
            public bool Adim()
            {
                if (m_Var) { if (!m_Is.IsCompleted) return false; m_Is.Complete(); m_Var = false; }
                if (m_K.isWarmedUp || ++m_Tur > 4096) { Izle(); return true; }
                m_Is = m_K.WarmUpProgressively(4); m_Var = true;
                return false;
            }
        }

        static void Izle()
        {
            // son üç oturumda yeni durum çıkmadıysa izlemenin küçük yükü de ödenmez
            if (s_K == null || s_Izliyor || PlayerPrefs.GetInt(KIz + Application.version, 0) >= 3) return;
            s_Izliyor = s_K.BeginTrace();
        }

        /// <summary>Maç bitince ve uygulama arka plana geçerken: yeni görülen durumlar dosyaya yazılır.</summary>
        public static void Kaydet()
        {
            if (!s_Izliyor || s_K == null) return;
            try
            {
                s_K.EndTrace(); s_Izliyor = false;
                int n = s_K.totalGraphicsStateCount;
                if (n > s_Bilinen)
                {
                    string y = Yol(), g = y + ".tmp"; Directory.CreateDirectory(Path.GetDirectoryName(y));
                    foreach (var f in Directory.GetFiles(Path.GetDirectoryName(y))) if (f != y && File.GetLastWriteTimeUtc(f) < DateTime.UtcNow.AddDays(-30)) File.Delete(f);   // eski sürümlerin kayıtları
                    if (s_K.SaveToFile(g)) { if (File.Exists(y)) File.Delete(y); File.Move(g, y); }
                    PlayerPrefs.SetInt(KIz + Application.version, 0); s_Bilinen = n;
                }
                else PlayerPrefs.SetInt(KIz + Application.version, PlayerPrefs.GetInt(KIz + Application.version, 0) + 1);
                Izle();
            }
            catch (Exception e) { s_Izliyor = false; Debug.LogWarning("[Isıtma] kaydedilemedi: " + e.Message); }
        }

        /// <summary>Yükleme ekranında: paketle gelen varyant listesini parça parça ısıtır. surer false olunca durur (kalanı sonraki yüklemede sürer): oyun oynanırken gölgelendirici derlenmesi takılma demektir.</summary>
        public static async Task Varyantlar(Action<float> ilerle, Func<bool> surer)
        {
            var v = await Icerik.Al<ShaderVariantCollection>("Performans/Varyantlar");
            if (v == null) return;
            while (!v.isWarmedUp)
            {
                if (v.WarmUpProgressively(8)) break;
                if (ilerle != null) ilerle(v.variantCount > 0 ? v.warmedUpVariantCount / (float)v.variantCount : 1f);
                await Task.Yield(); if (!surer()) return;
            }
            if (ilerle != null) ilerle(1f);
        }

        /// <summary>
        /// Yüklenen modelleri oyuncu görmeden bir kez çizer (yükleme ekranında). Nesneler prefab olabilir; kopyaları iş bitince yok edilir.
        /// Sahnenin ışığı ve gölgesi açıkken çağrılmalı ki doğru varyantlar kurulsun. MonoBehaviour'lu prefabın Awake'i çalışır.
        /// </summary>
        public static Task Isit(System.Collections.Generic.IReadOnlyList<GameObject> nesneler)
        {
            if (nesneler == null || nesneler.Count == 0) return Task.CompletedTask;
            var i = new CizimIsi(nesneler); KareYonetici.Ekle(i, IsOnceligi.Yuksek); return i.Bitti;
        }

        /// <summary>
        /// Haritanın kodla çizilen malzemelerini haritanın köşe düzeniyle bir kez çizer: tek tek ve örneklemeli (Graphics.RenderMeshInstanced), çünkü ikisi ayrı varyanttır.
        /// Oyuncu yürüdükçe açılan parçalar ilk görünüşte takılmasın.
        /// </summary>
        public static Task Isit(Material[] malzemeler, VertexAttributeDescriptor[] duzen)
        {
            if (malzemeler == null || malzemeler.Length == 0) return Task.CompletedTask;
            var i = new CizimIsi(malzemeler, duzen); KareYonetici.Ekle(i, IsOnceligi.Yuksek); return i.Bitti;
        }

        sealed class CizimIsi : IKareIsi
        {
            readonly System.Collections.Generic.IReadOnlyList<GameObject> m_L; readonly TaskCompletionSource<bool> m_T = new TaskCompletionSource<bool>();
            int m_I; Camera m_K; RenderTexture m_H;
            public Task Bitti => m_T.Task;
            public CizimIsi(System.Collections.Generic.IReadOnlyList<GameObject> l) { m_L = l; }

            const int Birden = 6; readonly Material[] m_M; readonly VertexAttributeDescriptor[] m_D; Mesh m_Ag;
            public CizimIsi(Material[] m, VertexAttributeDescriptor[] d) { m_L = System.Array.Empty<GameObject>(); m_M = m; m_D = d; }
            void Malzemeler()
            {
                if (m_Ag == null)
                {
                    m_Ag = new Mesh { name = "Isitma", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-1f, -1f), new Vector3(-1f, 1f), new Vector3(1f, 1f), new Vector3(1f, -1f) }, normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back }, colors32 = new Color32[4], uv = new Vector2[4] };
                    m_Ag.SetVertexBufferParams(4, m_D); m_Ag.triangles = new[] { 0, 1, 2, 0, 2, 3 }; m_Ag.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
                }
                var o = new GameObject("IsitmaParca"); o.AddComponent<MeshFilter>().sharedMesh = m_Ag; var r = o.AddComponent<MeshRenderer>(); var yer = m_K.transform.position + Vector3.forward * 5f; o.transform.position = yer;
                try
                {
                    var L = new System.Collections.Generic.List<Material>(Birden); for (int n = 0; n < Birden && m_I < m_M.Length; m_I++) { var m = m_M[m_I]; if (m == null || m.shader == null) continue; L.Add(m); n++; }
                    if (L.Count == 0) return; r.sharedMaterials = L.ToArray(); var x = new[] { Matrix4x4.Translate(yer), Matrix4x4.Translate(yer + Vector3.right) };
                    foreach (var m in L) if (m.enableInstancing) Graphics.RenderMeshInstanced(new RenderParams(m) { camera = m_K, worldBounds = new Bounds(yer, Vector3.one * 6f), receiveShadows = true, shadowCastingMode = ShadowCastingMode.On }, m_Ag, 0, x);
                    m_K.Render();
                }
                finally { UnityEngine.Object.Destroy(o); }
            }

            public bool Adim()
            {
                try
                {
                    if (m_K == null) Kur();
                    if (m_I < m_L.Count) { Ciz(m_L[m_I++]); return false; } if (m_M != null && m_I < m_M.Length) { Malzemeler(); return false; }
                }
                catch (Exception e) { Debug.LogWarning("[Isıtma] " + e.Message); }
                if (m_K != null) UnityEngine.Object.Destroy(m_K.gameObject); if (m_Ag != null) UnityEngine.Object.Destroy(m_Ag);
                if (m_H != null) { m_H.Release(); UnityEngine.Object.Destroy(m_H); }
                m_T.TrySetResult(true);
                return true;
            }

            void Kur()
            {
                m_H = new RenderTexture(64, 64, 24, RenderTextureFormat.Default) { name = "Isitma" };
                var go = new GameObject("IsitmaKamera"); go.transform.position = new Vector3(0f, -4000f, 0f);
                m_K = go.AddComponent<Camera>(); m_K.enabled = false; m_K.targetTexture = m_H; m_K.fieldOfView = 60f; m_K.nearClipPlane = 0.05f; m_K.farClipPlane = 200f; m_K.clearFlags = CameraClearFlags.SolidColor;
                RenkYonetici.KameraHazirla(m_K);
            }

            void Ciz(GameObject p)
            {
                if (p == null) return;
                var o = UnityEngine.Object.Instantiate(p, m_K.transform.position + Vector3.forward * 10f, Quaternion.identity);
                try
                {
                    var c = o.GetComponentsInChildren<Renderer>(true); if (c.Length == 0) return;
                    var b = c[0].bounds; for (int i = 1; i < c.Length; i++) b.Encapsulate(c[i].bounds);
                    float uz = Mathf.Clamp(b.extents.magnitude * 2f, 1f, 60f);
                    m_K.transform.position = b.center - Vector3.forward * uz; m_K.farClipPlane = uz * 3f;
                    m_K.Render();
                }
                finally { m_K.transform.position = new Vector3(0f, -4000f, 0f); UnityEngine.Object.Destroy(o); }
            }
        }
    }
}
