using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Namlu alevi ve uçan mermi izi (ates.js): sahne başına iki çizim; ateş yokken hiç çizilmez.</summary>
    public sealed class AtesGorseli
    {
        public const int Alev = 20, Iz = 40; const float ALEV_SN = .062f, HIZ = 520f, KUYRUK = .10f;
        readonly EfektAgi _al, _iz; float _z = 1f, _bitA, _bitI; int _ya, _yi;
        public AtesGorseli(Material alev, Material iz, Transform e) { _al = new EfektAgi("NamluAlevi", alev, Alev, EfektAgi.Kare(0f, 1f, 2f), e); _iz = new EfektAgi("MermiIzi", iz, Iz, EfektAgi.Dortgen, e); _al.Bosalt(); _iz.Bosalt(); }

        /// <summary>p namlu ucu, d birim yön, k büyüklük.</summary>
        public void AlevAt(Vector3 p, Vector3 d, float k, bool pembe) { _al.Yaz(_ya++ % Alev, new Vector4(p.x, p.y, p.z, _z), new Vector4(d.x, d.y, d.z, k), new Vector4(Random.value + (pembe ? 2f : 0f), 1f, 0f, 0f), default); _bitA = _z + ALEV_SN; _al.Acik = true; }
        public void Mermi(Vector3 a, Vector3 b, Color dogrusal)
        {
            float L = Vector3.Distance(a, b); if (L < 1.2f) return;
            _iz.Yaz(_yi++ % Iz, new Vector4(a.x, a.y, a.z, _z), new Vector4(b.x, b.y, b.z, L), dogrusal, default); _bitI = Mathf.Max(_bitI, _z + L / HIZ + KUYRUK); _iz.Acik = true;
        }
        public void Kare(float dt)
        {
            if (!_al.Acik && !_iz.Acik) return;
            _al.Gonder(); _iz.Gonder(); _z += dt; _al.Zaman = _z; _iz.Zaman = _z; if (_z > _bitA) _al.Acik = false; if (_z > _bitI) _iz.Acik = false;
            if (!_al.Acik && !_iz.Acik && _z > 900f) { _z = 1f; _bitA = _bitI = 0f; _al.Bosalt(); _iz.Bosalt(); }
        }
        public void Temizle() { _al.Acik = _iz.Acik = false; _bitA = _bitI = 0f; }
    }
}
