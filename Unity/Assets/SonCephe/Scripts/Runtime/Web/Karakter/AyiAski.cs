using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>
    /// Ayı çantasının iki kolçağı: düz kolçak ağı (Aksesuar/canta_aski) karakterin ya da kıyafetin omuz çizgisine bükülür (rpesya.js › askiGeo).
    /// Hesap web ekseninde yapılır; motor nesnesi kullanmaz.
    /// </summary>
    public static class AyiAski
    {
        /// <summary>three.js CatmullRomCurve3(L, false, 'centripetal').getPoints(n).</summary>
        public static Vector3[] Egri(List<Vector3> L, int n)
        {
            var o = new Vector3[n + 1]; int l = L.Count;
            for (int i = 0; i <= n; i++)
            {
                float p = (l - 1) * ((float)i / n); int ip = Mathf.FloorToInt(p); float w = p - ip;
                if (w == 0f && ip == l - 1) { ip = l - 2; w = 1f; }
                var p1 = L[ip % l]; var p2 = L[(ip + 1) % l];
                var p0 = ip > 0 ? L[(ip - 1) % l] : L[0] * 2f - L[1]; var p3 = ip + 2 < l ? L[(ip + 2) % l] : L[l - 1] * 2f - L[l - 2];
                float d0 = Mathf.Pow((p1 - p0).sqrMagnitude, .25f), d1 = Mathf.Pow((p2 - p1).sqrMagnitude, .25f), d2 = Mathf.Pow((p3 - p2).sqrMagnitude, .25f);
                if (d1 < 1e-4f) d1 = 1f; if (d0 < 1e-4f) d0 = d1; if (d2 < 1e-4f) d2 = d1;
                var t1 = ((p1 - p0) / d0 - (p2 - p0) / (d0 + d1) + (p2 - p1) / d1) * d1; var t2 = ((p2 - p1) / d1 - (p3 - p1) / (d1 + d2) + (p3 - p2) / d2) * d1;
                o[i] = p1 + t1 * w + (p1 * -3f + p2 * 3f - t1 * 2f - t2) * (w * w) + (p1 * 2f - p2 * 2f + t1 + t2) * (w * w * w);
            }
            return o;
        }

        sealed class Yol
        {
            readonly Vector3[] P, N; readonly float[] L; public readonly float top;
            public Yol(Vector3[] p, Vector3[] n) { P = p; N = n; L = new float[p.Length]; for (int i = 1; i < p.Length; i++) L[i] = L[i - 1] + (p[i] - p[i - 1]).magnitude; top = L[p.Length - 1]; }
            public void Al(float s, out Vector3 c, out Vector3 t, out Vector3 d)
            {
                int n = P.Length, i = 1; while (i < n - 1 && L[i] < s) i++;
                float f = Mathf.Min(1.2f, Mathf.Max(-.2f, (s - L[i - 1]) / Mathf.Max(1e-5f, L[i] - L[i - 1])));
                c = P[i - 1] + (P[i] - P[i - 1]) * f; t = Bir(P[Mathf.Min(n - 1, i + 1)] - P[Mathf.Max(0, i - 2)]);
                d = N[i - 1] + (N[i] - N[i - 1]) * Mathf.Min(1f, Mathf.Max(0f, f)); d = Bir(d - t * Vector3.Dot(d, t));
            }
        }
        static Vector3 Bir(Vector3 v) { float m = v.magnitude; return m > 0f ? v / m : v; }

        /// <param name="p0">Düz kolçağın köşeleri (web ekseni)</param>
        /// <param name="ol">Çanta boyu (kiyafet.json › ayi.ol)</param>
        /// <returns>İki kolçak art arda: 2 × p0.Length köşe (web ekseni)</returns>
        public static void Kur(KarakterKatalog.Aski O, float ol, bool kostum, Vector3[] p0, Vector3[] n0, out Vector3[] P, out Vector3[] N)
        {
            int n = p0.Length; P = new Vector3[n * 2]; N = new Vector3[n * 2]; const float YL = .40f, YK = .46f;
            float ce = Mathf.Cos(-O.e), se = Mathf.Sin(-O.e), geri = O.b + .006f, en = .86f + .14f * (ol - .8f) / .2f;
            Vector3 Nok(float x, float y, float z) => new Vector3(x, y * ce - z * se, y * se + z * ce - geri);
            for (int s0 = 0; s0 < O.y.Length; s0++)
            {
                float s = s0 > 0 ? 1f : -1f; var omz = new List<Vector3> { Nok(s * .062f, .11f * ol, -.002f) }; var yan = new List<Vector3>();
                foreach (var q in O.y[s0]) (q.w != 0f ? yan : omz).Add(new Vector3(q.x, q.y, q.z));
                var Q = Egri(omz, 40); var W = new Vector3[Q.Length]; for (int i = 0; i < Q.Length; i++) W[i] = i < 4 ? new Vector3(0f, .75f, -.65f) : Bir(new Vector3(Q[i].x * .25f, Q[i].y, Q[i].z - .01f));
                var son = Q[Q.Length - 1]; var alt = new List<Vector3> { Q[Q.Length - 2], son }; alt.AddRange(yan); alt.Add(Nok(s * .085f, -.150f * ol, -.010f));
                var R0 = Egri(alt, 44); int j = 0; while (j < R0.Length && (R0[j] - son).magnitude >= 1e-4f) j++; if (j == R0.Length) j = 0;
                var R = new Vector3[R0.Length - j]; System.Array.Copy(R0, j, R, 0, R.Length);
                var RW = new Vector3[R.Length]; for (int i = 0; i < R.Length; i++) RW[i] = Bir(new Vector3(R[i].x, i < 3 ? R[i].y * .4f : 0f, R[i].z * (i > R.Length - 9 ? .2f : 1f)));
                RW[0] = W[W.Length - 1];
                var A = new Yol(Q, W); var B = new Yol(R, RW);
                for (int i = 0; i < n; i++)
                {
                    float y0 = p0[i].y; Vector3 c, t, d; if (y0 <= YL) A.Al(y0 / YL * A.top, out c, out t, out d); else B.Al((y0 - YL) / YK * B.top, out c, out t, out d);
                    var y = Bir(Vector3.Cross(t, d)); int k = s0 * n + i;
                    P[k] = c + y * (p0[i].x * en) + d * (p0[i].z + (kostum ? .014f : .005f)); N[k] = Bir(y * n0[i].x + t * n0[i].y + d * n0[i].z);
                }
            }
        }

        // ---- ağ önbelleği: çanta × karakter × kıyafet; son kullanan bırakınca silinir
        sealed class Kayit { public Mesh[] m; public int sayi; }
        static readonly Dictionary<string, Kayit> K = new Dictionary<string, Kayit>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() => K.Clear();

        public static Mesh[] Al(string anahtar, KarakterKatalog.Aski O, float ol, bool kostum, KarakterAg kaynak)
        {
            if (!K.TryGetValue(anahtar, out var k))
            {
                K[anahtar] = k = new Kayit { m = new Mesh[kaynak.lod.Length] };
                for (int i = 0; i < k.m.Length; i++) k.m[i] = Buk(O, ol, kostum, kaynak.lod[i], anahtar + "_" + i);
            }
            k.sayi++; return k.m;
        }

        public static void Birak(string anahtar)
        {
            if (anahtar == null || !K.TryGetValue(anahtar, out var k) || --k.sayi > 0) return;
            K.Remove(anahtar); foreach (var m in k.m) Object.Destroy(m);
        }

        static Mesh Buk(KarakterKatalog.Aski O, float ol, bool kostum, Mesh a, string ad)
        {
            var p = a.vertices; var n = a.normals; int s = p.Length; for (int i = 0; i < s; i++) { p[i] = WebKoordinat.Nokta(p[i]); n[i] = WebKoordinat.Nokta(n[i]); }
            Kur(O, ol, kostum, p, n, out var P, out var N); for (int i = 0; i < P.Length; i++) { P[i] = WebKoordinat.Nokta(P[i]); N[i] = WebKoordinat.Nokta(N[i]); }
            var m = new Mesh { name = ad, vertices = P, normals = N }; var c = a.colors; if (c.Length == s) m.colors = Cift(c);
            var u = new List<Vector4>(s); for (int k = 0; k < 3; k++) { u.Clear(); a.GetUVs(k, u); if (u.Count != s) continue; var q = Cift(u.ToArray()); if (k == 1) for (int i = 0; i < q.Length; i++) { var w = WebKoordinat.Nokta(P[i]); q[i] = new Vector4(w.x, w.y, w.z, 0f); } m.SetUVs(k, q); }
            var ix = a.triangles; var I = new int[ix.Length * 2]; for (int i = 0; i < ix.Length; i++) { I[i] = ix[i]; I[ix.Length + i] = ix[i] + s; }
            m.triangles = I; m.RecalculateBounds(); m.UploadMeshData(true); return m;
        }
        static T[] Cift<T>(T[] a) { var o = new T[a.Length * 2]; a.CopyTo(o, 0); a.CopyTo(o, a.Length); return o; }
    }
}
