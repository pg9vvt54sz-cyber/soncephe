using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Bütün karakterlerin tek Update/LateUpdate'i. Update: girdi, motor, Animator değerleri. LateUpdate: Animator pozu yazdıktan sonra gövde/el/ayak düzeltmesi, en son kamera.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public sealed class HareketYonetici : MonoBehaviour
    {
        static HareketYonetici s_O; static OyuncuHareket s_Oyuncu; static readonly List<UzakGovde> s_Uzak = new List<UzakGovde>(64); static readonly List<HareketIK> s_IK = new List<HareketIK>(64);
        public static OyuncuHareket Oyuncu => s_Oyuncu;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_O = null; s_Oyuncu = null; s_Uzak.Clear(); s_IK.Clear(); }
        static void Uyandir() { if (s_O != null || !Application.isPlaying) return; var g = new GameObject("HareketYonetici"); DontDestroyOnLoad(g); s_O = g.AddComponent<HareketYonetici>(); }

        internal static void OyuncuKoy(OyuncuHareket o) { s_Oyuncu = o; Uyandir(); }
        internal static void OyuncuBirak(OyuncuHareket o) { if (s_Oyuncu == o) s_Oyuncu = null; }
        internal static void Ekle(UzakGovde u) { if (!s_Uzak.Contains(u)) s_Uzak.Add(u); Uyandir(); }
        internal static void Cikar(UzakGovde u) => s_Uzak.Remove(u);
        internal static void Ekle(HareketIK u) { if (!s_IK.Contains(u)) s_IK.Add(u); Uyandir(); }
        internal static void Cikar(HareketIK u) => s_IK.Remove(u);

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0f) return; if (s_Oyuncu != null) s_Oyuncu.Kare(dt); for (int i = 0; i < s_Uzak.Count; i++) s_Uzak[i].Kare(dt);
        }
        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0f) return; var k = Performans.KareYonetici.Kamera; bool kv = k != null; Vector3 g = kv ? k.transform.position : Vector3.zero;
            float zm = Mathf.Max(1f, Performance.PerfState.Zoom); // dürbünle bakılan uzaktaki kişi yakındaki gibi ayrıntılıdır
            for (int i = 0; i < s_IK.Count; i++) { var u = s_IK[i]; u.Kare(dt, u.yerel ? 2 : !kv ? 1 : Detay((u.transform.position - g).sqrMagnitude / (zm * zm), u.transform.position)); }
            if (s_Oyuncu != null) s_Oyuncu.KareSonu(dt);
        }
        // 14 m'ye kadar ayak zemine basar, 90 m'ye kadar eller silahta; ekran dışında ve uzakta yalnız Animator pozu
        static int Detay(float d2, Vector3 yer) => !Performans.AnimatorEleme.Ekranda(yer) ? 0 : d2 < 196f ? 2 : d2 < 8100f ? 1 : 0;
    }
}
