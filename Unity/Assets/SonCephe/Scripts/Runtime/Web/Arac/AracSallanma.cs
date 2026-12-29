using System;

namespace SonCephe.Web.Arac
{
    /// <summary>
    /// Gövdenin yaylanması ve yatması (arac.js goruntu, tank52.js goruntu). Web açılarıdır (radyan): x burun aşağı, z sola/sağa yatış. Motorsuz, sınanabilir.
    /// </summary>
    public sealed class AracSallanma
    {
        public float x, z, hizX, hizZ;
        static float Kis(float v, float a, float b) => v < a ? a : v > b ? b : v;
        public void Sifirla() { x = z = hizX = hizZ = 0f; }

        /// <summary>dt en çok 0,05 sn verilir. hiz: ileri hız, yawHizi: dönme (rad/sn), ivme: ileri ivme (m/sn²).</summary>
        public void Adim(string tip, bool siper, float dt, float hiz, float yawHizi, float ivme)
        {
            float yan = yawHizi * hiz;
            if (tip == "motor")
            {
                float h = Kis(-(float)Math.Atan2(yan, 9.8) * .95f, -.72f, .72f);
                z += (h - z) * Math.Min(1f, dt * 6f); x += (Kis(-ivme * .006f, -.09f, .09f) - x) * Math.Min(1f, dt * 7f); return;
            }
            float hx, hz, yay, son;
            if (siper) { hx = Kis(-ivme * .011f, -.055f, .055f); hz = Kis(yan * .006f, -.05f, .05f); yay = 60f; son = 7f; }
            else { float k = tip == "agir" ? .006f : .0035f; hz = Kis(yan * k, -.10f, .10f); hx = Kis(-ivme * k * .85f, -.06f, .06f); yay = 90f; son = 9f; }
            hizZ += ((hz - z) * yay - hizZ * son) * dt; z += hizZ * dt; hizX += ((hx - x) * yay - hizX * son) * dt; x += hizX * dt;
        }

        /// <summary>Gövdenin (Kasa) açısı ve yüksekliği. t: saniye.</summary>
        public void Kasa(string tip, bool siper, float t, float hiz, float yawHizi, bool motor, out float ax, out float az, out float y)
        {
            float h = Math.Abs(hiz);
            if (siper)
            {
                float r = Math.Min(1f, h / 7f + Math.Abs(yawHizi) * .5f);
                ax = Kis(x, -.09f, .09f) + (float)Math.Sin(t * 13.1) * .0035f * r; az = Kis(z, -.09f, .09f) + (float)Math.Sin(t * 17.3 + 1) * .0045f * r;
                y = (float)Math.Sin(t * 31) * .0016f * (motor ? 1f : 0f) + (float)Math.Sin(t * 19) * .006f * r; return;
            }
            float s = tip == "araba" ? .045f : .13f;
            ax = Kis(x, -.1f, .1f); az = Kis(z, -s, s); y = (float)Math.Sin(t * 11) * .0025f * Math.Min(1f, h / 8f + (motor ? .3f : 0f));
        }

        /// <summary>Paletin iki yanının yürüdüğü hız: sol = v − ω·izX, sağ = v + ω·izX.</summary>
        public static void PaletHizi(float hiz, float yawHizi, float izX, out float sol, out float sag) { sol = hiz - yawHizi * izX; sag = hiz + yawHizi * izX; }
    }
}
