using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Duman, toz, parlama ve sis yumağı (game.js sprite, updateFx): tek çizim, sınır dolunca en eskisi söner. Uzaktan yakına sıralanır.</summary>
    public sealed class DumanHavuzu
    {
        struct Parca { public Vector3 p; public float boy, t, omur, buyu, yuksel, saydam, don; public Color r; public bool parlak; }
        readonly EfektAgi _ag; readonly Parca[] _p; readonly int[] _sira; readonly float[] _uz; int _n, _sis; readonly int _enCok; readonly bool _zayif; readonly Vector4[] _sa, _sb; readonly float[] _sd;
        public int Sayi => _n;
        /// <summary>enCok: aynı anda görünen parça (zayıf 70, orta 130, güçlü 240). Sis yumakları ayrı 80 yer tutar.</summary>
        public DumanHavuzu(Material m, int enCok, Transform e) { _enCok = enCok; _zayif = enCok <= 70; _p = new Parca[enCok]; int T = enCok + 80; _sira = new int[T]; _uz = new float[T]; _sa = new Vector4[80]; _sb = new Vector4[80]; _sd = new float[80]; _ag = new EfektAgi("Duman", m, T, EfektAgi.Dortgen, e); }

        /// <summary>renk ekran (sRGB) rengidir. parlak: toplamalı ışık parlaması. buyu: saniyede büyüme oranı.</summary>
        public void Ekle(Vector3 yer, float boy, float omur, Color renk, float buyu = 0f, float yuksel = 0f, bool parlak = false, float saydam = 1f)
        {
            int i = _n; if (_n < _enCok) _n++; else { i = 0; float en = -1f; for (int j = 0; j < _n; j++) { float g = _p[j].omur - _p[j].t; if (g > en) { en = g; i = j; } } }
            if (_zayif && omur > .3f && (yer - _kam).sqrMagnitude > 6400f) omur *= .6f;
            _p[i] = new Parca { p = yer, boy = boy, t = omur, omur = omur, buyu = buyu, yuksel = yuksel, saydam = saydam, r = renk.linear, parlak = parlak, don = 0f };
        }
        Vector3 _kam;
        /// <summary>Bu karede çizilecek sis yumağı (SisYonetici her kare yazar).</summary>
        internal void Sis(Vector3 yer, float boy, float saydam, float ton, float aci) { if (_sis >= _sa.Length || saydam <= .002f) return; _sa[_sis] = new Vector4(yer.x, yer.y, yer.z, boy); _sb[_sis] = new Vector4(ton, ton, ton, saydam); _sd[_sis++] = aci; }

        public void Kare(float dt, Transform kam)
        {
            Vector3 il = Vector3.forward; if (kam != null) { _kam = kam.position; il = kam.forward; }
            for (int i = _n - 1; i >= 0; i--) { ref var q = ref _p[i]; q.t -= dt; if (q.t <= 0f) { _p[i] = _p[--_n]; continue; } q.p.y += q.yuksel * dt; q.boy *= 1f + q.buyu * dt; }
            int T = _n + _sis; if (T == 0) { _ag.Acik = false; return; }
            for (int i = 0; i < T; i++) { Vector3 p = i < _n ? _p[i].p : (Vector3)_sa[i - _n]; _sira[i] = i; _uz[i] = -Vector3.Dot(p - _kam, il); }
            for (int i = 1; i < T; i++) { int s = _sira[i]; float u = _uz[s]; int j = i - 1; while (j >= 0 && _uz[_sira[j]] > u) { _sira[j + 1] = _sira[j]; j--; } _sira[j + 1] = s; }
            for (int i = 0; i < T; i++)
            {
                int s = _sira[i];
                if (s >= _n) { s -= _n; _ag.Yaz(i, _sa[s], _sb[s], new Vector4(2f, _sd[s], 0f, 0f), default); continue; }
                ref var q = ref _p[s]; _ag.Yaz(i, new Vector4(q.p.x, q.p.y, q.p.z, q.boy), new Vector4(q.r.r, q.r.g, q.r.b, q.saydam * q.t / q.omur), new Vector4(q.parlak ? 1f : 0f, q.don, 0f, 0f), default);
            }
            _ag.Gonder(T); _ag.Acik = true; _sis = 0;
        }
        public void Temizle() { _n = _sis = 0; _ag.Acik = false; }
    }
}
