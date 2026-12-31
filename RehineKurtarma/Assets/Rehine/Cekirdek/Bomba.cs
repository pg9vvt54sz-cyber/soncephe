using System;

namespace Rehine
{
    /// <summary>Atılan el bombası, sis ve molotof. Telefon aynı hesabı yalnız göstermek için yapar; patlamaya sunucu karar verir.</summary>
    public struct BombaDurum { public V3 p, v; public BombaTur tur; public float sure; public byte atan; public bool durdu; }

    public static class Bomba
    {
        public static BombaDurum At(V3 goz, float yaw, float pitch, BombaTur tur, byte atan, float hiz = 15.5f)
        {
            V3 y = Mat.Yon(yaw, Mat.Kis(pitch + 9, -70, 80)); return new BombaDurum { p = goz + y * .35f, v = y * hiz, tur = tur, atan = atan, sure = tur == BombaTur.El ? 3f : tur == BombaTur.Sis ? 1.6f : 6f };
        }
        /// <summary>Patlayacağı anda true döner.</summary>
        public static bool Adim(ref BombaDurum b, Harita h, float dt)
        {
            b.sure -= dt; if (b.sure <= 0) return true; if (b.durdu) return false;
            b.v.y -= 11f * dt; V3 d = b.v * dt; float l = d.Boy; if (l < 1e-5f) return false; var s = h.Isin(b.p, d * (1f / l), l + .06f);
            if (!s.var) { b.p += d; return false; }
            b.p = b.p + d * (1f / l) * Math.Max(0, s.t - .07f); if (b.tur == BombaTur.Molotof) return true;
            float n = V3.Nokta(b.v, s.n); b.v = (b.v - s.n * (1.42f * n)) * .62f; if (s.n.y > .6f && b.v.Boy < 1.1f) { b.durdu = true; b.v = default; }
            return false;
        }
        /// <summary>Verilen noktaya düşmesi için atış eğimi (derece).</summary>
        public static float Egim(V3 a, V3 b, float hiz)
        {
            float x = V3.YatayUzaklik(a, b), y = b.y - a.y, v2 = hiz * hiz, g = 11f, k = v2 * v2 - g * (g * x * x + 2 * y * v2); if (k < 0) return 45;
            return (float)Math.Atan2(v2 - Math.Sqrt(k), g * x) / Mat.DER;
        }
    }

    /// <summary>Oyuncuları halatla indiren helikopter. Yeri yalnız zamana bağlıdır; ağdan sürekli konum gönderilmez.</summary>
    public struct Ucus
    {
        public V3 nokta; public float yaw, bas; public byte yolcu;
        public const float YUKSEK = 20f, VARIS = 7.5f, ARA = 1.1f, INIS = 3.4f;
        public float Bitis => bas + VARIS + yolcu * ARA + INIS + .6f;
        public float Sonu => Bitis + 9f;
        /// <summary>t: maç süresi. egim: burun aşağı artı, derece.</summary>
        public V3 Yer(float t, out float egim)
        {
            float g = t - bas; V3 y = Mat.Yon(yaw, 0), u = nokta + new V3(0, YUKSEK, 0); egim = 0;
            if (g < VARIS) { float k = 1 - Mat.Kis(g / VARIS, 0, 1); egim = k > .25f ? 9 : -10 * k * 4 * (1 - k * 4) * 2; return u - y * (150 * k * k) + new V3(0, 14 * k * k, 0); }
            float s = t - Bitis; if (s <= 0) return u + new V3(Mat.Sin(t * .9f) * .12f, Mat.Sin(t * 1.3f) * .15f, 0);
            egim = Mat.Kis(s * 8, 0, 12); return u + y * (s * s * 2.6f) + new V3(0, s * s * .35f, 0);
        }
        /// <summary>Yolcu i'nin ayağının yeri; false: indi.</summary>
        public bool Yolcu(int i, float t, float zemin, out V3 p, out bool halatta)
        {
            float g = t - bas - VARIS - i * ARA; V3 y = Mat.Yon(yaw, 0), sag = Mat.Yon(yaw + 90, 0) * ((i & 1) == 0 ? 1.25f : -1.25f); V3 h = Yer(t, out _); halatta = g > 0;
            if (g <= 0) { p = h + sag * .7f + y * (.5f - (i >> 1) * .7f) + new V3(0, -1.0f, 0); return true; }
            float k = Mat.Kis(g / INIS, 0, 1), e = k * k * (3 - 2 * k); V3 a = nokta + sag + new V3(0, YUKSEK - 1.6f, 0); p = V3.Ara(a, new V3(a.x, zemin, a.z), e); return k < 1;
        }
    }
}
