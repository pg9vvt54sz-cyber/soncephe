using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Duruşun ataleti: gövdenin hareketi bir karede değişince (zıplama, iniş, tırmanma, yatma, ölüm) çizilen gövde eski hızıyla sürer ve ~0,2 saniyede yeni hareketin üstüne oturur; iki klibi üst üste karıştırmaz, ayak ve kol savrulmaz.
    /// Yalnız çizilen gövdeyi yumuşatır: karakterin yeri, hızı ve çubuğa tepkisi değişmez. Geçiş yokken hiçbir kemiğe yazmaz.
    /// </summary>
    public sealed class PozAtalet
    {
        /// <summary>Karşılaştırma için kapatılabilir (film sınaması).</summary>
        public static bool Acik = true;
        /// <summary>Farkın yarıya indiği süre (sn).</summary>
        public const float Yari = .05f; const float Sonum = 4f * .6931472f / Yari * .5f;
        const float EnHiz = 16f; // rad/sn
        readonly int _n; readonly Quaternion[] _hed, _gor; readonly Vector3[] _hv, _gv, _o, _ov; Vector3 _hp, _gp, _hpv, _gpv, _po, _pov; int _kare; bool _sonra, _gec; float _bek;
        /// <summary>Şu an bir geçiş yumuşatılıyor.</summary>
        public bool Suruyor { get; private set; }

        public PozAtalet(int n) { _n = n; _hed = new Quaternion[n]; _gor = new Quaternion[n]; _hv = new Vector3[n]; _gv = new Vector3[n]; _o = new Vector3[n]; _ov = new Vector3[n]; }
        public void Sifirla() { _kare = 0; Suruyor = _sonra = _gec = false; _bek = 0f; }
        /// <summary>Bu karede yeni bir harekete geçildi (HareketAnimator).</summary>
        public void Gecis() => _gec = true;

        /// <summary>k: kemikler (0 kalça), ham pozda. yeni: Animator bu karede yazdı mı (uzaktakiler seyrek yazılır).</summary>
        public void Kare(Transform[] k, bool yeni, float dt)
        {
            if (!Acik || dt <= 0f) return; if (!yeni && _kare > 0) { _bek += dt; if (!Suruyor) return; } float vdt = dt + (yeni ? _bek : 0f); bool gec = _gec && yeni && _kare > 1; if (yeni) _gec = false;
            if (yeni)
            {
                _bek = 0f; var p = k[0].localPosition; _hpv = _kare > 0 ? (p - _hp) / vdt : Vector3.zero; _hp = p;
                for (int i = 0; i < _n; i++)
                {
                    if (k[i] == null) continue; var q = k[i].localRotation; var v = _kare > 0 ? Log(q * Quaternion.Inverse(_hed[i])) / vdt : Vector3.zero; _hed[i] = q; _hv[i] = v;
                }
                if (_kare < 2) _kare++;
            }
            if (gec)
            {   // çizilen poz kendi hızıyla sürer; yeni hareketle arasındaki fark bu karede ölçülür
                _po = _gp + _gpv * dt - _hp; _pov = _gpv; for (int i = 0; i < _n; i++) if (k[i] != null) { _o[i] = Log(Us(_gv[i] * dt) * _gor[i] * Quaternion.Inverse(_hed[i])); _ov[i] = _gv[i]; } Suruyor = _sonra = true;
            }
            else if (Suruyor)
            {
                if (_sonra && yeni) { _sonra = false; _pov -= _hpv; for (int i = 0; i < _n; i++) _ov[i] = Vector3.ClampMagnitude(_ov[i] - _hv[i], EnHiz); }
                float x = Mathf.Exp(-Sonum * dt), en = 0f; { var j = _pov + _po * Sonum; _po = x * (_po + j * dt); _pov = x * (_pov - j * (Sonum * dt)); }
                for (int i = 0; i < _n; i++) { var j = _ov[i] + _o[i] * Sonum; _o[i] = x * (_o[i] + j * dt); _ov[i] = x * (_ov[i] - j * (Sonum * dt)); en = Mathf.Max(en, _o[i].sqrMagnitude + _ov[i].sqrMagnitude * .0004f); }
                if (en < 9e-6f && _po.sqrMagnitude < 1e-10f) Suruyor = false;
            }
            if (!Suruyor) { _gp = _hp; _gpv = _hpv; for (int i = 0; i < _n; i++) { _gor[i] = _hed[i]; _gv[i] = _hv[i]; } return; }
            var y = _hp + _po; _gpv = (y - _gp) / dt; _gp = y; k[0].localPosition = y;
            for (int i = 0; i < _n; i++) { if (k[i] == null) continue; var q = Us(_o[i]) * _hed[i]; _gv[i] = Vector3.ClampMagnitude(Log(q * Quaternion.Inverse(_gor[i])) / dt, EnHiz); _gor[i] = q; k[i].localRotation = q; }
        }

        /// <summary>Dönüşün vektörü (eksen × açı, rad), kısa yoldan.</summary>
        public static Vector3 Log(Quaternion q) { float w = q.w, t = q.w < 0f ? -1f : 1f, s = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z); if (s < 1e-6f) return new Vector3(q.x, q.y, q.z) * (2f * t); float a = 2f * Mathf.Atan2(s, w * t) * t / s; return new Vector3(q.x * a, q.y * a, q.z * a); }
        public static Quaternion Us(Vector3 v) { float a = v.magnitude; if (a < 1e-6f) return new Quaternion(v.x * .5f, v.y * .5f, v.z * .5f, 1f); float s = Mathf.Sin(a * .5f) / a; return new Quaternion(v.x * s, v.y * s, v.z * s, Mathf.Cos(a * .5f)); }
    }
}
