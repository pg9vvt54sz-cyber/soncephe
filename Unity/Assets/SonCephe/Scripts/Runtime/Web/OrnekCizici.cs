using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web
{
    /// <summary>
    /// Aynı ağın çok sayıda kopyası (ağaç, taş, kum torbası, direk…): kopya başına GameObject açmadan, hücre hücre GPU instancing ile çizer.
    /// Veri içe aktarmada yazılır. Hücreler görüş alanına ve uzaklığa göre elenir; elemeyi ve çizimi OrnekYonetici tek yerden yapar.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OrnekCizici : MonoBehaviour
    {
        public const int EnCok = 511;   // UNITY_INSTANCED_ARRAY_SIZE sınırının altında (matris + ters matris)

        public Mesh ag;
        public Material[] malzemeler;
        public Vector3[] yerler;
        public Quaternion[] donusler;
        public Vector3[] olcekler;
        public Color32[] renkler;
        public ShadowCastingMode golge = ShadowCastingMode.Off;
        [Tooltip("Hücre kenarı (m)")] public float hucre = 64f;
        [Tooltip("Çizilen en uzak nokta (m); 0: sınırsız")] public float uzak;
        [Tooltip("Bundan yakında çizilmez (uzak LOD kopyası için)")] public float yakin;

        internal sealed class Hucre
        {
            public Bounds b;
            public Matrix4x4[] m;
            public MaterialPropertyBlock renk;
        }

        internal readonly List<Hucre> hucreler = new List<Hucre>();
        static readonly int RenkNo = Shader.PropertyToID("_OrnekRenk");
        bool _hazir;

        void OnEnable()
        {
            if (!_hazir) Kur();
            OrnekYonetici.Ekle(this);
        }

        void OnDisable() => OrnekYonetici.Cikar(this);

        /// <summary>Kopyaları değiştirir (harita akışı çalışırken kurarken kullanır).</summary>
        public void Ayarla(Mesh a, Material[] m, Vector3[] y, Quaternion[] d, Vector3[] o, Color32[] r)
        {
            ag = a; malzemeler = m; yerler = y; donusler = d; olcekler = o; renkler = r;
            Kur();
        }

        public void Kur()
        {
            _hazir = true;
            hucreler.Clear();
            if (ag == null || yerler == null || yerler.Length == 0) return;
            var kok = transform.localToWorldMatrix;
            var g = new Dictionary<Vector3Int, List<int>>();
            float h = Mathf.Max(1f, hucre);
            for (int i = 0; i < yerler.Length; i++)
            {
                var p = kok.MultiplyPoint3x4(yerler[i]);
                var k = new Vector3Int(Mathf.FloorToInt(p.x / h), 0, Mathf.FloorToInt(p.z / h));
                if (!g.TryGetValue(k, out var l)) g[k] = l = new List<int>();
                l.Add(i);
            }
            var ab = ag.bounds;
            foreach (var l in g.Values)
                for (int s = 0; s < l.Count; s += EnCok)
                {
                    int n = Mathf.Min(EnCok, l.Count - s);
                    var c = new Hucre { m = new Matrix4x4[n] };
                    Vector4[] rk = renkler != null && renkler.Length == yerler.Length ? new Vector4[n] : null;
                    for (int j = 0; j < n; j++)
                    {
                        int i = l[s + j];
                        var m = kok * Matrix4x4.TRS(yerler[i], donusler[i], olcekler[i]);
                        c.m[j] = m;
                        var b = Sinir(m, ab);
                        if (j == 0) c.b = b; else c.b.Encapsulate(b);
                        if (rk != null) rk[j] = ((Color)renkler[i]).linear;
                    }
                    if (rk != null) { c.renk = new MaterialPropertyBlock(); c.renk.SetVectorArray(RenkNo, rk); }
                    hucreler.Add(c);
                }
        }

        static Bounds Sinir(Matrix4x4 m, Bounds b)
        {
            var c = m.MultiplyPoint3x4(b.center);
            var e = b.extents;
            var u = new Vector3(
                Mathf.Abs(m.m00) * e.x + Mathf.Abs(m.m01) * e.y + Mathf.Abs(m.m02) * e.z,
                Mathf.Abs(m.m10) * e.x + Mathf.Abs(m.m11) * e.y + Mathf.Abs(m.m12) * e.z,
                Mathf.Abs(m.m20) * e.x + Mathf.Abs(m.m21) * e.y + Mathf.Abs(m.m22) * e.z);
            return new Bounds(c, u * 2f);
        }
    }
}
