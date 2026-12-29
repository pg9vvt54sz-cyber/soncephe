using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Pahalı bir görüntünün (su yansıması, ayna, ek kamera) yalnız ekranda görünürken çalışması. Yüzeyin nesnesine eklenir; KareYonetici tek geçişte denetler.
    /// Görünmeden önce açılır (sınır kutusu pay kadar büyütülür), görünmeyince yarım saniye sonra kapanır.
    /// </summary>
    public class GorunurlukKapisi : MonoBehaviour
    {
        [Tooltip("Görünürlüğü belirleyen yüzeyler; boşsa bu nesnenin altındaki çizerler")] public Renderer[] yuzeyler;
        [Tooltip("Kapı kapalıyken durdurulacak bileşenler (yansıma kamerası, yansıma sondası, betik)")] public Behaviour[] bilesenler;
        [Tooltip("Kapı kapalıyken kapatılacak nesneler")] public GameObject[] nesneler;
        [Tooltip("Bu uzaklıktan sonra kapalı (0: sınırsız)")] public float uzaklik;
        [Tooltip("Sınır kutusuna eklenen pay (m): dönüşte geç açılmasın")] public float pay = 2f;
        [Tooltip("Ortak ad: aynı addaki kapıların herhangi biri açık mı (GorunurlukKapisi.Acik(\"su\"))")] public string ad = "";
        [Tooltip("Grafik düzeyinde yansımalar kapalıysa hiç açılmaz")] public bool yansimaDuzeyi;

        public bool Gorunur { get; private set; }
        public event Action<bool> Degisti;

        static readonly List<GorunurlukKapisi> s_L = new List<GorunurlukKapisi>(16);
        static readonly Plane[] s_Duzlem = new Plane[6];
        float m_Yok; bool m_Ilk = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() => s_L.Clear();

        public static bool Acik(string ad) { for (int i = 0; i < s_L.Count; i++) if (s_L[i].Gorunur && s_L[i].ad == ad) return true; return false; }

        void OnEnable()
        {
            if (yuzeyler == null || yuzeyler.Length == 0) yuzeyler = GetComponentsInChildren<Renderer>(true);
            m_Ilk = true; s_L.Add(this); KareYonetici.Uyandir();
        }
        void OnDisable() { s_L.Remove(this); Ayarla(false); }

        /// <summary>Kararın kendisi (saf): görününce hemen aç, görünmeyince yarım saniye bekle.</summary>
        public static bool Karar(bool acik, bool gorunuyor, float dt, ref float yok)
        {
            if (gorunuyor) { yok = 0f; return true; }
            if (!acik) return false;
            yok += dt;
            return yok < 0.5f;
        }

        internal static void Hepsi(Camera k, float dt)
        {
            if (s_L.Count == 0) return;
            if (k != null) GeometryUtility.CalculateFrustumPlanes(k, s_Duzlem);
            for (int i = s_L.Count - 1; i >= 0; i--) s_L[i].Bak(k, dt);
        }

        void Bak(Camera k, float dt)
        {
            bool g = false;
            if (k != null && !(yansimaDuzeyi && !QualitySettings.realtimeReflectionProbes))
            {
                var goz = k.transform.position;
                for (int i = 0; i < yuzeyler.Length && !g; i++)
                {
                    var r = yuzeyler[i];
                    if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                    var b = r.bounds; b.Expand(pay * 2f);
                    g = (uzaklik <= 0f || b.SqrDistance(goz) <= uzaklik * uzaklik) && GeometryUtility.TestPlanesAABB(s_Duzlem, b);
                }
            }
            bool yeni = Karar(Gorunur, g, dt, ref m_Yok);
            if (yeni != Gorunur || m_Ilk) Ayarla(yeni);
        }

        void Ayarla(bool ac)
        {
            bool degisti = ac != Gorunur; Gorunur = ac; m_Ilk = false;
            if (bilesenler != null) foreach (var b in bilesenler) if (b != null && b.enabled != ac) b.enabled = ac;
            if (nesneler != null) foreach (var n in nesneler) if (n != null && n.activeSelf != ac) n.SetActive(ac);
            if (degisti) { var o = Degisti; if (o != null) o(ac); }
        }
    }
}
