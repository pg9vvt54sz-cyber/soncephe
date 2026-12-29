using SonCephe.Performance;
using SonCephe.Web.Ses;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Sis bombasının perdeleri (sis.js): görünümü EfektYonetici çizer; görüş sorusu Kapali, içindekinin gözünün kapanması Perde.</summary>
    public static class SisYonetici
    {
        public static readonly SisAlani Alan = new SisAlani();
        /// <summary>Havanın karanlığı 0–1 (gece sisi koyulaşır); hava sistemi yazar.</summary>
        public static float Karanlik;
        /// <summary>Ekrandaki beyaz perdenin saydamlığı (0–0,9).</summary>
        public static float Perde => (float)Alan.Perde * .9f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { Alan.Temizle(); Karanlik = 0f; }

        public static void Ekle(Vector3 yer, bool ses = true) { Alan.Ekle(yer, PerfState.Mobile ? SisAlani.ParcaTelefon : SisAlani.ParcaMasaustu); if (ses) SesCalar.Cal("sis_bomba", yer, .8f, 1f, 60f, 5f); }
        /// <summary>İki nokta arasında yoğun sis var mı.</summary>
        public static bool Kapali(Vector3 a, Vector3 b) => Alan.Perdeler.Count > 0 && Alan.Kapali(a, b);

        internal static void Yaz(DumanHavuzu h, float dt, Vector3 goz)
        {
            Alan.Kare(dt, goz); float kr = .3f + .7f * (1f - Mathf.Clamp01(Karanlik));
            for (int i = 0; i < Alan.Perdeler.Count; i++) { var o = Alan.Perdeler[i]; for (int j = 0; j < o.parca; j++) { SisAlani.Yumakta(o, j, out var p, out float boy, out float a); h.Sis(p, boy, a, o.yumak[j].ton * kr, o.yumak[j].aci); } }
        }
        public static void Temizle() => Alan.Temizle();
    }
}
