using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>Paraşüt: tek model, desenler ayrı doku. Karakterin köküne konur; paraşüt hareketini yürüten sistem her kare Guncelle ve Egim çağırır.</summary>
    [DisallowMultipleComponent]
    public sealed class ParasutGorunum : MonoBehaviour
    {
        const string Model = "Aksesuar/parasut";
        static readonly int Desen = Shader.PropertyToID("_Desen"), Kenar = Shader.PropertyToID("_Kenar"), IpRenk = Shader.PropertyToID("_IpRenk"), T = Shader.PropertyToID("_PT"), Ac = Shader.PropertyToID("_PAc"), Sol = Shader.PropertyToID("_PSol"), Sag = Shader.PropertyToID("_PSag"), Kap = Shader.PropertyToID("_PKap");
        readonly ParasutHesap _h = new ParasutHesap(); MaterialPropertyBlock _b; Transform _kok; Renderer[] _r; string _doku; bool _alindi; int _surum;
        public ParasutHesap.Hal Durum => _h.Durum;
        public bool Hazir { get; private set; }

        /// <param name="desen">haki, siyah, kum, lacivert, bayrak, turuncu, kelebek; bilinmeyen: haki</param>
        public async Task<bool> Kur(string desen)
        {
            int s = ++_surum; var k = await KarakterKatalog.Yukle(); if (k == null) return false; if (!k.parasutler.TryGetValue(desen ?? "", out var p)) p = k.parasutler["haki"];
            string ad = "KarakterDoku/" + p.doku; var kalip = _alindi ? null : await Icerik.Al<GameObject>(Model); var doku = await Icerik.Al<Texture2D>(ad);
            if (this == null || s != _surum) { if (kalip != null) Icerik.Birak<GameObject>(Model); if (doku != null) Icerik.Birak<Texture2D>(ad); return false; }
            if (!_alindi) { if (kalip == null) { if (doku != null) Icerik.Birak<Texture2D>(ad); return false; } _alindi = true; _kok = Instantiate(kalip, transform, false).transform; _r = _kok.GetComponentsInChildren<Renderer>(true); foreach (var r in _r) r.localBounds = new Bounds(new Vector3(0f, 4f, 0f), new Vector3(14f, 12f, 12f)); }
            if (_doku != null) Icerik.Birak<Texture2D>(_doku); _doku = doku != null ? ad : null;
            _b ??= new MaterialPropertyBlock(); if (doku != null) _b.SetTexture(Desen, doku); _b.SetVector(Kenar, p.kenar); _b.SetVector(IpRenk, p.ip); Hazir = true; Yaz(); return true;
        }

        public void Acil() { _h.Acil(); if (Hazir) Yaz(); }
        public void Kapan() => _h.Kapan();
        /// <param name="yon">-1 sol … 1 sağ</param><param name="fren">0…1</param>
        public bool Guncelle(float dt, float yon = 0f, float fren = 0f) { bool a = _h.Adim(dt, yon, fren); if (Hazir) Yaz(); return a; }
        /// <summary>Web'deki açılar (radyan): x öne, z yana. Omuz üstündeki askı noktası yerinde kalır.</summary>
        public void Egim(float x, float z, float dt)
        {
            _h.Egim(x, z, dt); if (_kok == null) return;
            float sx = Mathf.Sin(_h.EgimX / 2f), cx = Mathf.Cos(_h.EgimX / 2f), sz = Mathf.Sin(_h.EgimZ / 2f), cz = Mathf.Cos(_h.EgimZ / 2f);
            var q = WebKoordinat.Donus(sx * cz, -sx * sz, cx * sz, cx * cz);   // three.js Euler XYZ, y = 0
            _kok.localRotation = q; _kok.localPosition = new Vector3(0f, 1.5f, 0f) - q * new Vector3(0f, 1.5f, 0f);
        }

        void Yaz()
        {
            bool ac = _h.Durum != ParasutHesap.Hal.Kapali; _b.SetFloat(T, _h.Saat); _b.SetFloat(Ac, _h.Ac); _b.SetFloat(Kap, Mathf.Min(1f, _h.Kap)); _b.SetFloat(Sol, _h.Sol); _b.SetFloat(Sag, _h.Sag);
            foreach (var r in _r) { if (r.enabled != ac) r.enabled = ac; if (ac) r.SetPropertyBlock(_b); }
        }
        void OnDestroy() { _surum++; if (_alindi) Icerik.Birak<GameObject>(Model); if (_doku != null) Icerik.Birak<Texture2D>(_doku); }
    }
}
