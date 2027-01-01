using SonCephe.Web.Arac;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>Lobide karakterin solunda duran araç: oyuncunun seçtiği (Oturum.LobiArac). Yeri ve boyu ekran ölçüsünden (LobiOlcu) gelir; envanter ve karakter sayfasında da solda, kamera yaklaşsa bile ekranın aynı yerinde durur.</summary>
    public sealed partial class LobiSahnesi
    {
        const float LobiAracYon = .98f; string _lobiArac = ""; AracGorunum _lobiAracG; int _lobiAracS; double _lobiAracT; Transform _lobiGolge; Mesh _lobiGolgeAg; Material _lobiGolgeM; Texture2D _lobiGolgeD;
        public bool AracHazir => _lobiAracG != null;

        /// <summary>Seçim değiştiyse yenisini yükler. Araç paketi inmemişse model gelmez; 10 saniyede bir yeniden denenir.</summary>
        void LobiAracBak()
        {
            if (_o == null || Is == null || Is.Hesap.Bilgi == null || !KarakterKatalogHazir) return; string ad = _o.LobiArac;
            if (ad == _lobiArac && (_lobiAracG != null || Time.unscaledTimeAsDouble < _lobiAracT)) return; LobiAracKoy(ad);
        }
        static bool KarakterKatalogHazir => Karakter.KarakterKatalog.Hazir != null;
        async void LobiAracKoy(string ad)
        {
            bool vardi = _lobiAracG != null; LobiAracBirak(); _lobiArac = ad; _lobiAracT = Time.unscaledTimeAsDouble + 10; int s = _lobiAracS; var a = await AracGorunum.Olustur(ad, null); if (a == null) { if (vardi && this != null) Duyur(); return; } if (this == null || s != _lobiAracS) { Destroy(a.gameObject); return; }
            _lobiAracG = a; a.Vitrin(); a.transform.SetParent(_kok, false); GolgeKur(); LobiAracYer(); LobiAracGoster(); Duyur();
        }
        void LobiAracBirak() { _lobiAracS++; if (_lobiAracG != null) Destroy(_lobiAracG.gameObject); _lobiAracG = null; if (_lobiGolge != null) _lobiGolge.gameObject.SetActive(false); }
        void LobiAracGoster() { bool v = _gor && (_bolum == null || _aracAd == null); if (_lobiAracG != null && _lobiAracG.gameObject.activeSelf != v) _lobiAracG.gameObject.SetActive(v); if (_lobiGolge != null) _lobiGolge.gameObject.SetActive(v && _lobiAracG != null); }
        /// <summary>Kişi sayısı ya da ekran değişince araç ekranın aynı yerinde kalır.</summary>
        void LobiAracYer()
        {
            if (_lobiAracG == null || _y == null) return; var o = new LobiOlcu(_y); var b = _lobiAracG.Bilgi; bool sf = _bolum != null; var k = _d.KameraYeri(sf ? _v : _hv); _d.Zemin(k, sf ? o.SayfaAracX : o.AracX, sf ? o.SayfaAracY : o.AracY, out double x, out double z, out double m);
            float c = Mathf.Abs(Mathf.Cos(LobiAracYon)), s = Mathf.Abs(Mathf.Sin(LobiAracYon)), en = b.boy * s + b.en * c, ol = Mathf.Min((sf ? o.SayfaAracEn : o.AracEn) / ((float)m * en), (sf ? o.SayfaAracBoy : o.AracBoy) / ((float)m * b.yuk)), y0 = 0f; if (b.tip == "motor") ol *= .9f;
            if (sf) { float q = Mathf.Min(1f, 7.5f / (float)(k.z - z)); x = k.x + (x - k.x) * q; z = k.z + (z - k.z) * q; y0 = (float)k.y * (1f - q); ol *= q; }   // uzaktaki araç kamera yönünde yaklaştırılır: ekrandaki görüntüsü aynı kalır, çizim uzaklığının dışına düşmez
            var t = _lobiAracG.transform; t.localScale = Vector3.one * ol; t.localPosition = WebKoordinat.Nokta((float)x, y0, (float)z); t.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(LobiAracYon), 0f);
            if (_lobiGolge != null) { _lobiGolge.localPosition = WebKoordinat.Nokta((float)x, y0 + .006f, (float)z); _lobiGolge.localRotation = t.localRotation; _lobiGolge.localScale = new Vector3(b.en * ol * 1.34f, 1f, b.boy * ol * 1.16f); }
        }
        /// <summary>Gövdenin altındaki yumuşak temas gölgesi (ıslak zeminde araç havada durmasın).</summary>
        void GolgeKur()
        {
            if (_lobiGolge != null || _golge == null) return; const int N = 48; _lobiGolgeD = new Texture2D(N, N, TextureFormat.RGBA32, false, true) { name = "LobiAracGolge", hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp }; var p = new Color32[N * N];
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float u = Mathf.Abs((i + .5f) / N * 2f - 1f), v = Mathf.Abs((j + .5f) / N * 2f - 1f), a = (1f - Mathf.SmoothStep(.55f, 1f, u)) * (1f - Mathf.SmoothStep(.7f, 1f, v)); p[j * N + i] = new Color32(0, 0, 0, (byte)(a * 255f)); }
            _lobiGolgeD.SetPixels32(p); _lobiGolgeD.Apply(false, true);
            _lobiGolgeM = new Material(_golge) { hideFlags = HideFlags.DontSave, renderQueue = 2910 }; _lobiGolgeM.SetFloat("_Temas", 1f); _lobiGolgeM.SetColor("_BaseColor", new Color(0f, 0f, 0f, .8f)); _lobiGolgeM.SetTexture("_BaseMap", _lobiGolgeD);
            _lobiGolgeAg = new Mesh { name = "LobiAracGolge", hideFlags = HideFlags.DontSave, vertices = new[] { new Vector3(-.5f, 0f, -.5f), new Vector3(-.5f, 0f, .5f), new Vector3(.5f, 0f, .5f), new Vector3(.5f, 0f, -.5f) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; _lobiGolgeAg.RecalculateBounds();
            var o = new GameObject("LobiAracGolge"); o.transform.SetParent(_kok, false); o.AddComponent<MeshFilter>().sharedMesh = _lobiGolgeAg; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = _lobiGolgeM; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; _lobiGolge = o.transform;
        }
        void LobiGolgeBirak() { if (_lobiGolgeAg != null) Destroy(_lobiGolgeAg); if (_lobiGolgeM != null) Destroy(_lobiGolgeM); if (_lobiGolgeD != null) Destroy(_lobiGolgeD); }
    }
}
