using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Birinci şahıs elindeki eşyanın kayıtlı yolları (Veri/goz_silahi.json; web/bicakvur.js DUZ-TERS, game.js VM_YOL, aliIncele.js inceEgri). Dönen konum ve dönüşler Unity kamera uzayındadır (+Z ileri).
    /// </summary>
    public static class GozVeri
    {
        static readonly Dictionary<string, float[][]> s_Duz = new Dictionary<string, float[][]>(), s_Ters = new Dictionary<string, float[][]>(); static float[] s_D0, s_T0; static float[][] s_Bomba; static Quaternion[] s_Q; static Vector3[] s_P; static Task s_Is;
        public static bool Hazir { get; private set; }
        /// <summary>İncelemenin kaydı kaç saniyelik.</summary>
        public static float InceSure { get; private set; } = 3.2f;
        /// <summary>Yumrukta başın kamera uzayındaki yeri.</summary>
        public static Vector3 YumrukBas { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc() { string t = await WebTablo.Metin("Veri/goz_silahi"); if (t != null) Kur(t); else s_Is = null; }
        static float[][] Yol(object o) { var l = SCJson.L(o); var r = new float[l.Count][]; for (int i = 0; i < r.Length; i++) r[i] = WebTablo.Sayilar(l[i]); return r; }
        public static void Kur(string json)
        {
            var j = WebTablo.Coz(json); var b = WebTablo.Alt(j, "bicak"); s_Duz.Clear(); s_Ters.Clear(); foreach (var kv in WebTablo.Alt(b, "duz")) s_Duz[kv.Key] = Yol(kv.Value); foreach (var kv in WebTablo.Alt(b, "ters")) s_Ters[kv.Key] = Yol(kv.Value);
            var d = WebTablo.Alt(j, "bekle"); s_D0 = WebTablo.Sayilar(SCJson.Get(d, "duz")); s_T0 = WebTablo.Sayilar(SCJson.Get(d, "ters")); s_Bomba = Yol(SCJson.Get(j, "bomba")); var y = WebTablo.Alt(j, "yumruk"); YumrukBas = Yer(WebTablo.F(y, "x"), WebTablo.F(y, "y"), WebTablo.F(y, "z"));
            // kayıt kök uzayında (+Z ileri): web kamera uzayına (−x, y, −z), oradan Unity kamera uzayına (x, y, −z) → toplam (−x, y, z)
            var n = WebTablo.Alt(j, "ince"); InceSure = WebTablo.F(n, "sure", 3.2f); var q = SCJson.L(SCJson.Get(n, "q")); s_Q = new Quaternion[q.Count]; for (int i = 0; i < s_Q.Length; i++) { var a = WebTablo.Sayilar(q[i]); s_Q[i] = new Quaternion(a[0], -a[1], -a[2], a[3]); }
            var p = SCJson.L(SCJson.Get(n, "p")); s_P = new Vector3[p.Count]; for (int i = 0; i < s_P.Length; i++) { var a = WebTablo.Sayilar(p[i]); s_P[i] = new Vector3(-a[0], a[1], a[2]); } Hazir = s_D0.Length == 6 && s_Q.Length > 1;
        }

        /// <summary>Web kamera uzayındaki nokta (−Z ileri) → Unity kamera uzayı.</summary>
        public static Vector3 Yer(float x, float y, float z) => new Vector3(x, y, -z);
        /// <summary>Web kamera uzayındaki YXZ açıları (radyan) → Unity.</summary>
        public static Quaternion Don(float x, float y, float z) => Quaternion.Euler(-x * Mathf.Rad2Deg, -y * Mathf.Rad2Deg, z * Mathf.Rad2Deg);
        /// <summary>Eldeki eşyanın dönüşü: web'de (eğim, π + dönüş, yatış).</summary>
        public static Quaternion EsyaDon(float egim, float yon, float yatis) => Quaternion.Euler(egim * Mathf.Rad2Deg, -yon * Mathf.Rad2Deg, -yatis * Mathf.Rad2Deg);

        // Catmull-Rom (zamana göre teğet): duruşlarda yumuşak, vuruşta hızlı
        static void Ornek(float[][] A, float t, float[] o)
        {
            int i = 0, n = A.Length; while (i < n - 2 && t > A[i + 1][0]) i++; float[] a = A[i], b = A[i + 1], p = i > 0 ? A[i - 1] : a, q = i + 2 < n ? A[i + 2] : b; float h = b[0] - a[0], u = Mathf.Clamp01((t - a[0]) / h), u2 = u * u, u3 = u2 * u;
            for (int j = 1; j < 7; j++) { float m0 = i > 0 ? (b[j] - p[j]) / (b[0] - p[0]) * h : 0f, m1 = i < n - 2 ? (q[j] - a[j]) / (q[0] - a[0]) * h : 0f; o[j - 1] = (2f * u3 - 3f * u2 + 1f) * a[j] + (u3 - 2f * u2 + u) * m0 + (-2f * u3 + 3f * u2) * b[j] + (u3 - u2) * m1; }
        }
        static readonly float[] P = new float[6];

        /// <summary>Bıçağın kamera uzayındaki yeri. su: sag, sol, agir, cek, bak ya da null (bekleme) · yur, kos: 0–1 · faz: adım evresi · an: sn.</summary>
        public static void Bicak(bool ters, string su, float t, float yur, float kos, float faz, float an, out Vector3 yer, out Quaternion don)
        {
            if (su != null && (ters ? s_Ters : s_Duz).TryGetValue(su, out var y)) Ornek(y, t, P); else { var b = ters ? s_T0 : s_D0; for (int i = 0; i < 6; i++) P[i] = b[i]; }
            float w = su != null && su != "bak" ? .25f : 1f; P[0] += (Mathf.Sin(an * 1.1f) * .0016f + Mathf.Sin(faz) * (.006f * yur + .016f * kos)) * w; P[1] += (Mathf.Sin(an * 1.7f) * .0022f - Mathf.Abs(Mathf.Cos(faz)) * (.007f * yur + .018f * kos) - .03f * kos) * w;
            P[3] += (Mathf.Sin(an * 1.3f + 1f) * .01f + Mathf.Sin(faz * 2f) * .03f * kos + .22f * kos) * w; P[5] += Mathf.Sin(faz) * .05f * (yur + kos) * w; yer = Yer(P[0], P[1], P[2]); don = EsyaDon(P[3], P[4], P[5]);
        }

        static float Yum(float a, float b, float x) => DolumEgrisi.Yum(a, b, x);
        /// <summary>
        /// Çekerken ve incelerken bıçağın elin içindeki hareketi: karambit halkada döner, kelebeğin kolları açılıp kapanır. Dönen: parmakların açılması (0–1). kol: iki kolun X dönüşü (derece).
        /// </summary>
        public static float Oyna(string tur, string su, float t, ref Vector3 yer, ref Quaternion don, out float kol)
        {
            kol = 0f; float ac = 0f; bool bak = su == "bak", cek = su == "cek"; if (!bak && !cek) return 0f;
            void Cevir(Vector3 m, float a, ref Vector3 p, ref Quaternion q) { var r = Quaternion.Euler(a * Mathf.Rad2Deg, 0f, 0f); p += q * (m - r * m); q *= r; }
            if (tur == "karambit")
            {
                float a = bak ? Mathf.PI * 2f * (3f * Yum(.2f, .6f, t) + Yum(.8f, .93f, t)) : -Mathf.PI * 2f * (1f - Yum(.05f, .62f, t)); ac = bak ? Yum(.15f, .21f, t) * (1f - Yum(.6f, .67f, t)) + Yum(.77f, .81f, t) * (1f - Yum(.93f, .97f, t)) : 1f - Yum(.55f, .72f, t); if (a != 0f) Cevir(new Vector3(0f, .018f, .0705f), a, ref yer, ref don);
            }
            else if (tur == "kelebek")
            {
                float x0 = bak ? .16f : -.2f, x1 = bak ? .34f : -.1f, x2 = bak ? .42f : .1f, x3 = bak ? .6f : .62f, r = bak ? 1.5f * Mathf.Sin(Mathf.PI * Yum(.18f, .58f, t)) + .5f * Mathf.Sin(Mathf.PI * Yum(.3f, .46f, t)) : 0f;
                kol = -180f * Yum(x0, x1, t) * (1f - Yum(x2, x3, t)); ac = Yum(x0, x0 + .05f, t) * (1f - Yum(x3 - .02f, x3 + .06f, t)) * .75f; if (r != 0f) Cevir(new Vector3(0f, .0094f, .02f), r, ref yer, ref don);
            }
            return ac;
        }

        /// <summary>El bombasının yolu; u: 0,2 elde bekler, 0,45 kol geride, sonra atış.</summary>
        public static void Bomba(float u, out Vector3 yer, out Quaternion don)
        {
            int i = 0; while (i < s_Bomba.Length - 2 && u > s_Bomba[i + 1][0]) i++; float[] a = s_Bomba[i], b = s_Bomba[i + 1]; float k = Mathf.Clamp01((u - a[0]) / (b[0] - a[0])); k = k * k * (3f - 2f * k); float L(int j) => a[j] + (b[j] - a[j]) * k;
            yer = Yer(L(1), L(2), L(3)); don = EsyaDon(L(4), L(5), L(6));
        }

        /// <summary>Silah inceleme: pay (0–1) kadar dönüş ve kayma; mil çevresinde uygulanır.</summary>
        public static void Incele(float t, float pay, Vector3 mil, ref Vector3 yer, ref Quaternion don)
        {
            float u = t / InceSure, x = Mathf.Clamp(u, 0f, .9999f) * (s_Q.Length - 1), k = Yum(0f, 1f, pay), yan = Yum(.4f, .58f, u); int i = (int)x; float f = x - i; var q = Quaternion.Slerp(s_Q[i], s_Q[i + 1], f); var p = Vector3.Lerp(s_P[i], s_P[i + 1], f);
            q = Quaternion.Slerp(Quaternion.identity, Don(.3f + .05f * yan, .62f - 1.05f * yan, .42f - .95f * yan) * q, k); var b = yer + don * mil; don = q * don; yer = b - don * mil; yer += new Vector3((-.045f + p.x * .3f) * k, (.045f + p.y * .3f) * k, (.055f + Mathf.Clamp(p.z, -.1f, .1f) * .3f) * k);
        }
    }
}
