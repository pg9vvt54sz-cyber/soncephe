using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Karakter;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Maç dışı bir 3B sahnenin ışığı: yön ışıkları, yarım küre + oda ortamı ve yansıma. Lobi, garaj ve önizleme aynı Unity sahnesinde durur; her kamera çizilmeden hemen önce kendi ışığı açılır, ötekilerinki kapanır.
    /// Web gücü I olan yön ışığı Unity'de I/π'dir (three.js ışığı π'ye bölmez).
    /// </summary>
    public sealed class SahneOrtami
    {
        static readonly List<SahneOrtami> s_L = new List<SahneOrtami>(); static SahneOrtami s_Acik; static Task<Cubemap> s_Is; static Cubemap s_Oda;
        // RoomEnvironment'ın pürüz 1 aydınlatması (gri): 1, y, z, x, xy, yz, 3z²-1, xz, x²-y²
        static readonly float[] Oda = { .433f, .4785f, .4628f, -.0596f, 0f, 0f, .0614f, 0f, -.1133f };
        public readonly Camera Kamera;
        /// <summary>Aynı ışığı kullanan ikinci kamera (yansıma).</summary>
        public Camera EkKamera; readonly Transform _ust; readonly List<Light> _isik = new List<Light>(); SphericalHarmonicsL2 _sh; bool _yansima; float _yansimaK = 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_L.Clear(); s_Acik = null; s_Is = null; s_Oda = null; RenderPipelineManager.beginCameraRendering -= Basla; }

        public SahneOrtami(Camera k, Transform ust) { Kamera = k; _ust = ust; if (s_L.Count == 0) RenderPipelineManager.beginCameraRendering += Basla; s_L.Add(this); }

        /// <summary>three.js HemisphereLight.</summary>
        public SahneOrtami Yarimkure(Color ust, Color alt, float guc) { Color u = ust.linear, a = alt.linear; for (int i = 0; i < 3; i++) { float x = u[i] * guc / Mathf.PI, y = a[i] * guc / Mathf.PI; _sh[i, 0] += (x + y) * .5f; _sh[i, 1] += (x - y) * .5f; } s_Acik = null; return this; }
        /// <summary>three.js scene.environment = RoomEnvironment: yaygın ışık ve yansıma. guc: envMapIntensity.</summary>
        public SahneOrtami OdaIsigi(float guc = 1f) { for (int i = 0; i < 3; i++) for (int j = 0; j < 9; j++) _sh[i, j] += Oda[j] * (j == 3 || j == 4 || j == 7 ? -guc : guc); _yansima = true; _yansimaK = guc; _ = OdaKubu(); return this; }
        /// <summary>Yön ışığı; yerler web ekseninde. Gölgeli olan ana ışıktır (sahnede bir tane).</summary>
        public Light Yon(Color renk, float guc, Vector3 yer, Vector3 hedef, bool golge = false)
        {
            var o = new GameObject(golge ? "AnaIsik" : "Isik"); o.transform.SetParent(_ust, false); o.transform.localRotation = Quaternion.LookRotation(WebKoordinat.Nokta(hedef - yer)); var l = o.AddComponent<Light>(); l.type = LightType.Directional; l.color = renk; l.useColorTemperature = false; l.intensity = guc / Mathf.PI; l.shadows = golge ? LightShadows.Soft : LightShadows.None; l.shadowStrength = 1f; l.shadowBias = .03f; l.shadowNormalBias = .25f; l.enabled = false; l.renderMode = LightRenderMode.ForcePixel; _isik.Add(l); s_Acik = null; return l;
        }
        /// <summary>Zayıf dolgu ışığı: telefonda nesne başına ışık sayısı sınırlıdır, bu yüzden yaygın ışığa katılır (parlaması olmaz).</summary>
        public SahneOrtami Dolgu(Color renk, float guc, Vector3 yer, Vector3 hedef)
        {
            Yayili(ref _sh, WebKoordinat.Nokta(yer - hedef).normalized, renk.linear * (guc / Mathf.PI)); s_Acik = null; return this;
        }
        /// <summary>d yönünden gelen ışığın yaygın katkısı.</summary>
        internal static void Yayili(ref SphericalHarmonicsL2 _sh, Vector3 d, Color c)
        {
            float a = 1.5f * d.z * d.z - .5f; for (int i = 0; i < 3; i++) { float k = c[i], m = k * 5f / 32f; _sh[i, 0] += k * .25f - m * a; _sh[i, 1] += k * .5f * d.y; _sh[i, 2] += k * .5f * d.z; _sh[i, 3] += k * .5f * d.x; _sh[i, 4] += m * 6f * d.x * d.y; _sh[i, 5] += m * 6f * d.y * d.z; _sh[i, 6] += m * a; _sh[i, 7] += m * 6f * d.x * d.z; _sh[i, 8] += m * 1.5f * (d.x * d.x - d.y * d.y); }
        }

        static void Basla(ScriptableRenderContext c, Camera k) { for (int i = 0; i < s_L.Count; i++) if (s_L[i].Kamera == k || s_L[i].EkKamera == k) { if (s_Acik != s_L[i]) s_L[i].Uygula(); return; } }
        void Uygula()
        {
            for (int i = 0; i < s_L.Count; i++) { bool b = s_L[i] == this; var L = s_L[i]._isik; for (int j = 0; j < L.Count; j++) if (L[j] != null) L[j].enabled = b; } s_Acik = this;
            Light gunes = null; for (int j = 0; j < _isik.Count; j++) if (_isik[j] != null && _isik[j].shadows != LightShadows.None) gunes = _isik[j]; RenderSettings.sun = gunes; RenderSettings.ambientMode = AmbientMode.Custom; RenderSettings.ambientProbe = _sh; RenderSettings.fog = false;
            var kup = _kup != null ? _kup : _yansima ? s_Oda : null; if (kup != null) { RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = kup; RenderSettings.reflectionIntensity = _yansimaK; }
        }
        /// <summary>Sahne kapanır; ışığını bir sonraki çizilen kamera kurar.</summary>
        public void Kapat() { for (int j = 0; j < _isik.Count; j++) if (_isik[j] != null) UnityEngine.Object.Destroy(_isik[j].gameObject); _isik.Clear(); s_L.Remove(this); if (s_Acik == this) s_Acik = null; if (s_L.Count == 0) { RenderPipelineManager.beginCameraRendering -= Basla; if (s_Oda != null && RenderSettings.customReflectionTexture == s_Oda) RenderSettings.customReflectionTexture = null; if (s_Oda != null) UnityEngine.Object.Destroy(s_Oda); s_Oda = null; s_Is = null; } }

        Cubemap _kup;
        /// <summary>Oda yerine sahnenin kendi yansıma kübü ve yaygın ışığı.</summary>
        public SahneOrtami Studyo(Cubemap c, in SphericalHarmonicsL2 sh) { _sh = _sh + sh; _kup = c; s_Acik = null; return this; }

        // ---------------------------------------------------------------- oda yansıması
        static Task<Cubemap> OdaKubu() => s_Is ??= OdaAl();
        static async Task<Cubemap> OdaAl()
        {
            var t = await Icerik.Al<TextAsset>("Veri/ortam_oda"); if (t == null) { s_Is = null; return null; } byte[] b = t.bytes; Icerik.Birak<TextAsset>("Veri/ortam_oda"); if (s_L.Count == 0) { s_Is = null; return null; }
            try { s_Oda = Kup(b); } catch (Exception e) { Debug.LogError("[SonCephe] oda yansıması okunamadı: " + e.Message); } s_Acik = null; return s_Oda;
        }
        // 'SCH1' paketi (Tools/Aktarim/is_ortam.mjs): boy, kademe, renk (yarım kayan RGBA; kademe → yüz sırasıyla)
        static Cubemap Kup(byte[] b)
        {
            if (b.Length > 18 && b[0] == 0x1f && b[1] == 0x8b) { var o = new byte[BitConverter.ToInt32(b, b.Length - 4)]; int k = 0; using (var z = new GZipStream(new MemoryStream(b), CompressionMode.Decompress)) while (k < o.Length) { int n = z.Read(o, k, o.Length - k); if (n <= 0) throw new FormatException("eksik"); k += n; } b = o; }
            if (b.Length < 8 || b[0] != 'S' || b[1] != 'C' || b[2] != 'H' || b[3] != '1') throw new FormatException("başlık"); int bas = BitConverter.ToInt32(b, 4); var j = SCJson.O(SCJson.Parse(Encoding.UTF8.GetString(b, 8, bas))); int boy = SCJson.I(SCJson.Get(j, "boy")), kad = SCJson.I(SCJson.Get(j, "kademe")); var d = SCJson.L(SCJson.Get(SCJson.O(SCJson.Get(j, "dizi")), "renk"));
            var u = new ushort[SCJson.I(d[2])]; Buffer.BlockCopy(b, 8 + bas + SCJson.I(d[1]), u, 0, u.Length * 2); var c = new Cubemap(boy, TextureFormat.RGBAHalf, kad) { name = "ortam_oda", hideFlags = HideFlags.DontSave, filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp }; int y = 0;
            for (int m = 0; m < kad; m++) { int s = Mathf.Max(1, boy >> m) * Mathf.Max(1, boy >> m) * 4; for (int f = 0; f < 6; f++) { c.SetPixelData(u, m, (CubemapFace)f, y); y += s; } } c.Apply(false, true); return c;
        }
    }

    /// <summary>Hazır çizilmiş arka plan resmi: kameranın önünde ekranı kaplayan kare (SC_LobiArka). Kesim web'deki "cover" gibidir.</summary>
    public sealed class SahneArkasi
    {
        static Mesh s_Kare; readonly GameObject _o; readonly MeshRenderer _r; readonly string _adres; Material _m; Texture2D _t; bool _bitti; static readonly int Dik = Shader.PropertyToID("_Dik"), Poz = Shader.PropertyToID("_Poz"), Harita = Shader.PropertyToID("_BaseMap");
        /// <summary>Görünen dikdörtgen (x, y, en, boy; resim oranı, y alttan); boş: ortalanmış "cover".</summary>
        public Vector4? Kesim; public bool Hazir => _t != null && _m != null; public Texture2D Resim => _t;

        public static Mesh Kare { get { if (s_Kare != null) return s_Kare; s_Kare = new Mesh { name = "Kare01", hideFlags = HideFlags.DontSave }; s_Kare.vertices = new[] { Vector3.zero, Vector3.up, new Vector3(1f, 1f), Vector3.right }; s_Kare.uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }; s_Kare.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back }; s_Kare.triangles = new[] { 0, 1, 2, 0, 2, 3 }; return s_Kare; } }

        public SahneArkasi(Camera k, string adres) { _adres = adres; _o = new GameObject("ArkaPlan"); _o.layer = k.gameObject.layer; _o.transform.SetParent(k.transform, false); _o.AddComponent<MeshFilter>().sharedMesh = Kare; _r = _o.AddComponent<MeshRenderer>(); _r.shadowCastingMode = ShadowCastingMode.Off; _r.receiveShadows = false; _r.lightProbeUsage = LightProbeUsage.Off; _r.reflectionProbeUsage = ReflectionProbeUsage.Off; _r.enabled = false; _ = Al(); }
        async Task Al()
        {
            var t = await Icerik.Al<Texture2D>(_adres); if (t == null) return; var m = await Icerik.Al<Material>("Malzeme/Lobi_Arka"); if (_bitti || m == null) { Icerik.Birak<Texture2D>(_adres); if (m != null) Icerik.Birak<Material>("Malzeme/Lobi_Arka"); return; }
            _t = t; _m = new Material(m) { hideFlags = HideFlags.DontSave }; Icerik.Birak<Material>("Malzeme/Lobi_Arka"); _m.SetTexture(Harita, t); _r.sharedMaterial = _m; _r.enabled = true;
        }
        /// <summary>Kamera yerine oturduktan sonra.</summary>
        public void Yerlestir(Camera k)
        {
            if (!Hazir) return; float z = Mathf.Lerp(k.nearClipPlane, k.farClipPlane, .5f); var p = k.projectionMatrix; float w = 2f * z / p.m00, h = 2f * z / p.m11; _o.transform.localPosition = new Vector3(z * (p.m02 - 1f) / p.m00, z * (p.m12 - 1f) / p.m11, z);   // kayık (merkezden sapan) kamerada da ekranı kaplar
            _o.transform.localScale = new Vector3(w, h, 1f);
            Vector4 d; if (Kesim.HasValue) d = Kesim.Value; else { float r = k.aspect / ((float)_t.width / _t.height); d = r > 1f ? new Vector4(0f, (1f - 1f / r) / 2f, 1f, 1f / r) : new Vector4((1f - r) / 2f, 0f, r, 1f); } _m.SetVector(Dik, d); _m.SetFloat(Poz, 1.15f * RenkYonetici.Parlaklik);
        }
        public void Goster(bool v) { if (_o.activeSelf != v) _o.SetActive(v); }
        public void Kapat() { if (_bitti) return; _bitti = true; if (_t != null) Icerik.Birak<Texture2D>(_adres); _t = null; if (_m != null) UnityEngine.Object.Destroy(_m); if (_o != null) UnityEngine.Object.Destroy(_o); }
    }

    /// <summary>Arka planın üstüne konan saydam resim (profildeki dolap, kaide): bütün 3B nesnelerin arkasında kalır, ışık almaz. Yeri çağıran verir.</summary>
    public sealed class SahneResmi
    {
        readonly GameObject _o; readonly MeshRenderer _r; readonly string _adres; Material _m; Texture2D _t; bool _bitti; public Transform Yer => _o.transform; public bool Hazir => _m != null;
        public SahneResmi(Transform ust, string adres, int sira) { _adres = adres; _o = new GameObject("Resim"); _o.transform.SetParent(ust, false); _o.AddComponent<MeshFilter>().sharedMesh = SahneArkasi.Kare; _r = _o.AddComponent<MeshRenderer>(); _r.shadowCastingMode = ShadowCastingMode.Off; _r.receiveShadows = false; _r.lightProbeUsage = LightProbeUsage.Off; _r.reflectionProbeUsage = ReflectionProbeUsage.Off; _r.enabled = false; _ = Al(sira); }
        async Task Al(int sira)
        {
            var t = await Icerik.Al<Texture2D>(_adres); if (t == null) return; var m = await Icerik.Al<Material>("Malzeme/Lobi_Arka"); if (_bitti || m == null) { Icerik.Birak<Texture2D>(_adres); if (m != null) Icerik.Birak<Material>("Malzeme/Lobi_Arka"); return; }
            _t = t; _m = new Material(m) { hideFlags = HideFlags.DontSave, renderQueue = (int)RenderQueue.Background + sira }; Icerik.Birak<Material>("Malzeme/Lobi_Arka"); _m.SetTexture("_BaseMap", t); _m.SetVector("_Dik", new Vector4(0f, 0f, 1f, 1f)); _m.SetFloat("_Kay", (float)BlendMode.SrcAlpha); _m.SetFloat("_Hed", (float)BlendMode.OneMinusSrcAlpha); Parlaklik(); _r.sharedMaterial = _m; _r.enabled = true;
        }
        public void Parlaklik() { if (_m != null) _m.SetFloat("_Poz", 1.15f * RenkYonetici.Parlaklik); }
        public void Goster(bool v) { if (_o.activeSelf != v) _o.SetActive(v); }
        public void Kapat() { if (_bitti) return; _bitti = true; if (_t != null) Icerik.Birak<Texture2D>(_adres); _t = null; if (_m != null) UnityEngine.Object.Destroy(_m); if (_o != null) UnityEngine.Object.Destroy(_o); }
    }
}
