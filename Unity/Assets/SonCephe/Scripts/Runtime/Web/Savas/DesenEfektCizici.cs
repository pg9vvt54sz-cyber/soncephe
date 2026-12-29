using System.Collections.Generic;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Desen efektleri (efekt50.js efekt50Kur): öldürenin aletinin deseninden öldürme gösterisi ve vurulan kişide küçük isabet parçaları.
    /// Aynı anda en çok 4 öldürme + 6 isabet, 330 parça, tek çizim çağrısı.
    /// </summary>
    public sealed class DesenEfektCizici : IEfektYazici
    {
        const int N = 330;
        struct Suren { public EfektBilgi e; public Vector3 p; public double t, s; }
        readonly EfektAgi _ag; readonly Dictionary<string, int> _goz; readonly List<Suren> _l = new List<Suren>(4), _i = new List<Suren>(6); readonly Dictionary<string, Vector4[]> _renk = new Dictionary<string, Vector4[]>();
        Vector3 _sag = Vector3.right, _ileri = Vector3.forward, _p; Vector4[] _r; int _n;
        public int Sayi => _n;
        public DesenEfektCizici(Material m, Dictionary<string, int> goz, Transform e) { _goz = goz; _ag = new EfektAgi("DesenEfekti", m, N, EfektAgi.Dortgen, e); }

        Vector4[] Renk(EfektBilgi e) { if (_renk.TryGetValue(e.id, out var r)) return r; r = new Vector4[3]; for (int i = 0; i < 3; i++) r[i] = e.renk[Mathf.Min(i, e.renk.Length - 1)].linear; return _renk[e.id] = r; }

        /// <summary>Öldürme efekti. yer: ölenin ayağı. Desenin efekti yoksa ya da 260 m'den uzaksa false.</summary>
        public bool Oldurme(Vector3 yer, string desen, Vector3 kamera)
        {
            var e = DesenVeri.Efekt(desen); float u = Vector3.Distance(yer, kamera); if (e == null || u > 260f) return false;
            if (_l.Count >= 4) _l.RemoveAt(0);
            _l.Add(new Suren { e = e, p = yer, s = EfektHareketi.SureBul(desen) }); if (u < 160f && !EfektHareketi.Kelebekli(desen)) VitrinSahnesi.Oynat(desen, yer, kamera); return true;
        }
        /// <summary>İsabet efekti: vurulan kişinin üstünde.</summary>
        public bool Isabet(Vector3 yer, string desen, Vector3 kamera) { var e = DesenVeri.Efekt(desen); if (e == null || Vector3.Distance(yer, kamera) > 130f) return false; if (_i.Count >= 6) _i.RemoveAt(0); _i.Add(new Suren { e = e, p = yer, s = EfektHareketi.IsabetSuresi }); return true; }

        public void Kare(float dt, Transform kam, bool az)
        {
            if (_l.Count == 0 && _i.Count == 0) { _ag.Acik = false; _n = 0; return; }
            Vector3 k = Vector3.zero; if (kam != null) { k = kam.position; _sag = kam.right; _sag.y = 0f; _sag = _sag.sqrMagnitude > 1e-6f ? _sag.normalized : Vector3.right; _ileri = Vector3.Cross(_sag, Vector3.up); }
            Ilerle(_l, dt); Ilerle(_i, dt); _n = 0; double oran = az ? .6 : 1;
            for (int i = 0; i < _l.Count; i++) { var s = _l[i]; _p = s.p; _r = Renk(s.e); EfektHareketi.Kare(s.e, s.t, this, Vector3.Distance(s.p, k) > 60f ? oran * .5 : oran); }
            for (int i = 0; i < _i.Count; i++) { var s = _i[i]; _p = s.p; _r = Renk(s.e); EfektHareketi.Isabet(s.e, s.t, this); }
            _ag.Gonder(_n); _ag.Acik = _n > 0;
        }
        static void Ilerle(List<Suren> l, float dt) { for (int i = l.Count - 1; i >= 0; i--) { var s = l[i]; s.t += dt / s.s; if (s.t >= 1) l.RemoveAt(i); else l[i] = s; } }

        void IEfektYazici.Yaz(in EfektParcasi o)
        {
            if (_n >= N || !_goz.TryGetValue(o.goz, out int g)) return;
            Vector3 p = _p; p.y += (float)o.y;
            if (o.k == 1) p += _sag * (float)o.x + _ileri * (o.on ? .12f : -(float)o.z); else { p.x -= (float)o.x; p.z += (float)o.z; }   // amblem 12 cm arkada, dik parçalar kameraya doğru sıralı
            Vector4 a = _r[o.c]; if (o.c == 1) a = Vector4.LerpUnclamped(a, _r[0], .55f); a.w = (float)o.a; var b = _r[1]; b.w = o.q;
            _ag.Yaz(_n++, new Vector4(p.x, p.y, p.z, (float)o.r), new Vector4((float)(o.s * o.e), (float)(o.s * o.u), o.m, g), a, b);
        }
        public void Temizle() { _l.Clear(); _i.Clear(); _n = 0; _ag.Acik = false; VitrinSahnesi.Birak(); }
    }
}
