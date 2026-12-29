using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Sık örneklenmiş eğriyi (klip çevrimi her kareyi yazar) belirtilen hatayı aşmadan az anahtara indirir.
    /// Eğim sık örnekten alınır, ara değer Unity'nin eğrisiyle aynı Hermite'tir. Unity nesnesi kullanmaz.
    /// </summary>
    public static class EgriAzalt
    {
        /// <summary>Örneklerdeki eğim. Döngüde ilk ve son örnek aynı andır: eğim sınırın iki yanından alınır, ekte kırılma olmaz.</summary>
        public static float[] Egim(float[] v, float dt, bool dongu)
        {
            int n = v.Length; var m = new float[n];
            if (n < 2 || dt <= 0f) return m;
            for (int i = 1; i < n - 1; i++) m[i] = (v[i + 1] - v[i - 1]) / (2f * dt);
            if (dongu && n > 2) m[0] = m[n - 1] = (v[1] - v[n - 2]) / (2f * dt);
            else { m[0] = (v[1] - v[0]) / dt; m[n - 1] = (v[n - 1] - v[n - 2]) / dt; }
            return m;
        }

        public static float Ara(float a, float ma, float b, float mb, float sure, float u)
        {
            float u2 = u * u, u3 = u2 * u;
            return (2f * u3 - 3f * u2 + 1f) * a + (u3 - 2f * u2 + u) * sure * ma + (3f * u2 - 2f * u3) * b + (u3 - u2) * sure * mb;
        }

        /// <summary>Kalacak örneklerin sırası (artan). Hata hiçbir örnekte `hata` değerini aşmaz.</summary>
        public static List<int> Sec(float[] v, float[] m, float dt, float hata)
        {
            int n = v.Length; var L = new List<int> { 0 };
            if (n < 2) return L;
            Bol(v, m, dt, hata, 0, n - 1, L);
            L.Add(n - 1);
            return L;
        }

        static void Bol(float[] v, float[] m, float dt, float hata, int a, int b, List<int> L)
        {
            if (b - a < 2) return;
            float sure = (b - a) * dt, en = hata; int k = -1;
            for (int i = a + 1; i < b; i++)
            {
                float f = Math.Abs(Ara(v[a], m[a], v[b], m[b], sure, (float)(i - a) / (b - a)) - v[i]);
                if (f > en) { en = f; k = i; }
            }
            if (k < 0) return;
            Bol(v, m, dt, hata, a, k, L); L.Add(k); Bol(v, m, dt, hata, k, b, L);
        }
    }
}
