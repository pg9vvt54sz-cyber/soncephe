using System;
using System.Collections.Generic;
using SonCephe.Map;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Hareketli Blender parçaları (web/parca15.js): gemi, kule, namlu, roketatar, bomba sandığı, havan. Aynı parçanın aynı ayrıntı düzeyi tek örnekli çizimdir; her karede yeniden dizilir.
    /// Ağlar ve malzeme yapı takımınındır. Yanan geminin ateşi, dumanı ve geminin köpüğü de buradan çizilir.
    /// </summary>
    internal sealed class Parca1915
    {
        const int EnCok = 64, AtesEn = 1440, Tohum = 64;
        sealed class Model { internal float S, Su; internal Mesh[] Ag; internal OrnekListesi[] L, LU; }
        readonly Dictionary<string, Model> _k = new Dictionary<string, Model>(); readonly Material _m, _mu, _kopuk; readonly OrnekListesi _ates; readonly Vector4[] _z; readonly int _katman; Mesh _kopukAg;

        internal Parca1915(Dictionary<string, object> kit, Func<string, Mesh> ag, HaritaMalzemeleri m, Mesh kare, int katman)
        {
            _katman = katman; _m = m.Al("kit15"); _mu = m.Al("kit15_uzak"); _kopuk = m.Al("kopuk15"); if (kare != null) _ates = new OrnekListesi(kare, m.Al("duman15"), AtesEn); var z = new WebSayi.Zar(415); _z = new Vector4[Tohum * 12]; for (int i = 0; i < _z.Length; i++) _z[i] = new Vector4((float)z.Sonraki(), (float)z.Sonraki(), (float)z.Sonraki(), 0f);
            foreach (var q in kit)
            {
                if (!Hareketli(q.Key)) continue; var o = SCJson.O(q.Value); var L = SCJson.L(SCJson.Get(o, "ag")); var y = new Model { S = SCJson.F(o["s"]), Su = SCJson.F(o["su"]), Ag = new Mesh[L.Count], L = new OrnekListesi[L.Count], LU = new OrnekListesi[L.Count] };
                for (int i = 0; i < L.Count; i++) { string ad = L[i] is List<object> l ? l.Count > 0 ? SCJson.S(l[0]) : "" : SCJson.S(L[i]); y.Ag[i] = ad.Length > 0 ? ag(ad) : null; } _k[q.Key] = y;
            }
        }
        static bool Hareketli(string ad) => ad.StartsWith("Ganbot") || ad.StartsWith("Roket") || ad.StartsWith("Havan") || ad == "CubukRoket" || ad == "BombaSandik";
        internal bool Var(string ad) => _k.ContainsKey(ad);

        /// <summary>d: ayrıntı düzeyi (0 en iyi). m: modelin metre ölçekli dönüşümü (Unity). uzak: düz ışıklı uzak malzeme.</summary>
        internal void Koy(string ad, int d, Matrix4x4 m, bool uzak)
        {
            if (!_k.TryGetValue(ad, out var q) || q.Ag.Length == 0) return; if (d >= q.Ag.Length) d = q.Ag.Length - 1; var a = q.Ag[d]; if (a == null) return; var D = uzak ? q.LU : q.L; var l = D[d]; if (l == null) l = D[d] = new OrnekListesi(a, uzak ? _mu : _m, EnCok);
            float s = q.S; m.m00 *= s; m.m01 *= s; m.m02 *= s; m.m10 *= s; m.m11 *= s; m.m12 *= s; m.m20 *= s; m.m21 *= s; m.m22 *= s; l.Ekle(m, new Vector4(1, 1, 1, q.Su));
        }
        /// <summary>Ateş (1), duman (0), su sütunu (3) kaynağı (cnk1915.js ates, dumanKur); tohum: kaynağın değişmeyen sırası.</summary>
        internal void Ates(Vector3 p, int tur, float boy, int tohum)
        {
            if (_ates == null || boy <= 0f) return; int k = tur == 1 ? 8 : 12, b = (tohum % Tohum + Tohum) % Tohum * 12; var x = Matrix4x4.identity; x.m00 = x.m11 = x.m22 = boy; x.m03 = p.x; x.m13 = p.y; x.m23 = p.z; for (int j = 0; j < k; j++) { var r = _z[b + j]; _ates.Ekle(x, new Vector4(tur, (j + r.x * .5f) / k, r.y, r.z)); }
        }
        internal void Kopuk(Mesh m) => _kopukAg = m;

        internal void Ciz(Bounds sinir)
        {
            foreach (var q in _k.Values) for (int i = 0; i < q.Ag.Length; i++) { Ciz(q.L[i], sinir); Ciz(q.LU[i], sinir); }
            if (_kopukAg != null && _kopuk != null) Graphics.RenderMesh(new RenderParams(_kopuk) { worldBounds = sinir, layer = _katman, receiveShadows = false, shadowCastingMode = ShadowCastingMode.Off }, _kopukAg, 0, Matrix4x4.identity); _kopukAg = null; if (_ates != null) { _ates.Ciz(sinir, _katman); _ates.Sifirla(); }
        }
        void Ciz(OrnekListesi l, Bounds b) { if (l == null || l.Sayi == 0) return; l.Ciz(b, _katman); l.Sifirla(); }
    }
}
