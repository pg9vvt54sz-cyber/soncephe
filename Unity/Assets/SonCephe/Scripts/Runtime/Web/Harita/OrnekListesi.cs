using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>Sık değişen kopyalar (kapı, cam, cam kırığı): sabit boylu diziler, GPU instancing ile çizim. Kare başına bellek ayırmaz.</summary>
    public sealed class OrnekListesi
    {
        const int Dilim = 511; static readonly int RenkNo = Shader.PropertyToID("_OrnekRenk");
        readonly Mesh _ag; readonly Material _m; readonly Matrix4x4[][] _d; readonly Vector4[][] _r; readonly MaterialPropertyBlock[] _b; readonly bool _golge; public int Sayi { get; private set; } public readonly int EnCok; bool _yeni;
        public OrnekListesi(Mesh ag, Material m, int enCok, bool golge = false)
        {
            _ag = ag; _m = m; EnCok = enCok; _golge = golge; int n = (enCok + Dilim - 1) / Dilim; _d = new Matrix4x4[n][]; _r = new Vector4[n][]; _b = new MaterialPropertyBlock[n];
            // Dizi boyu kopya sayısı kadardır: tek kopyalık yüzlerce liste her kamera hareketinde 511 renk göndermesin
            for (int i = 0; i < n; i++) { int boy = Mathf.Min(Dilim, enCok - i * Dilim); _d[i] = new Matrix4x4[boy]; _r[i] = new Vector4[boy]; _b[i] = new MaterialPropertyBlock(); }
        }
        public void Sifirla() { Sayi = 0; _yeni = true; }
        /// <summary>Kopya ekler; dolu listede -1. renk doğrusal.</summary>
        public int Ekle(in Matrix4x4 m, Vector4 renk) { if (Sayi >= EnCok) return -1; int i = Sayi++; _d[i / Dilim][i % Dilim] = m; _r[i / Dilim][i % Dilim] = renk; _yeni = true; return i; }
        /// <summary>m ve r dizilerinin bas'tan başlayan n kopyasını sırasıyla ekler (tek tek Ekle ile aynı sonuç).</summary>
        public void Ekle(Matrix4x4[] m, Vector4[] r, int bas, int n)
        {
            n = Mathf.Min(n, EnCok - Sayi); if (n <= 0) return; _yeni = true;
            while (n > 0) { int q = Sayi / Dilim, o = Sayi % Dilim, k = Mathf.Min(n, Dilim - o); System.Array.Copy(m, bas, _d[q], o, k); System.Array.Copy(r, bas, _r[q], o, k); Sayi += k; bas += k; n -= k; }
        }
        public void Yaz(int i, in Matrix4x4 m) { if (i >= 0 && i < Sayi) _d[i / Dilim][i % Dilim] = m; }
        public void Ciz(Bounds b, int katman) => Ciz(b, katman, _ag, _m, _golge ? ShadowCastingMode.On : ShadowCastingMode.Off, true);
        /// <summary>Aynı kopyaları verilen ağ ve malzemeyle çizer (çok malzemeli nesnenin parçaları).</summary>
        public void Ciz(Bounds b, int katman, Mesh ag, Material m, ShadowCastingMode golge, bool golgeAl)
        {
            if (Sayi == 0 || ag == null || m == null) return;
            for (int q = 0; q * Dilim < Sayi; q++)
            {
                if (_yeni) _b[q].SetVectorArray(RenkNo, _r[q]);
                Graphics.RenderMeshInstanced(new RenderParams(m) { worldBounds = b, matProps = _b[q], layer = katman, receiveShadows = golgeAl, shadowCastingMode = golge }, ag, 0, _d[q], Mathf.Min(Dilim, Sayi - q * Dilim));
            }
            _yeni = false;
        }
    }
}
