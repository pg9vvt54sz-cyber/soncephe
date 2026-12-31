using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Kameranın çevresindeki sık bitki (çimen, ot, çalı): kopyalar hücre hücre eklenir. Eleme önce hücreye bakar; bütünüyle dışarıdaki hücre atlanır,
    /// bütünüyle içerideki hücre tek seferde kopyalanır, yalnız kenardaki hücrede kopyalara tek tek bakılır. Seçilenler ve sıraları tek tek elemeyle aynıdır.
    /// </summary>
    internal sealed class OrnekSecimi
    {
        // tek duyarlıklı toplamların yuvarlama payı: hücre kararı hiçbir kopyanın kendi kararıyla çelişmesin
        const float Pay = .05f;
        readonly Matrix4x4[] _x; readonly Vector4[] _r, _k; int[] _bas = new int[64]; Vector4[] _h = new Vector4[64]; int _hn, _ilk; internal int N { get; private set; } internal int EnCok => _x.Length;
        internal OrnekSecimi(int enCok) { _x = new Matrix4x4[enCok]; _r = new Vector4[enCok]; _k = new Vector4[enCok]; }
        internal void Sifirla() { N = _hn = _ilk = 0; }
        /// <summary>kure: kopyanın eleme küresi (xyz yer, w yarıçap). Dolunca eklemez.</summary>
        internal void Ekle(in Matrix4x4 m, Vector4 renk, Vector4 kure) { if (N >= _x.Length) return; _x[N] = m; _r[N] = renk; _k[N++] = kure; }
        /// <summary>Son eklenenler bir hücre oldu.</summary>
        internal void HucreBitti()
        {
            if (N == _ilk) return; Vector3 a = _k[_ilk], b = a; float r = 0; for (int i = _ilk; i < N; i++) { Vector3 y = _k[i]; a = Vector3.Min(a, y); b = Vector3.Max(b, y); r = Mathf.Max(r, _k[i].w); }
            if (_hn == _bas.Length) { System.Array.Resize(ref _bas, _hn * 2); System.Array.Resize(ref _h, _hn * 2); }
            var o = (a + b) / 2; _bas[_hn] = _ilk; _h[_hn++] = new Vector4(o.x, o.y, o.z, (b - a).magnitude / 2 + r + Pay); _ilk = N;
        }
        /// <summary>Görünen sıradaki dilim. h, i: gezinme durumu (ilk çağrıda 0 ve -1). false: bitti.</summary>
        internal bool Sonraki(KameraSuzgeci f, ref int h, ref int i, out int bas, out int n)
        {
            while (h < _hn)
            {
                int son = h + 1 < _hn ? _bas[h + 1] : _ilk;
                if (i < 0) { ref var c = ref _h[h]; int s = f.Kure(c.x, c.y, c.z, c.w); if (s == 0) { h++; continue; } if (s == 2) { bas = _bas[h]; n = son - bas; h++; return true; } i = _bas[h]; }
                while (i < son) { ref var y = ref _k[i]; if (f.Kure(y.x, y.y, y.z, y.w) != 0) break; i++; }
                if (i >= son) { h++; i = -1; continue; }
                bas = i++; while (i < son) { ref var y = ref _k[i]; if (f.Kure(y.x, y.y, y.z, y.w) == 0) break; i++; } n = i - bas; return true;
            }
            bas = n = 0; return false;
        }
        internal void Sec(KameraSuzgeci f, OrnekListesi l) { l.Sifirla(); int h = 0, i = -1; while (Sonraki(f, ref h, ref i, out int b, out int n)) l.Ekle(_x, _r, b, n); }
    }
}
