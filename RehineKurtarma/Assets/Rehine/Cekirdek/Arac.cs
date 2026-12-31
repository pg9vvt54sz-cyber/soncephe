using System;

namespace Rehine
{
    public struct AracDurum { public V3 p; public float yaw, hiz, direksiyon; }

    /// <summary>Zırhlı aracın sürüşü; süren telefon da aynı adımı atar.</summary>
    public static class Arac
    {
        public const float CAN = 1000; public const int KOLTUK = 8;
        static readonly float[] DAIRE = { 1.75f, 0f, -1.75f };
        public static void Adim(ref AracDurum s, sbyte ix, sbyte iz, Harita h, float dt)
        {
            float gaz = iz / 127f, don = ix / 127f, hedef = gaz > 0 ? gaz * 13f : gaz * 5f;
            s.hiz = Mat.Yaklas(s.hiz, hedef, dt * (Math.Abs(gaz) < .05f ? 6f : hedef * s.hiz < 0 ? 14f : 5.5f)); s.direksiyon = Mat.Yaklas(s.direksiyon, don, dt * 4f);
            float a = Math.Abs(s.hiz); s.yaw += s.direksiyon * Math.Min(1, a / 3f) * (62f - a * 2f) * Math.Sign(s.hiz) * dt; s.yaw = (s.yaw % 360 + 360) % 360;
            V3 y = Mat.Yon(s.yaw, 0); float nx = s.p.x + y.x * s.hiz * dt, nz = s.p.z + y.z * s.hiz * dt; float kx = 0, kz = 0;
            foreach (float d in DAIRE)
            {
                float x = nx + y.x * d, z = nz + y.z * d, x0 = x, z0 = z; if (!h.It(ref x, ref z, s.p.y, s.p.y + 2.2f, 1.22f, .5f)) continue;
                if (Math.Abs(x - x0) > Math.Abs(kx)) kx = x - x0; if (Math.Abs(z - z0) > Math.Abs(kz)) kz = z - z0; if (Math.Abs(d) > .1f) { float yan = (x - x0) * y.z - (z - z0) * y.x; s.yaw += Mat.Kis(yan * d * 12f, -2.5f, 2.5f); }
            }
            float kb = (float)Math.Sqrt(kx * kx + kz * kz); if (kb > 1e-4f) { float ic = (y.x * kx + y.z * kz) / kb * Math.Sign(s.hiz); if (ic < 0) s.hiz *= Math.Max(0, 1 + ic * .5f); if (kb > .35f) { kx *= .35f / kb; kz *= .35f / kb; } }
            s.p.x = nx + kx; s.p.z = nz + kz;
            float on = h.ZeminY(s.p.x + y.x * 1.6f, s.p.z + y.z * 1.6f, s.p.y + .55f), ar = h.ZeminY(s.p.x - y.x * 1.6f, s.p.z - y.z * 1.6f, s.p.y + .55f); s.p.y = Mat.Yaklas(s.p.y, (on + ar) * .5f, dt * 5f);
        }
    }
}
