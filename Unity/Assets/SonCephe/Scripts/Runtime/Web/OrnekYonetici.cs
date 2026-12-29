using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web
{
    /// <summary>Bütün OrnekCizici'ler için tek Update: hücreleri kameranın görüş alanına ve uzaklığına göre eler, kalanı instancing ile çizer.</summary>
    [DisallowMultipleComponent]
    public sealed class OrnekYonetici : MonoBehaviour
    {
        static OrnekYonetici _ben;
        static readonly List<OrnekCizici> L = new List<OrnekCizici>();
        static readonly Plane[] P = new Plane[6];

        /// <summary>Uzaklık çarpanı: grafik düzeyi ve dürbün bunu değiştirir.</summary>
        public static float UzaklikCarpani = 1f;
        /// <summary>Son karede çizilen kopya sayısı (ölçüm ekranı için).</summary>
        public static int SonCizilen { get; private set; }

        internal static void Ekle(OrnekCizici c)
        {
            if (!L.Contains(c)) L.Add(c);
            if (_ben != null || !Application.isPlaying) return;
            var g = new GameObject("OrnekYonetici") { hideFlags = HideFlags.DontSave };
            DontDestroyOnLoad(g);
            _ben = g.AddComponent<OrnekYonetici>();
        }

        internal static void Cikar(OrnekCizici c) => L.Remove(c);

        void LateUpdate()
        {
            var k = Camera.main;
            SonCizilen = 0;
            if (k == null) return;
            GeometryUtility.CalculateFrustumPlanes(k, P);
            var kp = k.transform.position;
            // gölge atan hücre görüş alanının biraz dışındayken de çizilir, yoksa gölgesi birden kaybolur
            for (int i = 0; i < L.Count; i++)
            {
                var c = L[i];
                if (c.ag == null || c.malzemeler == null) continue;
                float uz = c.uzak > 0f ? c.uzak * UzaklikCarpani : float.MaxValue, ya = c.yakin * UzaklikCarpani;
                bool golge = c.golge != ShadowCastingMode.Off;
                for (int h = 0; h < c.hucreler.Count; h++)
                {
                    var q = c.hucreler[h];
                    float d = Mathf.Sqrt(q.b.SqrDistance(kp));
                    if (d > uz || (ya > 0f && Vector3.Distance(q.b.ClosestPoint(kp), kp) + q.b.size.magnitude < ya)) continue;
                    bool gor = GeometryUtility.TestPlanesAABB(P, q.b);
                    if (!gor && !(golge && d < 30f)) continue;
                    SonCizilen += q.m.Length;
                    for (int s = 0; s < c.ag.subMeshCount && s < c.malzemeler.Length; s++)
                    {
                        if (c.malzemeler[s] == null) continue;
                        var rp = new RenderParams(c.malzemeler[s])
                        {
                            worldBounds = q.b, matProps = q.renk, layer = c.gameObject.layer, receiveShadows = true,
                            shadowCastingMode = !gor ? ShadowCastingMode.ShadowsOnly : d < 60f ? c.golge : ShadowCastingMode.Off,
                        };
                        Graphics.RenderMeshInstanced(rp, c.ag, s, q.m);
                    }
                }
            }
        }
    }
}
