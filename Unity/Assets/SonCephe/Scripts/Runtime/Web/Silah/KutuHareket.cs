using System;

namespace SonCephe.Web.Silah
{
    /// <summary>Bir parçanın yeri: konum, dönüş (radyan, web sırası X·Y·Z), ölçek. Web eksenindedir.</summary>
    public struct KutuParca
    {
        public float x, y, z, rx, ry, rz, sx, sy, sz;
        public static KutuParca Yeni(float x, float y, float z) => new KutuParca { x = x, y = y, z = z, sx = 1f, sy = 1f, sz = 1f };
        public void Olcek(float a) { sx = sy = sz = a; }
        public void Carp(float a) { sx *= a; sy *= a; sz *= a; }
    }

    /// <summary>Ölüm sandığının 24 hareketi (kutu50.js KUTU_HAR). g gövdenin tamamı, k kapak, e ek parça, a amblem; hepsi her çağrıda baştan yazılır.</summary>
    public static class KutuHareket
    {
        const float PI = (float)Math.PI, TAU = PI * 2f;
        static float sin(double x) => (float)Math.Sin(x);
        static float cos(double x) => (float)Math.Cos(x);
        static float abs(float x) => Math.Abs(x);
        static float max(float a, float b) => Math.Max(a, b);
        static float min(float a, float b) => Math.Min(a, b);
        static float floor(double x) => (float)Math.Floor(x);
        static float yu(float t, float s = 1.7f, float a = .05f) => .12f + sin(t * s) * a;
        static float vur(float t, float p, float s) { float q = t % p / s; return q < 1f ? sin(q * PI) : 0f; }
        static float exp(float x) => (float)Math.Exp(x);
        static float dagit(float i) => .5f - (i * 7919f % 13f) / 12f;

        /// <summary>ust: gövdenin üst yüksekliği (Veri/kutular.json), mil: kapak menteşesinin konumu, eksen: kapağın döndüğü eksen.</summary>
        public static void Kare(string ad, float t, float ust, float milX, float milY, float milZ, string eksen, out KutuParca g, out KutuParca k, out KutuParca e, out KutuParca a)
        {
            g = KutuParca.Yeni(0, 0, 0); k = KutuParca.Yeni(milX, milY, milZ); e = KutuParca.Yeni(0, 0, 0); a = KutuParca.Yeni(0, ust + .36f, 0);
            switch (ad)
            {
                case "don": g.y = yu(t); g.ry = t * .6f; a.ry = -t * 1.4f; break;
                case "titre": { float f = vur(t, 1.6f, .8f); g.x = sin(t * 47) * .018f * f; g.y = .02f + abs(sin(t * 31)) * .03f * f; g.z = cos(t * 41) * .018f * f; g.rz = sin(t * 38) * .035f * f; k.y += f * .03f; a.ry = t; a.x = sin(t * 60) * .02f * f; break; }
                case "sarkac": g.y = .16f; g.rz = sin(t * 1.9) * .26f; g.x = -sin(t * 1.9) * .1f; g.ry = .4f; a.rz = -sin(t * 1.9) * .5f; break;
                case "kapak":
                {
                    float q = .5f - .5f * cos(min(1f, abs(t * .32f % 1f * 2f - 1f) * 1.6f) * PI);
                    if (eksen == "z") k.rz = q * 1.3f; else if (eksen == "x") k.rx = -q * 1.15f; else { k.y += q * .2f; k.ry = q * 1.2f; }
                    a.y += q * .16f - .08f; a.Carp(.55f + q * .5f); a.ry = t * 1.6f; break;
                }
                case "nabiz": { float f = max(vur(t, 1.3f, .22f), vur(t + 1.02f, 1.3f, .22f) * .7f), s = 1f + f * .13f; g.sx = s; g.sy = 1f + f * .08f; g.sz = s; a.Carp(1f + f * .35f); a.ry = sin(t * .9) * .5f; break; }
                case "carp":
                {
                    float q = t % 2.2f, u = (q - .7f) / .25f, y = q < .7f ? .34f * sin(q / .7f * PI / 2f) : q < .95f ? .34f * (1f - u * u) : 0f, z = q > .95f && q < 1.2f ? sin((q - .95f) / .25f * PI) : 0f;
                    g.y = y; g.sx = g.sz = 1f + z * .14f; g.sy = 1f - z * .2f; g.ry = floor(t / 2.2f) * PI / 2f + (q < .7f ? q / .7f * PI / 2f : PI / 2f); a.y += y * .4f - z * .08f; break;
                }
                case "buyu": { float s = .82f + .2f * (.5f + .5f * sin(t * 1.4)); g.Olcek(s); g.ry = sin(t * .7) * .7f; a.Carp(1.35f - (s - .82f) * 2.2f); a.ry = t * .9f; break; }
                case "topac": { float q = t % 3.4f, r = q - 1.7f, w = q < 1.7f ? q * q * 3.4f : 1.7f * 1.7f * 3.4f + r * 11.6f - r * r * 3.4f; g.y = .06f + sin(min(1f, q / 1.7f) * PI) * .05f; g.rx = sin(t * 5) * .07f; g.ry = w; g.rz = cos(t * 5) * .07f; a.ry = -w * .5f; break; }
                case "yorunge": g.y = yu(t, 1.2f, .03f); g.ry = -t * .35f; a.x = cos(t * 1.7) * .72f; a.y = a.y * .55f + sin(t * 3.4) * .06f; a.z = sin(t * 1.7) * .72f; a.ry = -t * 1.7f + PI / 2f; e.ry = t; break;
                case "zipla": { float q = t % .95f / .95f, y = 4f * q * (1f - q) * .3f, z = q < .12f || q > .9f ? .13f : 0f; g.y = y; g.sx = g.sz = 1f + z; g.sy = 1f - z * 1.3f; g.ry = t * .3f; a.y += y * .8f; a.ry = t * 2f; break; }
                case "sekiz": g.x = sin(t * 1.3) * .2f; g.y = .14f; g.z = sin(t * 2.6) * .11f; g.rx = sin(t * 2.6) * .08f; g.ry = sin(t * 1.3) * .4f; g.rz = -cos(t * 1.3) * .16f; a.x -= sin(t * 1.3) * .2f; a.ry = t * 1.2f; break;
                case "ters": { float q = t % 3.2f, f = min(1f, max(0f, (q - 1.8f) / .9f)), z = f * f * (3f - 2f * f); g.y = .06f + sin(z * PI) * .42f; g.rx = z * TAU; a.y += sin(z * PI) * .3f; a.ry = t; break; }
                case "dalga": g.y = .1f + sin(t * 1.5) * .08f; g.rx = sin(t * 1.5 + .9) * .15f; g.ry = .25f * sin(t * .4); g.rz = sin(t * 1.1) * .13f; a.rx = sin(t * 1.5) * .2f; a.ry = t * .5f; break;
                case "saat": { float n = floor(t), f = min(1f, (t - n) * 5f), z = 1f - (1f - f) * (1f - f) * (1f - f); g.ry = (n + z) * PI / 6f; g.y = .05f; e.ry = -(n + z) * PI / 3f; a.rz = -(n + z) * PI / 6f; break; }
                case "isin": { float q = t % 2.4f, s = q < .16f ? 1f - q / .16f : q < .32f ? (q - .16f) / .16f : 1f, n = floor((t + 2.24) / 2.4), m = max(.03f, s); g.sx = g.sz = m; g.sy = 1f + (1f - s) * 1.1f; g.x = dagit(n) * .36f; g.y = .05f; g.z = dagit(n + 5f) * .3f; g.ry = n * 1.1f; a.x = g.x; a.z = g.z; a.Carp(m); a.ry = t * 1.5f; break; }
                case "basamak": { float q = t % 3f, n = min(3f, floor(q / .5f)), i = q > 2.2f ? 3f * (1f - min(1f, (q - 2.2f) / .3f)) : n; g.y = i * .1f; g.ry = floor(t / .5f) * PI / 8f; k.y += n % 2f * .05f; a.ry = floor(t / .25f) * PI / 6f; break; }
                case "yay": { float q = t % 1.9f, s = 1f + sin(q * 16) * .24f * exp(-q * 3.2f), b = 1f / (float)Math.Sqrt(s); g.sx = g.sz = b; g.sy = s; k.y += max(0f, s - 1f) * .3f; a.y += (s - 1f) * 1.1f; a.ry = t * 1.1f; break; }
                case "katman": { float q = .5f - .5f * cos(t * 1.5); k.y += q * .26f; k.ry = q * 1.6f; e.y += q * .13f; e.ry = -q * 1.6f; g.y = .02f; a.y += q * .28f; a.ry = t * .8f; break; }
                case "cember": g.y = .2f + sin(t * 1.3) * .04f; g.rx = cos(t * 2) * .24f; g.ry = t * .4f; g.rz = sin(t * 2) * .24f; e.ry = t * 1.6f; a.rx = 0f; a.ry = t * 2.2f; a.rz = .3f; break;
                case "petal": { float q = .5f - .5f * cos(t * 1.1); k.sx = k.sz = .72f + q * .5f; k.sy = 1.12f - q * .26f; e.sx = e.sz = .6f + q * .75f; e.sy = 1.1f - q * .3f; g.ry = t * .25f; a.y += q * .1f; a.Carp(.6f + q * .5f); a.ry = -t; break; }
                case "takla": { float q = t % 2.8f, f = min(1f, max(0f, (q - 1.4f) / .8f)), z = f * f * (3f - 2f * f); g.rz = -z * TAU; g.x = sin(z * PI) * .12f; g.y = sin(z * PI) * .5f; g.ry = .3f; a.y += sin(z * PI) * .35f; a.ry = z * TAU; break; }
                case "solu": { float f = .5f + .5f * sin(t * 1.5), c = vur(t, 3.1f, .32f); g.sx = g.sz = 1f + f * .025f; g.sy = 1f + f * .04f; g.x = sin(t * 61) * .012f * c; g.y = .01f; g.ry = sin(t * .45) * .55f; a.Carp(.9f + f * .25f + c * .2f); a.ry = t * 1.1f; a.y += f * .06f; break; }
                case "yayli":
                {
                    float q = t % 4.2f, ac = min(1f, q / .16f) * (1f - min(1f, max(0f, (q - 3.55f) / .3f))), y = q < .1f ? -.62f : q < 3.4f ? -.62f + .70f * (1f - exp(-(q - .1f) * 5.5f) * cos((q - .1f) * 15f)) : .08f - .70f * min(1f, (q - 3.4f) / .22f);
                    k.rx = -2.05f * (1f - (1f - ac) * (1f - ac) * (1f - ac)); e.x = 0f; e.y = y; e.z = 0f; float s = max(0f, 1f - (q - .1f) * .28f) * (q > .1f ? 1f : 0f);
                    e.rx = sin(q * 7) * .13f * s; e.ry = sin(q * 2.1) * .5f; e.rz = cos(q * 5.3) * .15f * s; float z = q < .3f ? sin(q / .3f * PI) * .12f : 0f; g.sx = g.sz = 1f + z * .5f; g.sy = 1f - z; a.Olcek(.0001f); break;
                }
                case "kutup": { g.ry = sin(t * .5) * .45f; e.ry = t * .55f; e.y = sin(t * 1.3) * .05f; float q = .5f - .5f * cos(t * 1.1); k.rx = -q * .55f; a.y += sin(t * 1.3) * .05f; a.ry = -t * .8f; a.Carp(.9f + q * .3f); break; }
                case "kalp": { float f = max(vur(t, 1.1f, .16f), vur(t + .86f, 1.1f, .16f)); g.y = .06f + f * .06f; g.sx = g.sz = 1f + f * .1f; g.sy = 1f + f * .16f; g.rz = sin(t * 5.7) * .05f; a.Carp(1f + f * .5f); a.ry = sin(t * 1.2) * .9f; break; }
            }
        }
    }
}
