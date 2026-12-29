using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Savas
{
    /// <summary>Efekt parçasının köşesi (SC_Efekt.hlsl EfGiris).</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct EfektKosesi { public Vector3 k; public Vector2 uv; public Vector4 a, b, c, d; }

    /// <summary>
    /// Tek çizim çağrılı parça kümesi: bütün parçalar bir ağdadır, hareket gölgelendiricidedir. Yalnız değişen dilim ekran kartına gider; parça yokken hiçbir şey çizilmez, atışta bellek ayrılmaz.
    /// </summary>
    public sealed class EfektAgi
    {
        static readonly VertexAttributeDescriptor[] s_D =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord4, VertexAttributeFormat.Float32, 4),
        };
        const MeshUpdateFlags HIZLI = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontResetBoneBounds | MeshUpdateFlags.DontNotifyMeshUsers;
        static readonly int Zaman_ = Shader.PropertyToID("_Zaman");

        public readonly int EnCok; public readonly EfektKosesi[] K; public readonly Material Malzeme; public readonly GameObject Nesne;
        readonly int _kose, _ucgen; readonly Mesh _m; readonly MeshRenderer _r; int _ilk = int.MaxValue, _son = -1, _cizilen = -1;
        public bool Acik { get => _r.enabled; set { if (_r.enabled != value) _r.enabled = value; } }
        public float Zaman { set => Malzeme.SetFloat(Zaman_, value); }

        /// <summary>Tek dörtgenlik parça: köşe −0,5…0,5.</summary>
        public static readonly EfektKosesi[] Dortgen = Kare(0f);
        public static EfektKosesi[] Kare(params float[] kler)
        {
            var o = new EfektKosesi[kler.Length * 4];
            for (int i = 0; i < kler.Length; i++) for (int j = 0; j < 4; j++) { float x = j == 1 || j == 2 ? 1f : 0f, y = j > 1 ? 1f : 0f; o[i * 4 + j] = new EfektKosesi { k = new Vector3(x - .5f, y - .5f, kler[i]), uv = new Vector2(x, y) }; }
            return o;
        }

        /// <summary>sablon: bir parçanın dörtgenleri (4'er köşe). ucgenler verilirse sablon yerine tek seferlik ağdır.</summary>
        public EfektAgi(string ad, Material kaynak, int enCok, EfektKosesi[] sablon, Transform ebeveyn, int[] ucgenler = null)
        {
            EnCok = enCok; _kose = sablon.Length; K = new EfektKosesi[enCok * _kose]; int d = _kose / 4; _ucgen = ucgenler != null ? ucgenler.Length : d * 6;
            for (int i = 0; i < K.Length; i++) K[i] = sablon[i % _kose];
            var U = new ushort[enCok * _ucgen];
            for (int i = 0, n = 0; i < enCok; i++) { int o = i * _kose; if (ucgenler != null) foreach (int u in ucgenler) U[n++] = (ushort)(o + u); else for (int j = 0; j < d; j++, o += 4) { U[n++] = (ushort)o; U[n++] = (ushort)(o + 2); U[n++] = (ushort)(o + 1); U[n++] = (ushort)o; U[n++] = (ushort)(o + 3); U[n++] = (ushort)(o + 2); } }
            _m = new Mesh { name = ad, hideFlags = HideFlags.HideAndDontSave }; _m.MarkDynamic(); _m.SetVertexBufferParams(K.Length, s_D); _m.SetIndexBufferParams(U.Length, IndexFormat.UInt16); _m.SetIndexBufferData(U, 0, 0, U.Length, HIZLI); _m.SetVertexBufferData(K, 0, 0, K.Length, 0, HIZLI);
            Say(enCok);
            Malzeme = new Material(kaynak) { name = ad, hideFlags = HideFlags.HideAndDontSave };
            Nesne = new GameObject(ad); Nesne.transform.SetParent(ebeveyn, false); Nesne.AddComponent<MeshFilter>().sharedMesh = _m; _r = Nesne.AddComponent<MeshRenderer>(); _r.sharedMaterial = Malzeme;
            _r.shadowCastingMode = ShadowCastingMode.Off; _r.receiveShadows = false; _r.lightProbeUsage = LightProbeUsage.Off; _r.reflectionProbeUsage = ReflectionProbeUsage.Off; _r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; _r.enabled = false;
        }

        void Say(int n) { if (n == _cizilen) return; _cizilen = n; _m.subMeshCount = 1; _m.SetSubMesh(0, new SubMeshDescriptor(0, n * _ucgen), HIZLI); _m.bounds = new Bounds(Vector3.zero, Vector3.one * 20000f); }

        public void Yaz(int i, in Vector4 a, in Vector4 b, in Vector4 c, in Vector4 d)
        {
            for (int j = i * _kose, s = j + _kose; j < s; j++) { ref var k = ref K[j]; k.a = a; k.b = b; k.c = c; k.d = d; }
            Degisti(i);
        }
        public void Degisti(int i) { if (i < _ilk) _ilk = i; if (i > _son) _son = i; }
        /// <summary>Parçaların a değerlerini siler (başlangıç anı −99: çizilmez).</summary>
        public void Bosalt() { for (int i = 0; i < K.Length; i++) K[i].a = new Vector4(0, 0, 0, -99f); _ilk = 0; _son = EnCok - 1; }

        /// <summary>Değişen dilimi gönderir. sayi: çizilecek parça (varsayılan hepsi).</summary>
        public void Gonder(int sayi = -1)
        {
            if (_son >= _ilk) { int o = _ilk * _kose, n = (_son - _ilk + 1) * _kose; _m.SetVertexBufferData(K, o, o, n, 0, HIZLI); _ilk = int.MaxValue; _son = -1; }
            Say(sayi < 0 ? EnCok : sayi);
        }

        public void Sil() { Object.Destroy(_m); Object.Destroy(Malzeme); if (Nesne != null) Object.Destroy(Nesne); }
        internal static async Task<Material> MalzemeAl(string ad) { var m = await Icerik.Al<Material>("Efekt/" + ad); if (m == null) Debug.LogError("Efekt malzemesi yok: Efekt/" + ad); return m; }
    }
}
