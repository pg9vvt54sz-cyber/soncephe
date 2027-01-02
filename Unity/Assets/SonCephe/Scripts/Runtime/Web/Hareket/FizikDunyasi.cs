using System;
using System.Collections.Generic;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Hareket motorunun ve kameranın dünyası: Unity çarpıştırıcıları (Environment katmanı). Web'in kuralları aynen uygulanır: ayak ucundan 0,45 m'ye kadar yüzeye basılır, 0,3 m'den alçak çıkıntı durdurmaz.
    /// Su derinliği ve merdiven/korkuluk sınırları haritadan verilir (derin, kenar, alti).
    /// </summary>
    public sealed class FizikDunyasi : IHareketDunyasi, IKameraDunyasi
    {
        const float En = 400f, Hucre = .2f; const int EnCok = 24;
        static readonly RaycastHit[] _is = new RaycastHit[1]; static readonly Collider[] _c = new Collider[EnCok]; static CapsuleCollider _kapsul;

        /// <summary>Harita verir: suyun derinliği (m, web x/z), merdiven korkuluğu, merdiven altı.</summary>
        public Func<double, double, double, double> zemin; public Func<double, double, double> derin; public Action<Nokta, Nokta, double> kenar; public Action<Nokta, double, Nokta> alti;
        /// <summary>Çarpışmanın sayılmayacağı kök (kendi gövdesi, bindiği araç).</summary>
        public Transform kendi;
        public int maske = SCLayers.EnvironmentMask, kameraMaske = SCLayers.EnvironmentMask;

        static Vector3 U(double x, double y, double z) => new Vector3(-(float)x, (float)y, (float)z);
        bool Isin(Vector3 o, Vector3 d, float en, int m, out RaycastHit h)
        {
            if (!Physics.Raycast(o, d, out h, en, m, QueryTriggerInteraction.Ignore)) return false;
            if (kendi == null || !h.transform.IsChildOf(kendi)) return true;
            float kal = en - h.distance - .02f; return kal > 0f && Physics.Raycast(h.point + d * .02f, d, out h, kal, m, QueryTriggerInteraction.Ignore) && !h.transform.IsChildOf(kendi);
        }

        public double Zemin(double x, double z, double y) => zemin != null ? zemin(x, z, y) : Isin(U(x, y + .45, z), Vector3.down, En, maske, out var h) ? h.point.y : y - En;

        static CapsuleCollider Kapsul()
        {
            if (_kapsul != null) return _kapsul;
            var g = new GameObject("HareketKapsul") { hideFlags = HideFlags.HideAndDontSave, layer = 2 }; g.transform.position = new Vector3(0f, -5000f, 0f); _kapsul = g.AddComponent<CapsuleCollider>(); _kapsul.isTrigger = true; return _kapsul;
        }

        public void Carp(Nokta p, double r, double y, double boy)
        {
            if (!(boy > 0)) boy = 1.6; float alt = (float)y + .3f, ust = (float)(y + boy), yar = Mathf.Min((float)r, (ust - alt) * .5f), ort = (alt + ust) * .5f; var k = Kapsul(); k.radius = yar; k.height = ust - alt;
            for (int t = 0; t < 3; t++)
            {
                var m = new Vector3(-(float)p.x, ort, (float)p.z); float yk = Mathf.Max(0f, (ust - alt) * .5f - yar); bool itti = false;
                int n = Physics.OverlapCapsuleNonAlloc(m - Vector3.up * yk, m + Vector3.up * yk, yar, _c, maske, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++)
                {
                    var c = _c[i]; if (kendi != null && c.transform.IsChildOf(kendi)) continue;
                    if (!Physics.ComputePenetration(k, m, Quaternion.identity, c, c.transform.position, c.transform.rotation, out var d, out float u)) continue;
                    float yt = Mathf.Sqrt(d.x * d.x + d.z * d.z); if (Mathf.Abs(d.y) > .6f || yt < .1f) continue; // yürünen eğim ya da tavan: yana itmez
                    float s = u / (yt * yt); p.x -= d.x * s; p.z += d.z * s; m.x += d.x * s; m.z += d.z * s; itti = true;
                }
                if (!itti) return;
            }
        }

        public double Tavan(double x, double z, double y) => Physics.SphereCastNonAlloc(U(x, y + 1, z), .2f, Vector3.up, _is, 12f, maske, QueryTriggerInteraction.Ignore) > 0 && _is[0].distance > 0f ? _is[0].point.y : 1e9;
        public double ZiplaTavan(double x, double z, double y) => Math.Min(y + 9, Tavan(x, z, y) - 1.93);
        public double Derin(double x, double z) => derin != null ? derin(x, z) : 0;
        public void Kenar(Nokta p, Nokta once, double dt) { if (kenar != null) kenar(p, once, dt); }
        public void Alti(Nokta p, double boy, Nokta once) { if (alti != null) alti(p, boy, once); }
        public bool AltiDar(double x, double y, double z, double boy) => false; public void Siper(Nokta p, double r, double y) { }

        /// <summary>
        /// Çevredeki engeller. Eksene paralel kutu çarpıştırıcıları olduğu gibi; dönük kutular ve ağlar 20 cm'lik hücrelerle ölçülür (üst yüz, pencere boşluğu ve lento ayrı ayrı). Yalnız zıplama düğmesine basılınca çağrılır.
        /// </summary>
        public void Kutular(double x, double z, double r, List<HareketKutu> L)
        {
            var m = U(x, 0, z); int n = Physics.OverlapBoxNonAlloc(m, new Vector3((float)r, 400f, (float)r), _c, Quaternion.identity, maske, QueryTriggerInteraction.Ignore); bool olc = n == EnCok; float ustY = float.NegativeInfinity;
            for (int i = 0; i < n; i++)
            {
                var c = _c[i]; if (kendi != null && c.transform.IsChildOf(kendi)) continue; var b = c.bounds;
                if (c is BoxCollider && Duz(c.transform.rotation)) L.Add(new HareketKutu { x0 = -b.max.x, x1 = -b.min.x, z0 = b.min.z, z1 = b.max.z, y0 = b.min.y, h = b.max.y });
                else { olc = true; ustY = Mathf.Max(ustY, b.max.y); }
            }
            if (olc) Olc(m, Mathf.Min((float)r, 2.2f), ustY > -1e6f ? ustY + .5f : 50f, L);
        }

        static bool Duz(Quaternion q) { var f = q * Vector3.forward; var u = q * Vector3.up; float a = Mathf.Max(Mathf.Abs(f.x), Mathf.Abs(f.y), Mathf.Abs(f.z)), b = Mathf.Max(Mathf.Abs(u.x), Mathf.Abs(u.y), Mathf.Abs(u.z)); return a > .9999f && b > .9999f; }

        void Olc(Vector3 m, float r, float ust, List<HareketKutu> L)
        {
            int n = Mathf.CeilToInt(r / Hucre);
            for (int a = -n; a < n; a++) for (int c = -n; c < n; c++)
            {
                var o = new Vector3((Mathf.Floor(m.x / Hucre) + a + .5f) * Hucre, ust, (Mathf.Floor(m.z / Hucre) + c + .5f) * Hucre); if (!Isin(o, Vector3.down, En, maske, out var h)) continue; float y = h.point.y;
                for (int k = 0; k < 4; k++)
                {   // y: bu hücrede bir katı parçanın üstü. Altındaki yüzeyden yukarı bakınca alt yüzü görülürse arada boşluk (pencere, geçit) vardır
                    o.y = y - .03f; if (!Isin(o, Vector3.down, En, maske, out h)) break; float alt = h.point.y; if (y - alt < .02f) { y = alt; continue; } o.y = alt + .01f; double y0 = Isin(o, Vector3.up, y - alt, maske, out var g) ? g.point.y : alt;
                    L.Add(new HareketKutu { x0 = -o.x - Hucre * .5, x1 = -o.x + Hucre * .5, z0 = o.z - Hucre * .5, z1 = o.z + Hucre * .5, y0 = y0, h = y }); y = alt;
                }
            }
        }

        // ---- kamera
        double IKameraDunyasi.Isin(Nokta o, double dx, double dy, double dz, double en) => Isin(U(o.x, o.y, o.z), new Vector3(-(float)dx, (float)dy, (float)dz), (float)en, kameraMaske, out var h) ? h.distance : en;
        double IKameraDunyasi.Kat(Nokta a, Nokta b, double pay)
        {   // döşeme ve engebeli zemin: a yüzeyin hangi yanındaysa kamera o yanda kalır
            Vector3 u = U(a.x, a.y, a.z), v = U(b.x, b.y, b.z) - u; float l = v.magnitude; if (l < .01f || !Isin(u, v / l, l + (float)pay, kameraMaske, out var h)) return 1; return Mathf.Clamp01((h.distance - (float)pay) / l);
        }
        double IKameraDunyasi.Zemin(double x, double z, double y) => Isin(U(x, y + .15, z), Vector3.down, 8f, kameraMaske, out var h) ? h.point.y : -1e6;
        // yolu kesen ince yüzey (döşeme, kiriş): b'nin 1,1 m üstünden ve altından inilip çıkılarak yüzey bulunur
        bool IKameraDunyasi.KatYer(Nokta a, Nokta b, double h, out double kay)
        {
            kay = 0; bool v = false; var o = U(b.x, b.y, b.z); for (int i = 0; i < 2; i++)
            {
                Vector3 yon = i == 0 ? Vector3.down : Vector3.up; if (!Isin(o - yon * 1.3f, yon, 2.4f, kameraMaske, out var q)) continue; double d = q.point.y - b.y + (i == 0 ? .21 : -.21); if (Math.Abs(d) > 1.1 || v && Math.Abs(d - h) >= Math.Abs(kay - h)) continue;
                Vector3 s = U(a.x, a.y, a.z), w = o + Vector3.up * (float)d - s; float l = w.magnitude; if (l > .01f && !Isin(s, w / l, l + .1f, kameraMaske, out q)) { kay = d; v = true; }
            }
            return v;
        }
        static SphereCollider _kure;
        void IKameraDunyasi.It(Nokta p, double r)
        {
            if (_kure == null) { var g = new GameObject("KameraKure") { hideFlags = HideFlags.HideAndDontSave, layer = 2 }; g.transform.position = new Vector3(0f, -5000f, 0f); _kure = g.AddComponent<SphereCollider>(); _kure.isTrigger = true; } _kure.radius = (float)r;
            for (int t = 0; t < 3; t++)
            {
                var m = U(p.x, p.y, p.z); bool itti = false; int n = Physics.OverlapSphereNonAlloc(m, (float)r, _c, kameraMaske, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++) { var c = _c[i]; if (kendi != null && c.transform.IsChildOf(kendi) || !Physics.ComputePenetration(_kure, m, Quaternion.identity, c, c.transform.position, c.transform.rotation, out var d, out float u) || u < 1e-4f || u > r) continue; m += d * u; itti = true; }
                if (!itti) return; p.x = -m.x; p.y = m.y; p.z = m.z;
            }
        }
        double IKameraDunyasi.BasEgik(Nokta c, double ayak) { if (!Isin(U(c.x, ayak + 1.2, c.z), Vector3.up, (float)(c.y - ayak - 1.2 + .17), kameraMaske, out var h)) return c.y; return Math.Min(c.y, h.point.y - .17); }
    }
}
