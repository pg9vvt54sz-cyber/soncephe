using System;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Omuz füzesinin uçuşu, araması ve kilidi (web/fuzeatar52.js). Hedef: araç numarası, -1 yok.</summary>
    public static class FuzeMotoru
    {
        /// <summary>Güdüm: yön hedefe saniyede en çok <c>don</c> radyan döner.</summary>
        public static Vector3 Gudum(Vector3 d, Vector3 yer, Vector3 hedef, float dt)
        {
            var h = hedef - yer; if (h.sqrMagnitude < 1e-8f) return d; h.Normalize();
            double c = Math.Max(-1, Math.Min(1, (double)d.x * h.x + (double)d.y * h.y + (double)d.z * h.z)), ac = Math.Acos(c); if (ac < 1e-3) return d;
            double k = Math.Min(1, SilahVeri.Fuze.don * dt / ac), s = Math.Sin(ac); if (k >= 1 || s < 1e-6) return k >= 1 ? h : d;
            return (d * (float)(Math.Sin((1 - k) * ac) / s) + h * (float)(Math.Sin(k * ac) / s)).normalized;
        }
        /// <summary>İki yön arasındaki açı (radyan).</summary>
        public static float Aci(Vector3 a, Vector3 b) => (float)Math.Acos(Math.Max(-1, Math.Min(1, (double)a.x * b.x + (double)a.y * b.y + (double)a.z * b.z)));
    }

    public enum FuzeIstek { Yok, At, KilitYok }

    /// <summary>Arama ve kilit: dokunup bırakınca düz atar; basılı tutunca hedef arar, kilitlenince bırakınca güdümlü atar. Dürbünde kilit kendiliğinden kurulur, basınca atar.</summary>
    public sealed class FuzeKilidi
    {
        /// <summary>hedef(no, önceki hedef mi): aday arama çağıranındır. Dönüş -1: yok.</summary>
        public Func<int, bool, int> Aday; public Action<int> Bildir; public Action<float, float> Bip;
        public int Hedef { get; private set; } = -1; public double Sure { get; private set; } public bool Kilitli { get; private set; } public bool Ariyor { get; private set; }
        int _yol = -1, _bas; double _basT, _bak, _bip;

        public FuzeIstek Tetik(double dt, bool basili, bool durbun)
        {
            if (basili && _bas == 0) { _bas = 1; _basT = 0; if (durbun) { _bas = 2; return FuzeIstek.At; } }
            else if (basili) _basT += dt;
            else if (_bas != 0) { int b = _bas; _bas = 0; if (b == 1 && !durbun) { if (Kilitli || _basT < .28) return FuzeIstek.At; if (Hedef >= 0) return FuzeIstek.KilitYok; } }
            return FuzeIstek.Yok;
        }
        /// <summary>elde: füzeatar elde ve kullanılabilir; dolu: namluda füze var, doldurulmuyor.</summary>
        public void Kare(double dt, bool elde, bool dolu, bool durbun)
        {
            if (!elde) _bas = 0; Ariyor = elde && dolu && (durbun || (_bas == 1 && _basT > .2));
            if (!Ariyor) { Birak(); _bip = 0; return; }
            if ((_bak -= dt) <= 0) { _bak = .1; int h = Aday != null ? Aday(Hedef, durbun) : -1; if (h != Hedef) { Hedef = h; Sure = 0; Kilitli = false; Yolla(h); } }
            if (Hedef >= 0) { Sure += dt; if (!Kilitli && Sure >= SilahDegeri.Tam(SilahVeri.Fuze.kilit)) Kilitli = true; }
            if ((_bip -= dt) <= 0) { _bip = Kilitli ? .11 : Hedef >= 0 ? .3 : .85; if (Bip != null) Bip(Kilitli ? .55f : Hedef >= 0 ? .42f : .22f, Kilitli ? 1.5f : Hedef >= 0 ? 1.15f : .9f); }
        }
        void Yolla(int h) { if (_yol == h) return; _yol = h; if (Bildir != null) Bildir(h); }
        void Birak() { if (Hedef >= 0 || _yol >= 0) { Hedef = -1; Sure = 0; Kilitli = false; Yolla(-1); } }
        /// <summary>Füze atıldı ya da sunucu kilidi düşürdü: bildirim yollanmaz.</summary>
        public void Dusur() { Hedef = -1; Sure = 0; Kilitli = false; _yol = -1; }
    }
}
