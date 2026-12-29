using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>Etek ve kuyruk kumaşının rüzgârı: hareketin tersine, yay-sönüm gecikmeli (kostum50.js › kumasKur). Dünya ekseninde; motor nesnesi kullanmaz.</summary>
    public sealed class KumasYayi
    {
        Vector3 _son, _hiz, _rv; bool _ilk = true;
        public Vector3 Ruzgar { get; private set; }
        /// <summary>Çırpınma gücü (hızla artar).</summary>
        public float Cirpinma { get; private set; } = .02f;

        public void Sifirla() => _ilk = true;

        public void Adim(Vector3 kalca, float dt, bool arac, bool yuzme)
        {
            if (dt <= 0f) return;
            dt = Mathf.Min(.05f, dt);
            if (_ilk || (kalca - _son).sqrMagnitude > 9f) { _son = kalca; _hiz = Vector3.zero; Ruzgar = Vector3.zero; _rv = Vector3.zero; _ilk = false; }
            var w = (kalca - _son) / dt; _son = kalca;
            _hiz += (w - _hiz) * (1f - Mathf.Exp(-dt * 14f));
            float h = Mathf.Sqrt(_hiz.sqrMagnitude), k = arac ? 0f : -(yuzme ? .55f : .17f) / (1f + h * .10f);
            var hedef = _hiz * k; float son = Mathf.Exp(-dt * 4f); var r = Ruzgar;
            for (int i = 0; i < 2; i++) { _rv = (_rv + (hedef - r) * (90f * dt / 2f)) * son; r += _rv * (dt / 2f); }
            float b = Mathf.Sqrt(r.sqrMagnitude); if (b > 1.9f) r *= 1.9f / b;
            Ruzgar = r; Cirpinma = .02f + Mathf.Min(.07f, h * .009f);
        }
    }
}
