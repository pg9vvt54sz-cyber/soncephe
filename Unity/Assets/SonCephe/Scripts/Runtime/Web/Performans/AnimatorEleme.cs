using System.Collections.Generic;
using SonCephe.Performance;
using UnityEngine;

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Animator'ların uzaklığa ve görünürlüğe göre seyrek güncellenmesi. Kaydedilen Animator'ı KareYonetici sürer; nesnelerde Update yoktur.
    /// Kendi çizelgesini (PlayableGraph) süren karakter sistemi yalnız Aralik'ı sorar ve biriken süreyle ilerletir.
    /// </summary>
    public static class AnimatorEleme
    {
        struct Kayit { public Animator a; public Transform t; public float birikim; public bool seyrek; }
        static Kayit[] s_K = new Kayit[64]; static int s_N;
        static readonly Plane[] s_Duzlem = new Plane[6];
        static Vector3 s_Goz; static float s_EkranBoyu = 400f, s_Aci = 60f; static bool s_Hazir;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_K = new Kayit[64]; s_N = 0; s_Hazir = false; }

        public static int Sayi => s_N;

        public static void Kaydet(Animator a)
        {
            if (a == null) return;
            for (int i = 0; i < s_N; i++) if (s_K[i].a == a) return;
            if (s_N == s_K.Length) System.Array.Resize(ref s_K, s_N * 2);
            a.keepAnimatorStateOnDisable = true;
            s_K[s_N++] = new Kayit { a = a, t = a.transform };
        }

        public static void Birak(Animator a)
        {
            for (int i = 0; i < s_N; i++) if (ReferenceEquals(s_K[i].a, a)) { if (a != null) a.enabled = true; s_K[i] = s_K[--s_N]; s_K[s_N] = default; return; }
        }

        /// <summary>Kare başında kamera (KareYonetici).</summary>
        internal static void KameraKur(Camera k)
        {
            s_Hazir = k != null; if (!s_Hazir) return;
            GeometryUtility.CalculateFrustumPlanes(k, s_Duzlem);
            s_Goz = k.transform.position; s_Aci = k.fieldOfView;
            // web'in CSS pikseli: telefonda ekranın kısa kenarı 390-430 nokta. Fiziksel çözünürlük kuralı değiştirmesin
            s_EkranBoyu = PerfState.Mobile ? 410f : Mathf.Min(1080f, Screen.height);
        }

        public static bool Ekranda(Vector3 ayak)
        {
            if (!s_Hazir) return true;
            ayak.y += 1f;   // karlod.js ekranda: 1 m yukarıda 1,7 m yarıçaplı küre
            for (int i = 0; i < 6; i++) if (s_Duzlem[i].GetDistanceToPoint(ayak) < -1.7f) return false;
            return true;
        }

        public static int Yuk { get { var m = MobilePerformanceManager.Instance; int d = m != null ? m.Quality.Governor.Drop : 0; return d >= 3 ? 2 : d >= 1 ? 1 : 0; } }

        /// <summary>Bu konumdaki karakterin iki animasyon adımı arasındaki süre (sn); 0: her kare.</summary>
        public static float Aralik(Vector3 ayak, float buyut = 1f)
        {
            if (!s_Hazir) return 0f;
            float d = Vector3.Distance(s_Goz, ayak);
            return AnimasyonKurali.Aralik(AnimasyonKurali.PikselBoy(d, s_EkranBoyu, s_Aci, buyut), Ekranda(ayak), d, Yuk);
        }

        internal static void Kare(float dt)
        {
            for (int i = s_N - 1; i >= 0; i--)
            {
                ref var k = ref s_K[i];
                if (k.a == null) { s_K[i] = s_K[--s_N]; s_K[s_N] = default; continue; }
                float ara = Aralik(k.t.position, PerfState.Zoom);
                if (ara <= dt)
                {
                    if (k.seyrek) { if (k.birikim > 0f && k.a.gameObject.activeInHierarchy) k.a.Update(k.birikim); k.seyrek = false; k.birikim = 0f; k.a.enabled = true; }
                    continue;
                }
                if (!k.seyrek) { k.seyrek = true; k.birikim = ara * (i & 7) * 0.125f; k.a.enabled = false; }   // herkes aynı karede güncellenmesin
                k.birikim += dt;
                if (k.birikim < ara) continue;
                if (k.a.gameObject.activeInHierarchy) k.a.Update(k.birikim);
                k.birikim = 0f;
            }
        }
    }
}
