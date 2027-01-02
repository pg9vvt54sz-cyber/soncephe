using System;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Kapılı araca binme ve inme (görsel 16 ve 17; web: kapibinis.js aynı sayılarla). Yer: aracın kasasında, metre, x dışarı doğru (kapının yanı +), y yukarı, z ileri.
    /// A: arabaya yakın taraf (sol kapıda sağ el ve ayak), B: dışarıda kalan taraf.
    /// </summary>
    public static class KapiBinis
    {
        /// <summary>Kapının ve koltuğun ölçüsü: hx aracın yarı eni, mx/mz menteşe, za arka kenar, ya eşik, bel cam altı, kx/ky/kz oturanın kalçası, boy insanın büyütmesi (1,80 m'ye göre).</summary>
        public struct Olcu { public float hx, mx, mz, za, ya, bel, kx, ky, kz, boy; }
        public const int KalcaX = 0, KalcaY = 1, KalcaZ = 2, Yon = 3, Egim = 4, Bas = 5, AyakA = 6, AyakB = 10, ElA = 14, ElB = 17, Kapi = 20, Otur = 21, Kanal = 22;
        public const float BinSn = 1.15f, InSn = 1.05f, Ac = 1.15f, Bilek = .10f, KolUzak = .19f, Geri = .10f;
        // ElA/ElB: kapı, diz, sarkık; kalanı oturuştaki yeri (direksiyon)

        /// <summary>Binme: kapıyı açar, ilk adım, oturur ve kapıyı çeker, direksiyon başı.</summary>
        public static float[][] Bin(in Olcu o)
        {
            float b = Mathf.Max(1f, o.boy), bl = Bilek * b, zk = o.za + KolUzak, s = Mathf.Min(o.ya + .03f, .62f) + bl, z1 = Mathf.Clamp(zk + .10f, o.kz - .55f, o.kz + .05f), yk = Mathf.Max(0f, o.ya - .62f), e = o.hx;
            float kx = Mathf.Lerp(o.kx, e, .60f), ic = o.kx - .04f, zi = o.kz + .50f;
            return new[]
            {
                new[] { 0f,   e + .46f, .94f * b, zk - .36f, .42f, .10f, .15f,   e + .34f, bl, zk - .10f, 1f,   e + .56f, bl, zk - .62f, 1f,   1f, 0f, 0f,   0f, 0f, 1f,   0f, 0f },
                new[] { .15f, e + .45f, .94f * b, zk - .36f, .42f, .14f, .15f,   e + .34f, bl, zk - .10f, 1f,   e + .56f, bl, zk - .62f, 1f,   1f, 0f, 0f,   0f, 0f, 1f,   .22f, 0f },
                new[] { .29f, e + .38f, .95f * b, zk - .22f, .32f, .46f, .10f,   e + .28f, bl + .32f, zk + .06f, 1f,   e + .46f, bl, zk - .22f, 1f,   .10f, 0f, .90f,   0f, 0f, 1f,   .92f, 0f },
                new[] { .45f, e + .18f, .95f * b + yk * .35f, z1, .26f, 1.08f, .05f,   e - .16f, s, z1 + .40f, 1f,   e + .34f, bl, z1 - .06f, 1f,   0f, 0f, .35f,   0f, 0f, 1f,   Ac, .15f },
                new[] { .66f, kx, o.ky + .13f, o.kz, -.50f, .34f, -.20f,   ic, s, zi, 1f,   e + .16f, bl, o.kz + .22f, 1f,   0f, 0f, 0f,   .7f, 0f, 0f,   .86f, .8f },
                new[] { .75f, Mathf.Lerp(kx, o.kx, .5f), o.ky + .09f, o.kz, -.34f, .24f, -.16f,   ic, s, zi, 1f,   e + .06f, Mathf.Max(bl + .14f, s - .10f), o.kz + .32f, 1f,   0f, 0f, 0f,   1f, 0f, 0f,   .62f, .95f },
                new[] { .84f, o.kx + .03f, o.ky, o.kz, -.12f, .10f, -.10f,   ic, s, zi, .7f,   e - .24f, s + .10f, o.kz + .50f, .6f,   0f, 0f, 0f,   .25f, 0f, 0f,   .28f, 1f },
                new[] { 1f,   o.kx, o.ky, o.kz, 0f, 0f, 0f,   o.kx, s, o.kz + .55f, 0f,   e - .28f, s, o.kz + .50f, 0f,   0f, 0f, 0f,   0f, 0f, 0f,   0f, 1f },
            };
        }
        /// <summary>İnme: kapıyı aralar, yere basar, doğrulur; son pozdan yürüyüşe geçer.</summary>
        public static float[][] In(in Olcu o)
        {
            float b = Mathf.Max(1f, o.boy), bl = Bilek * b, s = Mathf.Min(o.ya + .03f, .62f) + bl, e = o.hx, z = Mathf.Max(o.kz, o.za + .18f), ust = Mathf.Max(0f, o.ky - 1f), zs = o.za - Geri;
            return new[]
            {
                new[] { 0f,   o.kx, o.ky, o.kz, 0f, 0f, 0f,   e - .24f, s, z + .45f, 0f,   e - .2f, s, z + .45f, 0f,   0f, 0f, 0f,   0f, 0f, 0f,   0f, 1f },
                new[] { .16f, o.kx, o.ky, o.kz, -.16f, .06f, -.55f,   e - .24f, s, z + .45f, 0f,   e - .2f, s, z + .40f, .2f,   0f, 0f, 0f,   .55f, 0f, 0f,   .36f, 1f },
                new[] { .29f, Mathf.Lerp(o.kx, e, .34f), o.ky + .10f, Mathf.Lerp(o.kz, z, .3f), -.46f, .18f, -.45f,   e - .24f, s, z + .45f, .4f,   e + .06f, s + .04f, z + .26f, 1f,   .35f, 0f, 0f,   .5f, .3f, 0f,   .86f, .7f },
                new[] { .42f, Mathf.Lerp(o.kx, e, .60f), o.ky + .14f, Mathf.Lerp(o.kz, z, .5f), -.80f, .34f, -.30f,   e - .20f, s, z + .46f, 1f,   e + .30f, bl, z + .02f, 1f,   1f, 0f, 0f,   0f, 1f, 0f,   Ac, .3f },
                new[] { .66f, e + .20f, .82f * b + ust * .2f, z, -1.15f, .74f, -.15f,   e + .38f, bl, z + .22f, 1f,   e + .42f, bl, z - .20f, 1f,   .9f, 0f, .1f,   0f, 1f, 0f,   Ac, 0f },
                new[] { .84f, e + .44f, .92f * b, Mathf.Lerp(z, zs, .8f), -1.0f, .28f, -.05f,   e + .46f, bl, Mathf.Lerp(z, zs, .6f) + .16f, 1f,   e + .62f, bl, zs - .14f, 1f,   .1f, 0f, .9f,   0f, .1f, .9f,   .66f, 0f },
                new[] { 1f,   e + .60f, .94f * b, zs, -.9f, .08f, 0f,   e + .60f, bl, zs + .12f, 1f,   e + .66f, bl, zs - .12f, 1f,   0f, 0f, 1f,   0f, 0f, 1f,   0f, 0f },
            };
        }
        /// <summary>Anahtarların arası: duraksamayan, aşmayan üçüncü derece eğri.</summary>
        public static void Ornek(float[][] K, float t, float[] c)
        {
            int n = K.Length, i = 0; while (i < n - 2 && t > K[i + 1][0]) i++; float a = K[i][0], b = K[i + 1][0], h = b - a, u = Mathf.Clamp01((t - a) / h), u2 = u * u, u3 = u2 * u;
            for (int k = 0; k < Kanal; k++)
            {
                float p = K[i][k + 1], q = K[i + 1][k + 1], d = (q - p) / h, m0 = i > 0 ? Egri((p - K[i - 1][k + 1]) / (a - K[i - 1][0]), d) : 0f, m1 = i < n - 2 ? Egri(d, (K[i + 2][k + 1] - q) / (K[i + 2][0] - b)) : 0f;
                c[k] = p * (2f * u3 - 3f * u2 + 1f) + m0 * h * (u3 - 2f * u2 + u) + q * (3f * u2 - 2f * u3) + m1 * h * (u3 - u2);
            }
        }
        static float Egri(float a, float b) => a * b <= 0f ? 0f : 2f * a * b / (a + b);
        /// <summary>Kapının üstündeki nokta: r menteşeden uzaklık, a açı (radyan), ic içeri pay.</summary>
        public static Vector3 KapiNokta(in Olcu o, float r, float a, float ic, float y) { float s = Mathf.Sin(a), c = Mathf.Cos(a); return new Vector3(o.mx + r * s - ic * c, y, o.mz - r * c - ic * s); }
        /// <summary>Omza en yakın tutma yeri (kapının içinden ya da kenarından).</summary>
        public static float KapiR(in Olcu o, float a, float x, float z) { float s = Mathf.Sin(a), c = Mathf.Cos(a); return Mathf.Clamp((x - o.mx) * s - (z - o.mz) * c, .28f, o.mz - o.za - .03f); }
    }
}
