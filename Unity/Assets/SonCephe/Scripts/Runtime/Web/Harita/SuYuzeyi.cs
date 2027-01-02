using System;
using System.Threading.Tasks;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>Büyük haritanın deniz ve göl yüzü (deniz.js): tek düzlem, araziden çıkarılan derinlik dokusu ve suda hareket edenlerin bıraktığı halkalar. Yalnız ekranda görünürken güncellenir.</summary>
    internal sealed class SuYuzeyi
    {
        const int Iz = 14, Derin = 1024; static readonly int DerinNo = Shader.PropertyToID("_Derin"), IzNo = Shader.PropertyToID("_HaritaIz"), IzN = Shader.PropertyToID("_HaritaIzN"), AltNo = Shader.PropertyToID("_HaritaSuAlt");
        Mesh _ag; Texture2D _derin; readonly Vector4[] _iz = new Vector4[Iz]; int _sira; bool _izVar, _altta, _bitti;
        internal Material M { get; private set; } internal GameObject G { get; private set; }

        /// <param name="yari">Düzlemin yarı kenarı (m).</param>
        internal async Task Kur(AraziVeri a, Transform kok, Material m, float yari)
        {
            for (int i = 0; i < Iz; i++) _iz[i] = new Vector4(0, 0, 9, 0);
            // derinlik dokusu (suVeri.kur): karekökle saklanır, sığ yer ince
            var v = await Task.Run(() => { var b = new byte[Derin * Derin]; double k = a.W / Derin; Parallel.For(0, Derin, j => { for (int i = 0; i < Derin; i++) { double h = -a.Al((i + .5) * k - a.Y, (j + .5) * k - a.Y); b[j * Derin + i] = h <= -1 ? (byte)0 : (byte)Math.Min(255, Math.Round(Math.Sqrt((h + 1) / 15) * 255)); } }); return b; }); if (_bitti) return;
            _derin = new Texture2D(Derin, Derin, TextureFormat.R8, false, true) { name = "su derinliği", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave }; _derin.LoadRawTextureData(v); _derin.Apply(false, true);
            float y = yari; _ag = new Mesh { name = "su", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-y, 0, -y), new Vector3(-y, 0, y), new Vector3(y, 0, y), new Vector3(y, 0, -y) }, normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; _ag.RecalculateBounds(); _ag.UploadMeshData(true);
            M = new Material(m) { name = "su", hideFlags = HideFlags.DontSave }; M.SetTexture(DerinNo, _derin); G = new GameObject("su"); G.transform.SetParent(kok, false); G.AddComponent<MeshFilter>().sharedMesh = _ag; var r = G.AddComponent<MeshRenderer>(); r.sharedMaterial = M; r.shadowCastingMode = ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            var g = G.AddComponent<GorunurlukKapisi>(); g.ad = "su"; g.yuzeyler = new Renderer[] { r }; Shader.SetGlobalVectorArray(IzNo, _iz); Shader.SetGlobalFloat(IzN, 0); Shader.SetGlobalFloat(AltNo, 0);
        }
        /// <summary>Suda hareket edenin bıraktığı halka (web koordinatı).</summary>
        internal void Birak(float x, float z, float guc) { _iz[_sira] = new Vector4(x, z, 0, guc); _sira = (_sira + 1) % Iz; _izVar = true; }
        /// <summary>Su yüzü çizilsin mi.</summary>
        internal void Gor(bool g) { if (G != null && G.activeSelf != g) G.SetActive(g); }
        /// <summary>Kamera su yüzünün altında mı.</summary>
        internal void Altta(bool alt) { if (alt == _altta) return; _altta = alt; Shader.SetGlobalFloat(AltNo, alt ? 1 : 0); }
        internal void Kare()
        {
            if (!_izVar || !GorunurlukKapisi.Acik("su")) return; bool var_ = false; for (int i = 0; i < Iz; i++) if (_iz[i].z < 3) { _iz[i].z += Time.deltaTime; var_ = true; } _izVar = var_; Shader.SetGlobalVectorArray(IzNo, _iz); Shader.SetGlobalFloat(IzN, var_ ? 1 : 0);
        }
        internal void Bosalt()
        {
            _bitti = true; if (G != null) UnityEngine.Object.Destroy(G); if (_ag != null) UnityEngine.Object.Destroy(_ag); if (M != null) UnityEngine.Object.Destroy(M); if (_derin != null) UnityEngine.Object.Destroy(_derin); Shader.SetGlobalFloat(AltNo, 0); Shader.SetGlobalFloat(IzN, 0);
        }
    }
}
