using System;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Bıçak vuruşlarının üçüncü şahıstaki yolu (web/bicakvur.js UD ve tppPoz, kavrama.js bicakSavur): sağdan savuruş, soldan savuruş, ağır saplama. Üçünün klibi ortaktır (Knife_Attack);
    /// bıçağın omza göre yeri, yönü ve gövdenin dönüşü buradan gelir, sağ kol iki kemikli çözümle bıçağı izler.
    /// </summary>
    public static class BicakYolu
    {
        public const string Klip = "Knife_Attack";
        /// <summary>Ağdaki ve tablodaki vuruş adı: 1 sağdan, 2 soldan, 3 saplama; 0: bıçak vuruşu değil.</summary>
        public static int No(string ad) => ad == "Knife_Attack" ? 1 : ad == "Knife_Slash_L" ? 2 : ad == "Knife_Stab" ? 3 : 0;

        // [evre, x sol, y yukarı, z ileri (m), eğim, dönüş, yatış, gövde dönüşü (rad)]
        static readonly double[][][] UD =
        {
            new[] { U(0), new[] { .17, -.26, .06, .02, -.7, -1.0, -.8, -.55 }, new[] { .26, -.20, .05, .26, -.2, -.5, -1.2, -.30 }, new[] { .34, .10, -.04, .50, 0, .5, -1.45, .22 }, new[] { .44, .36, -.14, .34, .15, 1.4, -1.5, .55 }, new[] { .60, .36, -.24, .22, .2, 1.6, -1.2, .50 }, U(1) },
            new[] { U(0), new[] { .17, .34, .00, .22, -.3, 1.7, 1.1, .50 }, new[] { .26, .28, .01, .36, -.2, 1.1, 1.4, .30 }, new[] { .34, .02, -.03, .52, 0, .1, 1.5, -.15 }, new[] { .44, -.24, -.10, .38, .1, -.9, 1.5, -.48 }, new[] { .60, -.27, -.20, .24, .1, -1.0, 1.1, -.42 }, U(1) },
            new[] { U(0), new[] { .18, -.16, -.10, -.08, -.2, 0, -.4, -.60 }, new[] { .29, -.17, -.08, -.12, -.2, 0, -.5, -.68 }, new[] { .37, .10, -.02, .54, 0, .05, -.2, .35 }, new[] { .44, .12, -.03, .57, 0, .05, -.1, .42 }, new[] { .58, .11, -.05, .52, 0, .1, -.1, .36 }, U(1) }
        };
        static double[] U(double t) => new[] { t, .02, -.30, .30, -.35, .35, 0, 0 };
        static readonly double[] s_R = new double[7];

        // Catmull-Rom, teğet zamana göre: duruşlarda yumuşak, vuruşta hızlı
        static void Ornek(double[][] A, double t)
        {
            int i = 0, n = A.Length; while (i < n - 2 && t > A[i + 1][0]) i++; double[] a = A[i], b = A[i + 1], p = i > 0 ? A[i - 1] : a, q = i + 2 < n ? A[i + 2] : b; double h = b[0] - a[0], u = HM.Kis((t - a[0]) / h, 0, 1), u2 = u * u, u3 = u2 * u;
            for (int j = 1; j < 8; j++) { double m0 = i > 0 ? (b[j] - p[j]) / (b[0] - p[0]) * h : 0, m1 = i < n - 2 ? (q[j] - a[j]) / (q[0] - a[0]) * h : 0; s_R[j - 1] = (2 * u3 - 3 * u2 + 1) * a[j] + (u3 - 2 * u2 + u) * m0 + (-2 * u3 + 3 * u2) * b[j] + (u3 - u2) * m1; }
        }

        /// <summary>t evresinde bıçağın omza göre yeri (gövde ekseni: +X sağ, +Z ileri; kol .54 m'ye göre ölçeklenir) ve dönüşü, gövdenin sağa dönüşü (rad) ve ağırlık. ters: karambit (ters tutuş).</summary>
        public static void Poz(int no, float t, bool ters, float kol, out Vector3 yer, out Quaternion don, out float govde, out float agirlik)
        {
            Ornek(UD[Math.Min(Math.Max(no, 1), 3) - 1], t); float s = kol / .54f; yer = new Vector3((float)-s_R[0], (float)s_R[1], (float)s_R[2]) * s;
            don = D(-s_R[4], Vector3.up) * D(s_R[3] - (ters ? 1.35 : 0), Vector3.right) * D(-s_R[5] * (ters ? .5 : 1), Vector3.forward); govde = (float)-s_R[6]; agirlik = (float)(HM.Yum(0, .10, t) * (1 - HM.Yum(.80, 1, t)));
        }
        static Quaternion D(double rad, Vector3 e) => Quaternion.AngleAxis((float)(rad * 57.29577951308232), e);

        /// <summary>Bıçaktan bileğe: bıçağın dünya yeri bilinirken sağ elin yeri ve dönüşü.</summary>
        public static void El(ElTutus t, Vector3 yer, Quaternion don, out Vector3 el, out Quaternion elDon) { el = yer + don * t.yer; elDon = don * t.donus; }
    }
}
