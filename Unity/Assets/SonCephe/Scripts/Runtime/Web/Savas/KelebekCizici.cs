using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Kristal kelebekler (kelebek.js): öldürme sahnesi (Kelebek Kraliçesi, Pembe Cabrio), anlık savrulma ve bir nesnenin çevresinde dönen halka. Bütün kelebekler tek çizim çağrısıdır.
    /// </summary>
    public sealed class KelebekCizici
    {
        const int SAHNE = 2, HALKA = 9;
        sealed class Sahne { public Vector3 p; public float yon; public double t; public bool acik; }
        sealed class Donen { public Transform kok; public float r, y, boy; public int n; public double t; }
        struct Gecikmis { public float sn; public Action is_; }
        readonly EfektAgi _ag; readonly KelebekSavrulma _s; readonly Sahne[] _sh = { new Sahne(), new Sahne() }; readonly List<Donen> _h = new List<Donen>(); readonly List<Gecikmis> _g = new List<Gecikmis>(12); int _n; float _z;
        public int Sayi => _n;
        public KelebekCizici(Material m, bool az, Transform e)
        {
            // iki kanat + gövde: doku img/rp/kelebek.webp (sol kanat 180, gövde 60 / 240)
            var k = new EfektKosesi[12]; void Ekle(int o, float x0, float x1, float u0, float u1, float s) { for (int j = 0; j < 4; j++) { bool sag = j == 1 || j == 2; float h = j > 1 ? 1f : 0f; k[o + j] = new EfektKosesi { k = new Vector3(sag ? x1 : x0, (h - .5f) * 1.55f, s), uv = new Vector2(sag ? u1 : u0, h) }; } }
            Ekle(0, -1.06f, 0f, 0f, .75f, -1f); Ekle(4, 1.06f, 0f, 0f, .75f, 1f); Ekle(8, -.176f, .176f, .75f, 1f, 0f);
            _s = new KelebekSavrulma(az ? 12 : 26); _ag = new EfektAgi("Kelebekler", m, SAHNE * KelebekHareketi.SahneSayisi + 26 + 6 * HALKA, k, e);
        }
        public void Sac(Vector3 p, int n, float boy, float hiz, float sure, float yay) => _s.Sac(p, n, boy, hiz, sure, yay);
        public void Sonra(float sn, Action is_) { if (_g.Count < 12) _g.Add(new Gecikmis { sn = sn, is_ = is_ }); }
        public void Oldurme(Vector3 yer, Vector3 kamera) { var s = !_sh[0].acik ? _sh[0] : !_sh[1].acik ? _sh[1] : _sh[0].t > _sh[1].t ? _sh[0] : _sh[1]; s.p = yer; s.t = 0; s.acik = true; s.yon = Mathf.Atan2(-(kamera.x - yer.x), kamera.z - yer.z); }
        /// <summary>Nesnenin çevresinde dönen kelebekler; kok yok olunca ya da HalkaBirak ile biter.</summary>
        public void Halka(Transform kok, int n, float r, float y, float boy) { HalkaBirak(kok); if (_h.Count < 6 && kok != null) _h.Add(new Donen { kok = kok, n = Mathf.Min(n, HALKA), r = r, y = y, boy = boy }); }
        public void HalkaBirak(Transform kok) { for (int i = _h.Count - 1; i >= 0; i--) if (_h[i].kok == null || _h[i].kok == kok) _h.RemoveAt(i); }

        void Yaz(in Kelebek k, Vector3 kok, float yon)
        {
            if (k.a < .01 || k.boy == 0 || _n >= _ag.EnCok) return; float x = (float)k.x, z = (float)k.z; if (yon != 0f) { float c = Mathf.Cos(yon), s = Mathf.Sin(yon), a = x * c + z * s; z = -x * s + z * c; x = a; }
            _ag.Yaz(_n++, new Vector4(kok.x - x, kok.y + (float)k.y, kok.z + z, (float)k.boy), new Vector4((float)k.yon + yon, (float)k.evre, (float)k.hiz, (float)k.a), default, default);
        }

        public void Kare(float dt)
        {
            for (int i = _g.Count - 1; i >= 0; i--) { var g = _g[i]; g.sn -= dt; if (g.sn > 0f) { _g[i] = g; continue; } _g.RemoveAt(i); g.is_(); }
            _n = 0; _s.Kare(dt); _z = (_z + dt) % 600f;
            for (int j = 0; j < SAHNE; j++) { var s = _sh[j]; if (!s.acik) continue; s.t += dt / 2.6; if (s.t >= 1) { s.acik = false; continue; } for (int i = 0; i < KelebekHareketi.SahneSayisi; i++) Yaz(KelebekHareketi.Sahne(i, s.t), s.p, s.yon); }
            for (int i = 0; i < _s.Sayi; i++) { ref var k = ref _s[i]; if (k.t < 0) continue; Yaz(new Kelebek { x = -k.x, y = k.y, z = k.z, boy = k.b * Math.Min(1, k.t * 7), yon = Math.Atan2(-k.vx, k.vz), evre = k.e, hiz = k.h, a = Math.Min(1, (k.T - k.t) * 2.6) }, Vector3.zero, 0f); }
            for (int j = _h.Count - 1; j >= 0; j--) { var h = _h[j]; if (h.kok == null) { _h.RemoveAt(j); continue; } if (!h.kok.gameObject.activeInHierarchy) continue; h.t = (h.t + dt) % 3600; float yon = WebKoordinat.WebYon(h.kok.eulerAngles.y); for (int i = 0; i < h.n; i++) Yaz(KelebekHareketi.Halka(i, h.t, h.r, h.y, h.boy), h.kok.position, yon); }
            if (_n == 0) { _ag.Acik = false; return; }
            _ag.Zaman = _z; _ag.Gonder(_n); _ag.Acik = true;
        }
        public void Temizle() { _s.Temizle(); _g.Clear(); _h.Clear(); foreach (var s in _sh) s.acik = false; _ag.Acik = false; _n = 0; }
    }
}
