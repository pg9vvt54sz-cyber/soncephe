using SonCephe.Web.Performans;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Ağdaki oyuncu ve bot. Ağ kolu her karede Yaz ile ara değerlenmiş konumu verir; duruş geçişleri, adım evresi ve zıplama yerel oyuncuyla aynı kodla oynar.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UzakGovde : MonoBehaviour
    {
        public HareketAnimator animator; public ElHali el; public SilahSinifi sinif; public bool nisan, ads, atisOldu, yarali, yasiyor = true, aracta; public float egil;
        readonly UzakHareket _u = new UzakHareket(); Vector3 _yer; float _kok, _yaw, _pitch; string _ad = "Idle"; bool _var, _kayit;

        void OnEnable() { HareketYonetici.Ekle(this); }
        void OnDisable() { HareketYonetici.Cikar(this); if (_kayit && animator != null) AnimatorEleme.Birak(animator.Anim); _kayit = false; }

        /// <summary>yer: Unity konumu · kok: gövdenin yönü, bakis: bakılan yön (Unity y açısı, derece) · egim: yukarı + (derece) · durum: ağdaki durum adı ("Run_F", "Crouch_Idle", "Jump_Air"…).</summary>
        public void Yaz(Vector3 yer, float kok, float bakis, float egim, string durum) { _yer = yer; _kok = kok; _yaw = bakis; _pitch = egim; _ad = durum; _var = true; }
        public void Sifirla() { _u.Sifirla(); if (animator != null) animator.Sifirla(); }

        internal void Kare(float dt)
        {
            if (!_var) return; if (!_kayit && animator != null && animator.Anim != null) { AnimatorEleme.Kaydet(animator.Anim); _kayit = true; }
            transform.SetPositionAndRotation(_yer, Quaternion.Euler(0f, _kok, 0f)); if (animator == null) return;
            var d = _u.Kare(dt, -_yer.x, _yer.y, _yer.z, WebKoordinat.WebYon(_kok), HM.PI + WebKoordinat.WebYon(_yaw), _pitch * Mathf.Deg2Rad, _ad, yarali, yasiyor); if (aracta && yasiyor) d.hal = GovdeHali.Arac;
            d.el = el; d.sinif = sinif; d.nisan = nisan || ads; d.ads = ads; d.egil = egil; d.atis = atisOldu; atisOldu = false; animator.Kare(d, dt);
        }
    }
}
