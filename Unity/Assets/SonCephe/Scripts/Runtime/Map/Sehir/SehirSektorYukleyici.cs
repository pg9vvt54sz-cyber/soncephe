using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Şehir sektörlerini izleyiciye (kamera) uzaklığa göre açıp kapatır. Açma ve kapama eşikleri ayrıdır (histerezis):
    /// sınırda gidip gelen oyuncu sektörü sürekli açıp kapatmaz. Karede en çok birkaç sektör değişir (takılmayı önler).
    /// Mevcut MapStreamer sahne tabanlıdır (256 m hücre sahneleri); şehir v2 tek sahnede sektör kökleriyle kurulduğu için
    /// burada nesne açma/kapama kullanılır.
    /// </summary>
    public class SehirSektorYukleyici : MonoBehaviour
    {
        public static SehirSektorYukleyici Instance { get; private set; }

        [Tooltip("Takip edilen nokta; boşsa ana kamera")] public Transform hedef;
        public List<SehirSektor> sektorler = new List<SehirSektor>();
        [Header("Ana katman (binalar, proplar)")]
        public float anaAc = 300f;
        public float anaKapat = 345f;
        [Header("Ayrıntı katmanı (çim, küçük eşya)")]
        public float ayrintiAc = 75f;
        public float ayrintiKapat = 95f;
        public float denetimAraligi = 0.25f;
        [Tooltip("Bir karede en çok kaç sektör katmanı açılır/kapanır")] public int kareBasinaEnCok = 2;

        struct Is { public GameObject go; public bool ac; public float d; }
        readonly List<Is> m_Kuyruk = new List<Is>(32);
        float m_Sonraki;

        public int AcikAna { get; private set; }
        public int AcikAyrinti { get; private set; }

        /// <summary>Histerezisli karar: açıkken kapama eşiğine kadar açık kalır, kapalıyken açma eşiğinin içine girince açılır.</summary>
        public static bool Karar(bool acik, float uzaklik, float ac, float kapat) => acik ? uzaklik <= kapat : uzaklik < ac;

        void Awake() { Instance = this; }
        void OnDestroy() { if (Instance == this) Instance = null; }

        void Start() => HemenUygula(Odak());

        Vector3 Odak()
        {
            if (hedef != null) return hedef.position;
            var cam = Camera.main;
            return cam != null ? cam.transform.position : transform.position;
        }

        void Update()
        {
            if (Time.unscaledTime >= m_Sonraki)
            {
                m_Sonraki = Time.unscaledTime + denetimAraligi;
                Planla(Odak());
            }
            int n = Mathf.Min(Mathf.Max(1, kareBasinaEnCok), m_Kuyruk.Count);
            for (int i = 0; i < n; i++)
            {
                var k = m_Kuyruk[i];
                if (k.go != null) k.go.SetActive(k.ac);
            }
            if (n > 0) m_Kuyruk.RemoveRange(0, n);
        }

        void Planla(Vector3 p)
        {
            m_Kuyruk.Clear();
            int a = 0, b = 0;
            foreach (var s in sektorler)
            {
                if (s == null) continue;
                float d = s.Uzaklik(p);
                Ekle(s.ana, d, anaAc, anaKapat, ref a);
                Ekle(s.ayrinti, d, ayrintiAc, ayrintiKapat, ref b);
            }
            AcikAna = a; AcikAyrinti = b;
            // önce yakındaki açılacaklar, sonra uzaktaki kapanacaklar
            m_Kuyruk.Sort((x, y) => x.ac != y.ac ? (x.ac ? -1 : 1) : x.ac ? x.d.CompareTo(y.d) : y.d.CompareTo(x.d));
        }

        void Ekle(GameObject go, float d, float ac, float kapat, ref int acikSayisi)
        {
            if (go == null) return;
            bool acik = go.activeSelf, istenen = Karar(acik, d, ac, kapat);
            if (acik) acikSayisi++;
            if (istenen != acik) m_Kuyruk.Add(new Is { go = go, ac = istenen, d = d });
        }

        /// <summary>Bütün sektörleri beklemeden doğru duruma getirir (doğma/ışınlanma sonrası, yükleme ekranında).</summary>
        public void HemenUygula(Vector3 p)
        {
            m_Kuyruk.Clear();
            foreach (var s in sektorler)
            {
                if (s == null) continue;
                float d = s.Uzaklik(p);
                if (s.ana != null) s.ana.SetActive(d < anaAc);
                if (s.ayrinti != null) s.ayrinti.SetActive(d < ayrintiAc);
            }
        }

        /// <summary>Noktanın sektörü açık mı (oyuncuyu/botu yere indirmeden önce).</summary>
        public bool Hazir(Vector3 p)
        {
            foreach (var s in sektorler)
                if (s != null && s.Uzaklik(p) <= 0f) return s.ana == null || s.ana.activeSelf;
            return true;
        }
    }
}
