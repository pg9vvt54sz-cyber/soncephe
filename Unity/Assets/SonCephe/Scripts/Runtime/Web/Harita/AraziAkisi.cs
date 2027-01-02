using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Büyük haritanın arazisi: 512 m'den 64 m'ye dörtlü ağaç. Kademe uzaklıkları web'in planındandır (buyuk.js plan): 2 m ızgara dibimizde, 4 m siperin kesildiği 170 m içinde, 8 m 1000 m'ye kadar, 16 m ötesi.
    /// Dört alt parça hazır olmadan üst parça kaldırılmaz; delik görünmez.
    /// </summary>
    internal sealed class AraziAkisi
    {
        const int Taban = 512;
        sealed class Parca : AkisIsi
        {
            internal AraziAkisi S; internal int D, I, J; internal Parca[] Alt; internal Parca Ust; internal Mesh Ag; internal MeshRenderer R; internal GameObject G; internal bool Gorunur; internal SiperBolgesi B; internal int Kesik = -1;
            internal double X0 => I * (double)(Taban >> D) - S._w / 2; internal double Z0 => J * (double)(Taban >> D) - S._w / 2;
            internal override void Hesapla() { T.Arazi.Kur(X0, Z0, (Taban >> D) / (double)AraziOrucu.N, B != null ? B.Paket : null, Kesik); }
            internal override bool Yukle()
            {
                var a = T.Arazi; Ag = new Mesh { name = "arazi", hideFlags = HideFlags.DontSave }; Ag.SetVertexBufferParams(a.Nv, Duzen); Ag.SetVertexBufferData(a.P, 0, 0, a.Nv * 3, 0, AgPaketi.Hizli); Ag.SetVertexBufferData(a.Nr, 0, 0, a.Nv * 4, 1, AgPaketi.Hizli);
                Ag.SetIndexBufferParams(a.Ni, IndexFormat.UInt16); Ag.SetIndexBufferData(a.I, 0, 0, a.Ni, AgPaketi.Hizli); float boy = Taban >> D; var sn = new Bounds(new Vector3(0, (a.EnAz + a.EnCok) / 2, 0), new Vector3(boy, a.EnCok - a.EnAz + .1f, boy)); Ag.subMeshCount = 1; Ag.SetSubMesh(0, new SubMeshDescriptor(0, a.Ni) { bounds = sn, vertexCount = a.Nv }, AgPaketi.Hizli); Ag.bounds = sn; Ag.UploadMeshData(true);
                G = new GameObject("arazi " + D) { hideFlags = HideFlags.DontSave }; G.transform.SetParent(S._kok, false); G.transform.localPosition = new Vector3((float)-a.Cx, (float)a.Cy, (float)a.Cz); G.AddComponent<MeshFilter>().sharedMesh = Ag; R = G.AddComponent<MeshRenderer>(); R.sharedMaterial = S._yakin; R.shadowCastingMode = ShadowCastingMode.Off; R.lightProbeUsage = LightProbeUsage.Off; R.reflectionProbeUsage = ReflectionProbeUsage.Off; R.enabled = false; Gorunur = false; return true;
            }
            internal override void Sil() { if (Ag != null) UnityEngine.Object.Destroy(Ag); if (G != null) UnityEngine.Object.Destroy(G); Ag = null; G = null; R = null; Gorunur = false; }
        }
        internal static readonly VertexAttributeDescriptor[] Duzen = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm16, 4, 1) };

        readonly AkisKuyrugu _k; readonly Transform _kok; readonly Material _yakin, _uzakM; readonly double _w; readonly int _n, _enIyi; readonly Parca[] _kokler; readonly List<Parca> _hepsi = new List<Parca>(256); readonly Func<double, double, SiperBolgesi> _bolge; readonly float[] _esik; int _sira; double _x, _z; float _hava; int _eksik;
        /// <param name="esik">Kademe d+1'e bölünme uzaklıkları (m): 512→256, 256→128, 128→64.</param>
        internal AraziAkisi(AkisKuyrugu k, Transform kok, Material yakin, Material uzak, AraziVeri a, float[] esik, Func<double, double, SiperBolgesi> bolge)
        {
            _k = k; _kok = kok; _yakin = yakin; _uzakM = uzak; _w = a.W; _n = Mathf.CeilToInt((float)(_w / Taban)); _esik = esik; _enIyi = esik.Length; _bolge = bolge; _kokler = new Parca[_n * _n];
            for (int j = 0; j < _n; j++) for (int i = 0; i < _n; i++) _kokler[j * _n + i] = Yap(0, i, j);
        }
        Parca Yap(int d, int i, int j, Parca ust = null) { var p = new Parca { S = this, D = d, I = i, J = j, Ust = ust }; _hepsi.Add(p); return p; }

        /// <summary>Web koordinatında kamera. true: istenen her parça hazır.</summary>
        internal bool Planla(double x, double z, float hava)
        {
            _x = x; _z = z; _hava = hava; _sira++; _eksik = 0;
            foreach (var p in _kokler) Sec(p, true);
            for (int i = _hepsi.Count - 1; i >= 0; i--)
            {
                var p = _hepsi[i]; bool g = p.Son == _sira && p.Durum == AkisIsi.Hazir && p.Gorunur; if (p.R != null) { if (p.R.enabled != g) p.R.enabled = g; if (g) { var m = Uz(p) > 100f ? _uzakM : _yakin; if (p.R.sharedMaterial != m) p.R.sharedMaterial = m; } }
                if (p.D > 0 && _sira - p.Son > 40) { _k.Birak(p); if (p.Durum == AkisIsi.Bos && p.Alt == null) { Ayir(p); _hepsi.RemoveAt(i); } }
            }
            return _eksik == 0;
        }
        void Ayir(Parca p) { foreach (var q in _hepsi) if (q.Alt != null) for (int i = 0; i < 4; i++) if (q.Alt[i] == p) { q.Alt[i] = null; if (q.Alt[0] == null && q.Alt[1] == null && q.Alt[2] == null && q.Alt[3] == null) q.Alt = null; return; } }
        float Uz(Parca p) { double b = Taban >> p.D, dx = Math.Max(Math.Max(p.X0 - _x, 0), _x - p.X0 - b), dz = Math.Max(Math.Max(p.Z0 - _z, 0), _z - p.Z0 - b), h = _hava * .5; return (float)Math.Sqrt(dx * dx + dz * dz + h * h); }

        // ciz: bu dal çizilecek (üst parça gösterilmiyor). Dönen: dalın tamamı hazır
        bool Hazirla(Parca p)
        {
            p.Son = _sira; if (p.Durum == AkisIsi.Hazir) return true; if (p.Durum == AkisIsi.Bos && _bolge != null && p.D >= 2 && p.B == null) { p.B = _bolge(p.X0 + 1, p.Z0 + 1); if (p.B != null) { if (!p.B.HazirMi) { p.B = null; _eksik++; return false; } p.Kesik = p.B.KesikBul(p.D == 3 ? 2 : 4, p.X0, p.Z0); } }
            _k.Iste(p, AcilMi(p) ? p.D == 1 ? Uz(p) * .01f - 9 : Uz(p) * .02f - 7 : Uz(p) * .3f + (3 - p.D) * 2); _eksik++; return false;
        }
        /// <summary>Çanakkale: hendek yalnız 128 m ve daha ince parçada kesiktir. Dört kardeş birden hazır olmadan kaba parça kalkmadığı için, üstü oyuncunun 70 m yakınında olan 256 ve 128 m'lik parçalar öne alınır; yerinde ince parçalar duruyorsa acil değildir.</summary>
        bool AcilMi(Parca p)
        {
            if (_bolge == null || p.D < 1 || p.D > 2 || p.Ust == null || Uz(p.Ust) >= SiperAkisi.AcilUz) return false; if (p.Alt == null) return true; foreach (var c in p.Alt) if (c == null || c.Durum != AkisIsi.Hazir) return true; return false;
        }
        bool Sec(Parca p, bool ciz)
        {
            float u = Uz(p); p.Gorunur = false;
            if (p.D < _enIyi && u < _esik[p.D])
            {
                if (p.Alt == null) p.Alt = new Parca[4]; bool tam = true;
                for (int q = 0; q < 4; q++) { if (p.Alt[q] == null) p.Alt[q] = Yap(p.D + 1, p.I * 2 + (q & 1), p.J * 2 + (q >> 1), p); if (!DalHazir(p.Alt[q])) tam = false; }
                if (tam) { p.Son = _sira; bool h = true; for (int q = 0; q < 4; q++) h &= Sec(p.Alt[q], ciz); return h; }
                Hazirla(p); if (p.Durum == AkisIsi.Hazir) { p.Gorunur = true; return true; }
                return false;
            }
            bool r = Hazirla(p); p.Gorunur = r;
            if (!r && p.Alt != null) { bool a = true; foreach (var c in p.Alt) a &= c != null && c.Durum == AkisIsi.Hazir; if (a) foreach (var c in p.Alt) { c.Son = _sira; c.Gorunur = true; } } // uzaklaşınca kaba parça hazır olana dek ince parçalar kalır
            return r;
        }
        // dalın en azından kendisi çizilebilir mi (yoksa istenir)
        bool DalHazir(Parca p) { p.Son = _sira; if (p.Durum == AkisIsi.Hazir) return true; if (p.D < _enIyi && Uz(p) < _esik[p.D] && p.Alt != null) { bool t = true; foreach (var c in p.Alt) t &= c != null && c.Durum == AkisIsi.Hazir; if (t) return true; } Hazirla(p); return false; }
        internal void Bosalt() { foreach (var p in _hepsi) _k.Birak(p); }
    }
}
